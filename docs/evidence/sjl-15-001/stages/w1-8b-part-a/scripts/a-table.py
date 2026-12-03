"""a-table.py: W1-8b's tables, read from the retained outputs only (outside any lock). It reads and writes tables; it
decides no class and says nothing is admitted (predeclared.md, items 3 to 5).

  a-table.py cprime    -> part-a-local/cprime-reruns.tsv and part-a-local/e-owed.tsv (the (c') rows whose base and
                          after re-runs differ in verdict or exhausted dimension, or lack a row: predeclared item 3)
  a-table.py race      -> part-a-local/race.tsv (each owed row's (e) runs at both commits: same verdict?, either on the
                          wall clock?, each run's kind and detail; whether any is an internal defect is not read here)
  a-table.py unclassified -> part-a-local/unclassified.tsv (each unclassified row, each form, each commit: verdict, kind
                          and detail, the first diagnostic as the report gives it)

A row's result at a commit is the `result|` row of its own variant in the report of its process; where answer 35c's
rerun exists (label -rerun), both are listed, the first first."""
import gzip, pathlib, sys

EV = pathlib.Path("/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev")
OUT = EV / "part-a-local"
ROWS = EV / "notes-a" / "scripts" / "rows.tsv"


def rows():
    for line in ROWS.read_text(encoding="utf-8").splitlines():
        if line and not line.startswith("#"):
            rid, cls, forms, path, variant, hosted = line.split("\t")
            yield rid, cls, forms.split(","), path, variant, hosted


def result(run, label, path, variant):
    """The fields of the row's `result|` line in <run>/reports/<label>.report.gz, or None."""
    report = OUT / run / "reports" / (label + ".report.gz")
    if not report.is_file():
        return None
    with gzip.open(report, "rt", encoding="utf-8") as handle:
        for line in handle:
            if line.startswith("result|" + path + "|" + variant + "|"):
                return line.rstrip("\n").split("|")
    return None


def short(parts):
    if parts is None:
        return "(absent)"
    return parts[3] + ("/" + parts[5] if parts[3] == "Exhausted" else "")


def takes(run, label, path, variant):
    """[(label, parts)] for the first process and, if it exists, its answer-35c rerun."""
    got = [(label, result(run, label, path, variant))]
    if (OUT / run / "reports" / (label + "-rerun.report.gz")).is_file():
        got.append((label + "-rerun", result(run, label + "-rerun", path, variant)))
    return got


mode = sys.argv[1]
if mode == "cprime":
    lines = ["# (c') rows: each row's re-run at the base and at the after commit, its own variant's verdict and exhausted"
             " dimension; 'same' compares the two re-runs only (predeclared item 3); data, no class",
             "id\tform\tpath\tvariant\thosted base -> after\tbase re-run\tafter re-run\tsame verdict and dimension\tlabels"]
    owed = ["# (c') rows whose base and after re-runs differ (or lack a row), so (e) is run (predeclared item 4)"]
    for rid, cls, forms, path, variant, hosted in rows():
        if cls != "cprime":
            continue
        form = forms[0]
        b = takes("base", f"{rid}-{form}", path, variant)
        a = takes("after", f"{rid}-{form}", path, variant)
        bs = [short(p) for _, p in b]
        as_ = [short(p) for _, p in a]
        every = bs + as_
        same = "(absent)" not in every and len(set(every)) == 1
        lines.append("\t".join((rid, form, path, variant, hosted, " ; ".join(bs), " ; ".join(as_),
                                "yes" if same else "NO", " ".join(l for l, _ in b + a))))
        if not same:
            owed.append("\t".join((rid, form, path, variant)))
    (OUT / "cprime-reruns.tsv").write_text("\n".join(lines) + "\n", encoding="utf-8")
    (OUT / "e-owed.tsv").write_text("\n".join(owed) + "\n", encoding="utf-8")
    print("\n".join(lines)); print("\n".join(owed))
elif mode == "race":
    owed = [l.split("\t")[0] for l in (OUT / "e-owed.tsv").read_text(encoding="utf-8").splitlines() if l and not l.startswith("#")]
    lines = ["# (e) runs: each owed row alone once more at each commit, wall clock 50000 ms, fuel unchanged; data, no class",
             "id\tform\tpath\tvariant\tbase (e)\tafter (e)\tsame verdict and dimension\teither on the wall clock\tkind and detail (base ; after)\tlabels"]
    for rid, cls, forms, path, variant, hosted in rows():
        if rid not in owed:
            continue
        form = forms[0]
        b = takes("base-e", f"{rid}-{form}", path, variant)
        a = takes("after-e", f"{rid}-{form}", path, variant)
        bs = [short(p) for _, p in b]; as_ = [short(p) for _, p in a]
        every = bs + as_
        same = "(absent)" not in every and len(set(every)) == 1
        wall = any("WallClock" in x for x in every)
        kd = " ; ".join("(absent)" if p is None else ((p[6] or "-") + " | " + (p[8] or "-")) for _, p in b + a)
        lines.append("\t".join((rid, form, path, variant, " ; ".join(bs), " ; ".join(as_), "yes" if same else "NO",
                                "YES" if wall else "no", kd, " ".join(l for l, _ in b + a))))
    (OUT / "race.tsv").write_text("\n".join(lines) + "\n", encoding="utf-8")
    print("\n".join(lines))
elif mode == "unclassified":
    lines = ["# unclassified rows: verdict, kind and detail (the first diagnostic or the uncaught error's message as the"
             " report's result row gives it) per form at each commit; data for W1-9's C1 listing, no verdict",
             "id\tpath\tvariant\tform\thosted base -> after\tbase verdict\tbase kind\tbase detail\tafter verdict\tafter kind\tafter detail\tlabels"]
    for rid, cls, forms, path, variant, hosted in rows():
        if cls != "unclassified":
            continue
        for form in forms:
            b = takes("base", f"{rid}-{form}", path, variant)
            a = takes("after", f"{rid}-{form}", path, variant)
            for i in range(max(len(b), len(a))):
                bp = b[min(i, len(b) - 1)][1]; ap = a[min(i, len(a) - 1)][1]
                f = lambda p, k: "(absent)" if p is None else (p[k] or "-")
                lines.append("\t".join((rid, path, variant, form, hosted, f(bp, 3), f(bp, 6), f(bp, 8),
                                        f(ap, 3), f(ap, 6), f(ap, 8), " ".join(l for l, _ in b + a))))
    (OUT / "unclassified.tsv").write_text("\n".join(lines) + "\n", encoding="utf-8")
    print("\n".join(lines))
else:
    sys.exit("mode?")
