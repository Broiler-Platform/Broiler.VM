// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;

namespace Broiler.VM.Emitter.X86;

/// <summary>The condition nibble of <c>jcc</c> and <c>setcc</c>.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
// Broiler-Human:        PENDING
internal enum X86Condition : byte
{
    Below = 0x2,
    AboveOrEqual = 0x3,
    Equal = 0x4,
    NotEqual = 0x5,
    BelowOrEqual = 0x6,
    Above = 0x7,
    Parity = 0xA,
    NoParity = 0xB,
    Less = 0xC,
    GreaterOrEqual = 0xD,
    LessOrEqual = 0xE,
    Greater = 0xF,
}

/// <summary>Bytes, labels and their displacements. Every branch is the 32-bit form.</summary>
/// <remarks>
/// Every memory operand it encodes is <c>[rbx + disp32]</c>, the frame's words. An instruction is handed
/// over as its opcode bytes, with the register field in <c>reg</c>, so an encoding can be read against the
/// manual at the place it is used.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=TBF
// Broiler-Falsified-If: a displacement is patched to any place but its label, or bytes are handed out with one unpatched
// Broiler-Human:        PENDING
internal sealed class X86Assembler
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private readonly List<byte> bytes = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private readonly List<int> labels = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private readonly List<(int At, int Label)> fixes = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal int Position => bytes.Count;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal int Label()
    {
        labels.Add(-1);
        return labels.Count - 1;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal void Bind(int label) => labels[label] = bytes.Count;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal void Raw(params ReadOnlySpan<byte> code)
    {
        foreach (var value in code)
        {
            bytes.Add(value);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal void Imm32(int value)
    {
        for (var shift = 0; shift < 32; shift += 8)
        {
            bytes.Add((byte)(value >> shift));
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal void Imm64(ulong value)
    {
        Imm32((int)(uint)value);
        Imm32((int)(uint)(value >> 32));
    }

    /// <summary>The instruction <paramref name="code"/> over <c>[rbx + slot * 8]</c>, with <paramref name="reg"/> in ModRM's register field.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: the operand it encodes is not the eight bytes of that slot of the frame
    // Broiler-Human:        PENDING
    internal void Slot(int reg, int slot, params ReadOnlySpan<byte> code)
    {
        Raw(code);
        bytes.Add((byte)(0x83 | (reg << 3)));
        Imm32(checked(slot * 8));
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal void Jump(int label)
    {
        bytes.Add(0xE9);
        Site(label);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal void Jump(X86Condition condition, int label)
    {
        bytes.Add(0x0F);
        bytes.Add((byte)(0x80 | (byte)condition));
        Site(label);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal void Align(int alignment)
    {
        while (bytes.Count % alignment != 0)
        {
            bytes.Add(0xCC);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=TBF
    // Broiler-Falsified-If: it answers bytes in which some branch does not reach its label
    // Broiler-Human:        PENDING
    internal byte[] Finish()
    {
        var code = bytes.ToArray();

        foreach (var (at, label) in fixes)
        {
            var target = labels[label];

            if (target < 0)
            {
                throw new InvalidOperationException("the emitter branched to a label it never bound");
            }

            System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(code.AsSpan(at), target - (at + 4));
        }

        return code;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private void Site(int label)
    {
        fixes.Add((bytes.Count, label));
        Imm32(0);
    }
}
