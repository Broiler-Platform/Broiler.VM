// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   63
// Annotated:        63/63
// Exempt:           24
// Human-reviewed:   0/63
// IP risk:          Low
// Security risk:    Critical
// Criteria:         42/42
// Resource impact:  3/10 max
// Unverified:       63
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>The emitted bytes of a program, and where in them execution may enter.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=4C7D78
// Broiler-Human:        PENDING
internal sealed class X86Code(byte[] room, int length, int[] units, int[][] entries, int[][] steps, int[] fronts, int[] stubs)
{
    /// <summary>Per unit written over cells, where a call from emitted code enters, or minus one.</summary>
    internal int[] Fronts { get; } = fronts;

    /// <summary>The offsets of the code that is no unit's, by <see cref="UbcCellStub"/>.</summary>
    internal int[] Stubs { get; } = stubs;

    /// <summary>Per unit written over cells, the offset execution may arrive at a step, or minus one.</summary>
    internal int[][] Steps { get; } = steps;

    // One reference, so that whoever reads it while it is let go of has all of the bytes or none.
    private byte[]? room = room;

    /// <summary>The bytes, or none once they were let go of. Offset zero is the routine managed code enters through.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1374D2
    // Broiler-Human:        PENDING
    internal ReadOnlySpan<byte> Bytes => room is { } written ? written.AsSpan(0, length) : default;

    /// <summary>Lets go of the bytes, once they lie where they run.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=F9DDDD
    // Broiler-Human:        PENDING
    internal void Drop() => room = null;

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

/// <summary>Where in the context emitted code finds what: the offsets of <see cref="UbcX86Context"/>'s fields.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=353290
// Broiler-Falsified-If: an offset is another field's
// Broiler-Human:        PENDING
internal static class X86Layout
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E0C906
    // Broiler-Human:        PENDING
    internal const int Settle = 0, Words = Broiler.VM.Ubc.UbcCellContext.Cells * 8, Call = 16, Return = 24, Trap = 32, Routine = 40, Top = 48;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4A14F5
    // Broiler-Human:        PENDING
    internal const int FrameLimit = 56, WordsStart = 64, WordLimit = 72, Code = 80, FrameFuel = 88, Regions = Broiler.VM.Ubc.UbcCellContext.Shared * 8;

    /// <summary>How many regions the context holds, by index: each an address and a count of elements.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B1FAE8
    // Broiler-Human:        PENDING
    internal const int RegionCount = 4;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E6BD98
    // Broiler-Human:        PENDING
    internal const int RegionBytes = 16;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AC7D51
    // Broiler-Human:        PENDING
    internal const int Bytes = Regions + (RegionCount * RegionBytes);
}

/// <summary>Writes one program as x86-64 machine code.</summary>
/// <remarks>
/// <para>
/// <b>Emitted code owns the word plane and nothing else.</b> A constant, a local, a stack shuffle, a jump, a
/// primitive over words, and a call or return between units that hold nothing but words are written inline over
/// the frames and their slots in memory, and so is a family's row that states its work
/// (<see cref="UbcInline"/>). A family's routine is one call of it. What is left - whatever moves a value slot, and
/// a row that states nothing - is a call into the loop, which executes a span of instructions as the bytecode form does.
/// </para>
/// <para>
/// <b>Registers.</b> <c>rbx</c> is the frame's first word, <c>r12</c> the context, <c>r13</c> the fuel run up and
/// not yet charged, <c>r14</c> the frame's record and <c>r15</c> the first byte of region zero; all survive a call
/// under both conventions. The other volatile registers are scratch, and a slot is remembered in <c>rax</c> or
/// <c>xmm0</c> only until the next label or call.
/// </para>
/// <para>
/// <b>Calls.</b> A unit another calls begins with a prologue, which pushes the frame when the depth is paid for, the
/// words have room and the fuel run up is under the threshold, and otherwise leaves the whole call to the machine.
/// The machine's stack does not grow: a call and a return are jumps, and where a caller goes on is in the frame.
/// </para>
/// <para>
/// <b>Fuel.</b> Each instruction's cost is counted when it is written and added to <c>r13</c> in one step
/// before the next label or jump, and every call hands the total over to be charged before the loop does
/// anything. What is written here changes words, a region's bytes and frames, and a run whose charge is refused
/// leaves its instance unusable, so nobody can read an effect the charge came too late for: the verdict at any
/// ceiling is the bytecode form's. Every jump, call and return tests the total, which bounds what can stand uncharged.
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

    /// <summary>The words a frame's entry or return moves one by one; more are moved by a loop.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=870B3E
    // Broiler-Human:        PENDING
    private const int Unrolled = 8;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5D08CC
    // Broiler-Human:        PENDING
    private readonly X86Assembler asm;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=79E32F
    // Broiler-Human:        PENDING
    private readonly bool windows;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6AB63E
    // Broiler-Human:        PENDING
    private readonly int leave;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2BDC2C
    // Broiler-Human:        PENDING
    private readonly int elsewhere;

    // Per unit, where a call enters it; and whether anything does.
    private int[] prologues = [];

    private int unitTable = -1;

    // Per type, the first type with its parameters and results.
    private int[] classes = [];

    private bool canonical;

    private bool regions;

    private UbcVerifiedProgram program = null!;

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

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=EE9134
    // Broiler-Falsified-If: the registers it is told to use are not those of the convention its form is named for
    // Broiler-Human:        PENDING
    private X86UnitEmitter(bool windows, X86Marks? marks)
    {
        this.windows = windows;
        asm = new X86Assembler { Marks = marks };
        leave = asm.Label();
        elsewhere = asm.Label();

        // enter(context, address): six saved registers and forty bytes, which align the stack and give the Windows convention its shadow space. rbp is the address of the one
        // saved first, as in a compiled function, and nothing changes it: whoever walks the stack finds the caller by it from anywhere in the code. What it is on Windows
        // stands in Described.
        asm.Raw(0x55, 0x53, 0x41, 0x54, 0x41, 0x55, 0x41, 0x56, 0x41, 0x57); // push rbp, rbx, r12, r13, r14, r15
        asm.Raw(0x48, 0x83, 0xEC, 0x28);                                // sub rsp, 40
        asm.Raw(0x48, 0x8D, 0x6C, 0x24, 0x50);                          // lea rbp, [rsp+80]
        asm.Raw(windows ? [0x49, 0x89, 0xCC] : [0x49, 0x89, 0xFC]);     // mov r12, rcx | rdi
        asm.Raw(windows ? [0x48, 0x89, 0xD0] : [0x48, 0x89, 0xF0]);     // mov rax, rdx | rsi
        asm.Raw(0x45, 0x31, 0xED);                                      // xor r13d, r13d

        // Goes on at the address in rax, or leaves at zero.
        asm.Bind(elsewhere);
        asm.Raw(0x48, 0x85, 0xC0);                                      // test rax, rax
        asm.Jump(X86Condition.Equal, leave);
        asm.Context(3, X86Layout.Words, 0x49, 0x8B);                    // mov rbx, [r12+Words]
        asm.Context(6, X86Layout.Top, 0x4D, 0x8B);                      // mov r14, [r12+Top]
        asm.Context(7, X86Layout.Regions, 0x4D, 0x8B);                  // mov r15, [r12+Regions]
        asm.Raw(0xFF, 0xE0);                                            // jmp rax

        asm.Bind(leave);
        asm.Raw(0x48, 0x83, 0xC4, 0x28);                                // add rsp, 40
        asm.Raw(0x41, 0x5F, 0x41, 0x5E, 0x41, 0x5D, 0x41, 0x5C, 0x5B, 0x5D, 0xC3); // pop r15, r14, r13, r12, rbx, rbp; ret
    }

    /// <summary>How many bytes <see cref="Described"/> writes, with what aligns them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=80934E
    // Broiler-Human:        PENDING
    private const ulong DescribedBytes = 36;

    /// <summary>
    /// Writes what the Windows unwinder has to know of the code, which is one function to it: how the entering routine begins, and behind that, as the last twelve bytes, the entry of a function table
    /// that says where the code begins and ends.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=0D7D30
    // Broiler-Falsified-If: a frame of the code is unwound to anywhere but its caller
    // Broiler-Human:        PENDING
    private void Described()
    {
        asm.Align(4);
        var information = asm.Position;
        asm.Raw(0x01, 19, 8, 0x55);                                     // version 1, the length of the prologue, eight codes, rbp and five times sixteen bytes
        asm.Raw(19, 0x03);                                              // rbp is set
        asm.Raw(14, 0x42);                                              // forty bytes are taken
        asm.Raw(10, 0xF0, 8, 0xE0, 6, 0xD0, 4, 0xC0, 2, 0x30, 1, 0x50); // r15, r14, r13, r12, rbx and rbp are pushed
        asm.Imm32(0);
        asm.Imm32(information);
        asm.Imm32(information);
    }

    /// <summary>Writes every unit of <paramref name="program"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=05C61F
    // Broiler-Falsified-If: two calls over one program answer different bytes
    // Broiler-Human:        PENDING
    internal static X86Code? Emit(UbcVerifiedProgram program, bool windows, int alignment, ulong bound = 0, Predicate<ulong>? pays = null, X86Marks? marks = null)
    {
        var emitter = new X86UnitEmitter(windows, marks);

        if (bound != 0 && !emitter.asm.Room(checked((int)bound), pays))
        {
            return null;
        }

        var units = new int[program.Units.Length];
        var entries = new int[units.Length][];
        var steps = new int[units.Length][];
        var fronts = new int[units.Length];
        emitter.Begin(program);
        var source = program.FamilyState as IUbcCellSource;
        var cells = source is null ? null : new X86CellEmitter(emitter.asm, source, windows, emitter.leave);

        for (var unit = 0; unit < units.Length; unit++)
        {
            var mark = emitter.asm.Mark;
            emitter.asm.Align(alignment);
            units[unit] = emitter.asm.Position;
            var written = source?.Unit(unit);

            if (written is null || written.Beside)
            {
                entries[unit] = emitter.Unit(program, program.Units[unit], Written(program.Units[unit], written));
            }

            if (written is not null)
            {
                steps[unit] = cells!.Write(written);
                fronts[unit] = written.Front is { } front ? cells.Write(front) : -1;
            }

            // No unit's code jumps into the middle of another's.
            emitter.asm.Release(mark);
        }

        cells?.Common();
        emitter.End();

        if (windows)
        {
            emitter.Described();
        }

        if (emitter.asm.Refused)
        {
            return null;
        }

        return new X86Code(emitter.asm.Finish(), emitter.asm.Position, units, entries, steps, fronts, cells?.StubAt ?? []);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=4DF65D
    // Broiler-Human:        PENDING
    private void Begin(UbcVerifiedProgram whole)
    {
        program = whole;
        canonical = whole.Table.CanonicaliseNaN;
        regions = whole.Table.Regions.Length != 0;
        classes = Classes(whole.Artifact.Types);
        var called = Called(whole, out var indirectly);
        prologues = new int[whole.Units.Length];

        for (var unit = 0; unit < prologues.Length; unit++)
        {
            prologues[unit] = called[unit] ? asm.Label() : -1;
        }

        unitTable = indirectly ? asm.Label() : -1;
    }

    /// <summary>Writes the table a call through a table reads: per unit its prologue, from the table, and its type's class.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=B1E4BD
    // Broiler-Falsified-If: a row names another unit's prologue or class
    // Broiler-Human:        PENDING
    private void End()
    {
        if (unitTable < 0)
        {
            return;
        }

        asm.Align(8);
        asm.Bind(unitTable);
        asm.Table();

        for (var unit = 0; unit < prologues.Length; unit++)
        {
            asm.Distance(prologues[unit], unitTable);
            asm.Imm32(classes[(int)program.Units[unit].Unit.TypeIndex]);
        }

        asm.Code();
    }

    /// <summary>Which units a call enters: those a call names, and every one where a row calls through a table.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=3C9E4F
    // Broiler-Human:        PENDING
    private static bool[] Called(UbcVerifiedProgram program, out bool indirectly)
    {
        var called = new bool[program.Units.Length];
        indirectly = false;

        foreach (var unit in program.Units)
        {
            foreach (ref readonly var ins in unit.Instructions.AsSpan())
            {
                if (ins.Row is null && (UbcOpcode)ins.Opcode == UbcOpcode.Call)
                {
                    called[ins.Index] = true;
                }

                indirectly |= ins.Row?.Inline is { Kind: UbcInlineKind.TableCall };
            }
        }

        if (indirectly)
        {
            Array.Fill(called, true);
        }

        return called;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=8FE33B
    // Broiler-Human:        PENDING
    private static int[] Classes(ImmutableArray<UbcSignature> types)
    {
        var classes = new int[types.Length];

        // By their text and not by comparing each with each: how many there are is the artifact's to say.
        var seen = new Dictionary<string, int>(StringComparer.Ordinal);
        var name = new System.Text.StringBuilder();

        for (var type = 0; type < classes.Length; type++)
        {
            name.Clear();

            foreach (var slot in types[type].Parameters)
            {
                name.Append((char)('a' + (int)slot));
            }

            name.Append('>');

            foreach (var slot in types[type].Results)
            {
                name.Append((char)('a' + (int)slot));
            }

            var key = name.ToString();
            classes[type] = seen.TryGetValue(key, out var first) ? first : seen[key] = type;
        }

        return classes;
    }

    /// <summary>Whether a frame of <paramref name="unit"/> holds nothing but words.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7F411C
    // Broiler-Falsified-If: a unit with a value slot is one
    // Broiler-Human:        PENDING
    private static bool OnlyWords(UbcUnitCode unit) => unit.ValueLocals == 0 && unit.Unit.MaxValueHeight == 0;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=E12E49
    // Broiler-Falsified-If: an instruction control can reach has no code, or code reads a word above the height the walk proved
    // Broiler-Human:        PENDING
    private int[] Unit(UbcVerifiedProgram program, UbcUnitCode unit, int written)
    {
        code = unit;
        var instructions = unit.Instructions;
        var targeted = Targets(program, unit);
        labels = new int[instructions.Length];
        var entries = new int[instructions.Length];
        Forget();
        pending = untested = 0;
        Prologue(unit);

        Array.Fill(entries, -1);
        var named = asm.Labels(labels.Length);

        for (var index = 0; index < labels.Length; index++)
        {
            labels[index] = named + index;
        }

        for (var index = 0; index < written; index++)
        {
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

        if (written < instructions.Length)
        {
            HandOver(written);
        }

        for (var stub = 0; stub < stubs.Count; stub++)
        {
            stubs[stub]();
        }

        stubs.Clear();
        return entries;
    }

    /// <summary>How many of a unit's instructions are written here: all, or those before the one that hands over to its cells.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C09C53
    // Broiler-Falsified-If: an instruction before the one that hands over is not written, or one after it is
    // Broiler-Human:        PENDING
    private static int Written(UbcUnitCode unit, UbcCellUnit? cells)
    {
        if (cells is null)
        {
            return unit.Instructions.Length;
        }

        var index = 0;

        while (index < unit.Instructions.Length && unit.Instructions.ItemRef(index).Pc < cells.HandsOver)
        {
            index++;
        }

        return index;
    }

    /// <summary>The first instruction of <paramref name="program"/> this form has neither a sequence nor a routine for, by its name, or null.</summary>
    /// <remarks>
    /// THERE IS NOTHING ELSE TO RUN ONE. A program that has one is refused by name when it is compiled and when it is verified, and
    /// emitted code has no way to ask that an instruction be read and executed for it.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=7F801D
    // Broiler-Falsified-If: a program is written of which some instruction has no code and is no routine
    // Broiler-Human:        PENDING
    internal static string? Unwritable(UbcVerifiedProgram program)
    {
        var source = program.FamilyState as IUbcCellSource;

        foreach (var unit in program.Units)
        {
            var cells = source?.Unit(unit.Index);

            if (cells is { Beside: false })
            {
                continue;
            }

            for (var index = 0; index < Written(unit, cells); index++)
            {
                ref readonly var ins = ref unit.Instructions.ItemRef(index);

                if (!Inline(program, unit, in ins))
                {
                    return $"no native form for `{ins.Row?.Mnemonic ?? ((UbcOpcode)ins.Opcode).ToString()}`, instruction {index} of unit {unit.Index}";
                }
            }
        }

        return null;
    }

    /// <summary>Whether an instruction is written here, or is the loop's.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C08BC6
    // Broiler-Falsified-If: an instruction that moves a value slot is written here
    // Broiler-Human:        PENDING
    private static bool Inline(UbcVerifiedProgram program, UbcUnitCode unit, in UbcInstruction ins)
    {
        if (ins.Row is { } row)
        {
            return row.Kind == UbcInstructionKind.Primitive
                ? row.Primitive is { } primitive && Writes(program, row, primitive)
                : row.Inline is { } inline && (inline.Kind == UbcInlineKind.Routine || (inline.Region < X86Layout.RegionCount &&
                    (inline.Kind == UbcInlineKind.TableCall || ins.Operand < int.MaxValue / 8)));
        }

        // A frame with values is pushed and popped by the machine, which moves them. Nothing else here moves one.
        return (UbcOpcode)ins.Opcode is UbcOpcode.Return or UbcOpcode.Call ||
            (ins.ValuePops == 0 && ins.ValuePushes == 0 && ins.Plane != UbcPlane.Value);
    }

    /// <summary>A length no emission of <paramref name="program"/> passes, found without writing it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=951D71
    // Broiler-Falsified-If: an emission is longer than it
    // Broiler-Human:        PENDING
    internal static ulong Bound(UbcVerifiedProgram program)
    {
        // The entering routine and a unit's alignment; one call into the loop, or one test of the fuel, with what
        // surrounds it; and one slot moved, for the instructions that move as many as they are told.
        const ulong Routine = 128, Site = 72, Moved = 24;
        var bound = Routine + DescribedBytes + 16;
        var called = Called(program, out var indirectly);

        var source = program.FamilyState as IUbcCellSource;
        var uses = 0UL;
        var calls = new bool[source?.Routines ?? 0];

        if (source is not null)
        {
            bound += X86CellEmitter.OnceBytes;
            calls[source.SettleRoutine] = true;
        }

        foreach (var unit in program.Units)
        {
            if (source?.Unit(unit.Index) is { } written)
            {
                bound += 16 + X86CellEmitter.Bound(written);
                uses |= X86CellEmitter.Uses(written);
                X86CellEmitter.Calls(written, calls);

                if (!written.Beside)
                {
                    continue;
                }
            }

            var length = Written(unit, source?.Unit(unit.Index));
            var cost = 0UL;
            bound += 16 + (length < unit.Instructions.Length ? Site : 0);

            if (called[unit.Index])
            {
                bound += 200 + (14UL * (ulong)Math.Min(unit.ParameterWords, Unrolled)) + (7UL * (ulong)Math.Min(unit.WordLocals - unit.ParameterWords, Unrolled));
            }

            for (var index = 0; index < length; index++)
            {
                ref readonly var ins = ref unit.Instructions.ItemRef(index);
                bound += Longest(program, in ins) + (Moved * (ulong)Math.Min(ins.WordPushes, ins.Row is null ? int.MaxValue : 1));
                cost += ins.Row?.Cost ?? 1UL;
            }

            // A run with no jump in it is tested each time it has cost the threshold.
            bound += Site * ((cost / DebtThreshold) + 1);
        }

        return bound + (indirectly ? 8 + (8UL * (ulong)program.Units.Length) : 0) + X86CellEmitter.Common(uses, calls);
    }

    /// <summary>The longest sequence an inline instruction is written as, its stubs with it, but for the slots it moves.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A26542
    // Broiler-Human:        PENDING
    private static ulong Longest(UbcVerifiedProgram program, in UbcInstruction ins)
    {
        if (ins.Row is { } row)
        {
            if (row.Primitive is { } primitive)
            {
                return LongestPrimitive(primitive);
            }

            return row.Inline!.Kind switch
            {
                UbcInlineKind.TableCall => 240UL,
                UbcInlineKind.Routine => Stub,
                _ => 48UL + Stub,
            };
        }

        // Lengths of code, not rows of the common table: what an instruction moves is the walk's to say.
        const ulong Plain = 40, Leaving = 96, Table = 120, Returning = 200;
        var opcode = (UbcOpcode)ins.Opcode;
        var length = ins.Target >= 0 || opcode is UbcOpcode.Trap or UbcOpcode.Call ? Leaving : Plain;

        if (opcode == UbcOpcode.JumpTable)
        {
            length = Table + ((ulong)program.JumpTableTargets[ins.Index].Length * sizeof(int));
        }
        else if (opcode == UbcOpcode.Return)
        {
            length = Returning + (14UL * (ulong)Math.Min(ins.WordPops, Unrolled));
        }

        return length;
    }

    // One call out of emitted code that stands beside its instruction, with the jumps to it and back.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=067657
    // Broiler-Human:        PENDING
    private const ulong Stub = 56;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1E118E
    // Broiler-Human:        PENDING
    private static ulong LongestPrimitive(UbcPrimitive primitive)
    {
        var code = UbcPrimitives.IsRegionAccess(primitive) ? 64UL : primitive switch
        {
            UbcPrimitive.I32Popcnt => 80UL,
            UbcPrimitive.I64Popcnt => 120UL,
            >= UbcPrimitive.I32TruncF32S and <= UbcPrimitive.I64TruncF64U => 128UL,
            UbcPrimitive.F32Ceil or UbcPrimitive.F32Floor or UbcPrimitive.F32Trunc or UbcPrimitive.F32Nearest or
            UbcPrimitive.F64Ceil or UbcPrimitive.F64Floor or UbcPrimitive.F64Trunc or UbcPrimitive.F64Nearest => 144UL,
            UbcPrimitive.F32Min or UbcPrimitive.F32Max or UbcPrimitive.F64Min or UbcPrimitive.F64Max or
            UbcPrimitive.F32ConvertI64U or UbcPrimitive.F64ConvertI64U or
            UbcPrimitive.F32Copysign or UbcPrimitive.F64Copysign => 72UL,
            _ => 48UL,
        };

        // What a NaN answer is made to be, and what each trap leaves by.
        return code + (UbcPrimitives.Canonicalises(primitive) ? 96UL : 0) +
            (Stub * (ulong)System.Numerics.BitOperations.PopCount((uint)UbcPrimitives.TrapsOf(primitive)));
    }

    /// <summary>The instruction at which a unit that begins here goes on in its cells: one routine, which does not come back.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=7E198D
    // Broiler-Falsified-If: the routine runs with fuel run up that it is not told of
    // Broiler-Human:        PENDING
    private void HandOver(int index)
    {
        Flush();
        Forget();
        asm.Bind(labels[index]);
        Cost(1);
        Call(index, pending, X86Layout.Routine);
        pending = untested = 0;
        asm.Jump(leave);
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=B3A03C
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

                if (Primitive(index, in ins, row, primitive, top - ins.WordPops, checked((int)row.Cost)))
                {
                    return 0;
                }
            }

            if (row.Inline is { } inline)
            {
                Stated(index, in ins, row, inline, top);
                return 0;
            }

            throw new InvalidOperationException("a family instruction outside every span has no inline form");
        }

        switch ((UbcOpcode)ins.Opcode)
        {
            case UbcOpcode.Nop:
            case UbcOpcode.Drop:
                Cost(1);
                return 0;

            case UbcOpcode.Trap:
                {
                    var shape = UbcOpcodes.Row(UbcOpcode.Trap).Shape;
                    asm.Jump(Trapping(index, 1, (byte)UbcOperandShapes.First(shape, ins.Operand), (ushort)UbcOperandShapes.Second(shape, ins.Operand)));
                    Cost(1);
                    return 0;
                }

            case UbcOpcode.Return:
                Cost(1);

                if (OnlyWords(code))
                {
                    Return(index, top, ins.WordPops);
                }
                else
                {
                    Call(index, pending, X86Layout.Return);
                    pending = untested = 0;
                    Forget();
                    asm.Jump(elsewhere);
                }

                return 0;

            case UbcOpcode.Call:
                Cost(1);
                Flush();
                Entering(index, top, top - program.Units[ins.Index].ParameterWords);
                asm.Jump(prologues[ins.Index]);
                Entered();
                return 0;

            case UbcOpcode.JumpTable:
                Cost(1);
                Test(index);
                Table(program.JumpTableTargets[ins.Index], top - 1);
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

    // ---- frames ------------------------------------------------------------------------------------

    // Between units: rax is the callee's first word, rdx the first of its arguments and so of its results, and ecx where
    // the caller goes on.
    private int continuation;

    /// <summary>Leaves the call's instruction in the caller's frame, and in registers what a prologue is handed.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=C3766E
    // Broiler-Falsified-If: the callee's frame begins below the caller's top, or its arguments are not the top slots
    // Broiler-Human:        PENDING
    private void Entering(int index, int top, int arguments)
    {
        Forget();
        continuation = asm.Label();
        asm.Raw(0x41, 0xC7, 0x46, 0x08);                                // mov dword [r14+Index], imm32
        asm.Imm32(index);
        asm.Slot(0, top, 0x48, 0x8D);                                   // lea rax, [top]
        asm.Slot(2, arguments, 0x48, 0x8D);                             // lea rdx, [arguments]
        asm.Raw(0xB9);                                                  // mov ecx, imm32
        asm.Offset(continuation);

        // A prologue gives its frame the caller's value base, which is right for a caller with no values. For one that has some the
        // machine pushes the frame, above them: with no room for a frame every prologue asks it to, and it says the room anew.
        if (!OnlyWords(code))
        {
            asm.Context(0, X86Layout.FrameLimit, 0x49, 0xC7);           // mov qword [r12+FrameLimit], 0
            asm.Imm32(0);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=54AA87
    // Broiler-Human:        PENDING
    private void Entered()
    {
        asm.Bind(continuation);
        pending = untested = 0;
        Forget();
    }

    /// <summary>Writes what a call enters <paramref name="unit"/> through; its first instruction follows.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=734414
    // Broiler-Falsified-If: a frame is pushed whose depth is not paid for or whose words pass the plane's end
    // Broiler-Human:        PENDING
    private void Prologue(UbcUnitCode unit)
    {
        if (prologues[unit.Index] < 0)
        {
            return;
        }

        asm.Bind(prologues[unit.Index]);
        var slow = asm.Label();

        // The machine pushes the frame: it settles, asks for the depth and the room, and finds the unit's first instruction.
        void Slow()
        {
            asm.Bind(slow);
            asm.Raw(windows ? [0x41, 0x89, 0xC8, 0xB9] : [0x89, 0xCA, 0xBF]); // mov r8d | edx, ecx; mov ecx | edi, imm32
            asm.Imm32(unit.Index);
            asm.Raw(windows ? [0x4C, 0x89, 0xEA] : [0x4C, 0x89, 0xEE]); // mov rdx | rsi, r13
            Leave(X86Layout.Call);
            asm.Jump(elsewhere);
        }

        if (!OnlyWords(unit))
        {
            Slow();
            return;
        }

        stubs.Add(Slow);
        asm.Raw(0x4D, 0x8D, 0x46, UbcFrameRecord.Bytes);                // lea r8, [r14+32]
        asm.Context(0, X86Layout.FrameLimit, 0x4D, 0x3B);               // cmp r8, [r12+FrameLimit]
        asm.Jump(X86Condition.AboveOrEqual, slow);
        asm.Memory(1, 0, checked((unit.WordLocals + (int)unit.Unit.MaxWordHeight + 1) * 8), 0x4C, 0x8D); // lea r9, [rax+extent]
        asm.Context(1, X86Layout.WordLimit, 0x4D, 0x3B);                // cmp r9, [r12+WordLimit]
        asm.Jump(X86Condition.Above, slow);
        asm.Raw(0x49, 0x81, 0xFD);                                      // cmp r13, imm32
        asm.Imm32(DebtThreshold);
        asm.Jump(X86Condition.GreaterOrEqual, slow);

        if (unit.FrameFuel != 0)
        {
            var fuel = checked((int)unit.FrameFuel);
            asm.Raw(0x49, 0x81, 0xC5);                                  // add r13, imm32
            asm.Imm32(fuel);
            asm.Context(0, X86Layout.FrameFuel, 0x49, 0x81);            // add qword [r12+FrameFuel], imm32
            asm.Imm32(fuel);
        }

        asm.Raw(0x41, 0x89, 0x48, 0x1C);                                // mov [r8+Continuation], ecx
        asm.Raw(0x41, 0x8B, 0x0E, 0x41, 0x89, 0x08);                    // mov ecx, [r14+Program]; mov [r8+Program], ecx
        asm.Raw(0x41, 0xC7, 0x40, 0x04);                                // mov dword [r8+Unit], imm32
        asm.Imm32(unit.Index);
        asm.Raw(0x41, 0xC7, 0x40, 0x08, 0x00, 0x00, 0x00, 0x00);        // mov dword [r8+Index], 0
        asm.Raw(0x49, 0x89, 0xC1);                                      // mov r9, rax
        asm.Context(1, X86Layout.WordsStart, 0x4D, 0x2B);               // sub r9, [r12+WordsStart]
        asm.Raw(0x49, 0xC1, 0xE9, 0x03, 0x45, 0x89, 0x48, 0x0C);        // shr r9, 3; mov [r8+WordBase], r9d
        asm.Raw(0x49, 0x89, 0xD1);                                      // mov r9, rdx
        asm.Context(1, X86Layout.WordsStart, 0x4D, 0x2B);               // sub r9, [r12+WordsStart]
        asm.Raw(0x49, 0xC1, 0xE9, 0x03, 0x45, 0x89, 0x48, 0x14);        // shr r9, 3; mov [r8+ReturnWords], r9d
        asm.Raw(0x41, 0x8B, 0x4E, 0x10);                                // mov ecx, [r14+ValueBase]
        asm.Raw(0x41, 0x89, 0x48, 0x10, 0x41, 0x89, 0x48, 0x18);        // mov [r8+ValueBase], ecx; mov [r8+ReturnValues], ecx
        var parameters = unit.ParameterWords;
        var others = unit.WordLocals - parameters;

        if (parameters <= Unrolled)
        {
            for (var word = 0; word < parameters; word++)
            {
                asm.Memory(2, 2, word * 8, 0x4C, 0x8B);                 // mov r10, [rdx+word]
                asm.Memory(2, 0, word * 8, 0x4C, 0x89);                 // mov [rax+word], r10
            }
        }
        else
        {
            var copy = asm.Label();
            asm.Raw(0x31, 0xC9);                                        // xor ecx, ecx
            asm.Bind(copy);
            asm.Raw(0x4C, 0x8B, 0x14, 0xCA, 0x4C, 0x89, 0x14, 0xC8);    // mov r10, [rdx+rcx*8]; mov [rax+rcx*8], r10
            Next(parameters, copy);
        }

        if (others != 0)
        {
            asm.Raw(0x45, 0x31, 0xD2);                                  // xor r10d, r10d

            if (others <= Unrolled)
            {
                for (var word = parameters; word < unit.WordLocals; word++)
                {
                    asm.Memory(2, 0, word * 8, 0x4C, 0x89);             // mov [rax+word], r10
                }
            }
            else
            {
                var clear = asm.Label();
                asm.Raw(0xB9);                                          // mov ecx, imm32
                asm.Imm32(parameters);
                asm.Bind(clear);
                asm.Raw(0x4C, 0x89, 0x14, 0xC8);                        // mov [rax+rcx*8], r10
                Next(unit.WordLocals, clear);
            }
        }

        asm.Raw(0x48, 0x89, 0xC3, 0x4D, 0x89, 0xC6);                    // mov rbx, rax; mov r14, r8
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8824AB
    // Broiler-Human:        PENDING
    private void Next(int count, int label)
    {
        asm.Raw(0xFF, 0xC1, 0x81, 0xF9);                                // inc ecx; cmp ecx, imm32
        asm.Imm32(count);
        asm.Jump(X86Condition.Below, label);
    }

    /// <summary>Returns <paramref name="results"/> words from under <paramref name="top"/> to the caller, whose frame says where they go and where it goes on.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=BE349C
    // Broiler-Falsified-If: a frame the machine pushed is popped here, or a result lands above where the call's inputs began
    // Broiler-Human:        PENDING
    private void Return(int index, int top, int results)
    {
        Test(index);
        var slow = asm.Label();
        asm.Raw(0x41, 0x8B, 0x4E, 0x1C, 0x85, 0xC9);                    // mov ecx, [r14+Continuation]; test ecx, ecx
        asm.Jump(X86Condition.Equal, slow);
        asm.Context(0, X86Layout.WordsStart, 0x4D, 0x8B);               // mov r8, [r12+WordsStart]

        if (results != 0)
        {
            asm.Raw(0x41, 0x8B, 0x56, 0x14, 0x49, 0x8D, 0x14, 0xD0);    // mov edx, [r14+ReturnWords]; lea rdx, [r8+rdx*8]

            // Downwards, so the lowest first.
            if (results <= Unrolled)
            {
                for (var word = 0; word < results; word++)
                {
                    asm.Slot(0, top - results + word, 0x48, 0x8B);      // mov rax, [slot]
                    asm.Memory(0, 2, word * 8, 0x48, 0x89);             // mov [rdx+word], rax
                }
            }
            else
            {
                var copy = asm.Label();
                asm.Slot(1, top - results, 0x4C, 0x8D);                 // lea r9, [slot]
                asm.Raw(0x45, 0x31, 0xD2);                              // xor r10d, r10d
                asm.Bind(copy);
                asm.Raw(0x4B, 0x8B, 0x04, 0xD1, 0x4A, 0x89, 0x04, 0xD2); // mov rax, [r9+r10*8]; mov [rdx+r10*8], rax
                asm.Raw(0x41, 0xFF, 0xC2, 0x41, 0x81, 0xFA);            // inc r10d; cmp r10d, imm32
                asm.Imm32(results);
                asm.Jump(X86Condition.Below, copy);
            }
        }

        asm.Raw(0x49, 0x83, 0xEE, UbcFrameRecord.Bytes);                // sub r14, 32
        asm.Raw(0x41, 0x8B, 0x46, 0x0C, 0x49, 0x8D, 0x1C, 0xC0);        // mov eax, [r14+WordBase]; lea rbx, [r8+rax*8]
        asm.Context(1, X86Layout.Code, 0x49, 0x03);                     // add rcx, [r12+Code]
        asm.Raw(0xFF, 0xE1);                                            // jmp rcx
        stubs.Add(() =>
        {
            asm.Bind(slow);
            Call(index, 0, X86Layout.Return);
            asm.Jump(elsewhere);
        });
    }

    /// <summary>Jumps by the word in <paramref name="slot"/> through a table of distances beside the code.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=326867
    // Broiler-Falsified-If: a selector past the last target reads past the table
    // Broiler-Human:        PENDING
    private void Table(ImmutableArray<int> targets, int slot)
    {
        var table = asm.Label();
        asm.Slot(0, slot, 0x8B);                                        // mov eax, [slot]
        asm.Raw(0xB9);                                                  // mov ecx, imm32
        asm.Imm32(targets.Length - 1);
        asm.Raw(0x39, 0xC8, 0x0F, 0x47, 0xC1);                          // cmp eax, ecx; cmova eax, ecx
        asm.Raw(0x48, 0x8D, 0x0D);                                      // lea rcx, [rip+table]
        asm.Relative(table);
        asm.Raw(0x48, 0x63, 0x04, 0x81, 0x48, 0x01, 0xC8, 0xFF, 0xE0);  // movsxd rax, [rcx+rax*4]; add rax, rcx; jmp rax
        asm.Bind(table);
        asm.Table();

        foreach (var target in targets)
        {
            asm.Distance(labels[target], table);
        }

        asm.Code();
    }

    // ---- what a family's row states ----------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=43F82C
    // Broiler-Falsified-If: an element past the region's end is read or written, or a unit is entered whose type is not the operand's
    // Broiler-Human:        PENDING
    private void Stated(int index, in UbcInstruction ins, UbcInstructionRow row, UbcInline inline, int top)
    {
        var cost = checked((int)row.Cost);
        var region = X86Layout.Regions + (inline.Region * X86Layout.RegionBytes);

        if (inline.Kind == UbcInlineKind.Routine)
        {
            Cost(cost);
            Call(index, pending, X86Layout.Routine);
            pending = untested = 0;
            Forget();

            if (row.IsTerminal)
            {
                asm.Jump(leave);
                return;
            }

            asm.Raw(0x48, 0x85, 0xC0);                                  // test rax, rax
            asm.Jump(X86Condition.Equal, leave);
            Regions();
            return;
        }

        Forget();

        // An element that is not there is the family's defect, which its routine for a row that has none is as well.
        var defect = asm.Label();
        var before = pending;
        stubs.Add(() =>
        {
            asm.Bind(defect);
            Call(index, before + cost, X86Layout.Routine);
            asm.Jump(leave);
        });

        if (inline.Kind != UbcInlineKind.TableCall)
        {
            var element = (int)ins.Operand;
            asm.Context(7, region + 8, 0x49, 0x81);                     // cmp qword [length], imm32
            asm.Imm32(element);
            asm.Jump(X86Condition.BelowOrEqual, defect);
            asm.Context(1, region, 0x49, 0x8B);                         // mov rcx, [region]

            if (inline.Kind == UbcInlineKind.WordRead)
            {
                asm.Memory(0, 1, element * 8, 0x48, 0x8B);              // mov rax, [rcx+element]
                Store(top);
            }
            else
            {
                asm.Slot(0, top - 1, row.Effect.Pops[0] is UbcSlotType.I32 or UbcSlotType.F32 ? [0x8B] : [0x48, 0x8B]); // mov eax | rax, [slot]
                asm.Memory(0, 1, element * 8, 0x48, 0x89);              // mov [rcx+element], rax
            }

            Cost(cost);
            return;
        }

        var slot = program.FamilySlot;
        asm.Slot(0, top - 1, 0x8B);                                     // mov eax, [index]
        asm.Context(0, region + 8, 0x49, 0x3B);                         // cmp rax, [length]
        asm.Jump(X86Condition.AboveOrEqual, Trapping(index, cost, slot, inline.OutOfBounds));
        asm.Context(1, region, 0x49, 0x8B);                             // mov rcx, [region]
        asm.Raw(0x8B, 0x04, 0x81, 0x83, 0xF8, 0xFF);                    // mov eax, [rcx+rax*4]; cmp eax, -1
        asm.Jump(X86Condition.Equal, Trapping(index, cost, slot, inline.Empty));
        asm.Raw(0x3D);                                                  // cmp eax, imm32
        asm.Imm32(program.Units.Length);
        asm.Jump(X86Condition.AboveOrEqual, defect);
        asm.Raw(0x48, 0x8D, 0x0D);                                      // lea rcx, [rip+units]
        asm.Relative(unitTable);
        asm.Raw(0x81, 0x7C, 0xC1, 0x04);                                // cmp dword [rcx+rax*8+4], imm32
        asm.Imm32(classes[(int)ins.Operand]);
        asm.Jump(X86Condition.NotEqual, Trapping(index, cost, slot, inline.Mismatch));
        asm.Raw(0x4C, 0x63, 0x0C, 0xC1, 0x49, 0x01, 0xC9);              // movsxd r9, [rcx+rax*8]; add r9, rcx
        Cost(cost);
        Flush();
        Entering(index, top, top - ins.WordPops);
        asm.Raw(0x41, 0xFF, 0xE1);                                      // jmp r9
        Entered();
    }

    /// <summary>Brings <c>r15</c> up to date after a member of the family ran.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B7E414
    // Broiler-Falsified-If: a region moves and the register is not read again
    // Broiler-Human:        PENDING
    private void Regions()
    {
        if (regions)
        {
            asm.Context(7, X86Layout.Regions, 0x4D, 0x8B);              // mov r15, [r12+Regions]
        }
    }

    /// <summary>Where the instruction leaves for the trap <paramref name="code"/>, its own <paramref name="cost"/> charged with what is pending now.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=70F915
    // Broiler-Falsified-If: the trap leaves with another instruction's index, or without its own cost charged
    // Broiler-Human:        PENDING
    private int Trapping(int index, int cost, byte slot, ushort code)
    {
        var trapped = asm.Label();
        var uncounted = pending + cost;
        stubs.Add(() =>
        {
            asm.Bind(trapped);
            Call(index, uncounted, X86Layout.Trap, (slot << 16) | code);
            asm.Jump(leave);
        });
        return trapped;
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=835D38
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
            Call(index, 0, X86Layout.Settle);
            asm.Raw(0x48, 0x85, 0xC0);                                  // test rax, rax
            asm.Jump(X86Condition.Equal, leave);
            asm.Jump(back);
        });
    }

    /// <summary>
    /// Calls the context's routine at <paramref name="routine"/> with the instruction, all fuel run up, and
    /// <paramref name="third"/> where it takes one.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=7DCEBC
    // Broiler-Falsified-If: a register the convention does not keep is live across the call
    // Broiler-Human:        PENDING
    private void Call(int index, int uncounted, int routine, long third = 0)
    {
        if (routine == X86Layout.Trap)
        {
            asm.Raw(windows ? [0x41, 0xB8] : [0xBA]);                   // mov r8d | edx, imm32
            asm.Imm32((int)third);
        }

        asm.Raw(windows ? (byte)0xB9 : (byte)0xBF);                     // mov ecx | edi, imm32
        asm.Imm32(index);
        asm.Raw(windows ? [0x49, 0x8D, 0x95] : [0x49, 0x8D, 0xB5]);     // lea rdx | rsi, [r13+disp32]
        asm.Imm32(uncounted);
        Leave(routine);
    }

    /// <summary>Calls out of emitted code with the frame on top said, and nothing owed after.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2C4A20
    // Broiler-Falsified-If: managed code is entered without the frame on top being said, or fuel handed over is counted again
    // Broiler-Human:        PENDING
    private void Leave(int routine)
    {
        asm.Raw(0x4D, 0x89, 0x74, 0x24, X86Layout.Top);                 // mov [r12+Top], r14
        asm.Raw(0x41, 0xFF, 0x54, 0x24, (byte)routine);                 // call [r12+routine]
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

    /// <summary>Whether <see cref="Primitive"/> writes the row inline: every primitive, and an access to a region the context holds as bytes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=24DAD4
    // Broiler-Falsified-If: a region is addressed whose elements are not bytes, or whose size only the family can say
    // Broiler-Human:        PENDING
    private static bool Writes(UbcVerifiedProgram program, UbcInstructionRow row, UbcPrimitive primitive)
    {
        if (!UbcPrimitives.IsRegionAccess(primitive))
        {
            return true;
        }

        foreach (var region in program.Table.Regions)
        {
            if (region.Index == row.Region)
            {
                return region.Index == 0 && region.ElementBytes == 1 && (primitive != UbcPrimitive.RegionSize || region.SizeUnit != 0);
            }
        }

        return false;
    }

    /// <summary>Writes a primitive inline, or answers false for one the loop executes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=D950A1
    // Broiler-Falsified-If: the word it leaves differs from UbcPrimitives.Evaluate's in any bit for some operands
    // Broiler-Human:        PENDING
    private bool Primitive(int index, in UbcInstruction ins, UbcInstructionRow row, UbcPrimitive primitive, int args, int cost)
    {
        if (UbcPrimitives.IsRegionAccess(primitive))
        {
            Access(index, in ins, row, primitive, args, cost);
            Cost(cost);
            return true;
        }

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

            case UbcPrimitive.F64ConvertI64U: Unsigned(true, 0xF2); break;
            case UbcPrimitive.F32ConvertI64U: Unsigned(false, 0xF3); break;

            // The bit scans leave the answer unwritten for zero, which the flag says.
            case UbcPrimitive.I32Clz: Scan(false, 0xBD, 63, 31); break;
            case UbcPrimitive.I64Clz: Scan(true, 0xBD, 127, 63); break;
            case UbcPrimitive.I32Ctz: Scan(false, 0xBC, 32, 0); break;
            case UbcPrimitive.I64Ctz: Scan(true, 0xBC, 64, 0); break;
            case UbcPrimitive.I32Popcnt: Population(false); break;
            case UbcPrimitive.I64Popcnt: Population(true); break;

            case UbcPrimitive.I32DivS: Divide(false, true, false); break;
            case UbcPrimitive.I32DivU: Divide(false, false, false); break;
            case UbcPrimitive.I32RemS: Divide(false, true, true); break;
            case UbcPrimitive.I32RemU: Divide(false, false, true); break;
            case UbcPrimitive.I64DivS: Divide(true, true, false); break;
            case UbcPrimitive.I64DivU: Divide(true, false, false); break;
            case UbcPrimitive.I64RemS: Divide(true, true, true); break;
            case UbcPrimitive.I64RemU: Divide(true, false, true); break;

            case UbcPrimitive.F32Min: Extreme(false, 0x5D, 0x56); break;
            case UbcPrimitive.F32Max: Extreme(false, 0x5F, 0x54); break;
            case UbcPrimitive.F64Min: Extreme(true, 0x5D, 0x56); break;
            case UbcPrimitive.F64Max: Extreme(true, 0x5F, 0x54); break;

            case UbcPrimitive.F32Ceil or UbcPrimitive.F32Floor or UbcPrimitive.F32Trunc or UbcPrimitive.F32Nearest: Rounded(false); break;
            case UbcPrimitive.F64Ceil or UbcPrimitive.F64Floor or UbcPrimitive.F64Trunc or UbcPrimitive.F64Nearest: Rounded(true); break;
            case UbcPrimitive.F32Copysign: Signed(false); break;
            case UbcPrimitive.F64Copysign: Signed(true); break;

            case UbcPrimitive.F32DemoteF64:
                asm.Slot(0, args, 0xF2, 0x0F, 0x5A);                    // cvtsd2ss xmm0, [slot]
                Answer(false, 0, false);
                break;

            case UbcPrimitive.F64PromoteF32:
                asm.Slot(0, args, 0xF3, 0x0F, 0x5A);                    // cvtss2sd xmm0, [slot]
                Answer(true, 0, false);
                break;

            case UbcPrimitive.I32TruncF32S: Truncated(false, false, true); break;
            case UbcPrimitive.I32TruncF32U: Truncated(false, false, false); break;
            case UbcPrimitive.I32TruncF64S: Truncated(true, false, true); break;
            case UbcPrimitive.I32TruncF64U: Truncated(true, false, false); break;
            case UbcPrimitive.I64TruncF32S: Truncated(false, true, true); break;
            case UbcPrimitive.I64TruncF32U: Truncated(false, true, false); break;
            case UbcPrimitive.I64TruncF64S: Truncated(true, true, true); break;
            case UbcPrimitive.I64TruncF64U: Truncated(true, true, false); break;

            case UbcPrimitive.WordKeep: break;

            default:
                throw new InvalidOperationException($"{primitive} has no sequence");
        }

        Cost(cost);
        return true;

        // The label an operand that raises `universal` leaves by.
        int Raises(UbcTrapCode universal)
        {
            foreach (var mapping in row.Traps)
            {
                if (mapping.Universal == universal)
                {
                    return Trapping(index, cost, program.FamilySlot, mapping.FamilyCode);
                }
            }

            throw new InvalidOperationException($"{primitive} raises {universal}, which its row does not map");
        }

        void Wide(bool wide, params ReadOnlySpan<byte> code)
        {
            if (wide)
            {
                asm.Raw(0x48);
            }

            asm.Raw(code);
        }

        void Scan(bool wide, byte operation, byte zero, byte flip)
        {
            asm.Raw(0xB9, zero, 0x00, 0x00, 0x00);                      // mov ecx, imm32
            asm.Slot(0, args, wide ? [0x48, 0x0F, operation] : [0x0F, operation]); // bsr | bsf rax, [slot]
            Wide(wide, 0x0F, 0x44, 0xC1);                               // cmovz rax, rcx

            if (flip != 0)
            {
                asm.Raw(0x83, 0xF0, flip);                              // xor eax, imm8
            }

            Store(args);
        }

        void Population(bool wide)
        {
            void Mask(int register, ulong mask)
            {
                // mov rdx, mask; and register, rdx
                Wide(wide, 0xBA);

                if (wide)
                {
                    asm.Imm64(mask);
                }
                else
                {
                    asm.Imm32((int)(uint)mask);
                }

                Wide(wide, 0x21, (byte)(0xD0 | register));
            }

            asm.Slot(0, args, wide ? [0x48, 0x8B] : [0x8B]);            // mov rax, [slot]
            Wide(wide, 0x89, 0xC1);                                     // mov rcx, rax
            Wide(wide, 0xD1, 0xE9);                                     // shr rcx, 1
            Mask(1, 0x5555_5555_5555_5555);
            Wide(wide, 0x29, 0xC8);                                     // sub rax, rcx
            Wide(wide, 0x89, 0xC1);                                     // mov rcx, rax
            Wide(wide, 0xC1, 0xE9, 0x02);                               // shr rcx, 2
            Mask(1, 0x3333_3333_3333_3333);
            Wide(wide, 0x21, 0xD0);                                     // and rax, rdx
            Wide(wide, 0x01, 0xC8);                                     // add rax, rcx
            Wide(wide, 0x89, 0xC1);                                     // mov rcx, rax
            Wide(wide, 0xC1, 0xE9, 0x04);                               // shr rcx, 4
            Wide(wide, 0x01, 0xC8);                                     // add rax, rcx
            Mask(0, 0x0F0F_0F0F_0F0F_0F0F);
            Wide(wide, 0xBA);                                           // mov rdx, ones

            if (wide)
            {
                asm.Imm64(0x0101_0101_0101_0101);
            }
            else
            {
                asm.Imm32(0x0101_0101);
            }

            Wide(wide, 0x0F, 0xAF, 0xC2);                               // imul rax, rdx
            Wide(wide, 0xC1, 0xE8, wide ? (byte)56 : (byte)24);         // shr rax, 56 | 24
            Store(args);
        }

        void Divide(bool wide, bool signed, bool remainder)
        {
            var by = Raises(UbcTrapCode.DivideByZero);
            Forget();
            asm.Slot(1, args + 1, wide ? [0x48, 0x8B] : [0x8B]);        // mov rcx, [divisor]
            Wide(wide, 0x85, 0xC9);                                     // test rcx, rcx
            asm.Jump(X86Condition.Equal, by);
            asm.Slot(0, args, wide ? [0x48, 0x8B] : [0x8B]);            // mov rax, [dividend]
            var done = asm.Label();

            if (signed)
            {
                // The one quotient that does not fit makes the processor fault, by minus one, for either answer.
                var divides = asm.Label();
                Wide(wide, 0x83, 0xF9, 0xFF);                           // cmp rcx, -1
                asm.Jump(X86Condition.NotEqual, divides);

                if (remainder)
                {
                    asm.Raw(0x31, 0xD2);                                // xor edx, edx
                    asm.Jump(done);
                }
                else
                {
                    // Only the least value is its own negative and is not zero.
                    var overflow = Raises(UbcTrapCode.IntegerOverflow);
                    Wide(wide, 0xF7, 0xD8);                             // neg rax
                    asm.Jump(X86Condition.Overflow, overflow);
                    asm.Jump(done);
                }

                asm.Bind(divides);
                Wide(wide, 0x99);                                       // cdq | cqo
                Wide(wide, 0xF7, 0xF9);                                 // idiv rcx
            }
            else
            {
                asm.Raw(0x31, 0xD2);                                    // xor edx, edx
                Wide(wide, 0xF7, 0xF1);                                 // div rcx
            }

            asm.Bind(done);

            if (remainder)
            {
                Wide(wide, 0x89, 0xD0);                                 // mov rax, rdx
            }

            Store(args);
        }

        // The processor's minimum answers its second operand for two zeros, whose signs it does not compare.
        void Extreme(bool wide, byte operation, byte zeros)
        {
            var prefix = wide ? (byte)0xF2 : (byte)0xF3;
            var nan = asm.Label();
            var apart = asm.Label();
            var done = asm.Label();
            Forget();
            asm.Slot(0, args, prefix, 0x0F, 0x10);                      // movs* xmm0, [slot]
            asm.Slot(1, args + 1, prefix, 0x0F, 0x10);                  // movs* xmm1, [slot]
            asm.Raw(wide ? [0x66, 0x0F, 0x2E, 0xC1] : [0x0F, 0x2E, 0xC1]); // ucomis* xmm0, xmm1
            asm.Jump(X86Condition.Parity, nan);
            asm.Jump(X86Condition.NotEqual, apart);
            asm.Raw(0x0F, zeros, 0xC1);                                 // orps | andps xmm0, xmm1
            asm.Jump(done);
            asm.Bind(apart);
            asm.Raw(prefix, 0x0F, operation, 0xC1);                     // mins* | maxs* xmm0, xmm1
            asm.Bind(done);
            Result(wide);
            NotANumber(nan, wide, 2);
        }

        // A number too large to have a fraction is its own answer, and so is an infinity. Any other fits a signed word,
        // and keeps its sign when what is left of it is zero.
        void Rounded(bool wide)
        {
            var prefix = wide ? (byte)0xF2 : (byte)0xF3;
            var large = asm.Label();
            var nan = asm.Label();
            Forget();
            asm.Slot(0, args, wide ? [0x48, 0x8B] : [0x8B]);            // mov rax, [slot]
            Wide(wide, 0x0F, 0xBA, 0xF0, wide ? (byte)63 : (byte)31);   // btr rax, sign
            Wide(wide, 0xB9);                                           // mov rcx, 2^52 | 2^23

            if (wide)
            {
                asm.Imm64(0x4330_0000_0000_0000);
            }
            else
            {
                asm.Imm32(0x4B00_0000);
            }

            Wide(wide, 0x39, 0xC8);                                     // cmp rax, rcx
            asm.Jump(X86Condition.AboveOrEqual, large);

            if (primitive is UbcPrimitive.F32Nearest or UbcPrimitive.F64Nearest)
            {
                // Added to 2^52 and taken from it, a number loses its fraction as the processor rounds: to even.
                Between(0x6E, 0xC8);                                    // movq xmm1, rax
                Between(0x6E, 0xC1);                                    // movq xmm0, rcx
                asm.Raw(prefix, 0x0F, 0x58, 0xC8);                      // adds* xmm1, xmm0
                asm.Raw(prefix, 0x0F, 0x5C, 0xC8);                      // subs* xmm1, xmm0
            }
            else
            {
                asm.Slot(0, args, prefix, 0x0F, 0x10);                  // movs* xmm0, [slot]
                Converting(0x2C, 0xC0);                                 // cvtts*2si rax, xmm0
                asm.Raw(0x0F, 0x57, 0xC9);                              // xorps xmm1, xmm1
                Converting(0x2A, 0xC8);                                 // cvtsi2s* xmm1, rax

                if (primitive is not (UbcPrimitive.F32Trunc or UbcPrimitive.F64Trunc))
                {
                    var down = primitive is UbcPrimitive.F32Floor or UbcPrimitive.F64Floor;
                    asm.Raw(0x31, 0xC9);                                // xor ecx, ecx

                    if (wide)
                    {
                        asm.Raw(0x66);
                    }

                    asm.Raw(0x0F, 0x2E, down ? (byte)0xC8 : (byte)0xC1); // ucomis* xmm1, xmm0 | xmm0, xmm1
                    asm.Raw(0x0F, 0x97, 0xC1);                          // seta cl
                    Wide(wide, down ? (byte)0x29 : (byte)0x01, 0xC8);   // sub | add rax, rcx
                    Converting(0x2A, 0xC8);                             // cvtsi2s* xmm1, rax
                }
            }

            Between(0x7E, 0xC8);                                        // movq rax, xmm1
            OwnSign(wide, args);
            Store(args);
            var after = asm.Label();
            asm.Bind(after);
            stubs.Add(() =>
            {
                asm.Bind(large);
                asm.Slot(0, args, prefix, 0x0F, 0x10);                  // movs* xmm0, [slot]
                asm.Raw(wide ? [0x66, 0x0F, 0x2E, 0xC0] : [0x0F, 0x2E, 0xC0]); // ucomis* xmm0, xmm0
                asm.Jump(X86Condition.Parity, nan);
                asm.Slot(0, args, 0x48, 0x8B);                          // mov rax, [slot]
                asm.Jump(after);
            });
            NotANumber(nan, wide, 1, after);

            void Between(byte operation, byte registers) =>
                asm.Raw(wide ? [0x66, 0x48, 0x0F, operation, registers] : [0x66, 0x0F, operation, registers]);

            void Converting(byte operation, byte registers) =>
                asm.Raw(wide ? [prefix, 0x48, 0x0F, operation, registers] : [prefix, 0x0F, operation, registers]);
        }

        // rax | (the sign of the slot)
        void OwnSign(bool wide, int slot)
        {
            var by = wide ? (byte)63 : (byte)31;
            asm.Slot(1, slot, wide ? [0x48, 0x8B] : [0x8B]);            // mov rcx, [slot]
            Wide(wide, 0xC1, 0xE9, by);                                 // shr rcx, sign
            Wide(wide, 0xC1, 0xE1, by);                                 // shl rcx, sign
            Wide(wide, 0x09, 0xC8);                                     // or rax, rcx
        }

        void Signed(bool wide)
        {
            asm.Slot(0, args, wide ? [0x48, 0x8B] : [0x8B]);            // mov rax, [slot]
            Wide(wide, 0x0F, 0xBA, 0xF0, wide ? (byte)63 : (byte)31);   // btr rax, sign
            OwnSign(wide, args + 1);
            Store(args);
        }

        // A word with its top bit set is halved, the bit lost kept in the lowest so that it still rounds as it did.
        void Unsigned(bool wide, byte prefix)
        {
            var large = asm.Label();
            var done = asm.Label();
            Forget();
            asm.Slot(0, args, 0x48, 0x8B);                              // mov rax, [slot]
            asm.Raw(0x0F, 0x57, 0xC0, 0x48, 0x85, 0xC0);                // xorps xmm0, xmm0; test rax, rax
            asm.Jump(X86Condition.Sign, large);
            asm.Raw(prefix, 0x48, 0x0F, 0x2A, 0xC0);                    // cvtsi2s* xmm0, rax
            asm.Jump(done);
            asm.Bind(large);
            asm.Raw(0x89, 0xC1, 0x48, 0xD1, 0xE8);                      // mov ecx, eax; shr rax, 1
            asm.Raw(0x83, 0xE1, 0x01, 0x48, 0x09, 0xC8);                // and ecx, 1; or rax, rcx
            asm.Raw(prefix, 0x48, 0x0F, 0x2A, 0xC0);                    // cvtsi2s* xmm0, rax
            asm.Raw(prefix, 0x0F, 0x58, 0xC0);                          // adds* xmm0, xmm0
            asm.Bind(done);
            Result(wide);
        }

        // The processor answers the least word for whatever does not fit, so that answer is looked at again.
        void Truncated(bool from, bool to, bool signed)
        {
            var prefix = from ? (byte)0xF2 : (byte)0xF3;
            var invalid = Raises(UbcTrapCode.InvalidConversion);
            var overflow = Raises(UbcTrapCode.IntegerOverflow);
            Forget();
            asm.Slot(0, args, prefix, 0x0F, 0x10);                      // movs* xmm0, [slot]
            asm.Raw(from ? [0x66, 0x0F, 0x2E, 0xC0] : [0x0F, 0x2E, 0xC0]); // ucomis* xmm0, xmm0
            asm.Jump(X86Condition.Parity, invalid);

            if (!to)
            {
                asm.Raw(prefix, 0x48, 0x0F, 0x2C, 0xC0);                // cvtts*2si rax, xmm0
                asm.Raw(signed ? [0x48, 0x63, 0xC8] : [0x89, 0xC1]);    // movsxd rcx, eax | mov ecx, eax
                asm.Raw(0x48, 0x39, 0xC1);                              // cmp rcx, rax
                asm.Jump(X86Condition.NotEqual, overflow);
                asm.Raw(0x89, 0xC0);                                    // mov eax, eax
                Store(args);
                return;
            }

            var done = asm.Label();

            if (signed)
            {
                asm.Raw(prefix, 0x48, 0x0F, 0x2C, 0xC0);                // cvtts*2si rax, xmm0
                asm.Raw(0x48, 0xB9);                                    // mov rcx, imm64
                asm.Imm64(0x8000_0000_0000_0000);
                asm.Raw(0x48, 0x39, 0xC8);                              // cmp rax, rcx
                asm.Jump(X86Condition.NotEqual, done);

                // Only -2^63 is that word.
                if (from)
                {
                    asm.Raw(0x48, 0xB9);                                // mov rcx, imm64
                    asm.Imm64(0xC3E0_0000_0000_0000);
                    asm.Slot(1, args, 0x48, 0x3B);                      // cmp rcx, [slot]
                }
                else
                {
                    asm.Slot(7, args, 0x81);                            // cmp dword [slot], imm32
                    asm.Imm32(unchecked((int)0xDF00_0000));
                }

                asm.Jump(X86Condition.NotEqual, overflow);
            }
            else
            {
                // From 2^63 up it is what is above 2^63 that is converted, and the top bit put back.
                var high = asm.Label();
                asm.Raw(from ? [0x48, 0xB9] : [0xB9]);                  // mov rcx, 2^63

                if (from)
                {
                    asm.Imm64(0x43E0_0000_0000_0000);
                }
                else
                {
                    asm.Imm32(0x5F00_0000);
                }

                asm.Raw(from ? [0x66, 0x48, 0x0F, 0x6E, 0xC9] : [0x66, 0x0F, 0x6E, 0xC9]); // movq xmm1, rcx
                asm.Raw(from ? [0x66, 0x0F, 0x2E, 0xC1] : [0x0F, 0x2E, 0xC1]); // ucomis* xmm0, xmm1
                asm.Jump(X86Condition.AboveOrEqual, high);
                asm.Raw(prefix, 0x48, 0x0F, 0x2C, 0xC0, 0x48, 0x85, 0xC0); // cvtts*2si rax, xmm0; test rax, rax
                asm.Jump(X86Condition.Sign, overflow);
                asm.Jump(done);
                asm.Bind(high);
                asm.Raw(prefix, 0x0F, 0x5C, 0xC1);                      // subs* xmm0, xmm1
                asm.Raw(prefix, 0x48, 0x0F, 0x2C, 0xC0, 0x48, 0x85, 0xC0); // cvtts*2si rax, xmm0; test rax, rax
                asm.Jump(X86Condition.Sign, overflow);
                asm.Raw(0x48, 0x0F, 0xBA, 0xF8, 63);                    // btc rax, 63
            }

            asm.Bind(done);
            Store(args);
        }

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

            Answer(wide, binary ? 2 : 1, true);
        }

        // Stores the answer in xmm0, unless it is a NaN.
        void Answer(bool wide, int operands, bool propagates)
        {
            var nan = asm.Label();
            asm.Raw(wide ? [0x66, 0x0F, 0x2E, 0xC0] : [0x0F, 0x2E, 0xC0]); // ucomis* xmm0, xmm0
            asm.Jump(X86Condition.Parity, nan);
            Result(wide);
            NotANumber(nan, wide, propagates ? operands : 0);
        }

        // A NaN's bits are the table's to say: the canonical ones, or those of the first operand that is one, made
        // quiet. The operands are still in their slots, because nothing is stored before the answer is known.
        void NotANumber(int nan, bool wide, int operands, int after = -1)
        {
            if (after < 0)
            {
                after = asm.Label();
                asm.Bind(after);
            }

            stubs.Add(() =>
            {
                var prefix = wide ? (byte)0xF2 : (byte)0xF3;
                var found = asm.Label();
                asm.Bind(nan);

                for (var operand = 0; !canonical && operand < operands; operand++)
                {
                    var next = asm.Label();
                    asm.Slot(0, args + operand, prefix, 0x0F, 0x10);    // movs* xmm0, [slot]
                    asm.Raw(wide ? [0x66, 0x0F, 0x2E, 0xC0] : [0x0F, 0x2E, 0xC0]); // ucomis* xmm0, xmm0
                    asm.Jump(X86Condition.NoParity, next);
                    asm.Slot(0, args + operand, wide ? [0x48, 0x8B] : [0x8B]); // mov rax, [slot]
                    asm.Raw(wide ? [0x48, 0x0F, 0xBA, 0xE8, 51] : [0x0F, 0xBA, 0xE8, 22]); // bts rax, quiet
                    asm.Jump(found);
                    asm.Bind(next);
                }

                if (wide)
                {
                    asm.Raw(0x48, 0xB8);                                // mov rax, imm64
                    asm.Imm64(0x7FF8_0000_0000_0000);
                }
                else
                {
                    asm.Raw(0xB8);                                      // mov eax, imm32
                    asm.Imm32(0x7FC0_0000);
                }

                asm.Bind(found);
                asm.Slot(0, args, 0x48, 0x89);                          // mov [slot], rax

                // The register the straight path takes to hold the answer has to hold it here too.
                asm.Raw(0x66, 0x48, 0x0F, 0x6E, 0xC0);                  // movq xmm0, rax
                asm.Jump(after);
            });
        }
    }

    /// <summary>
    /// Writes a load, a store or the size of region zero: the address is thirty-two bits, the offset beside it as many, and
    /// the end of the access, which two such cannot make overflow, is compared with the region's length.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=EBB710
    // Broiler-Falsified-If: a byte past the region's length is read or written
    // Broiler-Human:        PENDING
    private void Access(int index, in UbcInstruction ins, UbcInstructionRow row, UbcPrimitive primitive, int args, int cost)
    {
        if (primitive == UbcPrimitive.RegionSize)
        {
            var unit = 0;

            foreach (var region in program.Table.Regions)
            {
                unit = region.Index == 0 ? region.SizeUnit : unit;
            }

            asm.Context(0, X86Layout.Regions + 8, 0x49, 0x8B);          // mov rax, [r12+length]
            asm.Raw(0x48, 0xC1, 0xE8, (byte)System.Numerics.BitOperations.TrailingZeroCount(unit)); // shr rax, unit
            Store(args);
            return;
        }

        var width = UbcPrimitives.AccessWidth(primitive);
        var offset = row.Shape == UbcOperandShape.U32 ? ins.Operand : UbcOperandShapes.Second(row.Shape, ins.Operand);
        var end = (uint)offset + (ulong)width;
        var trapped = Trapping(index, cost, program.FamilySlot, row.Traps[0].FamilyCode);
        Forget();
        asm.Slot(0, args, 0x8B);                                        // mov eax, [address]

        if (end <= int.MaxValue)
        {
            asm.Memory(1, 0, (int)end, 0x48, 0x8D);                     // lea rcx, [rax+end]
        }
        else
        {
            asm.Raw(0x48, 0xB9);                                        // mov rcx, imm64
            asm.Imm64(end);
            asm.Raw(0x48, 0x01, 0xC1);                                  // add rcx, rax
        }

        asm.Context(1, X86Layout.Regions + 8, 0x49, 0x3B);              // cmp rcx, [r12+length]
        asm.Jump(X86Condition.Above, trapped);
        var stores = ins.WordPushes == 0;

        if (stores)
        {
            asm.Slot(0, args + 1, 0x48, 0x8B);                          // mov rax, [value]
        }

        asm.Raw(primitive switch
        {
            UbcPrimitive.RegionLoadI32 or UbcPrimitive.RegionLoadF32 or UbcPrimitive.RegionLoadI64From32U => [0x41, 0x8B],
            UbcPrimitive.RegionLoadI64 or UbcPrimitive.RegionLoadF64 => [0x49, 0x8B],
            UbcPrimitive.RegionLoadI32From8U or UbcPrimitive.RegionLoadI64From8U => [0x41, 0x0F, 0xB6],
            UbcPrimitive.RegionLoadI32From16U or UbcPrimitive.RegionLoadI64From16U => [0x41, 0x0F, 0xB7],
            UbcPrimitive.RegionLoadI32From8S => [0x41, 0x0F, 0xBE],
            UbcPrimitive.RegionLoadI32From16S => [0x41, 0x0F, 0xBF],
            UbcPrimitive.RegionLoadI64From8S => [0x49, 0x0F, 0xBE],
            UbcPrimitive.RegionLoadI64From16S => [0x49, 0x0F, 0xBF],
            UbcPrimitive.RegionLoadI64From32S => [0x49, 0x63],
            UbcPrimitive.RegionStoreI32 or UbcPrimitive.RegionStoreF32 or UbcPrimitive.RegionStoreI64To32 => [0x41, 0x89],
            UbcPrimitive.RegionStoreI64 or UbcPrimitive.RegionStoreF64 => [0x49, 0x89],
            UbcPrimitive.RegionStoreI32To8 or UbcPrimitive.RegionStoreI64To8 => [0x41, 0x88],
            UbcPrimitive.RegionStoreI32To16 or UbcPrimitive.RegionStoreI64To16 => [0x66, 0x41, 0x89],
            _ => throw new InvalidOperationException($"{primitive} has no sequence"),
        });
        asm.Raw(0x44, 0x0F, (byte)-width);                              // ... [r15+rcx-width]

        if (!stores)
        {
            Store(args);
        }
    }
}
