<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle SJL-15-001's area rule, revised a third time on 2026-12-04 by the owner's answers 47a to 47d of 2026-12-04: T051350's after answer as the slice lowering's refusal of a `using` binding, two refused programs' strictness admitted by row, the interim at the third code commit read, and the chain walk confirmed

**Written:** 2026-12-04, before any run of window 2. It is filed on the branch `vm-w2-2026-12-04`, made from the default
branch at `2e41affb` (Broiler-Platform/Broiler.VM#242), the branch whose merge is to be window 2's after commit, in a
records commit after the branch's third code commit and before its fourth, and so before that merge and before window
2's base or after commit exists. **It was written after W2-1 part 2's commits were seen**: the records commits
`79fde712` and `7b078ec7`, the third code commit `0ddb267a` and the commit `c9661dee`, which only states that commit's
interim. **It was written after their gated checks were seen**: r2, of `7b078ec7`, from 13:07:18Z to 13:29:51Z; c3b, of
`0ddb267a`'s candidate, from 14:02:06Z to 14:31:28Z; fx1b, of `c9661dee`'s candidate, from 16:13:42Z to 16:41:59Z; and
vg1, a verifier's check of `c9661dee`, from 17:05:34Z to 17:33:43Z. **It was written after commit 4's scratch
measurement d4c** (a scratch build and run of the candidate `ed951d26`, from 14:58:43Z to 15:01:19Z), **and after this
stage's step-1 scratch measurement** (d4u, of the candidate `b7f7682f`, commit 4's draft over `c9661dee` with answer
47a's refusal, from 18:16:00Z to 18:24:39Z). All of these were on 2026-12-04. Each check and measurement was a scratch
build and run of a development archive, compared against the reference run at `2e41affb` that reproduced window 1's
after-run reports. **It was written before the branch's fourth code commit is committed, and before any run of this
rule for window 2.** None of the runs above is a run of this rule, and each decides nothing ("No run is taken before the
base it names exists. A run at any other commit ... is not a run of this rule and decides nothing."). The rule's section
"Revisions" makes a revision filed after "any run it judges has been seen" weaker evidence. No run of window 2 exists;
window 1's runs of the part this file revises, and the checks and measurements above, were seen before it was written.
**Whether its decision is weaker evidence is left to the owner.** This file states when it was written so that its
reader can weigh it.

This file adds to the nine earlier revisions, which stand as written and are not edited:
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
`7a35664a2a26bb0c8e63ad581fc7022ebe2a3355`,
[`decision-rule-area-revised-2026-11-30c.md`](decision-rule-area-revised-2026-11-30c.md) at blob
`7bf0fca08b9d4bd4032d3e467454b07b39005784`,
[`decision-rule-area-revised-2026-12-04.md`](decision-rule-area-revised-2026-12-04.md) at blob
`d031b3fe2ea9553f136daf4eef793d8856966ead` ("the revision of 2026-12-04" below), with its companion list
[`decision-rule-area-revised-2026-12-04-admitted.tsv.gz`](decision-rule-area-revised-2026-12-04-admitted.tsv.gz) at
blob `2f0f9f3bc5680a87f84c8c2f627046206b873430` (its bytes' SHA-256
`2f6fce555e17bf81dc64dc89719c39e4638ce2958c5d575938d0013855ce0810`), and
[`decision-rule-area-revised-2026-12-04b.md`](decision-rule-area-revised-2026-12-04b.md) at blob
`743fe6894653dbf3bfdc2f667fc736bff8150b5f` ("the revision of 2026-12-04b" below), with its companion list
[`decision-rule-area-revised-2026-12-04b-admitted.tsv.gz`](decision-rule-area-revised-2026-12-04b-admitted.tsv.gz) at
blob `0fb5be7d7f8a382c85fdf43f18eb31f007ae9944` (its bytes' SHA-256
`1fe5870137cb8501cbf3d093015b811ba79d8fbc1cc11fed38bf45f932bf4e41`; "the list of 2026-12-04b" below). This file revises
[`decision-rule-area.md`](decision-rule-area.md) as that file's section "Revisions" requires: it is a new dated file, it
says when it was written, it quotes that file whole at its end, and that file is not edited. Its companion list,
[`decision-rule-area-revised-2026-12-04c-admitted.tsv.gz`](decision-rule-area-revised-2026-12-04c-admitted.tsv.gz), is
part of this file: its bytes have the SHA-256
`e9904a4d9da48a8c165954950b5892a7dc225e48a07bfdc1651b66c8816f8468`, and its content, uncompressed, the SHA-256
`6832b149cbe529c863be3e15a4a33ec382bd14c7dc777a0b8e0598d213aae2ac`; a list whose bytes differ is not this file's list.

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

**Whose choice it is.** Each change below is the owner's own answer of 2026-12-04, given in chat after W2-1 part 2's
commits, their gated checks and commit 4's scratch measurement had been seen, and before any window-2 run, to a question
the session put; none is taken under the owner's direction of 2026-10-18, and so none is a JSD-0088 decision entry. The
owner's answers 43a to 43d of 2026-12-03 are quoted verbatim in the revision of 2026-12-04, and the answers 45a to 45d of
2026-12-04 in the revision of 2026-12-04b; they are not repeated here, and this file reads them as those revisions quote
them. JSD-0088's section "SJL-15.4's cut-over record, window 2" quotes answers 43a to 43d, 45a to 45d and 47a to 47d.
The answers 47a to 47d, quoted verbatim, each with the question asked, the option chosen and its text, and the options
not taken:

- **Answer 47a** (2026-12-04, after W2-1 part 2's gated checks and commit 4's scratch measurement were seen; Q-W2-11,
  T051350 and `using`): Asked: "Window 2 stopped at commit 4. Your answer 45a predicted that 8 inputs the base refused
  would become accepted. One of them, T051350 (`{ using x = x + 1; }`, a test262 `using` test), is instead refused by
  the new lowering (2206: "x reached the lowering with no resolution"). The cause: the library binds x as a `using`
  binding, and the slice gives that kind no slot. Accepting it properly needs disposal semantics, which the slice has
  never had. How should window 2 treat `using`?" Chosen: "Refuse it, admit by row (Recommended)" — "Commit 4 refuses a
  `using` binding with a lowering refusal that names it as outside the slice, instead of the misleading 'no resolution'
  text. A new dated file, 12-04c, admits T051350 by row with that answer and says 45a's prediction was wrong for it. Any
  other `using` input that moves is listed by row before the run, or it is a stop." Not taken: "Lower `using` fully";
  "Lower it as const"; "Leave it a regression".
- **Answer 47b** (2026-12-04, same time; Q-W2-12, the old path at commit 3): Asked: "Commit 3 (0ddb267a, local and not
  pushed) still runs the old slice parser and the old static semantics beside the new model for every admitted unit.
  That breaks the plan's rule "never two producers in a committed product path" (J88:140). As measured, only the 8
  inputs from 45a get an old-path answer (each a parser refusal), and no old static-semantics refusal stands anywhere.
  Commit 4 removes the old path. What should happen to the interim?" Chosen: "Keep it as an interim (Recommended)" — "A
  dated text records reading (b): one local interim commit may carry the old path, since commit 4 removes it and the
  rule judges only the after commit. Commit 4's gated check must show no old-path code left and no old-path answer.
  History stays as committed (never amend)." Not taken: "Rebuild 3 and 4 as one".
- **Answer 47c** (2026-12-04, same time; Q-W2-13, a refused unit's strictness): Asked: "Since commit 3, when the library
  refuses a unit it returns no tree, so the slice reports the goal's strictness, not the source's. Two
  SliceSourcePrograms texts that start with "use strict" (refuse-a-legacy-octal-in-strict-code, pin 2210;
  refuse-a-strict-reserved-name-as-a-binding, pin 2209) now report IsStrict false where the base reported true. Their
  outcome and diagnostics are unchanged. Neither dated file lists this, and class R names only outcome and diagnostics.
  How should these two be treated?" Chosen: "Admit the two by row (Recommended)" — "12-04c (the same new dated file)
  admits exactly these two rows' IsStrict move by row, with the cause, and says nothing else widens." Not taken: "Read
  class R as covering it"; "Report the source's strictness".
- **Answer 47d** (2026-12-04, same time; Q-W2-14, the chain walk): Asked: "Commit 3 places nested `new` expressions on a
  chain like this: every `new` first, outermost first, then the links from last to first. This is the implementer's
  reading of your answer 43b ("token-anchored placement"). The spike's measured `anchors` code, whose figures 43b was
  chosen from, rotated only the innermost `new`. The only input it changes is T052945, which this walk makes equal to
  12-04b's order-corrected row. Which walk stays?" Chosen: "Keep the committed walk (Recommended)" — "Record it as
  confirmed by you after the runs were seen. T052945 matches 12-04b's row exactly, and nothing else moves." Not taken:
  "Use the spike's walk exactly".

("W2-1 part 2" is the stage that made this branch's commits `79fde712` to `c9661dee`; "commit 3" in the questions is
`0ddb267a`; "commit 4" is the branch's fourth code commit, the one after the records commit that files this file; "your
answer 45a" is the answer the revision of 2026-12-04b quotes; "neither dated file" in answer 47c's question is the
revisions of 2026-12-04 and 2026-12-04b.)

## What this revision does

It revises the revision of 2026-12-04b **only** as follows, and every other word of that revision, and of the revision of
2026-12-04 as that revision reads it, stands as filed.

1. **T051350 and `using` (answer 47a).** The revision of 2026-12-04b admits, under answer 45a, eight B4 inputs refused at
   the base as becoming accepted, with the after answer `accepted` predicted, not measured. **That prediction was wrong
   for T051350** (`test/language/statements/using/global-use-before-initialization-in-declaration-statement.js`,
   `{ using x = x + 1; }`). The library binds its name with the binding kind `Using`, to which the slice gives no slot,
   and the slice has no lowering of its disposal. The branch's fourth code commit refuses such a binding in the slice
   lowering, with the code whose meaning that is, registry code 2304 `ConstructTheLoweringHasNoArmFor` ("a construct the
   front end admitted and the lowering has no arm for"), at each place the lowering would read or write it. Its message
   names the declaration as outside the slice: "`x` is declared by a `using` declaration, which is outside the slice:
   the lowering has no arm for its disposal". It replaces the "reached the lowering with no resolution" text (2206) for
   these bindings only. **T051350's after answer is that refusal, as step 1 measured it:** refused, `2304` at 16:13 (the
   reference `x` in the initialiser) and `2304` at 16:9 (the declarator), in that order, each with that message. Its base
   answer stays the list's (refused, `2102` at 16:9). Its row in this file's list carries that after answer and the cause,
   marked `2026-12-04c (47a)`. The library gives `await using` a binding kind of its own (`AwaitUsing`), which the
   refusal does not name.
   **Every other `using` input step 1 moved: none.** In step 1, no B4 input but T051350 answers 2304, and no B4 input
   answers "reached the lowering with no resolution". The `SliceSourcePrograms` programs answer as step 1 of W2-1 part 1
   measured them in every column, and none answers 2304 on the slice path. The census outputs are those of the reference,
   byte for byte; the census moves at the branch's fifth code commit, and no `using` text is a census row of either list.
   No `--checks` verdict moved. So the list adds no other row for answer 47a. **The other seven of the eight** (T030354,
   T040469, J000919, J000966, J001298, J001679 and J001986) are accepted in step 1, as the revision of 2026-12-04b lists
   them.

2. **A refused unit's strictness (answer 47c).** Two `SliceSourcePrograms` programs whose text begins with
   `"use strict"`, `refuse-a-legacy-octal-in-strict-code` (pin 2210) and `refuse-a-strict-reserved-name-as-a-binding`
   (pin 2209), report `IsStrict` false where the base reported true, since the branch's third code commit. **The cause:**
   the library gives no tree for a refusal (W2-0's finding M4), so a unit the library refuses reports the goal's
   strictness, not the source's. Their outcome and diagnostic list are unchanged (refused, `2210` at 1:15; refused, `2209`
   at 1:19), and their messages are the library's, as class R's code limb reads them. This file admits **exactly these two
   rows' strictness move**, true at the base and false after, by row with that cause, marked `2026-12-04c (47c)`.
   **Nothing else widens:** no other program, input or field is admitted a strictness move, and **class R is not read as
   covering strictness.**

3. **The interim at the third code commit (answer 47b).** By reading (b): one local interim commit carried the old slice
   path beside the new static semantics. That commit is `0ddb267a`, with `c9661dee`, which only states it. The branch's
   fourth code commit removes the old path, and the rule judges the after commit. The history stays as committed; no
   commit is amended or rebuilt. The fourth code commit's gated check is to show no old-path code left in the slice
   path's compilation and no old-path answer.

4. **The chain walk (answer 47d).** The walk the third code commit placed nested `new` expressions on a chain with (every
   `new` on the chain first, outermost first, then the links from the last to the first) **is confirmed by the owner after
   the runs were seen**, in place of the spike's measured `anchors` code, which rotated only the innermost `new`. T052945's
   row stands as the revision of 2026-12-04b lists it (its after list order-corrected), and step 1 measures it equal to
   that row, entry for entry.

**Named for the owner, admitting nothing.** At step 1, the `--checks` row "the shared and slice tokenizers agree on the
slice path's inputs" keeps its verdict `ok`, and its printed detail moves. Its counts move from 291 to 295 inputs and
from 316,424 to 316,495 tokens. It now lists three inputs "accepted by the slice path and refused by the library ... for
which neither the rule nor this row gives a reason": J000919, J001298 and J001986, three of the eight inputs answer 45a
admits as becoming accepted, each a script whose HTML-like comment the row's own library parse refuses. It is the row this
bundle's README lists under the owner's answer 40c as deleted with its subject, replacement "none", at the window's
deletion commit; this file admits nothing for it, and no row of the list names it.

## The list

**The list is the list of record.** It holds every row of the list of 2026-12-04b, in that list's order, 32,733 rows,
each byte for byte but T051350's, changed by item 1, and two rows appended by item 2: 32,735 rows. They are in the
columns of that list (kind, id, goal, path, base outcome, base diagnostics, base messages, after outcome, after
diagnostics, after messages, cause, the W2-0 join's shape, the row, library code or specification line that applies, and
admitted-by):

| admitted-by | Rows | Of them |
|---|---:|---|
| `2026-12-04` | 32,515 | B4 32,316, programs 15, census lines 54, census files 129, the `--checks` row 1 |
| `2026-12-04 (45d)` | 126 | B4 |
| `2026-12-04b (45a)` | 84 | B4 22, census lines 51, census files 11 |
| `2026-12-04b (corrected)` | 7 | B4 |
| `2026-12-04c (47a)` | 1 | B4: T051350 |
| `2026-12-04c (47c)` | 2 | programs: pins 2210 and 2209 |

A row marked `2026-12-04`, `2026-12-04 (45d)` or `2026-12-04b` is the list of 2026-12-04b's row byte for byte, and **the
list of 2026-12-04b stands where the two lists agree**. T051350's row differs from that list's row only in its after
outcome, diagnostics and messages, its cause, the column that names the code that applies, and its admitted-by; there,
and in the two appended rows, this file's row is the one of record.

**How the list was checked.** On 2026-12-04, in scratch, row by row. Its first 32,733 rows were checked against the list
of 2026-12-04b: each equals that list's row, T051350's but for the columns item 1 changes. Each B4 and program row was
checked against the reports it was measured from. Base answers were checked against the reference run at `2e41affb`,
and after answers against step 1's reports (d4u). The `--checks` row was checked against step 1's revised template row
(answer 43d). The census rows, which the branch's fifth code commit moves and step 1 does not, were checked against
W2-1 part 2's scratch run of the fifth code commit's draft (d5b). All 32,735 rows hold. T052945's after list equals the
measured one in all 49 positions, and the two rows of item 2 are true at the reference and false in step 1.

**The list is checked again against the window-2 base run's reports**, at the listing stop that the revision of
2026-11-16b sets (W2-6b), after the base run and before any after run of window 2 is taken, with the listing of classes
H, R and C; a row whose answer at the window-2 base is not the list's base answer admits nothing. "The base's list" is
the window-2 base's. Anything the list does not hold, and any difference beyond a row's listed after answer, stays a
regression, as the revision of 2026-11-16b's regression line reads.

## What changed

1. **Part S, lines W2 and W2b.** Both keep every word, and read their lists as this file's list where they agree with it,
   and this file's list where they differ. A line is added after line W2b:

   ```rule
     (W2c) the owner's answers 47a and 47c of 2026-12-04, by row: an input of sub-population B4 or a SliceSourcePrograms program listed in decision-rule-area-revised-2026-12-04c-admitted.tsv.gz (its bytes' SHA-256 e9904a4d9da48a8c165954950b5892a7dc225e48a07bfdc1651b66c8816f8468) with admitted-by "2026-12-04c (47a)" or "2026-12-04c (47c)", whose answer at the window-2 base is the list's base answer and whose answer at the after commit is the list's after answer, as line W2 reads its rows, for the cause this list names; a program listed with admitted-by "2026-12-04c (47c)" is admitted, beside that answer, its refused result's IsStrict moving from true at the base to false at the after commit, and nothing more; T051350's row in this list replaces its row in line W2b's list; checked again with the lists of lines W2 and W2b at the same listing stop, and a row whose answer at the window-2 base is not the list's base answer admits nothing
   ```

2. **Part S, its regression line and its MET line,** as the revisions of 2026-12-04 and 2026-12-04b read them, read "the
   list of line W2" as the lists of lines W2, W2b and W2c together. Anything none of them holds stays a regression.

## How it reads, part by part

- **Part S.** As the revision of 2026-12-04b reads it, with line W2c beside lines W2 and W2b. The binding tables, slot
  orders and artifacts of the inputs accepted at both commits are judged as written: none of them is listed. T051350 is
  refused at both commits, its after list the one item 1 gives. The seven inputs that become accepted are admitted that
  move by row alone, as the revision of 2026-12-04b admits it, with no claim on their artifacts or binding tables.
- **Parts A, B, C, D, E, F, G, H, I and J.** Unchanged. This file admits nothing there.

## What this revision does not change

Every other line of the rule and of its nine earlier revisions: the commits and their conditions, the rule commit among
them, which stays `8b4e7d62`; the local machine; parts A to J; part S's population, configuration, completeness,
controls and comparison, its classes H, R and C, the revision of 2026-12-04's reading of class R under answer 43c and its
revised template `--checks` row under answer 43d; the corrections and admissions of the revision of 2026-12-04b,
T051350's predicted after answer apart; the row "the shared and slice tokenizers agree on the slice path's inputs",
listed in this bundle's README under the owner's answer 40c; window 1; "What this file does not decide"; JSD-0088's
deletion lists and its decisions; and the readings of the bundle's README, which stand as they were recorded.

**Not taken**, each the option of the owner's question that the owner did not choose, quoted with each answer above: for
answer 47a, "Lower `using` fully", "Lower it as const" and "Leave it a regression"; for answer 47b, "Rebuild 3 and 4 as
one"; for answer 47c, "Read class R as covering it" and "Report the source's strictness"; for answer 47d, "Use the spike's
walk exactly". **Not taken by this file:** renaming the rule commit; editing any earlier revision, the revisions of
2026-12-04 and 2026-12-04b among them, which stand as filed; a new registry code for answer 47a's refusal, where the
existing code 2304's meaning is the refusal's; refusing `await using` as well, which the library gives a binding kind of
its own; and listing classes H, R and C now, which the revision of 2026-11-16b takes from the window-2 base run's reports.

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
