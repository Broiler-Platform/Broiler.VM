<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle JS-10-028 — the packages with the shared stream at `0.1.0-preview.19`

**Collected:** 2027-01-02. **Owner:** the JavaScript profile owner. **Reviewer:** none; every role is held by one person (EX-30).

**What this bundle is.** Release gate 8's facts ([section 22](../../roadmap.gates.md#22-release-gates)), taken again when `Broiler.VM.Profile.JavaScript` and `.Compiler` moved to the shared JavaScript libraries' `0.1.0-preview.19`
([JSC-370](../../roadmap.corrections.md#jsc-370)). It replaces [JS-10-027](../js-10-027/README.md) as the bundle the profile's package baseline, [`docs/packages.md`](../../packages.md), freezes, and rule **N37** holds the two to each other and to
the checkout.

**Evidence class: `packaging`.** The predeclared decision, which the collector writes into `manifest.txt` before anything is packed, is JS-10-027's.

**What this bundle is not.** Not a publication: the candidate was packed to a directory and nothing was pushed anywhere. Not a support claim, and not accepted.

## How it was collected

At Broiler.VM `9d63c804`, in a clean clone, on Linux x64, with the SDK `manifest.txt` names and `NuGetAudit=false` in the environment:

```sh
python3 eng/collect-js-packages.py --bundle JS-10-028 --out <scratch>/js28 --rid linux-x64 --aot-pack-version 10.0.11
```

The output was then copied here. `manifest.txt` calls the tree dirty because the eight admitted packages were copied into `eng/packages/` for the run, each from the machine's package cache and checked against its `archiveHash`. The scratch folder's path is written
`<scratch>` in the logs, so `hashes.txt` was written again after that.

## What it shows

The candidate restored and ran with upstream unreachable, rolled back to the published `0.1.0-preview.5` set and forward again, failed to restore a version only nuget.org holds, and ran as Native AOT. Against JS-10-027, the two packages that name packages of the shared
stream name `0.1.0-preview.19` of each, and no other dependency moves. Every shared package they name is on nuget.org.
