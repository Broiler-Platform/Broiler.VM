// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript;
using Broiler.VM.Profile.JavaScript.Compiler;
using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Composition.JavaScript.Cli;

/// <summary>
/// What an embedder shaped like a page asks of a realm: objects a script assigns to again and
/// again, jobs that run as whoever registered them, and a life longer than one task's allowance.
/// </summary>
/// <remarks>
/// <b>Every check here runs in each form this process has</b>: the profile's own container,
/// universal bytecode, and that container's machine code. The rest of this lane runs the first
/// alone, and a form that treated a host object's property differently would pass it. A form this
/// machine cannot run says so by name and is not counted as a check that passed.
/// </remarks>
internal static partial class HostSurfaceChecks
{
    /// <summary>Runs the page checks, answering the failure count.</summary>
    private static int RunPage()
    {
        var failures = 0;

        failures += PageCheck(
            "every assignment to a name the handler answers reaches the handler",
            new Dictionary<string, string>
            {
                ["check"] =
                    """
                    var s = page.style;
                    print('unset=[' + s.left + ']');
                    s.left = '1px'; print('first=' + s.left);
                    s.left = '2px'; print('second=' + s.left);
                    (function () { 'use strict'; s.left = '3px'; })(); print('strict=' + s.left);
                    print('reflect=' + Reflect.set(s, 'left', '4px') + ',' + s.left);
                    var p = new Proxy(s, {}); p.left = '5px'; print('proxy=' + s.left);
                    for (var i = 6; i < 9; i++) { s['le' + 'ft'] = i + 'px'; } print('loop=' + s.left);
                    var d = Object.getOwnPropertyDescriptor(s, 'left');
                    print('descriptor=' + [d.value, d.writable, d.enumerable, d.configurable].join(','));
                    print('writes=' + page.writes());
                    """,
            },
            static session => session.Script("check"),
            [
                "unset=[]",
                "first=1px",
                "second=2px",
                "strict=3px",
                "reflect=true,4px",
                "proxy=5px",
                "loop=8px",
                "descriptor=8px,true,true,true",
                "writes=left:1px,left:2px,left:3px,left:4px,left:5px,left:6px,left:7px,left:8px",
            ]);

        failures += PageCheck(
            "an assignment the handler declines is an ordinary one: the property it makes shadows the name",
            new Dictionary<string, string>
            {
                ["check"] =
                    """
                    var c = page.names;
                    print('answered=' + c.banner);
                    c.banner = 'mine'; print('shadow=' + c.banner);
                    c.banner = 'again'; print('own=' + c.banner);
                    print('deleted=' + (delete c.banner) + ',' + c.banner);
                    var heir = Object.create(c);
                    heir.banner = 'the heir';
                    print('heir=' + heir.banner + ',' + Object.keys(heir).join(',') + ',' + c.banner);
                    """,
            },
            static session => session.Script("check"),
            [
                "answered=element:banner",
                "shadow=mine",
                "own=again",
                "deleted=true,element:banner",
                "heir=the heir,banner,element:banner",
            ]);

        failures += PageCheck(
            "an element the handler answers stays read-only",
            new Dictionary<string, string>
            {
                ["check"] =
                    """
                    var c = page.names;
                    c[0] = 'mine'; print('sloppy=' + c[0]);
                    try { (function () { 'use strict'; c[0] = 'mine'; })(); print('no-throw'); }
                    catch (e) { print('strict=' + (e instanceof TypeError) + ',' + c[0]); }
                    print('reflect=' + Reflect.set(c, 0, 'mine') + ',' + c[0]);
                    """,
            },
            static session => session.Script("check"),
            [
                "sloppy=element 0",
                "strict=true,element 0",
                "reflect=false,element 0",
            ]);

        // A PAGE RUNS IN ITS READER'S TIME ZONE (JSD-0094), which the embedder states with everything else it
        // decides about the realms, whichever container their programs are in. Zones with a history are the slice
        // compiler's (intl/z1/...); this command line carries no data, and the second zone here is its own.
        const string InAZone =
            """
            var early = new Date(2027, 0, 1, 2);
            print(early.toISOString() + ' ' + early.getTimezoneOffset());
            print(String(early));
            print(early.toLocaleString() + ', ' + early.toLocaleDateString() + ', ' + early.toLocaleTimeString());
            print(new Date('2027-01-01T02:00').getTime() === early.getTime() ? 'parsed the same' : 'parsed otherwise');
            early.setUTCHours(0); print([early.getDate(), early.getHours(), early.getMinutes()].join(' '));
            """;

        failures += PageCheck(
            "local time is in the zone the embedder states, by its offset",
            new Dictionary<string, string> { ["check"] = InAZone },
            static session => session.Script("check"),
            [
                "2026-12-31T20:30:00.000Z -330",
                "Fri Jan 01 2027 02:00:00 GMT+0530 (GMT+05:30)",
                "Fri Jan 01 2027 02:00:00 GMT+0530 (GMT+05:30), Fri Jan 01 2027, 02:00:00 GMT+0530 (GMT+05:30)",
                "parsed the same",
                "31 6 0",
            ],
            compose: static surface => new JsComposition { HostSurface = surface, TimeZone = "+05:30" });

        failures += PageCheck(
            "local time is in the zone the embedder states, by its name in the data it hands over",
            new Dictionary<string, string> { ["check"] = InAZone },
            static session => session.Script("check"),
            [
                "2026-12-31T20:15:00.000Z -345",
                "Fri Jan 01 2027 02:00:00 GMT+0545 (GMT+05:45)",
                "Fri Jan 01 2027 02:00:00 GMT+0545 (GMT+05:45), Fri Jan 01 2027, 02:00:00 GMT+0545 (GMT+05:45)",
                "parsed the same",
                "31 6 0",
            ],
            compose: static surface => new JsComposition { HostSurface = surface, Surfaces = [], IntlData = new OneZone(), TimeZone = "nowhere/land" });

        failures += RunJobContexts();
        failures += RunGuestThread();
        failures += RunUnwinding();

        // A PAGE IS INVOKED FOR AS LONG AS SOMEBODY LOOKS AT IT, so what bounds a task must not add up
        // over its tasks (ADR 0007, `Replenishing`). Each task spends most of one allowance, and a
        // result that named the runtime would tell the embedder that nothing here can run again.
        foreach (var spent in new[] { VmBudgetDimension.Fuel, VmBudgetDimension.HostCalls })
        {
            foreach (var mode in new[] { VmAllowanceMode.Replenishing, VmAllowanceMode.Pooled })
            {
                failures += PageCheck(
                    mode is VmAllowanceMode.Replenishing
                        ? $"{spent} that replenishes bounds a task and not the tasks of a realm"
                        : $"{spent} that is pooled ends a realm when its tasks have spent it together",
                    new Dictionary<string, string>
                    {
                        ["task"] = "for (var i = 0; i < 2000; i++) { page.drain(); }",
                        ["endless"] = "while (true) { page.drain(); }",
                    },
                    session =>
                    {
                        var tasks = 0;

                        while (tasks < 12 && session.Ends("task") == "Normal/NormalCompleted")
                        {
                            tasks++;
                        }

                        session.Record("tasks=" + tasks);

                        if (tasks == 12)
                        {
                            _ = session.Ends("endless");
                        }

                        session.Record("spent=" + session.Exhausted);
                    },
                    mode is VmAllowanceMode.Replenishing
                        ? ["tasks=12", $"spent={spent} at Invocation"]
                        : ["tasks=1", $"spent={spent} at Runtime"],
                    new Dictionary<VmBudgetDimension, ulong>
                    {
                        [VmBudgetDimension.Fuel] = spent is VmBudgetDimension.Fuel ? 100_000UL : 10_000_000UL,
                        [VmBudgetDimension.HostCalls] = spent is VmBudgetDimension.HostCalls ? 3_000UL : 1_000_000UL,
                    },
                    mode);
            }
        }

        return failures;
    }

    /// <summary>The forms a check runs in: a name to report it by, and the form, or nothing for the profile's own container.</summary>
    private static IEnumerable<(string Name, UniversalForm? Form)> PageForms()
    {
        yield return ("own container", null);
        yield return ("universal bytecode", UniversalForm.Bytecode);

        if (UniversalForm.Host is { } host && UniversalForm.Native(host, out _) is { } native)
        {
            yield return (host, native);
        }
    }

    /// <summary>Runs one check in every form, each in a realm of its own, and compares what it recorded.</summary>
    private static int PageCheck(
        string title,
        Dictionary<string, string> scripts,
        System.Action<PageSession> body,
        string[] expected,
        IReadOnlyDictionary<VmBudgetDimension, ulong>? ceilings = null,
        VmAllowanceMode mode = VmAllowanceMode.Pooled,
        System.Func<IJsHostSurface, JsComposition>? compose = null)
    {
        var failures = 0;

        foreach (var (name, form) in PageForms())
        {
            failures += PageCheck(title + " (" + name + ")", scripts, body, expected, ceilings, mode, form, compose: compose);
        }

        return failures;
    }

    private static int PageCheck(
        string title,
        Dictionary<string, string> scripts,
        System.Action<PageSession> body,
        string[] expected,
        IReadOnlyDictionary<VmBudgetDimension, ulong>? ceilings,
        VmAllowanceMode mode,
        UniversalForm? form,
        bool quiet = false,
        System.Func<IJsHostSurface, JsComposition>? compose = null)
    {
        var lines = new List<string>();
        var surface = new PageSurface(lines);
        var units = new List<JsScriptUnit>();

        foreach (var (name, text) in scripts)
        {
            units.Add(new JsScriptUnit(name, text, SliceParseOptions.Script, false, Caller));
        }

        var compiled = JsCompiler.Compile(units, [], new JsCompileRequest());

        if (!compiled.Succeeded || compiled.Artifact is not { } bytes)
        {
            return Report(title, "the source was refused: " + Render(compiled));
        }

        if (form is not null && !form.TryWrap(bytes, out bytes, out var refusal))
        {
            return Report(title, "the artifact does not go into this form: " + refusal);
        }

        var composition = compose?.Invoke(surface) ?? new JsComposition { HostSurface = surface, SweepsFinalization = true };
        var catalog = VmCatalog.CreateBuilder()
            .Add(form is null
                ? JavaScriptProfile.DescriptorComposing(composition)
                : form.Descriptor(counts: null, composition))
            .Build();

        var created = VmRuntime.Create(catalog, Options(lines, permitted: true, ceilings, mode));

        if (!created.TryGetRuntime(out var runtime))
        {
            return Report(title, $"the runtime refused creation: {created.Outcome}/{created.Reason}");
        }

        using (runtime)
        {
            var descriptor = form is null
                ? new VmArtifactDescriptor(
                    JavaScriptProfile.Id,
                    Broiler.VM.Profile.JavaScript.Format.JsFormat.FormatVersion,
                    JavaScriptProfile.WideManifest,
                    default,
                    VmCallerIdentity.FromCanonicalIdentity(Caller))
                : UniversalForm.Artifact(Caller);

            var verified = runtime.Verify(in descriptor, bytes, CancellationToken.None);

            if (!verified.TryGetArtifact(out var artifact))
            {
                return Report(title, $"verification refused: {verified.Outcome}/{verified.Reason}");
            }

            using (artifact)
            {
                var instantiated = runtime.Instantiate(artifact, CancellationToken.None);

                if (!instantiated.TryGetInstance(out var instance))
                {
                    // MEMORY THIS PROCESS MAY NOT MAKE EXECUTABLE IS A MACHINE'S ANSWER AND NOT THE
                    // SEAM'S, so the form is named as one that did not run.
                    if (form is { Name.Length: > 0 } && instantiated.Reason is VmReason.UnsatisfiedHostAssumption)
                    {
                        System.Console.WriteLine("skip " + title + ": " + UniversalForm.Unrunnable(form.Name));
                        return 0;
                    }

                    return Report(title, $"instantiation refused: {instantiated.Outcome}/{instantiated.Reason}");
                }

                using (instance)
                {
                    var session = new PageSession(surface, runtime, instance, lines);

                    try
                    {
                        body(session);
                    }
                    catch (System.Exception raised)
                    {
                        return Report(title, "the host side threw " + raised.GetType().Name + ": " + raised.Message);
                    }

                    if (session.Failure is { } failure)
                    {
                        return Report(title, failure + " | so far: " + string.Join(" | ", lines));
                    }
                }
            }
        }

        return quiet ? 0 : Compare(title, lines, expected);
    }

    /// <summary>
    /// Data that holds one time zone and nothing else: <c>Nowhere/Land</c>, five and three quarter hours east of UTC
    /// since ever. Nobody is obliged to carry CLDR to say where its reader is.
    /// </summary>
    private sealed class OneZone : IJsIntlData
    {
        /// <summary>
        /// One zone, its first offset of 20,700 seconds as a signed LEB128 number, no further offsets, no transitions
        /// and no recurring rules: the zone table's layout, which the shared time library's decoder states.
        /// </summary>
        private static System.ReadOnlySpan<byte> Zones => [1, 0xB8, 0xC3, 0x02, 0, 0, 0];

        public string CldrVersion => "none";

        public System.ReadOnlySpan<byte> Table(JsIntlTable table) => table switch
        {
            JsIntlTable.TimeZones => Zones,
            JsIntlTable.TimeZoneIds => "Nowhere/Land|0|\n"u8,
            _ => default,
        };
    }

    /// <summary>One check's sequence of scripts, turns and drains, stopping at the first failure.</summary>
    private sealed class PageSession(PageSurface surface, VmRuntime runtime, VmInstance instance, List<string> lines)
    {
        internal PageSurface Surface { get; } = surface;

        internal string? Failure { get; private set; }

        internal void Record(string line) => lines.Add(line);

        /// <summary>How many lines were recorded, and what was recorded after so many forgotten.</summary>
        internal int Recorded => lines.Count;

        internal void Forget(int from) => lines.RemoveRange(from, lines.Count - from);

        internal void Script(string name) => Failure ??= Run(instance, name);

        internal void Drain() => Failure ??= Run(instance, JavaScriptProfile.DrainEntryPoint);

        /// <summary>Invokes an entry point that is expected to end some other way, answering how it did.</summary>
        internal string Ends(string entryPoint, VmLimitOverrides limits = default)
        {
            var result = instance.Invoke(
                new VmInvocationRequest(new VmUtf8Text(System.Text.Encoding.UTF8.GetBytes(entryPoint))),
                limits,
                CancellationToken.None);

            Exhausted = result.Diagnostics.ExhaustedDimension + " at " + result.Diagnostics.ExhaustedScope;
            Uncaught = JavaScriptProfile.TryGetUncaught(in result, out var uncaught)
                ? uncaught.ErrorName + "/" + uncaught.Message
                : string.Empty;

            return result.Outcome + "/" + result.Reason;
        }

        /// <summary>What the host was told of the throw the entry point invoked last ended with.</summary>
        internal string Uncaught { get; private set; } = string.Empty;

        /// <summary>What it was told of the throws of the turns <see cref="Steps"/> took.</summary>
        internal string Paused { get; private set; } = string.Empty;

        /// <summary>Runs the queue a job to a turn until nothing is left, and answers how many turns that took.</summary>
        internal string Steps(int most)
        {
            var first = instance.Invoke(
                new VmInvocationRequest(new VmUtf8Text(
                    System.Text.Encoding.UTF8.GetBytes(JavaScriptProfile.StepEntryPoint))),
                CancellationToken.None);

            Paused = first.TryGetPayload(out JsPause pause) ? pause.Thrown
                : first.TryGetPayload(out JsCompletion completion) ? completion.Value : string.Empty;

            if (!first.TryGetSuspension(out var suspension))
            {
                return first.Outcome + " after 1";
            }

            for (var turns = 2; turns <= most; turns++)
            {
                var next = runtime.Resume(suspension);
                Paused += next.TryGetPayload(out pause) ? pause.Thrown : next.TryGetPayload(out completion) ? completion.Value : string.Empty;

                if (!next.TryGetSuspension(out suspension))
                {
                    return next.Outcome + " after " + turns;
                }
            }

            return "not finished after " + most;
        }

        /// <summary>What the entry point invoked last ran out of, and at which scope.</summary>
        internal string Exhausted { get; private set; } = string.Empty;

        internal void Turn(System.Action<JsHostRealm> work)
        {
            if (Failure is null)
            {
                Surface.Pending = work;
                Failure = Run(instance, JavaScriptProfile.TurnEntryPoint);
            }
        }
    }

    /// <summary>How many crossings <see cref="PageSurface"/> makes to install itself.</summary>
    private const ulong InstallCrossings = 23;

    /// <summary>
    /// An embedder whose objects a script assigns to - a style declaration and a named collection -
    /// and whose realm speaks for a page and the frames in it.
    /// </summary>
    private sealed class PageSurface(List<string> lines) : IJsHostSurface, IJsHostJobContexts
    {
        internal List<string> Lines { get; } = lines;

        internal System.Action<JsHostRealm>? Pending { get; set; }

        /// <summary>The frame whose code is running, or nothing for the page's own.</summary>
        internal string? Speaking { get; set; }

        /// <summary>The frames that have been navigated away from.</summary>
        internal HashSet<string> Gone { get; } = new(System.StringComparer.Ordinal);

        /// <summary>What to do with a job instead of running it, where a check says so.</summary>
        internal System.Action<JsHostRealm, object?, System.Action>? Instead { get; set; }

        /// <summary>How often this embedder was asked for a context, handed a job, and left one out.</summary>
        internal int Captured { get; private set; }

        internal int Offered { get; private set; }

        internal int LeftOut { get; private set; }

        public void OnTurn(JsHostRealm realm)
        {
            var work = Pending;
            Pending = null;
            work?.Invoke(realm);
        }

        /// <summary>What this embedder raises when it is asked for a context, where a check says so.</summary>
        internal System.Func<JsHostRealm, System.Exception>? Refusal { get; set; }

        public object? CaptureJobContext(JsHostRealm realm)
        {
            Captured++;
            return Refusal is { } refusal ? throw refusal(realm) : Speaking;
        }

        public void RunInJobContext(JsHostRealm realm, object? context, System.Action job)
        {
            Offered++;

            if (Instead is { } instead)
            {
                instead(realm, context, job);
                return;
            }

            var frame = (string?)context;

            if (frame is not null && Gone.Contains(frame))
            {
                LeftOut++;
                return;
            }

            As(frame, job);
        }

        /// <summary>Runs <paramref name="work"/> with <paramref name="frame"/> speaking, and puts back who was.</summary>
        private void As(string? frame, System.Action work)
        {
            var outer = Speaking;
            Speaking = frame;

            try
            {
                work();
            }
            finally
            {
                Speaking = outer;
            }
        }

        public void OnRealmCreated(JsHostRealm realm)
        {
            var style = new StyleDeclaration();
            var page = realm.NewObject();

            realm.DefineValue(page, "style", realm.NewExotic(style));
            realm.DefineValue(page, "names", realm.NewExotic(new NamedCollection()));
            realm.DefineValue(
                page, "writes", realm.NewMethod("writes", (_, _, _) => JsHostValue.String(string.Join(",", style.Writes))));
            DefineSpeaking(realm, page, () => Speaking, As);
            realm.DefineValue(
                page, "raise", realm.NewMethod("raise", (r, _, arguments) => throw r.Throw(arguments[0])));

            // HOST CODE THAT CALLS A FRAME'S FUNCTION AND RAISES AGAIN WHAT IT CAUGHT, as an adapter does
            // that has an exception type of its own.
            realm.DefineValue(
                page,
                "relay",
                realm.NewMethod("relay", (r, _, arguments) =>
                {
                    var work = arguments[0];

                    try
                    {
                        As("frame", () => r.Invoke(work, JsHostValue.Undefined));
                        return JsHostValue.Undefined;
                    }
                    catch (JsHostThrowException raised)
                    {
                        throw r.Throw(raised.Thrown);
                    }
                }));

            // A MICROTASK, AS AN EMBEDDER QUEUES ONE: a job of its own, which calls the function as whoever
            // is speaking now.
            realm.DefineValue(
                page,
                "queue",
                realm.NewMethod("queue", (r, _, arguments) =>
                {
                    var work = arguments[0];
                    var speaking = Speaking;
                    r.EnqueueJob(() => As(speaking, () => r.Invoke(work, JsHostValue.Undefined)));
                    return JsHostValue.Undefined;
                }));

            // HOST CODE THAT LETS NOTHING THROUGH, which is ordinary defensive style.
            realm.DefineValue(
                page,
                "guarded",
                realm.NewMethod("guarded", (r, _, arguments) =>
                {
                    try
                    {
                        return r.Invoke(arguments[0], JsHostValue.Undefined);
                    }
                    catch (System.Exception)
                    {
                        return JsHostValue.String("swallowed");
                    }
                }));
            realm.DefineValue(
                page, "drain", realm.NewMethod("drain", (r, _, _) => JsHostValue.Number(r.DrainJobs())));
            realm.DefineValue(realm.Global, "page", page);
        }
    }

    /// <summary>Installs <c>who</c>, which says who is speaking, and <c>as</c>, which calls a function with a frame speaking.</summary>
    private static void DefineSpeaking(
        JsHostRealm realm, JsHostValue page, System.Func<string?> speaking, System.Action<string?, System.Action> speakAs)
    {
        realm.DefineValue(
            page, "who", realm.NewMethod("who", (_, _, _) => JsHostValue.String(speaking() ?? "page")));
        realm.DefineValue(
            page,
            "as",
            realm.NewMethod("as", (r, _, arguments) =>
            {
                var work = arguments[1];
                speakAs(r.ToJsString(arguments[0]), () => r.Invoke(work, JsHostValue.Undefined));
                return JsHostValue.Undefined;
            }));
    }

    /// <summary>
    /// A style declaration: it answers its names before anything was assigned to one, which is what
    /// makes the first write as telling as the second.
    /// </summary>
    private sealed class StyleDeclaration : IJsHostExotic
    {
        private readonly SortedDictionary<string, string> values =
            new(System.StringComparer.Ordinal) { ["left"] = "", ["top"] = "" };

        /// <summary>Every write the hook was offered and took, in order.</summary>
        internal List<string> Writes { get; } = [];

        public bool TryGetNamed(JsHostRealm realm, string name, out JsHostValue value)
        {
            value = values.TryGetValue(name, out var held) ? JsHostValue.String(held) : JsHostValue.Missing;
            return held is not null;
        }

        public bool TrySetNamed(JsHostRealm realm, string name, JsHostValue value)
        {
            if (!values.ContainsKey(name))
            {
                return false;
            }

            values[name] = realm.ToJsString(value);
            Writes.Add(name + ":" + values[name]);
            return true;
        }

        public bool TryGetIndex(JsHostRealm realm, uint index, out JsHostValue value)
        {
            value = JsHostValue.Missing;
            return false;
        }

        public uint IndexedLength(JsHostRealm realm) => 0;

        public IReadOnlyList<string> SupportedNames(JsHostRealm realm) => [.. values.Keys];
    }

    /// <summary>A named collection with no setter: it answers one name and one element and declines every write.</summary>
    private sealed class NamedCollection : IJsHostExotic
    {
        public bool TryGetNamed(JsHostRealm realm, string name, out JsHostValue value)
        {
            var known = string.Equals(name, "banner", System.StringComparison.Ordinal);
            value = known ? JsHostValue.String("element:banner") : JsHostValue.Missing;
            return known;
        }

        public bool TrySetNamed(JsHostRealm realm, string name, JsHostValue value) => false;

        public bool TryGetIndex(JsHostRealm realm, uint index, out JsHostValue value)
        {
            value = index == 0 ? JsHostValue.String("element 0") : JsHostValue.Missing;
            return index == 0;
        }

        public uint IndexedLength(JsHostRealm realm) => 1;

        public IReadOnlyList<string> SupportedNames(JsHostRealm realm) => ["banner"];
    }
}
