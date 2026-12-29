<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-7-001

**What this is.** What stage NAT-7 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be shown: ordinary objects and arrays in memory this component
owns, read, written and made by emitted code.

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed.

| File | What it holds |
|---|---|
| `speed-1/` | the one whole run taken under [the rule](../nat-0-001/decision-rule.md) with [the clause 3 of decision D9](../nat-6-002/proposed-clause-3.md), of `99d2085b`, with all its repetitions and its verdict |
| `bytecode-time.txt` | the bytecode form's time taken again for five of the programs whose median had moved in that run |
| `native-form-windows-latest.log`, `native-form-ubuntu-24.04.log` | the full lane's job on both conventions, the whole of test262 in the bytecode form, the native form and under the stress mode among it |
| `native-form-windows-latest-9e543c73.log` | the same job of an earlier commit, which met a fault |
| `collector.txt`, `collector.patch` | the native form while the .NET collector runs at every entry to managed code, without pause, and at irregular moments; and that fault, reproduced and gone |
| `controls.log` | faults planted one at a time, and what the random programs said of each |
| `census.txt`, `kinds.txt`, `octane-census.txt`, `octane-kinds.txt` | what executed each program's instructions |
| `memory.txt` | the smallest live-memory allowance loops complete on that leave circles behind, at several lengths |
| `loads.txt` | how many times a program that keeps loading code may do so under each form's default allowances |
| `octane.txt` | Octane beside the verdict |

**Collected:** 2026-12-29 at Broiler.VM `99d2085b` unless a file says otherwise. The three logs are from GitHub's hosted machines; the rest from a container on Linux x64 with
four processors.

**What it shows.**

- **The rule accepts the stage**, in the first whole run taken under it. Clause 2 holds for all sixteen programs, and so does clause 3, the bytecode form's work.
- **The whole of test262 gives the bytecode form's verdict on every variant**, in the native form and under the stress mode, on Linux and on Windows. What the clock ended in one form alone was
  taken again there with an hour.
- **Random programs that change prototypes, layouts and elements between accesses agree with the bytecode form.** Fourteen of fifteen planted faults are met by them, seven of those only once the
  generator had been given programs that let an instruction get used to something first. The fifteenth changes nothing.
- **Ordinary property and element access is emitted**: neither an element read nor one written is among the measured shapes' routines, and a named property nearly only where its object is no
  ordinary one, a string among them.
- **Loops that leave closures, scopes, objects and arrays in circles complete on the same allowance at every length tried.**

**What went wrong, and what it says of the checks.** The build that was to be judged had passed every check there was here, both whole suites among them, when GitHub's Windows machine met one variant of
101761 that ended as an internal defect. The .NET collector had run between two instructions of managed code, where nothing held an object any more whose block was about to be read. The torture this
bundle's predecessor used runs that collector at entries to managed code, and never between. It does now, and met the fault in about one run of thirty. A run under the rule had been begun of that
build; it was stopped when this became known, and had written nothing.

*(Added 2026-12-29, after the bundle was made.)* **The judged build has one more fault, which nothing here met.** An array of 65536 elements or more that the library made lies in memory of its own, which is
given back whole; the table went on naming it, and a later collection ended the run as an internal defect. It was found while NAT-8 was built, by a program written for something else, and is repaired in that
stage's commits; `src/tests/cli/runs/a-very-large-array-is-let-go.js` ends that way on every run of `99d2085b`. The repair is in the collector alone, which no program the rule times keeps such an array for,
and the verdict was not taken again.

**What it does not show.**

- **That every program gained.** In `octane.txt` `raytrace`, `earley-boyer`, `pdfjs` and `code-load` read below NAT-4's form, and below the control's bytecode form
  too, by a quarter or more; `regexp` reads a little below both. `raytrace` makes an object of its arguments at every construction, which only managed
  code can, and each value in one is then held from both sides; what costs the others was not looked into one by one. That is the library's side of the matter, and NAT-8's.
- **That more code can be loaded.** The machine code is larger again, and most of the loading programs end after fewer loads than at NAT-6.
- **That the bytecode form's time did not move**, by the clause as it was: six medians had. The smallest of seven runs an hour later has them within a few hundredths of the control's.
- **That the fuel is the same to the unit where a program catches its own stack overflow.** The native form charges four units too few for each. It was found when NAT-8 was begun, is older than this
  stage, and is repaired there.
- Octane on Windows. A whole run of the suite on a trimmed or Native AOT image. Windows and Linux on ARM have no native form.
