#!/usr/bin/env python3
# sctl.py: part S's control at window 2 (R0:172; R16b:87-88), a copy of the window-2 base report and of one census
# output with exactly three changes. DRAFT of 2026-12-07, revised after review (W2-8 controls drafting stage; run only
# by tools/selftest.py on synthetic reports, before the revision; the revision removed the --exclude-ids option only).
#
#   sctl.py BASE_REPORT BASE_CENSUS ADMITTED_LIST OUT_REPORT OUT_CENSUS
#
# The three changes, each picked by a predeclared rule from the base's own report in report order, never from any
# after run (predeclared-controls.md, control S):
#   1. BINDINGS. The first accepted B4 compilation, not excluded, whose binding table (the row's note, the mode's JSON
#      array of [name, kind, slot] in slot order) holds two entries whose names or kinds differ: its first entry and
#      the first later entry differing from it in name or kind exchange their names and kinds, each slot staying in
#      place, so the table is still in slot order and two bindings have swapped slots. The artifact's hash and length
#      are not touched, so `identity` reports it as `bindings` (compare-parse-corpus.py:434-436).
#   2. MESSAGES. The first refused B4 compilation, not excluded, whose diagnostics are all the admission's own codes
#      (2104 ConstructOutsideManifest, 2204 AssignmentToConstant of row RS4, 2206 UnresolvableIdentifier of row RS3;
#      R16b:54 reads a moved refusal of rows RS3 and RS4 as a regression, and answer 43c reads an admission-only list
#      as no class R), and whose first message holds an ASCII letter outside an escape: that letter becomes `x` (or
#      `y` where it was `x`). The diagnostics column is not touched, so `identity` reports it as `messages`
#      (compare-parse-corpus.py:443-445).
#   3. CENSUS ([S], predeclared-controls.md section 5). The census output's first line, "# broiler.javascript.slice
#      construct census over N files", has N made N+1. That line counts files read, which no parse moves, so it is no
#      line of class C's kinds (R16b:52); it must not appear in the admitted list's census-inputs rows. Every other
#      byte of the census is unchanged.
# EXCLUDED: every B4 input the dated file 2026-12-04c's admitted list holds (kind b4, its id; that list is the union
# of the lists of 2026-12-04 and 2026-12-04b with 12-04c's rows), so that none of the three changes falls on an input
# a dated file admits by row (R16b:87-88, "none of them is a listed input's class"). W2-6b's listing is not read:
# classes H and R admit no binding-table move of an input accepted at both commits, and class R takes no refusal
# whose codes are the admission's (R16b:51; answer 43c), so neither pick can fall in a class the listing holds
# ([S]; predeclared-controls.md section 5). The report copy gets one comment line, before the column line, naming
# the three changes.
# Exit 0 with the note on stdout; 2 when a pick cannot be made or an input is not what it should be.
import gzip
import json
import pathlib
import re
import sys

FORMAT = "#% format\tbroiler-vm-parse-corpus-report\t1"
ADMISSION = {"2104", "2204", "2206"}
CENSUS_FIRST = re.compile(r"^# broiler\.javascript\.slice construct census over (\d+) files$")


def refuse(message):
    print("sctl: refused: " + message, file=sys.stderr)
    raise SystemExit(2)


def read_text(path):
    data = pathlib.Path(path).read_bytes()
    return (gzip.decompress(data) if data[:2] == b"\x1f\x8b" else data).decode("utf-8")


def elements(array):
    """The raw texts of a JSON array's top-level elements, as the mode wrote them (ASCII, no spaces)."""
    if not (array.startswith("[") and array.endswith("]")):
        return None
    out, depth, start, quoted, escaped = [], 0, 1, False, False
    for at in range(1, len(array) - 1):
        ch = array[at]
        if quoted:
            if escaped:
                escaped = False
            elif ch == "\\":
                escaped = True
            elif ch == '"':
                quoted = False
        elif ch == '"':
            quoted = True
        elif ch == "[":
            depth += 1
        elif ch == "]":
            depth -= 1
        elif ch == "," and depth == 0:
            out.append(array[start:at])
            start = at + 1
    if len(array) > 2:
        out.append(array[start:len(array) - 1])
    return out


def swap_bindings(note):
    """The note with two bindings' names and kinds exchanged, slots in place, or None where the table has no pair."""
    raw = elements(note)
    try:
        table = json.loads(note)
    except ValueError:
        return None
    if raw is None or len(raw) != len(table) or len(table) < 2:
        return None
    other = next((j for j in range(1, len(table)) if table[j][:2] != table[0][:2]), None)
    if other is None:
        return None
    head0, _, slot0 = raw[0].rpartition(",")
    head1, _, slot1 = raw[other].rpartition(",")
    raw[0], raw[other] = head1 + "," + slot0, head0 + "," + slot1
    changed = "[" + ",".join(raw) + "]"
    after = json.loads(changed)
    expect = list(table)
    expect[0] = [table[other][0], table[other][1], table[0][2]]
    expect[other] = [table[0][0], table[0][1], table[other][2]]
    if after != expect or not changed.isascii():
        refuse("the binding swap did not give the predeclared table")
    return changed, (table[0], table[other])


def change_message(note):
    """The note with the first ASCII letter of its first message, outside an escape, changed; or None."""
    raw = elements(note)
    try:
        messages = json.loads(note)
    except ValueError:
        return None
    if raw is None or not messages or not raw[0].startswith('"'):
        return None
    first, at, escaped = raw[0], 1, False
    while at < len(first) - 1:
        ch = first[at]
        if ch == "\\":
            at += 6 if first[at + 1] == "u" else 2
            continue
        if ch.isascii() and ch.isalpha():
            new = "y" if ch == "x" else "x"
            raw[0] = first[:at] + new + first[at + 1:]
            changed = "[" + ",".join(raw) + "]"
            after = json.loads(changed)
            if after[1:] != messages[1:] or after[0] == messages[0] or len(after[0]) != len(messages[0]):
                refuse("the message change did not give the predeclared note")
            return changed, (ch, new, at)
        at += 1
    return None


def main(argv):
    if len(argv) != 5:
        refuse("usage: sctl.py BASE_REPORT BASE_CENSUS ADMITTED_LIST OUT_REPORT OUT_CENSUS")
    base_report, base_census, admitted, out_report, out_census = argv

    excluded, listed_census = set(), []
    for line in read_text(admitted).split("\n"):
        if not line or line.startswith("#"):
            continue
        cells = line.split("\t")
        if cells[0] == "b4":
            excluded.add(cells[1])
        elif cells[0] == "census-inputs":
            listed_census.append(line)

    text = read_text(base_report)
    if "\r" in text or not text.endswith("\n"):
        refuse("the report's lines do not all end in LF")
    lines = text[:-1].split("\n")
    if FORMAT not in lines:
        refuse("not a parse-corpus report of format 1")
    column = next(index for index, line in enumerate(lines) if not line.startswith("#"))

    bound = refused = None
    for index in range(column + 1, len(lines)):
        cells = lines[index].split("\t")
        if cells[1] != "B4" or cells[0] in excluded:
            continue
        if bound is None and cells[4] == "accepted":
            swapped = swap_bindings(cells[8])
            if swapped is not None:
                cells[8] = swapped[0]
                lines[index] = "\t".join(cells)
                bound = (" ".join(cells[:4]), swapped[1])
                continue
        if refused is None and cells[4] == "refused" and cells[5] != "-":
            codes = {entry.split(":")[0] for entry in cells[5].split(";")}
            if codes <= ADMISSION:
                changed = change_message(cells[8])
                if changed is not None:
                    cells[8] = changed[0]
                    lines[index] = "\t".join(cells)
                    refused = (" ".join(cells[:4]), cells[5], changed[1])
        if bound is not None and refused is not None:
            break
    if bound is None:
        refuse("no accepted B4 compilation outside the lists with two bindings that differ in name or kind")
    if refused is None:
        refuse("no refused B4 compilation outside the lists, admission codes only, with a letter in its first message")

    census = read_text(base_census)
    first, newline, rest = census.partition("\n")
    match = CENSUS_FIRST.match(first)
    if not match or not newline:
        refuse("the census's first line is not the predeclared one")
    if any(first in row.split("\t") for row in listed_census):
        refuse("the census's first line is listed in the admitted list's census-inputs rows")
    files = int(match.group(1))
    changed_first = f"# broiler.javascript.slice construct census over {files + 1} files"

    note = (f"# control (W2-8, bundle sjl-15-001 part S, window 2): {bound[0]} has two bindings swapped "
            f"({bound[1][0][0]} {bound[1][0][1]} and {bound[1][1][0]} {bound[1][1][1]} exchange slots "
            f"{bound[1][0][2]} and {bound[1][1][2]}); {refused[0]} ({refused[1]}) has its first message's letter "
            f"{refused[2][0]!r} changed to {refused[2][1]!r}; the census's first line reads {files + 1} files where "
            f"the base's reads {files}; nothing else differs from {pathlib.Path(base_report).name} and "
            f"{pathlib.Path(base_census).name}; excluded {len(excluded)} input ids, the admitted list's b4 rows")
    lines.insert(column, note)
    out = ("\n".join(lines) + "\n").encode("utf-8")
    pathlib.Path(out_report).write_bytes(gzip.compress(out, mtime=0) if out_report.endswith(".gz") else out)
    pathlib.Path(out_census).write_bytes((changed_first + newline + rest).encode("utf-8"))
    print(note)
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
