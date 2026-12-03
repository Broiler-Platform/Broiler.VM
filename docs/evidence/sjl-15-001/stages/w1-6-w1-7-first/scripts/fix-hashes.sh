#!/usr/bin/env bash
# fix-hashes.sh (fix stage after review, 2026-12-02): hash lists taken after every run of W1-6/W1-7 had ended.
# base: the in-run list (hashes.txt, 8e205f6d, written by w16-base.sh:47 while run.sh still held gate/gate.log and
# gate/w16-base.machine.txt open) is kept unchanged as hashes-inrun.txt. after: the list written by hand at
# 13:48:32Z (5ed76d6b, which overwrote w17-after.sh:88's in-run list) is kept unchanged as hashes-hand.txt.
# Each side's hashes.txt is then written again by one rule (after's: no hashes*.txt, no logs/, no gate*), and
# hashes-logs-gate.txt covers what that leaves out: logs/, gate*/ and measurement/hashes.txt.
# notes/scripts-fix.sha256 covers notes/scripts/ now.
set -eu
EV=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev
lst() { LC_ALL=C sort | xargs -d '\n' sha256sum; }
cd $EV/base;  [ -e hashes-inrun.txt ] || mv hashes.txt hashes-inrun.txt
cd $EV/after; [ -e hashes-hand.txt ]  || mv hashes.txt hashes-hand.txt
for s in base after; do cd $EV/$s
  find . -type f ! -name 'hashes*.txt' ! -path './logs/*' ! -path './gate*' | sed 's|^\./||' | lst > hashes.txt
  { find logs gate* -type f; [ -f measurement/hashes.txt ] && echo measurement/hashes.txt; true; } | lst > hashes-logs-gate.txt
done
cd $EV/notes && find scripts -type f | lst > scripts-fix.sha256
