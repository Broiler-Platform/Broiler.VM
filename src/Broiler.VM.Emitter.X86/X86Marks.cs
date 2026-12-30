// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           4
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;

namespace Broiler.VM.Emitter.X86;

/// <summary>What of an emission is no instruction, and what in it says where something else lies: what the bytes alone do not tell whoever renders them for another processor.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=61AA31
// Broiler-Human:        PENDING
internal sealed class X86Marks
{
    private byte[] bytes = [];

    private int from;

    /// <summary>The tables, one behind the other.</summary>
    internal List<(int From, int To)> Tables { get; } = [];

    /// <summary>The four bytes at each place hold how far one offset is from another, which is the first byte of the code in an instruction. They are in the order they lie in once the code is finished.</summary>
    internal List<(int At, int To, int From)> Places { get; } = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=EB67C2
    // Broiler-Human:        PENDING
    internal void Begin(int at) => from = at;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C7ACD4
    // Broiler-Human:        PENDING
    internal void End(int at) => Tables.Add((from, at));

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9D0A02
    // Broiler-Human:        PENDING
    internal void Finish(byte[] code)
    {
        bytes = code;
        Places.Sort();
    }

    /// <summary>The four bytes at a place, as they are.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9F5CC8
    // Broiler-Human:        PENDING
    internal int Word(int at) => System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(at));
}
