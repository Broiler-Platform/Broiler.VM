"""counts-w27.py <ev folder> [after|base-bytes|measurement ...]: W2-7, after the runs and outside every lock: the
comparison data as COUNTS ONLY (brief-w2-7.md "After the runs"). It reads the retained outputs and prints numbers and
the tools' own summary lines; it classifies nothing against the listing, reads no difference and writes no verdict.
  after:        per B report, the number of lines differing between base run 1 and after run 1 (the identity's
                difference rows, with the tool's header counts); the keys and bytes lines; runs 1/2/3 determinism at
                the after commit (the tool's B1/B3 header counts, and, for part C's window-2 population, the B4 rows
                after run 1 accepted and how many of them do not give one (outcome, sha256, length, binding-table note)
                in all four compilations of runs 1, 2 and 3); the census line differences (lines only in base or only
                in after, per census); the --checks rows by verdict at both commits and the rows whose text differs;
                D's summary; F's last lines; I's per-root result and the I7 union line; the twin hashes against the
                base's (count equal); every failures.txt line.
  base-bytes:   bytes.txt, keys.txt and the arm B check.
  measurement:  the collector's summary lines that start '#' (the condition lines, children, configuration) and the
                per-arm binaries hashes named in manifest.txt."""
import collections, difflib, gzip, os, sys

ev = sys.argv[1]
sides = sys.argv[2:] or ["after"]


def text(path):
    data = open(path, "rb").read()
    if data[:2] == b"\x1f\x8b":
        data = gzip.decompress(data)
    return data.decode("utf-8", "replace")


def report(path, only="B4"):
    """Only the rows of sub-population `only` are kept (part C's window-2 population is B4's)."""
    rows, second, header = {}, {}, {}
    cols = None
    for line in text(path).split("\n"):
        if not line:
            continue
        if line.startswith("#"):
            if line.startswith("#% "):
                k, _, v = line[3:].partition("\t")
                header[k] = v
            continue
        cells = line.split("\t")
        if cols is None:
            cols = cells
            continue
        key = tuple(cells[:4])
        if key[1] != only:
            continue
        rows[key] = tuple(cells[4:9])
        if len(cells) > 9:
            second[key] = tuple(cells[9:14])
    return header, rows, second


def lines_of(path):
    return text(path).split("\n") if os.path.exists(path) else None


def show(label, value):
    print("%s: %s" % (label, value))


def p(*parts):
    return os.path.join(ev, *parts)


for side in sides:
    print("## %s" % side)
    if side == "after":
        A = p("after"); X = p("after", "compare"); Bs = p("base")
        idt = lines_of(os.path.join(X, "identity-base-after.txt"))
        if idt is None:
            show("identity output", "MISSING")
        else:
            for l in idt:
                if l.startswith("# ") and not l.startswith("# base ") and not l.startswith("# after ") or l.startswith("# after outcomes") or l.startswith("# base outcomes"):
                    print("identity header " + l)
            data = [l for l in idt if l and not l.startswith("#")][1:]
            show("identity data rows (differences and incomplete rows)", len(data))
            byp = collections.Counter(l.split("\t")[1] for l in data)
            byw = collections.Counter(l.split("\t")[4] for l in data)
            show("identity rows by sub-population", dict(sorted(byp.items())))
            show("identity rows by what", dict(sorted(byw.items())))
        kp = os.path.join(X, "keys-base-after.tsv")
        show("differing keys lines", sum(1 for _ in open(kp)) if os.path.exists(kp) else "MISSING")
        for l in lines_of(os.path.join(X, "bytes.txt")) or ["bytes.txt MISSING"]:
            if l: print("after bytes.txt: " + l)
        det = lines_of(os.path.join(X, "determinism-runs-1-2-3.tsv"))
        if det is None:
            show("determinism output", "MISSING")
        else:
            for l in det:
                if l.startswith("# compilations") or l.startswith("# B1 and B3") or l.startswith("# run "):
                    print("determinism header " + l)
            show("determinism data rows", max(0, len([l for l in det if l and not l.startswith("#")]) - 1))
        try:
            h1, r1, _ = report(os.path.join(A, "parse-corpus-run1.tsv.gz"))
            h2, r2, _ = report(os.path.join(A, "parse-corpus-run2.tsv.gz"))
            h3, r3, s3 = report(os.path.join(A, "parse-corpus-run3.tsv.gz"))
            pop = [k for k in r1 if k[1] == "B4" and r1[k][0] == "accepted"]
            bad = 0
            for k in pop:
                four = [r1[k], r2.get(k), r3.get(k), s3.get(k)]
                vals = set(None if v is None else (v[0], v[2], v[3], v[4]) for v in four)
                if len(vals) != 1 or any(v is None or v[0] != "accepted" for v in four):
                    bad += 1
            show("part C window 2: B4 rows after run 1 accepted", len(pop))
            show("part C window 2: of them, not one (outcome, sha256, length, binding-table note) in all four compilations", bad)
            show("run headers workers/twice", "run1 %s/%s run2 %s/%s run3 %s/%s" % (h1.get("workers"), h1.get("twice-concurrent"), h2.get("workers"), h2.get("twice-concurrent"), h3.get("workers"), h3.get("twice-concurrent")))
        except (OSError, EOFError) as e:
            show("part C B4 counts", "MISSING " + str(e))
        for c in ("census-inputs.txt", "census-test.txt"):
            a, b = lines_of(os.path.join(Bs, c)), lines_of(os.path.join(A, c))
            if a is None or b is None:
                show("census " + c, "MISSING"); continue
            d = [l for l in difflib.ndiff(a, b) if l[:2] in ("- ", "+ ")]
            show("census %s: lines only in base / only in after" % c, "%d / %d (base %d lines, after %d lines)" % (sum(1 for l in d if l[0] == "-"), sum(1 for l in d if l[0] == "+"), len(a), len(b)))
        for side2, path in (("base", os.path.join(Bs, "checks.txt")), ("after", os.path.join(A, "checks.txt"))):
            ls = lines_of(path)
            if ls is None:
                show("checks " + side2, "MISSING"); continue
            rows = [l for l in ls if l and not l.lstrip().startswith("elapsed") and not l.startswith("broiler-js-slice-compiler:")]
            show("checks %s rows by first word" % side2, dict(sorted(collections.Counter(l.split()[0] for l in rows if l.split()).items())))
            print("checks %s summary: %s" % (side2, " | ".join(l for l in ls if l.startswith("broiler-js-slice-compiler:"))))
        cb = [l for l in (lines_of(os.path.join(Bs, "checks.txt")) or []) if l and not l.lstrip().startswith("elapsed")]
        ca = [l for l in (lines_of(os.path.join(A, "checks.txt")) or []) if l and not l.lstrip().startswith("elapsed")]
        d = [l for l in difflib.ndiff(cb, ca) if l[:2] in ("- ", "+ ")]
        show("checks row lines (elapsed lines left out) only in base / only in after", "%d / %d" % (sum(1 for l in d if l[0] == "-"), sum(1 for l in d if l[0] == "+")))
        for l in lines_of(os.path.join(A, "rules", "test-summary.txt")) or ["test-summary MISSING"]:
            if l: print("D test-summary: " + l.strip())
        ft = lines_of(os.path.join(A, "rules", "failed-tests.txt"))
        show("D failed-tests lines", "MISSING" if ft is None else len([l for l in ft if l]))
        for f in ("fuzz-wide.log", "fuzz-slice-1.log", "fuzz-slice-2.log", "fuzz-slice-3.log", "fuzz-slice-4.log"):
            ls = lines_of(os.path.join(A, "fuzz", f))
            print("F %s last line: %s" % (f, "MISSING" if ls is None else [l for l in ls if l][-1]))
        for root in ("executiononly", "slicecompiler", "conformance", "cli", "polyglotcli"):
            e = lines_of(os.path.join(A, "logs", "publication-%s.exit.txt" % root))
            o = lines_of(os.path.join(A, "logs", "publication-%s.out.txt" % root)) or []
            print("I %s: rc %s; %s" % (root, "MISSING" if e is None else e[0], " | ".join(l for l in o if "every mode published and run" in l)))
        for l in lines_of(os.path.join(A, "logs", "i7-union.out.txt")) or ["i7-union output MISSING"]:
            if l: print("I7 union: " + l.replace(ev, "EV"))
        tb, ta = lines_of(os.path.join(Bs, "twins", "twin-hashes.tsv")), lines_of(os.path.join(A, "twins", "twin-hashes.tsv"))
        if tb is None or ta is None:
            show("twins", "MISSING")
        else:
            mb = {tuple(l.split("\t")[:2]): l.split("\t")[4:6] for l in tb[1:] if l}
            ma = {tuple(l.split("\t")[:2]): l.split("\t")[4:6] for l in ta[1:] if l}
            show("twin condition lines base / after", "%d / %d" % (len(mb), len(ma)))
            show("twins whose (sha256, length) equals the base's", sum(1 for k in ma if mb.get(k) == ma[k]))
        for d2 in ("base", "after"):
            fl = lines_of(os.path.join(p(d2), "failures.txt"))
            show("%s failures.txt lines" % d2, 0 if fl is None else len([l for l in fl if l]))
    elif side == "base-bytes":
        D = p("base-bytes")
        for f in ("keys.txt", "armB-check.txt", "bytes.txt", "failures.txt"):
            for l in lines_of(os.path.join(D, f)) or ["(none)"]:
                if l: print("base-bytes %s: %s" % (f, l.replace(ev, "EV")))
    elif side == "measurement":
        D = p("measurement")
        for f in ("measurement/summary.txt",):
            for l in lines_of(os.path.join(D, f)) or ["MISSING"]:
                if l.startswith("#") or l == "MISSING": print("J summary: " + l)
        for l in lines_of(os.path.join(D, "measurement", "manifest.txt")) or ["manifest MISSING"]:
            if l: print("J manifest: " + l.replace(ev, "EV"))
        for f in ("measurement/binaries-b.sha256", "measurement/binaries-a.sha256"):
            fp = os.path.join(D, f)
            if os.path.exists(fp):
                import hashlib
                print("J %s: sha256 of the list %s, %d lines" % (f, hashlib.sha256(open(fp, "rb").read()).hexdigest(), len([l for l in text(fp).split("\n") if l])))
        fl = lines_of(os.path.join(D, "failures.txt"))
        show("J failures.txt lines", 0 if fl is None else len([l for l in fl if l]))
