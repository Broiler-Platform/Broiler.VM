<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle ubc-x86-003

**What this is.** The whole pinned test262 suite, every variant's verdict, in the universal container's bytecode form,
at the change that made it what the command line runs when no form is named
([JSC-341](../../../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-341)). That change gave the engine
one step for every opcode its loop has no arm for, which is why the suite was run again.

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed. It moves no ledger row, sets
no floor, and says nothing about speed.

**Collected:** 2026-12-28 from a build of the change committed as Broiler.VM `5e306608`, on Linux x64, by

```sh
python3 eng/run-test262.py --suite <suite> --form ubc --jobs 3 --shards 48 --wall 15000
```

with its default of 100,000,000 units of fuel per variant.

**What it shows.** Every variant has the verdict bundle [`ubc-x86-002`](../ubc-x86-002/README.md) retains for it.
The x86-64 form was not run over the suite again.
