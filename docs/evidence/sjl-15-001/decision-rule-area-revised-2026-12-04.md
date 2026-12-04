<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle SJL-15-001's area rule, revised on 2026-12-04 by the owner's answers of 2026-12-03 to Q-W2-3 and its companions: part S admits by row, at window 2, what window 2's chosen code cannot give back

**Written:** 2026-12-04, before any run of window 2. It is filed on the branch `vm-w2-2026-12-04`, made from the default
branch at `2e41affb` (Broiler-Platform/Broiler.VM#242), the branch whose merge is to be window 2's after commit, in its
records commit before any of its code, and so before that merge and before window 2's base or after commit exists.
**It was written after window 1's runs of part S were seen**: every part of this rule was run at window 1, part S
among them, and its reading is in this bundle's README (section of 2026-12-03, "Part S, at window 1"). **It was also
written after two scratch measurements of window 2's slice path were seen.** The first is the scratch spike W2-1a, a
draft of window 2's slice static semantics and census over the shared tree and model on the scratch branch
`spike-w2-1a` (head `d6ac95d0de3c66314d1617b1a68b4c8271061cea`, never pushed), measured on 2026-12-03 under several
code options against window 1's after-run reports, which a reduced run at `2e41affb` reproduced byte for byte
(sub-population B4, both census outputs and every `--checks` verdict). The second is this stage's own measurement of
the code set the owner's answer 43b chose: one gated scratch run on 2026-12-04, from 07:22:05Z to 07:31:11Z, of an
archive of the same spike head with only the options "anchors", "dynamic" and "checks-loops" switched on, compared
against the same reference. Both were taken in scratch only, outside this bundle; none is a run of this rule, and each
decides nothing ("No run is taken before the base it names exists. A run at any other commit ... is not a run of this
rule and decides nothing."). No run of any part of this rule for window 2 has been taken. The rule's section
"Revisions" makes a revision filed after "any run it judges has been seen" weaker evidence. No run of window 2 exists;
window 1's runs of the part this file revises, and the two measurements above, were seen before it was written.
**Whether its decision is weaker evidence is left to the owner.** This file states when it was written so that its
reader can weigh it.

**Edited on 2026-12-04, before any run of window 2.** This file was first filed in the branch's records commit
`a1287638`, with a list of 32,733 rows. A review of that commit, on the same day, found rows of the list whose cause the
owner's question of answer 43a did not name. In a later records commit of the same day, before any run of window 2 and
before any of window 2's code beyond its first two commits (which move nothing), those 85 rows were taken off the list
and this file's text was changed to match; they are named in the section "What this file does not list" below. No row
was added, and no row kept changed, but for the wording of one cause ("came", below). The rows taken off are not
admitted by this file and stay regressions, as anything the list does not hold does; whether any of them is admitted is
left to the owner.

This file adds to the seven earlier revisions, which stand as written and are not edited:
[`decision-rule-area-revised-2026-11-16.md`](decision-rule-area-revised-2026-11-16.md) at blob
`6fac0ec7d68b647b94b36415b4b6ee3df8547952`,
[`decision-rule-area-revised-2026-11-16b.md`](decision-rule-area-revised-2026-11-16b.md) at blob
`b8da705a25a7226aecb4bd4063c61ceea293b303` ("the revision of 2026-11-16b" below, which gives part S its classes H, R and
C), [`decision-rule-area-revised-2026-11-23.md`](decision-rule-area-revised-2026-11-23.md) at blob
`28a1b22a4b6b406bfa7b3b5d0474d0482cb36425`,
[`decision-rule-area-revised-2026-11-28.md`](decision-rule-area-revised-2026-11-28.md) at blob
`220c055e31a50451f03d08cabe4b200e5d6c1c43`,
[`decision-rule-area-revised-2026-11-30.md`](decision-rule-area-revised-2026-11-30.md) at blob
`4bcdd4c4187535cc8286ab95961f129f5a772407`,
[`decision-rule-area-revised-2026-11-30b.md`](decision-rule-area-revised-2026-11-30b.md) at blob
`7a35664a2a26bb0c8e63ad581fc7022ebe2a3355` and
[`decision-rule-area-revised-2026-11-30c.md`](decision-rule-area-revised-2026-11-30c.md) at blob
`7bf0fca08b9d4bd4032d3e467454b07b39005784`. It revises [`decision-rule-area.md`](decision-rule-area.md) as that file's
section "Revisions" requires: it is a new dated file, it says when it was written, it quotes that file whole at its end,
and that file is not edited. Its companion list,
[`decision-rule-area-revised-2026-12-04-admitted.tsv.gz`](decision-rule-area-revised-2026-12-04-admitted.tsv.gz), is
part of this file: its bytes have the SHA-256
`462e18a6ae92118db52b42f1d9a9a434281a48deef56fddf83fd1f3d489237dd`, and its content, uncompressed, the SHA-256
`ad09809e9b73bdeb7ce876ab85c81a6328bb1d10b8888e12b9e991cf066d6120`; a list whose bytes differ is not this file's list.

**The rule commit, as the rule names it, stays the commit that carries all five files, `8b4e7d62`.** As the revisions of
2026-11-30 read, the tools commit exists, and its first condition reads "it descends from the rule commit;", so a rule
commit named after it would fail that condition and void every part ("A part whose base was taken at any other commit,
or whose commits fail those conditions, is void and is not judged."). The section "The commits" is otherwise unchanged:
the tools commit, the pin commit, each window's after commit and base, and their conditions read as the rule and its
revisions give them. **This file binds because it is filed in this directory on the branch whose merge is window 2's
after commit, which every run of window 2 descends from, before any run of window 2.** It is not one of the five files,
and the rule's conditions name no commit that carries it. In this file, "this revision" is this file and "the list" is
its companion list.
**Owner:** the JavaScript profile owner, with the core architecture owner, as for the rule this file revises.
**Reviewer:** none; one person holds every role (EX-30), and this revision does not claim that anyone independent has
read it.

**Whose choice it is.** Each change below is the owner's own answer of 2026-12-03, given in chat after the scratch spike
W2-1a had been seen and before any window-2 code or run, to a question the session put; none is taken under the owner's
direction of 2026-10-18, and so none is a JSD-0088 decision entry. JSD-0088's section "SJL-15.4's cut-over record,
window 2" quotes the same answers. The answers, quoted verbatim, each with the question asked, the option chosen and its
text, and the options not taken:

- **Answer 43a (Q-W2-3).** Q: "Q-W2-3 (window 2): the trial build shows code cannot bring every refusal list back
  unchanged. With the code options I recommend below, about 29,400 B4 inputs move outside classes H, R and C. The main
  causes are: about 20,000 where RS3/RS4 now read the shared model's scope resolution (the old slice analysis refused
  parameters, catch bindings and locals the model binds); 8,735 from the 2205 assignment-target check that JSD-0088
  deletes; about 200 old tokenizer refusals the library accepts; about 90 await/yield used as names; about 80 library
  refusals with no tree. Also outside: 4 SliceSourcePrograms programs (pins 2402, 2403, 2105, 2218), about 76 census
  lines and one --checks row. R16b reads every one as a regression. This was measured after window 1's part S runs were
  seen, before any window-2 run. How should window 2 treat them?" Chosen: "Admit by row (Recommended)" - "Before any
  window-2 run, a dated rule file on the window-2 branch (rule commit kept at 8b4e7d62) lists every input with the
  base's list, the after list and the cause. It is checked again against the window-2 base run's reports, and anything
  not listed stays a regression. The file says it was written after window 1's part S runs and the trial build were
  seen." Not taken: "Hold for a redesign"; "Accepted regression".
- **Answer 43b (window 2's code set).** Q: "Window 2's code options: some trial-build options shrink Q-W2-3's list by
  making the new slice path imitate the old one. 'kinds' refuses names the old analysis never bound (parameters, catch
  bindings, functions). 'names' reads await/yield as the old parser did. 'html' turns off HTML-like comments on the
  slice entry. 'regex' skips the regular-expression validator on it. 'proposals' turns on import defer/source. Keeping
  the 2205 and 2201/2202 checks would need JSD-0088's deletion list changed. Which may window 2's product code take?"
  Chosen: "Faithful only (Recommended)" - "Only token-anchored placement, RS3 following a Dynamic resolution's fallback
  to Global, and 2207/2208 (not on JSD-0088's deletion list). About 29,400 listed under Q-W2-3 (anchors alone measured
  29,468; the exact count comes at W2-1's comparison)." Not taken: "Add the imitations"; "All, J88 list revised".
- **Answer 43c (R16b:51's third limb).** Q: "R16b:51's third limb: 3,370 moved B4 lists consist only of the manifest's
  admission codes (3,249 are 2104 with 2204/2206; 121 are all 2104, which W2-0 counted as 122). Read by the letter, they
  are class R wherever the after list is the library's first refusal. How should they be read?" Chosen: "Read with
  R16b:113-116 (Recommended)" - "An admission-only list is the manifest's admission at any length, not class R. These
  3,370 go on Q-W2-3's list with the rest." Not taken: "Read by the letter".
- **Answer 43d (the template --checks row).** Q: "The --checks row 'the slice front end scans a template nested 100,000
  deep to its end' fails in every trial set. The library's nesting limit refuses first (2103 at 1:198) and gives no
  tree, so the manifest's template refusal (2104 at 1:9) never comes. How should window 2 treat this row?" Chosen:
  "Revise the row, listed (Recommended)" - "The row's expected answer becomes the library's nesting refusal, recorded in
  Q-W2-3's dated file and as a revised check with its diff." Not taken: "Hold for a library change".

("R16b:51" and "R16b:113-116" in the questions are lines 51 and 113 to 116 of the revision of 2026-11-16b: its class R
line, and its "Choices" paragraph on class R, which leaves `ConstructOutsideManifest` out of class R as "the manifest's
admission, which the slice path keeps".)

## What was seen, and where

**The code set measured** is the one answer 43b chose: the slice path's walk of the shared tree places a link or an
operator at its token, as the slice parser placed it, and a `new` takes its following links inside it, with its
argument list as a call ("anchors"); row RS3's refusal follows a resolution the model answers `Dynamic` to its fallback,
refusing where that fallback is `Global` ("dynamic"); and the loop checks 2207 and 2208 are kept over the tree by the
base's depth rule ("checks-loops"). No option that imitates the deleted slice analysis or turns off a library check on
the slice entry was on. The reference is window 1's after-run reports, which are the window-2 base's product answers
(no product source changed after `7661ae1e`), reproduced at `2e41affb`.

**What moved, sub-population B4.** 33,874 of B4's 55,751 inputs moved. 1,402 are in classes R and H as the revision of
2026-11-16b gives them (645 refused at the base under a static-semantics code of class R, 755 refused at the base with
one diagnostic of the slice tokenizer or parser, and J000262 and J001009 in class H); they are listed by the listing
that revision asks for, from the window-2 base's reports, and not here. The other 32,472 are outside classes H, R and C
under answer 43c: 29,102 outside them by the letter, and 3,370 whose base list is made only of the admission's codes
(3,249 of 2104 with 2204 or 2206, 121 of 2104 alone), whose after list is the library's first refusal. 32,449 of them
are rows of the list; the other 23 are not, and are named in the section "What this file does not list". By cause, the
rows of the list, with the W2-0 join's shape (`a`: refused at the base only by `ConstructOutsideManifest`, the
wide pair a library refusal; `c`: a slice tokenizer or parser refusal whose wide pair has no library refusal; `d`:
admission-only codes with no library refusal behind them; `e`: the same with 2205 among them; `lib-paired`: in no
W2-0 list) and three samples:

| Inputs | Shape | Cause | Samples |
|---:|---|---|---|
| 19,704 | d | RS3 and RS4 over the model's resolution | T000033, T000037, T000045 |
| 64 | e | the same | T004557, T007272, T007305 |
| 48 | lib-paired | the same | T028069, T029524, T029526 |
| 8,734 | e | 2205 on a valid assignment target, the check JSD-0088's deletion list deletes | T000001, T000034, T000050 |
| 26 | lib-paired | the same | T029606, T029625, T029635 |
| 1 | e | the same, with RS3 and RS4; its after list given in the base's walk order (below) | T052945 |
| 118 | e | 2201 and 2202 on the empty name, the checks JSD-0088's deletion list deletes | T017448, T017449, T017450 |
| 205 | c | a slice tokenizer or parser refusal the library accepts, the manifest then refusing (row SL2) | T001073, T030356, T031139 |
| 5 | lib-paired | the same | T001074, T048895, T048897 |
| 8 | c | HTML-like comments, which the slice tokenizer did not read and the library reads | T000242, T000243, T000244 |
| 54 | d | `await` or `yield` used as a name, which the library reads as an identifier | T029484, T030982, T030983 |
| 34 | lib-paired | the same | T029485, T036345, T037399 |
| 77 | a | the library refuses with no tree, so the manifest's admission cannot be reported | T036287, T040985, T040993 |
| 1 | lib-paired | the same | J001733 |
| 3,249 | lib-paired | answer 43c: 2104 with 2204 or 2206 at the base, the library's first refusal after | T001070, T013838, T013839 |
| 121 | a | answer 43c: 2104 alone at the base, the library's first refusal after | T035085, T036774, T036775 |

The first row's cause holds three ways, as the list's cause column gives them: "gone" (the base refused a name the
model binds or resolves), "came" (the model refuses a name or an assignment the base did not) and both. Answer 43b's
question gave "anchors alone measured 29,468"; W2-1a's run of that option alone, of the spike commit `a23ef805`, not
this measurement's `d6ac95d0`, had 32,838 inputs outside classes H, R and C under answer 43c. 366 of them are not
outside here and none is newly outside; by the comparison's cause labels the 366 are 330 of RS3 and RS4 over the
model's resolution ("gone") and 36 of 2207. That they are what the options "dynamic" and "checks-loops" bring back is
read from those labels, not from a controlled run: no run of "anchors" alone was taken at `d6ac95d0`.

**What moved, `SliceSourcePrograms`.** Every program was compiled through the slice path and the wide path. 33 programs'
slice answers moved: 18 in class R, and 15 rows of the list. Of the 15, 5 were refused at the base with one
`ConstructOutsideManifest` (no limb of class R) and are refused after under the library's code their pin names (2402,
2403, 2105, 2215, 2218); 1 moves by RS3 and RS4 over the model's resolution (2405); and 9 had admission-only base lists
read under answer 43c (2401, 2404, 2212, 2213, 2214, 2216, 2217, 2219, 2407). All 15 are of `RefusedModules`, whose
`--checks` rows pin the wide path's answers; no program's wide-path answer moved. The two programs whose pinned answer is
the lowering's own refusal (2301, 2302) and the 26 programs accepted at both were answered in the scratch build by the
old lowering, so their slice answers were not measured. Answer 43a's question named four programs (pins 2402, 2403,
2105, 2218); the list also holds 2215, of the same cause, and 2405, by RS3 and RS4, which that question did not count,
and the nine programs above are read under answer 43c as that answer reads B4 lists, though its question spoke of B4
lists only. These eleven are named here for the owner.

**What moved, the census.** Over the pinned suite's `test/`, 148 census lines moved: 72 in class C and 76 outside it,
each of the 76 moving only with files parsed at both commits whose construct counts differ (137 files: 126 by `await`
or `yield` used as a name, 11 by the slice parser's misparses the library corrects). 25 of the 76 lines are unchanged
when the 11 misparsed files are given their base counts, so they move with none of them; those 25 lines and the 126
files are rows of the list. The other 51 lines, and the 11 files, are not (section "What this file does not list").
Over `src/tests/corpus/parse-1/inputs/`, 105 moved: 76 in class C and 29 outside it, moving only with 3 files by `yield`
used as a name; the 29 lines and the 3 files are rows of the list. A census file is listed by its construct counts at
both commits. Answer 43a's question spoke of "about 76 census lines" and counted neither the 29 lines over parse-1's
inputs nor the files; they are named here for the owner.

**What moved, `--checks`.** Of 763 rows, one changes its verdict: "template: the slice front end scans a template nested
100,000 deep to its end", from `ok` (refused `2104@1:9`, the manifest's template refusal) to a failure (refused
`2103@1:198`, the library's nesting bound, reached before the template is refused, with no tree): answer 43d. The row
"the shared and slice tokenizers agree on the slice path's inputs", which window 2 deletes and the README lists under
answer 40c, keeps its verdict.

**What the measurement could not show, and how the list holds it.** The scratch build's walk is a draft of window 2's
commits 3 and 5, and its lowering is the old path's.
- **A defect of the scratch walk.** One input's list moved in order alone, beside its other causes: in T052945 the
  scratch walk placed each outer `new`'s argument call (`2104` at 27:56 and 30:63) before the inner `new` (27:34,
  30:34), where the base places it after. Window 2's code keeps the base's order there, so the list gives T052945's
  after list in the base's order for those two entries, and as measured otherwise; it still moves by 2205 and by RS3
  and RS4. A search of the moved inputs for an entry identical in code, line, column and message in both lists and
  outside their longest common subsequence found no other. It searched 33,871 of the 33,874 moved inputs: two have an
  empty list at one commit, and J001613, whose base list has 40,005 entries, was left out by the search's bound of
  20,000 entries; an entry whose message moved with its place is not seen by it.
  The inputs W2-1a's notes named as possible walk defects are, under this code set, not the walk's: T036327 and T037873
  move by `await` read as a name (`await(...)` is a call of a function named `await`), and are rows of the list;
  T041741, T046891, T046892 and J000012 move by the slice parser's misparses, and are not (below).
- **The lowering.** Eight inputs (T030354, T040469, T051350, J000919, J000966, J001298, J001679 and J001986) were
  refused at the base by the slice tokenizer or parser, the library parses them, and the manifest's admission refuses
  nothing in them. The scratch build's old lowering could not lower them, so their after answer was not measured. They
  are not rows of the list (below).

## What this file does not list

85 rows of the measurement are not rows of the list. Each has a cause the owner's question of answer 43a did not name,
and was found after that answer. None is admitted by this file; each stays a regression, as anything the list does not
hold does. Whether any of them is admitted, and how, is left to the owner. They are:
- **The slice parser's misparses, which the library's parse corrects: 13 B4 inputs.** J000012 (its skip over
  `export async function f() {}` swallowed the next statement, `export { f as g };`); T041741 (an import attribute
  clause split by line separators read as a label and a string value; also RS3 and RS4); T046891 and T046892 (a class
  field named `get` or `set` followed by a line break and a generator method read as an accessor; also RS3 and RS4);
  T048781, T048880, T049601, T050025, T050819, T050835, T051625 and T051789 (`let` then a line break then `{` read as a
  `let` destructuring declaration, where the library reads `let` as an identifier, which the model resolves to no
  binding, 2206, and `{` as a block); and T042533 (`async` then a line break then `function` read as an async function
  declaration, where the library reads `async` as an identifier, 2206, and a function declaration).
- **The same cause in the census: 11 files of the pinned suite's `test/`** (the eight `let-block-with-newline.js` files
  of `for-await-of`, `for-in`, `for-of`, `for`, `if`, `labeled`, `while` and `with`,
  `syntax-declaration-no-line-terminator.js` of `async-function`, and
  `grammar-field-named-get-followed-by-generator-asi.js` and `grammar-field-named-set-followed-by-generator-asi.js`),
  **and the 51 census lines outside class C that one of them moves**: the parsed-files line, eight construct lines (ObjectLiteral, Function, Destructuring, Class, Generator,
  Getter, AsyncFunction, Setter), six lines of how many constructs a file needs (0, 1, 4, 5, 6, 7) and 36 rank lines.
- **Refused at the base, accepted after: 8 B4 inputs** (T030354, T040469, T051350, J000919, J000966, J001298, J001679
  and J001986), whose after answer was not measured (above), a move from refused to accepted, which no class of the
  revision of 2026-11-16b admits.
- **The library's model refusal with a tree, reported where the manifest's refusal was: 2 B4 inputs** (V000040,
  V000049); the question of answer 43a named library refusals with no tree only.

## What changed

1. **Part S, its rule block, the classes (answer 43a).** The classes H, R and C as the revision of 2026-11-16b gives them
   keep every word, and a line is added after them:

   ```rule
     (W2) the owner's answer 43a of 2026-12-03, by row: an input of sub-population B4, a program of SliceSourcePrograms, a census line or a --checks row listed in decision-rule-area-revised-2026-12-04-admitted.tsv.gz (its bytes' SHA-256 462e18a6ae92118db52b42f1d9a9a434281a48deef56fddf83fd1f3d489237dd), whose answer at the window-2 base is the list's base answer and whose answer at the after commit is the list's after answer: for an input or a program its outcome and its ordered diagnostics (code, message, line, column); for a census line the line; for a census file its construct counts; for the --checks row its row as answer 43d revises it; each for the cause the list names; the list is checked again against the window-2 base run's reports after the base run and before any after run of window 2 is taken, with the listing of classes H, R and C, and a row whose answer at the window-2 base is not the list's base answer admits nothing
   ```

2. **Part S, its class R, read under answer 43c.** The class R line as the revision of 2026-11-16b gives it keeps every
   word. Its third limb, "or refused at the base with more than one diagnostic", is read with that revision's
   "Choices" paragraph, which leaves `ConstructOutsideManifest` out of class R as "the manifest's admission, which the
   slice path keeps": a base list made only of the manifest's admission codes (`ConstructOutsideManifest`, 2104, alone,
   or with `AssignmentToConstant`, 2204, or `UnresolvableIdentifier`, 2206) is the manifest's admission at any length,
   and not class R. Such an input or program is admitted only where line W2 lists it.

3. **The template `--checks` row (answer 43d).** The row "template: the slice front end scans a template nested 100,000
   deep to its end", which at the base expects the manifest's template refusal (`2104@1:9`), expects at the after commit
   the library's nesting refusal (`2103@1:198`), revised with a dated comment quoting the expectation it replaces in the
   commit of window 2 that moves its answer. Part S reads its verdict at the after commit under the revised row, and at
   the base as it reads there; the revision is a row of the list, and "a --checks row's verdict" in the regression line
   below does not read the revision itself as a regression.

4. **Part S, its regression line and its MET line.** The regression line as the revision of 2026-11-16b gives it,
   "every other difference is a regression: a difference of an input, a program or a line that the listing does not
   hold, or of a listed one beyond its class", reads "the listing" as the listing of classes H, R and C and the list of
   line W2 together, and anything neither holds stays a regression. The MET line reads "every difference reported is in
   class H, R or C, listed by row as above before any after run of window 2 was taken, or a row of line W2's list, and
   of its class or row", and is otherwise unchanged.

## How it reads, part by part

- **Part S.** A difference is admitted only where its input, program, line or row is listed and the difference is the
  one its row gives: the base answer as the list gives it, at the window-2 base, and the after answer as the list gives
  it, at the after commit. "The base's list" is the window-2 base's: the list was measured against window 1's after
  reports, which are the window-2 base's product answers by the README's reading, and it is checked again against the
  window-2 base run's reports at the listing stop, before any after run of window 2; a row whose base answer there
  differs admits nothing. An input that moves for a listed cause but to an after answer the list does not give is not
  admitted. Classes H, R and C are unchanged and are listed as the revision of 2026-11-16b says, from the window-2 base
  run's reports; this list is no listing of them. The binding tables, slot orders and artifacts of the inputs accepted
  at both commits are judged as written: none of them is listed.
- **Parts A, B, C, D, E, F, G, H, I and J.** Unchanged. At window 2, sub-population B4 and the census are part S's, and
  part B admits nothing in B1, B2, B3 and B5; this file admits nothing there.

## What this revision does not change

Every other line of the rule and of its seven revisions: the commits and their conditions, the rule commit among them,
which stays `8b4e7d62`; the local machine; parts A to J; part S's population, configuration, completeness, controls and
comparison, and its classes H, R and C; the row "the shared and slice tokenizers agree on the slice path's inputs",
listed in this bundle's README under the owner's answer 40c; window 1; "What this file does not decide"; JSD-0088's
deletion lists, its dated addition of 2026-12-04 among them, and its decisions; and the readings of the bundle's README,
which stand as they were recorded.

**Not taken**, each the option of the owner's question that the owner did not choose, quoted with each answer above:
for answer 43a, "Hold for a redesign" and "Accepted regression"; for answer 43b, "Add the imitations" and "All, J88 list
revised"; for answer 43c, "Read by the letter"; for answer 43d, "Hold for a library change". **Not taken by this
file:** renaming the rule commit to a commit after the tools commit, which would fail the tools commit's first condition
and void every part; editing any earlier revision; listing classes H, R and C now, which the revision of 2026-11-16b
takes from the window-2 base run's reports; listing T052945's after list as the scratch walk measured it, which
would admit an order the code keeps out; and listing the 85 rows of the section "What this file does not list", whose
causes the question of answer 43a did not name.

## The rule it revises, quoted whole

The quote below is [`decision-rule-area.md`](decision-rule-area.md) at blob
`2ddc5203f61bf0a470e51f53fc7917990c1f3f26`, as the Broiler.VM commit that files this revision holds it, each line
prefixed with `> ` (an empty line with `>`), as the earlier revisions quote it. Those revisions are not quoted whole:
they stand as written beside this file, and this file replaces no line of any of them.

> <!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
> <!-- SPDX-License-Identifier: Apache-2.0 -->
>
> # Bundle SJL-15-001's area rule: this family on the shared semantic model, SJL-15.3's and SJL-15.4's windows, judged by test262 parity in both forms on hosted runners, by artifact identity over the parse corpus, by the slice corpus byte for byte, by determinism, by the front end's rules, by the `semantics` vectors, by the closure-sensitive suites, by source fuzzing, by the fuel-parity twins, by publication in three modes, and by this family's measurement
>
> **Written:** 2026-11-16, at milestone SJL-15 (work package SJL-15.1), with the area verdict
> [JSD-0088](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md)
> and this bundle's [`correspondence.md`](correspondence.md), before any change it judges exists: no semantic model beyond
> the declarations walk SJL-13.2 began, no stream version carrying one, no tools commit, no cut-over and no deletion.
> **Milestone judged:** SJL-15 of
> [the shared JavaScript libraries programme](../../javascript-shared-libraries/milestones/sjl-15-static-semantics.md),
> its Broiler.VM clauses: 4 ("The binder pass is gone, and the lowering reads the model."), 5 ("The slice path is rebuilt
> on the shared model: `SliceParser` is gone, and the slice corpus's census counts, slot order and refusals are
> byte-identical before and after."), 6 ("Artifacts are byte-identical, or every difference is classified."), 7 ("test262
> in both forms meets the rule."), 8 ("Rules N5 to N9, N12, N16 and N19 hold.") and 9 ("Every root is published and run in
> three modes."); and SJL-15.6's items for this family: determinism in two runs and on two threads, fuzzing, three modes,
> and this family's own measurement. **Owner:** the JavaScript profile owner, with the core architecture owner.
> **Reviewer:** none. Every role this rule names is held by one person (EX-30), and this rule does not claim that anyone
> independent has read it.
>
> **What this file is.** Eleven predeclared decisions, one per part, each of one evidence class.
> - **The templates.** Part A is template T1 of
>   [the programme's validation document](../../javascript-shared-libraries/validation.md#4-predeclared-comparison-rules),
>   part B T6, part S T6 over the slice corpus, part E T3, part G T7 and part J T5. Part C is layer L13's determinism,
>   part D the rule runs, part F layer L9, part H the closure-sensitive suites and part I the publication.
> - **Each part decides alone**, and no part reads another's verdict.
> - **Part J is the only measurement. It is a rule part, not a gate clause** (JSD-0088's decision D-measure, as SJL-13
>   read its own, the milestone's note of 2026-10-26 under SJL-13.6): SJL-15 has no measurement gate clause, and part J
>   decides no clause.
> - **The correspondence this rule classifies by** is [`correspondence.md`](correspondence.md) beside it, its rows named
>   by their letters (SC, DE, AB, FF, RS, LB, PN, MR, NE, FC, EE, SL). A row of bundle `sjl-13-001`'s correspondence is
>   named with that bundle.
> - **It holds no figure.** Where a count matters, it names the file that fixes it.
>
> **SJL-13's and SJL-14's rules, applied to the semantic half.** The milestone's SJL-15.1 says "The rules are those of
> SJL-13 and SJL-14, applied to the semantic half". This rule reads that so:
> - **From bundles `sjl-13-001` and `sjl-13-002`** (this family's): part A's population, configuration, comparison and C4
>   classes; part B's tool, sub-populations B1 to B5, control and reading of refused inputs; part C's determinism and its
>   controls; part D's rule runs; part G's seeds and both fuzz sessions; part H's engine-level vector runner; part I's
>   fuel-parity twins; part J's workloads and measurement; each applied at SJL-15.3's and SJL-15.4's windows, and each
>   named below where it applies.
> - **From Broiler.JS's bundle `sjl-14-001`** (observed, merged in Broiler-Platform/Broiler.JS#1100 as `d8f14602`): class T
>   (decision D64: "an error raised before evaluation that the base raised later, or not at all"), which D64 takes "at
>   SJL-15 for the rest", is applied to this family's half for the rows the correspondence names (row PN1). Class E (an
>   early error moving from a compiler stage to the parse) has no subject here: this family's early errors are raised by
>   one stage before any of a unit is lowered (`sjl-13-001`'s correspondence, the binder's B rows). Decision D52's dark
>   windows bind merges to the library in Broiler.JS, not this family, which takes the library only through a published
>   stream version it admits (JSD-0083's decision D30).
> - **Added by the milestone:** the slice corpus's census counts, slot order and refusals, byte-identical before and after
>   (part S), and the closure-sensitive suites (part H): this family's, and, for Broiler.JS, its own rule's.
>
> **What changes, named before any run.**
> - **SJL-15.3's window** (JSD-0088's decision D-windows): the lowering reads the model; `JsBinder`, in `JsBinder.cs`,
>   `JsBinder.Walks.cs` and `JsBinder.EarlyErrors.cs`, is deleted and registered in rule I5 member by member.
>   - **Precise facts** (correspondence rows FF3, FF4 and FF5): the `arguments` object is materialised only where the
>     model says `arguments` is needed; a function body gets a variable environment of its own where the model says so; a
>     function is contaminated by direct `eval` only where the model says so. Accepted inputs' artifacts move for these
>     reasons only, by part B's class P.
>   - **Corrections of this family** (part A's and part B's class F), each by row: LB1 (`continue` to an outer label of a
>     loop's label set, hand-off H20), MR2 (an `await` in an async arrow at a module's top level, H19), and, by JSD-0088's
>     decision D-handoffs, the dynamic function's goals (`sjl-13-001`'s P26 and D61, H18).
>   - **Timing** (class T, decision D64's second half): eval code's undeclared private name is refused when the eval code
>     is compiled, from the visible private names the request then carries, where the base's executor checked it (row PN1).
>   - **What does not change:** every other outcome, every other accepted input's bytes, and the code, message and place
>     of every early error the binder raised at the base, but where the library's first refusal now stands for the
>     binder's list (class S7, as `sjl-13-001`'s), and the slice path.
> - **SJL-15.4's window:** the slice path parses with the shared library; `SliceParser` and `SliceTokenizer` are deleted
>   (decision D60) and so are `SliceSyntax.cs`'s records (decision D-slicetree); `SliceStaticSemantics` reads the model,
>   its refusal of unresolvable identifiers and of an assignment to a constant becoming admission rules over the model's
>   resolution (rows RS3, RS4); the slice lowering keeps its slot allocation, in the base's order (row SL1). **The slice
>   corpus is expected byte-identical** (part S), and **the wide path does not change** (part B admits nothing at this
>   window outside B4).
>   - **The inputs the correspondence expects to differ** are those that reach hand-offs H23 and H25 (row SL4): the slice
>   tokenizer's escape digits, its regular-expression body ending in a backslash, and a strict directive with `\8` or
>   `\08`, the parse corpus's `J000262` and `J001009` among them, as JSD-0083 names them. **Clause 5 as written admits no
>   difference**, and part S admits none. What clause 5 means for them is put to the owner (JSD-0088's decision
>   D-census): until the owner answers, any of them that differs makes part S NOT MET, and the owner's answer, if it
>   revises clause 5, is filed with a new dated rule file in this directory before any run of part S.
>
> **The local machine** is the one bundle `sjl-13-002`'s local runs were taken on, as that bundle names it by processor
> count, SDK and operating system, with no other build, test or run on it while a run of this bundle is taken. Another
> machine counts only by a reading recorded in this bundle before its runs, which the owner may overturn, as bundle
> `sjl-13-001`'s machine reading was ruled on 2026-11-12.
>
> **The commits, named before they exist.**
> - **The rule commit** carries this file.
> - **The tools commit** is the default-branch merge that adds to the slice compiler's `--parse-corpus` mode, for
>   sub-population B4, each refused input's diagnostic messages beside their codes and places, and each accepted input's
>   binding table (each binding's name, kind and slot, in slot order), and adds nothing else to any report. It must meet
>   three conditions:
>   - it descends from the rule commit;
>   - `git diff --name-only` between its first parent and it names only paths under
>     `src/compositions/Broiler.VM.Composition.JavaScript.SliceCompiler/` and `docs/`, `eng/compare-parse-corpus.py`, and
>     the assurance artefacts of those files; never `eng/packages/`, `eng/test262-evidence.py` or any workflow (JSD-0083's
>     decision D37);
>   - it is an ancestor of every base commit below.
> - **The pin commit** is the default-branch merge that admits the version of the shared stream that carries the model,
>   as the owner published it (JSD-0083's decision D30), and moves this family's vectors pin to the corpus revision that
>   carries the `semantics` vectors (decision D61). It changes no product source but `Directory.Packages.props`, the
>   allow-list, the notices and the vectors pin, and it is an ancestor of every base commit below. If SJL-15.4 needs a
>   later published version than SJL-15.3, a second pin commit of the same kind precedes its base.
> - **The window-1 after commit** is the default-branch merge that lands SJL-15.3, one merge, named in this bundle; **the
>   window-1 base** is its first parent. **The window-2 after commit** is the default-branch merge that lands SJL-15.4, one
>   merge, named in this bundle; **the window-2 base** is its first parent. Each base must meet four conditions:
>   - it descends from the rule commit, the tools commit and the pin commit that window reads, and from bundle
>     `sjl-13-002`'s after commit `467ad7c395234b335c816b8f49ae5b505740e32c`;
>   - its after commit is the only first-parent commit that carries any part of its window; if a window had to land in
>     more than one merge, each is named in this bundle, the base is the first one's first parent, and the after runs are
>     taken at the last one;
>   - if both windows have landed, the later window's base descends from the earlier window's after commit;
>   - neither the base nor the after commit lies inside SJL-11.4's window as bundle `sjl-11-001`'s rule defines it (its
>     admission commit to its after commit), whose bases that rule voids if another merge lands there.
> - **Part A's base and after runs** are dispatched at those commits at any time after each exists. **The other parts**
>   are taken locally from a clean checkout of each commit they name, after the window's after commit has merged.
> - **No run is taken before the base it names exists.** A run at any other commit, a "before" output taken at the rule
>   commit among them, is not a run of this rule and decides nothing.
>
> A part whose base was taken at any other commit, or whose commits fail those conditions, is void and is not judged.
>
> ## Part A - test262 parity, in both forms, on hosted runners (template T1)
>
> ```rule
> evidence class: conformance parity (not a measurement)
> population: bundle sjl-13-001's part A's, at the pin the base commit holds
> configuration: bundle sjl-13-001's part A's, at each window, the base runs at that window's base and the after runs at its after commit, the workflow and the driver at the dispatched ref byte-identical to the base commit's
> completeness: bundle sjl-13-001's part A's
> comparison: per variant, joined on path and variant, the verdict and any exhausted dimension, through eng/compare-test262-forms.py --same-form, once for the bytecode pair and once for the native pair with --exempt-guest-loads over the extracted suite
> admitted difference classes:
>   C1 correction of this family (window 1 only) - a variant whose verdict moves from fail to pass for the reason of one of the rows LB1 (H20), MR2 (H19) or the dynamic function's goals (sjl-13-001's P26 and D61, H18), each listed with its row; or (T) a variant whose verdict moves because eval code's undeclared private name is refused when the eval code is compiled rather than by the executor (row PN1, decision D64's second half), listed with the row
>   C4 harness and environment - bundle sjl-13-001's part A's classes (a), (b), (c') and (e), with their re-runs on the local machine
> no C1 at window 2: the conformance root compiles nothing through the slice path
> no C2, no C3 and no C5
> every other difference is a regression, a verdict that moves from pass to fail among them
> MET if and only if all four runs of each window are complete, and every changed verdict of either pair is in C1 or C4 and is listed.
> NOT MET otherwise.
> ```
>
> ## Part B - artifact identity over the parse corpus (template T6)
>
> ```rule
> evidence class: artifact identity (not a measurement)
> population: bundle sjl-13-001's part B's, sub-populations B1 to B5, as the base commit holds the manifest
> configuration: the slice compiler's --parse-corpus mode, as the tools commit holds it and unchanged at each after commit, built in Release from a clean checkout on the local machine; at each window, run at its base and at its after commit, and with --census at both; for every input whose hash differs, the artifact bytes at both commits written and retained
> completeness: every manifest input reported in every sub-population, variant and form at both commits, the manifest's digest equal at both, and no run lost its process
> controls: a copy of the base report with one artifact hash changed, one outcome flipped and one diagnostic's code changed, which the comparison must report as three unclassified differences; retained with its output
> comparison: eng/compare-parse-corpus.py, as the tools commit holds it, joined on input, sub-population, variant and form: the outcome; for an input accepted at both commits, the artifact hash, or in B5 its ordered specifiers; for an input refused at both, the ordered diagnostic list; the census, byte for byte
> admitted difference classes, window 1, in B1, B2, B3 and B5 only:
>   P precision (correspondence rows FF3, FF4, FF5) - an input accepted at both commits, the same outcome, whose artifact differs only because the model's fact is narrower than the base binder's approximation: an arguments object no longer materialised where the base's binder needed one only for a mention of eval; a function body's variable environment created or not where the model's fact and the base binder's differ; a function no longer treated as direct-eval contaminated for a mention of eval that is not a direct call; each listed with its row, the function's place and the decoded difference (the instructions and records that move), and the input's verdict in part A unchanged where it is a test262 input
>   F a correction of this family by one of the rows LB1, MR2 and the dynamic function's goals (H20, H19, H18) - an input whose outcome or first diagnostic moves for that row's reason; each listed with its row
>   T timing (row PN1) - an eval-family input refused at the after commit, under a flag set whose caller is in a class, with the binder's code for a private name no class declares (sjl-13-001's B23), where the base accepted it and its executor refused it at run time; each listed with its flag set
>   S7 first refusal - an input refused at both commits whose list at the after commit is the library's first refusal alone, now that the binder's semantics rows are the library's (correspondence row EE1), and every diagnostic of the base's list at or after that place in source order is absent; each listed with both lists
> admitted difference classes, window 2: none in B1, B2, B3 and B5
> sub-population B4 and the census admit no class at window 1: the slice path does not change there; at window 2 they are part S's
> no ordering, template or position class: the model's declarations are in source order, as the binder's were, and the library places every early error at the place the binder placed it
> every other difference is a regression: any byte difference of an input accepted at both commits outside P; a specifier list that differs for a B5 input accepted at both; an outcome that moves outside F and T; a diagnostic difference outside F, T and S7
> MET if and only if both runs of each window are complete, the control is reported as stated, and every difference is in the class its window admits and is listed.
> NOT MET otherwise.
> ```
>
> **How it is read.** As bundle `sjl-13-002`'s part B: identity is equality of SHA-256 over the artifact bytes, and bytes
> are retained only where hashes differ. Class P is the milestone's "precise instead of an over-approximation", named here
> before any run because bundle `sjl-13-002` admitted no byte difference and clause 6 asks that every difference be
> classified (correspondence finding F2). A difference class P names that the decoded bytes do not show is a regression.
>
> ## Part S - the slice corpus, byte for byte (template T6, the acceptance check of SJL-D-13 (a))
>
> ```rule
> evidence class: artifact identity (not a measurement)
> population: sub-population B4 of the parse corpus, each input compiled by the slice front end under its goal, as the base commit holds the manifest; the census over src/tests/corpus/parse-1/inputs/ and over the test/ directory of the suite extracted from the pinned archive, as bundle sjl-12-001's census 1 took them; and every program of SliceSourcePrograms, through the slice compiler's --checks rows that pin their outcomes, codes, messages and places
> configuration: the slice compiler's --parse-corpus mode and its --census mode, as the tools commit holds them and unchanged at each after commit, built in Release from a clean checkout on the local machine; for each B4 input the outcome, for an accepted input the artifact's SHA-256 and length and the binding table (each binding's name, kind and slot, in slot order), for a refused input the ordered diagnostics (code, message, line, column); at each window's base and after commit; the --checks rows at both
> completeness: every B4 input reported at both commits, the manifest's digest equal at both, both census outputs whole, and no run lost its process
> controls: a copy of the window-2 base report with two bindings of one accepted input's table swapped, one refused input's message changed, and one census line changed, which the comparison must report as three differences; retained with its output
> comparison: per B4 input, the outcome, the artifact hash, the binding table and the ordered diagnostic list, each byte for byte; each census output, byte for byte; each --checks row's verdict
> admitted difference classes: none
> the inputs the correspondence expects to differ at window 2 (row SL4: hand-offs H23 and H25, J000262 and J001009 among them) are listed in this bundle before any run of this part, from the correspondence; each that differs is a difference, which clause 5 as written does not admit
> every difference is a regression
> MET if and only if all runs of each window are complete, the control is reported as stated, no difference of any kind is reported, and every --checks row passes at both commits.
> NOT MET otherwise.
> ```
>
> **How it is read.** This part is clause 5's "the slice corpus's census counts, slot order and refusals are
> byte-identical before and after", and SJL-D-13 (a)'s "keeping its census counts, slot order and refusals byte for byte".
> The slot order is read twice: in the binding table the tools commit adds, and in the artifact bytes, which encode each
> slot. A refusal is its code, its message, its place and its order. The census is read whole, its parse half included
> (correspondence row SL5): a file `SliceParser` parsed that the library refuses moves it. **Should the owner revise
> clause 5 under decision D-census**, the revision is filed by a new dated rule file in this directory, quoting this
> part, before any run of it, and that file's class, not this part, judges the listed inputs; otherwise this part stands.
>
> ## Part C - determinism (layer L13)
>
> ```rule
> evidence class: determinism (not a measurement)
> population: every input, variant and form part B's after run accepted in sub-populations B1 and B3, at window 1; every input part S's after run accepted in B4, at window 2; and the slice compiler's --checks rows "the wide lowering is deterministic" and "the wide lowering declares lexical names in source order" at both commits of each window
> configuration: the slice compiler's --parse-corpus mode at each after commit, built in Release from a clean checkout on the local machine, in three processes - run 1 with one worker, run 2 with one worker, and run 3 with two workers compiling every input twice concurrently, once on each
> controls: K1, a scratch copy of the window-1 after commit in which the lowering reads the model's declarations of the global scope in reverse - the source-order row must fail, and part B's comparison over the patched build must report a byte difference; K2, a scratch copy of the window-2 after commit in which the slice lowering allocates its slots from an unseeded shuffle - run 1 against run 2, or the two compilations of run 3, must differ, and part S's comparison must report a binding-table difference; each reverted, and the revert checked
> comparison: per input, variant and form, the four hashes - run 1, run 2 and the two of run 3 - and, at window 2, the four binding tables
> admitted difference classes: none
> MET if and only if every accepted input gives one hash, and at window 2 one binding table, in all four compilations, both rows pass at both commits of each window, and both controls fail as stated and pass after their revert.
> NOT MET otherwise.
> ```
>
> ## Part D - the front end's rules (rule runs)
>
> ```rule
> evidence class: rules (not a comparison)
> population: rules N5, N6, N7, N8, N9, N12, N16 and N19, I1 to I7, A2 and A7 of src/tests/Broiler.VM.Architecture.Tests/rules.register.json, their tests, and the witnesses their register rows name
> configuration: dotnet test of Broiler.VM.Architecture.Tests in Release from a clean checkout of each after commit, with BROILER_RULE_MESSAGES set to a directory of the bundle, the test log and the rule-message files retained; the same at each base, retained and read, not judged; rule I5's controls, a re-added deleted member of JsBinder in a scratch copy of the window-1 after commit and a re-added deleted member of SliceParser in a scratch copy of the window-2 after commit, each of which must be refused
> comparison: none between commits
> MET if and only if every test of the rules named passes at each after commit; every witness they name is refused; N12's test counts the compiler assembly's files with a comment naming each file the window deleted and added; N16's test holds the slice manifest on its own path, unrevised; I5 registers every type and member the verdict's deletion list gives the window, member by member (JsBinder and its nested types at window 1; SliceParser, SliceTokenizer and SliceSyntax.cs's records at window 2); I3's register row names the frontend clause's subject; and both controls are refused.
> NOT MET otherwise.
> ```
>
> ## Part E - the `semantics` vectors at engine level (template T3, decision D61)
>
> ```rule
> evidence class: conformance (not a measurement)
> population: every vector of the semantics area at the corpus revision src/tests/vectors/pins pins at the window-1 base, which the pin commit moved to, in schema 1
> configuration: bundle sjl-13-001's part H's runner and reading, at the window-1 base and after commit
> controls: a copy of one vector's expected outcome changed to this engine's opposite answer; the runner must report it as a difference; retained
> comparison: per vector, the verdict at the base against the verdict after
> admitted difference classes: C1 - a vector whose verdict is difference or classified-divergence at the base and match after, listed with its row of the correspondence; a divergence field that no longer holds is retired by the next corpus revision (decision D61, the route the syntax vectors took)
> every other change is a regression, including a vector that matches at the base and does not after
> MET if and only if every vector's verdict after is match or classified-divergence, every change is in C1 and is listed, and the control is reported.
> NOT MET otherwise.
> ```
>
> **How it is read.** The `semantics` vectors land in Broiler.JS's corpus before the shared code lands (the milestone
> SJL-1.6), and this family's pin moves to them in the pin commit, before window 1's base, so no product merge of this
> window carries them.
>
> ## Part F - source fuzzing (layer L9)
>
> ```rule
> evidence class: robustness (not a measurement)
> population, configuration and reading: bundle sjl-13-001's part G's, both sessions, with its seeds file, at each after commit, and the same sessions at each base, retained and read, not judged
> controls: a scratch copy of the window-1 after commit in which the lowering throws on one model fact the wide seeds reach, and one of the window-2 after commit in which the slice static semantics throws on one model fact the slice seeds reach; each session must report a finding under its control; reverted, and each revert checked
> MET if and only if no session of either after commit reports a finding and both controls are reported as stated.
> NOT MET otherwise.
> ```
>
> ## Part G - the fuel-parity twins (template T7)
>
> ```rule
> evidence class: resource accounting (not a measurement)
> population, configuration and ceilings tried: bundle sjl-13-001's part I's, the bisect taken at the window-1 base and retained as sjl-15-001/base/fuel-parity.log
> admitted difference classes: none; a twin whose artifact moves by part B's class P is listed, and must still give the base's verdict at each ceiling tried
> MET if and only if every twin, in both forms, gives at the window-1 after commit the verdict it gave at the base at each ceiling tried, and completes with the base's answer where it completes.
> NOT MET otherwise.
> ```
>
> ## Part H - the closure-sensitive suites
>
> ```rule
> evidence class: conformance (not a measurement)
> population: this family's closure-sensitive suites: every --checks row of the slice compiler's EvalScopeCorpus, ScriptDeclarationCorpus, ScriptReferrerCorpus, WideLoweringChecks, FinallyMatrixChecks and BinderChecks, as the base of each window holds them; and the test262 files of part A's population under test/language/eval-code, test/language/arguments-object, test/language/function-code, test/language/block-scope, test/language/statements/for, test/language/statements/for-in, test/language/statements/for-of, test/language/statements/with, test/annexB/language, test/language/statements/class/elements and test/language/expressions/class/elements
> configuration: the --checks rows at each base and each after commit, built in Release from a clean checkout on the local machine; the test262 files read from part A's runs, not run again
> comparison: each row's verdict, and each named row's pinned outcome, code, message and place, at the base against the after commit; each test262 variant's verdict, from part A's comparison
> admitted difference classes: a row the window's merge revises is listed with its diff, and must pin at the after commit what it pinned at the base, but where part B's classes P, F, T and S7 name the change, each such row listed with the class; the test262 files admit part A's classes only
> every other difference is a regression, a row that fails at the after commit among them
> MET if and only if every row passes at both commits of each window, every revised row is listed and pins what it did but for a listed class, and no test262 variant of the named directories changes outside part A's classes.
> NOT MET otherwise.
> ```
>
> **How it is read.** The milestone's SJL-15.1 names "Broiler.JS's closure-sensitive suites"; Broiler.JS's rule for
> SJL-15, in its own bundle `sjl-15-001`, judges those. This part names this family's own, which the lowering's reading of
> resolution, `arguments`, direct `eval`, Annex B, private names and labels reaches. The test262 directories are read
> from part A's runs, so they are part A's population named twice, and this part adds no run of them.
>
> ## Part I - publication in three modes
>
> ```rule
> evidence class: deployment (not a comparison)
> population: every JavaScript root this machine can publish, each root that carries the JavaScript profile, the Android root being EX-126's
> configuration: each root published in Release at each after commit, and run in three modes (JIT, trimmed and Native AOT), on the local machine, with its closure listed
> MET if and only if every root of the population publishes and runs in all three modes at each after commit, and rule I3 holds on each Native AOT image's closure.
> NOT MET otherwise.
> ```
>
> **How it is read.** Clause 9 reads "Every root is published and run in three modes." This part takes "every root" as
> every JavaScript root this machine can publish, as the readings of SJL-3, SJL-8, SJL-9, SJL-10, SJL-13 and SJL-17 took
> the same words (JSD-0088's decision D-roots). Not taken: every root the composition register lists, the roots that
> carry no JavaScript profile among them. Bundle `sjl-13-001` left this clause to the collector's runs, read and not
> judged; this rule makes it a part.
>
> ## Part J - this family's compile measurement (template T5)
>
> ```rule
> evidence class: measurement
> population, arms, configuration, condition, quantity, noise floor, comparison and readings: bundle sjl-13-001's part J's, with its workloads, at each window, B that window's base build and A its after commit's; retained in sjl-15-001/measurement/
> condition: as bundle sjl-13-001's part J's, except that at window 1 a workload whose artifact moves by part B's class P is compared against the after arm's own hash in its A/A lane, and listed
> admitted difference classes: none
> MET if and only if every lane's condition passes, every effective-configuration line is identical, and for every workload D <= N.
> NOT MET otherwise.
> ```
>
> **What part J decides, and what it does not.** Whether reading the model compiles more slowly than the binder did, or
> the rebuilt slice path more slowly than `SliceParser`, beyond the A/A floor, on this machine. **It is a rule part, not a
> gate clause** (JSD-0088's decision D-measure): SJL-15's exit gate has no measurement clause, and SJL-15.6's "each
> compiler's own measurement" is read, as SJL-13 read its own, as a part of each bundle's rule. On a lane that is not
> controlled its runs are retained and read, and decide no speed claim.
>
> ## Revisions
>
> A rule revised after any run it judges has been seen is a new dated file in this directory. It quotes this one whole
> and says it was written afterwards, and its decision is then weaker evidence. A revision filed before any run of the
> part it revises, the owner's answer to decision D-census among them, quotes this file whole and says so. **Before
> SJL-15.3's code lands, a later bundle shows this file unchanged.**
>
> ## What this file does not decide
>
> - **The home clauses** (1 to 3) and **Broiler.JS's clauses** (10 and 11): Broiler.JS's bundle `sjl-15-001` decides them,
>   under its own rule, its closure-sensitive suites and its deletion search among them.
> - **The records**: the profile's JSD for decision `SJL-D-13`, with its JSC entries, filed at SJL-15.4; Broiler.JS's
>   record closing invariant 3.
> - **What clause 5 means for the inputs H23 and H25 reach**: the owner's (JSD-0088's decision D-census).
> - **Each publication of the shared stream**: the owner's (JSD-0083's decision D30).
> - **A speed claim of any kind.**
