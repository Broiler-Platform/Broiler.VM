// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.VM.Abstractions;
using Broiler.VM.Emitter.Bytecode;
using Broiler.VM.Emitter.X86;
using Broiler.VM.Ubc;
using Broiler.VM.Profile.JavaScript;
using Broiler.VM.Profile.JavaScript.Compiler;
using Broiler.VM.Profile.JavaScript.Format;
using System.Collections.Immutable;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Broiler.VM.Composition.JavaScript.Conformance;

/// <summary>
/// The feature manifest one <c>--test262</c> run is taken under, and the optional surfaces the
/// composition taking it admits.
/// </summary>
/// <remarks>
/// <para>
/// <b>A transcript that does not say what it was run under is not evidence.</b> The workload
/// roadmap's JSW-10 asks for a whole-suite run <b>per manifest</b>, so the manifest stops being an
/// implicit property of the code that happens to be compiled in and becomes a stated input of the
/// run - printed at the top of the transcript, written into the report, and compared across the
/// shards a merge is handed. Two runs under two manifests are two runs, and a merge that added them
/// would publish a figure describing neither.
/// </para>
/// <para>
/// <b>Two manifests and a set of optional surfaces, which are three different questions.</b> The
/// manifest an artifact NAMES is <c>broiler.javascript.slice</c> or
/// <c>broiler.javascript.wide</c>, and the two are lowered by two different front ends into two
/// different format versions. The optional surfaces - <c>broiler.javascript.binary</c> and
/// <c>broiler.javascript.dynamic</c> - are declared BESIDE the wide manifest by an artifact that
/// reaches them, and a composition declines one by building a descriptor that does not admit it.
/// Those identities exist for exactly that, so a run has to be able to take them away.
/// </para>
/// <para>
/// <b>The catalog is built once per run and not once per case.</b> Building a descriptor composes a
/// verifier, and a whole-suite run asks the question a hundred thousand times; the alternative -
/// calling <see cref="JavaScriptProfile.DescriptorAdmitting"/> inside the per-variant path, which
/// is where the wide runner's catalog used to be built - spends that composition on every variant
/// for an answer that cannot change inside one run.
/// </para>
/// </remarks>
internal sealed class Test262Manifest
{
    /// <summary>The manifest a run is taken under when nobody says otherwise.</summary>
    /// <remarks>
    /// <b>The wide manifest, because it is the one that admits every optional surface</b>, and a
    /// run that silently defaulted to the narrow one would report an <c>unsupported</c> column that
    /// says more about the default than about the engine.
    /// </remarks>
    internal const string Default = "broiler.javascript.wide";

    /// <summary>The output form every run took before a run could name one.</summary>
    internal const string Bytecode = "bytecode";

    /// <summary>The output form whose artifact carries emitted machine code beside its bytecode.</summary>
    internal const string Native = "native";

    /// <summary>The output form whose artifact carries the wide manifest's value form (JSD-0035).</summary>
    internal const string Value = "value";

    /// <summary>
    /// The value form, run under handle-stress: every helper call compacts the instance's handle table
    /// and every decoded word is compared with the interpreter's value (JSD-0035 section 4).
    /// </summary>
    /// <remarks>
    /// <b>It is named as a form of its own because a report has to say it</b>: a stress run's totals and
    /// a plain run's are two runs, the merge refuses shards that disagree about the form, and the stage's
    /// exit gate compares each against bytecode separately.
    /// </remarks>
    internal const string ValueStress = "value-stress";

    /// <summary>
    /// The value form with every binding classed non-resident: the control run stage JSV-2's residency
    /// analysis is held to (JSD-0035 section 10).
    /// </summary>
    /// <remarks>
    /// <b>It is a form of its own for the stress run's reason</b>: its totals are a third run, compared
    /// against bytecode on its own, and a difference only it or only the resident run shows names the
    /// residency analysis rather than the templates.
    /// </remarks>
    internal const string ValueFlat = "value-flat";

    /// <summary>The universal bytecode container in its bytecode form.</summary>
    internal const string Universal = "ubc";

    /// <summary>The universal bytecode container in this host's x86-64 form.</summary>
    internal const string UniversalNative = "ubc-native";

    /// <summary>
    /// The same form with the instance's memory collected wherever it may be, and what is given back written over (stage NAT-6): a run of its own, as
    /// <see cref="ValueStress"/> is, because what it shows is that nothing the guest reaches was forgotten.
    /// </summary>
    internal const string UniversalNativeStress = "ubc-native-stress";

    private Test262Manifest(
        VmFeatureManifestId id,
        uint formatVersion,
        bool loadsHarness,
        ImmutableArray<string> admitted,
        ImmutableArray<string> declined,
        string form = Bytecode,
        string backend = "")
    {
        Id = id;
        FormatVersion = IsUniversalForm(form) ? UbcFormat.FormatVersion : formatVersion;
        LoadsHarness = loadsHarness;
        Admitted = admitted;
        Declined = declined;
        Form = form;
        Backend = backend;

        var surfaces = new VmFeatureManifestId[admitted.Length];

        for (var index = 0; index < admitted.Length; index++)
        {
            surfaces[index] = VmFeatureManifestId.Parse(admitted[index]);
        }

        // A RUN THAT LOADS THE SUITE'S HARNESS ALSO GETS THE SUITE'S HOST OBJECT, because the
        // harness files call into it: `detachArrayBuffer.js` is `$262.detachArrayBuffer` and
        // nothing else. The descriptor carries the surface and `Options` registers the permission,
        // and the profile installs it only where both are present. A run admitting no optional
        // surface at all keeps the plain descriptor, because the hosting door reads an empty list
        // as "every surface" and would widen what that run declined.
        //
        // A RUN ADMITTING SURFACES SWEEPS ITS FINALIZATION REGISTRIES (phase F4, JSD-0029 D03-a), so
        // a cleanup callback arrives at the drain this runner already invokes after the test. The
        // runner never collects to make one arrive: no test's verdict may depend on when the
        // collector ran, and the suite's `host-gc-required` tests stay skipped.
        Catalog = CatalogWith(loadsHarness ? Test262Host.Instance : null, form, surfaces);

        // A `CanBlockIsFalse` TEST RUNS WHERE THE MAIN AGENT MAY NOT BLOCK (JSD-0042): the same
        // composition, with the host surface that answers `[[CanBlock]]` false, as a browser's main
        // thread does. The suite has two such files, and the runner skipped them before.
        EventLoopCatalog = loadsHarness && surfaces.Length != 0
            ? CatalogWith(Test262Host.EventLoop, form, surfaces)
            : Catalog;
    }

    /// <summary>
    /// The descriptor of a run admitting <paramref name="surfaces"/>: sweeping its finalization
    /// registries, with <paramref name="host"/> as its host surface, and handed the
    /// internationalization data, which <see cref="JsSurfaces.Intl"/> is built from (JSD-0043).
    /// </summary>
    internal static VmProfileDescriptor Descriptor(IJsHostSurface? host, string form, VmFeatureManifestId[] surfaces)
    {
        var composition = new JsComposition
        {
            Surfaces = surfaces,
            HostSurface = host,
            HandleStress = form is ValueStress or UniversalNativeStress,
            SweepsFinalization = true,
            IntlData = Broiler.VM.Profile.JavaScript.Intl.JsCldrData.Instance,
        };

        return !IsUniversalForm(form) ? JavaScriptProfile.DescriptorComposing(composition)
            : JavaScriptProfile.DescriptorOverUniversalBytecode(
                IsUniversalNative(form)
                    ? UbcBytecodeEmitter.NativeForm(UbcX86Emitter.Code(UbcX86Emitter.HostForm!, Map))
                    : UbcBytecodeEmitter.Form,
                composition);
    }

    /// <summary>Whether <paramref name="form"/> is a form of the universal container rather than of the profile's own.</summary>
    internal static bool IsUniversalForm(string form) =>
        string.Equals(form, Universal, StringComparison.Ordinal) || IsUniversalNative(form);

    private static bool IsUniversalNative(string form) => form is UniversalNative or UniversalNativeStress;

    /// <summary>
    /// The artifact in the container this run verifies: as the front end wrote it, or translated and, for the
    /// native form, compiled. A translation that fails is a defect of this image and is thrown as one.
    /// </summary>
    internal byte[] Contained(byte[] artifact)
    {
        if (!IsUniversalForm(Form))
        {
            return artifact;
        }

        if (!JsUniversal.TryTranslate(artifact, out var translated, out var refusal))
        {
            throw new InvalidOperationException("the universal container refused an artifact this host produced: " + refusal);
        }

        // This process runs what it compiles, so its verifier writes the code. A program the language refuses at
        // link time - a circular export, say - is refused there for its own fault, and that is the test's answer.
        if (IsUniversalNative(Form))
        {
            if (!UbcX86Emitter.TryDefer(translated, UbcX86Emitter.HostForm!, out translated, out refusal))
            {
                throw new InvalidOperationException("the native form refused an artifact this host produced: " + refusal);
            }
        }

        return translated;
    }

    /// <summary>The arming path this image links.</summary>
    private static UbcMappedCode? Map(ReadOnlySpan<byte> code)
    {
        var page = Broiler.VM.Profile.MachineCode.VmNativePage.TryMap(code);

        if (page is null)
        {
            return null;
        }

        if (page.Arm())
        {
            page.Describe(UbcX86Emitter.FunctionTableFromEnd);
            return new UbcMappedCode(page, page.At(0));
        }

        page.Dispose();
        return null;
    }

    /// <summary>The catalog of one composition of this run, with <paramref name="host"/> as its host surface.</summary>
    private static VmCatalog CatalogWith(Test262Host? host, string form, VmFeatureManifestId[] surfaces)
    {
        var descriptor = surfaces.Length != 0
            ? Descriptor(host, form, surfaces)
            : JavaScriptProfile.DescriptorAdmitting(surfaces);

        return VmCatalog.CreateBuilder()
            .Add(descriptor)
            .Build();
    }

    /// <summary>The manifest an artifact of this run names in its header.</summary>
    internal VmFeatureManifestId Id { get; }

    /// <summary>The format version that manifest is defined against.</summary>
    internal uint FormatVersion { get; }

    /// <summary>
    /// Whether the suite's harness files are loaded into the realm before the test.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The wide manifest loads them and the slice and numeric manifests cannot, and that is a
    /// property of the manifest rather than a choice this runner makes.</b>
    /// <c>broiler.javascript.slice</c> admits no call and <c>broiler.javascript.numeric</c> admits
    /// no object or string, so <c>assert.js</c> is refused by their front ends before it could be
    /// installed; loading it anyway would report the suite's own harness as an engine failure once
    /// per test.
    /// </para>
    /// <para>
    /// <b>The output form does not move it.</b> A native run under the wide manifest compiles the
    /// harness files into the same whole-artifact form as the test, so the prelude is in the realm
    /// in both forms and the two runs answer the same question. A native wide run that silently
    /// skipped the prelude would report every <c>assert</c> as a pass it never checked.
    /// </para>
    /// </remarks>
    internal bool LoadsHarness { get; }

    /// <summary>The optional surfaces this run's composition admits, in ordinal order.</summary>
    internal ImmutableArray<string> Admitted { get; }

    /// <summary>The optional surfaces this run's composition declines, in ordinal order.</summary>
    internal ImmutableArray<string> Declined { get; }

    /// <summary>The catalog this run verifies and executes against.</summary>
    internal VmCatalog Catalog { get; }

    /// <summary>
    /// <see cref="Catalog"/> with a host surface whose main agent may not block, for the suite's
    /// <c>CanBlockIsFalse</c> tests; the same catalog where this run loads no harness.
    /// </summary>
    internal VmCatalog EventLoopCatalog { get; }

    /// <summary>Whether this run is taken under the wide manifest.</summary>
    internal bool IsWide => Id == JavaScriptProfile.WideManifest;

    /// <summary>
    /// The output form the run compiles every variant to: <see cref="Bytecode"/> or
    /// <see cref="Native"/>.
    /// </summary>
    /// <remarks>
    /// <b>A PROPERTY OF THE RUN AND NOT OF A TEST, for the reason the compiler gives for choosing a
    /// form exactly once.</b> Two forms over one checkout are two runs, which is why the report
    /// states the form and a merge refuses shards that disagree about it.
    /// </remarks>
    internal string Form { get; }

    /// <summary>The native backend a <see cref="Native"/> run emits with; empty for bytecode.</summary>
    internal string Backend { get; }

    internal bool IsNative => string.Equals(Form, Native, StringComparison.Ordinal);

    /// <summary>
    /// Whether the run compiles every variant in the value form, under handle-stress, with no resident
    /// binding, or plainly.
    /// </summary>
    internal bool IsValue => IsValueForm(Form);

    /// <summary>Whether a form name is one of the three value-form runs.</summary>
    internal static bool IsValueForm(string form) =>
        string.Equals(form, Value, StringComparison.Ordinal) ||
        string.Equals(form, ValueStress, StringComparison.Ordinal) ||
        string.Equals(form, ValueFlat, StringComparison.Ordinal);

    internal bool IsNumeric => Id == JavaScriptProfile.NumericManifest;

    /// <summary>
    /// Whether the wide front end lowers the source. The numeric manifest is a narrowing of the wide
    /// surface compiled by the same compiler and answered in the same payload shapes, which is what
    /// the end-user host already relies on; only the slice manifest has a front end of its own.
    /// </summary>
    internal bool UsesWideFrontEnd => IsWide || IsNumeric;

    /// <summary>What the compiler is asked for, which is the only place a form is ever chosen.</summary>
    internal JsCompileRequest CompileRequest => new(
        IsNumeric ? JsFeatureManifest.Numeric : JsFeatureManifest.Wide,
        IsNative ? JsOutputForm.Native
            : string.Equals(Form, ValueFlat, StringComparison.Ordinal) ? JsOutputForm.ValueFlat
            : IsValue ? JsOutputForm.Value
            : JsOutputForm.Bytecode,
        Backend);

    /// <summary>
    /// The family a refusal for a declined surface is counted under.
    /// </summary>
    /// <remarks>
    /// <b>It names the set this run declined rather than the surface the artifact declared, because
    /// the verifier's answer does not carry the second one.</b>
    /// <see cref="JavaScriptDiagnosticCode.SurfaceOutsideComposition"/> says that some declared
    /// surface was not admitted; which one is in the artifact's surface section. The alternative
    /// would have been to decode that section here, which is re-implementing the verifier inside the
    /// harness that is meant to be reading its answers - and a second decoder that disagreed with
    /// the first would be a defect in the instrument. A run declining one surface therefore names it
    /// exactly, and a run declining two says so.
    /// </remarks>
    internal string DeclinedFamily =>
        "an artifact declaring " + string.Join(" or ", Declined) + ", which this composition declines";

    /// <summary>
    /// Reads the manifest and the declined surfaces off a command line, or says why it cannot.
    /// </summary>
    /// <remarks>
    /// <b>An unknown name is refused rather than defaulted.</b> A run asked for a manifest this
    /// build does not have would otherwise be taken under the default and reported under the name
    /// nobody implemented, which is the one way a per-manifest run can lie about which manifest it
    /// was.
    /// </remarks>
    internal static bool TryParse(
        string? named,
        IReadOnlyList<string> declined,
        out Test262Manifest manifest,
        out string failure) =>
        TryParse(named, declined, form: null, backend: null, out manifest, out failure);

    /// <summary>Reads a manifest and an output form, refusing a pairing the compiler would refuse.</summary>
    /// <remarks>
    /// <para>
    /// <b>THE NATIVE FORM IS ADMITTED UNDER THE WIDE AND NUMERIC MANIFESTS, and a native run naming
    /// neither defaults to the wide one.</b> The compiler emits every unit of a wide artifact in
    /// the baseline form and every unit of a numeric artifact in the computing form, and both are
    /// whole-artifact forms. The wide manifest is the default for the reason <see cref="Default"/>
    /// gives: a native run that defaulted to the narrow surface would report an
    /// <c>unsupported</c> column about the default rather than about the form. The slice manifest
    /// has no native form, and naming it is refused here rather than per variant, because a run
    /// that scored every variant as the same refusal would report it as a family of the suite,
    /// which it is not.
    /// </para>
    /// <para>
    /// <b>The form and the backend reach the manifest on every branch that admits them.</b> A
    /// branch that built its manifest without them would take a bytecode run and label it with the
    /// form the command line named, which is the one mislabelling a form comparison cannot see.
    /// </para>
    /// <para>
    /// <b>The backend defaults to the one this process can arm</b> - System V x64 or Windows x64 -
    /// because a run over the other convention would verify every artifact and then refuse every
    /// instantiation, and those refusals are failures of the run's configuration rather than
    /// answers about the language. A caller may still name another; the report says which.
    /// </para>
    /// </remarks>
    internal static bool TryParse(
        string? named,
        IReadOnlyList<string> declined,
        string? form,
        string? backend,
        out Test262Manifest manifest,
        out string failure)
    {
        manifest = null!;
        var chosenForm = form ?? Bytecode;

        if (!string.Equals(chosenForm, Bytecode, StringComparison.Ordinal) &&
            !string.Equals(chosenForm, Native, StringComparison.Ordinal) &&
            !IsUniversalForm(chosenForm) &&
            !IsValueForm(chosenForm))
        {
            failure =
                $"`{chosenForm}` is not an output form; --form takes `{Bytecode}`, `{Native}`, " +
                $"`{Value}`, `{ValueStress}`, `{ValueFlat}`, `{Universal}`, `{UniversalNative}` or `{UniversalNativeStress}`";

            return false;
        }

        // The universal container's native form names no backend: it is this host's, or there is none.
        var native = !string.Equals(chosenForm, Bytecode, StringComparison.Ordinal) && !IsUniversalForm(chosenForm);
        var chosenBackend = string.Empty;

        if (!native && backend is not null)
        {
            failure = "--backend names a native backend, and this run's form is bytecode";
            return false;
        }

        var name = named ?? Default;

        if (IsUniversalForm(chosenForm) &&
            (!string.Equals(name, Default, StringComparison.Ordinal) ||
                (IsUniversalNative(chosenForm) && UbcX86Emitter.HostForm is null)))
        {
            failure = $"the universal container carries {Default} alone, and its native form runs on an x86-64 process alone";
            return false;
        }

        if (IsValueForm(chosenForm) &&
            !string.Equals(name, JavaScriptProfile.WideManifest.ToString(), StringComparison.Ordinal))
        {
            failure =
                $"the value output form is admitted by {JavaScriptProfile.WideManifest} alone, and this " +
                $"run names `{name}`";

            return false;
        }

        if (native)
        {
            if (!string.Equals(name, JavaScriptProfile.WideManifest.ToString(), StringComparison.Ordinal) &&
                !string.Equals(name, JavaScriptProfile.NumericManifest.ToString(), StringComparison.Ordinal))
            {
                failure =
                    $"the native output form is admitted by {JavaScriptProfile.WideManifest} and " +
                    $"{JavaScriptProfile.NumericManifest}, and this run names `{name}`";

                return false;
            }

            if (declined.Contains(JsSurfaces.Native, StringComparer.Ordinal))
            {
                failure =
                    $"a native run declining {JsSurfaces.Native} would refuse every artifact it " +
                    "produced at verification";

                return false;
            }

            chosenBackend = backend ?? HostBackend() ?? string.Empty;

            if (chosenBackend.Length == 0)
            {
                failure =
                    "this process's architecture has no backend it arms, so a native run must name " +
                    "one with --backend; this build names " + string.Join(", ", JsNativeBackends.Names);

                return false;
            }

            if (!JsNativeBackends.TryFind(chosenBackend, out _))
            {
                failure =
                    $"this build carries no backend named `{chosenBackend}`; it names " +
                    string.Join(", ", JsNativeBackends.Names);

                return false;
            }
        }

        foreach (var surface in declined)
        {
            if (!JsSurfaces.IsKnown(surface))
            {
                failure =
                    $"`{surface}` is not an optional surface this build implements; it knows " +
                    string.Join(" and ", JsSurfaces.All);

                return false;
            }
        }

        // DECLINING THE DYNAMIC SURFACE DECLINES THE SHADOWREALM ONE WITH IT (JSD-0040): the profile
        // admits a ShadowRealm only beside `eval`, and a run that declined `eval` asked for neither.
        if (declined.Contains(JsSurfaces.Dynamic, StringComparer.Ordinal) &&
            !declined.Contains(JsSurfaces.ShadowRealm, StringComparer.Ordinal))
        {
            declined = [.. declined, JsSurfaces.ShadowRealm];
        }

        // AND DECLINING THE BINARY SURFACE DECLINES THE SHARED ONE (JSD-0041), whose buffers only the
        // binary surface's views can read.
        if (declined.Contains(JsSurfaces.Binary, StringComparer.Ordinal) &&
            !declined.Contains(JsSurfaces.Shared, StringComparer.Ordinal))
        {
            declined = [.. declined, JsSurfaces.Shared];
        }

        // AND DECLINING INTL OR BIGINT DECLINES TEMPORAL (JSD-0054), whose time zones are Intl's data
        // and whose epoch nanoseconds are BigInt values.
        if ((declined.Contains(JsSurfaces.Intl, StringComparer.Ordinal) || declined.Contains(JsSurfaces.BigInt, StringComparer.Ordinal)) &&
            !declined.Contains(JsSurfaces.Temporal, StringComparer.Ordinal))
        {
            declined = [.. declined, JsSurfaces.Temporal];
        }

        var admitted = ImmutableArray.CreateBuilder<string>();

        foreach (var surface in JsSurfaces.All)
        {
            if (!declined.Contains(surface, StringComparer.Ordinal))
            {
                admitted.Add(surface);
            }
        }

        var declinedInOrder = ImmutableArray.CreateBuilder<string>();

        foreach (var surface in JsSurfaces.All)
        {
            if (declined.Contains(surface, StringComparer.Ordinal))
            {
                declinedInOrder.Add(surface);
            }
        }

        if (string.Equals(name, JavaScriptProfile.WideManifest.ToString(), StringComparison.Ordinal))
        {
            manifest = new Test262Manifest(
                JavaScriptProfile.WideManifest,
                JsFormat.FormatVersion,
                loadsHarness: true,
                admitted.ToImmutable(),
                declinedInOrder.ToImmutable(),
                chosenForm,
                chosenBackend);

            failure = string.Empty;
            return true;
        }

        if (string.Equals(name, JavaScriptProfile.NumericManifest.ToString(), StringComparison.Ordinal))
        {
            // NO HARNESS, for the slice manifest's reason: `assert.js` is objects and strings, which
            // this manifest refuses by name, so loading it would report every test as the harness's
            // refusal rather than as the construct the test itself reaches.
            manifest = new Test262Manifest(
                JavaScriptProfile.NumericManifest,
                JsFormat.FormatVersion,
                loadsHarness: false,
                admitted.ToImmutable(),
                declinedInOrder.ToImmutable(),
                chosenForm,
                chosenBackend);

            failure = string.Empty;
            return true;
        }

        if (string.Equals(name, JavaScriptProfile.SliceManifest.ToString(), StringComparison.Ordinal))
        {
            manifest = new Test262Manifest(
                JavaScriptProfile.SliceManifest,
                JavaScriptFormat.MinimumFormatVersion,
                loadsHarness: false,
                admitted.ToImmutable(),
                declinedInOrder.ToImmutable());

            failure = string.Empty;
            return true;
        }

        failure =
            $"`{name}` is not a manifest this build runs a suite under; it runs " +
            $"{JavaScriptProfile.SliceManifest}, {JavaScriptProfile.NumericManifest} and " +
            $"{JavaScriptProfile.WideManifest}";

        return false;
    }

    /// <summary>The backend whose calling convention this process arms, or null where none is.</summary>
    /// <remarks>
    /// The same answer the executor's own arming check gives, restated because that check is internal
    /// to the profile. A disagreement would not be silent: the executor refuses to instantiate an
    /// artifact emitted for a convention it does not arm, and the run reports every such refusal.
    /// </remarks>
    private static string? HostBackend() =>
        RuntimeInformation.ProcessArchitecture != Architecture.X64
            ? null
            : OperatingSystem.IsWindows()
                ? JsNativeBackends.X64Windows
                : JsNativeBackends.X64SystemV;

    /// <summary>
    /// Rebuilds a manifest from what a report recorded, so a merge reads one rather than trusting a
    /// name.
    /// </summary>
    internal static Test262Manifest Recorded(
        string id,
        uint formatVersion,
        bool loadsHarness,
        IReadOnlyList<string> admitted,
        IReadOnlyList<string> declined) =>
        new(
            VmFeatureManifestId.Parse(id),
            formatVersion,
            loadsHarness,
            [.. admitted],
            [.. declined]);

    /// <summary>The lines a run prints before it scores anything, and a report writes.</summary>
    /// <remarks>
    /// <b>Every one of them is an input the totals depend on.</b> The manifest decides which front
    /// end lowered the source, the format version decides which artifact shape the verifier admits,
    /// the harness line decides whether the suite's assertion library was in the realm, and the
    /// admitted set decides what a program reaching a typed array meets. A reader handed four
    /// verdicts and none of these is being handed a number with no question attached to it.
    /// </remarks>
    internal string Describe() =>
        Describe(Id.ToString(), FormatVersion, LoadsHarness, Admitted, Declined, Form, Backend);

    /// <summary>The same line, written from what a report recorded rather than from a manifest.</summary>
    /// <remarks>
    /// <b>One formatter and two callers, because a merged report and the run that produced it must
    /// describe the composition in the same words.</b> Two renderings of one sentence is how a
    /// transcript and the report beside it come to disagree about which surfaces were admitted.
    /// </remarks>
    internal static string Describe(
        string id,
        uint formatVersion,
        bool loadsHarness,
        IReadOnlyList<string> admitted,
        IReadOnlyList<string> declined,
        string form = Bytecode,
        string backend = "") =>
        "manifest " + id +
        " at format version " + formatVersion.ToString(CultureInfo.InvariantCulture) +
        "; harness " + (loadsHarness ? "loaded" : "not loaded") +
        "; admitted surfaces " + (admitted.Count == 0 ? "(none)" : string.Join(", ", admitted)) +
        "; declined " + (declined.Count == 0 ? "(none)" : string.Join(", ", declined)) +

        // WRITTEN ONLY FOR A FORM OTHER THAN BYTECODE, so every line a bytecode run printed before
        // a run could name a form is the line it prints now.
        (string.Equals(form, Bytecode, StringComparison.Ordinal)
            ? string.Empty
            : "; form " + form + " (" + backend + ")");
}
