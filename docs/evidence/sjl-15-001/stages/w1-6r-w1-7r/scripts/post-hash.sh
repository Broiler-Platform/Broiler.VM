#!/usr/bin/env bash
# post-hash.sh: after every retake run has ended (outside any lock): (1) each in-run hash list checked as it stands
# (ev/base/hashes.txt, ev/base/bytes-run/hashes.txt, ev/after/hashes.txt), into notes-r/hash-check.txt; (2) one list per
# side covering every retained file, written now: ev/base/hashes-post.txt (every file under ev/base, bytes-run/ and logs/
# included; excluded: hashes-post.txt itself), ev/after/hashes-post.txt (likewise), notes-r/hashes-post.txt (every file
# under notes-r: gate logs, disk samples, scripts, comparison data; excluded: hashes-post.txt itself). Reads and writes
# those lists only.
EV=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev; NR=$EV/notes-r
{ echo "# in-run hash lists as they stand, $(date -u +%FT%TZ)"
  for l in base/hashes.txt base/bytes-run/hashes.txt after/hashes.txt; do d=$(dirname $EV/$l)
    out=$(cd $d && sha256sum -c $(basename $l) 2>&1); n=$(wc -l < $EV/$l); ok=$(grep -c ': OK$' <<<"$out")
    echo "$l: entries $n, OK $ok${out:+; not OK: $(grep -v ': OK$' <<<"$out" | grep -v WARNING | tr '\n' ';')}"; done; } > $NR/hash-check.txt
for s in base after; do ( cd $EV/$s && find . -type f ! -name hashes-post.txt | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $EV/$s/hashes-post.txt; done
( cd $NR && find . -type f ! -name hashes-post.txt | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $NR/hashes-post.txt
for f in $EV/base/hashes-post.txt $EV/after/hashes-post.txt $NR/hashes-post.txt; do echo "$(date -u +%FT%TZ) ${f#$EV/}: $(wc -l < $f) files, sha256 $(sha256sum $f | cut -d' ' -f1)" >> $NR/hash-check.txt; done
