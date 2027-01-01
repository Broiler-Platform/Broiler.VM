using Broiler.VM.Abstractions;
using Broiler.VM.Fixtures;
using System.Collections.Immutable;

namespace Broiler.VM.Contract.Tests;

/// <summary>
/// ADR 0007's second allowance mode: <c>Replenishing</c>, a fresh allowance for every operation.
/// </summary>
/// <remarks>
/// A host that runs one program wants the pooled mode, which bounds the program whatever it is
/// invoked for. A host that keeps an instance alive and invokes it for as long as somebody is
/// looking at it - a page - wants each invocation bounded and the page not to end because it has
/// been open for a while. Every test here that shows what the second mode does shows beside it what
/// the first does with the same figures.
/// </remarks>
public sealed class ReplenishingAllowanceTests
{
    private const ulong Allowance = 1_000;

    [Theory]
    [InlineData(VmAllowanceMode.Pooled)]
    [InlineData(VmAllowanceMode.Replenishing)]
    public void Operations_Share_A_Pooled_Allowance_And_Each_Has_A_Replenishing_One(VmAllowanceMode mode)
    {
        // Four hundred units an operation, so the third is the one a pool of a thousand refuses.
        using var runtime = Runtime(VmBudgetDimension.Fuel, Allowance, mode);
        var artifact = FixtureComposition.Verify(runtime, FixtureArtifactWriter.Nops(398));
        using var instance = FixtureComposition.Instantiate(runtime, artifact);

        Assert.Equal(VmOutcome.Normal, FixtureComposition.Invoke(instance).Outcome);
        Assert.Equal(VmOutcome.Normal, FixtureComposition.Invoke(instance).Outcome);

        var third = FixtureComposition.Invoke(instance);

        if (mode is VmAllowanceMode.Pooled)
        {
            Exhausted(third, VmBudgetDimension.Fuel, VmBudgetScope.Runtime);
            return;
        }

        Assert.Equal(VmOutcome.Normal, third.Outcome);

        for (var round = 0; round < 8; round++)
        {
            Assert.Equal(VmOutcome.Normal, FixtureComposition.Invoke(instance).Outcome);
        }
    }

    [Fact]
    public void One_Operation_Spends_No_More_Than_The_Allowance_And_The_Next_Instance_Is_Untouched()
    {
        using var runtime = Runtime(VmBudgetDimension.Fuel, Allowance, VmAllowanceMode.Replenishing);

        // Exactly the allowance completes, and one unit more does not.
        using var exact = FixtureComposition.Instantiate(
            runtime, FixtureComposition.Verify(runtime, FixtureArtifactWriter.Nops((int)Allowance - 2)));
        using var over = FixtureComposition.Instantiate(
            runtime, FixtureComposition.Verify(runtime, FixtureArtifactWriter.Nops((int)Allowance - 1)));

        Assert.Equal(VmOutcome.Normal, FixtureComposition.Invoke(exact).Outcome);

        // It is the invocation that ran out. The runtime has not: a retry on another instance
        // succeeds, which is what naming the runtime would have denied.
        Exhausted(FixtureComposition.Invoke(over), VmBudgetDimension.Fuel, VmBudgetScope.Invocation);
        Assert.Equal(VmOutcome.Normal, FixtureComposition.Invoke(exact).Outcome);
    }

    [Theory]
    [InlineData(VmAllowanceMode.Pooled, VmBudgetScope.Runtime)]
    [InlineData(VmAllowanceMode.Replenishing, VmBudgetScope.Invocation)]
    public void One_Charge_Larger_Than_The_Allowance_Names_The_Scope_That_Has_Run_Out(
        VmAllowanceMode mode, VmBudgetScope scope)
    {
        // Two hundred numbers of eight bytes, in one charge that no level has room for.
        using var runtime = Runtime(VmBudgetDimension.AllocatedBytes, Allowance, mode);
        using var instance = FixtureComposition.Instantiate(
            runtime, FixtureComposition.Verify(runtime, FixtureArtifactWriter.Allocate(200)));

        Exhausted(FixtureComposition.Invoke(instance), VmBudgetDimension.AllocatedBytes, scope);
    }

    [Fact]
    public void A_Resumed_Operation_Goes_On_With_What_It_Had_Left()
    {
        // A resumption is the same operation, so it is not handed a second allowance: a guest that
        // parks between two halves would otherwise have as many as it liked.
        using var runtime = Runtime(VmBudgetDimension.Fuel, Allowance, VmAllowanceMode.Replenishing);
        var parked = FixtureComposition.Instantiate(
            runtime, FixtureComposition.Verify(runtime, FixtureArtifactWriter.NopsAroundYield(599, 500)));
        var other = FixtureComposition.Instantiate(
            runtime, FixtureComposition.Verify(runtime, FixtureArtifactWriter.Nops(898)));

        using (parked)
        using (other)
        {
            var suspended = FixtureComposition.Invoke(parked);
            Assert.True(suspended.TryGetSuspension(out var suspension), $"{suspended.Outcome}/{suspended.Reason}");

            // Another operation runs while it is parked, on an allowance of its own.
            Assert.Equal(VmOutcome.Normal, FixtureComposition.Invoke(other).Outcome);

            var resumed = runtime.Resume(suspension);

            Assert.Equal(VmOutcome.ResourceExhaustion, resumed.Outcome);
            Assert.Equal(VmBudgetDimension.Fuel, resumed.Diagnostics.ExhaustedDimension);
            Assert.Equal(VmBudgetScope.Invocation, resumed.Diagnostics.ExhaustedScope);
        }
    }

    [Fact]
    public async Task Operations_Running_At_Once_Each_Have_The_Whole_Allowance()
    {
        // Long enough that each is admitted fuel in blocks, and three of them together spend well
        // over what one may: a block held back from a neighbour must not become a refusal.
        const ulong Large = 40_000;

        using var runtime = Runtime(VmBudgetDimension.Fuel, Large, VmAllowanceMode.Replenishing);
        var artifact = FixtureComposition.Verify(runtime, FixtureArtifactWriter.Nops((int)Large - 2));
        var instances = Enumerable.Range(0, 3).Select(_ => FixtureComposition.Instantiate(runtime, artifact)).ToArray();

        var results = await Task.WhenAll(instances.Select(static instance => FixtureComposition.OnOwnThread(() =>
        {
            var outcomes = new VmOutcome[4];

            for (var round = 0; round < outcomes.Length; round++)
            {
                outcomes[round] = FixtureComposition.Invoke(instance).Outcome;
            }

            return outcomes;
        })));

        Assert.All(results.SelectMany(static outcomes => outcomes), static outcome => Assert.Equal(VmOutcome.Normal, outcome));

        foreach (var instance in instances)
        {
            instance.Dispose();
        }
    }

    [Theory]
    [InlineData(VmAllowanceMode.Pooled)]
    [InlineData(VmAllowanceMode.Replenishing)]
    public void An_Instance_Override_Is_Each_Operations_On_That_Instance(VmAllowanceMode mode)
    {
        // The instance inherits the mode with the dimension: what its override tightens is the
        // pool its operations share, or the allowance each of them is given.
        using var runtime = Runtime(VmBudgetDimension.Fuel, Allowance * 100, mode);
        var artifact = FixtureComposition.Verify(runtime, FixtureArtifactWriter.Nops(398));
        var created = runtime.Instantiate(
            artifact, VmLimitOverrides.Of(VmBudgetDimension.Fuel, 500), CancellationToken.None);

        Assert.True(created.TryGetInstance(out var instance));

        using (instance)
        {
            Assert.Equal(VmOutcome.Normal, FixtureComposition.Invoke(instance).Outcome);

            var second = FixtureComposition.Invoke(instance);

            if (mode is VmAllowanceMode.Pooled)
            {
                Exhausted(second, VmBudgetDimension.Fuel, VmBudgetScope.Instance);
            }
            else
            {
                Assert.Equal(VmOutcome.Normal, second.Outcome);
            }
        }
    }

    [Fact]
    public void A_Parent_Is_Charged_For_Every_Operation_And_Ends_Them()
    {
        // The mode is the runtime's. What several runtimes may spend together stays a pool, and it is
        // where a host that replenishes puts the total it still wants.
        using var parent = Parent(VmBudgetDimension.Fuel, Allowance);
        using var runtime = Runtime(VmBudgetDimension.Fuel, Allowance, VmAllowanceMode.Replenishing, parent);
        var artifact = FixtureComposition.Verify(runtime, FixtureArtifactWriter.Nops(398));
        using var instance = FixtureComposition.Instantiate(runtime, artifact);

        Assert.Equal(VmOutcome.Normal, FixtureComposition.Invoke(instance).Outcome);
        Assert.Equal(VmOutcome.Normal, FixtureComposition.Invoke(instance).Outcome);
        Assert.Equal(800UL, parent.GetSnapshot().Consumed(VmBudgetDimension.Fuel));

        Exhausted(FixtureComposition.Invoke(instance), VmBudgetDimension.Fuel, VmBudgetScope.Aggregate);
    }

    [Fact]
    public void A_Parent_Does_Not_Replenish()
    {
        // A parent that began again with every operation would bound nothing, so asking for one is
        // refused rather than read as a pool.
        var refused = Assert.Throws<ArgumentException>(
            () => VmAggregateBudget.Create(ParentCeilings(VmBudgetDimension.Fuel, Allowance, VmAllowanceMode.Replenishing)));

        Assert.Contains("Fuel", refused.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(VmAllowanceMode.Pooled)]
    [InlineData(VmAllowanceMode.Replenishing)]
    public void A_Verification_Is_An_Operation_Like_Any_Other(VmAllowanceMode mode)
    {
        // Two and a half verifications' worth of work.
        var payload = FixtureArtifactWriter.Nops(100);
        ulong one;

        using (var measured = FixtureComposition.Runtime(FixtureComposition.AlphaCatalog()))
        {
            _ = FixtureComposition.Verify(measured, payload);
            one = measured.GetBudgetSnapshot().Consumed(VmBudgetDimension.VerifierWork);
        }

        Assert.True(one > 1, "the fixture's verifier charges no work, so this proves nothing");

        using var runtime = Runtime(VmBudgetDimension.VerifierWork, one * 5 / 2, mode);
        var descriptor = FixtureComposition.Descriptor();

        _ = FixtureComposition.Verify(runtime, payload);
        _ = FixtureComposition.Verify(runtime, payload);

        var third = runtime.Verify(in descriptor, payload, CancellationToken.None);

        if (mode is VmAllowanceMode.Pooled)
        {
            Assert.Equal(VmOutcome.ResourceExhaustion, third.Outcome);
            Assert.Equal(VmBudgetDimension.VerifierWork, third.Diagnostics.ExhaustedDimension);
            Assert.Equal(VmBudgetScope.Runtime, third.Diagnostics.ExhaustedScope);
            return;
        }

        Assert.Equal(VmOutcome.Normal, third.Outcome);
    }

    [Theory]
    [InlineData(VmAllowanceMode.Pooled)]
    [InlineData(VmAllowanceMode.Replenishing)]
    public void Host_Calls_Are_Counted_For_The_Operation_That_Makes_Them(VmAllowanceMode mode)
    {
        using var runtime = Runtime(VmBudgetDimension.HostCalls, 2, mode);
        var artifact = FixtureComposition.Verify(runtime, FixtureArtifactWriter.HostCall(21, 0));
        using var instance = FixtureComposition.Instantiate(runtime, artifact);

        Assert.Equal(VmOutcome.Normal, FixtureComposition.Invoke(instance).Outcome);
        Assert.Equal(VmOutcome.Normal, FixtureComposition.Invoke(instance).Outcome);

        var third = FixtureComposition.Invoke(instance);

        if (mode is VmAllowanceMode.Pooled)
        {
            Exhausted(third, VmBudgetDimension.HostCalls, VmBudgetScope.Runtime);
            return;
        }

        Assert.Equal(VmOutcome.Normal, third.Outcome);
    }

    [Theory]
    [InlineData(VmAllowanceMode.Pooled)]
    [InlineData(VmAllowanceMode.Replenishing)]
    public void Time_Is_Attributed_To_The_Operation_That_Took_It(VmAllowanceMode mode)
    {
        // Wall clock is looked for at a poll rather than refused at a charge, so it is a path of its
        // own. Six calls that wait 300 ms spend a second and a half between them at the least, and each
        // of them has nine tenths of a second to spare on a machine that is slow to come back to it.
        using var runtime = Runtime(
            VmBudgetDimension.WallClock,
            1_200,
            mode,
            capabilities: FixtureComposition.CapabilitiesWithDouble(static (ReadOnlySpan<long> arguments, out long result) =>
            {
                Thread.Sleep(300);
                result = arguments[0] * 2;
                return VmHostCallOutcome.Completed;
            }));
        var artifact = FixtureComposition.Verify(runtime, FixtureArtifactWriter.NopsAroundHostCall(0, 0, 2_000));
        using var instance = FixtureComposition.Instantiate(runtime, artifact);

        var last = FixtureComposition.Invoke(instance);

        for (var round = 1; round < 6 && last.Outcome is VmOutcome.Normal; round++)
        {
            last = FixtureComposition.Invoke(instance);
        }

        if (mode is VmAllowanceMode.Pooled)
        {
            // Which of them it is depends on the machine. That it is one of them does not.
            Exhausted(last, VmBudgetDimension.WallClock, VmBudgetScope.Runtime);
            return;
        }

        Assert.Equal(VmOutcome.Normal, last.Outcome);
    }

    [Fact]
    public void The_Snapshot_Counts_Everything_Spent_And_Says_What_The_Next_Operation_Gets()
    {
        using var runtime = Runtime(VmBudgetDimension.Fuel, Allowance, VmAllowanceMode.Replenishing);
        var artifact = FixtureComposition.Verify(runtime, FixtureArtifactWriter.Nops(398));
        using var instance = FixtureComposition.Instantiate(runtime, artifact);

        for (ulong round = 1; round <= 5; round++)
        {
            Assert.Equal(VmOutcome.Normal, FixtureComposition.Invoke(instance).Outcome);

            var snapshot = runtime.GetBudgetSnapshot();

            Assert.Equal(round * 400, snapshot.Consumed(VmBudgetDimension.Fuel));
            Assert.Equal(Allowance, snapshot.EffectiveCeiling(VmBudgetDimension.Fuel));
            Assert.Equal(Allowance, snapshot.Remaining(VmBudgetDimension.Fuel));
        }

        // The dimensions nobody asked to replenish are drawn down as they were.
        var pooled = runtime.GetBudgetSnapshot();
        Assert.Equal(
            pooled.EffectiveCeiling(VmBudgetDimension.VerifierWork) - pooled.Consumed(VmBudgetDimension.VerifierWork),
            pooled.Remaining(VmBudgetDimension.VerifierWork));
        Assert.True(pooled.Consumed(VmBudgetDimension.VerifierWork) > 0);
    }

    [Fact]
    public void A_Ceiling_Is_Held_Against_What_Is_Live_Whatever_Its_Entry_Says()
    {
        // A ceiling is not consumed, so there is nothing about it to replenish. What two instances
        // hold at once is still held against one figure.
        const ulong Held = 600;

        var outcomes = new List<VmOutcome>();

        foreach (var mode in new[] { VmAllowanceMode.Pooled, VmAllowanceMode.Replenishing })
        {
            using var runtime = Runtime(VmBudgetDimension.LiveBytes, 1_000, mode);
            var artifact = FixtureComposition.Verify(
                runtime,
                FixtureArtifactWriter.Write(
                    [(long)Held],
                    [FixtureFormat.OpRetain, 0, FixtureFormat.OpNop, FixtureFormat.OpPushConst, 0, FixtureFormat.OpReturn]));
            using var first = FixtureComposition.Instantiate(runtime, artifact);
            using var second = FixtureComposition.Instantiate(runtime, artifact);

            outcomes.Add(FixtureComposition.Invoke(first).Outcome);
            outcomes.Add(FixtureComposition.Invoke(second).Outcome);
        }

        Assert.Equal(
            [VmOutcome.Normal, VmOutcome.ResourceExhaustion, VmOutcome.Normal, VmOutcome.ResourceExhaustion], outcomes);
    }

    private static void Exhausted(VmInvocationResult result, VmBudgetDimension dimension, VmBudgetScope scope)
    {
        Assert.Equal(VmOutcome.ResourceExhaustion, result.Outcome);
        Assert.Equal(VmReason.AllowanceExhausted, result.Reason);
        Assert.Equal(dimension, result.Diagnostics.ExhaustedDimension);
        Assert.Equal(scope, result.Diagnostics.ExhaustedScope);
    }

    private static VmRuntime Runtime(
        VmBudgetDimension dimension,
        ulong value,
        VmAllowanceMode mode,
        VmAggregateBudget? parent = null,
        ImmutableArray<VmCapabilityRegistration>? capabilities = null)
    {
        var builder = ImmutableArray.CreateBuilder<VmCeilingSpec>();

        foreach (var spec in FixtureComposition.AdoptedCeilings())
        {
            builder.Add(spec.Dimension == dimension ? VmCeilingSpec.Value(dimension, value, mode) : spec);
        }

        return FixtureComposition.Runtime(
            FixtureComposition.AlphaCatalog(),
            FixtureComposition.Options(builder.ToImmutable(), parent: parent, capabilities: capabilities));
    }

    private static VmAggregateBudget Parent(VmBudgetDimension dimension, ulong value) =>
        VmAggregateBudget.Create(ParentCeilings(dimension, value, VmAllowanceMode.Pooled));

    private static ImmutableArray<VmCeilingSpec> ParentCeilings(VmBudgetDimension dimension, ulong value, VmAllowanceMode mode)
    {
        var builder = ImmutableArray.CreateBuilder<VmCeilingSpec>();

        foreach (var current in VmBudgetDimensions.All)
        {
            if (VmBudgetDimensions.CarriesAggregateScope(current))
            {
                builder.Add(current == dimension
                    ? VmCeilingSpec.Value(current, value, mode)
                    : VmCeilingSpec.Value(current, 1_000_000_000));
            }
        }

        return builder.ToImmutable();
    }
}
