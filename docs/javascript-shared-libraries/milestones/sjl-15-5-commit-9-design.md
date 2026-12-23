# SJL-15.5 — The design of commit 9: deferral, tiering and the for-loop pass

[← Commit plan](sjl-15-5-commit-plan.md) · [Milestone SJL-15](sjl-15-static-semantics.md) · [Roadmap](../roadmap.md)

Written 2026-12-22. This is step 1 of commit 9, the design on paper: what it takes, the files, and a prediction for
every check. Six points were the owner's (Q-9-1 to Q-9-6, section 8), answered
the same day. Section 6a records how it was built and checked.

All of commit 9 changes Broiler.JS. Paths below are under `Broiler.JS/Broiler.JavaScript.Compiler/`.

---

## 1. Where it starts

| Item | Value |
|---|---|
| Parent | 8e's code (`41bb62f6e`, branch `claude/sjl-15-5-8e`), or the records commit after commit 8 once it is made. Commits 7 and 8 are open (Broiler-Platform/Broiler.JS#1207 to #1216), so 9 is stacked on them until they are merged |
| Compared against | 8e's code |
| Exception | 9a and 9b can start from `main` (`406089c1`): the two files they change are the same there (Q-9-2) |

## 2. What binds commit 9

**The numeric tier** keeps a local that is provably a number as a raw double. Its analyses decide which locals those are, and
its guarded trees compute arithmetic over operands that are not proven, behind a test. **The for-loop pass** rewrites a loop
whose head declares `let` or `using`, and every `for`-`in` and `for`-`of` whose head declares `let`, `const` or `using`. All of
them read the bridged tree. The analyses read the pass's output, so the pass goes last (180a).

| Item carried into 9 | Part | What 9 does |
|---|---|---|
| The for-loop pass, its lists and scope pushes, the rest of rule H | 9d, 9g | Sections 4.4 and 4.7 |
| The numeric-local analyses, the loop planner, the tier-up test | 9e | Section 4.5 |
| Numeric speculation: the guarded trees and the native operands | 9f | Section 4.6 |
| A logical right side compiled twice | 9c | Finding 3 |
| The capture prediction's loop-head exception | 9g | Looked at again when the pass no longer renames a head |
| The deferral instruments: deferred bodies, the free-name scan, their lookup by name, the counting test's blindness | none | Asked: to commit 10 (Q-9-5) |

## 3. Findings that shape the design

1,040 handwritten probes and 1,200 random programs on 8e's code, each also run in node 22. The random programs mix numeric
locals with operands that are not proven, some of which write those locals.

| Set | Differ from node | Cause |
|---|---|---|
| 609 on numeric locals, loop heads and tier-up | 18 | 6 are finding 1 and 5 are finding 2. 5 are one faulty probe, which ends in neither. 2 are deep recursion that overran the time limit; the same recursion run alone ends with the right RangeError |
| 295 on the order of operands | 99 | Finding 1 |
| 136 on a loop's update | 48 | Finding 2 |
| 1,200 random programs | 20 | Finding 1: none differ with the guarded trees off |

The join at `check`, at `off` and unset gives the same answers, on the three handwritten sets without the endless loops.

1. **Wrong arithmetic in ordinary functions.** In a function, `var x = 1; x + (x = 5)` gives 10 where the answer is 6. So does
   any numeric operator whose left side holds a numeric local that a later operand changes: `x + x++`, `x * f()` where `f`
   writes `x`, `x + o.p` where the getter does. No error is raised. A counter read next to a call that advances it is ordinary
   code: `pos * 100 + next() * 10 + next()` gives 101 for 1.

   **The cause** is in the guarded tree. It saves each operand that is not proven, in order, and then computes. An operand that is
   a numeric local is not saved, because it was taken for pure. It is read at the end, after the later operands have run. The
   older form of the tree, behind a switch, has the same fault.

   It is not a fault of this series: 7c's code answers the same, and the file is as it is on `main`.

2. **A direct eval in a `let` loop's update works on the wrong variable.** `for (let i = 0; i < 3; eval("i++"))` never ends, and
   `i += eval("i + 1")` counts wrongly. **The cause** is that the pass renames the loop's variable in the update, and cannot
   rename it inside the eval's text. An update that holds a function already takes another route, which is right.

3. **Compile time grows exponentially with nesting.** For a name found at run time, the right side of a logical or a compound
   assignment is compiled twice, once for a `with` object and once without. Nested, each level doubles the one inside it.
   `(a += (b += …))`, 17 levels deep, takes 8.4 s, where local variables take under 1 s. The record named only the logical forms.

4. **Findings 1 and 2 are small to fix.** With both fixes in a scratch copy, 602 of the 609, all 136, all 295 and all 1,200 agree
   with node. The other seven are the faulty probe and the slow recursion, left out of that run.

5. **The pass cannot be deleted at 9.** The bridged visitors stay whole as the fallback until commit 10, and the fallback needs its
   output. Its entry point is also named, with its signature, by the decision rule of an earlier bundle (D22). From 9g it runs only
   where the join is off or dropped, and in `check` mode, where the plan is compared with it.

6. **The corpus check does not see the off-by-default switches.** Five kinds of speculative local, and the counts, are off unless
   an environment variable turns them on. The comparison has to run with them on too.

## 4. The change

### 4.1 The order of operands (9a, if taken)

A numeric local in a guarded tree is copied to a raw double at its own place in the order. The copy allocates nothing. It is
made only where code can run between the two: a later operand that is neither a literal nor a plain local name, or a later inner
operation on an operand that is not proven, whose `valueOf` can write the local, as in `x + o * 2`. So the common `x + y` stays as
it is. The scratch copy saved every such local, without this test. The older form of the tree gets the same copy.

### 4.2 The eval in a loop's update (9b, if taken)

An update that holds a direct eval takes the route an update that holds a function takes today.

### 4.3 The right side compiled once (9c, if taken)

The two routes share one compiled right side: read the value by the route found, compute, then store by the same route. The order
of what a program can see, a `with` object's traps among it, does not change.

### 4.4 A plan per loop (9d)

For each loop with a lexical head, a plan is made from the library's loop: the temporaries' names in the pass's order, the head's
dead zone, whether the body is nested, whether the test and the update move into the body, and whether the copy back runs in a
`finally`. Nothing is lowered from it yet. In `check` mode it is compared with what the pass built.

### 4.5 The analyses (9e)

The numeric-local analyses, the loop planner and the tier-up test are ported onto `SharedTreeWalk`, as 6d ported five scans. They
see a loop through its plan, so they meet the temporaries and the moved parts where they do today. In `check` mode each must answer
as the bridged one does, with its counts and its reason for each refused local.

**They keep deciding by name.** The model could tell two variables of one name apart, and more locals would then be numeric. That
moves lowered trees, so it is recorded and not taken.

### 4.6 The guarded trees (9f)

The guarded trees and the native operands read the library's expressions: operator, operands, literals and names. An operand that
is not arithmetic is still entered through its bridged node, for the stack guard, until commit 10. `ToNativeExpression` is public
and keeps its signature.

### 4.7 The loops (9g)

A loop with a lexical head is lowered from the library's loop and its plan. What the plan adds, the per-iteration declaration, the
moved test and update and the copy back, is built directly instead of as made-up bridged nodes. The pass's record, and the reads
of it in the lists and the scopes, go with the last loop that needs them.

### 4.8 Files

| File | Part | Change |
|---|---|---|
| `Expressions/FastCompiler.NumericSpeculation.cs` | 9a, 9f | The saved local; the library's nodes |
| `ForLoopPreparation.cs` | 9b | The update's test |
| `Expressions/FastCompiler.VisitAssignmentExpression.cs` | 9c | One right side |
| `Statements/Shared/LoopPlan.cs` (new) | 9d | The plan |
| `Declarations/NumericLocalAnalysis.cs`, `NumericLoopPlanner.cs`, `TieringRecompileContract.cs`, `Declarations/FastCompiler.CreateFunction.cs` | 9e | The analyses and their callers |
| `Expressions/FastCompiler.VisitBinaryExpression.cs` | 9f | The native operands |
| `Statements/Shared/FastCompiler.LowerFor.cs`, `Statements/FastCompiler.VisitFor.cs`, `Syntax/SharedJoin.cs`, `Syntax/FastCompiler.ModelFacts.cs`, `FastCompiler.cs` | 9g | The loops, the join's head rule, the record |

**Unchanged**: the bridge, the Ast library and the Frontend; the tier's switches, their names and defaults.

**Public surface**: no change predicted.

## 5. The split (Q-9-1)

| Part | Takes | Prediction |
|---|---|---|
| **9a** | Finding 1 | One move, toward the specification, if taken |
| **9b** | Finding 2 | One move, toward the specification, if taken |
| **9c** | Finding 3 | No answer moves; the lowered trees of these assignments do, if taken |
| **9d** | The plan, compared and not used | No move |
| **9e** | The analyses | No move |
| **9f** | The guarded trees | No move |
| **9g** | The loops; the pass becomes the fallback's | No move |

One records commit follows, docs only. The order matters: the fixes come first, so that the ports copy code that is right.

## 6. Predictions and checks

Each part against the part before it:

| Check | Prediction for 9d to 9g |
|---|---|
| The lowered tree of every compile of the corpus (332,784 compiles), join at `check`, at `off` and unset | Identical. No join dropped |
| The same with the off-by-default numeric switches on | Identical |
| A copy with deliberate mistakes, at least one per field of the plan and per rule of the analyses | Each found, by the trees, `check` mode or the probes |
| test262: loops, `let` and `const`, closures, operators, assignment, generators, `with` | No verdict changed |
| The Integration, BuiltIns, Parser, Compiler, Architecture and Modules tests | Pass |
| This design's 1,040 probes and 1,200 random programs; commit 8's probes | Unchanged from 9c |
| Compile cost | The analyses run once each, so no change beyond noise |

**The moves, if taken.** 9a changes the trees of arithmetic that has a numeric local before an operand that could change it, and
finding 1's 105 probes and 20 random programs. 9b changes loops with a direct eval in the update, and finding 2's 53 probes. 9c
changes the trees of logical and compound assignments to a name found at run time, and no probe. No test262 verdict goes from pass
to fail.

**9a is measured for speed** on numeric loops, since the guarded trees exist for speed. If it slows them beyond noise, it comes back
to the owner.

Anything not predicted stops the part and goes to the owner.

## 6a. How commit 9 was made and checked (2026-12-23)

Seven commits on seven branches, `claude/sjl-15-5-9a` to `claude/sjl-15-5-9g`: Broiler-Platform/Broiler.JS#1218 to #1225, but for #1220, merged 2026-12-23. 9a and 9b stand on
`main`; 9c stands on 8e with both merged in.

**Departures from the design.**

- **9b takes more.** An eval that runs in the iteration would have seen what the body declares. So did, already, an eval in the test,
  and a plain name in a declarator, a pattern's default or a `switch` case of a function in the head. All have one cause, and are fixed.
- **9g makes the few statements a plan adds as bridged nodes**, where section 4.7 said they would be built directly. Every child is
  still entered by its bridged node, so they go with the rest at commit 10.
- **9a's test for a name** treats every name from outside the function as code: a `var` can stand over a global getter.

| Check | Result |
|---|---|
| Lowered trees, 9g against 9c: 166,392 compiles at `check`, 110,928 at `off` | Identical. Unset and `off` are identical too |
| Lowered trees, 9a against `main`, and 9b against 9a | 8 files, and none |
| The same with the off-by-default switches on | Checked for 9f, over 4,558 compiles: identical |
| Deliberate mistakes | 9a 3 of 3, 9d 20 of 20, 9e 23 of 29, 9f and 9g 19 of 21. Of the eight others, six can change no answer and two change a counter alone |
| test262, 1,458 tests, on `main`, 9b, 8e and 9g | All pass on each |
| The six test projects, at 9b and 9g | Pass |
| 1,913 probes and 1,200 random programs | As predicted, but for three probes that were wrong before, below |
| Speed of the numeric loops 9a changes | No slower |
| Compile time, 9g against 8e, over 100 large files | 1% more at the median, within the variation between runs; allocation unchanged |

A destructuring update, `[i] = [i + 1]`, failed to compile in 9g's first form, and no file of the corpus showed it; a probe did.

**Found on the way** (Q-9-7 and Q-9-8), and fixed after as 9h (Broiler-Platform/Broiler.JS#1226): a logical assignment that stores where it should not, and a plain `=` that still
compiles its right side twice. A function in a loop's head that reads a name declared later in the head does not find it; that joins
the recorded item on loop heads.

## 7. What 9 leaves

| Left to | What |
|---|---|
| 10 | The bridged visitors, the join, the pass and the bridged analyses; the made-up nodes' marks on the Ast types; the instruments, if Q-9-5 takes option 1 |
| Recorded open | Analyses that ask the model which variable a name means (section 4.5) |

## 8. Questions for the owner

| # | Question | Options | Recommended |
|---|---|---|---|
| **Q-9-1** | Split commit 9? | (1) 9a to 9g as drafted, one records commit after; (2) the fixes apart, and 9d to 9g as one commit | (1): some 4,000 lines of analyses, guarded trees and loops are ported or replaced, and each part has its own check |
| **Q-9-2** | Fix the wrong arithmetic (finding 1)? | (1) Yes, as 9a, from `main`, so that it can merge ahead of the open stack; (2) as 9a, on top of 8e; (3) keep it recorded | (1): it is a silent wrong answer in ordinary code |
| **Q-9-3** | Fix the eval in a loop's update (finding 2)? | (1) Yes, as 9b, from the same base as 9a; (2) keep it recorded | (1): valid code never ends, and the fix is small and tried |
| **Q-9-4** | Compile the right side once (finding 3)? | (1) Yes, as 9c, for logical and compound assignments; (2) for logical ones only, as recorded; (3) keep it recorded | (1): the cause is one |
| **Q-9-5** | The deferral instruments? | (1) To commit 10, with the free-name scan; (2) here, as a part of their own | (1): they are off by default and compile nothing, and the plan places the scan at both commits |
| **Q-9-6** | The for-loop pass after 9g? | (1) Kept for the fallback and `check` mode until commit 10; (2) deleted at 9g, which ends `off` mode for these loops | (1): every part so far was checked with the join off as well |

**Answered 2026-12-22**, each by option 1:

| Answer | Decision |
|---|---|
| 203a | Q-9-1: 9a to 9g as drafted, one records commit after |
| 204a | Q-9-2: the wrong arithmetic is fixed, as 9a, from `main` |
| 205a | Q-9-3: the eval in a loop's update is fixed, as 9b, from the same base |
| 206a | Q-9-4: the right side is compiled once, as 9c, for logical and compound assignments |
| 207a | Q-9-5: the deferral instruments go to commit 10 |
| 208a | Q-9-6: the for-loop pass stays for the fallback and `check` mode until commit 10 |

**Asked after the build:**

| # | Question | Options | Recommended |
|---|---|---|---|
| **Q-9-7** | `x \|\|= 2` on a name found at run time stores the old value where it should store nothing: a setter runs, and a read-only global throws in strict code. Fix it? | (1) Yes, on its own, after 9g; (2) keep it recorded | (1): valid code throws, and 9c left one place to change |
| **Q-9-8** | `a = (b = …)` to such names doubles the code per level, as `+=` did. Compile it once? | (1) Yes, with Q-9-7's fix; (2) keep it recorded | (1): the cause and the cure are 9c's |

**Answered 2026-12-23**, both by option 1: 209a (Q-9-7) and 210a (Q-9-8), as 9h.

**Found with 9h, not fixed.** A function called from inside a `with` finds the names of the `with` object where it reads a global:
with `h = () => String(1)`, `with ({ String: () => 'x' }) h()` gives `x`. It was so before commit 7.

The base-commit question (the plan's open item) is not asked again here. It does not block commit 9.
