"""i7-union-w27.py <tree> <closures dir>...: W2-7 (answer 39c, carried by PR-W2-16): the I7 union record written beside
each closures folder of part I's run, inside the locked after run, by the after tree's own
eng/admitted_packages.write_identities. Window 1's W1-9 script (committed at 82990052 as
docs/evidence/sjl-15-001/after/judgement/scripts/i7-union.py.txt, blob 1cdd00b0) with three changes: the first
argument is the after tree, read before it is deleted, in place of W1-9's worktree; an existing target is refused with
exit 1 in place of an assert; and the exit code is 1 when any entry differs (W1-9's script always exited 0). It writes
<closures dir>/admitted-packages.json over the union of the packages the per-root records i7-<root>/admitted-packages.json
name, and checks every entry it writes equals, field for field, the entry of the same id in each per-root record.
Nothing part I wrote is changed. Exit 1 if an entry differs or a target already exists."""
import glob, importlib.util, json, os, sys
wt = sys.argv[1]
sys.path.insert(0, os.path.join(wt, 'eng'))
spec = importlib.util.spec_from_file_location('admitted_packages', os.path.join(wt, 'eng', 'admitted_packages.py'))
ap = importlib.util.module_from_spec(spec); spec.loader.exec_module(ap)
total_bad = 0
for d in sys.argv[2:]:
    per = {}
    for f in sorted(glob.glob(os.path.join(d, 'i7-*', 'admitted-packages.json'))):
        for e in json.load(open(f))['admittedPackages']:
            per.setdefault(e['id'], []).append((f, e))
    target = os.path.join(d, 'admitted-packages.json')
    if os.path.exists(target):
        print('REFUSED: %s exists' % target); sys.exit(1)
    recs = ap.write_identities(d, sorted(per), root=wt)
    bad = 0
    for r in recs:
        for f, e in per[r['id']]:
            if e != r: bad += 1; print('DIFFERS', r['id'], f)
    total_bad += bad
    print('%s: %d packages from %d per-root records; entries differing from a per-root record: %d' % (d, len(recs), len(glob.glob(os.path.join(d, 'i7-*', 'admitted-packages.json'))), bad))
sys.exit(1 if total_bad else 0)
