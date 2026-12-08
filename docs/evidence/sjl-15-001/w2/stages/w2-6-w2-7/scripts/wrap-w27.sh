#!/usr/bin/env bash
# wrap-w27.sh <label> <command...>: the one command each W2-7 run's run.sh invocation runs, inside the gate's lock.
# W2-6's wrap-w2.sh (sha256 f01163f8...) with two path changes so that no W2-6 file is written: the scripts are checked
# against ev/notes/scripts-w27.sha256 (not W2-6's scripts.sha256), and the lowest disk sample is appended to
# ev/notes/disk-low-w27.txt (not W2-6's disk-low.txt). Otherwise as written: (1) every script of the stage checked
# against its hash, recorded before the run, else exit 7 and nothing is run; (2) a disk sampler (df -m / every 5 s)
# for the whole run, into ev/notes/disk-samples-<label>.txt (answer 37c: a scripted step of the run, no build, test or
# run); (3) the command; the sampler stopped (its own pid) and the command's exit returned.
NR=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes
lab=$1; shift
{ echo "# $lab $(date -u +%FT%TZ)"; ( cd $NR && sha256sum -c scripts-w27.sha256 ); r1=$?; echo "rc $r1"; } > $NR/script-check-$lab.txt 2>&1
grep -q '^rc 0$' $NR/script-check-$lab.txt || exit 7
DS=$NR/disk-samples-$lab.txt
echo "# $lab: df -m / available MiB, every 5 s, from $(date -u +%FT%TZ)" > $DS
( while :; do echo "$(date -u +%FT%TZ) $(df -m / | awk 'NR==2{print $4}')"; sleep 5; done ) >> $DS &
sp=$!
"$@"; rc=$?
kill $sp 2>/dev/null; wait $sp 2>/dev/null
echo "$(date -u +%FT%TZ) $(df -m / | awk 'NR==2{print $4}')" >> $DS
echo "$lab: rc=$rc; lowest free sample (time MiB): $(grep -v '^#' $DS | sort -k2,2n | head -1); samples $(grep -vc '^#' $DS); ended $(date -u +%FT%TZ)" >> $NR/disk-low-w27.txt
exit $rc
