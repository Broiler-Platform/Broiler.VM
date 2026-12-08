# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
"""listing-r-c-h.py: the listing of classes R and C and of class H's further inputs of bundle sjl-15-001's part S at
window 2 (R16b's "the listing, by row"; plan stage W2-6b; readings PR-W2-12 and PR-W2-29), from the window-2 base run's
own reports alone.

WRITTEN AND HASHED BEFORE THE BASE RUN (2026-12-07, stage W2-6, part 0), and run unchanged over that run's reports
after the run and before any after run of window 2. It was self-tested on synthetic input only, never on a real base
output.

WHAT WAS SEEN BEFORE THIS SCRIPT WAS WRITTEN (answers 26-31's disclosure form): the W2-0 risk join over window 1's
after-run report (scratch, 2026-12-03; its variant map and code split are used below as named), the scratch spike W2-1a,
the window-2 branch's development comparisons and gated checks (W2-1 parts 1 to 4), the rehearsal W2-2 and the kinds
of difference it showed, the three dated rule files of 2026-12-04, 12-04b and 12-04c with their admitted lists, and
window 1's judged runs. None of their outputs is read here: the classes below are computed from the window-2 base
run's reports, the base commit's frozen corpus manifests and texts (the inputs' identities and texts), the base
commit's frontend mapping (the library's catalogue rows by registry code) and, for the check of the dated files' lists
only, those rule files' lists themselves.

SOURCES (all of the base commit 2e41affb or of the base run; the paths are given on the command line):
  --report     the base run's --parse-corpus run 1 report (B1-B5), parse-corpus-run1.tsv.gz
  --census-inputs, --census-test   the base run's two --census outputs
  --checks     the base run's --checks --verbose output (checks.txt)
  --manifest   parse-1's corpus.manifest as the base tree held it (gzip allowed): each input's id, path, sha256, goal
               and provenance (a program of SliceSourcePrograms is a row whose provenance is js-1:... or generated:...)
  --texts      a folder holding the base commit's parse-1 stored root (inputs/...) and the pinned suite's test/
               (test/...), each text checked against the manifest's sha256 before a predicate reads it
  --mapping    the base commit's frontend-mapping.tsv (kind `code` rows: catalogue row, shared code, registry code)
  --dated      the three dated rule files' admitted lists (12-04, 12-04b, 12-04c), read only for section 7
  --out        the listing (Markdown)

THE RULES, FIXED HERE BEFORE THE RUN
Pairing (the W2-0 join's variant map, SCRATCH/sjl-rest/w2/s00/join/derive/variant-map.tsv, hashed 2026-12-03):
  a B4 `script` input pairs with its B1 `sloppy` bytecode row, else its B1 `raw` bytecode row (primary), else its B1
  `strict` bytecode row (fallback, flagged: ForceStrict, which B4 is not); a B4 `module` input with its B1 `module`
  bytecode row; a B4 `json` input (not compiled by B4) with none.
The library's refusals on the wide path (the W2-0 join's code split, derive/code-split.tsv, hashed 2026-12-03): a wide
  refused row is the library's when its list holds a library code (L: 2001-2007, 2102, 2104, 2105, 2201-2203, 2205,
  2207-2210, 2212-2216, 2218, 2219, 2305, 2401-2404, 2407; and, presumed, 2101 and 2217; 2103 is the library's but
  under the json variant); a list of non-library codes only (N: 2106, 2301, 2302, 2304, 2306, 2307, 2405, 2406, 2408, or
  2103 under json) is not. The library's refusal in an input's place is the paired row's first diagnostic (row EE2,
  "the library's first refusal").
The library's row: the catalogue rows the base commit's frontend mapping gives for that registry code (kind `code`
  rows whose registry_code is the code), named when there is one and listed as candidates when there are several (the
  report carries the registry code and the message, not the shared code). Where no paired wide row exists, the
  code-to-row map below gives the correspondence's own words for the library's side.
The code-to-row map (correspondence rows SL2, SL3, DE3 and EE1, as the correspondence stood at window 2's commit 0
  a1287638 and stands at 2e41affb; R16b's class R codes):
  SL2  2001 UnexpectedCharacter, 2002 UnterminatedComment, 2003 MalformedNumericLiteral, 2004 UnterminatedStringLiteral,
       2005 UnknownEscapeSequence, 2006 UnterminatedRegularExpression, 2007 UnterminatedTemplateLiteral,
       2101 UnexpectedToken, 2102 ExpectedToken, 2103 NestingTooDeep (the slice tokenizer's and parser's codes);
       library side "The shared tree and parse"
  DE3  2201 DuplicateLexicalDeclaration, 2202 VarAndLexicalCollision; library side "Refused by the walk, rows EE0168,
       EE0169 and their kin, at the scope's close"
  EE1  2205 InvalidAssignmentTarget, 2207 IllegalBreak, 2208 IllegalContinue; library side "Not reported" (the
       binder's kept early errors; the library's own row for the same check stands where it refuses)
  SL3  2203 ConstWithoutInitialiser, 2209 ReservedWordAsBinding, 2210 LegacyOctalInStrictCode (SliceStaticSemantics'
       other codes); library side "The library's first refusal under its own codes"
  admission (not class R; SL3's "Engine policy for admission (RS3, RS4, the manifest)"): 2104 ConstructOutsideManifest,
       2204 AssignmentToConstant, 2206 UnresolvableIdentifier
  any other code (the lowering's 2301-2303, the module codes 2401-2405) has no row of the four.
Class R, by the base's list (R16b:51, read with answer 43c): a B4 input or program refused at the base whose list
  (a) holds a code of DE3, EE1 or SL3 above, or (b) is one diagnostic under an SL2 code, or (c) has more than one
  diagnostic and is not admission-only (answer 43c: "An admission-only list is the manifest's admission at any length,
  not class R"). It is listed in class R when the base's paired wide row is a library refusal (or no pair exists): the
  library's refusal stands in its place. An input of that base shape whose paired wide row is not a library refusal
  has no library refusal to stand in its place, and is listed "not in a class".
Class H's further inputs (R16b:50, :53, :98-106), by text predicates over the input's text and the base's list:
  H23  an escape whose hex digits hold white space or `_`: `\\x` and two characters, `\\u` and four, or `\\u{...}`,
       drawn from hex digits, white space (tab, line feed, vertical tab, form feed, carriage return, space) and `_`,
       holding at least one white space or `_`, outside comments; and the base's list holds no 2005 at its place;
  H25a a regular-expression body ending in a backslash at the end of the text: the text's last line holds a `/` that
       no later `/` closes and the text ends in an odd run of backslashes;
  H25b a strict directive with `\\8` or `\\08`: a directive prologue (string-literal statements at the start of the text
       or right after a `{`) that holds a "use strict" directive and a directive whose raw text holds `\\8` or `\\08`;
       and the base's list holds no 2210 at its place;
  and the inputs the correspondence names, J000262 and J001009, whatever the predicates say.
  A class H input is listed in class H, not in class R or "not in a class".
Class C (R16b:52), by census line: every line of both census outputs of the kinds class C names (the "# N parsed, N did
  not, and N contain nothing outside the declared manifest" line, every per-construct line, every line of the failures
  section, every line of the curve section, its rank lines and the "admissible" line), with the files it counts as far as the
  base's reports name them: the base's B4 rows of that census's folder whose list begins with an SL2 code (a parse
  failure at the base, by that code) and those the base parsed whose paired wide row is a library refusal (a file the
  library may refuse). The census parses every file as a script with top-level await allowed at the deepest nesting it
  supports; B4 parses under each input's goal; the listing gives, per failures line, the count of files B4's lists put
  under the code beside the census's own count, as data. A census line of another kind (the "over N files" line) is
  listed as outside class C's kinds.
"Not in a class" (plan W2-6b's recommended course; the alternative not taken: stop and ask before W2-7): a B4 input or
  program whose base answer the library's parse may move and which no class holds: (i) refused at the base with a
  class R shape, its paired wide row not a library refusal; (ii) refused at the base with an admission-only list or a
  single code of no row, its paired wide row a library refusal; (iii) accepted at the base, its paired wide row a
  library refusal, not class H. Each is marked with whether the dated files' list of record (12-04c) holds it by row.
Section 7 checks the three dated files' lists against the base's reports (PR-W2-12, PR-W2-29: "The dated file of
  2026-12-04's list, which is no listing of classes R, C or H, is checked against the base's reports at the same
  stop"): each b4 row's base outcome, list and messages against the base's B4 row, each census line row's base line
  against the base's census output, each checks row against checks.txt, each program row of the `refused` set against
  its corpus row; the `refused-modules` programs have no slice answer in the base's reports and are counted so.
STOP (exit 2, no listing written but a STOP file): a report or census shape this script was not written for: a report
  format other than broiler-vm-parse-corpus-report 1, a B4 row whose outcome is not accepted, refused or not-compiled,
  a diagnostic not code:line:column, a B4 code outside the slice codes 2001-2007, 2101-2104, 2201-2210, 2301-2303 and
  2401-2405, a B4 row with no manifest row, a text whose sha256 differs from the manifest's, a census line in no known
  section, or no checks row for SliceSourcePrograms.Refused.
"""
import argparse
import collections
import gzip
import hashlib
import io
import json
import os
import re
import sys
import time

SL2 = {"2001": "UnexpectedCharacter", "2002": "UnterminatedComment", "2003": "MalformedNumericLiteral",
       "2004": "UnterminatedStringLiteral", "2005": "UnknownEscapeSequence", "2006": "UnterminatedRegularExpression",
       "2007": "UnterminatedTemplateLiteral", "2101": "UnexpectedToken", "2102": "ExpectedToken", "2103": "NestingTooDeep"}
DE3 = {"2201": "DuplicateLexicalDeclaration", "2202": "VarAndLexicalCollision"}
EE1 = {"2205": "InvalidAssignmentTarget", "2207": "IllegalBreak", "2208": "IllegalContinue"}
SL3 = {"2203": "ConstWithoutInitialiser", "2209": "ReservedWordAsBinding", "2210": "LegacyOctalInStrictCode"}
ADM = {"2104": "ConstructOutsideManifest", "2204": "AssignmentToConstant", "2206": "UnresolvableIdentifier"}
OTHER = {"2301": "TooManyLocals", "2302": "TooManyConstants", "2303": "OperandStackTooDeep",
         "2401": "ModuleDeclarationOutsideModuleGoal", "2402": "DuplicateExportName", "2403": "ExportNameNotDeclared",
         "2404": "ImportMetaOutsideModuleGoal", "2405": "UnsupportedImportAttribute"}
NAMES = {}
for _m in (SL2, DE3, EE1, SL3, ADM, OTHER):
    NAMES.update(_m)
ROW_OF = {}
for _c in SL2: ROW_OF[_c] = "SL2"
for _c in DE3: ROW_OF[_c] = "DE3"
for _c in EE1: ROW_OF[_c] = "EE1"
for _c in SL3: ROW_OF[_c] = "SL3"
LIB_SIDE = {"SL2": "The shared tree and parse",
            "DE3": "Refused by the walk, rows EE0168, EE0169 and their kin, at the scope's close",
            "EE1": "Not reported (the binder's kept early errors)",
            "SL3": "The library's first refusal under its own codes"}
LIB_L = set("2001 2002 2003 2004 2005 2006 2007 2102 2104 2105 2201 2202 2203 2205 2207 2208 2209 2210 2212 2213 2214 "
            "2215 2216 2218 2219 2305 2401 2402 2403 2404 2407".split())
LIB_PRESUMED = {"2101", "2217"}
NONLIB = set("2106 2301 2302 2304 2306 2307 2405 2406 2408".split())
DIAG_RE = re.compile(r"^(\d{4}):(\d+):(\d+)$")


class Stop(Exception):
    pass


def opentext(path):
    if path.endswith(".gz"):
        return io.TextIOWrapper(gzip.open(path, "rb"), encoding="utf-8", newline="\n")
    return open(path, encoding="utf-8", newline="\n")


def sha256_file(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for b in iter(lambda: f.read(1 << 20), b""):
            h.update(b)
    return h.hexdigest()


def diags_of(s):
    if s == "-":
        return []
    out = []
    for d in s.split(";"):
        m = DIAG_RE.match(d)
        if not m:
            raise Stop("a diagnostic not code:line:column: %r" % d)
        out.append((m.group(1), int(m.group(2)), int(m.group(3))))
    return out


def msgs_of(note):
    if note.startswith("["):
        try:
            return json.loads(note)
        except ValueError:
            return []
    return []


def read_report(path):
    rows = collections.defaultdict(dict)
    header = {}
    with opentext(path) as f:
        for line in f:
            line = line.rstrip("\n")
            if line.startswith("#%"):
                p = line[2:].strip().split("\t")
                header[p[0]] = "\t".join(p[1:])
                continue
            if line.startswith("#"):
                continue
            c = line.split("\t")
            if c[0] == "id":
                continue
            if len(c) != 9:
                raise Stop("a report row with %d columns" % len(c))
            rows[c[0]][(c[1], c[2], c[3])] = (c[4], c[5], c[8])
    if header.get("format") != "broiler-vm-parse-corpus-report\t1":
        raise Stop("a report format other than broiler-vm-parse-corpus-report 1: %r" % header.get("format"))
    return header, rows


def read_manifest(path):
    m = {}
    with opentext(path) as f:
        for line in f:
            if line.startswith("#"):
                continue
            c = line.rstrip("\n").split("\t")
            if c[0] == "id":
                continue
            m[c[0]] = dict(origin=c[1], path=c[2], sha256=c[3], goal=c[4], variants=c[5], provenance=c[8])
    return m


def wide_side(code, variant):
    if code in LIB_L:
        return "L"
    if code in LIB_PRESUMED:
        return "Lp"
    if code == "2103":
        return "N" if variant == "json" else "L"
    if code in NONLIB:
        return "N"
    return "Lp"


def pair_of(r, goal):
    order = {"script": [("B1", "sloppy", "primary"), ("B1", "raw", "primary"), ("B1", "strict", "fallback")],
             "module": [("B1", "module", "primary")]}.get(goal, [])
    for pop, var, role in order:
        v = r.get((pop, var, "bytecode"))
        if v is not None:
            return pop, var, role, v
    return None


def judge_wide(outcome, diags, variant):
    if outcome != "refused":
        return outcome, False
    sides = [wide_side(c, variant) for c, _, _ in diags_of(diags)]
    if "L" in sides or "Lp" in sides:
        return "library-refusal", ("Lp" in sides and "L" not in sides)
    return "nonlibrary-refusal", False


# ---- text predicates ---------------------------------------------------------------------------------------------
WS = "\t\n\x0b\x0c\r "
HEXC = set("0123456789abcdefABCDEF")


def strip_comments_keep_positions(text):
    """Blank out // and /* */ comments (outside string and template literals), keeping every other character and the
    line structure, so that places stay right. Regular-expression literals are not recognised (a `//` inside one is
    rare and would only blank more text)."""
    out = list(text)
    i, n = 0, len(text)
    quote = None
    while i < n:
        ch = text[i]
        if quote:
            if ch == "\\":
                i += 2
                continue
            if ch == quote:
                quote = None
            i += 1
            continue
        if ch in "'\"`":
            quote = ch
            i += 1
            continue
        if ch == "/" and i + 1 < n and text[i + 1] == "/":
            j = i
            while j < n and text[j] not in "\n\r\u2028\u2029":
                out[j] = " "
                j += 1
            i = j
            continue
        if ch == "/" and i + 1 < n and text[i + 1] == "*":
            j = text.find("*/", i + 2)
            j = n if j < 0 else j + 2
            for k in range(i, j):
                if text[k] not in "\n\r":
                    out[k] = " "
            i = j
            continue
        i += 1
    return "".join(out)


def place(text, idx):
    line = text.count("\n", 0, idx) + 1
    col = idx - (text.rfind("\n", 0, idx) + 1) + 1
    return line, col


def h23(text):
    t = strip_comments_keep_positions(text)
    hits = []
    i = 0
    while True:
        i = t.find("\\", i)
        if i < 0 or i + 1 >= len(t):
            break
        # an even run of backslashes before this one means it is itself escaped
        k, run = i - 1, 0
        while k >= 0 and t[k] == "\\":
            run += 1
            k -= 1
        if run % 2 == 1:
            i += 1
            continue
        nx = t[i + 1]
        seq = None
        if nx == "x":
            seq = t[i + 2:i + 4] if i + 4 <= len(t) else None
        elif nx == "u" and i + 2 < len(t) and t[i + 2] == "{":
            j = t.find("}", i + 3)
            seq = t[i + 3:j] if j > 0 and j - (i + 3) <= 16 else None
        elif nx == "u":
            seq = t[i + 2:i + 6] if i + 6 <= len(t) else None
        if seq and all(c in HEXC or c in WS or c == "_" for c in seq) and any(c in WS or c == "_" for c in seq) \
                and any(c in HEXC for c in seq):
            hits.append(place(text, i))
        i += 2
    return hits


def h25a(text):
    if not text.endswith("\\"):
        return []
    k, run = len(text) - 1, 0
    while k >= 0 and text[k] == "\\":
        run += 1
        k -= 1
    if run % 2 == 0:
        return []
    last = text[text.rfind("\n") + 1:]
    body = last[:-run]
    # an unclosed `/` on the last line: an odd number of unescaped slashes
    s, j = 0, 0
    while j < len(body):
        if body[j] == "\\":
            j += 2
            continue
        if body[j] == "/":
            s += 1
        j += 1
    if s % 2 == 1:
        return [place(text, len(text) - run)]
    return []


STR_STMT = re.compile(r"""\s*('(?:[^'\\\n]|\\.)*'|"(?:[^"\\\n]|\\.)*")\s*;?""", re.S)


def h25b(text):
    t = strip_comments_keep_positions(text)
    hits = []
    starts = [0] + [m.end() for m in re.finditer(r"\{", t)]
    for s in starts:
        pos = s
        prologue = []
        while True:
            m = STR_STMT.match(t, pos)
            if not m or m.end() == pos:
                break
            nxt = t[m.end():m.end() + 1]
            # a string followed by an operator or `.`/`(`/`[` is an expression, not a directive
            tail = t[m.end(1):m.end()]
            if ";" not in tail:
                rest = t[m.end():].lstrip(" \t")
                if rest and rest[0] not in "\n\r}'\"" and not rest.startswith("//"):
                    break
            prologue.append((m.group(1), m.start(1)))
            pos = m.end()
        if any(raw[1:-1] == "use strict" for raw, _ in prologue):
            for raw, at in prologue:
                if "\\8" in raw or "\\08" in raw:
                    hits.append(place(text, at))
    return sorted(set(hits))


# ---- census -----------------------------------------------------------------------------------------------------
def read_census(path):
    lines = []
    section = "head"
    with opentext(path) as f:
        for raw in f:
            line = raw.rstrip("\n")
            if line.startswith("# broiler.javascript.slice construct census over"):
                lines.append(("files-read", line, None))
                continue
            if re.match(r"^# \d+ parsed, \d+ did not, and \d+ contain nothing outside the declared manifest$", line):
                lines.append(("parsed", line, None))
                continue
            if line == "# construct|files|occurrences":
                section = "construct"
                lines.append(("section-header", line, None))
                continue
            if line == "# the sources that did not parse, by the first refusal each got":
                section = "failures"
                lines.append(("section-header", line, None))
                continue
            if line.startswith("# how many constructs a file needs"):
                section = "curve-intro"
                lines.append(("section-header", line, None))
                continue
            if line == "# constructs-needed|files":
                section = "curve"
                lines.append(("section-header", line, None))
                continue
            if line.startswith("# admitting the ranked constructs in order"):
                section = "rank-intro"
                lines.append(("section-header", line, None))
                continue
            if line == "# rank|construct|files-newly-admissible|files-admissible-in-total":
                section = "rank"
                lines.append(("section-header", line, None))
                continue
            if section == "rank" and re.match(r"^\d+\|[A-Za-z]+\|\d+\|\d+$", line):
                lines.append(("rank", line, line.split("|")[1]))
                continue
            if re.match(r"^# \d+ of \d+ parsed files are admissible", line):
                lines.append(("admissible", line, None))
                continue
            if re.match(r"^# \d+ faulted", line) or re.match(r"^# .*fault", line):
                lines.append(("faulted", line, None))
                continue
            if section == "construct" and re.match(r"^[A-Za-z]+\|\d+\|\d+$", line):
                lines.append(("construct", line, line.split("|")[0]))
                continue
            if section == "failures" and re.match(r"^[A-Za-z]+\|\d+$", line):
                lines.append(("failure", line, line.split("|")[0]))
                continue
            if section == "curve" and re.match(r"^\d+\|\d+$", line):
                lines.append(("curve", line, line.split("|")[0]))
                continue
            if line == "":
                lines.append(("blank", line, None))
                continue
            raise Stop("a census line in no known section of %s: %r" % (os.path.basename(path), line))
    return lines


CLASS_C_KINDS = {"parsed", "construct", "failure", "curve", "rank", "admissible"}


# ---- main -------------------------------------------------------------------------------------------------------
def esc(s):
    return str(s).replace("|", "\\|").replace("\n", " ")


def main():
    ap = argparse.ArgumentParser()
    for a in ("report", "census-inputs", "census-test", "checks", "manifest", "texts", "mapping", "dated", "out"):
        ap.add_argument("--" + a, required=True)
    ap.add_argument("--base-commit", default="2e41affbd2bcb20e09823f260764af64671596b1")
    args = ap.parse_args()
    started = time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime())
    try:
        md = build(args, started)
    except Stop as e:
        with open(args.out + ".STOP", "w", encoding="utf-8", newline="\n") as f:
            f.write("STOP %s: %s\n" % (started, e))
        print("STOP:", e, file=sys.stderr)
        return 2
    with open(args.out, "w", encoding="utf-8", newline="\n") as f:
        f.write(md)
    print(hashlib.sha256(md.encode("utf-8")).hexdigest(), args.out)
    return 0


def build(args, started):
    me = os.path.abspath(__file__)
    sources = [("this script", me), ("report", args.report), ("census-inputs", args.census_inputs),
               ("census-test", args.census_test), ("checks", args.checks), ("manifest", args.manifest),
               ("mapping", args.mapping)]
    dated_files = []
    for name in ("decision-rule-area-revised-2026-12-04-admitted.tsv.gz",
                 "decision-rule-area-revised-2026-12-04b-admitted.tsv.gz",
                 "decision-rule-area-revised-2026-12-04c-admitted.tsv.gz"):
        p = os.path.join(args.dated, name)
        dated_files.append((name, p))
        sources.append(("dated list " + name, p))
    src_hashes = [(k, p, sha256_file(p)) for k, p in sources]

    header, rows = read_report(args.report)
    man = read_manifest(args.manifest)

    # mapping: registry code -> [(row, shared code)]
    lib_rows = collections.defaultdict(list)
    with opentext(args.mapping) as f:
        cols = None
        for line in f:
            if line.startswith("#"):
                continue
            c = line.rstrip("\n").split("\t")
            if cols is None and c[0] == "kind":
                cols = c
                continue
            if cols and c[0] == "code":
                d = dict(zip(cols, c))
                lib_rows[d.get("registry_code", "-")].append((d.get("row", "-"), d.get("shared_code", "-")))

    # checks: the SliceSourcePrograms.Refused row
    checks_text = opentext(args.checks).read()
    prog_row = [l for l in checks_text.splitlines() if "every source the manifest excludes is refused by name" in l]
    if not prog_row:
        raise Stop("no checks row for SliceSourcePrograms.Refused")
    acc_row = [l for l in checks_text.splitlines() if "every source the manifest admits compiles" in l]

    # ---- per B4 input ----
    items = []
    seen_codes = collections.Counter()
    for rid in sorted(rows):
        r = rows[rid]
        b4 = [(k, v) for k, v in r.items() if k[0] == "B4"]
        if not b4:
            continue
        if len(b4) != 1:
            raise Stop("%s has %d B4 rows" % (rid, len(b4)))
        (pop, goal, form), (out, dg, note) = b4[0]
        if out not in ("accepted", "refused", "not-compiled"):
            raise Stop("%s: B4 outcome %r" % (rid, out))
        if rid not in man:
            raise Stop("%s: no manifest row" % rid)
        ds = diags_of(dg)
        for c, _, _ in ds:
            if c not in NAMES:
                raise Stop("%s: B4 code %s outside the slice codes" % (rid, c))
            seen_codes[c] += 1
        items.append(dict(id=rid, goal=goal, out=out, diags=dg, ds=ds, note=note, r=r, m=man[rid]))

    # texts for the predicates
    def text_of(it):
        p = it["m"]["path"]
        fp = os.path.join(args.texts, p)
        with open(fp, "rb") as f:
            b = f.read()
        if hashlib.sha256(b).hexdigest() != it["m"]["sha256"]:
            raise Stop("%s: text %s differs from the manifest's sha256" % (it["id"], p))
        return b.decode("utf-8", errors="surrogateescape")

    classH, classR, notin = [], [], []
    for it in items:
        if it["out"] == "not-compiled":
            continue
        codes = [c for c, _, _ in it["ds"]]
        pr = pair_of(it["r"], it["goal"])
        if pr is None:
            pclass, presumed, pdiags, pkey, prole, pmsg = "none", False, "-", "-", "-", ""
        else:
            ppop, pvar, prole, (po, pd, pn) = pr
            pclass, presumed = judge_wide(po, pd, pvar)
            pdiags, pkey = pd, "%s/%s" % (ppop, pvar)
            pm = msgs_of(pn)
            pmsg = pm[0] if pm else ""
        it.update(pclass=pclass, presumed=presumed, pdiags=pdiags, pkey=pkey, prole=prole, pmsg=pmsg)
        # class H
        t = text_of(it)
        hh = []
        places = {(l, c) for _, l, c in it["ds"]}
        for l, c in h23(t):
            if not any(cc == "2005" and (ll, col) == (l, c) for cc, ll, col in it["ds"]):
                hh.append("H23 at %d:%d" % (l, c))
        for l, c in h25a(t):
            hh.append("H25 (regular-expression body) at %d:%d" % (l, c))
        for l, c in h25b(t):
            if not any(cc == "2210" and ll == l for cc, ll, col in it["ds"]):
                hh.append("H25 (strict directive) at %d:%d" % (l, c))
        if it["id"] in ("J000262", "J001009"):
            hh.append("named by the correspondence (row SL4)")
        if hh:
            it["h"] = "; ".join(hh)
            classH.append(it)
            continue
        if it["out"] == "refused":
            rowcodes = [c for c in codes if c in DE3 or c in EE1 or c in SL3]
            adm_only = all(c in ADM for c in codes)
            one_sl2 = len(codes) == 1 and codes[0] in SL2
            r_shape = bool(rowcodes) or one_sl2 or (len(codes) > 1 and not adm_only)
            if r_shape:
                firsts = []
                for c in codes:
                    if c not in ADM and c not in firsts:
                        firsts.append(c)
                it["rows"] = ", ".join("%s (%s %s)" % (ROW_OF.get(c, "no row"), c, NAMES[c]) for c in firsts) or "-"
                if pclass in ("library-refusal", "none"):
                    if pclass == "library-refusal":
                        c0 = diags_of(pdiags)[0]
                        cand = lib_rows.get(c0[0], [])
                        it["lib"] = "%s:%d:%d" % c0
                        it["librows"] = (cand[0][0] if len(cand) == 1 else
                                         ("one of %d: %s" % (len(cand), ",".join(sorted(x[0] for x in cand)))) if cand else "no catalogue row for the code")
                    else:
                        it["lib"] = "no paired wide row"
                        it["librows"] = "; ".join(sorted({LIB_SIDE[ROW_OF[c]] for c in firsts if c in ROW_OF})) or "-"
                    classR.append(it)
                else:
                    it["why"] = "(i) class R shape, paired wide row %s" % pclass
                    notin.append(it)
            elif pclass == "library-refusal":
                it["why"] = "(ii) %s, paired wide row a library refusal" % (
                    "admission-only list" if adm_only else "a single code of no row")
                notin.append(it)
        elif it["out"] == "accepted" and pclass == "library-refusal":
            it["why"] = "(iii) accepted at the base, paired wide row a library refusal"
            notin.append(it)

    # programs of SliceSourcePrograms by their corpus rows
    def prog(it):
        pv = it["m"]["provenance"]
        if pv.startswith("js-1:") or pv.startswith("generated:"):
            return pv
        return None

    # ---- dated lists ----
    b4map = {it["id"]: it for it in items}
    rec_ids = {}
    dated_report = []
    census_texts = {"census-inputs": opentext(args.census_inputs).read().splitlines(),
                    "census-test": opentext(args.census_test).read().splitlines()}
    prog_by_name = {}
    for it in items:
        pv = prog(it)
        if pv and pv.startswith("js-1:refused:"):
            prog_by_name[pv.split(":")[2]] = it
    for name, p in dated_files:
        cnt = collections.Counter()
        diffs = []
        with opentext(p) as f:
            cols = None
            for line in f:
                if line.startswith("#"):
                    continue
                c = line.rstrip("\n").split("\t")
                if cols is None:
                    cols = c
                    continue
                d = dict(zip(cols, c))
                k = d["kind"]
                if k == "b4":
                    it = b4map.get(d["id"])
                    if name.endswith("12-04c-admitted.tsv.gz"):
                        rec_ids[d["id"]] = d.get("admitted-by", "-")
                    if it is None:
                        cnt["b4 not in the base's B4 rows"] += 1
                        diffs.append((k, d["id"], "not in the base's B4 rows"))
                    elif (it["out"], it["diags"], it["note"]) == (d["base-outcome"], d["base-diagnostics"], d["base-messages"]):
                        cnt["b4 equal"] += 1
                    else:
                        cnt["b4 differ"] += 1
                        diffs.append((k, d["id"], "base %s %s; list %s %s" % (it["out"], it["diags"], d["base-outcome"], d["base-diagnostics"])))
                elif k in ("census-inputs", "census-test"):
                    if d["base-diagnostics"] in census_texts[k]:
                        cnt[k + " base line present"] += 1
                    else:
                        cnt[k + " base line absent"] += 1
                        diffs.append((k, d["id"], "base line %r not in the base's %s" % (d["base-diagnostics"], k)))
                elif k in ("census-file-inputs", "census-file-test"):
                    cnt[k + " (per-file counts: no per-file census in the base's reports; not checkable)"] += 1
                elif k == "checks":
                    if d["base-diagnostics"] in checks_text.splitlines():
                        cnt["checks base line present"] += 1
                    else:
                        cnt["checks base line absent"] += 1
                        diffs.append((k, d["id"], "base line not in checks.txt"))
                elif k == "program":
                    setname, pname = d["id"].split("|")[0], d["id"].split("|")[1]
                    if setname == "refused" and pname in prog_by_name:
                        it = prog_by_name[pname]
                        if (it["out"], it["diags"], it["note"]) == (d["base-outcome"], d["base-diagnostics"], d["base-messages"]):
                            cnt["program (refused) equal to its corpus row"] += 1
                        else:
                            cnt["program (refused) differs from its corpus row"] += 1
                            diffs.append((k, d["id"], "corpus row %s %s %s" % (it["id"], it["out"], it["diags"])))
                    else:
                        cnt["program (%s): no slice answer in the base's reports" % setname] += 1
                else:
                    cnt["other kind " + k] += 1
        dated_report.append((name, cnt, diffs))

    # ---- class C ----
    census = {k: read_census(p) for k, p in (("census-inputs", args.census_inputs), ("census-test", args.census_test))}
    cfiles = {"census-inputs": [], "census-test": []}
    for it in items:
        p = it["m"]["path"]
        key = "census-inputs" if p.startswith("inputs/") else ("census-test" if p.startswith("test/") else None)
        if key is None or it["out"] == "not-compiled":
            continue
        first = it["ds"][0][0] if it["ds"] else None
        if it["out"] == "refused" and first in SL2:
            cfiles[key].append((it, "parse failure at the base under %s %s" % (first, SL2[first]), SL2[first]))
        elif it.get("pclass") == "library-refusal":
            cfiles[key].append((it, "parsed at the base (B4 %s), paired wide row a library refusal" % it["out"], None))

    # ---- write ----
    W = []
    w = W.append
    w("<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->")
    w("<!-- SPDX-License-Identifier: Apache-2.0 -->")
    w("")
    w("# Bundle sjl-15-001, part S at window 2: the listing of classes R and C and of class H's further inputs, from the window-2 base run's reports")
    w("")
    w("**Written:** %s (`date -u`), by `listing-r-c-h.py` run unchanged over the window-2 base run's reports, after that run and before any after run of window 2, part A's after dispatch included (reading PR-W2-12). Base `%s`. This listing decides nothing and reads no verdict." % (started, args.base_commit))
    w("")
    w("**What was seen before the listing script was written** (answers 26 to 31's disclosure form): the W2-0 risk join over window 1's after-run report (its variant map and code split are the pairing and the library/non-library split used here), the scratch spike W2-1a, the window-2 branch's development comparisons and gated checks, the rehearsal W2-2 and the kinds of difference it showed, the three dated rule files of 2026-12-04, 12-04b and 12-04c with their lists, and window 1's judged runs. None of their outputs is read by the script (reading PR-W2-29): classes R, C and H are computed from the base run's reports, the base commit's frozen corpus manifest and texts, and the base commit's frontend mapping. The script was written and hashed before the base run and self-tested on synthetic input only.")
    w("")
    w("**The listing's rules** are the script's, quoted in full in its header; in short: class R (R16b:51, with answer 43c) is a B4 input or program refused at the base whose list holds a code of rows DE3, EE1 or SL3, or is one diagnostic under an SL2 code, or has more than one diagnostic and is not admission-only, and whose paired wide row (the W2-0 join's map) is a library refusal; class H's further inputs (R16b:50, :53) are found by the predicates H23 and H25 over each input's text and the base's list; class C (R16b:52) is every census line of the kinds it names, with the files the base's reports show it may count; and an input whose base answer the library's parse may move but no class holds is listed \"not in a class\" (plan W2-6b's recommended course; the alternative not taken is to stop and ask before W2-7).")
    w("")
    w("## 1. Sources")
    w("")
    w("| source | path | sha256 |")
    w("|---|---|---|")
    for k, p, h in src_hashes:
        w("| %s | `%s` | `%s` |" % (k, os.path.basename(p), h))
    w("")
    w("The report's header: " + "; ".join("%s %s" % (k, v.replace("\t", " ")) for k, v in sorted(header.items())) + ".")
    w("")
    w("The checks rows read: `%s`%s." % (esc(prog_row[0].strip()), ("; `%s`" % esc(acc_row[0].strip())) if acc_row else ""))
    w("")
    w("## 2. Counts")
    w("")
    nprogR = sum(1 for it in classR if prog(it))
    nprogH = sum(1 for it in classH if prog(it))
    nprogN = sum(1 for it in notin if prog(it))
    w("| class | B4 inputs | of which programs of SliceSourcePrograms |")
    w("|---|---:|---:|")
    w("| H (further inputs and the two named) | %d | %d |" % (len(classH), nprogH))
    w("| R | %d | %d |" % (len(classR), nprogR))
    w("| not in a class | %d | %d |" % (len(notin), nprogN))
    nC = sum(1 for k in census for kind, _, _ in census[k] if kind in CLASS_C_KINDS)
    w("| C (census lines of class C's kinds, both outputs) | %d lines | files named: %d (inputs), %d (test) |" % (
        nC, len(cfiles["census-inputs"]), len(cfiles["census-test"])))
    w("")
    w("Not in a class, by kind: " + "; ".join("%s: %d" % (k, v) for k, v in sorted(collections.Counter(it["why"].split(",")[0] for it in notin).items())) + ".")
    w("")
    w("Not in a class, held by row in the dated files' list of record (12-04c): %d; not held: %d." % (
        sum(1 for it in notin if it["id"] in rec_ids), sum(1 for it in notin if it["id"] not in rec_ids)))
    w("")
    w("Class R, by the correspondence row of the base's codes: " + "; ".join(
        "%s: %d" % (k, v) for k, v in sorted(collections.Counter(it["rows"].split(" (")[0] for it in classR).items())) + ".")
    w("")
    w("## 3. Class H's further inputs (row SL4; hand-offs H23 and H25)")
    w("")
    w("| id | goal | program | path | predicate and place | base outcome | base list | paired wide row |")
    w("|---|---|---|---|---|---|---|---|")
    for it in classH:
        w("| %s | %s | %s | `%s` | %s | %s | `%s` | %s `%s` |" % (it["id"], it["goal"], esc(prog(it) or "-"), esc(it["m"]["path"]),
                                                         esc(it["h"]), it["out"], esc(it["diags"]), it["pkey"], esc(it["pdiags"])))
    w("")
    w("## 4. Class R, by input and by program (rows SL2, SL3, DE3 and EE1)")
    w("")
    w("Each row: the base's list (code:line:column, in order), the correspondence row of each of its codes that is not the admission's (the check that refused it), the paired wide row and its first refusal (the library's, which stands in the input's place), that refusal's message, and the library's catalogue row (the frontend mapping's rows for the registry code; \"one of\" where the code maps to several). \"presumed\" marks a wide list whose library side rests on 2101 or 2217 alone; \"fallback\" a strict pair for an input with no sloppy or raw variant.")
    w("")
    w("### 4.1 Programs of SliceSourcePrograms")
    w("")
    w("| program (provenance) | id | base list | row of the base's check | pair | library's refusal | message | library's row |")
    w("|---|---|---|---|---|---|---|---|")
    for it in classR:
        if prog(it):
            w("| %s | %s | `%s` | %s | %s %s%s | `%s` | %s | %s |" % (esc(prog(it)), it["id"], esc(it["diags"]), esc(it["rows"]), it["pkey"], it["prole"],
                                                            " presumed" if it["presumed"] else "", it["lib"], esc(it["pmsg"]), esc(it["librows"])))
    w("")
    w("### 4.2 B4 inputs")
    w("")
    w("| id | goal | base list | row of the base's check | pair | library's refusal | message | library's row |")
    w("|---|---|---|---|---|---|---|---|")
    for it in classR:
        if not prog(it):
            w("| %s | %s | `%s` | %s | %s %s%s | `%s` | %s | %s |" % (it["id"], it["goal"], esc(it["diags"]), esc(it["rows"]), it["pkey"], it["prole"],
                                                            " presumed" if it["presumed"] else "", it["lib"], esc(it["pmsg"]), esc(it["librows"])))
    w("")
    w("## 5. Class C, by census line (row SL5)")
    w("")
    for k in ("census-inputs", "census-test"):
        w("### 5.%d `%s`" % (1 if k == "census-inputs" else 2, k))
        w("")
        bycode = collections.Counter(code for _, _, code in cfiles[k] if code)
        w("| line | kind | files it may count, from the base's reports |")
        w("|---|---|---|")
        for kind, line, key in census[k]:
            if kind in ("blank", "section-header"):
                continue
            if kind == "failure":
                n = bycode.get(key, 0)
                files = "the %d files whose B4 list begins with %s (the census prints %s); and any file of the table below that the library refuses" % (n, key, line.split("|")[1])
            elif kind in CLASS_C_KINDS:
                files = "any file of the table below (%d files)" % len(cfiles[k])
            else:
                files = "outside class C's kinds: no file is listed for it"
            w("| `%s` | %s | %s |" % (esc(line), kind, files))
        w("")
        w("Files (%d):" % len(cfiles[k]))
        w("")
        w("| id | path | at the base | paired wide row |")
        w("|---|---|---|---|")
        for it, role, _ in cfiles[k]:
            w("| %s | `%s` | %s | %s `%s` |" % (it["id"], esc(it["m"]["path"]), esc(role), it.get("pkey", "-"), esc(it.get("pdiags", "-"))))
        w("")
    w("## 6. Not in a class")
    w("")
    w("Recorded, not decided: W2-9 reads each as a regression unless a class or a dated file's row admits it, or the owner rules (plan W2-6b's decision point). \"12-04c\" names the admitted-by column of the dated files' list of record where it holds the input by row.")
    w("")
    w("| id | goal | program | kind | base outcome | base list | pair | pair's list | 12-04c |")
    w("|---|---|---|---|---|---|---|---|---|")
    for it in notin:
        w("| %s | %s | %s | %s | %s | `%s` | %s %s | `%s` | %s |" % (it["id"], it["goal"], esc(prog(it) or "-"), esc(it["why"]), it["out"],
                                                         esc(it["diags"]), it["pkey"], it["prole"], esc(it["pdiags"]),
                                                         esc(rec_ids.get(it["id"], "not held"))))
    w("")
    w("## 7. The dated files' lists checked against the base's reports")
    w("")
    for name, cnt, diffs in dated_report:
        w("- `%s`: %s." % (name, "; ".join("%s %d" % (k, v) for k, v in sorted(cnt.items()))))
    w("")
    alld = [(n, d) for n, _, ds in dated_report for d in ds]
    if alld:
        w("| list | kind | id | what differs |")
        w("|---|---|---|---|")
        for n, (k, i, what) in alld:
            w("| %s | %s | %s | %s |" % (n.split("revised-")[1].split("-admitted")[0], k, esc(i), esc(what)))
    else:
        w("Every checkable row's base answer equals the base's reports.")
    w("")
    w("## 8. Codes seen in the base's B4 lists")
    w("")
    w(", ".join("%s %s %d" % (c, NAMES[c], n) for c, n in sorted(seen_codes.items())) + ".")
    w("")
    return "\n".join(W) + "\n"


if __name__ == "__main__":
    sys.exit(main())
