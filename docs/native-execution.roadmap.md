<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Everything native when native is asked for — roadmap

**Date:** 2026-12-28. **State:** a plan; nothing here is accepted, and
[its ledger](native-execution.status.md) says what has happened to each stage *(corrected later the same day, when
the owner had NAT-0 and NAT-1 started: this read "No stage below is started")*.
**Asked for by** the repository owner on that date: a roadmap to execute everything as native code, if native code
is requested. **Owner:** the Broiler.VM architecture owner; every role named below is held by that one person
(EX-30).

**In short.** Asking for native code mostly does not give it today: under `--ubc --native` an ordinary JavaScript
function still runs in a managed loop that reads its instructions one by one. This plan ends that in two steps.

- **Step A (NAT-0 to NAT-4)** emits machine code for every instruction, over the values the engine has now, and calls
  one compiled routine directly for what the emitted code does not do itself. When it is done, no JavaScript or
  WebAssembly instruction is interpreted.
- **Step B (NAT-5 to NAT-9)** moves guest data into memory this component owns, so that variables, calls and objects no
  longer need those routines on their common paths. It is a decision to be taken on a measurement, and step A stands
  without it.

This document carries no figure and makes no claim about speed. Where it rests on something seen once and kept
nowhere, it says so, and the stage that will repeat and keep it is named.

## Contents

1. [What "native" will mean](#1-what-native-will-mean)
2. [Where it stands](#2-where-it-stands)
3. [What makes it hard, and what has been learned](#3-what-makes-it-hard-and-what-has-been-learned)
4. [The stages at a glance](#4-the-stages-at-a-glance)
5. [The stages](#5-the-stages)
6. [What every stage owes](#6-what-every-stage-owes)
7. [Decisions the owner takes](#7-decisions-the-owner-takes)
8. [Records and rules that have to move](#8-records-and-rules-that-have-to-move)
9. [Risks, and when to stop](#9-risks-and-when-to-stop)
10. [What this does not plan](#10-what-this-does-not-plan)

---

## 1. What "native" will mean

Every guest instruction a run executes is one of three kinds:

| Kind | Meaning | In a native run |
|---|---|---|
| **Emitted** | Machine code this component wrote does the work | yes |
| **Routine** | Emitted code calls one compiled function of the runtime, chosen when the code was emitted, for that one operation: a string concatenation, a property lookup that missed, a library function | yes |
| **Dispatched** | Something reads the instruction at run time to find out what to do | **never** |

**The rule: a run that asked for native code dispatches nothing.** That is the distinction
[the backend roadmap](../src/Broiler.VM.Profile.JavaScript/docs/roadmap.backends.md#current-execution-behavior-2026-10-07)
already draws, in its words: "Ordinary runtime helpers are compatible with compiled execution; helpers that re-enter
the opcode dispatcher are the remaining distinction here."

**It covers every guest program and every way into one**: the main program and the modules it imports; code made at
run time by `eval`, `Function` and `import()`; and code entered from the library or the host - callbacks, accessors,
proxy traps, generators, promise jobs, further realms and agents.

**It is never met by quietly doing something else.** Where this machine or this build cannot run a program natively,
the request is refused by name before the program starts.

The engine and its library are C#. The .NET toolchain compiles them to machine code with the host, so they are
routines in the table above and not guest instructions.

**One exception is open: regular expressions.** A pattern is interpreted by a separate package, and whether that counts
is decision [D4](#7-decisions-the-owner-takes). Until it is taken, a native run names it as an exception and does not
hide it. *(Closed 2026-12-30 by NAT-10: a pattern has machine code of its own.)*

## 2. Where it stands

What ran when each form was asked for, read from the code before stage NAT-0 began. NAT-1 has since closed the smaller
gaps at the end of this section, NAT-2 has emptied the WebAssembly row's last column, and NAT-3 was refused by its
rule and landed by the owner's decision D7, and NAT-4 has emptied the first row's; [the ledger](native-execution.status.md) says how each stands. `--native` alone now names the form in the
table's first row.

| Asked for | Emitted | Dispatched |
|---|---|---|
| JavaScript, `--ubc --native` | The arithmetic of a *typed body*: a function whose loops are arithmetic nearly throughout, over parameters and `let` or `const` variables no closure reaches | Every other function, whole: its first instruction hands the run to `JsEngine.RunRows` |
| JavaScript, `--native` alone (the baseline form) | Jumps between blocks | Every instruction, a block at a time |
| JavaScript, `--value` (opt-in, not adopted) | Arithmetic, comparisons, jumps, variables no closure reaches, returns, and the call instruction itself | The rest, through the interpreter's own body |
| JavaScript, `--numeric --native` | Everything it accepts | Nothing; it refuses any program that is not numeric |
| WebAssembly, the harness's `--native` | Most arithmetic, comparisons, conversions, locals and jumps | Memory access, calls and returns, globals, jump tables, division, rounding |
| Regular expressions, in every form | Nothing | The whole match, by the machine inside the `Broiler.Regex` package |

**Typed bodies are rarer than their description suggests.** A `var` starts as `undefined`, and the analysis gives up
on a loop variable that does. In a count taken in a working tree and kept nowhere, not one of the Octane programs
counted ran a single emitted instruction. NAT-0 repeats that count and keeps it.

**Smaller gaps a caller meets today:**

- nothing reports how much of a run was native, so the gap above is invisible from outside;
- `--native` insists on the name of a backend, though a process can only run one of them;
- `--ubc --native` with the other platform's calling convention is found out only when the program is entered, and
  is reported as a defect of the host and not as a refusal;
- a program that keeps loading code runs out of the default allowances sooner in the native form than in the
  bytecode one, because the verifier charges for writing the emission again;
- the Windows form is emitted and verified, and has never been executed.

*(Noted 2026-12-30.)* None of the five is left. NAT-0 and NAT-1 closed the first three and the last, and NAT-9 the fourth: the native form
may load code about as often as the bytecode form under each form's default allowances. The table's second and third rows are gone
altogether, by decision D6 of the same day: the profile's own container has no machine code for the whole language any more.

## 3. What makes it hard, and what has been learned

**The garbage collector does not know about emitted code.** A JavaScript value here is a cell with a number, a tag
and a managed reference, and .NET may move what the reference points at whenever it likes. So emitted code may hold
no managed reference (route [MVP-3](mvp.md#5-routes-taken-without-a-decision)). A probe on this document's date, kept
nowhere, sharpens that. Native code that wrote numbers and tags into pinned cells while the collector ran did no
harm. Native code that also *cleared* the reference beside them crashed the process in some runs. **Emitted code
neither reads nor writes a reference field, not even to clear one.** NAT-3 repeats both halves and keeps them.

**Leaving emitted code is affordable. What was done around it was not.** The value form
([JSD-0035](../src/Broiler.VM.Profile.JavaScript/docs/decisions/0035-the-value-form-emitted-semantics-over-nan-boxed-values.md))
is the earlier attempt at this, and
[its measurement](../src/Broiler.VM.Profile.JavaScript/docs/evidence/jsv-4-001/README.md) refused it. A profile of its
property loop on this document's date, kept nowhere, shows where the time goes: charging the meter at every helper,
copying values in and out of its own representation, entering the interpreter's body for one instruction, and looking
the property up afresh. The transition itself is a small part. So a direct routine that takes its operands where they
stand, remembers the last lookup and charges nothing by itself is a different design, and worth building first.

**The form is fixed when the program is compiled.** There are no tiers, nothing is recompiled from what a run
observes, and the verifier writes the bytes again and compares them. What a run learns - which layout an object had
at this instruction - is kept as data the emitted code reads, in the instance and never in the artifact
([invariant 5](roadmap.md#2-engineering-invariants)).

**Hence two steps.** Step A keeps the engine's cells and removes the dispatch. Step B changes where guest data
lives. Under the rules above that is the only way emitted code can read a property or a captured variable without
leaving.

## 4. The stages at a glance

| Stage | After it | Size | Waits on |
|---|---|---|---|
| **NAT-0** Count it | A run says how much of it was emitted, routine and dispatched, and can be told to refuse the last | small | - |
| **NAT-1** One native form | `--native` means one thing, picks this machine's backend, refuses cleanly, and has run on Windows | small | NAT-0 |
| **NAT-2** WebAssembly | A WebAssembly module runs with nothing dispatched | medium | NAT-0 |
| **NAT-3** JavaScript's core | Every function's control flow, numbers, tests and local variables are emitted; common operations are direct routines | large | NAT-1; shares frames with NAT-2 |
| **NAT-4** All of JavaScript | **Nothing is dispatched, in any program, regular expressions apart. The goal is met** | large | NAT-3 |
| **NAT-5** Where data lives | A decision on step B, on a retained measurement | small | NAT-4 |
| **NAT-6** Variables and calls | A guest call and a captured variable stay in emitted code | large | NAT-5 |
| **NAT-7** Objects and arrays | Property, element and allocation fast paths stay in emitted code | very large | NAT-6 |
| **NAT-8** Strings and library | Common string, `Math` and array operations no longer build argument lists | medium | NAT-7; `Math` after NAT-3 |
| **NAT-9** Finish | Loading cost, diagnostics, support records; the older native forms go, if the owner says so | medium | NAT-4, for what it finishes |
| **NAT-10** Regular expressions | Patterns are emitted too *(optional; started 2026-12-30)* | large | NAT-4 |
| **NAT-11** `arm64` | The same on `arm64` *(optional; started 2026-12-30)* | large | NAT-9 |

Sizes compare the stages with each other and are not estimates of time. NAT-2 and NAT-3 can run side by side. Each
stage lands on its own and leaves every other form working, and the bytecode form stays the reference throughout.

## 5. The stages

### NAT-0 — Count it

*Why first: today nobody can see from outside whether a native run was native.*

- Count each executed instruction as emitted, routine or dispatched, per instruction kind, in every form.
  `--count` prints the totals *(corrected 2026-12-28, as it was built: this said "`--runtime`", which every timed run
  of the measuring scripts passes, so counting under it would have changed what they time)*.
- Add `--require-native`: the run ends with a named refusal at the first dispatched instruction. It fails for nearly
  every program at first, which is the point.
- Retain a census - Octane, a slice of test262, the numeric kernels, the WebAssembly suite - and let it order the
  work inside NAT-3 and NAT-4.
- Commit the rule that judges speed before any code it judges: the programs, the comparison, the noise floor, the
  threshold. It compares against the loop the native form replaces today.
- Open this programme's ledger, `docs/native-execution.status.md`.

**Done when** the three counts of a run add up to the instructions the bytecode form executes for the same program *(the
older numeric form excepted, whose fuel is not one unit an instruction)*; a planted dispatch is reported by `--require-native`; the census and the rule are in a bundle.

### NAT-1 — One native form, asked for one way

- `--native` alone means the universal x86-64 form, with this machine's convention (decision
  [D1](#7-decisions-the-owner-takes)). The baseline form keeps working under a name of its own *(until 2026-12-30, when D6 removed it)*.
- Refuse before the program starts, by name, on every host that offers a native form: another processor, the other
  convention, memory that cannot be made executable.
- Bring the cost of checking an emission down, and the allowances to what is left, so that no program runs in bytecode
  and is refused in native under the same defaults. Emit once, not twice, where the process that compiles is the one
  that runs.
- Execute the Windows form: the fixture family, the command line's acceptance list and the WebAssembly suite on the
  hosted Windows runner the lanes already use, with the platform's shadow-stack protection on.

**Done when** the acceptance list passes with `--native` on Linux and Windows; each refusal above has a test; every
Octane program that finishes in bytecode under the runner's settings finishes in native.

### NAT-2 — WebAssembly, wholly native

*Its values are plain words, so there is no collector problem. It proves frames, calls, traps and accounting before
JavaScript needs them.*

- Memory loads and stores inline, with the bounds check, over the pinned memory of
  [WAD-0001](../src/Broiler.VM.Profile.WebAssembly/docs/decisions/0001-the-memory-representation.md); the base is
  read again after a growth and after any call.
- The word operations the emitter still leaves to the loop: division and remainder, minimum and maximum, rounding,
  bit counts, the remaining conversions. The bytes are the same on every machine, so an instruction beyond baseline
  x86-64 is either written as a baseline sequence or is a stated requirement of the form.
- Globals, jump tables, calls, returns and `call_indirect` inline, over frame records in memory emitted code can
  write. Call depth and fuel are counted there and settled with the meter at intervals.
- Traps leave emitted code with their kind and position. `memory.grow` and host functions are routines.

**Done when** the official suite gives the same verdict on every case with nothing dispatched, on both platforms; a
trap at every trapping instruction reports the position the bytecode form reports; a guest recursion ends at the same
call.

### NAT-3 — JavaScript's core

- **No more handing over.** Every function's jumps, tests and returns are emitted, whatever it contains.
- **Numbers and truth values inline, in place.** The engine's value cells are pinned, with a fixed layout the
  family declares. Emitted code tests the tag, computes on the number and writes both back; any other type goes to a
  routine. The emitter stays free of any language: a table row says "if both are numbers, this word operation; else
  this routine".
- **Variables no closure reaches live in the frame**, by the analysis the value form already has. A `var` that is
  always assigned before it is read stops counting as `undefined`.
- **Operands are not copied to a stack to be popped again.** The emitter tracks where each operand stands and gives
  the routine that place, so `a.b` is one call and not a load and a call.
- **Direct routines for the operations the census puts first**: named and indexed access with the layout last seen,
  globals, calls and construction, addition of strings, object creation. **One implementation each**, which the
  bytecode loop calls too, so the forms cannot drift apart.
- **Fuel is counted in emitted code** and settled in lots, so a routine charges nothing for itself.

**Done when** the census taken again shows no dispatched instruction of a kind this stage covers; the probe of section 3
is a retained check in both its halves; no predeclared program is slower than the loop this replaces, by NAT-0's rule.
Where one is, it is reworked or the stage does not land.

### NAT-4 — All of JavaScript

The instructions left, in groups that can land one at a time:

| Group | Contains |
|---|---|
| Functions | closures, `arguments`, rest and spread, `new.target` |
| Literals | object and array literals, accessors and methods, templates |
| Classes | class creation, `super`, private names, static elements, derived constructors |
| Iteration | `for-in`, `for-of`, destructuring, closing an iterator early |
| Leaving early | `throw`, `catch`, `finally`, `using` and disposal |
| Suspending | generators, async functions, async iteration, `yield*` |
| Names found at run time | direct `eval`, `with`, global `let` and `const` |
| Modules | live bindings, `import()`, `import.meta` |
| Remaining operators | `**`, `in`, `instanceof`, `delete`, key and operand conversions |

- A throw is caught by the managed code that raised it, which finds the handler and answers its emitted address. No
  exception crosses emitted code.
- A generator resumes at the emitted address of its resume point.
- Every way in from the library lands on emitted code: callbacks, accessors, proxy traps, jobs, realms, agents.
- The runner's "let the loop take one instruction" path is deleted. A native program keeps its bytecode for the
  verifier and for diagnostics, and an architecture rule holds that nothing which runs it can reach that code.

**Done when** the whole of test262 in the native form gives the bytecode form's verdict on every variant **with
nothing dispatched**, on both platforms; every Octane program finishes; `--require-native` is no longer an option but
how the native form behaves. **From here on, "native was asked for" means native code ran.**

### NAT-5 — Decide where guest data lives

After NAT-4 every property access and every captured variable is still a routine, because the data is in managed
objects. Whether to change that is decided once, on a throwaway prototype and NAT-0's rule.

| Candidate | What is known |
|---|---|
| Keep managed cells | The state NAT-4 leaves. Nothing new to get wrong |
| Managed cells in pinned arrays, whose address a cell carries *(added 2026-12-29, before anything was measured)* | Needs no collector of its own. Emitted code reads and writes numbers and truth values where they lie, and a routine still moves every reference, enters every function and allocates. Counted at this stage, and prototyped only if the count says it is enough |
| Words and a handle table over managed objects | The value form's design; refused by measurement as it was built |
| **Guest data in memory this component owns, with a collector of its own** | **Recommended for the prototype.** Emitted code reads, writes and allocates directly, and holds no managed reference. It costs a collector, and every library class that keeps a guest value has to say so |
| Generate .NET IL and let the JIT compile it | Excluded: rule B5 forbids it, a Native AOT host cannot do it, and there would be no artifact to verify |
| Hold managed references with the collector held off | Excluded: route MVP-3; it blocks every collection while a loop runs, and leans on object layouts .NET does not promise |

**Done when** a decision record adopts or refuses the change, citing a bundle whose rule was committed first. A
refusal ends step B and leaves NAT-4's result standing; NAT-9 follows either way.

### NAT-6 — Variables, frames and calls

- **The memory.** Fixed blocks that never move. A reference is a number and a generation, checked at every use: a
  stale one stops the run and never reads another object.
- **The collector.** It marks precisely, on the instance's own thread, only while emitted code stands at a call. It
  starts from the frames, the realm and whatever managed code still holds. **A managed object that library code holds
  keeps its guest data alive**, so a class nobody has converted yet costs memory and not safety. *(Added 2026-12-29, from
  NAT-5's prototype: that alone never frees a guest object and a library object that hold each other. The managed object
  has to hold what its block reaches in managed memory as well, and the .NET collector has to be asked for where only such
  objects are left.)*
- **A stress mode** collects at every call and overwrites what it frees, so a missed root fails a test by name.
- Frames, arguments and the variables closures share move there. A call of a guest function, its return and its
  depth and fuel accounting stay in emitted code.
- The memory counts against the live and allocated allowances, and is released when an instance ends. The core has no
  hook for that today, so this stage says how.

**Done when** the whole of test262 passes under the stress mode; a long loop over short-lived closures
stays within a fixed live-memory allowance, and so does one over circles between guest and library objects; the larger
machine code fits the default allowances *(both added 2026-12-29)*; NAT-0's rule holds.

### NAT-7 — Objects and arrays

- An object is a block: the number of its layout, then its slots. Emitted code compares that number with the one the
  instruction last saw and reads or writes the slot. A miss is a routine, which records what it found.
- The same for properties found on a prototype, elements of arrays and of typed arrays, and array length.
- Objects, arrays and closures are allocated in emitted code.
- The library works on the same storage through the object interface it uses now, converted class by class.
- `WeakRef`, `WeakMap` and `FinalizationRegistry` move to this collector, which now decides what is alive.

**Done when** test262 passes under the stress mode; random programs that change prototypes, layouts and elements
between accesses agree with the bytecode form; the census shows ordinary property and element access as emitted;
NAT-0's rule holds.

### NAT-8 — Strings and the library

- Length, character access and comparison of strings without leaving emitted code; concatenation as a routine that
  copies nothing it need not.
- `Math`'s functions, `push`, `pop` and the other calls the census names: called with their operands in place, with
  no argument array built for them. Each is used only while the program has not replaced the built-in.

**Done when** each has a test in which the program replaces the built-in halfway, and NAT-0's rule holds.

### NAT-9 — Finish

- **Loading.** Measure emission and verification against running time for a program that mostly loads code, and for a
  very small one. Shrink what is emitted per instruction.
- **Diagnostics.** Stack traces, positions, pausing and cancellation as in the bytecode form; unwind information, so
  that a debugger or profiler can walk through emitted frames.
- **Records.** The support table, the composition register, the read-me, and the older plans this overtakes.
- **The older forms.** Retire the baseline form, the value form and `JsNativeCompiler`, or keep them: decision D6. *(Taken 2026-12-30: retired.)*

**Done when** the records say what the bundles show, and D6 is taken.

### NAT-10 and NAT-11 — optional

**NAT-10, regular expressions.** A pattern is a guest program too, and `Broiler.Regex` interprets it. Emitting
patterns needs that package to hand over its compiled program. Until then a native run reports pattern matching as a
named exception (decision D4).

*(Started 2026-12-30.)* `Broiler.Regex` hands its program over since its pull request 34, and stays the one place that says what a pattern means and what a step of it costs. The profile turns that program into steps no language is
named in, and the emitter writes them ([JSD-0093](../src/Broiler.VM.Profile.JavaScript/docs/decisions/0093-a-patterns-own-machine-code.md)).

**Done when** no pattern is matched by a machine that reads it in any native run counted; the whole of test262 gives the bytecode form's verdict on every variant, under the stress mode too; random patterns give the same match, groups,
charges and ceilings as the library's machine, and random programs the same output, count and smallest fuel; faults planted in each part are met; and the library's version is a published one.

**NAT-11, `arm64`.** Emitting-only by route MVP-4, because written code must be made visible to the processor's
instruction stream and there was no call for that this component could name. Windows and Apple systems export one;
Linux is the open question. It starts when that has an answer for each platform it would claim.

*(Answered and started 2026-12-30.)* On Linux the compiler's shared runtime library, `libgcc_s.so.1`, exports `__clear_cache`, and
.NET is linked with that library. The arming path calls it, or `FlushInstructionCache`, or `sys_icache_invalidate`, and arms nothing where
there is no such call. The code is the x86-64 emission **rendered** an instruction at a time, so that what an operation comes to is said once.

**Done when** the pinned WebAssembly and JavaScript suites give the bytecode form's verdicts on hosted Linux, Windows and Apple machines
with nothing dispatched, the random programs and the fuel at every ceiling agree there, faults planted in the renderer are met, and what
each instruction comes to is retained and was read back by a disassembler. NAT-0's rule judges the x86-64 form, whose code this stage does not
change, and is not asked of another processor.

## 6. What every stage owes

1. **The same answers.** test262 and the WebAssembly suite: every verdict the bytecode form gives, on Linux and
   Windows, under JIT, trimmed and Native AOT.
2. **Random programs** against the bytecode form, with faults planted first to show that the check can see one.
3. **The collector running at the worst moments**: at every crossing, and from another thread without pause.
4. **The same fuel verdict at every ceiling tried**, and the same call depth.
5. **NAT-0's rule**, on programs named before the code was written. A figure goes into the stage's bundle and nowhere
   else.
6. **The repository's own terms**: the architecture suite, assurance lines on new code marked as unreviewed, the
   ledger row moved in the same change. Nothing here is accepted while [`docs/mvp.md`](mvp.md) defers review.

## 7. Decisions the owner takes

| # | Question | Recommended | Needed before |
|---|---|---|---|
| D1 | What does `--native` alone mean? | The universal x86-64 form. Today it means the baseline form, in which every instruction is dispatched | NAT-1 |
| D2 | Does a direct call of a compiled runtime routine count as native? | Yes. Otherwise the whole library would have to be rewritten as emitted code, and NAT-4 has no end | NAT-0 |
| D3 | What happens on a machine with no backend? | Refuse by name. A fallback would make "native" mean "perhaps" again | NAT-1 |
| D4 | Are regular expressions part of "everything"? | A named exception until NAT-4, then decide on NAT-10 | NAT-4 |
| D5 | Does guest data move into owned memory? | Yes, on NAT-5's measurement, by the rule committed before it *(filled in 2026-12-29; this said "Decide on NAT-5's measurement")* | NAT-6 |
| D6 | Do the older native forms go? This is decision UBC-D-1 of [the universal bytecode programme](universal-bytecode.status.md#decision-points), which was open | After NAT-4, when one form does all they do *(taken 2026-12-30: they go)* | NAT-9 |
| D7 | Does NAT-3 land though NAT-0's rule refused it? *(Added 2026-12-28, when it did.)* | Yes: what is unmet is the bytecode form's time on one program that executes the same instructions | NAT-4 |
| D8 | Does NAT-6 land though NAT-0's rule refused it? *(Added 2026-12-29, when it did.)* | Yes, for the reason of D7: what is unmet is the bytecode form's time on programs whose instructions did not change | NAT-7 |
| D9 | Is clause 3 of NAT-0's rule changed for NAT-7 and NAT-8? *(Added 2026-12-29.)* | Yes, as [proposed](evidence/nat-6-002/proposed-clause-3.md): the bytecode form's work, which can be counted, in place of its time, which where the loop lies can decide | NAT-7's first build is timed |

## 8. Records and rules that have to move

| Record or rule | Today | Moves at |
|---|---|---|
| Route MVP-13 | Emitted code never touches a value slot | NAT-3: it reads and writes a cell's number and tag, and never its reference |
| `UbcContract.Version`, the instruction-table schema | A row is a word operation or the family's | NAT-2 *(corrected 2026-12-28, when it moved: this said NAT-3)*: a row states what it does with a region, and a family hands its regions over. NAT-3: a row may be a guarded word operation with a routine beside it, and a family declares its cell |
| Rules X2 and X3 | Which frames hold no reference; which files declare entry points from native code | NAT-2 and NAT-3, by name |
| Route MVP-8 | The wide manifest's native form calls the interpreter per block | NAT-1, when that form stops being what `--native` means *(ended 2026-12-30 at D6, when the form went)* |
| JSD-0011, rows 1 and 2 | Every guest value is in a managed array the collector traces | NAT-6, only by NAT-5's record, with the security owner |
| A new rule | - | NAT-4: nothing that runs a native program can reach its bytecode. *(Minted 2026-12-28 as X5, which holds that nothing such a run is in names a dispatcher; the byte of an instruction is still read to say what was run)* |

**What does not move:** no managed reference in emitted code; memory is written or executed and never both, through
the one arming path; an artifact is native whole or not at all; nothing is recompiled at run time; an emission is
admitted only when the verifier writes the same bytes.

**Beside the universal bytecode programme.** This plan moves no row of
[its ledger](universal-bytecode.status.md). Where its milestone UBC-6b asks for the whole suites in the native form,
the runs NAT-2 and NAT-4 retain are the ones that could answer it.

## 9. Risks, and when to stop

| Risk | What is done about it | Stop when |
|---|---|---|
| Native ends up slower than the loop it replaces, as the value form did | The rule is written first, and NAT-3 is judged before the rest of the language is built on it | A stage misses the rule and rework does not fix it |
| Wrong machine code corrupts the process and not just an answer | Same bytes written twice and compared; random programs; planted faults; Windows and Linux from NAT-1 | A crash whose cause is not found |
| The collector races with emitted code | No reference field is touched, from the first stage; the race is a retained check | Any design that needs an exception to that |
| The new collector misses something alive | Generations fail closed; the stress mode; unconverted classes keep data alive | A verdict that differs only under stress and is not understood |
| Interpretation creeps back in | It is counted from NAT-0 and forbidden by a rule from NAT-4 | - |
| Artifacts grow past the allowances | Watched from NAT-1, reduced in NAT-9 *(done 2026-12-30)* | A program that bytecode runs is refused |
| Two implementations of one operation drift apart | One routine per operation, used by both forms | - |

## 10. What this does not plan

- **A promise about speed.** Step A removes interpretation. What that is worth is for the bundles to say.
- **A just-in-time tier.** Nothing watches a running program and compiles it.
- **New language features.** A native run accepts what the bytecode form accepts.
- **32-bit x86**, which [VM-7](roadmap.md#vm-7--admit-a-native-artifact-form-and-in-process-native-execution) excludes.

**Where to start:** NAT-0 and NAT-1. They are small, they need none of the design in step B, and they make every later
claim checkable. NAT-2 can follow at once, beside NAT-3.
