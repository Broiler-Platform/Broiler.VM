#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
#
# Bundle sjl-11-001: the local runs of parts B, C and D at one commit, one part after another.
#
#   local_runs.py base  <clean checkout, built in Release> <out dir>
#   local_runs.py after <clean checkout, built in Release> <out dir> --base <the base's out dir>
#
# Part B: the slice compiler's --parse-corpus over every sub-population, which its
# comparison asks for (the rule judges B1 and B3 alone), its report gzipped. Part C: each twin's smallest
# completing fuel in the bytecode form, bisected at the base, then the verdict at that figure and at one less in
# both forms. Part D: adversarial.py beside this file. It judges nothing.

import argparse
import datetime
import gzip
import hashlib
import os
import pathlib
import platform
import shutil
import subprocess
import sys

HERE = pathlib.Path(__file__).resolve().parent
INPUTS = HERE.parent / "inputs" / "adversarial"
ROOT = "Broiler.VM.Composition.JavaScript."
ARCHIVE = "src/tests/conformance/pins/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e.tar.gz"
MANIFEST = "src/tests/corpus/parse-1/corpus.manifest"
WALL = ["--wall", "600000"]
FORMS = {"bytecode": [], "native": ["--native", "x86-64-win64" if os.name == "nt" else "x86-64-sysv"]}


def squeeze(path):
    """Replaces a file with its gzipped form, whose bytes depend on the content alone."""
    with open(path, "rb") as source, open(str(path) + ".gz", "wb") as raw:
        with gzip.GzipFile("", "wb", mtime=0, fileobj=raw) as target:
            shutil.copyfileobj(source, target)
    path.unlink()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("side", choices=("base", "after"))
    parser.add_argument("checkout")
    parser.add_argument("out")
    parser.add_argument("--base")
    options = parser.parse_args()
    tree, out = pathlib.Path(options.checkout).resolve(), pathlib.Path(options.out).resolve()
    if (options.side == "after") != bool(options.base):
        parser.error("--base goes with after, and only with it")
    if out.exists() and any(out.iterdir()):
        parser.error(f"{out} is not empty")

    def text(*command):
        return subprocess.run(command, cwd=tree, capture_output=True, text=True, check=True).stdout.strip()

    if text("git", "status", "--porcelain"):
        parser.error("the checkout is not clean")
    out.mkdir(parents=True, exist_ok=True)

    def dll(name):
        return str(tree / "src/compositions" / (ROOT + name) / "bin/Release/net10.0" / (ROOT + name + ".dll"))

    log = open(out / "commands.log", "w", encoding="utf-8", newline="")

    def run(name, command, **more):
        started = datetime.datetime.now(datetime.timezone.utc)
        done = subprocess.run(command, capture_output=True, check=False, **more)
        took = (datetime.datetime.now(datetime.timezone.utc) - started).total_seconds()
        shown = " ".join(command).replace(str(tree), "<checkout>").replace(str(out), "<out>").replace(str(HERE), "<scripts>")
        log.write(f"{started:%Y-%m-%dT%H:%M:%SZ} {name} exit {done.returncode} {took:.1f} s: {shown}\n")
        log.flush()
        return done

    release = pathlib.Path("/etc/os-release")
    system = next((line.split("=", 1)[1].strip('"') for line in release.read_text().splitlines()
                   if line.startswith("PRETTY_NAME")), "") if release.exists() else platform.platform()
    (out / "machine.txt").write_text(
        f"commit {text('git', 'rev-parse', 'HEAD')}\nprocessors {os.cpu_count()}\nsdk {text('dotnet', '--version')}\n"
        f"system {system}\nrid {platform.system().lower()}-{platform.machine()}\nload before {os.getloadavg()}\n", encoding="utf-8")
    with open(out / "binaries.sha256", "w", encoding="utf-8", newline="") as handle:
        for name in ("SliceCompiler", "Cli", "Conformance"):
            for file in sorted(pathlib.Path(dll(name)).parent.glob("Broiler*.dll")):
                handle.write(f"{hashlib.sha256(file.read_bytes()).hexdigest()}  {name}/{file.name}\n")

    # Part B.
    report = out / "partb" / "parse-corpus.report"
    report.parent.mkdir()
    done = run("part-b", ["dotnet", dll("SliceCompiler"), "--parse-corpus", str(tree / MANIFEST), str(report), "--workers",
                          str(os.cpu_count()), "--archive", str(tree / ARCHIVE)], cwd=tree)
    (out / "partb" / "run.txt").write_bytes(done.stdout + done.stderr + f"exit {done.returncode}\n".encode())
    if report.exists():
        squeeze(report)

    # Part C.
    def twin(path, form, fuel):
        done = subprocess.run(["dotnet", dll("Cli"), "--fuel", str(fuel), *WALL, *FORMS[form], path.name], cwd=path.parent,
                              capture_output=True, text=True, check=False)
        if done.returncode == 0 and not done.stderr:
            return "completes", done.stdout.strip()
        return done.stderr.strip().split(": ", 2)[-1], ""

    figures = {}
    if options.base:
        for line in (pathlib.Path(options.base) / "fuel-parity.log").read_text(encoding="utf-8").splitlines():
            if not line.startswith("#"):
                cells = line.split(" | ")
                figures[cells[0]] = int(cells[2])
    rows = ["# twin | form | base figure | at that figure | at one less | answer"]
    for path in sorted((tree / "src/tests/forms/wide").glob("*.small.js")):
        if options.base:
            figure = figures[path.name]
        else:
            low, high = 0, 1 << 20
            while twin(path, "bytecode", high)[0] != "completes":
                low, high = high, high * 2
            while high - low > 1:
                middle = (low + high) // 2
                low, high = (low, middle) if twin(path, "bytecode", middle)[0] == "completes" else (middle, high)
            figure = high
        for form in FORMS:
            at, answer = twin(path, form, figure)
            rows.append(" | ".join((path.name, form, str(figure), at, twin(path, form, figure - 1)[0], answer)))
    (out / "fuel-parity.log").write_text("\n".join(rows) + "\n", encoding="utf-8", newline="")
    log.write(f"part-c: {len(rows) - 1} rows\n")

    # Part D.
    done = run("part-d", [sys.executable, str(HERE / "adversarial.py"), "run", dll("Cli"), str(INPUTS), str(out / "partd"), "--jobs", "1"])
    for file in sorted((out / "partd").iterdir()):
        if file.stat().st_size > 65536:
            squeeze(file)
    log.write((done.stdout + done.stderr).decode("utf-8", "replace").replace(str(out), "<out>"))
    with open(out / "machine.txt", "a", encoding="utf-8") as handle:
        handle.write(f"load after {os.getloadavg()}\n")
    log.close()
    print((out / "commands.log").read_text(encoding="utf-8"))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
