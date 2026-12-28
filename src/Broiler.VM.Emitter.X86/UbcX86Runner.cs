// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   14
// Annotated:        14/14
// Exempt:           13
// Human-reviewed:   0/14
// IP risk:          Low
// Security risk:    Critical
// Criteria:         20/20
// Resource impact:  2/10 max
// Unverified:       14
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F8EC97
    // Broiler-Falsified-If: it answers an address that is not the first byte of an instruction the emitter marked as an entry
    // Broiler-Human:        PENDING
    internal int Entry(int unit, int index) => code.Entries[unit][index];
}

/// <summary>What emitted code reads through <c>r12</c>. The emitter writes these offsets.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=B8260A
// Broiler-Falsified-If: a field sits at another offset than X86UnitEmitter reads it at
// Broiler-Human:        PENDING
[StructLayout(LayoutKind.Explicit)]
internal unsafe struct UbcX86Context
{
    /// <summary>Executes a span of instructions.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=53065C
    // Broiler-Falsified-If: it names anything but the runner's own unmanaged entry point for a span
    // Broiler-Human:        PENDING
    [FieldOffset(0)]
    internal delegate* unmanaged<int, long, long, nint> Execute;

    /// <summary>Charges fuel.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=3D7AAF
    // Broiler-Falsified-If: it names anything but the runner's own unmanaged entry point for a settlement
    // Broiler-Human:        PENDING
    [FieldOffset(8)]
    internal delegate* unmanaged<int, long, nint> Settle;

    /// <summary>The first word of the frame on top.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=3B436B
    // Broiler-Falsified-If: it is stale when emitted code reads it
    // Broiler-Human:        PENDING
    [FieldOffset(16)]
    internal ulong* Words;
}

/// <summary>Runs an operation on emitted code.</summary>
/// <remarks>
/// <para>
/// <b>One entry from managed code, whatever the guest's depth.</b> The loop owns the frames, so a guest call
/// is a jump to the callee's code after the loop has pushed its frame, and the machine stack never grows
/// with the guest's.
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=D9D7D6
    // Broiler-Falsified-If: emitted code is entered with a context, a frame or an address that is not of the operation on top, or an exception crosses an emitted frame
    // Broiler-Human:        PENDING
    public override void Run(UbcMachine machine)
    {
        if (!string.Equals(UbcX86Emitter.HostForm, identity, StringComparison.Ordinal))
        {
            // Not this process's convention: the run is left as it stands, which ends it as a violation.
            return;
        }

        UbcX86Context context;
        context.Execute = &Execute;
        context.Settle = &Settle;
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

                ((delegate* unmanaged<UbcX86Context*, nint, void>)run.Enter)(&context, address);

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
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=CB2FC8
    // Broiler-Falsified-If: it answers one when execution goes on anywhere but right after the span in the same frame
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Execute(int index, long fuel, long span)
    {
        var run = current!;

        try
        {
            var machine = run.Machine;

            if (fuel != 0 && !machine.Settle((ulong)fuel))
            {
                run.Over = true;
                return 0;
            }

            var frame = machine.Depth;

            var to = (int)(span >> 32);

            if (!machine.Execute(index, (int)span, to))
            {
                run.Over = true;
                return 0;
            }

            return machine.Index == to && machine.Depth == frame ? 1 : run.Locate();
        }
        catch (Exception failure)
        {
            run.Failure = failure;
            return 0;
        }
    }

    /// <summary>Emitted code's call to charge the fuel it has run up: zero to leave.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=0546ED
    // Broiler-Falsified-If: it answers anything but zero after a refused charge
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Settle(int index, long fuel)
    {
        var run = current!;

        try
        {
            run.Over = !run.Machine.Settle((ulong)fuel);
            return run.Over ? 0 : 1;
        }
        catch (Exception failure)
        {
            run.Failure = failure;
            return 0;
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

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D15229
        // Broiler-Falsified-If: it is the entering routine of another program's code than the one Locate answered an address in
        // Broiler-Human:        PENDING
        internal nint Enter { get; private set; }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C83D4C
        // Broiler-Human:        PENDING
        private UbcVerifiedProgram? located;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1F1E41
        // Broiler-Human:        PENDING
        private UbcX86Program? program;

        /// <summary>The address the operation goes on at, with the context's words brought up to date, or zero.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=D1F7CE
        // Broiler-Falsified-If: it answers an address outside the program of the frame on top, or leaves the context naming another frame's words
        // Broiler-Human:        PENDING
        internal nint Locate()
        {
            var top = Machine.Program;

            if (!ReferenceEquals(top, located))
            {
                // Only this form's verifier writes the state this reads, so a program without it is a defect.
                program = (UbcX86Program)top.FormState!;
                Enter = program.Map(mapper);
                located = top;
            }

            if (Enter == 0)
            {
                Unmapped = true;
                return 0;
            }

            var offset = program!.Entry(Machine.Unit, Machine.Index);

            if (offset < 0)
            {
                return 0;
            }

            // The plane is a pinned array, alive for as long as the machine holds it.
            context->Words = (ulong*)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(Machine.Words)) + Machine.WordBase;
            return Enter + offset;
        }
    }
}
