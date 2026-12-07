#!/usr/bin/env bash
# c-s.sh: W2-8, part S's control (R0:172; R16b:87-88). DRAFT of 2026-12-07, revised after review. One locked run. No
# build, no tree, no code change, nothing to revert. A copy of the window-2 base report (W2-6's run 1) and of its census
# over parse-1's inputs, with the three changes sctl.py makes (its picks skip every B4 input of the dated file
# 2026-12-04c's admitted list), compared with the base's own by compare-parse-corpus.py identity, the census pairs
# included (the inputs census changed, the suite's census unchanged). The tool and the corpus manifest come from the
# base by a two-file git archive. Predeclared shown text: predeclared-controls.md, control S (checks S-1 to S-8).
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes-c/scripts/ctl-lib-w2.sh
begin s
T=$O; fetch_tool $BASE || { note "STOP: the tool could not be fetched as predeclared"; finish; exit 3; }
fetch_admitted || { note "STOP: the admitted list could not be fetched"; finish; exit 4; }
CMP=$O/tools/eng/compare-parse-corpus.py; M=$O/tools/src/tests/corpus/parse-1/corpus.manifest
{ for f in $W26_BASE_RUN1 $W26_CENSUS_INPUTS $W26_CENSUS_TEST; do echo "$(sha256sum < $f | cut -d' ' -f1) $f"; done
  ( cd $O/tools && sha256sum eng/compare-parse-corpus.py src/tests/corpus/parse-1/corpus.manifest ); } > $O/inputs.txt

f_make() { python3 -I $NCS/sctl.py $W26_BASE_RUN1 $W26_CENSUS_INPUTS $O/tools/$ADMITTED $O/part-s-control$X.tsv.gz $O/census-inputs-control$X.txt; }
f_identity() { python3 -I $CMP identity $W26_BASE_RUN1 $O/part-s-control$X.tsv.gz --manifest $M --census $W26_CENSUS_INPUTS $O/census-inputs-control$X.txt --census $W26_CENSUS_TEST $W26_CENSUS_TEST --out $O/part-s-control-identity$X.tsv; }

run_s() { step control-make$X f_make && ans control-identity$X f_identity; }

evaluate_s() {
  local I=$O/part-s-control-identity$X.tsv rows
  rows=$(grep -v '^#' $I | tail -n +2)
  check S-1 "identity exits 1 (its answer; answer 37b)" exit_is control-identity$X 1
  check S-2 "no incomplete row" has_line $I "# incomplete 0 (crashed, or not compiled outside reading 2, on either side)"
  check S-3 "two B4 rows" has_line $I "# differences 2, every one unclassified until the bundle lists it with a class"
  check S-4 "both in B4" has_line $I "# by sub-population B1 0, B2 0, B3 0, B4 2, B5 0"
  check S-5 "one bindings, one messages" has_line $I "# by what differs outcome 0, artifact 0, diagnostics 0, note 0, bindings 1, messages 1, specifiers 0"
  check S-6 "the third difference: census 1 (parse-1's inputs) differs from line 1" grep -qE '^# census 1 DIFFERS from line 1 \(' $I
  check S-7 "census 2 (the suite's test/) identical" grep -qE '^# census 2 identical, byte for byte \(' $I
  check S-8 "the two rows are the compilations sctl's note names, each unclassified, shape B4" test "$(echo "$rows" | awk -F'\t' '$8 == "unclassified" && $9 == "B4" {print $1" "$2" "$3" "$4}' | LC_ALL=C sort)" = "$(zcat $O/part-s-control$X.tsv.gz | grep '^# control' | grep -oE '[A-Z][0-9]+ B4 [a-z]+ slice' | LC_ALL=C sort)"
  { echo "# control S, $(date -u +%FT%TZ)$( [ -n "$X" ] && echo " ($X)")"
    echo "identity exit $(cat $L/control-identity$X.exit.txt 2>/dev/null)"
    grep -E '^# (incomplete|differences|by sub-population|by what differs|B4 differences|census)' $I
    echo "$rows"; zcat $O/part-s-control$X.tsv.gz | grep '^# control'
    diff $W26_CENSUS_INPUTS $O/census-inputs-control$X.txt
    cat $O/shown-checks$X.txt; } > $O/shown$X.txt
}

measure run_s evaluate_s
for f in $O/part-s-control-identity*.tsv; do [ -e "$f" ] && gzip -9n "$f"; done
final_rc; rc=$?
finish
exit $rc
