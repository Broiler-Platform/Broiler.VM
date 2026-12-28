// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript;
using Broiler.VM.Ubc;
using Broiler.VM.Profile.JavaScript.Compiler;
using System.Collections.Immutable;

namespace Broiler.VM.Composition.JavaScript.Cli;

/// <summary>
/// The host for <c>broiler.javascript.wide</c>: several scripts, one realm, one artifact.
/// </summary>
/// <remarks>
/// <para>
/// <b>Naming several files runs them as several scripts in ONE realm, in order.</b> That is what a
/// shell does, and it is what both of this milestone's target workloads need: the Octane harness is
/// <c>base.js</c> plus a benchmark plus a runner, and a conformance test is
/// <c>assert.js</c> plus <c>sta.js</c> plus the test. Concatenating them would be a different
/// program - it would change <c>this</c> inside a constructor and change what a directive prologue
/// means - so the artifact carries one code unit and one entry point per file and this host invokes
/// them in order against one instance.
/// </para>
/// <para>
/// <b>The first script that throws stops the run.</b> A shell does the same; continuing would run
/// the rest of a program whose setup failed and report whatever came out.
/// </para>
/// </remarks>
internal static class WideHost
{
    /// <summary>The identity this host presents to the verifier.</summary>
    private const string Caller = "broiler-js-cli://wide";

    /// <summary>Compiles, verifies and runs a list of scripts in one realm.</summary>
    internal static RunResult Run(
        IReadOnlyList<SourceFile> files,
        bool module,
        bool checkOnly,
        bool forceStrict,
        ulong? fuel,
        ulong? wallClock,
        int? maximumDepth,
        ulong? callDepth = null,
        ulong? liveBytes = null,
        JsCompileRequest? request = null,
        bool handleStress = false,
        LoadAllowances loads = default,
        UniversalForm? universal = null,
        Counting counting = default)
    {
        // THE FORM AND THE MANIFEST ARE INPUTS AND THEY DEFAULT TO WHAT THIS HOST ALWAYS DID.
        // A caller that names neither gets the wide surface in bytecode, byte for byte the artifact
        // it got before either could be chosen.
        var asked = request ?? new JsCompileRequest();

        foreach (var file in files)
        {
            if (file.Unreadable.Length != 0)
            {
                return new RunResult(RunStatus.Unreadable, string.Empty, file.Unreadable, []);
            }
        }

        var goal = module ? SliceGoal.Module : SliceGoal.Script;

        var options = maximumDepth is { } depth
            ? new SliceParseOptions(goal, allowTopLevelAwait: module, depth)
            : module ? SliceParseOptions.Module : SliceParseOptions.Script;

        var scripts = new List<JsScriptUnit>(files.Count);
        var modules = new List<JsModuleUnit>();

        for (var index = 0; index < files.Count; index++)
        {
            // THE LAST FILE IS THE ONE THAT MAY BE A MODULE, and the ones before it are its realm.
            // That is what a shell does with `broiler-js harness.js main.mjs`: the earlier files are
            // scripts evaluated in order, and the module graph is rooted at what was asked for. A
            // module in the middle of the list would be a graph whose evaluation order the argument
            // order decided, which is not an order anybody could state.
            if (module && index == files.Count - 1)
            {
                var loaded = ModuleGraph.Load(files[index].Path);

                if (loaded.Failure.Length != 0)
                {
                    return new RunResult(RunStatus.Unreadable, string.Empty, loaded.Failure, []);
                }

                modules.AddRange(loaded.Modules);
                continue;
            }

            // THE SCRIPT'S OWN PATH IS ITS REFERRER, which is what makes `import('./m.mjs')` in a
            // script mean the same thing it means in a module beside it. A module carries the key
            // this host resolved it to and needs no second identity; a script is a text, so the
            // host that read the text says where it was read from.
            scripts.Add(new JsScriptUnit(
                "script" + index.ToString(System.Globalization.CultureInfo.InvariantCulture),
                files[index].Text,
                options,
                forceStrict,
                Path.GetFullPath(files[index].Path).Replace('\\', '/')));
        }

        var compiled = JsCompiler.Compile(scripts, modules, asked);

        if (!compiled.Succeeded || compiled.Artifact is null)
        {
            var lines = new string[compiled.Diagnostics.Count];

            for (var index = 0; index < lines.Length; index++)
            {
                lines[index] = compiled.Diagnostics[index].ToString();
            }

            return new RunResult(
                RunStatus.RefusedSource,
                string.Empty,
                lines.Length == 0
                    ? "the front end refused the source and named no diagnostic, which is a defect here"
                    : lines[0],
                lines);
        }

        var artifact = compiled.Artifact;

        if (universal is not null && !universal.TryWrap(artifact, out artifact, out var refusal))
        {
            return new RunResult(RunStatus.HostDefect, string.Empty, "the artifact does not go into the universal container: " + refusal, []);
        }

        var counts = counting.Counts || counting.RequiresNative ? new UbcInstructionCounts(counting.RequiresNative) : null;
        var created = VmRuntime.Create(
            Catalog(handleStress, universal, counts), Options(fuel, wallClock, callDepth, liveBytes, asked, loads, universal));

        if (!created.TryGetRuntime(out var runtime))
        {
            return new RunResult(
                RunStatus.HostDefect,
                string.Empty,
                $"the runtime refused creation: {created.Outcome}/{created.Reason}",
                []);
        }

        using (runtime)
        {
            var result = Run(
                runtime,
                artifact,
                scripts.Count,
                modules.Count != 0,
                checkOnly,
                asked.Manifest,
                universal is null ? asked.Backend : universal.Name,
                universal);

            // THE REFUSAL IS NAMED WHATEVER THE CORE CALLS THE STEP IT ENDED: the guest cannot have caught it, and
            // the count of what ran before it is not the program's.
            if (counts is { HasRefused: true })
            {
                return new RunResult(
                    RunStatus.RefusedArtifact,
                    string.Empty,
                    $"--require-native: `{counts.RefusedName(JsUniversal.Table)}` would have been dispatched and not run as native code",
                    []);
            }

            return counting.Counts ? result with { Counts = counts } : result;
        }
    }

    private static RunResult Run(
        VmRuntime runtime,
        byte[] artifact,
        int scripts,
        bool hasModules,
        bool checkOnly,
        JsFeatureManifest manifest,
        string backend,
        UniversalForm? universal)
    {
        var count = scripts + (hasModules ? 1 : 0);

        // THE DESCRIPTOR NAMES THE MANIFEST THE ARTIFACT NAMES, and the verifier compares the two
        // rather than trusting either. A host that always said `wide` would be mislabelling a
        // numeric artifact, which the verifier answers as the caller's mistake - correctly, since
        // it would be one.
        var descriptor = universal is not null ? UniversalForm.Artifact(Caller) : new VmArtifactDescriptor(
            JavaScriptProfile.Id,
            Broiler.VM.Profile.JavaScript.Format.JsFormat.FormatVersion,
            manifest == JsFeatureManifest.Numeric
                ? JavaScriptProfile.NumericManifest
                : JavaScriptProfile.WideManifest,
            default,
            VmCallerIdentity.FromCanonicalIdentity(Caller));

        var verified = runtime.Verify(in descriptor, artifact, CancellationToken.None);

        if (!verified.TryGetArtifact(out var verifiedArtifact))
        {
            if (verified.Outcome == VmOutcome.ResourceExhaustion)
            {
                return new RunResult(
                    RunStatus.Exhausted,
                    string.Empty,
                    $"verifying the artifact spent the allowance: {verified.Reason} on {verified.Diagnostics.ExhaustedDimension}/{verified.Diagnostics.ExhaustedScope}",
                    []);
            }

            return new RunResult(
                RunStatus.RefusedArtifact,
                string.Empty,
                "the verifier refused an artifact this host produced: " +
                    $"{verified.Diagnostics.ProfileDiagnosticCode} " +
                    $"({verified.Outcome}/{verified.Reason}) at byte " +
                    verified.Diagnostics.SourcePosition.ByteOffset.ToString(
                        System.Globalization.CultureInfo.InvariantCulture),
                []);
        }

        if (checkOnly)
        {
            return new RunResult(RunStatus.Completed, string.Empty, string.Empty, []);
        }

        var instantiated = runtime.Instantiate(verifiedArtifact, CancellationToken.None);

        if (!instantiated.TryGetInstance(out var instance))
        {
            if (instantiated.Outcome == VmOutcome.ResourceExhaustion)
            {
                return new RunResult(
                    RunStatus.Exhausted,
                    string.Empty,
                    $"instantiating the artifact spent the allowance: {instantiated.Reason}",
                    []);
            }

            return new RunResult(
                RunStatus.RefusedArtifact,
                string.Empty,
                "the artifact verified and would not instantiate: " +
                    (instantiated.Reason == VmReason.UnsatisfiedHostAssumption ? UniversalForm.Unrunnable(backend) + " " : string.Empty) +
                    $"({instantiated.Outcome}/{instantiated.Reason})",
                []);
        }

        var value = string.Empty;

        for (var index = 0; index <= count; index++)
        {
            // THE LAST TIME ROUND IS THE JOB QUEUE, AND THIS HOST STATES THAT AS ITS DRAIN POINT.
            // A queue drained at a point nobody stated is a behaviour no embedder can reason about,
            // so the profile never chooses; this host chooses after the last script, which is what
            // a shell does and what makes `Promise.resolve(1).then(print)` print before the process
            // ends. A host that wanted a drain between scripts would ask between them instead.
            // A MODULE GRAPH IS ONE MORE INVOCATION AND IT COMES BEFORE THE DRAIN. It is a
            // separate entry point rather than another script because a module is not called: what
            // this asks for is the root, and the linker reaches the rest of the graph from it. It
            // must precede the drain, because a module that awaits leaves the rest of its own
            // evaluation on the queue.
            var name = index == count
                ? JavaScriptProfile.DrainEntryPoint
                : index == scripts && hasModules
                    ? JsCompiler.ModuleEntry
                    : "script" + index.ToString(System.Globalization.CultureInfo.InvariantCulture);

            var request = new VmInvocationRequest(
                new VmUtf8Text(System.Text.Encoding.UTF8.GetBytes(name)));

            // THIS HOST COLLECTS ONCE BEFORE ITS DRAIN, so a registration whose target the program
            // let go is found collected when the drain sweeps and its cleanup callback runs. It is
            // this host's choice and its cost: a collection is process-wide, and this process runs
            // one program. The profile never collects (JSD-0029 section 5).
            if (index == count)
            {
                System.GC.Collect();
                System.GC.WaitForPendingFinalizers();
                System.GC.Collect();
            }

            var result = instance.Invoke(in request, CancellationToken.None);

            if (result.Outcome == VmOutcome.ResourceExhaustion)
            {
                return new RunResult(
                    RunStatus.Exhausted,
                    string.Empty,
                    $"the program did not settle within its allowance: {result.Reason} on {result.Diagnostics.ExhaustedDimension}",
                    []);
            }

            if (JavaScriptProfile.TryGetUncaught(in result, out var uncaught))
            {
                return new RunResult(
                    RunStatus.Faulted,
                    string.Empty,
                    uncaught.ErrorName.Length == 0
                        ? "uncaught " + uncaught.Message
                        : "uncaught " + uncaught.Message,
                    []);
            }

            if (JavaScriptProfile.TryGetWideCompletion(in result, out var completion))
            {
                // THE PROGRAM'S VALUE IS THE LAST SCRIPT'S, AND `undefined` IS A VALUE. This read
                // `TypeOf == "undefined" ? string.Empty : completion.Value` until 2026-09-04, which
                // was wrong twice over. The same file printed `undefined` under `--slice` and
                // nothing here, so what the host printed depended on which manifest lowered it -
                // and a program a person would call identical answered differently. And carrying a
                // value forward meant an earlier script's 42 outlived a later script's `undefined`,
                // so the printed value was not any script's completion but the last interesting
                // one, which is not a rule anybody could state.
                // THE DRAIN IS NOT A SCRIPT AND ITS COMPLETION IS NOT THE PROGRAM'S. It always
                // answers `undefined`, and letting that overwrite the last script's value would
                // make every program print `undefined` the day the queue existed.
                if (index != count)
                {
                    value = completion.Value;
                }

                continue;
            }

            return new RunResult(
                RunStatus.HostDefect,
                string.Empty,
                $"the invocation answered {result.Outcome}/{result.Reason} and carried no payload",
                []);
        }

        return new RunResult(RunStatus.Completed, value, string.Empty, []);
    }

    /// <summary>The catalog: one profile, arriving through its own static accessor.</summary>
    /// <remarks>
    /// <b>This host's realms sweep their finalization registries</b> (phase F4, JSD-0029 D03-a), so a
    /// cleanup callback arrives at the drain this host invokes after its last script.
    /// </remarks>
    private static VmCatalog Catalog(bool handleStress, UniversalForm? universal, UbcInstructionCounts? counts) => VmCatalog.CreateBuilder()
        .Add(universal?.Descriptor(counts) ?? (counts is null
            ? JavaScriptProfile.DescriptorSweepingFinalization(null, handleStress)
            : JavaScriptProfile.DescriptorComposing(new JsComposition { HandleStress = handleStress, SweepsFinalization = true, Counts = counts })))
        .Build();

    /// <summary>
    /// The runtime this host creates, with the one capability the wide surface imports registered.
    /// </summary>
    /// <remarks>
    /// <c>print</c> reaching standard output is this composition's decision and nobody else's. A
    /// sibling root that registers nothing composes the same profile and runs the same programs,
    /// and their <c>print</c> reaches nowhere - which is the difference registration is supposed to
    /// make.
    /// </remarks>
    private static VmRuntimeCreationOptions Options(
        ulong? fuel, ulong? wallClock, ulong? callDepth, ulong? liveBytes, JsCompileRequest request,
        LoadAllowances loads, UniversalForm? universal)
    {
        var ceilings = ImmutableArray.CreateBuilder<VmCeilingSpec>();

        foreach (var dimension in VmBudgetDimensions.All)
        {
            ceilings.Add(dimension switch
            {
                VmBudgetDimension.LiveRuntimes => VmCeilingSpec.AdoptParentRemaining(dimension),
                VmBudgetDimension.Fuel when fuel is { } stated => VmCeilingSpec.Value(dimension, stated),
                VmBudgetDimension.WallClock when wallClock is { } budget =>
                    VmCeilingSpec.Value(dimension, budget),
                VmBudgetDimension.CallDepth when callDepth is { } frames =>
                    VmCeilingSpec.Value(dimension, frames),
                VmBudgetDimension.LiveBytes when liveBytes is { } bytes =>
                    VmCeilingSpec.Value(dimension, bytes),
                VmBudgetDimension.ArtifactBytes when loads.ArtifactBytes is { } artifact =>
                    VmCeilingSpec.Value(dimension, artifact),
                VmBudgetDimension.NestedLoadBytes when loads.NestedLoadBytes is { } nested =>
                    VmCeilingSpec.Value(dimension, nested),
                _ => VmCeilingSpec.AdoptProfileDefault(dimension),
            });
        }

        var capabilities = ImmutableArray.CreateBuilder<VmCapabilityRegistration>();

        capabilities.Add(VmCapabilityRegistration.Value(
            JavaScriptProfile.WriteCapability,
            Write));

        // THE SECOND REGISTRATION, AND THE ONE THAT DECIDES WHETHER `eval` CAN ANSWER. An end-user
        // host that refused to evaluate source would be refusing what a person pointing a
        // JavaScript host at a file expects; a sibling root that registers nothing gets the
        // deterministic refusal instead, and both are correct compositions of the same profile.
        // REGISTERING THE RESOLVER IS THIS COMPOSITION ANSWERING THE MODULE SURFACE'S OWN
        // QUESTION. Admitting the surface is the descriptor's act; saying what a specifier names is
        // this one, and a sibling root that wanted modules on other terms would answer differently
        // here and nowhere else.
        capabilities.Add(VmCapabilityRegistration.Value(
            JavaScriptProfile.ResolveCapability,
            Resolve));

        // THE PROVIDER COMPILES WITH THE REQUEST THE OUTER PROGRAM WAS COMPILED WITH. An instance
        // has one output form, and a guest-loaded program of the other form is refused as a
        // defect, so a provider that always answered in bytecode would break `eval` in every
        // native run.
        capabilities.Add(VmCapabilityRegistration.ArtifactProvider(
            JavaScriptProfile.SourceProviderCapability,
            new SourceProvider(request, universal)));

        return new VmRuntimeCreationOptions(
            aggregateBudget: null,
            ceilings: ceilings.ToImmutable(),
            maxSuspendedResidency: TimeSpan.FromMinutes(1),
            maxLiveSuspendedOperations: 1,
            guestLoadBounds: VmGuestLoadBoundsSpec.AdoptProfileMaxima,
            externalSuspension: VmExternalSuspensionMode.Disabled,
            capabilities: capabilities.ToImmutable());
    }

    /// <summary>
    /// Rules on whether a module request resolves the way this composition resolves it.
    /// </summary>
    /// <remarks>
    /// <c>Refused</c> is a policy answer and not a failure of the call, which is exactly what it
    /// means here: the artifact was resolved by rules that are not this host's, and this host
    /// declines to evaluate it.
    /// </remarks>
    private static VmHostCallOutcome Resolve(VmBytes argument, out VmOpaqueRef result)
    {
        result = default;

        return ModuleGraph.Confirms(argument.Span)
            ? VmHostCallOutcome.Completed
            : VmHostCallOutcome.Refused;
    }

    /// <summary>The first host capability this root registers: write a line to standard output.</summary>
    private static VmHostCallOutcome Write(VmBytes argument, out VmOpaqueRef result)
    {
        result = default;
        Console.Out.WriteLine(System.Text.Encoding.UTF8.GetString(argument.Span));
        return VmHostCallOutcome.Completed;
    }
}

/// <summary>The two allowances an artifact's size is charged to, when the caller stated them.</summary>
/// <param name="ArtifactBytes">The artifact-bytes ceiling, or the profile's default.</param>
/// <param name="NestedLoadBytes">The nested-load-bytes ceiling, or the profile's default.</param>
internal readonly record struct LoadAllowances(ulong? ArtifactBytes, ulong? NestedLoadBytes);

/// <summary>What a caller asked to know about who executes the instructions.</summary>
/// <param name="Counts">Whether the counts are reported.</param>
/// <param name="RequiresNative">Whether the run ends at the first instruction that would be dispatched.</param>
internal readonly record struct Counting(bool Counts, bool RequiresNative);
