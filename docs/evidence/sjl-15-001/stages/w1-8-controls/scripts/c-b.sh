#!/usr/bin/env bash
# c-b.sh: W1-8, part B's control (R0:145): "a copy of the base report with one artifact hash changed, one outcome
# flipped and one diagnostic's code changed, which the comparison must report as three unclassified differences;
# retained with its output". The base report is W1-6R's run 1 (ev/base/parse-corpus-run1.tsv.gz). The tool and the
# manifest come from a scratch git archive (plan W1-8's shape) of the base commit: eng/compare-parse-corpus.py is blob
# 46ecf364 at the tools commit, the base and the after commit (R0:146 "as the tools commit holds it"); the manifest
# "as the base commit holds" it (R0:142). The mode's control (one hash, one outcome flip) and diagcode.py's scripted
# code change (as bundle sjl-13-001's control made its third change by hand) make the copy; identity --no-census
# (as bundles sjl-13-001 and sjl-13-002 took their part B controls) compares the base report with it. If identity does
# not report exactly three differences (artifact 1, outcome 1, diagnostics 1), it is run once more (answer 35c).
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes-c/scripts/ctl-lib.sh
begin b
T=$CB/b; archive_ctl $BASE $T $O || exit 3
CMP=$T/eng/compare-parse-corpus.py; M=$T/src/tests/corpus/parse-1/corpus.manifest; BR=$EV/base/parse-corpus-run1.tsv.gz
{ echo "base report $BR sha256 $(sha256sum < $BR | cut -d' ' -f1) (W1-6R, run 1)"; ( cd $T && sha256sum eng/compare-parse-corpus.py src/tests/corpus/parse-1/corpus.manifest ); echo "compare-parse-corpus.py blob at the base $(git -C $REPO rev-parse $BASE:eng/compare-parse-corpus.py), the tools commit $(git -C $REPO rev-parse 0ef50e22:eng/compare-parse-corpus.py), the after commit $(git -C $REPO rev-parse $AFTER:eng/compare-parse-corpus.py)"; } > $O/inputs.txt
f_make() { python3 -I $CMP control $BR $O/control-mode.tsv.gz; }
step control-make f_make
f_code() { python3 -I $NCS/diagcode.py $O/control-mode.tsv.gz $O/part-b-control.tsv.gz; }
step control-code f_code
{ echo "mode's own comment line, then diagcode.py's:"; zcat $O/part-b-control.tsv.gz | grep '^# control'; } > $O/changes.txt
f_identity() { python3 -I $CMP identity $BR $O/part-b-control.tsv.gz --manifest $M --no-census --out $O/part-b-control-identity$SUF.tsv; }
once control-identity f_identity
shown() { grep -q '^# differences 3,' $O/part-b-control-identity$1.tsv && grep -q '^# by what differs outcome 1, artifact 1, diagnostics 1, note 0, specifiers 0' $O/part-b-control-identity$1.tsv; }
if shown ""; then echo "shown: identity reports 3 differences (outcome 1, artifact 1, diagnostics 1)" > $O/shown.txt
else
  echo "NOT shown as stated on the first run; answer 35c: identity once more on the same inputs" > $O/shown.txt
  SUF=-rerun; once control-identity-rerun f_identity; SUF=""
  shown -rerun && echo "rerun: shown" >> $O/shown.txt || echo "rerun: NOT shown" >> $O/shown.txt
fi
grep '^#' $O/part-b-control-identity.tsv > $O/part-b-control-identity-header.txt
rm -rf $T
finish
