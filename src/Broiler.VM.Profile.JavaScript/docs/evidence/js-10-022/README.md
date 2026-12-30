<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle JS-10-022 — the packages after `Broiler.Regex` moved to a version not published yet

**Collected:** 2026-12-30. **Owner:** the JavaScript profile owner. **Reviewer:** none; every role is held by one person (EX-30).

**What this bundle is.** Release gate 8's facts ([section 22](../../roadmap.gates.md#22-release-gates)), taken again when `Broiler.VM.Profile.JavaScript` and `.Compiler` moved to `Broiler.Regex` `0.1.0-preview.6.1`
([JSC-351](../../roadmap.corrections.md#jsc-351)). It replaces [JS-10-021](../js-10-021/README.md) as the bundle the profile's package baseline, [`docs/packages.md`](../../packages.md), freezes, and rule **N37** holds the two to each other and
to the checkout.

**Evidence class: `packaging`.** The predeclared decision, which the collector writes into `manifest.txt` before anything is packed, is JS-10-021's.

**What this bundle is not.** Not a publication: the candidate was packed to a directory and nothing was pushed anywhere. Not a support claim, and not accepted. **It is no candidate for a release either**: one of the packages it names can be had from this repository's committed feed alone, and
`eng/verify-feed.ps1` refuses a release until `0.1.0-preview.7` of it is on nuget.org. The baseline is then taken again.

## How it was collected

At Broiler.VM `fe7af35f`, in a clean clone, on Linux x64, with the SDK `manifest.txt` names and `NuGetAudit=false` in the environment:

```sh
python3 eng/collect-js-packages.py --bundle JS-10-022 --out <scratch>/js22 --rid linux-x64 --aot-pack-version 10.0.11
```

The output was then copied here. `manifest.txt` calls the tree dirty for the reason JS-10-021's does: the admitted packages that are published were copied into `eng/packages/` for the run, each from the machine's package cache and checked against its
`archiveHash`. The scratch folder's path is written `<scratch>` in the logs, so `hashes.txt` was written again after that.

## What it shows

The candidate restored and ran with upstream unreachable, rolled back to the published `0.1.0-preview.5` set and forward again, failed to restore a version only nuget.org holds, and ran as Native AOT. Against JS-10-021, the two packages that name `Broiler.Regex` name the later version, and no other dependency
moves.
