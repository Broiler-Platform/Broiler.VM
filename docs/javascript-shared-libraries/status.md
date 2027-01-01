# The shared JavaScript libraries programme — status ledger

What has happened, milestone by milestone. [The roadmap](roadmap.md) says what is left to do.

**Last updated:** 2026-12-27, the rows of SJL-4 and SJL-16: the close-out. Earlier that day the measurements were left out. The ledger was condensed on 2026-12-18. Until then it opened with a running log of every change.
That log is this file at commit `a6660b14`, and each later change is in git.

**Where things stand:** the work of every milestone is done, and no clause is open. Every row still reads `In progress`, and **nothing is
accepted**, because review is deferred under [`docs/mvp.md`](../mvp.md).

---

## 1. Reading this ledger

- **Each repository's clauses are met only by evidence that repository collected.** A cell marked *observed* reports
  what another repository's records say. It meets nothing here. Broiler.JS's own status file is its
  `docs/roadmap/SharedLibraries.status.md`.
- **"Met" means met on the retained bundle**, not accepted.
- **"Weaker evidence"** means the comparison rule was revised after its runs were seen. The bundle keeps both readings.
- **No figure appears here.** A row links the bundle.

| State | Meaning |
|---|---|
| `Not started` | No code, record or bundle of the milestone exists in any repository |
| `In progress` | Something exists, and at least one clause is unmet or not accepted |
| `Blocked` | A named clause waits on a decision |
| `Refused` | The area failed the extraction gate, with a record |
| `Accepted` | Owners and a reviewer confirmed every clause. Not reachable while review is deferred |

Raw run output was pruned from the bundles on 2026-12-18. [The evidence index](../evidence/README.md) says what was
kept and how to get the rest back.

---

## 2. Current milestone status

In delivery order.

| Milestone | State | Clauses | Records | Evidence |
|---|---|---|---|---|
| SJL-0, records and baselines | `In progress` | All met | [ADR 0014](../adr/0014-shared-javascript-libraries.md), [JSD-0063](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md) | [`sjl-0-001`](../evidence/sjl-0-001/README.md) |
| SJL-1, conformance vectors | `In progress` | All met; clauses 5 and 6 on weaker evidence | | [`sjl-1-001`](../evidence/sjl-1-001/README.md) |
| SJL-2, the admission path | `In progress` | All met | [JSD-0064](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0064-the-package-baseline-admits-shared-dependencies.md) | [`sjl-2-001`](../evidence/sjl-2-001/README.md) |
| SJL-3, number conversion | `In progress` | **All met but clause 13, which is withdrawn** (2026-12-27, SJL-D-23). It was never met: part C read not met twice, and the third measurement is not taken. Clause 7 met (observed) | [JSD-0065](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0065-number-conversion-moves-to-the-shared-algorithms-library.md), [JSD-0066](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0066-the-profile-on-the-shared-number-conversions.md) | [`sjl-3-001`](../evidence/sjl-3-001/README.md) |
| SJL-12, the frontend contract | `In progress` | All met | [JSD-0080](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0080-the-shared-frontend-contract-and-the-in-place-preparation.md) | [`sjl-12-001`](../evidence/sjl-12-001/README.md) |
| SJL-4, numerics | `In progress` | **All met but clause 9, which is withdrawn** (2026-12-27, SJL-D-23). It was not met, on one test262 variant that exhausts an allowance at both commits. Clause 5 on weaker evidence (observed) | [JSD-0067](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0067-numerics-move-to-the-shared-algorithms-library.md) to [JSD-0069](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0069-the-profile-on-the-shared-numerics.md) | [`sjl-4-001`](../evidence/sjl-4-001/README.md) |
| SJL-5, text | `In progress` | All met | [JSD-0070](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0070-text-algorithms-move-to-the-shared-algorithms-library.md), [JSD-0071](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0071-the-profile-on-the-shared-text-algorithms.md) | [`sjl-5-001`](../evidence/sjl-5-001/README.md) |
| SJL-6, Date | `In progress` | All met | [JSD-0072](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0072-date-algorithms-move-to-the-shared-algorithms-library.md), [JSD-0073](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0073-the-profile-on-the-shared-date-algorithms.md) | [`sjl-6-001`](../evidence/sjl-6-001/README.md) |
| SJL-7, Unicode | `In progress` | All met; part C on weaker evidence. Broiler.JS's part B, a measurement, is void and not taken again | [JSD-0074](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0074-unicode-moves-to-broiler-unicode-under-the-owner-conditions.md), [JSD-0075](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0075-the-profile-on-broiler-unicode.md) | [`sjl-7-001`](../evidence/sjl-7-001/README.md) |
| SJL-8, time zones and calendars | `In progress` | All met | [JSD-0076](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0076-time-zone-and-calendar-data-move-to-the-data-home.md), [JSD-0077](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0077-the-profile-on-the-shared-time-zones-and-calendars.md) | [`sjl-8-001`](../evidence/sjl-8-001/README.md) |
| SJL-10, Temporal | `In progress` | All met | [JSD-0078](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0078-the-temporal-core-moves-to-the-shared-algorithms-library.md), [JSD-0079](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0079-the-profile-on-the-shared-temporal-core.md) | [`sjl-10-001`](../evidence/sjl-10-001/README.md) |
| SJL-9, locale data and Intl | `In progress` | All read met, some on weaker evidence | [JSD-0082](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0082-locale-data-and-the-intl-algorithms-move-to-the-shared-libraries.md), [JSD-0085](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0085-the-profile-on-the-shared-intl-library.md) | [`sjl-9-001`](../evidence/sjl-9-001/README.md) |
| SJL-17, collation | `In progress` | All read met | [JSD-0084](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0084-collation-moves-to-the-shared-intl-library.md), [JSD-0086](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0086-the-profile-collates-with-the-shared-intl-library.md) | [`sjl-17-001`](../evidence/sjl-17-001/README.md) |
| SJL-11, regular expressions | `In progress` | **All read met** (2026-12-27, confirmed by the owner), clause 1 on weaker evidence: [the exit reading](milestones/sjl-11-6-exit-reading.md). Both cut-overs are merged, `b2b226cd` and `221e61b6`. No clause: this family's part E, **not met**, and Broiler.JS's part B, dropped | [JSD-0081](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0081-regular-expressions-move-to-broiler-regex-under-its-owner-conditions.md) | [`sjl-11-001`](../evidence/sjl-11-001/README.md) |
| SJL-13, the shared syntax library | `In progress` | All read met, some on weaker evidence | [JSD-0083](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0083-the-shared-syntax-library-and-the-wide-path.md), [JSD-0087](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0087-the-wide-path-parses-with-the-shared-syntax-library.md) | [`sjl-13-001`](../evidence/sjl-13-001/README.md), [`sjl-13-002`](../evidence/sjl-13-002/README.md) |
| SJL-14, Broiler.JS's syntax | `In progress` | **1 to 5 read met** (2026-12-27, confirmed by the owner), 2 and 3 on weaker evidence: [the exit reading](milestones/sjl-14-6-exit-reading.md). **Clause 6 is withdrawn** (2026-12-27, SJL-D-23): part I, the parse measurement, was never taken. The cut-over is merged as `83a9bd82`. Part C is read not met and is no clause (observed) | JSD-0083 covers it | Broiler.JS's `sjl-14-001` |
| SJL-15, static semantics | `In progress` | **All read met** (2026-12-24, confirmed by the owner), clause 5 and others on weaker evidence: [the exit reading](milestones/sjl-15-6-exit-reading.md). Here, SJL-15.3 and SJL-15.4 are merged and parts A to I are met, and part S on weaker evidence since 2026-12-24; **part J is not met**. In Broiler.JS, the model is done and SJL-15.5 is done, commits 1 to 11 (the last by Broiler-Platform/Broiler.JS#1239, observed); its rule's parts A, C, D, E, H and I read met at `2e1c8ea9`, and part J, a measurement, is dropped. | [JSD-0088](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md), [JSD-0089](../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0089-the-slice-path-is-rebuilt-on-the-shared-tree-and-model.md) | [`sjl-15-001`](../evidence/sjl-15-001/README.md) |
| SJL-16, close-out | `In progress` | **All read met** (2026-12-27, confirmed by the owner): [the exit reading](milestones/sjl-16-exit-reading.md) | | [`sjl-16-001`](../evidence/sjl-16-001/README.md) |

**What this family ships today:** the shared libraries at `0.1.0-preview.16`, Broiler.Unicode at `0.1.0-preview.6`, and
the vectors pin at corpus revision 51, less revision 50's Intl vectors. *(2027-01-01: `Broiler.ECMAScript.Algorithms` is at `0.1.0-preview.17.1`, which is
not published ([`eng/packages`](../../eng/packages/README.md)); the vectors pin was at revision 49.)*

**What excludes the Android root:** EX-126. "Every root published and run in three modes" is met for every root but
that one.

---

## 3. Decision points

All twenty-five were taken on 2026-10-11, and each has its record. [decisions.md](decisions.md#summary) lists them with
the choice, the holder and the record.

One is live. [SJL-D-23](decisions.md#sjl-d-23)'s **trigger (b)** fires when SJL-3's clause 13, SJL-4's clause 9 and
SJL-14's clause 6 are the only unmet clauses of SJL-3 to SJL-15 and SJL-17. The choice then is between waiting and a
gate revision, and it is the owner's.

---

## 4. Update rules

1. **Same change.** The change that lands, blocks, refuses or narrows a milestone's claim updates its row here and
   [the roadmap](roadmap.md#4-what-is-left). Replace the row's text. Git keeps the old text, so do not quote it here and
   do not append a log.
2. **Link the bundle** and say what it showed, failures and exclusions included. Do not copy a gate into a row.
3. **No transitive completion.** One repository's clauses do not meet the other's. One area, mode or engine meets no
   other.
4. **`In progress` once anything exists.** A clause that waits on a decision is `Blocked`, and the row names it.
5. **Gate changes.** Record a revised clause in the milestone file with its date, the owner's choice and the text it
   replaced, and read the existing evidence again.
6. **Separate ledgers.** Never advance another ledger's row from here.
7. **`Accepted` needs review**, by the owners and a reviewer, with the date and the bundles in the row. Human review
   gates a release, not a development step.
8. **No figures.**
9. **Refusals.** The row names the failed condition, what would reopen it, and where the pointers in the code are.
10. **The pilot stops nothing.** The milestones after SJL-3 wait only on the milestones they name (SJL-D-23).
