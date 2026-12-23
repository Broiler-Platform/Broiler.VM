# SJL-15.5 — The design of commit 8: eval

[← Commit plan](sjl-15-5-commit-plan.md) · [Milestone SJL-15](sjl-15-static-semantics.md) · [Roadmap](../roadmap.md)

Written 2026-12-22. This is step 1 of commit 8, the design on paper: what it takes, the files, and a prediction for
every check. Five points were the owner's (Q-8-1 to Q-8-5, section 8),
answered the same day. Section 6a records how it was built and checked.

All of commit 8 changes Broiler.JS. Paths below are under `Broiler.JS/Broiler.JavaScript.Compiler/`.

---

## 1. Where it starts

| Item | Value |
|---|---|
| Parent | `38211f0c`, the records commit after commit 7, on branch `claude/hopeful-tesla-mziq65`. Commit 7 is open (Broiler-Platform/Broiler.JS#1207 to #1211), so 8 is stacked on it until it is merged |
| Compared against | 7c's code (`51a9f249`), which the records commit does not change |
| Build | SDK 10.0.405, as for commits 6 and 7 |

## 2. What binds commit 8

**The rows.** Row SC1's and row RS1's "4-9", as for commits 4 to 7. Eval code itself is already lowered from the shared tree,
like any program; what is left is the call, the code around it, and what `DirectEvalSupport` reads before it compiles.

| Item carried into 8 | Part | What 8 does |
|---|---|---|
| A direct eval's call, left on the bridge by 4c | 8a | Section 4.1 |
| Eval code's own reads of the bridged tree | 8a | Section 4.2 |
| The copy-out's scope walk in eval code, left by 6c | 8a | Deleted (finding 5) |
| The eval-code test group | 8a | Written with it |
| `Execute`'s three lists | 8e | Asked (Q-8-5) |
| The eval shadow's parenthesised logical target | 8b | Wider than its record (finding 1), asked (Q-8-2) |
| 3e-09 | none | Closed: it gives the specification's answer today (finding 4) |
| R-4-8, `eval("var undefined = 5; undefined")` in a function | none | Closed: it gives `5`, as node does (finding 4) |

## 3. Findings that shape the design

504 probes on 7c's code, each a script in a context of its own, and each also run in node 22. All give the same answer
with the join unset, at `check` and at `off`. 407 agree with node. The other 97:

| Probes | Cause | Finding |
|---|---|---|
| 43 | A logical assignment names a function it should not | 1 |
| 28 | Eval code in a parameter does not see the function's `arguments` | 2 |
| 20 | In a function's eval code, a variable that `delete` removed throws instead of resolving outwards | 3 |
| 5 | None of the engine's: node departs from the specification, as this design reads it | 6 |
| 1 | A second script may declare a `let` that an earlier script declared; no eval is needed | Not eval's; recorded open |

1. **`x ??= (0, function () {})` names the function `x`.** So do `||=` and `&&=`, for any value that is an anonymous
   function but no anonymous function *definition*, and for a parenthesised target beside a direct eval. The specification
   names nothing in either case. A plain `=` is right.

   **The record is too narrow.** It names only the eval shadow's parenthesised target. The form needs no eval: `let x; x ??=
   (0, () => {})` goes wrong in any code. **The cause** is that storing an unnamed function in a variable names it, and `=`
   marks such a value as finished first, while the logical forms do so only for a parenthesised definition.

2. **`function f(a, b = eval("arguments[0]")) {}` throws a ReferenceError**, and `typeof arguments` there is `undefined`. It
   is so in functions, methods, generators and constructors. Eval code in the body is right.

   **The cause** is that the function's `arguments` binding is made when its body is compiled, after the parameters. The
   call already makes it early where a `with` stands around it.

3. **After `delete`, a variable that eval code made is dead to that eval code.** In a function,
   `eval("var f = 1; delete f; typeof f")` throws a ReferenceError where the answer is `undefined`. An outer variable of the
   name is not found either, and a later store is lost. At global level it is right.

   **The cause** is that the eval code is compiled against the variable's own cell. `delete` marks the cell as removed, and a
   removed cell throws when read. The name should then be looked up again, as it is for a global one.

4. **Two recorded items are no longer wrong.** 3e-09's two forms, and fourteen neighbours, give the specification's answers;
   some fix since commit 3e took it. So do nine probes of `undefined`, `NaN` and `Infinity` declared by eval code (R-4-8).

5. **The scope walk 6c kept for eval code changes nothing.** 6c found that no test noticed its loss. A build without it
   gives the same answer to every probe, 33 of the copy-out among them, and passes the Integration tests. The model knows
   the caller's bindings, from the records each call passes.

6. **Where node differs and the engine stands.** A spread argument, `eval(...["x"])`, is still a direct eval. In `a = (eval("var
   a"), 7)` the target is resolved first, so the outer `a` is written. A nested block function does not replace one of its
   name around it (188a), in a block or a `switch`. And a destructured catch parameter does not stop eval code's copy-out
   (Annex B.3.4).

7. **Eval code is parsed twice, and the first parse builds a tree nothing needs.** `DirectEvalSupport` parses the code for
   its early errors, builds the bridged tree and runs the for-loop pass over it. It then asks that tree three small
   questions: is the program empty, is it only literals, is it one constant `eval("…")`. The compile then parses again.

8. **Two of `Execute`'s lists do almost nothing.** The caller's lexical names and parameter names are built and passed at
   every direct eval, and read only to see whether one is `eval`. Every such variable is in the list of captured bindings
   too, which is asked the same. The third, the shadowed bindings, is always null.

**Tried.** A scratch copy held fixes for findings 1 and 2 and the deletion of finding 5. The 71 probes of 1 and 2 then give node's
answer, no other probe moves, and the Modules (237), BuiltIns (3,769) and Integration (6,913) tests pass. Finding 3 was
not tried.

**Found beside it, not this milestone's.** Two CommonJS modules that each declare `var v` share one variable, on the global object,
with no eval involved. It is put forward as a task of its own.

## 4. The change

### 4.1 The call (8a)

`IsLoweredCall` takes a direct eval's call too. The bridged branch becomes one body, given the callee's name and the
arguments from either tree, as `SuperCall` is. The caller's records are found by the callee's offset, as today.

### 4.2 Before the compile (8a)

`ParseEvalCode` returns the library's tree. The three questions of finding 7 are asked of it, by the same rules for empty
statements that a statement list uses. The bridged tree and the for-loop pass are no longer made for that parse, so a direct
or an indirect eval costs less. The compile's own parse does not change.

### 4.3 The `arguments` scan (8a)

`EvalArgumentsWriteScan` decides whether eval code takes its caller's `arguments` plan. It is ported onto `SharedTreeWalk`,
as 6d ported five scans, and in `check` mode must answer as the bridged one does. It reads the source and not the for-loop
pass's output, whose temporaries are never named `arguments`.

### 4.4 The moves (8b, 8c, 8d, if taken)

- **8b.** Every logical assignment marks an unnamed value as finished before the store, at the four sites that store one:
  a plain variable, an eval shadow, a name beyond a `with`, and a name found at run time.
- **8c.** A direct eval's call in a function with an eval among its parameters makes the function's `arguments` binding first.
- **8d.** In a function's eval code, a use of a variable the eval code declared asks whether it was removed, and if so looks
  the name up again. How is settled in the part, since it was not tried: the test must not slow eval code that deletes
  nothing.

### 4.5 `Execute`'s lists (8e, if taken)

The call passes null for the two lists of finding 8, and the code that builds them goes. The public signature stays, with
its older overloads, until commit 10.

### 4.6 Files

| File | Part | Change |
|---|---|---|
| `Expressions/Shared/FastCompiler.LowerCall.cs`, `Expressions/FastCompiler.VisitCallExpression.cs` | 8a, 8c, 8e | The call |
| `DirectEvalSupport.cs` | 8a, 8e | The first parse and its three questions |
| `Declarations/FastCompiler.SharedScans.cs`, `FastCompiler.cs` | 8a | The `arguments` scan; the copy-out's walk |
| `Expressions/FastCompiler.VisitAssignmentExpression.cs`, `…WithReference.cs` | 8b | The logical forms |
| `Statements/FastCompiler.VisitProgram.cs`, `Expressions/FastCompiler.VisitIdentifier.cs` | 8d | The removed variable |

**Unchanged**: the bridge, the Ast library and the Frontend; the numeric tier, deferral and the for-loop pass (9); the eval flag,
which spans every compile made while eval code runs (114a, narrowed by 193a).

**Public surface**: no change predicted.

## 5. The split (Q-8-1)

| Part | Takes | Prediction |
|---|---|---|
| **8a** | The call, the first parse, the scan, the walk's deletion | No move |
| **8b** | Finding 1 | One move, toward the specification, if taken |
| **8c** | Finding 2 | One move, toward the specification, if taken |
| **8d** | Finding 3 | One move, toward the specification, if taken |
| **8e** | `Execute`'s lists | No answer moves; the lowered tree of every direct eval does, if taken |

One records commit follows, docs only.

## 6. Predictions and checks

Each part against the part before it, as for commit 7:

| Check | Prediction for 8a |
|---|---|
| The lowered tree of every compile of the corpus, join at `check`, at `off` and unset | Identical. No join dropped |
| Eval code's own trees: each corpus file compiled as direct eval code too, sloppy and strict | Identical |
| A copy with deliberate mistakes, at least one per moved fact | Each found, by the trees, `check` mode or the probes |
| test262: eval code, Annex B's eval code, `arguments`, `with`, functions, assignment | No verdict changed |
| The Integration, BuiltIns, Parser, Compiler, Architecture and Modules tests | Pass |
| This design's 504 probes, and commit 7's 236 | Unchanged |
| The cost of a direct eval, short and long, run many times | Lower. By how much is measured, not predicted |

**The comparison was blind to eval code** in every commit so far, since it compiles and does not run. The second row closes
that for eval code's own compile. `DirectEvalSupport`'s reads are still covered by the probes, test262 and the test projects alone.

**The moves, if taken.** 8b changes the lowered tree of logical assignments to a name, and 43 probes. 8c changes that of
functions with a direct eval in a parameter, and 28 probes. 8d changes eval code compiled in a function, and 20 probes. 8e
changes every direct eval's tree and no probe. No test262 verdict goes from pass to fail.

Anything not predicted stops the part and goes to the owner.

## 6a. How commit 8 was made and checked (2026-12-22)

Five commits on five stacked branches, `claude/sjl-15-5-8a` to `claude/sjl-15-5-8e`: Broiler-Platform/Broiler.JS#1212 to #1216, merged 2026-12-23.

**Departures from the design.** 8a's scan first missed a destructuring into `arguments`; `check` mode found it. A rule of that scan
that could change no answer was removed. In 8d a removed cell asks for the name again at the read or the store, in the runtime
(`JSVariable`, `EvalShadowVariable`). In 8e the public members of `FastFunctionScope` stay until commit 10, as `Execute`'s
signature does. Two rows of 8a's new tests expected what the probe harness prints, not what the code does; CI found them, and a
second commit on 8a corrects them, merged up the stack.

| Check | Result |
|---|---|
| Lowered trees, 8a against 7c: 332,784 compiles, in six modes, eval code's three among them, join at `check` and at `off` | Identical. The scan's removed rule was dropped after this run |
| Lowered trees of 8b to 8e, each against the one before it, join at `check` | They differ in 21, 163, 30,038 and 1,477 files. 8b's all hold a logical assignment, 8c's and 8e's all hold the word `eval`, and 8d's differ only as eval code in a function. A first comparison listed more, because the comparison numbers labels across a run; each listed file was compiled again on both builds |
| The 504 probes and 58 more, join at `check`, at `off` and unset | The three modes agree. 8a and 8e move none, 8b its 43, 8c its 28 and 8d its 20, all as predicted, and 8d 16 more of the added ones |
| A copy with 21 deliberate mistakes in 8a | 19 found. The other two can change no answer |
| test262, 2,794 tests of eval, `with`, `arguments`, `delete`, functions and assignment, 7c against 8e | No verdict changed: 2,778 pass and 16 fail. Four timed out at 8e while the machine was overloaded, and pass when run again |
| The six test projects at 8e | Pass, but for the two test rows above, which pass once corrected |
| 8d's speed | **It slows one kind of loop.** 14 runs of each build in turn, best of six inside each, nothing deleted. A loop of plain `var` arithmetic in eval code: 156 ms for 148 ms at best and 194.5 for 179.5 at the median, so 5 to 8% slower. The same with an array: no difference (112 for 113, 137.5 for 136). `let` variables, which 8d does not touch: no difference (median ratio 0.998). A shorter loop, three runs each, showed more: 50 to 51 ms for 38 to 43. By 200a this went back to the owner, who keeps it (202a) |
| The cost of a direct eval, 7c against 8e | The same: over four kinds the median ratio is 0.98 to 1.00 (8 runs of each). Lower was predicted |

## 7. What 8 leaves

| Left to | What |
|---|---|
| 9 | The numeric tier's reads, deferral, the free-name scan, the for-loop pass |
| 10 | The bridged visitors' bodies and the join; the eval chain at `with` and holder entries; `Execute`'s signature and its older overloads |
| Recorded open | A `let` declared again by a second script |

## 8. Questions for the owner

| # | Question | Options | Recommended |
|---|---|---|---|
| **Q-8-1** | Split commit 8? | (1) 8a to 8e as drafted, one records commit after; (2) one commit | (1): each part that moves an answer stands alone |
| **Q-8-2** | Fix the logical assignment's name (finding 1)? | (1) Yes, everywhere, as 8b; (2) only beside an eval, as the record has it; (3) keep it recorded | (1): the cause is one, and most of its reach is outside eval |
| **Q-8-3** | Fix `arguments` in a parameter's eval (finding 2)? | (1) Yes, as 8c; (2) keep it recorded | (1): valid code throws, and the fix is small and tried |
| **Q-8-4** | Fix the deleted variable (finding 3)? | (1) Yes, as 8d; (2) keep it recorded | (1), with a limit: if it slows eval code that deletes nothing, it comes back to the owner |
| **Q-8-5** | `Execute`'s lists (finding 8)? | (1) Stop filling them, as 8e, and keep the signature; (2) a new overload without them; (3) leave them to commit 10 | (1): the work at each eval goes, and no public member changes |

**Answered 2026-12-22**, each by option 1:

| Answer | Decision |
|---|---|
| 197a | Q-8-1: 8a to 8e as drafted, one records commit after |
| 198a | Q-8-2: the logical assignment's name is fixed everywhere, as 8b |
| 199a | Q-8-3: `arguments` in a parameter's eval is fixed, as 8c |
| 200a | Q-8-4: the deleted variable is fixed, as 8d, and comes back to the owner if it slows eval code that deletes nothing |
| 201a | Q-8-5: `Execute`'s two lists are no longer filled, as 8e, and its signature stays |

**Asked again by 200a's limit:**

| # | Question | Options | Recommended |
|---|---|---|---|
| **Q-8-6** | 8d slows a tight `var` loop in eval code by 5 to 8% (section 6a). Keep it? | (1) Keep it as it is; (2) make the test cheaper first, then measure again; (3) drop it, and record the fault | (1): only variables that a function's eval code declares pay, and without it valid code throws |

**Answered 2026-12-22**: 202a, option 1.

The base-commit question (the plan's open item) is not asked again here. It does not block commit 8.
