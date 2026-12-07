#!/usr/bin/env bash
# post-hash.sh: W2-8b's hash lists after every run has ended, outside every lock: part-a-local/hashes.txt over the
# tables and each run's hashes.txt (if part-a-local exists), each run's hashes.txt checked, the hosted-import folders'
# imported.txt file lists checked by sha256sum, and notes-a/hashes-post.sha256 over notes-a, hosted-dl, hosted-import
# and part-a-local. Reads only, except the two lists it writes.
SCR=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad; EV=$SCR/sjl-rest/w2/ev
echo "# post-hash $(date -u +%FT%TZ)"
for s in base after; do
  d=$EV/hosted-import/w2/$s/hosted
  n=$(sed -n '/^files (sha256  size  path/,/^import-finished-at/p' $d/imported.txt | grep -E '^[0-9a-f]{64}  [0-9]+  ' | wc -l)
  ok=$(sed -n '/^files (sha256  size  path/,/^import-finished-at/p' $d/imported.txt | grep -E '^[0-9a-f]{64}  [0-9]+  ' | awk '{print $1"  "$3}' | (cd $d && sha256sum -c 2>&1) | grep -c ': OK$')
  all=$(cd $d && find . -type f ! -name imported.txt | wc -l)
  echo "hosted-import/w2/$s/hosted/imported.txt: lists $n files, $ok verify by sha256sum; the folder holds $all files besides imported.txt; imported.txt sha256 $(sha256sum < $d/imported.txt | cut -d' ' -f1)"
done
c=$EV/hosted-import/w2/compare; [ -f $c/hashes.txt ] && echo "compare/hashes.txt: $(cd $c && sha256sum -c hashes.txt 2>&1 | grep -c ': OK$') OK of $(wc -l < $c/hashes.txt); sha256 $(sha256sum < $c/hashes.txt | cut -d' ' -f1)"
P=$EV/part-a-local
if [ -d $P ]; then
  for r in base after base-e after-e; do [ -f $P/$r/hashes.txt ] && echo "part-a-local/$r/hashes.txt: $(cd $P/$r && sha256sum -c hashes.txt 2>&1 | grep -c ': OK$') OK of $(wc -l < $P/$r/hashes.txt); sha256 $(sha256sum < $P/$r/hashes.txt | cut -d' ' -f1)"; done
  ( cd $P && ls cprime-reruns.tsv e-owed.tsv race.tsv unclassified.tsv base/hashes.txt after/hashes.txt base-e/hashes.txt after-e/hashes.txt 2>/dev/null | xargs -d '\n' sha256sum ) > $P/hashes.txt
  echo "part-a-local/hashes.txt written: $(wc -l < $P/hashes.txt) entries, sha256 $(sha256sum < $P/hashes.txt | cut -d' ' -f1)"
fi
( cd $EV && find notes-a hosted-dl hosted-import part-a-local -type f ! -path 'notes-a/hashes-post.sha256' 2>/dev/null | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $EV/notes-a/hashes-post.sha256
echo "notes-a/hashes-post.sha256: $(wc -l < $EV/notes-a/hashes-post.sha256) entries, sha256 $(sha256sum < $EV/notes-a/hashes-post.sha256 | cut -d' ' -f1)"
