// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   29
// Annotated:        29/29
// Exempt:           25
// Human-reviewed:   0/29
// IP risk:          Low
// Security risk:    Critical
// Criteria:         29/29
// Resource impact:  3/10 max
// Unverified:       29
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>Executable memory holding exactly the bytes it was mapped from.</summary>
/// <param name="owner">What releases the memory when disposed.</param>
/// <param name="address">The address of the first byte.</param>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=B5F0D0
// Broiler-Falsified-If: the memory is writable while it is executable, or is released while this is reachable and in use
// Broiler-Human:        PENDING
public sealed class UbcMappedCode(IDisposable owner, nint address) : IDisposable
{
    /// <summary>The address of the first byte.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=1B64CC
    // Broiler-Falsified-If: it is read after the memory was released
    // Broiler-Human:        PENDING
    public nint Address { get; } = address;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6157E8
    // Broiler-Human:        PENDING
    public void Dispose() => owner.Dispose();
}

/// <summary>Maps code into armed executable memory, or answers null when the host cannot.</summary>
/// <remarks>The composition supplies it, so this assembly names no operating-system call.</remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=C33B85
// Broiler-Falsified-If: it answers memory whose bytes are not the ones it was given
// Broiler-Human:        PENDING
public delegate UbcMappedCode? UbcCodeMapper(ReadOnlySpan<byte> code);

/// <summary>The admitted code of one program, mapped once, when it first runs.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=A23866
// Broiler-Falsified-If: a program's pages hold other bytes than the emission its verifier admitted
// Broiler-Human:        PENDING
internal sealed class UbcX86Program(X86Code code)
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B67D12
    // Broiler-Falsified-If: it holds a mapping of bytes other than this program's
    // Broiler-Human:        PENDING
    private UbcMappedCode? mapped;

    /// <summary>The address of the entering routine, or zero when the code cannot be mapped.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=E2B8D9
    // Broiler-Falsified-If: the bytes are mapped twice for one program, or a page other than an executable copy of them is answered
    // Broiler-Human:        PENDING
    internal nint Map(UbcCodeMapper mapper)
    {
        if (Volatile.Read(ref mapped) is { } ready)
        {
            return ready.Address;
        }

        if (mapper(code.Bytes) is not { } fresh)
        {
            return 0;
        }

        if (Interlocked.CompareExchange(ref mapped, fresh, null) is { } raced)
        {
            fresh.Dispose();
            return raced.Address;
        }

        return fresh.Address;
    }

    /// <summary>The offset execution may enter an instruction at, or minus one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=311C96
    // Broiler-Falsified-If: it answers an address that is not the first byte of an instruction the emitter marked as an entry
    // Broiler-Human:        PENDING
    internal int Entry(int unit, int index) => code.Entries[unit] is { } entries ? entries[index] : -1;

    /// <summary>The address of a step written over cells, or zero.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=35DFA8
    // Broiler-Falsified-If: an address is answered while the code is not mapped
    // Broiler-Human:        PENDING
    internal nint Step(int unit, int step) =>
        mapped is { } ready && code.Steps[unit] is { } steps && (uint)step < (uint)steps.Length && steps[step] >= 0 ? ready.Address + steps[step] : 0;
}

/// <summary>What emitted code reads and writes through <c>r12</c>, at the offsets <see cref="X86Layout"/> names.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=50239C
// Broiler-Falsified-If: a field is, or holds, a managed reference, or lies where the layout names another
// Broiler-Human:        PENDING
[StructLayout(LayoutKind.Explicit, Size = X86Layout.Bytes)]
internal unsafe struct UbcX86Context
{
    /// <summary>Executes a span of instructions.</summary>
    [FieldOffset(X86Layout.Execute)]
    internal delegate* unmanaged<int, long, long, nint> Execute;

    /// <summary>Charges fuel.</summary>
    [FieldOffset(X86Layout.Settle)]
    internal delegate* unmanaged<int, long, nint> Settle;

    /// <summary>The first word of the frame on top, for emitted code to begin or go on with.</summary>
    [FieldOffset(X86Layout.Words)]
    internal ulong* Words;

    /// <summary>Pushes a frame.</summary>
    [FieldOffset(X86Layout.Call)]
    internal delegate* unmanaged<int, long, int, nint> Call;

    /// <summary>Returns from a frame whose caller has no known place to go on.</summary>
    [FieldOffset(X86Layout.Return)]
    internal delegate* unmanaged<int, long, nint> Return;

    /// <summary>Ends the operation in a trap.</summary>
    [FieldOffset(X86Layout.Trap)]
    internal delegate* unmanaged<int, long, int, nint> Trap;

    /// <summary>Calls the family's routine for an instruction.</summary>
    [FieldOffset(X86Layout.Routine)]
    internal delegate* unmanaged<int, long, nint> Routine;

    /// <summary>The record of the frame on top: written by whichever side hands over to the other.</summary>
    [FieldOffset(X86Layout.Top)]
    internal UbcFrameRecord* Top;

    /// <summary>The first record that stands for a frame nobody has paid for, or that has no room.</summary>
    [FieldOffset(X86Layout.FrameLimit)]
    internal UbcFrameRecord* FrameLimit;

    /// <summary>The first word of the plane.</summary>
    [FieldOffset(X86Layout.WordsStart)]
    internal ulong* WordsStart;

    /// <summary>The end of the plane.</summary>
    [FieldOffset(X86Layout.WordLimit)]
    internal ulong* WordLimit;

    /// <summary>The first byte of the code of the program on top.</summary>
    [FieldOffset(X86Layout.Code)]
    internal nint Code;

    /// <summary>How much of the fuel run up is frames' and not instructions'.</summary>
    [FieldOffset(X86Layout.FrameFuel)]
    internal long FrameFuel;

    /// <summary>The regions: per index an address and a count of elements.</summary>
    [FieldOffset(X86Layout.Regions)]
    internal fixed long Regions[X86Layout.RegionCount * 2];
}

/// <summary>Runs an operation on emitted code.</summary>
/// <remarks>
/// <para>
/// <b>One entry from managed code, whatever the guest's depth.</b> A guest call is a jump to the callee's code once its
/// frame stands, whichever side pushed it, so the machine stack never grows with the guest's.
/// </para>
/// <para>
/// <b>No exception crosses emitted code.</b> One thrown under a call into the loop is kept, emitted code is
/// left, and it is thrown again from here.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=B091EC
// Broiler-Falsified-If: emitted code is entered for a program another verifier admitted, or an exception unwinds through an emitted frame
// Broiler-Human:        PENDING
internal sealed unsafe class UbcX86Runner(string identity, UbcCodeMapper mapper) : UbcCodeRunner
{
    // The run whose emitted code this thread is in. A run entered from a handler of another saves it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=1CE1C5
    // Broiler-Falsified-If: it names a run other than the innermost one on this thread while emitted code is entered
    // Broiler-Human:        PENDING
    [ThreadStatic]
    private static Pass? current;

    /// <inheritdoc/>
    /// <remarks>The pages are mapped here, so memory that may not be made executable is found out before anything runs.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=A78EAF
    // Broiler-Falsified-If: it answers true for code of the other convention, or without an armed mapping of it
    // Broiler-Human:        PENDING
    public override bool Prepare(UbcVerifiedProgram program) =>
        string.Equals(UbcX86Emitter.HostForm, identity, StringComparison.Ordinal) &&
        program.FormState is UbcX86Program code && code.Map(mapper) != 0;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D9DB49
    // Broiler-Falsified-If: it answers an address in another program's code, or of a step nothing may arrive at
    // Broiler-Human:        PENDING
    public override nint CellAddress(UbcVerifiedProgram program, int unit, int step) =>
        program.FormState is not UbcX86Program code ? 0 : unit < 0 ? code.Map(mapper) : code.Step(unit, step);

    /// <inheritdoc/>
    /// <remarks>No exception crosses emitted code: a routine keeps its own and leaves, and the family throws it again.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=287BE8
    // Broiler-Falsified-If: the context is not pinned while emitted code reads it
    // Broiler-Human:        PENDING
    public override void RunCells(long[] context, nint address)
    {
        // The routine that enters is the same in every program's code, so whichever program's it is it leaves as the others do.
        fixed (long* laid = context)
        {
            ((delegate* unmanaged<long*, nint, void>)(nint)laid[UbcCellContext.Entry])(laid, address);
        }
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=916D65
    // Broiler-Falsified-If: emitted code is entered with a context, a frame or an address that is not of the operation on top, or an exception crosses an emitted frame
    // Broiler-Human:        PENDING
    public override void Run(UbcMachine machine)
    {
        if (!string.Equals(UbcX86Emitter.HostForm, identity, StringComparison.Ordinal))
        {
            // Not this process's convention: the run is left as it stands, which ends it as a violation.
            return;
        }

        var context = default(UbcX86Context);
        context.Execute = &Execute;
        context.Settle = &Settle;
        context.Call = &Call;
        context.Return = &Return;
        context.Trap = &Trap;
        context.Routine = &Routine;
        var run = new Pass(machine, mapper, &context);
        var outer = current;
        current = run;

        try
        {
            while (!run.Over)
            {
                var address = run.Locate();

                if (address == 0)
                {
                    if (run.Unmapped)
                    {
                        return;
                    }

                    // No entry point here: the loop takes one instruction and the place after it is tried.
                    run.Over = !machine.Execute(machine.Index, machine.Index, machine.Index + 1);
                    continue;
                }

                ((delegate* unmanaged<UbcX86Context*, nint, void>)context.Code)(&context, address);

                if (run.Failure is { } failure)
                {
                    run.Failure = null;

                    // Thrown anew and not with its trace kept: a hosted engine nests a run per guest call, and
                    // a trace that grows by every level makes unwinding cost the square of the depth.
                    throw failure;
                }
            }
        }
        finally
        {
            current = outer;
        }
    }

    /// <summary>
    /// Emitted code's call for a span of instructions, its first in the low half of <paramref name="span"/> and
    /// the one after its last in the high half: one when execution goes on right after the span, an address
    /// when it goes on elsewhere, zero to leave.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=3C5877
    // Broiler-Falsified-If: it answers one when execution goes on anywhere but right after the span in the same frame
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Execute(int index, long fuel, long span)
    {
        var run = current!;

        try
        {
            if (!run.Settle(fuel, 0))
            {
                return 0;
            }

            var machine = run.Machine;
            var frame = machine.Depth;
            var to = (int)(span >> 32);

            if (!machine.Execute(index, (int)span, to))
            {
                return run.End();
            }

            return machine.Index == to && machine.Depth == frame ? run.GoOn() : run.Locate();
        }
        catch (Exception failure)
        {
            return run.Fail(failure);
        }
    }

    /// <summary>Emitted code's call to charge the fuel it has run up: zero to leave.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=CE5AFE
    // Broiler-Falsified-If: an exception leaves it, or emitted code goes on after the operation ended
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Settle(int index, long fuel)
    {
        var run = current!;

        try
        {
            return run.Settle(fuel, 0) ? 1 : 0;
        }
        catch (Exception failure)
        {
            return run.Fail(failure);
        }
    }

    /// <summary>Emitted code's call to push a frame of a unit, the call's own unit of fuel in <paramref name="fuel"/>: where the unit begins, or zero to leave.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=CD02C9
    // Broiler-Falsified-If: an exception leaves it, or emitted code goes on after the operation ended
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Call(int unit, long fuel, int continuation)
    {
        var run = current!;

        try
        {
            return !run.Settle(fuel, 1) ? 0 : run.Machine.Call(unit, continuation) ? run.Locate() : run.End();
        }
        catch (Exception failure)
        {
            return run.Fail(failure);
        }
    }

    /// <summary>Emitted code's call to return to a caller it does not know the place of: that place, or zero to leave.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=B00A5A
    // Broiler-Falsified-If: an exception leaves it, or emitted code goes on after the operation ended
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Return(int index, long fuel)
    {
        var run = current!;

        try
        {
            return !run.Settle(fuel, 1) ? 0 : run.Machine.Return(index) ? run.Locate() : run.End();
        }
        catch (Exception failure)
        {
            return run.Fail(failure);
        }
    }

    /// <summary>Emitted code's call to end the operation in a trap, its family slot above its code in <paramref name="trap"/>: zero.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=E229B8
    // Broiler-Falsified-If: an exception leaves it, or emitted code goes on after the operation ended
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Trap(int index, long fuel, int trap)
    {
        var run = current!;

        try
        {
            if (run.Settle(fuel, 0))
            {
                run.Machine.Trap(index, (byte)(trap >> 16), (ushort)trap);
            }

            return run.End();
        }
        catch (Exception failure)
        {
            return run.Fail(failure);
        }
    }

    /// <summary>Emitted code's call for the family's routine: one when execution goes on after the instruction, zero to leave.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=C6FB0D
    // Broiler-Falsified-If: an exception leaves it, or emitted code goes on after the operation ended
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Routine(int index, long fuel)
    {
        var run = current!;

        try
        {
            var machine = run.Machine;
            run.Stand();
            var cost = machine.Program.Units[machine.Unit].Instructions.ItemRef(index).Row!.Cost;
            return !run.Settle(fuel, cost) ? 0 : machine.Routine(index) ? run.GoOn() : run.End();
        }
        catch (Exception failure)
        {
            return run.Fail(failure);
        }
    }

    /// <summary>One run's state between two calls out of emitted code.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=F1B546
    // Broiler-Falsified-If: an entry point reaches the pass of another thread or of a run that is not the innermost
    // Broiler-Human:        PENDING
    private sealed class Pass(UbcMachine machine, UbcCodeMapper mapper, UbcX86Context* context)
    {
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=8C45DA
        // Broiler-Human:        PENDING
        internal UbcMachine Machine { get; } = machine;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=EA1150
        // Broiler-Human:        PENDING
        internal bool Over { get; set; }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BD201E
        // Broiler-Human:        PENDING
        internal bool Unmapped { get; private set; }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BDE025
        // Broiler-Human:        PENDING
        internal Exception? Failure { get; set; }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C83D4C
        // Broiler-Human:        PENDING
        private UbcVerifiedProgram? located;

        private UbcX86Program? program;

        // How many regions the program's family declares, of those the context has room for.
        private int regions;

        private readonly int[] elementBytes = new int[X86Layout.RegionCount];

        /// <summary>Tells the machine which frame emitted code left on top; nothing is asked of it before.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=01E511
        // Broiler-Falsified-If: the machine is told of a frame emitted code did not leave on top
        // Broiler-Human:        PENDING
        internal void Stand() => Machine.Depth = (int)(context->Top - Frames()) + 1;

        /// <summary>Says which frame is on top and charges the fuel run up, or ends the operation.</summary>
        /// <param name="fuel">The fuel.</param>
        /// <param name="routine">How much of it is an instruction's a routine is about to do, and to count.</param>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=4A129F
        // Broiler-Falsified-If: a refused charge lets emitted code go on
        // Broiler-Human:        PENDING
        internal bool Settle(long fuel, long routine)
        {
            Stand();
            var frames = context->FrameFuel + routine;
            context->FrameFuel = 0;

            // With no fuel there may still be a count to correct: a return whose own unit its test has just settled.
            if ((fuel == 0 && frames == 0) || Machine.Settle((ulong)fuel, (ulong)frames))
            {
                return true;
            }

            End();
            return false;
        }

        /// <summary>Goes on right after the instructions done.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=17EA0A
        // Broiler-Falsified-If: emitted code goes on with a limit or a region from before the routine
        // Broiler-Human:        PENDING
        internal nint GoOn()
        {
            FrameLimit();
            Regions();
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7CE898
        // Broiler-Human:        PENDING
        internal nint End()
        {
            Over = true;
            return 0;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C58834
        // Broiler-Human:        PENDING
        internal nint Fail(Exception failure)
        {
            Failure = failure;
            return 0;
        }

        /// <summary>The address the operation goes on at, with the context brought up to date, or zero.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=917AD6
        // Broiler-Falsified-If: an address is answered while the context holds a plane, frames or a region the machine has replaced
        // Broiler-Human:        PENDING
        internal nint Locate()
        {
            var top = Machine.Program;

            if (!ReferenceEquals(top, located))
            {
                // Only this form's verifier writes the state this reads, so a program without it is a defect.
                program = (UbcX86Program)top.FormState!;
                context->Code = program.Map(mapper);
                located = top;
                regions = 0;
                Array.Fill(elementBytes, 1);

                foreach (var region in top.Table.Regions)
                {
                    if (region.Index < X86Layout.RegionCount)
                    {
                        regions = Math.Max(regions, region.Index + 1);
                        elementBytes[region.Index] = region.ElementBytes;
                    }
                }
            }

            if (context->Code == 0)
            {
                Unmapped = true;
                return 0;
            }

            var offset = program!.Entry(Machine.Unit, Machine.Index);

            if (offset < 0)
            {
                return 0;
            }

            // The plane and the frames are pinned arrays, alive for as long as the machine holds them.
            var words = (ulong*)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(Machine.Words));
            context->WordsStart = words;
            context->WordLimit = words + Machine.Words.Length;
            context->Words = words + Machine.WordBase;
            context->Top = Frames() + (Machine.Depth - 1);
            FrameLimit();
            Regions();
            return context->Code + offset;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=BFB2C7
        // Broiler-Falsified-If: the array may move while the address is in use
        // Broiler-Human:        PENDING
        private UbcFrameRecord* Frames() => (UbcFrameRecord*)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(Machine.Frames));

        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=697E91
        // Broiler-Falsified-If: emitted code may push a frame past the array, or one that is not paid for
        // Broiler-Human:        PENDING
        private void FrameLimit() => context->FrameLimit = Frames() + Math.Min(Machine.PaidDepth, Machine.Frames.Length);

        /// <summary>Asks the family where its regions are now.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=9EA4FA
        // Broiler-Falsified-If: the context holds a region the family has replaced, or a count that is not the array's own
        // Broiler-Human:        PENDING
        private void Regions()
        {
            for (var index = 0; index < regions; index++)
            {
                // A pinned array, by the member's contract, which the instance holds for as long as it answers it.
                // Its bytes are counted here, whatever its elements are; an array of anything but plain numbers throws.
                var region = Machine.Region((byte)index);
                context->Regions[index * 2] = region is null ? 0 : (long)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(region));
                context->Regions[(index * 2) + 1] = region is null ? 0 : Buffer.ByteLength(region) / elementBytes[index];
            }
        }
    }
}
