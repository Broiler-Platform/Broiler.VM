// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   26
// Annotated:        26/26
// Exempt:           18
// Human-reviewed:   0/26
// IP risk:          Low
// Security risk:    High
// Criteria:         12/12
// Resource impact:  6/10 max
// Unverified:       26
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using Broiler.VM.Abstractions;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>What a wide-surface entry point completed with.</summary>
/// <remarks>
/// It carries rendered text rather than the engine's own value type, and that is deliberate: a
/// host prints a completion value and branches on nothing about it, so exposing the value model
/// through the payload would put a representation this milestone calls provisional into the public
/// surface, where changing it would be a breaking change rather than an edit.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=F93113
// Broiler-Human:        PENDING
public sealed class JsCompletion : IVmProfilePayload
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=79266F
    // Broiler-Human:        PENDING
    internal JsCompletion(VmProfileId profileId, string rendered, string typeOf)
    {
        Identity = new VmPayloadIdentity(profileId, JavaScriptProfile.WideCompletionKindId, 1);
        Value = rendered;
        TypeOf = typeOf;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=AF660A
    // Broiler-Human:        PENDING
    public VmPayloadIdentity Identity { get; }

    /// <summary>The completion value, rendered the way the language renders it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=7C00DF
    // Broiler-Human:        PENDING
    public string Value { get; }

    /// <summary>What <c>typeof</c> answers for the completion value.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=C2A992
    // Broiler-Human:        PENDING
    public string TypeOf { get; }
}

/// <summary>A JavaScript exception that reached the top of an entry point.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=C353E6
// Broiler-Human:        PENDING
public sealed class JsUncaught : IVmProfilePayload
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=BE664E
    // Broiler-Human:        PENDING
    internal JsUncaught(VmProfileId profileId, string rendered, string name)
    {
        Identity = new VmPayloadIdentity(profileId, JavaScriptProfile.WideFaultKindId, 1);
        Message = rendered;
        ErrorName = name;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=AF660A
    // Broiler-Human:        PENDING
    public VmPayloadIdentity Identity { get; }

    /// <summary>One line describing what was thrown.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=DFE792
    // Broiler-Human:        PENDING
    public string Message { get; }

    /// <summary>
    /// The <c>name</c> of the thrown value's constructor, which is what a conformance suite's
    /// negative expectation is matched against.
    /// </summary>
    /// <remarks>
    /// Empty when the thrown value is not an object with a constructor - throwing a string is
    /// legal and a runner has to be able to tell the two cases apart.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=05F22E
    // Broiler-Human:        PENDING
    public string ErrorName { get; }
}

/// <summary>What a host is told while an operation is parked between two job turns.</summary>
/// <remarks>
/// <b>It carries a count and nothing reachable.</b> A projection is handed to the host while the
/// operation is suspended, so anything in it that pointed back into the realm would be guest state
/// crossing the boundary at the one moment nothing is running to defend it. The number of jobs
/// still queued is what a host driving an event loop actually reads — whether to step again — and
/// it is a number rather than a handle.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=6E5458
// Broiler-Falsified-If: anything reachable from the realm is published through this payload
// Broiler-Human:        PENDING
public sealed class JsPause : IVmProfilePayload
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=5F2BC7
    // Broiler-Human:        PENDING
    internal JsPause(VmProfileId profileId, int pendingJobs, string thrown)
    {
        Identity = new VmPayloadIdentity(profileId, JavaScriptProfile.WidePauseKindId, 1);
        PendingJobs = pendingJobs;
        Thrown = thrown;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=AF660A
    // Broiler-Human:        PENDING
    public VmPayloadIdentity Identity { get; }

    /// <summary>How many jobs are still queued behind this pause.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=D5A239
    // Broiler-Human:        PENDING
    public int PendingJobs { get; }

    /// <summary>
    /// What the job that just ran threw, rendered, or the empty string if it did not throw.
    /// </summary>
    /// <remarks>
    /// A drain folds every fault into the first and reports it once at the end. Stepping reports
    /// each one at the turn it happened, which is the difference a host stepping the queue is
    /// asking for; folding them here would lose every fault but one.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=F15B5B
    // Broiler-Human:        PENDING
    public string Thrown { get; }
}

/// <summary>Where a parked wide-surface operation resumes.</summary>
/// <remarks>
/// <para>
/// <b>It names the instance and carries no frame, because the queue is the instance's.</b> The
/// continuation exists to say <i>which</i> parked operation this is, not to hold what it was doing:
/// a job turn begins and ends at the queue, so between two turns there is nothing on any stack to
/// capture. That is what makes this pause cost no thread — roadmap section 12's requirement — and
/// it is why the continuation is a token rather than a frame.
/// </para>
/// <para>
/// <b>Single use is the core's to enforce and this does not second-guess it.</b> A second resume, a
/// resume after cancellation or disposal, and a resume presented to a runtime that does not own the
/// continuation are all refused before this profile is reached. What this type adds is the instance
/// check the core cannot make: a continuation from one instance presented against another is this
/// profile's own confusion to catch.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=231B03
// Broiler-Falsified-If: a continuation is honoured against an instance that did not produce it
// Broiler-Human:        PENDING
internal sealed class JsContinuation : IVmProfileContinuation
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=7ABACC
    // Broiler-Human:        PENDING
    internal JsContinuation(JsInstance instance, int turn)
    {
        Instance = instance;
        Turn = turn;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=F89838
    // Broiler-Human:        PENDING
    internal JsInstance Instance { get; }

    /// <summary>Which turn of the stepping this continuation resumes into.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=E8AD94
    // Broiler-Human:        PENDING
    internal int Turn { get; }
}

/// <summary>
/// One instance of a wide-surface program: a realm, and the engine that runs in it.
/// </summary>
/// <remarks>
/// <b>The realm outlives one invocation, and that is what makes several scripts one program.</b>
/// The conformance suite requires its harness files to be separate scripts evaluated in the test's
/// realm; the artifact carries one entry point per script and the host invokes them in order
/// against this one instance, so the second sees what the first declared. A fresh instance is a
/// fresh realm.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=792E06
// Broiler-Human:        PENDING
internal sealed class JsInstance : IVmInstanceState
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=E31EEC
    // Broiler-Human:        PENDING
    internal JsInstance(JsProgram program, JsEngine engine, IVmExecutionEnvironment environment)
    {
        Program = program;
        Engine = engine;
        Environment = environment;
    }

    /// <summary>The environment the instance was created against.</summary>
    /// <remarks>
    /// It is held for one thing only: asking, at the start of each invocation, for the artifact
    /// load mediator that invocation may use. The mediator itself is never held across
    /// invocations — the contract says one is valid for the dynamic extent of the invocation that
    /// supplied it, and a profile holding a stale one would be naming a mediator the core reports
    /// as out of scope.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=1C7767
    // Broiler-Falsified-If: this environment is asked for a mediator outside an invocation it supplied one for
    // Broiler-Human:        PENDING
    internal IVmExecutionEnvironment Environment { get; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=9D1393
    // Broiler-Human:        PENDING
    internal JsProgram Program { get; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=295C08
    // Broiler-Human:        PENDING
    internal JsEngine Engine { get; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=218248
    // Broiler-Human:        PENDING
    internal int InvocationCount { get; set; }

    /// <summary>The embedder this instance's realm was handed to, where there was one.</summary>
    /// <remarks>
    /// <b>Held on the instance rather than resolved when a turn asks for it</b>, because the two
    /// questions a turn has to answer - was an embedder supplied, and did the composition permit
    /// installing it - were both answered at instantiation, and answering them again later would
    /// mean asking the capability table something it was asked once. Null here is the honest record
    /// that this realm has no embedder in it, and it is what makes the turn entry point undefined
    /// rather than silently successful.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=1A4010
    // Broiler-Human:        PENDING
    internal IJsHostSurface? HostSurface { get; set; }
}

/// <summary>The wide surface's half of the executor: instantiate, invoke, and report.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=E1ACB5
// Broiler-Human:        PENDING
internal static class JsExecution
{
    /// <summary>Builds an instance and its realm.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=95E1D3
    // Broiler-Human:        PENDING
    internal static VmExecutionStep Instantiate(JsProgram program, IVmExecutionEnvironment environment, IJsHostSurface? hostSurface,
        CancellationToken cancellationToken, bool handleStress = false, bool sweepsFinalization = false, JsIntlTables? intl = null,
        Broiler.VM.Ubc.IUbcUnitRunner? universalRunner = null, Broiler.VM.Ubc.UbcInstructionCounts? counts = null)
    {
        // A BASELINE ARTIFACT THIS PROCESS CANNOT ENTER IS REFUSED BEFORE ANYTHING IS CHARGED, and it
        // is a refusal and not a fallback. The bytecode is in the same artifact and this arm will not
        // run it instead: the form was fixed when the artifact was compiled. The refusal precedes the
        // charge so an artifact for another architecture answers the same way whatever allowance the
        // operation had, which is the order the numeric arm answers in.
        var native = JsNativeExecution.CarriesEmittedCode(program);

        if (native &&
            (program.NativeArchitecture != JsNativeExecution.HostArchitecture ||
                (program.NativeValueForm ? JsValueHelpers.Table : JsBaselineHandlers.Table) == 0))
        {
            return VmExecutionStep.ContractViolation(VmReason.UnsatisfiedHostAssumption);
        }

        // The same refusal at the same place for a native form of universal bytecode.
        if (universalRunner is not null && (!universalRunner.Prepare(program.Universal!.Verified) || !JsEngine.CellsLie(program, universalRunner)))
        {
            return VmExecutionStep.ContractViolation(VmReason.UnsatisfiedHostAssumption);
        }

        if (!environment.Meter.TryCharge(VmBudgetDimension.Fuel, 1))
        {
            return VmExecutionStep.ContractViolation(VmReason.AllowanceExhausted);
        }

        var engine = new JsEngine(universalRunner?.Meter ?? environment.Meter, cancellationToken, environment.Capabilities, program.AdmittedSurfaces, nativeForm: native,
            valueForm: native && program.NativeValueForm, handleStress: handleStress, sweepsFinalization: sweepsFinalization, intl: intl, universalRunner: universalRunner, counts: universalRunner?.Counts ?? counts)
        {
            OverCells = universalRunner is not null && program.Universal!.Entry(universalRunner) != 0,
        };

        // THE PAGE IS MAPPED NOW AND NOT AT THE FIRST CALL, so a process that may not make memory
        // executable refuses the instance instead of faulting its first invocation.
        if (native && JsEngine.NativePageOf(program) is null)
        {
            return VmExecutionStep.ContractViolation(VmReason.UnsatisfiedHostAssumption);
        }

        var instance = new JsInstance(program, engine, environment);

        // THE SURFACE IS INSTALLED ONLY WHERE THE CAPABILITY TABLE SAYS SO, AND THE TWO CONDITIONS
        // ARE DIFFERENT QUESTIONS. A composition supplies the surface when it builds the descriptor;
        // it registers the capability when it creates the runtime. Both are its own acts, and
        // requiring both is what keeps registration the permission: a build that linked an embedder
        // still has no host object in its realms unless the composition that ran it said so through
        // the table the core owns.
        if (hostSurface is not null &&
            environment.Capabilities.BindingCount > JavaScriptProfile.HostSurfaceBindingIndex &&
            environment.Capabilities.IsBound(JavaScriptProfile.HostSurfaceBindingIndex))
        {
            var step = InstallHostSurface(engine, hostSurface);

            if (step is not null)
            {
                return step.Value;
            }

            // RECORDED ONLY AFTER THE INSTALL SUCCEEDED. An embedder whose setup faulted has no
            // realm worth turning, and remembering it here would leave a turn able to reach one
            // half-built.
            instance.HostSurface = hostSurface;
        }

        // A realm is the largest thing this profile retains, and it is retained rather than
        // consumed: it lives for the instance's lifetime and is released with it.
        environment.Meter.ReportRetained(VmBudgetDimension.LiveBytes, 262_144);

        return VmExecutionStep.Instantiated(instance, null);
    }

    /// <summary>Runs one turn of the embedder's own work, inside a step.</summary>
    /// <remarks>
    /// It is the installer's shape with a different callback, and it shares the installer's
    /// reasoning: the guest stack because the embedder allocates in the realm and can recurse as
    /// deeply as whatever it is building, and the step bracket because everything it does has to be
    /// charged to this operation. What differs is the failure mapping - an embedder that throws
    /// during a turn has faulted an invocation a host asked for, so it is reported as a fault the
    /// host can see rather than as a wiring defect at instantiation.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=A28546
    // Broiler-Falsified-If: a turn touches the realm outside the step bracket it opens
    // Broiler-Human:        PENDING
    private static VmExecutionStep? RunHostTurn(VmProfileId profileId, JsInstance instance, IJsHostSurface surface)
    {
        var realm = instance.Engine.HostRealm;

        try
        {
            RunOnGuestStack(() =>
            {
                realm.BeginStep();
                JsAbort? pending;

                try
                {
                    surface.OnTurn(realm);
                }
                finally
                {
                    pending = realm.EndStep();
                }

                if (pending is not null)
                {
                    throw pending;
                }
            });
        }
        catch (JsAbort abort)
        {
            return abort.Kind is JsAbortKind.Cancelled
                ? VmExecutionStep.ContractViolation(VmReason.Cancelled)
                : VmExecutionStep.ContractViolation(VmReason.AllowanceExhausted);
        }
        catch (JsThrow thrown)
        {
            return VmExecutionStep.Faulted(new JsUncaught(
                profileId,
                instance.Engine.ToStringValue(thrown.Value),
                thrown.Value.TypeOf()));
        }

        return null;
    }

    /// <summary>Hands the realm to the embedder, once, on the guest's own thread.</summary>
    /// <remarks>
    /// <para>
    /// <b>It runs on the guest stack rather than on the caller's</b>, for the same reason every
    /// other entry into this profile does: the embedder is about to build objects in the realm,
    /// which allocates and charges, and this profile declares a stack of its own so that a deep
    /// build cannot overrun a stack somebody else sized.
    /// </para>
    /// <para>
    /// <b>An embedder that throws leaves no half-built realm.</b> The failure is a contract
    /// violation rather than a guest fault, because no guest program has run yet - the composition
    /// wired something that does not work, and saying so at instantiation is where a wiring defect
    /// belongs.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=6AD406
    // Broiler-Falsified-If: an embedder that throws leaves an instance a caller can obtain
    // Broiler-Human:        PENDING
    private static VmExecutionStep? InstallHostSurface(JsEngine engine, IJsHostSurface surface)
    {
        var realm = engine.HostRealm;

        // THE LOADER IS RECOGNISED ONCE, HERE, and only on a surface the composition was permitted
        // to install: an embedder that also answers imports is asked about them for this realm's
        // whole life, and one that does not leaves every import synchronous (JSD-0024 section 15).
        realm.ModuleLoader = surface as IJsHostModuleLoader;

        // AND EVERY REALM A GUEST CREATES LATER IS ANNOUNCED TO THE SAME SURFACE (JSD-0030 SR-7).
        engine.HostSurface = surface;

        // THE SURFACE SAYS WHETHER THE AGENT MAY BLOCK, and an agent whose surface says nothing is an
        // event loop (JSD-0041 section 4).
        engine.CanBlock = surface is IJsHostAgentPolicy { CanBlock: true };

        try
        {
            RunOnGuestStack(() =>
            {
                realm.BeginStep();
                JsAbort? pending;

                try
                {
                    surface.OnRealmCreated(realm);
                }
                finally
                {
                    pending = realm.EndStep();
                }

                if (pending is not null)
                {
                    throw pending;
                }
            });
        }
        catch (JsAbort abort)
        {
            return VmExecutionStep.ContractViolation(abort.Kind is JsAbortKind.Cancelled ? VmReason.Cancelled : VmReason.AllowanceExhausted);
        }
        catch (Exception)
        {
            return VmExecutionStep.ContractViolation(VmReason.HostCapabilityFaulted);
        }

        return null;
    }

    /// <summary>The reserved entry-point name a host drains the job queue by invoking.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=E1285C
    // Broiler-Human:        PENDING
    internal const string DrainEntryPoint = JavaScriptProfile.DrainEntryPoint;

    /// <summary>The reserved entry-point name a host steps the job queue by invoking.</summary>
    /// <remarks>
    /// <para>
    /// <b>The second of the two reserved names, and the routing decision roadmap section 12 leaves
    /// to this milestone.</b> Section 12 warns against routing every microtask through a core
    /// suspension — the suspended-operation limit would then govern a page rather than a pathology
    /// — so the routing here is not <i>every pause</i> but <i>the pause a host asked for</i>: a
    /// drain is still one operation running the queue to exhaustion, and a step is a host saying it
    /// wants the turn as its unit. A composition that never invokes this name creates no
    /// suspension at all, which is what keeps the live-suspension count a property of the embedding
    /// rather than of the program.
    /// </para>
    /// <para>
    /// <b>A generator's <c>yield</c> and an <c>await</c> stay where they were.</b> They suspend on a
    /// heap frame inside one operation and no core suspension is created for them, which is what
    /// section 12's first row says and what JSW-8 built. Nothing here changes that; what this adds
    /// is a pause the <b>host</b> owns, between turns rather than inside one.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=815A20
    // Broiler-Falsified-If: a guest pause creates a core suspension, or a step runs more than one job
    // Broiler-Human:        PENDING
    internal const string StepEntryPoint = JavaScriptProfile.StepEntryPoint;

    /// <summary>The reserved entry-point name a host asks the embedder's turn by.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=A0B2BA
    // Broiler-Human:        PENDING
    internal const string TurnEntryPoint = JavaScriptProfile.TurnEntryPoint;

    /// <summary>Runs one due job and parks if the queue still holds anything.</summary>
    /// <remarks>
    /// A step over an empty queue completes rather than parking, so a host may step until it is
    /// told there is nothing left without having to ask first — and so that a program with no jobs
    /// at all never creates a suspension.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=550BBB
    // Broiler-Falsified-If: a step parks with an empty queue, or completes with a job still due
    // Broiler-Human:        PENDING
    private static VmExecutionStep StepJobs(VmProfileId profileId, JsInstance instance, int turn)
    {
        instance.Engine.Loader = instance.Environment.TryGetArtifactLoadMediator(out var mediator) ? mediator : null;

        try
        {
            var thrown = RunOneJobOnGuestStack(instance);

            if (!instance.Engine.HasPendingJobs)
            {
                return VmExecutionStep.Completed(
                    new JsCompletion(profileId, thrown, thrown.Length == 0 ? "undefined" : "object"));
            }

            return VmExecutionStep.Suspended(
                new JsContinuation(instance, turn + 1),
                new JsPause(profileId, instance.Engine.PendingJobCount, thrown));
        }
        catch (JsAbort abort)
        {
            return abort.Kind switch
            {
                JsAbortKind.Cancelled => VmExecutionStep.ContractViolation(VmReason.Cancelled),
                JsAbortKind.Exhausted => VmExecutionStep.ContractViolation(VmReason.AllowanceExhausted),
                JsAbortKind.NotNative => VmExecutionStep.ContractViolation(VmReason.UnsatisfiedHostAssumption),
                _ => VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation),
            };
        }
        catch (InsufficientExecutionStackException)
        {
            return VmExecutionStep.Faulted(
                new JsUncaught(profileId, "Maximum call stack size exceeded", "RangeError"));
        }
        finally
        {
            instance.Engine.Loader = null;
        }
    }

    /// <summary>Resumes a parked stepping operation into its next turn.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=5DF4EF
    // Broiler-Falsified-If: a continuation is honoured against an instance that did not produce it
    // Broiler-Human:        PENDING
    internal static VmExecutionStep Resume(VmProfileId profileId, IVmInstanceState state, IVmProfileContinuation continuation)
    {
        if (state is not JsInstance instance ||
            continuation is not JsContinuation parked ||
            !ReferenceEquals(parked.Instance, instance))
        {
            // THE CORE HAS ALREADY REFUSED A FOREIGN RUNTIME, A SECOND RESUME AND A RESUME AFTER
            // DISPOSAL. What is left for this profile to catch is a continuation of ITS OWN kind
            // presented against a different instance of the same runtime, which the core cannot see
            // because both objects are this profile's.
            return VmExecutionStep.ContractViolation(VmReason.ForeignPayload);
        }

        instance.InvocationCount++;
        return StepJobs(profileId, instance, parked.Turn);
    }

    /// <summary>Abandons a parked stepping operation, running none of what it had queued.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=CE785F
    // Broiler-Falsified-If: guest code runs during an unwind
    // Broiler-Human:        PENDING
    internal static void Unwind(IVmProfileContinuation continuation)
    {
        if (continuation is JsContinuation parked)
        {
            _ = parked.Instance.Engine.DropPendingJobs();
        }
    }

    /// <summary>The text a completion value is reported with.</summary>
    /// <remarks>
    /// <b>A Symbol is rendered the way <c>String(symbol)</c> renders it</b>, because
    /// <c>ToString</c> of a Symbol is a <c>TypeError</c>: a script whose last statement was
    /// <c>Symbol("x")</c> completed normally and was reported as an uncaught exception it never
    /// threw (VM-FIX-D). Every other value keeps the <c>ToString</c> it had.
    /// <para>
    /// <b>A value whose <c>ToString</c> throws completed normally all the same.</b> An object with no
    /// prototype has no <c>toString</c> to call, and a guest <c>toString</c> may throw; either way the
    /// script did not, so the value is rendered by its class tag, as <c>Object.prototype.toString</c>
    /// would render it, and the throw is discarded. Until 2026-10-03 a script ending in
    /// <c>Object.create(null)</c> was reported as uncaught (JSC-252).
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=FBB7F1
    // Broiler-Human:        PENDING
    private static string CompletionText(JsInstance instance, JsValue value)
    {
        if (value.IsSymbol)
        {
            return value.AsSymbol().Rendered;
        }

        try
        {
            return instance.Engine.ToStringValue(value);
        }
        catch (JsThrow) when (value.IsObject)
        {
            return "[object " + value.AsObject().ClassName + "]";
        }
    }

    /// <summary>Runs every due job on the guest stack and reports what happened.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=54AE8E
    // Broiler-Human:        PENDING
    private static VmExecutionStep DrainJobs(VmProfileId profileId, JsInstance instance)
    {
        instance.InvocationCount++;

        instance.Engine.Loader = instance.Environment.TryGetArtifactLoadMediator(out var mediator) ? mediator : null;

        try
        {
            var value = RunOnGuestStack(instance, unit: null);

            return VmExecutionStep.Completed(new JsCompletion(profileId, CompletionText(instance, value), value.TypeOf()));
        }
        catch (JsThrow thrown)
        {
            return VmExecutionStep.Faulted(new JsUncaught(profileId, instance.Engine.Render(thrown.Value), ConstructorName(instance, thrown.Value)));
        }
        catch (JsAbort abort)
        {
            return abort.Kind switch
            {
                JsAbortKind.Cancelled => VmExecutionStep.ContractViolation(VmReason.Cancelled),
                JsAbortKind.Exhausted => VmExecutionStep.ContractViolation(VmReason.AllowanceExhausted),
                JsAbortKind.NotNative => VmExecutionStep.ContractViolation(VmReason.UnsatisfiedHostAssumption),
                _ => VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation),
            };
        }
        catch (InsufficientExecutionStackException)
        {
            return VmExecutionStep.Faulted(new JsUncaught(profileId, "Maximum call stack size exceeded", "RangeError"));
        }
        finally
        {
            instance.Engine.Loader = null;
        }
    }

    /// <summary>Runs one entry point against an existing realm.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=454EE0
    // Broiler-Human:        PENDING
    internal static VmExecutionStep Invoke(VmProfileId profileId, JsInstance instance, in VmInvocationRequest request)
    {
        var name = System.Text.Encoding.UTF8.GetString(request.EntryPoint.Utf8);

        // THE ONE ENTRY POINT NAME THIS PROFILE OWNS, AND THE POINT AT WHICH JOBS RUN.
        //
        // A queue drained implicitly at a point nobody stated is a behaviour no embedder can reason
        // about: one host runs a script and stops, another runs several in one realm, a third
        // interleaves them with work of its own, and each wants a different moment. So the profile
        // never chooses - the host asks, by invoking this name, and gets the drain as an ordinary
        // invocation with an ordinary result. A program that throws inside a job faults this
        // invocation rather than the one that enqueued it, which is what makes the two
        // distinguishable in a transcript.
        //
        // The name cannot collide with a script's, because a script entry point is named by
        // whatever compiled it and `#` begins no JavaScript identifier.
        if (string.Equals(name, DrainEntryPoint, StringComparison.Ordinal))
        {
            return DrainJobs(profileId, instance);
        }

        if (string.Equals(name, StepEntryPoint, StringComparison.Ordinal))
        {
            instance.InvocationCount++;
            return StepJobs(profileId, instance, 0);
        }

        // THE EMBEDDER'S TURN, AND IT IS REFUSED WHERE NO EMBEDDER WAS REGISTERED. A composition
        // that supplied no surface, or supplied one and did not register the permission, has no
        // turn to give - and answering that as an undefined entry point is the honest reading: the
        // name means nothing in a realm with no embedder in it, exactly as a script entry point
        // means nothing in a program that does not define it.
        if (string.Equals(name, TurnEntryPoint, StringComparison.Ordinal))
        {
            if (instance.HostSurface is not { } surface)
            {
                return VmExecutionStep.Faulted(new JsUncaught(profileId, "entry point is not defined", "ReferenceError"));
            }

            instance.InvocationCount++;

            // THE MEDIATOR IS TAKEN FOR A TURN TOO, and leaving it null here was a defect the first
            // embedder to evaluate anything found. A turn is an invocation, so it has a mediator to
            // take; without one, an embedder's own script met "this composition registered no
            // artifact provider" in a composition that had registered one - and the message named
            // the composition rather than the path that had not asked it for anything.
            instance.Engine.Loader =
                instance.Environment.TryGetArtifactLoadMediator(out var turnMediator)
                    ? turnMediator
                    : null;

            try
            {
                var turn = RunHostTurn(profileId, instance, surface);

                return turn ?? VmExecutionStep.Completed(new JsCompletion(profileId, "undefined", "undefined"));
            }
            finally
            {
                instance.Engine.Loader = null;
            }
        }

        if (!instance.Program.TryFindEntry(name, out var unit))
        {
            return VmExecutionStep.Faulted(
                new JsUncaught(profileId, "entry point is not defined", "ReferenceError"));
        }

        instance.InvocationCount++;

        // THE MEDIATOR IS TAKEN AT THE START OF THE INVOCATION AND DROPPED AT ITS END, which is
        // exactly the extent the contract gives it. A composition that registered no artifact
        // provider yields nothing here, and the difference between that and a composition that
        // declined the dynamic surface is the whole of what roadmap section 6 distinguishes: this
        // one is a run-time refusal the guest may catch, the other was an invalid artifact.
        instance.Engine.Loader =
            instance.Environment.TryGetArtifactLoadMediator(out var mediator) ? mediator : null;

        try
        {
            var value = RunOnGuestStack(instance, unit);

            return VmExecutionStep.Completed(
                new JsCompletion(profileId, CompletionText(instance, value), value.TypeOf()));
        }
        catch (JsThrow thrown)
        {
            return VmExecutionStep.Faulted(
                new JsUncaught(
                    profileId, instance.Engine.Render(thrown.Value), ConstructorName(instance, thrown.Value)));
        }
        catch (JsAbort abort)
        {
            return abort.Kind switch
            {
                JsAbortKind.Cancelled => VmExecutionStep.ContractViolation(VmReason.Cancelled),
                JsAbortKind.Exhausted => VmExecutionStep.ContractViolation(VmReason.AllowanceExhausted),
                JsAbortKind.NotNative => VmExecutionStep.ContractViolation(VmReason.UnsatisfiedHostAssumption),
                _ => VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation),
            };
        }
        catch (InsufficientExecutionStackException)
        {
            return VmExecutionStep.Faulted(
                new JsUncaught(profileId, "Maximum call stack size exceeded", "RangeError"));
        }
        finally
        {
            instance.Engine.Loader = null;
        }
    }

    /// <summary>
    /// How much native stack one guest invocation gets.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The profile chooses the stack the guest runs on, because otherwise the call-depth ceiling
    /// means a different thing on every host.</b> This interpreter recurses once per JavaScript
    /// call, and a frame of it is over a kilobyte; on the one-megabyte stack a Windows process
    /// hands its main thread, a program recursing 776 deep ended the PROCESS rather than the
    /// operation - and a stack overflow is the one failure the CLR cannot turn into an exception,
    /// so no meter, no ceiling and no probe can report it after the fact.
    /// </para>
    /// <para>
    /// <b>Ninety-six megabytes is MEASURED against the declared ceiling and not chosen.</b>
    /// <c>eng/measure-frame-cost.py</c> bisects the published binary and reports how deep a
    /// recursion this stack holds; dividing the stack by that depth gives the cost of one guest
    /// call, which after the async family and <c>with</c> joined the instruction set is
    /// <b>3,736 bytes</b> - the executor's own frame having grown as the set did, from 3,179
    /// through 3,463 to this. Sixteen
    /// megabytes held 5,278 calls, which is BELOW
    /// <see cref="JsEngine.MaximumCallDepth"/>, so a runaway recursion reached the stack before it
    /// reached the bound and terminated the process - which is JSC-85 exactly, and is the failure
    /// this figure exists to prevent.
    /// </para>
    /// <para>
    /// <b>THIS FIGURE MOVED, and what moved it is the only reason it ever should.</b> Sixty-four
    /// megabytes held 17,963 calls until the class body's six dispatch arms took the executor's own
    /// frame to 4,073 bytes and the capacity to 16,478 <i>(JSC-126)</i>, which was 2.01 times the
    /// call-depth maximum the descriptor lets a host grant - the narrowest that margin had ever
    /// been. Asynchronous iteration added five more arms and took the frame to <b>4,551</b> bytes,
    /// at which sixty-four megabytes holds <b>14,737</b> calls: 1.80 times the grantable ceiling,
    /// BELOW the factor of two, and therefore a stack that no longer keeps the ordering the ceiling
    /// depends on. Ninety-six megabytes holds <b>22,122</b>, which is 2.70 times that ceiling and
    /// 3.69 times <see cref="JsEngine.MaximumCallDepth"/>. Both figures are measured on a build with
    /// the engine's bound and the profile's call-depth maximum lifted, because a bisection that
    /// stops at a declared bound reports the promise and not the capacity <i>(JSC-139)</i>.
    /// </para>
    /// <para>
    /// <b>A SECOND RUNTIME IDENTIFIER HAS NOW BEEN MEASURED, and it costs more per frame than the
    /// first.</b> On <c>linux-x64</c> ninety-six megabytes holds <b>19,756</b> calls, which is
    /// <b>5,095 bytes</b> a call against the 4,551 above. The ordering the ceiling depends on still
    /// holds — 2.41 times the grantable maximum and 3.29 times
    /// <see cref="JsEngine.MaximumCallDepth"/>, both above the factor of two — so nothing here
    /// moves; what changes is that the margin is now known on two machines rather than assumed to
    /// be one number. The returning and throwing shapes agreed exactly, which is the property
    /// JSC-97 left behind and the one a second platform could have broken
    /// <i>(JSC-192)</i>.
    /// </para>
    /// <para>
    /// <b>AND IT MOVED AGAIN ON 2026-09-17, because a WIDER ROUTE TABLE found the ordering failing
    /// on routes nothing had ever measured.</b> Every figure above was taken on one shape - a plain
    /// recursive call - and the depth clause of stage JSB-12 is judged instead over every way one
    /// guest level can nest inside another: an accessor, a coercion hook, a Proxy trap, a
    /// <c>super</c> reference, a bound or callback invocation, and the rest of a route table with
    /// thirty-six shape families in it. A level of such a route holds the dispatch arm's own
    /// helpers open across the recursion, so it costs several times a plain call's frame, and on
    /// ninety-six megabytes the ordering this figure exists to keep - a stack holding at least
    /// twice the grantable <c>CallDepth</c> maximum, counted in the units that maximum counts - did
    /// not hold for every family, in either form. The stack is raised to <b>two hundred and
    /// eight</b> megabytes. That is step 2 of the ladder the stage's own predeclared bounds
    /// prescribe when the clause fails, and <b>step 1 - moving the opcodes that reach those routes
    /// onto baseline steps of their own - was SKIPPED by the repository owner's ruling of the same
    /// day</b>, because the form that already runs them one at a time fails the same routes, so
    /// step 1 could not make the clause pass. What each size holds is the stage bundle's
    /// measurement and is not restated here. <c>eng/measure-frame-cost.py</c>'s own
    /// <c>DEFAULT_STACK_BYTES</c> is stated rather than read, so it moved with this constant
    /// <i>(JSC-226)</i>.
    /// </para>
    /// <para>
    /// The room this leaves is what it always left: the built-ins that recurse in C# without going
    /// through a call - a comparison function driving a sort, a cycle-free walk of a deep object in
    /// JSON - along with the stack a host has already used before it reached this profile.
    /// </para>
    /// <para>
    /// <b>The figure is a ceiling on ADDRESS SPACE and not on memory.</b> A thread's stack is
    /// reserved when the thread is made and committed a page at a time as it is used, so a program
    /// that never recurses pays for none of it - which is what makes measuring against the declared
    /// maximum the right conservatism rather than an expensive one.
    /// </para>
    /// <para>
    /// <b>A thread per invocation rather than one per instance.</b> An instance can outlive many
    /// invocations, and a thread parked between them would be a resource this profile holds while
    /// doing nothing; a fresh one costs a fraction of a millisecond against a program that runs for
    /// milliseconds at least, and it starts every invocation with the same stack whatever the
    /// previous one did.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=A68FD7
    // Broiler-Human:        PENDING
    private const int GuestStackBytes = 208 * 1024 * 1024;

    /// <summary>Runs one piece of host-supplied work on a stack this profile declared.</summary>
    /// <remarks>
    /// The embedder's installer allocates in the realm and can recurse as deeply as whatever it is
    /// building, so it gets the same stack guest code gets rather than the caller's. Whatever it
    /// raises is carried back and rethrown on the calling thread, so the caller sees the exception
    /// it would have seen had the body run inline.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=5EAA95
    // Broiler-Falsified-If: host-supplied setup runs on the caller's stack
    // Broiler-Human:        PENDING
    private static void RunOnGuestStack(Action body)
    {
        ExceptionDispatchInfo? raised = null;

        var worker = new Thread(
            () =>
            {
                try
                {
                    body();
                }
                catch (Exception failure)
                {
                    raised = ExceptionDispatchInfo.Capture(failure);
                }
            },
            GuestStackBytes)
        {
            IsBackground = true,
            Name = "broiler-js-guest",
        };

        worker.Start();
        worker.Join();
        raised?.Throw();
    }

    /// <summary>Runs one entry point on a thread whose stack this profile declared.</summary>
    /// <remarks>
    /// Whatever the guest raises is carried back and rethrown here, so the caller sees the same
    /// exception it would have seen had the interpreter run on its own thread. The profile declares
    /// <c>Agile</c> thread affinity, so the core pins no operation to a thread, and the one host
    /// capability this profile imports declares caller-thread affinity - which this satisfies: the
    /// thread that calls it is the thread the guest is running on.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=6F728A
    // Broiler-Falsified-If: guest code runs on the caller's stack, or an exception the guest raised does not reach the caller
    // Broiler-Human:        PENDING
    private static JsValue RunOnGuestStack(JsInstance instance, uint? unit)
    {
        var completed = JsValue.Undefined;
        JsAbort? pending = null;
        ExceptionDispatchInfo? raised = null;

        var worker = new Thread(
            () =>
            {
                try
                {
                    // THE HOST WINDOW OPENS HERE AND NOWHERE ELSE, because this is the thread the
                    // guest runs on and this is the span in which a meter is live. A host function
                    // body reached from guest code inside these braces may touch the realm; the
                    // same object touched outside them is refused, because outside them there is
                    // nothing to charge and no operation to fault.
                    instance.Engine.BeginHostStep();

                    try
                    {
                        // A DRAIN RUNS ON THE SAME STACK A SCRIPT DOES. A job is guest code and can
                        // recurse exactly as guest code does, so running it on the caller's stack
                        // would reintroduce the process termination JSC-79 records.
                        // A HOST DRAIN SWEEPS ONCE, AT ITS START AND BEFORE ANY GUEST CODE, and a
                        // script never does (JSD-0029 section 4.2): this is one of the two points
                        // the collector is read at.
                        if (unit is { } entry)
                        {
                            completed = instance.Engine.RunEntry(instance.Program, entry);
                        }
                        else
                        {
                            instance.Engine.SweepFinalization();
                            completed = instance.Engine.DrainJobs();

                            // A DRAIN ALSO SETTLES THE AGENT'S ASYNCHRONOUS WAITERS, waiting for the
                            // earliest deadline when nothing else is due, and runs what that queues
                            // (JSD-0041 section 4).
                            while (instance.Engine.SettleWaiters(wait: true))
                            {
                                completed = instance.Engine.DrainJobs();
                            }
                        }
                    }
                    finally
                    {
                        pending = instance.Engine.EndHostStep();
                    }

                    // An abort host code caught and discarded is raised here, where nothing else is
                    // propagating. Raising it from the finally above would have replaced whatever
                    // was already on its way out, which is the case the latch exists to preserve.
                    if (pending is not null)
                    {
                        throw pending;
                    }
                }
                catch (Exception failure)
                {
                    raised = ExceptionDispatchInfo.Capture(failure);
                }
            },
            GuestStackBytes)
        {
            IsBackground = true,
            Name = "broiler-js-guest",
        };

        worker.Start();
        worker.Join();
        raised?.Throw();
        return completed;
    }

    /// <summary>Runs one job on a thread whose stack this profile declared.</summary>
    /// <remarks>
    /// A job is guest code and recurses exactly as guest code does, so it gets the same stack a
    /// script gets. What it returns is the rendering of whatever it threw, or the empty string —
    /// carried out rather than raised, because a job that throws does not stop the stepping any
    /// more than it stops a drain.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=853E45
    // Broiler-Falsified-If: a job runs on the caller's stack, or a job that throws ends the stepping
    // Broiler-Human:        PENDING
    private static string RunOneJobOnGuestStack(JsInstance instance)
    {
        var rendered = string.Empty;
        ExceptionDispatchInfo? raised = null;

        var worker = new Thread(
            () =>
            {
                try
                {
                    // THE HOST WINDOW OPENS FOR A SINGLE JOB TOO, and leaving it shut here was a
                    // defect rather than a decision. A job is guest code; a promise reaction is a
                    // job; and a reaction that reaches a host method is the ordinary way an
                    // embedder's code runs after an await. Without the bracket that method met a
                    // realm that refused it, and the refusal named the realm rather than the
                    // stepping path that had failed to open it - so a drain worked and a step did
                    // not, which is a difference no embedder could have accounted for.
                    instance.Engine.BeginHostStep();
                    JsAbort? pending;

                    try
                    {
                        // A HOST STEP SWEEPS BEFORE ITS TURN'S JOB, the other of the two points the
                        // collector is read at; a cleanup it queues is that turn's job when the
                        // queue was empty (JSD-0029 section 4.2).
                        instance.Engine.SweepFinalization();

                        // AND SETTLES THE WAITERS THAT ARE DUE, without waiting for one that is not.
                        _ = instance.Engine.SettleWaiters(wait: false);

                        if (instance.Engine.StepOneJob(out var thrown))
                        {
                            rendered = instance.Engine.Render(thrown);
                        }
                    }
                    finally
                    {
                        pending = instance.Engine.EndHostStep();
                    }

                    if (pending is not null)
                    {
                        throw pending;
                    }
                }
                catch (Exception failure)
                {
                    raised = ExceptionDispatchInfo.Capture(failure);
                }
            },
            GuestStackBytes)
        {
            IsBackground = true,
            Name = "broiler-js-guest",
        };

        worker.Start();
        worker.Join();
        raised?.Throw();
        return rendered;
    }

    /// <summary>
    /// The name of the thrown value's constructor, which is what a negative expectation matches.
    /// </summary>
    /// <remarks>
    /// It is read through the ordinary property path rather than off a C# type, because the value
    /// a program throws may be an object of its own whose constructor is a guest function - which
    /// is exactly the case the conformance suite's own <c>Test262Error</c> is.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=4CF0BB
    // Broiler-Human:        PENDING
    private static string ConstructorName(JsInstance instance, JsValue value)
    {
        if (!value.IsObject)
        {
            return string.Empty;
        }

        try
        {
            var constructor = instance.Engine.GetProperty(value, "constructor");

            if (!constructor.IsObject)
            {
                return string.Empty;
            }

            var name = instance.Engine.GetProperty(constructor, "name");
            return name.IsString ? name.AsString() : string.Empty;
        }
        catch (JsThrow)
        {
            return string.Empty;
        }
        catch (JsAbort)
        {
            return string.Empty;
        }
    }
}
