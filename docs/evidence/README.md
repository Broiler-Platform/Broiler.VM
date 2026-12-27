# Evidence bundles

One folder per bundle. Each `README.md` says what the bundle shows, what it leaves out and what it does not claim.

## The `sjl-*` bundles are pruned

They hold the shared JavaScript libraries programme's evidence, whose state is in
[its ledger](../javascript-shared-libraries/status.md). On 2026-12-18 their raw run output was taken out of the tree:
logs, shard reports, per-run dumps, first takings and stage scratch. **All of it is in git at commit `a6660b14`.**

| Kept | Why |
|---|---|
| Every bundle's `README.md`, rule files, correspondence and `manifest.json` | They are the records |
| `sjl-13-001/inputs/`, `sjl-12-001/corpus/`, `sjl-13-001/corpus/` | CI, the corpus tools and the diagnostic mapping read them |
| `closures/` of `sjl-7-001`, `sjl-9-001` and `sjl-13-001` | `docs/compositions.md` declares each root's closure from them, under rules K2 to K4 and I7 |
| `sjl-3-001/`'s collector, `transcript/`, `revision-check/` and `measurement-revised/` | SJL-3's third measurement is still to be taken |
| `sjl-11-001/inputs/` | The rule of SJL-11 names them |
| `sjl-15-001/`'s judgement readings | SJL-15's exit reading, taken 2026-12-24, rests on them |

To read one pruned file, or to put a whole bundle back beside what is kept:

```sh
git show a6660b14:docs/evidence/sjl-8-001/after/identity.txt
git restore --source=a6660b14 -- docs/evidence/sjl-8-001
```

**In a pruned bundle:**

- **The README still describes the bundle as it was collected.** Where it names a file that is no longer here, the name
  is plain text and not a link.
- **`manifest.json` and any hash list are unchanged.** They list the files at `a6660b14`, so a restored file can be checked
  against them.
- **Rule files are byte for byte as they were filed**, because a run records the rule's hash. Their links to pruned
  files are dead.

**When a new bundle is judged,** keep the same set and prune the rest in the change that records the reading.
