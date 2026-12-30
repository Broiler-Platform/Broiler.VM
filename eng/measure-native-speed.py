#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
"""Judges a stage of the native form by the rule committed at NAT-0, docs/evidence/nat-0-001/decision-rule.md, and NAT-7 and NAT-8 by it with
clause 3 as docs/evidence/nat-6-002/proposed-clause-3.md has it, which the owner put in force as decision D9.

    python3 eng/measure-native-speed.py --control <dir> --candidate <dir> --stage nat-3 --out <dir>

Both directories hold the command line published as Native AOT: the control from the commit that added the rule, the
candidate from the commit that completes the stage. What the rule says is what this does, in its words:

  C       the control's bytecode form          N        the candidate's native form
  B       the candidate's bytecode form        N-again  the same a second time, for the noise floor

Three warm-up repetitions and seven retained ones of every program, the arms in the order C, N, N-again, B, each timed run
with a --check run beside it. Q is the median over the seven of the one less the other. The two constants are read out of
the rule, and a rule that no longer has them where this expects them ends the run.

FROM NAT-7 ON clause 3 is about the bytecode form's work and not its time. eng/measure-bytecode-work.py counts it, before anything is timed, and needs valgrind.
B is timed as before and stands in the verdict, with each program whose time the clause as it was would have failed named beside its work; it decides nothing.

Validity comes first, and nothing is timed if it fails: every arm answers the program's expected output; the candidate
completes at the smallest allowance the control completes at and is refused at one less; every child reports one effective
configuration; and a run with --count dispatches no instruction the stage says it covers.

NO FIGURE REACHES THE CONSOLE. It says what was done and what the verdict is; `runs.jsonl` and `verdict.txt` beside --out say
what was measured, and belong in the stage's bundle and nowhere else.
"""
import argparse
import concurrent.futures
import json
import os
import re
import statistics
import subprocess
import sys
import time

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RULE = os.path.join("docs", "evidence", "nat-0-001", "decision-rule.md")
CLAUSE = os.path.join("docs", "evidence", "nat-6-002", "proposed-clause-3.md")

# The stages whose clause 3 is the one in CLAUSE.
BY_WORK = ("nat-7", "nat-8")
WIDE = ["array-loop", "call-loop", "closure-loop", "fib", "generator-loop", "numeric-loop", "property-loop", "string-loop", "throw-loop", "try-loop"]
KERNELS = ["branch-chain", "call-flat", "call-recursive", "float-mix", "loop-integer", "loop-nested"]
WARM, RETAINED = 3, 7
PLENTY = "40000000000"

# What a stage covers, by the names --count prints. The rest of the language is a later stage's.
CORE = """nop drop dup dup2 swap jump
js.loadundefined js.loadnull js.loadtrue js.loadfalse js.loadconstant js.loadthis js.loadargument js.loadscoped js.storescoped
js.initialisescoped js.loadglobal js.storeglobal js.loadglobalorundefined js.pushscope js.popscope js.copyscope js.newobject
js.getproperty js.setproperty js.getindex js.setindex js.call js.construct js.return js.returnundefined js.add js.subtract
js.multiply js.divide js.remainder js.exponent js.negate js.tonumber js.not js.bitwisenot js.lessthan js.lessthanorequal
js.greaterthan js.greaterthanorequal js.strictequals js.strictnotequals js.looseequals js.loosenotequals js.bitwiseor
js.bitwiseand js.bitwisexor js.shiftleft js.shiftright js.shiftrightunsigned js.typeof js.jumpiffalse js.jumpiftrue
js.tonumeric js.increment js.decrement js.pick""".split()

# From NAT-4 on nothing at all may be dispatched, whatever it is called.
EVERYTHING = None
COVERS = {"nat-3": CORE, "nat-6": EVERYTHING, "nat-7": EVERYTHING, "nat-8": EVERYTHING}


def programs():
    return [(name, os.path.join("src", "tests", "forms", "wide", name + ".js")) for name in WIDE] + \
        [(name, os.path.join("src", "tests", "forms", name + ".js")) for name in KERNELS]


def command(directory):
    name = "Broiler.VM.Composition.JavaScript.Cli" + (".exe" if os.name == "nt" else "")
    return os.path.join(os.path.abspath(directory), name)


def child(binary, form, program, *options, fuel=PLENTY):
    began = time.perf_counter_ns()
    ran = subprocess.run(
        [binary, form, "--fuel", str(fuel), "--wall", "600000", *options, program], capture_output=True, text=True, cwd=ROOT)
    return ran.returncode, ran.stdout, ran.stderr, (time.perf_counter_ns() - began) / 1e6


def constants():
    with open(os.path.join(ROOT, RULE), encoding="utf-8") as file:
        text = file.read()

    slower = re.search(r"Q\(N\) <= (\d+\.\d+) \* Q\(C\) \+ n ", text)
    moved = re.search(r"\|Q\(B\) - Q\(C\)\| <= (\d+\.\d+) \* Q\(C\) \+ n ", text)

    if slower is None or moved is None:
        sys.exit("the rule's clauses are not where this script reads them; nothing was judged")

    return float(slower.group(1)), float(moved.group(1))


def dearer():
    """How much more work the bytecode form may do, read from the clause, which has to say that it is in force."""
    with open(os.path.join(ROOT, CLAUSE), encoding="utf-8") as file:
        text = file.read()

    limit = re.search(r"^3\. reference +W\(B\) <= (\d+\.\d+) \* W\(C\) ", text, re.M)

    if limit is None or "**State:** in force" not in text:
        sys.exit("the clause about the bytecode form's work is not where this script reads it, or is not in force; nothing was judged")

    return float(limit.group(1))


def worked(control, candidate, out):
    """The bytecode form's work in both builds, program by program, or None where it could not be counted."""
    ran = subprocess.run([sys.executable, os.path.join(ROOT, "eng", "measure-bytecode-work.py"),
                          "--control", control, "--candidate", candidate, "--out", out], capture_output=True, text=True)

    if ran.returncode != 0:
        print((ran.stderr.strip() or ran.stdout.strip())[-600:])
        return None

    with open(os.path.join(out, "work.jsonl"), encoding="utf-8") as file:
        counts = sum(1 for _ in file)

    with open(os.path.join(out, "work.txt"), encoding="utf-8") as file:
        rows = [line.rstrip("\n").split(" | ") for line in file if not line.startswith("#")]

    print(f"{ran.stdout.strip()}, {counts} in all")
    return {row[0]: (int(row[4]), int(row[5])) for row in rows}


def judged(took, limits, work=None):
    """The lines of the verdict, the last of them the verdict itself. `work` is given where clause 3 is about it."""
    slower, moved, more = limits
    lines = ["# the rule: docs/evidence/nat-0-001/decision-rule.md; milliseconds, medians of the retained repetitions"]
    refused, watched = [], []

    if work is None:
        lines.append("# program | Q(C) | Q(N) | Q(N-again) | Q(B) | noise floor | not slower | reference")
    else:
        lines.append("# clause 3 as docs/evidence/nat-6-002/proposed-clause-3.md has it: W is work, and Q(B) decides nothing")
        lines.append("# program | Q(C) | Q(N) | Q(N-again) | Q(B) | noise floor | not slower | W(C) | W(B) | reference")

    for name, _ in programs():
        c, n, again, b = (statistics.median(took[name, arm]) for arm in ("C", "N", "N-again", "B"))
        noise = abs(n - again)
        two = n <= slower * c + noise
        three = abs(b - c) <= moved * c + noise
        counted = ""

        if work is not None:
            before, after = work[name]
            counted = f" | {before} | {after}"

            if not three:
                watched.append(f"# the time of the bytecode form moved: {name}, Q(B) / Q(C) {b / c:.3f}, W(B) / W(C) {after / before:.3f}")

            three = after <= more * before

        lines.append(f"{name} | {c:.1f} | {n:.1f} | {again:.1f} | {b:.1f} | {noise:.1f} | {'holds' if two else 'FAILS'}{counted} | {'holds' if three else 'FAILS'}")
        refused += [f"{name}: clause 2"] * (not two) + [f"{name}: clause 3"] * (not three)

    return lines + watched + ["ACCEPT" if not refused else "REFUSE: " + "; ".join(refused)]


def smallest(binary, form, program, answer):
    """The least fuel the program answers on. What it is told is monotone: more fuel never makes a run fail."""
    low, high = 1, 1 << 32

    while low < high:
        middle = (low + high) // 2
        code, output, _, _ = child(binary, form, program, fuel=middle)

        if code == 0 and output == answer:
            high = middle
        else:
            low = middle + 1

    return low


def valid(name, program, control, candidate, covers):
    code, answer, _, _ = child(control, "--ubc", program)
    said = [] if code == 0 else [f"{name}: the control answered with exit {code}"]

    for label, binary, form in (("the native form", candidate, "--native"), ("the candidate's bytecode form", candidate, "--ubc")):
        code, output, _, _ = child(binary, form, program)

        if code != 0 or output != answer:
            said.append(f"{name}: {label} answered otherwise, exit {code}")

    least = smallest(control, "--ubc", program, answer)
    code, output, _, _ = child(candidate, "--native", program, fuel=least)

    if code != 0 or output != answer:
        said.append(f"{name}: the native form did not complete at the smallest allowance the control completes at")

    if child(candidate, "--native", program, fuel=least - 1)[0] == 0:
        said.append(f"{name}: the native form completed at one less than the smallest allowance")

    _, _, counts, _ = child(candidate, "--native", program, "--count")
    left = [kind for kind in re.findall(r"dispatched (\S+) \d+", counts) if covers is EVERYTHING or kind in covers]

    if left or "instructions emitted=" not in counts:
        said.append(f"{name}: dispatched, though the stage covers them: {' '.join(left) or 'no count was printed'}")

    return said


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--control", required=True)
    parser.add_argument("--candidate", required=True)
    parser.add_argument("--stage", required=True, choices=sorted(COVERS))
    parser.add_argument("--out", required=True)
    parser.add_argument("--jobs", type=int, default=2, help="how many programs are checked for validity at once; timing is always alone")
    arguments = parser.parse_args()
    by_work = arguments.stage in BY_WORK
    limits = (*constants(), dearer() if by_work else None)
    control, candidate = command(arguments.control), command(arguments.candidate)
    os.makedirs(arguments.out, exist_ok=True)

    with concurrent.futures.ThreadPoolExecutor(arguments.jobs) as pool:
        said = [line for lines in pool.map(
            lambda pair: valid(pair[0], pair[1], control, candidate, COVERS[arguments.stage]), programs()) for line in lines]

    configurations = {re.sub(r"\s+", " ", child(binary, form, programs()[0][1], "--runtime")[1].splitlines()[0])
                      for binary, form in ((control, "--ubc"), (candidate, "--native"), (candidate, "--ubc"))}

    if len(configurations) != 1:
        said.append("the children report more than one effective configuration")

    print(f"{len(programs())} programs checked: {'valid' if not said else 'NOT VALID'}")

    if said:
        print("\n".join(said))
        print("nothing was timed and nothing is judged")
        return 1

    work = worked(os.path.abspath(arguments.control), os.path.abspath(arguments.candidate), os.path.abspath(arguments.out)) if by_work else None

    if by_work and work is None:
        print("the bytecode form's work was not counted; nothing was timed and nothing is judged")
        return 1

    arms = [("C", control, "--ubc"), ("N", candidate, "--native"), ("N-again", candidate, "--native"), ("B", candidate, "--ubc")]
    took = {}

    with open(os.path.join(arguments.out, "runs.jsonl"), "w", encoding="utf-8") as file:
        for repetition in range(WARM + RETAINED):
            for name, program in programs():
                for arm, binary, form in arms:
                    check = child(binary, form, program, "--check")
                    run = child(binary, form, program)

                    if run[0] != 0 or check[0] != 0:
                        print(f"{name} {arm}: a timed run ended with exit {run[0]}, its check with {check[0]}; nothing is judged")
                        return 1

                    retained = repetition >= WARM
                    file.write(json.dumps({
                        "repetition": repetition, "retained": retained, "program": name, "arm": arm,
                        "run_ms": round(run[3], 3), "check_ms": round(check[3], 3)}) + "\n")

                    if retained:
                        took.setdefault((name, arm), []).append(run[3] - check[3])

            print(f"repetition {repetition + 1} of {WARM + RETAINED} {'retained' if repetition >= WARM else 'warm-up'}", flush=True)

    lines = judged(took, limits, work)

    with open(os.path.join(arguments.out, "verdict.txt"), "w", encoding="utf-8", newline="\n") as file:
        file.write("\n".join(lines) + "\n")

    print(lines[-1])
    return 0 if lines[-1] == "ACCEPT" else 1


if __name__ == "__main__":
    sys.exit(main())
