#!/usr/bin/env bash
# c-d.sh: W1-8, part D's control at window 1 (R16:146-148, the rule's revision of 2026-11-16, item 6: "the type JsBinder
# declared again, with one of its deleted members, in a scratch copy of the window-1 after commit"; item 7: "every
# control is refused"). A scratch copy (plan W1-8's shape) of the after commit; patches/ControlI5.cs placed at
# src/Broiler.VM.Profile.JavaScript.Compiler/ControlI5.cs (JsBinder declared again, internal sealed, with its member
# AdmitsAnnexB, which the base's JsBinder.cs:269 declared); the I5 rule's tests run as bundle sjl-13-002's I5 control ran
# them (SCRATCH/sjl-rest/s2/ev1/scripts/partd.sh: dotnet test of the architecture tests, which builds them, filter
# I5RetiredDuplicatesRuleTests, BROILER_RULE_MESSAGES to a folder of its own). Then the file removed, the tree's file list
# against the clean archive's, the reverted tree built at W1-7R's path and its slice compiler binaries against W1-7R's
# arm A list, and the I5 tests on the reverted build (--no-build: the solution build built them).
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes-c/scripts/ctl-lib.sh
begin d
T=$CB/d; archive_ctl $AFTER $T $O || exit 3
CLEAN=$O/clean-d.files.sha256; CF5=src/Broiler.VM.Profile.JavaScript.Compiler/ControlI5.cs
cp $NCS/patches/ControlI5.cs $O/ControlI5.cs
[ ! -e $T/$CF5 ] || { note "STOP: $CF5 exists in the clean archive"; exit 4; }
cp $NCS/patches/ControlI5.cs $T/$CF5
echo "$(date -u +%FT%TZ) control placed at $CF5; content-sha256 $(treedigest $T)" > $O/digests.txt
f_i5() { mkdir -p $O/rule-messages$SUF; env BROILER_RULE_MESSAGES=$O/rule-messages$SUF dotnet test src/tests/Broiler.VM.Architecture.Tests -c Release --nologo --disable-build-servers --filter "FullyQualifiedName~I5RetiredDuplicatesRuleTests" --logger "console;verbosity=normal"; }
once i5-control f_i5
lines() { sed "s|$T/||g" $1 | grep -n -E 'JsBinder|AdmitsAnnexB|Passed!|Failed!|Total tests|error CS|Build FAILED|^ +(Passed|Failed) ' > $2; }
shown() { [ "$(cat $L/i5-control$1.exit.txt)" != 0 ] && grep -q 'Failed!' $L/i5-control$1.out.txt && grep -q 'JsBinder' $L/i5-control$1.out.txt && ! grep -q 'error CS' $L/i5-control$1.out.txt; }
sed "s|$T/||g" $L/i5-control.out.txt | gzip -9n > $O/i5-control.log.gz; lines $L/i5-control.out.txt $O/i5-control-lines.txt
if shown ""; then echo "shown: the I5 tests fail (exit $(cat $L/i5-control.exit.txt)) and name JsBinder; no compile error" > $O/shown.txt
else
  echo "NOT shown as stated on the first run (exit $(cat $L/i5-control.exit.txt)); answer 35c: the I5 tests once more on the same tree" > $O/shown.txt
  SUF=-rerun; once i5-control-rerun f_i5; SUF=""
  sed "s|$T/||g" $L/i5-control-rerun.out.txt | gzip -9n > $O/i5-control-rerun.log.gz; lines $L/i5-control-rerun.out.txt $O/i5-control-rerun-lines.txt
  shown -rerun && echo "rerun: shown" >> $O/shown.txt || echo "rerun: NOT shown (exit $(cat $L/i5-control-rerun.exit.txt))" >> $O/shown.txt
fi
# ---- the revert
rm -f $T/$CF5
echo "$(date -u +%FT%TZ) control removed; content-sha256 $(treedigest $T)" >> $O/digests.txt
revert_files $T $CLEAN d
revert_build $T d
f_i5r() { mkdir -p $O/rule-messages-reverted; env BROILER_RULE_MESSAGES=$O/rule-messages-reverted dotnet test src/tests/Broiler.VM.Architecture.Tests -c Release --no-build --nologo --disable-build-servers --filter "FullyQualifiedName~I5RetiredDuplicatesRuleTests" --logger "console;verbosity=normal"; }
once i5-reverted f_i5r
sed "s|$T/||g" $L/i5-reverted.out.txt | gzip -9n > $O/i5-reverted.log.gz; lines $L/i5-reverted.out.txt $O/i5-reverted-lines.txt
echo "reverted build: the I5 tests exit $(cat $L/i5-reverted.exit.txt); $(grep -m1 -E 'Passed!|Failed!' $L/i5-reverted.out.txt | sed 's/^ *//')" >> $O/shown.txt
finish
