// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           27
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    Critical
// Criteria:         14/14
// Resource impact:  3/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>
/// One activation of a code unit the universal form runs: its entry values, its operand stack and scopes, and
/// where it stands, held where the collector can see them.
/// </summary>
/// <remarks>
/// <para>
/// <b>NO EMITTED FRAME HOLDS A REFERENCE</b> (rule X2): emitted code is handed addresses and numbers, and what a
/// routine it calls needs of the program is reached from here, by managed code. The activation is rooted by the
/// managed frame that entered the run and, while others run above it, by the one above through
/// <see cref="Caller"/>.
/// </para>
/// <para>
/// <b>The entry values are kept exactly as the dispatch loop received them</b>, because a step is
/// that loop, run from the instruction it is handed, and reads the same parameters on every call: an
/// arm that reads the receiver, the arguments or the frame reads what the interpreter would have read.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=5DF6F9
// Broiler-Falsified-If: an object a routine touches is reachable only from an emitted frame
// Broiler-Human:        PENDING
internal sealed unsafe class JsActivation
{
    /// <summary>Creates the activation for one entry into a unit.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=DA9A70
    // Broiler-Falsified-If: an activation is created with entry values other than the ones the dispatch loop was called with
    // Broiler-Human:        PENDING
    internal JsActivation(JsEngine engine, JsProgram program, int unitIndex, JsEnvironment? environment, JsValue thisValue, JsValue[] arguments,
        JsScriptFunction? self, JsValue newTarget, JsCell? thisBinding, JsFrame? frame)
    {
        Engine = engine;
        Program = program;
        UnitIndex = unitIndex;
        Code = program.Code;
        Environment = environment;
        ThisValue = thisValue;
        Arguments = arguments;
        Self = self;
        NewTarget = newTarget;
        ThisBinding = thisBinding;
        Frame = frame;
    }

    /// <summary>The engine, and so the realm, the unit runs in.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=86B4E1
    // Broiler-Human:        PENDING
    internal readonly JsEngine Engine;

    /// <summary>The verified program the unit belongs to.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=DBB148
    // Broiler-Human:        PENDING
    internal JsProgram Program;

    /// <summary>Which unit of <see cref="Program"/> is running.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=C451B6
    // Broiler-Human:        PENDING
    internal int UnitIndex;

    /// <summary>The program's code.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=FC891D
    // Broiler-Falsified-If: this is any array other than the program's own code section
    // Broiler-Human:        PENDING
    internal byte[] Code;

    /// <summary>The environment the unit was entered with.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=BFC025
    // Broiler-Human:        PENDING
    internal JsEnvironment? Environment;

    /// <summary>The receiver the unit was entered with.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=120678
    // Broiler-Human:        PENDING
    internal JsValue ThisValue;

    /// <summary>The actual arguments the unit was entered with.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=3A2AB5
    // Broiler-Human:        PENDING
    internal JsValue[] Arguments;

    /// <summary>The closure being run, or nothing for a program body.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=B5F0E3
    // Broiler-Human:        PENDING
    internal JsScriptFunction? Self;

    /// <summary>The <c>new.target</c> the unit was entered with.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=6AAA50
    // Broiler-Human:        PENDING
    internal JsValue NewTarget;

    /// <summary>The box a construction holds its <c>this</c> in, or nothing.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=4CCDB1
    // Broiler-Human:        PENDING
    internal JsCell? ThisBinding;

    /// <summary>The heap frame of a generator or async body, or nothing for an ordinary call.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=7F5E13
    // Broiler-Human:        PENDING
    internal readonly JsFrame? Frame;

    /// <summary>The operand stack, set by the entry and shared by every step.</summary>
    /// <remarks>
    /// <b>These four are fields rather than properties because a step reads each of them for every
    /// step it runs</b>, and they are written by the dispatch loop's entry and step boundary only.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=5C6FE1
    // Broiler-Falsified-If: a step runs over a stack other than the one the entry built or borrowed from the frame
    // Broiler-Human:        PENDING
    internal JsValue[] Stack = [];

    /// <summary>The scope chain, set by the entry and shared by every step.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=A0CC86
    // Broiler-Falsified-If: a step runs over a scope list other than the one the entry built or borrowed from the frame
    // Broiler-Human:        PENDING
    internal List<JsEnvironment> Scopes = null!;

    /// <summary>The operand stack height at the step boundary.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=1FED1E
    // Broiler-Falsified-If: a step starts at a height other than the one the previous step or the entry stopped at
    // Broiler-Human:        PENDING
    internal int Sp;

    /// <summary>The instruction the next step must start at.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Critical; Resources=1; Fingerprint=4E6E02
    // Broiler-Falsified-If: a handler starts a step at any offset other than this one
    // Broiler-Human:        PENDING
    internal int Pc;

    /// <summary>Whether the unit has left through a return or a suspension.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=05335F
    // Broiler-Falsified-If: a handler runs an instruction after the activation exited
    // Broiler-Human:        PENDING
    internal bool Exited;

    /// <summary>What the unit returned or suspended with.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=9AE3E3
    // Broiler-Human:        PENDING
    internal JsValue Result;

    /// <summary>
    /// Whether whoever drives this activation has charged each instruction before it runs, as the universal
    /// loop does; the dispatch body then does not charge it again.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=8F2832
    // Broiler-Falsified-If: an instruction of an activation this is true for runs uncharged
    // Broiler-Human:        PENDING
    internal bool Prepaid;

    /// <summary>Whether a call in tail position may leave the activation for its caller to make.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B497C1
    // Broiler-Human:        PENDING
    internal bool TailCalls;

    /// <summary>The activation's entry in the engine's call sites, whose offset a stack trace reads.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=83AB93
    // Broiler-Human:        PENDING
    internal JsStackSite? Site;

    /// <summary>For a frame that constructs, the object it is given, which is its answer unless it returns another.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=AF1B46
    // Broiler-Falsified-If: a call that is not a construction answers it
    // Broiler-Human:        PENDING
    internal JsObject? Made;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=CA4A90
    // Broiler-Human:        PENDING
    private JsUniversalPlane? plane;

    /// <summary>The operand stack as the value plane of a run.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=DE3496
    // Broiler-Falsified-If: it is a plane over a stack this activation had before
    // Broiler-Human:        PENDING
    internal JsUniversalPlane Plane() =>
        plane is { } made && ReferenceEquals(made.Stack, Stack) ? made : plane = new JsUniversalPlane(Stack);

    /// <summary>Whether the last step ended at a landing: a caught throw or a caught forced return.</summary>
    /// <remarks>
    /// <b>The dispatch loop sets it where it lands, and only outside the interpreter's own
    /// instantiation.</b> A landing truncates the operand stack to the region's height and pushes one
    /// value there, which may be below the instruction's own inputs, so what ran the step reads it to know
    /// where the activation goes on.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=3B3559
    // Broiler-Falsified-If: a step that landed leaves this false, or one that did not land leaves it true
    // Broiler-Human:        PENDING
    internal bool Landed;

    /// <summary>The exception a step caught at the wrapper, for the entering frame to raise.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=C651DA
    // Broiler-Falsified-If: an exception a step caught is dropped rather than raised by the managed frame that entered the emitted code
    // Broiler-Human:        PENDING
    internal Exception? Pending;

    /// <summary>The activation whose call this one is, or nothing for one a run was entered with.</summary>
    /// <remarks>
    /// <b>IT IS WHAT ROOTS THE CALLERS OF A RUN</b>: the run holds the innermost activation and each names the one
    /// below it, down to the one the entering method's frame holds.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=B4D511
    // Broiler-Falsified-If: a called activation names none, or one other than the activation whose call it is
    // Broiler-Human:        PENDING
    internal JsActivation? Caller;

    /// <summary>The script or module a direct call's caller was running, which its return restores.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=3F30FA
    // Broiler-Human:        PENDING
    internal string? CallerReferrer;

    /// <summary>
    /// Whether this direct callee is a sloppy plain function's call the engine recorded for the legacy
    /// <c>caller</c> and <c>arguments</c>, so its end gives the record back (JSC-257).
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=43EBE9
    // Broiler-Human:        PENDING
    internal bool LegacyRecorded;

    /// <summary>Records that the unit left, and with what.</summary>
    /// <remarks>
    /// <para>
    /// <b>It answers <c>default</c> because the dispatch loop's return value is not how a step's
    /// answer travels.</b> The value stays here, on the managed side, and the handler answers only
    /// the status that tells the emitted code to leave.
    /// </para>
    /// <para>
    /// <b>It is inlined, because its callers are the dispatch loop's leaving arms.</b> Two field
    /// writes behind a call cost the loop the argument registers and the call's own shadow space at
    /// every one of those arms, and that is paid out of the frame the block instantiation reserves.
    /// Inlined, the arms write the two fields where they stand.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=FB0D66
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal JsValue Exit(JsValue value)
    {
        Exited = true;
        Result = value;
        return default;
    }
}
