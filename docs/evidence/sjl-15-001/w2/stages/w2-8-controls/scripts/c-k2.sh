#!/usr/bin/env bash
# c-k2.sh: W2-8, part C's control K2 (R0:195, :198; R16:180-183; readings PR-W2-4, PR-W2-17). DRAFT of 2026-12-07,
# revised after review (from window 1's c-k1.sh as v-k1.sh reran it). One locked run. A dev-form archive of the after
# commit at /home/user/w2-ctl-build/k2; patches/k2.diff (SliceModelSemantics.Allocate: an unseeded shuffle of the one
# allocation); build; --checks --verbose (data); --parse-corpus B1-B5 runs 1 and 2 (one worker) and 3 (two workers,
# every input twice), as part C's configuration takes them; the shown comparisons; then patch -R, the file list against
# the clean archive's, the reverted tree built at W2-7's path, its slice compiler binaries against W2-7's arm A list,
# and part C's two --checks rows on the reverted build (answer 38d's form, PR-W2-17). An answer-35c rerun anywhere
# stops the measuring (no comparison read, no retaking) but not the revert and its check, and the run exits 5.
# Predeclared shown text: predeclared-controls.md, control K2 (checks K2-1, K2-2, K2-4 to K2-6, R-1 to R-3b; K2-3 data).
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes-c/scripts/ctl-lib-w2.sh
begin k2
T=$CB/k2; archive_ctl $AFTER $T $O || { finish; exit 3; }
PATCH=$NCS/patches/k2.diff; cp $PATCH $O/k2.diff
CMP=$T/eng/compare-parse-corpus.py; M=$T/src/tests/corpus/parse-1/corpus.manifest
mkdir -p $O/tools; cp $CMP $M $O/tools/; CMPX=$O/tools/compare-parse-corpus.py; MX=$O/tools/corpus.manifest
( cd $T && patch -p1 < $PATCH ) > $O/patch-apply.txt 2>&1 || { note "STOP: the patch did not apply"; finish; exit 4; }
ROW_DET='the wide lowering is deterministic'; ROW_ORD='the wide lowering declares lexical names in source order'

pc() { dotnet $T/$SC --parse-corpus $M $O/k2-run$1$X.tsv.gz --populations B1,B2,B3,B4,B5 "${@:2}"; }
f_pc1() { pc 1 --workers 1; }
f_pc2() { pc 2 --workers 1; }
f_pc3() { pc 3 --twice-concurrent; }
f_id_base() { python3 -I $CMPX identity $W26_BASE_RUN1 $O/k2-run1$X.tsv.gz --manifest $MX --no-census --out $O/k2-identity-base$X.tsv; }
f_id_after() { python3 -I $CMPX identity $W27_AFTER_RUN1 $O/k2-run1$X.tsv.gz --manifest $MX --no-census --out $O/k2-identity-after$X.tsv; }
f_tab_base() { python3 -I $NCS/b4-join.py --tool $CMPX tables $W26_BASE_RUN1 $O/k2-run1$X.tsv.gz --manifest $MX --out $O/k2-tables-base$X.tsv; }
f_tab_after() { python3 -I $NCS/b4-join.py --tool $CMPX tables $W27_AFTER_RUN1 $O/k2-run1$X.tsv.gz --manifest $MX --out $O/k2-tables-after$X.tsv; }
f_det_b4() { python3 -I $NCS/b4-join.py --tool $CMPX determinism $O/k2-run1$X.tsv.gz $O/k2-run2$X.tsv.gz $O/k2-run3$X.tsv.gz --population $W27_AFTER_RUN1 --manifest $MX --out $O/k2-determinism-b4$X.tsv; }
f_det_wide() { python3 -I $CMPX determinism $O/k2-run1$X.tsv.gz $O/k2-run2$X.tsv.gz $O/k2-run3$X.tsv.gz --population $W27_AFTER_RUN1 --manifest $MX --out $O/k2-determinism-b1b3$X.tsv; }

run_k2() { # the three runs (answer 35c's steps: the first failure stops here, step() returns 1), then the comparisons
  step k2-run1$X f_pc1 && step k2-run2$X f_pc2 && step k2-run3$X f_pc3 || return 1
  ans k2-determinism-b4$X f_det_b4; ans k2-determinism-b1b3$X f_det_wide
  ans k2-identity-base$X f_id_base; ans k2-identity-after$X f_id_after
  ans k2-tables-base$X f_tab_base; ans k2-tables-after$X f_tab_after
}
count() { grep -oE "^$2 [0-9]+" $1 2>/dev/null | head -1 | grep -oE '[0-9]+$'; }   # count <file> <text before the count>
atleast1() { [ -n "$1" ] && [ "$1" -ge 1 ]; }
TABLES='# B4 compilations accepted on both sides whose binding table differs'
k2_2() { atleast1 "$(count $O/k2-determinism-b4$X.tsv '#   of which run 1 and run 2 differ')" || atleast1 "$(count $O/k2-determinism-b4$X.tsv "#   of which run 3's two compilations differ")"; }
k2_4() { exit_is k2-tables-base$X 1 && atleast1 "$(count $O/k2-tables-base$X.tsv "$TABLES")"; }
k2_5() { exit_is k2-tables-after$X 1 && atleast1 "$(count $O/k2-tables-after$X.tsv "$TABLES")"; }
k2_6() { exit_is build 0 && [ "$(grep -c 'error CS' $L/build.out.txt)" = 0 ] && exit_is k2-run1$X 0; }

evaluate_k2() {
  check K2-1 "b4-join determinism exits 1: a B4 compilation of the population has four results that are not one hash and one table" exit_is k2-determinism-b4$X 1
  check K2-2 "run 1 against run 2, or run 3's two compilations, differ (R0:195's 'or')" k2_2
  # K2-3 is data, not a check (review nit 6): the base against any after build already differs in B4 by the listed
  # classes and the dated files' rows, so a B4 count there cannot fail because of K2; K2-5 isolates K2.
  check K2-4 "part S's comparison (base against the patched after build) reports a binding-table difference among B4 inputs accepted on both sides (b4-join tables)" k2_4
  check K2-5 "[S] the same against W2-7's unpatched after run 1, so the difference is K2's (R16:180-183)" k2_5
  check K2-6 "the patched build compiled (exit 0, no error CS) and run 1 completed" k2_6
  { echo "# control K2, $(date -u +%FT%TZ)$( [ -n "$X" ] && echo " ($X)")"
    echo "build exit $(cat $L/build.exit.txt); checks exit $(cat $L/checks.exit.txt); $(tail -1 $L/checks.out.txt)"
    echo "data K2-3 (not a check): identity of the base against K2's run 1: exit $(cat $L/k2-identity-base$X.exit.txt 2>/dev/null); $(grep -E '^# B4 differences' $O/k2-identity-base$X.tsv 2>/dev/null)"
    for s in determinism-b4 determinism-b1b3 identity-base identity-after tables-base tables-after; do
      echo "--- k2-$s$X: exit $(cat $L/k2-$s$X.exit.txt 2>/dev/null)"; grep '^#' $O/k2-$s$X.tsv | grep -vE '^# (base|after|run [123]|population) '; done
    cat $O/shown-checks$X.txt; } > $O/shown$X.txt
}

if step build f_build; then
  warnings $L/build.out.txt > $O/build-warnings.txt
  ans checks f_checks
  sed "s|$T/||g" $L/checks.out.txt | gzip -9n > $O/checks.log.gz
  measure run_k2 evaluate_k2
else
  stopped_before_measure "the patched build"
fi

# ---- the revert, and its check (PR-W2-17; answer 38d's form); made whatever the measuring gave ----
X=""
( cd $T && patch -R -p1 < $PATCH ) >> $O/patch-apply.txt 2>&1
revert_files $T k2
if revert_build $T k2; then
  step reverted-checks f_checks && sed "s|$T/||g" $L/reverted-checks.out.txt | gzip -9n > $O/reverted-checks.log.gz
fi
check R-1 "the reverted tree's file list equals the clean archive's" grep -qE '^equal \(' $O/k2-revert-files.txt
check R-2 "the reverted build's slice compiler binaries equal W2-7's arm A list" grep -qE "^equal to W2-7's arm A list" $O/k2-revert-build.txt
check R-3a "part C's row passes on the reverted build: $ROW_DET" grep -qE "^ok +$ROW_DET(:|$)" $L/reverted-checks.out.txt
check R-3b "part C's row passes on the reverted build: $ROW_ORD" grep -qE "^ok +$ROW_ORD(:|$)" $L/reverted-checks.out.txt
{ echo "# K2's revert, $(date -u +%FT%TZ)"; cat $O/k2-revert-files.txt $O/k2-revert-build.txt 2>/dev/null
  grep -E "^(ok|FAIL|SKIP) +($ROW_DET|$ROW_ORD)" $L/reverted-checks.out.txt 2>/dev/null | cut -c1-300; tail -1 $L/reverted-checks.out.txt 2>/dev/null
  grep -E '^(PASS|FAIL) R-' $O/shown-checks.txt; } > $O/revert.txt
for f in $O/k2-identity-*.tsv $O/k2-tables-*.tsv $O/k2-determinism-*.tsv; do [ -e "$f" ] && gzip -9n "$f"; done
final_rc; rc=$?
finish
exit $rc
