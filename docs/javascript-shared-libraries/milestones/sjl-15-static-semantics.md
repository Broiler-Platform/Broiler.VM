# Milestone SJL-15 — Shared static semantics

[← Roadmap](../roadmap.md) · [Ledger](../status.md) · [Area design](../areas/static-semantics.md)

- **Objective.** The frontend's semantic model is the single source of the facts listed below, and
  both lowerings consume it. Broiler.VM's binder pass, Broiler.JS's scope analysis and every early
  error outside the frontend are gone. Broiler.VM's slice path is rebuilt on the shared tree and
  model, as decision [SJL-D-13](../decisions.md#sjl-d-13) (a) took it.
  The facts are:
  - scopes and their kinds;
  - declarations and conflicts;
  - Annex B.3.3 aliases;
  - per-function flags;
  - reference resolution with dynamic markers;
  - labels and jump targets;
  - private-name environments;
  - module records;
  - named-evaluation names;
  - free names and captures;
  - every early error.
- **Owner roles.** The Broiler.JS maintainer (home, Broiler.JS) and the JavaScript profile owner
  (Broiler.VM). One person.
- **Repositories.** Broiler.JS (home and consumer), Broiler.VM.
- **Waits on.** SJL-13 and SJL-14. It applies decision [SJL-D-13](../decisions.md#sjl-d-13), taken
  on 2026-10-11: (a), the slice path rebuilt, keeping its census counts, slot order and refusals byte
  for byte.

**What each engine keeps.** Each engine keeps its own lowering decisions:

| Broiler.VM keeps | Broiler.JS keeps |
|---|---|
| Manifest admission and its refusals | Its per-iteration `for` lowering |
| Slot and environment-record allocation | Numeric speculation |
| Evaluation scope-map rows | Boxing and deferral |
| Format ceilings | Its expression-tree emission |
| Verification | Its run-time evaluation support |
| Byte determinism | |

---

## Work packages

### SJL-15.1 — Comparison rules

The rules are those of SJL-13 and SJL-14, applied to the semantic half. They are committed first.
They add:

- the slice corpus: its census counts, its slot order and its refusals, in Broiler.VM, which must be
  byte-identical before and after the rebuild. This is the comparison decision `SJL-D-13` once
  planned for choosing between (a) and (b), now the rebuild's acceptance check;
- Broiler.JS's closure-sensitive suites.

**State: done in both repositories.** The area verdict is
[JSD-0088](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md), with Broiler.JS's half of X2 and X6
completed by a dated note on it. Each repository's rule is in its own bundle `sjl-15-001`:
[this family's](../../evidence/sjl-15-001/decision-rule-area.md), with its dated revisions beside it, and
Broiler.JS's. The `semantics` vectors are corpus revisions 42 to 45.

### SJL-15.2 — The semantic model

The frontend gains the semantic model of [areas/static-semantics.md](../areas/static-semantics.md),
deterministic and free of ambient state. It is built against:

- the early-error catalogue of SJL-12, every row;
- test262's early-error tests;
- both engines' semantic test suites.

**State: done.** The model grew from the declarations walk of SJL-13.2
([JSD-0083](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0083-the-shared-syntax-library-and-the-wide-path.md), decision D10), in ten model commits in
Broiler.JS, the last of them `159fd811` (stage 8). The owner published it as `0.1.0-preview.13`, which this family
pins. Broiler.JS's bundle reads part B met at each model commit, and parts F and G met at `159fd811`.

**One condition held until SJL-15.5 was complete** (2026-12-23): `Broiler.ECMAScript.Frontend*` took no change but a model
commit, judged by its own part B, with parts F and G then taken again (Broiler.JS's decision
D-js-last-model-commit).

### SJL-15.3 — Broiler.VM's lowering consumes it

The binder pass of SJL-12 is replaced by the shared model, and is deleted. The lowering reads:

- **resolution:** static (hops, slot) where the model says static, and dynamic for `with` and for
  sloppy direct `eval`;
- **`arguments` need**, which is precise instead of an over-approximation;
- **direct-eval contamination**;
- **Annex B aliases**;
- **private names**;
- **labels**.

**Slot allocation stays in the lowering**, because it is a back-end decision.

**State: done.** Merged as `7661ae1e` (Broiler-Platform/Broiler.VM#240), the rule's window 1.

### SJL-15.4 — The slice path is rebuilt

Under decision [SJL-D-13](../decisions.md#sjl-d-13) (a), taken on 2026-10-11:

- **`SliceStaticSemantics` is rebuilt over the shared model.** It keeps its census counts, its slot
  order and its deliberate refusal of unresolvable identifiers, byte for byte over the slice corpus.
  The refusal becomes a slice admission rule over the model's resolution.
- **`SliceParser` is deleted**, and the slice path parses with the shared syntax library.
- **The slice lowering stays**, with its slot allocation, because that is a back-end decision.
- **Rule N16 is not revised.** The slice manifest keeps its own path, so no manifest moves to the
  wide path.

The profile's JSD records the decision, with JSC entries for the plan sentences it changes.

**State: done.** Merged as `4e86bdb4` (Broiler-Platform/Broiler.VM#243), the rule's window 2, with its evidence in
`e781732b` (#244) and the follow-up for leftovers v05 to v07 in `ac12b836` (#245). `SliceParser`, `SliceTokenizer` and
the slice tree are deleted; the slice lowering and its slot allocation stay, and rule N16 is not revised.
[JSD-0089](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0089-the-slice-path-is-rebuilt-on-the-shared-tree-and-model.md) records the decision, with
[JSC-332](../../../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-332).

### SJL-15.5 — Broiler.JS's compiler consumes it

The following go:

- the compiler's `FastFunctionScope`, `FreeNameScan`, the scope half of `FastScope`;
- `SyntaxValidation`, `FastCompiler.EarlyErrors`, and the early-error checks in `Visit*` methods and
  `DirectEvalSupport.Validate`.

Broiler.JS's Modernization invariant 3 ("The semantic front end is shared … between IL and
bytecode") is closed, extended to the Broiler.VM consumer.

**The compiler also moves here from the bridged `AstNode` tree SJL-14 gives it to the shared tree**, reading the model.
At SJL-14 the compiler parses through the bridge, which builds its old tree from the shared tree, and only
`PortableCompiler` and `ModuleSourceAnalysis` read the shared tree directly (SJL-14.3 as revised the same day).
After SJL-15.5 nothing in the engine reads the bridge, and the bridge remains only as the implementation of the
obsolete `Ast` and `Parser` adapter packages, until their removal version. Clause 10 judges the move.

**State: done** (2026-12-23). Commits 1 to 3g are merged (Broiler-Platform/Broiler.JS#1158, `fa298836`), and 4a to 4d and
the records commit after 4d each by a pull request of its own. Commit 5 ([its design](sjl-15-5-commit-5-design.md)) is
done: 5a to 5e and its records commit were merged by Broiler-Platform/Broiler.JS#1191 to #1196 (2026-12-22). Commits 6 to 10
were merged by Broiler-Platform/Broiler.JS#1197 to #1233 (2026-12-23). Commit 11 ([its design](sjl-15-5-commit-11-design.md)) was
merged by Broiler-Platform/Broiler.JS#1235 to #1239 the same day: [the commit plan](sjl-15-5-commit-plan.md).

### SJL-15.6 — Evidence

Both engines' full suites under the rules:

- Broiler.VM's artifacts byte-identical or classified;
- the slice corpus: census counts, slot order and refusals, before and after;
- determinism in two runs and on two threads;
- fuzzing;
- three modes;
- each compiler's own measurement.

"Each compiler's own measurement" is a rule part of each bundle, part J, and not a gate clause
([JSD-0088](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md),
decision D-measure).

**State: both halves are run, but for Broiler.JS's part J.** Its rule names the base commit `18345e2b` and, since 2026-12-24, the after commit `2e1c8ea9`, where parts A, C, D,
E, H and I read met: [the plan of the runs](sjl-15-judged-runs-plan.md), and [the exit reading](sjl-15-6-exit-reading.md), which reads all eleven clauses met. Bundle
[`sjl-15-001`](../../evidence/sjl-15-001/README.md) reads parts A to I met over both windows, part S met on weaker evidence since 2026-12-24, and part J not
met. The exit reading over both repositories was made and confirmed on 2026-12-24.

---

## Exit gate

**All eleven clauses are read met (2026-12-24, confirmed by the owner), clause 5 and others on weaker evidence:** [the exit reading](sjl-15-6-exit-reading.md). The gate waits
for SJL-14's clause 6 and SJL-3's clause 13.

**Home clauses**

1. The semantic model is implemented under the contract.
2. Every catalogue row is covered.
3. Rule SL9 and the Native AOT probe pass.

**Broiler.VM clauses**

4. The binder pass is gone, and the lowering reads the model.
   *(State: the pass is deleted and the lowering reads the model. Bundle `sjl-15-001` reads parts A to I met over
   both windows, and part J, a rule part and no gate clause, not met.)*
5. The slice path is rebuilt on the shared model: `SliceParser` is gone, and the slice corpus's
   census counts, slot order and refusals are byte-identical before and after, but for the corrections the
   correspondence lists by row before any run (hand-offs H23 and H25), the refusals the library makes in place of the
   slice path's own, and the census lines the library's parse moves, each input listed with its row and class.
   *(Revised 2026-11-16, before any evidence of SJL-15 existed, by the owner's answer to
   [JSD-0088](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md)'s
   decision D-census, "Admit listed rows". The clause ended at "before and after".)*
   *(State: **bundle `sjl-15-001` reads part S, which judges this clause, not met** on the retained runs of both
   windows, by the owner's answer 63a of 2026-12-08. `SliceParser` is gone and every input accepted at both commits
   keeps its artifact and binding table. What fails is census lines outside the listed rows: test262 module-goal files
   that the census reads under the script goal move from parsed to refused. *(Decided 2026-12-24, answer 227a:)* the 72 lines are
   admitted by a dated list that names the 633 module files behind them, so part S reads met on weaker evidence, by
   [the revision of 2026-12-24](../../evidence/sjl-15-001/decision-rule-area-revised-2026-12-24.md).)*
6. Artifacts are byte-identical, or every difference is classified.
7. test262 in both forms meets the rule.
8. Rules N5 to N9, N12, N16 and N19 hold.
9. Every root is published and run in three modes.

**Broiler.JS clauses**

10. Its scope analysis and its scattered early errors are gone, and the compiler reads no bridged
    tree.
11. test262 per path meets the rule. Every correction is listed.

*(Clause 10 was revised on 2026-11-03, before any evidence of SJL-15 existed, by Broiler.JS's decision D41, to add
"and the compiler reads no bridged tree".)*

**Records**

- The profile's JSD for decision `SJL-D-13`, with its JSC entries.
- Broiler.JS's record closing invariant 3.

---

## Evidence bundles

`docs/evidence/sjl-15-001/` in each repository.

---

## Does not do

- **It does not share a lowering, an intermediate form or an emitter.** Broiler.VM's lowering to
  its bytecode (or to the universal bytecode, under UBC-3) and Broiler.JS's lowering to expression
  trees stay their own.
