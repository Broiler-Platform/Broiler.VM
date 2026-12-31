// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   16
// Annotated:        16/16
// Exempt:           2
// Human-reviewed:   0/16
// IP risk:          Low
// Security risk:    High
// Criteria:         7/7
// Resource impact:  7/10 max
// Unverified:       16
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Diagnostics.CodeAnalysis;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>One queued job: what it calls, and what has to be so again when it does.</summary>
/// <param name="Callable">What the job calls.</param>
/// <param name="Arguments">What it is called with.</param>
/// <param name="Referrer">The script or module that was active when the job was queued.</param>
/// <param name="Context">
/// The embedder's context its callback was registered in, where one was asked, or
/// <see cref="JsEngine.Unasked"/>.
/// </param>
/// <param name="Offered">Whether the embedder runs it: every job but one the embedder queued itself.</param>
/// <param name="Registry">The registry whose cleanup it is, where it is one.</param>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=6E15C1
// Broiler-Human:        PENDING
internal readonly record struct JsJob(
    JsValue Callable, JsValue[] Arguments, string Referrer, object? Context, bool Offered, JsFinalizationRegistryObject? Registry = null);

// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=7BBE7E
// Broiler-Human:        PENDING
internal sealed partial class JsEngine
{

    /// <summary>Adds one job to the queue.</summary>
    /// <remarks>
    /// <para>
    /// <b>Enqueueing is charged.</b> A program that enqueues without bound is a program that has
    /// bought unbounded future work with a bounded present, and the charge is what makes the queue
    /// a thing the allowance covers rather than a hole beside it.
    /// </para>
    /// <para>
    /// <b>The job keeps the script or module that was active when it was enqueued</b> (JSD-0024
    /// section 20.3): HostEnqueuePromiseJob requires it to be the active one again when the job
    /// runs, so eval code or a <c>Function</c> a job's built-in callable evaluates resolves its
    /// <c>import()</c> against the code that queued the job, not against nothing.
    /// </para>
    /// <para>
    /// <b>And the embedder's context, asked for here</b> unless the caller has it already, because the
    /// callback the job calls was registered earlier (section 21).
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=7CA0E3
    // Broiler-Human:        PENDING
    internal void EnqueueJob(JsValue callable, JsValue[] arguments) =>
        EnqueueJobIn(CaptureJobContext(), callable, arguments);

    /// <summary>Adds a job whose callback was registered in <paramref name="context"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=39BAFE
    // Broiler-Human:        PENDING
    internal void EnqueueJobIn(object? context, JsValue callable, JsValue[] arguments) =>
        Enqueue(new JsJob(callable, arguments, activeReferrer, context, Offered: true));

    /// <summary>Adds the job that calls a registry's cleanup callback, in the context the registry was made in.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=0CB38A
    // Broiler-Human:        PENDING
    internal void EnqueueCleanup(JsFinalizationRegistryObject registry) =>
        Enqueue(new JsJob(
            JsValue.Object(Realm.FinalizationCleanupJob),
            [JsValue.Object(registry)],
            activeReferrer,
            registry.Context,
            Offered: true,
            registry));

    /// <summary>Adds a job the embedder queued, which it is not asked about again.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=BA5BB4
    // Broiler-Human:        PENDING
    internal void EnqueueHostJob(JsValue callable) =>
        Enqueue(new JsJob(callable, [], activeReferrer, null, Offered: false));

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=C0AD34
    // Broiler-Human:        PENDING
    private void Enqueue(JsJob job)
    {
        Charge(1);
        Retain(64);
        jobs.Enqueue(job);
    }

    /// <summary>
    /// The embedder's answer to which context a job runs in, when its surface gives one; recognised
    /// once, when the realm is handed over (JSD-0024 section 21).
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F10AE9
    // Broiler-Human:        PENDING
    internal IJsHostJobContexts? JobContexts { get; set; }

    /// <summary>
    /// The embedder's context for a callback being registered now, or nothing where no embedder
    /// answers.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=057D7A
    // Broiler-Falsified-If: a callback a later job calls is registered without this being asked at its registration
    // Broiler-Human:        PENDING
    internal object? CaptureJobContext() =>
        JobContexts is not { } contexts ? null
            : lent is { } context ? context.Item1
            : HostRealm.CaptureJobContext(contexts);

    /// <summary>The context of a callback registered where the embedder could not be asked for one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=395A5D
    // Broiler-Human:        PENDING
    internal static readonly object Unasked = new();

    /// <summary>The context callbacks are registered in now instead of the embedder's answer, while one is lent.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3E14B6
    // Broiler-Human:        PENDING
    private ValueTuple<object?>? lent;

    /// <summary>
    /// Registers what an earlier request of the guest's leads to in the context of that request.
    /// </summary>
    /// <remarks>
    /// For a request an embedder answers later, from a turn of its own: whoever is speaking then asked
    /// for nothing.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=F81336
    // Broiler-Falsified-If: a callback registered here has a context other than the one given, or one registered afterwards has it
    // Broiler-Human:        PENDING
    internal void RegisterIn(object? context, Action register)
    {
        var outer = lent;
        lent = new(context);

        try
        {
            register();
        }
        finally
        {
            lent = outer;
        }
    }

    /// <summary>
    /// Runs every job that is due, and every job those enqueue, until none is left.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The host decides when this happens and this profile never decides for it.</b> An
    /// embedding that runs one script and stops, one that runs several in one realm, and one that
    /// interleaves them with its own work all want different drain points, and a queue drained
    /// implicitly at a point nobody stated is a behaviour no embedder can reason about. The host
    /// asks by invoking the reserved entry point named in <see cref="JsExecution"/>.
    /// </para>
    /// <para>
    /// <b>A job that never settles is a resource exhaustion and not a hang.</b> A job may enqueue
    /// another job, so this loop is not bounded by the queue's length at entry; what bounds it is
    /// the allowance, charged per job here and per instruction inside each one. A program whose
    /// jobs enqueue jobs for ever spends its fuel and the operation ends naming <c>Fuel</c> —
    /// which is the same answer a program that loops for ever gets, and deliberately so.
    /// </para>
    /// <para>
    /// <b>A job that throws does not stop the drain.</b> The language says an unhandled rejection
    /// is the host's business and that the queue continues; the thrown value is carried out to the
    /// host through the return value rather than being swallowed, and the remaining jobs still run.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=7; Fingerprint=412B02
    // Broiler-Falsified-If: a job runs at a point the host did not ask for, or an endless queue is a hang rather than an exhaustion
    // Broiler-Human:        PENDING
    internal JsValue DrainJobs()
    {
        JsThrow? first = null;

        while (jobs.Count != 0)
        {
            Charge(1);
            var job = jobs.Dequeue();

            try
            {
                CallJob(job);
            }
            catch (JsThrow thrown)
            {
                first ??= thrown;
            }

            // A WAITER THAT IS DUE IS SETTLED BETWEEN TWO JOBS, as a job the host enqueued: a queue
            // that keeps refilling itself must not starve the timeouts it waits on (JSC-267).
            if (asyncWaiters.Count != 0)
            {
                _ = SettleWaiters(wait: false);
            }
        }

        if (first is not null)
        {
            // Where an embedder answers for contexts the value is not read again (`LineOf`).
            throw JobContexts is null ? new JsThrow(first.Value, Render(first.Value)) : first;
        }

        return JsValue.Undefined;
    }

    /// <summary>
    /// Runs at most one due job and says whether the queue still holds anything.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>This is the same queue and the same jobs as <see cref="DrainJobs"/>; what differs is who
    /// decides when the next one runs.</b> A drain runs the queue to exhaustion inside one
    /// operation, which is what a host that wants a script settled asks for. A host that wants an
    /// event loop of its own — one that can interleave its work with the guest's, or stop between
    /// turns and never resume — needs the turn to be the unit, and a queue drained to exhaustion
    /// cannot give it one.
    /// </para>
    /// <para>
    /// <b>A job that throws does not stop the stepping</b>, exactly as it does not stop a drain: the
    /// value is carried out and the queue keeps its remaining jobs, so a host stepping through a
    /// program sees the same sequence of faults, one at a time, that a drain would have folded into
    /// the first.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=5BCA39
    // Broiler-Falsified-If: more than one job runs in a step, or a step reports a queue state the queue does not have
    // Broiler-Human:        PENDING
    internal bool StepOneJob([NotNullWhen(true)] out JsThrow? thrown)
    {
        thrown = null;

        if (jobs.Count == 0)
        {
            return false;
        }

        Charge(1);
        var job = jobs.Dequeue();

        try
        {
            CallJob(job);
        }
        catch (JsThrow raised)
        {
            thrown = raised;
            return true;
        }

        return false;
    }

    /// <summary>
    /// Calls one dequeued job with the script or module that queued it as the active one.
    /// </summary>
    /// <remarks>
    /// A job whose callable is a guest function enters a frame that sets its own referrer anyway; a
    /// built-in one - <c>eval</c>, the <c>Function</c> constructor, a host function - enters none,
    /// and this is what it then sees. The previous referrer is restored however the job ends.
    /// <para>
    /// <b>The whole job is the embedder's to run, and not only its callback</b>: resolving what a
    /// callback answered, or passing a value on where there is none, reads a <c>then</c> that may be a
    /// getter.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=FBC681
    // Broiler-Human:        PENDING
    private void CallJob(JsJob job)
    {
        var outerReferrer = activeReferrer;
        activeReferrer = job.Referrer;

        try
        {
            if (job.Offered && JobContexts is not null)
            {
                OfferJob(job);
            }
            else
            {
                _ = Call(job.Callable, JsValue.Undefined, job.Arguments);
            }
        }
        finally
        {
            activeReferrer = outerReferrer;
        }
    }

    /// <summary>Hands one job to the embedder to run; apart, so that a job nobody is asked about makes no closure.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=0908CB
    // Broiler-Falsified-If: a registry whose cleanup did not run counts as one that has it queued
    // Broiler-Human:        PENDING
    private void OfferJob(JsJob job)
    {
        var ran = false;

        try
        {
            _ = RunInJobContext(job.Context, () =>
            {
                ran = true;
                _ = Call(job.Callable, JsValue.Undefined, job.Arguments);
            });
        }
        finally
        {
            if (!ran && job.Registry is { } registry)
            {
                registry.CleanupQueued = false;
                registry.CleanupLeftOut = true;
            }
        }
    }

    /// <summary>
    /// Runs guest code in a context captured for it, and answers whether it ran: the embedder may
    /// leave it out, and what nobody could be asked about is left out here.
    /// </summary>
    /// <remarks>
    /// <b>Code whose owner is unknown is not run as somebody's.</b> A callback has no owner only where
    /// it was registered outside every step, by code the engine reached in reading an entry's
    /// completion value, and an embedder handed nothing for it would take it for its own page's.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=6479C7
    // Broiler-Falsified-If: code registered where nobody could be asked runs in a composition whose embedder answers for contexts
    // Broiler-Human:        PENDING
    private bool RunInJobContext(object? context, Action run)
    {
        if (JobContexts is { } contexts)
        {
            return !ReferenceEquals(context, Unasked) && HostRealm.RunInJobContext(contexts, context, run);
        }

        run();
        return true;
    }

    /// <summary>
    /// Drops every queued job without running any of it.
    /// </summary>
    /// <remarks>
    /// The terminal unwind's whole of the work, and it deliberately runs <b>no guest code</b>:
    /// roadmap section 12 says the unwind must run nothing able to request a load or to suspend,
    /// and the only way to promise that about a queue of guest callables is not to call them.
    /// Whatever they would have done is not done, which is what abandoning an operation means.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=59F781
    // Broiler-Falsified-If: a queued job runs during an unwind
    // Broiler-Human:        PENDING
    internal int DropPendingJobs()
    {
        var dropped = jobs.Count;
        jobs.Clear();

        // A DROPPED CLEANUP JOB LEAVES ITS REGISTRATIONS MARKED, and the next sweep - if the instance
        // is ever drained again - queues a fresh one for them (JSD-0029 section 4.5).
        ForgetQueuedCleanups();
        return dropped;
    }
}
