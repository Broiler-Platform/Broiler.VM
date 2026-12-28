// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   32
// Annotated:        32/32
// Exempt:           14
// Human-reviewed:   0/32
// IP risk:          Low
// Security risk:    Critical
// Criteria:         28/28
// Resource impact:  3/10 max
// Unverified:       32
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>The emitted bytes of a program, and where in them execution may enter.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=ECEB86
// Broiler-Human:        PENDING
internal sealed class X86Code(byte[] bytes, int[] units, int[][] entries)
{
    /// <summary>The bytes. Offset zero is the routine managed code enters through.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=245A48
    // Broiler-Human:        PENDING
    internal byte[] Bytes { get; } = bytes;

    /// <summary>Per unit, where its code begins.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=660F3B
    // Broiler-Human:        PENDING
    internal int[] Units { get; } = units;

    /// <summary>
    /// Per unit and instruction, the offset execution may enter that instruction at, or minus one where
    /// the code before it left fuel uncounted or a slot cached in a register.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D2E263
    // Broiler-Falsified-If: an offset is recorded for an instruction whose code relies on anything the instruction before it left behind
    // Broiler-Human:        PENDING
    internal int[][] Entries { get; } = entries;
}

/// <summary>Writes one program as x86-64 machine code.</summary>
/// <remarks>
/// <para>
/// <b>Emitted code owns the word plane and nothing else.</b> A constant, a local, a stack shuffle, a jump
/// or a primitive over words is written inline over the frame's slots in memory. Everything else - a value
/// slot, a call, a return, a trap, a jump table, a family's own instruction, a primitive this file does not
/// encode - is one call into the loop, which executes that instruction as the bytecode form does.
/// </para>
/// <para>
/// <b>Registers.</b> <c>rbx</c> is the frame's first word, <c>r12</c> the context, <c>r13</c> the fuel run up and
/// not yet charged; all three survive a call under both conventions. <c>rax</c>, <c>rcx</c> and <c>xmm0</c> are
/// scratch, and a slot is remembered in <c>rax</c> or <c>xmm0</c> only until the next label or call.
/// </para>
/// <para>
/// <b>Fuel.</b> Each instruction's cost is counted when it is written and added to <c>r13</c> in one step
/// before the next label or jump, and every call hands the total over to be charged before the loop does
/// anything. A pure instruction has no effect a refused charge could come too late for, so the verdict at
/// any ceiling is the bytecode form's. Every jump tests the total, which bounds how much can stand uncharged.
/// </para>
/// <para>
/// <b>It is a pure function of the program and the convention</b>, which is what lets the verifier write
/// the bytes again and compare.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=BBAE22
// Broiler-Falsified-If: an instruction written inline has another effect on the frame than the loop gives it, or an address outside the frame's own slots is written
// Broiler-Human:        PENDING
internal sealed class X86UnitEmitter
{
    /// <summary>The uncharged fuel a jump lets stand before it is charged.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=28193C
    // Broiler-Human:        PENDING
    private const int DebtThreshold = 1024;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4A831C
    // Broiler-Human:        PENDING
    private readonly X86Assembler asm = new();

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=79E32F
    // Broiler-Human:        PENDING
    private readonly bool windows;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6AB63E
    // Broiler-Human:        PENDING
    private readonly int leave;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2BDC2C
    // Broiler-Human:        PENDING
    private readonly int elsewhere;

    // The unit being written.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=107B26
    // Broiler-Human:        PENDING
    private UbcUnitCode code = null!;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C5F0A8
    // Broiler-Human:        PENDING
    private int[] labels = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=920134
    // Broiler-Human:        PENDING
    private readonly List<Action> stubs = [];

    // Fuel of instructions written since r13 was last brought up to date, and since a test of it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=0346FA
    // Broiler-Falsified-If: it differs from the cost of the instructions written since the last addition to r13
    // Broiler-Human:        PENDING
    private int pending;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=43E154
    // Broiler-Human:        PENDING
    private int untested;

    // The slot rax or xmm0 holds, or minus one.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D40012
    // Broiler-Falsified-If: it names a slot whose bits rax does not hold
    // Broiler-Human:        PENDING
    private int raxSlot = -1;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=692AA2
    // Broiler-Falsified-If: it names a slot whose binary64 xmm0 does not hold
    // Broiler-Human:        PENDING
    private int xmmSlot = -1;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=15DA90
    // Broiler-Falsified-If: the registers it is told to use are not those of the convention its form is named for
    // Broiler-Human:        PENDING
    private X86UnitEmitter(bool windows)
    {
        this.windows = windows;
        leave = asm.Label();
        elsewhere = asm.Label();

        // enter(context, address): four saved registers and forty bytes, which align the stack and give
        // the Windows convention its shadow space.
        asm.Raw(0x53, 0x41, 0x54, 0x41, 0x55, 0x41, 0x56);              // push rbx, r12, r13, r14
        asm.Raw(0x48, 0x83, 0xEC, 0x28);                                // sub rsp, 40
        asm.Raw(windows ? [0x49, 0x89, 0xCC] : [0x49, 0x89, 0xFC]);     // mov r12, rcx | rdi
        asm.Raw(0x49, 0x8B, 0x5C, 0x24, 0x10);                          // mov rbx, [r12+16]
        asm.Raw(0x45, 0x31, 0xED);                                      // xor r13d, r13d
        asm.Raw(windows ? [0xFF, 0xE2] : [0xFF, 0xE6]);                 // jmp rdx | rsi

        asm.Bind(elsewhere);
        asm.Raw(0x48, 0x85, 0xC0);                                      // test rax, rax
        asm.Jump(X86Condition.Equal, leave);
        asm.Raw(0x49, 0x8B, 0x5C, 0x24, 0x10);                          // mov rbx, [r12+16]
        asm.Raw(0xFF, 0xE0);                                            // jmp rax

        asm.Bind(leave);
        asm.Raw(0x48, 0x83, 0xC4, 0x28);                                // add rsp, 40
        asm.Raw(0x41, 0x5E, 0x41, 0x5D, 0x41, 0x5C, 0x5B, 0xC3);        // pop r14, r13, r12, rbx; ret
    }

    /// <summary>Writes every unit of <paramref name="program"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=E82683
    // Broiler-Falsified-If: two calls over one program answer different bytes
    // Broiler-Human:        PENDING
    internal static X86Code Emit(UbcVerifiedProgram program, bool windows, int alignment)
    {
        var emitter = new X86UnitEmitter(windows);
        var units = new int[program.Units.Length];
        var entries = new int[units.Length][];

        for (var unit = 0; unit < units.Length; unit++)
        {
            emitter.asm.Align(alignment);
            units[unit] = emitter.asm.Position;
            entries[unit] = emitter.Unit(program, program.Units[unit]);
        }

        return new X86Code(emitter.asm.Finish(), units, entries);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=BB0A0B
    // Broiler-Falsified-If: an instruction control can reach has no code, or code reads a word above the height the walk proved
    // Broiler-Human:        PENDING
    private int[] Unit(UbcVerifiedProgram program, UbcUnitCode unit)
    {
        code = unit;
        var instructions = unit.Instructions;
        var targeted = Targets(program, unit);
        labels = new int[instructions.Length];
        var entries = new int[instructions.Length];
        Forget();
        pending = untested = 0;

        for (var index = 0; index < labels.Length; index++)
        {
            labels[index] = asm.Label();
            entries[index] = -1;
        }

        var spans = Spans(unit);

        for (var index = 0; index < instructions.Length; index++)
        {
            if (spans[index] != 0)
            {
                index = Span(index, index + spans[index], targeted, entries) - 1;
                continue;
            }

            if (targeted[index])
            {
                Flush();
                Forget();
            }

            // A long run with no jump in it owes a test of its own.
            if (untested >= DebtThreshold)
            {
                Test(index);
            }

            asm.Bind(labels[index]);

            if (pending == 0 && raxSlot < 0 && xmmSlot < 0)
            {
                entries[index] = asm.Position;
            }

            index += Instruction(index, in instructions.ItemRef(index), targeted);
        }

        for (var stub = 0; stub < stubs.Count; stub++)
        {
            stubs[stub]();
        }

        stubs.Clear();
        return entries;
    }

    /// <summary>
    /// Per instruction, the length of the span the loop is handed that begins there, or zero for one written
    /// inline or inside a span.
    /// </summary>
    /// <remarks>
    /// Going into managed code and back costs what several of the loop's instructions do. So a run of
    /// instructions emitted code cannot write is one call, the jumps among them included, and a run of one or
    /// two that it could write is left to the loop when the loop is on either side of it.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=897034
    // Broiler-Falsified-If: an instruction is in no span and is not one Instruction writes inline
    // Broiler-Human:        PENDING
    private static int[] Spans(UbcUnitCode unit)
    {
        const int WorthLeaving = 3;
        var instructions = unit.Instructions;
        var inline = new bool[instructions.Length];

        for (var index = 0; index < inline.Length; index++)
        {
            ref readonly var ins = ref instructions.ItemRef(index);
            inline[index] = ins.Row is { } row
                ? row.Kind == UbcInstructionKind.Primitive && row.Primitive is { } primitive && Writes(primitive)
                : ins.ValuePops == 0 && ins.ValuePushes == 0 && ins.Plane != UbcPlane.Value &&
                    (UbcOpcode)ins.Opcode is not (UbcOpcode.Return or UbcOpcode.Call or UbcOpcode.JumpTable or UbcOpcode.Trap);
        }

        for (var index = 0; index < inline.Length;)
        {
            var end = index;

            while (end < inline.Length && inline[end])
            {
                end++;
            }

            // A run that ends the unit or begins it borders the loop on one side alone and is judged alike.
            var worth = end - index >= WorthLeaving;

            for (; index < end; index++)
            {
                inline[index] = worth;
            }

            while (index < inline.Length && !inline[index])
            {
                index++;
            }
        }

        var spans = new int[inline.Length];

        for (var index = 0; index < inline.Length;)
        {
            var end = index;

            while (end < inline.Length && !inline[end])
            {
                end++;
            }

            if (end != index)
            {
                spans[index] = end - index;
            }

            index = Math.Max(end, index + 1);
        }

        return spans;
    }

    /// <summary>A length no emission of <paramref name="program"/> passes, found without writing it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=205348
    // Broiler-Falsified-If: an emission is longer than it
    // Broiler-Human:        PENDING
    internal static ulong Bound(UbcVerifiedProgram program)
    {
        // The entering routine and a unit's alignment; one call into the loop, or one test of the fuel, with what
        // surrounds it; and one slot moved, for the instructions that move as many as they are told.
        const ulong Routine = 128, Site = 64, Moved = 24;
        var bound = Routine;

        foreach (var unit in program.Units)
        {
            var spans = Spans(unit);
            var targeted = Targets(program, unit);
            var left = 0;
            var cost = 0UL;
            bound += 16;

            for (var index = 0; index < spans.Length; index++)
            {
                ref readonly var ins = ref unit.Instructions.ItemRef(index);

                if (spans[index] != 0)
                {
                    left = spans[index];
                    bound += Site;
                }
                else if (left > 0)
                {
                    bound += targeted[index] || Returns(in unit.Instructions.ItemRef(index - 1)) ? Site : 0;
                }
                else
                {
                    bound += Longest(in ins) + (Moved * (ulong)ins.WordPushes);
                    cost += ins.Row?.Cost ?? 1UL;
                }

                left--;
            }

            // A run with no jump in it is tested each time it has cost the threshold.
            bound += Site * ((cost / DebtThreshold) + 1);
        }

        return bound;
    }

    /// <summary>The longest sequence an inline instruction is written as, its stubs with it, but for the slots it moves.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DD326C
    // Broiler-Falsified-If: an instruction is written longer than it
    // Broiler-Human:        PENDING
    private static ulong Longest(in UbcInstruction ins) => ins.Row is { } row
        ? row.Primitive is
            UbcPrimitive.F32Add or UbcPrimitive.F32Sub or UbcPrimitive.F32Mul or UbcPrimitive.F32Div or UbcPrimitive.F32Sqrt or
            UbcPrimitive.F64Add or UbcPrimitive.F64Sub or UbcPrimitive.F64Mul or UbcPrimitive.F64Div or UbcPrimitive.F64Sqrt
            ? 112UL
            : 48UL
        : (UbcOpcode)ins.Opcode is UbcOpcode.Jump or UbcOpcode.JumpIfZero or UbcOpcode.JumpIfNonZero ? 80UL : 40UL;

    /// <summary>Writes a span: one call at its start, and one at each instruction in it something else transfers to.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=0AB547
    // Broiler-Falsified-If: execution can arrive at an instruction of the span with no code for it to arrive at
    // Broiler-Human:        PENDING
    private int Span(int from, int to, bool[] targeted, int[] entries)
    {
        var instructions = code.Instructions;
        var after = asm.Label();
        var first = true;

        for (var index = from; index < to; index++)
        {
            // After an instruction that enters another frame, the frame comes back to the one after it.
            if (index != from && !targeted[index] && !Returns(in instructions.ItemRef(index - 1)))
            {
                continue;
            }

            if (!first)
            {
                asm.Jump(after);
            }

            if (first && targeted[index])
            {
                Flush();
            }

            first = false;
            asm.Bind(labels[index]);

            if (pending == 0)
            {
                entries[index] = asm.Position;
            }

            Call(index, pending, 0x00, ((long)to << 32) | (uint)from);
            pending = untested = 0;
            Forget();
            asm.Raw(0x48, 0x83, 0xF8, 0x01);                            // cmp rax, 1
            asm.Jump(X86Condition.NotEqual, elsewhere);
        }

        asm.Bind(after);
        return to;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=619E40
    // Broiler-Human:        PENDING
    private static bool Returns(in UbcInstruction ins) => ins.Row is { } row
        ? row.Kind is UbcInstructionKind.Call or UbcInstructionKind.Suspend
        : (UbcOpcode)ins.Opcode == UbcOpcode.Call;

    /// <summary>The instructions control reaches by anything but falling into them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=A1470C
    // Broiler-Falsified-If: an instruction some jump, table or region reaches is not marked
    // Broiler-Human:        PENDING
    private static bool[] Targets(UbcVerifiedProgram program, UbcUnitCode unit)
    {
        var targeted = new bool[unit.Instructions.Length];

        foreach (ref readonly var instruction in unit.Instructions.AsSpan())
        {
            if (instruction.Target >= 0)
            {
                targeted[instruction.Target] = true;
            }

            if (!instruction.IsFamily && (UbcOpcode)instruction.Opcode == UbcOpcode.JumpTable)
            {
                foreach (var target in program.JumpTableTargets[instruction.Index])
                {
                    targeted[target] = true;
                }
            }
        }

        foreach (ref readonly var region in unit.Regions.AsSpan())
        {
            targeted[region.Handler] = true;
        }

        return targeted;
    }

    /// <summary>Writes one instruction, and answers how many after it were written with it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=3A60CB
    // Broiler-Falsified-If: an inline form leaves other words, or takes another branch, than the loop executing the same instruction
    // Broiler-Human:        PENDING
    private int Instruction(int index, in UbcInstruction ins, bool[] targeted)
    {
        var top = code.WordLocals + ins.WordHeight;

        if (ins.Row is { } row)
        {
            if (row.Kind == UbcInstructionKind.Primitive && row.Primitive is { } primitive)
            {
                if (Fuses(index, targeted) && Comparison(primitive) is { } comparison)
                {
                    CompareAndJump(index, in ins, comparison, top - ins.WordPops);
                    return 1;
                }

                if (Primitive(index, primitive, top - ins.WordPops, checked((int)row.Cost)))
                {
                    return 0;
                }
            }

            throw new InvalidOperationException("a family instruction outside every span has no inline form");
        }

        switch ((UbcOpcode)ins.Opcode)
        {
            case UbcOpcode.Nop:
            case UbcOpcode.Drop:
                Cost(1);
                return 0;

            case UbcOpcode.Jump:
                Cost(1);
                Test(index);
                asm.Jump(labels[ins.Target]);
                return 0;

            case UbcOpcode.JumpIfZero:
            case UbcOpcode.JumpIfNonZero:
                Cost(1);
                Test(index);
                asm.Slot(7, top - 1, 0x83);                             // cmp dword [slot], imm8
                asm.Raw(0x00);
                asm.Jump((UbcOpcode)ins.Opcode == UbcOpcode.JumpIfZero ? X86Condition.Equal : X86Condition.NotEqual, labels[ins.Target]);
                return 0;

            case UbcOpcode.Dup:
                Move(top - 1, top);
                break;

            case UbcOpcode.Dup2:
                Move(top - 2, top);
                Move(top - 1, top + 1);
                break;

            case UbcOpcode.Swap:
                Load(top - 1);
                asm.Slot(1, top - 2, 0x48, 0x8B);                       // mov rcx, [slot]
                Store(top - 2);
                asm.Slot(1, top - 1, 0x48, 0x89);                       // mov [slot], rcx
                Overwritten(top - 1);
                break;

            case UbcOpcode.Pick:
                Move(top - 1 - ins.Index, top);
                break;

            case UbcOpcode.Select:
                {
                    // [a b c] -> c ? a : b, over a's slot.
                    asm.Slot(0, top - 3, 0x48, 0x8B);                   // mov rax, [a]
                    asm.Slot(7, top - 1, 0x83);                         // cmp dword [c], 0
                    asm.Raw(0x00);
                    asm.Slot(0, top - 2, 0x48, 0x0F, 0x44);             // cmove rax, [b]
                    Store(top - 3);
                    break;
                }

            case UbcOpcode.Squash:
                {
                    var kept = ins.WordPushes;
                    var dropped = ins.WordPops - kept;

                    for (var slot = top - kept; dropped != 0 && slot < top; slot++)
                    {
                        Move(slot, slot - dropped);
                    }

                    break;
                }

            case UbcOpcode.LocalGet:
                Move(ins.Index, top);
                break;

            case UbcOpcode.LocalSet:
            case UbcOpcode.LocalTee:
                Move(top - 1, ins.Index);
                break;

            case UbcOpcode.ConstI32:
            case UbcOpcode.ConstI64:
            case UbcOpcode.ConstF32:
            case UbcOpcode.ConstF64:
                if (ins.Operand <= uint.MaxValue)
                {
                    asm.Raw(0xB8);                                      // mov eax, imm32
                    asm.Imm32((int)(uint)ins.Operand);
                }
                else
                {
                    asm.Raw(0x48, 0xB8);                                // mov rax, imm64
                    asm.Imm64(ins.Operand);
                }

                Store(top);
                break;

            default:
                throw new InvalidOperationException("a common instruction outside every span has no inline form");
        }

        Cost(1);
        return 0;
    }

    // ---- fuel and calls into the loop --------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C10BAC
    // Broiler-Falsified-If: the fuel run up at a point of the code is not the number of instructions executed since the last settlement
    // Broiler-Human:        PENDING
    private void Cost(int fuel)
    {
        pending += fuel;
        untested += fuel;
    }

    /// <summary>Brings <c>r13</c> up to date.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=8135F8
    // Broiler-Falsified-If: the flags or registers an instruction already written relies on are lost here
    // Broiler-Human:        PENDING
    private void Flush()
    {
        if (pending != 0)
        {
            asm.Raw(0x49, 0x81, 0xC5);                                  // add r13, imm32
            asm.Imm32(pending);
            pending = 0;
        }
    }

    /// <summary>Charges the fuel run up when it has passed the threshold; written before every jump.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=9D6A60
    // Broiler-Falsified-If: a cycle of the unit exists on which this is never executed
    // Broiler-Human:        PENDING
    private void Test(int index)
    {
        Flush();
        Forget();
        untested = 0;
        var settle = asm.Label();
        var back = asm.Label();
        asm.Raw(0x49, 0x81, 0xFD);                                      // cmp r13, imm32
        asm.Imm32(DebtThreshold);
        asm.Jump(X86Condition.GreaterOrEqual, settle);
        asm.Bind(back);
        stubs.Add(() =>
        {
            asm.Bind(settle);
            Call(index, 0, 0x08);
            asm.Raw(0x48, 0x85, 0xC0);                                  // test rax, rax
            asm.Jump(X86Condition.Equal, leave);
            asm.Jump(back);
        });
    }

    /// <summary>Calls the context's routine at <paramref name="routine"/> with the instruction and all fuel run up.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=CCFBF7
    // Broiler-Falsified-If: the call is made with arguments the process's convention does not read
    // Broiler-Human:        PENDING
    private void Call(int index, int uncounted, byte routine, long span = 0)
    {
        if (routine == 0x00)
        {
            asm.Raw(windows ? [0x49, 0xB8] : [0x48, 0xBA]);             // mov r8 | rdx, imm64
            asm.Imm64((ulong)span);
        }

        asm.Raw(windows ? (byte)0xB9 : (byte)0xBF);                     // mov ecx | edi, imm32
        asm.Imm32(index);
        asm.Raw(windows ? [0x49, 0x8D, 0x95] : [0x49, 0x8D, 0xB5]);     // lea rdx | rsi, [r13+disp32]
        asm.Imm32(uncounted);
        asm.Raw(0x41, 0xFF, 0x54, 0x24, routine);                       // call [r12+routine]
        asm.Raw(0x45, 0x31, 0xED);                                      // xor r13d, r13d
    }

    // ---- slots and the two scratch registers -------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7D9442
    // Broiler-Human:        PENDING
    private void Forget() => raxSlot = xmmSlot = -1;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A37ADB
    // Broiler-Falsified-If: a register is still taken to hold a slot written since
    // Broiler-Human:        PENDING
    private void Overwritten(int slot)
    {
        if (raxSlot == slot)
        {
            raxSlot = -1;
        }

        if (xmmSlot == slot)
        {
            xmmSlot = -1;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=CF4197
    // Broiler-Falsified-If: it reads a slot other than the one named at its frame offset
    // Broiler-Human:        PENDING
    private void Load(int slot)
    {
        if (raxSlot != slot)
        {
            asm.Slot(0, slot, 0x48, 0x8B);                              // mov rax, [slot]
            raxSlot = slot;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C9C61A
    // Broiler-Falsified-If: it writes a slot other than the one named at its frame offset
    // Broiler-Human:        PENDING
    private void Store(int slot)
    {
        Overwritten(slot);
        asm.Slot(0, slot, 0x48, 0x89);                                  // mov [slot], rax
        raxSlot = slot;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=FCF351
    // Broiler-Falsified-If: the slot moved to does not hold the word of the slot moved from, or the cached slot is taken for another
    // Broiler-Human:        PENDING
    private void Move(int from, int to)
    {
        if (xmmSlot == from && raxSlot != from)
        {
            Overwritten(to);
            asm.Slot(0, to, 0xF2, 0x0F, 0x11);                          // movsd [slot], xmm0
            xmmSlot = to;
            return;
        }

        Load(from);
        Store(to);
    }

    // ---- primitives --------------------------------------------------------------------------------

    /// <summary>How an integer or ordered floating comparison is written: the compare, and the condition it leaves.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=86F1ED
    // Broiler-Human:        PENDING
    private readonly record struct Compare(byte[] Load, byte[] Against, bool Swapped, X86Condition Condition);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2ED13D
    // Broiler-Human:        PENDING
    private static Compare Integer(bool wide, X86Condition condition) => wide
        ? new([0x48, 0x8B], [0x48, 0x3B], false, condition)
        : new([0x8B], [0x3B], false, condition);

    // `above` and `above or equal` are false when an operand is a NaN, so `less` is asked as `greater`
    // with its operands exchanged and no parity test is needed.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=497DB3
    // Broiler-Human:        PENDING
    private static Compare Floating(bool wide, bool swapped, X86Condition condition) => wide
        ? new([0xF2, 0x0F, 0x10], [0x66, 0x0F, 0x2E], swapped, condition)
        : new([0xF3, 0x0F, 0x10], [0x0F, 0x2E], swapped, condition);

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=5BA049
    // Broiler-Falsified-If: a comparison is given a condition that differs from the primitive's meaning for some operands
    // Broiler-Human:        PENDING
    private static Compare? Comparison(UbcPrimitive primitive) => primitive switch
    {
        UbcPrimitive.I32Eq => Integer(false, X86Condition.Equal),
        UbcPrimitive.I32Ne => Integer(false, X86Condition.NotEqual),
        UbcPrimitive.I32LtS => Integer(false, X86Condition.Less),
        UbcPrimitive.I32LtU => Integer(false, X86Condition.Below),
        UbcPrimitive.I32GtS => Integer(false, X86Condition.Greater),
        UbcPrimitive.I32GtU => Integer(false, X86Condition.Above),
        UbcPrimitive.I32LeS => Integer(false, X86Condition.LessOrEqual),
        UbcPrimitive.I32LeU => Integer(false, X86Condition.BelowOrEqual),
        UbcPrimitive.I32GeS => Integer(false, X86Condition.GreaterOrEqual),
        UbcPrimitive.I32GeU => Integer(false, X86Condition.AboveOrEqual),
        UbcPrimitive.I64Eq => Integer(true, X86Condition.Equal),
        UbcPrimitive.I64Ne => Integer(true, X86Condition.NotEqual),
        UbcPrimitive.I64LtS => Integer(true, X86Condition.Less),
        UbcPrimitive.I64LtU => Integer(true, X86Condition.Below),
        UbcPrimitive.I64GtS => Integer(true, X86Condition.Greater),
        UbcPrimitive.I64GtU => Integer(true, X86Condition.Above),
        UbcPrimitive.I64LeS => Integer(true, X86Condition.LessOrEqual),
        UbcPrimitive.I64LeU => Integer(true, X86Condition.BelowOrEqual),
        UbcPrimitive.I64GeS => Integer(true, X86Condition.GreaterOrEqual),
        UbcPrimitive.I64GeU => Integer(true, X86Condition.AboveOrEqual),
        UbcPrimitive.F32Lt => Floating(false, true, X86Condition.Above),
        UbcPrimitive.F32Gt => Floating(false, false, X86Condition.Above),
        UbcPrimitive.F32Le => Floating(false, true, X86Condition.AboveOrEqual),
        UbcPrimitive.F32Ge => Floating(false, false, X86Condition.AboveOrEqual),
        UbcPrimitive.F64Lt => Floating(true, true, X86Condition.Above),
        UbcPrimitive.F64Gt => Floating(true, false, X86Condition.Above),
        UbcPrimitive.F64Le => Floating(true, true, X86Condition.AboveOrEqual),
        UbcPrimitive.F64Ge => Floating(true, false, X86Condition.AboveOrEqual),
        _ => null,
    };

    /// <summary>Whether the instruction after <paramref name="index"/> is a conditional jump only this one reaches.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=97F1E5
    // Broiler-Falsified-If: it answers true for a jump some other instruction transfers to
    // Broiler-Human:        PENDING
    private bool Fuses(int index, bool[] targeted)
    {
        var instructions = code.Instructions;
        return index + 1 < instructions.Length && !targeted[index + 1] && !instructions[index + 1].IsFamily &&
            (UbcOpcode)instructions[index + 1].Opcode is UbcOpcode.JumpIfZero or UbcOpcode.JumpIfNonZero;
    }

    /// <summary>Writes the compare; the flags are the answer.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E3B175
    // Broiler-Falsified-If: an unordered operand makes a comparison true that the primitive table answers false
    // Broiler-Human:        PENDING
    private void Compared(Compare comparison, int args)
    {
        asm.Slot(0, comparison.Swapped ? args + 1 : args, comparison.Load);
        asm.Slot(0, comparison.Swapped ? args : args + 1, comparison.Against);
    }

    /// <summary>
    /// Writes a comparison and the jump after it as one compare and branch. The word the comparison would
    /// have pushed is popped by the jump, so nothing can read the slot it is left out of.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=BB20A5
    // Broiler-Falsified-If: the fused pair branches where the comparison and the jump executed apart would not
    // Broiler-Human:        PENDING
    private void CompareAndJump(int index, in UbcInstruction ins, Compare comparison, int args)
    {
        var jump = code.Instructions[index + 1];
        Cost(checked((int)ins.Row!.Cost + 1));
        Test(index);
        Compared(comparison, args);

        // The inverse of `above` is taken on a NaN too, which is what jumping on zero asks.
        var condition = (UbcOpcode)jump.Opcode == UbcOpcode.JumpIfNonZero
            ? comparison.Condition
            : (X86Condition)((byte)comparison.Condition ^ 1);
        asm.Jump(condition, labels[jump.Target]);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=4A01DE
    // Broiler-Human:        PENDING
    private void Boolean(X86Condition condition, int slot)
    {
        asm.Raw(0x0F, (byte)(0x90 | (byte)condition), 0xC0);            // setcc al
        asm.Raw(0x0F, 0xB6, 0xC0);                                      // movzx eax, al
        Store(slot);
    }

    /// <summary>Whether <see cref="Primitive"/> writes the primitive inline.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=F4C1DD
    // Broiler-Falsified-If: it differs from what Primitive answers
    // Broiler-Human:        PENDING
    private static bool Writes(UbcPrimitive primitive) =>
        Comparison(primitive) is not null || primitive is
            UbcPrimitive.I32Add or UbcPrimitive.I32Sub or UbcPrimitive.I32And or UbcPrimitive.I32Or or UbcPrimitive.I32Xor or UbcPrimitive.I32Mul or
            UbcPrimitive.I64Add or UbcPrimitive.I64Sub or UbcPrimitive.I64And or UbcPrimitive.I64Or or UbcPrimitive.I64Xor or UbcPrimitive.I64Mul or
            UbcPrimitive.I32Shl or UbcPrimitive.I32ShrU or UbcPrimitive.I32ShrS or UbcPrimitive.I32Rotl or UbcPrimitive.I32Rotr or
            UbcPrimitive.I64Shl or UbcPrimitive.I64ShrU or UbcPrimitive.I64ShrS or UbcPrimitive.I64Rotl or UbcPrimitive.I64Rotr or
            UbcPrimitive.I32Eqz or UbcPrimitive.I64Eqz or UbcPrimitive.F32Eq or UbcPrimitive.F32Ne or UbcPrimitive.F64Eq or UbcPrimitive.F64Ne or
            UbcPrimitive.F32Add or UbcPrimitive.F32Sub or UbcPrimitive.F32Mul or UbcPrimitive.F32Div or UbcPrimitive.F32Sqrt or
            UbcPrimitive.F64Add or UbcPrimitive.F64Sub or UbcPrimitive.F64Mul or UbcPrimitive.F64Div or UbcPrimitive.F64Sqrt or
            UbcPrimitive.F32Neg or UbcPrimitive.F32Abs or UbcPrimitive.F64Neg or UbcPrimitive.F64Abs or
            UbcPrimitive.I32WrapI64 or UbcPrimitive.I64ExtendI32U or UbcPrimitive.I64ExtendI32S or
            UbcPrimitive.I32ReinterpretF32 or UbcPrimitive.F32ReinterpretI32 or UbcPrimitive.I64ReinterpretF64 or UbcPrimitive.F64ReinterpretI64 or
            UbcPrimitive.F64ConvertI32S or UbcPrimitive.F64ConvertI32U or UbcPrimitive.F64ConvertI64S or
            UbcPrimitive.F32ConvertI32S or UbcPrimitive.F32ConvertI32U or UbcPrimitive.F32ConvertI64S;

    /// <summary>Writes a primitive inline, or answers false for one the loop executes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=380778
    // Broiler-Falsified-If: the word it leaves differs from UbcPrimitives.Evaluate's in any bit for some operands
    // Broiler-Human:        PENDING
    private bool Primitive(int index, UbcPrimitive primitive, int args, int cost)
    {
        if (Comparison(primitive) is { } comparison)
        {
            Compared(comparison, args);
            Forget();
            Boolean(comparison.Condition, args);
            Cost(cost);
            return true;
        }

        switch (primitive)
        {
            case UbcPrimitive.I32Add: Binary(false, 0x03); break;
            case UbcPrimitive.I32Sub: Binary(false, 0x2B); break;
            case UbcPrimitive.I32And: Binary(false, 0x23); break;
            case UbcPrimitive.I32Or: Binary(false, 0x0B); break;
            case UbcPrimitive.I32Xor: Binary(false, 0x33); break;
            case UbcPrimitive.I32Mul: Binary(false, 0x0F, 0xAF); break;
            case UbcPrimitive.I64Add: Binary(true, 0x03); break;
            case UbcPrimitive.I64Sub: Binary(true, 0x2B); break;
            case UbcPrimitive.I64And: Binary(true, 0x23); break;
            case UbcPrimitive.I64Or: Binary(true, 0x0B); break;
            case UbcPrimitive.I64Xor: Binary(true, 0x33); break;
            case UbcPrimitive.I64Mul: Binary(true, 0x0F, 0xAF); break;

            // The processor masks the count to five bits, or six for the wide form, as the table does.
            case UbcPrimitive.I32Shl: Shift(false, 0xE0); break;
            case UbcPrimitive.I32ShrU: Shift(false, 0xE8); break;
            case UbcPrimitive.I32ShrS: Shift(false, 0xF8); break;
            case UbcPrimitive.I32Rotl: Shift(false, 0xC0); break;
            case UbcPrimitive.I32Rotr: Shift(false, 0xC8); break;
            case UbcPrimitive.I64Shl: Shift(true, 0xE0); break;
            case UbcPrimitive.I64ShrU: Shift(true, 0xE8); break;
            case UbcPrimitive.I64ShrS: Shift(true, 0xF8); break;
            case UbcPrimitive.I64Rotl: Shift(true, 0xC0); break;
            case UbcPrimitive.I64Rotr: Shift(true, 0xC8); break;

            case UbcPrimitive.I32Eqz: Zero(false); break;
            case UbcPrimitive.I64Eqz: Zero(true); break;

            case UbcPrimitive.F32Eq: Equality(false, false); break;
            case UbcPrimitive.F32Ne: Equality(false, true); break;
            case UbcPrimitive.F64Eq: Equality(true, false); break;
            case UbcPrimitive.F64Ne: Equality(true, true); break;

            case UbcPrimitive.F32Add: Arithmetic(false, 0x58, true); break;
            case UbcPrimitive.F32Sub: Arithmetic(false, 0x5C, true); break;
            case UbcPrimitive.F32Mul: Arithmetic(false, 0x59, true); break;
            case UbcPrimitive.F32Div: Arithmetic(false, 0x5E, true); break;
            case UbcPrimitive.F32Sqrt: Arithmetic(false, 0x51, false); break;
            case UbcPrimitive.F64Add: Arithmetic(true, 0x58, true); break;
            case UbcPrimitive.F64Sub: Arithmetic(true, 0x5C, true); break;
            case UbcPrimitive.F64Mul: Arithmetic(true, 0x59, true); break;
            case UbcPrimitive.F64Div: Arithmetic(true, 0x5E, true); break;
            case UbcPrimitive.F64Sqrt: Arithmetic(true, 0x51, false); break;

            case UbcPrimitive.F32Neg: Sign(0x0F, 0xBA, 0xF8, 31); break;                // btc eax, 31
            case UbcPrimitive.F32Abs: Sign(0x0F, 0xBA, 0xF0, 31); break;                // btr eax, 31
            case UbcPrimitive.F64Neg: Sign(0x48, 0x0F, 0xBA, 0xF8, 63); break;          // btc rax, 63
            case UbcPrimitive.F64Abs: Sign(0x48, 0x0F, 0xBA, 0xF0, 63); break;          // btr rax, 63

            case UbcPrimitive.I32WrapI64: Narrow(0x8B); break;                          // mov eax, [slot]
            case UbcPrimitive.I64ExtendI32U: Narrow(0x8B); break;
            case UbcPrimitive.I32ReinterpretF32: Narrow(0x8B); break;
            case UbcPrimitive.F32ReinterpretI32: Narrow(0x8B); break;
            case UbcPrimitive.I64ExtendI32S: Narrow(0x48, 0x63); break;                 // movsxd rax, [slot]
            case UbcPrimitive.I64ReinterpretF64: break;
            case UbcPrimitive.F64ReinterpretI64: break;

            case UbcPrimitive.F64ConvertI32S: Converted(true, 0xF2, 0x0F, 0x2A); break;         // cvtsi2sd xmm0, dword
            case UbcPrimitive.F64ConvertI32U: Widened(true, 0xF2); break;
            case UbcPrimitive.F64ConvertI64S: Converted(true, 0xF2, 0x48, 0x0F, 0x2A); break;
            case UbcPrimitive.F32ConvertI32S: Converted(false, 0xF3, 0x0F, 0x2A); break;
            case UbcPrimitive.F32ConvertI32U: Widened(false, 0xF3); break;
            case UbcPrimitive.F32ConvertI64S: Converted(false, 0xF3, 0x48, 0x0F, 0x2A); break;

            default:
                return false;
        }

        Cost(cost);
        return true;

        void Binary(bool wide, params ReadOnlySpan<byte> operation)
        {
            Load(args);

            if (wide)
            {
                asm.Raw(0x48);
            }

            asm.Slot(0, args + 1, operation);
            Store(args);
        }

        void Shift(bool wide, byte operation)
        {
            Load(args);
            asm.Slot(1, args + 1, 0x8B);                                // mov ecx, [slot]

            if (wide)
            {
                asm.Raw(0x48);
            }

            asm.Raw(0xD3, operation);
            Store(args);
        }

        void Zero(bool wide)
        {
            if (wide)
            {
                asm.Raw(0x48);
            }

            asm.Slot(7, args, 0x83);                                    // cmp [slot], imm8
            asm.Raw(0x00);
            Boolean(X86Condition.Equal, args);
        }

        // Equal is ZF set and PF clear: an unordered compare sets both.
        void Equality(bool wide, bool negated)
        {
            Compared(Floating(wide, false, X86Condition.Equal), args);
            Forget();
            asm.Raw(0x0F, 0x9B, 0xC1);                                  // setnp cl
            asm.Raw(0x0F, 0x94, 0xC0);                                  // sete al
            asm.Raw(0x20, 0xC8);                                        // and al, cl
            asm.Raw(0x0F, 0xB6, 0xC0);                                  // movzx eax, al

            if (negated)
            {
                asm.Raw(0x83, 0xF0, 0x01);                              // xor eax, 1
            }

            Store(args);
        }

        void Sign(params ReadOnlySpan<byte> operation)
        {
            Load(args);
            asm.Raw(operation);
            Store(args);
        }

        void Narrow(params ReadOnlySpan<byte> operation)
        {
            asm.Slot(0, args, operation);
            Store(args);
        }

        void Converted(bool wide, params ReadOnlySpan<byte> operation)
        {
            asm.Raw(0x0F, 0x57, 0xC0);                                  // xorps xmm0, xmm0
            asm.Slot(0, args, operation);
            Result(wide);
        }

        // An unsigned word is a non-negative signed one of twice the width.
        void Widened(bool wide, byte prefix)
        {
            raxSlot = -1;
            asm.Slot(0, args, 0x8B);                                    // mov eax, [slot]
            asm.Raw(0x0F, 0x57, 0xC0);                                  // xorps xmm0, xmm0
            asm.Raw(prefix, 0x48, 0x0F, 0x2A, 0xC0);                    // cvtsi2s* xmm0, rax
            Result(wide);
        }

        void Result(bool wide)
        {
            if (wide)
            {
                raxSlot = -1;
                asm.Slot(0, args, 0xF2, 0x0F, 0x11);                    // movsd [slot], xmm0
                xmmSlot = args;
            }
            else
            {
                xmmSlot = -1;
                asm.Raw(0x66, 0x0F, 0x7E, 0xC0);                        // movd eax, xmm0
                Store(args);
            }
        }

        // A NaN's bits are the table's to say, so a NaN answer goes to the loop, whose operands are
        // still in their slots, and comes back after the instruction.
        void Arithmetic(bool wide, byte operation, bool binary)
        {
            var prefix = wide ? (byte)0xF2 : (byte)0xF3;

            if (binary)
            {
                if (!wide || xmmSlot != args)
                {
                    asm.Slot(0, args, prefix, 0x0F, 0x10);              // movs* xmm0, [slot]
                }

                asm.Slot(0, args + 1, prefix, 0x0F, operation);
            }
            else
            {
                asm.Slot(0, args, prefix, 0x0F, operation);
            }

            if (wide)
            {
                asm.Raw(0x66);
            }

            asm.Raw(0x0F, 0x2E, 0xC0);                                  // ucomis* xmm0, xmm0
            var nan = asm.Label();
            var after = asm.Label();
            var before = pending;
            asm.Jump(X86Condition.Parity, nan);
            Result(wide);
            asm.Bind(after);
            stubs.Add(() =>
            {
                asm.Bind(nan);
                Call(index, before, 0x00, ((long)(index + 1) << 32) | (uint)index);
                asm.Raw(0x48, 0x83, 0xF8, 0x01);                        // cmp rax, 1
                asm.Jump(X86Condition.NotEqual, elsewhere);

                // What the call charged is still in the total written after this point.
                asm.Raw(0x49, 0xC7, 0xC5);                              // mov r13, imm32
                asm.Imm32(-(before + cost));

                // And the register the straight path takes to hold the answer has to hold it here too.
                if (wide)
                {
                    asm.Slot(0, args, 0xF2, 0x0F, 0x10);                // movsd xmm0, [slot]
                }
                else
                {
                    asm.Slot(0, args, 0x48, 0x8B);                      // mov rax, [slot]
                }

                asm.Jump(after);
            });
        }
    }
}
