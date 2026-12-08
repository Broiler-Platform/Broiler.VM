#!/usr/bin/env bash
# c-d.sh <1|2>: W2-8, part D's two window-2 controls (R0:207 as R16:146-151 revised it; R16:163-164 "every control
# is refused"; reading PR-W2-19, "each built and its architecture tests run once"), each its own locked run on its own
# dev-form archive of the after commit (DRAFT of 2026-12-07, revised after review; from window 1's c-d.sh as v-d.sh
# reran it):
#   1: patches/ControlI5SliceParser.cs (the type SliceParser declared again, with its deleted member Diagnostics);
#   2: patches/ControlI5SliceIdentifierReference.cs (the positional record SliceIdentifierReference declared again).
# The file is placed in the compiler project and THE SOLUTION IS BUILT (Broiler.VM.slnx, Release, as W2-7 built): the
# architecture test project references no profile assembly (its csproj :73-76; rule A11, :40-42), so `dotnet test` of
# it alone would never compile the control file (review finding 2; window 1's c-d.sh had the same form, v-d.sh:3).
# Then the I5 tests run once with --no-build and a trx; then the file is removed, the file list compared with the clean
# archive's, the reverted tree built at W2-7's path, its slice compiler binaries compared with W2-7's arm A list, and
# the I5 tests run again with --no-build. Predeclared shown text: predeclared-controls.md, controls D1 and D2 (checks
# D-1 to D-5, R-1 to R-3).
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes-c/scripts/ctl-lib-w2.sh
case "${1:-}" in
  1) CTL=ControlI5SliceParser.cs; TYPE=SliceParser ;;
  2) CTL=ControlI5SliceIdentifierReference.cs; TYPE=SliceIdentifierReference ;;
  *) echo "usage: c-d.sh 1|2" >&2; exit 2 ;;
esac
DN=$1
begin d$DN
T=$CB/d$DN; archive_ctl $AFTER $T $O || { finish; exit 3; }
CF=src/Broiler.VM.Profile.JavaScript.Compiler/$CTL
[ ! -e $T/$CF ] || { note "STOP: $CF exists in the archive"; finish; exit 4; }
grep -q "\"member\": \"Broiler.VM.Profile.JavaScript.Compiler.$TYPE\"" $T/src/tests/Broiler.VM.Architecture.Tests/retired-members.json \
  && echo "register row present: Broiler.VM.Profile.JavaScript.Compiler.$TYPE" > $O/register-row.txt \
  || { note "STOP: no register row for $TYPE"; finish; exit 4; }
cp $NCS/patches/$CTL $T/$CF; cp $NCS/patches/$CTL $O/
FILTER="FullyQualifiedName~I5RetiredDuplicatesRuleTests"
f_i5() { mkdir -p $O/rule-messages$X; env BROILER_RULE_MESSAGES=$O/rule-messages$X dotnet test src/tests/Broiler.VM.Architecture.Tests -c Release --no-build --nologo --disable-build-servers --filter "$FILTER" --results-directory $O/results$X --logger "console;verbosity=normal" --logger "trx;LogFileName=i5-control$X.trx"; }
f_i5r() { mkdir -p $O/rule-messages-reverted; env BROILER_RULE_MESSAGES=$O/rule-messages-reverted dotnet test src/tests/Broiler.VM.Architecture.Tests -c Release --no-build --nologo --disable-build-servers --filter "$FILTER" --results-directory $O/results-reverted --logger "console;verbosity=normal" --logger "trx;LogFileName=i5-reverted.trx"; }

TNO='I5RetiredDuplicatesRuleTests.I5_No_Retired_Member_Is_Declared_Again'
TYES='I5RetiredDuplicatesRuleTests.I5_A_Retired_Member_Declared_Again_Is_Reported'
PREFIX='src/Broiler.VM.Profile.JavaScript.Compiler/Control'   # 50 characters: xUnit shows a string that far (window 1)
row() { awk -F'\t' -v t="$2" 'index($1, t) == length($1) - length(t) + 1' "$1"; }   # row <trx lines> <test name suffix>
d_1() { exit_is build 0 && [ "$(grep -c 'error CS' $L/build.out.txt)" = 0 ]; }
d_2() { row $O/i5-control$X.trx.txt $TNO | awk -F'\t' '$2 == "Failed"' | grep -qF 'Assert.Empty() Failure'; }
d_3() { row $O/i5-control$X.trx.txt $TNO | grep -qF "\"$PREFIX"; }
d_4() { row $O/i5-control$X.trx.txt $TYES | awk -F'\t' '$2 == "Passed"' | grep -q .; }
d_5() { [ "$(wc -l < $O/i5-control$X.trx.txt)" = 2 ]; }
r_3() { [ "$(awk -F'\t' '$2 == "Passed"' $O/i5-reverted.trx.txt | wc -l)" = 2 ] && [ "$(wc -l < $O/i5-reverted.trx.txt)" = 2 ]; }

run_d() { ans i5$X f_i5; }
evaluate_d() {
  python3 -I $NCS/trx.py $(ls $O/results$X/i5-control$X.trx 2>/dev/null || echo /dev/null) > $O/i5-control$X.trx.txt 2> $O/i5-control$X.trx.err
  check D-1 "the copy with the control file built: the solution build exited 0 with no error CS" d_1
  check D-2 "I5_No_Retired_Member_Is_Declared_Again failed at its Assert.Empty (I5 refused a declaration)" d_2
  check D-3 "the refused declaration is in the control file (its path, as far as xUnit prints it)" d_3
  check D-4 "I5_A_Retired_Member_Declared_Again_Is_Reported passed" d_4
  check D-5 "two I5 tests ran" d_5
  { echo "# control D$DN ($TYPE), $(date -u +%FT%TZ)$( [ -n "$X" ] && echo " ($X)")"
    echo "build exit $(cat $L/build.exit.txt); dotnet test exit $(cat $L/i5$X.exit.txt) (its answer: the control makes a test fail; answer 37b)"
    cat $O/i5-control$X.trx.txt
    grep -E 'Assert\.|Collection|Total tests|Passed:|Failed:|Test Run' $L/i5$X.out.txt | sed 's/^ *//' | cut -c1-300
    echo "data: elements xUnit printed in the collection: $(row $O/i5-control$X.trx.txt $TNO | grep -oF "\"$PREFIX" | wc -l)"
    cat $O/shown-checks$X.txt; } > $O/shown$X.txt
}

if step build f_build; then
  warnings $L/build.out.txt > $O/build-warnings.txt
  measure run_d evaluate_d
else
  stopped_before_measure "the build of the copy with the control file"
fi

# ---- the revert, and its check (window 1's form); made whatever the measuring gave ----
X=""
rm -f $T/$CF
revert_files $T d$DN
if revert_build $T d$DN; then
  step i5-reverted f_i5r
  python3 -I $NCS/trx.py $O/results-reverted/i5-reverted.trx > $O/i5-reverted.trx.txt 2> $O/i5-reverted.trx.err
fi
check R-1 "the reverted tree's file list equals the clean archive's" grep -qE '^equal \(' $O/d$DN-revert-files.txt
check R-2 "the reverted build's slice compiler binaries equal W2-7's arm A list" grep -qE "^equal to W2-7's arm A list" $O/d$DN-revert-build.txt
check R-3 "both I5 tests pass on the reverted build" r_3
{ echo "# D$DN's revert, $(date -u +%FT%TZ)"; cat $O/d$DN-revert-files.txt $O/d$DN-revert-build.txt $O/i5-reverted.trx.txt 2>/dev/null
  grep -E '^(PASS|FAIL) R-' $O/shown-checks.txt; } > $O/revert.txt
final_rc; rc=$?
finish
exit $rc
