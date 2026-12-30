// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript;
using Broiler.VM.Profile.JavaScript.Compiler;
using System.Collections.Immutable;

namespace Broiler.VM.Composition.JavaScript.Conformance;

/// <summary>What running one variant of one test decided.</summary>
internal enum Test262Verdict
{
    /// <summary>The test ran and did what it declared it would.</summary>
    Passed,

    /// <summary>The test ran and did not.</summary>
    Failed,

    /// <summary>
    /// The test names something this feature manifest does not admit, so it was not run.
    /// </summary>
    /// <remarks>
    /// <b>This is the verdict that keeps a score honest.</b> A front end that refuses a class
    /// declaration has not found a syntax error - it has found a construct it does not implement,
    /// and counting that as a pass on a test that expects a SyntaxError would turn every
    /// unimplemented feature into a point. Unsupported is neither a pass nor a failure and is
    /// reported separately, with the family the front end named carried beside it.
    /// </remarks>
    Unsupported,

    /// <summary>The variant spent an allowance this run set, without answering.</summary>
    /// <remarks>
    /// <b>Its own verdict, because "we did not wait long enough" is not a failure and not a
    /// skip.</b> A ceiling is a property of the run rather than of the engine: the same test under a
    /// larger allowance may answer, and a run whose failed column silently carried its exhaustions
    /// would be a run whose failures nobody can act on. It is not a skip either - a skipped variant
    /// was never started, and this one was started and did not finish - so a reader can tell "the
    /// ceiling was too low" from "this engine loops" only if the two are counted apart. The
    /// dimension the allowance ran out on is carried on the outcome, because that is the half of the
    /// answer a reader acts on.
    /// </remarks>
    Exhausted,

    /// <summary>The runner declined the test: a flag or a phase it does not implement.</summary>
    Skipped,
}

/// <summary>One variant's outcome.</summary>
/// <param name="Path">The suite-relative path of the test.</param>
/// <param name="Variant">Which variant this is: <c>strict</c>, <c>sloppy</c> or <c>raw</c>.</param>
/// <param name="Verdict">What was decided.</param>
/// <param name="Detail">One line a reader can act on.</param>
/// <param name="Family">
/// The construct family an <see cref="Test262Verdict.Unsupported"/> verdict names, empty otherwise.
/// </param>
/// <param name="Dimension">
/// The budget dimension an <see cref="Test262Verdict.Exhausted"/> verdict spent, empty otherwise.
/// </param>
/// <param name="Kind">
/// The class a <see cref="Test262Verdict.Failed"/> verdict falls in, from
/// <see cref="Test262Failures"/>'s closed vocabulary; empty for every other verdict.
/// </param>
/// <param name="Features">
/// The <c>features</c> flags the file's own frontmatter declares, comma-separated and possibly
/// empty. The file's and not the variant's: two variants of one file declare the same flags.
/// </param>
/// <remarks>
/// <para>
/// <b>The family and the dimension are fields rather than prose inside the detail.</b> Both are
/// aggregated into a table at the end of a run and summed across shards by the merge; recovering
/// them by parsing a sentence would make the table a property of how a message happens to be
/// punctuated.
/// </para>
/// <para>
/// <b>The kind and the features are here for exactly that reason, added 2026-09-07.</b> A whole run
/// fails tens of thousands of variants and the failed column named none of them, so the one question
/// a reader has - which repair moves this number - could only be answered by reading sentences out
/// of a hundred-megabyte transcript. Both new fields are decided where the outcome is decided and
/// carried through the report and the merge, so the classification a reader acts on is the harness's
/// own record rather than a second reading of its prose.
/// </para>
/// </remarks>
internal sealed record Test262Outcome(
    string Path,
    string Variant,
    Test262Verdict Verdict,
    string Detail,
    string Family = "",
    string Dimension = "",
    string Kind = "",
    string Features = "");

/// <summary>
/// Runs a real test262 checkout under the feature manifest the run names.
/// </summary>
/// <remarks>
/// <para>
/// <b>The harness files are separate scripts and the realm is shared.</b> INTERPRETING.md requires
/// exactly that, and concatenation is a real defect and not a shortcut: it changes <c>this</c>
/// inside <c>Test262Error</c>, changes what <c>delete</c> does in <c>propertyHelper.js</c>, and
/// changes the directive-prologue semantics that a whole family of tests is about. The wide
/// surface's artifact carries one code unit per script and the instance is the realm, so this
/// runner gets the required shape from the format rather than from a convention it has to keep.
/// </para>
/// <para>
/// <b>A fresh realm per variant.</b> Tests destroy <c>assert</c>, redefine <c>Object.prototype</c>
/// members and freeze intrinsics; a runner that reused a realm would score the next test against
/// the previous one's wreckage. A realm here is an instance, so a fresh one costs a runtime and
/// nothing more.
/// </para>
/// <para>
/// <b>Which manifest is an input and not a constant.</b> JSW-10 asks for a whole-suite run per
/// manifest, so the manifest decides three things at once: which front end lowers the source, which
/// format version the artifact declares, and whether the suite's harness files are loaded at all.
/// <c>broiler.javascript.slice</c> admits no call, so its front end refuses <c>assert.js</c> before
/// it could be installed - which is why loading the harness is the manifest's property rather than
/// this runner's habit.
/// </para>
/// <para>
/// <b>What it does not implement, it says.</b> Module tests, <c>resolution</c>-phase negatives and
/// the <c>CanBlockIsFalse</c> flag are skipped by name rather than run and scored.
/// </para>
/// </remarks>
internal static class Test262Run
{
    /// <summary>The identity this runner presents to the verifier.</summary>
    private const string Caller = "broiler-js-conformance://test262";

    /// <summary>What a passing asynchronous test prints.</summary>
    private const string AsyncComplete = "Test262:AsyncTestComplete";

    /// <summary>What a failing asynchronous test prints.</summary>
    private const string AsyncFailure = "Test262:AsyncTestFailure:";

    /// <summary>Runs one test file, in every variant its flags call for.</summary>
    internal static IReadOnlyList<Test262Outcome> RunOne(
        string suiteRoot,
        string relativePath,
        Test262Manifest manifest,
        ulong fuel,
        ulong wallClock,
        IReadOnlySet<string>? proposed = null)
    {
        var full = Path.Combine(suiteRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));

        if (!File.Exists(full))
        {
            return [new Test262Outcome(relativePath, "-", Test262Verdict.Skipped, "no such file")];
        }

        if (relativePath.Contains("_FIXTURE", StringComparison.Ordinal))
        {
            return
            [
                new Test262Outcome(
                    relativePath, "-", Test262Verdict.Skipped,
                    "a fixture is loaded by another test and never run on its own"),
            ];
        }

        var text = ReadUtf8(full);

        if (!Test262Metadata.TryRead(relativePath, text, out var frontmatter, out var failure))
        {
            return [new Test262Outcome(relativePath, "-", Test262Verdict.Skipped, failure)];
        }

        var flags = new HashSet<string>(frontmatter.Flags, StringComparer.Ordinal);

        // A TEST ABOUT A PROPOSAL IS NOT A TEST ABOUT THE EDITION. The suite's own `features.txt`
        // separates proposed flags from standard ones and says in its prose that the proposed ones
        // exist so consumers may omit them; a run that scored them would report an engine as
        // failing the language over constructs no published edition contains, and would report a
        // PASS as conformance the same way. It is skipped rather than dropped, because a figure
        // nobody can see is one nobody can check.
        if (proposed is not null)
        {
            foreach (var feature in frontmatter.Features)
            {
                if (proposed.Contains(feature))
                {
                    return
                    [
                        new Test262Outcome(
                            relativePath, "-", Test262Verdict.Skipped,
                            "the test claims the proposed feature `" + feature + "`",
                            Features: string.Join(",", frontmatter.Features)),
                    ];
                }
            }
        }

        // A TEST THAT NEEDS THE HOST'S COLLECTION HOOK IS NOT ONE THIS HARNESS CAN RUN. The suite
        // tags a test that calls `$262.gc` with `host-gc-required`, and this harness provides no
        // such hook, so every one of them failed at that call with a refusal about the harness
        // rather than about the engine. One of them, `regress-1507322-deep-weakmap`, also built a
        // chain of 99,999 weak-map entries before the call, whose marking the platform's collector
        // cannot interrupt, and held its shard past every allowance. They are skipped by the
        // suite's own tag, and counted, as a proposal is (JSC-257). The collector's stall over such a
        // chain was the engine's, and ended when a WeakMap's values moved onto their keys (JSC-260);
        // the skip stays because the hook is still absent.
        if (frontmatter.Features.Contains("host-gc-required"))
        {
            return
            [
                new Test262Outcome(
                    relativePath, "-", Test262Verdict.Skipped,
                    "the test requires the host's collection hook `$262.gc`, which this harness " +
                        "does not provide",
                    Features: string.Join(",", frontmatter.Features)),
            ];
        }

        var variants = new List<string>(2);

        // A MODULE HAS NO SLOPPY VARIANT AND NO STRICT ONE EITHER. Module code is strict by its
        // goal symbol, so running the two variants would run the same program twice and count it
        // twice - which is why the suite's own metadata never asks for both on a module test.
        if (flags.Contains("module"))
        {
            variants.Add("module");
        }
        else if (flags.Contains("raw"))
        {
            variants.Add("raw");
        }
        else if (flags.Contains("onlyStrict"))
        {
            variants.Add("strict");
        }
        else if (flags.Contains("noStrict"))
        {
            variants.Add("sloppy");
        }
        else
        {
            variants.Add("strict");
            variants.Add("sloppy");
        }

        // THE FILE'S DECLARED FEATURES RIDE ALONG ON EVERY OUTCOME IT PRODUCES, and they are
        // attached here rather than at each of the dozen places inside a variant where a verdict is
        // reached. They are a property of the FILE - two variants of one file declare the same
        // flags, which is why the field is documented as the file's - so one assignment where the
        // variants are collected covers every verdict a variant can reach, and there is no path
        // through which an outcome escapes without them.
        var declared = string.Join(",", frontmatter.Features);
        var outcomes = new List<Test262Outcome>(variants.Count);

        foreach (var variant in variants)
        {
            outcomes.Add(
                RunVariant(
                    suiteRoot, relativePath, text, frontmatter, flags, variant, manifest, fuel,
                    wallClock) with
                {
                    Features = declared,
                });
        }

        return outcomes;
    }

    private static Test262Outcome RunVariant(
        string suiteRoot,
        string relativePath,
        string text,
        Test262Frontmatter frontmatter,
        HashSet<string> flags,
        string variant,
        Test262Manifest manifest,
        ulong fuel,
        ulong wallClock)
    {
        var scripts = new List<JsScriptUnit>();
        var options = SliceParseOptions.Script;

        if (manifest.LoadsHarness && !string.Equals(variant, "raw", StringComparison.Ordinal))
        {
            if (!TryHarness(suiteRoot, "assert.js", scripts, options, out var why) ||
                !TryHarness(suiteRoot, "sta.js", scripts, options, out why))
            {
                return new Test262Outcome(relativePath, variant, Test262Verdict.Skipped, why);
            }

            if (flags.Contains("async") &&
                !TryHarness(suiteRoot, "doneprintHandle.js", scripts, options, out why))
            {
                return new Test262Outcome(relativePath, variant, Test262Verdict.Skipped, why);
            }

            foreach (var include in frontmatter.Includes)
            {
                if (!TryHarness(suiteRoot, include, scripts, options, out why))
                {
                    return new Test262Outcome(relativePath, variant, Test262Verdict.Skipped, why);
                }
            }
        }

        var strict = string.Equals(variant, "strict", StringComparison.Ordinal);
        var negative = frontmatter.Negative;

        byte[] artifact;

        var modules = new List<JsModuleUnit>();

        if (manifest.UsesWideFrontEnd)
        {
            if (string.Equals(variant, "module", StringComparison.Ordinal))
            {
                var graph = Test262Modules.Load(
                    Path.Combine(suiteRoot, relativePath.Replace('/', Path.DirectorySeparatorChar)),
                    text);

                if (graph.Failure.Length != 0)
                {
                    return new Test262Outcome(
                        relativePath, variant, Test262Verdict.Failed, graph.Failure,
                        Kind: Test262Failures.ModuleGraphUnreadable);
                }

                modules.AddRange(graph.Modules);
            }
            else
            {
                // THE TEST FILE'S OWN PATH IS THE SCRIPT'S REFERRER, and without it every one of
                // the suite's several hundred SCRIPT variants of a dynamic import would have had a
                // relative specifier and nothing to resolve it against. A module carries the key
                // this harness resolved it to; a script is a text, so the harness that read the
                // text says where it read it from.
                scripts.Add(new JsScriptUnit(
                    "test",
                    text,
                    options,
                    strict,
                    Path.GetFullPath(
                        Path.Combine(
                            suiteRoot,
                            relativePath.Replace('/', Path.DirectorySeparatorChar)))
                        .Replace('\\', '/')));
            }

            var compiled = JsCompiler.Compile(scripts, modules, manifest.CompileRequest);

            if (!compiled.Succeeded || compiled.Artifact is null)
            {
                return Refused(relativePath, variant, compiled.Diagnostics, negative);
            }

            artifact = manifest.Contained(compiled.Artifact);
        }
        else
        {
            // THE NARROW FRONT END TAKES ONE SOURCE AND NO HARNESS, and the strict reading is the
            // suite's own rule applied here rather than a flag this compiler has. `--run`'s ingested
            // dialect prepends the same prologue for the same reason: a file that declares neither
            // strictness is DEFINED to be run twice, so prepending is part of what the file means.
            var source = strict ? Test262Adapter.StrictPrologue + text : text;
            var compiled = SliceSourceCompiler.Compile(source, options);

            if (!compiled.Succeeded || compiled.Artifact is null)
            {
                return Refused(relativePath, variant, compiled.Diagnostics, negative);
            }

            scripts.Clear();
            scripts.Add(new JsScriptUnit("main", source, options, strict));
            artifact = compiled.Artifact;
        }

        var printed = new List<string>();
        // THE SUITE'S `CanBlockIsFalse` TESTS RUN WHERE THE MAIN AGENT IS AN EVENT LOOP; every other
        // test runs where it may block, as a shell's does (JSD-0041, JSD-0042).
        var created = VmRuntime.Create(
            flags.Contains("CanBlockIsFalse") ? manifest.EventLoopCatalog : manifest.Catalog,
            Options(manifest, fuel, wallClock, printed));

        if (created.Outcome == VmOutcome.ResourceExhaustion)
        {
            return Spent(relativePath, variant, created.Diagnostics, "creating the runtime");
        }

        if (!created.TryGetRuntime(out var runtime))
        {
            return new Test262Outcome(
                relativePath, variant, Test262Verdict.Skipped,
                $"the runtime refused creation: {created.Outcome}/{created.Reason}");
        }

        using (runtime)
        {
            // `$262.agent`'S AGENTS ARE THIS TEST'S (JSD-0042): `Test262Host` finds them through the
            // logical call when it builds the test's realm, and they are cancelled, joined and
            // disposed once its verdict is reached, before the runtime they share blocks with.
            using var agents = manifest.LoadsHarness ? new Test262Agents(manifest, fuel, wallClock, runtime) : null;
            Test262Agents.Current.Value = agents;

            try
            {
                return Judge(
                    runtime,
                    artifact,
                    scripts,
                    modules.Count != 0,
                    relativePath,
                    variant,
                    negative,
                    flags,
                    printed,
                    manifest);
            }
            finally
            {
                Test262Agents.Current.Value = null;
            }
        }
    }

    /// <summary>What a refusal of the source is, which is the question the four verdicts turn on.</summary>
    /// <remarks>
    /// <b>A construct outside the manifest is unsupported and carries the family the front end
    /// named; every other refusal is an answer about the language.</b> That is the whole of the
    /// honesty rule roadmap section 14 states: this profile refuses valid JavaScript on lines a
    /// negative test also expects a refusal on, and scoring the first as though it were the second
    /// would turn every unimplemented construct into a point.
    /// </remarks>
    private static Test262Outcome Refused(
        string relativePath,
        string variant,
        IReadOnlyList<SliceSourceDiagnostic> diagnostics,
        Test262Negative? negative)
    {
        var first = diagnostics.Count == 0 ? null : diagnostics[0];

        // Registry revision 19's codes that left ConstructOutsideManifest are graded as it is
        // (JSD-0083 decision D12): a format ceiling, a construct the lowering has no arm for and a
        // request this build cannot serve were graded unsupported under that code, and a
        // renumbering moves no verdict.
        if (first is not null && first.Code is SliceSourceDiagnosticCode.ConstructOutsideManifest
                or SliceSourceDiagnosticCode.BigIntWiderThanTheFormat
                or SliceSourceDiagnosticCode.ConstructTheLoweringHasNoArmFor
                or SliceSourceDiagnosticCode.CompileRequestNotServed)
        {
            return new Test262Outcome(
                relativePath,
                variant,
                Test262Verdict.Unsupported,
                first.ToString(),
                Test262Families.Of(first.Message));
        }

        // A MODULE'S EARLY ERRORS ARE DECLARED UNDER TWO PHASES AND BOTH REACH THE FRONT END. A
        // duplicate export name is a `parse` negative in some of the suite's tests and a
        // `resolution` one in others, because a specification early error and a link-time failure
        // are one thing to the source and two to the loader; this front end refuses both before an
        // artifact exists, so a refusal here satisfies either phase.
        if (negative is not null &&
            (string.Equals(negative.Phase, "parse", StringComparison.Ordinal) ||
                string.Equals(negative.Phase, "resolution", StringComparison.Ordinal)) &&
            string.Equals(negative.Type, "SyntaxError", StringComparison.Ordinal))
        {
            return new Test262Outcome(
                relativePath, variant, Test262Verdict.Passed,
                "refused at parse: " + (first is null ? "no diagnostic" : first.ToString()));
        }

        return new Test262Outcome(
            relativePath, variant, Test262Verdict.Failed,
            "the front end refused the source: " + (first is null ? "no diagnostic" : first.ToString()),
            Kind: Test262Failures.FrontEndRefused);
    }

    /// <summary>One variant that ran out of an allowance, with the dimension it ran out of.</summary>
    private static Test262Outcome Spent(
        string relativePath, string variant, VmDiagnostics diagnostics, string where) =>
        new(
            relativePath,
            variant,
            Test262Verdict.Exhausted,
            "the allowance was spent " + where,
            Family: string.Empty,
            Dimension: diagnostics.ExhaustedDimension.ToString());

    private static Test262Outcome Judge(
        VmRuntime runtime,
        byte[] artifact,
        List<JsScriptUnit> scripts,
        bool hasModules,
        string relativePath,
        string variant,
        Test262Negative? negative,
        HashSet<string> flags,
        List<string> printed,
        Test262Manifest manifest)
    {
        var descriptor = new VmArtifactDescriptor(
            JavaScriptProfile.Id,
            manifest.FormatVersion,
            manifest.Id,
            default,
            VmCallerIdentity.FromCanonicalIdentity(Caller));

        var verified = runtime.Verify(in descriptor, artifact, CancellationToken.None);

        if (verified.Outcome == VmOutcome.ResourceExhaustion)
        {
            return Spent(relativePath, variant, verified.Diagnostics, "verifying the artifact");
        }

        if (!verified.TryGetArtifact(out var handle))
        {
            // A COMPOSITION DECLINING A SURFACE IS AN ABSENCE AND NOT A DEFECT, and this is where
            // the two are told apart. Roadmap section 6 puts that refusal at verification, with an
            // invalid-artifact reason, precisely so it is distinguishable from a run-time refusal -
            // and a run that counted it as a failure would report `--decline` as an engine that had
            // broken rather than as the composition doing the job the identity exists for.
            if (verified.Diagnostics.ProfileDiagnosticCode ==
                (int)JavaScriptDiagnosticCode.SurfaceOutsideComposition)
            {
                return new Test262Outcome(
                    relativePath,
                    variant,
                    Test262Verdict.Unsupported,
                    $"the verifier refused an artifact declaring a declined surface: " +
                        $"{verified.Outcome}/{verified.Reason}",
                    manifest.DeclinedFamily);
            }

            // LINKING A MODULE GRAPH IS THIS PROFILE'S `resolution` PHASE, and a refusal there is
            // what a resolution-phase negative expects. The codes are the module ones alone: a
            // refusal for any other reason is still a failure of this engine and is scored as one.
            if (negative is not null &&
                string.Equals(negative.Phase, "resolution", StringComparison.Ordinal) &&
                verified.Diagnostics.ProfileDiagnosticCode is
                    >= (int)JavaScriptDiagnosticCode.ModuleRequestUnresolved and
                    <= (int)JavaScriptDiagnosticCode.ModuleExportCircular)
            {
                return new Test262Outcome(
                    relativePath, variant, Test262Verdict.Passed,
                    "refused at link: " + verified.Diagnostics.ProfileDiagnosticCode.ToString(
                        System.Globalization.CultureInfo.InvariantCulture));
            }

            return new Test262Outcome(
                relativePath, variant, Test262Verdict.Failed,
                $"the verifier refused an artifact this runner produced: {verified.Outcome}/" +
                    $"{verified.Reason} {verified.Diagnostics.ProfileDiagnosticCode.ToString(System.Globalization.CultureInfo.InvariantCulture)}",
                Kind: Test262Failures.VerifierRefused);
        }

        var instantiated = runtime.Instantiate(handle, CancellationToken.None);

        if (instantiated.Outcome == VmOutcome.ResourceExhaustion)
        {
            return Spent(relativePath, variant, instantiated.Diagnostics, "instantiating the artifact");
        }

        if (!instantiated.TryGetInstance(out var instance))
        {
            return new Test262Outcome(
                relativePath, variant, Test262Verdict.Failed,
                $"the artifact would not instantiate: {instantiated.Outcome}/{instantiated.Reason}",
                Kind: Test262Failures.WouldNotInstantiate);
        }

        // A MODULE GRAPH IS ONE MORE INVOCATION AFTER THE HARNESS SCRIPTS, and it is the test.
        // The harness files are Script sources sharing the module's realm, so they are invoked the
        // way they always were; what the extra turn asks for is the graph's root, which the linker
        // reaches the rest of the graph from.
        var invocations = scripts.Count + (hasModules ? 1 : 0);

        for (var index = 0; index < invocations; index++)
        {
            var name = index < scripts.Count ? scripts[index].Name : JsCompiler.ModuleEntry;

            var request = new VmInvocationRequest(
                new VmUtf8Text(System.Text.Encoding.UTF8.GetBytes(name)));

            var result = instance.Invoke(in request, CancellationToken.None);
            var isTest = index == invocations - 1;

            if (result.Outcome == VmOutcome.ResourceExhaustion)
            {
                return Spent(
                    relativePath,
                    variant,
                    result.Diagnostics,
                    isTest ? "running the test" : "running a harness file");
            }

            if (TryUncaught(in result, manifest, out var errorName, out var message))
            {
                if (!isTest)
                {
                    return new Test262Outcome(
                        relativePath, variant, Test262Verdict.Failed,
                        "a harness file threw: " + message,
                        Kind: Test262Failures.HarnessThrew(errorName));
                }

                if (negative is not null &&
                    string.Equals(negative.Phase, "runtime", StringComparison.Ordinal))
                {
                    return string.Equals(negative.Type, errorName, StringComparison.Ordinal)
                        ? new Test262Outcome(
                            relativePath, variant, Test262Verdict.Passed, "threw " + errorName)
                        : new Test262Outcome(
                            relativePath, variant, Test262Verdict.Failed,
                            "expected " + negative.Type + " and got " + message,
                            Kind: Test262Failures.NegativeWrongError(negative.Type, errorName));
                }

                if (negative is not null)
                {
                    return new Test262Outcome(
                        relativePath, variant, Test262Verdict.Failed,
                        "expected a " + negative.Phase + "-phase " + negative.Type +
                            " and it threw at run time: " + message,
                        Kind: Test262Failures.NegativeWrongPhase(negative.Phase));
                }

                return new Test262Outcome(
                    relativePath, variant, Test262Verdict.Failed, "uncaught " + message,
                    Kind: Test262Failures.Uncaught(errorName));
            }

            if (!Completed(in result, manifest))
            {
                return new Test262Outcome(
                    relativePath, variant, Test262Verdict.Failed,
                    $"the invocation answered {result.Outcome}/{result.Reason} and carried no payload",
                    Kind: Test262Failures.NoPayload);
            }
        }

        // THE JOBS ARE THE REST OF THE PROGRAM, AND AN ASYNCHRONOUS TEST HAS NOT FINISHED UNTIL
        // THEY HAVE RUN. test262's asynchronous tests call `$DONE` from a promise reaction, so the
        // line this runner reads its verdict off is printed by a JOB and not by the script; a run
        // that invoked the scripts and stopped saw no completion and reported the absence of a
        // queue, which stopped being true the day one was built. The drain point is the host's to
        // choose and this one chooses the same point the end-user host does: after the last script.
        if (manifest.UsesWideFrontEnd)
        {
            var drain = new VmInvocationRequest(
                new VmUtf8Text(System.Text.Encoding.UTF8.GetBytes(JavaScriptProfile.DrainEntryPoint)));

            var drained = instance.Invoke(in drain, CancellationToken.None);

            if (drained.Outcome == VmOutcome.ResourceExhaustion)
            {
                return Spent(relativePath, variant, drained.Diagnostics, "draining the job queue");
            }

            // A JOB THAT THREW IS THE PROGRAM THROWING, and it is reported as such rather than as a
            // missing completion: an unhandled rejection reaching the drain is what a test asserting
            // one is about, and calling it "printed no completion" would name the symptom.
            if (TryUncaught(in drained, manifest, out var jobError, out var thrown))
            {
                // A MODULE WHOSE EVALUATION REJECTS AFTER IT AWAITED threw at run time: the host
                // raises the entry graph's rejection from a job of its own, since nothing else
                // holds its evaluation's promise (JSeal I11-async), and that is the runtime error a
                // negative module test declares.
                if (negative is not null &&
                    flags.Contains("module") &&
                    string.Equals(negative.Phase, "runtime", StringComparison.Ordinal) &&
                    string.Equals(negative.Type, jobError, StringComparison.Ordinal))
                {
                    return new Test262Outcome(
                        relativePath, variant, Test262Verdict.Passed, "the evaluation rejected with " + jobError);
                }

                return new Test262Outcome(
                    relativePath, variant, Test262Verdict.Failed, "a job threw: " + thrown,
                    Kind: Test262Failures.JobThrew(jobError));
            }
        }

        if (negative is not null)
        {
            return new Test262Outcome(
                relativePath, variant, Test262Verdict.Failed,
                "expected a " + negative.Phase + "-phase " + negative.Type + " and nothing was thrown",
                Kind: Test262Failures.NegativeThrewNothing(negative.Phase, negative.Type));
        }

        if (flags.Contains("async"))
        {
            foreach (var line in printed)
            {
                if (string.Equals(line, AsyncComplete, StringComparison.Ordinal))
                {
                    return new Test262Outcome(
                        relativePath, variant, Test262Verdict.Passed, AsyncComplete);
                }

                if (line.StartsWith(AsyncFailure, StringComparison.Ordinal))
                {
                    return new Test262Outcome(
                        relativePath, variant, Test262Verdict.Failed, line,
                        Kind: Test262Failures.AsyncReported);
                }
            }

            return new Test262Outcome(
                relativePath, variant, Test262Verdict.Failed,
                "an asynchronous test printed no completion, and the job queue is drained",
                Kind: Test262Failures.AsyncSilent);
        }

        return new Test262Outcome(relativePath, variant, Test262Verdict.Passed, string.Empty);
    }

    /// <summary>The uncaught exception a result carries, in whichever manifest's payload shape.</summary>
    /// <remarks>
    /// <b>Two payload kinds because there are two manifests, and the projection is the profile's
    /// own.</b> A wide-surface fault carries a JavaScript error name; a slice fault carries one of
    /// the profile's fault kinds. Asking for the wrong one would answer "no payload" and report a
    /// thrown test as an invocation that carried nothing.
    /// </remarks>
    private static bool TryUncaught(
        in VmInvocationResult result,
        Test262Manifest manifest,
        out string errorName,
        out string message)
    {
        if (manifest.UsesWideFrontEnd)
        {
            if (JavaScriptProfile.TryGetUncaught(in result, out var uncaught))
            {
                errorName = uncaught.ErrorName;
                message = uncaught.Message;
                return true;
            }
        }
        else if (JavaScriptProfile.TryGetFault(in result, out var fault))
        {
            errorName = fault.Kind.ToString();
            message = fault.Kind + ": " + fault.Message;
            return true;
        }

        errorName = string.Empty;
        message = string.Empty;
        return false;
    }

    /// <summary>Whether the invocation produced this manifest's completion payload.</summary>
    private static bool Completed(in VmInvocationResult result, Test262Manifest manifest) =>
        manifest.UsesWideFrontEnd
            ? JavaScriptProfile.TryGetWideCompletion(in result, out _)
            : JavaScriptProfile.TryGetCompletion(in result, out _);

    private static bool TryHarness(
        string suiteRoot,
        string name,
        List<JsScriptUnit> scripts,
        SliceParseOptions options,
        out string failure)
    {
        var path = Path.Combine(
            suiteRoot, "harness", name.Replace('/', Path.DirectorySeparatorChar));

        if (!File.Exists(path))
        {
            failure = "no harness file at harness/" + name;
            return false;
        }

        scripts.Add(
            new JsScriptUnit(
                "harness" + scripts.Count.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ReadUtf8(path),
                options,
                ForceStrict: false));

        failure = string.Empty;
        return true;
    }

    /// <summary>Reads a file as UTF-8, with no byte-order mark and no line-ending translation.</summary>
    private static string ReadUtf8(string path)
    {
        var bytes = File.ReadAllBytes(path);
        var start = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF ? 3 : 0;
        return System.Text.Encoding.UTF8.GetString(bytes, start, bytes.Length - start);
    }

    /// <summary>
    /// The runtime options of one test - or of one agent it starts, which is built under the same
    /// manifest, ceilings and capabilities.
    /// </summary>
    internal static VmRuntimeCreationOptions Options(
        Test262Manifest manifest,
        ulong fuel,
        ulong wallClock,
        List<string> printed,
        VmAggregateBudget? aggregate = null)
    {
        var ceilings = ImmutableArray.CreateBuilder<VmCeilingSpec>();

        foreach (var dimension in VmBudgetDimensions.All)
        {
            // AN AGENT TAKES WHAT ITS TEST'S AGENTS HAVE LEFT, NOT AN ALLOWANCE OF ITS OWN (JSD-0042):
            // under the agents' aggregate every dimension it carries is adopted from the parent's
            // remaining, which is what makes the ceiling shared rather than multiplied.
            if (aggregate is not null && VmBudgetDimensions.CarriesAggregateScope(dimension))
            {
                ceilings.Add(VmCeilingSpec.AdoptParentRemaining(dimension));
                continue;
            }

            ceilings.Add(dimension switch
            {
                VmBudgetDimension.LiveRuntimes => VmCeilingSpec.AdoptParentRemaining(dimension),
                VmBudgetDimension.Fuel => VmCeilingSpec.Value(dimension, fuel),
                VmBudgetDimension.WallClock => VmCeilingSpec.Value(dimension, wallClock),
                _ => VmCeilingSpec.AdoptProfileDefault(dimension),
            });
        }

        var capabilities = ImmutableArray.CreateBuilder<VmCapabilityRegistration>();

        capabilities.Add(VmCapabilityRegistration.Value(
            JavaScriptProfile.WriteCapability,
            (VmBytes argument, out VmOpaqueRef result) =>
            {
                result = default;
                printed.Add(System.Text.Encoding.UTF8.GetString(argument.Span));
                return VmHostCallOutcome.Completed;
            }));

        // A HARNESS THAT REGISTERED NO ARTIFACT PROVIDER WAS MEASURING A COMPOSITION NOBODY SHIPS.
        // The suite reaches `eval` in hundreds of cases, not to test `eval` but because it is how a
        // test builds a program whose early error it wants to observe. Every one of those answered
        // `HostFailure/ProviderNotRegistered`, and the harness scored it a FAILURE OF THE ENGINE —
        // a fact about this file's own wiring, reported as a fact about the language surface.
        //
        // It answers at the manifest and format version the run is taken under, so a slice-mode run
        // cannot be handed wide-mode bytes through a door the guest opened - and it compiles with
        // the run's own request, so a native run's `eval` is answered in the native form.
        capabilities.Add(VmCapabilityRegistration.ArtifactProvider(
            JavaScriptProfile.SourceProviderCapability,
            new SourceProvider(manifest.Id, manifest.FormatVersion, manifest.CompileRequest, manifest.Contained)));

        // THIS HARNESS ADMITS THE MODULE SURFACE, and registering the resolver is how it answers
        // the one question that surface asks. The rule is the suite's own convention: a module
        // test's dependencies are files beside it, named by a relative specifier.
        capabilities.Add(VmCapabilityRegistration.Value(
            JavaScriptProfile.ResolveCapability,
            (VmBytes argument, out VmOpaqueRef result) =>
            {
                result = default;

                return Test262Modules.Confirms(argument.Span)
                    ? VmHostCallOutcome.Completed
                    : VmHostCallOutcome.Refused;
            }));

        // THE PERMISSION FOR `$262`, AND IT CARRIES NO TRAFFIC. The profile asks `IsBound` once, at
        // instantiation, and installs `Test262Host` only when the catalog's descriptor carries it
        // as well - which it does exactly when the run loads the suite's harness. The handler is
        // never invoked.
        if (manifest.LoadsHarness)
        {
            capabilities.Add(VmCapabilityRegistration.Value(
                JavaScriptProfile.HostSurfaceCapability,
                (VmBytes argument, out VmOpaqueRef result) =>
                {
                    result = default;
                    return VmHostCallOutcome.Completed;
                }));
        }

        return new VmRuntimeCreationOptions(
            aggregateBudget: aggregate,
            ceilings: ceilings.ToImmutable(),
            maxSuspendedResidency: TimeSpan.FromMinutes(1),
            maxLiveSuspendedOperations: 1,
            guestLoadBounds: VmGuestLoadBoundsSpec.AdoptProfileMaxima,
            externalSuspension: VmExternalSuspensionMode.Disabled,
            capabilities: capabilities.ToImmutable());
    }
}
