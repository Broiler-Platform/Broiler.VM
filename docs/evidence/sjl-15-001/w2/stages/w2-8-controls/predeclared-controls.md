# Bundle sjl-15-001, window 2: stage W2-8's predeclared controls (DRAFT)

**Status: draft, paper only.** Written 2026-12-07 (12:2xZ) by a drafting stage while a locked run of the bundle was
being taken, and revised after review (about 13:12Z-13:35Z; `REVIEW-RESPONSE.md` lists every finding). Nothing here has run
on the gate; tools/selftest.py ran the Python helpers on synthetic reports once before the revision (section 11 item 6).
The drafting stage saw no output of any window-2 judged run (W2-5, W2-6, W2-6b, W2-7); the session, by answers 55a-55c
(asked 13:08:22Z), had seen W2-6's base run and W2-6b's listing and no after output. The W2-0 join, W2-1a's spike,
W2-1's development comparisons, W2-2's rehearsal and window 1's controls and their records had been seen (answers
26-31's disclosure form). The revision also read two of W2-7's scripts (`ev/notes/scripts/lib-w2.sh:54-76`,
`w27-after.sh:9, :46, :126-130`; scripts, not outputs) to match the build command, the archive form, the tree path and
the arm A list. It decides no verdict and carries no figure from any run (CR:22); `{{...}}` marks a fact a later stage
fills in. It becomes binding only when the session hashes it, with the scripts beside it, under section 1's order.
**[S]** marks a session reading taken under the owner's direction of 2026-10-18, with the alternative not taken;
**[O]** an owner's item, left open with the recommended option first.

Sources read: the plan's stage W2-8 (`SCRATCH/sjl-rest/w2vplan/plan.md:766-795`) and its readings PR-W2-4, -13, -16 to
-19, -30 (`plan.md:893-922`); bundle sjl-15-001's rule at the after tree (`/home/user/vm-w2`, tree `12cb6cfa`):
`decision-rule-area.md` (R0, blob `2ddc5203`, recomputed here) lines 80-81, 145, 156, 172, 195-198, 207-209, 236-237;
R16 (`-revised-2026-11-16.md`) items 6 and 7 (lines 146-164) and "How it reads" (lines 178-188); R16b lines 49-56 and
87-88; R30, R30b, R30c and the three window-2 files of 2026-12-04, -04b, -04c (none revises a control: each lists the
controls among what it does not change, e.g. 12-04 :233, 12-04b :254, 12-04c :236); the common rules' answers 35c,
37a-37c, 38a-38d (CR:110, :124-140); window 1's controls (`w1/brief-w1-13-controls.md`, `w1/w1-13-impl.md`, the
verifier's scripts `w1/ev/notes-c/verify-c/scripts/`; W1-8's own scripts are pruned in scratch, see section 11 item 2).

---

## 1. What binds, and in what order

- **This file and every script under `scripts/` are hashed together** (`notes-c/scripts.sha256`, with
  `scripts-hashed-at.txt`) **before any window-2 after output is seen**: [S] recommended. W2-5's after run was
  dispatched and W2-7's locked after runs had started when this revision was written, so the earlier aim (before W2-5's
  after dispatch and W2-7's first locked run) can no longer be met; what still can is that no shown text and no pick
  rule is written after an after report has been read. *Not taken:* the plan's minimum, "each with its 'shown' text
  predeclared and hashed before it runs" (plan.md:768), which would let the texts be written after W2-7's reports were
  seen. Before hashing, the session runs `tools/selftest.py` and `tools/flowtest.sh` once each, outside any lock and
  between locked runs, and lists their outputs with the hash (section 11 item 6). **[O] if the hashing slips** past
  any window-2 after output being seen: the [S] readings of sections 3 to 8 and 10 then become readings written after
  runs were seen and, by answers 35a-39d's precedent, go to the owner before W2-8 runs (recommended: ask them together,
  in one batch).
- **`scripts/paths.env` is the one file written later**, after W2-7, from `paths.env.template`: paths and SHA-256
  digests of W2-6's and W2-7's retained outputs and nothing else (no option, threshold or text any check reads). It is
  added to `scripts.sha256` before the first control runs, and every control checks each named file against its digest
  at its start (`ctl-lib-w2.sh` `check_inputs`).
- **Order:** B, S, K2, D1, D2, F (`run-all.sh`), each **one locked run of the bundle** through
  `SCRATCH/sjl-rest/s2/ev2/scripts/run.sh` (lock `/dev/shm/s2-gate.lock` from before the gate to the last step; PR-31;
  R0:80-81, "no other build, test or run on it while a run of this bundle is taken"). Everything inside a lock is a
  scripted step; nothing is typed by hand inside one. Between runs `run-all.sh` only reads the exit code. Nothing else
  runs on the machine while W2-8 runs; git reads (step 0) happen only between locked runs.
- **Where:** scripts in `SCRATCH/sjl-rest/w2/ev/notes-c/scripts/`; each control's outputs in
  `SCRATCH/sjl-rest/w2/ev/controls/<c>/` (W2-9 imports them to `B/w2/controls/`, PR-W2-13l). The scratch copies of K2,
  D1, D2 and F lie under `/home/user/w2-ctl-build/<c>/` (plan.md:780) in the dev form (the commit by `git archive`,
  without `docs/evidence/` but with `docs/evidence/sjl-13-001/inputs/`: plan.md:544; the bundle README's PR-5,
  README.md:809), one at a time, deleted at the run's end, never committed. Controls B and S need no tree: the tool and
  the corpus manifest come from the base by a two-file `git archive` into the control's `tools/` (`fetch_tool`).
- **The reverted builds** (K2, D1, D2, F) are taken at W2-7's own tree path (`W27_TREE`, `/home/user/w2-after-build/tree`
  as `w27-after.sh:46` names it) with W2-7's command (`dotnet build Broiler.VM.slnx -c Release --disable-build-servers
  -nologo`, the same `f_build` as `lib-w2.sh:76`), and compared with W2-7's arm A list
  (`ev/after/armA-binaries-in-tree.sha256`, `w27-after.sh:127`, the same listing form). [S] **The archive form differs**:
  W2-7 builds the full form, `docs/` included (`lib-w2.sh:54-62`, PR-5), the controls the dev form the plan names. No
  `*.csproj`, `*.props` or `*.targets` of the after tree names `docs/evidence/` (searched at drafting; the one `docs`
  item the compiler embeds is `src/Broiler.VM.Profile.JavaScript/docs/diagnostics/frontend-mapping.tsv`, present in
  both forms), so the slice compiler's binaries should not depend on the form; R-2 is the check, and an R-2 that differs
  stops the stage for the owner. *Not taken:* building the reverted tree in the full form (it would then not be the
  scratch copy reverted). W2-8's part 0 confirms the command, the form, the path and the list format against W2-7's
  scripts as they ran; a difference that could move the slice compiler's binaries is a stop before the first control.
- **Removal:** `finish` removes `/home/user/w2-ctl-build/`, removes `W27_TREE` only when that run moved its tree there,
  and removes `W27_TREE`'s parent only when that run made it (marker `.w2-8-made`, written only then) and it holds
  nothing else; `begin` refuses a `W27_TREE` that is not `/home/user/w2-<name>-build` or one level below it, or that
  lies under `/home/user/w2-ctl-build/`.
- **Disk:** before each archive, at least 8192 MiB plus the tree's size free (`archive_ctl`, lib.sh's floor); the
  in-lock sampler records the lowest point (answer 37c: a scripted step of the run, no build, test or run).

## 2. paths.env (filled after W2-7; paths and digests only)

| Name | What | Used by |
|---|---|---|
| `REPO` | a checkout holding `2e41affb` and `4e86bdb4` (read-only `git archive`, `ls-tree`, `rev-parse`) | all |
| `W26_BASE_RUN1` | W2-6's `--parse-corpus` run 1 at the base `2e41affb` (B1-B5, one worker): `{{W26_BASE_RUN1}}` | B, S, K2 |
| `W26_CENSUS_INPUTS`, `W26_CENSUS_TEST` | W2-6's two `--census` outputs (parse-1's inputs; the suite's `test/`): `{{...}}` | S |
| `W27_AFTER_RUN1` | W2-7's run 1 at the after commit `4e86bdb4` (part S's after run; part C's population): `{{W27_AFTER_RUN1}}` | K2 |
| `W27_ARMA_LIST` | W2-7's list of the slice compiler's binaries in its tree (`ev/after/armA-binaries-in-tree.sha256`, `w27-after.sh:127`, W1-7R's form): `{{W27_ARMA_LIST}}` | K2, D1, D2, F |
| `W27_TREE` | the path W2-7 built its tree at (`/home/user/w2-after-build/tree`, `w27-after.sh:46`; deleted by W2-7; must not exist; must match `^/home/user/w2-<name>-build(/<name>)?$`): `{{W27_TREE}}` | K2, D1, D2, F |

Each NAME but `REPO` and `W27_TREE` carries a NAME_SHA256 taken from W2-6's and W2-7's own hash lists.

## 3. Common handling (answers 35c, 37b, 37c, 38a; PR-W2-16)

- **Two kinds of step** (`ctl-lib-w2.sh`). `step` is answer 35c's: a step whose non-zero exit is a failure (a build, a
  `--parse-corpus` run, `sctl.py`/`diagcode-w2.py`/the tool's `control` mode) runs once more on the same binaries as
  `<label>-r35c` (outputs under the suffix `-r35c`), both kept and listed in `failures.txt`, and brought to the owner
  before judgement. `ans` is answer 37b's: a step whose exit is its answer (`compare-parse-corpus.py identity` exits 1
  by design when anything differs, `b4-join.py` likewise, a test run a control makes fail, a fuzz session that reports
  its finding) runs once and is read by the predeclared checks, never rerun automatically.
- [S] **A 35c rerun stops the control's measuring**, whether or not the rerun passed: no later step reads either
  output, no comparison is read, no check is evaluated and the control is not retaken; the revert is still made and
  checked (K2, D1, D2, F), the control exits 5, and `run-all.sh` stops before the next control. *Not taken:* going on
  with the rerun's output when it passes, which would leave a judged comparison resting on a step that failed once and
  make the choice between the two outputs a reading taken during the run.
- **A rerun never writes over a first run** (answer 38a; RN-ledger L3): every output name carries the suffix `$X`, which
  only `step` and `measure` set (W1-8's helper reset it, its fix 1). The two suffixes are distinct: `-r35c` for answer
  35c's rerun of a failed step, `-again` for the retaking of a control not shown; a label may carry both
  (`...-again-r35c`), never one twice. `one` refuses a label that already ran; `begin` refuses a control folder that
  exists.
- **"Shown"** is the exact list of checks under each control below, each written as a `PASS`/`FAIL` line in
  `shown-checks.txt`; a control is shown when every check passes. The checks read the tools' exact header lines (tool
  blob `46ecf364`, lines 512-536) or a `.trx`, never a console wording the SDK chooses (W1-8's B and D checks looked for
  the wrong text, answer 38a). `tools/selftest.py` ran these exact lines against the tool on synthetic reports only
  (section 11 item 6).
- **Not shown** (plan W2-8, "[O] on a control that does not show"): the control's run steps are taken once more on the
  same binaries to `-again` paths (answer 35c's form), both kept, the revert still made and checked, and the run exits
  6; `run-all.sh` stops before the next control and the stage reports to the owner with the options. The control is not
  changed to make it show. A failed revert check is handled the same way (exit 6).
- **Exit codes** (`final_rc`): 0 shown and reverted; 5 an answer-35c rerun was taken (and nothing gave 6); 6 not shown,
  or a revert check failed.
- **37c:** the in-lock disk sampler and the harness's own writes are no build, test or run; recorded per run.

---

## 4. Control B (part B, retaken on the window-2 base report; PR-W2-13)

**Rule.** R0:145: "controls: a copy of the base report with one artifact hash changed, one outcome flipped and one
diagnostic's code changed, which the comparison must report as three unclassified differences; retained with its
output". R0:156: "MET if and only if both runs of each window are complete, the control is reported as stated, and
every difference is in the class its window admits and is listed." Plan: "[S] PR-W2-13: a copy of the **window-2**
base report ..." (plan.md:773, :903).

**What it edits.** No code. A copy of W2-6's base run 1 (`W26_BASE_RUN1`): `compare-parse-corpus.py control` (the
tool's own mode, unchanged: the first accepted B1 bytecode compilation's hash, its last hex digit, and the second
accepted B1 bytecode compilation flipped to a refusal with no diagnostic), then `diagcode-w2.py` (the first refused B1
bytecode compilation with a diagnostic: its first diagnostic's code becomes 2101, or 2102 where it was 2101). Each
writes its note as a comment line before the column line. Tool and manifest from the base by a two-file `git archive`
(`fetch_tool`; no tree); the tool's blob must be `46ecf364` (checked; it is that blob at the tools commit, the base and
the after tree).

**What it compares.** `compare-parse-corpus.py identity W26_BASE_RUN1 COPY --manifest M --no-census --out ...`.

**Shown** (all of):
- B-1: identity exits 1.
- B-2: the line `# incomplete 0 (crashed, or not compiled outside reading 2, on either side)`.
- B-3: the line `# differences 3, every one unclassified until the bundle lists it with a class`.
- B-4: the line `# by sub-population B1 3, B2 0, B3 0, B4 0, B5 0`.
- B-5: the line `# by what differs outcome 1, artifact 1, diagnostics 1, note 0, bindings 0, messages 0, specifiers 0`.
- B-6: exactly three data rows, each with status `unclassified`.
- B-7: the three rows' keys are the three compilations the two notes name.

**Revert.** None (no code change). The copies and the identity output are retained (`control-mode.tsv.gz`,
`part-b-control.tsv.gz`, `part-b-control-identity.tsv.gz`).

**35c/37b.** `control`, `diagcode-w2.py`: `step` (a failure stops the control, exit 5). Identity: `ans` (its exit 1 is
its answer). Not shown: section 3.

## 5. Control S (part S, R0:172)

**Rule.** R0:172: "controls: a copy of the window-2 base report with two bindings of one accepted input's table
swapped, one refused input's message changed, and one census line changed, which the comparison must report as three
differences; retained with its output". R16b:87-88: "**Part S's control is unchanged.** A swapped binding, a changed
message and a changed census line in a copy of the window-2 base report must still be reported as three differences;
none of them is a listed input's class." R16b:56's MET line: "the control is reported as stated".

**What it edits.** No code. `sctl.py` makes a copy of W2-6's base run 1 and of W2-6's census over parse-1's inputs:
1. **Bindings:** the first accepted B4 compilation (report order) outside the lists below whose binding table holds two
   entries differing in name or kind: its first entry and the first later entry differing from it exchange their
   names and kinds, each slot staying in place (the table stays in slot order; two bindings have swapped slots). Hash
   and length untouched, so the tool reports it as `bindings` (tool lines 434-436).
2. **Message:** the first refused B4 compilation outside the lists whose diagnostics are all the admission's own codes
   (2104 ConstructOutsideManifest, 2204 of row RS4, 2206 of row RS3; R16b:54 reads a moved RS3/RS4 refusal as a
   regression, answer 43c reads an admission-only list as no class R) and whose first message holds an ASCII letter
   outside an escape: that letter becomes `x` (`y` where it was `x`). Diagnostics column untouched, so the tool reports
   it as `messages` (tool lines 443-445).
3. **Census line** [S]: the first line, `# broiler.javascript.slice construct census over N files` (the census's
   header, which counts files read: metadata, not a construct-count line), reads N+1. No parse moves it, so it is no
   line of class C's kinds (R16b:52); `sctl.py` refuses if the admitted list's census-inputs rows hold it. *Not taken:*
   the first per-construct count line that the admitted list's census-inputs rows do not name, which is nearer the
   census's own content but is a line of a kind class C names (R16b:52, "a per-construct line"). Answer 55c (asked
   after this draft was first written) reads a census move per pool for W2-9's judgement of the after run; it does not
   reach this control, whose shown check S-6 reads the tool's `DIFFERS` line, not a class (R16b:87-88: the control
   "must still be reported as three differences").

**The list** [S]: the picks skip every B4 input of the dated file 2026-12-04c's admitted list
(`decision-rule-area-revised-2026-12-04c-admitted.tsv.gz`, the union of 12-04's and 12-04b's with 12-04c's rows; taken
from the after commit by `git archive`), so that no change falls on an input a dated file admits by row. W2-6b's
listing is not read: classes H and R admit no binding-table move of an input accepted at both commits (R16b:50-51,
"whose binding table and artifact ... are unchanged"; class R's inputs are refused at both commits), and class R takes
no refusal whose codes are the admission's (R16b:51, "and not ConstructOutsideManifest"; answer 43c), so pick 1 and
pick 2 cannot fall in a class the listing holds, and "none of them is a listed input's class" (R16b:88) holds by
construction. *Not taken:* (a) also skipping every input W2-6b's listing names, through an extraction step drafted
and hashed now (review finding 4: the first draft named such a step without drafting it; reading the listing's format
would mean reading W2-6b's output, which this drafting stage does not do); (b) the first compilations in report order
whatever the list holds, relying on R16b:87-88's own words.

**What it compares.** `compare-parse-corpus.py identity W26_BASE_RUN1 COPY --manifest M --census W26_CENSUS_INPUTS
CENSUS_COPY --census W26_CENSUS_TEST W26_CENSUS_TEST --out ...` (part S's comparison, both census pairs, one changed).

**Shown** (all of):
- S-1: identity exits 1.
- S-2: the line `# incomplete 0 (crashed, or not compiled outside reading 2, on either side)`.
- S-3: the line `# differences 2, every one unclassified until the bundle lists it with a class`.
- S-4: the line `# by sub-population B1 0, B2 0, B3 0, B4 2, B5 0`.
- S-5: the line `# by what differs outcome 0, artifact 0, diagnostics 0, note 0, bindings 1, messages 1, specifiers 0`.
- S-6: a line beginning `# census 1 DIFFERS from line 1 (`.
- S-7: a line beginning `# census 2 identical, byte for byte (`.
- S-8: the two data rows are the two compilations `sctl.py`'s note names, each `unclassified`, shape `B4`.

**"Three differences"** [S]: read as the two B4 rows the tool counts in `# differences` plus the census pair it reports
`DIFFERS` (the tool counts census differences apart from rows, tool lines 495-504 and 522; it is frozen as the tools
commit holds it). *Not taken:* requiring `# differences 3`, which this tool cannot print for a census change.

**Revert.** None. Retained: `part-s-control.tsv.gz`, `census-inputs-control.txt`, the identity output, the admitted
list's digest (`tools/admitted.txt`; R12-04c:218 names its bytes' SHA-256 `e9904a4d...`).

**35c/37b.** `sctl.py`: `step`. Identity: `ans`. Not shown: section 3.

## 6. Control K2 (part C at window 2; PR-W2-4, PR-W2-17)

**Rule.** R0:195: "K2, a scratch copy of the window-2 after commit in which the slice lowering allocates its slots from
an unseeded shuffle - run 1 against run 2, or the two compilations of run 3, must differ, and part S's comparison must
report a binding-table difference; each reverted, and the revert checked". R0:198: "... and both controls fail as
stated and pass after their revert." R16:180-183: K2 "must still make part S's comparison report a binding-table
difference, which shows that the member reads the allocation the lowering makes and not a copy of the base's." Plan
PR-W2-17: "The shuffle inside PR-W2-4's one allocation, unseeded. The revert is checked by binaries equal to W2-7's arm
A list and part C's two rows passing (38d's form)."

**What it edits.** `scripts/patches/k2.diff` against
`src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs` at the after tree: member
`SliceModelSemantics.Allocate(Sem.SemanticModel)` (the one allocation, lines 207-244; reading PR-W2-4), whose return
`new SliceAllocation([.. table], seen, lexical)` becomes: a permutation of `0..table.Count-1` shuffled by
`System.Random.Shared.Shuffle` (unseeded), applied to every slot: the table rebuilt in the new slot order, each `var`
name's slot in `seen` and each lexical declaration's slot in `lexical` mapped through it. `SlotOf` (what the lowering
reads) and `Table` (what `SliceCompilation.Bindings` answers, `SliceSourceCompiler.cs:280-284`) move together; the
completion slot (`Table.Length`) and the local count are unchanged. Applied with `patch -p1`, reverted with `patch -R`.

**What it compares.** On the patched build: `--parse-corpus` B1-B5 run 1 and run 2 (`--workers 1`) and run 3
(`--twice-concurrent`), as part C's configuration takes them (R0:194); `--checks --verbose` (data). Then:
- `b4-join.py determinism K2-run1 K2-run2 K2-run3 --population W27_AFTER_RUN1` (part C's window-2 population, "every
  input part S's after run accepted in B4", R0:193, and its four hashes and four binding tables, R0:196);
- `compare-parse-corpus.py identity W26_BASE_RUN1 K2-run1 --no-census` (part S's comparison, base against the patched
  after build) and the same against `W27_AFTER_RUN1` (data);
- `b4-join.py tables W26_BASE_RUN1 K2-run1` and `tables W27_AFTER_RUN1 K2-run1`;
- the tool's own `determinism` over the three K2 runs (B1 and B3 only; data: the wide path is not moved by K2).

**Shown** (all of):
- K2-1: `b4-join.py determinism` exits 1.
- K2-2: its line `#   of which run 1 and run 2 differ N` or `#   of which run 3's two compilations differ N` has N of
  at least 1 (R0:195's "or").
- K2-3: **data, not a check** (review nit 6). Identity of the base against K2's run 1 and its line `# B4 differences N
  (no class admits one)` are recorded in `shown.txt`. The base against any after build already differs in B4 through
  the listed classes and the dated files' rows, so this count cannot fail because of K2.
- K2-4: `b4-join.py tables` of the base against K2's run 1 exits 1 and its line `# B4 compilations accepted on both
  sides whose binding table differs N` has N of at least 1 (the rule's own "part S's comparison": base against after).
  Like K2-3 it may hold without K2, since dated-file rows may already move a table; it is kept because it is the
  rule's comparison, and K2-5 carries the discrimination.
- K2-5 [S]: the same line of `tables` of W2-7's after run 1 against K2's run 1 has N of at least 1, so the
  binding-table difference is K2's and not a window-2 difference already in the after run; this is the check that
  carries R16:180-183's "the member reads the allocation the lowering makes". *Not taken:* K2-4 alone.
- K2-6: the patched build compiled (exit 0, no `error CS`) and run 1 completed (exit 0).

**Why `b4-join.py`** [S]: the bundle's tool cannot report either thing at B4. Its `identity` reports a B4 row's
`bindings` only when hash and length are equal (tool lines 431-436), and K2 moves both, so its rows read `artifact`;
its `determinism` takes its population from B1 and B3 only (tool line 563). `b4-join.py` reads the reports through the
tool's own reader (`Report`, `owed`, `held_to`, loaded from the archive's copy of blob `46ecf364`) and adds only these
two joins. *Not taken:* (a) reading `identity`'s B4 `artifact` rows as part S's binding-table difference (they do not
show that the member reads the lowering's allocation, which is what R16:180-183 asks the control to show); (b) changing
the frozen tool.

**Revert and its check** (PR-W2-17; answer 38d's form), made whatever the measuring gave: `patch -R`; R-1 the tree's
file list (bin/obj excluded) equals the clean archive's; the reverted tree moved to `W27_TREE`, bin/obj removed, built
as W2-7 built (`dotnet build Broiler.VM.slnx -c Release --disable-build-servers -nologo`, section 1); R-2 its slice
compiler's binaries list equals `W27_ARMA_LIST`;
`--checks --verbose` on the reverted build: R-3a a line matching `^ok +the wide lowering is deterministic(:|$)` and
R-3b a line matching `^ok +the wide lowering declares lexical names in source order(:|$)`. Part S's comparison is not
rerun after the revert (PR-W2-17's alternative not taken).

**35c/37b.** Build, runs 1-3, reverted build, reverted `--checks`: `step`; a 35c rerun of the patched build or of a
run stops the measuring (no comparison read, no retaking), the revert and its check are still made, exit 5; a 35c
rerun of the reverted build leaves R-2 and R-3 unread (they fail, exit 6). `--checks` on the patched build, every
comparison: `ans`. Not shown: the three runs and comparisons once more on the same binaries to `-again` paths, then
the revert, exit 6.

## 7. Controls D1 and D2 (part D; PR-W2-19)

**Rule.** R0:207 as R16 item 6 (R16:146-151) revised it: "the type SliceParser declared again, with one of its deleted
members, in a scratch copy of the window-2 after commit, and the positional record SliceIdentifierReference declared
again in a second scratch copy of the window-2 after commit"; R16:163-164: "'both controls are refused' reads 'every
control is refused'". Plan PR-W2-19: "Two scratch copies of the after commit, each built and its architecture tests run
once; 'shown' means I5 refuses each, by the predeclared message text."

**What it edits.** A new file in the compiler project of its own dev-form archive (diffs against `/home/user/vm-w2`
in `scripts/patches/`, the files beside them):
- D1: `src/Broiler.VM.Profile.JavaScript.Compiler/ControlI5SliceParser.cs`: `internal sealed class SliceParser` with
  the member `Diagnostics` (`IReadOnlyList<SliceSourceDiagnostic> Diagnostics => []`), a member SliceParser declared
  at the window-2 base (`{{SliceParser.cs line at 2e41affb, confirmed by step 0; :87 in an older checkout}}`), typed
  with a kind the after commit still declares (`SliceSourceDiagnostic`, `SliceSourceDiagnostics.cs:374`).
- D2: `.../ControlI5SliceIdentifierReference.cs`: `internal sealed record SliceIdentifierReference(SliceSourceSpan
  Span, string Name);`, its parameters as the base declared them (`{{SliceSyntax.cs line at 2e41affb}}`), without its
  deleted base type `SliceExpression`; `SliceSourceSpan` is kept and internal (`SliceSourceDiagnostics.cs:442`).
The register holds both by type (`retired-members.json`, rows `...Compiler.SliceParser` and
`...Compiler.SliceIdentifierReference`, milestone SJL-15.4; checked by the script). I5 reports a type declared
directly in a namespace by its own name (`I5RetiredDuplicatesRuleTests.cs:151-157`); neither file declares a
registered member, so each should give one violation (data, not a check).

**How it is built** (review finding 2; PR-W2-19 "each built"): the copy with the control file is built whole,
`dotnet build Broiler.VM.slnx -c Release --disable-build-servers -nologo` (`step build`), before the tests. `dotnet
test` of the architecture test project alone would not compile the control file: that project references no profile
assembly (`Broiler.VM.Architecture.Tests.csproj:73-76`; rule A11, :40-42) and I5 reads the sources through Roslyn
(`I5RetiredDuplicatesRuleTests.cs:45-47`, :111). Window 1's D took the same `dotnet test` alone (`v-d.sh:3`, :12), so
its control file was never compiled either (information for the session; it changes no window-1 reading here).

**What it compares.** `dotnet test src/tests/Broiler.VM.Architecture.Tests -c Release --no-build --filter
FullyQualifiedName~I5RetiredDuplicatesRuleTests` with `BROILER_RULE_MESSAGES` and a `.trx` (read by `trx.py`).

**Shown** (each of D1, D2, all of):
- D-1: the solution build exited 0 with no `error CS` in its output (`logs/build.out.txt`).
- D-2: the trx result of `...I5RetiredDuplicatesRuleTests.I5_No_Retired_Member_Is_Declared_Again` is `Failed` and its
  message contains `Assert.Empty() Failure`.
- D-3: that message contains `"src/Broiler.VM.Profile.JavaScript.Compiler/Control` (the 50 characters of the violation
  xUnit prints, as at window 1; the type's name lies past them; the count of elements printed is recorded as data).
- D-4: `...I5_A_Retired_Member_Declared_Again_Is_Reported` is `Passed`.
- D-5: exactly two I5 tests ran.

**Revert and its check** (window 1's form; R0 names none for part D), made whatever the measuring gave: the file
removed; R-1 file list equals the clean archive's; R-2 the reverted build at `W27_TREE` gives binaries equal to
`W27_ARMA_LIST`; R-3 both I5 tests `Passed` with `--no-build`.

[S] **"its architecture tests run once"** read as the I5 tests by filter, as W1-8 and sjl-13-002's I5 controls ran
them. *Not taken:* the whole architecture suite, which would also fail rules a scratch file trips that are not I5
(assurance annotations, generated artefacts) and blur which rule refused it.

**35c/37b.** The build of the copy with the control file: `step` (a compile error or any failure takes its 35c rerun
and stops the control before the tests, exit 5; the revert and its check are still made). The test run: `ans` (its
exit 1 is the control's answer). Reverted build and reverted tests: `step`. Not shown: the tests once more with
`--no-build` on the same build to `-again` paths, then the revert, exit 6.

## 8. Control F, window-2 half (part F; answer 38b; PR-W2-18)

**Rule.** R0:236: "controls: a scratch copy of the window-1 after commit in which the lowering throws on one model fact
the wide seeds reach, and one of the window-2 after commit in which the slice static semantics throws on one model fact
the slice seeds reach; each session must report a finding under its control; reverted, and each revert checked".
R0:237: "... both controls are reported as stated." Answer 38b (CR:132-134): "wide session under the window-1 control,
slice sessions under the window-2 one". Plan PR-W2-18: "... throws on one model fact the slice seeds reach (for example
a `Global` resolution) ... Shown if the slice sessions report a finding (38b). The wide sessions are data".

**What it edits.** `scripts/patches/f-slice.diff` against `SliceStaticSemantics.cs` at the after tree: member
`SliceStaticSemantics.Validate(ProgramNode, Sem.SemanticModel, IReadOnlyList<Token>)` (lines 86-90, the slice static
semantics' one entry, called only from `SliceSourceCompiler.cs:273`) throws `System.InvalidOperationException` when
`model.FactsOf(tree).IsStrict` (row FF1), before calling `SliceModelSemantics.Validate`.

[S] **The fact: strictness**, as window 1's control threw on the same fact (`FactsOf(program).IsStrict`, W1-8). Every
session alternates the script and module goals (`SourceFuzzing.cs:525`, :538), and every module-goal unit the library
accepts is strict, so each of the four sessions reaches it within its first iterations. *Not taken:* the plan's example,
a `Global` resolution in `Unresolvable` (`SliceStaticSemantics.cs:1320-1330`): the same kind of control, but whether
each of four 2000-iteration sessions reaches one is not known before a run, and a session that misses it would leave
the control not shown.

**What it compares.** On the patched build: the four slice sessions `--fuzz src/tests/corpus/js-1/source --seed S
--iterations 2000`, S = 1 to 4 (part F's configuration, as W1-6R/W1-7R ran them), and the wide session `--fuzz-wide
src/tests/corpus/parse-1 --seeds docs/evidence/sjl-13-001/inputs/fuzz-seeds.txt` (data, 38b). A session stops at its
first finding and retains the mutant under `src/tests/corpus/js-1/js-1-source-fuzz-findings/` (`SourceFuzzing.cs:573-585`),
which the script moves out of the tree.

**Shown** (all of):
- F-1: each of the four slice sessions exits 1.
- F-2: each prints exactly one line matching `broiler-js-source-fuzz: FINDING at iteration [0-9]+ of seed S: the front
  end threw InvalidOperationException instead of answering` (S its seed).
- F-3: each retained exactly one `source-fuzz-seedS-iteration*.js`.
- F-4: the patched build compiled (exit 0, no `error CS`).

**Revert and its check** (R0:236; window 1's form), made whatever the measuring gave: `patch -R`; R-1 file list equals the clean archive's; R-2 the
reverted build at `W27_TREE` gives binaries equal to `W27_ARMA_LIST`; R-3 each of the four slice sessions on the
reverted build exits 0 and ends `broiler-js-source-fuzz: no finding`.

**35c/37b.** Sessions under the control and on the reverted build: `ans` (a finding is a session's answer). Builds:
`step` (a 35c rerun of the patched build stops the control before the sessions, exit 5; the revert and its check are
still made). Not shown: the four slice sessions once more on the same binaries to `-again` labels, then the revert,
exit 6.

## 9. Parts E and G; part A; the verifier

- **E and G: none at window 2** (plan.md:778). E's population is the window-1 base's (R0:217-218); G was taken at window
  1 only (R0:245-247), and answer 39a's twin hashes are a record step of W2-6/W2-7 (PR-W2-14), not a control.
- **Part A's import and C4 re-runs are W2-8b**, a separate stage (plan.md:782-789), not drafted here.
- **Verifier (PR-W2-30):** an independent verifier retakes each control in its own locked runs with its own scripts
  (window 1's `verify-c` form: fresh archives under other tree names, outputs under `notes-c/verify-c/out/`, compared
  with W2-8's retained copies by masked byte comparison). Drafted in the brief, not here.

## 10. Where the plan's text and the rule's text differ, and what this draft does

1. **K2's "part S's comparison must report a binding-table difference"** (R0:195; plan.md:775) cannot be read off the
   bundle's tool: its `identity` reports B4 `bindings` only where the artifact is unchanged, and K2 changes both.
   The draft adds `b4-join.py tables` and reads the rule's "part S's comparison" as part S's comparison line (R0:173:
   "the artifact hash, the binding table ... each byte for byte"), which names no tool. [S], flagged.
2. **Part C's window-2 population and "the four binding tables"** (R0:193, :196) are outside the tool's `determinism`
   (B1/B3 only). The plan (W2-7, plan.md:749) says part C "reads" them but names no comparison. K2's run 1/run 2
   check uses `b4-join.py determinism`; **the same script is what W2-7/W2-9 need for part C itself** (section 11, open
   problem 1).
3. **Part S's "three differences"** (R0:172; R16b:87-88): the tool prints two rows plus a census `DIFFERS` line. [S]
   reading in section 5.
4. **R16b:87-88's "none of them is a listed input's class"**: the plan's row (plan.md:774) does not say how the picks
   avoid the lists; the draft excludes the dated files' admitted inputs, shows by the classes' own words that neither
   pick can fall in a class W2-6b's listing holds (section 5), and picks a census line no class C kind covers ([S]).
5. **K2's "pass after their revert"** (R0:198) and "the revert checked" (R0:195): the plan reads both by answer 38d's
   form (PR-W2-17), which the owner gave for K1 after K1 ran; the draft applies it to K2 before any K2 run, as the plan
   says ([S], PR-W2-17).
6. **Part F's revert check**: R0:236 asks for one ("each revert checked"); the plan's table names none for F. The draft
   takes window 1's form (file list, binaries against arm A, the sessions on the reverted build report no finding).
7. **Part F's fact**: the plan's example is a `Global` resolution; the draft takes strictness ([S], section 8).
8. **Part D's "architecture tests run once"** (PR-W2-19) against R16:146-151, which asks only that each control be
   refused: the draft runs I5's tests by filter ([S], section 7). R0:207's original words ("a re-added deleted member
   of SliceParser") are superseded by R16 item 6; the draft follows R16.
9. **Part D's revert**: neither the rule nor the plan asks for one; the draft takes window 1's.
10. **Plan.md:768 "hashed before it runs"** against this item's "before any after run is seen": section 1 takes the
    earlier time ([S]) and makes the later one an [O] point if it slips.
11. **PR-W2-19's "each built"** against window 1's form: window 1's D ran `dotnet test` of the architecture project
    alone, which never compiles the compiler project; the draft builds the solution first (section 7), as PR-W2-19's
    words ask.
12. **The archive form of the scratch copies** (plan.md:544, :780: the dev form) against W2-7's full form (PR-5),
    which R-2 compares binaries with: section 1 keeps the plan's dev form ([S]) and lets R-2 show any effect.
13. **Answers 55a-55c** (asked 13:08:22Z, after the first draft) settle W2-9's readings of the listing's classes; none
    changes a control. Section 5 notes why 55c's per-pool census reading does not reach control S.

## 11. Open items the drafting stage could not close (for W2-8's step 0 or the session)

1. **Part C at window 2 needs a predeclared B4 comparison** for W2-7's runs 1-3 (population B4, four hashes, four
   binding tables), which the tool does not make. `b4-join.py determinism` is that comparison; recommended: hash it
   before W2-7 and add it to W2-7's predeclared data steps (or to W2-9's judgement readings, PR-W2-21), so part C's own
   reading is not written after the runs.
2. **Window 1's own control scripts are pruned in scratch** (`w1/ev/notes-c/scripts/*.pruned`: `ctl-lib.sh`,
   `c-b.sh`, `c-k1.sh`, `c-d.sh`, `c-f.sh`, `wrapc.sh`, `diagcode.py`, `patches/*`); each stub names its blob in
   `82990052` (`docs/evidence/sjl-15-001/stages/w1-8-controls/scripts/`). These drafts were rebuilt from the verifier's
   unpruned scripts and the judged runs' `lib.sh`. Part 0 recovers the originals by `git cat-file` between locked runs,
   diffs them against these drafts, and records where `diagcode.py` does what `diagcode-w2.py` says; the hashed draft
   stays the script that runs (a difference that would change what a control shows is a stop).
3. **Lines at the base**: D1's `Diagnostics` and D2's record are read from an older checkout
   (`/home/user/Broiler.VM`, files of 2026-11-10: `SliceParser.cs:87`, `SliceSyntax.cs:92`); step 0 confirms both at
   `2e41affb` by `git show` and fills the two `{{...}}` above.
4. **Not compiled**: the patches were dry-run against a copy of the after tree's file (`patch --dry-run`, and K2's
   apply-and-revert restores it byte for byte) but never built; the first build is W2-8's, inside its lock. A compile
   error fails the build step, which takes its 35c rerun and stops the control (exit 5; the revert and its check are
   still made) and goes to the owner; it is not fixed inside the lock.
5. **W2-7's build, form and names**: as W2-7's scripts read at this revision (section 1): the same build command
   (`lib-w2.sh:76`), the full archive form (`lib-w2.sh:54-62`; the controls use the dev form, [S]), the tree
   `/home/user/w2-after-build/tree` (`w27-after.sh:46`) and the arm A list `ev/after/armA-binaries-in-tree.sha256` in
   W1-7R's form (`w27-after.sh:127`). W2-8's part 0 confirms all four against the scripts as W2-7 ran them (hash list
   of `ev/notes/scripts/`) before filling `paths.env`; a difference that could move the slice compiler's binaries is a
   stop before the first control.
6. **Self-tests**: `tools/selftest.py` ran once at 12:31:49Z-12:34:53Z, before the revision, on synthetic reports
   (its outputs in `tools/selftest-out/` are those of the pre-revision helpers; the revision changed `sctl.py`'s
   option handling and note text only, and no Python helper's picks or the tool's lines). It ran while a locked run of
   the bundle may have been taken: the brief's [O] item in answer 37c's form. `tools/flowtest.sh` (the shell flow on
   stubs: 35c stop, `-again` retaking, the tree removal rules) is drafted and not run. Recommended: the session runs
   both once, outside any lock and between locked runs, before hashing, and lists their outputs with the hash; any
   failure changes the scripts before hashing, not after.
