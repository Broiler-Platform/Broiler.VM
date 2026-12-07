#!/usr/bin/env bash
# wrap-w28b.sh <label> <command...>: the one command each W2-8b locked run's run.sh invocation runs, inside the gate's
# lock. W2-7's wrap-w27.sh with paths changed to ev/notes-a: (1) every script of the stage checked against
# notes-a/scripts.sha256 (recorded before the run), and the run's inputs (rows.tsv; e-owed.tsv for an (e) run) against
# notes-a/inputs-<label>.sha256 (written before the launch), else exit 7 and nothing is run; (2) a disk sampler (df -m /
# every 5 s) for the whole run, into notes-a/disk-samples-<label>.txt (answer 37c: a scripted step of the run, no build,
# test or run); (3) the command; the sampler stopped (its own pid) and the command's exit returned.
NR=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes-a
lab=$1; shift
{ echo "# $lab $(date -u +%FT%TZ)"; ( cd $NR && sha256sum -c scripts.sha256 && sha256sum -c inputs-$lab.sha256 ); r1=$?; echo "rc $r1"; } > $NR/script-check-$lab.txt 2>&1
grep -q '^rc 0$' $NR/script-check-$lab.txt || exit 7
DS=$NR/disk-samples-$lab.txt
echo "# $lab: df -m / available MiB, every 5 s, from $(date -u +%FT%TZ)" > $DS
( while :; do echo "$(date -u +%FT%TZ) $(df -m / | awk 'NR==2{print $4}')"; sleep 5; done ) >> $DS &
sp=$!
"$@"; rc=$?
kill $sp 2>/dev/null; wait $sp 2>/dev/null
echo "$(date -u +%FT%TZ) $(df -m / | awk 'NR==2{print $4}')" >> $DS
echo "$lab: rc=$rc; lowest free sample (time MiB): $(grep -v '^#' $DS | sort -k2,2n | head -1); samples $(grep -vc '^#' $DS); ended $(date -u +%FT%TZ)" >> $NR/disk-low.txt
exit $rc
