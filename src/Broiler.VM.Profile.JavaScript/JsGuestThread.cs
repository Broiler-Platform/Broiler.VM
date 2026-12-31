// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   14
// Annotated:        14/14
// Exempt:           15
// Human-reviewed:   0/14
// IP risk:          Low
// Security risk:    High
// Criteria:         7/7
// Resource impact:  4/10 max
// Unverified:       14
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading;
using Broiler.VM.Abstractions;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>
/// The thread one engine's guest code runs on: started when there is something to run, and kept
/// from one invocation to the next for as long as they keep coming (JSC-358).
/// </summary>
/// <remarks>
/// <para>
/// <b>The profile chooses the stack the guest runs on</b>, and <see cref="JsExecution"/> says why and
/// how large it is; what this type decides is how long the thread that has it lives. A thread for
/// every invocation is a price an invocation pays before it does anything, and an embedder that
/// dispatches many small events pays little else. So once an instance has been invoked often enough
/// to have shown that it is such an embedder's, its thread waits a moment for the next one. An
/// instance that runs a script and is done with - every one of a conformance suite's - never leaves a
/// thread waiting.
/// </para>
/// <para>
/// <b>Each body runs in the execution context captured from its own caller.</b> The core's ambient
/// meter, and everything else a caller keeps in an <c>AsyncLocal</c>, is found through that context,
/// and a thread takes the one it was started under. One that ran its bodies in the first one's would
/// charge every invocation to the first, and no program that is invoked once would show it. The
/// synchronization context and the culture a host function set go with it. What host code leaves with
/// the thread itself - a thread static, a priority, an interrupt that came too late for the body it was
/// meant for - is there for the next invocation or not, as on a thread of any pool.
/// </para>
/// <para>
/// <b>Nobody tells this profile that an instance was released</b>, so nothing here waits to be told.
/// A thread with nothing to run ends by itself, one that waits holds no reference to the engine, and
/// one is replaced after a number of invocations, because the pages of stack a deep one used stay
/// with the thread that used them.
/// </para>
/// </remarks>
/// <param name="meter">The core's ambient meter, which every body here is charged through.</param>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=5CD8D9
// Broiler-Falsified-If: a body runs on the caller's stack, or in a context other than its own caller's; or a thread outlives its engine's last invocation by more than the time it is kept
// Broiler-Human:        PENDING
internal sealed class JsGuestThread(IVmMeter meter)
{
    /// <summary>How many invocations an instance has before its thread is kept for the next.</summary>
    /// <remarks>
    /// More than a host makes that runs a program and lets it go: the embedder's installation, a few
    /// scripts, a drain or two.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=E9788F
    // Broiler-Human:        PENDING
    internal const int InvocationsBeforeKept = 16;

    /// <summary>How long a thread with nothing to run waits for the next invocation, in milliseconds.</summary>
    /// <remarks>
    /// Long enough that a page drawing frames or handling input keeps one thread, and short enough
    /// that an instance nobody invokes holds none. An invocation that comes later starts a thread, and
    /// one that comes this seldom does not notice.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=B13CCE
    // Broiler-Human:        PENDING
    internal const int KeptMilliseconds = 100;

    /// <summary>How many invocations one thread serves before it is replaced.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=924F14
    // Broiler-Human:        PENDING
    internal const int InvocationsServed = 1_024;

    private Worker? parked;

    private int invocations;

    /// <summary>
    /// Runs <paramref name="body"/> on this engine's guest thread and waits for it. What it throws is
    /// thrown here, so the caller sees the exception it would have seen had the body run inline.
    /// </summary>
    /// <remarks>
    /// One body at a time, which the core holds an instance to. A second one that came all the same -
    /// or one that comes after a caller was interrupted out of its wait, whose body is still running -
    /// finds no thread waiting and is given another.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=EA26F4
    // Broiler-Falsified-If: two bodies run on one thread at once, or an exception a body raised does not reach its caller
    // Broiler-Human:        PENDING
    internal void Run(Action body)
    {
        // Captured here and not where the thread is started: it is this caller's, and the next
        // caller's is another.
        var context = ExecutionContext.Capture();
        var worker = Interlocked.Exchange(ref parked, null);

        if (worker is null || !worker.TryTake())
        {
            worker = new Worker();
        }

        var keep = invocations >= InvocationsBeforeKept || ++invocations == InvocationsBeforeKept;
        var raised = worker.Run(body, context, meter, keep);

        if (worker.IsParked)
        {
            Volatile.Write(ref parked, worker);
        }

        raised?.Throw();
    }

    /// <summary>Whose a thread is at the moment.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=43E423
    // Broiler-Human:        PENDING
    private enum WorkerState
    {
        /// <summary>It waits for a body, and the first caller to take it has it.</summary>
        Parked,

        /// <summary>A caller has it, and a body is on its way or running.</summary>
        Taken,

        /// <summary>It has ended, or is ending, and takes no other body.</summary>
        Ended,
    }

    /// <summary>One thread, and the hand-over between it and the caller waiting for it.</summary>
    /// <remarks>
    /// The two take turns, so each event has one side that sets it and one that waits. Both waits spin
    /// for a moment before they block, which is what makes an invocation that follows another at once
    /// cost a hand-over and not two wake-ups.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=C57B26
    // Broiler-Falsified-If: a body handed over is never run, or is run twice
    // Broiler-Human:        PENDING
    private sealed class Worker
    {
        private readonly ManualResetEventSlim handed = new(initialState: false);
        private readonly ManualResetEventSlim finished = new(initialState: false);

        // A caller made it, so it begins in that caller's hands.
        private WorkerState state = WorkerState.Taken;

        private Action? body;
        private ExecutionContext? context;
        private IVmMeter? ambient;
        private bool kept;
        private ExceptionDispatchInfo? raised;

        // How many bodies were handed over, and how many of them have ended. The event that says one has
        // may be set twice for it, when an interrupt breaks the first time off, and the second must not
        // pass for the next one's.
        private int given;
        private int ended;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=728B51
        // Broiler-Human:        PENDING
        internal Worker()
        {
            // Started without a context of its own: the one that is current belongs to an invocation,
            // and the thread would hold it for as long as it waits.
            new Thread(Serve, JsExecution.GuestStackBytes)
            {
                IsBackground = true,
                Name = "broiler-js-guest",
            }.UnsafeStart();
        }

        /// <summary>Whether it waits for another body.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D52D4F
        // Broiler-Human:        PENDING
        internal bool IsParked => Interlocked.CompareExchange(ref state, WorkerState.Parked, WorkerState.Parked) == WorkerState.Parked;

        /// <summary>Takes a waiting thread for one body, unless it has given up waiting.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=6C9A97
        // Broiler-Human:        PENDING
        internal bool TryTake() => Interlocked.CompareExchange(ref state, WorkerState.Taken, WorkerState.Parked) == WorkerState.Parked;

        /// <summary>
        /// Hands over one body, waits for it, and answers what it raised. The thread waits for another
        /// afterwards when <paramref name="keep"/> says so, and ends otherwise.
        /// </summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=33F05C
        // Broiler-Falsified-If: it returns before the body has ended
        // Broiler-Human:        PENDING
        internal ExceptionDispatchInfo? Run(Action work, ExecutionContext? caller, IVmMeter meter, bool keep)
        {
            body = work;
            context = caller;
            ambient = meter;
            kept = keep;
            given++;
            handed.Set();

            do
            {
                finished.Wait();
                finished.Reset();
            }
            while (Volatile.Read(ref ended) != given);

            var failure = raised;
            raised = null;
            return failure;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=599DF2
        // Broiler-Falsified-If: it ends while a caller that took it waits
        // Broiler-Human:        PENDING
        private void Serve()
        {
            // A caller that suppressed the flow of its context hands over none, and its body runs in
            // the empty one, as it would on a thread of its own.
            var empty = ExecutionContext.Capture()!;

            for (var served = 1; ; served++)
            {
                if (!Undisturbed(static worker => worker.handed.Wait(KeptMilliseconds)))
                {
                    if (Interlocked.CompareExchange(ref state, WorkerState.Ended, WorkerState.Parked) == WorkerState.Parked)
                    {
                        return;
                    }

                    // Taken in the moment it gave up, so a body is on its way.
                    _ = Undisturbed(static worker => worker.handed.Wait(Timeout.Infinite));
                }

                handed.Reset();
                RunHanded(empty);

                // Said before the caller is let go, so that it knows whether to keep the thread.
                var last = !kept || served == InvocationsServed;
                Interlocked.Exchange(ref state, last ? WorkerState.Ended : WorkerState.Parked);
                Volatile.Write(ref ended, given);
                _ = Undisturbed(static worker =>
                {
                    worker.finished.Set();
                    return true;
                });

                if (last)
                {
                    return;
                }
            }
        }

        /// <summary>Does what the thread does between two bodies, again where an interrupt broke it off.</summary>
        /// <remarks>
        /// <b>An interrupt meant for a body that has ended is let go of here.</b> Host code may interrupt
        /// the thread its function was called on, and it is raised wherever the thread next blocks - in
        /// waiting, or at a lock somebody else is in. One raised out here would end the process, as
        /// anything does that leaves a thread's first frame.
        /// </remarks>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=60BF09
        // Broiler-Falsified-If: an interrupt raised between two bodies leaves the thread's first frame
        // Broiler-Human:        PENDING
        private bool Undisturbed(Func<Worker, bool> step)
        {
            while (true)
            {
                try
                {
                    return step(this);
                }
                catch (ThreadInterruptedException)
                {
                }
            }
        }

        /// <summary>Runs the body that was handed over, in its caller's context.</summary>
        /// <remarks>
        /// Not inlined: its frame is what refers to the body, and through it to the engine, and it has
        /// to be gone while the thread waits.
        /// <para>
        /// <b>And the core remembers, for each thread, the meter it last looked up</b>, which leads to
        /// the operation, the instance and its whole realm, until the thread looks one up again. So it
        /// is asked once more here, outside every step, where the answer is that there is none and that
        /// is what it then remembers.
        /// </para>
        /// </remarks>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=EB9736
        // Broiler-Falsified-If: a waiting thread refers to the last body it ran
        // Broiler-Human:        PENDING
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RunHanded(ExecutionContext empty)
        {
            var work = body!;
            var caller = context;
            body = null;
            context = null;

            try
            {
                ExecutionContext.Run(caller ?? empty, static run => ((Action)run!)(), work);
            }
            catch (Exception failure)
            {
                raised = ExceptionDispatchInfo.Capture(failure);
            }

            _ = Undisturbed(static worker =>
            {
                _ = worker.ambient!.Poll();
                return true;
            });

            ambient = null;
        }
    }
}
