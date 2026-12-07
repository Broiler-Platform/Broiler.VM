# W2-9 (bundle sjl-15-001, window 2): what was found after the parts' data were seen

Written 2026-12-07 from about 22:20Z, after `readings.md` was hashed (22:07:54Z) and after parts A, B, S, C, D, F, H, I
and J's retained outputs at window 2 were read (the first read at 22:12Z, `logs/judgement-times.txt`). Hashed into
`readings-addendum.sha256` when written. It takes no reading: items 1 and 2 are the owner's, item 3 is an own-script
fault recorded in answer 38a's form, and item 4 is information.

## 1. [O] Part S: census lines whose move reading S7 cannot admit (part S's verdict is not written)
- **What was found.** Both census outputs move at window 2: `census-inputs` in 105 keys (lines only at the base 96, only
  after 103) and `census-test` in 148 keys (133, 146). 29 and 76 of them are rows of the list of record of 2026-12-04c,
  base and after line as its row gives them (lines W2 and W2b). The other 76 and 72 (`#` lines 3, construct lines 68,
  constructs-needed lines 14, rank lines 34, first-refusal lines 29) are no row of the list, so they are admitted only
  as class C, under answer 55c ("A census line's move is admitted when every file moving it is in that census's
  pool"). No `ConstructOutsideManifest` line moves (`census-test` holds `ConstructOutsideManifest|20` at both).
  `w2/after/judgement/parts/census-summary.txt`, `census-moves.tsv`.
- **Why reading S7 cannot admit them.** No run gives a per-file census, so S7 (hashed before the data) reads "every file
  moving it" from the B4 reports: a file can move a census line only if its B4 answer moves, or the list holds it as a
  census file; a line is admitted when every such file of that census is in its pool. 1,270 of `census-inputs`' 1,609
  B4-moved files and 27,417 of `census-test`'s 32,242 are outside the listing's pools (395 and 5,123 files). Each of
  them is refused at both commits and differs in its diagnostic list alone (no outcome moves outside the pools), and
  each B4 move is itself admitted by its own row of the list of record (W2 28,667, W2b 20). Under S7 as hashed, a
  line those files could move cannot be shown to move only by pool files, so the 148 lines read as no class, and part
  S would read NOT MET.
- **What the data also show.** Every one of those 28,687 out-of-pool files has an admission code (2104, 2204 or 2206)
  in its after list, and all but two in their base list; the slice admission reports those codes only over a parsed
  tree, so each was parsed at both commits. A file parsed at both commits moves a census line only by its construct
  counts, and the list of record holds by row the files whose construct counts move (its census-file rows, 3 and 137).
  This is the session's inference from the reports; no run attributed a line's move file by file.
- **Options** (the brief's three, with a fourth the data suggest; none taken here):
  - (a) *A reading, written after part S's data were seen, as the owner's*: read "every file moving it" as the files
    whose census entry can move: a file outside the census's pool parses at both commits (its base pair is a library
    acceptance and its slice lists hold admission codes at both), so it moves a line only by its construct counts,
    which the list of record holds by row; a line moved by pool files and listed census files is admitted under 55c.
    Part S is then read on the same retained runs; weaker evidence.
  - (b) *Revise by list, weaker evidence*: a dated rule file admitting the 148 census line moves by row (base and after
    line), written after the runs were seen.
  - (c) *Leave part S NOT MET* on the retained runs, the census lines listed as regressions.
  - (d) *Hold*: take a per-file census of both commits (a new locked run) so each line's move is attributed file by
    file, then read part S.
- Everything else part S reads at window 2 holds: every B4 difference is in class H (5), R (1,400) or a row of the list
  of record (W2 32,439, W2b 29, W2c 1), none outside; no input accepted at both commits differs; the `--checks` rows pass
  at both commits (the tokenizer row deleted under 40c, the template row as 43d revises it); the control reports three
  differences as stated (`w2/after/judgement/parts/b4-summary.txt`, `w2/after/judgement/parth/rows.txt`,
  `w2/controls/s/`).

## 2. [O] Part J: two workloads' D exceeds N at window 2 (part J's verdict is not written)
- **What was found.** `measurement/w2/measurement/summary.txt`: every lane's condition passes (0 condition lines differ,
  0 children exit non-zero), one effective-configuration line, and D <= N for four workloads; for `expressions`
  D = 2.691 against N = 1.488, and for `literals` D = 2.584 against N = 0.421 (ms). The MET line (R0:292) reads "for
  every workload D <= N", and part J admits no class ("a measurement admits no class"); bundle sjl-13-001's part J
  readings add "with several workloads, a NOT MET under no change is likely, and the bundle reads it so". So part J
  would read NOT MET at window 2, and over both windows (reading V1). The lane is not controlled (PR-14): it decides no
  speed claim. `w2/after/judgement/partj/partj-reads.txt`.
- **Options** (none taken here): (a) *leave part J NOT MET*, as the rule's own reading says a bundle reads such a
  result, no speed claim; (b) *revise by list, weaker evidence* (a dated file admitting the two workloads' D, written
  after the run was seen); (c) *hold* (a retake of part J is not a re-run the rule provides for: "a failed condition is
  a NOT MET, not a re-run", and only an interrupted collection may be run again).

## 3. An own-script fault, corrected before any verdict was written (answer 38a's form; information)
`parts-b4-w2.py` v1 compared, for a B4 row accepted after, the report's note column (an accepted row's binding table)
with the list of record's after-messages column (`[]`), and so read four inputs the list holds as becoming accepted
(J000966, J001679, T030354, T040469, admitted by row under answer 45a) as not admitted. Line W2 admits such an input
"that move by row alone, with no claim on its artifact or binding table", and an accepted row carries no messages.
v2 reads an accepted row's messages as `[]` and leaves its binding table to the classes, as S3 words it; both versions
are kept (`scripts/parts-b4-w2-v1.py.txt`, `logs/b4-summary-v1.txt`), each hashed before its run.

## 4. Information, no reading
- Part A: none of the fifteen changed rows changes a verdict: each is Exhausted at both commits and moves its
  exhausted dimension only, the tool's class (c'), re-runs agreeing at both commits.
- The window-2 hosted `run.json` files are GitHub's full REST records as downloaded, unlike window 1's trimmed ones,
  and carry the repository owner's account name; they are retained outputs and are imported unchanged.
