<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-0-001

**What this is.** What stage NAT-0 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be kept: a
census of what executes the instructions of programs in the native form, the controls of the counter that took it, and
the rule by which later stages' speed is judged.

**What it is not.** Not a measurement of time, not a support claim, not accepted, and nothing here has been reviewed.

| File | What it holds |
|---|---|
| [`decision-rule.md`](decision-rule.md) | the rule, committed before any code of the stages it judges |
| `census.txt` | one row a program: emitted, routine and dispatched in the native form, and the counts of the two forms' other interpreters |
| `kinds.txt` | the kinds of the instructions that were not emitted, over each group of programs |
| `octane-census.txt`, `octane-kinds.txt` | the same for the fifteen pinned Octane benchmarks |
| `controls.log` | three planted faults and the check that met each |

**Collected:** 2026-12-28 from the command line published as Native AOT at Broiler.VM `09a3b0ff`, on Linux x64, by

```sh
python3 eng/census-instructions.py --binary-directory <published> --out <dir> --test262 <checkout> --groups kernels,shapes,cli,test262
python3 eng/census-instructions.py --binary-directory <published> --out <dir> --groups octane --octane <all fifteen> --octane-checkout <checkout>
```

WebAssembly's counts are in [bundle nat-1-001](../nat-1-001/README.md), whose runs print them.

**What it shows.**

- **The counter adds up.** For every program that does the same work in both forms, emitted, routine and dispatched
  together are the instructions the bytecode form dispatches. The profile's own interpreter, which counts for itself,
  agrees for every program but those the universal container adds instructions of its own to.
- **The native form of JavaScript emits almost nothing.** Only four of the six numeric kernels ran an emitted
  instruction, and no program of the other groups did, none of the fifteen Octane benchmarks among them.
- **What is dispatched** in those benchmarks is, first, the reading of variables and constants and the moves of a stack
  that go with it; then integer operators, indexed and named access, jumps on a test, and calls. `octane-kinds.txt` gives
  the order, which is the one stage NAT-3 takes its work in.

**What it does not show.** The kinds of emitted instructions, which emitted code does not record. Any count of an Octane
benchmark is of however many repetitions its second held, so only the proportions of one run mean anything. The
slice of test262 is one of files that need no harness beyond its two preludes, and stands for no more than itself.
