# Bundle SJL-16-001: the close-out's sweep

**Prepared 2026-12-27, before SJL-16 starts. Nothing here is a verdict.** The milestone is [SJL-16](../../javascript-shared-libraries/milestones/sjl-16-close-out.md), and its clause 1
asks for the sweep. The run that decides the clause is taken at the close-out, at commits named then.

| File | What it is |
|---|---|
| [`sweep.py`](sweep.py) | The sweep: deleted members in both engines, the package allow-list, the shared libraries' `SL` rules |
| [`deletions-broiler-js.tsv`](deletions-broiler-js.tsv) | Broiler.JS's deletion lists, name by name, from the area pages |
| [`preview-2026-12-27.txt`](preview-2026-12-27.txt) | A first run, to find faults early: nothing found |
| [`preview-2026-12-27-control.txt`](preview-2026-12-27-control.txt) | The same with one deleted member planted in each engine: both are reported |

**What the first run said before its list was corrected.** Three names, none a survivor: `DaysInMonth`, which is also the name of Temporal's own getters;
`IsValidNativeFunctionToStringName`, of which SJL-7 replaced one line and not the method; and rule I1's admission probe, a project its test makes and deletes.

**What it does not decide.**
- **Passages without a name of their own**, such as an inline clamp or a copied loop. The list's last comment names them. Each area's bundle holds the search that decided them.
- **SJL-14's and SJL-15's lists in Broiler.JS.** Their bundles' own scripts hold them. SJL-15's was run again on 2026-12-27 on the tree the preview names and found nothing. SJL-14's
  lists hits for a reading and gives no verdict of its own; it was not run again.
- **The component repositories' lists**, Broiler.Regex's and Broiler.Unicode's, which the close-out still has to add.
