# SJL-15 — The plan of Broiler.JS's judged runs

[← Milestone SJL-15](sjl-15-static-semantics.md) · [Commit plan of SJL-15.5](sjl-15-5-commit-plan.md) · [Roadmap](../roadmap.md)

Written 2026-12-23, after SJL-15.5's last merge. It is the detailed plan of steps B-2 to B-10, which answer 164a left until commit 11
was done. Four points were the owner's (section 7), answered the
same day.

**No part has been run for this plan.** What section 3 says comes from reading the two commits, their diffs and the tools, and from building
the tools. A revision of the rule written after a run is seen is weaker evidence, so what needs one comes first.

---

## 1. What is judged

Bundle `sjl-15-001`'s rule in Broiler.JS, as revised last by `decision-rule-revised-2026-12-23.md`. Ten parts, each deciding alone.

| | Commit |
|---|---|
| Base | `18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` |
| After | `eaf3b12e60d3f448b0d7e8e9d8a41a59abf26ee2`, the merge of Broiler-Platform/Broiler.JS#1239 |
| Merges between | 72, the after commit among them |

They answer the milestone's clauses 1 to 3, 10 and 11 for Broiler.JS. SJL-15.6 reads the clauses from them.

## 2. Where each part stands

| Part | Asks | Needs | Where | About |
|---|---|---|---|---|
| **A** test262 | Every path's verdict at both commits, in two variants, with negative tests | 2 runs | GitHub, `test262-evidence.yml` | 65 minutes each, side by side |
| **B** the model merges | Each model merge changes no answer | **Nothing.** Read met at each | | |
| **C** the parse corpus | Outcome, type, message and tree of 55,751 inputs, each in its variants, at both commits | 2 runs, a control, the classes | Container | 6 minutes each |
| **D** the closure suites | 19 named test classes pass at both commits, none of their tests deleted | 2 runs, and **a revision first** (finding 1) | Container | Minutes |
| **E** the `semantics` vectors | Every vector matches or differs as listed | 2 runs, a control | Container | 10 minutes each |
| **F, G** the library | The model's contract, rule SL9, Native AOT | **Nothing.** Read met at `159fd811` | | |
| **H** fuzzing | 64 mutants of each of about 500 seeds: accepted or a `SyntaxError` | 1 session of two seed lists, a control | Container | One to two hours, not measured yet |
| **I** the deletion search | Nothing on the deletion list is left | 1 search, two controls | Container | A minute |
| **J** compile time | No workload compiles slower than the noise | 27 runs for each workload, and a second session if the first reads met | The owner's workstation | One sitting |

The times for A are those of the two runs of bundle `sjl-14-001`, and those for C and E of this bundle's earlier runs. The others are estimates.
*(Corrected the same day: C's row read "2,270 inputs", which is the number of files the repository stores of them.)*

**Why B, F and G need nothing.** The library's source is the same tree at `159fd811`, the last model commit, at the base and at the after
commit. The rule judges F and G at the last model commit before the base, and B at each model commit.

## 3. Findings

1. **Part D would read NOT MET as it is written.** It asks that "no test of the named classes is deleted". Commit 10e deleted one,
   `FreeNameScanTests.TheOnePassFormAgreesWithAnIndependentOracle`, with its 11 cases. It held the compiler's own free-name walk against a naive
   one, and that walk is on the rule's deletion list. The other 18 classes lost no test: `CaptureLayoutTests` gained one, and 17 files are unchanged.
   The commit's record named the deletion, and nobody held it against part D. This is a question (Q-R-1).

2. **The two runs of part A are comparable.** The workflow, its shard action, the runner scripts, the vectors, the seeds and the
   correction tables are the same files at both commits. No branch stands at the base commit any more, but the workflow takes the commit to
   test as an input.

3. **Most changed answers will be in none of the rule's classes.** Its classes C1, E, T and M name what the model corrects. SJL-15.5 also
   took fixes by row, and 19 other merges stand between the commits. Items 4 and 5 of the last revision say how both are read: each difference is
   listed with the merge that made it, shown by the answer at that merge and at the one before it. No tool does that yet. It has to be
   made, since a changed path may lie in any of 72 merges.

4. **Part J needs its column named and a collector.** Its protocol says how to repeat the runs, but not which column of the harness it
   reads. The rule's quantity, source text to compiled delegate, is `endToEndMs` by the session's reading. Commit 11c changed what `parseMs` and
   `treeMs` mean, and not this one. The collector of bundle `sjl-14-001` reads `parseMs`.

5. **The old tools build at both commits**: the parse-corpus tool, the fuzzing session and the vectors' runner. Part C's reading aid is made to be
   built outside the repository, against the published packages.

6. **Two controls are described and not written down as edits**: part H's (the compiler throws on one fact of the model) and part E's (one vector's
   expected outcome turned round).

**What is known already.** CI ran the suites and the vectors on the merges, and SJL-15.5's own checks ran parts of test262, so parts D, E and I
are not blind. No run compared the whole of test262 between the two commits. Part A is the part whose outcome is open.

## 4. The steps

| Step | What | Who | Waits on |
|---|---|---|---|
| **R-1** Prepare | One pull request to Broiler.JS, docs and tools only, merged before any run: the revision for finding 1, the tool of finding 3, the two controls as patches, part J's column and collector, and the commands of every run | Session | The answers of section 7 |
| **R-2** Dispatch part A | Two runs of `test262-evidence.yml`, at the base and at the after commit, with the inputs the rule fixes | Q-R-2 | R-1 |
| **R-3** Run C, D, E, H and I | From a clean `git archive` of each commit, `TZ=UTC` and no `LANG`, one after another; each control first | Session | R-1 |
| **R-4** Compare and attribute | Each part's differences by its classes. For the rest, the merge that made each. Every difference left over is a finding | Session | R-2, R-3 |
| **R-5** Findings | All of them at once, by row, with a recommendation each | Owner | R-4 |
| **R-6** Record | One pull request: the runs with their digests, the comparisons, and each part read met or not met | Session | R-5 |
| **R-7** Part J | On the workstation, with the collector. It can share a sitting with the roadmap's items 2 to 5 | Owner | R-1 |
| **R-8** | SJL-15.6: the judgement over all parts, and the exit reading over both repositories | Both | R-6, R-7, and how clause 5 is closed |

R-2 and R-3 run side by side, so without findings the runs take a few hours.

**This replaces the older steps**: B-2, a local test262 run before the pull request, has no pull request left to guard, and part A names every
changed path. B-3 is done. B-4 to B-9 are R-2 to R-6, and B-10 is R-7.

### What R-1 holds

| File, in bundle `sjl-15-001` | What |
|---|---|
| `decision-rule-revised-<date>.md` | Finding 1's answer, and nothing else that decides |
| `tools/attribute/` | Builds the shell at the merges between the two commits and finds, for each changed row, the merge where its answer changes |
| `controls/` | Parts E's and H's edits as patches |
| `collect-part-j.py` | Part J's session, after `sjl-14-001`'s, reading `endToEndMs` |
| `judged-runs.md` | Each command, environment and output folder, before the first run |

The attribution tool is tried on a difference that is known, such as commit 11a's, and not on a part's population.

**Done 2026-12-23**, on Broiler.JS's branch `claude/sjl-15-judged-runs`, where `judged-runs.md` is the protocol. No part was run. The attribution
tool was tried on six scripts and one corpus input whose change is known, and named the merge of each. The tool that stands in for
the deleted test gives no difference at the base commit, and was not run at the after commit. Three names differ from the table: the controls' edits
are in `controls-edits/`, and `tools/judged-runs/` and `tools/part-d/` came along.

**The runs, 2026-12-23.** Parts A, C, D, E, H and I were run and compared, on Broiler.JS's branch `claude/sjl-15-judged-results` (`comparison/README.md` of the
bundle). Nothing is declared yet. Parts C, D, E, H and I leave no difference the rule does not explain. Part A has one regression: an arrow function at a script's top
level that declares a function in its body leaves a global of that name. Both commits do so, and since commits 1 to 3 the name `arguments` does too where the arrow has
parameters, which one test262 row sees.

**The fix, answered 2026-12-23 (226a):** "Fix the arrow function defect and run again". The defect is wider than the row: the function also overwrote a variable of its name
outside the arrow. The merge of the fix is the new after commit, by the rule's revision `decision-rule-revised-2026-12-23c.md`, and every after run and control is taken
again. Part J waits for it.

**The second runs, 2026-12-24**, at `2e1c8ea9`, the merge of the fix. Parts A, C, D, E, H and I read met (`comparison-2/README.md` of the bundle, merged with
[Broiler.JS#1243](https://github.com/Broiler-Platform/Broiler.JS/pull/1243)). Part A has 36 rows from fail to pass and no regression. Open are part J on the workstation (R-7) and SJL-15.6 (R-8).

## 5. How a result is read

| Outcome of a row | Reading |
|---|---|
| The same at both commits | Nothing |
| Changed, and a row of the correction tables or of a dated revision explains it | Its class, listed |
| Changed toward the specification, by a merge of the revision's tables or a move the bundle's record names | Listed with the merge and the changelog entry (items 4 and 5) |
| Changed toward the specification, and nothing names it | A finding: to the owner by row |
| Changed away from the specification | A regression: the part is not met |

A path that times out is run again alone by the workflow, and both runs are kept.

## 6. What can go wrong

| Risk | What then |
|---|---|
| Part A shows a regression | Q-R-3 |
| The shells of old merges no longer build here | The attribution takes the nearest merges that do, and says so. The eight tried for commit 11a all built |
| A run is lost or incomplete | It is taken again whole, and both are kept. An incomplete run decides nothing |
| Broiler.JS's `main` moves meanwhile | Nothing changes. Both commits are fixed, so no hold is needed |
| This container is lost | Each finished run is pushed to the records branch before the next begins |

## 7. Questions for the owner

| # | Question | Options | Recommended |
|---|---|---|---|
| **Q-R-1** | Part D and the deleted test (finding 1)? | (1) A dated revision before any run admits this one deletion by row, since the test's subject is itself on the deletion list; its 11 sources are run on the facade instead, against the answers the test expected; (2) bring the test back on the facade, which makes a new after commit and needs a revision for that; (3) run as written, and part D reads not met | (1): nothing has been run, so the revision is not weaker evidence, and the 11 sources keep what the test was for |
| **Q-R-2** | Who starts the two test262 runs? | (1) The session, by the GitHub API, once R-1 is merged; (2) the owner, as for SJL-14 | (1): the inputs are fixed by the rule, and `judged-runs.md` lists them first |
| **Q-R-3** | If a part shows a regression? | (1) Every run is finished, and all findings come at once. A fix then makes a new after commit, by a dated revision, and all after runs are taken again; the base runs stay; (2) stop at the first and fix it | (1): the after runs are taken again once at most, and not once for each finding |
| **Q-R-4** | Items 4 and 5 of the revision of 2026-12-23, the session's reading of changes that other merges, or fixes within SJL-15.5, make? | (1) They stand: toward the specification is listed, away from it is a regression, whoever made it; (2) only a row of the correction tables admits a change, so each other one comes to the owner by row | (1): 19 merges and some 20 recorded moves are known and in the changelog. What nothing names comes to the owner under either |

**Answered 2026-12-23**, each by option 1:

| Answer | Decision |
|---|---|
| 222a | Q-R-1: part D admits the one deletion by a dated revision, and its 11 sources are run instead |
| 223a | Q-R-2: the session starts the two test262 runs, once the preparation is merged |
| 224a | Q-R-3: every run is finished before a finding is acted on |
| 225a | Q-R-4: items 4 and 5 of the revision of 2026-12-23 stand |

Q-R-4 was asked because it was filed as the session's reading. After the first run it could not be changed without weakening the evidence.
