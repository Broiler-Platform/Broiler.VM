# SJL-15.5 — The design of commit 5d: the for-loop pass and the destructuring engine

[← Commit 5's design](sjl-15-5-commit-5-design.md) · [Commit plan](sjl-15-5-commit-plan.md) · [Milestone SJL-15](sjl-15-static-semantics.md)

Written 2026-12-21, as answer 172a asked: 5d gets a design of its own before it is built. 5d was to port the for-loop
pass (172a) and move the destructuring engine to the library's patterns (177a). Reading the code for this design found
that the pass's output is read by more than the lowering, so the pass cannot be ported at 5d without changing what
four analyses of later commits read. The design therefore asks the owner to re-place the port (Q-5d-1) and drafts a 5d
that takes everything else.

All paths below are under `Broiler.JS/Broiler.JavaScript.Compiler/`. Nothing is built yet.

---

## 1. Where it starts

| Item | Value |
|---|---|
| Parent | `fdafd287` (5c), on Broiler.JS branch `claude/sjl-15-5-5c`, stacked on 5b and 5a |
| What still reads the bridged tree for loops | A loop whose head declares `let`, `const`, `using` or `await using` bindings, which the pass rewrites; and every head's declaration or pattern, which the destructuring engine reads |

## 2. What the pass does, and who reads its output

**What it makes.** `ForLoopPreparation` rewrites each loop with a lexical head before the lowering runs
(`FastCompiler.cs` line 281). For a C-style loop it builds: a declaration of carriers named `<d>:<n>` (decision D22),
numbered in the pass's own order (source order, a loop after everything inside it); a per-iteration block that re-binds
each name from its carrier; and, by case, the test moved into that block, the update moved under a "started" flag, a
copy back into the carriers, and a `try`/`finally` that runs the copy when the body can `continue`. It renames a head
name to its carrier in a test or an update it does not move, rebuilding every node on the path. It renames the leaves of
a head pattern to carriers in place. For `for`-`in` and `for`-`of` it binds a carrier per iteration and gives the loop
the head's names as a dead zone. It decides by the bridge's `ContainsContinue`, which counts the `continue` statements
parsed inside the loop.

**Who reads it.** Not only the lowering. Four analyses walk the prepared tree, all of later commits' families:

| Reader | Where | What it decides | Family |
|---|---|---|---|
| The numeric-local analyses (`Analyze`, `AnalyzeSpeculative`, `AnalyzeImportedOuter`) | `Declarations/FastCompiler.CreateFunction.cs` lines 164-200, over the prepared function | Which locals, the carriers among them, are raw doubles | Tiering (9) |
| The speculative trees | `Expressions/FastCompiler.NumericSpeculation.cs` lines 249, 854, 875: maps keyed by the identity of prepared nodes | The native arithmetic of a loop's statements | Tiering (9) |
| The captured-name scan (`NestedFunctionScanner`) | `Declarations/FastCompiler.CreateFunction.cs` lines 1338, 1394, 1420 | Which names a nested function captures, which closes the raw-local tiers to them | Functions (6) |
| The free-name scan (`FreeNameScan`) and eval's arguments-write scan (`EvalArgumentsWriteScan`) | `Declarations/FreeNameScan.cs`; `FastCompiler.cs` line 285, over the prepared program | Deferral counts; eval code's arguments plan | Deferral (9); eval (8) |

A carrier's name is in the lowered tree (it is a local of the compiled function), and whether a carrier or a
per-iteration name is a raw double or a cell is decided by these analyses from the prepared tree.

## 3. Why the pass cannot be ported at 5d

A port replaces the prepared tree with a lowering made from the library's loop and a plan. Then either:

- **the analyses still read the bridged tree**, which no longer holds the carriers, the moved test and update, or the
  renamed nodes. Their answers for every lexical loop change: which locals are numeric, which are captured, which
  speculative trees exist. The lowered trees move, and the speculative maps, keyed by node identity, cannot be
  reproduced by a lowering that has no such nodes;
- **or the pass keeps running for the analyses**, and the lowering of lexical loops ignores its output. Then two
  descriptions of each loop exist, and the identity-keyed speculative trees still name the pass's nodes, which the
  lowering no longer visits;
- **or the analyses move with it**: the numeric tier (9), the captured-name scan (6), the free-name scan (9) and eval's
  scan (8), some 2,800 lines of other commits' families, ahead of their commits.

None predicts "no move" at a cost in proportion to commit 5. The pass's output is the analyses' input until each of
them reads the library's tree; the last of them is the numeric tier, at commit 9.

**What does not follow.** The pass's output can stay exactly as it is while the lowering reads more of the library's
tree around it, and the destructuring engine can move. That is the 5d drafted below.

## 4. The 5d drafted (if Q-5d-1 takes option 1)

### 4.1 The destructuring engine reads either tree (answer 177a)

`CreateAssignment` (`Expressions/FastCompiler.VisitAssignmentExpression.cs`, its two overloads, about 500 lines) is
given a **pattern view** in place of a bridged node: one form that takes its facts from either tree, as 4a-4d's bodies
do. The view gives, for a node, its kind (a name, a member, an object pattern, an array pattern, a default, a rest, a
hole), and for each kind what the engine reads now:

| Kind | Facts | Read today through |
|---|---|---|
| Name | its `NameUse` (offset, name as the bridged tree holds it) | `TryGetArgumentsRoute`, `TryResolveEvalShadow`, `TryResolveBeyondWiths`, `WithReference`, `MakeArgumentsBindingFor`, `TryGetStaticIdentifierVariable`, `AssignIdentifier`, `ResolveVarTarget`: each has a `NameUse` form or gets one |
| Member | its `MemberUse` (commit 4c) | `TryCreateCachedMemberStore`, `CreateMemberAssignmentTarget` |
| Object pattern | each property: rest or not, its key (`KeyUse`, commit 4d) and whether computed, its value as a view, its default as a bridged node | `CreatePropertyKeyExpression`, `CreateMemberExpression`, `Visit(default)`, `PrepareDestructuringInitializer` |
| Array pattern | each element as a view, holes included | the iterator steps |
| Default / rest | the target as a view; the default as a bridged node | as above |

Every default and computed key is entered through its partner, so the stack guard and the numeric tier read what they
read now. The library-side view is built from `Lib.BindingIdentifier`, `Lib.ArrayPattern`, `Lib.ObjectPattern`,
`Lib.AssignmentPattern`, `Lib.RestElement` and `Lib.TargetPattern`.

**Callers that hand it the library's pattern**, where the join pairs one: declarations and `catch` (5b), `for` heads that
are not lexical (5c, both a `var` declaration and an assignment target), and a destructuring assignment `[a, b] = c`
(commit 4b's residual). **Callers that keep the bridged pattern**: a lexical head's, whose leaves the pass renames in
place, and a parameter's (commit 6). The view's bridged form serves them.

In `check` mode each view built from the library is compared, node by node, with the view of the bridged pattern.

### 4.2 Rule H ends where the pass keeps the user's node

5c kept the head of a loop that is not lexical. Of a lexical head, the pass keeps, unchanged and in the tree:

- each declarator's initializer (it moves into the carrier declaration as it is);
- a `for`-`in` or `for`-`of` right side (already kept since 4a);
- a test and an update that it moves into the per-iteration block (a `let` head), as they are;
- in a test or an update it renames, every subtree off the path to a renamed name.

The join keeps these from 5d (`SharedJoin.IsLexicalHead` no longer stops the keep, except for the head's patterns, whose
leaves the pass renames). A node the pass rebuilds is in no pair and stays on the bridged path. **This changes no lowered
tree on the corpus**: 5c's ninth deliberate mistake kept every lexical head in the join and moved none of the 166,392
compiles.

### 4.3 Files

| File | Change |
|---|---|
| `Expressions/FastCompiler.VisitAssignmentExpression.cs` | The engine reads a pattern view; its overloads take one |
| `Expressions/Shared/FastCompiler.PatternUse.cs` (new) | The view, its two forms, and the check-mode comparison |
| `Statements/Shared/FastCompiler.LowerBlocks.cs`, `…LowerFor.cs`, `Expressions/Shared/FastCompiler.LowerAssignment.cs` | Callers pass the library's pattern |
| `Statements/FastCompiler.VisitFor.cs`, `…VisitVariableDeclaration.cs`, `…VisitTryStatement.cs`, `Declarations/FastCompiler.CreateFunction.cs` | Bridged callers wrap their node in the view |
| `Syntax/SharedJoin.cs` | Lexical heads kept, but for their patterns; binding and cover patterns kept where a caller reads them |

**Size**, from the engine's line count: about 600 lines changed or added. (Built: 10 files, about 330 lines added and 120 changed; the view is smaller than drafted because the keys go through the join.)

### 4.4 Predictions

| Check | Prediction |
|---|---|
| Lowered trees, 166,392 compiles, join at `check`, `off` and unset | Identical to 5c. No join dropped |
| Handmade inputs, with destructuring of every kind in declarations, `catch`, heads and assignments | Identical |
| A copy with deliberate mistakes, one per pattern kind and one per caller | Each found; a handmade input where the corpus has no instance |
| test262: destructuring (`dstr`) in declarations, `catch`, heads, assignment; the loop families | No verdict changed |
| The five test projects | Pass |
| Compile cost | Time unchanged; allocation within 0.5% of 5c (a view per pattern node) |

Anything not predicted stops the part and goes to the owner.

## 4a. How 5d was made and checked (2026-12-22)

5d is commit `3374fcb5` on Broiler.JS branch `claude/sjl-15-5-5d`, over 5c, as section 4 drafts it, in one commit (181a). It is pushed, with no pull request yet.

**The view.** `Expressions/Shared/FastCompiler.PatternUse.cs` gives a pattern of either tree: its kind, a name's `NameUse`
and inference name, a member target's bridged node, a default's target and value, a rest's target, an array's elements
and an object's entries (each a rest, or a key, whether computed, a target and a default). A library pattern's structure
comes from the library's nodes and its leaves through the join. The engine's two overloads now take the view; the bridged
overloads wrap their node, so every bridged caller is unchanged. `ResolveVarTarget` and `PrepareDestructuringInitializer`
take the view too.

**Departures from the design.**

- **Keys through the join.** A name or literal key of an object pattern is now kept by the join (outside a lexical
  head), and the engine enters it by its bridged node, as it enters a computed key. The design named commit 4d's `KeyUse`;
  the bridged key keeps the key expressions the engine makes exactly as they were, including 4d's two ways of holding a
  name.
- **A for-in or for-of head** gives the engine its one declarator's target, or the head itself, from the library; the
  declarator count and kind that decide the path are still read from the head's bridged declaration, compared in `check`
  mode. The Annex B `for (var a = init in o)` initializer keeps its bridged declarator.
- **The join's head rule.** `inForHead` is gone: no head's expressions are left out any more. A lexical head's patterns
  and their keys are still not kept (`inLexicalHead`).

**The checks** (5d against 5c, the same machine):

| Check | Result |
|---|---|
| Lowered trees, 166,392 compiles, join at `check`, at `off` and unset | Identical in all three. No join dropped, and no pattern differed from its bridged pattern in `check` mode |
| Fifteen handmade inputs (5c's thirteen, destructuring of every kind in declarations, `catch`, heads, assignments, parameters and `with`, and a `with` block's `var` defaults) | Identical in both modes |
| A copy with eight deliberate mistakes, each alone (a key's computed flag, a dropped default, a rest made an entry, dropped holes, a wrong inference name, a default's `=` flag, a member target misread, lexical heads' patterns kept) | Six found on test262's statement and assignment tests. The default's `=` flag matters only to a `var` destructured with a default in a `with` or in eval code; a handmade input finds it. Keeping lexical heads' patterns changed no tree: no lowering from the library asks for them, so the boundary costs nothing |
| test262: destructuring of `var`, `let`, `const`, `catch`, `for`, `for`-`in`, `for`-`of`, `for await`, assignment, and `language/destructuring` | 3,000 pass and 1 fails on both builds, of 3,001. No verdict changed |
| The Integration, BuiltIns, Parser, Compiler and Architecture tests | Pass: 6,768, 3,769, 664, 1,574 and 30, as at 5c |
| Compile cost, the same 178 files | Time 15.4 to 17.7 s at 5c and 15.9 to 17.8 s at 5d, within the variation between runs. Allocation up 0.13% (10,027 to 10,040 MB), within the 0.5% predicted |

## 5. Where the pass would go

If Q-5d-1 takes option 1, the pass is ported when its readers read the library's tree: the captured-name scan with
functions (6), eval's scan with eval (8), the numeric tier and the free-name scan with deferral and tiering (9). Its
port is then the last part of commit 9, with the design sketched in commit 5's design (section 5.5): a plan per loop
made from the library's loop, in the pass's order, carrying the carriers' names, the dead zone, the moved test and
update and whether the copy runs in a `finally`; and a lowering of the loop from that plan. `ContainsContinue` then comes
from the library: a `continue` statement anywhere within the loop's span, as the bridge counts them. The pass's other
uses go with it: `DirectEvalSupport`'s validating `Prepare` (with eval, 8) and the pass's record, read by
`DeclarationsOf` and the lists (with the pass).

---

## 6. Questions for the owner

| # | Question | Options | Recommended |
|---|---|---|---|
| **Q-5d-1** | Where is the for-loop pass ported, now that four analyses of commits 6, 8 and 9 read its output? | (1) At commit 9, as its last part, once those analyses read the library's tree; 5d takes the destructuring engine and ends rule H where the pass keeps the user's node (section 4); (2) at 5d as 172a placed it, moving the four analyses' reading of loops into 5d too; (3) at commit 10, with the bridge | (1): every part keeps a "no move" prediction, and the pass goes when its last reader has moved |
| **Q-5d-2** | 5d as drafted in section 4: one commit, or the engine (5d) and the lexical heads (a part of its own)? | (1) One commit; (2) two parts | (1): the head change moves no tree, and both are checked by the same runs |

Answer 172a stays recorded; this design asks to revise it, as 176a revised 166a's placement of the copy-out.

**Answered 2026-12-21:**

| Answer | Decision |
|---|---|
| 180a | Q-5d-1 option 1: the for-loop pass is ported as the last part of commit 9, once its readers read the library's tree. This revises 172a. 5d takes the destructuring engine and ends rule H where the pass keeps the user's node (section 4) |
| 181a | Q-5d-2 option 1: 5d is one commit |
