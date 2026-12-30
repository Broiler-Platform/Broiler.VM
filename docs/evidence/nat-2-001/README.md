<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-2-001

**What this is.** What stage NAT-2 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be shown: WebAssembly in the
native form with nothing dispatched, on both conventions the form is emitted for.

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed. It says nothing about speed: the stage has no
speed clause, and nothing here was timed.

| File | What it holds |
|---|---|
| `native-form-windows-latest.log` | the lane's job `native form (windows-latest)`: the steps `fixture`, `wasm` and `wasm-spec` |
| `native-form-ubuntu-24.04.log` | the same job on Linux |
| `controls.log` | six faults planted in the emitter one at a time, and the check that met each |

**Collected:** 2026-12-28, the two logs from the pull request lane's run at Broiler.VM `388d612c` on GitHub's hosted machines, of
`python eng/check-native-form.py fixture wasm wasm-spec`; the controls in a container on Linux x64.

**What it shows.**

- **The pinned WebAssembly suite gives the same verdict on every case in both forms, with nothing dispatched**, and both forms execute
  the same number of instructions. What was not emitted was one routine: `memory.grow`, and a call or a return at the edges of
  a run, where a frame has to be paid for or nobody is waiting.
- **A trap is at the same instruction, a recursion ends at the same call, and the fuel is the same at every ceiling tried**:
  `native-random-modules` runs programs of several units, with memory, globals, jump tables and calls through a table, under
  four ceilings each, and compares the results, the memory and the globals, the trap's code, unit and offset, and the
  number of instructions.
- **Every primitive answers the table's bits** (`native-primitives`), none of them by an instruction beyond baseline x86-64.
- **The checks can fail**: `controls.log`.

**What it does not show.** A module whose memory is grown from another thread, which this profile has no way to write. Anything about
a processor other than x86-64. The WebAssembly runs were on the JIT, and not on a trimmed or Native AOT image.
