// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   36
// Annotated:        36/36
// Exempt:           11
// Human-reviewed:   0/36
// IP risk:          Low
// Security risk:    Critical
// Criteria:         20/20
// Resource impact:  2/10 max
// Unverified:       36
//
// GENERATED - DO NOT EDIT MANUALLY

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
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=28193C
    // Broiler-Human:        PENDING
    private const int DebtThreshold = 1024;

    // The longest call out of emitted code with what decides where it goes on, and what jumps to it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=69F8AF
    // Broiler-Human:        PENDING
    private const ulong Stub = 104;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6EC938
    // Broiler-Human:        PENDING
    private const int Rax = 0, Rcx = 1, Rbx = 3, R12Call = 2;

    private readonly X86Assembler asm;
    private readonly UbcCellLayout layout;
    private readonly bool windows;
    private readonly int settle;

    // Where a call out goes on for any answer but the ones its step knows: at the address, or out.
    private readonly int again;

    private readonly List<System.Action> stubs = [];
    private readonly HashSet<int> numbers = [];
    private int[] labels = [];
    private int held = -1;
    private int pending;
    private int untested;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A29690
    // Broiler-Human:        PENDING
    internal X86CellEmitter(X86Assembler asm, IUbcCellSource source, bool windows, int leave)
    {
        this.asm = asm;
        this.windows = windows;
        layout = source.CellShape;
        settle = source.SettleRoutine;
        this.leave = leave;
        making = asm.Label();
        noting = asm.Label();
        uniting = asm.Label();
        matching = asm.Label();

        for (var act = 0; act < acts.Length; act++)
        {
            acts[act] = asm.Label();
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=7C0094
    // Broiler-Human:        PENDING
    internal static ulong Bound(UbcCellUnit unit)
    {
        var bound = 0UL;

        foreach (ref readonly var step in unit.Steps.AsSpan())
        {
            // A flush, and for a jump the test of what has run up.
            bound += 8 + (step.Target >= 0 ? 24 + Stub : 0) + step.Kind switch
            {
                UbcCellKind.None => 0UL,
                UbcCellKind.Plain => 32,
                UbcCellKind.Copy => 24,
                UbcCellKind.Compute => step.Operation == UbcCellOperation.Remainder ? 176 + Stub : 112 + Stub,
                UbcCellKind.CompareJump => 208 + Stub,
                UbcCellKind.Compare => 224 + Stub,
                UbcCellKind.TestJump => 104 + Stub,
                UbcCellKind.Test => 144 + Stub,
                UbcCellKind.TagJump => 24,
                UbcCellKind.IsTag => 56,
                UbcCellKind.NoneJump or UbcCellKind.IsNone => 80 + Stub,
                UbcCellKind.Jump => 8,
                UbcCellKind.Guard => 16 + Stub,
                UbcCellKind.Fetch => PlaceBytes,
                UbcCellKind.Reach => (LinkBytes * ((ulong)step.Links + 1)) + 48 + Stub,
                UbcCellKind.Put => (LinkBytes * ((ulong)step.Links + 1)) + 48 + PlaceBytes + Stub,
                UbcCellKind.Enter => (step.Act == UbcCellAct.None ? 0 : ActBytes) + EnterBytes + (PlaceBytes * (ulong)step.Places!.Length) + Stub,
                UbcCellKind.Leave => LeaveBytes + PlaceBytes,
                UbcCellKind.Field or UbcCellKind.SetField or UbcCellKind.Element or UbcCellKind.SetElement or UbcCellKind.Make or UbcCellKind.MakeEntered => LaidBytes + Stub,
                UbcCellKind.MakeListed => LaidBytes + (PlaceBytes * (ulong)step.Places!.Length) + Stub,
                UbcCellKind.Construct => LaidBytes + EnterBytes + (PlaceBytes * (ulong)step.Places!.Length) + Stub,
                _ => Stub,
            };
        }

        // A run with no jump in it is tested each time it has cost the threshold.
        return bound + ((24 + Stub) * ((ulong)unit.Steps.Length / 8)) + Front(unit);
    }

    /// <summary>Writes the unit, and answers per step the offset execution may arrive at it, or minus one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=54B6FC
    // Broiler-Falsified-If: a step something may arrive at relies on what the step before it left
    // Broiler-Human:        PENDING
    internal int[] Write(UbcCellUnit unit)
    {
        cells = unit.Cells;
        var steps = unit.Steps;
        var entries = new int[steps.Length];
        var targeted = new bool[steps.Length];
        labels = new int[steps.Length + 1];
        System.Array.Fill(entries, -1);
        Forget();
        pending = untested = 0;

        for (var index = 0; index < labels.Length; index++)
        {
            labels[index] = asm.Label();
        }

        foreach (ref readonly var step in steps.AsSpan())
        {
            if (step.Target >= 0)
            {
                targeted[step.Target] = true;
            }
        }

        for (var index = 0; index < steps.Length; index++)
        {
            ref readonly var step = ref steps.ItemRef(index);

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

            pending += step.Fuel;
            untested += step.Fuel + step.Then;
            Step(in step, labels[index + 1]);
        }

        // Nothing falls off a unit's end; what would is a defect the processor reports.
        asm.Bind(labels[steps.Length]);
        asm.Raw(0x0F, 0x0B);                                            // ud2

        for (var stub = 0; stub < stubs.Count; stub++)
        {
            stubs[stub]();
        }

        stubs.Clear();
        return entries;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=2DD2E6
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
                asm.Jump(step.Sense ? X86Condition.Equal : X86Condition.NotEqual, labels[step.Target]);
                return;

            case UbcCellKind.IsTag:
                At(7, step.Left, layout.Tag, 0x80);                     // cmp byte [tag], imm8
                asm.Raw(step.Tag);
                asm.Raw(0x0F, step.Sense ? (byte)0x94 : (byte)0x95, 0xC0); // sete | setne al
                Truth(step.Destination);
                return;

            case UbcCellKind.Jump:
                Flush();
                asm.Jump(labels[step.Target]);
                return;

            case UbcCellKind.Guard:
                {
                    var missing = asm.Label();
                    At(7, step.Left, layout.Tag, 0x80);                 // cmp byte [tag], imm8
                    asm.Raw(step.Tag);
                    asm.Jump(X86Condition.Equal, missing);
                    var owed = pending;
                    stubs.Add(() =>
                    {
                        asm.Bind(missing);
                        Call(copy, owed, -1);
                        asm.Jump(again);
                    });
                    return;
                }

            case UbcCellKind.Call:
                // A routine that entered a frame has it return to where its answer is taken, and goes on there.
                var back = step.Continues ? asm.Label() : -1;
                Call(copy, pending, back);
                pending = 0;
                Written(step.Destination);

                if (step.Ends)
                {
                    asm.Jump(again);
                    return;
                }

                Answered(copy, labels);

                if (step.Continues)
                {
                    var on = asm.Label();
                    asm.Bind(on);
                    stubs.Add(() =>
                    {
                        asm.Bind(back);
                        WriteCell(Rbx, copy.Destination * layout.Size);
                        asm.Jump(on);
                    });
                }

                pending = step.Then;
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

    // ---- calls and fuel ----------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8135F8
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

    /// <summary>Has what has run up charged when it has passed the threshold.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=43A72E
    // Broiler-Falsified-If: a loop goes round without its fuel being tested
    // Broiler-Human:        PENDING
    private void Test()
    {
        Flush();
        untested = 0;
        var over = asm.Label();
        var back = asm.Label();
        asm.Raw(0x49, 0x81, 0xFD);                                      // cmp r13, imm32
        asm.Imm32(DebtThreshold);
        asm.Jump(X86Condition.GreaterOrEqual, over);
        asm.Bind(back);
        held = -1;
        stubs.Add(() =>
        {
            asm.Bind(over);
            Call(new UbcCellStep { Routine = settle }, 0, -1);
            asm.Raw(0x48, 0x83, 0xF8, 0x01);                            // cmp rax, 1
            asm.Jump(X86Condition.NotEqual, again);
            asm.Jump(back);
        });
    }

    /// <summary>Calls the step's routine with the fuel run up and <paramref name="owed"/> more.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=0ED4F3
    // Broiler-Falsified-If: a register the convention does not keep is live across the call
    // Broiler-Human:        PENDING
    private void Call(UbcCellStep step, int owed, int after)
    {
        asm.Context(Rbx, UbcCellContext.Cells * 8, 0x49, 0x89);         // mov [r12+Cells], rbx
        asm.Raw(windows ? [0x49, 0x8D, 0x8D] : [0x49, 0x8D, 0xBD]);     // lea rcx | rdi, [r13+disp32]
        asm.Imm32(owed);
        Word(windows ? 2 : 6, (ulong)step.At);
        Word(windows ? 8 : 2, (ulong)step.Operands);

        if (step.Continues && after >= 0)
        {
            asm.Raw(windows ? [0x4C, 0x8D, 0x0D] : [0x48, 0x8D, 0x0D]); // lea r9 | rcx, [rip+after]
            asm.Relative(after);
        }

        asm.Context(R12Call, (UbcCellContext.FirstRoutine + step.Routine) * 8, 0x41, 0xFF); // call [r12+routine]
        asm.Raw(0x45, 0x31, 0xED);                                      // xor r13d, r13d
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F6D62F
    // Broiler-Falsified-If: an answer that is an address or zero falls through
    // Broiler-Human:        PENDING
    private void Answered(UbcCellStep step, int[] steps)
    {
        if (step.Target >= 0)
        {
            var on = asm.Label();
            asm.Raw(0x48, 0x83, 0xF8, 0x02);                            // cmp rax, 2
            asm.Jump(X86Condition.NotEqual, on);

            if (step.Then != 0)
            {
                asm.Raw(0x41, 0xBD);                                    // mov r13d, imm32
                asm.Imm32(step.Then);
            }

            asm.Jump(steps[step.Target]);
            asm.Bind(on);
        }

        asm.Raw(0x48, 0x83, 0xF8, 0x01);                                // cmp rax, 1
        asm.Jump(X86Condition.NotEqual, again);
    }

    /// <summary>
    /// Stands the step's routine beside it, reached by <paramref name="slow"/>: it goes on where the step does, with the fuel that
    /// is counted after that place taken off.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=ED7C41
    // Broiler-Falsified-If: the fuel the routine was told is counted again
    // Broiler-Human:        PENDING
    private void Beside(UbcCellStep step, int slow)
    {
        var after = asm.Label();
        asm.Bind(after);
        var owed = pending;
        held = -1;
        stubs.Add(() =>
        {
            asm.Bind(slow);
            Call(step, owed, -1);
            asm.Raw(0x48, 0x83, 0xF8, 0x01);                            // cmp rax, 1
            asm.Jump(X86Condition.NotEqual, again);
            asm.Raw(0x49, 0xC7, 0xC5);                                  // mov r13, imm32
            asm.Imm32(-owed);
            asm.Jump(after);
        });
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=42FF61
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
                asm.Raw(0x4D, 0x8D, 0xAD);                              // lea r13, [r13+disp32], which leaves the flags
                asm.Imm32(step.Then);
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B24675
    // Broiler-Falsified-If: two values are taken for the same that are not, or the other way round
    // Broiler-Human:        PENDING
    private int Same(UbcCellStep step, int unlike, int same, int other)
    {
        var entry = asm.Label();
        stubs.Add(() =>
        {
            var routine = asm.Label();
            asm.Bind(unlike);

            if (step.Left != UbcCellStep.Immediate && step.Right != UbcCellStep.Immediate)
            {
                Alike(step, routine);

                if (step.Then != 0 && step.Kind == UbcCellKind.CompareJump)
                {
                    asm.Raw(0x4D, 0x8D, 0xAD);                          // lea r13, [r13+disp32], which leaves the flags
                    asm.Imm32(step.Then);
                }

                asm.Jump(X86Condition.Equal, same);
                asm.Jump(other);
            }

            asm.Bind(routine);
            asm.Jump(entry);
        });
        return entry;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=E2DBFB
    // Broiler-Falsified-If: as above, or the truth is written the wrong way round
    // Broiler-Human:        PENDING
    private int SameValue(UbcCellStep step, int unlike, int written, bool sense)
    {
        var entry = asm.Label();
        stubs.Add(() =>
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
        });
        return entry;
    }

    /// <summary>
    /// Sets the flags to equal if the two cells hold one block or the same text, and to not equal if they hold two texts that differ, or one a block and the other a value that is none. It
    /// changes rax, rcx, rdx and r8 to r10.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F2321F
    // Broiler-Falsified-If: the flags say anything of two other values
    // Broiler-Human:        PENDING
    private void Alike(in UbcCellStep step, int routine)
    {
        var first = asm.Label();
        var second = asm.Label();
        var done = asm.Label();
        var texts = asm.Label();
        At(Rax, step.Left, layout.Tag, 0x0F, 0xB6);                     // movzx eax, byte [tag]
        At(Rcx, step.Right, layout.Tag, 0x0F, 0xB6);                    // movzx ecx, byte [tag]
        asm.Raw(0x3C, layout.EnterTag);                                 // cmp al, imm8
        asm.Jump(X86Condition.Below, first);
        asm.Raw(0x80, 0xF9, layout.EnterTag);                           // cmp cl, imm8
        asm.Jump(X86Condition.Below, second);
        At(Rax, step.Left, layout.Number, 0x48, 0x8B);                  // mov rax, [word]
        At(Rax, step.Right, layout.Number, 0x48, 0x3B);                 // cmp rax, [word]
        asm.Jump(done);
        asm.Bind(first);
        asm.Raw(0x80, 0xF9, layout.EnterTag);
        asm.Jump(X86Condition.Below, texts);
        asm.Raw(0x88, 0xC1);                                            // mov cl, al
        asm.Bind(second);
        asm.Raw(0x80, 0xF9, layout.NoReceiverTag);                      // cmp cl, imm8
        asm.Jump(X86Condition.Above, routine);
        asm.Raw(0x48, 0x85, 0xE4);                                      // test rsp, rsp: not equal
        asm.Jump(done);
        asm.Bind(texts);
        asm.Raw(0x38, 0xC8);                                            // cmp al, cl
        asm.Jump(X86Condition.NotEqual, routine);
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6F106E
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
                asm.Raw(0x4D, 0x8D, 0xAD);                              // lea r13, [r13+disp32], which leaves the flags
                asm.Imm32(step.Then);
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=944D3C
    // Broiler-Falsified-If: the routine's answer goes the way of the other one
    // Broiler-Human:        PENDING
    private void BesideJump(UbcCellStep step, int slow, int next)
    {
        var steps = labels;
        stubs.Add(() =>
        {
            asm.Bind(slow);
            Call(step, 0, -1);
            Answered(step, steps);

            if (step.Then != 0)
            {
                asm.Raw(0x41, 0xBD);                                    // mov r13d, imm32
                asm.Imm32(step.Then);
            }

            asm.Jump(next);
        });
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=8ABE19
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
            asm.Jump(X86Condition.Below, untrue);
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
                else
                {
                    stubs.Add(() =>
                    {
                        asm.Bind(untrue);
                        asm.Jump(target);
                    });
                }

                BesideJump(step, Holds(slow, step.Sense ? target : next, asm.Label()), next);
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
            Beside(step, Holds(slow, truth, asm.Label()));
            stubs.Add(() =>
            {
                asm.Bind(truth);
                asm.Raw(0xB0, step.Sense ? (byte)1 : (byte)0);          // mov al, imm8
                asm.Jump(turned);
            });
        }
    }

    /// <summary>Has the value whose tag is in al go to <paramref name="truth"/> if it is a block, which is always true, and on to where the label answered is bound if it is not.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B9B7E1
    // Broiler-Falsified-If: a value that is not a block is taken for true
    // Broiler-Human:        PENDING
    private int Holds(int slow, int truth, int routine)
    {
        stubs.Add(() =>
        {
            asm.Bind(slow);
            asm.Raw(0x3C, layout.EnterTag);                             // cmp al, imm8
            asm.Jump(X86Condition.AboveOrEqual, truth);
            asm.Jump(routine);
        });
        return routine;
    }
}
