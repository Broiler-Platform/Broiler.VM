using Broiler.VM.Abstractions;
using Broiler.VM.Fixtures;
using System.Collections.Immutable;

namespace Broiler.VM.Contract.Tests;

/// <summary>
/// The composition helpers the behavioural suite builds runtimes with.
/// </summary>
/// <remarks>
/// <para>
/// Binding capabilities is the composition root's job, not the profile's - a profile package never
/// references <c>Broiler.VM.Runtime</c> and so cannot construct a registration. That split lives
/// here, in the only place that references both.
/// </para>
/// <para>
/// Every ceiling is stated explicitly. There is no "default options" helper that omits one, because
/// omission is precisely what runtime creation refuses, and a test helper that quietly supplied a
/// missing dimension would hide the rule it exists to exercise.
/// </para>
/// </remarks>
internal static class FixtureComposition
{
    internal static VmCatalog Catalog(params VmProfileDescriptor[] descriptors)
    {
        var builder = VmCatalog.CreateBuilder();

        foreach (var descriptor in descriptors)
        {
            builder.Add(descriptor);
        }

        return builder.Build();
    }

    internal static VmCatalog AlphaCatalog(FixtureVmProfileVariant variant = FixtureVmProfileVariant.Conforming) =>
        Catalog(FixtureVmProfile.DescriptorFor(variant));

    /// <summary>Every dimension adopted from the profile's declared defaults.</summary>
    internal static ImmutableArray<VmCeilingSpec> AdoptedCeilings()
    {
        var builder = ImmutableArray.CreateBuilder<VmCeilingSpec>();

        foreach (var dimension in VmBudgetDimensions.All)
        {
            builder.Add(dimension is VmBudgetDimension.LiveRuntimes
                ? VmCeilingSpec.AdoptParentRemaining(dimension)
                : VmCeilingSpec.AdoptProfileDefault(dimension));
        }

        return builder.ToImmutable();
    }

    /// <summary>Adopted ceilings with one dimension overridden to a stated value.</summary>
    internal static ImmutableArray<VmCeilingSpec> CeilingsWith(VmBudgetDimension dimension, ulong value)
    {
        var builder = ImmutableArray.CreateBuilder<VmCeilingSpec>();

        foreach (var current in VmBudgetDimensions.All)
        {
            if (current == dimension)
            {
                builder.Add(VmCeilingSpec.Value(current, value));
                continue;
            }

            builder.Add(current is VmBudgetDimension.LiveRuntimes
                ? VmCeilingSpec.AdoptParentRemaining(current)
                : VmCeilingSpec.AdoptProfileDefault(current));
        }

        return builder.ToImmutable();
    }

    internal static ImmutableArray<VmCapabilityRegistration> ValueCapabilities()
    {
        var builder = ImmutableArray.CreateBuilder<VmCapabilityRegistration>();

        builder.Add(VmCapabilityRegistration.Value(
            FixtureHostCapabilities.Double, FixtureHostCapabilities.DoubleHandler));
        builder.Add(VmCapabilityRegistration.Value(
            FixtureHostCapabilities.Throwing, FixtureHostCapabilities.ThrowingHandler));
        builder.Add(VmCapabilityRegistration.Value(
            FixtureHostCapabilities.Refusing, FixtureHostCapabilities.RefusingHandler));

        return builder.ToImmutable();
    }

    /// <summary>
    /// The ordinary capability set with the doubling handler replaced by one of the test's own.
    /// </summary>
    /// <remarks>
    /// The three imports the fixture declares are positional: binding zero is the doubling
    /// capability, and a test that wants to observe what happens inside a host call replaces that
    /// one rather than adding a fourth, so the artifact writer's binding index still means what it
    /// says.
    /// </remarks>
    internal static ImmutableArray<VmCapabilityRegistration> CapabilitiesWithDouble(
        VmHostCapabilityHandler handler)
    {
        var builder = ImmutableArray.CreateBuilder<VmCapabilityRegistration>();

        builder.Add(VmCapabilityRegistration.Value(FixtureHostCapabilities.Double, handler));
        builder.Add(VmCapabilityRegistration.Value(
            FixtureHostCapabilities.Throwing, FixtureHostCapabilities.ThrowingHandler));
        builder.Add(VmCapabilityRegistration.Value(
            FixtureHostCapabilities.Refusing, FixtureHostCapabilities.RefusingHandler));

        return builder.ToImmutable();
    }

    /// <summary>
    /// The ordinary capability set plus a registration for the re-entrant import.
    /// </summary>
    /// <remarks>
    /// The re-entrant import is optional, so this is the only capability set that binds it and
    /// every other test still exercises the unbound branch.
    /// </remarks>
    internal static ImmutableArray<VmCapabilityRegistration> CapabilitiesWithReentrant(
        VmHostCapabilityHandler handler)
    {
        var builder = ValueCapabilities().ToBuilder();

        builder.Add(VmCapabilityRegistration.Value(FixtureHostCapabilities.Reentrant, handler));

        return builder.ToImmutable();
    }

    /// <summary>The ordinary capability set, with the doubling handler held by a gate.</summary>
    internal static ImmutableArray<VmCapabilityRegistration> GatedCapabilities(FixtureExecutionGate gate) =>
        CapabilitiesWithDouble((ReadOnlySpan<long> arguments, out long result) =>
        {
            gate.Reached(FixtureGatePoint.Capability);
            result = arguments.Length > 0 ? arguments[0] * 2 : 0;
            return VmHostCallOutcome.Completed;
        });

    internal static ImmutableArray<VmCapabilityRegistration> WithProvider(IVmArtifactProvider provider)
    {
        var builder = ValueCapabilities().ToBuilder();

        builder.Add(VmCapabilityRegistration.ArtifactProvider(
            FixtureHostCapabilities.Provider, provider));

        return builder.ToImmutable();
    }

    internal static VmRuntimeCreationOptions Options(
        ImmutableArray<VmCeilingSpec>? ceilings = null,
        VmAggregateBudget? parent = null,
        VmExternalSuspensionMode externalSuspension = VmExternalSuspensionMode.Disabled,
        ImmutableArray<VmCapabilityRegistration>? capabilities = null,
        int maxLiveSuspendedOperations = 4,
        TimeSpan? maxSuspendedResidency = null,
        VmGuestLoadBoundsSpec? guestLoadBounds = null,
        TimeSpan? disposeDrainBudget = null) =>
        new(
            aggregateBudget: parent,
            ceilings: ceilings ?? AdoptedCeilings(),
            maxSuspendedResidency: maxSuspendedResidency ?? TimeSpan.FromMinutes(1),
            maxLiveSuspendedOperations: maxLiveSuspendedOperations,
            guestLoadBounds: guestLoadBounds ?? VmGuestLoadBoundsSpec.AdoptProfileMaxima,
            externalSuspension: externalSuspension,
            capabilities: capabilities ?? ValueCapabilities(),
            disposeDrainBudget: disposeDrainBudget);

    internal static VmRuntime Runtime(VmCatalog catalog, VmRuntimeCreationOptions? options = null)
    {
        var created = VmRuntime.Create(catalog, options ?? Options());

        Assert.True(created.IsSuccess, $"runtime creation failed: {created.Outcome}/{created.Reason}");
        Assert.True(created.TryGetRuntime(out var runtime));

        return runtime;
    }

    internal static VmArtifactDescriptor Descriptor(
        VmProfileId? profileId = null,
        VmFeatureManifestId? manifest = null,
        uint formatVersion = FixtureFormat.FormatVersion) =>
        new(
            profileId ?? FixtureVmProfile.Id,
            formatVersion,
            manifest ?? FixtureVmProfile.Manifest,
            default,
            VmCallerIdentity.FromCanonicalIdentity("test://artifact"));

    internal static VmVerifiedArtifact Verify(VmRuntime runtime, byte[] payload, VmArtifactDescriptor? descriptor = null)
    {
        var used = descriptor ?? Descriptor();
        var result = runtime.Verify(in used, payload, CancellationToken.None);

        Assert.True(result.IsSuccess, $"verification failed: {result.Outcome}/{result.Reason}");
        Assert.True(result.TryGetArtifact(out var artifact));

        return artifact;
    }

    internal static VmInstance Instantiate(VmRuntime runtime, VmVerifiedArtifact artifact)
    {
        var result = runtime.Instantiate(artifact, CancellationToken.None);

        Assert.True(result.IsSuccess, $"instantiation failed: {result.Outcome}/{result.Reason}");
        Assert.True(result.TryGetInstance(out var instance));

        return instance;
    }

    internal static VmInvocationResult Invoke(VmInstance instance, string entryPoint = "main")
    {
        var request = new VmInvocationRequest(new VmUtf8Text(System.Text.Encoding.UTF8.GetBytes(entryPoint)));
        return instance.Invoke(in request, CancellationToken.None);
    }

    internal static VmInvocationResult Invoke(
        VmInstance instance,
        out VmOperationControlHandle handle,
        string entryPoint = "main")
    {
        var request = new VmInvocationRequest(new VmUtf8Text(System.Text.Encoding.UTF8.GetBytes(entryPoint)));
        return instance.Invoke(in request, CancellationToken.None, out handle);
    }

    /// <summary>
    /// Starts <paramref name="step"/> on a thread of its own rather than on the thread pool, and
    /// returns its task.
    /// </summary>
    /// <remarks>
    /// <para>
    /// For a step a test means to hold at a <see cref="FixtureExecutionGate"/> while it arranges a
    /// race. <c>Task.Run</c> only queues the step, and on a runner whose pool is busy - other test
    /// classes in parallel, each holding pool threads on gates and blocking waits - a queued step
    /// can wait for the pool to inject a worker for longer than the test's patience. The test then
    /// fails on "never entered", which is a fact about the runner's load rather than about the
    /// runtime. A thread of its own starts at once, and holding it at the gate takes nothing from the
    /// pool the rest of the suite runs on.
    /// </para>
    /// <para>
    /// Nothing else changes: the step still runs concurrently with the test thread, the gate still
    /// holds it, and its result and any exception still come back through the task.
    /// <see cref="TaskCreationOptions.LongRunning"/> on the default scheduler is what gives the step a
    /// dedicated thread; <see cref="TaskCreationOptions.DenyChildAttach"/> is what <c>Task.Run</c>
    /// adds, so the task behaves as the one it replaces.
    /// </para>
    /// </remarks>
    internal static Task<T> OnOwnThread<T>(Func<T> step) =>
        Task.Factory.StartNew(
            step,
            CancellationToken.None,
            TaskCreationOptions.LongRunning | TaskCreationOptions.DenyChildAttach,
            TaskScheduler.Default);
}
