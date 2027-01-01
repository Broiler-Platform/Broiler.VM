// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   36
// Annotated:        36/36
// Exempt:           26
// Human-reviewed:   0/36
// IP risk:          Low
// Security risk:    High
// Criteria:         13/2
// Resource impact:  8/10 max
// Unverified:       36
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Abstractions;

namespace Broiler.VM;

/// <summary>
/// The execution domain and the unit of isolation: one catalog, one set of ceilings, one bound
/// capability table, and the operations that run under them.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Verify"/> is the one verification entry point in the whole core. Its parameter set is
/// exactly the descriptor, the complete byte range and a cancellation token, and nothing else, so an
/// incremental or streaming form cannot arrive as a quiet widening of a signature - adding one is a
/// numbered amendment. It takes no execution slot, because verifying without running is an ordinary
/// use of the surface rather than a second, tool-shaped API.
/// </para>
/// <para>
/// No member returns a task or any other awaitable, and no type here implements a completion
/// interface. Contract version 1 admits no asynchronous runtime creation, verification or
/// invocation: a profile that must wait suspends, and the host resumes it.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C1CA36
// Broiler-Falsified-If: a second member verifies bytes into a handle, or a member here returns a task or awaitable
// Broiler-Human:        PENDING
public sealed partial class VmRuntime : System.IDisposable
{
    private readonly object gate = new();
    private readonly VmCatalog catalog;
    private readonly VmRuntimeCreationOptions options;
    private readonly VmBudgetLevel runtimeLevel;
    private readonly VmAggregateBudget? parent;
    private readonly VmGuestLoadBounds guestLoadBounds;
    private readonly System.Collections.Generic.Dictionary<string, VmProfileRuntimeState> profiles = new(System.StringComparer.Ordinal);
    private readonly System.Collections.Generic.List<VmInstanceImplementation> instances = new();
    private readonly System.Collections.Generic.Dictionary<ulong, VmOperation> suspended = new();

    private VmRuntimeState state = VmRuntimeState.Ready;
    /// <summary>
    /// How deep the CURRENT CALL STACK is inside a non-reentrant host capability.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Call-stack scoped, not runtime-wide, and the difference is the whole of what this field
    /// records. Non-reentrancy is a statement about a call stack: the capability must not call back
    /// into the runtime that invoked it. A runtime-wide counter answered a different question -
    /// "is any capability running anywhere in this runtime right now" - and refused every other
    /// thread's ordinary call for the duration, so a capability that took a lock, read a file or
    /// waited on anything stopped the whole runtime for every caller. The refusal looked like a
    /// contract being enforced and was availability being lost.
    /// </para>
    /// <para>
    /// <strong>Why the depth is boxed rather than an <c>AsyncLocal&lt;int&gt;</c>.</strong> An
    /// async-local entry is removed from the thread's execution context when it is set to
    /// <c>null</c>, and only then. A value-typed one can never be set to null: returning the depth
    /// to zero stores a boxed <c>0</c>, which is a present value, so the entry stays on the thread
    /// for as long as the thread lives - one per runtime object that ever ran a capability or a
    /// provider call there, never released, not even by disposing the runtime.
    /// </para>
    /// <para>
    /// That is not a slow leak of a few bytes. Every async-local write on a thread copies the whole
    /// map, so the cost of entering any scope grows linearly with the number of runtimes that
    /// thread has ever used, and a host that creates runtimes in a loop pays quadratically. VM-5's
    /// baseline measured it: the same instantiate-and-invoke allocated 9,960 bytes early in a run
    /// and 1,188,872 bytes after seventy thousand runtimes, with a bare async-local write on the
    /// same thread going from 72 bytes to 393,072.
    /// </para>
    /// <para>
    /// So zero is represented by the absence of a value. Depth one and above box an int, which is a
    /// transient allocation on a path that is already calling out to a host.
    /// </para>
    /// </remarks>
    private readonly System.Threading.AsyncLocal<object?> inCapabilityDepth = new();
    private int entryDepth;
    private int activeVerifications;

    private VmRuntime(
        VmObjectId objectId,
        VmCatalog catalog,
        VmRuntimeCreationOptions options,
        VmBudgetLevel runtimeLevel,
        VmAggregateBudget? parent,
        VmGuestLoadBounds guestLoadBounds)
    {
        ObjectId = objectId;
        this.catalog = catalog;
        this.options = options;
        this.runtimeLevel = runtimeLevel;
        this.parent = parent;
        this.guestLoadBounds = guestLoadBounds;
    }

    /// <summary>This runtime's identity.</summary>
    public VmObjectId ObjectId { get; }

    /// <summary>Its current state.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=ED336E
    // Broiler-Human:        PENDING
    public VmRuntimeState State
    {
        get
        {
            lock (gate)
            {
                return state;
            }
        }
    }

    /// <summary>The catalog this runtime was created over.</summary>
    public VmCatalog Catalog => catalog;

    /// <summary>Whether this runtime enables external suspension.</summary>
    public VmExternalSuspensionMode ExternalSuspension => options.ExternalSuspension;

    /// <summary>
    /// Creates a runtime. It never throws: every failure a host or a composition can cause is a
    /// returned result.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=C24B6B
    // Broiler-Human:        PENDING
    public static VmRuntimeCreationResult Create(VmCatalog catalog, VmRuntimeCreationOptions options)
    {
        if (catalog is null)
        {
            throw new System.ArgumentNullException(nameof(catalog));
        }

        if (options is null)
        {
            throw new System.ArgumentNullException(nameof(options));
        }

        var objectId = VmObjectId.Mint();

        var baseline = VmDiagnostics.Create(
            VmStage.RuntimeCreation, VmOutcome.None, VmReason.None, objectId,
            VmInitiator.Caller, VmAttemptedCall.None);

        if (options.MaxSuspendedResidency <= System.TimeSpan.Zero ||
            options.MaxSuspendedResidency == System.Threading.Timeout.InfiniteTimeSpan)
        {
            return VmRuntimeCreationResult.HostFailure(
                VmReason.SuspendedResidencyUnbounded,
                baseline.WithOutcome(VmStage.RuntimeCreation, VmOutcome.HostFailure, VmReason.SuspendedResidencyUnbounded, VmInitiator.Caller));
        }

        if (options.MaxLiveSuspendedOperations <= 0)
        {
            return VmRuntimeCreationResult.HostFailure(
                VmReason.SuspendedOperationLimitUnbounded,
                baseline.WithOutcome(VmStage.RuntimeCreation, VmOutcome.HostFailure, VmReason.SuspendedOperationLimitUnbounded, VmInitiator.Caller));
        }

        if (!VmCeilingResolution.TryResolve(catalog, options, out var ceilings, out var replenishing, out var failure))
        {
            return VmRuntimeCreationResult.HostFailure(
                failure,
                baseline.WithOutcome(VmStage.RuntimeCreation, VmOutcome.HostFailure, failure, VmInitiator.Caller));
        }

        if (!TryResolveGuestLoadBounds(catalog, options, out var guestBounds, out var boundsFailure))
        {
            return VmRuntimeCreationResult.HostFailure(
                boundsFailure,
                baseline.WithOutcome(VmStage.RuntimeCreation, VmOutcome.HostFailure, boundsFailure, VmInitiator.Caller));
        }

        // The parent is asked last, after every composition-shaped defect has been ruled out, so a
        // host debugging its wiring does not have to spend parent allowance to see the next error.
        if (options.AggregateBudget is not null && !options.AggregateBudget.TryAdmitRuntime(out var admission))
        {
            var outcome = admission is VmReason.AggregateBudgetDisposed
                ? VmOutcome.InvalidState
                : VmOutcome.ResourceExhaustion;

            var diagnostics = baseline
                .WithOutcome(VmStage.RuntimeCreation, outcome, admission, VmInitiator.Caller)
                .WithExhaustion(VmBudgetDimension.LiveRuntimes, VmBudgetScope.Aggregate);

            return outcome is VmOutcome.InvalidState
                ? VmRuntimeCreationResult.InvalidState(admission, diagnostics)
                : VmRuntimeCreationResult.ResourceExhaustion(admission, diagnostics);
        }

        var runtime = new VmRuntime(
            objectId,
            catalog,
            options,
            new VmBudgetLevel(VmBudgetScope.Runtime, ceilings, replenishing),
            options.AggregateBudget,
            guestBounds);

        if (!runtime.TryBindCapabilities(out var bindingFailure, out var bindingCapability))
        {
            options.AggregateBudget?.ReleaseRuntime();

            return VmRuntimeCreationResult.HostFailure(
                bindingFailure,
                baseline
                    .WithOutcome(VmStage.RuntimeCreation, VmOutcome.HostFailure, bindingFailure, VmInitiator.Caller)
                    .WithCapability(bindingCapability, 0, default));
        }

        return VmRuntimeCreationResult.Normal(
            runtime,
            baseline.WithOutcome(VmStage.RuntimeCreation, VmOutcome.Normal, VmReason.NormalCompleted, VmInitiator.Caller));
    }

    /// <summary>
    /// Verifies caller-owned bytes into an immutable, profile-bound handle.
    /// </summary>
    /// <remarks>
    /// The handle owns a snapshot or a fully decoded form of the payload, so mutating, disposing or
    /// concurrently overwriting the caller's buffer afterwards cannot change what was verified.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=8; Fingerprint=D50EA5
    // Broiler-Falsified-If: a call from inside a bound non-reentrant capability is refused, though the record permits it
    // Broiler-Human:        PENDING
    public VmVerificationResult Verify(
        in VmArtifactDescriptor descriptor,
        System.ReadOnlySpan<byte> payload,
        System.Threading.CancellationToken cancellationToken)
    {
        var baseline = VmDiagnostics
            .Create(VmStage.Verification, VmOutcome.None, VmReason.None, ObjectId, VmInitiator.Caller, VmAttemptedCall.Verify)
            .WithArtifact(default, (ulong)payload.Length, descriptor.CallerIdentity);

        if (!TryBeginCall(out var stateFailure))
        {
            return VmVerificationResult.InvalidState(
                stateFailure,
                Invalid(baseline, VmStage.Verification, stateFailure, VmObjectKind.Runtime, VmAttemptedCall.Verify));
        }

        try
        {
            return VerifyCore(in descriptor, payload, cancellationToken, baseline, VmArtifactOrigin.Caller, null);
        }
        finally
        {
            EndCall();
        }
    }

    /// <summary>Instantiates a verified artifact into profile-owned mutable state.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=7; Fingerprint=C9F945
    // Broiler-Human:        PENDING
    public VmInstantiationResult Instantiate(
        VmVerifiedArtifact artifact,
        System.Threading.CancellationToken cancellationToken) =>
        Instantiate(artifact, VmLimitOverrides.None, cancellationToken);

    /// <summary>
    /// Instantiates a verified artifact under stated instance limits.
    /// </summary>
    /// <remarks>
    /// An omitted dimension inherits the handle's materialized instantiation ceiling. A stated one
    /// may only tighten it: an override that would raise a bound is refused as a host failure
    /// naming the dimension, and no part of the set is applied. Raising a ceiling is not something
    /// an override can do at all - it requires verifying the artifact again under a runtime whose
    /// own ceiling permits it, which produces a handle with a different identity.
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Medium; Resources=7; Fingerprint=1DB9D3
    // Broiler-Falsified-If: a refused override leaves any dimension of the instance ceiling changed
    // Broiler-Human:        PENDING
    public VmInstantiationResult Instantiate(
        VmVerifiedArtifact artifact,
        VmLimitOverrides limitOverrides,
        System.Threading.CancellationToken cancellationToken)
    {
        var baseline = VmDiagnostics.Create(
            VmStage.Instantiation, VmOutcome.None, VmReason.None, ObjectId,
            VmInitiator.Caller, VmAttemptedCall.Instantiate);

        if (artifact is null)
        {
            throw new System.ArgumentNullException(nameof(artifact));
        }

        if (!TryBeginCall(out var stateFailure))
        {
            return VmInstantiationResult.InvalidState(
                stateFailure,
                Invalid(baseline, VmStage.Instantiation, stateFailure, VmObjectKind.Runtime, VmAttemptedCall.Instantiate));
        }

        try
        {
            return VmInstantiation.Run(this, artifact, limitOverrides, cancellationToken, baseline);
        }
        finally
        {
            EndCall();
        }
    }

    /// <summary>
    /// Resumes a suspended operation. The single resume entry point: there is no second path, so
    /// there is no second admission check and no race between two of them.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=7; Fingerprint=111567
    // Broiler-Falsified-If: the parent admits the resumption after the operation resumed or after the token was spent
    // Broiler-Human:        PENDING
    public VmResumeResult Resume(VmSuspension suspension)
    {
        if (suspension is null)
        {
            throw new System.ArgumentNullException(nameof(suspension));
        }

        var baseline = VmDiagnostics.Create(
            VmStage.Resume, VmOutcome.None, VmReason.None, ObjectId, VmInitiator.Caller, VmAttemptedCall.Resume);

        if (!TryBeginCall(out var stateFailure))
        {
            return VmResumeResult.InvalidState(
                suspension.SuspendedStage,
                stateFailure,
                Invalid(baseline, VmStage.Resume, stateFailure, VmObjectKind.Runtime, VmAttemptedCall.Resume));
        }

        try
        {
            if (!suspension.RuntimeId.Equals(ObjectId))
            {
                return VmResumeResult.InvalidState(
                    suspension.SuspendedStage,
                    VmReason.ForeignHandle,
                    Invalid(baseline, VmStage.Resume, VmReason.ForeignHandle, VmObjectKind.Suspension, VmAttemptedCall.Resume));
            }

            VmOperation? operation;

            lock (gate)
            {
                // Keyed by the operation, not by the suspension object. One operation may park
                // more than once over its life, and it is the operation that is resumed.
                if (!suspended.TryGetValue(OperationKey(suspension.OperationId), out operation))
                {
                    operation = null;
                }
            }

            if (operation is null)
            {
                return VmResumeResult.InvalidState(
                    suspension.SuspendedStage,
                    VmReason.ResumeTokenConsumed,
                    Invalid(baseline, VmStage.Resume, VmReason.ResumeTokenConsumed, VmObjectKind.Suspension, VmAttemptedCall.Resume));
            }

            // The declared thread affinity, before anything is consumed. A profile that pins its
            // operations to their starting thread is refused here rather than inside the operation,
            // because the resume token is single-use: checking after it was consumed would turn a
            // refusal into a lost operation, and the caller would have no way to retry on the right
            // thread. Cancellation and disposal stay callable from any thread whatever the affinity
            // says, which is ADR 0009's guarantee G1.
            if (!operation.AffinityAdmitsCurrentThread)
            {
                return VmResumeResult.InvalidState(
                    suspension.SuspendedStage,
                    VmReason.ThreadAffinityViolation,
                    Invalid(baseline, VmStage.Resume, VmReason.ThreadAffinityViolation, VmObjectKind.Operation, VmAttemptedCall.Resume));
            }

            // The parent is asked before the operation is resumed, not after. Once a shared parent
            // has no remaining allowance no operation may be resumed under it, and a resumption
            // that ran first and reported exhaustion afterwards would already have spent work the
            // parent had no allowance for.
            if (Parent is not null && !Parent.AdmitsResumption(out var parentRefusal))
            {
                var outcome = parentRefusal is VmReason.AggregateBudgetDisposed
                    ? VmOutcome.InvalidState
                    : VmOutcome.ResourceExhaustion;

                var diagnostics = baseline
                    .WithOutcome(VmStage.Resume, outcome, parentRefusal, VmInitiator.Core)
                    .WithExhaustion(VmBudgetDimension.Fuel, VmBudgetScope.Aggregate);

                return outcome is VmOutcome.InvalidState
                    ? VmResumeResult.InvalidState(suspension.SuspendedStage, parentRefusal, diagnostics)
                    : VmResumeResult.ResourceExhaustion(suspension.SuspendedStage, parentRefusal, diagnostics);
            }

            if (!suspension.TryConsume())
            {
                return VmResumeResult.InvalidState(
                    suspension.SuspendedStage,
                    VmReason.ResumeTokenConsumed,
                    Invalid(baseline, VmStage.Resume, VmReason.ResumeTokenConsumed, VmObjectKind.Suspension, VmAttemptedCall.Resume));
            }

            lock (gate)
            {
                suspended.Remove(OperationKey(suspension.OperationId));
            }

            return operation.Resume(baseline);
        }
        finally
        {
            EndCall();
        }
    }

    /// <summary>
    /// Expires suspended operations that have outstayed their residency. Callable from any thread
    /// and never blocking.
    /// </summary>
    /// <remarks>
    /// A deadline the core enforced with its own timer would be a thread the runtime does not have
    /// and a policy the host did not choose. Instead the host polls, and the bound is enforced when
    /// it does.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=98521F
    // Broiler-Human:        PENDING
    public VmControlResult PollDeadlines()
    {
        System.Collections.Generic.List<VmOperation>? expired = null;

        lock (gate)
        {
            if (state is VmRuntimeState.Disposed)
            {
                return VmControlResult.InvalidState(VmReason.ObjectDisposed);
            }

            foreach (var pair in suspended)
            {
                if (pair.Value.HasOutstayed(options.MaxSuspendedResidency))
                {
                    (expired ??= new System.Collections.Generic.List<VmOperation>()).Add(pair.Value);
                }
            }

            if (expired is not null)
            {
                foreach (var operation in expired)
                {
                    suspended.Remove(operation.Key);
                }
            }
        }

        if (expired is null)
        {
            return VmControlResult.NoOp;
        }

        foreach (var operation in expired)
        {
            operation.Expire();
        }

        return VmControlResult.Accepted;
    }

    /// <summary>Requests cancellation of every operation in this runtime.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=7F7D9F
    // Broiler-Human:        PENDING
    public VmControlResult RequestCancel()
    {
        lock (gate)
        {
            if (state is VmRuntimeState.Disposed)
            {
                return VmControlResult.InvalidState(VmReason.ObjectDisposed);
            }

            foreach (var instance in instances)
            {
                instance.RequestCancel();
            }
        }

        return VmControlResult.Accepted;
    }

    /// <summary>Reads this runtime's consumption and remaining allowance.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=3A96C7
    // Broiler-Falsified-If: a read taken while an operation runs reports less than that operation has been admitted
    // Broiler-Human:        PENDING
    public VmBudgetSnapshot GetBudgetSnapshot()
    {
        lock (gate)
        {
            // Every operation of this runtime first, because every one of them can be holding fuel
            // it has already been admitted and not yet committed: a block is committed only when its
            // holder renews it or something settles it, and a poll does neither. A host reading a
            // running runtime is asking what has been spent, and a figure that stopped at what each
            // operation had committed would answer a different question.
            runtimeLevel.FuelPreAdmissions!.SettleAll();

            return runtimeLevel.Snapshot();
        }
    }

    /// <summary>
    /// Disposes the runtime. Idempotent, and terminal: every later call returns an invalid state.
    /// </summary>
    /// <remarks>
    /// Suspended operations are unwound through the profile's own terminal-unwind entry point under
    /// the tighter of its declared abandon budget and the runtime's unwind budget, so a parked
    /// operation can never block disposal indefinitely.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=5CA1AB
    // Broiler-Falsified-If: the configured drain budget is read nowhere here, so disposal never waits for an operation
    // Broiler-Human:        PENDING
    public VmControlResult Dispose()
    {
        System.Collections.Generic.List<VmOperation> parked;
        System.Collections.Generic.List<VmInstanceImplementation> live;

        lock (gate)
        {
            if (state is VmRuntimeState.Disposed)
            {
                return VmControlResult.NoOp;
            }

            if (state is VmRuntimeState.Disposing)
            {
                return VmControlResult.NoOp;
            }

            state = VmRuntimeState.Disposing;
            parked = new System.Collections.Generic.List<VmOperation>(suspended.Values);
            suspended.Clear();
            live = new System.Collections.Generic.List<VmInstanceImplementation>(instances);
        }

        foreach (var operation in parked)
        {
            operation.Abandon();
        }

        // One budget for the whole disposal, not one per instance. A runtime with twenty instances
        // and a five-second budget would otherwise take a hundred seconds to dispose, which is a
        // bound in name only: the host asked how long ITS call may take.
        var deadline = System.DateTime.UtcNow + options.DisposeDrainBudget;

        foreach (var instance in live)
        {
            var remaining = deadline - System.DateTime.UtcNow;

            instance.Dispose(remaining > System.TimeSpan.Zero ? remaining : System.TimeSpan.Zero);
        }

        lock (gate)
        {
            // Hygiene, not correctness: a thread a step left running can still be holding fuel, and
            // the table would otherwise keep a reference to a meter of a runtime that is finished.
            runtimeLevel.FuelPreAdmissions!.SettleAll();

            instances.Clear();
            profiles.Clear();
            state = VmRuntimeState.Disposed;
        }

        parent?.ReleaseRuntime();
        return VmControlResult.Accepted;
    }

    /// <inheritdoc/>
    void System.IDisposable.Dispose() => Dispose();

    // ---- internals ------------------------------------------------------------------------

    internal object Gate => gate;

    internal VmRuntimeCreationOptions Options => options;

    /// <summary>Enters the capability boundary for a provider call.</summary>
    /// <remarks>
    /// A provider is a capability, and it is the one kind for which non-reentrancy is mandatory:
    /// the descriptor is refused at catalog construction if it declares otherwise. Calling it
    /// outside the boundary left that declaration enforced nowhere, so a provider could re-enter
    /// the very runtime whose load it was answering.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D35C94
    // Broiler-Falsified-If: a provider is invoked on a path that never enters this boundary
    // Broiler-Human:        PENDING
    internal CapabilityEntry EnterProviderCall() => EnterCapability(VmCapabilityReentrancy.NonReentrant);

    /// <summary>Leaves the capability boundary for a provider call.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=57DB75
    // Broiler-Human:        PENDING
    internal void LeaveProviderCall(in CapabilityEntry entry) =>
        LeaveCapability(VmCapabilityReentrancy.NonReentrant, in entry);

    internal VmAggregateBudget? Parent => parent;

    internal VmBudgetLevel RuntimeLevel => runtimeLevel;

    internal VmGuestLoadBounds GuestLoadBounds => guestLoadBounds;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BC21D0
    // Broiler-Human:        PENDING
    internal void Poison()
    {
        lock (gate)
        {
            if (state is VmRuntimeState.Ready)
            {
                state = VmRuntimeState.Poisoned;
            }
        }
    }

    /// <summary>
    /// What entering a non-reentrant capability changed, so that leaving it can undo exactly that.
    /// </summary>
    /// <remarks>
    /// Two execution contexts: the one the thread ran under before the depth was raised, and the one
    /// raising the depth installed. A default entry records neither, and means that leaving writes
    /// the depth back.
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=ADR-0011; IP=Low; Security=Medium; Resources=0; Fingerprint=8B7BA7
    // Broiler-Human:        PENDING
    internal readonly struct CapabilityEntry
    {
        internal CapabilityEntry(System.Threading.ExecutionContext before, System.Threading.ExecutionContext inside)
        {
            Before = before;
            Inside = inside;
        }

        /// <summary>The context the thread ran under before the depth was raised.</summary>
        internal System.Threading.ExecutionContext? Before { get; }

        /// <summary>The context raising the depth installed.</summary>
        internal System.Threading.ExecutionContext? Inside { get; }
    }

    /// <summary>
    /// Raises this runtime's capability depth on the current call stack, for a non-reentrant
    /// capability, and records the contexts on either side of that write.
    /// </summary>
    /// <remarks>
    /// The context before the write is captured before it, and the context the write installed is
    /// captured straight after it, with nothing in between: those two are what let the return put the
    /// thread back exactly where it was. A thread whose flow is suppressed captures no context, so
    /// such an entry records nothing and its return writes the depth back as it always did.
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=ADR-0011; IP=Low; Security=Medium; Resources=0; Fingerprint=25797B
    // Broiler-Falsified-If: the context a capability's return may put back is captured after the depth is raised
    // Broiler-Human:        PENDING
    internal CapabilityEntry EnterCapability(VmCapabilityReentrancy reentrancy)
    {
        if (reentrancy is not VmCapabilityReentrancy.NonReentrant)
        {
            return default;
        }

        var before = System.Threading.ExecutionContext.Capture();

        inCapabilityDepth.Value = CapabilityDepth + 1;

        return before is null
            ? default
            : new CapabilityEntry(before, System.Threading.ExecutionContext.Capture()!);
    }

    /// <summary>The current call stack's capability depth, where absent means zero.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D9E0F2
    // Broiler-Falsified-If: a depth of zero is ever STORED rather than absent, which retains the entry
    // Broiler-Human:        PENDING
    private int CapabilityDepth => inCapabilityDepth.Value is int depth ? depth : 0;

    /// <summary>
    /// Lowers this runtime's capability depth on the current call stack when a non-reentrant
    /// capability returns.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When the thread still runs under the very context raising the depth installed, the capability
    /// changed nothing, and the thread is put back under the context it was entered from. An
    /// execution context is immutable - setting any AsyncLocal builds a new context object and
    /// installs it - so the two differ only in the depth, and putting back the entry context gives
    /// every AsyncLocal exactly the value writing the depth back would give, the depth included. It
    /// also leaves the thread under the context the step's environment meter last resolved under,
    /// so the step's next charge can still use that answer instead of reading the AsyncLocal again.
    /// </para>
    /// <para>
    /// Any other context means the capability changed something - wrote an AsyncLocal, suppressed
    /// the flow, or installed another context - and then the depth is written back as it always was,
    /// so that change survives. The return after putting the context back is load-bearing when calls
    /// nest: without it an inner call's return would lower the depth a second time, while the outer
    /// non-reentrant capability is still running.
    /// </para>
    /// <para>
    /// An entry that recorded no context always writes the depth back. That is an entry made with
    /// the flow suppressed, and a flow suppressed for the whole call captures no context at its
    /// return either, so without asking what the entry recorded the absent context found at the
    /// return would compare equal to the absent one recorded at entry. There is no context to put
    /// back then, and asking to put back an absent one throws inside the call's own return.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=ADR-0011; IP=Low; Security=Medium; Resources=0; Fingerprint=BF8933
    // Broiler-Falsified-If: a capability's return puts back the context it was entered from while the capability left a different one installed, or puts a context back when its entry recorded none, or leaves in place the depth its entry raised, or lowers the depth further than its entry raised it
    // Broiler-Human:        PENDING
    internal void LeaveCapability(VmCapabilityReentrancy reentrancy, in CapabilityEntry entry)
    {
        if (reentrancy is VmCapabilityReentrancy.NonReentrant)
        {
            if (entry.Before is not null &&
                ReferenceEquals(System.Threading.ExecutionContext.Capture(), entry.Inside))
            {
                System.Threading.ExecutionContext.Restore(entry.Before);
                return;
            }

            var depth = CapabilityDepth - 1;

            // Null, not zero. Storing zero would leave the entry on this thread forever; storing
            // nothing is what actually releases it, and releasing it is the whole point.
            inCapabilityDepth.Value = depth > 0 ? depth : null;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C794E0
    // Broiler-Falsified-If: Dispose, RequestCancel or PollDeadlines reaches its body without passing this gate
    // Broiler-Human:        PENDING
    internal bool TryBeginCall(out VmReason failure)
    {
        lock (gate)
        {
            switch (state)
            {
                case VmRuntimeState.Disposed:
                    failure = VmReason.ObjectDisposed;
                    return false;

                case VmRuntimeState.Disposing:
                    failure = VmReason.ObjectDisposing;
                    return false;

                case VmRuntimeState.Poisoned:
                    failure = VmReason.TerminalFault;
                    return false;
            }

            // A public call reached from inside a non-reentrant host capability is refused rather
            // than admitted: the capability declared that it would not re-enter, and enforcing that
            // is the difference between a declaration and a comment.
            if (CapabilityDepth > 0)
            {
                failure = VmReason.ReentrantRuntimeCallFromCapability;
                return false;
            }

            entryDepth++;
            failure = VmReason.None;
            return true;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4F8277
    // Broiler-Human:        PENDING
    internal void EndCall()
    {
        lock (gate)
        {
            if (entryDepth > 0)
            {
                entryDepth--;
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CEE37D
    // Broiler-Human:        PENDING
    internal bool TryEnterVerification(int slots)
    {
        lock (gate)
        {
            if (activeVerifications >= slots)
            {
                return false;
            }

            activeVerifications++;
            return true;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1F9B17
    // Broiler-Human:        PENDING
    internal void ExitVerification()
    {
        lock (gate)
        {
            if (activeVerifications > 0)
            {
                activeVerifications--;
            }
        }
    }

    /// <summary>
    /// Publishes a newly created instance, or refuses when the runtime is no longer taking any.
    /// </summary>
    /// <remarks>
    /// An instantiation that was in flight when disposal began would otherwise be registered into a
    /// runtime that had already walked its instance list: the instance would never be disposed, its
    /// lease would pin its handle for the life of the process, and its retained bytes would stay
    /// charged to a runtime nobody can read any more. Refusing here lets the instantiation path
    /// dispose what it just built, which is the only party that can.
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=ADR-0004; IP=Low; Security=Medium; Resources=2; Fingerprint=84FBAC
    // Broiler-Falsified-If: an instance is registered after Dispose has taken its snapshot of the list
    // Broiler-Human:        PENDING
    internal bool RegisterInstance(VmInstanceImplementation instance)
    {
        lock (gate)
        {
            if (state is not VmRuntimeState.Ready)
            {
                return false;
            }

            instances.Add(instance);
            return true;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=E42A60
    // Broiler-Human:        PENDING
    internal void ForgetInstance(VmInstanceImplementation instance)
    {
        lock (gate)
        {
            instances.Remove(instance);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5C49BB
    // Broiler-Human:        PENDING
    internal bool TryPark(VmOperation operation, out VmReason failure)
    {
        lock (gate)
        {
            if (suspended.Count >= options.MaxLiveSuspendedOperations)
            {
                failure = VmReason.SuspendedOperationLimitReached;
                return false;
            }

            suspended[operation.Key] = operation;
            failure = VmReason.None;
            return true;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=580E00
    // Broiler-Human:        PENDING
    internal void Unpark(VmOperation operation)
    {
        lock (gate)
        {
            suspended.Remove(operation.Key);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=9CAE61
    // Broiler-Human:        PENDING
    internal VmProfileRuntimeState GetProfileState(VmProfileDescriptor descriptor)
    {
        lock (gate)
        {
            var key = descriptor.ProfileId.ToString();

            if (!profiles.TryGetValue(key, out var profileState))
            {
                profileState = new VmProfileRuntimeState(descriptor);
                profiles[key] = profileState;
            }

            return profileState;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=2; Fingerprint=FD5A52
    // Broiler-Human:        PENDING
    internal bool TryGetDescriptor(VmProfileId profileId, out VmProfileDescriptor descriptor) =>
        catalog.TryGetDescriptor(profileId, out descriptor);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=288E23
    // Broiler-Human:        PENDING
    internal VmCapabilityBinding[] BindingsFor(VmProfileDescriptor descriptor) =>
        GetProfileState(descriptor).Bindings;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=404CBC
    // Broiler-Human:        PENDING
    internal IVmArtifactProvider? ProviderFor(VmProfileDescriptor descriptor) =>
        GetProfileState(descriptor).Provider;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DD94B2
    // Broiler-Falsified-If: two live operation identities reduce to one key, so parking the second evicts the first
    // Broiler-Human:        PENDING
    internal static ulong OperationKey(VmObjectId operationId) =>
        unchecked((ulong)operationId.GetHashCode());

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=E6E74A
    // Broiler-Human:        PENDING
    internal static VmDiagnostics Invalid(
        VmDiagnostics baseline,
        VmStage stage,
        VmReason reason,
        VmObjectKind kind,
        VmAttemptedCall attempted) =>
        baseline
            .WithOutcome(stage, VmOutcome.InvalidState, reason, VmInitiator.Caller)
            .WithObject(kind, 0, attempted);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=77C163
    // Broiler-Human:        PENDING
    private bool TryBindCapabilities(out VmReason failure, out VmCapabilityId capability)
    {
        failure = VmReason.None;
        capability = default;

        var registrations = options.Capabilities.IsDefault
            ? System.Collections.Immutable.ImmutableArray<VmCapabilityRegistration>.Empty
            : options.Capabilities;

        var providers = 0;

        foreach (var registration in registrations)
        {
            if (registration.Kind is VmCapabilityKind.ArtifactProvider)
            {
                providers++;
            }
        }

        // At most one artifact provider per runtime. Two would make "which provider answered" a
        // question the charging and audit rules have no way to answer.
        if (providers > 1)
        {
            failure = VmReason.DuplicateArtifactProvider;
            return false;
        }

        foreach (var descriptor in catalog.Descriptors)
        {
            var profileState = GetProfileState(descriptor);

            if (!profileState.TryBind(registrations, out failure, out capability))
            {
                return false;
            }
        }

        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=77D442
    // Broiler-Human:        PENDING
    private static bool TryResolveGuestLoadBounds(
        VmCatalog catalog,
        VmRuntimeCreationOptions options,
        out VmGuestLoadBounds bounds,
        out VmReason failure)
    {
        failure = VmReason.None;
        bounds = VmGuestLoadBounds.None;

        var declaring = 0;
        var profileMaxima = VmGuestLoadBounds.None;

        foreach (var descriptor in catalog.Descriptors)
        {
            if (descriptor.GuestInitiatedLoads.Kind is not VmDeclaration.Declared)
            {
                continue;
            }

            declaring++;
            profileMaxima = declaring == 1
                ? descriptor.GuestInitiatedLoads.ProfileHardMaxima
                : Tighten(profileMaxima, descriptor.GuestInitiatedLoads.ProfileHardMaxima);
        }

        var registersProvider = false;

        if (!options.Capabilities.IsDefault)
        {
            foreach (var registration in options.Capabilities)
            {
                if (registration.Kind is VmCapabilityKind.ArtifactProvider)
                {
                    registersProvider = true;
                }
            }
        }

        if (declaring == 0)
        {
            return true;
        }

        if (options.GuestLoadBounds.AdoptsProfileMaxima)
        {
            bounds = profileMaxima;
            return true;
        }

        var stated = options.GuestLoadBounds.Bounds;

        if (!stated.IsFinite || !stated.IsPositive)
        {
            failure = VmReason.GuestLoadBoundsNotConfigured;
            return false;
        }

        // A composition may tighten a profile's declared maxima and may never loosen them: the
        // profile's number is a hard maximum, not a suggestion.
        if (stated.NestedLoadDepth > profileMaxima.NestedLoadDepth ||
            stated.NestedLoadFanOut > profileMaxima.NestedLoadFanOut ||
            stated.NestedLoadBytes > profileMaxima.NestedLoadBytes ||
            stated.VerifierWork > profileMaxima.VerifierWork)
        {
            failure = VmReason.GuestLoadBoundExceedsProfileMaximum;
            return false;
        }

        bounds = stated;
        _ = registersProvider;
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=71C18F
    // Broiler-Human:        PENDING
    private static VmGuestLoadBounds Tighten(VmGuestLoadBounds left, VmGuestLoadBounds right) =>
        new(
            System.Math.Min(left.NestedLoadDepth, right.NestedLoadDepth),
            System.Math.Min(left.NestedLoadFanOut, right.NestedLoadFanOut),
            System.Math.Min(left.NestedLoadBytes, right.NestedLoadBytes),
            System.Math.Min(left.VerifierWork, right.VerifierWork));

    /// <summary>
    /// Compiles a verified bytecode artifact into a machine code artifact using the supplied native compiler.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=553232
    // Broiler-Human:        PENDING
    public VmNativeCompilationResult CompileToMachineCode(
        IVmNativeCompiler compiler,
        in VmArtifactDescriptor inputDescriptor,
        System.ReadOnlyMemory<byte> inputBytecode,
        string targetArchitecture)
    {
        if (compiler is null)
        {
            throw new System.ArgumentNullException(nameof(compiler));
        }

        if (!compiler.CanCompile(inputDescriptor.FeatureManifestId))
        {
            return VmNativeCompilationResult.Failure(
                $"The native compiler cannot compile manifest '{inputDescriptor.FeatureManifestId}'.");
        }

        if (!compiler.TryCompile(
            in inputDescriptor,
            inputBytecode,
            targetArchitecture,
            out var outputDescriptor,
            out var outputMachineCode,
            out var refusal))
        {
            return VmNativeCompilationResult.Failure(refusal);
        }

        return VmNativeCompilationResult.Success(in outputDescriptor, outputMachineCode);
    }
}
