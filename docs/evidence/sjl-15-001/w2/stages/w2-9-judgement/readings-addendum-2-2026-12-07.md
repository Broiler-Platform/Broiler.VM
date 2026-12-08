# W2-9 (bundle sjl-15-001, window 2): what review found after the judgement (addendum 2)

Written 2026-12-07 from about 22:45Z by W2-9's fixer, after `readings.md` (hashed 22:07:54Z) and the first addendum
(hashed 22:19:48Z), after every part's data were seen, after the final check at `2ed2642a` and after that head was
pushed (22:37:15Z), on the findings of that head's review. Hashed into `readings-addendum-2.sha256` when written. It
takes no reading, moves no verdict and changes no rule's words; parts S and J stay held for the owner as the first
addendum holds them. Each item says what was found, what is recorded, and where.

## 1. Answer 55a's two inputs differ in their message (a correction of the README's part S)
The README's part S (section of 2026-12-07) says "answer 55a's two inputs, T041590 and T041591, read in class R, show
no difference". That is wrong. In sub-population B4 both are refused at both commits with one diagnostic, code 2005 at
49:1, the library's refusal the listing names for them (answer 55a: "the library's refusal 2005:49:1"), and both differ
in the message alone: the base's run-1 report gives the message "a unicode escape that names no code point", the
after's "a string literal holds a `\\x` or `\\u` escape that is not well formed" (each the row's note column, as the
report escapes it). Reading S2 reads class R's message "as the
library's when it is the message the after report gives for that entry", so both differences are admitted in class R,
and `w2/after/judgement/parts/b4-differences.tsv` already counts them there (admitted by `R`, detail
`library 2005:49:1 (55a)`; `b4-summary.txt`: "class R listed (incl. answer 55a's two): 1551, of which differ: 1431").
No count and no admission moves; only the README's sentence and the report that repeated it were wrong.

## 2. Part A's read script was changed after part A's read began (answer 38a's form; information)
`parta-reads-w2.py` was hashed as v1 (`b004b7c2cb9202496b377c90704e50020deef2bf2eef05a890e30fb0d0d64f83`) with W2-9's
other read scripts, part A's read began at 22:11:59Z (`logs/judgement-times.txt`), and v2
(`74a604641697e9bcdd4babf6ce3f9900b048e6ff952ff2dc7a918201b63b127b`, the version in
`w2/after/judgement/scripts/parta-reads-w2.py.txt`) was hashed at 22:12:27Z, its change recorded in `scripts.sha256`
alone as "the binaries log read one line per list". Unlike `parts-b4-w2.py`'s fault (the first addendum, item 3), v1's
text and v1's output were not kept, and the change was named nowhere in the bundle until now: a departure from answer
38a's form, which keeps both versions.
- What v1 printed is not known from any record, so whether its output read A1's "complete" as true cannot be shown.
- What A1 reads does not rest on v2 alone. The term v2 changed is the binaries log's count of lists and distinct
  lists. Each of the four binaries logs states its own count on its last line ("runners: 4; lists: 5; distinct lists:
  1"), and W2-8b's `w2/after/parta-comparisons/completeness.txt`, written before W2-9 by W2-8b's own script, reads
  "binaries log 5 lists, 1 distinct" for each form at each commit. v2's read ("binaries log 5 lists, 1 distinct;
  complete=True", four times) agrees with both, so a v1 that read the log otherwise would have disagreed with the log's
  own line and with W2-8b's read, not shown a second build. Part A's reading stands as written.

## 3. Readings that give no alternative not taken
The brief asks each reading to carry the alternative not taken. These rows of `readings.md` carry none: A4, B4, B5, S1,
S-control, C1, D1, D2, F1, T1, H1, H2, I1, J1 ("no speed claim (PR-14)" is part of the reading, not an alternative),
and the row on the walk of `hashcheck-2.py`'s form and `measurement/w2/`. W1-9's readings file leaves several rows
without one too. The README's readings table shows "counting rows the window added" for H1 and H2 and "a speed claim"
for J1 in its "Not taken" column; neither phrase is in the hashed `readings.md`: both were written after the hash, with
the README, and are read as "none". No alternative is added here after the data were seen; each of these rows is the
owner's to confirm or overturn, as the README's "Left to the owner" item 3 says of every reading.

## 4. Reading I-check's archive, changed after the first final check (information)
`readings.md`'s I-check named the `docs/evidence/` files the architecture tests read as "every bundle's top-level files
and the current milestone's bundle". The first final check, at `7bf6e201` (one locked run, 22:29:38Z to 22:32:11Z),
failed rules K3 and K4 on that archive alone, since they read the folders the composition register names in its evidence
column; `final-w2-steps.sh` v2 (hashed 22:32:58Z, `logs/final-check-correction.txt`) adds those folders, and the check
was taken again, whole, in its own lock at `2ed2642a` (22:33:35Z to 22:35:45Z). That is two takings where the brief
asks for one locked run: a departure, recorded. No part reads the final check, so no verdict turns on it.
- **Disk, as measured** (each taking's `status.txt`), against the arithmetic `readings.md` wrote before the run (an
  archive of about 245 MiB, a floor near 8440 MiB, a projected low near 9400 MiB): the first taking's archive 218 MiB by
  blob sizes (243 MiB extracted), free 10667 MiB before, floor 8410 MiB, lowest 10277 MiB; the second's 220 MiB (245 MiB
  extracted), free 10666 MiB before, floor 8412 MiB, lowest 10276 MiB. Both stayed above the floor and above 6144 MiB.
- **The scripts that ran it** (`final-w2.sh`, `final-w2-steps.sh` v2 and v1, `manifest-check-w2.py`) and the correction
  note are now kept in the bundle beside W2-9's other scripts, as W1-9 kept its final-check scripts.
- **The pid file** `logs/final.pid` names the wrapper `final-w2.sh` (pid 25375), the parent of the `run.sh` that held the
  lock (pid 25378), not the lock holder itself. The wrapper waits for `run.sh` and then deletes the tree, so the wait on
  the wrapper's pid (22:33:38Z to 22:35:53Z) covered the whole lock; review of the session's actions found none inside it.
- **Window 1's lists in the check.** `hashcheck-w2.py` reads window 1's lists as W1-9's `hashcheck-2.py` read them, every
  `hashes.txt` and the lists its `OTHER` table names. Eight window-1 lists are read by neither:
  `first-takings/after/hashes-logs-gate.txt`, `first-takings/base/hashes-logs-gate.txt`, `measurement/hashes-import.txt`,
  `stages/w1-6r-w1-7r/hashes-post-2.sha256`, `stages/w1-6r-w1-7r/hashes-post-2.txt`, `stages/w1-8-controls/hashes-fix.txt`,
  `stages/w1-8b-part-a/hashes-fix.txt`, `stages/w1-8b-part-a/hashes-post.txt`. Window 1's coverage is W1-9's and is
  unchanged: no window-1 file changed since `4e86bdb4` (`git diff --name-status 4e86bdb4 HEAD` over the bundle names
  only added files and the README and `manifest.json`), and `manifest.json` lists each of their files.

## 5. The import's lists column and the folders it found no list in (information)
`w2/after/judgement/import/moves.tsv` is left as written; the note beside it,
`w2/after/judgement/import/moves-note-2026-12-07.md`, says which list covers each folder whose before-and-after check
was empty and what its `lists-sha256` column holds.

## 6. For the owner, as information
- **The hosted `run.json` files.** The four window-2 `run.json` files (`w2/base/hosted/`, `w2/after/hosted/`,
  `w2/stages/w2-8b-part-a/hosted-dl/base/` and `after/`) are GitHub's full REST records as downloaded and carry the
  repository owner's account name (a `login` field); window 1's were trimmed records. They are retained outputs,
  imported unchanged, and already pushed on the evidence branch. Whether to keep them as they are, or trim them with a
  recorded departure before the merge, is the owner's (the README's "Left to the owner", note of 2026-12-07).
- **The answers this bundle records.** Answers 59a to 60d are SJL-15.5's and the v05-v07 change's, and answers 42a to
  42c, 44a and 44b, 48a to 48d, 50a to 50c and 53a and 53b are SJL-15.5's; none is this bundle's. Where W2-9's texts
  gave a range taking them in ("answers 40a to 61c", "55a to 61c"), they are read as the answers `readings.md` names.
- **The push's retry loop** of 22:37Z retried on any failure, a refusal included, where the brief stops on a refusal; it
  never fired (one push, accepted, fast-forward, no `+`). Later pushes retry on a network error alone.
