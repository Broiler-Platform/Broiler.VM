# SJL-16: the exit reading, and the programme's

**Read 2026-12-27, and confirmed by the owner the same day** (answer 247a: "Confirm the final reading", after being asked to look it over). The close-out itself was asked for by answer 246a, "Do all of it", to "Should I open and merge
the four pull requests, withdraw clause 9, confirm those two decisions as they stand, and finish the close-out?".

**All five clauses of SJL-16 read met.** The [milestone](sjl-16-close-out.md) holds the clauses. **Nothing is accepted**: review is deferred under [`docs/mvp.md`](../../mvp.md), and no independent person has read any of this.

## 1. The clauses

| # | Clause | Evidence | Reading |
|---|---|---|---|
| 1 | The sweep is retained and finds nothing | [`sweep-2026-12-27.txt`](../../evidence/sjl-16-001/sweep-2026-12-27.txt), at the four commits it names; [its control](../../evidence/sjl-16-001/sweep-2026-12-27-control.txt) reports all five planted faults | Met |
| 2 | Every record of SJL-16.2 is revised, its superseded text quoted | [ADR 0014](../../adr/0014-shared-javascript-libraries.md)'s revision of 2026-12-27; JSC-335 to JSC-337; Broiler.JS's plan pair in its final state; [the list](../../evidence/sjl-16-001/README.md) | Met. Rewritten rows of the roadmap and the ledger are quoted by git, as their own rules say |
| 3 | The support documents name their sources | The profile's [`support.md`](../../../src/Broiler.VM.Profile.JavaScript/docs/support.md), a draft; Broiler.JS's compliance dashboard | Met |
| 4 | The maintenance model is filed and linked from every repository | Broiler.JS's `Broiler.ECMAScript/docs/maintenance.md`, linked from the four READMEs | Met |
| 5 | SJL-D-17 and SJL-D-18 are confirmed or reopened | Confirmed by the owner, answer 246a | Met |

The sweep reads names. **Passages without a name of their own**, such as a copied loop, are held by the searches in each area's bundle, not by it.

## 2. What the programme ends with

- **Every area is shared, and none was refused.** Both engines run one implementation of number conversion, numerics, text, Date, time zones and calendars, Temporal, Unicode, Intl, collation, regular expressions, the source
  front end and the static semantics, and the code it replaced is deleted.
- **Three clauses were withdrawn by the owner and never met:** SJL-3's 13 and SJL-14's 6, which were measurements, and SJL-4's 9, a test262 comparison unmet on one variant ([SJL-D-23](../decisions.md#sjl-d-23)).
  So the programme claims nothing about speed.
- **Several clauses are met on weaker evidence**, where a rule was revised after its runs were seen. [The ledger](../status.md) names the milestones, and each bundle keeps both readings.
- **The reference arms are retired.** They are in git at Broiler.JS `0f149d8d`, Broiler.RegEx `606751db` and Broiler.Unicode `9d07c847`.

## 3. What is left

1. **Independent review**, which every milestone's acceptance waits for.
2. **For the owner:** to switch on private vulnerability reporting in the four repositories, which each `SECURITY.md` relies on. It was off when this was read. And to delete the scratch branch `sjl-11-2-control-b` in Broiler.RegEx.
