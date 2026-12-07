# W2-8b predeclared readings (brief-w2-8b.md, sha256 c6e94bb18899049c4acff73bfda5ecb43a4d54a1c142aadfd6f17d643e35f487)

Written before anything of this stage was downloaded, imported, compared or run behind the gate, and hashed into
`predeclared.sha256` (the hash alone on its line). Nothing below is read differently after the downloads, the comparisons
or the runs; a reading these words leave open afterwards goes to the owner with its alternatives (the lesson of answers
38b-38d). No verdict, no class, no "admitted": W2-9 judges. Base answers: `notes-a/base/state.txt` (2026-12-07T20:27:10Z).
Labels: **[S]** a session reading with the alternative not taken; **[O]** the owner's.

Sources read for it: CR (`common-rules-1118.md`, sha256 323b7b85...), plan W2-5 and W2-8/W2-8b, PR-W2-13l, PR-W2-15,
PR-W2-16, PR-W2-30, PR-3 to PR-6, PR-31; R0 (`decision-rule-area.md`, blob 2ddc5203 at 2e41affb, 4e86bdb4, 3f50a08d) part
A; R23 (revision 2026-11-23) class ED; sjl-13-001's part A (C4 (a), (b), (c'), (e), "How it is read", the local-machine
header line :91-93); window 1's W1-8 Part 2 brief, `im.sh`, W1-8b's brief, predeclared file (blob 175a8d62 at 82990052),
`a-run.sh`, report; window 1's README part A record and readings A1-A4; W2-7's brief and report; W2-8's report;
`drafts/w2-9-skeleton/layout.md` (sha256 bc11ee20...) and `import-hosted-draft.py` (sha256 0bf8008f...).

## 0. What part A asks at window 2 (quoted; no reading taken on it here)

R0 part A: "comparison: per variant, joined on path and variant, the verdict and any exhausted dimension, through
eng/compare-test262-forms.py --same-form, once for the bytecode pair and once for the native pair with
--exempt-guest-loads over the extracted suite"; "C4 harness and environment - bundle sjl-13-001's part A's classes (a),
(b), (c') and (e), with their re-runs on the local machine"; "no C1 at window 2: the conformance root compiles nothing
through the slice path"; "no C2, no C3 and no C5". R23: class ED "like C1, admits nothing at window 2". So at window 2
part A admits only C4; this stage lists rows and takes data, and any row the comparison leaves outside C4 is stopped as
**[O]** (plan W2-8b: "[O] on ... any part A row outside C4: stop and put the options").

## 1. The import (Part 1)

- **The artifact imported: `test262-evidence` alone, as window 1 did [S].** sjl-13-001's part A configuration says
  "each dispatch's artifact test262-evidence is imported into the bundle unchanged, with the digest of the zip as
  downloaded"; the workflow's header says it retains "in the artifact `test262-evidence` ... every shard's transcript;
  the digest of every assembly ... on every runner and on the merging job ... each runner's configuration ... and
  `run.txt`", and the merging job builds it from the eight `slice-*` artifacts (`pattern: slice-*`), which are the
  runners' intermediate outputs with a 14-day retention. *Not taken:* importing the eight `slice-*` artifacts too (each
  run has eight, expiring 2026-12-21): the rule names one artifact, and their content is carried in `test262-evidence`.
  Their REST records stay in `hosted-dl/<side>/artifacts.json` as downloaded.
- **Downloads** by `scripts/dl.sh <side>`, base first, each into a new empty `ev/hosted-dl/<side>/`: `run.json`,
  `artifacts.json`, `artifact.json` (the `test262-evidence` record) and the zip, each `gh api` output saved unchanged;
  network errors retried after 2, 4, 8 and 16 s; the download time is the zip's completion time (`downloaded-at.txt`).
  The artifact ids are the brief's (base 16056022438, after 16062925835), confirmed by `artifacts.json` as the run's one
  `test262-evidence` artifact.
- **The import** by `scripts/import-hosted.py` (fixed from the draft; its changes are in its header; self-tested
  2026-12-07T20:30:56Z with every case `ok`, lock files on `/dev/shm`'s tmpfs; its first self-test at 20:30:34Z failed on
  the draft's member-type check and is kept as `selftest-1.*`), with the brief's command line, `--tested-commit`
  2e41affb... for base and 4e86bdb4... for after, `--dispatch-commit` 4e86bdb4... for both, into
  `ev/hosted-import/w2/<side>/hosted/`. It refuses before any write on: the gate lock held; the artifact record (id,
  name, not expired, its run's id and head_sha, digest `sha256:<64 hex>`); the run record (id, workflow path, event
  `workflow_dispatch`, head_sha 4e86bdb4..., completed); the zip's SHA-256 not equal to GitHub's digest or its size not
  `size_in_bytes`; an unsafe member; `run.txt` without exactly one each of `repository: Broiler-Platform/Broiler.VM`,
  `workflow run: .../actions/runs/<run> (attempt N)`, `dispatched ref: refs/heads/main at 4e86bdb4...`, `tested commit:
  <the side's commit>`, `tested tree: clean`, `inputs: {...}` whose `commit` is the tested commit and whose `forms` is
  `both`. The `tested commit:` line itself is required; the dispatched-ref line never stands for it. Exit 8 (the lock
  held after extraction) is a stop and an owner item; the folder is kept.
- **The REST `digest` field's form.** GitHub's artifact record gives `digest: "sha256:<64 hex>"`; window 1's
  `imported.txt` (blob f8f340d7) records the zip's bare hex digest with the brief's value ("zip sha256 X (brief: X;
  equal)"). The import compares the zip's bare hex SHA-256 with the hex after `sha256:` and records both forms.
- **`imported.txt`'s form: per side [S]** (layout.md 3.1): one `imported.txt` in each `<side>/hosted/`, naming only that
  folder's files, so each folder verifies alone where it lies after W2-9's move; it opens with window 1's field lines
  (`# <side>`, `source run id ... artifact id ... artifact test262-evidence`, `zip sha256 ... equal), N bytes`,
  `run.json sha256`, `imported ...; extracted into ... (new empty directory), N files`) and window 1's section
  `## files (path below extracted/, sha256)`, then window 2's further fields and a whole-folder list (sha256, size,
  path). *Not taken:* window 1's combined three-copy form (one `imported.txt` over both sides and the comparisons, copied
  into `base/hosted/`, `after/hosted/` and `after/parta-comparisons/`): the README of window 1 cites `imported.txt` only
  as where the images are recorded (:1612), and no sentence cites the third copy, so nothing needs that form; the
  per-side form keeps each folder checkable alone.
- **The hosted machines (PR-4)**: `compare/pr4.txt`, quoted lines from `run.json`, `run.txt` (`merging job:`),
  `wide-<form>.runners.txt` (image, machine, sdk per runner, with the distinct images and SDKs), the build log and
  `test262-binary.txt`, each with its file and line; read as configured (window 1's A4); no reading here.
- **Completeness data (window 1's reading A1's reads, from the extracted files only)**: `compare/completeness.txt`, per
  side and form: shard logs `shards/wide-<form>/shard-0000..0015.log.gz` present of 16; the run log's `exit code: N`
  line (admitted by sjl-13-001: 0, 1 or 4); `<run>.test262.json`'s `retention.retainable` and `reasons`, and
  `coverage.whole`; the binaries log's 64-hex lists and how many are distinct (one is one build); the merged report
  present; `run.txt`'s tested-commit, dispatched-ref, tree, inputs, forms, partition, allowance and merging-job lines;
  and each comparison's count of variants present in only one report. **Data only; no verdict.**

## 2. The comparisons (Part 2)

- **The tool's blob** at 2e41affb and at 4e86bdb4 by `git rev-parse <commit>:eng/compare-test262-forms.py`, outside any
  lock (base answers: both 48e3091a872921849bab1f903b46698be0c69e33, window 1's); recorded in `suite-and-tool.txt`. If
  they differ: stop and report.
- **The copy run**: `eng/compare-test262-forms.py`, with the pin `src/tests/conformance/pins/test262.pin` and its
  archived suite tarball, from a clean `git archive` of the after commit 4e86bdb4 (no build), extracted into a new empty
  folder outside `ev/`, run with `python3 -I` and the extracted paths as arguments (`scripts/cmp-w28b.sh`, window 1's
  `im.sh` adapted).
- **The pinned suite**: how the bundle pins test262 at the after commit is `src/tests/conformance/pins/test262.pin` (blob
  f8678de1 at both commits), whose lines are: "revision ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e", "archive-sha256
  f58ce79141529c9fa33592e22ff3ff0d83b83830ac8e372ecd32e1623db1c040", "content-sha256
  46d54f57ae3a4803c6ebc5f4625dd4b417254ed65058836732f182801e1cfe93", "files 56560", "archived-at
  src/tests/conformance/pins/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e.tar.gz". The archive's SHA-256 must equal
  `archive-sha256` (else stop); the extracted file count and content digest (window 1's computation) are recorded with
  each run's `suite pin:` line, as window 1's `suite-and-tool.txt`.
- **Commands** (base report as control, after report as candidate, the merged reports decompressed):
  `python3 -I <tool> <base wide-bytecode.report> <after wide-bytecode.report> --same-form --suite <suite>` and
  `python3 -I <tool> <base wide-native.report> <after wide-native.report> --same-form --exempt-guest-loads --suite <suite>`.
  Outputs, stderr and exits in `ev/hosted-import/w2/compare/`, with `decompressed-reports.sha256`,
  `suite-and-tool.txt`, `counts.txt` (window 1's names). **A comparison's by-design exit is its answer (answer 37b)**:
  exit 1 (some difference not admitted by the tool's own classes) is the tool's answer, not a failed run; exit 2 (input
  refused) is a failure of the step, reported.
- **The rows** (`scripts/rows.py`, mechanical, no reading): from each pair's output, the tool's classes are read as
  printed. **C4 kinds**: the tool's `(a)` and `(b)` (sjl-13-001's C4 (a) and (b): "on either side when both runs are
  native, (b) only under --exempt-guest-loads"; the tool reads them only for two native runs and (b) only with the
  exemption) and `(c')` (sjl-13-001's C4 (c'), "a wall-clock exhaustion on either side"). **(e)** is no tool class: a
  (c') row is owed (e) only by item 4 below. **In no C4 kind**: the tool's `(b-unexempted)` and `(unclassified)`.
  `compare/c4-rows.txt` lists each row with its pair (form), path, variant and base -> after verdict/dimension, by kind;
  `notes-a/rows.tsv` (window 1's form: id, class, forms, path, variant, hosted) lists every (c') row once in its pair's
  form (c1, c2, ...) and every row outside C4 once per (path, variant) in both forms (u1, u2, ...). (a) and (b) rows
  are listed and not re-run: sjl-13-001's C4 asks re-runs of (c') rows only. **Counts only, no reading.**

## 3. The (c') re-runs (Part 3)

- **Command, one apphost process of the conformance root per row, variant and commit** (window 1's, W1-8b item 1),
  from the tree's root:

      <tree>/src/compositions/Broiler.VM.Composition.JavaScript.Conformance/bin/Release/net10.0/Broiler.VM.Composition.JavaScript.Conformance \
        --test262 /home/user/w2-a-build/suite/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e \
        --manifest broiler.javascript.wide --test <row's path> --expect <tree>/src/tests/conformance/pins/test262.pin \
        --report <part-a-local/<side>/reports/<id>-<form>.report> --fuel 100000000 --wall 5000 --form <form>

  No `--backend` (the hosted dispatch passes none: `eng/test262-evidence.py:168`, `backend=None`). No `--digest-cache`.
- **Allowances read from the reports' headers**: fuel 100000000 and wall 5000 ms are the driver's (`FUEL`, `WALL` at
  `eng/test262-evidence.py:59-60`, blob 55f71ee3) and `run.txt`'s "allowance:" line; the comparison prints each merged
  report's header ("fuel N; wall N ms"). If either header names other figures, the re-runs take the headers' figures and
  this is reported; it is not expected.
- **Manifest** `broiler.javascript.wide`; **form** the row's pair's form (bytecode or native).
- **How the variant is read**: the root selects by path only (`--test <relative>`, `Test262Command.cs:341`, blob ee67b7ff
  at both commits; no variant option), so every process runs both variants of its path; **the row is read from its own
  variant's `result|` row** (`result|path|variant|verdict|family|dimension|kind|features|detail`). A path holding two
  rows is run once per row; the other variant's line is retained and not read. *Not taken:* one process per path read
  for both rows.
- **Number of re-runs per commit: one [S]** (window 1's; the rule's "run again alone at both commits"). *Not taken:*
  three per commit, as sjl-13-001's task 7.2 took.
- **"Agree"**: the base re-run's verdict (field 4) and, when Exhausted, its exhausted dimension (field 6), against the
  after re-run's; "same" means both rows present and equal in those, else "NO" (`scripts/table.py c` ->
  `part-a-local/cprime-reruns.tsv`). The hosted verdicts are not part of it. This stage reports each row's two re-run
  verdicts and "same"/"NO"; it never says "admitted".
- **Answer 51a and the (c') re-runs [S]**: every (c') re-run the comparison owes is taken, as R0's C4 ("with their
  re-runs on the local machine") and sjl-13-001's C4 (c') ask, and answer 51a ("which limit a test reports when it runs
  out is timing noise. A test counts as moved only if its result changes", given 2026-12-06 for window 2's record of its
  gated checks, carried by no rule file) is recorded beside them, not applied to them. *Alternative not taken:* reading
  51a as relieving the re-runs, a reading of the rule's words that is the owner's ([O] if wanted). "Agree" above keeps
  sjl-13-001's dimension in the comparison; whether 51a bears on a (c') row whose re-runs differ only in dimension is
  W2-9's or the owner's, not read here.
- **Builds**: the conformance root only, `dotnet build src/compositions/Broiler.VM.Composition.JavaScript.Conformance/
  Broiler.VM.Composition.JavaScript.Conformance.csproj -c Release --disable-build-servers -nologo` with
  `PATH=/root/.dotnet:$PATH DOTNET_ROOT=/root/.dotnet` (lib-w2.sh's environment), in a clean `git archive` of the whole
  commit, `docs/` included (PR-5; lib-w2.sh `archive`), at `/home/user/w2-a-build/tree`, one tree at a time, deleted at
  the end of its locked run. The suite from the tree's own archived tarball after its SHA-256 equals the pin's
  (lib-w2.sh `suite_extract`), checked by every process through `--expect`; each process's stdout must name content
  `46d54f57...`.
- **Locked runs (PR-31)**: each commit's archive, suite, build and every process of this stage at that commit are one
  `run.sh` invocation (`scripts/go-w28b.sh <side> c`: it writes its own pid to `notes-a/gate/<label>.pid` and execs
  `run.sh` in that process, which takes and holds `/dev/shm/s2-gate.lock`; `wrap-w28b.sh` checks every script against
  `scripts.sha256` and the run's inputs (`rows.tsv`) against `inputs-<label>.sha256`, else exit 7, and samples disk every
  5 s; `a-run-w2.sh <side> c`): base first, then after. Nothing by hand inside a lock; nothing else of this stage on the
  machine while one is held. **While a lock is held, the only action is waiting on that pid** (`tail --pid=<pid>` in
  short foreground calls); no file of the run is read until the pid has ended (the lesson of answer 58a's record). Only
  if `rows.tsv` holds at least one row; if it holds none, no locked run is taken.
- **Binaries**: each build's conformance binaries list (path-sorted `sha256sum` of `bin/Release/net10.0`) compared file
  by file with W2-6's base list (`ev/base/binaries-Conformance.sha256`) and W2-7's after list
  (`ev/after/binaries-Conformance.sha256`), whole-solution builds in other folders; window 1 found the package files
  equal and this family's dlls and pdbs differing; recorded as data (`binaries-compared.txt`), no reading.

## 4. (e)

A (c') row is owed (e) if and only if item 3 gives "NO" (including a row absent at either commit after a 35c rerun):
`part-a-local/e-owed.tsv`. Then one further locked run per commit (`go-w28b.sh <side> e`, base first; each archives and
builds again from a clean archive, its binaries compared with the first run's at that commit), each owed row run alone
once more with item 3's command and `--wall 50000` (ten times the part's 5000 ms), `--fuel 100000000` unchanged, in its
form; both retained; `table.py e` -> `race.tsv` (both verdicts and dimensions, whether the same, whether either is on the
wall clock, each run's kind and detail). The harness names no "internal defect" verdict (Passed, Failed, Unsupported,
Exhausted, Skipped); whether any (e) result is one is not read here. No (e) run if no row is owed.

## 5. A failed run (answer 35c), a by-design exit (37b), a wrong check (38a)

- **Build**: `dotnet build` exit other than 0: rebuilt once in the same tree (lib-w2.sh `step`); both logs kept;
  `failures.txt`; owner item before judgement; a build failing twice stops the run with its binaries kept.
- **Process (answer 35c's "failed run")**: exit code other than 0 or 1, or no report file, or no `result|` row for the
  row's path and variant, or no stdout line naming the pin's content digest `46d54f57...`. It is run once more on the same
  binaries (`<label>-rerun`), both kept and listed in `rows.tsv` and `failures.txt`, and reported as an owner item before
  judgement. **Exit 1 with the row present is the process's answer, not a failure** (`Vocabulary.cs:134-135`, "Cases
  failed, or the run was misconfigured. The measurement is readable."). *Not taken:* any nonzero exit a failure.
- **Comparison tool**: exit 1 is its answer (37b); exit 2 is a refused input and stops Part 2.
- A wrong check in this stage's own scripts is not a failed run (38a): recorded with the lines that show what the run did.

## 6. Rows outside C4 (Part 4; data only, then [O])

For each row of `rows.tsv` whose class is `unclassified` or `b-unexempted`: run at both commits in **both forms** inside
the commit's locked run of item 3 (the same command, wall 5000 ms). Captured per row, form and commit: the verdict,
field 7 (kind) and field 9 (detail) of its variant's `result|` row, which is the first diagnostic or the uncaught
error's message the report gives (`table.py c` -> `part-a-local/unclassified.tsv`). Then, outside any lock and after
every run has ended, `git diff 2e41affb 4e86bdb4` (read-only, the repository's object store) is searched for the change
that moves each row, quoted with file and member, with the record row (JSD-0088, the correspondence, the bundle's dated
files at the after commit) that names it if any. **Data only, no class**: each such row is stopped and reported as
**[O]** with the options the brief names (revise by list as weaker evidence, read NOT MET, or hold).

## 7. Disk and machine

- Before each archive: at least 8192 MiB plus the archive's size (lib-w2.sh `archive`: `git ls-tree -r -l` blob sizes,
  2549 MiB base, 2574 MiB after) free, and 8192 MiB after it (reading (q)); else the run stops (exit 3), nothing built.
  `df -h /` above 6G throughout. If the floor cannot be met: compression only under W2-7's rules (completed folders,
  each file's sha256 before and its `zcat` reproduction after) listed in `notes-a/freed-w28b.txt`, by a script hashed
  before its use; else stop and report the shortfall.
- During each locked run: `df -m /` every 5 s (wrap-w28b.sh); each run's lowest point recorded (`disk-low.txt`).
- Machine (PR-3): run.sh's machine record before and after each run and `machine.sh`; expected 4 processors, SDK
  10.0.404, Ubuntu 24.04.5 LTS (base answers). Another value is reported, not read.

## 8. Outputs, hash lists and the untouched

- Downloads `ev/hosted-dl/{base,after}/`; imports `ev/hosted-import/w2/{base,after}/hosted/`; comparisons, PR-4 and
  completeness `ev/hosted-import/w2/compare/`; re-runs `ev/part-a-local/{base,after}[-e]/` with `cprime-reruns.tsv`,
  `e-owed.tsv`, `unclassified.tsv` (and `race.tsv` if (e) ran) and `hashes.txt` (`scripts/post-hash.sh`); each run's
  `hashes.txt` written after the last line of its `status.txt`. Notes, gate logs and scripts: `ev/notes-a/`.
- No commit, no branch change, no push, no PR, no dispatch, no publishing. `/home/user/vm-w2ev`, `/home/user/vm-w2`,
  `/home/user/Broiler.VM`, `/home/user/broiler.js` read-only (git reads only). Frozen: W2-6's `ev/base/`, W2-7's
  `ev/after/`, `ev/base-bytes/`, `ev/measurement/`, W2-8's `ev/controls/`, `ev/notes*` other than `ev/notes-a/`. At the
  end `notes-a/base/state.sh` is run again into `notes-a/end-state.txt` and every hash list the base answers checked is
  compared with its base answer.
- **The verifier (PR-W2-30)** is an independent agent, not this stage's implementer: it re-checks both digests and
  imports from the downloads, re-runs both comparisons, and retakes Part 3's locked runs if any were taken, one at a
  time. This stage does not verify itself.
