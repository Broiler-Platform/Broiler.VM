// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   74
// Annotated:        74/74
// Exempt:           31
// Human-reviewed:   0/74
// IP risk:          Low
// Security risk:    Critical
// Criteria:         39/36
// Resource impact:  2/10 max
// Unverified:       74
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>Writes a unit a family wrote over cells.</summary>
/// <remarks>
/// <para>
/// <b>A step whose operands are numbers is written here, and the family's routine stands beside it for any others.</b> A cell's
/// number and tag are read and written where they are. Its reference is neither, and a cell that becomes a number keeps
/// whatever reference it had: the tag says that it means nothing.
/// </para>
/// <para>
/// <b>Registers.</b> <c>rbx</c> is the first cell, <c>r12</c> the context and <c>r13</c> the fuel run up; all three survive a
/// call. Everything else is scratch. <c>xmm0</c> is remembered to hold a cell's number, and a cell to hold a number, until
/// the next step something may jump to.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=7FDF79
// Broiler-Falsified-If: a cell's reference is read or written, a cell is taken for a number without its tag having said so on every path, or a routine is told less fuel than has run up
// Broiler-Human:        PENDING
internal sealed partial class X86CellEmitter
{
    /// <summary>The uncharged fuel a jump backwards lets stand.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E9AC73
    // Broiler-Human:        PENDING
    private const int DebtThreshold = 4096;

    // The longest call out of emitted code with what decides where it goes on, and what jumps to it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=067657
    // Broiler-Human:        PENDING
    private const ulong Stub = 56;

    // The longest test of the fuel that has run up, with what stands beside it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7BCA75
    // Broiler-Human:        PENDING
    private const ulong TestBytes = 40;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6EC938
    // Broiler-Human:        PENDING
    private const int Rax = 0, Rcx = 1, Rbx = 3, R12Call = 2;

    private readonly X86Assembler asm;
    private readonly UbcCellLayout layout;
    private readonly bool windows;
    private readonly int settle;

    // Where a call out goes on for any answer but the ones its step knows: at the address, or out.
    private readonly int again;

    // What is written behind the unit, in the order it was put off. The commonest are records, because a program has one or two for every instruction.
    private readonly List<Later> stubs = [];
    private readonly X86CellSet numbers = new();
    private int[] labels = [];
    private int held = -1;
    private int pending;
    private int untested;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=51C0B2
    // Broiler-Human:        PENDING
    internal X86CellEmitter(X86Assembler asm, IUbcCellSource source, bool windows, int leave)
    {
        this.asm = asm;
        this.windows = windows;
        layout = source.CellShape;
        settle = source.SettleRoutine;
        this.leave = leave;
        making = asm.Label();

        through = asm.Labels(source.Routines);
        called = new bool[source.Routines];

        for (var part = 0; part < parts.Length; part++)
        {
            parts[part] = asm.Label();
        }

        reading = asm.Label();
        writing = asm.Label();
        again = asm.Label();
        asm.Bind(again);
        asm.Raw(0x48, 0x85, 0xC0);                                      // test rax, rax
        asm.Jump(X86Condition.Equal, leave);
        asm.Context(Rbx, UbcCellContext.Cells * 8, 0x49, 0x8B);         // mov rbx, [r12+Cells]
        asm.Context(R15 & 7, UbcCellContext.Shared * 8, 0x4D, 0x8B);    // mov r15, [r12+Shared]
        asm.Raw(0xFF, 0xE0);                                            // jmp rax
        Stubs(source);
    }

    /// <summary>A length no code of <paramref name="unit"/> passes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=B15BD2
    // Broiler-Human:        PENDING
    internal static ulong Bound(UbcCellUnit unit)
    {
        ulong bound = 8, cost = 0;
        var steps = unit.Steps.AsSpan();
        var targeted = Targeted(steps);

        for (int index = 0, end = -1, line = 0; index < steps.Length; index++)
        {
            ref readonly var step = ref steps[index];

            if (index >= Math.Abs(line))
            {
                line = Line(steps, targeted, index);
            }

            bound += line > 0 && Shortens(step.Kind) ? ShortBytes : Longest(in step);
            cost += (ulong)(step.Fuel + step.Then);

            if (index >= (end < 0 ? ~end : end))
            {
                end = Stretch.End(steps, targeted, index);
                bound += end > index ? Stretch.Bound(end - index) : 0;
            }
        }

        // A run with no jump in it is tested each time it has cost the threshold.
        return bound + (TestBytes * (cost / DebtThreshold)) + Front(unit);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=A75941
    // Broiler-Human:        PENDING
    private static bool[] Targeted(ReadOnlySpan<UbcCellStep> steps)
    {
        var targeted = new bool[steps.Length];

        foreach (ref readonly var step in steps)
        {
            if (step.Target >= 0)
            {
                targeted[step.Target] = true;
            }
        }

        return targeted;
    }

    // Where the straight line ends that begins at a step, below zero where it is not a long one. Nothing arrives within one and it has no way out but its end, so that so many steps are mostly what
    // begins something and runs once, data written as calls: what would have them faster the next time is not worth its length there.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=B59D4E
    // Broiler-Human:        PENDING
    private static int Line(ReadOnlySpan<UbcCellStep> steps, ReadOnlySpan<bool> targeted, int from)
    {
        const int Long = 1024;
        var at = from + 1;

        while (at < steps.Length && !targeted[at] && !steps[at].Enters && steps[at - 1].Target < 0)
        {
            at++;
        }

        return at - from >= Long ? at : -at;
    }

    // Whether a step is written as a call of its routine in such a line, and a length that does not pass.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=329CF8
    // Broiler-Human:        PENDING
    private static bool Shortens(UbcCellKind kind) => kind is UbcCellKind.Enter or UbcCellKind.Construct or UbcCellKind.Field;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F9424A
    // Broiler-Human:        PENDING
    private const ulong ShortBytes = 72 + Stub;

    /// <summary>A length no code of a step passes, with all that stands beside it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9F2CF9
    // Broiler-Falsified-If: a step is written in more bytes than it answers
    // Broiler-Human:        PENDING
    private static ulong Longest(in UbcCellStep step)
    {
        // What has run up is counted first, and tested before a jump back.
        const ulong Counted = 8, Decided = 16;
        return Counted + (step.Target >= 0 ? TestBytes : 0) + step.Kind switch
        {
            UbcCellKind.None => 0UL,
            UbcCellKind.Plain or UbcCellKind.Copy => 32,
            UbcCellKind.Compute => step.Operation == UbcCellOperation.Remainder ? 192 + Stub : 112 + Stub,
            UbcCellKind.CompareJump => 256 + Stub + Decided,
            UbcCellKind.Compare => 264 + Stub,
            UbcCellKind.TestJump => 128 + Stub + Decided,
            UbcCellKind.Test => 152 + Stub,
            UbcCellKind.TagJump => 48,
            UbcCellKind.IsTag => 80,
            UbcCellKind.ByTag => 48 + Stub,
            UbcCellKind.Count => 40 + Stub,
            UbcCellKind.Argument => 96 + Stub,
            UbcCellKind.NoneJump or UbcCellKind.IsNone => 64 + Stub + Decided,
            UbcCellKind.Jump => 8,
            UbcCellKind.Guard => 16 + Stub,
            UbcCellKind.Call => 64 + Stub,
            UbcCellKind.Fetch => PlaceBytes,
            UbcCellKind.Reach => (LinkBytes * ((ulong)step.Links + 1)) + 48 + Stub,
            UbcCellKind.Put => (LinkBytes * ((ulong)step.Links + 1)) + 48 + PlaceBytes + Stub,
            UbcCellKind.Enter => (step.Act switch { UbcCellAct.None => 0, UbcCellAct.Forward => EnterBytes + (PlaceBytes * (ulong)step.Places!.Length), _ => ActBytes }) +
                EnterBytes + (PlaceBytes * (ulong)step.Places!.Length) + Stub,
            UbcCellKind.HandOn => 64 + EnterBytes + (PlaceBytes * 2) + Stub,
            UbcCellKind.Leave => LeaveBytes + PlaceBytes,
            UbcCellKind.Field or UbcCellKind.SetField => FieldBytes + Stub + (step.Continues ? 24UL : 0),
            UbcCellKind.Element => 208 + Stub,
            UbcCellKind.SetElement => 344 + Stub,
            UbcCellKind.Make or UbcCellKind.MakeEntered => 32 + Stub,
            UbcCellKind.Descends => DescendsBytes + Stub,
            UbcCellKind.MakeListed => ListedBytes + (PlaceBytes * (ulong)step.Places!.Length) + Stub,
            UbcCellKind.Construct => ConstructBytes + EnterBytes + (PlaceBytes * (ulong)step.Places!.Length) + Stub,
            _ => throw new System.InvalidOperationException($"a cell step of kind {step.Kind} has no sequence"),
        };
    }

    /// <summary>Writes the unit, and answers per step the offset execution may arrive at it, or minus one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=7A4D3A
    // Broiler-Falsified-If: a step something may arrive at relies on what the step before it left
    // Broiler-Human:        PENDING
    internal int[] Write(UbcCellUnit unit)
    {
        cells = unit.Cells;
        source = unit.Steps;
        numbers.Over(cells);
        var steps = unit.Steps;
        var entries = new int[steps.Length];
        var targeted = Targeted(steps.AsSpan());
        labels = new int[steps.Length + 1];
        System.Array.Fill(entries, -1);
        Forget();
        pending = untested = 0;

        var named = asm.Labels(labels.Length);

        for (var index = 0; index < labels.Length; index++)
        {
            labels[index] = named + index;
        }

        for (int index = 0, hopeless = 0, line = 0; index < steps.Length; index++)
        {
            ref readonly var step = ref steps.ItemRef(index);

            if (index >= Math.Abs(line))
            {
                line = Line(steps.AsSpan(), targeted, index);
            }

            if (targeted[index] || step.Enters)
            {
                Flush();
                Forget();
            }

            asm.Bind(labels[index]);

            if (step.Enters)
            {
                entries[index] = asm.Position;
            }

            if ((step.Target >= 0 && step.Target <= index) || untested >= DebtThreshold)
            {
                Test();
            }

            if (index >= hopeless && Stretch.End(steps.AsSpan(), targeted, index) is var end && (hopeless = ~end) < 0)
            {
                (quick ??= new Stretch(this)).Write(index, end, unit.Operands);

                for (; index < end; index++)
                {
                    untested += steps.ItemRef(index).Fuel + steps.ItemRef(index).Then;
                }

                index--;
                continue;
            }

            pending += step.Fuel;
            untested += step.Fuel + step.Then;
            at = index;

            if (line > 0 && Shortens(step.Kind))
            {
                Leaves(step);
                continue;
            }

            Step(in step, labels[index + 1]);
        }

        // Nothing falls off a unit's end; what would is a defect the processor reports.
        asm.Bind(labels[steps.Length]);
        asm.Raw(0x0F, 0x0B);                                            // ud2

        for (var stub = 0; stub < stubs.Count; stub++)
        {
            Write(stubs[stub]);
        }

        stubs.Clear();
        return entries;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=22FBFD
    // Broiler-Falsified-If: a step does something other than its kind says
    // Broiler-Human:        PENDING
    private void Step(in UbcCellStep step, int next)
    {
        var copy = step;

        switch (step.Kind)
        {
            case UbcCellKind.None:
                return;

            case UbcCellKind.Plain:
                Constant(step.Destination, step.Bits);
                Tag(step.Destination, step.Tag);
                return;

            case UbcCellKind.Copy:
                Copy(copy);
                return;

            case UbcCellKind.Compute:
                Compute(copy);
                return;

            case UbcCellKind.CompareJump:
            case UbcCellKind.Compare:
                Compare(copy, next);
                return;

            case UbcCellKind.TestJump:
            case UbcCellKind.Test:
                Truth(copy, next);
                return;

            case UbcCellKind.NoneJump:
            case UbcCellKind.IsNone:
                None(copy, next);
                return;

            case UbcCellKind.TagJump:
                Flush();
                At(7, step.Left, layout.Tag, 0x80);                     // cmp byte [tag], imm8
                asm.Raw(step.Tag);

                if (step.Operation == UbcCellOperation.Equal)
                {
                    asm.Jump(X86Condition.NotEqual, step.Sense ? next : labels[step.Target]);
                    High(in step);
                }

                asm.Jump(step.Sense ? X86Condition.Equal : X86Condition.NotEqual, labels[step.Target]);
                return;

            case UbcCellKind.IsTag:
                At(7, step.Left, layout.Tag, 0x80);                     // cmp byte [tag], imm8
                asm.Raw(step.Tag);

                if (step.Operation == UbcCellOperation.Equal)
                {
                    asm.Raw(0x0F, 0x94, 0xC0);                          // sete al
                    High(in step);
                    asm.Raw(0x0F, 0x94, 0xC1, 0x20, 0xC8);              // sete cl; and al, cl

                    if (!step.Sense)
                    {
                        asm.Raw(0x34, 0x01);                            // xor al, 1
                    }
                }
                else
                {
                    asm.Raw(0x0F, step.Sense ? (byte)0x94 : (byte)0x95, 0xC0); // sete | setne al
                }

                Truth(step.Destination);
                return;

            case UbcCellKind.ByTag:
                ByTag(copy);
                return;

            case UbcCellKind.Count:
                HowMany(copy);
                return;

            case UbcCellKind.Argument:
                Argument(copy);
                return;

            case UbcCellKind.Jump:
                Flush();
                asm.Jump(labels[step.Target]);
                return;

            case UbcCellKind.Guard:
                Guard(copy);
                return;

            case UbcCellKind.Call:
                Leaves(copy);
                return;

            case UbcCellKind.Fetch:
                {
                    var (from, offset) = Where(copy.Places![0], Rax);
                    Take(copy.Places[0], from, offset, Rbx, copy.Destination * layout.Size);
                    Written(copy.Destination);
                    return;
                }

            case UbcCellKind.Reach:
                Reach(copy);
                return;

            case UbcCellKind.Put:
                Put(copy);
                return;

            case UbcCellKind.Enter:
                Enter(copy);
                return;

            case UbcCellKind.HandOn:
                HandOn(copy);
                return;

            case UbcCellKind.Leave:
                Leave(copy.Places![0]);
                return;

            case UbcCellKind.Field:
                Field(copy);
                return;

            case UbcCellKind.SetField:
                SetField(copy);
                return;

            case UbcCellKind.Element:
                Element(copy);
                return;

            case UbcCellKind.SetElement:
                SetElement(copy);
                return;

            case UbcCellKind.Make:
                Make(copy);
                return;

            case UbcCellKind.MakeEntered:
                MakeEntered(copy);
                return;

            case UbcCellKind.Descends:
                Descends(copy);
                return;

            case UbcCellKind.MakeListed:
                MakeListed(copy);
                return;

            case UbcCellKind.Construct:
                Enter(copy);
                return;

            default:
                throw new System.InvalidOperationException($"a cell step of kind {step.Kind} has no sequence");
        }
    }

    // Compares the upper half of the left cell's number with that of the step's: zero and one have nothing in the lower one.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=ED3E79
    // Broiler-Human:        PENDING
    private void High(in UbcCellStep step) => Compare(Rbx, (step.Left * layout.Size) + layout.Number + 4, (int)(step.Bits >> 32));

    /// <summary>Goes to the step's routine, which does not come back, unless the cell has a tag.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E2DE67
    // Broiler-Falsified-If: the step goes on with a cell of the tag it guards against
    // Broiler-Human:        PENDING
    private void Guard(UbcCellStep step)
    {
        var missing = asm.Label();
        At(7, step.Left, layout.Tag, 0x80);                 // cmp byte [tag], imm8
        asm.Raw(step.Tag);
        asm.Jump(X86Condition.Equal, missing);
        var owed = pending;
        Put(() =>
        {
            asm.Bind(missing);
            Call(step, owed);
            asm.Raw(0x0F, 0x0B);                                        // ud2: its answer is never to go on
        });
    }

    /// <summary>Calls the step's routine, whoever goes on after it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=0E968C
    // Broiler-Falsified-If: a frame the routine entered does not come back to where its answer is taken
    // Broiler-Human:        PENDING
    private void Leaves(UbcCellStep step)
    {
        // A routine that entered a frame has it return to where its answer is taken, and goes on there.
        var back = step.Continues ? asm.Label() : -1;

        if (step.Ends || step.Continues)
        {
            CallHere(step, pending, back);
        }
        else
        {
            Call(step, pending);
        }

        pending = 0;
        Written(step.Destination);

        if (step.Ends)
        {
            return;
        }

        Answered(step, labels);

        if (step.Continues)
        {
            var on = asm.Label();
            asm.Bind(on);
            stubs.Add(new Later(LaterKind.Back, at, back, on));
        }

        pending = step.Then;
    }

    // ---- what is written behind a unit -------------------------------------------------------------

    // The steps of the unit being written, and which of them is.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=475497
    // Broiler-Human:        PENDING
    private System.Collections.Immutable.ImmutableArray<UbcCellStep> source;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=98C321
    // Broiler-Human:        PENDING
    private int at;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=889E26
    // Broiler-Human:        PENDING
    private enum LaterKind : byte
    {
        Written,
        Routine,
        Test,
        Jump,
        Same,
        SameValue,
        OtherValue,
        Holds,
        Truth,
        Field,
        SetField,
        Element,
        Enter,
        Back,
    }

    /// <summary>Something to write behind the unit: which kind, for which step, and the labels and the fuel it needs.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=924D33
    // Broiler-Human:        PENDING
    private readonly record struct Later(
        LaterKind Kind, int Step, int Slow, int One = -1, int Two = -1, int Three = -1, int After = -1, int Owed = 0, Action? Write = null);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=04BE32
    // Broiler-Human:        PENDING
    private void Put(Action write) => stubs.Add(new Later(LaterKind.Written, at, -1, Write: write));

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=FA6345
    // Broiler-Falsified-If: a record is written as another kind than it was put off as, or with its labels exchanged
    // Broiler-Human:        PENDING
    private void Write(in Later later)
    {
        ref readonly var step = ref source.ItemRef(later.Step);

        switch (later.Kind)
        {
            case LaterKind.Written: later.Write!(); break;
            case LaterKind.Routine: Routine(step, later.Slow, later.Owed, later.One); break;
            case LaterKind.Test: Tests(later.Slow, later.One); break;
            case LaterKind.Jump: Jumps(step, later.Slow, later.One); break;
            case LaterKind.Same: Sames(step, later.Slow, later.One, later.Two, later.Three); break;
            case LaterKind.SameValue or LaterKind.OtherValue: SameValues(step, later.Slow, later.One, later.Two, later.Kind == LaterKind.SameValue); break;
            case LaterKind.Holds: Holdings(step, later.Slow, later.One, later.Two, later.Three); break;
            case LaterKind.Truth: Truths(step, later.Slow, later.One); break;
            case LaterKind.Field: Fields(step, later.Slow, later.One, later.Two, later.Three, later.After, later.Owed); break;
            case LaterKind.SetField: SetFields(step, later.Slow, later.One, later.Two, later.After, later.Owed); break;
            case LaterKind.Element: Elements(step, later.Slow, later.One, later.Two, later.Three, later.After, later.Owed); break;
            case LaterKind.Enter: Entered(step, later.Slow, later.One, later.Two, later.Three); break;

            // The answer of a frame a routine entered.
            default:
                asm.Bind(later.Slow);
                WriteCell(Rbx, step.Destination * layout.Size);
                asm.Jump(later.One);
                break;
        }
    }

    /// <summary>What stands beside a test of the fuel: the routine that charges it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=EFB02E
    // Broiler-Human:        PENDING
    private void Tests(int over, int back)
    {
        asm.Bind(over);
        Call(new UbcCellStep { Routine = settle }, 0);
        asm.Jump(back);
    }

    /// <summary>What stands beside a jump on sameness, before its routine.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=92CB1C
    // Broiler-Falsified-If: two cells go the way of what is the same though the family's routine would find them different, or the other way round
    // Broiler-Human:        PENDING
    private void Sames(in UbcCellStep step, int unlike, int same, int other, int entry)
    {
        var routine = asm.Label();
        asm.Bind(unlike);

        if (step.Left != UbcCellStep.Immediate && step.Right != UbcCellStep.Immediate)
        {
            Alike(step, routine);

            if (step.Then != 0 && step.Kind == UbcCellKind.CompareJump)
            {
                CountQuietly(step.Then);
            }

            asm.Jump(X86Condition.Equal, same);
            asm.Jump(other);
        }

        asm.Bind(routine);
        asm.Jump(entry);
    }

    /// <summary>What stands beside a comparison for sameness, before its routine.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=14B35F
    // Broiler-Falsified-If: a truth value is written that the family's routine would not have answered
    // Broiler-Human:        PENDING
    private void SameValues(in UbcCellStep step, int unlike, int written, int entry, bool sense)
    {
        asm.Bind(unlike);

        if (step.Left != UbcCellStep.Immediate && step.Right != UbcCellStep.Immediate)
        {
            var routine = asm.Label();
            Alike(step, routine);
            asm.Raw(0x0F, sense ? (byte)0x94 : (byte)0x95, 0xC0);   // sete | setne al
            asm.Jump(written);
            asm.Bind(routine);
        }

        asm.Jump(entry);
    }

    /// <summary>What stands beside a jump: its routine, whose answer is the way it goes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=BF07BC
    // Broiler-Falsified-If: a jump whose operands are not numbers goes on without its routine, or another way than it answers
    // Broiler-Human:        PENDING
    private void Jumps(in UbcCellStep step, int slow, int next)
    {
        asm.Bind(slow);
        Call(step, 0);
        Answered(step, labels);

        if (step.Then != 0)
        {
            Count(0, step.Then);
        }

        asm.Jump(next);
    }

    /// <summary>What stands beside a test of a value, before its routine: a block is always true, and a text is where it has a unit.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=A48885
    // Broiler-Falsified-If: a value goes another way than the family's routine would have answered
    // Broiler-Human:        PENDING
    private void Holdings(in UbcCellStep step, int slow, int truth, int routine, int untrue)
    {
        asm.Bind(slow);
        asm.Raw(0x3C, layout.EnterTag);                             // cmp al, imm8
        asm.Jump(X86Condition.AboveOrEqual, truth);
        asm.Raw(0x3C, layout.TextTag);                              // cmp al, imm8
        asm.Jump(X86Condition.NotEqual, routine);
        At(Rax, step.Left, layout.Number, 0x8B);                    // mov eax, [word]
        asm.Raw(0x48, 0xC1, 0xE0, 0x04);                            // shl rax, 4
        M(0, true, Rax, R15, UbcShared.HeldAt, 0x03);               // add rax, [r15+HeldAt]
        Read32(Rdx, Rax, UbcHeld.Length);
        R(false, Rdx, Rdx, 0x85);                                   // test edx, edx
        asm.Jump(X86Condition.Equal, untrue);
        asm.Jump(truth);
    }

    /// <summary>The truth value of a block.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=766E95
    // Broiler-Human:        PENDING
    private void Truths(in UbcCellStep step, int truth, int turned)
    {
        asm.Bind(truth);
        asm.Raw(0xB0, step.Sense ? (byte)1 : (byte)0);          // mov al, imm8
        asm.Jump(turned);
    }

    // ---- calls and fuel ----------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E5D890
    // Broiler-Human:        PENDING
    private void Flush()
    {
        if (pending != 0)
        {
            Count(0, pending);                                          // add r13, imm
            pending = 0;
        }
    }

    /// <summary>add, sub or cmp of r13 and a number, in the short form where it fits.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=BDB8E2
    // Broiler-Falsified-If: another number than the one given is added, taken off or compared
    // Broiler-Human:        PENDING
    private void Count(int operation, int value)
    {
        var small = value is >= sbyte.MinValue and <= sbyte.MaxValue;
        asm.Raw(0x49, small ? (byte)0x83 : (byte)0x81, (byte)(0xC5 | (operation << 3)));

        if (small)
        {
            asm.Raw((byte)value);
        }
        else
        {
            asm.Imm32(value);
        }
    }

    /// <summary>Adds to r13 and leaves the flags.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=7F4128
    // Broiler-Falsified-If: the flags change, or another number is added
    // Broiler-Human:        PENDING
    private void CountQuietly(int value) => M(0, true, 13, 13, value, 0x8D); // lea r13, [r13+value]

    /// <summary>Has what has run up charged when it has passed the threshold.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6CE4EE
    // Broiler-Falsified-If: a loop goes round without its fuel being tested
    // Broiler-Human:        PENDING
    private void Test()
    {
        Flush();
        untested = 0;
        var over = asm.Label();
        var back = asm.Label();
        Count(7, DebtThreshold);                                        // cmp r13, imm
        asm.Jump(X86Condition.GreaterOrEqual, over);
        asm.Bind(back);
        held = -1;
        stubs.Add(new Later(LaterKind.Test, at, over, back));
    }

    /// <summary>Calls the step's routine with the fuel run up and <paramref name="owed"/> more.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=12711D
    // Broiler-Falsified-If: a register the convention does not keep is live across the call
    // Broiler-Human:        PENDING
    private void Call(in UbcCellStep step, int owed, int back = -1)
    {
        Arguments(step, owed);
        Returns(back);
        asm.Raw(0xE8);                                                  // call through
        asm.Relative(Through(step.Routine));
        asm.Jump(X86Condition.Above, again);
    }

    /// <summary>What a routine is told: the fuel run up and <paramref name="owed"/> more, where the step is of and its operands.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=7899E3
    // Broiler-Falsified-If: a routine is told of another instruction, other operands or other fuel
    // Broiler-Human:        PENDING
    private void Arguments(in UbcCellStep step, int owed)
    {
        if (owed == 0)
        {
            asm.Raw(windows ? [0x4C, 0x89, 0xE9] : [0x4C, 0x89, 0xEF]); // mov rcx | rdi, r13
        }
        else
        {
            M(0, true, windows ? 1 : 7, 13, owed, 0x8D);                // lea rcx | rdi, [r13+owed]
        }

        Argument(windows ? 2 : 6, (ulong)step.At);
        Argument(windows ? 8 : 2, (ulong)step.Operands);
    }

    /// <summary>
    /// Calls the step's routine from here and not from the one place, for a step that often goes on elsewhere: into a frame its routine entered, or away. What stands behind the call is what the one
    /// place does.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=50FC66
    // Broiler-Falsified-If: a register the convention does not keep is live across the call, or an answer goes another way than it would through the shared code
    // Broiler-Human:        PENDING
    private void CallHere(in UbcCellStep step, int owed, int after)
    {
        asm.Context(Rbx, UbcCellContext.Cells * 8, 0x49, 0x89);         // mov [r12+Cells], rbx
        Arguments(step, owed);
        Returns(after);
        asm.Context(R12Call, (UbcCellContext.FirstRoutine + step.Routine) * 8, 0x41, 0xFF); // call [r12+routine]
        asm.Raw(0x45, 0x31, 0xED);                                      // xor r13d, r13d

        if (step.Ends)
        {
            asm.Jump(again);
            return;
        }

        asm.Raw(0x48, 0x8D, 0x48, 0xFF);                                // lea rcx, [rax-1]
        asm.Raw(0x48, 0x83, 0xF9, 0x01);                                // cmp rcx, 1
        asm.Jump(X86Condition.Above, again);
    }

    // The address a frame the routine enters is to return to, where the step has one.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=83470E
    // Broiler-Falsified-If: a routine is told another address than the one its frame's answer is taken at
    // Broiler-Human:        PENDING
    private void Returns(int after)
    {
        if (after >= 0)
        {
            asm.Raw(windows ? [0x4C, 0x8D, 0x0D] : [0x48, 0x8D, 0x0D]); // lea r9 | rcx, [rip+after]
            asm.Relative(after);
        }
    }

    /// <summary>A register an argument goes in. It changes the flags.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=678016
    // Broiler-Human:        PENDING
    private void Argument(int register, ulong value)
    {
        if (value == 0)
        {
            R(false, register, register, 0x31);                         // xor r32, r32
            return;
        }

        Word(register, value);
    }

    // The label of the code that calls the first routine, behind which are those of the others, and which of them something calls.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=AE1751
    // Broiler-Human:        PENDING
    private readonly int through;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=CB64AC
    // Broiler-Human:        PENDING
    private readonly bool[] called;

    /// <summary>The label of the one place a routine is called from.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=3C145F
    // Broiler-Human:        PENDING
    private int Through(int routine)
    {
        called[routine] = true;
        return through + routine;
    }

    // Longer than what calls a routine and what makes of its answer.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5B85E5
    // Broiler-Human:        PENDING
    private const ulong ThroughBytes = 48;

    /// <summary>
    /// Writes what calls each routine something calls. It says where the frame is, takes the fuel handed over off the count, and comes back with the answer in rax and the flags for it: below for one
    /// that goes on, equal for the second of the two ways there may be, and above for an address to go on at, or zero to leave.
    /// </summary>
    /// <remarks>
    /// It always comes back. A processor that keeps a record of its own of who called ends a process, or stops it for as long as the system takes to mend the record, at a return that does not match;
    /// and any processor foretells returns by such a record.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=A4B85F
    // Broiler-Falsified-If: a return in it answers no call, a routine finds the stack unaligned or without the room its convention gives it, or the count is not empty after it
    // Broiler-Human:        PENDING
    private void Throughs()
    {
        for (var routine = 0; routine < called.Length; routine++)
        {
            if (!called[routine])
            {
                continue;
            }

            asm.Bind(through + routine);
            asm.Context(Rbx, UbcCellContext.Cells * 8, 0x49, 0x89);     // mov [r12+Cells], rbx
            asm.Raw(windows ? [0x48, 0x83, 0xEC, 0x28] : [0x50]);       // sub rsp, 40 | push rax
            asm.Context(R12Call, (UbcCellContext.FirstRoutine + routine) * 8, 0x41, 0xFF); // call [r12+routine]
            asm.Raw(windows ? [0x48, 0x83, 0xC4, 0x28] : [0x59]);       // add rsp, 40 | pop rcx
            asm.Raw(0x45, 0x31, 0xED);                                  // xor r13d, r13d
            asm.Raw(0x48, 0x8D, 0x48, 0xFF);                            // lea rcx, [rax-1]
            asm.Raw(0x48, 0x83, 0xF9, 0x01);                            // cmp rcx, 1
            asm.Raw(0xC3);                                              // ret
        }
    }

    /// <summary>Marks the routines a unit may call.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=C0BFFB
    // Broiler-Falsified-If: a routine the unit calls is left unmarked
    // Broiler-Human:        PENDING
    internal static void Calls(UbcCellUnit unit, bool[] called)
    {
        foreach (ref readonly var step in unit.Steps.AsSpan())
        {
            called[step.Routine] = true;
        }

        if (unit.Front is { } front)
        {
            Mark(front.RecordRoutine);
            Mark(front.ReceiverRoutine);
            Mark(front.ExcessRoutine);
        }

        void Mark(int routine)
        {
            if (routine >= 0)
            {
                called[routine] = true;
            }
        }
    }

    /// <summary>mov register, imm: the shortest form that has the word.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=236A0D
    // Broiler-Human:        PENDING
    private void Word(int register, ulong value)
    {
        if (value <= uint.MaxValue)
        {
            if (register >= 8)
            {
                asm.Raw(0x41);
            }

            asm.Raw((byte)(0xB8 | (register & 7)));
            asm.Imm32((int)(uint)value);
            return;
        }

        asm.Raw(register >= 8 ? (byte)0x49 : (byte)0x48, (byte)(0xB8 | (register & 7)));
        asm.Imm64(value);
    }

    /// <summary>Goes where the answer of a routine called in line says.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=EAED1F
    // Broiler-Falsified-If: an answer that is an address or zero falls through
    // Broiler-Human:        PENDING
    private void Answered(in UbcCellStep step, int[] steps)
    {
        if (step.Target < 0)
        {
            return;
        }

        if (step.Then == 0)
        {
            asm.Jump(X86Condition.Equal, steps[step.Target]);
            return;
        }

        var on = asm.Label();
        asm.Jump(X86Condition.NotEqual, on);
        Count(0, step.Then);
        asm.Jump(steps[step.Target]);
        asm.Bind(on);
    }

    /// <summary>
    /// Stands the step's routine beside it, reached by <paramref name="slow"/>: it goes on where the step does, with the fuel that
    /// is counted after that place taken off.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=0F76EE
    // Broiler-Falsified-If: the fuel the routine was told is counted again
    // Broiler-Human:        PENDING
    private void Beside(UbcCellStep step, int slow)
    {
        var after = asm.Label();
        asm.Bind(after);
        var owed = pending;
        held = -1;
        stubs.Add(new Later(LaterKind.Routine, at, slow, after, Owed: owed));
    }

    /// <summary>
    /// What stands beside a step: its routine, with the fuel that is counted after where it goes on taken off. For a step that <see cref="UbcCellStep.Continues"/>, a frame the routine entered comes back
    /// here too, and goes on at <paramref name="answered"/> with its answer in xmm0.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=831F62
    // Broiler-Falsified-If: a step whose operands are not numbers goes on without its routine, or its fuel is counted twice or not at all
    // Broiler-Human:        PENDING
    private void Routine(in UbcCellStep step, int slow, int owed, int after, int answered = -1)
    {
        var back = step.Continues ? asm.Label() : -1;
        asm.Bind(slow);
        Call(step, owed, back);
        Goes(owed, after);

        if (step.Continues)
        {
            asm.Bind(back);
            Goes(owed, answered);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=B63779
    // Broiler-Falsified-If: what is counted behind the label is counted twice
    // Broiler-Human:        PENDING
    private void Goes(int owed, int to)
    {
        if (owed != 0)
        {
            Count(5, owed);                                             // sub r13, imm
        }

        asm.Jump(to);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=785D4E
    // Broiler-Falsified-If: a cell is read that is not the one behind the texts of one unit that the tag names, or an empty one is an answer
    // Broiler-Human:        PENDING
    private void ByTag(UbcCellStep step)
    {
        const int Behind = UbcShared.Ones * 16;
        var slow = asm.Label();
        At(Rax, step.Left, layout.Tag, 0x0F, 0xB6);                     // movzx eax, byte [tag]
        asm.Raw(0x48, 0xC1, 0xE0, 0x04);                                // shl rax, 4
        M(0, true, Rax, R15, UbcShared.OnesAt, 0x03);                   // add rax, [r15+OnesAt]
        CompareTag(Rax, Behind, layout.EmptyTag);
        asm.Jump(X86Condition.Equal, slow);
        ReadCell(Rax, Behind);
        WriteCell(Rbx, step.Destination * layout.Size);
        Written(step.Destination);
        Beside(step, slow);
    }

    // ---- cells -------------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4B243C
    // Broiler-Human:        PENDING
    private void Forget()
    {
        numbers.Clear();
        held = -1;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=FF6372
    // Broiler-Human:        PENDING
    private void Written(int cell)
    {
        if (cell == UbcCellStep.Any)
        {
            numbers.Clear();
        }

        // A routine keeps no register that is scratch, so nothing is held after one.
        numbers.Remove(cell);
        held = -1;
    }

    /// <summary>The instruction <paramref name="code"/> over a field of a cell.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=7E55CA
    // Broiler-Falsified-If: the field is the reference's
    // Broiler-Human:        PENDING
    private void At(int reg, int cell, int field, params System.ReadOnlySpan<byte> code) =>
        asm.Memory(reg, Rbx, checked((cell * layout.Size) + field), code);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C271E2
    // Broiler-Human:        PENDING
    private void Tag(int cell, byte tag)
    {
        if (tag == layout.NumberTag)
        {
            if (!numbers.Add(cell))
            {
                return;
            }
        }
        else
        {
            numbers.Remove(cell);
        }

        At(0, cell, layout.Tag, 0xC6);                                  // mov byte [tag], imm8
        asm.Raw(tag);
    }

    /// <summary>Writes a number known here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=34DAE2
    // Broiler-Human:        PENDING
    private void Constant(int cell, ulong bits)
    {
        held = held == cell ? -1 : held;

        if (bits == 0)
        {
            At(0, cell, layout.Number, 0x48, 0xC7);                     // mov qword [number], 0
            asm.Imm32(0);
            return;
        }

        Word(Rax, bits);
        At(Rax, cell, layout.Number, 0x48, 0x89);                       // mov [number], rax
    }

    /// <summary>Writes xmm0 as the cell's number.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=760A99
    // Broiler-Human:        PENDING
    private void Store(int cell)
    {
        At(0, cell, layout.Number, 0xF2, 0x0F, 0x11);                   // movsd [number], xmm0
        Tag(cell, layout.NumberTag);
        held = cell;
    }

    /// <summary>Goes to <paramref name="slow"/> unless the cell is a number, or answers false when it is known to be one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A8AC73
    // Broiler-Falsified-If: a cell whose tag was not asked is taken for a number
    // Broiler-Human:        PENDING
    private bool Asks(int cell, int slow)
    {
        if (cell == UbcCellStep.Immediate || numbers.Contains(cell))
        {
            return false;
        }

        At(7, cell, layout.Tag, 0x80);                                  // cmp byte [tag], imm8
        asm.Raw(layout.NumberTag);
        asm.Jump(X86Condition.NotEqual, slow);
        return true;
    }

    /// <summary>Loads a number into an xmm register.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BAFCD4
    // Broiler-Human:        PENDING
    private void Load(int register, int cell, ulong bits)
    {
        if (cell == UbcCellStep.Immediate)
        {
            if (bits == 0)
            {
                asm.Raw(0x0F, 0x57, (byte)(0xC0 | (register * 9)));     // xorps xmm, xmm
                return;
            }

            Word(Rax, bits);
            asm.Raw(0x66, 0x48, 0x0F, 0x6E, (byte)(0xC0 | (register << 3))); // movq xmm, rax
            return;
        }

        if (register == 0 && held == cell)
        {
            return;
        }

        At(register, cell, layout.Number, 0xF2, 0x0F, 0x10);            // movsd xmm, [number]
    }

    /// <summary>The scalar operation <paramref name="code"/> on a register and an operand.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=20CF01
    // Broiler-Human:        PENDING
    private void Against(int register, int cell, ulong bits, int spare, params System.ReadOnlySpan<byte> code)
    {
        if (cell == UbcCellStep.Immediate)
        {
            Load(spare, cell, bits);
            asm.Raw(code);
            asm.Raw((byte)(0xC0 | (register << 3) | spare));
            return;
        }

        At(register, cell, layout.Number, code);
    }

    // ---- steps -------------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=38490D
    // Broiler-Falsified-If: a value whose tag says it is a reference is copied without the routine
    // Broiler-Human:        PENDING
    private void Copy(UbcCellStep step)
    {
        // A number may be in a register; anything else is one move of the whole cell.
        if (numbers.Contains(step.Left))
        {
            Load(0, step.Left, 0);
            Store(step.Destination);
            return;
        }

        ReadCell(Rbx, step.Left * layout.Size);
        WriteCell(Rbx, step.Destination * layout.Size);
        numbers.Remove(step.Destination);
        held = -1;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=35AFD1
    // Broiler-Falsified-If: an answer differs from the routine's for the same two numbers
    // Broiler-Human:        PENDING
    private void Compute(UbcCellStep step)
    {
        var slow = asm.Label();
        var asks = Asks(step.Left, slow);
        asks |= step.Right != step.Left && Asks(step.Right, slow);

        switch (step.Operation)
        {
            case UbcCellOperation.Add: Arithmetic(0x58); break;
            case UbcCellOperation.Subtract: Arithmetic(0x5C); break;
            case UbcCellOperation.Multiply: Arithmetic(0x59); break;
            case UbcCellOperation.Divide: Arithmetic(0x5E); break;

            case UbcCellOperation.Keep:
                Load(0, step.Left, 0);
                Store(step.Destination);
                break;

            case UbcCellOperation.Negate:
                At(Rax, step.Left, layout.Number, 0x48, 0x8B);          // mov rax, [number]
                asm.Raw(0x48, 0x0F, 0xBA, 0xF8, 63);                    // btc rax, 63
                At(Rax, step.Destination, layout.Number, 0x48, 0x89);   // mov [number], rax
                held = held == step.Destination ? -1 : held;
                Tag(step.Destination, layout.NumberTag);
                break;

            case UbcCellOperation.Remainder:
                Remainder(step, slow);
                asks = true;
                break;

            default:
                Whole(Rax, step.Left);
                Whole(Rcx, step.Right);

                asm.Raw(step.Operation switch
                {
                    UbcCellOperation.Or => [0x09, 0xC8],                // or eax, ecx
                    UbcCellOperation.And => [0x21, 0xC8],
                    UbcCellOperation.Xor => [0x31, 0xC8],
                    UbcCellOperation.ShiftLeft => [0xD3, 0xE0],         // shl eax, cl
                    UbcCellOperation.ShiftRight => [0xD3, 0xF8],
                    UbcCellOperation.ShiftRightUnsigned => [0xD3, 0xE8],
                    _ => throw new System.InvalidOperationException($"{step.Operation} is no operation a cell step computes"),
                });
                asm.Raw(0x0F, 0x57, 0xC0);                              // xorps xmm0, xmm0
                asm.Raw(step.Operation == UbcCellOperation.ShiftRightUnsigned
                    ? [0xF2, 0x48, 0x0F, 0x2A, 0xC0]                    // cvtsi2sd xmm0, rax
                    : [0xF2, 0x0F, 0x2A, 0xC0]);                        // cvtsi2sd xmm0, eax
                Store(step.Destination);
                asks = true;
                break;
        }

        if (asks)
        {
            Beside(step, slow);
            numbers.Remove(step.Destination);
        }

        void Arithmetic(byte operation)
        {
            Load(0, step.Left, step.Bits);
            Against(0, step.Right, step.Bits, 1, 0xF2, 0x0F, operation);
            Store(step.Destination);
        }

        // The low half of a number's whole part, for every number whose whole part a signed word of sixty-four bits holds.
        void Whole(int register, int cell)
        {
            if (cell == UbcCellStep.Immediate)
            {
                asm.Raw((byte)(0xB8 | register));                       // mov r32, imm32
                asm.Imm32(ToWord(System.BitConverter.UInt64BitsToDouble(step.Bits)));
                return;
            }

            At(register, cell, layout.Number, 0xF2, 0x48, 0x0F, 0x2C);  // cvttsd2si r64, [number]
            asm.Raw(0x48, 0x83, (byte)(0xF8 | register), 0x01);         // cmp r64, 1
            asm.Jump(X86Condition.Overflow, slow);
        }
    }

    /// <summary>A language's thirty-two bits of a number: its whole part, modulo two to the thirty-second.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F0F6E0
    // Broiler-Human:        PENDING
    private static int ToWord(double value)
    {
        if (!double.IsFinite(value))
        {
            return 0;
        }

        var whole = System.Math.Truncate(value) % 4294967296.0;
        return (int)(uint)(long)whole;
    }

    // Two whole numbers above zero: any other pair has a sign or a fraction to be careful of, and is the routine's.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B7720E
    // Broiler-Falsified-If: the answer of two whole numbers above zero is not their remainder
    // Broiler-Human:        PENDING
    private void Remainder(UbcCellStep step, int slow)
    {
        Whole(Rax, step.Left);
        Whole(Rcx, step.Right);
        var wide = asm.Label();
        var done = asm.Label();
        asm.Raw(0x48, 0x89, 0xC2, 0x48, 0x09, 0xCA, 0x48, 0xC1, 0xEA, 0x20); // mov rdx, rax; or rdx, rcx; shr rdx, 32
        asm.Jump(X86Condition.NotEqual, wide);
        asm.Raw(0xF7, 0xF1);                                            // div ecx
        asm.Jump(done);
        asm.Bind(wide);
        asm.Raw(0x31, 0xD2, 0x48, 0xF7, 0xF1);                          // xor edx, edx; div rcx
        asm.Bind(done);
        asm.Raw(0x0F, 0x57, 0xC0, 0xF2, 0x48, 0x0F, 0x2A, 0xC2);        // xorps xmm0, xmm0; cvtsi2sd xmm0, rdx
        Store(step.Destination);

        void Whole(int register, int cell)
        {
            if (cell == UbcCellStep.Immediate)
            {
                var value = System.BitConverter.UInt64BitsToDouble(step.Bits);

                if (value >= 1 && value <= int.MaxValue && value == System.Math.Truncate(value))
                {
                    Word(register, (ulong)value);
                    return;
                }

                asm.Jump(slow);
                Word(register, 1);
                return;
            }

            At(register, cell, layout.Number, 0xF2, 0x48, 0x0F, 0x2C);  // cvttsd2si r64, [number]
            asm.Raw(0x0F, 0x57, 0xC9);                                  // xorps xmm1, xmm1
            asm.Raw(0xF2, 0x48, 0x0F, 0x2A, (byte)(0xC8 | register));   // cvtsi2sd xmm1, r64
            At(1, cell, layout.Number, 0x66, 0x0F, 0x2E);               // ucomisd xmm1, [number]
            asm.Jump(X86Condition.NotEqual, slow);
            asm.Jump(X86Condition.Parity, slow);
            asm.Raw(0x48, 0x85, (byte)(0xC0 | (register * 9)));         // test r64, r64
            asm.Jump(X86Condition.LessOrEqual, slow);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=956822
    // Broiler-Falsified-If: a comparison with a NaN is true, or goes the way of a true one
    // Broiler-Human:        PENDING
    private void Compare(UbcCellStep step, int next)
    {
        var jumps = step.Kind == UbcCellKind.CompareJump;
        var slow = asm.Label();

        if (jumps)
        {
            Flush();
        }

        var asks = Asks(step.Left, slow);
        asks |= step.Right != step.Left && Asks(step.Right, slow);

        // `above` and `above or equal` are false for a NaN, so `less` is asked as `greater` with its operands exchanged.
        var equality = step.Operation is UbcCellOperation.Equal or UbcCellOperation.NotEqual;
        var swapped = step.Operation is UbcCellOperation.Less or UbcCellOperation.LessOrEqual;
        Load(1, swapped ? step.Right : step.Left, step.Bits);
        Against(1, swapped ? step.Left : step.Right, step.Bits, 2, 0x66, 0x0F, 0x2E); // ucomisd xmm1, operand
        var condition = step.Operation is UbcCellOperation.Less or UbcCellOperation.Greater ? X86Condition.Above : X86Condition.AboveOrEqual;
        var sense = step.Operation == UbcCellOperation.NotEqual ? !step.Sense : step.Sense;

        if (jumps)
        {
            if (step.Then != 0)
            {
                CountQuietly(step.Then);
            }

            if (!equality)
            {
                // The inverse of `above` is taken on a NaN too, which is what a comparison that is not true asks.
                asm.Jump(sense ? condition : (X86Condition)((byte)condition ^ 1), labels[step.Target]);
            }
            else if (sense)
            {
                asm.Jump(X86Condition.Parity, next);
                asm.Jump(X86Condition.Equal, labels[step.Target]);
            }
            else
            {
                asm.Jump(X86Condition.Parity, labels[step.Target]);
                asm.Jump(X86Condition.NotEqual, labels[step.Target]);
            }

            if (asks)
            {
                BesideJump(step, equality ? Same(step, slow, sense ? labels[step.Target] : next, sense ? next : labels[step.Target]) : slow, next);
            }

            // Something other than the step before may arrive at the next one.
            Forget();
            return;
        }

        if (equality)
        {
            asm.Raw(0x0F, 0x9B, 0xC1, 0x0F, 0x94, 0xC0, 0x20, 0xC8);    // setnp cl; sete al; and al, cl
        }
        else
        {
            asm.Raw(0x0F, (byte)(0x90 | (byte)condition), 0xC0);        // setcc al
        }

        if (!sense)
        {
            asm.Raw(0x34, 0x01);                                        // xor al, 1
        }

        var written = asm.Label();
        asm.Bind(written);
        Truth(step.Destination);

        if (asks)
        {
            Beside(step, equality ? SameValue(step, slow, written, sense) : slow);
        }
    }

    /// <summary>
    /// Stands beside a comparison for sameness what answers it for two values that are blocks, or a block and a value that is none, and goes one way or the other; anything else goes on to where
    /// the label it answers with is bound.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=148A51
    // Broiler-Falsified-If: two values are taken for the same that are not, or the other way round
    // Broiler-Human:        PENDING
    private int Same(UbcCellStep step, int unlike, int same, int other)
    {
        var entry = asm.Label();
        stubs.Add(new Later(LaterKind.Same, at, unlike, same, other, entry));
        return entry;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=436FA7
    // Broiler-Falsified-If: as above, or the truth is written the wrong way round
    // Broiler-Human:        PENDING
    private int SameValue(UbcCellStep step, int unlike, int written, bool sense)
    {
        var entry = asm.Label();
        stubs.Add(new Later(sense ? LaterKind.SameValue : LaterKind.OtherValue, at, unlike, written, entry));
        return entry;
    }

    /// <summary>
    /// Sets the flags to equal if the two cells hold one block, the same text or the same truth, and to not equal if they hold two that differ, or one a block and the other a value that is none;
    /// and where nothing is converted, if they hold values of different tags. An object that is named by its handle may be the one a block is, and is the routine's to ask about. It changes rax,
    /// rcx, rdx and r8 to r10.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7D500D
    // Broiler-Falsified-If: the flags say anything of two other values
    // Broiler-Human:        PENDING
    private void Alike(in UbcCellStep step, int routine)
    {
        var first = asm.Label();
        var second = asm.Label();
        var done = asm.Label();
        var texts = asm.Label();
        var words = asm.Label();
        var strict = step.Tag != 0;
        At(Rax, step.Left, layout.Tag, 0x0F, 0xB6);                     // movzx eax, byte [tag]
        At(Rcx, step.Right, layout.Tag, 0x0F, 0xB6);                    // movzx ecx, byte [tag]
        asm.Raw(0x3C, layout.EnterTag);                                 // cmp al, imm8
        asm.Jump(X86Condition.Below, first);
        asm.Raw(0x80, 0xF9, layout.EnterTag);                           // cmp cl, imm8
        asm.Jump(X86Condition.Below, second);
        asm.Bind(words);
        At(Rax, step.Left, layout.Number, 0x48, 0x8B);                  // mov rax, [word]
        At(Rax, step.Right, layout.Number, 0x48, 0x3B);                 // cmp rax, [word]
        asm.Jump(done);
        asm.Bind(first);
        asm.Raw(0x80, 0xF9, layout.EnterTag);
        asm.Jump(X86Condition.Below, texts);
        asm.Raw(0x88, 0xC1);                                            // mov cl, al
        asm.Bind(second);
        asm.Raw(0x80, 0xF9, strict ? layout.ObjectTag : layout.NoReceiverTag); // cmp cl, imm8
        asm.Jump(strict ? X86Condition.Equal : X86Condition.Above, routine);
        asm.Raw(0x48, 0x85, 0xE4);                                      // test rsp, rsp: not equal
        asm.Jump(done);
        asm.Bind(texts);
        asm.Raw(0x38, 0xC8);                                            // cmp al, cl
        asm.Jump(X86Condition.NotEqual, strict ? done : routine);
        asm.Raw(0x3C, layout.TruthTag);                                 // cmp al, imm8
        asm.Jump(X86Condition.Equal, words);
        asm.Raw(0x3C, layout.TextTag);                                  // cmp al, imm8
        asm.Jump(X86Condition.NotEqual, routine);
        At(Rax, step.Left, layout.Number, 0x8B);                        // mov eax, [word]
        At(Rcx, step.Right, layout.Number, 0x8B);                       // mov ecx, [word]
        asm.Raw(0xE8);                                                  // call matching
        asm.Relative(Part(Matches));
        asm.Raw(0x85, 0xD2);                                            // test edx, edx
        asm.Jump(X86Condition.Sign, routine);
        asm.Bind(done);
    }

    /// <summary>Whether a cell holds a value that is none, which one kind of reference can also be said to be: the routine is asked about those.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F94329
    // Broiler-Falsified-If: another value than the two that are none is taken for one
    // Broiler-Human:        PENDING
    private void None(UbcCellStep step, int next)
    {
        var slow = asm.Label();
        var jumps = step.Kind == UbcCellKind.NoneJump;

        if (jumps)
        {
            Flush();
        }

        At(Rax, step.Left, layout.Tag, 0x0F, 0xB6);                     // movzx eax, byte [tag]
        asm.Raw(0x3C, layout.ObjectTag);                                // cmp al, imm8
        asm.Jump(X86Condition.Equal, slow);
        asm.Raw(0x2C, layout.MissingTag);                               // sub al, imm8
        asm.Raw(0x3C, (byte)(layout.NoReceiverTag - layout.MissingTag)); // cmp al, imm8

        if (jumps)
        {
            if (step.Then != 0)
            {
                CountQuietly(step.Then);
            }

            asm.Jump(step.Sense ? X86Condition.BelowOrEqual : X86Condition.Above, labels[step.Target]);
            BesideJump(step, slow, next);
            Forget();
            return;
        }

        asm.Raw(0x0F, step.Sense ? (byte)0x96 : (byte)0x97, 0xC0);      // setbe | seta al
        Truth(step.Destination);
        Beside(step, slow);
    }

    /// <summary>Stands a jump's routine beside it: which of the two ways it goes is the answer.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7E9EEC
    // Broiler-Falsified-If: the routine's answer goes the way of the other one
    // Broiler-Human:        PENDING
    private void BesideJump(UbcCellStep step, int slow, int next)
    {
        stubs.Add(new Later(LaterKind.Jump, at, slow, next));
    }

    /// <summary>Writes the low byte of rax, one or zero, as a truth value.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8F42E9
    // Broiler-Human:        PENDING
    private void Truth(int cell)
    {
        asm.Raw(0x0F, 0xB6, 0xC0);                                      // movzx eax, al
        asm.Raw(0x0F, 0x57, 0xC0);                                      // xorps xmm0, xmm0
        asm.Raw(0xF2, 0x0F, 0x2A, 0xC0);                                // cvtsi2sd xmm0, eax
        At(0, cell, layout.Number, 0xF2, 0x0F, 0x11);                   // movsd [number], xmm0
        held = -1;
        Tag(cell, layout.TruthTag);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=5147EA
    // Broiler-Falsified-If: a NaN, a zero or an absent value is true
    // Broiler-Human:        PENDING
    private void Truth(UbcCellStep step, int next)
    {
        var jumps = step.Kind == UbcCellKind.TestJump;
        var known = numbers.Contains(step.Left);
        var slow = asm.Label();
        var untrue = asm.Label();

        if (jumps)
        {
            Flush();
        }

        if (!known)
        {
            At(Rax, step.Left, layout.Tag, 0x0F, 0xB6);                 // movzx eax, byte [tag]
            asm.Raw(0x3C, layout.LastPlain);                            // cmp al, imm8
            asm.Jump(X86Condition.Above, slow);
            asm.Raw(0x3C, layout.TruthTag);                             // cmp al, imm8
            asm.Jump(X86Condition.Below, jumps && !step.Sense ? labels[step.Target] : untrue);
        }

        asm.Raw(0x0F, 0x57, 0xC9);                                      // xorps xmm1, xmm1
        At(1, step.Left, layout.Number, 0x66, 0x0F, 0x2E);              // ucomisd xmm1, [number]

        if (jumps)
        {
            var target = labels[step.Target];
            asm.Jump(X86Condition.Parity, step.Sense ? next : target);
            asm.Jump(step.Sense ? X86Condition.NotEqual : X86Condition.Equal, target);

            if (!known)
            {
                if (step.Sense)
                {
                    asm.Bind(untrue);
                }

                BesideJump(step, Holds(slow, step.Sense ? target : next, asm.Label(), step.Sense ? next : target), next);
            }

            Forget();
            return;
        }

        asm.Raw(0x0F, 0x9B, 0xC1, 0x0F, 0x95, 0xC0, 0x20, 0xC8);        // setnp cl; setne al; and al, cl
        var written = asm.Label();

        if (!known)
        {
            asm.Jump(written);
            asm.Bind(untrue);
            asm.Raw(0x31, 0xC0);                                        // xor eax, eax
            asm.Bind(written);
        }

        if (!step.Sense)
        {
            asm.Raw(0x34, 0x01);                                        // xor al, 1
        }

        var turned = asm.Label();
        asm.Bind(turned);
        Truth(step.Destination);

        if (!known)
        {
            var truth = asm.Label();
            Beside(step, Holds(slow, truth, asm.Label(), untrue));
            stubs.Add(new Later(LaterKind.Truth, at, truth, turned));
        }
    }

    /// <summary>
    /// Has the value whose tag is in al go to <paramref name="truth"/> if it is a block, which is always true, or a text with a unit, to <paramref name="untrue"/> if it is a text without one, and on to
    /// where the label answered is bound if it is none of them.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=90DFA3
    // Broiler-Falsified-If: a value that is neither a block nor a text with a unit is taken for true
    // Broiler-Human:        PENDING
    private int Holds(int slow, int truth, int routine, int untrue)
    {
        stubs.Add(new Later(LaterKind.Holds, at, slow, truth, routine, untrue));
        return routine;
    }
}

/// <summary>A set of a unit's cells that is emptied at each place something may jump to, which costs nothing.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5AECFA
// Broiler-Falsified-If: a cell is in it that was not put there since it was last emptied
// Broiler-Human:        PENDING
internal sealed class X86CellSet
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=DCC483
    // Broiler-Human:        PENDING
    private int[] marks = [];

    // What a cell in the set is marked with. No cell was ever marked with it when it is taken.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=AB1EA2
    // Broiler-Human:        PENDING
    private int mark;

    /// <summary>Empties the set and has it be over so many cells.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=CAFD65
    // Broiler-Human:        PENDING
    internal void Over(int cells)
    {
        if (cells > marks.Length)
        {
            marks = new int[Math.Max(cells, marks.Length * 2)];
            mark = 0;
        }

        Clear();
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=F3369D
    // Broiler-Human:        PENDING
    internal void Clear() => mark = checked(mark + 1);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=22D616
    // Broiler-Human:        PENDING
    internal bool Contains(int cell) => (uint)cell < (uint)marks.Length && marks[cell] == mark;

    /// <summary>Puts a cell in, and answers whether it was not in yet.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=AEE7BA
    // Broiler-Human:        PENDING
    internal bool Add(int cell)
    {
        if (marks[cell] == mark)
        {
            return false;
        }

        marks[cell] = mark;
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=FB9CBD
    // Broiler-Human:        PENDING
    internal void Remove(int cell)
    {
        if ((uint)cell < (uint)marks.Length)
        {
            marks[cell] = 0;
        }
    }
}
