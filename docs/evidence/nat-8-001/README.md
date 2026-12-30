<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-8-001

**What this is.** What stage NAT-8 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be shown: strings and the library's functions, read, compared and called by emitted code.

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed.

| File | What it holds |
|---|---|
| `speed-1/` | the one whole run taken under [the rule](../nat-0-001/decision-rule.md) with [the clause 3 of decision D9](../nat-6-002/proposed-clause-3.md), of `d8f748f1`, with all its repetitions and its verdict |
| `bytecode-time.txt` | the bytecode form's time taken again for the programs whose median had moved in that run |
| `native-form-windows-latest.log`, `native-form-ubuntu-24.04.log` | the full lane's job on both conventions, the whole of test262 in the bytecode form, the native form and under the stress mode among it |
| `collector.txt`, `collector.patch` | the native form while the .NET collector runs at irregular moments, over nearly the whole of test262 |
| `controls.log` | nineteen faults planted one at a time, what the random programs said of each, and which of them they had to be widened for |
| `census.txt`, `kinds.txt`, `octane-census.txt`, `octane-kinds.txt` | what executed each program's instructions |
| `memory.txt` | the smallest live-memory allowance loops complete on, texts among them, at several lengths |
| `loads.txt` | how many times a program that keeps loading code may do so under each form's default allowances |
| `octane.txt` | Octane beside the verdict |

**Collected:** 2026-12-30 at Broiler.VM `d8f748f1`. The two logs are from GitHub's hosted machines; the rest from a container on Linux x64 with four processors. The commit that adds this bundle changes no
product code. It changes `eng/check-native-programs.py`, as told below, and `controls.log` says which form of that script said what.

**What it shows.**

- **The rule accepts the stage**, in the first whole run taken under it. Clause 2 holds for all sixteen programs, and so does clause 3, the bytecode form's work.
- **The whole of test262 gives the bytecode form's verdict on every variant**, in the native form and under the stress mode, on Linux and on Windows. What the clock ended in one form alone was
  taken again there with an hour.
- **A program may replace a built-in at any moment.** The random programs replace each of the thirteen that emitted code does itself, `call` and `apply`, and others, between two calls from one place, and agree with the bytecode
  form in what they print, how many instructions they execute, and for one in three the smallest fuel they complete on.
- **What is said to be done without a routine is.** The answer is the same either way, so twenty loops are counted as well: none calls a routine as often as it goes round.
- **All nineteen planted faults are met**, by the script as this bundle's commit has it.
- **Loops that make, cut, compare and push texts complete on the same allowance at both lengths tried**, and those of the stages before as they did.

**What went wrong, and what it says of the checks.**

- **Emitted code left its own built-ins to the routine in the deepest frame a program was in.** Nothing had said so: every answer was right, and only a planted fault that no program met gave it away. The first
  build that was thought ready had this, and it compared two texts of one length by a routine always. Both were mended before anything was judged, and the twenty loops exist since.
- **The smallest fuel was looked for in the wrong programs.** The script took every so-many-th seed for it and chose the kind of program by the seed as well, so with six kinds and every third seed it looked at two
  kinds, and on the hosted machines, with every sixth, at one, the numeric. What a call of the library costs was hardly compared at all. A planted fault that nothing met showed it. It now takes one in so many of each kind, and 240 programs agree.
  The two logs here are from before that. NAT-7's bundle had five kinds, of which its choice met all; NAT-6's had four, of which it met one.
- **Two more planted faults were met by nothing** until the generator wrote functions that change a parameter and then hand `arguments` on, and lists whose next element a setter up the chain answers for. The
  product was right about both. A third was met by one program of 240, by luck; every program of its kind ends with that case now, and with each function replaced halfway.

**What it does not show.**

- **That the bytecode form's time did not move**, by the clause as it was: three medians had, and in `bytecode-time.txt` the smallest of eleven runs has the same three four or five hundredths above the control's, most of
  it there since NAT-7. Their work went down a little and an empty program takes what it took. What costs the time was not found.
- **That every text operation is emitted.** `+` is a routine, as the stage asks. So are `typeof` and what is compared with its answer, `<` between texts, a text as a condition, `substring`, `indexOf` and the rest of the
  library, `instanceof` and `in`: the kinds in `octane-kinds.txt` say what that leaves.
- **That every program gained.** In `octane.txt` `raytrace` and `pdfjs`, which NAT-7 had left below the control's bytecode form, are well above it. `code-load` is still a quarter below, and `regexp` where the control is.
  `earley-boyer` is above the control and below what NAT-4 and NAT-6 had made of it.
- **That more code can be loaded.** Most of the loading programs end within a few loads of where they did at NAT-7, sooner than in the bytecode form.
- **That a loop that makes a `Map` on every pass stays within an allowance.** It does not, in any form.
- Octane on Windows. A whole run of the suite on a trimmed or Native AOT image. Windows and Linux on ARM have no native form.
