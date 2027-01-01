// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript;

namespace Broiler.VM.Composition.JavaScript.Cli;

/// <summary>
/// How an operation leaves host code: a <c>RangeError</c> through thousands of host functions on one stack, and
/// the end of an allowance that one of them swallowed.
/// </summary>
internal static partial class HostSurfaceChecks
{
    /// <summary>Runs the unwinding checks in every form, answering the failure count.</summary>
    private static int RunUnwinding()
    {
        var failures = 0;

        // EACH CROSSING OF THE SEAM TRANSLATES A THROW, which is a throw made for one that was caught. Made
        // inside the `catch` it took stack for as long as the recursion went on unwinding, and the process
        // ended where the guest was owed its RangeError (JSC-359). The lane is a process, so that it comes to
        // its end at all is the larger half of this check.
        failures += PageCheck(
            "a function that reaches itself through host functions is refused as one that calls itself",
            new Dictionary<string, string>
            {
                ["check"] =
                    """
                    const answer = f => { try { f(); return 'returned'; } catch (e) { return e instanceof RangeError ? 'RangeError' : String(e); } };
                    print('a host function=' + answer(function f() { page.as('frame', f); }));
                    print('one that raises again=' + answer(function f() { page.adapted(f); }));
                    const handler = {}, proxy = new Proxy(function () {}, handler);
                    handler.apply = page.adapted.bind(null, proxy);
                    print('no function of the guest between them=' + answer(proxy));
                    const value = { toString() { page.style.left = value; return ''; } };
                    print('a hook=' + answer(() => { page.style.left = value; }));
                    print('afterwards=' + page.who());
                    """,
            },
            static session =>
            {
                session.Turn(static realm => realm.DefineValue(
                    realm.GetProperty(realm.Global, "page"), "adapted", realm.NewMethod("adapted", Adapted)));
                session.Script("check");
            },
            [
                "a host function=RangeError",
                "one that raises again=RangeError",
                "no function of the guest between them=RangeError",
                "a hook=RangeError",
                "afterwards=page",
            ]);

        // A HOST THAT CATCHES EVERYTHING BUYS THE CHANCE TO RELEASE WHAT IT HOLDS, and the guest nothing
        // (`JsHostTerminatedException`). `mark` crosses the seam without touching the realm, so nothing but the
        // profile keeps the guest from calling it once the operation is over (JSC-360).
        foreach (var (route, script) in new[]
        {
            ("body", "page.guarded(endless); page.mark('went on after a host body');"),
            ("hook", "guarding.anything; page.mark('went on after a hook');"),
            ("job", "page.guardedJob(endless); Promise.resolve().then(() => page.mark('went on after a job')); page.drain();"),
        })
        {
            failures += PageCheck(
                $"the guest ends where a host {route} swallowed the end of the operation",
                new Dictionary<string, string>
                {
                    ["setup"] = "function endless() { while (true) { } }",
                    ["check"] = script,
                },
                static session =>
                {
                    session.Script("setup");
                    session.Turn(realm =>
                    {
                        var page = realm.GetProperty(realm.Global, "page");
                        realm.DefineValue(page, "mark", realm.NewMethod("mark", (_, _, arguments) =>
                        {
                            session.Record(arguments[0].AsString() ?? "?");
                            return JsHostValue.Undefined;
                        }));
                        realm.DefineValue(page, "guardedJob", realm.NewMethod("guardedJob", (r, _, arguments) =>
                        {
                            var work = arguments[0];
                            r.EnqueueJob(() => Swallow(r, work));
                            return JsHostValue.Undefined;
                        }));
                        realm.DefineValue(realm.Global, "guarding", realm.NewExotic(new Guarding()));
                    });
                    session.Record(session.Ends("check") + ", " + session.Exhausted);
                },
                ["ResourceExhaustion/AllowanceExhausted, Fuel at Invocation"],
                new Dictionary<VmBudgetDimension, ulong> { [VmBudgetDimension.Fuel] = 2_000_000UL },
                VmAllowanceMode.Replenishing);
        }

        return failures;
    }

    /// <summary>
    /// Calls a guest's function as an embedder built of layers does, each with an exception type of its own: what
    /// the guest throws is made into one after the other on its way out, and into a guest's throw again at the end.
    /// </summary>
    private static JsHostValue Adapted(
        JsHostRealm realm, JsHostValue receiver, System.ReadOnlySpan<JsHostValue> arguments)
    {
        try
        {
            return Through(layers: 4, realm, arguments[0]);
        }
        catch (AdapterException raised)
        {
            throw realm.Throw(raised.Thrown);
        }
    }

    private static JsHostValue Through(int layers, JsHostRealm realm, JsHostValue work)
    {
        try
        {
            return layers == 0 ? realm.Invoke(work, JsHostValue.Undefined) : Through(layers - 1, realm, work);
        }
        catch (JsHostThrowException raised)
        {
            throw new AdapterException(raised.Thrown);
        }
        catch (AdapterException raised)
        {
            throw new AdapterException(raised.Thrown);
        }
    }

    /// <summary>A layer's own exception type.</summary>
    private sealed class AdapterException(JsHostValue thrown) : System.Exception
    {
        internal JsHostValue Thrown { get; } = thrown;
    }

    /// <summary>Calls a guest's function and lets nothing out of it.</summary>
    private static void Swallow(JsHostRealm realm, JsHostValue work)
    {
        try
        {
            _ = realm.Invoke(work, JsHostValue.Undefined);
        }
        catch (System.Exception)
        {
            // What a careless embedder does.
        }
    }

    /// <summary>A handler that runs the guest's <c>endless</c> for any name, and answers as if it had returned.</summary>
    private sealed class Guarding : IJsHostExotic
    {
        public bool TryGetNamed(JsHostRealm realm, string name, out JsHostValue value)
        {
            Swallow(realm, realm.GetProperty(realm.Global, "endless"));
            value = JsHostValue.String("swallowed");
            return true;
        }

        public bool TrySetNamed(JsHostRealm realm, string name, JsHostValue value) => false;

        public bool TryGetIndex(JsHostRealm realm, uint index, out JsHostValue value)
        {
            value = JsHostValue.Missing;
            return false;
        }

        public uint IndexedLength(JsHostRealm realm) => 0;

        public IReadOnlyList<string> SupportedNames(JsHostRealm realm) => [];
    }
}
