// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   9
// Annotated:        9/9
// Exempt:           6
// Human-reviewed:   0/9
// IP risk:          Low
// Security risk:    Critical
// Criteria:         6/6
// Resource impact:  5/10 max
// Unverified:       9
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Broiler.ECMAScript.Numbers;
using Broiler.VM.Profile.JavaScript.Format;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=7BBE7E
// Broiler-Human:        PENDING
internal sealed partial class JsEngine
{
    /// <summary>What runs a unit of a universal bytecode program, or null for an instance of any other form.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C9E01D
    // Broiler-Human:        PENDING
    private readonly IUbcUnitRunner? universalRunner;

    /// <summary>Whether the instance's form writes a pattern as machine code, and runs no other machine for one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D7B2F9
    // Broiler-Falsified-If: it answers no in an instance whose units are run as machine code
    // Broiler-Human:        PENDING
    internal bool WritesPatterns => OverCells;

    /// <summary>Writes a pattern in the instance's form, or answers null where there is no memory for it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8B5AA8
    // Broiler-Human:        PENDING
    internal UbcPatternCode? WritePattern(UbcPattern pattern) => universalRunner!.Write(pattern);

    /// <summary>Counts a look for a pattern, by who made it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FD6409
    // Broiler-Human:        PENDING
    internal void CountPattern(bool emitted) => counts?.CountPattern(emitted);

    /// <summary>The activation the universal runner is running, which the family's handlers step.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=378D29
    // Broiler-Falsified-If: it is not the activation of the innermost run while a handler of that run executes
    // Broiler-Human:        PENDING
    internal JsActivation? UniversalActivation { get; private set; }

    /// <summary>Runs one activation of a universal program: the engine's own prologue, then the composed form's runner.</summary>
    /// <remarks>
    /// A throw no region of the unit catches leaves the runner as the exception it is and unwinds through
    /// here, as it unwinds through the interpreter's own frames.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=5; Fingerprint=007065
    // Broiler-Falsified-If: an activation is entered at another instruction, height or scope than the interpreter would enter it at
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.NoInlining)]
    private JsValue RunUniversal(JsProgram program, int unitIndex, JsEnvironment? environment, JsValue thisValue, JsValue[] actualArguments,
        JsScriptFunction? self, JsValue newTarget, JsCell? thisBinding, JsFrame? frame, bool tailCalls)
    {
        // A FUNCTION WRITTEN OVER CELLS is run by its machine code from here to its end, and so are the ones it calls. One with
        // a typed body begins in that, and comes to its cells only if its arguments are not what the body assumes.
        if (OverCells && CellsOf(program, unitIndex) is { } cells && (frame is not null || !cells.Beside))
        {
            return RunOverCells(program, unitIndex, cells, environment, thisValue, actualArguments, self, newTarget, thisBinding, frame, tailCalls);
        }

        var universal = program.Universal!;
        var shape = universal.Verified.Units[unitIndex];
        var height = shape.ValueLocals + (int)shape.Unit.MaxValueHeight + 1;
        var act = frame is null
            ? Rent(program, unitIndex, height, environment, thisValue, actualArguments, self, newTarget, thisBinding)
            : new JsActivation(
                this, program, unitIndex, environment, thisValue, actualArguments, self, newTarget, thisBinding, frame) { Prepaid = true };

        act.TailCalls = tailCalls;
        act.Site = TopSite;
        act.Site.Running = act;

        if (frame is not null)
        {
            _ = ExecuteCore<JsEntryMode>(
                program, unitIndex, environment, thisValue, actualArguments, self, newTarget, thisBinding, frame, act);

            if (act.Stack.Length < height)
            {
                throw new JsAbort(JsAbortKind.InternalDefect, "a suspended frame's stack is shorter than its unit's height");
            }
        }

        var outer = UniversalActivation;
        UniversalActivation = act;

        try
        {
            while (true)
            {
                try
                {
                    return universalRunner!.Run(
                        universal.Verified, unitIndex, universal.Code.IndexOf[act.Pc], this, act.Plane()) switch
                    {
                        UbcRunEnd.Left => act.Result,
                        UbcRunEnd.Exhausted => throw new JsAbort(JsAbortKind.Exhausted, "the instruction allowance is spent"),
                        UbcRunEnd.Cancelled when !cancellation.IsCancellationRequested =>
                            throw new JsAbort(JsAbortKind.Exhausted, "a budget dimension was reached"),
                        UbcRunEnd.Cancelled => throw new JsAbort(JsAbortKind.Cancelled, "cancellation was requested"),
                        _ => throw new JsAbort(JsAbortKind.InternalDefect, "a universal unit ended as a defect"),
                    };
                }
                catch (JsThrow thrown) when (TryLand(act, act.Pc, thrown))
                {
                    // The handler's height, value and scopes stand in the activation, as after any landing, and
                    // the run goes on from its first instruction. A step's own throw never gets here: it lands
                    // inside the dispatch body, which finds no region either when it lets one through.
                    UniversalActivation = act;
                }
            }
        }
        finally
        {
            UniversalActivation = outer;

            if (frame is null)
            {
                Return(act, height);
            }
        }
    }

    /// <summary>
    /// Runs the instruction at <paramref name="pc"/> when it is one a few calls make, with its inputs from
    /// <paramref name="at"/> upward, or answers that the dispatch body has to.
    /// </summary>
    /// <remarks>
    /// Each arm calls what the dispatch body's arm for the opcode calls, in its order. What needs the body's
    /// own state - a suspension, a scope walk that finds nothing, a name through an eval view - is left to it.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=99A610
    // Broiler-Falsified-If: an arm answers another value, another order of effects or another strictness than the dispatch body's arm
    // Broiler-Human:        PENDING
    internal JsQuickAnswer Quick(JsActivation act, JsOpcode opcode, int pc, int at)
    {
        var stack = act.Stack;
        var code = act.Code;

        switch (opcode)
        {
            case JsOpcode.LoadUndefined: stack[at] = JsValue.Undefined; return JsQuickAnswer.Next;
            case JsOpcode.LoadNull: stack[at] = JsValue.Null; return JsQuickAnswer.Next;
            case JsOpcode.LoadTrue: stack[at] = JsValue.True; return JsQuickAnswer.Next;
            case JsOpcode.LoadFalse: stack[at] = JsValue.False; return JsQuickAnswer.Next;
            case JsOpcode.LoadConstant: stack[at] = act.Program.Constants[U16(code, pc)]; return JsQuickAnswer.Next;

            case JsOpcode.LoadThis when act.ThisBinding is null:
                stack[at] = act.ThisValue;
                return JsQuickAnswer.Next;

            case JsOpcode.LoadArgument:
                {
                    var index = U16(code, pc);
                    stack[at] = index < act.Arguments.Length ? act.Arguments[index] : JsValue.Undefined;
                    return JsQuickAnswer.Next;
                }

            case JsOpcode.LoadScoped:
                {
                    var record = Slot(act.Scopes, code[pc + 1], U16(code, pc + 1), out var found);

                    if (!found || record.Slots[U16(code, pc + 1)].IsEmpty)
                    {
                        return JsQuickAnswer.Step;
                    }

                    stack[at] = record.Slots[U16(code, pc + 1)];
                    return JsQuickAnswer.Next;
                }

            case JsOpcode.StoreScoped:
            case JsOpcode.InitialiseScoped:
                {
                    var record = Slot(act.Scopes, code[pc + 1], U16(code, pc + 1), out var found);

                    if (!found || (opcode == JsOpcode.StoreScoped && record.Slots[U16(code, pc + 1)].IsEmpty))
                    {
                        return JsQuickAnswer.Step;
                    }

                    record.Slots[U16(code, pc + 1)] = stack[at];
                    return JsQuickAnswer.Next;
                }

            case JsOpcode.PushScope:
                act.Scopes.Add(new JsEnvironment(U16(code, pc), act.Scopes[^1]));
                return JsQuickAnswer.Next;

            case JsOpcode.PopScope:
                act.Scopes.RemoveAt(act.Scopes.Count - 1);
                return JsQuickAnswer.Next;

            case JsOpcode.CopyScope:
                act.Scopes[^1] = act.Scopes[^1].Copy(U16(code, pc));
                return JsQuickAnswer.Next;

            case JsOpcode.Return: act.Exit(stack[at]); return JsQuickAnswer.Leave;
            case JsOpcode.ReturnUndefined: act.Exit(JsValue.Undefined); return JsQuickAnswer.Leave;
            case JsOpcode.JumpIfFalse: return stack[at].ToBooleanValue() ? JsQuickAnswer.Next : JsQuickAnswer.Taken;
            case JsOpcode.JumpIfTrue: return stack[at].ToBooleanValue() ? JsQuickAnswer.Taken : JsQuickAnswer.Next;
            case JsOpcode.Not: stack[at] = JsValue.Boolean(!stack[at].ToBooleanValue()); return JsQuickAnswer.Next;
            case JsOpcode.TypeOf: stack[at] = JsValue.String(stack[at].TypeOf()); return JsQuickAnswer.Next;

            case JsOpcode.Increment:
            case JsOpcode.Decrement:
                stack[at] = NumericStep(stack[at], opcode == JsOpcode.Increment);
                return JsQuickAnswer.Next;

            case JsOpcode.ToNumeric:
                stack[at] = ToNumeric(stack[at]);
                return JsQuickAnswer.Next;

            case JsOpcode.Add:
                stack[at] = stack[at].IsNumber && stack[at + 1].IsNumber
                    ? JsValue.Number(stack[at].AsNumber() + stack[at + 1].AsNumber())
                    : Add(stack[at], stack[at + 1]);
                return JsQuickAnswer.Next;

            case JsOpcode.Subtract when stack[at].IsNumber && stack[at + 1].IsNumber:
                stack[at] = JsValue.Number(stack[at].AsNumber() - stack[at + 1].AsNumber());
                return JsQuickAnswer.Next;

            case JsOpcode.Multiply when stack[at].IsNumber && stack[at + 1].IsNumber:
                stack[at] = JsValue.Number(stack[at].AsNumber() * stack[at + 1].AsNumber());
                return JsQuickAnswer.Next;

            case JsOpcode.Divide when stack[at].IsNumber && stack[at + 1].IsNumber:
                stack[at] = JsValue.Number(stack[at].AsNumber() / stack[at + 1].AsNumber());
                return JsQuickAnswer.Next;

            case JsOpcode.Remainder when stack[at].IsNumber && stack[at + 1].IsNumber:
                stack[at] = JsValue.Number(stack[at].AsNumber() % stack[at + 1].AsNumber());
                return JsQuickAnswer.Next;

            case JsOpcode.LessThan:
            case JsOpcode.LessThanOrEqual:
            case JsOpcode.GreaterThan:
            case JsOpcode.GreaterThanOrEqual:
                {
                    if (!stack[at].IsNumber || !stack[at + 1].IsNumber)
                    {
                        stack[at] = JsValue.Boolean(Relational(opcode, stack[at], stack[at + 1]));
                        return JsQuickAnswer.Next;
                    }

                    var left = stack[at].AsNumber();
                    var right = stack[at + 1].AsNumber();
                    stack[at] = JsValue.Boolean(opcode switch
                    {
                        JsOpcode.LessThan => left < right,
                        JsOpcode.LessThanOrEqual => left <= right,
                        JsOpcode.GreaterThan => left > right,
                        _ => left >= right,
                    });
                    return JsQuickAnswer.Next;
                }

            case JsOpcode.StrictEquals:
            case JsOpcode.StrictNotEquals:
                ChargeComparison(stack[at], stack[at + 1]);
                stack[at] = JsValue.Boolean(stack[at].StrictlyEquals(stack[at + 1]) == (opcode == JsOpcode.StrictEquals));
                return JsQuickAnswer.Next;

            case JsOpcode.LooseEquals:
            case JsOpcode.LooseNotEquals:
                stack[at] = JsValue.Boolean(LooselyEquals(stack[at], stack[at + 1]) == (opcode == JsOpcode.LooseEquals));
                return JsQuickAnswer.Next;

            case JsOpcode.BitwiseOr:
            case JsOpcode.BitwiseAnd:
            case JsOpcode.BitwiseXor:
            case JsOpcode.ShiftLeft:
            case JsOpcode.ShiftRight:
            case JsOpcode.ShiftRightUnsigned:
                stack[at] = Bitwise(opcode, stack[at], stack[at + 1]);
                return JsQuickAnswer.Next;

            case JsOpcode.GetProperty:
                stack[at] = GetNamed(in stack[at], act.Program, pc, act.Program.Names[U16(code, pc)]);
                return JsQuickAnswer.Next;

            case JsOpcode.SetProperty:
                SetNamed(in stack[at], act.Program, pc, act.Program.Names[U16(code, pc)], in stack[at + 1], act.Program.Functions[act.UnitIndex].IsStrictAt(pc));
                stack[at] = stack[at + 1];
                return JsQuickAnswer.Next;

            case JsOpcode.GetIndex:
                stack[at] = GetIndexed(stack[at], stack[at + 1]);
                return JsQuickAnswer.Next;

            case JsOpcode.SetIndex:
                SetIndexed(stack[at], stack[at + 1], stack[at + 2], act.Program.Functions[act.UnitIndex].IsStrictAt(pc));
                stack[at] = stack[at + 2];
                return JsQuickAnswer.Next;

            case JsOpcode.LoadGlobal:
                stack[at] = GetGlobal(act.Program, pc, act.Program.Names[U16(code, pc)], orUndefined: false);
                return JsQuickAnswer.Next;

            case JsOpcode.StoreGlobal:
                SetGlobal(act.Program, pc, act.Program.Names[U16(code, pc)], stack[at], act.Program.Functions[act.UnitIndex].IsStrictAt(pc));
                return JsQuickAnswer.Next;

            case JsOpcode.NewObject:
                stack[at] = JsValue.Object(new JsObject(Realm.ObjectPrototype));
                return JsQuickAnswer.Next;

            // A call that may be made by this activation's caller is the dispatch body's to recognise.
            case JsOpcode.Call when !act.TailCalls || !act.Program.Functions[act.UnitIndex].IsStrict:
                stack[at] = Call(stack[at], stack[at + 1], Taken(stack, at + 2, code[pc + 1]));
                return JsQuickAnswer.Next;

            case JsOpcode.Construct:
                stack[at] = Construct(stack[at], Taken(stack, at + 1, code[pc + 1]));
                return JsQuickAnswer.Next;

            default:
                return JsQuickAnswer.Step;
        }

        static JsValue[] Taken(JsValue[] stack, int from, int count) =>
            count == 0 ? [] : stack.AsSpan(from, count).ToArray();
    }

    /// <summary>Runs one of the family's own instructions, whose words are Numbers and truth values.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=8A63FA
    // Broiler-Falsified-If: a row answers another value than the JavaScript instruction it was written for gives the same operands
    // Broiler-Human:        PENDING
    internal UbcStatus Typed(JsActivation act, ref UbcActivation activation, byte row, ulong operand, int pc)
    {
        var words = activation.Words;
        var word = activation.WordArgs;
        var stack = act.Stack;
        var at = activation.ValueArgs;

        if (pc >= 0)
        {
            act.Pc = pc;
        }

        double Number(int below) => BitConverter.UInt64BitsToDouble(words[word + below]);

        switch (row)
        {
            case JsUniversalTyping.IsNumberParameter:
                return JsFamily.IsNumberParameter(ref activation, operand);

            case JsUniversalTyping.NumberParameter:
                return JsFamily.NumberParameter(ref activation, operand);

            case JsUniversalTyping.Parameter:
                stack[at] = act.Scopes[0].Slots[(int)operand];
                return UbcStatus.Next;

            case JsUniversalTyping.BoxNumber:
                stack[at] = JsValue.Number(Number(0));
                return UbcStatus.Next;

            case JsUniversalTyping.BoxTruth:
                stack[at] = JsValue.Boolean((uint)words[word] != 0);
                return UbcStatus.Next;

            case JsUniversalTyping.UnboxNumber:
                if (!stack[at].IsNumber)
                {
                    throw new JsAbort(JsAbortKind.InternalDefect, "a typed body took a value that is not a Number for one");
                }

                words[word] = BitConverter.DoubleToUInt64Bits(stack[at].AsNumber());
                return UbcStatus.Next;

            case JsUniversalTyping.LoadOuter:
            case JsUniversalTyping.StoreOuter:
            case JsUniversalTyping.InitialiseOuter:
                {
                    var slot = (int)(operand >> 8);
                    var record = Slot(act.Scopes, (int)(operand & 0xFF), slot, out var found);

                    if (!found)
                    {
                        throw new JsAbort(JsAbortKind.InternalDefect, "a typed body's scoped instruction named no slot");
                    }

                    if (row != JsUniversalTyping.InitialiseOuter && record.Slots[slot].IsEmpty)
                    {
                        ThrowReferenceError("Cannot access a binding before initialisation");
                    }

                    if (row == JsUniversalTyping.LoadOuter)
                    {
                        stack[at] = record.Slots[slot];
                    }
                    else
                    {
                        record.Slots[slot] = stack[at];
                    }

                    return UbcStatus.Next;
                }

            case JsUniversalTyping.LoadEmpty:
                stack[at] = JsValue.Empty;
                return UbcStatus.Next;

            case JsUniversalTyping.RequireInitialised:
                if (stack[at].IsEmpty)
                {
                    ThrowReferenceError("Cannot access a binding before initialisation");
                }

                return UbcStatus.Next;

            case JsUniversalTyping.ReturnNumber:
                return JsFamily.ReturnNumber(ref activation, operand);

            case JsUniversalTyping.GetIndexNumber:
                stack[at] = GetIndexed(stack[at], JsValue.Number(Number(0)));
                return UbcStatus.Next;

            case JsUniversalTyping.SetIndexNumber:
                SetIndexed(stack[at], JsValue.Number(Number(0)), stack[at + 1], act.Program.Functions[act.UnitIndex].IsStrictAt(pc));
                stack[at] = stack[at + 1];
                return UbcStatus.Next;

            default:
                {
                    var opcode = JsUniversalTyping.Computed[row - JsUniversalTyping.ComputedFirst];
                    var answer = opcode switch
                    {
                        JsOpcode.Remainder => Number(0) % Number(1),
                        JsOpcode.Exponent => MathKernels.Power(Number(0), Number(1)),
                        _ => Bitwise(opcode, JsValue.Number(Number(0)), JsValue.Number(Number(1))).AsNumber(),
                    };
                    words[word] = BitConverter.DoubleToUInt64Bits(answer);
                    return UbcStatus.Next;
                }
        }
    }

    /// <summary>
    /// Refuses a guest-loaded program whose output form is not this instance's, and maps one that is.
    /// </summary>
    /// <remarks>
    /// <b>A NESTED LOAD IS THE ONE ROUTE BY WHICH A SECOND FORM COULD ENTER A RUNNING INSTANCE</b>,
    /// because the composition's provider compiled it after instantiation checked the first. A
    /// mismatch is this profile's defect or a provider's, never the guest's, so it is an internal
    /// defect rather than a language error. The page is mapped here as well, so a program that
    /// cannot be mapped is refused where it was loaded rather than at its first call.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=B0ABA7
    // Broiler-Falsified-If: a guest-loaded program of the other form, or of the numeric manifest's machine code, runs in this instance
    // Broiler-Human:        PENDING
    private void RequireInstanceForm(JsProgram loaded)
    {
        if (JsNativeExecution.CarriesEmittedCode(loaded) || (loaded.Universal is null) != (universalRunner is null))
        {
            throw new JsAbort(
                JsAbortKind.InternalDefect,
                "a guest-loaded program's output form differs from its instance's form");
        }

        if (loaded.Universal is { } universal && (!universalRunner!.Prepare(universal.Verified) || !CellsLie(loaded, universalRunner)))
        {
            throw new JsAbort(JsAbortKind.InternalDefect, "emitted code could not be mapped");
        }
    }
}

/// <summary>What <see cref="JsEngine.Quick"/> answered.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AEF077
// Broiler-Human:        PENDING
internal enum JsQuickAnswer : byte
{
    /// <summary>The instruction has not run, and the dispatch body is to run it.</summary>
    Step = 0,

    /// <summary>It ran, and the next one follows.</summary>
    Next = 1,

    /// <summary>It ran, and its branch is taken.</summary>
    Taken = 2,

    /// <summary>It ran, and the activation is over.</summary>
    Leave = 3,
}
