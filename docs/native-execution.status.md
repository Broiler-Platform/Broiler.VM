<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Everything native when native is asked for — status ledger

**Last updated:** 2026-12-30 (NAT-0 to NAT-2 evidenced; NAT-3 refused by its rule and landed by the owner's decision; NAT-4 evidenced; NAT-5 measured and decided; NAT-6 refused by its rule and landed by the owner's decision; NAT-7 to NAT-11 evidenced; decision D6 taken, and the older native forms removed) and 2026-12-31 (what the native form does for speed after its last stage, among the readings).

This file records what has happened to the stages of [the native execution roadmap](native-execution.roadmap.md),
which says what each is and what would count. It carries no figure and makes no claim about speed. The words in the
State column are the universal bytecode ledger's [vocabulary](universal-bytecode.status.md#status-vocabulary), and its
update rules bind this file: a row moves in the change that moves its stage, a gate is never copied into the evidence
column, and nothing is `Accepted` while [`docs/mvp.md`](mvp.md) defers review.

## Stages

| Stage | State | What is met, and what is not | Evidence |
|---|---|---|---|
| NAT-0 Count it | `In progress` | **Every clause met on retained evidence; not accepted.** Two readings are recorded below: the counts are printed by `--count` and not by `--runtime`, and the numeric form's count is of its own fuel | [bundle nat-0-001](evidence/nat-0-001/README.md), with [the rule](evidence/nat-0-001/decision-rule.md) later stages are judged by |
| NAT-1 One native form | `In progress` | **Every clause met on retained evidence; not accepted.** The Windows form was executed for the first time. No whole run of test262 was made on Windows, and the stage does not ask for one | [bundle nat-1-001](evidence/nat-1-001/README.md) |
| NAT-2 WebAssembly, wholly native | `In progress` | **Every clause met on retained evidence; not accepted.** On Linux and Windows the pinned suite gives every verdict the bytecode form gives with nothing dispatched, and random programs of several units stop at the same instruction, the same call and the same fuel | [bundle nat-2-001](evidence/nat-2-001/README.md) |
| NAT-3 JavaScript's core | `In progress` | Built, **refused by [the rule](evidence/nat-0-001/decision-rule.md) three times, and landed by the owner's decision D7**; not accepted. Each refusal is of clause 3, that the bytecode form has not moved; the last is of one program, whose instructions did not change. **That clause stays unmet.** Clause 2, that the native form is not slower, held for every program each time, and every other clause is met on retained evidence | [bundle nat-3-001](evidence/nat-3-001/README.md) |
| NAT-4 All of JavaScript | `In progress` | **Every clause met on retained evidence; not accepted.** The whole of test262 gives the bytecode form's verdict on every variant on Linux and Windows, no instruction is dispatched in any program counted, and nothing in the form can dispatch one. Regular expressions are the exception decision D4 names | [bundle nat-4-001](evidence/nat-4-001/README.md) |
| NAT-5 Decide where guest data lives | `In progress` | **Every clause met on retained evidence; not accepted.** The rule's verdict is to move it, and [JSD-0092](../src/Broiler.VM.Profile.JavaScript/docs/decisions/0092-guest-data-in-memory-this-component-owns.md) adopts the change by the owner's decision D5. The prototype is a patch in the bundle and in no product file | [bundle nat-5-001](evidence/nat-5-001/README.md) |
| NAT-6 Variables, frames and calls | `In progress` | Built, and **refused by [the rule](evidence/nat-0-001/decision-rule.md) three times, and landed by the owner's decision D8**; not accepted. Each refusal is of clause 3, that the bytecode form has not moved, and each names other programs; no function a bytecode loop is in changed between the last two. **That clause stays unmet.** Clause 2, that the native form is not slower, held for every program each time. Every other clause is met on retained evidence: the whole of test262 under the stress mode, both loops within a fixed live-memory allowance, and the default allowances | [bundle nat-6-001](evidence/nat-6-001/README.md) |
| NAT-7 Objects and arrays | `In progress` | **Every clause met on retained evidence; not accepted.** [The rule](evidence/nat-0-001/decision-rule.md) accepts it, with the clause 3 of decision D9. The whole of test262 gives the bytecode form's verdict on every variant, under the stress mode too, on Linux and Windows; random programs that change prototypes, layouts and elements between accesses agree; and ordinary property and element access is emitted. The judged build had a fault with arrays of very many elements that none of it met, found and repaired while NAT-8 was built. One reading is recorded below, about `WeakRef` and its kin | [bundle nat-7-001](evidence/nat-7-001/README.md) |
| NAT-8 Strings and the library | `In progress` | **Every clause met on retained evidence; not accepted.** [The rule](evidence/nat-0-001/decision-rule.md) accepts it, with the clause 3 of decision D9. Each built-in that emitted code does itself, and `call` and `apply`, is replaced halfway in every random program of that kind, by a function of the program's and by another of the library's, and the forms agree; so does the whole of test262 on every variant, under the stress mode too, on Linux and Windows. Two readings are recorded below, about which calls and what is counted | [bundle nat-8-001](evidence/nat-8-001/README.md) |
| NAT-9 Finish | `In progress` | **Every clause met on retained evidence; not accepted.** Loading is measured, by where the time goes, and costs a fraction of what it did in every form; the native form may load code about as often as the bytecode form under the default allowances. Stacks, positions, uncaught errors and the clock's ending are compared between the forms, and a debugger's unwinder finds its way through emitted code. The support table, the composition register's reading, the read-me and the older plans say what the bundles show. The measure of [the rule](evidence/nat-0-001/decision-rule.md) holds for all sixteen programs; it is no verdict, because the rule does not name this stage. The last clause, that D6 is taken, was met after the bundle was closed: the owner took it, and the older native forms are gone ([JSC-349](../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-349)). Two readings are recorded below | [bundle nat-9-001](evidence/nat-9-001/README.md) |
| NAT-10 Regular expressions | `In progress` | **Every clause met on retained evidence; not accepted.** No pattern is dispatched in any native run counted; the whole of test262, under the stress mode too, gives the bytecode form's verdict on every variant on x86-64 Linux and Windows and on arm64 Linux, Windows and macOS; random patterns agree in match, groups, charges and ceilings; and the library's version is the published `0.1.0-preview.7`. Of the planted faults the bundle names two that nothing meets, and why | [nat-10-001](evidence/nat-10-001/README.md) |
| NAT-11 `arm64` | `In progress` | **Every clause met on retained evidence; not accepted.** On hosted Linux, Windows and macOS machines of that kind the whole of test262, under the stress mode too, and the pinned WebAssembly suite give the bytecode form's verdicts, with nothing dispatched, and random programs agree in output, count and smallest fuel. Of the faults planted in the renderer one was met by nothing, and the bundle names it. Its speed was not measured | [nat-11-001](evidence/nat-11-001/README.md) |

## Decisions

| # | State |
|---|---|
| D1 what `--native` alone means | **taken 2026-12-28** by the owner: the universal x86-64 form ([JSC-342](../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-342)) |
| D2 whether a direct call of a compiled runtime routine counts as native | **taken 2026-12-28** by the owner: it does |
| D3 a machine with no backend | open; the code refuses by name, as the roadmap recommends and as it did before |
| D4 regular expressions | **taken 2026-12-28** by the owner, in starting NAT-4 on that question: a named exception for it. Whether they are compiled was NAT-10's, which the owner started on 2026-12-30: they are |
| D5 where guest data lives | **taken 2026-12-29** by the owner, on NAT-5's measurement: in memory this component owns ([JSD-0092](../src/Broiler.VM.Profile.JavaScript/docs/decisions/0092-guest-data-in-memory-this-component-owns.md)) |
| D6 the older native forms (UBC-D-1) | **taken 2026-12-30** by the owner: they go. The baseline form, the value form and `JsNativeCompiler` are removed; the numeric form stays, and so does the profile's own container, interpreted ([JSC-349](../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-349)). It reverses the ruling of 2026-09-25 that kept the value form |
| D7 whether NAT-3 lands though the rule refused it | **taken 2026-12-28** by the owner: it lands, on [bundle nat-3-001](evidence/nat-3-001/README.md). The verdict stays a refusal and the rule stays as it is for the stages after it |
| D8 whether NAT-6 lands though the rule refused it | **taken 2026-12-29** by the owner: it lands, on [bundle nat-6-001](evidence/nat-6-001/README.md). The verdict stays a refusal and the rule stays as it is for the stages after it |
| D9 whether NAT-7 and NAT-8 are judged by another clause 3 | **taken 2026-12-29** by the owner, before any build of NAT-7 existed: they are, by [the clause](evidence/nat-6-002/proposed-clause-3.md) that counts the bytecode form's work and not its time. The rest of the rule and every verdict given under it stand |

## Readings and departures

- **`--count`, and not `--runtime`.** The roadmap's NAT-0 said "`--runtime` prints the totals". Every timed child of this
  repository's measuring scripts passes `--runtime`, so counting under it would have changed what they time.
- **Emitted instructions are counted by the fuel they settle**, one unit each in both language families, so their kinds
  are not known from one run. The kinds come from comparing a native run's dispatched instructions with the bytecode
  form's, which the census does.
- **The contract moved at NAT-2 and not at NAT-3.** `UbcContract.Version` is 4: a family states what a row does as data, hands
  over the arrays its regions are held in, and names the one routine of a row that is a routine. The emitter reads those and
  knows no language. No artifact changed, and neither did a table's version: the same rows mean the same.
- **Fuel is still charged late, and nobody can tell.** Emitted code now writes memory and globals before the fuel of the
  instructions in front of them is charged. A run whose charge is refused leaves its instance faulted, for good
  ([ADR 0004](adr/0004-lifecycle-and-state-machine.md)), so nothing can read a write the charge came too late for. *(Revised 2026-12-31: that holds of memory and not of a host. A program could print a line,
  near its ceiling, on fuel it did not have, until [JSC-359](../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-359).)*
- **Call depth is held until it is needed.** A frame emitted code returns from stays charged for, so that the next call to
  that depth asks nothing. It is given back before a routine of the family runs, and when the operation ends.
- **JavaScript is lowered to steps over cells** by its own profile, and not by a row of the instruction table as the roadmap's section 8
  expected. A row can say "if both are numbers"; it cannot say where an operand stands or which variables are the frame's, and
  that is where the calls out of emitted code are saved. The steps are as free of language as a row would have been.
- **The contract moved again at NAT-4.** `UbcContract.Version` is 5: a native form's runner can no longer ask the loop to execute an instruction, so a family whose
  rows have neither a sequence nor a routine has no native form, and its programs are refused by name. The fixture family has such rows on purpose; three of its others
  became routines.
- **An operand may be named to a routine by where it is**, a variable in a record or a global among them, so that `a.b` is one call. The
  routine reads a place, whose kind was chosen when the code was written, and no instruction. A load made so is counted as a routine's.
- **A copy of a reference between two cells was a routine too** until NAT-6, because emitted code might not move one. A cell now holds a word that is copied whole.
- **One departure from the bytecode form's answers is known**, about a running sloppy function's legacy `arguments` property
  ([JSC-343](../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-343)).
- **The rule's script was committed after a candidate existed**, though before any was: the rule asks for the script first. What it computes is
  the rule's text, whose constants it reads, and no figure had been judged by it.
- **Clause 3 of the rule may be narrower than its measure.** Builds of one commit that differ in code that never runs differ on `property-loop` by more than
  the clause allows ([bundle nat-3-001](evidence/nat-3-001/README.md)). NAT-6, NAT-7 and NAT-8 are judged by the same rule, and
  may change it only by a dated file committed before the first candidate of theirs is timed. For the last two that was done, as D9.
- **The contract moved at NAT-6.** `UbcContract.Version` is 6: blocks, records, frames, the entering and leaving of a unit and the memory emitted code shares with a family are its
  words, and which of them stands for what is the family's to say.
- **The rule's clause 3 was looked into again at NAT-6.** Two builds have the same instructions in every function a bytecode loop is in, 32 bytes apart, and the same loops pass the clause in one and
  fail it by far in the other. That is a reason to doubt the clause and not a pass; for NAT-7 and NAT-8 the owner has put another in its place (D9).
- **test262 and the sixteen programs met no program the first NAT-6 build could not finish; Octane's TypeScript was one.** Reading a long text made a collection due each time.
  The command line's acceptance rows hold the shape of it now.
- **The memory this form keeps its data in is charged, and the other forms' is not**, so a host that states a ceiling for live memory may meet it here first
  ([JSC-345](../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-345)).
- **The contract moved again at NAT-7 and at NAT-8.** `UbcContract.Version` 7 was laid blocks, what an instruction remembers of them, and the steps over them. It is 8: the functions a family knows, what is
  known of a handle, and frames that hold more than one level of call depth.
- **`WeakRef`, `WeakMap` and `FinalizationRegistry` did not move to this collector; it decides for them.** They ask after the object that stands for a block, and that one lives as long as this collector finds
  the guest to reach the block or managed code holds it ([JSC-346](../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-346)).
- **A fault of two collectors needs the other one to run between two instructions.** NAT-6's torture ran it at every entry to managed code and met nothing; a hosted machine met one in a whole run of
  test262 at NAT-7. The torture runs it at irregular moments since.
- **An entry of a `Map` or a `Set` is charged to the live-memory ceiling for good, in every form**, so a program that goes on making them meets it though nothing is kept.
- **"The other calls the census names" was read as `call`, `apply` and `arguments` that is only handed on**, with thirteen built-ins done in emitted code. The rest of the library is called by its routine, without an argument
  array where the built-in keeps none ([JSC-347](../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-347)).
- **That the forms agree does not say that emitted code did the work**, because the routine gives the same answer. At NAT-8 it had been left to the routine in the deepest frame, and nothing said so but a planted fault that no program
  met. `eng/check-native-programs.py` counts the routines of loops that should call none since.
- **Which programs a check looks at is part of what it says.** The smallest fuel was looked for in every so-many-th random program, and with six kinds in turn that was one kind or two of them. Bundle nat-8-001 says
  where, NAT-6's checks among them; it is one in so many of each kind now.
- **What the forms answer says nothing of how emitted code gets there.** For some commits of NAT-9 it returned to where nobody had called from, and every comparison agreed. A processor that keeps its own record of
  who called minds, if the system is told to be strict; the Windows lane runs the random programs so since.
- **NAT-9's "loading" was read as every form's.** Most of what a program that mostly loads code spent was spent before any form was chosen: a source encoded once for each of its functions, and types solved for functions that
  could not use the answer ([JSC-348](../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-348)). No artifact changed.
- **The universal form no longer goes by either older form's plan of a unit.** What it shares with them is how an operand is read and two limits, the state of an activation, which carries their name, and the page code is
  mapped on. That is what D6 was weighed on.
- **What went with the older forms, and what did not.** The programs written for the ways their frames could go wrong are compared between the universal
  forms since, as `src/tests/forms/frames`. Rules X2 and X3 are about the universal form's structures and files alone, and X4, which held the older
  handlers, is gone. The release collection's native run and its ratchet are of the universal form, with one floor for both conventions. The core's
  seam for a native compiler, `IVmNativeCompiler`, has no implementation left, and D6 did not ask about it.
- **The contract moved at NAT-11, for an address.** `UbcContract.Version` is 9: a reference to a block has forty-eight bits for where the block is, one more than before, and its generation has one fewer, so a block is retired after half as many uses. Linux gives a process on arm64 addresses an
  x86-64 one never sees. The first arm64 machine refused every JavaScript program for it, and the emulator all had run under gave low addresses, as x86-64 does. The x86-64 emitter's version moved with it, to 8, for that one constant.
- **A pattern is counted by how often it is looked for**, and not by its steps, which are no instructions of the program's. `--count` has a line of its own for it.
- **A pattern's code is in no artifact and no verifier judges it** ([JSD-0093](../src/Broiler.VM.Profile.JavaScript/docs/decisions/0093-a-patterns-own-machine-code.md)). The rule that an emission is admitted only for the same bytes is about code that may have been sent; this is written where it runs. The
  contract moved for it: `UbcContract.Version` is 10.
- **The arm64 form is a rendering and not a second emitter** (NAT-11). An emitter of its own would have said what each of some hundreds of operations comes to a second time, and the two would have had to be kept alike by hand. The x86-64
  emitter writes a hundred and some forms of instruction, and the renderer has a rule for each. What that costs is that a program is written twice when it is loaded on such a machine, and that the code is not what one would write for that
  processor by hand where the two differ, mostly in what a condition needs.
- **It is in the x86-64 emitter's assembly**, and not in one of its own as [the universal bytecode design](universal-bytecode.md) has it. It reads what that emitter wrote and shares its form, its verifier and its runner; rule A10 lets no product assembly open what is
  internal to it, and rule A11 lets no emitter name another.
- **Flags are followed over every way through the code before anything is written.** An x86-64 instruction sets them whether or not anybody looks, and what a condition means here depends on what set them. A condition whose flags two
  kinds of instruction may have set, and that means something else after each, refuses the program.
- **NAT-5 weighed a candidate its table did not have**, managed cells in pinned arrays, and added it before anything was measured. It was counted and not built.
- **No instruction beyond baseline x86-64 is used**, and none beyond the first version of the arm64 architecture. Rounding, bit counts and the conversions of unsigned words are written as
  sequences of older ones, so the form states no requirement on the processor.
- **The numeric form counts its own fuel**, which it charges once a pass of a loop. Its count of emitted instructions is
  therefore not one of instructions; that it dispatches none is exact.
- **`--slice` is not counted.** It has an instruction set and an interpreter of its own, and no native form.
- **An artifact may name the native form and leave its code to its verifier.** The verifier writes the code in either case
  and runs only what it wrote, so for a program the same process compiles there was nothing to compare. The artifact that
  is kept or sent still carries its code, and is still compared byte for byte.
- **Allowances.** The descriptor's defaults for the native form are larger than the bytecode form's by what writing the
  code is charged. One bound is common to both and does not move: how many bytes one operation may load in all. A native
  artifact is longer by the name of its form, so a program that meets that bound exactly meets it a load earlier. *(NAT-3.)* The form writes
  several times the code it did, so its defaults rose again, for allocation to the hard maximum. Two of the seven programs measured load
  somewhat less often than in the bytecode form, and all of them at least as often as in the profile's own container.
- **What was done for speed after NAT-11 is no stage of the roadmap** *(2026-12-31)*. The owner asked for it. Each change was timed on the pinned Octane programs, with the command line compiled ahead of time, against the build before it, on one
  machine; the figures were reported and are in no document, and [the rule](evidence/nat-0-001/decision-rule.md) judged none of it. What the forms answer did not move, but where JSC-359 says so.
- **The contract moved to 11 and the x86-64 emitter's version to 9.** A family says of a step which operands wait behind it, of a unit how many of its cells hold nothing else, and which arguments a frame keeps; a site has further ways in a table that emitted
  code asks; and an offset in what frames share is another one. An assembly built for version 10 is refused, as every other is.
- **A stretch of arithmetic is written twice.** Beside a step over cells stands a routine that may leave anything in its cell, and both ways go on at one place, so a step could rely on nothing the one before it made. A stretch of such steps has a second copy that keeps
  numbers in registers and handles nothing but numbers, arrays and fields. For anything else it writes down what only a register has and goes on in the first copy, at the step it was at. That copy is the steps as they were, and it is what the forms were compared by.
- **How long an emission can be is still known before it is written.** The second copy has a budget and goes on in the first where it has used it up, so that the bound need not count the worst of every step.
- **Two ways that come together have to know the same.** A register given to somebody between the parting of two ways and their meeting is one the other way does not know of. A build of this work had that fault, and it crashed. The emitter refuses to write such a step since,
  so that the next one is a refusal and not a crash.
- **No check here met that fault, and one of Octane's programs did.** The random programs had no arithmetic among the fields of functions that a closure holds. Two kinds joined them, long runs of arithmetic and arithmetic among fields; with the fault put back into a build, one of the second kind meets it, and
  so does a retained program. A shortage of registers under the Windows convention, which has fewer to give, was met by emitting for this machine with those of the other.
- **An accessor, `call` and `apply`, `arguments` and what it hands on are frames or cells now** where a routine made a run of its own or an object: the reading of NAT-8 on "the other calls the census names" names them.
- **Not executed: any of this on Windows and on arm64.** Both forms were emitted and admitted for every retained program and some hundreds of random ones on x86-64 Linux, where alone the code was run. The hosted lanes are what will say more.
