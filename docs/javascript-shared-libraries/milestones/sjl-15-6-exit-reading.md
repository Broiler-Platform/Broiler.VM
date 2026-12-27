# SJL-15.6: the exit reading

**Read 2026-12-24, and confirmed by the owner the same day** (answer 228a: "Confirm the reading", to "Do you confirm the exit reading, with 633 files instead of 148 on the list for clause 5?").

**All eleven clauses of SJL-15 are read met, clause 5 and others on weaker evidence.** The [milestone](sjl-15-static-semantics.md) holds the clauses.

**The gate itself is not met yet.** A milestone may not meet its gate before those it waits on, and SJL-14's clause 6 and SJL-3's clause 13 are open, each on a measurement on the owner's lane
([the sessions](../lane-sessions.md)). Nothing is accepted, since review is deferred.

**Noted 2026-12-27:** the measurement clauses this gate waited for are withdrawn, by the owner's choice under [SJL-D-23](../decisions.md#sjl-d-23). Nothing but review holds it now.

## 1. The clauses

"VM" is Broiler.VM's bundle [`sjl-15-001`](../../evidence/sjl-15-001/README.md), "JS" Broiler.JS's bundle of the same name.

| # | Clause | Evidence | Reading |
|---|---|---|---|
| 1 | The semantic model is implemented under the contract | JS part F, read met at `159fd811`; the Frontend's tree is the same at the base and at the after commit | Met |
| 2 | Every catalogue row is covered | JS part F, as above. Rows EA0006 to EA0008, which only a run reaches, are named as the rule asks | Met |
| 3 | Rule SL9 and the Native AOT probe pass | JS part G, read met at `159fd811` | Met |
| 4 | The binder pass is gone, and the lowering reads the model | VM parts B, D and H, read met over both windows. `JsBinder` is declared nowhere in the source | Met |
| 5 | The slice path is rebuilt on the shared model, and the slice corpus is the same but for listed moves | VM part S, read met on weaker evidence by the revision of 2026-12-24 (answer 227a) | Met, on weaker evidence |
| 6 | Artifacts are byte-identical, or every difference is classified | VM part B, read met over both windows | Met |
| 7 | test262 in both forms meets the rule | VM part A, read met over both windows | Met |
| 8 | Rules N5 to N9, N12, N16 and N19 hold | VM part D, read met over both windows | Met |
| 9 | Every root is published and run in three modes | VM part I, read met over both windows | Met |
| 10 | Broiler.JS's scope analysis and scattered early errors are gone, and its compiler reads no bridged tree | JS part I, read met at `2e1c8ea9` | Met, on weaker evidence |
| 11 | test262 per path meets the rule, and every correction is listed | JS part A, read met at `2e1c8ea9`: 36 rows from fail to pass, each listed, and none worse | Met, on weaker evidence |

**Weaker evidence, to be named with the verdicts.** For 10 and 11: the rule's revision that names `2e1c8ea9` was written after the first runs were seen. For 11: the changelog
entry for the corrections of SJL-15.5's commits 1 to 3 and 6 was written after the runs. For 4 and 6 to 9: the readings of windows 1 and 2 the bundle lists as weaker.

**The records.** JSD-0088 and JSD-0089 stand for decision SJL-D-13. Broiler.JS's record closing Modernization's invariant 3 is the note of 2026-12-24 in its
`docs/roadmap/Modernization.md`.

**The rule parts that are no clause.** VM part J, the compile measurement, is read not met (answer 62b). JS part J is not run. Neither holds the gate.

## 2. Clause 5

**Decided 2026-12-24 (answer 227a): admit the 72 lines by a dated list.** `census-test` reads test262's module files under the script goal. The deleted `SliceParser` parsed module syntax
there, and the library refuses it, as the specification does. [The revision of 2026-12-24](../../evidence/sjl-15-001/decision-rule-area-revised-2026-12-24.md) names the 633 files that
moved so and the 72 lines they move. They were found by taking the census file by file at both commits, which prints both filed outputs byte for byte, and no other unnamed file moved.

The question to the owner named 148 files at first. That was a count of the files with an `export` whose artifact row moved, not of the files behind the lines.

Not taken: repairing the census and running both commits again; and leaving the clause unmet.

## 3. What is left

1. Part J of Broiler.JS's rule, on the workstation. It closes the bundle and no clause waits for it.
2. The gate, with SJL-14's clause 6 and SJL-3's clause 13.
