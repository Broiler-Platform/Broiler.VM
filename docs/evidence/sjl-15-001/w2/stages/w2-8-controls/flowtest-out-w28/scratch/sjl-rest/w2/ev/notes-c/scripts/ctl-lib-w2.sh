#!/usr/bin/env bash
# ctl-lib-w2.sh: shared definitions of W2-8, bundle sjl-15-001's window-2 controls (B, S, K2, D1, D2, F).
# DRAFT of 2026-12-07, revised after review (paper only; nothing here has run). The session copies this folder to
# SCRATCH/sjl-rest/w2/ev/notes-c/scripts/ and hashes every file before any window-2 after output is seen; W2-8 then
# writes nothing in it but paths.env.
#
# Built from window 1's control scripts as their verifier ran them (w1/ev/notes-c/verify-c/scripts/v-lib.sh, vwrap.sh,
# v-b.sh, v-k1.sh, v-d.sh, v-f.sh; W1-8's own ctl-lib.sh, c-*.sh and diagcode.py are pruned in scratch and recoverable
# only from 82990052 by git, which W2-8's part 0 does between locked runs and diffs against these drafts) and from the
# judged runs' lib.sh (w1/ev/notes/scripts/lib.sh). What differs from window 1, and why:
#   - THE RERUN SUFFIX IS NEVER RESET BY A HELPER (answer 38a; W1-8's fix 1): every output name carries $X, which only
#     this file's step() and measure() set, and one() refuses a label whose exit file exists, so a rerun writes to a
#     new path and never over a first run (plan W2-8; RN-ledger L3). TWO DISTINCT SUFFIXES: "-r35c" for answer 35c's
#     one same-binary rerun of a failed step, "-again" for the retaking of a control that was not shown. A label can
#     carry both ("...-again-r35c"), never the same one twice.
#   - TWO KINDS OF STEP. step() is answer 35c's: a step whose non-zero exit is a FAILURE (a build, a parse-corpus run,
#     a copy-making script) runs once more on the same binaries as <label>-r35c, both kept and listed in failures.txt
#     for the owner before judgement, and step() then returns 1 WHETHER OR NOT THE RERUN PASSED: the control stops at
#     that point (no later step reads either output, no comparison is read, no not-shown retaking), the revert and its
#     check are still made, and the control exits 5 (predeclared-controls.md section 3, [S]). ans() is answer 37b's: a
#     step whose non-zero exit is its ANSWER (a comparison tool's exit 1, a test run a control makes fail, a fuzz
#     session that reports its finding) runs once and is read by the control's predeclared checks, never rerun
#     automatically (W1-8's B and D took an unneeded 35c rerun because a wrong text was expected; answer 38a).
#   - THE SHOWN CHECKS are predeclared exact texts (predeclared-controls.md), each a check() line in shown-checks$X.txt;
#     measure() runs a control's steps and checks; a control whose checks do not all pass is NOT SHOWN: its run steps
#     are taken once more on the same binaries to "-again" paths (35c's form), both are kept, and the control exits 6
#     so that run-all.sh stops before the next control and the stage reports to the owner (plan W2-8: "[O] on a
#     control that does not show"). A failed revert check also gives 6.
#   - THE REVERTED TREE is built at W2-7's own path (W27_TREE, w27-after.sh:46, /home/user/w2-after-build/tree), as
#     W2-7 built (lib-w2.sh:76, the same f_build). finish() removes W27_TREE only when this run moved its tree there,
#     and removes W27_TREE's parent only when this run made it (marker .w2-8-made, written only then) and it holds
#     nothing else; begin() refuses a W27_TREE outside /home/user/w2-<name>-build[/<name>] or under $CB.
#   - paths.env (written after W2-7, paths and SHA-256 digests only) names W2-6's and W2-7's outputs; every file it
#     names is checked against its digest before use.
set -u
: no PATH export in the flow test
SCRATCH=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes-c/flowtest-out-w28/scratch
EV2=$SCRATCH/sjl-rest/w2/ev
NC=$EV2/notes-c; NCS=$NC/scripts; CO=$EV2/controls
E2=$SCRATCH/sjl-rest/s2/ev2/scripts
CB=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes-c/flowtest-out-w28/w2-ctl-build
BASE=2e41affbd2bcb20e09823f260764af64671596b1
AFTER=4e86bdb4a11eee0899967b8c73d12bd502d8df5c
TOOL_BLOB=46ecf36475e2b57286245cf83f46d389620e66a4   # eng/compare-parse-corpus.py at the tools commit, base and after
SCP=src/compositions/Broiler.VM.Composition.JavaScript.SliceCompiler
SC=$SCP/bin/Release/net10.0/Broiler.VM.Composition.JavaScript.SliceCompiler.dll
ADMITTED=docs/evidence/sjl-15-001/decision-rule-area-revised-2026-12-04c-admitted.tsv.gz
W27_TREE_RE='^/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes-c/flowtest-out-w28/w2-[A-Za-z0-9._-]+-build(/[A-Za-z0-9._-]+)?$'
source $NCS/paths.env
X=""; R35C=0; RC=0; MOVED=0

free_mib() { df -m / | awk 'NR==2{print $4}'; }
note() { echo "$(date -u +%FT%TZ) $*" >> "$ST"; }
treedigest() { ( cd $1 && find . -type f -not -path '*/bin/*' -not -path '*/obj/*' | LC_ALL=C sort | xargs -d '\n' sha256sum | sha256sum | cut -d' ' -f1 ); }
filelist() { ( cd $1 && find . -type f -not -path '*/bin/*' -not -path '*/obj/*' | LC_ALL=C sort | xargs -d '\n' sha256sum ); }

check_inputs() { # every file paths.env names, against its digest (paths.env's NAME and NAME_SHA256 pairs)
  local v f want got bad=0
  for v in $(grep -oE '^[A-Z0-9_]+_SHA256=' $NCS/paths.env | sed 's/_SHA256=$//'); do
    f=${!v}; want=$(eval echo \${${v}_SHA256})
    got=$(sha256sum < "$f" | cut -d' ' -f1)
    if [ "$got" = "$want" ]; then echo "ok $v $f $got"; else echo "MISMATCH $v $f $got (paths.env $want)"; bad=1; fi
  done > $O/inputs-check.txt
  return $bad
}

w27_tree_ok() { # W27_TREE is /home/user/w2-<name>-build or one level below it, and not $CB or under it
  [[ "$W27_TREE" =~ $W27_TREE_RE ]] || return 1
  case "$W27_TREE" in "$CB"|"$CB"/*) return 1;; esac
  return 0
}

begin() { # begin <control>: its own output folder, refused if anything is there already (38a: never over a first run)
  C=$1; O=$CO/$C; L=$O/logs; ST=$O/status.txt
  [ ! -e $O ] || { echo "REFUSED: $O exists; a control's first run is never written over (answer 38a)" >&2; exit 3; }
  mkdir -p $O $L; : > $O/steps.tsv
  note "start control $C pid $$; $(free_mib) MiB free"
  w27_tree_ok || { note "REFUSED: W27_TREE '$W27_TREE' is not /home/user/w2-<name>-build[/<name>] (or lies under $CB); finish() could remove more than this run made"; exit 3; }
  bash $E2/machine.sh > $O/machine.txt 2>&1
  check_inputs || { note "STOP: an input named in paths.env differs from its digest"; exit 3; }
}

one() { # one <label> <function>: one run of a step, in $T; its outputs under logs/; never over an earlier run
  local lab=$1 fn=$2 s e rc
  [ ! -e "$L/$lab.exit.txt" ] || { note "REFUSED: $lab already ran"; return 97; }
  bash $E2/machine.sh > "$L/$lab.machine-sh.txt" 2>&1
  s=$(date -u +%FT%TZ)
  ( cd "$T" && "$fn" ) > "$L/$lab.out.txt" 2> "$L/$lab.err.txt"; rc=$?
  e=$(date -u +%FT%TZ)
  echo "$rc" > "$L/$lab.exit.txt"
  printf '%s\trc=%s\tstarted=%s\tended=%s\tfree-after=%s MiB\tload=%s\n' "$lab" "$rc" "$s" "$e" "$(free_mib)" "$(cut -d' ' -f1-3 /proc/loadavg)" >> "$O/steps.tsv"
  return $rc
}

step() { # step <label> <function>: answer 35c, for a step whose non-zero exit is a failure. Returns 0 only when the
         # first taking passed; after a failure it takes the one same-binary rerun (<label>-r35c, outputs under the
         # suffix $X-r35c), records both, sets R35C=1 and returns 1 whatever the rerun gave: the caller stops there.
  local lab=$1 fn=$2 rc rc2 keep=$X
  note "start $lab ($(free_mib) MiB free)"
  one "$lab" "$fn"; rc=$?
  note "end $lab rc=$rc"
  [ $rc -eq 0 ] && return 0
  note "FAILED $lab rc=$rc: answer 35c, the same function once more on the same binaries ($lab-r35c)"
  X="$keep-r35c"; one "$lab-r35c" "$fn"; rc2=$?; X=$keep
  note "end $lab-r35c rc=$rc2; the control stops here (no later step, no comparison, no retaking); for the owner before judgement"
  printf '%s\t%s\trc=%s\trerun rc=%s\tlogs %s/{%s,%s-r35c}.*\n' "$(date -u +%FT%TZ)" "$lab" "$rc" "$rc2" "$L" "$lab" "$lab" >> "$O/failures.txt"
  R35C=1
  return 1
}

ans() { # ans <label> <function>: answer 37b, for a step whose exit is its answer; once, read by the checks
  local lab=$1 fn=$2 rc
  note "start $lab (answer step: its exit is read, not rerun)"
  one "$lab" "$fn"; rc=$?
  note "end $lab rc=$rc$( [ $rc -eq 97 ] && echo ' (REFUSED: the label had already run; nothing was run)')"
  return 0
}

check() { # check <id> <what> <command...>: one predeclared shown check, PASS or FAIL, in shown-checks$X.txt
  local id=$1 what=$2; shift 2
  if "$@" > /dev/null 2>&1; then echo "PASS $id $what" >> $O/shown-checks$X.txt
  else echo "FAIL $id $what" >> $O/shown-checks$X.txt; fi
}
shown() { [ -s $O/shown-checks$X.txt ] && ! grep -q '^FAIL' $O/shown-checks$X.txt; }
has_line() { grep -qxF -- "$2" "$1"; }            # has_line <file> <exact line>
exit_is() { [ "$(cat $L/$1.exit.txt 2>/dev/null)" = "$2" ]; }  # exit_is <label> <code>

measure() { # measure <run function> <evaluate function>: section 3's flow, the same for every control; sets RC
  local run=$1 ev=$2 r
  X=""
  if ! $run; then
    note "STOP (answer 35c): a step of control $C needed its rerun (failures.txt); no comparison is read, no check is evaluated, the control is not retaken; for the owner before judgement"
    echo "STOPPED at an answer-35c rerun (failures.txt): not evaluated; for the owner before judgement" >> $O/shown.txt; RC=5; return
  fi
  $ev
  if shown; then echo "SHOWN yes" >> $O/shown.txt; RC=0; return; fi
  note "NOT SHOWN: the run steps once more on the same binaries to new paths (suffix -again; answer 35c's form), both kept; the stage stops for the owner"
  X="-again"
  if $run; then $ev; if shown; then r=shown; else r="not shown"; fi
  else r="stopped at an answer-35c rerun (failures.txt), not evaluated"; fi
  X=""
  echo "SHOWN no (first run); retaking (-again): $r; for the owner before judgement" >> $O/shown.txt; RC=6
}

stopped_before_measure() { # stopped_before_measure <what>: a build before measure() needed its 35c rerun
  note "STOP (answer 35c): $1 needed its rerun (failures.txt); the control is not measured; the revert and its check are still made; for the owner before judgement"
  echo "STOPPED at an answer-35c rerun of $1 (failures.txt): not measured; for the owner before judgement" >> $O/shown.txt; RC=5
}

final_rc() { # the control's exit: 6 = not shown or a revert check failed; 5 = an answer-35c rerun was taken; 0 = shown
  local r=$RC
  if grep -qE '^FAIL R-' $O/shown-checks.txt 2>/dev/null; then echo "REVERT CHECK FAILED: for the owner" >> $O/shown.txt; [ $r -eq 0 ] && r=6; fi
  if [ $R35C -eq 1 ] && [ $r -eq 0 ]; then r=5; fi
  echo "exit $r (0 shown and reverted; 5 an answer-35c rerun; 6 not shown or revert check failed)" >> $O/shown.txt
  return $r
}

fetch_tool() { # fetch_tool <commit>: only the comparison tool and the corpus manifest, by git archive, into $O/tools
               # (controls B and S read reports only and need no tree; review nit 10)
  local c=$1
  mkdir -p $O/tools
  git -C $REPO archive --format=tar $c eng/compare-parse-corpus.py src/tests/corpus/parse-1/corpus.manifest | tar -xf - -C $O/tools || return 4
  { echo "commit $(git -C $REPO rev-parse $c)"
    echo "tool blob $(git -C $REPO rev-parse $c:eng/compare-parse-corpus.py) (predeclared $TOOL_BLOB)"
    echo "manifest blob $(git -C $REPO rev-parse $c:src/tests/corpus/parse-1/corpus.manifest)"
    echo "made $(date -u +%FT%TZ) by: git archive $c eng/compare-parse-corpus.py src/tests/corpus/parse-1/corpus.manifest"; } > $O/tool-$C.txt
  [ "$(git -C $REPO rev-parse $c:eng/compare-parse-corpus.py)" = "$TOOL_BLOB" ] || { note "STOP: the comparison tool is not blob $TOOL_BLOB"; return 5; }
  return 0
}

archive_ctl() { # archive_ctl <commit> <tree> <out>: the dev form (plan.md:544; bundle README PR-5): the commit without
                # docs/evidence/, and docs/evidence/sjl-13-001/inputs/ (part F's wide seeds); the floor 8192 MiB plus the
                # tree before it. W2-7 builds from the full form (lib-w2.sh:54-62); no project, props or targets file of
                # the after tree names docs/evidence/ (checked at drafting), so the reverted build's slice compiler
                # binaries do not depend on the form; R-2 is the check (predeclared-controls.md section 1, [S]).
  local c=$1 t=$2 o=$3 need sz f
  sz=$(git -C $REPO ls-tree -r -l $c | awk '{s+=$4} END{printf "%d", s/1048576+1}')
  need=$((8192 + sz)); f=$(free_mib)
  echo "$(date -u +%FT%TZ) before the archive: $f MiB free; the floor is 8192 MiB plus the tree ($sz MiB) = $need" >> $o/disk.txt
  [ "$f" -ge "$need" ] || { note "STOP: $f MiB free, under $need before the archive"; return 3; }
  [ ! -e $t ] || { note "REFUSED: $t exists"; return 3; }
  mkdir -p $t
  git -C $REPO archive --format=tar $c -- . ':(exclude)docs/evidence' | tar -xf - -C $t || return 4
  git -C $REPO archive --format=tar $c docs/evidence/sjl-13-001/inputs | tar -xf - -C $t || return 4
  {
    echo "commit $(git -C $REPO rev-parse $c)"; echo "tree $(git -C $REPO rev-parse $c^{tree})"
    echo "mode dev form: git archive of the commit without docs/evidence/, and docs/evidence/sjl-13-001/inputs/ (plan.md:544, :780)"
    echo "made $(date -u +%FT%TZ)"
    echo "extracted-files $(cd $t && find . -type f -o -type l | wc -l); du-mib $(du -sm $t | cut -f1)"
    echo "content-sha256 $(treedigest $t) (sha256 of sha256sum over every file, C-sorted, bin/ and obj/ excluded)"
    echo "tool blob $(git -C $REPO rev-parse $c:eng/compare-parse-corpus.py) (predeclared $TOOL_BLOB)"
  } > $o/archive-$C.txt
  filelist $t > $o/clean-$C.files.sha256
  [ "$(git -C $REPO rev-parse $c:eng/compare-parse-corpus.py)" = "$TOOL_BLOB" ] || { note "STOP: the comparison tool is not blob $TOOL_BLOB"; return 5; }
  return 0
}

fetch_admitted() { # the dated file 2026-12-04c's admitted list, from the commit, beside the outputs (part S's pick)
  mkdir -p $O/tools
  git -C $REPO archive --format=tar $AFTER $ADMITTED | tar -xf - -C $O/tools || return 4
  echo "$(sha256sum < $O/tools/$ADMITTED | cut -d' ' -f1) $ADMITTED (the file names e9904a4d... as the list's bytes' SHA-256 at R12-04c:218; compared there)" > $O/tools/admitted.txt
}

revert_files() { # revert_files <tree> <label>: the reverted tree's file list against the clean archive's
  filelist $1 > $O/$2-reverted.files.sha256
  { echo "# $2: the reverted tree's file list (bin/ and obj/ excluded) against the clean archive's, $(date -u +%FT%TZ)"
    if cmp -s $O/$2-reverted.files.sha256 $O/clean-$C.files.sha256; then echo "equal ($(wc -l < $O/clean-$C.files.sha256) files)"; else echo DIFFERS; fi; } > $O/$2-revert-files.txt
}

revert_build() { # revert_build <tree> <label>: the reverted tree moved to W2-7's build path, built as W2-7 built it,
                 # and the slice compiler's binaries listed and compared with W2-7's arm A list (answer 38d's form)
  local t=$1 lab=$2 p
  p=$(dirname $W27_TREE)
  [ ! -e $W27_TREE ] || { note "REFUSED: $W27_TREE exists (W2-7 deletes its tree); the revert's build is not taken"; return 3; }
  if [ ! -e $p ]; then mkdir $p && touch $p/.w2-8-made && note "made $p for the reverted build (marker $p/.w2-8-made)"; fi
  mv $t $W27_TREE && MOVED=1; T=$W27_TREE
  find $T -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
  note "$lab reverted tree moved to $W27_TREE, bin/ obj/ removed; content-sha256 $(treedigest $T)"
  step $lab-reverted-build f_build || { note "STOP: the reverted build needed its 35c rerun; its binaries are not compared"; return 5; }
  ( cd $T/$SCP/bin/Release/net10.0 && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/$lab-reverted-binaries-SliceCompiler.sha256
  { echo "list sha256 $(sha256sum < $O/$lab-reverted-binaries-SliceCompiler.sha256 | cut -d' ' -f1), W2-7 arm A list sha256 $(sha256sum < $W27_ARMA_LIST | cut -d' ' -f1)"
    if cmp -s $O/$lab-reverted-binaries-SliceCompiler.sha256 $W27_ARMA_LIST; then echo "equal to W2-7's arm A list ($(wc -l < $W27_ARMA_LIST) files)"; else echo "DIFFERS from W2-7's arm A list"; fi; } > $O/$lab-revert-build.txt
}

f_build() { dotnet build Broiler.VM.slnx -c Release --disable-build-servers -nologo; }   # = W2-6/W2-7's (lib-w2.sh:76)
f_checks() { dotnet $T/$SC --checks --verbose; }
warnings() { grep -E 'warning [A-Z]+[0-9]+' "$1" | sed "s|$T/||g; s/^ *//" | LC_ALL=C sort -u; }

finish() { # the trees this run made deleted, and nothing else; hash list; DONE
  local p kept=""
  rm -rf $CB
  if [ "$MOVED" = 1 ]; then rm -rf $W27_TREE; fi
  p=$(dirname $W27_TREE)
  if [ -e $p/.w2-8-made ]; then
    if [ -z "$(ls -A $p | grep -vxF .w2-8-made)" ]; then rm -f $p/.w2-8-made && rmdir $p
    else kept="; KEPT $p (made by this run, but it holds more than the marker)"; fi
  fi
  note "build trees deleted ($CB$( [ "$MOVED" = 1 ] && echo ", $W27_TREE")$( [ -e $p ] || echo ", $p")$kept); $(free_mib) MiB free"
  ( cd $O && find . -type f ! -name hashes.txt | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/hashes.txt
  echo DONE > $O/DONE
}
