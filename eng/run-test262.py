#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
#
# TAKE A WHOLE RUN OF THE PINNED TEST262 SUITE, UNDER ONE NAMED MANIFEST, AND RETAIN EVERYTHING IT
# DID.
#
# The workload roadmap's JSW-10 asks for a whole-suite run per manifest, retained under the evidence
# ledger's section 4 contract, with the four verdicts reported and every `unsupported` family named -
# and the run reports a fifth, because a variant that spent an allowance is neither a pass, a
# failure, a construct outside the manifest nor a skip, and folding it into any of the four would
# hide the one outcome a reader can fix by raising a number. A whole run of the pinned checkout is
# tens of thousands of files and one process will not finish it in a useful time, so a whole run is
# `n` processes and a merge. This script is that command line.
#
#   * it CHECKS the checkout against `src/tests/conformance/pins/test262.pin` before it starts a
#     single process, the way `run-octane.py` checks an archive against its own pin, so a run is
#     against the revision the repository decided rather than against whatever is on the disk;
#   * it passes `--expect` to every shard as well, so that no shard's report can name a revision the
#     shard did not itself read - a report that certified its own input would be the thing the
#     retained pin exists to replace;
#   * it fans the shards out across processes and merges the shard reports into one whole-run report;
#   * and it retains every line of every shard, failures included, rather than the passing half.
#
# IT PUBLISHES NO FIGURE OF ITS OWN. Every number printed at the end is the merged report's, produced
# by the harness and read back off the merge; this script adds no total, computes no rate, and
# compares nothing against a baseline or an earlier run. Roadmap section 17 governs any figure that
# is ever retained, and the ratchet is `--floor`'s and not this script's.
#
# THE OUTPUT FORM IS THE HARNESS'S TO CHECK AND NOT THIS SCRIPT'S. `--form native` compiles every
# variant to emitted machine code beside its bytecode. A native run with no `--manifest` is taken
# under the wide manifest, exactly as a bytecode run is: every unit is emitted in the baseline form,
# each block of instructions one call into the interpreter's own dispatch, and the suite's harness
# prelude is loaded. Naming the numeric manifest takes the run under that manifest's computing form
# instead, with no prelude; naming the slice manifest is refused by every shard before it scores
# anything, because that manifest has no native form. `--backend` defaults, in the harness, to the
# calling convention this process arms. Two forms are two runs: the shard reports say which form
# they were, the merge refuses shards that disagree, and eng/compare-test262-forms.py is what holds
# a native run's per-variant verdicts to a bytecode run's.
#
# `--form value` compiles every variant to the wide manifest's value form (JSD-0035) instead: every
# instruction one helper call over NaN-boxed words in a pinned slab, the control flow between them
# emitted. `--form value-stress` is the same form with the instance's handle table compacting at every
# helper call, which is how a rooting mistake becomes a failing variant rather than a rare wrong answer.
# `--form value-flat` is the value form with every binding classed non-resident, the control run stage
# JSV-2's residency analysis is held to. All three are admitted under the wide manifest alone, and each
# is a run of its own to compare with bytecode.
#
# THE ALLOWANCES, AND WHY THEY ARE SMALL HERE. A variant gets a fuel ceiling and a wall-clock
# ceiling, and both are allowances this script states rather than measurements it took. Fuel is the
# one meant to decide: it is charged per instruction, so the same test decides the same way on a busy
# machine and on an idle one, which is the property a retained run needs. The wall clock is the
# backstop for a variant that stalls without spending fuel.
#
# Both are far smaller than the mode's own defaults, and the mode's are right for what they are for:
# somebody pointing the harness at ONE test wants the answer rather than the ceiling. Over fifty
# thousand files neither is affordable - a minute a variant, and a fuel ceiling whose exhaustion
# takes over a minute to reach, is what turns a subtree into half an hour - so the figures here are
# chosen together: the fuel ceiling is sized to be reached at about the same point as the five-second
# wall clock, so that the DETERMINISTIC ceiling is normally the one that bites and the wall clock
# only catches what fuel cannot see. A conformance test that has not answered in seconds is not a
# test this engine is about to pass by waiting.
#
# AND A VARIANT THAT MEETS EITHER CEILING IS AN EXHAUSTION, WHICH IS ITS OWN VERDICT IN ITS OWN
# COLUMN. It is never folded into the failures: an absence, a refusal, a failure and a ceiling are
# four different answers, and a failed column that silently carried "we did not wait long enough" is
# a column nobody can act on. The merged report names every exhausted variant and the dimension it
# spent, so raising a ceiling later is a decision a reader takes on the transcript rather than a
# number that vanished into "fail".
#
# THE EXIT CODE IS THE MERGE'S WHERE NOTHING WORSE HAPPENED, so it says what the harness said: 0
# where nothing failed, 1 where cases failed or the merged run was misconfigured. A whole run of this
# suite fails cases today, so 1 is the ordinary outcome and not a reason to discard the transcript.
# Three codes outrank it, worst first, because each says something the totals cannot:
#
#     2   a shard reported the harness's own defect code, so nothing was merged. A shard that could
#         not measure has totals nobody may add, and this script stops before the merge.
#     3   the merged run may not be retained: it read no pinned suite, or its five verdicts do not
#         account for its variants. See the retention paragraph below.
#     4   the merged run crossed the floor it was held to.
#
# WHAT MAY BE RETAINED, AND WHAT ENFORCES IT. A run taken without `--expect` reports totals about a
# directory rather than about a revision - the harness raises MissingSuiteRevision and fails the run -
# but a failed run still writes a transcript, and a transcript is what somebody copies into an
# evidence bundle six weeks later. Nothing checked that. Three things do now: the merged report
# carries a `retention` object in its JSON document saying whether it may be cited and why not, the
# floor refuses to be set or compared from a run that object refuses, and this script reads that
# object after the merge and exits 3 rather than leaving a transcript that reads like a whole run.
# A narrowed run - one `--dir`, one shard, a `--limit` - is a different matter: it says `partial` in
# the coverage field a rule reads, this script prints every reason, and it does not raise the exit
# code, because narrowing is what the caller asked for.
#
#   python3 eng/run-test262.py --suite <root> [--binary-directory <dir>] [--manifest <id>]
#                              [--form bytecode|native] [--backend <name>]
#                              [--decline <surface>]... [--jobs <n>] [--shards <n>]
#                              [--fuel <n>] [--wall <ms>] [--out <dir>] [--dir <subtree>]...
#                              [--digest-cache <file>] [--json <file>]
#                              [--floor <file>] [--admit-floor]

import argparse
import concurrent.futures
import hashlib
import json
import os
import pathlib
import subprocess
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
PIN = ROOT / "src/tests/conformance/pins/test262.pin"
DEFAULT_BINARY_DIRECTORY = (
    ROOT / "src/compositions/Broiler.VM.Composition.JavaScript.Conformance/bin/Release/net10.0"
)
BINARY_NAME = "Broiler.VM.Composition.JavaScript.Conformance"

WIDE_MANIFEST = "broiler.javascript.wide"
NUMERIC_MANIFEST = "broiler.javascript.numeric"

# The instruction allowance one variant gets. Deterministic, so a retained run says the same thing
# twice, and sized to run out at about the same point as the wall clock below rather than a minute
# after it - which is what made the mode's own two-billion default unusable over a whole suite. It is
# still two orders of magnitude above what a test262 file plus the suite's harness prelude spends, so
# a variant that reaches it is one that is not finishing.
DEFAULT_FUEL = 100_000_000

# The wall-clock backstop, in milliseconds. See the header: this is the figure that makes a whole run
# takeable, and it is stated rather than inherited.
DEFAULT_WALL = 5_000


def pinned():
    """The retained pin's fields, or a failure. The authority is here and not in the checkout."""
    if not PIN.exists():
        raise SystemExit(f"# no pin at {PIN}")

    fields = {}

    for line in PIN.read_text().splitlines():
        line = line.strip()

        if not line or line.startswith("#"):
            continue

        key, _, value = line.partition(" ")
        fields[key] = value.strip()

    for required in ("suite", "upstream", "revision", "content-sha256", "files"):
        if required not in fields:
            raise SystemExit(f"# {PIN} declares no `{required}`")

    return fields


def identify(suite, fields):
    """Refuses a checkout that is not the pinned revision. A disagreement is refused, never fixed.

    Answers the digest and, beside it, what every file WAS when it was read: its length, its
    modification time in whole seconds, and the hash of its bytes. Those three are what `cache()`
    writes; this function reads every byte of every file to get the third of them, every time, and
    `cache()` records why that reading is not the one an opt-in cache replaces.
    """
    rows = []

    for path in sorted(suite.rglob("*")):
        if not path.is_file():
            continue

        # The suite's own `suite.pin`, if somebody generated one inside the checkout, is not part of
        # what the retained pin is over: a digest that included it would be a function of itself.
        relative = path.relative_to(suite).as_posix()

        if relative == "suite.pin":
            continue

        stat = path.stat()
        rows.append(
            (relative, hashlib.sha256(path.read_bytes()).hexdigest(), stat.st_size, int(stat.st_mtime))
        )

    content = hashlib.sha256()

    for relative, digest, _, _ in sorted(rows):
        content.update(f"{relative}\n{digest}\n".encode())

    observed = content.hexdigest()
    declared = fields["content-sha256"]

    if len(rows) != int(fields["files"]):
        raise SystemExit(
            f"# the checkout holds {len(rows)} files and the pin says {fields['files']}: "
            f"this is not {fields['upstream']} at {fields['revision']}"
        )

    if observed != declared:
        raise SystemExit(
            f"# the checkout's contents do not hash to what the pin says\n"
            f"#   pin      {declared}\n#   checkout {observed}"
        )

    return observed, rows


def cache(path, digest, rows):
    """Writes what this run read, so its own shards need not read it again.

    WHY THE VERIFICATION ABOVE IS NOT SKIPPED, AND WHY NO OPTION HERE WILL EVER SKIP IT. Every shard
    is handed `--expect` and re-verifies the checkout, for the reason the harness records beside that
    check: a shard that reported a revision it had not read would be certifying its own input. That
    is right and it is expensive - the pinned checkout is 56,560 files and 232 megabytes, so a
    twelve-shard run reads and hashes the tree thirteen times, and twelve of the thirteen readings
    answer a question the first one answered minutes earlier on the same disk.

    This file is those twelve readings, taken once. What it holds per file is a length, a
    modification time and a hash, and the first two are NOT evidence about the third: both are
    writable by anyone who can write the file, an edit that preserves them is a line of script, and a
    filesystem reporting whole seconds cannot see a change made inside the same second. So the cache
    is not a cheaper verification and this script never offers one. `identify()` above reads every
    byte of every file, computes the digest and compares it against the retained pin BEFORE this is
    written, and the digest it verified is written into the file: a shard handed a cache naming any
    other digest ignores it whole and reads the checkout itself. What the cache buys is one full
    reading per RUN instead of one per SHARD, and the run that writes it is the run that took the
    reading.
    """
    lines = [
        "# broiler-js-conformance suite digest cache 1",
        "# Written by eng/run-test262.py after it read every byte of the checkout and matched the",
        "# retained pin. The length and modification time below are a CACHE KEY and not evidence:",
        "# a shard that finds either changed reads the file itself, and a shard whose pin names a",
        "# different content digest from the one below ignores this file whole.",
        f"# content-sha256 {digest}",
        f"# files {len(rows)}",
    ]

    for relative, sha, size, modified in sorted(rows):
        lines.append(f"{size} {modified} {sha} {relative}")

    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text("\n".join(lines) + "\n", encoding="utf-8", newline="\n")
    return path


def shard(binary, suite, arguments, index, count, reports, logs):
    """One shard, one process. Its whole transcript is retained whatever it exited with."""
    report = reports / f"shard-{index:04d}.report"
    command = [
        str(binary),
        "--test262", str(suite),
        "--manifest", arguments.manifest,
        "--shard", f"{index}/{count}",
        "--expect", str(PIN),
        "--report", str(report),
        "--fuel", str(arguments.fuel),
        "--wall", str(arguments.wall),
        "--form", arguments.form,
    ]

    if arguments.backend:
        command += ["--backend", arguments.backend]

    for surface in arguments.decline:
        command += ["--decline", surface]

    for subtree in arguments.dir:
        command += ["--dir", subtree]

    if arguments.digest_cache:
        command += ["--digest-cache", str(arguments.digest_cache)]

    # The harness writes UTF-8 wherever it runs. Python would read it by the machine's code page, which on Windows has no
    # character for some of the bytes: the first whole run there ended on one.
    done = subprocess.run(command, cwd=str(ROOT), capture_output=True, text=True, encoding="utf-8", errors="replace")
    transcript = logs / f"shard-{index:04d}.log"
    transcript.write_text(done.stdout + done.stderr, encoding="utf-8")
    return index, done.returncode, transcript


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--suite", required=True, help="an unpacked checkout of the pinned suite")
    parser.add_argument("--binary-directory", default=str(DEFAULT_BINARY_DIRECTORY))
    parser.add_argument(
        "--manifest", default=None,
        help=f"defaults to {WIDE_MANIFEST} in either form; a native run may name {NUMERIC_MANIFEST}")
    parser.add_argument("--form", choices=("bytecode", "native", "value", "value-stress", "value-flat", "ubc", "ubc-native", "ubc-native-stress"), default="bytecode")
    parser.add_argument(
        "--backend", default=None, help="a native run's backend; the harness defaults it to the host's")
    parser.add_argument("--decline", action="append", default=[])
    parser.add_argument("--dir", action="append", default=[], help="a subtree; a run naming one is partial")
    parser.add_argument("--fuel", type=int, default=DEFAULT_FUEL)
    parser.add_argument("--wall", type=int, default=DEFAULT_WALL)

    # THE MACHINE'S PROCESSORS LESS TWO, so a run of several hours leaves the machine usable and
    # leaves the harness's own processes somewhere to run. It is a default and not a policy.
    parser.add_argument("--jobs", type=int, default=max(1, (os.cpu_count() or 3) - 2))

    # MORE SHARDS THAN JOBS ON PURPOSE. The partition is a hash of the path, so the shards are of
    # similar SIZE and not of similar COST - one shard holding a handful of variants that sit against
    # the wall clock finishes long after its siblings. Cutting finer than the pool is wide lets the
    # pool refill instead of idling, and costs one extra suite verification per shard.
    parser.add_argument("--shards", type=int, default=0)
    parser.add_argument("--out", default=None, help="where the transcript is retained")

    # OPT-IN, because it is a trade and not a free win: it costs a file on disk and it is only worth
    # anything on a run of several shards. See cache() for what it does and does not replace.
    parser.add_argument(
        "--digest-cache",
        default=None,
        help="a file this run writes what it read into, so its own shards need not read it again",
    )

    parser.add_argument(
        "--json", default=None, help="the machine-readable report; defaults to <out>/test262.json")

    parser.add_argument(
        "--floor", default=None, help="a whole-run floor the merged run is held to")

    parser.add_argument(
        "--admit-floor",
        action="store_true",
        help="set or re-base the floor from this run; never passed by a lane",
    )

    arguments = parser.parse_args()

    if arguments.manifest is None:
        arguments.manifest = WIDE_MANIFEST

    if arguments.backend and arguments.form in ("bytecode", "ubc", "ubc-native", "ubc-native-stress"):
        parser.error("--backend names a native backend, and this run's form is bytecode")

    binary = pathlib.Path(arguments.binary_directory) / BINARY_NAME

    # The published image carries a suffix on Windows and not on the other two claimed platforms,
    # and a driver that assumed either would leave one cell of the matrix unable to run at all.
    #
    # THE SUFFIX IS APPENDED AND NOT SUBSTITUTED. `with_suffix` replaces the last dotted segment,
    # and every composition root here is named with dots, so it produced a path no publish makes -
    # the fallback never fired on either Windows cell. `eng/run-cli-acceptance.py` had the shape
    # right from the start, because it builds its candidates from the assembly NAME rather than
    # from a path.
    if not binary.exists() and binary.with_name(binary.name + ".exe").exists():
        binary = binary.with_name(binary.name + ".exe")

    # Both candidates are named when neither is there, for the reason `eng/run-octane.py` records
    # beside the same check: a message naming one path cannot distinguish a missing publish from a
    # driver that looked in the wrong place.
    if not binary.exists():
        raise SystemExit(
            f"# no binary at {binary}\n# and none at {binary.with_name(binary.name + '.exe')}")

    suite = pathlib.Path(arguments.suite).resolve()

    if not (suite / "harness").is_dir():
        raise SystemExit(f"# {suite} has no harness/ directory, so it is not a test262 checkout")

    fields = pinned()
    digest, rows = identify(suite, fields)

    jobs = max(1, arguments.jobs)
    shards = arguments.shards if arguments.shards > 0 else jobs * 4

    out = pathlib.Path(arguments.out) if arguments.out else ROOT / "artifacts/test262"
    reports = out / "shards"
    logs = out / "logs"
    reports.mkdir(parents=True, exist_ok=True)
    logs.mkdir(parents=True, exist_ok=True)

    # AN EARLIER RUN'S SHARDS ARE REMOVED BEFORE THIS ONE STARTS. The merge reads every report in
    # the directory, so a run at a smaller shard count left beside a run at a larger one would be
    # merged into it - and the totals would be a sum over two runs that the coverage check could not
    # see, because every field they must share they do share. Refusing to start would have been the
    # other answer and is worse: it leaves the caller deleting files by hand between attempts.
    stale = sorted(reports.glob("*.report")) + sorted(logs.glob("*.log"))

    for path in stale:
        path.unlink()

    # WRITTEN AFTER THE VERIFICATION AND NEVER INSTEAD OF IT. See cache().
    if arguments.digest_cache:
        arguments.digest_cache = cache(
            pathlib.Path(arguments.digest_cache), digest, rows)

    print(f"# test262 {fields['upstream']} at {fields['revision']}")
    print(f"# {fields['files']} files, content {digest} - the checkout answers to {PIN.name}")

    if arguments.digest_cache:
        print(
            f"# {len(rows)} file digests written to {arguments.digest_cache}; every shard still "
            f"verifies the checkout, and every file whose length or timestamp moved is re-read")
    print(f"# manifest {arguments.manifest}; form {arguments.form}"
          + (f" ({arguments.backend})" if arguments.backend else "")
          + f"; declined {arguments.decline or '(none)'}")
    print(f"# {shards} shards across {jobs} processes, {arguments.fuel} fuel and "
          f"{arguments.wall} ms per variant")
    print(f"# retaining every shard's transcript under {out}"
          + (f", after removing {len(stale)} file(s) an earlier run left there" if stale else ""))

    failed = []

    with concurrent.futures.ThreadPoolExecutor(max_workers=jobs) as pool:
        futures = [
            pool.submit(shard, binary, suite, arguments, index, shards, reports, logs)
            for index in range(shards)
        ]

        for future in concurrent.futures.as_completed(futures):
            index, code, transcript = future.result()
            print(f"--- shard {index} of {shards} exited {code}; {transcript}")

            # EXIT CODE 3 IS THE HARNESS SAYING IT CANNOT MEASURE, and it is the one a merge must
            # not be handed a report from. Every other code is a measurement: 1 means cases failed,
            # which is a result and not a reason to stop.
            if code == 3:
                failed.append(index)

    if failed:
        print(
            f"# {len(failed)} shard(s) reported a harness defect and measured nothing: {failed}",
            file=sys.stderr,
        )

        return 2

    merged = out / "test262.report"
    document = pathlib.Path(arguments.json) if arguments.json else out / "test262.json"
    done = subprocess.run(
        [str(binary), "--merge", str(reports), "--report", str(merged), "--json", str(document)],
        cwd=str(ROOT),
        capture_output=True,
        text=True,
        encoding="utf-8",
        errors="replace",
    )

    (out / "merge.log").write_text(done.stdout + done.stderr, encoding="utf-8")
    print(done.stdout.rstrip())

    if done.stderr.strip():
        print(done.stderr.rstrip())

    print(f"# the whole-run report is {merged}")
    print(f"# the machine-readable report is {document}")

    code = done.returncode

    # THE RETENTION VERDICT, READ OFF THE MERGED REPORT AND NOT ASSERTED HERE. Every reason is the
    # harness's own; this script prints them and decides only which of them outrank a case failure.
    if document.exists():
        retention = json.loads(document.read_text(encoding="utf-8"))["retention"]

        if retention["retainable"]:
            print("# this run may be retained: pinned, whole, and its verdicts account for it")
        else:
            print("# THIS RUN MAY NOT BE RETAINED AS A WHOLE-SUITE FIGURE:")

            for reason in retention["reasons"]:
                print(f"#   {reason}")

            # A narrowing or a shard is what the caller asked for and says so in the coverage field
            # a rule reads; an unpinned suite or arithmetic that does not add up is neither.
            if any(
                "--expect" in reason or "account for" in reason
                for reason in retention["reasons"]
            ):
                code = 3

    if arguments.floor:
        floor = [str(binary), "--floor", arguments.floor, "--report", str(merged)]

        if arguments.admit_floor:
            floor.append("--admit")

        ratchet = subprocess.run(floor, cwd=str(ROOT), capture_output=True, text=True, encoding="utf-8", errors="replace")
        (out / "floor.log").write_text(ratchet.stdout + ratchet.stderr, encoding="utf-8")
        print(ratchet.stdout.rstrip())

        if ratchet.stderr.strip():
            print(ratchet.stderr.rstrip())

        # RANKED WORST-FIRST AND NOT LAST-WINS: a harness defect outranks an unretainable run,
        # which outranks a crossed floor, which outranks cases having failed. A floor complaint
        # must not overwrite the reason the run could not be retained in the first place.
        if ratchet.returncode != 0 and code in (0, 1):
            code = 4

    return code


if __name__ == "__main__":
    sys.exit(main())
