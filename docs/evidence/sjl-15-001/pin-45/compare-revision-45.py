#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
"""Writes comparison-revision-45.txt (bundle sjl-15-001, pin-45/): this family's run on corpus revision 45 on this
branch's pin against its run on revision 44 on the pin before, both at engine level, every verdict and column that moves
attributed to row 45 of Broiler.JS's conformance/vectors/REVISIONS.md, and the negative control against the run. The
pattern is pin-13/compare-revision-44.py. Not a run of bundle sjl-15-001's rule; it decides nothing.
Usage: compare-revision-45.py <base.tsv> <after.tsv> <negative-control.tsv> <old vectors dir> <new vectors dir>"""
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
# REVISIONS.md's row 45 (Broiler.JS 783e5759): the four divergence.broiler-vm fields it retires, by reason.
RETIRED = {"semantics/annex-b/ab1/0005": "vm-ab1 (row AB1)",
           "semantics/jumps/lb1/0001": "vm-lb1 (row LB1, JSD-0083's hand-off H20)",
           "semantics/jumps/lb1/0002": "vm-lb1 (row LB1, JSD-0083's hand-off H20)",
           "semantics/jumps/lb1/0003": "vm-lb1 (row LB1, JSD-0083's hand-off H20)"}
WHY = ("revision 45 retires its divergence.broiler-vm field, which SJL-15.3 window 1 corrects and bundle sjl-15-001's "
       "part E lists in class C1 (R0:221)")
hb, a = load(base_p); ha, b = load(after_p); hn, n = load(nc_p)
old, new = records(old_dir), records(new_dir)
out = []
w = out.append
w("Comparison of this family's run on corpus revision 45, on this branch's pin, with its run on corpus revision 44, on the")
w("pin before it moved, both at engine level, and of the run's negative control with the run. Written by")
w("compare-revision-45.py here from the files below. These are the pin move's checks, not a run of bundle sjl-15-001's rule,")
w("and decide nothing.")
w("")
w(f"base:     run-base-revision-44.tsv.gz here (decompressed {sha(base_p)})")
w(f"after:    run-revision-45.tsv.gz here (decompressed {sha(after_p)})")
w(f"control:  run-negative-control-revision-45.tsv.gz here (decompressed {sha(nc_p)})")
w("vectors:  the extracted archives of cc69a455 (revision 44) and 783e5759 (revision 45), read record by record")
w("")
w("######## the summary lines (# ...)")
w("base:"); [w("  " + l) for l in hb]
w("after:"); [w("  " + l) for l in ha]
w("")
w("######## the vectors")
added = sorted(set(b) - set(a)); removed = sorted(set(a) - set(b))
w(f"rows: base {len(a)}, after {len(b)}; in both {len(set(a) & set(b))}; only after {len(added)}; only in the base {len(removed)}")
w(f"records: revision 44 {len(old)}, revision 45 {len(new)}; only in 44 {sorted(set(old) - set(new))}; only in 45 {sorted(set(new) - set(old))}")
w("")
w("######## the records of the vectors in both revisions, field by field (revision 44 against revision 45)")
fc = collections.Counter(); fld_unattr = []
for i in sorted(set(old) & set(new)):
    for k in sorted(set(old[i]) | set(new[i])):
        if old[i].get(k) != new[i].get(k):
            fc[("/".join(i.split("/")[:2]), k)] += 1
            ok = i in RETIRED and (k == "divergence.broiler-vm" and new[i].get(k) is None
                                   or k == "class" and old[i][k] == ["divergence"] and new[i][k] == ["normative"])
            w(f"  {i}  {k}: {old[i].get(k)} -> {new[i].get(k)}")
            w(f"          {('revision 45, ' + RETIRED[i] + ': ' + WHY) if ok else 'UNATTRIBUTED'}")
            if not ok: fld_unattr.append((i, k))
for (grp, k), c in sorted(fc.items()): w(f"  {c:6d}  {grp}  {k}")
w("  (a field this list does not name is unchanged in every vector of both revisions)")
w(f"field changes not attributed: {len(fld_unattr)} {fld_unattr}")
w("")
w("######## every verdict that moves, attributed")
moves = [i for i in sorted(set(a) & set(b)) if a[i][4] != b[i][4]]
unattr = []
for i in moves:
    ok = i in RETIRED and a[i][4] == "match (divergence no longer holds)" and b[i][4] == "match"
    w(f"  {i}  {a[i][4]} -> {b[i][4]}")
    w(f"          {('revision 45, ' + RETIRED[i] + ': ' + WHY) if ok else 'UNATTRIBUTED'}")
    if not ok: unattr.append(i)
w(f"verdicts that move among the vectors in both: {len(moves)}; not attributed: {len(unattr)} {unattr}")
w(f"the four retired fields' vectors after: {[(i, b[i][1], b[i][4]) for i in sorted(RETIRED)]}")
w("")
w("######## the vectors in both runs, other columns")
oc = collections.Counter(); other_unattr = []
for i in sorted(set(a) & set(b)):
    for col, name in ((1, "class"), (2, "expected"), (3, "rendered")):
        if a[i][col] != b[i][col]:
            ok = i in RETIRED and name == "class" and a[i][col] == "divergence" and b[i][col] == "normative"
            oc[("/".join(i.split("/")[:2]), f"{name} {a[i][col]} -> {b[i][col]}", "revision 45, " + WHY if ok else "UNATTRIBUTED")] += 1
            if not ok: other_unattr.append((i, name))
for k, c in sorted(oc.items()): w(f"  {c:6d}  {k[0]}  {k[1]}  ({k[2]})")
w(f"other column changes not attributed: {len(other_unattr)} {other_unattr}")
w("")
w("######## the negative control against the run")
diff = [i for i in b if b[i] != n.get(i)] + [i for i in n if i not in b]
w(f"rows that differ: {len(diff)}")
for i in diff: w(f"  run:     {chr(9).join(b[i])}"); w(f"  control: {chr(9).join(n[i])}")
w("summary lines that differ:")
for x, y in zip(ha, hn):
    if x != y: w(f"  run: {x}  | control: {y}")
print("\n".join(out))
