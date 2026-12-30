// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   61
// Annotated:        61/61
// Exempt:           36
// Human-reviewed:   0/61
// IP risk:          Low
// Security risk:    High
// Criteria:         13/13
// Resource impact:  0/10 max
// Unverified:       61
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>Why the code of a pattern came back.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F8DE4B
// Broiler-Human:        PENDING
internal enum X86PatternExit
{
    /// <summary>There is no match.</summary>
    None,

    /// <summary>There is one, from the origin to the position.</summary>
    Match,

    /// <summary>The work done is more than what was charged for.</summary>
    Pay,

    /// <summary>There is no room for another way.</summary>
    Ways,

    /// <summary>There is no room for another write.</summary>
    Writes,

    /// <summary>A step is to be done that is a routine.</summary>
    Routine,
}

/// <summary>What the code of a pattern and what enters it share: addresses and numbers, and no reference.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6E0222
// Broiler-Human:        PENDING
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct X86PatternContext
{
    internal char* Text;
    internal long Length;
    internal long Position;
    internal int* Registers;
    internal int* Ways;
    internal int* Way;
    internal int* WayLimit;
    internal int* Writes;
    internal int* Write;
    internal int* WriteLimit;
    internal ulong Spent;
    internal ulong Paid;
    internal nint Resume;
    internal long Origin;
    internal long Split;
    internal long Here;
    internal long Exit;
    internal long Step;
    internal long Kept;
    internal long Held;
}

/// <summary>A pattern's code, and where in it the machine is entered.</summary>
/// <param name="Bytes">The room the code was written into.</param>
/// <param name="Length">How much of it is code.</param>
/// <param name="Search">Where a look begins that goes on to later starts.</param>
/// <param name="Once">Where one begins that tries its start alone.</param>
/// <param name="Fail">Where a routine goes whose step fails.</param>
/// <param name="Again">For each step that is a routine and leaves ways open, where such a way goes on.</param>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=12D357
// Broiler-Human:        PENDING
internal sealed record X86PatternBytes(byte[] Bytes, int Length, int Search, int Once, int Fail, Dictionary<int, int> Again);

/// <summary>Writes a pattern as x86-64 machine code.</summary>
/// <remarks>
/// <para>
/// <b>The machine is the one the steps describe</b>, with its position, the top of its two stacks and its account in registers. A way left open is four numbers: where in the
/// code to go on, the position, how many bytes of writes stood, and one number for what a <see cref="UbcPatternOp.Most"/> or <see cref="UbcPatternOp.Least"/> has left. A write is two: the register and what it held.
/// </para>
/// <para>
/// <b>Registers.</b> <c>rbx</c> the text, <c>r12</c> the position, <c>r13</c> the length, <c>r14</c> the context, <c>r15</c> the machine's registers, <c>rdi</c> the next free way,
/// <c>rsi</c> the next free write, <c>r8</c> the units spent, <c>r9</c> the units paid, <c>r11</c> the first byte of the code. The others are scratch between two steps.
/// </para>
/// <para>
/// <b>It calls nothing.</b> What it cannot do itself, be it to charge for work, to make room or to compare what only a table can compare, it comes back for, having written down where to go on. So no managed
/// frame ever stands above one of its own, an exception never crosses it, and every return goes back to its call.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FC825F
// Broiler-Human:        PENDING
internal sealed class X86PatternEmitter
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A9D3FA
    // Broiler-Human:        PENDING
    private const int Rax = 0, Rcx = 1, Rdx = 2, Rbx = 3, Rbp = 5, Rsi = 6, Rdi = 7, R8 = 8, R9 = 9, R10 = 10, R11 = 11, R12 = 12, R13 = 13, R14 = 14, R15 = 15;

    // The fields of the context, in its order.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B59CE6
    // Broiler-Human:        PENDING
    private const int Text = 0, Length = 8, Position = 16, Registers = 24, Ways = 32, Way = 40, WayLimit = 48, Writes = 56, Write = 64, WriteLimit = 72, Spent = 80, Paid = 88, Resume = 96, Origin = 104,
        Split = 112, Here = 120, Exit = 128, Step = 136, Kept = 144, Held = 152;

    private readonly X86Assembler asm;

    private readonly UbcPattern pattern;

    private readonly int first;

    private readonly int fail, over, leave, none, searching;

    // What is written after the steps, away from the path that is taken most.
    private readonly Queue<Action> aside = [];

    // For each set that has a table, the label of its row of 256 bytes and the bit that is its own there; and for each that is searched, where its bounds lie.
    private readonly Dictionary<int, (int Label, byte Bit)> rows = [];

    private readonly List<byte[]> tables = [];

    private readonly List<int> tableLabels = [];

    private readonly Dictionary<int, (int Label, int[] Bounds)> searched = [];

    private readonly Dictionary<int, int> again = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=400840
    // Broiler-Human:        PENDING
    private X86PatternEmitter(UbcPattern pattern, X86Marks? marks)
    {
        this.pattern = pattern;
        asm = new X86Assembler { Marks = marks };
        first = asm.Labels(pattern.Steps.Length);
        fail = asm.Label();
        over = asm.Label();
        leave = asm.Label();
        none = asm.Label();
        searching = asm.Label();
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=ABD7BD
    // Broiler-Falsified-If: two patterns that are the same get other bytes under one convention
    // Broiler-Human:        PENDING
    internal static X86PatternBytes Emit(UbcPattern pattern, bool windows, X86Marks? marks = null)
    {
        var emitter = new X86PatternEmitter(pattern, marks);
        return emitter.All(windows);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C504CE
    // Broiler-Falsified-If: a step's code stands anywhere but where a jump to the step goes
    // Broiler-Human:        PENDING
    private X86PatternBytes All(bool windows)
    {
        Enter(windows);
        var search = asm.Position;
        Search();
        var once = asm.Position;
        Store(R12, Origin);

        for (var at = 0; at < pattern.Steps.Length; at++)
        {
            // What a step owns is written with it.
            asm.Bind(first + at);
            at += One(at);
        }

        var failed = asm.Position;
        Fail();
        Over();

        while (aside.TryDequeue(out var next))
        {
            next();
        }

        Data();

        if (windows)
        {
            Described();
        }

        var known = new Dictionary<int, int>();

        foreach (var (step, label) in again)
        {
            known[step] = asm.At(label);
        }

        var length = asm.Position;
        return new X86PatternBytes(asm.Finish(), length, search, once, failed, known);
    }

    // ---- entering and leaving ------------------------------------------------------------------

    // enter(context): the eight registers either convention keeps are pushed, rbp first so that the chain of frames goes through it, and nothing else touches the stack.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=83CA12
    // Broiler-Falsified-If: a register the caller keeps is changed when the code comes back, or a frame of its own stands between two calls
    // Broiler-Human:        PENDING
    private void Enter(bool windows)
    {
        asm.Raw(0x55, 0x48, 0x89, 0xE5, 0x53, 0x41, 0x54, 0x41, 0x55, 0x41, 0x56, 0x41, 0x57, 0x56, 0x57); // push rbp; mov rbp, rsp; push rbx, r12, r13, r14, r15, rsi, rdi
        asm.Raw(0x49, 0x89, (byte)(0xC6 | ((windows ? Rcx : Rdi) << 3)));                                   // mov r14, context
        asm.Raw(0x4C, 0x8D, 0x1D);                                                                          // lea r11, [rip - here]
        asm.Imm32(-(asm.Position + 4));
        Load(Rbx, Text);
        Load(R13, Length);
        Load(R12, Position);
        Load(R15, Registers);
        Load(Rdi, Way);
        Load(Rsi, Write);
        Load(R8, Spent);
        Load(R9, Paid);
        asm.Raw(0x41, 0xFF, 0x66, Resume);                                                                  // jmp [r14 + Resume]

        // Out: rax is what for, and where to go on is written down already where there is such a place.
        asm.Bind(none);
        asm.Raw(0x31, 0xC0);                                                                                // xor eax, eax
        asm.Bind(leave);
        Store(Rax, Exit);
        Store(R12, Position);
        Store(Rdi, Way);
        Store(Rsi, Write);
        Store(R8, Spent);
        asm.Raw(0x5F, 0x5E, 0x41, 0x5F, 0x41, 0x5E, 0x41, 0x5D, 0x41, 0x5C, 0x5B, 0x5D, 0xC3);              // pop rdi, rsi, r15, r14, r13, r12, rbx, rbp; ret
    }

    // What the Windows unwinder has to know, as the unit emitter writes it: one function, whose prologue pushes eight registers. The entry of a function table is the last twelve bytes.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C83EE9
    // Broiler-Human:        PENDING
    private void Described()
    {
        asm.Align(4);
        var unwind = asm.Position;
        asm.Raw(0x01, 15, 8, 0x00);
        asm.Raw(15, 0x70, 14, 0x60, 13, 0xF0, 11, 0xE0, 9, 0xD0, 7, 0xC0, 5, 0x30, 1, 0x50);                // rdi, rsi, r15, r14, r13, r12, rbx, rbp
        asm.Imm32(0);
        asm.Imm32(unwind);
        asm.Imm32(unwind);
    }

    // Comes back for `why` and goes on at `resume`.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9ABA76
    // Broiler-Human:        PENDING
    private void Out(X86PatternExit why, int resume)
    {
        asm.Raw(0x48, 0x8D, 0x05);                                                                          // lea rax, [rip + resume]
        asm.Relative(resume);
        Store(Rax, Resume);
        MoveNumber(Rax, (int)why);
        asm.Jump(leave);
    }

    // ---- the starts ----------------------------------------------------------------------------

    // Looks for a start that passes the first test, if there is one, and goes on behind that test, which is made and charged once.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B8E091
    // Broiler-Falsified-If: a start is passed over that the first test holds at, or one is charged for a test twice
    // Broiler-Human:        PENDING
    private void Search()
    {
        // `over` comes back here for the start after one that failed.
        asm.Bind(searching);

        if (pattern.First < 0)
        {
            Store(R12, Origin);
            asm.Jump(first);
            return;
        }

        var test = pattern.Steps[pattern.First];
        var next = asm.Label();
        var top = asm.Label();
        asm.Bind(top);
        Compare(R12, R13);
        asm.Jump(X86Condition.AboveOrEqual, none);
        Afford(test.Cost);
        Holds(test, next, moves: false, there: true);
        Store(R12, Origin);
        Lead();

        asm.Bind(next);
        Advance();
        asm.Jump(top);
    }

    // The steps before the first test and the rest of the one it is in, for a start whose test was made.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CD0ABD
    // Broiler-Human:        PENDING
    private void Lead()
    {
        for (var at = 0; ; at++)
        {
            var step = pattern.Steps[at];

            switch (step.Op)
            {
                case UbcPatternOp.Save or UbcPatternOp.Clear or UbcPatternOp.Zero:
                    Afford(step.Cost);
                    Plain(at);
                    continue;
                case UbcPatternOp.Row:
                    Advance();
                    Row(at, 1);
                    asm.Jump(first + at + 1 + step.A);
                    return;
                case UbcPatternOp.Most or UbcPatternOp.Least:
                    Afford(step.Cost);
                    Advance();
                    Run(at, 1);
                    asm.Jump(first + at + 2);
                    return;
                default:
                    Advance();
                    asm.Jump(first + at + 1);
                    return;
            }
        }
    }

    // Moves the position, which is before the last, behind the character at it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F6C90C
    // Broiler-Human:        PENDING
    private void Advance()
    {
        if (!pattern.Pairs)
        {
            asm.Raw(0x49, 0xFF, 0xC4);                                                                      // inc r12
            return;
        }

        Character(false);
        asm.Raw(0x4D, 0x01, 0xD4);                                                                          // add r12, r10
    }

    // ---- the steps -----------------------------------------------------------------------------

    // Writes step `at` and says how many after it were written with it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=99A51D
    // Broiler-Falsified-If: a step does something else than the contract says of it
    // Broiler-Human:        PENDING
    private int One(int at)
    {
        var step = pattern.Steps[at];
        Afford(step.Cost);

        switch (step.Op)
        {
            case UbcPatternOp.One or UbcPatternOp.Set or UbcPatternOp.NoLineEnd or UbcPatternOp.Any:
                Holds(step, fail, moves: true, there: false);
                return 0;

            case UbcPatternOp.Row:
                Row(at, 0);
                return step.A;

            case UbcPatternOp.Most or UbcPatternOp.Least:
                Run(at, 0);
                return 1;

            case UbcPatternOp.Strings:
                Strings(at);
                return 1;

            default:
                Plain(at);
                return 0;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DBF13F
    // Broiler-Falsified-If: a step does something else than the contract says of it
    // Broiler-Human:        PENDING
    private void Plain(int at)
    {
        var step = pattern.Steps[at];

        switch (step.Op)
        {
            case UbcPatternOp.Choice:
                if (Ahead(step))
                {
                    break;
                }

                Leave(first + step.B, null);
                Goto(step.A, at);
                break;

            case UbcPatternOp.Jump:
                Goto(step.A, at);
                break;

            case UbcPatternOp.Save:
                Set(step.A, null);
                break;

            case UbcPatternOp.Clear:
                Clear(step.A, step.B);
                break;

            case UbcPatternOp.Zero:
                Set(step.A, 0);
                break;

            case UbcPatternOp.Count:
                Count(step.A);
                break;

            case UbcPatternOp.ExitAt:
                CompareCell(step.A, step.B);
                asm.Jump(X86Condition.GreaterOrEqual, first + step.C);
                break;

            case UbcPatternOp.EnterBelow:
                CompareCell(step.A, step.B);
                asm.Jump(X86Condition.Less, first + step.C);
                break;

            case UbcPatternOp.NotEmpty:
            {
                Cell(R12, step.A, 0x3B);                                                                    // cmp r12d, [register]

                if (step.B < 0)
                {
                    asm.Jump(X86Condition.Equal, fail);
                    break;
                }

                var goes = asm.Label();
                asm.Jump(X86Condition.NotEqual, goes);
                CompareCell(step.B, step.C);
                asm.Jump(X86Condition.GreaterOrEqual, fail);
                asm.Bind(goes);
                break;
            }

            case UbcPatternOp.Matched:
                MoveNumber(Rax, (int)X86PatternExit.Match);
                asm.Jump(leave);
                break;

            case UbcPatternOp.LineStart:
            {
                var holds = asm.Label();
                Test(R12);
                asm.Jump(X86Condition.Equal, step.A != 0 ? holds : first + at + 1);

                if (step.A == 0)
                {
                    asm.Jump(fail);
                    break;
                }

                Unit(-2);
                EndsLine(holds);
                asm.Jump(fail);
                asm.Bind(holds);
                break;
            }

            case UbcPatternOp.LineEnd:
            {
                var holds = asm.Label();
                Compare(R12, R13);

                if (step.A == 0)
                {
                    asm.Jump(X86Condition.NotEqual, fail);
                    break;
                }

                asm.Jump(X86Condition.Equal, holds);
                Unit(0);
                EndsLine(holds);
                asm.Jump(fail);
                asm.Bind(holds);
                break;
            }

            case UbcPatternOp.Edge or UbcPatternOp.NoEdge:
                Edge(step, at);
                break;

            case UbcPatternOp.Again when !pattern.Pairs:
                Again(step, at);
                break;

            case UbcPatternOp.Again or UbcPatternOp.AgainFolded:
                Routine(at, first + at + 1);
                break;

            case UbcPatternOp.Look:
                Look(step);
                break;

            case UbcPatternOp.Looked:
                Cell(Rax, step.A, 0x8B);                                                                    // mov eax, [register]
                Load(Rdi, Ways);
                asm.Raw(0x48, 0x01, 0xC7);                                                                  // add rdi, rax

                if (step.B != 0)
                {
                    asm.Jump(fail);
                    break;
                }

                asm.Raw(0x44, 0x8B, 0x67, 0x04);                                                            // mov r12d, [rdi + 4]
                break;

            default:
                throw new InvalidOperationException($"step {at} of a pattern is written where it cannot be");
        }
    }

    // A choice whose first way begins with a test: the test is made before the other way is left open, which it then need not be if it fails. What is charged, and where room for the
    // way is asked for, is as if it had been.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BC4C10
    // Broiler-Human:        PENDING
    private bool Ahead(UbcPatternStep choice)
    {
        var at = choice.A;
        var step = pattern.Steps[at];
        var test = step.Op == UbcPatternOp.Row ? pattern.Steps[at + 1] : step;

        if (!UbcPattern.Tests(test.Op) || !Plain(test))
        {
            return false;
        }

        var begin = asm.Label();
        var full = asm.Label();
        asm.Bind(begin);
        asm.Raw(0x49, 0x3B, 0x7E, WayLimit);                                                                // cmp rdi, [r14 + WayLimit]
        asm.Jump(X86Condition.AboveOrEqual, full);
        Afford(step.Cost);
        Holds(test, first + choice.B, moves: false, there: false);
        Leave(first + choice.B, null);
        asm.Raw(0x49, 0xFF, (byte)(test.Backward ? 0xCC : 0xC4));                                           // dec or inc r12

        if (step.Op == UbcPatternOp.Row)
        {
            Row(at, 1);
            Goto(at + 1 + step.A, -2);
        }
        else
        {
            Goto(at + 1, -2);
        }

        aside.Enqueue(() =>
        {
            asm.Bind(full);
            Out(X86PatternExit.Ways, begin);
        });
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=67B74F
    // Broiler-Human:        PENDING
    private void Goto(int target, int from)
    {
        if (target != from + 1)
        {
            asm.Jump(first + target);
        }
    }

    // The tests of a row from its `from`th on; each but the first of all is charged here.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=EC5292
    // Broiler-Human:        PENDING
    private void Row(int at, int from)
    {
        for (var index = from; index < pattern.Steps[at].A; index++)
        {
            var test = pattern.Steps[at + 1 + index];

            if (index > 0)
            {
                Afford(test.Cost);
            }

            Holds(test, fail, moves: true, there: false);
        }
    }

    // A run of one test, the first `made` of which were made.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A58238
    // Broiler-Falsified-If: a run gives back a character it did not take, or takes one more than it may
    // Broiler-Human:        PENDING
    private void Run(int at, int made)
    {
        var step = pattern.Steps[at];
        var test = pattern.Steps[at + 1];
        var next = asm.Label();
        var needed = step.A - made;

        if (needed <= 4)
        {
            for (var index = 0; index < needed; index++)
            {
                Afford(test.Cost);
                Holds(test, fail, moves: true, there: false);
            }
        }
        else
        {
            Number(Held, needed);
            var top = asm.Label();
            asm.Bind(top);
            Afford(test.Cost);
            Holds(test, fail, moves: true, there: false);
            asm.Raw(0x49, 0xFF, 0x8E);                                                                      // dec qword [r14 + Held]
            asm.Imm32(Held);
            asm.Jump(X86Condition.NotEqual, top);
        }

        if (step.B > step.A)
        {
            if (step.Op == UbcPatternOp.Most)
            {
                Most(test, step.B == int.MaxValue ? -1 : step.B - step.A, next);
            }
            else
            {
                Least(test, step.B == int.MaxValue ? int.MaxValue : step.B - step.A, next);
            }
        }

        asm.Bind(next);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0DC800
    // Broiler-Human:        PENDING
    private void Most(UbcPatternStep test, int more, int next)
    {
        var top = asm.Label();
        var end = asm.Label();
        var shorter = asm.Label();
        Store(R12, Kept);

        if (more >= 0)
        {
            Number(Held, more);
        }

        asm.Bind(top);
        Afford(test.Cost);
        Holds(test, end, moves: true, there: false);

        if (more >= 0)
        {
            asm.Raw(0x49, 0xFF, 0x8E);                                                                      // dec qword [r14 + Held]
            asm.Imm32(Held);
            asm.Jump(X86Condition.NotEqual, top);
        }
        else
        {
            asm.Jump(top);
        }

        asm.Bind(end);
        Load(Rax, Kept);
        Compare(R12, Rax);
        asm.Jump(X86Condition.Equal, next);
        Leave(shorter, Kept);
        asm.Jump(next);

        // A way left open by the run gives its last character back, down to what it has to take.
        asm.Bind(shorter);
        var backward = test.Backward;

        if (!pattern.Pairs)
        {
            asm.Raw(0x49, 0xFF, (byte)(backward ? 0xC4 : 0xCC));                                            // inc or dec r12
        }
        else
        {
            // The character that was read last, seen from its other end.
            Character(!backward);
            asm.Raw(0x4D, (byte)(backward ? 0x01 : 0x29), 0xD4);                                            // add or sub r12, r10
            asm.Raw(0x48, 0x63, 0x4F, 0x0C);                                                                // movsxd rcx, [rdi + 12]
            Compare(R12, Rcx);
            asm.Raw(0x4C, 0x0F, (byte)(backward ? 0x4F : 0x4C), 0xE1);                                      // cmovg or cmovl r12, rcx
        }

        asm.Raw(0x44, 0x3B, 0x67, 0x0C);                                                                    // cmp r12d, [rdi + 12]
        asm.Jump(X86Condition.Equal, next);
        asm.Raw(0x44, 0x89, 0x67, 0x04);                                                                    // mov [rdi + 4], r12d
        asm.Raw(0x48, 0x83, 0xC7, 0x10);                                                                    // add rdi, 16
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6FCD42
    // Broiler-Human:        PENDING
    private void Least(UbcPatternStep test, int more, int next)
    {
        var longer = asm.Label();
        Number(Kept, more);
        Leave(longer, Kept);
        asm.Jump(next);

        // A way left open by the run takes one character more.
        asm.Bind(longer);
        Afford(test.Cost);
        Holds(test, fail, moves: true, there: false);

        if (more != int.MaxValue)
        {
            asm.Raw(0xFF, 0x4F, 0x0C);                                                                      // dec dword [rdi + 12]
            asm.Jump(X86Condition.Equal, next);
        }

        asm.Raw(0x44, 0x89, 0x67, 0x04);                                                                    // mov [rdi + 4], r12d
        asm.Raw(0x48, 0x83, 0xC7, 0x10);                                                                    // add rdi, 16
    }

    // The text a group holds comes next, unit for unit.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=AC2F4F
    // Broiler-Human:        PENDING
    private void Again(UbcPatternStep step, int at)
    {
        var next = first + at + 1;
        var found = asm.Label();

        foreach (var group in pattern.Groups(step.A, step.B))
        {
            var other = asm.Label();
            Cell(Rcx, 2 * group, 0x8B);                                                                     // mov ecx, [from]
            Cell(Rdx, (2 * group) + 1, 0x8B);                                                               // mov edx, [to]
            asm.Raw(0x89, 0xC8, 0x09, 0xD0);                                                                // mov eax, ecx; or eax, edx
            asm.Jump(X86Condition.Sign, other);
            asm.Jump(found);
            asm.Bind(other);
        }

        asm.Jump(next);
        asm.Bind(found);
        asm.Raw(0x29, 0xCA);                                                                                // sub edx, ecx
        asm.Jump(X86Condition.LessOrEqual, next);
        Store(Rcx, Kept);
        Store(Rdx, Held);
        asm.Raw(0x49, 0x01, 0xD0);                                                                          // add r8, rdx
        Settled();
        Load(Rcx, Kept);
        Load(Rdx, Held);

        if (step.Backward)
        {
            asm.Raw(0x49, 0x39, 0xD4);                                                                      // cmp r12, rdx
            asm.Jump(X86Condition.Below, fail);
            asm.Raw(0x49, 0x29, 0xD4);                                                                      // sub r12, rdx: where the text has to begin
        }
        else
        {
            asm.Raw(0x4C, 0x89, 0xE8, 0x4C, 0x29, 0xE0, 0x48, 0x39, 0xD0);                                  // mov rax, r13; sub rax, r12; cmp rax, rdx
            asm.Jump(X86Condition.Below, fail);
        }

        asm.Raw(0x48, 0x8D, 0x0C, 0x4B);                                                                    // lea rcx, [rbx + rcx*2]
        asm.Raw(0x4E, 0x8D, 0x14, 0x63);                                                                    // lea r10, [rbx + r12*2]
        var top = asm.Label();
        asm.Bind(top);
        asm.Raw(0x0F, 0xB7, 0x44, 0x51, 0xFE);                                                              // movzx eax, word [rcx + rdx*2 - 2]
        asm.Raw(0x66, 0x41, 0x3B, 0x44, 0x52, 0xFE);                                                        // cmp ax, [r10 + rdx*2 - 2]
        asm.Jump(X86Condition.NotEqual, fail);
        asm.Raw(0xFF, 0xCA);                                                                                // dec edx
        asm.Jump(X86Condition.NotEqual, top);

        if (!step.Backward)
        {
            Load(Rdx, Held);
            asm.Raw(0x49, 0x01, 0xD4);                                                                      // add r12, rdx
        }
    }

    // Whether a set holds the characters before and after the position.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=242AC4
    // Broiler-Human:        PENDING
    private void Edge(UbcPatternStep step, int at)
    {
        var holds = first + at + 1;
        var (same, differ) = step.Op == UbcPatternOp.Edge ? (fail, holds) : (holds, fail);
        var out_ = asm.Label();
        Test(R12);
        asm.Jump(X86Condition.Equal, out_);
        Character(true);
        In(step.A, out_);

        // One before.
        Compare(R12, R13);
        asm.Jump(X86Condition.Equal, differ);
        Character(false);
        In(step.A, differ);
        asm.Jump(same);

        // None before.
        asm.Bind(out_);
        Compare(R12, R13);
        asm.Jump(X86Condition.Equal, same);
        Character(false);
        In(step.A, same);

        if (differ != holds)
        {
            asm.Jump(differ);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=15C683
    // Broiler-Human:        PENDING
    private void Look(UbcPatternStep step)
    {
        Leave(step.B != 0 ? first + step.C : fail, null);

        // The register names the way by how far it lies from the first.
        var begin = asm.Label();
        asm.Bind(begin);
        asm.Raw(0x48, 0x8D, 0x4F, 0xF0);                                                                    // lea rcx, [rdi - 16]
        asm.Raw(0x49, 0x2B, 0x4E, Ways);                                                                    // sub rcx, [r14 + Ways]
        Put(step.A, Rcx, begin);
    }

    // A step that managed code does: it is told which and with what, and goes on at `next` or fails.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=86853F
    // Broiler-Human:        PENDING
    private void Routine(int at, int next)
    {
        Number(Step, at);
        Out(X86PatternExit.Routine, next);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=491481
    // Broiler-Human:        PENDING
    private void Strings(int at)
    {
        var way = asm.Label();
        var next = first + at + 2;
        again[at] = way;
        Number(Kept, -1);
        Routine(at, next);

        // A way left open: which of the strings is next is what it holds.
        aside.Enqueue(() =>
        {
            asm.Bind(way);
            asm.Raw(0x48, 0x63, 0x47, 0x0C);                                                                // movsxd rax, [rdi + 12]
            Store(Rax, Kept);
            Routine(at, next);
        });
    }

    // ---- ways and writes -----------------------------------------------------------------------

    // Leaves a way open that goes on at `target` from here. `kept`, if any, is the field of the context with its number.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2FF6F7
    // Broiler-Falsified-If: a way is written where there is no room for it
    // Broiler-Human:        PENDING
    private void Leave(int target, int? kept)
    {
        var begin = asm.Label();
        var full = asm.Label();
        asm.Bind(begin);
        asm.Raw(0x49, 0x3B, 0x7E, WayLimit);                                                                // cmp rdi, [r14 + WayLimit]
        asm.Jump(X86Condition.AboveOrEqual, full);
        asm.Raw(0xC7, 0x07);                                                                                // mov dword [rdi], target
        asm.Offset(target);
        asm.Raw(0x44, 0x89, 0x67, 0x04);                                                                    // mov [rdi + 4], r12d
        asm.Raw(0x89, 0xF0, 0x41, 0x2B, 0x46, Writes);                                                      // mov eax, esi; sub eax, [r14 + Writes]
        asm.Raw(0x89, 0x47, 0x08);                                                                          // mov [rdi + 8], eax

        if (kept is { } field)
        {
            Load(Rax, field);
            asm.Raw(0x89, 0x47, 0x0C);                                                                      // mov [rdi + 12], eax
        }

        asm.Raw(0x48, 0x83, 0xC7, 0x10);                                                                    // add rdi, 16
        aside.Enqueue(() =>
        {
            asm.Bind(full);
            Out(X86PatternExit.Ways, begin);
        });
    }

    // Register `register` takes a number, or the position where there is none.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C63072
    // Broiler-Falsified-If: a register's write is not undone when the way it was made on fails
    // Broiler-Human:        PENDING
    private void Set(int register, int? number)
    {
        var begin = asm.Label();
        asm.Bind(begin);

        if (number is { } known)
        {
            MoveNumber(Rcx, known);
        }

        Put(register, number is null ? R12 : Rcx, begin);
    }

    // Register `register` takes what `from` holds, and what it held is written down unless it is the same. Without room for that, all is done again from `begin`.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FE34B8
    // Broiler-Human:        PENDING
    private void Put(int register, int from, int begin)
    {
        var same = asm.Label();
        var full = asm.Label();
        Cell(Rax, register, 0x8B);                                                                          // mov eax, [register]
        asm.Raw((byte)(from >= 8 ? 0x44 : 0x40), 0x39, (byte)(0xC0 | ((from & 7) << 3)));                   // cmp eax, from
        asm.Jump(X86Condition.Equal, same);
        asm.Raw(0x49, 0x3B, 0x76, WriteLimit);                                                              // cmp rsi, [r14 + WriteLimit]
        asm.Jump(X86Condition.AboveOrEqual, full);
        asm.Raw(0xC7, 0x06);                                                                                // mov dword [rsi], register
        asm.Imm32(register);
        asm.Raw(0x89, 0x46, 0x04, 0x48, 0x83, 0xC6, 0x08);                                                  // mov [rsi + 4], eax; add rsi, 8
        Cell(from, register, 0x89);                                                                         // mov [register], from
        asm.Bind(same);
        aside.Enqueue(() =>
        {
            asm.Bind(full);
            Out(X86PatternExit.Writes, begin);
        });
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=090686
    // Broiler-Human:        PENDING
    private void Clear(int from, int to)
    {
        if (to - from < 4)
        {
            for (var register = from; register <= to; register++)
            {
                Set(register, -1);
            }

            return;
        }

        // Many are cleared by a loop, which has to go on where it stood if room runs out.
        var top = asm.Label();
        var same = asm.Label();
        var full = asm.Label();
        Number(Held, from);
        asm.Bind(top);
        Load(Rcx, Held);
        asm.Raw(0x41, 0x8B, 0x04, 0x8F, 0x83, 0xF8, 0xFF);                                                  // mov eax, [r15 + rcx*4]; cmp eax, -1
        asm.Jump(X86Condition.Equal, same);
        asm.Raw(0x49, 0x3B, 0x76, WriteLimit);                                                              // cmp rsi, [r14 + WriteLimit]
        asm.Jump(X86Condition.AboveOrEqual, full);
        asm.Raw(0x89, 0x0E, 0x89, 0x46, 0x04, 0x48, 0x83, 0xC6, 0x08);                                      // mov [rsi], ecx; mov [rsi + 4], eax; add rsi, 8
        asm.Raw(0x41, 0xC7, 0x04, 0x8F, 0xFF, 0xFF, 0xFF, 0xFF);                                            // mov dword [r15 + rcx*4], -1
        asm.Bind(same);
        asm.Raw(0xFF, 0xC1);                                                                                // inc ecx
        Store(Rcx, Held);
        asm.Raw(0x81, 0xF9);                                                                                // cmp ecx, to
        asm.Imm32(to);
        asm.Jump(X86Condition.LessOrEqual, top);
        aside.Enqueue(() =>
        {
            asm.Bind(full);
            Out(X86PatternExit.Writes, top);
        });
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=72195C
    // Broiler-Human:        PENDING
    private void Count(int register)
    {
        var begin = asm.Label();
        var most = asm.Label();
        asm.Bind(begin);
        Cell(Rcx, register, 0x8B);                                                                          // mov ecx, [register]
        asm.Raw(0xFF, 0xC1);                                                                                // inc ecx
        asm.Jump(X86Condition.Overflow, most);
        Put(register, Rcx, begin);
        asm.Bind(most);
    }

    // Goes back to the newest way left open.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C41D67
    // Broiler-Human:        PENDING
    private void Fail()
    {
        var undone = asm.Label();
        var undo = asm.Label();
        asm.Bind(fail);
        asm.Raw(0x49, 0x3B, 0x7E, Ways);                                                                    // cmp rdi, [r14 + Ways]
        asm.Jump(X86Condition.Equal, over);
        asm.Raw(0x48, 0x83, 0xEF, 0x10);                                                                    // sub rdi, 16
        asm.Raw(0x8B, 0x57, 0x08, 0x49, 0x03, 0x56, Writes);                                                // mov edx, [rdi + 8]; add rdx, [r14 + Writes]
        Undo(undo, undone);
        asm.Raw(0x44, 0x8B, 0x67, 0x04);                                                                    // mov r12d, [rdi + 4]
        asm.Raw(0x8B, 0x07, 0x4C, 0x01, 0xD8, 0xFF, 0xE0);                                                  // mov eax, [rdi]; add rax, r11; jmp rax
    }

    // Undoes every write from rdx on.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=815AF1
    // Broiler-Human:        PENDING
    private void Undo(int undo, int undone)
    {
        asm.Raw(0x48, 0x39, 0xD6);                                                                          // cmp rsi, rdx
        asm.Jump(X86Condition.BelowOrEqual, undone);
        asm.Bind(undo);
        asm.Raw(0x48, 0x83, 0xEE, 0x08);                                                                    // sub rsi, 8
        asm.Raw(0x8B, 0x06, 0x8B, 0x4E, 0x04, 0x41, 0x89, 0x0C, 0x87);                                      // mov eax, [rsi]; mov ecx, [rsi + 4]; mov [r15 + rax*4], ecx
        asm.Raw(0x48, 0x39, 0xD6);                                                                          // cmp rsi, rdx
        asm.Jump(X86Condition.Above, undo);
        asm.Bind(undone);
    }

    // A start has no match: the next one is tried, if there is one and it may be.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F4B98B
    // Broiler-Human:        PENDING
    private void Over()
    {
        asm.Bind(over);
        Load(Rdx, Writes);
        Undo(asm.Label(), asm.Label());
        Load(R12, Origin);
        asm.Raw(0x49, 0x83, 0x7E, Here, 0x00);                                                              // cmp qword [r14 + Here], 0
        asm.Jump(X86Condition.NotEqual, none);
        Compare(R12, R13);
        asm.Jump(X86Condition.AboveOrEqual, none);
        Advance();
        asm.Jump(searching);
    }

    // ---- characters ----------------------------------------------------------------------------

    // Jumps to `no` unless the test holds at the position. `moves` moves the position behind the character then; `there` says that one is known to be there.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=4902D7
    // Broiler-Falsified-If: a character passes a test it does not pass, or one is read that lies outside the text
    // Broiler-Human:        PENDING
    private void Holds(UbcPatternStep test, int no, bool moves, bool there)
    {
        var plain = Plain(test);

        if (!there)
        {
            if (test.Backward)
            {
                Test(R12);
                asm.Jump(X86Condition.Equal, no);
            }
            else
            {
                Compare(R12, R13);
                asm.Jump(X86Condition.AboveOrEqual, no);
            }
        }

        if (plain)
        {
            if (test.Op != UbcPatternOp.Any)
            {
                Unit(test.Backward ? -2 : 0);
            }
        }
        else
        {
            Character(test.Backward);
        }

        switch (test.Op)
        {
            case UbcPatternOp.One:
                asm.Raw(0x3D);                                                                              // cmp eax, A
                asm.Imm32(test.A);
                asm.Jump(X86Condition.NotEqual, no);
                break;

            case UbcPatternOp.Set:
                In(test.A, no);
                break;

            case UbcPatternOp.NoLineEnd:
                EndsLine(no);
                break;
        }

        if (!moves)
        {
            return;
        }

        if (plain)
        {
            asm.Raw(0x49, 0xFF, (byte)(test.Backward ? 0xCC : 0xC4));                                       // dec or inc r12
        }
        else
        {
            asm.Raw(0x4D, (byte)(test.Backward ? 0x29 : 0x01), 0xD4);                                       // sub or add r12, r10
        }
    }

    // Whether one unit decides a test. A set without a surrogate and without a pair holds neither half of a pair.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=904510
    // Broiler-Falsified-If: a step does something else than the contract says of it
    // Broiler-Human:        PENDING
    private bool Plain(UbcPatternStep test) => !pattern.Pairs || test.Op switch
    {
        UbcPatternOp.One => test.A is < 0xD800 or (> 0xDFFF and <= 0xFFFF),
        UbcPatternOp.Set => Below(pattern.Set(test.A)),
        _ => false,
    };

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2455D7
    // Broiler-Human:        PENDING
    private static bool Below(ReadOnlySpan<int> set)
    {
        for (var at = 0; at < set.Length; at += 2)
        {
            if (set[at + 1] >= 0xD800 && set[at] <= 0xDFFF || set[at + 1] > 0xFFFF)
            {
                return false;
            }
        }

        return true;
    }

    // eax takes the unit `offset` bytes from the position.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=05532E
    // Broiler-Human:        PENDING
    private void Unit(int offset)
    {
        if (offset == 0)
        {
            asm.Raw(0x42, 0x0F, 0xB7, 0x04, 0x63);                                                          // movzx eax, word [rbx + r12*2]
        }
        else
        {
            asm.Raw(0x42, 0x0F, 0xB7, 0x44, 0x63, (byte)offset);                                            // movzx eax, word [rbx + r12*2 + offset]
        }
    }

    // eax takes the character at the position, or the one that ends there, and r10 how many units it has. There is one.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2CA903
    // Broiler-Falsified-If: half a pair is read as a character where the pattern takes pairs whole, or a pair the start splits as one
    // Broiler-Human:        PENDING
    private void Character(bool backward)
    {
        Unit(backward ? -2 : 0);
        MoveNumber(R10, 1);

        if (!pattern.Pairs)
        {
            return;
        }

        var half = asm.Label();
        var whole = asm.Label();
        asm.Raw(0x89, 0xC1, 0x81, 0xE1);                                                                    // mov ecx, eax; and ecx, 0xFC00
        asm.Imm32(0xFC00);
        asm.Raw(0x81, 0xF9);                                                                                // cmp ecx, the half a pair is met by
        asm.Imm32(backward ? 0xDC00 : 0xD800);
        asm.Jump(X86Condition.Equal, half);
        asm.Bind(whole);
        aside.Enqueue(() =>
        {
            asm.Bind(half);

            if (backward)
            {
                asm.Raw(0x49, 0x83, 0xFC, 0x02);                                                            // cmp r12, 2
                asm.Jump(X86Condition.Below, whole);
                asm.Raw(0x49, 0x8D, 0x4C, 0x24, 0xFF);                                                      // lea rcx, [r12 - 1]
            }
            else
            {
                asm.Raw(0x49, 0x8D, 0x4C, 0x24, 0x01);                                                      // lea rcx, [r12 + 1]
                asm.Raw(0x4C, 0x39, 0xE9);                                                                  // cmp rcx, r13
                asm.Jump(X86Condition.AboveOrEqual, whole);
            }

            asm.Raw(0x49, 0x3B, 0x4E, Split);                                                               // cmp rcx, [r14 + Split]
            asm.Jump(X86Condition.Equal, whole);

            // ecx: the other half.
            if (backward)
            {
                asm.Raw(0x42, 0x0F, 0xB7, 0x4C, 0x63, 0xFC);                                                // movzx ecx, word [rbx + r12*2 - 4]
            }
            else
            {
                asm.Raw(0x42, 0x0F, 0xB7, 0x4C, 0x63, 0x02);                                                // movzx ecx, word [rbx + r12*2 + 2]
            }

            asm.Raw(0x89, 0xCA, 0x81, 0xE2);                                                                // mov edx, ecx; and edx, 0xFC00
            asm.Imm32(0xFC00);
            asm.Raw(0x81, 0xFA);                                                                            // cmp edx, what it has to be
            asm.Imm32(backward ? 0xD800 : 0xDC00);
            asm.Jump(X86Condition.NotEqual, whole);

            if (backward)
            {
                asm.Raw(0x91);                                                                              // xchg eax, ecx: eax the high half
            }

            asm.Raw(0xC1, 0xE0, 0x0A, 0x8D, 0x84, 0x08);                                                    // shl eax, 10; lea eax, [rax + rcx + what makes it a code point]
            asm.Imm32(0x10000 - (0xD800 << 10) - 0xDC00);
            MoveNumber(R10, 2);
            asm.Jump(whole);
        });
    }

    // Jumps to `yes` if eax ends a line, and goes on if not.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=73A602
    // Broiler-Human:        PENDING
    private void EndsLine(int yes)
    {
        asm.Raw(0x83, 0xF8, 0x0A);                                                                          // cmp eax, 10
        asm.Jump(X86Condition.Equal, yes);
        asm.Raw(0x83, 0xF8, 0x0D);                                                                          // cmp eax, 13
        asm.Jump(X86Condition.Equal, yes);
        asm.Raw(0x8D, 0x88);                                                                                // lea ecx, [rax - 0x2028]
        asm.Imm32(-0x2028);
        asm.Raw(0x83, 0xF9, 0x01);                                                                          // cmp ecx, 1
        asm.Jump(X86Condition.BelowOrEqual, yes);
    }

    // Jumps to `no` unless eax is in the set. It keeps eax and r10 and moves nothing.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D4141E
    // Broiler-Human:        PENDING
    private void In(int set, int no)
    {
        var bounds = pattern.Set(set);

        if (bounds.Length == 0)
        {
            asm.Jump(no);
            return;
        }

        if (bounds.Length <= 4)
        {
            Within(bounds, no);
            return;
        }

        // A set that leaves little out is asked about what it leaves out.
        if (Without(bounds) is { Length: <= 4 } gaps)
        {
            for (var at = 0; at < gaps.Length; at += 2)
            {
                Beside(gaps[at], gaps[at + 1], no);
            }

            return;
        }

        var (row, bit) = Table(set, bounds);
        var wide = asm.Label();
        var holds = asm.Label();
        asm.Raw(0x3D);                                                                                      // cmp eax, 255
        asm.Imm32(255);
        asm.Jump(X86Condition.Above, bounds[^1] <= 255 ? no : wide);
        asm.Raw(0x41, 0xF6, 0x84, 0x03);                                                                    // test byte [r11 + rax + row], bit
        asm.Offset(row);
        asm.Raw(bit);
        asm.Jump(X86Condition.Equal, no);
        asm.Bind(holds);

        if (bounds[^1] <= 255)
        {
            return;
        }

        var above = Above(bounds);
        aside.Enqueue(() =>
        {
            asm.Bind(wide);

            if (above.Length <= 12)
            {
                Within(above, no);
                asm.Jump(holds);
                return;
            }

            Among(set, above, holds, no);
        });
    }

    // Jumps to `no` unless eax lies within one of a few pairs of bounds.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E9E08B
    // Broiler-Human:        PENDING
    private void Within(ReadOnlySpan<int> bounds, int no)
    {
        var holds = asm.Label();

        for (var at = 0; at < bounds.Length; at += 2)
        {
            var last = at == bounds.Length - 2;
            var (low, high) = (bounds[at], bounds[at + 1]);

            if (low == high)
            {
                asm.Raw(0x3D);                                                                              // cmp eax, low
                asm.Imm32(low);
                asm.Jump(last ? X86Condition.NotEqual : X86Condition.Equal, last ? no : holds);
                continue;
            }

            asm.Raw(0x8D, 0x88);                                                                            // lea ecx, [rax - low]
            asm.Imm32(-low);
            asm.Raw(0x81, 0xF9);                                                                            // cmp ecx, high - low
            asm.Imm32(high - low);
            asm.Jump(last ? X86Condition.Above : X86Condition.BelowOrEqual, last ? no : holds);
        }

        asm.Bind(holds);
    }

    // Jumps to `no` if eax lies within these bounds.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1785D0
    // Broiler-Human:        PENDING
    private void Beside(int low, int high, int no)
    {
        if (low == high)
        {
            asm.Raw(0x3D);                                                                                  // cmp eax, low
            asm.Imm32(low);
            asm.Jump(X86Condition.Equal, no);
            return;
        }

        asm.Raw(0x8D, 0x88);                                                                                // lea ecx, [rax - low]
        asm.Imm32(-low);
        asm.Raw(0x81, 0xF9);                                                                                // cmp ecx, high - low
        asm.Imm32(high - low);
        asm.Jump(X86Condition.BelowOrEqual, no);
    }

    // Looks eax up among many bounds, halving them: how many are left at each halving is known here, so there is nothing to count.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9F2C2D
    // Broiler-Human:        PENDING
    private void Among(int set, int[] bounds, int holds, int no)
    {
        if (!searched.TryGetValue(set, out var known))
        {
            searched[set] = known = (asm.Label(), bounds);
        }

        asm.Raw(0x49, 0x8D, 0x8B);                                                                          // lea rcx, [r11 + bounds]
        asm.Offset(known.Label);

        for (var left = bounds.Length / 2; left > 1; left -= left / 2)
        {
            asm.Raw(0x48, 0x8D, 0x91);                                                                      // lea rdx, [rcx + half of them]
            asm.Imm32(left / 2 * 8);
            asm.Raw(0x3B, 0x02, 0x48, 0x0F, 0x4D, 0xCA);                                                    // cmp eax, [rdx]; cmovge rcx, rdx
        }

        asm.Raw(0x3B, 0x01);                                                                                // cmp eax, [rcx]
        asm.Jump(X86Condition.Less, no);
        asm.Raw(0x3B, 0x41, 0x04);                                                                          // cmp eax, [rcx + 4]
        asm.Jump(X86Condition.LessOrEqual, holds);
        asm.Jump(no);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0682F4
    // Broiler-Human:        PENDING
    private int[] Without(ReadOnlySpan<int> bounds)
    {
        var gaps = new List<int>();
        var from = 0;

        for (var at = 0; at < bounds.Length; at += 2)
        {
            if (bounds[at] > from)
            {
                gaps.Add(from);
                gaps.Add(bounds[at] - 1);
            }

            from = bounds[at + 1] + 1;
        }

        // Without pairs no character is longer than a unit.
        var last = pattern.Pairs ? 0x10FFFF : 0xFFFF;

        if (from <= last)
        {
            gaps.Add(from);
            gaps.Add(last);
        }

        return [.. gaps];
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9BA81B
    // Broiler-Human:        PENDING
    private static int[] Above(ReadOnlySpan<int> bounds)
    {
        var above = new List<int>();

        for (var at = 0; at < bounds.Length; at += 2)
        {
            if (bounds[at + 1] > 255)
            {
                above.Add(Math.Max(bounds[at], 256));
                above.Add(bounds[at + 1]);
            }
        }

        return [.. above];
    }

    // The row of the first 256 characters a set is asked of, eight sets to a row.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=38B81A
    // Broiler-Human:        PENDING
    private (int Label, byte Bit) Table(int set, ReadOnlySpan<int> bounds)
    {
        if (rows.TryGetValue(set, out var known))
        {
            return known;
        }

        if (rows.Count % 8 == 0)
        {
            tables.Add(new byte[256]);
            tableLabels.Add(asm.Label());
        }

        var bit = (byte)(1 << (rows.Count % 8));

        for (var at = 0; at < bounds.Length && bounds[at] < 256; at += 2)
        {
            for (var character = bounds[at]; character <= Math.Min(bounds[at + 1], 255); character++)
            {
                tables[^1][character] |= bit;
            }
        }

        return rows[set] = (tableLabels[^1], bit);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=33F58F
    // Broiler-Human:        PENDING
    private void Data()
    {
        asm.Align(16);
        asm.Table();

        for (var at = 0; at < tables.Count; at++)
        {
            asm.Bind(tableLabels[at]);
            asm.Raw(tables[at]);
        }

        foreach (var (label, bounds) in searched.Values)
        {
            asm.Bind(label);

            foreach (var bound in bounds)
            {
                asm.Imm32(bound);
            }
        }

        asm.Code();
    }

    // ---- small things --------------------------------------------------------------------------

    // Charges `cost` before what follows is done.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=145A0B
    // Broiler-Falsified-If: work is done before its charge is paid for
    // Broiler-Human:        PENDING
    private void Afford(int cost)
    {
        if (cost <= sbyte.MaxValue)
        {
            asm.Raw(0x49, 0x83, 0xC0, (byte)cost);                                                          // add r8, cost
        }
        else
        {
            asm.Raw(0x49, 0x81, 0xC0);                                                                      // add r8, cost
            asm.Imm32(cost);
        }

        Settled();
    }

    // Comes back to be paid unless what is spent is paid for.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=63B4DA
    // Broiler-Human:        PENDING
    private void Settled()
    {
        var goes = asm.Label();
        var pay = asm.Label();
        asm.Raw(0x4D, 0x39, 0xC8);                                                                          // cmp r8, r9
        asm.Jump(X86Condition.Above, pay);
        asm.Bind(goes);
        aside.Enqueue(() =>
        {
            asm.Bind(pay);
            Out(X86PatternExit.Pay, goes);
        });
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B6BF4B
    // Broiler-Human:        PENDING
    private void Load(int register, int field)
    {
        asm.Raw((byte)(0x49 | (register >= 8 ? 4 : 0)), 0x8B);                                              // mov register, [r14 + field]
        Field(register, field);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1A5DFA
    // Broiler-Human:        PENDING
    private void Store(int register, int field)
    {
        asm.Raw((byte)(0x49 | (register >= 8 ? 4 : 0)), 0x89);                                              // mov [r14 + field], register
        Field(register, field);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2CDFC3
    // Broiler-Human:        PENDING
    private void Field(int register, int field)
    {
        asm.Raw((byte)(0x86 | ((register & 7) << 3)));
        asm.Imm32(field);
    }

    // A field of the context takes a number.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=26BE1D
    // Broiler-Human:        PENDING
    private void Number(int field, int number)
    {
        asm.Raw(0x49, 0xC7, 0x86);                                                                          // mov qword [r14 + field], number
        asm.Imm32(field);
        asm.Imm32(number);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8B69A9
    // Broiler-Human:        PENDING
    private void MoveNumber(int register, int number)
    {
        if (register >= 8)
        {
            asm.Raw(0x41);
        }

        asm.Raw((byte)(0xB8 | (register & 7)));                                                             // mov register, number
        asm.Imm32(number);
    }

    // An instruction of 32 bits between a register and one of the machine's.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0B1D8B
    // Broiler-Human:        PENDING
    private void Cell(int register, int cell, byte code)
    {
        asm.Raw((byte)(0x41 | (register >= 8 ? 4 : 0)), code, (byte)(0x87 | ((register & 7) << 3)));        // code register, [r15 + cell*4]
        asm.Imm32(checked(cell * 4));
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=736F22
    // Broiler-Human:        PENDING
    private void CompareCell(int cell, int number)
    {
        asm.Raw(0x41, 0x81, 0xBF);                                                                          // cmp dword [r15 + cell*4], number
        asm.Imm32(checked(cell * 4));
        asm.Imm32(number);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8068C3
    // Broiler-Human:        PENDING
    private void Compare(int left, int right) =>
        asm.Raw((byte)(0x48 | (right >= 8 ? 4 : 0) | (left >= 8 ? 1 : 0)), 0x39, (byte)(0xC0 | ((right & 7) << 3) | (left & 7))); // cmp left, right

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C7B131
    // Broiler-Human:        PENDING
    private void Test(int register) =>
        asm.Raw((byte)(0x48 | (register >= 8 ? 5 : 0)), 0x85, (byte)(0xC0 | ((register & 7) << 3) | (register & 7))); // test register, register
}
