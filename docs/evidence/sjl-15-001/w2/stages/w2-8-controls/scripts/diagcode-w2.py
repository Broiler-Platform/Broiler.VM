#!/usr/bin/env python3
# diagcode-w2.py IN OUT: part B's third change (R0:145, "one diagnostic's code changed"), on the copy that
# `compare-parse-corpus.py control IN` made of the window-2 base report (W2-8, PR-W2-13). DRAFT of 2026-12-07.
#
# It changes the code of the first diagnostic of the first refused B1 bytecode compilation (report order) that has
# one: to 2101, or to 2102 where it was 2101. The compilation's place, its other entries and every other byte of
# the report are unchanged; one comment line saying what changed is put before the column line, where the tool's
# own control mode puts its note (the reader skips comment lines there). Window 1's diagcode.py (pruned in scratch;
# blob in 82990052's docs/evidence/sjl-15-001/stages/w1-8-controls/scripts/) made the change W1-8 recorded in bundle
# sjl-15-001's window-1 record (README, part B, "The control", and controls/b/); this file restates the rule that
# record shows, not its values. W2-8's part 0 recovers it and, where it does what this file says, records so; the
# hashed draft stays the one run (predeclared-controls.md, control B).
#
# Exit 0 with the note on stdout; 2 when no such compilation exists or the input is not a report of format 1.
import gzip
import pathlib
import sys

FORMAT = "#% format\tbroiler-vm-parse-corpus-report\t1"


def main(source, target):
    data = pathlib.Path(source).read_bytes()
    text = (gzip.decompress(data) if data[:2] == b"\x1f\x8b" else data).decode("utf-8")
    if "\r" in text or not text.endswith("\n"):
        print("diagcode-w2: refused: lines do not all end in LF", file=sys.stderr)
        return 2
    lines = text[:-1].split("\n")
    if FORMAT not in lines:
        print("diagcode-w2: refused: not a parse-corpus report of format 1", file=sys.stderr)
        return 2
    column = next(index for index, line in enumerate(lines) if not line.startswith("#"))
    changed = None
    for index in range(column + 1, len(lines)):
        cells = lines[index].split("\t")
        if cells[1] == "B1" and cells[3] == "bytecode" and cells[4] == "refused" and cells[5] != "-":
            first, _, rest = cells[5].partition(";")
            code, line_number, place = first.split(":")
            new = "2102" if code == "2101" else "2101"
            cells[5] = f"{new}:{line_number}:{place}" + (";" + rest if rest else "")
            lines[index] = "\t".join(cells)
            changed = (" ".join(cells[:4]), code, new, f"{line_number}:{place}")
            break
    if changed is None:
        print("diagcode-w2: refused: no refused B1 bytecode compilation with a diagnostic", file=sys.stderr)
        return 2
    key, old, new, at = changed
    note = (f"# control (W2-8, bundle sjl-15-001 part B, window 2): {key} has the code of its first diagnostic "
            f"changed from {old} to {new} at {at}; nothing else differs from {pathlib.Path(source).name}")
    lines.insert(column, note)
    out = ("\n".join(lines) + "\n").encode("utf-8")
    pathlib.Path(target).write_bytes(gzip.compress(out, mtime=0) if target.endswith(".gz") else out)
    print(note)
    return 0


if __name__ == "__main__":
    if len(sys.argv) != 3:
        print("usage: diagcode-w2.py IN OUT", file=sys.stderr)
        sys.exit(2)
    sys.exit(main(sys.argv[1], sys.argv[2]))
