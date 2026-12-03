#!/usr/bin/env bash
# post-hash-2.sh (fixer, after review; outside any lock, after every retake run had ended): (1) the five reused scripts
# wrap.sh did not check inside each run (gate run.sh, gate.sh, machine.sh, timed.py; rehearsal twins.py) checked now
# against their full hashes recorded before the runs (notes-r/base/state-2.txt:28, rehearsal/scripts.sha256), into
# notes-r/reused-check-2.txt; (2) every list in notes-r and ev/{base,after}/hashes-post.txt checked as it stands, into
# notes-r/hash-check-2.txt; (3) LAST, notes-r/hashes-post-2.txt: every file under notes-r, written after every other
# notes-r file, with a header naming its exclusions (itself and hashes-post-2.sha256), and its own sha256 into
# notes-r/hashes-post-2.sha256. Nothing is appended to any listed file after the list is taken.
W=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest; EV=$W/w1/ev; NR=$EV/notes-r
{ echo "# reused scripts not covered by wrap.sh's in-run check, checked $(date -u +%FT%TZ) against hashes recorded before the runs"
  sed -n 28p $NR/base/state-2.txt | sed 's/^gate scripts: //' | tr ';' '\n' | grep . | ( cd /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad && sha256sum -c ); echo "rc gate $?"
  ( cd $W/w1/rehearsal/scripts && grep '  twins.py$' ../scripts.sha256 | sha256sum -c ); echo "rc twins $?"; } > $NR/reused-check-2.txt 2>&1
{ echo "# hash lists as they stand, $(date -u +%FT%TZ) (before hashes-post-2.txt is written)"
  for l in base/hashes.txt base/bytes-run/hashes.txt after/hashes.txt base/hashes-post.txt after/hashes-post.txt notes-r/hashes-post.txt; do
    d=$(dirname $EV/$l); out=$(cd $d && sha256sum -c $(basename $l) 2>&1); n=$(grep -vc '^#' $EV/$l); ok=$(grep -c ': OK$' <<<"$out")
    echo "$l: entries $n, OK $ok; not OK: $(grep -v ': OK$' <<<"$out" | grep -v WARNING | tr '\n' ';')"; done; } > $NR/hash-check-2.txt
{ echo "# notes-r/hashes-post-2.txt, $(date -u +%FT%TZ): every file under notes-r; excluded: hashes-post-2.txt itself and hashes-post-2.sha256 (its own hash). Supersedes hashes-post.txt (kept as written; see hash-check-2.txt)."
  ( cd $NR && find . -type f ! -name hashes-post-2.txt ! -name hashes-post-2.sha256 | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ); } > $W/w1/hashes-post-2.txt.tmp
mv $W/w1/hashes-post-2.txt.tmp $NR/hashes-post-2.txt
( cd $NR && sha256sum hashes-post-2.txt ) > $NR/hashes-post-2.sha256
( cd $NR && sha256sum -c hashes-post-2.txt 2>&1 | grep -vc ': OK$'; sha256sum -c hashes-post-2.sha256 )
