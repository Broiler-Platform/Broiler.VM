#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
"""Run everything that executes the machine-code form of universal bytecode on this machine, and fail on any difference.

ONE SCRIPT FOR A WORKSTATION AND A LANE, so that what the hosted Windows machine runs is what anybody can. It runs
the emitted code of THIS machine's processor and calling convention and of no other: a Linux run says nothing about Windows.

  fixture      the fixture composition's checks: emission, damaged bytes, fuel at every ceiling, counts, primitives,
               random programs
  wasm         the WebAssembly harness's own lanes, in the native form
  wasm-spec    the pinned WebAssembly suite in both forms, whose verdicts have to be the same line for line
  cli          the command line's acceptance rows, with `--native` before each that names no form of its own
  programs     JavaScript programs made at random, in both forms: what they print, how many instructions they execute, the
               fuel they have used at every line they print and in the end, and what they have printed when stopped on
               less; and each once more under that stress (eng/check-native-programs.py)
  test262      a selection of the pinned JavaScript suite in both forms, whose verdicts have to be the same, and once more in the native
               form with the instance's memory collected wherever it may be and what it gives back written over

Every project is built already, by `dotnet build Broiler.VM.slnx -c Release`; nothing here builds one.
"""

import argparse
import glob
import os
import re
import subprocess
import sys
import tarfile
import tempfile
import time

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
STEPS = ("fixture", "wasm", "wasm-spec", "cli", "programs", "test262")

# The forms the suite is run in: the bytecode form, whose verdicts the others are held to, first.
FORMS = ("ubc", "ubc-native", "ubc-native-stress")

# Run only when named: the whole suite in every form is more than an hour.
ALONE = ("test262-whole",)

# WHAT OF THE SUITE IS RUN IN BOTH FORMS. A selection, chosen for what leaves the loop and comes back to it:
# exceptions, suspension, callbacks out of the library, code loaded at run time and modules. A whole run is a
# bundle's and not this script's.
SUBTREES = (
    "test/language/statements/class", "test/language/statements/for-of", "test/language/statements/try",
    "test/language/statements/generators", "test/language/statements/async-generator", "test/language/eval-code",
    "test/language/module-code", "test/built-ins/Promise", "test/built-ins/Array", "test/built-ins/Function",
)


def built(name):
    """The build output of one composition root."""
    path = os.path.join(ROOT, "src", "compositions", name, "bin", "Release", "net10.0", name + ".dll")

    if not os.path.isfile(path):
        raise SystemExit(f"no {name} at {path}: build Broiler.VM.slnx in Release first")

    return path


def run(command, show):
    """Runs a command, prints the lines `show` picks and answers its exit code and its output."""
    # Whatever the machine's code page is, the scripts run here write and read UTF-8.
    done = subprocess.run(
        command, cwd=ROOT, capture_output=True, text=True, encoding="utf-8", errors="replace", env={**os.environ, "PYTHONUTF8": "1"})
    output = (done.stdout or "") + (done.stderr or "")

    for line in output.splitlines():
        if show(line):
            print("  " + line[:400])

    return done.returncode, output


def interesting(line):
    return line.startswith(("FAIL", "SKIP", "# instructions", "# form", "broiler-", "ok   native-")) or "FAILED" in line


def fixture():
    code, output = run(["dotnet", built("Broiler.VM.Composition.Ubc.Fixture"), "--verbose"], interesting)

    # The checks that execute emitted code are skipped by name on another processor, and a skip is not a pass here.
    return code == 0 and "ok   native-counts" in output


def wasm():
    code, output = run(
        ["dotnet", built("Broiler.VM.Composition.WebAssembly.Harness"), "--native", "--count",
         "--corpus", os.path.join("src", "tests", "wasm", "corpus")], interesting)
    return code == 0 and "# form " in output and "emitted=0 " not in output and "dispatched=0" in output


def wasm_spec():
    pins = os.path.join(ROOT, "src", "tests", "wasm", "spec")
    verdicts = {}
    counted = {}

    with tempfile.TemporaryDirectory(prefix="broiler-wasm-spec-") as scratch:
        with tarfile.open(glob.glob(os.path.join(pins, "*.tar.gz"))[0]) as archive:
            archive.extractall(scratch, filter="data")

        for form in ([], ["--native"]):
            written = os.path.join(scratch, "verdicts" + "".join(form) + ".txt")
            code, output = run(
                ["dotnet", built("Broiler.VM.Composition.WebAssembly.Harness"), *form, "--count",
                 "--spec", os.path.join(scratch, "test", "core"), "--expect", os.path.join(pins, "wasm-spec.pin"),
                 "--write-verdicts", written], lambda line: line.startswith(("# instructions", "# form")))

            # The suite has commands this profile does not pass, so the exit code is not the question; the
            # verdicts are, and a run that wrote none has answered nothing.
            if not os.path.isfile(written):
                print(f"  exit {code} and no verdicts written: {output[:2000]}")
                return False

            numbers = re.search(r"^# instructions emitted=(\d+) routine=(\d+) dispatched=(\d+)", output, re.MULTILINE)
            counted["native" if form else "bytecode"] = sum(int(number) for number in numbers.groups())
            dispatched = int(numbers.group(3))

            with open(written, encoding="utf-8") as file:
                verdicts["native" if form else "bytecode"] = file.read().splitlines()

    differing = [pair for pair in zip(verdicts["bytecode"], verdicts["native"]) if pair[0] != pair[1]]
    print(f"  {len(verdicts['native'])} verdicts, {len(differing)} differ between the forms")

    for one, two in differing[:10]:
        print(f"  bytecode: {one}\n  native:   {two}")

    print(f"  {counted['bytecode']} instructions in the bytecode form, {counted['native']} in the native one")
    print(f"  {dispatched} of the native form's were dispatched")
    return dispatched == 0 and not differing and counted["native"] == counted["bytecode"] and len(verdicts["native"]) == len(verdicts["bytecode"]) != 0


def cli():
    code, _ = run(
        [sys.executable, os.path.join("eng", "run-cli-acceptance.py"), "--with=--native", "--jobs", "2"],
        lambda line: line.startswith(("FAIL", "#", "       ")))
    return code == 0


def programs():
    code, _ = run(
        [sys.executable, os.path.join("eng", "check-native-programs.py"), "--programs", "240", "--fuel-every", "6", "--jobs", "4"],
        lambda line: line.startswith(("seed", "differs", "the programs")) or line.endswith(("between the forms", "leave it")))
    return code == 0


# What a run said of each variant, by form, for the ones that turn out to differ: the machine it differed on may be gone when somebody asks.
REASONS = {}


def verdicts_of(suite, form, out, wall, trees):
    """Runs the suite, or some of it, in one form: a row for each variant, with its verdict and what ended it, or None."""
    code, output = run(
        [sys.executable, os.path.join("eng", "run-test262.py"), "--suite", suite,
         "--form", form, "--wall", str(wall), "--jobs", str(os.cpu_count() or 2), "--out", out,
         *[word for tree in trees for word in ("--dir", tree)]], lambda line: False)
    report = os.path.join(out, "test262.report")

    if not os.path.isfile(report):
        print(f"  exit {code} and no report: {output[-2000:]}")
        return None

    with open(report, encoding="utf-8") as file:
        lines = file.read().splitlines()

    # THE FORM ROW IS ASSERTED: a run that had quietly used the other form would compare clean.
    if not any(line.startswith(f"form|{form}|") for line in lines):
        print(f"  the report does not say form|{form}")
        return None

    print("  " + next(line for line in lines if line.startswith("total|")))
    rows = [line.split("|") for line in lines if line.startswith("result|")]
    REASONS.update({(form, row[1], row[2]): " ".join("|".join(row[4:]).split())[:300] for row in rows})
    return {(row[1], row[2]): (row[3], row[5] if row[3] == "Exhausted" else "") for row in rows}


def test262(whole=False):
    pins = os.path.join(ROOT, "src", "tests", "conformance", "pins")
    verdicts = {}

    with tempfile.TemporaryDirectory(prefix="broiler-test262-") as scratch, \
            tempfile.TemporaryDirectory(prefix="broiler-verdicts-") as results:
        with tarfile.open(glob.glob(os.path.join(pins, "test262-*.tar.gz"))[0]) as archive:
            archive.extractall(scratch, filter="data")

        # The whole archive, because the driver holds the checkout to its pin before it runs any of it.
        suite = next(os.path.join(scratch, name) for name in os.listdir(scratch))

        for form in FORMS:
            verdicts[form] = verdicts_of(suite, form, os.path.join(results, form), 60000, () if whole else SUBTREES)

            if verdicts[form] is None:
                return False

        def differing():
            return sorted({key for form in FORMS[1:] for key in verdicts[FORMS[0]].keys() | verdicts[form].keys()
                           if verdicts[FORMS[0]].get(key) != verdicts[form].get(key)})

        # THE CLOCK DOES NOT JUDGE. A variant it ended in one form and not in another says how busy the machine was, or how much there was to
        # collect, so its folder is taken again in every form with an hour, and the file's answers there are the ones compared.
        clocked = sorted({key[0] for key in differing()
                          if any(verdicts[form].get(key) == ("Exhausted", "WallClock") for form in verdicts)})

        if clocked:
            print(f"  the clock ended {', '.join(clocked[:5])} in one form alone; taken again with an hour each")

            for form in verdicts:
                again = verdicts_of(suite, form, os.path.join(results, form + "-again"), 3600000,
                                    sorted({name.rpartition("/")[0] for name in clocked}))

                if again is None:
                    return False

                verdicts[form].update({key: verdict for key, verdict in again.items() if key[0] in clocked})

    left = differing()
    print(f"  {len(verdicts['ubc'])} variants, {len(left)} differ between the forms")

    for key in left[:20]:
        print(f"  {'|'.join(key)}: " + ", ".join(f"{' '.join(verdicts[form].get(key, ('missing',)))} as {form}" for form in FORMS))

        for form in FORMS:
            if verdicts[form].get(key) != verdicts["ubc"].get(key):
                print(f"    {form} said: {REASONS.get((form, *key), 'nothing')}")

    return not left and len(verdicts["ubc"]) != 0



def test262_whole():
    return test262(whole=True)


def main():
    sys.stdout.reconfigure(errors="replace")
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("steps", nargs="*", metavar="step", help="which of " + ", ".join(STEPS + ALONE) + " to run; all but the last when none is named")
    arguments = parser.parse_args()
    chosen = arguments.steps or list(STEPS)
    unknown = [step for step in chosen if step not in STEPS + ALONE]

    if unknown:
        raise SystemExit("no step is called " + ", ".join(unknown))

    failed = []

    for step in chosen:
        print(f"== {step}", flush=True)
        began = time.time()
        passed = globals()[step.replace("-", "_")]()
        print(f"== {step} {'passed' if passed else 'FAILED'} in {time.time() - began:.0f}s", flush=True)

        if not passed:
            failed.append(step)

    if failed:
        print("the native form FAILED: " + ", ".join(failed))
        return 1

    print("the native form answered every check run")
    return 0


if __name__ == "__main__":
    sys.exit(main())
