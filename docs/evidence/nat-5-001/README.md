<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-5-001

**What this is.** Stage NAT-5 of [the native execution roadmap](../../native-execution.roadmap.md): whether JavaScript's guest data moves into memory this
component owns, measured on a prototype that is thrown away, by [a rule](decision-rule.md) committed before the prototype existed.

**What it says: OWNED.** Every clause of the rule holds, so the measurement recommends the move. [JSD-0092](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0092-guest-data-in-memory-this-component-owns.md)
is the record that proposes it. **Decision D5 is the owner's, and nothing here takes it.** *(Added 2026-12-29, after the bundle was made: the owner took it, for the move.)*

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed. The figures are of a prototype that leaves things out, listed below. They
say that the design is worth building, and not how fast the finished form will be.

| File | What it holds |
|---|---|
| [`decision-rule.md`](decision-rule.md) | the rule, committed at `258f30e7`, before a line of the prototype |
| `programs/` | the programs it names that are not elsewhere in the tree, and each cut down in size |
| `run-1/` | the one run taken under the rule, with all its repetitions and its verdict |
| `shares.txt` | how many entries to a routine each design would have avoided, over the fifteen pinned Octane benchmarks |
| `prototype.patch` | the prototype, against `258f30e7` |
| `counting.patch` | the build that counts, against the same commit |
| `circles.txt` | memory held by circles between a guest object and a library object, at each step of the prototype |
| `code-size.txt` | how much machine code each writes |

**Collected:** 2026-12-29, on Linux x64 with four processors, in a container. Arm K is `258f30e7`, whose product files are those of `7636cc56`. The script is
`eng/measure-owned-memory.py`, committed with the rule.

## The clauses

| Clause | Says | Result |
|---|---|---|
| 1 valid | right answers, the same smallest fuel, the stress mode, the planted fault met | holds for every program; the fault was met by all fifteen |
| 2 worth it | at most half the time for five of seven data programs, none slower | holds for all seven |
| 3 collector | no slower, and at most twice the memory, on four programs that allocate | holds for all four |
| 4 boundary | at most a quarter slower where the library is not converted | holds for all three; none is slower at all |
| 5 matters | the median share of routine entries avoided over Octane is at least half | holds |
| 6 no cheaper | the pinned design avoids less than four fifths of that | holds: it avoids well under half of it |

## What changed after the rule was committed

- **The script gives every arm a larger allowance of live memory** (`dbc4e044`). `cycle-through-library`, which no clause judges, spends the default in today's form as well, because
  the profile charges an entry of a `Map` and never gives the charge back. That is known
  ([JSC-288](../../../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-288)) and not this stage's.
- **The prototype was repaired once, before anything was judged.** Its first collector never freed a guest object and a `Map` that hold each other, which the rule's program for that
  showed. `circles.txt` has what it took.
- **It was run now and then while it was built**, to see that its answers were right and its memory was given back. No run but the retained one was timed against arm K.

## What flatters the prototype

- **It leaves out what the rule lets it**, and ends a program that needs it: throwing, suspending, `eval`, modules, arrow functions and classes, accessors, symbols, elements of typed arrays, arrays with
  holes. The finished form pays for some of it on paths these programs take, such as asking whether a property may be written.
- **A call records less.** Today's records what a stack trace, a module's name and a sloppy function's `caller` need. The prototype's frame holds the function and the place it returns to, from which a trace could be
  made, and nothing makes one. It does not replace the frame of a strict tail call.
- **The programs are small.** Each has one or two layouts at an instruction, and its data fits the processor's caches, `live-heap` apart.
- **Its machine code is written by one side only.** Nothing verifies it.

## What does not flatter it

- Its time includes writing its own machine code beside today's, which the program was already compiled to.
- Every reference is checked for its generation at every use, and every cell of a frame is emptied when a call begins, so that the collector never meets a leftover.
- `string-loop` gains little: strings stay managed objects behind handles, and joining two is a routine.

## What it does not show

- **Whether the count is worth in time what it is worth in number.** The fifteen Octane programs were counted and not run on the prototype, which cannot run them.
- **Memory below the measuring script's own.** A child reports at least what the process that started it held, so the data programs show one same figure in every arm. The allocation programs, which clause 3 judges, are all above it.
- **Windows, another processor, or a second machine.** One run on one machine.
- **How the machine code fits the allowances.** The prototype writes about two to three times today's, and the native form's default for allocation is the hard maximum already
  ([bundle nat-3-001](../nat-3-001/README.md)). NAT-6 has to answer that.
- **PINNED's speed.** It was counted, as the rule says, and not built.
