#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
"""What executes the instructions of a set of programs in the native form: emitted code, a routine, or a dispatcher.

IT COUNTS AND IT DOES NOT TIME. The counts come from the host's own `--count`, whose bookkeeping would spoil any
timing taken beside it, and nothing here reads a clock.

THE COUNT IS HELD TO THE BYTECODE FORM'S. For a program that does the same work in both forms - every one here but
Octane's, which repeat until a second has passed - the three counts of the native run have to add up to the
instructions the bytecode run dispatches. A program for which they do not is an error of the counter, and fails the run.

AND TO THE OTHER INTERPRETER'S. Both forms count in one loop, so an instruction that loop forgot would be missing from
both sides of the first comparison. The profile's own container runs the same JavaScript instructions through an
interpreter of its own, which counts for itself. Its count is the same for a program the universal container adds
nothing to; where it is not, the program has a typed body or a landing pad, whose instructions are the container's own.
A difference is therefore printed and not failed, and a program that has neither has to have none.

  kernels   src/tests/forms/*.js, the numeric kernels
  shapes    src/tests/forms/wide/*.js, one shape of ordinary JavaScript each
  cli       src/tests/cli/runs/*.js, small programs of every part of the language
  test262   a slice of the pinned suite's files that need no more harness than its two preludes
  octane    the pinned benchmarks, by the names given to --octane

  python3 eng/census-instructions.py --binary-directory <published host> --out <directory>
                                     [--test262 <checkout>] [--octane richards,deltablue,...] [--jobs <n>]

It writes `census.txt`, one row a program, and `kinds.txt`, the kinds of what was not emitted, over each group.
"""

import argparse
import collections
import concurrent.futures
import importlib.util
import os
import pathlib
import re
import subprocess
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
TOTALS = re.compile(r"^broiler-js: instructions emitted=(\d+) routine=(\d+) dispatched=(\d+)", re.MULTILINE)
KIND = re.compile(r"^broiler-js:   (dispatched|routine) (\S+) (\d+)$", re.MULTILINE)
SLICE = (
    "language/statements/for", "language/statements/for-of", "language/statements/try", "language/statements/class/subclass",
    "language/statements/generators", "language/expressions/call", "language/expressions/object",
    "language/expressions/template-literal", "built-ins/Array/prototype/map", "built-ins/Map", "built-ins/String/prototype/replace",
)


def count(binary, files, options, timeout):
    """One run: its three counts, its kinds and how it ended."""
    try:
        done = subprocess.run(
            [str(binary), "--quiet", "--count", "--fuel", "1000000000000", "--wall", "3600000", "--live-bytes", "1000000000",
             "--max-depth", "512", *options, *map(str, files)],
            cwd=ROOT, capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=timeout)
    except subprocess.TimeoutExpired:
        return None

    totals = TOTALS.search(done.stderr)

    if totals is None:
        return None

    kinds = collections.Counter()

    for how, name, times in KIND.findall(done.stderr):
        kinds[f"{how} {name}"] += int(times)

    return tuple(int(number) for number in totals.groups()), kinds, done.returncode


def is_added(kind):
    """Whether an instruction is one only the universal container has: a typed body's."""
    name = kind.split(" ")[1]
    return name.startswith(("js.number.", "js.truth.", "js.parameter", "js.outer.", "js.binding.")) or name in ("localget", "localset")


def slice_of(suite):
    """The slice's files: scripts whose front matter asks for nothing this host is not given."""
    harness = [suite / "harness" / "assert.js", suite / "harness" / "sta.js"]
    chosen = []

    for tree in SLICE:
        for path in sorted((suite / "test" / tree).rglob("*.js")):
            text = path.read_text(encoding="utf-8")
            matter = text[text.find("/*---"):text.find("---*/")]

            if not re.search(r"^(includes|negative|flags):", matter, re.MULTILINE) and "$262" not in text and "_FIXTURE" not in path.name:
                chosen.append((path.relative_to(suite / "test").as_posix(), harness + [path]))

    return chosen


def octane():
    """run-octane.py as a module: it knows which files a benchmark is."""
    spec = importlib.util.spec_from_file_location("octane", ROOT / "eng" / "run-octane.py")
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--binary-directory", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--test262", default=None, help="an unpacked checkout of the pinned suite")
    parser.add_argument("--octane", default="", help="benchmarks, by name and comma")
    parser.add_argument("--octane-checkout", default=None, help="an unpacked checkout of the pinned benchmarks")
    parser.add_argument("--groups", default="kernels,shapes,cli,test262,octane", help="which of the groups above to run")
    parser.add_argument("--jobs", type=int, default=max(1, (os.cpu_count() or 2) - 1))
    parser.add_argument("--timeout", type=int, default=3600, help="seconds one program may take; one that takes longer is reported and left out")
    arguments = parser.parse_args()
    binary = pathlib.Path(arguments.binary_directory).resolve() / "Broiler.VM.Composition.JavaScript.Cli"
    binary = binary if binary.exists() else binary.with_name(binary.name + ".exe")
    tests = ROOT / "src" / "tests"
    programs = [("kernels", path.name, [path]) for path in sorted((tests / "forms").glob("*.js"))]
    programs += [("shapes", path.name, [path]) for path in sorted((tests / "forms" / "wide").glob("*.js"))]
    programs += [("cli", path.name, [path]) for path in sorted((tests / "cli" / "runs").glob("*.js"))]

    if arguments.test262:
        programs += [("test262", name, files) for name, files in slice_of(pathlib.Path(arguments.test262))]

    if arguments.octane:
        module = octane()
        checkout = pathlib.Path(arguments.octane_checkout)

        for name in arguments.octane.split(","):
            files = [checkout / "base.js", *[checkout / file for file in module.COMPANIONS.get(name, [f"{name}.js"])], module.DRIVER]
            programs.append(("octane", name, files))

    programs = [program for program in programs if program[0] in arguments.groups.split(",")]

    def both(program):
        group, name, files = program
        native = count(binary, files, ["--native"], arguments.timeout)
        same = group != "octane" and native is not None
        bytecode = count(binary, files, ["--ubc"], arguments.timeout) if same else None
        own = count(binary, files, ["--no-ubc"], arguments.timeout) if same else None
        return native, bytecode, own

    with concurrent.futures.ThreadPoolExecutor(arguments.jobs) as pool:
        answers = list(pool.map(both, programs))

    out = pathlib.Path(arguments.out)
    out.mkdir(parents=True, exist_ok=True)
    kinds = collections.defaultdict(collections.Counter)
    sums = collections.defaultdict(lambda: [0, 0, 0, 0, 0])
    wrong = []
    apart = []

    with open(out / "census.txt", "w", encoding="utf-8", newline="\n") as file:
        file.write("# broiler instruction census 1: the native form's emitted, routine and dispatched instructions, and the bytecode\n")
        file.write("# form's dispatched ones and the profile's own interpreter's where the program does the same work in each. `-` is\n")
        file.write("# not counted.\n")
        file.write("# group|program|exit|emitted|routine|dispatched|bytecode|own\n")

        for (group, name, _), (native, bytecode, own) in zip(programs, answers):
            if native is None:
                file.write(f"{group}|{name}|unfinished|-|-|-|-|-\n")
                continue

            (emitted, routine, dispatched), found, code = native
            whole = "-" if bytecode is None else str(sum(bytecode[0]))
            file.write(f"{group}|{name}|{code}|{emitted}|{routine}|{dispatched}|{whole}|{'-' if own is None else sum(own[0])}\n")
            kinds[group].update(found)
            row = sums[group]
            row[0] += 1
            row[1] += emitted
            row[2] += routine
            row[3] += dispatched
            row[4] += emitted != 0

            if bytecode is not None and (sum(bytecode[0]) != emitted + routine + dispatched or bytecode[2] != code):
                wrong.append(f"{group}|{name}: {emitted}+{routine}+{dispatched} exit {code} against {whole} exit {bytecode[2]}")

            if bytecode is not None and own is not None and sum(own[0]) != sum(bytecode[0]):
                apart.append((group, name, sum(bytecode[0]), sum(own[0]), bytecode[1]))

    with open(out / "kinds.txt", "w", encoding="utf-8", newline="\n") as file:
        file.write("# group|how|instruction|times, the most frequent first\n")

        for group, found in kinds.items():
            for name, times in found.most_common():
                file.write(f"{group}|{name.replace(' ', '|')}|{times}\n")

    for group, (ran, emitted, routine, dispatched, some) in sums.items():
        print(f"{group}: {ran} programs, {some} of them with an emitted instruction; emitted {emitted}, routine {routine}, dispatched {dispatched}")

    # A pad is written with instructions JavaScript has none of at that place, and a typed body with rows of its own.
    unexplained = [row for row in apart if not any(is_added(kind) for kind in row[4]) and row[2] <= row[3]]
    print(f"{len(apart)} programs count otherwise in the profile's own interpreter, {len(unexplained)} of them for no reason named")

    for group, name, universal, own, _ in unexplained:
        print(f"UNEXPLAINED {group}|{name}: {universal} in the universal container, {own} in the profile's own")

    for row in wrong:
        print("DOES NOT ADD UP " + row)

    print("every program that does the same work in both forms adds up" if not wrong else f"{len(wrong)} programs do not add up")
    return 1 if wrong or unexplained else 0


if __name__ == "__main__":
    sys.exit(main())
