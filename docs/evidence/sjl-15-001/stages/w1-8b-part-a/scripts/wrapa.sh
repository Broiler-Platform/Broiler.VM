#!/usr/bin/env bash
# wrapa.sh <label> <command...>: the one command a W1-8b run.sh invocation runs, inside the gate's lock (W1-8's
# notes-c/scripts/wrapc.sh's shape, for this stage's lists). Scripted steps only: (1) every script of this stage
# (notes-a/scripts.sha256) and the reused lib.sh and its siblings (ev/notes/scripts-fix.sha256) checked against the
# hashes recorded before, else exit 7 and nothing is run; (2) a disk sampler (df -m / every 5 s) for the whole run, into
# notes-a/disk-samples-<label>.txt, its lowest sample appended to notes-a/disk-low.txt; (3) the command; the sampler
# stopped (its own pid) and the command's exit code returned.
NA=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes-a
lab=$1; shift
{ echo "# $lab $(date -u +%FT%TZ)"; ( cd $NA && sha256sum -c scripts.sha256 ); r1=$?; ( cd $NA/../notes && sha256sum -c scripts-fix.sha256 ); r2=$?; echo "rc $r1 $r2"; } > $NA/script-check-$lab.txt 2>&1
grep -q '^rc 0 0$' $NA/script-check-$lab.txt || exit 7
DS=$NA/disk-samples-$lab.txt
echo "# $lab: df -m / available MiB, every 5 s, from $(date -u +%FT%TZ)" > $DS
( while :; do echo "$(date -u +%FT%TZ) $(df -m / | awk 'NR==2{print $4}')"; sleep 5; done ) >> $DS &
sp=$!
"$@"; rc=$?
kill $sp 2>/dev/null; wait $sp 2>/dev/null
echo "$(date -u +%FT%TZ) $(df -m / | awk 'NR==2{print $4}')" >> $DS
echo "$lab: rc=$rc; lowest free sample (time MiB): $(grep -v '^#' $DS | sort -k2,2n | head -1); samples $(grep -vc '^#' $DS); ended $(date -u +%FT%TZ)" >> $NA/disk-low.txt
exit $rc
