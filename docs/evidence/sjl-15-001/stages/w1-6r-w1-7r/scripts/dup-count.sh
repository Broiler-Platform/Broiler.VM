#!/usr/bin/env bash
# dup-count.sh: byte-identical duplicates left under w1/s01..s09 and w1/rehearsal (the only deletion brief-w1-12 allows).
# Groups regular files (not .pruned pointers) by sha256; every copy after the first (C-sorted path) is a removable copy.
# Prints the count of removable copies, their apparent bytes and their allocated blocks. Reads only.
W=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1
cd "$W" || exit 2
echo "# dup-count.sh $(date -u +%FT%TZ)"
find s01 s02 s03 s04 s05 s06 s07 s08 s09 rehearsal -type f ! -name '*.pruned' -print0 | LC_ALL=C sort -z \
  | xargs -0 sha256sum | awk '{h=$1; p=substr($0,67); if (h in seen) print p; else seen[h]=1}' > /dev/shm/dup-count.$$
n=$(wc -l < /dev/shm/dup-count.$$)
read -r app blk <<<"$(tr '\n' '\0' < /dev/shm/dup-count.$$ | xargs -0 -r stat -c '%s %b %B' | awk '{a+=$1; b+=$2*$3} END{printf "%d %d", a, b}')"
rm -f /dev/shm/dup-count.$$
awk -v n=$n -v a=${app:-0} -v b=${blk:-0} 'BEGIN{printf "removable duplicate copies %d, apparent %.1f MiB, allocated %.1f MiB\n", n, a/1048576, b/1048576}'
