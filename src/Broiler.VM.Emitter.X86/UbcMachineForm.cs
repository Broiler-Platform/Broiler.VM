// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   10
// Annotated:        10/10
// Exempt:           4
// Human-reviewed:   0/10
// IP risk:          Low
// Security risk:    Critical
// Criteria:         5/5
// Resource impact:  4/10 max
// Unverified:       10
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Immutable;
using Broiler.VM.Abstractions;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>One machine-code form of universal bytecode: its name, its version, what writes it, and what every such form does alike with what is written.</summary>
/// <remarks>The x86-64 emitter has two, one per calling convention, and the arm64 emitter one, whose code is made from what this assembly writes.</remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4BBA57
// Broiler-Human:        PENDING
internal abstract class UbcMachineForm(string identity, uint semanticVersion, uint alignment)
{
    /// <summary>The form's name, which an artifact in it carries.</summary>
    internal string Identity { get; } = identity;

    /// <summary>The emitter's semantic version: it moves whenever a program's emission does.</summary>
    internal uint SemanticVersion { get; } = semanticVersion;

    /// <summary>The alignment of a unit's code.</summary>
    internal uint Alignment { get; } = alignment;

    /// <summary>Whether this process can call into the form's code.</summary>
    internal abstract bool Runs { get; }

    /// <summary>Writes <paramref name="program"/>'s Emission section in the form <see cref="Identity"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=2FF2A6
    // Broiler-Falsified-If: the emission differs between two calls over one program and form, or names another form than it was written in
    // Broiler-Human:        PENDING
    internal UbcEmission Emit(UbcVerifiedProgram program)
    {
        ArgumentNullException.ThrowIfNull(program);
        return Section(program, Write(program, 0, null, out _)!);
    }

    /// <summary>
    /// Compiles a bytecode-form artifact of <paramref name="family"/> into the same artifact in the form
    /// <see cref="Identity"/>, its bytecode still beside the code, or says why not.
    /// </summary>
    /// <remarks>
    /// A program its family refuses is no artifact to compile, and still one a host may be asked to load: a
    /// module graph the language does not link, say. For one that decodes, <paramref name="compiled"/> is then
    /// the program under the form's name with no emission. Every verifier refuses that, and for the program's
    /// own fault, because it reaches the family's verdict before it looks for an emission.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=06D200
    // Broiler-Falsified-If: it answers true for an artifact the family's verifier refuses, or the bytecode it writes back is not the bytecode it was given
    // Broiler-Human:        PENDING
    internal bool TryCompile(
        UbcFamilyRegistration family,
        VmFeatureManifestId manifest,
        ReadOnlySpan<byte> artifact,
        out byte[] compiled,
        out string refusal)
    {
        compiled = [];

                if (!UbcProgramReader.TryRead(family, manifest, artifact, out var program, out var decoded, out refusal))
        {
            compiled = decoded is null ? [] : Under(decoded, null);
            return false;
        }

        if (X86UnitEmitter.Unwritable(program) is { } missing)
        {
            refusal = missing;
            return false;
        }

        if (Write(program, 0, null, out var unwritable) is not { } code)
        {
            refusal = unwritable!;
            return false;
        }

        compiled = Under(program.Artifact, Section(program, code));
        return true;
    }

    /// <summary>
    /// Puts a bytecode-form artifact into the form <see cref="Identity"/> with its code still to be written:
    /// the verifier of whatever process loads it writes the code, once, and that is what runs.
    /// </summary>
    /// <remarks>
    /// It is for a program this process compiles and runs itself. <see cref="TryCompile"/> walks the program and
    /// writes its code, and the verifier then does both again to compare; here there is nothing to compare,
    /// because no code came with the artifact. An artifact that is kept or sent carries its code, by
    /// <see cref="TryCompile"/>.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=CF846B
    // Broiler-Falsified-If: it answers an artifact whose bytecode is not the bytecode it was given, or one that a verifier runs code it did not write for
    // Broiler-Human:        PENDING
    internal bool TryDefer(ReadOnlySpan<byte> artifact, out byte[] deferred, out string refusal)
    {
        deferred = [];

                if (!UbcProgramReader.TryDecode(artifact, out var decoded, out refusal))
        {
            return false;
        }

        deferred = Under(decoded!, new UbcEmission(Identity, SemanticVersion, Alignment, 0, [], []));
        return true;
    }

    /// <summary>The artifact <paramref name="a"/> under the form's name, with <paramref name="emission"/> as its emission.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=518155
    // Broiler-Human:        PENDING
    private byte[] Under(UbcArtifact a, UbcEmission? emission) =>
        UbcArtifactWriter.Write(new UbcArtifact(
            new UbcHeader(
                a.Header.FormatVersion, a.Header.ProfileIdentity, a.Header.ManifestIdentity, Identity, a.Header.TranslatorIdentity, a.Header.TranslatorVersion),
            a.Families, a.Types, a.Units, a.Code, a.JumpTables, a.Regions, a.Entries, a.Positions, a.FamilyData, emission,
            emission is null ? a.PresentSections : a.PresentSections | (1u << (int)UbcSectionKind.Emission)));

    /// <summary>Writes a pattern's code, for this process to run and nobody to keep.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=826EB4
    // Broiler-Human:        PENDING
    internal abstract X86PatternBytes Write(UbcPattern pattern);

    /// <summary>
    /// Writes the code into room for <paramref name="bound"/> bytes, or answers null when <paramref name="pays"/> refuses its length, or when the program has a unit this form has no code for, which <paramref name="refusal"/>
    /// then says.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=68E7B6
    // Broiler-Falsified-If: two programs that are the same get other bytes
    // Broiler-Human:        PENDING
    internal abstract X86Code? Write(UbcVerifiedProgram program, ulong bound, Predicate<ulong>? pays, out string? refusal);

    /// <summary>Whether an emission is what <see cref="Section"/> makes of the code just written, without another copy of it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=6105B7
    // Broiler-Falsified-If: an emission is admitted that differs from the code in a byte, a symbol or a field
    // Broiler-Human:        PENDING
    internal bool Same(UbcVerifiedProgram program, X86Code code, UbcEmission emission)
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=8167E6
    // Broiler-Human:        PENDING
    private UbcEmission Section(UbcVerifiedProgram program, X86Code code)
    {
        var symbols = ImmutableArray.CreateBuilder<UbcSymbol>(code.Units.Length);

        for (var unit = 0; unit < code.Units.Length; unit++)
        {
            symbols.Add(new UbcSymbol((uint)unit, (uint)code.Units[unit]));
        }

        return new UbcEmission(
            Identity, SemanticVersion, Alignment, Shape(program.Table),
            [.. code.Bytes], symbols.MoveToImmutable());
    }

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
