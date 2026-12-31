// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   19
// Annotated:        19/19
// Exempt:           11
// Human-reviewed:   0/19
// IP risk:          Low
// Security risk:    High
// Criteria:         5/5
// Resource impact:  2/10 max
// Unverified:       19
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using Broiler.ECMAScript.Numbers;
using Broiler.VM.Profile.JavaScript.Format;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7BBE7E
// Broiler-Human:        PENDING
internal sealed partial class JsEngine
{
    /// <summary>What entering a guest function costs beside its instruction.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=26AF6A
    // Broiler-Human:        PENDING
    internal const int EnterCost = (int)CallCharge;

    private readonly Stack<JsCellRun> cellRuns = new();

    private JsMemory? memory;

    /// <summary>The memory scopes, functions and frames of a native run lie in, which an instance has once one has begun.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=19EB70
    // Broiler-Human:        PENDING
    internal JsMemory Memory => memory ??= new JsMemory(this, meter, handleStress);

    /// <summary>Whether a cell lies here as emitted code was written for, asked before a program with such code runs.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DEFDD5
    // Broiler-Human:        PENDING
    internal static bool CellsLie(JsProgram program, IUbcUnitRunner runner) => program.Universal!.Entry(runner) == 0 || JsValueCell.Lies();

    /// <summary>The unit's cells, where this run has emitted code over them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=70BD71
    // Broiler-Human:        PENDING
    internal JsCellUnit? CellsOf(JsProgram program, int unit) =>
        OverCells && program.Universal is { } universal && universal.Entry(universalRunner!) != 0 ? universal.Cells(unit) : null;

    /// <summary>Everything a run needs to know of a program's units, where emitted code can read it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=3F52FD
    // Broiler-Falsified-If: a row holds another unit's address, or an offset of arguments its cells do not have
    // Broiler-Human:        PENDING
    internal unsafe JsProgramRows RowsOf(JsMemory memory, JsProgram program, int index)
    {
        var universal = program.Universal!;

        if (universal.Entry(universalRunner!) == 0)
        {
            throw new JsAbort(JsAbortKind.InternalDefect, "a program without emitted code reached a run over cells");
        }

        var count = program.Functions.Length;
        var constants = program.Constants;
        var sites = 0;

        for (var unit = 0; unit < count; unit++)
        {
            sites += universal.Cells(unit)?.Sites.Length ?? 0;
        }

        var stubs = new nint[4];

        for (var stub = 0; stub < stubs.Length; stub++)
        {
            stubs[stub] = universal.Stub(universalRunner!, (UbcCellStub)stub);
        }

        var pinned = JsMemory.RowMemory(count, constants.Length, sites, out var rows, out var held, out var remembered);
        var site = remembered;
        var units = new JsUnitRow?[count];

        for (var constant = 0; constant < constants.Length; constant++)
        {
            memory.Write(held + constant, in constants[constant]);
        }

        for (var unit = 0; unit < count; unit++)
        {
            if (universal.Cells(unit) is not { } cells)
            {
                continue;
            }

            var row = rows + (unit * UbcUnitRow.Bytes);
            var code = program.Functions[unit];
            var front = universal.Front(universalRunner!, unit);
            var entered = universal.Entered[unit];
            var keeps = cells.Kept == 0 && (code.BindsParameters || (entered & JsEntered.Arguments) != 0);
            var called = front != 0 && (entered & JsEntered.Called) != 0;
            *(nint*)(row + UbcUnitRow.Code) = front;
            *(JsValueCell**)(row + UbcUnitRow.Held) = held;
            *(long*)(row + UbcUnitRow.First) = cells.Kept != 0 ? cells.KeptAt * JsValueCell.Bytes : cells.Flat ? cells.Bindings * JsValueCell.Bytes : 0;
            *(byte**)(row + UbcUnitRow.Sites) = site;
            site += cells.Sites.Length * UbcSite.Bytes;
            JsMemory.Name(row, index, unit);
            units[unit] = new JsUnitRow
            {
                Program = program, Unit = unit, Code = code, Cells = cells, At = row, FrameBytes = (cells.Cells * JsValueCell.Bytes) + UbcCellFrame.Bytes,
                Called = called, KeepsArguments = keeps, Fast = called && !keeps, Stubs = stubs, Begins = universal.AddressOf(universalRunner!, unit, (int)code.CodeOffset),
            };
        }

        return new JsProgramRows(program, units, pinned, held, remembered, sites);
    }

    /// <summary>Runs one activation over cells, from its beginning or from where its frame was suspended.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2C2E45
    // Broiler-Falsified-If: an activation is entered at another instruction, height or scope than the bytecode form would enter it at
    // Broiler-Human:        PENDING
    private JsValue RunOverCells(JsProgram program, int unit, JsCellUnit cells, JsEnvironment? environment, JsValue thisValue, JsValue[] arguments, JsScriptFunction? self,
        JsValue newTarget, JsCell? thisBinding, JsFrame? frame, bool tailCalls)
    {
        var beside = new JsFrameBeside
        {
            Arguments = arguments, ThisBinding = thisBinding, NewTarget = newTarget, Frame = frame, Self = self, TailCalls = tailCalls,
        };

        if (frame is null)
        {
            return RunCells(program, unit, environment!, 1, thisValue, beside, [], 0, (int)program.Functions[unit].CodeOffset, cells.Flat);
        }

        var act = new JsActivation(this, program, unit, environment, thisValue, arguments, self, newTarget, thisBinding, frame);
        Resume(act, frame);
        return RunCells(program, unit, frame.Scopes[^1], frame.Scopes.Count, thisValue, beside, act.Stack, act.Sp, act.Pc, flat: false);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A3E0E2
    // Broiler-Falsified-If: a frame of the run stands after it
    // Broiler-Human:        PENDING
    private JsValue RunCells(JsProgram program, int unit, JsEnvironment environment, int records, JsValue thisValue, JsFrameBeside beside, JsValue[] operands, int height, int pc,
        bool flat)
    {
        if (!cellRuns.TryPop(out var run))
        {
            run = new JsCellRun(this);
        }

        var deferred = defers;

        try
        {
            run.Begin(program, unit, environment, records, thisValue, beside, operands, height, flat);
            JsCellRoutines.Run(run, universalRunner!, run.At(pc));

            // A frame that suspended was not left the way that adds this.
            owed += run.Entering();

            if (run.Failure is { } failure)
            {
                throw failure;
            }

            SettleUnless(deferred);
            return run.Result;
        }
        finally
        {
            defers = deferred;
            run.End();

            if (!deferred)
            {
                ReleaseKept();
            }

            cellRuns.Push(run);

            // A HOST THAT ASKS WHAT WAS COLLECTED asks the .NET collector, and our table must not hold what the guest let go of.
            if (registries.Count != 0 && Memory.Running is null)
            {
                Memory.Collect();
            }
        }
    }

    /// <summary>
    /// Runs an activation that began in its unit's typed body from <paramref name="pc"/> to its end over cells. The instruction there was counted by
    /// the code that handed it over, and is counted again.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=719694
    // Broiler-Human:        PENDING
    internal void GoOnOverCells(JsActivation act, JsCellUnit cells, int pc)
    {
        owed--;
        counts?.TakeBackRoutine(act.Code[pc]);
        act.Exit(RunCells(
            act.Program, act.UnitIndex, act.Scopes[^1], act.Scopes.Count, act.ThisValue,
            new JsFrameBeside
            {
                Arguments = act.Arguments, ThisBinding = act.ThisBinding, NewTarget = act.NewTarget, Self = act.Self, TailCalls = act.TailCalls,
            },
            act.Stack, Math.Min(act.Stack.Length, (int)act.Program.Functions[act.UnitIndex].MaxOperandStack), pc, cells.Flat));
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=4E54DC
    // Broiler-Falsified-If: a frame goes on anywhere but after the instruction it left at, or at the handler around that
    // Broiler-Human:        PENDING
    private void Resume(JsActivation act, JsFrame frame)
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=43C9EC
    // Broiler-Falsified-If: a finally that does not cover the offset runs, or one that does is passed over
    // Broiler-Human:        PENDING
    private static bool TryLand(JsActivation act, JsReturnSignal forced)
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

    /// <summary>What a frame has that few do, and that is no guest value or is only asked for by a routine.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7CBE36
    // Broiler-Human:        PENDING
    internal sealed class JsFrameBeside
    {
        /// <summary>The arguments, which are made values of when somebody asks for them so.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=D799A8
        // Broiler-Human:        PENDING
        internal JsValue[] Arguments
        {
            get => arguments ??= Passed == 0 ? [] : Memory!.Values(Passed);
            init => arguments = value;
        }

        /// <summary>The record they were passed in, or zero: nothing was passed, or it was passed as values.</summary>
        internal ulong Passed { get; init; }

        internal JsMemory? Memory { get; init; }

        private JsValue[]? arguments;

        internal JsCell? ThisBinding;

        internal JsValue NewTarget;

        /// <summary>The function, where it is not the block the frame was entered through.</summary>
        internal JsScriptFunction? Self;

        /// <summary>The suspended activation this one goes on, if it is one.</summary>
        internal JsFrame? Frame;

        internal bool TailCalls = true;

        /// <summary>Where the frame really returns to, once <see cref="UbcCellStub.Beside"/> has let go of this.</summary>
        internal nint Back;
    }

    /// <summary>A frame as somebody who looks at it from outside is told of it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F53B08
    // Broiler-Human:        PENDING
    internal readonly record struct JsFrameSeen(JsUnitRow Row, JsScriptFunction? Function, int Passed, nint At, JsFrameBeside? Beside, int Depth);

    /// <summary>Every sloppy plain function's frame that stands now, the innermost first: those the host's calls recorded, and those a run over cells has.</summary>
    /// <remarks>
    /// A frame over cells is not recorded when it is entered, because only the legacy <c>caller</c> and <c>arguments</c> ever ask. Those of a run stand above the record of the
    /// activation the run began in.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=79666A
    // Broiler-Human:        PENDING
    private List<LegacyFrame> LegacyFrames()
    {
        var frames = new List<LegacyFrame>(legacyFrames);

        for (var at = 0; at < siteCount; at++)
        {
            if (sites[at].Run is not { } run)
            {
                continue;
            }

            var seen = run.Seen();

            for (var above = 0; above < seen.Count - 1; above++)
            {
                if (seen[above] is { Function: { LegacyReflective: true } function } frame)
                {
                    frames.Add(new LegacyFrame(function, run.Given(in frame), frame.Passed, run.Record(in frame), frame.Depth));
                }
            }

            // The activation the run began in was recorded with the record it was called with, whose parameters may be the frame's own cells now.
            var began = frames.FindIndex(frame => frame.Depth == run.DepthOfRoot && ReferenceEquals(frame.Function, seen[^1].Function));

            if (began >= 0)
            {
                frames[began] = frames[began] with { Holder = run.Record(seen[^1]) };
            }
        }

        frames.Sort(static (left, right) => right.Depth.CompareTo(left.Depth));
        return frames;
    }
}

