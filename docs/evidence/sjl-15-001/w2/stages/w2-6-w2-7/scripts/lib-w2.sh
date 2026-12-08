#!/usr/bin/env bash
# lib-w2.sh: shared definitions of W2-6 (bundle sjl-15-001's judged local base run of window 2, at 2e41affb), and of
# W2-7 when it is hashed again for it. Adapted on 2026-12-07 from window 1's lib.sh
# (SCRATCH/sjl-rest/w1/ev/notes/scripts/lib.sh, sha256 in predeclared.md), W1-6R's model run: only the paths (the
# window-2 folders, the base and after commits, arm B's folder) change; step(), one(), archive() (its floor "8192 + tree
# before the archive, 8192 after it"), the build, part D, --checks, the parse corpus, the census, the suite's extraction
# and the fuzz sessions are window 1's, byte for byte in their bodies. Window 1's vectors (part E has no window-2 run) and
# twins bisect (no part G run at window 2) are not called by W2-6. Source it, inside a run that
# SCRATCH/sjl-rest/s2/ev2/scripts/run.sh holds (lock /dev/shm/s2-gate.lock, hard idle gate, machine record before and
# after).
# step <label> <function>: one run of a part. The machine record (machine.sh, as the bundle names it) before it; its
# stdout/stderr under logs/; its exit code, start and end in steps.tsv. ANSWER 35C (carried by PR-W2-16): if it fails
# (exit other than 0), the same function runs once more on the same binaries, with $SUF=-rerun so that no output of the
# first is overwritten; both are kept and listed in failures.txt, for the owner before judgement. No noise kind is added.
export PATH=/root/.dotnet:$PATH DOTNET_ROOT=/root/.dotnet DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_USE_MSBUILD_SERVER=0 UseSharedCompilation=false
SCRATCH=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad
EV=$SCRATCH/sjl-rest/w2/ev; NS=$EV/notes/scripts; E2=$SCRATCH/sjl-rest/s2/ev2/scripts; RH=$SCRATCH/sjl-rest/w1/rehearsal
REPO=/home/user/Broiler.VM
BASE=2e41affbd2bcb20e09823f260764af64671596b1; AFTER=4e86bdb4a11eee0899967b8c73d12bd502d8df5c
PIN=test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e
SCP=src/compositions/Broiler.VM.Composition.JavaScript.SliceCompiler
SC=$SCP/bin/Release/net10.0/Broiler.VM.Composition.JavaScript.SliceCompiler.dll
CFP=src/compositions/Broiler.VM.Composition.JavaScript.Conformance
CF=$CFP/bin/Release/net10.0/Broiler.VM.Composition.JavaScript.Conformance.dll
CLIP=src/compositions/Broiler.VM.Composition.JavaScript.Cli
ARMB=/home/user/w2-armB/net10.0; ARMA=/home/user/w2-armA/net10.0
SUF=""
free_mib() { df -m / | awk 'NR==2{print $4}'; }
note() { echo "$(date -u +%FT%TZ) $*" >> "$ST"; }
treedigest() { ( cd $1 && find . -type f -not -path '*/bin/*' -not -path '*/obj/*' | LC_ALL=C sort | xargs -d '\n' sha256sum | sha256sum | cut -d' ' -f1 ); }
one() { # one <label> <function>
  local lab=$1 fn=$2 s e rc
  bash $E2/machine.sh > "$L/$lab.machine-sh.txt" 2>&1
  s=$(date -u +%FT%TZ)
  ( cd "$T" && "$fn" ) > "$L/$lab.out.txt" 2> "$L/$lab.err.txt"; rc=$?
  e=$(date -u +%FT%TZ)
  echo "$rc" > "$L/$lab.exit.txt"
  printf '%s\trc=%s\tstarted=%s\tended=%s\tfree-after=%s MiB\tload=%s\n' "$lab" "$rc" "$s" "$e" "$(free_mib)" "$(cut -d' ' -f1-3 /proc/loadavg)" >> "$O/steps.tsv"
  return $rc
}
step() { # step <label> <function>
  local lab=$1 fn=$2 rc rc2
  note "start $lab ($(free_mib) MiB free)"
  SUF=""; one "$lab" "$fn"; rc=$?
  note "end $lab rc=$rc"
  if [ $rc -ne 0 ]; then
    note "FAILED $lab rc=$rc: answer 35c, the same function once more on the same binaries ($lab-rerun)"
    SUF="-rerun"; one "$lab-rerun" "$fn"; rc2=$?; SUF=""
    note "end $lab-rerun rc=$rc2"
    printf '%s\t%s\trc=%s\trerun rc=%s\tlogs %s/{%s,%s-rerun}.*\n' "$(date -u +%FT%TZ)" "$lab" "$rc" "$rc2" "$L" "$lab" "$lab" >> "$O/failures.txt"
  fi
  return $rc
}
archive() { # archive <commit> <tree> <out>: a clean git archive of the whole commit, docs/ included (PR-5)
  local c=$1 t=$2 o=$3 need sz f
  sz=$(git -C $REPO ls-tree -r -l $c | awk '{s+=$4} END{printf "%d", s/1048576+1}')
  need=$((8192 + sz)); f=$(free_mib)
  echo "$(date -u +%FT%TZ) before the archive: $f MiB free; the rule needs 8192 MiB plus the tree's size ($sz MiB) = $need" >> $o/disk.txt
  [ "$f" -ge "$need" ] || { note "STOP: $f MiB free, under $need before the archive"; return 3; }
  [ ! -e $t ] || { note "REFUSED: $t exists"; return 3; }
  mkdir -p $t
  git -C $REPO archive --format=tar $c | tar -xf - -C $t || return 4
  {
    echo "commit $(git -C $REPO rev-parse $c)"; echo "tree $(git -C $REPO rev-parse $c^{tree})"
    echo "mode full (git archive of the whole commit, docs/ included; PR-5)"; echo "made $(date -u +%FT%TZ)"
    echo "command git -C $REPO archive --format=tar $c | tar -xf - -C $t"
    echo "files $(git -C $REPO ls-tree -r --name-only $c | wc -l)"; echo "extracted-files $(cd $t && find . -type f -o -type l | wc -l)"
    echo "blob-size-mib $sz; du-mib $(du -sm $t | cut -f1)"
    echo "content-sha256 $(treedigest $t) (sha256 of sha256sum over every file, C-sorted, bin/ and obj/ excluded)"
  } > $o/archive.txt
  ( cd $t && find . -type f -print0 | LC_ALL=C sort -z | xargs -0 sha256sum ) | gzip -9n > $o/tree.sha256.gz
  f=$(free_mib); echo "$(date -u +%FT%TZ) after the archive, before the build: $f MiB free" >> $o/disk.txt
  [ "$f" -ge 8192 ] || { note "STOP: $f MiB free after the archive, under 8192 before the build"; return 3; }
  return 0
}
f_build() { dotnet build Broiler.VM.slnx -c Release --disable-build-servers -nologo; }
f_partd() {
  mkdir -p $O/rules/rule-messages$SUF
  echo "before $(treedigest $T)" > $O/rules/tree-digest$SUF.txt
  env BROILER_RULE_MESSAGES=$O/rules/rule-messages$SUF dotnet test src/tests/Broiler.VM.Architecture.Tests -c Release --no-build --nologo --disable-build-servers --results-directory $O/rules/results$SUF --logger "console;verbosity=normal" --logger "trx;LogFileName=partd$SUF.trx"
  local rc=$?; echo "after-test $(treedigest $T)" >> $O/rules/tree-digest$SUF.txt; return $rc
}
f_checks() { dotnet $T/$SC --checks --verbose; }
pc() { # pc <run> [extra...]
  local r=$1; shift; mkdir -p $O/journal
  dotnet $T/$SC --parse-corpus $T/src/tests/corpus/parse-1/corpus.manifest $O/parse-corpus-run$r$SUF.tsv.gz --populations B1,B2,B3,B4,B5 --journal $O/journal/parse-corpus-run$r$SUF.journal "$@"
}
f_pc1() { pc 1 --workers 1; }
f_pc2() { pc 2 --workers 1; }
f_pc3() { pc 3 --twice-concurrent; }
f_census_inputs() { dotnet $T/$SC --census $T/src/tests/corpus/parse-1/inputs; }
f_census_test() { dotnet $T/$SC --census $SUITE/test; }
f_vectors() { local pin=src/tests/vectors/pins/vectors.pin; env -u LANG -u LANGUAGE -u LC_ALL TZ=UTC dotnet $T/$CF --vectors "$(sed -n 's/^archived-at //p' $pin)" --expect $pin --report $O/vectors$SUF.tsv; }
f_fuzz_wide() { dotnet $T/$SC --fuzz-wide src/tests/corpus/parse-1 --seeds docs/evidence/sjl-13-001/inputs/fuzz-seeds.txt --findings $O/fuzz/wide-findings$SUF; }
f_fuzz_slice() { dotnet $T/$SC --fuzz src/tests/corpus/js-1/source --seed $FSEED --iterations 2000; }
suite_extract() { # the pinned suite, its digest checked against test262.pin, under the build folder
  local want got; want=$(sed -n 's/^archive-sha256 //p' $T/src/tests/conformance/pins/test262.pin); got=$(sha256sum $T/src/tests/conformance/pins/$PIN.tar.gz | cut -d' ' -f1)
  echo "suite archive sha256 $got, test262.pin archive-sha256 $want" >> $O/archive.txt
  [ -n "$want" ] && [ "$want" = "$got" ] || { note "suite digest mismatch"; return 1; }
  mkdir -p $SUITEDIR && tar -xzf $T/src/tests/conformance/pins/$PIN.tar.gz -C $SUITEDIR
  echo "suite extracted: $(find $SUITE -type f | wc -l) files at $SUITE" >> $O/archive.txt
}
fuzz_all() {
  mkdir -p $O/fuzz
  step fuzz-wide f_fuzz_wide
  cp $L/fuzz-wide.out.txt $O/fuzz/fuzz-wide.log; cp $L/fuzz-wide.err.txt $O/fuzz/fuzz-wide.stderr.txt
  for FSEED in 1 2 3 4; do
    step fuzz-slice-$FSEED f_fuzz_slice
    cp $L/fuzz-slice-$FSEED.out.txt $O/fuzz/fuzz-slice-$FSEED.log; cp $L/fuzz-slice-$FSEED.err.txt $O/fuzz/fuzz-slice-$FSEED.stderr.txt
  done
  { echo "# findings after the sessions, $(date -u +%FT%TZ)"
    echo "wide --findings $O/fuzz/wide-findings: $( [ -d $O/fuzz/wide-findings ] && find $O/fuzz/wide-findings -type f | wc -l || echo absent) files"
    ( cd $T && find . -maxdepth 6 -name '*fuzz-findings*' | while read d; do echo "in-tree: $d, $(find "$d" -type f | wc -l) files"; done )
    echo "end of list"; } > $O/fuzz/fuzz-findings.txt
  ( cd $T && find . -maxdepth 6 -type d -name '*fuzz-findings*' -prune -exec cp -r {} $O/fuzz/ \; )
}
common_head() { # archive, build (35c: a failed build kept and built once more in the same tree), binaries
  mkdir -p $O $L; : > $O/steps.tsv
  note "start $SIDE $COMMIT pid $$"
  archive $COMMIT $T $O || exit 3
  step build f_build; local rc=$?
  if [ $rc -ne 0 ] && [ "$(cat $L/build-rerun.exit.txt 2>/dev/null)" != 0 ]; then note "STOP: the build failed twice"; exit 5; fi
  local lab=build; [ $rc -ne 0 ] && lab=build-rerun
  grep -E 'warning [A-Z]+[0-9]+' $L/$lab.out.txt | sed "s|$T/||g; s/^ *//" | LC_ALL=C sort -u > $O/build-warnings.txt
  grep -E '^ +[0-9]+ (Warning|Error)\(s\)' $L/$lab.out.txt | tail -2 > $O/build-summary.txt
  gzip -9n -c $L/build.out.txt > $O/build.log.gz
  for p in SliceCompiler Conformance Cli; do ( cd $T/src/compositions/Broiler.VM.Composition.JavaScript.$p/bin/Release/net10.0 && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/binaries-$p.sha256; done
}
