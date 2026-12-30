// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   26
// Annotated:        26/26
// Exempt:           1
// Human-reviewed:   0/26
// IP risk:          Low
// Security risk:    Critical
// Criteria:         7/7
// Resource impact:  4/10 max
// Unverified:       26
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using Broiler.VM.Abstractions;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>The x86-64 forms of universal bytecode: what writes them, what judges them and what runs them.</summary>
/// <remarks>
/// <para>
/// <b>The bytes are judged by writing them again.</b> The form's verifier emits the walked program and
/// admits an Emission section only if it is that, byte for byte. So nothing is executed that this
/// assembly did not write for that bytecode, and an image that runs a native form carries the emitter.
/// </para>
/// <para>
/// <b>A convention is named and never probed when code is written</b>, so one program has one emission per
/// form on every machine. Whether this process can run a form is asked when it is composed to run.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=BC7E0A
// Broiler-Falsified-If: code of one convention is executed under the other
// Broiler-Human:        PENDING
public static class UbcX86Emitter
{
    /// <summary>The emitter's semantic version: it moves whenever a program's emission does.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DCC3A0
    // Broiler-Human:        PENDING
    public const int SemanticVersion = 8;

    /// <summary>
    /// Where in the code of the Windows form the entry of a function table for all of it begins, counted from its end. A composition hands it to the system with the code, and then a debugger walks
    /// through it.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=00AF53
    // Broiler-Human:        PENDING
    public const int FunctionTableFromEnd = 12;

    /// <summary>The form under the System V convention.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B1C913
    // Broiler-Human:        PENDING
    public const string SystemV = "x86-64-sysv";

    /// <summary>The form under the Windows convention.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9B7FAE
    // Broiler-Human:        PENDING
    public const string Windows = "x86-64-win64";

    /// <summary>The alignment of a unit's code.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=065557
    // Broiler-Human:        PENDING
    internal const int Alignment = 16;

    /// <summary>The form this process can call into, or null when it is not an x86-64 one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C654BC
    // Broiler-Falsified-If: it names a form of another architecture or convention than this process's
    // Broiler-Human:        PENDING
    public static string? HostForm =>
        System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture != System.Runtime.InteropServices.Architecture.X64 ? null
        : OperatingSystem.IsWindows() ? Windows
        : SystemV;

    /// <summary>
    /// The native half of the form <paramref name="identity"/>, run on pages <paramref name="mapper"/> maps;
    /// a composition joins it to the bytecode emitter's loop. The descriptor of a form this process cannot
    /// call into verifies its artifacts and refuses to run them.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=32B761
    // Broiler-Falsified-If: it joins one form's verifier to another convention's runner
    // Broiler-Human:        PENDING
    public static UbcNativeCode Code(string identity, UbcCodeMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        var form = Form(identity);
        return new UbcNativeCode(
            form.Identity, SemanticVersion, new UbcX86Verifier(form), new UbcX86Runner(form, mapper), authoredUbcContractVersion: 10);
    }

    /// <summary>Writes <paramref name="program"/>'s Emission section in the form <paramref name="identity"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=13B511
    // Broiler-Human:        PENDING
    public static UbcEmission Emit(UbcVerifiedProgram program, string identity) => Form(identity).Emit(program);

    /// <summary>Compiles a bytecode-form artifact of <paramref name="family"/> into the same artifact in the form <paramref name="identity"/>, its bytecode still beside the code, or says why not.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7F5D8C
    // Broiler-Human:        PENDING
    public static bool TryCompile(
        UbcFamilyRegistration family,
        VmFeatureManifestId manifest,
        ReadOnlySpan<byte> artifact,
        string identity,
        out byte[] compiled,
        out string refusal)
    {
        compiled = [];
        refusal = $"`{identity}` names no x86-64 form; name `{SystemV}` or `{Windows}`";
        return identity is SystemV or Windows && Form(identity).TryCompile(family, manifest, artifact, out compiled, out refusal);
    }

    /// <summary>Puts a bytecode-form artifact into the form <paramref name="identity"/> with its code still to be written, by the verifier of whatever process loads it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=5FA078
    // Broiler-Human:        PENDING
    public static bool TryDefer(ReadOnlySpan<byte> artifact, string identity, out byte[] deferred, out string refusal)
    {
        deferred = [];
        refusal = $"`{identity}` names no x86-64 form; name `{SystemV}` or `{Windows}`";
        return identity is SystemV or Windows && Form(identity).TryDefer(artifact, out deferred, out refusal);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=823AE0
    // Broiler-Human:        PENDING
    private static readonly X86Form SystemVForm = new(SystemV), WindowsForm = new(Windows);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=22781C
    // Broiler-Human:        PENDING
    private static X86Form Form(string identity) => identity switch
    {
        SystemV => SystemVForm,
        Windows => WindowsForm,
        _ => throw new ArgumentException($"`{identity}` names no x86-64 form", nameof(identity)),
    };

    /// <summary>The form of one x86-64 convention.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6D5A1E
    // Broiler-Human:        PENDING
    private sealed class X86Form(string identity) : UbcMachineForm(identity, UbcX86Emitter.SemanticVersion, UbcX86Emitter.Alignment)
    {
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F64CED
        // Broiler-Falsified-If: it answers yes in a process of another architecture or convention
        // Broiler-Human:        PENDING
        internal override bool Runs => string.Equals(HostForm, Identity, StringComparison.Ordinal);

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=E0BDFE
        // Broiler-Falsified-If: the bytes written depend on the bound or on what pays
        // Broiler-Human:        PENDING
        internal override X86PatternBytes Write(UbcPattern pattern) => X86PatternEmitter.Emit(pattern, string.Equals(Identity, Windows, StringComparison.Ordinal));

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=80791C
        // Broiler-Human:        PENDING
        internal override X86Code? Write(UbcVerifiedProgram program, ulong bound, Predicate<ulong>? pays, out string? refusal)
        {
            refusal = null;
            return X86UnitEmitter.Emit(program, string.Equals(Identity, Windows, StringComparison.Ordinal), (int)Alignment, bound, pays);
        }
    }
}

/// <summary>
/// Admits an Emission section that is, byte for byte, what this assembly writes for the program, or one that
/// carries no code at all and leaves the writing to this.
/// </summary>
/// <remarks>Either way the code kept, and so the code run, is what is written here.</remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=948E10
// Broiler-Falsified-If: a section that differs in any byte, symbol or header field from the emitter's is admitted
// Broiler-Human:        PENDING
internal sealed class UbcX86Verifier(UbcMachineForm form) : IUbcFormVerifier
{
    // What writing one instruction costs in work.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3D06BD
    // Broiler-Human:        PENDING
    private const ulong WorkPerInstruction = 32;

    // What the emitter keeps for each instruction beside its code: labels, entries, spans and targets.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BE8D59
    // Broiler-Human:        PENDING
    private const ulong MapsPerInstruction = 24;

    // What a step over cells takes in memory: its record, in the room units are written in and in the unit's own, over steps no more than half as many as they may be.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C0DE6D
    // Broiler-Human:        PENDING
    private const ulong BytesPerStep = 96;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=96F2C3
    // Broiler-Falsified-If: it admits an emission one byte of which this assembly would not have written for the program
    // Broiler-Human:        PENDING
    public bool TryAdmit(
        UbcVerifiedProgram program,
        UbcEmission emission,
        IVmMeter meter,
        out object? formState,
        out VmBudgetDimension? exhausted)
    {
        formState = null;
        exhausted = null;
        var instructions = 0UL;

        foreach (var unit in program.Units)
        {
            instructions += (ulong)unit.Instructions.Length + 1;
        }

        if (!meter.TryCharge(VmBudgetDimension.VerifierWork, (instructions * WorkPerInstruction) + (ulong)emission.Bytes.Length))
        {
            exhausted = VmBudgetDimension.VerifierWork;
            return false;
        }

        if (!meter.TryCharge(VmBudgetDimension.AllocatedBytes, instructions * MapsPerInstruction))
        {
            exhausted = VmBudgetDimension.AllocatedBytes;
            return false;
        }

        if (program.FamilyState is IUbcCellSource source)
        {
            // A step is written as an instruction is, and costs the same work.
            if (!meter.TryCharge(VmBudgetDimension.VerifierWork, source.MostSteps * WorkPerInstruction))
            {
                exhausted = VmBudgetDimension.VerifierWork;
                return false;
            }

            if (!meter.TryCharge(VmBudgetDimension.AllocatedBytes, source.MostSteps * BytesPerStep))
            {
                exhausted = VmBudgetDimension.AllocatedBytes;
                return false;
            }
        }

        if (X86UnitEmitter.Unwritable(program) is not null)
        {
            return false;
        }

        // The code is held in the room it is written into, which is charged before it is made: three quarters of the longest it can be, and that as well where it
        // turns out to need it. The bound is over every sequence the emitter has.
        var bound = X86UnitEmitter.Bound(program);

        string? refusal = null;

        if (bound > int.MaxValue || form.Write(program, bound, length => meter.TryCharge(VmBudgetDimension.AllocatedBytes, length), out refusal) is not { } code)
        {
            if (refusal is not null)
            {
                return false;
            }

            exhausted = VmBudgetDimension.AllocatedBytes;
            return false;
        }

        if (emission.Bytes.Length == 0)
        {
            if (emission.EmitterVersion != form.SemanticVersion || emission.Alignment != form.Alignment ||
                emission.Symbols.Length != 0 || emission.ShapeHash != 0)
            {
                return false;
            }

            formState = new UbcX86Program(code);
            return true;
        }

        if (!form.Same(program, code, emission))
        {
            return false;
        }

        // The bytes kept, and so the bytes run, are the ones written here.
        formState = new UbcX86Program(code);
        return true;
    }
}

/// <summary>
/// A family's bytecode compiled to one x86-64 form through the core's seam: the same profile in and out,
/// and the same artifact with its code beside its bytecode.
/// </summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=3AE7F5
// Broiler-Human:        PENDING
public sealed class UbcX86Compiler(UbcFamilyRegistration family) : IVmNativeCompiler
{
    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=CE3FAB
    // Broiler-Human:        PENDING
    public VmProfileId InputProfileId { get; } = VmProfileId.Parse(family.Identity);

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9480A0
    // Broiler-Human:        PENDING
    public VmProfileId OutputProfileId => InputProfileId;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D1E74B
    // Broiler-Human:        PENDING
    public bool CanCompile(VmFeatureManifestId manifestId) => family.TryGetTable(manifestId, out _);

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=946049
    // Broiler-Human:        PENDING
    public bool TryCompile(
        in VmArtifactDescriptor inputDescriptor,
        ReadOnlyMemory<byte> inputBytecode,
        string targetArchitecture,
        out VmArtifactDescriptor outputDescriptor,
        out byte[] outputMachineCode,
        out string refusal)
    {
        outputDescriptor = inputDescriptor;
        return UbcX86Emitter.TryCompile(
            family, inputDescriptor.FeatureManifestId, inputBytecode.Span, targetArchitecture, out outputMachineCode, out refusal);
    }
}
