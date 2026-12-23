# SJL-15.5 — The design of commit 7: modules, `import()` and `import.meta`

[← Commit plan](sjl-15-5-commit-plan.md) · [Milestone SJL-15](sjl-15-static-semantics.md) · [Roadmap](../roadmap.md)

Written 2026-12-22. This is step 1 of commit 7, the design on paper: what it takes, the files, and a prediction for
every check. Five points were the owner's (Q-7-1 to Q-7-5, section 8). The owner answered all five the same day, each with
the recommended option (answers 192a to 196a). All of it is built (section 6a) and was merged on 2026-12-23.

All of commit 7 changes Broiler.JS. Paths below are under `Broiler.JS/Broiler.JavaScript.Compiler/` unless they name
another project.

---

## 1. Where it starts

| Item | Value |
|---|---|
| Parent | `406089c1`, Broiler.JS `main`, which holds 6a to 6f and the records commit after them |
| Compared against | 6f's code (`b4744a37`), which the records commit does not change |
| Build | SDK 10.0.405 from Microsoft's Debian packages, as for commit 6 |

## 2. What binds commit 7

**The rows.** Row SC1's and row RS1's "4-9", as for commits 4 to 6; the module halves of rows MR1 (module records) and
MR2 (top-level `await`); and answer 178a, the program's own collectors.

| Item | Part | What 7 does |
|---|---|---|
| Import and export declarations as items | 7a | Lowered from the library's nodes (section 4.1) |
| The module prologue: import bindings, published exports, the hoisted anonymous default function | 7a | Read from the model's module record and the library's list (section 4.2) |
| `import()` and `import.meta` | 7a | Lowered from the library's nodes (section 4.3) |
| The program's own collectors (178a) | 7a | Read from the model (section 4.4) |
| Row MR2: whether the program awaits at its top level | 7a | `ProgramNode.HasTopLevelAwait` in place of the bridged `AstProgram.IsAsync` |
| Row MR1: the requests and entries the linker reads | 7b | Asked (Q-7-3) |

**Already done.** The module's early errors are the library's since commits 1 and 2. An exported declaration's function,
class and patterns are read from the library since 5d, 6a and 6b, and a default class's name since 6f.

## 3. Findings that shape the design

236 probes on `406089c1`, each a small module graph in a context of its own, and each also run in node 22. All 236 give
the same answer with the join unset, at `check` and at `off`. 190 agree with node. The other 46:

| Probes | Cause | Finding |
|---|---|---|
| 21 | A module first loaded by eval code's `import()` is refused | 1 |
| 9 | A function whose name is written with an escape has a wrong `name` | 2 |
| 7 | The loader is an ordinary global property | 3 |
| 3 | `import.source()` and `import.defer()` act as `import()` | 4 |
| 1 | `import()` in a `Function` body resolves against the main module, not the module that made the function | 4 |
| 4 | One namespace exported under one name by two modules: node calls it ambiguous | None: the pinned edition makes these indirect exports of one binding, and so do the model and the engine |
| 1 | `using` | None: node 22 does not have it |

1. **`eval("import('./m.js')")` rejects with a SyntaxError unless `m.js` is already loaded.** Direct, indirect and strict
   eval all do, and so does a `Function` called in eval code. The error is "Cannot use import or export outside a module",
   reported in `m.js`.

   **The cause** is in the constructor (`FastCompiler.cs`). The loader compiles `m.js` while the eval is still running, and
   the context's eval flag is still set, so the module is parsed with the Eval goal. Answer 114a gave the flag to *every*
   compile made while eval code runs, and names scripts and `Function` bodies; a module was not considered.

   Tried in a scratch copy: leaving the flag out for a module compile is one line. All 21 then load, and 20 give node's
   answer; the last resolves against the main module (finding 4). The probes include modules that import others, await,
   use `eval`, `this`, `import.meta` and block functions.

2. **A function whose name holds an escape takes its `name` from the wrong text.**
   `function \u0061b() {}` has the name `fu` and not `ab`: the first two characters of the script, as many as the name has. It is so in scripts, eval code and modules, for plain, async and generator functions. Classes, methods and
   variables are right.

   **The cause** is in `Declarations/FastCompiler.CreateFunction.cs`: the name is emitted as an offset and a length in the
   script's text, but an escaped name is a string of its own, with offset 0. It is no module matter, and commit 6's probes
   did not hold the form. Tried in the same scratch copy: all nine give node's answer.

   With both trials in, two more probes changed: `import.source()` and `import.defer()` in eval code, whose module now loads
   (finding 4). The Modules (195), Compiler (1,586) and Integration (6,901) tests pass.

3. **Script and eval code find the loader by the name `import`.** `VisitImportCall` resolves it as an identifier, and
   outside a module it is a configurable property of the global object. So a program can see it, delete it, or replace it,
   and a `with` object's own `import` property is called in its place. Module code takes its loader as an argument and is
   not affected. The specification has no such property.

4. **Two smaller differences.** The bridge drops the phase of `import.source(x)` and `import.defer(x)`, so both load and
   run the module like `import(x)`. They are proposals; the static forms are refused, and `Issue781Tests` pins that the
   dynamic forms parse. And code made by `Function` or indirect eval has no referrer of its own, so its specifiers resolve
   against the context's current path.

5. **The library's record leaves out exports the compiler publishes.** `import { a } from 'x'; export { a }` is an
   *indirect* export in `ModuleRecord`, and so in the linker, which never asks the module for `a`. The compiler's prologue
   publishes it all the same. Reading `LocalExportEntries` alone would drop that call: no answer changes, but the lowered
   tree does.

6. **One collector has no reader.** `VisitProgram` collects the program's function names into a local that nothing uses.

7. **The linker's analysis walks the shared tree itself.** `ModuleSourceAnalysis` (Modules project) parses each module a
   second time, with the model off, and derives by hand the lists `ModuleRecord` holds. The compile runs first, so the
   module's early errors are already reported when the analysis starts.

## 4. The change

### 4.1 Module items (7a)

The join already keeps each import and export declaration with its bridged statement. `IsLoweredShared` takes the four
kinds, and `VisitExportStatement`'s body is given what it reads by either tree:

| Library node | Lowers to |
|---|---|
| `ImportDeclaration`, `ExportAllDeclaration`, `ExportNamedDeclaration` without a declaration | Nothing |
| `ExportNamedDeclaration` with one | The declaration, entered by its partner. A function's is entered for its effect on the scope, and gives nothing |
| `ExportDefaultDeclaration` of a function | As above; one without a name was made by the prologue |
| `ExportDefaultDeclaration` of a named class | The class |
| Any other | The value, named `default` where the model names it, assigned to `*default*` |

The refusals of `import` and `export` outside a module, and of an import name declared twice, can no longer be reached,
since the library refuses them at the parse. They become internal errors, as answer 174a did for labels.

### 4.2 The prologue (7a)

- **Import bindings** come from `ModuleRecord.ImportEntries`, which hold the order the bridged walk uses: default,
  namespace, then named.
- **Published exports** come from the library's export declarations in source order, each local name once. The names of
  finding 5 stay published, so that the lowered tree stays the same and the comparison stays exact.
- **The anonymous default function** is found from the library's list. Its function is read from the library since 6a.

The values are copied from the model when the compile starts, as the other maps are, and no model object is kept.

### 4.3 `import()` and `import.meta` (7a)

Both kinds move to `IsLoweredShared`. `import()` enters its specifier and options by their partners; how it finds its
loader does not change (Q-7-5). `import.meta` keeps its ReferenceError for module code compiled without a module
environment.

### 4.4 The program's collectors (7a, answer 178a)

- **Lexical names** come from the program's scope in the model, in declaration order, with `*default*` where the default
  export is not a function. The order matters: it is the order in which the bindings are made. `check` mode therefore
  compares the order too.
- **Function names** (finding 6) are deleted.
- **The global-function check** in the constructor reads the program's list. It takes unlabelled declarations only, where
  the model's scope also holds labelled ones, so it reads the library's list and not the scope.

### 4.5 The linker's record (7b, if taken)

`ModuleSourceAnalysis` asks its parse for the model and copies its three lists from `ModuleRecord`. Its own walk and
`BoundNames` go. Its request key stays the specifier and `type`, the only attribute the engine admits.

### 4.6 Files

| File | Part | Change |
|---|---|---|
| `Statements/Shared/FastCompiler.LowerModule.cs` (new) | 7a | The module items, the prologue's reads, `import()`, `import.meta` |
| `Statements/FastCompiler.Module.cs` | 7a | The bodies both paths share |
| `Statements/FastCompiler.VisitProgram.cs` | 7a | The collectors |
| `Expressions/FastCompiler.VisitImportCall.cs`, `…VisitMeta.cs` | 7a | Ask the shared lowering first |
| `Syntax/FastCompiler.SharedLowering.cs`, `…ModelFacts.cs` | 7a | The kinds; the program's names and the record's copies |
| `FastCompiler.cs` | 7a, 7c | The maps, row MR2, the global-function check; the eval flag |
| `Broiler.JavaScript.Modules/ModuleSourceAnalysis.cs` | 7b | Reads the record |
| `Declarations/FastCompiler.CreateFunction.cs` | The fix before 7a | The escaped name |

**Unchanged**: the bridge, the Ast library, the Frontend and the linker's algorithms; the for-loop pass's walk of export
declarations (9); eval code's own paths (8).

**Public surface**: no change predicted.

## 5. The split (Q-7-1)

| Part | Takes | Prediction |
|---|---|---|
| **Name fix** | Finding 2, on its own before 7a, as the `super` fix was (187a) | One move, toward the specification, if taken |
| **7a** | Module items, the prologue, `import()`, `import.meta`, the collectors, row MR2 | No move |
| **7b** | The linker's analysis reads the module record | No move, if taken |
| **7c** | Finding 1 | One move, toward the specification, if taken |

One records commit follows, docs only.

## 6. Predictions and checks

Each part against the part before it, as for commit 6:

| Check | Prediction for 7a and 7b |
|---|---|
| The lowered tree of every compile of the corpus, join at `check`, at `off` and unset | Identical. No join dropped |
| Handmade modules: every import, export and default form, escaped and string names, cycles | Identical |
| A copy with deliberate mistakes, at least one per moved fact | Each found, by the trees, `check` mode or the probes |
| For 7b, the lists of every module of the corpus, old walk against record | Equal, order included |
| test262: module code, `import`, `export`, `import()`, `import.meta`, top-level `await`, and global code | No verdict changed |
| The Integration, BuiltIns, Parser, Compiler, Architecture and Modules tests | Pass |
| This design's 236 probes | Unchanged |
| Compile cost | 7a: no change beyond the variation between runs. 7b: measured, since each module's model is built a second time |

**The comparison is blind in one place.** It compiles one file at a time and links nothing, so what the linker does with
the published bindings is covered by the probes, test262 and the Modules tests alone.

**The name fix and 7c, if taken.** The name fix changes the lowered tree only of a function whose name holds an escape,
and nine probes. 7c changes no lowered tree of the corpus, since the flag is not set there, and the 21 probes of finding 1,
with two phase probes that then load their module and act as `import()` does. No test262 verdict goes from pass to fail.

Anything not predicted stops the part and goes to the owner.

## 6a. How commit 7 was made and checked (2026-12-22)

Commit 7 is on Broiler.JS branch `claude/hopeful-tesla-mziq65`, over `main` (`406089c1`): `ac3c15e1`, the name fix; `257aefab`, 7a;
`75c8190a`, 7b; `51a9f249`, 7c. Their pull requests are
Broiler-Platform/Broiler.JS#1207 to #1210, stacked in that order, and the records commit's is #1211.

**Where it departs from the design.**

- **7a.** An export list's names are read from its specifiers and an exported declaration's from the record's local entries, so
  finding 5's names stay published.
- **7b.** The bridge changes after all: its `ParseSharedTree` had no caller but the linker's walk, and is deleted.
- **7c.** A module compile takes nothing of the running eval's context, where the trial left out the flag alone.

| Check | Result |
|---|---|
| Lowered trees, 166,392 compiles (55,464 files as sloppy, strict and module code) | The name fix, at `check`: 19 compiles of 9 files, each with a function named with an escape. 7a against it, at `check` and at `off`: none. 7b and 7c against 7a, at `check`: none. No join dropped |
| 326 handmade modules, at `check`, at `off` and unset | 7a moves none |
| A copy with sixteen deliberate mistakes in 7a, each alone | All found by the trees. Two needed inputs the set lacked: a labelled function in a script, and a script that awaits at its top level |
| 7b: the linker's lists, old walk against record | Equal for all 49,574 modules that compile |
| The 236 probes, join unset, at `check` and at `off` | 32 moved, as predicted: nine by the name fix, 23 by 7c. No other |
| test262, 3,157 tests on both builds | 2,736 pass and 421 fail on both. No verdict changed. Most of the 421 are `import()` in the script host, which has no module loader, and `import defer` |
| The test projects | Pass: Integration 6,913, BuiltIns 3,769, Parser 664, Compiler 1,586, Architecture 30, Modules 237. 54 cases are new |
| Compile cost, the 178 largest corpus files under 100 KB that compile as modules | Compile time within the variation between runs. 7b adds about 0.3 s to the linker's analysis of the 178, about 2% of their compile time, so it did not go back to the owner |

**One path embedded in the trees.** A few nodes hold the path of the compiler's own source file. The builds lay in different
folders, so the raw comparison showed moves that were only that; the compiles it named were compared again without the path.

## 7. What 7 leaves

| Left to | What |
|---|---|
| 8 | The eval flag for every other compile made while eval code runs; `Execute`'s lists |
| 9 | The for-loop pass's walk of export declarations |
| 10 | The bridged visitors' bodies; the join |
| Recorded open | Findings 3 (196a) and 4 |

## 8. Questions for the owner

| # | Question | Options | Recommended |
|---|---|---|---|
| **Q-7-1** | Split commit 7? | (1) 7a to 7c as drafted, one records commit after; (2) one commit | (1): the part that moves an answer stands alone |
| **Q-7-2** | Fix `import()` in eval code (finding 1)? | (1) Yes, as 7c; (2) with eval, at commit 8; (3) keep it recorded | (1): the call fails for every module not yet loaded, and the fix is one line |
| **Q-7-3** | Have the linker read the model's module record (finding 7)? | (1) Yes, as 7b; (2) No: its own walk already reads the shared tree, and row MR1 is recorded as met so | (1): row MR1 says SJL-15.5 reads the record. If 7b's measured cost is not small, it comes back to the owner |
| **Q-7-4** | Fix the escaped function name (finding 2)? | (1) Yes, on its own before 7a; (2) keep it recorded | (1): the name is wrong with no error, and the cause is known |
| **Q-7-5** | Take the loader off the global object (finding 3)? | (1) No: record it open; (2) Yes, as a part of its own | (1): it changes the Engine and Modules projects and what a host can replace, which is not this milestone's work |

**Answered 2026-12-22**, each with option 1:

| Answer | Decision |
|---|---|
| 192a | Q-7-1: commit 7 is 7a to 7c, with one records commit after |
| 193a | Q-7-2: `import()` in eval code is fixed as 7c. It narrows 114a: a module compile takes nothing of the running eval |
| 194a | Q-7-3: the linker reads the model's module record, as 7b |
| 195a | Q-7-4: the escaped function name is fixed on its own, before 7a |
| 196a | Q-7-5: the loader stays on the global object, recorded open |

The base-commit question (the plan's open item) is not asked again here. It does not block commit 7.
