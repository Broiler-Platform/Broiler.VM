// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   34
// Annotated:        34/34
// Exempt:           18
// Human-reviewed:   0/34
// IP risk:          Low
// Security risk:    High
// Criteria:         17/17
// Resource impact:  3/10 max
// Unverified:       34
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript.Format;
using System;
using System.Collections.Immutable;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>
/// The Broiler.VM JavaScript language profile, exposed the way the contract requires: one static
/// accessor on the profile's own type, naming its own descriptor.
/// </summary>
/// <remarks>
/// <para>
/// There is deliberately <b>no aggregate type listing several profiles</b>. One would reference
/// every profile assembly and defeat the exact-closure reports a composition depends on, which is
/// why the core forbids such a type by name and why this component does not invent one either.
/// </para>
/// <para>
/// <b>What this profile supports at this milestone is one feature manifest and nothing else.</b>
/// A profile name is not a conformance claim and neither is a manifest name; the accepted manifest
/// is <c>broiler.javascript.slice</c>, which admits numbers, arithmetic, comparison, local
/// variables and structured control flow, and admits no object, no string, no function and no
/// property access. An artifact naming any other manifest is refused at verification.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=EA198F
// Broiler-Falsified-If: a second static accessor or an aggregate profile-listing type appears in this graph, or the descriptor accepts a manifest this build does not implement
// Broiler-Human:        PENDING
public static class JavaScriptProfile
{
    /// <summary>The entry-point name a host invokes to run the jobs a program left owed.</summary>
    /// <remarks>
    /// <b>The profile never chooses when to drain and a host always does</b>, so the name is part of
    /// the profile's surface rather than a convention each host restates. A host that invokes it
    /// runs every due job on the guest stack; one that never does runs none, and a program whose
    /// only remaining work was a promise reaction ends with that work undone - which is a decision
    /// an embedder makes, not one this profile makes for it.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=AE7B50
    // Broiler-Human:        PENDING
    public const string DrainEntryPoint = "#drain-jobs";

    /// <summary>The entry-point name a host invokes to run the jobs a program left owed, one at a
    /// time.</summary>
    /// <remarks>
    /// <para>
    /// <b>The second of the two reserved names, and it is published for the same reason the first
    /// is:</b> a host cannot use an entry point it cannot name, and a name each host restated for
    /// itself would be a convention rather than a surface.
    /// </para>
    /// <para>
    /// <b>What it buys is the turn as the unit.</b> <see cref="DrainEntryPoint"/> runs the queue to
    /// exhaustion inside one operation, which is what a host wanting a script settled asks for. A
    /// host that wants an event loop of its own — one that interleaves its work with the guest's,
    /// or stops between turns and never resumes — invokes this instead: it runs one due job and, if
    /// anything is still queued, answers with a suspension the host resumes to take the next turn.
    /// A program with no jobs at all completes rather than parking, so a host may step until it is
    /// told there is nothing left.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6C91EE
    // Broiler-Human:        PENDING
    public const string StepEntryPoint = "#step-jobs";

    /// <summary>The reserved entry-point name a host asks the embedder's turn by invoking.</summary>
    /// <remarks>
    /// <para>
    /// <b>It exists because the realm is step-scoped and an embedder is not.</b> A composition's
    /// embedder may touch the realm only inside a step, on the guest's thread; between two
    /// invocations there is no step, and a realm touched then would be work with no meter to charge
    /// and no operation to fault. So rather than widen the window, the profile publishes a way to
    /// ASK for one: a host invokes this name, the profile opens a step exactly as it does for a
    /// script, and the embedder's turn runs inside it.
    /// </para>
    /// <para>
    /// <b>An invocation is the unit deliberately.</b> A turn costs what a small script costs -
    /// an operation with its own allowance, its own meter and its own place in a transcript - and
    /// that is the honest price of reaching into a realm from outside its execution. An embedder
    /// that wants many things done cheaply does them in one turn rather than asking for many, which
    /// is a decision it is in a position to make and the profile is not.
    /// </para>
    /// <para>
    /// The name cannot collide with a script's for the same reason the other two cannot: a script
    /// entry point is named by whatever compiled it, and <c>#</c> begins no JavaScript identifier.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=E75436
    // Broiler-Falsified-If: a turn runs outside a step, or reaches an embedder no composition registered
    // Broiler-Human:        PENDING
    public const string TurnEntryPoint = "#host-turn";

    /// <summary>This profile's identity.</summary>
    /// <remarks>
    /// The first label <c>broiler</c> is reserved and pairs with a <c>Broiler.*</c> package
    /// identity, which decision JSD-0001 records this profile taking on.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=051CB2
    // Broiler-Human:        PENDING
    public static VmProfileId Id { get; } = VmProfileId.Parse("broiler.javascript");

    /// <summary>The one feature manifest this build accepts.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=2B766D
    // Broiler-Human:        PENDING
    public static VmFeatureManifestId SliceManifest { get; } = VmFeatureManifestId.Parse("broiler.javascript.slice");

    /// <summary>
    /// The wider feature manifest: objects, functions, closures, exceptions and a standard library.
    /// </summary>
    /// <remarks>
    /// <b>It is a second manifest and not a wider first one.</b> The slice's artifacts, its
    /// retained corpus and its conformance fixtures all name <c>broiler.javascript.slice</c> and
    /// mean by it exactly what they meant on the day they were written; widening that identity in
    /// place would silently change what every one of them claims. This name is what format version
    /// 2 is defined against, and an artifact naming one manifest at the other's format version is
    /// refused.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=AB89AD
    // Broiler-Human:        PENDING
    public static VmFeatureManifestId WideManifest { get; } = VmFeatureManifestId.Parse("broiler.javascript.wide");

    /// <summary>
    /// The numeric feature manifest: the subset of the language a whole artifact can be compiled
    /// from.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>A THIRD MANIFEST AND NOT A FOURTH SURFACE, BECAUSE IT GIVES LESS RATHER THAN MORE.</b> An
    /// optional surface is a declaration an artifact makes BESIDE its manifest to reach something
    /// the manifest does not give it; this identity is a NARROWING - Number values, the arithmetic,
    /// comparison, bitwise and unary operators, bindings of numbers, the ordinary statements, and
    /// functions of numbers called by name - and a narrowing cannot be spelled as an addition.
    /// </para>
    /// <para>
    /// <b>It shares format version 2 with <see cref="WideManifest"/>, and one verifier reads
    /// both.</b> The bytecode is the same bytecode in the same sections; what differs is which
    /// source the front end will lower. Minting a format version for it would have minted a second
    /// verifier, which this profile does not do.
    /// </para>
    /// <para>
    /// <b>WHY IT EXISTS AT ALL: it is what makes a form other than bytecode a WHOLE-ARTIFACT
    /// form.</b> This profile's non-goals fix an artifact's form when it is compiled and pin it
    /// when it is verified - one executor, one form per handle, no promotion - so a form that
    /// compiled some units and interpreted the rest is refused however it is spelled. A language
    /// every program of which is compilable in whole is the only shape that rule admits, and this
    /// is that language. The cost is stated where the manifest is defined: what it admits is small
    /// and it is not JavaScript.
    /// <i>(Corrected 2026-09-15. "The only shape that rule admits" is true of a native form whose
    /// emitted code computes, and it was read as true of any native form. JSD-0025 admits a second
    /// one, the baseline form over <see cref="WideManifest"/>, which is whole-artifact without a small
    /// language because each instruction it emits is a call into the interpreter's own dispatch for
    /// that instruction.)</i>
    /// <i>(Corrected 2026-09-17. "Each instruction it emits is a call into the interpreter's own
    /// dispatch for that instruction" stopped being true when the baseline form began calling that
    /// dispatch at block heads, a block of instructions at a time. The form is whole-artifact without a
    /// small language for the same reason as before: the code it emits calls into the interpreter's own
    /// dispatch to run every instruction.)</i>
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=077BB9
    // Broiler-Human:        PENDING
    public static VmFeatureManifestId NumericManifest { get; } = VmFeatureManifestId.Parse(JsNumericManifest.ManifestId);

    /// <summary>
    /// The binary surface: <c>ArrayBuffer</c>, <c>DataView</c> and the typed array constructors.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>It is an optional surface rather than a third manifest an artifact could name.</b> An
    /// artifact still names <see cref="WideManifest"/> in its header; what the binary identity does
    /// is let that artifact <b>declare</b> that it also reaches this surface, and let a composition
    /// decline exactly that. The identity exists for the reason
    /// <see cref="DynamicManifest"/>'s does — so a composition can answer one question separately —
    /// and the question here is whether a guest whose whole argument is a verified artifact under a
    /// metered budget may hold shared mutable memory addressed by index.
    /// </para>
    /// <para>
    /// <b><c>SharedArrayBuffer</c> and <c>Atomics</c> are deliberately not in it.</b> They are the
    /// multi-agent surface and they need the agent model; folding them in would let a composition
    /// that wanted an ordinary byte buffer admit cross-agent shared memory by accident.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=BE2972
    // Broiler-Human:        PENDING
    public static VmFeatureManifestId BinaryManifest { get; } = VmFeatureManifestId.Parse(JsSurfaces.Binary);

    /// <summary>
    /// The BigInt surface: BigInt values, their literals, and the <c>BigInt</c> global.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Admitted by the descriptor that admits every surface, and declined the way the others
    /// are</b> (decision JSD-0033 section 7, JSeal card B05). An artifact holding a BigInt constant or
    /// reading the <c>BigInt</c> global declares this identity beside <see cref="WideManifest"/>; a
    /// composition that does not name it refuses such an artifact at verification and builds no
    /// <c>BigInt</c> global, so its realms hold no BigInt value at all.
    /// </para>
    /// <para>
    /// <b>What it admits is the language's BigInt, not a subset of it.</b> Named exceptions
    /// remained until 2026-09-22: the host crossing and the structured clone refused a BigInt by
    /// name until card B06 and carry it exactly since (JSD-0024 section 19, JSD-0032 section 5);
    /// <c>BigInt64Array</c>, <c>BigUint64Array</c> and the DataView BigInt accessors are built
    /// wherever this identity and the binary one are both admitted (JSeal B07-B08).
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=1C52DF
    // Broiler-Human:        PENDING
    public static VmFeatureManifestId BigIntManifest { get; } = VmFeatureManifestId.Parse(JsSurfaces.BigInt);

    /// <summary>
    /// The ShadowRealm surface: the <c>ShadowRealm</c> constructor, admitted ahead of the pinned
    /// edition at proposal revision <c>9ff2a01f</c> (JSD-0040).
    /// </summary>
    /// <remarks>
    /// <b>It is admitted only together with <see cref="DynamicManifest"/></b>: a descriptor naming it
    /// without the dynamic surface is refused when it is built, because a ShadowRealm does nothing but
    /// compile source into a realm of its own (JSD-0030 section 8).
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5CA5BC
    // Broiler-Human:        PENDING
    public static VmFeatureManifestId ShadowRealmManifest { get; } = VmFeatureManifestId.Parse(JsSurfaces.ShadowRealm);

    /// <summary>
    /// The shared-memory surface: <c>SharedArrayBuffer</c> and <c>Atomics</c> (JSD-0041).
    /// </summary>
    /// <remarks>
    /// <b>It is admitted only together with <see cref="BinaryManifest"/></b>: a descriptor naming it
    /// without the binary surface is refused when it is built.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D732E9
    // Broiler-Human:        PENDING
    public static VmFeatureManifestId SharedManifest { get; } = VmFeatureManifestId.Parse(JsSurfaces.Shared);

    /// <summary>
    /// The internationalization surface: <c>Intl</c> and the ECMA-402 behaviour of the
    /// locale-sensitive methods (JSD-0043).
    /// </summary>
    /// <remarks>
    /// <b>It is admitted only with its data</b>, which a composition hands to
    /// <see cref="DescriptorComposing"/>; every other door builds without it.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=DA137C
    // Broiler-Human:        PENDING
    public static VmFeatureManifestId IntlManifest { get; } = VmFeatureManifestId.Parse(JsSurfaces.Intl);

    /// <summary>
    /// The Temporal surface: the <c>Temporal</c> namespace, admitted at proposal revision
    /// <c>e8cc03fc</c> (JSD-0054).
    /// </summary>
    /// <remarks>
    /// <b>It is admitted only together with <see cref="IntlManifest"/> and <see cref="BigIntManifest"/></b>:
    /// a descriptor naming it without either is refused when it is built.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=DC3D45
    // Broiler-Human:        PENDING
    public static VmFeatureManifestId TemporalManifest { get; } = VmFeatureManifestId.Parse(JsSurfaces.Temporal);

    /// <summary>
    /// The dynamic surface: <c>eval</c> and the <c>Function</c> constructor.
    /// </summary>
    /// <remarks>
    /// Separate because a composition that registers no artifact provider must be able to decline
    /// exactly this and say so, which is roadmap section 6's reason and not a new one.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=A63CBA
    // Broiler-Human:        PENDING
    public static VmFeatureManifestId DynamicManifest { get; } = VmFeatureManifestId.Parse(JsSurfaces.Dynamic);

    /// <summary>
    /// The module surface: module records, live bindings, and the import and export forms.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>An optional surface exactly as the two above are, and declined the same way.</b> An
    /// artifact carrying module records still names <see cref="WideManifest"/> in its header and
    /// declares this identity beside it; a composition that does not admit it refuses that artifact
    /// at verification. The question it lets a composition answer separately is <b>resolution</b>:
    /// what a specifier names is a host decision, and a composition with no answer to it has no
    /// business evaluating a module graph.
    /// </para>
    /// <para>
    /// <b>It is the one surface that is not a set of globals.</b> The binary and dynamic surfaces
    /// are declared by the names a program reads; this one is declared by a SECTION, because a
    /// module reads no name at all - what puts a program inside it is that it carries module
    /// records.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=12CE37
    // Broiler-Human:        PENDING
    public static VmFeatureManifestId ModulesManifest { get; } = VmFeatureManifestId.Parse(JsSurfaces.Modules);

    /// <summary>
    /// The native surface: the artifact carries emitted machine code beside its bytecode.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>What a composition declines by not naming this one is EXECUTABLE MEMORY.</b> Whether this
    /// process may make a page executable is a decision about the host and its policy, not about
    /// the language, and a composition with no answer to it has to be able to refuse such an
    /// artifact outright rather than load it and rely on nothing calling into the bytes. Declined,
    /// the artifact is refused where the surfaces are read - at verification, before any of its
    /// instructions are reachable - which is the same answer a declined module or binary surface
    /// gets.
    /// </para>
    /// <para>
    /// <b>Admitting it is not a claim that this build can run the bytes, and this build cannot.</b>
    /// No composition here maps a page, arms one or calls into emitted code, and no backend encodes
    /// an instruction of any architecture. Refusing a payload because an image has no backend for
    /// the architecture it names is a second refusal that does not exist yet; this surface is the
    /// question about executable memory, asked before there is anything to run.
    /// <i>(Corrected 2026-09-15. Every factual clause of this paragraph was overtaken on 2026-09-07,
    /// when this profile gained x86-64 encoders, an arming type, an executor for emitted code and a
    /// refusal at instantiation for an architecture the host does not arm; it is marked rather than
    /// deleted. What survives is the point of its first sentence: this surface is the question about
    /// executable memory, and it is the same question for the numeric form and for the wide manifest's
    /// baseline form that JSD-0025 decides, which carries its emitted code in the same section.)</i>
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=ECCED9
    // Broiler-Human:        PENDING
    public static VmFeatureManifestId NativeManifest { get; } = VmFeatureManifestId.Parse(JsSurfaces.Native);

    /// <summary>The kind ID stamped on a completion value.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=C9902C
    // Broiler-Human:        PENDING
    public const int CompletionKindId = 1001;

    /// <summary>The kind ID stamped on a language fault.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=68B648
    // Broiler-Human:        PENDING
    public const int FaultKindId = 1002;

    /// <summary>The kind ID stamped on a wide-surface completion value.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F39355
    // Broiler-Human:        PENDING
    public const int WideCompletionKindId = 1003;

    /// <summary>The kind ID stamped on a wide-surface uncaught exception.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=4D1110
    // Broiler-Human:        PENDING
    public const int WideFaultKindId = 1004;

    /// <summary>The kind ID stamped on the projection a parked operation publishes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=59D3C3
    // Broiler-Human:        PENDING
    public const int WidePauseKindId = 1005;

    /// <summary>The binding index the wide surface's <c>print</c> reaches the host through.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=A9FBB7
    // Broiler-Human:        PENDING
    public const int WriteBindingIndex = 0;

    /// <summary>The binding index a module request is put to the composition through.</summary>
    /// <remarks>
    /// It is the third slot because the import list has three entries and the index IS the
    /// position: the artifact provider between them is reached through the mediator rather than
    /// through this table, and it still occupies a slot, so numbering around it would be numbering
    /// against a list nobody keeps.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=520441
    // Broiler-Human:        PENDING
    public const int ResolveBindingIndex = 2;

    /// <summary>The binding slot a composition's permission to install host objects occupies.</summary>
    /// <remarks>
    /// <b>It is a slot the profile never invokes, and that is what it is for.</b> Every other
    /// binding index names a call the guest can cause; this one names a registration the profile
    /// only ever ASKS ABOUT, with <c>IsBound</c>, once, at instantiation. A composition that
    /// registered nothing here gets realms with no host object in them, and a build that linked an
    /// embedder cannot change that - which is what keeps registration the permission when the
    /// traffic does not go through the table.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=F33DA9
    // Broiler-Falsified-If: a realm carries a host object in a composition that did not register this slot
    // Broiler-Human:        PENDING
    public const int HostSurfaceBindingIndex = 3;

    /// <summary>
    /// The one host capability this profile imports: write one run of UTF-8 text.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>It is OPTIONAL, and that is the whole design.</b> A composition that registers nothing
    /// still creates a runtime and still runs programs; what it does not have is a <c>print</c>
    /// that reaches anywhere. The profile asks <c>IsBound</c> and answers <c>undefined</c> either
    /// way, so the difference between a host that shows output and one that does not is a
    /// registration and not a code path in the guest.
    /// </para>
    /// <para>
    /// <b>Why a capability rather than a property somebody sets.</b> A static sink on this type
    /// would be process-wide, would outlive a runtime, and would let one composition's output reach
    /// another's - which is exactly the ambient platform surface the capability table exists to
    /// prevent. Registration is the permission, and there is no other door.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=77AB79
    // Broiler-Human:        PENDING
    public static VmHostCapabilityDescriptor WriteCapability { get; } =
        new(
            VmCapabilityId.Parse("broiler.javascript.write"),
            version: 1,
            VmCapabilitySignatureId.FromCanonicalDescription("(bytes)->unit"),
            VmCapabilityKind.Value,
            VmCapabilityReentrancy.NonReentrant,
            VmCapabilityThreadAffinity.CallerThread,
            VmExceptionTranslation.TerminateOperation);

    /// <summary>
    /// The optional artifact-provider capability this profile imports: source in, artifact out.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>It is the only route by which a String becomes code, and it is optional.</b> A
    /// composition that registers nothing still creates a runtime and still runs programs; what it
    /// does not have is an <c>eval</c> that can answer. That refusal is a run-time error the guest
    /// may catch, and it is deliberately NOT the same event as a composition declining
    /// <c>broiler.javascript.binary</c>'s sibling identity <c>broiler.javascript.dynamic</c>, which
    /// refuses the artifact at verification before the guest exists. Roadmap section 6 names both
    /// and says they must stay distinguishable.
    /// </para>
    /// <para>
    /// <b>The request payload is one of four, and its first byte says which.</b> The core carries
    /// it without decoding it. A payload beginning with
    /// <see cref="Format.JsFormat.ModuleRequestMark"/> asks for the module a specifier names; one
    /// beginning with <see cref="Format.JsFormat.EvalRequestMark"/> asks for a String compiled as
    /// <c>eval</c> code under the flags byte that follows; one beginning with
    /// <see cref="Format.JsFormat.ScriptRequestMark"/> asks for an EMBEDDER's script, named and
    /// optionally strict, which only <c>JsHostRealm.EvaluateScript</c> sends (JSeal V15-host); anything
    /// else is the source text of a program, UTF-8, which is what the <c>Function</c> constructor
    /// sends.
    /// </para>
    /// <para>
    /// <b>Version 2 is that vocabulary, and it is an obligation on the provider</b> (JSeal V14,
    /// JSD-0026 section 8): a provider registered at this version dispatches both marks and refuses
    /// any other leading control byte - <see cref="Format.JsFormat.StartsWithReservedMark"/> - as a
    /// malformed encoding. The script mark is additive to the version: a provider that reads it -
    /// every provider built on <c>JsCompiler.TryReadProgramRequest</c> - answers it, and one that
    /// does not refuses it, which the embedder sees as a <c>SyntaxError</c> (JSD-0024 section 15). Version 1 had one payload and a provider written against it would
    /// compile a marked payload as source; the executor binds every answer to the request that asked
    /// for it besides, so such a provider's answer is refused rather than run.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=0E9FDF
    // Broiler-Falsified-If: this profile obtains executable bytes by any route but a provider registered under this identity
    // Broiler-Human:        PENDING
    public static VmHostCapabilityDescriptor SourceProviderCapability { get; } =
        new(
            VmCapabilityId.Parse("broiler.javascript.source-provider"),
            version: 2,
            VmCapabilitySignatureId.FromCanonicalDescription("(source-request)->artifact"),
            VmCapabilityKind.ArtifactProvider,
            VmCapabilityReentrancy.NonReentrant,
            VmCapabilityThreadAffinity.CallerThread,
            VmExceptionTranslation.TerminateOperation);

    /// <summary>
    /// The host capability a composition registers to answer what a module specifier names.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The profile reads no file and follows no specifier, and this is the seam that keeps it
    /// that way.</b> A module artifact arrives with its graph already whole: every module the root
    /// can reach is in the artifact under the key the composition resolved it to, and a request is
    /// matched against those keys by exact comparison. Turning <c>"./b.mjs"</c> into a key is the
    /// composition's act, performed before the artifact existed, in whatever way that composition's
    /// deployment calls for - a file path, a URL, a name in a bundle, a table.
    /// </para>
    /// <para>
    /// <b>So what is registered is a RULING, not a door the guest reaches through.</b> Linking
    /// hands the host one request - the referring module's key, the specifier as the source wrote
    /// it, and the key the artifact says it resolves to, separated by NULs - and the host answers
    /// <c>Completed</c> when that is how it resolves the specifier and <c>Refused</c> when it is
    /// not. The profile therefore never derives a key: it can only be told that one it was handed
    /// is right, so a graph resolved by somebody else's rules is refused by the composition that
    /// would have to run it.
    /// </para>
    /// <para>
    /// <b>Why a ruling rather than an answer.</b> A capability answering with bytes would have to
    /// hand back a reference this profile could dereference, and the contract's opaque reference is
    /// deliberately not dereferenceable - which is the right decision and not an obstacle to work
    /// around. A ruling needs no such channel and gives the composition the same authority: nothing
    /// this profile does with a request survives the host saying no.
    /// </para>
    /// <para>
    /// <b>It is Optional, and its absence is a DIFFERENT event from declining the surface.</b> A
    /// composition that does not admit <see cref="ModulesManifest"/> is told so by
    /// <c>SurfaceOutsideComposition</c>; one that admits it and registers nothing here is told
    /// <c>ModuleResolverAbsent</c>. Both refuse the artifact at verification, and the two codes are
    /// what tell a reader which of the two things is missing.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D7A399
    // Broiler-Falsified-If: this profile opens a file, follows a specifier, or honours a module request the host was not asked to rule on
    // Broiler-Human:        PENDING
    public static VmHostCapabilityDescriptor ResolveCapability { get; } =
        new(
            VmCapabilityId.Parse("broiler.javascript.resolve"),
            version: 1,
            VmCapabilitySignatureId.FromCanonicalDescription("(bytes)->unit"),
            VmCapabilityKind.Value,
            VmCapabilityReentrancy.NonReentrant,
            VmCapabilityThreadAffinity.CallerThread,
            VmExceptionTranslation.TerminateOperation);

    /// <summary>
    /// The capability a composition registers to permit host objects in this profile's realms.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>It is a permission and not a channel, and that sentence is the whole of the design
    /// decision JSD-0024 records.</b> The other three imports carry traffic: the guest asks, the
    /// core carries the request, the host answers. This one carries nothing. A host object is an
    /// ordinary object in the realm and its methods are ordinary functions, so calling one never
    /// reaches the core at all - which is exactly why it can return an object, carry a string, and
    /// call back into the guest, none of which the capability channel can express.
    /// </para>
    /// <para>
    /// <b>What is registered, then, is the answer to one question asked once:</b> may this
    /// composition's embedder put objects in this runtime's realms? The profile asks
    /// <c>IsBound</c> at instantiation and never invokes the slot. A composition that declines
    /// simply does not register it, and its realms are the realms every other composition has.
    /// </para>
    /// <para>
    /// <b>Its signature says <c>unit</c> in both directions honestly.</b> There is no argument
    /// because nothing is asked and no result because nothing is answered; a signature naming
    /// bytes it never carries would be a shape a reader could reasonably expect to be used.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=FA1E2A
    // Broiler-Falsified-If: this profile invokes this binding rather than only asking whether it is bound
    // Broiler-Human:        PENDING
    public static VmHostCapabilityDescriptor HostSurfaceCapability { get; } =
        new(
            VmCapabilityId.Parse("broiler.javascript.host-surface"),
            version: 1,
            VmCapabilitySignatureId.FromCanonicalDescription("(unit)->unit"),
            VmCapabilityKind.Value,

            // RE-ENTRANT, AND IT IS THE FIRST DESCRIPTOR THIS PROFILE PUBLISHES TO DECLARE THAT
            // MODE. The fixture capability the contract tests use declares it too and declares it
            // first; what is new here is a descriptor a real composition binds against. A host
            // object's method calls guest code - a listener, a promise reaction, a coercion - and a
            // composition reading this descriptor is entitled to know that before it registers.
            // Nothing here depends on the core admitting the re-entry, because nothing here crosses
            // the core; what the declaration does is refuse to understate what registering permits.
            VmCapabilityReentrancy.ReentrantIntoInvokingRuntime,
            VmCapabilityThreadAffinity.CallerThread,
            VmExceptionTranslation.TerminateOperation);

    /// <summary>The descriptor a composition root names directly, admitting every surface.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=4F7006
    // Broiler-Human:        PENDING
    public static VmProfileDescriptor Descriptor { get; } = Build(EverySurface);

    /// <summary>
    /// A descriptor admitting only the optional surfaces named, so a composition can decline one.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Declining is a composition's act and this is the only door to it.</b> There is no
    /// property anybody sets and no ambient switch: a composition states which surfaces it admits
    /// when it builds the descriptor it registers, and every artifact declaring one it did not name
    /// is refused at verification with an invalid-artifact reason. That is the outcome roadmap
    /// section 6 distinguishes by name from the run-time refusal a composition that admits a
    /// surface and registers no provider produces.
    /// </para>
    /// <para>
    /// <b>It is a method rather than a second static property</b>, because the set of interesting
    /// combinations is the power set of the surfaces and a property per member is a list that goes
    /// stale the day a surface is added.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=A90981
    // Broiler-Falsified-If: a descriptor built here accepts an optional surface its caller did not name
    // Broiler-Human:        PENDING
    public static VmProfileDescriptor DescriptorAdmitting(params VmFeatureManifestId[] surfaces) => Build(Named(surfaces));

    /// <summary>The names of <paramref name="surfaces"/>.</summary>
    /// <remarks>
    /// <i>(Amended 2026-09-21, card B05. Until B05 this refused the BigInt gate by name with an
    /// <see cref="System.ArgumentException"/>, so that no embedder could open the verify half of a
    /// surface whose operators were incomplete; the surface is complete and admitted now, and the
    /// internal door that alone admitted it is gone with the refusal.)</i>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=61B316
    // Broiler-Human:        PENDING
    private static ImmutableArray<string> Named(VmFeatureManifestId[] surfaces)
    {
        var names = ImmutableArray.CreateBuilder<string>();

        foreach (var surface in surfaces)
        {
            names.Add(surface.ToString());
        }

        return names.ToImmutable();
    }

    /// <summary>
    /// A descriptor whose verifier can RE-EMIT a native payload and require the bytes to match.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>IT IS A SEPARATE DOOR BECAUSE NOT EVERY IMAGE HAS AN EMITTER, AND THE DIFFERENCE IS WHAT
    /// A READER OF THE ARTIFACT IS ENTITLED TO BELIEVE.</b> An image built with one can recompile
    /// the bytecode the artifact also carries and compare the result to the emitted bytes it
    /// carries, which is the only sense in which machine code is VERIFIABLE at all: a wrong
    /// backend produces a well-framed sequence of the wrong instructions, and no framing check ever
    /// written catches that. An image built without one checks the framing and runs the
    /// template-closure scan, which holds every instruction to this build's table and, for the x86-64
    /// baseline form alone, every unit body to the layout of the artifact's own partition; outside
    /// that form it does not say which instructions a unit should hold, and within it the padding's
    /// length and the declared alignment are left to re-emission. For those what it is trusting is
    /// PROVENANCE - that whoever produced the artifact ran a backend it has no way to re-run - rather
    /// than verification. That distinction belongs in what a composition tells its users and is
    /// stated here so that the two doors cannot be confused.
    /// </para>
    /// <para>
    /// <b>The emitter is a composition's choice and is fixed when the descriptor is registered,</b>
    /// exactly as the admitted surfaces are, and for the same reason: a verifier that could be
    /// asked twice could be given two answers.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=AF83C0
    // Broiler-Falsified-If: a descriptor built here admits a native payload whose bytes its emitter does not reproduce
    // Broiler-Human:        PENDING
    public static VmProfileDescriptor DescriptorReEmittingWith(IJsNativeEmitter emitter, params VmFeatureManifestId[] surfaces) => Build(Named(surfaces), emitter);

    /// <summary>Every optional surface this build implements.</summary>
    /// <remarks>
    /// <b>Computed on each read rather than initialised once</b>, because a static field is
    /// initialised in declaration order and <see cref="Descriptor"/> — which is declared above it
    /// and reads it — would otherwise be handed a default array. That is a defect a build cannot
    /// see and a type initialiser reports as a null reference from somewhere else entirely.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=6E5B7F
    // Broiler-Human:        PENDING
    private static ImmutableArray<string> EverySurface => EverySurfaceWith(intl: null);

    /// <summary>
    /// Every optional surface a composition holding <paramref name="intl"/> can build: every surface
    /// this build implements, less <see cref="JsSurfaces.Intl"/> when it was handed no data
    /// (JSD-0043).
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=203AD6
    // Broiler-Human:        PENDING
    private static ImmutableArray<string> EverySurfaceWith(IJsIntlData? intl)
    {
        var surfaces = ImmutableArray.CreateBuilder<string>();

        foreach (var surface in JsSurfaces.All)
        {
            // TEMPORAL READS ITS TIME ZONES FROM THE SAME DATA (JSD-0054), so it goes with Intl.
            if (intl is not null ||
                !(string.Equals(surface, JsSurfaces.Intl, System.StringComparison.Ordinal) ||
                  string.Equals(surface, JsSurfaces.Temporal, System.StringComparison.Ordinal)))
            {
                surfaces.Add(surface);
            }
        }

        return surfaces.ToImmutable();
    }

    /// <summary>
    /// A descriptor stated in full by <paramref name="composition"/>: the one door that takes the
    /// internationalization data, and every other choice the narrower doors make one at a time.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The data is the composition's, and so is the decision to carry it</b> (JSD-0043). The
    /// tables <see cref="Format.JsSurfaces.Intl"/> is built from live in an assembly the profile does
    /// not reference; a composition that wants the surface references it and hands its data here, and
    /// one that does not carries none of it. Every other door is handed no data, so none of them
    /// admits the surface, and naming it to one of them is refused.
    /// </para>
    /// <para>
    /// <b>A null <see cref="JsComposition.Surfaces"/> means every surface this composition can
    /// build</b> - every one this build implements, with the internationalization surface among them
    /// only when the data was handed over - and a list, however short, means exactly the surfaces it
    /// names.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=7EBED9
    // Broiler-Falsified-If: a descriptor built here admits the internationalization surface without its data, or builds an Intl from data it was not handed
    // Broiler-Human:        PENDING
    public static VmProfileDescriptor DescriptorComposing(JsComposition composition)
    {
        System.ArgumentNullException.ThrowIfNull(composition);

        var names = composition.Surfaces is { } surfaces
            ? Named([.. surfaces])
            : EverySurfaceWith(composition.IntlData);

        return Build(
            names,
            composition.NativeEmitter,
            composition.HostSurface,
            composition.HandleStress,
            composition.SweepsFinalization,
            composition.IntlData,
            composition.Counts);
    }

    /// <summary>
    /// A descriptor whose realms are handed to <paramref name="surface"/>, for a composition that
    /// embeds host objects.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The composition supplies the embedder here and registers
    /// <see cref="HostSurfaceCapability"/> when it creates the runtime, and BOTH are required.</b>
    /// They are different acts answering different questions - what would be installed, and whether
    /// this runtime permits installing anything - and requiring both is what keeps the capability
    /// table the permission for a surface whose traffic does not go through it. A descriptor built
    /// here in a runtime with no registration produces realms with no host object in them, silently
    /// and correctly: nothing was permitted, so nothing was installed.
    /// </para>
    /// <para>
    /// <b>It is a third door beside <see cref="DescriptorAdmitting"/> and
    /// <see cref="DescriptorReEmittingWith"/> rather than a property somebody sets</b>, for the
    /// reason every one of those exists: a descriptor is what a catalog freezes, and a field
    /// mutated after registration would let two runtimes built from one descriptor disagree about
    /// what they are.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=EA065A
    // Broiler-Falsified-If: a descriptor built here installs a surface in a runtime that registered no permission
    // Broiler-Human:        PENDING
    public static VmProfileDescriptor DescriptorHostingRealms(IJsHostSurface surface, params VmFeatureManifestId[] surfaces)
    {
        ArgumentNullException.ThrowIfNull(surface);

        var names = Named(surfaces);

        return Build(names.Length == 0 ? EverySurface : names, emitter: null, hostSurface: surface);
    }

    /// <summary>Projects a completion value out of an invocation result.</summary>
    /// <remarks>
    /// The profile-owned projection the contract specifies: the core hands back an opaque payload
    /// whose identity it has already checked, and this accessor is what turns it into a type the
    /// caller can read. A core-side generic projection would need the core to name a profile type.
    /// </remarks>
    /// <summary>
    /// A descriptor whose value-form instances run under handle-stress, for a conformance or check lane
    /// that holds the value form's rooting to a corpus (JSD-0035 section 4).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Under handle-stress a value-form instance's handle table compacts at every helper call</b>,
    /// releasing and re-generationing every entry no live word roots, and every word a helper decodes is
    /// also compared with the value the interpreter's stack holds for it. A rooting or codec mistake
    /// therefore fails the variant it happens in, by name. It changes nothing for an instance of any
    /// other form, and it never changes a JavaScript answer: a run under it either gives the answers of a
    /// run without it or reports an internal defect.
    /// </para>
    /// <para>
    /// <b>A fourth door and not a property</b>, for the reason <see cref="DescriptorHostingRealms"/>
    /// gives. <paramref name="surface"/> is the realm embedder when there is one, exactly as that door
    /// takes it, and nothing otherwise.
    /// </para>
    /// </remarks>
    /// <param name="surface">The realm embedder, or nothing.</param>
    /// <param name="surfaces">The optional surfaces admitted; none means every one.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=A66C15
    // Broiler-Falsified-If: a descriptor built here runs a value-form instance whose table does not compact at every safepoint, or changes anything for an instance of another form
    // Broiler-Human:        PENDING
    public static VmProfileDescriptor DescriptorUnderHandleStress(IJsHostSurface? surface, params VmFeatureManifestId[] surfaces)
    {
        var names = Named(surfaces);

        return Build(names.Length == 0 ? EverySurface : names, emitter: null, hostSurface: surface, handleStress: true);
    }

    /// <summary>
    /// A descriptor whose instances' host drains sweep their <c>FinalizationRegistry</c>s, so cleanup
    /// callbacks arrive (JSD-0029 D03-a, phase F4).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The sweep reads the collector at two points only</b>: when a host invokes
    /// <see cref="DrainEntryPoint"/>, before its first job, and when it invokes
    /// <see cref="StepEntryPoint"/>, before that turn's job. A registration whose target the collector
    /// has taken is marked there, and its registry's callback runs later as an ordinary job, on the
    /// guest stack and under the allowance. Nothing runs from a CLR finalizer, a script invocation
    /// never sweeps, and a guest cannot make a sweep happen.
    /// </para>
    /// <para>
    /// <b>A fifth door and not a property</b>, for the reason <see cref="DescriptorHostingRealms"/>
    /// gives: whether a realm's registries tell is fixed before the realm exists. Every other door
    /// builds the inert registry. The sweep never collects: a composition that wants cleanup prompt
    /// collects before it drains, which is a process-wide cost it accepts for itself.
    /// </para>
    /// </remarks>
    /// <param name="surface">The realm embedder, or nothing.</param>
    /// <param name="handleStress">Whether value-form instances run under handle-stress, as <see cref="DescriptorUnderHandleStress"/>.</param>
    /// <param name="surfaces">The optional surfaces admitted; none means every one.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=96FEE8
    // Broiler-Falsified-If: a descriptor built here sweeps anywhere but at a host drain or step, or a descriptor built by any other door sweeps at all
    // Broiler-Human:        PENDING
    public static VmProfileDescriptor DescriptorSweepingFinalization(IJsHostSurface? surface, bool handleStress = false, params VmFeatureManifestId[] surfaces)
    {
        var names = Named(surfaces);

        return Build(names.Length == 0 ? EverySurface : names, emitter: null, hostSurface: surface, handleStress: handleStress, sweepsFinalization: true);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=50E921
    // Broiler-Human:        PENDING
    public static bool TryGetCompletion(in VmInvocationResult result, out JavaScriptCompletion completion) => result.TryGetPayload(out completion);

    /// <summary>Projects a language fault out of an invocation result.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=87273C
    // Broiler-Human:        PENDING
    public static bool TryGetFault(in VmInvocationResult result, out JavaScriptFault fault) => result.TryGetPayload(out fault);

    /// <summary>Projects a wide-surface completion value out of an invocation result.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=AC0F96
    // Broiler-Human:        PENDING
    public static bool TryGetWideCompletion(in VmInvocationResult result, out JsCompletion completion) => result.TryGetPayload(out completion);

    /// <summary>Projects the pause a parked wide-surface operation published.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=8096BB
    // Broiler-Human:        PENDING
    public static bool TryGetPause(in VmInvocationResult result, out JsPause pause) => result.TryGetPayload(out pause);

    /// <summary>Projects a wide-surface uncaught exception out of an invocation result.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=56397D
    // Broiler-Human:        PENDING
    public static bool TryGetUncaught(in VmInvocationResult result, out JsUncaught uncaught) => result.TryGetPayload(out uncaught);

    /// <summary>
    /// The descriptor of this profile over universal bytecode in the form <paramref name="form"/>: the same
    /// language, engine and host surface, read from the universal container <see cref="JsUniversal"/> writes.
    /// </summary>
    /// <remarks>
    /// It takes the place of the profile's other descriptors in a catalog, because the profile is one
    /// identity: an image composes one container for it. A source provider the host registers answers with
    /// the same container and form, <c>eval</c> and <c>import()</c> included.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=63BDB3
    // Broiler-Falsified-If: an artifact runs in a form other than the one named
    // Broiler-Human:        PENDING
    public static VmProfileDescriptor DescriptorOverUniversalBytecode(Broiler.VM.Ubc.UbcForm form, JsComposition? composition = null)
    {
        ArgumentNullException.ThrowIfNull(form);
        composition ??= new JsComposition();

        if (composition.NativeEmitter is not null || composition.Counts is not null || (composition.HandleStress && form.FormVerifier is null))
        {
            throw new ArgumentException(
                "a native emitter and counts given here belong to the profile's own container, and handle stress to a form that keeps guest values in memory of its own",
                nameof(composition));
        }

        var names = composition.Surfaces is { } surfaces
            ? Named([.. surfaces])
            : EverySurfaceWith(composition.IntlData);

        // The rows, and the refusals of surfaces that need another, are the profile's own.
        var rows = Build(names, hostSurface: composition.HostSurface, sweepsFinalization: composition.SweepsFinalization, intl: composition.IntlData);
        var intlTables = composition.IntlData is { } data && names.Contains(JsSurfaces.Intl) ? new JsIntlTables(data) : null;
        var declaration = new Broiler.VM.Ubc.UbcFamilyDeclaration(
            profileId: rows.ProfileId,
            displayName: rows.DisplayName,
            descriptorRevision: rows.DescriptorRevision,
            artifactRepresentationKind: rows.ArtifactRepresentationKind,
            artifactLifetimeKind: rows.ArtifactLifetimeKind,
            supportsConcurrentVerification: rows.SupportsConcurrentVerification,
            threadAffinity: rows.ThreadAffinity,
            cancellationPollBound: rows.CancellationPollBound,
            abandonBudget: rows.AbandonBudget,
            limitDefaults: UniversalDefaults(form.FormVerifier is not null),
            profileHardMaxima: rows.ProfileHardMaxima,
            budgetDeclarationMatrix: rows.BudgetDeclarationMatrix,
            hostCapabilityDescriptors: rows.HostCapabilityDescriptors,
            guestInitiatedLoads: rows.GuestInitiatedLoads,
            asynchronousInstantiation: rows.AsynchronousInstantiation,
            externalSuspension: rows.ExternalSuspension,
            payloadKindIdRange: rows.PayloadKindIdRange,
            authoredCoreContractVersion: rows.AuthoredCoreContractVersion,
            conformanceManifestId: rows.ConformanceManifestId,
            conformanceManifestVersion: rows.ConformanceManifestVersion,
            diagnosticsIdentity: rows.DiagnosticsIdentity,
            packageIdentity: rows.PackageIdentity,
            faultRecovery: rows.FaultRecovery,
            maxUnchargedWork: rows.MaxUnchargedWork,
            chargingGranularity: rows.ChargingGranularity,
            artifactSharing: rows.ArtifactSharing);

        return Broiler.VM.Ubc.UbcDescriptors.BuildHosted(
            Universal(names),
            declaration,
            Broiler.VM.Ubc.UbcEmitterSet.Create(form),
            (environment, runner) => new JavaScriptExecutor(
                Id, environment, composition.HostSurface, composition.HandleStress, composition.SweepsFinalization, intlTables, runner));
    }

    /// <summary>The family a tool that lowers universal bytecode further reads artifacts with, every surface admitted.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=F15873
    // Broiler-Human:        PENDING
    public static Broiler.VM.Ubc.UbcFamilyRegistration UniversalRegistration => Universal([.. JsSurfaces.All]);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=C166F4
    // Broiler-Human:        PENDING
    private static Broiler.VM.Ubc.UbcFamilyRegistration<JsFamily> Universal(ImmutableArray<string> surfaces) =>
        new(Id.ToString(), [JsUniversal.Table], new JsUniversalVerifier(surfaces), authoredUbcContractVersion: 7);

    /// <summary>
    /// The one full-arity construction, with every row filled and the language-shaped ones marked.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Five rows below are provisional and each names the milestone that settles it.</b> The
    /// contract asks for a descriptor and not for a finished language, so a row whose honest value
    /// depends on a decision this milestone has not taken is filled with a value that is safe,
    /// marked here, and carried in the ledger - rather than filled with a number that looks
    /// settled. The five are the call-depth default and maximum, the uncharged-work bound, the
    /// charging granularity and the cancellation poll bound; JS-5 replaces all five with numbers
    /// derived from a retained measurement, because roadmap section 8 says each is measured rather
    /// than chosen.
    /// </para>
    /// <para>
    /// <b>Every matrix row says <c>Charged</c>, and it took two milestones to get there.</b>
    /// JSD-0004 intended them charged; the descriptor as first written marked four
    /// <c>NotApplicable</c>, because the slice imported no host capability and declared no
    /// guest-initiated load, so those dimensions were structurally unreachable and declaring them
    /// charged would have been a claim the rest of the descriptor contradicted. The host-call row
    /// flipped when the standard library imported <c>print</c>; the three nested-load rows flip
    /// here, with <c>eval</c>. The correction was dated in decision JSD-0008 rather than left as a
    /// drift between a record and a construction, and this paragraph is what closes it.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=EAF339
    // Broiler-Falsified-If: a row here disagrees with decision JSD-0004 or JSD-0008 without a dated record of the correction
    // Broiler-Human:        PENDING
    private static VmProfileDescriptor Build(ImmutableArray<string> admittedSurfaces, IJsNativeEmitter? emitter = null,
        IJsHostSurface? hostSurface = null, bool handleStress = false, bool sweepsFinalization = false, IJsIntlData? intl = null, Broiler.VM.Ubc.UbcInstructionCounts? counts = null)
    {
        VmDiagnosticsIdentity.TryCreate(Id, "broiler.javascript.diagnostics", out var diagnostics);

        // THE INTERNATIONALIZATION SURFACE IS BUILT FROM DATA THE COMPOSITION HANDS OVER (JSD-0043),
        // and a set naming it without that data is the composition's mistake, refused here rather than
        // built into realms with an Intl that has nothing to answer from.
        if (admittedSurfaces.Contains(JsSurfaces.Intl) && intl is null)
        {
            throw new ArgumentException(JsSurfaces.Intl + " is admitted only with its data, an IJsIntlData handed to " +
                nameof(DescriptorComposing),
                nameof(admittedSurfaces));
        }

        var intlTables = intl is not null && admittedSurfaces.Contains(JsSurfaces.Intl)
            ? new JsIntlTables(intl)
            : null;

        // THE SHADOWREALM SURFACE NEEDS THE DYNAMIC ONE (JSD-0040): a set naming it alone is a
        // composition's mistake, refused here rather than built into realms whose ShadowRealm could
        // compile nothing.
        if (admittedSurfaces.Contains(JsSurfaces.ShadowRealm) && !admittedSurfaces.Contains(JsSurfaces.Dynamic))
        {
            throw new ArgumentException(JsSurfaces.ShadowRealm + " is admitted only together with " + JsSurfaces.Dynamic, nameof(admittedSurfaces));
        }

        // AND THE SHARED-MEMORY SURFACE NEEDS THE BINARY ONE (JSD-0041), whose views read it.
        if (admittedSurfaces.Contains(JsSurfaces.Shared) &&
            !admittedSurfaces.Contains(JsSurfaces.Binary))
        {
            throw new ArgumentException(JsSurfaces.Shared + " is admitted only together with " + JsSurfaces.Binary, nameof(admittedSurfaces));
        }

        // AND THE TEMPORAL SURFACE NEEDS BOTH INTL, whose data holds its time zones, AND BIGINT,
        // whose values its epoch nanoseconds are (JSD-0054).
        if (admittedSurfaces.Contains(JsSurfaces.Temporal) && !(admittedSurfaces.Contains(JsSurfaces.Intl) && admittedSurfaces.Contains(JsSurfaces.BigInt)))
        {
            throw new ArgumentException(JsSurfaces.Temporal + " is admitted only together with " + JsSurfaces.Intl + " and " + JsSurfaces.BigInt, nameof(admittedSurfaces));
        }

        // THE NUMERIC MANIFEST IS ACCEPTED UNCONDITIONALLY AND THE NATIVE SURFACE IS NOT, because
        // they answer different questions. The numeric manifest is a NARROWING of the wide surface
        // - every program it admits is a program the wide surface already admitted - so a
        // composition that admits the wide manifest has already admitted everything a numeric
        // artifact can do, and declining it would be declining a subset of what is already
        // allowed. The native surface is the opposite: it is a request to make memory executable,
        // which is a capability the wide surface never asked for, so it travels through the
        // admitted-surface list where a composition can refuse it.
        var accepted = ImmutableArray.Create(SliceManifest, WideManifest, NumericManifest);

        foreach (var surface in admittedSurfaces)
        {
            accepted = accepted.Add(VmFeatureManifestId.Parse(surface));
        }

        return new VmProfileDescriptor(
            profileId: Id,
            displayName: "Broiler JavaScript",
            descriptorRevision: 1,
            supportedFormatVersions: new VmFormatVersionRange(JavaScriptFormat.MinimumFormatVersion, JsFormat.FormatVersion),
            acceptedFeatureManifests: accepted,
            verifier: new JavaScriptVerifier(Id, SliceManifest, admittedSurfaces, emitter),
            executorFactory: environment => new JavaScriptExecutor(Id, environment, hostSurface, handleStress, sweepsFinalization, intlTables, instructionCounts: counts),
            artifactRepresentationKind: VmArtifactRepresentationKind.Decoded,
            artifactLifetimeKind: VmArtifactLifetimeKind.Managed,
            supportsConcurrentVerification: true,
            threadAffinity: VmThreadAffinity.Agile,

            // MEASURED BY CONSTRUCTION rather than chosen, and it is the largest single work
            // charge this profile makes: the bounded reader charges one unit per byte consumed and
            // polls on every charge, so a charge larger than this bound is reported as a poll-bound
            // violation - which is exactly what a 4 KB code-section read produced while this said
            // 256. The verifier reads every bulk run in windows no larger than this, so the bound
            // and the behaviour are two statements of one fact.
            cancellationPollBound: 65_536,
            abandonBudget: 0,
            limitDefaults: Defaults(),
            profileHardMaxima: Maxima(),
            budgetDeclarationMatrix: Matrix(),

            // ONE OPTIONAL IMPORT, and it arrived with the wide manifest's standard library.
            // The slice imports nothing and still does; what changed is that a surface with a
            // `print` exists, and a `print` that reached the console without the composition
            // registering anything would be the ambient surface the capability table forbids.
            // FOUR OPTIONAL IMPORTS, and each is a different composition's decision. The third is
            // what a composition admitting the module surface has to register before a module
            // artifact will verify; the fourth is what a composition puts host objects in a realm
            // through. All four are Optional for the same reason: a composition that registers
            // nothing still creates a runtime and still runs scripts.
            hostCapabilityDescriptors:
            [
                new VmCapabilityImport(WriteCapability, VmCapabilityImportKind.Optional),
                new VmCapabilityImport(SourceProviderCapability, VmCapabilityImportKind.Optional),
                new VmCapabilityImport(ResolveCapability, VmCapabilityImportKind.Optional),
                new VmCapabilityImport(HostSurfaceCapability, VmCapabilityImportKind.Optional),
            ],

            // `eval` AND THE `Function` CONSTRUCTOR, THROUGH THE MEDIATOR AND NOWHERE ELSE. Both
            // turn a String into a request and run whatever verified handle the composition's
            // artifact provider answers with; neither compiles anything inside this profile, which
            // is what keeps a compiler in a composition's declared closure. Dynamic `import()` is
            // NOT declared here: it belongs to the module goal, which does not exist yet.
            //
            // THE BOUNDS ARE THIS PROFILE'S OWN HARD MAXIMA AND A COMPOSITION MAY ONLY TIGHTEN
            // THEM. A depth of four admits an `eval` that evaluates source that evaluates source,
            // twice more, and refuses the fourth - which is enough for every generated program this
            // profile is built to run and far short of a recursion. The fan-out and byte bounds are
            // generous because a code-loading benchmark evaluates thousands of small functions, and
            // the fuel rate is what charges nested verification to the operation that asked rather
            // than to a separate allowance nobody set.
            guestInitiatedLoads: VmGuestLoadDeclaration.Declared(
                minimumProviderCapabilityVersion: 2,
                profileHardMaxima: new VmGuestLoadBounds(
                    nestedLoadDepth: 4,
                    nestedLoadFanOut: 1_000_000,
                    nestedLoadBytes: 64L * 1024 * 1024,
                    verifierWork: 1_000_000_000),
                verifierWorkToFuelRate: 1),

            // No top-level await, because there are no modules. JS-7 declares it.
            asynchronousInstantiation: VmDeclaration.NotDeclared,

            // NOT DECLARED, AND THE PAUSE THIS PROFILE MAKES IS NOT THIS ROW. Declaring external
            // suspension is a promise to park WHEN THE HOST ASKS, and at core contract version 1 an
            // executor cannot see that it has been asked: nothing on the execution environment
            // reports the request, so a profile that declared this could keep the promise only when
            // the guest happened to reach a suspension point of its own. That is a declaration that
            // would be true by luck.
            //
            // What this profile parks for is a GUEST suspension - section 12's first row, where
            // nothing extra is declared - between two job turns, and only where a host asked for
            // the turn as its unit by invoking the stepping entry point. A host calling
            // `RequestSuspend` gets `ExternalSuspensionNotDeclared`, which is the honest answer and
            // is one half of the pair section 12 asks to be told apart; the other half needs a
            // descriptor that declares the row, and minting a second descriptor differing in it
            // alone would be composing a profile this repository does not ship in order to pass a
            // check.
            externalSuspension: VmDeclaration.NotDeclared,
            payloadKindIdRange: new VmPayloadKindIdRange(1000, 1099),
            authoredCoreContractVersion: 1,
            conformanceManifestId: VmConformanceManifestId.Create("broiler.javascript.conformance"),
            conformanceManifestVersion: 1,
            diagnosticsIdentity: diagnostics,
            packageIdentity: new VmPackageIdentity("Broiler.VM.Profile.JavaScript", "0.1.0-preview.1", "broiler.javascript"),
            faultRecovery: VmFaultRecovery.InstanceRecoverable,

            // The same figure and for the same reason; see the poll bound above.
            maxUnchargedWork: 65_536,
            chargingGranularity: 1,
            artifactSharing: VmArtifactSharing.Shareable);
    }

    /// <summary>
    /// The bounded defaults a host adopts when it does not state its own.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>This is the vector that reaches other profiles.</b> A host adopting profile defaults
    /// rather than stating numbers gets the tightest default in the catalog, per dimension,
    /// because at runtime creation no profile has been selected and there is no other safe answer.
    /// So every number here is chosen as what this profile actually needs - and on a dimension it
    /// does not use, as something generous rather than as a zero, because a zero here is a claim
    /// about every neighbour that adopts defaults.
    /// </para>
    /// <para>
    /// The four dimensions the matrix marks inapplicable still carry generous numbers for exactly
    /// that reason. They cost this profile nothing, and a <c>0</c> in a guest-load default would
    /// hand a host that adopts defaults a ceiling of zero, with the failure surfacing in somebody
    /// else's verifier as a refusal naming a dimension they never touched.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=B1B19D
    // Broiler-Falsified-If: a default here is zero on a dimension this profile declares inapplicable, or any default exceeds its maximum
    // Broiler-Human:        PENDING
    private static VmLimitVector Defaults()
    {
        var values = new ulong[VmBudgetDimensions.Count];
        values[(int)VmBudgetDimension.Fuel] = 50_000_000;
        values[(int)VmBudgetDimension.WallClock] = 10_000;
        values[(int)VmBudgetDimension.AllocatedBytes] = 64L * 1024 * 1024;
        values[(int)VmBudgetDimension.LiveBytes] = 32L * 1024 * 1024;
        values[(int)VmBudgetDimension.HostCalls] = 1_000_000;
        // ABOVE THE ENGINE'S OWN BOUND, so the default answer to a runaway recursion is the
        // language's catchable `RangeError` and not an abort. A host that wants a program
        // refused at a hundred frames states that ceiling and gets it; a host that states
        // nothing gets what every engine gives, which is what a program's own recursion guard
        // is written against *(JSC-96)*.
        values[(int)VmBudgetDimension.CallDepth] = 6_144;
        values[(int)VmBudgetDimension.VerifierWork] = 100_000_000;
        values[(int)VmBudgetDimension.ArtifactBytes] = 32L * 1024 * 1024;
        values[(int)VmBudgetDimension.SectionCount] = 64;
        values[(int)VmBudgetDimension.DeclaredCount] = 4_194_304;
        values[(int)VmBudgetDimension.StructuralDepth] = 256;
        values[(int)VmBudgetDimension.NestedLoadDepth] = 4;
        values[(int)VmBudgetDimension.NestedLoadFanOut] = 4_096;
        values[(int)VmBudgetDimension.NestedLoadBytes] = 16L * 1024 * 1024;
        values[(int)VmBudgetDimension.LiveRuntimes] = 64;

        VmLimitVector.TryCreate(values, out var vector);
        return vector;
    }

    /// <summary>The defaults over universal bytecode: the profile's own, with more room for artifacts and for verifying them.</summary>
    /// <remarks>
    /// Its artifact carries the JavaScript one whole beside the translation, and verifying it verifies the one,
    /// makes the translation again and walks the other. So a program the profile's own container takes under
    /// its defaults is larger here and needs several times the work and many times the allocation, once for
    /// itself and once for everything it loads, and is not to be refused for the container it is in.
    /// The hard maximum is the same, and a host that states a ceiling gets the one it states.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=616957
    // Broiler-Falsified-If: a dimension other than AllocatedBytes, LiveBytes, VerifierWork, ArtifactBytes and NestedLoadBytes differs from the profile's own defaults, or a default exceeds its maximum
    // Broiler-Human:        PENDING
    private static VmLimitVector UniversalDefaults(bool native)
    {
        var own = Defaults();
        var values = new ulong[VmBudgetDimensions.Count];

        foreach (var dimension in VmBudgetDimensions.All)
        {
            values[(int)dimension] = own[dimension];
        }

        values[(int)VmBudgetDimension.AllocatedBytes] *= 32;
        values[(int)VmBudgetDimension.VerifierWork] *= 4;
        values[(int)VmBudgetDimension.ArtifactBytes] *= 4;
        values[(int)VmBudgetDimension.NestedLoadBytes] *= 4;

        // THE NATIVE FORM'S CODE IS WRITTEN BY ITS VERIFIER, which charges for it, and its artifact names the form in
        // a few bytes more. A program that runs in the bytecode form is not to be refused in this one for either.
        if (native)
        {
            values[(int)VmBudgetDimension.AllocatedBytes] *= 2;
            values[(int)VmBudgetDimension.VerifierWork] += values[(int)VmBudgetDimension.VerifierWork] * 2;
            values[(int)VmBudgetDimension.ArtifactBytes] += 1024 * 1024;

            // ITS SCOPES, FUNCTIONS AND FRAMES LIE IN MEMORY OF ITS OWN, which is charged as it is taken. The other forms leave theirs to
            // the .NET collector and charge nothing for them.
            values[(int)VmBudgetDimension.LiveBytes] *= 16;
        }

        VmLimitVector.TryCreate(values, out var vector);
        return vector;
    }

    /// <summary>
    /// The hard maxima a host may tighten and may never loosen.
    /// </summary>
    /// <remarks>
    /// <b>A maximum binds this profile's own artifacts and nobody else's.</b> It is applied at
    /// verification, against the profile the artifact names, so a tight one constrains only what
    /// this profile accepts and reaches no profile composed beside it. It is not a statement of
    /// what this profile uses - the defaults above are that - but of the most it would tolerate a
    /// host granting.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D45C6A
    // Broiler-Human:        PENDING
    private static VmLimitVector Maxima()
    {
        var values = new ulong[VmBudgetDimensions.Count];
        values[(int)VmBudgetDimension.Fuel] = 1_099_511_627_776;
        values[(int)VmBudgetDimension.WallClock] = 3_600_000;
        values[(int)VmBudgetDimension.AllocatedBytes] = 4_294_967_296;
        values[(int)VmBudgetDimension.LiveBytes] = 2_147_483_648;
        values[(int)VmBudgetDimension.HostCalls] = 4_294_967_295;
        // MEASURED, NOT CHOSEN, AND THE MEASUREMENT IS RECORDED WITH IT. `eng/measure-frame-cost.py`
        // bisects the published binary against a recursion with no base case and finds that this
        // interpreter survives 17,963 JavaScript calls on the sixty-four-megabyte stack
        // `JsExecution.GuestStackBytes` declares - one call costing 3,736 bytes of native stack,
        // and costing the same whether the JavaScript frame is narrow or wide, because the operand
        // stack and the environment are heap objects rather than stack ones. The maximum a host may
        // be granted is set at less than half of that, so the CALL-DEPTH CEILING always reaches its
        // limit before the native stack reaches its, and a recursing program is refused as a
        // resource exhaustion naming the dimension rather than by the process dying.
        //
        // This row read 16,384 until the measurement was taken, which is four times what the stack
        // then held *(corrected: JSC-85)*. The per-call cost is the executor's own frame and grew
        // with the instruction set, so the measurement is retaken whenever opcodes are added; the
        // figures above are 2026-09-04's, with spread, destructuring, `for … of`, classes, the
        // generator family, the async family and `with` all in the set. Admitting the generators
        // took the per-call cost from 3,158 bytes to 3,463 and the capacity from 21,246 calls to
        // 19,377; admitting `async`, `await` and `with` took it to 3,736 bytes and 17,963 calls,
        // which is still more than twice this row - so the ordering the row exists to guarantee
        // still holds. Those families were measured apart, at 18,277 and 19,288 calls, and
        // the figure here is the one measured on a build carrying all of them, because a per-frame
        // cost belongs to the whole dispatch loop rather than to a family. Admitting the CLASS BODY
        // - fields, static blocks, private names and a generator member - took it to 4,073 bytes
        // and 16,478 calls, which is 2.01 times this row: the ordering the row exists to guarantee
        // still holds, and the margin is now the narrowest it has been *(JSC-126)*.
        //
        // AND ADMITTING ASYNCHRONOUS ITERATION TOOK IT BELOW TWO, which is the first time this row
        // has been the thing that moved rather than the thing that survived. Five more dispatch
        // arms took the per-call cost to 4,551 bytes and the capacity on sixty-four megabytes to
        // 14,737 calls - 1.80 times this row, so a program granted this maximum could have reached
        // the stack before it reached the ceiling. The GUEST STACK was raised to ninety-six
        // megabytes and the capacity re-measured at 22,122 calls, which is 2.70 times this row
        // *(JSC-139)*. This row did not move: a ceiling a host may be granted is a policy figure,
        // and lowering it to fit a stack would be answering a question about the machine with a
        // change to what a program is allowed to do. The guest stack was raised again on
        // 2026-09-17, to two hundred and eight megabytes, because a route table wider than the
        // plain call every figure above was taken on found the same ordering failing on routes
        // those measurements never reached - and this row did not move, for the same reason
        // *(JSC-226)*.
        values[(int)VmBudgetDimension.CallDepth] = 8_192;
        values[(int)VmBudgetDimension.VerifierWork] = 1_099_511_627_776;
        values[(int)VmBudgetDimension.ArtifactBytes] = 536_870_912;
        values[(int)VmBudgetDimension.SectionCount] = 1_024;
        values[(int)VmBudgetDimension.DeclaredCount] = 4_294_967_295;
        values[(int)VmBudgetDimension.StructuralDepth] = 4_096;
        values[(int)VmBudgetDimension.NestedLoadDepth] = 64;
        values[(int)VmBudgetDimension.NestedLoadFanOut] = 16_777_216;
        values[(int)VmBudgetDimension.NestedLoadBytes] = 536_870_912;
        values[(int)VmBudgetDimension.LiveRuntimes] = 4_096;

        VmLimitVector.TryCreate(values, out var vector);
        return vector;
    }

    /// <summary>
    /// Which of the fifteen dimensions this profile charges.
    /// </summary>
    /// <remarks>
    /// There is no default row: a dimension this profile does not charge says so, and the catalog
    /// checks the declaration against the structural consequences of the rest of the descriptor.
    /// Three rows are inapplicable here because this profile declares no guest load, which makes
    /// those dimensions unreachable rather than merely unused. The host-call row was inapplicable
    /// until the wide manifest imported a capability and is charged now, which is the flip JSD-0008
    /// said JS-6 would make.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=AAA8EB
    // Broiler-Falsified-If: a row says charged for a dimension no code path charges, or inapplicable for one that is reachable
    // Broiler-Human:        PENDING
    private static VmBudgetDeclarationMatrix Matrix()
    {
        var rows = new VmBudgetApplicability[VmBudgetDimensions.Count];

        for (var index = 0; index < rows.Length; index++)
        {
            rows[index] = VmBudgetApplicability.Charged;
        }

        // THE THREE NESTED-LOAD ROWS ARE CHARGED FROM THE DAY `eval` EXISTS, and the descriptor's
        // own remark predicted exactly this: JS-8 flips them when guest loads are declared. Leaving
        // them inapplicable beside a declared guest-initiated load would be a descriptor
        // contradicting itself.

        VmBudgetDeclarationMatrix.TryCreate(rows, out var matrix);
        return matrix;
    }
}
