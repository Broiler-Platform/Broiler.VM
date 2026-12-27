# SJL-11.6: the exit reading

**Read 2026-12-27, and confirmed by the owner the same day** (answer 240a: "Confirm & open both PRs", to "Do you confirm the exit reading with both recommendations, and should I open the two pull requests?"). The [milestone](sjl-11-regexp.md) holds the clauses.

**All thirteen clauses of SJL-11 read met, clauses 1 and 10 with something a reader should weigh.** The gate itself is not met yet: SJL-11 waits on SJL-7, SJL-7 on SJL-3, and SJL-3's clause 13 is open on a
measurement on the owner's lane ([the sessions](../lane-sessions.md)). Nothing is accepted, since review is deferred.

**Noted 2026-12-27:** the measurement clauses this gate waited for are withdrawn, by the owner's choice under [SJL-D-23](../decisions.md#sjl-d-23). Nothing but review holds it now.

## 1. The clauses

"RX" is Broiler.Regex's bundle `sjl-11-001`, read at its `b288182`; "JS" is Broiler.JS's bundle of that name, read at `0b9d66b4`; "VM" is Broiler.VM's [`sjl-11-001`](../../evidence/sjl-11-001/README.md),
whose after commit is `221e61b6`. RX and JS are quoted as they stand: nothing of theirs was run again.

| # | Clause | Evidence | Reading |
|---|---|---|---|
| 1 | Every requirement of SJL-11.2 is met | RX parts A to E and the reference arms, each read met at `49d7be1f`; part A at its second reading | Met, on weaker evidence |
| 2 | test262's `RegExp` directories run in the component's CI | RX part B, read met. Two jobs of its `ci.yml` run them at the pin, one through the library and one through Broiler.JS | Met |
| 3 | The adversarial corpus shows no silent exhaustion and no shortened match | RX part C, read met with its control; VM part D, read met with both controls | Met |
| 4 | The translator and the validators are gone | JS part E, read met. A search of today's sources finds none of the deleted names, and no use of .NET's regular expressions in the parser or the `RegExp` folder | Met |
| 5 | test262 `RegExp` per path meets the area rule | JS part A, read met at `b2b226cd` | Met |
| 6 | Duplicate named groups still work | JS part A: every such test passes at both commits, in both variants | Met |
| 7 | Every correction is listed | JS's changelog, checked for this reading against the rule's list: every row the list names is there. The 61 files that moved are the ones it names under rows S7, S8 and S11 | Met |
| 8 | Rules `I1` to `I7` hold | [`rules.log`](../../evidence/sjl-11-001/after/rules.log): 393 tests pass at `221e61b6`, rule I3 with the five Native AOT image records placed | Met |
| 9 | N10 and N18 are revised, with witnesses | The same log. N10's baseline lost the matcher's public types and is held in both directions. N18 names the adapter's file, and its witness is still reported | Met |
| 10 | test262 in both forms meets the area rule | VM part A, read met and confirmed by the owner | Met, see below |
| 11 | The fuel twins and the exhaustion verdicts meet the area rule | VM part C, identical; part A's class C2, 18 variants in each form, each passing at ten times the allowances; part D | Met |
| 12 | Every root is published and run in three modes | [`after/publication/`](../../evidence/sjl-11-001/after/publication/identity.txt), at `221e61b6`: five roots under the JIT, trimmed and Native AOT. The Android root is exclusion EX-126 | Met |
| 13 | Compile-time literal refusals are unchanged, or every difference is classified | VM part B, read met: 22 inputs, each classified | Met |

**What to weigh.**
- **Clause 1.** RX's part A read not met first, for want of witnesses. Its second reading rests on a revision written after the first was seen, which its rule calls weaker evidence.
- **Clause 10.** The revision that admits `unicode-braced.js` was written before any run of the rule, but after an unfinished build of the change showed that the file needed it.

## 2. The parts that are no clause

- **VM part E**, this family's speed, reads **not met**: "a slower but bounded matcher", as JSD-0081's decision D19 has it. JSD-0090 records it.
- **JS part B**, Broiler.JS's speed, is not taken. It is a session on the owner's lane.
- **JS part C**, the adversarial corpus in Broiler.JS, reads met on weaker evidence. It is evidence of SJL-11.6 and not of a clause.

## 3. The records

| Record | State |
|---|---|
| The area verdict, with SJL-D-14 | JSD-0081 |
| The cut-over, its correction entry, rule I5's rows, rules N10 and N18 | JSD-0090 and JSC-333 |
| The exclusion for the code that left assurance coverage (decision D28) | EX-137, in [the bundle](../../evidence/sjl-11-001/README.md) |
| The differential cross-check (decision D38) | [`after/differential/report.txt`](../../evidence/sjl-11-001/after/differential/report.txt). It meets no clause |
| Broiler.JS's record, with `Component.md` section 3 closed | The closing note was never written. It is on a branch of Broiler.JS, `claude/sjl-11-6-records` |

## 4. Two points for the owner, each answered with option 1

**241a** (Q-1): no end reading is owed. **242a** (Q-2): no edge.

**Q-1: does Broiler.Regex owe an end reading?** Its rule asks for one "at the commit both engines pin after their cut-overs, if it differs". Both engines pin `0.1.0-preview.6`, packed from `df5cfc2c`, where the
candidate reading was taken at `49d7be1f`. The commits differ and the library's sources do not, as that bundle says, and the owner confirmed the reading at that commit on 2026-11-18.
1. **None is owed** (recommended): there is nothing new to read.
2. Take one at `df5cfc2c`.

**Q-2: does the shared frontend get an edge to Broiler.Regex?** Broiler.JS's decision D65 left it for "after SJL-11.4". Today each engine gives the frontend its own validator over the same library.
1. **No edge** (recommended). The frontend stays free of the package, and an engine that wants another limit can still pass it.
2. Add the edge, and drop both validators. That needs a new version of the frontend.

It blocks nothing.
