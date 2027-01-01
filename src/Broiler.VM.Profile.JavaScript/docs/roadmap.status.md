# Broiler.VM.Profile.JavaScript roadmap status

**Last updated:** 2026-11-15 (JS-2 read closed on the shared JavaScript libraries programme's SJL-13 bundles `sjl-13-001` and `sjl-13-002`, its verdict `[FULL]` and its state `In progress`, not accepted, and its blocker on the shared frontend closed ([JSC-329](roadmap.corrections.md#jsc-329)); a JSB-1 row added and judged on bundle `sjl-13-001`'s two wide-lowering rows, `[FULL]` and `In progress`, not accepted ([JSC-330](roadmap.corrections.md#jsc-330)); no other row's state moves). Before that: 2026-10-11 (JS-2 re-scoped by JSD-0063 and blocked on the shared frontend instead of the core contract's acceptance; JSD-0005's stop condition withdrawn; no row's state moves). Before that: 2026-10-04 (JSP-2, JSP-4 to JSP-7 and JSP-10 observations, and JSD-0027 N2 and N3, RegExp modifiers, JSC-245 to JSC-250, the roadmap reorganised by JSC-251, phase F1 batches JSC-252 to JSC-258, phase F3's source text and stacks, JSC-259 and JSC-261, the WeakMap chain stall, JSC-260, phase F2's `v` flag, JSC-262, phase F4's finalization sweep, JSC-263, and phase F5's realms and ShadowRealm, JSC-264 and JSC-265, and phase F6's shared memory and second agent, JSC-266 to JSC-268; milestone rows unchanged)

**Authority:** This file is the authoritative current-evidence ledger for the milestones in the
[JavaScript profile roadmap](roadmap.md). The roadmap defines planned work and objective exit
gates; this ledger records whether those gates have accepted evidence. Where implementation or a
dated decision replaced something the roadmap used to say, the plan carries the new reading and
[the corrections and rejections](roadmap.corrections.md) carry what it replaced — **that file
records no status and advances nothing here**.

**At this snapshot, every row but JS-2 is `In progress`: JS-2 is blocked. JS-10 moved on
2026-10-05, when phase F9's first slice retained its measurement lane's first bundle, and its
second drafted the support table without issuing it; JS-7 and JS-8
moved on 2026-09-05, JS-4, JS-5 and JS-6 on 2026-09-04, and JS-3b on 2026-09-03** — and this sentence named JS-7 and JS-8 as `Not started` for a day after the
table stopped doing so, which is the reading a ledger's own summary is most likely to hold wrongly
and the one nothing else contradicts. All of them moved without JS-2 moving: the slice front end and then
the wide one were each written in this checkout rather than ingested. For the slice that is the
change of plan recorded at [JSC-43](roadmap.corrections.md#jsc-43); for the wide surface **the plan
is unmoved** — roadmap [section 9](roadmap.md#9-the-semantic-front-end-and-lowering) still gives the
general front end to JS-2's ingest and nothing that landed on 2026-09-04 touches it — so what is
here is a fact about this checkout and not a change of state on its own. What moves a row is that
the milestone now owns code and a retained record.

**2026-10-11: JS-2 stays blocked, on a different dependency, and no row moves.**
[JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md) files this profile's half of the shared JavaScript libraries programme's decisions
SJL-D-7, SJL-D-9 and SJL-D-23. The seed copy will not be taken, JSD-0005's stop condition is
withdrawn with it, and JS-2's gate is re-scoped to "the general front end is the shared frontend"
([JSC-295](roadmap.corrections.md#jsc-295)). That is JS-2's own settling route, so the
core-acceptance blocker no longer holds JS-2; the shared frontend, built in the Broiler.JS repository
by the programme's milestones SJL-12 and SJL-13, does instead (section 3). The plan's sentence above,
that roadmap section 9 "still gives the general front end to JS-2's ingest", is no longer what
section 9 says: it gives the general front end to the shared frontend. The paragraph above is kept as
written, as this ledger keeps every superseded reading.

**2026-11-15: JS-2 reads closed on the programme's SJL-13 bundles, and is not accepted; a JSB-1 row is added.** The
paragraph above reads "JS-2 stays blocked, on a different dependency", and the one before it "At this snapshot, every
row but JS-2 is `In progress`: JS-2 is blocked." Both of SJL-13.3's steps have landed with their evidence, bundles
[`sjl-13-001`](../../../docs/evidence/sjl-13-001/README.md) and [`sjl-13-002`](../../../docs/evidence/sjl-13-002/README.md),
and JS-2's re-scoped gate reads met on them, as [JSD-0083](decisions/0083-the-shared-syntax-library-and-the-wide-path.md)'s
decision D33 reads it ([JSC-329](roadmap.corrections.md#jsc-329)). JS-2's row reads `[FULL]` and `In progress`: closed on
the bundles and not accepted, because `Accepted` needs an owner's and a reviewer's decision and one person holds every
role. Its blocker in section 3 is closed. So every row is `In progress` from this date, and none is accepted. Decision
D34 of the same record adds a row for the backend roadmap's stage JSB-1, judged on bundle `sjl-13-001`'s two
wide-lowering rows ([JSC-330](roadmap.corrections.md#jsc-330)). The paragraphs above are kept as written.

**What existed on 2026-09-03 was one feature manifest, one format version**, a verifier, an
executor, a descriptor admitted by a catalog, a hand-written lowering, three composition roots that
publish on one RID under JIT, trimming and Native AOT — and whose **one retained Native AOT run
exits 1**, which the withdrawn-claim paragraph below is about — a retained corpus, a published
diagnostic-code registry, a frozen public-API baseline, a decision series, this profile's own group
in the rule register, retained evidence bundles, a fuzz target with its negative controls, a
**source front end** for the slice — a tokenizer, a syntax tree, a parser, one static-semantic
stage and a source-to-bytecode lowering — a conformance harness whose scoring target was this
component's own fixture trees, and, from that same day, a pinned and archived language edition and
a pinned and archived conformance suite with a floor over part of it. Each of those is counted by
section 2 below and by the record that holds it, not here. **This paragraph said until 2026-09-04
that no third-party conformance suite was pinned, in this repository, or scored by anything here**,
and section 3's own row, closed on 2026-09-03, said the opposite of all three
([JSC-68](roadmap.corrections.md#jsc-68)). That is update rule 1 going unapplied — the change that
closed the dependency did not update this summary in the same change — and it is recorded here
rather than quietly repaired, because a summary contradicting the section below it is the shape of
defect this ledger exists to catch.

**What changed on 2026-09-04 is that a second of nearly everything exists.** A second feature
manifest, `broiler.javascript.wide`; a second bytecode format version and a verifier of its own for
it; a value and object model; an interpreter; a standard library; a second source front end, which
shares JS-3b's tokenizer and nothing else; one optional host capability import,
`broiler.javascript.write`, through which `print` reaches a host; and two host modes — an end-user
CLI that runs the wide surface by default and keeps the slice behind a flag, and a conformance
composition that reads a real test262 checkout from a path on the machine rather than from this
repository. Together they are the first configuration of this profile that runs a real JavaScript
workload end to end. **The plan did not say `wide`**: roadmap
[section 6](roadmap.md#6-feature-manifests-how-the-language-surface-is-admitted)'s allocation table
opened `broiler.javascript.core` at JS-5, and the row the table gained instead is recorded at
[JSC-70](roadmap.corrections.md#jsc-70), on decision
[JSD-0021](decisions/0021-the-wide-bring-up-manifest-and-format-version-2.md). **What the plan
still says is that regular expressions go through a from-scratch matcher at JS-6 or out with a
published failure**, and neither is what shipped; section 3's row carries that.

**A second batch of work landed on 2026-09-04, against the workload roadmap's stages rather than
against a milestone, and it moves no row here.** What it did is repair two defects two Octane
benchmarks found; mint an optional-surface mechanism and two identities over it —
`broiler.javascript.binary` and `broiler.javascript.dynamic` — so that a composition declining one
refuses an artifact declaring it **at verification** rather than at run time; replace the regular
expression translation with a matcher this profile owns; add `Symbol`, the keyed collections, the
weak references and `Promise`; give the realm a job queue drained at a point the host states; and
measure the per-frame cost of this interpreter, which found the call-depth bound wrong in both
directions and terminating the process at its own limit. The corrections file carries the readings
each of those replaced, at [JSC-81](roadmap.corrections.md#jsc-81) through
[JSC-87](roadmap.corrections.md#jsc-87). **Every one of them is observed repository state under
section 1's third category**: it explains a status and satisfies no gate, because no bundle has been
collected over any of it and nobody has reviewed a line.

**There is still no suspension and no snapshot; there IS a guest-initiated load now**, and the three
rows that moved on 2026-09-04 are `[PARTIAL]`: each owns a bundle that demonstrates some of its gate, with every unmet
clause named in that bundle's own exclusions. **A third-party suite is pinned and run now, and what
it was run over is subtrees somebody chose** — which measures those subtrees and not the suite, so
roadmap [section 6](roadmap.md#6-feature-manifests-how-the-language-surface-is-admitted)'s rule,
that a manifest with no retained run of its own is not accepted, is unmet for
`broiler.javascript.wide` and stays unmet. **And a front end now exists that admits functions,
objects and string values**, so the sentence this paragraph carried until 2026-09-04 — that nothing
here is a JavaScript front end — is gone rather than softened. What replaces it is not its opposite
but a list, of what the wide manifest refuses by name and of the approximations it makes, published
as a subsection of section 2 rather than summarised away.
No milestone is complete because its design appears in the roadmap, **nothing here has been
reviewed by a human**, and nothing in this component may be described as validated, accepted or
supported.

**One retained claim was withdrawn on 2026-09-01, and it is a correction to a summary rather than a
change of state.** Both JS-9 bundles reported their publish-and-run as *six runs, all exit 0*, and
both bundles' own `publish-and-run.log` records the execution-only root's **Native AOT run exiting
1** on the soak's plateau check — five of six. Each bundle now carries a dated correction beside
that row, no retained log was edited, and the JS-9 row below carries what is open because of it.
**Nothing moved**: JS-9 was `In progress` before and is `In progress` now, with one more clause
named. It is recorded up here rather than only in a row because the failure mode is this
component's own — a summary that reports the passing half of a run it retained in full — and
update rule 2 is the rule it broke.

**The check that produced that exit has since been corrected, and the distinction between the two
sentences is the whole of what this ledger is for.** The working tree's soak passes in every publish
mode today; **no retained bundle shows it doing so**, because none has been collected since the
correction. A reader must not read the first fact as the second: what a row here may cite is a
bundle, and the newest one retains an exit 1. The JS-9 row carries both halves.

**The placement decision is taken.** This component is not a repository of its own and is not a
component of its own: it is a family of product projects inside `Broiler.VM`, at
`src/Broiler.VM.Profile.JavaScript*`, with its roadmap and decisions in the profile assembly's own
project directory. The profile's half is [JSD-0001](decisions/0001-placement-identity-and-assembly-topology.md);
the core's half is ADR 0001 revision 5, which authorises the three projects and revises rule A11
so that a profile may reference its own format sibling. **Three things the roadmap assumed would be
this component's own are the host component's** - the assurance system and the rule register in
which this profile holds group N, each recorded as a dated deviation in
[JSD-0006](decisions/0006-assurance-evidence-and-rules-adoption.md) rather than dropped, and the
licence and notice files, which
[JSD-0001](decisions/0001-placement-identity-and-assembly-topology.md) records as the host's and
which no deviation covers because adopting them costs this profile nothing. **A fourth,
the API baseline, was adopted at JS-0 and became this family's own at JS-3a**, because the host's
describer cannot reach a profile assembly without a project reference rule A11 forbids;
[JSD-0012](decisions/0012-the-profile-api-baseline-and-where-its-clause-lives.md) records it and
rule N10 holds it. **What is not shared is evidence:** a JS bundle is cited only by this ledger, a
core bundle only by the core's, and update rule 6 below is unchanged.

**A backend roadmap exists in this checkout as of 2026-09-07, and it moves nothing in this ledger.**
[`roadmap.backends.md`](roadmap.backends.md) proposes what a second and third output form — an
artifact whose payload is machine code, executed in process, with the interpreter carrying
everything a backend declines — would take, and it mints its stages in a `JSB-n` namespace
[the delivery document](roadmap.delivery.md#19-milestones) does not hold and section 2's table does
not read. **This paragraph is observed repository state under section 1's second category and is not
a status of any kind**: a document existing is a fact about the checkout, and the status vocabulary
below says in its own words that planning text does not change a state. No row in section 2 moved
when it was written, none is cited by it, and none of its stages has an owner — which is the
property that distinguishes a stage from a milestone rather than a formality about it, and the same
property the two proposal documents beside it already carry.

*(Noted 2026-11-15, at the shared JavaScript libraries programme's SJL-13.5.)* The paragraph above reads that the
backend roadmap mints its stages "in a `JSB-n` namespace [the delivery document](roadmap.delivery.md#19-milestones) does
not hold and section 2's table does not read". Section 2's table reads one of them from this date, JSB-1, because
[JSD-0083](decisions/0083-the-shared-syntax-library-and-the-wide-path.md)'s decision D34 makes this ledger its judge,
answering the finding [JSC-319](roadmap.corrections.md#jsc-319) carried against JSD-0080's decision D14
([JSC-330](roadmap.corrections.md#jsc-330)). No other stage of that roadmap has a row, and the paragraph is kept as
written for the rest.

**That paragraph continued, until 2026-09-07, by saying that this profile owns no backend code of
any kind — no instruction encoder, no executable mapping, no emitted byte, no artifact section that
could carry one — and every clause of it has since become false.** It is replaced rather than edited,
because a reader who met it is owed the retraction and because the sentence that replaces it is
longer than the one it replaces.

**What this profile now owns, recorded as observed repository state under section 1's second category
and satisfying no gate** *(added 2026-09-07)*. A third feature manifest, `broiler.javascript.numeric`,
whose admission pass refuses every construct outside a numeric subset **at compile time, by name**,
with a diagnostic code and a source position. Two section kinds in format version 2 — the emitted
bytes with their architecture, backend version and alignment, and a symbol row per code unit — read
by the same verifier that reads every other kind, with the ordinary bytecode written in full beside
them in every artifact. An optional surface identity for the native payload, which a composition
declines the way it declines the binary and module surfaces, refusing an artifact that names it **at
verification**. Instruction encoders in the lowering assembly for two x86-64 calling conventions and
for arm64. One type in the profile assembly — and only one — that reserves a mapping, writes it and
then arms it readable-and-executable, never both at once. And a verifier arm that recompiles an
artifact's own bytecode with the same deterministic backend and requires the emitted bytes to match,
available to an image that carries the lowering and to no other.

**The form is whole-artifact and there is no fallback anywhere in it**, which is the property that
keeps this profile's amended non-goal literal: an artifact is native or it is bytecode, every code
unit of a native artifact is emitted, and an artifact whose architecture the running process is not
**refuses to instantiate** rather than running the bytecode beside it. The design and the rule that
forces it are [the backend roadmap's](roadmap.backends.md) section 3; the route taken in place of the
decision that would have chosen it is
[MVP-7](../../../docs/mvp.md#5-routes-taken-without-a-decision).

**Three things about that surface stated in the direction that costs, because a list of what exists
invites the other direction.** **The language the numeric form compiles is small and it is not
JavaScript** — a program that touches a property, builds an array, holds a string or catches an error
is refused before any artifact exists under that manifest *(corrected 2026-09-15: this sentence ended
"and the wide manifest stays bytecode-only", which stopped being the plan on that date — a native form
over the wide manifest is being written, the paragraph after next records it as observed repository
state, and nothing about it is collected, so the sentence moved and no state did:
[JSC-220](roadmap.corrections.md#jsc-220))*. **No milestone row below moved
because of any of it**: `JS-1` owns the format, `JS-3b` the lowering and `JS-5` the executor, all
three were already `In progress`, and none of them is closer to a gate for having gained a second
output form — none of their exit gates asks for one. And **no bundle retains a byte of it**: no
publish-and-run under any mode, no retained corpus replay, no negative control watched failing, and
no human has read a line. *(Corrected 2026-09-15, after collection: that sentence is still true of the
numeric form. For the wide-manifest form the code is committed, and
[bundle JSB-11-001](evidence/jsb-11-001/README.md) retains a publish-and-run in three modes and a
corpus replay; no negative control was watched failing and no human has read a line of it either:
[JSC-223](roadmap.corrections.md#jsc-223).)* The backend roadmap's own stages say, one by one, which clauses the code
meets and which it does not, and **owning code is not acceptance**.

**One figure exists about it and this ledger does not carry it, which is update rule 10 doing exactly
what it is for.** A native artifact was observed to run faster than the bytecode form of the same
source, on one machine, once, with no A/A lane, no predeclared rule, no retained repetitions and no
benchmark host. **That is not a measurement**, `JS-10` owns what would make one, and no number from
that observation is written here or anywhere else in this component. What may be said is that a
native form exists and was observed to answer what the interpreter answered; what it is worth is not
a thing this ledger knows.

**A second native form, over the wide manifest, was written on 2026-09-15 and a bundle retains part of
what its stage asks, recorded as observed repository state under section 1's second category and
satisfying no milestone gate** *(added 2026-09-15; revised the same day after collection)*.
[JSD-0025](decisions/0025-the-baseline-native-form-over-the-wide-manifest.md) decides it: every unit of a
`broiler.javascript.wide` artifact emitted as x86-64 machine code, the control flow between
instructions emitted, and every instruction one call into the interpreter's own dispatch for that
instruction, with every value left in managed memory. Its exit gate is [the backend
roadmap's](roadmap.backends.md) stage `JSB-11`, whose State bullet names clause by clause what the
bundle meets and what it does not. *(Revised 2026-09-15, after collection. This paragraph read "What
the checkout holds of it on that date is four declarations in the format assembly — `JsBaselineFrame`,
`JsBaselineAbi`, `JsBaselineStatus` and `JsNativeTier` — and the rest is being written", and said that
each row below was marked `[NONE]` because no bundle retained anything about it. The code was committed
on that date and [bundle JSB-11-001](evidence/jsb-11-001/README.md) was collected from it on one
`win-x64` workstation.)* **No milestone row in section 2 moves for it**, for the reason the paragraphs
above give for the numeric form: `JS-1`, `JS-3b` and `JS-5` own the format, the lowering and the
executor, and none of their exit gates asks for an output form. The three items below are set out as
rows so that each names what it lacks. **Each is marked `[PARTIAL]` because that bundle demonstrates
some of what the stage asks of the item and names every unmet clause in its own exclusions** — none is
`[FULL]`, because no item's clauses are all met *(corrected 2026-09-15: this also read "and the System
V convention has executed nowhere", which a machine-code workflow run and a lane job on hosted Linux runners
have since made untrue: [JSC-224](roadmap.corrections.md#jsc-224))* —
and the state column is observed repository state and not a milestone state. **A `[PARTIAL]` item is
not a qualified pass: the bundle is not acceptance, one machine ran each thing once, and no human has
read a line.**

| Verdict | Item | Observed state | What the checkout holds | What is open |
|---|---|---|---|---|
| [PARTIAL] | **The baseline form: emitted units calling the interpreter's own dispatch, one instruction per call** | **In progress**, as observed repository state | The frame, ABI constants, status and tier declarations beside `JsBaselineFrame`; `JsEngine.ExecuteCore` as the interpreter's body specialised over a mode; `JsNativeActivation` and its handler step; `JsBaselineHandlers` and its table; the engine's native entry `RunNative`; the compile path through `JsCompiler.Emit`; and the x86-64 backend's baseline emitter, `JsX64BaselineEmitter`. [Bundle JSB-11-001](evidence/jsb-11-001/README.md) retains, on `win-x64`: a whole-suite conformance run in this form compared variant by variant with a bytecode run; a whole-suite bytecode run from the collected build whose merged report is byte-identical to the merge base's; the call-depth measure in both forms; the interpreter's JIT summary either side of the change; and a Native AOT publish and run of all four roots. From hosted Linux runners it also retains a whole-suite workflow run in this form under `x86-64-sysv` | Every clause that bundle names as unmet: tolerances predeclared before the runs they judge, without which the retained benchmark reports, the retained before-and-after bytecode run over named subtrees and the frame-cost measures at the merge base meet nothing; those runs taken from the collected commit; the stack reservation; each per-step instantiation's size and jump tables; the fresh-process cost; a fresh process recursing to the ceiling; the native margin; a predeclared bound for each image's growth against the merge base, which the bundle records; the interpreter audit the stage requires; the `x86-64-sysv` checks rows named as passed in a retained transcript; review |
| [PARTIAL] | **The baseline scan: the wide manifest's template tables and shape clauses** | **In progress**, as observed repository state | `JsNativeTier`, which selects a table; the baseline tables behind the tier-aware `JsNativeTemplates.For`; the tier-aware `JsNativeScan.Scan` with its shape clauses; the verifier's choice of table by manifest; rule `X2` and its witness. The bundle retains the slice compiler's closure, coverage, refusal, retained-byte, cross-convention and re-emission rows passing in JIT, trimmed and Native AOT images, and the corpus replaying with its entry for a baseline payload calling a slot no opcode takes | A refusal row for a call past the table that the transcript names as such; the verifier's reason shown on each refusal; a hand check of the retained bytes against the templates; an injection into the tree watched failing and passing after revert for rule `X2`; review |
| [PARTIAL] | **The two-forms check over the wide manifest** | **In progress**, as observed repository state | `NativeAbiChecks.TheTwoFormsAgreeOverTheWideManifest`, `ASwappedHandlerIsADefect` and `BaselineEntryPointsSurvive`; the conformance composition's native run under the wide manifest; `eng/compare-test262-forms.py`; rule `X3` and its witness. The bundle retains those rows passing under `x86-64-win64` and a whole-suite per-variant comparison of the two forms under one wall-clock allowance, across two builds and from one. It also retains the machine-code and bytecode workflow runs of the conformance suite on one commit, with every shard job inside its limit, and their per-variant comparison under the comparison script both as it stood at their commit and as widened after them; and selected lines of a pull-request lane job on a Linux runner | Every row under `x86-64-sysv` named as passed in a retained transcript, which that lane job's transcript does not print; the differences, in the workflow pair and in the comparison against a native run at a longer wall-clock allowance, that are wall-clock exhaustions in the bytecode form against another allowance's exhaustion in the native form — the comparison script admits them only as widened after the pair was seen, and the stage's gate names them in no class, so it calls them defects ([JSC-224](roadmap.corrections.md#jsc-224); section 3 of the bundle); a like-for-like comparison under a deterministic allowance; the smallest completing fuel ceiling for every program that loads nothing; review |

**2026-12-30: the three rows about the baseline form above describe code that is gone.** The owner's decision D6 of
[the native execution roadmap](../../../docs/native-execution.roadmap.md) removed the baseline form, its scan and its two-forms check, and the value form
([JSC-349](roadmap.corrections.md#jsc-349)). The rows are kept as what was observed while it stood, no row moves, and the bundles they name are as they were.

**No figure about this form is written in this ledger, and none is to be**, under update rule 10:
what the stage's bundle retains belongs to the bundle, and a reader who wants a number reads it there.

**A silently wrong answer was removed from the wide surface on 2026-09-08, recorded as observed
repository state under section 1's second category and satisfying no gate** *(added 2026-09-08)*.
Until that date the wide front end **admitted a BigInt literal and evaluated it as a Number**:
`typeof 1n` answered `"number"`, `1n === 1` answered `true`, and `9007199254740993n` answered
`9007199254740992` — an integer no reader would have any reason to doubt. It reached the armed
native path too, where `--numeric --native x86-64-win64` emitted machine code returning the same
wrong integer; `--slice` alone refused it by name. The wide parser now reads the `n` suffix the
tokenizer already leaves on the token's raw text and answers
`2104:ConstructOutsideManifest … a BigInt literal is not admitted by the declared feature manifest`.
**The refusal is restored and the value kind is not implemented** — there is still no BigInt in this
realm, and the absent-globals block below is unchanged. **This is a defect this component had
already written down and not acted on**: it is the parity roadmap's
[section 4.2](roadmap.parity.md#42-the-refusal-that-was-lost), recorded on 2026-09-06, and
[JSC-207](roadmap.corrections.md#jsc-207) carries the correction with everything it cost.

**What it cost is a fall in the pass column, and the ledger states it rather than letting the next
run state it.** Over `test/language/literals/bigint` the answer moved from **118 variants: pass 101,
fail 17, unsupported 0** to **118 variants: pass 58, fail 0, unsupported 60**, measured either side
of the change on this checkout by `eng/run-test262.py` over that subtree — a subtree somebody named,
so a fact about that subtree and not about the suite. **So the whole-suite `passed` total falls and
the wide run's `unsupported` column stops being empty**, and that is the trade this component's own
rules ask for: a refusal that names the construct is a supported answer and a plausible wrong value
is not, which is what the fourth verdict exists to say and what
[JSC-54](roadmap.corrections.md#jsc-54) and [JSC-66](roadmap.corrections.md#jsc-66) already measured
the price of reading past. **A smaller pass total that is honest beats a larger one that is not.**

**The run has been taken, and the sentence that stood here promising it is replaced by its answer**
*(replaced 2026-09-08)*. What this paragraph read a few hours earlier was *“No figure for the run
after this change exists here, because none has been taken. A fresh whole-suite run is being taken
and its totals are not known”*, and leaving that standing once the answer arrived is exactly the
stale-summary failure update rule 1 exists against. **The run is whole and it is pinned**:
`eng/run-test262.py --suite <pinned checkout> --manifest broiler.javascript.wide --jobs 14
--shards 56 --digest-cache <cache>`, against the pinned revision
`46d54f57ae3a4803c6ebc5f4625dd4b417254ed65058836732f182801e1cfe93`, taken 2026-09-08 on `win-x64`
from this working tree, with the report's coverage field reading `whole` and the report's own line
saying that this run may be retained — pinned, whole, and its verdicts account for it.
**53,469 files, 94,545 variants: pass 70,834, fail 13,315, unsupported 1,990, exhausted 60,
skipped 8,346.** Update rule 10 is the reason every one of those numbers is written with the
command, the pinned revision, the date and the runtime identifier fastened to it: a total that
travels without them is one a later reader carries forward into a tree it never described, and this
one describes 2026-09-08 on `win-x64` and nothing else.

**What moved, and against what.** The comparison is the run of 2026-09-07 taken **before** the
BigInt refusal was restored — pass 71,153, fail 14,986, unsupported 0 — and against it this run is
**319 fewer passes, 1,671 fewer failures, and 1,990 newly unsupported**. **Every one of the 1,990 is
the BigInt literal meeting a refusal that names it.** The two movements sum to exactly the newly
unsupported count, which is what one change and nothing else moving looks like; it is not a proof of
it, because two offsetting movements elsewhere would look the same from these five numbers. **The
fall in the pass column is larger than the subtree measured either side of the change**:
`test/language/literals/bigint` accounted for 43 of the 319, and the remainder is BigInt literals
sitting in files that are about something else. **The largest declared-feature rows among the
remaining failures are TypedArray, iterator-helpers, regexp-unicode-property-escapes, BigInt
(1,030), resizable-arraybuffer, SharedArrayBuffer, Symbol and Atomics** — and that BigInt row is now
tests that **use** a BigInt value reaching them from elsewhere rather than tests carrying a literal,
which is the shape a refusal at the literal would be expected to leave behind. **So the fall this
paragraph predicted above is measured rather than predicted now**, and the trade is the one this
component's rules ask for: 1,990 variants that answered plausibly-wrongly or failed silently now
meet a refusal that names the construct, and the price of that is 319 passes.

**The floor was re-based by hand, and the fact that `--admit` could not do it is the ratchet working
rather than a tool that fell short.** The floor is
[`test262-wide.floor`](../../tests/conformance/floors/test262-wide.floor); `--admit` re-bases only
when the suite revision or the manifest moved, and **neither moved here** — the engine did — so the
ratchet answered `Regressed` and refused, which is precisely what a ratchet over third-party
material is for. The re-base was therefore a deliberate hand edit rather than a tool's: the new
floor **holds** against the new run, verified by the lane's own answer that *the test262 floor
holds*; the superseded rows are retired in the file with the reason they were retired; and the
file's header now states **in writing** that a lower `passed` row is not a regression here, and why.
The component's own gate is green at the same commit — Contract 207/207, Architecture 221/221 —
which says nothing about the suite and is recorded so that no reader infers a broken tree from a
smaller pass total.

**No row's evidence column cites any of this, and the reason is the ledger's own rule rather than
caution.** [Section 4](#4-required-evidence-bundle) requires every status claim beyond `Not started`
to point to a **retained bundle** carrying identity, source, dependencies and corpus, environment,
procedure, raw results, negative controls, closure and exclusions; update rule 2 says to link that
immutable bundle and state what it demonstrated. **This is a working-tree run and no bundle has been
collected from it** — no environment record, no negative controls, no retained raw outputs, no
reviewer — so it is [section 1](#1-reading-this-ledger)'s second category, observed repository
state, dated and on one runtime identifier, and nothing more. Quietly citing it in an evidence
column would put a working-tree run where rule 2 asks for an immutable bundle, and reading a single
machine's answer as more than that is what rule 3 forbids, so this ledger states the rule out loud
rather than acting on the figures: **the figures a row here may cite are still [bundle JSW-10-001](evidence/jsw-10-001/README.md)'s,
and every one of them describes a run taken on 2026-09-05, before this change**. No byte of that
bundle is edited and nothing in it stopped being true — the checkout moved under it, which is the
ordinary way a retained figure stops describing a tree and the reason a bundle is dated. **No row
moved for any of this, no row reaches `Accepted`, no bundle retains a byte of it, and nothing here
has been read by a human.**

**A third verification layer for a native payload landed on 2026-09-08, recorded as observed
repository state under section 1's second category and satisfying no gate** *(added 2026-09-08)*.
Until that date the verifier checked a native payload's section framing, its length against a
declared ceiling, its alignment, its symbol ranges and the architecture it names, and — **only in an
image carrying the lowering** — recompiled the artifact's own bytecode with the same deterministic
backend and compared the emitted bytes. An execution-only image carries no lowering, so nothing in it
distinguished emitted code from arbitrary bytes; on 2026-09-08 that stopped being a paragraph and
became a dead process. A retained corpus row carrying **four zero bytes** as an `x86-64-Win64`
payload verified, was armed, was jumped into, and killed the process with an access violation.
[JSC-208](roadmap.corrections.md#jsc-208) records the crash and closes none of the risk behind it;
[JSC-209](roadmap.corrections.md#jsc-209) records what closed it and what it leaves open.

**What exists now.** A **template-closure scan**, in the format assembly — the assembly the lowering
and the profile already both depend on and neither may depend past — which decodes an emitted payload
against a **closed table of every instruction template this build's backends emit**, per architecture
and calling convention, each template carrying its fixed bytes and, for each variable field, the
closed set of values that field admits rather than its width. The verifier runs it **in every image**,
after the symbol-table checks and before re-emission, and refuses a payload that fails it as an
invalid artifact with an inconsistent structure, naming the blob-relative byte that failed. The
diagnostic registry gained the row and, for one revision of that file, a **fourth reachability kind**,
`check`, for a code reached from a composition root's checks lane rather than from a retained corpus
entry. **That kind was withdrawn the same day**: five retained corpus entries binding code 1625
landed, which made the clause it was defined by — *and no entry of the retained corpus does* — false
of the only row that ever claimed it, so row 1625 is a `corpus` row naming
`wide-a-native-payload-of-four-zero-bytes` and the registry rules hold it to the retained manifest in
both rejecting directions. The registry's own header records what `check` said and why it is gone,
because a reader meeting the word in a commit of 2026-09-08 needs to find out where it went.

**What it changed about a reader's trust, and the direction it did not change.** An execution-only
image's trust in an emitted payload no longer rests on provenance alone: it rests on the bytes being
**closed under a table the emitter answers to**, which is **strictly more than provenance and strictly
less than a correct generator**. A well-formed sequence of the *wrong* templates is well formed, so a
backend that emitted a multiply where the bytecode said add writes a payload the scan accepts;
re-emission equality is still the only layer that reaches the generator and is still available only
to an image carrying the lowering; and the accident the core retains as a fixture — a caller using the
wrong calling convention against a callee that was correct — is a property of a call site that no scan
of a payload can see. [The backend roadmap's JSB-5](roadmap.backends.md#jsb-5--verification-of-a-payload-that-is-code-and-what-it-cannot-catch)
states both halves in its own words, and **its exit gate is met by none of this**.

**What was observed, from this working tree, on `win-x64`, on 2026-09-08.** The slice compiler's
`--checks` lane carries rows in both directions. Every image the three backends emit for a manifest of
numeric programs is accepted by the table, with the bytes **read back out of the artifact rather than
taken from the emitter**; every template of each table is instantiated by one of those programs but
for a single x86-64 one the row names rather than tolerates; a row requires the three x86-64 frame
constants the table restates to be the convention table's; byte strings that are legal machine code
and that no backend emits — an indirect call through a register, a `syscall`, operands outside the set
their field admits, a unit that runs off its own end, a branch that leaves its unit — are refused by
name, as are a real emitted image with its last return removed and one with a branch displacement
moved; and a whole artifact of the retained corpus's own shape carrying four zero bytes is refused
**at verification** by a runtime built from the ordinary descriptor, which carries no emitter. **The
retained corpus took the four zero bytes back**: the row whose bytes JSC-208 records as mapped, armed
and jumped into is a corpus entry again, this time as a refusal at verification, with four more
entries binding the same code beside it and one passing control the scan accepts; every one of them is
host-independent, because a refusal at verification is the same refusal on every machine. The
execution-only root — the image with no backend in it — replays every entry of that corpus to its
recorded answer, twice and with no residue, which is the lane JSC-208 records as not having been run
before the change that produced the crash. The component's own gate is green at the same commit,
Contract 207/207 and Architecture 221/221.

**No row moved, and under this ledger's own rules none may.** [Section 4](#4-required-evidence-bundle)
requires every status claim beyond `Not started` to point at a retained bundle, and **no bundle
retains a byte of this**: no publish-and-run under any mode, no corpus replay collected as evidence,
no negative control watched failing and watched passing after revert, and no human has read a line.
`JS-1` owns the format, `JS-3b` the lowering and `JS-5` the executor, and **no exit gate of any of the
three asks for a verification layer**, so none of them is closer to a gate for having gained one. The
table's own limit is recorded rather than left to be found: it is a **restatement** of what the
encoders emit and not a derivation from them, so the two can drift, and the lane's closure and
coverage rows are a run rather than a proof that they have not. **No figure of any kind is carried
here, nothing here is reviewed, and no row reaches `Accepted`.**

The core's VM-7 — which admits the artifact form that document is written under — belongs to the
core's ledger and is reported there; under update rule 6 no row there advances a row here, and this
paragraph reports on nothing there.

---

## 1. Reading this ledger

**JSeal implementation observation, 2026-09-21.** JSeal slices V01-V15, F01-F22, B01-B08 (B06 its VM
half), I01, I03, I05, I07, the VM halves of I11-I12, I14-I17, the J17 upstream half, a script-goal
host route and follow-up fixes VM-FIX-A to VM-FIX-J were implemented in this working tree, each with
a validation record under `docs/evidence/jseal-*`, and decision records JSD-0026 to JSD-0034 were
proposed. Whole pinned Test262 runs of the tree held the retained floor after the second wave (pass
73553, fail 10596), the third (pass 76763, fail 8363, 2265 variants newly passing and 16 newly
failing, the latter mostly explicit-resource-management tests that are now scored rather than
skipped), the fourth (pass 77215, fail 7911, 452 newly passing and none newly failing) and the fifth
(pass 78035, fail 9061, unsupported 0, none newly failing). In the fifth, 157 previously failing
variants pass, and the 1970 variants the wide manifest had refused as `BigInt` are scored since B05
admitted it: 663 pass and 1307 fail, most of them BigInt typed arrays and DataView accessors
(B07-B08, 809), Atomics and SharedArrayBuffer (JSD-0028, 162), Intl (JSD-0027, 318) and 18
elsewhere. The floor's `unsupported` row was re-based by hand with its reason recorded in the floor
file. After the sixth (pass 80044, fail 7052) 2009 variants newly pass, mostly the BigInt typed
arrays and DataView accessors B07-B08 built, and none newly fail. After the ninth (pass 80982, fail
6114) 938 more pass - 890 of them RegExp, the Unicode property escapes F09 built on the Unicode
17.0.0 data archived for F07 - and none newly fail. After the tenth (pass 81292, fail 5804) 310 more
pass - the Unicode identifier, white-space and regex work JSD-0031 listed as later items, and the
VM-FIX-J built-in fixes - and none newly fail. This is unreviewed implementation and validation
material, not accepted milestone evidence; no milestone row advances and no decision record is
signed.

**JSP-1 tooling observation, 2026-09-20.** JSeal slice J01 extends the existing differential runner
with explicit script/module commands, engine-scoped declarations, timeout/exit/UTF-8 checks and
engine/input metadata. The [local validation record](../../../docs/evidence/jsp-1-j01/README.md)
retains Windows checks against current Broiler.JS and Node. The Windows/Linux CI job is configured
but its Linux result has not been observed; local WSL disks are unavailable. This is unreviewed
implementation/validation material, not accepted milestone evidence. JSP-1's broader N17 audit
remains open and no milestone row advances.

**JSP-8 and JSP-10 observation, 2026-09-29.** The parity roadmap's JSP-8 names the places this
component disagreed with itself, and every clause of its gate now has a change behind it in this
checkout. A top-level `for await` made the verifier refuse this component's own artifact; the
parser's record of the module body was wrong, which [JSC-229](roadmap.corrections.md#jsc-229)
diagnoses as JSW-1 asks. The `d` flag builds `indices`, a comma after a rest in a binding position
names the rest, `--slice` refuses a class static block for its class, and the usage text names the
manifests from the profile's own identities ([JSC-230](roadmap.corrections.md#jsc-230)). JSP-10's
severable clause is taken too: `Math.random` is seeded per realm from the platform's entropy source
([JSC-231](roadmap.corrections.md#jsc-231)). [Record JSP-PARITY-001](../../../docs/evidence/jsp-parity-001/README.md)
retains each change's fixture, its control and the pinned test262 subtrees either side. This is
unreviewed implementation and validation material, not accepted milestone evidence; the stages have
no owner and no milestone row advances.

**JSP-1 observation, 2026-09-29.** The absent-globals block below is no longer the only claim of
absence a rule decides. Rule N24, beside N17, reads every Markdown document under the profile's
directory, except the corrections file and the evidence bundles. It refuses a claim that a global
the realm publishes is absent, in a block, a clause or a bullet under a heading about absence. Text
a document keeps as it was written is marked with a dated span. Its first run found stale claims in
the parity and workload roadmaps, each marked or corrected in the same change
([JSC-232](roadmap.corrections.md#jsc-232)). [Record JSP-1-N24-001](../../../docs/evidence/jsp-1-n24-001/README.md)
retains that run, the rule failing against an injected stale claim, and its other controls. This is
unreviewed implementation and validation material, not accepted milestone evidence; JSP-1 has no
owner and no milestone row advances.

**JSP-10 observation, the reporting half, 2026-09-29.** Four clauses of the parity roadmap's JSP-10 have
a change behind them:
- The host's usage text states the default instruction allowance, read from the descriptor, and says
  that ordinary code reaches it, with a fixture loop that does.
- The constant pool's refusal names its ceiling and where it was met.
- Top-level `await` in a template substitution runs. It was a parser defect of the shape
  [JSC-229](roadmap.corrections.md#jsc-229) records, not a ceiling.
- The source-encoding set is stated, and a UTF-16 or UTF-32 file is refused naming its encoding
  ([JSC-233](roadmap.corrections.md#jsc-233)).

[Record JSP-10-HOST-001](../../../docs/evidence/jsp-10-host-001/README.md) retains each with its
control. The capabilities present and throwing and the allowance defaults are untouched. This is
unreviewed implementation and validation material, not accepted milestone evidence; JSP-10 has no
owner and no milestone row advances.

**JSP-3 observation, 2026-09-30.** Every family of the parity roadmap's JSP-3 exit gate has a fixture
in the host's acceptance table, and each answers as the comparison engine does, with one exception.
A class element's string name holding a legacy octal escape is refused because the specification
makes a class strict code, and the engine admits it. The repaired families:
- the legacy escapes, decoded outside strict code and refused inside it;
- a tagged template's illegal escape, cooked to `undefined` where the program was refused;
- a second `constructor` and a nested duplicate label, refused;
- `??` beside `||` or `&&`, and a line terminator before `=>`, refused naming the construct.

The strict-mode name rules, a unary operand of `**` and the dead zone in a function body already
held. `yield` and `await` as labels were refused correct programs, and are repaired
([JSC-234](roadmap.corrections.md#jsc-234)). [Record JSP-3-001](../../../docs/evidence/jsp-3-001/README.md)
retains each change's control and the pinned test262 subtrees either side. This is unreviewed
implementation and validation material, not accepted milestone evidence; JSP-3 has no owner and no
milestone row advances.

**JSP-9 observation, 2026-09-30.** The parity roadmap's catalogue of what must not be taken from the
comparison engine was re-taken against Broiler.JS at a named commit. Each entry that still holds is
declared for that engine in the differential probes' answer files, with what the language requires,
so a comparison run reports it as declared and reports it stale once it stops holding. The driver
can now declare a comparison run that fails as a whole. The poisoned global store is stated where a
comparison run is started. Entries that stopped holding, and two whose wording overstated the
language, are corrected ([JSC-235](roadmap.corrections.md#jsc-235)).
[Record JSP-9-001](../../../docs/evidence/jsp-9-001/README.md) retains the runs and their controls.
A run against Broiler.JS still reports findings outside the catalogue, not adjudicated. This is
unreviewed implementation and validation material, not accepted milestone evidence; JSP-9 has no
owner and no milestone row advances.

**JSP-4, JSP-5 and JSP-6 observation, 2026-10-03.** The clauses of the parity roadmap's JSP-4, JSP-5
and JSP-6 gates that still did not hold have a change and a fixture each:
- `apply` reads its list's length with `ToLength`; a `super[k]` read and then written converts `k`
  once, through a new instruction; `delete` converts its base with `ToObject`
  ([JSC-236](roadmap.corrections.md#jsc-236));
- `for … in` asks for each name when it reaches it; a `String` object keeps its exotic keys in the
  language's order; a keyed collection's constructor calls its own adder; a Symbol `Symbol.for` did
  not make can be held weakly ([JSC-237](roadmap.corrections.md#jsc-237));
- `Function.prototype[Symbol.hasInstance]` exists and cannot be changed; object spread and rest copy
  Symbol keys; an anonymous function takes its name from a computed key and a class field
  ([JSC-238](roadmap.corrections.md#jsc-238)).

The rest of each gate already held. [Record JSP-MECH-001](../../../docs/evidence/jsp-mech-001/README.md)
retains each change's control and the pinned test262 subtrees either side. This is unreviewed
implementation and validation material, not accepted milestone evidence; the stages have no owner
and no milestone row advances.

**JSP-7 observation, 2026-10-03.** Every item of the parity roadmap's JSP-7 gate has a change and a
fixture. The `Uint8Array` base64 and hex members and the reviver's source text are admitted; `Annex B`
is admitted whole in the script goal, its members and its three syntax features with it; `cleanupSome`
is removed; and `Error.prototype.stack` is declined by name in a new subsection of the roadmap's
section 6, which states the `Annex B` rule and names every other surface of the edition the realm
declines. A scan of the pinned edition found `Error.isError`, `WeakMap`'s `getOrInsert` pair and
`RegExp.prototype.unicodeSets` missing too, and they are present
([JSC-239](roadmap.corrections.md#jsc-239)). [Record JSP-7-001](../../../docs/evidence/jsp-7-001/README.md)
retains each change's control and the pinned test262 subtrees either side. This is unreviewed
implementation and validation material, not accepted milestone evidence; JSP-7 has no owner and no
milestone row advances.

**JSP-10 observation, 2026-10-03.** The parity roadmap's JSP-10 clauses that were still open have a
change and a fixture each. A call, a construction, a super call and a tagged template pass more than
255 arguments written out. A function with more than 255 parameters, which the verifier refused as
the host's own artifact, is refused at compile time naming the ceiling. The suspending constructors
build from source wherever `Function` does. `read`'s and `Function`'s refusals say what is true of the
realm, and the roadmap's section 13 states which host members are present and refusing, and why. The
file-order clause already held ([JSC-240](roadmap.corrections.md#jsc-240)).
[Record JSP-10-001](../../../docs/evidence/jsp-10-001/README.md) retains each change's control. The
allowance defaults stay a decision. This is unreviewed implementation and validation material, not
accepted milestone evidence; JSP-10 has no owner and no milestone row advances.

**JSD-0027 N2 and N3 observation, 2026-10-03.** The two ECMA-262 fallback defects JSD-0027 said
were owed without `Intl` have a change each. `SpecialCasing.txt` is archived beside the pinned UCD
files, `toUpperCase` and `toLowerCase` are the Unicode Default Case Conversion over generated tables
with `Final_Sigma`, the non-`u` RegExp Canonicalize reads the full upper-case mapping, and
`localeCompare` answers 0 for canonically equivalent strings. Over the pinned suite's `String`,
`RegExp`, regular-expression-literal, Annex B `RegExp` and `intl402/String` subtrees, 18 variants
moved from failing to passing and none moved back; every case-mapping and `localeCompare` case that
still fails there is an `intl402` one ([JSC-242](roadmap.corrections.md#jsc-242)). This is unreviewed
implementation and validation material, not accepted milestone evidence; no milestone row advances.

**RegExp modifiers observation, 2026-10-03.** The pinned edition's modifier groups,
`(?ims-ims:...)`, which the matcher refused as an invalid group without the profile declining them,
set the `i`, `m` and `s` flags for their body, with the edition's early errors. Over the pinned
suite's `RegExp`, regular-expression-literal and Annex B `RegExp` subtrees, 140 variants moved from
failing to passing and none moved back ([JSC-244](roadmap.corrections.md#jsc-244)). This is
unreviewed implementation and validation material, not accepted milestone evidence; no milestone row
advances.

**Phase F1 observation, 2026-10-03.** The first three batches of roadmap
[section 26](roadmap.delivery.md#26-the-road-to-a-full-featured-profile)'s phase F1 have a change each.
They cover the library, the parser and four semantics, and over the whole pinned suite 182 variants
moved from failing to passing ([JSC-252](roadmap.corrections.md#jsc-252) to
[JSC-254](roadmap.corrections.md#jsc-254)). Two moved back and were repaired before the entries
were written. What F1 still owes is named in those entries' last sections and in section 26. This
is unreviewed implementation and validation material, not accepted milestone evidence; no milestone
row advances. *(Amended 2026-10-04: a fourth change,
[JSC-255](roadmap.corrections.md#jsc-255), honours JSON modules and repairs three namings and
renderings; 22 more variants moved from failing to passing and none moved back. A fifth,
[JSC-256](roadmap.corrections.md#jsc-256), adds proper tail calls to the bytecode form and repairs
a staging batch; 54 more moved and none moved back. A sixth,
[JSC-257](roadmap.corrections.md#jsc-257), adds the legacy `caller` and `arguments` and ends the
runner's hang; 35 more moved, none moved back, and a whole run now finishes on its own. A
seventh, [JSC-258](roadmap.corrections.md#jsc-258), repairs six evaluation-order and completion
gaps; 22 more moved. The F1 failures that remain each need an instruction the format lacks, are a
declared limit, or belong to F3 and later, and that entry names them.)*

**Phase F3 observation, 2026-10-04.** The artifact carries each function's source text in an
optional section under the proposed [JSD-0037](decisions/0037-the-source-text-section.md), and
`Function.prototype.toString` answers it; a built-in, a bound function and a host function keep the
NativeFunction form ([JSC-259](roadmap.corrections.md#jsc-259)). Every variant of
`test/built-ins/Function/prototype/toString` passes, and over the whole pinned suite 18 variants
moved from failing to passing and none moved back. `Error.prototype.stack`, F3's other delivery,
is still absent. This is unreviewed implementation and validation material, not accepted milestone
evidence; no milestone row advances. *(Amended 2026-10-04: a WeakMap's values now live on their
keys, so a collection over a 99,999-link chain no longer stalls the process; the
`host-gc-required` tests are still skipped ([JSC-260](roadmap.corrections.md#jsc-260)).)*
*(Amended 2026-10-04: F3's other delivery is in the tree. Every error has an own `stack` accessor
in V8's shape under the proposed [JSD-0038](decisions/0038-the-error-stack.md), captured from the
running frames and placed by the position table; `runs/an-error-has-no-stack.js` is replaced and
roadmap section 6's two F3 rows have left the table ([JSC-261](roadmap.corrections.md#jsc-261)).
Each clause of F3's exit gate is observed to hold; both records are unsigned, so no milestone row
advances.)*

**Phase F2 observation, 2026-10-04.** The RegExp `v` flag runs: set operations, nested classes,
string literals and the seven properties of strings, generated from two emoji files archived under
rule N22, with the edition's case folding under `vi`. Its three exit-gate subtrees pass all 308 of
their variants, the early error naming the flag is gone, and over the RegExp-reading subtrees 282
variants moved from failing to passing and none moved back
([JSC-262](roadmap.corrections.md#jsc-262)). The identity `broiler.javascript.regexp` is not minted.
This is unreviewed implementation and validation material, not accepted milestone evidence; no
milestone row advances.

**Phase F4 observation, 2026-10-04.** A composition may turn on JSD-0029's host-drained sweep, and the
CLI and the conformance runner do: a `FinalizationRegistry`'s callbacks arrive as ordinary jobs at a
host's `#drain-jobs` or `#step-jobs`, never from a finalizer and never inside a script. Seven checks
hold the model through its eligibility seam, a fixture shows callbacks arriving at the CLI's drain, and
rule N25 passes ([JSC-263](roadmap.corrections.md#jsc-263)). The rewritten `Security=High` falsifier
line awaits the owner's review. This is unreviewed implementation and validation material, not
accepted milestone evidence; no milestone row advances.

**Phase F5 observation, 2026-10-04.** An engine holds several realms. The well-known Symbols and the
`Symbol.for` registry are the engine's, every function carries its realm and runs in it, and
`$262.createRealm` builds a second realm on the same engine, charged to the same allowance, telling
a composition's host surface through a view of its own; rule N26 keeps a captured realm out of the
tree. The suite's `cross-realm` cases score on what they measure, and every one outside phases F6 and
F7 passes ([JSC-264](roadmap.corrections.md#jsc-264), proposed
[JSD-0039](decisions/0039-a-second-realm-on-one-engine.md)). `ShadowRealm` followed behind
`broiler.javascript.shadowrealm`, admitted only with the dynamic surface: all 124 scored variants of
`test/built-ins/ShadowRealm` pass, and JSD-0030's policy-isolation cases are host-surface checks
([JSC-265](roadmap.corrections.md#jsc-265), proposed
[JSD-0040](decisions/0040-admitting-shadowrealm.md)). This is unreviewed implementation and
validation material, not accepted milestone evidence; no milestone row advances.

**Phase F6 observation, 2026-10-04.** `SharedArrayBuffer` and `Atomics` are built for one agent behind
`broiler.javascript.shared`, admitted only with the binary surface, and left the ledger's
`absent-globals` block in the same change. `test/built-ins/SharedArrayBuffer` passes all 208 of its
variants, and `ArrayBuffer`, `DataView`, `TypedArray` and `TypedArrayConstructors` have no failing
variant; every one of the 224 failing variants under `test/built-ins/Atomics` starts a second agent,
which is the phase's next slice ([JSC-266](roadmap.corrections.md#jsc-266), proposed
[JSD-0041](decisions/0041-shared-memory-in-one-agent.md)). This is unreviewed implementation and
validation material, not accepted milestone evidence; no milestone row advances.
*(Amended 2026-10-04: the next slice is in the tree. A second agent is a runtime its host starts,
holding a fixed-length block through `JsHostRealm.ShareBlock` and `AdoptBlock`; the conformance
runner's `$262.agent` starts real agents and scores the `CanBlockIsFalse` files, and
`test/built-ins/Atomics` passes all 752 of its scored variants
([JSC-267](roadmap.corrections.md#jsc-267), proposed [JSD-0042](decisions/0042-a-second-agent.md)).
An array-length truncation that walked every index between the two lengths now visits only the
indices the array holds ([JSC-268](roadmap.corrections.md#jsc-268)). No milestone row advances.)*

**Phase F7 observation, 2026-10-04.** `Intl` is built where a composition admits
`broiler.javascript.intl` and hands over its data, and left the ledger's `absent-globals` block in
the same change. The CLDR 48.2.0 tables are generated into an assembly of their own,
`Broiler.VM.Profile.JavaScript.Intl`, which the profile reads through `IJsIntlData` and does not
reference. Rule N28 holds the 325,646 bytes of table data to the generator under a provisional
512 KiB bound. Only the slice-compiler and conformance roots reference it. `Intl.Collator` orders
both UCA CollationTest files and the retained German and English orderings as ICU 77.1 does, and
`localeCompare` routes through it. Under `test/intl402`, 312 of 4,418 variants pass, against 50,
with none moving back; `Collator` passes 124 of its 130. Over the whole pinned suite 85,242 of 95,058
variants pass. Six moved to failing: three `test/staging/sm` files whose `Intl` half needs a constructor
of a later slice and which passed only while `Intl` was absent
([JSC-269](roadmap.corrections.md#jsc-269), proposed
[JSD-0043](decisions/0043-intl-data-boundary-and-collation.md)). This is unreviewed implementation and
validation material, not accepted milestone evidence; no milestone row advances.

**Conformance-host observation, a timer that waits, 2026-10-05.** The one variant whose verdict
depended on timing, `Atomics/waitAsync/no-spurious-wakeup-on-add.js`, depended on it because the
suite's `setTimeout` stand-in spins on the clock and every spin allocated. The conformance host now
supplies a `setTimeout` that waits without spinning, a harness check holds its cost under a small
live-byte ceiling that the spin exceeds, and a whole run with it differs from bundle JS-10-003's in that
variant alone, now passed, holding the floor ([JSC-288](roadmap.corrections.md#jsc-288)). This is
unreviewed implementation and validation material, not accepted milestone evidence.

**Phase F9 observation, slices R3 and R4, packages, the release candidate and the gate,
2026-10-05.** A pristine consumer of the JavaScript packages restores and runs from a local feed with
upstream unreachable, rolls back to `0.1.0-preview.5` as published and forward again, and runs as
Native AOT - bundle [JS-10-002](evidence/js-10-002/README.md) - and the family's four packages are
frozen in a [baseline](packages.md) rule N37 holds in both directions. Four whole release-candidate
runs from one clean commit - bundle [JS-10-003](evidence/js-10-003/README.md) - retain each
manifest's and form's totals, failure manifest and effective limit vector; the bytecode floor holds,
and the native floor, set in another calling convention, was not compared. The release gate reads
gates 1 to 13 and **refuses**, naming each blocker in its [register](release-gate.md), which rule N38
holds to it; it counts a human decision only from a unit's own line. Proposed
[JSD-0061](decisions/0061-packages-consumers-and-the-release-candidate.md) and
[JSD-0062](decisions/0062-the-release-gate-that-refuses.md);
[JSC-287](roadmap.corrections.md#jsc-287). This is unreviewed implementation and validation
material, not accepted milestone evidence.

**Phase F9 observation, slice R2, the support table drafted, 2026-10-05.** The profile's support
table, [`docs/support.md`](support.md), is written in full and **not issued**, under proposed
[JSD-0060](decisions/0060-the-support-table-drafted.md): the identity cells release gate 1 names, the
varying and fixed surfaces, the manifests, what a program meets where a capability is absent with the
`WebAssembly` host-object surface first, the amendment register's state, the extraction gate's state,
the declared defaults, the RIDs - none claimed - the packages, the operational holders - six vacant -
and the suppressions, none. Rules N34, N35 and N36 hold it to the checkout with six witnesses. Drafting
found three statements stale and amended them: roadmap section 9's `Intl` and `Temporal` rows, this
ledger's RID count, and its "no measurement exists" ([JSC-286](roadmap.corrections.md#jsc-286)). This
is unreviewed implementation and validation material, not accepted milestone evidence.

**Phase F9 observation, slice R1, the measurement lane, 2026-10-05.** Phase F9 is planned under
proposed [JSD-0059](decisions/0059-the-release-under-the-mvp-programme.md), which separates what its
slices build from what the MVP programme leaves to the owner and a named human. Its first slice stands
up the measurement lane JS-10 owns: measurement children in the conformance root, a collection script
that writes an immutable manifest first and checks each child's effective configuration, and bundle
[JS-10-001](evidence/js-10-001/README.md), whose four figures - verification at 40.2643 and 49.1986 ns
per byte, a cold start at 276,954,782.8 and 4,485,046.9 ns, on the JIT and Native AOT arms - each
resolve above their A/A lanes. The profile's [baseline register](baselines.md) quotes them and rule
N33 holds it to the bundle in both directions. JS-10 is `In progress`
([JSC-285](roadmap.corrections.md#jsc-285)). This is unreviewed implementation and validation
material, not accepted milestone evidence.

**Phase F8 observation, slice T5, the zones' names, 2026-10-05.** `Intl.DateTimeFormat` names an
IANA zone as ICU does - its own or its metazone's specific and generic names, a standard name where
the zone keeps no daylight time, a partial location or a location name otherwise - under proposed
[JSD-0058](decisions/0058-time-zone-names.md), over CLDR 48's `metaZones.json` and `primaryZones.json`,
archived under rule N27, and the names slice I3 archived. The time zone tables keep the rearguard
daylight flag. The repository owner raised the data budget to 832 KiB; the data is 841,145 bytes. A
retained dataset of 2,713 lines agrees with the reference polyfill on 2,438, the 275 others named:
17 of Node's spaces and 258 of CLDR 48's data, which a build with CLDR 47's files answered as the
polyfill does. `test/intl402/Temporal` passes all 3,982 scored variants and `test/built-ins/Temporal`
all 9,176, so F8's exit gate is met; no variant scored before moves back. Over the whole pinned suite
100,368 of 101,723 variants pass ([JSC-284](roadmap.corrections.md#jsc-284)). This is unreviewed implementation and validation
material, not accepted milestone evidence; no milestone row advances.

**Phase F8 observation, slice T4, the formatter's calendars, 2026-10-05.** `Intl.DateTimeFormat`
resolves and writes every calendar of the Intl era and month code proposal's Table 1, and
`Intl.supportedValuesOf("calendar")` lists the sixteen, under proposed
[JSD-0057](decisions/0057-intl-datetimeformat-in-the-cldr-calendars.md). Each date's fields are the
calendar's Temporal fields; its names and patterns are CLDR 48's, from eleven `cldr-cal-*-full`
packages and `ca-generic.json` archived under rule N27 and generated as layers over each language's
Gregorian data; the data is 761,598 bytes. A retained dataset of 5,951 lines agrees with the
reference polyfill on 4,556 lines, the 1,395 others named, 1,386 of them CLDR 48's era names against
the CLDR 47 the polyfill's ICU reads. `test/intl402/DateTimeFormat` passes 478 of 488,
`test/intl402/Temporal` 3,980 of 3,982 and `test/intl402/Intl` all 132; no variant scored before
moves back. Over the whole pinned suite 100,364 of 101,723 variants pass, 40 more
([JSC-283](roadmap.corrections.md#jsc-283)). F8's exit gate still waits on a zone's long
name, which needs CLDR's metazones. This is unreviewed implementation and validation material, not
accepted milestone evidence; no milestone row advances.

**Phase F8 observation, slice T3, the CLDR calendars, 2026-10-05.** `Temporal` reckons in every
calendar of the Intl era and month code proposal's Table 1 - eras, month codes, leap months, reference
years, addition and difference as its section 4.1 states them - under proposed
[JSD-0056](decisions/0056-temporal-in-the-cldr-calendars.md). The Chinese, Korean and Umm al-Qura
years and the Persian corrections are ICU4X's, from two crates archived under the new rule N31 and
generated into the Intl data assembly under the new rule N32; the data is 679,058 bytes. A retained
dataset of 3,999 lines agrees with the reference polyfill on 3,929 lines, the 70 others named where
ICU4C and ICU4X disagree, and with ICU4X on all 2,055 of its conversions. With the `Intl.Era-monthcode`
flag scored, `test/built-ins/Temporal` passes all 9,176 scored variants and `test/intl402/Temporal`
3,962 of 3,982; no variant scored before moves back. Over the whole pinned suite 100,324 of 101,723
variants pass, 3,386 more, and the 12 newly scored that fail are the formatter's calendars
([JSC-282](roadmap.corrections.md#jsc-282)).
`Intl.DateTimeFormat` does not yet write these calendars, a divergence the record declares. This is
unreviewed implementation and validation material, not accepted milestone evidence; no milestone row
advances.

**Phase F8 observation, slice T2, Intl over Temporal, 2026-10-05.** `Intl.DateTimeFormat` formats
Temporal objects as the proposal amends ECMA-402, each type in its own format and a plain value at
UTC, and every Temporal type's `toLocaleString` is ECMA-402's, under proposed
[JSD-0055](decisions/0055-intl-over-temporal-objects.md). The `iso8601` calendar is resolved and
formatted from CLDR's `common/main/root.xml`, archived under rule N27; the data is 677,100 bytes. A
retained dataset of 1,233 formattings agrees with the reference polyfill on ICU 77.1 on 1,150 lines,
the 83 others named. `test/intl402/Temporal` passes 598 of 930 variants, and 244 variants across
`test/intl402`, `test/built-ins/Date` and `test/built-ins/Temporal` move to passing with none moving
back. Over the whole pinned suite 96,938 of 100,180 variants pass, and every other variant keeps its
verdict ([JSC-281](roadmap.corrections.md#jsc-281)). This is unreviewed implementation and validation
material, not accepted milestone evidence; no milestone row advances.

**Phase F8 observation, slice T1, `Temporal`, 2026-10-05.** `Temporal` is published under proposed
[JSD-0054](decisions/0054-temporal-in-the-iso-and-gregorian-calendars.md): its eight types,
`Temporal.Now` and `Date.prototype.toTemporalInstant`, in the ISO 8601 and Gregorian calendars, over
the archived time zones. The identity `broiler.javascript.temporal` is minted, admitted only with
Intl and BigInt, and the suite's `Temporal` flag is scored. The name left the `absent-globals` block,
which is now empty. A retained dataset of 1,629 operations agrees with the proposal's reference
polyfill on every line. `test/built-ins/Temporal` passes all 9,156 scored variants.
`test/intl402/Temporal` passes 464 of 930: the others need Intl over Temporal objects (T2) or the
calendars beyond ISO and Gregorian (T3), as do the 108 failing `Intl.DateTimeFormat` variants that
claim the flag elsewhere. Over the whole pinned suite 96,694 of 100,180 variants pass, and every
variant scored before keeps its verdict ([JSC-280](roadmap.corrections.md#jsc-280)). This is unreviewed
implementation and validation material, not accepted milestone evidence; no milestone row advances.

**Phase F8 observation, the time zone data, 2026-10-05.** The repository owner chose to start
phase F8 by archiving and pinning the IANA Time Zone Database, which answers JSD-0027's decision (d).
tzdb 2026e is archived under the new rule N29. Its zones are compiled as `zic` compiles them, for
offsets only, into tables the new rule N30 holds, in the Intl data assembly. A prototype of the
compiler gave `zic`'s offsets for every identifier from 1800 to 2500. The data is 670,742 bytes,
115,690 under the budget. `Intl.DateTimeFormat` now accepts every IANA name and resolves it to CLDR's
IANA primary identifier. `supportedValuesOf` lists the 445 primary identifiers, and `getTimeZones`
answers `zone.tab`'s zones. A retained dataset of all 597 names at eight instants agrees with ICU 77.1
on 559 of 610 lines, the 51 others named. test262 scores as before, every variant of the whole pinned
suite with the same verdict, since the cases that format IANA zones also take Temporal objects. Temporal's admission is drawn at proposal revision `e8cc03fc`, and
the global is not built ([JSC-279](roadmap.corrections.md#jsc-279), proposed
[JSD-0053](decisions/0053-time-zone-data-and-temporal-admission.md)). This is unreviewed
implementation and validation material, not accepted milestone evidence; no milestone row advances.

**Phase F7 observation, slice I4's `Intl.DisplayNames`, 2026-10-05.** The repository owner set the
Intl data budget at 768 KiB, JSD-0027's decision (c), and rule N28 holds it in place of the
provisional bound. `Intl.DisplayNames` is built as the current ECMA-402 draft states it, in all six
types, over CLDR's locale display names from a fifth CLDR package the archive gained under N27. A
language is composed as ICU composes it. The retained German and English display names agree with
ICU 77.1 on 759 of 823 lines; the 64 others are named. The data is 572,024 bytes, 214,408 under the
budget. `test/intl402/DisplayNames` passes all 114 scored variants and `test/intl402/Intl` all 130.
Over the whole pinned suite 87,022 of 95,058 variants pass, 115 more, and none failed newly. Every
constructor of slice I4 is built, and phase F7's exit gate is met
([JSC-278](roadmap.corrections.md#jsc-278), proposed
[JSD-0052](decisions/0052-intl-displaynames.md)). This is unreviewed implementation and validation
material, not accepted milestone evidence; no milestone row advances.

**Phase F7 observation, slice I4's `Intl.DurationFormat`, 2026-10-05.** `Intl.DurationFormat` is
built as the current ECMA-402 draft states it, in every style and per-unit option. It writes over the
profile's own number and list formats, its fractions exact. A unit lookup of the number format is
corrected to fall back within a width as ICU does. The retained German and English durations agree
with ICU 77.1's flagged implementation on 362 of 553 lines. The 191 others are named: where Node's
earlier stage departs from the draft, where CLDR 48 changed German patterns, and `arab`'s symbols.
`test/intl402/DurationFormat` passes 208 of 210 scored variants, and the failing ones need Serbian.
Over the whole pinned suite 86,907 of 95,058 variants pass, 206 more, and none failed newly
([JSC-277](roadmap.corrections.md#jsc-277), proposed
[JSD-0051](decisions/0051-intl-durationformat.md)). This is unreviewed implementation and validation
material, not accepted milestone evidence; no milestone row advances.

**Phase F7 observation, slice I4's `Intl.Segmenter`, 2026-10-04.** `Intl.Segmenter` is built as the
current ECMA-402 draft states it, by grapheme, word and sentence. It uses UAX #29's default rules over
break tables generated into the Intl data assembly from six UCD files the archive gained under rule
N22. Every line of the three pinned UAX #29 conformance files passes. The retained segments agree with
ICU 77.1 but for 2 lines, where ICU's dictionary joins Japanese words. `test/intl402/Segmenter`
passes 154 of 158 variants, and the failing ones need Serbian. Over the whole pinned suite 86,701 of
95,058 variants pass, 151 more, and none failed newly. The generated data is 503,669 bytes,
20,619 under the provisional bound ([JSC-276](roadmap.corrections.md#jsc-276), proposed
[JSD-0050](decisions/0050-intl-segmenter.md)). This is unreviewed implementation and validation
material, not accepted milestone evidence; no milestone row advances.

**Phase F7 observation, slice I4's `Intl.RelativeTimeFormat`, 2026-10-04.** `Intl.RelativeTimeFormat`
is built as the current ECMA-402 draft states it, in every style and numeric option. It writes its
numbers with its own number format and chooses its patterns with its own plural rules, over the CLDR
relative time data slice I3 archived. The retained German and English relative times agree with ICU
77.1 on every line but 96, each named with the clause ICU's answer departs from.
`test/intl402/RelativeTimeFormat` passes 148 of 160 variants, and the failing ones need Polish. Over
the whole pinned suite 86,550 of 95,058 variants pass, 154 more, among them the last two
`test/staging/sm` files JSC-269 records, and none failed newly. The generated data is 483,743 bytes,
40,545 under the provisional bound
([JSC-275](roadmap.corrections.md#jsc-275), proposed
[JSD-0049](decisions/0049-intl-relativetimeformat.md)). This is unreviewed implementation and
validation material, not accepted milestone evidence; no milestone row advances.

**Phase F7 observation, slice I4's `Intl.ListFormat`, 2026-10-04.** `Intl.ListFormat` is built as
the current ECMA-402 draft states it, in every type and style, over CLDR list patterns from a package
the archive gained under rule N27. The retained German and English lists agree with ICU 77.1 on every
string. 36 parts lines differ, where ICU leaves out an empty element that the draft keeps.
`test/intl402/ListFormat` passes 154 of 162 variants, and the failing ones need Spanish. Over the
whole pinned suite 86,397 of 95,058 variants pass, 158 more, and none failed newly
([JSC-274](roadmap.corrections.md#jsc-274), proposed
[JSD-0048](decisions/0048-intl-listformat.md)). This is unreviewed implementation and validation
material, not accepted milestone evidence; no milestone row advances.

**Phase F7 observation, slice I4's `Intl.PluralRules`, 2026-10-04.** `Intl.PluralRules` is built as
the current ECMA-402 draft states it, cardinal and ordinal, with every digit option and notation. It
rounds as the number format rounds and selects by CLDR's rules, the ordinal ones gained under rule
N27. The retained German and English plural categories agree with ICU 77.1 on every line but 123,
each named with the clause ICU's answer departs from. `test/intl402/PluralRules` passes 78 of 82
scored variants, and the failing ones need locales the data lacks. Over the whole pinned suite
86,239 of 95,058 variants pass, 74 more. None failed newly, and 9 `Atomics.waitAsync` variants ran out
of live bytes on the machine the run moved to, as the previous binary does there
([JSC-273](roadmap.corrections.md#jsc-273), proposed
[JSD-0047](decisions/0047-intl-pluralrules.md)). This is unreviewed implementation and validation
material, not accepted milestone evidence; no milestone row advances.

**Phase F7 observation, slice I4's `Intl.Locale`, 2026-10-04.** `Intl.Locale` is built as the
current ECMA-402 draft states it: any well-formed tag, every option, the twelve accessors,
`maximize` and `minimize` by UTS #35, and the seven information methods over CLDR week, script and
hour cycle data the archive gained under rule N27. The locale core's likely subtags and attribute
order are corrected to UTS #35. The retained Locale dataset agrees with ICU 77.1 on every line but
150, each named with its reason. `test/intl402/Locale` passes all 218 scored variants, and all of
`test/intl402` passes 1,242. Over the whole pinned suite 86,174 of 95,058 variants pass, 228 more,
and none moved back ([JSC-272](roadmap.corrections.md#jsc-272), proposed
[JSD-0046](decisions/0046-intl-locale.md)). This is unreviewed implementation and validation
material, not accepted milestone evidence; no milestone row advances.

**Phase F7 observation, slice I3, 2026-10-04.** `Intl.DateTimeFormat` is built for the Gregorian
calendar with every component, both styles, the four hour cycles and ranges, its patterns chosen by
a port of ICU's pattern generator and interval formats over CLDR calendar data the archive gained
under rule N27. The `Date.prototype.toLocale*` methods go through it, and `Intl.supportedValuesOf`
answers its six keys. The time zones are UTC, offset strings and IANA's `Etc/GMT` offsets; no other
name is admitted. The retained German and English dates agree with ICU 77.1 on every line but 352,
each named with its reason. `test/intl402/DateTimeFormat` passes 326 of 350 scored variants, and
the failing ones need another calendar, the `ja` locale or the `arab` decimal separator. Over the
whole pinned suite 85,946 of 95,058 variants pass, 410 more, and none moved back
([JSC-271](roadmap.corrections.md#jsc-271), proposed
[JSD-0045](decisions/0045-intl-datetimeformat.md)). This is unreviewed implementation and validation
material, not accepted milestone evidence; no milestone row advances.

**Phase F7 observation, slice I2, 2026-10-04.** `Intl.NumberFormat` is built with every style,
notation and option of the current ECMA-402 draft, over CLDR number, currency, unit and plural data
the archive gained under rule N27. `Number`, `BigInt`, `Array` and `TypedArray` `toLocaleString` go
through it. Values are exact decimals. The retained German and English numbers agree with ICU 77.1 on
every line but 24, each named with the clause ICU's answer departs from. `test/intl402/NumberFormat`
passes 280 of 324 scored variants, and the failing ones expect `ja-JP`, `ko-KR`, `zh-TW`, `en-IN` or
`DateTimeFormat`. Over the whole pinned suite 85,538 of 95,058 variants pass, 296 more, and none moved
back ([JSC-270](roadmap.corrections.md#jsc-270), proposed
[JSD-0044](decisions/0044-intl-numberformat.md)). This is unreviewed implementation and validation
material, not accepted milestone evidence; no milestone row advances.

**Conformance defects observation, 2026-10-03.** Six defects outside every declined surface have a
change each:
- the tokenizer reads a `/` by what its bracket closed;
- a `for … in` lexical binding is fresh each turn, with its head in the dead zone;
- a key deleted and defined again goes last;
- a property key may convert to a Symbol;
- `bind`'s `length`, the immutable `Object.prototype`, the `__proto__` setter and the native
  rendering follow the edition;
- a labelled function or an async function is refused as a nested statement.

Over the whole pinned suite, against the whole run that held the floor, 353 variants moved from
failing to passing and none moved back; 208 of them are the `with` and RegExp modifier changes that
run predates ([JSC-245](roadmap.corrections.md#jsc-245) to
[JSC-250](roadmap.corrections.md#jsc-250)). This is unreviewed implementation and validation
material, not accepted milestone evidence; no milestone row advances.

**JSP-2 observation, 2026-10-03.** The parity roadmap's JSP-2 clauses that were still open have a
change each. The source corpus retains the slice surface's refusal of a BigInt literal, an acceptance
row asks the type half's whole list, and `--check` under both narrow manifests refuses the literal by
name ([JSC-241](roadmap.corrections.md#jsc-241)).
[Record JSP-2-001](../../../docs/evidence/jsp-2-001/README.md) retains a control for each half. This
is unreviewed implementation and validation material, not accepted milestone evidence; JSP-2 has no
owner and no milestone row advances.

Four categories must remain distinct, and conflating any two of them is how an unfounded claim
gets recorded:

- **Plan** is proposed scope, sequencing, ownership, or an exit gate in `roadmap.md`. It is not
  implementation evidence and not validation evidence.
- **Observed repository state** is a reviewable fact about the current checkout — for instance
  that this component contains no project file. It can explain a status; it cannot satisfy a
  future implementation, contract, conformance, Native AOT, or release gate.
- **Accepted evidence** is an immutable, reviewable bundle that identifies the exact sources and
  gate, records the executed commands and environment, retains their outputs, and demonstrates
  every part of the objective exit gate. Only accepted evidence may advance a milestone to
  `Accepted`.
- **Inherited material** is anything copied from the seed. It carries **no status of its own**.
  A copied file is unvalidated and unreviewed in this component on the day it lands, however long
  it has existed elsewhere.

A fifth thing is deliberately **not** a category here. **A correction to the plan is not evidence
and does not appear in this ledger's tables.** When implementation invalidates, rejects or
re-scopes something the roadmap said, the roadmap is edited and
[the corrections and rejections](roadmap.corrections.md) record what it said before — a change of
*plan*, never a change of *state*. A milestone whose scope was corrected has moved no row here,
and a row here moves only on evidence.

**Work in other components is not this component's evidence.** In particular, no conformance
result, benchmark, measurement, review decision, or Native AOT sample produced by the legacy
JavaScript engine component or by the Broiler.VM core establishes anything here, and no gate in
this ledger may cite one. That rule is not a courtesy to the fork; it is what makes a number in
this file mean something.

**This document is under the host component's review-document rules, and was not until JS-3a.**
Those rules built their corpus from the host's own `docs/` and this ledger lives elsewhere, so the
clauses that exist because a reviewer reads these documents — no citation of a source line number,
a closed mark vocabulary, every cited exclusion defined — governed a ledger a profile reviewer
never opens and not this one.
[JSD-0010](decisions/0010-which-review-rules-govern-this-profiles-documents.md) closes that, and
records the two clauses that still do not reach this profile's bundles and what would close each.
**Section 2's mark table is this document family's legend**, read by the rule rather than restated
by it.

**One consequence for earlier evidence, stated rather than left to be inferred.** The architecture
suite now reads more documents than it did, so a suite total collected before JS-3a is a total over
a different test corpus. Bundles [JS-0-001](evidence/js-0/README.md) and
[JS-1-001](evidence/js-1/README.md) are unaffected in what they demonstrate — no rule either of
them cites changed — but each `suite.log` is a run of a suite that did not read this ledger.

### Status vocabulary

| State | Meaning |
|---|---|
| `Not started` | No milestone-owned implementation or accepted gate evidence has been recorded. Planning text does not change this state. |
| `In progress` | Milestone-owned work or evidence collection has begun, but the objective exit gate has not been accepted. The ledger must link its working evidence and list every open gate condition. |
| `Blocked` | Work has a named external dependency that prevents the next action. The blocker, its holder, and its unblock condition must be recorded. **Lack of scheduling is not a blocker; an unaccepted upstream contract is.** |
| `Accepted` | Every objective exit condition has an immutable evidence bundle and an owner and reviewer decision recorded here. Partial success cannot use this state. |
| `Superseded` | A dated decision replaced the milestone or gate. The replacement and the decision record must be linked; evidence history is retained. |

---

## 2. Current milestone status

The leading column is an **evidence verdict** — the author's mark about what a row's retained
evidence shows. It is not a reviewer's finding and not a change of state.

**This table is this document family's mark legend, and rule H1 reads it.** The vocabulary is
closed and has three members; a mark used anywhere in this profile's review documents that this
table does not publish is a rule violation, and so is a mark from the component's own nine-member
legend — the two vocabularies say different things and a reader must not have to guess which one
a mark came from. [JSD-0010](decisions/0010-which-review-rules-govern-this-profiles-documents.md)
records the split.

| Mark | Meaning |
|---|---|
| `[NONE]` | The row has retained evidence of no kind. |
| `[PARTIAL]` | The row has a retained bundle that demonstrates some of its exit gate, with every unmet clause named in the bundle's own exclusions. **A `[PARTIAL]` row is not a qualified pass.** It is a row whose gate is open, and the named clauses are what is open. |
| `[FULL]` | The row's bundle demonstrates every exit-gate clause. It is still not `Accepted`: acceptance additionally needs an owner and a reviewer decision, which nothing here has. |

Nine rows are `[PARTIAL]` and the remaining three are `[NONE]`. **Two moved on 2026-09-05**, when the workload programme retained [bundle JSW-10-001](evidence/jsw-10-001/README.md): `JS-7` and `JS-8` had read `Not started` while the suspension families and all four guest-load shapes were built and exercised by a third-party corpus, which is the row going stale in the direction this ledger's update rule 1 exists against.

**The milestone set changed on 2026-08-31 and this table now carries the new shape.** What was one
`JS-3` is now `JS-3a` and `JS-3b`, split by dependency rather than by size: the conformance harness
needs a scoring target and not a copied front end, so leaving it fused put this component's only
external correctness signal behind both of the blockers in section 3 when it needed to be behind
neither. Twelve rows, not eleven. Nothing is accepted under either shape, so the split changes no
evidence claim — it changes what a reader is told is schedulable today. The split is recorded as
[JSC-15](roadmap.corrections.md#jsc-15) and the delivery file carries the same shape.

| Verdict | Milestone | State | Current evidence | Immediate evidence-producing action |
|---|---|---|---|---|
| [PARTIAL] | **JS-0 — boundary, placement, identity, assurance floor** | **In progress** | [Bundle JS-0-001](evidence/js-0/README.md): Release build of the whole solution with 0 warnings; the whole suite green; the assurance gate green and the assurance **release** mode refusing while naming each blocking declaration individually; **8 negative controls, each failing the suite when injected and passing after revert**; the candidate seed identity re-derived and matching on all four revisions. Seven decision records, [JSD-0001](decisions/0001-placement-identity-and-assembly-topology.md) through [JSD-0007](decisions/0007-cross-profile-position-and-amendment-grading.md). Rules N1–N4 registered Active with nine witness inputs. | **One exit-gate clause is open; the other was discharged at JS-3a.** (1) **Open**: the two-profile catalog test's `eval`-refusal half needs guest loads and is carried to JS-8. Its descriptor half was discharged at JS-1 in both directions. (2) **Discharged 2026-08-31** by rule N10 and bundle JS-3A-002: the family's public surface is frozen in a baseline of its own, described from the build output without loading anything, and compared in both directions. [JSD-0012](decisions/0012-the-profile-api-baseline-and-where-its-clause-lives.md) records why the clause was re-homed to JS-3a rather than left at JS-3b. **Discharged is not accepted**: JS-0 still needs a reviewer decision that nobody has made. |
| [PARTIAL] | **JS-1 — the whole contract loop on a narrow slice** | **In progress** | [Bundle JS-1-001](evidence/js-1/README.md). `broiler.javascript.slice` is minted and format version 1 defined, carrying framed sections, a tagged constant pool, fixed instruction boundaries, **exception regions and suspension targets reserved and refused**, a canonical position table and declared maxima checked before use. All seven core-facing types are implemented. The descriptor is filled in one full-arity construction, admitted by a catalog, and **four named negative cases each provoke a refusal**. **All five verifier outcomes** are produced by named entries of a 51-entry retained corpus which replays twice with no residue, contains 16 passing controls, and on which the verifier throws nothing. **Four of the five execution-step kinds** are produced by named checks. **Two composition roots publish AND run on `win-x64` under JIT, trimmed self-contained and Native AOT**, warnings as errors, closures read off the published output: six managed assemblies for the execution-only image and seven for the compiler-bearing one, **differing by exactly the lowering**. JS-0's carried two-profile catalog clause is discharged in both directions. **Twelve negative controls**, four of them judged by the corpus rather than by the suite. **A third composition root landed on 2026-09-02 and it is an application rather than a console program**: an Android head composing exactly what the execution-only root composes, running that root's own check source on a booted Android system, retained as [Bundle JS-ANDROID-001](evidence/js-android-001/README.md) — 66 corpus entries replayed to their recorded answers, twice, plus the four ordering assertions, on **Mono rather than CoreCLR**. It is the first evidence in this profile from a runtime that is not CoreCLR and it claims nothing about Native AOT, about trimming or about a device: the collection is on an emulator and the bundle's exclusions say so first. That bundle recorded having **no negative control** and named it a gap; [Bundle JS-ANDROID-002](evidence/js-android-002/README.md) closes it with two, judged by a run on the device — one flipping a byte in the resource extraction the first bundle's own argument rests on, one making division by zero a fault in the profile, which the device replay catches by name on four entries. Its first run reported both as passing when the harness was the thing that was broken, which that bundle records rather than smooths. **What the head DECLARES is controlled too**, by [Bundle JS-ANDROID-003](evidence/js-android-003/README.md): rules K3 and K4 had a rejecting direction over desktop rows and nothing showed they read the Android row's baseline or its retained closure — a composition can be registered, given an evidence column and compared by nothing. **K1 has one too** ([Bundle JS-ANDROID-004](evidence/js-android-004/README.md)): deleting the head's register row fails K1 **alone**, which is at once the demonstration that the rule reads the real register and the demonstration that no other rule would notice a composition leaving it — K2, K3 and K4 iterate the rows, so a deleted row is one they no longer check. **K2 has one whose subject it is** ([Bundle JS-ANDROID-005](evidence/js-android-005/README.md)): the row claims a profile its own catalog table does not report, which fires K2 alone where the K3 injection had only ever fired it alongside K3. **Group K now has a control per rule over this row** — K1, K2 and K4 firing alone, K3 firing with K2 by design — where before JS-ANDROID-003 none of the four had been shown to read this row at all, every rejecting direction in their own tests being asserted over lists built in memory. Three more of K2's clauses are controlled by [Bundle JS-ANDROID-006](evidence/js-android-006/README.md), **none of them alone** — K4 builds its allowed set from the row's assembly columns and K3's subject is the catalog files, so a clause living in either place cannot fire by itself, and the profile-identity clause is the only one that can. **Writing them found the register parser accepting a row nobody wrote**: it drops empty cells before indexing, so clearing one shifted every column after it left — the sibling became the profile assembly and the evidence path moved one column over, with K1 green throughout because the two counts moved together. The parser counts a row's non-empty cells against the header's and stops now, and the first version of that fix was itself a no-op that compared a split length which does not move when a cell is emptied. K2's last three clauses are controlled by [Bundle JS-ANDROID-007](evidence/js-android-007/README.md), which reaches all of them by editing the catalog baseline's profile line — two of its injections differing by one prefix on one word, which is what isolates the reserved-label clause from the package-identity one. **Every clause K2 has now has a control whose subject it is.** **Both directions of K1 are controlled** by [Bundle JS-ANDROID-008](evidence/js-android-008/README.md), and the reason the second stood open through four bundles was a defect rather than an inconvenience: a row naming a composition the checkout does not have made K2 and K3 throw and K4 blame a missing closure report, so three tests crashed or misattributed around the one rule with something accurate to say. Those three leave a row with no subject to K1 now, which is not a weakening — the row is still reported, by the rule whose subject it is. **And the clause attribution is an observation now** ([Bundle JS-ANDROID-009](evidence/js-android-009/README.md)): a reporter writes what each group K rule said, over exactly the inputs those rules' tests compare, and the log carries the rules' own messages for all twelve controls — which showed several injections reaching more clauses than their rows claimed, something an exit code could never have said. It reports and does not judge, runs only when asked, and asserts that it wrote something when it is. It covers **76 of the register's 77 rules** since [Bundle JS-ANDROID-011](evidence/js-android-011/README.md), which found that the thirty JS-ANDROID-010 had excluded were three different problems rather than one: fifteen already had a named helper returning a collection and needed no extraction at all, seven had one built inline and were extracted as a **move** — the test calling the extracted function rather than keeping a copy, since two implementations of one rule is the drift a report exists to prevent — and **eight cannot be reported without changing what the rule claims**: six assert equalities or an absence rather than producing messages, and two assert their clean direction over a witness input rather than over the checkout. **Five of those six are reported since [Bundle JS-ANDROID-012](evidence/js-android-012/README.md)**, which was asked to do the rewrite loudly and found the list of six wrong in two ways: `M1` and `N10` had returned message lists all along and were mis-sorted by a survey that counted assertion forms without opening the bodies, `C3`'s absence already computed the list of languages it found and merely never phrased it as messages, and only `C1` and `E1` needed genuine restating. `C1`'s restatement carries a clause the obvious rewrite would have dropped - two ordered sequences disagree on a duplicate where a membership check does not - and a control exists whose only finding is that clause. The sixth, `E5`, is not reported and the reason recorded for it was wrong in kind: it is a **Deferred** row superseded at VM-1 whose activation milestone is `never`, and the register's own test forbids any test to assert it, so reporting it would mean writing a rule this suite deliberately does not have. `J10` and `J11` were said to remain, asserting their clean direction over witness inputs rather than over the checkout, and that was a misreading too: both tests assert over a witness in the MIDDLE and over the checkout LAST. **Both are reported since [Bundle JS-ANDROID-013](evidence/js-android-013/README.md)**, which was asked for controls on them and found three things while building them. **`E5` is the only rule the mechanism does not reach**, and only because it is a row no test may assert. **J11 is not silent on a clean checkout** - it reports 905 blockers, every relevant unit in this component being `HUMAN_PENDING`, which the owner's ruling permits - so silence is not the universal shape of a clean report and a reader who assumed it was would read the release gate as a broken harness. **J11 is also the first control here that an exit code cannot judge**: its ordinary-run assertion is `NotEmpty`, so an injected blocker turns 905 into 906 and its own assertion never moves, while the suite goes red through other rules; the reporter is the only instrument that can say the gate saw the defect, which is the case JS-ANDROID-009 built it for arriving in a stronger form than it anticipated. **And J10's register row was false**: it said the rule was red with 41 units named while the generated report in the same repository said `\| Required and missing \| 0 \|`, because the test that holds the row to what the rules implement compares it against a hardcoded copy of itself rather than against the tree. The row is corrected and the stale text quoted rather than erased. No control fires J10 or J11 alone, and that is structural: the criteria count and every annotation are generated figures, so an injection that changes what these rules read also changes what the generator would write. **That bundle closed its own finding with an exclusion rather than a fix** - the corrected row was prose, and nothing compared it to the tree on any later day - and [Bundle JS-ANDROID-014](evidence/js-android-014/README.md) mints the rule it named. **Rule J12 does not compare the row's figure to the report's; it removes the row's copy of the figure.** A row that needs one CITES it, as `{criteria:required}`, and the rule resolves the citation against the generated report's own table, so there is nothing left to go stale - which is this component's existing policy on hand-maintained figures, applied to the register rather than to an artefact. Its decisive control puts the real stale sentence back into J10's row **in both places the row is stored**, because two agreeing copies is exactly what made the defect invisible: the register's row-equality test is green on that injection and J12 is not. A second control types in the CORRECT current figure and is reported anyway, which is the rule's whole claim - a right number and a stale number are the same object seen at different times. **The first version of J12 reported sixteen innocent figures**, because it tested for a criteria word and a number in one sentence, and rows legitimately count comment lines and publish clauses while discussing criteria; the clause is adjacency now and a test asserts the rows that discuss criteria without counting units stay silent. Two rows were reworded rather than the rule weakened, J12's own among them, which is the choice rule J9 recorded making under the same pressure. **That bundle's own EX-102 is narrowed by [Bundle JS-ANDROID-015](evidence/js-android-015/README.md)**, which was asked to close it and closed one class of it completely while saying plainly that the rest is not closeable: a claim that some number of things EXIST must now cite its figure, and the catalog is widened from three criteria metrics to sixteen - the report's assurance figures, the graph's counts computed the way the graph rules compute them, and the ADR counts. **Sweeping for that one shape found eighteen counted claims and eight rows already wrong**: A7 said eight edges where the manifest holds fifty-nine, A4 said five test-only projects where there are nine, four rows said two composition roots where there are five, and one sentence of J1's row carried three wrong figures at once. Every one was green, because the row-equality test compares a row against a hardcoded copy of its own prose - the defect that produced J12 in the first place, found at scale rather than one row at a time. Thirteen claims became citations and five were reworded to stop asserting a count nothing can check, which is the principle in one sentence: if the tree can compute it, cite it; if the tree cannot, do not state it as a number. **What is NOT closed is every figure worded outside that shape**, and the general problem - prose that stops being true - is not solvable by a rule; EX-102 now says exactly that rather than gesturing at it. Writing the clause also put a CONTROL CHARACTER in its own regex: a shell heredoc collapsed a doubled backslash and a non-raw Python string turned the result into chr(8), so the identifier guard held a backspace, could never match, and silently guarded nothing until the bytes were read. That bundle reworded five claims because nothing computed their subjects and recorded the loss; **[Bundle JS-ANDROID-016](evidence/js-android-016/README.md) adds the six figures they needed and all five state their numbers again**, the catalog reaching 22. A consumer profile is defined as what a composition root reaches for that is NOT the core, since the three packable assemblies are what every root references and the fixture profiles are deliberately not named `.Profile.` - the answer was two at VM-3 and is four now. **Two of the six are not counts of the tree and the rows citing them say so**: one is rule K2's own arity and one the size of a declared contract set, both fixed by a decision rather than by what the checkout grew into, and citing them beats retyping them without being the same claim. **A second stale sentence fell out of rule H1's row on the way** - it named the two evidence-bundle READMEs where there are far more - and the count clause never saw it, because the figure was attached to a noun rather than to the word `exist`, which is the adjacency limit JS-ANDROID-015 recorded doing its predicted damage one row later. **That row was not alone, and the sweep for its shape is [Bundle JS-ANDROID-017](evidence/js-android-017/README.md)**: 169 figures across 46 rows are bound to a noun, most of them a rule describing itself, and filtering to subjects the tree computes left the whole assurance family stale from ONE event. The JavaScript profile came under assurance coverage, the covered set grew from 45 files to 61, and every figure derived from it moved - eight rows went on saying 45 covered source files, 48 artefacts, 689 annotated units, 903 exempt and 1,592 in the tree, against 61, 64, 905, 1082 and 1987. Every one was green, because each row agreed with its own hardcoded copy. **A fifth clause reads a figure standing before a countable subject**, and every subject it names has a figure behind it - asserted, because a subject with no metric would make the rule report a sentence nobody could repair. Three sentences were reworded rather than cited, since their figures count a witness set or a chosen subset rather than the tree, and **J12's own row fired on itself for the second time** by quoting the figures it forbids. What the sweep did NOT cover is stated: the register only, a vocabulary of fifteen subjects, and rule H2's `Thirty-two exclusions` and `two bundles` left standing and named. **The ledgers and every evidence bundle are swept by [Bundle JS-ANDROID-018](evidence/js-android-018/README.md)**, which found three live claims stale and explains why almost nothing else it flagged is a defect: a bundle is dated and immutable, so a figure it states was true on its collection date, and the 107 bundle hits are false positives by construction - the log keeps the markers rather than filtering them, because what a naive comparison produces is itself the finding. The three were both of the profile ledger's limit claims, which UNDERSTATED the evidence - it said two composition roots where three JavaScript roots are registered and one recorded runtime identifier where `android-x64` is recorded beside `win-x64` - and the core ledger's line count for the API baseline. **The ledger cannot be ruled the way the register is**, and that is stated rather than attempted: seven of its ten hits are the ledger QUOTING the defects it reported, and no mechanical sweep tells a stale claim from a report of one. **The ADRs are swept by [Bundle JS-ANDROID-019](evidence/js-android-019/README.md)**, the third document that bundle named, and they are a third KIND of document: revised in place, so live, but most of their figures are the decision itself rather than a measurement - `exactly three packages` is the budget the record sets, not a count that can rot. It found one defect, made in this same session. **ADR 0001's budget section authorises the project set** - it says the set may not grow without a dated revision, and every project-adding revision states the growth - and the revision that added the Android composition root carries no budget paragraph at all, so the record's last stated size stayed one revision behind the graph. Rule A7 could not see it: it holds the manifest to the project files and both of those ARE the tree, so a document describing them is prose no rule read. **Rule A15 reads the record's LAST budget sentence and compares it to the graph**, treats a record stating no budget as a violation rather than as nothing to disagree with, and leaves every earlier sentence alone as history. The missing revision is APPENDED rather than folded into the one above it, because a record whose author edits yesterday's entry when today's sweep finds it short is a record with no history. **And A15's own row tripped rule J12 on first write**, which is the fourth time a rule's row has fired a rule in this chain: a rule that forbids a sentence shape cannot use that shape to explain why it exists, and the repair has been reported speech every time. That bundle said the thing to reconsider at a fifth occurrence was the recogniser rather than the prose, and **[Bundle JS-ANDROID-020](evidence/js-android-020/README.md) reconsiders it at four**. Rule J12 reads shapes, and an assertion about the tree and a QUOTATION of one have the same shape; a figure is exempt now when it is inside a code span AND attributed by a reporting verb within 72 characters, so a row can show the sentence that was wrong instead of paraphrasing it away. **The exemption needs both halves because it is the one place in the rule where a miss is unsafe** - everywhere else an unrecognised phrase costs a false report, here a verb wrongly matched lets a live figure through - and `read`, `carries` and `names` are deliberately absent from the verb list, being ordinary words in this register. It is an escape hatch and the bundle says so: a row could quote a live claim to evade the clause, and what the design buys is that the abuse must be deliberate where the paraphrase route was available by accident. Five sentences got their evidence back, and **one still had to be reworded because it used the bare verb `say`, which the fix was to replace rather than to widen a list that grants exemptions**. THE RESULT THAT MATTERS: the exemption can only weaken these rules, so all eighteen controls minted for J12 and A15 were re-run, and all eighteen still fire. **The exemption has controls of its own since [Bundle JS-ANDROID-021](evidence/js-android-021/README.md)**, over the real register rather than over a witness: a code span with no verb, a verb with no code span, and a live figure standing BETWEEN the verb and the span it attributes - the last one testing the implementation rather than the design, since blanking the whole match instead of the quoted group alone would swallow it. **A fourth injection is labelled a limit demonstration and not a control**, because it is deliberately not caught: it presents a live figure as a quotation and the suite stays green on a stale number, which is the escape hatch measured instead of asserted. That measurement changed the reporter. **What the exemption lets through is no longer silent**: the report lists it on its own line, eight quotations today, so J12's own count stays a count of things wrong and a reviewer auditing the hatch has a list rather than an absence. The hatch is not closed and cannot be - no rule tells a quotation of a defect from a quotation smuggling a live claim - and the trace is a report rather than a gate. It covered 46 at [Bundle JS-ANDROID-010](evidence/js-android-010/README.md) — groups A, B, K, N and V, every group whose rules are functions returning the messages they would report. **The other thirty assert inline**, the rule being the test body rather than a function a reporter can call, and giving them one means extracting a function per test with the risk that the extraction and the test drift apart — the defect the reporter exists to prevent, so it is named as separate work rather than attempted. What remains open is stated rather than closed: `E5`; a message is what a rule said rather than proof the rule is right; and every suite-control run retained here was scoped to the rows in question rather than to the twenty-nine. Decision [JSD-0008](decisions/0008-format-version-1-the-entry-point-and-what-js-1-corrected.md) records the entry-point answer and four corrections to earlier records. | **Two things, and the second was found rather than carried.** (1) **The exit-gate clause JS-1-001 carried is discharged**, at JS-3a rather than at JS-3b. The obstacle was real — `ApiSurface` describes a surface by loading an assembly, which needs a project reference, which rule A11 forbids a test project to have on a profile — and the first of the two routes the bundle named is now taken: rule N10 describes the family from its build output with `MetadataLoadContext`, which reflects **without running anything**, so it needs neither the reference A11 forbids nor the execution invariant 2 forbids. Bundle JS-3A-002 retains it. The clause moved because JS-3b is blocked on JS-2 and this needed neither; [JSD-0012](decisions/0012-the-profile-api-baseline-and-where-its-clause-lives.md) records that. (2) **Roadmap [section 7](roadmap.md#7-the-bytecode-format-and-the-verifier)'s third discipline was never implemented, and no bundle had said so.** The section names three orderings and asks that they be asserted mechanically *for every corpus entry, including every failing one*; JS-1-001 observed one ordering, and it is a different one. [Bundle JS-1-002](evidence/js-1-002/README.md) lands them, and grew the corpus by the entry the third discipline needed — which is the step from JS-3a's count to the one JS-9 is seeded from, recorded here because a reader tracing the corpus across three rows would otherwise meet an unexplained increment. **JS-1 is still not accepted**, because no reviewer decision exists.  `Suspended` is declared unreachable and produced at JS-7; five descriptor rows are provisional pending JS-5's measurements; one RID, one machine. |
| [FULL] | **JS-2 — the general front end is the shared frontend** *(re-scoped 2026-10-11 by [JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md); it was "seeding snapshot and front-end ingest")* *(verdict moved 2026-11-15; read `[NONE]`: [JSC-329](roadmap.corrections.md#jsc-329))* | **In progress**: **closed on the bundles, and not accepted** *(2026-11-15, at the programme's SJL-13.5; read "**Blocked** (recorded as `Not started` above the blocker, because no work has begun either)": [JSC-329](roadmap.corrections.md#jsc-329))* | Bundles [`sjl-13-001`](../../../docs/evidence/sjl-13-001/README.md) and [`sjl-13-002`](../../../docs/evidence/sjl-13-002/README.md), the programme's SJL-13 bundles in this repository, one per step of SJL-13.3, read by SJL-13's exit reading in bundle `sjl-13-002`. **The gate reads met on them as [JSD-0083](decisions/0083-the-shared-syntax-library-and-the-wide-path.md)'s decision D33 reads it**: this profile's wide parser is gone and the wide path parses with the shared frontend, from step 1 (Broiler-Platform/Broiler.VM#196) and, with `JsSyntax` and the adapter gone, step 2 (Broiler-Platform/Broiler.VM#206), at the after commits the bundles name; the artifacts over the parse corpus are classified at step 1 and identical at step 2; test262 in both forms meets each bundle's rule; and the requirements the copy's gate became are held by the programme's rules, this family's on these bundles and the home's, for what no rule of this family reads, in Broiler.JS's bundle `sjl-13-001` read as observed, "one early-error stage" in its shared half, as decision D33 reads it, until SJL-15 meets it whole. That the home's rules count here is a reading taken under the owner's standing direction of 2026-10-18, whose alternative, under invariant 12, is `[PARTIAL]` until a bundle of this family shows those requirements ([JSC-329](roadmap.corrections.md#jsc-329)). Bundle `sjl-13-002`'s part A rests on a reading taken under the owner's standing direction of 2026-10-18, and bundle `sjl-13-001`'s part B on the owner's rulings of 2026-11-11. The bundles' exclusions that bear on the gate: the Android root is not published (EX-126), so "every root publishes and runs in three modes" reads for every root this machine can publish; EX-133 and EX-135, the units each step moved out of this component's assurance coverage, stay open; bundle `sjl-13-001`'s part J, the measurement, is not met and is no gate clause of SJL-13 (decision D24); and the readings each bundle and SJL-13's exit reading take are recorded in the programme's ledger. No snapshot was taken and none will be: [JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md) withdrew the copy ([JSC-293](roadmap.corrections.md#jsc-293), [JSC-295](roadmap.corrections.md#jsc-295)). *(2026-11-15; read "None. No snapshot has been taken, **and none will be**: [JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md) is the record JS-2's settling condition asked for - "a record says the seed copy will not be taken and JS-2's gate is re-scoped" - and it withdraws the copy and JSD-0005's stop condition before 2026-11-30 ([JSC-293](roadmap.corrections.md#jsc-293), [JSC-295](roadmap.corrections.md#jsc-295)). The candidate identity in roadmap [section 4.1](roadmap.md#41-the-snapshot-identity) stays a candidate nobody took.": [JSC-329](roadmap.corrections.md#jsc-329))* | **Acceptance**, which needs an owner's and a reviewer's decision recorded here; one person holds every role (EX-30), and review is deferred. Nothing in this component is due for JS-2's gate. *(2026-11-15; read "**Blocked on one named external dependency, the shared frontend**, which the shared JavaScript libraries programme builds in the Broiler.JS repository and closes JS-2 with at its milestone SJL-13. The core contract's acceptance no longer blocks this row. See section 3.": [JSC-329](roadmap.corrections.md#jsc-329))* |
| [PARTIAL] | **JS-3a — diagnostic registry, position encoding, pinned suite, the oracle** | **In progress** | [Bundle JS-3A-001](evidence/js-3a/README.md), which is **the registry half of this milestone and not the oracle half**. [`docs/diagnostics/registry.txt`](diagnostics/registry.txt) is published at revision 1, one row per code, each naming the member that declares it, **the one core reason every emission carries**, the stage that refuses, **which half of the registry it belongs to**, the case that reaches it, and the revision its meaning dates from. **Five rules, N5 through N9, bind it to four independently written artefacts** — the code vocabulary, every emission site in the profile assembly, the retained corpus, and the composition's deliberately restated constants — plus the position factories, so no one edit can make it agree with everything. The corpus grew from 51 to **59 entries** to close the backward binding, and **37 of the 40 rows are reached by a named entry**. Decision [JSD-0009](decisions/0009-the-diagnostic-registry-and-the-position-encoding.md) records the registry, its two halves and the position encoding; the encoding is pinned by four corpus rows through a new manifest column, and landing it **corrected a conflation in which every link- and walk-stage diagnostic reported a code-section offset under the artifact-relative marker**. `EntryStackNotEmpty` was declared at JS-1 and emitted by nothing; it is refused on the edge now, which also removes an order-dependence in which code an artifact provoked. **Twenty-two negative controls**, seven of them judged by the corpus rather than by the suite. **And one clause that was not this milestone's** — the public API baseline, open since JS-0 and parked at JS-3b behind two blockers it did not need — is discharged here by rule N10 and a baseline of the family's own, retained as [Bundle JS-3A-002](evidence/js-3a-002/README.md), per [JSD-0012](decisions/0012-the-profile-api-baseline-and-where-its-clause-lives.md). **And the oracle half exists from 2026-09-03**, retained as [Bundle JS-3A-004](evidence/js-3a-004/README.md). `Broiler.VM.Composition.JavaScript.Conformance` is a composition root that is NEVER ADVERTISED - roadmap [section 5](roadmap.md#5-package-boundaries-and-the-dependency-graph) says the harness can be nothing else, because scoring a test means driving this profile own lowering, verifier and executor and rule A11 forbids a test project to reference a profile assembly. It carries a suite reader whose pin is a digest it recomputes on every read, a selection pipeline recorded stage by stage, content-independent FNV-1a sharding, per-host-mode totals over **script, module and raw**, a merge that proves the shards covered the selection before it adds anything, the six named configuration failures, a completion-kind classifier on every result, a ratchet, and **its own regression suite of 25 checks that composes no profile at all**. **The self-check runs before every shard**: nine fixtures whose declared verdicts the harness must reach, three of them controls that must pass, and a mismatch stops the run on an exit code of its own before anything is scored. **Seven negative controls, each injected, caught and reverted** - a harness that treats any refusal as any other, one that scores everything as a pass, one that shares a runtime between cases, an edited fixture under an unmoved pin, a merge missing a shard, and the two ingestion-path injections. **Rule N13** asserts that the harness and any suite it reads appear in no package and in no advertised composition closure, and it is deliberately NOT phrased as `no published closure` because this root publishes one of its own ([JSC-40](roadmap.corrections.md#jsc-40)). [JSD-0015](decisions/0015-the-conformance-oracle-and-what-it-refuses-to-score.md) records the seven answers the method needed, and the graph goes from 20 projects and 59 edges to 21 and 64 with the packable set unchanged at three. [Bundle JS-3A-005](evidence/js-3a-005/README.md): **the ingestion path**, without which the harness could not have read a real suite at all - five suite-shaped files were refused five times and the run scored nothing ([JSC-53](roadmap.corrections.md#jsc-53)). A reader for the dialect as written; the two strictness readings of one file; and **the rule that a refusal answers a question about the language only when it was a language answer** ([JSC-54](roadmap.corrections.md#jsc-54)), without which this manifest's ordinary refusal would have scored a suite's negative tests and reported a near-perfect total. 42 harness checks, up from 25; a second pinned suite of 12 candidates in the ingested dialect with 8 self-check fixtures; **8 negative controls, each injected, caught and reverted, retained unedited**. [JSD-0016](decisions/0016-ingesting-a-third-party-suite-and-the-refusals-that-answer-nothing.md) records the four answers the path needed. No project is added and the graph does not move. | **The oracle half is built and the gate is still open, and the sentence this row carried until 2026-09-03 is now wrong in a way worth stating: it said the half was untouched.** What is untouched is the part that needs a suite nobody has retrieved. **The harness scores this component own fixture trees and nothing else - two of them since 2026-09-03, one in each dialect, and both written here**, which roadmap section 14 asks for in those words - build against the smallest scoring target that exists - and which means every total in Bundle JS-3A-004 is a statement about the instrument rather than about JavaScript. **The forty-four declarations and the code they judge have one author**, so their agreement is internal consistency and an external oracle is exactly the thing this checkout does not have. **The retained JS-1 corpus, which section 14 names as part of the scoring target, is scored by nothing here**: the fixture tree drives the same verifier and executor, and reading the corpus manifest as a raw suite is available work that is not done. **Two of the four completion kinds and the whole `fault` expectation kind are reached by no fixture**, because this manifest admits no promise, no generator, no asynchronous function, no `throw` and no error objects; the classifier is exercised by recorded marker sequences instead, which is a reason to test it rather than a reason to leave it unwritten. **One machine, one RID**: everything was measured on `win-x64`, and the CI lane runs the harness on the whole matrix from this change onward with no run of it existing when the bundle was collected. **The floor is set and holds and accepts nothing** - admitted is not accepted, and a ratchet is a measurement discipline rather than a status; the ingested-dialect suite has a floor of its own, which guards the one thing an exit code cannot, because a case that stops being scorable is reported skipped and a skip is not a failure. **The ingestion path is exercised against files written here, which proves the path runs and predicts nothing about what a real suite would score.** Its twelve candidates were chosen to reach each arm of the translation once; a real checkout is five thousand times larger and its distribution is unknown, so the eight declines and four scored cases are a shape and not a forecast. **No runtime-negative case is exercised by either suite**: the translation for one is written and checked, but this manifest reaches none of the three fault kinds from source, so that arm is declared and not run. The suite-revision dependency in section 3 is still open and a human has to retrieve, hash and archive the suite before it can close; **the ingested suite's attribution row and the core's standing-claim confirmation travel with that ingestion and are open with it** ([JSC-30](roadmap.corrections.md#jsc-30)). Within the registry half: **three rows are reachable from no artifact**, named and reasoned about in JSD-0009 with the admitting list held in rule N7 rather than in the registry; **no `embedder-seam` code exists**, because the front end that would mint one is JS-3b's, so that half of the split is declared and not exercised; **four corpus rows of sixty-six pin a position, and the three that name a section are DERIVED since 2026-09-02** ([Bundle JS-3A-003](evidence/js-3a-003/README.md)). Bundle JS-3A-001 gave two reasons for not pinning more - a hand-computed offset is a number no reader can check, and asking the verifier records the answer under test - and both are true and neither is exhaustive: the producer computes the position from ITS OWN construction, the section it put the defect in and the table it wrote, and the replay compares that against what the verifier computed from what it READ. The hand-computed strings stay as the answer the derivation must reproduce, and **the producer refuses to write a corpus when the two disagree**; three controls break one side each - the human's, the producer's, the artifact's - and it refuses every time. `wrong-magic` is not derived and the derivation REFUSES to express it, because its refusal names no section. **The corpus regenerated byte-identical**, which is the evidence: three human answers reproduced without moving a byte. **No new row was pinned, and that is the finding**: pinning one means knowing which byte its refusal reports, and JSD-0009 defines what the fields mean without defining, per stage or per diagnostic, which byte a refusal is about. Writing that convention down is a decision record and is the next piece of work; pinning rows before it would encode whatever the verifier happens to do today as though it had been decided. The count here was stale until this bundle - it read `fifty-five pin none`, from when the corpus held 59 entries rather than 66 - and the register sweeps did not catch it, `corpus rows` not being one of the fifteen countable subjects their vocabulary reads. One RID, one machine. |
| [NONE] | **JS-3b — static semantics as one verification stage, and the lowering** | **In progress** | **No retained bundle. What this row records is observed repository state under section 1's third category, and it satisfies no gate.** The checkout holds a source front end for `broiler.javascript.slice`: a tokenizer producing one token array in one pass, a syntax tree, a recursive-descent parser, **one** validation stage carrying every early error, and a lowering onto JS-1's instruction buffer. [JSD-0014](decisions/0014-the-source-front-end-and-the-verification-boundary.md) records the five answers roadmap [section 9](roadmap.md#9-the-semantic-front-end-and-lowering) asks for, three of which the plan carried as **open** until there was a front end to settle them against: the verifier re-derives no early error because a refused source produces no bytes; a doubly-bad artifact gets the framing answer, and not as a tie-break, because static semantics is a property of a tree and a doubly-bad artifact has none; strict mode is **recognised** by the tokenizer and **ruled on** by the validator, which is what deletes both of the seed's source re-scans rather than reimplementing them; parse options are a value and rule **N12** asserts the assembly holds nothing that could outlive a call; and deep nesting is an explicit bound that **refuses** - which it did for the shapes anybody had run and not for two of the parser's own descents, because the bound was entered from two methods and `ParseUnary` and `ParseCallChain` reached neither: a prefix-operator chain and a `new` chain terminated the process at every setting, under `--check` as well *(corrected: [JSC-185](roadmap.corrections.md#jsc-185))*. **And a second resource was going uncounted entirely**: a left-associative chain parses iteratively, so it costs one parser activation and builds a tree as long as the source, which the lowering then descended once per term - closed by a second bound on tree depth, derived against a stack this component now declares for compilation, in [JSD-0022](decisions/0022-what-the-nesting-bound-bounds-and-the-stack-it-is-derived-against.md) and held by rule N19 *(corrected: [JSC-186](roadmap.corrections.md#jsc-186))*. The retained corpus grew from 66 entries to 91: **25 of the 41 controls are compiled from JavaScript text**, and their source is retained beside their bytes, so a claim like *`10 - 3 - 2` is 5* is now checkable by a reader rather than only by a builder. **31 sources are refused by name**, in a second retained manifest at `src/tests/corpus/js-1/source/source.manifest`. The registry is at revision 2 and its `embedder-seam` half — declared and empty since JS-3a — is 22 rows ([JSC-44](roadmap.corrections.md#jsc-44)). **Six front-end checks run in the producer composition**, including the concurrent two-goal case section 9 asks for and a nesting case at 100,000 levels that is refused rather than overflowing a stack. **The parser reads JavaScript rather than the manifest since 2026-09-03** ([JSC-49](roadmap.corrections.md#jsc-49)): it was refusing a `function` as an unparseable reserved word, which put the manifest's boundary in the pass that owns the grammar - contradicting this front end's own first decision - and left it unable to READ the language. It now produces a node for every construct it recognises and refuses only what is not a tree; `SliceManifest` holds what is admitted and the validation stage refuses the rest BY NAME AND WALKS INTO IT, so one source yields one diagnostic per occurrence. Every retained corpus entry replays to the same answer and the artifact bytes did not move, which is the evidence that a grammar this much larger changed no lowered behaviour. | **Nothing here is closed, because no bundle has been collected.** Under section 1, observed repository state can explain a status and satisfies no gate, and every clause below is open on that ground alone. Beyond it, two clauses need something this component does not have: **the parse-and-early-error slice is scored against no ratchet over a real suite**. **This cell said "scored on no harness, because JS-3a's oracle half is untouched" until 2026-09-03, and both halves of that were out of date**: the harness landed in [Bundle JS-3A-004](evidence/js-3a-004/README.md) and the row was not revisited, which is the ledger's own update rule going unapplied rather than a new fact. The position now is narrower and worth stating exactly. The harness exists and scores. The ingestion path exists, and the arm this clause depends on is the one that makes the slice scorable at all — a negative test whose declared phase is `parse` never executes, so the assertion library it would have needed is never reached, and the question it asks is one this front end genuinely answers ([JSD-0016](decisions/0016-ingesting-a-third-party-suite-and-the-refusals-that-answer-nothing.md)). **This clause is MET as of 2026-09-03.** It read *what is missing is the suite: a ratchet is over a pinned revision, nobody has retrieved one*. The suite is retrieved, pinned in this repository where the checkout cannot reach the pin, archived as the archive it came as, and **a floor is set over 1,063 Script and 21 Module cases and checked once per lane invocation** — see section 3's row and [JSD-0020](decisions/0020-the-retained-conformance-suite-pin-and-the-one-it-replaces.md). The slice is no longer scored only against fixtures written here. And **the narrow-runtime-compiler composition publishes and runs on ONE RID and the gate asks for every claimed one** — the label was claimed at JS-1 for a root that carried a lowering, and JS-3b is the milestone whose gate makes it a real claim over a real source surface. **This cell read "has no publish-and-run on any RID" until 2026-09-03, and the composition it named did not exist then** *(corrected: [JSC-56](roadmap.corrections.md#jsc-56))*: the register recorded that no root here held the label, and what the label waited on turned out to be narrower than a source surface — a composition **handed source from outside its own image**, which every root here lacked because each reads its input from inside one. `Broiler.VM.Composition.JavaScript.Cli` is that composition, the end-user host: a path on a command line, compiled, verified, run, with the completion value printed and seven exit codes two of which accuse this component. Its catalog table prints the label where every sibling prints `narrow-runtime-compiler-shaped`, and **its closure is the first here a reader can compare against roadmap section 15's row without a paragraph of exceptions** — it carries no corpus replay, no corpus writer, no fuzz mutator, no soak and no conformance harness. It is judged over **31** command lines by a driver that patches nothing and reaches for no internal: the inputs are files and the subject is the built binary. **This cell read `eighteen command lines` until 2026-09-03 and was three changes stale**, the suite having grown by thirteen as the repairs below were pinned in it; the figure is the driver's own, printed on every run. **What is left of this clause is the matrix**, which is a collection and not a composition — one machine, `win-x64`, three publish modes — and the component lane runs the host on every cell from this change onward with no run of it existing when the bundle was collected. Three further gaps are this milestone's own and are named rather than left to a reader: **the front end WAS fuzzed by nothing and is fuzzed from 2026-09-03** *(corrected: [JSC-69](roadmap.corrections.md#jsc-69))* — a session over the source surface in the slice-compiler root, where it has to be because the execution-only image carries no lowering. Its assertion is not that nothing crashed but that **a source this front end compiles produces an artifact this verifier accepts** — the seam all three of this milestone's unreachable-code defects lived in, each found by a third-party suite rather than by anything here. Four sessions of 25,000 iterations: no finding, about 26,000 mutants a session compiled and verified, 23 of the 24 seam codes primed by the corpus and 21 reached by mutation. **The guidance kept nothing across 100,000 mutants**, which is the honest reading: what the session adds is the seam invariant over tens of thousands of compiled programs, not exploration; **the negative controls are two, and two is not a control per claim** — both are source entries whose refusal code the front end must produce, each written after the defect it names was found and each watched failing on the injected tree and passing on the reverted one. A leading string literal was taken as a directive whatever followed it, so `"use strict" + 1` **enabled strict mode for a program that never asked** and then failed on the `+` with a syntax error; and a `for` head's scope collected the head's `var` names and not the body's, so `for (let i = 0; ;) { var i; }` was legal here and an error everywhere else. Every OTHER check in this row is a check nobody has watched fail, which this component's own discipline says is a shape rather than evidence; and **the accepted programs and their recorded answers were written by the party that wrote the code they judge**, with no oracle anywhere, so they are this component's claims about JavaScript and not conformance. The general front end — functions, objects, strings, `try`, modules, regular expressions — is JS-2's ingest and is blocked with it. |
| [PARTIAL] | **JS-4 — value representation and object model** | **In progress** | [Bundle JS-4-001](evidence/js-4-001/README.md), which demonstrates **some** of this gate and names every unmet clause in its own exclusions. From 2026-09-04 the milestone owns code — `JsValue.cs`, `JsObject.cs`, `JsArray.cs`, `JsFunction.cs` and `JsNumberFormat.cs` — and every line of it was written in this checkout rather than copied. `JsValue` is a tag, a double and a reference, and **what that costs against the eight bytes a production engine spends is stated in the type's own remarks rather than hidden**. Own-property order is the specification's rather than a hash table's. An Array's elements are a dense list with a sparse fallback past a growth threshold, and **a hole is a distinguished empty value rather than a stored `undefined`**. `JsNumberFormat` implements `Number::toString` and `StringToNumber` from the specification rather than delegating to .NET, whose `R` format disagrees with the language at the edges. **The entry gate is unchanged and the code takes its answer**: [JSD-0011](decisions/0011-the-value-frame-and-call-abi.md) answered the representation with *replace*, and this profile keeps its own tagged struct rather than adopting the seed's boxed hierarchy. What exercises the model is the two workloads the subsection below records — a benchmark that prints a score, and runs of the pinned test262 checkout over subtrees somebody chose — whose figures are in the bundle and not here. **The wide front end this model is reached through was WRITTEN IN THIS CHECKOUT rather than ingested**, exactly as JS-3b's slice front end was, so **nothing here unblocks JS-2** and nothing here is inherited material under section 1's fourth category. **The plan is unmoved by that**: [the copy table](roadmap.md#43-the-copy-table) still gives this milestone the storage half with its tests and this milestone's own `Seed` row still says so, and none of the corrections this change mints speaks to the seed at all — what changed is what the checkout contains, and the next column is what that leaves open. The manifest this model is reached through is [JSC-70](roadmap.corrections.md#jsc-70)'s and decision [JSD-0021](decisions/0021-the-wide-bring-up-manifest-and-format-version-2.md)'s. | **Every clause of the gate is open, and these are the ones a reader would otherwise assume closed.** The copy this milestone's `Seed` row describes — shapes, the transition table, element arrays, the named-property store, each with its tests and its recorded defect history — **has not happened**, so the regression the gate asks for per recorded defect has nothing to be written against; what exists instead is a model written here, which is unreviewed code written here rather than unreviewed code copied here, and both count. **No retained figure per value kind exists** under [section 17](roadmap.gates.md#17-measurement-discipline)'s rules, because no measurement lane exists at all and JS-10 owns it. **The two-runtime clauses have cases from 2026-09-06 and the falsifier the gate names cannot exist here.** [Bundle JS-7-001](evidence/js-7-001/README.md) retains four: two runtimes in one process minting the same key text and reading back only their own, one shareable handle instantiated by two runtimes, unsynchronised concurrent reads of one handle on two threads, and a handle that carries nothing the runs through it changed. **The gate asks that the first fail when the key table is made process-wide again**, and there is no key table: the falsifier was written against the seed's storage, the seed has not been taken, and a property store here is a dictionary owned by one object *([JSC-195](roadmap.corrections.md#jsc-195))*. **The structural scan is still not a scan** — what stands in its place is behavioural and says so in its own output, and a per-instance structure those programs never observe would not be caught. Nothing retained shows JS-1's hand-written encoder and its hand-written programs deleted, which this gate asks for and asserts by scan. **The collection this row called open is made**: every composition root publishes and runs under JIT, trimming and Native AOT on `linux-x64`, with its closure read off the published image and every exit zero. **What that answers is narrower than the sentence it replaces**, because the complaint was about bundle JS-4-001 rather than about the series — this profile has published Native AOT since JS-1 on `win-x64`, and bundle JSW-10-001 published on `linux-x64` the day before, with nine of its fifteen runs exiting non-zero. This is the first clean transcript on this runtime identifier and not the first publish. One machine, one RID. No reviewer decision exists and nothing here is accepted. |
| [PARTIAL] | **JS-5 — executor, abrupt completion, budgets** | **In progress** | [Bundle JS-4-001](evidence/js-4-001/README.md) — the same bundle, demonstrating **some** of this gate and naming every unmet clause in its own exclusions. An interpreter exists from 2026-09-04 (`JsEngine.cs`, `JsRealm.cs`, `JsExecution.cs`): the abstract operations, the prototype chain, accessors, the ordinary internal methods, and a dispatch loop that **charges fuel per instruction and polls within the bound the descriptor declares**. **A JavaScript `throw` travels on the CLR's own exception mechanism**, and each frame catches it and looks for a region covering the instruction that was executing — abrupt completion is something this executor answers rather than something format version 1 reserved and refused. **A realm is per-instance and an instance outlives one invocation**, which is what makes several scripts one program in one realm and what running several named files in order rests on. **What it executes is a second format version**: version 1's framing, its magic and its one-opcode-plus-fixed-operand rule, plus a `Functions` section declaring one code unit per function with its parameter count, its environment-slot count, its operand-stack maximum, its code range and its flags; constant tags for `String` and `Null` beside version 1's, with the `InternedName` tag version 1 reserved now admitted; exception regions that carry a scope depth and an operand-stack height; and **absolute branch targets rather than version 1's displacements**, because all code units share one code section and an absolute target is checkable against the range of the unit that contains the branch. Bindings are addressed by a (depth, slot) pair into a chain of environment records, and nothing addresses a variable by name at run time except a global, which is a property of an object. **A version-2 verifier holds version 1's discipline and adds two rules**: code units must **tile the code section exactly**, disjoint and ascending with no gap, because two overlapping ranges make every per-unit branch check meaningless; and the abstract pass carries a **scope depth** beside the operand-stack height, so a `PopScope` past the frame and a join at two different depths are both refused, with a handler seeded as a second entry into its unit at the height and depth its region declares. **Two of the five descriptor rows JS-1 recorded as provisional pending this milestone's measurements are measured**, `cancellationPollBound` and `maxUnchargedWork`, and they are measured **by construction rather than by benchmark**: the bounded reader charges one work unit per byte consumed and polls after each charge, so a charge larger than the declared bound is reported as a poll-bound violation — which is what a bulk code-section read produced while the provisional figure stood — and the verifier now reads every bulk run in windows no larger than the bound, so the declaration and the behaviour are two statements of one fact. The figures are the descriptor's and the bundle's, not this file's. **The retained corpus is no longer of one format version**: it gained malformed version-2 artifacts, one per structural refusal version 2 adds, two in which the caller mislabels the bytes, and one whole version-2 program — a closure called through a property of an object — that verifies, instantiates and completes with a value. The diagnostics registry is at revision 3 and each new code is bound to one of those entries; **two rows that had been `defensive` since revision 1 are `corpus` now**, because while this profile registered one format version and admitted one manifest the core screened the descriptor against a set with one member in it, so a descriptor mismatch could not be observed — registering a second of each made both reachable. **The budget declaration matrix's `HostCalls` row moved from `NotApplicable` to `Charged`**, because one optional host capability import now exists. **This executor recurses on the CLR stack, which the plan's own reasoning assumed it would not**: section 8 says the depth bound is promisable *because a frame is a heap object rather than a CLR frame*, and one JavaScript call here is three C# calls. **A conformance case that recurses a hundred thousand deep terminated the process** before any ceiling reached it, which is the stop condition [gates section 22](roadmap.gates.md#22-release-gates) names in those words, and it was found by pointing the pinned suite at the host rather than by anything here. What repairs it is that **the profile runs a guest invocation on a thread whose stack it declares** rather than on whatever stack the caller had, so the bound means the same thing on every host; a recursing program is refused as a resource exhaustion naming `CallDepth`, and the engine's own ceiling sits above that as the answer for a host that granted more depth than the declared stack holds. **The per-frame cost is not measured and the declared stack is chosen against an estimate of it**, so the discipline [JSC-72](roadmap.corrections.md#jsc-72) satisfied for two rows is not satisfied here ([JSC-79](roadmap.corrections.md#jsc-79)). **The corrections carry what the plan said before, each on decision [JSD-0021](decisions/0021-the-wide-bring-up-manifest-and-format-version-2.md)**: the manifest this executor opens ([JSC-70](roadmap.corrections.md#jsc-70)), the second format version and what the version-1 reader's declared maximum means ([JSC-71](roadmap.corrections.md#jsc-71), [JSC-77](roadmap.corrections.md#jsc-77)), the two descriptor rows and how the plan said they would be chosen ([JSC-72](roadmap.corrections.md#jsc-72)), the `HostCalls` row ([JSC-73](roadmap.corrections.md#jsc-73)), the two registry rows ([JSC-74](roadmap.corrections.md#jsc-74)), and one corpus holding entries of both versions ([JSC-78](roadmap.corrections.md#jsc-78)). | **Open, and the gate's largest clauses are the ones nothing here touches.** **`CallDepth` is measured on a second runtime identifier and the clause is still open, for a narrower reason.** `linux-x64` holds **19,756** guest calls on the ninety-six-megabyte stack — **5,095 bytes** a call against the 4,551 of the machine JSC-139 recorded — with the returning and throwing shapes agreeing exactly, and the margin the ceiling depends on holding at 2.41 times the grantable maximum. **Both of those figures describe the ninety-six-megabyte stack, which is no longer the one the profile declares**: on 2026-09-17 the guest stack was raised to two hundred and eight megabytes, because a route table wider than the plain call both measurements were taken on found the same ordering failing on routes neither had reached, and the repository owner ruled the ladder step before that one skipped *([JSC-226](roadmap.corrections.md#jsc-226))*. Nothing above is withdrawn — it is what the measurement said about the stack of the day — and no capacity on the new size is claimed here. What the gate additionally asks for is that measurement **under Native AOT on each claimed RID**, and this one is under JIT; no RID is claimed by any support table, so *each claimed RID* is presently the empty set and a measurement cannot close a clause over it. The instrument itself had to be repaired first: it reported the stack refusing as a process death and the profile's own answer named no dimension *([JSC-192](roadmap.corrections.md#jsc-192))*. **Eight proportionality fixtures exist from 2026-09-06** and are retained in [bundle JS-7-001](evidence/js-7-001/README.md), one per shipped family, each measured against its own control by bisecting the allowance — and the first run of them found **two families charged a flat amount**, string comparison and numeric conversion, both repaired *([JSC-193](roadmap.corrections.md#jsc-193))*. **The fifth step kind is produced** from the same date, so `Suspended` is no longer declared unreachable; JS-7's row carries what that reaches and what it does not. The sentence that there is **no job queue** was stale rather than open — one has existed since the wide surface landed, drained by a reserved entry point — and the asynchronous families it drives are scored by the whole-suite run bundle JSW-10-001 retains. **The nested-handler and `finally` matrix and the binding-time refusals both have cases now**, retained in the same bundle; two clauses of the boundary gate are recorded **unreachable rather than unmet**, because this profile declares no required import to fail and matching by identity and version together makes a version mismatch an unbound optional rather than a refusal. **A deliberately non-charging variant is still not detected**, and constructing one means a second executor implementation for this profile, which nothing here has. **What the corpus gained is one entry per structural refusal the format adds, and the gate asks for entries per new opcode covering its structural, index and stack-consistency rejections** — the second list is not the first and nothing here shows it. The descriptor rows JS-1 left provisional that are not named above are still provisional. No reviewer decision exists and nothing here is accepted. |
| [PARTIAL] | **JS-6 — the standard library** | **In progress** | [Bundle JS-4-001](evidence/js-4-001/README.md) — the same bundle again, demonstrating **some** of this gate and naming every unmet clause in its own exclusions. A standard library exists from 2026-09-04, and it is **the rewrite this milestone was re-scoped to be rather than a copy re-typed**, which is [JSD-0011](decisions/0011-the-value-frame-and-call-abi.md)'s answer arriving as [JSC-17](roadmap.corrections.md#jsc-17) said it would: `JsRealm.Object.cs` and its siblings carry Object with the full property-descriptor surface, Function with call/apply/bind, Array, String, Number with `toFixed`, `toExponential` and `toPrecision`, Boolean, Error and its native subtypes, Math, JSON, Date and RegExp, plus the global functions and the host-defined `print` and `$262`. **`print` reaches a host through one optional capability import**, `broiler.javascript.write`: a composition that registers nothing still creates a runtime and still runs programs, and what it does not have is a `print` that reaches anywhere. **Three of these surfaces were approximations on the day this row was written, and one of them has stopped being one.** RegExp was translated to `System.Text.RegularExpressions`, which the file that did it declared as an approximation, and **the Octane RegExp benchmark ran and failed its own checksum** — an approximation costing what an approximation costs, since it neither refused nor agreed. **The workload programme replaced it with a matcher this profile owns**, the benchmark's checksum agrees, and rule **N18** asserts that no product source of the profile reaches the platform's engine, which is the metadata half of the clause below *(recorded as [JSC-167](roadmap.corrections.md#jsc-167))*. **`Date` fixes the local time zone to UTC**, *(since 2027-01-01 only where the composition states no other, [JSC-364](roadmap.corrections.md#jsc-364))*. **`arguments` is unmapped.** **The exclusion list this milestone must publish on the day it lands is the subsection below**, which names every construct the wide manifest refuses and every approximation it makes; a rewritten library is smaller than a copied one and the difference is a support claim. **The plan's route for regular expressions is not replaced and is not what shipped**: it still reads a from-scratch matcher acquired as this checkout's own dependency, or the surface excluded by name under `broiler.javascript.regexp`, and what exists is a translation inside `broiler.javascript.wide` — which [JSC-70](roadmap.corrections.md#jsc-70) records only as the second of its two reasons this manifest could not take the `core` name, on decision [JSD-0021](decisions/0021-the-wide-bring-up-manifest-and-format-version-2.md). | **Open, and one clause is now worse than open.** Section 3's satellite-acquisition row is still unacquired, and what shipped is neither of the two routes that row and this gate anticipated: not the from-scratch matcher and not the published exclusion, but an approximation inside the wide manifest, and the one third-party benchmark in the bundle that exercises it **runs and fails its own checksum**. The Unicode and locale halves are unacquired too. **The gate's ported-test clause needs the seed**, and JS-2 is blocked: nothing was ported, so there is no covered list, no excluded list and no justification per exclusion of the kind the gate asks for, and the subsection below is an exclusion list rather than that record. **One of the two metadata tests the gate asks for now exists**: rule N18 asserts that no product source of this profile constructs a compiled-mode regular expression from the platform, watched failing against an injected import and passing after the revert. The IL-emission half is still unasserted, and the manifest half of the same gate is deliberately unmet — regular expressions are inside `broiler.javascript.wide` rather than behind `broiler.javascript.regexp`, and minting that identity is a decision rather than an implementation *(recorded as [JSC-167](roadmap.corrections.md#jsc-167))*. **`broiler.javascript.wide` had no retained run of its own over the pinned suite** when this row was written: what existed was runs over subtrees somebody chose, so roadmap [section 6](roadmap.md#6-feature-manifests-how-the-language-surface-is-admitted)'s rule was unmet for it. **It has one from 2026-09-05** — [bundle JSW-10-001](evidence/jsw-10-001/README.md) retains a whole-suite run under each of the two manifests, with the five verdicts reported and every `unsupported` family named, and the wide manifest's column is empty; the same bundle publishes each composition root as Native AOT and runs it. One machine, one RID, no Native AOT publish on it, no reviewer decision, and nothing here is accepted. **That last clause about the wide manifest's column stopped being true of this checkout on 2026-09-08** *(corrected 2026-09-08)*: the sentence said the bundle's run reported *"every `unsupported` family named, and the wide manifest's column is empty"*, which remains an exact description of the run of 2026-09-05 and is no longer a description of the tree — the wide front end now refuses a BigInt literal by name, so the wide run names a family and the column is not empty. The bundle is unedited and is still the only whole-suite figure a row here may cite. **A whole run over the pinned suite under this manifest now exists** — taken 2026-09-08 on `win-x64` from a working tree, coverage `whole`, 94,545 variants with pass 70,834, fail 13,315, unsupported 1,990, exhausted 60 and skipped 8,346, every one of the 1,990 being the BigInt literal meeting a refusal that names it — and a hand-re-based floor holds against it. **This evidence column does not cite that run and may not**: section 4 asks a row for a retained bundle and no bundle has been collected from it, so what it settles is the preamble's question and not this one, and roadmap [section 6](roadmap.md#6-feature-manifests-how-the-language-surface-is-admitted)'s rule for this manifest is met by the run of 2026-09-05 and by nothing newer. See the preamble paragraph added 2026-09-08 and [JSC-207](roadmap.corrections.md#jsc-207). |
| [PARTIAL] | **JS-7 — suspension** | **In progress** | [Bundle JSW-10-001](evidence/jsw-10-001/README.md), which demonstrates **some** of this gate and names every unmet clause in its own exclusions. **Suspension exists and is exercised by a third-party corpus rather than only by fixtures written here.** A generator, an async function, an async generator and `for await` are all admitted, the frame a suspension saves itself into is the executor's own, and the three drivers are told apart by `JsFrame.Suspension` — written by the instruction that left the dispatch loop, because an async generator's body is the first that can suspend two ways into one frame and the two mean opposite things to the driver receiving the value. The whole-suite run in that bundle scores every subtree the suspension families reach with an **empty `unsupported` column** — a statement about the run of 2026-09-05 that is still exactly true of it, and one a reader must not carry forward to the tree: **from 2026-09-08 the wide surface refuses a BigInt literal by name, so a wide run over the whole suite does name an unsupported family** *(corrected 2026-09-08; [JSC-207](roadmap.corrections.md#jsc-207))*, and the whole-suite run taken 2026-09-08 on `win-x64` from a working tree answers the shape of that question without moving this row: its `unsupported` column is **1,990 variants and every one is the BigInt literal**, so a subtree the suspension families reach appears in that column only where such a literal sits inside it, and **no construct this milestone owns is unsupported in it**. That run is not a bundle, this column does not cite it, and the figures here remain JSW-10-001's. `EnterBody` makes a generator bind its non-simple parameter list at the CALL rather than at the first `next` *([JSC-159](roadmap.corrections.md#jsc-159))*. | **The fifth step kind is produced from 2026-09-06, and most of this gate is still open.** A reserved entry point steps the job queue one turn at a time and answers `Suspended` with a continuation while anything is left; `Resume` and `Unwind` are implemented, the second dropping the queue without calling any of it. [Bundle JS-7-001](evidence/js-7-001/README.md) retains cases for: two pauses each resumed with every job running once in order, a second resume refused as `ResumeTokenConsumed`, a parked operation disposed unresumed with its queue dropped, the live-suspension bound answering `SuspendedOperationLimitReached`, and a host asking to pause told `ExternalSuspensionNotDeclared`. **That last one is a declaration made and withdrawn in the same change**: at core contract version 1 an executor cannot see that a host has asked it to pause, so declaring the row would be a promise kept by luck, and what this profile makes is a **guest** suspension *([JSC-194](roadmap.corrections.md#jsc-194))*. **Still open**: asynchronous instantiation is not declared and no instantiation parks, so the top-level-await clause is untouched; the residency bound has no case; nothing reads the budget snapshot across a pause; and the awaitable and timer absence scans are unwritten. No reviewer decision exists and the release gate refuses; one machine and one runtime identifier scored the suite; and the asynchronous module graph has no evaluation-order model — `AsyncModuleExecutionFulfilled` and `[[AsyncEvaluationOrder]]` are not implemented, which four variants of `test/language/module-code` ask for and which [JSC-166](roadmap.corrections.md#jsc-166) records as belonging to this family rather than to the module goal. |
| [PARTIAL] | **JS-8 — guest-initiated loads and the three compositions** | **In progress** | [Bundle JSW-10-001](evidence/jsw-10-001/README.md) — the same bundle, demonstrating **some** of this gate and naming every unmet clause in its own exclusions. **All four load shapes exist and each is refused where roadmap [section 11](roadmap.md#11-guest-initiated-loads-eval-the-function-constructor-dynamic-import-modules) says it should be**: `eval` and the `Function` constructor under `broiler.javascript.dynamic`, the module goal under `broiler.javascript.modules`, and a dynamic `import()` which is answered two ways — from the artifact's own request table when the specifier names a module the referrer already requested, so it is the same instance a static import got, and through the mediator otherwise *([JSC-161](roadmap.corrections.md#jsc-161))*. **The refusal for a declining composition happens at VERIFICATION with an invalid-artifact reason**, which is the clause bundle JS-4-001 recorded as unmet for `eval` and which section 3 of the new bundle demonstrates over three surfaces and three subtrees. | **Open, for what the bundle's exclusions name.** No reviewer decision, one machine, one runtime identifier. **A direct `eval` inside a function stays refused by name** — this profile resolves every binding at lowering, so evaluated source cannot see the calling frame — which is a published exclusion rather than a gap and is the largest cluster of the failing column that is not a defect. And a provider that answers two different compilations under one module key has answered two different modules: [JSC-161](roadmap.corrections.md#jsc-161) states that obligation rather than enforcing it, because enforcing it means comparing two compilations of a module this profile is not allowed to compile. |
| [PARTIAL] | **JS-9 — adversarial input, agents, soak** | **In progress** | [Bundle JS-9-001](evidence/js-9/README.md): a **seeded mutation fuzz target over two of roadmap [section 7](roadmap.md#7-the-bytecode-format-and-the-verifier)'s four surfaces** — the verifier, and the executor over verified-but-adversarial artifacts — **which is not the guided target the section asks for**: it draws every mutant from the fixed retained corpus and takes no feedback from what a mutant reached, and this row and the bundle's own header called it coverage-guided until 2026-09-01, when both were corrected and no retained log was edited ([JSC-38](roadmap.corrections.md#jsc-38)). The target in the checkout takes feedback now and the retained sessions predate it, which the closing column states. Four retained sessions of 25,000 iterations each, seeded from the 60-entry manifest, with **no counterexample**: about four thousand mutants verified and were instantiated and invoked, and every fault the executor produced carried this profile's own typed payload. A session is a total function of its seed and its seed corpus — no wall clock, no thread count — and **a session that answers the same way every time, or that never reaches the executor, exits non-zero** rather than reporting clean iterations it did not earn. One fuzz control: the verifier's constant-index check removed, found at a named iteration, reverted. **[Bundle JS-9-002](evidence/js-9-002/README.md) adds the two host-level exercises**: two runtimes under one aggregate budget spend one total — 28 invocations completed and 100 refused, the parent spending exactly its allowance, and **which sibling was refused is deliberately not asserted** because the order is a race; disposing a parent with a live child is refused and accepted after; a sealed parent admits no further runtime; and a soak of **2,000 create-run-dispose cycles** reaches a heap plateau **under JIT and trimming and NOT under Native AOT**, where the same check on the same code grows by a factor of 2.30 against a band of 2.0 and the run exits 1. **Both bundles' READMEs summarised that run as “6 runs, all exit 0”, which their own `publish-and-run.log` contradicts**; each now carries a dated correction and the logs are unedited. **[Bundle JS-9-003](evidence/js-9-003/README.md)** adds the last clause of the gate that needs nothing unbuilt: a **mutated corpus entry** — one byte of a control entry and one of a malformed entry — is detected by the replay, which reports the changed triple *and* the hash mismatch, and is restored byte for byte. Every other control in this component injects into source; that one injects into the retained bytes, which is the direction that would otherwise be taken on trust. | **Both of the two unfuzzed surfaces are fuzzed from 2026-09-06, and the sentence that covered them was wrong about both.** It said they were unfuzzed BECAUSE ABSENT. The front end stopped being absent the day JS-3b wrote it ([JSC-47](roadmap.corrections.md#jsc-47)), and **the regular-expression matcher stopped being absent when the workload programme replaced the translation onto the platform's engine** — so what actually left both uncovered is that the retained sessions mutate ARTIFACTS while those two consume text a program wrote. **A source session now reaches the tokenizer, the parser and the lowering**: [bundle JS-7-001](evidence/js-7-001/README.md) retains two, run by the root that carries the lowering. **What they demonstrate is reach and not exploration**, and the bundle says so: every answer they produced was already reached by the seed corpus alone, so nothing was kept and the guidance loop never fired. **And the matcher is reached from 2026-09-06 too**, which retires the last of the four: it stopped being absent when the workload programme wrote one here, so the row's *waits on JS-6* had been wrong for as long as its sentence about the front end was *([JSC-196](roadmap.corrections.md#jsc-196))*. Both halves of its input are mutated, and unlike the source session its seed pool grows until it reaches its declared ceiling. [Bundle JS-9-005](evidence/js-9-005/README.md) retains it, **with the control that makes a clean session worth reading**: one declared refusal is turned into an ordinary exception and the session has to name the pattern and subject that reach it. **Reached is not explored** — a bounded number of iterations from stated seeds says nothing about a hand-written backtracking engine of some thousands of lines, and the bundle's exclusions say so. **And the artifact sessions are re-run over the corpus as it stands**, which is what update rule 5 asks of evidence taken over a different population — answered for those sessions and not for the earlier bundles, whose logs stay unedited. **The guidance clause is built in the checkout and is not closed.** No session was guided at all until 2026-09-01: the mutator drew from the retained corpus and nothing a mutant reached fed back into what it drew from next. It does now — a mutant whose published answer no seed artifact produces is kept as a further seed, the pool opens as the retained corpus and grows, and the declining host rotates through one vector per exhaustion dimension rather than tightening four at once, which is what lets a session reach the three arms it could not and attribute the four it could. **The signal is the answer this profile publishes and not an edge**, so two paths to one answer are one signal and a defect on a path that answers like its neighbour is invisible to the guidance; instrumenting for anything finer would put a coverage host in a published closure or change the assembly under test, and [JSD-0013](decisions/0013-the-fuzz-sessions-coverage-signal.md) records the refusal and what would falsify it ([JSC-42](roadmap.corrections.md#jsc-42)). **What a session judges about itself is its loop and not its growth**: how much a seed set grows is a fact about the corpus as much as about the mutator, so a session fails when it offered fewer mutants to the pool than it drew, and the composition asserts separately that the pool keeps a new answer and refuses a repeat. **Retained sessions are guided since 2026-09-02** ([Bundle JS-9-004](evidence/js-9-004/README.md)): four sessions of 25,000 iterations each, every one reporting what it kept. The four in [Bundle JS-9-001](evidence/js-9/README.md) were collected before any of this and their logs stay unedited. **Collecting it found the harness describing sessions that no longer existed** - the header written into every retained `fuzz.log` still said `NOT coverage-guided` and `no session in this log closes it`, four lines above sessions printing what they had kept, so a collection run before the fix would have retained a log denying its own output. That header has now been wrong in BOTH directions, having once claimed coverage-guidance the mutator did not have, and it says so. **And the yield is one or two answers per session**, which the bundle puts first rather than leaving a reader to assume: 25,000 iterations move the pool from 66 artifacts to 67 or 68, because the signal is the published answer and this profile's vocabulary of answers over a slice-scope corpus is small. Guidance being present is not guidance being effective, and only the former is claimed. **The corpus is still slice-scope, not full-format**; there is no retained-bytes report over an object model that does not exist; no agents; and no session or soak budget — the seeds, the iteration counts and the cycle count are stated so a run is reproducible, not because any of them is a number something justifies. The soak's plateau is a band and not a measurement. **And a second false signal in the same check was found on 2026-09-03 and removed** ([JSC-48](roadmap.corrections.md#jsc-48)): the plateau reading was coupled to what the process allocated BEFORE the soak, because two forced collections in a whole run leave the final number holding heap the collector has not returned. Growing this profile's retained corpus from 66 entries to 91 was enough to push it past the band on macOS under Native AOT, on both architectures, byte-identically across three runs, while `win-x64`, `linux-x64` and the Android head stayed flat. The check samples the heap sixteen times across the run now and prints the curve; **no band was widened and no threshold moved**, and the sampling makes the check stricter rather than kinder because a real leak grows live bytes whatever the collection frequency. **It closes nothing** — the plateau clause needs a retained bundle and none has been collected since. **The Native AOT failure this row carried is diagnosed and the check is corrected**, on 2026-09-01: it was **not** a per-cycle retention. Running 2,000, 8,000 and 16,000 cycles produced a final heap identical to the byte — eight times the work, same heap — and sampling out to 20,000 cycles showed one step and then a heap that did not move for 19,500 consecutive cycles. The growth is **one-time warm-up**, and the baseline was read before it finished: under Native AOT the heap settles at about cycle 1,000, where the check sampled at cycle 99. Under JIT the runtime's own allocation front-loads and the heap is already settled by cycle 99, which is why the same code read 0.95 there and 2.30 here. **The band was not widened** — the baseline moved to the midpoint of the run, so both readings are after warm-up in every publish mode, and the band was **tightened** from 2.0 to 1.20 because the midpoint form makes 2.0 unreachable by any linear leak. **A negative control now injects a per-cycle retention**, which nothing did before and whose absence is why the defect survived. Every figure above is an **observed repository-state fact** under section 1's third category: it explains the status and satisfies no gate. **The clause is not closed here** — closing it needs a retained bundle, which is JS-9's, and none has been collected since the correction. **Both composition roots are now published and run on every declared RID by the component's own CI lane, which also runs the four fuzz sessions, the corpus-integrity mutation and — since the correction — the soak itself, against the published image** — none of which it did when this failure reached two bundles unnoticed. The soak was briefly excluded from that lane on the ground that a heap reading on a shared runner attributes to nothing; that was true of the old check's absolute reading and is not true of the corrected check's ratio, which repeated dispatched runs across three operating systems settled rather than argued — the lane runs two of those three since 2026-09-01, when it was brought back to the component's declared RID matrix, and the third reading stands as a record of what ran rather than as a claim about a platform. **Those readings are cited nowhere as a figure and this ledger states none of them**, because they were taken in lane runs that retain nothing: under update rule 10 a number with no retained record behind it is not a number this file may carry, and what the checkout holds is the check, its band and the control that makes it fail. **The lane advances nothing here either**: it collects no bundle, so it is a regression signal between collections and never a row in this table, and **a green lane is not evidence that the plateau passes**. The corpus grows from JS-1 onward, which is why this could start before JS-8. **The seven-dimension clause this row opened on 2026-09-01 is now built in the checkout and is not closed.** Roadmap section 7 names **seven** budget dimensions a verification can answer `ResourceExhaustion` on — it named four until that date, and the verifier's allocator, work-charge and poll arms name three more ([JSC-39](roadmap.corrections.md#jsc-39)) — and asks for a corpus entry per dimension because an exhaustion answer carries no diagnostic code and the registry's both-directions binding therefore reaches none of them. Where the row previously reported one entry, an ordering assertion, two categories buried in a fuzz histogram and three dimensions reached by nothing, the checkout now holds: a manifest with a **dimension and scope column**, **seven entries**, one per dimension, each presenting the same well-formed program to a host that declined it on exactly one ceiling; and **rule N11**, which reads every resource-exhaustion answer out of the verifier's own source and holds it to an entry that pins it, in both directions and against the core's two enumerations — the clause rule N7 could not reach, for the answers that carry no code. Landing it **found that artifact bytes is not this profile's answer at all**: the core compares the payload length one call before the verifier is entered, so the verifier's two artifact-bytes arms are unreachable through any host ceiling and are defensive ([JSC-41](roadmap.corrections.md#jsc-41)). The scope column earns itself on the same evidence: the reader's ceilings answer at `Artifact` and the three allowances answer at `Runtime`, because the meter reports the level that refused, and a row recording the dimension alone would have hidden it. **The corpus grows from 60 entries to 66**, which is where a reader tracing the count across three rows meets this step. **None of that closes the clause**: closing it needs a retained bundle and none has been collected since, and under update rule 5 the four retained fuzz sessions are now evidence over a different population — they were seeded from the 60-entry manifest and this checkout holds 66, so they recertify nothing about the corpus as it stands and the next collection re-runs them. This milestone owns the clause, and the delivery file's exit gate carries it. |
| [PARTIAL] | **JS-10 — baselines, packaging, support table, release gate** | **In progress** | [Bundle JS-10-001](evidence/js-10-001/README.md), phase F9's slice R1 under proposed [JSD-0059](decisions/0059-the-release-under-the-mvp-programme.md): **the measurement lane exists** - the conformance root's measurement children and `eng/measure-js-baselines.py`, under roadmap section 17's eight rules - and it has taken the two figures sections 16 and 18 reopen against, on a JIT and a Native AOT arm on `linux-x64`: verification costs 40.2643 and 49.1986 ns per byte, and a cold start 276,954,782.8 and 4,485,046.9 ns, each resolving above its A/A lane. **The baseline register exists**, [`docs/baselines.md`](baselines.md), and rule **N33** holds it to the bundle in both directions. **The support table is drafted and not issued** (slice R2, proposed [JSD-0060](decisions/0060-the-support-table-drafted.md)): [`docs/support.md`](support.md) carries every cell release gate 1 names, each row with an evidence cell, and rules **N34**, **N35** and **N36** hold the cells a mechanism can read to the checkout, the extraction-gate state to carrying no verdict and no other profile's identifier, and the suppression inventory - none - to a scan of the family's sources. **The packages are frozen and consumed** (slice R3, proposed [JSD-0061](decisions/0061-packages-consumers-and-the-release-candidate.md)): the family's four packages in a [baseline](packages.md) rule **N37** holds in both directions, and bundle [JS-10-002](evidence/js-10-002/README.md) shows a pristine consumer restoring and running with upstream unreachable, rolling back to the published `0.1.0-preview.5` and forward, and running as Native AOT. **A release-candidate run exists** from a clean commit, bundle [JS-10-003](evidence/js-10-003/README.md): four whole runs, one per manifest and form, each with its totals, failure manifest and effective limit vector; the bytecode floor holds. **The release gate refuses** (slice R4, proposed [JSD-0062](decisions/0062-the-release-gate-that-refuses.md)), naming each blocker in [its register](release-gate.md), which rule **N38** holds to it. The language-specification edition and the conformance-suite revision are both pinned by immutable identifier (section 3). **The four JavaScript roots' catalogs and closures are retained again**, in bundle [JS-10-004](evidence/js-10-004/README.md), collected 2026-10-11: each root published and run under JIT, trimming and Native AOT on `win-x64`, every exit zero. It replaces, as the composition register's evidence, three closure reports that had been edited after retention ([JSC-290](roadmap.corrections.md#jsc-290)). It was collected from a dirty tree, without negative controls or fuzzing, and its suite log carries the K4 failure it exists to end. It advances no clause beyond what it retains. | **Every clause the release gate names is open**: the table is not issued, no composition is advertised and no RID claimed, no relevant unit carries a human decision, two package versions were published before review, three notices rows are unconfirmed and the Intl data has none, six operational holders are vacant and there is no security intake, gates 3 to 6 are read by no mechanism, and the native form's ratchet was not compared on `linux-x64`. **What no slice may do stays open after all four**: no support table is issued, no RID is claimed, no composition is advertised, no package is published by this milestone, no operational role is filled by a document, and **no named human has recorded a decision on any relevant unit** - the largest single-owner task in the programme, which must be scheduled rather than assumed. One machine, one RID; no reviewer decision exists and nothing here is accepted. |
| [FULL] | **JSB-1 — determinism over bytecode, before determinism over machine code** *(a stage of the [backend roadmap](roadmap.backends.md#jsb-1--determinism-over-bytecode-before-determinism-over-machine-code); row added 2026-11-15, at the programme's SJL-13.5, by [JSD-0083](decisions/0083-the-shared-syntax-library-and-the-wide-path.md)'s decision D34: [JSC-330](roadmap.corrections.md#jsc-330))* | **In progress**: its gate read met on the bundle, and not accepted | Bundle [`sjl-13-001`](../../../docs/evidence/sjl-13-001/README.md)'s part C, its two wide-lowering rows, which decision D34 names as this stage's judge. "The wide lowering is deterministic", in the slice compiler's `--checks` beside the slice front end's "the lowering is deterministic", compiles each source of its population twice in turn and twice at once on two threads and passes at step 1's base and after commit, as the bundle names them; "the wide lowering declares lexical names in source order" passes at both; control K1, the order reversed, makes it fail, and K2, the order shuffled per compilation, makes the determinism row fail, each watched passing after its revert; and [JSC-319](roadmap.corrections.md#jsc-319) is the corrections entry the gate asks for, recording which half of the determinism claim the rows cover and which they do not. Bundle [`sjl-13-002`](../../../docs/evidence/sjl-13-002/README.md)'s part C holds the same rows and controls at step 2, where the lowering reads the shared tree. | **Acceptance**, which needs an owner's and a reviewer's decision; one person holds every role (EX-30). What JSC-319 records as not covered stays not covered: an order that varies only between processes, identity across machines, and machine code. |

*(Added 2026-11-15, at the programme's SJL-13.5.)* The paragraphs before the table read "Nine rows are `[PARTIAL]` and
the remaining three are `[NONE]`" and "Twelve rows, not eleven". JS-2's row moved from `[NONE]` to `[FULL]`
([JSC-329](roadmap.corrections.md#jsc-329)), and the table gains a row for the backend roadmap's stage JSB-1, which is
not one of this profile's milestones and which decision D34 of
[JSD-0083](decisions/0083-the-shared-syntax-library-and-the-wide-path.md) brings into it
([JSC-330](roadmap.corrections.md#jsc-330)). The milestone set is unchanged. The first sentence quoted did not match
the table before this change either; the table is the count, and this ledger's update rule 10 keeps counts out of
prose. The paragraphs are kept as written.

### What the construct census measured, and what it is not

**Everything in this subsection is observed repository state under section 1's third category. It
satisfies no gate, advances no row, and is not a conformance result.** It is recorded because the
roadmap's remaining scope — JS-4's object model, JS-5's calls, JS-6's library — has been argued
from what a JavaScript engine is generally assumed to need, and there is now a measurement instead.

**The instrument.** The producer composition grew a `--census` mode on 2026-09-03: it reads a
directory of JavaScript, parses each file, and ranks the constructs the declared manifest excludes
by **how many files need them** and by how often they occur. Since 2026-09-03 it also reports what
that ranking would *buy*: how many constructs each file needs, and how many whole files become
compilable as the ranked constructs are admitted in order. It keeps no copy of what it reads.
**It is not the conformance oracle** [section 14](roadmap.md#14-the-conformance-oracle) specifies
and has none of that instrument's parts — no pinned suite revision, no content-independent
sharding, no self-check proving a failing test comes back as a failure, no per-host-mode totals and
no ratchet — so no number below may be read as a score, and the suite-revision dependency in
section 3 is untouched by it.

**Two bodies of code were measured, and neither entered this repository.** Retrieving, hashing and
archiving third-party material is the human action section 3 records as open, and a census that
takes a path performs none of it.

| Measured | Files | Parsed | Contain nothing outside the manifest |
|---|---:|---:|---:|
| The Octane checkout, every `.js` file in it | 24 | 24 | **0** |
| — of which are benchmark sources | 17 | 17 | **0** |
| test262 | 53,771 | 52,330 | **141** |

**The twenty-four are not twenty-four benchmarks, and the first row said so until 2026-09-03**
*(corrected: [JSC-55](roadmap.corrections.md#jsc-55))*. Three are the demonstration page's own
assets — jQuery and two Bootstrap plugins, shipped so the checkout's `index.html` renders — one is
the harness that defines the benchmark type, one is the runner, and two are data blobs a benchmark
reads rather than code it runs. **Seventeen are benchmark sources**, and the second row is the one
a scope decision should be read from.

**What Octane needs, by files of twenty-four:** a string value (24), a call (23), a function (23),
a property access (21), then an array literal, a loose equality, `new`, `null` and `return` (20
each), a computed property access and `this` (19), `++` or `--` (18), an object literal (16).
**`==` appears in twenty of the twenty-four**, which is worth naming because
[JSD-0014](decisions/0014-the-source-front-end-and-the-verification-boundary.md) refuses to lower
it onto `===` — that would answer a conformance case wrongly rather than decline it — so those
files need a semantic this profile has deliberately declined to fake.

**And what that ranking buys is the opposite of what it suggests.** A list ordered by how many
files need a construct invites "buy the top of it first". The number a scope decision actually
wants is what buying the top *k* would admit, and the census reports that curve beside the ranking
so the two cannot be read apart:

| Admitting, in the ranked order over the seventeen | Benchmark sources this profile could then compile |
|---|---:|
| the first 13 — array literal, call, function, `==`, `new`, `null`, string value, member access, `return`, `this`, `++`/`--`, computed member access, `throw` | **0** |
| the first 14 (adding compound assignment) | 1 |
| the first 15 (adding the object literal) | 3 |
| the first 17 (adding `typeof` and `~`) | 6 |
| the first 21 (adding `switch`, `try`, `delete`, the comma operator) | 10 |
| all 28 | 17 |

**Thirteen constructs buy nothing.** There is no cheap partial win here: the nearest benchmark
source needs nine constructs and the median needs sixteen. Over the twenty-four-file corpus one
construct does admit one whole file, which reads as a first win and is not one — the file is
`typescript-input.js`, a data blob.

**The two corpora rank differently, which is the point of separating them.** Over the seventeen,
the array literal and `==` join the tier every file needs; over the twenty-four they do not, because
jQuery and the page assets dilute them.

**The curve is along one ranking and is not a smallest set.** The order is the census's own, by how
many files need a construct, which is a reasonable order to buy things in and is not the cheapest
set that would admit some file. Reading it as a minimum would overstate what it proves.

**And the census and the shipped host disagree about two of the twenty-four**
*(corrected: [JSC-57](roadmap.corrections.md#jsc-57))*. The census reads at the largest nesting
bound the parser supports, deliberately, because it wants to read the file rather than enforce this
build's conservative default — so it reports all 24 as parsed. **The end-user host at its default
bound of 64 refuses two of them before the manifest is consulted at all**, with
`2103:NestingTooDeep`: `earley-boyer.js` and `mandreel.js` nest deeper than 64 levels. Raise the
bound and both get past the parser and are refused by the manifest instead. Both numbers are right
and they answer different questions — the census measures **the language**, the host at its default
measures **the product** — and what was missing until now is that nothing said so, in the direction
that flatters. It also means those two files report a diagnostic that says nothing about the
manifest, which is what a reader of this table wants to know about. **Whether 64 is the right
default for a host is not decided by this row**; it now has a measurement behind it and still needs
an owner.

**The test262 row was re-derived on 2026-09-03 at a named ref, and this paragraph said it could
not be.** It could not, when it was written: the checkout the first census read was gone. One was
then retrieved to a temporary directory at ref `ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e` and the
census re-run — **53,469 files, 52,038 parsed, and 141 containing nothing outside the manifest**.
The 141 matches the figure first recorded exactly; the file counts differ by 302 because the ref
differs, and the first census's ref was never written down. **Neither body of code is in this
repository and neither may be**: a census takes a path, the checkout was left where it was, and
retrieving, hashing and archiving as evidence is the human action section 3 still records as open —
a tarball fetched for one sweep performs the first two of those three and not the third.

**What test262 needs, by files of fifty-three thousand:** a call (51,570), a property access
(45,578), a string value (42,615), an object literal (26,278), a function (23,374), `new` (22,766),
an array literal (17,750). The two lists agree on their first five, which is the useful part: the
benchmark and the suite are not asking for different languages.

**The census found four defects in the front end and each was fixed with the measurement that
found it.** Unknown escape sequences were refused, though `\q` is `q` in the language, and that
alone rejected eight of Octane's twenty-four files. Numeric separators and BigInt suffixes were
refused, which was 2,362 test262 files. Private names and unicode escapes in identifiers were
refused, which was another 5,034. And **a lone surrogate threw out of the tokenizer**, which is a
fault escaping a pass whose contract is that it refuses rather than throws; it killed a whole
census run, and the census counts faults separately now rather than dying of one, because a tool
that stops at the first fault measures nothing. Parsing went from 84.3 per cent of test262 to
**97.3 per cent** across those fixes.

**What the remaining 1,441 unparsed files are is not claimed.** A large part of test262 is negative
tests whose whole purpose is to be syntactically invalid, so some of that number is this instrument
working; the rest is grammar this parser does not have. **Nothing here separates the two**, and a
reader must not read 97.3 per cent as a conformance figure or the remainder as a defect count.

### What running real material through the product path found, and what it did not settle

**Three instruments were pointed at the same retrieved test262 checkout on 2026-09-03** — the
end-user host, the construct census and the conformance harness — and they answer three different
questions. Retained in [Bundle JS-3B-001](evidence/js-3b-001/README.md). **The checkout was
retrieved to a temporary directory, read, and left there; no suite file is in this repository, no
floor is set over any figure below, and section 3's dependency is not closed by them** — it asks
for material retrieved, hashed **and archived**, and the third of those did not happen.

**The end-user host, over 53,469 files.** This is what a person pointing the shipped tool at the
suite sees:

| Outcome | Files | What it means |
|---|---:|---|
| Completed | 103 | bodies that happen to lie inside this manifest, run as programs |
| Refused at the source seam | 53,337 | of which **51,125** are `ConstructOutsideManifest` |
| Spent the allowance | 16 | verification is charged work and these files are large |
| **Artifact refused by this profile's own verifier** | **0**, and it was 13 | the defect is repaired *(corrected: [JSC-58](roadmap.corrections.md#jsc-58), [JSC-60](roadmap.corrections.md#jsc-60))* |

**The thirteen were the finding, and they are repaired.** Every one was `for (…) { break; }`, and
the compiler's own remark had named a different shape — a loop with no exit — as the one it cannot
emit. A body that always breaks leaves the update and the back-edge unreachable, which is ordinary
JavaScript; the lowering now emits a loop's continuation only where something reaches it, and
**completions over the same 53,469 files went from 103 to 116 — the thirteen, and nothing else**
*(corrected: [JSC-60](roadmap.corrections.md#jsc-60))*.

**The number that did not move is worth as much.** The harness's totals over the same suite are
identical before and after: the thirteen are positive tests needing the assertion prelude, so it
never selected them. **A repair visible to every instrument would have been a repair to something
else.** And the analysis is conservative in one direction — unsure means reachable, which is what
the lowering did unconditionally before — so the only bytes that can move belong to programs the
verifier was already refusing, and **the retained corpus regenerated byte-identical**. A loop with
no exit at all is still refused, is still the format's answer, and is pinned separately so one
change cannot claim both.

**The conformance harness, in the ingested dialect.** This is the first external correctness signal
this component has had, and the column to read is the one nobody would look at:

| | Selected | Executed | Passed | Failed | **Declined as unscorable** |
|---|---:|---:|---:|---:|---:|
| Script | 8,360 | 1,184 | 1,167 | 17 | **7,176** |
| Module | 212 | 22 | 21 | 1 | **190** |

57,421 candidates, 48,849 unselectable — almost all needing the assertion prelude this manifest
admits no call to load — and 8,572 selected, which is the parse-and-early-error slice.

**7,365 of the 7,366 declined cases were declined because the refusal was
`ConstructOutsideManifest`**, and every one is a negative test whose declared expectation is that a
refusal happens. **A harness comparing outcomes would have scored all 7,365 as passes and reported
8,535 of 8,553 — 99.8 per cent.** That is the number [JSC-54](roadmap.corrections.md#jsc-54)'s rule
exists to refuse, and this is the first time it has been measured rather than argued. What the rule
leaves is **1,170 of 1,188 scored**.

**The eighteen failures are three groups, and only two of them are gaps in this component** — all of which are now repaired, which the section below measures. Six
are hashbang comments — `#!` opening a script, which is in the language and which this tokenizer
does not know. Eight are the temporal dead zone: `let`/`const` used before initialisation must
throw a runtime `ReferenceError` and this profile answers `undefined`, so the dead zone is not
implemented. **Four are `using` declarations, and those four should not have been scored at all**:
the construct is a proposal, the harness can filter by the suite's own feature metadata, and this
run did not pass a filter. That is a mistake in how the run was made — and it is also the first
concrete cost of section 3's *unpinned language edition*, because which constructs are in the
edition is exactly what decides whether such a test applies. *(Both halves of that sentence were
wrong and are corrected: [JSC-66](roadmap.corrections.md#jsc-66). The harness had no way to exclude
by feature at all — `--features` is an inclusion filter and no value of it removes one feature —
and the cost was not four failures but **117 passes this run had not earned**, over the same
construct.)*

**Two files of the 53,469 were refused by the dialect reader and both refusals were its own
defects** *(corrected: [JSC-59](roadmap.corrections.md#jsc-59))*: a file written with carriage
returns alone, and a file whose whole metadata block is indented. Neither was reachable from any
check this component wrote, because every fixture and every check used LF and a block at the
margin. **A reader's fidelity is measured against material nobody here authored, or against its
author's habits.**

**What none of this is.** Not an accepted milestone, not a floor, not a supported claim, and not a
conformance total anybody may quote: the pin is over a transient checkout, the language edition is
unpinned, one run passed no feature filter, and the harness scored 1,188 cases of a suite of
53,469. What it is, is the first time this component has been told something about itself by
material it did not write.

### What the first external signal was worth, measured by what it changed

**Between them, the runs above found four defects and three of the four are repaired.** The table
is the whole of the case for pointing a real suite at this component, and it is small enough to
read:

| Found | Where it showed | Repaired |
|---|---|---|
| A loop whose body always breaks emits a continuation nothing reaches | the host: 13 artifact refusals | **yes** *(corrected: [JSC-58](roadmap.corrections.md#jsc-58), [JSC-60](roadmap.corrections.md#jsc-60))* |
| `#!` opening a source text is a comment and the tokenizer refused it | the harness: 6 failures | **yes** *(corrected: [JSC-61](roadmap.corrections.md#jsc-61))* |
| The temporal dead zone was **unexpressible**: no instruction in format version 1 could fail | the harness: 8 failures | **yes** *(corrected: [JSC-62](roadmap.corrections.md#jsc-62))* |
| Two files the dialect reader could not read | the harness refusing the suite | **yes** *(corrected: [JSC-59](roadmap.corrections.md#jsc-59))* |

**The harness's failures went from 18 to 4, and the four that remain are not a gap in this
component.** They are `using` declarations — a proposal — scored because the run passed no feature
filter. The suite carries the metadata to exclude them and the harness can read it; what decides
whether such a test applies at all is the **language edition**, which
[section 3](#3-open-external-dependencies) records as unpinned. That row now has a cost attached to
it rather than only a description. *(Corrected: [JSC-66](roadmap.corrections.md#jsc-66) — the
harness could read the metadata and could not act on it, and the four failures were the smaller
half of what that cost.)*

| | before | after |
|---|---:|---:|
| Executed | 1,188 | 1,205 |
| Passed | 1,170 | **1,201** |
| Failed | 18 | **4** |
| Declined as unscorable | 7,366 | 7,367 |

**And the host's own sweep of the same 53,469 files moved in four columns**, each for a reason
named above: 103 → **117** completed, 13 → **0** artifact refusals, 53,337 → **53,332** refused at
the source seam as five hashbang files began to parse, and **4 faults** where there were none —
programs that now throw the `ReferenceError` the dead zone requires.

**One of the six hashbang files is now DECLINED rather than passed**, and that is the honest
outcome rather than a shortfall: it parses past the hashbang and then needs a construct this
manifest does not admit, so the refusal is not a language answer and
[JSC-54](roadmap.corrections.md#jsc-54)'s rule reports it unscorable.

**Two safety properties held across all three repairs**, and both are checks rather than claims.
**The retained corpus regenerated byte-identical** after each — no artifact whose bytes are pinned
was touched. And the reachability analysis answers "reachable" wherever it is unsure, which is what
the lowering did unconditionally before, so the only bytes that could move belonged to programs the
verifier was already refusing.

**The write half is taken too, and it moved no number** *(corrected:
[JSC-63](roadmap.corrections.md#jsc-63))*. `x = 1; let x;` is a `ReferenceError` in the language and
now is one here. **Every suite figure above is identical before and after**: the cases that would
exercise a write in the dead zone are not in the selectable slice, because they need the assertion
prelude this manifest admits no call to load. **It is a repair the language required and the suite
did not ask for**, pinned in the host's acceptance suite because that is the only instrument here
that can hold it. Taking it also forced the opcode's contract to change — it declared a push and a
write replaces an instruction that pops, so it is a guard that moves nothing and stands before the
instruction it prevents.

**Dead code after a terminator is repaired too, and the reason it was declined was wrong**
*(corrected: [JSC-64](roadmap.corrections.md#jsc-64))*. It was declined because "a slot the executor
never wrote is a state this profile does not guarantee" — and the executor writes `undefined` into
**every** local when the instance is built, in a loop, with a comment saying that is what `var`
does in the language. **Two remarks in two assemblies, and the more pessimistic one was the one
consulted.** A block now stops being lowered after a statement control cannot pass; the program
body does not, because its tail is the `Return`.

**Neither of the last two repairs moved a number**, and both are pinned in the host's acceptance
suite because that is the only instrument here that can hold them: no file of test262's selectable
slice writes to a binding in its dead zone or carries dead code after a terminator, since those
cases live behind an assertion prelude this manifest admits no call to load.

**And the shape that was called the format's answer three times is repaired too** *(corrected:
[JSC-65](roadmap.corrections.md#jsc-65))*. A loop nothing can leave makes everything after it
unreachable including the program's tail, and suppressing a tail was said to leave a function with
no terminator. **The verifier's rule is that every REACHABLE PATH ends in a return, and such a loop
has no path that ends at all** — the code finishes on a backward jump rather than by falling off the
end. The sentence was true of every other way of reaching the end and not of this one, and the
difference went unchecked through two repairs of its neighbours. `for (;;) { var x = 1; }` now runs
until it spends its allowance, which is what an infinite loop is.

**It needed a second repair to work, and that one is the interesting half.** `while (true)` emitted
a `JumpIfFalse` past the loop that no execution takes; once the tail was suppressed its target sat
past the end of the code and the verifier refused the jump target instead — a different diagnostic
for the same mistake. **A test that can never be false is not a branch.**

**One retained artifact changed bytes, the first in this whole sequence.**
`source-break-leaves-the-loop` lost a test and a branch; **its recorded answer is unchanged at `3`**
and the replay confirms it. An artifact whose bytes move without its answer moving is exactly the
event the corpus manifest exists to make visible.

**All three unreachable-code shapes are repaired.** The directory that pinned them was called
`known-defects`; it holds none.

### The last four failures were not failures, and removing them cost 117 passes

*(Corrected: [JSC-66](roadmap.corrections.md#jsc-66).)* The four `using` cases were the visible end
of something larger. **The run scored 121 cases claiming that construct and 117 of them passed** —
every one a refusal this front end makes because it has **no production for `using` in any
spelling**, agreeing with a test that declared a `SyntaxError` for one particular malformed
spelling. The outcomes match and the reasons are unrelated, which is the bug
[JSC-54](roadmap.corrections.md#jsc-54) exists to refuse, arriving through the one door that rule
cannot see: its question is whether a refusal was a language answer, and `ExpectedToken` is one —
672 of this run's 1,201 passes rested on that code. **What no rule here could ask was whether the
test was about this language at all.**

**The suite answers that, and the harness now reads its answer.** An ingested suite ships a
`features.txt` that splits its own flags into proposals and published constructs, and says in its
own prose that the proposed section exists so consumers can omit it. Reading it is **required**: a
run whose suite carries no readable list stops, in the same voice as a run pointed at a suite with
no pin.
[JSD-0018](decisions/0018-which-tests-are-about-this-language-and-who-decides.md) records the four
alternatives this rejected, the one that was never available — reclassifying `ExpectedToken`, which
most of the honest passes rest on — and why the exclusion is its own counted stage rather than a
column added to the run's own filter.

| | before | after |
|---|---:|---:|
| Executed | 1,205 | **1,084** |
| Passed | 1,201 | **1,084** |
| Failed | 4 | **0** |
| Candidates excluded for claiming a proposal | 0 | **8,304** |

**The passes fell by 117 and nothing was repaired to make that happen**, which is the whole of why
this is worth reading: a change that removed four failures and left the passes where they were
would have been the same change with its cost hidden. **Every remaining scored case claims a
construct of a published edition or claims nothing at all**, which is a census over the run rather
than a reading of the code.

**The reader's one silent failure mode is pinned by a check and by a control.** The list writes
`##` for comments inside a section as well as for its headings — the pinned checkout does it twice
— so a reader keying on the prefix would end the proposed section early and lose **twelve of its
twenty-one proposals** while reporting the same shape of success. **And two of this change's own
new checks passed under their own negative controls** and were repaired before it landed; the six
controls now each fail exactly the check that names them.

**This narrows section 3's unpinned language edition and does not close it.** What is read is one
suite's opinion of its own flags at one revision. A construct that suite has not flagged is still
scored on whatever this front end happens to do with it.

### The language edition is pinned and archived, and it checked three claims and found one disagreement

*(Corrected: [JSC-67](roadmap.corrections.md#jsc-67); recorded in
[JSD-0019](decisions/0019-the-pinned-language-edition-and-what-two-of-three-actions-buy.md).)* The
edition row had stood open since JS-0 on a reason that was correct every time it was given — an
edition nobody has retrieved would be a pin in name only — and was written as though there were two
states. Roadmap [section 24](roadmap.gates.md#24-specification-and-platform-references) defines
three, and the pin passed through the middle one — **retrieved and hashed and not archived is a
provisional pin carrying a named exclusion** — for the few hours between being taken and being
completed. **All three actions are done: the document is archived in this repository**, under the
Ecma alternative copyright notice, which permits redistribution on three conditions this change
meets rather than argues about.

**The pin actually taken** is ECMA-262, 17th edition (ES2026), at `tc39/ecma262` commit
`0248456c758431e4bb8e5d26333ff1865123c9cd`, `spec.html` of 2,978,793 bytes hashing to
`ce7bc30174061fd8d212270b81cf6511661180c1e174f6911d10ced0581527b0`. A **commit** rather than the
`es2026` tag, because a tag can be moved; the published edition rather than `es2026-errata`, because
errata accumulate and pinning them means pinning a moving target under a name that sounds fixed.

**Three claims this component had made in prose are now checked against a fixed document**, and all
three hold: `#!` is a comment from ES2023 and not from ES2022 ([JSC-61](roadmap.corrections.md#jsc-61));
`using` declarations are in no published edition, which is the premise
[JSC-66](roadmap.corrections.md#jsc-66) removed 121 cases on; and a binding used before its
initialiser is a runtime `ReferenceError` ([JSC-62](roadmap.corrections.md#jsc-62)).

**And the second authority disagreed with the first once, which is what a second authority is
for.** Of the twenty-one flags the pinned checkout calls proposals, twenty carry no marker in the
pinned edition and one does: **`regexp-duplicate-named-groups` is in ES2025 and ES2026** while the
suite still calls it a proposal, so JSC-66's exclusion removes **19 files that are about this
language**. It moves no figure — none of the 19 was scored even by the run that had no exclusion at
all — and what changes is that the risk JSD-0018 recorded without a size now has one. *(Since
2026-12-24 the proposal is admitted and its files are scored, [JSC-333](roadmap.corrections.md#jsc-333).)*

**The pin is declared in code so a run states it and one edit cannot move it quietly.**
`JavaScriptLanguageEdition` carries the revision, the digest and, as a field rather than a
paragraph, **whether the document has been archived**; the report format goes to 3 for an `edition`
line beside the suite revision, and refuses a report scored against a different one; the end-user
host prints it under `--version`. **Rule N14** holds the code, the decision record and section 3's
row to the same revision and digest, and holds the archived field to the ledger's account of the
pin in both directions — with four negative controls, each moving the pin in one of the four places
that must agree, each caught.

**Archiving is what makes the digest checkable rather than only readable.** A pin whose document
lives at a URL depends on somebody else's uptime and somebody else's history; rule N14 now hashes
the retained bytes and compares them against the published constant on every run of the suite,
which is a clause that could not exist while the file was elsewhere. **It still accepts nothing** —
acceptance needs a human review this component does not have — and it says nothing about the
conformance suite, which is separately licensed material of a different size and is still not
retrieved.

### What two workloads through the shipped path showed, and everything the wide manifest does not admit

**This subsection is the exclusion list JS-6's gate asks to be published on the day the library
lands, and it is also what the two workloads did not settle.** Everything in it is what one retained
bundle shows — [Bundle JS-4-001](evidence/js-4-001/README.md), which carries the two workloads
beside the suite, the corpus replay, the composition checks and the fuzz sessions — beside observed
repository state under section 1's third category, which explains a status and satisfies no gate.
**The figures are in the bundle and this file restates none of them**, under update rule 10.
Nothing below is a conformance result, a baseline, or a claim that anything is supported, and no
human has read any of it.

**A benchmark harness and a benchmark run through the ordinary command line and print a score.**
The end-user host is handed `base.js`, one benchmark, and `src/tests/octane/run-one.js` as named
files run in order as separate scripts in one realm — which is what a per-instance realm that
outlives one invocation is for — and the benchmark's own harness computes the score and prints it.
**What that demonstrates is that the whole path runs**: a third-party benchmark and its own harness,
written against a real engine's assumptions rather than against this one, through this front end,
this verifier, this executor and this library, with the runner the only file in the loop written
here. **What it is not is a measurement.** There is no measurement lane and no baseline register —
JS-10 owns both — so a score printed on one machine is a number about this configuration rather
than a comparison with anything, including with itself on another day. One benchmark per run is how
it was run and how it is retained. **And the benchmark checkout is not in this repository and is
not pinned**: the host takes a path and keeps no copy, so there is no digest behind these rows, and
pointing a tool at a directory performs none of the retrieve-hash-archive that section 3 records as
the human action. A benchmark that produced no score is retained saying what it did instead.

**A real conformance suite runs against the wide manifest, and it runs over subtrees somebody
chose.** The conformance composition gained `--test262 <root>`
([JSC-76](roadmap.corrections.md#jsc-76)), which reads a test262 checkout — the archive section 3's
closed row pins, extracted to a scratch directory outside this repository and run from there —
under `--test`, `--dir`, `--limit`, `--fuel` and `--wall`. **A run over named subtrees measures
those subtrees.** Which subtrees were named is a choice somebody made, so a total from such a run
is a fact about that choice as much as about the engine.

**From 2026-09-04 the mode can take the whole suite and can say what it was taken under, which are
two different additions and both were missing.** A run states the **manifest**, the format version,
the admitted optional surfaces and the declined ones before it scores anything — a transcript that
does not say what it was run under is not evidence — and `--manifest` and `--decline` build the
catalog through the profile's own `DescriptorAdmitting`, so a composition that declines
`broiler.javascript.binary` refuses an artifact naming it **at verification** and the run reports
that as `unsupported` with a named family rather than as a failure. `--shard k/n` partitions the
file list by a stable hash, states the rule it partitioned by, and never splits a file's variants;
`--merge` combines shard reports, and a harness check watches a four-shard merge equal an unsharded
run over the same list row for row. `eng/run-test262.py` is the driver that hashes the checkout
against the retained pin before spawning anything, fans the shards across processes, retains every
shard's whole transcript and merges. **Naming neither `--test` nor `--dir` runs the whole tree.**

**Three properties of the new mode are worth stating because each closes a way a run could mislead.**
The `unsupported` column is a **table** rather than a number — each construct family with its count
and an example path, derived from the front end's own refusal message, with no static list, so a
family that falls to zero stops appearing. A budget exhaustion is a **fifth verdict** carrying its
dimension and is never folded into `failed`, because *we did not wait long enough* and *this engine
is wrong* are different findings and a column that mixes them is a column nobody can act on; a run in
which no variant reached a verdict about the engine is a configuration failure rather than a green
run of nothing. And a run that was sharded, limited, narrowed to a subtree, or is missing a shard
renders `coverage partial` with the reason, **where a rule can see it**: a transcript of half the
suite that reads as a whole-suite run is the failure these records exist against. **The runs contain failures and the log
retains them** rather than the passing half: first failures are named per subtree, and a subtree
whose cases failed exits non-zero. Roadmap
[section 6](roadmap.md#6-feature-manifests-how-the-language-surface-is-admitted)'s rule — a manifest
with no retained run of its own is not accepted — is unmet for `broiler.javascript.wide` and stays
unmet. The floor section 3 records was set over the slice through the ingested dialect, and **no
floor is set over any figure of the wide manifest's**.

**The verdict to read is `unsupported`, and it exists because pass and fail are not enough.** The
mode reports pass, fail, unsupported and skipped, because **a construct this manifest does not
admit is neither a pass nor a failure**: refusing such a program is this profile doing what it
declares, and scoring that refusal against a negative test that expected a `SyntaxError` for an
unrelated reason produces a near-perfect total that means nothing — the mistake
[JSC-54](roadmap.corrections.md#jsc-54)'s rule exists to refuse and
[JSC-66](roadmap.corrections.md#jsc-66) has already measured the price of once. A reader who reads
the pass column of one of these runs without the unsupported column beside it is reading a number
about which subtree was chosen.

**What is absent from the realm is now a list a rule decides rather than a list a document
asserts.** Bundle JS-4-001 published one; every name on it was absent and the list was not the whole
set, which is the failure the workload roadmap's section 3.2 names — *a list a later reader mistakes
for the whole set is how a gap survives a review*. The realm now publishes what it admits, by
running `Object.getOwnPropertyNames(globalThis)` in a verified artifact and writing the answer to
[`docs/realm/globals.txt`](realm/globals.txt); rule N17 compares that file with the block below and
fails when the two disagree in either direction. **The block is the claim; the file is the fact.**

```absent-globals
```

**The block is empty: the realm lacks no standard global.** *(Amended 2026-10-05, phase F8: `Temporal`,
the last name on it, left the block in the change that publishes it, under proposed
[JSD-0054](decisions/0054-temporal-in-the-iso-and-gregorian-calendars.md) and the identity
`broiler.javascript.temporal` ([JSC-280](roadmap.corrections.md#jsc-280)). Rule N17 still compares the
file with the block, so a global that left the realm would have to be named here. The sentence
below is kept as written.)* **Both are absent for want of work, and each is scheduled.** *(Amended 2026-10-04, phase F7: `Intl`
left the block in the change that publishes it, under proposed
[JSD-0043](decisions/0043-intl-data-boundary-and-collation.md) and the identity `broiler.javascript.intl`
([JSC-269](roadmap.corrections.md#jsc-269)); `Temporal` is the one name left.)* *(Amended 2026-10-04: `SharedArrayBuffer`
and `Atomics` left the block in the change that publishes them, phase F6's first slice, under
proposed [JSD-0041](decisions/0041-shared-memory-in-one-agent.md) and the identity
`broiler.javascript.shared` ([JSC-266](roadmap.corrections.md#jsc-266)); the published file is now
read from a realm admitting every surface that owns a global, so it lists `ShadowRealm` too. The
paragraph below is kept as written.)* Until 2026-10-03 this paragraph
said two of them, `SharedArrayBuffer` and `Atomics`, were absent deliberately. The plan reopened
every declined surface that day ([JSC-251](roadmap.corrections.md#jsc-251)): the shared-memory pair
is roadmap [section 26](roadmap.delivery.md#26-the-road-to-a-full-featured-profile)'s phase F6,
after the agent model of roadmap [section 13](roadmap.md#13-realms-agents-and-the-host-boundary),
and under an identity of its own, because folding them into the binary identity would let a
composition that wanted an ordinary byte buffer admit cross-agent shared memory by accident. `Intl`
is phase F7 and `Temporal` phase F8. **A name leaves this block in the change that publishes it,
and not before**: the block states what the realm lacks, not what the plan intends. `BigInt64Array` and `BigUint64Array` left the block on 2026-09-22 (JSeal B07-B08,
JSD-0033 section 8, proposed), a day after `BigInt` itself was admitted (JSeal B05, JSD-0033
section 7, proposed); they are built wherever the BigInt and binary identities are both admitted.

**What the wide manifest does not admit is a list, and nothing on it is admitted partially.** It is
the same list the end-user host's own correction carries as the reason that host is still not
advertised ([JSC-75](roadmap.corrections.md#jsc-75)), and the manifest's minting records it too
([JSC-70](roadmap.corrections.md#jsc-70)). Refused **by name at the front end**: `class`, `super`,
generator, `yield`, `async` function, `await`, module, destructuring — pattern, parameter and catch
parameter alike — a rest parameter, a parameter default, spread, `for … of` and `with`. Absent
**from the realm** rather than from the grammar: Proxy, Reflect and BigInt. *(That is the list as
the manifest was minted. What has since left it is the subject of the workload programme, and the
block above rather than this sentence is what a rule checks — all three named here have left it,
`Reflect` and `Proxy` first and `BigInt` on 2026-09-21 with JSeal B05.)* **And `BigInt`'s placement on the second list
rather than the first was right about the binding and wrong about the literal until 2026-09-08**
*(corrected 2026-09-08)*: the grammar admitted `1n` and the value model evaluated it as a Number, so
the construct was absent from neither list while producing a wrong answer. From that date the
literal is refused **by name at the front end**, which puts `BigInt` on both lists at once and is the
only entry here of which that is true. [JSC-207](roadmap.corrections.md#jsc-207) carries it.

**Seven entries left that list, and the list is worth reading for what leaving it means.** A
template literal, a tagged template, an optional chain and `new.target` are admitted by the front
end and exercised. `Symbol` is a primitive of the realm and the typed arrays are objects in it,
each behind a manifest identity a composition may decline — `broiler.javascript.binary` for the
buffers and the views, `broiler.javascript.dynamic` for `eval` and the `Function` constructor —
and a composition that declines one refuses an artifact naming it **at verification**, which is the
difference between an absence and a refusal. A refusal by name is what the
harness's `unsupported` verdict counts, and a program using any of these is refused rather than
mis-run — which is the manifest boundary roadmap
[section 6](roadmap.md#6-feature-manifests-how-the-language-surface-is-admitted) states, applied to
a manifest wide enough that a reader might now expect a fallback. There is none.

**Three approximations were shipped rather than excluded, and one of the three is gone.**
([JSC-75](roadmap.corrections.md#jsc-75) carries them beside the list above.) **RegExp was translated
to `System.Text.RegularExpressions`**, and the Octane RegExp benchmark ran and failed its own
checksum — the shape of what an approximation costs, since it neither refused nor agreed. **It is
now a matcher this profile owns**: a pattern is parsed, lowered to an instruction array and run by a
metered backtracker, no call site in the closure constructs a compiled-mode regular expression from
the host platform, and the benchmark's own checksum agrees. What that leaves is a shorter list of
named divergences published in the file's own header rather than an approximation covering
everything. **`Date` still fixes the local time zone to UTC**, *(since 2027-01-01 only where the
composition states no other, [JSC-364](roadmap.corrections.md#jsc-364))*. **`arguments` is still unmapped** —
though a formal parameter of that name is now the binding rather than being overwritten by the
object ([JSC-82](roadmap.corrections.md#jsc-82)).

**A rule over names cannot see a missing method, and rule N17 is a rule over names.** N17 compares
the set of globals the realm publishes against the set any document calls absent, in both
directions, and it passes. It has nothing to say about a prototype missing six methods, an argument
count that is wrong, or a method reading the array-like protocol where the language says the
iteration protocol — and all three were true of this realm while N17 was green. What found them is
`src/tests/differential/`: probes written from what the LANGUAGE says rather than from what this
realm was known to have, run through the end-user host by `eng/run-differential.py` against retained
answers and, when one is named, against a second engine. The first run found eight things wrong
inside globals the realm has, including an `Array.from` that answered an **empty Array** for a Set —
correct until this profile grew an iteration protocol, and neither correct nor a refusal afterwards
([JSC-91](roadmap.corrections.md#jsc-91)). **A declared divergence is data in the answer file**, and
all three failure directions have been watched: a case that moved against the retained answers, a
divergence nobody declared, and a declaration for a case that has stopped diverging.

**One divergence is a refusal rather than an implementation, and it is worth reading as a pattern
rather than as a gap.** `String.prototype.normalize` exists, validates its form, answers an ASCII
string unchanged because all four forms are provably the identity there, and **refuses anything
else by name**. Every composition here runs in globalization-invariant mode, where the platform's
own `String.Normalize` returns its input unchanged and reports that it is already normalized — so
wiring the method to it would have produced the third state this profile keeps meeting: not a
refusal and not an answer, but a wrong answer that looks like a right one. That is the same reading
that replaced the translated regular-expression engine.

*(Implementation note, 2026-09-22: in the working tree, JSeal F07-F08 replaced the refusal with a
normalizer over Unicode 17.0.0 tables generated from archived, hashed UCD files (proposed JSD-0031),
held by all 20,034 `NormalizationTest.txt` vectors; the platform normalizer is still not used, rule
N23. Local validation only; nothing here is accepted evidence.)*

**The memory ceiling is settable from the command line from 2026-09-04, and the reason is an outcome
worse than a refusal.** Three of the four ceilings a person meets were already settable; the live-
memory allowance was not, so the profile's default — sized for a program a person types — decided
which workloads could be run at all. `zlib` printed its score and **then** met a `LiveBytes` ceiling,
so the process exited non-zero on a run that produced exactly what the target asks for: a caller
reading the exit code and a caller reading the output were told different things and neither was
wrong ([JSC-90](roadmap.corrections.md#jsc-90)). `--live-bytes` widens what a caller may ask for and
not what the profile permits; the default is unchanged, because a benchmark needing a gigabyte is a
fact about the benchmark.

**The refusal by name is the manifest boundary's whole enforcement, and it was leaking.** An audit
of every excluded construct family against every syntactic position it admits found the refusals
written where a construct usually appears, so the same construct one level deeper came back as an
ordinary syntax error - which the harness scores as a failure, and, on a negative test expecting a
`SyntaxError` at parse, as a **pass for the wrong reason**. The leaks are closed, in the front end
and in the tokenizer, and closing the last of them exposed a defect neither audit nor refusal could
have reached: strictness a caller imposes never reached the parse, so every strict-only early error
was invisible in the variant that exists to test it
([JSC-80](roadmap.corrections.md#jsc-80)). What is NOT claimed is exhaustiveness - an audit over
families somebody enumerated is not a proof, and a family nobody named is a leak nobody looked for.

**A fourth divergence was about scoping rather than about a library surface, and it was closed on
2026-09-05.** Until then **script-level `let` and `const` became properties of the global object**
rather than bindings of a separate global lexical environment, so a read before the declaration
answered `undefined` instead of throwing, `globalThis` showed them, and an assignment to a
script-level `const` silently succeeded. The realm now carries the declarative half of the global
environment record beside its global object, and all three answers are the language's
*(recorded as [JSC-142](roadmap.corrections.md#jsc-142))*. **One narrower deviation remains in its
place**, stated where the old one was: a re-declaration of a name the lexical half already carries
REPLACES the binding where the language raises a `SyntaxError` before the script runs, because the
same lowering serves evaluated source, which the language gives a lexical environment of its own.

**The suite found one defect of the kind it exists to find, the repair for it was wrong in a way
only a measurement could show, and both are recorded rather than quietly fixed.** Three subtrees of
the first run did not report a result at all: a tail-call-optimisation case recursing a hundred
thousand deep **terminated the process**, at a depth neither the call-depth ceiling nor the
runtime's own sufficient-stack probe reached first. A stack overflow is the one failure the CLR
cannot turn into an exception, so nothing downstream could have reported it. The repair — a guest
invocation on a thread whose stack the profile declares, and a counted bound compared against a
limit — did not measure the per-frame cost the declared stack was chosen against, and
[JSC-79](roadmap.corrections.md#jsc-79) said so.

**The measurement was then taken and the bound it checked was wrong twice over**
([JSC-85](roadmap.corrections.md#jsc-85)). A bisection over the published binary, retained as
`eng/measure-frame-cost.py`, shows the interpreter surviving far more frames than the bound admitted
— and shows the bound **terminating the process at its own limit**, because the bound reported itself
by throwing an exception whose construction and dispatch needed stack the program had spent getting
there. A counted bound that reports itself by throwing is a bound whose safety depends on the cost
of the throw.

**The arrangement that replaced it was then wrong in a third way, and a fourth defect was hiding
behind it.** Making the budget ceiling always answer first bought the property — no process
termination — and cost the language's own answer, because a budget exhaustion is an abort a guest
cannot catch: `try { recurse(); } catch (e) { }` never ran its own guard
([JSC-96](roadmap.corrections.md#jsc-96)). The two bounds now answer two different questions in the
right order — the runtime's stack probe ends the operation when there is no room to do anything, the
engine's counted bound throws the catchable `RangeError` the language gives, and the budget ceiling
stays the tighter limit a host may impose — and the profile's default sits above the engine's bound
so a host that states nothing gets what every engine gives. Six acceptance rows pin all three
answers.

**The fourth was the one nothing here would have found without a program that recursed and then
threw.** `Execute` wrapped its dispatch loop in a `catch` that rethrew, so a frame with no handler
for the current instruction was entered during the runtime's second pass and started a fresh
dispatch from a funclet above the stack. **A guest `throw` from any depth past about five hundred
terminated the process** — on a stack that holds eight thousand ordinary calls — whether or not the
guest had a `catch` waiting for it. Catching by FILTER rather than by catch-and-rethrow makes one
dispatch reach the one frame that has a region, and the two depths now agree: a recursion returns
from 8,061 frames and a throw unwinds from 8,047 ([JSC-97](roadmap.corrections.md#jsc-97)). The
executor's exception handling had been documented accurately the whole time; what nobody had asked
is what the described mechanism costs when there are a thousand of it, and **a per-frame cost that
only appears at depth is invisible to every fixture written at depth one**.

**What is still not shown is the refusal under Native AOT on any RID**, which
is a collection rather than a change to this checkout.

**There is a job queue now, and the second half of that sentence is what changed.** This paragraph
read *there is no job queue*, and the two facts it separated were that the `async` function is
refused by name at the manifest boundary and that the host had nowhere to run a job falling due
after a script returns. The second is closed: a promise settles, its reactions run as jobs, and the
queue is drained **at a point the host chooses and states** — by invoking a reserved entry point,
because a queue drained implicitly at an unstated point is a behaviour no embedder can reason about.
The end-user host states its drain point as "after the last script". A job that enqueues jobs for
ever spends the allowance and ends as a resource exhaustion rather than hanging. **The first fact
still holds**: `async` and `await` are still refused by name, so an asynchronous test262 case still
cannot be written in the syntax the suite writes it in.

**And there is a module goal now, which is what that paragraph's first fact was blocking.** From
2026-09-05 a source presented as a module — a `.mjs` on this host's command line, or `--module` — is
read under the module goal, and a graph of them is linked at verification and evaluated as one
invocation. The identity is `broiler.javascript.modules` and it is an **optional surface**: the
artifact names `broiler.javascript.wide` and declares the surface beside it, exactly as
`broiler.javascript.binary` and `broiler.javascript.dynamic` are declared, so a composition that
declines it refuses a module artifact with `1608:SurfaceOutsideComposition` at verification. **The
resolver is the composition's and not the profile's**: this profile reads no file, and a composition
that admits the surface without registering a resolver capability refuses a module artifact with
`1619:ModuleResolverAbsent`, also at verification. Both refusals have a retained corpus entry, and
the second is one of the two rows whose replay varies the HOST rather than the bytes.

**Top-level `await` is admitted, and the reason it is worth saying so is that it was going to be
excluded.** The exclusion drafted for it read that settling a promise needs a job queue this profile
does not have; the paragraph above is that ground going away. What the module goal does with it is
ordinary guest suspension rather than a parked instantiation — a module body whose parse saw an
`await` outside any function carries the async flag, and a body that suspends resumes the evaluation
order where it stopped — so an importer waits for a dependency that awaits, and nothing declares
asynchronous instantiation *(recorded as [JSC-134](roadmap.corrections.md#jsc-134))*.

**What that is worth is one subtree of the pinned suite, measured either side of the change and not
otherwise.** `test/language/module-code` — 748 files, 750 variants — went from **pass 2, fail 0,
unsupported 2, skipped 746** to **pass 536, fail 22, unsupported 39, skipped 153**. The before figure
is what a harness that skipped every module-flagged file by name produces, measured on this checkout
with that harness restored rather than reasoned out; 152 of the 153 that are still skipped are
`_FIXTURE` files another test loads and never runs on its own. **This is a subtree somebody named,
so it is a fact about that subtree**, and roadmap
[section 6](roadmap.md#6-feature-manifests-how-the-language-surface-is-admitted)'s rule — a manifest
is not accepted without a retained run of its own over the whole suite — is as unmet for this
identity as for the two beside it.

**Four families of the module subtree are refused by name and are counted as `unsupported` rather
than as failures**, which is what the harness's fourth verdict is for: a dynamic `import()`, an
import attribute clause (`with { type: "json" }` and the older `assert` spelling), `for await`, and
an async generator function. The first two are surfaces this stage did not open — a dynamic
`import()` belongs to `broiler.javascript.dynamic` and needs an artifact provider, and an attribute
clause needs a type this host has no reader for — and the last two are not the module goal's at all.
Nothing on that list is partially admitted, and nothing on it is mis-run. *(Amended 2026-10-04: the
attribute `type: "json"` is honoured since [JSC-255](roadmap.corrections.md#jsc-255), static and
dynamic; every other attribute is still refused by name.)*

**What none of this is.** **Native AOT was not published on the machine this was written on**,
and the component's lane is the authority for what publishes — under section 1 a lane retains
nothing and advances nothing here, so what stands open there is a collection rather than a fact
about the code. One machine, one RID. No row moved to `Accepted` and none could: acceptance needs
an owner and a reviewer decision, and **nothing here has been read by a human**. What this
component has that it did not have the day before is a configuration that runs a real workload end
to end, and a list — the one above — of what it does not do while running it.

### What this component is not claiming

Stated positively, because a table of empty rows invites a reader to fill them in:

- **No language is supported.** Two feature manifests exist and **neither is accepted**: acceptance
  needs a manifest's own retained run over the pinned suite, neither has one — the slice was scored
  over the ingested dialect and the wide surface over subtrees somebody chose — and a manifest name
  would not be a conformance claim even if it did. `broiler.javascript.slice` admits numbers,
  arithmetic, comparison, local variables and structured control flow, and admits no object, no
  string, no function and no property access - which is deliberately not JavaScript anyone would
  ship. **`broiler.javascript.wide` admits objects, strings, functions and property access**, and
  what it refuses by name and what it approximates are the subsection above rather than a summary
  here.
- **No composition is advertised** and none is packable. Every JavaScript composition root
  [the register](../../../docs/compositions.md) names is registered as a demonstration, and this
  bullet no longer counts them *(corrected 2026-09-07: it said three, naming the slice compiler, the
  execution-only image and the Android head, and it had been wrong since the conformance and CLI
  roots were added — a count copied into prose, which update rule 10 forbids for this exact reason)*.
  **Each of them declares `x86-64` in the register's native-execution column from 2026-09-07**, because
  each links the profile assembly that carries the arming path; that is a permission a closure can
  reach and not a run any of them has made. **Two runtime identifiers are recorded as published and run** -
  `win-x64`, and `android-x64` on an emulator - which is a record of what happened on two
  machines and not a supported-RID claim *(corrected 2026-10-05: three - bundle JS-7-001 published
  and ran every root on `linux-x64` with every exit zero, and this sentence did not count it;
  [JSC-286](roadmap.corrections.md#jsc-286))*;
  claiming a RID is a release act and JS-10 owns it. **And no retained bundle shows that run
  clean in every mode**: the newest one records the execution-only root's Native AOT run exiting 1
  on the soak's plateau check. That check has since been corrected and the working tree passes in
  every mode, which is a fact about the checkout and not about any bundle - so the clause stays
  open until a collection shows it, which the JS-9 row states and which no row here reads past.
- **A composition root carries more than the image its label describes.** The execution-only root
  holds the corpus replay, the ordering assertions, the fuzz mutator, the soak and the
  aggregate-budget exercises, and all of them are in the closure it publishes - because each has to
  drive this profile's own verifier and executor, and the rules leave nowhere else for them to be.
  The label is a claim about a reference set and not a file inventory
  ([JSC-34](roadmap.corrections.md#jsc-34)).
- **No conformance result anybody may quote exists.** This bullet read *the suite is not pinned and
  the harness is not built* and both halves were overtaken on 2026-09-03, and again on 2026-09-04
  when a second manifest was run against the pinned revision over subtrees. What holds is narrower
  and is the part that matters: **a run over a subtree measures that subtree**, roadmap section 14
  forbids publishing an aggregate percentage, and no manifest has a retained run of its own. A
  published diagnostic registry is not a conformance claim and neither is a retained corpus: both
  are this component's own record of what its verifier does.
- **No measurement exists**, and no figure from any other component stands in for one. **A
  benchmark printing a score is not one**: from 2026-09-04 the end-user host runs a third-party
  benchmark through the ordinary command line, and what that lacks in order to be a measurement is
  everything JS-10 owns — a lane, a baseline register, and
  [section 17](roadmap.gates.md#17-measurement-discipline)'s rules applied to a retained figure.
  *(Amended 2026-10-05: bundle [JS-10-001](evidence/js-10-001/README.md) is a measurement - the
  lane, the [baseline register](baselines.md) and section 17's rules over two figures of this
  component's own; a benchmark's score is still not one ([JSC-286](roadmap.corrections.md#jsc-286)).)*
- **Nothing is reviewed.** No human has read anything here, and nothing that will be copied
  arrives reviewed.
- **The seed has not been taken.** Section 4.1 of the roadmap records a candidate identity so the
  record has a shape; JS-2 records what was actually taken, and may differ. Bundle JS-0-001
  re-derives that candidate from the checkout and matches on all four revisions, which says the
  record is reproducible and says nothing about a snapshot having happened.
- **A taken decision is not implemented code.** Two records decide things no line in this checkout
  does yet: [JSD-0011](decisions/0011-the-value-frame-and-call-abi.md)
  fixes an eight-row ABI whose object model, frame object and string are all unwritten, and
  [JSD-0005](decisions/0005-the-seed-waited-on-set-and-snapshot-stop-condition.md) rules on a
  snapshot nobody has taken. Each says so in its own text; this bullet is here because a reader
  counting decision records would otherwise be counting the wrong thing.
- **The product code that exists is a slice and a wide surface beside it, and each says which it
  is.** For `broiler.javascript.slice`: a verifier, an executor, a hand-written lowering, and —
  since JS-3b — a **source front end**: a tokenizer, a syntax tree, a parser, one static-semantic
  stage and a source-to-bytecode lowering. For `broiler.javascript.wide`, since 2026-09-04: a
  second format version and a verifier for it, a value and object model, an interpreter, a standard
  library, and a second source front end sharing the first's tokenizer and nothing else. **And since
  2026-09-07 there is a third manifest beside them, `broiler.javascript.numeric`, which is smaller
  than either**: it admits numbers and the statements over them and refuses everything else at
  compile time, it is the manifest every native artifact this component produces names because it is
  the only one the backend admits *(corrected 2026-09-15: from that date a native form over
  `broiler.javascript.wide` is being written beside it, so "every native artifact" is a statement about
  the checkout before that form lands and not a property of the backend —
  [JSC-220](roadmap.corrections.md#jsc-220); corrected again 2026-09-15, after collection: that form
  has landed, so "every native artifact" is no longer true of the checkout, and
  [bundle JSB-11-001](evidence/jsb-11-001/README.md) retains wide-manifest native artifacts emitted and
  run on one `win-x64` workstation, which is not acceptance:
  [JSC-223](roadmap.corrections.md#jsc-223))* — **the verifier's own gate on a machine-code payload is the
  declared native SURFACE and not the manifest**, which is a narrower property and the one a reader
  should rely on — and **a reader must not read a third manifest as more language**. *(This bullet
  also said there is still no suspension and no guest-initiated load, which the JS-7 and JS-8 rows
  above have contradicted since 2026-09-05: suspension exists and all four load shapes exist. The
  clause is withdrawn here rather than carried, and those two rows are the authority — corrected
  2026-09-07.)* The representation JS-4's entry gate fixed
  is the one the code now takes. This bullet read that **a front end for one manifest admitting no
  function, no object and no string value is not a JavaScript front end**; that was true of the
  slice's front end and is not true of the wide one's, and what stands in its place is the list
  above of what the wide manifest refuses by name and what it approximates.
- **JS-1's hand-written encoder and its hand-written programs are scheduled for deletion at
  JS-4**, with a named owner and a gate clause, because a second handle-producing path and a second
  corpus of programs are non-goals. **The instruction buffer beside them is not**, because JS-3b's
  source lowering uses it rather than writing a second copy *(corrected: JSC-45)*.
- **No milestone is accepted.** JS-0, JS-1 and JS-3a each have an open exit-gate clause, and
  acceptance would in any case need a reviewer decision that nobody has made.

---

## 3. Open external dependencies

A milestone blocked by a named external dependency records the blocker, its holder, and its
unblock condition. **One is open today**, and it belongs to JS-2: the shared frontend, from
2026-10-11. The core contract's acceptance held JS-2 until that date, when [JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md) settled
it for JS-2 by the second route JS-2 names; its row is kept below, with the note that says so. The
seed's un-itemised waited-on set was closed by JS-0 and is recorded below as closed rather than
deleted. *(Corrected 2026-10-11: this paragraph read "**One is open today**, and it belongs to JS-2.
The second, the seed's un-itemised waited-on set, was closed by JS-0 and is recorded below as closed
rather than deleted.")* *(Noted 2026-11-15, at the programme's SJL-13.5: the paragraph reads "**One is open today**, and it
belongs to JS-2: the shared frontend, from 2026-10-11." None is open from this date. The shared frontend exists, is
admitted for the compiler alone, and is what the wide path parses with, and JS-2's gate reads met on SJL-13's bundles;
the row below records its closure ([JSC-329](roadmap.corrections.md#jsc-329)). The paragraph is kept as written.)*

| Blocker | Holder | Unblock condition | Note |
|---|---|---|---|
| **Closed 2026-11-15**, on the programme's SJL-13 bundles `sjl-13-001` and `sjl-13-002`: `Broiler.ECMAScript.Frontend` exists, is admitted for `Broiler.VM.Profile.JavaScript.Compiler` alone under rule I1, and the wide path parses with it from SJL-13.3's step 1; the unblock condition is read as SJL-13's Broiler.VM clauses read met on the bundles, which SJL-13's exit reading records, and not as SJL-13's gate ([JSC-329](roadmap.corrections.md#jsc-329)). The row as it was opened: **The shared frontend does not exist.** *(Opened 2026-10-11 by [JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md).)* JS-2's re-scoped gate is "the general front end is the shared frontend", and that library, `Broiler.ECMAScript.Frontend`, is built in the Broiler.JS repository by the shared JavaScript libraries programme. No package may be admitted before that programme's milestone SJL-2 mints rule `I1`. | The shared JavaScript libraries programme: the Broiler.JS maintainer, as the frontend's home, with this profile's owner - one person | The programme's milestone SJL-13 meets its Broiler.VM clauses, as JS-2's gate restates them | It blocks JS-2 only. **No other milestone of this profile waits on it**, and no evidence the programme collects in the Broiler.JS repository meets a clause here (invariant 12). |
| **The core contract is not accepted.** Every core milestone is in progress and unaccepted, and the core's review record is unsigned. The core roadmap's own seeding conditions require the copy to be adapted to an accepted contract rather than a moving one. | The Broiler.VM core's architecture and release owners | A recorded human review decision on the core's contract surface, at a named contract version | This blocks JS-2 onward. It does **not** block JS-0 or JS-1, which build against the contract as implemented — a distinction the roadmap's delivery order states and this ledger holds it to. **Four milestones the delivery order places after JS-2 have moved without it moving** — JS-3b on 2026-09-03, and JS-4, JS-5 and JS-6 on 2026-09-04 — and that is not this row weakening: none of them performed the copy this row blocks, because each was written in this checkout rather than ingested. What this row blocks is the ingest, and JS-2 is the ingest. **Nothing that landed on 2026-09-04 unblocks it**, and a wide language surface existing here must not be read as the seed having been taken: none of the corrections this change mints speaks to the seed at all, and roadmap [section 9](roadmap.md#9-the-semantic-front-end-and-lowering) still gives the general front end to the ingest. **Settled for JS-2 on 2026-10-11** by [JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md), the record JS-2's own settling route names: the seed copy will not be taken and JS-2's gate is re-scoped, so nothing is adapted from a copy to a moving contract. The row is kept because the contract is still unaccepted, which every core milestone's own ledger still records. |
| **The seed's waited-on set.** **Closed 2026-08-31** by [JSD-0005](decisions/0005-the-seed-waited-on-set-and-snapshot-stop-condition.md): a dated ruling on each of the five items — one `Wait`, four `Do not wait` — plus a stop condition, **2026-11-30 or 400 further commits on the seed's default branch, whichever comes first**, after which the snapshot is taken as-is and the remaining waited-on item is re-derived on this side of the fork. | This component's architecture owner | Met | The closure removes the open-ended postponement roadmap [section 23](roadmap.gates.md#23-risks-and-stop-conditions) names as a risk. **It does not unblock JS-2**, which still waits on the row above. **The stop condition is withdrawn 2026-10-11**, before it would have fired, by [JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md): the seed copy is not taken, so no snapshot is taken on any date and the waited-on set has no subject. |

Four further dependencies were **unopened rather than blocked** — an unopened dependency has no
holder and no unblock condition, which is a weaker position than a blocked one, not a stronger
one. **JS-0 opened two of them and left two unopened; a third was opened AND CLOSED on
2026-09-03**, when the language-specification edition was pinned and the document archived. Its row
is kept rather than deleted, because a dependency that stood open for eleven milestones and what it
cost is the part worth reading. The table says which is which:

| Unopened dependency | Opened at | If it has not landed |
|---|---|---|
| **OPENED 2026-08-31.** Acquisition of the regular-expression matcher and the Unicode and locale data as this checkout's own dependencies. **Owner: the profile built-ins owner**, named in [JSD-0005](decisions/0005-the-seed-waited-on-set-and-snapshot-stop-condition.md). Nothing is acquired yet; what changed is that the dependency now has a holder. **Still unacquired on 2026-09-04, and the milestone that consumes it landed anyway.** | Opened at JS-0, consumed at JS-6 | JS-6 excludes every surface needing it and publishes the exclusions, rather than waiting. `broiler.javascript.regexp` is already a separate manifest identity, so the exclusion is a manifest not yet minted rather than a hole in one that is. **Neither of those two routes is the one taken.** JS-6 landed on 2026-09-04 with regular expressions **translated onto `System.Text.RegularExpressions`** — inside `broiler.javascript.wide` rather than behind a manifest identity of their own, declared as an approximation in the file that makes it, and with the Octane RegExp benchmark running and failing its own checksum — and with `Date` fixed to UTC where the locale half of this dependency would have been consumed. **An approximation was a third state this row did not anticipate**: it neither waited nor excluded, and what it cost was a surface that answered wrongly instead of refusing. **A FOURTH STATE IS WHERE THE MATCHER HALF ACTUALLY ENDED, and it is neither of the two routes nor the approximation**: the workload programme wrote a matcher in this checkout, so the surface is IMPLEMENTED rather than acquired, and rule **N18** asserts over the product source that no call site constructs a compiled-mode regular expression from the platform — because a matcher landing is a state of the tree a later `using` could undo with every test still green. **What is still unacquired is the rest of the row**: the Unicode and locale data, with `Date` still fixed to UTC where the locale half would have been consumed. **The route is corrected nowhere** — JS-6's row still asks for the matcher as an ACQUISITION and for the separate manifest identity, and regular expressions are still inside `broiler.javascript.wide` rather than behind `broiler.javascript.regexp`, and [JSC-70](roadmap.corrections.md#jsc-70) records this manifest admitting a `RegExp` only as the second of its two reasons the manifest could not be called `core`, on decision [JSD-0021](decisions/0021-the-wide-bring-up-manifest-and-format-version-2.md). The dependency itself is **still open** and still has the holder JS-0 gave it. **2026-10-11: the route is now admission rather than acquisition** ([JSD-0063](decisions/0063-shared-libraries-admission-and-the-seed-copy-withdrawn.md) section 6): the dependency keeps its holder and is fulfilled by admitted component packages - `Broiler.Regex` at the shared libraries programme's SJL-11 and the Unicode owner's packages at its SJL-7 - and by locale and time data the shared generators produce into this family's own data assembly, not by acquisition into this checkout's tree. |
| **The language-specification edition is PINNED, and all three of section 24's actions are done. CLOSED 2026-09-03** *(the row read "not pinned, and JS-0 did not pin it" until that morning; corrected: [JSC-67](roadmap.corrections.md#jsc-67), and closed the same day when the document was archived)*. The pin is **ECMA-262, 17th edition (ES2026)**, at `tc39/ecma262` commit **`0248456c758431e4bb8e5d26333ff1865123c9cd`** — a commit rather than the `es2026` tag, because a tag can be moved — with `spec.html` of 2,978,793 bytes hashing to **`ce7bc30174061fd8d212270b81cf6511661180c1e174f6911d10ced0581527b0`**. **Retrieved, hashed and ARCHIVED**: the document is retained in this repository at [`docs/specification/`](specification/README.md) under the Ecma alternative copyright notice, whose full text is retained beside it as that licence requires, with the entry and the scoping confirmation in [`THIRD_PARTY_NOTICES.md`](../../../THIRD_PARTY_NOTICES.md). [JSD-0019](decisions/0019-the-pinned-language-edition-and-what-two-of-three-actions-buy.md) records the pin and the alternatives refused. | This component's architecture owner | **Met.** The digest is now checkable in a checkout with no network, and rule **N14** checks it on every run of the suite: it hashes the archived bytes and compares them against the declared constant, which is the clause archiving made possible. **What this does NOT do is accept a manifest** — acceptance needs a human review this component does not have — and it says nothing about the conformance-suite row below, which is separately licensed material of a different size and is still open. |
| **The conformance-suite revision is PINNED AND THE SUITE IS ARCHIVED. CLOSED 2026-09-03** *(the row read "is not pinned" that morning, and the state it replaced was not merely transient but SELF-CERTIFYING — corrected: [JSC-68](roadmap.corrections.md#jsc-68))*. The pin is **test262 at `tc39/test262` commit `ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e`**, content digest **`46d54f57ae3a4803c6ebc5f4625dd4b417254ed65058836732f182801e1cfe93`** over 56,560 files, held at [`src/tests/conformance/pins/`](../../tests/conformance/pins/README.md) where the suite cannot reach it; `--expect` makes a run answerable to it. Taken **twice**, the second retrieval extracted into a fresh directory and hashed independently. **Archived as the archive it was retrieved as**: one file of 9,487,173 bytes hashing to `f58ce79141529c9fa33592e22ff3ff0d83b83830ac8e372ecd32e1623db1c040`, four per cent of the 232 MB the extracted form would have cost, carrying the same evidence — that a reader can check the digest with no network. **The licence and attribution obligations are discharged in this same change**, which is what section 14 asks for: the suite is BSD 3-Clause material and `THIRD_PARTY_NOTICES.md` now carries its row, with the scoping confirmation and the release owner's non-independent co-signature. [JSD-0020](decisions/0020-the-retained-conformance-suite-pin-and-the-one-it-replaces.md) records the pin and what was refused. | This component's architecture owner | **Met.** All three of section 24's actions are done and rule **N15** hashes the archived bytes against the pin on every run of the suite. **And the first floor over third-party material is set**, at [`floor-test262.txt`](conformance/floor-test262.txt): 1,063 Script cases and 21 Module cases at that revision, which the lane checks **once per invocation on one Linux runner** rather than on every publish cell — the figures are the engine's answers over a fixed corpus and no runtime identifier changes them, so the exclusion is that **no other RID has scored this suite**. It could not have been set the day before: a ratchet over material somebody else can change is a promise about a directory this repository does not hold. **The floor is not a conformance claim**: 1,084 cases of a suite of 56,560 files were scored and roadmap section 14 forbids publishing an aggregate percentage. What it guards is what an exit code cannot — a case that stops being scorable is reported SKIPPED and a run full of skips exits zero. **JS-3a stays `In progress` on its other clauses.** **A second manifest is run against a checkout at this revision from 2026-09-04**, through the conformance composition's `--test262` mode and over subtrees somebody named. It adds nothing to the floor above and sets none of its own: a run over part of a suite measures that part, so roadmap [section 6](roadmap.md#6-feature-manifests-how-the-language-surface-is-admitted)'s rule is unmet for `broiler.javascript.wide` and this row closes nothing for it. |
| **This profile's declared defaults are catalog-wide and unreconciled.** Roadmap section 3 records that a host adopting profile defaults gets the tightest in the catalog, so a neighbour's stingy default reaches this profile wherever ceilings are adopted rather than stated, and that reconciling two profiles' declarations belongs to whichever component composes them. That component does not exist and has no owner. **Narrowed 2026-08-31**: the maxima half of this row was retired when the core removed a catalog-wide maximum clamp its own record never authorised. A maximum now binds only the artifacts of the profile that declared it. **PARTLY OPENED 2026-08-31**: [JSD-0004](decisions/0004-limit-defaults-hard-maxima-and-the-budget-matrix.md) records the fifteen defaults and fifteen maxima with the split stated inside the decision, and chooses `NestedLoadDepth`'s default at 4 rather than the 1 this profile would need, precisely so a neighbour adopting defaults is not strangled. **The reconciliation itself is still unowned.** | JS-0 recorded the vectors; the composing component owns the reconciliation | A browser composition that adopts defaults discovers it as a resource exhaustion naming a dimension this profile did not breach, in a verifier that did nothing wrong. |

---

## 4. Required evidence bundle

Every status claim beyond `Not started` must point to a retained bundle carrying all applicable
fields below. **A command written in a plan is not evidence that the command ran.**

| Field | Required record |
|---|---|
| **Identity** | Milestone and item IDs, roadmap and gate revision, core contract version, format version, feature manifest set, evidence-bundle ID, collection timestamp, owner, and reviewer. |
| **Source** | Component commit, recursive submodule revisions, dirty-tree state and patch identity, and the exact paths and projects under test. |
| **Dependencies and corpus** | Lockfile and package identities, toolchain and SDK versions, corpus and fixture hashes, the pinned conformance suite revision, and applicable provenance or licence decisions. |
| **Environment** | OS, architecture, RID, hardware or lane identity, runtime mode, configuration, JIT/trimming/Native AOT mode, effective environment variables, and resource limits. Secrets redacted without hiding semantically relevant configuration. |
| **Procedure** | Exact commands, working directories, ordered setup, inputs, repetitions and seeds, timeouts, and clean or pristine-consumer conditions. |
| **Results** | Raw outputs retained, including failures. A bundle that retains only the passing half is not a bundle. |
| **Negative controls** | Each control, the injection that must make it fail, and the revert that must make it pass. The count is stated and grows across milestones. |
| **Closure** | For any Native AOT claim: the published output's dependency closure, read off the published image rather than asserted. |
| **Exclusions** | What the bundle does **not** show. Every open gate clause, every unexercised path, every single-machine or single-RID limitation, named. |

---

## 5. Update rules

1. Update this ledger in the same change that accepts, rejects, blocks, supersedes, or materially
   narrows a milestone claim. Preserve earlier evidence links and decisions as dated history.
2. Do not copy a planned exit gate into the evidence column. Link the immutable bundle and state
   what it demonstrated, **including its failures and its exclusions**.
3. Do not infer completion transitively. JS-1 acceptance does not accept JS-2; a slice-manifest
   result does not accept a later manifest; and JIT, trimmed, or one-RID success does not accept
   an untested Native AOT or RID claim.
4. Do not promote seed, shell, smoke, analyzer-only, or shape-only results beyond what they prove.
   A failing or partial bundle is retained but leaves the milestone `In progress` unless a named
   dependency meets the `Blocked` definition.
5. If a gate changes, record the gate revision and re-evaluate existing evidence. Evidence
   gathered against a different population is not silently carried forward. A core contract
   amendment is such a change: record the new version and state, per affected record, what
   recertifies unchanged, what must be re-collected, and what is superseded.
6. **Do not record core work here, and never record profile work in the core's ledger.** A core
   result never advances a row in this file, and no row here advances a row there.
7. A milestone moves to `Accepted` only after its owner and reviewer confirm that every objective
   exit condition for that record is covered. Record the decision date and the evidence-bundle ID
   in the affected row. Where owner and reviewer are the same person, record the
   non-independence in the row rather than resolving it by assertion.
8. **Human review gates a release, not a development step.** Development work — implementing a
   milestone, landing it, collecting its evidence — may proceed and merge without a review
   decision. A **release** may not: no package is published, no RID is claimed, no support table
   is issued, and no milestone moves to `Accepted` until a named human has read the work and
   recorded a decision on every relevant code unit, bound to that declaration's fingerprint so a
   unit that changes afterwards reports stale rather than being silently carried.

   Two consequences are worth stating plainly, because this component will feel them harder than
   a greenfield one would. **Unreviewed work accumulates**, and this component starts with a large
   copied body of it: everything the snapshot brings in is unreviewed here on the day it lands,
   and the review debt is real from the first commit rather than from the first release. And **a
   development step that lands unreviewed carries its risk forward rather than dissolving it** —
   a passing conformance run over an unreviewed parser is a statement about the parser's outputs,
   not about the parser.
9. **A copied unit records its origin.** Every unit taken from the seed is annotated as ported,
   and the origin distribution is published in the generated assurance report. A component whose
   report cannot say how much of it was written here is a component whose review status cannot be
   read.
10. **No count, total, graph, commit, or score is copied into prose.** This ledger names the
    command or the retained record that reads it. A number transcribed into a sentence goes stale
    silently, and a ledger that goes stale silently is worse than one with a gap in it.

---

Until such updates are recorded, section 2 remains the complete status of this component: **no
milestone is accepted, no snapshot has been taken, no language surface is supported, no
composition is advertised, no runtime identifier is claimed, no measurement exists, no manifest has
a conformance run of its own, and nothing has been reviewed.**

A closing summary that restates a table rather than pointing at it is a second copy of the status,
and the second copy is the one that goes stale. This one restates only what no milestone can
change without changing the table *(corrected: JSC-20)*.
