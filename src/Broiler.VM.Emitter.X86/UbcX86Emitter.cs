// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   27
// Annotated:        27/27
// Exempt:           1
// Human-reviewed:   0/27
// IP risk:          Low
// Security risk:    Critical
// Criteria:         11/11
// Resource impact:  4/10 max
// Unverified:       27
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=162154
    // Broiler-Human:        PENDING
    public const int SemanticVersion = 7;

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
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=C99743
    // Broiler-Falsified-If: it joins one form's verifier to another convention's runner
    // Broiler-Human:        PENDING
    public static UbcNativeCode Code(string identity, UbcCodeMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        return new UbcNativeCode(
            Known(identity), SemanticVersion, new UbcX86Verifier(identity), new UbcX86Runner(identity, mapper), authoredUbcContractVersion: 8);
    }

    /// <summary>Writes <paramref name="program"/>'s Emission section in the form <paramref name="identity"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=FE4587
    // Broiler-Falsified-If: the emission differs between two calls over one program and form, or names another form than it was written in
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
    /// <remarks>
    /// A program its family refuses is no artifact to compile, and still one a host may be asked to load: a
    /// module graph the language does not link, say. For one that decodes, <paramref name="compiled"/> is then
    /// the program under the form's name with no emission. Every verifier refuses that, and for the program's
    /// own fault, because it reaches the family's verdict before it looks for an emission.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=8078CD
    // Broiler-Falsified-If: it answers true for an artifact the family's verifier refuses, or the bytecode it writes back is not the bytecode it was given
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

        if (!UbcProgramReader.TryRead(family, manifest, artifact, out var program, out var decoded, out refusal))
        {
            compiled = decoded is null ? [] : Under(identity, decoded, null);
            return false;
        }

        if (X86UnitEmitter.Unwritable(program) is { } missing)
        {
            refusal = missing;
            return false;
        }

        compiled = Under(identity, program.Artifact, Emit(program, identity));
        return true;
    }

    /// <summary>
    /// Puts a bytecode-form artifact into the form <paramref name="identity"/> with its code still to be written:
    /// the verifier of whatever process loads it writes the code, once, and that is what runs.
    /// </summary>
    /// <remarks>
    /// It is for a program this process compiles and runs itself. <see cref="TryCompile"/> walks the program and
    /// writes its code, and the verifier then does both again to compare; here there is nothing to compare,
    /// because no code came with the artifact. An artifact that is kept or sent carries its code, by
    /// <see cref="TryCompile"/>.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=8B82BD
    // Broiler-Falsified-If: it answers an artifact whose bytecode is not the bytecode it was given, or one that a verifier runs code it did not write for
    // Broiler-Human:        PENDING
    public static bool TryDefer(ReadOnlySpan<byte> artifact, string identity, out byte[] deferred, out string refusal)
    {
        deferred = [];

        if (identity is not (SystemV or Windows))
        {
            refusal = $"`{identity}` names no x86-64 form; name `{SystemV}` or `{Windows}`";
            return false;
        }

        if (!UbcProgramReader.TryDecode(artifact, out var decoded, out refusal))
        {
            return false;
        }

        deferred = Under(identity, decoded!, new UbcEmission(identity, SemanticVersion, Alignment, 0, [], []));
        return true;
    }

    /// <summary>The artifact <paramref name="a"/> under the form's name, with <paramref name="emission"/> as its emission.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=655515
    // Broiler-Human:        PENDING
    private static byte[] Under(string identity, UbcArtifact a, UbcEmission? emission) =>
        UbcArtifactWriter.Write(new UbcArtifact(
            new UbcHeader(
                a.Header.FormatVersion, a.Header.ProfileIdentity, a.Header.ManifestIdentity, identity, a.Header.TranslatorIdentity, a.Header.TranslatorVersion),
            a.Families, a.Types, a.Units, a.Code, a.JumpTables, a.Regions, a.Entries, a.Positions, a.FamilyData, emission,
            emission is null ? a.PresentSections : a.PresentSections | (1u << (int)UbcSectionKind.Emission)));

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=18B607
    // Broiler-Falsified-If: a unit's symbol names an offset other than the one its code begins at
    // Broiler-Human:        PENDING
    internal static X86Code Write(UbcVerifiedProgram program, string identity) => Write(program, identity, 0, null)!;

    /// <summary>Writes the code into room for <paramref name="bound"/> bytes, or answers null when <paramref name="pays"/> refuses the finished length.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=68C32D
    // Broiler-Falsified-If: the bytes written depend on the bound or on what pays
    // Broiler-Human:        PENDING
    internal static X86Code? Write(UbcVerifiedProgram program, string identity, ulong bound, Predicate<ulong>? pays) =>
        X86UnitEmitter.Emit(program, string.Equals(identity, Windows, StringComparison.Ordinal), Alignment, bound, pays);

    /// <summary>Whether an emission is what <see cref="Section"/> makes of the code just written, without another copy of it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=1794D7
    // Broiler-Falsified-If: an emission is admitted that differs from the code in a byte, a symbol or a field
    // Broiler-Human:        PENDING
    internal static bool Same(UbcVerifiedProgram program, X86Code code, UbcEmission emission)
    {
        if (emission.EmitterVersion != SemanticVersion || emission.Alignment != Alignment || emission.ShapeHash != Shape(program.Table) ||
            emission.Symbols.Length != code.Units.Length || !emission.Bytes.AsSpan().SequenceEqual(code.Bytes))
        {
            return false;
        }

        for (var unit = 0; unit < code.Units.Length; unit++)
        {
            if (emission.Symbols[unit] != new UbcSymbol((uint)unit, (uint)code.Units[unit]))
            {
                return false;
            }
        }

        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=D5306D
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
            [.. code.Bytes], symbols.MoveToImmutable());
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0B2014
    // Broiler-Human:        PENDING
    private static string Known(string identity) => identity is SystemV or Windows
        ? identity
        : throw new ArgumentException($"`{identity}` names no x86-64 form", nameof(identity));

    /// <summary>The hash of what the emission depends on in the family's table: each row's opcode, kind, cost and primitive.</summary>
    /// <remarks>FNV-1a, sixty-four bits: it names a mismatch early and proves nothing, because the comparison of the bytes does.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=89FCBD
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

/// <summary>
/// Admits an Emission section that is, byte for byte, what this assembly writes for the program, or one that
/// carries no code at all and leaves the writing to this.
/// </summary>
/// <remarks>Either way the code kept, and so the code run, is what is written here.</remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=DF3C00
// Broiler-Falsified-If: a section that differs in any byte, symbol or header field from the emitter's is admitted
// Broiler-Human:        PENDING
internal sealed class UbcX86Verifier(string identity) : IUbcFormVerifier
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=62DF9B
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

        if (bound > int.MaxValue || UbcX86Emitter.Write(program, identity, bound, length => meter.TryCharge(VmBudgetDimension.AllocatedBytes, length)) is not { } code)
        {
            exhausted = VmBudgetDimension.AllocatedBytes;
            return false;
        }

        if (emission.Bytes.Length == 0)
        {
            if (emission.EmitterVersion != UbcX86Emitter.SemanticVersion || emission.Alignment != UbcX86Emitter.Alignment ||
                emission.Symbols.Length != 0 || emission.ShapeHash != 0)
            {
                return false;
            }

            formState = new UbcX86Program(code);
            return true;
        }

        if (!UbcX86Emitter.Same(program, code, emission))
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
