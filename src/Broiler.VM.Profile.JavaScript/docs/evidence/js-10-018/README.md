# Bundle JS-10-018 — the packages after the shared stream moved to `0.1.0-preview.13`

**Collected:** 2026-11-29. **Owner:** the JavaScript profile owner. **Reviewer:** none; every role is
held by one person (EX-30).

**What this bundle is.** Release gate 8's facts ([section 22](../../roadmap.gates.md#22-release-gates)),
taken again when the shared stream's packages the family declares, `Broiler.ECMAScript.Algorithms`,
`Broiler.ECMAScript.Intl` and `Broiler.ECMAScript.Frontend`, moved from `0.1.0-preview.11` to
`0.1.0-preview.13`, published to nuget.org on 2026-11-28 from Broiler.JS `cc69a455` (tag
`ecmascript-v0.1.0-preview.13`), with the test-only `Broiler.ECMAScript.Generation`, at SJL-15's pin commit
([JSC-331](../../roadmap.corrections.md#jsc-331)). It replaces [JS-10-017](../js-10-017/README.md) as the bundle
the profile's package baseline, [`docs/packages.md`](../../packages.md), freezes, and rule **N37** holds the two
to each other and to the checkout.

**Evidence class: `packaging`.** The one predeclared decision, written into `manifest.txt` by
`eng/collect-js-packages.py` before anything was packed, is JS-10-017's.

**What this bundle is not.** Not a publication: the candidate was packed to a directory and nothing was
pushed anywhere. Not a support claim, and not accepted.

## How it was collected

At Broiler.VM `7d0443e`, the change that moves the packages, on Linux x64 with SDK 10.0.404, with the
machine's own package cache, behind the idle gate the session's runs share, with JS-10-017's command:

```sh
python3 eng/collect-js-packages.py --bundle JS-10-018 \
    --out src/Broiler.VM.Profile.JavaScript/docs/evidence/js-10-018 --rid linux-x64 --aot-pack-version 10.0.15
```

**Where: not in a clean clone.** JS-10-017 was collected in a clean checkout cloned from the branch it was
pushed to; this bundle was not. A checkout of `7d0443e` writes about 1.2 GB, about 0.9 GB of it the retained
compressed reports, and two attempts with `git clone` of this repository (the second with `--shared`) each also
wrote a copy of its object store, about 0.7 GiB, leaving less than the 8 GiB free the session's runs require
before a build; each was stopped before the collector ran, and deleted. The bundle was collected instead in a
repository made for the run outside the session's worktree (`git init`, an `objects/info/alternates` file
naming this repository's object store, as `git clone --shared` writes one, HEAD detached at `7d0443e`, the
index read from that commit's tree, and the working tree written by `git checkout`), in which the 742 tracked
files that are the retained compressed reports (`*.gz`) of bundles `sjl-12-001`, `sjl-13-001` and `sjl-13-002`
were marked skip-worktree and not written. **Those 742 files were absent from the working tree the collector
ran in.** No build, test or collector step reads them; but `git status` does not report a skip-worktree file,
so neither the empty `git status --porcelain` before the run nor the `dirty:` list of `manifest.txt` shows
them, and the tree packed from was `7d0443e`'s less those files. The repository had no remote and no branch,
so every `.nuspec`'s repository element names the commit alone, where JS-10-017's, packed in a clone of the
pushed branch, named the URL, the branch and the commit. **This departure from a clean clone of the move's
commit is the session's, taken for disk space, and is put to the session or the owner**, to accept as it
stands or to have the bundle collected again in a clean clone once the disk allows.

**Why `manifest.txt` says the tree was dirty.** The collector places every admitted shared package on the
consumer's local feed from the committed feed `eng/packages/`, which holds no package since 2026-10-30. As
for JS-10-012 to JS-10-017, the seven admitted packages were copied there for the run, untracked: the four of
the `0.1.0-preview.13` stream as downloaded from nuget.org for the admission, and the three Unicode packages
from the machine's package cache, each archive checked against its `archiveHash` in the allow-list. They are
the seven lines `manifest.txt` lists under `dirty:`. Every tracked file the working tree held was as
`7d0443e` holds it; the 742 skip-worktree files above were absent from it, and are not in that list.

## What it shows

`consumer.log` holds each step's own output: the candidate restored and run with upstream unreachable,
the rollback to the published `0.1.0-preview.5` set and the roll forward, the negative control failing to
restore a version only nuget.org holds, and the consumer published and run as Native AOT. Every step went
as the decision asks.

Against JS-10-017, the retained metadata differs only where the change and the place of collection put
it: `Broiler.VM.Profile.JavaScript.nuspec` declares `Broiler.ECMAScript.Algorithms` and
`Broiler.ECMAScript.Intl` at `0.1.0-preview.13`, and `Broiler.VM.Profile.JavaScript.Compiler.nuspec`
declares `Broiler.ECMAScript.Algorithms` and `Broiler.ECMAScript.Frontend` at `0.1.0-preview.13`, the
versions the allow-list pins; and every `.nuspec`'s repository element names `7d0443e` alone, as above. No
package declares a new dependency, and every package carries the files JS-10-017's did; the sizes in
`contents.txt` move with the code, the notices and the metadata since `539b291`. `hashes.txt` records the
digests of the files the collector wrote.
