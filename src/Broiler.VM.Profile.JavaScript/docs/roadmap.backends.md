<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# The backend roadmap — native output forms and their remaining work

## Current execution behavior (2026-10-07)

*(Revised 2026-12-30: the heading's sentence said that general JavaScript execution without interpreter dispatch is not available. The universal container's machine-code form has been
that since stage NAT-4 of [the native execution roadmap](../../../docs/native-execution.roadmap.md), the matching of regular expressions excepted. The rows of the profile's own container below are as
they were.)*

**One host invocation is available, and general JavaScript execution without interpreter dispatch is in one form:
the universal container's, with `--native`.** The CLI compiles and verifies a source artifact, instantiates it, and invokes its entry.
The invocation runs synchronously until completion, a fault or a suspension; the host does not
step each bytecode instruction. What happens inside that invocation depends on the compiled form:

| Compile request / CLI option | What executes | Current limitation |
|---|---|---|
| The universal container / the command line's default since 2026-12-28, or `--ubc`; with `--native`, its machine-code form ([JSC-341](roadmap.corrections.md#jsc-341), [JSC-342](roadmap.corrections.md#jsc-342)) | The engine's loop over the family's own instructions; a typed body's arithmetic as word instructions. The machine-code form emits both, an ordinary function over its value cells ([JSC-343](roadmap.corrections.md#jsc-343)) | In the machine-code form a cell's number and tag are read and written in place, guest calls and captured variables stay in emitted code ([JSC-345](roadmap.corrections.md#jsc-345)), and so do the properties and elements of ordinary objects and arrays an instruction has met before ([JSC-346](roadmap.corrections.md#jsc-346)), what is asked of texts and some of the library's functions ([JSC-347](roadmap.corrections.md#jsc-347)); every other instruction is one direct routine ([JSC-344](roadmap.corrections.md#jsc-344)). The matching of regular expressions is interpreted, by a package of its own |
| `JsOutputForm.Bytecode` / `--no-ubc` *(the command line's default until 2026-12-28; still the compile request's)* | The bytecode interpreter | No guest machine-code emission |
| `JsOutputForm.Native`, wide / `--no-ubc --native <backend>` *(`--native` alone until 2026-12-28)* | Emitted control flow calls managed interpreter handlers for blocks of instructions, including instructions that must run alone | The instruction semantics still execute through interpreter dispatch |
| `JsOutputForm.Native`, numeric / `--numeric --native <backend>` | Emitted code computes directly over numeric slabs | Only the backend's restricted numeric subset is admitted; unsupported constructs are refused at compilation |
| `JsOutputForm.Value` / `--value <backend>` | Selected operations execute inline over NaN-boxed words; other operations call helpers that execute interpreter arms | Partial native semantics; unadopted and opt-in under JSD-0035 |
| `JsOutputForm.ValueFlat` / `--value-flat <backend>` | The value form with bindings kept in managed environments | A control for the value form, with the same remaining interpreter involvement |

The x86-64 backend names are `x86-64-win64` and `x86-64-sysv`; execution requires the process's
matching convention and an installed native page mapper. `arm64-aapcs64` emits only the numeric
form, with narrower admission, and cannot execute here. Native AOT describes compilation of the
host and is independent of the guest's output form.

The implementation anchors are `JsCompileRequest` and `JsCompiler.Compile` in
[`JsCompiler.cs`](../../Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.cs), the block planner used
by [`JsX64BaselineEmitter`](../../Broiler.VM.Profile.JavaScript.Compiler/JsX64BaselineEmitter.cs),
[`JsNativeActivation.Step` and `StepValue`](../JsNativeActivation.cs), and the direct numeric entry
in [`JsNativeExecution.Invoke`](../JsNativeExecution.cs). **Whole-artifact emission means every
code unit has emitted code; it does not mean every instruction's semantics execute without the
interpreter.** Retaining bytecode for verification is separate from executing it.

To meet the broader requirement, a wide-language backend must replace the remaining interpreter
dispatch with emitted operations and appropriate runtime helpers, while preserving JavaScript
semantics, rooting, exceptions, suspension and resource accounting. Ordinary runtime helpers are
compatible with compiled execution; helpers that re-enter the opcode dispatcher are the remaining
distinction here. The current value form is partial work toward that requirement, not its completion.
*(Noted 2026-12-30: the universal container's machine-code form meets it, on x86-64 and with regular expressions excepted; its records are [the native execution ledger](../../../docs/native-execution.status.md)'s bundles.)*
*(Noted 2026-12-28, [JSC-339](roadmap.corrections.md#jsc-339): an emitter and an opt-in JavaScript family now exist; the migration has not happened.)*
*(Noted later on 2026-12-28.)* [The native execution roadmap](../../../docs/native-execution.roadmap.md) plans how that requirement would be met, for this
profile and for WebAssembly, in stages of its own and moves no row here; [its ledger](../../../docs/native-execution.status.md) says which have begun.
The planned universal-bytecode native emitter and JavaScript migration are also unfinished, as
their [ledger](../../../docs/universal-bytecode.status.md) records; naming them establishes no
additional execution path.

The separate `JsNativeCompiler` / `VmRuntime.CompileToMachineCode` path targeting a `BMC` artifact
compiles the numeric manifest alone and is not the CLI path above *(corrected: [JSC-338](roadmap.corrections.md#jsc-338); it was broken until 2026-12-28)*. Its [repair-or-retire task](../../../docs/tasks/repair-or-retire-js-native-compiler.md)
records the defects and the focused reproduction. These implementation observations advance no
milestone, issue no support claim and establish no performance result.

**Correction scope:** older per-instruction descriptions below describe the original baseline
design. The current emitter uses blocks, and the value form additionally emits selected semantics.
[JSC-289](roadmap.corrections.md#jsc-289) records this correction; JSD-0025's dated implementation
note distinguishes its original decision from the current code.

**Where this document stands, 2026-10-03.** JSB-4, JSB-5 and JSB-6 are implemented in this
checkout; JSB-2, JSB-3 and JSB-7 to JSB-11 are partly implemented; JSB-12 is not started; what
JSB-1's gate names exists since 2026-10-20, and its State bullet of 2026-10-25 says what; none is
accepted *(revised 2026-10-25, at the shared JavaScript libraries programme's SJL-12.6: the sentence
read "JSB-1 and JSB-12 are not started; none is accepted". JSD-0080 leaves whether what exists meets
JSB-1's gate to the profile's ledger, which holds no JSB-1 row at this date, so no record has judged it,
and this paragraph does not. Corrected: [JSC-319](roadmap.corrections.md#jsc-319))* *(noted 2026-11-15, at the
programme's SJL-13.5: the ledger holds a JSB-1 row from this date, by JSD-0083's decision D34, and reads JSB-1's gate
met on bundle `sjl-13-001`, not accepted, so "none is accepted" still holds. Corrected:
[JSC-330](roadmap.corrections.md#jsc-330))*. The plan's [section 26](roadmap.delivery.md#26-the-road-to-a-full-featured-profile) runs the remainder as a performance track beside the
feature phases, meeting them at the release
([JSC-251](roadmap.corrections.md#jsc-251)).

**What this document is.** A design analysis and a proposed programme for one objective: that a
JavaScript program this profile's front end compiles can be compiled to an artifact whose payload is
**machine code** and executed in this process. It is written against the front end, the format and
the runtime as they stand in this checkout, and it names, for every obligation it records, either the
milestone or stage that already owns it or the fact that nothing does.

**IT DESCRIBED A DIFFERENT DESIGN UNTIL 2026-09-07, AND THE DESIGN IT DESCRIBED WAS NOT THE ONE
BUILT.** As first written this document promised a **per-unit** form choice inside one artifact: a
backend that compiled the units it found eligible, an entry guard on each emitted unit, and the
interpreter carrying every unit the backend declined. What exists instead is **whole-artifact or
nothing**, under a feature manifest small enough that a whole program in it is compilable, with no
guard, no bailout and no fallback anywhere. **The reason for the change is not that the first design
was harder; it is that this repository's own published rules forbid it** — the reasoning is section 3
below and the correction is [JSC-199](roadmap.corrections.md#jsc-199). The old reading is recorded
there rather than deleted, because a reader who planned against a per-unit backend is owed the
retraction.

**AND ON 2026-09-15 THE WIDE MANIFEST WAS GIVEN A NATIVE FORM OF ITS OWN, WHOLE-ARTIFACT TOO.** The
numeric form this document was built around is unchanged. Beside it,
[JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md) decides a **baseline
form** over `broiler.javascript.wide`: every unit emitted, with emitted control flow between
calls into the interpreter's own dispatch per block, with some instructions running alone
*(corrected: [JSC-289](roadmap.corrections.md#jsc-289))*. Every value stays in managed memory and
no managed reference is held in an emitted frame. It is still
whole-artifact or nothing, and *one form per handle* becomes one form per handle **and per instance**
([JSC-215](roadmap.corrections.md#jsc-215), [JSC-216](roadmap.corrections.md#jsc-216)). **Its code
landed on that date, and a bundle collected the same day retains some of what would show it true and
names the rest as open** *(corrected 2026-09-15, after collection: this read "Its code is being
written on that date and nothing about it is collected")*; the stage that records what would show it
true is
[JSB-11](#jsb-11--the-baseline-form-over-the-wide-manifest-and-a-frame-that-still-holds-no-managed-reference),
and its State bullet names which of its clauses [bundle JSB-11-001](evidence/jsb-11-001/README.md)
meets and which it does not. **None of that is acceptance.**

**What this document is not.** It is not the ledger and it moves no row in one:
[section 2 of the evidence ledger](roadmap.status.md#2-current-milestone-status) remains the only
authority on what this component has done. **This profile now owns backend code** — a numeric
admission pass, two instruction encoders, an artifact section pair, a verifier arm and the one type
that maps a page executable — and **owning code is not acceptance and is not evidence**: no bundle
has been retained for any of it, no human has read a line of it, and every stage below that owns code
says so in the same breath as it says what it does not have. It is not a milestone set:
[section 19 of the delivery file](roadmap.delivery.md#19-milestones) holds `JS-0` through `JS-10`
and this document mints no identifier in that namespace, because a `JS-` identifier with no ledger
row would read as a milestone somebody is tracking. It is not a third gap analysis either —
[the workload roadmap](roadmap.workloads.md) owns the large absences in the language surface and
[the parity roadmap](roadmap.parity.md) owns the mechanisms inside the surface already admitted, and
where this document meets one of theirs it points at it rather than re-minting it. Its stages are
`JSB-n` and they are proposals for where the existing milestones would have to grow.

**And it is not the core's milestone.** The core opened
[VM-7](../../../docs/roadmap.md#vm-7--admit-a-native-artifact-form-and-in-process-native-execution),
which admits a native artifact form and a composition that executes one; the core's own ledger is
the authority for what VM-7 has done, and under the ledgers' shared update rule 6 nothing in this
file advances a row there and nothing there advances a row here. **VM-7 admits a form; it does not
supply a backend.** What a backend for *this* language would take is the subject below, and writing
it down schedules none of it.

**And it carries no figure of any kind** — no timing, no ratio, no instruction count, no score.
**That rule survived the form being built and it is now load-bearing rather than precautionary**: a
native form that runs invites exactly one number, an observation of that number has been made on one
machine with no A/A lane, no predeclared rule, no repetitions and no benchmark host, and it is
recorded nowhere in this repository and appears nowhere below.
Under the ledger's [update rule 10](roadmap.status.md#5-update-rules) a number with no retained
record behind it is not a number this document family may state, and the numbers a native form
invites are exactly the numbers nobody here has collected. Where a figure would be the natural way
to say something, this document names the command or the retained bundle instead.

**The probe VM-7 was opened against is unretained and unreproducible, and its figures are deleted
from the core record rather than borrowed into this one.** The core's own record says it plainly: the probe was two
throwaway programs on one machine, it was not collected by the benchmark host, it has no A/A lane,
no predeclared rule and no retained repetitions, `docs/evidence/` holds no `vm-7` directory because
there is no bundle to put in one, and adding the probe programs to the tree would put a project in
neither solution, which rule A14 reports. So the per-call and per-instruction timings that bullet
once carried are **deleted from the core record and appear nowhere below**, and the probe itself is
**unreproducible from this repository as it stands**. A reader who needs them re-derives them; a reader who wants to justify a
stage with them cannot, and that is the correct relationship between that probe and this programme.

**And one record stands above this one.** The MVP programme at
[`docs/mvp.md`](../../../docs/mvp.md) states what this stage of work defers and what deferring a
decision does not defer, and this document defers to it: what is deferred is approval of the
boundary records, human review, evidence-bundle collection and milestone acceptance, and the
co-signing step of the core contract amendment procedure, and what is **not** deferred is the
automated gates, the status vocabulary, the stop condition on an untruthful support claim, the
non-advertisement of every composition and the three-package pack set, and the prohibition on
publishing. **That is four deferred and five not deferred, counted exactly** *(corrected
2026-09-07: this document had carried three deferred items and a four-item not-deferred list with
the closing sentence of that record substituted for two of its terms)*, and the fourth not-deferred
item is one item with two halves that are never quoted apart. Beside all nine stands the rule that a
document plans work and records state rather than reporting a capability no run has shown. Every
sentence below is written under that rule.

---

## Contents

1. [The target, stated as an artifact rather than as a speed](#1-the-target-stated-as-an-artifact-rather-than-as-a-speed)
2. [The seam, named precisely: one lowering with a second exit](#2-the-seam-named-precisely-one-lowering-with-a-second-exit)
3. [The constraint this whole document is organised around](#3-the-constraint-this-whole-document-is-organised-around)
4. [The routes this document takes without a decision](#4-the-routes-this-document-takes-without-a-decision)
5. [What this roadmap does not advance, and the mistake it would be](#5-what-this-roadmap-does-not-advance-and-the-mistake-it-would-be)
6. [The stages](#6-the-stages)
7. [Order, and what is schedulable today](#7-order-and-what-is-schedulable-today)
8. [What this roadmap does not promise](#8-what-this-roadmap-does-not-promise)
9. [What a stage would owe if it were scheduled](#9-what-a-stage-would-owe-if-it-were-scheduled)

---

## 1. The target, stated as an artifact rather than as a speed

**A backend has arrived when an artifact this profile produced carries machine code, this profile's
verifier answers about it, and this profile's executor runs it — and when the artifact is native in
whole or is not native at all.** Concretely:

- **The artifact is one artifact, and it carries both payloads.** It carries the complete bytecode of
  every code unit exactly as it does now, and, beside it, the emitted code for **every** unit and a
  table saying which unit each emitted range belongs to. An artifact with no emitted code at all is
  the artifact this profile writes today, byte for byte.
- **The bytecode beside the machine code is not a fallback, and three things that are not fallbacks
  need it.** The differential oracle compiles one source to both forms and compares the transcripts;
  re-emission-equality verification recompiles the carried bytecode with the same deterministic
  backend and compares the result against the carried bytes; and a reader who cannot see the bytecode
  can check neither claim. **An artifact that dropped the bytecode would be asking to be trusted
  rather than read.** No executor path picks between the two sections, and one that did would be the
  second execution arm this profile's non-goals refuse.
- **There is no per-unit choice, so "one form per handle" holds literally rather than nearly.** A
  backend's two answers are *the whole artifact* and *a refusal naming a reason*; there is no third
  answer of the form "this unit yes, that unit no". **This is what a per-unit design could not have,
  and it is the whole reason the compilable language had to become small** — section 3. *(From
  2026-09-15 the second half of that sentence is the numeric form's alone. The baseline form over the
  wide manifest keeps the first half without a small language, because what it emits for an
  instruction is a call into the interpreter's own dispatch for that instruction rather than the
  instruction's semantics, so every unit the wide lowering produces can be emitted:
  [JSC-216](roadmap.corrections.md#jsc-216).)*
- **The form is a property of the artifact and never of a moment.** Which form a program is compiled
  to is an input to the compile request, fixed when the artifact is written and pinned when it is
  verified. Nothing observes a running program and changes what runs it. This is the profile's own
  amended non-goal — one executor, one form per handle and per instance, no promotion *(corrected:
  [JSC-215](roadmap.corrections.md#jsc-215))*.
- **There is no entry guard, because there is nothing for one to fall back to.** A native artifact's
  executor never reaches the interpreter; what it does when a machine cannot run the artifact's
  architecture is refuse to instantiate it, deterministically and by name, and that refusal is the
  only transfer of control this design has. *(This bullet said the opposite until 2026-09-07, when it
  described an entry-point check that failed to the interpreter at a unit's first instruction:
  [JSC-199](roadmap.corrections.md#jsc-199).)* *(And from 2026-09-15 "never reaches the interpreter"
  is read for the numeric form's executor, which runs no managed code between instructions. The
  baseline form's handlers are the interpreter's own method body, specialised to one instruction and
  reached only from emitted code: that is where the form's semantics live, not a second form it falls
  back to, and nothing chooses between the two at run time —
  [JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md) section 2.)*

**The target is not a speed and no stage below is justified by one.** Throughput, baselines and the
measurement lane are `JS-10`'s subject in [section 19](roadmap.delivery.md#19-milestones), and
`JS-10` is `Not started` in the ledger. A native form is proposed here as a **capability**, on
exactly the terms the core states for itself: a record may say a native form exists and may not say
what it is worth. **Any figure about what a backend buys is a figure somebody has to collect**, in a
lane that does not exist, against a baseline that does not exist, and this document would be
untruthful the moment it implied otherwise.

---

## 2. The seam, named precisely: one lowering with a second exit

**The front end is one lowering with a second exit, not a second lowering, and the difference is a
rule rather than a preference.** The core's compilation table says it in the core's own words: a
bytecode backend and a machine-code backend are two exits from one front end, sharing the parse, the
static semantics and the analyses, and **a profile that forks its front end per target has written
the second lowering [section 10 of the core roadmap](../../../docs/roadmap.md) forbids** — the same
rule this profile already carries as its own *a second lowering* non-goal, which says that a
composition compiling at run time and one compiling ahead of time use one lowering assembly. A
target is not a reason to fork; it never was for hosts and it is not for architectures.

**Named precisely, the exit is the finished per-unit bytecode inside the assembly step.**
`JsCompiler.Compile` runs the shared tokenizer, then `JsParser.Parse`, then the per-program
compilation, and ends in `JsCompiler.Assemble`, which walks each `UnitBuffer`, calls `FinishScopes`,
relocates every branch site from unit-local to artifact-global, appends the bytes and records a
`JsFunctionRow`. **At that point, and only at that point, a unit is finished**: its code range is
known, its declared operand-stack height and scope-slot count are known, its exception regions are
closed, and its branch targets are absolute offsets rather than pending patches. A backend attaches
there, as an `internal` type beside `UnitBuffer` in the same assembly, consuming a code span, a
`JsFunctionRow` and the unit's closed regions, and answering with emitted bytes and an offset map or
with a refusal.

*(Noted 2026-11-10, at the shared JavaScript libraries programme's SJL-13.3 step 1, by [JSD-0087](decisions/0087-the-wide-path-parses-with-the-shared-syntax-library.md) and [JSC-326](roadmap.corrections.md#jsc-326).)* The paragraph's second sentence reads "`JsCompiler.Compile` runs the shared tokenizer, then `JsParser.Parse`, then the per-program compilation, and ends in `JsCompiler.Assemble`". From step 1 `JsCompiler.Compile` parses through the shared syntax library, `Broiler.ECMAScript.Frontend`, with the request `JsFrontend` builds from the compile's options, then runs the admission walk, and the adapter builds `JsSyntax` from the shared tree; `JsParser` is deleted, and the slice tokenizer serves only the slice path. The per-program compilation and `JsCompiler.Assemble` do not change at step 1, so the paragraph's point, that a backend attaches inside the assembly step and only there, stands. The paragraph is kept as written.

**It consumes bytecode, and that is the whole argument for where it sits.** The alternative — a
second walk of the `JsSyntax` tree — would duplicate every hoisting rule, every `Annex B` alias rule
and every completion-value rule across a body of mutually recursive compilation methods that carry
the lowering's ambient state between them, which is precisely the fork the rule above forbids. **The bytecode is
already the back-end-neutral form**: a stack machine with per-unit ranges, a declared maximum operand
height, declared slot counts, absolute branch targets, exception regions carrying entry depth *and*
entry height, and one shared table — `JsOpcodes.Shape`, `InstructionWidth`, `IsTerminal`,
`HasCodeTarget`, `TryDescribe` — that the verifier, an encoder and the interpreter would all read
rather than each re-deriving.

*(Noted 2026-11-14, at the shared JavaScript libraries programme's SJL-13.3 step 2, on its branch `sjl-13-3-step2`, not yet merged, by [JSD-0087](decisions/0087-the-wide-path-parses-with-the-shared-syntax-library.md)'s dated note of that day and [JSC-328](roadmap.corrections.md#jsc-328).)* The note of 2026-11-10 above reads "and the adapter builds `JsSyntax` from the shared tree", and this paragraph reads "a second walk of the `JsSyntax` tree". From step 2 the adapter and `JsSyntax` are deleted, and the per-program compilation reads the shared syntax library's tree itself, through `JsTreeFacts`; the alternative this paragraph rejects is now a second walk of that tree, which would duplicate the same rules across the same methods, so the argument stands. `JsCompiler.Assemble` does not change at step 2, so the point the note above keeps, that a backend attaches inside the assembly step and only there, still stands. The paragraph and the note above are kept as written.

***And this profile's plan has said something else, in one sentence, since before there was a
backend to say it about.*** [Section 9](roadmap.md#9-the-semantic-front-end-and-lowering) says the
front-end contract returns a validated tree **or a back-end-neutral intermediate form**, and the
lowering consumes that. No such intermediate form exists: the abstract syntax tree is the only tree
and the bytecode is the only intermediate form. That sentence is not this document's to settle, and
[JSB-3](#jsb-3--the-backend-abstraction-and-where-the-form-is-chosen) states which of the two
readings a stage would have to fix before it emits anything — because a backend attached to a form
the plan promises and does not have is a backend attached to nothing.

**The seam is code as of 2026-09-07, and the signature it acquired carries the rule rather than
documenting it.** A backend receives the finished bytecode of one artifact — the whole code section,
the function rows tiling it, the exception regions, the constant pool **encoded rather than decoded**,
and the declared operand and slot maxima — and answers with the emitted bytes, the architecture, the
backend version, the alignment and a symbol row per unit, **or with a refusal naming a reason**.
**Those are the only two answers, and that is the rule of section 3 written into a method signature**:
an interface that could answer *this unit yes, that unit no* would be the per-unit choice the
non-goals refuse, and no amount of prose beside it would stop somebody using it. The pool arrives
encoded for the same reason: handing a backend an array of `double` would mean deciding at the seam
what a non-Number entry becomes, and every answer to that is a lie about a pool that has one.

**One more property of the seam is worth naming because it is what makes verification possible at
all.** The lowering is required to be deterministic — one source, one options value, one lowering
version, one artifact, byte for byte — and a backend extends that obligation over machine code,
where the iteration orders that matter are instruction selection and register allocation rather than
constant-pool ordering. **A backend that is not deterministic cannot be verified by re-emission**,
which section 6 below makes the only verification of emitted code that reaches the generator at all.
That is why [JSB-1](#jsb-1--determinism-over-bytecode-before-determinism-over-machine-code) comes
first and is about bytecode.

---

## 3. The constraint this whole document is organised around

**This profile's value is a struct that carries a managed reference, and emitted native code cannot
hold one.** `JsValue` is a readonly struct of a type tag, an IEEE-754 `double`, and an
`object? reference` — and that reference is traced by the CLR's collector, which finds it by knowing
the layout of every frame it walks. *(Its width in bytes is a fact of the checkout that this document
does not transcribe; update rule 10 is why, and `JsValue.cs` is where a reader reads it.)* A frame
the collector has never been told about is a frame it cannot scan and cannot update, and a moving
collector that relocates an object whose only live reference sits in such a frame has produced a
dangling pointer with no diagnostic anywhere near it.

**The core states this as a stop condition, and it points straight at this profile.** Its risk row
says that a profile which cannot state where its emitted code's references are rooted has not earned
the form, whatever its benchmarks say. This profile is the one that cannot, as things stand: every
operand on the interpreter's stack, every scope slot and every constant of a textual kind is a
`JsValue`, and half of what a `JsValue` may be is a reference. *(From 2026-09-15 "as things stand" is
read as of this paragraph's writing and for the numeric form: the profile states where the wide
manifest's baseline form roots its references — nowhere in emitted code, and in a managed activation
the collector traces — in [JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md)
section 4: [JSC-216](roadmap.corrections.md#jsc-216).)*

**A SECOND RULE BOUNDS THE ANSWER, AND THE TWO TOGETHER EXCLUDE THE OBVIOUS DESIGN** *(this
subsection is new on 2026-09-07 and it is why the rest of the section changed:
[JSC-199](roadmap.corrections.md#jsc-199))*. The first rule is the rooting one above. The second is
this profile's own amended non-goal — **one executor, one form per handle and per instance, no
promotion** *(corrected: [JSC-215](roadmap.corrections.md#jsc-215))* — under
which a path that picks a form from run-time observation, or that re-maps a verified handle's
payload, is the second execution arm the paragraph refuses, and the core's risk row says the same
thing in its own words.

**So the obvious MVP is excluded, and by a published rule rather than by difficulty.** Compile the
hot numeric functions, guard on entry, fall back to the interpreter for everything else: a per-unit
guard that bails to the interpreter when an argument is not a Number **is deoptimization from a
compiled tier**, which the non-goals name and refuse by name. The weaker version — a per-unit
compile-time choice, with no run-time observation anywhere — is the same thing with the moment moved:
it leaves **one handle carrying two forms**, and the rule says one form per handle. Neither is
admissible without amending a record this MVP is not empowered to amend, and this document proposed
the first of them until the day it was read against the rule.

**The answer this roadmap proposes is therefore not a rooting scheme and not an eligibility test. It
is a manifest whose whole language has nothing to root.** *(From 2026-09-15 this is the numeric form's
answer. The wide manifest's baseline form answers the same two rules differently — every unit emitted,
and every value left in managed memory that emitted code never addresses — and it has no rooting
scheme either: [JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md) sections 2
and 4, [JSC-216](roadmap.corrections.md#jsc-216).)*

- **A third feature manifest, `broiler.javascript.numeric`, admits a numeric subset and refuses
  everything else at compile time, by name.** Number values, the arithmetic, comparison, bitwise and
  unary operators, `let`/`const`/`var` bindings of numbers, `if`/`while`/`for`/`do`, blocks, function
  declarations whose parameters and returns are numbers, direct calls by name, and `return`. No
  object, no string, no closure over a non-numeric value, no `this`, no exception, no generator, no
  property access, no dynamic anything. A construct outside it is refused with a diagnostic code and a
  source position, which is what
  [section 6](roadmap.md#6-feature-manifests-how-the-language-surface-is-admitted) already makes a
  first-class answer for a construct a front end can see.
- **A program in that manifest is compilable in whole, so the artifact is native or it is not.** Every
  code unit of a native artifact is emitted; none is declined; the executor for the native form never
  reaches the interpreter. That is what makes *one form per handle* a literal property of this design
  rather than a nearly-true one.
- **The emitted frame holds no managed reference at all**, and it holds none by construction rather
  than by an eligibility test somebody has to keep correct. The structure handed to an emitted entry
  point is unmanaged and fixed-layout — pointers to operand, local and constant storage and the operand and local counts, a fuel cell,
  and the bytecode offset the unit had reached when it stopped — and **the manifest admits no value
  that could put a reference in one** *(corrected 2026-09-15: this sentence listed **a helper table**
  where that offset is and named no counts, and `JsNativeFrame` has never declared a helper table —
  the numeric form's emitted code calls no helper: its only calls are direct `call rel32` transfers to
  a code unit of the same artifact. The frame that carries a table of calls is the wide manifest's `JsBaselineFrame`,
  which holds that table's address and an activation cookie and nothing else:
  [JSC-217](roadmap.corrections.md#jsc-217))*.
  Nothing in it needs reporting, and there is no scheme for the collector to get wrong because there
  is nothing for the collector to find.
- **No guard, no bailout, no deoptimization, no on-stack replacement, no tiering, and no map from an
  emitted offset back to a bytecode offset.** There is nothing to promote from and nothing to fall
  back to, so none of those mechanisms has anything to do. **The design is not that the bail-out is
  cheap; it is that there is no bail-out.**
- **And the differential oracle comes free with it.** The same source compiles under the same front
  end to a bytecode artifact and to a native artifact, both run, and the transcripts are compared —
  which is the compensating control the core roadmap names as the thing a native backend may not ship
  without, obtained by construction rather than by building a second harness.

**This answers the core's GC-rooting risk row by construction rather than by a scheme, and that is
the entire claim being made for it.** There is no write barrier to get wrong, no stack map to keep in
step with an optimiser, no suspend point to reason about, and no interaction with the transition the
runtime already performs when managed code calls unmanaged code. The property is checkable by reading
one struct declaration and one eligibility predicate, which is a far smaller thing to be right about
than a rooting scheme is.

**And the cost is real, is not a rounding error, and is paid at the front door rather than
discovered later.** **The compilable language is small and it is not JavaScript.** A native artifact
runs numeric kernels and nothing else: a program that touches a property, builds an array, holds a
string or catches an error is not compiled differently, it is **refused**, before any artifact
exists, with a diagnostic naming the construct and its position. Where the earlier design would have
declined such a program unit by unit and still produced a working artifact, this one produces no
artifact at all — **the cost moved from coverage inside an artifact to admission of the program**,
and it is the larger cost of the two. **That cost is the numeric form's, and from 2026-09-15 it is
not the wide manifest's.** The wide manifest gets a native form of its own — the baseline form of
[JSB-11](#jsb-11--the-baseline-form-over-the-wide-manifest-and-a-frame-that-still-holds-no-managed-reference)
— whose every instruction is a call into the interpreter's own dispatch for that instruction, so the
interpreter's method body still runs every instruction of real JavaScript in this component, in either
form *(corrected 2026-09-15: this sentence read "What the wide manifest gets is unchanged: it stays
bytecode-only, and the interpreter remains the only thing in this component that runs real
JavaScript"; the first half is withdrawn and the second holds in the sense just stated:
[JSC-216](roadmap.corrections.md#jsc-216))*.

**A subset is a real thing to have and it is not a general one**, and any record that lets the first
fact imply the second is the untruthful support claim both ledgers make a stop condition. The honest
sentence is that this design buys a demonstrable, verifiable native form over a narrow and precisely
stated **language**, and that widening it is not a later increment of the same work but a different
design. **That different design now exists, and it has no rooting scheme in emitted code at all**:
[JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md) keeps every value in
managed memory, hands emitted code a frame of two fields neither of which is a reference, and leaves
`broiler.javascript.numeric` exactly as narrow as it was, so nothing here was widened *(corrected
2026-09-15: this sentence ended "a different design with a rooting scheme in it, which nothing here
proposes", and the design that arrived answers the rooting question without one:
[JSC-216](roadmap.corrections.md#jsc-216))*.

---

## 4. The routes this document takes without a decision

**A deferred decision is a decision nobody took, not a decision that went a particular way**, and the
MVP programme this component is running requires that where a route is taken in place of a decision,
the route is named where its consequence is rather than only in the record that defers it. Four are
taken above — three from the first writing and one added on 2026-09-07 when the design changed — and
each is recorded here as **taken without a decision** — and from 2026-09-15 the second of them has
a decision record behind it, which its bullet says rather than dropping the bullet; on the same date
the fourth ended, which its bullet also says, and a fifth route taken without a decision — that the wide
manifest's form calls back into interpreter semantics — is recorded inside the fourth bullet as MVP-8:

- **That the bytecode is the back-end-neutral form**, rather than building the intermediate form
  [section 9](roadmap.md#9-the-semantic-front-end-and-lowering) promises. The alternative is real work
  with a real argument behind it — an intermediate form would give a backend types, an explicit
  control-flow graph and a place to put an analysis, none of which the bytecode gives it. This
  document proposes the cheaper route because it is the one that does not fork the front end, and **no
  decision record has chosen between them.** *(Decided 2026-09-25, and not in this route's words:
  [JSD-0036](decisions/0036-the-universal-bytecode-is-the-back-end-neutral-form.md) chooses a third
  answer - the shared universal bytecode rather than this profile's own - and refuses both this
  route's reading, format version 2 as the form, and the typed intermediate form it weighs against.
  The bullet is kept so that the route this document took stays readable beside the decision that
  replaced it.)*
- **That the numeric form's emitted body computes rather than delegates — taken without a decision on
  2026-09-07, and weighed by one on 2026-09-15.** The alternative design emits one call per opcode
  into the managed helpers the interpreter's own switch arms already call, keeping the operand stack as it is and removing only dispatch and operand
  decoding. It compiles a far larger subset and it answers identically to the interpreter by
  construction rather than by testing. This document proposed the numeric route because it answered
  the rooting question, and
  [JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md) section 3 weighs the
  two and keeps both: the computing form for the numeric manifest, and the delegating form — the
  baseline form of
  [JSB-11](#jsb-11--the-baseline-form-over-the-wide-manifest-and-a-frame-that-still-holds-no-managed-reference)
  — for the wide one. **The reason the delegating design was set aside was a claim about one way of
  building it**, and that claim is corrected rather than kept: a design that passes emitted code an
  operand stack or a value does put references in its frames, and the baseline form passes a frame
  pointer and an offset and nothing else, so **its emitted frames hold none** — the references live in
  a managed activation rooted by the managed frame that entered the emitted code and by a thread-static
  slot that frame sets and restores *(corrected 2026-09-15: this bullet's lead read "That the emitted
  body computes rather than delegates."; its reason read "This document proposes the numeric route
  because it is the one that answers the rooting question"; and it read "and every one of its frames
  holds managed references, which is the thing section 3 refuses" and "**No decision record has weighed
  the two**, and a reader should not read section 3's confidence as one having been taken". The frames
  sentence described one arrangement of delegation, and the rest were true of the checkout they were
  written against:
  [JSC-217](roadmap.corrections.md#jsc-217))*.
- **That `arm64` is the second architecture and `x86-32` is not.** `x86-32` is the only callee-pops
  convention in the declared matrix and is exactly where the core's retained accident happened;
  `arm64` has a fixed-width encoding, one calling convention across its platforms, and a return
  instruction that takes no immediate, so that entire defect class is unrepresentable on it. Against
  that, `arm64` needs an instruction-cache maintenance sequence that has **no managed expression**
  and no dependable library export, which is why
  [JSB-9](#jsb-9--the-arm64-encoder-emitting-only) is **emitting-only** and why its execution half is
  **excluded rather than unscheduled**: what would close that exclusion is a maintenance path this
  component can name, call and test, and not a machine, a runner or a lane. **Neither exclusion
  is a decision anybody signed**, and the support consequence — which architectures are named, and
  what happens on a declared platform with no backend — belongs to whoever schedules the work.
  **The arm64 encoder now exists and the exclusion is unchanged by that**: it emits, its output is
  pinned against known-good encodings, and an image asked to instantiate an arm64 artifact refuses
  by name. Emitting is not arming, and nothing here claims otherwise. *(From 2026-09-15 it emits for
  the numeric manifest only. The wide manifest's baseline form has no arm64 emitter, the arm64 backend
  is decided to refuse that manifest by name, and a wide artifact naming arm64 anyway is scanned
  against the unchanged arm64 table and refused at instantiation on every host; that code is being
  written: [JSC-221](roadmap.corrections.md#jsc-221).)*

- **That the native form is a WHOLE-ARTIFACT form under a restricted manifest**, rather than a
  mixed-form artifact with per-unit compilation and an interpreter fallback. This is the route the
  document took on 2026-09-07 when it stopped describing the other one, and it is the one a reader
  should weigh hardest: **the alternative is what a production engine would build**, it compiles far
  more of the language, and it is what the published rules of this repository currently forbid — one
  form per handle, no promotion, and the core's risk row making a per-unit fallback the same thing
  under another name. Whether those rules should be amended is a question for the deferred decision
  and not for this MVP. **It is [MVP-7](../../../docs/mvp.md#5-routes-taken-without-a-decision) in the
  route register**, with the alternative named there, and the consequence is here: the compilable
  language is small, it is not JavaScript, and a program outside it is refused rather than partly
  compiled. **From 2026-09-15 that consequence is the numeric form's alone, and the route register's
  row has ended.** Its settling condition — an amendment to the profile's non-goals — happened
  ([JSC-215](roadmap.corrections.md#jsc-215)), and
  [JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md) keeps the
  whole-artifact property and drops the restriction: the native form is whole-artifact under
  `broiler.javascript.numeric` with computing templates and under `broiler.javascript.wide` with
  baseline templates, one form per handle and per instance. The mixed-form alternative is still what
  the rules forbid and is still not built. **The route the wide manifest's form rests on beside its
  decision** is interpreter-backed execution, currently with calls per block rather than emitted
  instruction semantics *(corrected: [JSC-289](roadmap.corrections.md#jsc-289))*. The original
  granularity choice is recorded as
  [MVP-8](../../../docs/mvp.md#5-routes-taken-without-a-decision) *(corrected 2026-09-15:
  [JSC-216](roadmap.corrections.md#jsc-216))*.

**There is also a route this document explicitly does not take.** A managed compiled form — blocks
lowered to objects, or threaded through function pointers to statically compiled managed methods —
needs none of this: no native memory, no write-or-execute discipline, no per-architecture matrix, no
instruction-cache maintenance, and no answer to the rooting question, because the collector sees
everything. **It is also not a backend**, because it is built after verification from the bytecode and
is therefore an execution strategy rather than a payload, and the subject here is an artifact whose
payload is machine code. It is named because a reader comparing costs should know it exists, and
because the existence of this document is not an argument against it.

---

## 5. What this roadmap does not advance, and the mistake it would be

**Nothing below makes this profile compile more JavaScript, and conflating the two is how a component
ends up fast at the wrong language.** A backend takes bytecode the front end already produced; a
construct the front end refuses produces no bytecode, so there is nothing for a backend to be fast
at. **The two programmes divide by question and neither re-mints the other's stages**:

- The construct families still refused, and the surfaces still absent from the realm, are
  [the workload roadmap's](roadmap.workloads.md) —
  [`JSW-5`](roadmap.workloads.md#jsw-5--the-core-language-surface-still-refused-by-name) for the
  language surface refused by name,
  [`JSW-6`](roadmap.workloads.md#jsw-6--the-core-library-still-absent-from-the-realm) for the library
  still absent, and [`JSW-10`](roadmap.workloads.md#jsw-10--the-runs-per-manifest-whole) for the runs,
  per manifest, whole.
- The mechanisms inside the admitted surface are [the parity roadmap's](roadmap.parity.md) —
  [`JSP-2`](roadmap.parity.md#jsp-2--the-refusal-that-was-lost-a-bigint-literal-is-not-a-number) for
  the BigInt literal this front end currently consumes as a Number rather than refusing, and
  [`JSP-7`](roadmap.parity.md#jsp-7--the-surfaces-that-are-absent-without-being-declared) for the
  surfaces that stay out without being named.
- The three syntactic forms this front end refuses — a `using` declaration, a decorator, and an
  `accessor` class element — are catalogued in
  [parity section 4.3](roadmap.parity.md#43-the-types-and-surfaces-that-are-absent) and
  [workloads section 3.3](roadmap.workloads.md#33-the-syntax-that-is-refused-by-name), with the
  decorator refused by name and the other two refused as an unexpected token. **This document adds
  none of them and none of its stages moves one.**
- The regular-expression dialect, and everything else the absent Unicode character database blocks,
  is [`JSW-4`](roadmap.workloads.md#jsw-4--regular-expressions-over-the-from-scratch-matcher)'s, with
  the blocker outside this component and outside this document's reach.

**The mistake is specific and it is easy to make.** A backend is measured by running something, and
the something that is easy to run is the numeric kernel of a benchmark — so a programme that
optimises what it can already run will keep choosing work whose value is visible and will never
choose work that makes an absence stop being an absence. **Full-featured JavaScript is what those two
documents are about; this one is about what a second output form for the part that already compiles
would take**, and a record that let a reader read *faster* as *more complete* would be claiming a
capability no run has shown. Where this document needs to say what is still missing, it points at the
owner above rather than restating the gap.

---

## 6. The stages

Each stage states an objective, what it waits on, and an exit gate written the way
[section 19's](roadmap.delivery.md#19-milestones) gates are written — as conditions a run can decide,
not as work items. **None of them is scheduled and none has an owner**; assigning either is the act
that would turn a stage into a milestone with a ledger row, and the ledger carries no row that any of
them would move.

**Six of them now own code, and every one of them adds a State bullet on 2026-09-07 saying which
clauses of its own gate that code meets and which it does not** *(added with
[JSC-200](roadmap.corrections.md#jsc-200))*. Three rules govern what a State bullet may say, and they
are the reason the bullet is worth reading rather than skipping. **Owning code is not acceptance**:
no bundle has been retained for any stage below, no human has read a line, and a stage whose every
clause were met would still be a stage rather than an accepted milestone. **A gate clause is met or it
is not**, so a State bullet names the unmet clauses individually instead of summarising how far along
the stage is. And **the order in which the work actually landed is recorded even where it is not the
order this document set out** — two stages that were declared prerequisites were not done first, which
is stated in their own bullets rather than left for a reader to notice from a green suite.

**An eleventh stage was added on 2026-09-15, and it is numbered after the ten rather than among them**
*(added with [JSC-216](roadmap.corrections.md#jsc-216))*.
[JSB-11](#jsb-11--the-baseline-form-over-the-wide-manifest-and-a-frame-that-still-holds-no-managed-reference)
is the baseline native form over the wide manifest that
[JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md) decides. A decision
behind a stage is not acceptance of it either, and its State bullet names which of its clauses
[bundle JSB-11-001](evidence/jsb-11-001/README.md) meets and which it does not *(corrected
2026-09-15, after collection: this sentence ended "its State bullet says that its code is being
written and that nothing about it is collected")*. **It is not `JSB-7`**, which the arming path already
names, and a stage identifier is never reused.

### JSB-1 — Determinism over bytecode, before determinism over machine code

- **Objective.** The wide lowering is shown to be deterministic, and the one place its output order is
  not a function of source order is repaired. **Determinism has to hold for bytecode before it can be
  claimed over machine code**, and re-emission verification — the only check that reaches a code
  generator at all — is worthless without it.
- **Waits on.** Nothing. The front end and the corpora are in this checkout today.
- **Exit gate.** Every source in the wide and module corpora is compiled twice through
  `JsCompiler.Compile` and the artifacts compared byte for byte, in a check that runs where the slice
  front end's equivalent already runs — because the property the plan states is asserted today for one
  of the two front ends and not for the one that produces every artifact a backend would consume; the
  global lexical hoisting sites, whose emission order is a dictionary's enumeration order rather than
  the source's, emit in an order derived from the source, with a negative control that perturbs the
  order and is **watched failing and watched passing after revert**; and the corrections file carries
  an appended entry recording which half of the determinism claim was covered and which was not.

- **State on 2026-09-07: nothing here was built, and the backend was written over the front end this
  stage exists to pin.** The determinism assertion in the slice-compiler root's checks lane compiles
  the **slice** front end's sources twice and compares the bytes; there is no such assertion over the
  wide front end, and the wide front end is the one that lowers `broiler.javascript.numeric` and
  therefore the one that produced every artifact a backend has consumed. The global lexical hoisting
  order is untouched, the negative control does not exist, and the corrections file carries no entry
  about which half of the determinism claim is covered. **This stage's whole argument was that
  determinism has to hold for bytecode before it can be claimed over machine code, and the work went
  the other way round.** Re-emission equality is asserted today over a front end whose determinism is
  asserted for its sibling. *(Superseded 2026-10-25 by the bullet below, and kept as written:
  [JSC-319](roadmap.corrections.md#jsc-319).)*

- **State on 2026-10-25: what the gate names exists; whether it meets the gate is the profile's ledger's
  to judge** *(added 2026-10-25, at the shared JavaScript libraries programme's SJL-12.6, by
  [JSD-0080](decisions/0080-the-shared-frontend-contract-and-the-in-place-preparation.md)'s decision D14;
  corrected: [JSC-319](roadmap.corrections.md#jsc-319))*. The bullet above read "there is no such assertion over
  the wide front end", and "The global lexical hoisting order is untouched, the negative control does not exist,
  and the corrections file carries no entry about which half of the determinism claim is covered". Since the
  programme's ordering commit, `066abef` (Broiler.VM#163, merged alone on 2026-10-20), each has changed:
  - **The order is the source's.** The global lexical declarations, and an evaluated program's lexical names,
    come from `SourceOrderedLexicals`, a list in source order whose membership set is never enumerated, where two
    dictionaries' enumeration decided them. No artifact's bytes moved.
  - **The wide front end has its assertion.** The slice compiler's `--checks`, beside "the lowering is
    deterministic", runs "the wide lowering is deterministic" and "the wide lowering declares lexical names in
    source order", in `WideLoweringChecks`. The first compiles the retained corpus's wide and module rows rebuilt
    by their producer, the parse corpus's stored inputs and the second row's probes, each twice in turn and twice
    at once on two threads.
  - **The controls were watched.** K1, which reverses the order, and K2, which shuffles it per compilation, were
    watched failing and passing after revert in a scratch copy before that merge, and were not retained. Bundle
    [`sjl-12-001`](../../../docs/evidence/sjl-12-001/README.md)'s part C applies them again at its after commit
    and retains them.
  - **The corrections file carries the entry.** [JSC-319](roadmap.corrections.md#jsc-319) says which half of the
    determinism claim the rows cover, one process's compilations in turn and on two threads, and which they do
    not: an order that varies only between processes, identity across machines, and machine code.

  **This bullet judges nothing.** JSD-0080's decision D14 leaves the judgement of this stage to the profile's
  [ledger](roadmap.status.md), on its own legend. That ledger holds no JSB-1 row at this date, and reads this
  document's stages only as observed repository state, which moves nothing in it, so no record has judged this
  stage yet. [JSC-319](roadmap.corrections.md#jsc-319) names that as a finding against decision D14 for the
  profile owner. No row of the ledger moves for this bullet. Re-emission equality is now asserted beside a
  standing row over the wide front end's determinism in one process; across processes and machines, nothing in
  the checks lane asserts it.

- **State on 2026-11-15: the profile's ledger judges this stage, and its gate reads met on bundle `sjl-13-001`, not
  accepted** *(added 2026-11-15, at the shared JavaScript libraries programme's SJL-13.5, by
  [JSD-0083](decisions/0083-the-shared-syntax-library-and-the-wide-path.md)'s decision D34; corrected:
  [JSC-330](roadmap.corrections.md#jsc-330))*. The bullet above reads "That ledger holds no JSB-1 row at this date,
  and reads this document's stages only as observed repository state, which moves nothing in it, so no record has
  judged this stage yet." The [ledger](roadmap.status.md) holds a JSB-1 row from this date, judged on the two
  wide-lowering rows bundle [`sjl-13-001`](../../../docs/evidence/sjl-13-001/README.md)'s part C runs: both pass at
  step 1's base and after commit, controls K1 and K2 make the rows they target fail and pass after their revert, and
  [JSC-319](roadmap.corrections.md#jsc-319) is the entry the gate's last clause asks for. The row reads `[FULL]` and
  `In progress`: the gate read met on the bundle, and not accepted, since one person holds every role. What JSC-319
  records as not covered stays not covered, and the order section 7 argues does not change. The bullet above is kept as
  written.

### JSB-2 — The enforcement, which is right whether or not a backend is ever written

- **Objective.** What this profile's records forbid and what its automated gates check say the same
  thing **before** any page in this family is mapped executable.
- **Waits on.** The core for the half it owns: rule B5's widening to the native-memory surface,
  matched by member and by platform-invoke target, its scope reaching profile assemblies rather than
  the core three, and the rule that reads the composition register's native-execution column — all
  of which belong to **the VM-7 next action that widens rule B5 to the mapping and arming surface
  and mints the rule that reads the register's native-execution column**, and are not this profile's
  to write. The column itself already exists, so what waits here is the rule and not the column, and
  the act is named rather than numbered so the reference cannot go stale on a renumber.
- **Exit gate.** This profile's own [release gate 2](roadmap.gates.md#22-release-gates) and the
  catch-all clause of [section 23](roadmap.gates.md#23-risks-and-stop-conditions) say what the core's
  now say — the core narrowed its prohibition from *dynamic code* to **undeclared** dynamic code and
  this profile's equivalents were not touched, so **a backend in this family would trip a stop
  condition this family publishes**, which is a defect in the records rather than in the design and is
  repaired here; the corrections file carries the entry that records the narrowing; and a witness
  naming a native-memory entry point is watched failing under the widened rule and watched passing
  after revert. **This stage improves this component if every other stage below is abandoned**, which
  is why it is not ordered behind them.

- **State on 2026-09-07: the half this stage waits on is written; the half it owns is not.** The core
  half landed with the work rather than ahead of it: rule B5's scope widened from the core assemblies
  to every assembly a published image can contain and its member list gained a native half; a second
  rule reads the platform-invoke declarations that no member reference names, permitting exactly one
  assembly of this family to declare a mapping or protection entry point; a third asserts that the
  arming path is the one place in the shipping tree that names such an API and that no protection it
  passes admits a write and an execute at once; and a fourth reads the composition register's
  native-execution column against the tree in **both** directions — a `none` over an image that can
  arm, and an architecture over an image that cannot. Each carries a witness. **Open clauses, and they
  are this family's own**: [release gate 2](roadmap.gates.md#22-release-gates) and the catch-all clause
  of [section 23](roadmap.gates.md#23-risks-and-stop-conditions) still say *dynamic code* unqualified
  where the core narrowed its own to **undeclared** dynamic code, so **this family still publishes a
  stop condition a backend in it would trip**, and the corrections entry recording that narrowing has
  not been written. **And the ordering this stage asked for was not the ordering taken**: it asked for
  the enforcement to be true *before* any page in this family was mapped, and enforcement and arming
  arrive in the same change. That is weaker than the stage asked for and it is not the failure the
  stage warned of, which was arming with no enforcement at all.

### JSB-3 — The backend abstraction, and where the form is chosen

- **Objective.** One lowering acquires a second exit, and the form is an input to a compile request
  rather than anything a running program can influence.
- **Waits on.** JSB-1, for the determinism the second exit inherits.
- **Exit gate.** A backend that compiles nothing — selected explicitly, refusing every unit — produces
  artifacts **byte-identical** to the ones this profile writes today, across the whole corpus, which
  is the only cheap proof that adding the second exit did not perturb the first; the form is read from
  the request and from nowhere else, with a case showing that two compilations of one source under two
  forms differ only in the sections the second adds; the new entry point is **inside** rule N19's
  compilation-stack pattern rather than named around it, because a rule dodged by a name is a rule
  made vacuous; rule N12 holds, so no scratch buffer, code cache or encoder table is a mutable static;
  rule N1 holds, so the profile assembly still does not reference the compiler and an execution-only
  composition still provably contains no lowering; and the intermediate-form sentence in
  [section 9](roadmap.md#9-the-semantic-front-end-and-lowering) is either corrected or discharged by a
  dated decision recording that the bytecode **is** that form, with the corrections file carrying
  whichever it was.

- **State on 2026-09-07: owns code, and the signature carries the rule.** The seam exists as a pair
  of records and an interface in the lowering assembly — the finished artifact in, the emitted bytes
  with their architecture, backend version, alignment and symbol rows out, **or a refusal naming a
  reason and nothing else**. The form and the backend name are inputs to the compile request and are
  read from nowhere else; the profile assembly still does not reference the lowering, so an
  execution-only composition still provably contains no code generator. **Open clauses**: no check
  shows that a backend selected and refusing every unit produces byte-identical artifacts across the
  whole corpus, because the design has no such backend — a refusal produces no artifact at all, which
  is a different property and is not the one this clause asks for and would have to be rewritten to
  ask for; and the intermediate-form sentence in
  [section 9](roadmap.md#9-the-semantic-front-end-and-lowering) is neither corrected nor discharged by
  a dated decision, so the plan still promises a back-end-neutral intermediate form this component
  does not have.

- **State on 2026-09-25: the second open clause is read as discharged; the first is unchanged.**
  [JSD-0036](decisions/0036-the-universal-bytecode-is-the-back-end-neutral-form.md) is the dated
  decision this gate's last clause asked for, with one difference it states: the clause asked for a
  decision "that the bytecode **is** that form", meaning this profile's bytecode, and JSD-0036 names
  instead the universal bytecode admitted by
  [ADR 0013](../../../docs/adr/0013-the-universal-bytecode-extraction-record.md), and the corrections
  file carries the changed reading as [JSC-227](roadmap.corrections.md#jsc-227). It names a form that
  is not yet in the tree; the lowering acquires it as its one exit at the universal bytecode programme's
  milestone UBC-3, and on the clause's first reading the clause stays open until then. **The first open clause stands as the bullet above states it**: no check shows that
  a backend refusing every unit leaves the artifacts byte-identical. The stage is not met, and this
  bullet is not acceptance.

### JSB-4 — The artifact sections that carry emitted code and its symbols

- **Objective.** An artifact can carry emitted code and a table naming what each range is, without a
  second format version, a second verifier, or a second artifact.
- **Waits on.** JSB-3.
- **Exit gate.** Two section kinds are taken after the last kind the format defines today — one for
  the emitted bytes with their target architecture, their backend version and their alignment, one for
  the rows mapping a code unit to a range inside them — with the verifier's kind bound and its
  dispatch extended in the same change; the ordinary code section is still written in full for every
  unit — **not as a fallback, which this
  design does not have, but because the oracle of
  [JSB-10](#jsb-10--the-differential-oracle-one-source-two-forms) compares the two forms of one source
  and JSB-5's re-emission layer recompiles the carried bytecode to check the carried bytes**, and a
  reader who cannot see the bytecode can check neither *(this clause named an interpreter fallback
  until 2026-09-07: [JSC-199](roadmap.corrections.md#jsc-199))*; a manifest identity for
  the native surface joins the declared-surface table, so **a composition that declines it refuses an
  artifact naming it, at verification, with an invalid-artifact reason** rather than at run time, which
  is the property [section 6](roadmap.md#6-feature-manifests-how-the-language-surface-is-admitted)
  describes and which this stage is the second chance to get right; rule N16 holds, so one verifier
  object reads every format version rather than a second being minted; and every refusal this stage
  adds maps to exactly one core reason and is reachable from a named corpus case, as the diagnostic
  rules already require of every refusal this profile publishes.

- **State on 2026-09-07: owns code, and most of this gate is code rather than evidence.** Two section
  kinds are taken after the last kind the format defined — one carrying the architecture, the backend
  version, the alignment and the emitted bytes, one carrying a symbol row per code unit — with the
  verifier's kind bound and its dispatch extended in the same change, no second format version and no
  second verifier. The ordinary code section is still written in full for every unit. A manifest
  identity for the native surface joined the declared-surface table, and a composition that declines
  it refuses an artifact naming it **at verification**, with an invalid-artifact reason, from a named
  corpus case. **Open clauses**: nothing is retained as a bundle, so every clause above is a fact about
  the checkout and not a demonstration.

### JSB-5 — Verification of a payload that is code, and what it cannot catch

- **Objective.** The verifier's answer for an artifact carrying emitted code is pinned by a retained
  corpus, and the limit of that answer is stated by this component rather than discovered by a
  consumer.
- **Waits on.** JSB-4.
- **Exit gate.** Three layers, each with cases of its own. **Structural, always**: section framing,
  emitted length within a declared ceiling, alignment, every symbol row's range strictly inside the
  emitted bytes and non-overlapping and ascending, the architecture a value this build knows, the
  backend version the one this build emits. **Re-emission equality, where a backend is in the image**:
  the artifact's own bytecode is recompiled by the same deterministic backend and the result compared
  byte for byte with what the artifact carries — the only layer that reaches the *generator* rather
  than the *payload*, and the one JSB-1 is what makes possible. **Template-closure scan, always**
  *(this clause read **where no backend is in the image** until 2026-09-08, and the layer that landed
  runs in every image instead, for the reason that a layer running only in the configuration nothing
  in this repository exercises would first run for real in the composition that has no other check:
  [JSC-209](roadmap.corrections.md#jsc-209))*: the emitted stream is decoded against the same fixed
  template table a backend emits from, and every byte must belong to a template instantiation with
  in-range operands. And the clause that keeps the record honest: **the third layer would not have caught the accident
  VM-7 retains as a fixture** — a wrong calling convention that returned the correct answer every time
  and leaked stack until the process died millions of calls later, with no exception and nothing a
  verifier of the artifact could see. A well-formed artifact from a wrong generator is well formed. So
  the bundle states, in its own words, what an execution-only composition's trust in an emitted payload
  rests on — **that the bytes are closed under a table the emitter answers to, which is strictly more
  than provenance and strictly less than a correct generator** *(this clause asked the bundle to state
  that the trust rests on **provenance and not on verification** until 2026-09-08, when the third
  layer landed and made that sentence false: [JSC-209](roadmap.corrections.md#jsc-209))* — names
  re-emission equality as the only layer that reaches the generator, and names what would pin the
  generator instead — which is JSB-8 and JSB-10 and nothing in this stage. The corpus is retained in
  the same form as the one VM-2 retains: each entry with its hash, its expected outcome, its reason
  and its diagnostic code, replayed by this profile's own corpus check.

- **State on 2026-09-08: all three layers exist, and the third runs in every image rather than only
  in an image with no backend.** *(This bullet said, until that date, that **the template-closure scan
  does not exist**, and drew from it the sentence a reader quotes: that **an execution-only
  composition's trust in an emitted payload rests on provenance and on nothing this build can check**.
  Both readings were true when they were written and both are false now. They are replaced rather than
  edited because the second is the one somebody planned against — [JSC-208](roadmap.corrections.md#jsc-208)
  quoted it as the standing risk behind a process that died — and the correction is
  [JSC-209](roadmap.corrections.md#jsc-209).)* The **structural** layer is unchanged: section framing,
  a declared ceiling on emitted length, alignment, every symbol row strictly inside the emitted bytes
  and non-overlapping and ascending, the architecture a value this build knows, the backend version
  the one this build emits. The **re-emission-equality** layer is unchanged and is still reachable only
  through a descriptor a compiler-bearing composition selects. The **template-closure scan** is code,
  in the format assembly, and it decodes an emitted payload against a **closed table of every
  instruction template this build's backends emit** — per architecture and calling convention, each
  template carrying its fixed bytes and, for each variable field, **the closed set of values that field
  admits rather than its width**, because a displacement field admitting every thirty-two-bit value
  would accept a load from four gigabytes past the frame, which is a legal encoding and an impossible
  emission. It lives in the format assembly **for the reason that assembly exists at all**: the
  lowering emits from an encoder, the verifier scans against the table, and the scan is worth running
  only because both answer to one written-down enumeration rather than to each other — put the table
  beside the encoders and an execution-only image cannot reach it, put it in the profile and the
  encoders cannot.

- **Where it runs, and the refusal it produces.** The verifier's native link path calls it **after the
  symbol-table checks and before re-emission, in every image**, and the ordering is a decision rather
  than an accident: a payload that is not code at all should be refused as that rather than as a
  difference from what this image would have emitted. A payload that fails it is refused as
  **`InvalidArtifact` / `InconsistentStructure`** under a diagnostic code minted for it,
  `NativePayloadNotTemplateClosed`, carrying the blob-relative offset of the byte that failed; the
  registry gained the row and, for one revision of that file, a fourth reachability kind — `check`, for
  a code reached from a composition root's checks lane rather than from a retained corpus entry — which
  was **withdrawn on 2026-09-08** when the corpus entries below promoted the row to `corpus`; the
  registry rules hold the row to the retained manifest in both directions. The scan answers with one of
  twelve named clauses: an
  architecture with no table, bytes belonging to no code unit, units that overlap or run backwards, a
  byte sequence matching **no** template, a byte sequence matching **two**, an operand outside the set
  its field admits, an instantiation crossing the end of the unit it began in, a branch leaving its
  unit, a branch landing inside an instruction rather than on one, a call whose target is not a unit's
  entry point *(the numeric tables' clause: from 2026-09-15 the baseline tables admit exactly one
  call, in the bullet on the baseline tables below)*, a unit whose last instruction is not a return,
  and a byte hidden in the alignment padding between one unit and the next.

- **What holds the two directions, observed on this working tree on `win-x64` on 2026-09-08.** The
  slice compiler's `--checks` lane carries both. *Everything the backends emit, the scanner accepts*: a
  manifest of numeric programs is compiled by `x86-64-win64`, `x86-64-sysv` and `arm64-aapcs64`, **the
  emitted bytes are read back out of the artifact rather than taken from the emitter**, and every image
  is scanned and accepted. *Every template is reached*: each table's templates are all instantiated by
  one of those programs but for a single x86-64 template, which the row **names rather than tolerates**
  — `movq xmm0, rax`, emitted only for a return of `undefined`, which a numeric manifest keeps out of
  reach because it refuses a function body that can fall off its end while a program body returns its
  completion slot with an ordinary return. **The coverage rows are what make the closure rows worth
  reading**: a template no program instantiates is a template an encoder could have contradicted with
  every other row still green. Beside them a row requires the three x86-64 constants the table restates
  — the frame size, the spill slot and the register the frame pointer arrives in — to be the convention
  table's, because two records of one fact is a place for them to part company. The other direction is
  the checkable negative half: byte strings that are **legal machine code no backend emits** are
  refused by name — an indirect call through a register *(by the numeric tables; the baseline tables
  admit one register-indirect form and refuse every other, below)*, a `syscall`, a frame displacement between two
  declared fields, a slab displacement off the eight-byte grid, a materialised immediate no unit
  answers with, a unit that runs off its own end, a byte hidden in a unit's padding, a branch that
  leaves its unit, a branch into the middle of an instruction — as are a real emitted image with its
  last return removed and one with a branch displacement moved. And a whole artifact of the retained
  corpus's own shape carrying **four zero bytes** is refused **at verification** by a runtime built from
  the ordinary descriptor, which carries no emitter and is the execution-only position exactly; a
  payload that is one instruction still verifies, and nothing instantiates it.

- **And the retained corpus took the four zero bytes back.** [JSC-208](roadmap.corrections.md#jsc-208)
  removed a row whose bytes were mapped, armed and jumped into, and said that the property it stopped
  covering had to be written where a machine could not be the authority. The corpus now carries **five
  entries binding this refusal** — the four zero bytes themselves, restored as a refusal at
  verification rather than as an armed page, and beside them an emitted unit ending without a return,
  a branch leaving its code unit, a return code no backend materialises, and a word after an emitted
  unit's return — with a passing control the scan accepts and instantiation then refuses as an
  architecture no host arms. **Every one is host-independent**, because a refusal at verification is
  the same refusal on every machine. The execution-only root — the image with no backend in it —
  replays every entry of that corpus to its recorded answer, twice and with no residue, with the scan
  in its path. **And the registry has caught up with its own corpus, which is recorded here rather
  than repaired quietly.** This bullet read, for one revision of the tree: *"row 1625 is still
  classified `check`, and that kind's rule says in its own words that such a row is reached by a named
  check **and by no retained entry** … so **the row understates its own reachability** and the
  promotion is owed by whoever owns that row."* The promotion was made on **2026-09-08**: row 1625
  says `corpus` and names `wide-a-native-payload-of-four-zero-bytes`, the entry recording the bytes of
  [JSC-208](roadmap.corrections.md#jsc-208), and it is held to the retained manifest by the clause
  every other `corpus` row is held to. **The `check` kind went with it** — a kind minted for one row,
  whose defining second half was false of that row within the day, leaves behind a branch of rule N7
  nothing can reach and a list nothing may join, so the kind, its rule branch, its admitted-codes list
  and the lane reader that bound it to a composition file are all withdrawn; the registry header
  records what the word said and why it is gone. **The revision did not move with it**: `since` and
  the registry's own revision date the *meaning* of a code, and 1625 means what it meant when it was
  minted — what changed is what reaches it.

- **What the layer does not catch, and this half is why the gate's honesty clause above is not weakened
  by any of it.** It reaches the **payload** and not the **generator**. A well-formed sequence of the
  *wrong* templates is well formed: a backend that emitted a multiply where the bytecode said add
  writes a payload every clause of the scan accepts, and the scan has no opinion about what the program
  was supposed to compute. **It would not have caught the accident VM-7 retains as a fixture** — a
  caller using the wrong calling convention against a callee that was correct, which returned the right
  answer every time and leaked stack until the process died millions of calls later. The lane does
  carry a row in which an image emitted for System V is refused when it is offered as Windows, and
  **that row must not be read as covering VM-7**: the two conventions differ in three constants that
  sit in the *fixed bytes* of the table, so a mislabelled artifact is one whose prologue matches no
  template — an artifact that says it was built for a machine it was not built for. That is a property
  of a payload. VM-7's is a property of a call site, and no scan of a payload can see one.
  **Re-emission equality remains the only layer that reaches the generator**, it remains available only
  to an image that carries the lowering, and what would pin the generator instead is JSB-8 and JSB-10.

- **What an execution-only image's trust in an emitted payload rests on now, at the precision the
  replaced sentence lacked.** It rests on the payload being **closed under a table the emitter answers
  to**: every byte belongs to an instantiation of a template this build's backends emit, with every
  operand inside the set that field admits. That is **strictly stronger than provenance**, which is a
  claim about where an artifact came from and which nothing inside the image can check, and it is
  **strictly weaker than a correct generator**, which is a claim about what the bytes compute and which
  only re-emission equality or a differential oracle reaches. Three things mark the distance and they
  are worth stating as three: an artifact of arbitrary bytes is refused by this layer, an artifact from
  a backend version this build does not emit is refused by the structural layer and not by this one,
  and an artifact of well-formed instructions computing the wrong function is refused by neither.

- **The baseline tables, from 2026-09-15, and which clauses above are the numeric tables' alone.**
  [JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md) adds a template table
  per x86-64 convention for the wide manifest's form, selected by the artifact's manifest rather than
  by a field it carries. **Every clause above applies to them except the call clause**: where the
  numeric tables admit no call but to a unit's entry, the baseline tables admit exactly one call and no
  other — `call qword [rbx+disp32]`, whose displacement must be eight times a byte that is a defined
  opcode. A register-indirect call in any other form, a call through any other register, and a
  displacement naming a byte no opcode takes are all still refused. **Four shape clauses are added for
  the baseline tables alone**, reported under the same diagnostic code with two new named outcomes, a
  malformed frame sequence and a branch into one: (S1) a unit's first six instantiations are exactly
  the prologue templates, in order; (S2) those occur nowhere else, the unit's last four are exactly the
  epilogue templates, and those occur nowhere else; (S3) no unit-local branch lands on the prologue, on
  a `pop` of the epilogue or on its `ret`; (S4) the tables contain no cross-unit branch template and no
  template with a memory destination. **Why every indirect call then lands in the handler table**: RBX
  is written only by the prologue's load from the frame and by the epilogue's restore, and S3 keeps
  both from being re-entered; the frame pointer's register is written only by the prologue and the
  epilogue; every callee is managed code that preserves both; no template has a memory destination, and the
  only memory an emitted unit writes is its own stack, below the stack pointer, through the prologue's
  pushes and each call's return address, which cannot reach the frame the managed entry stored — so the
  slot the prologue loads is still the table address that entry stored; so every call reads a
  defined opcode's slot of that table. **What the scan cannot establish is which handler belongs at
  which offset**: a payload whose calls are closed under the table and name the wrong opcodes is
  closed. The handler closes that at run time by refusing an offset the managed side did not compute,
  a byte that is not its own opcode, or a frame cookie that is not its activation's, so a misplaced
  call is an internal defect and never a JavaScript answer ([JSC-218](roadmap.corrections.md#jsc-218)).
  **State**: the tables, the clauses and their checks-lane rows are being written against that decision
  on 2026-09-15, **nothing about them is observed in this bullet**, and the rows that would observe
  them are
  [JSB-11](#jsb-11--the-baseline-form-over-the-wide-manifest-and-a-frame-that-still-holds-no-managed-reference)'s
  gate.

- **Open clauses**: **the table is a restatement of what the encoders emit and not a derivation from
  them** — its own falsification line says that a template differing from the bytes the encoder method
  it names emits is what falsifies it — so the two can drift, nothing generates one from the other, and
  the closure and coverage rows are **a run rather than a proof** that they have not; and the retained
  corpus, which now binds this refusal from five entries and replays whole in the execution-only image
  with the scan in its path, still has **no replay under three publish modes and no bundle**, so every
  clause above is a fact about one working tree on one machine on one date.

### JSB-6 — The x86-64 encoder, and a frame that holds no managed reference

- **Objective.** One architecture emits, for the eligibility test section 3 fixes, with no register
  allocator and no managed reference anywhere in an emitted frame.
- **Waits on.** JSB-4 for somewhere to put the bytes, JSB-5 for something to check them, and JSB-2 for
  the enforcement to be true before any of it runs.
- **Exit gate** *(its first two clauses were replaced on 2026-09-07, when the per-unit design they
  belonged to was: [JSC-199](roadmap.corrections.md#jsc-199); they asked for an eligibility predicate
  over an opcode allowlist and for an entry guard that failed to the interpreter, and this design has
  neither)*. **Every unit of the artifact is emitted or the artifact is refused whole**, with cases on
  both sides of the line — a program the manifest admits, and a program refused at compile time with a
  diagnostic code and a source position naming the construct; the emitted frame's declaration contains
  no reference type, asserted by a scan rather than by reading; **branches are emitted in the wide
  displacement form only**, with a case covering a branch whose target is patched late, because a short
  form that overflows on a late patch is a silent miscompile and relaxation is precisely the
  optimisation that produces the defect class VM-7 retains; the encoder is a pure function of its
  input, emitting identical bytes for identical bytecode across processes and machines of one
  architecture; and every artifact the stage produces satisfies JSB-5's re-emission layer.

- **State on 2026-09-07: owns code, emits, and executes.** One architecture emits for two calling
  conventions, with no register allocator; the frame handed to emitted code is an unmanaged
  fixed-layout structure declaring no reference type; branches are emitted in the wide displacement
  form only, and the encoder says in its own text that the short forms exist, are shorter, and are not
  written here because a relaxation pass that shortened a branch and then overflowed a late patch is a
  silent miscompile. A kernel compiled to the native form and the same source compiled to bytecode
  answer identically through the whole core lifecycle. **Two clauses changed rather than closed**: the
  eligibility predicate over an opcode allowlist does not exist and cannot, because the manifest
  admits no ineligible construct in the first place — what replaces it is the admission pass, which
  refuses a construct at compile time with a diagnostic and a position; and the entry-guard clause and
  its cases are **excluded by the design rather than unmet**, since there is no guard and nothing to
  fall back to.

- **The gate's last clause gained a second half on 2026-09-08, and both halves are observed.** It asks
  that every artifact this stage produces satisfy JSB-5's re-emission layer; since JSB-5's third layer
  landed, every artifact this stage produces must also be **closed under the template table**, and it
  is — a manifest of numeric programs compiled by all three backends, the bytes read back out of the
  artifact rather than taken from the emitter, every image accepted, and every template of each table
  instantiated by one of those programs but for one the check names rather than tolerates. **That is a
  stronger reading of the same clause and not a new clause**, and it is what makes the closure argument
  worth anything from this side: an encoder that had contradicted the table would fail here, in a lane
  somebody runs, rather than in the composition that has no other check. It is stated in this bullet
  and not written into the gate above, because the gate's words are unchanged and the obligation they
  name is JSB-5's.

- **Open clauses**: no bundle, and the cross-machine half of the determinism obligation — identical
  bytes across processes and machines of one architecture — has been observed on one machine only.

- **This stage is the numeric form's, and from 2026-09-15 a second x86-64 encoder answers the same gate
  in another stage** *(added 2026-09-15)*. The objective's *eligibility test section 3 fixes* is the
  numeric manifest's admission pass, and nothing in this stage's gate or State bullets is about the
  baseline form of
  [JSB-11](#jsb-11--the-baseline-form-over-the-wide-manifest-and-a-frame-that-still-holds-no-managed-reference),
  whose encoder is a second emitter in the same backend, selected by the artifact's manifest. **Every
  clause of this gate is one the baseline form owes too**, and JSB-11 restates them against its own
  frame rather than reading this stage's observations across: every unit emitted or the artifact
  refused whole — refused only past the format's native-code ceiling, because the wide manifest admits
  nothing the baseline encoder cannot emit; a frame whose declaration contains no reference type,
  which for `JsBaselineFrame` is to be asserted by a registered rule; branches in the wide displacement
  form only; an encoder that is a pure function of its input; and re-emission equality.

### JSB-7 — The arming path, one place, with a negative control

- **Objective.** Pages are written and pages are executed and never both at once, as a property of the
  mechanism rather than a habit of its callers.
- **Waits on.** JSB-2 absolutely — a page mapped before the enforcement lands is a page mapped while
  the component publishes a prohibition it does not check.
- **Exit gate.** Exactly one type in this family names the platform's mapping and protection calls,
  asserted by a source scan in the idiom of the rule that already asserts a single construction site
  for a type in this family; that type is a state machine — allocated writable, written, armed
  executable, never writable again, released — where a write after arming and an entry before arming
  each throw rather than being prevented by convention; **the write-and-execute protection constants
  appear nowhere in the tree**, with a witness file naming one and watched failing, which is the
  negative control the core's own gate asks for; arming completes **inside verification**, before a
  shareable handle is minted, because the verified state's contract requires everything reachable from
  it to be immutable and safe for unsynchronised concurrent readers and a writable page is neither;
  the platform split is runtime dispatch or separately compiled files and **never a preprocessor
  directive**, which rule J6 forbids outright; and the arming type carries the falsification line rule
  J10 requires of anything assessed at the top of the security scale, because it is that by
  construction.

- **State on 2026-09-07: owns code, and it landed before the enforcement it says it waits on
  absolutely.** Exactly one type in this family names the platform's mapping and protection calls,
  in one file and two platform halves split by a run-time test rather than by a preprocessor
  directive; it is a state machine — mapped writable, written, armed readable-and-executable, never
  writable again, released — where a write after arming and an entry pointer taken before it each
  throw; the two protection values that would make a page writable and executable at once are written
  nowhere in this repository; and the type carries the falsification line rule J10 requires of
  anything assessed at the top of the security scale. **The single-site property is asserted by a rule
  and not only by reading**, with a witness naming a second place that maps memory and a witness
  arming a page readable-writable-and-executable, each there to be watched failing. **Open clauses.**
  **Arming does not complete inside verification**: a mapping is made per instance when a handle is
  instantiated, not before the handle is minted. That answers what the clause was protecting — a
  writable page is never reachable from the shared verified handle, because it is never reachable from
  the handle at all — by a different route than the clause names, so the property holds and **the
  clause as written is unmet**. The witnesses exist and **no bundle records them watched failing and
  watched passing after revert**, which is what this component's evidence contract asks of a negative
  control and what a green suite does not supply. And the waits-on was met in the same change rather
  than ahead of it, which JSB-2's own bullet records.

### JSB-8 — The ABI obligations, as a table with one negative control per row

- **Objective.** Every calling-convention obligation an emitted entry point owes is a row somebody can
  read, with an injection that violates it and a fast deterministic test that fails.
- **Waits on.** JSB-6.
- **Exit gate.** The table below exists in this repository as cases rather than as prose, each row
  **watched failing under its injection and watched passing after revert**, and each test fast and
  deterministic rather than a soak — because the whole lesson of the accident VM-7 retains is that a
  delayed death must be forced to arrive early. A row without a control is a habit with a table around
  it.

| Obligation | Why it is a row rather than a habit | The injection | What the test observes |
|---|---|---|---|
| The frame pointer arrives in the register this platform's convention names | The two conventions in the declared matrix disagree about which register that is, and each is plausible on the other's platform | Emit the other platform's argument register | The entry point reads a frame that is not its own, and the answer is wrong rather than absent |
| The stack pointer is identical immediately before and immediately after the call | This is the retained accident's row: a disagreement about who pops leaks per call and kills the process nowhere near its cause | Emit a return that adjusts the stack | The pointer differs across a single call, before any leak has accumulated |
| A long run of calls neither exhausts the stack nor moves the stack pointer | A leak of a few bytes per call is invisible in one call and fatal in a loop, and one call is what a unit test writes | The same injection as the row above | The run completes with a stable pointer, rather than the process dying much later for a reason nobody traces back |
| Every register the convention makes callee-saved is unchanged across the call | The two conventions disagree about two of them, which is the single most likely source of silent corruption | Clobber one of the two disputed registers | A trampoline that spills and compares reports the register that changed |
| The stack is aligned as the convention requires at the call instruction | A misaligned call is correct until the first callee that uses an alignment-sensitive instruction | Emit a prologue that leaves it misaligned | A helper requiring alignment faults deterministically rather than occasionally |
| The caller-reserved area this platform's convention requires is reserved before any call | Omitting it corrupts the caller's own frame, and only when the callee writes to it | Emit a prologue that omits it | The caller's locals differ across a call that should not have touched them |
| The result is returned in the register the convention names, for the integer and the floating-point case alike | A result read from the wrong register is a plausible wrong number rather than a failure | Return the floating-point result in the integer register | The value is wrong while the call itself succeeds |

- **State on 2026-09-07: owns code, and the table above is checks rather than prose for all but one
  of its rows.** The obligations run in the slice-compiler root's checks lane, each conforming case
  paired with an injection asserted to be caught rather than merely asserted to exist, and each fast
  and deterministic rather than a soak — the stack pointer is compared immediately either side of one
  call and then across a long run, which is the delayed death forced to arrive early. The trampoline
  keeps its own frame in a callee-saved register precisely so that the caller-pops injection can be
  survived rather than crashed on. **Open clauses**: the last row of the table — the result returned
  in the register the convention names, for the integer and the floating-point case alike — has **no
  row of its own and no injection**; the property is covered incidentally by the differential lane,
  where a result read from the wrong register would surface as a wrong value, and covering a row
  incidentally is what this stage was written to stop. And no bundle retains any of it.

### JSB-9 — The arm64 encoder, emitting-only

- **Objective.** A second architecture is **emitting-only** — emitted and pinned, and not executed.
- **Waits on.** JSB-6 and JSB-8, whose obligations it inherits before it inherits anything else.
- **Exit gate.** Emission is byte-identical for identical input, into the same sections JSB-4 defines,
  with the target architecture distinguishing it; the encoder range-checks every branch displacement
  and **refuses rather than truncating**, which a fixed-width encoding makes a bounded and checkable
  obligation; the emitted bytes are pinned by a retained corpus and checked against a disassembler
  outside this repository as an explicitly external step the bundle names as external; **the support
  table names this backend `emitting-only`, in that word, and claims no runtime identifier for it**,
  which is what the core's [release gate 11](../../../docs/roadmap.md#15-release-gates) asks an
  emitting profile to make possible — an emitting-only backend names none of the RIDs rather than
  carrying a publish-and-run obligation it could not discharge; and **no arm64 platform is claimed
  anywhere**. The execution half is **excluded rather than unscheduled**, and the reason is not a
  shortage of machines: the architecturally required instruction-cache maintenance sequence has no
  managed expression and no dependable library export, so an image that armed a page and jumped to it
  on that architecture would be relying on behaviour it cannot state. Until that has a route — a
  maintenance path this component can name, call and test, and not a runner and not a lane — a
  platform with no backend **refuses an artifact carrying emitted code deterministically, with a
  diagnostic of its own**, rather than being silently absent — which is the support property the
  core's own gate asks for and which this stage owes even though it executes nothing.

- **State on 2026-09-07: owns code, emits, and has run nowhere.** A second architecture emits into
  the same sections, distinguished by its target architecture, with the emitted bytes pinned by golden
  rows in the same checks lane; an image asked to instantiate an arm64 artifact refuses by name with an
  unsatisfied-host-assumption contract violation rather than being silently absent, on every machine,
  including an arm64 one. **The word is carried**: the support table names this backend
  **emitting-only** and claims no runtime identifier for it. **Open clauses**: the golden bytes are
  checked against expectations written in this repository and **not** against a disassembler outside
  it, which is the external step this stage asks for by name and the bundle would have to record as
  external; the branch-displacement range check refusing rather than truncating is written and is not
  pinned by a case; and no bundle retains any of it. **The execution half is excluded and remains
  excluded**, on the reason it always carried and not on a shortage of machines. *(Corrected
  2026-09-15: "emits into the same sections" is true of numeric-manifest artifacts only. The arm64
  backend is decided to refuse `broiler.javascript.wide`, whose baseline form has no arm64 emitter, and
  a wide artifact naming arm64 is refused at instantiation on every host:
  [JSC-221](roadmap.corrections.md#jsc-221).)*

### JSB-10 — The differential oracle: one source, two forms

- **Objective.** The two forms of this engine are compared against each other over the same source
  lowered by the same front end, so that a wrong generator has something that can catch it.
- **Waits on.** JSB-6.
- **Exit gate.** The differential driver gains a lane that compiles each probe **twice from one
  source** — once to bytecode, once with the backend selected — and diffs the two transcripts against
  each other and against the retained answers; every eligible unit in the corpus is covered by at least
  one probe that actually enters it, asserted rather than assumed, since a lane that compares two runs
  of the interpreter has compared nothing; **values are compared and budget outcomes are not**, because
  an emitted body cannot charge per instruction the way the dispatch loop does and its accounting
  granularity necessarily differs *(a statement about the numeric form from 2026-09-15: the baseline
  form charges per instruction at the dispatch loop's own point, so
  [JSB-11](#jsb-11--the-baseline-form-over-the-wide-manifest-and-a-frame-that-still-holds-no-managed-reference)'s
  lane compares budget outcomes as well as values, for every program that loads no program —
  [JSC-219](roadmap.corrections.md#jsc-219))* — so the resource-exhaustion dimensions rule N11's retained corpus
  pins per dimension will legitimately disagree across forms, and the bundle states that consequence
  rather than letting a lane go red for the right reason; and a negative control corrupts one emitted
  instruction and is watched failing. **Without this lane a backend is an unfalsifiable claim**, which
  is the core's own words for it, and no stage above closes that on its own.

- **State on 2026-09-07: owns code, over a handful of named probes rather than over the corpus.** A
  lane compiles each probe twice from one source — once to bytecode, once with a backend selected —
  drives both through the whole core lifecycle, and compares what each answered; values are compared
  and budget outcomes are not, for the reason this stage gives, because an emitted body charges the
  meter once for what a counter says was spent and the dispatch loop charges per instruction.
  **Open clauses**: the probes are a small named set written beside the lane rather than the corpus,
  and **nothing asserts that every code unit is entered by at least one of them**, which is the clause
  this stage calls the difference between a lane that compares two runs and a lane that has compared
  something; the negative control that corrupts one emitted instruction and is watched failing does
  not exist; and no bundle retains the lane.

### JSB-11 — The baseline form over the wide manifest, and a frame that still holds no managed reference

- **Objective.** The wide manifest has a native output form: every unit of a `broiler.javascript.wide`
  artifact is emitted as x86-64 machine code for the Windows and System V conventions, the control flow
  between instructions is emitted, and each instruction is one call into the interpreter's own dispatch
  for that one instruction — so that the form runs every program the wide manifest runs, answers what
  the interpreter answers, and holds no managed reference in any emitted frame.
  [JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md) is the decision; this
  stage is where what would show it true is written down.
- **Waits on.** JSB-5 for the scan the new tables join, JSB-6 for the backend the new encoder sits
  beside, JSB-7 for the arming path it maps through, whose protections and files are
  unchanged and whose release becomes `SafeHandle`-owned and, for this form, program-owned
  ([JSC-222](roadmap.corrections.md#jsc-222)), JSB-8 for the calling-convention
  obligations it inherits for both conventions, and JSB-10 for the differential lane it extends. **Every
  one of those owns code and none is accepted**, so this stage waits on code rather than on evidence,
  which is the order the stages above record as the one taken rather than the one asked for.
- **Exit gate.** Conditions a run decides. Every tolerance or bound a clause names is **predeclared in
  the stage's bundle before the run it judges**, and none is stated here.
  - **The bytecode form is unchanged by the interpreter becoming generic.** On one machine, against the
    merge base: the interpreted instantiation of `JsEngine.ExecuteCore` reaches optimised code rather
    than minimum-optimisation code, and its code size and stack reservation are within the bundle's
    tolerance of `Execute` at the merge base; the bytecode frame-cost measure and the benchmark
    geometric mean are within the bundle's tolerance; a bytecode conformance run over named subtrees
    gives per-variant verdict rows identical before and after; and the retained corpus replays to its
    recorded answers with no difference in the tree.
  - **The per-step instantiations are what the design says, or the fallback is taken and recorded.**
    After tier-up in the JIT-built conformance binary every per-opcode step instantiation is within the
    bundle's size bound and has no jump table; a fresh process whose first variant runs in the native
    form costs no more than the bundle's bound over the same variant in bytecode; a fresh process that
    recurses to the call-depth ceiling answers `RangeError` and never a call-depth abort; the native
    frame-cost measure admits the call-depth ceiling with the bundle's margin; and each Native AOT
    image's growth is recorded against the bundle's bound. **If any of these fails, every wrapper calls
    the one shared step instantiation**, and the bundle records the failure and the switch.
  - **The scan closes over what the encoder emits, and refuses what it does not.** A named set of
    programs — an object literal and a property read, string concatenation, a closure counter, a class
    with `super` and private members, `try`/`catch`/`finally` with a `break` through the `finally`, a
    generator resumed by `return()` and `throw()` with enough yields to emit a branch of the compare
    tree, `yield*` over a generator and over an array, a rejected `await`, an async generator with
    `for await` and `yield*`, `for-in`, `for-of` with an early exit, destructuring parameters with
    defaults, a module with an import, and `switch` with a labelled `continue` and `with` — compiles
    under both conventions, **the bytes read back out of the artifact**, and scans clean; every template
    of both baseline tables is instantiated by one of them; each hand-built refusal — a call through a
    register, a call naming a byte no opcode takes, a call past the table, a status other than the
    defect status, a unit with no prologue, a push inside a unit, a second return, a branch into the
    epilogue, a numeric unit under the wide manifest and a baseline unit under the numeric one — is
    refused under `NativePayloadNotTemplateClosed` with its stated outcome; one program's golden bytes
    per convention match a hand check against the templates; the two conventions' images decode to
    equal template sequences with equal non-register fields; re-emission is byte-identical under both;
    and every numeric and arm64 row the lane already carries keeps its answer.
  - **The two forms agree, by run, over the wide manifest.** On an x86-64 host
    `TheTwoFormsAgreeOverTheWideManifest` gives identical answers — completion value, `typeof`, uncaught
    error name and message, printed lines, outcome and fuel spent — for those programs and for named
    probes: recursion to `RangeError` at the call-depth ceiling, a throw from deep recursion caught at
    the top within the bundle's bound, a long throw-and-catch loop, a generator `return()` through two
    `finally` blocks, an uncaught `TypeError`, and an `eval` of a function called later. For the
    programs that load nothing, the smallest fuel ceiling at which each completes is equal in both forms.
    `ASwappedHandlerIsADefect` answers an internal defect for an emitted call rewritten to another
    defined opcode. `BaselineEntryPointsSurvive` shows the stack aligned at entry, the stack pointer
    identical either side of a call, and every callee-saved register preserved. The probes agree with
    collections forced during the run. **The System V half runs in the continuous-integration lane on
    a Linux runner, which retains nothing**, so the bundle names where each half was observed.
  - **Rules hold the two properties the decision's rooting argument rests on.** One asserts that
    `JsBaselineFrame` declares no field that is or contains a reference; one asserts the only places the
    unmanaged-entry attribute and the activation slot may appear; each carries a witness **watched
    failing and watched passing after revert**.
  - **The retained corpus replays unchanged**, including the entry for an architecture no host arms,
    with one entry added for a baseline payload calling a slot no opcode takes.
  - **The conformance suite, in the two forms, differs only in named classes.** On one build and one
    machine, over the pinned suite: under a deterministic allowance every per-variant difference
    between the forms is a refusal naming the native-code ceiling or a fuel exhaustion on a variant that
    loads a program; under a wall-clock allowance the only additional class is a wall-clock exhaustion in
    the native form; the machine-code workflow run and the bytecode workflow run on one commit compare
    the same way through the per-variant comparison script; and every shard of the machine-code run
    completes inside its job limit. **Any other difference is a defect**, fixed before this clause is
    met rather than classified into it.
  - **A bundle retains all of it**, as `jsb-11-001`, naming members rather than lines, and records the
    audit the design depends on: that no arm of the interpreter assigns a parameter or a local declared
    before its loop other than the stack pointer, the program counter, the current offset and the
    region; that no `continue` or `goto` bypasses the step boundary; and that every catch filter in the
    profile assembly is pure.

- **State on 2026-09-15, after collection: the code is committed, and
  [bundle JSB-11-001](evidence/jsb-11-001/README.md) meets one clause of the gate above and shows
  parts of the others: on one `win-x64` workstation in the Windows convention, and, in the System V
  convention, in the machine-code workflow run of the conformance suite (compared with a bytecode
  workflow run) and a pull-request lane job on hosted Linux runners.** *(Revised the
  same day, after those runs: this sentence ended "on one `win-x64` workstation, in the Windows
  convention only": [JSC-224](roadmap.corrections.md#jsc-224).)* *(Replaced the
  same day. This bullet read "code is being written, and nothing is collected", and said that
  `jsb-11-001` did not exist, that no gate had been run into a retained record and that no witness had
  been watched failing: [JSC-223](roadmap.corrections.md#jsc-223).)* A clause is met or it is not, so each is named:
  - **Met on that machine: the retained corpus replays unchanged**, in a JIT, a trimmed and a Native
    AOT image of the execution-only root, and it carries the entry for a baseline payload calling a
    slot no opcode takes.
  - **Not met: the bytecode form is unchanged.** Shown in part: the interpreted instantiation of
    `JsEngine.ExecuteCore` reaches fully optimised code; the bytecode frame-cost measure stops at the
    declared bound at this commit and at the merge base alike; a bytecode run over named subtrees gives
    verdict rows identical to the merge base's, and a whole-suite bytecode run from the collected build
    gives a merged report byte-identical to the merge base's; and the benchmark comparison's raw reports are
    retained, with no figure read from them. Not shown: **no tolerance was predeclared in the bundle
    before the runs it would judge**, because the bundle did not exist before them, so the code size,
    the frame-cost measure and the benchmark geometric mean meet none; the stack reservation was not
    collected; and the subtree run and the benchmark were taken at an integration commit rather than
    the collected one.
  - **Not met: the per-step instantiations.** The native frame-cost measure stops at the declared
    bound, which reports what the build promises and not a margin. Each Native AOT image's size is
    retained at the collected commit and at the merge base, and no bound was predeclared to record the
    growth against. Not collected: each instantiation's size and jump tables, the fresh-process cost,
    and a fresh process per variant recursing to the ceiling. The fallback was not taken.
  - **Not met: the scan closes over what the encoder emits.** Shown on that machine, in the slice
    compiler's checks under all three publish modes: the named programs compile, scan clean and
    re-emit identically under both conventions, every template of both baseline tables is reached, the
    two conventions decode to one template sequence, retained bytes match per convention, and the
    refusals the transcript names are refused. Not identifiable in the transcript: a refusal of a call
    past the table, the verifier's reason named on each refusal, and a hand check of the golden bytes.
  - **Not met: the two forms agree over the wide manifest.** The Windows half is shown for the named
    programs and probes, the swapped handler, the entry points and forced collections. **The System V
    half is not shown for these rows.** Its two entry-point rows did not run on that machine. The
    pull-request lane's Linux job, which ran after the collection, names no passing row, so the
    bundle's selected lines of that job show those rows only as absent from the rows not run
    *(revised 2026-09-15: this read "The System V half has executed nowhere" and said that the lane
    that would run them had not run; that lane and a workflow run have since executed the convention:
    [JSC-224](roadmap.corrections.md#jsc-224))*. The smallest completing fuel ceiling was compared for some of the
    programs that load nothing and not for all, and no bound for the deep throw was predeclared.
  - **Not met: rules hold the rooting argument.** Both rules and their witnesses pass in the suite; no
    injection into the tree watched failing and passing after revert is retained.
  - **Not met: the conformance suite in the two forms.** A whole-suite native run was compared variant
    by variant with a bytecode run under one wall-clock allowance with no difference, **and again with a
    bytecode run from the native run's own binaries, with no difference**. The bundle also retains a comparison against a native run at a
    longer wall-clock allowance **that the comparison script, as it stood at the collection, does not
    pass**: its differences, all in exhausted dimension and none in a verdict, are neither admitted nor
    classified, and this clause calls such a difference a defect (section 3 of the bundle). **The
    machine-code and bytecode workflow runs were taken on one commit, every shard job completed inside
    its limit, and no verdict differs between them. They compare clean only under the comparison
    script as widened after they were seen.** Under this clause as written, some of their differences —
    wall-clock exhaustions in the bytecode form against another allowance's exhaustion in the native
    form — are in no named class. This clause calls them defects, so **it is not met on them**. With
    guest loads exempted, the widened script also passes the longer-allowance comparison; there too
    the differences are in no class this clause names, including two whose native side is not a fuel
    exhaustion. The gate above was not amended ([JSC-224](roadmap.corrections.md#jsc-224)). No like-for-like
    comparison under a deterministic allowance exists *(revised 2026-09-15: this sentence also read "and
    neither workflow run nor any shard's job limit has been observed", and the sentence before it read
    "that the comparison script does not pass")*.
  - **Not met: a bundle retains all of it.** The audit this clause names — assignments before the
    loop, `continue` and `goto` against the step boundary, and pure catch filters — is not recorded.

  **None of that is acceptance**, no human has read a line, and a reader who meets this stage's
  objective and infers that the wide manifest runs natively on a supported runtime identifier has
  inferred what this bullet does not say.

---

## 7. Order, and what is schedulable today

**Two stages need nothing that does not exist, and they are the two that were not done.** JSB-1 is a
determinism check and one iteration order over a front end that is in this checkout today. JSB-2 is
records and enforcement, and its profile half — this family's own release gate and stop condition
still forbidding *dynamic code* unqualified where the core narrowed it to *undeclared* — is a defect
in this family's records that is worth repairing whether or not a backend is ever written.

**JSB-2 comes first among the rest, and not because it is small.** A profile in this repository that
mapped a page executable would pass every automated gate this component has while tripping a stop
condition this component publishes. That is a hole which predates every stage here and is created by
none of them, and a programme that emitted code before closing it would be building on an enforcement
gap it had itself written down.

***That paragraph was written in the conditional and the conditional no longer holds, which is worth
a sentence rather than a silent edit*** *(recorded 2026-09-07)*. A profile in this repository **does**
map a page executable. It does not pass every automated gate while doing so: the core's half of JSB-2
is written, so a rule now reads the platform-invoke declarations, a rule pins the single arming site
and its protections, and a rule holds the composition register's native-execution column to the tree.
**What is still true is the profile half** — this family's own release gate and stop condition, which
forbid *dynamic code* unqualified and which a backend in this family therefore trips.

**And JSB-1 was skipped outright, which no rule catches and nothing measured.** The two stages that
needed nothing that did not exist were the two most likely to be passed over, and one of them was:
the determinism this programme puts first is asserted for the slice front end and not for the front
end that lowers every artifact a backend has consumed. **An ordering with no gate behind it is a
preference**, and this is what that costs.

*(Noted 2026-10-25, at the shared JavaScript libraries programme's SJL-12.6, and this paragraph and this
section's first kept as written; corrected: [JSC-319](roadmap.corrections.md#jsc-319).)* The first
paragraph's "they are the two that were not done", and this one's "the determinism this programme puts first
is asserted for the slice front end and not for the front end that lowers every artifact a backend has
consumed", were true when they were written. Since then, what JSB-1's gate names has been built: since
`066abef` (Broiler.VM#163, merged on 2026-10-20) the wide hoisting order is the source's, and two standing
rows assert the wide lowering's determinism in one process. JSB-1's State bullet of 2026-10-25, in
[section 6](#jsb-1--determinism-over-bytecode-before-determinism-over-machine-code), says what exists and
what it does not cover. Whether that meets the gate is not said here, and no record has judged the stage;
the order this section argues does not change. *(Noted 2026-11-15, at the programme's SJL-13.5: the profile's
[ledger](roadmap.status.md) judges the stage from this date, by JSD-0083's decision D34, and reads its gate met on
bundle `sjl-13-001`, not accepted; the order this section argues still does not change. Corrected:
[JSC-330](roadmap.corrections.md#jsc-330).)*

**The rest are ordered by what they unblock rather than by size.** JSB-3 needs JSB-1's determinism;
JSB-4 needs JSB-3's exit to have something to write; JSB-5 needs JSB-4's sections to have something to
check; JSB-6 needs all three and JSB-2 besides; JSB-8 and JSB-10 close over JSB-6 from two directions
— one pins the interface, the other pins the answers — and neither substitutes for the other. JSB-9 is
last because it inherits every obligation above it and adds a platform question none of them has.
**JSB-11 comes after all of them** *(added 2026-09-15)*: it inherits JSB-5's scan, JSB-6's backend,
JSB-7's arming path, JSB-8's obligations and JSB-10's lane, and adds a second template table, a second
emitter and a change to the interpreter's own method, none of which any of them owns.

**One dependency sits outside this component**, and it is the one VM-7 already carries: rule B5's
widening and the composition register's declaration column are the core's to write, and the core's own
record says the amendment procedure governing part of that ground is **unexecutable** while one person
holds the minting role and both co-signing roles. No sequencing inside this document moves it.

**And nothing here waits on the snapshot.** `JS-2` is `Blocked` in the ledger and stays blocked; the
argument that this does not block work written from a specification rather than ingested is
[JSC-15](roadmap.corrections.md)'s, and it applies here as it applied before — a backend reads
bytecode this checkout already produces.

---

## 8. What this roadmap does not promise

Each of these is a rule rather than a scheduling note, and a stage that needed one relaxed would be a
different programme rather than a later one:

- **No tiering.** An artifact is bytecode, or it carries emitted code, chosen when it is compiled and
  fixed when it is verified. There is no second tier for anything to reach.
- **No promotion, no deoptimization, and no on-stack replacement.** Nothing observes a running program
  and compiles it; nothing abandons emitted code mid-body and rebuilds an interpreter frame; nothing
  resumes a body in the other form at an instruction boundary. **And from 2026-09-07 there is no
  transfer between forms at all** — this bullet ended by naming the entry guard of section 3 as the one
  transfer, and the guard does not exist, because whole-artifact compilation leaves nothing on either
  side of it to transfer to ([JSC-199](roadmap.corrections.md#jsc-199)). What a machine that cannot run
  an artifact's architecture does is refuse to instantiate it.
- **No run-time form selection.** A path that picks a form from run-time observation, or that re-maps
  a verified handle's payload, is the second execution arm this profile's non-goals refuse, and it is
  refused here in the same words.
- **No register allocator in the MVP.** The abstract operand stack is the allocation. Register
  allocation is where the determinism obligation bites hardest, which makes it exactly the thing to
  leave out of a first backend rather than the thing to be clever about.
- **No managed reference in an emitted frame, ever, under any manifest.** That sentence is unchanged,
  and from 2026-09-15 it binds two forms. **Under `broiler.javascript.numeric` the manifest is what
  holds it**, not an eligibility test over an opcode stream, so widening that manifest is a change to a
  published language surface and not a loosening of a predicate somebody could relax quietly. **Under
  `broiler.javascript.wide` the design holds it**: emitted code is handed a frame of a table address
  and a cookie, every value stays in a managed activation the collector roots, and the frame's
  declaration is to be held by a registered rule rather than by reading
  ([JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md) section 4)
  *(corrected 2026-09-15: this bullet continued "Widening the compiled language past what section 3
  admits is a different design with a rooting scheme in it, and this document proposes no rooting
  scheme"; the design that arrived for the wide manifest has no rooting scheme in emitted code and
  proposes none: [JSC-216](roadmap.corrections.md#jsc-216))*.
- **No `x86-32`.** It is the only callee-pops convention in the declared matrix and the exact source of
  the accident the core retains as a fixture. Excluding it is a rule here, not a backlog item.
- **No claim about speed, and this is the promise the built form puts under the most pressure.** No
  stage is justified by a measurement and none of them produces one. A native form that runs invites a
  number the moment anybody runs it twice, and **an observation of that kind has been made and is
  recorded nowhere**: one machine, once, no A/A lane, no predeclared rule, no repetitions, no benchmark
  host, so measurement rule L1 does not bind it and the baseline register does not carry it. **A record
  may say a native form exists and was observed to answer what the interpreter answered; it may not say
  what it is worth.**
  `JS-10` owns baselines and is `Not started`; a native form is proposed as a capability, and a record
  may say a form exists without saying what it is worth.
- **It does not advance the language, and from 2026-09-07 it has narrowed one.** Section 5 says whose
  the remaining coverage is; no stage here admits a construct, fills an absence, or widens a manifest.
  **What it did do is mint a third manifest that is smaller than both existing ones**, and a reader must
  not read a new manifest identity as new language: `broiler.javascript.numeric` admits strictly less
  than `broiler.javascript.slice` admits of anything but numbers, and a program the wide manifest runs
  today is a program the numeric one refuses *(a statement about the numeric form from 2026-09-15: the
  same program compiled under the wide manifest has the baseline form of
  [JSB-11](#jsb-11--the-baseline-form-over-the-wide-manifest-and-a-frame-that-still-holds-no-managed-reference),
  which admits no construct the wide manifest refuses and widens no manifest, so this bullet's first
  sentence stands — [JSC-216](roadmap.corrections.md#jsc-216))*.
- **And it does not accept anything.** No stage moves a ledger row, and a stage's exit gate being met
  is not acceptance: acceptance needs an owner and a reviewer decision, which nothing in this component
  has.

---

## 9. What a stage would owe if it were scheduled

Nothing in this document changes the obligations any work in this component already carries, and they
are restated here only because a stage list invites the reading that a plan replaces them:

- A retained bundle per [section 4's](roadmap.status.md#4-required-evidence-bundle) nine fields,
  collected by this profile's own script, with its failures and exclusions retained rather than
  summarised — and, for anything on this list, with the negative-controls field carrying more than one
  entry, because every stage above is defined by what it can be seen to catch.
- A registered rule in the architecture rule register for every new mechanism, with a witness whose
  file name starts with the rule identifier, and negative controls that have been **watched failing and
  watched passing after revert** — a control nobody has seen fail is worth nothing, and a control that
  makes the process crash has judged nothing.
- The two-line assurance annotation on every new declaration, the falsification line on anything
  assessed at the top of the security scale, and no preprocessor directive in any covered source.
- Appended entries in [the corrections file](roadmap.corrections.md), never edits to old ones, with the
  plan pointing at them by bare marker.
- Ledger rows moved in the same change that changes what they claim, and no count, total or score
  copied into prose anywhere.
