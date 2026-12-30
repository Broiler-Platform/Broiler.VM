#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
"""
Publishes the six composition roots the universal bytecode's x86-64 emitter and JavaScript family gave
edges to, and the two others whose catalog table names the universal bytecode's contract version, in three
modes; records what each image holds and prints; and runs each.

    python3 docs/evidence/ubc-x86-001/collect.py <out> [--only <slug>]

A run's exit code is recorded and a failing one fails the collection: a closure read off an image that
does not work is evidence of nothing. `NuGetAudit=false` is set for the publishes, as the package
bundles' collections set it: a machine's cached Native AOT compiler package may carry an advisory, and
what is packed or shipped does not contain it. identity.txt says so.
"""

import argparse
import datetime
import os
import pathlib
import platform
import shutil
import subprocess
import sys

ROOT = pathlib.Path(__file__).resolve().parents[3]
sys.path.insert(0, str(ROOT / "eng"))
RID = "linux-x64"
FORM = "x86-64-sysv"
PROGRAM = """function area(w, h) { var s = 0; for (let i = 0; i < h; i++) { s += w; } return s; }
async function later(x) { return await x; }
class P { #v = 3; get v() { return this.#v; } }
print(area(6, 7), area('2', 3), [...'ab'].map(c => c + new P().v).join(), eval('1n + 2n'));
later('done').then(print);
"""
WANTED = "42 0222 a3,b3 3\ndone\n"

# slug: (project suffix, [arguments of each run]); None stands for the CLI's program file.
ROOTS = {
    "executiononly": ("JavaScript.ExecutionOnly", [["--corpus", "src/tests/corpus/js-1"]]),
    "slicecompiler": ("JavaScript.SliceCompiler", [["--checks", "--pipeline-only"]]),
    "conformance": ("JavaScript.Conformance", []),
    "cli": ("JavaScript.Cli", [["--quiet", None], ["--quiet", None, "--ubc"], ["--quiet", None, "--ubc", "--native", FORM]]),
    "fixture": ("Ubc.Fixture", [[]]),
    "harness": ("WebAssembly.Harness", [[], ["--native"]]),
    "execution": ("WebAssembly.Execution", [[]]),
    "polyglotcli": ("PolyglotCli", [[None]]),
}
MODES = {
    "jit": ["--self-contained", "false", "-p:PublishTrimmed=false", "-p:PublishAot=false"],
    "trimmed": ["--self-contained", "true", "-p:PublishTrimmed=true", "-p:PublishAot=false"],
    "aot": ["-p:PublishAot=true"],
}


ENVIRONMENT = {**os.environ, "NuGetAudit": "false"}


def run(command, **more):
    done = subprocess.run(command, cwd=ROOT, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, env=ENVIRONMENT, **more)
    return done.returncode, done.stdout


def assemblies(directory):
    return sorted(
        path.stem for path in directory.glob("*.dll")
        if not path.name.startswith(("System.", "Microsoft."))
        and path.name not in ("netstandard.dll", "mscorlib.dll", "WindowsBase.dll"))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("out")
    parser.add_argument("--only", action="append", choices=sorted(ROOTS))
    arguments = parser.parse_args()
    out = pathlib.Path(arguments.out).resolve()
    out.mkdir(parents=True, exist_ok=True)
    program = out / "program.js"
    program.write_text(PROGRAM, encoding="utf-8", newline="\n")
    failed = 0
    carried = set()

    commit = run(["git", "rev-parse", "HEAD"])[1].strip()
    dirty = run(["git", "status", "--porcelain"])[1].strip()
    (out / "identity.txt").write_text("\n".join([
        "bundle ubc-x86-001",
        "collected " + datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
        "commit " + commit,
        "tree " + ("dirty" if dirty else "clean"),
        "sdk " + run(["dotnet", "--version"])[1].strip(),
        "environment NuGetAudit=false",
        "machine " + platform.platform() + " " + platform.machine(),
    ]) + "\n", encoding="utf-8", newline="\n")

    for slug in arguments.only or ROOTS:
        suffix, runs = ROOTS[slug]
        name = "Broiler.VM.Composition." + suffix
        report = [f"# closure {name} rid={RID}", ""]
        log = []
        catalogs = {}

        for mode, flags in MODES.items():
            target = out / "scratch" / f"{slug}-{mode}"
            code, text = run(["dotnet", "publish", f"src/compositions/{name}", "-c", "Release", "-r", RID, "-v", "q",
                              "-p:TreatWarningsAsErrors=true", *flags, "-o", str(target)])
            log += [f"--- {mode}: publish, exit {code}", *([text.strip()] if code else [])]

            if code:
                failed += 1
                continue

            held = assemblies(target)
            carried.update(held)
            report += [f"[{mode}] {len(held)} non-framework assemblies", *held, ""]
            binary = str(target / name)
            code, catalogs[mode] = run([binary, "--closure"])
            failed += code != 0

            for command in runs:
                shown = " ".join("program.js" if part is None else part for part in command)
                code, text = run([binary, *(str(program) if part is None else part for part in command)])
                right = code == 0 and (slug != "cli" or text == WANTED) and (slug != "polyglotcli" or WANTED.split("\n")[0] in text)
                failed += not right
                log += [f"--- {mode}: {name.split('.')[-1]} {shown}", text.strip(), f"exit {code}; {'as expected' if right else 'NOT AS EXPECTED'}"]

            shutil.rmtree(target)

        same = len(set(catalogs.values())) == 1 and len(catalogs) == len(MODES)
        failed += not same
        log.append(f"--- catalog table identical in {len(catalogs)} modes: {'yes' if same else 'NO'}")
        (out / f"closure-{slug}.txt").write_text("\n".join(report).strip() + "\n", encoding="utf-8", newline="\n")
        (out / f"catalog-{slug}.txt").write_text(catalogs.get("jit", ""), encoding="utf-8", newline="\n")
        (out / f"run-{slug}.log").write_text(
            "\n".join(log).replace(str(out), "<scratch>").replace(str(ROOT), "<checkout>") + "\n", encoding="utf-8", newline="\n")
        print(f"{slug}: {'ok' if not failed else f'{failed} failure(s) so far'}", flush=True)

    import admitted_packages
    admitted_packages.write_identities(str(out), sorted(carried))
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
