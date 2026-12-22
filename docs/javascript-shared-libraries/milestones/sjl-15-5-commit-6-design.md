# SJL-15.5 — The design of commit 6: functions and classes

[← Commit plan](sjl-15-5-commit-plan.md) · [Milestone SJL-15](sjl-15-static-semantics.md) · [Roadmap](../roadmap.md)

Written 2026-12-22. This is step 1 of commit 6, the design on paper: what it takes, the files, and a prediction for
every check. Four points were the owner's (Q-6-1 to Q-6-4, section 8). The owner answered all four the same day, each
with the recommended option (answers 183a to 186a). All of it is built (sections 6a to 6f) and merged, by
Broiler-Platform/Broiler.JS#1197 to #1206.

All of commit 6 changes Broiler.JS. Paths below are under `Broiler.JS/Broiler.JavaScript.Compiler/`.

---

## 1. Where it starts

| Item | Value |
|---|---|
| Parent | `6bf66f20`, Broiler.JS `main`, which holds 5a to 5e and the records commit after them |
| Compared against | 5e's code (`59a0d616`), which the records commit does not change |
| Build | SDK 10.0.405. The pinned compiler toolset (5.12.0) does not load in the SDK 10.0.1xx that Ubuntu's packages, and so the repository's session hook, install. Microsoft's Debian packages hold 10.0.405 |

## 2. What binds commit 6

**The rows.** Row SC1's and row RS1's "4-9", as for commits 4 and 5, and row NE1's "6 (functions and classes lowered on
the shared tree)". The correspondence table names the family: "6 functions and classes".

**Carried into 6** (the plan's list, answers 149a, 159a, 166a and 176a):

| Item | Part | What 6 does |
|---|---|---|
| A function's body block, function declarations, an `if` clause's function | 6a | Lowered from the library's nodes (section 4.2) |
| The `FunctionName` push; the class push | 6a, 6b | The pushes stay: the lowering needs the scopes. What decides them (a name, a declaration or an expression) is read from the library's node |
| Row NE1's "6": names of methods, accessors and shorthand entries | 6a | Read from the library's key and function |
| The `super` test of an object literal's method | 6d (section 6b) | Drafted for 6a. Its scan missed forms, which a fix of its own corrected first (187a); it can then be ported with no move |
| A decorated class's position | 6b | The bridge starts the class at the token after its last decorator. The library's node starts at the first decorator, so the position needs a rule of its own (section 4.3) |
| `super(...)` calls | 6b | Their arguments are read from the library, as any call's are since 4c |
| Class-kind parameters (`createClass`, `forceStrictMode`) | 6b | Section 4.3 |
| The Annex B copy-out and its blocking test (176a) | 6c | Section 4.4 |
| The captured-name scan, named by 5d's design as 6's | 6d | Section 4.5 |
| R-3e-9 and the arrow `var arguments` family | 6e | A move, asked (Q-6-2) |
| Answer 149a's items: a default to a parenthesised name; the class name before static elements | 6f | Moves, asked (Q-6-3) |
| Answer 149a's third item: names from literal keys | none | Closed by the probes, if the owner agrees (Q-6-4) |

## 3. Findings that shape the design

The answers below come from 116 probes, each in a fresh `JSContext` on `6bf66f20`. A first set of 57 answered the same
with the join at `check`, at `off` and unset. Expected answers are the specification's; node 22 gives them all but for three
Annex B probes (finding 6).

1. **The join steps through functions and classes and keeps few of them.** It keeps a function or class *expression*,
   and a declaration's *statement*. It keeps no function node of a declaration, method, accessor or static block, no
   class element and no parameter. A body has no library node: the library holds a list, the bridge a block.

2. **The function's bridged node is also an identity, and stays one.** `FastFunctionScope.Function` is a public property of
   type `AstFunctionExpression`, and the compiler's scopes are told apart by comparing it. The numeric-local analyses,
   the loop planner, the tier-up test, the deferred bodies and the free-name scan each take the bridged function too.
   Those are commit 9's. So 6 makes the *lowering* read the library's function and hands the bridged one on, as
   commits 4 and 5 hand on a child's partner. The property's type changes with the bridge, at commit 10.

3. **R-3e-9 is a hoisting defect, and wider than its record.** The record describes an arrow whose own `var arguments`
   shares the enclosing function's object. That holds only where the name is used *before* its declarator runs, or the
   declarator never runs:

   | Snippet | Specification | Engine |
   |---|---|---|
   | `(function(a){ return (()=>{ var t = typeof arguments; var arguments = 1; return t })() })(9)` | `undefined` | `object` |
   | `(function(a){ return (()=>{ if (0) { var arguments } return typeof arguments })() })(9)` | `undefined` | `object` |
   | `(function(a){ (()=>{ arguments = 7; var arguments })(); return arguments[0] })(9)` | `9` | `undefined` |
   | `(function(a){ try { (()=>{ arguments[0] = 1; var arguments })(); return a } catch (e) { return e.name } })(9)` | `TypeError` | `9` |

   Nine of the 42 probes of the family differ. Where the declarator runs first, the arrow's binding is already right.

   **The cause** is one test in `Statements/FastCompiler.VisitBlock.cs`: it asks whether the function is an arrow of
   `scope.RootScope.Function`, and an arrow's root scope is its *enclosing* function's. Asking `scope.Function` instead
   was tried and reverted: all nine then give the specification's answer. **It is not enough alone.** One probe that is
   right today went wrong, `with ({}) { var arguments; return typeof arguments }` in such an arrow, because the `with`
   branch of `Expressions/FastCompiler.VisitIdentifier.cs` always falls back to the enclosing function's object. The fix
   needs both places.

4. **A class's name reaches its static elements at one site only.** The model gives the name at every site, and only a
   variable declarator hands it to the class before its static elements run. Seventeen probes differ. At each site below,
   `class { static n = this.name }` gives `""` where the specification gives the name:

   an assignment, a logical assignment (`??=`, `||=`), a default in a binding pattern, in an
   assignment pattern and of a parameter, an object literal's entry (plain or with a computed key), and a static, instance or private field's initializer.

   `export default class { … }` has the same gap in the code (`Statements/FastCompiler.Module.cs` passes no name) and
   was not probed. The records say a gated row fails on it: the negative class population's default-export row.

5. **A default to a parenthesised name is named, and should not be.** `[(f) = function(){}] = []` names the function `f`;
   the specification names nothing, since `(f)` is no IdentifierRef. Four probes differ, for a function, an arrow and a
   class. The model already answers this: the site asks the bridged tree, which has no parentheses.

6. **Two suspected differences are none.** Ten probes of names from literal keys (`1e3`, `0x10`, `1n`, `.5`,
   `1e21`, strings, accessors, static members and fields) give the specification's answers. So do the twenty Annex B probes
   (blocks, `switch`, `if` clauses, `catch`, loop heads, labels, generators, parameters). On three of those node answers
   differently, for a block function nested under another of its name: there the specification blocks the inner copy-out,
   and the engine does.

## 4. The change

### 4.1 The join (6a, 6b)

`SharedJoin.Walk.Function` keeps each function's node with its bridged function, `Class` each class's node, and each
class element with its bridged property. An expression's node is paired already, and the maps hold one partner per node,
so for an expression the function's node is reached through the expression. Parameters are kept as binding patterns are,
except a pattern in a lexical `for` head.

### 4.2 Functions (6a)

`CreateFunctionCore` stays one body. It is given a small view of the function, made from either tree, in place of
reading `AstFunctionExpression`:

| Fact | From the library | Today |
|---|---|---|
| Name, and whether it is a declaration | `FunctionNode.Name`; the parent node's kind | `Id`, `IsStatement` |
| Source text and position | The node's span | `Code`, `Start` |
| `length` | `Parameters`, up to the first default or rest | `GetExpectedArgumentCount` |
| Each parameter: target, default, rest | The pattern, through 5d's `PatternUse`; the default entered by its partner | `Params` |
| Body: a list or an expression | `Body` or `ExpressionBody`, by 5b's list rule | `Body`, a block or a synthetic `return` |

The body block's names come from the model by the function's offset, as today. Its items come from the library's list,
with the for-loop pass's replacements taken from its record, as 5b's blocks do.

`VisitFunctionExpression`, the function declaration's statement, `VisitRuntimeFunctionDeclaration`,
`VisitImplicitBlockFunctionDeclaration` and an object literal's methods and accessors enter through the view. A module's
anonymous default function stays bridged until commit 7.

### 4.3 Classes (6b)

`CreateClass` stays one body, given a view of the class and of each element: kind, `static`, `accessor`, private or not,
computed or not, key, value or function. The library names no constructor kind, so the view applies the bridge's rule:
a non-static, non-computed method named `constructor`, by name or by string.

- **`forceStrictMode` goes.** Every class part is strict in the model (`FunctionFacts.IsStrict`), which the lowering
  already reads. The build that deletes it first checks, on every compile, that the two agree.
- **`createClass` stays as a fact of the call**, since it also selects the constructor's return rule; the caller sets it
  from the view.
- **Position.** The first token after the last decorator is found by scanning past trivia from the decorator's end. In
  `check` mode it is compared with the bridged token.
- **The small scans over class code** (does a computed key store; does it suspend; which names a constructor binds; does
  the text hold `eval`) read the library's nodes, each compared with the bridged scan in `check` mode.

### 4.4 The Annex B copy-out (6c)

Outside eval code, whether a block function copies out is the model's answer for that declaration.
`ParseResolutions.AnnexBAliasKinds` has held it since commit 3e, and nothing reads it. It replaces
`IsAnnexBHoistingBlocked` at that site. The search for the binding to write stays, since it finds storage (row RS1).
In eval code the walk stays: what blocks there includes the caller's bindings, and it goes with commits 8 and 10.

### 4.5 The captured-name scan (6d)

`ScalarReplacementHazardDetector` and `NestedFunctionScanner` decide which locals may leave their cells. They walk the
tree *after* the for-loop pass, so they see the pass's temporaries. A library walk sees the source names. The two differ
only where a closure in a loop's test or update names a head binding that the pass renamed. The pass therefore records
each rename it makes inside a function, and the library walk adds those temporaries.

This part has the most to lose: a name missed is a miscompile, not a slower program. So it is alone in its part, and in
`check` mode every function's sets are compared with the bridged scan's.

### 4.6 Files

| File | Part | Change |
|---|---|---|
| `Declarations/Shared/FastCompiler.FunctionUse.cs` (new) | 6a | The function's view |
| `Declarations/Shared/FastCompiler.ClassUse.cs` (new) | 6b | The class's and the element's view |
| `Declarations/Shared/CapturedNames.cs` (new) | 6d | The scan over the library's tree |
| `Syntax/SharedJoin.cs`, `Syntax/FastCompiler.SharedLowering.cs` | 6a, 6b | New pairs; function, class and `super(...)` kinds move |
| `Declarations/FastCompiler.CreateFunction.cs` | 6a, 6b, 6d | Reads the view; loses `forceStrictMode`; calls the new scan |
| `Declarations/FastCompiler.CreateClass.cs`, `…FieldInitializerScope.cs` | 6b, 6f | Reads the views; every site's name |
| `FastCompiler.cs` | 6a, 6c | The declaration visitors; the copy-out |
| `Statements/FastCompiler.VisitBlock.cs`, `…VisitIfStatement.cs`, `Statements/Shared/…LowerBlocks.cs` | 6a, 6b, 6e | The body block; clauses; the class position; R-3e-9 |
| `Expressions/FastCompiler.VisitObjectLiteral.cs`, `…VisitCallExpression.cs`, `Expressions/Shared/…` | 6a, 6b, 6f | Methods; `super(...)`; the naming sites |
| `Expressions/FastCompiler.VisitIdentifier.cs` | 6e | The `with` branch for `arguments` |
| `ForLoopPreparation.cs` | 6d | Records its renames |

**Unchanged**: the bridge, the Ast library and the Frontend; the numeric tier, deferral and the free-name scan (9);
module items (7), but for the one name 6f passes; eval's own paths (8); the tests.

**Public surface**: no change predicted.

## 5. The split (Q-6-1)

| Part | Takes | Prediction |
|---|---|---|
| **6a** | Functions: declarations, expressions, arrows, methods, parameters, the body block | No move |
| **6b** | Classes, `super(...)`, the class-kind parameters | No move |
| **6c** | The Annex B copy-out reads the model | No move (wrong: two moves, taken by 188a, section 6c) |
| **6d** | The scans read the library's tree | No move (wrong: one move, taken by 189a, section 6d) |
| **6e** | R-3e-9 | One move, toward the specification, if taken |
| **6f** | Row NE1's rest: findings 4 and 5 | Two moves, toward the specification, if taken |

The parts that move answers come last and alone, as 5e did. One records commit follows, docs only.

## 6. Predictions and checks

Each part against the part before it, as for commit 5:

| Check | Prediction for 6a to 6d |
|---|---|
| The lowered tree of every compile of the corpus (test262 and the parse inputs, as sloppy, strict and module code), join at `check`, at `off` and unset | Identical. No join dropped |
| A copy with deliberate mistakes, at least one per moved fact | The comparison finds each, or a handmade input does |
| test262: functions, arrows, generators, async, classes, `super`, object methods, Annex B, eval code | No verdict changed |
| The Integration, BuiltIns, Parser, Compiler and Architecture tests | Pass |
| This design's 116 probes | Unchanged |
| Compile cost, the 178 largest corpus files | No time change beyond the variation between runs; allocation up by at most 1% |

**The comparison is blind in one place.** It compiles and does not run, so code handed to `eval` or `Function` is not in
it. The eval-code tests and the test projects cover that code.

**6e and 6f, if taken.** Lowered trees change only for an arrow that declares `var arguments`, for an anonymous class at a
site of finding 4, and for a default to a parenthesised name. Of the probes, the nine of finding 3, the seventeen of
finding 4 and the four of finding 5 change to the specification's answer, and no other. No test262 verdict goes from pass to fail; the
default-export row of the negative class population goes to pass.

Anything not predicted stops the part and goes to the owner.

## 6a. How 6a was made and checked (2026-12-22)

6a is on Broiler.JS branch `claude/sleepy-fermat-b9xl1r`, over `main` (`6bf66f20`), in two commits: `aa46cad0`, a fix to 5d,
then `cd4c9481`, 6a itself. Their pull requests are Broiler-Platform/Broiler.JS#1197 and #1198.

**A defect of 5d, found and fixed first.** 5d lowers every expression of a lexical `for` head from the library's tree,
but the join went on keeping no pattern anywhere inside such a head, also in the functions, classes and assignments its
expressions hold. Lowering one threw `InvalidOperationException` at compile time, on `main`, for valid programs:

    for (let f = function () { var { a } = { a: 1 }; return a; }; ; ) …
    for (let i = 0; i < 3; i++, (({ x }) => { var { y } = { y: x }; })({ x: i })) ;

Fifteen of seventeen probes of the form failed, and all pass with the join off. The join now leaves out only the patterns
the head itself declares. No corpus input holds the form, which is why 5d's comparison did not show it. Nine cases in
`SharedJoinTests` do.

**What 6a does.** `CreateFunction` reads a function through one view (`Declarations/FastCompiler.FunctionUse.cs`): its name,
text, position, parameters and body, from the library's node where the join pairs the function. The join keeps every
function. A function declaration's statement and the names of an object literal's accessors come from the library, and a
mapped `arguments` object's parameters from the model.

**Where it departs from the design.**

- **The `super` test of an object literal's method stays bridged.** Its scan skips declarators, `switch` cases, `catch`
  patterns and the keys and values of object literals and patterns. So `super` only there finds no home object, on `main` as before:
  `m() { var x = super.p; return x }` reads `p` from the object itself, `m() { var r = super.m(); return r }` throws
  `InvalidProgramException`, and a getter with `let v = super.p` calls itself until the stack ends. Eight of eleven probes
  of the form were wrong. A port that finds every `super` changes these answers, so 6a does not make it (Q-6-5).
- **An `if` clause's own block** (Annex B.3.4), which the bridge makes where the function is named like a parameter, has no
  library node and stays bridged until commit 10. The function in it is read from the library.
- **The offset of a body's opening brace**, read where eval code has a body environment of its own, is not in the library's
  tree and is read from the bridged block.
- **A class's static block** is no function in the library's tree. It stays bridged until 6b.

**The checks** (6a against 5e with the fix above):

| Check | Result |
|---|---|
| Lowered trees, 166,044 compiles (55,348 files: test262 at the pin without its fixtures, and the parse inputs, as sloppy, strict and module code), join at `check`, at `off` and unset | Identical in all three. No join dropped. A first run found nine compiles of four files where a shorthand entry's name was made from the source's text and not from a string; 6a was changed to keep the string |
| Six handmade inputs: function forms, bodies and environments, Annex B, object literals, functions in lexical heads, numeric locals | Identical in all three |
| A copy with sixteen deliberate mistakes, each alone | Fifteen found. The sixteenth emptied a set of names that the model's list already held, so it could change nothing; that code is gone |
| The 116 probes of section 3 | Unchanged |
| test262, 7,625 tests: functions, arrows, generators, async, object literals, `super`, `arguments`, eval code, Annex B, `Function`, and every sixth class test | 7,577 pass and 48 fail. The 48 were run on the build before, and each fails there too, so no test went from pass to fail. The passing ones were not run on both builds |
| The Integration, BuiltIns, Parser, Compiler and Architecture tests | Pass: 6,768, 3,769, 664, 1,583 (5e's 1,574 and the nine new cases) and 30. The Modules tests, 193, pass too |
| Compile cost, the 178 largest corpus files under 100 KB that compile, nine rounds each, the builds alternated | Time within the variation between runs. Allocation unchanged: 230.0 MB on both, to within 0.1%. The measure is this session's own (the lowering alone), so its figures do not compare with commit 5's |

The harness is this session's own, and is kept in no repository.

## 6a-1. The `super` fix (2026-12-22, answer 187a)

`13d7257e`, over 6a on the same branch. The scan now descends declarators, entries of object patterns, `switch` cases and the
`catch` parameter. It still reads the bridged tree.

| Check | Result |
|---|---|
| The sixteen `super` probes | All give the specification's answer; eleven did not before. The 116 probes of section 3 are unchanged |
| Lowered trees against 6a, 166,044 compiles, join at `check` and at `off` | 48 compiles of 16 files change, the same in both, each file with `super` or a direct eval in an object literal's method |
| test262, 436 tests: `super`, object methods, and `super` in classes, on both builds | `async-super-call-body.js` goes from fail to pass. No other verdict changed; five fail on both |
| The test projects | Pass. Integration has twenty new cases: 6,788 |

## 6b. How 6b was made and checked (2026-12-22)

6b is `d1d96eef` on the same branch, over the `super` fix. `CreateClass` and `InitMembers` read a class and its elements through
views (`Declarations/FastCompiler.ClassUse.cs`), from the library's nodes where the join pairs them. An object literal's
entry and a class's element share one view of their key. The join now keeps every class, each element, and a static block
with the function the bridge makes of it.

- **`forceStrictMode` is gone.** The build before its removal asserted, for every function of every class the corpus
  compiles, that the model calls it strict. It held.
- **`super(...)`** is one method that both paths call, given its arguments from either tree.
- **A decorated class's position and text** start at the first token after its last decorator, found by skipping white
  space and comments from the decorator's end. A decorated element's extent starts alike.
- **A class declaration's statement** is lowered from the library.

**Where it departs from the design.**

- **Three scans over class code stay bridged, and move to 6d**: whether a computed key stores, whether it suspends, and
  whether the field initializers need a scope of their own. They skip the forms the `super` scan skipped, or share a
  scanner with 6d's captured-name scan. Fourteen probes of such forms gave the specification's answers, so they cost no
  answer today. A port that sees more would change lowered trees, so it goes with the part that is about scans.
- **The object literal's `super` scan** (187a) goes to 6d with them.

**The checks** (6b against the `super` fix):

| Check | Result |
|---|---|
| Lowered trees, 166,044 compiles, join at `check`, unset and `off` | Identical in all three. No join dropped |
| Nine handmade inputs, three of them new: every element and key form, decorators, module classes | Identical in all three |
| A copy with twenty deliberate mistakes, each alone | All found: fifteen by a sample of 342 class files, five (a string `constructor`, `accessor`, and decorators' and static blocks' facts) by the handmade inputs alone |
| The probes of sections 3, 6a and 6a-1 | Unchanged |
| test262, 4,334 tests: every third class test, `super`, eval code, computed names, Annex B, and SpiderMonkey's class tests | 4,302 pass and 32 fail. The 32 were run on the build before, and each fails there too. The passing ones were not run on both builds |
| The Integration, BuiltIns, Parser, Compiler, Architecture and Modules tests | Pass: 6,788, 3,769, 664, 1,583, 30 and 193. Three new cases in the Compiler tests were added after that run and pass |

Compile cost: time within the variation between runs, allocation unchanged (230.0 MB on both, to within 0.1%), measured as for 6a.

## 6c. How 6c was made and checked (2026-12-22)

6c is `73209178` on the same branch, over 6b. `AppendAnnexBOuterBindingAssignments` reads the model's answer for a block function's
declaration. The scope walk stays for the top level of eval code and for a function that is no block function.

**The prediction was wrong, and the owner was asked (answer 188a).** A build that logged both answers over the corpus found the
walk and the model apart on two declarations. Each is a defect of the walk, on `main` too:

| Form | Before | 6c and the specification |
|---|---|---|
| `function f() { return 1 } { function f() { return 2 } } return f()` in a function's body | 1 | 2 |
| `{ function f() { return 1 } { function f() { return 2 } } r = f() }`, anywhere, eval code included | 2 | 1 |

The twenty Annex B probes of section 3 held neither form, so finding 6's statement that the engine blocks a nested block
function's copy-out as the specification does is wrong: the outer variable was right, and the enclosing block's function was not.

| Check | Result |
|---|---|
| Thirty probes of the two forms and their neighbours | All give the specification's answer; fifteen did not before. Every earlier probe is unchanged |
| Lowered trees against 6b, 166,044 compiles, join at `check` and at `off` | Two compiles change, the same in both: the two declarations above |
| Four deliberate mistakes, each alone | Three found. The fourth drops the scope walk in eval code, and nothing tried shows it: the walk may be needless there. Commit 8 decides |
| test262, 2,282 tests on both builds: Annex B, eval code, function code, blocks, `switch`, `if`, functions, global code | 2,259 pass and 23 fail on both. No verdict changed |
| The test projects | Pass: Integration 6,807 with nineteen new cases, BuiltIns 3,769, Parser 664, Compiler 1,586, Architecture 30, Modules 193 |

Compile cost was not measured: a lookup replaces a walk.

## 6d. How 6d was made and checked (2026-12-22)

6d is `6228b6d5` on the same branch, over 6c. Five scans read the library's tree (`Declarations/FastCompiler.SharedScans.cs`):
captured names, a constructor's field initializers, a computed key's store and its suspension, and the object literal's
`super`. They share `SharedTreeWalk`'s walk, now a base class, and continue a deep tree on a fresh stack.

**Where it departs from the design.** The for-loop pass records no renames. Section 4.5 asked for them, but the pass's
temporaries are never in a list of declarations that the sets are asked about, so the scan only has to hold every source
name. In `check` mode it must find everything the bridged scan finds; over the corpus it always did.

**One move, asked and taken (answer 189a).** A catch parameter's pattern holds expressions, and neither the scans nor
commit 9's numeric analysis read them. On `main` too, `var x = 1; try { throw {} } catch ({a = (x += 'b')}) {}` left `x` as
`NaN`, and a function that read a variable only there could see 0 where it is `undefined`. The scans, their bridged fallbacks
and `NumericLocalAnalysis` read it now.

**Recorded open.** A store to a frozen object in a computed class key that also holds a `yield` or an `await` is ignored, where
class code throws a TypeError. It was so before 6d.

| Check | Result |
|---|---|
| Lowered trees against 6c, 166,044 compiles, join at `check` and at `off` | One file changes, the same in both: a `catch` pattern with a default. From 6d the harness compares name sets sorted, and leaves out `this`, private names and loop temporaries |
| Fifteen deliberate mistakes, each alone | Fourteen found by the trees. The other leaves catch patterns out, which the new tests find |
| test262, 3,380 tests: every fourth test of functions, classes, objects, loops and declarations, and all of `try` | 3,373 pass and 7 fail. The 7 were run on 6c too, and fail there. The passing ones were not run on both builds |
| The test projects | Pass. Integration has thirteen new cases: 6,820 |
| Compile cost | Time within the variation between runs, allocation unchanged |

## 6d-1. The loop-head fix (2026-12-22, answer 190a)

`e15e3a25`, over 6d. Found by 6d's probes, in the for-loop pass, on `main` too:

- **A `const` head was renamed apart.** `for (const a = 1, b = a; ; )` threw "a is not defined", or read an outer `a`. A `const` head
  has one environment and no per-iteration copies, so the pass now leaves the loop as written.
- **The rename of a `let` head's update took a property's name for a reference.** `for (let i = 0; i < 2; i += o.i)` read a wrong property,
  and `for (let a = 5; o.a < 1; o.a++)` never ended. It also left a pattern's targets out and lost a `?.`. The question to the owner named
  only the `const` form of this; the cause and the fix are one. The pass has a renamer of its own now.

**Recorded open.** A head's name used before its declarator, `for (let a = a; ; )` or `for (let a = b, b = 2; ; )`, reads an outer
binding or `undefined`, where the specification throws a ReferenceError. It was so before, for `let` and `const`.

| Check | Result |
|---|---|
| Sixty-one probes of loop heads, each in a process of its own | All give the specification's answer but the three recorded open |
| Lowered trees against 6d, join at `check` and at `off` | 261 compiles of 87 files change, the same in both. Every file has a C-style `const` head |
| test262, 919 tests on both builds: every test262 file whose tree changed, all of `for`, and half of `let`, `const`, `for`-`of` and SpiderMonkey's lexical-environment tests | 919 pass on both |
| The test projects | Pass, but for one timing test (below). Integration has twenty-four new cases: 6,844. One row of `ForLoopPreparationTests` pinned the statement the pass added to a `const` loop; it is 0 now |
| Compile cost | Time within the variation between runs, allocation unchanged |

**A timing test failed twice.** `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` passed in the first run of the Compiler
tests on this engine code and failed in the next two (8.2 times on the last, over its bound of 8). Measured alone on the same
machine, three runs each, 2,000 declarations cost 6.2 to 6.9 times what 500 do on `main` (`6bf66f20`), 6.5 to 6.8 at 6c, 6.4 to 7.4
at 6d and 6.0 to 7.1 with this fix. The owner chose to commit and record it (answer 191a). The test and its bound are unchanged.

## 6e. How 6e was made and checked (2026-12-22)

6e is `c8d9dfd5` on the same branch, over the loop-head fix. The body's hoisting asks the body's own function whether it is an arrow,
as finding 3 proposed.

**Where it departs from the design.** The `with` fallback stood in two places, not one: reads in `VisitIdentifier` and writes,
updates and `delete` in `TryResolveArgumentsBeyondWiths`. Both now ask one method for the nearest binding of the name. So a
`let arguments` in an ordinary function is found inside a `with` too, which finding 3 did not name; it read the function's object before.

| Check | Result |
|---|---|
| Ninety-three probes: hoisting, nesting, parameters, `with`, direct eval, assignment, `delete`, `let` | All give the specification's answer, with the join at `check` and at `off`; 36 did not before. Every earlier probe is unchanged but the nine of finding 3, which are right now |
| Lowered trees against the loop-head fix, 166,044 compiles, join at `check` and at `off` | Identical: no corpus input holds the form, as the record of R-3e-9 said. A handmade input shows the comparison sees it |
| Each of the three changed places put back, each alone | Found by the probes |
| test262, 3,817 tests that name `arguments` | 3,804 pass and 13 fail. The 13 were run on the build before, and each fails there too. The passing ones were not run on both builds |
| The test projects | Pass. Integration has twenty-four new cases: 6,868 |

Compile cost was not measured: one test per hoisted `arguments` changed.

## 6f. How 6f was made and checked (2026-12-22)

6f is `b4744a37` on the same branch, over 6e.

- **A name the source fixes.** `CreateClass` asks the model for it, at every site and for the default export. The hint a
  declaration passed is gone.
- **A name a computed key gives.** It is known at run time only. The site passes the class an expression that reads the key's
  value, and the class takes the name before its static fields and blocks run. The key is still evaluated once. With the join at
  `check`, a class the model names by a key that is compiled without one, or the reverse, throws.
- **A parenthesised target.** Whether a pattern's default is named is the model's answer.

| Check | Result |
|---|---|
| 114 probes | All give the specification's answer, with the join on, at `check` and at `off`; 61 did not before. No earlier probe became wrong |
| Lowered trees against 6e, 166,044 compiles, join at `check` and at `off` | 846 compiles in 298 files moved, the same in both modes. Each of the files holds an anonymous class or a parenthesised target |
| Seven deliberate mistakes | All found by the probes |
| test262, 2,717 tests: every moved file, and tests of names, classes, assignments and object literals | 2,678 pass and 39 fail. The 39 were run on 6e, and each fails there too. The passing ones were not run on both builds |
| The test projects | Pass. Integration has thirty-three new cases (6,901) and Modules two (195) |
| Compile cost | The same: 494 to 503 ms against 486 to 510 ms, and 230.2 MB on both |

A static member called `name` still replaces the name, as the specification has it.

## 7. What 6 leaves

| Left to | What |
|---|---|
| 7 | A module's exported functions and classes as items; the program's own collectors |
| 8 | The copy-out's blocking test in eval code |
| 9 | The numeric-local analyses, the loop planner, the tier-up test, deferred bodies, the free-name scan |
| 10 | `FastFunctionScope.Function`'s type; the bridged visitors' bodies; the join |

## 8. Questions for the owner

| # | Question | Options | Recommended |
|---|---|---|---|
| **Q-6-1** | Split commit 6? | (1) 6a to 6f as drafted, one records commit after; (2) one commit | (1): each part is checked on its own, and the scan of 6d, whose errors would be miscompiles, stands alone |
| **Q-6-2** | Fix R-3e-9 at 6? | (1) Yes, as 6e, at both places of finding 3; (2) No: it stays recorded | (1): the cause is known and small, and the answers are wrong without an error |
| **Q-6-3** | Take row NE1's rest at 6? | (1) Yes, as 6f: the class name at every site, the default export's among them, and no name for a parenthesised target; (2) only the class name; (3) neither | (1): the model holds both answers already |
| **Q-6-4** | Close "names from literal keys"? | (1) Yes, no defect, on finding 6's probes; (2) keep it open | (1) |

**Answered 2026-12-22:**

| Answer | Decision |
|---|---|
| 183a | Q-6-1 option 1: commit 6 is 6a to 6f, with one records commit after |
| 184a | Q-6-2 option 1: R-3e-9 is fixed as 6e, at both places |
| 185a | Q-6-3 option 1: row NE1's rest is taken as 6f |
| 186a | Q-6-4 option 1: names from literal keys are no defect |

**Found during 6a, answered 2026-12-22** (187a: option 1, before 6b; section 6a-1):

| # | Question | Options | Recommended |
|---|---|---|---|
| **Q-6-5** | Fix the `super` test of an object literal's method (section 6a)? | (1) Now, as a fix of its own before 6b; (2) with the moves, beside 6e and 6f; (3) keep it recorded | (1): ordinary code crashes or gives a wrong answer, and the fix is small |

**Asked during 6c and 6d, 2026-12-22:** 188a: 6c takes both of its moves. 189a: 6d takes the whole `catch` fix, the numeric analysis's part
among it. 190a: the loop heads are fixed after 6d, before 6e.
191a: the loop-head fix is committed over a timing test that failed twice, with its measurements recorded.

The base-commit question (the plan's open item) is not asked again here. It does not block commit 6.
