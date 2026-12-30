<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-11-001

**What this is.** What stage NAT-11 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be shown: that the machine-code form of the universal bytecode gives the bytecode form's answers on arm64, on
machines of that kind under each system it is offered for.

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed.

| File | What it holds |
|---|---|
| `native-form-ubuntu-24.04-arm.log`, `native-form-windows-11-arm.log`, `native-form-macos-latest.log` | the full lane's job on Linux, Windows and macOS, each on arm64: the fixture, WebAssembly and its pinned suite, every row of the command line that names no form, the random programs, and the whole of test262 in the bytecode form, the native form and under the stress mode |
| `controls.log` | faults planted one at a time in the renderer, and what met each |

**Collected:** 2026-12-30 at Broiler.VM `96df0df0`. The logs are of the full lane's job (run 52793232408) on GitHub's hosted arm64 machines, unedited; the faults were run in a container on x86-64 Linux, under an emulator of an arm64 processor
(`qemu-execve-aarch64` 11.0.3). What each instruction comes to is not here but in [the fixture](../../../src/compositions/Broiler.VM.Composition.Ubc.Fixture/arm64-renderings.txt), where every machine's run holds the renderer to it.

**What it shows.**

- **The whole of test262 gives the bytecode form's verdict on every variant, under the stress mode too, on each of the three systems.** Where
  the clock ended a file in one form alone, its folder was taken again in every form with an hour for each variant, and that is what is compared; the totals behind the first three in each log are of those folders. The whole pinned WebAssembly suite
  gives the bytecode form's verdicts as well.
- **Nothing is dispatched** in what those runs count, and a host that is started without memory it may execute refuses the form by name.
- **The random programs of either family come to the same output, the same count and the same smallest fuel**, and the fixture's to the same verdict at every ceiling tried.
- **A walk of the machine's stack comes through emitted code to its callers** on each of them.
- **Code that was written is seen by the processor that runs it.** Each system's own call for that is made before anything is armed; every program above depends on it.

**What went wrong, and what it says of the checks.**

- **Every address of the first arm64 Linux machine was one bit too long.** A reference held forty-seven bits of where a block is, which is what x86-64 gives a process; the emulator gave no more either, so everything had passed there.
  The first program on a real machine ended. The contract moved for it (version 9).
- **The first list of checks met only part of the faults.** Those that programs do not come by are met by the list of renderings, which holds each form of instruction to words that were read back by a disassembler. One was met by neither: that
  flags are not followed to where a jump goes. No program that was run reads flags there that were set before the jump, and no row of the list has the shape.
- **A frame walk read a frame that was gone.** A call of the renderer's pushes where it returns to, and the walk began one place too high for an instant after a return.

**What it does not show.**

- **Its speed.** Nothing was timed on arm64, and NAT-0's rule judges the x86-64 form alone. The renderer writes each instruction for itself and looks no further than what the flags are needed for, so there is room.
- **Machines of a weaker memory order at their worst.** The hosted ones ran every check that has two threads in it, the collector's among them, and that is what is known.
- **An image compiled ahead of time**: these ran under JIT. The lane publishes one for arm64 and runs it in the bytecode form.
- **A pattern's code** (NAT-10), which came after `96df0df0`.
