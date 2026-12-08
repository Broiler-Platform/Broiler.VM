#!/usr/bin/env bash
# run-all.sh: W2-8's controls in their predeclared order, each its own locked run of the bundle through the gate's
# run.sh (lock /dev/shm/s2-gate.lock held from before the gate to the run's last step; PR-31, R0:80-81), each command
# wrapped by wrapc-w2.sh (hash check, disk sampler). DRAFT of 2026-12-07, revised after review. It runs outside every
# lock and starts nothing while a run is taken; between runs it only reads the exit code. It stops at the first run
# that does not end 0:
#   5 = an answer-35c rerun was taken (a build, a parse-corpus run or a copy-making script failed once); the control
#       stopped measuring, made its revert and checked it; for the owner before judgement ([S], section 3);
#   6 = a control not shown (after its one -again retaking) or its revert check failed, for the owner (plan W2-8, [O]);
#   7 = a script's hash differs; anything else = a stop the run's status.txt names.
# Nothing here is run by hand inside a lock, and nothing else is run on this machine while it runs (the session holds
# every other stage meanwhile).
set -u
SCRATCH=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad
NC=$SCRATCH/sjl-rest/w2/ev/notes-c; NCS=$NC/scripts; E2=$SCRATCH/sjl-rest/s2/ev2/scripts
[ -s $NC/scripts.sha256 ] && [ -s $NC/scripts-hashed-at.txt ] || { echo "run-all: scripts not hashed yet"; exit 7; }
for c in b s k2 d1 d2 f; do
  case $c in d1) cmd=(bash $NCS/c-d.sh 1);; d2) cmd=(bash $NCS/c-d.sh 2);; *) cmd=(bash $NCS/c-$c.sh);; esac
  echo "$(date -u +%FT%TZ) run-all: c-$c starts" >> $NC/run-all.log
  bash $E2/run.sh c-$c $NC/gate/c-$c $NC -- bash $NCS/wrapc-w2.sh c-$c "${cmd[@]}"; rc=$?
  echo "$(date -u +%FT%TZ) run-all: c-$c ended rc=$rc" >> $NC/run-all.log
  [ $rc -eq 0 ] || { echo "$(date -u +%FT%TZ) run-all: STOP after c-$c (rc=$rc); the next control is not started" >> $NC/run-all.log; exit $rc; }
done
echo "$(date -u +%FT%TZ) run-all: every control ran and ended 0" >> $NC/run-all.log
