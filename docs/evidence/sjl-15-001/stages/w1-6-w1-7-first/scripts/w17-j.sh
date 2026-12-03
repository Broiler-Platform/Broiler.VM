#!/usr/bin/env bash
# w17-j.sh: W1-7's part J, last (R0:287-293; bundle sjl-13-001's part J), its own run.sh invocation: the whole
# interleaving of arms B, A and A-again one locked run (PR-31), with only arm B's binaries (/home/user/w1-armB, the base
# build of W1-6) and arm A's (/home/user/w1-armA, the after build of W1-7) on disk, no source tree. The collector is the
# after commit's docs/evidence/sjl-13-001/collect-measurement.py, unchanged (taken by git archive), over the after
# commit's workloads, into ev/after/measurement/. Answer 35c: if the collector fails or a child exits other than 0, the
# collection is taken once more on the same binaries into ev/after/measurement-rerun/, the first kept. A condition that
# differs (a lane against arm B) is a reading of part J, not a failed run ("a failed condition is a NOT MET, not a
# re-run"), and is not rerun.
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes/scripts/lib.sh
O=$EV/after; ST=$O/status.txt; MI=$O/measurement-inputs/docs/evidence/sjl-13-001
note "part J start; build trees on disk: $(ls -d /home/user/w1-*build* 2>/dev/null | tr '\n' ' ')(none expected); arms: $(ls -d /home/user/w1-arm*/net10.0 | tr '\n' ' ')"
bash $E2/machine.sh > $O/measurement-machine-before.txt 2>&1
col() { python3 -I $MI/collect-measurement.py --base-bin $ARMB --base-commit $BASE --after-bin $ARMA --after-commit $AFTER --workloads $MI/inputs/workloads --out $1; }
col $O/measurement > $O/measurement-collector.log 2> $O/measurement-collector.stderr.txt; rc=$?
nz=$(sed -n 's/^# children that exited other than 0: //p' $O/measurement/summary.txt 2>/dev/null)
note "part J collector rc=$rc, children exiting other than 0: ${nz:-unknown}"
if [ $rc -ne 0 ] || [ "${nz:-x}" != 0 ]; then
  printf '%s\tpart-J\trc=%s children-nonzero=%s\n' "$(date -u +%FT%TZ)" "$rc" "${nz:-unknown}" >> $O/failures.txt
  note "FAILED part J: answer 35c, once more on the same binaries into measurement-rerun"
  col $O/measurement-rerun > $O/measurement-rerun-collector.log 2> $O/measurement-rerun-collector.stderr.txt; rc2=$?
  note "part J rerun rc=$rc2"; printf '%s\tpart-J-rerun\trc=%s\n' "$(date -u +%FT%TZ)" "$rc2" >> $O/failures.txt
fi
bash $E2/machine.sh > $O/measurement-machine-after.txt 2>&1
echo DONE > $O/J-DONE
exit $rc
