#!/usr/bin/env bash
# w27-j.sh: W2-7's part J, last (brief-w2-7.md "The runs" item 3; R0:287-293; bundle sjl-13-001's part J), its own
# run.sh invocation: arms B, A and A-again interleaved by the after commit's collector, the whole interleaving one locked
# run (PR-31), with only arm B's binaries (/home/user/w2-armB/net10.0, W2-6's base build) and arm A's
# (/home/user/w2-armA/net10.0, W2-7's after build) on disk and no source tree. Window 1's part J scripts adapted by
# paths only: w17-j.sh (the collection, answer 35c's rerun into measurement-rerun/) followed by wj.sh's deletion of both
# arms, in one script (both committed at 82990052 under docs/evidence/sjl-15-001/stages/; sha256 in
# predeclared-w27.md). The paths: lib-w2.sh in place of lib.sh; the outputs in ev/measurement/ (status.txt,
# failures.txt, J-DONE beside them) in place of ev/after/; part J's inputs from ev/after/measurement-inputs/ (taken by
# git archive of 4e86bdb4 inside W2-7's after run); arm B's list ev/base/armB-binaries-in-tree.sha256 and arm A's
# ev/after/armA-binaries-in-tree.sha256; /home/user/w2-armA and /home/user/w2-armB deleted at the end. A condition that
# differs is a reading of part J (a moved workload fails its condition, R0:290; no window-2 exception), not a failed run,
# and is not rerun. Both arms are deleted only if part J ended with rc 0 and no part-J failure line; otherwise they are
# kept for the owner (answer 35c). Part J's lane is not controlled: read, no speed claim (PR-14).
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes/scripts/lib-w2.sh
O=$EV/measurement; ST=$O/status.txt; MI=$EV/after/measurement-inputs/docs/evidence/sjl-13-001
[ ! -e $O/J-DONE ] || { echo "REFUSED: $O already holds part J"; exit 3; }
mkdir -p $O
[ -f $EV/after/DONE ] && [ -d $ARMA ] && [ -d $ARMB ] && [ -f $MI/collect-measurement.py ] || { note "STOP: W2-7's after run not done, an arm missing or part J's inputs missing"; exit 3; }
trees=$(ls -d /home/user/w2-*build* 2>/dev/null | tr '\n' ' ')
[ -z "$trees" ] || { note "STOP: build trees on disk ($trees); part J runs with only the two arms on disk"; exit 3; }
( cd $ARMB && sha256sum -c --quiet $EV/base/armB-binaries-in-tree.sha256 ) && b0=ok || b0=DIFFER
( cd $ARMA && sha256sum -c --quiet $EV/after/armA-binaries-in-tree.sha256 ) && a0=ok || a0=DIFFER
note "part J start; build trees on disk: none; arms: $(ls -d /home/user/w2-arm*/net10.0 | tr '\n' ' '); before: arm B $b0, arm A $a0 against their lists"
[ "$b0" = ok ] && [ "$a0" = ok ] || { note "STOP: an arm differs from its list"; exit 3; }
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
if [ $rc -eq 0 ] && ! grep -q 'part-J' $O/failures.txt 2>/dev/null; then
  ( cd $ARMB && sha256sum -c --quiet $EV/base/armB-binaries-in-tree.sha256 ) && b=ok || b=DIFFER
  ( cd $ARMA && sha256sum -c --quiet $EV/after/armA-binaries-in-tree.sha256 ) && a=ok || a=DIFFER
  rm -rf /home/user/w2-armA /home/user/w2-armB
  note "part J done; arm B ($b against base/armB-binaries-in-tree.sha256) and arm A ($a against after/armA-binaries-in-tree.sha256) deleted; $(free_mib) MiB free"
else
  note "part J rc=$rc or a part-J failure line: arms A and B KEPT for the owner (answer 35c)"
fi
( cd $O && find . -type f ! -name hashes.txt | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/hashes.txt
exit $rc
