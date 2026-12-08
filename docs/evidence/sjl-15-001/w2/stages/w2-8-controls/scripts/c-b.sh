#!/usr/bin/env bash
# c-b.sh: W2-8, control B at window 2 (R0:145; reading PR-W2-13: retaken on the window-2 base report). DRAFT of
# 2026-12-07, revised after review (from window 1's c-b.sh as v-b.sh reran it). One locked run (run.sh, wrapc-w2.sh).
# No build, no tree, no code change, nothing to revert: the comparison tool and the corpus manifest come from the base
# by a two-file git archive. Predeclared shown text: predeclared-controls.md, control B (checks B-1 to B-7).
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes-c/scripts/ctl-lib-w2.sh
begin b
T=$O; fetch_tool $BASE || { note "STOP: the tool could not be fetched as predeclared"; finish; exit 3; }
CMP=$O/tools/eng/compare-parse-corpus.py; M=$O/tools/src/tests/corpus/parse-1/corpus.manifest
{ echo "copy made from W2-6's base run 1: $W26_BASE_RUN1 sha256 $(sha256sum < $W26_BASE_RUN1 | cut -d' ' -f1)"
  ( cd $O/tools && sha256sum eng/compare-parse-corpus.py src/tests/corpus/parse-1/corpus.manifest ); } > $O/inputs.txt

f_make() { python3 -I $CMP control $W26_BASE_RUN1 $O/control-mode$X.tsv.gz; }
f_code() { python3 -I $NCS/diagcode-w2.py $O/control-mode$X.tsv.gz $O/part-b-control$X.tsv.gz; }
f_identity() { python3 -I $CMP identity $W26_BASE_RUN1 $O/part-b-control$X.tsv.gz --manifest $M --no-census --out $O/part-b-control-identity$X.tsv; }

run_b() { step control-make$X f_make && step control-code$X f_code && ans control-identity$X f_identity; }

evaluate_b() {
  local I=$O/part-b-control-identity$X.tsv keys
  check B-1 "identity exits 1 (its answer that something differs; answer 37b)" exit_is control-identity$X 1
  check B-2 "no incomplete row" has_line $I "# incomplete 0 (crashed, or not compiled outside reading 2, on either side)"
  check B-3 "three differences" has_line $I "# differences 3, every one unclassified until the bundle lists it with a class"
  check B-4 "all three in B1" has_line $I "# by sub-population B1 3, B2 0, B3 0, B4 0, B5 0"
  check B-5 "one outcome, one artifact, one diagnostics" has_line $I "# by what differs outcome 1, artifact 1, diagnostics 1, note 0, bindings 0, messages 0, specifiers 0"
  check B-6 "three data rows, each unclassified" test "$(grep -v '^#' $I | tail -n +2 | awk -F'\t' '$8 == "unclassified"' | wc -l)" = 3 -a "$(grep -v '^#' $I | tail -n +2 | wc -l)" = 3
  # B-7: the three rows are the three compilations the two notes name (control mode's hash and flip, diagcode's code)
  keys=$( { zcat $O/part-b-control$X.tsv.gz | grep '^# control' ; } | grep -oE '[A-Z][0-9]+ B1 [a-z0-9-]+ bytecode' | LC_ALL=C sort -u)
  check B-7 "the rows are the compilations the notes name" test "$keys" = "$(grep -v '^#' $I | tail -n +2 | awk -F'\t' '{print $1" "$2" "$3" "$4}' | LC_ALL=C sort -u)"
  { echo "# control B, $(date -u +%FT%TZ)$( [ -n "$X" ] && echo " ($X)")"
    echo "identity exit $(cat $L/control-identity$X.exit.txt 2>/dev/null)"
    grep -E '^# (incomplete|differences|by sub-population|by what differs|B4 differences|census)' $I
    grep -v '^#' $I; zcat $O/part-b-control$X.tsv.gz | grep '^# control'
    cat $O/shown-checks$X.txt; } > $O/shown$X.txt
}

measure run_b evaluate_b
for f in $O/part-b-control-identity*.tsv; do [ -e "$f" ] && gzip -9n "$f"; done
final_rc; rc=$?
finish
exit $rc
