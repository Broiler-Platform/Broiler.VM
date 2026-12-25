#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
#
# Bundle sjl-11-001, part E: this family's candidate-versus-control measurement. Committed before a lane runs.
#
#   measure.py run <base checkout> <after checkout> <out dir> [--repetitions N --warmup N for a trial]
#   measure.py read <out dir>
#
# Arms: B, the admission commit's command-line root; A, the after commit's; A-again, A under another lane name.
# In every repetition, for each workload and form, each arm runs the workload and its control. The counts are
# docs/baselines.md rule 4's and eng/compare-forms.py's: three warm-ups, then seven retained. The timed quantity
# is one process's wall time. manifest.json names each arm's binaries by hash and is made read-only before a lane
# runs. `read` states Q, N, D and E, and the MET line, from times.tsv alone.

import argparse
import datetime
import hashlib
import json
import os
import pathlib
import stat
import statistics
import subprocess
import sys
import time

WORKLOADS = ("scan", "captures", "replace", "split", "unicode", "backtrack")
ARMS = ("B", "A", "A-again")
FORMS = {"bytecode": [], "native": ["--native", "x86-64-win64" if os.name == "nt" else "x86-64-sysv"]}
INPUTS = pathlib.Path(__file__).resolve().parent.parent / "inputs" / "workloads"
ROOT = "Broiler.VM.Composition.JavaScript.Cli"
ALLOWANCES = ["--runtime", "--fuel", "1000000000000", "--wall", "600000"]
HEAD = "repetition\tretained\tworkload\tform\tarm\tprogram\tmilliseconds\tanswer\truntime\n"


def run(options):
    out = pathlib.Path(options.out).resolve()
    out.mkdir(parents=True)
    trees = {"B": pathlib.Path(options.base).resolve(), "A": pathlib.Path(options.after).resolve()}
    trees["A-again"] = trees["A"]
    folder = {arm: tree / "src/compositions" / ROOT / "bin/Release/net10.0" for arm, tree in trees.items()}

    def text(*command, cwd=None):
        return subprocess.run(command, cwd=cwd, capture_output=True, text=True, check=True).stdout.strip()

    manifest = {"part": "E", "written": f"{datetime.datetime.now(datetime.timezone.utc):%Y-%m-%dT%H:%M:%SZ}",
                "rid": "win-x64" if os.name == "nt" else "linux-x64", "processors": os.cpu_count(), "sdk": text("dotnet", "--version"),
                "warmup": options.warmup, "repetitions": options.repetitions, "allowances": ALLOWANCES,
                "inputs": {f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in sorted(INPUTS.glob("*.js"))},
                "arms": {arm: {"commit": text("git", "rev-parse", "HEAD", cwd=trees[arm]), "clean": not text("git", "status", "--porcelain", cwd=trees[arm]),
                               "binaries": {f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in sorted(folder[arm].glob("*.dll"))}} for arm in ARMS}}
    if not all(arm["clean"] for arm in manifest["arms"].values()):
        raise SystemExit("an arm's checkout is not clean")
    (out / "manifest.json").write_text(json.dumps(manifest, indent=1) + "\n", encoding="utf-8")
    os.chmod(out / "manifest.json", stat.S_IREAD | stat.S_IRGRP | stat.S_IROTH)

    def one(arm, form, program):
        command = ["dotnet", str(folder[arm] / (ROOT + ".dll")), *ALLOWANCES, *FORMS[form], program + ".js"]
        started = time.perf_counter_ns()
        done = subprocess.run(command, cwd=INPUTS, capture_output=True, text=True, check=False)
        took = (time.perf_counter_ns() - started) / 1e6
        lines = [line for line in (done.stdout + done.stderr).splitlines() if line]
        runtime = next((line for line in lines if line.startswith("runtime-identifier=")), "none")
        answer = " ".join(line for line in lines if line != runtime) + ("" if done.returncode == 0 else f" exit {done.returncode}")
        return took, answer, runtime

    def condition(name):
        with open(out / f"condition-{name}.tsv", "w", encoding="utf-8", newline="") as handle:
            for workload in WORKLOADS:
                for form in FORMS:
                    for arm in ARMS:
                        handle.write(f"{workload}\t{form}\t{arm}\t{one(arm, form, workload)[1]}\n")

    load = [os.getloadavg()] if hasattr(os, "getloadavg") else []
    condition("before")
    with open(out / "times.tsv", "w", encoding="utf-8", newline="") as handle:
        handle.write(HEAD)
        for repetition in range(options.warmup + options.repetitions):
            for workload in WORKLOADS:
                for form in FORMS:
                    for arm in ARMS:
                        for program in (workload, workload + ".control"):
                            took, answer, runtime = one(arm, form, program)
                            kept = "yes" if repetition >= options.warmup else "no"
                            handle.write(f"{repetition + 1}\t{kept}\t{workload}\t{form}\t{arm}\t{program}\t{took:.3f}\t{answer}\t{runtime}\n")
            handle.flush()
    condition("after")
    load += [os.getloadavg()] if hasattr(os, "getloadavg") else []
    (out / "load.txt").write_text(f"before and after {load}\n", encoding="utf-8")
    return read(argparse.Namespace(out=options.out))


def read(options):
    out = pathlib.Path(options.out)
    rows = [line.split("\t") for line in (out / "times.tsv").read_text(encoding="utf-8").splitlines()[1:]]
    problems = []
    base = {}
    for name in ("before", "after"):
        for line in (out / f"condition-{name}.tsv").read_text(encoding="utf-8").splitlines():
            workload, form, arm, answer = line.split("\t")
            if name == "before" and arm == "B":
                base[workload, form] = answer
            if answer != base[workload, form]:
                problems.append(f"condition {name}: {workload} {form} {arm} answers {answer!r}, the base {base[workload, form]!r}")
    problems += [f"a timed answer differs: {row[:6]} {row[7]}" for row in rows if row[5] == row[2] and row[7] != base[row[2], row[3]]]
    runtimes = {row[8] for row in rows}
    if len(runtimes) != 1 or "none" in runtimes:
        problems.append(f"{len(runtimes)} effective-configuration lines")
    times = {}
    for row in rows:
        if row[1] == "yes":
            times.setdefault((row[2], row[3], row[4], row[5] != row[2]), []).append(float(row[6]))
    lines = ["workload\tform\tQ(B)\tQ(A)\tQ(A-again)\tN\tD\treading\tE(B)\tE(A)"]
    over = 0
    for workload in WORKLOADS:
        for form in FORMS:
            q = {arm: statistics.median(times[workload, form, arm, False]) for arm in ARMS}
            c = {arm: statistics.median(times[workload, form, arm, True]) for arm in ARMS}
            noise, moved = abs(q["A"] - q["A-again"]), q["A"] - q["B"]
            reading = "below resolution" if abs(moved) <= noise else ("slower" if moved > 0 else "faster")
            over += moved > noise
            lines.append("\t".join([workload, form] + [f"{x:.1f}" for x in (q["B"], q["A"], q["A-again"], noise, moved)] + [reading]
                                   + [f"{q[arm] - c[arm]:.1f}" for arm in ("B", "A")]))
    met = not problems and not over
    lines += ["# milliseconds, medians over the retained repetitions"] + ["# " + problem for problem in problems]
    lines.append(f"# conditions {'pass' if not problems else 'FAIL'}; {over} of {len(WORKLOADS) * len(FORMS)} workloads and forms slower beyond the noise floor: part E {'MET' if met else 'NOT MET'}")
    (out / "reading.tsv").write_text("\n".join(lines) + "\n", encoding="utf-8", newline="")
    print("\n".join(lines))
    return 0 if met else 1


def main():
    parser = argparse.ArgumentParser()
    commands = parser.add_subparsers(required=True)
    command = commands.add_parser("run")
    command.set_defaults(action=run)
    for word in ("base", "after", "out"):
        command.add_argument(word)
    command.add_argument("--repetitions", type=int, default=7)
    command.add_argument("--warmup", type=int, default=3)
    command = commands.add_parser("read")
    command.set_defaults(action=read)
    command.add_argument("out")
    options = parser.parse_args()
    return options.action(options)


if __name__ == "__main__":
    raise SystemExit(main())
