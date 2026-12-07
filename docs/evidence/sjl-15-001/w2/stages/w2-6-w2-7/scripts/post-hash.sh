#!/usr/bin/env bash
# post-hash.sh: after W2-6's run, outside the lock: hash lists covering every retained file under ev/base/ (logs/
# included, unlike the in-run hashes.txt) and arm B's binaries in /home/user/w2-armB; counts only, no reading.
set -eu
EV=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev
( cd $EV/base && find . -type f ! -name hashes-post.sha256 | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $EV/base/hashes-post.sha256
( cd /home/user/w2-armB/net10.0 && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $EV/notes/armB-binaries.sha256
{ echo "post-hash $(date -u +%FT%TZ)"
  echo "ev/base: $(wc -l < $EV/base/hashes-post.sha256) files in hashes-post.sha256 (every file under ev/base but the list itself), $(du -sm $EV/base | cut -f1) MiB"
  echo "in-run hashes.txt verifies: $( (cd $EV/base && sha256sum -c --quiet hashes.txt) >/dev/null 2>&1 && echo yes || echo NO)"
  echo "arm B: $(wc -l < $EV/notes/armB-binaries.sha256) files, $(du -sm /home/user/w2-armB | cut -f1) MiB; equal to the in-tree list: $(cmp -s $EV/notes/armB-binaries.sha256 $EV/base/armB-binaries-in-tree.sha256 && echo yes || echo NO)"
} > $EV/notes/post-hash.txt
cat $EV/notes/post-hash.txt
