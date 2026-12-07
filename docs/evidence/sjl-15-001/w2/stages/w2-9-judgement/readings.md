# W2-9 (bundle sjl-15-001, window 2): the readings taken before any part is judged

Written 2026-12-07 from 22:05Z, before any part of the rule is judged at window 2 and before W2-9 reads any part's
retained output for its judgement. Hashed into `readings.sha256` beside this file when written (the time in
`readings-hashed-at.txt`); nothing is added to this file after that. A reading found later goes into a separate dated
addendum that says when it was written and whether a part's data had been seen. Form: W1-9's
`stages/w1-9-judgement/readings.md` (in git at `4e86bdb4`), reading PR-W2-21.

**What had been seen when this was written.** The stage reports and notes the brief requires read, with their counts as
reported: W2-4's record; W2-6's brief; W2-7's report with its reviews, fixer's note and verifier (identity's line counts
by sub-population and by what differs, the census only-in counts and the fixer's census erratum, `--checks` row counts
and the answer-35c instance, part C's, D's, F's, I's and J's counts as reported); W2-8's report, fixer's note and
verifier (each control's shown lines); W2-8b's report, fixer's note and verifier (the fifteen (c') rows with their
re-run verdicts, no row outside C4). The listing `w2/listing-r-c-h.md` was read at 22:05Z for its form only: its
header, its section headings, its counts table (section 2), its class H table (section 3, seven rows), the first rows of
its class R tables (sections 4.1 and 4.2: columns and the "message" column's being empty), the first lines and the
file table's heading of its census section 5.1, the first rows of section 6, and sections 7 and 8; no after answer is in
it. The base answers (`notes-j/base/state.txt`, 21:59:06Z) and the names and sizes of the retained folders and files
under `EV/` (no content of a run output). No part has been judged and no reading below was chosen to reach a verdict.

Labels: [S] the session's reading under the owner's direction of 2026-10-18 (J88:80-81), with the alternative not taken;
[cited] a reading already taken or ruled (the plan's PR-W2-n, the README, an owner answer), cited and not re-taken;
[O] owner-reserved. `R0` = `decision-rule-area.md`; R16, R16b, R23, R30 and the files of 2026-12-04, -04b, -04c are the
dated revisions; `CR` = `SCRATCH/sjl-rest/common-rules-1118.md`.

## Readings already ruled or taken, cited (not re-taken)
- The plan's table "Window 1's readings, by whether they hold at window 2" (README, section of 2026-12-04) [cited]: PR-1
  and PR-2 bind; PR-3, PR-4, PR-5, PR-6, PR-14, PR-15 (with the split of archives over 100 MB), PR-16 (PR-W2-16), PR-31
  taken again; PR-35a and PR-35b not carried; answers 35c, 37b and 37c carried by PR-W2-16; answer 38b binds part F;
  answer 39a binds the twins' hashes (PR-W2-14); answers 39c and 39d carried (PR-W2-16); W1-9's A1 to I-check taken again
  here in window 2's form (PR-W2-21).
- The window-2 readings PR-W2-1 to PR-W2-30 and PR-W2-7h (README, section of 2026-12-04) [cited].
- The owner's answers [cited]: 40a to 40c, 43a to 43d, 45a to 45d, 47a to 47d, 49a, 51a to 51c, 52a and 54a (before any
  run of window 2, carried by the window's merge); 55a to 55c (the listing's items; quoted verbatim in S6 below); 56a
  (the session's in-lock actions in W2-7's after lock conform, with the disclosure of 13:41:56Z); 57a (W2-9 judges
  `--checks` at W2-7's after commit on the same-binary rerun, `checks-rerun.txt`; the first run's four NaN-sign rows
  recorded as the known 35c flake); 58a (control B's in-lock reads conform; W2-9 imports B as taken) and 58b (K2's revert
  checks R-3a and R-3b judged as written; the reverted run's "759 checks passed" also covers the slice row the patch
  moved); 61a to 61c (W2-8b's in-lock reads conform; fixer item (iii) accepted; items (i), (ii), (iv), (v) accepted as
  recorded, (iv) moving `c4-rows.txt` into the layout with its hash, (v) keeping the correction list beside the list).
- The session readings (q), (r), (v), (w), (x), (y) and (z) (CR) [cited]: (q) the floor is 8192 MiB plus the archive's
  size; (y) the base-bytes floor stop and its retake conform; (z) `main` moved by the owner's direct push to `c95834e9`,
  which no run read, and this evidence merges as a true merge over it.
- Answers 59a to 60d are SJL-15.5's and the v05-v07 change's, not this bundle's; they are not recorded here.

## V1, how a verdict combines both windows [S] (PR-1, PR-W2-21)
A part of A, B, C, D, F, H, I and J reads "read MET on the retained runs of both windows" only if window 1's reading of
2026-12-03 ("read MET on the retained runs of window 1, limited to them") stands and window 2's retained runs meet the
part's line "of each window"; otherwise "read NOT MET". Part S reads the same over both windows, window 1's half being
its reading of 2026-12-03 ("no difference in B4 or the census"). Parts E and G stand as judged at window 1 alone (R0's
part E and part G populations name window 1 only). *Not taken:* a verdict on window 2's runs alone, which the MET lines'
"of each window" do not allow.

## Part A
- **A1, completeness at window 2** [S]: read from the imported artifacts, as window 1's A1: per form and commit, every
  shard log of the partition present, the run log's exit code 0, 1 or 4, the merged report's retention object
  retainable with whole coverage, one distinct list in the binaries log, and each comparison's count of variants in one
  report only zero; W2-8b's `compare/completeness.txt` is read again by a read-only script of W2-9's over the extracted
  members. *Not taken:* the workflow run's conclusion alone.
- **A2, class ED's "the pinned edition's text"**: not applicable at window 2. Class ED, "like C1, admits nothing at
  window 2" (R23), so no row is read against the edition; window 1's A2 stands for window 1's half. *Not taken:* re-taking
  A2 at window 2, which would have no row to read.
- **A3, a changed verdict's class at window 2** [S]: C4's kinds alone, (a), (b), (c') and (e), each row by its verdicts
  and exhausted dimensions at both commits from the two `--same-form` comparisons and, for (c'), its local re-runs at
  both commits (W2-8b's `cprime-reruns.tsv`, "agree" read as the base re-run's verdict and exhausted dimension equal to
  the after re-run's, as W1-8b's and W2-8b's predeclared files read it); no C1, ED, C2, C3 or C5 at window 2 (R0's part
  A; R23). A row outside C4 is a regression and stops part A for the owner [O]. *Not taken:* classing a row by its file
  name.
- **A4, configuration** [S]: the hosted SDK and images read as configured (PR-4; window 1's A4), from W2-8b's
  `compare/pr4.txt`; each `run.txt`'s tested commit, dispatched ref and clean tree; the workflow and driver blobs at the
  base and after commit equal.

## Part B
- **B1, part B's listing at window 2** [S]: identity's lines for B1, B2, B3 and B5 at window 2 (W2-7's
  `compare/identity-base-after.txt`, read by sub-population), each a regression unless none is reported (no class at
  window 2, R0's part B). *Not taken:* reading window 1's classes into window 2.
- **B2, "the decoded difference"**: not applicable to a verdict at window 2. B1, B2, B3 and B5 admit no class there
  (R0's part B, "admitted difference classes, window 2: none in B1, B2, B3 and B5"), so no line needs its class's move
  decoded; if any line differs, it is decoded with window 1's reading aid as data for the owner only. Window 1's B2 stands
  for window 1's half. *Not taken:* decoding every window-2 line as if a class could admit it.
- **B3, a line whose decode does not show its class's move**: not applicable at window 2, for the same reason; any
  differing line of B1, B2, B3 or B5 is a regression and goes to the owner [O]. *Not taken:* carrying window 1's hand
  examination into window 2.
- **B4**: read under part S at window 2 (R0's part B: "at window 2 they are part S's"), not here.
- **B5, arms** [S]: the base report as control and the after as candidate, as identity ran (W2-7); identity's exit 1 is
  its answer and was not rerun (answer 37b; reading PR-W2-16). Completeness from identity's own header lines (rows per
  side, incomplete rows, the manifest's digest at both commits) and each run's exit.
- **B-control** [cited]: PR-W2-13: part B's control taken again on the window-2 base report (`controls/b/`), "reported as
  stated" when the comparison reports three differences, every one unclassified; window 1's control stands for window
  1's half.

## Part S
- **S1, part S read whole** [S]: at window 2, identity's B4 lines (W2-7's identity output, checked against the two run-1
  reports by a script of W2-9's), both census pairs (`census-inputs.txt`, `census-test.txt` at both commits, byte for
  byte), the `SliceSourcePrograms` rows (S4) and the control (`controls/s/`); at window 1, B4 and the census as read on
  2026-12-03 (no difference). The completeness line is read from identity's header, both census outputs' presence and
  the runs' exits.
- **S2, class R's after list** [S]: "the library's first refusal (row EE2) under the library's row for the check its
  listing names" read as: the after list has exactly one entry, whose code and place (line, column) equal the library's
  refusal the listing names for that input or program (its column "library's refusal", from the base's own B1-B3 report
  for the same input and goal, or commit 0's code-to-row map), the code being one the listing's "library's row" column
  maps; its message is read as the library's when it is the message the after report gives for that entry, since no
  base report carries the library's message for B1 to B3 (the listing's message column is empty) and the comparison has
  no second source for it. *Not taken:* accepting any single library refusal regardless of the code and place the
  listing names; or requiring a message equality against a source no report holds, which would leave every class R row
  unreadable.
- **S2a, class H's after answer** [S]: row SL4's "the library's answer to that defect (it refuses each)" read as: the
  input refused at the after commit with one diagnostic equal, in code and place, to the paired wide row's first
  refusal the listing's class H table gives for it (section 3), its binding table and artifact unchanged where accepted
  at both commits. The two inputs answer 55a moves (T041590, T041591) are judged in class R, not H (S6). *Not taken:* any
  library refusal at the defect's line.
- **S3, one list of record** [S]: part S is read against the 2026-12-04c file's list alone
  (`decision-rule-area-revised-2026-12-04c-admitted.tsv.gz`), which "is the list of record" and holds every row of the
  2026-12-04b list, each byte for byte but T051350's, with two rows appended; where they differ "this file's row is the
  one of record" (`decision-rule-area-revised-2026-12-04c.md:178-196`). The 2026-12-04b list likewise superseded the
  2026-12-04 list's rows (`decision-rule-area-revised-2026-12-04b.md:200-216`). The earlier two lists are superseded where
  04b and 04c say so and are read for no row. Each row is attributed to line W2, W2b or W2c by its admitted-by column
  (`2026-12-04` and `2026-12-04 (45d)` to W2; `2026-12-04b (45a)` and `2026-12-04b (corrected)` to W2b;
  `2026-12-04c (47a)` and `2026-12-04c (47c)` to W2c). A row admits only where its answer at the window-2 base is the
  list's base answer and its after answer the list's after answer (04c:206-209): for a B4 input or a program, its
  outcome, ordered diagnostics and messages as the list's columns give them; for a census line, the line; for a census
  file, its construct counts; for the `--checks` row, its row as answer 43d revises it; for the two 47c programs, beside
  that answer, `IsStrict` moving from true to false and nothing more. W2-6b's re-check of the list against the base's
  reports (the listing's section 7) is cited. A difference is admitted when a class (H, R, C) or a row of the list of
  record admits it; either suffices (the MET line of 2026-12-04: "in class H, R or C ... or a row of line W2's list, and
  of its class or row"). *Not taken:* reading each dated file against its own list, which applies superseded rows
  (T051350's 04b row carries 45a's prediction, which 47a found wrong).
- **S4, the population's rows** [S]: `SliceSourcePrograms`' rows ("SourceFrontEndChecks' rows over SliceSourcePrograms'
  Accepted, Refused and RefusedModules lists", R16) from `w2/base/checks.txt` and `w2/after/checks-rerun.txt` (answer
  57a), paired by row name, the row name read as the row's text before its first colon where a row prints counts after
  it; each program's pinned outcome, code, message and place read from its B4 row (the V inputs, provenance
  `js-1:refused:...`), compared as S1 compares any B4 input; the template row as revised under answer 43d (a row of the
  list of record, read as the list's after row); the tokenizer row not judged (answer 40c). A row "not run on this machine
  and claimed by nothing" (skipped) is not a failure, as window 1's H1 read it. *Not taken:* pairing rows by their whole
  printed text, under which any count a row prints would unpair it.
- **S5, the listing's "not in a class" entries**: cited, not taken: the owner's answer 55b ("Leave them 'not in a class'
  as the hashed script wrote them. W2-9 judges each move: rows of 12-04c admit most; any other move is read as a
  regression and brought to you."). An entry whose answer does not move is no difference.
- **S6, the dated note's items 1 and 3**: cited, not taken. Answer 55a, quoted verbatim from CR: Chosen: "Class R, per
  the header (Recommended)" - "Follow the script's stated intent: both are class R (base code 2005, row SL2, the
  library's refusal 2005:49:1). Counts become H 5, R 1,551. The guard mismatch is recorded. T040033 and T041519 stay
  class H as listed." Answer 55c, quoted verbatim from CR: Chosen: "Per pool; 54a covers ConstructOutsideManifest
  (Recommended)" - "A census line's move is admitted when every file moving it is in that census's pool.
  ConstructOutsideManifest lines moving because the library's refusal comes first are admitted by kind under 54a.
  Anything else is a regression brought to you."
- **S7, which files move a census line** [S]: no run gives a per-file census at either commit (the listing's section 7:
  "no per-file census in the base's reports"), so "every file moving it" is read from the B4 reports of the files that
  census reads: a file can move a census line only if its B4 answer under its census goal moves between the window-2
  base and after run-1 reports, or the list of record holds it as a census file; a moved census line of class C's kinds
  is admitted under answer 55c when every such file of that census is in that census's pool (the listing's file table),
  or the line itself is a row of the list of record with the base and after lines it gives; a `ConstructOutsideManifest`
  line is admitted by kind under 54a. A file outside the pool that moves, and a moved line of no class C kind and no row,
  is a regression brought to the owner [O]. This reading cannot see a file whose census contribution moves while its B4
  answer does not; that limit is named for the owner. *Not taken:* attributing a line's move file by file, which needs a
  per-file census no run took; or admitting every class C line without reading which files moved.
- **S-control** [S]: part S's control "reported as three differences" read from `controls/s/`: the B4 comparison's two
  differences (a binding table and a message) and the census comparison's one differing line, three in all, as W2-8's
  predeclared S-1 to S-8 read them.

## Part C
- **C1, controls and rows** [S]: K1 window 1's (stands for window 1's half), K2 window 2's (`controls/k2/`, PR-W2-17:
  shown by run 1 against run 2 or run 3's two compilations differing and part S's comparison reporting a binding-table
  difference; the revert checked by binaries equal to W2-7's arm A list and part C's two rows passing, as 58b rules).
  The two rows ("the wide lowering is deterministic", "the wide lowering declares lexical names in source order") read at
  both window-2 commits from `w2/base/checks.txt` and `w2/after/checks-rerun.txt` (answer 57a).
- **C2, "one hash, and at window 2 one binding table, in all four compilations"** [S]: at window 2 the population is
  "every input part S's after run accepted in B4": every B4 row accepted in W2-7's run 1, its SHA-256, length and binding
  table compared across run 1, run 2 and run 3's two compilations, read from the three run reports by a script of
  W2-9's (W2-7 wrote no extract inside the run); W2-7's `compare/determinism-runs-1-2-3.tsv` (B1 and B3, run 1 the
  population) read beside it as data. *Not taken:* the determinism tool's B1/B3 output alone, which does not hold B4.

## Part D
- **D1** [S]: every test of the named rules from W2-7's architecture-test run (`w2/after/rules/`: the test summary, the
  failed-tests list and the results), every test passing, the named rules among them; the base's run read, not judged.
- **D2** [S]: the deletion list as JSD-0088 gives it at window 2, with its dated addition of 2026-12-04 and answer 52a
  (`VisitStatement` by member), read by git reads of `rules.register.json`, `retired-members.json` and the I5 test at
  the after commit against `git diff --name-status 2e41affb 4e86bdb4`; I5's register paragraph for window 2 read for the
  members named by kind. The controls (`controls/d1/`, `controls/d2/`): each refused by I5 with the predeclared message
  (PR-W2-19). The empty rule-message folders of D1 and D2 come from the tool (W2-8's verifier), and git stores no empty
  folder.

## Part F
- **F1** [cited/S]: each session under its own control (answer 38b): window 1's control on the wide session, window 2's
  on the slice sessions (`controls/f/`, PR-W2-18), the wide session under it data; part F's configuration as reading
  PR-W2-27 reads it (the slice sessions run through `SliceSourceCompiler.Compile`). "No session of either after commit
  reports a finding" read from `w2/after/fuzz/` (each session's log, stderr and exit, and `fuzz-findings.txt`); the base's
  read, not judged.

## Part G and part E
- **E1, G1** [cited]: parts E and G stand as judged at window 1; no run at window 2 (R0:217-218, :245-247).
- **T1, the twins' hashes** [cited/S] (answer 39a, PR-W2-14): a record at both commits (`w2/base/twins/twin-hashes.tsv`,
  `w2/after/twins/twin-hashes.tsv`), compared by (SHA-256, length) per condition line; no verdict reads them; window 1's
  listing clause stays unread. A twin whose hash moves is information for the owner, asked before part G's note is
  written [O].

## Part H
- **H1** [S]: the six suites' rows as the window-2 base holds them (`w2/base/checks.txt`), paired by name with the after
  commit's (`w2/after/checks-rerun.txt`, answer 57a), the name read as in S4; a row "not run on this machine and claimed
  by nothing" is not a failure, as window 1 read it; a row the window's merge revises or deletes is read from `git diff
  2e41affb 4e86bdb4` over the six suites' sources (the `BinderChecks` comment edits and the four `BinderChecks` rows on
  modules from `""`, which keep their pins under answer 40b).
- **H2** [S]: the test262 files of the named directories read from part A's comparisons (R0's part H): their changed
  variants must be in part A's classes.

## Part I
- **I1** [S]: "every JavaScript root this machine can publish" read as the roots W2-7 published
  (`w2/after/publication/identity.txt`), Android under EX-126 (JSD-0088's decision D-roots); rule I3 read from the
  closures listed; the I7 union record `admitted-packages.json` beside the closures (answer 39c; PR-W2-16), written in
  the run.

## Part J
- **J1** [S]: against the MET line on the retained runs of window 2 (`measurement/w2/`): every lane's condition, every
  effective-configuration line, D <= N per workload; no window-2 exception (a workload whose artifact moves fails its
  condition, R30's exception naming window 1 only); no speed claim (PR-14).

## The import (each [S])
- **I-layout**: as `w2/drafts/w2-9-skeleton/layout.md` sections 2 to 4, moved with `mv` within the filesystem after each
  folder's hash lists verify in scratch, and verified again in place, each move in `w2/after/judgement/import/moves.tsv`:
  `EV/base` to `w2/base/`; `EV/base-bytes` to `w2/base/bytes-run/`; `EV/after` to `w2/after/`; `EV/measurement` to
  `measurement/w2/` (part J's run wrote its own folder, so it is moved whole, not copied); `EV/controls/<c>` to
  `w2/controls/<c>/` (b, s, k2, d1, d2, f, W2-8's names); `EV/hosted-import/w2/base/hosted` and `.../after/hosted` to
  `w2/base/hosted/` and `w2/after/hosted/`; `EV/hosted-import/w2/compare` to `w2/after/parta-comparisons/`;
  `EV/part-a-local` to `w2/after/parta-rerun/`; the stopped base-bytes attempt `EV/base-bytes-stop1` to
  `w2/first-takings/base-bytes-stop1/`, records only, as answer 37a kept window 1's first takings; the stage notes to
  `w2/stages/`: `EV/notes` (W2-6, W2-6b and W2-7 share it, and its lists read from it whole) to `w2/stages/w2-6-w2-7/`,
  `EV/listing` and `EV/listing-in` to `w2/stages/w2-6b-listing/`, `EV/notes-c` to `w2/stages/w2-8-controls/`,
  `EV/notes-a` to `w2/stages/w2-8b-part-a/` with `EV/hosted-dl` beside it as `hosted-dl/`, and W2-9's own readings and
  notes to `w2/stages/w2-9-judgement/`; the verifiers' own re-runs (`notes/verify-w26`, `notes/verify-w27`,
  `notes-c/verify-c`, `notes-a/verify-w28b`) stay in scratch, and a stage list that names one of their files is
  recorded as such. W2-9's reads go to `w2/after/judgement/`. W2-8b took the per-side `imported.txt`, so the hosted
  folders each carry their own `imported.txt`, naming that folder's files alone; window 1's combined three-copy form is
  not taken. `c4-rows.txt` moves with `notes-a` and is cited there with its SHA-256 `7ccbb17b...` (answer 61c (iv)); the
  stale entry of `notes-a/hashes-post.sha256` stays, `hashes-post-corrections.sha256` beside it (61c (v)). *Not taken:*
  merging into window 1's folders; copying instead of moving; splitting `EV/notes` by stage, which would break its
  lists' paths.
- **The walk of `hashcheck-2.py`'s form and `measurement/w2/`** (read 2026-12-07 at about 22:03Z from
  `git show 4e86bdb4:docs/evidence/sjl-15-001/after/judgement/scripts/hashcheck-2.py.txt`, outside any lock): the walk
  finds every file named `hashes.txt` under the bundle and checks each list's entries from the list's own folder, and
  counts no file a list does not name. So window 1's `measurement/hashes.txt` keeps naming window 1's files alone, and
  `measurement/w2/`'s files are reached only through `measurement/w2/`'s own lists; a walk of that form needs no
  exclusion to leave `measurement/w2/` to its own list. Its `OTHER` and `KNOWN_STATUS` tables name window 1's lists
  only; W2-9's own check (`w2/after/judgement/scripts/`) adds window 2's lists and their recorded exceptions, and does
  not read the "files in the folder" count of window 1's final-check script as a coverage check.
- **I-split**: archives over 100 MB split byte-exact as PR-15 and RN-ledger L8 say (`split -b 45M -d -a 2`, beside
  `<name>.split.txt` and `<name>.parts.sha256`, verified by reassembly before committing). At the sizes read at 22:0xZ no
  file under the folders to import is over 45 MB, so none is split; every file over 50 MB would be reported, and
  committed whole at or under 100 MB. *Not taken:* splitting at 50 MB; re-packing per sub-population.
- **I-blobs**: every imported file checked after `git add` to be stored byte for byte (`git hash-object` of the file
  against the index entry). *Not taken:* trusting `.gitattributes`' normalisation.
- **I-check, the final check** (PR-W2-16; answer 39d's form as the primary path): one locked run (`run.sh`, lock
  `/dev/shm/s2-gate.lock`), nothing else on the machine; the solution built Release with `--disable-build-servers` from
  a dev-form archive of the evidence head (the tree without `docs/evidence/`, with `docs/evidence/sjl-13-001/inputs/`)
  plus the `docs/evidence/` files the architecture tests read, read from their sources at the after commit as: every
  bundle's top-level files (each `docs/evidence/<bundle>/README.md`, which rule H3 reads, and the logs whose figures the
  review-record rules read) and the current milestone's bundle (`docs/evidence/vm-6/`, from `rules.register.json`'s
  `milestone`) whole; the architecture tests and the contract tests run; every hash list of the bundle checked by
  streaming its blobs from git (`git cat-file --batch`), not by extracting them, with window 1's recorded exceptions as
  `hashcheck-2.py` names them and window 2's as `hash-lists.txt` records them; `manifest.json` matched against the tree;
  each split archive (window 1's) reassembled as a stream of its parts' blobs to its digest. *Not taken:* a whole
  archive of the evidence head (about 2.5 GiB plus window 2's evidence), which with the floor does not fit beside the
  worktree; and the dev form without the bundle READMEs, which reading (x) found leaves rule H3 reading none.
  **Its disk arithmetic, written before the run:** free at 21:59Z 10973 MiB; window 2's import adds its blobs to git's
  object store, about 600 MiB (the folders to import, less the verifiers' re-runs; mostly gzip, which git does not
  shrink), so about 10350 MiB free before the check; the dev-form tree about 176 MiB (W2-8's `archive-d1.txt`) plus the
  bundles' top-level files about 65 MiB plus `vm-6` under 1 MiB, about 245 MiB; the floor before the archive 8192 MiB
  plus the archive's size, about 8440 MiB (reading (q)); the build and tests about 700 MiB (W2-7's after run fell 670 MiB
  below its post-archive free over its build, tests and one publish at a time); a projected low near 9400 MiB, above the
  floor and above 6144 MiB. If free space before the archive is below 8192 plus the archive's size, the run stops and
  reports; nothing is removed from the worktree for it.
