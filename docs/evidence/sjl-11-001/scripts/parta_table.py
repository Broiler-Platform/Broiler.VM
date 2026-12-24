#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
#
# Bundle sjl-11-001, part A: the table of one form's pair, after eng/compare-test262-forms.py --same-form.
# Committed before the base run is taken, as the rule's part A asks.
#
#   parta_table.py <base report> <after report> --suite <extracted test262> [--reruns <tsv>] [--named <tsv>]
#                  [--out <tsv>]
#
# It reads every variant whose verdict or exhausted dimension differs, and every variant Failed at both
# commits whose detail is a matcher ceiling's stop at exactly one of them, which the comparison does not
# report. It gives each the class the rule states:
#
#   C4 (c')  a wall-clock exhaustion on either side: owes one re-run at each commit (kind c')
#   C4 (e)   a (c') row whose re-runs differ: owes one more at each commit at ten times the wall (kind e)
#   C1 (D)   front matter lists regexp-duplicate-named-groups, Failed at the base, Passed after
#   C1 (R)   one of the five files part A names for rows S10, M7 and T3, or a --named row, Failed then Passed
#   C2       an exhausted dimension or a ceiling stop on either side, in a source that holds the identifier
#            RegExp or a regular-expression literal; not Passed after owes one re-run at the after commit at
#            ten times the allowances (kind c2), and is admitted only if that run passes
#   C1 (R) load   unicode-braced.js alone (the revision of 2026-12-24b): Failed on row S10 at the base and stopped
#            on NestedLoadBytes after; owes the re-run parta_load.py takes (kind load), and is admitted only
#            if that run passes
#   C3       a --named row for row M4's empty match
#   C4 (a), (b)  the comparison's own classes
#   REGRESSION   everything else
#
# --reruns: `kind<TAB>side<TAB>result|...` a line, the row as the conformance root wrote it; kind c', e,
# c2 or load, side base or after. --named: `path<TAB>variant<TAB>row<TAB>reason`, for rows S8a and M4, of which the
# correspondence names no test262 file; every such line is a reading by hand and is printed as one.
#
# Exit 0 when every row is admitted and the reports are complete, 1 when not, 3 when only re-runs are owed,
# 2 when an input could not be read.

import argparse
import importlib.util
import pathlib
import re
import sys

sys.dont_write_bytecode = True
ROOT = pathlib.Path(__file__).resolve().parents[4]
SPEC = importlib.util.spec_from_file_location("forms", ROOT / "eng" / "compare-test262-forms.py")
forms = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(forms)

LOAD_FILE = "test/staging/sm/RegExp/unicode-braced.js"
S10_REFUSAL = "InvalidRegularExpression at 166:18"
CEILING = "the invocation answered ProfileFault/AllowanceExhausted and carried no payload"
REFUSAL = "Duplicate capture group name"
# The runtime names no reason "internal defect": one ends the call in a profile or host fault with no payload,
# and the matcher ceiling's stop is the one such detail the rule reads otherwise.
DEFECT = re.compile(r"the invocation answered (?:ProfileFault|HostFailure|InvalidState)/|internal defect", re.I)
FEATURE = "regexp-duplicate-named-groups"
STAGING = "test/staging/sm/RegExp/"
NAMED_FILES = {
    STAGING + "unicode-braced.js": "S10",
    STAGING + "unicode-lead-trail.js": "S10",
    STAGING + "unicode-class-lead-trail.js": "S10",
    STAGING + "unicode-back-reference.js": "M7",
    STAGING + "escape.js": "T3",
}
LITERAL = re.compile(r"/(?:[^/\\\n\[]|\\.|\[(?:[^\]\\\n]|\\.)*\])+/\w*")
STRING = re.compile(r""""(?:[^"\\\n]|\\.)*"|'(?:[^'\\\n]|\\.)*'""", re.S)
WORD = re.compile(r"[\w$]+")
BEFORE_EXPRESSION = {"return", "typeof", "case", "in", "of", "delete", "void", "throw", "new", "else", "do", "yield", "await"}


def literal(text):
    """The first regular-expression literal of a source, or None: a slash where an expression may start.

    A slash after a closing bracket is read as a division, and text inside a string or a template is not
    read, so a literal such a source hides is missed and the row stays unadmitted, to be read by hand."""
    at, operand = 0, False
    while at < len(text):
        unit = text[at]
        if text.startswith("//", at):
            at = text.find("\n", at)
            if at < 0:
                return None
        elif text.startswith("/*", at):
            at = text.find("*/", at + 2) + 2
            if at < 2:
                return None
        elif unit == "/" and not operand:
            found = LITERAL.match(text, at)
            if found:
                return found.group(0)
            at += 1
        elif unit in "\"'":
            found = STRING.match(text, at)
            at, operand = found.end() if found else at + 1, True
        elif unit == "`":
            end = re.compile(r"(?:[^`\\]|\\.)*`", re.S).match(text, at + 1)
            at, operand = end.end() if end else at + 1, True
        elif WORD.match(text, at):
            word = WORD.match(text, at)
            at, operand = word.end(), word.group(0) not in BEFORE_EXPRESSION
        else:
            if not unit.isspace():
                operand = unit in ")]}"
            at += 1
    return None


def is_ceiling(row):
    return row.verdict == "Failed" and row.detail.endswith(CEILING)


def is_defect(row):
    return row.verdict == "Failed" and not is_ceiling(row) and bool(DEFECT.search(row.detail + " " + row.kind))


def shown(row):
    return "ceiling" if is_ceiling(row) else forms.describe(row)


def same(one, two):
    return (one.verdict, one.dimension, is_ceiling(one)) == (two.verdict, two.dimension, is_ceiling(two))


class Sources:
    def __init__(self, suite):
        self.suite, self.cache = pathlib.Path(suite), {}

    def text(self, path):
        if path not in self.cache:
            self.cache[path] = (self.suite / path).read_text(encoding="utf-8", errors="replace")
        return self.cache[path]

    def features(self, path):
        front = re.search(r"/\*---(.*?)---\*/", self.text(path), re.S)
        if not front:
            return set()
        inline = re.search(r"^features:\s*\[(.*?)\]", front.group(1), re.M | re.S)
        if inline:
            return {name.strip() for name in inline.group(1).split(",")}
        block = re.search(r"^features:\s*\n((?:\s*-\s*.*\n?)+)", front.group(1), re.M)
        return set(re.findall(r"-\s*(\S+)", block.group(1))) if block else set()

    def reaches(self, path):
        """The text that shows a source reaches a regular expression, or None."""
        text = re.sub(r"/\*---.*?---\*/", "", self.text(path), flags=re.S)
        word = re.search(r"\bRegExp\b", text)
        if word:
            return "RegExp"
        found = literal(text)
        return found[:60] if found else None


def read_reruns(path):
    table = {}
    for line in pathlib.Path(path).read_text(encoding="utf-8").splitlines() if path else ():
        if not line or line.startswith("#"):
            continue
        kind, side, result = line.split("\t", 2)
        parts = result.split("|")
        if kind not in ("c'", "e", "c2", "load") or side not in ("base", "after") or len(parts) != 9:
            forms.refuse(f"# {path}: not a re-run line: {line[:120]}")
        key = (kind, side, parts[1], parts[2])
        if key in table:
            forms.refuse(f"# {path}: a second re-run of {key}")
        table[key] = forms.Row(parts[3], parts[4], parts[5], parts[6], parts[8])
    return table


def read_named(path):
    table = {}
    for line in pathlib.Path(path).read_text(encoding="utf-8").splitlines() if path else ():
        if line and not line.startswith("#"):
            file, variant, row, reason = line.split("\t", 3)
            if row not in ("S8a", "M4", "M4-empty"):
                forms.refuse(f"# {path}: {row} is no row --named may give")
            table[file, variant] = (row, reason)
    return table


def classify(key, before, after, native, sources, reruns, named):
    """(class, admitted: True, False or None for a re-run owed, note)."""
    path, variant = key
    if is_defect(before) or is_defect(after):
        return "REGRESSION", False, "an internal defect"
    if forms.is_wall(before) or forms.is_wall(after):
        def pair(kind):
            return tuple(reruns.get((kind, side, path, variant)) for side in ("base", "after"))
        one, two = pair("c'")
        if one is None or two is None:
            return "C4 (c')", None, "owes a re-run at each commit"
        if same(one, two):
            return "C4 (c')", True, f"re-runs agree: {shown(one)}"
        three, four = pair("e")
        if three is None or four is None:
            return "C4 (e)", None, f"re-runs differ ({shown(one)}, {shown(two)}): owes one more at each commit"
        good = same(three, four) and not forms.is_wall(three) and not is_defect(three)
        return "C4 (e)" if good else "REGRESSION", good, f"at ten times the wall: {shown(three)}, {shown(four)}"
    if (before.verdict, after.verdict) == ("Failed", "Passed") and not is_ceiling(before):
        if FEATURE in sources.features(path):
            # The rule's reason has to be the base's own: this family refused a name declared twice.
            if REFUSAL in before.detail:
                return "C1 (D)", True, "row S1"
            return "REGRESSION", False, "the base did not fail on a name declared twice: a finding"
        if path in NAMED_FILES:
            return "C1 (R)", True, "row " + NAMED_FILES[path]
        if named.get(key, ("",))[0] in ("S8a", "M4"):
            return "C1 (R)", True, "row {} by hand: {}".format(*named[key])
        return "REGRESSION", False, "a correction no row names: a finding the correspondence missed"
    if path == LOAD_FILE and before.verdict == "Failed" and S10_REFUSAL in before.detail and (
            after.verdict, after.dimension) == ("Exhausted", "NestedLoadBytes"):
        again = reruns.get(("load", "after", path, variant))
        if again is None:
            return "C1 (R) load", None, "row S10: owes a re-run with the nested-load-bytes allowance raised"
        good = again.verdict == "Passed"
        return "C1 (R) load" if good else "REGRESSION", good, f"row S10, with the load allowance raised: {shown(again)}"
    if named.get(key, ("",))[0] == "M4-empty":
        return "C3", True, "by hand: " + named[key][1]
    stopped = "Exhausted" in (before.verdict, after.verdict) or is_ceiling(before) or is_ceiling(after)
    found = sources.reaches(path) if stopped else None
    if found and after.verdict == "Passed":
        return "C2", True, "passes after; the source holds " + found
    group = forms.classify_same_form(before, after, lambda: bool(forms.guest_loads(sources.suite, path, {})), native, native)
    if group in ("a", "b"):
        return f"C4 ({group})", True, "the comparison's class"
    if found:
        again = reruns.get(("c2", "after", path, variant))
        if is_ceiling(after):
            return "REGRESSION", False, "stops at a ceiling after, which no re-run raises"
        if again is None:
            return "C2", None, "owes a re-run at ten times the allowances; the source holds " + found
        good = again.verdict == "Passed"
        return "C2" if good else "REGRESSION", good, f"at ten times the allowances: {shown(again)}"
    return "REGRESSION", False, "in no class"


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("base")
    parser.add_argument("after")
    parser.add_argument("--suite", required=True)
    for name in ("--reruns", "--named", "--out"):
        parser.add_argument(name)
    options = parser.parse_args()
    (one, base), (two, after) = forms.read(options.base), forms.read(options.after)
    if one["name"] != two["name"]:
        forms.refuse("# the two reports are of two forms")
    sources, reruns, named = Sources(options.suite), read_reruns(options.reruns), read_named(options.named)
    native, table, problems = one["name"] != "bytecode", [], []

    alone = sorted(set(base) ^ set(after))
    if alone:
        problems.append(f"{len(alone)} variant(s) in only one report, the first {alone[0]}: the part is not judged")
    for file in sorted((pathlib.Path(options.suite) / "test").rglob("*.js")):
        path = file.relative_to(options.suite).as_posix()
        if "_FIXTURE" in path or FEATURE not in sources.text(path) or FEATURE not in sources.features(path):
            sources.cache.pop(path, None)
            continue
        for side, rows in (("base", base), ("after", after)):
            variants = [variant for variant in ("sloppy", "strict", "raw", "module", "-") if (path, variant) in rows]
            if not variants or "-" in variants or any(rows[path, v].verdict == "Skipped" for v in variants):
                problems.append(f"{path} is not reported under its variants at the {side}")

    for key in sorted(set(base) & set(after)):
        before, now = base[key], after[key]
        if same(before, now):
            continue
        group, admitted, note = classify(key, before, now, native, sources, reruns, named)
        state = {True: "admitted", False: "NOT ADMITTED", None: "OWED"}[admitted]
        table.append([one["name"], *key, group, state, shown(before), shown(now), note, before.detail, now.detail])

    head = "form\tpath\tvariant\tclass\tstate\tbase\tafter\tnote\tbase detail\tafter detail\n"
    text = head + "".join("\t".join(cell.replace("\t", " ") for cell in row) + "\n" for row in table)
    if options.out:
        pathlib.Path(options.out).write_text(text, encoding="utf-8", newline="")
    counts = {}
    for row in table:
        counts[row[3], row[4]] = counts.get((row[3], row[4]), 0) + 1
        print("\t".join(row[1:8]))
    for problem in problems:
        print("PROBLEM\t" + problem)
    both = [key for key in set(base) & set(after) if base[key].verdict == after[key].verdict == "Failed"]
    print(f"# {one['name']}: {len(set(base) & set(after))} variants in both, {len(both)} Failed at both and read by detail, "
          f"{len(table)} rows; " + ", ".join(f"{a} {b} {n}" for (a, b), n in sorted(counts.items())))
    if problems or any(row[4] == "NOT ADMITTED" for row in table):
        return 1
    return 3 if any(row[4] == "OWED" for row in table) else 0


if __name__ == "__main__":
    raise SystemExit(main())
