"""table.py <mode> <part-a-local dir> <rows.tsv>: W2-8b's tables, outside every lock, after the locked runs of a mode
have ended (window 1's a-table.py's readings, predeclared.md items 3-5). Reads each run's rows.tsv, whose last field is
the process's own `result|path|variant|verdict|family|dimension|kind|features|detail` row for that row's variant.
  mode c: writes cprime-reruns.tsv (each (c') row: base re-run verdict/dimension, after re-run verdict/dimension, and
          "same" when both rows are present and equal in verdict and, when Exhausted, dimension, else "NO"),
          e-owed.tsv (the (c') ids with "NO", one per line; empty file if none) and unclassified.tsv (each row outside
          C4, each form: verdict, kind and detail at base and after).
  mode e: writes race.tsv (each owed row: the base and after (e) runs' verdicts and dimensions, whether they are the
          same, whether either is on the wall clock, each run's kind and detail).
A row whose first process failed under answer 35c (its rows.tsv has a "-rerun" label) is shown with both processes; the
reading uses the rerun's row and the table marks it "35c" (an owner item before judgement). No verdict on any row, no
class: data only."""
import sys
mode, P, ROWS = sys.argv[1], sys.argv[2], sys.argv[3]
spec = [l.rstrip("\n").split("\t") for l in open(ROWS) if l.strip() and not l.startswith("#")]
def runs(side):
    d = {}
    for l in open("%s/%s/rows.tsv" % (P, side)):
        f = l.rstrip("\n").split("\t")
        if f[0] == "id": continue
        d.setdefault((f[0], f[1]), []).append(f)
    return d
def parse(rowline):
    p = rowline.split("|")
    if len(p) != 9: return None
    return dict(verdict=p[3], family=p[4], dimension=p[5], kind=p[6], detail=p[8])
def pick(d, key):
    lines = d.get(key, [])
    if not lines: return None, "absent", ""
    used = lines[-1]; tag = "35c rerun" if used[3].endswith("-rerun") else "-"
    return parse(used[6]), tag, " / ".join("%s rc=%s" % (x[3], x[4]) for x in lines)
def vd(r):
    if r is None: return "absent"
    return r["verdict"] + ("/" + r["dimension"] if r["dimension"] else "")
if mode == "c":
    b, a = runs("base"), runs("after")
    out = ["id\tform\tpath\tvariant\thosted base -> after\tbase re-run\tafter re-run\tsame\tbase processes\tafter processes\t35c"]
    owed = []
    for s in spec:
        if s[1] != "c'": continue
        rid, form, path, var, hosted = s[0], s[2], s[3], s[4], s[5]
        rb, tb, pb = pick(b, (rid, form)); ra, ta, pa = pick(a, (rid, form))
        same = rb is not None and ra is not None and rb["verdict"] == ra["verdict"] and (rb["verdict"] != "Exhausted" or rb["dimension"] == ra["dimension"])
        if not same: owed.append(rid)
        out.append("\t".join([rid, form, path, var, hosted, vd(rb), vd(ra), "same" if same else "NO", pb, pa, "35c" if "35c" in (tb + ta) else "-"]))
    open("%s/cprime-reruns.tsv" % P, "w").write("\n".join(out) + "\n")
    open("%s/e-owed.tsv" % P, "w").write("".join("%s\n" % r for r in owed))
    out = ["id\tform\tpath\tvariant\thosted base -> after (pair)\tbase verdict\tbase kind\tbase detail\tafter verdict\tafter kind\tafter detail\tbase processes\tafter processes\t35c"]
    for s in spec:
        if s[1] == "c'": continue
        for form in s[2].split(","):
            rb, tb, pb = pick(b, (s[0], form)); ra, ta, pa = pick(a, (s[0], form))
            g = lambda r, k: (r or {}).get(k, "absent")
            out.append("\t".join([s[0], form, s[3], s[4], s[5], vd(rb), g(rb, "kind"), g(rb, "detail"), vd(ra), g(ra, "kind"), g(ra, "detail"), pb, pa, "35c" if "35c" in (tb + ta) else "-"]))
    open("%s/unclassified.tsv" % P, "w").write("\n".join(out) + "\n")
    print("cprime rows %d, owed (e) %d; rows outside C4 (row x form) %d" % (sum(1 for s in spec if s[1] == "c'"), len(owed), len(out) - 1))
else:
    b, a = runs("base-e"), runs("after-e")
    owed = [l.strip() for l in open("%s/e-owed.tsv" % P) if l.strip()]
    out = ["id\tform\tpath\tvariant\tbase (e) run\tafter (e) run\tsame\teither on the wall clock\tbase kind/detail\tafter kind/detail\t35c"]
    for s in spec:
        if s[0] not in owed: continue
        form = s[2]
        rb, tb, pb = pick(b, (s[0], form)); ra, ta, pa = pick(a, (s[0], form))
        same = rb is not None and ra is not None and rb["verdict"] == ra["verdict"] and rb["dimension"] == ra["dimension"]
        wall = any(r is not None and r["verdict"] == "Exhausted" and r["dimension"] == "WallClock" for r in (rb, ra))
        kd = lambda r: "absent" if r is None else "%s / %s" % (r["kind"], r["detail"])
        out.append("\t".join([s[0], form, s[3], s[4], vd(rb), vd(ra), "same" if same else "NO", "yes" if wall else "no", kd(rb), kd(ra), "35c" if "35c" in (tb + ta) else "-"]))
    open("%s/race.tsv" % P, "w").write("\n".join(out) + "\n")
    print("(e) rows %d" % (len(out) - 1))
