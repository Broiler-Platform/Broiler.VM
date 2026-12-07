// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   6
// Annotated:        6/6
// Exempt:           0
// Human-reviewed:   0/6
// IP risk:          None
// Security risk:    High
// Criteria:         3/3
// Resource impact:  2/10 max
// Unverified:       6
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.JavaScript.Compiler;

/// <summary>What one census run found in one body of JavaScript.</summary>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=3D1168
// Broiler-Human:        PENDING
public sealed record SliceCensus(
    int FilesRead,
    int FilesParsed,
    int FilesCompiled,
    int FilesThatFaulted,
    System.Collections.Generic.IReadOnlyDictionary<SliceConstructKind, int> Occurrences,
    System.Collections.Generic.IReadOnlyDictionary<SliceConstructKind, int> Files,
    System.Collections.Generic.IReadOnlyDictionary<SliceSourceDiagnosticCode, int> ParseFailures);

/// <summary>
/// Counts what real JavaScript is made of, so a manifest decision is a measurement.
/// </summary>
/// <remarks>
/// <para>
/// <b>This exists because the roadmap's remaining scope is decided by guesses otherwise.</b>
/// JS-4 buys an object model, JS-5 an executor with calls, JS-6 a standard library, and the order
/// and the size of each is currently argued from what a JavaScript engine is usually assumed to
/// need. A parser that can read the language can instead answer what a named body of code
/// actually contains, ranked, and the ranking is a fact a plan can be held to.
/// </para>
/// <para>
/// <b>It counts two things per construct, and the second is the one that ranks honestly.</b>
/// Occurrences say how often a construct appears, which one enormous generated file can dominate.
/// File counts say how many files could not be compiled without it, which is what "this manifest
/// needs it" means. A tool reporting only the first would rank a minified bundle's comma operators
/// above every object literal in the corpus.
/// </para>
/// <para>
/// <b>It reads nothing but the text it is given.</b> No suite metadata, no harness protocol, no
/// network: this is a census of source, and the conformance oracle roadmap section 14 specifies is
/// a different instrument with a pinned revision, a self-check and a ratchet, none of which this
/// has or claims.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=C0354E
// Broiler-Falsified-If: a construct present in a source is not counted, or a count includes a construct the source does not contain
// Broiler-Human:        PENDING
public static class SliceConstructCensus
{
    /// <summary>The options a census parses under.</summary>
    /// <remarks>
    /// The largest bound the parser can honour, because a census wants to read the file rather
    /// than to enforce the slice's own conservative default - and a file the bound refuses is
    /// reported as a parse failure rather than silently counted as empty.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=C01EB6
    // Broiler-Human:        PENDING
    public static SliceParseOptions Options => new(
        SliceGoal.Script,
        allowTopLevelAwait: true,
        SliceParseOptions.MaximumSupportedNestingDepth);

    /// <summary>Reads every source in <paramref name="sources"/> and counts what they contain.</summary>
    /// <remarks>
    /// <b>The census runs on the stack this component declares for compilation</b>, as
    /// <c>SliceSourceCompiler.Compile</c> and <c>JsCompiler</c>'s entry points do (rule N19,
    /// JSD-0080 decision D16). It tokenizes, parses and walks every source it is given, and until
    /// 2026-11-01 it did so on whatever stack its caller had, so the nesting bound its options admit
    /// meant a different thing on every host, and a source deep enough for a small caller's stack ended
    /// the process. Rule N19's test named it as the one known gap when its entry-point clause was
    /// widened at SJL-13's tools commit (2026-10-27); routing it is a product change of its own, before
    /// SJL-13's step 1. What the census counts, and in which order, is unchanged: the work is the same
    /// work, on another thread, and whatever it raises reaches the caller as before.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=D6A3DE
    // Broiler-Falsified-If: a source that parses contributes no counts, or a source that does not parse is counted as containing nothing
    // Broiler-Human:        PENDING
    public static SliceCensus Take(System.Collections.Generic.IEnumerable<string> sources)
    {
        System.ArgumentNullException.ThrowIfNull(sources);

        return CompilationStack.Run(() => TakeOnTheDeclaredStack(sources));
    }

    /// <summary>The census itself, on the stack <see cref="CompilationStack"/> declared.</summary>
    /// <remarks>
    /// Split from its entry point rather than wrapped in place, as <c>SliceSourceCompiler</c>'s
    /// compilation is, so one thread serves the whole census: every source below is tokenized, parsed
    /// and walked on it, each from the same frame.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=2F2224
    // Broiler-Falsified-If: a source is tokenized, parsed or walked on the caller's stack rather than the declared one
    // Broiler-Human:        PENDING
    private static SliceCensus TakeOnTheDeclaredStack(System.Collections.Generic.IEnumerable<string> sources)
    {
        var occurrences = new System.Collections.Generic.Dictionary<SliceConstructKind, int>();
        var files = new System.Collections.Generic.Dictionary<SliceConstructKind, int>();
        var failures = new System.Collections.Generic.Dictionary<SliceSourceDiagnosticCode, int>();
        var read = 0;
        var parsed = 0;
        var compiled = 0;
        var faulted = 0;

        foreach (var source in sources)
        {
            read++;

            try
            {
                // (Revised 2026-12-04, at SJL-15.4's window 2, row SL5: the census reads the library's parse, model off,
                // through the slice path's parse entry, on the stack CompilationStack declared (rule N19); a refused file
                // is counted under the library's first refusal as this family's registry maps it, and a parsed file's
                // constructs by the slice static semantics' fixed map over the shared tree. It read the slice
                // tokenizer's and the slice parser's answers and walked the slice parser's tree, which window 2 deletes.)
                var unit = JsFrontend.ParseSlice(source, Options, model: false);

                if (unit.Refusal is not null || unit.Tree is null)
                {
                    Bump(failures, unit.Refusal!.Code);
                    continue;
                }

                parsed++;

                var (counted, here) = SliceModelSemantics.Census(unit.Tree, unit.Tokens);

                foreach (var (kind, count) in counted)
                {
                    occurrences[kind] = occurrences.TryGetValue(kind, out var total) ? total + count : count;
                }

                foreach (var kind in here)
                {
                    Bump(files, kind);
                }

                // A file with no construct outside the manifest is a file this profile could compile
                // today, which is the census's headline number and is usually zero.
                if (here.Count == 0)
                {
                    compiled++;
                }
            }
            catch (System.Exception)
            {
                // A FAULT IS COUNTED AND NEVER SWALLOWED. The front end's contract is that it
                // refuses rather than throws, so an exception escaping it is a defect in the front
                // end and not a property of the source - but a census that died on the first one
                // measured nothing at all, which is how a lone surrogate in one test262 file cost
                // a whole run. It is counted here and reported beside the totals so the number is
                // visible; it is not turned into a parse failure, because those are two different
                // things and only one of them is a bug in this component.
                faulted++;
            }
        }

        return new SliceCensus(read, parsed, compiled, faulted, occurrences, files, failures);
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=4F09C6
    // Broiler-Human:        PENDING
    private static void Bump<T>(System.Collections.Generic.Dictionary<T, int> into, T key)
        where T : notnull =>
        into[key] = into.TryGetValue(key, out var count) ? count + 1 : 1;
}
