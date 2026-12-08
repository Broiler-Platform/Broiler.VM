# W2-8 controls drafts: response to the review (2026-12-07)

Revision written 2026-12-07 from about 13:12Z to 13:30Z, paper only. During the revision I ran no git command, no
dotnet, no build, no test and no Python. I used `bash -n` on the shell drafts, `sha256sum`, `stat`, `date`, `ls`,
`sed -i` on my own draft, and read-only `grep`/`sed` on small files. I made one Grep-tool pass over
`/home/user/vm-w2` filtered to `*.csproj`, `*.props` and `*.targets` (about 13:17Z). It read the worktree's
directory tree but only those files, and it found no build file that names `docs/evidence/`. I read two of W2-7's
scripts (`SCRATCH/sjl-rest/w2/ev/notes/scripts/lib-w2.sh` and `w27-after.sh`) for the build command, archive form,
tree path and arm A list. These are scripts, not run outputs, and I read nothing under `ev/base`, `ev/after` or
`ev/listing*`. The only writes were in this folder. `/home/user/vm-w2/eng` still has no `__pycache__`, and its
mtime is still 12:34:40Z.

Each finding below is marked **fixed**, **fixed in part** or **rejected**, with the reason.

| # | Severity | Finding (short) | Outcome |
|---|---|---|---|
| 1 | blocking | revert_build marks a parent that already existed, and finish deletes the whole parent | **fixed** |
| 2 | should-fix | D never builds the copy, so the control file is never compiled and D-1 cannot fail | **fixed** |
| 3 | should-fix | 35c rerun and not-shown retaking share `-rerun`: later steps read the wrong output, labels collide, K2's STOP is ignored | **fixed** (self-test re-run: **rejected for now**, see below) |
| 4 | should-fix | the W2-6b listing-ids extraction is named but not drafted | **fixed** (option dropped) |
| 5 | should-fix | the self-test and the dry runs during W2-6's locks are recorded only as a process note | **fixed** (recorded, and raised as [O] in 37c's form) |
| 6 | nit | K2-3 cannot fail because of K2 | **fixed** (K2-3 is now data) |
| 7 | nit | R-2 depends on W2-8 building as W2-7 builds; confirm the command and archive form | **fixed** |
| 8 | nit | the dev form is cited to plan.md:780 instead of :544 | **fixed** |
| 9 | nit | the census header pick is not marked [S] | **fixed** |
| 10 | nit | part 0 extracts a whole archive for the dry run; B and S extract a whole archive for two files | **fixed** |
| 11 | nit | diagcode-w2.py's header carries a window-1 run figure | **fixed** |

## 1 (blocking): revert_build and finish delete too much — fixed
I checked this and it holds. The old code was `mkdir -p $p && touch $p/.w2-8-made` with no check that `p` was
absent. With the real `W27_TREE=/home/user/w2-after-build/tree` (`w27-after.sh:46`, so the reviewer's example is
W2-7's actual path), `finish` would have deleted all of `/home/user/w2-after-build`.

Now, in `scripts/ctl-lib-w2.sh`:
- `revert_build` writes the marker only when it creates the parent (`if [ ! -e $p ]; then mkdir $p && touch ...`),
  and sets `MOVED=1` only after it has moved its own tree to `W27_TREE`.
- `finish` deletes `W27_TREE` only when `MOVED=1`. It deletes the parent only when the marker is there and the
  parent holds nothing else, using `rm -f marker && rmdir`, never `rm -rf`. If anything else is there, it notes
  "KEPT".
- `begin` refuses any `W27_TREE` that does not match `^/home/user/w2-[A-Za-z0-9._-]+-build(/[A-Za-z0-9._-]+)?$`, or
  that lies under `/home/user/w2-ctl-build`. The parent is then always `/home/user` (never made, never removed) or a
  `w2-*-build` folder.
- `revert_build` still refuses when `W27_TREE` already exists, and `finish` then leaves it alone.

`predeclared-controls.md` section 1 ("Removal") and section 2 say the same. `tools/flowtest.sh` T5-T8 test these
cases on stubs; it is drafted but not run.

## 2 (should-fix): D was never built — fixed
I checked this and it holds. `Broiler.VM.Architecture.Tests.csproj:73-76` references only Abstractions, Binary,
Runtime and Fixtures, and Fixtures references only Abstractions and Binary. I5 reads sources through Roslyn
(`I5RetiredDuplicatesRuleTests.cs:45-47, :111`).

`scripts/c-d.sh` now places the file and then runs `step build f_build` (the solution, Release, W2-7's command). The
I5 tests then run with `--no-build`, as an `ans` step. D-1 now reads `logs/build.out.txt` and the build's exit
code. A failed build takes its 35c rerun and stops the control before the tests (exit 5). The revert and its check
are still made. `predeclared-controls.md` section 7 ("How it is built", D-1, 35c/37b) and section 10 item 11 are
corrected.

Window 1's D had the same form (`v-d.sh:3`, :12). Section 7 records this as information for the session and
changes no window-1 reading.

## 3 (should-fix): suffix collision and the ignored K2 stop — fixed
I checked this and it holds on all three counts. Now:
- `step()` reruns under `-r35c`. `measure()` retakes a control that is not shown under `-again`. A label can carry
  both, never one twice.
- `step()` returns 1 after any 35c rerun, whether the rerun passed or failed, and sets `R35C=1`. The `&&` chains in
  `run_b`, `run_s`, `run_k2` and `run_d` therefore stop at the failed step, so no later step reads either output.
- `measure()` (new, shared by all six controls) then skips every check and the `-again` retaking, writes "STOPPED"
  to `shown.txt`, and sets RC=5. The builds that come before `measure` (K2, D, F) call `stopped_before_measure` the
  same way.
- The revert and its check still follow in every case. `final_rc` gives 6 for not shown or a failed revert check,
  5 for a 35c rerun, and 0 otherwise. `run-all.sh` stops on either.
- `c-k2.sh` no longer ignores a return value. The separate grep of `failures.txt` is gone, and `run_k2` returns 1
  through the `&&` chain.

This is a reading, so it is marked [S] in section 3 of the predeclared text. Its alternative, not taken: go on with
the rerun's output when it passes.

**Rejected for now: "Run the self-test again on synthetic failures."** A locked run of the bundle was being taken
throughout this revision (W2-7's after runs, per answer 55a's header). Running any test then would repeat the
departure in finding 5. Instead I drafted `tools/flowtest.sh`, a shell-only test on stubs that runs no dotnet, git
or Python and writes only inside its own folder. It covers the 35c stop, the `-again` retaking and the
tree-removal rules. I checked it with `bash -n` only. Section 1 and section 11 item 6 of the predeclared text, and
the brief, have the session run `tools/selftest.py` and `tools/flowtest.sh` once each, outside any lock and between
locked runs, **before hashing**, and list their outputs with the hash.

## 4 (should-fix): the W2-6b listing extraction — fixed by dropping the option
I removed the option rather than drafting the extraction. Drafting it would mean reading W2-6b's listing format,
which is W2-6b's output, and my brief forbids reading W2-5/W2-6 outputs.
- `sctl.py` no longer takes `--exclude-ids`. `c-s.sh` and `paths.env.template` no longer carry
  `W26B_LISTING_IDS`. The brief's part 0 no longer names a `{{listing-ids step}}`.
- Section 5 of the predeclared text now shows, from the classes' own words, why neither pick can fall in a class the
  listing holds:
  - Classes H and R admit no binding-table move of an input accepted at both commits (R16b:50-51).
  - Class R excludes ConstructOutsideManifest, and answer 43c reads an admission-only list as no class R.
- The only exclusion left is the 12-04c admitted list, which can admit RS3/RS4 refusal moves by row.
- Not taken (recorded as [S]): skip W2-6b's listing as well, through an extraction step drafted and hashed now.

## 5 (should-fix): the self-test during the locks — fixed (recorded; [O] raised)
I checked this and it holds. The facts, for the session to put in W2-6's (or W2-7's) notes. I cannot write there:
- **About 12:28Z-12:29Z:** `patch --dry-run` and an apply-and-revert of `k2.diff` and `f-slice.diff`, on a private
  copy of one file (`SliceStaticSemantics.cs`) in `tools/check/`. The copy was deleted.
- **12:31:49Z-12:34:54Z:** `python3 tools/selftest.py`, run twice. It ran copies of `eng/compare-parse-corpus.py`
  (`control`, `identity`, `determinism` modes) and `sctl.py`, `diagcode-w2.py` and `b4-join.py` on synthetic
  reports of a few hundred bytes. The outputs are `tools/selftest-out/`, mtimes 12:34:53Z-12:34:54Z.
- **12:31:49Z write:** the first run wrote
  `/home/user/vm-w2/eng/__pycache__/compare-parse-corpus.cpython-313.pyc`, because `b4-join.py` loaded the tool by
  path. The file is git-ignored (`.gitignore:8-9`).
- **About 12:34Z delete:** I removed the file and the `__pycache__` folder, which left `/home/user/vm-w2/eng` with
  mtime 2026-12-07 12:34:40Z (checked again at 13:23:59Z, with no `__pycache__` present).
- Nothing was built, no dotnet ran, and no file of the bundle's runs was read or written.

Raised to the owner in answer 37c's form (owner items, [O]), only if the session's gate records show a locked run of
the bundle overlapping 12:28Z-12:35Z. Recommended: "conforms": this was paper drafting on synthetic files, with no
build, test or run of the bundle, the same footing as 37c's harness writes. The worktree write and delete are
recorded as a departure of the drafting stage. Alternative: retake the affected locked run.

`MANIFEST.txt` now records all of this, not only as a process note. `predeclared-controls.md` section 11 item 6
points to it.

## 6 (nit): K2-3 — fixed
K2-3 is now data: the line is written to `shown.txt` and is not a `check`. Section 6 explains why it cannot fail
because of K2. It also says that K2-4 may hold without K2 too, and is kept because it is the rule's own "part S's
comparison". K2-5 is the check that carries R16:180-183.

## 7 (nit): build command and archive form — fixed
I read W2-7's scripts:
- `lib-w2.sh:76` has the same `f_build` as mine.
- `lib-w2.sh:54-62` takes the full form, `docs/` included. The controls take the dev form.
- `w27-after.sh:46` puts the tree at `/home/user/w2-after-build/tree`.
- `w27-after.sh:127` writes the arm A list in the same form, at `ev/after/armA-binaries-in-tree.sha256`.

The form difference is a new [S] in section 1. No build file names `docs/evidence/` (my Grep), so R-2 is the check.
The alternative not taken is to build the reverted tree in the full form. Part 0 step 3 of the brief now confirms the
command, form, path and list against W2-7's scripts as they ran, and any difference that could move the binaries is
a stop before the first control. Section 11 item 5 is extended to match.

## 8 (nit): citation — fixed
Section 1 now cites plan.md:544 (the form), :780 (the location) and the bundle README's PR-5 (README.md:809).
`archive_ctl` and its `archive-*.txt` line cite :544 and :780.

## 9 (nit): census pick marked [S] — fixed
Section 5 item 3 is marked [S], with the reviewer's alternative recorded as not taken: the first per-construct
count line that the admitted list's census-inputs rows do not name. It is not taken because it is a line of a kind
class C names. `sctl.py`'s header is marked too. Section 5 also notes that answer 55c (per pool, asked after the
first draft) concerns W2-9's judgement of real moves and does not reach this control. S-6 reads the tool's
`DIFFERS` line.

## 10 (nit): whole archives for small needs — fixed
- B and S now use `fetch_tool`: a two-file `git archive` of `eng/compare-parse-corpus.py` and
  `src/tests/corpus/parse-1/corpus.manifest` into the control's `tools/`, keeping the blob check. They take no tree
  and no disk floor.
- The brief's part 0 step 5 now dry-runs the patches on one file from `git show 4e86bdb4:...SliceStaticSemantics.cs`
  in a small folder, deleted afterwards.

## 11 (nit): run figure in diagcode-w2.py — fixed
The header now points to where W1-8 recorded the change (bundle sjl-15-001's README, window-1 part B, "The control",
README.md:1681, and `controls/b/`) without restating any value. The header also no longer says part 0 would use
window 1's `diagcode.py` "instead of this draft". The hashed draft stays the script that runs, which matches the
brief's "do not change any hashed script".

## The review's rule_breaches
- **The drafter's worktree write, and the self-test and dry runs during the locks:** see finding 5. Recorded here
  and in `MANIFEST.txt`, and raised as [O] in 37c's form.
- **"No git command":** confirmed again for this revision.
- **MANIFEST coverage:** `MANIFEST.txt` is regenerated for every file now in the folder.
- **The reviewer's own write and delete** (`SCRATCH/rv-files.txt`, about 12:57Z-12:58:16Z): outside my folder. It
  is passed to the session to record with finding 5's interval; this revision did nothing about it.

## Also changed in this revision (not from a finding)
- **Section 1's hashing time.** W2-5's after run was dispatched and W2-7's locked after runs had started by this
  revision, so "before W2-5's after dispatch" can no longer hold. The [S] now reads "before any window-2 after output
  is seen", and the [O] point stays if it slips.
- **The header** now says which window-2 outputs the session had seen when this revision was written: W2-6's base
  run and W2-6b's listing, by answers 55a-55c. The drafting stage itself saw none.
- **Section 10, items 11-13:** PR-W2-19's "each built", the archive form, and answers 55a-55c.
