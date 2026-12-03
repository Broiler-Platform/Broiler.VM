"""compare-first.py <ev> <out>: each retake output against its first taking (brief-w1-12-retake.md, "After the runs"),
under the masks predeclared in notes-r/predeclared.md (b) items 1-4 and 6 and nothing else (item 5 applies only if the
build path differs; it does not: the retake trees are at the first takings' paths), with predeclared-note-2026-12-02.txt
(mask 5's parenthesis not applied). Data only: no reading, no verdict.

Pairs: ev/base vs ev/base-first; ev/after vs ev/after-first; the base-bytes run's ev/base/bytes-run/bytes-base* vs
ev/after-first/compare/bytes-base* (the first taking wrote them there), and ev/base/bytes-run/tree.sha256.gz vs
ev/base-first/tree.sha256.gz (the same commit's full archive). Run records (predeclared (b): logs/, gate*/, steps.tsv,
status.txt, disk.txt, machine records, hashes*.txt, failures.txt, DONE files, and archive.txt's "made" line) are listed,
not compared.

Per file: identical (bytes; for .gz the decompressed content), identical-under-masks (the masks that were needed, by
number), differs (both outputs' differing lines written to <out>/diffs/), only-in-retake, only-in-first, run-record.
Writes <out>/table.tsv and <out>/summary.txt."""
import difflib, gzip, hashlib, os, re, sys

ev, out = sys.argv[1], sys.argv[2]
os.makedirs(os.path.join(out, "diffs"), exist_ok=True)

RUN_RECORD = re.compile(r"(^|/)(logs|gate[^/]*)/|(^|/)(steps\.tsv|status\.txt|disk\.txt|failures\.txt|DONE|J-DONE|"
                        r"hashes[^/]*\.txt|[^/]*machine[^/]*\.(txt|tsv)|keys\.txt|armB-check\.txt)$")
# masks, numbered as predeclared.md (b)
M1 = [re.compile(r"(?<![\dT:])\d{1,2}:\d{2}:\d{2}(?:\.\d+)?(?![\dZ])"),                 # durations hh:mm:ss(.f)
      re.compile(r"\b\d+(?:\.\d+)?\s?(?:ms|[Ss]econds?|sec|s|[Mm]inutes?|min)\b"),        # 12 ms, 1.5 s, 3 Seconds
      re.compile(r"(?i)\b(elapsed|duration|wall)\b[ =:]*[\d.:]+\s?\w*")]                   # elapsed 12.3, duration: 00:01
M2 = [re.compile(r"\b0x[0-9A-Fa-f]{6,}\b"), re.compile(r"\+0x[0-9A-Fa-f]+")]
M3 = re.compile(r"(?i)load ?average|loadavg|load1=")
M4 = [re.compile(r"/home/user/w1-[\w.\-]+(?:/[^\s:'\",;)\]]*)?"), re.compile(r"/tmp/claude-0/[^\s:'\",;)\]]*"),
      re.compile(r"/dev/shm/[^\s:'\",;)\]]*")]

def mask(line, name, used):
    o = line
    if M3.search(line):
        used.add(3); return "<LOAD-AVERAGE LINE>"
    for r in M4:
        line = r.sub("<PATH>", line)
    if line != o: used.add(4)
    p = line
    for r in M2:
        line = r.sub("<ADDR>", line)
    if line != p: used.add(2)
    p = line
    base = os.path.basename(name)
    if base.startswith("lanes.txt") and line.startswith("time\t"):
        line = "\t".join(line.split("\t")[:-1] + ["<MS>"]); used.add(6) if line != p else None
    elif base == "runs.tsv" and "measurement/" in name:
        f = line.split("\t")
        if len(f) == 9 and f[0] != "repetition": line = "\t".join(f[:-1] + ["<MS>"])
        if line != p: used.add(6)
    elif base == "summary.txt" and "measurement/" in name and " | " in line and not line.startswith("#"):
        f = line.split(" | "); line = " | ".join([f[0]] + ["<Q>"] * (len(f) - 1))
        if line != p: used.add(6)
    else:
        for r in M1:
            line = r.sub("<T>", line)
        if line != p: used.add(1)
    return line

def content(path):
    b = open(path, "rb").read()
    if path.endswith(".gz") and not path.endswith(".tar.gz"):
        b = gzip.decompress(b)
    return b

def sha(path): return hashlib.sha256(open(path, "rb").read()).hexdigest()

TS = re.compile(r"\d{4}-\d{2}-\d{2}[T ]\d{2}:\d{2}:\d{2}|[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}")

rows, ndiff = [], 0
def compare(label, rel, a, b):
    global ndiff
    if a and not os.path.exists(a): a = None
    if b and not os.path.exists(b): b = None
    key = f"{label}:{rel}"
    if a is None or b is None:
        rows.append((label, rel, "only-in-retake" if a else "only-in-first", "", sha(a) if a else "", sha(b) if b else "")); return
    if RUN_RECORD.search(rel):
        rows.append((label, rel, "run-record (listed, not compared)", "", sha(a), sha(b))); return
    ca, cb = content(a), content(b)
    if ca == cb:
        rows.append((label, rel, "identical" + (" (decompressed)" if open(a, "rb").read() != open(b, "rb").read() else ""), "", sha(a), sha(b))); return
    try:
        la, lb = ca.decode("utf-8").splitlines(), cb.decode("utf-8").splitlines()
    except UnicodeDecodeError:
        rows.append((label, rel, "differs (binary)", "", sha(a), sha(b))); ndiff += 1; return
    if os.path.basename(rel) == "archive.txt":
        la = [x for x in la if not x.startswith("made ")]; lb = [x for x in lb if not x.startswith("made ")]
    used = set()
    ma, mb = [mask(x, rel, used) for x in la], [mask(x, rel, used) for x in lb]
    d = [x for x in difflib.unified_diff(lb, la, f"first/{rel}", f"retake/{rel}", n=0, lineterm="")]
    if ma == mb:
        res = "identical-under-masks"; note = "masks " + ",".join(str(u) for u in sorted(used)) if used else "made line only"
    else:
        ndiff += 1
        md = [x for x in difflib.unified_diff(mb, ma, n=0, lineterm="") if x[:1] in "+-" and x[:3] not in ("---", "+++")]
        note = f"{len(md)} masked lines differ"
        if all(TS.search(x) for x in md): note += "; every remaining differing line holds a date-time or a GUID"
        res = "differs"
    fn = os.path.join(out, "diffs", key.replace("/", "__").replace(":", "--") + ".diff")
    with open(fn, "w", encoding="utf-8") as f:
        f.write(f"# {key}: {res}; {note}\n# raw unified diff, first taking (-) against the retake (+); retake {a}, first {b}\n")
        f.write("\n".join(d[:4000]) + "\n")
        if len(d) > 4000: f.write(f"# ... {len(d) - 4000} more diff lines not shown\n")
    rows.append((label, rel, res, note, sha(a), sha(b)))

def walk(root, skip=None):
    s = set()
    for d, _, fs in os.walk(root):
        for f in fs:
            r = os.path.relpath(os.path.join(d, f), root)
            if skip and r.startswith(skip): continue
            s.add(r)
    return s

for side in ("base", "after"):
    R, F = os.path.join(ev, side), os.path.join(ev, side + "-first")
    skip = "bytes-run/" if side == "base" else None
    rel = walk(R, skip) | walk(F)
    if side == "after":  # the first taking's base bytes are compared with the base-bytes run below
        rel = {r for r in rel if not r.startswith("compare/bytes-base")}
    for r in sorted(rel):
        compare(side, r, os.path.join(R, r), os.path.join(F, r))
BR, AF = os.path.join(ev, "base", "bytes-run"), os.path.join(ev, "after-first", "compare")
for n in ("bytes-base.tar.gz", "bytes-base-selected.tsv.gz", "bytes-base.files.sha256"):
    compare("base-bytes", n, os.path.join(BR, n), os.path.join(AF, n))
compare("base-bytes", "tree.sha256.gz (vs base-first/tree.sha256.gz)", os.path.join(BR, "tree.sha256.gz"), os.path.join(ev, "base-first", "tree.sha256.gz"))
compare("base-bytes", "archive.txt (vs base-first/archive.txt, suite lines aside)", os.path.join(BR, "archive.txt"), os.path.join(ev, "base-first", "archive.txt"))
for r in sorted(walk(BR)):
    if r not in ("bytes-base.tar.gz", "bytes-base-selected.tsv.gz", "bytes-base.files.sha256", "tree.sha256.gz", "archive.txt"):
        rows.append(("base-bytes", r, "only-in-retake (the base-bytes run's own record)", "", sha(os.path.join(BR, r)), ""))

with open(os.path.join(out, "table.tsv"), "w") as f:
    f.write("side\tpath\tresult\tnote\tretake-sha256\tfirst-sha256\n")
    for r in rows: f.write("\t".join(r) + "\n")
from collections import Counter
c = Counter((r[0], r[2]) for r in rows)
with open(os.path.join(out, "summary.txt"), "w") as f:
    f.write("# retake against first taking, per side and result (compare-first.py; data only)\n")
    for (s, res), n in sorted(c.items()): f.write(f"{s}\t{res}\t{n}\n")
    f.write("# differs:\n")
    for r in rows:
        if r[2].startswith("differs"): f.write(f"{r[0]}\t{r[1]}\t{r[2]}\t{r[3]}\n")
    f.write("# identical-under-masks:\n")
    for r in rows:
        if r[2] == "identical-under-masks": f.write(f"{r[0]}\t{r[1]}\t{r[3]}\n")
print(open(os.path.join(out, "summary.txt")).read())
