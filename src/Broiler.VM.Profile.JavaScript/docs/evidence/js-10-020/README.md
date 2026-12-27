<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle JS-10-020 — the packages after the shared stream moved to `0.1.0-preview.14`

**Collected:** 2026-12-27. **Owner:** the JavaScript profile owner. **Reviewer:** none; every role is held by one person (EX-30).

**What this bundle is.** Release gate 8's facts ([section 22](../../roadmap.gates.md#22-release-gates)), taken again when the shared stream's packages moved to `0.1.0-preview.14`
([JSC-334](../../roadmap.corrections.md#jsc-334)). It replaces [JS-10-019](../js-10-019/README.md) as the bundle the profile's package baseline,
[`docs/packages.md`](../../packages.md), freezes, and rule **N37** holds the two to each other and to the checkout.

**Evidence class: `packaging`.** The predeclared decision, which the collector writes into `manifest.txt` before anything is packed, is JS-10-019's.

**What this bundle is not.** Not a publication: the candidate was packed to a directory and nothing was pushed anywhere. Not a support claim, and not accepted.

## How it was collected

At Broiler.VM `cd587009`, in a clean clone, on Linux x64 with SDK 10.0.405, with `NuGetAudit=false` in the environment:

```sh
python3 eng/collect-js-packages.py --bundle JS-10-020 --out <scratch>/js20 --rid linux-x64 --aot-pack-version 10.0.16
```

The output was then copied here. `manifest.txt` calls the tree dirty for the reason JS-10-019's does: the eight admitted packages were copied into `eng/packages/` for the run, each from the machine's package
cache and checked against its `archiveHash`. The scratch folder's path is written `<scratch>` in the logs, so `hashes.txt` was written again after that.

## What it shows

The candidate restored and ran with upstream unreachable, rolled back to the published `0.1.0-preview.5` set and forward again, failed to restore a version only nuget.org holds, and ran as Native AOT. Against
JS-10-019, the family's packages declare the stream's packages at `0.1.0-preview.14`; no dependency is added or removed, and the packages' files are the same ones.
