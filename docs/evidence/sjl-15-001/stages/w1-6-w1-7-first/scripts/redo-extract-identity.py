# redo-extract-identity.py <tree.sha256.gz>: reads a tar of the after commit's src/tests/corpus/parse-1 and
# src/tests/conformance/pins on stdin (git archive, as w17-bytes-redo.sh:14 made it), hashes every member, and checks
# each against the W1-7 full archive's per-file list (after/tree.sha256.gz). Prints counts and the members' digest.
import sys, tarfile, hashlib, gzip
full = {}
for line in gzip.open(sys.argv[1], 'rt'):
    h, p = line.rstrip('\n').split('  ', 1)
    full[p[2:] if p.startswith('./') else p] = h
rows = []
with tarfile.open(fileobj=sys.stdin.buffer, mode='r|') as t:
    for m in t:
        if not m.isfile(): continue
        h = hashlib.sha256(t.extractfile(m).read()).hexdigest()
        rows.append((m.name, h))
rows.sort()
missing = [p for p, h in rows if p not in full]
differ = [p for p, h in rows if p in full and full[p] != h]
sub = [p for p in full if p.startswith('src/tests/corpus/parse-1/') or p.startswith('src/tests/conformance/pins/')]
lst = ''.join(f'{h}  {p}\n' for p, h in rows)
print(f'members {len(rows)}; in full-archive list {len(rows)-len(missing)}; missing {len(missing)}; differing {len(differ)}; full-archive files under the two paths {len(sub)}')
print(f'members-list-sha256 {hashlib.sha256(lst.encode()).hexdigest()} (sha256 of "sha256  path" lines, C-sorted)')
