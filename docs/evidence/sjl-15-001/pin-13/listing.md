# The pin commit's listing for JSD-0083's decision D30: every source change from `0.1.0-preview.11` to `0.1.0-preview.13`

Filed 2026-11-29 by this family's pin commit, for JSD-0083's decision D30's check at SJL-15's re-pin, "to be named later
by SJL-15's cut-over record" (the owner's answer of 2026-11-29, quoted in this folder's [`README.md`](README.md)). It
lists; it classifies no change as a correction and revises no rule or decision. Every count below is `git`'s, read
again for this listing from Broiler.JS's commits (the read-only commands in [`raw/commands.txt`](raw/commands.txt), their
outputs beside them in [`raw/`](raw/)); the analysis the owner's answer read, `d30.md` and `d30-settle.md` in the
session's notes, gave the same counts.

- **From:** Broiler.JS `e4b6b49ed290983e02525ca1a9318fd46517dc2c`, tag `ecmascript-v0.1.0-preview.11` (an annotated tag
  that peels to it), the version this family pins for `Algorithms`, `Frontend`, `Intl` and `Generation` before this
  change, and the version SJL-13's step 2 adopted.
- **To:** Broiler.JS `cc69a455740e57e4bdedcdf96603437cb41514b5`, tag `ecmascript-v0.1.0-preview.13` (annotated, peeling
  to it), from which Broiler.JS's run 46133866748 published the four packages; nuget.org's catalog names it as each
  package's repository commit. `e4b6b49e` is its ancestor, and its tree outside `docs/` is stage 8's, `159fd811`'s
  ([`raw/tags.txt`](raw/tags.txt), [`raw/ancestry.txt`](raw/ancestry.txt),
  [`raw/outside-docs-equals-stage-8.txt`](raw/outside-docs-equals-stage-8.txt)).
- **Broiler.JS's own listing** is its bundle `sjl-15-001`'s `stage-9/listing-e4b6b49e-159fd811.md` at `cc69a455`, which
  "lists; it classifies nothing". This listing is this family's, at its pin commit.

## 1. The four packages

`git diff --stat e4b6b49e cc69a455` over each package's folder, `Broiler.ECMAScript/Broiler.ECMAScript.<package>/`:

| Package | Source diff | Raw output |
|---|---|---|
| `Broiler.ECMAScript.Algorithms` | empty | [`raw/stat-Algorithms.txt`](raw/stat-Algorithms.txt) (empty) |
| `Broiler.ECMAScript.Intl` | empty | [`raw/stat-Intl.txt`](raw/stat-Intl.txt) (empty) |
| `Broiler.ECMAScript.Generation` | empty | [`raw/stat-Generation.txt`](raw/stat-Generation.txt) (empty) |
| `Broiler.ECMAScript.Frontend` | 13 files changed, 5295 insertions(+), 135 deletions(-) | [`raw/stat-Frontend.txt`](raw/stat-Frontend.txt), [`raw/name-status-Frontend.txt`](raw/name-status-Frontend.txt), [`raw/numstat-Frontend.txt`](raw/numstat-Frontend.txt) |

No first-parent merge in the range changes the folders of `Algorithms`, `Intl` or `Generation`
([`raw/log-first-parent-Algorithms.txt`](raw/log-first-parent-Algorithms.txt) and its two siblings are empty).

## 2. The Frontend, per model commit and per file

`git log --first-parent e4b6b49e..cc69a455` over the Frontend's folder lists exactly the ten merges of SJL-15.2's model,
and no other ([`raw/log-first-parent-Frontend.txt`](raw/log-first-parent-Frontend.txt)). Each row's `+`/`−` is `git diff
--numstat <merge>^1 <merge>` over the folder ([`raw/numstat-Frontend-by-merge.txt`](raw/numstat-Frontend-by-merge.txt)).
"Namespace" is the namespace the file declares at `cc69a455`. "Comment only" marks a file whose changed lines in that
merge are all `//`, `///` or blank (checked line by line with `git diff -U0`; the analysis the owner's answer read did
not mark `SemanticModel.cs` at stages 2 and 8, whose changed lines are all documentation comments). The stage names
are Broiler.JS's (`docs/roadmap/SharedLibraries.md`, its stage list). `PublicAPI.txt`'s added lines per merge are in [`raw/publicapi-by-merge.txt`](raw/publicapi-by-merge.txt).

| Model commit (stage) | File | `+`/`−` | Namespace | Comment only |
|---|---|---|---|---|
| `be6c4a5c` (Broiler-Platform/Broiler.JS#1132, stage 1: the model's foundation) | `DeclarationTables.cs` | +189/−22 | `Semantics` | |
| | `DeclarationsWalk.cs` | +431/−52 | `Semantics` | |
| | `ParseRequest.cs` | +17/−4 | `Syntax` | |
| | `PublicAPI.txt` | +38/−0 | (project) | |
| | `SemanticModel.cs` (added) | +265/−0 | `Semantics` | |
| | `SyntaxParser.cs` | +14/−4 | `Syntax` | |
| `6c61879b` (#1135, stage 2: the early-error channel, the function-context rows) | `DeclarationsWalk.cs` | +283/−26 | `Semantics` | |
| | `ParseGoal.cs` | +6/−1 | `Syntax` | yes |
| | `ParseRequest.cs` | +8/−3 | `Syntax` | yes |
| | `Rows.cs` | +5/−2 | `Syntax` | yes |
| | `SemanticModel.cs` | +5/−1 | `Semantics` | yes |
| | `SemanticRows.cs` (added) | +219/−0 | `Syntax` | |
| | `SyntaxParser.cs` | +13/−3 | `Syntax` | yes |
| `d87044c9` (#1137, stage 3: jump targets, labels) | `DeclarationsWalk.cs` | +214/−30 | `Semantics` | |
| | `PublicAPI.txt` | +5/−0 | (project) | |
| | `SemanticModel.cs` | +112/−17 | `Semantics` | |
| | `SemanticRows.cs` | +58/−6 | `Syntax` | |
| `56272150` (#1139, stage 4: private-name environments) | `DeclarationsWalk.cs` | +210/−25 | `Semantics` | |
| | `InheritedContext.cs` | +11/−4 | `Syntax` | yes |
| | `PublicAPI.txt` | +17/−0 | (project) | |
| | `SemanticModel.cs` | +212/−20 | `Semantics` | |
| | `SemanticRows.cs` | +25/−7 | `Syntax` | |
| `4d8aa93a` (#1141, stage 5a: resolution, the function environment facts) | `DeclarationTables.cs` | +82/−15 | `Semantics` | |
| | `DeclarationsWalk.cs` | +398/−15 | `Semantics` | |
| | `PublicAPI.txt` | +30/−0 | (project) | |
| | `SemanticModel.cs` | +365/−9 | `Semantics` | |
| `84d84cc3` (#1143, stage 5b: Annex B's block-function aliases) | `DeclarationTables.cs` | +42/−4 | `Semantics` | |
| | `DeclarationsWalk.cs` | +193/−18 | `Semantics` | |
| | `ParseSwitches.cs` | +4/−0 | `Syntax` | yes |
| | `PublicAPI.txt` | +3/−0 | (project) | |
| | `SemanticModel.cs` | +193/−23 | `Semantics` | |
| `30af0dad` (#1145, stage 5c: the caller's names) | `CallerScope.cs` (added) | +90/−0 | `Syntax` | |
| | `DeclarationTables.cs` | +6/−0 | `Semantics` | yes |
| | `DeclarationsWalk.cs` | +211/−23 | `Semantics` | |
| | `InheritedContext.cs` | +75/−7 | `Syntax` | |
| | `ParseSwitches.cs` | +4/−0 | `Syntax` | yes |
| | `PublicAPI.txt` | +10/−0 | (project) | |
| | `SemanticModel.cs` | +154/−26 | `Semantics` | |
| | `SemanticRows.cs` | +16/−4 | `Syntax` | |
| `2c48beb1` (#1147, stage 6: module records) | `DeclarationsWalk.cs` | +340/−13 | `Semantics` | |
| | `PublicAPI.txt` | +39/−0 | (project) | |
| | `SemanticModel.cs` | +354/−9 | `Semantics` | |
| | `SemanticRows.cs` | +17/−4 | `Syntax` | |
| `950bea8f` (#1149, stage 7: named evaluation, free names, captures) | `DeclarationsWalk.cs` | +292/−18 | `Semantics` | |
| | `PublicAPI.txt` | +6/−0 | (project) | |
| | `SemanticModel.cs` | +240/−11 | `Semantics` | |
| `159fd811` (#1151, stage 8: the library's last model commit) | `Broiler.ECMAScript.Frontend.csproj` | +9/−1 | (project) | comment and `Description` |
| | `SemanticModel.cs` | +54/−0 | `Semantics` | yes |
| | `SemanticRows.cs` | +5/−3 | `Syntax` | yes |
| | `SyntaxParser.cs` | +1/−0 | `Syntax` | yes |

Over the whole range `ParseGoal.cs`, `ParseSwitches.cs` and `Rows.cs` change only in comment lines. `SyntaxParser.cs`'s
one code line is stage 1's, `public Semantics.SemanticModel? Model => Declarations?.Model;`, and `ParseRequest.cs`'s is
stage 1's, `public bool BuildSemanticModel { get; init; }`, the switch, off by default. `InheritedContext.cs`'s code
change is stage 5c's member `CallerScopes`. The side tables of the declarations walk gain members on every request
(`DeclarationTables.cs`, `FunctionFacts` and `BindingKind`, at stages 1, 5a and 5b).

**What is not settled here.** No record settles which of these changes are "the frontend's syntax half": the records
name the half's components, the declarations walk among them, and not which of the model commits' changes are the
half's. No correction row of bundle `sjl-15-001`'s correspondence classifies any of them, and no SJL-15 cut-over record
exists at this commit. The owner's answer of 2026-11-29 reads D30's syntax-half check as satisfied for changes that move
no parse answer with the model off, on Broiler.JS's part B and the pin commit's own before and after runs, without
settling which changes are the half's; this listing therefore gives every change, and marks none as the half's.

## 3. The build inputs outside the package folders, as Broiler.JS's stage 9 labels them

Stage 9's listing labels them: "**Labelled: whether any of these counts as a "source diff" under JSD-0083's decision D30
is Broiler.VM's to classify, and is not decided here.**" By the owner's answer of 2026-11-29 they are read as no source
diff. They are listed here as that listing gives them, with `git`'s counts from `e4b6b49e` to `cc69a455`. The other
paths the range changes, which stage 9's listing does not label, follow them; they are listed, and not read: the
owner's answer reads the build inputs outside the package folders, and whether any of these others counts as a
source diff under D30 is left to the session or the owner.

- **The first group, build and workflow inputs** ([`raw/stat-build-inputs.txt`](raw/stat-build-inputs.txt), 7 files
  changed, 124 insertions(+), 21 deletions(-)): `.gitattributes` (two path rules); `.github/workflows/ci.yml` and
  `.github/workflows/shared-libraries.yml` and `eng/run-tests.sh` (`--engine-only`, `VSTEST_CONNECTION_TIMEOUT` of 300 s,
  `-m:2` on Windows); `Broiler.ECMAScript/Directory.Build.props` (`VersionSuffix` `preview.8` to `preview.12`, and a
  dated note); the root `Directory.Build.props` (`BJS0002` in `NoWarn`; the shared folder's props say MSBuild "never
  reads the repository root's" for its projects); the root `Directory.Packages.props` (the version lines of
  `Broiler.Regex`, the Roslyn packages, `BannedApiAnalyzers`, `coverlet.collector`, `Microsoft.NET.Test.Sdk` and
  `xunit.v3`; the four packages' own package reference, `Broiler.Unicode.Algorithms`, keeps its line). Looked at and
  unchanged there: `.editorconfig`, `NuGet.config`, `Directory.Build.targets`, `.config/`, `Broiler.ECMAScript.slnf`,
  `eng/Broiler.Packaging.props`, `eng/pack.ps1`, `eng/resolve-preview-version.mjs`, `eng/verify-feed.ps1`,
  `publish-shared.yml`, and the three files packed from outside the package folders, `eng/icon.png`, the root
  `THIRD_PARTY_NOTICES.md` and `Broiler.ECMAScript/README.md`.
- **The second group, test and gate inputs** (`conformance/vectors`, `scripts/conformance`,
  `scripts/packaging/test_pristine_consumer.py`; [`raw/stat-test-inputs.txt`](raw/stat-test-inputs.txt), 34 files
  changed, 4715 insertions(+), 854 deletions(-)): corpus revisions 40 to 44, their generators and tests, the
  divergence lists, and the pristine consumer's engine-set checks. Stage 9's listing reads "None of it is package
  content".
- **Changed and in neither group:** `scripts/compliance/run_test262.py`
  ([`raw/stat-run-test262.txt`](raw/stat-run-test262.txt), 7 insertions, 5 deletions), and the engine's folder
  `Broiler.JS/` ([`raw/shortstat-engine.txt`](raw/shortstat-engine.txt)), which the shared set does not include.
  Listed, and not read.
- **Beyond the four folders and these inputs**, `Broiler.ECMAScript/` outside the four package folders
  ([`raw/shortstat-ECMAScript-outside-packages.txt`](raw/shortstat-ECMAScript-outside-packages.txt), 27 files changed,
  11020 insertions(+), 89 deletions(-), `Broiler.ECMAScript/Directory.Build.props` of the first group among them;
  [`raw/name-only-ECMAScript-outside-packages.txt`](raw/name-only-ECMAScript-outside-packages.txt)): its test projects,
  the Native AOT probe, the runners, `docs/frontend/design.md`, `CHANGELOG.md`, `CODE-ASSURANCE.md`, `HUMAN_REVIEW.md`
  and `hairs.manifest.json`, which stage 9's listing names "none of them package content" without labelling them.
  Listed, and not read.
- **Broiler.JS's records**, its `docs/` ([`raw/shortstat-docs.txt`](raw/shortstat-docs.txt), 4784 files changed,
  6143514 insertions(+), 24 deletions(-)), by far the largest part of the range: the evidence bundles under
  `docs/evidence/` (4779 files), three files of `docs/roadmap/`, `docs/public-api.md` and
  `docs/architecture/dependencies.md`. None is in a package folder or among stage 9's two groups, and stage 9's listing
  leaves `docs/` out (the tree outside it at `cc69a455` being stage 8's). Listed, and not read.

Every path the range changes is in section 1 or 2 or in one of the bullets above
([`raw/name-only-by-top-level.txt`](raw/name-only-by-top-level.txt) counts them by top-level folder).

The vectors' tree, `conformance/vectors`, is one tree at the merge of corpus revision 44, `8b1fa311`, and at `cc69a455`,
`56b1bca203fc4a6e3ecd27e46d772cfa01fc3c0b` ([`raw/vectors-tree.txt`](raw/vectors-tree.txt)).
