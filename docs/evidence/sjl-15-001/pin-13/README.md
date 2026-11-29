# Bundle SJL-15-001, `pin-13/`: the pin commit's listing for JSD-0083's decision D30 and its before and after runs

**Filed:** 2026-11-29, by this family's pin commit, on the branch `vm-pin-2026-11-29`, before it merges. **What it is:**
the pin commit's checks, taken at no base or after commit. **It is not a run of this bundle's rule and decides nothing**
([`decision-rule-area.md`](../decision-rule-area.md): "A run at any other commit, a "before" output taken at the rule
commit among them, is not a run of this rule and decides nothing."). Nothing here is a verdict, and nothing is accepted.

**The pin commit**, as the rule names it, is "the default-branch merge that admits the version of the shared stream that
carries the model, as the owner published it (JSD-0083's decision D30), and moves this family's vectors pin to the
corpus revision that carries the `semantics` vectors (decision D61)". This branch's merge is that commit: it admits the
shared stream's `0.1.0-preview.13`, published to nuget.org on 2026-11-28 from Broiler.JS `cc69a455` by its Publish
shared libraries workflow, run 46133866748, on the owner's answer of 2026-11-27, and moves the vectors pin from corpus
revision 39 (Broiler.JS `e4b6b49e`) to corpus revision 44 at Broiler.JS `cc69a455`, whose `conformance/vectors` is the
tree of revision 44's merge `8b1fa311`.

## 1. The listing, for JSD-0083's decision D30

[`listing.md`](listing.md) lists every source change from `0.1.0-preview.11` (`e4b6b49e`) to `0.1.0-preview.13`
(`cc69a455`): the three unchanged packages' empty diffs, the Frontend's changes per model commit and per file, and the
build inputs outside the package folders as Broiler.JS's stage 9 labels them, with the raw `git` outputs beside it in
[`raw/`](raw/). It is filed for JSD-0083's decision D30's check at SJL-15's re-pin, "to be named later by SJL-15's
cut-over record", in the owner's words below; and the build inputs outside the package folders are read as no source
diff, on the same answer. The other paths the range changes, which stage 9's listing does not label (among them
Broiler.JS's `docs/`, by far the largest part of the range), are listed there and not read.

**The owner's answer of 2026-11-29**, the owner's own and not one taken under the owner's direction of 2026-10-18.
Asked: "Broiler.VM's pin commit (moving the four Broiler.ECMAScript packages from 0.1.0-preview.11 to the published
0.1.0-preview.13) stops at JSD-0083's decision D30. D30 requires that the Frontend's syntax-half diff since preview.11
be empty, or that each change be "listed in SJL-15's cut-over record and classified by SJL-15's rule here as a
correction by row". All of the Frontend's 13 changed files (+5295/−135) come from SJL-15.2's ten model commits. Several
of them touch syntax-half files, such as DeclarationsWalk.cs and DeclarationTables.cs. None has a correction row,
because they are additions behind the off-by-default BuildSemanticModel switch, not corrections. SJL-15's cut-over
record does not exist yet. Algorithms, Intl and Generation are unchanged. Broiler.JS's part B readings say that with the
switch off nothing moves, but those are the session's readings taken after runs were seen. So how to read D30 here is
yours. How should the pin commit proceed?" Chosen: "Off-switch reading (Recommended)": "Your ruling, recorded as yours.
The pin commit itself files a listing of every Frontend change (per commit and file), to be named later by SJL-15's
cut-over record. D30's syntax-half check then counts as satisfied for changes that move no parse answer with the model
off, on Broiler.JS's part B and the pin commit's own before/after runs (any moved answer stops the move). The build
inputs outside the package folders are read as no source diff. No rule or decision text changes." Not chosen:
"Correction rows first", "Hold the pin" and "Pin the Frontend later".

**Broiler.JS's part B**, at the ten model commits, in its bundle `sjl-15-001`'s README at `cc69a455`: "**part B read MET
on the retained runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`,
`56272150fe23725a0e70978fb18e3c25f2548548`, `4d8aa93ad5023017b66534feb248c4c16f59bf6e`,
`84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`, `30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`,
`2c48beb1e332dd7c9fa1577705ed5458b5686c1f`, `950bea8f315aa5f10d4b251a7d39ed7658912512`,
`159fd811f74d0f43e7ed7327081267a96f8f1196`), limited to them; the part's verdict waits for the last model commit before
the base.**", taken "as recommended under the owner's direction"; and of stage 8's runs, "**Both runs are complete and
identical in every field**" and "The `--dump` output and P's and K's answers are identical at both commits." Its part B
is "admitted difference classes: none" and "MET if and only if, at every model commit after W2, both runs are complete
and identical in every field, and the commit's CI run of every test project passed" (its `decision-rule.md`). Those runs
parse through Broiler.JS's parser with the model off; nothing under its `Broiler.JS/` sets
`ParseRequest.BuildSemanticModel`.

**This family's before and after runs** are section 2's. They were taken locally from clean `git archive` trees of the
tools commit `0ef50e22`, the base, and of this branch's `99213fc8`, the package move and the pin move, behind the
session's idle gate, one at a time: nothing moved but the vectors report, which moves with the pin (section 2).

**The reading, the owner's (the answer above):** D30's syntax-half check counts as satisfied for the Frontend's changes
from `0.1.0-preview.11` to `0.1.0-preview.13`, which move no parse answer with the model off, on Broiler.JS's part B and
these runs; the build inputs outside the package folders are no source diff; and the listing is to be named later by
SJL-15's cut-over record. That is D30's check as the owner's answer reads it, and nothing else is read as met. No rule
or decision text changes. Broiler.JS's part B readings are the session's, taken under the owner's direction, and its
verdict waits, by its own words, for the last model commit before the base; the owner's answer reads D30's check on them
as they stand.

## 2. The before and after runs

**How they were taken.** Each side is one script, run behind the lock and idle gate the session's runs share, one run at
a time, with at least 8 GiB free before the build: a clean `git archive` of the commit (the retained compressed reports
`*.gz` of bundles `sjl-12-001`, `sjl-13-001` and `sjl-13-002` left out for disk space, and nothing else), the pinned
test262 suite extracted from the tree's own archive and checked against `test262.pin`'s digest, a Release build of
`Broiler.VM.slnx` with `--disable-build-servers`, and then, on that build: the full test suite; the engine-level vectors
runner on the tree's pin; the slice compiler's `--checks --verbose`; its `--parse-corpus` over parse-1's manifest,
sub-populations B1 to B5, `--workers 1`, and both `--census` runs; the front end's mapping check; and test262 locally on
the wide manifest in both forms, `--jobs 4`. After every step `tar -d` found the tree as the archive wrote it. The
outputs are retained outside this repository, but for the vectors runs, which are here; these are the pin commit's
checks, not runs of the rule.

| Answer | Base, `0ef50e22` | Head, `99213fc8` | Compared |
|---|---|---|---|
| Release build of `Broiler.VM.slnx` | 0 warnings, 0 errors | 0 warnings, 0 errors | the same |
| Full test suite | contract 473 of 473, architecture 393 of 393 | contract 473 of 473, architecture 392 of 393: N37 alone fails, the package baseline then still JS-10-017's | N37 passes once bundle JS-10-018 is committed, as at #205's move: at `a64b579a`, contract 473 of 473 and architecture 393 of 393, every outcome the base's (below) |
| `--parse-corpus`, B1 to B5, `--workers 1` | one report | one report | byte for byte the same, compressed and not; `eng/compare-parse-corpus.py identity`: 0 differences of outcome, artifact, diagnostics, note, bindings, messages or specifiers in any sub-population |
| `--census`, parse-1's inputs and the test262 suite | two outputs | two outputs | each byte for byte the same |
| `--checks --verbose` | 724 passed, 3 not run on this machine | 724 passed, 3 not run on this machine | every row the same, the log differing only in timings and stack addresses once they are masked |
| Front end's mapping check | passes, E1 to E14 | passes, E1 to E14 | the same output; with `--broiler-js` it cannot read its catalogue's commit `b1ac1b8a` from the local Broiler.JS clone at either side, the same refusal; the catalogue and stage table it names are byte for byte the same at Broiler.JS `cc69a455` |
| test262, wide manifest, bytecode | 100,420 pass, 144 fail, 44 exhausted, 1,134 skipped; 705.7 s | the same totals; 679.6 s | every verdict the same; 2 exhausted variants spend their allowance on fuel at one side and on the wall clock at the other |
| test262, wide manifest, native | 100,386 pass, 178 fail, 44 exhausted, 1,134 skipped; 825.9 s | the same totals; 848.8 s | every verdict the same; 6 exhausted variants spend their allowance on fuel at one side and on the wall clock at the other |
| Vectors runner | revision 39: 111,157 vectors, 111,096 match, 61 classified, 0 unclassified | revision 44: 111,377 vectors, 111,312 match, 65 classified, 0 unclassified | section 3 |

**The exhausted variants.** Where the two whole runs of a form differ, they differ only in which allowance an exhausted
variant spends first, fuel or the five-second wall clock, the verdict being `Exhausted` at both, as #205 recorded at the
move to `0.1.0-preview.11`. A partial re-run of the head's build over the three directories that hold them moves one
variant of the bytecode form and four of the native form between the two allowances against the head's own whole run,
two of the native ones variants the two whole runs agree on, and gives no verdict otherwise
([`test262-exhausted-dimension.txt`](test262-exhausted-dimension.txt)): it is which of two ceilings a busy machine
reaches first, not an answer that moved. The one other row that differs,
`test/language/import/import-attributes/json-invalid.js` in the module form, passes at both, and its detail names the
suite's directory, which differs by name between the two sides.

**The suite at the head.** Taken again at `a64b579a`, this branch's head then, with bundle JS-10-018 committed, on
2026-11-29 from 20:14Z: a clean `git archive` of it (tree `f075067021e553b36db08bae7081fce11f2bf261`, the same three
bundles' `*.gz` left out), behind the same gate with at least 8 GiB free, a Release build of `Broiler.VM.slnx` with
`--disable-build-servers` and then the full test suite on that build. The build: 0 warnings, 0 errors. The suite:
contract 473 of 473 and architecture 393 of 393, the 17 results of rules I1, N10, N37 and I6 among them, every one
passed; read test by test from the two runs' trx files, each of the 866 outcomes is the base's, and the one outcome
that differed at `99213fc8`, N37's `N37_The_Package_Baseline_Is_What_The_Checkout_Packs_And_The_Bundle_Retained`, is
the base's again. After the run `tar -d` found the tree as the archive wrote it. The output is retained outside this
repository, as the other runs' are. The commits after `a64b579a` change records, the vectors pin's README and the
notices only: no code, project, package, test, witness or vector.

**Two readings this commit takes, for the session or the owner to confirm.** The owner's answer reads "any moved
answer stops the move", and the stop covers any difference in the full test suite or in test262 between the base and
head runs. (1) N37's failure at `99213fc8` is read as the package baseline's lag, the bundle the move collects being
committed in the commit after it, as at #205's move, and not as a moved answer; at the head every outcome is the
base's. (2) The exhausted variants' change of allowance is read as no moved answer, their verdict `Exhausted` at both
sides, as #205 read it at the move to `0.1.0-preview.11`, and `json-invalid.js`'s detail as differing only by the
suite directory's name. Both are this commit's readings, not the owner's answer's: if "any moved answer" is to be read
word for word, they are put to the owner before the merge.

**So no parse answer moved with the model off**, at the parse corpus, the census, `--checks`, test262 in either form,
the mapping check or the tests, and the vectors report moved with the pin alone. That is what the owner's answer reads
D30's check on, with Broiler.JS's part B.

## 3. The vectors, revision 39 against revision 44

Revision 44's archive, `broiler-js-vectors-cc69a455740e57e4bdedcdf96603437cb41514b5.tar.gz`, was written twice by `git
archive` of `cc69a455`, the copies byte-identical, and extracted into a fresh directory and hashed there: 2,358,687
bytes, `archive-sha256` `33c3e4936039fce7abf8d4d3cbd8622b396ed7d62fb042ca2c8076422b44b572`, `content-sha256`
`783926efcef34ed1883d39b72243f818969fdc596107547bc9d43d9a8ef507a5` over 89 files. The same method applied to `e4b6b49e`
gives revision 39's pin exactly (2,339,335 bytes, `f464634076f3...5ec9`, `3e061fc2dacd...04e6`, 81 files). Against
revision 39 the archive adds the semantics area's eight files and changes seven: the corpus's README and revision log,
the collation area's four files and `intl/locales.vectors`. Read record by record, no vector's `out`,
`per-engine.broiler-vm` field, script or id changes: the fields that change are Broiler.JS's (236 collation vectors'
class, 240 `divergence.broiler-js` fields, 34 notes and 34 `per-engine.broiler-js` fields of the collation area,
revisions 40 and 41, and one `per-engine.broiler-js` field of `intl/locales/collations/`, row O16, revision 40).

| Run | Taken | Result | Files |
|---|---|---|---|
| Revision 39, the base | At `0ef50e22`, from its archive, on its pin, 2026-11-29 from 17:57Z | 111,157 vectors: 111,096 match, 61 classified divergences, 0 unclassified differences; exit code 0 | [`run-base-revision-39.log`](run-base-revision-39.log), [`run-base-revision-39.tsv.gz`](run-base-revision-39.tsv.gz) |
| Revision 44 | At `99213fc8`, from its archive, on the pin it commits, 2026-11-29 from 18:58Z | 111,377 vectors: 111,312 match, 65 classified divergences, 0 unclassified differences; exit code 0 | [`run-revision-44.log`](run-revision-44.log), [`run-revision-44.tsv.gz`](run-revision-44.tsv.gz) |
| Its negative control | The same, with `--mutate semantics/named-evaluation/ne1/0001` | 111,311 match, 65 classified divergences, 1 unclassified difference, the mutated vector; exit code 1 | [`run-negative-control-revision-44.log`](run-negative-control-revision-44.log), [`run-negative-control-revision-44.tsv.gz`](run-negative-control-revision-44.tsv.gz) |

The 18 vectors whose `out` is a status are skipped in each run and named in its summary line. Each run was taken under
`TZ=UTC`, with no `LANG`, `LANGUAGE` or `LC_ALL`, its report written outside the tree; its log holds the commit, the
tree, the conformance root's digest, the pin's and the archive's digests, the host, the command, the runner's output,
the exit code and the wall time.

**Every moved verdict is attributed**, by [`compare-revision-44.py`](compare-revision-44.py), whose output is
[`comparison-revision-44.txt`](comparison-revision-44.txt):

- **No verdict of a vector both revisions hold moves**, and no expected value or rendering of one changes; 236 collation
  vectors move from class `divergence` to `normative`, their verdict a match at both, through the
  `divergence.broiler-js` fields revision 41 retires, Broiler.JS's alone.
- **The 220 vectors only revision 44 holds** are the semantics area's: 186 that revision 42 adds (decision D61), 31
  `DirectEval` vectors that revision 43 adds and 3 that revision 44 adds, the eval-code inputs of probes V029, V030 and
  V046. 216 match. The other 4 are classified divergences, each by the `divergence.broiler-vm` field revision 43 wrote:
  `semantics/jumps/lb1/0001`, `0002` and `0003`, row LB1, `continue` to the outer label of a loop's label set
  (JSD-0083's hand-off H20), a correction of this family that its SJL-15.3 makes, class F of this bundle's rule; and
  `semantics/annex-b/ab1/0005`, an `impl-defined` vector, row AB1, a block function named `arguments`, a correction of
  this family across both engines that its SJL-15.3 answers, which JSD-0088's decision D-ab1 lists at window 1, class
  ED. These are the four differences revision 43 records for this family, and revision 44 records none more.
- **The negative control** reports the mutated vector as a difference, and nothing else moves.

No field of this family's is retired by revisions 40 to 44, and none of its verdicts moves outside the semantics area,
so no other record's row moves for this family. Revision 41's retirement of Broiler.JS's collation fields, which bundle
[`sjl-17-001`](../../sjl-17-001/README.md)'s rows hold, is noted there by a dated note of this date.

## 4. Files

- [`listing.md`](listing.md) and [`raw/`](raw/): the listing for JSD-0083's decision D30 and its `git` outputs, with
  [`raw/commands.txt`](raw/commands.txt) and [`raw/SHA256SUMS`](raw/SHA256SUMS);
- the three vectors runs, each a log and a report, [`compare-revision-44.py`](compare-revision-44.py) and
  [`comparison-revision-44.txt`](comparison-revision-44.txt);
- [`test262-exhausted-dimension.txt`](test262-exhausted-dimension.txt): the exhausted variants of section 2;
- [`hashes.txt`](hashes.txt): the SHA-256 of every file here but itself, which `sha256sum -c` verifies.
