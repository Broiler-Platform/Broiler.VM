#!/usr/bin/env bash
# a-run-w2.sh <side> <mode>: one locked run of W2-8b (brief-w2-8b.md Parts 3 and 4; readings in notes-a/predeclared.md).
#   side: base (2e41affb) or after (4e86bdb4); mode: c (part A's C4 (c') re-runs and the data of every row outside C4)
#   or e (C4 (e): the rows listed in part-a-local/e-owed.tsv once more, wall clock 50000 ms).
# Window 1's a-run.sh (W1-8b, 82990052:docs/evidence/sjl-15-001/stages/w1-8b-part-a/scripts/, scratch copy
# SCRATCH/sjl-rest/w1/ev/notes-a/scripts/a-run.sh) adapted: lib-w2.sh (W2-6's, hash-checked by wrap-w28b.sh) in place
# of lib.sh, window 2's folders (/home/user/w2-a-build, ev/part-a-local, ev/notes-a/rows.tsv), the binaries compared with
# W2-6's (base) and W2-7's (after) lists, and hashes.txt written AFTER status.txt's last line (W1-8b's own-script item 1,
# brief: "Write hashes.txt after the last line of status.txt"). Steps: archive (lib-w2.sh's archive(): a clean git
# archive of the whole commit, docs/ included, PR-5; floor 8192 MiB plus the tree's size before it, 8192 after it),
# the pinned suite (suite_extract(): its sha256 checked against test262.pin), the conformance root built alone in
# Release, its binaries listed and compared, then one process per row and variant, sequentially; then the build folder
# deleted and the outputs hashed. It reads no verdict and decides nothing.
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes/scripts/lib-w2.sh
SIDE=$1; MODE=$2
case $SIDE in base) COMMIT=$BASE;; after) COMMIT=$AFTER;; *) echo "side?"; exit 2;; esac
case $MODE in c) O=$EV/part-a-local/$SIDE; WALL=5000;; e) O=$EV/part-a-local/$SIDE-e; WALL=50000;; *) echo "mode?"; exit 2;; esac
NA=$EV/notes-a; ROWS=$NA/rows.tsv; FUEL=100000000
B=/home/user/w2-a-build; T=$B/tree; SUITEDIR=$B/suite; SUITE=$SUITEDIR/$PIN
L=$O/logs; ST=$O/status.txt
BIN=$CFP/bin/Release/net10.0/Broiler.VM.Composition.JavaScript.Conformance
CONTENT=46d54f57ae3a4803c6ebc5f4625dd4b417254ed65058836732f182801e1cfe93
[ ! -e $O ] || { echo "REFUSED: $O exists"; exit 3; }
mkdir -p $O $L $O/reports; : > $O/steps.tsv
note "start $SIDE mode $MODE commit $COMMIT pid $$; $(free_mib) MiB free"
echo "machine: nproc $(nproc), sdk $(dotnet --version), $(. /etc/os-release; echo $PRETTY_NAME), $(uname -srm)" > $O/machine.txt
[ ! -e $B ] || { note "REFUSED: $B exists"; exit 3; }
mkdir -p $B
archive $COMMIT $T $O || { rm -rf $B; note "build folder $B deleted after the archive step stopped"; exit 3; }
note "archive made; $(free_mib) MiB free"
( cd $T && suite_extract ) || { note "STOP: suite extraction failed"; rm -rf $B; exit 4; }
note "suite extracted; $(free_mib) MiB free"

f_cfbuild() { dotnet build $CFP/Broiler.VM.Composition.JavaScript.Conformance.csproj -c Release --disable-build-servers -nologo; }
step build f_cfbuild; rc=$?
if [ $rc -ne 0 ] && [ "$(cat $L/build-rerun.exit.txt 2>/dev/null)" != 0 ]; then note "STOP: the build failed twice (binaries kept in $B)"; exit 5; fi
lab=build; [ $rc -ne 0 ] && lab=build-rerun
grep -E 'warning [A-Z]+[0-9]+' $L/$lab.out.txt | sed "s|$T/||g; s/^ *//" | LC_ALL=C sort -u > $O/build-warnings.txt
grep -E '^ +[0-9]+ (Warning|Error)\(s\)' $L/$lab.out.txt | tail -2 > $O/build-summary.txt
( cd $T/$CFP/bin/Release/net10.0 && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/binaries-Conformance.sha256
cmpbins() { # cmpbins <reference list> <name>: data only
  local ref=$1 name=$2
  { echo "# this run's conformance binaries ($(wc -l < $O/binaries-Conformance.sha256) files, list sha256 $(sha256sum < $O/binaries-Conformance.sha256 | cut -d' ' -f1)) against $name ($ref: $(wc -l < $ref) files, list sha256 $(sha256sum < $ref | cut -d' ' -f1))"
    LC_ALL=C join -j2 -a1 -a2 -e MISSING -o 0,1.1,2.1 <(LC_ALL=C sort -k2,2 $O/binaries-Conformance.sha256) <(LC_ALL=C sort -k2,2 $ref) | awk '{ s = ($2 == $3) ? "equal" : "DIFFERS"; print s, $1, $2, $3; n[s]++ } END { print "# equal " n["equal"]+0 ", differs " n["DIFFERS"]+0 }'
  } >> $O/binaries-compared.txt
}
case $SIDE in
  base) cmpbins $EV/base/binaries-Conformance.sha256 "W2-6's judged base run's list (ev/base/binaries-Conformance.sha256, whole-solution build)";;
  after) cmpbins $EV/after/binaries-Conformance.sha256 "W2-7's judged after run's list (ev/after/binaries-Conformance.sha256, whole-solution build)";;
esac
[ $MODE = e ] && cmpbins $EV/part-a-local/$SIDE/binaries-Conformance.sha256 "this stage's first run at the same commit (part-a-local/$SIDE/binaries-Conformance.sha256)"
note "built; $(free_mib) MiB free"

# one process: proc <label> <form> <path> <variant>
proc() {
  local lab=$1 form=$2 path=$3 variant=$4 s e rc
  bash $E2/machine.sh > "$L/$lab.machine-sh.txt" 2>&1 < /dev/null
  s=$(date -u +%FT%TZ)
  ( cd $T && $T/$BIN --test262 $SUITE --manifest broiler.javascript.wide --test $path --expect $T/src/tests/conformance/pins/test262.pin \
      --report $O/reports/$lab.report --fuel $FUEL --wall $WALL --form $form ) < /dev/null > "$L/$lab.out.txt" 2> "$L/$lab.err.txt"; rc=$?
  e=$(date -u +%FT%TZ)
  echo "$rc" > "$L/$lab.exit.txt"
  printf '%s\trc=%s\tstarted=%s\tended=%s\tfree-after=%s MiB\tload=%s\n' "$lab" "$rc" "$s" "$e" "$(free_mib)" "$(cut -d' ' -f1-3 /proc/loadavg)" >> "$O/steps.tsv"
  printf '%s %s: cd %s && %s --test262 %s --manifest broiler.javascript.wide --test %s --expect %s --report %s --fuel %s --wall %s --form %s\n' \
    "$s" "$lab" "$T" "$T/$BIN" "$SUITE" "$path" "$T/src/tests/conformance/pins/test262.pin" "$O/reports/$lab.report" "$FUEL" "$WALL" "$form" >> $O/commands.log
}
# answer 35c's failure test for one process (predeclared.md): exit other than 0 or 1, no report, no result row for the
# row's path and variant, or no stdout line naming the pin's content digest
failed() {
  local lab=$1 path=$2 variant=$3 rc
  rc=$(cat $L/$lab.exit.txt)
  [ "$rc" = 0 ] || [ "$rc" = 1 ] || return 0
  [ -f $O/reports/$lab.report ] || return 0
  grep -q -F "result|$path|$variant|" $O/reports/$lab.report || return 0
  grep -q -F "content sha256 $CONTENT" $L/$lab.out.txt || return 0
  return 1
}
row_line() { grep -F "result|$2|$3|" $O/reports/$1.report 2>/dev/null | head -1; }
printf 'id\tform\tvariant\tlabel\trc\twall\tresult row\n' > $O/rows.tsv
runrow() { # runrow <id> <form> <path> <variant>
  local id=$1 form=$2 path=$3 variant=$4 lab="$1-$2"
  note "start $lab ($path [$variant], $form, wall $WALL; $(free_mib) MiB free)"
  proc $lab $form $path $variant
  printf '%s\t%s\t%s\t%s\t%s\t%s\t%s\n' $id $form $variant $lab "$(cat $L/$lab.exit.txt)" $WALL "$(row_line $lab $path $variant)" >> $O/rows.tsv
  if failed $lab $path $variant; then
    note "FAILED $lab rc=$(cat $L/$lab.exit.txt): answer 35c, the same process once more on the same binaries ($lab-rerun)"
    proc $lab-rerun $form $path $variant
    printf '%s\t%s\t%s\t%s\t%s\t%s\t%s\n' $id $form $variant $lab-rerun "$(cat $L/$lab-rerun.exit.txt)" $WALL "$(row_line $lab-rerun $path $variant)" >> $O/rows.tsv
    printf '%s\t%s\trc=%s\trerun rc=%s\tlogs %s/{%s,%s-rerun}.*\n' "$(date -u +%FT%TZ)" "$lab" "$(cat $L/$lab.exit.txt)" "$(cat $L/$lab-rerun.exit.txt)" "$L" "$lab" "$lab" >> $O/failures.txt
  fi
  note "end $lab rc=$(cat $L/$lab.exit.txt)"
}

if [ $MODE = c ]; then
  grep -v '^#' $ROWS | while IFS=$'\t' read -r id cls forms path variant hosted; do
    for form in ${forms//,/ }; do runrow $id $form $path $variant; done
  done
else
  OWED=$EV/part-a-local/e-owed.tsv
  [ -s $OWED ] || { note "STOP: no e-owed.tsv"; rm -rf $B; exit 6; }
  grep -v '^#' $OWED | cut -f1 | while read -r want; do
    grep -v '^#' $ROWS | awk -F'\t' -v w="$want" '$1 == w' | while IFS=$'\t' read -r id cls forms path variant hosted; do
      runrow $id $forms $path $variant
    done
  done
fi

rm -rf $B
note "build folder $B deleted ($(ls -d $B 2>/dev/null | wc -l) remain); $(free_mib) MiB free"
gzip -9n $O/reports/*.report
note "done"
( cd $O && find . -type f ! -name hashes.txt | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/hashes.txt
echo DONE > $O/DONE
