#!/usr/bin/env bash
# ctl-lib.sh: shared definitions of W1-8, the controls of bundle sjl-15-001 at window 1 (brief-w1-13-controls.md).
# Sourced inside a run that SCRATCH/sjl-rest/s2/ev2/scripts/run.sh holds (lock, hard idle gate, machine record), via
# wrapc.sh. It sources the judged runs' ev/notes/scripts/lib.sh UNCHANGED for its environment (PATH, DOTNET_ROOT,
# no build servers), its paths and its step()/one() (answer 35c: a step that should succeed and fails is run once more on
# the same binaries, both kept, failures.txt). A control step whose failure is the control's point is run once by
# once() below, with no automatic rerun; whether the control showed what its rule line requires is checked by a
# scripted test after it, and only if it did not is it rerun once on the same binaries (answer 35c; brief, Decision
# points), both kept.
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes/scripts/lib.sh
NC=$EV/notes-c; NCS=$NC/scripts; CO=$EV/controls; CB=/home/user/w1-ctl-build; AB=/home/user/w1-after-build; AP=$AB/tree
ARMALIST=$EV/after/armA-binaries-in-tree.sha256
once() { # once <label> <function>: one run of a step whose nonzero exit may be the control's answer; no rerun here
  local lab=$1 fn=$2 rc
  note "start $lab ($(free_mib) MiB free)"
  one "$lab" "$fn"; rc=$?  # $SUF as the caller set it (fix 1, after control B: v1 reset it here, so a rerun's outputs named with $SUF overwrote the first's)
  note "end $lab rc=$rc (run once; a nonzero exit here is not read as a failure by itself)"
  return $rc
}
fullsize() { git -C $REPO ls-tree -r -l $1 | awk '{s+=$4} END{printf "%d", s/1048576+1}'; }
filelist() { ( cd $1 && find . -type f -not -path '*/bin/*' -not -path '*/obj/*' -print0 | LC_ALL=C sort -z | xargs -0 sha256sum ); }
archive_ctl() { # archive_ctl <commit> <tree> <out>: a git archive of the commit without docs/evidence/ but
  # docs/evidence/sjl-13-001/inputs/ (plan W1-8; PR-5's development-tree shape), with lib.sh's floor unchanged:
  # 8192 MiB plus the tree's size free before the archive (the WHOLE commit's blob size, lib.sh's figure, which is
  # larger than this partial tree's), and 8192 after it.
  local c=$1 t=$2 o=$3 need sz f
  sz=$(fullsize $c); need=$((8192 + sz)); f=$(free_mib)
  echo "$(date -u +%FT%TZ) before the archive of $t: $f MiB free; the floor is 8192 MiB plus the tree's size ($sz MiB, the whole commit's, lib.sh's figure) = $need" >> $o/disk.txt
  [ "$f" -ge "$need" ] || { note "STOP: $f MiB free, under $need before the archive"; return 3; }
  [ ! -e $t ] || { note "REFUSED: $t exists"; return 3; }
  mkdir -p $t
  git -C $REPO archive --format=tar $c -- . ':(exclude)docs/evidence' | tar -xf - -C $t || return 4
  git -C $REPO archive --format=tar $c -- docs/evidence/sjl-13-001/inputs | tar -xf - -C $t || return 4
  local base=$(basename $t)
  {
    echo "commit $(git -C $REPO rev-parse $c)"; echo "tree $(git -C $REPO rev-parse $c^{tree})"
    echo "mode partial: git archive of the commit without docs/evidence/ but docs/evidence/sjl-13-001/inputs/ (plan W1-8)"
    echo "made $(date -u +%FT%TZ)"
    echo "command git -C $REPO archive --format=tar $c -- . ':(exclude)docs/evidence' | tar -xf - -C $t; and the same for docs/evidence/sjl-13-001/inputs"
    echo "files-owed $( { git -C $REPO ls-tree -r --name-only $c | grep -v '^docs/evidence/'; git -C $REPO ls-tree -r --name-only $c docs/evidence/sjl-13-001/inputs; } | wc -l)"
    echo "extracted-files $(cd $t && find . -type f -o -type l | wc -l)"
    echo "du-mib $(du -sm $t | cut -f1)"
    echo "content-sha256 $(treedigest $t) (lib.sh's treedigest: sha256 of sha256sum over every file, C-sorted, bin/ and obj/ excluded)"
  } > $o/archive-$base.txt
  filelist $t > $o/clean-$base.files.sha256
  f=$(free_mib); echo "$(date -u +%FT%TZ) after the archive of $t, before the build: $f MiB free" >> $o/disk.txt
  [ "$f" -ge 8192 ] || { note "STOP: $f MiB free after the archive, under 8192 before the build"; return 3; }
  return 0
}
revert_files() { # revert_files <tree> <clean-list> <label>: the reverted tree's file list (bin/ and obj/ excluded)
  # against the clean archive's, written to $O/<label>-revert-files.txt, last line "equal" or "DIFFERS"
  local t=$1 clean=$2 lab=$3
  filelist $t > $O/$lab-reverted.files.sha256
  { echo "# $lab: the reverted tree's file list (bin/ and obj/ excluded) against the clean archive's ($(basename $clean)), $(date -u +%FT%TZ)"
    diff $clean $O/$lab-reverted.files.sha256 && echo "equal ($(wc -l < $clean) files)" || echo "DIFFERS"; } > $O/$lab-revert-files.txt
  tail -1 $O/$lab-revert-files.txt
}
revert_build() { # revert_build <tree> <label>: the reverted tree moved to W1-7R's build path (so the embedded pdb path is
  # W1-7R's), bin/ and obj/ removed, the solution built as W1-7R built it (lib.sh's f_build), the slice compiler's binaries
  # listed in W1-7R's arm A format and compared with ev/after/armA-binaries-in-tree.sha256 (08926095...). T is then the
  # moved tree, for the control's own reverted checks; the caller deletes $AB.
  local t=$1 lab=$2 rc
  [ ! -e $AB ] || { note "REFUSED: $AB exists"; return 3; }
  mkdir -p $AB && mv $t $AP || return 4
  find $AP -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
  echo "$(date -u +%FT%TZ) $lab reverted tree moved to $AP, bin/ obj/ removed; content-sha256 $(treedigest $AP)" >> $O/$lab-revert-build.txt
  T=$AP
  local sz=$(fullsize $AFTER) f=$(free_mib)
  echo "$(date -u +%FT%TZ) before the reverted build: $f MiB free; the floor is 8192 MiB plus the tree's size ($sz MiB) = $((8192 + sz))" >> $O/disk.txt
  [ "$f" -ge $((8192 + sz)) ] || { note "STOP: $f MiB free, under $((8192 + sz)) before the reverted build"; return 3; }
  step $lab-reverted-build f_build; rc=$?
  ( cd $T/$SCP/bin/Release/net10.0 && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/$lab-reverted-binaries-SliceCompiler.sha256
  { echo "list sha256 $(sha256sum < $O/$lab-reverted-binaries-SliceCompiler.sha256 | cut -d' ' -f1), W1-7R arm A list sha256 $(sha256sum < $ARMALIST | cut -d' ' -f1)"
    diff $ARMALIST $O/$lab-reverted-binaries-SliceCompiler.sha256 && echo "equal to W1-7R's arm A list ($(wc -l < $ARMALIST) files)" || echo "DIFFERS from W1-7R's arm A list"; } >> $O/$lab-revert-build.txt
  tail -1 $O/$lab-revert-build.txt
  return $rc
}
begin() { # begin <control>: the control's output folder, status and steps files
  O=$CO/$1; L=$O/logs; ST=$O/status.txt; mkdir -p $O $L; : > $O/steps.tsv
  note "start control $1 pid $$; $(free_mib) MiB free"
  { echo "machine: nproc $(nproc), sdk $(dotnet --version), $(. /etc/os-release; echo $PRETTY_NAME), $(uname -srm)"; } > $O/machine.txt
}
finish() { # finish: every build tree of this stage deleted; the output folder's hash list
  rm -rf $CB $AB
  note "build trees deleted ($CB, $AB): $(ls -d $CB $AB 2>/dev/null | wc -l) remain; $(free_mib) MiB free"
  ( cd $O && find . -type f ! -name hashes.txt | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/hashes.txt
  echo DONE > $O/DONE
}
