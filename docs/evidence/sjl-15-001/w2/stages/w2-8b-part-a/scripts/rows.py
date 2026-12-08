"""rows.py <compare dir> <out rows.tsv> <out c4-rows.txt>: W2-8b, outside every lock. Reads the two --same-form outputs
(same-form-bytecode.txt, same-form-native.txt) as the tool prints them ("## (<class>) <title>: N - admitted|NOT ADMITTED"
then "  <path> [<variant>]: <before> -> <after>  <note>") and lists, mechanically and with no reading:
  - C4 rows by the tool's class: (a), (b), (c'); each with pair (form), path, variant, base -> after verdict/dimension;
  - rows in no C4 kind: the tool's (b-unexempted) and (unclassified) classes;
  - rows.tsv for the locked runs (window 1's form: id, class, forms, path, variant, hosted): each (c') row once, in its
    pair's form (ids c1..); each row outside C4 once per (path, variant), in both forms (ids u1..). (a) and (b) rows are
    listed, not re-run: sjl-13-001's C4 asks re-runs of (c') rows only.
A class header the script does not know, or a row line it cannot parse, stops it (exit 3)."""
import re, sys
C, OUT, LIST = sys.argv[1], sys.argv[2], sys.argv[3]
KNOWN = {"a": "C4 (a)", "b": "C4 (b)", "c'": "C4 (c')", "b-unexempted": "outside C4", "unclassified": "outside C4"}
rows = []
for pair in ("bytecode", "native"):
    cls = None
    for n, line in enumerate(open("%s/same-form-%s.txt" % (C, pair), encoding="utf-8"), 1):
        line = line.rstrip("\n")
        m = re.match(r"^## \((.+?)\) (.*): (\d+) - (admitted|NOT ADMITTED)$", line)
        if m:
            cls = m.group(1)
            if cls not in KNOWN:
                print("STOP: unknown class %r at same-form-%s.txt:%d" % (cls, pair, n)); sys.exit(3)
            continue
        if line.startswith("  ") and cls:
            if line.strip().startswith("..."):
                print("STOP: a truncated listing at same-form-%s.txt:%d" % (pair, n)); sys.exit(3)
            m = re.match(r"^  (\S+) \[(\w+)\]: (\S+) -> (\S+)(?:  (.*))?$", line)
            if not m:
                print("STOP: cannot parse same-form-%s.txt:%d: %r" % (pair, n, line)); sys.exit(3)
            rows.append(dict(pair=pair, cls=cls, path=m.group(1), variant=m.group(2), before=m.group(3), after=m.group(4), note=m.group(5) or "", line=n))
        elif not line.startswith("  "):
            if not line.startswith("## "):
                cls = None if line == "" or line.startswith("# ") else cls
out = ["# id\tclass\tforms\tpath\tvariant\thosted base -> after (pair)"]
lst = ["# W2-8b rows from the two --same-form comparisons, by the tool's class (rows.py; no reading, no verdict)"]
ci = ui = 0
seen_u = {}
for kind in ("a", "b", "c'"):
    sel = [r for r in rows if r["cls"] == kind]
    lst.append("## C4 (%s): %d" % (kind, len(sel)))
    for r in sel:
        rid = "-"
        if kind == "c'":
            ci += 1; rid = "c%d" % ci
            out.append("%s\tc'\t%s\t%s\t%s\t%s -> %s (%s)" % (rid, r["pair"], r["path"], r["variant"], r["before"], r["after"], r["pair"]))
        lst.append("%s\t%s\t%s [%s]\t%s -> %s\tsame-form-%s.txt:%d\t%s" % (rid, r["pair"], r["path"], r["variant"], r["before"], r["after"], r["pair"], r["line"], r["note"][:200]))
lst.append("## C4 (e): owed only where a (c') row's two re-runs do not agree (after Part 3)")
sel = [r for r in rows if KNOWN[r["cls"]] == "outside C4"]
lst.append("## in no C4 kind (the tool's b-unexempted and unclassified): %d" % len(sel))
for r in sel:
    key = (r["path"], r["variant"])
    if key not in seen_u:
        ui += 1; seen_u[key] = "u%d" % ui
        out.append("%s\t%s\tbytecode,native\t%s\t%s\t%s -> %s (%s)" % (seen_u[key], r["cls"], r["path"], r["variant"], r["before"], r["after"], r["pair"]))
    lst.append("%s\t%s\t%s\t%s [%s]\t%s -> %s\tsame-form-%s.txt:%d\t%s" % (seen_u[key], r["cls"], r["pair"], r["path"], r["variant"], r["before"], r["after"], r["pair"], r["line"], r["note"][:200]))
open(OUT, "w").write("\n".join(out) + "\n")
open(LIST, "w").write("\n".join(lst) + "\n")
print("rows: %d listed; (c') %d; outside C4 %d (distinct path-variant %d)" % (len(rows), ci, len(sel), ui))
