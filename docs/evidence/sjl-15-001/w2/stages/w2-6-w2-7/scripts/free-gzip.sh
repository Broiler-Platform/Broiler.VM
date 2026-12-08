#!/usr/bin/env bash
# free-gzip.sh (W2-6, brief-w2-6.md "Disk"): gzip -9n each regular file over 1 MiB, not already .gz, under the completed
# window-2 stage notes w2/s00..s07 (s01a and s02rev read as inside that range), w2/rehearsal, w2/s06-review and
# w2/s07-rev-process; none is a symlink target (checked before). Each original's path, size and sha256 is written to
# ev/notes/freed.txt BEFORE it is compressed; after, zcat | sha256sum must reproduce it, else the original is restored.
# Hash lists of those stages keep naming the uncompressed files; zcat <file>.gz | sha256sum reproduces each.
set -u
W2=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2
F=$W2/ev/notes/freed.txt
cd $W2
echo "# freed.txt: W2-6 disk step, started $(date -u +%FT%TZ); df -m / available $(df -m / | awk 'NR==2{print $4}') MiB" >> $F
echo "# hash lists under these folders name the uncompressed files; for each line below, zcat <path>.gz | sha256sum gives the sha256 recorded" >> $F
echo "# columns: path (relative to SCRATCH/sjl-rest/w2), size bytes, sha256 of the original, then a check line" >> $F
find s00 s01 s01a s02 s02rev s03 s04 s05 s06 s07 rehearsal s06-review s07-rev-process -type f -size +1M ! -name '*.gz' | LC_ALL=C sort > $W2/ev/notes/gzip-list.txt
while read f; do
  sz=$(stat -c %s "$f"); h=$(sha256sum "$f" | cut -d' ' -f1)
  printf '%s\t%s\t%s\n' "$f" "$sz" "$h" >> $F
  if gzip -9n "$f"; then
    h2=$(zcat "$f.gz" | sha256sum | cut -d' ' -f1)
    if [ "$h2" = "$h" ]; then printf 'ok\t%s.gz\t%s\tzcat-sha256 equal\n' "$f" "$(stat -c %s "$f.gz")" >> $F
    else gunzip "$f.gz"; printf 'RESTORED\t%s\tzcat-sha256 %s differs\n' "$f" "$h2" >> $F; fi
  else printf 'SKIPPED\t%s\tgzip refused\n' "$f" >> $F; fi
done < $W2/ev/notes/gzip-list.txt
echo "# ended $(date -u +%FT%TZ); df -m / available $(df -m / | awk 'NR==2{print $4}') MiB" >> $F
