#!/usr/bin/env bash
# c-k1.sh: W1-8, part C's control K1 (R0:195): "K1, a scratch copy of the window-1 after commit in which the lowering
# reads the model's declarations of the global scope in reverse - the source-order row must fail, and part B's
# comparison over the patched build must report a byte difference; ... each reverted, and the revert checked"; and
# R0:198 "both controls fail as stated and pass after their revert". A scratch copy (plan W1-8's shape) of the after
# commit, patches/k1.patch applied (JsModelView.Hoisted enumerates a Script scope's declarations, the global scope's,
# in reverse); built as W1-7R built (lib.sh's f_build); --checks --verbose; --parse-corpus B1 to B5 with one worker;
# part B's comparison (eng/compare-parse-corpus.py identity, --no-census, as bundle sjl-13-002's K1 took it) against
# W1-7R's after run 1 and W1-6R's base run 1. Then patch -R, the reverted tree's file list against the clean archive's,
# the reverted tree built at W1-7R's path and its slice compiler binaries against W1-7R's arm A list, and the
# reverted build's --checks --verbose (the source-order row after the revert).
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes-c/scripts/ctl-lib.sh
begin k1
T=$CB/k1; archive_ctl $AFTER $T $O || exit 3
CLEAN=$O/clean-k1.files.sha256; PATCH=$NCS/patches/k1.patch; cp $PATCH $O/k1.patch
CMP=$T/eng/compare-parse-corpus.py; M=$T/src/tests/corpus/parse-1/corpus.manifest
mkdir -p $O/tools; cp $CMP $M $O/tools/; CMPX=$O/tools/compare-parse-corpus.py; MX=$O/tools/corpus.manifest
( cd $T && patch -p1 < $PATCH ) > $O/patch-apply.txt 2>&1 || { note "STOP: the patch did not apply"; exit 4; }
echo "patched content-sha256 $(treedigest $T)" >> $O/patch-apply.txt
ROW='the wide lowering declares lexical names in source order'
named() { grep -E "^(ok|FAIL|SKIP) +(the wide lowering is deterministic|$ROW)|^FAIL" $1 > $2; }
step build f_build
grep -E 'warning [A-Z]+[0-9]+' $L/build.out.txt | sed "s|$T/||g; s/^ *//" | LC_ALL=C sort -u > $O/build-warnings.txt
gzip -9n -c $L/build.out.txt > $O/build.log.gz
once checks f_checks
sed "s|$T/||g" $L/checks.out.txt | gzip -9n > $O/checks.log.gz; named $L/checks.out.txt $O/checks-named-rows.txt; tail -1 $L/checks.out.txt > $O/checks-summary.txt
f_pck1() { dotnet $T/$SC --parse-corpus $M $O/k1-parse-corpus$SUF.tsv.gz --populations B1,B2,B3,B4,B5 --workers 1; }
step k1-parse-corpus f_pck1
f_id_after() { python3 -I $CMPX identity $EV/after/parse-corpus-run1.tsv.gz $O/k1-parse-corpus$SUF.tsv.gz --manifest $MX --no-census --out $O/k1-identity-after$SUF.tsv; }
f_id_base() { python3 -I $CMPX identity $EV/base/parse-corpus-run1.tsv.gz $O/k1-parse-corpus.tsv.gz --manifest $MX --no-census --out $O/k1-identity-base$SUF.tsv; }
once k1-identity-after f_id_after
once k1-identity-base f_id_base
for f in $O/k1-identity-after.tsv $O/k1-identity-base.tsv; do grep '^#' $f > ${f%.tsv}-header.txt; done
rowfail() { grep -q "^FAIL *$ROW" $1; }
bytes() { awk '/^# by what differs/ { for (i = 1; i <= NF; i++) if ($i == "artifact") { gsub(",", "", $(i+1)); print $(i+1) } }' $1 | head -1; }
{ echo "checks: the source-order row $(rowfail $L/checks.out.txt && echo FAILS || echo 'does NOT fail')"
  echo "identity against W1-7R's after run 1: artifact differences $(bytes $O/k1-identity-after.tsv)"
  echo "identity against W1-6R's base run 1: artifact differences $(bytes $O/k1-identity-base.tsv)"; } > $O/shown.txt
if ! rowfail $L/checks.out.txt; then
  echo "NOT shown (row): answer 35c, --checks once more on the same binaries" >> $O/shown.txt
  SUF=-rerun; once checks-rerun f_checks; SUF=""
  named $L/checks-rerun.out.txt $O/checks-rerun-named-rows.txt
  echo "rerun: the source-order row $(rowfail $L/checks-rerun.out.txt && echo FAILS || echo 'does NOT fail')" >> $O/shown.txt
fi
if [ "$(bytes $O/k1-identity-after.tsv)" = 0 ] || [ -z "$(bytes $O/k1-identity-after.tsv)" ]; then
  echo "NOT shown (bytes): answer 35c, the patched parse corpus and identity once more on the same binaries" >> $O/shown.txt
  SUF=-rerun; once k1-parse-corpus-rerun f_pck1; once k1-identity-after-rerun f_id_after; SUF=""
  echo "rerun: artifact differences against after run 1 $(bytes $O/k1-identity-after-rerun.tsv)" >> $O/shown.txt
fi
gzip -9n $O/k1-identity-*.tsv
# ---- the revert
( cd $T && patch -R -p1 < $PATCH ) >> $O/patch-apply.txt 2>&1
echo "reverted content-sha256 $(treedigest $T)" >> $O/patch-apply.txt
revert_files $T $CLEAN k1
revert_build $T k1
once reverted-checks f_checks
sed "s|$T/||g" $L/reverted-checks.out.txt | gzip -9n > $O/reverted-checks.log.gz; named $L/reverted-checks.out.txt $O/reverted-checks-named-rows.txt; tail -1 $L/reverted-checks.out.txt > $O/reverted-checks-summary.txt
echo "reverted build: the source-order row $(grep -q "^ok *$ROW" $L/reverted-checks.out.txt && echo passes || echo 'does NOT pass'); $(cat $O/reverted-checks-summary.txt)" >> $O/shown.txt
finish
