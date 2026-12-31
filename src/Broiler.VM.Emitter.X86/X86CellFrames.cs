// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   46
// Annotated:        46/46
// Exempt:           3
// Human-reviewed:   0/46
// IP risk:          Low
// Security risk:    Critical
// Criteria:         24/23
// Resource impact:  1/10 max
// Unverified:       46
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>The part that reads and writes the blocks of a family's memory: records, frames, and entering and leaving a unit.</summary>
/// <remarks>
/// <para>
/// <b>r15 is the address of what frames share.</b> Every other register but rbx, r12 and r13 is a routine's to change, and none holds anything from
/// one step to the next.
/// </para>
/// <para>
/// <b>Every reference is compared with its block before the block is read</b>, and a miss is the routine's, which finds out what was wrong. A reference that
/// is zero names no block: the generation of a reference that was given out is never zero.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7FDF79
// Broiler-Human:        PENDING
internal sealed partial class X86CellEmitter
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=82E3E0
    // Broiler-Human:        PENDING
    private const int Rdx = 2, R8 = 8, R9 = 9, R10 = 10, R11 = 11, R15 = 15;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=689B42
    // Broiler-Human:        PENDING
    private const ulong PlaceBytes = 40, LinkBytes = 48, EnterBytes = 320, LeaveBytes = 72;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2A2B53
    // Broiler-Human:        PENDING
    private const int WrittenOut = 12;

    private readonly int leave;

    /// <summary>The offsets of the stubs, by <see cref="UbcCellStub"/>.</summary>
    internal int[] StubAt { get; } = new int[7];

    /// <summary>A length that what every program over cells begins with does not pass.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4CF289
    // Broiler-Human:        PENDING
    internal const ulong OnceBytes = 832;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=79E110
    // Broiler-Falsified-If: a stub goes on with another frame than the context names
    // Broiler-Human:        PENDING
    private void Stubs(IUbcCellSource source)
    {
        StubAt[(int)UbcCellStub.Exit] = asm.Position;
        WriteCell(R15, UbcShared.Answer);
        Whole(source.ExitRoutine);
        asm.Jump(leave);

        StubAt[(int)UbcCellStub.Beside] = asm.Position;
        WriteCell(R15, UbcShared.Answer);
        Whole(source.BesideRoutine);
        asm.Raw(0x48, 0x85, 0xC0);                                      // test rax, rax
        asm.Jump(X86Condition.Equal, leave);
        asm.Context(Rbx, UbcCellContext.Cells * 8, 0x49, 0x8B);         // mov rbx, [r12+Cells]
        ReadCell(R15, UbcShared.Answer);
        asm.Raw(0xFF, 0xE0);                                            // jmp rax

        StubAt[(int)UbcCellStub.Resume] = asm.Position;
        ReadCell(R15, UbcShared.Answer);
        M(0, false, 4, R15, UbcShared.Back, 0xFF);                      // jmp [r15+Back]

        StubAt[(int)UbcCellStub.Make] = asm.Position;
        asm.Bind(making);
        Making();

        StubAt[(int)UbcCellStub.ReadRaw] = asm.Position;
        asm.Bind(reading);
        Reading();

        StubAt[(int)UbcCellStub.WriteRaw] = asm.Position;
        asm.Bind(writing);
        Writing();
    }

    /// <summary>Calls a routine whose answer the code behind it looks at itself.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E47EAB
    // Broiler-Falsified-If: the routine is not told what has run up, or where the frame is
    // Broiler-Human:        PENDING
    private void Whole(int routine)
    {
        asm.Context(Rbx, UbcCellContext.Cells * 8, 0x49, 0x89);         // mov [r12+Cells], rbx
        asm.Raw(windows ? [0x4C, 0x89, 0xE9] : [0x4C, 0x89, 0xEF]);     // mov rcx | rdi, r13
        Argument(windows ? 2 : 6, 0);
        Argument(windows ? 8 : 2, 0);
        asm.Context(R12Call, (UbcCellContext.FirstRoutine + routine) * 8, 0x41, 0xFF); // call [r12+routine]
        asm.Raw(0x45, 0x31, 0xED);                                      // xor r13d, r13d
    }

    // ---- encodings ---------------------------------------------------------------------------------

    /// <summary>An instruction whose operand is a register and memory at a register and an offset.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=934CB6
    // Broiler-Human:        PENDING
    private void M(byte prefix, bool wide, int register, int from, int offset, params System.ReadOnlySpan<byte> code)
    {
        Prefixes(prefix, wide, register, from);
        asm.Raw(code);
        var small = offset is >= -128 and <= 127;
        asm.Raw((byte)((small ? 0x40 : 0x80) | ((register & 7) << 3) | (from & 7)));

        if ((from & 7) == 4)
        {
            asm.Raw(0x24);
        }

        if (small)
        {
            asm.Raw((byte)offset);
        }
        else
        {
            asm.Imm32(offset);
        }
    }

    /// <summary>An instruction of two registers.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1A401E
    // Broiler-Human:        PENDING
    private void R(bool wide, int register, int other, params System.ReadOnlySpan<byte> code)
    {
        Prefixes(0, wide, register, other);
        asm.Raw(code);
        asm.Raw((byte)(0xC0 | ((register & 7) << 3) | (other & 7)));
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=099E9B
    // Broiler-Human:        PENDING
    private void Prefixes(byte prefix, bool wide, int register, int other)
    {
        if (prefix != 0)
        {
            asm.Raw(prefix);
        }

        var rex = 0x40 | (wide ? 8 : 0) | ((register >> 3) << 2) | (other >> 3);

        if (rex != 0x40)
        {
            asm.Raw((byte)rex);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8EE39A
    // Broiler-Human:        PENDING
    private void Read32(int register, int from, int offset) => M(0, false, register, from, offset, 0x8B);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BD34FD
    // Broiler-Human:        PENDING
    private void Read64(int register, int from, int offset) => M(0, true, register, from, offset, 0x8B);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=975B73
    // Broiler-Human:        PENDING
    private void Write32(int from, int offset, int register) => M(0, false, register, from, offset, 0x89);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=69AF68
    // Broiler-Human:        PENDING
    private void Write64(int from, int offset, int register) => M(0, true, register, from, offset, 0x89);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A138F3
    // Broiler-Human:        PENDING
    private void WriteImm32(int from, int offset, int value)
    {
        M(0, false, 0, from, offset, 0xC7);
        asm.Imm32(value);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=920D5E
    // Broiler-Human:        PENDING
    private void CompareTag(int from, int offset, byte tag)
    {
        M(0, false, 7, from, offset + layout.Tag, 0x80);
        asm.Raw(tag);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=B2E723
    // Broiler-Falsified-If: the number compared is another than the one given
    // Broiler-Human:        PENDING
    private void Compare(int from, int offset, int value)
    {
        var small = value is >= sbyte.MinValue and <= sbyte.MaxValue;
        M(0, false, 7, from, offset, small ? (byte)0x83 : (byte)0x81);

        if (small)
        {
            asm.Raw((byte)value);
        }
        else
        {
            asm.Imm32(value);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8BC829
    // Broiler-Human:        PENDING
    private void WriteTag(int from, int offset, byte tag)
    {
        M(0, false, 0, from, offset + layout.Tag, 0xC6);
        asm.Raw(tag);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E646A8
    // Broiler-Human:        PENDING
    private void ReadCell(int from, int offset) => M(0, false, 0, from, offset, 0x0F, 0x10); // movups xmm0, [..]

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=186A2C
    // Broiler-Human:        PENDING
    private void WriteCell(int from, int offset) => M(0, false, 0, from, offset, 0x0F, 0x11);

    // ---- blocks ------------------------------------------------------------------------------------

    /// <summary>The address of the block the reference at a place names, or the slow way where its generation has moved on.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=67C4D5
    // Broiler-Falsified-If: code goes on with the block after a generation that differs from the reference's, or with a reference that is zero
    // Broiler-Human:        PENDING
    private void Deref(int from, int offset, int into, int slow)
    {
        Read64(into, from, offset);
        R(false, into, R9, 0x89);                                       // mov r9d, into
        asm.Raw(0x41, 0x81, 0xE1);                                      // and r9d, imm32
        asm.Imm32((int)UbcBlock.Generations);
        R(true, 5, into, 0xC1);                                         // shr into, AddressShift
        asm.Raw(UbcBlock.AddressShift);
        R(true, 4, into, 0xC1);                                         // shl into, 4
        asm.Raw(4);
        asm.Jump(X86Condition.Equal, slow);                             // no block at all
        M(0, false, R9, into, UbcBlock.Generation, 0x39);               // cmp [into], r9d
        asm.Jump(X86Condition.NotEqual, slow);
    }

    /// <summary>The address of the record so many links out, in rax, once it is known to have the slot.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7D8030
    // Broiler-Falsified-If: a slot past the record's count is read or written
    // Broiler-Human:        PENDING
    private int Record(in UbcCellStep step, int slow)
    {
        Deref(Rbx, UbcCellFrame.Scope, Rax, slow);

        for (var link = 0; link < step.Links; link++)
        {
            Deref(Rax, UbcBlock.Outer, Rax, slow);
        }

        return Slot(in step, Rax, slow);
    }

    // Where the step's slot is in the record at a register, once it is known to have it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=325686
    // Broiler-Falsified-If: a slot past the record's count is read or written
    // Broiler-Human:        PENDING
    private int Slot(in UbcCellStep step, int record, int slow)
    {
        Compare(record, UbcBlock.Count, step.Slot);                     // cmp dword [record+Count], imm
        asm.Jump(X86Condition.BelowOrEqual, slow);
        return UbcBlock.Slots + (step.Slot * layout.Size);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DFE7DD
    // Broiler-Falsified-If: an empty slot is answered as a value
    // Broiler-Human:        PENDING
    private void Reach(UbcCellStep step)
    {
        var slow = asm.Label();
        var slot = Record(in step, slow);
        CompareTag(Rax, slot, layout.EmptyTag);
        asm.Jump(X86Condition.Equal, slow);
        ReadCell(Rax, slot);
        WriteCell(Rbx, step.Destination * layout.Size);
        Written(step.Destination);
        Beside(step, slow);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=48C030
    // Broiler-Falsified-If: a slot is written that the step says must have a value and has none
    // Broiler-Human:        PENDING
    private void Put(UbcCellStep step)
    {
        var slow = asm.Label();
        var slot = Record(in step, slow);

        if (step.Sense)
        {
            CompareTag(Rax, slot, layout.EmptyTag);
            asm.Jump(X86Condition.Equal, slow);
        }

        var (from, offset) = Where(step.Places![0], Rcx);
        Take(step.Places[0], from, offset, Rax, slot);
        Beside(step, slow);
    }

    /// <summary>Where a place's cell is; that of a cell the program holds is left in a register.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=AC19A0
    // Broiler-Human:        PENDING
    private (int From, int Offset) Where(in UbcCellPlace place, int into)
    {
        switch (place.Cell)
        {
            case UbcCellPlace.Plain:
                return (0, 0);

            case UbcCellPlace.Receiver:
                return (Rbx, UbcCellFrame.Receiver);

            case UbcCellPlace.Shared:
                return (R15, UbcShared.Receiver);

            case UbcCellPlace.Held:
                Read64(into, Rbx, UbcCellFrame.Row);
                Read64(into, into, UbcUnitRow.Held);
                return (into, checked((int)place.Bits * layout.Size));

            default:
                return (Rbx, place.Cell * layout.Size);
        }
    }

    /// <summary>Copies a place to memory. It changes xmm0 and r11.</summary>
    /// <remarks>A cell known to hold a number was written in two halves, and is read in two: one read of both would wait for the writes to be done.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=36CE31
    // Broiler-Human:        PENDING
    private void Take(in UbcCellPlace place, int from, int offset, int to, int at)
    {
        if (place.Cell >= 0 && numbers.Contains(place.Cell))
        {
            Load(0, place.Cell, 0);
            M(0xF2, false, 0, to, at + layout.Number, 0x0F, 0x11);      // movsd [number], xmm0
            WriteTag(to, at, layout.NumberTag);
            held = place.Cell;
            return;
        }

        if (place.Cell != UbcCellPlace.Plain)
        {
            ReadCell(from, offset);
            WriteCell(to, at);
            held = -1;
            return;
        }

        if (place.Tag == layout.NumberTag || place.Tag == layout.TruthTag)
        {
            Word(R11, place.Bits);
            Write64(to, at + layout.Number, R11);
        }

        WriteTag(to, at, place.Tag);
    }

    /// <summary>A block of a size, in r11, off the list of free ones. It changes r9.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=60D8AE
    // Broiler-Falsified-If: a block stays on its list after it is given out, or is given out twice
    // Broiler-Human:        PENDING
    private void Allocate(int bytes, int slow)
    {
        var size = UbcBlock.SizeOf(bytes);
        var list = UbcShared.Lists + (8 * size);
        Read64(R11, R15, list);
        R(true, R11, R11, 0x85);                                        // test r11, r11
        asm.Jump(X86Condition.Equal, slow);
        Read64(R9, R11, UbcBlock.NextFree);
        Write64(R15, list, R9);
        M(0, true, 0, R15, UbcShared.Given, 0x81);                      // add qword [r15+Given], imm32
        asm.Imm32(UbcBlock.Sizes[size]);
    }

    /// <summary>The reference to the block in r11, in r9. It changes r11.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DDCE03
    // Broiler-Falsified-If: the reference does not name the block in r11
    // Broiler-Human:        PENDING
    private void Refer()
    {
        Read32(R9, R11, UbcBlock.Generation);
        R(true, 4, R11, 0xC1);                                          // shl r11, AddressShift - 4
        asm.Raw(UbcBlock.AddressShift - 4);
        R(true, R11, R9, 0x09);                                         // or r9, r11
    }

    // ---- frames ------------------------------------------------------------------------------------

    private int cells;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E1A50A
    // Broiler-Human:        PENDING
    private int FrameBytes => checked((cells * layout.Size) + UbcCellFrame.Bytes);

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=BCEAED
    // Broiler-Falsified-If: a frame is entered with a cell the unit's front does not empty, past the stack's limit or the depth given, or in another domain than the block's
    // Broiler-Human:        PENDING
    private void Enter(UbcCellStep step)
    {
        var slow = asm.Label();
        var deep = asm.Label();
        var back = asm.Label();
        var over = asm.Label();
        var callee = step.Left * layout.Size;
        var places = step.Places!;
        var makes = step.Kind == UbcCellKind.Construct;
        var first = makes ? 0 : 1;

        // What has run up is in r13 from here on, and stays there: the unit entered goes on counting in it.
        Test();
        CompareTag(Rbx, callee, layout.EnterTag);

        if (step.Act == UbcCellAct.None)
        {
            asm.Jump(X86Condition.NotEqual, slow);
        }
        else
        {
            var act = asm.Label();
            asm.Jump(X86Condition.NotEqual, act);

            if (step.Act == UbcCellAct.Forward)
            {
                Forwards(step, act, back, slow);
            }
            else
            {
                Act(step, act, back, slow);
            }
        }

        Deref(Rbx, callee, Rax, slow);

        if (makes)
        {
            Maker(step, slow);
            Epoch(0, slow);
            Read64(R8, Rbx, callee);
            M(0, true, R8, Rcx, UbcSite.Word, 0x3B);                    // cmp r8, [rcx+Word]
            asm.Jump(X86Condition.NotEqual, slow);
        }

        Read64(R9, Rax, UbcBlock.Domain);
        M(0, false, R9, R15, UbcShared.Domain, 0x3B);                   // cmp r9d, [r15+Domain]
        asm.Jump(X86Condition.NotEqual, slow);
        M(0, true, R10, Rbx, FrameBytes, 0x8D);                         // lea r10, [rbx+frame]
        M(0, true, R10, R15, UbcShared.StackLimit, 0x3B);               // cmp r10, [r15+StackLimit]
        asm.Jump(X86Condition.Above, slow);
        M(0, false, 5, R15, UbcShared.Depth, 0x83);                     // sub dword [r15+Depth], 1
        asm.Raw(1);
        asm.Jump(X86Condition.Sign, deep);
        R(true, 5, R9, 0xC1);                                           // shr r9, 32
        asm.Raw(32);
        Write32(R10, UbcCellFrame.Origin, R9);

        if (makes)
        {
            asm.Raw(0xE8);                                              // call making
            asm.Relative(making);
            asm.Jump(X86Condition.Equal, deep);
            Named(layout.LaidTag);
            WriteCell(R10, UbcCellFrame.Receiver);
            WriteCell(R10, UbcCellFrame.Made);
        }

        Read64(Rcx, Rax, UbcBlock.Row);
        Write64(R10, UbcCellFrame.Row, Rcx);
        Read64(R9, Rcx, UbcUnitRow.First);
        R(true, R10, R9, 0x01);                                         // add r9, r10

        for (var argument = first; argument < places.Length; argument++)
        {
            var (from, offset) = Where(places[argument], Rdx);
            Take(places[argument], from, offset, R9, (argument - first) * layout.Size);
        }

        if (!makes)
        {
            var (receiver, at) = Where(places[0], Rdx);
            Take(places[0], receiver, at, R10, UbcCellFrame.Receiver);
            WriteTag(R10, UbcCellFrame.Made, layout.MissingTag);
        }

        asm.Raw(0x4C, 0x8D, 0x1D);                                      // lea r11, [rip+back]
        asm.Relative(back);
        Read64(R8, Rbx, callee);
        WriteImm32(R10, UbcCellFrame.Passed, places.Length - first);
        WriteImm32(R10, UbcCellFrame.From, (int)step.At);

        Entering(makes ? layout.ConstructCost : layout.EnterCost);

        asm.Bind(back);
        WriteCell(Rbx, step.Destination * layout.Size);
        asm.Bind(over);
        Written(step.Destination);
        pending = step.Then;
        stubs.Add(new Later(LaterKind.Enter, at, slow, deep, back, over));
    }

    // Stands beside a call and enters the receiver, if the callee is the function that calls it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=16E126
    // Broiler-Falsified-If: another function than the callee's receiver is entered, or with another receiver, argument, charge or depth than the family's function calls it with
    // Broiler-Human:        PENDING
    private void Forwards(UbcCellStep step, int entry, int back, int slow) => Put(() =>
    {
        asm.Bind(entry);

        // What was known of the cells where the call stands is not known where this is written. They are whole in the frame.
        Forget();
        Calls(step, UbcCellAct.Forward, slow);
        Through(step, kept: false, back, slow);
    });

    // Goes the slow way unless the step's callee is this domain's function for an act.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=646AEC
    // Broiler-Falsified-If: it goes on where the callee is another function
    // Broiler-Human:        PENDING
    private void Calls(in UbcCellStep step, UbcCellAct act, int slow)
    {
        CompareTag(Rbx, step.Left * layout.Size, layout.ObjectTag);
        asm.Jump(X86Condition.NotEqual, slow);
        Read64(Rax, Rbx, (step.Left * layout.Size) + layout.Number);
        Read64(Rdx, R15, UbcShared.ActsAt);
        M(0, true, Rax, Rdx, 8 * (int)act, 0x3B);                       // cmp rax, [rdx+act]
        asm.Jump(X86Condition.NotEqual, slow);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E46733
    // Broiler-Falsified-If: the unit is entered with other arguments than the frame was passed, or after the unit has been given something else for them
    // Broiler-Human:        PENDING
    private void HandOn(UbcCellStep step)
    {
        var slow = asm.Label();
        var back = asm.Label();
        var over = asm.Label();
        Test();
        Calls(step, UbcCellAct.HandOn, slow);
        CompareTag(Rbx, step.Right * layout.Size, step.Tag);
        asm.Jump(X86Condition.NotEqual, slow);
        Through(step, kept: true, back, slow);
        asm.Bind(back);
        WriteCell(Rbx, step.Destination * layout.Size);
        asm.Bind(over);
        Written(step.Destination);
        pending = step.Then;
        Put(() =>
        {
            asm.Bind(slow);
            CallHere(step, 0, back);
            asm.Jump(over);
        });
    }

    /// <summary>
    /// Enters the unit of the block the step's first place names, a cell, with the second as its receiver, in a frame that holds two levels of depth. Its arguments are the places behind those, or as
    /// many of the cells this unit keeps as it was passed itself, which are charged for one by one.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=5DA56B
    // Broiler-Falsified-If: a frame is entered past the stack's limit or the depth given, in another domain than the block's, or with a cell that is no argument
    // Broiler-Human:        PENDING
    private void Through(in UbcCellStep step, bool kept, int back, int slow)
    {
        var deep = asm.Label();
        var places = step.Places!;
        var target = places[0].Cell * layout.Size;
        CompareTag(Rbx, target, layout.EnterTag);
        asm.Jump(X86Condition.NotEqual, slow);
        Deref(Rbx, target, Rax, slow);
        Read64(R9, Rax, UbcBlock.Domain);
        M(0, false, R9, R15, UbcShared.Domain, 0x3B);                   // cmp r9d, [r15+Domain]
        asm.Jump(X86Condition.NotEqual, slow);
        M(0, true, R10, Rbx, FrameBytes, 0x8D);                         // lea r10, [rbx+frame]
        M(0, true, R10, R15, UbcShared.StackLimit, 0x3B);               // cmp r10, [r15+StackLimit]
        asm.Jump(X86Condition.Above, slow);

        if (kept)
        {
            Read32(Rcx, Rbx, UbcCellFrame.Passed);
            asm.Raw(0x81, 0xF9);                                        // cmp ecx, imm32
            asm.Imm32(step.Links);
            asm.Jump(X86Condition.Above, slow);
        }

        M(0, false, 5, R15, UbcShared.Depth, 0x83);                     // sub dword [r15+Depth], 2
        asm.Raw(2);
        asm.Jump(X86Condition.Sign, deep);
        R(true, 5, R9, 0xC1);                                           // shr r9, 32
        asm.Raw(32);
        Write32(R10, UbcCellFrame.Origin, R9);
        Read64(Rdx, Rax, UbcBlock.Row);
        Write64(R10, UbcCellFrame.Row, Rdx);
        Read64(R9, Rdx, UbcUnitRow.First);
        R(true, R10, R9, 0x01);                                         // add r9, r10

        if (kept)
        {
            var next = asm.Label();
            var none = asm.Label();
            Write32(R10, UbcCellFrame.Passed, Rcx);
            M(0, true, Rcx, R15, UbcShared.Owed, 0x01);                 // add [r15+Owed], rcx
            R(false, Rcx, Rcx, 0x85);                                   // test ecx, ecx
            asm.Jump(X86Condition.Equal, none);
            M(0, true, R8, Rbx, step.Slot * layout.Size, 0x8D);         // lea r8, [rbx+kept]
            asm.Bind(next);
            ReadCell(R8, 0);
            WriteCell(R9, 0);
            R(true, 0, R8, 0x83);                                       // add r8, size
            asm.Raw((byte)layout.Size);
            R(true, 0, R9, 0x83);                                       // add r9, size
            asm.Raw((byte)layout.Size);
            asm.Raw(0xFF, 0xC9);                                        // dec ecx
            asm.Jump(X86Condition.NotEqual, next);
            asm.Bind(none);
        }
        else
        {
            WriteImm32(R10, UbcCellFrame.Passed, places.Length - 2);

            for (var argument = 2; argument < places.Length; argument++)
            {
                var (from, offset) = Where(places[argument], Rdx);
                Take(places[argument], from, offset, R9, (argument - 2) * layout.Size);
            }
        }

        var (receiver, at) = Where(places[1], Rdx);
        Take(places[1], receiver, at, R10, UbcCellFrame.Receiver);
        WriteTag(R10, UbcCellFrame.Made, layout.MissingTag);
        asm.Raw(0x4C, 0x8D, 0x1D);                                      // lea r11, [rip+back]
        asm.Relative(back);
        Read64(R8, Rbx, target);
        WriteImm32(R10, UbcCellFrame.From, (int)step.At);
        Read64(Rcx, Rax, UbcBlock.Row);
        Entering(step.Cost, levels: 2);
        asm.Bind(deep);
        M(0, false, 0, R15, UbcShared.Depth, 0x83);                     // add dword [r15+Depth], 2
        asm.Raw(2);
        asm.Jump(slow);
    }

    /// <summary>What stands beside entering a unit: the routine, with the frame's depth given back where it was taken.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E6E374
    // Broiler-Falsified-If: a call the routine makes is one level deeper or less deep than it was
    // Broiler-Human:        PENDING
    private void Entered(in UbcCellStep step, int slow, int deep, int back, int over)
    {
        asm.Bind(deep);
        M(0, false, 0, R15, UbcShared.Depth, 0x83);                 // add dword [r15+Depth], 1
        asm.Raw(1);
        asm.Bind(slow);
        CallHere(step, 0, back);
        asm.Jump(over);
    }

    /// <summary>
    /// The end of entering a unit: what a frame says of its caller and its callee, and the jump. The callee's block is in rax and the reference to it in r8, its row in rcx, the frame in r10 and where
    /// it returns to in r11. It changes r11.
    /// </summary>
    /// <remarks>It is written at every call and not once: the processor foretells where the jump goes by where it stands, and one jump for all of a program's calls is foretold badly.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=B30001
    // Broiler-Falsified-If: a frame begins with a word of the frame that was there before it, or the caller is not given back when it is left
    // Broiler-Human:        PENDING
    private void Entering(int cost, int levels = 1)
    {
        Write64(R10, UbcCellFrame.Back, R11);
        Write64(R10, UbcCellFrame.Before, Rbx);
        Read64(R11, Rax, UbcBlock.Around);
        Write64(R10, UbcCellFrame.Scope, R11);
        Write64(R10, UbcCellFrame.Block, R8);
        WriteImm32(R10, UbcCellFrame.Records, 1);
        WriteImm32(R10, UbcCellFrame.Levels, levels);
        WriteImm32(R10, UbcCellFrame.Beside, 0);
        M(0, true, 0, R15, UbcShared.Owed, 0x83);                       // add qword [r15+Owed], imm8
        asm.Raw((byte)cost);
        R(true, R10, Rbx, 0x89);                                        // mov rbx, r10
        asm.Raw(0xFF, 0x21);                                            // jmp [rcx]
    }

    /// <summary>A place's cell in xmm0, as one piece. It changes rax and xmm1.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=4645DD
    // Broiler-Falsified-If: xmm0 holds another value than the place, or half of one
    // Broiler-Human:        PENDING
    private void Whole(in UbcCellPlace place)
    {
        if (place.Cell == UbcCellPlace.Plain)
        {
            Word(Rax, place.Bits);
            asm.Raw(0x66, 0x48, 0x0F, 0x6E, 0xC0);                      // movq xmm0, rax
            Word(Rax, place.Tag);
            asm.Raw(0x66, 0x48, 0x0F, 0x6E, 0xC8);                      // movq xmm1, rax
            asm.Raw(0x66, 0x0F, 0x6C, 0xC1);                            // punpcklqdq xmm0, xmm1
            held = -1;
        }
        else if (place.Cell >= 0 && numbers.Contains(place.Cell))
        {
            Load(0, place.Cell, 0);
            held = place.Cell;
            M(0x66, false, 0, R15, UbcShared.NumberTag, 0x0F, 0x16);    // movhpd xmm0, [r15+NumberTag]
        }
        else
        {
            var (from, offset) = Where(place, Rax);
            ReadCell(from, offset);
            held = -1;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D7348A
    // Broiler-Falsified-If: a frame returns to another frame's address, or a constructor's answer that is no object is taken
    // Broiler-Human:        PENDING
    private void Leave(in UbcCellPlace place)
    {
        Flush();

        Whole(place);
        var made = asm.Label();
        var go = asm.Label();
        CompareTag(Rbx, UbcCellFrame.Made, layout.MissingTag);
        asm.Jump(X86Condition.NotEqual, made);
        asm.Bind(go);
        Read32(Rcx, Rbx, UbcCellFrame.Levels);
        M(0, false, Rcx, R15, UbcShared.Depth, 0x01);                   // add [r15+Depth], ecx
        Read64(Rcx, Rbx, UbcCellFrame.Back);
        Read64(Rbx, Rbx, UbcCellFrame.Before);
        asm.Raw(0xFF, 0xE1);                                            // jmp rcx
        held = -1;
        Put(() =>
        {
            asm.Bind(made);
            WriteCell(R15, UbcShared.Answer);
            CompareTag(R15, UbcShared.Answer, layout.ObjectTag);
            asm.Jump(X86Condition.Equal, go);
            CompareTag(R15, UbcShared.Answer, layout.EnterTag);
            asm.Jump(X86Condition.AboveOrEqual, go);
            ReadCell(Rbx, UbcCellFrame.Made);
            asm.Jump(go);
        });
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C0DB9A
    // Broiler-Human:        PENDING
    private static ulong Front(UbcCellUnit unit)
    {
        if (unit.Front is not { } front)
        {
            return 0;
        }

        // What is emptied lies around the arguments, or around the variables the ones that are kept are copied to.
        var emptied = front.Kept == 0 ? Emptied(front.First) + Emptied(unit.Cells - front.First - front.Parameters)
            : front.Record >= 0 ? Emptied(front.First)
            : Emptied(front.Into) + Emptied(front.First - front.Into - front.Parameters) + (16UL * (ulong)front.Parameters);
        return 320 + emptied + (16UL * (ulong)System.Math.Clamp(front.Record, 0, WrittenOut)) + (24UL * (ulong)front.Kept);

        static ulong Emptied(int cells) => cells <= WrittenOut ? 8UL * (ulong)System.Math.Max(cells, 0) : 40;
    }

    /// <summary>Writes what stands in front of a unit whose steps were just written, and answers where it is.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2DDA48
    // Broiler-Falsified-If: a routine that may collect is called while a cell of the frame was never written
    // Broiler-Human:        PENDING
    internal int Write(UbcCellFront front)
    {
        var entry = asm.Position;
        var first = front.First * layout.Size;
        var parameters = front.Parameters;
        pending = untested = 0;
        Forget();

        if (front.Kept > 0)
        {
            Keep(front);
        }
        else if (parameters > 0 || front.ExcessRoutine >= 0)
        {
            var other = asm.Label();
            var on = asm.Label();
            Read32(Rcx, Rbx, UbcCellFrame.Passed);
            asm.Raw(0x81, 0xF9);                                        // cmp ecx, imm32
            asm.Imm32(parameters);
            asm.Jump(front.ExcessRoutine >= 0 ? X86Condition.NotEqual : X86Condition.Below, other);
            asm.Bind(on);
            Put(() =>
            {
                var next = asm.Label();
                asm.Bind(other);

                if (front.ExcessRoutine >= 0)
                {
                    asm.Jump(X86Condition.Below, next);
                    Told(front.ExcessRoutine, 0);
                    asm.Jump(on);
                }

                asm.Bind(next);
                asm.Raw(0x89, 0xC8, 0xC1, 0xE0, 0x04);                  // mov eax, ecx; shl eax, 4
                asm.Raw(0xC6, 0x84, 0x03);                              // mov byte [rbx+rax+disp32], imm8
                asm.Imm32(first + layout.Tag);
                asm.Raw(layout.MissingTag);
                asm.Raw(0xFF, 0xC1);                                    // inc ecx
                asm.Raw(0x81, 0xF9);
                asm.Imm32(parameters);
                asm.Jump(X86Condition.Below, next);
                asm.Jump(on);
            });
        }

        if (front.Kept == 0)
        {
            Empty(0, front.First);
            Empty(front.First + parameters, cells);
        }
        else if (front.Record >= 0)
        {
            Empty(0, front.First);
        }
        else
        {
            Empty(0, front.Into);

            for (var parameter = 0; parameter < parameters; parameter++)
            {
                ReadCell(Rbx, first + (parameter * layout.Size));
                WriteCell(Rbx, (front.Into + parameter) * layout.Size);
            }

            Empty(front.Into + parameters, front.First);
        }

        if (front.Record >= 0)
        {
            var slow = asm.Label();
            var on = asm.Label();

            if (front.Record > WrittenOut)
            {
                Told(front.RecordRoutine, 0);
            }
            else
            {
                Allocate(UbcBlock.Slots + (front.Record * layout.Size), slow);
                WriteImm32(R11, UbcBlock.Kind, UbcBlock.Record);
                Read64(Rdx, Rbx, UbcCellFrame.Scope);
                Write64(R11, UbcBlock.Outer, Rdx);
                M(0, true, 0, R11, UbcBlock.Count, 0xC7);               // mov qword [r11+Count], imm32
                asm.Imm32(front.Record);

                for (var slot = 0; slot < front.Record; slot++)
                {
                    if (slot < parameters)
                    {
                        ReadCell(Rbx, first + (slot * layout.Size));
                        WriteCell(R11, UbcBlock.Slots + (slot * layout.Size));
                    }
                    else
                    {
                        WriteTag(R11, UbcBlock.Slots + (slot * layout.Size), layout.EmptyTag);
                    }
                }

                Refer();
                Write64(Rbx, UbcCellFrame.Scope, R9);
                asm.Bind(on);
                Put(() =>
                {
                    asm.Bind(slow);
                    Told(front.RecordRoutine, 0);
                    asm.Jump(on);
                });
            }
        }

        if (front.OwnReceiver)
        {
            // The generation was compared when the unit was entered, and the block is this frame's to keep.
            Read64(Rax, Rbx, UbcCellFrame.Block);
            R(true, 5, Rax, 0xC1);                                      // shr rax, AddressShift
            asm.Raw(UbcBlock.AddressShift);
            R(true, 4, Rax, 0xC1);                                      // shl rax, 4
            asm.Raw(4);
            ReadCell(Rax, UbcBlock.Own);
            WriteCell(Rbx, UbcCellFrame.Receiver);
        }
        else if (front.ReceiverRoutine >= 0)
        {
            var plain = asm.Label();
            var on = asm.Label();
            CompareTag(Rbx, UbcCellFrame.Receiver, layout.EnterTag);
            asm.Jump(X86Condition.Below, plain);
            asm.Bind(on);
            Put(() =>
            {
                var routine = asm.Label();
                asm.Bind(plain);
                CompareTag(Rbx, UbcCellFrame.Receiver, layout.NoReceiverTag);
                asm.Jump(X86Condition.Above, routine);
                ReadCell(R15, UbcShared.Receiver);
                WriteCell(Rbx, UbcCellFrame.Receiver);
                asm.Jump(on);
                asm.Bind(routine);
                CompareTag(Rbx, UbcCellFrame.Receiver, layout.ObjectTag);
                asm.Jump(X86Condition.Equal, on);
                Told(front.ReceiverRoutine, 0);
                asm.Jump(on);
            });
        }

        asm.Jump(labels[front.Step]);

        for (var stub = 0; stub < stubs.Count; stub++)
        {
            Write(stubs[stub]);
        }

        stubs.Clear();
        return entry;
    }

    // The unit's caller wrote what it passed where the unit keeps it: those cells it wrote nothing to have the missing value, and what is past them all the routine keeps elsewhere.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=EB9E5C
    // Broiler-Falsified-If: a cell the unit keeps an argument in is left as it was found, or an argument past them is lost
    // Broiler-Human:        PENDING
    private void Keep(UbcCellFront front)
    {
        var excess = asm.Label();
        var on = asm.Label();
        Read32(Rcx, Rbx, UbcCellFrame.Passed);
        asm.Raw(0x81, 0xF9);                                            // cmp ecx, imm32
        asm.Imm32(front.Kept);
        asm.Jump(X86Condition.Above, excess);

        for (var cell = front.Kept - 1; cell >= 0; cell--)
        {
            asm.Raw(0x83, 0xF9, (byte)cell);                            // cmp ecx, imm8
            asm.Jump(X86Condition.Above, on);
            WriteTag(Rbx, (front.First + cell) * layout.Size, layout.MissingTag);
        }

        asm.Bind(on);
        Put(() =>
        {
            asm.Bind(excess);
            Told(front.ExcessRoutine, 0);
            asm.Jump(on);
        });
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=3A7CD8
    // Broiler-Falsified-If: the number is written after the unit has been given something else for its arguments
    // Broiler-Human:        PENDING
    private void HowMany(UbcCellStep step)
    {
        var slow = asm.Label();
        CompareTag(Rbx, step.Left * layout.Size, step.Tag);
        asm.Jump(X86Condition.NotEqual, slow);
        Read32(Rdx, Rbx, UbcCellFrame.Passed);
        asm.Raw(0xF2, 0x48, 0x0F, 0x2A, 0xC2);                          // cvtsi2sd xmm0, rdx
        Store(step.Destination);
        Beside(step, slow);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=1A4F38
    // Broiler-Falsified-If: a cell is read that is none of those the unit keeps, or that nothing was passed for
    // Broiler-Human:        PENDING
    private void Argument(UbcCellStep step)
    {
        var slow = asm.Label();
        CompareTag(Rbx, step.Left * layout.Size, step.Tag);
        asm.Jump(X86Condition.NotEqual, slow);
        Index(step.Places![0], slow);
        M(0, false, Rdx, Rbx, UbcCellFrame.Passed, 0x3B);               // cmp edx, [rbx+Passed]
        asm.Jump(X86Condition.AboveOrEqual, slow);
        asm.Raw(0x81, 0xFA);                                            // cmp edx, imm32
        asm.Imm32(step.Links);
        asm.Jump(X86Condition.AboveOrEqual, slow);
        asm.Raw(0x48, 0xC1, 0xE2, 0x04);                                // shl rdx, 4
        R(true, Rbx, Rdx, 0x01);                                        // add rdx, rbx
        ReadCell(Rdx, step.Slot * layout.Size);
        WriteCell(Rbx, step.Destination * layout.Size);
        Written(step.Destination);
        Beside(step, slow);
    }

    /// <summary>Calls a routine of a front, which answers one or leaves.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=74314A
    // Broiler-Human:        PENDING
    private void Told(int routine, long at)
    {
        Call(new UbcCellStep { Routine = routine, At = at }, 0);
    }

    /// <summary>Empties the cells of the frame from one up to another.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=AD6104
    // Broiler-Falsified-If: a cell between the two is left as it was found
    // Broiler-Human:        PENDING
    private void Empty(int from, int to)
    {
        if (to - from <= WrittenOut)
        {
            for (var cell = from; cell < to; cell++)
            {
                WriteTag(Rbx, cell * layout.Size, layout.EmptyTag);
            }

            return;
        }

        var next = asm.Label();
        M(0, true, Rax, Rbx, from * layout.Size, 0x8D);                 // lea rax, [rbx+from]
        asm.Raw(0xBA);                                                  // mov edx, imm32
        asm.Imm32(to - from);
        asm.Bind(next);
        WriteTag(Rax, 0, layout.EmptyTag);
        asm.Raw(0x48, 0x83, 0xC0, (byte)layout.Size);                   // add rax, size
        asm.Raw(0xFF, 0xCA);                                            // dec edx
        asm.Jump(X86Condition.NotEqual, next);
    }
}
