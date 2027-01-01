// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript;

namespace Broiler.VM.Composition.JavaScript.Cli;

/// <summary>
/// One thread for the invocations of one instance (JSH-5, JSC-358): what an invocation finds on a
/// thread that has served others, and what becomes of a thread that serves nobody.
/// </summary>
/// <remarks>
/// <b>Each of these passes on a thread made for the invocation</b>, which is what makes them the
/// checks of one that was not. The thread is kept for a moment only, so a check that is about the
/// same thread twice tries again when the machine was too busy to come back in time.
/// </remarks>
internal static partial class HostSurfaceChecks
{
    /// <summary>Runs the guest thread checks, answering the failure count.</summary>
    private static int RunGuestThread()
    {
        var failures = 0;

        // A THREAD THAT KEPT ITS FIRST INVOCATION'S CONTEXT WOULD CHARGE EVERY OTHER TO IT, and be
        // refused at the second of these, since the first spends all it was given.
        failures += PageCheck(
            "an invocation is charged for itself, on a thread that has served others",
            new Dictionary<string, string> { ["ten"] = "for (var i = 0; i < 10; i++) { page.drain(); }" },
            static session =>
            {
                Settle(session);

                for (var round = 0; round < 5; round++)
                {
                    session.Record("ten of ten=" + session.Ends("ten", VmLimitOverrides.Of(VmBudgetDimension.HostCalls, 10)));
                }

                session.Record("ten of nine=" + session.Ends("ten", VmLimitOverrides.Of(VmBudgetDimension.HostCalls, 9)));
            },
            [
                "ten of ten=Normal/NormalCompleted",
                "ten of ten=Normal/NormalCompleted",
                "ten of ten=Normal/NormalCompleted",
                "ten of ten=Normal/NormalCompleted",
                "ten of ten=Normal/NormalCompleted",
                "ten of nine=ResourceExhaustion/AllowanceExhausted",
            ]);

        failures += PageCheck(
            "between two invocations the realm refuses the very thread that ran the first and runs the second",
            new Dictionary<string, string> { ["none"] = "" },
            static session =>
            {
                Thread? guest = null;
                JsHostRealm? realm = null;
                string? between = null;

                // THE RUNTIME CALLS THIS ON THE GUEST'S THREAD as it takes a body's context off it,
                // which is after the step has closed: the one moment code of a host's runs there with
                // no invocation around it.
                var flowing = new AsyncLocal<object?>(change =>
                {
                    if (change.ThreadContextChanged && change.CurrentValue is null && ReferenceEquals(Thread.CurrentThread, guest))
                    {
                        between = Touch(realm!);
                    }
                });

                flowing.Value = new object();

                SameThreadTwice(
                    session,
                    first =>
                    {
                        guest = Thread.CurrentThread;
                        realm = first;
                        session.Record("inside=" + Touch(first));
                    },
                    second => session.Record("again=" + Touch(second)));

                flowing.Value = null;
                session.Record("between=" + between);
            },
            ["inside=touched", "again=touched", "between=RealmNotCurrent"]);

        failures += PageCheck(
            "what a host function sets on the thread is not there for the next invocation",
            new Dictionary<string, string> { ["none"] = "" },
            static session => SameThreadTwice(
                session,
                static _ =>
                {
                    var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
                    culture.NumberFormat.NumberDecimalSeparator = "!";
                    CultureInfo.CurrentCulture = culture;
                    SynchronizationContext.SetSynchronizationContext(new SynchronizationContext());
                },
                _ =>
                {
                    session.Record("separator=" + CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);
                    session.Record("synchronization=" + (SynchronizationContext.Current is null ? "none" : "kept"));
                }),
            ["separator=" + CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator, "synchronization=none"]);

        failures += PageCheck(
            "a recursion that runs out of depth does so again in every later invocation",
            new Dictionary<string, string>
            {
                ["deep"] =
                    """
                    var depth = 0, first;
                    function down() { depth++; down(); }
                    try { down(); print('no-throw'); }
                    catch (e) { first = first || depth; print((e instanceof RangeError) + ',' + (depth === first) + ',' + (depth > 1000)); }
                    """,
            },
            static session =>
            {
                Settle(session);

                for (var round = 0; round < 3; round++)
                {
                    session.Script("deep");
                }
            },
            ["true,true,true", "true,true,true", "true,true,true"]);

        failures += PageCheck(
            "an invocation that ended in a throw leaves the thread as it found it",
            new Dictionary<string, string>
            {
                ["throws"] = "page.as('frame', function () { throw new Error('uncaught'); });",
                ["after"] = "print('after=' + page.who());",
            },
            static session =>
            {
                Settle(session);
                session.Record("throws=" + session.Ends("throws"));
                session.Script("after");
            },
            ["throws=ProfileFault/ProfileFaultUnspecified", "after=page"]);

        // AN INTERRUPT THAT COMES AFTER THE BODY IT WAS MEANT FOR finds the thread waiting, where what it
        // raises has nobody to catch it but the thread itself. Compiled ahead of time for Windows a process
        // interrupts no thread: all `Thread.Interrupt` does there is to throw.
        if (System.OperatingSystem.IsWindows() && !RuntimeFeature.IsDynamicCodeSupported)
        {
            System.Console.WriteLine("skip an interrupt that reaches a waiting thread ends nothing: this process can interrupt none");
        }
        else
        {
            failures += PageCheck(
                "an interrupt that reaches a waiting thread ends nothing",
                new Dictionary<string, string> { ["after"] = "print('after');" },
                static session =>
                {
                    Settle(session);

                    for (var round = 0; round < 5; round++)
                    {
                        Thread? guest = null;
                        session.Turn(_ => guest = Thread.CurrentThread);
                        guest!.Interrupt();
                        Thread.Sleep(5);
                    }

                    session.Script("after");
                },
                ["after"]);
        }

        failures += PageCheck(
            "a thread with nothing to run ends",
            new Dictionary<string, string> { ["none"] = "" },
            static session =>
            {
                Thread? guest = null;
                Settle(session);
                session.Turn(_ => guest = Thread.CurrentThread);
                session.Record("ended=" + SpinWait.SpinUntil(() => !guest!.IsAlive, System.TimeSpan.FromSeconds(20)));
                session.Turn(_ => session.Record("another=" + !ReferenceEquals(Thread.CurrentThread, guest)));
            },
            ["ended=True", "another=True"]);

        failures += CheckWaitingThread();

        return failures;
    }

    /// <summary>Invokes an instance often enough that its thread is kept, which it is not from the first.</summary>
    private static void Settle(PageSession session)
    {
        for (var turn = 0; turn < 20; turn++)
        {
            session.Turn(static _ => { });
        }
    }

    /// <summary>
    /// A thread that waits for an invocation holds nothing of the instance it last ran, whose realm is
    /// the largest thing this profile retains.
    /// </summary>
    /// <remarks>
    /// It is observed while the thread waits, and it waits a moment: a machine too busy to collect in
    /// that time proves nothing either way, and the check begins again.
    /// </remarks>
    private static int CheckWaitingThread()
    {
        const string Title = "a thread that waits holds nothing of the instance it ran";

        for (var attempt = 0; attempt < 40; attempt++)
        {
            var (realm, guest) = RunAndRelease();

            while (guest.IsAlive)
            {
                System.GC.Collect();

                if (!realm.IsAlive && guest.IsAlive)
                {
                    System.Console.WriteLine("ok   " + Title);
                    return 0;
                }
            }
        }

        return Report(Title, "no realm was collected while the thread that ran it waited");
    }

    /// <summary>Invokes an instance until its thread is kept, lets it go, and answers what is left to look at.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (System.WeakReference Realm, Thread Guest) RunAndRelease()
    {
        System.WeakReference? realm = null;
        Thread? guest = null;

        _ = PageCheck(
            string.Empty,
            new Dictionary<string, string> { ["none"] = "" },
            session =>
            {
                Settle(session);
                session.Turn(asked =>
                {
                    // It is charged for something, since what the core remembers for a thread is the
                    // meter it charged there last.
                    _ = asked.NewObject();
                    realm = new System.WeakReference(asked);
                    guest = Thread.CurrentThread;
                });
            },
            [],
            ceilings: null,
            VmAllowanceMode.Pooled,
            form: null,
            quiet: true);

        return (realm!, guest!);
    }

    /// <summary>
    /// Runs two turns one after the other until both run on one thread, and lets the check record
    /// from the second only then.
    /// </summary>
    private static void SameThreadTwice(
        PageSession session, System.Action<JsHostRealm> first, System.Action<JsHostRealm> second)
    {
        for (var attempt = 0; attempt < 100; attempt++)
        {
            Thread? guest = null;
            var recorded = session.Recorded;
            var same = false;

            session.Turn(realm =>
            {
                guest = Thread.CurrentThread;
                first(realm);
            });
            session.Turn(realm =>
            {
                same = ReferenceEquals(Thread.CurrentThread, guest);

                if (same)
                {
                    second(realm);
                }
            });

            if (same || session.Failure is not null)
            {
                return;
            }

            session.Forget(recorded);
        }

        session.Record("two turns never ran on one thread");
    }

    /// <summary>Touches a realm, answering what refused it, or that nothing did.</summary>
    private static string Touch(JsHostRealm realm)
    {
        try
        {
            _ = realm.NewObject();
            return "touched";
        }
        catch (JsHostSurfaceException refusal)
        {
            return refusal.Refusal.ToString();
        }
    }
}
