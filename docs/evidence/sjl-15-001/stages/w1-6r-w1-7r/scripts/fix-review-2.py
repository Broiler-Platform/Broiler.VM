"""fix-review-2.py <ev> <out>: fix-review-1.py's item 3 again, with compare-first.py's predeclared masks (mask(), imported
unchanged) applied after the normalisation. fix-review-1.py's item 3 left out the masks, so the xUnit.net elapsed-time
lines ("[xUnit.net 00:00:38.34] Finished: ...", mask 1) counted as differing. Normalisation as there: GUIDs, ISO date-times
(T- or space-separated), duration="..." values and the _vm_<time> deployment root replaced. Data only; no table.tsv result
changes (GUIDs, date-times and the root name are not predeclared masks, so partd.trx stays "differs")."""
import collections, os, re, sys
ev, out = sys.argv[1], sys.argv[2]
here = os.path.dirname(os.path.abspath(__file__))
sys.argv = ["compare-first.py", ev, os.path.join(ev, "notes-r", "retake-vs-first", "_unused")]
src = open(os.path.join(here, "compare-first.py")).read().split("rows, ndiff = [], 0")[0]
g = {}; exec(compile(src, "compare-first.py", "exec"), g)
GUID = re.compile(r"[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}")
DT = re.compile(r"\d{4}-\d{2}-\d{2}[T ]\d{2}:\d{2}:\d{2}(?:\.\d+)?(?:[+-]\d{2}:\d{2}|Z)?")
DUR = re.compile(r'duration="[^"]*"'); ROOT = re.compile(r"_vm_\d{4}-\d{2}-\d{2}_\d{2}_\d{2}_\d{2}")
def norm(x, u): return g["mask"](ROOT.sub("<ROOT>", DUR.sub('duration="<D>"', DT.sub("<DT>", GUID.sub("<G>", x)))), "partd.trx", u)
o = ["# fix-review-2.py output (data only): partd.trx normalised, predeclared masks applied, compared as multisets and in order"]
for side in ("base", "after"):
    u = set()
    na = [norm(x, u) for x in open(os.path.join(ev, side, "rules/results/partd.trx"), encoding="utf-8-sig").read().splitlines()]
    nb = [norm(x, u) for x in open(os.path.join(ev, side + "-first", "rules/results/partd.trx"), encoding="utf-8-sig").read().splitlines()]
    ca, cb = collections.Counter(na), collections.Counter(nb)
    first = next((i for i, (x, y) in enumerate(zip(na, nb)) if x != y), None)
    o.append(f"{side}\tpartd.trx\tlines retake {len(na)} first {len(nb)}\tsame multiset: {ca == cb}\t"
             f"only in retake {sum((ca - cb).values())} {list(ca - cb)[:2]}, only in first {sum((cb - ca).values())} {list(cb - ca)[:2]}\t"
             f"masks used {sorted(u)}\tsame order: {na == nb}"
             + (f"; first order difference at line {first + 1}: retake {na[first][:120]!r} first {nb[first][:120]!r}" if first is not None else ""))
open(out, "w").write("\n".join(o) + "\n"); print("\n".join(o))
