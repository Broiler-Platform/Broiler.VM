# W2-7: what is declared before any run (brief-w2-7.md, "Before any run", item 1)

Written before any run of W2-7, before any build of it, and before any of its output exists (`ev/after/`,
`ev/base-bytes/` and `ev/measurement/` do not exist). Bundle sjl-15-001, window 2; after
`4e86bdb4a11eee0899967b8c73d12bd502d8df5c` (Broiler.VM#243's true merge), base `2e41affbd2bcb20e09823f260764af64671596b1`
(its first parent). Its sha256 and the time it was hashed are in `predeclared-w27.sha256` beside it. Nothing is added to
this file after a run is seen; a later note goes in a separate dated file and says when it was written. W2-6's
`predeclared.md` stands as written and binds where this file does not differ.

## (0) PR-W2-12's order, as it stands before W2-7
The base runs (W2-6, `go-w26.sh`, 11:58:39Z to 12:16:53Z on 2026-12-07) were taken first. The listing
(`docs/evidence/sjl-15-001/w2/listing-r-c-h.md`, sha256 `07a6ca40b852ceed63b5354452a0637bd8aaa8f7912e8cd90651020b4623458b`,
written 12:17:19Z) and its dated note are on `sjl-15-001-w2-evidence` = `3f50a08d446c4ae9c85d2954b37ef3a2d16c0e92`, which
was pushed to `claude/busy-lamport-m3yprr` at **2026-12-07T12:54:21Z** (GitHub's REST activity listing: push
`d48bc72b..3f50a08d`, `ev/notes/base/push-activity-w27.txt`; `ls-remote` at 13:03:14Z gives `3f50a08d` on that ref,
`ev/notes/base/state-w27.txt`). Every W2-7 run below starts after that time. Part A's after dispatch (run 47824911442) is
the session's and is not touched, downloaded or read here.

## (a) The runs and their outputs
Each run is one `run.sh` lock (`SCRATCH/sjl-rest/s2/ev2/scripts/run.sh`, lock `/dev/shm/s2-gate.lock`, held from before
the hard idle gate until the run ends; PR-31; R0:80-81), started by `scripts/go-w27.sh <after|bytes|j>` around
`scripts/wrap-w27.sh` (every script checked against `scripts-w27.sha256` before anything runs, else exit 7; the disk
sampler, answer 37c) around the run's script. Every step is scripted; nothing is done by hand inside a lock.

1. **W2-7 after** (`scripts/w27-after.sh`, with `scripts/lib-w2.sh` (W2-6's, unchanged, hashed again),
   `scripts/twins-hash.sh` (W2-6's, unchanged), `scripts/pubroot.py` and `scripts/tar-members-sha256.py` (window 1's,
   byte for byte from `82990052:docs/evidence/sjl-15-001/stages/w1-6-w1-7-first/scripts/`) and `scripts/i7-union-w27.py`).
   In order: arm B checked against `ev/base/armB-binaries-in-tree.sha256` (a decision point if it does not verify); a
   clean full `git archive` of `4e86bdb4`, `docs/` included (PR-5), at `/home/user/w2-after-build/tree`, only when
   `df -m /` shows 8192 MiB plus the tree's blob size (2574 MiB) and 8192 after it (lib-w2.sh's `archive()` unchanged);
   the machine recorded before every step (PR-3); the build (Release, `--disable-build-servers`); `--parse-corpus`
   B1-B5 runs 1 and 2 (one worker) and 3 (`--twice-concurrent`, two workers, every input twice; R0:194), each with its
   journal; `--census` over parse-1's inputs and over the pinned suite's `test/`; identity (W2-6's base run 1 against
   this run 1, both censuses) and determinism (runs 1, 2, 3; population this run 1) with the after tree's
   `eng/compare-parse-corpus.py`; the after side's differing artifacts' bytes from this tree with this build, keyed by
   the identity's `--differing-keys`, compressed with a per-file list and the archive's members checked against it
   (PR-15); `--checks --verbose` once; D `dotnet test` of `Broiler.VM.Architecture.Tests` with `BROILER_RULE_MESSAGES`
   (judged at W2-9; recorded only here); F `--fuzz-wide` with the seeds file and `--fuzz` seeds 1-4 at 2000
   iterations; the twin artifact hashes with arm A (PR-W2-14, answer 39a; W2-6's `twins-hash.sh` method; a record step,
   no part G run); I: executiononly, slicecompiler, conformance, cli and polyglotcli, each in Release, JIT, trimmed and
   Native AOT, closure listed, one root at a time, each publish deleted after its run and the root's RID intermediates
   after it; the I7 union record beside each closures folder (answer 39c); arm A's binaries (the slice compiler's
   Release output) hashed in the tree, compared with the list taken right after the build, moved to
   `/home/user/w2-armA/net10.0` and checked; part J's inputs (the after commit's collector and workloads) by
   `git archive`; the archive's files compared with the archive after every step; the tree deleted.
   Outputs, all under `SCRATCH/sjl-rest/w2/ev/after/`: `armB-check.txt`, `archive.txt`, `tree.sha256.gz`, `disk.txt`,
   `status.txt`, `steps.tsv`, `failures.txt` (only if a step failed), `logs/`, `build-warnings.txt`,
   `build-summary.txt`, `build.log.gz`, `binaries-{SliceCompiler,Conformance,Cli}.sha256`,
   `parse-corpus-run{1,2,3}.tsv.gz`, `journal/`, `census-inputs.txt`, `census-test.txt`, `compare/` (`tools.sha256`,
   `identity-base-after.txt`, `keys-base-after.tsv`, `determinism-runs-1-2-3.tsv`, `bytes.txt`, and if keys exist
   `bytes-after.tar.gz`, `bytes-after.files.sha256`, `bytes-after-selected.tsv.gz`, `bytes.sha256`), `checks.txt`,
   `rules/`, `fuzz/`, `twins/`, `publication/` (`closures/` with each root's catalog, closure, publish-and-run log,
   gzipped mstat and `i7-<root>/admitted-packages.json`, the union `closures/admitted-packages.json`, `identity.txt`,
   `mstat.sha256`), `armA-binaries-in-tree.sha256`, `armA.txt`, `measurement-inputs/`, `tree-compare.txt`,
   `hashes.txt`, `DONE`. Run records under `ev/notes/gate/w27-after/`, `ev/notes/disk-samples-w27-after.txt`,
   `ev/notes/disk-low-w27.txt`, `ev/notes/script-check-w27-after.txt`.
2. **Base bytes** (`scripts/w27-base-bytes.sh`, window 1's `wbb-base-bytes.sh` by paths): arm B checked against its
   list (a decision point if it does not verify); a clean full `git archive` of `2e41affb`, `docs/` included, at
   `/home/user/w2-base-build/tree` (the same floor: 8192 plus 2549 MiB before, 8192 after); the base side's
   differing artifacts' bytes written by **arm B's binaries themselves** (no fresh build, so the binaries are arm B's by
   their list) over this tree's parse corpus, keyed by the after run's `compare/keys-base-after.tsv`; compressed with
   its per-file list and the members check; the tree deleted. Not over the after tree. If the keys file is empty
   (no artifact differs), no archive is taken and the run records "no differing keys". Outputs in
   `SCRATCH/sjl-rest/w2/ev/base-bytes/` (`keys.txt`, `armB-check.txt`, `archive.txt`, `tree.sha256.gz`, `disk.txt`,
   `status.txt`, `steps.tsv`, `logs/`, `bytes-base.tar.gz`, `bytes-base.files.sha256`, `bytes-base-selected.tsv.gz`,
   `bytes.txt`, `bytes.sha256`, `tree-compare.txt`, `hashes.txt`, `DONE`).
3. **J last** (`scripts/w27-j.sh`, window 1's `w17-j.sh` and `wj.sh` by paths): refused if any `/home/user/w2-*build*`
   exists; both arms checked against their lists; arms B, A and A-again interleaved by the after commit's
   `collect-measurement.py` (taken in run 1) over its workloads, the whole interleaving in this one lock; answer 35c's
   rerun into `measurement-rerun/` if the collector fails or a child exits other than 0; a condition that differs is a
   reading, not a failure, and is not rerun; a moved workload fails its condition (R0:290; no window-2 exception). Then
   both arms deleted, only if part J ended with rc 0 and no part-J failure line. Outputs in
   `SCRATCH/sjl-rest/w2/ev/measurement/` (`measurement/` with the collector's files, `measurement-collector.log` and
   `.stderr.txt`, `measurement-machine-{before,after}.txt`, `status.txt`, `failures.txt` only on a failure, `J-DONE`,
   `hashes.txt`); imported at W2-9 to `B/measurement/w2/` (PR-W2-13l).

After each run, outside the lock: `scripts/post-hash-w27.sh <side>` (a hash list of every retained file of that run,
logs included; after the after run also arm A's binaries, before part J deletes them), and after all three runs
`scripts/counts-w27.py` (counts only, no reading, no verdict, no classification against the listing).

## (b) The masks under which any rerun is compared (window 1's predeclared masks, as W2-6 used them; these and nothing else)
Window 1's `stages/w1-6r-w1-7r/predeclared.md` (b), items 1 to 6, with its note of 2026-12-02 (mask 5's parenthesis not
applied):
1. elapsed times and millisecond timings that tools and runs print;
2. stack addresses;
3. load-average lines;
4. file paths (absolute paths of the build tree, the suite extract, the output folders, the binaries' folder);
5. in .dll and .pdb files, the bytes of the embedded pdb path only, and only if the build path differs;
6. part J's timing columns (the `time` lines of the twins' `--measure-compile` are read only, PR-14).
And the reviewers' note: line order in `rules/test.log`, `partd.trx` and `build.log` that comes from parallel output is
compared as sorted sets (the lines, not their order).
A rerun here is only answer 35c's one same-binary rerun of a failing step: its output is written beside the first
(`-rerun` names) and compared under these masks; any other difference is recorded with both outputs for the owner.

## (c) Answers 35c, 37b and 37c as they bind (carried by PR-W2-16)
- **35c**: a step that fails (an exit other than 0 from a build, a test, a `--checks` run, a publish, a crash, a
  tool) is run once more on the same binaries (lib-w2.sh's `step()`; a failed build is built once more in the same
  tree), both outputs kept and listed in that run's `failures.txt`, and, whatever the rerun shows, recorded and
  brought to the owner before judgement. A failing build's binaries are kept for that rerun. No noise kind is added.
- **37b**: a comparison tool's by-design exit is its answer, not a failure. The identity and determinism steps
  (`eng/compare-parse-corpus.py`, exit 0 when nothing differs and 1 when anything does) are run once by
  `w27-after.sh`'s `cstep()`: an exit of 0 or 1 is recorded as the tool's answer and takes no rerun; an exit of 2 or
  more (the input could not be read, was refused, or a run is not complete) is a failure and takes answer 35c's one
  rerun. (Window 1's W1-7R reran its identity step under 35c and 37b then read the rerun as unneeded; this takes 37b
  as answered.)
- **37c**: the run's own disk sampler and the Claude harness's own writes are no build, test or run. The session's only
  action while a lock is held is to wait for the run's process to end (`tail --pid=<pid> -f /dev/null`, in calls of
  under ten minutes); it reads none of the run's outputs, starts no other process on the machine that the gate scans,
  and writes no file until the run has ended.
- **PR-14**: part J's lane is not controlled: its runs are retained and read, and decide no speed claim. Part J's timing
  columns and the twins' `time` lines are read only.

## (d) Readings this stage takes, each with its alternative
- **Part C's reading inputs** (R0:193, :196): "every input part S's after run accepted in B4" and "the four binding
  tables" are the B4 rows of after runs 1, 2 and 3 as the rule's tool, the `--parse-corpus` mode, writes them (outcome,
  sha256, length and the binding-table note, in run 1, run 2 and both compilations of run 3); the three reports are
  retained whole. The bundle's `determinism` command reads B1 and B3 only (its header: "PART C IS UNCHANGED"), and is
  run as written. After the runs, `counts-w27.py` gives counts of those B4 rows only. Alternative: a B4 extract written
  by a new script inside the run (a tool the rule does not name).
- **Steps window 2 does not take**: part E's vectors and part G's twins bisect are not run (no part E or G run at window
  2, R0:217-218, :245-247); part G's twin artifact hashes are taken instead (PR-W2-14). Alternative: run them as W1-7R
  did, as unjudged records.
- **Step order**: as listed in (a)1; the twin hashes are taken before part I, as W1-7R took its twins before part I, so
  that no publish has run in the tree when the slice compiler's Release output is read; arm A's list is compared with
  the list taken right after the build. Alternative: the brief's listing order (twins after I).
- **The after bytes' disk check** keeps window 1's figure (6144 + 1100 = 7244 MiB) in both bytes runs. Alternative: a
  figure sized for window 2.
- **The base-bytes binaries** are arm B's own files, checked against W2-6's list, not a fresh build. Alternative: a
  fresh build in the base tree whose binaries must equal arm B's.
- **An empty keys file** makes the base-bytes run record "no differing keys" without an archive. Alternative: take the
  archive and write nothing.
- **The I7 union record** is written inside the after run, from the after tree's `eng/admitted_packages.py`, beside each
  `closures*` folder (W1-9 wrote it after the run from the evidence worktree). Alternative: write it outside the lock.
- **The disk step** (brief "Disk"): if a run cannot meet its floor, files over 1 MiB under the completed folders the
  brief names are compressed with `gzip -9n` outside every lock, before that run, each recorded first in
  `ev/notes/freed-w27.txt`; no script a run reads is compressed. Nothing is compressed if every floor is met.
- **The git objects the archives read**: `git -C /home/user/Broiler.VM archive` (read-only on the object store; no
  working tree is touched), as W2-6.

## (e) Scripts
Every script and helper the runs and the after-run steps call is hashed in `scripts-w27.sha256` before any of them is
first used, self-tests included, with the time it was hashed (`scripts-w27-hashed-at.txt`): the stage's own
(`go-w27.sh`, `wrap-w27.sh`, `w27-after.sh`, `w27-base-bytes.sh`, `w27-j.sh`, `i7-union-w27.py`, `post-hash-w27.sh`,
`counts-w27.py`), W2-6's reused unchanged (`lib-w2.sh`, `twins-hash.sh`), window 1's copied byte for byte
(`pubroot.py`, `tar-members-sha256.py`), the gate's (`run.sh`, `gate.sh`, `machine.sh`, `timed.py`), and the twin
workloads' own hash list (`w1/rehearsal/twin-workloads.sha256`). Window 1's models, which no run reads, are named with
their sha256 in `scripts-w27-models.sha256`: `w17r-after.sh` and `wbb-base-bytes.sh` (in
`SCRATCH/sjl-rest/w1/ev/notes-r/scripts/`), and `w17-j.sh`, `wj.sh` and W1-9's `i7-union.py.txt` (committed at `82990052`).
Before hashing, each script was only parsed (`bash -n`; Python's `ast.parse`), never run. Drafts of notes are written
before a lock, never inside one; no commit is made by this stage.
