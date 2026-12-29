#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
"""Counts the instructions the bytecode form executes for the sixteen programs the native form's speed is judged on, in two builds.

    python3 eng/measure-bytecode-work.py --control <dir> --candidate <dir> --out <dir>

Both directories hold the command line published as Native AOT. Each program is run at two lengths under valgrind's callgrind, and what is counted is
the thread the guest runs on: I is its instructions at the greater length less those at the smaller, so that starting, compiling and what other
threads do while they wait are in neither. It needs valgrind, and no quiet machine: a count does not depend on what else runs.

A LENGTH IS ONE NUMBER OF THE PROGRAM, named below and required to stand in it once, so that a program that changed ends this instead of being measured
at the length it has. Every count is taken until two agree to within STEADY, and one that has not after MOST ends this too: about one in a thousand
has been seen to miss a part of the thread, for no reason found. All of them are kept.

What it finds is judged by nothing yet. It is the measure docs/evidence/nat-6-002/proposed-clause-3.md proposes, which only the owner can put in force.

NO FIGURE REACHES THE CONSOLE but how many programs were counted; `work.jsonl` and `work.txt` beside --out hold them.
"""
import argparse
import concurrent.futures
import glob
import json
import os
import re
import subprocess
import sys
import tempfile

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CLI = "Broiler.VM.Composition.JavaScript.Cli"
STEADY, MOST = 0.005, 4

# The caches callgrind plays, stated so that no machine's own are taken: 32 KiB each for instructions and data, and 8 MiB behind them.
CACHE = ("--cache-sim=yes", "--I1=32768,8,64", "--D1=32768,8,64", "--LL=8388608,16,64")

# What a miss is taken to cost, in instructions: callgrind's own estimate, which says 10 for one the second cache has and 100 for one it has not.
NEAR, FAR = 10, 100

# program: the text that says how long it runs, with the number in it, and the two numbers put there.
LENGTHS = {
    "wide/array-loop": ("k < {}", 4000, 4, 12),
    "wide/call-loop": ("i < {}", 4000000, 2000, 6000),
    "wide/closure-loop": ("i < {}", 4000000, 2000, 6000),
    "wide/fib": ("fib({});", 32, 12, 16),
    "wide/generator-loop": ("g({})", 3000000, 2000, 6000),
    "wide/numeric-loop": ("i < {}", 5000000, 2000, 6000),
    "wide/property-loop": ("i < {}", 4000000, 2000, 6000),
    "wide/string-loop": ("i < {}", 4000000, 2000, 6000),
    "wide/throw-loop": ("i < {}", 3000000, 500, 1500),
    "wide/try-loop": ("i < {}", 4000000, 2000, 6000),
    "branch-chain": ("branchy({});", 600000, 1000, 3000),
    "call-flat": ("drive({});", 550000, 1000, 3000),
    "call-recursive": ("fib({});", 25, 12, 16),
    "float-mix": ("mix({});", 700000, 1000, 3000),
    "loop-integer": ("sum({});", 1000000, 2000, 6000),
    "loop-nested": ("nested({});", 1000, 40, 80),
}


def shortened(name, number):
    text, written, _, _ = LENGTHS[name]

    with open(os.path.join(ROOT, "src", "tests", "forms", name + ".js"), encoding="utf-8") as file:
        source = file.read()

    if source.count(text.format(written)) != 1:
        raise SystemExit(f"{name}: `{text.format(written)}` does not stand in it once")

    return source.replace(text.format(written), text.format(number))


def counted(directory, name, number):
    """The instructions of the thread that executed most, but for the first, which starts the process; and what the program answered."""
    with tempfile.TemporaryDirectory(prefix="broiler-work-") as scratch:
        program = os.path.join(scratch, "program.js")

        with open(program, "w", encoding="utf-8") as file:
            file.write(shortened(name, number))

        done = subprocess.run(
            ["valgrind", "--tool=callgrind", "--separate-threads=yes", *CACHE, "--callgrind-out-file=" + os.path.join(scratch, "counts"),
             os.path.join(directory, CLI), "--ubc", "--fuel", "40000000000", "--wall", "600000", program],
            capture_output=True, text=True)

        if done.returncode != 0:
            raise SystemExit(f"{name}: exit {done.returncode}: {done.stderr[-600:]}")

        threads = {}

        for path in glob.glob(os.path.join(scratch, "counts-*")):
            with open(path, encoding="utf-8", errors="replace") as file:
                text = file.read()
                names = re.search(r"^events: (.*)$", text, re.M)[1].split()
                threads[path[-2:]] = dict(zip(names, map(int, re.search(r"^(?:summary|totals): (.*)$", text, re.M)[1].split())))

        guest = max((found for thread, found in threads.items() if thread != "01"), key=lambda found: found["Ir"])
        near = sum(guest.get(name, 0) for name in ("I1mr", "D1mr", "D1mw"))
        far = sum(guest.get(name, 0) for name in ("ILmr", "DLmr", "DLmw"))
        return guest["Ir"], guest["Ir"] + (NEAR * near) + (FAR * far), done.stdout


def settled(directory, name, number):
    """Counts until two agree: the lesser of those in each measure, what the program answered, and every count taken."""
    taken = []

    while len(taken) < MOST:
        taken.append(counted(directory, name, number))

        for before in taken[:-1]:
            if all(abs(before[measure] - taken[-1][measure]) <= STEADY * before[measure] for measure in (0, 1)):
                return min(before[0], taken[-1][0]), min(before[1], taken[-1][1]), taken

    raise SystemExit(f"{name}: no two of {MOST} counts agree: {[count[:2] for count in taken]}")


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--control", required=True)
    parser.add_argument("--candidate", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--jobs", type=int, default=os.cpu_count() or 1)
    arguments = parser.parse_args()
    arms = {"C": arguments.control, "B": arguments.candidate}
    runs = [(arm, name, number) for name, (_, _, less, more) in LENGTHS.items() for number in (less, more) for arm in arms]

    with concurrent.futures.ThreadPoolExecutor(arguments.jobs) as pool:
        found = dict(zip(runs, pool.map(lambda run: settled(arms[run[0]], run[1], run[2]), runs)))

    os.makedirs(arguments.out, exist_ok=True)

    with open(os.path.join(arguments.out, "work.jsonl"), "w", encoding="utf-8", newline="\n") as file:
        for (arm, name, number), (_, _, taken) in found.items():
            for again, (count, work, _) in enumerate(taken):
                file.write(json.dumps({"program": name, "arm": arm, "length": number, "again": again, "instructions": count, "work": work}) + "\n")

    rows = []

    for name, (_, _, less, more) in LENGTHS.items():
        for number in (less, more):
            if len({answer for arm in arms for _, _, answer in found[arm, name, number][2]}) != 1:
                raise SystemExit(f"{name}: the two builds do not answer alike")

        row = [name.rpartition("/")[2]]

        for measure in (0, 1):
            control, candidate = (found[arm, name, more][measure] - found[arm, name, less][measure] for arm in ("C", "B"))
            row += [control, candidate, candidate / control]

        rows.append(row)

    with open(os.path.join(arguments.out, "work.txt"), "w", encoding="utf-8", newline="\n") as file:
        file.write("# the guest's thread in the bytecode form, at the greater length less at the smaller; the lesser of two counts that agree\n")
        file.write("# I is instructions; W is those and what the misses of the caches this plays are taken to cost\n")
        file.write("# program | I(C) | I(B) | I(B) / I(C) | W(C) | W(B) | W(B) / W(C)\n")

        for name, *figures in rows:
            file.write(" | ".join([name] + [f"{figure:.4f}" if isinstance(figure, float) else str(figure) for figure in figures]) + "\n")

    print(f"{len(rows)} programs counted in both builds, {sum(len(taken) for _, _, taken in found.values()) - (2 * len(found))} counts taken again")
    return 0


if __name__ == "__main__":
    sys.exit(main())
