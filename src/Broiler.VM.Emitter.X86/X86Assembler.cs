// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   33
// Annotated:        33/33
// Exempt:           25
// Human-reviewed:   0/33
// IP risk:          Low
// Security risk:    Critical
// Criteria:         13/13
// Resource impact:  2/10 max
// Unverified:       33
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
/// The memory operands it encodes are the frame's words, <c>[rbx + disp32]</c>, the context's, <c>[r12 + disp]</c>, and a
/// base register with a displacement. An instruction is handed over as its opcode bytes, with the register
/// field in <c>reg</c>, so an encoding can be read against the manual at the place it is used.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=582041
// Broiler-Falsified-If: a displacement is filled in with the way to any place but its label, or bytes are handed out with one that is not
// Broiler-Human:        PENDING
internal sealed class X86Assembler
{
    /// <summary>Where what is written is not instructions, for whoever reads the instructions again; or null where nobody will.</summary>
    internal X86Marks? Marks { get; init; }

    /// <summary>What follows is a table, until <see cref="Code"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=99C642
    // Broiler-Human:        PENDING
    internal void Table() => Marks?.Begin(count);

    /// <summary>What follows is instructions again.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=060219
    // Broiler-Human:        PENDING
    internal void Code() => Marks?.End(count);

    // The room code is written into, which is longer than the code: only what lies before `count` was ever written.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=A3AB38
    // Broiler-Human:        PENDING
    private byte[] bytes = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=71170F
    // Broiler-Human:        PENDING
    private int count;

    // How long the code can be at the most, and who pays for the room when it turns out to need all of that.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=8A7D57
    // Broiler-Human:        PENDING
    private int most;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=E05714
    // Broiler-Human:        PENDING
    private Predicate<ulong>? pays;

    // Per label where it is; or, while it is nowhere yet, minus one, or two less than minus the place of the last jump to it. Each such place holds where the one before it is, written the same
    // way, until the label is bound and all of them are filled in.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=511E33
    // Broiler-Human:        PENDING
    private int[] labels = new int[64];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=3B9C3D
    // Broiler-Human:        PENDING
    private int named;

    // Where the distance between two labels goes, once both are bound.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=8DCB01
    // Broiler-Human:        PENDING
    private readonly List<(int At, int Label, int From)> fixes = [];

    // The label of the first byte.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=27D3EA
    // Broiler-Human:        PENDING
    private const int Start = 0;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=73ECD4
    // Broiler-Human:        PENDING
    internal X86Assembler() => labels[Labels(1)] = 0;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=E53B05
    // Broiler-Human:        PENDING
    internal int Position => count;

    /// <summary>Whether more room was refused: what has been written since means nothing.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=30128B
    // Broiler-Human:        PENDING
    internal bool Refused { get; private set; }

    /// <summary>
    /// Makes room for three quarters of what the code can be at the most, which is nearly always enough, and for all of it once it is not and <paramref name="payer"/> agrees. Both are the program's to decide and nothing
    /// else's, so what a program is charged is the same each time.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=6F9B9C
    // Broiler-Human:        PENDING
    internal bool Room(int length, Predicate<ulong>? payer)
    {
        most = length;
        pays = payer;
        return Grow(length - (length / 4));
    }

    // The room is not cleared: nothing past the code is read, mapped or handed out.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=755CFD
    // Broiler-Falsified-If: memory is taken that was not paid for, or a byte that was never written leaves this class
    // Broiler-Human:        PENDING
    private bool Grow(int length)
    {
        if (pays is not null && !pays((ulong)length))
        {
            Refused = true;
            return false;
        }

        var larger = GC.AllocateUninitializedArray<byte>(length);
        bytes.AsSpan(0, count).CopyTo(larger);
        bytes = larger;
        return true;
    }

    /// <summary>Where the next <paramref name="length"/> bytes go.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=4C42E0
    // Broiler-Falsified-If: two instructions are given the same bytes while the room is not refused
    // Broiler-Human:        PENDING
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private Span<byte> Next(int length)
    {
        if (length > bytes.Length - count)
        {
            More(length);
        }

        var next = bytes.AsSpan(count, length);
        count += length;
        return next;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=AE3C02
    // Broiler-Human:        PENDING
    private void More(int length)
    {
        if (pays is null)
        {
            Grow(Math.Max(bytes.Length * 2, count + Math.Max(length, 256)));
            return;
        }

        if (!Refused && bytes.Length >= most)
        {
            throw new InvalidOperationException("an emission is longer than it can be");
        }

        // Refused, the rest is written over what there is, and nobody is given any of it.
        if (Refused || !Grow(most) || length > bytes.Length - count)
        {
            Refused = true;
            count = 0;

            if (length > bytes.Length)
            {
                bytes = new byte[256];
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=98A656
    // Broiler-Human:        PENDING
    internal int Label() => Labels(1);

    /// <summary>The first of so many new labels, whose numbers follow on each other.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=824FED
    // Broiler-Human:        PENDING
    internal int Labels(int many)
    {
        var first = named;
        named += many;

        if (named > labels.Length)
        {
            Array.Resize(ref labels, Math.Max(named, labels.Length * 2));
        }

        labels.AsSpan(first, many).Fill(-1);
        return first;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=F9C3D4
    // Broiler-Human:        PENDING
    internal void Bind(int label)
    {
        var link = labels[label];

        // What is refused is never read, and its jumps may have been written over.
        while (link < -1 && !Refused)
        {
            var at = -2 - link;
            var place = bytes.AsSpan(at, 4);
            link = System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(place);
            System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(place, count - (at + 4));
        }

        labels[label] = count;
    }

    /// <summary>
    /// Lets go of every label made since <see cref="Label"/> or <see cref="Labels"/> would have answered <paramref name="mark"/>: the code of a unit jumps nowhere into another's but to labels that
    /// are older than both.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=A8F785
    // Broiler-Falsified-If: a jump or a distance to a label let go of is still to be filled in
    // Broiler-Human:        PENDING
    internal void Release(int mark)
    {
        Settle();

        foreach (var label in labels.AsSpan(mark, named - mark))
        {
            if (label < -1 && !Refused)
            {
                throw new InvalidOperationException("the emitter branched to a label it never bound");
            }
        }

        foreach (var (_, label, from) in fixes)
        {
            if (label >= mark || from >= mark)
            {
                throw new InvalidOperationException("the emitter asked how far a label is that it never bound");
            }
        }

        named = mark;
    }

    /// <summary>What <see cref="Release"/> takes: the next label's number.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=ACCDDE
    // Broiler-Human:        PENDING
    internal int Mark => named;

    /// <summary>Where <paramref name="label"/> was bound.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=27A2DF
    // Broiler-Human:        PENDING
    internal int At(int label) => labels[label];

    // Fills in the distances whose labels are both bound.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=66ECB5
    // Broiler-Falsified-If: a distance filled in is not the one between its two labels
    // Broiler-Human:        PENDING
    private void Settle()
    {
        var kept = 0;

        for (var at = 0; at < fixes.Count; at++)
        {
            var (place, label, from) = fixes[at];

            if (labels[label] < 0 || labels[from] < 0)
            {
                fixes[kept++] = fixes[at];
            }
            else if (!Refused)
            {
                System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(place), labels[label] - labels[from]);
                Marks?.Places.Add((place, labels[label], labels[from]));
            }
        }

        fixes.RemoveRange(kept, fixes.Count - kept);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=BCA2A8
    // Broiler-Human:        PENDING
    internal void Raw(params ReadOnlySpan<byte> code)
    {
        code.CopyTo(Next(code.Length));
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=8BC7EC
    // Broiler-Human:        PENDING
    internal void Imm32(int value)
    {
        System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(Next(4), value);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=5B0B9A
    // Broiler-Human:        PENDING
    internal void Imm64(ulong value)
    {
        Imm32((int)(uint)value);
        Imm32((int)(uint)(value >> 32));
    }

    /// <summary>The instruction <paramref name="code"/> over <c>[rbx + slot * 8]</c>, with <paramref name="reg"/> in ModRM's register field.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C23EE3
    // Broiler-Falsified-If: the operand it encodes is not the eight bytes of that slot of the frame
    // Broiler-Human:        PENDING
    internal void Slot(int reg, int slot, params ReadOnlySpan<byte> code)
    {
        Raw(code);
        Displaced((reg << 3) | 3, checked(slot * 8));
    }

    /// <summary>The instruction <paramref name="code"/> over <c>[r12 + offset]</c>, the context's.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7335E6
    // Broiler-Falsified-If: the bytes address another offset from r12 than the one given
    // Broiler-Human:        PENDING
    internal void Context(int reg, int offset, params ReadOnlySpan<byte> code)
    {
        Raw(code);
        var small = offset is >= sbyte.MinValue and <= sbyte.MaxValue;
        Raw((byte)((small ? 0x44 : 0x84) | (reg << 3)), 0x24);
        Displacement(offset, small);
    }

    /// <summary>The instruction <paramref name="code"/> over <c>[base + disp]</c>, the base any register but <c>rsp</c> and <c>r12</c>, low bits only.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=5C52AE
    // Broiler-Falsified-If: the bytes address another register or displacement than the ones given
    // Broiler-Human:        PENDING
    internal void Memory(int reg, int address, int offset, params ReadOnlySpan<byte> code)
    {
        Raw(code);
        Displaced((reg << 3) | address, offset);
    }

    /// <summary>ModRM's byte with a displacement behind it, in one byte where it fits.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=7DF236
    // Broiler-Falsified-If: the displacement encoded is another than the one given
    // Broiler-Human:        PENDING
    private void Displaced(int fields, int offset)
    {
        var small = offset is >= sbyte.MinValue and <= sbyte.MaxValue;
        Next(1)[0] = (byte)((small ? 0x40 : 0x80) | fields);
        Displacement(offset, small);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=51FA32
    // Broiler-Human:        PENDING
    private void Displacement(int offset, bool small)
    {
        if (small)
        {
            Next(1)[0] = (byte)offset;
        }
        else
        {
            Imm32(offset);
        }
    }

    /// <summary>Four bytes that hold how far <paramref name="label"/> is from <paramref name="from"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=629584
    // Broiler-Falsified-If: the four bytes are not the distance between the two labels
    // Broiler-Human:        PENDING
    internal void Distance(int label, int from)
    {
        fixes.Add((count, label, from));
        Imm32(0);
    }

    /// <summary>Four bytes that hold <paramref name="label"/>'s offset in the whole code.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=3F8BED
    // Broiler-Falsified-If: the four bytes are not the label's offset from the first byte of the code
    // Broiler-Human:        PENDING
    internal void Offset(int label)
    {
        Distance(label, Start);
    }

    /// <summary>The displacement of an address relative to the instruction it ends.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A60ABB
    // Broiler-Falsified-If: the four bytes are not the distance from their own end to the label
    // Broiler-Human:        PENDING
    internal void Relative(int label) => Site(label);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=251749
    // Broiler-Human:        PENDING
    internal void Jump(int label)
    {
        Next(1)[0] = 0xE9;
        Site(label);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=712E83
    // Broiler-Human:        PENDING
    internal void Jump(X86Condition condition, int label)
    {
        Next(1)[0] = 0x0F;
        Next(1)[0] = (byte)(0x80 | (byte)condition);
        Site(label);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=410868
    // Broiler-Human:        PENDING
    internal void Align(int alignment)
    {
        while (count % alignment != 0)
        {
            Next(1)[0] = 0xCC;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=B4484E
    // Broiler-Falsified-If: it answers bytes in which some branch does not reach its label
    // Broiler-Human:        PENDING
    /// <summary>The code, every distance in it filled in. It is the first <see cref="Position"/> bytes of the room it was written into.</summary>
    internal byte[] Finish()
    {
        Release(0);
        Marks?.Finish(bytes);
        return bytes;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=C68338
    // Broiler-Human:        PENDING
    private void Site(int label)
    {
        var known = labels[label];

        if (known >= 0)
        {
            Imm32(known - (count + 4));
            return;
        }

        var at = count;
        Imm32(known);

        // The room may have been refused just now, and then nothing is where it was.
        labels[label] = Refused ? -1 : -2 - at;
    }
}
