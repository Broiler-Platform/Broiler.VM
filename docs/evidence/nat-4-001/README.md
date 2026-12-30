<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-4-001

**What this is.** What stage NAT-4 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be shown: all of JavaScript in the
native form with nothing dispatched, answering what the bytecode form answers, on both conventions the form is emitted for.

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed. It says nothing about speed: the stage has no speed
clause, and [the rule](../nat-0-001/decision-rule.md) does not name it.

| File | What it holds |
|---|---|
| `native-form-windows-latest.log`, `native-form-ubuntu-24.04.log` | the full lane's job on both conventions: `fixture`, `wasm`, `wasm-spec`, `cli`, `programs`, and the whole of test262 in both forms |
| `test262-ubc-native.report.gz` | the whole pinned test262 suite in the native form, on Linux in a container |
| `census.txt`, `kinds.txt` | what executed each program's instructions: the kernels, the shapes, the command line's programs and a slice of test262 |
| `octane-census.txt`, `octane-kinds.txt` | the same for the fifteen pinned Octane benchmarks |
| `controls.log` | faults planted one at a time, and what the random programs said of each |
| `collector.txt`, `collector.patch` | random programs while the collector runs at every entry to managed code, and from another thread; how the build was made |
| `loads.txt` | how many times a program that keeps loading code may do so under each form's default allowances |

**Collected:** 2026-12-28 and 2026-12-29 at Broiler.VM `abd62e66`. The two logs are from the full lane at `625efb9a`, which differs from it in two scripts of `eng/` alone, dispatched on the pull request's branch, on GitHub's hosted machines;
the rest from a container on Linux x64 with four processors.

**What it shows.**

- **Nothing is dispatched.** The census has no dispatched instruction in any program, and the counts of each add up to what the bytecode form executes, where a
  program does the same work in both. The count is the lesser part of it: the contract has no way left for emitted code to have an instruction
  executed for it, the emitter refuses by name a program with one it can neither write nor call a routine for
  (`native-program-corpus`), and architecture rule X5 holds that no file a native run is in names a dispatcher.
- **The whole of test262 gives the bytecode form's verdict on every variant**, on Linux and on Windows. One file,
  `test/staging/sm/regress/regress-610026.js`, compiles for about as long as a variant is given, in either form. An earlier run on Windows had the clock end it in the
  native form alone; the lane now takes such a file again in both forms with time to spare, and the logs say when it did.
- **Every Octane program finishes** in the native form, on Linux.
- **Random programs** of classes, patterns, iterators left early, generators and async functions resumed with a value, a throw and a return, `with` and direct
  `eval` print the same and execute the same number of instructions in both forms, and those tried complete on the same smallest fuel.
  Each planted fault was met. Three were met only once the generator had been widened for them, so what else it does not make is not known.
- **The collector at the worst moments** changed no answer: at each of the entry points, those of this stage among them, and from another thread without pause.

**What it does not show.** The matching of regular expressions, which a library's own machine does in every form: that is the exception decision D4 names.
A native run of the whole suite on a trimmed or Native AOT image; the command line's rows and the census ran on one. Octane in the native form on Windows. The two
collector modes at once. That the departure [JSC-343](../../../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-343) records is the only one.
