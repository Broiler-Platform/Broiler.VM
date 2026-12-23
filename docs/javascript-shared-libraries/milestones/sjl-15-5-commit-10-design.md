# SJL-15.5 — The design of commit 10: the bridge leaves the compiler

[← Commit plan](sjl-15-5-commit-plan.md) · [Milestone SJL-15](sjl-15-static-semantics.md) · [Roadmap](../roadmap.md)

Written 2026-12-23. This is step 1 of commit 10, the design on paper: what it takes, the files, and a prediction for
every check. Six points were the owner's (Q-10-1 to Q-10-6, section 8), answered
the same day.

All of commit 10 changes Broiler.JS. Paths below are under `Broiler.JS/Broiler.JavaScript.Compiler/`, unless they say otherwise.

---

## 1. Where it starts

| Item | Value |
|---|---|
| Parent | Broiler.JS `main`, `ddf3621af`: commits 1 to 9, and Broiler-Platform/Broiler.JS#1217 (CommonJS modules). CI passed on it |
| Compared against | The same commit |

## 2. What binds commit 10

The rule's part I decides whether SJL-15.5's deletion is done. It asks that "the compiler reads no bridged tree": no reference from the
compiler's project to `Broiler.JavaScript.Parser/Bridge/`, nor to a type the bridge builds. The members that `dispositions.md` (bundle
`sjl-15-001`) keeps as obsolete facades are the only exception. Clause 10 of the milestone says the same.

Since 9g every construct is lowered from the library's node. The old tree still does four jobs:

| Job | Where |
|---|---|
| **A handle for each child.** A parent lowers a child by its bridged node, which the join finds, so that one stack guard measures both paths | `Statements/Shared/`, `Expressions/Shared/`, `Declarations/FastCompiler.FunctionUse.cs`, `…ClassUse.cs` |
| **A fallback.** The old visitors, the for-loop pass and the bridged analyses run where the join is `off` or was dropped | The `Visit*` files, `ForLoopPreparation.cs`, `Declarations/NumericLocalAnalysis.cs` |
| **A second opinion.** In `check` mode each fact is compared with the bridged one | `Syntax/SharedJoin.cs`, the `CheckSame*` methods |
| **An identity.** The compiler's scopes tell functions and fields apart by their bridged nodes | `Scope/FastFunctionScope.cs` |

| Item carried into 10 | Part | What 10 does |
|---|---|---|
| The bridged visitors, the join, the pass, the bridged analyses | 10b, 10d | Sections 4.2 and 4.4 |
| The statements a loop's plan adds, the block for an `if` clause's function, a body's opening brace, the bridge's lists | 10d | Section 4.4 |
| The function's identity in the scopes; `FastFunctionScope`'s disposition | 10c | Section 4.3 |
| The deferral instruments and the free-name scan; the two unsafe counts (157a) | 10e | Section 4.5 |
| The eval chain at `with` and at holder entries | none | Fixed by 6e (184a). 60 probes of such chains agree with node |
| `arguments` under `with` | none | Finding 3, asked (Q-10-6) |
| R-3b-14: a scope between an eval and the function that owns `arguments` binds the name too | none | The plan's old label; its meaning is in the session's backup branch alone. No probe of the 288 on `arguments` shows it |
| R-3a-4 and CI-14's limit | none | Old labels too. The backup branch names them and the part read does not explain them. CI-14 is one of the retired check scripts' rules. Closed as moot, unless the owner knows more |
| The eval-code tests: eight on eval code's own scope, snippet 3a-50's eval form, the Annex B arrow copy, the `arguments` scan's arrows | 10b | Run as probes before and after each part; the tests themselves move with commit 11 |

## 3. Findings that shape the design

1. **A `with` object leaks into every function called inside the `with`.** The record after 9h calls it a function that "reads a
   global". It is wider: `with ({ x: 1 }) f()` changes what `x` means inside `f`, wherever `f` was written, in strict functions, class
   methods and generators too, for reads, writes and `delete`. In 768 probes 606 differ from node.

   **It depends on an option.** With `ScriptHostMode` on, which the shell sets and test262 runs with, a call hides its caller's
   `with` objects, and none of a sample of 241 probes differs. The option is off by default, so an ordinary host has the fault.

   **The cause** is the run-time lookup, which asks every `with` object on the running stack. Each one already knows which
   function's body pushed it. Tried in a scratch copy: the lookup stops at the first object that belongs to another function. In the sample
   the differences fall from 122 to 8, and none appears with the option on. All 8 are calls made from eval code inside the `with`. The change is a few lines
   in `Broiler.JavaScript.Engine/JSContext.cs`, and no lowered tree moves.

2. **The old tree costs 8% of compile time and 16% of its memory** over 4,000 test262 files: 235 of 2,990 ms, and 136 of 850 MB,
   for the bridge and the join. Over 14 large files it is about 10% (8% to 13% between runs) and 18%.

3. **A direct eval's `var arguments` gives the wrong object** in a function whose parameters hold a default or another expression.
   There the body has variables of its own, so `arguments` is a new variable that starts as `undefined`; the engine gives the
   function's object. 15 of 48 probes differ, and 4 of the 288 above. No error is raised, and the form is rare.

4. **`FreeNameScan` can answer from the model.** It is public, and `dispositions.md` keeps it as "a facade over the model's free names
   and captures, each public member answering as today". It takes a tree of the parser package, whose tokens hold the source text, so the
   facade can parse that text again and match the functions by offset. Compared over 8,087 functions:

   | Answer | Functions that differ |
   |---|---|
   | `Dynamic`, `SelfNameReferenced` | 0 |
   | The free names | 1,442. In 1,433 the old scan lists `this`, which is no name. In 9 it misses a name in a pattern's default or key, or in a decorator |
   | Their order alone | 1 |

5. **`FastCompiler`'s base class is a visitor of the old tree.** The class is public and derives from `AstMapVisitor<BExpression>`, with
   46 protected overrides and the public `ToNativeExpression(AstExpression)`. `dispositions.md` does not mention it. It cannot
   stay so and meet part I. The packages are published as previews, so a host could derive from it, though none in this repository does.

6. **Depth stays bounded, and the guard stays needed.** The library refuses a source nested deeper than 512 or a tree deeper than 10,000.
   Trees of thousands of levels are therefore accepted, and lowering them needs the guard that continues on a fresh stack.

## 4. The change

### 4.1 The `with` lookup (10a, if taken)

The lookup of a name at run time stops at the first `with` object that the running function neither pushed nor closed over. The
eval-code form, the other 8 of the sample, is settled in the part. `TryResolveWithObject` is changed, and the other walks over the same
chain are read for the same fault: `CaptureWithScopes` and `IsIntrinsicEvalUnshadowed`. The suspension in `ScriptHostMode` stays as it is.

### 4.2 The fallback goes (10b)

- The old bodies of the visitors, `ForLoopPreparation.cs`, the bridged halves of the numeric analyses and of the scans, and
  `check` mode's comparisons are deleted. The views that read either tree (`MemberUse`, `NumericUse`, `PatternUse` and the others)
  read one.
- The join is always made, and a difference between the trees throws instead of falling back. It has been dropped in none of the compiles
  checked since 4a. `BROILER_JS_SHARED_JOIN` stops meaning anything.
- The tests of the pass itself go with it. Those of a loop's answers stay.

### 4.3 The scopes (10c)

The compiler gets an internal scope type of its own, which holds the library's nodes. The public `FastFunctionScope` and its
`VariableScope` stay as they are, marked obsolete with the removal version `1.0.0`, and the compiler stops using them. This is what
`dispositions.md` says.

### 4.4 The bridge leaves (10d)

- A child is entered by its library node, through an entry of the compiler's own with the same stack guard.
- The statements a loop's plan adds are built directly, and so are the block of an `if` clause's function and a body's opening brace.
- The compile no longer builds the bridged tree or the join. A refusal still carries a token, which the parser package makes from the
  library's diagnostic, outside `Bridge/`.
- `FastCompiler` stops deriving from the old visitor (Q-10-3).

### 4.5 The instruments and the scan (10e)

- The retained bodies and the two deferral counters hold library nodes. An arrow's `this` counts as a capture again. The other unsafe
  count, a closure in a loop's head, came from the renaming, which 9g ended; a test shows it.
- `FreeNameScan` becomes the facade of finding 4, obsolete, and its walk is deleted.

### 4.6 Files

| File | Part | Change |
|---|---|---|
| `Broiler.JavaScript.Engine/JSContext.cs` | 10a | The lookup |
| `ForLoopPreparation.cs` | 10b | Deleted (1,491 lines) |
| `Syntax/SharedJoin.cs` | 10b, 10d | Always made, then deleted (1,049 lines) |
| The `Visit*` files, `NumericLocalAnalysis.cs`, `NumericLoopPlanner.cs`, `TieringRecompileContract.cs` | 10b | Their bridged halves deleted |
| `Scope/` | 10c | The internal type; the public one obsolete |
| `Statements/Shared/`, `Expressions/Shared/`, `Declarations/`, `Syntax/`, `FastCompiler.cs` | 10d | Children by library node |
| `Broiler.JavaScript.Parser/SharedSyntax/` | 10d | A refusal's token |
| `Declarations/FreeNameScan.cs`, `…DeferredBody.cs`, `…CreateFunction.cs` | 10e | Section 4.5 |

**Unchanged**: `Broiler.JavaScript.Parser`'s and `Broiler.JavaScript.Ast`'s public types and the bridge itself, which serve those
packages until `1.0.0`; the Frontend; the module analysis, which is in another project and reads the bridge's tokens.

**Public surface**: `FastCompiler` loses its base class and what it inherits or overrides, and `ToNativeExpression` (Q-10-3). `FastFunctionScope`, its
`VariableScope` and `FreeNameScan` become obsolete. `FreeNameScan`'s free names change as finding 4 lists.

## 5. The split (Q-10-1)

| Part | Takes | Prediction |
|---|---|---|
| **10a** | Finding 1 | Answers move toward the specification, if taken. No lowered tree moves |
| **10b** | The fallback | No move |
| **10c** | The scopes | No move |
| **10d** | The bridge | No answer moves; compiles cost less |
| **10e** | The instruments and the scan | No program's answer moves; the two counters and the scan's answers do |

One records commit follows, docs only. The order matters: with the fallback gone, each view reads one tree, so the handles and
the identities can change type without a second path to keep alive.

## 6. Predictions and checks

Each part against the part before it, and 10e against `main`:

| Check | Prediction for 10b to 10e |
|---|---|
| The lowered tree of every compile of the corpus, as sloppy, strict and module code, and as eval code | Identical |
| The same with the off-by-default numeric switches on | Identical |
| Deliberate mistakes, at least one per kind of statement and expression whose entry changes | Each found, by the trees or the probes |
| test262: all of `test/language`, not a selection as before, since every construct's entry changes | No verdict changed |
| The Integration, BuiltIns, Parser, Compiler, Architecture and Modules tests | Pass, less the tests of what is deleted |
| The probes of commits 7 to 9 and this design's 1,203 | Unchanged from 10a |
| Source nested to the library's limits, on a small stack | Same answers and no overflow |
| Compile cost | 10b and 10c: no change beyond noise. 10d: about 8% less time and 16% less memory on test262's files |
| A search of the compiler's project for the bridge and its types | After 10e: only the obsolete facades |

**Check mode ends with 10b.** Until now it compared facts that a lowered tree might not show. From 10b the comparison with `main`'s build
carries the proof: the tree of every compile, the probes, and test262.

**10a is measured for speed** on code that looks names up inside a `with`, and on code without one. If it slows the latter beyond
noise, it comes back to the owner.

Anything not predicted stops the part and goes to the owner.

## 6a. How commit 10 was made and checked (2026-12-23)

Five commits on five branches of Broiler.JS, `claude/sjl-15-5-10a` to `claude/sjl-15-5-10e`, each on the one before it; 10a is on `main`.
Broiler-Platform/Broiler.JS#1228 to #1232, merged 2026-12-23.

**Departures from the design.**

- **10b takes part of 10d.** Entering each child by its library node, the plan's statements built without a node, and `FastCompiler`'s
  base class went with the fallback. Kept apart, the entry would have needed a second stack guard between the two parts.
- **The bridge refused one source itself**, an import attribute other than `type`, which section 4.4 did not know. The compiler does it now,
  with the same message.
- **The capture-layout check does not count an arrow's `this`**, only the deferral counter does: the check leaves `this` out on both sides by
  its own rule.
- **The comparison leaves out one number**, where a body with variables of its own begins. 10c takes it from the parameters' end, which
  parts the same positions; 216 probes were made for it, and all agree with node.

| Check | Result |
|---|---|
| Lowered trees, 277,320 compiles, 10b against 10a | 3 files differ and no answer does: a column in two, and in one a key read from the script's text and not from a constant |
| The same, 10e against 10b | Identical. 10c and 10d over 6,000 compiles each: identical |
| With the eleven off-by-default switches on, 4,940 compiles | Identical |
| Deliberate mistakes | 12 of 13 found. The other changes no answer in the 216 probes |
| test262 | `test/language`, 23,645 tests, on 10e: 466 fail, and all 466 fail on 10a too. 10a against `main`, 2,188 tests: no verdict changed |
| The six test projects, at 10a and 10e | Pass. 10b, 10c and 10d pass them in CI, on Linux and Windows |
| 5,378 probes, 10e against 10a | Unchanged. Seven more never end by their own source, on both |
| Source 9,000 levels deep, on stacks of 0.5 to 16 MB | Same outcome as 10a on each; without the guard it overflows at 8 MB |
| Compile cost, 4,000 test262 files | 8 to 17% less time and 17% less memory. 14 larger files: about 25% and 14% |
| A search of the compiler's project for the bridge and its types | The two obsolete facades alone |

On the larger files the time falls by more than predicted, as the prediction counted the bridge and the join and not the second lowering's own work.

**Found on the way**, and recorded open: a direct eval in a class field leaks its `var`. `class K { v = (eval("var x = 7"), x) }` finds `x`,
where class code is strict and must throw. It was so before commit 7.

**CI found two things.** A script test read the deleted scan's words in the compiler's source; it reads the new scan's now, and is part of
10b and 10c. And two threads that call `Eval` on one context could make one throw, on `main` before commit 10 too: Broiler-Platform/Broiler.JS#1234.

## 7. What 10 leaves

| Left to | What |
|---|---|
| 11 | The rest of the test migration, the admission files, the comments that still speak of the bridge |
| Version `1.0.0` | The bridge, the Ast and Parser packages' old types, and the obsolete facades |
| Recorded open | Finding 3, if Q-10-6 takes option 1; the items of the earlier designs |

## 8. Questions for the owner

| # | Question | Options | Recommended |
|---|---|---|---|
| **Q-10-1** | Split commit 10? | (1) 10a to 10e as drafted, one records commit after; (2) 10b to 10e as one commit | (1): a difference then points at one kind of change |
| **Q-10-2** | Fix the `with` leak (finding 1)? | (1) Yes, as 10a, from `main`, on its own; (2) keep it recorded; (3) turn `ScriptHostMode` on by default | (1): it is a silent wrong answer in the default mode, and the fix is small and tried. (3) also turns tail calls on |
| **Q-10-3** | `FastCompiler`'s base class (finding 5)? | (1) Remove it with its overrides and `ToNativeExpression`, recorded as a breaking change; (2) keep the public class as an empty shell over an internal compiler, obsolete until `1.0.0` | (1): under either, a class that derives from it can change nothing any more. With (1) it learns so when it is compiled; with (2) it silently does nothing |
| **Q-10-4** | `FreeNameScan` (finding 4)? | (1) The facade over the model, with its differences recorded; (2) keep the old walk, obsolete and unused, which needs a dated change to `dispositions.md` and part I; (3) the facade, adding `this` as the old scan does | (1): the model's answers are the right ones, and 157a accepted the same differences in the counters |
| **Q-10-5** | The second opinion after 10b? | (1) `check` and `off` modes go with the fallback; (2) keep the bridged comparisons until 10d, at the cost of keeping most of the old code one part longer | (1): the comparison with `main`'s build does not depend on them |
| **Q-10-6** | `var arguments` in a direct eval (finding 3)? | (1) Keep it recorded; (2) fix it as a part of its own | (1): rare, and no part of the bridge. The fix is not tried |

**Answered 2026-12-23**, each by option 1:

| Answer | Decision |
|---|---|
| 211a | Q-10-1: 10a to 10e as drafted, one records commit after |
| 212a | Q-10-2: the `with` leak is fixed, as 10a, from `main` |
| 213a | Q-10-3: `FastCompiler` loses its base class, its overrides and `ToNativeExpression`, recorded as a breaking change |
| 214a | Q-10-4: `FreeNameScan` becomes the facade over the model, its differences recorded |
| 215a | Q-10-5: `check` and `off` modes go with the fallback, at 10b |
| 216a | Q-10-6: a direct eval's `var arguments` stays recorded open |

The base-commit question (the plan's open item) is not asked again here. It does not block commit 10.
