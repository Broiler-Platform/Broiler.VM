#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
#
# Bundle sjl-11-001, part A: the re-run the revision of 2026-12-24b asks for unicode-braced.js.
#
#   parta_load.py <command-line root's dll or executable> <extracted test262> <out dir> --form bytecode|native
#
# Each variant is one process of the command-line root over test262's harness files and the test, under ten
# times part A's fuel and wall clock, as class C2's re-run has them, with the nested-load-bytes allowance raised, for
# which the conformance root has no option. It keeps each process's streams and prints the `load` lines parta_table.py's --reruns reads.

import argparse
import os
import pathlib
import shutil
import subprocess

FILE = "test/staging/sm/RegExp/unicode-braced.js"
HARNESS = ("assert.js", "sta.js", "compareArray.js")
FUEL, WALL_MS, BYTES = 1_000_000_000, 50_000, 2_000_000_000


def main():
    parser = argparse.ArgumentParser()
    for name in ("binary", "suite", "out"):
        parser.add_argument(name)
    parser.add_argument("--form", choices=("bytecode", "native"), required=True)
    options = parser.parse_args()
    out = pathlib.Path(options.out)
    out.mkdir(parents=True, exist_ok=True)
    # The root runs its files in ordinal order by path, so the harness is named to come first.
    names = []
    for at, source in enumerate([f"harness/{name}" for name in HARNESS] + [FILE]):
        names.append(f"{at}-{pathlib.PurePosixPath(source).name}")
        shutil.copyfile(pathlib.Path(options.suite) / source, out / names[-1])
    binary = str(pathlib.Path(options.binary).resolve())
    host = ["dotnet", binary] if binary.endswith(".dll") else [binary]
    host += ["--fuel", str(FUEL), "--wall", str(WALL_MS)]
    host += ["--nested-load-bytes", str(BYTES)]
    if options.form == "native":
        host += ["--native", "x86-64-win64" if os.name == "nt" else "x86-64-sysv"]
    failed = False
    for variant in ("sloppy", "strict"):
        done = subprocess.run(host + (["--strict"] if variant == "strict" else []) + names, cwd=out, capture_output=True, check=False)
        stem = out / f"{options.form}.{variant}"
        stem.with_name(stem.name + ".out").write_bytes(done.stdout)
        stem.with_name(stem.name + ".err").write_bytes(done.stderr)
        stem.with_name(stem.name + ".exit").write_text(f"{done.returncode}\n", encoding="utf-8")
        passed = done.returncode == 0 and not done.stderr
        failed |= not passed
        line = " ".join(done.stderr.decode("utf-8", "replace").split()).replace("|", "/")
        verdict = "Passed" if passed else "Failed"
        print(f"load\tafter\tresult|{FILE}|{variant}|{verdict}|||exit {done.returncode}||{line}")
    return 1 if failed else 0


if __name__ == "__main__":
    raise SystemExit(main())
