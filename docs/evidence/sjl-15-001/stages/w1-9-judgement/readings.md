# W1-9 (bundle sjl-15-001, window 1): the readings taken before any part is judged

Written 2026-12-03 from 08:13Z, before any part of the rule is judged and before W1-9 reads any part's retained output
for its judgement. Hashed into `readings.sha256` beside this file when written; nothing is added to this file after
that. A reading found later goes into a separate dated file that says when it was written and whether a part's data had
been seen.

**What had been seen when this was written.** The reports and notes of the stages that took the runs (W1-6/W1-7 first
takings, W1-6R/W1-7R, W1-8, W1-8b, with their counts as reported, e.g. part A's five unclassified rows and seven (c')
rows and identity's 57,659 lines), as the brief requires them read; the header lines of W1-7R's identity output and the
rehearsal's classifier summary (its class counts over the same lines), read at about 08:10Z while choosing the tools;
the base answers (`base/`, headchecks at 7661ae1e: build 0 warnings, architecture 393/393 and contract 473/473 pass,
pin-13's hashes verify). No part has been judged and no reading below was chosen to reach a verdict.

Labels: [S] the session's reading under the owner's direction of 2026-10-18 (J88:80-81), with the alternative not taken;
[cited] a reading already taken (plan PR-n, README, an owner answer), cited and not re-taken; [O] owner-reserved.

## Readings already ruled or taken, cited (not re-taken)
- PR-1 [cited]: parts A, B, C, D, F, H, I and J are read "MET on the retained runs of window 1, limited to them" or
  "read NOT MET"; each part's verdict waits for window 2's runs. Parts E and G are judged at window 1 alone (R0:217-218,
  :245-247: their populations and configurations name window 1 only).
- PR-2 [cited]: part S at window 1 is read on B4 and the census only; its control ("a copy of the window-2 base report")
  and its `SliceSourcePrograms` rows wait for window 2.
- PR-14 [cited]: part J's lane is not controlled: read, no speed claim.
- PR-3, PR-5, PR-31 [cited]: the machine, the clean checkout, one run one lock; with answers 37a (the retakes are the
  judged W1-6/W1-7; differences between takings are lines no part judges), 37b (identity's by-design exit 1 is its
  answer, not a 35c failure), 37c (the df sampler and harness writes conform to R0:80-81).
- Answers 38a-38d [cited]: the controls stand on their first runs (B, D; B's overwritten TSV recorded); part F's
  "each session ... under its control" is the wide session under the window-1 control, the slice sessions' window-1
  results data; part E's "opposite answer" is met by `--mutate`; K1's revert is checked by the binaries equal to arm A's
  list and the row passing, part B's comparison not re-run.
- Answers 35a-35d, 36a, 36b [cited]: PR-35a (count rows moving with a decoded class P fact are class P); 35b's list;
  35c binds the runs; 35d a records note here; 36a admits the `export {x} from ""` move by the owner's answer (no
  corpus, census, vector or test262 input has the shape); 36b's two leftovers go to SJL-15.4.
- README readings PR-12, PR-12a, PR-27a, PR-MR2a, PR-NE1 and the row pairing of the revised `--checks` rows (README
  note of 2026-11-30 after review) [cited]; W1-8b's predeclared readings (notes-a/predeclared.md, f62e16e2...) [cited]:
  one re-run per commit per (c') row, "agree" = base re-run's verdict and exhausted dimension equal to the after
  re-run's.

## Part A
- A1 [S] Completeness is read from the imported artifacts by a read-only script (no run): per form and commit, every
  shard log of the partition present, the run log's exit code 0, 1 or 4, the merged report's retention object
  retainable, one distinct list in the binaries log, and each comparison's variants-in-one-report count zero (sjl-13-001
  part A's completeness, as R0:126 takes it). Not taken: reading completeness from the workflow's run conclusion alone.
- A2 [S] Class ED's listing for a pass-to-fail move ("the assertion the variant makes and the pinned edition's text it
  contradicts") quotes the test file's assertion at the pinned suite and the archived edition the profile pins
  (`src/Broiler.VM.Profile.JavaScript/docs/specification/`, the "pinned edition" R30c names), by line. Not taken: quoting
  the edition from outside the repository.
- A3 [S] Class C1's "for the reason of ... the dynamic function's goals (H18)" and ED (ii)'s "because that alias decision
  gives the pinned edition's answer" are read from W1-8b's data: each row's verdict and first diagnostic or error at both
  commits in both forms, and the change in `git diff 61a9c37f 7661ae1e` that moves it. A row whose move no such change
  explains is unclassified. Not taken: classing by the file's name or directory alone.
- A4 [S] The hosted SDK and images are read as configured (PR-4, as sjl-13-002's reading 3).

## Part B
- B1 [S] The listing is made from W1-7R's identity output (`after/compare/identity-base-after.txt`), each line given its
  class and row by the bundle's own by-row lists read at the after commit (the rule's revisions' tables, the README's
  predeclared list and notes, JSD-0088's cut-over tables) and, for class P, by the function-facts attribution the
  development checks used (the scratch instrumentation's per-compilation facts, retained as a reading aid with its
  hash): row (FF3, FF4, FF5), direction and kind, and the function's place.
- B2 [S] "The decoded difference (the instructions and records that move)" (R0:148; R23's row AB1 "as class P's are";
  R30's NE1 and MR2) is given for every artifact line by a reading aid that decodes both commits' retained bytes per
  code unit (sections, each unit's row fields, its instruction sequence) and lists the units whose row or instructions
  differ, with the opcodes gained and lost or "operands only". The aid is built behind the gate from a git archive of the
  after commit's format assembly; it decides nothing. Not taken: the facts attribution alone, which names no instruction,
  and would read the rule's words narrower (that would be [O]).
- B3 [S] A line the attribution gives a class but whose decode shows no unit difference, or whose decode shows no
  difference of the kind its class names (e.g. a byte-only AB1 line with no `arguments` alias change), is examined by
  hand and, if still unexplained, is a difference in no class: [O], stop before writing part B's verdict.
- B4 [cited] PR-MR2a: a length byte moving only because MR2's flags field shrank is part of MR2's byte-only move.
- B5 [S] The base report as control and the after as candidate, as identity ran (W1-7R). The determinism of the two
  identity runs (rc 1, rerun byte-identical) is 37b's.

## Part S (window 1)
- S1 [S] At window 1 part S reads identity's B4 lines (none admitted) and the two census pairs byte for byte; the
  `--checks` rows over `SliceSourcePrograms` "as the window-2 base holds them" are not read now (PR-2).

## Part C
- C1 [S] At window 1 the controls are K1 alone; K2 is window 2's (PR-1). The two rows ("the wide lowering is
  deterministic", "... declares lexical names in source order") are read at both window-1 commits from W1-6R's and
  W1-7R's `checks.txt`.
- C2 [S] "Every accepted input gives one hash in all four compilations" is read from W1-7R's
  `compare/determinism-runs-1-2-3.tsv` (the bundle's tool over runs 1-3, run 1 as population, B1 and B3).

## Part D
- D1 [S] "Every test of the rules named passes" is read from W1-7R's Architecture test run (all tests passing, the named
  rules among them); the base's run is read, not judged.
- D2 [S] The deletion list I5 must register is JSD-0088's window-1 deletion list (section "The deletion lists (X6)")
  with the cut-over record's deletions; read by git reads of `rules.register.json` and `I5RetiredDuplicatesRuleTests.cs`
  at the after commit against the files `git diff --name-status 61a9c37f 7661ae1e` deletes from the compiler assembly.
- D3 [cited] D's control: `JsBinder` with `AdmitsAnnexB`, refused (38a; controls/d with correction.txt); the window-2
  controls wait.

## Part E
- E1 [S] A vector whose runner verdict after is "match (divergence no longer holds)" and "classified-divergence" at the
  base is class C1's "classified-divergence at the base and match after", listed with its row; its divergence line is
  retired by the next corpus revision (R0:221). Not taken: reading that verdict as other than match (part E would then
  read NOT MET on the very move R0:221 provides for).

## Part F
- F1 [cited] 38b. "No session of either after commit reports a finding" is read at window 1's after commit only (PR-1).

## Part G
- G1 [S] Each twin's verdict at each ceiling tried, both forms, from `base/fuel-parity.log` (the bisect) and
  `after/fuel-parity.log`, and "completes with the base's answer" from the twins' answers where retained. A twin whose
  artifact moves is listed by its class (PR-27a for NE1/MR2; class P listed). Not taken: reading the A/A hash
  comparison into part G for class P's twins (PR-27a's alternative).

## Part H
- H1 [S] Rows are paired base name to after name by the README's list (note of 2026-11-30 after review); rows the
  branch added are outside the population (rows "as the base of each window holds them"); a row "not run on this
  machine and claimed by nothing" is read as not failing, as sjl-13-002's part C read the same.
- H2 [S] The test262 files of the named directories are read from part A's comparison (R0:256): their changed variants
  must be in part A's classes.

## Part I
- I1 [S] "Every JavaScript root this machine can publish" (JSD-0088 D-roots): the roots W1-7R published (identity.txt),
  Android under EX-126; "rule I3 holds on each Native AOT image's closure" read from the closures listed, a compiler-free
  root carrying no frontend assembly.

## Part J
- J1 [S] Part J is read against its MET line on the retained runs of window 1 (conditions, effective configuration,
  D <= N), and a reading of D > N says nothing about speed (PR-14). A workload moving by class P is compared against the
  after arm's own hash (R0:290; reading (h) for declarations.js).

## The import (each [S])
- I-layout: `B/base/` = W1-6R's `ev/base` whole (its `bytes-run/` the base-bytes run); `B/after/` = W1-7R's `ev/after`
  whole, part J's outputs where the run wrote them; `B/measurement/` = a copy of part J's outputs (R0:289 names
  `sjl-15-001/measurement/`), with its own hash list; `B/base/hosted/`, `B/after/hosted/` = W1-5's zips, `run.json`,
  extracted members and `imported.txt`; `B/after/parta-comparisons/` = the import's comparisons and PR-4 record;
  `B/after/parta-rerun/` = W1-8b's re-runs and data; `B/controls/` = W1-8's controls; `B/first-takings/` = the first
  takings whole (recommended; git stores identical blobs once); `B/stages/` = each stage's notes, scripts and
  predeclared files, the verifiers' re-runs (`verify-*`) left in scratch; `B/after/judgement/` = W1-9's own reads.
  Not taken: moving part J's files out of `after/` (its hash lists would then fail by path); only hash lists and the
  retake-vs-first table for the first takings.
- I-split: each bytes archive over 45 MB is split byte-exact with `split -b 45M -d` into `<name>.part-NN`, the whole
  archive's sha256, each part's and the reassembly line `cat <name>.part-* | sha256sum` recorded in `split.txt` beside
  them, checked before the commit. The archive itself is not committed; hash lists naming it are its recorded
  exception, checked by reassembly. Not taken: re-packing per sub-population, which changes the bytes the runs recorded.
- I-blobs: every imported file is checked after `git add` to be stored byte for byte (the blob's sha256 equal to the
  scratch file's), since the repository's `.gitattributes` normalises text line endings.
- I-check: the final head's build check uses a git archive of the whole tree if free disk meets 8192 MiB plus the
  tree; otherwise the archive leaves out the split parts alone (no build or test reads them), said so. Not taken:
  waiting for disk no stage may free.
