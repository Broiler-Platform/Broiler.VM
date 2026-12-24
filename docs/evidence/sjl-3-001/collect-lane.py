#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
"""Part C of bundle sjl-3-001 on the controlled lane win-x64-r7-5800x: its third and last measurement, under
decision-rule-revised-2026-11-18.md.

    python -X utf8 docs/evidence/sjl-3-001/collect-lane.py --tree <arm A> --base-tree <arm B> --broiler-js <a clone of Broiler.JS> --check-only
    python -X utf8 docs/evidence/sjl-3-001/collect-lane.py --tree <arm A> --base-tree <arm B> --broiler-js <a clone of Broiler.JS>

<arm A> is a clean worktree of ebf93cd3e8fba11002f3da563b13b32ca54afe32 and <arm B> one of 0087e8d73ae3833200fa263b68f71db15b059a9c. --check-only takes
every refusal and both builds, and runs neither arm. The second command is the measurement, which is taken once.

WHAT IT RUNS. collect.py's measure-revised step, by collect.py's own code: the file is loaded from arm A's tree and refused unless it is the blob the rule names.
None of it is copied here. The rule's item 5 allows four departures, and each is marked DEPARTS where it is made:

  1. the folder: the sub-bundle is measurement-win-x64-r7-5800x/. collect.py's own handling of its folder is kept: a completed measurement there
     refuses the step, a stopped one is renamed measurement-win-x64-r7-5800x-stopped-<n>/, and nothing is deleted;
  2. the manifest's lane lines: the rule that judges the run, this file, the lane, its record at Broiler.JS dcab5079 with each file's SHA-256, the machine
     and the RID;
  3. the build-server check reads Windows' own process list, with the same test, and the step still refuses when it cannot be read;
  4. the run window, in place of the load average: window-start.txt and window-end.txt (the lane's capture taken again, the load, the processes that
     used the CPU over ten seconds, the .NET build processes alive), and window-runs.tsv, one row before each arm's turn. The capture at the start is held
     to the lane's record before anything is built, and the step refuses if they differ in more than the capture's time and the last boot.

And as the rule's note of 2026-11-18 reads the program's file name, a child is started as Broiler.VM.Composition.JavaScript.Cli.exe on win-x64.

A row of window-runs.tsv is taken when collect.py asks for the time before it starts a child, and before that time is read, so no child's time holds it.

It judges nothing. The sub-bundle's README, written afterwards, reads its files under the rule.
"""

import argparse
import datetime
import hashlib
import importlib.util
import json
import ntpath
import os
import platform
import re
import shutil
import subprocess
import sys
import time

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(os.path.dirname(HERE)))
LANE = "win-x64-r7-5800x"
RULE = "docs/evidence/sjl-3-001/decision-rule-revised-2026-11-18.md"
SELF = "docs/evidence/sjl-3-001/collect-lane.py"
ARM_A = "ebf93cd3e8fba11002f3da563b13b32ca54afe32"
COLLECT_BLOB = "d52165dbe009212ea277cfe57b2e15806841be9f"
RECORD_COMMIT = "dcab5079d5b0696d6fcc593c848a654d0ab2a107"
RECORD = {
    "capture.ps1": "2f3facaf059322c1f7917c5ff1a67edba79bdc6deaeb90bbceb3022dcb00d1e3",
    "machine.txt": "b6166404cdca51839ba87756aaf22c02b150c78e8a99f54167194dc464e74881",
    "README.md": "3d047ce2d68768766abd84048af2c4fcc7406323081e18d8594f8285b5bd4b80",
}
# The two lines of a capture that may differ from the record's (the rule's item 1).
MAY_DIFFER = ("time: ", "last boot: ")

WINDOW = r"""
$ErrorActionPreference = 'Continue'
$a = @{}; foreach ($p in Get-Process) { if ($null -ne $p.CPU) { $a[$p.Id] = $p.CPU } }
Start-Sleep -Seconds 10
$b = Get-Process
"processes: $($b.Count)"
"CPU load % (Win32_Processor.LoadPercentage): $((Get-CimInstance Win32_Processor).LoadPercentage)"
"available memory MiB: $([int]((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1024))"
"current culture: $((Get-Culture).Name)"
"processes that used more than 1 % of one logical processor over a 10 s sample (CPU seconds):"
foreach ($p in ($b | Sort-Object Name)) {
    if ($null -ne $p.CPU -and $a.ContainsKey($p.Id)) {
        $d = $p.CPU - $a[$p.Id]
        if ($d -gt 0.1) { '  {0,-32} {1,8:N2}' -f $p.Name, $d }
    }
}
"""
PROCESSES = "ConvertTo-Json -Compress @(Get-CimInstance Win32_Process | Select-Object ProcessId, Name, CommandLine)"
BUILD_IMAGES = ("dotnet.exe", "vbcscompiler.exe", "msbuild.exe", "testhost.exe")


def utc():
    return datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ")


def output_of(command, cwd=None):
    """A command's exit code and its two outputs, decoded as collect.py decodes them; a command that is not there fails."""
    try:
        done = subprocess.run(command, cwd=cwd, capture_output=True, encoding="utf-8", errors="replace")
    except OSError as error:
        return 127, "", str(error)
    return done.returncode, done.stdout or "", done.stderr or ""


def powershell(*arguments, cwd=None):
    return output_of(["powershell", "-NoProfile", *arguments], cwd)


def capture_lines(text):
    return [line.rstrip() for line in text.replace("\r\n", "\n").strip("\n").split("\n")]


def capture_differences(recorded, taken):
    """The lines in which a capture differs from the record, but for the two that may."""
    old, new = ([line for line in capture_lines(text) if not line.startswith(MAY_DIFFER)] for text in (recorded, taken))
    if old == new:
        return []
    differences = ["recorded: " + line for line in old if line not in new] + ["now:      " + line for line in new if line not in old]
    return differences or ["the same lines in another order"]


def windows_build_processes(listing):
    """collect.py's build_processes test over Windows' process list: the compiler server, an MSBuild node or MSBuild itself, or a dotnet command that
    builds. A name and a verb are kept of each, and no path."""
    found = []
    for process in listing:
        words = [quoted or bare for quoted, bare in re.findall(r'"([^"]*)"|(\S+)', process.get("CommandLine") or "")] or [process.get("Name") or ""]
        names = [ntpath.basename(word) for word in words]
        lowered = [name.lower() for name in names] + [(process.get("Name") or "").lower()]
        server = next((name for name in lowered if name.startswith("vbcscompiler") or name in ("msbuild.dll", "msbuild.exe", "rzc.dll")), None)
        verb = names[1] if len(names) > 1 else ""
        if server or (lowered[0] in ("dotnet", "dotnet.exe")
                      and verb in ("build", "test", "run", "publish", "pack", "restore", "msbuild", "build-server")):
            found.append("pid %s: %s" % (process.get("ProcessId"), server or "dotnet " + verb))
    return found


def list_build_processes():
    code, text, _ = powershell("-Command", PROCESSES)
    try:
        listing = json.loads(text) if code == 0 else None
    except ValueError:
        listing = None
    return windows_build_processes(listing) if isinstance(listing, list) and listing else None


def images_alive():
    """The .NET build processes alive, by image name, from tasklist: the quick listing taken before each arm's turn."""
    code, text, _ = output_of(["tasklist", "/FO", "CSV", "/NH"])
    if code != 0:
        return "(not listed)"
    rows = [[field.strip('"') for field in line.split('","')] for line in text.splitlines() if '","' in line]
    return " ".join("%s:%s" % (row[0], row[1]) for row in rows if row[0].lower() in BUILD_IMAGES) or "none"


class ExeProgram(str):
    """A program's path as a child is started by it on win-x64, with .exe; adding a suffix, as collect.py adds .dll, still names the file beside it."""

    def __new__(cls, path):
        program = super().__new__(cls, path + ".exe")
        program.path = path
        return program

    def __add__(self, suffix):
        return self.path + suffix


class Clock:
    """The time module as collect.py's step sees it. DEPARTS (4): the first of the two readings taken for each child is preceded by the window's row."""

    def __init__(self, before_child):
        self.before_child = before_child
        self.readings = 0

    def perf_counter(self):
        self.readings += 1
        if self.readings % 2:
            self.before_child()
        return time.perf_counter()

    def __getattr__(self, name):
        return getattr(time, name)


def turns(collect):
    """Every child of the step in the order it is started: the phase, form, workload, repetition, arm, and whether it opens its arm's turn."""
    base = collect.base
    both = (True, False)
    for form in collect.FORMS:
        for stem in base.WORKLOAD_STEMS:
            for arm in collect.ARMS:
                for opens in both:
                    yield "first check", form, stem, "-", arm, opens
    for arm in ("B", "A"):
        for form in collect.FORMS:
            yield "transcript", form, "to-string", "-", arm, True
    for form in collect.FORMS:
        for stem in base.WORKLOAD_STEMS:
            for repetition in range(base.WARMUP + base.REPETITIONS):
                for arm in collect.ARMS[repetition % 3:] + collect.ARMS[:repetition % 3]:
                    for opens in both:
                        yield "lane", form, stem, repetition, arm, opens
            for arm in collect.ARMS:
                for opens in both:
                    yield "last check", form, stem, "-", arm, opens


def load_collect(tree):
    """collect.py from arm A's tree, refused unless it is the blob the rule's item 5 names."""
    path = os.path.join(tree, "docs", "evidence", "sjl-3-001", "collect.py")
    try:
        with open(path, "rb") as stream:
            data = stream.read()
    except OSError as error:
        raise SystemExit("REFUSED: arm A's tree holds no collect.py: %s" % error)
    blob = hashlib.sha1(b"blob %d\0" % len(data) + data).hexdigest()
    if blob != COLLECT_BLOB:
        raise SystemExit("REFUSED: %s is blob %s, not %s" % (path, blob, COLLECT_BLOB))
    spec = importlib.util.spec_from_file_location("sjl_3_001_collect", path)
    module = importlib.util.module_from_spec(spec)
    sys.modules[spec.name] = module
    spec.loader.exec_module(module)
    return module


def lane_collector(collect):
    class LaneCollector(collect.Collector):
        def __init__(self, arguments):
            super().__init__(arguments)
            self.arguments = arguments
            self.broiler_js = os.path.abspath(arguments.broiler_js)
            self.start_window = ""
            self.recorded = ""
            self.children = None
            self.rows = None
            collect.MEASUREMENT_REVISED = "measurement-" + LANE  # DEPARTS (1)
            if platform.system() == "Windows":
                collect.build_processes = list_build_processes  # DEPARTS (3)
            # DEPARTS (4): Windows gives no load average, and Python has no such function there.
            collect.load_average = lambda: "(none on this platform; window-start.txt and window-end.txt)"
            collect.time = Clock(self.before_child)

        def hide(self, text):
            return super().hide(text).replace(self.broiler_js, "<broiler-js>")

        # ---- the lane -----------------------------------------------------------------------------
        def from_broiler_js(self, commit, path, name, digest):
            """A file's bytes as a commit of Broiler.JS stores them, in the scratch folder, refused at another digest."""
            done = subprocess.run(["git", "-C", self.broiler_js, "cat-file", "blob", "%s:%s" % (commit, path)], capture_output=True)
            if done.returncode != 0:
                return "Broiler.JS's %s at %s cannot be read from %s" % (path, commit, self.broiler_js)
            if hashlib.sha256(done.stdout).hexdigest() != digest:
                return "Broiler.JS's %s at %s is not the file the rule names" % (path, commit)
            with open(os.path.join(self.scratch, name), "wb") as stream:
                stream.write(done.stdout)
            return None

        def window(self, label):
            """The lane's capture taken again, and the state of the machine: the text of a window file, and the capture."""
            code, capture, error = powershell("-File", os.path.join(self.scratch, "capture.ps1"), cwd=self.scratch)
            _, state, state_error = powershell("-Command", WINDOW)
            alive = list_build_processes()
            text = "%s: %s\n\n== the lane's capture (capture.ps1), again: exit %d\n%s%s\n== the window\n%s%s%s\n" % (
                label, utc(), code, capture, "# stderr\n" + error if error.strip() else "", state, "# stderr\n" + state_error if state_error.strip() else "",
                ".NET build processes: " + ("(not listed)" if alive is None else "; ".join(alive) or "none"))
            return text.replace("\r\n", "\n"), capture if code == 0 else None

        def lane_problems(self):
            """Every refusal of this file's own, before collect.py's and before anything is built."""
            problems = []
            for name, digest in RECORD.items():
                problems.append(self.from_broiler_js(RECORD_COMMIT, "docs/evidence/lanes/%s/%s" % (LANE, name), name, digest))
            problems.append(self.from_broiler_js(collect.transcript.NUMREF_COMMIT, "scripts/conformance/numref.py", "numref.py", collect.transcript.NUMREF_SHA256))
            self.arguments.numref = os.path.join(self.scratch, "numref.py")
            head = self.git(self.tree, "rev-parse", "HEAD")[1].strip()
            if head != ARM_A:
                problems.append("arm A: the tree is at %s, not %s" % (head, ARM_A))
            # The rule is read as the default branch holds it, and this collector is committed before the run.
            code, held = self.git(self.tree, "rev-parse", "--verify", "--quiet", "%s:%s" % (self.arguments.default_branch, RULE))
            if code != 0 or held.strip() != self.blob_here(RULE):
                problems.append("%s here is not the file --default-branch %s holds" % (RULE, self.arguments.default_branch))
            code, committed = self.git(REPO, "rev-parse", "--verify", "--quiet", "HEAD:" + SELF)
            if code != 0 or committed.strip() != self.blob_here(SELF):
                problems.append("%s is not committed as it stands" % SELF)
            problems = [problem for problem in problems if problem]
            if platform.system() != "Windows":
                return problems + ["this machine is not the lane %s" % LANE]
            if problems:
                return problems
            with open(os.path.join(self.scratch, "machine.txt"), encoding="utf-8") as stream:
                self.recorded = stream.read()
            print("the lane's capture is taken again and held to its record", flush=True)
            self.start_window, capture = self.window("window start")
            if capture is None:
                return ["the lane's capture failed:\n" + self.start_window]
            differences = capture_differences(self.recorded, capture)
            if differences:
                problems.append("this machine is not as the lane's record has it, and the question goes back to the owner:\n    " + "\n    ".join(differences))
            return problems

        def blob_here(self, relative):
            return self.git(REPO, "hash-object", os.path.join(REPO, *relative.split("/")))[1].strip()

        def measure_lane(self):
            problems = self.lane_problems()
            for problem in problems:
                print("measure-lane: REFUSED: %s" % self.hide(problem), flush=True)
            return 2 if problems else self.measure_revised()

        # ---- the step's second half: collect.py's, with the window around it -----------------------
        def before_child(self):
            phase, form, stem, repetition, arm, opens = next(self.children)
            if opens:
                self.rows.write("%s\t%s\t%s\t%s\t%s\t%s\t%s\n" % (phase, form, stem, repetition, arm, utc(), images_alive()))
                self.rows.flush()

        def lane_lines(self):
            """DEPARTS (2): what the manifest says of the rule, this file and the lane."""
            facts = dict(line.split(": ", 1) for line in capture_lines(self.recorded) if ": " in line)
            return [
                "judged-by %s blob=%s sha256=%s: part C's third and last measurement, on the lane; it revises the rule the decision and rule lines below name"
                % (RULE, self.blob_here(RULE), self.sha256_lf(os.path.join(REPO, *RULE.split("/")))),
                "lane-collector %s blob=%s, which runs the collector named below, as arm A holds it" % (SELF, self.blob_here(SELF)),
                "lane %s, the controlled lane Broiler.JS records at %s; machine: %s, %s cores, %s logical processors; RID: %s" % (
                    LANE, RECORD_COMMIT, facts.get("model"), facts.get("physical cores"), facts.get("logical processors"), facts.get("RID")),
            ] + ["  %s  docs/evidence/lanes/%s/%s" % (digest, LANE, name) for name, digest in sorted(RECORD.items())] + [
                "lane-capture taken again at the step's start and equal to the record's machine.txt but for its time and the last boot (window-start.txt)",
            ]

        def revised_runs(self, step, out, binaries, *rest):
            *rest, hide, default_branch = rest
            if platform.system() == "Windows":
                binaries = {arm: ExeProgram(path) for arm, path in binaries.items()}
            missing = [path for path in binaries.values() if not os.path.isfile(str(path))]
            if missing:
                raise SystemExit("%s: no program at %s; no lane has run" % (step, hide(", ".join(map(str, missing)))))

            def with_the_lane(text):
                first, newline, others = hide(text).partition("\n")
                return first + newline + ("\n".join(self.lane_lines()) + "\n" + others if first.startswith("sub-bundle ") else others)

            def write(name, text):
                with open(os.path.join(out, name), "w", encoding="utf-8", newline="\n") as stream:
                    stream.write(hide(text))

            write("window-start.txt", self.start_window)
            self.children = turns(collect)
            with open(os.path.join(out, "window-runs.tsv"), "w", encoding="utf-8", newline="\n") as self.rows:
                self.rows.write("phase\tform\tworkload\trepetition\tarm\tstarted\t.NET build processes alive\n")
                verdict = super().revised_runs(step, out, binaries, *rest, with_the_lane, default_branch)
            if next(self.children, None) is not None:
                raise SystemExit("%s: window-runs.tsv does not name every child; the run is kept and the question goes to the owner" % step)
            text, capture = self.window("window end")
            differences = capture_differences(self.recorded, capture) if capture is not None else ["the capture failed"]
            write("window-end.txt", text + "\n== against the lane's record\n" + ("\n".join(differences) or "equal but for the capture's time and the last boot") + "\n")
            # hashes.txt again, as collect.py writes it, now that window-end.txt is there.
            with open(os.path.join(out, "hashes.txt"), "w", encoding="utf-8", newline="\n") as stream:
                for entry in sorted(os.listdir(out)):
                    if entry not in ("hashes.txt", "README.md"):
                        path = os.path.join(out, entry)
                        stream.write("%s  %s\n" % (self.sha256(path) if entry.endswith(".gz") else self.sha256_lf(path), entry))
            return verdict

    return LaneCollector


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--tree", required=True, help="arm A: a clean worktree of " + ARM_A)
    parser.add_argument("--base-tree", required=True, help="arm B: a clean worktree of bundle sjl-0-001's base commit")
    parser.add_argument("--broiler-js", required=True, help="a clone of Broiler.JS that holds %s and the reference's commit" % RECORD_COMMIT[:12])
    parser.add_argument("--default-branch", default="origin/main", help="the default branch's ref in arm A's repository")
    parser.add_argument("--out", default=HERE)
    parser.add_argument("--check-only", action="store_true", help="the refusals and the builds only; neither arm is run")
    arguments = parser.parse_args()
    for name in ("suite", "against_broiler_js", "against_root", "images", "numref"):
        setattr(arguments, name, None)
    arguments.jobs = 1
    collector = lane_collector(load_collect(os.path.abspath(arguments.tree)))(arguments)
    try:
        return collector.measure_lane()
    finally:
        shutil.rmtree(collector.scratch, ignore_errors=True)


if __name__ == "__main__":
    sys.exit(main())
