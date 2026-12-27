# Bundle SJL-16-001: the close-out's sweep

**Prepared and closed on 2026-12-27.** [The exit reading](../../javascript-shared-libraries/milestones/sjl-16-exit-reading.md) holds the verdicts. The milestone is [SJL-16](../../javascript-shared-libraries/milestones/sjl-16-close-out.md), and its clause 1
asks for the sweep. The run that decides the clause is `sweep-2026-12-27.txt`, at the commits it names.

| File | What it is |
|---|---|
| [`sweep.py`](sweep.py) | The sweep: deleted members in both engines, the package allow-list, the shared libraries' `SL` rules |
| [`deletions-broiler-js.tsv`](deletions-broiler-js.tsv) | Broiler.JS's deletion lists, name by name, from the area pages |
| [`deletions-components.tsv`](deletions-components.tsv) | The same for Broiler.Regex and Broiler.Unicode |
| [`sweep-2026-12-27.txt`](sweep-2026-12-27.txt) | **The deciding run**: nothing found |
| [`sweep-2026-12-27-control.txt`](sweep-2026-12-27-control.txt) | Its negative control: all five planted faults are reported |
| [`preview-2026-12-27.txt`](preview-2026-12-27.txt) | A first run, to find faults early: nothing found |
| [`preview-2026-12-27-control.txt`](preview-2026-12-27-control.txt) | The same with one fault for each engine, each component and the table packages: all five are reported |

**What the first run said before its list was corrected.** Three names, none a survivor: `DaysInMonth`, which is also the name of Temporal's own getters;
`IsValidNativeFunctionToStringName`, of which SJL-7 replaced one line and not the method; and rule I1's admission probe, a project its test makes and deletes.

**What it does not decide.**
- **Passages without a name of their own**, such as an inline clamp or a copied loop. The list's last comment names them. Each area's bundle holds the search that decided them.
- **SJL-14's and SJL-15's lists in Broiler.JS.** Their bundles' own scripts hold them. SJL-15's was run again on 2026-12-27 on the tree the preview names and found nothing. SJL-14's
  lists hits for a reading and gives no verdict of its own; it was not run again.
- **Broiler.Unicode's loose lookups.** SJL-7's list deletes them "once no consumer needs them". Nothing the sweep reads uses them, but the package is public, so whether they go is the owner's
  (the roadmap's decision 12: they stay, and are obsolete). The sweep holds that they are still declared, so that their removal is a decision and not an accident.

**The sweep's reading was corrected on 2026-12-27, before any verdict.** Its first form read only declarations with a modifier, missed nested generic types and arrays of tuples, and took the
wrong name from an expression-bodied member with a generic type, so it could have missed a survivor. It now reads all of these, and its result on the engines is the same.

## The records SJL-16.2 and SJL-16.3 ask for

Read on 2026-12-27, and once more at the close-out that day.

| Record | State |
|---|---|
| Broiler.VM: `docs/compositions.md`, the programme's README, roadmap and area pages, the support table | Say what is there today |
| Broiler.VM: ADR 0014 | Revised on 2026-12-27 for the end state, with the owner's confirmation of decisions SJL-D-17 and SJL-D-18, clause 5 |
| Broiler.VM: the rule register's remarks | N18 and N23 say it. A search of groups I, K, L, N and R for words of a state to come ("not yet", "until SJL", the old matcher's name) finds only I3's, which its own note corrects |
| Broiler.JS: `dependencies.md`, `public-api.md`, the plan pair | Say what is there today, and the pair is in its final state |
| Broiler.JS: the maintenance guide | Written, with the security contact, and linked from all four repositories, clause 4 |
| The reference arms, the test-only copies of the old implementations | Retired from Broiler.JS, Broiler.RegEx and Broiler.Unicode. Broiler.VM held none |
| Broiler.JS: its compliance documents | The dashboard names the library and the data pin behind each shared area |
| Broiler.Unicode: the README and the adapter guide | Name their consumers |
| Broiler.Regex: `docs/roadmap.md` | Closed on 2026-12-27, by [Broiler.RegEx#31](https://github.com/Broiler-Platform/Broiler.RegEx/pull/31) |
