#!/usr/bin/env python3
# selftest.py OUTDIR: exercises W2-8's drafted helpers (diagcode-w2.py, sctl.py, b4-join.py) with the bundle's tool
# eng/compare-parse-corpus.py (read from /home/user/vm-w2, blob 46ecf364) on SYNTHETIC reports only, never on a real
# base or after output, and checks that the tool prints exactly the header lines the predeclared shown checks expect.
# DRAFT of 2026-12-07. Light: a dozen rows; no build, no git.
import gzip
import hashlib
import pathlib
import subprocess
import sys

SOURCE_TOOL = pathlib.Path("/home/user/vm-w2/eng/compare-parse-corpus.py")
HERE = pathlib.Path(__file__).resolve().parent.parent / "scripts"
OUT = pathlib.Path(sys.argv[1])
OUT.mkdir(parents=True, exist_ok=True)
# The tool is copied into OUT and run from there, so nothing is ever written beside the worktree's copy.
TOOL = OUT / "compare-parse-corpus.py"
TOOL.write_bytes(SOURCE_TOOL.read_bytes())
sys.dont_write_bytecode = True
failures = []


def py(*args):
    run = subprocess.run([sys.executable, "-I", *map(str, args)], capture_output=True, text=True)
    return run.returncode, run.stdout, run.stderr


def expect(what, ok):
    print(("ok   " if ok else "FAIL ") + what)
    if not ok:
        failures.append(what)


def h(text):
    return hashlib.sha256(text.encode()).hexdigest()


manifest = "\n".join([
    "#% format\tbroiler-parse-corpus\t1",
    "id\torigin\tpath\tsha\tgoal\tvariants\tx\teval\ty",
    "X000001\tparse\ta.js\t-\tscript\tstrict,sloppy\t-\tno\t-",
    "X000002\tparse\tb.js\t-\tscript\tstrict\t-\tno\t-",
    "X000003\tparse\tc.mjs\t-\tmodule\tmodule\t-\tno\t-",
]) + "\n"
(OUT / "corpus.manifest").write_text(manifest)
digest = hashlib.sha256(manifest.encode()).hexdigest()

COLS = "id\tpopulation\tvariant\tform\toutcome\tdiagnostics\tsha256\tlength\tnote"
COLS2 = COLS + "\toutcome-2\tdiagnostics-2\tsha256-2\tlength-2\tnote-2"


def report(rows, workers="1", twice=False):
    head = ["#% format\tbroiler-vm-parse-corpus-report\t1", f"#% compilations\t{len(rows)}",
            f"#% manifest-sha256\t{digest}", "#% selection\tall", "#% populations\tB1,B2,B3,B4,B5",
            f"#% workers\t{workers}"] + (["#% twice-concurrent\tyes"] if twice else [])
    return "\n".join(head + [COLS2 if twice else COLS] + ["\t".join(r) for r in rows]) + "\n"


def acc(i, p, v, f, seed, note="-"):
    return [i, p, v, f, "accepted", "-", h(seed), "100", note]


def ref(i, p, v, f, diags, note="-"):
    return [i, p, v, f, "refused", diags, "-", "-", note]


B5NOTE = "[]"
base_rows = [
    acc("X000001", "B1", "strict", "bytecode", "1sb"), acc("X000001", "B1", "strict", "native", "1sn"),
    acc("X000001", "B1", "sloppy", "bytecode", "1lb"), acc("X000001", "B1", "sloppy", "native", "1ln"),
    ref("X000002", "B1", "strict", "bytecode", "2210:1:5"), ref("X000002", "B1", "strict", "native", "2210:1:5"),
    acc("X000003", "B1", "module", "bytecode", "3mb"), acc("X000003", "B1", "module", "native", "3mn"),
    acc("X000001", "B4", "script", "slice", "1s4", '[["a","var",0],["b","let",1]]'),
    ref("X000002", "B4", "script", "slice", "2104:1:1", '["the construct is outside the manifest"]'),
    acc("X000003", "B4", "module", "slice", "3m4", '[["c","const",0]]'),
    ["X000003", "B5", "module", "requests", "accepted", "-", h(B5NOTE), str(len(B5NOTE)), B5NOTE],
]
(OUT / "base.tsv.gz").write_bytes(gzip.compress(report(base_rows).encode(), mtime=0))
census = "# broiler.javascript.slice construct census over 3 files\n# 2 parsed, 1 did not, and 1 contain nothing outside the declared manifest\n# construct|files|occurrences\nVar|1|1\n"
(OUT / "census-inputs.txt").write_text(census)
(OUT / "census-test.txt").write_text(census)
admitted = "# synthetic admitted list\nb4\tX009999\tscript\tz.js\n"
(OUT / "admitted.tsv.gz").write_bytes(gzip.compress(admitted.encode(), mtime=0))
M = OUT / "corpus.manifest"

# ---- control B -------------------------------------------------------------------------------------------------
rc, so, se = py(TOOL, "control", OUT / "base.tsv.gz", OUT / "control-mode.tsv.gz")
expect(f"B: control mode exit 0 ({se.strip()})", rc == 0)
rc, so, se = py(HERE / "diagcode-w2.py", OUT / "control-mode.tsv.gz", OUT / "part-b-control.tsv.gz")
expect(f"B: diagcode-w2 exit 0 ({se.strip()})", rc == 0)
rc, so, se = py(TOOL, "identity", OUT / "base.tsv.gz", OUT / "part-b-control.tsv.gz", "--manifest", M, "--no-census",
                "--out", OUT / "b-identity.tsv")
text = (OUT / "b-identity.tsv").read_text() if (OUT / "b-identity.tsv").exists() else ""
lines = text.split("\n")
expect(f"B-1 identity exit 1 (got {rc}; {se.strip()})", rc == 1)
for line in ["# incomplete 0 (crashed, or not compiled outside reading 2, on either side)",
             "# differences 3, every one unclassified until the bundle lists it with a class",
             "# by sub-population B1 3, B2 0, B3 0, B4 0, B5 0",
             "# by what differs outcome 1, artifact 1, diagnostics 1, note 0, bindings 0, messages 0, specifiers 0"]:
    expect("B: " + line, line in lines)
rows = [l for l in lines[1:] if l and not l.startswith("#")][1:]
expect(f"B-6 three unclassified rows (got {len(rows)})", len(rows) == 3 and all(r.split("\t")[7] == "unclassified" for r in rows))

# ---- control S -------------------------------------------------------------------------------------------------
rc, so, se = py(HERE / "sctl.py", OUT / "base.tsv.gz", OUT / "census-inputs.txt", OUT / "admitted.tsv.gz",
                OUT / "part-s-control.tsv.gz", OUT / "census-inputs-control.txt")
expect(f"S: sctl exit 0 ({se.strip()}) {so.strip()}", rc == 0)
rc, so, se = py(TOOL, "identity", OUT / "base.tsv.gz", OUT / "part-s-control.tsv.gz", "--manifest", M,
                "--census", OUT / "census-inputs.txt", OUT / "census-inputs-control.txt",
                "--census", OUT / "census-test.txt", OUT / "census-test.txt", "--out", OUT / "s-identity.tsv")
lines = (OUT / "s-identity.tsv").read_text().split("\n") if (OUT / "s-identity.tsv").exists() else []
expect(f"S-1 identity exit 1 (got {rc}; {se.strip()})", rc == 1)
for line in ["# incomplete 0 (crashed, or not compiled outside reading 2, on either side)",
             "# differences 2, every one unclassified until the bundle lists it with a class",
             "# by sub-population B1 0, B2 0, B3 0, B4 2, B5 0",
             "# by what differs outcome 0, artifact 0, diagnostics 0, note 0, bindings 1, messages 1, specifiers 0",
             "# B4 differences 2 (no class admits one)"]:
    expect("S: " + line, line in lines)
expect("S: census 1 DIFFERS from line 1", any(l.startswith("# census 1 DIFFERS from line 1 (") for l in lines))
expect("S: census 2 identical", any(l.startswith("# census 2 identical, byte for byte (") for l in lines))
rows = [l.split("\t") for l in lines if l and not l.startswith("#")][1:]
expect("S: rows are one bindings and one messages, B4, unclassified",
       sorted(r[4] for r in rows) == ["bindings", "messages"] and all(r[7] == "unclassified" and r[8] == "B4" for r in rows))

# ---- K2's joins ----------------------------------------------------------------------------------------------
def k2_rows(salt):
    out = []
    for r in base_rows:
        r = list(r)
        if r[0] == "X000001" and r[1] == "B4":
            r[6] = h("k2" + salt)
            r[8] = '[["b","let",0],["a","var",1]]' if salt else r[8]
        out.append(r)
    return out


(OUT / "k2-run1.tsv.gz").write_bytes(gzip.compress(report(k2_rows("x")).encode(), mtime=0))
(OUT / "k2-run2.tsv.gz").write_bytes(gzip.compress(report(k2_rows("")).encode(), mtime=0))
twice = [r + r[4:] for r in k2_rows("x")]
(OUT / "k2-run3.tsv.gz").write_bytes(gzip.compress(report(twice, workers="2", twice=True).encode(), mtime=0))
rc, so, se = py(HERE / "b4-join.py", "--tool", TOOL, "tables", OUT / "base.tsv.gz", OUT / "k2-run1.tsv.gz",
                "--manifest", M, "--out", OUT / "k2-tables.tsv")
lines = (OUT / "k2-tables.tsv").read_text().split("\n") if (OUT / "k2-tables.tsv").exists() else []
expect(f"K2 tables exit 1 (got {rc}; {se.strip()})", rc == 1)
expect("K2 tables: one table differs", "# B4 compilations accepted on both sides whose binding table differs 1" in lines)
rc, so, se = py(TOOL, "identity", OUT / "base.tsv.gz", OUT / "k2-run1.tsv.gz", "--manifest", M, "--no-census",
                "--out", OUT / "k2-identity.tsv")
lines = (OUT / "k2-identity.tsv").read_text().split("\n")
expect("K2 identity reports the shuffled input as artifact, not bindings (why b4-join tables exists)",
       "# by what differs outcome 0, artifact 1, diagnostics 0, note 0, bindings 0, messages 0, specifiers 0" in lines)
rc, so, se = py(HERE / "b4-join.py", "--tool", TOOL, "determinism", OUT / "k2-run1.tsv.gz", OUT / "k2-run2.tsv.gz",
                OUT / "k2-run3.tsv.gz", "--population", OUT / "base.tsv.gz", "--manifest", M, "--out", OUT / "k2-det.tsv")
lines = (OUT / "k2-det.tsv").read_text().split("\n") if (OUT / "k2-det.tsv").exists() else []
expect(f"K2 determinism exit 1 (got {rc}; {se.strip()})", rc == 1)
expect("K2 determinism: one compilation differs, run 1 against run 2",
       "# B4 compilations whose four results are not one accepted hash and one binding table 1" in lines
       and "#   of which run 1 and run 2 differ 1" in lines)
rc, so, se = py(TOOL, "determinism", OUT / "k2-run1.tsv.gz", OUT / "k2-run2.tsv.gz", OUT / "k2-run3.tsv.gz",
                "--population", OUT / "base.tsv.gz", "--manifest", M)
expect("the tool's own determinism reads no B4 (exit 0 here, why b4-join determinism exists)", rc == 0)
print(f"{len(failures)} failure(s)")
sys.exit(1 if failures else 0)
