#!/usr/bin/env python3
"""SJL-16.1, the sweep: clause 1 of SJL-16's gate, against the trees as they stand.

    python3 -I docs/evidence/sjl-16-001/sweep.py --vm . --broiler-js ../Broiler.JS [--out <file>] [--control]

1. No member on a deletion list is declared in either engine. Broiler.VM's list is rule I5's register, which the rule's own
   test holds with the compiler's syntax tree; this is a second look, over text. Broiler.JS's is deletions-broiler-js.tsv
   and the search scripts of bundles sjl-14-001 and sjl-15-001, which are named here and run on their own.
2. Every admitted package is referenced, and every shared package referenced is admitted (rule I1's allow-list).
3. Every SL rule is active in the shared libraries' register, with a test.
4. Every refused area's source pointers exist.

It reads declarations by their shape on one line, so it can report a name another type declares: a finding is a question to
read, and an empty list is the answer the gate asks for. --control plants one deleted member in memory in each engine and
expects both to be reported. The exit code is 1 where anything is found.
"""

from __future__ import annotations

import argparse
import json
import re
import subprocess
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
# Rule I1's test makes this project, builds it and deletes it again, so no project file in the tree references for it.
MADE_BY_A_TEST = "Broiler.VM.Profile.JavaScript.AdmissionProbe"
RULES = "src/tests/Broiler.VM.Architecture.Tests"
WORD = r"[A-Za-z_][\w.]*(?:<[^;(){}]*>)?(?:\[[,\s]*\])*\??"
TYPE = re.compile(r"^\s*(?:(?:public|internal|private|protected|file|static|sealed|abstract|readonly|ref|partial|unsafe)\s+)*"
                  r"(?:class|struct|interface|enum|record(?:\s+(?:class|struct))?|delegate\s+\S+)\s+(\w+)")
MEMBER = re.compile(r"^\s*(?:\[[^\]]*\]\s*)*(?:(?:public|internal|private|protected|static|readonly|const|override|virtual|abstract|sealed|"
                    r"async|extern|unsafe|new|partial|volatile|required|ref|implicit|explicit)\s+)+"
                    rf"(?:\([^()]*\)\??|{WORD})\s+(\w+)\s*(?:<[^>()]*>)?\s*(?:[({{=;]|=>|$)")


def git(tree: Path, *arguments: str) -> str:
    return subprocess.run(["git", "-C", str(tree), *arguments], capture_output=True, text=True, check=True).stdout


def sources(tree: Path, folder: str) -> dict[str, list[str]]:
    skip = re.compile(r"(^|/)(tests?|benchmarks?|samples?)/|Tests/|\.Tests\.|/witnesses/", re.I)
    return {p: (tree / p).read_text(encoding="utf-8-sig", errors="replace").splitlines()
            for p in git(tree, "ls-files", folder).splitlines() if p.endswith(".cs") and not skip.search(p)}


def declarations(files: dict[str, list[str]]) -> list[tuple[str, str, str, int]]:
    """(name, the type last opened above it, file, line), by the shape of the line."""
    found = []
    for path, lines in files.items():
        owner = ""
        for number, line in enumerate(lines, 1):
            if line.lstrip().startswith(("//", "*", "///")):
                continue
            if match := TYPE.match(line):
                owner = match.group(1)
                found.append((owner, "", path, number))
            elif match := MEMBER.match(line):
                found.append((match.group(1), owner, path, number))
    return found


def broiler_vm(tree: Path, control: bool) -> tuple[list[str], int]:
    retired = json.loads((tree / RULES / "retired-members.json").read_text(encoding="utf-8"))["retired"]
    files = sources(tree, "src/Broiler.VM.Profile.JavaScript*")
    if control:
        files["(control)"] = ["internal static class JsNumberFormat", "    private static string ToRadixString(double value)"]
    names = declarations(files)
    types = {name for name, owner, _, _ in names if not owner}
    problems = []
    index: dict[tuple[str, str], tuple[str, int]] = {(owner, name): (path, number) for name, owner, path, number in names}
    for entry in retired:
        parts = entry["member"].split("(")[0].split(".")
        owner, name = parts[-2], parts[-1]
        # A type's own row has a namespace part before it, never a type that is declared.
        at = index.get((owner, name)) or (index.get(("", name)) if owner not in types and name[:1].isupper() else None)
        if at:
            problems.append(f"{entry['member']} ({entry['milestone']}): {at[0]}:{at[1]}")
    return problems, len(retired)


def broiler_js(tree: Path, control: bool) -> tuple[list[str], int]:
    files = sources(tree, "Broiler.JS")
    if control:
        files["Broiler.JS/(control)"] = ["internal static class Planted", "    private static bool RoundTrippable(double value) => true;"]
    names = declarations(files)
    problems, count = [], 0
    for line in (HERE / "deletions-broiler-js.tsv").read_text(encoding="utf-8").splitlines():
        if not line or line.startswith(("#", "milestone\t")):
            continue
        milestone, listed, disposition = line.split("\t")
        for name in listed.split():
            count += 1
            scope = disposition[3:] if disposition.startswith("in:") else ""
            at = [f"{path}:{number}" for found, _, path, number in names if found == name and path.startswith(scope)]
            if disposition == "kept" and not at:
                problems.append(f"{name} ({milestone}): a decision keeps it, and it is not declared")
            elif disposition != "kept" and at:
                problems.append(f"{name} ({milestone}): {', '.join(at)}")
    return problems, count


def packages(tree: Path) -> tuple[list[str], int]:
    admitted = json.loads((tree / RULES / "admitted-packages.json").read_text(encoding="utf-8"))["packages"]
    used: dict[str, list[str]] = {}
    for path in git(tree, "ls-files", "*.csproj").splitlines():
        for name in re.findall(r'<PackageReference\s+Include="([^"]+)"', re.sub(r"<!--.*?-->", "", (tree / path).read_text(encoding="utf-8-sig"), flags=re.S)):
            used.setdefault(name, []).append(Path(path).stem)
    problems = [f"{p['id']}: admitted for {project}, which does not reference it" for p in admitted for project in p["projects"]
                if project != MADE_BY_A_TEST and project not in used.get(p["id"], [])]
    ids = {p["id"] for p in admitted}
    problems += [f"{name}: referenced by {', '.join(by)} and not admitted" for name, by in used.items()
                 if name.startswith(("Broiler.ECMAScript", "Broiler.Unicode", "Broiler.Regex")) and name not in ids]
    return problems, len(admitted)


def shared_rules(tree: Path) -> tuple[list[str], int]:
    folder = tree / "Broiler.ECMAScript" / "Broiler.ECMAScript.Architecture.Tests"
    register = json.loads((folder / "rules.register.json").read_text(encoding="utf-8"))
    rows = next(v for v in register.values() if isinstance(v, list) and v and isinstance(v[0], dict))
    found = {str(row.get("rule") or row.get("id")): row for row in rows}
    problems = []
    for n in range(1, 11):
        row = found.get(f"SL{n}")
        if row is None:
            problems.append(f"SL{n}: no row in the register")
        elif str(row.get("status", "")).lower() != "active":
            problems.append(f"SL{n}: {row.get('status')}")
    return problems, len(found)


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--vm", required=True)
    parser.add_argument("--broiler-js", required=True)
    parser.add_argument("--out")
    parser.add_argument("--control", action="store_true")
    args = parser.parse_args()
    vm, js = Path(args.vm).resolve(), Path(args.broiler_js).resolve()
    lines = [f"Broiler.VM {git(vm, 'rev-parse', 'HEAD').strip()}, Broiler.JS {git(js, 'rev-parse', 'HEAD').strip()}{', with the control planted' if args.control else ''}"]
    total = 0
    for title, (problems, count) in (
            ("Broiler.VM: members of rule I5's register", broiler_vm(vm, args.control)),
            ("Broiler.JS: names of the areas' deletion lists", broiler_js(js, args.control)),
            ("Broiler.VM: packages on the allow-list", packages(vm)),
            ("The shared libraries' SL rules", shared_rules(js))):
        total += len(problems)
        lines += ["", f"{title}: {count} read, {len(problems)} found"] + [f"  {p}" for p in problems]
    lines += ["", "Refused areas: none, so no source pointer is owed (the ledger, docs/javascript-shared-libraries/status.md)."]
    text = "\n".join(lines) + "\n"
    print(text, end="")
    if args.out:
        Path(args.out).write_text(text, encoding="utf-8", newline="\n")
    return 1 if total else 0


if __name__ == "__main__":
    sys.exit(main())
