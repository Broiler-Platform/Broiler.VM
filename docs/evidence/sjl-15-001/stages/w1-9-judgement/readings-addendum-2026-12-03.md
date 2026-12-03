# W1-9: readings found after a part's data was seen (addendum to readings.md, which is left as hashed)

Written 2026-12-03 from 08:28Z, after the parts' retained outputs below were read, and before any verdict was written
in the README. Each says whether it can move a verdict; one that could would be [O] and would stop that part. None does.

1. **Part G, the twins' artifacts (data, no reading taken).** The judged runs record each twin's verdict at each
   ceiling and its answer (`base/fuel-parity.log`, `after/fuel-parity.log`, `*/twins/attempts.log`), and no twin's
   artifact hash. So the clause "a twin whose artifact moves by part B's class P is listed" has nothing in the judged
   runs to list from; the rehearsal (scratch, no run of the rule) compared the twins' artifacts and found none moving
   (`rehearsal/compare/twins-artifacts.diff`, empty). Part G's MET line reads verdicts and answers alone, and every
   twin gives the base's at each ceiling tried, so the verdict does not turn on it. Recorded as a limit of the runs, for
   the owner; not taken: listing twins from the rehearsal as if judged.
2. **Part B, 17 lines whose unit decode shows operands alone (readings.md B3, applied).** Inputs T029213 and J000698,
   listed by row under class P by the revision of 2026-11-30c (answer 30: "a function no longer treated as direct-eval
   contaminated where its mark came from a direct-eval candidate inside a nested arrow"), move only in the nested arrow's
   `ResolveName` operand, from `02.01.00` to `01.01.00`. `JsOpcode.cs` (at 7661ae1e) documents the `u8` half as "a SEARCH
   BOUND ... the number of records between the reference and the binding it resolved to": the arrow's search no longer
   asks the outer function's record, which is the kind the row names. Examined by hand as B3 says, and explained; the
   operand-level dump is retained (`after/judgement/partb/dump.txt.gz`, `decode-check.txt`). Not taken: reading these
   lines as unexplained ([O]), which the documented operand contradicts.
3. **The I7 identity record beside part I's closures (no part verdict; the local checks).** Rule I7's test reads the
   identity record beside each folder of `closure-*.txt` files; W1-7R's part I wrote one per root under
   `i7-<root>/`, so `after/publication/closures/` (and the first takings' copy) would hold closures with no record
   beside them. W1-9 adds `admitted-packages.json` there, written by the tree's own `eng/admitted_packages.py` over the
   union of the packages the per-root records name, each entry equal field for field to the run's per-root entry
   (`logs/i7-union.txt`); nothing the run wrote is changed. Not taken: leaving it out, under which the architecture tests
   at the evidence head would fail I7 over records the run did write.
4. **Part B, the listing's form.** The listing (`after/judgement/partb/listing.tsv.gz`) gives every line its class,
   row, facts (row, direction, why, place) and decode; class P's place is the facts' `line:column` and `fn`/`arrow`.
   The P inputs' test262 verdicts: none of part A's changed variants is a class P input (T052183, T052247, T000038,
   T024305, T052182, T052846 move in no class of part B; T000754, T053164, T053366 are row AB1's, in part A's ED).
