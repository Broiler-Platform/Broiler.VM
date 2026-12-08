#!/usr/bin/env bash
# post-hash-w27.sh after|base-bytes|measurement: after each W2-7 run, outside the lock: a hash list covering every
# retained file of that run's output folder (logs/ included, unlike the in-run hashes.txt), the in-run hashes.txt
# verified; after the after run also arm A's binaries in /home/user/w2-armA (taken before part J deletes them) against
# the in-tree list. W2-6's post-hash.sh with the side chosen by the argument; counts only, no reading.
set -eu
EV=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev
s=$1; case "$s" in after|base-bytes|measurement) ;; *) echo "usage: post-hash-w27.sh after|base-bytes|measurement"; exit 2;; esac
D=$EV/$s; R=$EV/notes/post-hash-w27-$s.txt
[ ! -e $D/hashes-post.sha256 ] || { echo "REFUSED: $D/hashes-post.sha256 exists"; exit 3; }
( cd $D && find . -type f ! -name hashes-post.sha256 | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $D/hashes-post.sha256
{ echo "post-hash $s $(date -u +%FT%TZ)"
  echo "ev/$s: $(wc -l < $D/hashes-post.sha256) files in hashes-post.sha256 (every file under ev/$s but the list itself), $(du -sm $D | cut -f1) MiB"
  echo "in-run hashes.txt verifies: $( (cd $D && sha256sum -c --quiet hashes.txt) >/dev/null 2>&1 && echo yes || echo NO)"
  if [ "$s" = after ]; then
    ( cd /home/user/w2-armA/net10.0 && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $EV/notes/armA-binaries.sha256
    echo "arm A: $(wc -l < $EV/notes/armA-binaries.sha256) files, $(du -sm /home/user/w2-armA | cut -f1) MiB; equal to the in-tree list: $(cmp -s $EV/notes/armA-binaries.sha256 $D/armA-binaries-in-tree.sha256 && echo yes || echo NO)"
  fi
} > $R
cat $R
