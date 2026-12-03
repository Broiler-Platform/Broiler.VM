# W1-8b predeclared readings (brief-w1-14-part-a-reruns.md, sha256 e0818ffc526fd3337d33daca6d080f52f6b83add70325063b44dcacc34307315)

Written before the first gated run of this stage and hashed into `predeclared.sha256`. Nothing below is read differently
after the runs. A reading these words leave open after the runs goes to the owner with its alternatives. No verdict, no
class, no "admitted": W1-9 judges. Base answers: `notes-a/base/state.txt` (2026-12-03T07:26:49Z).

## 0. The rows (from `ev/hosted-import/compare/same-form-bytecode.txt` and `same-form-native.txt`)

`notes-a/scripts/rows.tsv` lists them with ids:
- (c'), bytecode: c1 `test/staging/sm/Date/dst-offset-caching-5-of-8.js [strict]` (hosted Exhausted/WallClock -> Exhausted/Fuel).
- (c'), native (`--exempt-guest-loads` pair): c2 `test/annexB/built-ins/RegExp/RegExp-leading-escape-BMP.js [strict]`
  (NestedLoadFanOut -> WallClock); c3, c4 `test/built-ins/decodeURI/S15.1.3.1_A2.5_T1.js` [sloppy], [strict] (Fuel ->
  WallClock); c5, c6 `test/staging/sm/Date/dst-offset-caching-4-of-8.js` [sloppy], [strict] (Fuel -> WallClock); c7
  `test/staging/sm/TypedArray/sort_large_countingsort.js [strict]` (Fuel -> WallClock).
- Unclassified, the same 5 in both pairs: u1 `test/annexB/language/function-code/block-decl-func-skip-arguments.js
  [sloppy]` (Passed -> Failed, "an uncaught Test262Error"); u2, u3 `test/staging/sm/Function/invalid-parameter-list.js`
  [sloppy], [strict] (Failed -> Passed); u4 `test/staging/sm/lexical-environment/block-scoped-functions-annex-b-arguments.js
  [sloppy]` (Failed -> Passed); u5 `test/staging/sm/regress/regress-602621.js [sloppy]` (Failed -> Passed).

## 1. "Run again alone at both commits ... one process of the conformance root over the row's path under the part's manifest, form and allowances" (sjl-13-001 rule :156, by R0 :130)

The command line, one process per row and variant per commit (`notes-a/scripts/a-run.sh`, `proc`), from the tree's root:

    <tree>/src/compositions/Broiler.VM.Composition.JavaScript.Conformance/bin/Release/net10.0/Broiler.VM.Composition.JavaScript.Conformance \
      --test262 /home/user/w1-a-build/suite/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e \
      --manifest broiler.javascript.wide --test <row's path> --expect <tree>/src/tests/conformance/pins/test262.pin \
      --report <part-a-local/<side>/reports/<id>-<form>.report> --fuel 100000000 --wall 5000 --form <bytecode|native>

- **The precedent's command.** sjl-12-001's `after/after-commit/scripts/s6-rerun.sh` (`one()`: the apphost, `--test262
  $SUITE --manifest broiler.javascript.wide --expect <pin> --report ... --fuel $FUEL --wall $wall --form $form --test
  $path`) and sjl-13-001's re-runs with the retained pin (`after/parta-rerun-pinned/`, `--expect` against the commit's
  pin). The apphost is what the hosted shards run (`eng/run-test262.py:114`, `:329`, `BINARY_NAME`); alternative not
  taken: `dotnet <dll>` (sjl-13-001's `kindF-gated`), the same assembly.
- **Path and variant.** The conformance root selects by path only: `--test <relative>` (`Test262Command.cs:341`,
  `Collect`); it has no variant option at either commit, so every process runs both variants of its path. **The row is
  read from its own variant's `result|` row** in that process's report (`result|path|variant|verdict|family|dimension|
  kind|features|detail`). Per the brief, one process per row and variant: a path holding two rows of one form (c3/c4,
  c5/c6, and u2/u3 in each form) is run once per row, each process read only for its row's variant; the other variant's
  line is retained and not read. Alternative not taken: one process per path read for both rows (s6-rerun.sh: "a path
  that holds two (c') rows (its sloppy and strict variants) is one process, which runs both").
- **Manifest** `broiler.javascript.wide` (the hosted reports' header: "manifest broiler.javascript.wide; harness loaded").
- **Form.** (c') rows in their pair's form only (c1 bytecode; c2-c7 native); unclassified rows in both forms. No
  `--backend`: the harness's default for the host, as the hosted dispatch passes none (`eng/test262-evidence.py:168`,
  `backend=None`); the report's `form|` line records the backend (hosted: "form native (x86-64-sysv)").
- **Allowances** fuel 100000000 and wall 5000 ms, as the hosted runs had them: `run.txt` "allowance: fuel=100000000
  wallClockMs=5000"; the reports' headers as the comparison prints them, "fuel 100000000; wall 5000 ms"; per shard
  "allowance fuel=100000000 wallClockMs=5000 per variant".
- **Suite.** Extracted (lib.sh `suite_extract`) from the tree's own `src/tests/conformance/pins/test262-ccaac100...tar.gz`
  after its sha256 equals `test262.pin`'s `archive-sha256`, and checked by each process through `--expect` against the
  commit's pin (blob `f8678de1` at both commits); each process's stdout must name the content digest `46d54f57...`.
  No `--digest-cache` (the hosted shards' cache is a cache key, "not evidence", `run-test262.py:226-228`).
- **Number of re-runs: one per row per commit** (the rule: "run again alone at both commits"; s6-rerun.sh). Alternative
  not taken: three per commit, as sjl-13-001's task 7.2 took (README: "three one-process runs at each commit").
- **Builds.** The conformance root only, `dotnet build src/compositions/Broiler.VM.Composition.JavaScript.Conformance/
  Broiler.VM.Composition.JavaScript.Conformance.csproj -c Release --disable-build-servers -nologo` (the hosted build is
  `dotnet build "$CONFORMANCE_PROJECT" -c Release`, test262-evidence.yml:161, :228), in a clean `git archive` of the whole
  commit, `docs/` included (PR-5; lib.sh `archive`), at `/home/user/w1-a-build/tree`, one tree at a time, deleted at the
  end of its locked run. A build that fails is built once more in the same tree (lib.sh `step`, answer 35c), both kept.
- **Locked runs.** Each commit's archive, suite, build and every process are one `run.sh` invocation (PR-31) wrapping
  `wrapa.sh` (script hashes checked, else exit 7; disk sampler) and `a-run.sh <side> c`: the base first, then the after.
  Nothing by hand inside a lock. Outside a lock, while one runs: only read-only polling of that run's own status, exit
  and DONE files (recorded in notes).

## 2. Binaries

Each build's conformance binaries list (every file under `bin/Release/net10.0`, path-sorted `sha256sum`, lib.sh
`common_head`'s format) is compared, file by file, with the judged run's at the same commit: `ev/base/binaries-Conformance.sha256`
(W1-6R) and `ev/after/binaries-Conformance.sha256` (W1-7R). Those were whole-solution builds at `/home/user/w1-{base,
after}-build/tree`; files that embed the build path are expected to differ. Reported as data (`binaries-compared.txt`:
each file equal or DIFFERS); no reading is taken on it. An (e) run's build is also compared with the same commit's
first-run list.

## 3. "A (c') row whose re-runs agree" (sjl-13-001 rule :156)

For each (c') row: the base re-run's verdict (field 4 of its variant's `result|` row) and, when Exhausted, its
exhausted dimension (field 6), against the after re-run's (`a-table.py cprime`, as sjl-12-001's `rerun_table.py`'s
`verdicts()` reads a report). The two **re-runs** are compared with each other; the hosted verdicts are not part of the
comparison. "Same" means both rows present and equal in verdict and dimension; otherwise "NO". How sjl-13-001 read it
(README, part A, C4): "Task 7.2's re-runs with the retained pin (`after/parta-rerun-pinned/`, three one-process runs at
each commit) agree for fifteen of them, which (c') admits. **Four native rows' re-runs differ** (`dst-offset-caching-1-of-8`,
`-3-of-8`, `-5-of-8` and `-7-of-8`, each sloppy)"; its tables show rows whose six re-runs all gave Exhausted/WallClock
(e.g. 7-of-8 [strict], native) among the fifteen that agree, and rows whose re-runs mixed Fuel and WallClock among the
four that differ. This stage reports each row's two re-run verdicts and "same"/"NO"; it does not say "admitted".

## 4. (e) (sjl-13-001 rule :157)

A (c') row is owed (e) if and only if item 3 gives "NO" for it (including a row absent at either commit after the 35c
rerun). Then, in a further locked run per commit (`a-run.sh <side> e`, base first, then after; each archives and builds
again from a clean archive, its binaries compared with the first run's), each owed row is run alone once more, the same
command as item 1 with `--wall 50000` (ten times the part's 5000 ms) and `--fuel 100000000` unchanged, in its form; both
runs retained. `a-table.py race` reports both verdicts and dimensions, whether they are the same, whether either is on
the wall clock, and each run's kind and detail. The harness names no "internal defect" verdict (`Test262Run.cs:12`:
Passed, Failed, Unsupported, Exhausted, Skipped); whether any (e) result is one is not read here (W1-9's, or the
owner's if the words leave it open). No (e) run is taken if no row is owed.

## 5. The unclassified rows

Each row is run at both commits in bytecode and in native (item 1's command, wall 5000 ms). Captured per row, form and
commit: the verdict, the failure kind (field 7) and the detail (field 9) of its variant's `result|` row, which is the
first diagnostic or the uncaught error's message the report gives (hosted, e.g. "uncaught Error: Expected a SyntaxError
to be thrown but no exception was thrown at all"), and the process's stdout. `a-table.py unclassified` tabulates them.
This is **data for W1-9's C1 listing**, read there against R0 part A's C1 rows LB1 (H20), MR2 (H19), the dynamic
function's goals (sjl-13-001's P26 and D61, H18) and (T) PN1, against part A's class ED (row AB1, revision 2026-11-23),
and against the after diff's own record (JSD-0088, the correspondence and the after commit's records). **No verdict and
no class.** After every run has ended, outside any lock: `git diff 61a9c37f 7661ae1e` (read-only, in /home/user/vm-w1's
object store) is searched for the change that moves each row, quoted with file and line and the record row (if any)
that names it; for the Passed -> Failed row (u1), the test's assertion is quoted with what the engine gives at each commit.

## 6. A failed run (answer 35c) and a wrong check (answer 38a)

- **Build:** `dotnet build` exit other than 0. Rebuilt once in the same tree; both logs kept; `failures.txt`; owner item.
- **Process:** exit code other than 0 or 1, or no report file, or no `result|` row for the row's path and variant, or
  no stdout line naming the pin's content digest `46d54f57ae3a4803c6ebc5f4625dd4b417254ed65058836732f182801e1cfe93`.
  It is run once more on the same binaries (`<label>-rerun`), both kept, both listed in `rows.tsv` and `failures.txt`,
  and reported as an owner item. **Exit 1 with the row present is the process's answer, not a failure**: the root's
  `ExitCodes.Failed` is "Cases failed, or the run was misconfigured. The measurement is readable."
  (`Conformance/Vocabulary.cs:134-135`), and a narrowed run whose variants all exhaust reports `CONFIGURATION
  NoExecutedTests` (sjl-12-001's re-run logs) and exits 1, as a failing test does. Alternative not taken: any nonzero
  exit a failure. 
- A wrong check in this stage's own scripts is not a failed run (answer 38a): it is recorded with the lines that show
  what the run did.

## 7. Disk and machine

- Before each archive and build: at least 8192 MiB plus the tree's blob size (1171 MiB base, 1172 after; lib.sh's
  `archive` floor) free, and 8192 MiB after the archive; else the run stops (exit 3), nothing changed. `df -h /` stays
  above 6G.
- During each locked run: `df -m /` every 5 s (wrapa.sh); each run's lowest point is the minimum of its samples and its
  `steps.tsv` free-after values, recorded in notes.
- Machine (PR-3): run.sh's machine record before and after each run (nproc, SDK, OS, load, matching processes) and
  `machine.sh`; expected 4, 10.0.404, Ubuntu 24.04.5 LTS. Any other value is reported, not read.

## 8. Outputs and the untouched

Retained: `ev/part-a-local/{base,after}[ -e]/` (archive.txt, disk.txt, steps.tsv, status.txt, commands.log, rows.tsv,
binaries lists and comparison, build logs, reports gzipped, logs, hashes.txt), and the tables
`ev/part-a-local/{cprime-reruns,e-owed,race,unclassified}.tsv`. Notes, gate logs and scripts: `ev/notes-a/`. No commit,
no branch change, no push, no PR, no dispatch. At the end, `notes-a/scripts/state-a.sh` is run again and every earlier
hash list (ev/base, ev/after, ev/base-first, ev/after-first, ev/notes*, ev/controls, ev/hosted-import) is checked; the
two lists in `notes-c/verify-c/out/{b,k1}/hashes.txt` already name six files the W1-8 verifier removed (its
`removed.txt`, 07:16:34Z), as the base answers show; they are compared as they stand.
