// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Broiler.VM.Abstractions;
using Broiler.VM.Emitter.Bytecode;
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
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=TBF
// Broiler-Falsified-If: code of one convention is executed under the other
// Broiler-Human:        PENDING
public static class UbcX86Emitter
{
    /// <summary>The emitter's semantic version: it moves whenever a program's emission does.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    public const int SemanticVersion = 1;

    /// <summary>The form under the System V convention.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    public const string SystemV = "x86-64-sysv";

    /// <summary>The form under the Windows convention.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    public const string Windows = "x86-64-win64";

    /// <summary>The alignment of a unit's code.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private const int Alignment = 16;

    /// <summary>The form this process can call into, or null when it is not an x86-64 one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: it names a form of another architecture or convention than this process's
    // Broiler-Human:        PENDING
    public static string? HostForm =>
        System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture != System.Runtime.InteropServices.Architecture.X64 ? null
        : OperatingSystem.IsWindows() ? Windows
        : SystemV;

    /// <summary>
    /// The form <paramref name="identity"/>, run on pages <paramref name="mapper"/> maps. The descriptor of
    /// a form this process cannot call into verifies its artifacts and refuses to run them.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    public static UbcForm Form(string identity, UbcCodeMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        return UbcBytecodeEmitter.NativeForm(
            Known(identity), SemanticVersion, new UbcX86Verifier(identity), new UbcX86Runner(identity, mapper), authoredUbcContractVersion: 3);
    }

    /// <summary>Writes <paramref name="program"/>'s Emission section in the form <paramref name="identity"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=TBF
    // Broiler-Human:        PENDING
    public static UbcEmission Emit(UbcVerifiedProgram program, string identity)
    {
        ArgumentNullException.ThrowIfNull(program);
        return Section(program, Known(identity), Write(program, identity));
    }

    /// <summary>
    /// Compiles a bytecode-form artifact of <paramref name="family"/> into the same artifact in the form
    /// <paramref name="identity"/>, its bytecode still beside the code, or says why not.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=TBF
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

        if (identity is not (SystemV or Windows))
        {
            refusal = $"`{identity}` names no x86-64 form; name `{SystemV}` or `{Windows}`";
            return false;
        }

        if (!UbcProgramReader.TryRead(family, manifest, artifact, out var program, out refusal))
        {
            return false;
        }

        var a = program.Artifact;
        var header = new UbcHeader(
            a.Header.FormatVersion, a.Header.ProfileIdentity, a.Header.ManifestIdentity, identity, a.Header.TranslatorIdentity, a.Header.TranslatorVersion);
        compiled = UbcArtifactWriter.Write(new UbcArtifact(
            header, a.Families, a.Types, a.Units, a.Code, a.JumpTables, a.Regions, a.Entries, a.Positions, a.FamilyData,
            Emit(program, identity), a.PresentSections | (1u << (int)UbcSectionKind.Emission)));
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal static X86Code Write(UbcVerifiedProgram program, string identity) =>
        X86UnitEmitter.Emit(program, string.Equals(identity, Windows, StringComparison.Ordinal), Alignment);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal static UbcEmission Section(UbcVerifiedProgram program, string identity, X86Code code)
    {
        var symbols = ImmutableArray.CreateBuilder<UbcSymbol>(code.Units.Length);

        for (var unit = 0; unit < code.Units.Length; unit++)
        {
            symbols.Add(new UbcSymbol((uint)unit, (uint)code.Units[unit]));
        }

        return new UbcEmission(
            identity, SemanticVersion, Alignment, Shape(program.Table),
            System.Runtime.InteropServices.ImmutableCollectionsMarshal.AsImmutableArray(code.Bytes), symbols.MoveToImmutable());
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private static string Known(string identity) => identity is SystemV or Windows
        ? identity
        : throw new ArgumentException($"`{identity}` names no x86-64 form", nameof(identity));

    /// <summary>The hash of what the emission depends on in the family's table: each row's opcode, kind, cost and primitive.</summary>
    /// <remarks>FNV-1a, sixty-four bits: it names a mismatch early and proves nothing, because the comparison of the bytes does.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private static ulong Shape(UbcInstructionTable table)
    {
        var hash = 0xCBF2_9CE4_8422_2325UL;

        void Add(ulong value)
        {
            for (var shift = 0; shift < 64; shift += 8)
            {
                hash = (hash ^ (byte)(value >> shift)) * 0x100_0000_01B3UL;
            }
        }

        Add(table.TableVersion);
        Add(table.CanonicaliseNaN ? 1UL : 0UL);

        foreach (var row in table.Rows)
        {
            Add(row.Opcode);
            Add((ulong)row.Kind);
            Add(row.Cost);
            Add(row.Primitive is { } primitive ? (ulong)primitive : 0);
        }

        return hash;
    }
}

/// <summary>Admits an Emission section that is, byte for byte, what this assembly writes for the program.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=TBF
// Broiler-Falsified-If: a section that differs in any byte, symbol or header field from the emitter's is admitted
// Broiler-Human:        PENDING
internal sealed class UbcX86Verifier(string identity) : IUbcFormVerifier
{
    // What writing one instruction again costs in work, and what it may allocate: an estimate of the
    // longest sequence an instruction is written as, with its stubs, held twice while it is compared.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private const ulong WorkPerInstruction = 32;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private const ulong BytesPerInstruction = 512;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=TBF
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

        if (!meter.TryCharge(VmBudgetDimension.AllocatedBytes, instructions * BytesPerInstruction))
        {
            exhausted = VmBudgetDimension.AllocatedBytes;
            return false;
        }

        var code = UbcX86Emitter.Write(program, identity);
        var expected = UbcX86Emitter.Section(program, identity, code);

        if (emission.EmitterVersion != expected.EmitterVersion || emission.Alignment != expected.Alignment ||
            emission.ShapeHash != expected.ShapeHash ||
            !emission.Symbols.AsSpan().SequenceEqual(expected.Symbols.AsSpan()) ||
            !emission.Bytes.AsSpan().SequenceEqual(expected.Bytes.AsSpan()))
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
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=TBF
// Broiler-Human:        PENDING
public sealed class UbcX86Compiler(UbcFamilyRegistration family) : IVmNativeCompiler
{
    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    public VmProfileId InputProfileId { get; } = VmProfileId.Parse(family.Identity);

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    public VmProfileId OutputProfileId => InputProfileId;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    public bool CanCompile(VmFeatureManifestId manifestId) => family.TryGetTable(manifestId, out _);

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=TBF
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
