#!/usr/bin/env bash
# gzip-dryrun.sh: dry run of the brief's allowed compression (brief-w1-12-retake.md, "Before any run" item 3).
# For every regular file over 1 MiB (1048576 bytes) not already .gz/.zip/.xz/.nupkg/.tgz and not a .pruned pointer, under
# w1/s01..s09, w1/rehearsal, ev/base-first, ev/after-first: prints "<original bytes> <gzip -9n bytes> <path from w1/>".
# Writes nothing but stdout; compresses to a pipe only.
W=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1
cd "$W" || exit 2
echo "# gzip-dryrun.sh $(date -u +%FT%TZ): <original bytes> <gzip -9n bytes> <path under w1/>; nothing written"
tot=0; gz=0; n=0
while IFS= read -r -d '' f; do
  o=$(stat -c %s "$f"); g=$(gzip -9n -c "$f" | wc -c)
  printf '  %s %s %s\n' "$o" "$g" "$f"; tot=$((tot+o)); gz=$((gz+g)); n=$((n+1))
done < <(find s01 s02 s03 s04 s05 s06 s07 s08 s09 rehearsal ev/base-first ev/after-first -type f -size +1048576c \
  ! -name '*.gz' ! -name '*.zip' ! -name '*.xz' ! -name '*.nupkg' ! -name '*.tgz' ! -name '*.pruned' -print0 | LC_ALL=C sort -z)
awk -v n=$n -v t=$tot -v g=$gz 'BEGIN{printf "# %d files, original %.1f MiB, gzip %.1f MiB, saved %.1f MiB\n", n, t/1048576, g/1048576, (t-g)/1048576}'
