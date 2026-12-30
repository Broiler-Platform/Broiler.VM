// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   8
// Annotated:        8/8
// Exempt:           7
// Human-reviewed:   0/8
// IP risk:          Low
// Security risk:    High
// Criteria:         1/1
// Resource impact:  0/10 max
// Unverified:       8
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.MachineCode;

// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0B18E4
// Broiler-Human:        PENDING
public static class MachineCodeFormat
{
    /// <summary>The magic bytes starting a machine code artifact: "BMC\0".</summary>
    public static System.ReadOnlySpan<byte> Magic => "BMC\0"u8;

    /// <summary>
    /// The one format version this profile reads.
    /// </summary>
    /// <remarks>
    /// Version 1's limits section did not carry the pattern an uninitialised binding holds, so code
    /// that tests for one read a zero as a value. No writer in this repository produced a version 1
    /// artifact its verifier admitted, and version 1 is refused rather than guessed at.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BA7B98
    // Broiler-Human:        PENDING
    public const uint FormatVersion = 2;

    /// <summary>The largest slab displacement, in slots, a scan-closed payload may name.</summary>
    /// <remarks>
    /// The executor gives every slab this many slots past the ones the program declares, so a
    /// displacement the composed scan admits stays inside storage the instance owns.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=E29AC0
    // Broiler-Falsified-If: the JavaScript scan admits a slab displacement of more slots than this
    // Broiler-Human:        PENDING
    public const int CeilingDisplacementSlots = 65_535 + 4_096 + 255;

    /// <summary>The most code units, constants or entries one artifact may declare.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2CD60A
    // Broiler-Human:        PENDING
    public const uint CeilingRows = 65_536;

    /// <summary>Section kinds in a machine code artifact.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=DB9D3C
    // Broiler-Human:        PENDING
    public enum SectionKind : uint
    {
        Header = 0,
        Limits = 1,
        Constants = 2,
        NativeCode = 3,
        NativeSymbols = 4,
        Entries = 5,
    }
}

/// <summary>Execution limits for a machine code artifact.</summary>
/// <param name="MaximumOperandStack">The operand-stack maximum of the program the code was emitted from.</param>
/// <param name="MaximumScopeSlots">The scope-slot maximum of that program.</param>
/// <param name="UninitialisedBits">The bits every binding slot holds before the program writes it.</param>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AA8E8A
// Broiler-Human:        PENDING
public readonly record struct MachineCodeLimits(uint MaximumOperandStack, uint MaximumScopeSlots, long UninitialisedBits);

/// <summary>One native symbol mapping a code unit index to its byte offset in the native code section.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=67C464
// Broiler-Human:        PENDING
public readonly record struct MachineCodeSymbol(uint FunctionIndex, uint Offset, uint Length);

/// <summary>One named entry point into the machine code artifact.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6DAAB4
// Broiler-Human:        PENDING
public readonly record struct MachineCodeEntry(string Name, uint FunctionIndex);
