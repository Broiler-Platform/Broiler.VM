"""fix-review-1.py <ev> <out>: data asked for by the review of the retake's records (fixer, 2026-12-02; outside any lock,
after every retake run had ended). Reads the retake and first-taking outputs only; writes <out> only. It changes no result
of retake-vs-first/table.tsv; compare-first.py's mask() and content() are imported unchanged (as order-check.py does).

1. masks needed: for every table.tsv row "identical-under-masks", which of the masks compare-first.py recorded as used
   are NEEDED (with that mask alone switched off the masked texts are no longer equal), and whether the needed masks alone
   give equality. For archive.txt rows: whether the texts are equal once the "made" line is set aside (no mask at all).
2. mask 1's clock pattern (M1[0]) as implemented also matches the clock part of a space-separated date-time
   ("2026-12-02 16:15:58"). (a) rows of table.tsv (identical-under-masks or differs) in which it matched such a clock
   part on either side; (b) every identical-under-masks row recomputed with M1[0] narrowed so that it does not match after
   "YYYY-MM-DD ": still equal or not.
3. partd.trx, both sides: GUIDs, ISO date-times (T- or space-separated), duration="..." values and the _vm_<time>
   deployment root replaced, lines sorted: same multiset or not, and the unsorted first line where the order differs.
4. base-bytes archive.txt against base-first/archive.txt with the "made" line AND the two suite lines set aside.
5. the retake's after compare/bytes-after.files.sha256 and bytes-after-selected.tsv.gz against the first taking's
   compare/bytes-after-redo.files.sha256 and bytes-after-redo-selected.tsv.gz.
6. diffs cut off by compare-first.py (files ending "# ... N more diff lines not shown"), with both kept outputs' hashes."""
import collections, difflib, hashlib, os, re, sys
ev, out = sys.argv[1], sys.argv[2]
here = os.path.dirname(os.path.abspath(__file__))
NR = os.path.join(ev, "notes-r"); RVF = os.path.join(NR, "retake-vs-first")
sys.argv = ["compare-first.py", ev, os.path.join(RVF, "_unused")]
src = open(os.path.join(here, "compare-first.py")).read().split("rows, ndiff = [], 0")[0]
g = {}; exec(compile(src, "compare-first.py", "exec"), g)
NEVER = re.compile(r"(?!x)x")
ORIG = {"M1": list(g["M1"]), "M2": list(g["M2"]), "M3": g["M3"], "M4": list(g["M4"])}
def restore():
    for k, v in ORIG.items(): g[k] = list(v) if isinstance(v, list) else v
def disable(k):
    if k == 3: g["M3"] = NEVER
    else: g[f"M{k}"] = []
def sha(p): return hashlib.sha256(open(p, "rb").read()).hexdigest()

def paths(side, rel):
    if side == "base-bytes":
        n = rel.split(" ")[0]
        if n == "archive.txt": return os.path.join(ev, "base", "bytes-run", "archive.txt"), os.path.join(ev, "base-first", "archive.txt")
        if n.startswith("tree.sha256"): return os.path.join(ev, "base", "bytes-run", n), os.path.join(ev, "base-first", n)
        return os.path.join(ev, "base", "bytes-run", n), os.path.join(ev, "after-first", "compare", n)
    return os.path.join(ev, side, rel), os.path.join(ev, side + "-first", rel)

def lines(side, rel):
    a, b = paths(side, rel)
    la, lb = g["content"](a).decode("utf-8").splitlines(), g["content"](b).decode("utf-8").splitlines()
    if os.path.basename(rel.split(" ")[0]) == "archive.txt":
        la = [x for x in la if not x.startswith("made ")]; lb = [x for x in lb if not x.startswith("made ")]
    return la, lb, rel.split(" ")[0]

def masked_equal(la, lb, name):
    u = set(); return [g["mask"](x, name, u) for x in la] == [g["mask"](x, name, u) for x in lb], u

rows = [l.split("\t") for l in open(os.path.join(RVF, "table.tsv")).read().splitlines()[1:]]
o = [f"# fix-review-1.py output (data only); ev {ev}"]

o.append("\n## 1. masks needed per identical-under-masks row (recorded = compare-first.py's 'masks N' note)")
for side, rel, res, note, *_ in rows:
    if res != "identical-under-masks": continue
    la, lb, name = lines(side, rel)
    if os.path.basename(name) == "archive.txt" and la == lb:
        o.append(f"{side}\t{rel}\trecorded '{note}'\tneeded: none; identical but the made line (run record)"); continue
    restore(); eq, used = masked_equal(la, lb, name)
    assert eq, (side, rel)
    needed = []
    for k in sorted(used):
        if k == 6:  # mask 6 is chosen by file name; the raw texts differ (the row is not "identical"), so it is needed
            if la != lb: needed.append(6)
            continue
        restore(); disable(k)
        if not masked_equal(la, lb, name)[0]: needed.append(k)
    restore()
    for k in {1, 2, 3, 4} - set(needed): disable(k)
    alone = masked_equal(la, lb, name)[0] if 6 not in needed else "n/a (mask 6 only)"
    restore()
    o.append(f"{side}\t{rel}\trecorded '{note}'\tneeded: {','.join(map(str, needed)) or 'none'}\tneeded masks alone give equality: {alone}")

o.append("\n## 2a. rows where mask 1's clock pattern matched the clock part of a space-separated date-time (either side)")
DT_SP = re.compile(r"\d{4}-\d{2}-\d{2} (\d{1,2}:\d{2}:\d{2})")
hit = 0
for side, rel, res, note, *_ in rows:
    if res not in ("identical-under-masks",) and not res.startswith("differs"): continue
    try: la, lb, name = lines(side, rel)
    except UnicodeDecodeError: continue
    n = 0; ex = None
    for x in la + lb:
        for m in DT_SP.finditer(x):
            if ORIG["M1"][0].match(x, m.start(1)):
                n += 1; ex = ex or x[:160]
    if n: hit += 1; o.append(f"{side}\t{rel}\tresult {res}\tlines with such a match {n}; e.g. {ex!r}")
o.append(f"rows with such a match: {hit}")

o.append("\n## 2b. identical-under-masks rows recomputed with M1[0] narrowed (no match after 'YYYY-MM-DD ')")
NARROW = re.compile(r"(?<!\d{4}-\d{2}-\d{2} )" + ORIG["M1"][0].pattern)
for side, rel, res, note, *_ in rows:
    if res != "identical-under-masks": continue
    la, lb, name = lines(side, rel)
    restore(); g["M1"] = [NARROW] + ORIG["M1"][1:]
    o.append(f"{side}\t{rel}\tstill equal with the narrowed pattern: {masked_equal(la, lb, name)[0]}")
restore()

o.append("\n## 3. partd.trx normalised (GUIDs, date-times, duration values, _vm_ root) and sorted")
GUID = re.compile(r"[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}")
DT = re.compile(r"\d{4}-\d{2}-\d{2}[T ]\d{2}:\d{2}:\d{2}(?:\.\d+)?(?:[+-]\d{2}:\d{2}|Z)?")
DUR = re.compile(r'duration="[^"]*"'); ROOT = re.compile(r"_vm_\d{4}-\d{2}-\d{2}_\d{2}_\d{2}_\d{2}")
def norm(x): return ROOT.sub("<ROOT>", DUR.sub('duration="<D>"', DT.sub("<DT>", GUID.sub("<G>", x))))
for side in ("base", "after"):
    a, b = paths(side, "rules/results/partd.trx")
    na = [norm(x) for x in open(a, encoding="utf-8-sig").read().splitlines()]
    nb = [norm(x) for x in open(b, encoding="utf-8-sig").read().splitlines()]
    ca, cb = collections.Counter(na), collections.Counter(nb)
    first = next((i for i, (x, y) in enumerate(zip(na, nb)) if x != y), None)
    o.append(f"{side}\tpartd.trx\tlines retake {len(na)} first {len(nb)}\tsame multiset: {ca == cb}\t"
             f"only in retake {sum((ca - cb).values())}, only in first {sum((cb - ca).values())}\t"
             f"same order: {na == nb}" + (f"; first order difference at line {first + 1}: retake {na[first][:140]!r} first {nb[first][:140]!r}" if first is not None else ""))
    oc = lambda L: collections.Counter(re.search(r'outcome="(\w+)"', x).group(1) for x in L if "<UnitTestResult " in x and 'outcome="' in x)
    o.append(f"{side}\tpartd.trx\toutcomes retake {dict(oc(na))} first {dict(oc(nb))}")

o.append("\n## 4. base-bytes archive.txt vs base-first/archive.txt, the made line and the two suite lines set aside")
a, b = paths("base-bytes", "archive.txt")
strip = lambda p: [x for x in open(p).read().splitlines() if not x.startswith(("made ", "suite archive sha256 ", "suite extracted: "))]
sa, sb = strip(a), strip(b)
o.append(f"equal: {sa == sb}; lines retake {len(sa)} first {len(sb)}; diff: {[x for x in difflib.unified_diff(sb, sa, n=0, lineterm='')][2:]}")
o.append("(the base-bytes run extracted no suite; base-first/archive.txt is W1-6's first record, whose run also extracted the suite)")

o.append("\n## 5. after bytes lists and selected report against the first taking's redo copies")
for r, f in (("compare/bytes-after.files.sha256", "compare/bytes-after-redo.files.sha256"),
             ("compare/bytes-after-selected.tsv.gz", "compare/bytes-after-redo-selected.tsv.gz")):
    pa, pb = os.path.join(ev, "after", r), os.path.join(ev, "after-first", f)
    o.append(f"retake after/{r} {sha(pa)}\tfirst after-first/{f} {sha(pb)}\t{'identical' if sha(pa) == sha(pb) else 'differs'}")

o.append("\n## 6. diffs cut off by compare-first.py (it writes the first 4000 raw diff lines)")
for fn in sorted(os.listdir(os.path.join(RVF, "diffs"))):
    t = open(os.path.join(RVF, "diffs", fn), encoding="utf-8").read().splitlines()
    if t and t[-1].startswith("# ... "):
        side, rel = fn[:-5].split("--", 1); rel = rel.replace("__", "/")
        a, b = paths(side, rel)
        o.append(f"{fn}: {t[-1][2:]}; whole outputs kept: retake {os.path.relpath(a, ev)} {sha(a)}, first {os.path.relpath(b, ev)} {sha(b)}; "
                 "order-check.txt has their masked multiset comparison")

open(out, "w").write("\n".join(o) + "\n"); print("\n".join(o))
