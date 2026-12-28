// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   11
// Annotated:        11/11
// Exempt:           4
// Human-reviewed:   0/11
// IP risk:          Low
// Security risk:    Critical
// Criteria:         4/4
// Resource impact:  2/10 max
// Unverified:       11
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Buffers.Binary;
using System.Text;
using System.Threading;
using Broiler.VM.Abstractions;

namespace Broiler.VM.Profile.MachineCode;

/// <summary>
/// Answers whether emitted bytes are code their emitter could have written: <see langword="null"/> to
/// admit them, or the reason to refuse.
/// </summary>
/// <param name="architecture">The instruction set and convention the artifact names.</param>
/// <param name="code">The whole code section.</param>
/// <param name="symbols">One row per unit, already checked to tile the code in ascending order.</param>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=60D246
// Broiler-Falsified-If: a payload this delegate answers a reason for is executed
// Broiler-Human:        PENDING
public delegate string? MachineCodeScan(
    VmNativeArchitecture architecture, byte[] code, MachineCodeSymbol[] symbols);

/// <summary>The MachineCode container's verifier: total over malformed input, and closed to unscanned code.</summary>
/// <remarks>
/// <b>IT DECODES NO INSTRUCTION, AND SO IT ADMITS NONE ON ITS OWN.</b> Framing, counts, symbols and
/// entries are judged here; the bytes are judged by the scan the composition supplied, and an image
/// that supplied none refuses every artifact.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=BFB92D
// Broiler-Human:        PENDING
public sealed class MachineCodeVerifier(VmProfileId profileId, MachineCodeScan? scan) : IVmProfileVerifier
{
    public VmProfileId ProfileId { get; } = profileId;
    public int BuiltAgainstCoreContractVersion => 1;
    public int AuthoredCoreContractVersion => 1;
    public int VerifierSemanticVersion => 2;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C9C567
    // Broiler-Human:        PENDING
    private static VmVerifierOutcome Invalid(VmReason reason, int code, int at) =>
        VmVerifierOutcome.InvalidArtifact(reason, code, new VmSourcePosition(-1, (ulong)at, 0, 0));

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D889AA
    // Broiler-Human:        PENDING
    private static uint U32(ReadOnlySpan<byte> bytes, int at) =>
        BinaryPrimitives.ReadUInt32LittleEndian(bytes[at..]);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=9228C2
    // Broiler-Falsified-If: some payload makes this method throw, allocate without a reservation, or admit code no scan accepted
    // Broiler-Human:        PENDING
    public VmVerifierOutcome Verify(
        in VmArtifactDescriptor descriptor,
        ReadOnlySpan<byte> payload,
        IVmVerificationContext context,
        CancellationToken cancellationToken)
    {
        if (payload.Length < 16)
        {
            return Invalid(VmReason.Truncated, 1001, payload.Length);
        }

        if (!payload[..4].SequenceEqual(MachineCodeFormat.Magic))
        {
            return Invalid(VmReason.InconsistentStructure, 1002, 0);
        }

        if (U32(payload, 4) != MachineCodeFormat.FormatVersion)
        {
            return Invalid(VmReason.UnsupportedProfileFormatVersion, 1003, 4);
        }

        var architecture = (VmNativeArchitecture)U32(payload, 8);

        if (architecture is not (VmNativeArchitecture.X64SystemV or VmNativeArchitecture.X64Windows or VmNativeArchitecture.Arm64))
        {
            return Invalid(VmReason.InconsistentStructure, 1004, 8);
        }

        var declared = architecture == VmNativeArchitecture.Arm64
            ? MachineCodeProfile.Arm64Manifest
            : MachineCodeProfile.X64Manifest;

        if (!string.Equals(descriptor.FeatureManifestId.ToString(), declared.ToString(), StringComparison.Ordinal))
        {
            return Invalid(VmReason.UnsupportedFeatureManifest, 1005, 8);
        }

        var meter = new MachineCodeReadAdapter(context, cancellationToken);
        var limits = default(MachineCodeLimits);
        double[] constants = [];
        byte[] code = [];
        MachineCodeSymbol[] symbols = [];
        MachineCodeEntry[] entries = [];
        var sections = U32(payload, 12);
        var offset = 16;

        // FIVE SECTIONS, EACH ONCE AND IN KIND ORDER, is what the writer writes, so it is what is read.
        if (sections != 5)
        {
            return Invalid(VmReason.InconsistentStructure, 1018, 12);
        }

        for (var kind = MachineCodeFormat.SectionKind.Limits; kind <= MachineCodeFormat.SectionKind.Entries; kind++)
        {
            if (!meter.Poll())
            {
                return VmVerifierOutcome.Cancellation();
            }

            if (payload.Length - offset < 8)
            {
                return Invalid(VmReason.Truncated, 1007, offset);
            }

            if (U32(payload, offset) != (uint)kind)
            {
                return Invalid(VmReason.InconsistentStructure, 1019, offset);
            }

            var length = U32(payload, offset + 4);
            offset += 8;

            if (length > (uint)(payload.Length - offset))
            {
                return Invalid(VmReason.Truncated, 1008, offset);
            }

            // Work and the bytes a decoded section retains are reserved before anything is sized by them.
            if (!meter.TryChargeWork(length))
            {
                return VmVerifierOutcome.ResourceExhaustion(VmBudgetDimension.VerifierWork, VmBudgetScope.Artifact);
            }

            if (!meter.TryReserve((ulong)length * 3))
            {
                return VmVerifierOutcome.ResourceExhaustion(VmBudgetDimension.AllocatedBytes, VmBudgetScope.Artifact);
            }

            var section = payload.Slice(offset, (int)length);
            var refused = kind switch
            {
                MachineCodeFormat.SectionKind.Limits => ReadLimits(section, out limits),
                MachineCodeFormat.SectionKind.Constants => ReadConstants(section, out constants),
                MachineCodeFormat.SectionKind.NativeCode => ReadCode(section, out code),
                MachineCodeFormat.SectionKind.NativeSymbols => ReadSymbols(section, code.Length, out symbols),
                _ => ReadEntries(section, symbols.Length, out entries),
            };

            if (refused != 0)
            {
                return Invalid(VmReason.InconsistentStructure, refused, offset);
            }

            offset += (int)length;
        }

        if (offset != payload.Length)
        {
            return Invalid(VmReason.InconsistentStructure, 1020, offset);
        }

        if (!meter.TryChargeWork((ulong)code.Length))
        {
            return VmVerifierOutcome.ResourceExhaustion(VmBudgetDimension.VerifierWork, VmBudgetScope.Artifact);
        }

        if (scan is null)
        {
            return Invalid(VmReason.InconsistentStructure, 1021, 0);
        }

        if (scan(architecture, code, symbols) is not null)
        {
            return Invalid(VmReason.InconsistentStructure, 1022, 0);
        }

        return VmVerifierOutcome.Verified(
            new MachineCodeProgram(architecture, code, symbols, entries, constants, limits),
            VmArtifactSharing.Shareable);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FCC11D
    // Broiler-Human:        PENDING
    private static int ReadLimits(ReadOnlySpan<byte> section, out MachineCodeLimits limits)
    {
        limits = default;

        if (section.Length != 16)
        {
            return 1009;
        }

        limits = new MachineCodeLimits(U32(section, 0), U32(section, 4), BinaryPrimitives.ReadInt64LittleEndian(section[8..]));
        return 0;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=B3C74E
    // Broiler-Human:        PENDING
    private static int ReadConstants(ReadOnlySpan<byte> section, out double[] constants)
    {
        constants = [];

        if (!TryCount(section, 8, exact: true, out var count))
        {
            return 1010;
        }

        constants = new double[count];

        for (var index = 0; index < count; index++)
        {
            constants[index] = BinaryPrimitives.ReadDoubleLittleEndian(section[(4 + (index * 8))..]);
        }

        return 0;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=BC98B9
    // Broiler-Human:        PENDING
    private static int ReadCode(ReadOnlySpan<byte> section, out byte[] code)
    {
        code = section.ToArray();
        return code.Length == 0 ? 1011 : 0;
    }

    /// <summary>Reads the symbols, which must number the units in order and tile the code exactly.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=51C6D2
    // Broiler-Falsified-If: a symbol table that leaves a byte of the code outside every unit, or puts one in two, is accepted
    // Broiler-Human:        PENDING
    private static int ReadSymbols(ReadOnlySpan<byte> section, int codeLength, out MachineCodeSymbol[] symbols)
    {
        symbols = [];

        if (!TryCount(section, 12, exact: true, out var count) || count == 0)
        {
            return 1012;
        }

        symbols = new MachineCodeSymbol[count];
        var next = 0ul;

        for (var index = 0; index < count; index++)
        {
            var at = 4 + (index * 12);
            var symbol = new MachineCodeSymbol(U32(section, at), U32(section, at + 4), U32(section, at + 8));

            if (symbol.FunctionIndex != (uint)index || symbol.Offset != next || symbol.Length == 0)
            {
                return 1013;
            }

            symbols[index] = symbol;
            next += symbol.Length;
        }

        return next == (ulong)codeLength ? 0 : 1017;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=B882A7
    // Broiler-Human:        PENDING
    private static int ReadEntries(ReadOnlySpan<byte> section, int units, out MachineCodeEntry[] entries)
    {
        entries = [];

        if (!TryCount(section, 8, exact: false, out var count) || count == 0)
        {
            return 1014;
        }

        entries = new MachineCodeEntry[count];
        var at = 4;

        for (var index = 0; index < count; index++)
        {
            if (section.Length - at < 8)
            {
                return 1015;
            }

            var unit = U32(section, at);
            var length = U32(section, at + 4);
            at += 8;

            if (length > (uint)(section.Length - at) || unit >= (uint)units)
            {
                return 1016;
            }

            entries[index] = new MachineCodeEntry(Encoding.UTF8.GetString(section.Slice(at, (int)length)), unit);
            at += (int)length;
        }

        return at == section.Length ? 0 : 1015;
    }

    /// <summary>Reads a leading count no array may be sized from until the bytes behind it are there.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A78CD8
    // Broiler-Falsified-If: a count is answered whose rows would not fit in the section's bytes
    // Broiler-Human:        PENDING
    private static bool TryCount(ReadOnlySpan<byte> section, uint bytesPerRow, bool exact, out int count)
    {
        count = 0;

        if (section.Length < 4)
        {
            return false;
        }

        var declared = U32(section, 0);
        var needed = 4 + ((ulong)declared * bytesPerRow);

        if (declared > MachineCodeFormat.CeilingRows ||
            (exact ? needed != (ulong)section.Length : needed > (ulong)section.Length))
        {
            return false;
        }

        count = (int)declared;
        return true;
    }
}
