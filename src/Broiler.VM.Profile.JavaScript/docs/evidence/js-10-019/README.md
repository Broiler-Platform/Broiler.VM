<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle JS-10-019 — the packages after the profile and its compiler took `Broiler.Regex`

**Collected:** 2026-12-24. **Owner:** the JavaScript profile owner. **Reviewer:** none; every role is held by one person (EX-30).

**What this bundle is.** Release gate 8's facts ([section 22](../../roadmap.gates.md#22-release-gates)), taken again when `Broiler.VM.Profile.JavaScript` and `Broiler.VM.Profile.JavaScript.Compiler` took
`Broiler.Regex` `0.1.0-preview.6` at SJL-11.4 ([JSC-333](../../roadmap.corrections.md#jsc-333)). It replaces [JS-10-018](../js-10-018/README.md) as the bundle the profile's package baseline,
[`docs/packages.md`](../../packages.md), freezes, and rule **N37** holds the two to each other and to the checkout.

**Evidence class: `packaging`.** The predeclared decision, which the collector writes into `manifest.txt` before anything is packed, is JS-10-018's.

**What this bundle is not.** Not a publication: the candidate was packed to a directory and nothing was pushed anywhere. Not a support claim, and not accepted.

## How it was collected

At Broiler.VM `433bedd4`, in a clean clone, on Linux x64 with SDK 10.0.405, with `NuGetAudit=false` in the environment:

```sh
python3 eng/collect-js-packages.py --bundle JS-10-019 \
    --out src/Broiler.VM.Profile.JavaScript/docs/evidence/js-10-019 --rid linux-x64 --aot-pack-version 10.0.16
```

`manifest.txt` calls the tree dirty for the reason JS-10-018's does: the eight admitted packages were copied into `eng/packages/` for the run, each from the machine's package cache and checked against its
`archiveHash`. The scratch folder's path is written `<scratch>` in the logs, so `hashes.txt` was written again after that.

## What it shows

The candidate restored and ran with upstream unreachable, rolled back to the published `0.1.0-preview.5` set and forward again, failed to restore a version only nuget.org holds, and ran as Native AOT. Against
JS-10-018, both packages above declare `Broiler.Regex` `0.1.0-preview.6`, and no other package's dependencies move. The format package no longer holds the matcher.
