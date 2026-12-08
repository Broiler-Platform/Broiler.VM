#!/usr/bin/env bash
# w26-base.sh: W2-6, bundle sjl-15-001's judged local base run of window 2 at 2e41affb (plan W2-6; brief-w2-6.md).
# ONE run.sh invocation wraps this whole script through wrap-w2.sh (PR-31: the lock /dev/shm/s2-gate.lock and the gate
# held from the first step to the last; nothing by hand inside it). Built from window 1's W1-6R script w16-base.sh
# (committed at 82990052 under docs/evidence/sjl-15-001/stages/w1-6-w1-7-first/scripts/), with lib-w2.sh:
#   a clean full git archive of the base, docs/ included (PR-5), at /home/user/w2-base-build/tree, after df -m / shows
#   8192 MiB plus the tree's size, and 8192 after it (lib's archive()); the machine recorded before every step (PR-3);
#   build  the solution in Release, --disable-build-servers (a failed build kept and built once more, answer 35c);
#   B/S    --parse-corpus B1..B5 run 1, one worker, journal (R0:143, :170; R16:131); --census over parse-1's inputs and
#          over the pinned suite's test/ (its archive's digest checked against test262.pin first);
#   checks --checks --verbose once (part S's SliceSourcePrograms rows as the base holds them, part C's two rows, part H's
#          six suites, the tokenizer row; R16:131, R16b:55);
#   D      dotnet test of Broiler.VM.Architecture.Tests with BROILER_RULE_MESSAGES (R0:207; read, not judged);
#   F      both fuzz sessions (R0:235; read, not judged): --fuzz-wide with the seeds file, --fuzz seeds 1-4 x 2000;
#   twins  answer 39a's twin artifact hashes with arm B (twins-hash.sh; PR-W2-14), a record step, no part G run;
#   J      arm B's binaries (the slice compiler's Release output) moved to /home/user/w2-armB/net10.0, kept for W2-7's part
#          J, listed with hashes; the tree and the suite deleted.
# Also kept, for W2-6b's listing (which reads the base's reports alone): the tree's parse-1 corpus.manifest and js-1
# source.manifest (inputs' identities; frozen files, hashed), copied out before the tree is deleted.
# Every step answers 35c through lib-w2.sh's step(): a failure is rerun once on the same binaries, both kept, listed in
# failures.txt for the owner before judgement. A run that cannot meet the floor stops (exit 3) and reports.
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes/scripts/lib-w2.sh
SIDE=base; COMMIT=$BASE; B=/home/user/w2-base-build; T=$B/tree; O=$EV/base; L=$O/logs; ST=$O/status.txt
SUITEDIR=$B/suite; SUITE=$SUITEDIR/$PIN
[ ! -e $O/steps.tsv ] || { echo "REFUSED: $O already holds a run"; exit 3; }
[ ! -e $ARMB ] || { echo "REFUSED: $ARMB exists"; exit 3; }
common_head
step parse-corpus-run1 f_pc1
step census-inputs f_census_inputs
sed "s|$T/||g" $L/census-inputs.out.txt > $O/census-inputs.txt
if suite_extract; then
  step census-test f_census_test
  sed "s|$SUITE/||g" $L/census-test.out.txt > $O/census-test.txt
  rm -rf $SUITEDIR
else note "suite digest mismatch: census-test not run"; fi
step checks f_checks
sed "s|$T/||g" $L/checks.out.txt > $O/checks.txt; [ -f $L/checks-rerun.out.txt ] && sed "s|$T/||g" $L/checks-rerun.out.txt > $O/checks-rerun.txt
step partd f_partd
cp $L/partd.out.txt $O/rules/test.log; grep -E '^ *(Total tests|Passed|Failed|Skipped):' $L/partd.out.txt > $O/rules/test-summary.txt
grep -E '^ *Failed [A-Za-z]' $L/partd.out.txt > $O/rules/failed-tests.txt
fuzz_all
f_twins_hash() { bash $NS/twins-hash.sh $T/$SC B $O/twins$SUF; }
step twins-hash f_twins_hash
# inputs' identities for the listing (frozen files of the base, copied as the tree holds them)
mkdir -p $O/inputs-identity
cp $T/src/tests/corpus/parse-1/corpus.manifest $O/inputs-identity/parse-1-corpus.manifest
cp $T/src/tests/corpus/js-1/source/source.manifest $O/inputs-identity/js-1-source.manifest
( cd $T && sha256sum src/tests/corpus/parse-1/corpus.manifest src/tests/corpus/js-1/source/source.manifest src/tests/conformance/pins/$PIN.tar.gz ) > $O/inputs-identity/in-tree.sha256
gzip -9n $O/inputs-identity/parse-1-corpus.manifest
# J: arm B's binaries, hashed before and after the move, kept with no source tree
mkdir -p /home/user/w2-armB
( cd $T/$SCP/bin/Release/net10.0 && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/armB-binaries-in-tree.sha256
mv $T/$SCP/bin/Release/net10.0 $ARMB
( cd $ARMB && sha256sum -c --quiet $O/armB-binaries-in-tree.sha256 ) && echo "arm B moved to $ARMB, every file's sha256 unchanged ($(wc -l < $O/armB-binaries-in-tree.sha256) files, $(du -sm $ARMB | cut -f1) MiB)" > $O/armB.txt || echo "ARM B HASH CHECK FAILED" > $O/armB.txt
note "$(cat $O/armB.txt)"
# the archive's files that differ after every step (expected: none of the archive's files)
{ echo "archive files that differ from the archive after every step:"; ( cd $T && zcat $O/tree.sha256.gz | sha256sum -c 2>&1 | grep -v ': OK$' ); echo end; } > $O/tree-compare.txt
for j in $O/journal/*.journal; do [ -f "$j" ] && gzip -9nf "$j"; done
rm -rf $B; note "tree $B deleted; $(free_mib) MiB free"
( cd $O && find . -type f ! -name hashes.txt ! -path './logs/*' | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/hashes.txt
echo DONE > $O/DONE
