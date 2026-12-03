"""order-check.py <ev> <table.tsv> <out>: for every row compare-first.py marked "differs", whether the two outputs, under
the same predeclared masks (compare-first.py's mask(), imported unchanged), hold the same lines in another order
(same multiset), and, for line-sorted equality failing, how many masked lines are only in one. Informational data for
the owner; it changes no result of table.tsv (an order difference is not a predeclared mask)."""
import collections, importlib.util, os, sys
ev, table, out = sys.argv[1], sys.argv[2], sys.argv[3]
here = os.path.dirname(os.path.abspath(__file__))
sys.argv = ["compare-first.py", ev, os.path.join(os.path.dirname(table), "_unused")]
src = open(os.path.join(here, "compare-first.py")).read().split("rows, ndiff = [], 0")[0]
g = {}; exec(compile(src, "compare-first.py", "exec"), g)
res = []
for line in open(table).read().splitlines()[1:]:
    side, rel, result = line.split("\t")[:3]
    if not result.startswith("differs"): continue
    if side == "base-bytes":
        a = os.path.join(ev, "base", "bytes-run", "archive.txt"); b = os.path.join(ev, "base-first", "archive.txt"); rel2 = "archive.txt"
    else:
        a = os.path.join(ev, side, rel); b = os.path.join(ev, side + "-first", rel); rel2 = rel
    try:
        la = g["content"](a).decode().splitlines(); lb = g["content"](b).decode().splitlines()
    except UnicodeDecodeError:
        res.append(f"{side}\t{rel}\tbinary"); continue
    if os.path.basename(rel2) == "archive.txt":
        la = [x for x in la if not x.startswith("made ")]; lb = [x for x in lb if not x.startswith("made ")]
    u = set(); ma = collections.Counter(g["mask"](x, rel2, u) for x in la); mb = collections.Counter(g["mask"](x, rel2, u) for x in lb)
    if ma == mb: res.append(f"{side}\t{rel}\tsame masked lines in another order ({sum(ma.values())} lines)")
    else:
        oa, ob = ma - mb, mb - ma
        res.append(f"{side}\t{rel}\tmasked lines only in the retake {sum(oa.values())}, only in the first {sum(ob.values())}; e.g. retake {list(oa)[:2]} first {list(ob)[:2]}")
open(out, "w").write("\n".join(res) + "\n"); print("\n".join(res))
