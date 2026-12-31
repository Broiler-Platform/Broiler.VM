// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   21
// Annotated:        21/21
// Exempt:           7
// Human-reviewed:   0/21
// IP risk:          Low
// Security risk:    Critical
// Criteria:         16/16
// Resource impact:  5/10 max
// Unverified:       21
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>
/// The run of the family's own instructions: from one the composed form's loop handed over to the end of the
/// activation, and through the guest functions it calls.
/// </summary>
/// <remarks>
/// <para>
/// <b>An untyped body is the family's from end to end</b>, so handing its instructions over one at a time buys
/// nothing: each would come back here through the loop and the handler. The first one brings the run here, and
/// the loop hears of it again when the activation is over. A typed body goes on instruction by instruction,
/// because its words and its arithmetic are the form's.
/// </para>
/// <para>
/// <b>A call of an ordinary guest function is a frame on this run and not a call of the host's</b>, and so is a
/// construction by one. Generators, async functions, derived constructors, typed bodies and everything that is
/// not a script function go the way they always did.
/// </para>
/// <para>
/// <b>Fuel is counted here and charged in small lots</b>, always before anything that is not this engine's own
/// work: a host's code, and the end of a run no other is around. What a built-in charges for is counted with it.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=7BBE7E
// Broiler-Human:        PENDING
internal sealed partial class JsEngine
{
    /// <summary>The most instructions run before they are charged: as many as emitted code lets run up.</summary>
    /// <remarks>
    /// What they come to is charged in the end whatever this is, and before anything a host can see. With <see cref="PollWindow"/> it stays far below the bound the profile declares for the work
    /// between two polls.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=10CE7F
    // Broiler-Human:        PENDING
    private const long OwedMost = 4096;

    /// <summary>How many activations are kept for the calls to come.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=FECC0F
    // Broiler-Human:        PENDING
    private const int SpareMost = 64;

    /// <summary>Instructions run and not yet charged.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D0DC29
    // Broiler-Falsified-If: an engine answers its host with instructions run and never charged
    // Broiler-Human:        PENDING
    private long owed;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=8F81BF
    // Broiler-Human:        PENDING
    private readonly Stack<JsActivation> spare = new();

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=6BD8BE
    // Broiler-Falsified-If: an instruction run is charged twice or not at all
    // Broiler-Human:        PENDING
    private void Settle()
    {
        // Below zero is what was charged already and has yet to run.
        if (owed > 0)
        {
            var due = (ulong)owed;
            owed = 0;
            ChargeOnce(due);
        }
    }

    // Pays when there is enough to be worth it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=AD794F
    // Broiler-Falsified-If: more than a lot is owed when it returns
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SettleLot()
    {
        if (owed >= OwedMost)
        {
            Settle();
        }
    }

    /// <summary>Runs <paramref name="root"/> from <paramref name="pc"/> to its end, its operands below <paramref name="sp"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=24E75A
    // Broiler-Falsified-If: a frame this run pushed still stands when it returns or throws
    // Broiler-Human:        PENDING
    internal void RunRows(JsActivation root, int pc, int sp)
    {
        var top = root;
        var deferred = defers;

        // The loop charged the instruction it handed over.
        owed--;
        TakeBackDispatched(root.Code[pc]);

        try
        {
            while (true)
            {
                try
                {
                    Rows(root, ref top, pc, sp);
                    SettleUnless(deferred);
                    return;
                }
                catch (JsThrow thrown) when (Handled(root, top))
                {
                    // Where what ran before the throw cannot be paid for, that is how the run ends.
                    Settle();

                    while (!TryLand(top, top.Pc, thrown))
                    {
                        top = Pop(top);
                    }

                    top.Landed = false;
                    pc = top.Pc;
                    sp = top.Sp;
                }
            }
        }
        finally
        {
            defers = deferred;

            while (!ReferenceEquals(top, root))
            {
                top = Pop(top);
            }

            if (!deferred)
            {
                ReleaseKept();
            }
        }
    }

    // What the end of a run does: whoever began it settles, if that is a run or the library called by one.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=77C05E
    // Broiler-Falsified-If: a run ends that no other is around and leaves something owed
    // Broiler-Human:        PENDING
    private void SettleUnless(bool deferred)
    {
        if (!deferred || owed >= OwedMost)
        {
            Settle();
        }
    }

    /// <summary>
    /// Whether a throw out of the frame on top goes no further than this run: a frame of it has a handler, or what the run owes and is charged here where none has cannot be paid.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E46814
    // Broiler-Falsified-If: it answers false while a handler of the run covers the instruction its frame stands at, or while the run owes anything
    // Broiler-Human:        PENDING
    private bool Handled(JsActivation root, JsActivation top)
    {
        while (true)
        {
            if (TryFindHandler(top.Program, top.UnitIndex, top.Pc, out _))
            {
                return true;
            }

            if (ReferenceEquals(top, root))
            {
                if (owed > 0)
                {
                    // This is a filter, and cannot end the run itself.
                    if (!meter.TryCharge(VmBudgetDimension.Fuel, (ulong)owed))
                    {
                        return true;
                    }

                    sinceLastPoll += (ulong)owed;
                    owed = 0;
                }

                return false;
            }

            top = top.Caller!;
        }
    }

    /// <summary>An activation to fill in.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=C52F1D
    // Broiler-Human:        PENDING
    private JsActivation Rent(JsProgram program, int unitIndex, int height, JsEnvironment? environment, JsValue thisValue, JsValue[] arguments,
        JsScriptFunction? self, JsValue newTarget, JsCell? thisBinding)
    {
        if (!spare.TryPop(out var act))
        {
            var made = new JsActivation(this, program, unitIndex, environment, thisValue, arguments, self, newTarget, thisBinding, null)
            {
                Prepaid = true,
                Scopes = new List<JsEnvironment>(4) { environment! },
                Pc = (int)program.Functions[unitIndex].CodeOffset,
            };

            made.Stack = new JsValue[Math.Max(height, 16)];
            return made;
        }

        act.Program = program;
        act.UnitIndex = unitIndex;
        act.Code = program.Code;
        act.Environment = environment;
        act.ThisValue = thisValue;
        act.Arguments = arguments;
        act.Self = self;
        act.NewTarget = newTarget;
        act.ThisBinding = thisBinding;
        act.Pc = (int)program.Functions[unitIndex].CodeOffset;
        act.Exited = false;
        act.Landed = false;
        act.Scopes.Add(environment!);

        if (act.Stack.Length < height)
        {
            act.Stack = new JsValue[Math.Max(height, act.Stack.Length * 2)];
        }

        return act;
    }

    /// <summary>Whether activations run over cells here: every program this engine runs has machine code for them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3DCCA8
    // Broiler-Human:        PENDING
    internal bool OverCells { get; init; }

    /// <summary>Takes an activation back. Nothing it held is kept alive by it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=74DF32
    // Broiler-Falsified-If: an activation a frame still runs is given to another call
    // Broiler-Human:        PENDING
    private void Return(JsActivation act, int height)
    {
        if (spare.Count >= SpareMost || act.Stack.Length > 1024)
        {
            return;
        }

        Array.Clear(act.Stack, 0, Math.Min(height, act.Stack.Length));
        act.Scopes.Clear();
        act.Environment = null;
        act.ThisValue = default;
        act.Arguments = [];
        act.Self = null;
        act.NewTarget = default;
        act.ThisBinding = null;
        act.Result = default;
        act.Site = null;
        act.Made = null;
        act.Caller = null;
        act.CallerReferrer = null;
        spare.Push(act);
    }

    /// <summary>
    /// Enters a guest function as a frame over <paramref name="caller"/>: what <see cref="Call"/>, <see cref="Invoke"/> and
    /// <see cref="Execute"/> do between them for one.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=52F858
    // Broiler-Falsified-If: the function is entered with another receiver, scope, realm, referrer, depth or charge than a call through the host gives it
    // Broiler-Human:        PENDING
    private JsActivation Push(JsActivation caller, JsScriptFunction function, JsValue thisValue, ReadOnlySpan<JsValue> operands, JsValue newTarget, JsObject? made)
    {
        EnterFrame();

        var program = function.Program;
        var unit = program.Functions[function.Unit];
        var environment = CallEnvironment(function, unit, operands);
        var arrow = unit.IsArrow;
        var legacy = function.LegacyReflective;

        // The array is made for a function that can look at it. For the legacy `arguments` of one that cannot, the
        // parameters are read from the environment they are in, when they are all there is.
        var arguments = operands.Length == 0 ? []
            : (program.Universal!.Entered[function.Unit] & JsEntered.Arguments) != 0 || (legacy && operands.Length > unit.ParameterCount) ? operands.ToArray()
            : null;
        var act = Rent(
            program, function.Unit, (int)unit.MaxOperandStack + 1, environment, CallReceiver(function, unit, thisValue), arguments ?? [], function,
            arrow ? function.LexicalNewTarget : newTarget,
            arrow ? function.LexicalThisBinding : null);

        act.TailCalls = true;
        act.Made = made;
        act.Caller = caller;
        act.CallerReferrer = activeReferrer;
        activeReferrer = function.ScriptOrModule ?? string.Empty;
        act.LegacyRecorded = legacy;

        if (legacy)
        {
            legacyFrames.Add(new LegacyFrame(function, arguments, operands.Length, environment, depth));
        }

        act.Site = PushSite(program, function.Unit, function, activeReferrer, made is not null);
        act.Site.Running = act;
        return act;
    }

    /// <summary>Leaves the frame on top and answers the one below it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=53CA87
    // Broiler-Falsified-If: something Push set is left as it was during the call
    // Broiler-Human:        PENDING
    private JsActivation Pop(JsActivation act)
    {
        var caller = act.Caller!;
        PopSite();

        if (act.LegacyRecorded)
        {
            legacyFrames.RemoveAt(legacyFrames.Count - 1);
        }

        activeReferrer = act.CallerReferrer!;
        LeaveCall();

        Return(act, (int)act.Program.Functions[act.UnitIndex].MaxOperandStack + 1);
        return caller;
    }

    /// <summary>Whether a call of <paramref name="callee"/> can be a frame, and whether it is one for a construction.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=05AEC3
    // Broiler-Falsified-If: a generator, an async function, a class constructor called without new, or a derived constructor is answered true
    // Broiler-Human:        PENDING
    private static bool Enters(JsScriptFunction function, bool constructing) =>
        function.Program.Universal is { } universal &&
        (universal.Entered[function.Unit] & (constructing ? JsEntered.Constructed : JsEntered.Called)) != 0;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=B5D4BA
    // Broiler-Human:        PENDING
    private static JsValue[] Gathered(JsValue[] stack, int from, int count) =>
        count == 0 ? [] : stack.AsSpan(from, count).ToArray();

    /// <summary>Runs instructions until <paramref name="root"/> is over.</summary>
    /// <remarks>
    /// Each arm does what the dispatch body's arm for its opcode does, in that order; what has no arm here is
    /// stepped through that body. The offset is stored before an arm runs, so a throw, a stack trace and a
    /// handler search all find the frame at the instruction that threw.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=5; Fingerprint=2A304A
    // Broiler-Falsified-If: an arm answers another value, another order of effects or another strictness than the dispatch body's arm
    // Broiler-Human:        PENDING
    private void Rows(JsActivation root, ref JsActivation top, int pc, int sp)
    {
        var act = top;
        var counted = counts is not null;
        JsValue[] stack;
        JsValue[] constants;
        string[] names;
        byte[] code;
        JsProgram program;
        List<JsEnvironment> scopes;
        JsEnvironment scope;

    Enter:
        program = act.Program;
        code = act.Code;
        constants = program.Constants;
        names = program.Names;
        stack = act.Stack;
        scopes = act.Scopes;
        scope = scopes[^1];

        while (true)
        {
            if (++owed >= OwedMost)
            {
                Settle();
            }

            act.Pc = pc;

            if (counted)
            {
                CountDispatched(code[pc]);
            }

            switch ((JsOpcode)code[pc])
            {
                case JsOpcode.Nop:
                    pc++;
                    continue;

                case JsOpcode.LoadUndefined: stack[sp++] = JsValue.Undefined; pc++; continue;
                case JsOpcode.LoadNull: stack[sp++] = JsValue.Null; pc++; continue;
                case JsOpcode.LoadTrue: stack[sp++] = JsValue.True; pc++; continue;
                case JsOpcode.LoadFalse: stack[sp++] = JsValue.False; pc++; continue;
                case JsOpcode.LoadConstant: stack[sp++] = constants[U16(code, pc)]; pc += 3; continue;

                case JsOpcode.LoadThis:
                    if (act.ThisBinding is { } cell)
                    {
                        if (cell.Value.IsEmpty)
                        {
                            goto default;
                        }

                        stack[sp++] = cell.Value;
                    }
                    else
                    {
                        stack[sp++] = act.ThisValue;
                    }

                    pc++;
                    continue;

                case JsOpcode.LoadArgument:
                    {
                        var index = U16(code, pc);
                        stack[sp++] = index < act.Arguments.Length ? act.Arguments[index] : JsValue.Undefined;
                        pc += 3;
                        continue;
                    }

                case JsOpcode.LoadScoped:
                    {
                        var record = Outward(scope, code[pc + 1]);
                        var index = U16(code, pc + 1);

                        if (record is null || index >= record.Slots.Length || record.Slots[index].IsEmpty)
                        {
                            goto default;
                        }

                        stack[sp++] = record.Slots[index];
                        pc += 4;
                        continue;
                    }

                case JsOpcode.StoreScoped:
                    {
                        var record = Outward(scope, code[pc + 1]);
                        var index = U16(code, pc + 1);

                        if (record is null || index >= record.Slots.Length || record.Slots[index].IsEmpty)
                        {
                            goto default;
                        }

                        record.Slots[index] = stack[--sp];
                        pc += 4;
                        continue;
                    }

                case JsOpcode.InitialiseScoped:
                    {
                        var record = Outward(scope, code[pc + 1]);
                        var index = U16(code, pc + 1);

                        if (record is null || index >= record.Slots.Length)
                        {
                            goto default;
                        }

                        record.Slots[index] = stack[--sp];
                        pc += 4;
                        continue;
                    }

                case JsOpcode.PushScope:
                    scope = new JsEnvironment(U16(code, pc), scope);
                    scopes.Add(scope);
                    pc += 3;
                    continue;

                case JsOpcode.PopScope:
                    scopes.RemoveAt(scopes.Count - 1);
                    scope = scopes[^1];
                    pc++;
                    continue;

                case JsOpcode.CopyScope:
                    scope = scope.Copy(U16(code, pc));
                    scopes[^1] = scope;
                    pc += 3;
                    continue;

                case JsOpcode.LoadGlobal:
                    stack[sp] = GetGlobal(program, pc, names[U16(code, pc)], orUndefined: false);
                    sp++;
                    pc += 3;
                    continue;

                case JsOpcode.LoadGlobalOrUndefined:
                    stack[sp] = GetGlobal(program, pc, names[U16(code, pc)], orUndefined: true);
                    sp++;
                    pc += 3;
                    continue;

                case JsOpcode.StoreGlobal:
                    SetGlobal(program, pc, names[U16(code, pc)], stack[sp - 1], program.Functions[act.UnitIndex].IsStrictAt(pc));
                    sp--;
                    pc += 3;
                    continue;

                case JsOpcode.Pop: sp--; pc++; continue;
                case JsOpcode.Duplicate: stack[sp] = stack[sp - 1]; sp++; pc++; continue;

                case JsOpcode.DuplicateTwo:
                    stack[sp] = stack[sp - 2];
                    stack[sp + 1] = stack[sp - 1];
                    sp += 2;
                    pc++;
                    continue;

                case JsOpcode.Swap:
                    (stack[sp - 1], stack[sp - 2]) = (stack[sp - 2], stack[sp - 1]);
                    pc++;
                    continue;

                case JsOpcode.Pick:
                    stack[sp] = stack[sp - 1 - code[pc + 1]];
                    sp++;
                    pc += 2;
                    continue;

                case JsOpcode.Jump: pc = (int)U32(code, pc); continue;
                case JsOpcode.JumpIfFalse: pc = stack[--sp].ToBooleanValue() ? pc + 5 : (int)U32(code, pc); continue;
                case JsOpcode.JumpIfTrue: pc = stack[--sp].ToBooleanValue() ? (int)U32(code, pc) : pc + 5; continue;
                case JsOpcode.Not: stack[sp - 1] = JsValue.Boolean(!stack[sp - 1].ToBooleanValue()); pc++; continue;
                case JsOpcode.TypeOf: stack[sp - 1] = JsValue.String(stack[sp - 1].TypeOf()); pc++; continue;

                case JsOpcode.Increment:
                    stack[sp - 1] = stack[sp - 1].IsNumber ? JsValue.Number(stack[sp - 1].AsNumber() + 1) : NumericStep(stack[sp - 1], increment: true);
                    pc++;
                    continue;

                case JsOpcode.Decrement:
                    stack[sp - 1] = stack[sp - 1].IsNumber ? JsValue.Number(stack[sp - 1].AsNumber() - 1) : NumericStep(stack[sp - 1], increment: false);
                    pc++;
                    continue;

                case JsOpcode.ToNumeric:
                    if (!stack[sp - 1].IsNumber)
                    {
                        stack[sp - 1] = ToNumeric(stack[sp - 1]);
                    }

                    pc++;
                    continue;

                case JsOpcode.Add:
                    stack[sp - 2] = stack[sp - 2].IsNumber && stack[sp - 1].IsNumber
                        ? JsValue.Number(stack[sp - 2].AsNumber() + stack[sp - 1].AsNumber())
                        : Add(stack[sp - 2], stack[sp - 1]);
                    sp--;
                    pc++;
                    continue;

                case JsOpcode.Subtract when stack[sp - 2].IsNumber && stack[sp - 1].IsNumber:
                    stack[sp - 2] = JsValue.Number(stack[sp - 2].AsNumber() - stack[sp - 1].AsNumber());
                    sp--;
                    pc++;
                    continue;

                case JsOpcode.Multiply when stack[sp - 2].IsNumber && stack[sp - 1].IsNumber:
                    stack[sp - 2] = JsValue.Number(stack[sp - 2].AsNumber() * stack[sp - 1].AsNumber());
                    sp--;
                    pc++;
                    continue;

                case JsOpcode.Divide when stack[sp - 2].IsNumber && stack[sp - 1].IsNumber:
                    stack[sp - 2] = JsValue.Number(stack[sp - 2].AsNumber() / stack[sp - 1].AsNumber());
                    sp--;
                    pc++;
                    continue;

                case JsOpcode.Remainder when stack[sp - 2].IsNumber && stack[sp - 1].IsNumber:
                    stack[sp - 2] = JsValue.Number(stack[sp - 2].AsNumber() % stack[sp - 1].AsNumber());
                    sp--;
                    pc++;
                    continue;

                case JsOpcode.LessThan:
                case JsOpcode.LessThanOrEqual:
                case JsOpcode.GreaterThan:
                case JsOpcode.GreaterThanOrEqual:
                case JsOpcode.StrictEquals:
                case JsOpcode.StrictNotEquals:
                case JsOpcode.LooseEquals:
                case JsOpcode.LooseNotEquals:
                    {
                        var truth = Compared((JsOpcode)code[pc], in stack[sp - 2], in stack[sp - 1]);
                        sp -= 2;
                        pc++;

                        // The branch that follows a comparison is run with it, and counted like any other.
                        if (code[pc] == (byte)JsOpcode.JumpIfFalse)
                        {
                            owed++;

                            if (counted)
                            {
                                CountDispatched(code[pc]);
                            }

                            pc = truth ? pc + 5 : (int)U32(code, pc);
                            continue;
                        }

                        stack[sp++] = JsValue.Boolean(truth);
                        continue;
                    }

                case JsOpcode.BitwiseOr:
                case JsOpcode.BitwiseAnd:
                case JsOpcode.BitwiseXor:
                case JsOpcode.ShiftLeft:
                case JsOpcode.ShiftRight:
                case JsOpcode.ShiftRightUnsigned:
                    stack[sp - 2] = Bitwise((JsOpcode)code[pc], stack[sp - 2], stack[sp - 1]);
                    sp--;
                    pc++;
                    continue;

                case JsOpcode.GetProperty:
                    stack[sp - 1] = GetNamed(in stack[sp - 1], program, pc, names[U16(code, pc)]);
                    pc += 3;
                    continue;

                case JsOpcode.SetProperty:
                    SetNamed(in stack[sp - 2], program, pc, names[U16(code, pc)], in stack[sp - 1], program.Functions[act.UnitIndex].IsStrictAt(pc));
                    stack[sp - 2] = stack[sp - 1];
                    sp--;
                    pc += 3;
                    continue;

                case JsOpcode.GetIndex:
                    stack[sp - 2] = GetIndexed(stack[sp - 2], stack[sp - 1]);
                    sp--;
                    pc++;
                    continue;

                case JsOpcode.SetIndex:
                    SetIndexed(stack[sp - 3], stack[sp - 2], stack[sp - 1], program.Functions[act.UnitIndex].IsStrictAt(pc));
                    stack[sp - 3] = stack[sp - 1];
                    sp -= 2;
                    pc++;
                    continue;

                case JsOpcode.NewObject:
                    stack[sp++] = JsValue.Object(JsObject.Fresh(Realm.ObjectPrototype));
                    pc++;
                    continue;

                case JsOpcode.Call:
                    {
                        var count = code[pc + 1];
                        var at = sp - count - 2;

                        if (stack[at].AsObjectOrNull() is JsScriptFunction function && Enters(function, constructing: false))
                        {
                            var receiver = stack[at + 1];

                            if (act.TailCalls && program.Functions[act.UnitIndex].IsStrict && act.NewTarget.Type == JsType.Undefined &&
                                InTailPosition(program, act.UnitIndex, pc, pc + 2, stack[at]))
                            {
                                if (ReferenceEquals(act, root))
                                {
                                    tail = (function, receiver, Gathered(stack, sp - count, count));
                                    act.Exit(default);
                                    return;
                                }

                                // The caller's caller is waiting for whatever this frame answers. The operands are
                                // copied first: leaving a frame clears them.
                                var arguments = Gathered(stack, sp - count, count);
                                act = Pop(act);
                                top = act;
                                act = Push(act, function, receiver, arguments, JsValue.Undefined, null);
                                top = act;
                                pc = act.Pc;
                                sp = 0;
                                goto Enter;
                            }

                            act.Sp = at;
                            act = Push(act, function, receiver, stack.AsSpan(sp - count, count), JsValue.Undefined, null);
                            top = act;
                            pc = act.Pc;
                            sp = 0;
                            goto Enter;
                        }

                        if (act.TailCalls && program.Functions[act.UnitIndex].IsStrict)
                        {
                            goto default;
                        }

                        stack[at] = CallOwing(stack[at], stack[at + 1], Gathered(stack, sp - count, count));
                        sp = at + 1;
                        pc += 2;
                        continue;
                    }

                case JsOpcode.Construct:
                    {
                        var count = code[pc + 1];
                        var at = sp - count - 1;

                        if (stack[at].AsObjectOrNull() is JsScriptFunction { InstanceElements: null } function && Enters(function, constructing: true))
                        {
                            owed += 8 - (long)CallCharge;
                            var prototype = GetNamed(in stack[at], program, pc, "prototype");
                            var made = JsObject.Fresh(prototype.IsObject ? prototype.AsObject() : FunctionRealm(stack[at]).ObjectPrototype);
                            act.Sp = at;
                            act = Push(act, function, JsValue.Object(made), stack.AsSpan(sp - count, count), stack[at], made);
                            top = act;
                            pc = act.Pc;
                            sp = 0;
                            goto Enter;
                        }

                        defers = true;
                        stack[at] = Construct(stack[at], Gathered(stack, sp - count, count));
                        sp = at + 1;
                        pc += 2;
                        continue;
                    }

                case JsOpcode.Return:
                case JsOpcode.ReturnUndefined:
                    {
                        var value = code[pc] == (byte)JsOpcode.Return ? stack[sp - 1] : JsValue.Undefined;

                        if (ReferenceEquals(act, root))
                        {
                            act.Exit(value);
                            return;
                        }

                        if (act.Made is { } made && !value.IsObject)
                        {
                            value = JsValue.Object(made);
                        }

                        act = Pop(act);
                        top = act;
                        sp = act.Sp;
                        act.Stack[sp++] = value;
                        pc = act.Pc + 2;
                        goto Enter;
                    }

                default:
                    defers = true;
                    act.Sp = sp;
                    act.Landed = false;
                    StepOne(act);

                    if (act.Exited)
                    {
                        if (ReferenceEquals(act, root))
                        {
                            return;
                        }

                        // Only a call in tail position leaves a frame of this kind from in there, and only for a
                        // function that is not a frame's to run.
                        act = Unwound(act);
                        top = act;
                        sp = act.Sp;
                        pc = act.Pc + 2;
                        goto Enter;
                    }

                    act.Landed = false;
                    pc = act.Pc;
                    sp = act.Sp;
                    scope = scopes[^1];
                    continue;
            }
        }
    }

    /// <summary>Runs the instruction <paramref name="act"/> stands at in the dispatch body; a throw nothing in the unit catches escapes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=67C965
    // Broiler-Falsified-If: it runs an instruction other than the one at the activation's offset
    // Broiler-Human:        PENDING
    internal void StepOne(JsActivation act) => _ = ExecuteCore<JsStepOne>(
        act.Program, act.UnitIndex, act.Environment, act.ThisValue, act.Arguments, act.Self, act.NewTarget, act.ThisBinding, act.Frame, act);

    /// <summary>
    /// Leaves a frame that asked for a call in its place, and makes that call for the frame below, whose operand
    /// it is.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=47F5EB
    // Broiler-Falsified-If: the answer of the call is pushed anywhere but where the frame's own would have been
    // Broiler-Human:        PENDING
    private JsActivation Unwound(JsActivation act)
    {
        var (callee, receiver, arguments) = tail;
        tail = default;
        var caller = Pop(act);
        var at = caller.Sp;
        caller.Stack[at] = Call(JsValue.Object(callee!), receiver, arguments ?? []);
        caller.Sp = at + 1;
        return caller;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=58B1CE
    // Broiler-Falsified-If: it answers a record another number of steps out, or null for one that is there
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static JsEnvironment? Outward(JsEnvironment? scope, int steps)
    {
        while (steps-- > 0 && scope is not null)
        {
            scope = scope.Parent;
        }

        return scope;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=A648C0
    // Broiler-Falsified-If: it answers another truth value than the dispatch body's arm for the opcode pushes
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool Compared(JsOpcode opcode, in JsValue left, in JsValue right)
    {
        if (left.IsNumber && right.IsNumber)
        {
            var a = left.AsNumber();
            var b = right.AsNumber();

            return opcode switch
            {
                JsOpcode.LessThan => a < b,
                JsOpcode.LessThanOrEqual => a <= b,
                JsOpcode.GreaterThan => a > b,
                JsOpcode.GreaterThanOrEqual => a >= b,
                JsOpcode.StrictEquals or JsOpcode.LooseEquals => a == b,
                _ => a != b,
            };
        }

        return ComparedSlowly(opcode, left, right);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=8AF9FC
    // Broiler-Falsified-If: it answers another truth value, or charges another amount, than the dispatch body's arm for the opcode
    // Broiler-Human:        PENDING
    private bool ComparedSlowly(JsOpcode opcode, JsValue left, JsValue right)
    {
        switch (opcode)
        {
            case JsOpcode.StrictEquals:
            case JsOpcode.StrictNotEquals:
                ChargeComparison(left, right);
                return left.StrictlyEquals(right) == (opcode == JsOpcode.StrictEquals);

            case JsOpcode.LooseEquals:
            case JsOpcode.LooseNotEquals:
                return LooselyEquals(left, right) == (opcode == JsOpcode.LooseEquals);

            default:
                return Relational(opcode, left, right);
        }
    }
}

/// <summary>How a unit may be entered as a frame of a run.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=26A065
// Broiler-Human:        PENDING
[Flags]
internal enum JsEntered : byte
{
    None = 0,

    /// <summary>By a call.</summary>
    Called = 1,

    /// <summary>By a construction.</summary>
    Constructed = 2,

    /// <summary>With its arguments in an array, which its code reads.</summary>
    Arguments = 4,
}
