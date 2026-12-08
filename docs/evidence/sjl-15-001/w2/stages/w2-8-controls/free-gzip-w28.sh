#!/usr/bin/env bash
# free-gzip-w28.sh (W2-8, brief-w2-8.md "Disk", which allows W2-7's Disk rules with the same folders; run outside every lock,
# before the first control, where a floor stop can be predicted): W2-7's free-gzip-w27.sh method, unchanged but for paths, over the folders this brief names. gzip -9n
# each regular file over 1 MiB, not already .gz, that is text (grep -Iq), under the completed, merged stage folders
# SCRATCH/sjl-rest/js-*, vm-*, rx-*, s2/ (not s2/ev2/scripts/), sjl152/ and w2/ev/notes/verify-w26/, largest first, until
# the originals compressed total at least 400 MiB; never a file any symlink under SCRATCH resolves to; never a script a
# run reads (the gate's scripts are under s2/ev2/scripts/, left out). Each original's path, size and sha256 is written to
# ev/notes-c/freed-w28.txt BEFORE it is compressed; after, zcat | sha256sum must reproduce it, else the original is
# restored. Hash lists in those folders keep naming the uncompressed files; zcat <file>.gz | sha256sum gives each.
# Nothing is deleted (no duplicate is removed).
set -u
S=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad
R=$S/sjl-rest
F=$R/w2/ev/notes-c/freed-w28.txt
[ ! -e $F ] || { echo "REFUSED: $F exists"; exit 3; }
cd $R
find $S -type l -print0 | xargs -0 -r readlink -f 2>/dev/null | LC_ALL=C sort -u > $R/w2/ev/notes-c/symlink-targets-w28.txt
echo "# freed-w28.txt: W2-8 disk step, started $(date -u +%FT%TZ); df -m / available $(df -m / | awk 'NR==2{print $4}') MiB" > $F
echo "# hash lists under these folders name the uncompressed files; for each line below, zcat <path>.gz | sha256sum gives the sha256 recorded" >> $F
echo "# columns: path (relative to SCRATCH/sjl-rest), size bytes, sha256 of the original, then a check line" >> $F
find js-* vm-* rx-* s2 sjl152 w2/ev/notes/verify-w26 -type f -size +1M ! -name '*.gz' ! -path 's2/ev2/scripts/*' -printf '%s\t%p\n' | LC_ALL=C sort -t$'\t' -k1,1nr -k2,2 > $R/w2/ev/notes-c/gzip-candidates-w28.txt
total=0
while IFS=$'\t' read sz f; do
  [ $total -ge $((400*1048576)) ] && break
  grep -Iq . "$f" || continue
  grep -qxF "$R/$f" $R/w2/ev/notes-c/symlink-targets-w28.txt && { printf 'SKIPPED\t%s\ta symlink target\n' "$f" >> $F; continue; }
  h=$(sha256sum "$f" | cut -d' ' -f1)
  printf '%s\t%s\t%s\n' "$f" "$sz" "$h" >> $F
  if gzip -9n "$f"; then
    h2=$(zcat "$f.gz" | sha256sum | cut -d' ' -f1)
    if [ "$h2" = "$h" ]; then printf 'ok\t%s.gz\t%s\tzcat-sha256 equal\n' "$f" "$(stat -c %s "$f.gz")" >> $F; total=$((total + sz))
    else gunzip "$f.gz"; printf 'RESTORED\t%s\tzcat-sha256 %s differs\n' "$f" "$h2" >> $F; fi
  else printf 'SKIPPED\t%s\tgzip refused\n' "$f" >> $F; fi
done < $R/w2/ev/notes-c/gzip-candidates-w28.txt
echo "# ended $(date -u +%FT%TZ); originals compressed $total bytes; df -m / available $(df -m / | awk 'NR==2{print $4}') MiB" >> $F
tail -1 $F
