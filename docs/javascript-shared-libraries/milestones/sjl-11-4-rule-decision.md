# Before SJL-11.4: three points of its rule

**Written 2026-12-24, and answered the same day (229a to 231a): each by its first option.** The rule is revised by
[`decision-rule-area-revised-2026-12-24.md`](../../evidence/sjl-11-001/decision-rule-area-revised-2026-12-24.md). SJL-11.4 moves Broiler.VM onto `Broiler.Regex` and deletes its own matcher. Bundle
[`sjl-11-001`](../../evidence/sjl-11-001/README.md)'s rule judges it, and three of the rule's sentences no longer fit. No run of the rule exists, so a dated file written now is not weaker
evidence. All three can stand in one file.

## What was checked

Everything part A runs was compared between the rule's commit (`f14f3fff`) and today's default branch.

| What | Since the rule |
|---|---|
| `.github/workflows/test262-evidence.yml` | Three lines: each job's runner, from `ubuntu-latest` to `ubuntu-24.04` (the owner's change of 2026-10-30) |
| `eng/test262-evidence.py`, `eng/run-test262.py`, `eng/compare-test262-forms.py` | Unchanged |
| The pinned suite, the fuel twins, the adversarial programs and the workloads | Unchanged |

The files the rule names were run at today's head, in both forms, and so were row S5's patterns in both matchers.

| Input | Broiler.VM's matcher | `Broiler.Regex` `0.1.0-preview.6`, through Broiler.JS |
|---|---|---|
| Rows S10, M7 and T3's five files | Fail in every variant, as the rule expects of the base | Not run here |
| Row S9b's file, `7.8.5-01.js` | **Passes**, where the rule says that it fails at the base | Not run here |
| `[\k<a>](?<a>x)` and `[\k](?<a>x)`, without `u` | Accepted, and match | Accepted, with the same matches |
| The same with `u` | `SyntaxError` | `SyntaxError` |

## The questions

**Q-11-1: the workflow.** Part A holds it "byte-identical to this file's commit's", which the runner change broke. As written, part A cannot be taken.
1. **Name today's workflow by its blob** (recommended): both runs are dispatched with the workflow at `740a70f8d919ced6cd4bdf31f8bb2408f12fdcf7` and the driver at `55f71ee3da6844dd3e3aeb23ea98d24143222a88`. It admits the one change that was made. Any later change needs
   another dated file.
2. Hold it identical between the two dispatches only. A later change would pass unseen, if it came before the base run.
3. Put `ubuntu-latest` back. The rule then stands, but the runner can change between the two runs, which the owner's change was made to prevent.

**Q-11-2: row S5**, `\k` inside a class beside a named group. Parts A and B list it as a correction: accepted at the base, refused after. Decision D-s5 of 2026-11-01 then read the acceptance as the
specification's answer.
1. **Drop it from both lists** (recommended). Both matchers accept it, so nothing is expected to move. If a refusal did appear, it would count as a regression. This makes the rule stricter.
2. Keep it. The rule would then admit a move away from the answer the owner decided on.

Node refuses these patterns. That does not reopen D-s5, but it is worth knowing.

**Q-11-3: row S9b's file.** Part A says "It fails at the base" and "A change of its verdict is a finding". SJL-13 corrected the file, so it passes now.
1. **Restate the sentence** (recommended): the file passes at the base, and a change of its verdict is still a regression.
2. Leave it. The verdict of the part would be the same, and the sentence would stay wrong.

## What follows

- **Then SJL-11.4 needs a design before code**, with questions of its own: how the adapter charges fuel, how it maps the library's statuses, and how the work is split into commits.
- **While SJL-11.4 is open, nothing else may be merged into Broiler.VM's default branch.** The rule asks that the merge's first parent be the commit its base was made from; if another merge comes
  between, the base runs are void and are taken again. A result of a lane session can wait on its branch.
