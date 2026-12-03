#!/usr/bin/env bash
# w17-after.sh: W1-7, bundle sjl-15-001's judged local runs of window 1 at the after commit 7661ae1e (plan W1-7), all but
# part J. ONE run.sh invocation wraps this whole script (PR-31). A clean git archive of the after commit, docs/
# included (PR-5), under /home/user/w1-after-build/; the solution built in Release; then, each a step (lib.sh; answer
# 35c's rerun on a failure):
#   D  dotnet test of Broiler.VM.Architecture.Tests with BROILER_RULE_MESSAGES (R0:207-209, judged at W1-9), first;
#   checks --checks --verbose once;
#   B/S/C --parse-corpus B1..B5 runs 1 and 2 (one worker) and run 3 (--twice-concurrent: two workers, every input
#      twice, R0:194), --census over parse-1's inputs and the pinned suite's test/; the comparison DATA for W1-9 (no
#      reading): eng/compare-parse-corpus.py identity (base run 1 against after run 1, both census pairs, the differing
#      keys) and determinism (runs 1, 2, 3); then the differing artifacts' bytes at both commits (R0:143, PR-15): the
#      after build's, and the base's from arm B's binaries (the base build, kept from W1-6) over this tree's corpus,
#      byte-identical to the base's (git diff 61a9c37f 7661ae1e over the corpus and pins is empty); each compressed with
#      its digest;
#   E  the vectors at the pin (revision 44); F both fuzz sessions; G the twins at the base's figures and one less
#      (R0:247; base figures from ev/base/fuel-parity.log);
#   I  every JavaScript root (executiononly, slicecompiler, conformance, cli, polyglotcli) in Release, JIT, trimmed and
#      Native AOT, closure listed (pubroot.py), one root at a time, each publish deleted after its run;
#   then arm A's binaries moved to /home/user/w1-armA/net10.0, part J's collector and workloads taken from the after
#   commit by git archive into ev/after/measurement-inputs/, and the tree deleted (part J: w17-j.sh, its own run).
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes/scripts/lib.sh
SIDE=after; COMMIT=$AFTER; B=/home/user/w1-after-build; T=$B/tree; O=$EV/after; L=$O/logs; ST=$O/status.txt
SUITEDIR=$B/suite; SUITE=$SUITEDIR/$PIN; BO=$EV/base
[ -f $BO/DONE ] && [ -d $ARMB ] || { echo "W1-6 not done or arm B missing" >> $ST; exit 3; }
common_head
step partd f_partd
cp $L/partd.out.txt $O/rules/test.log; grep -E '^ *(Total tests|Passed|Failed|Skipped):' $L/partd.out.txt > $O/rules/test-summary.txt
grep -E '^ *Failed [A-Za-z]' $L/partd.out.txt > $O/rules/failed-tests.txt
step checks f_checks
sed "s|$T/||g" $L/checks.out.txt > $O/checks.txt; [ -f $L/checks-rerun.out.txt ] && sed "s|$T/||g" $L/checks-rerun.out.txt > $O/checks-rerun.txt
step parse-corpus-run1 f_pc1
step parse-corpus-run2 f_pc2
step parse-corpus-run3 f_pc3
step census-inputs f_census_inputs
sed "s|$T/||g" $L/census-inputs.out.txt > $O/census-inputs.txt
if suite_extract; then
  step census-test f_census_test
  sed "s|$SUITE/||g" $L/census-test.out.txt > $O/census-test.txt
  rm -rf $SUITEDIR
fi
# ---- comparison data for W1-9 (no reading here), with the after commit's eng/compare-parse-corpus.py (= the tools commit's)
X=$O/compare; mkdir -p $X
CMP=$T/eng/compare-parse-corpus.py; M=$T/src/tests/corpus/parse-1/corpus.manifest
sha256sum $CMP $M | sed "s|$T/||" > $X/tools.sha256
f_identity() { python3 -I $CMP identity $BO/parse-corpus-run1.tsv.gz $O/parse-corpus-run1.tsv.gz --manifest $M --census $BO/census-inputs.txt $O/census-inputs.txt --census $BO/census-test.txt $O/census-test.txt --out $X/identity-base-after$SUF.txt --differing-keys $X/keys-base-after$SUF.tsv; }
step identity f_identity
f_determinism() { python3 -I $CMP determinism $O/parse-corpus-run1.tsv.gz $O/parse-corpus-run2.tsv.gz $O/parse-corpus-run3.tsv.gz --population $O/parse-corpus-run1.tsv.gz --manifest $M --out $X/determinism-runs-1-2-3$SUF.tsv; }
step determinism f_determinism
if [ -s $X/keys-base-after.tsv ]; then
  f_bytes_after() { dotnet $T/$SC --parse-corpus $M $X/bytes-after-selected$SUF.tsv.gz --populations B1,B2,B3,B4,B5 --workers 1 --select $X/keys-base-after.tsv --write-bytes $X/bytes-after$SUF; }
  f_bytes_base() { dotnet $ARMB/Broiler.VM.Composition.JavaScript.SliceCompiler.dll --parse-corpus $M $X/bytes-base-selected$SUF.tsv.gz --populations B1,B2,B3,B4,B5 --workers 1 --select $X/keys-base-after.tsv --write-bytes $X/bytes-base$SUF; }
  step bytes-after f_bytes_after
  step bytes-base f_bytes_base
  for d in $X/bytes-after* $X/bytes-base*; do [ -d "$d" ] || continue
    ( cd $X && n=$(basename $d) && tar --sort=name --mtime=@0 --owner=0 --group=0 -cf - $n | gzip -9n > $n.tar.gz && echo "$n: $(find $n -type f | wc -l) files, $(du -sm $n | cut -f1) MiB uncompressed" >> bytes.txt && rm -rf $n ); done
  ( cd $X && sha256sum bytes-*.tar.gz bytes-*-selected*.tsv.gz ) > $X/bytes.sha256
else echo "no differing keys: no bytes written" > $X/bytes.txt; fi
step vectors f_vectors
fuzz_all
mkdir -p $O/twins
f_twins() { python3 -I $RH/scripts/twins.py after $T $BO/fuel-parity.log $O/fuel-parity$SUF.log $O/twins/attempts$SUF.log; }
step twins f_twins
# ---- part I, one root at a time
P=$O/publication; mkdir -p $P
export NuGetAudit=false
for ROOTSLUG in executiononly slicecompiler conformance cli polyglotcli; do
  eval "f_pub_$ROOTSLUG() { python3 -I $NS/pubroot.py $T $P/closures\$SUF $ROOTSLUG; }"
  step publication-$ROOTSLUG f_pub_$ROOTSLUG
  rm -rf $T/artifacts/js-publish
  for d in $T/src/compositions/*/obj/Release/net10.0/linux-x64 $T/src/compositions/*/bin/Release/net10.0/linux-x64; do [ -d "$d" ] && rm -rf "$d"; done
  note "publication-$ROOTSLUG: publish folders and the root's RID intermediates deleted; $(free_mib) MiB free"
done
{ echo "identity of part I's publication"; echo "commit $AFTER (a clean git archive, docs/ included; PR-5)"; echo "content-sha256 $(grep content-sha256 $O/archive.txt)"; echo "sdk $(dotnet --version)"; echo "machine $(uname -srm) cpus=$(nproc) $(. /etc/os-release; echo $PRETTY_NAME)"; echo "NuGetAudit=false (as bundle sjl-13-002's after/publication/ set it)"; } > $P/identity.txt
for f in $P/closures*/mstat-*.mstat; do [ -f "$f" ] && sha256sum "$f" | sed "s|$P/||" >> $P/mstat.sha256 && gzip -9n "$f"; done
# ---- arm A's binaries, and part J's inputs from the after commit
mkdir -p /home/user/w1-armA
( cd $T/$SCP/bin/Release/net10.0 && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/armA-binaries-in-tree.sha256
mv $T/$SCP/bin/Release/net10.0 $ARMA
( cd $ARMA && sha256sum -c --quiet $O/armA-binaries-in-tree.sha256 ) && echo "arm A moved to $ARMA, every file's sha256 unchanged ($(wc -l < $O/armA-binaries-in-tree.sha256) files)" > $O/armA.txt || echo "ARM A HASH CHECK FAILED" > $O/armA.txt
MI=$O/measurement-inputs; mkdir -p $MI
git -C $REPO archive --format=tar $AFTER docs/evidence/sjl-13-001/collect-measurement.py docs/evidence/sjl-13-001/inputs/workloads | tar -xf - -C $MI
{ echo "from $AFTER by git archive"; echo "collector blob $(git -C $REPO rev-parse $AFTER:docs/evidence/sjl-13-001/collect-measurement.py) (base $(git -C $REPO rev-parse $BASE:docs/evidence/sjl-13-001/collect-measurement.py))"; echo "workloads tree $(git -C $REPO rev-parse $AFTER:docs/evidence/sjl-13-001/inputs/workloads) (base $(git -C $REPO rev-parse $BASE:docs/evidence/sjl-13-001/inputs/workloads))"; } > $MI/inputs.txt
{ echo "archive files that differ from the archive after every step:"; ( cd $T && zcat $O/tree.sha256.gz | sha256sum -c 2>&1 | grep -v ': OK$' ); echo end; } > $O/tree-compare.txt
for j in $O/journal/*.journal; do [ -f "$j" ] && gzip -9nf "$j"; done
gzip -9nf $O/vectors*.tsv 2>/dev/null
rm -rf $B; note "tree $B deleted; $(free_mib) MiB free"
( cd $O && find . -type f ! -name hashes.txt ! -path './logs/*' ! -path './gate*' | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/hashes.txt
echo DONE > $O/DONE
