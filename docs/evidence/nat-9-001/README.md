<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-9-001

**What this is.** What stage NAT-9 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be shown: what loading costs, that the native form tells a program and whoever watches it
what the bytecode form does, and that it is as fast as it was.

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed.

| File | What it holds |
|---|---|
| `loading.txt`, `loading.patch` | a program that mostly loads code and a very small one, in every form, before the stage and after it, and where the time and the allocation go; the patch is what marks the phases |
| `loads.txt` | how many times a program that keeps loading code may do so under each form's default allowances |
| `speed-1/` | the one whole run of the measure of [the rule](../nat-0-001/decision-rule.md) with [the clause 3 of decision D9](../nat-6-002/proposed-clause-3.md), of `16d7ad11`, with all its repetitions |
| `bytecode-time.txt` | the bytecode form's time taken again for the programs whose median had moved in that run, over seven builds |
| `octane.txt` | Octane beside it |
| `images.txt` | the whole of test262 out of images published for `linux-x64`, as Native AOT and trimmed, in the bytecode form and in the native form |
| `native-form-windows-latest.log`, `native-form-ubuntu-24.04.log` | the full lane's job on both conventions, the whole of test262 in the bytecode form, the native form and under the stress mode among it |
| `native-form-windows-latest-9d911dd7.log` | the pull request's job of an earlier commit, in which Windows ended the process at returns that went back to no call |
| `controls.log` | faults planted one at a time in what the stage wrote anew, and what the random programs and the diagnostics programs said of each |
| `census.txt`, `kinds.txt` | what executed each program's instructions |
| `memory.txt` | the smallest live-memory allowance two loops complete on, at several lengths |

**Collected:** 2026-12-30 at Broiler.VM `16d7ad11` unless a file says otherwise. The three logs are from GitHub's hosted machines; the rest from a container on Linux x64 with four processors. The commit that adds this
bundle changes no product code.

**What it shows.**

- **A program that mostly loads code takes about three tenths of the time it did in either bytecode form, and under four tenths in the native one.** Most of what is gone was in every form, had nothing to do with machine
  code, and grew with the length of a source times the number of its functions.
- **The native form still costs more to load than the bytecode form, by about half of what that costs**, and a very small program takes a little over half a millisecond longer in it. Its code is about six times
  as long as the container it is written for, where it was about nine times.
- **Code may be loaded in it about as often as in the bytecode form** before the default allowances end a program that does nothing else. At NAT-8 it was up to a little over a quarter less often.
- **No measured shape is slower for it.** The measure holds for all sixteen programs, in the first whole run taken. It gives no verdict, because the rule names the stages it judges and this is none of them.
- **Stacks, positions and uncaught errors are the same in both forms**, out of each kind of place that raises one, and the clock ends a loop in either. Nothing had compared them: test262 never looks at a stack.
- **The machine's stack can be walked through emitted code**: by the chain of frame pointers, and on Windows by the system's unwinder, which finds the caller, its stack and its registers from each instruction
  of the entry and from behind it.
- **The whole of test262 gives the bytecode form's verdict on every variant**, on Linux and on Windows, under the stress mode too; and out of a Native AOT and a trimmed image on Linux.

**What went wrong, and what it says of the checks.**

- **For some commits emitted code returned to where nobody had called from.** Every answer was right, so no comparison of the forms could say so. The Windows machine has a processor that keeps its own record of who called,
  and mended it quietly at each such return; a system told to be strict ends the process. The lane is strict for one step now. It ended most of the programs in the native form and none in the bytecode form,
  and ends none since. NAT-1's bundle had named this as not shown.
- **A check of the stack walk passed though the frame was not there.** The caller's frame pointer shone through, and the chain lacked one place. It asks where the frame lies now.
- **Two planted faults were met by nothing** until the random programs let an instruction get used to adding a field before something up the chain answered for its name, and until a program the clock does not end was
  stopped by the check itself, which had waited for it for good.
- **Two things that were shared to make the code shorter made programs slower**, and are written out again: the jump that enters a function, and the call of a routine that often goes on elsewhere.

**What it does not show.**

- **That the bytecode form's time did not move.** Four kernels take about a tenth longer in it than at NAT-8, with a little less work. `bytecode-time.txt` has two builds between which the time changes by as much, that differ
  in nothing the bytecode form runs. So it is where the loop comes to lie in the image, on this processor; what would make it lie well was not looked for.
- **A debugger's own walk.** The unwinder and the frame pointers are what debuggers and profilers use; no debugger was run on Windows, and `gdb` on Linux, which guesses where it has no description, comes out at the caller with
  places in between that are none.
- **How the loading of a program is spread over the rest.** Reading the container, checking it and walking it, which every form does, is now more than half of what the bytecode form spends beyond the front end, and the native form
  reads each number of an artifact against its allowance one at a time as they all do.
- The collector of .NET at irregular moments against this build: nothing it touches changed since [nat-8-001](../nat-8-001/README.md). Octane on Windows. A Windows image compiled ahead of time running the native form.
  Windows and Linux on ARM have no native form.
