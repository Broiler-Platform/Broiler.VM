#!/usr/bin/env bash
# go-w27.sh after|bytes|j: the one command that takes each W2-7 locked run: SCRATCH/sjl-rest/s2/ev2/scripts/run.sh (its
# lock /dev/shm/s2-gate.lock held from before the gate until it exits; machine records before and after; PR-31, PR-3)
# around wrap-w27.sh (scripts checked against scripts-w27.sha256, the disk sampler) around the run's script. W2-6's
# go-w26.sh with the label and script chosen by the argument. Window 2 is the only user of the gate; /dev/shm/w2-ready
# is not used and /dev/shm/w2-push-pending is never created.
S=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad
N=$S/sjl-rest/w2/ev/notes
case "$1" in
  after) lab=w27-after; sc=w27-after.sh;;
  bytes) lab=w27-base-bytes; sc=w27-base-bytes.sh;;
  j) lab=w27-j; sc=w27-j.sh;;
  *) echo "usage: go-w27.sh after|bytes|j"; exit 2;;
esac
bash $S/sjl-rest/s2/ev2/scripts/run.sh $lab $N/gate/$lab $N -- bash $N/scripts/wrap-w27.sh $lab bash $N/scripts/$sc
