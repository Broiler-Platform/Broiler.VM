#!/usr/bin/env bash
# listing-inputs.sh <folder>: W2-6b, outside every lock, after the base run: the inputs the listing script reads besides
# the base run's reports, taken read-only from git objects (git archive / git show; no working tree is touched):
#   texts/inputs/...  the base commit's parse-1 stored root (src/tests/corpus/parse-1/inputs at 2e41affb)
#   texts/test/...    the pinned suite's test/ (src/tests/conformance/pins/<pin>.tar.gz at 2e41affb, its sha256 checked
#                     against test262.pin's archive-sha256)
#   mapping.tsv       the base commit's frontend-mapping.tsv
#   dated/            the three dated files' admitted lists as the after commit 4e86bdb4 holds them (rule files, frozen)
#   sources.txt       each source's commit, path and blob
set -eu
out=$1
G="git -C /home/user/Broiler.VM"
BASE=2e41affbd2bcb20e09823f260764af64671596b1; AFTER=4e86bdb4a11eee0899967b8c73d12bd502d8df5c
PIN=test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e
[ ! -e "$out" ] || { echo "REFUSED: $out exists"; exit 3; }
mkdir -p "$out/texts" "$out/dated" "$out/suite"
$G archive --format=tar $BASE src/tests/corpus/parse-1/inputs | tar -x -C "$out/suite"
mv "$out/suite/src/tests/corpus/parse-1/inputs" "$out/texts/inputs"; rm -rf "$out/suite/src"
want=$($G show $BASE:src/tests/conformance/pins/test262.pin | sed -n 's/^archive-sha256 //p')
got=$($G cat-file -p $BASE:src/tests/conformance/pins/$PIN.tar.gz | sha256sum | cut -d' ' -f1)
[ "$want" = "$got" ] || { echo "suite archive digest $got differs from test262.pin $want"; exit 4; }
$G cat-file -p $BASE:src/tests/conformance/pins/$PIN.tar.gz | tar -xz -C "$out/suite" $PIN/test
mv "$out/suite/$PIN/test" "$out/texts/test"; rm -rf "$out/suite"
$G show $BASE:src/Broiler.VM.Profile.JavaScript/docs/diagnostics/frontend-mapping.tsv > "$out/mapping.tsv"
for f in 12-04 12-04b 12-04c; do $G show $AFTER:docs/evidence/sjl-15-001/decision-rule-area-revised-2026-$f-admitted.tsv.gz > "$out/dated/decision-rule-area-revised-2026-$f-admitted.tsv.gz"; done
{ echo "made $(date -u +%FT%TZ)"
  echo "texts/inputs: $BASE:src/tests/corpus/parse-1/inputs tree $($G rev-parse $BASE:src/tests/corpus/parse-1/inputs), $(find "$out/texts/inputs" -type f | wc -l) files"
  echo "texts/test: $BASE:src/tests/conformance/pins/$PIN.tar.gz blob $($G rev-parse $BASE:src/tests/conformance/pins/$PIN.tar.gz) sha256 $got (test262.pin archive-sha256 $want), $(find "$out/texts/test" -type f | wc -l) files"
  echo "mapping.tsv: $BASE:src/Broiler.VM.Profile.JavaScript/docs/diagnostics/frontend-mapping.tsv blob $($G rev-parse $BASE:src/Broiler.VM.Profile.JavaScript/docs/diagnostics/frontend-mapping.tsv)"
  for f in 12-04 12-04b 12-04c; do echo "dated/decision-rule-area-revised-2026-$f-admitted.tsv.gz: $AFTER blob $($G rev-parse $AFTER:docs/evidence/sjl-15-001/decision-rule-area-revised-2026-$f-admitted.tsv.gz)"; done
} > "$out/sources.txt"
