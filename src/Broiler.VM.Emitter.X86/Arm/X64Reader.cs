// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   17
// Annotated:        17/17
// Exempt:           90
// Human-reviewed:   0/17
// IP risk:          Low
// Security risk:    High
// Criteria:         6/6
// Resource impact:  0/10 max
// Unverified:       17
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Buffers.Binary;

namespace Broiler.VM.Emitter.X86;

/// <summary>What an instruction of the x86-64 emission does.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C27752
// Broiler-Human:        PENDING
internal enum X64Op : byte
{
    None,

    // Two operands, the first of which is written, and flags.
    Add, Or, And, Sub, Xor, Cmp, Test,

    // One operand, and flags.
    Inc, Dec, Neg, Not, Shl, Shr, Sar, Rol, Ror,

    Mov, Swap, Lea, ZeroExtend, SignExtend, SetIf, MoveIf,
    SetBit, ClearBit, FlipBit, LowestBit, HighestBit,
    Multiply, Divide, DivideSigned, SignInto,

    Jump, JumpIf, JumpTo, Call, CallOut, Return, Push, Pop, Halt, Pad,

    // Vectors: the whole of one, its low number, its low bits.
    Load, Store, LoadLow, StoreLow, LoadHigh, StoreHigh, FromWord, ToWord, JoinLow, Copy,
    AddF, SubF, MulF, DivF, SqrtF, MinF, MaxF, CompareF, AndV, AndNotV, OrV, XorV,
    ConvertF, FromInteger, ToInteger, RoundToInteger,
}

/// <summary>One instruction as it stands in the emission.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8BC85A
// Broiler-Human:        PENDING
internal struct X64Instruction
{
    internal X64Op Op;

    /// <summary>The bytes an operand has: 1, 2, 4 or 8.</summary>
    internal byte Size;

    /// <summary>The bytes the other operand has, where it has not as many.</summary>
    internal byte From;

    /// <summary>The condition of an instruction that has one, as the processor numbers it.</summary>
    internal byte Condition;

    /// <summary>The register named by itself: what is written, but for a store.</summary>
    internal sbyte Register;

    /// <summary>The other register, or minus one where the other operand is memory or a constant.</summary>
    internal sbyte Other;

    /// <summary>The other operand's memory: a register or minus one, and the one added times the scale or minus one.</summary>
    internal sbyte Base, Index;

    internal byte Scale;

    /// <summary>Whether the operand that is written is <see cref="Other"/>, or the memory, and not <see cref="Register"/>.</summary>
    internal bool Into;

    /// <summary>Whether a constant takes the place of <see cref="Register"/>.</summary>
    internal bool HasConstant;

    /// <summary>Whether the constant is where something lies in the code, which another rendering has elsewhere.</summary>
    internal bool Place;

    /// <summary>Whether that is so of <see cref="Offset"/>, over a register that holds where the code begins.</summary>
    internal bool OffsetPlace;

    internal int Offset;

    internal long Constant;

    /// <summary>Where a jump, a call or an address goes, in the emission.</summary>
    internal int Target;

    /// <summary>Where the instruction begins, and where the next one does.</summary>
    internal int Start, End;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A85CFA
    // Broiler-Human:        PENDING
    internal readonly bool Memory => Base >= 0;
}

/// <summary>Reads the instructions the x86-64 emitter writes, and no others.</summary>
/// <remarks>
/// <b>It is a list and not a disassembler.</b> An encoding that is not here is answered as no instruction, and then the program has no arm64 form. So what the emitter begins to write tomorrow is refused by name until somebody
/// has said here and in the renderer what it means.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=596881
// Broiler-Human:        PENDING
internal static class X64Reader
{
    /// <summary>Reads the instruction at <paramref name="at"/>, or answers false.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=65E49D
    // Broiler-Falsified-If: bytes are read as an instruction other than the one a disassembler reads there
    // Broiler-Human:        PENDING
    internal static bool TryRead(ReadOnlySpan<byte> code, int at, out X64Instruction ins)
    {
        ins = default;
        ins.Start = at;
        ins.Register = ins.Other = ins.Base = ins.Index = -1;
        ins.Target = -1;

        // The longest instruction has fifteen bytes; what lies behind the end reads as nothing.
        Span<byte> window = stackalloc byte[24];
        window.Clear();
        code.Slice(at, Math.Min(code.Length - at, 16)).CopyTo(window);

        var reader = new Reader(window);

        if (!reader.Read(ref ins) || reader.At > code.Length - at)
        {
            return false;
        }

        ins.End = at + reader.At;

        if (ins.Target >= 0 || ins.Op is X64Op.Jump or X64Op.JumpIf or X64Op.Call)
        {
            ins.Target = ins.End + (int)ins.Constant;
        }

        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=22FC84
    // Broiler-Human:        PENDING
    private ref struct Reader(ReadOnlySpan<byte> code)
    {
        private readonly ReadOnlySpan<byte> code = code;

        internal int At;

        private bool wide, narrow, named;

        // The high bits a prefix adds to a register's number: the one in the byte's middle, the one added, the one at its end.
        private int middle, added, end;

        private byte repeat;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A4B040
        // Broiler-Human:        PENDING
        private byte Next() => code[At++];

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=ED3909
        // Broiler-Human:        PENDING
        private int Next32()
        {
            var value = BinaryPrimitives.ReadInt32LittleEndian(code[At..]);
            At += 4;
            return value;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E7CEB9
        // Broiler-Human:        PENDING
        private readonly byte Word => (byte)(wide ? 8 : narrow ? 2 : 4);

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=65DF80
        // Broiler-Falsified-If: bytes are read as an instruction other than the one a disassembler reads there
        // Broiler-Human:        PENDING
        internal bool Read(ref X64Instruction ins)
        {
            while (code[At] is 0x66 or 0xF2 or 0xF3)
            {
                var prefix = Next();

                if (prefix == 0x66)
                {
                    narrow = true;
                }
                else
                {
                    repeat = prefix;
                }
            }

            if (code[At] is >= 0x40 and <= 0x4F)
            {
                var rex = Next();
                named = true;
                wide = (rex & 8) != 0;
                middle = (rex & 4) << 1;
                added = (rex & 2) << 2;
                end = (rex & 1) << 3;
            }

            var opcode = Next();
            return opcode == 0x0F ? Two(ref ins) : repeat == 0 && One(opcode, ref ins);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=8E68DD
        // Broiler-Falsified-If: an opcode or a prefix the emitter does not write is read as one it does
        // Broiler-Human:        PENDING
        private bool One(byte opcode, ref X64Instruction ins)
        {
            if (opcode < 0x40 && (opcode & 7) < 6)
            {
                // Eight operations over the same six shapes.
                if (Arithmetic(opcode >> 3) is not { } op)
                {
                    return false;
                }

                ins.Op = op;
                ins.Size = (opcode & 1) == 0 ? (byte)1 : Word;

                if ((opcode & 7) >= 4)
                {
                    // The first register and a constant.
                    ins.Other = 0;
                    ins.Into = true;
                    return Constant(ref ins, (opcode & 1) == 0 ? 1 : 4);
                }

                ins.Into = (opcode & 2) == 0;
                return Operands(ref ins) && Bytes(ins);
            }

            switch (opcode)
            {
                case >= 0x50 and <= 0x57:
                    ins.Op = X64Op.Push;
                    ins.Register = (sbyte)((opcode & 7) | end);
                    return true;

                case >= 0x58 and <= 0x5F:
                    ins.Op = X64Op.Pop;
                    ins.Register = (sbyte)((opcode & 7) | end);
                    return true;

                case 0x63:
                    ins.Op = X64Op.SignExtend;
                    ins.Size = Word;
                    ins.From = 4;
                    return Operands(ref ins);

                case 0x69 or 0x6B:
                    ins.Op = X64Op.Multiply;
                    ins.Size = Word;
                    return Operands(ref ins) && Constant(ref ins, opcode == 0x6B ? 1 : 4);

                case 0x80 or 0x81 or 0x83:
                    ins.Size = opcode == 0x80 ? (byte)1 : Word;
                    ins.Into = true;

                    if (!Operands(ref ins) || Arithmetic(ins.Register & 7) is not { } op)
                    {
                        return false;
                    }

                    ins.Op = op;
                    return Constant(ref ins, opcode == 0x81 ? narrow ? 2 : 4 : 1) && Bytes(ins);

                case 0x84 or 0x85:
                    ins.Op = X64Op.Test;
                    ins.Size = opcode == 0x84 ? (byte)1 : Word;
                    ins.Into = true;
                    return Operands(ref ins) && Bytes(ins);

                case 0x88 or 0x89 or 0x8A or 0x8B:
                    ins.Op = X64Op.Mov;
                    ins.Size = (opcode & 1) == 0 ? (byte)1 : Word;
                    ins.Into = opcode < 0x8A;
                    return Operands(ref ins) && Bytes(ins);

                case 0x8D:
                    ins.Op = X64Op.Lea;
                    ins.Size = Word;
                    return Operands(ref ins) && (ins.Memory || ins.Target >= 0);

                case >= 0x91 and <= 0x97:
                    // The first register for another.
                    ins.Op = X64Op.Swap;
                    ins.Size = Word;
                    ins.Register = 0;
                    ins.Other = (sbyte)((opcode & 7) | end);
                    return ins.Size >= 4;

                case 0x99:
                    ins.Op = X64Op.SignInto;
                    ins.Size = Word;
                    return true;

                case 0xA8 or 0xA9:
                    ins.Op = X64Op.Test;
                    ins.Size = opcode == 0xA8 ? (byte)1 : Word;
                    ins.Other = 0;
                    ins.Into = true;
                    return Constant(ref ins, opcode == 0xA8 ? 1 : 4);

                case >= 0xB0 and <= 0xB7:
                    ins.Op = X64Op.Mov;
                    ins.Size = 1;
                    ins.Into = true;
                    ins.Other = (sbyte)((opcode & 7) | end);
                    return Constant(ref ins, 1) && Bytes(ins);

                case >= 0xB8 and <= 0xBF:
                    ins.Op = X64Op.Mov;
                    ins.Size = Word;
                    ins.Into = true;
                    ins.Other = (sbyte)((opcode & 7) | end);

                    if (wide)
                    {
                        ins.HasConstant = true;
                        ins.Constant = BinaryPrimitives.ReadInt64LittleEndian(code[At..]);
                        At += 8;
                        return true;
                    }

                    return Constant(ref ins, 4);

                case 0xC0 or 0xC1 or 0xD1 or 0xD3:
                    ins.Size = opcode == 0xC0 ? (byte)1 : Word;
                    ins.Into = true;

                    if (!Operands(ref ins) || ins.Memory || ins.Size < 4)
                    {
                        return false;
                    }

                    ins.Op = (ins.Register & 7) switch
                    {
                        0 => X64Op.Rol, 1 => X64Op.Ror, 4 => X64Op.Shl, 5 => X64Op.Shr, 7 => X64Op.Sar, _ => X64Op.None,
                    };

                    // By the low byte of the second register, by one, or by a constant.
                    ins.Register = 1;
                    ins.HasConstant = opcode != 0xD3;
                    ins.Constant = opcode == 0xD1 ? 1 : 0;
                    return ins.Op != X64Op.None && (opcode is 0xD1 or 0xD3 || Constant(ref ins, 1));

                case 0xC3:
                    ins.Op = X64Op.Return;
                    return true;

                case 0xC6 or 0xC7:
                    ins.Op = X64Op.Mov;
                    ins.Size = opcode == 0xC6 ? (byte)1 : Word;
                    ins.Into = true;
                    return Operands(ref ins) && (ins.Register & 7) == 0 && Constant(ref ins, opcode == 0xC6 ? 1 : narrow ? 2 : 4) && Bytes(ins);

                case 0xCC:
                    ins.Op = X64Op.Pad;
                    return true;

                case 0xE8 or 0xE9:
                    ins.Op = opcode == 0xE8 ? X64Op.Call : X64Op.Jump;
                    ins.Constant = Next32();
                    return true;

                case 0xF6 or 0xF7:
                    ins.Size = opcode == 0xF6 ? (byte)1 : Word;
                    ins.Into = true;

                    if (!Operands(ref ins))
                    {
                        return false;
                    }

                    ins.Op = (ins.Register & 7) switch
                    {
                        0 => X64Op.Test, 2 => X64Op.Not, 3 => X64Op.Neg, 6 => X64Op.Divide, 7 => X64Op.DivideSigned, _ => X64Op.None,
                    };

                    if (ins.Op == X64Op.Test)
                    {
                        return Constant(ref ins, opcode == 0xF6 ? 1 : narrow ? 2 : 4) && Bytes(ins);
                    }

                    return ins.Op != X64Op.None && ins.Size >= 4;

                case 0xFF:
                    ins.Size = Word;
                    ins.Into = true;

                    if (!Operands(ref ins))
                    {
                        return false;
                    }

                    ins.Op = (ins.Register & 7) switch
                    {
                        0 => X64Op.Inc, 1 => X64Op.Dec, 2 => X64Op.CallOut, 4 => X64Op.JumpTo, _ => X64Op.None,
                    };

                    // A call through a register would be one whose callee is not known to be a routine of the runtime's.
                    return ins.Op != X64Op.None && ins.Size >= 4 && (ins.Op != X64Op.CallOut || ins.Memory);

                default:
                    return false;
            }
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=429115
        // Broiler-Falsified-If: an opcode or a prefix the emitter does not write is read as one it does
        // Broiler-Human:        PENDING
        private bool Two(ref X64Instruction ins)
        {
            var opcode = Next();

            switch (opcode)
            {
                case 0x0B:
                    ins.Op = X64Op.Halt;
                    return true;

                case >= 0x80 and <= 0x8F:
                    ins.Op = X64Op.JumpIf;
                    ins.Condition = (byte)(opcode & 15);
                    ins.Constant = Next32();
                    return true;

                case >= 0x90 and <= 0x9F:
                    ins.Op = X64Op.SetIf;
                    ins.Condition = (byte)(opcode & 15);
                    ins.Size = 1;
                    ins.Into = true;
                    ins.HasConstant = true;
                    return Operands(ref ins) && !ins.Memory && Bytes(ins);

                case >= 0x40 and <= 0x4F:
                    ins.Op = X64Op.MoveIf;
                    ins.Condition = (byte)(opcode & 15);
                    ins.Size = Word;
                    return ins.Size >= 4 && Operands(ref ins);

                case 0xAF:
                    ins.Op = X64Op.Multiply;
                    ins.Size = Word;
                    return ins.Size >= 4 && Operands(ref ins);

                case 0xB6 or 0xB7 or 0xBE or 0xBF:
                    ins.Op = opcode < 0xB8 ? X64Op.ZeroExtend : X64Op.SignExtend;
                    ins.Size = Word;
                    ins.From = (byte)((opcode & 1) == 0 ? 1 : 2);
                    return ins.Size >= 4 && Operands(ref ins) && (ins.From != 1 || ins.Other < 4 || ins.Other > 7 || named);

                case 0xBA:
                    ins.Size = Word;
                    ins.Into = true;

                    if (!Operands(ref ins) || ins.Memory || ins.Size < 4)
                    {
                        return false;
                    }

                    ins.Op = (ins.Register & 7) switch
                    {
                        5 => X64Op.SetBit, 6 => X64Op.ClearBit, 7 => X64Op.FlipBit, _ => X64Op.None,
                    };

                    return ins.Op != X64Op.None && Constant(ref ins, 1);

                case 0xBC or 0xBD when repeat == 0:
                    ins.Op = opcode == 0xBC ? X64Op.LowestBit : X64Op.HighestBit;
                    ins.Size = Word;
                    return ins.Size >= 4 && Operands(ref ins);

                default:
                    return Vector(opcode, ref ins);
            }
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=908CFF
        // Broiler-Falsified-If: an opcode or a prefix the emitter does not write is read as one it does
        // Broiler-Human:        PENDING
        private bool Vector(byte opcode, ref X64Instruction ins)
        {
            // A double has the one prefix and a single the other; without one of them it is a whole vector.
            var number = repeat == 0xF2 ? (byte)8 : repeat == 0xF3 ? (byte)4 : (byte)0;
            ins.Size = number;

            if (number == 0)
            {
                (ins.Op, ins.Into) = (opcode, narrow) switch
                {
                    (0x10 or 0x28, _) => (X64Op.Load, false),
                    (0x11 or 0x29, _) => (X64Op.Store, true),
                    (0x16, true) => (X64Op.LoadHigh, false),
                    (0x17, true) => (X64Op.StoreHigh, true),
                    (0x2E, _) => (X64Op.CompareF, false),
                    (0x54, _) => (X64Op.AndV, false),
                    (0x55, _) => (X64Op.AndNotV, false),
                    (0x56, _) => (X64Op.OrV, false),
                    (0x57, _) => (X64Op.XorV, false),
                    (0x6C, true) => (X64Op.JoinLow, false),
                    (0x6E, true) => (X64Op.FromWord, false),
                    (0x7E, true) => (X64Op.ToWord, true),
                    (0xD6, true) => (X64Op.StoreLow, true),
                    _ => (X64Op.None, false),
                };

                ins.Size = ins.Op switch
                {
                    X64Op.CompareF => narrow ? (byte)8 : (byte)4,
                    X64Op.FromWord or X64Op.ToWord => wide ? (byte)8 : (byte)4,
                    X64Op.LoadHigh or X64Op.StoreHigh or X64Op.StoreLow => 8,
                    _ => 16,
                };

                if (ins.Op == X64Op.None || !Operands(ref ins))
                {
                    return false;
                }

                if (ins.Op is X64Op.Load or X64Op.Store && !ins.Memory)
                {
                    // One whole vector to another.
                    ins.Op = X64Op.Copy;
                }

                return ins.Op is not (X64Op.LoadHigh or X64Op.StoreHigh or X64Op.StoreLow) || ins.Memory;
            }

            switch (opcode)
            {
                case 0x10 or 0x11:
                    ins.Op = opcode == 0x10 ? X64Op.LoadLow : X64Op.StoreLow;
                    ins.Into = opcode == 0x11;
                    return Operands(ref ins) && ins.Memory;

                case 0x7E when number == 4:
                    // The low half of a vector or eight bytes, with nothing above.
                    ins.Op = X64Op.LoadLow;
                    ins.Size = 8;
                    return Operands(ref ins) && ins.Memory;

                case 0x2A:
                    ins.Op = X64Op.FromInteger;
                    ins.From = wide ? (byte)8 : (byte)4;
                    return Operands(ref ins);

                case 0x2C or 0x2D:
                    ins.Op = opcode == 0x2C ? X64Op.ToInteger : X64Op.RoundToInteger;
                    ins.From = number;
                    ins.Size = wide ? (byte)8 : (byte)4;
                    return Operands(ref ins);

                case 0x5A:
                    ins.Op = X64Op.ConvertF;
                    return Operands(ref ins);
            }

            ins.Op = opcode switch
            {
                0x51 => X64Op.SqrtF, 0x58 => X64Op.AddF, 0x59 => X64Op.MulF, 0x5C => X64Op.SubF, 0x5D => X64Op.MinF, 0x5E => X64Op.DivF, 0x5F => X64Op.MaxF, _ => X64Op.None,
            };

            return ins.Op != X64Op.None && Operands(ref ins);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F98169
        // Broiler-Human:        PENDING
        private static X64Op? Arithmetic(int number) => number switch
        {
            0 => X64Op.Add, 1 => X64Op.Or, 4 => X64Op.And, 5 => X64Op.Sub, 6 => X64Op.Xor, 7 => X64Op.Cmp, _ => null,
        };

        // Four registers have a second byte that can be named where no prefix says otherwise. The emitter names none of those.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2D1DC3
        // Broiler-Human:        PENDING
        private readonly bool Bytes(in X64Instruction ins) =>
            ins.Size != 1 || named || ((ins.HasConstant || ins.Register is < 4 or > 7) && (ins.Memory || ins.Other is < 4 or > 7));

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C65BA6
        // Broiler-Human:        PENDING
        private bool Constant(ref X64Instruction ins, int length)
        {
            ins.HasConstant = true;

            switch (length)
            {
                case 1:
                    ins.Constant = (sbyte)Next();
                    return true;

                case 2:
                    ins.Constant = BinaryPrimitives.ReadInt16LittleEndian(code[At..]);
                    At += 2;
                    return true;

                default:
                    ins.Constant = Next32();
                    return true;
            }
        }

        // The two operands of most instructions: a register, and a register or memory.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=BBE558
        // Broiler-Falsified-If: a register, a base, an index or an offset is read otherwise than the processor reads it
        // Broiler-Human:        PENDING
        private bool Operands(ref X64Instruction ins)
        {
            var fields = Next();
            var kind = fields >> 6;
            ins.Register = (sbyte)(((fields >> 3) & 7) | middle);

            if (kind == 3)
            {
                ins.Other = (sbyte)((fields & 7) | end);
                return true;
            }

            var from = fields & 7;
            ins.Scale = 1;

            if (from == 4)
            {
                var more = Next();
                from = more & 7;

                if ((((more >> 3) & 7) | added) is var index and not 4)
                {
                    ins.Index = (sbyte)index;
                    ins.Scale = (byte)(1 << (more >> 6));
                }

                if (from == 5 && kind == 0)
                {
                    return false;
                }
            }
            else if (from == 5 && kind == 0)
            {
                // Where something lies as seen from the next instruction. Only its address is ever taken.
                ins.Constant = Next32();
                ins.Target = 0;
                return true;
            }

            ins.Base = (sbyte)(from | end);
            ins.Offset = kind switch { 0 => 0, 1 => (sbyte)Next(), _ => Next32() };
            return true;
        }
    }
}
