<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# JSD-0083 - The shared syntax library and the wide path: SJL-13's area verdict, sub-area by sub-area, and the owner's decisions of 2026-10-26

**Status:** Decided 2026-10-26.
- **All five sub-areas are accepted**, each under X1 to X7 on its own (decision D4):
  - **(T)** the tokenizer (rows T);
  - **(P)** the parser and its tree (rows P);
  - **(N)** positions (rows N);
  - **(D)** diagnostics and the parse-time early errors (rows D and B);
  - **(R)** the request, its switches, limits and providers (rows R).
  They are one library, so a refusal of any of them would have been a refusal of SJL-13.
- **They move to a new library, `Broiler.ECMAScript.Frontend`**, in the Broiler.JS repository, the home (decision
  D6), under the contract [JSD-0080](0080-the-shared-frontend-contract-and-the-in-place-preparation.md) recorded. The
  syntax half reports the grammar and every early error either engine's parser reports at parse time today, sorted
  row by row by a stage table in the home (decision D10). The engines keep their admission, their ceilings, their
  rendering and their policies, as parameters of the request or in their own code.
- **This family's wide path parses with it in two steps** (decision D19): at step 1 an adapter builds `JsSyntax` from
  the shared tree, so the lowering is unchanged and `JsParser` is deleted, with the binder's copies of the checks the
  library now makes (decision D20); at step 2 the lowering, the numeric admission and the binder read the shared tree,
  and the adapter and `JsSyntax` go. Registry revision 19 is minted at step 1's first commit (decision D12).
- **ADR 0011's refusal of "a shared syntax tree or parser" does not reach the library**, by the scope reading that ADR
  0014 records (decision D5).
- **The owner's decisions D2 to D39 of 2026-10-26 are recorded**, under the owner's direction of 2026-10-18. Where the
  correspondence's findings F1 to F32, or the stage table's items S1 to S4, showed a recommendation's text to be wrong
  or incomplete, it was decided again the same day and is recorded as revised, with the text it replaces quoted: D7,
  D10 to D18, D20, D21, D23, D25, D26, D28 and D39. No new decision number was needed. D41 and D44 to D47, which bind
  SJL-14, were revised the same day in answer to findings, and are recorded here as those answers.
- **Decision D1 is a reading of the owner's words of 2026-10-25**, recorded as a reading and not as a decision taken
  under the direction.
- **This family's corrections are named before any run**: rows T6, T7, T8, T13, T16, T24d to T24f, P05a, P15b, P31,
  D32 and D40, made by step 1. The corrections of this family that SJL-13 does not make are handed on (hand-offs H18
  to H21), and every correction of Broiler.JS is SJL-14's (hand-off H22).
- Nothing in this profile changes with this record. The library is SJL-13.2's, the cut-overs are SJL-13.3's own
  changes, and this record is what they apply.
- *(Added 2026-10-27.)* **The owner's decisions D-asi and D-t24 of 2026-10-27 are recorded**, under the same
  direction, in section "The owner's decisions of 2026-10-27". SJL-13.2's first runs of the `syntax` vectors found
  them. Row **P16b**, automatic semicolon insertion in a for statement's head, joins the correspondence as a correction
  of Broiler.JS that SJL-14 answers, and P16 is narrowed to the rest of automatic semicolon insertion; rows T24b and
  T24f record Broiler.JS's answer where `;` or the end of input follows the regular-expression literal, with the same
  classes. No sub-area's verdict, no other row's class and no correction of this family changes, and no clause of
  "Falsified if" is met.
- *(Added 2026-11-03.)* **X6's Broiler.JS half is completed** by a dated note under X6, at SJL-14.1 (SJL-13's plan's
  decision D40), member by member from SJL-14's `dispositions.md` in Broiler.JS. SJL-14 files no verdict of its own:
  this record's X1 covers Broiler.JS's front end. No sub-area's verdict, no row's class and no decision of this record
  changes.
- *(Added 2026-11-09.)* **The owner's three decisions of 2026-11-09 are recorded**, the owner's own dated choices
  and not ones taken under the direction of 2026-10-18, in dated notes on decisions D11 and D15, on the table "The
  corrections step 1 makes, and how each is shown" and on "What this rejects, and why". Bundle `sjl-13-001`'s part B
  gains a bounded class N for the place and code of a refused input's one diagnostic, and the correspondence gains
  rows **P37** and **D64**, two corrections of this family that step 1 makes, which the rule's part A kind (F) and part
  B class F name beside the rows above. No sub-area's verdict changes, and no clause of "Falsified if" is met: its
  first clause, a corpus input the classification does not explain, is read from runs the rule judges, and the
  pre-check that found `T052945` and row D64's inputs is not one; rows P37 and D64 and class N are filed before any
  such run, so the classification explains those inputs when it is first applied.
- *(Added 2026-11-09, later that day.)* **The owner's four decisions of 2026-11-09's second round are recorded**, the
  owner's own dated choices, asked and answered that day, in dated notes on decisions D11, D15 and D21, on the table
  "The corrections step 1 makes, and how each is shown" and on "What this rejects, and why": "One true text per code",
  "Exempt and record", "Rows + class F" and "Widen N narrowly". Each shared code renders one text that states its own
  condition, and the texts `JsParser` gave each site retire. Bundle `sjl-13-001`'s part F compares the sources the
  library accepts and lists those it refuses, and the slice path's acceptance of strict `\8` and `\08` is recorded as
  a known defect of this family, handed with the slice path's half of row T33 to SJL-15.4 as hand-off H25. The
  correspondence gains rows **T33**, **P38** and **P39**, three corrections of this family that step 1 makes and that a
  test262 file reaches. Part B's class N takes, in its kind (code), a binder
  diagnostic of a row of any stage at exactly the library's place. The rule's second revision of that day,
  [`decision-rule-area-revised-2026-11-09b.md`](../../../../docs/evidence/sjl-13-001/decision-rule-area-revised-2026-11-09b.md),
  carries the three rule changes. No sub-area's verdict changes. This record reads no clause of "Falsified if" as
  met: its first clause is read from runs the rule judges, which the pre-check is not, and the rows and the widening
  are filed before any; on its fourth, the note on decision D21 gives this record's reading, which is not the owner's
  decision and which the owner is asked to confirm.
- *(Added 2026-11-10.)* **Step 1's cut-over record is [JSD-0087](0087-the-wide-path-parses-with-the-shared-syntax-library.md)**, decision D3's second record: registry revision 19, the
  frontend's admission, the wide path on the library, the corrections step 1 makes and the deletion list, with
  JSC-326 and bundle `sjl-13-001`'s exclusion EX-133. Four dated notes of that day extend this record: on decision
  D11, that its texts were applied, and that JSE1315 keeps the validator's own message under decision D7; on decision
  D20, that the binder's checks of `syntax` rows that were lines of members that stay are named by row and not
  registered in I5, which bundle `sjl-13-001`'s area rule writes into its part D by its revision of 2026-11-10; and on
  decision D21, that its reading of "Falsified if"'s fourth clause is accepted under the owner's standing direction of
  2026-10-18. The readings on D20 and D21 are accepted under that direction, not answered by the owner. No sub-area's
  verdict, no row's class and no decision's deletions change, and no clause of "Falsified if" is met.
- *(Added 2026-11-14.)* **Step 2 is built**, on its branch `sjl-13-3-step2`, cut from the default branch's `389b55c`
  (Broiler-Platform/Broiler.VM#205), not yet merged. The third item above reads "at step 2 the lowering, the numeric
  admission and the binder read the shared tree, and the adapter and `JsSyntax` go". On the branch they do, with the
  admission walk, and `JsSyntax.cs` and `JsFrontendAdapter.cs` with its parts are deleted and registered in rule I5.
  Step 2's cut-over record is [JSD-0087](0087-the-wide-path-parses-with-the-shared-syntax-library.md)'s dated note of this date, decision D3's note at step 2,
  with JSC-328 and bundle `sjl-13-002`'s exclusion EX-135. Dated notes of this date on X6 and on decisions D15, D19
  and D20 say what step 2 did against each. Bundle `sjl-13-002`'s runs are taken after the merge. No sub-area's
  verdict, no row's class and no decision's deletions change, and no clause of "Falsified if" is met.
- *(Added 2026-11-15, at the records after step 2's evidence merged.)* **Step 2 is merged, and its evidence with it.**
  The item above reads "**Step 2 is built**, on its branch `sjl-13-3-step2`, cut from the default branch's `389b55c`
  (Broiler-Platform/Broiler.VM#205), not yet merged" and "Bundle `sjl-13-002`'s runs are taken after the merge". The
  branch merged as `467ad7c3` (Broiler-Platform/Broiler.VM#206, observed), one true merge whose first parent is
  `389b55c9`: it is bundle `sjl-13-002`'s after commit, and `389b55c9` its base. The bundle's runs were taken after
  that merge, and its evidence merged as `1e8f648b` (Broiler-Platform/Broiler.VM#207, observed); its README judges
  step 2's parts in its section 4 and names, in its section 6, the readings the rule does not settle, each taken under
  the owner's standing direction of 2026-10-18 and none the owner's own dated answer. The notes of 2026-11-14 on X6 and
  on decisions D15, D19 and D20, each headed "on its branch `sjl-13-3-step2`, not yet merged", describe the branch that
  merged as `467ad7c3`, and are left as written. This record's settling condition, clauses 4 to 9 judged on bundles
  `sjl-13-001` and `sjl-13-002`, waits on SJL-13's exit reading, which reads both bundles. No sub-area's verdict, no
  row's class and no decision's deletions change, and nothing is accepted.
- *(Added 2026-11-15, later, at SJL-13's exit reading and SJL-13.5.)* **SJL-13's exit reading is taken, and SJL-13.5
  is filed.** The item above reads "This record's settling condition, clauses 4 to 9 judged on bundles `sjl-13-001` and
  `sjl-13-002`, waits on SJL-13's exit reading, which reads both bundles." Bundle `sjl-13-002`'s section 10 reads
  SJL-13's clauses 4 to 10 met on both bundles, and the settling condition reads met on the bundles, as the note under
  "Settling condition" says. Decision D33 is applied by the profile's
  [JSC-329](../roadmap.corrections.md#jsc-329): JS-2's ledger row reads closed on the bundles, `[FULL]` and
  `In progress`, not accepted. Decision D34 is applied by [JSC-330](../roadmap.corrections.md#jsc-330): the profile's
  ledger holds a JSB-1 row, judged on bundle `sjl-13-001`'s two wide-lowering rows, read met and not accepted. No
  sub-area's verdict, no row's class and no decision changes, and nothing is accepted.

**Date:** 2026-10-26.

**Owner:** the JavaScript profile owner.

**Co-signers:**
- the Broiler.JS maintainer, as the owner of the home and of the other engine;
- the verification-boundary owner, as the holder of
  [JSD-0014](0014-the-source-front-end-and-the-verification-boundary.md)'s decision 1, which decision D33 reads;
- the conformance owner, as the holder of the diagnostic registry ([JSD-0009](0009-the-diagnostic-registry-and-the-position-encoding.md)),
  which decision D12 revises;
- the Broiler.Unicode maintainer, for the identifier classes the library reads through the request's provider
  (decision D8).

**All five roles are held by one person** (EX-30), and this record does not claim that anyone independent has read
it.

**Milestone:** the programme's SJL-13, work package SJL-13.1, with SJL-13.0's start.
- The same verdict is recorded in Broiler.JS's shared-libraries plan, `docs/roadmap/SharedLibraries.md`, section
  "Area verdicts", with that repository's half of the decisions that bind it (D6 to D17, D25, D26 and D28), by these
  numbers. It is filed in Broiler.JS's own change, on its branch `sjl-13-1-js`, and is observed until it merges; the
  ledger names its merge commit when it has. *(Note of 2026-11-01: it merged into Broiler.JS's default branch in
  Broiler-Platform/Broiler.JS#1081 as `238069ab8150858a112461b42b95c1f49c1f4eb1`, observed, which stands here for the
  branch, as the programme ledger's SJL-13.1 entry asked; the ledger's entry of 2026-11-01 names it. The stage table's
  SHA-256 there is the one this record names at `684667e2`.)* The same change carries the stage table
  (`Broiler.ECMAScript/docs/frontend/stages.tsv`), the parse corpus's classification and the home's rule.
- **SJL-13 started before SJL-12, SJL-3 and SJL-7, which it waits on, met their gates**, at the owner's words of
  2026-10-25, which the programme ledger's SJL-13.0 entry records and reads (decision D1). SJL-13 may not meet its
  gate before SJL-12, SJL-3 and SJL-7 meet theirs. This record moves no gate.

**The owner's words of 2026-10-25.** The owner wrote: "Continue with the remaining SJL milestones". The programme
reads them as the choice to start SJL-13, and the same words, read the same way, start SJL-14 and SJL-15 when each
files its own start entry (JSD-0081's decision D2). That is a reading of words, recorded as one (decision D1).

**The owner's direction.** On 2026-10-18 the owner wrote: "Please do all recommended decisions and skip waiting for
review." This record reads it in two parts, as JSD-0080, JSD-0081 and JSD-0082 did:
- each decision SJL-13's plan leaves open is taken as the plan recommends it, and recorded below as the owner's
  decision, dated 2026-10-26, the day it is filed. The correspondence's findings F1 to F32 and the stage table's items
  S1 to S4 were each answered the same day, as recommended: by a revision of the decision a finding bears on, or as a
  record only;
- the programme proceeds through SJL-13's work packages without pausing for the owner between them.

**The direction changes no rule of the programme.**
- `Accepted` still needs review (the ledger's update rule 7), so nothing of SJL-13 is accepted by it.
- SJL-13 still may not meet its gate before SJL-12, SJL-3 and SJL-7 meet theirs.
- Rules still come before runs. Bundles `sjl-13-001` and `sjl-13-002`'s rules, and the home's, are committed before
  any code they judge.
- **Three kinds of entry are not taken under it**: the start (decision D1), which is a reading of the owner's words;
  the owner's own choice on SJL-14's measurement clause, which SJL-D-23's note of 2026-10-20 reserves and which
  SJL-14.1 puts to the owner; and each publication of the shared stream (decision D30).

**Names.**
- **Decisions.** "Decision Dn" is always this record's. Another record's decision is named with its record, as in
  "JSD-0080's decision D27". The numbers are those of SJL-13's plan, which numbers D1 to D74 across SJL-13 to SJL-16;
  this record files D1 to D39, and the revisions of D41 and D44 to D47 that the findings required. D40 to D56 are
  SJL-14's, filed by Broiler.JS's SJL-14 section at SJL-14.1; D57 to D66 are SJL-15's and D67 to D74 SJL-16's, filed
  by their first work packages; a reference to one of them here names that later decision.
- **Rows.** The correspondence's rows are named by their letters: T for sub-area (T), P for (P), N for (N), D and B
  for (D) (B01 to B34 are the binder's checks), R for (R). Its section D's lists are named D-a to D-h, and its
  sub-rows `D12-1` to `D12-10` and `D18-1` to `D18-7` are decision D12's and decision D18's lists.
- **Findings.** F1 to F32 are the correspondence's findings against the plan and the records, in its section "What the
  rows find against the plan and the records". S1 to S4 are the items the stage table's step reported.
- **Hand-offs.** H1 to H24 are the rows of the correspondence's hand-off table, which this record carries (section
  "The hand-offs"). *(Noted 2026-11-09, later that day: H1 to H25, since H25 was added then.)*
- **Steps.** A step of SJL-13 is named by its work package, SJL-13.0 to SJL-13.6. SJL-13.2's library is taken in six
  stages, one merge each: **a**, the skeleton and the request; **b**, the tokenizer; **c**, the tree and the parser;
  **d**, the diagnostics and the parse-time early errors; **e**, the limits, determinism and fuzzing; **f**, the
  done-when, whose merge is the library commit. SJL-13.3 has two cut-over steps, **step 1** and **step 2**, each one
  merge; step 1's first commit is **the registry commit**, and **the tools commit** lands before step 1's base
  (decisions D27 and D35). SJL-13's plan is held in no repository, so its task numbers appear here only where a
  decision quotes its text.
- **Rules.** "Bundle `sjl-13-001`'s rule" is this family's
  [`decision-rule-area.md`](../../../../docs/evidence/sjl-13-001/decision-rule-area.md), for step 1; "bundle
  `sjl-13-002`'s rule" is [its step 2 rule](../../../../docs/evidence/sjl-13-002/decision-rule-area.md); "the home's
  rule" is Broiler.JS's `docs/evidence/sjl-13-001/decision-rule.md`.
- **Classes.** C1 to C5 are the classes of the programme's comparison templates
  ([`validation.md`](../../../../docs/javascript-shared-libraries/validation.md) section 4). R, R2, S1 and S3 to S8, F
  and L are the classes of part B of bundle `sjl-13-001`'s rule; (R), (G), (B) and (F) the kinds of its part A's C1.
  *(Noted 2026-11-09: part B's classes also include L2, which the rule's revision of 2026-11-02 adds, and N, which
  its revision of 2026-11-09 adds; the sentence above was left as it reads when each was added.)*
- **Paths.** A line number is the line at `4cf9ca4` in this repository and at `d6795fc8` in Broiler.JS, as the
  correspondence gives them.

---

## Context

The area's design is the programme's
[`areas/frontend.md`](../../../../docs/javascript-shared-libraries/areas/frontend.md), and its contract is JSD-0080's,
filed at SJL-12.1: an immutable parse request with goals, switches, the inherited context of eval code, proposal flags,
a lexer extension, limits and providers; a tree with full spans and raw facts and no desugaring; diagnostics with
stable codes and message identifiers; determinism, no ambient state, limits checked before the stack is. Two earlier
records bear on it:
- [JSD-0081](0081-regular-expressions-move-to-broiler-regex-under-its-owner-conditions.md)'s decision D18 placed this
  family's literal validation on Broiler.Regex's validate entry from SJL-11.4, behind the seam JSD-0080's decision D41
  names for SJL-13 (decision D7);
- [JSD-0063](0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md) re-scoped milestone JS-2 to "the general
  front end is the shared frontend", which SJL-13's bundles settle (decision D33).

**The correspondence is from code, and every row whose answer no retained run already held was run.** It reads:
- this family at **`4cf9ca4`**, the default branch after SJL-9.1's records, whose product code is SJL-12's after
  commit `1de3af6`'s;
- Broiler.JS at **`d6795fc8`**, whose parser is SJL-12's after commit `c29d653f`'s and whose compiler changed in four
  merges since;
- the early-error catalogue at SHA-256 `7a9109b0db685df98a7327cd95b9337cc538337f834fe4f22692b249058aa4f1`, the mapping
  and the registry at revision 18, the parse corpus at manifest SHA-256
  `1c5342104766f14d0c17d950537e4ed078a0c438c3652f8c65bff8c6c347e9cc`, test262 `ccaac100`, and ECMA-262 ES2026 at
  `tc39/ecma262@0248456c` as this family archives it.

Each probe was run once in each engine, serially, from one Release build of each in a scratch worktree: this family
through the slice compiler's `--parse-corpus` mode (sub-populations B1, B3 and B4), the conformance root and the
command-line root; Broiler.JS through its shell and SJL-12's parse-corpus tool (entries P and K). Where bundle
`sjl-12-001`'s after baselines already held an answer, the row cites them instead.
[`correspondence.md`](../../../../docs/evidence/sjl-13-001/correspondence.md), which this record's change retains in
bundle `sjl-13-001` with every probe, both engines' answers and its analysis tables
([`correspondence-runs/`](../../../../docs/evidence/sjl-13-001/correspondence-runs/)), names every member by file and
line and every row with its class. Where a run disagreed with the reading, the code was read again and the row states
what the run showed.

**The default branches after the pinned revisions**, and no move reaches a row:
- this family's is `4cf9ca4`, the head read and run;
- Broiler.JS's moved to `8a95076c` (Broiler-Platform/Broiler.JS#1079) while the correspondence was written. That
  merge changes `ForLoopPreparation.cs`, two compiler tests and the changelog: a label of a C-style `for (using …)` or
  `for (await using …)` loop now labels the loop. The catalogue, the scanner, the parser, `SyntaxValidation.cs` and
  every other early-error site are byte-identical at both heads, and no probe input and no corpus input holds such a
  loop, so no row's Broiler.JS answer can differ there; no probe was run again.

**The stage table and the classification** are Broiler.JS's, filed in its SJL-13.1 change (observed at `684667e2` on
its branch `sjl-13-1-js`, cut from `8a95076c`, where the stage table's SHA-256 is
`3c9c49d97162650a48acfeec33b3d1d084dddda6bf649ad648c2e5ff1f1ce6a6`; both were first committed at `70bc4899`, and
`684667e2` fills the stage table's goal rows' compiler-only and lazy cells and three of this family's site cells, the
classification changing only in the digest it records; *note of 2026-11-01:* the change merged as `238069ab`,
Broiler-Platform/Broiler.JS#1081, where the stage table has the same SHA-256):
- `Broiler.ECMAScript/docs/frontend/stages.tsv` gives every catalogue row its stage under decision D10, `syntax`,
  `request`, `engine` or `semantics`, with each engine's stage and site re-read at the heads above, whether Broiler.JS
  checks a `syntax` row only in its compiler and whether lazily, and the catalogue cells that no longer hold
  (decision D28). Its only `request` row is EX0023; its `engine` rows are the engine-only Policy and Limit rows,
  EX0021 among them;
- `scripts/frontend/classify_parse_corpus.py` writes `docs/evidence/sjl-13-001/classification/`: for each corpus
  input, variant and configuration (V, this family's request; J, Broiler.JS's), the expected outcome at the syntax
  half, the rows whose shared codes may come first, and the reason (decision D26). Two runs are identical, and every
  parse-negative test262 file and every engine-origin input has a row or a reason.

**What the correspondence found:**
- **Every row is classified**, in seven classes: same; a correction of this family; a correction of Broiler.JS; a
  correction of both; implementation-defined; engine policy, a parameter of the request; engine-kept (admission,
  ceilings, rendering and each engine's own surfaces). No row's class is unknown.
- **This family's corrections that step 1 makes**: the slice tokenizer's template scans on the wide path (T6, T7, T8),
  white space inside an escape's digits (T13), strict legacy octal in object keys and class elements (T16), a
  regular-expression token after `for await (…)`, after a prefix update and after `await` used as an identifier (T24d
  to T24f), an import-attribute key that is an identifier name (P05a), a parenthesised nested assignment target (P15b),
  an assignment rest property whose target is a literal (P31), `new.target` in a class field initialiser (D32), and a
  reserved word as an import specifier without `as` (D40).
- **Corrections of this family that SJL-13 does not make**: the dynamic function's goals (P26, D61, H18), the
  top-level-`await` reading of an async arrow (P32 item 10, H19), `continue` to an outer label of a label set (D30,
  H20), and the regular-expression validator's errors (R19, H21). *(Noted 2026-11-09, later that day: and the slice
  path's two defects that step 1 leaves, T33's exception and its acceptance of a strict directive's `\8` and `\08`,
  H25.)*
- **`JsParser` emits base codes of split rows**, at sites that serve one rule and at sites that serve several (section
  D-b, findings F1 and F2), and **its parse-stage lists are cascades**, not all errors (rows D04 and D05, finding F9).
- **The binder's checks of `syntax` rows are listed member by member** (section D-d, finding F14), and Broiler.VM's
  binder still refuses `L1: L2: while (c) { continue L1; }`, which Broiler.JS accepts since #1075 (section D-e, D30).
- **The left-operand gap is wider than bundle `sjl-12-001` recorded**: four shapes, not two (row R14, finding F18).
- **Every stub of the plan's surveys and critics in the five sub-areas was reproduced or refuted by a run** or by the
  code, never carried over, and every item earlier records labelled SJL-13 has a hand-off (H1 to H17).

## The scope reading of ADR 0011's standing refusal (decision D5)

[ADR 0011](../../../../docs/adr/0011-source-level-profile-contract.md)'s standing refusals include "A shared syntax
tree or parser - Refused permanently." and "Lexing, source positions, diagnostic formatting - Waits for a second text
front end." `Broiler.ECMAScript.Frontend` is literally a shared tokenizer, parser, syntax tree and diagnostics, the
first library of the programme that is, so this record states the reading instead of leaving it implicit.
[ADR 0014](../../../../docs/adr/0014-shared-javascript-libraries.md) records the scope reading that decision SJL-D-8
(a) took, and the programme's governance row V13 and route MVP-16 carry it: the refusals concern a component shared
between Broiler.VM's profiles or placed in the core namespace. The frontend is neither. It is an engine-neutral
library outside Broiler.VM, admitted for one profile family's compiler (decision D29), so the refusals do not reach it,
and they stand unchanged for what they refuse. ADR 0011's table is not edited.

## The gate, sub-area by sub-area

### (T) The tokenizer

**X1 - met.**
- **This family**: `SliceTokenizer`, which the wide path and the slice path both construct, the wide path with
  structured templates and HTML-like comments set from the goal; `JsParser` re-reads some lexical facts (template
  cooking, escaped reserved words, strict legacy octal).
- **Broiler.JS**: `FastScanner` with `CharExtensions`, read on demand by `FastTokenStream`; some lexical rules are
  checked by the compiler's `SyntaxValidation`.
- Both read Broiler.Unicode's lexical classes and `NumericLiterals.Evaluate`.

**X2 - met.**
- **Same:** T1, T2, T3, T4, T5, T10, T11, T14, T15, T17, T20, T24g, T24h, T25, T27, T29, T32.
- **Corrections of this family:** T6, T7, T8, T13 (the wide path; the slice path keeps T13 until SJL-15.4, H23).
- **Corrections of Broiler.JS:** T12, T19, T21, T23, T24a, T24b, T24c, T24i, T26, T28.
- **Corrections of both:** T16, T24d, T24e, T24f.
- **Implementation-defined:** T9, T31.
- **Engine policy, a parameter:** T18 (the `m` suffix, the lexer extension), T22, T30 (HTML-like comments).

### (P) The parser and its tree

**X1 - met.**
- **This family**: `JsParser`, which builds the immutable records of `JsSyntax.cs`; the binder, the numeric admission
  and the lowering read that tree.
- **Broiler.JS**: `FastParser` over `FastTokenStream`, building the `Ast` package's tree, some of whose members the
  compiler sets afterwards; `FastScopeItem` declares names as the parse goes.
- **Neither engine parses the dynamic function's parameters and body under their own goals** (FormalParameters and
  FunctionBody); the contract's request carries both goals, and the library implements them for whichever engine
  routes `CreateDynamicFunction` through them (P26; H18 for this family, SJL-14 for Broiler.JS).

**X2 - met.**
- **Same:** P01, P03, P05d, P05e, P06b, P08, P16, P17, P25, P35.
- **Corrections of this family:** P05a, P15b.
- **Corrections of Broiler.JS:** P02, P05c, P07, P09, P10, P11, P12, P13, P14, P15a, P18, P21, P22, P23, P24.
- **Corrections of both:** P26 (handed on, H18), P31.
- **Engine policy, a parameter:** P06a, P19, P20.
- **Engine-kept:** P04, P05b, P27, P28, P29, P30, P32, P33, P34, P36. P32 holds every fact `JsParser` computes into
  `JsSyntax`, which the adapter rebuilds (decision D15); its item 10, the top-level-`await` reading of an async arrow,
  is a correction of this family that SJL-15's model makes (H19). P33 holds the facts `FastParser` computes that
  Broiler.JS's compiler reads, which SJL-14's bridge rebuilds.
- *(Note of 2026-10-27, decision D-asi.)* **Corrections of Broiler.JS** gains **P16b**, automatic semicolon insertion
  in a for statement's head; the list above, "P02, P05c, P07, P09, P10, P11, P12, P13, P14, P15a, P18, P21, P22, P23,
  P24", is read with P16b among them. **P16** stays under **Same**, narrowed by the correspondence's dated note to
  automatic semicolon insertion outside a for statement's head.

### (N) Positions

**X1 - met.**
- **This family**: `SliceToken`'s line, column, offset and end; the spans `JsParser` gives each node and each
  diagnostic; the binder's node spans. The lowering writes them into the artifact's position table and source text.
- **Broiler.JS**: `FastToken`'s `Span` and `SpanLocation`s, carried into the `Ast` tree and into
  `FastParseException`'s message.

**X2 - met.**
- **Same:** N1, N2, N3, N4, N5, N6, N7, N8, N16, N17, N20, N21.
- **Corrections of Broiler.JS:** N11, N25, N26.
- **Implementation-defined:** N10, N12 and N24, where each engine anchors a lexical, a parse and a binder refusal
  (the library takes this family's places, decision D15; Broiler.JS's message positions change under SJL-14's class
  M); N27, positions in the dynamic function's assembled text.
- **Engine policy, a parameter:** N13.
- **Engine-kept:** N9, N14, N15, N18, N19, N22, N23.

### (D) Diagnostics and the parse-time early errors

**X1 - met.**
- **This family**: `SliceSourceDiagnostic`s with registry codes from five stages, the tokenizer, `JsParser`, the
  numeric admission, the binder and the lowering, each of which stops the unit; the binder holds the early errors
  SJL-12.6 moved out of the lowering.
- **Broiler.JS**: one `FastParseException`, or a `SyntaxError`, from its parser, or later from `SyntaxValidation`,
  `FastCompiler.EarlyErrors`, the `Visit*` methods or `DirectEvalSupport`.

**X2 - met.**
- **Same:** D12-1, D12-2, D12-5 to D12-9, D31, D43 to D45, D47, D48, D50 to D54, D56 to D60, D62; the binder's checks
  B01 to B05, B07 to B20, B22 to B24 and B26 to B34.
- **Corrections of this family:** D30 (handed on, H20), D32.
- **Corrections of Broiler.JS:** D33 to D39, D41, D42, D46, D55, D63; B06, B21.
- **Corrections of both:** D40, D49, D61 (handed on, H18).
- **Implementation-defined:** D02, D05 (the stages' order and a stage's order, fixed for the library by decision D11).
- **Engine policy, a parameter:** D03 (the cap), D04 (first-error or all-errors, decision D11), D12-10, D18-4, D18-6,
  D18-7, B25 (the regular-expression validator, decision D7).
- **Engine-kept:** D01, D06 to D09, D12-3, D12-4, D18-1 to D18-3, D18-5.

### (R) The request, switches, limits and providers

**X1 - met.**
- **This family**: the public `SliceParseOptions`, with `JsParser`'s constructor arguments and the tokenizer's
  settings beside it; eval code carries six request flags; the parse runs on `CompilationStack`'s thread.
- **Broiler.JS**: `FastParserOptions`, by value since SJL-12.5, built from `JSCompilationOptions` by four presets; the
  direct-eval context travels as call-site constants and through `JSEngine.Current`; the parse runs on
  `CompilationStack` or on the caller's stack, with `StackSegment`'s hop.
- **The limits are an adoption** (X1): Broiler.JS checks no nesting or tree depth today and survives deep input
  through stack segmentation; it takes the contract's limits by JSD-0080's decision D27, and its inputs past the bound
  become listed refusals at SJL-14 (class C3).

**X2 - met.**
- **Same:** R02, R03, R06, R07, R08, R17, R22, R23, R25 to R28, R30, R31, R33.
- **Correction of this family:** R19 (handed on, H21).
- **Corrections of Broiler.JS:** R20, R24, R36.
- **Implementation-defined:** R13 (the tree-depth bound), R14 (the left-operand gap, decision D14).
- **Engine policy, a parameter:** R04, R05 (top-level `await`, decision D10), R09 (the proposal flags, decision D17),
  R10, R12 (the nesting bound), R16, R18.
- **Engine-kept:** R01, R11, R15, R21, R29, R32, R34, R35.

### X3 - neutral contract, all five sub-areas

- **What the library takes and answers.** It takes a request of text, a goal, switches, the inherited context of eval
  code, a proposal flag per form, the lexer extension, limits and providers; it answers an immutable tree with full
  spans and raw facts, side tables ordered by source position (decision D10), and diagnostics with a shared code, a
  message identifier with arguments, a phase and a span (decision D11). No engine type, no coercion, no property
  access.
- **A refusal is data.** Every refusal is a diagnostic, in the library's order, the first one only when the request
  asks for the first error (decision D11).
- **Limits are explicit**: the nesting depth a parameter with each engine's default, the tree depth a constant of the
  library derived with the stack it requires (decision D14).
- **Providers, not dependencies**: Broiler.Unicode's `IUnicodeTables`, required (decision D8); a regular-expression
  validator interface each engine supplies (decision D7); and an optional `WorkCharge` (decision D32), passed null by
  both engines at SJL-13: the work is linear in the source with bounded constants, and this family charges a
  compilation before the compiler runs.

### X4 - no edge between the engines, none into Broiler.VM

`Broiler.ECMAScript.Frontend` references `Broiler.ECMAScript.Algorithms` (literal values) and
`Broiler.Unicode.Algorithms` (identifier classes), which SL1 already admits (decision D6), and no `Broiler.Regex`
(decision D7), neither engine and nothing in this repository. Neither engine references the other.

### X5 - boundaries hold

- **No platform regular-expression API and no culture enter the library.** The literal's validity comes through the
  provider (decision D7); the home's SL rules and this family's rule I2 hold the rest.
- **No ambient state and no mutable statics** (SL2), and determinism over runs and threads (SL9, and the parse corpus's
  determinism in the home's rule, decision D25).
- **No frontend in a compiler-free root.** The library is admitted for `Broiler.VM.Profile.JavaScript.Compiler` only,
  and rule I3 keeps it out of `JavaScript.ExecutionOnly` and `JavaScript.Android` (decision D29, SJL-13.4).
- **Native AOT compatible**: the home's Native AOT probe runs the `syntax` vectors (decision D25).

### X6 - the deletion lists, per engine (decision D20)

- **This family, at step 1**: `JsParser`; `SliceTokenizer`'s wide-only members (the structured-template mode, its
  nesting limit, `SliceTemplate`, `SliceSubstitution` and their tables); the binder's `CheckRegExp`, which leaves for
  the provider (decision D7); and every binder check of a row the stage table assigns `syntax`, member by member: the
  correspondence's B03 to B07, B10 to B15, B17 to B20, B25 to B31 and B34. **Kept**: B16 (EE0018) and B21 (EE0054),
  whose rows are `semantics`, and B33, which also refuses EE0171 (`semantics`); the library refuses EE0182 first, so
  EE0182 has no member of its own. Each `BinderAdmitted` assertion of the lowering that mirrors a deleted check stays,
  as the lowering's guard. `JsParser.DefaultBindingName` and `StarName`, which the binder and the lowering read, move
  to `JsSyntax.cs`; `SawTopLevelAwait` becomes the adapter's, by `JsParser`'s rule. `SliceTokenizer` stays for the
  slice path and the census until SJL-15.4.
- **This family, at step 2**: `JsSyntax` and the adapter; the two constants move to the lowering's module code, and
  `SawTopLevelAwait` becomes the lowering's.
- **Broiler.JS, for SJL-14**: SJL-14.5's list as decision D41 reads it (`FastParser`, `FastScanner`,
  `FastTokenStream`'s scanning code, `FastKeywordMap`'s table, `CharExtensions`' scanner members, `RegExpValidator`
  and the parser's half of `FastScope`; the two token re-scans of `SyntaxValidation` and `DirectEvalSupport`), and the
  disposition of every public type it empties (SJL-D-25), which exists only from SJL-14.1. **A dated note on this
  record at SJL-14.1 completes Broiler.JS's half member by member from SJL-14's `dispositions.md`** (SJL-13's plan's
  decision D40), so that the gate roadmap section 5 applies has its Broiler.JS half on record before SJL-14's code.

*(Note of 2026-11-03, at SJL-14.1, decision D40.)* **Broiler.JS's half of X6, member by member.** X6's Broiler.JS line
above read "SJL-14.5's list as decision D41 reads it (`FastParser`, `FastScanner`, `FastTokenStream`'s scanning code,
`FastKeywordMap`'s table, `CharExtensions`' scanner members, `RegExpValidator` and the parser's half of `FastScope`; the
two token re-scans of `SyntaxValidation` and `DirectEvalSupport`)"; this note reads `FastScanner` as its scanning code,
by D50 (the public type stays as an obsolete facade), and adds what D41, D50 and D51 also delete: the division
fallback, the braced-escape decoding and the parenthesis-balance patch (each as D51 orders it), the direct-eval prefix
with the two places that skip it, and the test-only switch. It is taken from
SJL-14's `docs/evidence/sjl-14-001/dispositions.md` in Broiler.JS, written at Broiler.JS's `33d3093b` from a
PublicApiGenerator listing of `Broiler.JavaScript.Ast` and `Broiler.JavaScript.Parser`, with every public type and
member of both assemblies in its `dispositions.tsv`. The file is filed in Broiler.JS's own change, merged in
Broiler-Platform/Broiler.JS#1100 as `d8f146026bd69d2182be9d3c7aa9b85e016179c6` (observed). *(Corrected 2026-11-15, at
the records after SJL-13's step 2's evidence merged: the sentence read "on its branch `sjl-14-1-records`, and is
observed until it merges; the programme ledger names its merge commit when it has" after "filed in Broiler.JS's own
change,", which did not move when it merged on 2026-11-03, as it should have.)*
Decisions D40 to D56 and D64 are SJL-14's, the owner's under the owner's direction of 2026-10-18 (of 2026-11-03, but
D41 and D44 to D47, of 2026-10-26 as revised in this record), recorded in Broiler.JS's
`docs/roadmap/SharedLibraries.md`, section "Broiler.JS on the shared syntax library (SJL-14)"; this
note applies D50 and D51 and the revised D41 above. Lines are those at `33d3093b`, under `Broiler.JS/`.

The deletion list, applied at SJL-14's cut-over, which SJL-14's clause 2, revised on 2026-11-03 before any evidence,
judges ("The implementations on SJL-14.5's deletion list are absent; the public names SJL-D-12 (i)'s adapter keeps
stay only as obsolete facades over the bridge."):
- **`FastParser` and its partial files** (`Broiler.JavaScript.Parser/`): `FastParser.cs` and its partial files
  `ArrayExpression`, `AssignmentLeftPattern`, `Block`, `Class`, `Decorator`, `DoWhile`, `Export`, `Expression`,
  `ForStatement`, `Function`, `Identifier`, `IfStatement`, `Import`, `Literal`, `NextExpression`,
  `NonDeclarativeStatement`, `ObjectLiteral`, `Parameters`, `Program`, `PropertyName`, `SingleExpression`,
  `SingleMemberExpression`, `SinglePostfixPrefixExpression`, `Statement`, `Switch`, `Template`, `VariableDeclaration`,
  `WhileStatement` and `WithStatement`: every member they declare. The public `FastParser` keeps its facade members
  over the bridge: `ParseProgram`, `ParseModule`, the constructors, `Options`, `Location`, `PreviousToken`,
  `BeginUndo`, `Combine`, `ExpectStringLiteral`, `Export`, `NonDeclarativeStatement`, `variableScope` and
  `StreamLocation`.
- **`FastScanner`'s scanning code** (`FastScanner.cs`): the cursor and its state (`position`, `line`, `column`,
  `templateParts`, `templateBraceDepth`, `templateBraceDepthStack`, `templateCookedInvalid`, `nextToken`,
  `lastToken`, `lastSignificantToken`, `parenIsStatementHead`, `lastCloseParenEndedStatementHead`, `SaveCursor` :265,
  `RestoreCursor` :268, `Peek` :295 and :314, `Next` :304, `ConsumeAndNext` :324, `Consume` :337, `CanConsume` :370
  and :394, `CanConsumeNext` :382); the readers (`ReadToken` :407, `_ReadToken` :415, `ScanEscaped` :776,
  `ScanUnicodeCodePointEscape` :1002, `HexDigit` :1040, `HexDigitValue` :1067, `ReadTemplateString` :1147,
  `ReadSymbol` :1216, `ReadCommentsOrRegExOrSymbol` :1222, `SkipMultilineComment` :1601, `SkipSingleLineComment`
  :1660, `ReadString` :1679, `ReadIdentifier` :1723, `ReadIdentifierEscape` :1788, `ReadNumber` :1846); the
  classifiers (`IsWhiteSpace` :206, `IsIdentifierStart` :210, `IsIdentifierPart` :214, `OpensStatementHead` :220,
  `IsHtmlOpenCommentStart` :762, `IsHtmlCloseCommentStart` :768, `IsHashbangStart` :997); `Unterminated` :94,
  `UnexpectedCharacter` :114, `NoBigIntWidth` :1844 and `State.CommitIdentifier` :2042. The public `FastScanner`
  keeps `Text`, `YieldIsKeyword`, the constructors, `Location`, `Options`, `Token`, `ConsumeToken`, `Push`,
  `Unexpected` and `State` with its members as facade members.
- **`FastTokenStream`'s scanning code** (`FastTokenStream.cs`): the scanner it drives (`scanner` :16, `furthest`
  :68) and the internal `Unexpected` :19, `UnexpectedStatement` :38 and `LineTerminator` :97. Its public members stay
  as facade members over the bridge's token chain.
- **`FastKeywordMap`'s table**: the switch table of `IsKeyword` (`FastKeywordMap.cs:14`, the table from `:44`).
  **No remnant**: the `m` suffix arrives through the library's extension parameter (decision D17). `Instance` and
  `IsKeyword` stay as facade members.
- **`CharExtensions`' scanner members** (`CharExtensions.cs`): `FromCodePoint` :9, `HexValue` :17, `IsDigitPart`
  :40 and `IsLineTerminator` :90, all internal; the public class, which has no public member, stays as an obsolete
  facade.
- **The parser's half of `FastScope`** (`FastScope.cs`, `FastScopeItem.cs`): `FastScope.Push` :12; `FastScopeItem`'s
  `Variables` :9, `annexBFunctionNames` :17, `varDeclaredNames` :27, `MarkVarDeclaredName` :33, `HasVarDeclaredName`
  :44, `AddAnnexBName` :51, `GetAnnexBNames` :66, `HasLexicalBinding` :82, `DeclaresVariable` :91, `AddVariable` :94
  (with its refusals, the sites of EE0040, EE0062, EE0168, EE0169 and EG0004) and `GetVariables` :237. Nothing
  outside the parser reads `FastScope`: the compiler reads `HoistingScope`, which the bridge synthesises from the
  library's side tables (decision D44). Both public types stay as obsolete facades.
- **`RegExpValidator`** (`RegExpValidator.cs`): the whole class, `IsValid` :18 and its helpers to
  `NormalizeUnicodePropertyEscapes` :964. **`DecodeBracedUnicodeEscapes`** (`FastScanner.cs:1048`, called at `:1502`)
  and **the parenthesis-balance patch** (`FastScanner.cs:1463-1492`). Each is deleted if SJL-11.5 has landed when the
  cut-over merges, and otherwise relocated behind the request's regular-expression provider (decision D51).
- **The division fallback** (`FastScanner.cs`, in `ReadCommentsOrRegExOrSymbol` :1222, the speculative
  regular-expression scan that falls back to division, `:1230-1281` and `:1340-1356`): deleted (JSD-0081's decision
  D22, row S9).
- **The two token re-scans and the direct-eval prefix** (decision D41 as revised above): `SyntaxValidation`'s
  `ContainsLegacyOctalLiteral` (`Broiler.JavaScript.Compiler/SyntaxValidation.cs:369`, called at `:35`);
  `DirectEvalSupport`'s `ContainsStrictReservedWordUsage` (`DirectEvalSupport.cs:743`, called at `:704`); and the
  `"use strict";` prefix (`DirectEvalSupport.cs:127-128`) with the two places that skip the prefixed statement,
  `TryEvaluateInertProgram` :451 (its `injectedStrictDirective` parameter, called at `:147`) and
  `TryGetSingleStatement` :561 (called at `:530`). `FastCompiler.EarlyErrors`' own `ContainsLegacyOctalLiteral`,
  which reads the tree, is not a re-scan and stays until SJL-15.5.
- **The test-only switch** of decision D43, an internal member of the compilation options and a hidden flag of the
  shell, added with the bridge and removed at the cut-over.
- **What remains of `NumberCoercion`**: nothing. It was deleted at SJL-3.5; at `33d3093b` only a comment in an
  integration test names it.
- **Not deleted at SJL-14**: the rest of `SyntaxValidation`, `FastCompiler.EarlyErrors`, `FastFunctionScope` and
  `FreeNameScan`, which SJL-15.5 deletes when the compiler moves to the shared tree (decision D41), and the `Ast` and
  `Parser` packages, which stay as obsolete adapter packages until their removal version.

The dispositions of the public types it empties (SJL-D-25, applied by decision D50):
- **`Parser`: every public type and member is an obsolete facade over the bridge**, removal version `1.0.0`,
  `FastScope` and `FastScopeItem` among them, keeping every member SJL-12's parse-corpus tool and the downstream
  consumers use and throwing today's exception types, `FastParseException` for a refusal. The one exception is
  `FastTokenStream.UndoMark()`, which keeps its obsolete mark of SJL-12.5 with no removal version until a consumer
  check is recorded (JSD-0080's decision D20; SJL-D-25 (c)).
- **`Ast`: every tree type is obsolete**, removal version `1.0.0`, built by the bridge from the shared tree, and
  `TokenTypesExtensions` with them.
- **`Ast`'s non-tree types move to `Broiler.JavaScript.Expressions`** with their namespaces and a `[TypeForwardedTo]`
  in `Ast`, unmarked (SJL-D-25 (a)): `StringSpan` with `StringSpan.CharEnumerator`, `StringSpanReader`, `ArraySpan<T>`
  with its `Enumerator`, `IPropertyAccessor`, `IPropertyValue`, `UnaryOperator`, `TokenTypes`,
  `CancellableDisposableAction`, `RegExpUnicodeValidator` and `FastParseException`. **`FastParseException` departs
  from decision D50's list**, which does not name it: `Runtime` catches it (`Broiler.JavaScript.Runtime/CoreScript.cs:109`,
  `JSException.cs:265`), so obsoleting it would mark a type the runtime uses, which D50's reason excludes. The internal
  Unicode tables in `Ast` have no public surface and move with their readers, with no forwarder.
- The marks carry one diagnostic identifier, suppressed by one `NoWarn` in Broiler.JS's root `Directory.Build.props`
  until SJL-15.5. `docs/public-api.md` records the dispositions at the cut-over, which Broiler.JS's rule's part H
  checks against `dispositions.md`, and its part K searches for every item of the deletion list.

Each deleted member of this family is registered in rule I5 in the change that deletes it (bundle `sjl-13-001`'s
rule, part D).

*(Noted 2026-11-13, at SJL-13.3's step 2, before any of its runs.)* **Where step 2's facts are computed.** X6's line
for this family at step 2 reads "`JsSyntax` and the adapter; the two constants move to the lowering's module code, and
`SawTopLevelAwait` becomes the lowering's." This record reads "becomes the lowering's" as the compiler assembly's
post-parse code over the shared tree, by `JsParser`'s rule: the admission walk, `JsAdmissionWalk`, computes the
top-level-`await` fact and the BigInt values, and a side table keyed by the shared tree's nodes holds strictness. None
of the three is computed in `JsCompiler`'s own files. The two constants move to the lowering's module code as the line
says, and the deletion list does not change. The reading is taken under the owner's standing direction of 2026-10-18
("Please do all recommended decisions and skip waiting for review") and recorded as the owner's dated decision under
it, not as the owner's own dated answer. Bundle `sjl-13-002`'s
[`README.md`](../../../../docs/evidence/sjl-13-002/README.md) records it among its readings taken before any run
(reading 7), with that rule's "The lowering computes from the shared tree, by `JsParser`'s rules, every fact the
adapter computed at step 1" read the same way, and decisions D15 and D20 carry notes of this date that read their "the
lowering's at step 2" so. Not taken: "compute them in `JsCompiler`'s own files", as the line's text reads.

*(Noted 2026-11-14, at SJL-13.3's step 2's records, on its branch `sjl-13-3-step2`, not yet merged.)* **This family's
step 2, deleted.** X6's line for this family at step 2 reads "`JsSyntax` and the adapter; the two constants move to the
lowering's module code, and `SawTopLevelAwait` becomes the lowering's", and the paragraph after the list reads "Each
deleted member of this family is registered in rule I5 in the change that deletes it". On the branch, `JsSyntax.cs`
and `JsFrontendAdapter.cs` with `JsFrontendAdapter.Expressions.cs`, `JsFrontendAdapter.Functions.cs` and
`JsFrontendAdapter.Modules.cs` are deleted; the constants are `JsCompiler.DefaultBindingName` and
`JsCompiler.StarName`, in the lowering's module code, `JsCompiler.Modules.cs`; and the top-level-`await` fact is the
admission walk's, as this section's note of 2026-11-13 reads "becomes the lowering's". Members of types that stay go
with them: `JsCompiler.FindConstructor` and `JsCompiler.Unwrapped`, whose code moved to `JsTreeFacts`, a file step 2
adds. Rule I5 registers the deleted types by type and those members by member, and names the kinds its reader does
not read in its register's paragraph for SJL-13.3's step 2, as decision D20's note of 2026-11-13 reads it. The rows
land on the same branch as the deletion, in a later commit before its one merge, so in the change that deletes them.
[JSD-0087](0087-the-wide-path-parses-with-the-shared-syntax-library.md)'s dated note of this date lists them. The deletion list does not change.

### X7 - owners accept

The JavaScript profile owner, the Broiler.JS maintainer, the verification-boundary owner, the conformance owner and
the Broiler.Unicode maintainer accept all five sub-areas, and record decisions D2 to D39 under the owner's direction
of 2026-10-18. One person holds the roles (EX-30).

## Every row, classified

Each row is in one class, as the correspondence's section "The rows by class" puts it, and the gate's X2 above lists
them sub-area by sub-area. **What the decisions of 2026-10-26 add to the classes:**
- **Rows in one class with a second class for some inputs**, as the correspondence's notes say: P06a (engine policy
  for the call forms' positives; a correction of Broiler.JS for the negatives under the flag, decision D17); P32
  (engine-kept, but its item 10, a correction of this family that SJL-15's model makes, H19); T15, T27, P08, D12-2,
  D12-7, D31, D44, D45, D51 to D54 and D59, the same in outcome, with Broiler.JS refusing only in its compiler (stage E:
  the stage table's matter, and SJL-14's classes E and T, decision D45); D46 and D55, the same in outcome, with a
  correction of Broiler.JS on some inputs.
- **D30** stays a correction of this family that SJL-13 does not make (H20): the rows it holds are `semantics`, and no
  parser checks jump targets (finding F30). The catalogue's "both" for EE0082, EE0137, EE0166 and EE0176 is stale
  (decision D28).
- **D40** is a correction of both, read from the run: Broiler.JS accepts a reserved word as an import specifier
  without `as` too (finding F19); its Broiler.JS half is SJL-14's (decision D45's K10).
- **R24** is a correction of Broiler.JS, read from the run: `eval('super()')` in a base-class constructor is admitted at
  Broiler.JS's parse and fails when it runs (decision D44).
- **Every correction of Broiler.JS** is SJL-14's, listed in its `corrections.md` (decision D45, H22).

## The corrections step 1 makes, and how each is shown

Bundle `sjl-13-001`'s part A, kind (F), and part B, class F, name exactly these rows (decision D25, findings F19 and
F32). No test262 file reaches any of them, so part A's kind (F) is expected to list nothing.

| Row | What step 1 corrects | How it is shown |
|---|---|---|
| T6 | `#!` and `-->` right after a substitution's `${` | the `syntax` vectors (part H's C1) and the correspondence's probes |
| T7 | the template-end scan and HTML-like comments in a substitution | the same |
| T8 | the template-end scan's regular-expression-or-division guess | the same |
| T13 | ASCII white space inside `\x` and `\u` escapes, on the wide path | the same; the slice path keeps it until SJL-15.4 (H23) |
| T16 | strict refusal of legacy octal and non-octal decimal literals in object keys and class element names | the same |
| T24d, T24e, T24f | a regular-expression literal after a `for await (…)` head, after a prefix `++` or `--`, and after `await` used as an identifier | the same |
| D32 | `new.target` in a class field initialiser at function depth 0 | the same |
| P31 | an assignment rest property whose target is an object or array literal | the same |
| P15b | a parenthesised nested target that is not a simple target, in a cover grammar | the parse corpus (part B's class F), which holds inputs of it |
| P05a | an import-attribute key that is an identifier name not starting with a letter | the correspondence's probes only: only the Module goal reaches it |
| D40 | a reserved word as an import specifier written without `as` | the correspondence's probes only: only the Module goal reaches it |

*(Noted 2026-11-09: the owner's two decisions "Correction row + class F" of 2026-11-09, recorded under decision D15.)*
This section's first sentence reads "Bundle `sjl-13-001`'s part A, kind (F), and part B, class F, name exactly these
rows" and its second "No test262 file reaches any of them, so part A's kind (F) is expected to list nothing." Two rows
join the table, and the rule's revision of 2026-11-09 names them in both places:

| Row | What step 1 corrects | How it is shown |
|---|---|---|
| P37 | a `new` whose operand begins with a `new` with an argument list and goes on to another argument list, at once or after property accesses or tagged templates, which `JsParser` read with that list as a call inside the operand | the parse corpus (part B's class F, its artifact bytes in B1 to B3): `T052945` |
| D64 | the module-request path's missing early errors: `JsCompiler.Requests` never ran the binder, so it accepted a module the specification makes an early error | the parse corpus (part B's class F, an outcome move in B5): `T040801`, `T042027` and `T041820` among them |

`T052945` is a test262 file and reaches row P37, but both readings of its `new` throw the TypeError it asserts, and
the conformance root compiles the module tests of row D64's inputs through `JsCompiler.Compile`, whose binder refuses
them at the base; so part A's kind (F) is still expected to list nothing.

*(Noted 2026-11-09, later that day: the owner's decision "Rows + class F" of that day's second round, recorded under
decision D15.)* The note above ends "so part A's kind (F) is still expected to list nothing", and this section's
second sentence reads "No test262 file reaches any of them". Three rows join the table, each reached by a test262 file
that fails at the base, and the rule's second revision of 2026-11-09 names them in part A's kind (F) and part B's class
F:

| Row | What step 1 corrects | How it is shown |
|---|---|---|
| T33 | a regular-expression literal whose body ends with a backslash at the end of the text, on which this family's tokenizer threw `ArgumentOutOfRangeException` where it should report 2006 | test262 (part A's kind (F)): `test/staging/sm/RegExp/7.8.5-01.js` |
| P38 | an arrow function's concise body in a `for` statement's head, which `JsParser` read with `in` admitted | test262 (part A's kind (F)): `test/staging/sm/statements/arrow-function-in-for-statement-head.js` |
| P39 | a comma expression as a computed property name, which `JsParser` read as an Expression where the specification has an AssignmentExpression | test262 (part A's kind (F)): `test/staging/sm/class/compPropNames.js` |

Two rows already in the table are reached by a test262 file too, which the same pre-check moved from failing at the
base to passing: T24f by `test/staging/sm/async-functions/await-in-arrow-parameters.js` and P15b by
`test/staging/sm/expressions/destructuring-pattern-parenthesized.js`, each failing at the base in the correspondence's
VT (its F19, as its note of 2026-11-09, later that day, reads it). So part A's kind (F) is now expected to list the
variants of those five files, each with its row, and nothing else, as the rule's second revision of 2026-11-09 says
(its item 2); the sentences quoted above, "No test262 file reaches any of them" and "so part A's kind (F) is still
expected to list nothing", no longer hold. Row T33's correction is the wide path's alone: the slice path keeps
`SliceTokenizer` until SJL-15.4 (hand-off H25).

**Corrections of this family that SJL-13 does not make**, each handed on and admitting nothing in either of SJL-13's
bundles: P26 and D61, the dynamic function's goals (H18); P32's item 10, the top-level-`await` reading of an async
arrow at a module's top level (H19); D30, `continue` to an outer label of a label set (H20); R19, the
regular-expression validator's errors (H21, SJL-11.4). *(Noted 2026-11-09, later that day, with the owner's decisions
"Rows + class F" and "Exempt and record" of that day's second round: two defects of the slice path that step 1 leaves
join these, handed on as H25 to SJL-15.4, which rebuilds the slice path: `SliceTokenizer`'s exception on a
regular-expression literal whose body ends with a backslash at the end of the text, the slice path's half of row T33,
and `SliceParser`'s acceptance of a strict directive with a legacy octal or non-octal decimal escape, `\8` and `\08`
(the catalogue's EE0004; decision D21's note of that day).)*

## The hand-offs

H1 to H17 are the items earlier bundles and records labelled SJL-13, each reassigned with its source; H18 to H24 are
what the correspondence hands to later work. Line numbers are at the heads the correspondence names. *(Noted
2026-11-09, later that day: H25, added then with the owner's decisions "Rows + class F" and "Exempt and record" of that
day's second round, is one more, so H18 to H25 are what the correspondence hands on.)*

| Hand-off | Source | What | Where it goes | Why |
|---|---|---|---|---|
| H1 | Broiler.VM `docs/evidence/sjl-1-001/README.md:55` | `07.5` read as 7.5 | closed | settled at SJL-3.4 (`src/Broiler.VM.Profile.JavaScript/docs/decisions/0066-the-profile-on-the-shared-number-conversions.md:94-97`); both engines refuse it through the library (T17) |
| H2 | Broiler.VM `docs/evidence/sjl-3-001/README.md:269` | the front end's escape and template scans: `SliceTokenizer` (3), `JsParser.ScanSubstitution` (1) | `ScanSubstitution`: closed (removed at SJL-12.6). The three `SliceTokenizer` reads are the `HexNumber` parses `VMT:1180`, `:1196`, `:1723`, which carry T13's defect: the wide path stops using them at step 1; the slice path keeps them until SJL-15.4 | the milestone keeps the slice tokenizer until SJL-15 (`docs/javascript-shared-libraries/milestones/sjl-13-shared-syntax-and-vm.md:69-71`) |
| H3 | Broiler.VM `docs/evidence/sjl-5-001/README.md:248`, `:258-261` | the tokenizer's code-point read (`CodePointAt` `VMT:2984`), its escapes, the lexical `WhiteSpace` predicate | WhiteSpace: closed (the owner's since SJL-7.4, T1). CodePointAt and the escape readers: off the wide path at step 1; SJL-15.4 for the slice path | as H2 |
| H4 | Broiler.JS `docs/evidence/sjl-3-001/README.md:211-215` | U+0085 as white space in the lexer | closed | settled at SJL-7.5 (`JSS:429-431`, T1); the SharedLibraries note of 2026-10-16 already says so |
| H5 | Broiler.JS `docs/evidence/sjl-5-001/README.md:317` | the lexer's code-point reads and its identifier and escape tests (`FastScanner` 10, `CharExtensions` 3) | SJL-14 | SJL-13 does not change Broiler.JS's front end. T12 (`_` in IsDigitPart and HexValue) is one of these tests |
| H6 | Broiler.JS `docs/evidence/sjl-7-001/README.md:176` | the decimal-digit lookahead after `?.` and `.` | SJL-14 | the member is `_ReadToken`, now `JSS:679` and `:703` (the bundle's line numbers are stale); T19 |
| H7 | Broiler.JS `docs/evidence/sjl-7-001/README.md:576` | eight lines of the scanner and `CharExtensions.IsLineTerminator` | SJL-14 (the lexer); `JSUnicode.IsLineTerminator` is the owner's | T2 |
| H8 | Broiler.JS `docs/roadmap/SharedLibraries.md:335` | the tagged-template path's trimming of a raw segment | SJL-14 | T28 (K3) |
| H9 | Broiler.JS `docs/roadmap/SharedLibraries.md:1381-1390`, JSD-0081 D22 | DecodeBracedUnicodeEscapes and the parenthesis patch; the division fallback | SJL-11.5 (else SJL-14) for the first two; SJL-14 for the fallback (S9) | T26, T25, T24i |
| H10 | Broiler.VM `docs/javascript-shared-libraries/areas/numbers.md:173`, `milestones/sjl-3-number-conversion-pilot.md:286` | literal scanning, diagnostics and strict-mode checks stay in each front end until SJL-13 and SJL-14 | consistent: Broiler.VM's move with step 1, Broiler.JS's at SJL-14 | T16's corrections land with those moves |
| H11 | Broiler.VM `src/Broiler.VM.Profile.JavaScript/docs/decisions/0071-the-profile-on-the-shared-text-algorithms.md:107-108` | "`JsParser.IsWellFormed`, the compiler's early error on a lone surrogate in an export name, which the correspondence assigns to SJL-15" | **SJL-13**, not SJL-15: the library's check of EE0178 (`JSE1619`, mapped to 2101 within meaning, `frontend-mapping.tsv:290`), a `syntax` row by D10 because both parsers refuse it at parse time (`VMJP:1402-1417` through `ModuleExportName` `:1439`; Broiler.JS `FastParser.Import.cs:186-200`, called at `:126`, `FastParser.Export.cs:105`, `:244`). Broiler.VM's site goes with `JsParser` at step 1 (D20, X6, I5); Broiler.JS's at SJL-14's W2. Its row is D56. The second caller, `ModuleSpecifier` `VMJP:1468-1495` (`:1477-1483`, the export-name text copied), refuses EX0029, an `engine` row: its owner after step 1 is F6's | baseline T041637, T041712, T041720, T041722, T041724 (B1 2101, P and K refused: agree); JSD-0071's sentence is stale from step 1 (F31) |
| H12 | Broiler.VM `…/decisions/0065-number-conversion-moves-to-the-shared-algorithms-library.md:66` | literal *scanning* divergences left "until SJL-13 and SJL-14": Broiler.JS's `strict-non-octal-decimal`, `legacy-octal-fraction`, `empty-exponent`, `bigint-fraction`; Broiler.VM's `vm-legacy-octal-fraction` | **only `strict-non-octal-decimal` survives**, and it is **SJL-14's** (K1; T16): Broiler.JS `scripts/conformance/number-divergences.txt:20-25` at `d6795fc8` (vectors `numbers/literal/0082`, `0084`, `0088`, `0090`). The other three of Broiler.JS were retired at corpus revision 5 (Broiler.JS `docs/evidence/sjl-3-001/engine/retired-divergences.tsv`), Broiler.VM's at revision 6 (Broiler.JS `docs/evidence/sjl-4-001/engine/retired-divergences.tsv`, three rows): **closed** | T16, T17, H1; JSD-0065:66 is a stale statement: its dated note is SJL-14.1's |
| H13 | Broiler.VM `…/decisions/0070-text-algorithms-move-to-the-shared-algorithms-library.md:272` | "Sharing the lexers' and the regular expressions' white space: SJL-13, SJL-14 and SJL-11 own them" | **T's, and the sentence holds.** The lexers already read one predicate, Broiler.Unicode's `WhiteSpace` (SJL-7.4 and SJL-7.5: `JsCompilerUnicode.cs:48-53` behind `VMT:2916`; `JSS:204-207`, T1, H3, H4). What moves is the code that reads it: Broiler.VM's wide path at step 1 (the library's tokenizer, through the request's `IUnicodeTables`, D8); the slice path's `SliceTokenizer.IsWhiteSpace` at SJL-15.4 (H3, D60); Broiler.JS's `FastScanner.IsWhiteSpace` at SJL-14's W2. The regular expressions' white space (`\s`) is SJL-11's, outside the correspondence | T1; no record stale |
| H14 | Broiler.JS `Broiler.JS/CHANGELOG.md:158-166` at `4ae1c747` = `:254-262` at `d6795fc8` (`ContainsContinue`, internal; `Ast` grants its internals to `Compiler`), and `:88-96` (#1076, `IsLoopBookkeeping`) | "which raw facts a shared tree publishes is SJL-14's to decide" | **SJL-14's bridge (W1) synthesises `ContainsContinue` only** (D44 lists it): the parser sets it (`FastParser.ForStatement.cs:256-309`, counting at `FastParser.Statement.cs:561-562`) and the for-loop pass reads it (`ForLoopPreparation.cs:263-284`). **`IsLoopBookkeeping` needs no bridge**: the pass sets it (`ForLoopPreparation.cs:860-953`) and `FastCompiler.cs:465` reads it (decision D44: "Not `IsLoopBookkeeping`"). The internals grant (`Broiler.JavaScript.Ast.csproj:37`) stays until the compiler stops reading `Ast` (SJL-15.5, D41). A tree fact, not a token: P33 item 4 | the bridge's list is decision D44's |
| H15 | Broiler.JS `Broiler.ECMAScript/docs/frontend/early-errors.md:19` and `:283` | the catalogue names "the message identifier the shared front end (SJL-13) emits"; "SJL-13 defines each identifier's arguments" | **SJL-13.2 stage 4d** ("message identifiers with arguments (`early-errors.md`'s section 6)", SJL-13.2d; decision D11). **D's** sub-area | open until stage 4d |
| H16 | Broiler.JS `Broiler.ECMAScript/docs/frontend/design.md:216-220` ("What this document does not decide") | the library's names, types and API (SJL-13); the registry revision (SJL-13); the `Ast` and `Parser` disposition (SJL-14.4); the model (SJL-15); "the nesting bound's value, which is SJL-13's measurement" | names and API: Broiler.JS's SJL-13.1 change (`design.md` revised, decisions D6 to D17) and SJL-13.2a; the registry revision: step 1's registry commit (decision D12); the disposition: SJL-14.1's `dispositions.md` and SJL-14.4 (decision D50); the model: SJL-15.2; the bound: SJL-13.2e's tree-depth derivation, the nesting depth staying each engine's parameter (decision D14; `design.md:74` reads the same). **R's** for the limits, **D's** for the registry | consistent with this record; no record stale until each lands |
| H17 | Broiler.VM `docs/javascript-shared-libraries/native-aot.md:226` (G5) | Broiler.JS's Native AOT sample "evidence at SJL-14 but in no clause" | **SJL-14's**, already a clause: `milestones/sjl-14-broiler-js-syntax.md:107-110` (clause 4, revised 2026-10-11); SJL-13's plan's decision D53 and SJL-14's rule. Not SJL-13's | closed as a record |
| H18 | the correspondence (rows P26, D61; probes PR01, PR02) | Broiler.VM's dynamic function parses its parameters and its body under the library's FormalParameters and FunctionBody goals before it compiles the assembled function (`VMP/JsRealm.Dynamic.cs:159-187`) | a later Broiler.VM change with its own row and window; recommended: SJL-15's Broiler.VM window, which re-pins the frontend | no change of SJL-13 routes `FromSource` through the library's goals (F32) |
| H19 | the correspondence (row P32, item 10; probe PR06) | Broiler.VM counts an `await` inside an async arrow at a module's top level as a top-level `await`, which changes evaluation order | SJL-15's model (stage e, module records and top-level `await`); the adapter keeps Broiler.VM's rule at both steps of SJL-13 | part B admits no byte difference of an accepted input at step 1 or step 2 (F12) |
| H20 | the correspondence (row D30; probes PD01, RD01) | Broiler.VM's binder refuses `continue` naming an outer label of a loop's label set (`JBW:653-666`, `:1455-1477`), and `SC/BinderChecks.cs:127-130` pins it | a Broiler.VM correction of the binder's `Target`, with the checks row, outside SJL-13's library (the rows are `semantics`); or SJL-15's jump-target fact | the catalogue's "both" for EE0082, EE0137, EE0166 and EE0176 is stale (F30) |
| H21 | the correspondence (rows R19, R20) | the two engines' regular-expression validators decide some patterns wrongly | Broiler.VM's at SJL-11.4 (Broiler.Regex's validate entry behind the provider, JSD-0081 D18); Broiler.JS's at SJL-11.5, or K9 at SJL-14 (D45) | consistent with JSD-0081; the library only calls the provider (D7) |
| H22 | the correspondence (the column "Correction of Broiler.JS" in every sub-area) | every correction of Broiler.JS this file classes | SJL-14's `corrections.md` (D45's K1 to K10), with the specific actions F23 to F28 name: the derived-constructor flag (R24), the direct-eval prefix and its skip sites (N25, N26), the two token re-scans (R36, T16), each entry point's request (R35), the bridged token facts (N18), and the tests that assert acceptance past the limits (R12, R13) | SJL-13 changes no Broiler.JS front end; the library corrects these when Broiler.JS parses with it (F28) |
| H23 | the correspondence (rows T13, T12's .NET hexadecimal parses on the slice path; H2, H3) | the slice path's tokenizer defects (white space and `_` inside an escape's hexadecimal digits) | SJL-15.4, which removes `SliceTokenizer` (D60) | the slice path keeps `SliceTokenizer` until SJL-15 (F17 on part F) |
| H24 | the correspondence (row R35, J1k) | Broiler.JS's opt-in tiering recompile parses a promoted function's text under the Script goal whatever goal the function was compiled under, and gets strictness by a `'use strict';` prefix | SJL-14's W1 (the bridge passes the function's goal and forced strictness at that site), or Broiler.JS's own backlog | behind a switch that is off by default; no probe reaches it (F26) |
| H25 | the correspondence (row T33; the catalogue's slice-path cell on EE0004; `J000262`, `J001009`) *(added 2026-11-09, later that day)* | the slice path's defects that step 1 leaves: `SliceTokenizer`'s scan of a regular-expression literal whose body ends with a backslash at the end of the text, which throws `ArgumentOutOfRangeException` (T33), and `SliceParser`'s directive prologue, which keeps a string with a legacy octal or non-octal decimal escape in strict code with no early error (EE0004, JSE1204) | SJL-15.4, which rebuilds the slice path on the shared library and deletes `SliceParser` and `SliceTokenizer` (D60) | step 1 changes neither the slice path nor its tokenizer (decision D21's note of 2026-11-09, later that day; bundle `sjl-13-001`'s part F lists both inputs) |

*(Noted 2026-11-30, at SJL-15.3's window 1, on the branch `vm-w1-2026-11-29`; the rows above are left as written.)* Three
rows are taken by window 1's commits, each listed in SJL-15.3's cut-over record (JSD-0088's dated section of that day):
row H18 ("Broiler.VM's dynamic function parses its parameters and its body under the library's FormalParameters and
FunctionBody goals before it compiles the assembled function") by the commit whose function request mark,
`FunctionRequestMark` (0x04), carries the parameter text and the body text apart, which the compiler checks under those
two goals with the kind's function kind before it compiles the assembled source as before; row H19 ("Broiler.VM counts an
`await` inside an async arrow at a module's top level as a top-level `await`") by the commit `a6b8ba06`, whose module
body reads the shared model's module record's top-level await, the admission walk's answer deleted with the binder; and
row H20 ("Broiler.VM's binder refuses `continue` naming an outer label of a loop's label set") by the commit whose
lowering reads the loop a `continue` continues from the model's `TargetOf`, the binder's refusal and then the binder
deleted, and `BinderChecks.cs`'s row revised with a dated comment. Each is a correction of this family by part B's class
F of bundle `sjl-15-001`, whose runs are window 1's, after its merge.

*(Noted 2026-12-05, at SJL-15.4's window 2, on the branch `vm-w2-2026-12-04`; the rows above are left as written.)*
H23 and H25 (row SL4 of bundle `sjl-15-001`'s correspondence) are taken by window 2: its deletion commit `94904b5e`
deletes `SliceTokenizer`, whose `HexNumber` parses admitted white space and `_` in an escape's digits (H23) and whose scan
of a regular-expression literal and of a `\8` or `\08` escape in strict code H25 names; the slice path's tokens and
refusals are the shared library's from the window's fourth code commit. The slice halves of H2 and H3 (the three
`SliceTokenizer` `HexNumber` reads; the tokenizer's code-point read and escape readers on the slice path) and of H13 (the
slice lexer's white space) go with the same file; their wide halves were closed as these rows record. The inputs H23 and
H25 reach are class H of bundle `sjl-15-001`'s rule (its revision of 2026-11-16b), read at window 2's runs, not here; the
window's development comparisons found exactly the two the rule names, `J000262` and `J001009`, in class H. Recorded in
SJL-15.4's cut-over record, window 2 (JSD-0088's dated section).

## The owner's decisions of 2026-10-26

Each decision below was taken on 2026-10-26 by the owner, under the direction quoted above, but decision D1, which is
a reading of the owner's words.
- **D2 to D39** are SJL-13's plan's recommendations, each with its reason. Each takes the plan's text, with its task
  numbers given as the steps and records they name, and with no figure (validation principle 5).
- **D7, D10 to D18, D20, D21, D23, D25, D26, D28 and D39** were decided again the same day, on the findings named in
  each, and are recorded as revised. Each quotes the plan's text it replaces.
- **D41 and D44 to D47** bind SJL-14. They were decided again the same day on the findings named in each, and are
  recorded here as this record's answers to those findings; Broiler.JS's SJL-14 section records them, with D40 to
  D56, at SJL-14.1.

The decisions that bind Broiler.JS, in the home or in its engine, are D6 to D17, D25, D26 and D28, and D41 and D44 to
D47 for SJL-14. Broiler.JS's area entry records its half of D6 to D17, D25, D26 and D28, by these numbers.

### The start, numbers and records

**Decision D1 - the start, a reading of the owner's words.** **Recorded as a reading, not as a decision taken under
the direction**: the direction takes recommended decisions, and it does not choose to start a milestone. SJL-13's plan
had the owner asked, when SJL-13.1 began, for words choosing SJL-13, and had SJL-13.0 quote words given before
SJL-13.1's records merge; without them it would have quoted the words of 2026-10-19. On 2026-10-25 the owner wrote
"Continue with the remaining SJL milestones". **SJL-13.0 quotes those words and reads them as the choice to start
SJL-13.** It says:
- that this reading extends to SJL-13 the ledger's two earlier readings of the owner's words of 2026-10-19, "Also
  continue with the other remaining SJL milestones" (its SJL-11.0 and SJL-9.0 entries), which named SJL-11, SJL-9 and
  SJL-17 and excluded nothing, and that SJL-8.0's reading of general words was narrower ("the next milestone in the
  delivery order");
- that SJL-13 may not meet its gate before SJL-12, SJL-3 and SJL-7 meet theirs (update rule 10);
- that SJL-14 and SJL-15 file their own start entries, reading the same words the same way, and that SJL-16 is not
  started.

The reason: JSD-0081's decision D2 and JSD-0082's decision D1, one start entry per milestone; roadmap section 3
permits a start before the predecessors are accepted, and every such start has rested on the owner's dated words.
The plan's text read: "Without them, **SJL-13.0 quotes the words of 2026-10-19, "Also continue with the other
remaining SJL milestones", and reads them as the choice to start SJL-13**". The owner's fresher words were given
before SJL-13.1's records merged, so they are quoted instead, as the plan provided.

**Decision D2 - a dated note under roadmap section 4.** **Yes.** SJL-13's note, which also records late the starts of
SJL-11 (2026-10-25) and SJL-9 (2026-10-26), as the note of 2026-10-15 recorded SJL-6.1 to SJL-6.4 late. SJL-14's and
SJL-15's starts file their own. The reason: section 4's order is where a reader looks, and the starts of SJL-11 and
SJL-9 filed no note there; SJL-13 is on the critical path. The plan's text recorded those two starts as made "by the
same words"; the ledger's SJL-11.0 and SJL-9.0 entries quote the owner's words of 2026-10-19 for them, and SJL-13
starts at those of 2026-10-25, so the note quotes each start's words as the ledger records them.

**Decision D3 - numbers, names and people.** This record is the verdict, at the next free number, JSD-0083; **a second
record, the cut-over's, at step 1**, recording registry revision 19 (governance P15) and the admission, with a dated
note at step 2. A JSC entry at SJL-13.1, JSC-320, for JS-2's stale "Next action"; JSC entries at SJL-13.5 for JS-2's
closure; an exclusion at step 1 (decision D31). Bundles `sjl-13-001` and `sjl-13-002` in this repository and
`sjl-13-001` in the home. The owner, the co-signers and the EX-30 sentence are as the header states. The reason:
JSD-0081's decision D28 and JSD-0082's decision D2, every area files a verdict and a cut-over record; numbers are the
single writer's, taken in merge order at filing.

**Decision D4 - how the extraction gate is applied.** **Five sub-areas**: (T) the tokenizer; (P) the parser and the
tree; (N) positions; (D) diagnostics and the parse-time early errors; (R) the request, switches, limits and
providers. X1 to X7 per sub-area. They are one library, so a refusal of any is a refusal of SJL-13. The reason: the
precedent of SJL-5's to SJL-10's per-sub-area verdicts; JSD-0080's decision D1 left the frontend's verdict to
SJL-13.1.

**Decision D5 - ADR 0011's "A shared syntax tree or parser - Refused permanently".** **Cited and read** in this
record (section "The scope reading"): ADR 0014's scope reading, governance row V13, confines the refusal to components
shared between Broiler.VM's profiles or placed in the core, and SJL-D-8 records the route. The frontend is neither.
The reason: this is the first library that is literally a shared parser, and the verdict must not leave the reading
implicit.

**Decision D39 - stale statements corrected at SJL-13.1** *(revised 2026-10-26, finding F31)*. The records this change
corrects, each by a dated note quoting what it replaces: roadmap sections 4, 5, 10 and 11; `areas/frontend.md` section
3; `architecture.md` sections 2 and 3.1; governance section 8; the programme README's status and its line on
Broiler.JS's `FrontEnd/Semantics` boundary; JSD-0081's decision D18; **JSD-0071's "What stays"**
(`JsParser.IsWellFormed`, EE0178's check, moves to the library at step 1 with EE0178's code, not to SJL-15);
**SJL-13's milestone's "Does not do"** ("It does not share the static semantics", read with decisions D10 and D20: the
parse-time early errors and their declarations walk are SJL-13's, and the binder keeps only its `semantics` checks;
added after review); JS-2's "Next action" (JSC-320); and, in Broiler.JS's change, its status row and `design.md`. The
reason: update rule 1; each would mislead SJL-13's executors. The plan's text ended "`README.md:3`, `:191`; JSD-0081
D18; JS-2's "Next action" (JSC); Broiler.JS's status row and `design.md`." JSD-0071 assigns `JsParser.IsWellFormed` to
SJL-15, but step 1 deletes `JsParser` and EE0178 is a `syntax` row both parsers refuse (hand-off H11).

### The library

**Decision D6 - the library's shape.** Project and package **`Broiler.ECMAScript.Frontend`** (SJL-D-2 (a)), in
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend/` with `.Frontend.Tests/`; namespaces `Broiler.ECMAScript.Syntax`
(the request, the tokenizer, the tree, the parser, the diagnostics) and `Broiler.ECMAScript.Semantics` (the
declarations walk now, the model at SJL-15); SL1's row `[Algorithms, Broiler.Unicode.Algorithms]` and **no
`Broiler.Regex` edge**; `PublicAPI.txt`; assurance; `IsPackable` false until the done-when. The reason: the home's
`design.md` sketches these namespaces; SL1 already admits the `Broiler.Unicode.` prefix; one package per boundary.

**Decision D7 - the regular-expression seam** *(revised 2026-10-26, finding F3)*. **A validator interface in the
request's providers, with no package edge.** Each engine supplies it.
- This family wraps the validator its binder's `CheckRegExp` calls at the base (the flag checks and
  `JsRegExpMatcher`, or Broiler.Regex's validate entry if SJL-11.4 has landed), keeping the code (renumbered by
  revision 19) and the literal token's span. **`CheckRegExp` leaves the binder at step 1.**
- **The provider's answer** is valid, or invalid with the failing condition's message identifier where the validator
  can tell it and EE0019's `regexp.literal.invalid` where it cannot, with the validator's message as its argument.
  This family's wrapper of `Format.JsRegExpMatcher` gives the latter, and revision 19 maps every regular-expression
  condition to one registry code (decision D12), so the condition named changes no code this family renders.
- Broiler.JS supplies its validator at SJL-14 (decision D51).
- Dated notes on `architecture.md` sections 2 and 3.1 and on JSD-0081's decision D18 and X5. The package edge is
  decision D65's.

The reason: this family admits no `Broiler.Regex` and Broiler.JS moves its pin only at SJL-11.5 (JSD-0081's decision
D12), so an edge now would admit an unadmitted package into the compiler's closure or move a pin early; the milestone
sends literals "to the validation provider" either way. The plan's text read: "**`CheckRegExp` leaves the binder at
step 1**. Broiler.JS supplies its validator at SJL-14 (D51)." It did not say what the provider answers, and the
matcher tells pattern rules apart only by message text (finding F3).

**Decision D8 - the Unicode provider** (JSD-0080's decision D20). The request takes Broiler.Unicode's
**`IUnicodeTables`**, required, with no default. This family passes `JsCompilerUnicode`'s Format tables; Broiler.JS
passes its own tables (their home is decision D50's). The reason: "no default that throws"; rules I4 and N22 are
untouched here.

**Decision D9 - literal values and `Algorithms`.** The library calls `NumericLiterals.Evaluate` as both engines do,
with unbounded length; this family applies its BigInt ceiling at admission. **No change to
`Broiler.ECMAScript.Algorithms` at SJL-13, an added member included**: a helper the library needs is internal to the
frontend. If another library later needs it, it moves into `Algorithms` inside SJL-14's cut-over merge, the first
Broiler.JS cut-over merge that can carry it, and this family adopts it at SJL-15's re-pin, listed in SJL-15's cut-over
record. The reason: Broiler.JS references `Algorithms` by project from its product projects, so any `Algorithms`
merge is a Broiler.JS product change, and SJL-13 has no Broiler.JS cut-over to carry one; the publication check
before step 1 (decision D30) then finds `Algorithms` unchanged.

**Decision D10 - which early errors the syntax half reports** *(revised 2026-10-26, findings F7, F8, F13 and F15)*. A
choice between two alternatives, and the owner takes **(a), the union**:
- **(a) the union**: the grammar, and every early error either engine's parser reports at parse time today
  (`JsParser`'s `ValidateDeclaredNames` family; `FastScopeItem.AddVariable` and the parser's other checks), through a
  declarations walk in `Broiler.ECMAScript.Semantics` that also exposes, **as side tables ordered by source position,
  each scope's kind and declarations (each block-level function declaration with whether it is an `if` clause's),
  each function's parameter names, and each program's and function's strictness**, which the library computes for
  its own early errors, so that neither engine recomputes them (decisions D15 and D44); and the regular-expression
  literal's validity (decision D7).
- **(b)**, not taken: this family's parse-time set only.

The engine-only rows are sorted by the catalogue's own kinds. Grammar rows and the contract's two limits (nesting, tree
depth) are the library's. A Policy row governed by a switch the contract's request already has is a `request` row the
library applies (EX0023, top-level `await`): **with the switch off, the library reads the top level as it reads a
non-async function's body of the same goal and reports what it reports there, so EX0023 has no diagnostic of its
own**, and the mapping's EX0023 row says so from the registry commit (decision D12). **The switch applies to whichever
goal the request sets it for**: this family sets it for the Module goal only; Broiler.JS also for a Script whose top
level may await (its `ScriptWithTopLevelAwait` preset, `JSContext.EvalWithTopLevelAwaitAsync` and the shell's retry).
Every other Policy or Limit row stays with its engine (`engine` rows: manifest admission, format ceilings, the eval
scope depth, module keys, requests, and EX0021's import attribute the host cannot honour, which this family's lowering
keeps as module-load policy and Broiler.JS's bridge takes from its parser at SJL-14), and the library never reports it.
Everything else stays with each engine until SJL-15 (this family's binder; Broiler.JS's compiler stages). **The stage
table records the assignment row by row**: EE0017 is `syntax` by the grammar clause though no parser checks it today,
EE0179 is `syntax` because EE0168, a `syntax` row, refuses every source it refuses, and EE0018 and EE0054, which no
parser checks, are `semantics`. Dated notes on SJL-13.2 and SJL-15.2.

The reason: (b) leaves Broiler.JS's parse-time checks without a producer from SJL-14.5's deletion of `FastScope` to
SJL-15.5, or keeps them in the bridge; (a) gives every parse-time check one shared producer, which is the programme's
point, and its walk is the seed of the model's "Declarations" fact. A Policy row made an unconditional library
refusal would make engine policy shared; JSD-0080's "What each engine keeps" keeps manifest admission and format
ceilings here. (a) also strands binder checks of this family, which decision D20 deletes, and moves parse-entry stages
in Broiler.JS, which SJL-14's classes E and T admit (decisions D45 and D64). The plan's text read:
- "A Policy row governed by a switch the contract's request already has is a `request` row the library applies
  (EX0023, top-level `await`)." The switch's diagnostic and its goals were unsaid, and the slice compiler's checks row
  holds today's codes and texts for the three constructs (findings F7 and F8);
- "through a declarations walk in `Broiler.ECMAScript.Semantics` that also exposes declarations per scope, in source
  order, as a side table;" which names no strictness and no other side fact the adapter and the bridge need (finding
  F13);
- "The stage table records the assignment row by row." The four rows no parser checks needed their stages said
  (finding F15).

**Decision D11 - diagnostics and their text** *(revised 2026-10-26, findings F7 and F9)*. Shared codes, `JSE` and
four digits, from the catalogue; message identifiers with arguments, defined at SJL-13.2d (`early-errors.md` section
6); phases; source order; the cap a parameter (this family passes the cap its wide compiler applies today, by its
member); **first-error or all-errors, a parameter, both engines asking first-error at SJL-13 and SJL-14**:
- the library stops at its first refusal, in its order: a refusal as the parse reaches its construct, and a scope's
  declared-name conflicts when the scope closes, in the source order of the conflicting declarations;
- so this family's parse-stage list, which `JsParser` made of its first refusal and the cascade of the statement in
  progress, is one diagnostic from step 1 (bundle `sjl-13-001`'s part B, classes S7 and S8);
- all-errors stays a parameter for an engine that asks for it later (SJL-15's model).

**This family renders every message text it renders today for a code whose meaning stays**, the 2104 suffix " is not
admitted by the declared feature manifest" included (`Test262Families`, `SourceFrontEndChecks`). **The
top-level-`await` row of `SourceFrontEndChecks` holds unchanged**: with the switch off, `await`, `for await` and
`await using` at a module's top level are refused with the code and text of the same construct in a non-async
function (decision D10).

The reason: SJL-D-11; messages are not contract, but this family's tallies and checks read them. `JsParser`'s list
after its first refusal is its recovery's (it ends the statement in progress, skips the scope checks and reports one
conflict per scope), not a contract, and every reader grades the first diagnostic; reproducing that recovery would put
one engine's artefact in a shared library, and an all-errors list with the library's own recovery would need a class
admitting any tail. Checking a scope's conflicts when it closes keeps this family's first diagnostic wherever
`JsParser`'s is a refusal the library makes; Broiler.JS's first refusal moves on a source with a grammar error later
in the same scope, which SJL-14's corrections name (decision D45). The plan's text read: "first-error or all-errors
(Broiler.VM all, Broiler.JS first)." (rows D04 and D05 show this family's parser is neither, finding F9); its reason
read "SJL-D-11. Messages are not contract, but Broiler.VM's tallies and checks read them."; and its sentence on texts
ended at "(`Test262Families`, `SourceFrontEndChecks`)." (finding F7).

*(Noted 2026-11-09: the owner's decision of 2026-11-09 "Revise rule: bounded class", recorded under decision D15.)*
This decision's second bullet reads "so this family's parse-stage list, which `JsParser` made of its first refusal and
the cascade of the statement in progress, is one diagnostic from step 1 (bundle `sjl-13-001`'s part B, classes S7 and
S8);", and its reason says that "Checking a scope's conflicts when it closes keeps this family's first diagnostic
wherever `JsParser`'s is a refusal the library makes". Step 1's second stage found, in a local pre-check on its
unpushed branch that is not evidence, that the library's first refusal often stands at another place than
`JsParser`'s first diagnostic, or carries the code the mapping gives the library's diagnostic where `JsParser` gave
another, and sometimes is a diagnostic `JsParser` reported after its first. The bullet is extended: that one
diagnostic is read by part B's classes S7 and S8 where it is `JsParser`'s, and by part B's class N, which the rule's
revision of 2026-11-09 adds, where it stands elsewhere or carries another code, the registry_code of the mapping's
`code` row for the library's message's shared code. The reason's sentence holds where the library's refusal is
detected at `JsParser`'s token; where it is not, class N lists the input. First-error stays this family's request,
and no message text of a code whose meaning stays changes.

*(Noted 2026-11-09, later that day: the owner's decision "One true text per code" of that day's second round, the
owner's own dated choice, asked and answered that day.)* This decision says "**This family renders every message text
it renders today for a code whose meaning stays**, the 2104 suffix " is not admitted by the declared feature manifest"
included (`Test262Families`, `SourceFrontEndChecks`)", and its note of 2026-11-09 ends "and no message text of a code
whose meaning stays changes." Step 1's second stage, built again on its unpushed branch `sjl-13-3-step1c`, found in a
local pre-check, which is not evidence, that the library's shared codes are coarser than `JsParser`'s sites, so that
one text per code, taken from one site, states something false of another: JSE9103's text "a numeric separator that is
not between two digits" was rendered for `1.5n`, `0b2n` and `08n`, and "a unicode escape that names no code point",
the text JSE1316 and JSE9105 share, for `a\01` in a template. The owner decided that **each shared code renders one
text that states its own condition**: where a code covers several of `JsParser`'s sites, its text is a general wording
that is true of each, such as "an invalid BigInt literal". **The texts `JsParser` gave each site retire from step 1.**
The change is this family's, in its table of texts; the library does not change. So the sentence quoted first now
reads "This family renders, for each shared code, one text that states that code's condition", and the note's last
clause reads "and the message texts are those this note gives". A text of a manifest refusal still ends with the
suffix the sentence names, which states its condition. The top-level-`await` row of `SourceFrontEndChecks` still
holds as this decision states it: a refusal there takes the code of the same construct in a non-async function, and
with it that code's one text. The reason's "messages are not contract, but this family's tallies and checks read
them" stands: each row of the slice compiler's `--checks` and of the lane's CLI acceptance table that pins a text
moves in the commit of step 1 that moves it, with a dated note, as decision D12 asks of the table. No part of bundle
`sjl-13-001`'s rule reads a text, as its second revision of 2026-11-09 shows part by part
([`decision-rule-area-revised-2026-11-09b.md`](../../../../docs/evidence/sjl-13-001/decision-rule-area-revised-2026-11-09b.md), section "Message texts"), so the decision moves no code, place, stage or outcome and needs no class.
- **Not taken: "Library finer conditions".** Broiler.JS's library would have split its shared codes or conditions as
  finely as `JsParser`'s sites, in a new preview of the shared stream, `0.1.0-preview.11`, admitted here again, so
  that each site's text could be kept.

*(Noted 2026-11-10, at step 1's records, by [JSD-0087](0087-the-wide-path-parses-with-the-shared-syntax-library.md).)* The note above says "**each shared code renders one text that
states its own condition**" and "**The texts `JsParser` gave each site retire from step 1.**" Step 1 applied it, on
its branch `sjl-13-3-step1d`, in `b036f0f` and in `0467a1b`, its review fixes. `JsFrontendDiagnostics.Texts.cs` holds
one text for every shared code the front end's mapping holds. Where a text taken from one of `JsParser`'s sites was
false of another site its code covers, it was written again as a general wording true of each; and the codes that had
rendered their message identifier gained a text written from the catalogue's description of their row: JSE1317,
JSE1319, JSE1320, JSE1333, JSE1901, JSE1906, JSE1907, JSE1908, JSE2001 to JSE2003, JSE2201 to JSE2226, JSE7401,
JSE8101 to JSE8105, JSE8107 and JSE9207. `0467a1b` wrote again the texts of the codes the library also refuses strict
`eval` and `arguments` under as assignment targets (JSE1324, JSE1325, JSE1329, JSE1330, JSE1331 and JSE1335), and gave
JSE1415, the code of row EE0054, which the binder's B21 refuses and the library does not report today, the same
wording, so that the codes of an assignment target agree; it reworded JSE2202 and JSE9108, and made the code point a
span names, for JSE1201 and JSE9101, the one its last backslash begins. Each changed or new text's comment quotes what the code rendered before, or says it rendered its
message identifier, and every pinned row that moved carries a dated note. **`b036f0f`'s message is wrong on the codes
that gained a text**: it says that "none of the 45 is reported by the library in this family today". As the stage's
verifier read them, every one of those codes but JSE1317, JSE1906, JSE1907, JSE1908 and JSE9207 is a code of the
library's rows; JSE1319, JSE1320 and JSE1333 are reached by the library's parse, though no parse-corpus input is
refused first under one; and the regular-expression rows' codes, JSE2201 to JSE2226, JSE8101 to JSE8105 and JSE8107,
are reached only through a validator's verdict that names their condition, while this family's validator names only
EE0019's `regexp.literal.invalid`, so that none of them is rendered today. History keeps the message, since no commit
is amended; `0467a1b`'s message and the table's remark state the facts, and bundle `sjl-13-001` retains every old and
new text in `texts/changes.tsv`. No code, place, stage or outcome moves by the texts.

*(Noted 2026-11-10, at step 1's records, by [JSD-0087](0087-the-wide-path-parses-with-the-shared-syntax-library.md).)* The note of 2026-11-09, later that day, says "**each shared code
renders one text that states its own condition**", and decision D7 says that the provider's answer is "invalid with
the failing condition's message identifier where the validator can tell it and EE0019's `regexp.literal.invalid`
where it cannot, with the validator's message as its argument". JSE1315, EE0019's shared code, renders that argument,
`{0}`: the text this family's validator gives, which is the text the binder's `CheckRegExp` rendered at the base,
such as "Invalid regular expression flags: …" or the matcher's own message. So JSE1315 is the one shared code that
does not render one text of its own, and it keeps the validator's message under decision D7, which the owner's
decision "One true text per code" did not revise; the table's remark states the exception. When SJL-11.4 re-points
the validator onto Broiler.Regex's validate entry, the message is the validate entry's, and the code and the span
stay.

**Decision D14 - the limits** *(revised 2026-10-26, finding F18)*. **The tree-depth constant is derived at SJL-13.2e
as JSD-0022 derived this family's**, with the stack it requires stated beside it; **the derivation must admit this
family's bound on the stack `CompilationStack` declares**; if it cannot, the library is reworked (explicit stacks),
not the bound lowered. `SliceParseOptions.MaximumTreeDepth` stays, equal to the library's (a test holds the equality),
so rule N19's text checks stand. The nesting depth stays a parameter with each engine's default (this family's
`DefaultMaximumNestingDepth` and `MaximumSupportedNestingDepth`). **The left-operand gap is closed in the library in
all four shapes the base compiles past the bound**: a binary chain whose first operand is a parenthesised chain, a
template whose substitution holds one, a binary chain whose first operand is a member or call chain, and a member or
call chain whose object is a parenthesised binary chain. **The charge**, which the home's part G reads at the bound:
tree depth is charged as `JsParser.Deepen` charges it, one level for each node a binary chain or a member or call
chain adds, and none for a parenthesis, a template or a substitution; and a left operand's spine adds its own length
to the chain it begins, so a chain of `a` nodes as the left operand of a chain of `b` nodes is charged `a + b`. Each
refusal is an implementation limit (bundle `sjl-13-001`'s part B class L and part A's C3, the home's outcome L), never
a correction (part B's class F and part A's kind (F) list none of them). The specification sets no depth limit and the
base loses no process on any of them, so what the gap costs at the base is depth accounting, not robustness. The
reason: JSD-0080's decision D27; rule N19 reads the constant's text; a lower bound would move refusals with no class;
bundle `sjl-12-001` carried the gap here, and keeping it would put a known hole in a shared library. The plan's text
read: "**The left-operand gap is closed in the library** (class L; part C's fifth row)." The correspondence's row R14
found two shapes besides the two bundle `sjl-12-001` records (finding F18).

*(Noted 2026-11-03: the owner's decision of 2026-11-02 on the residual shapes, taken as recommended under the
direction of 2026-10-18; Broiler.JS SJL-13.2f, merged in Broiler-Platform/Broiler.JS#1096 as
`d4b330d8ed25aeee0e7d5fe1e4129f3dc480b318`, section 5 of its limits derivation,
`Broiler.ECMAScript/docs/frontend/limits/derivation.md`.)* The library charges every shape of the tree, not the four
this decision names where it reads "**The left-operand gap is closed in the library in all four shapes the base
compiles past the bound**". It refuses a chain node (binary or logical, member, call, tagged template) whose height,
one more than its highest child's, passes `ParseLimits.MaximumTreeDepth`, and charges nothing else. So every tree
deeper than the bound is refused with EX0012's diagnostic wherever it is built, and every tree within it is accepted.
Two kinds of input move at SJL-13's step 1. First, an input whose tree passes the bound in a shape this base does not
charge (a right operand of a chain's early node, a prefix, `await`, `yield` or update operand, an array or object
literal's element, value or key, a call's, `new`'s or `import()`'s argument, a computed key, a substitution, a
decorator's expression, a parenthesised sequence, conditional or assignment, a function body, a class heritage or
field initialiser, or `#x in`'s right operand) is accepted at the base and refused after: an implementation limit,
class L, never a correction. Second, an input whose tree is within the bound, but which the base refuses because
`Continue` reads a right operand through `ParseBinary` at the depth its chain has reached and sums the two, is refused
at the base and accepted after. The area rule `decision-rule-area.md` names the four shapes alone in part A's C3, part
B's L and part C's fifth row, and admits no move from refused to accepted. Before its runs, a new dated rule file,
[`decision-rule-area-revised-2026-11-02.md`](../../../../docs/evidence/sjl-13-001/decision-rule-area-revised-2026-11-02.md),
widens C3 and L (part B's L to "an input accepted at the base and refused after with the contract's tree-depth
diagnostic, whose tree passes the bound by part A's measure"), and admits, as a class of its own, part B's L2, "an
input refused at the base with the tree-depth diagnostic and accepted after, whose tree as the after commit builds it
is within the bound by part A's measure", and its like for a test262 variant, part A's C6. In both, the tree's depth is a measure a script of the
bundle takes of the tree an engine's own parser builds (the base's for an input refused after, the after commit's for
one refused at the base), not the depth the library reports: the library's diagnostic always gives its bound, so a
reported depth cannot show which side of the bound a tree lies on (Broiler.JS bundle `sjl-13-001` at that merge,
decision (f') of `decision-rule-revised-2026-11-02-second.md`). No input of the parse corpus is known to have either
tree.

**Decision D15 - positions and anchors** *(revised 2026-10-26, findings F10, F11 and F12)*.
- **Units.** Offsets are 0-based indices in UTF-16 code units; lines and columns are 1-based, columns in UTF-16 code
  units; every line terminator of the specification is a new line, and CR LF one; the request takes text, and a
  leading byte-order mark is the host's to drop; full spans on every node.
- **This family's adapter reproduces every anchor and offset `JsParser` gave** (a call at its member name,
  `NameSpan`, function and class source offsets, cooked and raw template text, numeric-key spellings by `NumberText`)
  **and every fact `JsParser` computes into `JsSyntax`** (the correspondence's P32: strictness, from the library's side
  fact, decision D10; function kinds, names and keys; parenthesisation; the chain wrappers; the desugarings and
  synthetic names; the top-level-`await` fact), each by `JsParser`'s rule, the adapter's at step 1 and the lowering's
  at step 2. `JsParser`'s top-level-`await` rule counts an `await` inside an async arrow at a module's top level,
  which the specification does not: this family keeps it at both steps, the library's tree carries the
  specification's fact (SJL-13.2c), and the correction is SJL-15's (hand-off H19).
- **Diagnostic places.** For each refusal the library takes from this family's front end, its diagnostic's span
  begins where that front end anchors the diagnostic at the base: a lexical refusal at the construct's start; a parse
  refusal at the token or the production's start the `JsParser` site names; a check taken from the binder at the node
  the binder names. Bundle `sjl-13-001`'s `correspondence-runs/analysis/jsparser-anchors.tsv` and
  `binder-anchors.tsv` list the sites, and this family renders the span's start as the line and column. The binder's
  report at no place (`Declares`) takes the library's place (part B's class R2). **No position class.** Broiler.JS's
  message positions change under SJL-14's class M (decision D46).

The reason: the lowering reads each anchor into the artifact, so byte identity depends on them, and full spans can
carry all of them. Part B compares each refused input's `code:line:column` list and admits no position class, so the
places are fixed before any run; a span is the contract's (JSD-0080's output), and fixing its start once serves both
engines. The top-level-`await` flag is in the artifact, and part B admits no byte difference of an accepted input at
either step. The plan's text read: "Offsets, lines and columns in UTF-16 code units, 1-based, every line terminator
of the specification a new line and CRLF one;" (both engines' offsets are 0-based, row N1, finding F11) and ended
"numeric-key spellings by `NumberText`). No position class." (it fixed no diagnostic place, finding F10, and no
computed fact, finding F12); its reason read "The lowering reads each anchor into the artifact, so byte identity
depends on them; full spans can carry all of them."

*(Noted 2026-11-09: the owner's three decisions of 2026-11-09, which the owner named "Revise rule: bounded class" and,
twice, "Correction row + class F". They are the owner's own dated choices, asked and answered that day, and not ones
taken under the direction of 2026-10-18.)* This decision's bullet "Diagnostic places" reads "For each refusal the
library takes from this family's front end, its diagnostic's span begins where that front end anchors the diagnostic
at the base" and holds the sentence "**No position class.**"; its reason reads "Part B compares each refused input's
`code:line:column` list and admits no position class, so the places are fixed before any run". Bundle `sjl-13-001`'s
area rule says, in its part B, "no ordering, template or position class: … and the library places every diagnostic
where this family's front end placed it at the base, except the binder's report at no place, which class R2 admits
(decision D15)". Step 1's second stage built the adapter as an uncommitted change on its local branch
`sjl-13-3-step1b`, which was never pushed, and compared it with `JsParser` and with the base's parse-corpus report.
That pre-check is not evidence, and the branch and its logs are kept outside this repository. It found three kinds of
difference the rule does not admit:
- many inputs refused at both commits report their one diagnostic at another place than `JsParser`'s first, most
  often on the same line, or at the same place under the code the mapping gives the library's diagnostic, most often
  EX0008's 2101 where `JsParser`'s `Expect` gave 2102; a smaller set reports a diagnostic the base reported after its
  first;
- `T052945`'s `new new Proxy(inst, {get})()` is read by `JsParser` as `new ((new Proxy(…))())` and by the library as
  the specification reads it, so the bytes of an input accepted at both commits change;
- the module-request path `JsCompiler.Requests` never ran the binder, so at the base it accepted modules the
  specification makes early errors (`T040801`, `T042027`, `T041820` among them), which the library refuses at the
  parse: outcome moves outside classes F, L and L2.

The owner decided as follows.
1. **"Revise rule: bounded class".** Only for an input refused at both commits, the after commit's one diagnostic is
   admitted at the library's place, or under the code the mapping gives for the library's diagnostic, or both, by a
   new class N of part B, each such input listed with both lists, in the rule's revision of 2026-11-09,
   [`decision-rule-area-revised-2026-11-09.md`](../../../../docs/evidence/sjl-13-001/decision-rule-area-revised-2026-11-09.md).
   This decision's "**No position class.**" now reads "**No position class but part B's class N**, which holds only inputs refused at
   both commits". The places stay fixed for every input accepted at both commits, and every outcome stays fixed: the
   reason's first sentence, that the lowering reads each anchor into the artifact, concerns accepted inputs, and class
   N admits nothing for them. N's code is the registry_code of the mapping's `code` row for the library's message's
   shared code; a diagnostic with any other code, or whose shared code has no `code` row, stays a regression.
2. **"Correction row + class F" for `T052945`.** The correspondence's row P37 records `JsParser`'s reading of a `new`
   operand through `ParseCallChain` as a correction of Broiler.VM, and the rule's class F admits its inputs, their
   artifact bytes included. So "This family's adapter reproduces every anchor and offset `JsParser` gave … and every
   fact `JsParser` computes into `JsSyntax`" holds for every other input, and for P37's inputs the adapter builds the
   specification's tree; the reason's "part B admits no byte difference of an accepted input at either step" reads
   "but row P37's at step 1".
3. **"Correction row + class F" for the module-request path.** The correspondence's row D64 records that the base's
   `JsCompiler.Requests` accepted inputs the specification makes early errors, as a correction of Broiler.VM, and the
   rule's class F admits those outcome moves in sub-population B5, each listed.
- **Not taken: "Library fix to D15 places".** Broiler.JS's library would have been changed to report this family's
  places and codes, in a new preview of the shared stream, `0.1.0-preview.11`, admitted here again; the differences
  inherent in the two front ends' detection would have remained.
- **Not taken: "Measure causes first".** The differences would have been measured and sorted by cause before the rule
  was revised.
- **Not taken: "Adapter copies the misparse"** (for `T052945`). The adapter would have rebuilt `JsParser`'s tree for
  row P37's shape, keeping the bytes and a known defect of this family on the wide path.
- **Not taken: "Record as finding"** (for the module-request path). The outcome moves would have been recorded as a
  finding, and part B would not have been met.

*(Noted 2026-11-09, later that day: the owner's decisions "Widen N narrowly" and "Rows + class F" of that day's second
round, the owner's own dated choices, asked and answered that day.)* The note above says of class N, in its item 1,
"Only for an input refused at both commits, the after commit's one diagnostic is admitted at the library's place, or
under the code the mapping gives for the library's diagnostic, or both", and the rule's revision of 2026-11-09 says
"An input whose registry list leaves no r is not in N.", r being taken only from the parse or from the binder's check
of a row the stage table assigns `syntax`. Step 1's second stage, in its local pre-check on its unpushed branch
`sjl-13-3-step1c`, which is not evidence, found `T001070` (`test/annexB/language/statements/for-in/bare-initializer.js`,
`for (a = 0 in {});`), refused at the base by the binder alone with `2205:15:6`, the check `JsBinder.Walks.cs:1397`
makes, of the catalogue's row EE0054, which the stage table assigns `semantics` (the correspondence's B21), and after by
the library at the parse with `2101:15:6`, in sub-populations B1 and B2. No class admitted it.
1. **"Widen N narrowly".** Class N's kind (code) also takes a binder diagnostic of a row of any stage the stage table
   assigns, but only where the library's one diagnostic stands at exactly that diagnostic's line and column; each such
   input is listed. This record reads the widening as applying only where the registry list leaves no other r, since
   N's kinds (place) and (place and code) already admit any place where an r exists, so such an input is of kind
   (code) alone, and is listed with r's row of the stage table and its stage. Nothing else widens: N's code is still
   the registry_code of the mapping's `code` row for the library's message's shared code, and this decision's "No position class but part B's class N" is
   unchanged. The rule's second revision of 2026-11-09, [`decision-rule-area-revised-2026-11-09b.md`](../../../../docs/evidence/sjl-13-001/decision-rule-area-revised-2026-11-09b.md), item 3, states it.
   `T001070` is such an input.
2. **"Rows + class F"**, for three test262 files that fail at the base and pass after because the library corrects
   this family: the correspondence's rows **T33** (this family's tokenizer threw `ArgumentOutOfRangeException` on a
   regular-expression literal whose body ends with a backslash at the end of the text, `/a[bc\`), **P38** (`JsParser`
   read an arrow's concise body in a `for` statement's head with `in` admitted, `for (x => 0 in 1;;)`) and **P39** (it
   read a computed property name as an Expression, `({[1, 2]: 3})`), each a correction of Broiler.VM, which part A's
   kind (F) and part B's class F name from that revision, filed on the default branch before any run it judges.
   No tree of an accepted input moves by them: the parse corpus holds each test file as an input accepted at both
   commits, whose source the row names is a string the test compiles at run time.
- **Not taken: "Correction row"** (for `T001070`). A row of the correspondence would have recorded the move of that
  input's refusal from the binder's 2205 to the library's 2101 at the parse as a correction, which class F would have
  admitted.
- **Not taken: "Record as findings"** (for the three test262 files). Part A would have recorded each as a finding the
  correspondence missed, and so as a regression, and would not have been met.

*(Noted 2026-11-13, at SJL-13.3's step 2, before any of its runs.)* This decision reads that the adapter reproduces
"**every fact `JsParser` computes into `JsSyntax`** (the correspondence's P32: strictness, from the library's side
fact, decision D10; function kinds, names and keys; parenthesisation; the chain wrappers; the desugarings and
synthetic names; the top-level-`await` fact), each by `JsParser`'s rule, the adapter's at step 1 and the lowering's at
step 2." For the top-level-`await` fact, the BigInt values and strictness, this record reads "the lowering's at step
2" as the compiler assembly's post-parse code over the shared tree, by `JsParser`'s rule: the admission walk,
`JsAdmissionWalk`, computes the flag and the BigInt values, and a side table keyed by the shared tree's nodes holds
strictness, from the library's side fact as decision D10 says. They are not computed in `JsCompiler`'s own files. The
rule stays `JsParser`'s, an `await` inside an async arrow at a module's top level counted as before, and hand-off H19
is unchanged. The reading is taken under the owner's standing direction of 2026-10-18 ("Please do all recommended
decisions and skip waiting for review") and recorded as the owner's dated decision under it, not as the owner's own
dated answer; X6's note of this date gives it in full, and bundle `sjl-13-002`'s README records it (reading 7). Not
taken: "compute them in `JsCompiler`'s own files", as the decision's text reads.

*(Noted 2026-11-14, at SJL-13.3's step 2's records, on its branch `sjl-13-3-step2`, not yet merged.)* This decision
reads "This family's adapter reproduces every anchor and offset `JsParser` gave (a call at its member name,
`NameSpan`, function and class source offsets, cooked and raw template text, numeric-key spellings by `NumberText`)
and every fact `JsParser` computes into `JsSyntax`", "each by `JsParser`'s rule, the adapter's at step 1 and the
lowering's at step 2", here without its emphasis. *(Revised 2026-11-14, later, at the branch's review: the first
quotation began at "every anchor" and moved the decision's bold, which begins at "This family's".)* At step 2 the
adapter is deleted, and the lowering, the binder and the numeric admission read
each anchor, offset and fact from the shared tree by the adapter's rule: through `JsTreeFacts`, which holds the
readings they share, among them a member's name span, the program's place, the end of the source, numeric-key
spellings by `NumberText` and the unwrapping of parentheses; through the side table of strictness, from the library's
side fact; and through the admission walk, which computes the top-level-`await` fact and the BigInt values, as this
decision's note of 2026-11-13 reads "the lowering's at step 2". The rule stays `JsParser`'s, an `await` inside an
async arrow at a module's top level counted as before, and hand-off H19 is unchanged. Diagnostic places do not move:
the admission walk's refusals stand where the adapter's did, ordered by place and then by the adapter's visit order.
[JSD-0087](0087-the-wide-path-parses-with-the-shared-syntax-library.md)'s dated note of this date lists each place. Bundle `sjl-13-002`'s rule judges it after the merge
("Step 2 changes no outcome, no byte and no diagnostic"); the development checks the branch was built against are not
evidence. The decision does not change.

**Decision D17 - proposal flags, the lexer extension, the switches** *(revised 2026-10-26, finding F16)*. Proposal
flags off by default. This family admits none (the decorator is JSE7201, mapped to 2104 within meaning), and reports
it where the parse reaches it. **One flag per form for the import phases**, one per catalogue row (the declaration
forms `import source x from` and `import defer * as ns from`, EP0011 and EP0013; the call forms `import.source(…)` and
`import.defer(…)`, EP0012 and EP0014), refining JSD-0080's single "import phases" parameter. Broiler.JS admits what
the correspondence finds it parses today: decorators, `accessor` and the two call forms, not the declaration forms
(rows R09 and P06b); configuration J sets those flags and no other. The `m` suffix only through the extension
parameter (this family passes none: `1m` stays 2003). HTML-like comments by goal; Annex B on for scripts. The reason:
JSD-0080's decision D41 and SJL-D-17. The plan's text read "Broiler.JS admits what task 1.1 finds it parses today."
With one import-phase flag on, the library would accept every declaration-form input configuration J expects refused
(finding F16).

**Decision D32 - metering and cancellation.** **An optional `WorkCharge`** in the request (SJL-D-10's shape: nullable,
charged before the work, units and block size documented), passed null by both engines at SJL-13; no cancellation
poll, the work being linear in the source with bounded constants. The reason: governance section 8, obligation 1;
SJL-D-10 already settles the meter's shape; this family charges a compilation before the compiler runs.

### The registry

**Decision D12 - the registry revision** *(revised 2026-10-26, findings F1, F2, F3, F4, F5 and F7)*. **Revision 19, at
step 1's registry commit**: one new code per meaning every `split` row leaves (the three language rules coded 2104,
the rows the mapping found, and the non-language splits EX0013, EX0020, EX0024, EX0028, EX0030 and EE0021).
- **A meaning is the kind of fact a registry row's name and declaration state**, as the mapping's header reads a
  meaning, **and not a catalogue condition**. The mapping's revision groups the split conditions so that a binder site
  that serves several of them keeps one constant: every misplaced `super`, at the binder's property and call sites;
  every regular-expression pattern and flags condition, the validator's nesting bound included, at `CheckRegExp`'s
  sites; every private name no class declares, the dynamic function's included, at the binder's private-name site.
  The shared codes keep the catalogue's conditions apart.
- No `split` relation remains. The mapping names the catalogue's and the stage table's digests and revision 19,
  restates `sites-read-at` as the base commit, and cites, for each split row, the site that refuses it at the base
  (the binder's, where the lowering now holds a `BinderAdmitted` assertion). EX0023 has no emitter (decision D10): the
  mapping's revision keeps its code and withdraws its split other code, the `for await` refusal at a module's top
  level with the switch off being EX0008's, within meaning.
- Each new code has an enum member, a registry row with stage and reachability, a retained-corpus case (N7), the
  producer's mirror (N8) and a `LanguageErrors` class (EarlyError for language rules). **`Test262Run` grades each new
  code as it graded the code it left, except the three language rules coded 2104 (`await`, `using`, a logical
  assignment's target), which it grades as language early errors.** Renumbered binder and lowering emissions keep
  their stage.
- **The registry commit also changes the code at each `JsParser` or binder site that serves one rule alone and whose
  code revision 19 changes**, message texts unchanged, so that every renumbering at such a site shows at the registry
  commit (part B's class R): the code argument at the relation-split rows' sites (`Attributes`' repeated
  import-attribute key, `ParseNewTarget`'s refusal, `BigIntLiteral`'s and `BigIntKey`'s width refusals) and at the
  split other codes' sites (`ValidateAccessorParameters`' setter arity, and the private-name refusals of
  `ParseFunctionRest` and `BindingName`, each EX0008's alone); and the binder's constant for a split other code at a
  site that serves one rule (the `delete` of a private reference, EE0030's and EE0031's; a destructuring declaration
  without an initialiser, EX0009's), each to the code the mapping's revision gives that rule (the correspondence's
  section D-b lists the sites). **It also changes the codes and texts the slice compiler's `--checks` rows pin where
  revision 19 changes them** (`BinderChecks.cs`, `BigIntChecks.cs`, `SourceFrontEndChecks.cs`), so that the lane
  passes on the branch.
- **The other codes the mapping marks `split` at sites that serve several rules** (`JsParser`'s
  `ValidateDeclaredNames`, `Expect`, `BindingName`, `ParsePrimary`, `ParseObjectEntry`, `ParseObjectBindingPattern`
  and `TryParseArrow` sites, for EE0087, EE0155, EE0168 and EX0008; and the binder's `Declares` check, which reports
  EE0168 and EE0169 at no place)
  are consolidated by the library's emission at the after commit, the binder's place with them; part B's class R2
  names them. **At an arrow head whose cover does not cover its parameters, the library reports EE0087 (EE0155 for an
  async arrow head)**: it parses the head as the cover and refuses the conversion with the cover's rule, where
  `JsParser`'s generic sites reported EX0009's or EX0008's codes; a head that is no cover expression at all is refused
  by the grammar's own row.

The reason: JSD-0080's decision D13 ("SJL-13 mints the new numbers"); every split row says so; JSD-0009's rule, which
numbers meanings: the mapping already reads a meaning as a kind of fact and puts several conditions under one row (a
parameter bound twice and a lexical name declared twice are both 2201), and a constant change keeps the registry
commit a renumbering, where a context test would change behaviour and the matcher tells pattern rules apart only by
message text. Grading a format ceiling as it was graded keeps verdicts still; the three language rules are the regrade
the mapping exists for. A registry commit on the base attributes every renumbering before the parse changes, which
needs the parser's and the binder's rule-specific sites too, because they emit the base code of some split rows; a
site that serves several rules cannot be changed by a constant.

The plan's text read:
- "the non-language splits EX0013, EX0020, EX0024, EX0028, EX0030 and EE0021); no `split` relation remains; the
  mapping names the catalogue's and the stage table's digests and revision 19." (finding F3, what a meaning is; F4, the
  mapping's stale sites);
- "**The registry commit also changes the code argument at each `JsParser` site that serves one relation-split row
  alone** (the repeated import-attribute key, `ParseNewTarget`'s refusal, the BigInt width refusals; task 1.1 lists
  them), message texts unchanged, so every renumbering shows at the registry commit." (findings F1 and F2: three more
  `JsParser` sites and two binder sites serve one rule; F5: the checks lane pins the codes);
- "The other codes the mapping marks `split` at `JsParser` sites that serve several rules (EE0087, EE0155, EE0168,
  EX0008, EX0023 at the plan's heads) are consolidated by the library's emission at the after commit; part B's class
  R2 names them." (findings F1, F2 and F7: `ParseFor`'s site leaves the list, `Declares` joins it);
- and its reason: "JSD-0080 D13 ("SJL-13 mints the new numbers"); every split row says so; JSD-0009's rule."

*(Noted 2026-11-04: the owner's decision of 2026-11-04 on registry revision 19, which the owner named "Mixed fix". It
is the owner's own dated choice, asked and answered that day, and not one taken under the direction of 2026-10-18.)*
Step 1's first stage stopped on 2026-11-04, at the base `983d690`, before the registry commit. This decision's first
sentence reads "**Revision 19, at step 1's registry commit**: one new code per meaning every `split` row leaves (the
three language rules coded 2104, the rows the mapping found, and the non-language splits EX0013, EX0020, EX0024,
EX0028, EX0030 and EE0021)." Its third bullet reads "Each new code has an enum member, a registry row with stage and
reachability, a retained-corpus case (N7), the producer's mirror (N8) and a `LanguageErrors` class (EarlyError for
language rules). **`Test262Run` grades each new code as it graded the code it left, except the three language rules
coded 2104 (`await`, `using`, a logical assignment's target), which it grades as language early errors.**" For eight
meanings, no new code could meet that bullet together with the mapping checker's check E13, rule N7 and the retained
source corpus. Check E13 asks every new code to be reached as `source`, by a refused entry of the retained source
corpus answered with its name. Rule N7 admits two defensive rows, `DefensiveCodes` = 1903 and 2303. The retained source
corpus compiles one text under one goal, with no request.
- **The three language rules.** Their 2104 sites in the binder are reached by no input, because `JsParser` refuses
  each construct first. Probes run at the base on 2026-11-04, kept outside this repository, show it. `await` in a class
  static block is refused with 2209, a `using` declaration outside a disposing list with 2101, and a logical
  assignment to a call or to a parenthesised literal with 2205; `using` in an async arrow's body is admitted. The
  binder's own remarks say the same (`JsBinder.Walks.cs`, at the `await` and `using` sites). The rows these rules
  belong to map within meaning to 2209, 2101 and 2205, with 2104 only among their other codes.
- **EE0021**, a template literal with 2^32 strings or more: nothing produces it.
- **EX0024**, a construct the lowering has no arm for: the lowering's default arms, defensive.
- **EX0013, EX0020 and EX0030**: reached only by eval code under a caller's scope chain, by two module units under one
  key, or by a compile request. A retained refused source could carry none of these.

The owner decided as follows.
1. **Revision 19 mints no code for the three language rules.** Their rows keep their registry codes, 2209, 2101 and
   2205, and 2104 stays among their other codes, at binder sites the parser never lets an input reach and that step 1
   deletes (decision D20). This bullet's exception, "except the three language rules coded 2104 (...), which it grades
   as language early errors", therefore grades nothing. Bundle `sjl-13-001`'s part A kind (R) lists nothing, by the
   rule's revision of 2026-11-04 below. The wide path's 2104s at the base are the tokenizer's decorator refusals, of
   inputs the test262 run skips, and not these rules.
2. **EE0021 and EX0024 take new codes minted as defensive.** A dated revision of rule N7 admits them, in its list, its
   register row with a dated note and its witness. A dated revision of check E13 admits them too: a new defensive code
   passes only when the registry row says `defensive` with its reason, and the mapping maps to it exactly one
   catalogue row, one of those two, and says it is defensive: one code for each meaning, as this decision asks. Each
   revision has a control showing the widened rule still refuses what it should. *(Made exact 2026-11-04, in a later
   commit of the change that adds this note, before any run: it read "the mapping maps to it only those two catalogue
   rows", which rule N7 and check E13 first read as admitting one code that holds both; they now refuse it.)*
3. **EX0013, EX0020 and EX0030 take new codes with real source cases.** The retained source corpus gains the means for
   a refused source to carry a compile request (eval code with its flags, or a manifest and output form) or more than
   one unit (two module units under one key), and so do its producer and the `--checks` row that compiles its refused
   module sources.
4. **The mapping checker's controls R1 and R2 are restated** so that they hold at revision 19 and still at 18.

Items 2 to 4 are made by a second tools commit, one merge before step 1's base, in decision D27's sense. It changes no
behaviour of the compiler and mints no code: step 1's registry commit mints the codes and adds their cases. The rule's
revision of 2026-11-04, `docs/evidence/sjl-13-001/decision-rule-area-revised-2026-11-04.md`, names that commit.
- **Not taken: "All as defensive".** Every one of the eight meanings would take a new code minted as defensive, and
  rule N7 and check E13 would admit all eight. The registry would then call unreachable two codes a composition or a
  request reaches today: two module units under one key are refused with 2201, and the value form under the numeric
  manifest with 2104.
- **Not taken: "Fold into existing".** The eight meanings would stay under the codes they reach today (2104, 2302,
  2103 and 2201), marked within meaning. That overturns this decision's finding, and the SJL-12 mapping's split rows,
  that those codes are reached under meanings their registry rows do not publish.

*Found after the decision, 2026-11-04, while the second tools commit was written, and not decided here.* EX0013 may
have no source case under any request. Its site refuses eval code whose free name crosses more than 255 scope records
to the evaluated program's boundary. Every eval unit is parsed with the default nesting bound of 64 levels, because
`SliceParseOptions.Eval` fixes it and no public member raises it. Probes of thirteen nested shapes, kept outside this
repository, found none that adds more than two records for each level of that bound. The means item 3 asks for can
carry the request flags of eval code, but the bound stays where it is. Whether EX0013 is minted as defensive, reached by
a public change to eval's parse options, or decided otherwise is the owner's choice, before the registry commit.

*(Noted 2026-11-04, later: the owner's decision of 2026-11-04 on EX0013, which the owner named "Defensive too". It is
the owner's own dated choice, asked and answered that day, and not one taken under the direction of 2026-10-18. It
settles the finding above, whose last sentence reads "Whether EX0013 is minted as defensive, reached by a public change
to eval's parse options, or decided otherwise is the owner's choice, before the registry commit.")* EX0013's new code
is minted as **defensive**, as EE0021's and EX0024's are, with the reason "reachable only past the eval nesting bound
no public request can raise". Item 2 above therefore reads for EE0021, EX0024 and EX0013: rule N7's `DefensiveRows`
and check E13's `DEFENSIVE_ROWS` name all three, one new code for each, and each revision keeps a control that refuses
a meaning it does not name. Item 3 reads for EX0020 and EX0030 only: the retained source corpus carries no refused
request for EX0013, and its producer and the `--checks` row are unchanged by this. The second tools commit makes the
change, before step 1's base, and the rule's revision of 2026-11-04 records it in a further dated item, its item 12.
- **Not taken: "Public eval depth".** Eval's nesting bound would become settable through a public request, so that a
  retained refused request could cross the scope-depth ceiling and give EX0013 a source case. That is a change to the
  compiler's public surface and to its behaviour, which the second tools commit may not make and decision D16 does not
  ask for.
- **Not taken: "Keep shared code".** EX0013 would take no new code and stay under 2103 NestingTooDeep, the code its
  site gives it today. That keeps a meaning under a code whose registry row does not publish it, which is the finding
  the mapping recorded when it marked EX0013's row `split`, as "Fold into existing" would have for all eight.

*(Noted 2026-11-08: the owner's decision of 2026-11-08 on the registry commit's file list, which the owner named
"Revise rule + rebuild". It is the owner's own dated choice, asked and answered that day, and not one taken under the
direction of 2026-10-18.)* This decision's fourth bullet begins "**The registry commit also changes the code at each
`JsParser` or binder site that serves one rule alone and whose code revision 19 changes**" and ends "**It also changes
the codes and texts the slice compiler's `--checks` rows pin where revision 19 changes them** (`BinderChecks.cs`,
`BigIntChecks.cs`, `SourceFrontEndChecks.cs`), so that the lane passes on the branch." Bundle `sjl-13-001`'s area rule
gives the registry commit's list, which ends "and nothing else outside `docs/`", and the rule's revision of 2026-11-04
reads it in its items 4 and 9. Step 1's first stage built the registry commit on a local branch that was never pushed,
and its independent verifier found on 2026-11-08 that the commit changed paths the list does not admit: the assurance
artefacts the generator writes for the changed sources; the profile family's API baseline, which rule N10 holds to the
new members; `SliceSourcePrograms.cs`, the producer of the retained source corpus's refused sources; and the code of the
slice lowering's two default arms, which revision 19 moves from 2104 to 2304, EX0024's defensive code, so that the
meaning has one code. The lane's CLI acceptance table, `src/tests/cli/expected.txt`, pins answers revision 19
renumbers, and the first stage changed it in a later commit, so the lane did not pass at the registry commit, against
this bullet's "so that the lane passes on the branch". The comments and the polyglot CLI's help text that name a
renumbered code were also brought to revision 19 in a later commit. The branch and its logs are kept outside this
repository. The owner decided as follows.
1. **The area rule is revised once more**, before any run it judges, by a new dated file,
   `docs/evidence/sjl-13-001/decision-rule-area-revised-2026-11-08.md`, filed on the default branch. The registry
   commit's list names every path that commit changes, and in each path what it may change: the paths the rule and its
   revision of 2026-11-04 already admit, and the assurance artefacts the generator writes for that tree,
   `src/Broiler.VM.Profile.JavaScript/docs/api/public-api.txt` (rule N10), `SliceSourcePrograms.cs`, the code of the
   slice lowering's two default arms, `src/tests/cli/expected.txt`, and the comments and help text that name a
   renumbered code. The rule's "What does not change" is narrowed by the slice arms' renumbering alone.
2. **This bullet is extended accordingly.** Its words "so that the lane passes on the branch" now hold for the lane's
   CLI acceptance table too, whose renumbered rows the registry commit changes, and the registry commit changes, beside
   the sites and rows this bullet names, the paths the rule's revision of 2026-11-08 lists, and no other. The sites the
   bullet names, its first sentence and the bullets before and after it are unchanged. Of the files the bullet names,
   `SourceFrontEndChecks.cs` pins nothing revision 19 changes, so the registry commit leaves it as it is, as the
   revision's item 1 says.
3. **Step 1's branch is built again** from the default branch once the revision has merged, from the first stage's
   content, with the CLI table's rows and the comments and help text that name renumbered codes in the registry commit,
   so that the lane passes at the registry commit. The first stage's branch is kept unchanged as the reference. The
   lane passes at every commit of the rebuilt branch but the admission commit, where rule N37 fails alone until the
   commit after it collects the package baseline's bundle again at the admission's tree, as SJL-9.4's admission commit
   `c4beaf1` failed it until `4842f8d`; the area rule sets no condition on the admission commit. The owner accepted that exception on 2026-11-08 ("Accept, as precedent", asked and answered that day; Broiler-Platform/Broiler.VM#189's `3008a99` failed rule N37 in the same way until `908e942`). The alternative not taken, "One commit for both", would have folded the admission and the baseline into one commit whose bundle names a tree, not a commit.
- **Not taken: "Record as finding".** The registry commit would have stayed as built, and the bundle would have
  recorded the finding; parts B to J, whose commits would fail the rule's condition on the registry commit, would be
  void.
- **Not taken: "Trim the commit".** The registry commit would have been rebuilt to the filed list alone, the other
  paths moved to later commits. The architecture tests and the lane would then fail at the registry commit, and the
  slice lowering's default arms would keep 2104 until a later commit, so EX0024's meaning would have two codes in
  between.

**Decision D13 - test262 at step 1, and the floors** *(revised 2026-10-26, finding F20)*. Bundle `sjl-13-001`'s part
A names its C1 kinds before any run, (R) the regrade, (G) the decorator's stage, (B) the admission walk and (F) a
correction by row, and C3 (L) for the left-operand charge; no C2, no C5. **No floor is re-based unless a classified
move lowers it**; then by hand, in the after commit, with the class named in its header, as `test262-wide.floor`
records its earlier re-base. The retained suite's floor moves only through new codes' classes, which decision D12
fixes. **The native floor's `atMost unsupported` row**, which still holds the BigInt row the bytecode floor retired by
hand on 2026-09-21, is re-set by hand to the bytecode floor's row in step 1's merge, before the after runs, with its
reason, as the bytecode floor's was, so that the native form holds "no unclassified move" as the bytecode form does.
The native run at SJL-12's after commit reports no unsupported variant, so the re-set holds at the base. The reason:
the moves are foreseeable from the mapping and JSD-0080's decisions D13 and D18, and must be classified before the
runs; the hosted workflow holds each form to its floor. The plan's text ended "The retained suite's floor moves only
through new codes' classes, which D12 fixes." The native floor could not see the move it exists for (finding F20).

*(Noted 2026-11-04: the owner's decision of 2026-11-04 on registry revision 19, recorded under decision D12.)* This
decision names "(R) the regrade" among part A's C1 kinds. Revision 19 mints no code for the three language rules coded
2104, so no variant is regraded. Kind (R) is expected to list nothing, as kinds (B) and (F) are, by the rule's
revision of 2026-11-04. That expectation does not rest on the bytecode run at the base reporting no unsupported
variant, because the skipped variants were never compiled. It rests on three facts. The parser refuses each of the
three constructs first. The binder's remarks say its 2104 sites are reached by no source the parser admits. And every
2104 the wide path reports over the parse corpus at the base is the tokenizer's refusal of a decorator, in test262's
decorator files, which the run skips. No floor moves for a regrade.

*(Noted 2026-11-12: the native floor's row, re-set late; bundle
[`sjl-13-001`](../../../../docs/evidence/sjl-13-001/README.md)'s finding 1.)* This decision says the native floor's row
"is re-set by hand to the bytecode floor's row in step 1's merge, before the after runs, with its reason", and that "the
hosted workflow holds each form to its floor". Step 1's after commit, `a8d8398`, left the row as it was, which the
bundle records as its finding 1. Commit `c0bf379`, on the branch `vm-s13r`, re-sets it by hand to the bytecode floor's
row, late, after the after runs, with its reason in a `retired` line; it is no part of step 2, and is to land before
step 2's base by merging before step 2's merge. The floor names the `x86-64-win64` convention, and part A's hosted
native runs, taken in `x86-64-sysv`, are refused by the ratchet as a moved form: no row of the native floor is compared
and nothing is re-based. No decision is revised, and the text above is left as written.

### This family's request and cut-over

**Decision D16 - this family's request mapping** *(revised 2026-10-26, finding F21)*. `SliceParseOptions` stays this
family's public options (N10, I6): the compiler maps it internally onto the request. The six eval flags map to forced
strictness and the function context, and the rest reach the request as the inherited context; top-level `await`
reaches it from the module options, as today. **The visible private names are not passed at SJL-13**: the request's
private-name set is absent, which leaves an eval program's undeclared private name to the executor's run-time check.
**The caller's lexical names**, which JSD-0080's request lists for Broiler.JS's direct `eval`, are left out of
the request at SJL-13 and SJL-14: the conflict they serve is EvalDeclarationInstantiation's, a run-time SyntaxError each
engine raises today (row R28), until SJL-15's model; the home's rule lists the field as absent with this reason. The
reason: no public shared type in this family (I6). Eval's private names are checked by the executor at run time today,
so passing them would move a run-time check to parse time, a behaviour change the model may take at SJL-15 as a
correction. The plan's text ended "which leaves an eval program's undeclared private name to the executor's run-time
check." It said nothing of the caller's lexical names (finding F21).

*(Noted 2026-11-30, at SJL-15.3's window 1, on the branch `vm-w1-2026-11-29`; the decision above is left as written.)*
Its sentence "**The visible private names are not passed at SJL-13**: the request's private-name set is absent, which
leaves an eval program's undeclared private name to the executor's run-time check" no longer holds from window 1's
commit for row PN1 of bundle `sjl-15-001`'s correspondence: a direct eval inside a class body sends the private names the
classes around the call declare, by the format's additive request mark `EvalWithPrivateNamesRequestMark` (0x03), and the
compiler hands them to the library as the inherited context's visible private names, so an evaluated program's private
name that no class around the call declares is refused when the program is compiled; eval code whose request flags place
it outside every class body is parsed with none visible. The executor's run-time check stays, behind the compile's. The
caller's lexical names (the inherited context's caller scopes) stay unset at window 1 (the bundle's reading PR-10), and
the rest of the decision is unchanged. SJL-15.3's cut-over record (JSD-0088's dated section of that day) lists the change.

**Decision D18 - this family's admission steps** *(revised 2026-10-26, finding F6)*. `JsParser` makes the BigInt
refusals during the parse, in source order, and the wide compiler stops on any parser diagnostic before
`JsNumericAdmission` and the binder run, so moving them after the parse changes their order. **From step 1 an
admission walk makes them over the shared tree**, after a parse that reported nothing and before the numeric
admission and the binder, and its refusal stops the unit as the parse's did: the BigInt refusal under a manifest that
does not admit BigInt (2104, EX0017), the BigInt width ceiling (its new code, EX0028), and **a module specifier that is
not well-formed Unicode (EX0029, 2101 with today's text)**, an `engine` row the library never reports. **The walk runs
on every entry point that parsed with `JsParser`**: `JsCompiler.Compile`, eval code and `JsCompiler.Requests`. The
request's form refusals keep their place. Two consequences, named before any run: such a refusal is absent when the
parse refuses anywhere in the unit (bundle `sjl-13-001`'s part B, class S3), and a negative test262 variant whose first
diagnostic was such a refusal may now show a later language refusal first (part A's kind (B)). **No input of the parse
corpus reaches one of these refusals, so both are expected to list nothing**; they are named so that a move would be
classified. The reason: JSD-0080's "What each engine keeps" keeps manifest admission and format ceilings here, so the
library must not make them; keeping source order would put an engine callback inside the library. Order decides first
codes, which `Test262Run` grades, so the change is classified before any run. The plan's text read "the BigInt refusal
under a manifest that does not admit BigInt (2104, EX0017) and the BigInt width ceiling (its new code, EX0028)." and
"and a negative test262 variant whose first diagnostic was such a refusal may now show a later language refusal first
(part A's kind (B))." EX0029 is a Policy row `JsParser` refuses during the parse that nothing would refuse after step 1
(finding F6).

**Decision D19 - the two steps.** **Step 1**: the adapter builds `JsSyntax`; after the parse only the admission walk
(decision D18) and the deletion of the binder's checks of `syntax` rows (decision D20) change. **Step 2**: "`JsSyntax`'s
parse-only parts" is read as `JsSyntax` whole: the lowering, `JsNumericAdmission` and the binder read the shared tree,
the binder's facts and their order unchanged; the adapter and `JsSyntax` are deleted. A dated note on SJL-13.3. The
reason: leaving the binder on `JsSyntax` keeps the adapter, which step 2 deletes; moving the binder's walks is
mechanical, and leaves SJL-15.3 only the change of the facts' source, which keeps its comparison attributable.

*(Noted 2026-11-14, at SJL-13.3's step 2's records, on its branch `sjl-13-3-step2`, not yet merged.)* The decision
reads "**Step 2**: "`JsSyntax`'s parse-only parts" is read as `JsSyntax` whole: the lowering, `JsNumericAdmission` and
the binder read the shared tree, the binder's facts and their order unchanged; the adapter and `JsSyntax` are deleted.
A dated note on SJL-13.3." Step 2 is built so on its branch: the lowering, `JsNumericAdmission`, the binder and the
admission walk read the shared tree; the binder's tables are keyed by the shared tree's nodes, its facts and their
order unchanged (a for-in statement's head before its Annex B initialiser, its right-hand side and its body; a class's
heritage before its members; ties at one place by visit order); the lowering's walk keeps the adapter's child map arm
by arm; and the adapter and `JsSyntax` are deleted. The step lands in one merge, bundle `sjl-13-002`'s after commit,
whose first parent is its base, while the default branch is still `389b55c`, which that bundle's reading 1 holds. The
dated note on SJL-13.3 is the SJL-13 milestone's note of this date. The decision does not change.

**Decision D20 - the deletions at step 1** *(revised 2026-10-26, findings F14 and F15)*. `JsParser`;
`SliceTokenizer`'s wide-only members (the structured-template mode, its nesting limit, `SliceTemplate`,
`SliceSubstitution` and their tables); the binder's `CheckRegExp`; **every binder check of a row the stage table
assigns `syntax`**, which the library now refuses before the binder runs, named in X6 member by member and registered
in I5: the correspondence's B03 to B07, B10 to B15, B17 to B20, B25 to B31 and B34 (EX0032's and EX0033's `return`;
`await` outside an async unit; the private half of `delete`; an update of a non-reference; `new.target` and
`import.meta` outside their contexts; a destructuring declaration without an initialiser, and EE0044's `const` without
one; `using` outside a disposing list; EE0017's shorthand initialiser outside a pattern; the assignment-target checks;
`CheckRegExp`; EE0005's bare import specifier; a name imported twice, EE0179's with EE0168's; the module scope's
duplicate and var-lexical checks; an imported name also declared).
- The binder keeps B16 (EE0018) and B21 (EE0054), whose rows are `semantics`, and B33, which also refuses EE0171
  (`semantics`); the library refuses EE0182 first, so EE0182 has no member of its own.
- Each `BinderAdmitted` assertion in the lowering that mirrors a deleted check stays, as the lowering's guard that the
  front end admitted the construct, its remark naming the library.
- `JsParser.DefaultBindingName` and `StarName`, which the binder and the lowering read, move to `JsSyntax.cs` at step 1
  and to the lowering's module code at step 2; `SawTopLevelAwait` becomes the adapter's, by `JsParser`'s rule
  (decision D15), and the lowering's at step 2.
- The lowering's refusal of an import attribute this family cannot honour (EX0021) is an `engine` row and stays.
  `SliceTokenizer` stays for the slice path and the census until SJL-15.4.

The reason: code nothing reaches is deleted in the merge that strands it (roadmap section 6 item 11: no fallback copy,
no switch and no dead path survives it); I5 registers it. The plan's text read: "**every binder check of a row the
stage table assigns `syntax`**, which the library now refuses before the binder runs (among them EE0044's `const`
without an initialiser, EE0182's reserved local name in an export, EX0032's and EX0033's `return`, and the binder's
second checks of `parser+lowering` rows such as `new.target`). Each is in X6 and registered in I5." Its examples
missed live checks and dead copies, named EE0182, which has no member of its own, and gave no home to the members
read outside `JsParser.cs` (findings F14 and F15).

*(Noted 2026-11-10, at step 1's records, by [JSD-0087](0087-the-wide-path-parses-with-the-shared-syntax-library.md).)* The decision says "**every binder check of a row the stage
table assigns `syntax`**, which the library now refuses before the binder runs, named in X6 member by member and
registered in I5". Step 1 deleted every such check, but most were not members of their own. Of the binder, the members
that went are `CheckRegExp` (B25) and `ResourceScoped`, the context the `using` check read, which rule I5 registers,
and five members of the enumeration `JsBinder.Frame`, which only the deleted checks read and which rule I5's reader does
not read; the checks of rows B03 to B07, B10 to B15, B17 to B20, B26 to B31 and B34 were statements inside `Bind`,
`BindTree`, `Declares` and the walks, which stay. Rule I5 reads declared names, so a member that stays cannot be
registered and a statement has no name it reads. This record reads "registered in I5" as holding of the checks that
were members, and "member by member" for the others as naming each by its row: JSD-0087's section 6 and rule I5's
register paragraph for SJL-13.3's step 1 name them so. The reading is this record's, taken under the owner's standing
direction of 2026-10-18 ("Please do all recommended decisions and skip waiting for review") and recorded as accepted
under it, not as the owner's own dated answer. Bundle `sjl-13-001`'s area rule writes it into part D's MET line, which
asked that "I5 registers every member the verdict's deletion list gives step 1, the binder's checks of syntax rows
among them, member by member (decision D20)", by its revision of 2026-11-10,
[`decision-rule-area-revised-2026-11-10.md`](../../../../docs/evidence/sjl-13-001/decision-rule-area-revised-2026-11-10.md),
filed before any of its runs. The deletions themselves do not change.

*(Noted 2026-11-13, at SJL-13.3's step 2, before any of its runs.)* **What rule I5 registers at step 2.** The decision
gives its reason as "code nothing reaches is deleted in the merge that strands it (roadmap section 6 item 11: no
fallback copy, no switch and no dead path survives it); I5 registers it", and bundle `sjl-13-002`'s area rule, part D,
asks that "I5 registers every member of JsSyntax and of the adapter". Step 2 deletes `JsSyntax.cs` and the adapter's
four files. Almost every member of `JsSyntax` is a positional parameter of a record, and rule I5's reader yields no
positional parameter, no member of an enumeration and no constructor; its register holds one row per distinct name,
and the adapter declares some names more than once. This record reads "I5 registers it", at step 2, as step 1's
convention: each type those five files declare directly in a namespace is registered by type, which refuses each of
its members, since none can be declared again without its type; each member that step 2 deletes from a type the after
commit still declares, whose kind the reader reads, is registered by member, one row per distinct name; and the
positional record parameters, enumeration members and constructors the reader does not read are named in rule I5's
register paragraph for SJL-13.3's step 2, by kind for each type deleted whole and member by member for a type that
stays, and are not registered. The reading is taken under the owner's standing direction of 2026-10-18 ("Please do all
recommended decisions and skip waiting for review") and recorded as the owner's dated decision under it, not as the
owner's own dated answer. Bundle `sjl-13-002`'s area rule writes it into part D's MET line, and pins part D's control
(the type `JsMemberExpression` declared again with its member `NameSpan`, and `JsNumberLiteral` declared again, each
to be refused), by its revision of 2026-11-13,
[`decision-rule-area-revised-2026-11-13.md`](../../../../docs/evidence/sjl-13-002/decision-rule-area-revised-2026-11-13.md),
filed before any of its runs. Not taken: "register each adapter member the reader reads as well", whose rows would
refuse nothing the adapter's type row does not; and "a row for every positional parameter", whose rows the reader
could never match. The deletions themselves do not change.

*(Noted 2026-11-13, at SJL-13.3's step 2, before any of its runs.)* **"The lowering's at step 2."** The decision reads
"`SawTopLevelAwait` becomes the adapter's, by `JsParser`'s rule (decision D15), and the lowering's at step 2." This
record reads "the lowering's at step 2" as the compiler assembly's post-parse code over the shared tree, by
`JsParser`'s rule: the admission walk, `JsAdmissionWalk`, computes the top-level-`await` fact, as it does the BigInt
values, and a side table keyed by the shared tree's nodes holds strictness; none of the three is computed in
`JsCompiler`'s own files. `JsParser.DefaultBindingName` and `StarName` move "to the lowering's module code at step 2"
as the decision says. The reading is taken under the owner's standing direction of 2026-10-18 ("Please do all
recommended decisions and skip waiting for review") and recorded as the owner's dated decision under it, not as the
owner's own dated answer; X6's note of this date gives it in full. Not taken: "compute them in `JsCompiler`'s own
files", as the decision's text reads.

*(Noted 2026-11-14, at SJL-13.3's step 2's records, on its branch `sjl-13-3-step2`, not yet merged.)* **What rule I5
registered at step 2.** This decision's note of 2026-11-13 reads "I5 registers it", at step 2, as "each type those
five files declare directly in a namespace is registered by type, which refuses each of its members, since none can be
declared again without its type; each member that step 2 deletes from a type the after commit still declares, whose
kind the reader reads, is registered by member, one row per distinct name; and the positional record parameters,
enumeration members and constructors the reader does not read are named in rule I5's register paragraph for SJL-13.3's
step 2". On the branch, rule I5's register holds, with the milestone `SJL-13.3`, a row for each type `JsSyntax.cs`
declared and one for `JsFrontendAdapter`, and member rows for `JsCompiler.FindConstructor` and `JsCompiler.Unwrapped`,
whose code moved to `JsTreeFacts`. Its paragraph for SJL-13.3's step 2 names by kind, per type, the positional
parameters of the deleted records, the members of the deleted enumerations and `JsFrontendAdapter`'s constructor, and,
member by member, `JsFrontend.Parsed`'s positional parameter `Program` and `JsAdmissionWalk`'s internal constructor
that the adapter called, which took whether BigInt literals are admitted. `JsParser.DefaultBindingName` and
`StarName`, `JsModuleNames`' at step 1, are `JsCompiler`'s in the lowering's module code, `JsCompiler.Modules.cs`, as
the decision says, and `JsModuleNames`' row covers their old names. `SawTopLevelAwait` is the admission walk's, as the
note of 2026-11-13 on "the lowering's at step 2" reads it, and the adapter's row covers the adapter's member of that
name. [JSD-0087](0087-the-wide-path-parses-with-the-shared-syntax-library.md)'s dated note of this date lists the rows. The deletions do not change.

**Decision D21 - "the shared tokenizer's behaviour must match the slice path's"** *(revised 2026-10-26, finding
F17)*. **A checks row added at step 1** compares the two tokenizers' streams over every input the slice path accepts
(bundle `sjl-13-001`'s part F); no class. It compares each fact where each tokenizer keeps it, by a field map the rule
fixes: an identifier's `SliceToken.RawText` against the library token's cooked name, and the text between `Offset`
and `End` against its raw spelling; the string value for string literals only; the kind map applied to the library's
kind and escaped flag, an escaped word mapping to an identifier; the escaped flag for identifiers only; and the
library's request with HTML-like comments off, as the slice path sets them. The library's token keeps its raw facts
and does not take `SliceToken`'s conventions. The reason: the milestone names it, and the corpus is the population it
names. The plan's text read: "**A checks row added at step 1** compares the two tokenizers' streams over every input
the slice path accepts (part F); no class." Compared fact by fact as written, it would fail on escaped identifiers,
which `SliceToken` keeps by their cooked name (rows T31 and T32, finding F17).

*(Noted 2026-11-09, later that day: the owner's decision "Exempt and record" of that day's second round, the owner's
own dated choice, asked and answered that day.)* This decision reads "**A checks row added at step 1** compares the
two tokenizers' streams over every input the slice path accepts (bundle `sjl-13-001`'s part F); no class." Step 1's
second stage, in its local pre-check on its unpushed branch `sjl-13-3-step1c`, which is not evidence, found two inputs
of that population which the slice path accepts and the library refuses: `J000262` (`'use strict'; "\8";`) and
`J001009` (`'use strict'; "\08";`). The library's refusal is right: a legacy octal or non-octal decimal escape in strict
code is an early error (the specification's section 12.9.4.1; the catalogue's EE0004, shared code JSE1204, which the
mapping gives 2210), which the wide path reports at the base too (the correspondence's VB, sub-population B1,
`2210:1:15`). The slice path accepts both (VB's B4), because its parser keeps a directive's string with no strict check
(the catalogue's cell for the slice path on EE0004). The library keeps no token stream for a source it refuses, so the
row cannot compare them. The owner decided:
- **The row compares the inputs the library's parse accepts, and lists by name, with the library's code, each input
  of its population that the library's parse refuses**; no class still. The rule's second revision of 2026-11-09,
  [`decision-rule-area-revised-2026-11-09b.md`](../../../../docs/evidence/sjl-13-001/decision-rule-area-revised-2026-11-09b.md), item 4, states it, with part F's MET line.
- **The slice path's acceptance of strict `\8` and `\08` is a known defect of this family**, left for the slice path's
  own change, which SJL-15.4 makes, and not made at step 1; it is handed on as H25 (section "The hand-offs"), with the
  slice path's half of the correspondence's row T33. So sub-population B4 of bundle `sjl-13-001`'s part B and its
  census stay unchanged at step 1, and both inputs stay accepted there.

This record's "Falsified if" names "The shared tokenizer disagreeing with the slice tokenizer on an input the slice path
accepts." `J000262` and `J001009` do not meet that clause as this note reads it: the two paths differ there in an early
error the specification states, which the library reports and the slice path omits, and that omission is the defect
recorded above; no token of either input is compared, since the library keeps no stream for it. This reading is this
record's, not part of the owner's decision, which settles the checks row and the record of the defect; the owner is
asked to confirm it before the change that files it merges.
- **Not taken: "Fix the slice path now".** The slice path would have been given the strict check of a directive's
  escape at step 1, so that the two paths agree on both inputs; sub-population B4 and the census would then have moved
  at step 1, which part B admits under no class but R.

*(Noted 2026-11-10, at step 1's records, by [JSD-0087](0087-the-wide-path-parses-with-the-shared-syntax-library.md).)* The note above says: "This reading is this record's, not part of
the owner's decision, which settles the checks row and the record of the defect; the owner is asked to confirm it
before the change that files it merges." The change that filed it, the area rule's revision of 2026-11-09b, merged as
`df75f8c` (Broiler-Platform/Broiler.VM#195), and the confirmation was still open after it, at step 1's verification.
The reading, that `J000262` and
`J001009` do not meet "Falsified if"'s fourth clause, "The shared tokenizer disagreeing with the slice tokenizer on an
input the slice path accepts", because no token of either is compared and the two paths differ there in an early
error the specification states, which the slice path omits, is accepted under the owner's standing direction of
2026-10-18 ("Please do all recommended decisions and skip waiting for review"). It is not the owner's own dated
answer, and it is recorded as accepted under that direction and not as confirmed by the owner. Step 1's part F row
lists both inputs under JSE1204 with hand-off H25, and compares every other input of its population.

**Decision D23 - JS-2's concurrency and deep-nesting items on the wide path** *(revised 2026-10-26, finding F18)*.
**Two `--checks` rows in the tools commit**, judged by part C at both commits, the deep-nesting row holding only sources
the base refuses; **a further row at step 1**, "a left operand's spine is charged to the chain it begins", with the four
shapes the base compiles past the bound (the two bundle `sjl-12-001` records, and the two row R14 adds: a binary chain
whose first operand is a member or call chain, and a member or call chain whose object is a parenthesised binary
chain), judged at the after commit. The reason: the rows that hold these items today compile through
`SliceSourceCompiler` only; a row that fails at the base cannot be judged at both commits. The plan's text read "with
the two cases bundle `sjl-12-001` records the base compiles, judged at the after commit." (finding F18).

**Decision D27 - the tools commit.** One merge before step 1's base, named by both rules, touching only the slice
compiler root, the architecture tests' named files, `eng/check-frontend-mapping.py`, the lane workflow and `docs/`
(never `eng/packages/`, `eng/test262-evidence.py` or the evidence workflow): the wide fuzz session (decision D22), the
two rows of decision D23, the compile-measurement harness (decision D24), sub-population B5 of `--parse-corpus`
(`JsCompiler.Requests`, which `Broiler.JSeal.Vm` and `Broiler.HtmlBridge.Scripting.Vm` call), rule N19's widened
pattern (JSD-0080's decision D16, with its witness), the mapping checker's revision-19 checks, and the correction of
`ParseCorpus.cs`'s stale remark. The reason: the base then runs every new row and sub-population, and precedes every
change the rule judges; `JsCompiler.Requests` is public and parses through the library from step 1.

*(Noted 2026-11-04: the owner's decision of 2026-11-04 on registry revision 19, recorded under decision D12.)* This
decision names one tools commit, merged as `58b0c84` (Broiler-Platform/Broiler.VM#174). A **second tools commit**
follows it, one merge before step 1's base, as the owner decided on 2026-11-04. It touches the slice compiler root, the
architecture tests' named files (`ArchitectureRules.cs`, `DiagnosticRegistry.cs`, `DiagnosticRegistryRuleTests.cs`,
`rules.register.json` and N7's witnesses), `eng/check-frontend-mapping.py` and its controls, the retained source corpus
(`src/tests/corpus/js-1/source/`), this profile's `docs/` and `docs/`. It never touches `eng/packages/`,
`eng/test262-evidence.py`, any workflow, `SuiteFeatures.cs` or a product file of the compiler. It contains rule N7's and
check E13's admission of a new defensive code for EE0021 and EX0024, with their controls and witness; the retained
source corpus's refused requests, their producer and the `--checks` row that compiles them; and the restatement of the
checker's controls R1 and R2. It changes no behaviour of the compiler and mints no code. The rule's revision of
2026-11-04 names it among "The commits", and the base descends from both tools commits. The reason: the registry commit
may change neither the checker, nor rule N7, nor the source corpus's format, and it sits directly on the base (decision
D35). *(Corrected 2026-11-04, in a later commit of the change that adds this note, before any run: the list read "the
retained source corpus (`src/tests/corpus/js-1/source/`) and `docs/`", and left out this profile's `docs/`, where this
note is; the change lands as one merge, which is the second tools commit, so its own list must name it. The rule's
revision of 2026-11-04 makes the same correction in its item 10.)* *(Extended 2026-11-04, later, by the owner's
decision "Defensive too", recorded under decision D12: "a new defensive code for EE0021 and EX0024" now reads "a new
defensive code for EE0021, EX0024 and EX0013", and the paths the second tools commit may touch are unchanged.)*

**Decision D29 - admission and closures.** The frontend is admitted for `Broiler.VM.Profile.JavaScript.Compiler` only
(I1, A2); I3 gains its subject, and its register row's "UNTIL SJL-3" is corrected by a dated note; K4's rows for
SliceCompiler, Conformance, Cli and PolyglotCli; A7's graph; N37's `packages.md`; I7 in both bundles; the notices; the
pristine consumer's transcript (N37) with the missing-package control. PolyglotCli, which has no lane, is published in
three modes by the collector; the Android root stays exclusion EX-126. The reason: each of these roots reaches the
frontend, the pristine package consumer transitively; I3's register row ("THE FRONTEND CLAUSE HAS NO SUBJECT UNTIL
SJL-3") is itself wrong; PolyglotCli has no CI lane.

**Decision D31 - assurance.** The frontend's units are under the home's SL8; **an exclusion entry at step 1** records
the parser's units leaving this family's J1 to J12 coverage, as EX-125 and EX-127 to EX-132 did; the profile's release
reads the home's review state (SJL-D-5 (a)). The reason: the parser's units leave this family's tree, and every
cut-over area since SJL-3 recorded the same.

**Decision D33 - JS-2, and "one early-error stage".** **JS-2 is settled by the milestone's clauses 4 to 6 and
JSD-0063's requirements on bundles `sjl-13-001` and `sjl-13-002`**; clause 10 is met by the JSC entries and the
profile ledger's closed row, filed by SJL-13.5. **JSD-0014's decision 1** (static semantics is one stage, the only
place an early error is reported), which JSD-0080 adopted as a requirement on the shared front end "which SJL-13 and
SJL-15 meet": from step 1 to SJL-15 this family keeps two producers after the tokenizer, the library's parse-time
static semantics (part of the shared front end's parse) and the binder, as it keeps `JsParser`'s checks and the binder
today under JSD-0080's decision D10 ("The wide parser keeps its own static-semantic checks ... until SJL-13 deletes
`JsParser` and SJL-15's model takes every early error that is not purely grammatical"). SJL-13 meets the requirement's
shared half, one producer per check and no copy in the binder (decision D20); SJL-15 meets it whole, when the model is
the one stage. The reason: JSD-0063's settling condition, which clauses 4 to 6 meet, so there is no circularity; and
JSD-0080's decision D10's own reading of the requirement.

**Decision D34 - JSB-1's judge.** **A JSB-1 row in the profile's ledger at SJL-13.5**, judged on the two wide-lowering
rows bundle `sjl-13-001`'s part C runs. The reason: JSC-319's finding against JSD-0080's decision D14, carried by
bundle `sjl-12-001`.

**Decision D35 - SJL-13's windows.** **Two windows in this repository, one merge each**, bases at their first parents;
step 1's registry commit on its branch, directly on the base, read for attribution; `ParseCorpus.cs` unchanged across
each window. The reason: JSD-0082's decisions D3 and D4 and JSD-0081's decision D16; validation principle 4's reading.

**Decision D36 - the order with SJL-11.4.** **Whichever is ready first; never overlapping.** SJL-11.4's landing branch
(its admission commit first) is cut only when its cut-over is ready, which bounds its hold. If step 1 lands first,
SJL-11.4 re-points the provider's implementation; dated notes on JSD-0081's decision D18 and on the SJL-11 milestone's
work package 11.4; and **a new dated rule file, `docs/evidence/sjl-11-001/decision-rule-area-revised-<date>.md`**, filed
with step 1's records, before any of that rule's runs, quoting the old one whole and naming the provider's validator
where part B named the binder's `CheckRegExp`, as `sjl-3-001/decision-rule-revised-2026-10-20.md` did; the old file
stays unchanged, as its "Revisions" requires. The reason: SJL-11's rule here takes its bases at its admission commit
and voids them if any merge lands between the branch's creation and its merge, so the windows cannot overlap; its
"Revisions" reads "Before SJL-11.4's code lands, a later bundle shows this file unchanged."

**Decision D37 - the evidence workflows.** **No change to either repository's `test262-evidence.yml` or this family's
`eng/test262-evidence.py`** for SJL-13 to SJL-15. Per-variant first diagnostics are read by one-process local
re-runs. The reason: SJL-11's rules hold both workflows and the driver byte-identical to their rule commits until their
after runs.

*(Noted 2026-11-01: the owner's decision of 2026-10-30.)* The owner changed this family's
`.github/workflows/test262-evidence.yml` on 2026-10-30, in `9d0f80e` ("Set workflow/runner to static ubuntu version
(24.04) update dependencies"), and this record reads the change as the owner's dated decision, which is the owner's own
and not one taken under the direction of 2026-10-18. Each of the workflow's three jobs read `runs-on: ubuntu-latest`
and reads `runs-on: ubuntu-24.04`; nothing else in it changed, and `eng/test262-evidence.py` did not change. No change
of SJL-13 made it, and this decision is unchanged by it for SJL-13's own changes.
- **What it means for hosted runs.** A run dispatched since 2026-10-30 runs on the image GitHub serves for
  `ubuntu-24.04`, where the runs retained before it ran on whatever `ubuntu-latest` named that day: the runners'
  images bundle `sjl-12-001` records are `ubuntu24` at its base and `ubuntu26` at its after commit, and every earlier
  bundle's are `ubuntu24`. A pair taken across the change may differ in image, and the bundles record images, not
  judge them.
- **No rule of this family compares a hosted run taken before the change with one taken after it.** Bundles
  `sjl-13-001`'s and `sjl-13-002`'s part A, and bundle `sjl-9-001`'s, hold the workflow at the dispatched ref
  byte-identical to the base commit's, and each base commit is the first parent of a merge not yet made, so it
  descends from the change: both runs of each pair use the `ubuntu-24.04` workflow. That each pair is dispatched
  together after its merge is the programme plan's practice, which no rule fixes; neither fixes one image release,
  since the runners of one dispatch have run two releases of one image (bundle `sjl-6-001`). Every bundle whose part
  A was taken before the change is judged.
- **Bundle `sjl-11-001`'s part A** holds the workflow and the driver at the dispatched ref "byte-identical to this
  file's commit's", its rule commit's, and its runs are not yet taken: from the default branch that condition no longer
  holds of the workflow. Its rule file stays unchanged, as its "Revisions" requires; a new dated rule file there,
  written before any of its runs, is what can admit the change, and this note does not.
- **The reason above** now holds of the driver and of the workflow's other lines, and not of its runners.

**Decision D38 - UBC-3.** A dated note on UBC-3.1: from step 2 the lowering reads the shared tree; no UBC-3 lowering
merge inside an SJL-13 or SJL-15 window. The reason: governance P10; risk A7; one product merge per engine per window
(JSD-0082's decision D3). UBC-3 is `Not started` and waits on UBC-6a.

### Vectors, fuzzing, measurement, the classification and publication

**Decision D22 - fuzzing.** **A wide-path source session, `--fuzz-wide`, in the slice compiler root** (no new
project: ADR 0001's budget), added by the tools commit, its seeds committed with the rule, CI running the seeds the
lane's seed file names from the Native AOT image; **the home's fuzz target** at SJL-13.2e. Bundle `sjl-13-001`'s part G
runs the slice session too, because step 1 edits `SliceTokenizer`; bundle `sjl-13-002`'s part G runs both sessions on
SJL-13's final state. Dated notes on SJL-13.6 ("the fuzz host's source campaigns") and governance section 8. The
reason: no session reached the wide parser, and step 1 takes the wide path off `SliceTokenizer`, the only part the
slice session reached; clause 9 is judged at both steps.

**Decision D24 - measurement.** **This family's compile measurement is a rule part (template T5) in each bundle, not
a gate clause**, with its harness in the tools commit and its workloads in the rule's change; its NOT MET is recorded
with its workloads and not read as a finding that the library is slower. The reason: SJL-13's milestone has no
measurement clause, and JSD-0081's decision D19 read SJL-11's the same way; this family had no compile-time harness.

**Decision D25 - vectors, SL9 and the probe** *(revised 2026-10-26, finding F19)*. **A `syntax` vector area in schema
1, at a corpus revision before the library's first code**, with both engines' first runs classified and this family's
pin; no schema revision. `op` names the parse (`ParseScript`, or `PerformEval`), `in` holds the source for the
library-level runner, `script` the same source, or a top-level direct `eval` of it, for the engine-level runners, and
`out` is `error: SyntaxError` or the completion value. Module-goal and switch-dependent rows have no vector; the parse
corpus judges them. **The lexical and `syntax` vectors carry every correction of this family that step 1 makes and a
Script or a direct eval can carry** (rows T6, T7, T8, T13, T16, T24d to T24f, D32 and P31), each with that row in its
provenance, so that bundle `sjl-13-001`'s part H names it in its C1; the Module-goal corrections (P05a, D40) are shown
by the correspondence's probes only, and this record lists them so (section "The corrections step 1 makes"). Engine
policy rows are `impl-defined` with per-engine fields; this family's manifest refusals of normative constructs and
Broiler.JS's `m` extension are `divergence` fields; each cites that engine's records. **A revision after each engine's
cut-over retires the divergence fields that no longer hold** (after step 1; after SJL-14's cut-over), with this
family's pin move; SJL-15's `semantics` vectors follow the same route (decision D61). SL9 is not revised: it already
runs the whole vector corpus through the library-level runner, which gains a frontend adapter. The home's rule adds the
parse corpus's determinism, and the probe runs the `syntax` vectors. The reason: SJL-1.6 and the matrix's L1 cell.
Schema 1 has no goal, switch, code or span field and refuses an unknown key, and this family's runner reads `id`,
`class`, `out` and `script` only; a schema revision would need a product merge here in the conformance root before
step 1's base, for first codes the corpus parts already judge. Retirement follows the revisions after SJL-7's, SJL-8's
and SJL-10's cut-overs. The plan's text read "Module-goal and switch-dependent rows have no vector; the parse corpus
judges them." Of the corrections step 1 makes, no test262 file reaches any, and the corpus only P15b, so without
vectors no part could show them (finding F19).

*(Noted 2026-11-12, at SJL-13's work package 9.4, when this family's vectors pin moved to Broiler.JS's corpus revision
39.)* This decision says "**A revision after each engine's cut-over retires the divergence fields that no longer hold**
(after step 1; after SJL-14's cut-over), with this family's pin move". After step 1 that revision is corpus revision
39, merged in Broiler-Platform/Broiler.JS#1116 as `e4b6b49e`. It retires every `divergence.broiler-vm` field of the
`syntax` area, the corrections step 1 makes, which bundle
[`sjl-13-001`](../../../../docs/evidence/sjl-13-001/README.md)'s part H found no longer holding, under the owner's
ruling of 2026-11-11 on its reading 7 ("Counts as match"; not taken: "Verdict of its own"), which names SJL-13's WP9.4
for it. It also retires those of the regular-expression area's row S9b, which step 1's delimiting of a literal that
ends in a backslash corrects (the bundle's row T33, and its section 5's finding). Among the retired fields are row
P15b's, which the decision's list of the rows the vectors carry does not name, though the `syntax` vectors carry it.
Revision 38, merged after step 1, kept them. This family's vectors pin moved to revision 39 in `b781ebb`, before step
2's base, and on it the conformance root matches those vectors with no `divergence.broiler-vm` field and moves no other
verdict. The retirement after SJL-14's cut-over is still to come. The decision is left as written.

*(Noted 2026-12-03, at the move of this family's vectors pin to Broiler.JS's corpus revision 45, on the branch
`vm-pin45` before it merges; the decision and the note above are left as written.)* This decision says "SJL-15's
`semantics` vectors follow the same route (decision D61)". After SJL-15.3's window 1, merged as `7661ae1e`
(Broiler-Platform/Broiler.VM#240), which takes hand-off H20 (the note of 2026-11-30 under the hand-offs), that revision
is corpus revision 45, merged in Broiler-Platform/Broiler.JS#1156 as `783e57592d09ac4410a169de6300fb8b7c9e7400`. It
retires every `divergence.broiler-vm` field of the `semantics` area: those of row LB1, `continue` to an outer label of a
loop's label set, which its row names as H20's, and that of row AB1. Bundle
[`sjl-15-001`](../../../../docs/evidence/sjl-15-001/README.md)'s part E lists them in its class C1. The revision adds or
removes no vector. This family's vectors pin moves to it on the branch `vm-pin45`, before window 2's branch is cut, and
on it the conformance root matches those vectors with no `divergence.broiler-vm` field and moves no other verdict (the
bundle's `pin-45/`). The decision is left as written.

**Decision D26 - the classification of the corpus** *(revised 2026-10-26, item S1)*. Built at SJL-13.1 by
`scripts/frontend/classify_parse_corpus.py` from test262 metadata, the stage table and both engines' SJL-12 after
baselines, in two configurations (V, this family's request; J, Broiler.JS's), committed with the home's rule. **The
home's corpus runner answers a regular-expression literal, in each configuration, as that configuration's engine
validator answered the input in its SJL-12 after baseline, as the classification records it** (the home holds
neither validator): it refuses a literal, naming the first row the classification names that the stage table bases on
the provider, exactly when the classification expects the input refused in that configuration with such a row among
its first rows, and admits every other literal. A `json` variant is read under the Script goal, as SJL-12's tool read
it (row P04). The reason: rules before runs, the library cannot shape its own expectations. The validators'
disagreements are the engines' (rows R19 and R20), not the library's, which only calls the provider (decision D7); a
provider answering from the classification judges the library's seam without a validator the home does not hold, and
cannot answer otherwise than the baselines did. The plan's text read "in two configurations (V, Broiler.VM's request;
J, Broiler.JS's), committed with the home rule." and its reason "Rules before runs: the library cannot shape its own
expectations." The home's rule could not be run as classified without saying what the runner's provider answers
(item S1).

**Decision D28 - the catalogue's drift** *(revised 2026-10-26, findings F4 and F30, item S3)*. **Its cells are not
edited** (`early-errors.md`'s policy). The stage table re-reads both engines' sites at the SJL-13.1 heads (SJL-12.6's
binder; #1075's label check) and the mapping names its digest. **The stage table's `stale_cells` column names the
catalogue cells that no longer hold beyond their line numbers**: `vm_wide_stage` where SJL-12.6 moved a check into the
binder or the parser refuses a half; the `status` of EE0082, EE0137, EE0166 and EE0176, whose "both" is stale for
Broiler.JS since #1075 and wrong for the specification; EX0023's `notes`; and three `js_site` paths. This record
records them as stale. The mapping's revision at the registry commit restates its own sites (decision D12). The
reason: the catalogue reads sites at fixed heads (`completeness.md`), and both engines moved since: SJL-12.6 moved this
family's lowering checks into the binder, and #1075 changed Broiler.JS's label check. The plan's text read "The stage
table re-reads both engines' sites at the SJL-13.1 heads (SJL-12.6's binder; #1075's label check) and the mapping
names its digest."

**Decision D30 - publication and the stream.** The stream version carrying the frontend is **published with the
owner's approval before step 1 merges**; a library not complete is not packable. Before asking, **for every
`Broiler.ECMAScript.*` package this family pins and will re-pin** (`Algorithms`, and `Generation`, which its
architecture tests use), the source diff between the pinned version and the new one is empty or wholly a milestone's
listed in that milestone's cut-over record; `Algorithms`' is empty (decision D9). Admitting it re-pins every
`Broiler.ECMAScript.*` package this family holds, the runtime's `Algorithms` included, in step 1's merge. **At SJL-15's
re-pin the same check covers the frontend's syntax half**: its diff since the version step 2 adopted is empty, or each
change is listed in SJL-15's cut-over record and classified by SJL-15's rule here as a correction by row. Broiler.JS
packs the frontend for SJL-14's pristine consumer from its own commit; a Broiler.JS release that carries the bridge
waits for a published version. The publication itself is the owner's own choice, not taken here. The reason: SJL-D-4
(c); JSD-0082's decision D29's shape. One version serves every package of the stream, so a re-pin carries every
package's changes into the window that adopts it.

*(Noted 2026-11-29, at SJL-15's re-pin, by this family's pin commit, on the branch `vm-pin-2026-11-29` before it merges;
the decision above is not edited.)* The decision reads "**At SJL-15's re-pin the same check covers the frontend's syntax
half**: its diff since the version step 2 adopted is empty, or each change is listed in SJL-15's cut-over record and
classified by SJL-15's rule here as a correction by row." The version step 2 adopted is `0.1.0-preview.11` (Broiler.JS
`e4b6b49e`), and the re-pin admits `0.1.0-preview.13`, published to nuget.org on 2026-11-28 from Broiler.JS `cc69a455`
by its Publish shared libraries workflow, run 46133866748, on the owner's answer of 2026-11-27. Between them the source
diff of `Algorithms`, `Intl` and `Generation` is empty, and the Frontend's is SJL-15.2's ten model commits' alone; none
of its changes has a correction row of bundle `sjl-15-001`'s correspondence, no SJL-15 cut-over record exists, and no
record settles which of the changes are the syntax half's. The owner answered on 2026-11-29, the owner's own ruling and
not one taken under the owner's direction of 2026-10-18. Asked: "Broiler.VM's pin commit (moving the four
Broiler.ECMAScript packages from 0.1.0-preview.11 to the published 0.1.0-preview.13) stops at JSD-0083's decision D30.
D30 requires that the Frontend's syntax-half diff since preview.11 be empty, or that each change be "listed in SJL-15's
cut-over record and classified by SJL-15's rule here as a correction by row". All of the Frontend's 13 changed files
(+5295/−135) come from SJL-15.2's ten model commits. Several of them touch syntax-half files, such as
DeclarationsWalk.cs and DeclarationTables.cs. None has a correction row, because they are additions behind the
off-by-default BuildSemanticModel switch, not corrections. SJL-15's cut-over record does not exist yet. Algorithms, Intl
and Generation are unchanged. Broiler.JS's part B readings say that with the switch off nothing moves, but those are the
session's readings taken after runs were seen. So how to read D30 here is yours. How should the pin commit proceed?"
Chosen: "Off-switch reading (Recommended)": "Your ruling, recorded as yours. The pin commit itself files a listing of
every Frontend change (per commit and file), to be named later by SJL-15's cut-over record. D30's syntax-half check then
counts as satisfied for changes that move no parse answer with the model off, on Broiler.JS's part B and the pin
commit's own before/after runs (any moved answer stops the move). The build inputs outside the package folders are read
as no source diff. No rule or decision text changes." Not chosen: "Correction rows first", "Hold the pin" and "Pin the
Frontend later". So the pin commit files, in bundle
[`sjl-15-001`](../../../../docs/evidence/sjl-15-001/pin-13/README.md)'s `pin-13/listing.md`, a listing of every Frontend
change per model commit and per file, with the three unchanged packages' empty diffs and the build inputs outside the
package folders as Broiler.JS's stage 9 labels them, to be named later by SJL-15's cut-over record; the build inputs
outside the package folders are read as no source diff; and the check of the frontend's syntax half is read as satisfied
for those changes, which move no parse answer with the model off, on Broiler.JS's part B at the ten model commits and on
the pin commit's own before and after runs, in which nothing moved between the tools commit `0ef50e22` and this branch's
`99213fc8` but the vectors report, which moves with the pin: the slice compiler's parse-corpus report over
sub-populations B1 to B5, B4's binding tables and messages among it, and both census outputs, byte for byte; every
`--checks` row; every test262 verdict of the wide manifest in both forms, some exhausted variants spending their
allowance on the wall clock in one run and on fuel in another, as a re-run of one build also shows; the front end's
mapping check, which passes at both; the Release build, with no warning at either; and the full test suite, in which at
`99213fc8` every test passed but rule N37's, the package baseline then still bundle JS-10-017's, and at `a64b579a`, with
bundle JS-10-018 committed, every test passed, each outcome the base's (bundle `sjl-15-001`'s `pin-13/README.md`). That
N37's failure at `99213fc8` is the baseline's lag, and that the exhausted variants' change of allowance is no moved
answer, are the pin commit's readings and not the owner's answer's, for the session or the owner to confirm before the
merge. That is this decision's check as the owner's answer reads it at SJL-15's re-pin, and nothing else is read as met;
the decision text above is not changed, and no rule is revised.

### Decisions that bind SJL-14, revised in answer to the findings

Broiler.JS's SJL-14 section records D40 to D56 at SJL-14.1. The findings F21 to F28 and F8 and F9 bear on five of
them, and the owner's answers are these. Each states the decision as revised, and quotes the plan's text it replaces.

**Decision D41 - the compiler and the shared tree at SJL-14** *(revised 2026-10-26, finding F25)*. **At SJL-14 the
compiler parses through the bridge**, which builds Broiler.JS's `AstNode` tree from the shared tree; `PortableCompiler`
and `ModuleSourceAnalysis` read the shared tree directly. **The compiler moves to the shared tree at SJL-15.5, with
the model**; nothing in the engine reads the bridge after that, and the bridge remains only as the obsolete adapter
packages' implementation until their removal version. A work-package revision of SJL-14.3's "in stages ... the bridge
goes" and of SJL-15.5; **SJL-15's clause 10 revised at SJL-14.1, before any evidence and under update rule 5, to add
"and the compiler reads no bridged tree"**, which SJL-15's Broiler.JS rule judges by its deletion search. "The remains
of `SyntaxValidation`" (objective) is read as its compiler-stage checks, which SJL-15.5 deletes. **Its two token
re-scans, `SyntaxValidation.ContainsLegacyOctalLiteral` and `DirectEvalSupport.ContainsStrictReservedWordUsage`, are
deleted at SJL-14's cut-over**, with the direct-eval prefix (decision D44): the library checks their rows at the parse
once the request carries forced strictness, and the reserved-word re-scan refuses legal programs (row R36). The
reason: clause 1 asks that the compiler "parse with" the frontend, and every clause is met with the bridge; moving the
compiler at SJL-14 would port `SyntaxValidation`, `FastFunctionScope` and `FreeNameScan`, which SJL-15.5 deletes, and
other sessions change the compiler daily; without the clause revision, no exit clause would judge the move. The
plan's text read: ""The remains of `SyntaxValidation`" (objective) is read as its `FastTokenStream` re-scans, which
walk the bridge's token chain from SJL-14." (finding F25).

**Decision D44 - what the bridge passes and synthesises** *(revised 2026-10-26, findings F13, F21, F22, F23, F24, F26
and F27)*.
- **The inherited context, at SJL-14's bridge merge** (JSD-0080's "What each engine keeps": "The inherited context
  becomes an option of the request at SJL-14"): Broiler.JS's direct-eval support and `Function` pass strictness, the
  function, method, derived-constructor and field-initialiser flags (a static block's eval sets the function and
  method flags: PerformEval has no static-block parameter), and the dynamic function's parameter and body goals.
  **The derived-constructor flag is computed from the class's heritage** (a constructor of a class with an `extends`
  clause), not from `MemberInits`, which every class constructor has (row R24). The visible private names only where
  Broiler.JS checks them at parse time today, the set otherwise absent so that the check stays the engine's; the
  caller's lexical names absent, as at SJL-13 (decision D16).
- **When the library parses direct-eval code, the bridge passes the caller's strictness in the request**, and
  `DirectEvalSupport` drops its `"use strict";` prefix together with the two places that skip the prefixed statement
  (`TryEvaluateInertProgram`, `TryGetSingleStatement`) and the strict-reserved-word re-scan (decision D41); on the old
  path, while the switch is off, the prefix stays until the cut-over.
- **The bridge serves every Broiler.JS parse entry point** (row R35), each with the request fields it passes:
  `DirectEvalSupport.Validate` and `ValidateIndirectEval`, and direct eval's compile after them, all with the inherited
  context, so that the second parse admits what the first did; `CreateDynamicFunction`'s four compiles, with the
  parameter and body goals; `ShadowRealm.evaluate`; the module loader and `ModuleSourceAnalysis` (the Module goal,
  top-level `await` on); `PortableCompiler`; the debugger; and `RecompileForTiering`, whose goal is hand-off H24.
- The bridge synthesises a linked `FastToken` chain from the shared token stream (`Number`, `CookedText`, `Flags`,
  `CookedInvalid`, keyword facts, **the token's source, offset, length and start location**, `Start`, `End`,
  `Previous`, `Next`); `HoistingScope` and `AnnexBFunctionNames` from **the library's side tables in source order**
  (decision D10: each scope's kind, its declarations, each block-level function declaration with whether it is an `if`
  clause's, the enclosing function's parameter names), `AnnexBFunctionNames` by `RegisterAnnexBFunctionHoisting`'s
  rule; `IsSyntheticFunctionStatementBlock` and **the Annex B.3.4 block, which JSD-0080's decision D23 lists for
  SJL-14: the bridge synthesises it from the shared tree, which keeps raw facts and no rewrite**; `ContainsContinue`;
  `WasParenthesized`; `TokenTypes.Decimal` for the `m` suffix. Not `IsLoopBookkeeping` (the pass sets it). **The bridge
  also refuses an import attribute Broiler.JS cannot honour** (EX0021, an `engine` row, decision D10), as its parser
  does today, with today's exception.

The reason: without the inherited context, from the bridge's merge the library would refuse `eval("new.target")`
inside a function (EA0002) and every other eval-context row the stage table assigns `syntax`, regressions no class
admits. JSD-0080's decision D23 lists the Annex B.3.4 block "in Broiler.JS's plan for SJL-14". `FastScopeItem`'s
dictionary enumerates in insertion order, which the dumps check. The plan's text read:
- "Broiler.JS's direct-eval support and `Function` pass strictness, the function, method, derived-constructor,
  field-initialiser and static-block flags, and the dynamic function's parameter and body goals;" (finding F22: no
  input reaches a static-block flag; F23: the derived-constructor flag);
- "the set otherwise absent so that the check stays the engine's." (findings F21 and F24: the lexical names, the
  strict caller's prefix, every entry point);
- "The bridge synthesises a linked `FastToken` chain from the shared token stream (`Number`, `CookedText`, `Flags`,
  `CookedInvalid`, keyword facts, `Start`, `End`, `Previous`, `Next`);" (finding F27);
- "`HoistingScope` and `AnnexBFunctionNames` from the declarations side table in source order;" (finding F13).

**Decision D45 - Broiler.JS's corrections, and the stage classes** *(revised 2026-10-26, findings F8, F9, F23, F24,
F25, F28 and F32)*. **K1** the strict-mode `NonOctalDecimalIntegerLiteral` (`strict-non-octal-decimal`); **K2** the
digit lookahead after `?.` and `.` (`char.IsDigit`); **K3** the tagged template's raw-segment trimming; **K4** line
terminators in the lexer; **K5** an invalid regular-expression literal refused, not read as division (row S9 of
JSD-0081's correspondence); **K6** the braced-escape decoding, if SJL-11.5 has not landed; **K7** early errors the
parser missed (the catalogue's `syntax` rows Broiler.JS does not check); **K8** the grammar failures Broiler.JS admits
(`completeness.md`); **K9** the regular-expression rows EE0186 to EE0190 and EE0208, only if the provider wraps
Broiler.Regex's validate entry; **K10** rows SJL-14's correspondence adds, among them those this record's
correspondence classes: N11 (the end of input at 0,0); N25 and N26 (the direct-eval prefix's line shift and its
refusal of a hashbang, decision D44); R24 (the derived-constructor flag); R36 (the reserved-word re-scan, decision D41);
T24a, T24b and T24f (a regular-expression token taken as a binary operator, stage E); D40 (a reserved word as an import
specifier without `as`); D63 (the rows Broiler.JS checks in `StrictModeValidator`, which never enters a `case` or
`default` clause: class F on Broiler.JS's side, not class E); P26's Broiler.JS half (the dynamic function's goals); the
scope-close timing of a declared-name conflict (decision D11); and Broiler.JS's tests that assert acceptance past the
contract's limits (`DeeplyNestedSourceTests` and the corpus inputs of rows R12 and R13), which are C3 under SJL-14's
rule or revised at SJL-14. **Class E (early-error stage)**: the `syntax` rows whose catalogue `js_stage` names only
compiler sites (`SyntaxValidation`, `FastCompiler.EarlyErrors`, `Visit*`, `DirectEvalSupport`), for an input P
accepts and P or B refuses, K refusing on both sides (among them `await using` in a script's block, which
`SyntaxValidation` refuses as "Unexpected await" today); **class T (timing)** for those of them checked lazily
(decision D64); both listed by row in SJL-14's `corrections.md` before evidence and admitted in its rule's parts C and
D (E and T) and A (T). JSD-0080's decision D27's listed refusals are C3, not corrections. The reason: the hand-offs of
SJL-3's, SJL-7's and SJL-12's bundles; the milestone's expected list, completed. Decision D10 moves into the parse
every check this family's parser makes, many of which Broiler.JS makes only in its compiler, some lazily; K7 covers
only rows Broiler.JS does not check. The plan's text read "**K10** rows task 1.1 adds." (finding F28) and "for an input
P accepts and P or B refuses, K refusing on both sides;" (finding F8).

*(Note of 2026-11-03, at SJL-14.1, Broiler.JS's finding S14-F1.)* **Class E is revised once more, on 2026-11-03**, under
the owner's direction of 2026-10-18 and as this record revised it on its own findings, and SJL-14's rule
(`docs/evidence/sjl-14-001/decision-rule.md` in Broiler.JS) admits it so. The stage table's `syntax` rows whose check
Broiler.JS makes partly in its parser and partly in its compiler (`js_compiler_only` `partly`), and its parser rows
whose check misses some inputs that its compiler then refuses, make the same move from the compiler to the parse that
class E names, and the wording by row left such inputs unclassified. Class E now reads: an input P accepts and P or B
refuses, K refusing on both sides, with a SyntaxError whose shared code is a `syntax` row of the stage table, where
either the row's catalogue `js_stage` names only compiler sites (`SyntaxValidation`, `FastCompiler.EarlyErrors`,
`Visit*`, `DirectEvalSupport`; `js_compiler_only` `yes`), or the row's `js_compiler_only` is `partly` or `no` and
bundle `sjl-13-001`'s classification expects the input refused in configuration J with that row among the rows whose
codes may come first; a row the stage table marks `not-checked` is never class E. The sentence it replaces read
"**Class E (early-error stage)**: the `syntax` rows whose catalogue `js_stage` names only compiler sites
(`SyntaxValidation`, `FastCompiler.EarlyErrors`, `Visit*`, `DirectEvalSupport`), for an input P accepts and P or B
refuses, K refusing on both sides (among them `await using` in a script's block, which `SyntaxValidation` refuses as
"Unexpected await" today)". Class E's rows by the first condition, class T and the rest of D45 are unchanged; the
rows and the finding are in SJL-14's `corrections.md`, and Broiler.JS's `docs/roadmap/SharedLibraries.md` records the
revision with SJL-14's decisions. Both are filed in Broiler.JS's own change and observed until it merges.
*(Note of 2026-11-15: that change, SJL-14.1's records, merged into Broiler.JS's default branch on 2026-11-03 in
Broiler-Platform/Broiler.JS#1100 as `d8f146026bd69d2182be9d3c7aa9b85e016179c6`, observed, and carries both; the sentence
"Both are filed in Broiler.JS's own change and observed until it merges" did not move when it merged, as it should have.
The X6 note above names the same merge. The text above is left as written.)*

*(Note of 2026-10-27, decision D-asi.)* K10's rows include **P16b**, automatic semicolon insertion in a for statement's
head: Broiler.JS accepts a line break where the head's first `;` belongs after a `var`, `let` or `const` declaration,
at P and K, and the loop runs as though the `;` were written (the correspondence's probes PP11 to PP13 and PE01 to
PE03). K8's `completeness.md` does not list it. K10's list above, from "N11 (the end of input at 0,0)" to "and
Broiler.JS's tests that assert acceptance past the contract's limits", is read with P16b among its rows; nothing else
in D45 changes. T24a, T24b and T24f, which it names, keep their entry, and T24b and T24f also record the answer
where `;` or the end of input follows the literal (decision D-t24).

**Decision D46 - messages** *(revised 2026-10-26, findings F8 and F24)*. V8-style text rendered from identifiers;
**the texts hosts and tests read are kept** ("Unexpected await", which the shell's retry reads, and the texts
Broiler.JS's tests assert); any other change is class M, listed by a generated table, among them N25's move (a strict
caller's eval positions, one line less once the prefix goes, decision D44) and, if the dynamic function's goals are
used, N27's, with the same exception type; SJL-14's correspondence records the inherited-context probes' message
texts, positions included, for that table. "Unexpected await" stays the text of a refusal of `await`, `for await` or
`await using` at a top level whose request had the switch off (decision D10), which the shell's retry reads. The
changelog states the rendering change once. The reason: SJL-D-11; a changelog entry per message would repeat the
generated table. The plan's text read "any other change is class M, listed by a generated table; the changelog states
the rendering change once."

**Decision D47 - limits and the parse thread** *(revised 2026-10-26, finding F26)*. Broiler.JS passes the library's
supported maximum nesting. Two alternatives were weighed. **(a), taken for SJL-14: the parse runs on a thread with the
stack the library documents**, reused across parses rather than created per compile, the hop skipped when the compile
already runs on a thread the engine started with that stack; the parse uses no `StackSegment`. **The entry points that
parse off `CompilationStack` enter the parse thread**: direct and indirect eval's validation parse
(`DirectEvalSupport.Validate`), `PortableCompiler` and `ModuleSourceAnalysis` (row R35's J2, J4 and J6; the two token
re-scans, J3 and J5, are deleted at the cut-over, decision D41), so that the library's limits are checked on the stack
the tree-depth derivation (decision D14) assumes. **(b) The library's explicit stacks** (decision D14's fallback),
which need no thread but are the larger library change. JSD-0080's decision D27's listed refusals are enumerated by
differencing corpus outcomes against the SJL-12 baselines, run on the stack those baselines record. SJL-14's rule
measures the interval with the hop. The reason: JSD-0080's decision D27, and its "What each engine keeps" ("Stack
segmentation, if it keeps it" is Broiler.JS's): the library holds no engine type. (b) is taken, by a library change in
a dark merge, if SJL-14's measurement shows the hop's cost. The plan's text ended "the parse uses no `StackSegment`."
(finding F26).

## The owner's decisions of 2026-10-27

*(Added 2026-10-27.)* SJL-13.2's first runs of the `syntax` vectors, Broiler.JS's corpus revisions 29 and 30 (its
branch `sjl-13-2-vectors`, bundle `sjl-13-001`'s README there), stopped on two items the correspondence did not hold
as the runs showed them. Each was decided on 2026-10-27 as recommended, under the owner's direction of 2026-10-18
quoted above: "Please do all recommended decisions and skip waiting for review." Each is recorded here as the owner's
decision of 2026-10-27. The plan's numbers D1 to D74 are all assigned, so the two carry the names the work gave them,
**D-asi** and **D-t24**, and no plan number. Neither changes a sub-area's verdict, another row's class, the corrections
step 1 makes, a hand-off's owner or any rule, and the decisions of 2026-10-26 stand as recorded.

**Decision D-asi - automatic semicolon insertion in a for statement's head (row P16b).** Broiler.JS accepts the vector
`syntax/lexical/asi/0009`, `for (var i = 0` LF `i < 1; i++) ;` under PerformEval, which ES2026 refuses: no semicolon
is inserted where it would become one of the two semicolons of a for statement's head (12.10.1). The correspondence's
row P16 recorded Broiler.JS's automatic semicolon insertion as the specification's, class same; it was read from
test262's `test/language/asi` tests, none of which puts a declaration before the line break.
- **It is not a falsification of this record.** It is none of the clauses of "Falsified if": the classification
  explains every corpus input (none holds the construct), and no shared code, compilation, tokenizer agreement or
  tree-depth derivation is in question.
- **It is a gap in the correspondence, and the correspondence answers it.** P16 is narrowed by a dated note to
  automatic semicolon insertion outside a for statement's head. A new row, **P16b**, records both engines' answers,
  read from code and probed in both engines at the correspondence's heads (probes PP11 to PP19 and PE01 to PE09).
  Broiler.VM refuses the line break where either semicolon belongs, as the specification does. Broiler.JS accepts
  it after a `var`, `let` or `const` declaration, and refuses it after an expression and where the second semicolon
  belongs.
- **P16b's class is correction of Broiler.JS, and SJL-14 answers it** as decision D45's other corrections of
  Broiler.JS: K10's rows gain P16b (the note under D45), and hand-off H22 carries it with the rest.
- The reason: each difference the vectors show is classified by a row that holds it (decision D25), and a row read
  from tests that never reach the construct cannot be stretched to hold it. Broiler.VM's answer is the
  specification's, so this family has nothing to correct and step 1's lists do not change.

**Decision D-t24 - rows T24b and T24f where `;` or the end of input follows the literal.** The reading SJL-13.2's run
adds is accepted: where `;` or the end of input follows the regular-expression literal, Broiler.JS completes with the
left operand's value, with no refusal. The rows recorded only the refusal at compilation, "Undefined binary operation
RegExLiteral", which their probes reach by putting an operand after the literal.
- The rows record the new answer beside the one they hold, from a probe of both engines (probes T24B3 to T24B6,
  T24F2 and T24F3; values T24b3 to T24b8, T24f2 and T24f3, among them the vectors' own sources): Broiler.JS accepts
  at P and K and completes with the object, the function or `await`'s value, where the specification divides;
  Broiler.VM divides after `}` and refuses after `await`, as T24f records.
- **The classes stay**: T24b a correction of Broiler.JS, T24f a correction of both, each answered as before (D45's
  K10 for Broiler.JS; step 1 for this family's half of T24f).
- The reason: the mechanism is the one the rows record. The parser takes the regular-expression token as a binary
  operator; with no right operand before `;` or the end it drops the token and keeps the left operand, so the class
  follows, and the answer is now probed rather than read from the vectors' run alone.

## Readings recorded with the stage table

- **The admission walk's refusals reach no corpus input.** Bundle `sjl-13-001`'s part A, kind (B), and part B's S3
  for those refusals are expected to list nothing; they are named so that a move would be classified (decision D18,
  finding F6).
- **Two rows that are not `syntax` have a Broiler.JS parser site**, and a person read both and confirmed their stages:
  EX0021 (`engine`), which Broiler.JS's bridge refuses at SJL-14 as its parser does today and the library never
  reports; and EX0023 (`request`), which the library applies through the goal's await parameter, the rule Broiler.JS's
  parser site applies (decision D10, item S4). No `semantics` row's Broiler.JS site is the parser.
- **The stage table's reading covered every item the correspondence asked of it** (finding F29): the corpus joins;
  positions compared on sloppy, raw and module rows, and codes rather than positions in the classification; the
  validators' differences by configuration; EE0044's two halves; EA0005's stage (`semantics`, so its place at no place
  stays the binder's); the stages of the rows behind P08, P15b and P24; and the strict legacy-octal rows' Broiler.JS
  stage.
- **The catalogue's stale cells are named** in the stage table's `stale_cells` column and recorded here as stale, the
  label-set rows' `status` among them (decision D28, findings F4 and F30, item S3).
- **The classifier pins two of the correspondence's analysis tables by digest**: `rows-P-baseline.tsv.gz` and
  `rows-P-agree.tsv.gz`. This record's change retains bundle `sjl-13-001`'s `correspondence-runs/` byte for byte as
  assembled, every `hashes.txt` verifying, and both files' digests equal the classifier's pins (item S2).
  *(Note of 2026-10-27: the probes of decisions D-asi and D-t24 joined `correspondence-runs/` on 2026-10-27 as new
  files only, and the `hashes.txt` of `probes/`, `vm/` and `js/` were written again over every file each holds, each
  earlier line unchanged. `analysis/` is untouched, so both pinned digests still hold.)*

## The correspondence's findings, and what answers each

| Finding | What it found | Answered by |
|---|---|---|
| F1 | Three more `JsParser` sites serve one rule; the library's code at an uncovered arrow head was unsaid | Decision D12, revised; the registry commit's sites; part B's class R2 |
| F2 | Two binder sites of split other codes serve one rule; `Declares` serves two, at no place | Decision D12, revised; part B's class R2 with its place |
| F3 | What "one new code per meaning" means at a binder site serving several conditions | Decisions D12 and D7, revised |
| F4 | The mapping's and the catalogue's cited sites are stale | Decisions D12 and D28, revised; the stage table's `stale_cells` |
| F5 | The checks lane pins codes and texts revision 19 and step 1 change | Decision D12, revised; the registry commit's and step 1's files |
| F6 | EX0029 has no owner after step 1; the BigInt classes are empty on the corpus | Decision D18, revised; (b) record only, section "Readings recorded with the stage table" |
| F7 | EX0023's emitter and the top-level-`await` checks row | Decisions D10, D11 and D12, revised |
| F8 | Top-level `await` is a Broiler.JS switch of the Script goal too | Decisions D10, D45 and D46, revised |
| F9 | This family's parse-stage lists are cascades, not all errors | Decision D11, revised; part B's classes S7 and S8 |
| F10 | Diagnostic anchors have no decision and no class | Decision D15, revised |
| F11 | D15's wording on offsets | Decision D15, revised |
| F12 | The adapter reproduces this family's computed facts, one of which differs from the specification | Decision D15, revised; hand-off H19 |
| F13 | The library's outputs name no strictness, and the side table only declarations | Decisions D10 and D44, revised |
| F14 | D20's deletion list, X6 and I5, member by member | Decision D20, revised; X6 |
| F15 | Four binder checks waited on the stage table | Decisions D10 and D20, revised, as the stage table decided |
| F16 | The import-phase proposal flag must be one per form | Decision D17, revised |
| F17 | Part F as written fails on escaped identifiers | Decision D21, revised; hand-off H23 |
| F18 | The left-operand gap has four shapes, and its class is an implementation limit | Decisions D14 and D23, revised |
| F19 | The corrections step 1 makes reach no test262 file; the columns' wording | Decision D25, revised; section "The corrections step 1 makes" |
| F20 | The native whole-suite floor still holds the unsupported row the bytecode floor retired | Decision D13, revised |
| F21 | The caller's lexical names | Decisions D16 and D44, revised |
| F22 | "Static-block flags" name no input of either engine | Decision D44, revised |
| F23 | Broiler.JS's derived-constructor test admits `super()` in a base-class constructor's eval | Decisions D44 and D45, revised |
| F24 | A strict caller's direct eval in Broiler.JS is positioned in a composed text | Decisions D44 and D46, revised |
| F25 | The two token re-scans should be deleted at SJL-14 | Decision D41, revised |
| F26 | The bridge and the parse thread must name every Broiler.JS entry point | Decisions D44 and D47, revised; hand-off H24 |
| F27 | The bridged token facts | Decision D44, revised |
| F28 | SJL-14's corrections list gains the rows this correspondence classes | Decision D45, revised |
| F29 | What the stage table must read and do | Record only: section "Readings recorded with the stage table" |
| F30 | This family's binder still refuses `continue` to an outer label of a label set | Decision D28, revised; hand-off H20 |
| F31 | JSD-0071's export-name check belongs to SJL-13 | Decision D39, revised; JSD-0071's dated note; hand-offs H11 to H17 carried here |
| F32 | P26's correction of this family has no step | Hand-off H18; part A's kind (F) and part B's class F never name P26 |
| S1 | The home's runner holds neither engine's validator | Decision D26, revised |
| S2 | The classifier pins two analysis tables kept in this repository's bundle | Record only: they are retained byte for byte, digests checked |
| S3 | The stage table's `stale_cells` | Record only: decision D28 |
| S4 | Two non-syntax rows with a Broiler.JS parser site | Record only: read and confirmed |

*(Note of 2026-10-27.)* SJL-13.2's first runs of the `syntax` vectors added two items, each answered by an owner's
decision of 2026-10-27: Broiler.JS's acceptance of `syntax/lexical/asi/0009`, which no row of the correspondence held
(decision D-asi, row P16b), and Broiler.JS's completion of T24b's and T24f's sources where `;` or the end of input
follows the literal (decision D-t24).

## The rules' changes from SJL-13's plan

SJL-13's plan wrote the three rules in full before the correspondence existed. Each is filed with the owner's
decisions of 2026-10-26 applied, and each change is listed here with the finding it answers, not in the rule. "The
plan's section 4.1" is bundle `sjl-13-001`'s area rule, "4.2" bundle `sjl-13-002`'s, and "4.3" the home's rule.

### Bundle `sjl-13-001`'s area rule (the plan's section 4.1)

1. **Numbers and date at filing.** "<filing date>" reads 2026-10-26 and "JSD-<next>" reads JSD-0083, with the link's
   file name `0083-the-shared-syntax-library-and-the-wide-path.md` (free at Broiler.VM `4cf9ca4`; the records step
   re-checks it at filing and changes both if another JSD has taken 0083). Answers no finding.
2. **"What step 1 changes", its heading**: the decisions named gain D11 and D15. Answers F9 and F10.
3. **"Registry revision 19"**: a meaning is the kind of fact a registry row states, not a catalogue condition, and the
   three groups that let a binder site keep one constant are named (decision D12 as revised); the registry commit
   changes the code at every `JsParser` or binder site that serves one rule alone, the split other codes' sites
   included, each named by member. Answers **F1**, **F2** and **F3**.
4. **"Consolidation at the parse"**: the sites serving several rules are named by member, the binder's `Declares`
   check among them with its place; the code the library reports at an uncovered arrow head is stated. Answers **F1**
   and **F2**. `ParseObjectBindingPattern` joins the sites after review: an arrow head reaches its two refusals with
   no cover (the correspondence's D12-5 and D12-9).
5. **"The parse"**: how the library applies the top-level-`await` switch, with no diagnostic of its own (decisions D10
   and D11 as revised). Answers **F7**. The same bullet's last sentence names the four left-operand shapes. Answers
   **F18**.
6. **A new bullet, "The first refusal"** (decision D11 as revised). Answers **F9**.
7. **"The admission walk"**: EX0029 joins the BigInt refusals; the walk runs on every entry point that parsed with
   `JsParser`; no corpus input reaches one of them. Answers **F6**.
8. **"What does not change"**: the adapter's computed facts, `JsParser`'s top-level-`await` rule among them, and the
   diagnostics' places (decision D15 as revised). Answers **F10** and **F12**.
9. **"What earlier bundles taught", part C**: the base compiles all four shapes. Answers **F18**.
10. **"The registry commit"**: the sites of D12 as revised, and the three `--checks` files whose pinned codes and
    texts revision 19 changes. Answers **F2** and **F5**.
11. **Part A, C1 kind (F)**: the rows step 1 corrects are named, from both columns of the correspondence, and the
    corrections handed on admit nothing. Answers **F19** and **F32** (P26 is never listed).
12. **Part A, C3**: the four shapes; never kind (F). Answers **F18**. Not from a finding: C1's "of three kinds"
    reads "of four kinds", the number of kinds it names, (R), (G), (B) and (F).
13. **Part A, "How it is read"**: the native floor's unsupported row (decision D13 as revised); kinds (B) and (F)
    expected to list nothing. Answers **F20**, **F6** (b) and **F19**.
14. **Part B, class R2**: confined to the sites serving several rules, named by member, the binder's `Declares`
    included with its place; the arrow head's code. Answers **F1** and **F2**. `ParseObjectBindingPattern` joins the
    sites after review, as in item 4.
15. **Part B, class S, kind S3**: EX0029's refusal beside the BigInt refusals. Answers **F6**.
16. **Part B, class S, new kinds S7 (first refusal) and S8 (scope order)**. Answers **F9**.
17. **Part B, class F**: the rows named, as part A's kind (F). Answers **F19** and **F32**.
18. **Part B, class L**: the four shapes; never class F. Answers **F18**.
19. **Part B, "no ordering, template or position class"**: the diagnostics' places are this family's at the base,
    the binder's report at no place excepted under R2. Answers **F10**.
20. **Part B, "How it is read"**: binder sites in R2; one diagnostic per refused input from the after commit. Answers
    **F2** and **F9**.
21. **Part C, population and configuration**: the fifth row holds the four shapes, and its reason cites row R14.
    Answers **F18**.
22. **Part D, MET**: I5 registers the binder's checks member by member (decision D20 as revised). Answers **F14**.
23. **Part F, configuration**: the field map and HTML-like comments off (decision D21 as revised). Answers **F17**.
24. **Part F, "How it is read"**: what `SliceToken` keeps, and T13 handed to SJL-15.4. Answers **F17**.
25. **Part H, "How it is read"**: the vectors carry the corrections step 1 makes; the Module-goal ones are shown by the
    probes (decision D25 as revised). Answers **F19**.

Unchanged: the header's milestone, owner and EX-30 sentences; "What this file is"; the other parts of "What earlier
bundles taught"; the tools, after and base commits' conditions; part A's population, configuration, completeness,
comparison, kinds (R), (G) and (B), C4, "no C2", "no C5" and MET; part B's population, configuration, completeness,
control, comparison, classes R, S1, S4, S5 and S6, and MET; part C's controls, comparison and MET;
part E; part G; part H's rule; part I; part J; "Revisions"; "What this file does not decide".

### Bundle `sjl-13-002`'s area rule (the plan's section 4.2)

1. **Numbers and date at filing.** "<filing date>" reads 2026-10-26 and "JSD-<next>" reads JSD-0083 (re-checked at
   filing, as rule 4.1's). Answers no finding.
2. **"Step 2 changes no outcome, no byte and no diagnostic"**: the lowering computes the adapter's facts by
   `JsParser`'s rules, the top-level-`await` rule included, and places diagnostics as step 1 did (decision D15 as
   revised). Answers **F12** (and F10 at step 2).
3. **Part B, population, configuration, controls and comparison, and "Step 2 changes no outcome"**: sub-population
   B5, the ordered module specifiers `JsCompiler.Requests` returns, joins B1 to B4; the comparison reads B5's
   specifiers, the control changes one, and a specifier list that differs for a B5 input accepted at both is a
   regression, with no class. Not from a finding of the correspondence: the plan gave rule 4.1's part B the
   sub-population B5 the tools commit adds (decision D27) and left rule 4.2's at B1 to B4, though step 2 rewrites
   `JsCompiler.Requests`, which walks `JsSyntax`. Found in review.

Everything else is unchanged. Part C's fifth row holds the four left-operand shapes through bundle `sjl-13-001`'s
part C, which it cites (F18); part B admits no class, so step 2 keeps step 1's single diagnostic per refused input
(F9).

### The home's rule, Broiler.JS's bundle `sjl-13-001` (the plan's section 4.3)

1. **Numbers and date at filing.** "<filing date>" reads 2026-10-26 and "JSD-<next>" reads JSD-0083 (re-checked at
   filing, as Broiler.VM's rules). Answers no finding.
2. **"The syntax half"**: how the library applies the `request` row, with no diagnostic of its own (decision D10 as
   revised). Answers **F7**.
3. **"The two configurations"**: V never sets top-level `await` for the Script goal; J sets the proposal flags one per
   form, the two call forms on and the two declaration forms off (decision D17 as revised), and top-level `await` per
   goal as Broiler.JS's options set it (decision D10 as revised); the provider in both answers as part A says.
   Answers **F8** and **F16**, and the stage step's first item (the runner's provider).
4. **Part A, configuration**: the runner's regular-expression provider in each configuration answers from the
   classification (decision D26 as revised); a `json` variant is read under the Script goal. Answers the stage step's
   first item; the `json` reading is the classification README's, not a finding.
5. **Part G, population**: the four left-operand shapes (decision D14 as revised). Answers **F18**.
6. **Part H, MET**: the caller's lexical names are listed as absent with decision D16's reason (decision D16 as
   revised). Answers **F21**.
7. **Part A, configuration and admitted outcome L, and part G, MET**: a refusal at either limit reports its depth;
   L admits a refusal with the contract's nesting diagnostic (EX0011's shared code) past the nesting parameter the
   configuration sets, or with the tree-depth diagnostic (EX0012's) past the library's tree-depth constant, which no
   configuration sets; part G expects each source refused with its own kind's diagnostic. The plan named "the
   contract's nesting diagnostic" for both, and the left-operand charge of decision D14 is EX0012's. Found in review;
   no finding of the correspondence.
8. **Part A, comparison, and part H, configuration**: each script is committed to the bundle's `tools/` after this
   file and before any run of its part, and part A's reads only the runner's report, the classification and the
   catalogue's shared codes, with no expectation of its own. The plan said "a script committed to the bundle with
   this file"; neither script can be written before the library writes what it reads (the runner's report, the
   library's `PublicAPI.txt`). Part A's "How it is read" says why its script cannot move an expectation. Found in
   review; no finding of the correspondence.

Unchanged: the header's milestone, owner and EX-30 sentences; "What this file is"; "Which part reads which clause";
"As classified"; the commits; part A's population, completeness, controls and MET; parts B to F; part G's
configuration; part H's population and controls; "Revisions"; "What this file does not decide".

## Decision

1. **All five sub-areas move to `Broiler.ECMAScript.Frontend`**, under X3's constraints: a request with providers and
   limits, an immutable tree with full spans and raw facts, side tables ordered by source position, and diagnostics
   with shared codes, in the library's order (decisions D6 to D11, D14, D15, D17 and D32). SJL-13.2 writes it in the
   home, against the parse corpus as classified, the `syntax` vectors and fuzzing.
2. **The syntax half** reports the grammar and every early error either engine's parser reports at parse time today,
   and applies the `request` row through the request's switch; it never reports an `engine` row (decision D10). The
   stage table in the home records the assignment row by row.
3. **This family's wide path** parses with the library at step 1, through an adapter that reproduces every anchor,
   offset, computed fact and diagnostic place (decision D15), with an admission walk for the policy and limit
   refusals `JsParser` made (decision D18) and the binder's checks of `syntax` rows deleted (decision D20); at step 2
   the lowering, the numeric admission and the binder read the shared tree (decision D19).
4. **Registry revision 19** is minted at step 1's registry commit, one code per meaning a split row leaves, a meaning
   being a registry meaning group (decision D12); test262 regrades only the three language rules coded 2104.
   *(Noted 2026-11-04: the owner's decision of 2026-11-04, recorded under decision D12, replaces the clause after the
   semicolon. Revision 19 mints no code for the three language rules coded 2104, so test262 regrades nothing. EE0021
   and EX0024 take new codes minted as defensive. EX0013, EX0020 and EX0030 take new codes with real source cases,
   carried by the retained source corpus's refused requests. Whether EX0013 can be reached is open, as that note
   records.)* *(Settled 2026-11-04, later, by the owner's decision "Defensive too", recorded under decision D12. In the
   note above, "EE0021 and EX0024 take new codes minted as defensive." now reads "EE0021, EX0024 and EX0013 take new
   codes minted as defensive."; "EX0013, EX0020 and EX0030 take new codes with real source cases, carried by the
   retained source corpus's refused requests." now reads "EX0020 and EX0030 take new codes with real source cases,
   carried by the retained source corpus's refused requests."; and the sentence "Whether EX0013 can be reached is
   open, as that note records." now reads "No public request reaches EX0013, as the further note on decision D12
   records." This note, as first committed on the change that adds it, restated only the last of these, as "EX0013's
   new code is minted as defensive too, so EX0020 and EX0030 alone take source cases.")*
5. **Corrections.** This family's are the rows section "The corrections step 1 makes" names, made at step 1;
   Broiler.JS's are SJL-14's.
6. **The deletion lists** are X6's (decision D20). Broiler.JS's half is completed at SJL-14.1.
7. **The bases** are bundles `sjl-13-001`'s and `sjl-13-002`'s, at the first parent of each step's merge, and the
   home's at its library commit (decisions D27 and D35). The rules are committed with this record.
8. **ADR 0011's refusal stands** for what it refuses, and does not reach the library (decision D5).

## What this rejects, and why

- **A package edge from the library to Broiler.Regex now**: it would admit an unadmitted package into this family's
  compiler or move Broiler.JS's pin early (decision D7). The edge is decision D65's.
- **A binder-side copy of the parser's checks**: two producers of one check, which roadmap section 6 item 11 and
  JSD-0014's decision 1 exclude (decisions D20 and D33).
- **A smaller tree depth**: refusals would move with no class; the library is reworked instead (decision D14).
- **Renumbering at step 2**: every renumbering is attributed at step 1's registry commit (decisions D12 and D19).
- **This family's admission or format ceilings inside the library**: JSD-0080's "What each engine keeps" keeps them
  here (decision D18).
- **An engine-only Policy row as an unconditional library refusal**: engine policy would become shared (decision D10).
- **A vector schema revision at SJL-13**: it would need a product merge here before step 1's base, for first codes the
  corpus parts already judge (decision D25).
- **A shared library that reproduces `JsParser`'s recovery or its cascade**: one engine's artefact in a shared
  library, or a class admitting any tail (decision D11, finding F9).
- **A context test at a binder site to split a meaning group**: it would change behaviour at the registry commit, and
  the matcher tells pattern rules apart only by message text (decision D12, finding F3).
- **A position class in part B**: it would admit any move of a place, for every refused input (decision D15, finding
  F10).
  *(Noted 2026-11-09: the owner's decision "Revise rule: bounded class" of that day, recorded under decision D15,
  narrows this. Part B's class N admits the place, or the code, or both, of the one diagnostic of an input refused at
  both commits, where that code is the registry_code of the mapping's `code` row for the library's message's shared
  code, each input listed with both lists. A position class for accepted inputs, or one that moves an outcome, is
  still rejected, and so are ordering and template classes.)*
  *(Noted 2026-11-09, later that day: the owner's decision "Widen N narrowly" of that day's second round, recorded
  under decision D15, narrows this once more, and no further. Class N's kind (code) also takes a binder diagnostic of
  a row of any stage the stage table assigns, where the registry list leaves no other r and the library's one
  diagnostic stands at exactly that diagnostic's line and column, each such input listed with that row and its stage.
  A position class is still rejected wherever N does not reach. The other alternatives that day's decisions did not
  take, "Library finer conditions", "Fix the slice path now", "Record as findings" and "Correction row", are recorded
  under decisions D11, D21 and D15.)*
- **Passing the visible private names or the caller's lexical names at SJL-13**: each would move a run-time check to
  the parse (decision D16).
- **One import-phase proposal flag**: SJL-14 would accept declaration forms Broiler.JS has no deferred namespace for
  (decision D17).
- **Correcting `JsParser`'s top-level-`await` reading at step 1**: part B admits no byte difference of an accepted
  input, and the correction belongs to SJL-15's model (decision D15, finding F12).
  *(Noted 2026-11-09: part B now admits the byte difference of an accepted input for the correspondence's row P37
  alone, by the owner's decision "Correction row + class F" of that day, recorded under decision D15; this
  correction is still rejected at step 1, and still SJL-15's.)*

## Settling condition

This record is settled when SJL-13's clauses 4 to 9 have been judged on bundles `sjl-13-001` and `sjl-13-002`, and
clauses 1 to 3 on the home's bundle `sjl-13-001`, whatever each decides; clause 10 is the record of JS-2's closure that
clauses 4 to 6 settle (decision D33).

*(Noted 2026-11-15, at SJL-13's exit reading, over both repositories' bundles.)* Clauses 4 to 9 are read on bundles
[`sjl-13-001`](../../../../docs/evidence/sjl-13-001/README.md) and
[`sjl-13-002`](../../../../docs/evidence/sjl-13-002/README.md) by the latter's section 10, each at the commit its
evidence was taken, every one read met. Clauses 1 to 3 are judged on the home's bundle `sjl-13-001` (observed,
Broiler-Platform/Broiler.JS#1097 and #1099), clause 3 under that rule's third revision, which is weaker evidence, and
"whatever each decides" takes them as they read. Clause 10's record is the profile's
[JSC-329](../roadmap.corrections.md#jsc-329) with its ledger's JS-2 row, closed on the bundles and not accepted
(decision D33), on the reading JSC-329 records, taken under the owner's standing direction of 2026-10-18, that decision
D33's "JSD-0063's requirements on bundles `sjl-13-001` and `sjl-13-002`" are held by the programme's rules, the home's
read as observed for what no rule of this family reads; the alternative, the row `[PARTIAL]` until a bundle of this
family shows them, is not taken. One word the condition does not settle: clause 8's publication is "read, not judged" by
both bundles, whose rules leave it to the collector's runs. The exit reading takes "judged on bundles" as its own
reading of clause 8 on what both bundles retain, rule I3 in both bundles' part D and the publications at both after
commits; the alternative, judged by a part of a rule, under which no part of either rule judges the publication and the
condition is not met until one does, is not taken. That reading is taken under the owner's standing direction of
2026-10-18 and is not the owner's own answer. So the condition reads met on the bundles, on those readings; the programme
ledger's entry of 2026-11-15, later still, records it. It moves no gate, revises no decision, and accepts nothing. The
condition and the notes above are left as written.

## Correction entries

- **JSC-320**, in this profile's [`roadmap.corrections.md`](../roadmap.corrections.md#jsc-320): JS-2's "Next action"
  in [`roadmap.delivery.md`](../roadmap.delivery.md), which still waited on SJL-12. SJL-13.5 files JS-2's closing JSC
  entries.
- **Dated notes** beside the text they correct, each quoting it, in this record's change (decision D39): SJL-13's
  milestone file (SJL-13.2's scope and done-when, SJL-13.3's step 2 and the shared tokenizer's match, SJL-13.6's fuzz
  campaigns and measurement, clause 10); SJL-15's milestone file (SJL-15.2); the programme roadmap's sections 4, 5, 10
  and 11; `architecture.md` sections 2 and 3.1; `areas/frontend.md` sections 3 and 9; governance section 8; the
  programme README's status and its line on Broiler.JS's `FrontEnd/Semantics` boundary;
  [JSD-0081](0081-regular-expressions-move-to-broiler-regex-under-its-owner-conditions.md) under its decision D18 and
  X5; and [JSD-0071](0071-the-profile-on-the-shared-text-algorithms.md) under "What stays".

## What this record does not decide

- **Broiler.JS's front end**: SJL-14 moves it, files no verdict of its own, and completes X6's Broiler.JS half here by
  a dated note at SJL-14.1.
- **The semantic model**: SJL-15.
- **The library's package edge to Broiler.Regex**: decision D65's, at SJL-15.1.
- **Each publication** of the shared stream: the owner's own (decision D30).
- **SJL-14's measurement clause** while no controlled lane exists: the owner's own choice, put to the owner at
  SJL-14.1.
- **A speed claim of any kind.** Part J of bundle `sjl-13-001`'s rule and part F of `sjl-13-002`'s measure this
  family's compile, and are not gate clauses (decision D24).

*(Noted 2026-11-16, at SJL-15.1, by [JSD-0088](0088-static-semantics-move-to-the-shared-frontend.md).)* Two items above
are answered there. "The semantic model: SJL-15." - SJL-15.1 files the static-semantics area verdict, JSD-0088, this
family's half. "The library's package edge to Broiler.Regex: decision D65's, at SJL-15.1." - JSD-0088 records D65 as no
edge, since SJL-11.4 and SJL-11.5 have not landed, and takes it again by a dated note when both have. The section
"Names" says D57 to D66 are SJL-15's, "filed by their first work packages"; JSD-0088 records each only as the documents
quote it, and records D57, D58, D59, D62, D63 and D66 as quoted nowhere. It reads the "(D60)" of hand-offs H13, H23 and
H25 as the plan's decision and not as the correspondence's row D60. The items and the section are left as written.

## Falsified if

- A corpus input the classification does not explain at library level.
- A shared code that reaches two registry meanings.
- Two compilations of one source that differ.
- The shared tokenizer disagreeing with the slice tokenizer on an input the slice path accepts.
- A tree-depth derivation that cannot admit this family's bound on this family's stack.
