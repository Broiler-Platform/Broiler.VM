# W2-6 and W2-6b: what is declared before any run (brief-w2-6.md, part 0, item 3)

Written before W2-6's run, before any build of it, and before any of its output exists. Bundle sjl-15-001, window 2;
base `2e41affbd2bcb20e09823f260764af64671596b1` (the first parent of the after commit
`4e86bdb4a11eee0899967b8c73d12bd502d8df5c`, Broiler.VM#243's true merge). Its sha256 and the time it was hashed are in
`predeclared.sha256` beside it. Nothing is added to this file after a run is seen; a later note goes in a separate
dated file and says when it was written.

## (a) The runs and their outputs
1. **W2-6, the judged local base run of window 2** (plan W2-6; R0:113-116; PR-W2-12's order): one locked run, started
   by `scripts/go-w26.sh`, which calls `SCRATCH/sjl-rest/s2/ev2/scripts/run.sh` (lock `/dev/shm/s2-gate.lock`, held from
   before the gate until the run ends, PR-31; the machine recorded before and after, PR-3) around `scripts/wrap-w2.sh`
   (every script checked against `scripts.sha256` before anything runs, else exit 7; the disk sampler, answer 37c)
   around `scripts/w26-base.sh` (with `scripts/lib-w2.sh` and `scripts/twins-hash.sh`). In order: a clean full
   `git archive` of the base, `docs/` included (PR-5), at `/home/user/w2-base-build/tree`, only when `df -m /` shows
   8192 MiB plus the tree's blob size and 8192 after it; the build (Release, `--disable-build-servers`); B/S
   `--parse-corpus` B1-B5 run 1 with one worker and its journal, `--census` over parse-1's inputs and over the pinned
   suite's `test/`; `--checks --verbose` once; D `dotnet test` of `Broiler.VM.Architecture.Tests` with
   `BROILER_RULE_MESSAGES` (read, not judged); F `--fuzz-wide` with the seeds file and `--fuzz` seeds 1-4 at 2000
   iterations (read, not judged); the twin artifact hashes with arm B (answer 39a, PR-W2-14; a record step, no part G
   run); the base's parse-1 `corpus.manifest` and js-1 `source.manifest` copied out as the inputs' identities; arm B's
   binaries moved to `/home/user/w2-armB/net10.0` with their hashes (kept for W2-7's part J); the tree deleted.
   Outputs, all under `SCRATCH/sjl-rest/w2/ev/base/`: `archive.txt`, `tree.sha256.gz`, `disk.txt`, `status.txt`,
   `steps.tsv`, `failures.txt` (only if a step failed), `logs/`, `build-warnings.txt`, `build-summary.txt`,
   `build.log.gz`, `binaries-{SliceCompiler,Conformance,Cli}.sha256`, `parse-corpus-run1.tsv.gz`, `journal/`,
   `census-inputs.txt`, `census-test.txt`, `checks.txt`, `rules/` (part D's results, test log and summary, failed tests,
   rule messages, tree digests), `fuzz/`, `twins/` (`twin-artifacts.txt`, `twin-hashes.tsv`, the workloads' checks),
   `inputs-identity/`, `armB-binaries-in-tree.sha256`, `armB.txt`, `tree-compare.txt`, `hashes.txt`, `DONE`. Run records
   under `ev/notes/gate/w26-base/`, `ev/notes/disk-samples-w26-base.txt`, `ev/notes/disk-low.txt`,
   `ev/notes/script-check-w26-base.txt`. After the run, outside the lock: `scripts/post-hash.sh` (hash lists of every
   retained file, counts only, no reading).
2. **W2-6b, the listing** (no build, no run of the bundle; after W2-6 and before any after run of window 2, part A's
   after dispatch included): `scripts/listing-inputs.sh` takes, read-only from git objects, the base commit's parse-1
   texts, the pinned suite's `test/`, the base's `frontend-mapping.tsv` and the three dated files' admitted lists; then
   `scripts/listing-r-c-h.py`, unchanged, writes `listing-r-c-h.md` from the base run's reports and those inputs, with
   the time written; its SHA-256 is recorded. Its rules are in its header, fixed now. A shape of report or census the
   script was not written for makes it exit 2 and write no listing: that is a stop for the owner, and the script is not
   edited. Anything the base's reports show that fits no class is written "not in a class" (plan W2-6b's recommended
   course; the alternative not taken: stop and ask before W2-7). The listing is committed on the evidence branch
   `sjl-15-001-w2-evidence`, not pushed.

## (b) The masks under which any rerun is compared (window 1's predeclared masks; these and nothing else)
Window 1's `stages/w1-6r-w1-7r/predeclared.md` (b), items 1 to 6, with its note of 2026-12-02 (mask 5's parenthesis not
applied):
1. elapsed times and millisecond timings that tools and runs print;
2. stack addresses;
3. load-average lines;
4. file paths (absolute paths of the build tree, the suite extract, the output folders, the binaries' folder);
5. in .dll and .pdb files, the bytes of the embedded pdb path only, and only if the build path differs;
6. part J's timing columns (not taken at W2-6; the `time` lines of the twins' `--measure-compile` are read only, PR-14).
A rerun here is only answer 35c's one same-binary rerun of a failing step: its output is written beside the first
(`-rerun` names) and compared under these masks; any other difference is recorded with both outputs for the owner.

## (c) Answers 35c, 37b and 37c (carried by PR-W2-16)
- **35c**: a step that fails (exit other than 0: a build, a test, a `--checks` row, a crash) is run once more on the same
  binaries (lib-w2.sh's `step()`; a failed build is built once more in the same tree), both outputs kept and listed in
  `ev/base/failures.txt`, and, whatever the rerun shows, recorded and brought to the owner before judgement. No noise
  kind is added. A run that cannot meet the disk floor stops and reports.
- **37b**: a comparison tool's by-design exit is its answer, not a failure. No comparison tool runs inside W2-6.
- **37c**: the run's own disk sampler and the harness's own writes are no build, test or run.

## (d) Scripts
Every script and helper the run calls is hashed in `scripts.sha256` before the run's start, with the time it was hashed
(`scripts-hashed-at.txt`): the stage's own (`go-w26.sh`, `wrap-w2.sh`, `w26-base.sh`, `lib-w2.sh`, `twins-hash.sh`,
`listing-r-c-h.py`, `listing-inputs.sh`, `post-hash.sh`, `free-gzip.sh`), the gate's (`run.sh`, `gate.sh`,
`machine.sh`, `timed.py` under `SCRATCH/sjl-rest/s2/ev2/scripts/`), and the twin workloads' own hash list
(`w1/rehearsal/twin-workloads.sha256`). Window 1's `lib.sh`, which `lib-w2.sh` adapts (paths only), is
`SCRATCH/sjl-rest/w1/ev/notes/scripts/lib.sh` sha256 `26e683f3156f615a447e40a3630b5ee021c2abceaa44206a6b2a8c93d4e20536`.

## (e) Readings this stage takes, each with its alternative
- **The disk step's range** (brief "Disk"): "`SCRATCH/sjl-rest/w2/s00`..`s07`" is read as every completed window-2
  stage-notes folder from `s00` to `s07` in name order, `s01a` (W2-1a's spike) and `s02rev` included; done before this
  file, logged in `ev/notes/freed.txt` (originals' path, size, sha256; `zcat | sha256sum` checked for each; hash lists
  there name the uncompressed files). Alternative: `s00`, `s01`, ..., `s07` only, which frees about 350 MiB and leaves
  the floor (10741 MiB before the archive) unmet.
- **The git objects the archive reads**: `git -C /home/user/Broiler.VM archive` of the base commit (read-only on the
  object store; no working tree is touched). Alternative: the merged worktree `/home/user/vm-w2`, the same objects.
- **The inputs' identities**: the listing pairs B4 rows with inputs by the base tree's own `corpus.manifest`, copied out
  inside the run, and reads texts from the base commit's objects after it. Alternative: read both from git after the
  run (the same bytes; the in-run copy ties them to the run's tree).
