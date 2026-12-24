#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
#
# Bundle sjl-11-001, part D: takes, compares and controls the adversarial corpus's runs.
# Committed before the base run is taken, as the rule's part D asks.
#
#   adversarial.py run <broiler-js executable or dll> <inputs/adversarial> <out dir> [--jobs N] [--ids M01,M02]
#       Each case of manifest.tsv in both forms, one process each. For each process: <id>.<form>.out,
#       .err and .exit, and one row of report.tsv.
#   adversarial.py compare <inputs/adversarial> <base report.tsv> <after report.tsv> [--out table.tsv]
#       Exit 0 when part D's MET line holds for the corpus, 1 when it does not, 2 for unreadable input.
#       The rule's MET line also needs both controls, which are read from their own outputs.
#   adversarial.py declared <inputs/adversarial> <report.tsv>
#       The report against the declared outcomes alone (controls K1 and K2). Exit 1 when a case differs.
#   adversarial.py k2 <inputs/adversarial> <after report.tsv> <out report.tsv>
#       Control K2's altered copy: the first case of each of K, A, L and W completes with null, and the
#       first case declared to complete gives another answer, in both forms.

import argparse
import concurrent.futures
import hashlib
import os
import pathlib
import re
import subprocess
import sys

FORMS = ("bytecode", "native")
BACKEND = "x86-64-win64" if os.name == "nt" else "x86-64-sysv"
WALL_MS = 1_800_000
CEILING = "the invocation answered ProfileFault/AllowanceExhausted and carried no payload"
SETTLE = re.compile(r"the program did not settle within its allowance: (\S+) on (\S+)\Z")
FIELDS = ("id", "form", "exit", "verdict", "answer", "detail")


def stop(message):
    print("# " + message, file=sys.stderr)
    raise SystemExit(2)


def cases(inputs):
    lines = [line for line in (pathlib.Path(inputs) / "manifest.tsv").read_text(encoding="utf-8").splitlines()
             if line and not line.startswith("#")]
    rows = [dict(zip(lines[0].split("\t"), line.split("\t"))) for line in lines[1:]]
    for row in rows:
        data = (pathlib.Path(inputs) / row["program"]).read_bytes()
        if hashlib.sha256(data).hexdigest() != row["program-sha256"]:
            stop(row["program"] + " is not the program the manifest names")
    return rows


def verdict(code, out, err, program):
    """The rule's reading: (verdict, answer, detail)."""
    prefix = "broiler-js: " + program.replace("\\", "/") + ": "
    if code == 0:
        return ("completed", out.rstrip("\r\n"), "") if not err else ("abnormal", "", "exit 0 with standard error")
    lines = err.rstrip("\r\n").split("\n")
    if len(lines) != 1 or not lines[0].startswith(prefix):
        return "abnormal", "", "no line of the rule's form"
    detail = lines[0].rstrip("\r")[len(prefix):]
    settled = SETTLE.match(detail)
    if code == 5 and settled:
        # Fuel is read only from the exact reason the rule gives; another reason on fuel keeps its own name.
        if settled.group(2) == "Fuel" and settled.group(1) != "AllowanceExhausted":
            return "exhausted:Fuel(" + settled.group(1) + ")", "", detail
        return "exhausted:" + settled.group(2), "", detail
    if code == 7 and detail == CEILING:
        return "ceiling", "", detail
    if code == 1 and detail.startswith("uncaught "):
        return "uncaught " + detail[len("uncaught "):].split(":")[0], "", detail
    return "abnormal", "", detail


def run(options):
    rows = cases(options.inputs)
    if options.ids:
        wanted = options.ids.split(",")
        rows = [row for row in rows if row["id"] in wanted]
        if len(rows) != len(wanted):
            stop("--ids names a case the manifest does not hold")
    out = pathlib.Path(options.out)
    if out.exists() and any(out.iterdir()):
        stop(f"{out} is not empty")
    out.mkdir(parents=True, exist_ok=True)
    binary = str(pathlib.Path(options.binary).resolve())
    host = ["dotnet", binary] if binary.endswith(".dll") else [binary]

    def one(row, form):
        program = row["program"]
        command = host + ["--fuel", row["fuel"], "--wall", str(WALL_MS)]
        command += ["--native", BACKEND] if form == "native" else []
        done = subprocess.run(command + [program], cwd=options.inputs, capture_output=True, check=False)
        for suffix, data in (("out", done.stdout), ("err", done.stderr), ("exit", f"{done.returncode}\n".encode())):
            (out / f"{row['id']}.{form}.{suffix}").write_bytes(data)
        read = verdict(done.returncode, done.stdout.decode("utf-8", "replace"), done.stderr.decode("utf-8", "replace"), program)
        return [row["id"], form, str(done.returncode)] + [re.sub(r"[\t\r\n]", " ", cell) for cell in read]

    with concurrent.futures.ThreadPoolExecutor(options.jobs) as pool:
        results = list(pool.map(lambda pair: one(*pair), [(row, form) for row in rows for form in FORMS]))
    write(out / "report.tsv", results)
    print(f"{len(results)} processes; {out / 'report.tsv'}")
    return 0


def write(path, rows):
    with open(path, "w", encoding="utf-8", newline="") as handle:
        handle.write("\t".join(FIELDS) + "\n" + "".join("\t".join(row) + "\n" for row in rows))


def read(path):
    with open(path, encoding="utf-8", newline="") as handle:
        lines = [line.rstrip("\n").split("\t") for line in handle]
    if len(lines) < 2 or tuple(lines[0]) != FIELDS or any(len(line) != len(FIELDS) for line in lines):
        stop(f"{path} is no report of this script")
    rows = [dict(zip(FIELDS, line)) for line in lines[1:]]
    table = {(row["id"], row["form"]): row for row in rows}
    if len(table) != len(rows):
        stop(f"{path} names a case twice")
    return table


def as_declared(case, row):
    """Whether a row gives the case's declared outcome."""
    declared = case["declared-outcome"]
    if declared == "exhausted":
        return row["verdict"] in ("exhausted:Fuel", "ceiling")
    if declared == "uncaught SyntaxError":
        return row["verdict"] == declared
    if declared.startswith("completed "):
        return row["verdict"] == "completed" and row["answer"] == declared[len("completed "):]
    stop(f"{case['id']} declares {declared!r}")


def names_twice(inputs, case):
    """Whether an O case's pattern declares one group name in two alternatives."""
    text = (pathlib.Path(inputs) / case["program"]).read_text(encoding="utf-8")
    pattern = re.search(r'^var pattern = "((?:[^"\\]|\\.)*)";', text, re.M)
    names = re.findall(r"\(\?<([^=!>][^>]*)>", pattern.group(1)) if pattern else []
    return case["class"] == "O" and len(names) != len(set(names))


def shown(row):
    return row["verdict"] + (" " + row["answer"] if row["verdict"] == "completed" else "")


def compare(options):
    rows, base, after = cases(options.inputs), read(options.base), read(options.after)
    table, bad = [], 0
    for case in rows:
        for form in FORMS:
            key = (case["id"], form)
            if key not in base or key not in after:
                table.append([*key, case["class"], case["declared-outcome"], "absent", "absent", "NOT MET: no row"])
                bad += 1
                continue
            before, now = base[key], after[key]
            same = (before["verdict"], before["answer"]) == (now["verdict"], now["answer"])
            if not as_declared(case, now):
                reading = "NOT MET: after is not the declared outcome"
            elif same:
                reading = "same"
            elif names_twice(options.inputs, case) and before["verdict"] == "uncaught SyntaxError":
                reading = "C1 (D)"
            elif case["declared-outcome"] == "exhausted" and as_declared(case, before):
                reading = "C2"
            else:
                reading = "NOT MET: moved outside C1 and C2"
            bad += reading.startswith("NOT MET")
            table.append([*key, case["class"], case["declared-outcome"], shown(before), shown(now), reading])
    text = "id\tform\tclass\tdeclared\tbase\tafter\treading\n" + "".join("\t".join(row) + "\n" for row in table)
    if options.out:
        pathlib.Path(options.out).write_text(text, encoding="utf-8", newline="")
    for row in table:
        if row[-1] != "same":
            print("\t".join(cell if len(cell) <= 60 else cell[:57] + "..." for cell in row))
    print(f"# {len(table)} rows, {sum(row[-1] == 'same' for row in table)} the same, {bad} not met")
    return 1 if bad else 0


def declared_only(options):
    rows, report = {case["id"]: case for case in cases(options.inputs)}, read(options.report)
    bad = [(key, row) for key, row in report.items() if not as_declared(rows[key[0]], row)]
    for key, row in bad:
        print(f"DIFFERS\t{key[0]}\t{key[1]}\tdeclared {rows[key[0]]['declared-outcome'][:60]}\tgives {shown(row)[:80]}")
    print(f"# {len(report)} rows, {len(bad)} differ from their declared outcome")
    return 1 if bad else 0


def k2(options):
    rows, report = cases(options.inputs), read(options.report)
    changed = [next(case["id"] for case in rows if case["class"] == name) for name in "KALW"]
    other = next(case["id"] for case in rows if case["declared-outcome"].startswith("completed "))
    for form in FORMS:
        for name in changed:
            report[name, form].update(exit="0", verdict="completed", answer="null", detail="")
        report[other, form].update(answer=report[other, form]["answer"] + " altered")
    write(options.out, [[row[field] for field in FIELDS] for row in report.values()])
    print("altered: " + ", ".join(changed + [other]) + ", in both forms")
    return 0


def main():
    parser = argparse.ArgumentParser()
    commands = parser.add_subparsers(required=True)
    for name, action, words in (("run", run, ("binary", "inputs", "out")), ("compare", compare, ("inputs", "base", "after")),
                                ("declared", declared_only, ("inputs", "report")), ("k2", k2, ("inputs", "report", "out"))):
        command = commands.add_parser(name)
        command.set_defaults(action=action)
        for word in words:
            command.add_argument(word)
        if name == "run":
            command.add_argument("--jobs", type=int, default=1)
            command.add_argument("--ids")
        if name == "compare":
            command.add_argument("--out")
    options = parser.parse_args()
    return options.action(options)


if __name__ == "__main__":
    raise SystemExit(main())
