// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   53
// Annotated:        53/53
// Exempt:           36
// Human-reviewed:   0/53
// IP risk:          Low
// Security risk:    Critical
// Criteria:         36/33
// Resource impact:  5/10 max
// Unverified:       53
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Linq;
using Broiler.VM.Abstractions;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.Bytecode;

/// <summary>
/// The meter the loop and the family's handlers charge through: fuel is counted toward the family's
/// uncharged-work bound here, so a handler's own charges and the loop's are one count and one poll
/// governs both.
/// </summary>
// Broiler-AI:           Origin=AI; Spec=ADR-0007; IP=Low; Security=High; Resources=0; Fingerprint=622222
// Broiler-Falsified-If: fuel charged since the last poll can exceed the family's bound, or a handler's fuel charge escapes the count
// Broiler-Human:        PENDING
internal sealed class UbcLoopMeter : IVmMeter
{
    private readonly IVmMeter inner;
    private readonly ulong bound;
    private ulong since;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=547CDA
    // Broiler-Human:        PENDING
    internal UbcLoopMeter(IVmMeter inner, uint bound)
    {
        this.inner = inner;

        // A family that declares no bound still gets polled: cancellation must be observable.
        this.bound = bound == 0 ? 4096UL : bound;
    }

    /// <summary>True when the last refusal came from a poll rather than from a charge.</summary>
    internal bool Stopped { get; private set; }

    /// <summary>The meter the core handed the step.</summary>
    internal IVmMeter Inner => inner;

    /// <summary>Charges <paramref name="amount"/> of fuel, polling whenever the count reaches the bound.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=279C20
    // Broiler-Falsified-If: a charge is split so that work since the last poll passes the bound, or a refused piece is answered as spent
    // Broiler-Human:        PENDING
    internal bool Spend(ulong amount)
    {
        while (amount > 0)
        {
            if (since == bound && !Poll())
            {
                return false;
            }

            var piece = Math.Min(amount, bound - since);

            if (!inner.TryCharge(VmBudgetDimension.Fuel, piece))
            {
                Stopped = false;
                return false;
            }

            since += piece;
            amount -= piece;
        }

        return true;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=78EF54
    // Broiler-Falsified-If: fuel a handler charges reaches the core's meter without being counted toward the bound
    // Broiler-Human:        PENDING
    public bool TryCharge(VmBudgetDimension dimension, ulong amount)
    {
        if (dimension == VmBudgetDimension.Fuel)
        {
            return Spend(amount);
        }

        var charged = inner.TryCharge(dimension, amount);
        Stopped = false;
        return charged;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1AB442
    // Broiler-Human:        PENDING
    public bool Poll()
    {
        since = 0;

        if (inner.Poll())
        {
            return true;
        }

        Stopped = true;
        return false;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2DD6F6
    // Broiler-Human:        PENDING
    public void ReportRetained(VmBudgetDimension dimension, ulong amount) => inner.ReportRetained(dimension, amount);

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=25888A
    // Broiler-Human:        PENDING
    public void ReportReleased(VmBudgetDimension dimension, ulong amount) => inner.ReportReleased(dimension, amount);
}

/// <summary>Whether the loop runs to the operation's end, or stops where emitted code continues.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2DC4CC
// Broiler-Human:        PENDING
internal interface IUbcPace
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AD950E
    // Broiler-Human:        PENDING
    static abstract bool Stops { get; }
}

/// <summary>The bytecode form's pace.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D78B64
// Broiler-Human:        PENDING
internal struct UbcWholeRun : IUbcPace
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=163D9B
    // Broiler-Human:        PENDING
    public static bool Stops => false;
}

/// <summary>A native form's pace.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0EC0A8
// Broiler-Human:        PENDING
internal struct UbcSpan : IUbcPace
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=12F2E6
    // Broiler-Human:        PENDING
    public static bool Stops => true;
}

/// <summary>
/// The dispatch loop: one per operation, generic over the family so the loop specialises per family
/// and reaches the family's handlers through static members with no interface dispatch.
/// </summary>
/// <remarks>
/// <para>
/// <b>One CLR frame whatever the guest's depth.</b> Frames are <see cref="UbcFrameRecord"/> values in an
/// array the operation owns; a call pushes one and a return pops one, and <c>CallDepth</c> is charged
/// per push and released per pop, so a guest recursion is refused by the meter and never by the
/// process's stack.
/// </para>
/// <para>
/// <b>The heights are the walk's.</b> Every instruction carries its planes' operand heights, so the
/// loop keeps no stack pointer: a frame's operand top at an instruction is its stack base plus that
/// instruction's height. A handler writes its outputs at the argument bases and cannot move a top.
/// </para>
/// <para>
/// <b>Fuel before effects.</b> Every instruction charges its row's cost before anything it does, the
/// common rows one each; a frame's entry charges its unit's <see cref="UbcUnitCode.FrameFuel"/> with
/// it, and unwinding a unit per region it looks at and per frame it leaves. The loop polls at the
/// family's declared bound.
/// </para>
/// <para>
/// <b>A parked operation holds no depth.</b> A suspension gives its frames' <c>CallDepth</c> back
/// and a resumption charges it again before any frame stands, because the core may drop a parked
/// continuation outside any step, where nothing could give it back.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; Spec=ADR-0013; IP=Low; Security=Critical; Resources=5; Fingerprint=D44C3E
// Broiler-Falsified-If: an instruction's effect happens before its fuel is charged, a frame is pushed without CallDepth being charged, or a slot is read or written outside the heights the walk proved
// Broiler-Human:        PENDING
internal sealed class UbcInterpreter<TFamily> : UbcMachine where TFamily : struct, IUbcFamily
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=914772
    // Broiler-Human:        PENDING
    private const int FrameBytes = UbcFrameRecord.Bytes;

    private readonly UbcInstance instance;
    private readonly UbcLoopMeter meter;
    private readonly IVmHostCapabilityInvoker capabilities;
    private ulong[] words = [];
    private IUbcValuePlane values = null!;
    private UbcFrameRecord[] frames = [];
    private int depth;

    // The frames' programs. A frame has its caller's number, or the next one when it is of another program, so the
    // numbers in use are the ones up to the top frame's.
    private UbcVerifiedProgram[] programs = new UbcVerifiedProgram[1];

    // How many frames CallDepth is charged for: the frames that stand, and in a native form whatever emitted code has
    // since returned from, which it may push again without asking.
    private int paid;

    // Set for a start unit's run: its return at the bottom frame completes the instantiation step and
    // asks the family for no completion payload, which nobody would read.
    private bool starting;

    // The native form's emitted code, or null for the loop itself.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=76F839
    // Broiler-Human:        PENDING
    private readonly UbcCodeRunner? code;

    // What executes each instruction is counted here, or null when nobody asked.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D174AC
    // Broiler-Human:        PENDING
    private readonly UbcInstructionCounts? counts;

    // Set when the counts refused an instruction, which ends the operation.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BD8D40
    // Broiler-Human:        PENDING
    private bool notNative;

    // The instructions the loop may stay among before it hands the operation back to emitted code.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1A0584
    // Broiler-Human:        PENDING
    private int spanFrom;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D8E285
    // Broiler-Human:        PENDING
    private int spanTo;

    // Whether an operation a native form drives goes on, and the step it ended with when it does not.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1226B9
    // Broiler-Human:        PENDING
    private bool running;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=639A2B
    // Broiler-Human:        PENDING
    private VmExecutionStep ended;

    // Set for a run an IUbcUnitRunner started, the only one a handler may leave.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0C56EC
    // Broiler-Human:        PENDING
    private bool hosted;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=40CA5C
    // Broiler-Human:        PENDING
    private bool left;


    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8E7542
    // Broiler-Human:        PENDING
    internal UbcInterpreter(UbcInstance instance, IVmMeter meter, IVmHostCapabilityInvoker capabilities, uint pollBound, UbcCodeRunner? code, UbcInstructionCounts? counts)
        : this(instance, new UbcLoopMeter(meter, pollBound), capabilities, code, counts)
    {
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=846958
    // Broiler-Human:        PENDING
    internal UbcInterpreter(UbcInstance instance, UbcLoopMeter meter, IVmHostCapabilityInvoker capabilities, UbcCodeRunner? code, UbcInstructionCounts? counts)
    {
        this.code = code;
        this.counts = counts;
        this.instance = instance;
        this.meter = meter;
        this.capabilities = capabilities;
    }

    /// <summary>Runs the entry unit <paramref name="unit"/>, its parameters bound by the family from the entry's name.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=DBE661
    // Broiler-Falsified-If: an entry unit runs with locals the family did not bind left holding a previous operation's values
    // Broiler-Human:        PENDING
    internal VmExecutionStep Start(int unit, ReadOnlySpan<byte> name)
    {
        // The count of work since the last poll starts from a poll of its own: whatever the core's
        // meter already holds is not this loop's to know.
        if (!meter.Poll())
        {
            return Stop();
        }

        values = TFamily.CreateValuePlane(0);

        if (!Enter(instance.Program, unit, 0, 0, 0, 0, 0, 0, copyParameters: false))
        {
            return Finish(Stop());
        }

        var activation = Activation();
        activation.Program = instance.Program;
        activation.Unit = unit;
        activation.WordArgs = 0;
        activation.ValueArgs = 0;

        if (!TFamily.BindParameters(ref activation, name))
        {
            return Finish(VmExecutionStep.Faulted(TFamily.EntryRefused(instance.FamilyState, name)));
        }

        return Run();
    }

    /// <summary>
    /// Runs the instance's start unit <paramref name="unit"/> in the instantiation step: like
    /// <see cref="Start"/>, with no parameter bound, and ending at its return without a completion
    /// payload.
    /// </summary>
    /// <remarks>
    /// A start unit takes and gives nothing, so nothing is bound and nothing is returned; a unit whose
    /// signature says otherwise is the family's defect, answered as a contract violation before
    /// anything is charged. The executor has checked that the program has the unit.
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=ADR-0013; IP=Low; Security=High; Resources=2; Fingerprint=050744
    // Broiler-Falsified-If: a start unit with a parameter or a result runs, or its return asks the family for a completion payload
    // Broiler-Human:        PENDING
    internal VmExecutionStep RunStart(int unit)
    {
        var signature = instance.Program.Units[unit].Signature;

        if (signature.Parameters.Length != 0 || signature.Results.Length != 0)
        {
            return VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation);
        }

        if (!meter.Poll())
        {
            return Stop();
        }

        values = TFamily.CreateValuePlane(0);
        starting = true;

        if (!Enter(instance.Program, unit, 0, 0, 0, 0, 0, 0, copyParameters: false))
        {
            return Finish(Stop());
        }

        return Run();
    }

    /// <summary>Restores a suspended operation's frames and planes and continues after the suspending row.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=B3D7C1
    // Broiler-Falsified-If: a resumption continues with a plane other than the one captured, at an instruction other than the one after the suspending row, or with a frame standing whose depth is not charged
    // Broiler-Human:        PENDING
    internal VmExecutionStep Resume(UbcContinuation continuation)
    {
        // The operation's meter still holds the fuel the suspended step spent since its last poll;
        // this step's count starts from a poll, so the two are never added unseen.
        if (!meter.Poll())
        {
            return Stop();
        }

        // The suspension gave the frames' depth back; they are charged again before any of them
        // stands, and from here every exit that ends the operation gives it back through Finish.
        if (!meter.TryCharge(VmBudgetDimension.CallDepth, (ulong)continuation.Depth))
        {
            return Stop();
        }

        depth = paid = continuation.Depth;
        programs = (UbcVerifiedProgram[])continuation.Programs.Clone();
        var length = Math.Max(depth, 4);

        if (!meter.Inner.TryCharge(VmBudgetDimension.AllocatedBytes, (ulong)length * FrameBytes) || !meter.Spend((ulong)depth))
        {
            return Finish(Stop());
        }

        frames = FrameArray(length);
        Array.Copy(continuation.Frames, frames, depth);

        var top = frames[depth - 1];
        var program = programs[top.Program];
        var code = program.Units[top.Unit];
        values = TFamily.CreateValuePlane(0);

        // Every frame's extent, not the top's alone: a caller below may reach higher than its callee
        // once the callee returns, and the planes of an uninterrupted run were grown frame by frame.
        var wordExtent = 0;
        var valueExtent = 0;

        for (var frame = 0; frame < depth; frame++)
        {
            var unit = programs[frames[frame].Program].Units[frames[frame].Unit];
            wordExtent = Math.Max(wordExtent, frames[frame].WordBase + unit.WordLocals + (int)unit.Unit.MaxWordHeight + 1);
            valueExtent = Math.Max(valueExtent, frames[frame].ValueBase + unit.ValueLocals + (int)unit.Unit.MaxValueHeight + 1);
        }

        if (!Grow(wordExtent, valueExtent))
        {
            return Finish(Stop());
        }

        Array.Copy(continuation.Words, words, continuation.Words.Length);
        TFamily.RestoreValues(values, 0, continuation.Values);

        var activation = Activation();
        activation.Program = program;
        activation.Unit = top.Unit;
        activation.Pc = code.Instructions[top.Index].Pc;
        activation.WordBase = top.WordBase;
        activation.ValueBase = top.ValueBase;
        activation.WordArgs = continuation.Words.Length;
        activation.ValueArgs = continuation.ValueCount;
        activation.Pending = continuation.Reason;
        TFamily.OnResume(ref activation, continuation.Reason);

        frames[depth - 1].Index = continuation.ResumeIndex;
        return Run();
    }

    /// <summary>Runs one unit from <paramref name="index"/> on <paramref name="plane"/> until a handler leaves.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7AE267
    // Broiler-Falsified-If: a run that ended any other way answers that a handler left it
    // Broiler-Human:        PENDING
    internal UbcRunEnd RunHosted(UbcVerifiedProgram program, int unit, int index, IUbcValuePlane plane)
    {
        var top = program.Units[unit];
        hosted = true;
        left = meterRefused = notNative = false;
        values = plane;

        if (frames.Length == 0)
        {
            frames = FrameArray(1);
        }

        depth = 1;
        programs[0] = program;
        frames[0] = new UbcFrameRecord { Unit = unit, Index = index };

        // No depth is charged: how deep a hosted family may nest its runs is the family's to bound.
        if (!Grow(top.WordLocals + (int)top.Unit.MaxWordHeight + 1, top.ValueLocals + (int)top.Unit.MaxValueHeight + 1))
        {
            return Ended();
        }

        _ = Run();
        depth = 0;
        return left ? UbcRunEnd.Left : meterRefused ? Ended() : notNative ? UbcRunEnd.NotNative : UbcRunEnd.Defect;

        UbcRunEnd Ended() => meter.Stopped ? UbcRunEnd.Cancelled : UbcRunEnd.Exhausted;
    }

    /// <summary>Runs the operation on the loop, or on the native form's emitted code.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=04B87A
    // Broiler-Falsified-If: a native form's run is answered with a step no instruction of it ended with
    // Broiler-Human:        PENDING
    private VmExecutionStep Run()
    {
        if (code is null)
        {
            return RunLoop<UbcWholeRun>();
        }

        running = true;
        ended = VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation);
        code.Run(this);
        return running ? Finish(VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation)) : ended;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=26BF4D
    // Broiler-Human:        PENDING
    public override UbcVerifiedProgram Program => programs[frames[depth - 1].Program];

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=8032C0
    // Broiler-Human:        PENDING
    public override int Unit => frames[depth - 1].Unit;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=1C258C
    // Broiler-Human:        PENDING
    public override int Index => frames[depth - 1].Index;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2513D1
    // Broiler-Human:        PENDING
    public override int Depth
    {
        get => depth;
        set => depth = value;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9D3842
    // Broiler-Human:        PENDING
    public override ulong[] Words => words;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=886F9A
    // Broiler-Human:        PENDING
    public override int WordBase => frames[depth - 1].WordBase;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=E32E73
    // Broiler-Falsified-If: it executes an instruction outside the span, or answers that the operation goes on after a step that ended it
    // Broiler-Human:        PENDING
    public override bool Execute(int index, int from, int to)
    {
        frames[depth - 1].Index = index;
        spanFrom = from;
        spanTo = to;
        running = false;
        var step = RunLoop<UbcSpan>();

        if (!running)
        {
            ended = step;
        }

        return running;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=82BC05
    // Broiler-Falsified-If: emitted code is handed an array the collector may move
    // Broiler-Human:        PENDING
    public override UbcFrameRecord[] Frames => frames;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=278962
    // Broiler-Falsified-If: it counts a frame whose depth was refused or never charged
    // Broiler-Human:        PENDING
    public override int PaidDepth => paid;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F767EA
    // Broiler-Falsified-If: it answers another instance's region
    // Broiler-Human:        PENDING
    public override Array? Region(byte region) => TFamily.Region(instance.FamilyState, region);

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=A07BB6
    // Broiler-Falsified-If: a refused charge or a false poll lets the operation go on
    // Broiler-Human:        PENDING
    public override bool Settle(ulong fuel, ulong frames)
    {
        counts?.CountEmitted(fuel - frames);

        if (meter.Spend(fuel))
        {
            return true;
        }

        return Over(Finish(Stop()));
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=6605FE
    // Broiler-Falsified-If: the callee's frame differs from the one the loop pushes for the same call
    // Broiler-Human:        PENDING
    public override bool Call(int unit, int continuation)
    {
        ref var caller = ref frames[depth - 1];
        var program = programs[caller.Program];
        var code = program.Units[caller.Unit];
        ref readonly var ins = ref code.Instructions.ItemRef(caller.Index);
        var target = program.Units[unit];
        var wordTop = caller.WordBase + code.WordLocals + ins.WordHeight;
        var valueTop = caller.ValueBase + code.ValueLocals + ins.ValueHeight;
        var family = ins.Row is not null;
        var words = wordTop - (family ? ins.WordPops : target.ParameterWords);
        var values = valueTop - (family ? ins.ValuePops : target.ParameterValues);
        counts?.CountRoutine(family, ins.Opcode);

        if (hosted)
        {
            return Over(VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation));
        }

        if (!Enter(program, unit, wordTop, valueTop, words, values, words, values, copyParameters: true))
        {
            return Over(Finish(Stop()));
        }

        frames[depth - 1].Continuation = continuation;
        return true;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=1451E9
    // Broiler-Falsified-If: the caller goes on at another instruction than after its call
    // Broiler-Human:        PENDING
    public override bool Return(int index)
    {
        var frame = frames[depth - 1];
        var program = programs[frame.Program];
        var code = program.Units[frame.Unit];
        ref readonly var ins = ref code.Instructions.ItemRef(index);
        var activation = Activation();
        counts?.CountRoutine(false, ins.Opcode);
        return Returned(
            ref activation, program, in frame, in ins, frame.WordBase + code.WordLocals + ins.WordHeight, frame.ValueBase + code.ValueLocals + ins.ValueHeight, out var step) || Over(step);
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=42F7B5
    // Broiler-Falsified-If: the trap's position is another instruction's
    // Broiler-Human:        PENDING
    public override void Trap(int index, byte slot, ushort code)
    {
        var activation = ActivationAt(index);
        Over(Finish(VmExecutionStep.Faulted(TFamily.Fault(ref activation, slot, code))));
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=5DF3E6
    // Broiler-Falsified-If: the operation goes on after a routine that did not answer next
    // Broiler-Human:        PENDING
    public override bool Routine(int index)
    {
        // A routine may charge depth of its own, so nothing is held that no frame stands for.
        Unpaid();
        var activation = ActivationAt(index);
        ref readonly var ins = ref activation.Program.Units[activation.Unit].Instructions.ItemRef(index);
        counts?.CountRoutine(true, ins.Opcode);
        var status = (routines[ins.Opcode] ??= TFamily.Routine(ins.Opcode))?.Invoke(ref activation, ins.Operand) ?? UbcStatus.Defect;

        if (!ReferenceEquals(activation.Words, words) || !ReferenceEquals(activation.Values, values))
        {
            return Over(Finish(VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation)));
        }

        return status.Kind switch
        {
            UbcStatusKind.Next when !ins.Row!.IsTerminal => true,
            UbcStatusKind.Leave when hosted => Left(),
            UbcStatusKind.Trap when activation.Program.Table.DefinesTrap(status.Code) =>
                Over(Finish(VmExecutionStep.Faulted(TFamily.Fault(ref activation, activation.Program.FamilySlot, status.Code)))),
            _ => Over(Finish(VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation))),
        };
    }

    // The family's routines by opcode, each asked for once.
    private readonly UbcRoutine?[] routines = new UbcRoutine?[256];

    /// <summary>Ends a hosted run a routine has left, and answers false.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=5A322B
    // Broiler-Falsified-If: the operation goes on after it
    // Broiler-Human:        PENDING
    private bool Left()
    {
        left = true;
        return Over(default);
    }

    /// <summary>Ends the operation a native form drives in <paramref name="step"/>, and answers false.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6E81C6
    // Broiler-Falsified-If: the operation goes on after it, or ends in another step than it was handed
    // Broiler-Human:        PENDING
    private bool Over(VmExecutionStep step)
    {
        running = false;
        ended = step;
        return false;
    }

    /// <summary>What a member of the family is handed for the instruction <paramref name="index"/> of the frame on top.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=4A61D7
    // Broiler-Falsified-If: the bases it names are not the ones the loop computes for the same instruction
    // Broiler-Human:        PENDING
    private UbcActivation ActivationAt(int index)
    {
        ref readonly var frame = ref frames[depth - 1];
        var program = programs[frame.Program];
        var code = program.Units[frame.Unit];
        ref readonly var ins = ref code.Instructions.ItemRef(index);
        var activation = Activation();
        activation.Program = program;
        activation.Unit = frame.Unit;
        activation.Pc = ins.Pc;
        activation.WordBase = frame.WordBase;
        activation.ValueBase = frame.ValueBase;
        activation.WordArgs = frame.WordBase + code.WordLocals + ins.WordHeight - ins.WordPops;
        activation.ValueArgs = frame.ValueBase + code.ValueLocals + ins.ValueHeight - ins.ValuePops;
        return activation;
    }

    /// <summary>Gives back the depth no frame stands for.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=4614D7
    // Broiler-Falsified-If: depth is given back that a standing frame was charged for, or given back twice
    // Broiler-Human:        PENDING
    private void Unpaid()
    {
        if (paid > depth)
        {
            meter.ReportReleased(VmBudgetDimension.CallDepth, (ulong)(paid - depth));
            paid = depth;
        }
    }

    /// <summary>An array of frames, pinned where emitted code writes them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=9908A9
    // Broiler-Falsified-If: emitted code is given frames the collector may move
    // Broiler-Human:        PENDING
    private UbcFrameRecord[] FrameArray(int length) =>
        code is null ? new UbcFrameRecord[length] : GC.AllocateArray<UbcFrameRecord>(length, pinned: true);

    /// <summary>The most fuel the loop runs up before it charges it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6F3232
    // Broiler-Human:        PENDING
    private const ulong FuelLot = 64;

    /// <summary>Whether everything before the instruction is charged before it runs.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6B3B02
    // Broiler-Falsified-If: an instruction whose effect outlasts a refused charge, or that leaves the frame, is answered false
    // Broiler-Human:        PENDING
    private static bool Observed(UbcInstructionRow? row, byte opcode) => row is not null
        ? row.Kind != UbcInstructionKind.Primitive || row.Primitive is not { } primitive || UbcPrimitives.IsRegionAccess(primitive)
        : (UbcOpcode)opcode is UbcOpcode.Return or UbcOpcode.Call or UbcOpcode.Trap;

    /// <summary>The loop.</summary>
    // Broiler-AI:           Origin=AI; Spec=ADR-0013; IP=Low; Security=Critical; Resources=5; Fingerprint=CF1FBF
    // Broiler-Falsified-If: a common row is executed with another meaning than Appendix A gives it, or a family status its row's kind does not admit is acted on rather than answered as a contract violation
    // Broiler-Human:        PENDING
    private VmExecutionStep RunLoop<TPace>() where TPace : struct, IUbcPace
    {
        var activation = Activation();
        var executed = false;
        var due = 0UL;

    Reload:
        var frame = frames[depth - 1];
        var program = programs[frame.Program];
        var units = program.Units;
        var code = units[frame.Unit];
        var instructions = code.Instructions;
        var stackWords = frame.WordBase + code.WordLocals;
        var stackValues = frame.ValueBase + code.ValueLocals;
        var index = frame.Index;

        // Another frame is on top, or a landing moved this one: emitted code finds its own way on.
        if (TPace.Stops && executed)
        {
            running = true;
            return default;
        }

        while (true)
        {
            if (TPace.Stops)
            {
                if (executed && (index < spanFrom || index >= spanTo))
                {
                    frames[depth - 1].Index = index;

                    if (due != 0 && !meter.Spend(due))
                    {
                        return Finish(Stop());
                    }

                    running = true;
                    return default;
                }

                executed = true;
            }

            ref readonly var ins = ref instructions.ItemRef(index);
            var row = ins.Row;

            if (counts is not null && !counts.CountDispatched(row is not null, ins.Opcode))
            {
                notNative = true;
                return Finish(VmExecutionStep.ContractViolation(VmReason.UnsatisfiedHostAssumption));
            }

            // CHARGED IN SMALL LOTS, and always before an instruction whose effect outlives a refusal or can be
            // seen from outside the operation: a family's own, a region's, a call, a return and a trap. The verdict
            // is the one a charge for each instruction would give, as it is for emitted code.
            due += row?.Cost ?? 1U;

            if (due >= FuelLot || Observed(row, ins.Opcode))
            {
                if (!meter.Spend(due))
                {
                    return Finish(Stop());
                }

                due = 0;
            }

            var wordTop = stackWords + ins.WordHeight;
            var valueTop = stackValues + ins.ValueHeight;

            if (row is not null)
            {
                activation.Program = program;
                activation.Unit = frame.Unit;
                activation.Pc = ins.Pc;
                activation.WordBase = frame.WordBase;
                activation.ValueBase = frame.ValueBase;
                activation.WordArgs = wordTop - ins.WordPops;
                activation.ValueArgs = valueTop - ins.ValuePops;
                activation.Words = words;
                activation.Values = values;

                if (row.Kind == UbcInstructionKind.Primitive && row.Primitive is { } primitive && !UbcPrimitives.IsRegionAccess(primitive))
                {
                    var args = activation.WordArgs;
                    var result = UbcPrimitives.Evaluate(primitive, words[args], ins.WordPops > 1 ? words[args + 1] : 0, program.Table.CanonicaliseNaN);

                    if (result.Trap != UbcTrapCode.None)
                    {
                        if (due != 0 && !meter.Spend(due))
                        {
                            return Finish(Stop());
                        }

                        return Finish(Trapped(ref activation, program, row, result.Trap));
                    }

                    words[args] = result.Bits;
                    index = ins.Next;
                    continue;
                }

                // Outputs a handler did not set must not be read from an earlier instruction.
                activation.CallRequest = new UbcCallRequest(-1);
                activation.Pending = null;

                var status = TFamily.Handle(ref activation, ins.Opcode, ins.Operand);

                if (!ReferenceEquals(activation.Words, words) || !ReferenceEquals(activation.Values, values))
                {
                    return Finish(VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation));
                }

                switch (status.Kind)
                {
                    case UbcStatusKind.Next when !row.IsTerminal:
                        Discard(activation.ValueArgs + ins.ValuePushes, ins.ValuePops - ins.ValuePushes);
                        index = ins.Next;
                        continue;

                    case UbcStatusKind.Taken when row.Kind == UbcInstructionKind.Branch:
                        Discard(activation.ValueArgs + ins.TakenValuePushes, ins.ValuePops - ins.TakenValuePushes);
                        index = ins.Target;
                        continue;

                    case UbcStatusKind.Request when row.Kind == UbcInstructionKind.Call && !row.IsTerminal && !hosted:
                        {
                            var callee = activation.CallRequest.Unit;
                            var calleeProgram = activation.CallRequest.Program ?? program;

                            // The family boundary is not crossed by a call: a program of another family is
                            // the handler's defect, and so is a unit the program does not have.
                            if (!string.Equals(calleeProgram.Table.FamilyIdentity, instance.Program.Table.FamilyIdentity, System.StringComparison.Ordinal) ||
                                (uint)callee >= (uint)calleeProgram.Units.Length ||
                                !Fits(row, in ins, program, calleeProgram.Units[callee], out var wordsBelow, out var valuesBelow))
                            {
                                return Finish(VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation));
                            }

                            frames[depth - 1].Index = index;

                            // The callee's frame starts above the row's whole input region, and its results
                            // replace the region. Its parameters begin the distance below the top that
                            // Fits answered: the region's top slots for a listed or counted row, its bottom
                            // slots, beneath the trailing pops, for a signature row.
                            if (!Enter(
                                    calleeProgram,
                                    callee,
                                    wordTop,
                                    valueTop,
                                    wordTop - ins.WordPops,
                                    valueTop - ins.ValuePops,
                                    wordTop - wordsBelow,
                                    valueTop - valuesBelow,
                                    copyParameters: true))
                            {
                                return Finish(Stop());
                            }

                            activation.Words = words;
                            activation.Values = values;
                            goto Reload;
                        }

                    case UbcStatusKind.Suspend when row.Kind == UbcInstructionKind.Suspend && !row.IsTerminal && !hosted:
                        frames[depth - 1].Index = index;
                        return Suspend(ref activation, ins.Next);

                    case UbcStatusKind.Threw when row.Kind != UbcInstructionKind.Primitive:
                        frames[depth - 1].Index = index;

                        switch (Unwind(ref activation, activation.Pending))
                        {
                            case Unwound.Uncaught:
                                return Finish(VmExecutionStep.Faulted(TFamily.Uncaught(ref activation)));
                            case Unwound.Stopped:
                                return Finish(Stop());
                        }

                        goto Reload;

                    case UbcStatusKind.Landed when hosted && HandlerAt(code, index, activation.Pc) is var landing and >= 0:
                        {
                            // What the instruction left above the landing's own height is dropped, so nothing dead is kept alive.
                            var handler = instructions[landing];
                            var live = stackValues + handler.ValueHeight;
                            Discard(live, Math.Max(valueTop, activation.ValueArgs + ins.ValuePushes) - live);
                            index = landing;
                            continue;
                        }

                    case UbcStatusKind.Leave when hosted:
                        left = true;
                        return default;

                    case UbcStatusKind.Trap when program.Table.DefinesTrap(status.Code):
                        return Finish(VmExecutionStep.Faulted(TFamily.Fault(ref activation, program.FamilySlot, status.Code)));

                    default:
                        return Finish(VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation));
                }
            }

            switch ((UbcOpcode)ins.Opcode)
            {
                case UbcOpcode.Nop:
                    index = ins.Next;
                    break;

                case UbcOpcode.Trap:
                    {
                        var shape = UbcOpcodes.Row(UbcOpcode.Trap).Shape;
                        activation.Program = program;
                        activation.Unit = frame.Unit;
                        activation.Pc = ins.Pc;
                        activation.WordArgs = wordTop;
                        activation.ValueArgs = valueTop;
                        return Finish(VmExecutionStep.Faulted(TFamily.Fault(
                            ref activation,
                            (byte)UbcOperandShapes.First(shape, ins.Operand),
                            (ushort)UbcOperandShapes.Second(shape, ins.Operand))));
                    }

                case UbcOpcode.Jump:
                    index = ins.Target;
                    break;

                case UbcOpcode.JumpIfZero:
                    index = (uint)words[wordTop - 1] == 0 ? ins.Target : ins.Next;
                    break;

                case UbcOpcode.JumpIfNonZero:
                    index = (uint)words[wordTop - 1] != 0 ? ins.Target : ins.Next;
                    break;

                case UbcOpcode.JumpTable:
                    {
                        var targets = program.JumpTableTargets[ins.Index];
                        var selector = (uint)words[wordTop - 1];
                        index = targets[selector < (uint)targets.Length ? (int)selector : targets.Length - 1];
                        break;
                    }

                case UbcOpcode.Return:
                    {
                        if (!Returned(ref activation, program, in frame, in ins, wordTop, valueTop, out var step))
                        {
                            return step;
                        }

                        goto Reload;
                    }

                case UbcOpcode.Call when hosted:
                    return VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation);

                case UbcOpcode.Call:
                    {
                        var target = units[ins.Index];
                        frames[depth - 1].Index = index;

                        // The callee's frame starts above the caller's stack, whose top slots are the
                        // arguments; its results replace them.
                        if (!Enter(
                                program,
                                ins.Index,
                                wordTop,
                                valueTop,
                                wordTop - target.ParameterWords,
                                valueTop - target.ParameterValues,
                                wordTop - target.ParameterWords,
                                valueTop - target.ParameterValues,
                                copyParameters: true))
                        {
                            return Finish(Stop());
                        }

                        activation.Words = words;
                        activation.Values = values;
                        goto Reload;
                    }

                case UbcOpcode.Drop:
                    Discard(valueTop - ins.ValuePops, ins.ValuePops);
                    index = ins.Next;
                    break;

                case UbcOpcode.Dup:
                case UbcOpcode.Dup2:
                    for (var slot = 0; slot < ins.WordPops; slot++)
                    {
                        words[wordTop + slot] = words[wordTop - ins.WordPops + slot];
                    }

                    for (var slot = 0; slot < ins.ValuePops; slot++)
                    {
                        values.Copy(valueTop - ins.ValuePops + slot, valueTop + slot);
                    }

                    index = ins.Next;
                    break;

                case UbcOpcode.Swap:
                    if (ins.WordPops == 2)
                    {
                        (words[wordTop - 1], words[wordTop - 2]) = (words[wordTop - 2], words[wordTop - 1]);
                    }
                    else if (ins.ValuePops == 2)
                    {
                        // The plane has a spare slot above every frame's highest height for this.
                        values.Copy(valueTop - 1, valueTop);
                        values.Copy(valueTop - 2, valueTop - 1);
                        values.Copy(valueTop, valueTop - 2);
                        values.Clear(valueTop, 1);
                    }

                    index = ins.Next;
                    break;

                case UbcOpcode.Pick:
                    if (ins.Plane == UbcPlane.Word)
                    {
                        words[wordTop] = words[wordTop - 1 - ins.Index];
                    }
                    else
                    {
                        values.Copy(valueTop - 1 - ins.Index, valueTop);
                    }

                    index = ins.Next;
                    break;

                case UbcOpcode.Select:
                    {
                        var keepDeeper = (uint)words[wordTop - 1] != 0;

                        if (ins.ValuePops == 2)
                        {
                            if (!keepDeeper)
                            {
                                values.Copy(valueTop - 1, valueTop - 2);
                            }

                            values.Clear(valueTop - 1, 1);
                        }
                        else if (!keepDeeper)
                        {
                            words[wordTop - 3] = words[wordTop - 2];
                        }

                        index = ins.Next;
                        break;
                    }

                case UbcOpcode.Squash:
                    {
                        var keptWords = ins.WordPushes;
                        var droppedWords = ins.WordPops - keptWords;
                        System.Array.Copy(words, wordTop - keptWords, words, wordTop - keptWords - droppedWords, keptWords);

                        var keptValues = ins.ValuePushes;
                        var droppedValues = ins.ValuePops - keptValues;

                        for (var slot = 0; slot < keptValues; slot++)
                        {
                            values.Copy(valueTop - keptValues + slot, valueTop - keptValues - droppedValues + slot);
                        }

                        Discard(valueTop - droppedValues, droppedValues);
                        index = ins.Next;
                        break;
                    }

                case UbcOpcode.LocalGet:
                    if (ins.Plane == UbcPlane.Word)
                    {
                        words[wordTop] = words[frame.WordBase + ins.Index];
                    }
                    else
                    {
                        values.Copy(frame.ValueBase + ins.Index, valueTop);
                    }

                    index = ins.Next;
                    break;

                case UbcOpcode.LocalSet:
                case UbcOpcode.LocalTee:
                    if (ins.Plane == UbcPlane.Word)
                    {
                        words[frame.WordBase + ins.Index] = words[wordTop - 1];
                    }
                    else
                    {
                        values.Copy(valueTop - 1, frame.ValueBase + ins.Index);

                        if (ins.Opcode == (byte)UbcOpcode.LocalSet)
                        {
                            values.Clear(valueTop - 1, 1);
                        }
                    }

                    index = ins.Next;
                    break;

                case UbcOpcode.ConstI32:
                case UbcOpcode.ConstI64:
                case UbcOpcode.ConstF32:
                case UbcOpcode.ConstF64:
                    words[wordTop] = ins.Operand;
                    index = ins.Next;
                    break;

                default:
                    return Finish(VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation));
            }
        }
    }

    /// <summary>
    /// Returns from the frame on top at the return <paramref name="ins"/>, and answers whether a caller goes on; if
    /// none does, <paramref name="step"/> is what the operation ended with.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=080F45
    // Broiler-Falsified-If: a result lands anywhere but in the caller's stack where the call's inputs began
    // Broiler-Human:        PENDING
    private bool Returned(ref UbcActivation activation, UbcVerifiedProgram program, in UbcFrameRecord frame, in UbcInstruction ins, int wordTop, int valueTop, out VmExecutionStep step)
    {
        var resultWords = ins.WordPops;
        var resultValues = ins.ValuePops;
        var toWords = frame.ReturnWords;
        var toValues = frame.ReturnValues;

        Array.Copy(words, wordTop - resultWords, words, toWords, resultWords);

        for (var slot = 0; slot < resultValues; slot++)
        {
            values.Copy(valueTop - resultValues + slot, toValues + slot);
        }

        Discard(toValues + resultValues, valueTop - (toValues + resultValues));

        if (hosted)
        {
            step = VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation);
            return false;
        }

        depth--;

        if (code is null || depth == 0)
        {
            Unpaid();
        }

        if (depth == 0)
        {
            if (starting)
            {
                step = VmExecutionStep.Completed(null);
                return false;
            }

            activation.Program = program;
            activation.Unit = frame.Unit;
            activation.Pc = ins.Pc;
            activation.WordArgs = toWords;
            activation.ValueArgs = toValues;
            activation.Words = words;
            activation.Values = values;
            step = VmExecutionStep.Completed(TFamily.Completion(ref activation));
            return false;
        }

        ref var caller = ref frames[depth - 1];
        caller.Index = programs[caller.Program].Units[caller.Unit].Instructions[caller.Index].Next;
        step = default;
        return true;
    }

    /// <summary>
    /// Pushes a frame for <paramref name="unit"/> whose locals start at the given bases, charging
    /// <c>CallDepth</c> and the unit's <see cref="UbcUnitCode.FrameFuel"/> first and growing the planes
    /// to the callee's declared extent.
    /// </summary>
    /// <remarks>
    /// For a call the parameters start at <paramref name="wordParameters"/> and
    /// <paramref name="valueParameters"/>, which the caller names because where they sit depends on the
    /// row: the slots just below the bases for the common call and a listed or counted call row, the
    /// bottom of the input region for a signature call row. They are copied into the callee's first
    /// locals, word parameters copied and value parameters plane-copied, as Appendix A's call row says:
    /// the caller's slots stay as they were, so a region of the caller whose entry heights reach the
    /// arguments finds them unchanged when it lands, whatever the callee did to its parameters. The
    /// entry unit's parameters are the family's to bind, and a start unit has none.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=0E1797
    // Broiler-Falsified-If: a frame is pushed without its CallDepth and fuel charged first, the CallDepth charged for a frame that never stands is kept after Enter returns or throws, a callee's parameter local is the caller's own slot or another slot than the ones the caller named, or a callee's non-parameter locals start holding anything but zero and the family's empty value
    // Broiler-Human:        PENDING
    private bool Enter(UbcVerifiedProgram program, int unit, int wordBase, int valueBase, int returnWords, int returnValues, int wordParameters, int valueParameters, bool copyParameters)
    {
        // Below what is paid for a native form asks nothing: the depth is still charged from the last frame that stood there.
        var charges = depth == paid;

        if (charges)
        {
            if (!meter.TryCharge(VmBudgetDimension.CallDepth, 1))
            {
                return false;
            }

            paid++;
        }

        // Until the frame stands, the unit just charged is not one of the frames ReleaseDepth gives
        // back, so every way out before that gives it back here: a refused charge, and an exception
        // from the family's value plane or from an allocation, which would otherwise leave it charged
        // at the runtime level after an instantiation step (the core settles only operations).
        var entered = false;

        try
        {
            var code = program.Units[unit];

            if (!meter.Spend(code.FrameFuel))
            {
                return false;
            }

            if (depth == frames.Length)
            {
                var length = Math.Max(4, frames.Length * 2);

                if (!meter.TryCharge(VmBudgetDimension.AllocatedBytes, (ulong)(length - frames.Length) * FrameBytes))
                {
                    return false;
                }

                var grown = FrameArray(length);
                Array.Copy(frames, grown, depth);
                frames = grown;
            }

            if (!Grow(wordBase + code.WordLocals + (int)code.Unit.MaxWordHeight + 1,
                      valueBase + code.ValueLocals + (int)code.Unit.MaxValueHeight + 1))
            {
                return false;
            }

            if (copyParameters)
            {
                Array.Copy(words, wordParameters, words, wordBase, code.ParameterWords);

                for (var slot = 0; slot < code.ParameterValues; slot++)
                {
                    values.Copy(valueParameters + slot, valueBase + slot);
                }
            }

            Array.Clear(words, wordBase + code.ParameterWords, code.WordLocals - code.ParameterWords);
            values.Clear(valueBase + code.ParameterValues, code.ValueLocals - code.ParameterValues);

            frames[depth] = new UbcFrameRecord
            {
                Program = Number(program),
                Unit = unit,
                Index = 0,
                WordBase = wordBase,
                ValueBase = valueBase,
                ReturnWords = returnWords,
                ReturnValues = returnValues,
            };
            depth++;
            entered = true;
            return true;
        }
        finally
        {
            if (!entered && charges)
            {
                paid--;
                meter.ReportReleased(VmBudgetDimension.CallDepth, 1);
            }
        }
    }

    /// <summary>The number of <paramref name="program"/> for a frame above the ones that stand.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=275E40
    // Broiler-Falsified-If: a frame below is given another program than it was pushed with
    // Broiler-Human:        PENDING
    private int Number(UbcVerifiedProgram program)
    {
        var number = depth == 0 ? 0 : frames[depth - 1].Program;

        if (depth != 0 && !ReferenceEquals(programs[number], program))
        {
            number++;

            if (number == programs.Length)
            {
                Array.Resize(ref programs, number * 2);
            }
        }

        programs[number] = program;
        return number;
    }

    /// <summary>Grows each plane to at least the given capacity, charging the bytes before allocating them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=4E1448
    // Broiler-Falsified-If: a plane grows by bytes that were not charged to the allocated-bytes allowance first
    // Broiler-Human:        PENDING
    private bool Grow(int wordCapacity, int valueCapacity)
    {
        if (wordCapacity > words.Length)
        {
            var length = Math.Max(wordCapacity, Math.Min(words.Length * 2, int.MaxValue / 16));

            if (!meter.TryCharge(VmBudgetDimension.AllocatedBytes, (ulong)(length - words.Length) * sizeof(ulong)))
            {
                return false;
            }

            if (code is null)
            {
                Array.Resize(ref words, length);
            }
            else
            {
                // Emitted code holds the plane's address between two calls into managed code.
                var pinned = GC.AllocateArray<ulong>(length, pinned: true);
                Array.Copy(words, pinned, words.Length);
                words = pinned;
            }
        }

        if (valueCapacity > values.Capacity)
        {
            var length = Math.Max(valueCapacity, Math.Min(values.Capacity * 2, int.MaxValue / 16));

            if (!meter.TryCharge(VmBudgetDimension.AllocatedBytes, (ulong)(length - values.Capacity) * (ulong)values.ValueBytes))
            {
                return false;
            }

            values.Resize(length);
        }

        return true;
    }

    /// <summary>
    /// Unwinds an exception in flight: searches the current frame's regions innermost first, lands in
    /// the first that covers the instruction, and otherwise pops the frame and searches its caller at
    /// the instruction that called. Answers false when no frame catches it.
    /// </summary>
    // Broiler-AI:           Origin=AI; Spec=ADR-0013; IP=Low; Security=High; Resources=1; Fingerprint=20CB32
    // Broiler-Falsified-If: an outer region lands before an inner one covering the same instruction, or a landing leaves either plane above the region's entry height
    // Broiler-Human:        PENDING
    private Unwound Unwind(ref UbcActivation activation, object? pending)
    {
        while (depth > 0)
        {
            ref var frame = ref frames[depth - 1];
            var program = programs[frame.Program];
            var code = program.Units[frame.Unit];
            var stackWords = frame.WordBase + code.WordLocals;
            var stackValues = frame.ValueBase + code.ValueLocals;

            // The search is work the guest caused: a fuel unit per region looked at and per frame
            // left, charged before it is done, so one throw through a deep stack of wide units is
            // not bought for the one unit its row costs.
            if (!meter.Spend((ulong)code.Regions.Length + 1))
            {
                return Unwound.Stopped;
            }

            // The most the frame's stack can hold here: the instruction's own height and whatever its
            // row may have written above its arguments. Every such slot was pushed by a row that paid
            // for it, and the locals by the frame's entry, so what is cleared below was paid for.
            ref readonly var at = ref code.Instructions.ItemRef(frame.Index);
            var live = stackValues + at.ValueHeight + at.ValuePushes;

            foreach (var region in code.Regions)
            {
                if (!region.Covers(frame.Index))
                {
                    continue;
                }

                var valueTop = stackValues + region.ValueEntryHeight;
                Discard(valueTop, live - valueTop);

                activation.Program = program;
                activation.Unit = frame.Unit;
                activation.Pc = code.Instructions[region.Handler].Pc;
                activation.WordBase = frame.WordBase;
                activation.ValueBase = frame.ValueBase;
                activation.WordArgs = stackWords + region.WordEntryHeight;
                activation.ValueArgs = valueTop;
                activation.Pending = pending;
                TFamily.OnLand(ref activation, region.Kind);

                frame.Index = region.Handler;
                return Unwound.Landed;
            }

            Discard(frame.ValueBase, live - frame.ValueBase);
            depth--;

            if (!hosted)
            {
                Unpaid();
            }
        }

        activation.WordArgs = 0;
        activation.ValueArgs = 0;
        activation.Pending = pending;
        return Unwound.Uncaught;
    }

    /// <summary>The handler at <paramref name="pc"/> of a region covering <paramref name="index"/>, or minus one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=1552AC
    // Broiler-Falsified-If: it answers a handler of a region that does not cover the instruction
    // Broiler-Human:        PENDING
    private static int HandlerAt(UbcUnitCode code, int index, uint pc)
    {
        foreach (var region in code.Regions)
        {
            if (region.Covers(index) && code.Instructions[region.Handler].Pc == pc)
            {
                return region.Handler;
            }
        }

        return -1;
    }

    /// <summary>How an unwinding ended.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=73CB24
    // Broiler-Human:        PENDING
    private enum Unwound
    {
        /// <summary>A region caught the exception; the loop continues at its handler.</summary>
        Landed,

        /// <summary>No frame caught it.</summary>
        Uncaught,

        /// <summary>The search's fuel was refused or a poll said stop.</summary>
        Stopped,
    }

    /// <summary>Captures every frame and both planes below the suspending row's arguments, through the family's codec.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=C399F6
    // Broiler-Falsified-If: a slot below the arguments is missing from the continuation, the capture's bytes are not charged, or a parked continuation still holds CallDepth
    // Broiler-Human:        PENDING
    private VmExecutionStep Suspend(ref UbcActivation activation, int resumeIndex)
    {
        var wordCount = activation.WordArgs;
        var valueCount = activation.ValueArgs;

        if (activation.Pending is not { } reason)
        {
            // A suspension names its reason; a handler that answered suspend without one broke its contract.
            return Finish(VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation));
        }

        // The capture is charged whole before any of it is made: the words, the frames, and the
        // family's record of the values, at the plane's own bytes per value.
        var captured = ((ulong)wordCount * sizeof(ulong)) + ((ulong)depth * FrameBytes) + ((ulong)valueCount * (ulong)values.ValueBytes);

        if (!meter.TryCharge(VmBudgetDimension.AllocatedBytes, captured))
        {
            return Finish(Stop());
        }

        var savedWords = new ulong[wordCount];
        Array.Copy(words, savedWords, wordCount);
        var savedFrames = new UbcFrameRecord[depth];
        Array.Copy(frames, savedFrames, depth);
        var savedValues = TFamily.CaptureValues(values, 0, valueCount);

        var continuation = new UbcContinuation(instance, savedFrames, programs, depth, savedWords, savedValues, valueCount, resumeIndex, reason);
        var projection = TFamily.SuspendProjection(ref activation);

        // The parked frames give their depth back now: the core may drop the continuation outside any
        // step, where no release could reach the meter, and a resumption charges it again.
        return Finish(VmExecutionStep.Suspended(continuation, projection));
    }

    /// <summary>A primitive's trap, answered with the family's code for it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=93F04E
    // Broiler-Falsified-If: a trap is answered with a family code other than the row's mapping for it
    // Broiler-Human:        PENDING
    private static VmExecutionStep Trapped(ref UbcActivation activation, UbcVerifiedProgram program, UbcInstructionRow row, UbcTrapCode trap)
    {
        foreach (var mapping in row.Traps)
        {
            if (mapping.Universal == trap)
            {
                return VmExecutionStep.Faulted(TFamily.Fault(ref activation, program.FamilySlot, mapping.FamilyCode));
            }
        }

        // The table's constructor proved every trap the primitive can raise is mapped.
        return VmExecutionStep.ContractViolation(VmReason.ProfileContractViolation);
    }

    /// <summary>
    /// Whether a call request fits its row, and where the callee's parameters begin: how many slots
    /// below the top of each plane.
    /// </summary>
    /// <remarks>
    /// For a listed or counted row the callee's parameters are the top slots of the row's input
    /// region, type for type, and its results are exactly the row's pushes. For a signature row the
    /// callee's signature equals the Types row the operand names, parameters and results type for type,
    /// and its parameters are the region's bottom slots on each plane, beneath the trailing pops, where
    /// the walk typed them. A form this loop does not know fits nothing.
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=ADR-0013; IP=Low; Security=Critical; Resources=0; Fingerprint=FA4308
    // Broiler-Falsified-If: a request is performed whose callee would read a slot of another type than the walk proved, return other slots than the row pushes, or bind parameters from other slots than the ones its row's form places them in
    // Broiler-Human:        PENDING
    private static bool Fits(UbcInstructionRow row, in UbcInstruction ins, UbcVerifiedProgram program, UbcUnitCode callee, out int wordsBelow, out int valuesBelow)
    {
        var effect = row.Effect;
        var parameters = callee.Signature.Parameters;
        wordsBelow = 0;
        valuesBelow = 0;

        switch (effect.Form)
        {
            case UbcEffectForm.Listed:
            case UbcEffectForm.Counted:
                {
                    var region = ins.WordPops + ins.ValuePops;

                    if (!Enumerable.SequenceEqual(callee.Signature.Results, effect.Pushes) || parameters.Length > region)
                    {
                        return false;
                    }

                    for (var slot = 0; slot < parameters.Length; slot++)
                    {
                        var position = region - parameters.Length + slot;
                        var type = position < effect.Pops.Length ? effect.Pops[position] : effect.Repeated;

                        if (type != parameters[slot])
                        {
                            return false;
                        }
                    }

                    wordsBelow = callee.ParameterWords;
                    valuesBelow = callee.ParameterValues;
                    return true;
                }

            case UbcEffectForm.Signature:
                {
                    // The walk refused an operand naming no Types row, so the row is there to read.
                    var named = program.Artifact.Types[(int)ins.Operand];

                    if (!Enumerable.SequenceEqual(callee.Signature.Results, named.Results) ||
                        !Enumerable.SequenceEqual(parameters, named.Parameters))
                    {
                        return false;
                    }

                    wordsBelow = ins.WordPops;
                    valuesBelow = ins.ValuePops;
                    return true;
                }

            default:
                return false;
        }
    }

    /// <summary>Resets values the stack no longer holds, so the collector does not keep them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7E8D6B
    // Broiler-Human:        PENDING
    private void Discard(int start, int count)
    {
        // A hosted family owns the plane and what it keeps alive; the walk has proved nothing reads what is above.
        if (count > 0 && !hosted)
        {
            values.Clear(start, count);
        }
    }

    /// <summary>The step a refused charge or a false poll ends in; the core names what happened from its latches.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=5FE16F
    // Broiler-Human:        PENDING
    private VmExecutionStep Stop()
    {
        meterRefused = true;
        return VmExecutionStep.ContractViolation(meter.Stopped ? VmReason.Cancelled : VmReason.AllowanceExhausted);
    }

    // Set once a charge or a poll was refused, so a hosted run can say which of its ends that was.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C77992
    // Broiler-Human:        PENDING
    private bool meterRefused;

    /// <summary>Releases the depth of every frame still standing, for a step that ends the operation.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B31EE6
    // Broiler-Falsified-If: an ended operation leaves CallDepth charged for a frame that no longer exists
    // Broiler-Human:        PENDING
    private VmExecutionStep Finish(VmExecutionStep step)
    {
        ReleaseDepth();
        return step;
    }

    /// <summary>
    /// Gives back the depth of every frame still standing: for a step that ends the operation, and for
    /// one a family member's exception ended before the loop could answer.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8A65A3
    // Broiler-Falsified-If: depth is given back twice for one frame, or a frame's depth is kept once the operation has ended
    // Broiler-Human:        PENDING
    internal void ReleaseDepth()
    {
        depth = 0;

        if (paid > 0)
        {
            meter.ReportReleased(VmBudgetDimension.CallDepth, (ulong)paid);
            paid = 0;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=426DC5
    // Broiler-Human:        PENDING
    private UbcActivation Activation() => new()
    {
        InstanceState = instance.FamilyState,
        Meter = meter,
        Capabilities = capabilities,
        Words = words,
        Values = values,
    };
}
