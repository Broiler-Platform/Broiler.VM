// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   19
// Annotated:        19/19
// Exempt:           20
// Human-reviewed:   0/19
// IP risk:          Low
// Security risk:    Critical
// Criteria:         8/8
// Resource impact:  2/10 max
// Unverified:       19
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;

namespace Broiler.VM.Emitter.X86;

/// <summary>The condition nibble of <c>jcc</c> and <c>setcc</c>.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=68F3DE
// Broiler-Human:        PENDING
internal enum X86Condition : byte
{
    Overflow = 0x0,
    Below = 0x2,
    AboveOrEqual = 0x3,
    Equal = 0x4,
    NotEqual = 0x5,
    BelowOrEqual = 0x6,
    Above = 0x7,
    Sign = 0x8,
    NoSign = 0x9,
    Parity = 0xA,
    NoParity = 0xB,
    Less = 0xC,
    GreaterOrEqual = 0xD,
    LessOrEqual = 0xE,
    Greater = 0xF,
}

/// <summary>Bytes, labels and their displacements. Every branch is the 32-bit form.</summary>
/// <remarks>
/// The memory operands it encodes are the frame's words, <c>[rbx + disp32]</c>, the context's, <c>[r12 + disp32]</c>, and a
/// base register with a displacement. An instruction is handed over as its opcode bytes, with the register
/// field in <c>reg</c>, so an encoding can be read against the manual at the place it is used.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=582041
// Broiler-Falsified-If: a displacement is patched to any place but its label, or bytes are handed out with one unpatched
// Broiler-Human:        PENDING
internal sealed class X86Assembler
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=E84697
    // Broiler-Human:        PENDING
    private readonly List<byte> bytes = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=CA1AA8
    // Broiler-Human:        PENDING
    private readonly List<int> labels = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=8DCB01
    // Broiler-Human:        PENDING
    // Where a label's place goes: how far it is from there, or, with an origin, from that label.
    private readonly List<(int At, int Label, int From)> fixes = [];

    private int start = -1;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2E8918
    // Broiler-Human:        PENDING
    internal int Position => bytes.Count;

    /// <summary>Makes room for code no longer than <paramref name="length"/> at once, so that writing it allocates that and no more.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=2; Fingerprint=64DCF4
    // Broiler-Human:        PENDING
    internal void Room(int length) => bytes.EnsureCapacity(length);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=BCA66F
    // Broiler-Human:        PENDING
    internal int Label()
    {
        labels.Add(-1);
        return labels.Count - 1;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=CD6B67
    // Broiler-Human:        PENDING
    internal void Bind(int label) => labels[label] = bytes.Count;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=1BFC99
    // Broiler-Human:        PENDING
    internal void Raw(params ReadOnlySpan<byte> code)
    {
        foreach (var value in code)
        {
            bytes.Add(value);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=5A4573
    // Broiler-Human:        PENDING
    internal void Imm32(int value)
    {
        for (var shift = 0; shift < 32; shift += 8)
        {
            bytes.Add((byte)(value >> shift));
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=5B0B9A
    // Broiler-Human:        PENDING
    internal void Imm64(ulong value)
    {
        Imm32((int)(uint)value);
        Imm32((int)(uint)(value >> 32));
    }

    /// <summary>The instruction <paramref name="code"/> over <c>[rbx + slot * 8]</c>, with <paramref name="reg"/> in ModRM's register field.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=23DAD2
    // Broiler-Falsified-If: the operand it encodes is not the eight bytes of that slot of the frame
    // Broiler-Human:        PENDING
    internal void Slot(int reg, int slot, params ReadOnlySpan<byte> code)
    {
        Raw(code);
        bytes.Add((byte)(0x83 | (reg << 3)));
        Imm32(checked(slot * 8));
    }

    /// <summary>The instruction <paramref name="code"/> over <c>[r12 + offset]</c>, the context's.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6FB761
    // Broiler-Falsified-If: the bytes address another offset from r12 than the one given
    // Broiler-Human:        PENDING
    internal void Context(int reg, int offset, params ReadOnlySpan<byte> code)
    {
        Raw(code);
        bytes.Add((byte)(0x84 | (reg << 3)));
        bytes.Add(0x24);
        Imm32(offset);
    }

    /// <summary>The instruction <paramref name="code"/> over <c>[base + disp32]</c>, the base any register but <c>rsp</c> and <c>r12</c>, low bits only.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=33D765
    // Broiler-Falsified-If: the bytes address another register or displacement than the ones given
    // Broiler-Human:        PENDING
    internal void Memory(int reg, int address, int offset, params ReadOnlySpan<byte> code)
    {
        Raw(code);
        bytes.Add((byte)(0x80 | (reg << 3) | address));
        Imm32(offset);
    }

    /// <summary>Four bytes that hold how far <paramref name="label"/> is from <paramref name="from"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=874C20
    // Broiler-Falsified-If: the four bytes are not the distance between the two labels
    // Broiler-Human:        PENDING
    internal void Distance(int label, int from)
    {
        fixes.Add((bytes.Count, label, from));
        Imm32(0);
    }

    /// <summary>Four bytes that hold <paramref name="label"/>'s offset in the whole code.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7524A1
    // Broiler-Falsified-If: the four bytes are not the label's offset from the first byte of the code
    // Broiler-Human:        PENDING
    internal void Offset(int label)
    {
        if (start < 0)
        {
            start = Label();
            labels[start] = 0;
        }

        Distance(label, start);
    }

    /// <summary>The displacement of an address relative to the instruction it ends.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A60ABB
    // Broiler-Falsified-If: the four bytes are not the distance from their own end to the label
    // Broiler-Human:        PENDING
    internal void Relative(int label) => Site(label);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=030BA2
    // Broiler-Human:        PENDING
    internal void Jump(int label)
    {
        bytes.Add(0xE9);
        Site(label);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=AD6C51
    // Broiler-Human:        PENDING
    internal void Jump(X86Condition condition, int label)
    {
        bytes.Add(0x0F);
        bytes.Add((byte)(0x80 | (byte)condition));
        Site(label);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=49A2D6
    // Broiler-Human:        PENDING
    internal void Align(int alignment)
    {
        while (bytes.Count % alignment != 0)
        {
            bytes.Add(0xCC);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=1A4681
    // Broiler-Falsified-If: it answers bytes in which some branch does not reach its label
    // Broiler-Human:        PENDING
    internal byte[] Finish()
    {
        var code = bytes.ToArray();

        foreach (var (at, label, from) in fixes)
        {
            var target = labels[label];

            if (target < 0)
            {
                throw new InvalidOperationException("the emitter branched to a label it never bound");
            }

            System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(code.AsSpan(at), target - (from < 0 ? at + 4 : labels[from]));
        }

        return code;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=3953BF
    // Broiler-Human:        PENDING
    private void Site(int label)
    {
        fixes.Add((bytes.Count, label, -1));
        Imm32(0);
    }
}
