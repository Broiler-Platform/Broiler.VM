"""Judge the JavaScript host on its own command line, over files, with nothing injected.

WHY THIS IS A SCRIPT AND NOT A TEST METHOD. The subject is a PUBLISHED BINARY: its argument
parsing, its exit codes, which of its two output streams carries which message, and what it does
with a file that is not UTF-8. None of that is reachable from a test project - rule A11 forbids a
test project to reference a profile assembly, so a test could not compose the host at all, and a
test that called an internal type would be judging something a user cannot invoke.

WHAT IT DELIBERATELY DOES NOT DO. It patches no source, reaches for no internal, and embeds no
JavaScript. Every case is a row in `src/tests/cli/expected.txt` naming a command line and the exit
code it must answer with; the inputs are files in that tree. A control here is an INPUT, which is
the whole point: this is the host as a person meets it.
"""

import argparse
import concurrent.futures
import io
import os
import platform
import subprocess
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SUITE = os.path.join(ROOT, "src", "tests", "cli")
EXPECTED = os.path.join(SUITE, "expected.txt")
PROJECT = os.path.join(
    "src", "compositions", "Broiler.VM.Composition.JavaScript.Cli",
    "Broiler.VM.Composition.JavaScript.Cli.csproj")
BINARY_NAME = "Broiler.VM.Composition.JavaScript.Cli"


STREAMS = ("out", "err", "both")

# The processor the host judged runs on. The variable is for a host of another processor's under an emulator.
PROCESSOR = os.environ.get("BROILER_HOST_PROCESSOR", platform.machine()).lower()
X64 = PROCESSOR in ("x86_64", "amd64")
NATIVE = X64 or PROCESSOR in ("arm64", "aarch64")

# Which of the sets of machines the table names this one is in.
SETS = {"[everywhere]": True, "[native]": NATIVE, "[x86-64]": X64, "[elsewhere]": not NATIVE}

# The machine-code form of this machine and another one's, for the rows that name them.
CONVENTIONS = (
    ("arm64-aapcs64", "x86-64-sysv") if PROCESSOR in ("arm64", "aarch64")
    else ("x86-64-win64", "x86-64-sysv") if os.name == "nt" else ("x86-64-sysv", "x86-64-win64"))

# A ROW THAT NAMES A FORM, A CONTAINER OR A SMALLER SURFACE IS ABOUT THAT, and one that asks the host about itself
# runs nothing: neither has an answer in another form to compare.
OWN = {
    "--slice", "--numeric", "--ubc", "--no-ubc", "--native", "--handle-stress",
    "--help", "--version", "--closure", "--host-surface", "--count",
}


def rows(path):
    """Every case: the argument words, the exit code, the substring, and the stream it is read on.

    WHICH STREAM CARRIES A MESSAGE IS PART OF WHAT THIS HOST PROMISES, so a row can say it. The
    fourth field is `out`, `err`, or absent for both together, and a substring that begins with `!`
    must NOT appear in the stream named. Without the pair of them the placement is untestable: a
    line that moved from standard error to standard output would still be found by a match over the
    two concatenated, and the harness that hashes standard output as a lane's answer would be the
    one to discover it.
    """
    cases = []
    applies = True

    for number, line in enumerate(io.open(path, encoding="utf-8").read().splitlines(), start=1):
        text = line.strip()

        if len(text) == 0 or text.startswith("#"):
            continue

        # A ROW ABOUT MACHINE CODE HAS ONE ANSWER ON THE PROCESSOR IT IS FOR AND ANOTHER ELSEWHERE, and both are
        # promised. The line in brackets says which machines the rows after it are for.
        if text.startswith("["):
            if text not in SETS:
                raise SystemExit(f"{path}:{number}: `{text}` names no set of machines")

            applies = SETS[text]
            continue

        if not applies:
            continue

        text = text.replace("{host}", CONVENTIONS[0]).replace("{other}", CONVENTIONS[1])
        parts = text.split("|")

        if len(parts) not in (3, 4):
            raise SystemExit(
                f"{path}:{number}: `{text}` is not `args|exit|substring` or "
                "`args|exit|substring|out|err`")

        stream = parts[3] if len(parts) == 4 else "both"

        if stream not in STREAMS:
            raise SystemExit(
                f"{path}:{number}: `{stream}` is not one of {', '.join(STREAMS)}")

        cases.append((number, parts[0].split(), int(parts[1]), parts[2], stream))

    return cases


def shorten(path):
    """The path relative to the checkout where that is expressible, and the path otherwise.

    An expectation table given on the command line may sit on another drive, and on Windows
    `relpath` raises rather than returning an absolute path when the two have no common root.
    """
    try:
        return os.path.relpath(path, ROOT)
    except ValueError:
        return path


def binary(built):
    """The host to judge: a published directory when given one, else the build output.

    THE PATH IS MADE ABSOLUTE, and that is not tidiness. Every case runs with the suite directory
    as its working directory so that the rows can name relative paths, and a relative
    `--binary-directory` - which is what a CI lane naturally passes, having just published into
    `artifacts/...` - stops resolving the moment that happens. The lane found this and the local
    run could not: the default here is built from the checkout root and is absolute already.
    """
    for name in (BINARY_NAME + ".exe", BINARY_NAME):
        candidate = os.path.abspath(os.path.join(built, name))

        if os.path.isfile(candidate):
            return candidate

    raise SystemExit(f"no {BINARY_NAME} under {os.path.abspath(built)}")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument(
        "--binary-directory",
        default=os.path.join(
            ROOT, "src", "compositions", "Broiler.VM.Composition.JavaScript.Cli",
            "bin", "Release", "net10.0"),
        help="the directory holding the host to judge; a published output, or the build's")
    parser.add_argument("--build", action="store_true", help="build the host first")
    parser.add_argument("--verbose", action="store_true")
    parser.add_argument("--jobs", type=int, default=1, help="how many command lines run at once; every row is a process of its own")
    parser.add_argument(
        "--with", dest="extra", default=None, metavar="OPTION",
        help="put this option before the arguments of every row that names no form of its own and runs or "
             "checks a file, and judge the answers by the same table: `--with=--native` asks whether the "
             "native form answers what the default does")
    parser.add_argument(
        "--expected", default=EXPECTED,
        help="the expectation table to judge against. It exists so this script can be shown to "
             "REPORT A MISMATCH: point it at a table with deliberately wrong rows and it must "
             "fail, because a driver whose every row passes may simply not be comparing anything.")
    arguments = parser.parse_args()

    if arguments.build:
        built = subprocess.run(
            ["dotnet", "build", PROJECT, "-c", "Release", "--nologo", "-v", "q"],
            cwd=ROOT, capture_output=True, text=True, encoding="utf-8", errors="replace")

        if built.returncode != 0:
            print(built.stdout or "")
            raise SystemExit("the host did not build")

    host = binary(arguments.binary_directory)
    cases = rows(arguments.expected)

    if arguments.extra is not None:
        kept = [case for case in cases if len(case[1]) != 0 and not OWN.intersection(case[1])]
        print(f"# {arguments.extra} put before {len(kept)} rows; {len(cases) - len(kept)} name a form or run nothing, and are left out")
        cases = [(number, [arguments.extra] + words, code, text, stream) for number, words, code, text, stream in kept]

    failed = []

    print(f"# judging {host}")
    print(f"# over {len(cases)} command lines from {shorten(arguments.expected)}")

    # The suite directory is the working directory, so every path in a row is relative to it
    # and no row carries an absolute path that would differ between two machines.
    with concurrent.futures.ThreadPoolExecutor(max(1, arguments.jobs)) as pool:
        answers = list(pool.map(
            lambda case: subprocess.run(
                [host] + case[1], cwd=SUITE, capture_output=True, text=True,
                encoding="utf-8", errors="replace"),
            cases))

    for (number, words, expected_exit, substring, stream), done in zip(cases, answers):

        read = {
            "out": done.stdout or "",
            "err": done.stderr or "",
            "both": (done.stdout or "") + (done.stderr or ""),
        }[stream]
        output = (done.stdout or "") + (done.stderr or "")
        wrong = []

        if done.returncode != expected_exit:
            wrong.append(f"exit {done.returncode}, expected {expected_exit}")

        named = {"out": "standard output", "err": "standard error", "both": "output"}[stream]
        forbidden = substring.startswith("!")
        needle = substring[1:] if forbidden else substring

        if len(needle) != 0 and forbidden and needle in read:
            wrong.append(f"{named} contains `{needle}` and must not")
        elif len(needle) != 0 and not forbidden and needle not in read:
            wrong.append(f"{named} does not contain `{needle}`")

        shown = " ".join(words)

        if len(wrong) == 0:
            if arguments.verbose:
                print(f"ok   {shown}")

            continue

        failed.append(shown)
        print(f"FAIL {shown}: " + "; ".join(wrong))

        # A row that makes checks of its own says further down which of them failed.
        said = output.splitlines()

        for line in said[:4] + [line for line in said[4:] if line.startswith("FAIL")][:40]:
            print(f"       {line}")

    print(
        f"# {len(cases) - len(failed)} of {len(cases)} command lines answered as declared"
        if len(failed) == 0
        else f"# {len(failed)} of {len(cases)} command lines FAILED")

    return 1 if len(failed) != 0 else 0


sys.exit(main())
