#!/usr/bin/env bash
# wj.sh: part J's retake (brief-w1-12-retake.md, "J last"): the first takings' w17-j.sh unchanged (arms B, A, A-again
# interleaved by the after commit's collector, into ev/after/measurement/, answer 35c's rerun into measurement-rerun/),
# then, scripted, both arms deleted ("Then delete both"), only if part J ended with rc 0 and no part-J failure line
# (a failing build's binaries are kept for the owner, answer 35c); each arm's files checked against its in-tree list
# first.
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes/scripts/lib.sh
O=$EV/after; ST=$O/status.txt
bash $NS/w17-j.sh; rc=$?
if [ $rc -eq 0 ] && [ -f $O/J-DONE ] && ! grep -q 'part-J' $O/failures.txt 2>/dev/null; then
  ( cd $ARMB && sha256sum -c --quiet $EV/base/armB-binaries-in-tree.sha256 ) && b=ok || b=DIFFER
  ( cd $ARMA && sha256sum -c --quiet $O/armA-binaries-in-tree.sha256 ) && a=ok || a=DIFFER
  rm -rf /home/user/w1-armA /home/user/w1-armB
  note "part J done; arm B ($b against base/armB-binaries-in-tree.sha256) and arm A ($a against after/armA-binaries-in-tree.sha256) deleted; $(free_mib) MiB free"
else
  note "part J rc=$rc or a part-J failure line: arms A and B KEPT for the owner (answer 35c)"
fi
exit $rc
