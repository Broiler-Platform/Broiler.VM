// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   18
// Annotated:        18/18
// Exempt:           0
// Human-reviewed:   0/18
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  0/10 max
// Unverified:       18
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>A pattern's code in memory that can be run, and what enters it.</summary>
/// <remarks>
/// The code comes back whenever it needs something, with where to go on written down, so all that is managed happens here, between two entries: work is charged for, a stack is made longer, and the few steps
/// that have to ask a table are done. An exception of the account leaves from here, and the code is not on the stack then.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9274BE
// Broiler-Human:        PENDING
internal sealed unsafe class UbcX86Pattern(UbcPattern pattern, X86PatternBytes code, UbcMappedCode mapped) : UbcPatternCode
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E1CC6C
    // Broiler-Human:        PENDING
    private const int WayCells = 4;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A42C03
    // Broiler-Human:        PENDING
    private const int WriteCells = 2;

    /// <summary>What each of the two stacks starts with, in ways and in writes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=50347C
    // Broiler-Human:        PENDING
    private const int First = 256;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2AB6CB
    // Broiler-Human:        PENDING
    public override long Bytes => code.Length;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2E38D4
    // Broiler-Human:        PENDING
    protected override void Release() => mapped.Dispose();

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2D4B1E
    // Broiler-Falsified-If: a text or a stack moves while the code runs, or an exception crosses it
    // Broiler-Human:        PENDING
    public override UbcPatternEnd Look(ReadOnlySpan<char> text, int start, bool here, Span<int> slots, ulong paid, UbcPatternRoom room)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan((uint)start, (uint)text.Length);
        ArgumentOutOfRangeException.ThrowIfLessThan(slots.Length, pattern.Slots);

        if (room.RegisterCells.Length < pattern.Registers)
        {
            room.RegisterCells = GC.AllocateUninitializedArray<int>(Math.Max(pattern.Registers, 32), pinned: true);
        }

        if (room.WayCells.Length == 0)
        {
            room.WayCells = GC.AllocateUninitializedArray<int>(First * WayCells, pinned: true);
            room.WriteCells = GC.AllocateUninitializedArray<int>(First * WriteCells, pinned: true);
        }

        room.RegisterCells.AsSpan(0, pattern.Registers).Fill(-1);

        fixed (char* first = text)
        {
            // An empty text has no address, and none of it is read.
            var context = new X86PatternContext
            {
                Text = first,
                Length = text.Length,
                Position = start,
                Registers = Address(room.RegisterCells),
                Way = null,
                Paid = paid,
                Origin = start,
                Split = pattern.Pairs && start > 0 && start < text.Length && char.IsHighSurrogate(text[start - 1]) && char.IsLowSurrogate(text[start]) ? start : -1,
                Here = here ? 1 : 0,
                Resume = mapped.Address + (here ? code.Once : code.Search),
            };

            Stacks(ref context, room);
            context.Way = context.Ways;
            context.Write = context.Writes;

            // Until more is asked for than was paid, nothing is charged; from then on it is as if nothing had been paid.
            var free = true;

            while (true)
            {
                ((delegate* unmanaged<X86PatternContext*, void>)mapped.Address)(&context);

                switch ((X86PatternExit)context.Exit)
                {
                    case X86PatternExit.Match:
                        room.RegisterCells.AsSpan(0, pattern.Slots).CopyTo(slots);
                        slots[0] = (int)context.Origin;
                        slots[1] = (int)context.Position;
                        return UbcPatternEnd.Match;

                    case X86PatternExit.Pay:
                        Pay(ref context, room, ref free);
                        break;

                    case X86PatternExit.Ways:
                        if (context.Way - context.Ways >= (long)room.Ways * WayCells)
                        {
                            return UbcPatternEnd.Ways;
                        }

                        room.WayCells = Longer(room.WayCells, room.Ways * (long)WayCells);
                        Stacks(ref context, room);
                        break;

                    case X86PatternExit.Writes:
                        if (context.Write - context.Writes >= (long)room.Writes * WriteCells)
                        {
                            return UbcPatternEnd.Writes;
                        }

                        room.WriteCells = Longer(room.WriteCells, room.Writes * (long)WriteCells);
                        Stacks(ref context, room);
                        break;

                    case X86PatternExit.Routine:
                        if (Routine(ref context, room, text, ref free) is { } end)
                        {
                            return end;
                        }

                        break;

                    default:
                        return UbcPatternEnd.None;
                }
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BC68E3
    // Broiler-Human:        PENDING
    private static int* Address(int[] pinned) => (int*)System.Runtime.InteropServices.Marshal.UnsafeAddrOfPinnedArrayElement(pinned, 0);

    // Says where the two stacks lie, whose tops keep their distance from the bottom.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=58CDFC
    // Broiler-Falsified-If: the top of a stack is not as far from its bottom as it was
    // Broiler-Human:        PENDING
    private static void Stacks(ref X86PatternContext context, UbcPatternRoom room)
    {
        var way = context.Way - context.Ways;
        var write = context.Write - context.Writes;
        context.Ways = Address(room.WayCells);
        context.Way = context.Ways + way;
        context.WayLimit = context.Ways + Math.Min(room.WayCells.Length, room.Ways * (long)WayCells);
        context.Writes = Address(room.WriteCells);
        context.Write = context.Writes + write;
        context.WriteLimit = context.Writes + Math.Min(room.WriteCells.Length, room.Writes * (long)WriteCells);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7EDE85
    // Broiler-Human:        PENDING
    private static int[] Longer(int[] cells, long most)
    {
        var longer = GC.AllocateUninitializedArray<int>((int)Math.Min(Math.Max(cells.Length * 2L, 4), most), pinned: true);
        cells.AsSpan(0, Math.Min(cells.Length, longer.Length)).CopyTo(longer);
        return longer;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=FEC1C6
    // Broiler-Falsified-If: a look is charged other sums, or at other points, than the library's own machine charges
    // Broiler-Human:        PENDING
    private static void Pay(ref X86PatternContext context, UbcPatternRoom room, ref bool free)
    {
        if (free)
        {
            free = false;
            room.Charge(UbcPatternRoom.Block);
            context.Paid = UbcPatternRoom.Block;
        }

        if (context.Spent > context.Paid)
        {
            var blocks = (context.Spent - context.Paid + UbcPatternRoom.Block - 1) / UbcPatternRoom.Block;
            room.Charge(blocks * UbcPatternRoom.Block);
            context.Paid += blocks * UbcPatternRoom.Block;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B182A6
    // Broiler-Human:        PENDING
    private static void Afford(ulong cost, ref X86PatternContext context, UbcPatternRoom room, ref bool free)
    {
        context.Spent += cost;

        if (context.Spent > context.Paid)
        {
            Pay(ref context, room, ref free);
        }
    }

    // Does the step the code came back for, and answers how the look ends if it ends here.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=FBDDEF
    // Broiler-Falsified-If: a step that is done here answers otherwise than the contract says of it
    // Broiler-Human:        PENDING
    private UbcPatternEnd? Routine(ref X86PatternContext context, UbcPatternRoom room, ReadOnlySpan<char> text, ref bool free)
    {
        var step = pattern.Steps[(int)context.Step];

        if (step.Op == UbcPatternOp.Strings)
        {
            return Strings(ref context, room, text, ref free);
        }

        if (!Again(step, ref context, room, text, ref free))
        {
            context.Resume = mapped.Address + code.Fail;
        }

        return null;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=006A82
    // Broiler-Human:        PENDING
    private bool Again(UbcPatternStep step, ref X86PatternContext context, UbcPatternRoom room, ReadOnlySpan<char> text, ref bool free)
    {
        int from = -1, to = -1;

        foreach (var group in pattern.Groups(step.A, step.B))
        {
            if (context.Registers[2 * group] >= 0 && context.Registers[(2 * group) + 1] >= 0)
            {
                (from, to) = (context.Registers[2 * group], context.Registers[(2 * group) + 1]);
                break;
            }
        }

        if (to <= from)
        {
            return true;
        }

        Afford((ulong)(to - from), ref context, room, ref free);
        var at = (int)context.Position;

        for (var read = step.Backward ? to : from; step.Backward ? read > from : read < to;)
        {
            if (!Next(text, at, step.Backward, context.Split, out var found, out var foundStep))
            {
                return false;
            }

            Next(text, read, step.Backward, context.Split, out var wanted, out var wantedStep);

            if (wanted != found && !(step.Op == UbcPatternOp.AgainFolded && pattern.Fold!(wanted) == pattern.Fold(found)))
            {
                return false;
            }

            read += wantedStep;
            at += foundStep;
        }

        context.Position = at;
        return true;
    }

    // The strings that begin with the character at the position, from the one after the last that was tried on, then the single characters, then nothing.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=35F1EF
    // Broiler-Human:        PENDING
    private UbcPatternEnd? Strings(ref X86PatternContext context, UbcPatternRoom room, ReadOnlySpan<char> text, ref bool free)
    {
        var step = pattern.Steps[(int)context.Step];
        var table = pattern.Strings(step.A);
        var from = (int)context.Position;
        var next = (int)context.Kept;
        var group = Next(text, from, table.Backward, context.Split, out var key, out _) ? Array.BinarySearch(table.Keys, table.Folded ? pattern.Fold!(key) : key) : -1;
        var strings = group >= 0 ? table.Groups[group] : [];

        for (next = Math.Max(next, 0); next < strings.Length; next++)
        {
            var end = from;
            var holds = true;

            for (var index = 0; index < strings[next].Length && holds; index++)
            {
                Afford(1, ref context, room, ref free);
                var wanted = strings[next][table.Backward ? strings[next].Length - 1 - index : index];
                holds = Next(text, end, table.Backward, context.Split, out var found, out var width) && (table.Folded ? pattern.Fold!(found) : found) == wanted;
                end += width;
            }

            if (holds)
            {
                context.Position = end;
                return Leave(ref context, room, from, next + 1);
            }
        }

        var test = pattern.Steps[(int)context.Step + 1];

        if (next == strings.Length)
        {
            Afford((ulong)test.Cost, ref context, room, ref free);

            if (Next(text, from, test.Backward, context.Split, out var character, out var width) && Holds(test, character))
            {
                context.Position = from + width;
                return step.B != 0 ? Leave(ref context, room, from, strings.Length + 1) : null;
            }
        }

        if (step.B == 0)
        {
            context.Resume = mapped.Address + code.Fail;
        }

        return null;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4006AC
    // Broiler-Human:        PENDING
    private UbcPatternEnd? Leave(ref X86PatternContext context, UbcPatternRoom room, int from, int next)
    {
        var top = context.Way - context.Ways;

        if (top >= (long)room.Ways * WayCells)
        {
            return UbcPatternEnd.Ways;
        }

        if (context.Way >= context.WayLimit)
        {
            room.WayCells = Longer(room.WayCells, room.Ways * (long)WayCells);
            Stacks(ref context, room);
        }

        context.Way[0] = code.Again[(int)context.Step];
        context.Way[1] = from;
        context.Way[2] = (int)((byte*)context.Write - (byte*)context.Writes);
        context.Way[3] = next;
        context.Way += WayCells;
        return null;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F10273
    // Broiler-Human:        PENDING
    private bool Holds(UbcPatternStep test, int character)
    {
        switch (test.Op)
        {
            case UbcPatternOp.One:
                return character == test.A;

            case UbcPatternOp.Set:
                var bounds = pattern.Set(test.A);
                var (low, high) = (0, (bounds.Length / 2) - 1);

                while (low <= high)
                {
                    var middle = (low + high) >> 1;

                    if (character < bounds[2 * middle])
                    {
                        high = middle - 1;
                    }
                    else if (character > bounds[(2 * middle) + 1])
                    {
                        low = middle + 1;
                    }
                    else
                    {
                        return true;
                    }
                }

                return false;

            case UbcPatternOp.NoLineEnd:
                return character is not (0x0A or 0x0D or 0x2028 or 0x2029);

            default:
                return true;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=870CB7
    // Broiler-Human:        PENDING
    private bool Next(ReadOnlySpan<char> text, int position, bool backward, long split, out int character, out int width)
    {
        if (backward ? position == 0 : position == text.Length)
        {
            character = width = 0;
            return false;
        }

        var at = backward ? position - 1 : position;
        character = text[at];
        width = backward ? -1 : 1;
        var other = at + width;

        if (!pattern.Pairs || (uint)other >= (uint)text.Length || Math.Max(at, other) == split)
        {
            return true;
        }

        var (high, low) = backward ? (text[other], (char)character) : ((char)character, text[other]);

        if (char.IsHighSurrogate(high) && char.IsLowSurrogate(low))
        {
            character = char.ConvertToUtf32(high, low);
            width *= 2;
        }

        return true;
    }
}
