# SJL-15.5 — The commits

[← Milestone SJL-15](sjl-15-static-semantics.md) · [Roadmap](../roadmap.md) · [Ledger](../status.md)

SJL-15.5 moves Broiler.JS's compiler from the bridged `AstNode` tree to the shared tree and the semantic
model. It is planned as commits 1 to 11. **All of them and their records commits are merged. What is left is the rule's judged runs, below under "After commit 11".** All of them are
changes to Broiler.JS.

Written 2026-12-18. It replaces `docs/sjl-15-5-redo/STATE-AND-ROADMAP-2026-12-18.md`, the hand-over note
written when the work was stopped that day. Updated 2026-12-21, after commit 4d and its records commit, and again
when commit 5's design was written. Updated 2026-12-22, when commit 6's design was written and again
when commit 6 was merged, when commit 7's design was written, when commit 7 was built, when commit 8's design was written, and when commit 8 was built and commit 9's design was written. Updated 2026-12-23, when commit 9 was built and when commits 7 to 9 were merged, when commit 10's design was written and when it was merged, and when commit 11 was designed, built and merged.

---

## Where the code is

| Item | Value |
|---|---|
| Last code commit | `79e3040c1` (commit 11d), merged by Broiler-Platform/Broiler.JS#1238. The last of commit 10 is `ee9f3c07d` (10e), merged by Broiler-Platform/Broiler.JS#1232. The last of commit 9 is `33391056a` (9h), merged by Broiler-Platform/Broiler.JS#1226. The last of commit 6 is `b4744a37` (6f), merged by Broiler-Platform/Broiler.JS#1205. The last of commit 5 is `59a0d616` (5e), merged by Broiler-Platform/Broiler.JS#1195; it was on Broiler.JS branch `claude/sjl-15-5-5e`, stacked on `3374fcb5` (5d, branch `claude/sjl-15-5-5d`), stacked on `fdafd287` (5c, branch `claude/sjl-15-5-5c`), `297a3d72` (5b, branch `claude/sjl-15-5-5b`) and `d6f1e218` (5a, branch `claude/sjl-15-5-5a`), which is stacked on the records commit after 4d. The one before it is `e984d1b0` (commit 4d), in Broiler-Platform/Broiler.JS#1189 |
| Last records commit | `c62024538`, after commit 11, merged by Broiler-Platform/Broiler.JS#1239. The ones before it are those after 10 (Broiler-Platform/Broiler.JS#1233), 9 (Broiler-Platform/Broiler.JS#1227), 8 and 7 (Broiler-Platform/Broiler.JS#1220 and #1211), `3a29fa16`, after commit 6, merged by Broiler-Platform/Broiler.JS#1206, `08fe0937`, after commit 5, merged by Broiler-Platform/Broiler.JS#1196, and the records commit after 4d, `8a7be3a1` |
| On Broiler.JS `main` | Commits 1 to 3g by `fa298836` (Broiler-Platform/Broiler.JS#1158), whose first parent is `18345e2b`; then each of 4a to 4d and the records commit after 4d by a pull request of its own (below); then commit 5's six commits by Broiler-Platform/Broiler.JS#1191 to #1196 (2026-12-22), each retargeted onto `main` and merged in turn (`6bf66f20`); then commit 6's ten commits by Broiler-Platform/Broiler.JS#1197 to #1206 in the same way (2026-12-22); then, on 2026-12-23, 9a and 9b by Broiler-Platform/Broiler.JS#1218 and #1219, commits 7 and 8 by Broiler-Platform/Broiler.JS#1207 to #1216, and the rest of commit 9 with the records after 8 and 9 by Broiler-Platform/Broiler.JS#1220 to #1227; then commit 10 and its records by Broiler-Platform/Broiler.JS#1228 to #1233, and the threading fix found on the way by Broiler-Platform/Broiler.JS#1234; then commit 11 and its records by Broiler-Platform/Broiler.JS#1235 to #1239; `main` is `eaf3b12e6` |

**On `main` the compiler reads the shared tree and the model alone**, and no engine project reads the bridge, which serves the parser package's
obsolete types until version `1.0.0`.

## Decided: the rule's base commit

The base commit is `18345e2b`, the first parent of the first merge, and the after commit is `eaf3b12e6`, the merge that brings in commit 11's
records (answer 220a, 2026-12-23). The rule itself provides for several merges. Broiler.JS's `decision-rule-revised-2026-12-23.md`, in bundle
`sjl-15-001`, names SJL-15.5's merges, lists the 19 others between them, and says how a difference one of those makes is read. It is filed
before any judged run.

---

## The commits

Each commit lowers one family and leaves the rest on the bridge, so every commit builds and passes.

| Commit | Family | Scope | State |
|---|---|---|---|
| 1, 1a, 2 | Parse with the library; delete the compiler's own early-error checks | | Done |
| 3a to 3g | Facts read from the model: dynamic answers, scopes, declarations, `arguments`, Annex B, names | | Done |
| 4a | Expressions: the join between the trees, identifiers, `this`, literals, templates, `new.target` | 13 files | Done: `4b14de5b`, Broiler-Platform/Broiler.JS#1160 |
| 4b | Expressions: unary, update, operators, assignment | 12 files | Done: `2378a1b9`, Broiler-Platform/Broiler.JS#1162 |
| 4c | Expressions: members, calls, `new`, optional chains, tagged templates; member targets | 17 files | Done: `fc42180d`, Broiler-Platform/Broiler.JS#1188 |
| 4d | Expressions: array and object literals | 5 files | Done: `e984d1b0`, merged by Broiler-Platform/Broiler.JS#1189 (`21a2d433`, 2026-12-21) |
| Records | The records commit after 4d | Docs only | Done: `8a7be3a1`, merged by Broiler-Platform/Broiler.JS#1190 (`a9978dba`, 2026-12-21) |
| 5a | Statements: expression and empty statements, `if`, `while`, `do`-`while`, `return`, `throw`, `with`, labels, `break`, `continue`, `debugger` | 11 files | Done: `d6f1e218`, merged by Broiler-Platform/Broiler.JS#1191 (`beecb13b`, 2026-12-22). One recorded move (175a) |
| 5b | Statements: blocks, the program's list, `switch`, `try`, variable declarations; the block and `switch` collectors read the model | 11 files | Done: `297a3d72`, merged by Broiler-Platform/Broiler.JS#1192 (`816f445a`, 2026-12-22). No move |
| 5c | Statements: `for`, `for`-`in` and `for`-`of` whose head the for-loop pass leaves alone; rule H ends for those heads | 4 files | Done: `fdafd287`, merged by Broiler-Platform/Broiler.JS#1193 (`9a25feeb`, 2026-12-22). No move |
| 5d | The destructuring engine reads the library's patterns; rule H ends where the pass keeps the user's node ([its design](sjl-15-5-commit-5d-design.md)) | 10 files | Done: `3374fcb5`, merged by Broiler-Platform/Broiler.JS#1194 (`e0f04c60`, 2026-12-22). No move. The pass's port moved to commit 9 (180a) |
| 5e | The mixed `switch` compiles; 3d-06 found to be no defect | 1 file | Done: `59a0d616`, merged by Broiler-Platform/Broiler.JS#1195 (`8ca370d7`, 2026-12-22). One recorded move (179a); 3d-06's record corrected and two order differences recorded open (182a) |
| Records | The records commit after commit 5 (Broiler.JS, docs only): the cut-over record of 5a to 5e in bundle `sjl-15-001`, 3d-06's correction in place | Docs only | Done: `08fe0937`, merged by Broiler-Platform/Broiler.JS#1196 (`6bf66f20`, 2026-12-22) |
| 6a | Functions: declarations, expressions, arrows, methods, parameters, the body ([commit 6's design](sjl-15-5-commit-6-design.md)); a fix to 5d's join first | 9 files | Done: `cd4c9481`, after the fix `aa46cad0`, merged by Broiler-Platform/Broiler.JS#1198 (`52f9a4ed`) and #1197 (`17c7a43e`), 2026-12-22. No move |
| `super` fix | `super` in an object literal's method, found wherever it stands (187a) | 1 file and its tests | Done: `13d7257e`, merged by Broiler-Platform/Broiler.JS#1199 (`61cf0cb8`, 2026-12-22). One recorded move |
| 6b | Classes, `super(...)`, the class-kind parameters | 14 files and a test | Done: `d1d96eef`, merged by Broiler-Platform/Broiler.JS#1200 (`03e5c485`, 2026-12-22). No move |
| 6c | The Annex B copy-out reads the model | 2 files and a test | Done: `73209178`, merged by Broiler-Platform/Broiler.JS#1201 (`6a1dc04d`, 2026-12-22). Two recorded moves (188a) |
| 6d | The scans read the library's tree: captured names, computed keys, field initializers, the object literal's `super` | 8 files and a test | Done: `6228b6d5`, merged by Broiler-Platform/Broiler.JS#1202 (`e5b277bc`, 2026-12-22). One recorded move (189a) |
| Loop heads | A `const` head sees its own bindings; a `let` head's update renames them alone (190a) | 2 files and tests | Done: `e15e3a25`, merged by Broiler-Platform/Broiler.JS#1203 (`3736a1a0`, 2026-12-22) |
| 6e | R-3e-9: an arrow's `var arguments` is its own | 3 files and a test | Done: `c8d9dfd5`, merged by Broiler-Platform/Broiler.JS#1204 (`5a50f168`, 2026-12-22). One recorded move (184a) |
| 6f | Row NE1's rest: a class's name before its static elements; no name for a parenthesised target | 5 files and 2 tests | Done: `b4744a37`, merged by Broiler-Platform/Broiler.JS#1205 (`00f3b90e`, 2026-12-22). Recorded moves (185a) |
| Records | The records commit after commit 6 (Broiler.JS, docs only) | Docs only | Done: `3a29fa16`, merged by Broiler-Platform/Broiler.JS#1206 (`406089c1`, 2026-12-22) |
| Name fix | A function's name written with an escape (195a; [commit 7's design](sjl-15-5-commit-7-design.md)) | 1 file and a test | Done: `ac3c15e1`, merged by Broiler-Platform/Broiler.JS#1207 (`5d0444ae2`, 2026-12-23). One recorded move |
| 7a | Modules, `import()`, `import.meta`, the program's own collectors | 8 files and a test | Done: `257aefab`, merged by Broiler-Platform/Broiler.JS#1208 (`d4e882751`, 2026-12-23). No move |
| 7b | The linker reads the model's module record (194a) | 2 files | Done: `75c8190a`, merged by Broiler-Platform/Broiler.JS#1209 (`9f878e639`, 2026-12-23). No move |
| 7c | Eval code's `import()` loads a module not yet loaded (193a) | 1 file and a test | Done: `51a9f249`, merged by Broiler-Platform/Broiler.JS#1210 (`ac4cddf21`, 2026-12-23). One recorded move |
| Records | The records commit after commit 7 (Broiler.JS, docs only) | Docs only | Done: `38211f0c`, merged by Broiler-Platform/Broiler.JS#1211 (`56503a9c2`, 2026-12-23) |
| 8a | Eval: a direct eval's call, what is read before the compile, the `arguments` scan ([commit 8's design](sjl-15-5-commit-8-design.md)) | 10 files, a test among them | Done: `77f11a541`, merged by Broiler-Platform/Broiler.JS#1212 (`4195ea5e5`, 2026-12-23). No move |
| 8b | No name for a function that a logical assignment does not define (198a) | 1 file, a test and the changelog | Done: `563e7cad8`, merged by Broiler-Platform/Broiler.JS#1213 (`8d99eb02e`, 2026-12-23). One recorded move |
| 8c | `arguments` in a parameter's eval (199a) | 1 file, a test and the changelog | Done: `92d3eb1e8`, merged by Broiler-Platform/Broiler.JS#1214 (`dc6f30e0a`, 2026-12-23). One recorded move |
| 8d | A variable that `delete` removed, in a function's eval code (200a) | 8 files, a test and the changelog among them | Done: `3f8a083a1`, merged by Broiler-Platform/Broiler.JS#1215 (`be6449644`, 2026-12-23). One recorded move. It slows one kind of loop, and stays (202a) |
| 8e | `Execute`'s two lists are no longer filled (201a) | 3 files | Done: `41bb62f6e`, merged by Broiler-Platform/Broiler.JS#1216 (`8e5e29fdc`, 2026-12-23). No answer moves |
| Records | The records commit after commit 8 (Broiler.JS, docs only) | Docs only | Done: merged by Broiler-Platform/Broiler.JS#1220 (`23e50ce95`, 2026-12-23) |
| 9a | A numeric local is read before a later operand writes it, 204a ([commit 9's design](sjl-15-5-commit-9-design.md)) | 1 file, a test and the changelog | Done: merged by Broiler-Platform/Broiler.JS#1218 (`bfd16efd9`, 2026-12-23), from `main`: `16aa79791`. One recorded move |
| 9b | A `let` loop's test and update see the iteration, and nothing of the body (205a) | 1 file, a test and the changelog | Done: merged by Broiler-Platform/Broiler.JS#1219 (`a3a81cf90`, 2026-12-23), on 9a: `4c9027d7c`. One recorded move, wider than designed |
| 9c | A compound or logical assignment's right side is compiled once (206a) | 1 file and a test | Done: merged by Broiler-Platform/Broiler.JS#1221 (`0dd363d5b`, 2026-12-23), on 8e with 9a and 9b merged in: `ea1d78cba`. No answer moves |
| 9d | A plan of each loop with variables of its own | 3 files | Done: merged by Broiler-Platform/Broiler.JS#1222 (`3027c3ca2`, 2026-12-23): `fc3a9b86b`. No move |
| 9e | The numeric tier's analyses | 11 files | Done: merged by Broiler-Platform/Broiler.JS#1223 (`085b091d6`, 2026-12-23): `9b7d750cc`. No move |
| 9f | The guarded numeric trees | 8 files | Done: merged by Broiler-Platform/Broiler.JS#1224 (`02779dbe1`, 2026-12-23): `156c37261`. No move |
| 9g | The loops; the for-loop pass serves the fallback alone (208a) | 13 files and a test | Done: merged by Broiler-Platform/Broiler.JS#1225 (`eb4109d45`, 2026-12-23): `47b0cd7bf`. No move |
| 9h | An assignment to a name found at run time stores once, and only where it assigns (209a, 210a) | 1 file, 2 tests and the changelog | Done: merged by Broiler-Platform/Broiler.JS#1226 (`9f7b9f118`, 2026-12-23): `33391056a`. One recorded move |
| Records | The records commit after commit 9 (Broiler.JS, docs only) | Docs only | Done: merged by Broiler-Platform/Broiler.JS#1227 (`c6625fe65`, 2026-12-23) |
| 10a | A function called from inside a `with` does not see the object, 212a ([commit 10's design](sjl-15-5-commit-10-design.md)) | 2 files, a test and the changelog | Done: merged by Broiler-Platform/Broiler.JS#1228 (`daf5350eb`, 2026-12-23): `791fa84d6`. One recorded move |
| 10b | The compiler lowers the shared tree alone (213a, 215a) | 78 files, 6,200 lines fewer | Done: merged by Broiler-Platform/Broiler.JS#1229 (`9c08056b8`, 2026-12-23): `5074f4739`. No answer moves; `FastCompiler` loses its base class |
| 10c | The compiler's scopes hold the library's nodes | 28 files | Done: merged by Broiler-Platform/Broiler.JS#1230 (`a5ba78925`, 2026-12-23): `d46473c55`. No move |
| 10d | The compiler parses without the bridge | 26 files | Done: merged by Broiler-Platform/Broiler.JS#1231 (`9f8679f71`, 2026-12-23): `7d378e033`. No answer moves; compiling costs less |
| 10e | The free names are the model's; two obsolete facades are left (214a) | 17 files | Done: merged by Broiler-Platform/Broiler.JS#1232 (`17f72b515`, 2026-12-23): `ee9f3c07d`. No program's answer moves |
| Records | The records commit after commit 10 (Broiler.JS, docs only) | Docs only | Done: merged by Broiler-Platform/Broiler.JS#1233 (`84a45befe`, 2026-12-23) |
| 11a | `eval` in a class field or a computed key is strict ([commit 11's design](sjl-15-5-commit-11-design.md)) | 1 file, a test and the changelog | Done: merged by Broiler-Platform/Broiler.JS#1235 (`48206593b`, 2026-12-23). One recorded move, wider than designed |
| 11a, second commit | Six answers lost between 3g and commit 6, on a block function named `arguments` in an arrow | 2 files, a test and the changelog | Done: the same merge. One recorded move |
| 11b | The engine leaves the bridge; the build refuses the old types | 19 files | Done: merged by Broiler-Platform/Broiler.JS#1236 (`ed5a17d48`, 2026-12-23). No move |
| 11c | The tests left to migrate; the benchmarks' parse | 175 snippets, a test and 7 files | Done: merged by Broiler-Platform/Broiler.JS#1237 (`fa7af551b`, 2026-12-23). No product code |
| 11d | Comments alone | 26 files | Done: merged by Broiler-Platform/Broiler.JS#1238 (`ca4ee1a4f`, 2026-12-23) |
| Records | The records commit after commit 11, with part I's search script | Docs and the script | Done: merged by Broiler-Platform/Broiler.JS#1239 (`eaf3b12e6`, 2026-12-23) |

Records commits are docs only: one after each of 5 to 10. The one after 4d is done.

### How 4a to 4d were made

Not as the steps below describe. They were made in a later session, on a Windows machine, from `main`, and none
went through the seven gated checks, whose scripts are tied to the earlier session's container. Each was checked
against `main` as it stood before it:

- the lowered tree of 167,532 compiles (55,844 test262 and parse-corpus files, as sloppy, strict and module code),
  identical, with the join's switch at `check` and, from 4b, also at `off`. No join was dropped;
- a copy with deliberate mistakes, which the comparison found (4b to 4d);
- a part of test262 for the families each moves, with no verdict changed;
- the Integration, BuiltIns, Parser, Compiler and Architecture tests;
- the compile cost: 5 to 7% more time at 4a, for the join, and no change from 4b to 4d.

Broiler.JS's bundle `sjl-15-001` README holds the full record: what each commit takes, where it departs from the
design, what stays on the bridged tree, and where every open item goes.

### Carried into each commit

- **Records after 4d (done).** The corrections to R4's README notes, the homes of the leftover items, and the
  template raw-text divergence (a leading `}` is dropped), which is kept and recorded.
- **5.** Item 3d-06 (found no defect at 5e, 182a); the "No label found" fallbacks (done at 5a); the `for`-head fallback on the bridge ("rule
  H": ended at 5c, and at 5d where the pass keeps the user's node); `CreateAssignment`'s statement callers (5b) and the
  engine (5d). The copy-out's blocking test moved to 6 (176a); the loop pass's lists and scope pushes moved with the
  pass to 9 (180a).
- **6.** The Annex B copy-out and its blocking test (176a); a decorated class's position; the class and `FunctionName` pushes; R-3e-9 and the arrow `var arguments` family; class-kind parameters;
  row NE1's second half; `super` calls.
- **7.** The module halves of rows MR1 and MR2; the program's own collectors (178a).
- **8.** `Execute`'s three lists; the eval-code test group; item 3e-09; the missing clear of a parenthesised
  logical target.
- **9.** The instruments' lookup by name; the counting blindness; a logical right side compiled twice; numeric
  speculation; as its last part, the for-loop pass ported, with its lists, its scope pushes and the rest of rule H
  (180a).
- **10.** The eval chain at `with` and holder entries; `arguments` under `with`; CI-14's limit; R-3a-4 and
  R-3b-14; the free-name scan; the two unsafe instrument residuals; the parser bridge's lists.
- **11.** The rest of the test migration, the admission files, and the comment-only cleanup.

### How each commit is made

1. **Design on paper**: the rows it implements, the files it touches, and a prediction for every check.
2. **Build and compare**: the development check against the previous commit must show no difference that was not
   predicted.
3. **Run the gated checks** (a, b, c, d, e-eval-neg, e-annexb-neg, e-class-neg), one run on the machine at a time.
4. **Commit**, fast-forward only.

Anything not predicted stops the commit and goes to the owner.

For 4a to 4d the prediction was no move at all against 3g, and none moved in the checks above.

---

## After commit 11

[The plan of the judged runs](sjl-15-judged-runs-plan.md) takes these steps up in detail and replaces them: B-2 falls away, B-4 to B-9 are its R-2 to
R-6, and B-10 is its R-7.

| Step | What |
|---|---|
| B-2 | A local test262 run that names every path that changed |
| B-3 | The pull request. *Done otherwise: each commit had its own, Broiler-Platform/Broiler.JS#1158 to #1239* |
| B-4 to B-9 | Base and after runs of the rule's parts A to I, and the per-part judgement |
| B-10 | Part J, the measurement, on the owner's lane `win-x64-r7-5800x`. It is a rule part and no gate clause |
| SJL-15.6 | The exit reading over both repositories; Broiler.VM's records catch up on Broiler.JS's merges |

---

## Owner answers that still bind

| Answer | Decision |
|---|---|
| 164a | Commits 4 to 11 go in the order above, one family each. B-2 to B-10 are planned in detail after commit 11 |
| 165a | Commit 4 is split into 4a to 4d, with one records commit after 4d |
| 166a | The leftover items go where this plan lists them |
| 167a | One diagnostic run per part of commit 4, before its gated checks |
| 168a | The template raw-text divergence is kept and recorded |
| 169a | Commits 5 to 11 may each sit on one docs-only commit |
| 170a | In 4a to 4d, a step-c test that fails on time and then passes may continue, with a filed record. Failing twice stops |
| 163a | If `main` moves under the branch, how to merge is the owner's question |
| 171a | Commit 5 is split into 5a to 5e, with one records commit after |
| 172a | The for-loop pass is ported at 5d, which gets its own design first |
| 173a | Item 3d-06 is fixed at 5e, after the parts that move nothing |
| 174a | The "No label found" fallbacks become internal errors |
| 175a | 5a takes the escaped-label fix on both paths, as its one recorded move |
| 176a | The Annex B copy-out's blocking test moves to commit 6 |
| 177a | The destructuring engine reads the library's patterns from 5d |
| 178a | The program's own collectors move with modules (commit 7) |
| 179a | The `switch` that mixes number and string cases, which does not compile, is fixed at 5e |
| 180a | The for-loop pass is ported as the last part of commit 9, once its readers (commits 6, 8, 9) read the library's tree; revises 172a |
| 181a | 5d is one commit: the destructuring engine and the lexical heads' kept nodes |
| 182a | 3d-06 is no defect: its record took V8's order for the specification's. The two differences found beside it (functions by first declaration, Annex B names last) are recorded open, not fixed |
| 183a | Commit 6 is split into 6a to 6f, with one records commit after |
| 184a | R-3e-9 is fixed as 6e |
| 185a | Row NE1's rest is taken as 6f: the class name at every site, the default export's among them, and no name for a parenthesised target |
| 186a | Names from literal keys are no defect |
| 187a | The `super` scan of an object literal's methods is fixed on its own, before 6b |
| 188a | 6c takes two moves: a block function replaces the body's function of its name, and leaves the enclosing block's |
| 189a | 6d reads a `catch` pattern's expressions, in the scans, their fallbacks and the numeric analysis |
| 190a | The loop heads are fixed on their own, after 6d and before 6e |
| 191a | The loop-head fix is committed over a timing test that failed twice, with its measurements recorded |
| 192a | Commit 7 is split into 7a to 7c, with one records commit after |
| 193a | `import()` in eval code is fixed as 7c; a module compile takes nothing of the running eval, which narrows 114a |
| 194a | The linker reads the model's module record, as 7b |
| 195a | The escaped function name is fixed on its own, before 7a |
| 196a | The module loader stays a property of the global object, recorded open |
| 197a | Commit 8 is split into 8a to 8e, with one records commit after |
| 198a | A logical assignment names no function it does not define, everywhere, as 8b |
| 199a | Eval code in a parameter sees the function's `arguments`, as 8c |
| 200a | The deleted variable is fixed as 8d; it comes back to the owner if it slows eval code that deletes nothing |
| 201a | `Execute`'s two lists are no longer filled, as 8e; its signature stays |
| 202a | 8d stays as it is, though it slows a tight `var` loop in eval code by 5 to 8% |
| 203a | Commit 9 is split into 9a to 9g, with one records commit after |
| 204a | The wrong arithmetic is fixed as 9a, from `main` |
| 205a | The eval in a loop's update is fixed as 9b, from the same base |
| 206a | The right side is compiled once, for logical and compound assignments, as 9c |
| 207a | The deferral instruments move to commit 10, with the free-name scan |
| 208a | The for-loop pass stays for the fallback and `check` mode until commit 10 |
| 209a | A logical assignment that does not assign stores nothing, as 9h |
| 210a | The right side of a plain `=` is compiled once too, as 9h |
| 211a to 216a | In [commit 10's design](sjl-15-5-commit-10-design.md), section 8 |
| 217a to 221a | In [commit 11's design](sjl-15-5-commit-11-design.md), section 7 |

`main` has moved since 163a, by the merge of the branch itself and then by 4a to 4c and the fixes between them.
Each of 4a to 4d started from `main`, so no merge was needed; how the rule reads those merges is the base
question above.

---

## Where the working material is

The stopped session's working folder is on Broiler.JS's branch `claude/busy-lamport-m3yprr-sjl155-backup`. Each
commit there holds a different part, so the commit matters:

| What | Commit | Path under `sjl155-backup/` |
|---|---|---|
| Commit 4's design (4a to 4d) | `f6fbe29c` | `rb32/design-4.md` |
| The check scripts ("v13"), inputs and partial 4a source | `c6580284` | `s155/` |
| The check records of commits 3c to 3g | `5ce1b37f` | `s155/b1/` |
| Every ruling and owner answer, in full | `3fb4c048` | `common-rules-1118-reconstructed.md` |
| The original hand-over, with every hash | `3fb4c048` | `STATE-AND-ROADMAP-2026-12-18-final.md` |

To read one:

```sh
git show f6fbe29c:sjl155-backup/rb32/design-4.md
```

The scripts name paths of the container they ran in (`/home/user/...`), so they need those paths adapted before
they run elsewhere. **Do not delete the branch before SJL-15.5 is complete.**
