#!/usr/bin/env bash
# go-w26.sh: the one command that takes W2-6's locked base run: SCRATCH/sjl-rest/s2/ev2/scripts/run.sh (its lock
# /dev/shm/s2-gate.lock held from before the gate until it exits; machine records before and after; PR-31, PR-3) around
# wrap-w2.sh (scripts checked against scripts.sha256, the disk sampler) around w26-base.sh. Window 2 is the only user of
# the gate; /dev/shm/w2-ready is not used and /dev/shm/w2-push-pending is never created.
S=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad
N=$S/sjl-rest/w2/ev/notes
bash $S/sjl-rest/s2/ev2/scripts/run.sh w26-base $N/gate/w26-base $N -- bash $N/scripts/wrap-w2.sh w26-base bash $N/scripts/w26-base.sh
