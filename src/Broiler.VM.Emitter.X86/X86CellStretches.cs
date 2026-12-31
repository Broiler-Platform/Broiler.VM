// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   64
// Annotated:        64/64
// Exempt:           21
// Human-reviewed:   0/64
// IP risk:          Low
// Security risk:    Critical
// Criteria:         41/40
// Resource impact:  2/10 max
// Unverified:       64
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Numerics;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>The part that writes a stretch of arithmetic a second time, for numbers that stay in registers.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=7FDF79
// Broiler-Falsified-If: a stretch leaves another value in a cell, goes another way or costs other fuel than its steps written one by one
// Broiler-Human:        PENDING
internal sealed partial class X86CellEmitter
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5B3409
    // Broiler-Human:        PENDING
    private Stretch? quick;

    /// <summary>The copy of a stretch of steps that knows what it computes to be numbers.</summary>
    /// <remarks>
    /// <para>
    /// <b>Beside a step stands a routine that may leave anything in its cell, and both ways go on at the same place.</b> So a step can rely on nothing the one before it made: it asks each tag again and
    /// gets each number from memory, and where several steps compute with each other's results, that is most of what they do. Such a stretch is written twice. The copy that execution comes to keeps what
    /// it computes in registers, a whole number as one, and knows what it has seen to be a number. Where it meets anything else, or a case that is the routine's, it writes down what only a register
    /// has and goes on in the other copy at the step it was at. That one is the steps as they are written everywhere, and nothing leads back from it before the stretch ends.
    /// </para>
    /// <para>
    /// <b>A stretch has one way in and as many out as it has jumps.</b> Nobody is called on it, so that nothing it has seen of a cell or a block changes but by its own steps.
    /// </para>
    /// <para>
    /// <b>A variable's number is in its cell as soon as it is made.</b> An operand's is not, because the steps that follow mostly use it up: it is written on the ways out that lead to a step which
    /// reads it, and at the end where it still waits.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=475706
    // Broiler-Falsified-If: a register is taken for a cell's value that the cell does not have, or a way out leaves a cell another step reads unwritten
    // Broiler-Human:        PENDING
    private sealed class Stretch(X86CellEmitter code)
    {
        // How much there is to be saved before a stretch is worth a second copy, how many steps one has at the most, and how many operands may be nowhere but in registers, all of which a way out writes.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4D7EE2
        // Broiler-Human:        PENDING
        private const int Worth = 4, Most = 96, MostOwing = 6;

        // What a stretch may take for each of its steps, and what a single one can take with its ways out. One that has used up the first goes on in the other copy.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=066E91
        // Broiler-Human:        PENDING
        private const int EachBytes = 80, StepBytes = 640;

        // The bytes one operand takes that a way out writes down, and those of the code beside an element's.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=EFA3A3
        // Broiler-Human:        PENDING
        private const int OwedBytes = 26, BesideBytes = 48;

        /// <summary>A length the quick copy of so many steps does not pass, with all that stands beside it.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6F2F4C
        // Broiler-Falsified-If: a quick copy is longer
        // Broiler-Human:        PENDING
        internal static ulong Bound(int steps) => StepBytes + (EachBytes * (ulong)steps);

        // The numbers of the registers a cell's value may be in: the vectors come first and the general ones behind them.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0BDCCE
        // Broiler-Human:        PENDING
        private const int General = 16;

        /// <summary>What a general register has of a number.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=8B3511
        // Broiler-Human:        PENDING
        private enum Sort : byte
        {
            None,

            /// <summary>The number.</summary>
            Exact,

            /// <summary>The number but for the sign of a zero.</summary>
            Near,

            /// <summary>The lowest thirty-two bits of its whole part and nothing else to rely on.</summary>
            Low,
        }

        /// <summary>What is known of a cell since the stretch began.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3D8EC1
        // Broiler-Human:        PENDING
        private struct Cell
        {
            internal int Stretch;

            // The registers that have its number, a whole number and the address of the block it names, or minus one.
            internal sbyte Number, Whole, Block;

            // What the second has, whether only in its lower half, as a number with a sign, and two to which power it is no further from zero than.
            internal Sort Sort;
            internal bool Narrow;
            internal byte Bits;

            // Whether the cell holds a number, whether its memory has the tag of one, and whether its number is in a register alone.
            internal bool Is, Tagged, Owing;
        }

        private readonly X86Assembler asm = code.asm;
        private readonly UbcCellLayout layout = code.layout;
        private readonly int[] owner = new int[General * 2];
        private readonly int[] asked = new int[General * 2];
        private readonly ulong[] live = new ulong[Most + 1];
        private Cell[] cells = [];
        private int stretch, clock, version, owing, from, to, at, first, passing, spent;
        private uint allowed, pinned;
        private bool taken;
        private (int Step, int Version, int Label) way;

        // ---- which steps ---------------------------------------------------------------------------

        /// <summary>
        /// The step behind the stretch that begins at <paramref name="from"/>; or the complement of a step where none does that is worth it, and none before that step does either.
        /// </summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=70F237
        // Broiler-Falsified-If: something may arrive at a step within it, or its fuel has to be tested before its end
        // Broiler-Human:        PENDING
        internal static int End(ReadOnlySpan<UbcCellStep> steps, ReadOnlySpan<bool> targeted, int from)
        {
            var saved = 0;
            var fuel = 0;
            var at = from;

            for (; at < steps.Length && at - from < Most; at++)
            {
                ref readonly var step = ref steps[at];
                fuel += step.Fuel + step.Then;

                if ((at != from && (targeted[at] || step.Enters)) || fuel >= DebtThreshold || (step.Target >= 0 && step.Target <= at) || Saves(steps, from, at) is var saves && saves < 0)
                {
                    break;
                }

                saved += saves;
            }

            return saved >= Worth ? at : ~Math.Max(at, from + 1);
        }

        // How much the step's quick form saves, or minus one for a step that has none.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=36282F
        // Broiler-Human:        PENDING
        private static int Saves(ReadOnlySpan<UbcCellStep> steps, int from, int at)
        {
            ref readonly var step = ref steps[at];

            switch (step.Kind)
            {
                case UbcCellKind.None or UbcCellKind.Plain or UbcCellKind.Copy or UbcCellKind.Reach:
                    return 0;

                case UbcCellKind.Compute:
                    return step.Operation == UbcCellOperation.Keep ? 1 : 2;

                case UbcCellKind.Element or UbcCellKind.SetElement:
                    return 1;

                // Two values that are asked to be the same are often no numbers.
                case UbcCellKind.Compare or UbcCellKind.CompareJump:
                    return step.Operation is not (UbcCellOperation.Equal or UbcCellOperation.NotEqual) || step.Left == UbcCellStep.Immediate || step.Right == UbcCellStep.Immediate ||
                        Computed(steps, from, at, step.Left) || Computed(steps, from, at, step.Right) ? 1 : -1;

                case UbcCellKind.TestJump:
                    return Computed(steps, from, at, step.Left) ? 1 : -1;

                default:
                    return -1;
            }
        }

        // Whether the stretch computed what is in a cell.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=C52DDE
        // Broiler-Human:        PENDING
        private static bool Computed(ReadOnlySpan<UbcCellStep> steps, int from, int at, int cell)
        {
            while (--at >= from)
            {
                if (Writes(in steps[at]) == cell)
                {
                    return steps[at].Kind == UbcCellKind.Compute;
                }
            }

            return false;
        }

        // The cell a step of a stretch writes, or minus one.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=779FF5
        // Broiler-Falsified-If: a step writes another cell
        // Broiler-Human:        PENDING
        private static int Writes(in UbcCellStep step) => step.Kind is UbcCellKind.None or UbcCellKind.CompareJump or UbcCellKind.TestJump or UbcCellKind.SetElement ? -1 : step.Destination;

        // The cells it reads, or numbers below zero.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=E00252
        // Broiler-Falsified-If: a step reads another cell
        // Broiler-Human:        PENDING
        private static (int First, int Second, int Third) Reads(in UbcCellStep step) => step.Kind switch
        {
            UbcCellKind.Compute or UbcCellKind.Compare or UbcCellKind.CompareJump => (step.Left, step.Right, -1),
            UbcCellKind.Copy or UbcCellKind.TestJump => (step.Left, -1, -1),
            UbcCellKind.Element => (step.Places![0].Cell, step.Places[1].Cell, -1),
            UbcCellKind.SetElement => (step.Places![0].Cell, step.Places[1].Cell, step.Places[2].Cell),
            _ => (-1, -1, -1),
        };

        // ---- the stretch ---------------------------------------------------------------------------

        /// <summary>Writes both copies of the steps from <paramref name="from"/> up to <paramref name="to"/>, the ordinary one behind the unit.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=D24FC8
        // Broiler-Falsified-If: the two copies come together with other fuel uncounted, or with an operand that waits in one of them alone
        // Broiler-Human:        PENDING
        internal void Write(int from, int to, int operands)
        {
            (this.from, this.to) = (from, to);
            passing = Math.Min(operands, 64);
            stretch++;
            version++;
            owing = 0;
            way = (-1, 0, 0);
            Array.Fill(owner, -1);

            if (code.cells + 2 > cells.Length)
            {
                Array.Resize(ref cells, Math.Max(code.cells + 2, cells.Length * 2));
            }

            // Reading a raw block's elements and going through blocks takes the registers from r8 to r10.
            var calls = false;
            live[to - from] = Waits(to - 1);

            for (var step = to - 1; step >= from; step--)
            {
                ref readonly var its = ref code.source.ItemRef(step);
                calls |= its.Kind is UbcCellKind.Element or UbcCellKind.SetElement or UbcCellKind.Reach;
                var needed = live[step + 1 - from] | (its.Target >= 0 ? Waits(step) : 0);
                var (one, two, three) = Reads(in its);
                live[step - from] = (needed & ~Bit(Writes(in its))) | Bit(one) | Bit(two) | Bit(three);
            }

            const uint Others = (1u << R11) | (1u << 14), Shared = (1u << R8) | (1u << R9) | (1u << R10), Arguments = (1u << 6) | (1u << 7);
            allowed = ((Others | (code.windows ? 0 : Arguments) | (calls ? 0 : Shared)) << General) | (code.windows ? 0x3Cu : 0xFFFCu);
            code.Forget();
            first = asm.Label();
            var joined = asm.Label();
            var begins = code.pending;
            var before = asm.Position;
            spent = 0;

            for (at = from; at < to; at++)
            {
                ref readonly var step = ref code.source.ItemRef(at);
                pinned = 0;
                taken = false;

                if (spent + (asm.Position - before) > EachBytes * (to - from))
                {
                    asm.Jump(Leave());
                    break;
                }

                code.pending += step.Fuel;
                code.at = at;
                Step(in step);
                Free(live[at + 1 - from]);
            }

            for (var register = 0; at == to && register < owner.Length; register++)
            {
                if (owner[register] is var cell && cell >= 0 && Of(cell).Owing)
                {
                    Down(cell);
                }
            }

            // Where it goes on in the other copy, nothing of what is behind has been counted here.
            for (; at < to; at++)
            {
                ref readonly var step = ref code.source.ItemRef(at);
                code.pending = step.Target >= 0 ? 0 : code.pending + step.Fuel;
            }

            asm.Bind(joined);
            code.Forget();
            var (ends, entry) = (code.pending, first);
            code.Put(() => Ordinary(from, to, entry, begins, ends, joined));
        }

        // The other copy.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=2D01BF
        // Broiler-Falsified-If: a step relies on one before it, or is told other fuel than has run up when the quick copy leaves there
        // Broiler-Human:        PENDING
        private void Ordinary(int from, int to, int entry, int begins, int ends, int joined)
        {
            code.pending = begins;

            for (var index = from; index < to; index++)
            {
                ref readonly var step = ref code.source.ItemRef(index);
                code.Forget();
                asm.Bind(index == from ? entry : code.labels[index]);
                code.pending += step.Fuel;
                code.at = index;
                code.Step(in step, index + 1 == to ? joined : code.labels[index + 1]);
            }

            if (code.pending != ends)
            {
                throw new InvalidOperationException($"a stretch ends with {ends} uncounted and its other copy with {code.pending}");
            }

            asm.Jump(joined);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=3401F2
        // Broiler-Human:        PENDING
        private void Step(in UbcCellStep step)
        {
            switch (step.Kind)
            {
                case UbcCellKind.None: return;
                case UbcCellKind.Plain: Plain(in step); return;
                case UbcCellKind.Copy: Copy(in step); return;
                case UbcCellKind.Compute: Compute(in step); return;
                case UbcCellKind.Compare or UbcCellKind.CompareJump: Compare(in step); return;
                case UbcCellKind.TestJump: Test(in step); return;
                case UbcCellKind.Reach: Reach(in step); return;
                case UbcCellKind.Element: Element(in step); return;
                case UbcCellKind.SetElement: SetElement(in step); return;
                default: throw new InvalidOperationException($"a cell step of kind {step.Kind} has no quick form");
            }
        }

        // ---- what is known of cells ----------------------------------------------------------------

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=35A273
        // Broiler-Human:        PENDING
        private bool Passing(int cell) => (uint)cell < (uint)passing;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3FE3FE
        // Broiler-Human:        PENDING
        private ulong Bit(int cell) => Passing(cell) ? 1UL << cell : 0;

        // The operands that wait behind a step, there and where it goes. All do where nobody says.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=427A9B
        // Broiler-Falsified-If: an operand is left out that is read behind the stretch
        // Broiler-Human:        PENDING
        private ulong Waits(int step)
        {
            ref readonly var its = ref code.source.ItemRef(step);
            return its.Waiting is 0 or > 64 ? ulong.MaxValue : ((1UL << (its.Waiting - 1)) - 1) | Bit(Writes(in its));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=DC2D0D
        // Broiler-Human:        PENDING
        private ref Cell Of(int cell)
        {
            ref var known = ref cells[cell];

            if (known.Stretch != stretch)
            {
                known = new Cell { Stretch = stretch, Number = -1, Whole = -1, Block = -1 };
            }

            return ref known;
        }

        // Whether the stretch reads what is in a cell once the step is done.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=FE932C
        // Broiler-Human:        PENDING
        private bool Again(int cell) => Reader(cell) >= 0;

        // The next step that reads what is in a cell now or once the step is done, or minus one.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=8D2742
        // Broiler-Human:        PENDING
        private int Reader(int cell)
        {
            if (Writes(in code.source.ItemRef(at)) == cell && !taken)
            {
                return -1;
            }

            for (var next = at + 1; next < to; next++)
            {
                ref readonly var step = ref code.source.ItemRef(next);
                var (one, two, three) = Reads(in step);

                if (one == cell || two == cell || three == cell)
                {
                    return next;
                }

                if (Writes(in step) == cell)
                {
                    return -1;
                }
            }

            return -1;
        }

        // What the next step that reads the cell the step writes takes it for: a number, one it wants whole, or anything.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=3C7945
        // Broiler-Human:        PENDING
        private (bool Number, bool Whole) Wanted(int cell)
        {
            var held = taken;
            taken = true;
            var next = Reader(cell);
            taken = held;

            if (next < 0)
            {
                return default;
            }

            ref readonly var step = ref code.source.ItemRef(next);
            return step.Kind switch
            {
                UbcCellKind.Compute => (true, step.Operation is UbcCellOperation.Or or UbcCellOperation.And or UbcCellOperation.Xor or UbcCellOperation.ShiftLeft or UbcCellOperation.ShiftRight or
                    UbcCellOperation.ShiftRightUnsigned or UbcCellOperation.Remainder),
                UbcCellKind.Compare or UbcCellKind.CompareJump => (true, false),
                UbcCellKind.Element or UbcCellKind.SetElement when step.Places![1].Cell == cell => (true, true),
                _ => default,
            };
        }

        // Whether what a register has of a cell is still needed once the step is done.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=3426B7
        // Broiler-Falsified-If: a register is given up that alone has a value somebody reads
        // Broiler-Human:        PENDING
        private bool Lasts(int cell) =>
            Writes(in code.source.ItemRef(at)) != cell && (Passing(cell) ? (live[at + 1 - from] >> cell & 1) != 0 && (Of(cell).Owing || Again(cell)) : Again(cell));

        // ---- registers -----------------------------------------------------------------------------

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BF0115
        // Broiler-Human:        PENDING
        private int Pin(int register)
        {
            pinned |= 1u << register;
            asked[register] = ++clock;
            return register;
        }

        // A register that is free from here on and for the step: one that nobody has, or the one that was asked for longest ago.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=520E2C
        // Broiler-Falsified-If: what the register alone had of a cell is lost, or the step still needs it
        // Broiler-Human:        PENDING
        private int Take(bool general)
        {
            var best = -1;

            for (var left = allowed & ~pinned & (general ? 0xFFFF0000u : 0xFFFFu); left != 0; left &= left - 1)
            {
                var register = BitOperations.TrailingZeroCount(left);

                if (owner[register] < 0)
                {
                    best = register;
                    break;
                }

                if (best < 0 || asked[register] < asked[best])
                {
                    best = register;
                }
            }

            if (best < 0)
            {
                throw new InvalidOperationException("a step needs more registers than there are");
            }

            Release(best);
            return Pin(best) & (General - 1);
        }

        // Has a general register's number in rcx as well, and the register be free for the step: a third operand would be one too many where there are but two.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9F28C5
        // Broiler-Human:        PENDING
        private int Aside(int register, bool wide)
        {
            code.R(wide, register, Rcx, 0x89);                          // mov rcx, r
            pinned &= ~(1u << (General + register));
            return Rcx;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D851B3
        // Broiler-Falsified-If: what the register alone had of a cell is lost
        // Broiler-Human:        PENDING
        private void Release(int register)
        {
            if (owner[register] is var cell && cell < 0)
            {
                return;
            }

            ref var known = ref Of(cell);

            if (register < General)
            {
                if (known.Owing && known.Sort != Sort.Exact)
                {
                    Down(cell);
                }

                known.Number = -1;
            }
            else if (known.Whole == register - General)
            {
                if (known.Owing && known.Number < 0)
                {
                    Down(cell);
                }

                known.Whole = -1;
                known.Sort = Sort.None;
            }
            else
            {
                known.Block = -1;
            }

            owner[register] = -1;
            version += known.Owing ? 1 : 0;
        }

        // Nothing of what was known of a cell's value holds any more, and nobody needs it.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=1FF8CE
        // Broiler-Falsified-If: a register is still taken to have the cell's value
        // Broiler-Human:        PENDING
        private ref Cell New(int cell)
        {
            ref var known = ref Of(cell);

            if (known.Number >= 0)
            {
                owner[known.Number] = -1;
            }

            if (known.Whole >= 0)
            {
                owner[General + known.Whole] = -1;
            }

            if (known.Block >= 0)
            {
                owner[General + known.Block] = -1;
            }

            owing -= known.Owing ? 1 : 0;
            version += known.Owing ? 1 : 0;
            known = new Cell { Stretch = stretch, Number = -1, Whole = -1, Block = -1, Tagged = known.Tagged };
            return ref known;
        }

        // Gives up what is known of the operands nobody reads behind the step.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=275DEB
        // Broiler-Human:        PENDING
        private void Free(ulong needed)
        {
            for (var left = allowed; left != 0; left &= left - 1)
            {
                if (owner[BitOperations.TrailingZeroCount(left)] is var cell && Passing(cell) && (needed >> cell & 1) == 0)
                {
                    New(cell);
                }
            }
        }

        /// <summary>Has a cell hold the number the step made, which is in the registers given.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=830A9A
        // Broiler-Falsified-If: the cell's memory is left with another number and nobody knows
        // Broiler-Human:        PENDING
        private void Define(int cell, int number, int whole = -1, Sort sort = Sort.None, bool narrow = false, int bits = 0)
        {
            taken = true;
            ref var known = ref New(cell);
            known.Is = true;

            if (number >= 0)
            {
                known.Number = (sbyte)number;
                owner[Pin(number)] = cell;
            }

            if (whole >= 0)
            {
                known.Whole = (sbyte)whole;
                (known.Sort, known.Narrow, known.Bits) = (sort, narrow, (byte)bits);
                owner[Pin(General + whole)] = cell;
            }

            if (!Passing(cell))
            {
                // A variable that is whole is mostly asked for as any other number later, so what is written stays.
                _ = Number(cell);
                Down(cell);
                return;
            }

            known.Owing = true;
            version++;

            if (++owing > MostOwing)
            {
                var oldest = -1;

                for (var register = 0; register < owner.Length; register++)
                {
                    if (owner[register] is var other && other >= 0 && other != cell && Of(other).Owing && (oldest < 0 || asked[register] < asked[oldest]))
                    {
                        oldest = register;
                    }
                }

                Down(owner[oldest]);
            }
        }

        // Writes the number of a cell into its memory.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=6B1DF7
        // Broiler-Falsified-If: the memory has another number afterwards, or another tag than a number's
        // Broiler-Human:        PENDING
        private void Down(int cell)
        {
            ref var known = ref Of(cell);
            Down(cell, known.Number, known.Whole, known.Narrow, known.Tagged);
            owing -= known.Owing ? 1 : 0;
            version += known.Owing ? 1 : 0;
            known.Owing = false;
            known.Tagged = true;
        }

        // The same with what was known of it, for a way out. It changes xmm0 and no flag.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D21197
        // Broiler-Falsified-If: another number than the register's is written
        // Broiler-Human:        PENDING
        private void Down(int cell, int number, int whole, bool narrow, bool tagged)
        {
            if (number < 0)
            {
                Converted(0, whole, narrow);
                number = 0;
            }

            code.M(0xF2, false, number, Rbx, (cell * layout.Size) + layout.Number, 0x0F, 0x11); // movsd [number], xmm

            if (!tagged)
            {
                code.WriteTag(Rbx, cell * layout.Size, layout.NumberTag);
            }
        }

        // ---- ways out ------------------------------------------------------------------------------

        /// <summary>Where the quick copy goes when the step is the other one's to do: nothing of what the step reads has been given up yet.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=FDABC5
        // Broiler-Falsified-If: the other copy reads a cell whose number is in a register alone
        // Broiler-Human:        PENDING
        private int Leave()
        {
            if (taken)
            {
                throw new InvalidOperationException("a step cannot be left once an operand is given up");
            }

            if (way.Step != at || way.Version != version)
            {
                way = (at, version, Out(at == from ? first : code.labels[at], live[at - from]));
            }

            return way.Label;
        }

        // The label of what writes down the operands that are needed at another label and goes there, which is that one where there are none.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=CD312A
        // Broiler-Falsified-If: an operand that is needed there and is in a register alone is not written, or another number is
        // Broiler-Human:        PENDING
        private int Out(int label, ulong needed)
        {
            if (owing == 0)
            {
                return label;
            }

            Span<int> met = stackalloc int[MostOwing + 1];
            var count = 0;

            for (var left = allowed; left != 0; left &= left - 1)
            {
                if (owner[BitOperations.TrailingZeroCount(left)] is var cell && cell >= 0 && Of(cell).Owing && (needed >> cell & 1) != 0 && !met[..count].Contains(cell))
                {
                    met[count++] = cell;
                }
            }

            if (count == 0)
            {
                return label;
            }

            var through = asm.Label();
            var written = new (int Cell, Cell Known)[count];
            spent += (OwedBytes * count) + 5;

            for (var index = 0; index < count; index++)
            {
                written[index] = (met[index], Of(met[index]));
            }

            code.Put(() =>
            {
                asm.Bind(through);

                foreach (var (cell, known) in written)
                {
                    Down(cell, known.Number, known.Whole, known.Narrow, known.Tagged);
                }

                asm.Jump(label);
            });
            return through;
        }

        // ---- operands ------------------------------------------------------------------------------

        // An instruction of two registers with a prefix.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=EE2397
        // Broiler-Human:        PENDING
        private void V(byte prefix, bool wide, int register, int other, params ReadOnlySpan<byte> opcode)
        {
            code.Prefixes(prefix, wide, register, other);
            asm.Raw(opcode);
            asm.Raw((byte)(0xC0 | ((register & 7) << 3) | (other & 7)));
        }

        // The number a general register has in a vector.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CF04E7
        // Broiler-Human:        PENDING
        private void Converted(int vector, int whole, bool narrow)
        {
            V(0, false, vector, vector, 0x0F, 0x57);                    // xorps xmm, xmm
            V(0xF2, !narrow, vector, whole, 0x0F, 0x2A);                // cvtsi2sd xmm, r
        }

        // A number the step itself has, in a vector. It changes rax.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3BDA92
        // Broiler-Human:        PENDING
        private void Constant(int vector, ulong bits)
        {
            if (bits == 0)
            {
                V(0, false, vector, vector, 0x0F, 0x57);
                return;
            }

            code.Word(Rax, bits);
            V(0x66, true, vector, Rax, 0x0F, 0x6E);                     // movq xmm, rax
        }

        // Leaves unless the cell holds a number.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=086C7C
        // Broiler-Falsified-If: a cell is taken for a number that is none
        // Broiler-Human:        PENDING
        private void Ask(int cell)
        {
            ref var known = ref Of(cell);

            if (!known.Is)
            {
                code.CompareTag(Rbx, cell * layout.Size, layout.NumberTag);
                asm.Jump(X86Condition.NotEqual, Leave());
                known.Is = known.Tagged = true;
            }
        }

        // The vector that has a cell's number.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=005F07
        // Broiler-Falsified-If: the register has another number than the cell
        // Broiler-Human:        PENDING
        private int Number(int cell)
        {
            ref var known = ref Of(cell);

            if (known.Number >= 0)
            {
                return Pin(known.Number);
            }

            if (known.Sort == Sort.Exact)
            {
                Pin(General + known.Whole);
                known.Number = (sbyte)Take(false);
                Converted(known.Number, known.Whole, known.Narrow);
            }
            else
            {
                Ask(cell);
                known.Number = (sbyte)Take(false);
                code.M(0xF2, false, known.Number, Rbx, (cell * layout.Size) + layout.Number, 0x0F, 0x10); // movsd xmm, [number]
            }

            owner[known.Number] = cell;
            return known.Number;
        }

        // The general register whose lowest thirty-two bits are those of the whole part of a cell's number.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=9D2C36
        // Broiler-Falsified-If: the bits are others than the language's conversion gives
        // Broiler-Human:        PENDING
        private int Low(int cell)
        {
            ref var known = ref Of(cell);

            if (known.Whole >= 0)
            {
                return Pin(General + known.Whole) - General;
            }

            Ask(cell);

            if (known.Number >= 0)
            {
                Pin(known.Number);
            }

            var register = Take(true);

            if (known.Number >= 0)
            {
                V(0xF2, true, register, known.Number, 0x0F, 0x2C);      // cvttsd2si r64, xmm
            }
            else
            {
                code.M(0xF2, true, register, Rbx, (cell * layout.Size) + layout.Number, 0x0F, 0x2C);
            }

            code.R(true, 7, register, 0x83);                            // cmp r64, 1
            asm.Raw(0x01);
            asm.Jump(X86Condition.Overflow, Leave());
            known.Whole = (sbyte)register;
            (known.Sort, known.Narrow, known.Bits) = (Sort.Low, false, 63);
            owner[General + register] = cell;
            return register;
        }

        // Has the whole of a register be the number, and not its lower half alone.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=7C407A
        // Broiler-Human:        PENDING
        private int Wide(int cell)
        {
            ref var known = ref Of(cell);
            Pin(General + known.Whole);

            if (known.Narrow)
            {
                code.R(true, known.Whole, known.Whole, 0x63);           // movsxd r64, r32
                known.Narrow = false;
            }

            return known.Whole;
        }

        // The register an operation begins with that changes it: the operand's own where nobody asks for what is in there again, or another with a copy. The step cannot be left after this.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=3F3341
        // Broiler-Falsified-If: an operand is changed that is read again
        // Broiler-Human:        PENDING
        private int Into(int cell, bool general, bool wide = true)
        {
            ref var known = ref Of(cell);
            var register = general ? known.Whole : known.Number;

            if (Lasts(cell))
            {
                var copy = Take(general);

                if (general)
                {
                    code.R(wide, register, copy, 0x89);                 // mov copy, r
                }
                else
                {
                    V(0, false, copy, register, 0x0F, 0x28);            // movaps copy, xmm
                }

                taken = true;
                return copy;
            }

            taken = true;
            owner[general ? General + register : register] = -1;
            version += known.Owing ? 1 : 0;

            if (general)
            {
                known.Whole = -1;
                known.Sort = Sort.None;
            }
            else
            {
                known.Number = -1;
            }

            // What nobody reads again need not be written either.
            if (known.Owing && known.Number < 0 && known.Sort != Sort.Exact)
            {
                known.Owing = false;
                owing--;
            }

            return register;
        }

        // ---- steps ---------------------------------------------------------------------------------

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=4B3A6F
        // Broiler-Falsified-If: the cell holds another value than the step's
        // Broiler-Human:        PENDING
        private void Plain(in UbcCellStep step)
        {
            var cell = step.Destination * layout.Size;
            ref var known = ref New(step.Destination);
            code.Word(Rax, step.Bits);
            code.Write64(Rbx, cell + layout.Number, Rax);

            if (step.Tag != layout.NumberTag || !known.Tagged)
            {
                code.WriteTag(Rbx, cell, step.Tag);
            }

            known.Is = known.Tagged = step.Tag == layout.NumberTag;
        }

        // Has a cell hold what is in xmm0, whatever that is.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=6AE353
        // Broiler-Falsified-If: anything is still known of the cell
        // Broiler-Human:        PENDING
        private void Anything(int cell)
        {
            code.WriteCell(Rbx, cell * layout.Size);
            New(cell).Tagged = false;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=EBB9DA
        // Broiler-Falsified-If: the destination holds another value than the cell
        // Broiler-Human:        PENDING
        private void Copy(in UbcCellStep step)
        {
            if (Of(step.Left).Is)
            {
                Keep(step.Left, step.Destination);
                return;
            }

            code.ReadCell(Rbx, step.Left * layout.Size);
            Anything(step.Destination);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=1A3E78
        // Broiler-Falsified-If: the destination holds another number than the cell
        // Broiler-Human:        PENDING
        private void Keep(int cell, int destination)
        {
            if (cell == destination)
            {
                Ask(cell);
                return;
            }

            if (Of(cell).Sort != Sort.Exact)
            {
                _ = Number(cell);
            }

            var known = Of(cell);
            var number = -1;
            var whole = -1;
            _ = known.Number >= 0 ? Pin(known.Number) : 0;
            _ = known.Whole >= 0 ? Pin(General + known.Whole) : 0;
            var lasts = Lasts(cell);

            // Both registers go along where nobody asks for them again. A copy is made of the one that has the number, and of a whole one beside it where an index is wanted.
            if (known.Whole >= 0 && (!lasts || known.Number < 0 || Wanted(destination).Whole))
            {
                whole = Into(cell, general: true);
                taken = false;
            }

            if (known.Number >= 0)
            {
                number = Into(cell, general: false);
            }

            Define(destination, number, whole, known.Sort, known.Narrow, known.Bits);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=2938EB
        // Broiler-Falsified-If: an answer differs from the ordinary step's for the same numbers
        // Broiler-Human:        PENDING
        private void Compute(in UbcCellStep step)
        {
            switch (step.Operation)
            {
                case UbcCellOperation.Keep:
                    Keep(step.Left, step.Destination);
                    return;

                case UbcCellOperation.Add or UbcCellOperation.Subtract when Sum(in step):
                    return;

                case UbcCellOperation.Add: Arithmetic(in step, 0x58); return;
                case UbcCellOperation.Subtract: Arithmetic(in step, 0x5C); return;
                case UbcCellOperation.Multiply: Arithmetic(in step, 0x59); return;
                case UbcCellOperation.Divide: Arithmetic(in step, 0x5E); return;
                case UbcCellOperation.Remainder: Remainder(in step); return;

                case UbcCellOperation.Negate:
                    {
                        V(0x66, true, Number(step.Left), Rax, 0x0F, 0x7E); // movq rax, xmm
                        asm.Raw(0x48, 0x0F, 0xBA, 0xF8, 63);            // btc rax, 63
                        var into = Into(step.Left, general: false);
                        V(0x66, true, into, Rax, 0x0F, 0x6E);           // movq xmm, rax
                        Define(step.Destination, into);
                        return;
                    }

                default:
                    Bits(in step);
                    return;
            }
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=93E887
        // Broiler-Falsified-If: the answer is another than the operation's for the two numbers in their order
        // Broiler-Human:        PENDING
        private void Arithmetic(in UbcCellStep step, byte operation)
        {
            int into;

            if (step.Left == UbcCellStep.Immediate)
            {
                var number = Number(step.Right);
                into = Take(false);
                taken = true;
                Constant(into, step.Bits);
                V(0xF2, false, into, number, 0x0F, operation);
            }
            else
            {
                _ = Number(step.Left);

                if (step.Right == UbcCellStep.Immediate)
                {
                    into = Into(step.Left, general: false);
                    Constant(1, step.Bits);
                    V(0xF2, false, into, 1, 0x0F, operation);
                }
                else if (step.Right == step.Left)
                {
                    into = Into(step.Left, general: false);
                    V(0xF2, false, into, into, 0x0F, operation);
                }
                else if (Of(step.Right).Number >= 0 || Of(step.Right).Sort == Sort.Exact || Again(step.Right))
                {
                    var other = Number(step.Right);
                    into = Into(step.Left, general: false);
                    V(0xF2, false, into, other, 0x0F, operation);
                }
                else
                {
                    Ask(step.Right);
                    into = Into(step.Left, general: false);
                    code.M(0xF2, false, into, Rbx, (step.Right * layout.Size) + layout.Number, 0x0F, operation);
                }
            }

            Define(step.Destination, into);
        }

        // Whether an operand is known to be whole: a cell's register, or a constant that fits an instruction. One that is only near its number will do beside a constant that is not zero, which the
        // sign of a zero is lost in.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=894ADD
        // Broiler-Falsified-If: it says so of a number that is not, or of a zero whose sign shows
        // Broiler-Human:        PENDING
        private bool Integral(int cell, ulong bits, bool near, out int constant)
        {
            constant = 0;

            if (cell != UbcCellStep.Immediate)
            {
                return Of(cell).Sort == Sort.Exact || (near && Of(cell).Sort == Sort.Near);
            }

            var number = BitConverter.UInt64BitsToDouble(bits);
            constant = (int)number;
            return constant == number && constant != int.MinValue && (constant != 0 || bits == 0);
        }

        /// <summary>Adds or subtracts two whole numbers as such, or answers false where they are not known to be, or are better had as any others.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=483A51
        // Broiler-Falsified-If: the answer is not the exact sum, or a zero of another sign
        // Broiler-Human:        PENDING
        private bool Sum(in UbcCellStep step)
        {
            var (left, right) = (step.Left, step.Right);
            var subtracts = step.Operation == UbcCellOperation.Subtract;
            var fixes = left == UbcCellStep.Immediate || right == UbcCellStep.Immediate;

            if (!Integral(left, step.Bits, fixes && step.Bits != 0, out var one) || !Integral(right, step.Bits, fixes && step.Bits != 0, out var two))
            {
                return false;
            }

            var bits = Math.Max(left == UbcCellStep.Immediate ? 31 : Of(left).Bits, right == UbcCellStep.Immediate ? 31 : Of(right).Bits) + 1;

            if (bits > 52 || (!Wanted(step.Destination).Whole && (left == UbcCellStep.Immediate || Of(left).Number >= 0) && (right == UbcCellStep.Immediate || Of(right).Number >= 0)))
            {
                return false;
            }

            if (left == UbcCellStep.Immediate && !subtracts)
            {
                (left, right, two) = (right, left, one);
            }

            int into;

            if (left == UbcCellStep.Immediate)
            {
                var other = Wide(right);
                into = Take(true);
                taken = true;
                code.R(true, 0, into, 0xC7);                            // mov r64, imm32
                asm.Imm32(one);
                code.R(true, other, into, 0x29);                        // sub into, other
            }
            else if (right == UbcCellStep.Immediate)
            {
                var whole = Wide(left);
                into = Lasts(left) ? Take(true) : Into(left, general: true);
                taken = true;
                code.M(0, true, into, whole, subtracts ? -two : two, 0x8D); // lea into, [r+two]
            }
            else
            {
                var other = Aside(Wide(right), wide: true);
                _ = Wide(left);
                into = Into(left, general: true);
                code.R(true, other, into, subtracts ? (byte)0x29 : (byte)0x01);
            }

            Define(step.Destination, -1, into, Sort.Exact, narrow: false, bits);
            return true;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=969B2C
        // Broiler-Falsified-If: the answer is another than the language's for the lowest bits of the two
        // Broiler-Human:        PENDING
        private void Bits(in UbcCellStep step)
        {
            var (left, right) = (step.Left, step.Right);
            var constant = left == UbcCellStep.Immediate || right == UbcCellStep.Immediate ? ToWord(BitConverter.UInt64BitsToDouble(step.Bits)) : 0;
            var (letter, number) = step.Operation switch
            {
                UbcCellOperation.Or => ((byte)0x09, 1),
                UbcCellOperation.And => ((byte)0x21, 4),
                UbcCellOperation.Xor => ((byte)0x31, 6),
                UbcCellOperation.ShiftLeft => ((byte)0xD3, 4),
                UbcCellOperation.ShiftRight => ((byte)0xD3, 7),
                UbcCellOperation.ShiftRightUnsigned => ((byte)0xD3, 5),
                _ => throw new InvalidOperationException($"{step.Operation} is no operation a cell step computes"),
            };
            var shifts = letter == 0xD3;

            if (left == UbcCellStep.Immediate && !shifts)
            {
                (left, right) = (right, left);
            }

            // A shift takes its count from cl, and that is a register to spare for the others too.
            if (right != UbcCellStep.Immediate)
            {
                _ = Aside(Low(right), wide: false);
            }

            int into;

            if (left == UbcCellStep.Immediate)
            {
                into = Take(true);
                taken = true;
                code.R(false, 0, into, 0xC7);                           // mov r32, imm32
                asm.Imm32(constant);
            }
            else
            {
                _ = Low(left);
                into = Into(left, general: true, wide: false);
            }

            var narrow = step.Operation != UbcCellOperation.ShiftRightUnsigned;

            if (right != UbcCellStep.Immediate)
            {
                code.R(false, shifts ? number : Rcx, into, letter);
            }
            else if (shifts)
            {
                if ((constant & 31) != 0)
                {
                    code.R(false, number, into, 0xC1);
                    asm.Raw((byte)(constant & 31));
                }
                else if (!narrow)
                {
                    code.R(false, into, into, 0x89);                    // mov r32, r32: nothing is left above
                }
            }
            else if (constant != 0 || step.Operation == UbcCellOperation.And)
            {
                var small = constant is >= sbyte.MinValue and <= sbyte.MaxValue;
                code.R(false, number, into, small ? (byte)0x83 : (byte)0x81);

                if (small)
                {
                    asm.Raw((byte)constant);
                }
                else
                {
                    asm.Imm32(constant);
                }

                narrow = step.Operation != UbcCellOperation.And || constant < 0;
            }

            Define(step.Destination, -1, into, Sort.Exact, narrow, step.Operation == UbcCellOperation.ShiftRightUnsigned ? 32 : 31);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D03924
        // Broiler-Falsified-If: the answer of two whole numbers above zero is not their remainder
        // Broiler-Human:        PENDING
        private void Remainder(in UbcCellStep step)
        {
            var left = Above(Rax, step.Left, step.Bits);
            var right = Above(Rcx, step.Right, step.Bits);
            var into = Take(true);
            var wide = asm.Label();
            var done = asm.Label();
            taken = true;

            if (Math.Max(left, right) > 32)
            {
                code.R(true, Rax, Rdx, 0x89);                           // mov rdx, rax
                code.R(true, Rcx, Rdx, 0x09);                           // or rdx, rcx
                code.R(true, 5, Rdx, 0xC1);                             // shr rdx, 32
                asm.Raw(32);
                asm.Jump(X86Condition.NotEqual, wide);
            }

            code.R(false, Rdx, Rdx, 0x31);                              // xor edx, edx
            code.R(false, 6, Rcx, 0xF7);                                // div ecx

            if (Math.Max(left, right) > 32)
            {
                asm.Jump(done);
                asm.Bind(wide);
                code.R(false, Rdx, Rdx, 0x31);
                code.R(true, 6, Rcx, 0xF7);                             // div rcx
                asm.Bind(done);
            }

            code.R(true, Rdx, into, 0x89);                              // mov into, rdx
            Define(step.Destination, -1, into, Sort.Exact, narrow: false, Math.Min(left, right) <= 32 ? 32 : 63);
        }

        // Leaves unless an operand is a whole number above zero, which is in the register afterwards. The answer is two to which power it is no further from zero than.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=960F99
        // Broiler-Falsified-If: the register has another number than the operand, or one that is not above zero
        // Broiler-Human:        PENDING
        private int Above(int register, int cell, ulong bits)
        {
            if (cell == UbcCellStep.Immediate)
            {
                var value = BitConverter.UInt64BitsToDouble(bits);

                if (value >= 1 && value <= int.MaxValue && value == Math.Truncate(value))
                {
                    code.Word(register, (ulong)value);
                    return 31;
                }

                asm.Jump(Leave());
                code.Word(register, 1);
                return 31;
            }

            var held = 63;

            if (Of(cell).Sort is Sort.Exact or Sort.Near)
            {
                var whole = Wide(cell);
                code.R(true, whole, register, 0x89);                    // mov register, r
                pinned &= ~(1u << (General + whole));
                held = Of(cell).Bits;
            }
            else
            {
                var number = Number(cell);
                V(0xF2, true, register, number, 0x0F, 0x2C);            // cvttsd2si r64, xmm
                Converted(1, register, narrow: false);
                V(0x66, false, 1, number, 0x0F, 0x2E);                  // ucomisd xmm1, xmm
                asm.Jump(X86Condition.NotEqual, Leave());
                asm.Jump(X86Condition.Parity, Leave());
            }

            code.R(true, register, register, 0x85);                     // test r64, r64
            asm.Jump(X86Condition.LessOrEqual, Leave());
            return held;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D61214
        // Broiler-Falsified-If: a comparison with a NaN is true, or goes the way of a true one
        // Broiler-Human:        PENDING
        private void Compare(in UbcCellStep step)
        {
            var jumps = step.Kind == UbcCellKind.CompareJump;
            var equality = step.Operation is UbcCellOperation.Equal or UbcCellOperation.NotEqual;
            var sense = step.Operation == UbcCellOperation.NotEqual ? !step.Sense : step.Sense;
            var (left, right) = (step.Left, step.Right);
            var whole = Integral(left, step.Bits, near: true, out var one) & Integral(right, step.Bits, near: true, out var two);
            X86Condition condition;

            if (whole)
            {
                condition = step.Operation switch
                {
                    UbcCellOperation.Less => X86Condition.Less,
                    UbcCellOperation.LessOrEqual => X86Condition.LessOrEqual,
                    UbcCellOperation.Greater => X86Condition.Greater,
                    UbcCellOperation.GreaterOrEqual => X86Condition.GreaterOrEqual,
                    _ => X86Condition.Equal,
                };

                if (left == UbcCellStep.Immediate)
                {
                    (left, right, two) = (right, left, one);
                    condition = condition switch
                    {
                        X86Condition.Less => X86Condition.Greater,
                        X86Condition.LessOrEqual => X86Condition.GreaterOrEqual,
                        X86Condition.Greater => X86Condition.Less,
                        X86Condition.GreaterOrEqual => X86Condition.LessOrEqual,
                        _ => condition,
                    };
                }

                var narrow = Of(left).Narrow && (right == UbcCellStep.Immediate || Of(right).Narrow);
                var first = narrow ? Low(left) : Wide(left);
                var second = right == UbcCellStep.Immediate ? -1 : narrow ? Low(right) : Wide(right);
                Counts(jumps);

                if (second >= 0)
                {
                    code.R(!narrow, second, first, 0x39);               // cmp first, second
                }
                else
                {
                    code.R(!narrow, 7, first, 0x81);                    // cmp first, imm32
                    asm.Imm32(two);
                }

                condition = sense ? condition : (X86Condition)((byte)condition ^ 1);
            }
            else
            {
                // `above` and `above or equal` are false for a NaN, so `less` is asked as `greater` with its operands exchanged.
                if (step.Operation is UbcCellOperation.Less or UbcCellOperation.LessOrEqual)
                {
                    (left, right) = (right, left);
                }

                var first = left == UbcCellStep.Immediate ? 1 : Number(left);
                var second = right == UbcCellStep.Immediate ? 1 : Number(right);

                if (left == UbcCellStep.Immediate || right == UbcCellStep.Immediate)
                {
                    Constant(1, step.Bits);
                }

                Counts(jumps);
                V(0x66, false, first, second, 0x0F, 0x2E);              // ucomisd first, second
                condition = equality ? X86Condition.Equal : step.Operation is UbcCellOperation.Less or UbcCellOperation.Greater ? X86Condition.Above : X86Condition.AboveOrEqual;

                // The inverse of `above` is taken on a NaN too, which is what a comparison that is not true asks.
                condition = sense ? condition : (X86Condition)((byte)condition ^ 1);
            }

            var parity = equality && !whole;

            if (jumps)
            {
                if (step.Then != 0)
                {
                    code.CountQuietly(step.Then);
                }

                var target = Out(code.labels[step.Target], Waits(at));
                var next = asm.Label();

                if (parity)
                {
                    asm.Jump(X86Condition.Parity, sense ? next : target);
                }

                asm.Jump(condition, target);
                asm.Bind(next);
                return;
            }

            asm.Raw(0x0F, (byte)(0x90 | (byte)condition), 0xC0);        // setcc al

            if (parity)
            {
                asm.Raw(0x0F, sense ? (byte)0x9B : (byte)0x9A, 0xC1);   // setnp | setp cl
                asm.Raw(sense ? (byte)0x20 : (byte)0x08, 0xC8);         // and | or al, cl
            }

            asm.Raw(0x0F, 0xB6, 0xC0);                                  // movzx eax, al
            Converted(0, Rax, narrow: true);
            New(step.Destination).Tagged = false;
            code.M(0xF2, false, 0, Rbx, (step.Destination * layout.Size) + layout.Number, 0x0F, 0x11);
            code.WriteTag(Rbx, step.Destination * layout.Size, layout.TruthTag);
        }

        // What has run up is counted before a jump's comparison, which nothing may come between and its flags.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=911AD3
        // Broiler-Human:        PENDING
        private void Counts(bool jumps)
        {
            if (jumps)
            {
                code.Flush();
            }
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=DF4C43
        // Broiler-Falsified-If: a NaN or a zero is true
        // Broiler-Human:        PENDING
        private void Test(in UbcCellStep step)
        {
            var next = asm.Label();

            if (Of(step.Left).Sort is Sort.Exact or Sort.Near)
            {
                var narrow = Of(step.Left).Narrow;
                var whole = Low(step.Left);
                Counts(true);
                var target = Out(code.labels[step.Target], Waits(at));
                code.R(!narrow, whole, whole, 0x85);                    // test r, r
                asm.Jump(step.Sense ? X86Condition.NotEqual : X86Condition.Equal, target);
            }
            else
            {
                var number = Number(step.Left);
                Counts(true);
                var target = Out(code.labels[step.Target], Waits(at));
                V(0, false, 1, 1, 0x0F, 0x57);                          // xorps xmm1, xmm1
                V(0x66, false, 1, number, 0x0F, 0x2E);                  // ucomisd xmm1, xmm
                asm.Jump(X86Condition.Parity, step.Sense ? next : target);
                asm.Jump(step.Sense ? X86Condition.NotEqual : X86Condition.Equal, target);
            }

            asm.Bind(next);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=48E97C
        // Broiler-Falsified-If: an empty slot is answered as a value, or the destination holds another value than the slot
        // Broiler-Human:        PENDING
        private void Reach(in UbcCellStep step)
        {
            var wanted = Wanted(step.Destination).Number;
            var into = wanted ? Take(false) : 0;
            var slot = code.Record(in step, Leave());

            if (wanted)
            {
                code.CompareTag(Rax, slot, layout.NumberTag);
                asm.Jump(X86Condition.NotEqual, Leave());
                code.M(0xF2, false, into, Rax, slot + layout.Number, 0x0F, 0x10);
                Define(step.Destination, into);
                return;
            }

            code.CompareTag(Rax, slot, layout.EmptyTag);
            asm.Jump(X86Condition.Equal, Leave());
            code.ReadCell(Rax, slot);
            Anything(step.Destination);
        }

        /// <summary>The register with the address of the laid block a place names, which the cell keeps. It changes r9 and r10.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=DA3702
        // Broiler-Falsified-If: the register has the address of a block of another kind, or one that was given back
        // Broiler-Human:        PENDING
        private int Block(in UbcCellPlace place)
        {
            // The receiver is behind the cells, and a place that is neither is kept by nobody.
            var cell = place.Cell >= 0 ? place.Cell : place.Cell == UbcCellPlace.Receiver ? code.cells + 1 : -1;

            if (cell >= 0 && Of(cell).Block >= 0)
            {
                return Pin(General + Of(cell).Block) - General;
            }

            if (cell >= 0 && Of(cell).Is)
            {
                asm.Jump(Leave());
            }

            var register = Take(true);
            var (from, offset) = code.Where(in place, R10);
            code.CompareTag(from, offset, layout.LaidTag);
            asm.Jump(X86Condition.NotEqual, Leave());
            code.Deref(from, offset, register, Leave());

            if (cell >= 0)
            {
                Of(cell).Block = (sbyte)register;
                owner[General + register] = cell;
            }

            return register;
        }

        /// <summary>The number at a place as an index in edx. It changes xmm1.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=ED02C8
        // Broiler-Falsified-If: edx is not the whole number the place holds, or one that is below zero passes for an index
        // Broiler-Human:        PENDING
        private void Index(in UbcCellPlace place)
        {
            if (place.Cell < 0)
            {
                code.Index(in place, Leave());
                return;
            }

            ref var known = ref Of(place.Cell);

            if (known.Sort is not (Sort.Exact or Sort.Near))
            {
                if (known.Whole >= 0)
                {
                    Release(General + known.Whole);
                }

                var number = Number(place.Cell);
                var register = Take(true);
                V(0xF2, false, register, number, 0x0F, 0x2C);           // cvttsd2si r32, xmm
                Converted(1, register, narrow: true);
                V(0x66, false, 1, number, 0x0F, 0x2E);                  // ucomisd xmm1, xmm
                asm.Jump(X86Condition.NotEqual, Leave());
                asm.Jump(X86Condition.Parity, Leave());
                known.Whole = (sbyte)register;
                (known.Sort, known.Narrow, known.Bits) = (Sort.Near, true, 31);
                owner[General + register] = place.Cell;
            }

            var whole = Pin(General + known.Whole) - General;
            code.R(false, whole, Rdx, 0x89);                            // mov edx, r32

            if (!known.Narrow)
            {
                code.R(true, whole, Rdx, 0x39);                         // cmp rdx, r64
                asm.Jump(X86Condition.NotEqual, Leave());
            }
        }

        // Leaves in rdx the address of the element edx is the index of, or goes to `raw` where the block's elements are numbers of the machine.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=7754BD
        // Broiler-Falsified-If: rdx is the address of a cell that is no element of the block
        // Broiler-Human:        PENDING
        private void Listed(int block, int raw)
        {
            code.M(0, false, 7, block, UbcBlock.Kind, 0x83);            // cmp dword [block+Kind], Listed
            asm.Raw(UbcBlock.Listed);
            asm.Jump(X86Condition.NotEqual, raw);
            code.M(0, false, Rdx, block, UbcBlock.Filled, 0x3B);        // cmp edx, [block+Filled]
            asm.Jump(X86Condition.AboveOrEqual, Leave());
            asm.Raw(0x48, 0xC1, 0xE2, 0x04);                            // shl rdx, 4
            code.M(0, true, Rdx, block, UbcBlock.Elements, 0x03);       // add rdx, [block+Elements]
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=56362E
        // Broiler-Falsified-If: the destination holds another element, or a hole
        // Broiler-Human:        PENDING
        private void Element(in UbcCellStep step)
        {
            Index(in step.Places![1]);
            var block = Block(in step.Places[0]);
            var wanted = Wanted(step.Destination).Number;
            var into = wanted ? Take(false) : 0;
            var leave = Leave();
            var raw = asm.Label();
            var back = asm.Label();
            Listed(block, raw);

            if (wanted)
            {
                code.CompareTag(Rdx, 0, layout.NumberTag);
                asm.Jump(X86Condition.NotEqual, leave);
                code.M(0xF2, false, into, Rdx, layout.Number, 0x0F, 0x10); // movsd xmm, [number]
            }
            else
            {
                code.CompareTag(Rdx, 0, layout.EmptyTag);
                asm.Jump(X86Condition.Equal, leave);
                code.ReadCell(Rdx, 0);
            }

            asm.Bind(back);

            if (wanted)
            {
                Define(step.Destination, into);
            }
            else
            {
                Anything(step.Destination);
            }

            spent += BesideBytes;
            code.Put(() =>
            {
                asm.Bind(raw);
                code.R(true, block, Rax, 0x89);                         // mov rax, block
                asm.Raw(0xE8);                                          // call reading
                asm.Relative(code.reading);
                asm.Jump(X86Condition.NotEqual, leave);

                if (wanted)
                {
                    V(0, false, into, 0, 0x0F, 0x28);                   // movaps xmm, xmm0
                }

                asm.Jump(back);
            });
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=5E441B
        // Broiler-Falsified-If: an element is written that is not there, or with another value
        // Broiler-Human:        PENDING
        private void SetElement(in UbcCellStep step)
        {
            Index(in step.Places![1]);
            var block = Block(in step.Places[0]);
            var value = step.Places[2];
            var number = value.Cell >= 0 && Of(value.Cell).Is ? Number(value.Cell) : -1;
            var leave = Leave();
            var raw = asm.Label();
            var back = asm.Label();
            Listed(block, raw);
            code.CompareTag(Rdx, 0, layout.EmptyTag);
            asm.Jump(X86Condition.Equal, leave);

            if (number >= 0)
            {
                code.M(0xF2, false, number, Rdx, layout.Number, 0x0F, 0x11); // movsd [number], xmm
                code.WriteTag(Rdx, 0, layout.NumberTag);
            }
            else if (value.Cell == UbcCellPlace.Plain)
            {
                code.Word(Rax, value.Bits);
                code.Write64(Rdx, layout.Number, Rax);
                code.WriteTag(Rdx, 0, value.Tag);
            }
            else
            {
                var (from, offset) = code.Where(in value, Rax);
                code.ReadCell(from, offset);
                code.WriteCell(Rdx, 0);
            }

            asm.Bind(back);
            spent += BesideBytes;
            code.Put(() =>
            {
                asm.Bind(raw);

                if (number >= 0)
                {
                    V(0, false, 0, number, 0x0F, 0x28);                 // movaps xmm0, xmm
                }
                else if (value.Cell >= 0)
                {
                    code.CompareTag(Rbx, value.Cell * layout.Size, layout.NumberTag);
                    asm.Jump(X86Condition.NotEqual, leave);
                    code.M(0xF2, false, 0, Rbx, (value.Cell * layout.Size) + layout.Number, 0x0F, 0x10);
                }
                else if (value.Cell == UbcCellPlace.Plain && value.Tag == layout.NumberTag)
                {
                    Constant(0, value.Bits);
                }
                else
                {
                    asm.Jump(leave);
                }

                code.R(true, block, Rax, 0x89);
                asm.Raw(0xE8);                                          // call writing
                asm.Relative(code.writing);
                asm.Jump(X86Condition.NotEqual, leave);
                asm.Jump(back);
            });
        }
    }
}
