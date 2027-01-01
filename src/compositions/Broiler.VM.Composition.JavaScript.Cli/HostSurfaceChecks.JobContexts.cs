// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript;

namespace Broiler.VM.Composition.JavaScript.Cli;

/// <summary>
/// The context a job runs in, for an embedder whose realm speaks for a page and the frames in it
/// (JSD-0024 section 21).
/// </summary>
/// <remarks>
/// <b>What is at stake is who a callback runs as.</b> <c>page.as(frame, f)</c> is what an embedder
/// does around every call into a frame's code: it says which frame is speaking and puts it back. A
/// job runs after that. Each check asks <c>page.who()</c> from inside a job, and a job that answers
/// <c>page</c> for a callback a frame registered is that frame reading the page's cookies.
/// </remarks>
internal static partial class HostSurfaceChecks
{
    /// <summary>Runs the job context checks, answering the failure count.</summary>
    private static int RunJobContexts()
    {
        var failures = 0;

        // THE ORDER AND THE CONTEXTS ARE NODE'S, where `page.as` is `AsyncLocalStorage.run`, which
        // captures when a callback is registered as the incumbent settings object is captured.
        failures += PageCheck(
            "a job runs in the context its callback was registered in, whoever settled the promise",
            new Dictionary<string, string>
            {
                ["ask"] =
                    """
                    var log = [];
                    function says(tag) { return function () { log.push(tag + '>' + page.who()); }; }
                    var settle, shared = new Promise(function (done) { settle = done; });
                    shared.then(says('then'));
                    page.as('frame', function () {
                        shared.then(says('frame-then'));
                        Promise.resolve().then(says('frame-own'));
                        (async function () { await shared; says('frame-await')(); await null; says('frame-again')(); })();
                        Promise.resolve({ then: function (done) { says('frame-thenable')(); done(); } });
                        var reads = 0;
                        Promise.resolve({ get then() { if (reads++ !== 0) says('frame-getter')(); } }).then();
                        settle();
                    });
                    page.as('other', function () { (class Sub extends Promise { }).resolve().then(says('other-subclass')); });
                    Promise.resolve().then(says('own'));
                    print('before=' + log.length);
                    """,
                ["tell"] = "log.forEach(function (line) { print(line); }); print('after=' + page.who());",
            },
            static session =>
            {
                session.Script("ask");
                session.Drain();
                session.Script("tell");
            },
            [
                "before=0",
                "frame-own>frame",
                "frame-thenable>frame",
                "frame-getter>frame",
                "then>page",
                "frame-then>frame",
                "frame-await>frame",
                "other-subclass>other",
                "own>page",
                "frame-again>frame",
                "after=page",
            ]);

        failures += PageCheck(
            "a drain that runs while a frame speaks runs the page's own jobs as the page",
            new Dictionary<string, string>
            {
                ["ask"] =
                    """
                    Promise.resolve().then(function () { print('page>' + page.who()); });
                    page.as('frame', function () {
                        Promise.resolve().then(function () { print('frame>' + page.who()); });
                        print('ran=' + page.drain());
                        print('still=' + page.who());
                    });
                    """,
            },
            static session => session.Script("ask"),
            ["page>page", "frame>frame", "ran=2", "still=frame"]);

        failures += PageCheck(
            "a job whose context is gone is left out, and the queue goes on",
            new Dictionary<string, string>
            {
                ["ask"] =
                    """
                    page.as('gone', function () {
                        Promise.resolve().then(function () { print('gone'); }).then(function () { print('after gone'); });
                        (async function () { await null; print('gone await'); })();
                    });
                    page.as('frame', function () { Promise.resolve().then(function () { print('frame'); }); });
                    Promise.resolve().then(function () { print('page'); });
                    """,
            },
            static session =>
            {
                session.Script("ask");
                session.Surface.Gone.Add("gone");
                session.Drain();
                session.Record("left=" + session.Surface.LeftOut);
            },
            ["frame", "page", "left=2"]);

        failures += PageCheck(
            "a finalization callback runs in the context its registry was made in",
            new Dictionary<string, string>
            {
                ["ask"] =
                    """
                    var target = {}, other = {}, registries = [];
                    function watch(tag, what) {
                        var registry = new FinalizationRegistry(function (held) { print(tag + ':' + held + '>' + page.who()); });
                        registry.register(what, 'held');
                        registries.push(registry);
                    }
                    page.as('frame', function () { watch('frame', target); });
                    watch('page', other);
                    """,
            },
            static session =>
            {
                session.Script("ask");
                session.Turn(static realm =>
                {
                    MarkCollected(realm, realm.GetProperty(realm.Global, "target"));
                    MarkCollected(realm, realm.GetProperty(realm.Global, "other"));
                });
                session.Drain();
            },
            ["frame:held>frame", "page:held>page"]);

        failures += PageCheck(
            "a job the embedder queued is its own: it is not asked about it",
            new Dictionary<string, string> { ["none"] = "" },
            static session =>
            {
                session.Turn(realm =>
                {
                    session.Surface.Speaking = "frame";
                    realm.EnqueueJob(() => session.Record("job>" + (session.Surface.Speaking ?? "page")));
                    session.Surface.Speaking = null;
                });
                session.Drain();
                session.Record("asked=" + session.Surface.Captured + "," + session.Surface.Offered);
            },
            ["job>page", "asked=0,0"]);

        failures += PageCheck(
            "a job runs once, inside the call that offered it, on the thread it was offered on",
            new Dictionary<string, string>
            {
                ["ask"] = "Promise.resolve().then(function () { print('ran'); });",
            },
            static session =>
            {
                System.Action? kept = null;

                session.Surface.Instead = (_, _, job) =>
                {
                    kept = job;

                    var elsewhere = new Thread(() => session.Record("elsewhere=" + RunRefused(job)));
                    elsewhere.Start();
                    elsewhere.Join();

                    session.Record("first=" + RunRefused(job));
                    session.Record("second=" + RunRefused(job));
                };
                session.Script("ask");
                session.Drain();
                session.Record("outside=" + RunRefused(kept!));
                session.Turn(_ => session.Record("later=" + RunRefused(kept!)));
            },
            [
                "elsewhere=RealmNotCurrent",
                "ran",
                "first=ran",
                "second=InvalidOperationException",
                "outside=RealmNotCurrent",
                "later=InvalidOperationException",
            ]);

        // A PROMISE REACTION THROWS ONLY OUT OF A CAPABILITY OF ITS OWN SPECIES, whose resolving
        // functions are the program's.
        const string Throwing =
            """
            function Loud(executor) { executor(function () { throw new RangeError('loud'); }, function () { throw new RangeError('loud'); }); }
            var p = Promise.resolve(); p.constructor = { [Symbol.species]: Loud };
            p.then(function () { print('ran'); });
            Promise.resolve().then(function () { print('next'); });
            """;

        failures += PageCheck(
            "what a job throws is the drain's to report, and not lost to an embedder that catches everything",
            new Dictionary<string, string> { ["ask"] = Throwing },
            static session =>
            {
                session.Surface.Instead = (_, _, job) =>
                {
                    try
                    {
                        job();
                        session.Record("returned");
                    }
                    catch (System.Exception raised)
                    {
                        session.Record("caught " + raised.GetType().Name);
                    }
                };
                session.Script("ask");
                session.Turn(realm =>
                {
                    session.Record("drain=" + Thrown(() => realm.DrainJobs()));
                    session.Record("drain=" + Thrown(() => realm.DrainJobs()));
                });
            },
            ["ran", "returned", "drain=RangeError: loud", "next", "returned", "drain=returned"]);

        failures += PageCheck(
            "what the embedder raises instead of running a job is the job's fault, and the queue goes on",
            new Dictionary<string, string>
            {
                ["ask"] =
                    """
                    Promise.resolve().then(function () { print('first'); });
                    Promise.resolve().then(function () { print('second'); });
                    """,
            },
            static session =>
            {
                session.Surface.Instead = (realm, _, _) =>
                {
                    session.Surface.Instead = null;
                    throw realm.Error(JsHostErrorKind.RangeError, "no such frame");
                };
                session.Script("ask");
                session.Turn(realm =>
                {
                    session.Record("drain=" + Thrown(() => realm.DrainJobs()));
                    session.Record("drain=" + Thrown(() => realm.DrainJobs()));
                });
            },
            ["drain=RangeError: no such frame", "second", "drain=returned"]);

        // THE QUESTION HAS NO GUEST CODE TO HAND AN ERROR TO: an `await` has left its frame by then, and
        // a function whose promise could never settle is no answer. Host code around it that catches
        // everything changes nothing, whatever it was that was raised: the script does not go on after it.
        foreach (var (raised, refusal) in new (string, System.Func<JsHostRealm, System.Exception>)[]
        {
            ("an error of the realm's", static realm => realm.Error(JsHostErrorKind.TypeError, "nobody is speaking")),
            ("an exception of its own", static _ => new KeyNotFoundException("nobody is speaking")),
        })
        {
            foreach (var asked in new[] { "Promise.resolve().then(function () { });", "await null;" })
            {
                failures += PageCheck(
                    "an embedder that raises " + raised + " when it is asked has ended the operation: " + asked,
                    new Dictionary<string, string>
                    {
                        ["ask"] =
                            "print('before'); page.guarded(async function () { try { " + asked + " } catch (e) { print('caught'); } print('went on'); }); print('returned');",
                        ["again"] =
                            "var ask = async function () { " + asked + " };",
                    },
                    session =>
                    {
                        session.Surface.Refusal = refusal;
                        session.Record("ask=" + session.Ends("ask"));
                        session.Surface.Refusal = null;
                        session.Script("again");
                        session.Surface.Refusal = refusal;
                        session.Surface.Pending = static realm =>
                        {
                            try
                            {
                                _ = realm.Invoke(realm.GetProperty(realm.Global, "ask"), JsHostValue.Undefined);
                            }
                            catch (System.Exception)
                            {
                                // As host code that lets nothing through has it.
                            }
                        };
                        session.Record("a turn=" + session.Ends(JavaScriptProfile.TurnEntryPoint));
                    },
                    ["before", "ask=ProfileFault/ProfileContractViolation", "a turn=ProfileFault/ProfileContractViolation"]);
            }
        }

        failures += PageCheck(
            "a job that spends the allowance ends the operation, though the embedder catches everything",
            new Dictionary<string, string>
            {
                ["ask"] =
                    """
                    Promise.resolve().then(function () { while (true) { } });
                    Promise.resolve().then(function () { print('next'); });
                    """,
            },
            static session =>
            {
                session.Surface.Instead = (_, _, job) =>
                {
                    try
                    {
                        job();
                        session.Record("returned");
                    }
                    catch (System.Exception raised)
                    {
                        session.Record("caught " + raised.GetType().Name);
                    }
                };
                session.Script("ask");
                session.Record("drain=" + session.Ends(JavaScriptProfile.DrainEntryPoint));
            },
            ["caught JsHostTerminatedException", "drain=ResourceExhaustion/AllowanceExhausted"],
            new Dictionary<VmBudgetDimension, ulong> { [VmBudgetDimension.Fuel] = 200_000 });

        // THE THROWN VALUE MAY BE THE FRAME'S OWN OBJECT, with functions to say what it is, which leave a
        // callback behind. It is read once, where it is thrown, and by none of those who tell the host of it.
        const string Loud =
            """
            function reads(what, answer) {
                print(what + '>' + page.who());
                Promise.resolve().then(function () { print('left behind by ' + what + '>' + page.who()); });
                return answer;
            }
            var loud = {
                get message() { return reads('message', 'm'); },
                toString: function () { return reads('text', 't'); },
                get constructor() { return reads('constructor', { name: 'Loud' }); }
            };
            function throws() { throw loud; }
            function Throwing(executor) { executor(throws, throws); }
            """;

        foreach (var (source, script) in new[]
        {
            ("a job of the frame's",
                "page.as('frame', function () { var p = Promise.resolve(); p.constructor = { [Symbol.species]: Throwing }; p.then(function () { }); });"),
            ("a job the embedder queued", "page.as('frame', function () { page.queue(throws); });"),
            ("a job of the page's that called the frame's function",
                "var p = Promise.resolve(); p.constructor = { [Symbol.species]: function (executor) { executor(calls, calls); } }; p.then(function () { }); function calls() { page.as('frame', throws); }"),
            ("a job of the page's, out of host code that raised it again",
                "var p = Promise.resolve(); p.constructor = { [Symbol.species]: function (executor) { executor(calls, calls); } }; p.then(function () { }); function calls() { page.relay(throws); }"),
            ("what the embedder raised instead of running the job", "page.as('frame', function () { Promise.resolve().then(function () { }); });"),
        })
        {
            foreach (var (drain, name) in new (System.Func<PageSession, string>, string)[]
            {
                (static session => { _ = session.Ends(JavaScriptProfile.DrainEntryPoint); return session.Uncaught; }, "the drain entry point"),
                (static session => { _ = session.Steps(20); return session.Paused; }, "the step entry point"),
                (static session =>
                {
                    var told = string.Empty;
                    session.Turn(realm => told = Thrown(() => realm.DrainJobs()));
                    return told;
                }, "the realm's own drain"),
                (static session => { _ = session.Ends("drain"); return session.Uncaught; }, "a drain inside the page's script"),
                (static session => { _ = session.Ends("relay"); return session.Uncaught; }, "a drain host code relayed to the page's script"),
            })
            {
                var raises = source.StartsWith("what", System.StringComparison.Ordinal);

                failures += PageCheck(
                    "what is told of a throw is not read as the page: " + source + ", " + name,
                    new Dictionary<string, string> { ["loud"] = Loud, ["ask"] = script, ["drain"] = "page.drain();", ["relay"] = "page.relay(page.drain);" },
                    session =>
                    {
                        session.Script("loud");
                        session.Script("ask");

                        if (raises)
                        {
                            session.Surface.Instead = static (realm, _, _) => throw realm.Throw(realm.GetProperty(realm.Global, "loud"));
                        }

                        var told = drain(session);
                        session.Surface.Instead = null;
                        session.Drain();

                        var read = session.Surface.Lines.FindAll(static line => line.Contains('>'));
                        var astray = read.FindAll(static line => !line.EndsWith(">frame", System.StringComparison.Ordinal));
                        session.Forget(0);
                        session.Record("read=" + (read.Count != 0) + ", astray=" + string.Join(",", astray) + ", told=" + (told.Length != 0));
                    },
                    ["read=" + !raises + ", astray=, told=True"]);
            }
        }

        // IT IS THE VALUE THAT IS TOLD OF, and not the exception that carried it: one an embedder raised
        // has a line of its own that says nothing of the value.
        foreach (var (raises, told) in new[]
        {
            ("page.raise({ name: 'NotFoundError', message: 'no such node', constructor: function DOMException() { } })",
                "DOMException/NotFoundError: no such node"),
            ("page.raise('a string')", "/a string"),
            ("throw new TypeError('its own')", "TypeError/TypeError: its own"),
            ("page.raise({ toString: function () { throw 1; }, message: 'said', constructor: null })", "/Error: said"),
            ("page.raise(Symbol('named'))", "/Symbol(named)"),
        })
        {
            failures += PageCheck(
                "what a host is told of a job's throw: " + raises,
                new Dictionary<string, string>
                {
                    ["ask"] =
                        "var p = Promise.resolve(); p.constructor = { [Symbol.species]: function (executor) { executor(throws, throws); } };" +
                        " p.then(function () { }); function throws() { " + raises + "; }",
                },
                static session =>
                {
                    session.Script("ask");
                    _ = session.Ends(JavaScriptProfile.DrainEntryPoint);
                    session.Record(session.Uncaught);
                },
                [told]);
        }

        failures += PageCheck(
            "telling of what a job threw runs nothing, and so nothing that would not end",
            new Dictionary<string, string>
            {
                ["ask"] =
                    """
                    var p = Promise.resolve();
                    p.constructor = { [Symbol.species]: function (executor) { executor(throws, throws); } };
                    p.then(function () { });
                    function throws() { throw { get constructor() { while (true) { } } }; }
                    """,
            },
            static session =>
            {
                session.Script("ask");
                session.Record("drain=" + session.Ends(JavaScriptProfile.DrainEntryPoint) + " " + session.Uncaught);
            },
            ["drain=ProfileFault/ProfileFaultUnspecified /[object Object]"],
            new Dictionary<VmBudgetDimension, ulong> { [VmBudgetDimension.Fuel] = 200_000 });

        failures += PageCheck(
            "a callback registered where nobody could be asked whose it is is not called",
            new Dictionary<string, string>
            {
                // A COMPLETION VALUE IS READ AFTER THE STEP HAS CLOSED, and its `toString` registers a callback there.
                ["answers"] =
                    """
                    var reads = 0;
                    ({ toString: function () { reads++; Promise.resolve().then(function () { print('called>' + page.who()); }); return 'text'; } });
                    """,
                ["tell"] = "print('reads=' + reads);",
            },
            static session =>
            {
                session.Surface.Speaking = "frame";
                session.Script("answers");
                session.Surface.Speaking = null;
                session.Drain();
                session.Script("tell");
            },
            ["reads=1"]);

        failures += PageCheck(
            "an entry's own uncaught throw is told as it read where it was thrown, or as it lies there to see",
            new Dictionary<string, string>
            {
                ["throws"] =
                    "var reads = 0; function Own() { } throw Object.assign(new Own, { toString: function () { reads++; return 'text ' + reads; } });",
                ["raises"] = "page.raise({ toString: function () { reads++; return 'raised ' + reads; } });",
                ["raises a node's"] =
                    "function DOMException() { } page.raise(Object.assign(new DOMException, { name: 'NotFoundError', message: 'no such node' }));",
                ["raises a getter's"] =
                    "page.raise(Object.defineProperty(new RangeError('seen'), 'name', { get: function () { reads++; return 'read'; } }));",
                ["tell"] = "print('reads=' + reads);",
            },
            static session =>
            {
                foreach (var entry in new[] { "throws", "raises", "raises a node's", "raises a getter's" })
                {
                    _ = session.Ends(entry);
                    session.Record(session.Uncaught);
                }

                session.Script("tell");
            },
            [
                "Own/text 1",
                "Object/an exception the host raised",
                "DOMException/NotFoundError: no such node",
                "RangeError/Error: seen",
                "reads=1",
            ]);

        // AS HTML AND THE LANGUAGE HAVE IT TOGETHER: a cleanup whose document may not run script is
        // dropped, and the next target collected asks for one again.
        failures += PageCheck(
            "a cleanup the embedder left out is offered again when another target is collected, and not before",
            new Dictionary<string, string>
            {
                ["ask"] =
                    """
                    var first = {}, second = {}, registry;
                    page.as('away', function () {
                        registry = new FinalizationRegistry(function (held) { print(held + '>' + page.who()); });
                        registry.register(first, 'first');
                        registry.register(second, 'second');
                    });
                    """,
            },
            static session =>
            {
                session.Script("ask");
                session.Turn(static realm => MarkCollected(realm, realm.GetProperty(realm.Global, "first")));
                session.Surface.Gone.Add("away");
                session.Drain();
                session.Drain();
                session.Record("left=" + session.Surface.LeftOut);
                session.Surface.Gone.Clear();
                session.Turn(static realm => MarkCollected(realm, realm.GetProperty(realm.Global, "second")));
                session.Drain();
            },
            ["left=1", "first>away", "second>away"]);

        failures += PageCheck(
            "a host that steps until nothing is left comes to an end, whatever the embedder leaves out",
            new Dictionary<string, string>
            {
                ["ask"] =
                    """
                    var target = {}, one, other;
                    page.as('away', function () {
                        one = new FinalizationRegistry(function () { });
                        one.register(target, 1);
                        other = new FinalizationRegistry(function () { });
                        other.register(target, 2);
                    });
                    """,
            },
            static session =>
            {
                session.Script("ask");
                session.Turn(static realm => MarkCollected(realm, realm.GetProperty(realm.Global, "target")));
                session.Surface.Gone.Add("away");
                session.Record(session.Steps(20) + ", left=" + session.Surface.LeftOut);
            },
            ["Normal after 2, left=2"]);

        failures += SpeakingModuleCheck(
            "a module an embedder loads later runs in the context that imported it",
            new Dictionary<string, string>
            {
                ["mem:/x"] = "print('body>' + page.who()); await null; print('after>' + page.who());",
            },
            new Dictionary<string, string>
            {
                ["ask"] = "page.as('frame', function () { import('./x').then(function () { print('then>' + page.who()); }); });",
            },
            static session =>
            {
                session.Lane.Defer = true;
                session.Script("ask");
                session.Turn(realm => realm.CompleteModuleRequest(session.Lane.Offered[0]));
                session.Drain();
            },
            ["body>frame", "after>frame", "then>frame"]);

        failures += SpeakingModuleCheck(
            "a module that waited for another's runs in its own context, and not in the other's",
            new Dictionary<string, string>
            {
                ["mem:/slow"] = "await new Promise(function (done) { globalThis.release = done; });",
                ["mem:/needs"] = "import './slow'; print('needs>' + page.who());",
                ["mem:/awaits"] = "import './slow'; print('awaits>' + page.who()); await null; print('again>' + page.who());",
                ["mem:/gone"] = "import './slow'; print('gone>' + page.who());",
                ["mem:/own"] = "import './slow'; print('own>' + page.who());",
            },
            new Dictionary<string, string>
            {
                ["page"] = "import('./slow');",
                ["frames"] =
                    """
                    page.as('frame', function () { import('./needs').then(function () { print('then>' + page.who()); }); });
                    page.as('other', function () { import('./awaits'); });
                    page.as('gone', function () { import('./gone').then(function () { print('then gone'); }); });
                    import('./own');
                    """,
                ["release"] = "release();",
            },
            static session =>
            {
                session.Script("page");
                session.Drain();
                session.Script("frames");
                session.Drain();
                ((SpeakingModuleLane)session.Lane).Gone.Add("gone");
                session.Script("release");
                session.Drain();
            },
            ["needs>frame", "awaits>other", "own>page", "again>other", "then>frame"]);

        failures += SpeakingModuleCheck(
            "what waits for a module the embedder left out goes on waiting, whatever else it waited for",
            new Dictionary<string, string>
            {
                ["mem:/slow"] = "await new Promise(function (done) { globalThis.release = done; });",
                ["mem:/later"] = "await new Promise(function (done) { globalThis.releaseLater = done; });",
                ["mem:/gone"] = "import './slow'; print('gone');",
                ["mem:/over"] = "import './gone'; print('over');",
                ["mem:/top"] = "import './over'; print('top');",
                ["mem:/both"] = "import './gone'; import './later'; print('both');",
                ["mem:/apart"] = "import './slow'; import './later'; print('apart');",
            },
            new Dictionary<string, string>
            {
                ["waited"] = "import('./slow'); import('./later');",
                ["frame"] = "page.as('gone', function () { import('./gone'); });",
                ["page"] = "import('./top'); import('./both'); import('./apart');",
                ["release"] = "release();",
                ["later"] = "releaseLater();",
            },
            static session =>
            {
                foreach (var script in new[] { "waited", "frame", "page" })
                {
                    session.Script(script);
                    session.Drain();
                }

                ((SpeakingModuleLane)session.Lane).Gone.Add("gone");
                session.Script("release");
                session.Drain();
                session.Script("later");
                session.Drain();
            },
            ["apart"]);

        failures += PageCheck(
            "a cleanup the embedder raised an error over is offered again as one left out is",
            new Dictionary<string, string>
            {
                ["ask"] =
                    """
                    var first = {}, second = {}, registry = new FinalizationRegistry(function (held) { print(held); });
                    registry.register(first, 'first');
                    registry.register(second, 'second');
                    """,
            },
            static session =>
            {
                session.Script("ask");
                session.Turn(static realm => MarkCollected(realm, realm.GetProperty(realm.Global, "first")));
                session.Surface.Instead = static (realm, _, _) => throw realm.Error(JsHostErrorKind.RangeError, "no such frame");
                session.Record("drain=" + session.Ends(JavaScriptProfile.DrainEntryPoint) + " " + session.Uncaught);
                session.Surface.Instead = null;
                session.Turn(static realm => MarkCollected(realm, realm.GetProperty(realm.Global, "second")));
                session.Drain();
            },
            ["drain=ProfileFault/ProfileFaultUnspecified RangeError/RangeError: no such frame", "first", "second"]);

        failures += SpeakingModuleCheck(
            "a module body the embedder raised an error over has failed with it",
            new Dictionary<string, string>
            {
                ["mem:/slow"] = "await new Promise(function (done) { globalThis.release = done; });",
                ["mem:/later"] = "await new Promise(function (done) { globalThis.releaseLater = done; });",
                ["mem:/gone"] = "import './slow'; print('gone');",
                ["mem:/own"] = "import './slow'; print('own');",
                ["mem:/both"] = "import './gone'; import './later'; print('both');",
            },
            new Dictionary<string, string>
            {
                ["waited"] = "import('./slow'); import('./later');",
                ["frame"] = "page.as('gone', function () { import('./gone').catch(function (e) { print('gone: ' + e.message); }); });",
                ["page"] = "import('./own'); import('./both').catch(function (e) { print('both: ' + e.message); });",
                ["release"] = "release();",
                ["later"] = "releaseLater();",
            },
            static session =>
            {
                foreach (var script in new[] { "waited", "frame", "page" })
                {
                    session.Script(script);
                    session.Drain();
                }

                // The drain has a throw to tell of besides: the job of the frame's own `catch`.
                ((SpeakingModuleLane)session.Lane).Raises = "gone";
                session.Script("release");
                session.Record(session.DrainEnds());
                ((SpeakingModuleLane)session.Lane).Raises = null;
                session.Script("later");
                session.Drain();
            },
            ["own", "both: no such frame", "invoking '#drain-jobs' answered ProfileFault/ProfileFaultUnspecified"]);

        // WITH NOBODY TO ASK. `await` of a promise whose `constructor` throws throws at once, and out of the
        // module's body rather than into it, which is why the failure is told a job before Node tells it.
        failures += ModuleCheck(
            "a module that throws as it is started fails by itself, and what was released with it runs",
            new Dictionary<string, string>
            {
                ["mem:/slow"] = "await new Promise(function (done) { globalThis.release = done; });",
                ["mem:/bad"] =
                    "import './slow'; var p = Promise.resolve(); Object.defineProperty(p, 'constructor', { get: function () { throw new Error('at once'); } }); await p;",
                ["mem:/good"] = "import './slow'; print('good');",
            },
            new Dictionary<string, string>
            {
                ["waited"] = "import('./slow');",
                ["page"] =
                    "import('./bad').catch(function (e) { print('bad: ' + e.message); }); import('./good').then(function () { print('then'); });",
                ["release"] = "release();",
            },
            static session =>
            {
                foreach (var script in new[] { "waited", "page", "release" })
                {
                    session.Script(script);
                    session.Drain();
                }
            },
            ["good", "bad: at once", "then"]);

        failures += PageCheck(
            "each question is a charged crossing",
            new Dictionary<string, string>
            {
                ["ask"] = "for (var i = 0; i < 40; i++) Promise.resolve().then(function () { });",
            },
            static session =>
            {
                session.Script("ask");
                session.Record("asked=" + session.Surface.Captured);
                session.Record("drain=" + session.Ends(JavaScriptProfile.DrainEntryPoint));
                session.Record("offered=" + session.Surface.Offered);
            },
            ["asked=40", "drain=ResourceExhaustion/AllowanceExhausted", "offered=10"],
            new Dictionary<VmBudgetDimension, ulong> { [VmBudgetDimension.HostCalls] = 50 + InstallCrossings });

        return failures;
    }

    /// <summary>A module check whose embedder speaks for a page and its frames.</summary>
    private static int SpeakingModuleCheck(
        string title,
        Dictionary<string, string> modules,
        Dictionary<string, string> scripts,
        System.Action<ModuleSession> body,
        string[] expected) =>
        ModuleCheck(title, modules, scripts, body, expected, new SpeakingModuleLane([]));

    /// <summary>The module lane's embedder, with a frame speaking or nobody, as <see cref="PageSurface"/> has it.</summary>
    private sealed class SpeakingModuleLane(List<string> lines) : ModuleLane(lines), IJsHostJobContexts
    {
        private string? speaking;

        /// <summary>The frames that have been navigated away from.</summary>
        internal HashSet<string> Gone { get; } = new(System.StringComparer.Ordinal);

        /// <summary>The frame whose jobs this embedder raises an error over, where a check says so.</summary>
        internal string? Raises { get; set; }

        public object? CaptureJobContext(JsHostRealm realm) => speaking;

        public void RunInJobContext(JsHostRealm realm, object? context, System.Action job)
        {
            if (context is string asked && asked == Raises)
            {
                throw realm.Error(JsHostErrorKind.RangeError, "no such frame");
            }

            if (context is not string frame || !Gone.Contains(frame))
            {
                As((string?)context, job);
            }
        }

        public override void OnRealmCreated(JsHostRealm realm)
        {
            var page = realm.NewObject();
            DefineSpeaking(realm, page, () => speaking, As);
            realm.DefineValue(realm.Global, "page", page);
        }

        private void As(string? frame, System.Action work)
        {
            var outer = speaking;
            speaking = frame;

            try
            {
                work();
            }
            finally
            {
                speaking = outer;
            }
        }
    }

    /// <summary>Runs a kept job, answering what refused it, or that it ran.</summary>
    private static string RunRefused(System.Action job)
    {
        try
        {
            job();
            return "ran";
        }
        catch (JsHostSurfaceException refusal)
        {
            return refusal.Refusal.ToString();
        }
        catch (System.InvalidOperationException raised)
        {
            return raised.GetType().Name;
        }
    }

    /// <summary>Drains, answering the message of what a job threw, or that nothing did.</summary>
    private static string Thrown(System.Func<int> drain)
    {
        try
        {
            _ = drain();
            return "returned";
        }
        catch (JsHostThrowException thrown)
        {
            return thrown.Message;
        }
    }

    /// <summary><c>JsHostRealm.MarkFinalizationTargetCollected</c>, which is internal to the profile.</summary>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "MarkFinalizationTargetCollected")]
    private static extern void MarkCollected(JsHostRealm realm, JsHostValue target);
}
