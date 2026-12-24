# SJL-15.6: the exit reading, drafted

**Drafted 2026-12-24. It decides nothing.** It lays out SJL-15's eleven clauses with the evidence each rests on, so that the reading can be made as soon as the
two open points are closed. The clauses are the [milestone](sjl-15-static-semantics.md)'s, and the verdict on each is the owner's to confirm.

**Open:** clause 5, which needs the owner's decision (section 2), and part J of Broiler.JS's rule, which is a rule part and no gate clause.

## 1. The clauses

"VM" is Broiler.VM's bundle [`sjl-15-001`](../../evidence/sjl-15-001/README.md), "JS" Broiler.JS's bundle of the same name.

| # | Clause | Evidence | As drafted |
|---|---|---|---|
| 1 | The semantic model is implemented under the contract | JS part F, read met at `159fd811`; the Frontend's tree is the same at the base and at the after commit | Met |
| 2 | Every catalogue row is covered | JS part F, as above. Rows EA0006 to EA0008, which only a run reaches, are named as the rule asks | Met |
| 3 | Rule SL9 and the Native AOT probe pass | JS part G, read met at `159fd811` | Met |
| 4 | The binder pass is gone, and the lowering reads the model | VM: SJL-15.3's merge, and parts B, D and H, read met over both windows | Met |
| 5 | The slice path is rebuilt on the shared model, and the slice corpus is the same but for listed moves | VM part S, **read not met** (answer 63a) | **Open** |
| 6 | Artifacts are byte-identical, or every difference is classified | VM part B, read met over both windows | Met |
| 7 | test262 in both forms meets the rule | VM part A, read met over both windows | Met |
| 8 | Rules N5 to N9, N12, N16 and N19 hold | VM part D, read met over both windows | Met |
| 9 | Every root is published and run in three modes | VM part I, read met over both windows | Met |
| 10 | Broiler.JS's scope analysis and scattered early errors are gone, and its compiler reads no bridged tree | JS part I, read met at `2e1c8ea9` | Met |
| 11 | test262 per path meets the rule, and every correction is listed | JS part A, read met at `2e1c8ea9`: 36 rows from fail to pass, each listed, and none worse | Met |

**Weaker evidence, to be named with the verdicts.** For 10 and 11: the rule's revision that names `2e1c8ea9` was written after the first runs were seen. For 11: the changelog
entry for the corrections of SJL-15.5's commits 1 to 3 and 6 was written after the runs. For 4 and 6 to 9: the readings of windows 1 and 2 the bundle lists as weaker.

**The records.** JSD-0088 and JSD-0089 stand for decision SJL-D-13. Broiler.JS's record closing Modernization's invariant 3 is prepared as a note in its
`docs/roadmap/Modernization.md`, and is to be made final with this reading.

**The rule parts that are no clause.** VM part J, the compile measurement, is read not met (answer 62b). JS part J is not run. Neither holds the gate.

## 2. Clause 5

**What fails.** 72 census lines of `census-test`. That census reads test262's module files under the script goal. The deleted `SliceParser` parsed an `export` there, and the
library refuses it, as the specification does: 148 such files moved from parsed to refused. Every input accepted at both commits keeps its artifact and binding table, and all other lines
are admitted.

**Why it is not admitted yet.** The files were not named in the list written before window 2's runs, and answer 63a did not take a list written afterwards.

| Option | What it means |
|---|---|
| **1. Admit the 72 lines by a list** (recommended) | A dated file names the 148 files and the lines they move, under the class that already describes the mechanism. Clause 5 is then read met on weaker evidence, which the verdict names. No code changes |
| 2. Repair the census | It reads each module file under the module goal, and both commits are run again. The evidence is stronger. It needs a build of the old commit with a changed tool and a new rule file |
| 3. Leave the clause unmet | SJL-15 stays in progress until the owner decides otherwise, and SJL-16 waits |

Option 1 is recommended because the cause is known file by file, the new answer is the specification's, and nothing a program can observe depends on it.

## 3. What is left, in order

1. The owner decides clause 5.
2. The owner runs part J of Broiler.JS's rule on the workstation. The reading of the clauses does not wait for it; the closing of the bundle does.
3. The session writes the reading into both bundles, the milestone and the status ledger, and makes the invariant's record final.
