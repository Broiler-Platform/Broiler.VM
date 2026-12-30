<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle ubc-x86-002

**What this is.** The whole pinned test262 suite, every variant's verdict, in three forms of the wide manifest, after
objects came to share layouts and the universal form came to run an untyped body in the engine's own loop
([JSC-340](../../../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-340)). The profile's own
bytecode form is one of the three because the layouts are every form's.

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed. It moves no ledger row, sets
no floor, and says nothing about speed.

| File | Form |
|---|---|
| `test262-bytecode.report.gz` | the profile's own container, interpreted |
| `test262-ubc.report.gz` | the universal container in the bytecode form |
| `test262-ubc-native.report.gz` | the universal container in the x86-64 form, System V convention |

**Collected:** 2026-12-28 at Broiler.VM `427d849b`, on Linux x64, each one whole run of

```sh
python3 eng/run-test262.py --suite <suite> --form <form> --jobs 3 --shards 48 --wall 15000
```

with its default of 100,000,000 units of fuel per variant.

**What it shows.** Each report holds, for every variant, the verdict that bundle [`ubc-x86-001`](../ubc-x86-001/README.md)
retains for it from before the change.

**What it does not show.** That a lookup an instruction remembers is dropped whenever it should be: a conformance test
seldom changes a prototype between two runs of one instruction. That was looked for apart from this suite, by programs
made at random that do little else, whose output was compared with that of a build from before the change; the
programs found each of three faults put into a copy on purpose, and are not retained.
