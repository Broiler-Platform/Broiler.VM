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
| The compiler's own lexical-name collectors, and its scope pushes that differ harmlessly from the model's scopes | 5b (the program's: 7, answer 178a) | `CollectTopLevelLexicalBindings`, `CollectBlockFunctionDeclarationNames` and `CollectSwitchLexicalBindings` read the model's declarations of the scope (`DeclarationsOf`) in place of a walk of the statements |
| The copy-out's blocking test and target search, for names other than `arguments` | 6 (answer 176a; drafted for 5b) | Outside eval code, whether a block function is copied out reads the model's answer, the function's Annex B entry names (commit 3e's `annexBEntryNames`), in place of `IsAnnexBHoistingBlocked`'s walk over the compiler's scopes. Eval code's own Annex B path stays, with the eval-code group at commit 10 |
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
| **5b** | Blocks and the program's statement list, `switch`, `try` and `catch`, variable declarations with their binding patterns. The block and `switch` collectors read the model. `CreateAssignment`'s declaration and `catch` callers (the engine itself: 5d, answer 177a) | No move |
| **5c** | `for`, `for`-`in` and `for`-`of` whose head the for-loop pass leaves alone: a `var` head, an expression head and an assignment-pattern head. `CreateAssignment`'s `for`-head callers for those heads | No move |
| **5d** | The for-loop pass ported: a `let`, `const`, `using` or `await using` head is lowered from the library's nodes, with the per-iteration copies made by the lowering, not by a tree rewrite. Rule H ends. The pass's lists go. The destructuring engine reads the library's patterns (answer 177a) | No move |
| **5e** | Item 3d-06; the `switch` that mixes number and string cases (answer 179a) | Two recorded moves: the global binding order, and such a `switch` compiling. Made: one, the `switch`; 3d-06 is no defect (answer 182a, section 6e) |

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
| `Expressions/FastCompiler.VisitAssignmentExpression.cs` | 5d (answer 177a) | `CreateAssignment`'s pattern view, one form for both trees |
| `Statements/FastCompiler.VisitFor.cs` | 5c, 5d | Entry lines; the per-iteration lowering |
| `ForLoopPreparation.cs` | 5d | Deleted, or kept for the bridged fallback until commit 10 (decided in 5d's own design) |

**Unchanged**: the bridge, the Ast library and the Frontend (answers 74a and 83a); `CreateFunction` and `CreateClass`
(commit 6); module items (commit 7); the eval branch (commit 8); the numeric tier (commit 9); the tests (answer 83a).

**Public surface**: no change. Every protected override keeps its signature; what is added is private or internal.

**Size**, from the files' line counts: 5a about 700 lines, 5b about 1,300, 5c about 500, 5d about 1,500 to 2,500. 5d
is sized loosely because the pass is 1,287 lines, and lowering its shapes directly may need more or fewer.

### 5.5 5d in outline (Q-5-2)

*Superseded in part (2026-12-21):* [5d's own design](sjl-15-5-commit-5d-design.md) found that four analyses of
commits 6, 8 and 9 read the pass's output, and asks where the port goes (Q-5d-1).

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

## 6b. How 5b was made and checked (2026-12-21)

5b is commit `297a3d72` on Broiler.JS branch `claude/sjl-15-5-5b`, over 5a, pushed with no pull request yet. It lowers blocks, the program's statement list,
`switch`, `try` and variable declarations from the library's nodes, and the block and `switch` collectors read the
model.

**How a list is read.** A block's, the program's and a case's statements are read from the library's list, each
item's bridged node found through the join. Two rules make the list the bridged one:

- **The bridge's own list rule.** In a block and in the program, the bridge drops an empty statement and an empty
  block, but holds the first while the directive prologue is open and keeps it where a literal's expression statement
  follows. A case keeps every statement. The library path applies the same rule to the library's nodes, and lowers a
  kept empty one as the bridge's lowers.
- **The for-loop pass's replacements.** The pass replaces a list item in place. It now records each replacement
  (`ForLoopPreparation.Record.ReplacedStatements`), and the library path takes the replacement where the join gives
  the original.

In `check` mode each list is compared with the bridged list, item by item and position by position.

**Positions.** A statement's line and column come from the library's span: the library and the bridge both count
lines by ECMA-262 clause 12.3, CR LF as one, from the parse's base offset, 1-based. No line table was needed; the
design's `SourceLines.cs` is not added. One exception was found by the first `check` run, in twelve compiles of seven
test262 files: a decorated class declaration starts, in the bridged tree, at the token after its last decorator,
which no library node starts at. Its position is read from its bridged node, with the classes (commit 6).

**The model's names.** The model's pass over its scopes now also keeps, for each Block scope, the names its `let`,
`const`, `using` and class declarations bind and the names of the functions it declares, and for each Switch scope
the former. A block or `switch` lowered from the library reads these in place of `CollectTopLevelLexicalBindings`,
`CollectBlockFunctionDeclarationNames` and `CollectSwitchLexicalBindings`; in `check` mode each is compared with the
walk. A `switch` makes its function bindings in the order its cases declare them, so their names are read from the
library's statements in that order, not from the model's set.

**Where it departs from the design**, each asked and answered:

| Answer | What |
|---|---|
| 176a | The Annex B copy-out's blocking test moves to commit 6. The copy-out is made only at a function declaration's own statement, and the blocking test is read only in eval code |
| 177a | The destructuring engine (`CreateAssignment`) moves to reading the library's patterns with 5d. 5b's declarations and `catch` hand it the pattern's bridged node, which the join now keeps for every binding pattern |
| 178a | The program's own collectors, which read exports and `*default*`, move with modules (commit 7). 5b takes only the program's list and positions |
| 179a | A `switch` with a number case and a string case does not compile at 4d, 5a or 5b (`NotSupportedException`: a number case never clears the string fast path). 5b keeps it; 5e fixes it beside 3d-06 |

**Also read from bridged nodes**, as at commit 4 (residual R-4-2): a declarator's initializer is entered through its
partner, and whether it is a class is read there, with the named evaluation it decides (commit 6); a declaration or a
`catch` pattern is the engine's (177a).

**The checks** (5b against 5a, the same machine):

| Check | Result |
|---|---|
| Lowered trees, 166,392 compiles, join at `check`, at `off` and unset | Identical in all three. No join dropped |
| Nine handmade inputs (5a's four and five more: blocks, `try` and declaration forms; directives; module items; a `switch` mixing number and string cases; a block's `function arguments`) | Identical in both modes. The mixed `switch` fails to compile in both (answer 179a) |
| A copy with thirteen deliberate mistakes, each alone (positions, the pass's replacements, a block's two name sets, a `switch`'s names, a case's sign, the default label's line, `catch`, `finally`, a declaration's kind and initializer, the program's order, a case's list rule) | Twelve found on test262's statement tests. The thirteenth (a block's function names) changes eval code and a block's own `function arguments`, which no statement test compiles outside eval; a handmade input finds it |
| test262, 1,627 tests: blocks, `switch`, `try`, `var`, `let`, `const`, `using`, `await using`, block scope, global code, statement lists, Annex B function, global and statement code, directive prologues | 1,612 pass and 15 fail on both builds. No verdict changed |
| test262's eval-code tests: `language/eval-code` and Annex B's | 816 pass on both builds. No verdict changed |
| After the allocation change below, on the final build | Lowered trees identical to 5a at `check` and unset, the handmade inputs identical, the five test projects passing. test262 ran on the build before that change, whose trees are the same |
| The Integration, BuiltIns, Parser, Compiler and Architecture tests | Pass: 6,768, 3,769, 664, 1,574 and 30, as at 5a |
| Compile cost, the same 178 files | Time 13.0 to 14.0 s at 5a and 13.4 to 14.3 s at 5b, within the variation between runs. Allocation up 0.47% (9,978 to 10,025 MB). The first build was up 0.55%; most of that was a copy of every bridged list, which 5b then stopped making |

**The allocation.** The design predicted no change after 5a. 5b allocates 0.47% more than 5a: the lists read from the
library's tree, a list of declarators per declaration, and the model's name sets. Against 4d, 5a and 5b together
allocate 0.5% more, within the 1 to 3% the design predicted for the series' larger join.

**What the tree comparison cannot see.** It compiles each input and does not run it, so code that a program hands
to `eval` is never compiled by it, in 5a's check or in 5b's. The test projects and test262's eval-code tests cover
that code.

## 6c. How 5c was made and checked (2026-12-21)

5c is commit `fdafd287` on Broiler.JS branch `claude/sjl-15-5-5c`, over 5b, pushed with no pull request yet. It lowers the `for`, `for`-`in` and `for`-`of` loops whose head
the for-loop pass leaves as the bridge built it: no declaration, a `var` declaration, an expression or an assignment
target.

**Rule H ends for these heads.** The pass rewrites only a head that declares `let`, `const`, `using` or `await using`
bindings; any other loop it keeps, and rebuilds (so it is in no pair) only when it replaces the loop's body. The join
now keeps such a head's expressions, its `var` declaration and its top-level pattern (`SharedJoin.IsLexicalHead`), so
they are lowered from the library like any other. A lexical head, and anything nested in it, stays as before.

**How each loop reads its parts.** Each visitor's body became one method given the loop's head, test, update, target
and body as bridged nodes. The library path reads from the library's node whether the head is a declaration, whether
the update is an assignment or a counter's `++`/`--` (whose result is discarded, through commit 4b's
`Update(TargetOf(...))`), and whether the loop awaits. A head's declaration or pattern is still read by the
destructuring engine and the Annex B `for (var a = init in o)` path from the bridged node (answer 177a). In `check` mode
each part is compared with the bridged loop's, and the bridge must have given the loop no dead-zone names, which only the
pass gives.

**The checks** (5c against 5b, the same machine):

| Check | Result |
|---|---|
| Lowered trees, 166,392 compiles, join at `check`, at `off` and unset | Identical in all three. No join dropped |
| Eleven handmade inputs (5b's nine, loop forms of every head kind with labels, nesting and `for await`, and a numeric loop) | Identical in both modes |
| A copy with nine deliberate mistakes, each alone (a test dropped, the update's kind inverted, the counter path skipped, its direction flipped, a head's kind inverted, the labels of `for`-`in` and `for`-`of` dropped, `await` dropped, lexical heads kept in the join) | Six found on test262's statement tests. The update's kind matters only to a numeric local, and the `for`-`of` label only to a labelled `for`-`of` reached by a `continue`; handmade inputs find both. Keeping lexical heads in the join changed no tree: it is no lowering error, and shows the boundary costs nothing |
| test262, 2,492 tests: `for`, `for`-`in`, `for`-`of`, `for await`, Annex B `for`-`in` | 2,491 pass and 1 fails on both builds. No verdict changed |
| The Integration, BuiltIns, Parser, Compiler and Architecture tests | Pass: 6,768, 3,769, 664, 1,574 and 30, as at 5b |
| Compile cost, the same 178 files | Time 13.1 to 14.2 s at 5b and 13.1 to 15.7 s at 5c (one slow first run), within the variation between runs. Allocation unchanged: 10,026 MB on both, to within 0.03% |

## 6e. How 5e was made and checked (2026-12-22)

5e is commit `59a0d616` on Broiler.JS branch `claude/sjl-15-5-5e`, over 5d ([5d's design](sjl-15-5-commit-5d-design.md)), pushed with no pull request yet. It changes one file.

**Item 3d-06 is no defect (answer 182a).** Its snippet, `var td06b; function td06a() {} var td06c; let td06d = 1;`,
prints `td06a,td06b,td06c` from `Object.keys(globalThis)` at commits 3c (`d34e5279`), 3d (`34e40da4`), 3g
(`0d446088`), 4d and 5d, through the test262 script host and through `JSContext.Eval`. That is the specification's
answer: GlobalDeclarationInstantiation makes the functions' bindings before the vars'. The record of 3d-06 took
`td06b,td06a,td06c` for the specification's answer; it is node's (V8 makes them in source order here). Nothing is fixed.

**Two differences found beside it, recorded open (answer 182a).** A longer probe shows the engine still differs from
GlobalDeclarationInstantiation in two places, as V8 does too:

- functions are made in the order of each name's **first** declaration; the specification orders them by each name's
  **last** (`function b(){} function d(){} function b(){}` makes `b, d`; the specification `d, b`);
- an Annex B block function's binding is made **after** the functions and vars; B.3.2.2 makes it **before** them.

Only the order of the global object's keys shows either. The owner chose to record them and fix neither at 5.

**The `switch` (answer 179a).** A number case now clears the strings' dispatch, as a string case clears the numbers'.
Before, a `switch` with both a number case and a string case took the strings' dispatch, its number failed to convert,
and the compile threw `NotSupportedException`; through the script host that was an unhandled .NET exception. Such a
`switch` now takes the general dispatch, matching by `===`. A `switch` with no such mix lowers as before.

**The checks** (5e against 5d):

| Check | Result |
|---|---|
| Lowered trees, 166,392 compiles, join at `check`, at `off` and unset | Identical in all three. No corpus input mixes a number case and a string case: no compile of 5d failed that way |
| Thirteen handmade inputs, 5d's, among them the mixed `switch` since 5b | The mixed `switch` compiles, where it threw; every other input identical (one that follows it in the same process moved by the counters, and is identical alone) |
| The mixed `switch` run | `one,a,minus two,string one,none,none,none`, node's answer; at 5d the script host crashed |
| test262 `language/statements/switch`, `language/statements/block` and `language/block-scope`, 277 tests | 277 pass on both builds. No verdict changed; no test262 test mixes a number case and a string case |
| The five test projects | Pass: 6,768, 3,769, 664, 1,574 and 30, as at 5d |
| Compile cost | Not measured: the change sets one flag per number case, and no corpus tree differs from 5d's |

## 7. What 5 leaves

| Left to | What |
|---|---|
| 6 | Function and class declarations, a decorated class's position among them; a function's body block; the Annex B if-clause block the bridge makes; the Annex B copy-out and its blocking test (176a) |
| 7 | Module items: imports, exports and their declarations; the program's own collectors (178a) |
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
| 176a | Asked during 5b: the Annex B copy-out's blocking test moves to commit 6 (section 6b) |
| 177a | Asked during 5b: the destructuring engine reads the library's patterns from 5d |
| 178a | Asked during 5b: the program's own collectors move with modules (commit 7) |
| 179a | Asked during 5b: the `switch` that mixes number and string cases is fixed at 5e |
| 182a | Asked during 5e: item 3d-06 is no defect, and its record is corrected; the two differences found beside it (functions by first declaration, Annex B names last) are recorded open, not fixed |

The base-commit question (the plan's open item) is not asked again here. It does not block commit 5.
