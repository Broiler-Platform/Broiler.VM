# SJL-15.5 — The design of commit 5: statements and `for`-loop lowering

[← Commit plan](sjl-15-5-commit-plan.md) · [Milestone SJL-15](sjl-15-static-semantics.md) · [Roadmap](../roadmap.md)

Written 2026-12-21. This is step 1 of commit 5, the design on paper: what it takes, the files, and a prediction for
every check. Four points were the owner's (Q-5-1 to Q-5-4, section 8). The owner answered all four the same day, each
with the recommended option (answers 171a to 174a): commit 5 is split, the for-loop pass is ported at 5d, item 3d-06
is fixed at 5e, and the "No label found" fallbacks become internal errors.

All of commit 5 changes Broiler.JS. Paths below are under `Broiler.JS/Broiler.JavaScript.Compiler/`.

---

## 1. Where it starts

| Item | Value |
|---|---|
| Parent | `8a7be3a1`, the records commit after 4d (Broiler-Platform/Broiler.JS#1190), stacked on 4d `e984d1b0` (Broiler-Platform/Broiler.JS#1189). Both are open. Answer 169a lets commit 5 stand over that one docs-only commit |
| Compared against | 4d's code, which the records commit does not change |
| Build | Broiler.JS builds with SDK 10.0.405. The pinned compiler toolset (5.12.0) does not load in SDK 10.0.1xx |

## 2. What binds commit 5

**The rows.** Row SC1's "4-9 (lowering on the shared tree)" and row RS1's "4-9 (storage stays the lowering's)", as for
commit 4. Field 7 expects no move for both. The correspondence table names the family: "5 statements and for-loop
lowering". No other row's field 5 names 5.

**What it means here.** Commit 4 made every expression of a moved kind read the library's node through the join, while
the statements around it stay bridged. Commit 5 does the same for statements: each statement visitor asks the join
first, and the statement is lowered from the library's node. Its children are entered through their bridged partners,
so the walk's stack guard still covers both paths (residual R-4-6), as commit 4 did.

**RS1's share asks nothing new.** A declaration's storage stays the cell found by name. The model's kind only routes,
as at commit 4.

**Carried into 5** (the plan's list, answers 132a and 166a):

| Item | Where in 5 | What 5 does |
|---|---|---|
| The two "No label found" fallbacks | 5a | The library reports an undefined label as an early error, so neither throw is reached. Each becomes an internal error that says so, like the if-clause cross-check of commit 3e |
| The compiler's own lexical-name collectors, and its scope pushes that differ harmlessly from the model's scopes | 5b | `CollectTopLevelLexicalBindings`, `CollectBlockFunctionDeclarationNames` and `CollectSwitchLexicalBindings` read the model's declarations of the scope (`DeclarationsOf`) in place of a walk of the statements |
| The copy-out's blocking test and target search, for names other than `arguments` | 5b | Outside eval code, whether a block function is copied out reads the model's answer, the function's Annex B entry names (commit 3e's `annexBEntryNames`), in place of `IsAnnexBHoistingBlocked`'s walk over the compiler's scopes. Eval code's own Annex B path stays, with the eval-code group at commit 10 |
| `CreateAssignment`'s statement callers | 5b and 5c | The declaration, `catch` and `for`-head callers hand it the library's pattern. The engine reads it through one form that takes its facts from either tree, as commit 4's bodies do |
| The for-loop pass's lists | 5d | Go with the pass, if 5 ports it (Q-5-2) |
| The `for`-head fallback on the bridge (rule H, residual R-4-5) | 5d | Ends if 5 ports the pass (Q-5-2); else it stays to commit 10 |
| Item 3d-06 | 5e | The order a Script creates its global var and function bindings in. A fix moves an answer, so it is asked (Q-5-3) |

## 3. Findings that shape the design

1. **The join compares statements but keeps none.** `SharedJoin.Walk` steps through every statement to reach the
   expressions, and `Keep` is called for expressions only. Binding patterns, names that bind and property names are not
   kept either. Commit 5 makes it keep statements, `catch` clauses, `switch` cases and the binding patterns of
   declarations.
2. **The for-loop pass changes the bridged tree before the lowering.** `ForLoopPreparation.PrepareRecording` runs in
   the constructor after the join is made. It builds new nodes: the per-iteration block, the carriers' temporaries, the
   copy-back, the test and the update moved into the body, a `try` for the copy-back. It rebuilds every node on the path
   to a renamed name in a C-style head, and it writes a head pattern's elements in place. None of these is in the join,
   so each keeps the bridged body. That is correct as a fallback. It also means the pass cannot simply be moved: the
   library's nodes cannot be built by the compiler, since their constructors are internal.
3. **A statement's position comes from the bridged token.** Every block and the program add a step with the
   statement's line and column (`CallStackItemBuilder.Step`). The bridge computes them from the offset with its own
   line-start table (`BridgeTokens.Location`), 1-based. The library's spans carry a line and a column too, but nothing
   shows they count line terminators the same way (`\r\n`, U+2028, U+2029).
4. **The bridge drops empty statements and empty blocks from a list.** An empty statement and an empty block both
   lower to nothing, and a list drops an empty lowering before its step. So walking the library's list without the
   bridge's drop gives the same tree. The join already skips both on both sides.
5. **Some statements are not the statement family's.** A function or class declaration is a bridged expression
   statement holding the function or class (commit 6). An `if` clause that is a function declaration may sit in a block
   the bridge makes for it (Annex B.3.4), with no library node; that block keeps the bridged body. Module items are
   commit 7's. A function's body block has no library node of its own (the library holds a list); its statements are
   paired, and the block itself stays bridged until commit 6.
6. **Labels are passed down, not read up.** The labelled-statement visitor calls a loop visitor with the label's text.
   The library path does the same with the library's label name.

## 4. The split (Q-5-1)

Commit 5 is about as large as commit 4. It is drafted as five lettered commits, each with its own prediction, in the
manner of 4a to 4d. Each builds and passes alone.

| Part | Takes | Prediction |
|---|---|---|
| **5a** | The join keeps statements. The statement dispatcher. Expression statements, `if`, `while`, `do`-`while`, `return`, `throw`, `with`, labelled statements, `break`, `continue`, `debugger`, empty statements. The two "No label found" fallbacks | No move |
| **5b** | Blocks and the program's statement list, `switch`, `try` and `catch`, variable declarations with their binding patterns. The lexical-name collectors and the copy-out's blocking test read the model. `CreateAssignment`'s declaration and `catch` callers | No move |
| **5c** | `for`, `for`-`in` and `for`-`of` whose head the for-loop pass leaves alone: a `var` head, an expression head and an assignment-pattern head. `CreateAssignment`'s `for`-head callers for those heads | No move |
| **5d** | The for-loop pass ported: a `let`, `const`, `using` or `await using` head is lowered from the library's nodes, with the per-iteration copies made by the lowering, not by a tree rewrite. Rule H ends. The pass's lists go | No move |
| **5e** | Item 3d-06 | One recorded move: the global binding order |

One records commit follows 5d (or 5e), docs only, as the plan says.

## 5. The change

### 5.1 The join (5a, widened in 5b and 5c)

`SharedJoin.Walk.Keep` is called for every statement it pairs, outside a `for` head as before. 5b adds `catch` clauses,
`switch` cases, declarators and binding patterns; 5c adds the heads 5c lowers. The `inForHead` rule stays until 5d.

The join's size grows by about one entry per statement. A drop still drops the whole join, and `check` still throws.

### 5.2 The dispatcher (5a)

In `Syntax/FastCompiler.SharedLowering.cs`, beside the expression dispatcher:

- `TryLowerShared(AstStatement node, out BExpression lowered)`: if the join holds the node's library statement and its
  kind has moved, lower it from there;
- `IsLoweredShared(Lib.Statement)`: the statement kinds that have moved, part by part;
- `LowerShared(Lib.Statement, AstStatement bridged, string label)`;
- `VisitBridgedOf(Lib.Statement)`: a child statement entered through its bridged node, for the stack guard.

Each bridged statement visitor of a moved kind gets one entry line at its head, as commit 4's did. Its body stays as
the fallback for the for-loop pass's own nodes, for the Annex B blocks the bridge makes, and for a compile whose join
was dropped.

### 5.3 One body for both trees

As in 4a to 4d, a body that takes facts from a node is written once, over a small view that reads them from either
tree, and not copied. Where a body only enters children, the library path reads the children from the library's node
and enters each through its partner.

**Positions (finding 3).** A statement's line and column are computed from the library node's offset with the
bridge's own rule, moved into the compiler as a line-start table made once per compile. In `check` mode each is
compared with the bridged token's. This keeps the tree identical, and commit 10 then deletes nothing more for it.
*Alternative not taken*: the library span's own line and column, which may count line terminators differently.

### 5.4 Files

New files:

| File | Part | What |
|---|---|---|
| `Statements/Shared/FastCompiler.LowerStatements.cs` | 5a | Expression statements, `if`, the loops other than `for`, `return`, `throw`, `with`, labels and jumps |
| `Statements/Shared/FastCompiler.LowerBlocks.cs` | 5b | Blocks, the program's list, `switch`, `try`, declarations |
| `Statements/Shared/FastCompiler.LowerFor.cs` | 5c, 5d | The `for` family. 5d adds the per-iteration lowering |
| `Syntax/SourceLines.cs` | 5a | The line-start table (5.3) |

Changed files:

| File | Part | Change |
|---|---|---|
| `Syntax/SharedJoin.cs` | 5a, 5b, 5c | Keeps statements, then cases, clauses, declarators and patterns, then the heads |
| `Syntax/FastCompiler.SharedLowering.cs` | 5a to 5d | The statement dispatcher and its cases |
| `FastCompiler.cs` | 5a | Entry lines in the expression-statement, `continue` and `throw` visitors; the line table made in the constructor |
| `Statements/FastCompiler.VisitIfStatement.cs`, `…VisitWhileStatement.cs`, `…VisitDoWhileStatement.cs`, `…VisitReturnStatement.cs`, `…VisitWithStatement.cs`, `…VisitLabeledStatement.cs`, `…VisitBreakStatement.cs` | 5a | One entry line each; the break fallback |
| `Statements/FastCompiler.VisitBlock.cs`, `…VisitProgram.cs`, `…VisitSwitchStatement.cs`, `…VisitTryStatement.cs`, `…VisitVariableDeclaration.cs` | 5b | Entry lines; the collectors read the model |
| `Expressions/FastCompiler.VisitAssignmentExpression.cs` | 5b | `CreateAssignment`'s pattern view, one form for both trees |
| `Statements/FastCompiler.VisitFor.cs` | 5c, 5d | Entry lines; the per-iteration lowering |
| `ForLoopPreparation.cs` | 5d | Deleted, or kept for the bridged fallback until commit 10 (decided in 5d's own design) |

**Unchanged**: the bridge, the Ast library and the Frontend (answers 74a and 83a); `CreateFunction` and `CreateClass`
(commit 6); module items (commit 7); the eval branch (commit 8); the numeric tier (commit 9); the tests (answer 83a).

**Public surface**: no change. Every protected override keeps its signature; what is added is private or internal.

**Size**, from the files' line counts: 5a about 700 lines, 5b about 1,300, 5c about 500, 5d about 1,500 to 2,500. 5d
is sized loosely because the pass is 1,287 lines, and lowering its shapes directly may need more or fewer.

### 5.5 5d in outline (Q-5-2)

The pass emits a tree of bridged nodes that the lowering then lowers. A port cannot emit library nodes. It makes the
same lowered tree another way: a small plan per loop (the carriers, the temporaries' names in the pass's order, the
names in the head's dead zone, whether the copy-back runs in a `finally`), made from the library's loop, and a lowering
that builds the expressions the pass's nodes would have lowered to. The renamed names in a C-style head are read
through a rename map, not a rebuilt head. The temporaries keep their names (decision D22), so the lowered tree can stay
identical.

This is the hardest part of the commit. 5d gets its own design, against the tree of 5c, before it is built.

## 6. Predictions and checks

The checks are those 4a to 4d were checked with (the plan's list), each part against the part before it:

| Check | Prediction for 5a to 5d |
|---|---|
| The lowered tree of every compile of the corpus (test262 and the parse inputs, as sloppy, strict and module code), with the join at `check` and at `off` | Identical. No join dropped |
| A copy with deliberate mistakes, one in each moved kind | The comparison finds each |
| test262, the statement families each part moves | No verdict changed |
| The Integration, BuiltIns, Parser, Compiler and Architecture tests | Pass |
| Compile cost over the same 178 files | No time change beyond the variation between runs. Allocation up by 1 to 3% at 5a, for the larger join; no further change at 5b to 5d |

For 5e, if taken: every check as above, except the lowered tree of a Script whose global functions and vars
interleave, which changes only in the order the bindings are made; and the test262 verdicts of the global-binding
tests, of which none is predicted to change from pass to fail.

**The harness.** The comparison tool that 4a to 4d were checked with was not kept in the repository. It is rebuilt for
5a: a console that compiles each input and writes the lowered tree, run on both builds.

**The "No label found" fallbacks.** Predicted unreached on every input. If a check reaches one, the compiler's loop
scopes have missed a label the library accepted; that stops 5a and goes to the owner.

Anything not predicted stops the part and goes to the owner.

## 6a. How 5a was made and checked (2026-12-21)

5a was built from this design on Broiler.JS branch `claude/sjl-15-5-5`, over the records commit `8a7be3a1`.

**Where it departs from the design.**

- **The line table moved to 5b.** No statement 5a lowers reads a position; the steps with a line and a column are made
  by blocks and the program, which are 5b's. `Syntax/SourceLines.cs` is not added in 5a.
- **One body, given bridged children.** Each moved visitor's body became a method that takes the statement's children
  as bridged nodes (`While`, `DoWhile`, `If`, `Return`, `Throw`, `With`, `Labeled`, `Break`, `Continue`, and
  `StatementExpression` for the expression statement's value). The bridged visitor passes its own children; the library
  path reads the kind, the label and the flags from the library's node and passes each child's partner. No body is
  written twice, and no closure is made.
- **A clause that is a function declaration** is read from the bridged `if`, since it may be a block the bridge made
  for it (Annex B.3.4), with no library node. It is the functions' family (commit 6).
- **The join keeps every statement it pairs**, the declarations and the `for`, `switch` and `try` statements too, so
  5b and 5c add no new pairs of statements.
- **Lists are 5b's question.** The for-loop pass rebuilds a statement that holds a rewritten loop directly (an `if`, a
  loop, a label, a `with`, a `try`), so that statement is in no pair, and the statements 5a lowers are ones the pass did
  not change. It changes a statement list in place, though, so 5b's blocks must read each item from the list as the
  pass left it. In `check` mode every child 5a enters is compared with the bridged node's own child.

**One move, asked and taken (answer 175a).** The bridged label visitor read a label's name from the source text, and
`break` and `continue` read it cooked. So `a\u0062: { break ab; }`, which is valid, was refused at the base with "No
label found for ab". 5a reads the name from the library, cooked, and the bridged fallback now reads the cooked name
too. The program compiles. No input of the corpus or of test262 breaks to an escaped label, so no checked answer
changed; the owner chose to take the fix in 5a. The "No label found" fallbacks (answer 174a) are then unreached.

**The checks** (5a against 4d's code, the same machine):

| Check | Result |
|---|---|
| Lowered trees, 166,392 compiles (55,464 files: test262 at the pin and the parse inputs, each as sloppy, strict and module code), join at `check`, at `off` and unset | Identical in all three modes. No join dropped. A first `check` run found the escaped-label case above, in six compiles of three files |
| Four handmade inputs: label chains with `continue`, escaped labels, Annex B clauses, generators, empty bodies, `with`, `debugger` | Identical except the escaped labels of answer 175a |
| A copy with one deliberate mistake in each of the twelve moved kinds, each alone | Eleven found on test262's 9,359 statement tests. The twelfth (an outer label of a loop's label set) is found only by the handmade inputs: no corpus file holds a chain of labels on a loop |
| test262, 1,016 tests: `if`, `while`, `do`-`while`, `return`, `throw`, `with`, labels, `break`, `continue`, `debugger`, empty and expression statements, Annex B statements, statement lists, assignment | 1,008 pass and 8 fail on both builds. No verdict changed |
| The Integration, BuiltIns, Parser, Compiler and Architecture tests | Pass: 6,768, 3,769, 664, 1,574 and 30, as at 4d |
| Compile cost: the 178 largest corpus files under 100 KB that compile (5.7 MB), three rounds each, the builds alternated three times | Time 15.1 to 17.6 s at 4d and 15.1 to 18.3 s at 5a, within the variation between runs. Allocation 9,979 MB on both, to within 0.03%: below the 1 to 3% predicted, since the join's statement entries are small beside the lowering's own allocation |

5a is commit `d6f1e218` on Broiler.JS branch `claude/sjl-15-5-5a`, stacked on the records commit `8a7be3a1`. It is
pushed and has no pull request yet. The 178 files are this check's own choice: the files of 4a to 4d's measurement are
not named in either repository.

**The harness.** A console that compiles each input with a fresh `JSContext` and writes a hash of the lowered tree,
printed by a reflection walk of every field (the expression printer fails on a null argument). A compile that throws
mid-way changes the process-wide counters of later compiles in the same process, so one aborted compile shows as many
differences; each difference was confirmed by compiling the file alone.

## 7. What 5 leaves

| Left to | What |
|---|---|
| 6 | Function and class declarations; a function's body block; the Annex B if-clause block the bridge makes |
| 7 | Module items: imports, exports and their declarations |
| 8 | Direct eval's own statement paths |
| 9 | The numeric tier's statement reads (`TryCreateSpeculativeTreeStore`, the loop planner) through partners |
| 10 | The bridge, the join, the bridged visitors' bodies; the for-loop pass too, if Q-5-2 leaves it |

---

## 8. Questions for the owner

| # | Question | Options | Recommended |
|---|---|---|---|
| **Q-5-1** | Split commit 5? | (1) 5a to 5d as drafted (and 5e if Q-5-3 takes it), one records commit after; (2) one commit | (1): every part is checked on its own, as 4a to 4d were |
| **Q-5-2** | Port the for-loop pass at 5? | (1) Yes, as 5d with its own design first; (2) No: rule H stays, and the pass goes at commit 10 | (1): the table names "for-loop lowering" as 5's family, and commit 10 would have to port it anyway |
| **Q-5-3** | Fix item 3d-06 at 5? | (1) Yes, as 5e, after the parts that move nothing; (2) No: it stays recorded, unchanged | (1): it is in the program's lowering, which 5b moves, and a separate commit keeps the no-move parts clean |
| **Q-5-4** | Where do the "No label found" fallbacks go? | (1) Internal errors, as drafted; (2) deleted outright, the label lookup trusted | (1): an internal error still shows a missed label, if one exists |

**Answered 2026-12-21:**

| Answer | Decision |
|---|---|
| 171a | Q-5-1 option 1: commit 5 is 5a to 5d, and 5e, with one records commit after |
| 172a | Q-5-2 option 1: the for-loop pass is ported at 5d, which gets its own design first |
| 173a | Q-5-3 option 1: item 3d-06 is fixed at 5e, after the parts that move nothing |
| 174a | Q-5-4 option 1: the "No label found" fallbacks become internal errors |
| 175a | Asked during 5a: take the escaped-label fix in 5a, on both paths, as 5a's one recorded move (section 6a) |

The base-commit question (the plan's open item) is not asked again here. It does not block commit 5.
