// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   16
// Annotated:        16/16
// Exempt:           6
// Human-reviewed:   0/16
// IP risk:          Low
// Security risk:    Medium
// Criteria:         2/0
// Resource impact:  1/10 max
// Unverified:       16
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Abstractions;

namespace Broiler.VM;

/// <summary>
/// One level of the meter chain: the ceilings declared at one scope and what has been consumed
/// against them.
/// </summary>
/// <remarks>
/// It holds no lock of its own. Charging has to be atomic across several levels at once - the
/// tie-break rule requires knowing whether an outer level would also have refused - so the lock
/// lives on the chain that owns the levels, and the levels themselves are plain state.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=67B55C
// Broiler-Human:        PENDING
internal sealed class VmBudgetLevel
{
    private readonly ulong[] ceilings;
    private readonly ulong[] consumed = new ulong[VmBudgetDimensions.Count];
    private readonly uint replenishing;

    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Medium; Resources=1; Fingerprint=99B147
    // Broiler-Falsified-If: a level at another scope carries a table, so two tables describe one runtime's fuel
    // Broiler-Human:        PENDING
    internal VmBudgetLevel(VmBudgetScope scope, ulong[] ceilings, uint replenishing = 0)
    {
        Scope = scope;
        this.ceilings = ceilings;
        this.replenishing = replenishing;

        // The table describes one runtime, and a runtime has exactly one runtime-scope level. It
        // hangs here rather than on the runtime because it is the meters that reach it, and a meter
        // holds its levels rather than the object that owns them.
        FuelPreAdmissions = scope is VmBudgetScope.Runtime ? new VmFuelPreAdmissions() : null;
    }

    internal VmBudgetScope Scope { get; }

    /// <summary>
    /// The allowances every operation is given afresh, one bit a dimension: fixed for a runtime when
    /// it is created, and for an instance when it is instantiated, from its runtime's.
    /// </summary>
    internal uint Replenishing => replenishing;

    /// <summary>
    /// On a runtime-scope level, the fuel blocks outstanding against that runtime. Null at every
    /// other scope.
    /// </summary>
    internal VmFuelPreAdmissions? FuelPreAdmissions { get; }

    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Low; Resources=0; Fingerprint=0F4B8C
    // Broiler-Human:        PENDING
    internal ulong Ceiling(VmBudgetDimension dimension) => ceilings[(int)dimension];

    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Low; Resources=0; Fingerprint=27DA38
    // Broiler-Human:        PENDING
    internal ulong Consumed(VmBudgetDimension dimension) => consumed[(int)dimension];

    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Medium; Resources=0; Fingerprint=E64385
    // Broiler-Human:        PENDING
    internal ulong Remaining(VmBudgetDimension dimension) =>
        RemainingOf(ceilings, consumed, replenishing, dimension);

    /// <summary>
    /// What is left of <paramref name="dimension"/> at a level, for the level and for a snapshot of
    /// one, so that a host is told what a charge would be told.
    /// </summary>
    /// <remarks>
    /// <b>A replenishing allowance is not drawn down here.</b> The counter an operation spends is the
    /// one at its own invocation level, which is built full for every operation and by nothing else;
    /// the levels above it say how much one operation may be given, which is what is left at them
    /// whatever has been spent. What has been spent is still counted, for a host to read.
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Medium; Resources=0; Fingerprint=5E734A
    // Broiler-Falsified-If: a pooled allowance reads as unspent, or what one operation spent of a replenishing one is refused to the next
    // Broiler-Human:        PENDING
    internal static ulong RemainingOf(
        ulong[] ceilings, ulong[] consumed, uint replenishing, VmBudgetDimension dimension)
    {
        var ceiling = ceilings[(int)dimension];

        if ((replenishing & Bit(dimension)) != 0)
        {
            return ceiling;
        }

        var used = consumed[(int)dimension];
        return used >= ceiling ? 0 : ceiling - used;
    }

    /// <summary>The bit <paramref name="dimension"/> has in a set of replenishing allowances.</summary>
    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Low; Resources=0; Fingerprint=6FE79D
    // Broiler-Human:        PENDING
    internal static uint Bit(VmBudgetDimension dimension) => 1U << (int)dimension;

    /// <summary>Whether <paramref name="amount"/> would fit. It does not commit anything.</summary>
    /// <remarks>
    /// Every amount of a replenishing allowance fits here, one larger than the whole of it included:
    /// the invocation's own level holds no more than this one gives and refuses it, and it is the
    /// invocation that has run out.
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Medium; Resources=0; Fingerprint=4EACE8
    // Broiler-Human:        PENDING
    internal bool Admits(VmBudgetDimension dimension, ulong amount) =>
        Replenishes(dimension) || amount <= Remaining(dimension);

    /// <summary>Whether nothing of <paramref name="dimension"/> is left here for any operation.</summary>
    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Medium; Resources=0; Fingerprint=F8AC46
    // Broiler-Human:        PENDING
    internal bool IsSpent(VmBudgetDimension dimension) =>
        !Replenishes(dimension) && Remaining(dimension) == 0;

    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Low; Resources=0; Fingerprint=0AEDC5
    // Broiler-Human:        PENDING
    private bool Replenishes(VmBudgetDimension dimension) => (replenishing & Bit(dimension)) != 0;

    /// <summary>Commits a charge that <see cref="Admits"/> has already cleared.</summary>
    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Medium; Resources=0; Fingerprint=DFD2E3
    // Broiler-Human:        PENDING
    internal void Commit(VmBudgetDimension dimension, ulong amount) =>
        consumed[(int)dimension] += amount;

    /// <summary>
    /// Gives back part of a live measure. Only a ceiling-class dimension releases: an allowance
    /// never refunds, and a released allowance would be a refund wearing another name.
    /// </summary>
    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Medium; Resources=0; Fingerprint=1C8C47
    // Broiler-Human:        PENDING
    internal void Release(VmBudgetDimension dimension, ulong amount)
    {
        if (VmBudgetDimensions.ClassOf(dimension) is not VmBudgetClass.Ceiling)
        {
            return;
        }

        var used = consumed[(int)dimension];
        consumed[(int)dimension] = amount >= used ? 0 : used - amount;
    }

    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Low; Resources=1; Fingerprint=01D5A7
    // Broiler-Human:        PENDING
    internal VmBudgetSnapshot Snapshot() =>
        new(Scope, (ulong[])consumed.Clone(), (ulong[])ceilings.Clone(), replenishing);

    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Low; Resources=1; Fingerprint=E0F700
    // Broiler-Human:        PENDING
    internal ulong[] CeilingsCopy() => (ulong[])ceilings.Clone();

    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Medium; Resources=1; Fingerprint=6BDF22
    // Broiler-Human:        PENDING
    internal VmLimitVector AsRemainingVector()
    {
        var remaining = new ulong[VmBudgetDimensions.Count];

        for (var index = 0; index < remaining.Length; index++)
        {
            remaining[index] = Remaining((VmBudgetDimension)index);
        }

        return VmLimitVector.TryCreate(remaining, out var vector) ? vector : default;
    }

    // Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=Medium; Resources=1; Fingerprint=AB5CDD
    // Broiler-Human:        PENDING
    internal VmLimitVector AsCeilingVector() =>
        VmLimitVector.TryCreate(ceilings, out var vector) ? vector : default;
}
