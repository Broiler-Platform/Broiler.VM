// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=TBF
// Broiler-Human:        PENDING
internal sealed partial class JsEngine
{
    /// <summary>What runs a unit of a universal bytecode program, or null for an instance of any other form.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private readonly IUbcUnitRunner? universalRunner;

    /// <summary>The activation the universal runner is running, which the family's handlers step.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: it is not the activation of the innermost run while a handler of that run executes
    // Broiler-Human:        PENDING
    internal JsNativeActivation? UniversalActivation { get; private set; }

    /// <summary>Runs one activation of a universal program: the engine's own prologue, then the composed form's runner.</summary>
    /// <remarks>
    /// A throw no region of the unit catches leaves the runner as the exception it is and unwinds through
    /// here, as it unwinds through the interpreter's own frames.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=5; Fingerprint=TBF
    // Broiler-Falsified-If: an activation is entered at another instruction, height or scope than the interpreter would enter it at
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.NoInlining)]
    private JsValue RunUniversal(JsProgram program, int unitIndex, JsEnvironment? environment, JsValue thisValue, JsValue[] actualArguments,
        JsScriptFunction? self, JsValue newTarget, JsCell? thisBinding, JsFrame? frame, bool tailCalls)
    {
        var universal = program.Universal!;
        var height = (int)universal.Verified.Units[unitIndex].Unit.MaxValueHeight + 1;
        var act = new JsNativeActivation(
            this, program, unitIndex, environment, thisValue, actualArguments, self, newTarget, thisBinding, frame)
        {
            Prepaid = true,
            TailCalls = tailCalls,
        };

        if (frame is null)
        {
            act.Stack = new JsValue[height];
            act.Scopes = new List<JsEnvironment>(4) { environment! };
            act.Pc = (int)program.Functions[unitIndex].CodeOffset;
        }
        else
        {
            _ = ExecuteCore<JsNativeEntry>(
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
            return universalRunner!.Run(
                universal.Verified, unitIndex, universal.Code.IndexOf[act.Pc], this, new JsUniversalPlane(act.Stack)) switch
            {
                UbcRunEnd.Left => act.Result,
                UbcRunEnd.Exhausted => throw new JsAbort(JsAbortKind.Exhausted, "the instruction allowance is spent"),
                UbcRunEnd.Cancelled when !cancellation.IsCancellationRequested =>
                    throw new JsAbort(JsAbortKind.Exhausted, "a budget dimension was reached"),
                UbcRunEnd.Cancelled => throw new JsAbort(JsAbortKind.Cancelled, "cancellation was requested"),
                _ => throw new JsAbort(JsAbortKind.InternalDefect, "a universal unit ended as a defect"),
            };
        }
        finally
        {
            UniversalActivation = outer;
        }
    }
}
