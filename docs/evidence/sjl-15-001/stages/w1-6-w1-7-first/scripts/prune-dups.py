"""prune-dups.py: W1-6/W1-7 disk, as brief-w1-11 allows: delete byte-identical duplicate copies under w1/s0*/,
w1/rehearsal/ and w1/s08/ (files of 20 KiB or more), keeping one copy of each hash (the first path in C order), leaving
<file>.pruned naming the hash and the kept path, logged in w1/s01/freed.txt. Files the judged runs' scripts read
(rehearsal/scripts, rehearsal/twin-workloads, rehearsal/probes, s08/vfy/scripts) are never deleted."""
import collections, datetime, glob, hashlib, os, sys
W1 = "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1"
KEEP = ("rehearsal/scripts/", "rehearsal/twin-workloads/", "rehearsal/probes/", "s08/vfy/scripts/")
roots = sorted(glob.glob(W1 + "/s0*")) + [W1 + "/rehearsal", W1 + "/s08"]
files = set()
for r in roots:
    for d, _, ns in os.walk(r):
        for n in ns:
            p = os.path.join(d, n)
            if not n.endswith(".pruned") and not os.path.islink(p) and os.path.getsize(p) >= 20480:
                files.add(p)
by = collections.defaultdict(list)
for p in sorted(files):
    h = hashlib.sha256()
    with open(p, "rb") as s:
        for b in iter(lambda: s.read(1 << 20), b""):
            h.update(b)
    by[h.hexdigest()].append(p)
lines, freed = [], 0
for h, ps in sorted(by.items()):
    if len(ps) < 2:
        continue
    keep = ps[0]
    for p in ps[1:]:
        rel = os.path.relpath(p, W1)
        if rel.startswith(KEEP) or os.stat(p).st_nlink > 1:
            continue
        size = os.path.getsize(p)
        os.remove(p)
        with open(p + ".pruned", "w") as s:
            s.write("sha256 %s size %d kept w1/%s (pruned %s by W1-6/W1-7, brief-w1-11)\n" % (h, size, os.path.relpath(keep, W1), datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ")))
        freed += size
        lines.append("  w1/%s (%d bytes, sha256 %s) = w1/%s" % (rel, size, h, os.path.relpath(keep, W1)))
now = datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ")
with open(W1 + "/s01/freed.txt", "a") as s:
    s.write("\n%s W1-6/W1-7 judged runs (brief-w1-11): deleted byte-identical duplicate copies (20 KiB or more) under w1/s0*/, w1/rehearsal/ and w1/s08/, one copy of each hash kept, a .pruned file with the hash and the kept path left in place of each, to reach 8192 MiB plus the tree's size free before W1-6's build; freed %d bytes:\n" % (now, freed))
    s.write("\n".join(lines) + "\n")
print(len(lines), freed)
