#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
"""Writes comparison-revision-44.txt (bundle sjl-15-001, pin-13/): this family's run on corpus revision 44 on the pin
commit's pin against its run on revision 39 on the pin before, every verdict that moves attributed to a named row of
revisions 40 to 44 of Broiler.JS's conformance/vectors/REVISIONS.md, and the negative control against the run. The pattern
is bundle sjl-9-001's vectors/compare-revision-38.py. Not a run of bundle sjl-15-001's rule; it decides nothing.
Usage: compare-revision-44.py <base.tsv> <after.tsv> <negative-control.tsv> <old vectors dir> <new vectors dir>"""
import collections, hashlib, os, sys
base_p, after_p, nc_p, old_dir, new_dir = sys.argv[1:6]
def sha(p): return hashlib.sha256(open(p, "rb").read()).hexdigest()
def load(p):
    head, d = [], {}
    for l in open(p, encoding="utf-8"):
        if l.startswith("#"): head.append(l.rstrip("\n")); continue
        if l.startswith("id\t"): continue
        x = l.rstrip("\n").split("\t"); d[x[0]] = x
    return head, d
def records(root):
    d = {}
    for dp, _, fs in os.walk(root):
        for f in sorted(fs):
            if not f.endswith(".vectors"): continue
            rec = None
            for line in open(os.path.join(dp, f), encoding="utf-8"):
                line = line.rstrip("\n")
                if not line.strip():
                    if rec is not None: d[rec["id"][0]] = rec; rec = None
                    continue
                if line.startswith("#"): continue
                k, _, v = line.partition(": ")
                if k == "id": rec = collections.defaultdict(list)
                if rec is not None: rec[k].append(v)
            if rec is not None: d[rec["id"][0]] = rec
    return d
# REVISIONS.md's rows 42, 43 and 44 (Broiler.JS cc69a455): the area each adds, and what row 43 classifies for Broiler.VM.
SINCE = {"42": "revision 42 adds the semantics area (decision D61)",
         "43": "revision 43 adds 31 DirectEval vectors the correspondence's probes asked for",
         "44": "revision 44 adds 3 DirectEval vectors, the eval-code inputs of probes V029, V030 and V046"}
VMROW = {"row LB1": "revision 43 classifies it: row LB1, continue to the outer label of a loop's label set (JSD-0083's hand-off H20), "
                    "a correction of Broiler.VM that its SJL-15.3 makes, class F of bundle sjl-15-001's rule",
         "row AB1": "revision 43 classifies it: row AB1, a block function named arguments, a correction of Broiler.VM across both "
                    "engines that its SJL-15.3 answers (JSD-0088's decision D-ab1, class ED at window 1)"}
hb, a = load(base_p); ha, b = load(after_p); hn, n = load(nc_p)
old, new = records(old_dir), records(new_dir)
out = []
w = out.append
w("Comparison of this family's run on corpus revision 44, on the pin commit's pin, with its run on corpus revision 39, on the")
w("pin before it moved, and of the run's negative control with the run. Written by compare-revision-44.py here from the files")
w("below. These are the pin commit's checks, not a run of bundle sjl-15-001's rule, and decide nothing.")
w("")
w(f"base:     run-base-revision-39.tsv.gz here (decompressed {sha(base_p)})")
w(f"after:    run-revision-44.tsv.gz here (decompressed {sha(after_p)})")
w(f"control:  run-negative-control-revision-44.tsv.gz here (decompressed {sha(nc_p)})")
w("vectors:  the extracted archives of e4b6b49e (revision 39) and cc69a455 (revision 44), read record by record")
w("")
w("######## the summary lines (# ...)")
w("base:"); [w("  " + l) for l in hb]
w("after:"); [w("  " + l) for l in ha]
w("")
w("######## the vectors")
added = sorted(set(b) - set(a)); removed = sorted(set(a) - set(b))
w(f"rows: base {len(a)}, after {len(b)}; in both {len(set(a) & set(b))}; only after {len(added)}; only in the base {len(removed)}")
w("rows only after, by file group, class, verdict and since (the semantics area of revisions 42 to 44):")
unattr_added = []
g = collections.Counter()
for i in added:
    since = new.get(i, {}).get("since", ["?"])[0]
    g[("/".join(i.split("/")[:2]), b[i][1], b[i][4], since)] += 1
    if not i.startswith("semantics/") or since not in SINCE: unattr_added.append(i)
for k, c in sorted(g.items()): w(f"  {c:6d}  {k[0]}  {k[1]}  {k[2]}  since {k[3]}  ({SINCE.get(k[3], 'NO ROW NAMES')})")
w("rows only after whose verdict is not a plain match, each with the field that classifies it:")
for i in added:
    if b[i][4] == "match": continue
    fld = new[i].get("divergence.broiler-vm", [""])[0]
    row = next((r for r in VMROW if fld.startswith(r + ":")), None)
    if row is None: unattr_added.append(i)
    w(f"  {i}  class {b[i][1]}  {b[i][4]}  since {new[i]['since'][0]}")
    w(f"          {VMROW.get(row, 'UNATTRIBUTED')}")
w(f"rows only after not attributed: {len(unattr_added)} {unattr_added}")
w("")
w("######## the records of the vectors in both runs, field by field (revision 39 against revision 44)")
fc = collections.Counter()
for i in set(old) & set(new):
    for k in set(old[i]) | set(new[i]):
        if old[i].get(k) != new[i].get(k): fc[("/".join(i.split("/")[:2]), k)] += 1
for (grp, k), c in sorted(fc.items()): w(f"  {c:6d}  {grp}  {k}")
w("  (a field this list does not name is unchanged in every vector of both revisions)")
w("broiler-vm fields among them: " + str(sum(c for (grp, k), c in fc.items() if k.endswith("broiler-vm"))))
w("")
w("######## every verdict that moves, attributed")
moves = [i for i in sorted(set(a) & set(b)) if a[i][4] != b[i][4]]
for i in moves: w(f"  UNATTRIBUTED  {i}  {a[i][4]} -> {b[i][4]}")
w(f"verdicts that move among the vectors in both: {len(moves)}")
w("")
w("######## the vectors in both runs whose verdict does not move, other columns")
oc = collections.Counter(); exp_other = []
for i in sorted(set(a) & set(b)):
    if a[i][4] != b[i][4]: continue
    grp = "/".join(i.split("/")[:2])
    if a[i][1] != b[i][1]:
        dv = lambda r: sorted(k for k in r if k.startswith("divergence."))
        if dv(old[i]) == ["divergence.broiler-js"] and dv(new[i]) == [] and grp.startswith("intl/collation"):
            why = "revision 41 retires its divergence.broiler-js field, Broiler.JS's alone, which its SJL-17.5 cut-over answered"
        else:
            why = "UNATTRIBUTED"
        oc[(grp, f"class {a[i][1]} -> {b[i][1]}", why)] += 1
    if a[i][2] != b[i][2] or a[i][3] != b[i][3]: exp_other.append(i)
for k, c in sorted(oc.items()): w(f"  {c:6d}  {k[0]}  {k[1]}  ({k[2]})")
w(f"expected or rendered column changed with the verdict unchanged: {len(exp_other)} {exp_other[:20]}")
w("")
w("######## the negative control against the run")
diff = [i for i in b if b[i] != n.get(i)] + [i for i in n if i not in b]
w(f"rows that differ: {len(diff)}")
for i in diff: w(f"  run:     {chr(9).join(b[i])}"); w(f"  control: {chr(9).join(n[i])}")
w("summary lines that differ:")
for x, y in zip(ha, hn):
    if x != y: w(f"  run: {x}  | control: {y}")
print("\n".join(out))
