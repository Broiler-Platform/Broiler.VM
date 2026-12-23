# SJL-15.5 — The design of commit 11: tests and records

[← Commit plan](sjl-15-5-commit-plan.md) · [Milestone SJL-15](sjl-15-static-semantics.md) · [Roadmap](../roadmap.md)

Written 2026-12-23. This is step 1 of commit 11, the design on paper: what it takes, the files, and a prediction for
every check. Five points are the owner's (Q-11-1 to Q-11-5, section 7).

All of commit 11 changes Broiler.JS. Paths below are under `Broiler.JS/`, unless they say otherwise.

---

## 1. Where it starts

| Item | Value |
|---|---|
| Parent | Broiler.JS `main`, `41451f66c`: commits 1 to 10, and Broiler-Platform/Broiler.JS#1234 (two threads in `Eval`) |
| Compared against | The same commit |

## 2. What binds commit 11

It is the last commit of SJL-15.5, so what the milestone asks for the whole package must hold after it:

- **Nothing in the engine reads the bridge** (the milestone's SJL-15.5, and the roadmap's "done when").
- **Part I of the rule**, the deletion search. Its script is committed "with the after commit's change", which is this one, with two
  controls that it must report.
- What the plan gives to 11: the rest of the test migration, the admission files, and the comment-only cleanup (answer 120a).

## 3. Findings that shape the design

1. **Two engine projects still call the bridge.** `JSFunction.cs` (BuiltIns) and `JSModuleContext.cs` (Modules) check the text of
   `new Function` and of a CommonJS module with `SharedSyntaxBridge.CheckDynamicFunction`. It builds no old tree: it is a parse by the
   library that happens to live in `Bridge/`. Commit 10 looked at the compiler's project alone, as part I does.

2. **"Part I of the rule is met" in commit 10's record is too early.** No search script was run, and a dry run of the search now finds two names
   of the deletion list that are still members of `FastCompiler`: `HasSimpleParameterList` and `ParameterNamesContain`. They read the
   model, but the rule's reading R-1 (2026-12-03c) says of a third such name that the same type's member is a hit no kind admits. The other
   hits are of admitted kinds: comments, records, the two facades, and another type's members (`FunctionScope`,
   `NumericLocalAnalysis`). The old tree's types themselves are named by the two facades alone.

3. **The build hides new uses of the old types.** `Directory.Build.props` turns the obsolete mark `BJS0002` off everywhere, "until milestone
   SJL-15.5 moves the compiler". Tried on a scratch copy with it on: in the engine's projects only the parser, the tree's own project and the compiler's
   two facades use an obsolete type. So it can be on for every other engine project.

4. **`eval` in class code is not strict** in a field's initializer and in a computed key. Class code is always strict, but the eval code
   runs as sloppy code there: `class A { v = (eval("var x = 7"), typeof x) }` finds `x`, `eval("undeclared = 1")` makes a global, and
   `eval("with ({}) {}")` is accepted. Of 16 probes 12 differ from node; methods, static blocks and an arrow in a field are right. Commit
   10's record knew one form of it, the leaked `var`.

   **The cause**: a direct eval's call passes the compiler's own strict flag, which is not set while these parts of a class are lowered. The model knows
   that they are strict. The fix is not tried.

5. **Two benchmarks no longer measure what the compiler does.** `CompilePhaseMetrics` takes "parse" from `FastParser`, which builds the old
   tree that no compile builds since 10d, and its free-name scan is now the facade, which parses the text again. Four other
   benchmark files parse the same way. The parse is counted too high, and what is left for lowering too low.

6. **Most of the tests to migrate exist.** The plan names four groups. The text that listed them one by one is lost; what is left are their names.

   | Group | State |
   |---|---|
   | The `arguments` scan's arrows | In `EvalCodeTests` (8a) |
   | Eval code's own scope, eight tests | Covered in part by `EvalCodeTests`' 95 lines; to be completed |
   | Snippet 3a-50, a function in eval code that holds `arguments`, in its eval form | Missing |
   | The copy-out of a block's function in an arrow, from eval code | One line; to be completed |

   The facade tests (`FreeNameScanTests`, the parser's own) stay with the facades.

7. **The admission texts are found.** Commits 3a, 3b and 3e were committed with listed answers that moved, some of them away from the
   specification's. The records said the texts would be filed later. They are on the backup branch: the texts under answers 125a (with its correction), 129a and
   140a/141a.

   Their 7 wrong answers, run again on commit 10e: four are right now (3a-18, 3a-25, 3a-27, 3b-17), two end in a stack error as node's do
   (3a-24, 3a-37), and one is still wrong (3a-15).

8. **About 40 comment lines in some 25 files speak of what is gone**: the bridge's lists, the for-loop pass, `SyntaxValidation`.

9. **Six right answers were lost during the series, and no record says so.** Commits 3a to 3g were gated on 82 snippets; from 4a on nobody
   ran them. Run now in the same mode, 3a-01 to 3a-05 and 3a-07 give another answer than at each of 3a to 3g. All are one rare form: an arrow whose
   block holds `function arguments() {}`, with `arguments` then read by a direct eval in a further arrow inside it. The reader finds the enclosing function's
   object, where it should find the function.

   They were lost between commit 3g and the end of commit 6; commits 7 to 10 give the same answers. The commits between hold both the series and
   the fixes to eval of 2026-12-20 and 21. Which one it was is not found yet.

## 4. The change

### 4.1 Class code's eval (11a, if taken)

A direct eval in a field's initializer or a computed key passes strictness on as the model gives it. With tests for each form of
finding 4.

**The lost answers (finding 9, Q-11-5)**, as a commit of its own beside it: the commit that lost them is found by building the ones between, and the
fault is fixed there. If the fix is more than a few lines, or moves another answer, it stops and comes back to the owner.

### 4.2 The engine leaves the bridge (11b)

- The check of a dynamic function moves to `Broiler.JavaScript.Parser/SharedSyntax/`, with the library's own function kind. The same parse, the same
  refusal and place. `Bridge/` then serves the parser package's obsolete types alone.
- The two names of finding 2 change, and nothing else about them does.
- `BJS0002` is off only where it is needed: the parser's and the tree's projects, the two facade files, the tests and the benchmarks. In every other engine
  project a use of an obsolete type is an error.
- A test in the architecture project: no assembly but the parser's own refers to `Broiler.JavaScript.Parser.Bridge`.

### 4.3 Tests and instruments (11c)

- The 82 snippets of finding 9 become a test, each with the answer it should have, so that they are run from now on.
- The missing tests of finding 6, each expected answer the specification's, checked with node.
- The benchmarks parse as the compiler does, and count free names from the model (Q-11-3).

### 4.4 Comments (11d)

The lines of finding 8, and those answer 166a names. A comment says what the code does now; history stays where it explains a
choice. No code line changes.

### 4.5 Records (one commit, docs only but for the script)

- Part I's search script with its two controls, run at 11d, every hit listed with its kind.
- The four admission texts, as they are on the backup branch, with their hashes.
- Commit 10's sentence on part I, corrected in place with a dated note.
- `docs/roadmap/SharedLibraries.md` and its status page, which still say that the cut-over is half done.
- The cut-over record of 11, and what SJL-15.5 leaves open.

**Unchanged**: the Frontend; the bridge, the old tree, `FastParser` and the two facades, which stay until `1.0.0`; the public surface.

## 5. The split (Q-11-1)

| Part | Takes | Prediction |
|---|---|---|
| **11a** | Finding 4, and finding 9 as a second commit | Answers move toward the specification, for eval in these two places and for finding 9's form alone |
| **11b** | Findings 1 to 3 | No move |
| **11c** | Findings 5 and 6 | No product code changes |
| **11d** | Finding 8 | Comments alone |
| **Records** | Section 4.5 | Docs, and the search script |

## 6. Predictions and checks

| Check | Part | Prediction |
|---|---|---|
| The probes of commits 7 to 10, and new ones on eval in class code | 11a | The old ones unchanged; the new ones as node |
| The 82 snippets | 11a | The six lost answers come back; no other moves |
| test262: `language/eval-code`, `expressions/class`, `statements/class` | 11a | No test that passes fails |
| Lowered trees of the corpus against `main` | 11a, 11b | 11a: only sources with an eval in these places differ. 11b: identical |
| Refusals of `new Function` and CommonJS text: message, type, line | 11b | Identical |
| A scratch use of an old type in an engine project, and a scratch call of the bridge | 11b | The build and the new test report them |
| test262: `built-ins/Function` and the generator and async constructors | 11b | No verdict changed |
| Compiled code with the comments left out | 11d | Identical |
| The search and its two controls | Records | No hit outside the admitted kinds; both controls reported |
| The six test projects and the scripts' own tests | All | Pass |

Anything not predicted stops the part and goes to the owner.

## 7. Questions for the owner

| # | Question | Options | Recommended |
|---|---|---|---|
| **Q-11-1** | Split commit 11? | (1) 11a to 11d as drafted, one records commit after; (2) 11b to 11d as one commit | (1): comment changes hide no code change then |
| **Q-11-2** | Fix eval in class code (finding 4)? | (1) Yes, as 11a, from `main`, on its own; (2) keep it recorded open | (1): it is a silent wrong answer, and the cause is known |
| **Q-11-3** | The benchmarks' parse (finding 5)? | (1) Measure the parse the compiler makes, and record that older "parse" figures do not compare; (2) keep the old parse, so that they do; (3) report both | (1): the old figure describes work that no compile does |
| **Q-11-4** | The rule's base commit, open since commit 4a? | (1) A dated revision of the rule, filed before any judged run: the base stays `18345e2b`, the after commit is the merge that ends commit 11, and the fixes merged between are listed; (2) the rest as a second window with its own base | (1): nothing has been judged yet, and no work is repeated |
| **Q-11-5** | The six lost answers (finding 9)? | (1) Find the commit and fix it, beside 11a; back to the owner if it is no small fix; (2) record them open | (1): they were right, and a commit of this work or beside it broke them. The form is rare, so (2) harms few |

Q-11-4 is asked now because the records commit is the last place to file the revision before the base runs (step B-4).

## 8. What SJL-15.5 leaves

| Left to | What |
|---|---|
| B-2 to B-10, then SJL-15.6 | The judged runs and the exit reading |
| Version `1.0.0` | The bridge, the old tree and parser types, and the two facades |
| Recorded open | A direct eval's `var arguments` in a function whose parameters hold an expression (216a), snippet 3a-15, and the open items of the earlier designs |
