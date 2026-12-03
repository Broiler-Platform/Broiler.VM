#!/usr/bin/env bash
# w16-base.sh: W1-6, bundle sjl-15-001's judged local runs of window 1 at the base 61a9c37f (plan W1-6). ONE run.sh
# invocation wraps this whole script (PR-31: the lock and the gate held from the first step to the last; no other
# stage's build lands inside it). A clean git archive of the base, docs/ included (PR-5), under /home/user/w1-base-build/;
# the solution built in Release; then, each a step (lib.sh; answer 35c's rerun on a failure):
#   D  dotnet test of Broiler.VM.Architecture.Tests with BROILER_RULE_MESSAGES (R0:207; read, not judged), first, on the
#      untouched tree; checks --checks --verbose once; B/S --parse-corpus B1..B5 run 1, one worker (R0:143), --census over
#      parse-1's inputs and the pinned suite's test/ (R0:169-170); E the vectors at the pin (revision 44, R0:217-218);
#   F  both fuzz sessions (R0:235, sjl-13-001's part G: --fuzz-wide with the seeds file, --fuzz seeds 1-4 x 2000);
#   G  the twins' bisect (R0:245), retained as ev/base/fuel-parity.log (rehearsal/scripts/twins.py, = s2/ev1's);
#   J  arm B's binaries (the slice compiler's Release output) moved to /home/user/w1-armB/net10.0 and kept; the tree
#      and everything else deleted.
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes/scripts/lib.sh
SIDE=base; COMMIT=$BASE; B=/home/user/w1-base-build; T=$B/tree; O=$EV/base; L=$O/logs; ST=$O/status.txt
SUITEDIR=$B/suite; SUITE=$SUITEDIR/$PIN
common_head
step partd f_partd
cp $L/partd.out.txt $O/rules/test.log; grep -E '^ *(Total tests|Passed|Failed|Skipped):' $L/partd.out.txt > $O/rules/test-summary.txt
grep -E '^ *Failed [A-Za-z]' $L/partd.out.txt > $O/rules/failed-tests.txt
step checks f_checks
sed "s|$T/||g" $L/checks.out.txt > $O/checks.txt; [ -f $L/checks-rerun.out.txt ] && sed "s|$T/||g" $L/checks-rerun.out.txt > $O/checks-rerun.txt
step parse-corpus-run1 f_pc1
step census-inputs f_census_inputs
sed "s|$T/||g" $L/census-inputs.out.txt > $O/census-inputs.txt
if suite_extract; then
  step census-test f_census_test
  sed "s|$SUITE/||g" $L/census-test.out.txt > $O/census-test.txt
  rm -rf $SUITEDIR
fi
step vectors f_vectors
fuzz_all
mkdir -p $O/twins
f_twins() { python3 -I $RH/scripts/twins.py base $T $O/fuel-parity$SUF.log $O/twins/attempts$SUF.log; }
step twins f_twins
# J: arm B's binaries, hashed before and after the move, kept with no source tree
mkdir -p /home/user/w1-armB
( cd $T/$SCP/bin/Release/net10.0 && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/armB-binaries-in-tree.sha256
mv $T/$SCP/bin/Release/net10.0 $ARMB
( cd $ARMB && sha256sum -c --quiet $O/armB-binaries-in-tree.sha256 ) && echo "arm B moved to $ARMB, every file's sha256 unchanged ($(wc -l < $O/armB-binaries-in-tree.sha256) files, $(du -sm $ARMB | cut -f1) MiB)" > $O/armB.txt || echo "ARM B HASH CHECK FAILED" > $O/armB.txt
note "$(cat $O/armB.txt)"
# the archive's files that differ after every step (expected: none of the archive's files)
{ echo "archive files that differ from the archive after every step:"; ( cd $T && zcat $O/tree.sha256.gz | sha256sum -c 2>&1 | grep -v ': OK$' ); echo end; } > $O/tree-compare.txt
for j in $O/journal/*.journal; do [ -f "$j" ] && gzip -9nf "$j"; done
gzip -9nf $O/vectors*.tsv 2>/dev/null
rm -rf $B; note "tree $B deleted; $(free_mib) MiB free"
( cd $O && find . -type f ! -name hashes.txt ! -path './logs/*' | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/hashes.txt
echo DONE > $O/DONE
