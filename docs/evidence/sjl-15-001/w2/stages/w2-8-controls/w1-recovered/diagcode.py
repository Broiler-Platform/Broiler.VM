#!/usr/bin/env python3
# diagcode.py IN OUT: the third change of bundle sjl-15-001's part B control (R0:145, "one diagnostic's code changed"),
# which eng/compare-parse-corpus.py's control mode does not make (its options are the hash, the outcome flip, a
# column and a B5 specifier). As bundle sjl-13-001's part B control did by hand (controls/partb/hand-change.txt), and
# scripted here: in IN (the control mode's output, a copy of the base report with one hash changed and one outcome
# flipped), the first refused B1 bytecode compilation with a diagnostic, other than the two the mode changed, has the
# code of its first diagnostic replaced by the code that refused B1 bytecode compilations give most often as their
# first code, other than its own (ties: the smaller code). Place and every other entry unchanged. One comment line,
# saying what changed, is added after the mode's own comment line. OUT is written gzip'd with mtime 0.
import collections, gzip, sys

src, out = sys.argv[1], sys.argv[2]
text = gzip.decompress(open(src, 'rb').read()).decode('utf-8')
lines = text[:-1].split('\n')
mode_note = next(i for i, l in enumerate(lines) if l.startswith('# control'))
rows = [(i, l.split('\t')) for i, l in enumerate(lines) if not l.startswith('#')]
# the two keys the mode changed are named in its comment line
note = lines[mode_note]
first = None
counts = collections.Counter()
for i, c in rows:
    if c[1] == 'B1' and c[3] == 'bytecode' and c[4] == 'refused' and c[5] != '-':
        counts[c[5].split(';')[0].split(':')[0]] += 1
for i, c in rows:
    key = ' '.join(c[:4])
    if c[1] == 'B1' and c[3] == 'bytecode' and c[4] == 'refused' and c[5] != '-' and key not in note:
        first = (i, c); break
if first is None:
    sys.exit('no refused B1 bytecode compilation with a diagnostic outside the mode\'s two')
i, c = first
entry, _, rest = c[5].partition(';')
code, line, column = entry.split(':')
new = min((-n, k) for k, n in counts.items() if k != code)[1]
c[5] = f'{new}:{line}:{column}' + (';' + rest if rest else '')
lines[i] = '\t'.join(c)
added = (f'# control (scripted, bundle sjl-15-001 part B, notes-c/scripts/diagcode.py): {" ".join(c[:4])}, its first '
         f'diagnostic\'s code {code} at {line}:{column} changed to {new} (the most frequent first code of refused B1 '
         f'bytecode compilations other than {code}); nothing else differs from the control mode\'s output')
lines.insert(mode_note + 1, added)
open(out, 'wb').write(gzip.compress(('\n'.join(lines) + '\n').encode('utf-8'), mtime=0))
print(added)
