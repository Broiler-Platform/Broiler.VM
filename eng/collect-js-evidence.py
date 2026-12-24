"""Collect the retained evidence for a Broiler.VM.Profile.JavaScript milestone bundle.

    python eng/collect-js-evidence.py --bundle JS-0-001 \
        --out src/Broiler.VM.Profile.JavaScript/docs/evidence/js-0

The JavaScript profile is a family of product projects inside this component (decision JSD-0001),
but its EVIDENCE is its own: a JS bundle is cited only by the profile's status ledger and a core
bundle only by the core's, because a result that can be read from either ledger is a result that
proves whichever claim a reader wanted. Decision JSD-0006 records why this is a script of its own
rather than a flag on eng/collect-evidence.py - that script publishes composition roots, replays
a corpus and runs three hosts, none of which this profile has at JS-0, and adding a mode would
have made a collection script's behaviour conditional on who was collecting.

Nothing here decides whether the result is good. It runs the procedure and retains what happened,
including failures. Reading the result is the bundle's job.

Every negative control is an injection into the real checkout, followed by a revert. A control
that fails to revert stops the run loudly rather than leaving the tree modified.
"""

import argparse
import datetime
import hashlib
import io
import os
import platform
import shutil
import subprocess
import sys
import time

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import admitted_packages  # noqa: E402  (rule I1's allow-list, for the I7 identity record)

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SOLUTION = "Broiler.VM.slnx"

PROFILE_ROOT = os.path.join("src", "Broiler.VM.Profile.JavaScript")
PROFILE_PROJECT = os.path.join(PROFILE_ROOT, "Broiler.VM.Profile.JavaScript.csproj")
FORMAT_PROJECT = os.path.join(
    "src", "Broiler.VM.Profile.JavaScript.Format", "Broiler.VM.Profile.JavaScript.Format.csproj")
COMPILER_PROJECT = os.path.join(
    "src", "Broiler.VM.Profile.JavaScript.Compiler", "Broiler.VM.Profile.JavaScript.Compiler.csproj")
PROFILE_MARKER = os.path.join(PROFILE_ROOT, "AssemblyMarker.cs")
PROFILE_VALUE = os.path.join(PROFILE_ROOT, "JavaScriptValue.cs")
PROFILE_EXECUTOR = os.path.join(PROFILE_ROOT, "JavaScriptExecutor.cs")
HOST_LIFETIME_CHECKS = os.path.join(
    "src", "compositions", "Broiler.VM.Composition.JavaScript.ExecutionOnly",
    "HostLifetimeChecks.cs")
PROFILE_VERIFIER = os.path.join(PROFILE_ROOT, "JavaScriptVerifier.cs")
PROFILE_HOST_REALM = os.path.join(PROFILE_ROOT, "JsHostRealm.cs")

# Built from chr rather than written as an escape, because a patch script that
# carries this file through a shell heredoc has had the escape eaten before now.
NEWLINE = chr(10)
PROFILE_POSITION = os.path.join(PROFILE_ROOT, "JavaScriptPosition.cs")
FORMAT_SOURCE = os.path.join(
    "src", "Broiler.VM.Profile.JavaScript.Format", "JavaScriptFormat.cs")
PROFILE_API_BASELINE = os.path.join(PROFILE_ROOT, "docs", "api", "public-api.txt")
REGISTRY = os.path.join(PROFILE_ROOT, "docs", "diagnostics", "registry.txt")
LEDGER = os.path.join(PROFILE_ROOT, "docs", "roadmap.status.md")
MIRROR = os.path.join(
    "src", "compositions", "Broiler.VM.Composition.JavaScript.SliceCompiler", "CorpusBuilder.cs")
FIXTURES_PROJECT = os.path.join(
    "src", "tests", "Broiler.VM.Fixtures", "Broiler.VM.Fixtures.csproj")
CORPUS_MANIFEST = os.path.join("src", "tests", "corpus", "js-1", "corpus.manifest")
FUZZ_TARGET = os.path.join(
    "src", "compositions", "Broiler.VM.Composition.JavaScript.ExecutionOnly", "Fuzzing.cs")
ANDROID_PROJECT = os.path.join(
    "src", "compositions", "Broiler.VM.Composition.JavaScript.Android")
ANDROID_HEAD = os.path.join(ANDROID_PROJECT, "MainActivity.cs")
ANDROID_PACKAGE = "com.broiler.vm.composition.javascript.android"
COMPOSITION_REGISTER = os.path.join("docs", "compositions.md")
ANDROID_CATALOG_BASELINE = os.path.join(
    "src", "tests", "Broiler.VM.Architecture.Tests", "catalogs", "android.catalog.txt")
ANDROID_CLOSURE = os.path.join(
    "src", "Broiler.VM.Profile.JavaScript", "docs", "evidence", "js-android-001",
    "closure-android.txt")
# The matcher, which one control injects into.
# The adapter over Broiler.Regex, which holds the matcher since SJL-11.4.
PROFILE_MATCHER = os.path.join(
    "src", "Broiler.VM.Profile.JavaScript", "JsRealm.RegExp.Matcher.cs")
EXECUTION_ONLY_HOSTS = os.path.join(
    "src", "compositions", "Broiler.VM.Composition.JavaScript.ExecutionOnly", "Hosts.cs")

# The three composition roots the register lists for this profile, with the slug rules K3 and K4
# use to find their retained artefacts: the last dot-separated segment, lowercased.
EXECUTION_ONLY = os.path.join(
    "src", "compositions", "Broiler.VM.Composition.JavaScript.ExecutionOnly",
    "Broiler.VM.Composition.JavaScript.ExecutionOnly.csproj")
SLICE_COMPILER = os.path.join(
    "src", "compositions", "Broiler.VM.Composition.JavaScript.SliceCompiler",
    "Broiler.VM.Composition.JavaScript.SliceCompiler.csproj")
CONFORMANCE = os.path.join(
    "src", "compositions", "Broiler.VM.Composition.JavaScript.Conformance",
    "Broiler.VM.Composition.JavaScript.Conformance.csproj")
CLI = os.path.join(
    "src", "compositions", "Broiler.VM.Composition.JavaScript.Cli",
    "Broiler.VM.Composition.JavaScript.Cli.csproj")
COMPOSITIONS = (
    ("executiononly", "Broiler.VM.Composition.JavaScript.ExecutionOnly", EXECUTION_ONLY),
    ("slicecompiler", "Broiler.VM.Composition.JavaScript.SliceCompiler", SLICE_COMPILER),
    ("conformance", "Broiler.VM.Composition.JavaScript.Conformance", CONFORMANCE),
    ("cli", "Broiler.VM.Composition.JavaScript.Cli", CLI),
)

# The end-user host's own inputs. Only the directory whose files are MEANT to run: the acceptance
# suite deliberately holds files that must be refused, must exhaust an allowance and must be
# unreadable, and a collector treating a non-zero exit as a failure would report the suite working
# as the bundle failing. Those cases are judged by eng/run-cli-acceptance.py, which knows which
# exit code each one owes.
CLI_RUNS = os.path.join("src", "tests", "cli", "runs")

# The conformance harness's own suite, which is a DIRECTORY THIS SCRIPT PASSES AS AN ARGUMENT and
# never a file any project references. Rule N13 asserts that separation; this constant is the
# reason it can be asserted, because nothing but a command line needs to know where a suite lives.
CONFORMANCE_SUITE = os.path.join("src", "tests", "conformance", "js-3a")

# The second suite, written in the dialect a third-party suite uses. It is this repository's own
# files: the ingestion path has to be exercised by a published image, and pointing that image at
# material nobody has retrieved is not an option the roadmap leaves open.
INGEST_SUITE = os.path.join("src", "tests", "conformance", "ingest-shape")

# Native AOT on Windows needs vswhere.exe on PATH. The ILCompiler package's own findvcvarsall.bat
# calls it unqualified, and when it is missing the batch file ERROR TEXT is substituted into the
# property that becomes the linker path - so the publish fails with MSB3073 naming a command that
# looks like a sentence. The core exclusion EX-42 records this as needing a vcvars64 shell; it does
# not. It needs this directory on PATH, which is a narrower and more useful statement.
VS_INSTALLER = "C:\\Program Files (x86)\\Microsoft Visual Studio\\Installer"

# The candidate snapshot identity JSD-0005 records. The script re-derives the four revisions from
# an aggregate checkout and compares; it does not take a snapshot and does not judge the result.
SEED_CANDIDATE = {
    "Broiler.JS": "0341e5c98553b43569217aa7a30c8a01a1eada0c",
    "Broiler.JS/Broiler.DateTime": "d0c036783bdeeedaeb657a69bea6e2d5f5d438e9",
    "Broiler.JS/Broiler.Regex": "4df3fb8e005d9688921c235ccc44e2e89746180e",
    "Broiler.JS/Broiler.Unicode": "151799bb010bd8c882e07bace636ed12197c3410",
}


def run(command, cwd=None):
    """Run a command and return (exit code, combined output). Never raises on a non-zero exit."""
    completed = subprocess.run(
        command,
        cwd=cwd or ROOT,
        capture_output=True,
        text=True,
        encoding="utf-8",
        errors="replace",
        shell=False)

    return completed.returncode, (completed.stdout or "") + (completed.stderr or "")


def write(path, text):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with io.open(path, "w", encoding="utf-8", newline="\n") as handle:
        handle.write(text)


def read(path):
    with io.open(os.path.join(ROOT, path), encoding="utf-8", newline="") as handle:
        return handle.read()


def overwrite(path, text):
    with io.open(os.path.join(ROOT, path), "w", encoding="utf-8", newline="") as handle:
        handle.write(text)


def read_bytes(path):
    with io.open(os.path.join(ROOT, path), "rb") as handle:
        return handle.read()


def overwrite_bytes(path, payload):
    with io.open(os.path.join(ROOT, path), "wb") as handle:
        handle.write(payload)


def suite(messages=None):
    """
    Build and run the whole solution. The gate is the suite, so a control is judged by it.

    When `messages` names a file, the run also writes what each group K rule SAID - see
    RuleMessages_Are_Written_When_A_Report_Is_Asked_For. That is reporting and not judging: the
    exit code still decides the control, and the messages are what let a log name the CLAUSE an
    injection reached rather than only the rule.
    """
    command = [
        "dotnet", "test", SOLUTION, "-c", "Release", "--nologo",
        "-p:TreatWarningsAsErrors=true"]

    if messages is None:
        return run(command)

    environment = dict(os.environ, BROILER_RULE_MESSAGES=messages)
    completed = subprocess.run(
        command, cwd=ROOT, capture_output=True, text=True, encoding="utf-8", errors="replace",
        env=environment)

    return completed.returncode, (completed.stdout or "") + (completed.stderr or "")


def rule_messages(directory):
    """
    The rule messages a run wrote, as log lines, or a line saying it wrote none.

    BROILER_RULE_MESSAGES names a DIRECTORY with one file per rule group, because xunit runs test
    classes in parallel and one file would interleave. A group whose rules were all silent
    contributes nothing here, which is what a clean group looks like.
    """
    if not os.path.isdir(directory):
        return ["      (the run wrote no rule-message report)"]

    lines = []

    for name in sorted(os.listdir(directory)):
        lines.extend(
            "      " + line.rstrip()
            for line in io.open(os.path.join(directory, name), encoding="utf-8").read().splitlines()
            if line.strip() and not line.startswith("#") and "0 message(s)" not in line)

    return lines or ["      (every rule was silent, which for an injected run is itself a finding)"]


def identity(arguments, out):
    now = datetime.datetime.now(datetime.timezone.utc).isoformat(timespec="seconds")

    _, commit = run(["git", "rev-parse", "HEAD"])
    _, branch = run(["git", "rev-parse", "--abbrev-ref", "HEAD"])
    _, status = run(["git", "status", "--porcelain"])

    dirty = [line for line in status.splitlines() if line.strip()]

    lines = [
        f"bundle:                {arguments.bundle}",
        f"milestone:             {arguments.milestone}",
        f"collected (UTC):       {now}",
        f"component commit:      {commit.strip()}",
        f"branch:                {branch.strip()}",
        f"working tree:          {'DIRTY' if dirty else 'clean'}",
        f"dirty entries:         {len(dirty)}",
        f"owner:                 {arguments.owner}",
        f"reviewer:              {arguments.reviewer}",
        "",
        "Every path below is relative to the component root. A figure in this bundle is this",
        "component's own; no result from any other component is evidence here.",
        "",
    ]

    if dirty:
        lines.append("Dirty entries at collection time, listed rather than summarised:")
        lines.extend(f"  {entry}" for entry in dirty)
        lines.append("")

    write(os.path.join(out, "identity.txt"), "\n".join(lines))
    return dirty


def environment(out):
    code, info = run(["dotnet", "--info"])

    text = "\n".join([
        f"os:                    {platform.platform()}",
        f"machine:               {platform.machine()}",
        f"python:                {platform.python_version()}",
        f"dotnet --info exit:    {code}",
        "",
        info,
    ])

    write(os.path.join(out, "environment.txt"), text)


def snapshot_identity(out):
    """Re-derive JSD-0005's candidate seed identity from an aggregate checkout, if there is one."""
    aggregate = os.path.dirname(ROOT)
    lines = [
        "JSD-0005 records a CANDIDATE snapshot identity. This step re-derives it and compares.",
        "A match is not a taken snapshot: JS-2 takes one and records what it actually took.",
        "",
        f"aggregate checkout:    {aggregate}",
        "",
    ]

    if not os.path.exists(os.path.join(aggregate, ".gitmodules")):
        lines.append(
            "INCONCLUSIVE - no aggregate checkout above the component root, so the seed's "
            "revisions could not be read. This is not a match and not a mismatch.")
        write(os.path.join(out, "snapshot-identity.txt"), "\n".join(lines) + "\n")
        return

    mismatches = 0

    for path, expected in sorted(SEED_CANDIDATE.items()):
        parent = aggregate if "/" not in path else os.path.join(aggregate, os.path.dirname(path))
        name = os.path.basename(path)

        code, output = run(["git", "ls-files", "-s", name], cwd=parent)
        actual = output.split()[1] if code == 0 and len(output.split()) > 1 else "<unreadable>"

        verdict = "match" if actual == expected else "MISMATCH"
        mismatches += 0 if verdict == "match" else 1

        lines.append(f"{path}")
        lines.append(f"  recorded: {expected}")
        lines.append(f"  checkout: {actual}   [{verdict}]")

    lines.append("")
    lines.append(f"mismatches: {mismatches}")

    write(os.path.join(out, "snapshot-identity.txt"), "\n".join(lines) + "\n")


# The Android head's row of the composition register, verbatim and with its newline, because
# three controls inject by replacing it. IT IS ONE CONSTANT RATHER THAN THREE LITERALS so a
# row that moves is repaired once: on 2026-09-04 the profile gained an optional capability
# import, every root's imports cell moved with it, and two K1 controls reported SKIPPED
# because their anchors no longer matched. What this is NOT is a fuzzy match. An anchor that
# tolerated drift would stop reporting SKIPPED, and a control that quietly matches something
# adjacent is worse than one that says it found nothing.
ANDROID_REGISTER_ROW = (
    "| `Broiler.VM.Composition.JavaScript.Android` | demonstration | `broiler.javascript` | `Broiler.VM.Profile.JavaScript` | `Broiler.VM.Profile.JavaScript.Format` | `broiler.javascript.write` (optional import of `broiler.javascript`) | none registered | `src/Broiler.VM.Profile.JavaScript/docs/evidence/js-android-001` | none | `Broiler.ECMAScript.Algorithms`; its retained closure predates it (EX-126) |\n")


CONTROLS = [
    (
        "N20-an-ambient-host-realm",
        "The host realm is parked in a thread-static. It is the one-line simplification a "
        "callback that cannot reach its realm parameter invites, and it puts one composition's "
        "embedder within reach of another composition's realm underneath the table that "
        "permits it. Rule N20 must name the file and the declaration.",
        PROFILE_HOST_REALM,
        lambda text: text.replace(
            "    private JsAbort? latched;",
            "    [System.ThreadStatic]" + NEWLINE
            + "    private static JsHostRealm? current;" + NEWLINE + NEWLINE
            + "    private JsAbort? latched;"),
    ),
    (
        "N21-a-crossing-that-charges-nothing",
        "A public member of the realm does work before it charges. The allowance a composition "
        "granted is then exceeded by exactly one crossing every time, because an exhausted "
        "allowance stops the NEXT crossing rather than this one. Rule N21 must name the member.",
        PROFILE_HOST_REALM,
        lambda text: text.replace(
            "    public bool HasProperty(JsHostValue target, string name)" + NEWLINE
            + "    {" + NEWLINE + "        Enter(3);",
            "    public bool HasProperty(JsHostValue target, string name)" + NEWLINE
            + "    {" + NEWLINE + "        var injected = true;" + NEWLINE + "        Enter(3);"),
    ),
    (
        "N1-profile-references-the-runtime",
        "The profile assembly is given an edge to Broiler.VM.Runtime. ADR 0011 P1 forbids it and "
        "rule N1 must report it; rule A7 must also report the edge the graph manifest does not have.",
        PROFILE_PROJECT,
        lambda text: text.replace(
            '    <ProjectReference Include="..\\Broiler.VM.Binary\\Broiler.VM.Binary.csproj" />',
            '    <ProjectReference Include="..\\Broiler.VM.Binary\\Broiler.VM.Binary.csproj" />\n'
            '    <ProjectReference Include="..\\Broiler.VM.Runtime\\Broiler.VM.Runtime.csproj" />'),
    ),
    (
        "N1-profile-references-the-lowering",
        "The profile assembly is given an edge to its own lowering. This is the violation the "
        "execution-only composition label exists to exclude, and N1 names it in its own words.",
        PROFILE_PROJECT,
        lambda text: text.replace(
            '    <ProjectReference Include="..\\Broiler.VM.Binary\\Broiler.VM.Binary.csproj" />',
            '    <ProjectReference Include="..\\Broiler.VM.Binary\\Broiler.VM.Binary.csproj" />\n'
            '    <ProjectReference Include="..\\Broiler.VM.Profile.JavaScript.Compiler'
            '\\Broiler.VM.Profile.JavaScript.Compiler.csproj" />'),
    ),
    (
        "N3-format-is-not-a-sink",
        "The format assembly is given one edge. It is the pivot two consumers depend on, so a "
        "single edge out of it puts one consumer on the other's graph.",
        FORMAT_PROJECT,
        lambda text: text.replace(
            "</Project>",
            '  <ItemGroup>\n'
            '    <ProjectReference Include="..\\Broiler.VM.Abstractions'
            '\\Broiler.VM.Abstractions.csproj" />\n'
            '  </ItemGroup>\n\n</Project>'),
    ),
    (
        "N4-family-project-declares-a-package-id",
        "The lowering declares a PackageId. Packaging is JS-10's decision and the ledger's "
        "standing claim is that nothing here is packable.",
        COMPILER_PROJECT,
        lambda text: text.replace(
            "    <IsPackable>false</IsPackable>",
            "    <PackageId>Broiler.VM.Profile.JavaScript.Compiler</PackageId>\n"
            "    <IsPackable>false</IsPackable>"),
    ),
    (
        "N4-family-project-omits-ispackable",
        "The lowering loses its literal IsPackable false. The vendored packaging props would "
        "then default it to packable, so an omission ships rather than defaulting to safe.",
        COMPILER_PROJECT,
        lambda text: text.replace("    <IsPackable>false</IsPackable>\n", ""),
    ),
    (
        "N2-a-non-family-project-references-the-profile",
        "The fixture profile, which is in no profile family, is given an edge into the JavaScript "
        "profile. This is the INBOUND half of the no-edge-to-another-profile rule, and it is the "
        "half that would otherwise be satisfied from the side that never changes.",
        FIXTURES_PROJECT,
        lambda text: text.replace(
            "</Project>",
            "  <ItemGroup>\n"
            "    <ProjectReference Include=\"..\\..\\Broiler.VM.Profile.JavaScript"
            "\\Broiler.VM.Profile.JavaScript.csproj\" />\n"
            "  </ItemGroup>\n\n</Project>"),
    ),
    (
        "N5-the-registry-omits-a-declared-code",
        "One published row is deleted while the code stays declared and emittable. This is the "
        "forward half of the registry binding, and the shape a real edit takes: a code retired "
        "from the registry and left in the vocabulary.",
        REGISTRY,
        lambda text: text.replace(
            "1411|UnreachableCode|core-result|InconsistentStructure|code|corpus|"
            "an-instruction-no-entry-point-reaches|1\n",
            ""),
    ),
    (
        "N6-the-registry-names-a-reason-the-sites-do-not-carry",
        "One row's core reason is changed to another real core reason. Nothing about the file "
        "looks wrong afterwards, which is why the rule reads the emission sites rather than the "
        "row's plausibility.",
        REGISTRY,
        lambda text: text.replace(
            "1401|UnknownOpcode|core-result|UnknownFeature|",
            "1401|UnknownOpcode|core-result|SemanticValidationFailed|"),
    ),
    (
        "N7-the-registry-names-a-case-the-corpus-does-not-have",
        "One row's case is renamed to an entry nobody wrote. The backward binding is the half a "
        "registry cannot satisfy by being internally consistent, so it is the half worth a "
        "control of its own.",
        REGISTRY,
        lambda text: text.replace(
            "|corpus|an-unknown-opcode|1", "|corpus|an-opcode-nobody-wrote-a-case-for|1"),
    ),
    (
        "N8-a-restated-code-drifts-from-the-registry",
        "The corpus producer's restated constant is renumbered. The duplication is deliberate - "
        "the producer must not read its codes from the profile it tests - and it only buys "
        "anything while the registry holds both halves.",
        MIRROR,
        lambda text: text.replace(
            "    internal const int UnknownOpcode = 1401;",
            "    internal const int UnknownOpcode = 1499;"),
    ),
    (
        "N9-a-position-is-built-outside-the-factory",
        "The verifier builds a position itself instead of going through the published encoding. "
        "This is the exact shape of the conflation JS-3a corrected, reintroduced: one call site "
        "answering with its own convention.",
        PROFILE_VERIFIER,
        lambda text: text.replace(
            "    private static VmSourcePosition At(ulong offset) => "
            "JavaScriptPosition.InArtifact(offset);",
            "    private static VmSourcePosition At(ulong offset) => new(-1, offset, 0, 0);"),
    ),
    (
        "H1-a-profile-ledger-uses-the-components-own-mark",
        "One milestone row's verdict is replaced by a mark from the component's nine-member "
        "legend. The two vocabularies are different claims about different subjects, and a reader "
        "meeting [MET] in a profile ledger would have to guess which one it came from.",
        LEDGER,
        lambda text: text.replace("| [PARTIAL] | **JS-0", "| [MET] | **JS-0"),
    ),
    (
        "H1-a-profile-legend-drops-a-mark",
        "The legend stops publishing [FULL] while the vocabulary still has three members. A legend "
        "that may drop a member leaves a mark in the table above it that nothing defines - and "
        "this control is also what proves the rule reads THIS ledger, which until JS-3a it did "
        "not.",
        LEDGER,
        lambda text: text.replace(
            "| `[FULL]` | The row's bundle demonstrates every exit-gate clause. It is still not "
            "`Accepted`: acceptance additionally needs an owner and a reviewer decision, which "
            "nothing here has. |\n",
            ""),
    ),
    (
        "N10-a-public-member-appears-without-a-baseline-entry",
        "A public constant is added to the format assembly and the frozen baseline is left alone. "
        "This is the direction that matters for a profile: these assemblies are referenced by "
        "composition roots, so a member added here is a member a composition can bind to without "
        "anyone deciding it should be bindable - and until JS-3a nothing in this component would "
        "have noticed.",
        FORMAT_SOURCE,
        lambda text: text.replace(
            "    public const uint MaximumEntryNameBytes = 256;",
            "    public const uint MaximumEntryNameBytes = 256;\n\n"
            "    /// <summary>An addition nobody recorded.</summary>\n"
            "    public const uint UnrecordedCeiling = 7;"),
    ),
    (
        "N11-an-exhaustion-dimension-nothing-pins",
        "One exhaustion entry's dimension column is changed to a dimension this profile never "
        "answers. Nothing else in the row moves - the category and the reason are the same two "
        "values for every ceiling breach, and the diagnostic column is zero on all seven because "
        "an exhaustion answer carries no code - so the registry's binding, which is what holds "
        "every other refusal to a case, notices nothing. Rule N11 must report BOTH halves: a "
        "dimension the verifier answers on that no entry now pins, and an entry pinning a "
        "dimension no site answers on.",
        CORPUS_MANIFEST,
        lambda text: text.replace("|WallClock|Runtime", "|HostCalls|Runtime"),
    ),
    (
        "K1-the-register-names-a-composition-the-checkout-does-not-have",
        "A row is added for Broiler.VM.Composition.Deleted, which no project in the checkout "
        "builds. TARGET: K1's OTHER direction - the register naming something absent, which "
        "JS-ANDROID-004 and every bundle after it recorded as exercised in memory and never over "
        "the real file. It is the worse of the two directions: an undocumented root is a gap, "
        "while a row for a composition that does not exist reads as a support claim for something "
        "nobody can run. Until 2026-09-02 this injection could not be a control at all - K2 threw "
        "on Single over a project that is not there, K3 threw on a catalog baseline that does not "
        "exist, and K4 blamed a missing closure report - so three tests crashed or misattributed "
        "around the one rule with something accurate to say. K2, K3 and K4 leave a row with no "
        "subject to K1 now, and this fires K1 alone.",
        COMPOSITION_REGISTER,
        lambda text: text.replace(
            ANDROID_REGISTER_ROW,
            ANDROID_REGISTER_ROW +
            "| `Broiler.VM.Composition.Deleted` | demonstration | `com.example.gone` | "
            "`Com.Example.Gone` | none | none registered | none registered | "
            "`docs/evidence/vm-6` | none | none |\n"),
    ),
    (
        "K1-the-register-loses-the-android-row",
        "The Android head's row is deleted from docs/compositions.md while the root stays in the "
        "checkout. K1 ALREADY REJECTS THIS SHAPE THREE WAYS - an undocumented root, a phantom row, "
        "a bad kind - and all three are asserted over lists built in memory inside its own test. "
        "So what was shown is that the function rejects; what was not shown is that the RULE READS "
        "THE REAL REGISTER AND THE REAL CHECKOUT. This is the injection a real drift takes: a root "
        "lands, or is renamed, and the register is not updated. The other rules stay silent on it "
        "by construction - K2, K3 and K4 iterate the rows, so a deleted row is a row they no "
        "longer check - which is why this failure is K1's alone and why nothing else would have "
        "caught it.",
        COMPOSITION_REGISTER,
        lambda text: text.replace(
            ANDROID_REGISTER_ROW,
            ""),
    ),
    (
        "K2-the-register-claims-a-profile-the-android-head-does-not-compose",
        "The Android head's row claims it composes com.example.absent instead of the profile the "
        "head's own catalog table reports. K2 IS THE ONLY RULE THAT COMPARES THOSE TWO: K1 counts "
        "profile IDs against profile assemblies and both counts stay one, K3 compares the baseline "
        "with the retained catalog and neither moves, and K4 reads assemblies rather than "
        "identities. So this fires K2 alone, which is what makes it a control for K2 rather than "
        "another injection K2 happens to notice - the gap JS-ANDROID-003 and JS-ANDROID-004 both "
        "recorded, where K2 fired only as a side effect of the K3 row. The drift it imitates is a "
        "register edited to say what someone believed a composition composes rather than what its "
        "catalog table says it does.",
        COMPOSITION_REGISTER,
        lambda text: text.replace(
            "| `Broiler.VM.Composition.JavaScript.Android` | demonstration | `broiler.javascript` |",
            "| `Broiler.VM.Composition.JavaScript.Android` | demonstration | `com.example.absent` |"),
    ),
    (
        "K2-the-android-row-declares-a-profile-assembly-nothing-references",
        "The Android head's row gains a second profile and its assembly - com.example.ledger and "
        "Com.Example.Ledger - which the head does not reference. TARGET: K2's clause that every "
        "DECLARED profile assembly must be referenced directly, because a composition names its "
        "profiles and that is what composing is. It fires K4 as well and cannot not: K4's allowed "
        "set is built from the row's profile assemblies, so a row that declares one more is a row "
        "whose closure no longer equals what it declares. K1 stays silent because the two counts "
        "move together, which is the only reason this is not a three-rule injection.",
        COMPOSITION_REGISTER,
        lambda text: text.replace(
            "| `Broiler.VM.Composition.JavaScript.Android` | demonstration | `broiler.javascript` "
            "| `Broiler.VM.Profile.JavaScript` |",
            "| `Broiler.VM.Composition.JavaScript.Android` | demonstration | `broiler.javascript`, "
            "`com.example.ledger` | `Broiler.VM.Profile.JavaScript`, `Com.Example.Ledger` |"),
    ),
    (
        "K2-the-android-row-declares-a-different-profile-than-it-references",
        "The Android head's row swaps the profile assembly it declares for one the head does not "
        "reference, keeping the column count intact. TARGET: K2's clause that every non-core "
        "assembly a root REFERENCES must be declared as a profile or a sibling - the direction "
        "that catches a closure growing silently - and it trips the declared-but-unreferenced "
        "clause in the same breath, which is unavoidable when one name replaces another. K4 fires "
        "too and cannot not: it builds its allowed set from this column. K1 stays silent because "
        "the counts hold, which is what distinguishes this from an injection that merely breaks "
        "the row.",
        COMPOSITION_REGISTER,
        lambda text: text.replace(
            "| `Broiler.VM.Composition.JavaScript.Android` | demonstration | `broiler.javascript` "
            "| `Broiler.VM.Profile.JavaScript` |",
            "| `Broiler.VM.Composition.JavaScript.Android` | demonstration | `broiler.javascript` "
            "| `Com.Example.Ledger` |"),
    ),
    (
        "the-register-row-loses-a-cell",
        "One cell of the Android head's row is emptied. THIS CONTROL EXISTS BECAUSE THE PARSER USED "
        "TO ACCEPT IT: it drops empty cells before indexing, so a cleared cell shifted every column "
        "after it and produced a row declaring its SIBLING as its profile assembly and an evidence "
        "path one column over - with K1 green throughout, because the two counts moved together. "
        "It was found by an injection meant to test something else. The parser now compares each "
        "row's cell count with the header's and stops, so the same edit fails loudly and says why.",
        COMPOSITION_REGISTER,
        lambda text: text.replace(
            "| `Broiler.VM.Composition.JavaScript.Android` | demonstration | `broiler.javascript` "
            "| `Broiler.VM.Profile.JavaScript` |",
            "| `Broiler.VM.Composition.JavaScript.Android` | demonstration | `broiler.javascript` "
            "|  |"),
    ),
    (
        "K2-the-android-catalog-table-names-a-different-composition",
        "The catalog baseline's composition line names the execution-only root instead of the "
        "Android head. TARGET: K2's clause that the catalog a bundle retained is the catalog of "
        "the composition the row is about - the one that would catch a table copied from a "
        "neighbouring root. It fires K3 too and cannot not: K3's whole subject is the baseline "
        "against the retained table, so any edit to either is K3's business as well.",
        ANDROID_CATALOG_BASELINE,
        lambda text: text.replace(
            "composition Broiler.VM.Composition.JavaScript.Android",
            "composition Broiler.VM.Composition.JavaScript.ExecutionOnly"),
    ),
    (
        "K2-the-catalog-reports-a-package-identity-the-register-does-not-declare",
        "The catalog baseline's profile line keeps its profile ID and reports a different "
        "Broiler-owned package identity. TARGET: K2's clause comparing the package identities the "
        "catalog reported against the assemblies the register declares - the one that had co-fired "
        "under every assembly-column injection and been nobody's subject. The replacement is "
        "deliberately still `Broiler.*`, which is what keeps the reserved-label clause below "
        "silent; the two controls differ by that prefix and by nothing else. K3 fires too and "
        "cannot not: the baseline is half of what K3 compares.",
        ANDROID_CATALOG_BASELINE,
        lambda text: text.replace(
            "profile broiler.javascript Broiler.VM.Profile.JavaScript 1 0",
            "profile broiler.javascript Broiler.VM.Profile.WebAssembly 1 0"),
    ),
    (
        "K2-the-catalog-composes-the-same-profile-twice",
        "The catalog baseline gains a second copy of its profile line. TARGET: K2's duplicate "
        "clause, which the core also refuses at catalog construction - this is the record-level "
        "half, and it is what would catch a bundle DOCUMENTING a composition the runtime would "
        "have refused. It fires the identity clauses as well, because two IDs where the register "
        "declares one is a disagreement on every comparison K2 makes about them, and K3 because "
        "the baseline moved.",
        ANDROID_CATALOG_BASELINE,
        lambda text: text.replace(
            "profile broiler.javascript Broiler.VM.Profile.JavaScript 1 0\n",
            "profile broiler.javascript Broiler.VM.Profile.JavaScript 1 0\n"
            "profile broiler.javascript Broiler.VM.Profile.JavaScript 1 0\n"),
    ),
    (
        "K2-a-profile-claims-the-reserved-label-under-a-foreign-package",
        "The catalog baseline's profile line keeps the reserved `broiler` first label and reports "
        "a package identity that is not Broiler-owned. TARGET: K2's reserved-label clause, and the "
        "pairing is the point - the label is reserved FOR Broiler rather than forbidden, so what "
        "the core refuses is the COMBINATION. This control and the package-identity one above "
        "differ by one prefix on one word, which is the whole of what this clause adds: with "
        "`Broiler.` the identity clause fires alone, and without it the reserved-label clause "
        "fires as well.",
        ANDROID_CATALOG_BASELINE,
        lambda text: text.replace(
            "profile broiler.javascript Broiler.VM.Profile.JavaScript 1 0",
            "profile broiler.javascript Com.Example.Ledger 1 0"),
    ),
    (
        "K3-the-android-catalog-baseline-drifts-from-what-the-head-printed",
        "The checked-in catalog baseline for the Android head gains a profile line the head never "
        "printed. THE POINT IS THAT THE RULE REACHES THIS ROW: K3 already has a rejecting "
        "direction in its own test, doctored in memory over the FIRST register row, which is a "
        "desktop composition - so nothing showed that the rule reads the Android row's baseline "
        "and the Android row's retained table. A composition registered with artefacts no rule "
        "actually compares is a row that looks governed and is not. It trips K2 as well, and that "
        "is honest rather than sloppy: a catalog naming a profile the register does not name is "
        "two rules' business, and an injection chosen to trip exactly one of them would be one "
        "that flatters a rule rather than one a defect would look like.",
        ANDROID_CATALOG_BASELINE,
        lambda text: text + "profile com.example.stowaway Com.Example.Stowaway 1 0\n",
    ),
    (
        "K4-the-android-closure-ships-an-assembly-the-register-does-not-declare",
        "The retained closure report for the Android head loses its format sibling and gains the "
        "OTHER PROFILE FAMILY'S assembly - the one thing rule N2 exists to keep out of a "
        "JavaScript image. It injects into RETAINED BYTES rather than into source, which is the "
        "direction the corpus-integrity control already takes and the one that would otherwise be "
        "taken on trust: a closure report is a file, and a file nobody checks is a file that can "
        "say anything. K4 must report the assembly the row does not declare.",
        ANDROID_CLOSURE,
        lambda text: text.replace(
            "Broiler.VM.Profile.JavaScript.Format",
            "Broiler.VM.Profile.WebAssembly"),
    ),
    (
        "J3-a-profile-fingerprint-is-stale",
        "The profile's assembly marker keeps its recorded fingerprint while its declaration "
        "changes. This is the control that proves the assurance system REACHES the three new "
        "assemblies rather than merely listing them.",
        PROFILE_MARKER,
        lambda text: text.replace(
            "internal sealed class AssemblyMarker\n{\n}",
            "internal sealed class AssemblyMarker\n{\n    internal const int Injected = 1;\n}"),
    ),
    (
        "J4-a-profile-unit-claims-a-reviewer",
        "The profile's assembly marker claims a human review nobody performed. The value of this "
        "system is that it records the ABSENCE of review, so a mechanism that could turn PENDING "
        "into a name would convert an honest record into a false one.",
        PROFILE_MARKER,
        lambda text: text.replace(
            "// Broiler-Human:        PENDING",
            "// Broiler-Human:        APPROVED; Reviewer=NOBODY; Date=2026-08-31"),
    ),
]


def dirty_tracked_files():
    """
    The tracked files git reports as modified, as component-relative paths.

    A CONTROL CANNOT BE JUDGED ON A FILE THAT IS ALREADY MODIFIED, and the failure this exists for
    is not hypothetical: a collection killed between an injection and its revert leaves the
    injection in the tree, and the next collection reads it as the ORIGINAL. The mutation is then a
    no-op, the control reports "the anchor has moved", and the tree stays wrong - a skip that names
    the wrong cause and a matrix that reads like a refactor rather than like an interrupted run.
    The byte-for-byte guard inside each loop cannot see this, because it only compares a revert
    against what that same run read.
    """
    code, output = run(["git", "status", "--porcelain", "--untracked-files=no"])

    if code != 0:
        return set()

    return {
        line[3:].strip().replace("\\", "/")
        for line in output.splitlines()
        if line.strip()
    }


def skip_reason(path, dirty):
    """Which of the two reasons an injection changed nothing."""
    return (
        "the file is ALREADY MODIFIED in this checkout, so what was read as the original is not "
        "the committed text - a previous collection was interrupted between an injection and its "
        "revert, and this control has judged nothing"
        if path.replace("\\", "/") in dirty
        else "the anchor has moved")


def controls(out):
    """Each control is injected into the real checkout, judged by the suite, and reverted."""
    log = [
        "Every control below is an injection into the real checkout followed by a revert. A",
        "control PASSES when the suite fails while it is injected and passes after the revert.",
        "A control that does not restore its file byte for byte stops the run.",
        "",
    ]

    passed = 0
    skipped = 0
    dirty = dirty_tracked_files()

    for name, why, path, mutate in CONTROLS:
        original = read(path)
        mutated = mutate(original)

        if mutated == original:
            skipped += 1
            log.append(
                f"[{name}] SKIPPED - the injection changed nothing; "
                + skip_reason(path, dirty))
            log.append(f"    file: {path}")
            log.append("")
            continue

        overwrite(path, mutated)
        messages = os.path.join(ROOT, "artifacts", "rule-messages")
        shutil.rmtree(messages, ignore_errors=True)
        os.makedirs(messages, exist_ok=True)

        injected_code, injected_output = suite(messages)
        overwrite(path, original)

        if read(path) != original:
            raise SystemExit(f"control {name} did not restore {path}; stopping with the tree modified")

        reverted_code, _ = suite()

        verdict = "PASS" if injected_code != 0 and reverted_code == 0 else "FAIL"
        passed += 1 if verdict == "PASS" else 0

        log.append(f"[{name}] {verdict}")
        log.append(f"    why:       {why}")
        log.append(f"    file:      {path}")
        log.append(f"    injected:  exit {injected_code}")
        log.append(f"    reverted:  exit {reverted_code}")
        log.append("    failing tests while injected:")
        log.extend(
            f"      {line.strip()}"
            for line in injected_output.splitlines()
            if "[FAIL]" in line)

        # WHAT THE RULES SAID, not only which test went red. The suite reports an empty-collection
        # assertion without printing the collection, so a control over one clause of a many-clause
        # rule could not be told from a control over another. These lines are the rules' own.
        log.extend(rule_messages(messages))
        log.append("")

    log.append(
        f"controls run: {len(CONTROLS)}; controls passed: {passed}; controls SKIPPED: {skipped}")

    if skipped:
        # A skipped control is not a smaller control set, it is a control that was never run while
        # the log still lists it - which is the shape of a bundle that reads stronger than it is.
        # The run is finished and retained either way; main() answers non-zero.
        log.append(
            "A SKIPPED control is a GAP, not a smaller total. Its anchor has moved, so the "
            "injection it names was never made and the row above is a name with nothing behind "
            "it. This collection is not a complete control matrix.")
    log.append("")
    log.append(
        "STATED LIMIT. Rule N2 has a control for its INBOUND half and none for its cross-family "
        "half, because a second profile family does not exist in this graph: an injected edge "
        "would name a project that is not there and the build would fail before any rule ran, so "
        "the suite would go red for the wrong reason. That half has a witness input instead. The "
        "control becomes constructible when the WebAssembly profile's own JS-0 equivalent lands, "
        "and it is named in this bundle's exclusions rather than left as a silent gap.")

    write(os.path.join(out, "negative-controls.log"), "\n".join(log) + "\n")
    return passed, skipped


def publish(project, out_directory, extra, environment=None):
    """Publish one project into a directory, returning the exit code and the log."""
    command = [
        "dotnet", "publish", project, "-c", "Release", "--nologo",
        "-p:TreatWarningsAsErrors=true", "-o", out_directory] + extra

    completed = subprocess.run(
        command, cwd=ROOT, capture_output=True, text=True,
        encoding="utf-8", errors="replace", env=environment)

    return completed.returncode, " ".join(command) + "\n" + (completed.stdout or "") + (completed.stderr or "")


def is_managed(path):
    """
    Whether a PE file carries a CLI header, which is what makes it a managed assembly.

    The core's collection script filters a closure by NAME - anything System.* or Microsoft.* -
    and that is enough on Linux, where the runtime's own native components are .so files a .dll
    glob never sees. On Windows they are .dll files called coreclr, clrjit, hostfxr and so on, and
    a name filter lets every one of them into the report. A closure report is a statement about
    what the composition contributes, so the question it has to ask is whether a file is a managed
    assembly at all - which the PE header answers exactly.
    """
    try:
        with io.open(path, "rb") as handle:
            data = handle.read(1024)
    except OSError:
        return False

    if len(data) < 0x40 or data[:2] != b"MZ":
        return False

    header = int.from_bytes(data[0x3C:0x40], "little")

    if len(data) < header + 24 or data[header:header + 4] != b"PE\0\0":
        return False

    magic = int.from_bytes(data[header + 24:header + 26], "little")
    directories = header + 24 + (96 if magic == 0x10B else 112)
    cli = directories + (14 * 8)

    if len(data) < cli + 8:
        return False

    return int.from_bytes(data[cli + 4:cli + 8], "little") != 0


def find_mstat(project, rid, assembly):
    """ILC's mstat record of a Native AOT image, from the project's intermediate output, or None."""
    native = os.path.join(ROOT, os.path.dirname(project), "obj", "Release", "net10.0", rid, "native", assembly + ".mstat")
    return native if os.path.isfile(native) else None


def closure_of(directory):
    """
    The non-framework managed assemblies a published directory contains.

    Read off the published output rather than derived from the project file, because a reference
    set that looks right can still pull something in through a transitive package, and the linker
    is the only party that knows what actually shipped.
    """
    if not os.path.isdir(directory):
        return []

    return sorted(
        name[:-4] for name in os.listdir(directory)
        if name.endswith(".dll")
        and is_managed(os.path.join(directory, name))
        and not name.startswith("System.")
        and not name.startswith("Microsoft.")
        and name not in ("netstandard.dll", "mscorlib.dll", "WindowsBase.dll"))


def compositions(arguments, out, corpus):
    """
    Publish and run both roots in three modes, and retain what each composed and shipped.

    Three artefacts per composition. The transcript says whether the checks passed in every mode;
    the catalog table says which profiles were composed, compared across modes byte for byte so a
    difference between JIT and Native AOT is a failure rather than a footnote; and the closure
    report lists what the published image actually contains, which is the only form of Native AOT
    evidence the roadmap admits - a linker annotation without execution is insufficient.
    """
    rid = arguments.rid
    binary = ".exe" if platform.system() == "Windows" else ""
    environment = dict(os.environ)

    if platform.system() == "Windows" and os.path.isdir(VS_INSTALLER):
        environment["PATH"] = VS_INSTALLER + os.pathsep + environment["PATH"]

    log = []
    ok = True

    carried = set()

    for slug, assembly, project in COMPOSITIONS:
        catalogs = {}
        closures = ["# closure " + assembly + " rid=" + rid, ""]

        for mode, extra in (
                ("jit", ["-r", rid, "--self-contained", "false", "-p:PublishTrimmed=false"]),
                ("trimmed", ["-r", rid, "--self-contained", "true"]),
                # ILC's record of the image, which rule I3 reads: a Native AOT publish directory holds
                # no managed assembly, so the closure of that mode is the mstat's AssemblyRef table.
                ("aot", ["-r", rid, "-p:PublishAot=true", "-p:IlcGenerateMstatFile=true"])):

            directory = os.path.join(ROOT, "artifacts", "js-publish", slug, mode)
            shutil.rmtree(directory, ignore_errors=True)
            code, text = publish(project, directory, extra, environment)
            log.append("[" + slug + "/" + mode + "] publish exit " + str(code) + "\n" + text)

            if code != 0:
                ok = False
                closures.append("[" + mode + "] publish failed")
                closures.append("")
                continue

            executable = os.path.join(directory, assembly + binary)

            catalog = subprocess.run(
                [executable, "--closure"], capture_output=True, text=True,
                encoding="utf-8", errors="replace")

            catalogs[mode] = catalog.stdout or ""
            log.append("[" + slug + "/" + mode + "] --closure exit " + str(catalog.returncode)
                       + "\n" + catalogs[mode])

            if slug == "executiononly":
                runs = [("corpus", [executable, "--corpus", corpus, "--verbose"])]
            elif slug == "conformance":
                # Every host mode, negatives included: a published image that scored only the
                # positive half would retain a transcript whose totals nobody could compare with a
                # release run's.
                #
                # BOTH SUITES, because they exercise different code. The first scores this front
                # end against declarations naming its own diagnostic codes; the second goes through
                # the ingestion path - the metadata dialect, the two strictness readings, and the
                # rule that refuses to score a refusal this profile did not earn - and a bundle
                # carrying only the first would show a green harness over a path no published image
                # had run.
                runs = [
                    ("js-3a", [
                        executable, "--suite", os.path.join(ROOT, CONFORMANCE_SUITE),
                        "--run", "--include-negative", "--verbose"]),
                    ("ingest-shape", [
                        executable, "--suite", os.path.join(ROOT, INGEST_SUITE),
                        "--dialect", "ingested", "--run", "--include-negative", "--verbose"]),
                ]
            elif slug == "cli":
                # THE END-USER HOST, RUN THE WAY A PERSON RUNS IT: a path on a command line. The
                # sweep prints one row per file and a distribution, and every file under this
                # directory is one the manifest admits, so the exit code is zero and means it.
                runs = [("runs", [executable, os.path.join(ROOT, CLI_RUNS)])]
            else:
                runs = [("checks", [executable, "--checks", "--verbose"])]

            for label, run_arguments in runs:
                result = subprocess.run(
                    run_arguments, capture_output=True, text=True,
                    encoding="utf-8", errors="replace")

                log.append("[" + slug + "/" + mode + "/" + label + "] run exit "
                           + str(result.returncode) + "\n"
                           + (result.stdout or "") + (result.stderr or ""))

                if result.returncode != 0:
                    ok = False

            names = closure_of(directory)
            closures.append("[" + mode + "] " + str(len(names)) + " non-framework assemblies")
            closures.extend(names)
            closures.append("")
            carried.update(names)

            if mode == "aot":
                mstat = find_mstat(project, rid, assembly)
                if mstat is None:
                    closures.append("[aot] no mstat record of the image was found")
                else:
                    shutil.copyfile(mstat, os.path.join(out, "mstat-" + slug + ".mstat"))
                    closures.append("[aot] the image's record is mstat-" + slug + ".mstat")
                closures.append("")

        distinct = {text for text in catalogs.values()}
        log.append("[" + slug + "] catalog tables identical across modes: " + str(len(distinct) <= 1))

        if len(distinct) > 1:
            ok = False

        write(os.path.join(out, "catalog-" + slug + ".txt"), next(iter(catalogs.values()), ""))
        write(os.path.join(out, "closure-" + slug + ".txt"), "\n".join(closures))

    write(os.path.join(out, "publish-and-run.log"), "\n\n".join(log))

    # Rule I7: a closure that carries an admitted package has its upstream identity recorded.
    admitted_packages.write_identities(out, sorted(carried))
    return ok


# The corpus controls: injections the SUITE cannot see.
#
# Every control in CONTROLS above is judged by the test suite, which is right for a rule about the
# graph or about an annotation. A language semantic is not in the suite at all - rule A11 forbids a
# test project to reference a profile assembly, so the behavioural evidence is the composition
# root's own run - and a corpus that could not detect a semantic regression would be a directory of
# bytes rather than a gate. Every control below is judged by running the execution-only root against
# the retained corpus, which is the thing that would have to notice. The set grows; the count is
# read off the list rather than written into this comment, because a comment that carries a total
# is a comment that goes stale on the next entry - which this one did.
CORPUS_CONTROLS = [
    (
        "the-soak-stops-noticing-a-per-cycle-leak",
        "Sixty-four bytes are retained per soak cycle - the smallest leak this check is "
        "worth having. THIS CONTROL EXISTS BECAUSE ITS ABSENCE HID A DEFECT. The band was "
        "2.0 against a baseline taken at cycle 99, and on 2026-09-01 that combination was "
        "found to fail on correct code under Native AOT - while a midpoint baseline at the "
        "same band could not have failed on ANY linear leak, because the ratio "
        "(B + N*L) / (B + N*L/2) rises towards 2.0 and never reaches it. A check nothing "
        "ever made fail is a check nobody knows the shape of, and this is the one that "
        "would have said so.",
        HOST_LIFETIME_CHECKS,
        lambda text: text.replace(
            "internal static class HostLifetimeChecks\n{",
            "internal static class HostLifetimeChecks\n{\n"
            "    private static readonly List<byte[]> Leak = new();\n").replace(
            '            using var runtime = Hosts.Runtime("default", out _);\n'
            "\n            if (runtime is not null && RunOnce(runtime, bytes) == VmOutcome.Normal)",
            '            using var runtime = Hosts.Runtime("default", out _);\n'
            "            Leak.Add(new byte[64]);\n"
            "\n            if (runtime is not null && RunOnce(runtime, bytes) == VmOutcome.Normal)"),
    ),
    (
        "the-language-guards-division-by-zero",
        "Division by zero is made a fault, which is what a calculator does and not what the "
        "language does. The corpus entry recording Infinity must stop agreeing.",
        PROFILE_EXECUTOR,
        lambda text: text.replace(
            "                    stack[top - 2] = JavaScriptValue.Number(\n"
            "                        stack[top - 2].ToNumber() / stack[top - 1].ToNumber());",
            "                    if (stack[top - 1].ToNumber() == 0)\n"
            "                    {\n"
            "                        return VmExecutionStep.Faulted(new JavaScriptFault(\n"
            "                            ProfileId, JavaScriptErrorKind.RangeError, \"division by zero\"));\n"
            "                    }\n\n"
            "                    stack[top - 2] = JavaScriptValue.Number(\n"
            "                        stack[top - 2].ToNumber() / stack[top - 1].ToNumber());"),
    ),
    (
        "strict-equality-stops-comparing-kinds",
        "Strict equality is made to compare numbers whatever the kinds are, so `1 === true` "
        "becomes true. The entry recording false must stop agreeing.",
        PROFILE_VALUE,
        lambda text: text.replace(
            "        if (Kind != other.Kind)\n        {\n            return false;\n        }",
            "        if (Kind != other.Kind)\n        {\n            return ToNumber() == other.ToNumber();\n        }"),
    ),
    (
        "to-uint32-becomes-a-cast",
        "The ToUint32 conversion is replaced by a C# cast, which saturates instead of reducing "
        "modulo 2^32. The bitwise-or entry recording -2147483648 must stop agreeing.",
        PROFILE_VALUE,
        lambda text: text.replace(
            "        var truncated = System.Math.Truncate(value) % 4294967296.0;",
            "        var truncated = (double)(uint)System.Math.Min(System.Math.Max(value, 0), 4294967295.0);"),
    ),
    (
        "the-position-encoding-loses-the-section-index",
        "A code-section position is reported with the artifact-relative marker again, which is "
        "the defect JS-3a corrected. The number stays right and the frame it names goes wrong, so "
        "no outcome, reason or diagnostic code moves - only the four rows that pin a position.",
        PROFILE_POSITION,
        lambda text: text.replace(
            "        return new(codeSectionIndex, codeOffset, line, column);",
            "        return new(OutsideAnySection, codeOffset, line, column);"),
    ),
    (
        "the-position-lookup-takes-the-first-row",
        "The covering-row scan stops at the first row rather than the last one at or before the "
        "offset. Three of the four pinned rows are unaffected; the entry whose refusal sits under "
        "the SECOND row of a two-row table is the one that must notice.",
        PROFILE_POSITION,
        lambda text: text.replace(
            "            line = row.Line;\n            column = row.Column;\n        }",
            "            line = row.Line;\n            column = row.Column;\n            break;\n        }"),
    ),
    (
        "an-entry-point-may-be-reached-with-operands",
        "The fall-through edge into an entry point stops being refused. A program is entered with "
        "an empty operand stack; without this check the artifact is answered by whichever fault "
        "the traversal reaches first, which is the order-dependence JS-3a removed.",
        PROFILE_VERIFIER,
        lambda text: text.replace(
            "            if (isEntry[next] == 1 && after != 0)",
            "            if (false && isEntry[next] == 1 && after != 0)"),
    ),
    (
        "the-constant-pool-is-sized-before-its-count-is-checked",
        "The pool array is allocated from the declared count BEFORE the count is compared against "
        "the limits section's maximum. This is the injection roadmap section 7's third discipline "
        "exists for, and it is the one that shows why the discipline is separate from the corpus: "
        "the outcome, the reason and the diagnostic code are all unchanged, so every replay row "
        "still agrees and only the ORDERING checks notice - a hostile entry declaring sixty "
        "thousand constants charges most of a megabyte from a fifty-seven-byte artifact before "
        "refusing it.",
        PROFILE_VERIFIER,
        lambda text: text.replace(
            "        if (count > sections.MaxConstants)\n"
            "        {\n"
            "            return Invalid(\n"
            "                VmReason.InconsistentStructure,\n"
            "                JavaScriptDiagnosticCode.ConstantCountExceedsDeclaredMaximum,\n"
            "                reader.Position);\n"
            "        }\n"
            "\n"
            "        if (!VmBoundedAllocator.TryAllocate<JavaScriptValue>("
            "in bounds, adapter, count, out var constants))",

            "        if (!VmBoundedAllocator.TryAllocate<JavaScriptValue>("
            "in bounds, adapter, count, out var constants))\n"
            "        {\n"
            "            return VmVerifierOutcome.ResourceExhaustion(\n"
            "                VmBudgetDimension.AllocatedBytes, VmBudgetScope.Artifact);\n"
            "        }\n"
            "\n"
            "        if (count > sections.MaxConstants)\n"
            "        {\n"
            "            return Invalid(\n"
            "                VmReason.InconsistentStructure,\n"
            "                JavaScriptDiagnosticCode.ConstantCountExceedsDeclaredMaximum,\n"
            "                reader.Position);\n"
            "        }\n"
            "\n"
            "        if (!VmBoundedAllocator.TryAllocate<JavaScriptValue>("
            "in bounds, adapter, count, out constants))"),
    ),
    (
        "the-executor-stops-charging-fuel-per-step",
        "The interpreter loop stops charging Fuel for the step it is about to take. Nothing about "
        "one program's ANSWER changes - a counting loop still returns 55 - so the corpus replay is "
        "unmoved. What breaks is every claim that rests on a budget being spent: two siblings under "
        "one parent stop exhausting it, and a host that declined stops declining. This is the "
        "control for the aggregate-budget exercise, and it is judged by the same run.",
        PROFILE_EXECUTOR,
        lambda text: text.replace(
            "            if (!environment.Meter.TryCharge(VmBudgetDimension.Fuel, 1))\n"
            "            {\n"
            "                return VmExecutionStep.ContractViolation(VmReason.AllowanceExhausted);\n"
            "            }",
            "            if (false && !environment.Meter.TryCharge(VmBudgetDimension.Fuel, 1))\n"
            "            {\n"
            "                return VmExecutionStep.ContractViolation(VmReason.AllowanceExhausted);\n"
            "            }"),
    ),
    (
        "the-guidance-loop-stops-keeping-new-answers",
        "The fuzz session's seed pool stops adding a mutant whose published answer nothing has "
        "reached, so the loop offers, counts and remembers - and keeps nothing. Every figure a "
        "session prints about its guidance stays plausible and the seed set silently stays the "
        "retained corpus, which is the state JSC-38 corrected this component for reporting as "
        "coverage-guided. The composition's own wiring check is what notices.",
        FUZZ_TARGET,
        lambda text: text.replace(
            "        if (artifacts.Count < ceiling)",
            "        if (false && artifacts.Count < ceiling)"),
    ),
    (
        "a-tight-ceiling-stops-being-tight",
        "The wall-clock allowance the tight mode states is raised from zero to the profile's own "
        "default, so the host stops declining and the artifact verifies and runs. This is the "
        "control for the seven exhaustion entries: their bytes are a well-formed program and what "
        "refuses them is the host, so a mode that quietly stopped refusing would leave seven rows "
        "recording an answer nothing produced.",
        EXECUTION_ONLY_HOSTS,
        lambda text: text.replace(
            '("tight-wall-clock", VmBudgetDimension.WallClock, 0UL)',
            '("tight-wall-clock", VmBudgetDimension.WallClock, 10_000UL)'),
    ),
    (
        "an-exhaustion-answers-the-neighbouring-dimension",
        "The bounded reader's structural-depth status is mapped onto the section-count dimension. "
        "Both are ceilings, both answer CeilingReached, and both carry no diagnostic code - so the "
        "outcome, the reason and the code are unchanged on every row and the only thing that moves "
        "is the dimension one entry records. This is the injection the dimension column exists "
        "for, and before that column no row in this corpus could have noticed it. Rule N11 fails "
        "on the same injection from the other side, which is the point of having both: the rule "
        "sees an arm nothing answers on, and the replay sees an artifact answered wrongly.",
        PROFILE_VERIFIER,
        lambda text: text.replace(
            "VmBudgetDimension.StructuralDepth, VmBudgetScope.Artifact",
            "VmBudgetDimension.SectionCount, VmBudgetScope.Artifact"),
    ),
    (
        "the-verifier-stops-refusing-unreachable-code",
        "The unreachable-code check is removed, so an artifact carrying bytes no entry point "
        "reaches would verify. The entry recording that rejection must stop agreeing.",
        PROFILE_VERIFIER,
        lambda text: text.replace(
            "            if (boundary[offset] == 1 && height[offset] < 0)",
            "            if (false && boundary[offset] == 1 && height[offset] < 0)"),
    ),
]


def corpus_controls(out, corpus, arguments):
    """Each control is injected, judged by the corpus replay, and reverted."""
    log = [
        "These controls are judged by running the execution-only composition against the retained",
        "corpus, NOT by the test suite. A language semantic is in no test project - rule A11",
        "forbids one to reference a profile assembly - so a corpus that could not detect a",
        "semantic regression would be a directory of bytes rather than a gate.",
        "",
    ]

    passed = 0
    skipped = 0
    dirty = dirty_tracked_files()

    for name, why, path, mutate in CORPUS_CONTROLS:
        original = read(path)
        mutated = mutate(original)

        if mutated == original:
            skipped += 1
            log.append(
                "[" + name + "] SKIPPED - the injection changed nothing; "
                + skip_reason(path, dirty))
            log.append("    file: " + path)
            log.append("")
            continue

        overwrite(path, mutated)
        injected_code, injected_output = replay(corpus)
        overwrite(path, original)

        if read(path) != original:
            raise SystemExit("control " + name + " did not restore " + path)

        reverted_code, _ = replay(corpus)

        verdict = "PASS" if injected_code != 0 and reverted_code == 0 else "FAIL"
        passed += 1 if verdict == "PASS" else 0

        log.append("[" + name + "] " + verdict)
        log.append("    why:       " + why)
        log.append("    file:      " + path)
        log.append("    injected:  exit " + str(injected_code))
        log.append("    reverted:  exit " + str(reverted_code))
        log.extend(
            "      " + line.strip()
            for line in injected_output.splitlines()
            if line.strip().startswith("FAIL"))
        log.append("")

    log.append(
        "corpus controls run: " + str(len(CORPUS_CONTROLS)) + "; passed: " + str(passed) +
        "; SKIPPED: " + str(skipped))

    if skipped:
        log.append(
            "A SKIPPED control is a GAP, not a smaller total: its anchor has moved, so the "
            "injection it names was never made.")

    write(os.path.join(out, "corpus-controls.log"), "\n".join(log) + "\n")
    return passed, skipped


# The fuzz sessions a bundle retains. Seeds and iteration budgets are STATED, because a session
# is a total function of its seed and its seed corpus and a finding is reproduced by naming both.
# There is no wall-clock budget and no thread count: either would make the same session behave
# differently on two machines, which is the nondeterministic failure class this component's own
# gates forbid.
FUZZ_SESSIONS = ((1, 25_000), (2, 25_000), (3, 25_000), (4, 25_000))

# THE SOURCE SESSIONS, and there are fewer of them because one iteration costs more: a mutant here
# is compiled rather than verified, and the front end does more work per input than the reader does.
# Two seeds rather than four for the same reason a session has a stated floor at all - the number is
# the budget, and a budget nobody wrote down is a session whose depth a reader cannot judge.
SOURCE_FUZZ_SESSIONS = ((1, 5_000), (2, 5_000))

# THE MATCHER'S SESSIONS, which are the fourth of roadmap section 7's four surfaces and the last to
# be reached by anything. They cost about what an artifact session costs - a mutant is compiled and
# run against a subject rather than verified - so the budget is the same.
REGEXP_FUZZ_SESSIONS = ((1, 25_000), (2, 25_000))


def fuzz(out, corpus):
    """Run the retained fuzz sessions and keep everything they printed, findings included."""
    log = [
        "Seeded mutation fuzzing over two of roadmap section 7's four surfaces: the verifier, and",
        "the executor over verified-but-adversarial artifacts. A session may not be read as",
        "covering the other two.",
        "",
        "THAT SENTENCE USED TO SAY WHY, AND THE REASON STOPPED BEING TRUE. It read that the source",
        "tokenizer and parser and the regular-expression matcher are surfaces this profile has not",
        "written. All three are written here now - the front end since JS-3b, and the matcher since",
        "the workload programme replaced the translation onto the platform's engine - so what",
        "leaves them uncovered is that these sessions mutate ARTIFACTS and those surfaces consume",
        "SOURCE. The scope is the same and the reason for it is not, which is exactly the shape of",
        "claim a retained log must not carry after it stops holding.",
        "",
        "ANSWER-GUIDED, AND NOT COVERAGE-GUIDED. The adjective is the whole of the claim. A",
        "mutant whose published answer no seed artifact produces is kept as a further seed; the",
        "pool opens as the retained corpus and grows to a ceiling. Each session reports what it",
        "did: how many answers the seeds reached, how many the session ended on, how many mutants",
        "it kept, and the pool size before and after.",
        "",
        "WHAT THAT IS NOT. The signal is the answer this profile PUBLISHES, not an edge the",
        "mutant executed. Two paths to one answer are one signal, and a defect on a path that",
        "answers like its neighbour is invisible to the guidance. Instrumenting for anything",
        "finer would put a coverage host in a published closure or change the assembly under",
        "test, and JSD-0013 records that refusal and what would falsify it.",
        "",
        "THIS HEADER HAS BEEN WRONG BEFORE, IN BOTH DIRECTIONS. It said coverage-guided when the",
        "mutator took no feedback at all, which JSC-38 corrected to NOT coverage-guided. It then",
        "said no session takes feedback after the sessions began taking it. The precise claim is",
        "the one above: feedback by published answer, and no edge coverage anywhere.",
        "",
        "Each session is a total function of its seed and the seed corpus. A session that answers",
        "the same way every time, or that never reaches the executor, exits NON-ZERO rather than",
        "reporting clean iterations it did not earn.",
        "",
    ]

    findings = 0

    for seed, iterations in FUZZ_SESSIONS:
        code, output = run([
            "dotnet", "run", "--project", EXECUTION_ONLY, "-c", "Release", "--no-build",
            "--", "--corpus", corpus, "--fuzz",
            "--seed", str(seed), "--iterations", str(iterations)])

        findings += 1 if code == 1 else 0

        log.append(f"[seed {seed}, {iterations} iterations] exit {code}")
        log.extend("    " + line for line in output.splitlines())
        log.append("")

    # THE SOURCE SURFACE, WHICH THESE SESSIONS DO NOT REACH AND WHICH NO BUNDLE HAD EVER RUN.
    #
    # The paragraph above says why: these mutate ARTIFACTS, and the tokenizer, the parser and the
    # lowering consume SOURCE. That was a scope statement with nothing on the other side of it -
    # the slice-compiler root has carried a source session since the front end was written, and no
    # collection had ever invoked it, so "no session reaches them" was true of the retained
    # evidence rather than of the checkout. It is invoked here.
    #
    # It runs in ONE mode rather than three: a session is a total function of its seed and its seed
    # set, so the same session under Native AOT would produce the same transcript, and retaining
    # three copies of one answer would read as three pieces of evidence.
    log.append("")
    log.append(
        "THE SOURCE SURFACE, run by the root that carries the lowering. The sessions above mutate "
        "artifacts; this one mutates source and reaches the tokenizer, the parser and the lowering "
        "- the surface JSC-47 recorded as existing and unfuzzed. The matcher is still reached by "
        "no session at all.")
    log.append("")

    for seed, iterations in SOURCE_FUZZ_SESSIONS:
        code, output = run([
            "dotnet", "run", "--project", SLICE_COMPILER, "-c", "Release", "--no-build",
            "--", "--fuzz", os.path.join(corpus, "source"),
            "--seed", str(seed), "--iterations", str(iterations)])

        findings += 1 if code == 1 else 0

        log.append(f"[source, seed {seed}, {iterations} iterations] exit {code}")
        log.extend("    " + line for line in output.splitlines())
        log.append("")

    # THE MATCHER, WHICH WAS THE LAST SURFACE REACHED BY NOTHING. It was excused as ABSENT until
    # the workload programme wrote a matcher of this component's own, and after that the excuse was
    # wrong and the gap was real - bundle JS-7-001 names it in its exclusions in those words. Both
    # halves of the input are guest-controlled, so both the pattern and the subject are mutated.
    log.append("")
    log.append(
        "THE MATCHER, over pattern and subject. Its two declared refusals - a pattern that is not "
        "one, and a ceiling it declares for itself - are answers; any other exception escaping is "
        "a counterexample, because the caller that turns these into guest-visible answers knows "
        "about exactly two.")
    log.append("")

    for seed, iterations in REGEXP_FUZZ_SESSIONS:
        code, output = run([
            "dotnet", "run", "--project", EXECUTION_ONLY, "-c", "Release", "--no-build",
            "--", "--fuzz-regexp", "--seed", str(seed), "--iterations", str(iterations)])

        findings += 1 if code == 1 else 0

        log.append(f"[regexp, seed {seed}, {iterations} iterations] exit {code}")
        log.extend("    " + line for line in output.splitlines())
        log.append("")

    log.append(
        f"sessions: {len(FUZZ_SESSIONS)} over artifacts, {len(SOURCE_FUZZ_SESSIONS)} over source "
        f"and {len(REGEXP_FUZZ_SESSIONS)} over the matcher; sessions reporting a finding: "
        f"{findings}")

    if findings:
        log.append(
            "A FINDING IS NOT CLOSED BY THIS LOG. Roadmap section 7 requires a counterexample to "
            "be closed by a named regression and never by an allow-list entry: the minimized "
            "input becomes a corpus entry with a recorded answer, and the defect is fixed.")

    write(os.path.join(out, "fuzz.log"), "\n".join(log) + "\n")
    return findings


# The fuzz controls: injections judged by a FUZZ SESSION rather than by the suite or the replay.
# A session that finds nothing is worth exactly as much as the demonstration that it would have
# found something, and this is that demonstration. Each one is a defect a hand-written corpus entry
# also catches - that is what the corpus is for - and what these show is that a session reaches the
# same class from bytes nobody wrote.
# Each fuzz control names the exit code the injected session must produce. ONE is a finding -
# exit 1, the code a counterexample uses - and the others are session-integrity codes: a session
# that cannot be read as covering what it claims exits non-zero with a code of its own, and a
# control for one of those clauses has to be judged against that code rather than against a
# finding it was never going to produce.
FUZZ_CONTROLS = [
    (
        "the-session-stops-offering-mutants-to-the-seed-pool",
        "The feedback loop's offer is deleted, so the session draws every mutant from the retained "
        "corpus and never grows its seed set. NOTHING ELSE IN A SESSION'S OUTPUT MOVES - the "
        "histogram, the counterexample count and the verified count are all unchanged - which is "
        "why the session counts its own offers and refuses to be read as guided when the count is "
        "short. Exit 5, not 1: this is a session that may not be believed rather than a defect it "
        "found.",
        FUZZ_TARGET,
        lambda text: text.replace(
            "            pool.Consider(input, Coverage(observation));",
            "            _ = Coverage(observation);"),
        5,
    ),
    (
        "the-constant-index-is-admitted-unchecked",
        "The verifier stops checking a LoadConstant operand against the pool size. The artifact "
        "then verifies and the executor indexes past the pool - the core catches the exception and "
        "reports a fault the profile did not author, which is the executor-surface invariant. "
        "TWENTY-FIVE THOUSAND UNDIRECTED ITERATIONS DID NOT FIND THIS, and the operand-targeting "
        "mutation was written because of it; the session finds it in under two hundred now.",
        PROFILE_VERIFIER,
        lambda text: text.replace(
            "            return index < constantCount\n                ? Ok",
            "            return true\n                ? Ok"),
        1,
    ),
]


# THE MATCHER'S CONTROL, judged by a MATCHER SESSION rather than by an artifact one. The two
# sessions mutate different things and reach different code, so a control for one says nothing
# about the other - and a matcher session that reported nothing would otherwise be worth nothing,
# which is the whole reason every session in this file has a control beside it.
REGEXP_CONTROLS = [
    (
        "the-adapter-throws-something-it-does-not-declare",
        "A pattern the library refuses becomes an ordinary exception instead of the guest's SyntaxError. "
        "The core catches it and reports a profile fault with no payload, an answer no guest could be "
        "given - which is what this session calls a counterexample and what the control demonstrates it "
        "would catch. Exit 1: a finding.",
        PROFILE_MATCHER,
        lambda text: text.replace(
            '            throw engine.Error(\n                "SyntaxError", "Invalid regular expression: /"',
            '            throw new System.InvalidOperationException("Invalid regular expression: /"'),
        1,
    ),
]


def fuzz_controls(out, corpus):
    """Each control is injected, judged by a fuzz session, and reverted."""
    log = [
        "These controls are judged by a FUZZ SESSION. A session that reports no counterexample is",
        "worth what the demonstration that it would have reported one is worth, and nothing more.",
        "",
        "A control PASSES when the injected session exits with the code its own row names, and 0",
        "after the revert. Any other exit code is a session that failed for a reason unrelated to",
        "the injection, and is not a pass. Most rows name 1 - a finding - and a row about a clause",
        "the session judges about ITSELF names that clause's own code, because a session that may",
        "not be believed is not a session that found something.",
        "",
    ]

    passed = 0
    skipped = 0
    dirty = dirty_tracked_files()

    for name, why, path, mutate, expected in FUZZ_CONTROLS:
        original = read(path)
        mutated = mutate(original)

        if mutated == original:
            skipped += 1
            log.append(
                "[" + name + "] SKIPPED - the injection changed nothing; "
                + skip_reason(path, dirty))
            log.append("    file: " + path)
            log.append("")
            continue

        overwrite(path, mutated)
        injected_code, injected_output = fuzz_session(corpus)
        overwrite(path, original)

        if read(path) != original:
            raise SystemExit("control " + name + " did not restore " + path)

        reverted_code, _ = fuzz_session(corpus)

        # The injected session RETAINED its finding, and that finding is an artefact of a defect
        # this control put there and took away again. Leaving it on disk would put an unresolved
        # counterexample in the tree for a defect that does not exist, which reads as the one thing
        # a fuzz finding must never read as. A control reverts everything it did, not only the
        # source.
        findings = os.path.join(os.path.dirname(corpus), "js-1-fuzz-findings")

        if os.path.isdir(findings):
            shutil.rmtree(findings)

        verdict = "PASS" if injected_code == expected and reverted_code == 0 else "FAIL"
        passed += 1 if verdict == "PASS" else 0

        log.append("[" + name + "] " + verdict)
        log.append("    why:       " + why)
        log.append("    file:      " + path)
        log.append(
            "    injected:  exit " + str(injected_code) + " (expected " + str(expected) + ")")
        log.append("    reverted:  exit " + str(reverted_code))
        log.extend(
            "      " + line.strip()
            for line in injected_output.splitlines()
            if "FINDING" in line or "minimized" in line or "may not be read as guided" in line
            or line.strip().startswith("a verified"))
        log.append("")

    # THE MATCHER'S CONTROLS, judged by a MATCHER SESSION. Same shape, different session, because
    # a control for one surface says nothing about another.
    log.append("")
    log.append(
        "THE MATCHER'S CONTROLS, judged by a matcher session rather than by an artifact one.")
    log.append("")

    for name, why, path, mutate, expected in REGEXP_CONTROLS:
        original = read(path)
        mutated = mutate(original)

        if mutated == original:
            skipped += 1
            log.append(
                "[" + name + "] SKIPPED - the injection changed nothing; "
                + skip_reason(path, dirty))
            log.append("    file: " + path)
            log.append("")
            continue

        overwrite(path, mutated)
        injected_code, injected_output = regexp_session()
        overwrite(path, original)

        if read(path) != original:
            raise SystemExit("control " + name + " did not restore " + path)

        reverted_code, _ = regexp_session()

        verdict = "PASS" if injected_code == expected and reverted_code == 0 else "FAIL"
        passed += 1 if verdict == "PASS" else 0

        log.append("[" + name + "] " + verdict)
        log.append("    why:       " + why)
        log.append("    file:      " + path)
        log.append(
            "    injected:  exit " + str(injected_code) + " (expected " + str(expected) + ")")
        log.append("    reverted:  exit " + str(reverted_code))
        log.extend(
            "      " + line.strip()
            for line in injected_output.splitlines()
            if "COUNTEREXAMPLE" in line)
        log.append("")

    log.append(
        "fuzz controls run: " + str(len(FUZZ_CONTROLS) + len(REGEXP_CONTROLS)) +
        "; passed: " + str(passed) + "; SKIPPED: " + str(skipped))

    if skipped:
        log.append(
            "A SKIPPED control is a GAP, not a smaller total: its anchor has moved, so the "
            "injection it names was never made.")

    write(os.path.join(out, "fuzz-controls.log"), "\n".join(log) + "\n")
    return passed, skipped


# The android controls: injections judged by a RUN ON A DEVICE.
#
# The bundle that first collected the Android head recorded having no negative control, and named
# that a gap rather than a decision. This is the gap closed. Nothing in the tables above can judge
# this head: a suite may not reference a profile assembly, the corpus replay judges a desktop
# process, and a fuzz session is a desktop process too. What judges an Android head is an Android
# head that ran, so these controls inject, build, install, launch and read logcat.
#
# A control PASSES when the injected run does NOT print the sentinel and the reverted run does.
# The direction matters for the same reason it matters in the lane: an application hands no exit
# code to anything, so the evidence that a run happened is the sentinel, and its absence is what a
# broken run and a failed check have in common.
ANDROID_CONTROLS = [
    (
        "the-extraction-changes-one-byte",
        "The resource extraction flips one byte on its way to the cache directory. THIS IS THE "
        "CONTROL FOR AN ANDROID-SPECIFIC CLAIM: the corpus travels into this image as embedded "
        "resources and is written out before the replay opens it, and the bundle's argument that "
        "the round trip cannot corrupt the evidence rests on the replay re-hashing every entry. "
        "Until this control ran, that argument was asserted rather than shown. The injected run "
        "must report a hash MISMATCH rather than a passing replay.",
        ANDROID_HEAD,
        lambda text: text.replace(
            "            stream.CopyTo(file);",
            "            var injected = new System.IO.MemoryStream();\n"
            "            stream.CopyTo(injected);\n"
            "            var raw = injected.ToArray();\n"
            "            raw[^1] ^= 0xFF;\n"
            "            file.Write(raw, 0, raw.Length);"),
    ),
    (
        "the-language-guards-division-by-zero-on-the-device",
        "Division by zero is made a fault in the PROFILE, which is what a calculator does and not "
        "what the language does - the same injection a desktop corpus control uses. It is judged "
        "here by a device run instead, and that is the point: it shows this head detects a real "
        "engine regression on Android rather than only detecting its own plumbing. The corpus "
        "entry recording Infinity must stop agreeing, on the device.",
        PROFILE_EXECUTOR,
        lambda text: text.replace(
            "                    stack[top - 2] = JavaScriptValue.Number(\n"
            "                        stack[top - 2].ToNumber() / stack[top - 1].ToNumber());",
            "                    if (stack[top - 1].ToNumber() == 0)\n"
            "                    {\n"
            "                        return VmExecutionStep.Faulted(new JavaScriptFault(\n"
            "                            ProfileId, JavaScriptErrorKind.RangeError, \"guarded\"));\n"
            "                    }\n\n"
            "                    stack[top - 2] = JavaScriptValue.Number(\n"
            "                        stack[top - 2].ToNumber() / stack[top - 1].ToNumber());"),
    ),
]

ANDROID_SENTINEL = "broiler-js-android: 6 checks passed"


def adb():
    """The adb this machine has, or None when there is no Android SDK to drive."""
    roots = [
        os.environ.get("ANDROID_SDK_ROOT"),
        os.environ.get("ANDROID_HOME"),
        os.path.join("C:\\", "Program Files (x86)", "Android", "android-sdk"),
    ]

    for root in roots:
        if not root:
            continue

        for name in ("adb.exe", "adb"):
            candidate = os.path.join(root, "platform-tools", name)

            if os.path.exists(candidate):
                return candidate

    return None


def android_run(tool):
    """Reinstall the head, launch it, and answer what logcat holds for its tag."""
    # UNINSTALLED FIRST, and this is what made the first run of these controls meaningless. After
    # a revert the build is up to date, MSBuild skips the Install target in five seconds, and the
    # device keeps running the APK the INJECTED build put there - so the reverted run reproduces
    # the injection and every control reports FAIL for the same wrong reason. Removing the package
    # makes each install a real one.
    subprocess.run([tool, "uninstall", ANDROID_PACKAGE], cwd=ROOT, capture_output=True, text=True)

    # AND THE INTERMEDIATES GO WITH IT. An Android build that changes a source file and rebuilds
    # in place can produce an APK whose Java stubs no longer match its managed side; the result is
    # UnsatisfiedLinkError on n_onCreate at launch, which reads as a code fault and is a stale
    # obj/ directory. A harness that edits, builds, reverts and builds again hits it every time,
    # so each run here starts from nothing. It costs about a minute per build and buys a result
    # that means what it says.
    for stale in ("obj", "bin"):
        shutil.rmtree(os.path.join(ROOT, ANDROID_PROJECT, stale), ignore_errors=True)

    code, output = run([
        "dotnet", "build", ANDROID_PROJECT, "-c", "Release", "-f", "net10.0-android36.0",
        "-p:RuntimeIdentifier=android-x64", "-t:Install", "--nologo"])

    if code != 0:
        return code, output

    subprocess.run([tool, "logcat", "-c"], cwd=ROOT, capture_output=True, text=True)
    subprocess.run(
        [tool, "shell", "monkey", "-p", ANDROID_PACKAGE, "-c",
         "android.intent.category.LAUNCHER", "1"],
        cwd=ROOT, capture_output=True, text=True)
    time.sleep(30)

    return run([tool, "logcat", "-d", "-s", "broiler-js-android:*"])


def android_controls(out):
    """Each control is injected, judged by a run on a device, and reverted."""
    log = [
        "These controls are judged by an ANDROID HEAD THAT RAN. Nothing in the other tables can:",
        "a suite may not reference a profile assembly, and the corpus replay and the fuzz session",
        "are both desktop processes. A control PASSES when the injected run does not print the",
        "sentinel and the reverted run does.",
        "",
        "An application hands no exit code to a harness, so the sentinel's ABSENCE is what a",
        "broken run and a failed check have in common - which is the direction this reads. A",
        "control that looked for the word FAIL would pass on a run that never started.",
        "",
    ]

    tool = adb()

    if tool is None:
        log.append(
            "SKIPPED ENTIRELY - no Android SDK on this machine, so no control here was injected. "
            "That is a GAP in this collection and not a smaller total.")
        write(os.path.join(out, "android-controls.log"), "\n".join(log) + "\n")
        return 0, len(ANDROID_CONTROLS)

    passed = 0
    skipped = 0
    dirty = dirty_tracked_files()

    for name, why, path, mutate in ANDROID_CONTROLS:
        original = read(path)
        mutated = mutate(original)

        if mutated == original:
            skipped += 1
            log.append(
                "[" + name + "] SKIPPED - the injection changed nothing; "
                + skip_reason(path, dirty))
            log.append("    file: " + path)
            log.append("")
            continue

        overwrite(path, mutated)
        injected_code, injected_output = android_run(tool)
        overwrite(path, original)

        if read(path) != original:
            raise SystemExit("control " + name + " did not restore " + path)

        reverted_code, reverted_output = android_run(tool)

        injected_sentinel = ANDROID_SENTINEL in injected_output
        reverted_sentinel = ANDROID_SENTINEL in reverted_output
        verdict = "PASS" if not injected_sentinel and reverted_sentinel else "FAIL"
        passed += 1 if verdict == "PASS" else 0

        log.append("[" + name + "] " + verdict)
        log.append("    why:       " + why)
        log.append("    file:      " + path)
        log.append("    injected:  sentinel " + ("present" if injected_sentinel else "ABSENT"))
        log.append("    reverted:  sentinel " + ("present" if reverted_sentinel else "ABSENT"))
        log.extend(
            "      " + line.split("broiler-js-android:")[-1].strip()
            for line in injected_output.splitlines()
            if "FAIL" in line or "MISMATCH" in line or "unhandled" in line)
        log.append("")

    log.append(
        "android controls run: " + str(len(ANDROID_CONTROLS)) + "; passed: " + str(passed) +
        "; SKIPPED: " + str(skipped))

    if skipped:
        log.append(
            "A SKIPPED control is a GAP, not a smaller total: its anchor has moved, so the "
            "injection it names was never made.")

    write(os.path.join(out, "android-controls.log"), "\n".join(log) + "\n")
    return passed, skipped


def regexp_session(seed=1, iterations=25_000):
    """Rebuild and run one matcher session, returning its exit code and output."""
    code, text = run(["dotnet", "build", SOLUTION, "-c", "Release", "--nologo"])

    if code != 0:
        return code, text

    return run([
        "dotnet", "run", "--project", EXECUTION_ONLY, "-c", "Release", "--no-build",
        "--", "--fuzz-regexp", "--seed", str(seed), "--iterations", str(iterations)])


def fuzz_session(corpus, seed=1, iterations=25_000):
    """Rebuild and run one fuzz session, returning its exit code and output."""
    code, text = run(["dotnet", "build", SOLUTION, "-c", "Release", "--nologo"])

    if code != 0:
        return code, text

    return run([
        "dotnet", "run", "--project", EXECUTION_ONLY, "-c", "Release", "--no-build",
        "--", "--corpus", corpus, "--fuzz", "--seed", str(seed), "--iterations", str(iterations)])


# The corpus entries this check mutates. One control entry and one malformed entry, because the
# replay compares a different field for each: a control's completion VALUE and a malformed entry's
# diagnostic code. A check that only ever mutated one of the two would leave the other half of the
# comparison unexercised.
# The corpus-integrity harness lives in eng/corpus-integrity.py rather than here, and it moved
# there when it acquired a second caller. The CI lane runs the same discipline against the
# PUBLISHED Native AOT image, where this function runs it through `dotnet run`; one discipline
# written twice is one discipline that diverges on its first edit. What stays here is the choice
# of replay command and the retention of what the harness printed.
CORPUS_INTEGRITY = os.path.join("eng", "corpus-integrity.py")


def corpus_integrity(out, corpus):
    """Run the shared corpus-integrity harness against this collection's replay command."""
    code, output = run([
        sys.executable, CORPUS_INTEGRITY, "--corpus", corpus_relative(corpus), "--",
        "dotnet", "run", "--project", EXECUTION_ONLY, "-c", "Release", "--no-build",
        "--", "--corpus", corpus])

    if not output.endswith("\n"):
        output += "\n"

    write(os.path.join(out, "corpus-integrity.log"), output)
    return code


def corpus_relative(corpus):
    """The corpus path relative to the component root, which is what the byte helpers take."""
    return os.path.relpath(corpus, ROOT)


def replay(corpus):
    """Rebuild and run the execution-only root against the retained corpus."""
    code, text = run(["dotnet", "build", SOLUTION, "-c", "Release", "--nologo"])

    if code != 0:
        return code, text

    return run([
        "dotnet", "run", "--project", EXECUTION_ONLY, "-c", "Release", "--no-build",
        "--", "--corpus", corpus])


def hashes(out, paths):
    lines = []

    for path in sorted(paths):
        full = os.path.join(ROOT, path)

        if not os.path.exists(full):
            lines.append(f"{'<missing>':<64}  {path}")
            continue

        with io.open(full, "rb") as handle:
            digest = hashlib.sha256(handle.read()).hexdigest()

        lines.append(f"{digest}  {path}")

    write(os.path.join(out, "hashes.txt"), "\n".join(lines) + "\n")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--bundle", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--milestone", default="JS-0")
    parser.add_argument("--owner", default="profile architecture owner (unassigned identity)")
    parser.add_argument("--reviewer", default="NONE - nothing here has been reviewed")
    parser.add_argument("--skip-controls", action="store_true")
    parser.add_argument("--skip-fuzz", action="store_true")
    parser.add_argument("--skip-publish", action="store_true")
    parser.add_argument("--rid", default="win-x64" if platform.system() == "Windows" else "linux-x64")
    parser.add_argument("--corpus", default=os.path.join("src", "tests", "corpus", "js-1"))
    arguments = parser.parse_args()

    out = os.path.join(ROOT, arguments.out)
    os.makedirs(out, exist_ok=True)

    identity(arguments, out)
    environment(out)
    snapshot_identity(out)

    code, output = run(["dotnet", "build", SOLUTION, "-c", "Release", "--nologo"])
    write(os.path.join(out, "build.log"), f"exit {code}\n\n{output}")

    code, output = suite()
    write(os.path.join(out, "suite.log"), f"exit {code}\n\n{output}")

    gate_code, gate_output = run([
        "dotnet", "test", os.path.join("src", "tests", "Broiler.VM.Architecture.Tests"),
        "-c", "Release", "--nologo"])
    write(os.path.join(out, "assurance-gate.log"), f"exit {gate_code}\n\n{gate_output}")

    release_environment = dict(os.environ, BROILER_ASSURANCE_RELEASE="1")
    completed = subprocess.run(
        ["dotnet", "test", os.path.join("src", "tests", "Broiler.VM.Architecture.Tests"),
         "-c", "Release", "--nologo"],
        cwd=ROOT, capture_output=True, text=True, encoding="utf-8", errors="replace",
        env=release_environment)

    write(
        os.path.join(out, "assurance-release.log"),
        "The release mode is EXPECTED to refuse. Every relevant unit in this component is\n"
        "HUMAN_PENDING, the profile's three among them, so a release gate that passed here would\n"
        "be the defect. What this log is read for is that each blocking declaration is named\n"
        "individually rather than counted.\n\n"
        f"exit {completed.returncode}\n\n{(completed.stdout or '') + (completed.stderr or '')}")

    corpus = os.path.join(ROOT, arguments.corpus)

    # THE ANSWER `compositions` ALREADY COMPUTED, READ RATHER THAN DISCARDED. It publishes each
    # composition root in three modes and runs it, and it has always tracked whether every one of
    # those runs exited zero - and this call has always thrown that away. So a published image
    # whose run FAILED was written into `publish-and-run.log` beside every image whose run passed,
    # the bundle was retained, and the collection reported success. Bundle JSW-10-001 was retained
    # that way: its transcript carries four `threw` rows and a non-zero exit from the end-user
    # host's sweep, and the first thing to notice was a CI publish job. A gate whose result nobody
    # reads is a log.
    published = True

    if not arguments.skip_publish:
        published = compositions(arguments, out, corpus)

    skipped = 0

    if not arguments.skip_fuzz:
        fuzz(out, corpus)

    if not arguments.skip_controls:
        corpus_integrity(out, corpus)
        _, suite_skipped = controls(out)
        _, corpus_skipped = corpus_controls(out, corpus, arguments)
        _, fuzz_skipped = fuzz_controls(out, corpus)
        _, android_skipped = android_controls(out)
        skipped = suite_skipped + corpus_skipped + fuzz_skipped + android_skipped

    hashes(out, [
        SOLUTION,
        PROFILE_PROJECT,
        FORMAT_PROJECT,
        COMPILER_PROJECT,
        PROFILE_MARKER,
        os.path.join("src", "Broiler.VM.Profile.JavaScript.Format", "AssemblyMarker.cs"),
        os.path.join("src", "Broiler.VM.Profile.JavaScript.Compiler", "AssemblyMarker.cs"),
        os.path.join("src", "tests", "Broiler.VM.Architecture.Tests", "rules.register.json"),
        os.path.join("src", "tests", "Broiler.VM.Architecture.Tests", "graph.manifest.json"),
        os.path.join(PROFILE_ROOT, "docs", "roadmap.md"),
        os.path.join(PROFILE_ROOT, "docs", "roadmap.delivery.md"),
        os.path.join(PROFILE_ROOT, "docs", "roadmap.gates.md"),
        os.path.join(PROFILE_ROOT, "docs", "roadmap.status.md"),
        os.path.join(PROFILE_ROOT, "docs", "decisions", "0001-placement-identity-and-assembly-topology.md"),
        os.path.join(PROFILE_ROOT, "docs", "decisions", "0002-feature-manifest-allocation.md"),
        os.path.join(PROFILE_ROOT, "docs", "decisions", "0003-deployment-composition-labels.md"),
        os.path.join(PROFILE_ROOT, "docs", "decisions", "0004-limit-defaults-hard-maxima-and-the-budget-matrix.md"),
        os.path.join(PROFILE_ROOT, "docs", "decisions", "0005-the-seed-waited-on-set-and-snapshot-stop-condition.md"),
        os.path.join(PROFILE_ROOT, "docs", "decisions", "0006-assurance-evidence-and-rules-adoption.md"),
        os.path.join(PROFILE_ROOT, "docs", "decisions", "0007-cross-profile-position-and-amendment-grading.md"),
        os.path.join(PROFILE_ROOT, "docs", "decisions", "0008-format-version-1-the-entry-point-and-what-js-1-corrected.md"),
        os.path.join(PROFILE_ROOT, "docs", "decisions", "0009-the-diagnostic-registry-and-the-position-encoding.md"),
        os.path.join(PROFILE_ROOT, "docs", "decisions", "0010-which-review-rules-govern-this-profiles-documents.md"),
        os.path.join(PROFILE_ROOT, "docs", "decisions", "0011-the-value-frame-and-call-abi.md"),
        os.path.join(PROFILE_ROOT, "docs", "decisions", "0012-the-profile-api-baseline-and-where-its-clause-lives.md"),
        PROFILE_API_BASELINE,
        REGISTRY,
        PROFILE_POSITION,
        os.path.join(arguments.corpus, "corpus.manifest"),
    ])

    print(f"collected {arguments.bundle} into {arguments.out}")

    # BOTH COMPLAINTS ARE PRINTED, not the first of them. A collection that failed two ways and
    # reported one would send a reader to fix that one and re-run for the other.
    complaints = []

    if not published:
        # Same shape as the skipped-control complaint and for the same reason: everything is
        # written, and the exit code is what stops a failed publish-and-run from being read as one
        # that passed. Which of the runs failed is in `publish-and-run.log`, named with its exit
        # code, rather than summarised here.
        complaints.append(
            "broiler-js-evidence: a published image did not publish, did not run clean, or "
            "composed a different catalog than another mode. The bundle is retained and its "
            "publish-and-run transcript is NOT a clean one.")

    if skipped:
        # Everything is written; the exit code is what stops a skipped control from being read as
        # a control that passed. The JS-3a collection found this the hard way: a refactor moved an
        # anchor, the log said SKIPPED, and nothing else did.
        complaints.append(
            f"broiler-js-evidence: {skipped} control(s) SKIPPED because their anchors have moved. "
            "The bundle is retained and is NOT a complete control matrix.")

    for complaint in complaints:
        print(complaint)

    return 1 if complaints else 0


if __name__ == "__main__":
    sys.exit(main())
