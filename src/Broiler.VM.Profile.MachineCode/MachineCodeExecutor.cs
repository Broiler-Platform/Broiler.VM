// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   13
// Annotated:        13/13
// Exempt:           9
// Human-reviewed:   0/13
// IP risk:          Low
// Security risk:    Critical
// Criteria:         9/9
// Resource impact:  4/10 max
// Unverified:       13
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Broiler.VM.Abstractions;

namespace Broiler.VM.Profile.MachineCode;

/// <summary>One instance: an armed mapping and the pinned slabs its code reads and writes.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=1C3E1C
// Broiler-Falsified-If: a slab is moved, or is shorter than the largest displacement a scan admits past its declared slots
// Broiler-Human:        PENDING
internal sealed class MachineCodeInstance : IVmInstanceState, IDisposable
{
    /// <summary>The operand slots emitted prologues may take, which is what bounds a recursion.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=9EE135
    // Broiler-Falsified-If: a unit is entered when fewer operand slots remain than its region needs
    // Broiler-Human:        PENDING
    internal const int OperandSlots = 1 << 16;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CFDF50
    // Broiler-Human:        PENDING
    public MachineCodeProgram Program { get; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=5E70EB
    // Broiler-Human:        PENDING
    public VmNativePage Page { get; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9FE5BB
    // Broiler-Human:        PENDING
    public double[] Operands { get; }

    /// <summary>The bindings, indexed as emitted code indexes them: by the constant naming each.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4DC126
    // Broiler-Human:        PENDING
    public double[] Bindings { get; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=98F905
    // Broiler-Human:        PENDING
    public double[] Constants { get; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=5779D1
    // Broiler-Human:        PENDING
    public long[] Fuel { get; } = GC.AllocateArray<long>(1, pinned: true);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C7D6C2
    // Broiler-Human:        PENDING
    public ulong RetainedBytes =>
        ((ulong)(Operands.Length + Bindings.Length + Constants.Length) * sizeof(double)) + Page.Length;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=389961
    // Broiler-Falsified-If: a binding slot emitted code tests for initialisation starts out holding another pattern
    // Broiler-Human:        PENDING
    public MachineCodeInstance(MachineCodeProgram program, VmNativePage page)
    {
        Program = program;
        Page = page;
        Operands = Slab(OperandSlots);
        Bindings = Slab(program.Constants.Length);
        Constants = Slab(program.Constants.Length);
        Array.Fill(Bindings, BitConverter.Int64BitsToDouble(program.Limits.UninitialisedBits));
        program.Constants.CopyTo(Constants, 0);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=464190
    // Broiler-Falsified-If: a displacement the composed scan admits reaches past the end of the array this returns
    // Broiler-Human:        PENDING
    private static double[] Slab(int slots) =>
        GC.AllocateArray<double>(slots + MachineCodeFormat.CeilingDisplacementSlots + 1, pinned: true);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5D9DD4
    // Broiler-Human:        PENDING
    public void Dispose() => Page.Dispose();
}

/// <summary>Maps, arms and calls the code of one verified artifact.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=918783
// Broiler-Falsified-If: code emitted for an architecture or convention this process is not is called
// Broiler-Human:        PENDING
public sealed unsafe class MachineCodeExecutor : IVmProfileExecutor
{
    /// <summary>The fuel one call may spend before it must return.</summary>
    /// <remarks>
    /// Emitted code decrements a counter and the meter is charged afterwards for what it says was
    /// spent, so this bounds how far one call can run past a host's allowance.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6042B2
    // Broiler-Falsified-If: one call spends more than this without returning
    // Broiler-Human:        PENDING
    private const long FuelPerInvocation = 1L << 32;

    public VmProfileId ProfileId { get; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=DBD8E9
    // Broiler-Human:        PENDING
    private readonly IVmExecutionEnvironment environment;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7152BB
    // Broiler-Human:        PENDING
    public MachineCodeExecutor(VmProfileId profileId, IVmExecutionEnvironment environment)
    {
        ProfileId = profileId;
        this.environment = environment;
    }

    /// <summary>The architecture and convention this process can call into.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=5C87D8
    // Broiler-Falsified-If: it names an architecture or convention this process cannot call
    // Broiler-Human:        PENDING
    private static VmNativeArchitecture HostArchitecture =>
        RuntimeInformation.ProcessArchitecture != Architecture.X64 ? VmNativeArchitecture.None
        : OperatingSystem.IsWindows() ? VmNativeArchitecture.X64Windows
        : VmNativeArchitecture.X64SystemV;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=5E4671
    // Broiler-Falsified-If: an instance is published over a mapping that is not armed, or for another architecture
    // Broiler-Human:        PENDING
    public VmExecutionStep Instantiate(VmVerifiedArtifact artifact, CancellationToken cancellationToken)
    {
        if (!artifact.TryGetState(out var state) || state is not MachineCodeProgram program)
        {
            return VmExecutionStep.ContractViolation(VmReason.ForeignHandle);
        }

        if (program.Architecture != HostArchitecture)
        {
            return VmExecutionStep.ContractViolation(VmReason.UnsatisfiedHostAssumption);
        }

        var slabs = 3ul * (MachineCodeInstance.OperandSlots + MachineCodeFormat.CeilingDisplacementSlots + 1) * sizeof(double);

        if (!environment.Meter.TryCharge(VmBudgetDimension.Fuel, 1) ||
            !environment.Meter.TryCharge(VmBudgetDimension.AllocatedBytes, slabs))
        {
            return VmExecutionStep.ContractViolation(VmReason.AllowanceExhausted);
        }

        var page = VmNativePage.TryMap(program.Code);

        if (page is null || !page.Arm())
        {
            page?.Dispose();
            return VmExecutionStep.ContractViolation(VmReason.UnsatisfiedHostAssumption);
        }

        var instance = new MachineCodeInstance(program, page);
        environment.Meter.ReportRetained(VmBudgetDimension.LiveBytes, instance.RetainedBytes);
        return VmExecutionStep.Instantiated(instance, null);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=E0DCFC
    // Broiler-Falsified-If: fuel the counter says was spent is not charged, or a refused charge is followed by a completion
    // Broiler-Human:        PENDING
    public VmExecutionStep Invoke(
        IVmInstanceState state, in VmInvocationRequest request, CancellationToken cancellationToken)
    {
        if (state is not MachineCodeInstance instance)
        {
            return VmExecutionStep.ContractViolation(VmReason.ForeignHandle);
        }

        if (!environment.Meter.Poll())
        {
            return VmExecutionStep.ContractViolation(VmReason.AllowanceExhausted);
        }

        if (!instance.Program.TryFindEntry(Encoding.UTF8.GetString(request.EntryPoint.Utf8), out var entry) ||
            !instance.Program.TryFindSymbol(entry.FunctionIndex, out var symbol))
        {
            return VmExecutionStep.Faulted(new MachineCodeFault(ProfileId, "entry point is not defined"));
        }

        instance.Fuel[0] = FuelPerInvocation;
        int answer;

        fixed (double* operands = instance.Operands)
        fixed (double* bindings = instance.Bindings)
        fixed (double* constants = instance.Constants)
        fixed (long* fuel = instance.Fuel)
        {
            var frame = new VmNativeFrame
            {
                Operands = operands,
                OperandCount = MachineCodeInstance.OperandSlots,
                Locals = bindings,
                LocalCount = instance.Program.Constants.Length,
                Constants = constants,
                Fuel = fuel,
                BailoutPc = 0,
            };

            answer = instance.Page.Entry(symbol.Offset)(&frame);
        }

        if (!environment.Meter.TryCharge(VmBudgetDimension.Fuel, (ulong)(FuelPerInvocation - instance.Fuel[0])) ||
            !environment.Meter.Poll())
        {
            return VmExecutionStep.ContractViolation(VmReason.AllowanceExhausted);
        }

        return (VmNativeReturn)answer switch
        {
            VmNativeReturn.Returned => VmExecutionStep.Completed(new MachineCodeCompletion(ProfileId, instance.Operands[0])),
            VmNativeReturn.Threw => VmExecutionStep.Faulted(
                new MachineCodeFault(ProfileId, "a binding was read before it was initialised")),
            _ => VmExecutionStep.ContractViolation(VmReason.AllowanceExhausted),
        };
    }

    /// <summary>Emitted code of this profile never suspends, so there is nothing to resume.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=DF317D
    // Broiler-Human:        PENDING
    public VmExecutionStep Resume(
        IVmInstanceState state, IVmProfileContinuation continuation, CancellationToken cancellationToken) =>
        VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5DBDBE
    // Broiler-Human:        PENDING
    public void Unwind(IVmProfileContinuation continuation, ulong effectiveUnwindAllowance)
    {
    }
}
