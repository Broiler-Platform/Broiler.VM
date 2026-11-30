<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle SJL-15-001's area rule, revised on 2026-11-30 by the owner's answers of 2026-11-29 to the window-1 class questions: row NE1, MR2's byte-only move and rows EA0005 and EE0130 in part B's class F, and class P in either direction

**Written:** 2026-11-30, before any run this rule judges. It is filed on the branch `vm-w1-2026-11-29`, the branch whose
merge is to be window 1's after commit, as its first commit, before that merge, and so before the base or the after
commit of any part is taken, as bundle `sjl-13-002`'s revision of 2026-11-13 was filed ("filed on the branch whose merge
is to be this rule's after commit, before that merge"). The rule and its four revisions are on the default branch: the
rule and the revision of 2026-11-16's morning through the merge `0ddc146f` (Broiler-Platform/Broiler.VM#214), the
revision of that day's answer to decision D-census through the merge `626e4ed8` (Broiler-Platform/Broiler.VM#215), the
revision of 2026-11-23 through the merge `258e8596` (Broiler-Platform/Broiler.VM#222), and the revision of 2026-11-28
through the rule commit `8b4e7d62` (Broiler-Platform/Broiler.VM#235). The tools commit `0ef50e22`
(Broiler-Platform/Broiler.VM#237) and the pin commit `61a9c37f` (Broiler-Platform/Broiler.VM#239) exist; no base or
after commit of either window exists, and no run of any part of this rule has been taken. This file revises
[`decision-rule-area.md`](decision-rule-area.md) as that file's section "Revisions" requires ("A revision filed before
any run of the part it revises, the owner's answer to decision D-census among them, quotes this file whole and says
so"): it is a new dated file, it is filed before any run of the parts it revises, parts B, G and J, it quotes that file
whole at its end, and that file is not edited. The revisions
[`decision-rule-area-revised-2026-11-16.md`](decision-rule-area-revised-2026-11-16.md) at blob
`6fac0ec7d68b647b94b36415b4b6ee3df8547952`,
[`decision-rule-area-revised-2026-11-16b.md`](decision-rule-area-revised-2026-11-16b.md) at blob
`b8da705a25a7226aecb4bd4063c61ceea293b303`,
[`decision-rule-area-revised-2026-11-23.md`](decision-rule-area-revised-2026-11-23.md) at blob
`28a1b22a4b6b406bfa7b3b5d0474d0482cb36425` and
[`decision-rule-area-revised-2026-11-28.md`](decision-rule-area-revised-2026-11-28.md) at blob
`220c055e31a50451f03d08cabe4b200e5d6c1c43` stand as written, and none of them is edited.

**The rule commit, as the rule names it, stays the commit that carries all five files, `8b4e7d62`.** Unlike the
revisions of 2026-11-16b, 2026-11-23 and 2026-11-28, each filed before the tools commit existed, this revision does not
rename the rule commit: the tools commit exists, and its first condition reads "it descends from the rule commit;", so a
rule commit named after it would fail that condition and void every part ("A part whose base was taken at any other
commit, or whose commits fail those conditions, is void and is not judged."). The section "The commits" is otherwise
unchanged: the tools commit, the pin commit, each window's after commit and base, and their conditions read as the rule
and its revisions give them. This file is not one of the five files, and the rule's conditions name no commit that
carries it; it binds because it is filed in this directory before any run of the parts it revises, on the branch whose
merge is window 1's after commit, which every run of window 1 descends from. In this file, "this revision" is this
file.
**Owner:** the JavaScript profile owner, with the core architecture owner, as for the rule this file revises.
**Reviewer:** none; one person holds every role (EX-30), and this revision does not claim that anyone independent has
read it.

**Whose choice it is.** Each change below is the owner's own answer of 2026-11-29, given in chat before any run of
window 1, to a question the session put; none is taken under the owner's direction of 2026-10-18, and so none is a
JSD-0088 decision entry. JSD-0088 gets a dated note naming this file. The answers, quoted verbatim, each with the
question asked, the option chosen and its text, and the options not taken:

- **Answer 22**, quoted verbatim from the session's record of the owner's answers:

  > Asked (2026-11-29, in chat, before any run of window 1; header "NE1 names"): "Broiler.VM's SJL-15.3 (window 1) makes this family's slice lowering read Broiler.JS's shared semantic model. The correspondence's row NE1 (named-evaluation names) has no class in bundle sjl-15-001's rule, so any function name that moves would read as a part B regression. Broiler.JS names two such inputs: an anonymous class with a static element at a computed key (JSC-238), and `[(a) = function () {}] = []`, which this family names "a" and the specification does not. The model also names `using` declarations and auto-accessor fields, which it calls readings beyond the edition. Neither input has been probed. The records reserve this class to you. How should window 1 treat these names?" Chosen: "Add NE1 to class F (Recommended)", whose text was: "A dated rule file, filed on the window-1 branch before any run, with the rule commit kept at 8b4e7d62, admits an input accepted at both commits whose artifact differs only in a function name because the lowering reads the model's NamedEvaluation name. It is listed with row, place and decoded difference. Names beyond the edition are listed under the same row. Parts G and J compare a moved twin or workload against the after arm's own hash, as for class P. JSC-238 gets a dated note." Not taken: "Keep this family's naming" (window 1 does not read the model's names; a dated note on row NE1 and JSD-0088), "No class" (any name that moves is a part B regression).

- **Answer 23**, quoted verbatim from the session's record of the owner's answers:

  > Asked (2026-11-29, in chat, before any run of window 1; header "Class P"): "In bundle sjl-15-001's rule for window 1, class P admits artifact moves only where "the model's fact is narrower than the base binder's approximation". Three model facts are wider in places. FF4 (separate variable environment) is wider for many functions with parameter expressions. FF3 (the `arguments` need) and FF5 (direct-eval reach) are wider in arrows' parameters and for an arrow's direct `eval`. As written, those wider moves would be regressions. How should class P read them?" Chosen: "Admit either direction (Recommended)", whose text was: "A dated rule file before any run, with the rule commit kept at 8b4e7d62: class P admits a difference where the model's fact and the base binder's differ in either direction. Each is listed as now, part A's verdict is unchanged, and parts G and J already read class P." Not taken: "Keep the skip as policy" (keep the lowering's FF4 skip where no artifact moves; needs a second computation D-precision rejects), "As written" (a wider move is a regression).

- **Answer 24**, quoted verbatim from the session's record of the owner's answers:

  > Asked (2026-11-29, in chat, before any run of window 1; header "MR2 bytes"): "In Broiler.VM's window 1, correcting H19 (correspondence row MR2) changes a module body unit's flags for modules accepted at both commits. That is a byte difference with no outcome move. Bundle sjl-15-001's class F admits a byte-only move like that only for row AB1, so as written each such module is a regression. How should it be treated?" Chosen: "Admit like AB1 (Recommended)", whose text was: "A dated rule file before any run (rule commit kept at 8b4e7d62) adds MR2's byte-only move to class F, listed with the decoded flag. Parts G and J compare such a twin or workload against the after arm's own hash and list it." Not taken: "As written" (each such module is a regression).

- **Answer 25**, quoted verbatim from the session's record of the owner's answers:

  > Asked (2026-11-29, in chat, before any run of window 1; header "Refusals"): "With window 1, Broiler.VM refuses where the library refuses, which its binder does not today. The cases are eval code using `arguments` from a class field initialiser (EA0005, PerformEval step 11.h) and `arguments` in an arrow's parameters in a field. The seven E6 lines from your answer 20 are among them. Broiler.JS's bundle sjl-13-001 classifies those seven `accepted`. This family holds no E6 result for them, and answer 20 did not rule which is right. This family reports EA0005 at no place (0:0), the library at a real place; precedent (sjl-13-001's N14 and F29) says that move needs a class F row. The library also places `export * as` at another token. As written, an accepted-to-refused move outside classes F and T, or a moved place, is a regression. How should these be treated?" Chosen: "Admit by row (Recommended)", whose text was: "A dated rule file before any run (rule commit kept) adds to class F, per row (EA0005; EE0130's arrow-parameter reach), an input accepted at the base and refused after with that row's code, and an input refused at both whose EA0005 moves from 0:0 to the library's place, each listed with the spec step. The `export * as` place stays a regression unless listed the same way. sjl-13-001's classification is left as written." Not taken: "Probe first" (the rehearsal reads the seven lines first; decides nothing), "The seven lines only" (admit only the seven E6 lines by row), "As written" (any such move or moved place is a regression).

Question Q-W1-5 of the session's plan, whether parts G and J read a twin or workload that moves for a class F byte row
as class P's are read, is not asked now: it is asked only if a rehearsal of window 1, which decides nothing, shows a
twin or a workload moving for a class F row. Each answer above is a revision filed before any run of the parts it
revises, and so, by the rule's section "Revisions", not weaker evidence.

## What changed

1. **Part B, its rule block, class P (answer 23).** The line that begins "P precision (correspondence rows FF3, FF4,
   FF5) - an input accepted at both commits, the same outcome, whose artifact differs only because the model's fact is
   narrower than the base binder's approximation:" now begins "P precision (correspondence rows FF3, FF4, FF5) - an
   input accepted at both commits, the same outcome, whose artifact differs only because the model's fact and the base
   binder's approximation differ, in either direction:", and after its three kinds, "an arguments object no longer
   materialised where the base's binder needed one only for a mention of eval; a function body's variable environment
   created or not where the model's fact and the base binder's differ; a function no longer treated as direct-eval
   contaminated for a mention of eval that is not a direct call", it adds "; and each of these where the model's fact is
   the wider, an arguments object materialised, a variable environment created or a function treated as direct-eval
   contaminated where the base binder's approximation did not". The rest of the line, "each listed with its row, the
   function's place and the decoded difference (the instructions and records that move), and the input's verdict in
   part A unchanged where it is a test262 input", is unchanged.
2. **Part B, its rule block, class F (answers 22, 24 and 25).** The line as the revision of 2026-11-23 gives it, "F a
   correction of this family by one of the rows LB1, MR2 and the dynamic function's goals (H20, H19, H18) - an input
   whose outcome or first diagnostic moves for that row's reason; each listed with its row; and by row AB1 (JSD-0088's
   decision D-ab1) - [...]", keeps every word, and three clauses are added after it:

   ```rule
     F (continued, the owner's answers of 2026-11-29) - and by row NE1 (named-evaluation names, answer 22) - an input accepted at both commits whose artifact differs only in a function name because the lowering reads the model's NamedEvaluation name, listed with the row, the place and the decoded difference, a name beyond the edition (a using declaration's or an auto-accessor field's) listed under the same row; and by row MR2's byte-only move (answer 24) - an input accepted at both commits, the same outcome, whose artifact differs only in a module body unit's flags because the lowering reads the model's top-level await (hand-off H19), listed with the row and the decoded flag; and by row (answer 25), for rows EA0005 (eval code using arguments from a class field initialiser, PerformEval step 11.h) and EE0130's arrow-parameter reach (arguments in an arrow's parameters in a field) - an input accepted at the base and refused after with that row's code, and an input refused at both commits whose EA0005 moves from no place (0:0) to the library's place, each listed with the row and the specification step
   ```

   Its regression line's first clause, "any byte difference of an input accepted at both commits outside P and class
   F's row AB1" (as the revision of 2026-11-23 gives it), now reads "any byte difference of an input accepted at both
   commits outside P and class F's rows AB1, NE1 and MR2's byte-only move"; its clauses "an outcome that moves outside F
   and T" and "a diagnostic difference outside F, T and S7" are unchanged in words, class F now including the rows
   above.
3. **Part B, its ordering line (answer 25).** "no ordering, template or position class: the model's declarations are in
   source order, as the binder's were, and the library places every early error at the place the binder placed it" now
   ends "[...] at the place the binder placed it, but for row EA0005's move from no place (0:0) to the library's place,
   which class F lists by row". The place the library gives an `export * as` diagnostic, at the `as` token, is not
   admitted: this file lists no row for it, so a moved place for it stays a regression, as answer 25's chosen option
   reads ("The `export * as` place stays a regression unless listed the same way").
4. **Part G, its admitted classes (answers 22 and 24).** "admitted difference classes: none; a twin whose artifact moves
   by part B's class P is listed, and must still give the base's verdict at each ceiling tried" now reads "admitted
   difference classes: none; a twin whose artifact moves by part B's class P, or by class F's row NE1 or MR2's byte-only
   move, is listed, and must still give the base's verdict at each ceiling tried; one that moves by class F's row NE1 or
   MR2's byte-only move is compared against the after arm's own hash, as class P's".
5. **Part J, its condition (answers 22 and 24).** "condition: as bundle sjl-13-001's part J's, except that at window 1 a
   workload whose artifact moves by part B's class P is compared against the after arm's own hash in its A/A lane, and
   listed" now reads "[...] except that at window 1 a workload whose artifact moves by part B's class P, or by class F's
   row NE1 or MR2's byte-only move, is compared against the after arm's own hash in its A/A lane, and listed".

## How it reads, part by part

- **Part B.** A difference is admitted only where its input is listed with its row and the difference is of the class
  named; a move for any other reason, or of an input not listed, is judged as the rule judged it. Class P now reads FF3,
  FF4 and FF5 in either direction: the model's separate-variable-environment fact (FF4), wider than the base binder's
  for many functions with parameter expressions, and the `arguments` need (FF3) and direct-eval reach (FF5), wider in
  arrows' parameters and for an arrow's direct `eval`, are class P where they move an accepted input's bytes, each listed
  as before. Class F's row NE1 and MR2's byte-only move are bounded as class P and row AB1 are, by the decoded
  difference: a difference the row names that the decoded bytes do not show is a regression. Class F's rows EA0005 and
  EE0130 admit an outcome move from accepted to refused with that row's code, and EA0005's move of place; each other
  outcome or diagnostic move is judged as the rule judged it.
- **Part A.** Unchanged. No answer adds a part A class: a test262 variant whose verdict moves for row NE1, for MR2's
  byte-only move or for rows EA0005 and EE0130 is judged by part A as written, its classes C1 (LB1, MR2, the dynamic
  function's goals and PN1's timing), ED (row AB1) and C4; class P's input "verdict in part A unchanged where it is a
  test262 input" is unchanged, as answer 23's chosen option reads ("part A's verdict is unchanged").
- **Part G and part J.** A twin or a workload whose artifact moves by class P, by row NE1 or by MR2's byte-only move is
  compared against the after arm's own hash and listed, as the chosen options of answers 22 and 24 read ("Parts G and J
  compare a moved twin or workload against the after arm's own hash, as for class P"; "Parts G and J compare such a
  twin or workload against the after arm's own hash and list it"). Row AB1's line in those parts is unchanged: "a twin
  or a workload whose artifact moves for row AB1 is read under those parts as written" (the revision of 2026-11-23).
  Rows EA0005 and EE0130 move outcomes, not accepted artifacts, and are read under those parts as written.
- **Part H.** Its test262 files admit part A's classes only, and are unchanged. A `--checks` row part H names that the
  window's merge revises is listed "where part B's classes P, F, T and S7 name the change", class F now including the
  rows above.
- **Part E.** Unchanged. Its class C1 admits "a vector whose verdict is difference or classified-divergence at the base
  and match after, listed with its row of the correspondence", and no answer here changes it.
- **Parts S, C, D, F, I.** Unchanged. Sub-population B4 and the census admit no class at window 1, and part S admits
  nothing at window 1.
- **Bundle `sjl-13-001`'s classification** of the seven E6 lines that answer 20 names is Broiler.JS's and is left as
  written, as answer 25's chosen option reads ("sjl-13-001's classification is left as written").
- **JSC-238** (an anonymous class with a static element at a computed key) gets a dated note in
  `src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md`, as answer 22's chosen option reads ("JSC-238 gets a
  dated note").

## What this revision does not change

Every other line of the rule and of its four revisions: the commits and their conditions, the rule commit among them,
which stays `8b4e7d62`; the local machine; part A whole; part B's population, configuration, completeness, controls and
comparison, its classes T and S7, its row AB1 and its window-2 and B4 lines; parts S, C, D, E, F, H and I; part G's and
part J's other lines; window 2; "What this file does not decide"; JSD-0088's deletion lists and its decisions.

**Not taken**, each the option of the owner's question that the owner did not choose, quoted with each answer above:
for answer 22, "Keep this family's naming" and "No class"; for answer 23, "Keep the skip as policy" and "As written";
for answer 24, "As written"; for answer 25, "Probe first", "The seven lines only" and "As written". **Not taken by
this file:** renaming the rule commit to a commit after the tools commit, which would fail the tools commit's first
condition and void every part; and a separate docs merge before window 1's base carrying this file, which bundle
`sjl-13-002` also did not take ("Not taken: "a separate docs merge before the base"") and which would add a condition
to "The commits" after the tools commit exists.

## The rule it revises, quoted whole

The quote below is [`decision-rule-area.md`](decision-rule-area.md) at blob
`2ddc5203f61bf0a470e51f53fc7917990c1f3f26`, as the Broiler.VM commit that files this revision holds it, each line
prefixed with `> ` (an empty line with `>`), as the earlier revisions quote it. Those revisions are not quoted whole:
they stand as written beside this file, and this file replaces no line of any of them but the lines it quotes above.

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
