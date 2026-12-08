#!/usr/bin/env bash
# tools/flowtest.sh NEW_EMPTY_DIR: exercises ctl-lib-w2.sh's control flow on stubs, with no dotnet, no git, no python,
# no build and no file outside NEW_EMPTY_DIR (review finding 3's "run the self-test again on synthetic failures").
# DRAFT of 2026-12-07; NOT RUN at drafting (a locked run of the bundle was being taken; see REVIEW-RESPONSE.md).
# The session or W2-8's part 0 runs it once, outside any lock, before the scripts are hashed, and lists its output.
#
# It copies ctl-lib-w2.sh with four lines rewritten (SCRATCH, CB and W27_TREE_RE pointed into NEW_EMPTY_DIR; the
# PATH export dropped), writes a stub machine.sh and a paths.env of two small files, and checks:
#   T1 step(): a step failing once takes its -r35c rerun, records failures.txt, sets R35C=1, returns 1, restores X;
#   T2 measure(): a 35c rerun in the run steps gives RC 5, no later step, no check, no -again retaking;
#   T3 measure(): a control not shown is retaken under -again with no label taken twice, RC 6;
#   T4 measure(): a shown control gives RC 0 and no retaking;
#   T5 revert_build()/finish(): W27_TREE's parent absent: made with the marker, the tree and the parent removed;
#   T6 the parent present with another file: no marker, the tree removed, the parent and its file kept;
#   T7 W27_TREE present already: revert_build refuses (3), finish leaves it;
#   T8 a W27_TREE outside /…/w2-<name>-build[/<name>]: begin refuses (exit 3).
# Exit 0 when every expectation holds, 1 otherwise; one PASS/FAIL line per expectation on stdout.
set -u
HERE=$(cd "$(dirname "$0")/.." && pwd)
WD=${1:-}
[ -n "$WD" ] && [ ! -e "$WD" ] || { echo "usage: flowtest.sh NEW_EMPTY_DIR (it must not exist)" >&2; exit 2; }
mkdir -p "$WD"; WD=$(cd "$WD" && pwd)
S=$WD/scratch; NCS=$S/sjl-rest/w2/ev/notes-c/scripts; CO=$S/sjl-rest/w2/ev/controls
mkdir -p $S/sjl-rest/s2/ev2/scripts $NCS
printf '#!/usr/bin/env bash\necho stub machine record\n' > $S/sjl-rest/s2/ev2/scripts/machine.sh
LIB=$NCS/ctl-lib-w2.sh
sed -e "s|^SCRATCH=.*|SCRATCH=$S|" -e "s|^CB=.*|CB=$WD/w2-ctl-build|" \
    -e "s|^W27_TREE_RE=.*|W27_TREE_RE='^$WD/w2-[A-Za-z0-9._-]+-build(/[A-Za-z0-9._-]+)?\$'|" \
    -e 's|^export PATH=.*|: no PATH export in the flow test|' "$HERE/scripts/ctl-lib-w2.sh" > $LIB
FAILS=0
expect() { if eval "$2"; then echo "PASS $1"; else echo "FAIL $1   ($2)"; FAILS=$((FAILS + 1)); fi; }
expect "lib copy rewritten" "grep -qx 'SCRATCH=$S' $LIB && grep -qx 'CB=$WD/w2-ctl-build' $LIB && grep -q \"^W27_TREE_RE='^$WD/\" $LIB"

# inputs: one report stand-in and an arm A list equal to what the stub build gives
echo report > $WD/in.txt
mkdir -p $WD/arma && echo dll > $WD/arma/x.dll
( cd $WD/arma && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $WD/arma.sha256
penv() { cat > $NCS/paths.env <<EOF
REPO=$WD/no-repo
W26_BASE_RUN1=$WD/in.txt
W26_BASE_RUN1_SHA256=$(sha256sum < $WD/in.txt | cut -d' ' -f1)
W27_ARMA_LIST=$WD/arma.sha256
W27_ARMA_LIST_SHA256=$(sha256sum < $WD/arma.sha256 | cut -d' ' -f1)
W27_TREE=$1
EOF
}
penv $WD/w2-after-build/tree
lg() { [ -e $CO/$1/logs/$2.exit.txt ]; }          # lg <control> <label>: the label ran
ex() { [ "$(cat $CO/$1/logs/$2.exit.txt 2>/dev/null)" = "$3" ]; }

# T1
( source $LIB; begin t1; T=$WD/t1tree; mkdir -p $T
  f_flaky() { [ -e $O/flaky.once ] && return 0; touch $O/flaky.once; return 1; }
  step lab f_flaky; echo "rc=$? R35C=$R35C X=[$X]" ) > $WD/t1.out 2>&1
expect "T1 step returns 1 after a rerun, R35C=1, X restored" "grep -qx 'rc=1 R35C=1 X=\[\]' $WD/t1.out"
expect "T1 first taking failed, -r35c rerun passed" "ex t1 lab 1 && ex t1 lab-r35c 0"
expect "T1 failures.txt has one line" "[ \"\$(wc -l < $CO/t1/failures.txt)\" = 1 ]"

# T2
( source $LIB; begin t2; T=$WD/t2tree; mkdir -p $T
  f_fail() { return 1; }; f_ok() { return 0; }
  run_x() { step a$X f_fail && ans b$X f_ok; }; ev_x() { check E-1 "never reached" false; }
  measure run_x ev_x; echo "RC=$RC"; final_rc; echo "final=$?" ) > $WD/t2.out 2>&1
expect "T2 RC 5 and exit 5" "grep -qx RC=5 $WD/t2.out && grep -qx final=5 $WD/t2.out"
expect "T2 no later step, no retaking, no check" "lg t2 a && lg t2 a-r35c && ! lg t2 b && ! lg t2 a-again && [ ! -e $CO/t2/shown-checks.txt ]"
expect "T2 shown.txt says STOPPED" "grep -q '^STOPPED at an answer-35c rerun' $CO/t2/shown.txt"

# T3
( source $LIB; begin t3; T=$WD/t3tree; mkdir -p $T
  f_ok() { return 0; }
  run_x() { step a$X f_ok && ans b$X f_ok; }; ev_x() { check E-1 "fails" false; }
  measure run_x ev_x; echo "RC=$RC"; final_rc; echo "final=$?" ) > $WD/t3.out 2>&1
expect "T3 RC 6 and exit 6" "grep -qx RC=6 $WD/t3.out && grep -qx final=6 $WD/t3.out"
expect "T3 retaken under -again, each label once" "lg t3 a && lg t3 b && lg t3 a-again && lg t3 b-again && ! grep -q REFUSED $CO/t3/status.txt"
expect "T3 both check files" "grep -q '^FAIL E-1' $CO/t3/shown-checks.txt && grep -q '^FAIL E-1' $CO/t3/shown-checks-again.txt"

# T4
( source $LIB; begin t4; T=$WD/t4tree; mkdir -p $T
  f_ok() { return 0; }
  run_x() { step a$X f_ok && ans b$X f_ok; }; ev_x() { check E-1 "passes" true; }
  measure run_x ev_x; echo "RC=$RC"; final_rc; echo "final=$?" ) > $WD/t4.out 2>&1
expect "T4 RC 0, exit 0, no retaking" "grep -qx RC=0 $WD/t4.out && grep -qx final=0 $WD/t4.out && ! lg t4 a-again"

# T5..T7: revert_build and finish
rb() { # rb <control>: a small tree reverted and built by the stub at W27_TREE, then finish
  ( source $LIB; begin $1; T=$WD/$1tree; mkdir -p $T/src; echo a > $T/src/a.cs
    f_build() { mkdir -p $SCP/bin/Release/net10.0 && echo dll > $SCP/bin/Release/net10.0/x.dll; }
    revert_build $T $1; echo "rb=$? MOVED=$MOVED"
    [ -e $WD/w2-after-build/.w2-8-made ] && echo marker=yes || echo marker=no
    finish ) > $WD/$1.out 2>&1
}
rb t5
expect "T5 built, moved, marker made" "grep -qx 'rb=0 MOVED=1' $WD/t5.out && grep -qx marker=yes $WD/t5.out"
expect "T5 binaries equal the arm A list" "grep -q \"^equal to W2-7's arm A list\" $CO/t5/t5-revert-build.txt"
expect "T5 tree and parent removed" "[ ! -e $WD/w2-after-build ]"
mkdir -p $WD/w2-after-build && echo keep > $WD/w2-after-build/other.txt
rb t6
expect "T6 built, no marker" "grep -qx 'rb=0 MOVED=1' $WD/t6.out && grep -qx marker=no $WD/t6.out"
expect "T6 tree removed, parent and its file kept" "[ ! -e $WD/w2-after-build/tree ] && [ -e $WD/w2-after-build/other.txt ]"
mkdir -p $WD/w2-after-build/tree && echo w27 > $WD/w2-after-build/tree/left.txt
rb t7
expect "T7 refused, nothing moved" "grep -qx 'rb=3 MOVED=0' $WD/t7.out"
expect "T7 the existing tree left as it was" "[ \"\$(cat $WD/w2-after-build/tree/left.txt)\" = w27 ]"

# T8
penv $WD/elsewhere/tree
( source $LIB; begin t8; echo "not reached" ) > $WD/t8.out 2>&1; rc8=$?
expect "T8 begin refuses a W27_TREE outside the pattern" "[ $rc8 = 3 ] && ! grep -q 'not reached' $WD/t8.out && grep -q 'REFUSED: W27_TREE' $CO/t8/status.txt"

echo "flowtest: $FAILS failure(s); work folder $WD"
[ $FAILS = 0 ]
