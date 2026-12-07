#!/usr/bin/env bash
# wrapc-w2.sh <label> <command...>: the one command each W2-8 run.sh invocation runs inside the gate's lock (DRAFT of
# 2026-12-07, from window 1's vwrap.sh). (1) W2-8's scripts, the predeclared text and paths.env checked against
# notes-c/scripts.sha256 (written, with scripts-hashed-at.txt, before the first run), else exit 7; (2) df -m / sampled
# every 5 s into notes-c/disk-samples-<label>.txt, the lowest appended to notes-c/disk-low.txt (a scripted step of the
# run itself, answer 37c); (3) the command, its exit code passed on (6 = a control not shown, which stops run-all.sh).
NC=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes-c
lab=$1; shift
{ echo "# $lab $(date -u +%FT%TZ)"; ( cd $NC && sha256sum -c scripts.sha256 ); echo "rc $?"; } > $NC/script-check-$lab.txt 2>&1
grep -q '^rc 0$' $NC/script-check-$lab.txt || exit 7
DS=$NC/disk-samples-$lab.txt
echo "# $lab: df -m / available MiB, every 5 s" > $DS
( while :; do echo "$(date -u +%FT%TZ) $(df -m / | awk 'NR==2{print $4}')"; sleep 5; done ) >> $DS &
sp=$!
"$@"; rc=$?
kill $sp 2>/dev/null; wait $sp 2>/dev/null
echo "$(date -u +%FT%TZ) $(df -m / | awk 'NR==2{print $4}')" >> $DS
echo "$lab: rc=$rc; lowest sample $(grep -v '^#' $DS | sort -k2,2n | head -1); ended $(date -u +%FT%TZ)" >> $NC/disk-low.txt
exit $rc
