<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-6-001

**What this is.** What stage NAT-6 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be shown: scopes, functions and frames in memory
this component owns, entered, left and read by emitted code, and collected by a collector of its own.

**What it says first: the rule refused the stage, three times.** Under [the rule](../nat-0-001/decision-rule.md) a refused stage is reworked and measured again whole, or it does
not land. What refused it is clause 3, about the bytecode form, each time; clause 2, about the native form, held for all sixteen programs each time. Whether the
stage lands is the owner's to decide, and nothing here decides it. *(Added 2026-12-29, after the bundle was made: the owner decided that it lands, as D8 of
[the ledger](../../native-execution.status.md). No verdict here changes by that.)*

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed.

| File | What it holds |
|---|---|
| `speed-1/`, `speed-2/`, `speed-3/` | every run taken under the rule, each with all its repetitions and its verdict: of `a956fa72`, of `533fb886` and of `97391afc` |
| `placement.txt` | what was looked into after each refusal: instructions executed, and what moving code and data does to the time |
| `test262-ubc-native-stress.report.gz`, `stress-again.txt` | the whole pinned test262 suite under the stress mode, and what the clock ended there taken again with time to spare |
| `test262-ubc-native.report.gz` | the whole suite in the native form without it |
| `native-form-windows-latest.log`, `native-form-ubuntu-24.04.log` | the full lane's job on both conventions, the whole of test262 in the bytecode form, the native form and under stress among it |
| `memory.txt` | the smallest live-memory allowance the stage's two loops complete on, at three lengths |
| `loads.txt` | how many times a program that keeps loading code may do so under each form's default allowances |
| `controls.log` | faults planted one at a time, and what the random programs said of each |
| `collector.txt`, `collector.patch` | random programs while the .NET collector runs at every entry to managed code, from another thread, and together with the stress mode |
| `census.txt`, `kinds.txt`, `octane-census.txt`, `octane-kinds.txt` | what executed each program's instructions |
| `octane.txt` | Octane beside the verdict |

**Collected:** 2026-12-29 at Broiler.VM `97391afc` unless a file says otherwise. The two logs are from GitHub's hosted machines; the rest from a container on Linux x64 with
four processors.

**What it shows.**

- **The whole of test262 under the stress mode** gives the bytecode form's verdict on every variant, but for those the clock ended first, which give it when they have the time.
  The mode collects at every routine and every allocation and writes over what it gives back.
- **Both loops stay within a fixed live-memory allowance.** The smallest one each completes on is the same at every length tried.
- **The larger machine code fits the default allowances**, with less to spare than NAT-4's: most of the loading programs end after somewhat fewer loads.
- **Clause 2 held for every program**, each time.
- **The refusals are of the bytecode form, which does what it did.** Each run was of another build, because the code had changed: twice in the collector and what makes one due, which
  a bytecode run never comes to. The second run fails for `fib` alone; the third passes `fib` and fails for five others that had passed. The two images have the same instructions in every
  function a bytecode loop is in, 32 bytes further on in one than in the other, and the same four loops are within four hundredths of the control in one and past nine in the other
  (`placement.txt`). So the clause is met or not by where the linker puts the loop. That is a reason to doubt the clause and not a pass. No fourth run was made.
- **The stage's first build was at fault, and the suite did not say so.** Octane's TypeScript did not finish. Every mention of a long text was weighed as so much new memory, and
  most reads of it had everything the program keeps gone through. It was found by the census, and repaired between the first run and the second.
- **What a planted fault does.** Twelve of thirteen were met, two of them only once the generator had been widened; the thirteenth changes nothing.
- **Both collectors at the worst moments**, apart and at once, changed no answer.

**What it does not show.**

- **Why 32 bytes matter to the bytecode form's loop**, or how to have them not matter.
- **That every program gained.** `octane.txt` has programs that are slower than NAT-4 left them, and one or two that read below the control. What is an object is now reached through a table,
  until NAT-7 moves objects; and a program that hands the library very many closures pays for finding out who still holds them.
- **That a host's own live-memory ceiling suffices.** This form counts memory the others do not ([JSC-345](../../../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-345)).
- Octane on Windows. A whole run of the suite on a trimmed or Native AOT image.
