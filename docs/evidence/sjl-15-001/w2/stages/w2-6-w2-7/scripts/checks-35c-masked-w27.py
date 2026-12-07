#!/usr/bin/env python3
# checks-35c-masked-w27.py: W2-7 review fix (2026-12-07), outside every lock. Compares the after run's first
# `--checks --verbose` output (ev/after/checks.txt, rc=1) with its answer-35c rerun on the same binaries
# (ev/after/checks-rerun.txt, rc=0) under predeclared-w27.md (b)'s masks 1-6, as far as they apply to a text output:
#   1. elapsed lines left out; every "<n> ms" timing replaced by "<ms>";
#   2. every stack address "0x<hex>" replaced by "<addr>";
#   3. load-average lines left out (none expected in checks output);
#   4. absolute paths under /home/user/ or /tmp/ replaced by "<path>";
#   5, 6. do not apply (no .dll/.pdb bytes, no part J timing columns).
# Prints counts and the lines that still differ, in file order (difflib.ndiff) and as sorted multisets. Counts only:
# no reading, no verdict. Usage: checks-35c-masked-w27.py <first> <rerun>
import collections
import difflib
import re
import sys

MS = re.compile(r"\b[0-9]+(\.[0-9]+)? ?ms\b")
ADDR = re.compile(r"\b0x[0-9a-fA-F]+\b")
PATH = re.compile(r"(/home/user|/tmp)/[^\s,;:()'\"]*")


def masked(path):
    out = []
    with open(path, encoding="utf-8", errors="replace") as f:
        for line in f.read().splitlines():
            s = line.strip()
            if s.startswith("elapsed"):
                continue
            if "load average" in s or s.startswith("loadavg"):
                continue
            line = MS.sub("<ms>", line)
            line = ADDR.sub("<addr>", line)
            line = PATH.sub("<path>", line)
            out.append(line)
    return out


a, b = masked(sys.argv[1]), masked(sys.argv[2])
print("# masked lines: first %d, rerun %d" % (len(a), len(b)))
d = [l for l in difflib.ndiff(a, b) if l[:2] in ("- ", "+ ")]
print("# in file order (ndiff): only in first %d, only in rerun %d"
      % (sum(1 for l in d if l[0] == "-"), sum(1 for l in d if l[0] == "+")))
for l in d:
    print(("< " if l[0] == "-" else "> ") + l[2:])
ca, cb = collections.Counter(a), collections.Counter(b)
oa, ob = ca - cb, cb - ca
print("# as sorted multisets: only in first %d, only in rerun %d" % (sum(oa.values()), sum(ob.values())))
for l in sorted(oa.elements()):
    print("< " + l)
for l in sorted(ob.elements()):
    print("> " + l)
