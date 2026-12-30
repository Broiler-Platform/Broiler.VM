// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   50
// Annotated:        50/50
// Exempt:           27
// Human-reviewed:   0/50
// IP risk:          Low
// Security risk:    High
// Criteria:         20/20
// Resource impact:  0/10 max
// Unverified:       50
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Broiler.VM.Emitter.X86;

/// <summary>Renders the x86-64 emission of a program as arm64 code, an instruction at a time.</summary>
/// <remarks>
/// <para>
/// <b>What an operation of the bytecode comes to is said once</b>, by the x86-64 emitter. Here is only what each machine instruction it writes comes to on another machine, and there are a hundred or so of those. An instruction
/// without a rule, or one used in a way the rules do not cover, ends the rendering, and the program has no arm64 form.
/// </para>
/// <para>
/// <b>Registers.</b> Each register stands for one: the argument registers of the System V convention for the arm64 convention's, so that a call out needs nothing moved, and those a callee keeps for such as a callee keeps.
/// The x86-64 stack pointer is <c>x28</c> and lies in a piece of the machine's stack set aside on entry, because an arm64 stack pointer has to stay on a multiple of sixteen bytes and the emission pushes eight. <c>x16</c>,
/// <c>x17</c>, <c>x11</c>, <c>x12</c> and three vectors are the renderer's own. <c>x18</c>, which Windows and Apple's systems keep for themselves, is never named.
/// </para>
/// <para>
/// <b>Flags.</b> An x86-64 instruction sets flags whether or not anybody looks; an arm64 one only where it is asked to, and what a condition means differs with what set them. So it is worked out first where flags are looked
/// at and which kind of instruction set them, over every way there.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D6B643
// Broiler-Human:        PENDING
internal sealed class ArmRenderer
{
    /// <summary>What the entering routine sets aside of the machine's stack for what the emission pushes, and for the runtime's shadow of its arguments.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F66F30
    // Broiler-Human:        PENDING
    private const int Aside = 512;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=307AF9
    // Broiler-Human:        PENDING
    private const int Address = 16, Value = 17, Third = 11, Fourth = 12;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3C2A61
    // Broiler-Human:        PENDING
    private const int V29 = 29, V30 = 30, V31 = 31;

    // rax, rcx, rdx, rbx, rsp, rbp, rsi, rdi, r8 to r15.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4A9F93
    // Broiler-Human:        PENDING
    private static ReadOnlySpan<byte> Registers => [8, 3, 2, 19, 28, 29, 1, 0, 4, 5, 9, 10, 20, 21, 22, 23];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6D24BB
    // Broiler-Human:        PENDING
    private const int Rax = 8, Rdx = 2, Rsp = 28;

    /// <summary>What set the flags last, which decides what a condition is here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1CBBC3
    // Broiler-Human:        PENDING
    [Flags]
    private enum Source : byte
    {
        Nothing = 0,

        // A comparison or a difference; a sum; one of those that says nothing of a carry; bits put together; a comparison of bytes; one of numbers.
        Difference = 1, Sum = 2, Step = 4, Bits = 8, Narrow = 16, Number = 32,

        // Nothing that can be known: another's code, or the outside.
        Unknown = 64,
    }

    private readonly X64Instruction[] all;

    // Per offset in the emission, the instruction that begins there, or minus one.
    private readonly int[] starts;

    // Per instruction, what may have set the flags last where it begins.
    private readonly Source[] states;

    // Per instruction, whether its flags are looked at behind it.
    private readonly bool[] looked;

    // Per instruction, the vectors whose high half may be looked at behind it. The emission's instructions on one number leave that half as it was, and an arm64 one makes it nothing.
    private readonly ushort[] halves;

    private readonly bool[] called;

    private readonly bool[] reached;

    private readonly bool[] jumped;

    private readonly X86Marks marks;

    private readonly ArmAssembler asm;

    private readonly int length;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D954DE
    // Broiler-Human:        PENDING
    private ArmRenderer(X64Instruction[] all, int[] starts, X86Marks marks, int length, Predicate<ulong>? pays)
    {
        this.all = all;
        this.starts = starts;
        this.marks = marks;
        this.length = length;
        states = new Source[all.Length];
        halves = new ushort[all.Length];
        looked = new bool[all.Length];
        called = new bool[all.Length];
        reached = new bool[all.Length];
        jumped = new bool[all.Length];

        // A label per instruction, one more per instruction that is called, and one for the first byte.
        asm = new ArmAssembler(checked(length + (length / 2) + 256), (all.Length * 2) + 1, pays);
        asm.Bind(Beginning);
    }

    /// <summary>Renders <paramref name="code"/>, or answers null: with a reason where it cannot be, and without one where <paramref name="pays"/> refused.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DC5044
    // Broiler-Falsified-If: a program is rendered though one of its instructions has no rule, or the code rendered of one emission differs from one time to the next
    // Broiler-Human:        PENDING
    internal static X86Code? Render(X86Code code, X86Marks marks, Predicate<ulong>? pays, out string? reason)
    {
        var bytes = code.Bytes;
        reason = null;

        // What is kept for an instruction while it is rendered, over instructions as short as they may be on the average.
        if (pays is not null && !pays((ulong)bytes.Length * 40))
        {
            return null;
        }

        if (Read(bytes, marks, out var starts, out var stopped) is not { } all)
        {
            reason = $"an instruction of the emission is none the arm64 renderer knows: {Convert.ToHexString(bytes.Slice(stopped, Math.Min(bytes.Length - stopped, 8)))} at {stopped}";
            return null;
        }

        var renderer = new ArmRenderer(all, starts, marks, bytes.Length, pays);
        renderer.Known(code);
        renderer.Looked();
        reason = renderer.Write();

        if (reason is not null || renderer.asm.Refused)
        {
            return null;
        }

        return renderer.Placed(code, out reason);
    }

    // ---- reading -----------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2C27E4
    // Broiler-Falsified-If: an instruction is read across a table, or a jump into the middle of one is let through
    // Broiler-Human:        PENDING
    private static X64Instruction[]? Read(ReadOnlySpan<byte> bytes, X86Marks marks, out int[] starts, out int stopped)
    {
        var all = new List<X64Instruction>(bytes.Length / 4);
        starts = new int[bytes.Length + 1];
        Array.Fill(starts, -1);
        var table = 0;
        var place = 0;
        stopped = 0;

        for (var at = 0; at < bytes.Length;)
        {
            stopped = at;

            if (table < marks.Tables.Count && marks.Tables[table].From == at)
            {
                starts[at] = all.Count;
                all.Add(new X64Instruction { Op = X64Op.None, Start = at, End = marks.Tables[table].To, Target = table, Register = -1, Other = -1, Base = -1, Index = -1 });
                at = marks.Tables[table++].To;
                continue;
            }

            if (!X64Reader.TryRead(bytes, at, out var ins) || (table < marks.Tables.Count && ins.End > marks.Tables[table].From))
            {
                return null;
            }

            // A constant that says where something lies.
            while (place < marks.Places.Count && marks.Places[place].At < ins.Start)
            {
                place++;
            }

            if (place < marks.Places.Count && marks.Places[place].At < ins.End)
            {
                if (marks.Places[place].From != 0)
                {
                    return null;
                }

                // The offset lies before the constant, which has one byte in the only instruction that has both and a place in the offset.
                ins.OffsetPlace = ins.Memory && marks.Places[place].At == ins.End - (ins.HasConstant ? 5 : 4) && marks.Word(marks.Places[place].At) == ins.Offset;
                ins.Place = !ins.OffsetPlace;

                if (ins.Place && (!ins.HasConstant || marks.Places[place].At != ins.End - 4))
                {
                    return null;
                }

                ins.Target = marks.Places[place].To;
            }

            starts[at] = all.Count;
            all.Add(ins);
            at = ins.End;
        }

        foreach (ref readonly var ins in CollectionsMarshal.AsSpan(all))
        {
            if (ins.Target >= 0 && ins.Op != X64Op.None && ((uint)ins.Target >= (uint)starts.Length || (starts[ins.Target] < 0 && !ins.OffsetPlace)))
            {
                stopped = ins.Start;
                return null;
            }
        }

        return [.. all];
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F15623
    // Broiler-Human:        PENDING
    private int To(in X64Instruction ins) => starts[ins.Target];

    // ---- flags and halves --------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2D3E3B
    // Broiler-Human:        PENDING
    private static bool Sets(in X64Instruction ins, out Source source)
    {
        source = ins.Op switch
        {
            X64Op.Add => Source.Sum,
            X64Op.Neg => Source.Difference,
            X64Op.Sub or X64Op.Cmp => ins.Size < 4 ? Source.Narrow : Source.Difference,
            X64Op.Inc or X64Op.Dec => Source.Step,
            X64Op.And or X64Op.Or or X64Op.Xor or X64Op.Test => Source.Bits,
            X64Op.Shl or X64Op.Shr or X64Op.Sar or X64Op.LowestBit or X64Op.HighestBit => Source.Bits,
            X64Op.CompareF => Source.Number,
            X64Op.Multiply or X64Op.Divide or X64Op.DivideSigned or X64Op.SetBit or X64Op.ClearBit or X64Op.FlipBit or X64Op.Rol or X64Op.Ror or X64Op.CallOut => Source.Unknown,
            _ => Source.Nothing,
        };
        return source != Source.Nothing;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C99749
    // Broiler-Human:        PENDING
    private static bool Looks(in X64Instruction ins) => ins.Op is X64Op.JumpIf or X64Op.SetIf or X64Op.MoveIf;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DA6059
    // Broiler-Human:        PENDING
    private static bool Ends(in X64Instruction ins) => ins.Op is X64Op.Jump or X64Op.JumpTo or X64Op.Return or X64Op.Halt or X64Op.None;

    // Goes over every way through the code from every place it is entered, until nothing new is known anywhere.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D0BB3A
    // Broiler-Falsified-If: flags or a place are reached by a way the emission has and this does not follow
    // Broiler-Human:        PENDING
    private void Known(X86Code code)
    {
        var work = new Stack<int>();

        void Reach(int index, Source state)
        {
            var known = states[index];
            var joined = known | state;

            if (reached[index] && joined == known)
            {
                return;
            }

            reached[index] = true;
            states[index] = joined;
            work.Push(index);
        }

        const Source outside = Source.Unknown;

        void Enter(int offset)
        {
            if (offset >= 0 && offset < length && starts[offset] >= 0)
            {
                Reach(starts[offset], outside);
                jumped[starts[offset]] = true;
            }
        }

        Enter(0);

        foreach (var unit in code.Units)
        {
            Enter(unit);
        }

        foreach (var many in (int[]?[])[.. code.Entries, .. code.Steps, code.Fronts, code.Stubs])
        {
            foreach (var offset in many ?? [])
            {
                Enter(offset);
            }
        }

        foreach (var (_, to, _) in marks.Places)
        {
            Enter(to);
        }

        while (work.TryPop(out var index))
        {
            ref readonly var ins = ref all[index];
            var state = Sets(in ins, out var source) ? source : states[index];

            switch (ins.Op)
            {
                case X64Op.Jump or X64Op.JumpIf:
                    jumped[To(in ins)] = true;
                    Reach(To(in ins), state);
                    break;

                case X64Op.Call:
                    called[To(in ins)] = true;
                    Reach(To(in ins), state);
                    var callee = Callee(To(in ins));

                    if (!callee.Sites.Contains(index))
                    {
                        callee.Sites.Add(index);
                    }

                    foreach (var end in callee.Returns)
                    {
                        if (reached[end])
                        {
                            Reach(index + 1, states[end]);
                        }
                    }

                    continue;

                case X64Op.Return:
                    foreach (var routine in routines.Values)
                    {
                        if (routine.Returns.Contains(index))
                        {
                            foreach (var site in routine.Sites)
                            {
                                Reach(site + 1, state);
                            }
                        }
                    }

                    break;

                case X64Op.Lea when ins.Target >= 0 && !ins.OffsetPlace:
                    // An address that is handed on, and jumped to from anywhere.
                    if (all[To(in ins)].Op != X64Op.None)
                    {
                        jumped[To(in ins)] = true;
                        Reach(To(in ins), outside);
                    }

                    break;
            }

            if (!Ends(in ins) && index + 1 < all.Length)
            {
                Reach(index + 1, state);
            }
        }
    }

    /// <summary>A routine within the emission: where it returns, and what calls it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=83A33A
    // Broiler-Human:        PENDING
    private sealed class Routine
    {
        internal HashSet<int> Returns { get; } = [];

        internal List<int> Sites { get; } = [];

        /// <summary>What it calls, and how much it pushes itself.</summary>
        internal HashSet<int> Calls { get; } = [];

        internal int Own { get; set; }

        internal int Pushed { get; set; } = -1;
    }

    private readonly Dictionary<int, Routine> routines = [];

    // How much a routine and the ones it calls push at the most. One that called itself would have no such number.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=3212C2
    // Broiler-Falsified-If: what a chain of routines pushes at the most is more than this answers
    // Broiler-Human:        PENDING
    private int Pushed(Routine routine, int depth)
    {
        if (routine.Pushed >= 0)
        {
            return routine.Pushed;
        }

        var deepest = 0;

        foreach (var callee in routine.Calls)
        {
            deepest = depth > 16 ? Aside : Math.Max(deepest, Pushed(Callee(callee), depth + 1));
        }

        return routine.Pushed = 8 + routine.Own + deepest;
    }

    // The routine that begins at an instruction, whose returns are those there is a way to without one.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B71B3E
    // Broiler-Human:        PENDING
    private Routine Callee(int begin)
    {
        if (routines.TryGetValue(begin, out var known))
        {
            return known;
        }

        var routine = routines[begin] = new Routine();
        var seen = new HashSet<int>();
        var work = new Stack<int>([begin]);

        while (work.TryPop(out var index))
        {
            if (index >= all.Length || !seen.Add(index))
            {
                continue;
            }

            ref readonly var ins = ref all[index];

            switch (ins.Op)
            {
                case X64Op.Return:
                    routine.Returns.Add(index);
                    break;

                case X64Op.Push:
                    routine.Own += 8;
                    break;

                case X64Op.Sub when ins is { Other: 4, Memory: false, HasConstant: true }:
                    routine.Own += (int)ins.Constant;
                    break;

                case X64Op.Call:
                    routine.Calls.Add(To(in ins));
                    break;
            }

            if (ins.Op is X64Op.Jump or X64Op.JumpIf)
            {
                work.Push(To(in ins));
            }

            if (!Ends(in ins))
            {
                work.Push(index + 1);
            }
        }

        return routine;
    }

    // The vectors whose high half is looked at from where an instruction begins, given those behind it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6500A9
    // Broiler-Falsified-If: a high half that a store writes out is not one the instruction before it had
    // Broiler-Human:        PENDING
    private static ushort Halves(in X64Instruction ins, ushort behind)
    {
        if (ins.Op == X64Op.CallOut)
        {
            // A callee keeps no vector, there or here.
            return 0;
        }

        var one = ins.Register < 0 ? (ushort)0 : (ushort)(1 << ins.Register);
        var other = ins.Other < 0 ? (ushort)0 : (ushort)(1 << ins.Other);

        switch (ins.Op)
        {
            case X64Op.Load or X64Op.LoadLow or X64Op.FromWord or X64Op.LoadHigh or X64Op.JoinLow:
            case X64Op.XorV when one == other:
                return (ushort)(behind & ~one);

            case X64Op.Store or X64Op.StoreHigh:
                return (ushort)(behind | one);

            case X64Op.Copy:
                var (to, from) = ins.Into ? (other, one) : (one, other);
                return (ushort)((behind & ~to) | ((behind & to) != 0 ? from : 0));

            case X64Op.AndV or X64Op.OrV or X64Op.XorV or X64Op.AndNotV:
                return (ushort)(behind | ((behind & one) != 0 ? other : 0));

            default:
                return behind;
        }
    }

    // Where flags, and high halves, are looked at behind an instruction: from the end to the beginning, until nothing new is known.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=227C55
    // Broiler-Falsified-If: an instruction is written without flags, or without a vector's high half, that something behind it looks at
    // Broiler-Human:        PENDING
    private void Looked()
    {
        var wanted = new bool[all.Length + 1];
        var atReturn = new HashSet<int>();
        var high = new ushort[all.Length + 1];
        var highAtReturn = new Dictionary<int, ushort>();

        for (var again = true; again;)
        {
            again = false;

            for (var index = all.Length - 1; index >= 0; index--)
            {
                ref readonly var ins = ref all[index];
                var behind = ins.Op switch
                {
                    X64Op.Jump or X64Op.Call => wanted[To(in ins)],
                    X64Op.JumpIf => wanted[To(in ins)] | wanted[index + 1],
                    X64Op.Return => atReturn.Contains(index),
                    X64Op.JumpTo or X64Op.Halt or X64Op.None => false,
                    _ => wanted[index + 1],
                };

                if (ins.Op == X64Op.Call && (wanted[index + 1] || high[index + 1] != 0) && routines.TryGetValue(To(in ins), out var routine))
                {
                    foreach (var end in routine.Returns)
                    {
                        again |= wanted[index + 1] && atReturn.Add(end);
                        var more = (ushort)(highAtReturn.GetValueOrDefault(end) | high[index + 1]);
                        again |= more != highAtReturn.GetValueOrDefault(end);
                        highAtReturn[end] = more;
                    }
                }

                var highBehind = ins.Op switch
                {
                    X64Op.Jump or X64Op.Call => high[To(in ins)],
                    X64Op.JumpIf => (ushort)(high[To(in ins)] | high[index + 1]),
                    X64Op.Return => highAtReturn.GetValueOrDefault(index),
                    X64Op.JumpTo or X64Op.Halt or X64Op.None => (ushort)0,
                    _ => high[index + 1],
                };

                halves[index] = highBehind;
                highBehind = Halves(in ins, highBehind);

                if (highBehind != high[index])
                {
                    high[index] = highBehind;
                    again = true;
                }

                looked[index] = behind;
                var before = Looks(in ins) || (behind && !Sets(in ins, out _));

                if (before != wanted[index])
                {
                    wanted[index] = before;
                    again = true;
                }
            }
        }
    }

    // ---- conditions --------------------------------------------------------------------------------

    /// <summary>One condition, or two of which either will do or both have to hold.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=EF0A9B
    // Broiler-Human:        PENDING
    private readonly record struct Test(ArmCondition First, ArmCondition Second, bool Both)
    {
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=5EC7E6
        // Broiler-Human:        PENDING
        internal bool Single => Second == ArmCondition.Always;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A2F9D6
    // Broiler-Falsified-If: a condition answers otherwise than on the other processor after the same instruction over the same values, one of them a NaN
    // Broiler-Human:        PENDING
    private static Test? Condition(byte condition, Source flags)
    {
        // How the processor numbers them: o, no, b, ae, e, ne, be, a, s, ns, p, np, l, ge, le, g.
        const Source Whole = Source.Difference | Source.Sum | Source.Step | Source.Bits;

        static Test One(ArmCondition condition) => new(condition, ArmCondition.Always, false);

        if (flags == Source.Number)
        {
            return condition switch
            {
                2 => One(ArmCondition.Less),
                3 => One(ArmCondition.GreaterOrEqual),
                4 => new Test(ArmCondition.Equal, ArmCondition.Overflow, false),
                5 => new Test(ArmCondition.NotEqual, ArmCondition.NoOverflow, true),
                6 => One(ArmCondition.LessOrEqual),
                7 => One(ArmCondition.Greater),
                10 => One(ArmCondition.Overflow),
                11 => One(ArmCondition.NoOverflow),
                _ => null,
            };
        }

        // Whether something is nothing is said alike by all that is no number.
        if (flags != Source.Nothing && (flags & ~(Whole | Source.Narrow)) == 0 && condition is 4 or 5)
        {
            return flags is Source.Nothing || (flags & (Source.Number | Source.Unknown)) != 0 ? null : One(condition == 4 ? ArmCondition.Equal : ArmCondition.NotEqual);
        }

        if (flags == Source.Nothing || (flags & (Source.Number | Source.Unknown)) != 0)
        {
            return null;
        }

        // And so is a sign, by all but a comparison of bytes, and an order of numbers with a sign.
        if ((flags & Source.Narrow) == 0)
        {
            switch (condition)
            {
                case 8:
                    return One(ArmCondition.Minus);

                case 9:
                    return One(ArmCondition.Plus);

                case 12:
                    return One(ArmCondition.Less);

                case 13:
                    return One(ArmCondition.GreaterOrEqual);

                case 14:
                    return One(ArmCondition.LessOrEqual);

                case 15:
                    return One(ArmCondition.Greater);
            }

            if ((flags & Source.Bits) == 0 && condition < 2)
            {
                return One(condition == 0 ? ArmCondition.Overflow : ArmCondition.NoOverflow);
            }
        }

        return (condition, flags) switch
        {
            (2, Source.Difference or Source.Narrow) => One(ArmCondition.CarryClear),
            (3, Source.Difference or Source.Narrow) => One(ArmCondition.CarrySet),
            (6, Source.Difference or Source.Narrow) => One(ArmCondition.LowerOrSame),
            (7, Source.Difference or Source.Narrow) => One(ArmCondition.Higher),

            // A carry is a carry out of a sum, and here a difference has one where nothing was borrowed.
            (2, Source.Sum) => One(ArmCondition.CarrySet),
            (3, Source.Sum) => One(ArmCondition.CarryClear),

            // Bits put together leave no carry.
            (6, Source.Bits) => One(ArmCondition.Equal),
            (7, Source.Bits) => One(ArmCondition.NotEqual),
            _ => null,
        };
    }

    // ---- writing -----------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=10F0E4
    // Broiler-Human:        PENDING
    private int Entry(int index) => all.Length + index;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=5081CE
    // Broiler-Human:        PENDING
    private int Beginning => all.Length * 2;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=288224
    // Broiler-Human:        PENDING
    private static int G(int register) => Registers[register];

    // The first eight vectors are the first eight; a callee keeps half of the next eight here, so those are others.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0DF38B
    // Broiler-Human:        PENDING
    private static int V(int register) => register < 8 ? register : register + 8;

    // Whether a branch may have to reach farther than one with a condition does, whatever its instructions come to.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0DBFCB
    // Broiler-Human:        PENDING
    private bool Far(in X64Instruction ins) => Math.Abs((long)ins.Target - ins.Start) > 48 * 1024;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DC883F
    // Broiler-Falsified-If: an entry leaves a register changed that the caller keeps, or the stack pointer off a multiple of sixteen
    // Broiler-Human:        PENDING
    private string? Write()
    {
        // The routine that enters: what the outside keeps, and the piece of the stack the emission's own lies in.
        asm.Word(0xA9BE_7BFD);                                                                              // stp x29, x30, [sp, #-32]!
        asm.Memory(false, false, 8, Rsp, ArmAssembler.Stack, 16);                                           // str x28, [sp, #16]
        asm.AddConstant(true, false, ArmAssembler.Frame, ArmAssembler.Stack, 0);                            // mov x29, sp
        asm.AddConstant(true, false, Rsp, ArmAssembler.Stack, 0);                                           // mov x28, sp
        asm.AddConstant(true, false, ArmAssembler.Stack, ArmAssembler.Stack, -Aside);                       // sub sp, sp, #Aside
        called[0] = true;
        asm.BranchLink(Entry(0));
        asm.AddConstant(true, false, ArmAssembler.Stack, ArmAssembler.Stack, Aside);                        // add sp, sp, #Aside
        asm.Memory(true, false, 8, Rsp, ArmAssembler.Stack, 16);                                            // ldr x28, [sp, #16]
        asm.Word(0xA8C2_7BFD);                                                                              // ldp x29, x30, [sp], #32
        asm.Return();

        // What enters pushes and then jumps to a unit, whose routines push as well.
        var deepest = 0;

        foreach (var routine in routines.Values)
        {
            deepest = Math.Max(deepest, Pushed(routine, 0));
        }

        if (Pushed(Callee(0), 0) + deepest > Aside)
        {
            return "the emission pushes more than is set aside for it";
        }

        for (var index = 0; index < all.Length && !asm.Refused; index++)
        {
            ref readonly var ins = ref all[index];

            if (called[index])
            {
                if (index > 0 && !Ends(in all[index - 1]) && all[index - 1].Op != X64Op.Pad)
                {
                    asm.Branch(index);
                }

                asm.Bind(Entry(index));
                asm.Push(ArmAssembler.Link, Rsp);
            }

            asm.Bind(index);

            // What nothing reaches is what lies between: padding, and a table.
            if (!reached[index] && ins.Op != X64Op.None)
            {
                if (ins.Op != X64Op.Pad)
                {
                    asm.Undefined();
                }

                continue;
            }

            if (!One(index, in ins))
            {
                return $"no arm64 form for {ins.Op} of {ins.Size} bytes at {ins.Start}, whose flags are {states[index]}";
            }
        }

        return null;
    }

    // Where a memory operand is, as a register and an offset any size of access can hold. It may change x16.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=44E7DA
    // Broiler-Human:        PENDING
    private (int From, int Offset) At(in X64Instruction ins, int bytes)
    {
        var from = G(ins.Base);

        if (ins.OffsetPlace)
        {
            PlaceIn(Address, ins.Target);
            asm.Add(true, false, false, Address, Address, from);

            if (ins.Index >= 0)
            {
                asm.Add(true, false, false, Address, Address, G(ins.Index), System.Numerics.BitOperations.Log2(ins.Scale));
            }

            return (Address, 0);
        }

        if (ins.Index >= 0)
        {
            asm.Add(true, false, false, Address, from, G(ins.Index), System.Numerics.BitOperations.Log2(ins.Scale));
            from = Address;
        }

        if ((ins.Offset >= 0 && ins.Offset % bytes == 0 && ins.Offset / bytes < 4096) || ins.Offset is >= -256 and < 256)
        {
            return (from, ins.Offset);
        }

        Plus(Address, from, ins.Offset);
        return (Address, 0);
    }

    // d = n + value, and no flags.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1C0D0C
    // Broiler-Human:        PENDING
    private void Plus(int d, int n, long value)
    {
        if (asm.AddConstant(true, false, d, n, value))
        {
            return;
        }

        if (value is > 0 and <= 0xFF_FFFF)
        {
            asm.AddConstant(true, false, d, n, value & 0xFF_F000);
            asm.AddConstant(true, false, d, d, value & 0xFFF);
            return;
        }

        asm.Constant(Fourth, value);
        asm.Add(true, false, false, d, n, Fourth);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=5442CA
    // Broiler-Falsified-If: an instruction is read across a table, or a jump into the middle of one is let through
    // Broiler-Human:        PENDING
    private void Read(in X64Instruction ins, bool vector, int bytes, int into)
    {
        if (ins.Index >= 0 && ins.Offset == 0 && !ins.OffsetPlace && (ins.Scale == bytes || ins.Scale == 1))
        {
            asm.Memory(true, vector, bytes, into, G(ins.Base), G(ins.Index), ins.Scale != 1);
            return;
        }

        var (from, offset) = At(in ins, bytes);
        asm.Memory(true, vector, bytes, into, from, offset);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=05114F
    // Broiler-Human:        PENDING
    private void Put(in X64Instruction ins, bool vector, int bytes, int value)
    {
        if (ins.Index >= 0 && ins.Offset == 0 && !ins.OffsetPlace && (ins.Scale == bytes || ins.Scale == 1))
        {
            asm.Memory(false, vector, bytes, value, G(ins.Base), G(ins.Index), ins.Scale != 1);
            return;
        }

        var (from, offset) = At(in ins, bytes);
        asm.Memory(false, vector, bytes, value, from, offset);
    }

    // The second operand in a general register, which is x17 for one in memory.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D7D2C8
    // Broiler-Human:        PENDING
    private int Second(in X64Instruction ins, int bytes)
    {
        if (!ins.Memory)
        {
            return G(ins.Other);
        }

        Read(in ins, false, bytes, Value);
        return Value;
    }

    // The second operand of a vector's instruction.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FABB5F
    // Broiler-Human:        PENDING
    private int SecondNumber(in X64Instruction ins, int bytes)
    {
        if (!ins.Memory)
        {
            return V(ins.Other);
        }

        Read(in ins, true, bytes, V31);
        return V31;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F3BCF8
    // Broiler-Falsified-If: an instruction does something else than the one it is rendered of
    // Broiler-Human:        PENDING
    private bool One(int index, in X64Instruction ins)
    {
        var wide = ins.Size == 8;
        var flags = looked[index];

        switch (ins.Op)
        {
            case X64Op.None:
                Table(in ins);
                return true;

            case X64Op.Pad or X64Op.Halt:
                asm.Undefined();
                return true;

            case X64Op.Add or X64Op.Sub or X64Op.And or X64Op.Or or X64Op.Xor or X64Op.Cmp or X64Op.Test:
                return Arithmetic(in ins, flags);

            case X64Op.Inc or X64Op.Dec:
            {
                var target = Second(in ins, ins.Size);
                asm.AddConstant(wide, flags, target, target, ins.Op == X64Op.Inc ? 1 : -1);

                if (ins.Memory)
                {
                    Put(in ins, false, ins.Size, target);
                }

                return true;
            }

            case X64Op.Neg or X64Op.Not:
                if (ins.Memory)
                {
                    return false;
                }

                if (ins.Op == X64Op.Neg)
                {
                    asm.Add(wide, true, flags, G(ins.Other), ArmAssembler.Zero, G(ins.Other));
                }
                else
                {
                    asm.Logic(wide, 1, G(ins.Other), ArmAssembler.Zero, G(ins.Other), inverted: true);
                }

                return true;

            case X64Op.Shl or X64Op.Shr or X64Op.Sar or X64Op.Rol or X64Op.Ror:
                return Shift(in ins, flags);

            case X64Op.Mov:
                Move(in ins);
                return true;

            case X64Op.Swap:
                asm.Move(wide, Value, G(ins.Register));
                asm.Move(wide, G(ins.Register), G(ins.Other));
                asm.Move(wide, G(ins.Other), Value);
                return true;

            case X64Op.Lea:
                Lea(in ins);
                return true;

            case X64Op.ZeroExtend or X64Op.SignExtend:
                return Extend(in ins);

            case X64Op.SetIf:
            {
                if (Condition(ins.Condition, states[index]) is not { } test)
                {
                    return false;
                }

                asm.SetIf(test.First, Value);

                if (!test.Single)
                {
                    if (test.Both)
                    {
                        asm.Select(false, test.Second, Value, Value, ArmAssembler.Zero);
                    }
                    else
                    {
                        asm.OrOneIf(test.Second, Value, Value);
                    }
                }

                asm.InsertLow(G(ins.Other), Value, 8);
                return true;
            }

            case X64Op.MoveIf:
            {
                if (Condition(ins.Condition, states[index]) is not { } test)
                {
                    return false;
                }

                var other = Second(in ins, ins.Size);
                var into = G(ins.Register);

                if (test.Single)
                {
                    asm.Select(wide, test.First, into, other, into);
                }
                else if (test.Both)
                {
                    asm.Select(wide, test.First, Value, other, into);
                    asm.Select(wide, test.Second, into, Value, into);
                }
                else
                {
                    asm.Select(wide, test.First, Third, other, into);
                    asm.Select(wide, test.Second, into, other, Third);
                }

                return true;
            }

            case X64Op.SetBit or X64Op.ClearBit or X64Op.FlipBit:
            {
                var one = 1L << (int)(ins.Constant & (wide ? 63 : 31));
                var target = G(ins.Other);
                return !flags && (ins.Op == X64Op.ClearBit
                    ? asm.LogicConstant(wide, 0, target, target, ~one)
                    : asm.LogicConstant(wide, ins.Op == X64Op.SetBit ? 1 : 2, target, target, one));
            }

            case X64Op.LowestBit or X64Op.HighestBit:
            {
                var from = Second(in ins, ins.Size);

                if (flags)
                {
                    asm.Move(wide, Third, from);
                    from = Third;
                }

                if (ins.Op == X64Op.LowestBit)
                {
                    asm.ReverseBits(wide, G(ins.Register), from);
                    asm.LeadingZeros(wide, G(ins.Register), G(ins.Register));
                }
                else
                {
                    // Which bit it is and not how many are above it: the two together are all bits but the lowest number's.
                    asm.LeadingZeros(wide, G(ins.Register), from);
                    asm.LogicConstant(wide, 2, G(ins.Register), G(ins.Register), wide ? 63 : 31);
                }

                if (flags)
                {
                    asm.Logic(wide, 3, ArmAssembler.Zero, from, from);
                }

                return true;
            }

            case X64Op.Multiply:
            {
                if (flags || ins.Size < 4)
                {
                    return false;
                }

                var other = Second(in ins, ins.Size);

                if (ins.HasConstant)
                {
                    asm.Constant(Third, ins.Constant);
                    asm.Multiply(wide, G(ins.Register), other, Third);
                }
                else
                {
                    asm.Multiply(wide, G(ins.Register), G(ins.Register), other);
                }

                return true;
            }

            case X64Op.Divide or X64Op.DivideSigned:
                return !flags && Divide(index, in ins);

            case X64Op.SignInto:
                asm.Shift(wide, 2, Rdx, Rax, wide ? 63u : 31u);
                return ins.Size >= 4;

            case X64Op.Jump:
                asm.Branch(To(in ins));
                return true;

            case X64Op.JumpIf:
            {
                if (Condition(ins.Condition, states[index]) is not { } test)
                {
                    return false;
                }

                var far = Far(in ins);

                if (test.Both)
                {
                    asm.Skip(ArmAssembler.Not(test.First), far ? 2 : 1);
                    asm.Branch(test.Second, To(in ins), far);
                    return true;
                }

                asm.Branch(test.First, To(in ins), far);

                if (!test.Single)
                {
                    asm.Branch(test.Second, To(in ins), far);
                }

                return true;
            }

            case X64Op.JumpTo:
                asm.BranchTo(Second(in ins, 8));
                return true;

            case X64Op.Call:
                asm.BranchLink(Entry(To(in ins)));
                return true;

            case X64Op.CallOut:
                Read(in ins, false, 8, Address);
                asm.BranchLinkTo(Address);
                asm.Move(true, Rax, 0);
                return true;

            case X64Op.Return:
                asm.Pop(ArmAssembler.Link, Rsp);
                asm.Return();
                return true;

            case X64Op.Push:
                asm.Push(G(ins.Register), Rsp);
                return true;

            case X64Op.Pop:
                asm.Pop(G(ins.Register), Rsp);
                return true;

            default:
                return Numbers(index, in ins, flags);
        }
    }

    // A table is a run of whole numbers of four bytes, of which some say how far one place is from another.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=9DCDD4
    // Broiler-Falsified-If: a word of a table that says no distance is changed
    // Broiler-Human:        PENDING
    private void Table(in X64Instruction ins)
    {
        var (begin, end) = marks.Tables[ins.Target];
        var next = marks.Places.BinarySearch((begin, 0, 0));
        next = next < 0 ? ~next : next;

        for (var at = begin; at < end; at += 4)
        {
            if (next < marks.Places.Count && marks.Places[next].At == at)
            {
                distances.Add((asm.Position, marks.Places[next].To, marks.Places[next].From));
                next++;
            }

            asm.Word((uint)marks.Word(at));
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D88BE6
    // Broiler-Falsified-If: a sum, a difference or bits put together differ from the other processor's, or are not written back
    // Broiler-Human:        PENDING
    private bool Arithmetic(in X64Instruction ins, bool flags)
    {
        var wide = ins.Size == 8;

        // The register form reads its second operand into its first; the other way round it may be memory that is written.
        var written = ins.Op is not (X64Op.Cmp or X64Op.Test);

        if (ins.Size < 4)
        {
            return Bytes(in ins, flags, written);
        }

        int first, second;

        if (ins.HasConstant)
        {
            first = Second(in ins, ins.Size);
            second = -1;
        }
        else if (ins.Into)
        {
            first = Second(in ins, ins.Size);
            second = G(ins.Register);
        }
        else
        {
            first = G(ins.Register);
            second = Second(in ins, ins.Size);
        }

        var target = !written ? ArmAssembler.Zero : first;
        var constant = wide ? ins.Constant : (int)ins.Constant;

        switch (ins.Op)
        {
            case X64Op.Xor when !ins.HasConstant && !ins.Memory && ins.Register == ins.Other:
                asm.Constant(target, 0);

                if (flags)
                {
                    asm.Logic(wide, 3, ArmAssembler.Zero, target, target);
                }

                return true;

            case X64Op.Add when second < 0:
                // With flags what is added has to be added: a carry out of a sum is none out of a difference.
                if (!(flags && constant < 0) && asm.AddConstant(wide, flags, target, first, constant))
                {
                    break;
                }

                asm.Constant(Fourth, wide ? constant : (uint)constant);
                asm.Add(wide, false, flags, target, first, Fourth);
                break;

            case X64Op.Add:
                asm.Add(wide, false, flags, target, first, second);
                break;

            case X64Op.Sub or X64Op.Cmp when second < 0:
                if (constant >= 0 && (flags || !written ? asm.TakeConstant(wide, target, first, constant) : asm.AddConstant(wide, false, target, first, -constant)))
                {
                    break;
                }

                asm.Constant(Fourth, wide ? constant : (uint)constant);
                asm.Add(wide, true, flags || !written, target, first, Fourth);
                break;

            case X64Op.Sub or X64Op.Cmp:
                asm.Add(wide, true, flags || !written, target, first, second);
                break;

            default:
            {
                var operation = ins.Op switch { X64Op.Or => 1, X64Op.Xor => 2, _ => flags || !written ? 3 : 0 };

                if (second < 0 && !asm.LogicConstant(wide, operation, target, first, constant))
                {
                    asm.Constant(Fourth, wide ? constant : (uint)constant);
                    second = Fourth;
                }

                if (second >= 0)
                {
                    asm.Logic(wide, operation, target, first, second);
                }

                if (flags && operation is 1 or 2)
                {
                    asm.Logic(wide, 3, ArmAssembler.Zero, target, target);
                }

                break;
            }
        }

        if (written && ins.Memory && ins.Into)
        {
            Put(in ins, false, ins.Size, first);
        }

        return true;
    }

    // Bytes and halves of words: a comparison is made over them with nothing above, and what is written leaves what is above alone.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=22F0FE
    // Broiler-Falsified-If: a byte written changes what is above it, or two bytes are compared with what is above them
    // Broiler-Human:        PENDING
    private bool Bytes(in X64Instruction ins, bool flags, bool written)
    {
        var bits = ins.Size * 8;

        if (written && (ins.Memory || ins.Op == X64Op.Add))
        {
            return false;
        }

        int first;

        if (ins.Memory)
        {
            Read(in ins, false, ins.Size, Value);
            first = Value;
        }
        else
        {
            asm.Extend(false, false, bits, Value, G(ins.Other));
            first = Value;
        }

        int second;

        if (ins.HasConstant)
        {
            var constant = ins.Constant & ((1L << bits) - 1);

            if (ins.Op == X64Op.Cmp && asm.TakeConstant(false, ArmAssembler.Zero, first, constant))
            {
                return true;
            }

            asm.Constant(Fourth, constant);
            second = Fourth;
        }
        else
        {
            asm.Extend(false, false, bits, Fourth, G(ins.Register));
            second = Fourth;
        }

        // Which of the two is taken from the other.
        if (ins.Op == X64Op.Cmp)
        {
            var (one, two) = ins.Into || ins.HasConstant ? (first, second) : (second, first);
            asm.Add(false, true, true, ArmAssembler.Zero, one, two);
            return true;
        }

        if (ins.Op == X64Op.Test)
        {
            asm.Logic(false, 3, ArmAssembler.Zero, first, second);
            return true;
        }

        if (ins.Op == X64Op.Sub)
        {
            var (one, two) = ins.Into || ins.HasConstant ? (first, second) : (second, first);

            if (flags)
            {
                asm.Add(false, true, true, ArmAssembler.Zero, one, two);
            }

            asm.Add(false, true, false, Value, one, two);
            asm.InsertLow(G(ins.HasConstant || ins.Into ? ins.Other : ins.Register), Value, bits);
            return true;
        }

        asm.Logic(false, ins.Op switch { X64Op.And => 0, X64Op.Or => 1, _ => 2 }, Value, first, second);
        asm.InsertLow(G(ins.HasConstant || ins.Into ? ins.Other : ins.Register), Value, bits);

        if (flags)
        {
            asm.Logic(false, 3, ArmAssembler.Zero, Value, Value);
        }

        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=AB3C56
    // Broiler-Falsified-If: a shift by the bits of a register or more differs from the other processor's
    // Broiler-Human:        PENDING
    private bool Shift(in X64Instruction ins, bool flags)
    {
        var wide = ins.Size == 8;
        var target = G(ins.Other);
        var operation = ins.Op switch { X64Op.Shl => 0, X64Op.Shr => 1, X64Op.Sar => 2, _ => 3 };

        if (ins.HasConstant)
        {
            var by = (uint)ins.Constant & (wide ? 63u : 31u);

            // A shift by nothing leaves the flags as they were.
            if (flags && (by == 0 || operation == 3))
            {
                return false;
            }

            if (ins.Op == X64Op.Rol)
            {
                by = (wide ? 64u : 32u) - by;
            }

            asm.Shift(wide, operation, target, target, by);
        }
        else
        {
            if (flags)
            {
                return false;
            }

            var by = G(ins.Register);

            if (ins.Op == X64Op.Rol)
            {
                asm.Add(wide, true, false, Value, ArmAssembler.Zero, by);
                by = Value;
            }

            asm.Shift(wide, operation, target, target, by);
        }

        if (flags)
        {
            asm.Logic(wide, 3, ArmAssembler.Zero, target, target);
        }

        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=854F7C
    // Broiler-Falsified-If: a constant or a move differs in any bit, or four bytes moved leave something above them
    // Broiler-Human:        PENDING
    private void Move(in X64Instruction ins)
    {
        var wide = ins.Size == 8;

        if (ins.Place)
        {
            PlaceIn(Value, ins.Target);

            if (ins.Memory)
            {
                Put(in ins, false, ins.Size, Value);
            }
            else
            {
                asm.Move(false, G(ins.Other), Value);
            }

            return;
        }

        if (ins.HasConstant)
        {
            if (!ins.Memory)
            {
                if (ins.Size < 4)
                {
                    asm.Constant(Value, ins.Constant & ((1L << (ins.Size * 8)) - 1));
                    asm.InsertLow(G(ins.Other), Value, ins.Size * 8);
                }
                else
                {
                    asm.Constant(G(ins.Other), wide ? ins.Constant : (uint)ins.Constant);
                }

                return;
            }

            var value = ArmAssembler.Zero;

            if (ins.Constant != 0)
            {
                asm.Constant(Value, wide ? ins.Constant : ins.Constant & (uint)((1L << (ins.Size * 8)) - 1));
                value = Value;
            }

            Put(in ins, false, ins.Size, value);
            return;
        }

        if (ins.Memory)
        {
            if (ins.Into)
            {
                Put(in ins, false, ins.Size, G(ins.Register));
            }
            else if (ins.Size < 4)
            {
                Read(in ins, false, ins.Size, Value);
                asm.InsertLow(G(ins.Register), Value, ins.Size * 8);
            }
            else
            {
                Read(in ins, false, ins.Size, G(ins.Register));
            }

            return;
        }

        var (to, from) = ins.Into ? (G(ins.Other), G(ins.Register)) : (G(ins.Register), G(ins.Other));

        if (ins.Size < 4)
        {
            asm.InsertLow(to, from, ins.Size * 8);
        }
        else
        {
            asm.Move(wide, to, from);
        }
    }

    // d = where something lies in the code, which is known at the end, so this has the same length whatever that is.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=281DE5
    // Broiler-Human:        PENDING
    private void PlaceIn(int d, int target)
    {
        places.Add((asm.Position, target));
        asm.Word(0x5280_0000 | (uint)d);                                                                    // movz d, #0
        asm.Word(0x72A0_0000 | (uint)d);                                                                    // movk d, #0, lsl #16
    }

    // Constants that say where something lies in the code, and words of tables that say how far something is from something else. Both are filled in at the end.
    private readonly List<(int At, int To)> places = [];

    private readonly List<(int At, int To, int From)> distances = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CE8891
    // Broiler-Human:        PENDING
    private void Lea(in X64Instruction ins)
    {
        var into = G(ins.Register);

        if (ins.OffsetPlace)
        {
            var (at, _) = At(in ins, 1);
            asm.Move(true, into, at);
            return;
        }

        if (ins.Target >= 0)
        {
            // The first byte is the first byte, which here is before the first instruction.
            asm.Address(into, ins.Target == 0 ? Beginning : To(in ins), Far(in ins));
            return;
        }

        if (ins.Index >= 0)
        {
            asm.Add(true, false, false, into, G(ins.Base), G(ins.Index), System.Numerics.BitOperations.Log2(ins.Scale));

            if (ins.Offset != 0)
            {
                Plus(into, into, ins.Offset);
            }
        }
        else
        {
            Plus(into, G(ins.Base), ins.Offset);
        }

        if (ins.Size == 4)
        {
            asm.Move(false, into, into);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CD65D4
    // Broiler-Human:        PENDING
    private bool Extend(in X64Instruction ins)
    {
        var into = G(ins.Register);
        var wide = ins.Size == 8;
        var signed = ins.Op == X64Op.SignExtend;

        if (ins.Size < 4 || (ins.From == 4 && !wide))
        {
            return false;
        }

        if (!ins.Memory)
        {
            asm.Extend(wide && signed, signed, ins.From * 8, into, G(ins.Other));
            return true;
        }

        if (!signed)
        {
            Read(in ins, false, ins.From, into);
            return true;
        }

        var (from, offset) = At(in ins, ins.From);
        return asm.LoadSigned(wide, ins.From, into, from, offset);
    }

    // The dividend's high half has to be known to be the low one's sign, or nothing: it was made so right before.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C60100
    // Broiler-Falsified-If: a quotient is written whose dividend had a high half other than its sign or nothing
    // Broiler-Human:        PENDING
    private bool Divide(int index, in X64Instruction ins)
    {
        var wide = ins.Size == 8;
        var signed = ins.Op == X64Op.DivideSigned;

        if (ins.Memory || G(ins.Other) is Rax or Rdx || index == 0 || jumped[index])
        {
            return false;
        }

        ref readonly var before = ref all[index - 1];

        // Its sign put there, or nothing, or what a jump has just not been taken for: that it was not nothing.
        var known = signed
            ? before.Op == X64Op.SignInto && before.Size == ins.Size
            : before is { Op: X64Op.Xor, HasConstant: false, Memory: false, Register: 2, Other: 2 } ||
              (before is { Op: X64Op.JumpIf, Condition: 5 } && index > 1 && all[index - 2] is { Op: X64Op.Shr or X64Op.Or or X64Op.And, Memory: false, Other: 2, Size: 8 } && !jumped[index - 1]);

        if (!known)
        {
            return false;
        }

        asm.Divide(wide, signed, Value, Rax, G(ins.Other));
        asm.MultiplyTake(wide, Rdx, Value, G(ins.Other), Rax);
        asm.Move(wide, Rax, Value);
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=539B0F
    // Broiler-Falsified-If: a vector's load, store or join moves other bytes than the instruction it is rendered of
    // Broiler-Human:        PENDING
    private bool Numbers(int index, in X64Instruction ins, bool flags)
    {
        var wide = ins.Size == 8;
        var into = ins.Register < 0 ? 0 : V(ins.Register);

        // An instruction on one number, whose vector's high half is looked at later: it is made beside, and put into the low half alone.
        if (ins.Op is >= X64Op.AddF and <= X64Op.MaxF or X64Op.ConvertF or X64Op.FromInteger && ((halves[index] >> ins.Register) & 1) != 0)
        {
            var made = Number(in ins, wide, into, V30, flags);
            asm.Half(into, 0, V30);
            return made;
        }

        if (ins.Op is >= X64Op.AddF and <= X64Op.MaxF or X64Op.ConvertF or X64Op.FromInteger)
        {
            return Number(in ins, wide, into, into, flags);
        }

        switch (ins.Op)
        {
            case X64Op.Load:
                Read(in ins, true, 16, into);
                return true;

            case X64Op.Store:
                Put(in ins, true, 16, into);
                return true;

            case X64Op.Copy:
                asm.Vector(2, V(ins.Into ? ins.Other : ins.Register), V(ins.Into ? ins.Register : ins.Other), V(ins.Into ? ins.Register : ins.Other));
                return true;

            case X64Op.LoadLow:
                Read(in ins, true, ins.Size, into);
                return true;

            case X64Op.StoreLow:
                Put(in ins, true, ins.Size, into);
                return true;

            case X64Op.LoadHigh or X64Op.StoreHigh:
            {
                var (from, offset) = At(in ins, 8);

                if (offset != 0)
                {
                    Plus(Address, from, offset);
                    from = Address;
                }

                asm.HighHalf(ins.Op == X64Op.LoadHigh, into, from);
                return true;
            }

            case X64Op.JoinLow:
                if (ins.Memory)
                {
                    return false;
                }

                asm.Half(into, 1, V(ins.Other));
                return true;

            case X64Op.FromWord:
                if (ins.Memory)
                {
                    Read(in ins, true, ins.Size, into);
                }
                else
                {
                    asm.FromWord(wide, into, G(ins.Other));
                }

                return true;

            case X64Op.ToWord:
                if (ins.Memory)
                {
                    Put(in ins, true, ins.Size, into);
                }
                else
                {
                    asm.ToWord(wide, G(ins.Other), into);
                }

                return true;

            case X64Op.XorV when ins.Other == ins.Register:
                asm.NoBits(into);
                return true;

            case X64Op.AndV or X64Op.OrV or X64Op.XorV:
                asm.Vector(ins.Op switch { X64Op.AndV => 0, X64Op.OrV => 2, _ => 4 }, into, into, SecondNumber(in ins, 16));
                return true;

            case X64Op.AndNotV:
                // The first operand's bits are turned round, and here the second's are.
                asm.Vector(1, into, SecondNumber(in ins, 16), into);
                return true;

            case X64Op.CompareF:
                asm.Compare(wide, into, SecondNumber(in ins, ins.Size));
                return true;

            case X64Op.ToInteger or X64Op.RoundToInteger:
                return !flags && ToInteger(in ins);

            default:
                return false;
        }
    }

    // One number made of one or two, in the low half of a vector.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=113603
    // Broiler-Falsified-If: a number differs in any bit from what the processor makes of the same operation, or a high half that is looked at is lost
    // Broiler-Human:        PENDING
    private bool Number(in X64Instruction ins, bool wide, int into, int to, bool flags)
    {
        switch (ins.Op)
        {
            case X64Op.AddF or X64Op.SubF or X64Op.MulF or X64Op.DivF:
                asm.Number(wide, ins.Op switch { X64Op.MulF => 0, X64Op.DivF => 1, X64Op.AddF => 2, _ => 3 }, to, into, SecondNumber(in ins, ins.Size));
                return true;

            case X64Op.SqrtF:
                asm.Number(wide, 3, to, SecondNumber(in ins, ins.Size));
                return true;

            case X64Op.MinF or X64Op.MaxF:
            {
                // The second operand, unless the first is less, or greater: so neither a NaN nor which of two zeros it is gets lost.
                if (flags)
                {
                    return false;
                }

                var other = SecondNumber(in ins, ins.Size);
                asm.Compare(wide, into, other);
                asm.SelectNumber(wide, ins.Op == X64Op.MinF ? ArmCondition.Minus : ArmCondition.Greater, to, into, other);
                return true;
            }

            case X64Op.ConvertF:
                asm.Convert(!wide, to, SecondNumber(in ins, ins.Size));
                return true;

            case X64Op.FromInteger:
                asm.FromInteger(wide, ins.From == 8, to, Second(in ins, ins.From));
                return true;

            default:
                return false;
        }
    }

    // A number that no whole number of the size stands for is answered as the least one, which is how the emission finds it out. Here it would be the nearest one.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7E68E1
    // Broiler-Falsified-If: a number no whole number of the size stands for, or a NaN, is answered as anything but the least one
    // Broiler-Human:        PENDING
    private bool ToInteger(in X64Instruction ins)
    {
        var wide = ins.Size == 8;
        var number = ins.From == 8;
        var from = SecondNumber(in ins, ins.From);
        var into = G(ins.Register);

        if (ins.Op == X64Op.RoundToInteger)
        {
            asm.Number(number, 8, V30, from);                                                               // frintn: to the nearest, and to the even one of two
            from = V30;
        }

        asm.ToInteger(number, wide, Value, from);
        asm.Constant(Fourth, wide ? long.MinValue : unchecked((uint)int.MinValue));

        if (wide)
        {
            // Every number whose size is less than two to the sixty-third has one, and that one's own answer is right.
            asm.Constant(Third, number ? 0x43E0_0000_0000_0000 : 0x5F00_0000);
            asm.FromWord(number, V29, Third);
            asm.Number(number, 1, V30, from);
            asm.Compare(number, V30, V29);
            asm.Select(true, ArmCondition.Minus, into, Value, Fourth);
            return true;
        }

        // What the answer stands for has to be the number without what is behind its point. A double holds either exactly.
        if (!number)
        {
            asm.Convert(true, V30, from);
            from = V30;
        }

        asm.Number(true, 11, V30, from);
        asm.FromInteger(true, false, V29, Value);
        asm.Compare(true, V30, V29);
        asm.Select(false, ArmCondition.Equal, into, Value, Fourth);
        return true;
    }

    // ---- places ------------------------------------------------------------------------------------

    // A place in the middle of a table, whose words lie one behind the other here as well.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6E0B69
    // Broiler-Human:        PENDING
    private int Within(int offset)
    {
        foreach (var (from, to) in marks.Tables)
        {
            if (offset > from && offset < to)
            {
                return asm.At(starts[from]) + (offset - from);
            }
        }

        throw new InvalidOperationException("the emission names a place in the middle of an instruction");
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=583D3A
    // Broiler-Falsified-If: an entry, a step, a table's distance or a place in a constant is not where its instruction was rendered to
    // Broiler-Human:        PENDING
    private X86Code? Placed(X86Code code, out string? reason)
    {
        reason = null;

        // The first byte is where the code is entered in both, and in some lists it says that there is nothing.
        int There(int offset) => offset <= 0 ? offset : offset == length ? asm.Position : starts[offset] >= 0 ? asm.At(starts[offset]) : Within(offset);

        int[] All(int[] offsets)
        {
            var moved = new int[offsets.Length];

            for (var index = 0; index < moved.Length; index++)
            {
                moved[index] = There(offsets[index]);
            }

            return moved;
        }

        int[][] Each(int[][] many) => Array.ConvertAll(many, each => each is null ? null! : All(each));

        if (!asm.Finish())
        {
            reason = "a place in the arm64 code is out of an instruction's reach";
            return null;
        }

        foreach (var (at, to) in places)
        {
            asm.Patch(at, (uint)There(to));
        }

        foreach (var (at, to, from) in distances)
        {
            asm.Set(at, There(to) - There(from));
        }

        return new X86Code(asm.Room, asm.Position, All(code.Units), Each(code.Entries), Each(code.Steps), All(code.Fronts), All(code.Stubs));
    }
}
