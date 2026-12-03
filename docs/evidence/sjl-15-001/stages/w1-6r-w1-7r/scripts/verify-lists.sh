#!/usr/bin/env bash
# verify-lists.sh <dir> <label>: runs sha256sum -c on each hash list of a first-taking side folder, from that folder,
# and prints per list: entries, OK, FAILED (and the failing names). Reads only.
d=$1; lab=$2; cd "$d" || exit 2
echo "# $lab $(date -u +%FT%TZ) in $d"
for l in hashes.txt hashes-logs-gate.txt hashes-inrun.txt hashes-hand.txt; do
  [ -f "$l" ] || continue
  out=$(sha256sum -c "$l" 2>&1); n=$(wc -l < "$l"); ok=$(grep -c ': OK$' <<<"$out"); bad=$(grep -v ': OK$' <<<"$out" | grep -v '^sha256sum: WARNING' )
  echo "$l: entries $n, OK $ok, not OK $((n-ok))${bad:+; not OK: $(echo "$bad" | tr '\n' ';')}"
done
if [ -f measurement/hashes.txt ]; then out=$( cd measurement && sha256sum -c hashes.txt 2>&1 ); echo "measurement/hashes.txt: entries $(wc -l < measurement/hashes.txt), OK $(grep -c ': OK$' <<<"$out")"; fi
if [ -f compare/bytes.sha256 ]; then out=$( cd compare && sha256sum -c bytes.sha256 2>&1 ); echo "compare/bytes.sha256: entries $(wc -l < compare/bytes.sha256), OK $(grep -c ': OK$' <<<"$out")${out:+; $(grep -v ': OK$' <<<"$out" | tr '\n' ';')}"; fi
echo "files $(find . -type f | wc -l), content listing sha256 $(find . -type f -print0 | LC_ALL=C sort -z | xargs -0 sha256sum | sha256sum | cut -d' ' -f1)"
