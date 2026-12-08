#!/usr/bin/env bash
# go-w28b.sh <side> <mode>: the one command that takes each W2-8b locked run. It writes its own pid ($$) to
# notes-a/gate/<label>.pid and then EXECs SCRATCH/sjl-rest/s2/ev2/scripts/run.sh in the same process, so that the pid
# file names the very process that takes and holds the gate's lock (/dev/shm/s2-gate.lock, flock on fd 9, held from
# before the gate until it exits; machine records before and after; PR-31, PR-3) - W2-8's lesson (answer 58a's record):
# the run's end is checked by that pid alone. run.sh runs wrap-w28b.sh (scripts and inputs checked, the disk sampler)
# around a-run-w2.sh <side> <mode>. Labels: a-base, a-after (mode c), e-base, e-after (mode e).
S=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad
N=$S/sjl-rest/w2/ev/notes-a
case "$1/$2" in
  base/c|after/c) lab=a-$1;;
  base/e|after/e) lab=e-$1;;
  *) echo "usage: go-w28b.sh base|after c|e"; exit 2;;
esac
mkdir -p $N/gate
[ ! -e $N/gate/$lab.pid ] || { echo "REFUSED: $N/gate/$lab.pid exists"; exit 3; }
echo $$ > $N/gate/$lab.pid
echo "$(date -u +%FT%TZ) go-w28b.sh $1 $2 pid $$ exec run.sh $lab" >> $N/gate/$lab.launch.txt
exec bash $S/sjl-rest/s2/ev2/scripts/run.sh $lab $N/gate/$lab $N -- bash $N/scripts/wrap-w28b.sh $lab bash $N/scripts/a-run-w2.sh $1 $2
