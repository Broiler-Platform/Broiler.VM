// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   71
// Annotated:        71/71
// Exempt:           9
// Human-reviewed:   0/71
// IP risk:          Low
// Security risk:    Critical
// Criteria:         29/29
// Resource impact:  3/10 max
// Unverified:       71
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Broiler.ECMAScript.Numbers;
using Broiler.VM.Profile.JavaScript.Format;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7BBE7E
// Broiler-Human:        PENDING
internal sealed partial class JsEngine
{
    /// <summary>Runs kept for the entries to come: one stands for each time native code is entered inside itself.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=0FC3EE
    // Broiler-Human:        PENDING
    private readonly Stack<JsCellRun> cellRuns = new();

    /// <summary>Runs an activation whose unit is written over cells from where it stands to its end, and the guest functions it calls.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=110FD2
    // Broiler-Falsified-If: it returns with a frame above the activation still standing, or fuel run up and not charged
    // Broiler-Human:        PENDING
    internal void RunCells(JsNativeActivation act)
    {
        if (!cellRuns.TryPop(out var run))
        {
            run = new JsCellRun(this);
        }

        run.Begin(act);

        try
        {
            JsCellRoutines.Run(run, universalRunner!, run.At(act, act.Pc));

            if (run.Failure is { } failure)
            {
                // Thrown anew and not with its trace kept: runs nest, and a trace that grows by every level makes
                // unwinding cost the square of the depth.
                throw failure;
            }

            Settle();
        }
        finally
        {
            run.End();
            cellRuns.Push(run);
        }
    }

    /// <summary>Whether a program with machine code over cells may run here: a value lies as the code was written for, or it has none.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=152AF7
    // Broiler-Falsified-If: a program runs whose code reads a value where this process does not keep it
    // Broiler-Human:        PENDING
    internal static bool CellsLie(JsProgram program, IUbcUnitRunner runner) =>
        program.Universal!.Entry(runner) == 0 || JsValue.Lies(JsUniversalState.ValueLayout);

    /// <summary>Whether <paramref name="unit"/> of a program is run by its cells, which this form then emitted.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=70BD71
    // Broiler-Human:        PENDING
    internal JsCellUnit? CellsOf(JsProgram program, int unit) =>
        OverCells && program.Universal is { } universal && universal.Entry(universalRunner!) != 0 ? universal.Cells(unit) : null;

    /// <summary>
    /// Moves the bindings the caller made a record of into the cells of a unit that has no record of its own, before its first
    /// instruction runs.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D91118
    // Broiler-Falsified-If: a parameter's value is not in the cell its unit reads it from, or the record's own scope is still counted
    // Broiler-Human:        PENDING
    private static void Flatten(JsNativeActivation act, JsCellUnit cells)
    {
        if (!cells.Flat)
        {
            return;
        }

        var record = act.Scopes[0];
        var slots = record.Slots;

        for (var slot = 0; slot < slots.Length; slot++)
        {
            act.Stack[cells.Bindings + slot] = slots[slot];
        }

        act.Scopes[0] = record.Parent!;
    }

    /// <summary>
    /// Goes on over cells from an instruction the form's loop handed over, which it has charged and counted: the
    /// untyped half of a function whose typed half does not fit its arguments.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=C13AE7
    // Broiler-Falsified-If: the instruction handed over is charged or counted twice
    // Broiler-Human:        PENDING
    internal void GoOnOverCells(JsNativeActivation act, JsCellUnit cells, int pc)
    {
        owed--;
        counts?.TakeBackRoutine(act.Code[pc]);
        act.Pc = pc;
        Flatten(act, cells);
        RunCells(act);
    }

    /// <summary>One operation on two numbers or two big integers, whatever the operands are: what the dispatch body does for the instruction.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=EB2F43
    // Broiler-Human:        PENDING
    internal JsValue Arithmetic(JsOpcode opcode, JsValue leftValue, JsValue rightValue)
    {
        var left = ToNumeric(leftValue);
        var right = ToNumeric(rightValue);

        if (!left.IsNumber || !right.IsNumber)
        {
            return BigIntBinary(opcode, left, right);
        }

        var a = left.AsNumber();
        var b = right.AsNumber();
        return JsValue.Number(opcode switch
        {
            JsOpcode.Subtract => a - b,
            JsOpcode.Multiply => a * b,
            JsOpcode.Divide => a / b,
            JsOpcode.Remainder => a % b,
            _ => MathKernels.Power(a, b),
        });
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=794602
    // Broiler-Human:        PENDING
    internal JsValue Negated(JsValue value)
    {
        var numeric = ToNumeric(value);
        return numeric.IsNumber ? JsValue.Number(-numeric.AsNumber()) : BigIntResult(JsBigInt.Negate(numeric.AsBigInt(), WorkCharge));
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=F696B2
    // Broiler-Human:        PENDING
    internal JsValue Inverted(JsValue value)
    {
        var numeric = ToNumeric(value);
        return numeric.IsNumber
            ? JsValue.Number(~IntegerConversions.ToInt32(numeric.AsNumber()))
            : BigIntResult(JsBigInt.BitwiseNot(numeric.AsBigInt(), WorkCharge));
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=32CC69
    // Broiler-Human:        PENDING
    internal bool Contains(JsValue key, JsValue subject)
    {
        if (!subject.IsObject)
        {
            ThrowTypeError("Cannot use 'in' operator to search for a key");
        }

        var tested = ToPropertyKeyValue(key);
        return tested.IsSymbol ? HasSymbol(subject.AsObject(), tested.AsSymbol()) : HasProperty(subject.AsObject(), tested.AsString());
    }

    /// <summary>Puts a suspended frame back into its activation: the value or the throw it is resumed with, and where that goes on.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=905FA3
    // Broiler-Falsified-If: a frame goes on anywhere but after the instruction it left at, or at the handler around that
    // Broiler-Human:        PENDING
    private void Resume(JsNativeActivation act, JsFrame frame)
    {
        act.Stack = frame.Stack;
        act.Scopes = frame.Scopes;
        act.Sp = frame.Sp;
        act.Pc = frame.Pc;

        // One that has not begun has nothing to be resumed with, and a `yield*` asks for it itself.
        if (!frame.Started || frame.Delegating)
        {
            return;
        }

        var sent = frame.ResumeValue;

        switch (frame.ResumeMode)
        {
            case JsResumeMode.Next:
                act.Stack[act.Sp++] = sent;
                act.Pc = frame.After;
                return;

            case JsResumeMode.Throw:
                var thrown = new JsThrow(sent, Render(sent));

                if (!TryLand(act, act.Pc, thrown))
                {
                    throw thrown;
                }

                act.Landed = false;
                return;

            default:
                var forced = new JsReturnSignal(sent);

                if (!TryLand(act, forced))
                {
                    throw forced;
                }

                return;
        }
    }

    /// <summary>Goes on at the innermost <c>finally</c> around where <paramref name="act"/> stands, with what it then leaves with; false when there is none.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=AB0B25
    // Broiler-Falsified-If: a finally that does not cover the offset runs, or one that does is passed over
    // Broiler-Human:        PENDING
    private static bool TryLand(JsNativeActivation act, JsReturnSignal forced)
    {
        if (!TryFindFinally(act.Program, act.UnitIndex, act.Pc, out var finaliser))
        {
            return false;
        }

        var (sp, pc) = (act.Sp, act.Pc);
        Land(act.Scopes, act.Stack, ref sp, ref pc, finaliser, JsValue.Object(new JsForcedReturn(forced.Value)));
        (act.Sp, act.Pc) = (sp, pc);
        return true;
    }

    /// <summary>One stay in cell code: the activations it runs, and what its routines do.</summary>
    /// <remarks>
    /// <para>
    /// <b>Every member below that is a routine does one instruction's work</b>, by the same calls the loop of the bytecode form
    /// makes for it. A routine reads its operands where they stand, in their order, and writes its answer last, so one that
    /// throws has changed no cell.
    /// </para>
    /// <para>
    /// <b>A throw is caught where it was raised</b>, in the entry point that called the routine: the handler is found here, the
    /// frames above it are left, and its address is the answer. Nothing crosses emitted code.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=73C6BE
    // Broiler-Falsified-If: a cell is read whose value is a number as if it still had the reference that lies in it, a frame is left standing, or an answer is an address of another activation's unit
    // Broiler-Human:        PENDING
    internal sealed partial class JsCellRun(JsEngine engine)
    {
        private readonly UbcInstructionCounts? counts = engine.counts;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E0BFDC
        // Broiler-Human:        PENDING
        private const long Unsure = 16;

        private JsNativeActivation root = null!;
        private JsNativeActivation top = null!;

        /// <summary>What emitted code reads through its register.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=9FB7C3
        // Broiler-Falsified-If: it may move
        // Broiler-Human:        PENDING
        internal long[] Context { get; } = JsCellRoutines.Table();

        /// <summary>What a routine threw that no frame of this run handles.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=FECA7B
        // Broiler-Human:        PENDING
        internal Exception? Failure { get; private set; }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=253E70
        // Broiler-Human:        PENDING
        internal void Begin(JsNativeActivation act)
        {
            root = top = act;
            Failure = null;
            ahead = 0;
            Context[UbcCellContext.Entry] = act.Program.Universal!.Entry(engine.universalRunner!);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=0CF4DA
        // Broiler-Human:        PENDING
        internal void End()
        {
            while (!ReferenceEquals(top, root))
            {
                top = engine.Pop(top);
            }

            root = top = null!;
            Failure = null;
        }

        /// <summary>The address an activation goes on at, with its cells in the context.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=A33B20
        // Broiler-Falsified-If: the context holds another activation's cells than the address's unit reads
        // Broiler-Human:        PENDING
        internal nint At(JsNativeActivation act, int pc)
        {
            Context[UbcCellContext.Cells] = act.CellAddress;
            var address = act.Program.Universal!.AddressOf(engine.universalRunner!, act.UnitIndex, pc);
            return address != 0 ? address : throw new JsAbort(JsAbortKind.InternalDefect, "a native unit has no address for an instruction something arrived at");
        }

        /// <summary>Takes a throw: the address of its handler, or zero when the run is over by it.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=4EB979
        // Broiler-Falsified-If: a handler of a frame below is found before one of a frame above
        // Broiler-Human:        PENDING
        internal nint Raise(Exception raised)
        {
            try
            {
                if (ahead != 0)
                {
                    // None of it ran.
                    engine.owed -= ahead;
                    counts?.CountEmitted(unchecked((ulong)-(long)ahead));
                    ahead = 0;
                }

                if (raised is JsThrow thrown && engine.Handled(root, top))
                {
                    while (!TryLand(top, top.Pc, thrown))
                    {
                        top = engine.Pop(top);
                    }

                    top.Landed = false;
                    return At(top, top.Pc);
                }

                // Only a frame that suspends is left this way, and it is the run's own: nobody else's `finally` is asked.
                if (raised is JsReturnSignal forced && TryLand(top, forced))
                {
                    return At(top, top.Pc);
                }
            }
            catch (Exception failure)
            {
                raised = failure;
            }

            Failure = raised;
            return 0;
        }

        // ---- what every routine begins with ------------------------------------------------------------

        /// <summary>Takes over the fuel run up before the instruction at <paramref name="pc"/> and with it.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B2ABF9
        // Broiler-Falsified-If: fuel is dropped, or an instruction is counted twice
        // Broiler-Human:        PENDING
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private JsNativeActivation Arrive(long fuel, int pc)
        {
            var act = top;
            act.Pc = pc;
            engine.owed += fuel;

            if (counts is not null)
            {
                counts.CountEmitted((ulong)fuel);
                Done(act, pc);
            }

            if (engine.owed >= OwedMost + Unsure)
            {
                // A few are held back: a load that throws takes back what was counted after it.
                engine.owed -= Unsure;
                engine.Settle();
                engine.owed = Unsure;
            }

            return act;
        }

        /// <summary>Counts an instruction as a routine's and not emitted code's.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=EF02D5
        // Broiler-Human:        PENDING
        private void Done(JsNativeActivation act, int pc)
        {
            if (counts is not null)
            {
                counts.CountEmitted(unchecked((ulong)-1L));
                counts.CountRoutine(true, act.Code[pc]);
            }
        }

        // ---- operands ----------------------------------------------------------------------------------

        /// <summary>The value at a place.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=BC8473
        // Broiler-Falsified-If: a value comes out of it with a reference its tag says means nothing
        // Broiler-Human:        PENDING
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private JsValue Read(JsNativeActivation act, int place) => place >= 0 ? act.Stack[place].Sound() : Elsewhere(act, place);

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=9A413E
        // Broiler-Falsified-If: a load is made that is not the one its place stands for
        // Broiler-Human:        PENDING
        private JsValue Elsewhere(JsNativeActivation act, int place)
        {
            switch (JsPlace.KindOf(place))
            {
                case JsPlace.Undefined: return JsValue.Undefined;
                case JsPlace.Null: return JsValue.Null;
                case JsPlace.True: return JsValue.True;
                case JsPlace.False: return JsValue.False;
                case JsPlace.This: return act.ThisValue;
                case JsPlace.Constant: return act.Program.Constants[JsPlace.PayloadOf(place)];
            }

            // Until the load is made, neither the instruction it is for nor anything between the two has run.
            var pc = act.Pc;
            ref readonly var load = ref act.Cells!.Loads[JsPlace.PayloadOf(place)];
            ahead = load.Ahead;
            act.Pc = load.Pc;
            Done(act, load.Pc);
            JsValue value;

            switch (load.Kind)
            {
                case JsCellLoadKind.Scoped:
                    value = Record(act, in load) is { } slots ? slots[load.Slot] : default;
                    break;

                case JsCellLoadKind.This:
                    value = act.ThisBinding is { } cell ? cell.Value : act.ThisValue;
                    break;

                default:
                    value = engine.GetGlobal(act.Program, load.Pc, act.Program.Names[load.Slot], load.Kind == JsCellLoadKind.GlobalOrUndefined);
                    break;
            }

            if (value.IsEmpty)
            {
                Refuse(act, in load);
            }

            act.Pc = pc;
            ahead = 0;
            return value;
        }

        // While an operand is loaded, the fuel counted for what comes after the load.
        private int ahead;

        /// <summary>The slots a load or a store names, or null.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=05A8E2
        // Broiler-Falsified-If: a slot past the record's end is answered
        // Broiler-Human:        PENDING
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static JsValue[]? Record(JsNativeActivation act, in JsCellLoad load) =>
            Outward(act.Scopes[^1], load.Outward) is { } record && load.Slot < record.Slots.Length ? record.Slots : null;

        /// <summary>Says what is wrong with a binding that has no value, in the dispatch body's words.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=8D1FBA
        // Broiler-Human:        PENDING
        private void Refuse(JsNativeActivation act, in JsCellLoad load)
        {
            if (load.Kind == JsCellLoadKind.This && act.ThisBinding is { } cell)
            {
                _ = engine.ThisBinding(cell);
            }

            if (load.Kind == JsCellLoadKind.Scoped && Record(act, in load) is null)
            {
                throw new JsAbort(JsAbortKind.InternalDefect, "a scoped load names a record or a slot that is not there");
            }

            engine.ThrowReferenceError("Cannot access a binding before initialisation");
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7AE5E4
        // Broiler-Human:        PENDING
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static nint Write(JsNativeActivation act, long at, JsValue value)
        {
            JsValue.Put(ref act.Stack[(int)(at >> 32)], in value);
            return 1;
        }

        /// <summary>Writes a truth, or its opposite, or answers which of the two ways a jump goes.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=16DC22
        // Broiler-Falsified-If: a jump goes the other way than the truth says, or the opposite is written
        // Broiler-Human:        PENDING
        private static nint Answer(JsNativeActivation act, long at, bool truth)
        {
            var cell = (int)(at >> 32);

            switch (cell)
            {
                case -2: return truth ? 2 : 1;
                case -3: return truth ? 1 : 2;
            }

            if (cell < 0)
            {
                cell = ~(cell + 8);
                truth = !truth;
            }

            JsValue.Put(ref act.Stack[cell], JsValue.Boolean(truth));
            return 1;
        }

        // ---- routines ----------------------------------------------------------------------------------

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=43EBA5
        // Broiler-Human:        PENDING
        internal nint Settle(long fuel)
        {
            counts?.CountEmitted((ulong)fuel);
            engine.owed += fuel;
            engine.Settle();
            return 1;
        }

        /// <summary>Leaves a frame whose last act is a call its caller is to make, and makes it.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=95E318
        // Broiler-Falsified-If: the answer goes to another cell than the caller's call names
        // Broiler-Human:        PENDING
        private nint Replaced(JsNativeActivation act)
        {
            var (callee, receiver, arguments) = engine.tail;
            engine.tail = default;
            var (back, cell) = (act.Back, act.BackCell);
            top = engine.Pop(act);
            JsValue.Put(ref top.Stack[cell], engine.Call(JsValue.Object(callee!), receiver, arguments ?? []));
            Context[UbcCellContext.Cells] = top.CellAddress;
            return back;
        }

        /// <summary>The value of a binding in a record.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=154CF6
        // Broiler-Falsified-If: a binding in its dead zone is read
        // Broiler-Human:        PENDING
        internal nint LoadScoped(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var slot = (int)operands;

            if (Outward(act.Scopes[^1], (int)(operands >> 32)) is not { } record || slot >= record.Slots.Length || record.Slots[slot].IsEmpty)
            {
                Refuse(act, new JsCellLoad(JsCellLoadKind.Scoped, act.Pc, (int)(operands >> 32), slot));
                return 0;
            }

            JsValue.Put(ref act.Stack[(int)(at >> 32)], in record.Slots[slot]);
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=E8E181
        // Broiler-Human:        PENDING
        internal nint LoadGlobal(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            return Write(act, at, engine.GetGlobal(act.Program, act.Pc, act.Program.Names[(int)operands], orUndefined: false));
        }

        /// <summary>Puts a value where an operand has to be. It is counted with the instruction it is for.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=0A0116
        // Broiler-Human:        PENDING
        internal nint Load(long fuel, long at, long operands)
        {
            var act = top;
            act.Pc = (int)at;
            engine.owed += fuel;
            counts?.CountEmitted((ulong)fuel);

            if (engine.owed >= OwedMost)
            {
                engine.Settle();
            }

            return Write(act, at, Read(act, (int)operands));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=C30FC0
        // Broiler-Human:        PENDING
        internal nint Unbound(long fuel, long at)
        {
            // The dispatch body would look for the binding in a record, and it is a cell. It says the same.
            _ = Arrive(fuel, (int)at);
            engine.ThrowReferenceError("Cannot access a binding before initialisation");
            return 0;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=6C570C
        // Broiler-Falsified-If: a binding in its dead zone is given a value by a store
        // Broiler-Human:        PENDING
        internal nint StoreScoped(long fuel, long at, long operands, bool initialises)
        {
            var act = Arrive(fuel, (int)at);
            var value = Read(act, (int)operands);
            ref readonly var store = ref act.Cells!.Loads[(int)(operands >> 32)];

            if (Record(act, in store) is not { } slots || (!initialises && slots[store.Slot].IsEmpty))
            {
                Refuse(act, in store);
                return 0;
            }

            slots[store.Slot] = value;
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=A3B68C
        // Broiler-Human:        PENDING
        internal nint StoreGlobal(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var value = Read(act, (int)operands);
            var program = act.Program;
            engine.SetGlobal(program, act.Pc, program.Names[(int)(operands >> 32)], value, program.Functions[act.UnitIndex].IsStrictAt(act.Pc));
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=A28260
        // Broiler-Human:        PENDING
        internal nint PushScope(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            act.Scopes.Add(new JsEnvironment((int)operands, act.Scopes[^1]));
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=70935F
        // Broiler-Human:        PENDING
        internal nint PopScope(long fuel, long at)
        {
            var act = Arrive(fuel, (int)at);
            act.Scopes.RemoveAt(act.Scopes.Count - 1);
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=817B37
        // Broiler-Human:        PENDING
        internal nint CopyScope(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            act.Scopes[^1] = act.Scopes[^1].Copy((int)operands);
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=288E99
        // Broiler-Human:        PENDING
        internal nint LoadArgument(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var index = (int)(operands >> 32);
            return Write(act, at, index < act.Arguments.Length ? act.Arguments[index] : JsValue.Undefined);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=90FFD7
        // Broiler-Human:        PENDING
        internal nint NewObject(long fuel, long at) => Write(Arrive(fuel, (int)at), at, JsValue.Object(JsObject.Fresh(engine.Realm.ObjectPrototype)));

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=60663B
        // Broiler-Human:        PENDING
        internal nint TypeOf(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            return Write(act, at, JsValue.String(Read(act, (int)operands).TypeOf()));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=44CFDA
        // Broiler-Human:        PENDING
        internal nint Truth(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            return Answer(act, at, Read(act, (int)operands).ToBooleanValue());
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=D7F263
        // Broiler-Human:        PENDING
        internal nint Stepped(long fuel, long at, long operands, bool increment)
        {
            var act = Arrive(fuel, (int)at);
            return Write(act, at, engine.NumericStep(Read(act, (int)operands), increment));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=1C9D68
        // Broiler-Human:        PENDING
        internal nint ToNumeric(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            return Write(act, at, engine.ToNumeric(Read(act, (int)operands)));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=192AFE
        // Broiler-Human:        PENDING
        internal nint ToNumber(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            return Write(act, at, JsValue.Number(engine.ToNumber(Read(act, (int)operands))));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=66107E
        // Broiler-Human:        PENDING
        internal nint Negate(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            return Write(act, at, engine.Negated(Read(act, (int)operands)));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=2B3006
        // Broiler-Human:        PENDING
        internal nint BitwiseNot(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            return Write(act, at, engine.Inverted(Read(act, (int)operands)));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=937C93
        // Broiler-Human:        PENDING
        internal nint Add(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var left = Read(act, (int)operands);
            var right = Read(act, (int)(operands >> 32));
            return Write(act, at, left.IsNumber && right.IsNumber ? JsValue.Number(left.AsNumber() + right.AsNumber()) : engine.Add(left, right));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=2C966F
        // Broiler-Human:        PENDING
        internal nint Arithmetic(long fuel, long at, long operands, JsOpcode opcode)
        {
            var act = Arrive(fuel, (int)at);
            var left = Read(act, (int)operands);
            return Write(act, at, engine.Arithmetic(opcode, left, Read(act, (int)(operands >> 32))));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=41E8CB
        // Broiler-Human:        PENDING
        internal nint Bitwise(long fuel, long at, long operands, JsOpcode opcode)
        {
            var act = Arrive(fuel, (int)at);
            var left = Read(act, (int)operands);
            return Write(act, at, engine.Bitwise(opcode, left, Read(act, (int)(operands >> 32))));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=379C79
        // Broiler-Human:        PENDING
        internal nint Compare(long fuel, long at, long operands, JsOpcode opcode)
        {
            var act = Arrive(fuel, (int)at);
            var left = Read(act, (int)operands);
            var right = Read(act, (int)(operands >> 32));
            return Answer(act, at, engine.Compared(opcode, in left, in right));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=624BBB
        // Broiler-Human:        PENDING
        internal nint InstanceOf(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var left = Read(act, (int)operands);
            return Write(act, at, JsValue.Boolean(engine.InstanceOf(left, Read(act, (int)(operands >> 32)))));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=9B5748
        // Broiler-Human:        PENDING
        internal nint In(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var left = Read(act, (int)operands);
            return Write(act, at, JsValue.Boolean(engine.Contains(left, Read(act, (int)(operands >> 32)))));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=E7FB5D
        // Broiler-Human:        PENDING
        internal nint GetProperty(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var target = Read(act, (int)operands);
            return Write(act, at, engine.GetNamed(in target, act.Program, act.Pc, act.Program.Names[(int)(operands >> 32)]));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=5F92A5
        // Broiler-Human:        PENDING
        internal nint SetProperty(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var target = Read(act, (int)operands);
            var value = Read(act, (int)(operands >> 32));
            var program = act.Program;
            engine.SetNamed(
                in target, program, act.Pc, program.Names[(int)(at >> 32)], in value, program.Functions[act.UnitIndex].IsStrictAt(act.Pc));
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=64A482
        // Broiler-Human:        PENDING
        internal nint GetIndex(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var target = Read(act, (int)operands);
            return Write(act, at, engine.GetIndexed(target, Read(act, (int)(operands >> 32))));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=0B74B8
        // Broiler-Human:        PENDING
        internal nint SetIndex(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var places = act.Cells!.Operands[(int)operands];
            var target = Read(act, places[0]);
            var key = Read(act, places[1]);
            engine.SetIndexed(target, key, Read(act, places[2]), act.Program.Functions[act.UnitIndex].IsStrictAt(act.Pc));
            return 1;
        }

        /// <summary>A call: of a guest function as a frame on this run, or of anything else as the host's.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=D96767
        // Broiler-Falsified-If: a function is entered as a frame that the loop would not, or a call in tail position leaves its frame standing
        // Broiler-Human:        PENDING
        internal nint Call(long fuel, long at, long operands, nint after)
        {
            var act = Arrive(fuel, (int)at);
            var places = act.Cells!.Operands[(int)operands];
            var callee = Read(act, places[0]);
            var receiver = Read(act, places[1]);
            var cell = (int)(at >> 32);
            var height = (int)(operands >> 32);

            if (callee.AsObjectOrNull() is JsScriptFunction function)
            {
                var enters = Enters(function, constructing: false);

                if (height < 0 && Replaces(act, callee) is not null)
                {
                    return CallInPlace(act, function, receiver, Gather(act, places, 2), enters);
                }

                if (enters)
                {
                    act.Sp = height < 0 ? ~height : height;
                    return Enter(act, function, receiver, places, 2, JsValue.Undefined, null, after, cell);
                }
            }

            var arguments = Gather(act, places, 2);
            engine.Settle();
            JsValue.Put(ref act.Stack[cell], engine.Call(callee, receiver, arguments));
            return 1;
        }

        /// <summary>A call in tail position: the frame goes before the function it calls comes.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7402CB
        // Broiler-Falsified-If: the frame still stands when the function it calls begins
        // Broiler-Human:        PENDING
        private nint CallInPlace(JsNativeActivation act, JsScriptFunction function, JsValue receiver, JsValue[] arguments, bool enters)
        {
            if (enters && !ReferenceEquals(act, root))
            {
                // The caller's caller is waiting for whatever this frame answers.
                var (back, cell) = (act.Back, act.BackCell);
                top = engine.Pop(act);
                return Began(engine.PushCells(top, function, receiver, arguments, JsValue.Undefined, null), back, cell);
            }

            engine.tail = (function, receiver, arguments);
            act.Exit(default);

            if (ReferenceEquals(act, root))
            {
                return 0;
            }

            engine.Settle();
            return Replaced(act);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=62DA10
        // Broiler-Falsified-If: a constructor finds another receiver or new.target than the loop gives it
        // Broiler-Human:        PENDING
        internal nint Construct(long fuel, long at, long operands, nint after)
        {
            var act = Arrive(fuel, (int)at);
            var places = act.Cells!.Operands[(int)operands];
            var callee = Read(act, places[0]);
            var cell = (int)(at >> 32);

            if (callee.AsObjectOrNull() is JsScriptFunction { InstanceElements: null } function && Enters(function, constructing: true))
            {
                act.Sp = (int)(operands >> 32);
                return Enter(act, function, default, places, 1, callee, null, after, cell);
            }

            var arguments = Gather(act, places, 1);
            engine.Settle();
            JsValue.Put(ref act.Stack[cell], engine.Construct(callee, arguments));
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=C5671B
        // Broiler-Human:        PENDING
        private JsValue[] Gather(JsNativeActivation act, int[] places, int from)
        {
            var count = places.Length - from;
            var arguments = count == 0 ? [] : new JsValue[count];

            for (var index = 0; index < count; index++)
            {
                arguments[index] = Read(act, places[from + index]);
            }

            return arguments;
        }

        /// <summary>The object a construction makes, once its arguments have been read.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=B9653B
        // Broiler-Human:        PENDING
        private JsObject Make(JsNativeActivation act, in JsValue callee)
        {
            engine.owed += 8 - (long)CallCharge;
            var prototype = engine.GetNamed(in callee, act.Program, act.Pc, "prototype");
            return JsObject.Fresh(prototype.IsObject ? prototype.AsObject() : engine.FunctionRealm(callee).ObjectPrototype);
        }

        /// <summary>
        /// Enters a guest function as a frame above <paramref name="act"/>, which goes on at <paramref name="back"/> with the answer in
        /// <paramref name="cell"/>. A <paramref name="newTarget"/> that is an object makes it a construction.
        /// </summary>
        /// <remarks>
        /// <b>The arguments go from where they stand into the parameters' cells</b>, and nothing is made to carry them, for a function
        /// that cannot look at them otherwise. Reading one may run guest code; the activation they go into is nobody's until then.
        /// </remarks>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=A47177
        // Broiler-Falsified-If: an argument is read after the frame above it stands, or a parameter finds another argument
        // Broiler-Human:        PENDING
        private nint Enter(JsNativeActivation act, JsScriptFunction function, JsValue receiver, int[] places, int from, JsValue newTarget, JsObject? made, nint back, int cell)
        {
            var program = function.Program;
            var universal = program.Universal!;
            var cells = universal.Cells(function.Unit)!;
            var unit = program.Functions[function.Unit];
            var count = places.Length - from;

            if (!cells.Flat || unit.BindsParameters || (universal.Entered[function.Unit] & JsEntered.Arguments) != 0 ||
                (function.LegacyReflective && count > unit.ParameterCount))
            {
                var arguments = Gather(act, places, from);

                if (newTarget.IsObject)
                {
                    made = Make(act, in newTarget);
                    receiver = JsValue.Object(made);
                }

                return Began(engine.PushCells(act, function, receiver, arguments, newTarget, made), back, cell);
            }

            var callee = engine.TakeCells(program, function.Unit, cells);
            var parameters = (int)unit.ParameterCount;
            var stack = callee.Stack;

            for (var index = 0; index < count; index++)
            {
                if (index < parameters)
                {
                    JsValue.Put(ref stack[cells.Bindings + index], Read(act, places[from + index]));
                }
                else
                {
                    // One nobody will read is read all the same, for what can be seen of that.
                    _ = Read(act, places[from + index]);
                }
            }

            for (var index = count; index < parameters; index++)
            {
                JsValue.Put(ref stack[cells.Bindings + index], JsValue.Undefined);
            }

            if (newTarget.IsObject)
            {
                made = Make(act, in newTarget);
                receiver = JsValue.Object(made);
            }

            engine.EnterFrame();
            engine.Stand(callee, act, function, unit, receiver, null, count, newTarget, made);
            return Began(callee, back, cell);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=5C1B9A
        // Broiler-Falsified-If: the caller's place to go on is another call's
        // Broiler-Human:        PENDING
        private nint Began(JsNativeActivation act, nint back, int cell)
        {
            act.Back = back;
            act.BackCell = cell;
            top = act;
            Context[UbcCellContext.Cells] = act.CellAddress;
            return act.Program.Universal!.Start(engine.universalRunner!, act.UnitIndex);
        }

        /// <summary>A guest's throw. Its handler is found here, and nothing is raised in the host for one that has any.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=FFFEA8
        // Broiler-Falsified-If: a throw lands at another handler than the one the dispatch body would raise it to
        // Broiler-Human:        PENDING
        internal nint Throw(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var value = Read(act, (int)operands);

            if (value.AsObjectOrNull() is JsForcedReturn forced)
            {
                // Not a throw: the end of a `finally` a generator was left through, which goes on with leaving.
                return Raise(new JsReturnSignal(forced.Value));
            }

            return Raise(new JsThrow(value, engine.Render(value)));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=137260
        // Broiler-Falsified-If: the caller finds the answer in another cell than its call names
        // Broiler-Human:        PENDING
        internal nint Return(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var value = Read(act, (int)operands);

            if (ReferenceEquals(act, root))
            {
                act.Exit(value);
                return 0;
            }

            if (act.Made is { } made && !value.IsObject)
            {
                value = JsValue.Object(made);
            }

            var (back, cell) = (act.Back, act.BackCell);
            var caller = engine.Pop(act);
            top = caller;
            JsValue.Put(ref caller.Stack[cell], in value);
            Context[UbcCellContext.Cells] = caller.CellAddress;
            return back;
        }
    }

    // Activations whose stack is pinned, for the frames to come.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=F4A414
    // Broiler-Human:        PENDING
    private JsNativeActivation?[] cellSpare = new JsNativeActivation?[SpareMost];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0EBFE5
    // Broiler-Human:        PENDING
    private int cellsSpared;

    /// <summary>An activation for a flat unit, its cells empty, that is nobody's frame yet.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=537D50
    // Broiler-Falsified-If: a cell of it still holds what a call before left
    // Broiler-Human:        PENDING
    private JsNativeActivation TakeCells(JsProgram program, int unit, JsCellUnit cells)
    {
        if (cellsSpared != 0)
        {
            var act = cellSpare[--cellsSpared]!;

            if (!ReferenceEquals(act.Cells, cells))
            {
                act.Cells = cells;
                act.Program = program;
                act.UnitIndex = unit;
                act.Code = program.Code;

                if (act.Stack.Length < cells.Cells)
                {
                    Room(act, Math.Max(cells.Cells, act.Stack.Length * 2));
                }
            }

            return act;
        }

        var made = new JsNativeActivation(this, program, unit, null, default, [], null, default, null, null)
        {
            Prepaid = true, Cells = cells, Scopes = new List<JsEnvironment>(4) { null! }, FromCells = true,
        };

        Room(made, Math.Max(cells.Cells, 16));
        return made;
    }

    /// <summary>Takes a flat unit's activation back.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=2CB01F
    // Broiler-Falsified-If: a frame that is given back leaves a value or a reference for the next one
    // Broiler-Human:        PENDING
    private void GiveCells(JsNativeActivation act)
    {
        var cells = act.Stack.AsSpan(0, act.Cells!.Cells);

        for (var cell = 0; cell < cells.Length; cell++)
        {
            cells[cell] = default;
        }

        act.ThisValue = default;
        act.NewTarget = default;
        act.Arguments = [];
        act.Self = null;
        act.ThisBinding = null;
        act.Site = null;
        act.Made = null;
        act.Caller = null;
        act.CallerReferrer = null;
        act.Result = default;
        act.Exited = false;

        if (act.Scopes.Count != 1)
        {
            act.Scopes.RemoveRange(1, act.Scopes.Count - 1);
        }

        if (cellsSpared == cellSpare.Length)
        {
            // Enough for a deep recursion to find its frames again, and no more than that.
            if (cellsSpared >= 32 * SpareMost)
            {
                return;
            }

            Array.Resize(ref cellSpare, cellsSpared * 2);
        }

        cellSpare[cellsSpared++] = act;
    }

    /// <summary>Makes an activation whose parameters are in their cells the frame above <paramref name="caller"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=4E65C9
    // Broiler-Falsified-If: a field the dispatch body reads differs from what Push gives it
    // Broiler-Human:        PENDING
    private void Stand(JsNativeActivation act, JsNativeActivation caller, JsScriptFunction function, JsCodeUnit unit, JsValue thisValue, JsValue[]? arguments, int count,
        JsValue newTarget, JsObject? made)
    {
        var arrow = unit.IsArrow;
        act.ThisValue = CallReceiver(function, unit, thisValue);
        act.Self = function;

        if (arguments is not null)
        {
            act.Arguments = arguments;
        }

        act.NewTarget = arrow ? function.LexicalNewTarget : newTarget;

        if (arrow)
        {
            act.ThisBinding = function.LexicalThisBinding;
        }

        // There is no record of the function's own: the innermost is the one it was made in.
        if (!ReferenceEquals(act.Scopes[0], function.Environment))
        {
            act.Scopes[0] = function.Environment!;
        }

        act.Pc = (int)unit.CodeOffset;
        act.Landed = false;
        act.TailCalls = true;
        act.Made = made;
        act.Caller = caller;
        act.CallerReferrer = activeReferrer;
        activeReferrer = function.ScriptOrModule ?? string.Empty;
        act.Passed = count;
        act.Depth = depth;
        act.Site = PushSite(act.Program, act.UnitIndex, function, activeReferrer, made is not null);
        act.Site.Running = act;
    }

    /// <summary>What <see cref="Push"/> does, for a function whose unit is written over cells.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=F9A552
    // Broiler-Falsified-If: the function finds another value in a parameter than its call environment would hold
    // Broiler-Human:        PENDING
    private JsNativeActivation PushCells(JsNativeActivation caller, JsScriptFunction function, JsValue thisValue, JsValue[] arguments, JsValue newTarget, JsObject? made)
    {
        var program = function.Program;
        var cells = program.Universal!.Cells(function.Unit)!;

        if (!cells.Flat)
        {
            return Push(caller, function, thisValue, arguments, newTarget, made);
        }

        EnterFrame();
        var unit = program.Functions[function.Unit];
        var act = TakeCells(program, function.Unit, cells);

        // THE PARAMETERS ARE CELLS and no record is made: nothing in the function can hold one.
        if (!unit.BindsParameters)
        {
            var parameters = act.Stack.AsSpan(cells.Bindings, (int)unit.ParameterCount);
            var count = Math.Min(arguments.Length, parameters.Length);
            arguments.AsSpan(0, count).CopyTo(parameters);
            parameters[count..].Fill(JsValue.Undefined);
        }

        Stand(act, caller, function, unit, thisValue, arguments, arguments.Length, newTarget, made);
        return act;
    }

    /// <summary>The calls of sloppy functions that stand, the innermost first, for the two legacy members that show them.</summary>
    /// <remarks>A function whose bindings are cells is not written down when it is called: it is found here, among the frames.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=949B98
    // Broiler-Human:        PENDING
    private List<LegacyFrame> LegacyFrames()
    {
        var frames = new List<LegacyFrame>(legacyFrames);

        for (var at = 0; at < siteCount; at++)
        {
            if (sites[at].Running is { FromCells: true, Self: { LegacyReflective: true } function } act && ReferenceEquals(act.Site, sites[at]))
            {
                frames.Add(new LegacyFrame(function, act.Arguments.Length == act.Passed ? act.Arguments : null, act.Passed, act, act.Depth));
            }
        }

        frames.Sort(static (left, right) => right.Depth.CompareTo(left.Depth));
        return frames;
    }

    /// <summary>
    /// The record of a running function's parameters, for whoever asks for its legacy <c>arguments</c>: its own, or for a function
    /// whose bindings are cells one made of what they hold now.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=E010F7
    // Broiler-Human:        PENDING
    private static JsEnvironment RecordOf(in LegacyFrame frame)
    {
        if (frame.Holder is JsEnvironment environment)
        {
            return environment;
        }

        var act = (JsNativeActivation)frame.Holder;
        var count = (int)act.Program.Functions[act.UnitIndex].ScopeSlots;
        var record = new JsEnvironment(count, null);

        for (var slot = 0; slot < count; slot++)
        {
            record.Slots[slot] = act.Stack[act.Cells!.Bindings + slot].Sound();
        }

        return record;
    }
}
