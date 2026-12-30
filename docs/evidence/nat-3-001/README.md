<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-3-001

**What this is.** What stage NAT-3 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be shown: JavaScript's core run by
machine code, with the bytecode form's answers, and judged for speed by [the rule](../nat-0-001/decision-rule.md).

**What it says first: the rule refused the stage, three times.** Under the rule a refused stage is reworked and measured again whole, or it does
not land. What refused it is clause 3, about the bytecode form, each time; clause 2, about the native form, held for all sixteen programs
each time. Whether the stage lands is the owner's to decide, and nothing here decides it. *(Added 2026-12-28, after the bundle
was made: the owner decided that it lands, as D7 of [the ledger](../../native-execution.status.md). No verdict here changes by that.)*

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed.

| File | What it holds |
|---|---|
| `speed-1/`, `speed-2/`, `speed-3/` | every run taken under the rule, each with all its repetitions and its verdict |
| `placement.txt` | what moving the interpreter's loop does to `property-loop`, and instruction counts |
| `census.txt`, `kinds.txt` | the census taken again: what executed each program's instructions, and the kinds of what was not emitted |
| `octane-census.txt`, `octane-kinds.txt` | the same for the fifteen pinned Octane benchmarks |
| `native-form-windows-latest.log`, `native-form-ubuntu-24.04.log` | the lane's steps `fixture`, `cli`, `programs` and `test262` on both conventions |
| `test262-ubc-native.report.gz` | the whole pinned test262 suite in the native form, on Linux |
| `controls.log` | six faults planted one at a time, and what the random programs said of each |
| `collector.txt`, `collector.patch` | random programs while the collector runs at every entry to managed code, and from another thread; how the build was made |
| `loads.txt` | how many times a program that keeps loading code may do so under each form's default allowances |
| `references.txt` | the second half of the probe of the roadmap's section 3 |

**Collected:** 2026-12-28, at Broiler.VM `e230f2b7` where no other commit is named. The logs are from the pull request lane on GitHub's hosted
machines, the rest from a container on Linux x64 with four processors.

**One change came after.** The first `loads.txt` showed that this form's default allowances ended such a program several times sooner than the bytecode form's.
What the verifier charges for writing the code, and the defaults, were changed for it, in the commit that adds this bundle, and `loads.txt` is of that commit. No emitted
byte changed: the code of 183 programs, 15 MB of it with seven of Octane's among them, was compared by hash. So the runs above stand for it, and the speed
judgment, which is of `e230f2b7`, was not taken again.

## The speed judgment

The control is `09a3b0ff`. The script is `eng/measure-native-speed.py`, which was committed at `80b80eff`: before any candidate was, and after one existed in a
working tree. The rule asks for it before one exists.

| Run | Candidate | Clause 1 | Clause 2 | Clause 3 fails for |
|---|---|---|---|---|
| 1 | `388d612c` | valid | holds for all sixteen | eight programs |
| 2 | `16fb73f8` | valid | holds for all sixteen | `property-loop`, `call-recursive`, `loop-integer` |
| 3 | `e230f2b7` | valid | holds for all sixteen | `property-loop` |

- **The first refusal was of a fault.** The change had made every call of the bytecode form dearer, by work only a run over cells needs. Two commits
  took it out, and `placement.txt` has the counts. The first run was also taken on a busier machine than the others, and part of its first warm-up
  repetition beside another program of ours.
- **The last one is of a program whose instructions did not change.** The bytecode form of `property-loop` executes what the control's executes. It measures
  slower than the control. So do builds of **the control itself** in which code that never runs moves the interpreter's loop by some bytes: one of three in
  one session and all three in another, by as much as the candidate or more; and the candidate moved the same way measured close to the control. The two
  sessions do not agree about each build, so this does not prove that the loop's place is the cause. It shows that on this program and this machine
  builds that do the same work differ by more than the clause allows.
- **That is a reason to doubt the clause and not a pass.** The rule may be changed by no file written after a candidate was timed. No fourth run was made: with nothing left to
  rework, it could only have asked again until the answer changed.
- **"Not slower" is not "faster".** `generator-loop`, whose suspensions are still dispatched, and `property-loop` measure slightly slower in the native form
  than in the control, within what the rule allows.

## What else it shows

- **No instruction of a kind the stage covers is dispatched**, over the kernels, the shapes, the command line's programs, a slice of test262 and Octane.
  What is dispatched is of kinds stage NAT-4 covers. The three counts of every program add up to the bytecode form's.
- **The same verdict on every variant of test262** as [bundle nat-1-001](../nat-1-001/README.md) retains for the bytecode form, on Linux; on Windows for the lane's selection.
- **Random programs** print the same, end the same way, execute the same number of instructions and complete on the same smallest fuel in both forms,
  on Linux and Windows. Each of six planted faults is met; one was met only after the generator was widened.
- **The probe, in both its halves.** Emitted code that writes a value's number and tag beside a live reference loses nothing while the collector runs: that is the check
  `native-writes-beside-references` of either log. The same loop with one instruction more, which clears the reference, ends its process: `references.txt`.
- **The collector at the worst moments** changed no answer.

- **A program that keeps loading code** may do so at least as often as in the profile's own container. Against the bytecode form two of seven, `classes` and
  `statements`, stop somewhat sooner, at an allocation default that is the hard maximum already.

**What it does not show.** A whole run of test262 on Windows, or on a trimmed image. The collector at every entry and from another thread at the same time. That
the known departure, about a running sloppy function's legacy `arguments`
([JSC-343](../../../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-343)), is the only one. Speed on any machine but the one it was measured on.
