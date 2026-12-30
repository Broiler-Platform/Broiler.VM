// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   68
// Annotated:        68/68
// Exempt:           25
// Human-reviewed:   0/68
// IP risk:          Low
// Security risk:    High
// Criteria:         5/5
// Resource impact:  0/10 max
// Unverified:       68
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Numerics;

namespace Broiler.VM.Emitter.X86;

/// <summary>The conditions of an arm64 instruction, as the processor numbers them.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3099D3
// Broiler-Human:        PENDING
internal enum ArmCondition : byte
{
    Equal, NotEqual, CarrySet, CarryClear, Minus, Plus, Overflow, NoOverflow, Higher, LowerOrSame, GreaterOrEqual, Less, Greater, LessOrEqual, Always,
}

/// <summary>Writes arm64 instructions, each of which is four bytes, by what they do.</summary>
/// <remarks>Every encoding stands here once, beside the name the architecture gives it. A register is its number; thirty-one is the zero register, or the stack pointer where the architecture says so.</remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E08818
// Broiler-Human:        PENDING
internal sealed class ArmAssembler
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AAC459
    // Broiler-Human:        PENDING
    internal const int Zero = 31, Stack = 31, Link = 30, Frame = 29;

    private readonly Predicate<ulong>? pays;

    private byte[] bytes;

    private int count;

    private readonly List<(int At, int Label, Reach Reach)> open = [];

    private readonly int[] labels;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=961C03
    // Broiler-Human:        PENDING
    private enum Reach : byte
    {
        // A branch of twenty-six bits, one of nineteen, an address of twenty-one, one by pages.
        Far, Near, Address, Page,
    }

    /// <summary>Makes room for <paramref name="length"/> bytes, which is paid for by <paramref name="pays"/>, and for so many labels.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=566D22
    // Broiler-Human:        PENDING
    internal ArmAssembler(int length, int labels, Predicate<ulong>? pays)
    {
        this.pays = pays;
        this.labels = new int[labels];
        Array.Fill(this.labels, -1);
        Refused = pays is not null && !pays((ulong)length);
        bytes = Refused ? [] : GC.AllocateUninitializedArray<byte>(length);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E53B05
    // Broiler-Human:        PENDING
    internal int Position => count;

    /// <summary>Whether more room was refused: what has been written since means nothing.</summary>
    internal bool Refused { get; private set; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F5664E
    // Broiler-Human:        PENDING
    internal byte[] Room => bytes;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=476831
    // Broiler-Human:        PENDING
    internal void Word(uint value)
    {
        if (count + 4 > bytes.Length && !Grow())
        {
            count = 0;
            return;
        }

        BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(count), value);
        count += 4;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FE9B02
    // Broiler-Human:        PENDING
    private bool Grow()
    {
        var length = Math.Max(checked(bytes.Length * 2), 256);

        if (Refused || (pays is not null && !pays((ulong)length)))
        {
            Refused = true;
            return false;
        }

        Array.Resize(ref bytes, length);
        return true;
    }

    // ---- places ------------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=946914
    // Broiler-Human:        PENDING
    internal void Bind(int label) => labels[label] = count;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=27A2DF
    // Broiler-Human:        PENDING
    internal int At(int label) => labels[label];

    /// <summary>Fills in every branch and address, all of whose labels are bound by now, or answers false where one is out of its reach.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=93EF39
    // Broiler-Falsified-If: a branch or an address goes anywhere but to its label, or one out of its reach is written
    // Broiler-Human:        PENDING
    internal bool Finish()
    {
        foreach (var (at, label, reach) in open)
        {
            var to = labels[label];
            var distance = to - at;
            var place = bytes.AsSpan(at);

            if (to < 0)
            {
                return false;
            }

            var word = BinaryPrimitives.ReadUInt32LittleEndian(place);

            switch (reach)
            {
                case Reach.Far when distance is >= -(1 << 27) and < 1 << 27:
                    word |= ((uint)distance >> 2) & 0x3FF_FFFF;
                    break;

                case Reach.Near when distance is >= -(1 << 20) and < 1 << 20:
                    word |= (((uint)distance >> 2) & 0x7_FFFF) << 5;
                    break;

                case Reach.Address when distance is >= -(1 << 20) and < 1 << 20:
                    word |= (((uint)distance & 3) << 29) | ((((uint)distance >> 2) & 0x7_FFFF) << 5);
                    break;

                case Reach.Page:
                    // Code is mapped at the beginning of a page, so what a place is within its page is known here.
                    var pages = (to >> 12) - (at >> 12);
                    word |= (((uint)pages & 3) << 29) | ((((uint)pages >> 2) & 0x7_FFFF) << 5);
                    var rest = BinaryPrimitives.ReadUInt32LittleEndian(place[4..]);
                    BinaryPrimitives.WriteUInt32LittleEndian(place[4..], rest | (((uint)to & 0xFFF) << 10));
                    break;

                default:
                    return false;
            }

            BinaryPrimitives.WriteUInt32LittleEndian(place, word);
        }

        open.Clear();
        return true;
    }

    /// <summary>Writes a word over one already written.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E136D1
    // Broiler-Human:        PENDING
    internal void Set(int at, int value) => BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(at), value);

    /// <summary>Puts a constant into the two moves at <paramref name="at"/> that make one of thirty-two bits.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F3510E
    // Broiler-Human:        PENDING
    internal void Patch(int at, uint value)
    {
        var place = bytes.AsSpan(at);
        BinaryPrimitives.WriteUInt32LittleEndian(place, BinaryPrimitives.ReadUInt32LittleEndian(place) | ((value & 0xFFFF) << 5));
        BinaryPrimitives.WriteUInt32LittleEndian(place[4..], BinaryPrimitives.ReadUInt32LittleEndian(place[4..]) | ((value >> 16) << 5));
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DA927E
    // Broiler-Human:        PENDING
    private void Reaches(int label, Reach reach) => open.Add((count, label, reach));

    // ---- branches ----------------------------------------------------------------------------------

    /// <summary>b label</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9C89C2
    // Broiler-Human:        PENDING
    internal void Branch(int label)
    {
        Reaches(label, Reach.Far);
        Word(0x1400_0000);
    }

    /// <summary>bl label</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=20D231
    // Broiler-Human:        PENDING
    internal void BranchLink(int label)
    {
        Reaches(label, Reach.Far);
        Word(0x9400_0000);
    }

    /// <summary>b.condition label, by way of a jump that reaches farther where the label may lie far away.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4073DD
    // Broiler-Human:        PENDING
    internal void Branch(ArmCondition condition, int label, bool far)
    {
        if (far)
        {
            Word(0x5400_0040 | (uint)Not(condition));
            Branch(label);
            return;
        }

        Reaches(label, Reach.Near);
        Word(0x5400_0000 | (uint)condition);
    }

    /// <summary>b.condition over the next <paramref name="words"/> instructions</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A37855
    // Broiler-Human:        PENDING
    internal void Skip(ArmCondition condition, int words) => Word(0x5400_0000 | ((uint)(words + 1) << 5) | (uint)condition);

    /// <summary>br n</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F10836
    // Broiler-Human:        PENDING
    internal void BranchTo(int n) => Word(0xD61F_0000 | N(n));

    /// <summary>blr n</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=AB0AD9
    // Broiler-Human:        PENDING
    internal void BranchLinkTo(int n) => Word(0xD63F_0000 | N(n));

    /// <summary>ret</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A4FCDB
    // Broiler-Human:        PENDING
    internal void Return() => Word(0xD65F_03C0);

    /// <summary>udf #0</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=90A0D1
    // Broiler-Human:        PENDING
    internal void Undefined() => Word(0);

    /// <summary>adr d, label; or by pages where it may lie farther away.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=37E826
    // Broiler-Human:        PENDING
    internal void Address(int d, int label, bool far)
    {
        Reaches(label, far ? Reach.Page : Reach.Address);
        Word((far ? 0x9000_0000 : 0x1000_0000) | (uint)d);

        if (far)
        {
            Word(0x9100_0000 | N(d) | (uint)d);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=5A20D2
    // Broiler-Human:        PENDING
    internal static ArmCondition Not(ArmCondition condition) => (ArmCondition)((int)condition ^ 1);

    // ---- whole numbers -----------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9D4EA8
    // Broiler-Human:        PENDING
    private static uint Wide(bool wide) => wide ? 0x8000_0000 : 0;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=609632
    // Broiler-Human:        PENDING
    private static uint N(int n) => (uint)n << 5;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9A2998
    // Broiler-Human:        PENDING
    private static uint M(int m) => (uint)m << 16;

    /// <summary>d = value, in as few instructions as there are moves for it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=43BC74
    // Broiler-Falsified-If: the register holds any other bits than the value
    // Broiler-Human:        PENDING
    internal void Constant(int d, long value)
    {
        var bits = (ulong)value;

        if (bits <= uint.MaxValue && Logical(value, true, out var single) && bits > 0xFFFF && (bits & 0xFFFF) != 0)
        {
            Word(0xB200_0000 | single | N(Zero) | (uint)d);                                                 // orr d, xzr, #value
            return;
        }

        int zeros = 0, ones = 0;

        for (var part = 0; part < 4; part++)
        {
            var piece = (ushort)(bits >> (part * 16));
            zeros += piece == 0 ? 1 : 0;
            ones += piece == 0xFFFF ? 1 : 0;
        }

        var inverted = ones > zeros;
        var first = true;

        for (var part = 0; part < 4; part++)
        {
            var piece = (ushort)(bits >> (part * 16));

            if (piece == (inverted ? 0xFFFF : 0))
            {
                continue;
            }

            var opcode = !first ? 0xF280_0000 : inverted ? 0x9280_0000 : 0xD280_0000;                       // movk, movn, movz
            Word(opcode | ((uint)part << 21) | ((uint)(ushort)(first && inverted ? ~piece : piece) << 5) | (uint)d);
            first = false;
        }

        if (first)
        {
            Word((inverted ? 0x9280_0000 : 0xD280_0000) | (uint)d);
        }
    }

    /// <summary>add or sub d, n, #value, with flags where <paramref name="flags"/> says so: whether the value has such a form.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F8D414
    // Broiler-Human:        PENDING
    internal bool AddConstant(bool wide, bool flags, int d, int n, long value)
    {
        var subtract = value < 0;
        var size = subtract ? 0UL - (ulong)value : (ulong)value;

        // A flag that says a carry is not the same after taking away what is less than nothing.
        if (size > 0xFFF && ((size & 0xFFF) != 0 || size > 0xFF_FFFF))
        {
            return false;
        }

        var shifted = size > 0xFFF;
        Word(Wide(wide) | 0x1100_0000 | (subtract ? 0x4000_0000u : 0) | (flags ? 0x2000_0000u : 0) | (shifted ? 0x40_0000u : 0) |
            ((uint)(shifted ? size >> 12 : size) << 10) | N(n) | (uint)d);
        return true;
    }

    /// <summary>subs d, n, #value for a value from nothing to 4095, shifted by twelve bits or not.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1A727B
    // Broiler-Human:        PENDING
    internal bool TakeConstant(bool wide, int d, int n, long value)
    {
        if (value < 0 || (value > 0xFFF && ((value & 0xFFF) != 0 || value > 0xFF_FFFF)))
        {
            return false;
        }

        var shifted = value > 0xFFF;
        Word(Wide(wide) | 0x7100_0000 | (shifted ? 0x40_0000u : 0) | ((uint)(shifted ? value >> 12 : value) << 10) | N(n) | (uint)d);
        return true;
    }

    /// <summary>add, adds, sub, subs d, n, m, lsl #shift</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E0D4AB
    // Broiler-Human:        PENDING
    internal void Add(bool wide, bool subtract, bool flags, int d, int n, int m, int shift = 0) =>
        Word(Wide(wide) | 0x0B00_0000 | (subtract ? 0x4000_0000u : 0) | (flags ? 0x2000_0000u : 0) | M(m) | ((uint)shift << 10) | N(n) | (uint)d);

    /// <summary>and 0, orr 1, eor 2, ands 3 d, n, m; the second operand's bits turned round where <paramref name="inverted"/> says so.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F205C2
    // Broiler-Human:        PENDING
    internal void Logic(bool wide, int operation, int d, int n, int m, bool inverted = false) =>
        Word(Wide(wide) | 0x0A00_0000 | ((uint)operation << 29) | (inverted ? 0x20_0000u : 0) | M(m) | N(n) | (uint)d);

    /// <summary>The same with a constant: whether it has such a form.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=685AB5
    // Broiler-Human:        PENDING
    internal bool LogicConstant(bool wide, int operation, int d, int n, long value)
    {
        if (!Logical(value, wide, out var fields))
        {
            return false;
        }

        Word(Wide(wide) | 0x1200_0000 | ((uint)operation << 29) | fields | N(n) | (uint)d);
        return true;
    }

    /// <summary>mov d, m</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3D3192
    // Broiler-Human:        PENDING
    internal void Move(bool wide, int d, int m) => Logic(wide, 1, d, Zero, m);

    /// <summary>lsl 0, lsr 1, asr 2, ror 3 d, n, m</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=520444
    // Broiler-Human:        PENDING
    internal void Shift(bool wide, int operation, int d, int n, int m) => Word(Wide(wide) | 0x1AC0_2000 | ((uint)operation << 10) | M(m) | N(n) | (uint)d);

    /// <summary>The same by a constant.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=78515F
    // Broiler-Human:        PENDING
    internal void Shift(bool wide, int operation, int d, int n, uint by)
    {
        var top = wide ? 63u : 31u;
        var size = wide ? 0x8040_0000u : 0;
        by &= top;

        Word(operation switch
        {
            0 => 0x5300_0000 | size | (((0 - by) & top) << 16) | ((top - by) << 10),                        // ubfm
            1 => 0x5300_0000 | size | (by << 16) | (top << 10),
            2 => 0x1300_0000 | size | (by << 16) | (top << 10),                                             // sbfm
            _ => 0x1380_0000 | size | M(n) | (by << 10),                                                    // extr
        } | N(n) | (uint)d);
    }

    /// <summary>bfi d, n, #0, #bits: the low bits of one register over another's</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7D08D8
    // Broiler-Human:        PENDING
    internal void InsertLow(int d, int n, int bits) => Word(0xB340_0000 | ((uint)(bits - 1) << 10) | N(n) | (uint)d);

    /// <summary>uxtb or uxth, sxtb, sxth or sxtw d, n</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FF537F
    // Broiler-Human:        PENDING
    internal void Extend(bool wide, bool signed, int bits, int d, int n) =>
        Word((signed ? (wide ? 0x9340_0000 : 0x1300_0000) : 0x5300_0000) | ((uint)(bits - 1) << 10) | N(n) | (uint)d);

    /// <summary>mul d, n, m</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9D9808
    // Broiler-Human:        PENDING
    internal void Multiply(bool wide, int d, int n, int m) => Word(Wide(wide) | 0x1B00_7C00 | M(m) | N(n) | (uint)d);

    /// <summary>msub d, n, m, a: a - n * m</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=ACAAED
    // Broiler-Human:        PENDING
    internal void MultiplyTake(bool wide, int d, int n, int m, int a) => Word(Wide(wide) | 0x1B00_8000 | M(m) | ((uint)a << 10) | N(n) | (uint)d);

    /// <summary>udiv or sdiv d, n, m</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CBD4B0
    // Broiler-Human:        PENDING
    internal void Divide(bool wide, bool signed, int d, int n, int m) => Word(Wide(wide) | (signed ? 0x1AC0_0C00u : 0x1AC0_0800) | M(m) | N(n) | (uint)d);

    /// <summary>rbit d, n</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=5402C3
    // Broiler-Human:        PENDING
    internal void ReverseBits(bool wide, int d, int n) => Word(Wide(wide) | (wide ? 0x5AC0_0000u : 0x5AC0_0000) | N(n) | (uint)d);

    /// <summary>clz d, n</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9CE6E7
    // Broiler-Human:        PENDING
    internal void LeadingZeros(bool wide, int d, int n) => Word(Wide(wide) | 0x5AC0_1000 | N(n) | (uint)d);

    /// <summary>csel d, n, m, condition</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2D7228
    // Broiler-Human:        PENDING
    internal void Select(bool wide, ArmCondition condition, int d, int n, int m) => Word(Wide(wide) | 0x1A80_0000 | M(m) | ((uint)condition << 12) | N(n) | (uint)d);

    /// <summary>cset d, condition</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6AEC21
    // Broiler-Human:        PENDING
    internal void SetIf(ArmCondition condition, int d) => Word(0x1A9F_07E0 | ((uint)Not(condition) << 12) | (uint)d);

    /// <summary>csinc d, n, wzr, not condition: d is n, or one where the condition holds</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9083E5
    // Broiler-Human:        PENDING
    internal void OrOneIf(ArmCondition condition, int d, int n) => Word(0x1A9F_0400 | ((uint)Not(condition) << 12) | N(n) | (uint)d);

    // ---- memory ------------------------------------------------------------------------------------

    /// <summary>
    /// Loads or stores 1, 2, 4, 8 or, for a vector, 16 bytes at a register and an offset: whether the offset has such a form.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=E93A6A
    // Broiler-Falsified-If: an offset the form cannot hold is written as though it could
    // Broiler-Human:        PENDING
    internal bool Memory(bool load, bool vector, int bytes, int t, int n, int offset)
    {
        var size = (uint)BitOperations.Log2((uint)bytes);
        var kind = vector ? 0x0400_0000u | (size == 4 ? (load ? 0x00C0_0000u : 0x0080_0000) : load ? 0x0040_0000u : 0) : load ? 0x0040_0000u : 0;
        var top = (size & 3) << 30;

        if (offset >= 0 && offset % bytes == 0 && offset / bytes < 4096)
        {
            Word(top | 0x3900_0000 | kind | ((uint)(offset / bytes) << 10) | N(n) | (uint)t);               // ldr t, [n, #offset]
            return true;
        }

        if (offset is >= -256 and < 256)
        {
            Word(top | 0x3800_0000 | kind | (((uint)offset & 0x1FF) << 12) | N(n) | (uint)t);               // ldur t, [n, #offset]
            return true;
        }

        return false;
    }

    /// <summary>The same at a register and another times the size, or times one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=41F04A
    // Broiler-Falsified-If: an offset the form cannot hold is written as though it could
    // Broiler-Human:        PENDING
    internal void Memory(bool load, bool vector, int bytes, int t, int n, int m, bool scaled)
    {
        var size = (uint)BitOperations.Log2((uint)bytes);
        var kind = vector ? 0x0400_0000u | (size == 4 ? (load ? 0x00C0_0000u : 0x0080_0000) : load ? 0x0040_0000u : 0) : load ? 0x0040_0000u : 0;
        Word(((size & 3) << 30) | 0x3820_6800 | kind | M(m) | (scaled ? 0x1000u : 0) | N(n) | (uint)t);
    }

    /// <summary>Loads 1, 2 or 4 bytes with their sign: ldrsb, ldrsh, ldrsw t, [n]</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E683FF
    // Broiler-Human:        PENDING
    internal bool LoadSigned(bool wide, int bytes, int t, int n, int offset)
    {
        var size = (uint)BitOperations.Log2((uint)bytes);

        if (offset < 0 || offset % bytes != 0 || offset / bytes >= 4096)
        {
            if (offset is not (>= -256 and < 256))
            {
                return false;
            }

            Word((size << 30) | 0x3800_0000 | (wide ? 0x0080_0000u : 0x00C0_0000) | (((uint)offset & 0x1FF) << 12) | N(n) | (uint)t);
            return true;
        }

        Word((size << 30) | 0x3900_0000 | (wide ? 0x0080_0000u : 0x00C0_0000) | ((uint)(offset / bytes) << 10) | N(n) | (uint)t);
        return true;
    }

    /// <summary>str t, [n, #-8]!</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=38F10D
    // Broiler-Human:        PENDING
    internal void Push(int t, int n) => Word(0xF81F_8C00 | N(n) | (uint)t);

    /// <summary>ldr t, [n], #8</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FD902B
    // Broiler-Human:        PENDING
    internal void Pop(int t, int n) => Word(0xF840_8400 | N(n) | (uint)t);

    // ---- vectors -----------------------------------------------------------------------------------

    // The bits that say a number has eight bytes and not four.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=51EE2E
    // Broiler-Human:        PENDING
    private static uint Double(bool wide) => wide ? 0x0040_0000u : 0;

    /// <summary>fmul 0, fdiv 1, fadd 2, fsub 3 d, n, m</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FACE51
    // Broiler-Human:        PENDING
    internal void Number(bool wide, int operation, int d, int n, int m) => Word(0x1E20_0800 | Double(wide) | ((uint)operation << 12) | M(m) | N(n) | (uint)d);

    /// <summary>fmov 0, fabs 1, fneg 2, fsqrt 3, or frintn 8, frintz 11 d, n</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=72D86E
    // Broiler-Human:        PENDING
    internal void Number(bool wide, int operation, int d, int n) => Word(0x1E20_4000 | Double(wide) | ((uint)operation << 15) | N(n) | (uint)d);

    /// <summary>fcvt d, n: from the one size to the other</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BD6533
    // Broiler-Human:        PENDING
    internal void Convert(bool toDouble, int d, int n) => Word((toDouble ? 0x1E22_C000u : 0x1E62_4000) | N(n) | (uint)d);

    /// <summary>fcmp n, m</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=49C62B
    // Broiler-Human:        PENDING
    internal void Compare(bool wide, int n, int m) => Word(0x1E20_2000 | Double(wide) | M(m) | N(n));

    /// <summary>fcsel d, n, m, condition</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=927A92
    // Broiler-Human:        PENDING
    internal void SelectNumber(bool wide, ArmCondition condition, int d, int n, int m) =>
        Word(0x1E20_0C00 | Double(wide) | M(m) | ((uint)condition << 12) | N(n) | (uint)d);

    /// <summary>scvtf d, n: a number of a whole number</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=254BF3
    // Broiler-Human:        PENDING
    internal void FromInteger(bool wide, bool from64, int d, int n) => Word(Wide(from64) | 0x1E22_0000 | Double(wide) | N(n) | (uint)d);

    /// <summary>fcvtzs d, n: a whole number of a number</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E67A18
    // Broiler-Human:        PENDING
    internal void ToInteger(bool wide, bool to64, int d, int n) => Word(Wide(to64) | 0x1E38_0000 | Double(wide) | N(n) | (uint)d);

    /// <summary>fmov d, n: the bits of a general register</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A93439
    // Broiler-Human:        PENDING
    internal void FromWord(bool wide, int d, int n) => Word((wide ? 0x9E67_0000u : 0x1E27_0000) | N(n) | (uint)d);

    /// <summary>fmov d, n: the bits of a vector's low number</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0DA88B
    // Broiler-Human:        PENDING
    internal void ToWord(bool wide, int d, int n) => Word((wide ? 0x9E66_0000u : 0x1E26_0000) | N(n) | (uint)d);

    /// <summary>and 0, bic 1, orr 2, eor 4 d.16b, n.16b, m.16b</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1F7860
    // Broiler-Human:        PENDING
    internal void Vector(int operation, int d, int n, int m) =>
        Word((operation == 4 ? 0x6E20_1C00u : 0x4E20_1C00) | ((uint)(operation & 3) << 22) | M(m) | N(n) | (uint)d);

    /// <summary>movi d.2d, #0</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=04246C
    // Broiler-Human:        PENDING
    internal void NoBits(int d) => Word(0x6F00_E400 | (uint)d);

    /// <summary>mov d.d[to], n.d[0]</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0E4A83
    // Broiler-Human:        PENDING
    internal void Half(int d, int to, int n) => Word(0x6E00_0400 | (to == 0 ? 0x0008_0000u : 0x0018_0000) | N(n) | (uint)d);

    /// <summary>mov d.d[1], [n]: ld1 {d.d}[1], [n], and st1 the other way</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=085BCE
    // Broiler-Human:        PENDING
    internal void HighHalf(bool load, int t, int n) => Word((load ? 0x4D40_8400u : 0x4D00_8400) | N(n) | (uint)t);

    /// <summary>
    /// The fields of a constant that a logical instruction can hold: a run of ones, turned round in an element of 2, 4, 8, 16, 32 or 64 bits that is repeated.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=30602E
    // Broiler-Falsified-If: a constant is given fields that stand for another
    // Broiler-Human:        PENDING
    internal static bool Logical(long value, bool wide, out uint fields)
    {
        fields = 0;
        var bits = wide ? (ulong)value : (uint)value | ((ulong)(uint)value << 32);

        if (bits is 0 or ulong.MaxValue)
        {
            return false;
        }

        var size = 64;

        while (size > 2 && (bits & Ones(size / 2)) == ((bits >> (size / 2)) & Ones(size / 2)))
        {
            size /= 2;
        }

        var element = bits & Ones(size);
        var ones = BitOperations.PopCount(element);

        // Turned until its ones are at the bottom and nowhere else.
        for (var turn = 0; turn < size; turn++)
        {
            var turned = ((element >> turn) | (element << (size - turn))) & Ones(size);

            if (turned == Ones(ones))
            {
                var rotation = (size - turn) % size;
                var length = size == 64 ? 0u : (uint)(~(size * 2 - 1) & 0x3F);
                fields = (size == 64 ? 0x40_0000u : 0) | ((uint)rotation << 16) | ((length | (uint)(ones - 1)) << 10);
                return true;
            }
        }

        return false;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D2BD9F
    // Broiler-Human:        PENDING
    private static ulong Ones(int many) => many == 64 ? ulong.MaxValue : (1UL << many) - 1;
}
