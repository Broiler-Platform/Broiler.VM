#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
#
# Bundle sjl-11-001, part A: takes the re-runs parta_table.py's table owes, one process at a time.
#
#   parta_reruns.py <table.tsv> --base <checkout> --after <checkout> --suite <test262> --out <dir>
#
# Each is one process of the commit's conformance root over the row's path, under the wide manifest and the
# table's form. Class C2: at the after commit, fuel and wall at ten times the part's. (c'): at both commits, at
# the part's. (e): at both commits, the wall alone at ten times. Each report is kept, gzipped, and
# <out>/reruns.tsv holds the lines --reruns reads. It judges nothing. The nested-load case is parta_load.py's.

import argparse
import gzip
import pathlib
import subprocess
import time

NAME = "Broiler.VM.Composition.JavaScript.Conformance"
KINDS = {"C2": ("c2", ("after",), 10, 10), "C4 (c')": ("c'", ("base", "after"), 1, 1), "C4 (e)": ("e", ("base", "after"), 1, 10)}
FUEL, WALL = 100_000_000, 5_000


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("table")
    for name in ("--base", "--after", "--suite", "--out"):
        parser.add_argument(name, required=True)
    options = parser.parse_args()
    out = pathlib.Path(options.out).resolve()
    out.mkdir(parents=True)
    owed = {}
    for line in pathlib.Path(options.table).read_text(encoding="utf-8").splitlines()[1:]:
        form, path, variant, group, state = line.split("\t")[:5]
        if state == "OWED" and group in KINDS:
            owed.setdefault((group, form, path), []).append(variant)
    lines, log = [], []
    for at, ((group, form, path), variants) in enumerate(sorted(owed.items())):
        kind, sides, fuel, wall = KINDS[group]
        for side in sides:
            tree = pathlib.Path(options.base if side == "base" else options.after).resolve()
            report = out / f"{at:02}-{kind.strip(chr(39))}-{side}.report"
            command = ["dotnet", str(tree / "src/compositions" / NAME / "bin/Release/net10.0" / (NAME + ".dll")),
                       "--test262", str(pathlib.Path(options.suite).resolve()), "--manifest", "broiler.javascript.wide", "--shard", "0/1",
                       "--expect", "src/tests/conformance/pins/test262.pin", "--report", str(report), "--fuel", str(FUEL * fuel),
                       "--wall", str(WALL * wall), "--form", form, "--test", path, "--digest-cache", str(out / "digest.cache")]
            started = time.time()
            done = subprocess.run(command, cwd=tree, capture_output=True, text=True, check=False)
            log.append(f"{report.name} {side} {form} {path} fuel {FUEL * fuel} wall {WALL * wall} exit {done.returncode} {time.time() - started:.1f} s")
            if not report.exists():
                raise SystemExit(f"{log[-1]}\n{done.stdout[-2000:]}{done.stderr[-2000:]}")
            text = report.read_text(encoding="utf-8")
            found = {row.split("|")[2]: row for row in text.splitlines() if row.startswith("result|" + path + "|")}
            lines += [f"{kind}\t{side}\t{found[variant]}" for variant in variants]
            with open(str(report) + ".gz", "wb") as raw, gzip.GzipFile("", "wb", mtime=0, fileobj=raw) as target:
                target.write(text.encode("utf-8"))
            report.unlink()
    (out / "digest.cache").unlink(missing_ok=True)
    (out / "reruns.tsv").write_text("\n".join(lines) + "\n", encoding="utf-8", newline="")
    (out / "commands.log").write_text("\n".join(log) + "\n", encoding="utf-8", newline="")
    print("\n".join(log))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
