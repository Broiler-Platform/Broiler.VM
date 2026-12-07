#!/usr/bin/env bash
# c-f.sh: W2-8, part F's window-2 control (R0:236-237; answer 38b; reading PR-W2-18). DRAFT of 2026-12-07, revised
# after review (from window 1's c-f.sh as v-f.sh reran it, the sessions swapped: window 1's control was the wide
# lowering's and judged on the wide session; this one is the slice static semantics' and is judged on the slice
# sessions, the wide session data). One locked run: a dev-form archive of the after commit at
# /home/user/w2-ctl-build/f; patches/f-slice.diff; build; the four slice sessions (seeds 1 to 4, 2000 iterations each,
# as part F's configuration runs them) and the wide session (data); the in-tree findings copied out and removed; then
# patch -R, the file list against the clean archive's, the reverted tree built at W2-7's path, binaries against W2-7's
# arm A list, and the four slice sessions on the reverted build. An answer-35c rerun stops the measuring but not the
# revert and its check, and the run exits 5. Predeclared shown text: predeclared-controls.md, control F (checks F-1 to
# F-4, R-1 to R-3).
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes-c/scripts/ctl-lib-w2.sh
begin f
T=$CB/f; archive_ctl $AFTER $T $O || { finish; exit 3; }
PATCH=$NCS/patches/f-slice.diff; cp $PATCH $O/f-slice.diff
( cd $T && patch -p1 < $PATCH ) > $O/patch-apply.txt 2>&1 || { note "STOP: the patch did not apply"; finish; exit 4; }

FIND=src/tests/corpus/js-1/js-1-source-fuzz-findings    # where SourceFuzzing.Report writes (SourceFuzzing.cs:578)
f_slice() { dotnet $T/$SC --fuzz src/tests/corpus/js-1/source --seed $FSEED --iterations 2000; }
f_wide() { dotnet $T/$SC --fuzz-wide src/tests/corpus/parse-1 --seeds docs/evidence/sjl-13-001/inputs/fuzz-seeds.txt --findings $O/wide-findings$X; }
move_findings() { # move_findings <label>: the session's in-tree findings out of the tree, so the revert's file list holds
  if [ -d $T/$FIND ]; then mkdir -p $O/slice-findings/$1; mv $T/$FIND/* $O/slice-findings/$1/ 2>/dev/null; rmdir $T/$FIND; fi
  echo "$1: $(find $O/slice-findings/$1 -type f 2>/dev/null | wc -l) retained finding file(s)" >> $O/in-tree-findings.txt; }

run_f() {
  for FSEED in 1 2 3 4; do ans fuzz-slice-$FSEED-control$X f_slice; move_findings fuzz-slice-$FSEED-control$X; done
  [ -n "$X" ] || ans fuzz-wide-control f_wide
}
FLINE() { echo "broiler-js-source-fuzz: FINDING at iteration [0-9]+ of seed $1: the front end threw InvalidOperationException instead of answering"; }
f_1() { for s in 1 2 3 4; do exit_is fuzz-slice-$s-control$X 1 || return 1; done; }
f_2() { for s in 1 2 3 4; do [ "$(grep -cE "^$(FLINE $s)$" $L/fuzz-slice-$s-control$X.out.txt)" = 1 ] || return 1; done; }
f_3() { for s in 1 2 3 4; do [ "$(find $O/slice-findings/fuzz-slice-$s-control$X -type f -name "source-fuzz-seed$s-iteration*.js" | wc -l)" = 1 ] || return 1; done; }
f_4() { exit_is build 0 && [ "$(grep -c 'error CS' $L/build.out.txt)" = 0 ]; }

evaluate_f() {
  check F-1 "each of the four slice sessions exits 1 (its answer: a finding; answer 37b)" f_1
  check F-2 "each reports exactly one finding, the front end throwing InvalidOperationException (the control's throw)" f_2
  check F-3 "each retained its mutant" f_3
  check F-4 "the patched build compiled (exit 0, no error CS)" f_4
  { echo "# control F (window 2), $(date -u +%FT%TZ)$( [ -n "$X" ] && echo " ($X)")"
    for s in 1 2 3 4; do echo "slice seed $s: exit $(cat $L/fuzz-slice-$s-control$X.exit.txt); $(grep -E 'FINDING at|no finding' $L/fuzz-slice-$s-control$X.out.txt | head -1 | cut -c1-200)"; done
    [ -n "$X" ] || echo "wide session (data, answer 38b): exit $(cat $L/fuzz-wide-control.exit.txt); $(grep -E 'finding' $L/fuzz-wide-control.out.txt | tail -1 | cut -c1-200)"
    cat $O/in-tree-findings.txt; cat $O/shown-checks$X.txt; } > $O/shown$X.txt
}

if step build f_build; then
  warnings $L/build.out.txt > $O/build-warnings.txt
  measure run_f evaluate_f
else
  stopped_before_measure "the patched build"
fi

# ---- the revert, and its check (window 1's form, R0:236 "each revert checked"); made whatever the measuring gave ----
X=""
( cd $T && patch -R -p1 < $PATCH ) >> $O/patch-apply.txt 2>&1
revert_files $T f
if revert_build $T f; then
  for FSEED in 1 2 3 4; do ans fuzz-slice-$FSEED-reverted f_slice; move_findings fuzz-slice-$FSEED-reverted; done
fi
r_3() { for s in 1 2 3 4; do exit_is fuzz-slice-$s-reverted 0 && [ "$(tail -1 $L/fuzz-slice-$s-reverted.out.txt)" = "broiler-js-source-fuzz: no finding" ] || return 1; done; }
check R-1 "the reverted tree's file list equals the clean archive's" grep -qE '^equal \(' $O/f-revert-files.txt
check R-2 "the reverted build's slice compiler binaries equal W2-7's arm A list" grep -qE "^equal to W2-7's arm A list" $O/f-revert-build.txt
check R-3 "each slice session on the reverted build reports no finding" r_3
{ echo "# F's revert, $(date -u +%FT%TZ)"; cat $O/f-revert-files.txt $O/f-revert-build.txt 2>/dev/null
  for s in 1 2 3 4; do echo "slice seed $s reverted: exit $(cat $L/fuzz-slice-$s-reverted.exit.txt 2>/dev/null); $(tail -1 $L/fuzz-slice-$s-reverted.out.txt 2>/dev/null)"; done
  grep -E '^(PASS|FAIL) R-' $O/shown-checks.txt; } > $O/revert.txt
for f in $L/fuzz-*.out.txt; do [ -e "$f" ] && gzip -9n -c $f > $O/$(basename $f .out.txt).log.gz; done
final_rc; rc=$?
finish
exit $rc
