// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript;
using Broiler.VM.Profile.JavaScript.Compiler;

namespace Broiler.VM.Composition.JavaScript.Cli;

/// <summary>
/// What an embedder shaped like a page asks of a realm: objects a script assigns to again and
/// again.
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
        string[] expected)
    {
        var failures = 0;

        foreach (var (name, form) in PageForms())
        {
            failures += PageCheck(title + " (" + name + ")", scripts, body, expected, form);
        }

        return failures;
    }

    private static int PageCheck(
        string title,
        Dictionary<string, string> scripts,
        System.Action<PageSession> body,
        string[] expected,
        UniversalForm? form)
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

        var catalog = VmCatalog.CreateBuilder()
            .Add(form is null
                ? JavaScriptProfile.DescriptorHostingRealms(surface)
                : form.Descriptor(counts: null, stress: false, surface))
            .Build();

        var created = VmRuntime.Create(catalog, Options(lines, permitted: true));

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
                    var session = new PageSession(surface, instance, lines);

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

        return Compare(title, lines, expected);
    }

    /// <summary>One check's sequence of scripts, turns and drains, stopping at the first failure.</summary>
    private sealed class PageSession(PageSurface surface, VmInstance instance, List<string> lines)
    {
        internal PageSurface Surface { get; } = surface;

        internal string? Failure { get; private set; }

        internal void Record(string line) => lines.Add(line);

        internal void Script(string name) => Failure ??= Run(instance, name);

        internal void Drain() => Failure ??= Run(instance, JavaScriptProfile.DrainEntryPoint);

        internal void Turn(System.Action<JsHostRealm> work)
        {
            if (Failure is null)
            {
                Surface.Pending = work;
                Failure = Run(instance, JavaScriptProfile.TurnEntryPoint);
            }
        }
    }

    /// <summary>An embedder whose objects a script assigns to: a style declaration and a named collection.</summary>
    private sealed class PageSurface(List<string> lines) : IJsHostSurface
    {
        internal List<string> Lines { get; } = lines;

        internal System.Action<JsHostRealm>? Pending { get; set; }

        public void OnTurn(JsHostRealm realm)
        {
            var work = Pending;
            Pending = null;
            work?.Invoke(realm);
        }

        public void OnRealmCreated(JsHostRealm realm)
        {
            var style = new StyleDeclaration();
            var page = realm.NewObject();

            realm.DefineValue(page, "style", realm.NewExotic(style));
            realm.DefineValue(page, "names", realm.NewExotic(new NamedCollection()));
            realm.DefineValue(
                page, "writes", realm.NewMethod("writes", (_, _, _) => JsHostValue.String(string.Join(",", style.Writes))));
            realm.DefineValue(realm.Global, "page", page);
        }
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
