# Broiler.VM.Profile.JavaScript roadmap

**Status:** Proposed roadmap for the JavaScript language profile of the Broiler.VM execution core.

**[The evidence ledger](roadmap.status.md) is the authority for what has been accepted, and this
document transcribes none of it.** Which milestones have moved, what each retained bundle
demonstrates, and what every open gate clause is, are read there and nowhere else: a plan that
restates them is a second copy of the status, and the second copy is the one that goes stale
*(corrected: JSC-20)*. What this document states about the present is only what no milestone can
change without changing the ledger in the same breath — **this profile runs the pinned edition
except the surfaces [section 6](#6-feature-manifests-how-the-language-surface-is-admitted) lists
as not yet implemented; it has suspension, guest-initiated loads and the module goal, and no
snapshot; nothing in it has been read by a human; and nothing in it is accepted**
*(corrected: [JSC-251](roadmap.corrections.md#jsc-251))*.
[Section 26](roadmap.delivery.md#26-the-road-to-a-full-featured-profile) summarises what is
finished, area by area, and orders what remains into the phases that end in a full-featured
profile. No milestone is complete because its design appears in this document.

`Broiler.VM.Profile.JavaScript` is a **language profile**: one bytecode format, one verifier, one
value and frame model, one executor, one set of host imports, and one conformance suite, compiled
into a product by a composition root that names its descriptor directly. It is not an execution
core and owns none of the mechanism the core owns. It references exactly two core assemblies plus
its own siblings, and nothing else Broiler-owned, and no core milestone waits for it.

**Where it lives.** This profile is a family of product projects **inside the `Broiler.VM`
component**, at `src/Broiler.VM.Profile.JavaScript*`, and not a component with its own repository.
Three mechanisms are therefore the host component's, adopted rather than duplicated — the assurance
system and the architecture rule register, in which this profile holds a group of its own, each
recorded as a dated deviation in
[JSD-0006](decisions/0006-assurance-evidence-and-rules-adoption.md), and the licence and notice
files, which [JSD-0001](decisions/0001-placement-identity-and-assembly-topology.md) records as the
host's and which no deviation covers, because adopting them costs this profile nothing.
A fourth, the **public API
baseline**, began there and is now this family's own: the host's describer cannot reach a profile
assembly without a reference the architecture rules forbid, so this family has a baseline file and
a rule of its own *(corrected: JSC-25)*. **What is not shared is
evidence**: every gate in this document is closed by this profile's own bundles, no result from
another component is cited here, and the two ledgers stay apart. Where the text below says "this
component", read "this profile" — the argument is unaffected, and the places where the placement
genuinely changes an answer say so *(corrected: JSC-21)*.

The component was planned to start as a **snapshot copy** of a large existing JavaScript engine
whose execution arm emits IL at run time. **It does not.** Both of its front ends were written in
this checkout, and [JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md) withdraws the copy: its general front end is to be the shared
frontend of [the shared JavaScript libraries programme](../../../docs/javascript-shared-libraries/README.md), a library that names neither engine
and that both engines consume, admitted under core record [ADR 0014](../../../docs/adr/0014-shared-javascript-libraries.md).
[Section 4](#4-the-seed-what-is-copied-what-is-rewritten-what-is-written-fresh) records what the copy
would have contained and what replaces each of its rows *(corrected: JSC-293)*.

Two properties of this document are load-bearing and stated once here. **It links to no document,
path, result, or item identifier in the legacy engine component**, in either direction: the copy
is a fork, and a roadmap that cited its origin's plans would have re-created the dependency the
fork exists to avoid. And **no figure, total, conformance result, benchmark, or Native AOT sample
from any other component appears anywhere in it**. Every number this component publishes will be
its own, from its own lane, at its own commit.

---

### How this roadmap is split

This plan is three files, and beside them stand the records it is written against and never
restates. The argument stays whole in this file; the milestones and the gate material have their
own, because they are read one entry at a time rather than start to finish.

| File | Sections | What it carries |
|---|---|---|
| `roadmap.md` — this file | 1–16, 18 | The argument: what this profile is, what the core gives it and refuses it, how each piece works, and what it will ask of the core. |
| [`roadmap.delivery.md`](roadmap.delivery.md) | 19–20, 25–26 | The milestones, the order they are delivered in, the map that ties every chapter to the milestone that delivers it and the gate that closes it, and **the road to a full-featured profile: what is finished, and the phases that remain**. Start there to know where the profile stands. |
| [`roadmap.gates.md`](roadmap.gates.md) | 17, 21–24 | The measurement rules, the test and evidence matrix, the release gates, the stop conditions, and the references. |
| [`roadmap.status.md`](roadmap.status.md) | — | The evidence ledger. It, and not any file above, is the authority for what has been accepted. |
| [`roadmap.corrections.md`](roadmap.corrections.md) | — | The corrections and rejections, `JSC-nn`. What an earlier reading of this plan said, what replaced it, when, and on whose authority — and every option this programme considered and refused. |
| [`decisions/`](decisions/README.md) | — | The dated decision records, `JSD-nnnn`. A plan says what is intended; a decision record says what was chosen, what it rejected, and who signed it. |
| `evidence/js-<n>[-nnn]/` | — | The retained evidence bundles, produced by `eng/collect-js-evidence.py`. A milestone carries a numbered series rather than one bundle, because a clause found open after a collection is closed by a further bundle rather than by editing the first. Cited by the ledger and by nothing in the core's. |

**The proposal documents stand outside that table, and outside this plan.**
[`roadmap.workloads.md`](roadmap.workloads.md) asks what running the two third-party corpora whole
would take, [`roadmap.parity.md`](roadmap.parity.md) asks what standing level with the legacy
JavaScript component would take, [`roadmap.backends.md`](roadmap.backends.md) asks what a second
and third output form — an artifact whose payload is machine code — would take, and
[`roadmap.hosting.md`](roadmap.hosting.md) asks what an embedder with a document-shaped object model
would take *(corrected: JSC-213)*. Which of their stages are finished is summarised in
[section 26.2](roadmap.delivery.md#262-what-is-finished), and what they still owe is ordered by
section 26's phases. None is a plan file: none mints an identifier in the `JS-`
namespace, none moves a ledger row, and none is a status. They carry their own stage namespaces —
`JSW-n`, `JSP-n`, `JSB-n` and `JSH-n` — which are proposals for where the milestones below would
have to grow, and each names, for every gap or obligation it records, either the milestone or stage
that already owns it or the fact that nothing does. A reader who wants to know what this component
*plans* reads the table above; a reader who wants to know what it does not yet *do* reads those.

Four rules keep the split cheap and are not negotiable.

**Section numbers are global and do not change when a section moves**, so every reference written
before the split still resolves, the gates file holding 17 before 21 is intentional rather than an
error, and a new chapter takes the next unused number rather than a gap. **Milestone identifiers
are never written as links**: `JS-0` through `JS-10` are the join key between this plan and the
ledger, and they stay bare. **No count, inventory, or status the ledger already holds is
transcribed into any of the three plan files** — the ledger's own update rule 10, applied to the
document a reader opens first. A structural fact the plan itself fixes, such as how many budget
dimensions the contract has, is the plan's to state.
And **a correction is never written inline**: where implementation or a dated decision replaced
something this plan used to say, the plan states the new reading in its own voice and
[`roadmap.corrections.md`](roadmap.corrections.md) holds what it replaced. A section carries a bare
*(corrected: JSC-nn)* only where a reader of that section may have planned against the earlier
reading.

### Contents

1. [Terminology and support claims](#1-terminology-and-support-claims)
2. [Engineering invariants](#2-engineering-invariants)
3. [What the core already gives this profile, and what it refuses](#3-what-the-core-already-gives-this-profile-and-what-it-refuses)
4. [The seed: what is copied, what is rewritten, what is written fresh](#4-the-seed-what-is-copied-what-is-rewritten-what-is-written-fresh)
5. [Package boundaries and the dependency graph](#5-package-boundaries-and-the-dependency-graph)
6. [Feature manifests: how the language surface is admitted](#6-feature-manifests-how-the-language-surface-is-admitted)
7. [The bytecode format and the verifier](#7-the-bytecode-format-and-the-verifier)
8. [The value, frame, and call model](#8-the-value-frame-and-call-model)
9. [The semantic front end and lowering](#9-the-semantic-front-end-and-lowering)
10. [Execution: mapping JavaScript onto the core lifecycle](#10-execution-mapping-javascript-onto-the-core-lifecycle)
11. [Guest-initiated loads: `eval`, the `Function` constructor, dynamic `import()`, modules](#11-guest-initiated-loads-eval-the-function-constructor-dynamic-import-modules)
12. [Suspension: generators, async functions, and top-level await](#12-suspension-generators-async-functions-and-top-level-await)
13. [Realms, agents, and the host boundary](#13-realms-agents-and-the-host-boundary)
14. [The conformance oracle](#14-the-conformance-oracle)
15. [Deployment compositions, Native AOT, and the browser embedding](#15-deployment-compositions-native-aot-and-the-browser-embedding)
16. [Persistence and the code cache](#16-persistence-and-the-code-cache)
17. [Measurement discipline](roadmap.gates.md#17-measurement-discipline) · `roadmap.gates.md`
18. [Amendments this profile expects to ask of the core](#18-amendments-this-profile-expects-to-ask-of-the-core)
19. [Milestones](roadmap.delivery.md#19-milestones) · `roadmap.delivery.md`
20. [Delivery order](roadmap.delivery.md#20-delivery-order) · `roadmap.delivery.md`
21. [Test and evidence matrix](roadmap.gates.md#21-test-and-evidence-matrix) · `roadmap.gates.md`
22. [Release gates](roadmap.gates.md#22-release-gates) · `roadmap.gates.md`
23. [Risks and stop conditions](roadmap.gates.md#23-risks-and-stop-conditions) · `roadmap.gates.md`
24. [Specification and platform references](roadmap.gates.md#24-specification-and-platform-references) · `roadmap.gates.md`
25. [The chapter, milestone, and gate map](roadmap.delivery.md#25-the-chapter-milestone-and-gate-map) · `roadmap.delivery.md`
26. [The road to a full-featured profile](roadmap.delivery.md#26-the-road-to-a-full-featured-profile) · `roadmap.delivery.md`

---

## 1. Terminology and support claims

The core fixes most of this vocabulary and this roadmap uses it unchanged. The rows below are the
terms this component adds or narrows; where a term is the core's, that is said.

| Term | Meaning in this roadmap |
|---|---|
| **This profile** | `Broiler.VM.Profile.JavaScript`. One profile ID, one descriptor, one verifier, one executor factory, one payload-kind range. |
| **The core** | The Broiler.VM execution core: its three packable assemblies and the numbered core contract version they carry. Core-owned terms — verified artifact, verified handle, guest-initiated load, artifact-provider capability, external suspension, deployment composition, feature manifest, core contract version, operation-result envelope — keep their core meanings. |
| **The seed** | The legacy JavaScript engine component this component was planned to copy its front end and property storage from. **The copy is not taken** ([JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md)): no snapshot exists, and none will. The term survives because JS-0's records and [section 4](#4-the-seed-what-is-copied-what-is-rewritten-what-is-written-fresh) name it, the second verdict by verdict *(corrected: JSC-293)*. |
| **Feature manifest** | The core's term, with this profile's content: the exact JavaScript surface accepted by one version of this profile, minted as a `VmFeatureManifestId` under this profile's own ID. **A profile name alone is never a conformance claim**, and neither is a manifest name; a manifest claims only what its own retained oracle run shows. |
| **Manifest increment** | One further feature-manifest identity with a reviewed scope, its own corpus extension, and its own oracle run. An increment is not a milestone and closes none. |
| **The format** | This profile's bytecode: magic, format version, section framing, constant pool, code, exception regions, and position tables. Versioned from the first byte, independently of the core contract version, the package version, and any feature manifest. |
| **The lowering** | Source-to-bytecode translation. It is a **sibling** of the executor, not a part of it: a composition that executes precompiled artifacts contains a format, a verifier, and an interpreter and no lowering at all. |
| **Deployment composition** | The core's term. This component uses exactly three labels and mints no fourth: `execution-only`, `narrow-runtime-compiler`, `general-runtime-compiler`. They describe **when source is compiled, not how much of the language is supported.** |
| **The oracle** | An external conformance suite pinned at an immutable revision, run by this component's own harness, whose self-check proves that a failing test comes back as a failure before any shard is scored. |
| **The ratchet** | The first per-host-mode totals admitted for a manifest by the milestone that scores it. No later run of that manifest may regress against it. |

A release of this profile claims this profile: its accepted feature-manifest set, its accepted
format-version range, the core contract version it is built against, the compositions it
publishes and runs, and its deterministic exclusions. It claims no language surface a manifest
does not name and no capability a composition does not contain. An unknown feature, an
unsupported manifest, or an out-of-range format version is a deterministic load failure, never a
best-effort partial execution.

### Scope

This profile owns:

- its bytecode payload format, its format-version range, and its feature manifests;
- decoding, structural validation, control-flow and stack-consistency validation, static
  semantics, and every profile-specific resource check, all of it inside the one verification
  entry point the core provides;
- its value, frame, environment, call, construct, completion-record, exception, and suspension
  model;
- the language meaning of every guest-initiated load it declares — `eval`, the `Function`
  constructor, dynamic `import()`, and module-graph dependencies — including specifier
  resolution requests, linking, lexical context, and evaluation ordering;
- its typed normal-result and fault payloads and the projection accessors that expose them
  without adding a case to any core result enum;
- its host imports: their capability IDs, versions, signature IDs, kinds, reentrancy, thread
  affinity, and exception-translation modes;
- its standard library, its realm model, and the agent model it exposes over the core's shared
  aggregate budgets;
- its conformance harness, its pinned suite revision, its scope manifests, its failure manifest,
  and its own regression suite for that machinery;
- its own overhead measurements, its own baseline register, and the honest limits on both; and
- its packages, its compositions, and its support table; and the **content** of its assurance and
  human-review records, whose mechanism it adopts from the host component rather than owning.

The core owns, and this profile never re-implements: profile selection and the immutable catalog;
bounded binary reading, checked arithmetic, variable-length integers, section framing, and
allocation guards; the verified-artifact handle, its identity, its leases, and its lifetime; the
limit-precedence algorithm across host ceilings, profile maxima, and artifact requests; the
fifteen budget dimensions and their metering; the lifecycle state machine, thread affinity,
reentrancy, cancellation, and idempotent disposal; guest-initiated-load mediation and its bounds;
external suspension; the profile-neutral operation-result envelopes; and the composition,
trimming, and Native AOT gates for the core boundary.

### Non-goals

- **A second execution arm.** This profile has one executor. It emits no IL, builds no expression
  tree, compiles no delegate, and contains no tiering path into dynamic code. There is no
  bytecode-to-IL promotion, no deoptimization from a compiled tier, and no on-stack replacement,
  because there is no second tier for any of them to reach. A product closure containing an IL
  emitter is a release blocker, not a configuration.

  ***Amended 2026-09-07, and narrowed rather than withdrawn.*** *The core opened
  [VM-7](../../../docs/roadmap.md#vm-7--admit-a-native-artifact-form-and-in-process-native-execution),
  which admits an artifact whose payload is machine code and a composition that executes it. Read
  literally, every sentence above survives it: a native artifact is not IL, not an expression tree
  and not a delegate, and VM-7 forbids tiering, promotion, deoptimization and on-stack replacement
  in the core's own words. **What this paragraph loses is not a clause but an implication** — it was
  written to say that what this profile compiles is bytecode and what it runs is an interpreter, and
  a second output form makes the first half false while leaving the second half true of any given
  artifact.*

  *The line that replaces the implication is a property, not an intention: **the form is chosen when
  an artifact is compiled and fixed when it is verified, and a verified handle's form never
  changes.** One executor, one form per handle and per instance — nested loads included — no
  promotion and no bail-out; the native form is admitted under the numeric and wide manifests, and
  is whole-artifact under both *(corrected: JSC-215)*. A path that picks a form from run-time
  observation, or re-maps a handle's payload, is the second execution arm this paragraph refuses, and
  it is refused under the amendment exactly as it was before it. **This profile schedules no backend
  by writing this**: the milestone that would emit x86 is not written, is not in
  [the delivery document](roadmap.delivery.md), and is not in this profile's ledger. What changed
  today is what a milestone here is permitted to propose.*

  ***And a document proposing backends now stands beside this plan*** *(added 2026-09-07).*
  *[`roadmap.backends.md`](roadmap.backends.md) asks what a second and third output form would take,
  mints its stages as `JSB-n`, and organises itself around the one constraint this profile's value
  representation imposes on any emitted code. **Naming it here schedules nothing**, and that is the
  convention the two sibling proposal documents already established rather than a caution invented
  for this one: a stage in a proposal document has no owner, no ledger row and no identifier in the
  `JS-` namespace, and assigning any of the three is the act that would turn it into work somebody is
  tracking. **The paragraph above is unchanged by its existence** — the milestone that would emit x86
  is still not written, still not in [the delivery document](roadmap.delivery.md), and still not in
  this profile's ledger. What the document adds is that the question now has a written answer a
  reader can disagree with, which is the difference between a plan and an intention.*

  ***Amended again 2026-09-15, and widened in what it admits rather than in what it refuses.*** *The
  property line above read "One executor, one form per handle, no promotion", and beside the backend
  roadmap's numeric-only design it was read as leaving a native form one shape: a manifest small
  enough that every program in it compiles whole.
  [JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md) decides a second
  native form, over `broiler.javascript.wide`, whose emitted code calls this profile's own interpreter
  dispatch per block, including instructions that run alone *(corrected:
  [JSC-289](roadmap.corrections.md#jsc-289))*. The [current execution table](roadmap.backends.md#current-execution-behavior-2026-10-07)
  distinguished this baseline from the direct numeric form and the partial value form *(both removed on
  2026-12-30: [JSC-349](roadmap.corrections.md#jsc-349); the wide manifest's machine code is the universal
  container's, which keeps every refusal named here)*. **Every refusal of this
  paragraph stands**: no IL, no expression tree, no delegate compiled at run time, no tier, no
  promotion, no deoptimization, no on-stack replacement, and no path that picks a form from run-time
  observation. **What changes is two things**: a form is one per instance as well as one per handle,
  so a program a guest loads runs in its instance's form or is an internal defect; and the native
  form is no longer the numeric manifest's alone. The route register's MVP-7 named an amendment to
  this paragraph as the condition that settles it, and this is that amendment. The stage is the
  backend roadmap's `JSB-11`, which is still a proposal-document stage with no milestone row in the
  ledger; the ledger records its work only as observed repository state, in three rows
  (corrected 2026-09-15, after collection: this sentence ended "in three `[NONE]` rows"; the rows are
  marked `[PARTIAL]` since bundle JSB-11-001 was retained, and that mark is not acceptance).*

  ***And a concept proposing a universal bytecode and emitter profiles now stands beside this plan***
  *(added 2026-09-25).* *[The universal bytecode concept](../../../docs/universal-bytecode.md), with
  [its programme roadmap](../../../docs/universal-bytecode.roadmap.md) and ledger, proposes that this
  profile lower only to a bytecode shared with every language profile, that the forms it runs today be
  produced from that bytecode by emitter profiles outside this family, and that its verifier walk and
  its dispatch loop leave it for a shared walk and a shared loop that call this profile's own
  instruction arms as handlers. **Naming it here schedules nothing in this plan and amends none of its
  non-goals**, by the convention the backend paragraph above follows: the programme's milestones are
  `UBC-n`, not `JS-n`, and none is a row of this profile's ledger. What it has already done is one
  thing, and it is recorded where it belongs: [JSD-0036](decisions/0036-the-universal-bytecode-is-the-back-end-neutral-form.md)
  names the universal bytecode as the back-end-neutral form section 9 promises. **The paragraphs above
  stand as written** - one form per handle and per instance, no promotion, no path that picks a form
  from run-time observation - and the concept keeps every one of them; the milestone that would move a
  line of this profile onto the shared bytecode is its UBC-3, and the corrections that milestone owes
  this plan are filed by it and not before.*
- **A second verifier.** Whatever validates an artifact is this profile's verifier, reached
  through the core's one verification entry point. A build-time reimplementation that is merely
  supposed to agree with it is a security defect with a schedule attached.
- **A second lowering.** Where a composition compiles at run time and a later one compiles ahead
  of time, both use the same lowering assembly. The composition decides which is present.
- **A security sandbox claim.** Verification, bounded budgets, and a typed host boundary are
  correctness properties of this profile. They are not an isolation claim for untrusted script,
  and no conformance total or benchmark result may be presented as one.
- **CLR interop.** No JavaScript-reachable surface resolves a CLR type by name, constructs a
  generic type at run time, or enumerates CLR members. What a host may reach guest code with is
  decided by a typed, allowlisted, versioned capability and by nothing else - a composition that
  registered none reaches nothing - and the objects an embedder installs under that permission are
  this profile's own values rather than CLR types the guest can name
  *(corrected: JSC-210)*.
- **A debug wire protocol.** External suspension is a core lifecycle state; what a paused profile
  exposes is this profile's own surface, and a wire protocol is a separate component if it is
  ever wanted.
- **Filesystem, network, or module-map ownership.** The host owns identity resolution, transport,
  content policy, integrity checks, the module map, and the event loop. This profile asks; it
  never fetches.
- **A change to the core.** A JavaScript requirement that the frozen contract cannot express is an
  amendment proposal or a recorded refusal
  ([section 18](#18-amendments-this-profile-expects-to-ask-of-the-core)). It is never a
  language-specific path added to the core's execution loop, and never a second core state
  machine.
- **Any performance claim about another engine.** This profile publishes its own overhead against
  its own controls. Fuel figures are not comparable across profiles and are never presented as if
  they were.

---

## 2. Engineering invariants

1. **Nothing runs that verification did not admit.** Every byte this profile executes came out of
   the core's verification entry point as an immutable, profile-bound handle. Bytes acquired
   while executing take the same path before anything in them runs.
2. **Verification is total.** The verifier answers; it does not throw. Every rejection is one of
   the five verifier outcomes the core admits, carrying this profile's own diagnostic code and
   source position. An exception escaping the verifier is a contract violation, not a rejection.
3. **A structural check happens at verification or it does not happen.** No structural, index,
   stack-consistency, or handler-nesting rule migrates into first execution because a lazily
   compiling engine finds it convenient. A late check reported as a language fault makes a
   malformed artifact indistinguishable from a program that threw, and hollows out the corpus
   that is supposed to prove the boundary.
4. **The executor answers in the core's vocabulary and no other.** Every step is one of the five
   execution-step kinds. Language outcomes are typed payloads this profile owns; no profile code
   names a core outcome category, and adding a language feature never adds a core result case.
5. **No exception escapes into the core.** Every internal failure is caught at this profile's own
   adapter and converted. An escaped exception is a defect of this component even when the core
   survives it.
6. **Guest-controlled cost is charged proportionally.** An operation whose work grows with its
   input charges fuel as a declared monotone function of that input, at the declared granularity,
   with a retained fixture and an unsimplified control. A flat charge on a superlinear operation
   means a bounded budget bounds nothing.
7. **Mutable optimization state has an owner and is never reachable from a shared handle.**
   Property shapes, inline-cache slots, feedback, interned key identities, and warmed structures
   belong to a realm, a program, a function, or a runtime. Two runtimes sharing one verified
   handle share nothing mutable, and nothing process-global keys them together.
8. **The language surface grows only in reviewed increments.** Each increment mints one feature
   manifest, extends the retained corpus, and re-runs the oracle against the ratchet. No
   increment is justified by claiming an earlier manifest implies it.
9. **Unsupported surface is truthful.** Every capability a composition or manifest excludes has a
   named deterministic failure that the support table publishes. A shape-only stub does not
   satisfy a capability gate, and a composition label is not a language claim.
10. **Native AOT is demonstrated, not inferred.** Analyzer cleanliness and a trimmed build are
    inputs. Each claimed composition publishes **and runs** its workload on every declared RID
    with trim and AOT warnings treated as errors, and its published closure is read off the
    published output.
11. **No edge reaches an engine, and the shared libraries are upstream of both.** No project
    reference, package reference, or shared source item runs between this component and the
    Broiler.JS engine, or any other legacy Broiler engine component, in either direction, and
    architecture rules with passing witnesses enforce it. This family's only dependencies outside
    the component are the shared libraries core [ADR 0014](../../../docs/adr/0014-shared-javascript-libraries.md) admits, each on rule `I1`'s
    allow-list and pinned by content hash, from the shared libraries programme's milestone SJL-2.
    Fixes to a shared area flow through the shared library; engine code does not flow between the
    engines, neither engine is the other's upstream, and a shared library is never patched here
    *(corrected: JSC-291)*.
12. **No evidence transfers.** No conformance result, benchmark, measurement, review decision, or
    Native AOT sample produced by any other component is this component's evidence, and no gate
    here may cite one. Every claim starts at zero.
13. **The component is provable at every milestone.** Each milestone closes against something a
    reader can re-run: a corpus with recorded expected answers, a publish-and-run log with a
    closure report, a negative control that fails when injected and passes after revert. A gate
    that can only be closed by reading a document is a gate-design defect.

---

## 3. What the core already gives this profile, and what it refuses

The core is implemented, not paper. This section records what a profile author actually finds
there, so this roadmap plans against code rather than against prose. **Nothing in it is a claim
that the core is accepted.** The core's own ledger is the authority for the core's state and this
document does not restate it; what this plan carries is the consequence, and
[section 19](roadmap.delivery.md#19-milestones) records the core's acceptance as an external
dependency with a holder rather than assuming it away.

### The seven types this profile implements

| Type | What this profile owes it |
|---|---|
| `IVmProfileVerifier` | `Verify` over a descriptor, a payload span, a verification context, and a token, returning a `VmVerifierOutcome`. Plus three version integers — the authored core contract version, the built-against core contract version, and this profile's own verifier semantic version — and its profile ID. |
| `IVmProfileExecutor` | `Instantiate`, `Invoke`, and `Resume`, each returning a `VmExecutionStep` and each taking the operation's cancellation token; and `Unwind`, which **returns nothing** and takes a continuation plus one effective unwind allowance the core has already reduced to the tighter of the descriptor's abandon budget and the runtime's unwind budget — no token, no result. Plus its profile ID. One executor instance per runtime, created by the descriptor's factory from an `IVmExecutionEnvironment`. |
| `IVmVerifiedState` | The immutable decoded program a successful verification produces. Opaque to the core; the whole of what execution may read. |
| `IVmInstanceState` | The mutable per-instance state instantiation produces. Realms, environments, heaps, and caches live behind it. |
| `IVmProfileContinuation` | A captured, resumable suspension. Single-use, runtime-owned. |
| `IVmProfilePayload` | Every value crossing back to the caller: normal results, language faults, suspension projections. Carries a `VmPayloadIdentity` whose kind IDs must lie inside the descriptor's declared range. |
| `IVmBoundedAllocationMeter` | The adapter that lets the core's bounded allocator charge this profile's allocations, because the core's own meter type is not public. Writing it is this profile's work, not the core's. |

The five verifier outcomes are `Verified`, `InvalidArtifact`, `ResourceExhaustion`,
`Cancellation`, and `UnsupportedProfile`. The five execution-step kinds are `Completed`,
`Instantiated`, `Suspended`, `Faulted`, and `ContractViolation`. There are no others, and this
profile's whole answer space is those two closed sets.

### The descriptor is a contract, not a registration form

One full-arity construction supplies every row: identity and display name, descriptor revision,
supported format-version range, accepted feature manifests, the verifier instance, the executor
factory, artifact representation kind, artifact lifetime kind, concurrent-verification support,
thread affinity, cancellation poll bound, abandon budget, a fifteen-element default limit vector,
a fifteen-element profile hard-maximum vector, a fifteen-row budget declaration matrix, host
capability imports, the guest-load declaration, the asynchronous-instantiation declaration, the
external-suspension declaration, the payload kind-ID range, the authored and built-against core
contract versions, the conformance manifest identity and version, the diagnostics identity, the
package identity, the fault-recovery mode, the maximum uncharged work, the charging granularity,
and the artifact sharing mode. **Two of those rows have a default and the rest do not**, and the
exceptions are the point rather than a convenience: the built-against core contract version defaults
to the core's own constant because it is a machine-derived fact about the compilation rather than an
author's claim, and the artifact sharing mode defaults to the restrictive value. Everything else is
required, because "forgot a field" is worth a compile error.

The catalog validates it and refuses with a named reason from a closed set — among them
`ProfileIdReservedNamespace`, `FeatureManifestIdOutOfNamespace`,
`BudgetDeclarationMatrixIncomplete`, `VerifierWorkNotApplicable`, `PayloadKindIdRangeInvalid`,
`ProfileDefaultExceedsProfileMaximum`, `GuestLoadDeclarationIncomplete`,
`GuestLoadMaximumUnbounded`, `VerifierWorkToFuelRateInvalid`, `MaxUnchargedWorkInvalid`, and
`ChargingGranularityInvalid`. Each one this profile's descriptor can provoke gets a named negative
case; a refusal reported with the wrong reason is a defect.

Two identity rules bind this component's names before any code exists. A profile ID is two to
eight dot-separated ASCII labels, and the first label `broiler` is reserved and paired with a
Broiler package identity — so `broiler.javascript` is legitimate for this component and obliges
a `Broiler.*` package ID. A feature manifest ID must begin with its own profile's ID followed by
a dot and at least one further label, which makes `broiler.javascript.<surface>` the shape of
every manifest this component ever mints.

### The fifteen budget dimensions

`Fuel`, `WallClock`, `AllocatedBytes`, `LiveBytes`, `HostCalls`, `CallDepth`, `VerifierWork`,
`ArtifactBytes`, `SectionCount`, `DeclaredCount`, `StructuralDepth`, `NestedLoadDepth`,
`NestedLoadFanOut`, `NestedLoadBytes`, `LiveRuntimes`. The declaration matrix has no default row:
a dimension this profile does not charge says `NotApplicable` and the catalog checks that answer
against the structural consequences of the rest of the descriptor.

**The intended matrix describes the profile this component is growing into; a descriptor describes
what it is at the milestone that built it, and the two are not the same table.** The intended one
is stated here rather than deferred to the first descriptor, because a matrix nobody wrote down is
a matrix assembled from whatever made the catalog stop refusing. **JS-0 fixes it**, in the same
dated record that fixes the two limit vectors; a later milestone may correct a row with a dated
record of its own, and none may drift into one *(corrected: JSC-02)*.

| Dimension | Intended | What charges it |
|---|---|---|
| `Fuel` | Charged | Every instruction dispatched, plus the proportional families of invariant 6. |
| `WallClock` | Charged | Core-metered against the operation; this profile polls often enough for it to bite. |
| `AllocatedBytes` | Charged | Verification buffers, the constant pool, environments, objects, and the storage layer's transitions. |
| `LiveBytes` | Charged | Retained realm and heap state, reported on retention and released on instance disposal. |
| `HostCalls` | Charged | Every crossing into host code: every call into an imported host capability, every artifact-provider request, and every crossing of the host-object surface *(corrected: JSC-211)*. |
| `CallDepth` | Charged | Every interpreter frame. The default is measured, not chosen — see [section 8](#8-the-value-frame-and-call-model). |
| `VerifierWork` | Charged | Required by the catalog. Decode, structural validation, and the static-semantic stage. |
| `ArtifactBytes` | Charged | Enforced by the core's reader over the payload. |
| `SectionCount` | Charged | This format's sections are literal and framed, so the dimension has a direct referent. |
| `DeclaredCount` | Charged | Constant-pool, code, exception-region, and position-table counts, through the core's guarded count reader. |
| `StructuralDepth` | Charged | Section and exception-region nesting inside one artifact. It is a **ceiling-class** dimension, so it is charged on entry and **released on exit** rather than accumulated — see below. |
| `NestedLoadDepth` | Charged | Declared, because this profile declares guest-initiated loads. [Section 11](#11-guest-initiated-loads-eval-the-function-constructor-dynamic-import-modules) records what the contract makes reachable. |
| `NestedLoadFanOut` | Charged | Every admitted mediator request. This is the counter `eval` chains actually consume. |
| `NestedLoadBytes` | Charged | Provider-returned bytes for one operation. |
| `LiveRuntimes` | Charged | Core-metered; this profile adds nothing beyond the agent model of [section 13](#13-realms-agents-and-the-host-boundary). |

**Three of those rows are declared inapplicable while no manifest declares a guest-initiated load,
and that is the descriptor being honest rather than the matrix being wrong.** A manifest that
declares no guest load makes `NestedLoadDepth`, `NestedLoadFanOut` and `NestedLoadBytes`
**structurally unreachable rather than merely unused** — and because the catalog checks each
declaration against the structural consequences of the rest of the descriptor, declaring them
charged would be a claim two rows further down contradicts. **The host-call row is charged**,
because this profile imports one optional host capability, `broiler.javascript.write`
*(corrected: JSC-73)*, and **JS-8 flips the three nested rows** when guest loads are declared.
Their *defaults* stay generous throughout, because a zero on a dimension this profile does not use
is a claim about every neighbour that adopts defaults *(corrected: JSC-02)*.

**Allowances accumulate; ceilings occupy, and the two use different members.** Seven of the
fifteen are allowance-class and are consumed monotonically with no refund. The other eight are
ceiling-class: they bound a live measure, they are reported as retained and released, and only a
ceiling-class dimension releases. A depth counter is therefore an ordinary, refusable,
high-water-mark bound today — charge on entry, release on exit — and this profile does not need an
amendment to express one. The single caution the core's own surface carries is that the retention
report returns nothing: a refusal on a ceiling-class dimension is latched and surfaces at the
operation's next charge or poll, so **a ceiling-class dimension cannot carry a guest-observable
refusal**. **Gating on a charge instead does not recover one, and this is read off the shipped core
rather than inferred from the contract:** a refused `TryCharge` at any scope latches exhaustion on
the meter, and the core rewrites the completed step as `ResourceExhaustion`
whatever the profile does with the `false` it was handed. **There is no guest-observable budget
refusal on the current contract, in any spelling.** This profile has no construct that needs one
today — a JavaScript allocation failure is a host-level condition, not a value the language reads
back — but it must not design one on the assumption that a charge can be refused politely, and the
other intended profile has met exactly that wall.

**A maximum is a statement about this profile; a default is a statement about its neighbours.** A
profile hard maximum is **not** a statement of what this profile uses; the defaults are that. The
maximum is the most this profile would tolerate a host granting, and it binds **this profile's own
artifacts and nobody else's**: it is applied at verification, against the profile the artifact
names, intersecting the host's ceiling with the maxima of that profile and of no other. A tight
maximum therefore constrains only what this profile accepts, a neighbour's constrains only its own,
and there is no obligation to publish an unconstrained maximum on a dimension a neighbour might
declare inapplicable *(corrected: JSC-01)*.

**The default is the declaration that reaches other profiles, and that is the whole of the hazard
this section carries.** A host that adopts profile defaults rather than stating numbers gets the
*tightest default in the catalog*, per dimension, because at runtime creation no profile has been
selected and there is no other safe answer. So a stingy default on a dimension this profile barely
uses is what constrains a profile composed beside it, a neighbour's zero default reaches this
profile the same way, and a host that wants more states an explicit ceiling. JS-0 declares this
profile's defaults with that in mind, and
[section 15](#15-deployment-compositions-native-aot-and-the-browser-embedding) records that
reconciling two profiles' declarations belongs to whichever component composes both.

### What the core refuses to do for this profile

- It stores no values, inspects no frames, and knows no opcode. There is no shared value ABI to
  reach for and none is coming.
- It discovers nothing. No assembly load, no type lookup by name, no scan, no activator, no
  module-initializer ordering. A composition root names this profile's descriptor directly or the
  profile is not in the image.
- It provides no argument channel. An invocation request carries one UTF-8 entry-point name and
  nothing else. [Section 10](#10-execution-mapping-javascript-onto-the-core-lifecycle) records
  what this profile does about that, and
  [section 18](#18-amendments-this-profile-expects-to-ask-of-the-core) records whether it becomes
  an amendment proposal.
- It gives an executing profile no way to *instantiate* through the core the handle a
  guest-initiated load returns. What it does give is the handle's own verified state, which is
  this profile's object — and that, not a nested core instantiation, is how `eval` runs. Section
  11 works this through, because it is the single most consequential contract reading in this
  document.
- It offers no persisted envelope. Bounded outer-envelope parsing is admitted by the contract and
  implemented by no core milestone, so [section 16](#16-persistence-and-the-code-cache) plans a
  code cache that does not exist yet and gates it accordingly.
- **It admits exactly one verification input form, and that is settled rather than open.** There
  is no compile-directly-to-verified-handle path and no lazy per-section verification: the byte
  round trip is mandatory, and verification is whole-artifact and eager, so a handle means the
  whole artifact was verified. Every byte this profile executes — including every byte it lowers
  in its own process, on a browser's critical path — is serialized and re-decoded through the one
  verification entry point. Each is reopened only by a numbered amendment, and
  [section 18](#18-amendments-this-profile-expects-to-ask-of-the-core) carries both with their
  counterweights.
- It will not learn this profile's semantics. A requirement that cannot be expressed through the
  profile-facing checklist is an amendment or a refusal, never a special case.

---

## 4. The seed: what is copied, what is rewritten, what is written fresh

**The copy is not taken.** [JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md) withdraws it, on the shared JavaScript libraries
programme's decision SJL-D-7 *(corrected: JSC-293)*. What the core roadmap's conditions on the copy
protected still holds, in the form that fits a shared library rather than a fork: no edge in
either direction reaches the Broiler.JS engine or any other legacy Broiler engine component, the
family's only outside dependencies are the shared libraries core ADR 0014 admits, fixes to a shared
area flow through the shared library, and neither engine is the other's upstream
*(corrected: JSC-292)*.

This section is kept as the record of what the copy would have contained and what replaces each of
its rows. Its subsections describe a snapshot nobody took.

### 4.1 The snapshot identity

**A snapshot identity is not one commit.** The seed component has three nested submodules whose
revisions its build depends on, so the record is recursive and a second checkout must be able to
re-derive the same tree from it:

| Field | Recorded value |
|---|---|
| Seed component commit | `0341e5c98553b43569217aa7a30c8a01a1eada0c` (branch `main`, 2026-08-27) |
| Nested submodule | `d0c036783bdeeedaeb657a69bea6e2d5f5d438e9` — extended date-time |
| Nested submodule | `4df3fb8e005d9688921c235ccc44e2e89746180e` — regular-expression engine |
| Nested submodule | `151799bb010bd8c882e07bace636ed12197c3410` — Unicode and locale data |
| Resolved package graph | Recorded at snapshot time, with the lockfile identity |
| SDK and runtime | Recorded at snapshot time |
| Working tree | Clean, asserted, or a retained patch identity |

That row set is the **candidate** identity, and nobody took it. JS-2 no longer takes a snapshot,
so these values are never replaced *(corrected: JSC-293)*.

**One honest defect in the candidate, recorded rather than discovered later.** A repository gate in
the seed is red at that commit: a configuration test asserts a smaller ownership set than the tree
contains. A snapshot precondition asking for every gate green at the snapshot commit is not
satisfied by this candidate today. That is a small, cheap, nameable thing to fix before the
snapshot — and naming it is the point, because "take it when it is green" is not a precondition if
nobody has checked whether it is green. **Nobody has re-run the seed's gates from this component**,
so the defect is inherited from this document's own reading rather than confirmed here, and **JS-2
owns verifying it against the seed's own suite and either fixing it or recording the exception**.

### 4.2 What "after the fix work lands" can and cannot mean

The core roadmap says the snapshot is taken "once the legacy fix work has landed". **There is no
programme in the seed component under that name.** What exists is several concurrently open
programmes, most of which cannot be forecast to complete: one is blocked on a cyclic graph
proposal, one is blocked on an unanswered soundness question, one is explicitly permitted to end
in cancellation, and the performance programme is unaccepted on every platform it names. A
precondition written as "when the programme completes" would be a precondition that never fires.

So this roadmap replaces it with an itemised waited-on set: per open item in the seed that would
rewrite source this component copies, either **wait** with a stated reason or **do not wait** with
a stated consequence. The set is small and knowable, and
[JSD-0005](decisions/0005-the-seed-waited-on-set-and-snapshot-stop-condition.md) is the dated
ruling on every row of it — **one `wait` and four `do not wait`**. Waiting is justified only where
the seed is about to become more correct *in the surface being copied*; waiting for a reshuffle of
code this component reshuffles anyway buys nothing and costs the difference between an early
snapshot and a late one:

| Open work in the seed | Would rewrite | Disposition |
|---|---|---|
| The module/ESM conformance push and the generator, async, and early-error correctness work landing beside it | Parser, static semantics, and the built-in library — precisely the copied surface | **Wait.** These are semantics this profile wants correct in its seed, and re-deriving them after the fork costs more than waiting. |
| Regular-expression backend adoption: one match-data abstraction across the exec, split, and replace paths, retiring the translator | The regular-expression surface of the library | **Do not wait**, and scope the first manifest to exclude regular expressions, publishing the exclusion. `broiler.javascript.regexp` is already a separate manifest identity, so the exclusion is a manifest that has not been minted rather than a hole in one that has *(corrected: JSC-03)*. |
| The standard-library split into core, temporal, internationalization, and regular-expression parts | The library's assembly shape | **Do not wait.** This component performs its own split at ingest along manifest lines, which is a different split for a different reason. |
| A rename of every assembly, namespace, and package ID across the seed | Every file a copy takes | **Do not wait.** This component renames on ingest into its own namespace on the first commit, which subsumes it. Waiting for a rename in order to rename again is pure delay. |
| The project-shell restructure that would extract a backend-neutral front end | Nothing, by its own terms — it is forbidden from moving production code | **Do not wait**, and do not plan against it. This component performs its own extraction. [Section 9](#9-the-semantic-front-end-and-lowering) says so plainly because the alternative is planning around an extraction that will not arrive. |

**There is no stop condition, because there is no snapshot.** JSD-0005 gave the snapshot one, a
date and a commit budget, so that a precondition could not become a permanent postponement.
[JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md) withdrew the copy before that date, and the stop condition with it: nothing is taken
on any date, and the waited-on set above has no subject *(corrected: JSC-293)*. The core contract's
acceptance, the other leg of the core's condition on the copy, no longer binds JS-2 either, because
nothing is adapted from a copy to a moving contract.

### 4.3 The copy table

Sizes are approximate and are sizing evidence, not measurements. What matters is the verdict
column.

| Seed material | Roughly | Verdict |
|---|---|---|
| Tokenizer and parser: scanner, token stream, classifiers, numeric coercion, pattern validation | 11,000 lines | **Withdrawn.** The shared frontend's tokenizer and parser replace it, at the shared libraries programme's milestones SJL-12 and SJL-13 *(corrected: JSC-293)*. |
| Syntax tree and visitors | 3,000 lines | **Withdrawn.** The shared frontend's canonical tree replaces it (SJL-12, SJL-13), so no unsafe block arrives with it *(corrected: JSC-293)*. |
| Backend-neutral static analysis extracted from the lowering project: post-parse validation, free-name analysis, declaration and hoisting analysis | 5,000 lines, out of a 20,000-line project | **Withdrawn.** The shared frontend's static semantics replace it, at the programme's milestone SJL-15 *(corrected: JSC-293)*. |
| Property storage: hidden-class shapes with a transition table, shape-only slot storage with its one-way materialization boundary, packed/holey/dictionary element arrays, the named-property trie | Part of ~2,700 lines | **Withdrawn.** The object model is this profile's own, written in this checkout, and the shared libraries share no object model *(corrected: JSC-293)*. |
| The interned property-key table | Small | **Rewrite.** Its static constructor initialises its own fields by reflection, which is trim- and AOT-hostile in the lowest layer of the graph, and its identities are process-wide where this profile needs them realm-scoped. |
| Standard library, core surface | ~30,000 lines | **Rewrite.** The gate on entry to JS-4 exists precisely so this answer is known before a file is taken, and [section 8](#8-the-value-frame-and-call-model)'s answer is *replace* — so a library typed against the seed's boxed value base type cannot be copied and re-typed. Its semantics are taken as specification, it is re-implemented against this profile's value struct, and its tests are ported and labelled as ported *(corrected: JSC-24)*. |
| Standard library, optional surfaces: temporal, internationalization, regular expressions | ~29,000 lines | **Rewrite, behind separate manifests**, for the row above's reason: they are the same assembly typed against the same value base type, so none of them is a copy either. Together they are about half the library. None belongs in the first feature manifest, and each gets its own identity so a composition can decline it truthfully — which also means each carries its own cost, at the milestone that mints its manifest, rather than all three landing with the core surface *(corrected: JSC-24)*. |
| The built-in registration source generator and its attribute vocabulary | ~1,600 lines | **Withdrawn.** Registration is this profile's own, and the shared libraries share no built-in object implementation *(corrected: JSC-293)*. |
| The value base type's dynamic-metaobject interface and its binder | Small, pervasive | **Amputate at ingest.** It is a runtime-code-generation path sitting on the base class of every JavaScript value, so the decision cannot be deferred past the first copied file. |
| A dead registration attribute family | ~120 lines, zero usages | **Delete at ingest.** A copy that begins by deleting provably dead inherited code is cheaper to review than one that carries it. |
| Cross-assembly module-initializer wiring | ~360 lines — one initializer body, plus seven satellite initializer files | **Delete.** The core forbids the discovery this exists to perform; a composition root wires what it composes. |
| Prototype patching that the same file registers rather than initialises: substitution for the replace protocol, legacy accessor lookups, species constructors, string tags, Annex B legacy statics, disposable stacks | ~2,000 lines, in the same file as the wiring above | **Re-home, then re-implement with the library.** It is registry-registered semantics that happens to sit beside a module initializer. The attachment is deleted; the semantics are not. **These lines are already inside the core-surface row above — the two library rows partition the same assembly, so do not add the sizes twice.** |
| The CLR-interop assembly | ~1,600 lines | **Exclude by name.** It resolves types from script strings, constructs generic types at run time, and activates instances. It is structurally incompatible with the non-goals in [section 1](#1-terminology-and-support-claims). |
| The module-host assemblies | ~1,500 lines | **Exclude by name.** They are host integration doing filesystem and package resolution. Module *syntax* lowering is front-end work and is copied; module *hosting* is the embedder's, behind the artifact provider. |
| The expression model, the IL emitter, and the tree-building and generator-rewriting layer between them and the runtime | ~16,500 lines | **Exclude.** This is the arm this profile replaces, and it is larger than the part of the seed being kept for the same job. |
| The numeric bytecode island and its offline compiler | ~660 lines | **Reference as prior art in prose only; copy nothing.** It has no object model, no strings, no properties, no calls, no closures, no exceptions, no modules, no async. Its value is that it proved a no-emitter closure can publish and run, and this roadmap does not restate that as evidence for anything. |
| The regular-expression engine, the Unicode property tables, and the locale data | ~3,700 for the matcher; ~26,000 more on the Unicode and locale side, most of it generated tables | **Admitted packages instead.** `Broiler.Regex` (the programme's SJL-11) and the Unicode owner's packages (SJL-7) are admitted under ADR 0014; the locale and time data are generated by the shared generators from the shared pins into this family's own data assembly (SJL-8, SJL-9), and no package carries data. The dead extended date-time reference is dropped *(corrected: JSC-293)*. |
| The test corpus for the library and the storage layer | ~27,000 lines | **Withdrawn with the copy.** Nothing is copied or ported from the seed; the shared libraries carry their own tests and the shared conformance vectors *(corrected: JSC-293)*. |
| The conformance harness, sharding, host modes, self-check fixtures, merge, and audit tooling | Method, not code | **Re-implement the method.** [Section 14](#14-the-conformance-oracle) states the method in full so it can be built from this document. **No total, manifest entry, known-gap entry, or triage finding crosses the fork.** |

### 4.4 What the copy actually costs

Four things are true at once and the roadmap is easier to execute if all four are said.

**The front end is in good condition, and the distinction matters.** A forced trim and AOT
analyzer build over the parser produces **no warning attributed to the parser or the syntax
tree** — and produces plenty attributed to the neighbouring assemblies its reference closure
drags in. Both halves are the finding. The copied source is clean; the closure it currently sits
in is not, which is exactly why JS-2's gate asks for zero warnings **anywhere in the closure**
rather than zero attributed to the project. A per-project number would be satisfied on day one
and would prove nothing.

**Two things make the seed's lowering AOT-hostile, and only one of them is a graph problem.** The
*transitive project reference* into the IL emitter is caught by a graph assertion. The lowering's
own source is not clean: it carries roughly two dozen per-call-site reflective member
resolutions across nine files, one of them keyed on a run-time string behind a locked static
dictionary, plus a module initializer. Both families are exactly what JS-2's exit gate scans for,
so the gate on the lowering is that metadata scan and not only a graph assertion.

What [section 4.3](#43-the-copy-table) actually re-homes — the post-parse validation, the
free-name analysis, and the declaration and hoisting analysis — is free of both, and *that* subset
is what "adaptable" describes. It does not describe the emitting visitors, which this profile is
not copying.

**The runtime is in better condition than a blanket claim would suggest.** The value model, the
storage layer, the standard library, the globals, and the debugger contain no IL-emission API in
their own source at all. The library reaches an emitter transitively through three files and two
runtime types. The interop assembly is the only structurally incompatible project in the set.

**The value representation is the expensive problem, and it is the reason one row of the table
above says rewrite.** Every JavaScript value in the seed is a heap-allocated CLR reference type: no
tagged small integers, no NaN boxing. An eight-byte tagged struct exists in the seed and is
deliberately unused. This is the seed's own most-measured performance defect, and it is *also* an
ABI decision this profile cannot defer, because the standard library is typed against whatever
answer it gets. [Section 8](#8-the-value-frame-and-call-model) makes it a gate on entry to JS-4 and
[section 23](roadmap.gates.md#23-risks-and-stop-conditions) makes shipping library code while it is
open a stop condition — **which is the mechanism working**: the gate was taken before the milestone
started, the answer was *replace*, and the library milestone was re-scoped rather than discovered
mid-flight *(corrected: JSC-10, JSC-24)*.

**Nothing is reviewed and nothing is green.** The seed carries no human review decision that this
component inherits; its own review record is stale by hundreds of commits and its own rule
invalidates it on any later change. Every copied unit enters this component as unreviewed code
under this component's own assurance annotations, and the review debt is this component's from the
first commit. [Section 19](roadmap.delivery.md#19-milestones) schedules that as work with an owner
rather than assuming it away.

### 4.5 Licence, attribution, and one notice that must change

The seed is Apache-2.0 and is itself a derivative of an upstream Apache-2.0 JavaScript engine, so
a copy carries the obligations of that licence: retain the notices, mark modified files as
changed, and carry the NOTICE content forward. **The licence and notice files that discharge those
obligations are the host component's**, not this profile's — this profile is a family of projects
inside it — so what JS-2 lands is a row in the host's notice rather than a file of its own, and it
lands in the same change that introduces the copied tree. No pointer into the seed's tree is
carried either way.

One consequence reaches outside this component and must not be discovered at release time: the
core component's third-party notice currently asserts that nothing it ships is vendored or
copied. That assertion is scoped to the core's own packages and stays true — but only if it
stays scoped. JS-2 carries an explicit item to confirm the scoping, or to amend the notice, with
the release owner co-signing. An attribution obligation discovered during a publish is a stop.

**This section is the seed's obligation and it is not this component's only one.** The conformance
suite is separately licensed third-party material that this component also ingests, and carrying a
notice forward requires having the notice: the suite's own content is not in this checkout until
the revision is retrieved, hashed and archived, which is a human action nobody has performed. That
obligation is [section 14](#14-the-conformance-oracle)'s and lands at JS-3a, in the change that
first ingests a suite file, together with the re-confirmation of the core's standing claim against
what the ingestion adds to the tree. Neither obligation discharges the other, and
[release gate 12](roadmap.gates.md#22-release-gates) checks both against the shipped tree
*(corrected: JSC-30)*.

### 4.6 This document is the plan

Nothing in the seed component plans, schedules, or gates anything here, and no item identifier
from it appears anywhere in this roadmap — in either direction, because a plan that cited its
origin's plans would re-create the dependency the fork exists to avoid. A reader who goes looking
in the seed will nevertheless find a competing, superseded plan for this component's work; that
hazard, and what it consists of, is recorded in
[the corrections and rejections](roadmap.corrections.md#4-hazards-and-deviations-a-reader-will-meet).

---

## 5. Package boundaries and the dependency graph

The topology is decided and built rather than proposed. No assembly exists to shorten a file; each
enforces a dependency, AOT, deployment, ownership, test, or package boundary, and the split is
justified rather than assumed — a single assembly would need no justification, and this one does.
The justification is the pivot: the format must be referenced by two projects that may not
reference each other, and the lowering must be absent from an execution-only closure.

| Logical boundary | Assembly | Responsibility and dependency rule |
|---|---|---|
| Format | `Broiler.VM.Profile.JavaScript.Format` | Opcodes, schema, encoder, decoder, and the format-version range. **The pivot**: the executor and the lowering must agree on the bytecode and neither may depend on the other, so both reference this and it references neither. |
| Profile | `Broiler.VM.Profile.JavaScript` | Descriptor, verifier, executor, value and frame model, object model, standard library, host imports, payload projections. References the two core assemblies and the format. |
| Lowering | `Broiler.VM.Profile.JavaScript.Compiler` | Tokenizer, syntax tree, static semantics, and source-to-bytecode lowering. A **sibling** of the profile, not a part of it. References the format; never referenced by the profile. |
| Composition roots | `Broiler.VM.Composition.JavaScript.*` | One per named deployment composition. The only projects that know which profiles and capabilities an image contains. **Not under the `Broiler.VM.Profile.` prefix**: every architecture rule that identifies a profile assembly keys on that prefix, so a composition root under it would be a profile assembly to the rule that forbids a profile from referencing the runtime — which a composition root must do *(corrected: JSC-06)*. Non-packable unless the composition register advertises them. |
| Test-only | the tooling that **judges** a retained artifact rather than producing it | Never referenced by a product project and never present in a published closure. **What produces evidence is not in this row, and the list of exceptions is longer than it first looked** *(corrected: JSC-34)*: the retained corpus, the fuzz mutator, the soak, and the aggregate-budget exercises are all written by composition roots, because each has to drive this profile's own verifier and executor and a test project may not reference a profile assembly. A corpus a test project produced would in any case be a corpus the product path never exercised. |

### What a composition root contains that its label does not describe

**A composition root is a product project, and this component's roots carry more than the image
they demonstrate.** The execution-only root holds the corpus replay, the ordering assertions, the
fuzz mutator, the soak over recycled runtimes and the shared-aggregate-budget exercises, and every
one of them is in the closure it publishes. That is forced rather than chosen: each has to drive
this profile's own verifier and executor, and the core's rules forbid a test project to reference a
profile assembly and forbid a composition root to reference the core's fixture assembly. There is
nowhere else for them to be.

**The conformance harness is in the same position, and it is said here rather than left to be
found at JS-3a** *(corrected: JSC-40)*. [Section 14](#14-the-conformance-oracle)'s harness lowers
suite sources, verifies the artifacts and runs them, so it drives this profile's own lowering,
verifier and executor, and the same two rules leave it nowhere but a composition root — one that is
never advertised, publishes a closure of its own for its own evidence, and is cited as evidence for
no other composition. That changes the scan the ingestion path is held to: not *no published
closure*, which the harness root's own publish would falsify, but **no package and no advertised
composition's closure**, with the negative control adding the reference from the execution-only
root, which is the direction that would actually ship.

Two consequences are stated here so a reader meets them before a closure report does
*(corrected: JSC-34)*. **The `execution-only` label describes a reference set and not a file
inventory** — [section 15](#15-deployment-compositions-native-aot-and-the-browser-embedding)'s
table says what the image *can do*, which is verify and execute and not compile, and the assembly
count is what carries that claim. And **the closure gate's "no test assembly" clause is satisfied
by the assembly boundary while the property is weaker than it reads**: no test *assembly* is
present, and a mutator and a soak driver are. A root that is ever advertised has to answer for
that separately, which is one more reason none is advertised today.

Whether the profile assembly itself later splits further — a value and object model separated from
the standard library, for instance — is **deferred and not decided**: the single-assembly default
holds until evidence argues otherwise, and a split needs both a dated record of its own and a
revision of the core's topology record, because the assembly budget is the core's
*(corrected: JSC-07)*.

```text
Broiler.VM.Abstractions            ──→ (nothing)
Broiler.VM.Binary                  ──→ (nothing)
…Profile.JavaScript.Format         ──→ (nothing Broiler-owned)
…Profile.JavaScript                ──→ Abstractions + Binary + Format
…Profile.JavaScript.Compiler       ──→ Format  (+ Abstractions where it builds descriptors)
composition root                   ──→ Broiler.VM.Runtime + the profile + (a lowering, or not)
```

The rules the verified graph retains, whatever the names become:

- the profile's Broiler.VM reference set is **exactly** the two core assemblies — no reference
  to the core runtime, no package reference to a third core package, no `InternalsVisibleTo` in
  either direction. **A profile's own siblings sit outside that set**: it is a set of
  *Broiler.VM-owned* assemblies, and a profile component's format assembly, lowering, and
  composition roots are not members of it, because the format pivot above is incoherent unless a
  profile may reference its own format assembly. The core states this in ADR 0011's obligation P1
  and in ADR 0001, and ADR 0001 revision 5 exempts a sibling **in the same profile family** from
  the rule that otherwise forbids referencing a `Broiler.VM.Profile.*` assembly from outside a
  composition root — keyed on the language segment, so a JavaScript project referencing a
  WebAssembly one is still a violation. Decision
  [JSD-0001](decisions/0001-placement-identity-and-assembly-topology.md) records the profile's
  half *(corrected: JSC-05)*;
- the profile never references the lowering, which is what makes an execution-only image contain
  a format, a verifier, and an interpreter and no compiler at all;
- no product project references a test project, a fixture, or a conformance host;
- **no edge in either direction reaches the Broiler.JS engine or any other legacy Broiler engine
  component**, asserted by an architecture rule with a passing witness and a negative control,
  including the inbound half; the family's only dependencies outside the component are the shared
  libraries core ADR 0014 admits, each on rule `I1`'s allow-list and pinned by content hash, from
  the shared libraries programme's milestone SJL-2 *(corrected: JSC-292)*;
- **no edge in either direction reaches any other Broiler.VM profile family**, asserted the
  same way and with the same negative control. This is a separate rule from the one above and it
  is not implied by the reference-set clause, because that clause already tolerates one further
  Broiler.VM-named assembly — this component's own format. Two profiles in one browser image are
  composed by a composition root; they are not linked to each other. The core states the rule, the
  extraction gate's fourth condition *is* this property, and
  [section 15](#15-deployment-compositions-native-aot-and-the-browser-embedding)'s cross-profile
  boundary depends on it staying true — so a rule only one of the two profiles enforces is a rule
  that can be violated from the untested side;
- every namespace matches its assembly. The seed violates this in one place in a way that makes a
  copied assembly *look* like it depends on an IL emitter, and copying that verbatim would put a
  false dependency into the first commit; and
- there is no aggregate profile-listing type anywhere. One would reference every profile assembly
  and defeat the exact-closure reports the compositions depend on.

---

## 6. Feature manifests: how the language surface is admitted

The core fixes a manifest's shape and identity; this profile fixes its content. Three rules make
that a gate rather than a label.

**One manifest, one reviewed scope, one oracle run.** A manifest is minted with an explicit list
of what it admits, an extension to the retained malformed corpus, and its own conformance run
from an exact commit against the pinned suite revision. A manifest with no retained run of its
own is not accepted, and the support table says so.

**Increments do not inherit.** Manifest *n+1* admits what its own scope names. It may not be
justified by arguing that manifest *n* implies it, and the admission criterion for what belongs
in the next increment is recorded in the allocation table below rather than decided per commit.

**A manifest is refused, not degraded, and so is a feature outside it.** An artifact naming a
manifest this descriptor does not accept is `InvalidArtifact` with reason
`UnsupportedFeatureManifest`. There is no partial acceptance and no fallback to a smaller manifest.
And **a well-formed artifact that uses a construct outside its declared manifest is rejected at
verification** rather than failing at first execution — the same rule invariant 3 states for
structural checks, applied to the manifest boundary. This matters most where the manifest split is
a policy boundary: a composition that declines `broiler.javascript.dynamic` refuses `eval` at
verification with an invalid-artifact reason, which is **not** the same event as a composition that
admits the manifest and registers no artifact provider, where the refusal is a run-time
`ProviderNotRegistered` the guest may catch. Two different outcomes, two different catchabilities,
one situation a reader will experience as the same. JS-1 states the rule with format version 1, and
the verifier's rejection list carries it.

The allocation, fixed at JS-0 by
[JSD-0002](decisions/0002-feature-manifest-allocation.md) and extendable by a later milestone but
never silently widened:

| Manifest | Admits | Earliest milestone |
|---|---|---|
| `broiler.javascript.slice` | Numbers, arithmetic, comparison, local variables, structured control flow. No objects, no strings, no functions, no property access. **Deliberately not JavaScript anyone would ship** — its purpose is to close the whole contract loop against about two thousand readable lines. | JS-1 |
| `broiler.javascript.core` | The language surface: objects, prototypes, properties, closures, functions, classes, exceptions, iteration, destructuring, strict mode, and the core standard library. | JS-5 opens it; increments extend it |
| `broiler.javascript.modules` | Module records, live bindings, import and export forms, and top-level await, which IS declared: the surface was allocated "where declared" against a profile that had neither `async` functions nor a job queue, and the one that opened it has both *(corrected: JSC-134)*. | Opened by JSW-8 |
| `broiler.javascript.dynamic` | `eval`, the `Function` constructor, and dynamic `import()`, and with `Function` the three constructors reached off a generator, an async function and an async generator, which build from source by the same door *(corrected: [JSC-240](roadmap.corrections.md#jsc-240))*. Separate because a composition that registers no artifact provider must be able to decline exactly this and say so. | JS-8 |
| `broiler.javascript.regexp` | Regular expressions, over the from-scratch matcher. *(Since 2026-12-24 the matcher is `Broiler.Regex`, [JSC-333](roadmap.corrections.md#jsc-333).)* | JS-6, or excluded with a published failure |
| `broiler.javascript.binary` | `ArrayBuffer`, `DataView` and the typed array constructors. Separate because shared mutable memory addressed by index is a question a composition has to be able to answer on its own; `SharedArrayBuffer` and `Atomics` are **not** in it, because they are the multi-agent surface and need the agent model of [section 13](#13-realms-agents-and-the-host-boundary); they have an identity of their own below *(corrected: JSC-86, [JSC-251](roadmap.corrections.md#jsc-251))*. | Opened by JSW-2 |
| `broiler.javascript.intl` | Internationalization, ECMA-402. | Reopened 2026-10-03: [section 26](roadmap.delivery.md#26-the-road-to-a-full-featured-profile)'s phase F7 *(corrected: [JSC-251](roadmap.corrections.md#jsc-251))* |
| `broiler.javascript.temporal` | The temporal surface, ahead of the edition at a pinned revision of the proposal. | Reopened 2026-10-03: phase F8 |
| `broiler.javascript.shared` | `SharedArrayBuffer`, `Atomics` and the agents they are shared between. Never folded into `broiler.javascript.binary`, for that row's reason. | Proposed 2026-10-03: phase F6, minted by JSD-0028's successor. *Minted 2026-10-04 by proposed [JSD-0041](decisions/0041-shared-memory-in-one-agent.md), for `SharedArrayBuffer` and `Atomics` in one agent; a descriptor naming it without `broiler.javascript.binary` is refused ([JSC-266](roadmap.corrections.md#jsc-266)). The agents are the phase's next slice.* *Amended 2026-10-04: a second agent holds a block through the host doors proposed [JSD-0042](decisions/0042-a-second-agent.md) adds, and a realm that declined this identity adopts none ([JSC-267](roadmap.corrections.md#jsc-267)).* |
| `broiler.javascript.shadowrealm` | ShadowRealm, ahead of the edition, admitted only with `broiler.javascript.dynamic`. | Proposed 2026-10-03: phase F5, minted by the record admitting the proposal ([JSD-0030](decisions/0030-shadowrealm-support-boundary.md)). *Minted 2026-10-04 by proposed [JSD-0040](decisions/0040-admitting-shadowrealm.md): a descriptor naming it without `broiler.javascript.dynamic` is refused, and every door admitting every surface admits it ([JSC-265](roadmap.corrections.md#jsc-265)).* |

**A further identity exists beside that table**: `broiler.javascript.wide`, a surface wider than
the slice and narrower than `broiler.javascript.core`. The three rules above bind it like any
other, and the first of them — a manifest with no retained run of its own is not accepted — is
unmet for it *(corrected: JSC-70)*.

### Two kinds of identity, and how an artifact names the second

The table above was written as though every manifest were a manifest an artifact **names in its
header**, one per artifact. Three of its rows are not, and the difference is worth stating rather
than leaving for a reader to notice *(corrected: JSC-86)*.

**A manifest an artifact names is a whole surface**, and `broiler.javascript.slice` and
`broiler.javascript.wide` are that: an artifact declares one, the format version is defined against
it, and every construct in the artifact belongs to it.

**An OPTIONAL SURFACE is something an artifact declares BESIDE the manifest it names**, and
`broiler.javascript.binary`, `broiler.javascript.dynamic` and `broiler.javascript.modules` are that.
The artifact still names `broiler.javascript.wide`; a section of it lists the optional surfaces it
reaches; and the verifier refuses an artifact declaring one the composition did not admit — at
verification, with an invalid-artifact reason, which is the property this section already required
and which now has a mechanism.

**Why the second kind has to exist at all** is a fact about what the surfaces are made of. A
construct the front end refuses by name — a `class`, before JSW-6 admitted one — cannot reach an
artifact at all, so the artifact's own manifest carries it. A typed array constructor is a **global
name**, and a program that constructs one is, byte for byte, a program that reads a name. Nothing in
an artifact says which names matter unless the artifact says so. A `typeof` deliberately declares
nothing, so `typeof Uint8Array === "undefined"` — the shape a machine-generated program uses to find
out whether it may go on — stays a question this profile answers rather than an artifact it refuses.

**And the module surface is declared by a SECTION rather than by a global, which is a third shape
this paragraph did not have.** There is no name a program reads to reach a module graph and no
`typeof` that finds out whether it may: what the artifact carries is a Modules section, and carrying
one *is* reaching the surface. So the declaration is not a hint the artifact volunteers about names
it uses — a module artifact that omitted it would be refused either way — and what the declaration
buys is the same thing it buys for the other two: a composition that declines the identity refuses
the artifact **at verification**, by name, rather than by failing to answer a request later.

**A second question the module surface asks, which the other two do not**, is who resolves a
specifier. Admitting the surface says a graph may run; it does not say what `"./lib.mjs"` names, and
this profile deliberately cannot answer that — it reads no filesystem and knows no package layout.
The resolver is therefore a **host capability the composition registers**, and a composition that
admits the surface and registers none refuses a module artifact with `1619:ModuleResolverAbsent`, at
verification, before anything runs. Two questions, two refusals, and a retained corpus row for each.

**And a composition declines by building a descriptor**, not by setting a flag: it names the
optional surfaces it admits when it registers, and there is no other door.

### The edition, Annex B, and what the wide surface does not yet implement

**The wide surface is written against the pinned edition**, ES2026 as archived under
[`specification/`](specification/README.md), and from 2026-10-03 every member that edition defines
is either published by the realm or named below as not yet implemented, with the answer a program
meets and the phase that delivers it
*(corrected: [JSC-239](roadmap.corrections.md#jsc-239), [JSC-251](roadmap.corrections.md#jsc-251))*. Before that date `Error.isError`,
`WeakMap.prototype.getOrInsert` and `getOrInsertComputed`, `RegExp.prototype.unicodeSets` and the six
`Uint8Array` base64 and hex members were missing without a word, and `JSON.parse` called a reviver
with two arguments where the edition passes three.

**Annex B is admitted whole, in the script goal, and that is the rule.** A member or construct of
Annex B missing from this list is a defect against the rule rather than a choice:
- **B.1, the syntax**: legacy octal literals and escapes, and the HTML-like comments `<!--` and
  `-->`. The module goal declines the comments, as the language does, and reads them as operators.
- **B.2, the built-in properties**: `escape`, `unescape`, `substr`, the thirteen HTML methods of
  `String.prototype`, `trimLeft` and `trimRight` (the same function objects as `trimStart` and
  `trimEnd`), `Date.prototype.getYear`, `setYear` and `toGMTString` (the same function object as
  `toUTCString`), `RegExp.prototype.compile`, `__proto__`, and the four `__define…__` and
  `__lookup…__` methods.
- **B.3, the other features**: labelled function declarations, function declarations in blocks and
  in `if` clauses, a `var` redeclaring a catch parameter, the `for (var x = 1 in o)` initialiser,
  and a call as an assignment target in non-strict code, which runs the call and then throws a
  `ReferenceError`. `[[IsHTMLDDA]]` is host-defined, and only the conformance root supplies an
  object that has it.

**Not yet implemented, and reopened.** Until 2026-10-03 this table declined each surface below
by name. Each is now scheduled: the last column names the phase of
[section 26](roadmap.delivery.md#26-the-road-to-a-full-featured-profile) that delivers it
*(corrected: [JSC-251](roadmap.corrections.md#jsc-251))*. Until that phase lands, the middle
column is what a program meets, and it is as true as it was when the surface was declined:

| Surface | What a program meets today | Phase |
|---|---|---|
| Agents | `$262.agent`'s members throw, so a program cannot start a second agent and a shared buffer has one agent to share with. *(Amended 2026-10-04: `SharedArrayBuffer` and `Atomics` left this row; they are built behind `broiler.javascript.shared` under proposed [JSD-0041](decisions/0041-shared-memory-in-one-agent.md) ([JSC-266](roadmap.corrections.md#jsc-266)). Amended again the same day: a host may start agents and hand them a block, and the conformance runner does, under proposed [JSD-0042](decisions/0042-a-second-agent.md) ([JSC-267](roadmap.corrections.md#jsc-267)); the profile's own `$262.agent` still refuses, because the profile starts none.)* | F6 |
| `Intl` | The same block names it, and `typeof Intl` answers `"undefined"`; the locale-named methods answer as [JSD-0027](decisions/0027-intl-scope-and-data-strategy.md) records. *(Amended 2026-10-05: phase F7 landed - `Intl` is installed behind `broiler.javascript.intl` in `de` and `en`, and the row stays only as the record of what it said; [JSC-286](roadmap.corrections.md#jsc-286).)* | F7 |
| `Temporal` | The same block names it, and `typeof Temporal` answers `"undefined"`. *(Amended 2026-10-05: phase F8 landed - `Temporal` is installed behind `broiler.javascript.temporal` and its exit gate is met; [JSC-286](roadmap.corrections.md#jsc-286).)* | F8 |

*(Amended 2026-10-04: the realms row left this table. `$262.createRealm` builds a second realm under
proposed [JSD-0039](decisions/0039-a-second-realm-on-one-engine.md) ([JSC-264](roadmap.corrections.md#jsc-264)),
and `ShadowRealm` is built under proposed [JSD-0040](decisions/0040-admitting-shadowrealm.md) behind
`broiler.javascript.shadowrealm` ([JSC-265](roadmap.corrections.md#jsc-265)).)*
*(Amended 2026-10-04: the row for a function's source text left this table. Phase F3 put the
source in the artifact under proposed [JSD-0037](decisions/0037-the-source-text-section.md), and
`Function.prototype.toString` answers the text a function was defined from, comments included; a
built-in, a bound function and a host function keep the NativeFunction form
*(corrected: [JSC-259](roadmap.corrections.md#jsc-259))*.)*
*(Amended 2026-10-04: the row for `Error.prototype.stack` left this table too. Every error has an
own `stack` accessor, in V8's shape, under the proposed
[JSD-0038](decisions/0038-the-error-stack.md); it is still not a member of the edition
*(corrected: [JSC-261](roadmap.corrections.md#jsc-261))*.)*
*(Amended 2026-10-04: the row for the RegExp `v` flag left this table. Phase F2 gave the matcher
the flag's class syntax, set operations, string literals and the seven properties of strings, from
two emoji files archived under rule N22; `unicodeSets` answers `true` for a `v` pattern
*(corrected: [JSC-262](roadmap.corrections.md#jsc-262))*.)*
*(Amended 2026-10-04: the row for `FinalizationRegistry` cleanup left this table. A composition that
builds its descriptor with `DescriptorSweepingFinalization` - the CLI and the conformance runner do -
sweeps its registries at a host's `#drain-jobs` and `#step-jobs`, and their callbacks arrive as
ordinary jobs; every other composition keeps the inert registry
*(corrected: [JSC-263](roadmap.corrections.md#jsc-263))*.)*

**Nothing ahead of the edition is admitted except what a decision record names**: the `using`
declaration and its disposal surface, under proposed JSD-0034. `FinalizationRegistry.prototype.cleanupSome`,
a proposal's member that the realm carried inert, was removed on 2026-10-03.

### Where the language is deliberately underspecified, and why a manifest has to say so

A retained corpus compares an observed answer against a recorded one, byte for byte, across three
publish modes. **A component whose whole method is recorded expected answers cannot hold a corpus
whose expected answers legitimately vary**, so every surface the specification leaves
implementation-defined, implementation-approximated, or host-defined has to be named and placed
before a corpus entry is written over it — not discovered when one publish mode disagrees with
another.

The named surfaces are not exotic and the list is short enough to write: property enumeration order
where the specification does not fix it; the contents and format of stack traces and error
messages; number-to-string and string-to-number precision at the edges the specification leaves to
the implementation; locale-, calendar-, and time-zone-sensitive behaviour; and anything the host
supplies rather than the language. Each is either **fixed by this profile and recorded as fixed**,
so a corpus entry may pin it, or **declared varying and excluded from the corpus by name**, so no
entry pins it by accident. The internationalization and temporal surfaces are already deferred to
their own manifests for a related reason; what this rule adds is that the approximated surfaces
*inside* `broiler.javascript.core` get the same treatment.

**Every manifest publishes its own entry in that list, and a manifest that reaches only two of the
surfaces publishes two rows.** `broiler.javascript.slice` reaches exactly two: error-message text,
**declared varying** so that a corpus entry pins the error kind and never the string, and
number-to-string at the edges, **fixed** by a rendering this profile owns for its own evidence and
which no caller may present as what a JavaScript program would print. Property enumeration order,
locale-sensitive behaviour, and anything the host supplies are unreachable from a surface with no
objects, no locales and no capabilities, and the manifest that first reaches each publishes its row
*(corrected: JSC-22)*. **A determinism claim broader than the list is an untruthful support claim**,
and a corpus entry over an unlisted varying surface is a test that will eventually fail for a
reason that is not a defect.

---

## 7. The bytecode format and the verifier

### The format

**Two format versions exist.** Version 1 was defined with the first manifest; version 2 keeps its
framing and its magic, admits the interned-name tag and the exception regions version 1 reserved
and framed, and adds what a value and object model needs *(corrected: JSC-71)*. Neither is
enumerated as a whole-language opcode set in advance, because an opcode set designed before the
value model is a set that will be redesigned after it.

What the format carries from the first version, because retrofitting any of it is expensive:

- magic, format version, and the feature-manifest identity the artifact was produced for;
- length-framed sections with a declared count, read through the core's bounded reader;
- a constant pool with tagged entries, carrying an **interned-name tag reserved from version 1 and
  admitted by no manifest yet** — so that when a manifest with property access arrives, a name is
  interned once per program rather than at each use, and no artifact has ever carried the tag
  silently in the meantime;
- a code section with fixed instruction boundaries;
- **a section of named program entries and their code offsets**, which is what makes an invocation
  carrying one UTF-8 name resolvable at all — see
  [section 10](#10-execution-mapping-javascript-onto-the-core-lifecycle) *(corrected: JSC-26)*;
- exception regions with explicit nesting and `finally` continuation targets, and suspension and
  resume targets — **both framed and parsed from version 1, both admitted by no manifest yet, and a
  non-zero count of either refused with its own diagnostic**. They are in the same state and for
  the same reason: adding a section or a control-flow target kind to a frozen format is a
  format-version break, so a format that merely lacked them would need one to gain them;
- a canonical position table mapping bytecode offsets to source positions, independent of any
  later peephole or specialization, so a stack trace and a breakpoint name a stable thing; and
- declared maxima for operand stack, locals, frames, and constants — **declared for checking,
  never used to size an allocation before the bound comparison**.

**The ceilings a source program can meet, stated (2026-09-29)** *(corrected:
[JSC-233](roadmap.corrections.md#jsc-233))*. Three of this format's limits are met by what a
program says, not by what an artifact is, and each is a declared property of the format. None is a
statement about the language.
- **A function declares at most 255 parameters before its first default or rest parameter**, the
  arity a function row carries and, for a simple list, the count the frame copies a call's arguments
  into. Past it the source is refused at compile time with `2301`, naming the ceiling, at the
  function. *(Corrected 2026-10-03, [JSC-240](roadmap.corrections.md#jsc-240). This bullet read "A
  call or a construction passes at most 255 arguments written out, the width of the instruction's
  count operand. Past it the source is refused at compile time with `2104`, naming the ceiling, at
  the call." That ceiling is raised: past 255 the arguments travel in one Array, through the
  instructions a spread call uses, and a tagged template's strings object is built from Arrays the
  same way. `2104` named the manifest, which admits a call of any length. The parameter ceiling was
  not on the list at all: a longer list was lowered, and the verifier refused the artifact this host
  had produced.)*
- **An artifact holds at most 65,535 distinct constants**, numbers, strings, BigInts and interned
  names together, the width of a constant index. A program needing more is refused once with
  `2302`, naming the ceiling, at the construct being compiled when it was met.
- **A unit or a module declares at most 60,000 bindings.** Past it the source is refused with
  `2301`, at the unit.

The parity roadmap named a third ceiling: top-level `await` refused inside a template substitution.
It was not one. It was a parser defect, and the construct now runs.

The format is internal and versioned during development. Compatibility is promised only when a
persisted-artifact version is explicitly accepted, which
[section 16](#16-persistence-and-the-code-cache) gates and no milestone here grants.

### The verifier

The verifier is a trust boundary even when a local tool produced the bytes, and it is the only
one: there is exactly one verifier in this component, reached only through the core's
verification entry point.

It rejects, before execution, at least the following. **Two outcome categories appear in this list
and the split is the core's ruling, not this profile's preference**: a malformed or ill-typed
artifact is `InvalidArtifact` carrying this profile's diagnostic code and a position, while a breach
of an effective ceiling that names a budget dimension is `ResourceExhaustion` naming that dimension
and its scope. Conflating them tells a caller its program is malformed when the truth is that this
host declined to spend the memory, and — because every entry in the retained corpus pins its
observed triple — a miscategorised entry does not fail later, it passes and records the wrong
answer. Each bullet below states which category it produces.

- **`InvalidArtifact`** — a profile ID, format version, or feature manifest this descriptor does not
  accept, each with its own distinct reason, and the unsupported-profile case answered **without
  examining a payload byte**;
- **`InvalidArtifact`** — malformed framing, truncation, and invalid variable-length encodings,
  mapped from the core's bounded-read statuses onto this profile's diagnostic codes;
- **`InvalidArtifact`** — opcode and operand kinds, constant, local, and function indexes, and
  instruction boundaries;
- **`InvalidArtifact`** — control-flow validity over reachable and unreachable code, with consistent
  stack and value states at every join;
- **`InvalidArtifact`** — exception-region nesting, `finally` continuation targets, and suspension
  and resume targets;
- **`InvalidArtifact`** — every static semantic the manifest requires, and any construct outside
  the declared manifest — see [section 9](#9-the-semantic-front-end-and-lowering), which makes
  early errors a verification stage rather than a parser side effect;
- **`ResourceExhaustion`** — **seven dimensions from three sources, and the verifier names every
  one of them** *(corrected: JSC-35, JSC-39, JSC-41)*: structural depth, section count and declared
  counts, against the effective ceilings the core materialized before the first byte was read and
  answered through the bounded reader's own statuses; allocated bytes and verifier work, refused by
  the bounded allocator and by the work charge the verifier makes over the code it links; the wall
  clock, which the verifier's poll names when it stops for a budget rather than for a token; and
  artifact bytes, which **the core answers before this verifier is entered** — it compares the
  payload length against the same effective vector the reader would be handed, so the verifier's
  own two artifact-bytes arms are defensive and no host ceiling reaches them. Each names one
  dimension and one scope, and none of them is an invalid-artifact answer: the artifact is well
  formed and this image declined to admit it. **Each of the seven gets a corpus entry of its own,
  and the reason is that nothing else would bind them**: an exhaustion answer carries no profile
  diagnostic code, so the registry's both-directions binding — which is what holds every
  invalid-artifact arm to a named case — does not reach this bullet at all, and it reaches the
  allocator's arm and the poll's arm no more than the reader's. Each entry records the **pair** the
  answer named rather than the dimension alone, because the scope is not a constant across the
  seven: a reader ceiling is compared inside the verification and answers at the artifact scope,
  while an allowance is charged through the meter, which reports the level that actually refused. A
  dimension named here and reached by no entry is an arm whose category is asserted by prose, in
  exactly the place [section 21](roadmap.gates.md#21-test-and-evidence-matrix) names *a ceiling
  breach recorded as an invalid artifact* as a release blocker. Where a dimension is unreachable at
  the current manifest, the entry is owed by the milestone that makes it reachable and the bundle
  says which;
- **`InvalidArtifact`** — any host assumption the artifact declares, checked against the
  capabilities the verification context reports as registered. An artifact that names an import the
  composition does not carry is refused at verification rather than at first call, and a
  verification whose context reports no capability at all still answers, deterministically, rather
  than throwing. **The two host checks answer different questions and both are needed**: this one
  says *this image can never run this artifact*, while a binding failure at runtime creation says
  *this runtime does not have it right now*. **This check arrives with the format version that adds
  a section an artifact can declare an import in**, which version 1 does not have, and the manifest
  that first imports anything is JS-6's; and
- **`InvalidArtifact`** — position and debug metadata that refers only to valid canonical bytecode
  positions.

**Positions travel in the core's own position record**, which carries a section index, a byte
offset, and two profile-owned coordinates whose meaning the core does not interpret. This profile
states which of the four fields it populates, what it puts in the two coordinates, and what a
section index of `-1` means for it — because two profiles designing two position encodings against
one shared record, neither naming it, is how two incompatible conventions get built against one
struct. **The statement is a pair of factories and a rule, not a paragraph**: a position record is
constructed in one file of the profile assembly and nowhere else, so a second convention cannot be
written at a third call site.
[JSD-0009](decisions/0009-the-diagnostic-registry-and-the-position-encoding.md) records the
encoding, and named corpus entries pin it, each failing differently if it moves
*(corrected: JSC-08)*.

Three disciplines make that list provable rather than aspirational. **They are not in the same
state and the difference matters when reading a bundle**: the corpus and the ordering assertions
cover everything the format currently has, while the fuzzing covers the two surfaces that exist out
of the four it names.

1. **A retained malformed corpus.** Every entry carries its bytes, its hash, and its expected
   outcome, reason, and diagnostic code, and every entry is replayed under JIT, trimmed, and
   Native AOT with the three tables compared byte for byte. The corpus grows at every milestone
   that grows the format, and it contains **control entries that verify successfully** — a
   corpus in which nothing passes is a corpus that would not notice a verifier that rejects
   everything.
2. **Guided fuzzing over four surfaces**, not one: the verifier, the source tokenizer
   and parser, the regular-expression matcher over both pattern and subject, and the executor
   over verified-but-adversarial artifacts. **Two of the four arrive with the milestones that
   build them** — the tokenizer and parser at JS-3b, the matcher at JS-6 — and until they exist a
   session may not be read as covering them, which is a clause of JS-9's gate rather than a
   caveat. **A session takes feedback from what a mutant reached**: a mutant whose published
   answer no seed artifact produces is kept as a further seed, so the seed set grows with the
   surface rather than staying the retained corpus, and a session that draws every mutant from a
   fixed set is seeded mutation and says so in those words. **The signal is the answer this
   profile publishes — the diagnostic code of a refusal, the dimension of an exhaustion, the step
   or fault of a mutant that ran — and it is not edge coverage** *(corrected: JSC-42)*: two paths
   to one answer are one signal, and instrumenting for anything finer would put a coverage host in
   a published closure or change the assembly under test, which
   [JSD-0013](decisions/0013-the-fuzz-sessions-coverage-signal.md) records and refuses. Every
   session retains its seed, its iteration budget, and every minimized
   counterexample. **A counterexample is closed by a named regression, never by an allow-list
   entry.**
3. **Ordering assertions.** The effective ceilings are materialized before the first byte is
   read; a refusal happens before the allocation it would have authorised; a declared count is
   compared against its bound before it sizes anything. **All three** are asserted mechanically
   for **every** corpus entry including every failing one, because the ordering is the property and
   the answer alone does not show it — and a bundle that observes one of the three has not
   demonstrated the discipline *(corrected: JSC-09)*.

---

## 8. The value, frame, and call model

**This decision is taken before the standard library is copied, and it is a gate on entry to
JS-4 rather than that milestone's first task.** The seed's library is typed against the seed's
value base type. This profile replaces that representation, so JS-6 is a rewrite — and it was
re-scoped **before it started, not during it**, which is the whole reason the decision sits on the
entry to JS-4 instead of inside it.

**The gate is taken and [JSD-0011](decisions/0011-the-value-frame-and-call-abi.md) is the
authority for every row of it.** The rows below are the questions this section asks; the record
holds the answers, what each buys, what each costs, and what would falsify it, and where the two
ever differ the record wins. The answer to the row that gates the others is **replace** — this
profile keeps its own tagged struct and does not adopt the seed's boxed hierarchy — and the
consequence is that **JS-6 is a rewrite rather than a copy** *(corrected: JSC-10)*.

**A taken entry gate is not a started milestone.** What the record fixes is an ABI; the object
model, property storage, string, frame object and executor changes it describes are JS-4's to
build, and JS-4 waits on JS-2. The fixtures and probes the rows below require belong to **JS-4's
exit gate rather than this entry gate**, because seven of the eight rows have nothing to exercise
until JS-4 and JS-5 exist — a distinction worth keeping, since a gate that demanded them here
would be a gate no decision could ever pass.

What the decision states, in both directions — what it buys and what it costs:

| Row | What is decided and recorded |
|---|---|
| Representation | How a Number and a managed reference are held. Neither of the two the seed offers: not its boxed hierarchy, and not its unused eight-byte tagged struct, but **a tagged struct of this profile's own with an explicit kind, a `double` payload and a managed-reference payload** — wider than either, and chosen because a moving collector may not have a reference hidden inside a payload word. The compact packings are registered as candidates with a named gate, because **a representation is not accepted because it looks compact** *(corrected: JSC-27)*. |
| Rooting and lifetime | GC rooting for operand slots, locals, environments, arguments, and constants, and who owns each. |
| Call and construct | Calling convention for call, construct, host call, and return, including how `this`, `new.target`, and the arguments object are carried. |
| Frames | Frame ownership, the cost of one interpreter frame, and how that cost fixes the `CallDepth` default (below). An interpreter frame is a **heap object owned by the operation** and the dispatch loop is one CLR frame regardless of guest depth, so guest recursion grows a list rather than the CLR stack — which is what makes the bound below a counted number rather than a stack probe. |
| Completion | Completion records and handler state for `return`, `break`, `continue`, and `throw`, explicit rather than emergent from the dispatch loop. |
| Suspension | How a frame and its handler state are captured on the heap and reconstituted — designed here, implemented at JS-7, because a frame model that cannot be captured cannot be retrofitted. |
| Safepoints | Stable source, exception, suspension, and diagnostic safepoints, canonical against bytecode positions rather than against any later specialization. |
| Metering | Where every `Poll()` and every charge sits in the loop, and against which dimension. A representation decision that makes charging awkward is a decision with a hidden cost. |

Each row carries correctness fixtures and Native AOT representation probes retained beside it
**before JS-4 closes**, and no representation is accepted on a JIT measurement alone.

### `CallDepth` is measured, not chosen

A recursing program must be refused as `ResourceExhaustion` naming `CallDepth`, on every RID a
milestone claims, under Native AOT — **rather than terminating the process**. A stack overflow is
not translatable into a result, so claiming to handle deep recursion without a measured bound would
be an untruthful capability claim. The bound is a **counted number compared against a limit** and
not a stack probe, which is what makes it promisable under Native AOT at all; the wide surface's
interpreter recurses on the CLR stack and runs a guest invocation on a thread whose stack this
profile declares, which is what a counted bound over CLR frames needs in order to mean the same
thing on every host *(corrected: JSC-79)*. The default is still measured rather than chosen: it is
derived from a retained, reproducible measurement of the per-frame cost on each claimed RID, and a
recursion case proves the refusal on each.

The same discipline fixes `MaxUnchargedWork`, `ChargingGranularity`, and `CancellationPollBound`:
each is a number chosen from a measurement and recorded with it, not a round figure.

**Two of the five rows that discipline covers are settled and three are not**
*(corrected: JSC-72)*. `CancellationPollBound` and `MaxUnchargedWork` are measured by construction
rather than by benchmark: the verifier reads every bulk run in windows no larger than the bound it
declares, so the declaration and the behaviour are two statements of one fact. `CallDepth`'s
default and maximum and `ChargingGranularity` still wait on theirs.

### Proportional charging

This is the core's obligation **CO-1** in ADR 0007, cited rather than re-derived: the rule that
work be charged as a monotone non-decreasing function of the input, at least the ceiling of that
function over the declared granularity, in the profile's own work units and never in measured time,
is the core's and not this profile's invention. What this profile owns is the family list, the
functions, and the fixtures.

For every named operation family whose cost grows with its input — string concatenation and
comparison, array copy and sort, property enumeration, regular-expression matching, numeric
conversion of large values, structured cloning — this profile declares a monotone
non-decreasing charging function and a granularity, and charges at least the ceiling of that
function over the granularity. Each family gets a retained fixture with an unsimplified control.
**An operation family without a proportionality fixture does not ship in the increment.**

---

## 9. The semantic front end and lowering

### Static semantics are one verification stage

In the seed, early-error responsibility is split across four places in two assemblies, the parser
deliberately tracks no strict mode, and two checks re-tokenize raw source text because the syntax
tree keeps only a token span. That split is workable when the consumer is a compiler; it is not
workable when the consumer is a verifier that must answer totally, in one pass, with one
diagnostic per rejection.

So: **consolidate every early error the manifest requires into one validation stage over the
tree**, carry on the tree the facts the re-scans recover, and delete the re-scans. Each artifact
is tokenized at most once during compilation, asserted by a case, and the verifier
tokenizes nothing at all *(corrected: JSC-46)*.

**Where strict mode lives is decided**, at JS-3b and in
[JSD-0014](decisions/0014-the-source-front-end-and-the-verification-boundary.md): the
tokenizer **recognises** and the validator **rules**. The tokenizer records that a numeric
literal had a legacy-octal shape and that a string literal had this exact raw text, and asks
about neither, because whether either is allowed depends on a directive prologue it has not
reached and on a goal symbol it is not told. That split is what deletes both re-scans rather
than reimplementing them, and it is why the ruling could not live in the parser: a parser
that ruled would need the goal and a finished prologue before tokenizing the rest, which is
the ambient parse state this section removes two subsections below.

### Where the verification boundary falls

The sentence above says "one verification stage", and the core's verification entry point takes a
descriptor, a payload span, a context and a token — **bytes, not a tree**. The lowering that
produces the tree is a sibling assembly a composition may omit entirely, and this component is to
fuzz it as a surface distinct from the verifier. **It exists since JS-3b and no session reaches it
yet**, which is a gap the ledger's JS-9 row carries rather than a sentence this plan may leave
ambiguous. So the two stages do not straddle
one call, and three consequences follow. **One was settled at JS-3a and the other two at
JS-3b**, in [JSD-0014](decisions/0014-the-source-front-end-and-the-verification-boundary.md); the
paragraphs below carried each as open until the front end existed to settle it against:

- **Settled: a diagnostic code belongs to one of two transports, and the registry says which.**
  Source with an early error never becomes an artifact, so its diagnostic never occupies the core's
  profile diagnostic code, never carries a byte offset within an artifact, and never crosses a core
  result envelope at all. The published registry therefore carries a `half` column: `core-result`,
  or the embedder's own seam. **JS-3a records which half each code belongs to.** The seam
  half was declared and empty at revision 1, because the front end that would mint it was
  JS-3b's *(corrected: JSC-28)*; **JS-3b wrote that front end and revision 2 is the half** —
  twenty-two rows, each carrying `-` where a core-result row carries a `VmReason`, each
  naming one of the four front-end stages, and each reached by a named entry of a retained
  **source** corpus rather than of the artifact one *(corrected: JSC-44)*.
- **Settled: the verifier re-derives no early error, because there are no bytes to derive
  one from.** Source carrying an early error never becomes an artifact — it is refused at
  the seam, with a code from the registry's `embedder-seam` half — so the two stages check
  disjoint things: the front end checks what a program can be wrong about, and the verifier
  checks what bytes can be wrong about, over every artifact whatever produced it. The
  alternative would have been two implementations of one ruling, and the second is the one
  nobody reads.
  [JSD-0014](decisions/0014-the-source-front-end-and-the-verification-boundary.md) records it.
- **Settled: it gets the framing answer, and not as a tie-break.** Static semantics is a
  property of a **tree**, and a doubly-bad artifact has none: its bytes were never source.
  The phases cannot fuse — two assemblies that do not reference each other, two input types,
  and an execution-only composition that publishes and runs with a verifier and no front end
  at all — so the answer is a property of what each stage's subject is rather than of which
  runs first.

JS-3b records the boundary and the doubly-bad artifact's answer in
[JSD-0014](decisions/0014-the-source-front-end-and-the-verification-boundary.md), with a
named case that **fails when the phases are fused**: an early error never produces bytes, and
a fused design — lowering the bad program and letting the verifier catch it — makes that case
fail. No gate may require an early error to map onto a *core invalid-artifact* reason — that
qualifier is what an embedder-seam code will never carry. What a gate can require of every
code is the mapping onto **one core reason**, which is what the registry binds and what every
core-result row carries; a seam row carries `-`, because a rejection of source reaches no
core result for a reason to travel in *(corrected: JSC-44)*.

The static-semantic vocabulary the copied analysis already speaks is kept verbatim, because
renaming it would be renaming the specification: `VarDeclaredNames`, `LexicallyDeclaredNames`,
`BoundNames`, `ImportedBoundNames`, `HoistingScope`, `FormalParameters`, `ArrowParameters`,
`IdentifierReference`, `BindingIdentifier`, `ModuleItem`, and the global- and
function-declaration-instantiation operations. The invariant the binding algorithm enforces is
carried in its own words — *`VarDeclaredNames` and `LexicallyDeclaredNames` must not intersect
at any single scope* — rather than paraphrased into something weaker. Annex B clauses keep
their clause numbers.

The free-name analysis keeps its stated soundness contract verbatim, because it is the sentence
that makes the analysis reviewable: **over-approximation is safe and under-approximation is a
miscompile.** Its escape hatch is justified by naming the three constructs together — a direct
`eval`, a `with`, and a `debugger` can each reach a binding that is never mentioned at all —
and not by naming one of them.

### Parse options are explicit, and this is not optional

The seed's parser reads its two most consequential grammar switches — module-versus-script goal
and top-level-await permission — out of ambient async-local state in a different assembly. That
is unusable here for three separate reasons: it is a hidden dependency across an assembly
boundary the fork removes, it makes two concurrent parses with different goals mutually
corrupting, and ambient per-thread state in a profile is exactly the shape the core's lifecycle
rules exist to keep out.

The replacement is an explicit options value passed in. The gate is a test in which two parses
with different goals run concurrently in one process, each producing the goal-appropriate result,
and which **fails when the options are replaced by a shared static**.

### Deep nesting must not terminate the process

The parser, the validator, and the lowering each recurse over program structure, and `CallDepth`
does not reach any of them — it bounds guest frames, not compile-time recursion. The seed
mitigates this with stack segmentation and by running whole compilations on an oversized thread.
This component decided, at JS-3b rather than at JS-2 — the decision needed a front end and
not an ingest — in favour of an **explicit compile-time depth bound** carried in the parse
options, defaulting to 64, refusing with `NestingTooDeep`. The worklist rewrite was refused
for three reasons: the three recursions are over three shapes, so a rewrite is three
rewrites; a worklist that *survives* arbitrarily deep input answers a case this clause wants
**refused**; and a bound is a number a reader can see, where a worklist's real limit is
whatever the machine had. The cost is a conformance exclusion — a program nested deeper is
refused here and accepted everywhere else — and
[JSD-0014](decisions/0014-the-source-front-end-and-the-verification-boundary.md) records it
as one. **A process termination on a nesting case blocks the milestone.**

### Deterministic lowering, and one lowering

The same source, lowering version, and format version produce a byte-identical artifact. No
consumer requires this on day one — a host's cache keys on source and versions rather than on
output bytes — but retrofitting determinism means auditing every iteration order, timestamp,
and identity-derived value in a finished compiler. It is preserved, not engineered for.

Where a composition compiles at run time and a later one compiles ahead of time, both use this
lowering assembly. The composition decides which is present; the code is not written twice.

### What the front end is not

The compiler plug-in interface in the seed returns the seed's expression-tree type, which means a
bytecode back end physically cannot implement it. It is not copied. This profile's front-end
contract returns a validated tree or a back-end-neutral intermediate form, and the lowering
consumes that *(corrected: JSC-227)*.

**And for `broiler.javascript.slice` the front end is not ingested at all — it is written
here** *(corrected: JSC-43)*. Everything above describes adapting the seed's four
early-error places into one, which was JS-2's ingest until the copy was withdrawn; the slice
surface is small enough that its tokenizer, parser, one validation stage and source
lowering were written from the grammar instead, needing neither of JS-2's blockers. That is
the [JSC-15](roadmap.corrections.md#jsc-15) split applied a second time, and it is what let
the five decisions above be taken against something that runs rather than against a plan.
**The general front end is the shared frontend's, and waits for it**: the shared JavaScript
libraries programme's milestone SJL-13, with which JS-2 closes *(corrected: JSC-295)*.

The module host projects are excluded by name: they are host integration doing filesystem and
package resolution against the seed's object model, and they contain no parser or semantic work.
Module *syntax* lowering lives in the front end and is copied.

---

## 10. Execution: mapping JavaScript onto the core lifecycle

The core's lifecycle is fixed and this profile refines observable behaviour inside it. The
mapping:

| Core stage | What this profile does |
|---|---|
| Catalog build | Supplies one descriptor through one static accessor. No aggregate listing type exists anywhere in the graph. |
| Runtime creation | The composition supplies ceilings, capabilities, guest-load bounds, and the external-suspension mode. The executor factory creates one executor per runtime from the execution environment. |
| Verification | Decodes and validates into an immutable `IVmVerifiedState` — the program, its constants, its position tables, and the ceilings computed for it. Owns or fully decodes its input: later mutation, disposal, or concurrent overwrite of the caller's buffer changes nothing. |
| Instantiation | Creates a realm and its mutable state behind `IVmInstanceState`. Returns `Instantiated`, `Faulted`, or — for a module graph with top-level await, and only where declared — `Suspended`. |
| Invocation | Runs to `Completed` with a typed payload, `Faulted` with a typed language fault, or `Suspended` with a continuation and a projection. |
| Resume | Re-enters a captured continuation. Single-use: a second resume, a resume after cancellation or disposal, and a resume presented to a runtime that does not own the continuation each answer with the named invalid-state reason. |
| Unwind | Terminal. Runs `finally` blocks and releases resources under the tighter of the abandon budget and the unwind budget, and **runs no guest code able to request a load or to suspend**. |
| Disposal | Drains an in-flight step before releasing the artifact lease under it. This profile's obligation is that a step is interruptible often enough for the drain to succeed, which is what the cancellation poll bound is for. |

Two consequences of the core's result vocabulary that this profile must live inside:

**A language throw is not a core category.** A JavaScript exception is a typed payload behind
`ProfileFault`. The core's categories describe what happened to the *operation*, not what the
program computed, and this profile adds no case to them.

**A host exception is a host failure, unless it is cancellation or exhaustion.** The core's
translation precedence applies, and it is **ADR 0011**'s rules X1/X2/X3 — ordered and exhaustive,
evaluated in order, stopped at the first match. Cited by that identifier rather than restated,
because the core has already recorded that two profile roadmaps restating this rule from the
implementation instead of citing the record is a discoverability defect. The rule: a cancellation
exception carrying the operation's own token is
cancellation; an exhausted meter at the moment of the catch is resource exhaustion; anything else
is a host failure naming the capability. `finally` blocks run in every one of those cases, and
the handler matrix is tested in both directions across the boundary.

### The entry-point problem, stated rather than deferred

An invocation request carries one UTF-8 entry-point name and nothing else. There is no argument
channel and no return channel except a typed payload.

For a browser this is less of a problem than it first looks, because the caller-driven path
compiles a *program*, not a function call: the host lowers the script it fetched, verifies it,
instantiates it into a realm, and invokes it. Arguments, where they exist, are encoded by the
lowering into the artifact the host asked for.

**The answer this profile takes is that an artifact declares named program entries and an
invocation names one.** The name is resolved against the artifact's own table; a name nothing is
bound to is a **ReferenceError** carried as this profile's typed fault, because resolving a name
and finding nothing is what that error is in the language. The conventional name is `main` and
nothing in the format privileges it *(corrected: JSC-11)*.

For a host that wants to call `f(1, 2)` on an already-instantiated realm, that leaves a real gap,
and the cost is recorded rather than hidden: such a host must lower a new program and verify it.
Two further answers exist and neither is taken. Lowering a one-line calling program and verifying
it as a guest-initiated load is correct, costs a verification, and needs the mediator, so it is
JS-8's. Encoding the call into the entry-point text is **rejected**: it works, it is ugly, and it
makes the entry-point name a parsed surface with its own grammar, escaping, and early errors — a
second format inside a string, in the one place the contract deliberately carries bytes it does not
interpret. [Section 18](#18-amendments-this-profile-expects-to-ask-of-the-core) carries the
amendment that would remove the cost, filed and held rather than scheduled.

---

## 11. Guest-initiated loads: `eval`, the `Function` constructor, dynamic `import()`, modules

This is the section where the core contract and JavaScript semantics meet most sharply, so it
states the reading it depends on explicitly.

**The mediator returns a verified handle, and nothing else.** At core contract version 1, a
profile that requests a load during execution receives a `VmVerifiedArtifact`. The core gives it
no way to instantiate that handle as a nested core operation.

**That is not a gap for `eval`; it is the right shape.** `eval` does not create a realm. It runs
in the *caller's* realm and lexical environment, and a nested instantiation would be
semantically wrong. What this profile needs is the verified program, which the handle carries as
its own `IVmVerifiedState` — this profile's object, retrievable from the handle, executable
inside the frame that asked for it. So the path is: guest asks → mediator bounds and charges
→ provider answers with bytes → core verifies through this profile's own verifier → this
profile pulls its verified state and executes it in the requesting frame.

Consequences that follow, and that JS-8's gate pins:

- **Every dynamic byte source is the mediator.** An architecture rule asserts the profile
  assembly reaches no filesystem, socket, embedded resource, byte-returning host object, or
  in-process lowering shortcut. `eval`, the `Function` constructor, and dynamic `import()` funnel
  through one adapter and there is no second route. The seed already funnels its two dynamic
  entry points through a single runtime-owned indirection, which is the shape this adapter takes.
- **A composition that registers no provider is a content policy.** Every request is refused
  deterministically with `ProviderNotRegistered`, *before the request payload is inspected*, and
  the refusal becomes a JavaScript error the guest may catch. So a refusal counter must be
  non-zero on an operation that completed `Normal` — a test asserts exactly that, because
  otherwise a policy refusal leaves no evidence.
- **Admission is ordered and the order is asserted step by step.** Depth, then fan-out, then
  already-exhausted allowances — all before the provider is called. Then one host-call unit and
  the elapsed wall clock. Then the returned length against the nested-bytes bound, with an
  over-bound artifact **dropped unverified**.
- **Nested failures are converted, and the conversion is a table.** A nested invalid-artifact or
  unsupported-profile result surfaced unconverted is reported as `NestedFailureNotConverted`. A
  nested resource exhaustion or cancellation is **not catchable from guest code**: it unwinds
  with bounded unwinding that runs no further guest code able to request a load, which is what
  keeps a budget a budget.
- **The mediator is scoped to its invocation.** Retaining and using it later returns
  `MediatorOutOfScope`. A module map that caches handles is fine; a module map that caches the
  mediator is not.
- **A nested handle is runtime-scoped and never shareable.** It is refused in a second runtime
  *before* identity comparison, and no member of this profile hands one to the host.
- **The malformed corpus is replayed through the nested path** as well as the caller-driven one,
  because a verifier reached from a different call site is still the verifier and must answer the
  same way.

### Direct `eval` detection

The seed detects direct `eval` textually: the callee identifier is matched against the literal
name at several call sites, plus a substring scan of class-element source text. That is an
approximation, and the specification's rule is a binding resolution, not a spelling.

This roadmap does not paper over it. JS-8 either replaces the heuristic with a decision the front
end records during binding analysis, or **declares it an intentional documented approximation
with its deviation stated in the support table.** What it may not do is inherit the heuristic
silently, because a wrong direct-`eval` decision is a scope bug that presents as a correct
program.

---

## 12. Suspension: generators, async functions, and top-level await

Three pause kinds exist and they are not interchangeable:

| Pause | Origin | Declared by |
|---|---|---|
| A generator `yield` or an `await` inside an async function | Guest | Nothing extra; guest suspension is ordinary |
| Instantiation parked on top-level await | Instantiation | The descriptor's asynchronous-instantiation declaration. Core contract version 1 **admits** it, gated on that declaration; an undeclared park is `InvalidState` / `UndeclaredAsynchronousInstantiation` and is not resumable |
| A host or diagnostic client pausing execution | External | A double gate: the descriptor declares it **and** the runtime enables it. Neither alone suffices, and the two failure modes are distinguishable |

**What JSW-8 built is the first row and not the second, and the distinction is worth stating.** A
module graph is evaluated inside an **invocation** — the composition asks for one entry point,
`#module`, and the graph runs there — rather than at instantiation. So a top-level `await` is an
ordinary guest suspension: the module body carries the async flag, the graph is walked once into an
evaluation order, and a body that suspends registers a continuation that resumes the order where it
stopped when its promise settles. Nothing parks instantiation, no descriptor declares asynchronous
instantiation, and no core suspension is created. The second row is still the design for a host that
wants the graph settled before it holds an instance; it is not what a caller gets today, and a
reader who assumed otherwise would be looking for a `Suspended` that never arrives.

**Continuations are captured by unwinding, not by rewriting.** The seed reaches an IL emitter for
its generator implementation through a narrow edge; that route does not exist here. The executor
captures its own frame and handler state onto the heap and reconstitutes it, which is why section
8 designs the frame model for capture before
[section 12](#12-suspension-generators-async-functions-and-top-level-await) needs it.

**A pause holds no thread.** The gate is a test that resumes on a *different thread* than the one
that suspended. Nothing in this profile's public surface returns a task, a value task, or a
custom awaitable; no product type implements a completion-notification interface; and no product
assembly references a timer, a delay, or a thread-abort API. Each of those is asserted by its own
metadata scan with its own witness, because "we do not block a thread" is a claim that decays
silently.

**Budgets across a pause are frozen, not stopped.** Fuel, allocated bytes, host calls, and the
nested-load counters hold their values; the wall clock pauses; live bytes and live runtimes keep
being metered. A budget snapshot across a suspension asserts exactly that.

**A suspended operation must be disposable without ever being resumed.** It is cancelled and
disposed on the disposing thread, no instance is published, the terminal unwind runs under the
tighter of the two budgets, and the release order is observed. The residency and live-suspension
bounds each get a named case: expiry lands as `Cancellation` / `SuspendedResidencyExpired`, the
limit as `InvalidState` / `SuspendedOperationLimitReached`.

**The job queue belongs to the host.** Promise reactions, microtasks, and the event loop are the
embedder's; this profile exposes the queue's contents and drains what the host tells it to drain.
Which pauses route through core suspension and which are represented as this profile's own job
records is a decision JS-7 takes and records **with the live-suspension count a representative
workload produces**, because routing every microtask through a core suspension would make the
suspended-operation limit the thing that governs a page.

---

## 13. Realms, agents, and the host boundary

**A realm is this profile's object, not the core's.** One instance may hold several realms; the
core sees one instance state. Cross-realm identity, the well-known intrinsics per realm, and the
membrane between them are this profile's semantics.

**Today one realm is built per engine, and no second agent runs; both are scheduled.** A second
realm on one engine, and with it `$262.createRealm` and ShadowRealm, is
[section 26](roadmap.delivery.md#26-the-road-to-a-full-featured-profile)'s phase F5. Agents, and
`SharedArrayBuffer` and `Atomics` over them, are phase F6, which builds the model the next
paragraph states. Until then the refusals in the table at the end of this section are what a
program meets *(corrected: [JSC-251](roadmap.corrections.md#jsc-251))*.
*(Amended 2026-10-04: an engine now holds as many realms as its guests create. `$262.createRealm`
builds one on the same engine, from the same surface set, charged to the same allowance and sharing
the agent's Symbols and job queue; every function carries its realm and runs in it. Proposed
[JSD-0039](decisions/0039-a-second-realm-on-one-engine.md) records the model, and
[JSC-264](roadmap.corrections.md#jsc-264) what it replaced. `ShadowRealm` followed the same day
under proposed [JSD-0040](decisions/0040-admitting-shadowrealm.md) ([JSC-265](roadmap.corrections.md#jsc-265));
a second agent is still to come.)* *(Amended 2026-10-04 again: a second agent runs. It is a runtime its
host starts - the profile starts none - and the one thing two agents hold is a shared block, handed
between them through `JsHostRealm.ShareBlock` and `AdoptBlock`; the conformance runner's
`$262.agent` starts real agents under one aggregate budget (proposed
[JSD-0042](decisions/0042-a-second-agent.md), [JSC-267](roadmap.corrections.md#jsc-267)).)*

**An agent is a runtime.** Worker-style agents are separate core runtimes under one shared
aggregate budget, which is what makes a host ceiling shared rather than multiplied. Two facts
about that must be published and not softened:

- exhausting the parent is reported to whichever operation observes it, so **no test may assert
  which sibling observes a shared-parent exhaustion** — that is not a property this profile
  gets to promise; and
- a shared parent is a **channel**, not isolation. Two agents under one parent can starve each
  other. A host that needs isolation must not share a parent, and claiming isolation over a
  shared parent would be an untruthful support claim.

**The host boundary is typed, versioned, and refused at binding.** Every import names one exact
capability ID, one exact version, and one signature ID; a mismatch is refused when the runtime is
created, never at first call. Kind (`Value` or `ArtifactProvider`), reentrancy, thread affinity,
and exception translation are declared per capability, and registering value capabilities never
implies a provider. A failed required import leaves no partially bound runtime. An unbound
optional import has its branch exercised, because an optional capability nobody ever tested
without is not optional.

No CLR type crosses the boundary. Arguments and results are the core's transfer types, and
diagnostics carry identity and position without carrying host secrets.

### The host members a guest finds, and why each is present and refusing (2026-10-03)

*(corrected: [JSC-240](roadmap.corrections.md#jsc-240))*

**A member this realm cannot perform is present, and a call to it throws a `TypeError`.** That is
the opposite of what feature detection by `typeof` assumes, and it is deliberate. `typeof read`
answers `"function"` in a realm with no reader, so a program that asks `typeof` takes the wrong
branch. Each member is listed here with the reason absence would be worse, and the refusal each one
gives names what is true of the realm it is raised in:

| Member | Why present | What a call answers |
|---|---|---|
| `read` | A shell-shaped environment probe reads the name without calling it. The emscripten runtime an asm.js workload carries assigns `read` into its own module object once it has decided it is on a shell, and absence would make that assignment a `ReferenceError` over a capability the program never uses. | That no reader is installed in this realm: the host-capability table cannot carry a file's contents back to a guest, and the composition installed none through the host-object surface, which is the door that can. |
| `$262.evalScript`, `$262.detachArrayBuffer`, `$262.agent`'s five members | The conformance suite's `INTERPRETING.md` requires each defined on `$262`. The suite chooses which tests a host runs by their declared features, not by `typeof`, so a present member costs a test nothing. | That the host installed no script evaluation or detach operation, or that this profile runs no second agent. A composition that can perform the first two replaces them through `JsHostRealm`, and the conformance harness does. `agent` stops refusing at phase F6. *(Amended 2026-10-04: `agent` keeps refusing in the profile, which starts no agent, and a host that starts agents replaces it; the conformance harness does, over real agents ([JSD-0042](decisions/0042-a-second-agent.md), [JSC-267](roadmap.corrections.md#jsc-267)).)* *(Amended 2026-10-04: `$262.createRealm` left this row. It builds a second realm and answers its `$262` ([JSD-0039](decisions/0039-a-second-realm-on-one-engine.md), [JSC-264](roadmap.corrections.md#jsc-264)).)* |
| `$262.gc` | The same file says this member "must throw an exception if no capability exists". | That this host exposes no collection hook. |
| `Function`, and the three constructors reached off a generator, an async function and an async generator | The language defines each. A realm whose composition declined `broiler.javascript.dynamic` still has them. | That the composition did not admit `broiler.javascript.dynamic`, so no source is turned into code at run time. A composition that admitted it builds the function. |

**`$262.IsHTMLDDA` is the one member that is absent until a host installs it**, because the same
file says it is "present only in implementations that can provide it". The conformance harness
installs it; this host does not.

---

## 14. The conformance oracle

An engine that grades itself is not evidence. This profile builds the harness **against the
smallest scoring target that exists rather than after the language it will eventually score** —
JS-1's verifier, executor and retained corpus are that target, which is why JS-3a hangs off JS-1
and sits behind neither the core acceptance gate nor the snapshot. The harness's first job is not
to score anything: it is to prove that a failing test comes back as a failure.

**The method, stated so it can be built from this document.**

- **A pinned suite revision, resolved once.** An immutable commit, resolved before any shard
  starts, cached under a key containing it, and verified by re-reading the checked-out revision.
  A branch name is not a pin.
- **Content-independent sharding.** A test's shard is a stable hash of its normalized path modulo
  the shard count, so shard membership does not move when the selection changes and a shard's
  history stays comparable.
- **Selection as a recorded pipeline.** Discovery, then known-incorrect exclusion, then scope
  filtering, then feature-metadata filtering, then per-file selectability. The candidate count
  and the pre-sharding selected count are emitted separately from each shard's executed count,
  which is what lets the merge prove the shards covered the whole selection rather than a subset.
- **A test about a construct the suite itself calls a proposal is not scored, and the run reads
  the suite's own list to know which those are.** Whether a construct is in the language is not a
  question this component can answer for itself — [section 3](roadmap.status.md#3-open-external-dependencies)
  records the language edition as unpinned — so the answer is read rather than asserted, and a run
  whose suite carries no readable list stops in the same voice as a run pointed at a suite with no
  pin. The exclusion is asked **before** the run's own feature filter and counted separately from
  it: one is a statement about the language and the other about this run's interest, and added
  together they cancel. Scoring such a test is wrong in both directions, and the direction that
  hides is the pass: an engine with no production for a construct refuses every spelling of it,
  including the spellings a negative test declares an error.
- **Per-host-mode totals.** Script, module, and raw each report their own selected, executed,
  passed, failed, skipped, and timed-out counts. A mode that selects files and executes none is a
  named configuration failure, not a small total.
- **The self-check runs before every shard.** Deliberately broken fixtures with declared verdicts
  are run against the built profile, **and at least one control fixture that must pass.** A
  mismatch stops the run. A negative control injects a scoring regression, observes the mismatch,
  and reverts.
- **Asynchronous completion by marker protocol, with the completion kind on every result** —
  completed, reported-failure, never-settled, completed-twice. A test that never settles or
  settles twice is a failure, not a pass with a caveat.
- **Negative-metadata tests are opt-in and required for a release run**, with the uncaught error
  reported by its JavaScript type name so a parse-phase syntax error is matched on what it is.
- **A refusal answers a question about the language only when it was a language answer**
  *(corrected: JSC-54)*. This profile refuses valid JavaScript on almost every line, and it refuses
  it with one code; an ingested suite's negative tests almost all declare that a refusal must
  happen. Compared on the observable outcome the two agree nearly every time, for reasons that have
  nothing to do with each other, and a manifest admitting almost nothing would report a near-perfect
  total. Every source-refusal code therefore carries a declared class — a genuine early error, a
  construct outside the manifest, a recorded divergence, or an implementation ceiling the
  specification permits — and **only the first may score**. A case whose refusal was not earned is
  reported unscorable: not a pass, because the engine did not earn one, and not a failure, because
  the failure manifest is a repair queue. The rule runs ahead of the comparison, so no declaration
  can be written that gets past it, and the negative control removes it and observes an unearned
  refusal score.
- **An ingested suite is read in its own dialect, and the dialect is declared rather than
  sniffed** *(corrected: JSC-53)*. A suite's metadata is not this component's: it nests its negative
  expectation, folds its descriptions, declares no positive expectation at all, and spells one flag
  the way this harness spells a different one. A run states which dialect it is reading; a file
  declaring neither strictness is read twice, under names that say which reading each is; and
  because a third-party checkout holds none of this component's fixtures, the self-check directory
  is selectable independently of the suite. **Nothing in this is a suite:** the path handles a
  format, fetches nothing, and holds no suite file. **A mode runs a pinned third-party checkout**
  at a root the caller names, which this repository still does not hold, and answers a construct
  the manifest does not admit as *unsupported* rather than as a pass or a failure
  *(corrected: JSC-76)*.
- **Every case runs in a runtime of its own** *(corrected: JSC-52)*. A budget allowance is spent
  over a runtime's life rather than reset per invocation, so a shard that composes the engine once
  reports every case after the first non-terminating one as a timeout — a total indistinguishable
  from an engine that has stopped working. A case's verdict has to be a property of that case, and
  the allowance is charged in instructions rather than in seconds so that the same test decides the
  same way on a busy machine.
- **Configuration failures are a closed, named set and each is a failure**: inconsistent shard
  configuration, missing suite revision, incomplete host-mode coverage, empty selection, no
  executed tests, and incomplete shard coverage. Removing one shard's report must produce
  incomplete coverage, not a smaller total — which is what the last of the six is for
  *(corrected: JSC-51)*.
- **The failure manifest is a queue, not an allow-list.** A path leaves it only after a minimal
  repository regression exists, the focused reproduction passes, the affected shard passes, and
  the record is updated. A hand-written entry that a run does not confirm does not survive.
- **The harness has its own regression suite**, run before any shard starts, with the crash
  classifier tested against recorded output. A measurement tool nobody tests is a measurement
  nobody can read.
- **The ratchet.** The first per-host-mode totals **admitted for a manifest by the milestone that
  scores it** are the floor, and no later run of that manifest regresses against them. *Admitted*
  is deliberately not the ledger's `Accepted`, which additionally needs a reviewer decision nothing
  in this component has: a ratchet that could only be set by an accepted milestone would be a
  ratchet nothing could ever set, and a floor is a measurement discipline rather than a status.
  **The floor records the pinned suite revision it was set under.** A suite-revision change
  re-bases the floor from the first run admitted on the new revision, with the old floor and the
  reason retained; a floor is never compared
  across revisions, because a suite that added tests would otherwise read as a regression and a
  suite that removed them would silently lower the bar. This is the same discipline both the
  diagnostic registry and the corpus already apply to their own pinned revisions.
- **The ingestion path is never advertised, and that is asserted rather than assumed.** The
  harness drives this profile's own lowering, verifier and executor, so
  [section 5](#5-package-boundaries-and-the-dependency-graph) puts it in a composition root that
  is never advertised rather than in a test project — and a root publishes a closure of its own.
  What the scan asserts is therefore that the harness, its suite cache and every suite file appear
  in **no package and in no advertised composition's closure** — not in *no published closure*,
  which the harness root's own publish would falsify — and the negative control adds the reference
  **from the execution-only root** and observes the scan fail *(corrected: JSC-40)*.
- **The ingested suite carries its own attribution obligation, and JS-3a lands it.** The suite is
  separately licensed third-party material, and
  [section 4.5](#45-licence-attribution-and-one-notice-that-must-change)'s notice change is the
  seed's and covers none of it. The content a notice must carry forward is the suite's own, so it
  does not exist in this checkout until the revision is retrieved, hashed and archived — which is
  the same human action the pin above waits on. The row therefore lands in the host component's
  notice **in the same change that first ingests a suite file**, which is JS-3a's, and no earlier
  milestone can close it: an attribution written for material nobody has retrieved is an
  attribution for material nobody has read *(corrected: JSC-30)*.

[JSD-0016](decisions/0016-ingesting-a-third-party-suite-and-the-refusals-that-answer-nothing.md)
records the four answers the ingestion path needed, and
[JSD-0015](decisions/0015-the-conformance-oracle-and-what-it-refuses-to-score.md) records the
answers this method needed before it could be built: where the harness lives and why its
non-advertisement is a rule rather than a habit, how a suite is pinned and what an unpinned one
costs a run, that every case runs in a runtime of its own, that a test declares its own verdict
because this manifest cannot express an assertion library, and what the harness refuses to score.

Two things this section deliberately refuses. **No total, manifest entry, known-gap entry, or
triage finding from any other component is carried across** — the method is copied, the results
are not, and this component starts at zero. And **a differential against another implementation
is a cross-check, never the oracle**: two arms agreeing on the same wrong answer is still a
failure, and a reference engine's movement may invalidate an attribution but never accept one.

---

## 15. Deployment compositions, Native AOT, and the browser embedding

Three composition labels exist and no fourth is minted. They describe **when source is compiled,
not how much of the language is supported** — a point the support table repeats, because it is
the most likely misreading of this table:

| Label | Contains at run time | What its Native AOT gate proves |
|---|---|---|
| `execution-only` | Format, verifier, executor, standard library. **No tokenizer, no lowering.** | The approved precompiled surface verifies and executes under Native AOT |
| `narrow-runtime-compiler` | The above plus tokenizer, static semantics, and lowering for a named restricted surface | Approved source is compiled and executed inside the published Native AOT application |
| `general-runtime-compiler` | The above for the approved general surface | Approved general source is compiled and executed inside the published Native AOT application |

**A label describes a reference set, not a file inventory.** What the rows above say is what an
image *can do* — verify and execute, or also compile — and the assembly count is what carries
that claim. It is not a statement that nothing else is in the closure:
[section 5](#5-package-boundaries-and-the-dependency-graph) records that this component's
roots also carry the corpus replay, the ordering assertions, the fuzz mutator and the soak,
because the rules leave nowhere else for them to be *(corrected: JSC-34)*.

**A label separates two images, never two modes of one.** Where a composition and its
compiler-bearing neighbour differ, they differ by a reference and therefore by a closure — because
**a closure report cannot see a flag**, and a run-time switch inside one image would make the
distinction unreportable. A root that carries a lowering does not thereby claim
`narrow-runtime-compiler`: that label belongs to a composition lowering a named restricted
**source** surface, and there is no source surface until JS-3b writes the tokenizer and the static
semantics. A root lowering anything else is a demonstration and says so *(corrected: JSC-12)*.
**The end-user host lowers the wide surface by default and keeps the slice behind a flag**
*(corrected: JSC-75)*.

**No publish is evidence for another kind.** An execution-only publish is not evidence for a
compiler-bearing closure and never appears in one's evidence bundle. Each composition's closure
is read off its own published output, contains exactly the assemblies its register row declares,
and contains no test, reflection, dynamic-code, or IL-emission assembly.

### The browser is always a runtime-compiler composition

There is no ahead-of-time path for the open web, because a page cannot be compiled before it is
visited. A browser composition links the tokenizer, the static semantics, and the lowering into
the image, and its Native AOT gate proves *that* closure publishes and runs — not the smaller
execution-only one.

The embedder keeps its own seam. It already talks to script in terms of source text, a resource
identity, and a realm; an adapter behind that seam lowers, verifies, instantiates, and invokes.
The embedder never handles bytecode, and swapping the engine behind the seam stays a bounded
change. Source arrives in exactly the two directions
[section 11](#11-guest-initiated-loads-eval-the-function-constructor-dynamic-import-modules)
already contracts: caller-driven, where nothing is executing and the adapter lowers and verifies
directly; and guest-driven, through the mediator.

The useful consequence is one this profile should state in its support table rather than leave
for a reader to notice: **a content policy forbidding dynamic evaluation is expressed by
registering no artifact provider.** The refusal is then a contract outcome with recorded
evidence, not an ad-hoc check somewhere inside an engine.

### The other profile in the same image: the JavaScript API for WebAssembly

This section exists because the browser that consumes this profile first will also carry a
WebAssembly profile, because the web reaches WebAssembly *through JavaScript*, and because **nothing
in the core makes that free**. No milestone here delivers it and no manifest admits it. What this
section refuses to do is leave it unpriced from this side, which would leave it priced from one side
only.

**What the boundary is.** `WebAssembly.Module`, `WebAssembly.Instance`, `WebAssembly.Memory`,
`WebAssembly.Table`, and `WebAssembly.Global` are a separate specification's objects, defined in
terms of JavaScript values, with a defined coercion in both directions. Implementing them means two
core runtimes, carrying two profiles, exchanging values.

**Two frozen facts settle the shape, and both are written here** because the core states them once,
at its own boundary section, which is not where a browser team will look. The first is
that a guest-initiated load **may not name another profile**: the provider must answer with an
artifact of the profile that asked, and a different profile is a provider contract breach reported
as a host failure. So `WebAssembly.instantiate` is *not* a mediated load with a different descriptor
on it, and no amount of amendment to the mediator makes it one. The second is that **cross-runtime
reentry is legal and depth-bounded**, and was admitted deliberately so a host object may bridge two
independent runtimes. That is the route: the embedder receives the call from this profile, converts
arguments into the core's transfer types, invokes the other profile's runtime, and converts results
back.

**The depth bound has a precondition, and it is this profile's business because this profile
originates the call.** The chain is bounded by aggregate call depth, which is only a bound when both
runtimes were created under one shared parent — so a two-profile composition root creates one, and a
composition that creates two unparented runtimes has **no bound on the chain at all**. Stating the
second fact without its precondition would leave a browser team believing the core bounds something
it does not. The other intended profile records the same precondition, and the two statements agree.

**What follows, stated so a browser team meets it here rather than in a benchmark:**

1. **Every call crosses the host twice.** A JavaScript-to-WebAssembly call is two host-boundary
   transits and a conversion in each direction. That is the correct price for two profiles that
   share no semantics, and it is a price that shows up in exactly the measurement people run first.
2. **A linear memory exposed as a JavaScript buffer is the hard case, not the call.** The core's
   transfer types are integers, byte spans, and opaque references; none of them is a *shared mutable
   region*, and a shared mutable region is shared semantics by another name. Either the embedder
   mediates every access, which is unusably slow, or something outside both profiles owns the
   region. **This profile co-signs the refusal**: it does not ask the core for a cross-profile value
   channel, and it records that growth on the other side invalidating a view held on this side is a
   rule nobody currently owns.
3. **Function identity across the seam is the embedder's.** A WebAssembly export held as a
   JavaScript value, and a JavaScript function imported into WebAssembly, both need stable identity
   and a callback direction. The callback direction exists — it is cross-runtime reentry — but the
   identity rules are not this profile's and are written in no document.
4. **Capability bindings are fixed when a runtime is created; an import object is built per
   instantiation.** Those two facts do not compose for free, and the choice between one runtime per
   instantiation and a fixed indirection with a dynamic table is a decision the browser component
   takes. The first branch makes `LiveRuntimes` the budget that governs a page.
5. **The two profiles reach each other through their defaults, not their maxima.** A maximum binds
   only the profile an artifact names. But a host that adopts profile defaults gets the tightest
   in the catalog, so the two components' *default* vectors are coupled in a browser image whether
   or not anyone intended it — see
   [section 3](#3-what-the-core-already-gives-this-profile-and-what-it-refuses). The composing
   component either reconciles them or states explicit ceilings, which is what the core's own
   two-profile composition does for the dimensions where it mattered.

**What this roadmap commits to.** It commits to **owning none of the implementation**, and to saying
so in the support table by name rather than letting a reader infer that a JavaScript profile in a
browser image implies a working `WebAssembly` namespace. It commits to **not foreclosing it**: where
a design choice here would make the seam harder — a host-object model with no stable identity, a
realm model that cannot hold a foreign exotic object, a transfer surface that cannot carry an opaque
reference — the choice is recorded with that consequence noted at the milestone that takes it. And
it commits to **naming the owner**: a browser integration is a consumer of two profile families
and belongs to whichever component composes them. That component owns the two-profile composition's
closure report, its Native AOT evidence, its shared aggregate budget, and the reconciliation of two
profiles' **declared defaults** — the maxima need no reconciling, because each binds only the
artifacts of the profile that declared it. This roadmap's obligation is to make the price visible
before that component exists, not to pay it.

---

## 16. Persistence and the code cache

**No milestone here delivers persistence, and the reason is not scheduling.** The core admits a
bounded persisted envelope by contract and implements none, and no core milestone approves one.
A profile-owned cache format written against a core envelope that does not exist would be a
second serialization path with nothing to hold it to the first.

What this roadmap does instead is fix the design so it stays reachable, at no cost today:

- **The cache key is named now, and it is derived from the handle's identity rather than invented
  beside it.** The core defines a closed set and this profile does not add to it or subtract from
  it: the **artifact content hash**, the format version, the feature manifest identity and version,
  the descriptor revision, the verifier semantic version, the core contract version, **the profile's
  declared hard maxima**, and **the per-import capability tuple for every import the artifact
  binds** — seven fields per tuple: capability ID, version, signature ID, kind, reentrancy,
  exception-translation mode, and whether an optional import was bound. The last three are
  load-bearing rather than decorative: all three change the legal control flow at a call site, and a
  profile may compile a different path depending on them, so a key that omits them collides two
  variants onto one entry, which is a correctness defect in the cache and not a tuning one. The
  tuple covers imports the artifact **binds**; registered-but-unimported capabilities are excluded,
  so an unrelated composition change does not invalidate every entry. **The core's record is the
  authority for that set and this enumeration is checked against it rather than remembered**
  *(corrected: JSC-13)*.

  Three terms are deliberately **not** in it, each for a stated reason:

  - **The effective limit vector is not a persisted key input.** It is part of the handle's
    in-process identity, so two runtimes with different ceilings do not share a handle — but it is
    a process-local, timing-dependent quantity, and persisting it would produce a key that never
    recurs. Correctness does not depend on it being in the key, because loading always re-verifies
    and recomputes it.
  - **Source identity is echoed, not compared.** It is the *host's* own lookup key; the core
    records it and compares it never. Naming it first would quietly make the key a *derivation* —
    source plus lowering version plus format version — whose validity rests on deterministic
    lowering, a property [section 9](#9-the-semantic-front-end-and-lowering) preserves but
    explicitly declines to warrant. **The key is over the output bytes** *(corrected: JSC-13)*.
  - **Provider presence is not a persisted key input either**, and it cannot be, because a
    guest-initiated-origin handle is ineligible for any persisted envelope and may not contribute
    to any persisted cache key. This is the one persistence rule that binds this profile alone —
    the other intended profile declares no guest loads and the rule is vacuous for it — and
    [section 11](#11-guest-initiated-loads-eval-the-function-constructor-dynamic-import-modules)'s
    module map, which legitimately caches handles, is where it has to be enforced. **JS-8 carries
    the exclusion as a gate clause.**
- **Nothing warmed or process-local is ever serializable.** No object references, no delegates,
  no intern-table indexes, no process-local identities, no warmed caches, no specialized opcodes
  that have become authoritative, no host handles. That is a property of how the verified state
  is designed, and invariant 7's no-mutable-state-reachable-from-a-handle rule — pinned by the
  handle-immutability structural scan in JS-4's exit gate — is what keeps it true before there
  is a writer to violate it.
- **Loading always re-verifies.** Outer-envelope compatibility never implies payload
  compatibility, and interpreting old bytes under new semantics is prohibited. A checksum detects
  corruption; it does not authenticate code.
- **The reopening trigger is a measurement, not an argument.** JS-10 measures verification
  throughput per byte and cold-start cost. If a host's latency budget is missed by a stated
  margin, the persistence question reopens against that number with the core, as a joint gate.

**Two neighbouring questions are already answered, and this profile plans against the answers
rather than waiting for them.** At core contract version 1 the byte round trip is mandatory —
bytes are the only input from which a verified artifact may be produced — and verification is
whole-artifact and eager, so a handle means the whole artifact was verified. Both are discharged
as deterministic exclusions: no compile-to-handle entry point and no per-section verification
member appears in the core's frozen public surface, which exposes verification only as a
descriptor, a payload span, a context, and a token.

Neither is a settlement this profile awaits; each is a numbered amendment this profile would have
to drive, and [section 18](#18-amendments-this-profile-expects-to-ask-of-the-core) carries both
with their counterweights. What JS-10 buys is the number that would fund one — and the stop
condition in [section 23](roadmap.gates.md#23-risks-and-stop-conditions) stands over both: no
second verifier, and no build-time shortcut past the one.

---

## 18. Amendments this profile expects to ask of the core

The core's amendment procedure exists because a contract frozen before its first profile will
meet something it cannot express. Recording the candidates now is cheap; discovering them during
an implementation is not. Each of these is a **proposal or a refusal**, never a workaround inside
the core's execution loop, and each carries the counterweight test: would a profile with no
parser, no text format, and no dynamic loads need this too, or is this one language's need
wearing a general shape?

The counterweight answer is **not this profile's to write alone**. The core's procedure requires
every amendment record to state whether the other intended profile could use the capability, is
unaffected, or refuses it — so a row graded here without knowing the other profile's grade is a row
whose answer changes depending on which component files first. **Every row below names the other
profile's position**, including the three it declines outright and the one it wants eventually and
needs from nobody yet. Two of those four are the counterweight test failing and this profile
asking alone; the other two are weaker than that and are corrected for their own reasons.
[JSD-0007](decisions/0007-cross-profile-position-and-amendment-grading.md) is the dated grading
*(corrected: JSC-14, JSC-29)*.

| Candidate | Why it might be needed | Counterweight |
|---|---|---|
| An argument channel on invocation | An invocation request carries one entry-point name and there is no typed way to pass values. For a caller-driven browser compile this is mild, because the adapter compiles a *program* and the lowering encodes the arguments into it. **It stops being mild the moment this profile hosts another one**: `instance.exports.f(a, b)` is a typed call whose arguments originate here, so [section 15](#15-deployment-compositions-native-aot-and-the-browser-embedding)'s seam needs the channel in exactly the case a browser is built for. | **Strong.** The other intended profile rates this the strongest ask in its own document, on the ground that a language with no parser, no text format, no dynamic loads and no notion of a program still needs it — which is the counterweight test **passing**, not failing. [Section 10](#10-execution-mapping-javascript-onto-the-core-lifecycle) takes neither of the two workarounds it records — one is JS-8's and one is rejected — so the row waits on the amendment rather than on a workaround being tried, and the grade does not rest on the argument that a fixed-entry-point profile would not need the channel. |
| A result channel on invocation | Kept out of the row above deliberately. The typed payload already carries results, and several of them, so multi-value returns are expressible today. | **None needed.** The other profile states plainly that the result channel is adequate. Filing argument and result as one amendment would put two differently-scoped versions of one capability into the register, which is how a capability gets approved at the wrong width. |
| Multi-result host capabilities | A capability returns one value. A host import whose signature has two results has nowhere to put the second, so an import that needs one is refused rather than truncated. | Moderate: any profile whose calling convention admits multiple results meets it, and the other intended profile raises it independently. Until then the refusal is deterministic and published. |
| A wider value slot on the capability channel | A value wider than the channel's slot must be split, which works and needs a published encoding. | **Weak**, and the other intended profile grades it weak too, for the same reason: it is one type in one instruction family there, and a published split encoding here. Recorded so it is not mistaken for the row above. |
| Nested instantiation through the mediator | The contract names it and version 1 provides no path to it. This profile does not need it for `eval` — [section 11](#11-guest-initiated-loads-eval-the-function-constructor-dynamic-import-modules) shows why — but a module graph that instantiates a dependency as its own instance would. | **Moderate, and this profile is alone on it.** The other intended profile records **not needed**: its language has no instruction that asks for code while running, and its linking happens at instantiation. So the counterweight test does not pass here — the need is a module system's, not the contract's. Opened only if this profile's realm model actually requires a separate instance per module, which [section 13](#13-realms-agents-and-the-host-boundary) answers first: one instance may hold several realms, so a module needing its own realm does not by itself need its own instance. |
| A charging hook for work done inside a host capability | Wall clock covers a slow capability; it does not cover a capability that allocates on this profile's behalf. | **Strong: general**, and the other intended profile grades it the same, reaching it by the same route. |
| An in-process producer input form — compiling straight to a verified handle | Version 1 admits no other input form, so every caller-driven compile and every mediated dynamic compile serializes and re-decodes on the critical path. | **Moderate, and the counterweight declines it.** The other intended profile records **not needed, and would not co-sign it**: every byte it runs arrives from outside the trust boundary, so serialization is its input rather than a critical-path cost, and it names in-process compilation as a property of the asking profile rather than of the contract. That is the counterweight test **failing**, recorded rather than argued around. Opened only against JS-10's verification-throughput-per-byte and cold-start figures, never against an intuition. |
| Lazy per-section verification | A browser compiles function bodies on first call and will not verify a whole bundle to run one entry point; version 1 fixes whole-artifact eager verification. | **Moderate, and actively declined by the counterweight**, which is offered the same permission by its own specification and refuses it because a deferred check is a check reported as a trap. This profile's invariant 3 fixes the shape of any proposal it would sign, and the two profiles agree on that shape: each section verified **completely** before that section's first execution, with no structural, index, stack-consistency, or handler-nesting check migrating into execution. Funded by a measurement, not by argument. |
| Streaming or incremental verification | A browser wants to verify as bytes arrive. | **Strong: general**, and the core already carries a registered amendment shape for it. **Both profiles want it and neither needs it yet**: the other intended profile grades it *wanted eventually, needed by nobody yet* — it streams bytes and is not indifferent, but it has no measurement either. That bears on when the row is filed, not on how general it is. Reopened against a measurement, not against the observation that browsers stream. |
| A persisted envelope | [Section 16](#16-persistence-and-the-code-cache). | **Strong: general**, graded the same by the other intended profile, and already admitted by contract. It needs a gate rather than an amendment. |
| A host capability that answers a guest with **bytes** | A value capability takes bytes and answers a `long` or an opaque reference, and an opaque reference is by construction not dereferenceable. **There is no registration any composition could make that would let a host answer a guest with a file's contents THROUGH THE CAPABILITY CHANNEL**, which is what this row is about and what remains true. What is no longer true is the conclusion this row used to draw from it - that a shell-shaped global like `read` can exist and refuse and can never do anything else - because the host-object surface is a second door and a composition that registers it can install a `read` that answers *(corrected: JSC-212)*. | **Moderate, and it is the first row here reached by an OBSERVATION rather than by a design reading.** A third-party workload assumed the shell and this profile could not have it *(corrected: [JSC-84](roadmap.corrections.md#jsc-84))*. What weakens it is that the need is a HOST's rather than a language's: the guest asked for a byte channel, not for a filesystem, and a composition that wanted one could already pass bytes IN. Filed and held like every other row, with the deterministic refusal published in the meantime. |

The rule that governs all of them: **a design that can only be hosted by a second core state
machine is refused.** Exactly one core state machine and one core contract version exist in a
product graph at any time.

**Two procedural facts belong here rather than being discovered when the first row is filed**, and
both are the core's rather than this profile's, so
[JSD-0007](decisions/0007-cross-profile-position-and-amendment-grading.md) carries the argument and
this section carries only the consequence. The amendment procedure is currently **unexecutable**,
and a counterweight refusal by the other profile is **recorded, not blocking** — a profile with a
veto over a core amendment would be a profile-to-profile dependency established by governance rather
than by reference, which is what the extraction gate's fourth condition exists to prevent. Every row
above is therefore filed and held rather than scheduled, and none is admissible until it names a
merged or approved capability.

**Because none of them can be answered here, the register's *state* is published at release rather
than left to be inferred.** JS-10 states, per row above, whether it is filed, held or opened, and
the deterministic failure or named exclusion the row leaves standing in the meantime — a
multi-result host capability refused rather than truncated, a wider value split under a published
encoding, a caller that must lower a program to pass an argument — together with the fact that the
amendment procedure is unexecutable and why. A held amendment is a capability this profile does not
provide, so a reader meets it in the support table, where every unimplemented capability already
has to be named, rather than in a refusal. **This is a publication obligation and not a schedule**:
nothing above becomes admissible because a release names it *(corrected: JSC-31)*.

**One capability this profile deliberately does not ask for**, because the counterweight duty runs
in both directions and a table that only ever asks is not a position. A **refusable retention member
on the metering surface** would give a ceiling-class dimension a guest-observable refusal, which
[section 3](#3-what-the-core-already-gives-this-profile-and-what-it-refuses) records as absent from
the current contract in any spelling, and which that section also explains this profile does not
need. **The other intended profile grades that row strong and blocking.** This profile therefore
neither files it nor obstructs it.
