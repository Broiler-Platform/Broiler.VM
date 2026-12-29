#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
"""Judges stage NAT-5 by the rule committed before its prototype was: docs/evidence/nat-5-001/decision-rule.md.

    python3 eng/measure-owned-memory.py count --counting <dir> --octane-checkout <dir> --out <dir>
    python3 eng/measure-owned-memory.py judge --keep <dir> --prototype <dir> --fault <dir> --out <dir>

Each directory holds the command line published as Native AOT: the counting build, the commit that added the rule (arm K), the
prototype built on that commit (arm P), and the prototype with one root left out of its marking.

`count` runs the pinned Octane benchmarks and writes shares.txt: for every program the entries to a routine, and how many of
them each design would have avoided. `judge` checks validity first and times nothing if it fails, then times, and then reads the
clauses against shares.txt in the same directory. The constants are read out of the rule, and a rule that no longer has them
where this expects them ends the run.

NO FIGURE REACHES THE CONSOLE. It says what was done and what the verdict is.
"""
import argparse
import concurrent.futures
import importlib.util
import json
import os
import pathlib
import re
import statistics
import subprocess
import sys
import time

ROOT = pathlib.Path(__file__).resolve().parent.parent
BUNDLE = ROOT / "docs" / "evidence" / "nat-5-001"
FORMS, WIDE, OWN = ROOT / "src" / "tests" / "forms", ROOT / "src" / "tests" / "forms" / "wide", BUNDLE / "programs"
DATA = [WIDE / f"{name}.js" for name in ("property-loop", "closure-loop", "call-loop", "array-loop", "fib")] + \
    [FORMS / f"{name}.js" for name in ("call-flat", "call-recursive")]
ALLOCATION = [OWN / f"{name}.js" for name in ("object-churn", "tree-churn", "closure-churn", "live-heap")]
BOUNDARY = [WIDE / "string-loop.js", OWN / "map-objects.js", OWN / "map-callback.js"]
REPORTED = [OWN / "cycle-through-library.js"]
EVERY = DATA + ALLOCATION + BOUNDARY + REPORTED
OCTANE = ["richards", "deltablue", "crypto", "raytrace", "earley-boyer", "regexp", "splay", "navier-stokes", "pdfjs", "gbemu", "code-load", "box2d",
          "typescript", "mandreel", "zlib"]
WARM, RETAINED = 3, 7

# The same for every arm. `cycle-through-library` spends the default in arm K: the profile charges a Map and never gives the charge back.
LIVE = "4000000000"
SHARES = re.compile(r"^broiler-js: entries all=(\d+) owned=(\d+) pinned=(\d+)$", re.MULTILINE)


def constants():
    """The rule's numbers, by name."""
    text = (BUNDLE / "decision-rule.md").read_text(encoding="utf-8")
    patterns = {
        "worth": r"Q\(P\) <= (\d\.\d+) \* Q\(K\) \+ n   for at least five of the seven",
        "every": r"Q\(P\) <= (\d\.\d+) \* Q\(K\) \+ n   for all seven",
        "collector": r"3\. collector  Q\(P\) <= (\d\.\d+) \* Q\(K\) \+ n ",
        "memory": r"M\(P\) <= (\d\.\d+) \* M\(K\) ",
        "boundary": r"4\. boundary   Q\(P\) <= (\d\.\d+) \* Q\(K\) \+ n ",
        "matters": r"OWNED's share is at least (\d\.\d+)",
        "cheaper": r"PINNED's share is less than (\d\.\d+) of the median",
    }
    found = {name: re.search(pattern, text) for name, pattern in patterns.items()}

    if None in found.values():
        sys.exit("the rule's clauses are not where this script reads them; nothing was judged")

    return {name: float(match.group(1)) for name, match in found.items()}


def command(directory):
    name = "Broiler.VM.Composition.JavaScript.Cli" + (".exe" if os.name == "nt" else "")
    return str((pathlib.Path(directory) / name).resolve())


def child(binary, program, *options, fuel="40000000000", stress=False):
    """One run: its exit code, its output, its errors, its milliseconds and its largest resident size."""
    environment = dict(os.environ, **({"BROILER_OWNED_STRESS": "1"} if stress else {}))
    began = time.perf_counter_ns()
    process = subprocess.Popen([binary, "--native", "--fuel", str(fuel), "--wall", "600000", "--live-bytes", LIVE, *options, str(program)], text=True, cwd=ROOT,
                               stdout=subprocess.PIPE, stderr=subprocess.PIPE, env=environment)
    output, errors = process.stdout.read(), process.stderr.read()
    _, status, usage = os.wait4(process.pid, 0)
    took = (time.perf_counter_ns() - began) / 1e6
    process.returncode = os.waitstatus_to_exitcode(status)
    return process.returncode, output, errors, took, usage.ru_maxrss


def small(program):
    """The program cut down in size, where it has such a one."""
    other = program.with_name(program.stem + ".small.js")
    return other if other.exists() else program


def smallest(binary, program, answer):
    low, high = 1, 1 << 32

    while low < high:
        middle = (low + high) // 2
        code, output, *_ = child(binary, program, fuel=middle)
        low, high = (low, middle) if code == 0 and output == answer else (middle + 1, high)

    return low


def valid(keep, prototype, program):
    """What of clause 1 a program does not meet. The allowance is searched for on the smaller program."""
    said, less = [], small(program)

    for which, stress in ((program, False), (less, False), (less, True)):
        code, answer, *_ = child(keep, which)
        ran, output, errors, *_ = child(prototype, which, stress=stress)

        if code != 0 or ran != 0 or output != answer:
            said.append(f"{which.name}{' under stress' if stress else ''}: exit {ran} against {code}, {errors.strip()[:200]}")

    _, answer, *_ = child(keep, less)
    least = smallest(keep, less, answer)

    if child(prototype, less, fuel=least)[:2] != (0, answer):
        said.append(f"{less.name}: does not complete at the smallest allowance arm K completes at")

    if child(prototype, less, fuel=least - 1)[0] == 0:
        said.append(f"{less.name}: completes at one less than the smallest allowance")

    return said


def module(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    loaded = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(loaded)
    return loaded


def count(arguments):
    octane = module("octane", ROOT / "eng" / "run-octane.py")
    checkout, binary = pathlib.Path(arguments.octane_checkout), command(arguments.counting)

    def one(name):
        files = [checkout / "base.js", *[checkout / file for file in octane.COMPANIONS.get(name, [f"{name}.js"])], octane.DRIVER]
        done = subprocess.run([binary, "--native", "--quiet", "--fuel", "1000000000000", "--wall", "3600000", "--live-bytes", "1000000000", "--max-depth", "512",
                               *map(str, files)], cwd=ROOT, capture_output=True, text=True, encoding="utf-8", errors="replace")
        return name, done.returncode, SHARES.search(done.stderr)

    with concurrent.futures.ThreadPoolExecutor(arguments.jobs) as pool:
        rows = list(pool.map(one, OCTANE))

    with open(os.path.join(arguments.out, "shares.txt"), "w", encoding="utf-8", newline="\n") as file:
        file.write("# program|exit|entries to a routine|of them OWNED would have avoided|of them PINNED would have avoided\n")

        for name, code, found in rows:
            file.write(f"{name}|{code}|{'|'.join(found.groups()) if found else '-|-|-'}\n")

    bad = [name for name, code, found in rows if code != 0 or found is None]
    print(f"{len(rows)} programs counted" + (f"; not finished: {' '.join(bad)}" if bad else ""))
    return 1 if bad else 0


def shares(out):
    rows = [line.split("|") for line in pathlib.Path(out, "shares.txt").read_text(encoding="utf-8").splitlines() if not line.startswith("#")]

    if [row[0] for row in rows] != OCTANE:
        sys.exit("shares.txt does not hold the fifteen benchmarks; nothing was judged")

    return [statistics.median(int(row[column]) / int(row[2]) for row in rows) for column in (3, 4)]


def judge(arguments):
    rule = constants()
    keep, prototype, fault = command(arguments.keep), command(arguments.prototype), command(arguments.fault)
    owned, pinned = shares(arguments.out)

    with concurrent.futures.ThreadPoolExecutor(arguments.jobs) as pool:
        said = [line for lines in pool.map(lambda program: valid(keep, prototype, program), EVERY) for line in lines]

    met = [small(program).name for program in EVERY if child(fault, small(program), stress=True)[:2] != child(keep, small(program))[:2]]

    if not met:
        said.append("the planted fault, a root left out, was met by no program under stress")

    configurations = {re.sub(r"\s+", " ", child(binary, small(EVERY[0]), "--runtime")[1].splitlines()[0]) for binary in (keep, prototype)}

    if len(configurations) != 1:
        said.append("the children report more than one effective configuration")

    print(f"{len(EVERY)} programs checked: {'valid' if not said else 'NOT VALID'}; the planted fault was met by {len(met)}")

    if said:
        print("\n".join(said))
        return 1

    took, held = {}, {}

    with open(os.path.join(arguments.out, "runs.jsonl"), "w", encoding="utf-8") as file:
        for repetition in range(WARM + RETAINED):
            for program in EVERY:
                for arm, binary in (("K", keep), ("P", prototype), ("P-again", prototype)):
                    check, run = child(binary, program, "--check"), child(binary, program)

                    if run[0] != 0 or check[0] != 0:
                        print(f"{program.stem} {arm}: a timed run ended with exit {run[0]}, its check with {check[0]}; nothing is judged")
                        return 1

                    retained = repetition >= WARM
                    file.write(json.dumps({
                        "repetition": repetition, "retained": retained, "program": program.stem, "arm": arm,
                        "run_ms": round(run[3], 3), "check_ms": round(check[3], 3), "peak_kib": run[4]}) + "\n")

                    if retained:
                        took.setdefault((program, arm), []).append(run[3] - check[3])
                        held.setdefault((program, arm), []).append(run[4])

            print(f"repetition {repetition + 1} of {WARM + RETAINED} {'retained' if repetition >= WARM else 'warm-up'}", flush=True)

    failed = {}

    with open(os.path.join(arguments.out, "verdict.txt"), "w", encoding="utf-8", newline="\n") as file:
        file.write("# the rule: docs/evidence/nat-5-001/decision-rule.md; milliseconds and KiB, medians of the retained repetitions\n")
        file.write("# group|program|Q(K)|Q(P)|Q(P-again)|noise floor|Q(P)/Q(K)|M(K)|M(P)|clause\n")
        worth = 0

        for group, programs in (("data", DATA), ("allocation", ALLOCATION), ("boundary", BOUNDARY), ("reported", REPORTED)):
            for program in programs:
                k, p, again = (statistics.median(took[program, arm]) for arm in ("K", "P", "P-again"))
                before, after = (statistics.median(held[program, arm]) for arm in ("K", "P"))
                noise = abs(p - again)
                said = "-"

                if group == "data":
                    worth += p <= rule["worth"] * k + noise
                    holds = p <= rule["every"] * k + noise
                    said = "worth it" if p <= rule["worth"] * k + noise else "not slower" if holds else "SLOWER"
                    failed.setdefault("2", not holds)
                    failed["2"] |= not holds
                elif group == "allocation":
                    holds = p <= rule["collector"] * k + noise and after <= rule["memory"] * before
                    said = "holds" if holds else "FAILS"
                    failed["3"] = failed.get("3", False) or not holds
                elif group == "boundary":
                    holds = p <= rule["boundary"] * k + noise
                    said = "holds" if holds else "FAILS"
                    failed["4"] = failed.get("4", False) or not holds

                file.write(f"{group}|{program.stem}|{k:.1f}|{p:.1f}|{again:.1f}|{noise:.1f}|{p / k:.3f}|{before:.0f}|{after:.0f}|{said}\n")

        failed["2"] |= worth < 5
        failed["5"] = owned < rule["matters"]
        failed["6"] = pinned >= rule["cheaper"] * owned
        file.write(f"shares|median of the fifteen|OWNED {owned:.3f}|PINNED {pinned:.3f}\n")
        clauses = [clause for clause in "23456" if failed[clause]]
        verdict = "OWNED" if not clauses else "PINNED" if clauses == ["6"] else "KEEP"
        verdict += "" if not clauses else ": fails clause " + ", ".join(clauses)
        file.write(verdict + "\n")

    print(verdict)
    return 0


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    does = parser.add_subparsers(dest="does", required=True)
    counting, judging = does.add_parser("count"), does.add_parser("judge")
    counting.add_argument("--counting", required=True)
    counting.add_argument("--octane-checkout", required=True)

    for name in ("--keep", "--prototype", "--fault"):
        judging.add_argument(name, required=True)

    for one in (counting, judging):
        one.add_argument("--out", required=True)
        one.add_argument("--jobs", type=int, default=2, help="how many programs are counted or checked at once; timing is always alone")

    arguments = parser.parse_args()
    os.makedirs(arguments.out, exist_ok=True)
    return count(arguments) if arguments.does == "count" else judge(arguments)


if __name__ == "__main__":
    sys.exit(main())
