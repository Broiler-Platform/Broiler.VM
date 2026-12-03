# tar-members-sha256.py <archive.tar.gz>: prints "sha256  path" for every regular member, the first path component
# (the folder the archive was made from) stripped, C-sorted: the format of compare/bytes-after.files.sha256.
import sys, tarfile, hashlib
rows = []
with tarfile.open(sys.argv[1], mode='r|gz') as t:
    for m in t:
        if not m.isfile(): continue
        rows.append((m.name.split('/', 1)[1].encode(), hashlib.sha256(t.extractfile(m).read()).hexdigest()))
rows.sort()
sys.stdout.write(''.join(f'{h}  {p.decode()}\n' for p, h in rows))
