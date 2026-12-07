using Broiler.VM.Profile.JavaScript.Compiler;

namespace Broiler.VM.Composition.JavaScript.SliceCompiler;

/// <summary>
/// The claims about the front end that no artifact can carry.
/// </summary>
/// <remarks>
/// <para>
/// <b>They live here because a refused source has no bytes.</b> The retained corpus is a set of
/// artifacts and a replay compares what a runtime answered about each; a source the front end
/// refused produced no artifact, so there is nothing for a replay to read and the execution-only
/// image - which carries no front end at all - could not judge one if there were. Every claim
/// below is about source, so every claim below belongs to the composition whose closure carries a
/// compiler.
/// </para>
/// <para>
/// <b>What is NOT here is anything about execution.</b> The compiled programs go into the retained
/// corpus and are judged by the execution-only root's replay, unchanged - which keeps the rule
/// that the producer writes bytes and expectations and judges neither.
/// </para>
/// </remarks>
internal static class SourceFrontEndChecks
{
    internal static IEnumerable<(string Name, bool Passed, string Detail)> Run()
    {
        yield return EverySourceTheManifestAdmitsCompiles();
        yield return EverySourceTheManifestExcludesIsRefusedByName();
        yield return EveryModuleEarlyErrorIsRefusedByName();
        yield return EveryRefusedRequestIsRetainedAsTheProducerWritesIt();
        yield return TheLoweringIsDeterministic();

        // THE WIDE FRONT END'S HALF OF THE SAME CLAIM, beside the slice one's (stage JSB-1, SJL-12.6
        // item 3): its own file, because it reads the artifacts it compares.
        foreach (var row in WideLoweringChecks.Run())
        {
            yield return row;
        }

        yield return TwoGoalsInOneProcessDoNotReachEachOther();
        yield return DeepNestingIsRefusedRatherThanSurvived();

        // THE WIDE PATH'S HALVES OF THE TWO ROWS ABOVE (SJL-13's tools commit, JSD-0083 decision D23):
        // their own file, because they compile through JsCompiler rather than the slice front end.
        foreach (var row in WideFrontEndChecks.Run())
        {
            yield return row;
        }

        // (Removed 2026-12-05, at SJL-15.4's window-2 deletion commit, with SliceTokenizer, its subject: the row "the
        // shared and slice tokenizers agree on the slice path's inputs" is deleted with TokenizerAgreementChecks.cs,
        // replacement none, as bundle sjl-15-001's README lists it under the owner's answer 40c of 2026-12-03; the slice
        // path's tokens are the shared library's. The lines read: "// THE TWO TOKENIZERS' AGREEMENT ON THE SLICE PATH'S
        // INPUTS (SJL-13's step 1, JSD-0083 decision D21; // bundle sjl-13-001's part F): its own file, because it reads
        // the shared library's token stream. foreach (var row in TokenizerAgreementChecks.Run()) { yield return row; }")

        yield return AnEarlyErrorNeverProducesBytes();
        yield return TheSourceFuzzGuidanceLoopIsWired();
        yield return EveryLineTerminatorInsideALiteralIsCountedOnce();
        yield return ASourceNameReachesTheDiagnosticsAndNothingElse();
        yield return AModuleCompiledWithoutTopLevelAwaitRefusesIt();
        yield return TheConstantPoolCeilingIsRefusedWhereItIsMet();
    }

    /// <summary>
    /// A program needing more distinct constants than the format holds is refused once, naming the
    /// ceiling and the place it was met, and a program just under it compiles.
    /// </summary>
    /// <remarks>
    /// The parity roadmap's JSP-10 asks for each artifact-format ceiling to be raised or refused with
    /// a diagnostic that names the ceiling and carries a source location. Until 2026-09-29 this one
    /// was refused as "the constant pool is full" at 0:0, once per constant past it. A program that
    /// reaches it is too large to retain as a file, so it is written here: one distinct number per
    /// statement, one statement per line, so the line the refusal names says how many constants the
    /// program had asked for when it met the ceiling.
    /// </remarks>
    private static (string, bool, string) TheConstantPoolCeilingIsRefusedWhereItIsMet()
    {
        static string Program(int statements)
        {
            var text = new System.Text.StringBuilder("var a;\n");

            for (var index = 0; index < statements; index++)
            {
                text.Append("a = ").Append(index.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append(".5;\n");
            }

            return text.ToString();
        }

        var failed = new List<string>();
        var past = JsCompiler.Compile([new JsScriptUnit("main", Program(70_000), SliceParseOptions.Script)]);
        var ceiling = past.Diagnostics.Where(static d => d.Code == SliceSourceDiagnosticCode.TooManyConstants).ToArray();

        if (past.Succeeded || past.Artifact is not null || ceiling.Length != 1 || past.Diagnostics.Count != 1)
        {
            failed.Add("past the ceiling, the refusals were: " + string.Join(" | ", past.Diagnostics.Take(3)));
        }
        else if (ceiling[0].Line < 60_000 || ceiling[0].Column < 1 ||
                 !ceiling[0].Message.Contains("65,535", StringComparison.Ordinal))
        {
            failed.Add("the refusal does not name the ceiling where it was met: " + ceiling[0]);
        }

        var under = JsCompiler.Compile([new JsScriptUnit("main", Program(60_000), SliceParseOptions.Script)]);

        if (!under.Succeeded)
        {
            failed.Add("60,000 distinct constants were refused: " + string.Join(" | ", under.Diagnostics.Take(3)));
        }

        return (
            "the constant pool's ceiling is refused once, naming it and where it was met",
            failed.Count == 0,
            failed.Count == 0
                ? $"70,000 distinct constants refused once, at line {ceiling[0].Line} column {ceiling[0].Column}, naming 65,535; 60,000 compiled"
                : string.Join("; ", failed));
    }

    /// <summary>
    /// A module compiled with <c>AllowTopLevelAwait</c> false refuses a top-level <c>await</c> with
    /// the diagnostic a non-async function of a module gets, and one compiled with it true does not
    /// (JSeal I11-upstream, JSD-0024 section 20).
    /// </summary>
    /// <remarks>
    /// <b>Both halves, and the async function inside as a control</b>: a front end that ignored the
    /// switch passes the second half, and one that turned <c>await</c> off everywhere refuses the
    /// control.
    /// </remarks>
    private static (string, bool, string) AModuleCompiledWithoutTopLevelAwaitRefusesIt()
    {
        var without = new SliceParseOptions(SliceGoal.Module, allowTopLevelAwait: false, maximumNestingDepth: 64);
        var failed = new List<string>();

        JsCompilation Module(string text, SliceParseOptions options) =>
            JsCompiler.Compile([], [new JsModuleUnit("mem:/m", text, options, [])], new JsCompileRequest());

        static string First(JsCompilation compiled) =>
            compiled.Succeeded || compiled.Diagnostics.Count == 0
                ? "bytes"
                : compiled.Diagnostics[0].Code + ":" + compiled.Diagnostics[0].Message;

        // EACH CONSTRUCT AT THE TOP LEVEL, BESIDE THE SAME CONSTRUCT IN A NON-ASYNC FUNCTION OF A
        // MODULE: the second is the refusal the front end already had, and the first must be it.
        foreach (var construct in new[] { "await null;", "for await (const v of []) {}", "await using r = null;" })
        {
            var text = construct + " export const x = 1;";
            var refused = Module(text, without);
            var existing = Module("function f() { " + construct + " } export const x = 1;", without);

            if (refused.Succeeded || refused.Artifact is not null || existing.Succeeded ||
                refused.Diagnostics[0].Code != existing.Diagnostics[0].Code ||
                refused.Diagnostics[0].Message != existing.Diagnostics[0].Message)
            {
                failed.Add("without, `" + text + "` answered " + First(refused) +
                    " where the same construct in a function answers " + First(existing));
            }

            var admitted = Module(text, SliceParseOptions.Module);

            if (!admitted.Succeeded)
            {
                failed.Add("with, `" + text + "` was refused: " + string.Join(" | ", admitted.Diagnostics));
            }
        }

        var control = Module("export async function f() { await null; } export const x = 1;", without);

        if (!control.Succeeded)
        {
            failed.Add("an async function inside was refused: " + string.Join(" | ", control.Diagnostics));
        }

        return (
            "a module compiled without top-level await refuses it by name, and one compiled with it does not",
            failed.Count == 0,
            failed.Count == 0
                ? "await, for await and await using at the top level refused without it with the diagnostic the same construct gets in a non-async function, and compiled with it; an async function inside compiled either way"
                : string.Join("; ", failed));
    }

    /// <summary>
    /// A unit's source name is carried by every diagnostic that unit is refused with, and by
    /// nothing else: not by another unit's refusal, and not by a byte of any artifact.
    /// </summary>
    /// <remarks>
    /// <b>Both halves, because the second is what makes the first safe to add.</b> A name that
    /// changed the bytes would make a label an input to what runs; one that reached another unit's
    /// refusal would attribute an error to the wrong text.
    /// </remarks>
    private static (string, bool, string) ASourceNameReachesTheDiagnosticsAndNothingElse()
    {
        var failed = new List<string>();

        var named = JsCompiler.Compile(
            [new JsScriptUnit("main", "1;\nvar x = ;", SliceParseOptions.Script) { SourceName = "page.js" }]);

        if (named.Succeeded || named.Diagnostics.Count == 0 ||
            named.Diagnostics.Any(d => d.SourceName != "page.js") ||
            named.Diagnostics[0].Line != 2 ||
            !named.Diagnostics[0].ToString().Contains(" at page.js:2:9: ", StringComparison.Ordinal))
        {
            failed.Add("a parse refusal: " + string.Join(" | ", named.Diagnostics));
        }

        var semantic = JsCompiler.Compile(
            [new JsScriptUnit("main", "let a; let a;", SliceParseOptions.Script, ForceStrict: true) { SourceName = "strict.js" }]);

        if (semantic.Succeeded || semantic.Diagnostics.Count == 0 ||
            semantic.Diagnostics[0].SourceName != "strict.js" || semantic.Diagnostics[0].Line != 1)
        {
            failed.Add("a static-semantics refusal: " + string.Join(" | ", semantic.Diagnostics));
        }

        var second = JsCompiler.Compile(
            [
                new JsScriptUnit("first", "var ok = 1;", SliceParseOptions.Script) { SourceName = "first.js" },
                new JsScriptUnit("second", "var x = ;", SliceParseOptions.Script) { SourceName = "second.js" },
            ]);

        if (second.Succeeded || second.Diagnostics.Count == 0 ||
            second.Diagnostics.Any(d => d.SourceName != "second.js"))
        {
            failed.Add("the second of two units: " + string.Join(" | ", second.Diagnostics));
        }

        // (Revised 2026-11-09, later that day, at SJL-13.3's step 1, with JSD-0083's note of that day on decision D11,
        // "One true text per code": the unnamed form's text is the one text of the library's shared code JSE9108; code
        // and place are unchanged. The pinned form read "2101:UnexpectedToken at 1:9: `;` begins no expression".)
        // (Revised 2026-11-09, later that day, at the review of SJL-13.3's step 1: JSE9108's one text is reworded so
        // that it also reads as a sentence where the token is the end of the source; code and place are unchanged. The
        // pinned form read "2101:UnexpectedToken at 1:9: no production admits `;` where it stands".)
        var unnamed = JsCompiler.Compile("var x = ;", SliceParseOptions.Script);

        if (unnamed.Diagnostics.Count == 0 || unnamed.Diagnostics[0].SourceName.Length != 0 ||
            unnamed.Diagnostics[0].ToString() != "2101:UnexpectedToken at 1:9: the grammar admits no `;` at this point")
        {
            failed.Add("an unnamed unit: " + string.Join(" | ", unnamed.Diagnostics));
        }

        const string Program = "var t = `a\\\nb`; function f(s) { return s.raw[0]; } f`c`;";
        var plain = JsCompiler.Compile([new JsScriptUnit("main", Program, SliceParseOptions.Script)]);
        var labelled = JsCompiler.Compile(
            [new JsScriptUnit("main", Program, SliceParseOptions.Script) { SourceName = "labelled.js" }]);

        if (plain.Artifact is null || labelled.Artifact is null ||
            !plain.Artifact.AsSpan().SequenceEqual(labelled.Artifact))
        {
            failed.Add("a name changed the artifact's bytes");
        }

        var cleared = new JsScriptUnit("main", "1;", SliceParseOptions.Script) { SourceName = null! };

        if (cleared.SourceName.Length != 0)
        {
            failed.Add("a null name was kept as null");
        }

        return (
            "a source name reaches its unit's diagnostics and nothing else",
            failed.Count == 0,
            failed.Count == 0
                ? "parse and static-semantics refusals named, a second unit's refusal named by its own unit, the unnamed form unchanged, the bytes identical"
                : string.Join("; ", failed));
    }

    /// <summary>
    /// A line terminator inside a string or template literal moves every later diagnostic down one
    /// line, and a separator inside a string literal is part of the string.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Positions are what an embedder attributes a syntax error by</b>, so a terminator the
    /// front end skipped without counting names the line above the one the error is on. Each
    /// case puts one terminator in a literal and the error on the line after it; CR, CRLF, U+2028
    /// and U+2029 are here because only a string written in C# can hold all of them.
    /// </para>
    /// <para>
    /// U+2028 and U+2029 are string characters since ES2019 and still line terminators, so they
    /// are counted where they stand, as a lone CR in a template is.
    /// </para>
    /// </remarks>
    private static (string, bool, string) EveryLineTerminatorInsideALiteralIsCountedOnce()
    {
        (string Name, string Source, string At)[] cases =
        [
            ("template continuation LF", "`a\\\nb`;\nvar x = ;", "3:9"),
            ("template continuation CR", "`a\\\rb`;\nvar x = ;", "3:9"),
            ("template continuation CRLF", "`a\\\r\nb`;\nvar x = ;", "3:9"),
            ("template continuation LS", "`a\\\u2028b`;\nvar x = ;", "3:9"),
            ("template continuation PS", "`a\\\u2029b`;\nvar x = ;", "3:9"),
            ("String.raw continuation", "String.raw`a\\\nb`;\nvar x = ;", "3:9"),
            ("two continuations", "`a\\\n\\\nb`;\nvar x = ;", "4:9"),
            ("string continuation in a substitution", "`${'a\\\nb'}`;\nvar x = ;", "3:9"),
            ("template continuation in a substitution", "`${`a\\\nb`}`;\nvar x = ;", "3:9"),
            ("string continuation", "'a\\\nb';\nvar x = ;", "3:9"),
            ("plain template line", "`a\nb`;\nvar x = ;", "3:9"),
            ("LS in a string", "'a\u2028b';\nvar x = ;", "3:9"),
            ("PS in a string", "\"a\u2029b\";\nvar x = ;", "3:9"),
            ("LS in a string in a substitution", "`${'a\u2028b'}`;\nvar x = ;", "3:9"),
            ("LS then an error on the same line", "'a\u2028b'; var x = ;", "2:13"),
            ("a string still ends at LF", "'a\nb';", "1:1"),
            ("a string still ends at CR", "'a\rb';", "1:1"),
        ];

        var failed = new List<string>();

        foreach (var (name, source, at) in cases)
        {
            var compiled = JsCompiler.Compile(source, SliceParseOptions.Script);
            var answered = compiled.Diagnostics.Count == 0
                ? "no diagnostic"
                : $"{compiled.Diagnostics[0].Line}:{compiled.Diagnostics[0].Column}";

            if (!string.Equals(answered, at, StringComparison.Ordinal))
            {
                failed.Add($"{name}: wanted {at}, got {answered}");
            }
        }

        (string Name, string Source)[] admitted =
        [
            ("LS in a string", "var s = 'a\u2028b';"),
            ("PS in a string", "var s = \"a\u2029b\";"),
            ("LS in a string in a substitution", "var s = `${'a\u2028b'}`;"),
        ];

        foreach (var (name, source) in admitted)
        {
            var compiled = JsCompiler.Compile(source, SliceParseOptions.Script);

            if (!compiled.Succeeded)
            {
                failed.Add(
                    $"{name}: refused as " +
                    (compiled.Diagnostics.Count == 0 ? "nothing" : compiled.Diagnostics[0].ToString()));
            }
        }

        return (
            "every line terminator inside a literal is counted once, and a separator is a string character",
            failed.Count == 0,
            failed.Count == 0
                ? $"{cases.Length} positions and {admitted.Length} admissions as the language counts them"
                : string.Join("; ", failed));
    }

    /// <summary>
    /// The source session's guidance loop keeps a new answer and refuses a repeat.
    /// </summary>
    /// <remarks>
    /// <b>Here as well as at the start of every session, so a publish that never fuzzes still
    /// carries it.</b> Whether a session's seed set grows is a fact about the corpus it started
    /// from as much as about the mutator, so growth cannot be what fails; the mechanism can, and
    /// this is where a publish asserts it.
    /// </remarks>
    private static (string, bool, string) TheSourceFuzzGuidanceLoopIsWired()
    {
        var (wired, detail) = SourceFuzzing.GuidanceLoopIsWired();
        return ("the source fuzz guidance loop keeps a new answer and refuses a repeat", wired, detail);
    }

    /// <summary>
    /// Every refused request is retained as the corpus producer writes it: each unit file and the
    /// <c>.request</c> file beside <c>source.manifest</c> hold, byte for byte, what
    /// <see cref="RefusedRequest.Files"/> gives, and the manifest holds the entry's row with that
    /// request file's SHA-256 and the code the entry is answered with, and no other <c>request</c> row.
    /// </summary>
    /// <remarks>
    /// <b>Added 2026-11-04, in a later commit of SJL-13's second tools commit, before any run.</b>
    /// Rule N7 and the mapping checker's check E13 read the code an entry is answered with from the
    /// manifest, and the row above compiles <see cref="RefusedRequests.All"/> from code; the producer
    /// that writes one from the other runs only under <c>--write</c>. Without this row the three could
    /// drift apart and every check still pass, and step 1's registry commit, which renumbers the
    /// entries' answers, changes all three. The corpus is found as the wide lowering's row finds the
    /// retained corpora: in the first directory above this process's own, or above the current one,
    /// that holds it.
    /// </remarks>
    private static (string, bool, string) EveryRefusedRequestIsRetainedAsTheProducerWritesIt()
    {
        const string Name = "every refused request is retained as the corpus producer writes it";
        var directory = SourceCorpusDirectory();

        if (directory is null)
        {
            return (
                Name,
                false,
                "no directory above this process's or the current one holds src/tests/corpus/js-1/source/source.manifest");
        }

        var failed = new List<string>();
        var refused = Path.Combine(directory, "refused");
        var rows = File.ReadAllText(Path.Combine(directory, "source.manifest"))
            .Split('\n')
            .Select(static line => line.TrimEnd('\r'))
            .Where(static line => line.StartsWith("refused|", StringComparison.Ordinal) &&
                line.EndsWith("|request", StringComparison.Ordinal))
            .ToArray();
        var written = new HashSet<string>(StringComparer.Ordinal);
        var fileCount = 0;

        foreach (var request in RefusedRequests.All)
        {
            var files = request.Files(Program.Normalise);

            foreach (var (file, text) in files)
            {
                fileCount++;
                var path = Path.Combine(refused, file);

                if (!File.Exists(path))
                {
                    failed.Add($"{request.Name}: {file} is not retained beside the manifest");
                }
                else if (!File.ReadAllBytes(path).AsSpan().SequenceEqual(System.Text.Encoding.UTF8.GetBytes(text)))
                {
                    failed.Add($"{request.Name}: the retained {file} differs from what the producer writes");
                }
            }

            var row = RefusedRequest.ManifestRow(request.Name, files[^1].Text, request.Code);
            written.Add(row);

            if (!rows.Contains(row, StringComparer.Ordinal))
            {
                failed.Add($"{request.Name}: source.manifest holds no row {row}");
            }
        }

        foreach (var row in rows.Where(row => !written.Contains(row)))
        {
            failed.Add($"source.manifest's row {row} is not one the producer writes from RefusedRequests");
        }

        return (
            Name,
            failed.Count == 0,
            failed.Count == 0
                ? $"{written.Count} requests: {fileCount} files and {written.Count} manifest rows, each as the producer writes it"
                : string.Join("; ", failed));
    }

    /// <summary>
    /// The retained source corpus's directory, from the first directory above this process's own or
    /// above the current one that holds its manifest, or <see langword="null"/> where none does.
    /// </summary>
    private static string? SourceCorpusDirectory()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Environment.CurrentDirectory })
        {
            for (var directory = new DirectoryInfo(start); directory is not null; directory = directory.Parent)
            {
                var candidate = Path.Combine(directory.FullName, "src", "tests", "corpus", "js-1", "source");

                if (File.Exists(Path.Combine(candidate, "source.manifest")))
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Every module-goal early error, and every refused request, is refused by the wide front end,
    /// with its own code.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A separate check from the one below rather than an extension of it, because the compiler
    /// differs: these sources are put to the wide front end, which is the only one with a module
    /// goal, and the two lists would otherwise be one list whose rows go to two compilers.
    /// </para>
    /// <para>
    /// <b>The refused requests joined it on 2026-11-04</b>, at SJL-13's second tools commit, on the
    /// owner's decision of that day on registry revision 19: sources of the retained corpus refused
    /// only under a compile request or as more than one unit (<see cref="RefusedRequests"/>), each
    /// compiled as a host compiles it, every unit under the request. Each is also compiled as a
    /// single text would be, its first unit alone under the default request, and that compilation
    /// must not be refused with the entry's code: a request or a unit the entry carries for nothing
    /// would make it a case of something else. The row read "every module-goal early error is
    /// refused with its own code" until then. In a later commit of the same change, before any run,
    /// the first unit is also compiled alone under the entry's own manifest in the default form,
    /// which must not reach the entry's code either: an entry whose request names both a manifest
    /// and a form is then a case of the pair, not of the manifest.
    /// </para>
    /// </remarks>
    private static (string, bool, string) EveryModuleEarlyErrorIsRefusedByName()
    {
        var failed = new List<string>();

        foreach (var program in SliceSourcePrograms.RefusedModules)
        {
            var compiled = program.Options.Goal == SliceGoal.Module
                ? JsCompiler.Compile(
                    [],
                    [new JsModuleUnit("retained", program.Source, program.Options) { Type = program.ModuleType }])
                : JsCompiler.Compile(program.Source, program.Options);

            if (compiled.Succeeded)
            {
                failed.Add($"{program.Name}: compiled, and should not have");
                continue;
            }

            if (!compiled.Diagnostics.Any(diagnostic => diagnostic.Code == program.Code))
            {
                failed.Add(
                    $"{program.Name}: expected {program.Code} and got " +
                    string.Join(", ", compiled.Diagnostics.Select(diagnostic => diagnostic.Code)));
            }
        }

        var requests = RefusedRequests.All;

        foreach (var request in requests)
        {
            var compiled = request.Compile();

            if (compiled.Succeeded)
            {
                failed.Add($"{request.Name}: compiled under its request, and should not have");
            }
            else if (!compiled.Diagnostics.Any(diagnostic => diagnostic.Code == request.Code))
            {
                failed.Add(
                    $"{request.Name}: expected {request.Code} and got " +
                    string.Join(", ", compiled.Diagnostics.Select(diagnostic => diagnostic.Code)));
            }

            var alone = request.CompileFirstUnitAlone();

            if (alone.Diagnostics.Any(diagnostic => diagnostic.Code == request.Code))
            {
                failed.Add(
                    $"{request.Name}: its first unit alone, under the default request, is refused with " +
                    $"{request.Code} too, so the request and the units it carries reach nothing");
            }

            var underItsManifest = request.CompileFirstUnitUnderItsManifest();

            if (underItsManifest.Diagnostics.Any(diagnostic => diagnostic.Code == request.Code))
            {
                failed.Add(
                    $"{request.Name}: its first unit alone, under its own manifest {request.Request.Manifest} " +
                    $"in the default form, is refused with {request.Code} too, so the entry is a case of its " +
                    "manifest and not of the request it carries");
            }
        }

        return (
            "every module-goal early error and refused request is refused with its own code",
            failed.Count == 0,
            failed.Count == 0
                ? $"{SliceSourcePrograms.RefusedModules.Length} sources and {requests.Length} requests, each refused by name"
                : string.Join("; ", failed));
    }

    /// <summary>Every accepted source compiles to an artifact.</summary>
    /// <remarks>
    /// It asserts compilation and not the answer. What each program runs to is recorded in the
    /// corpus manifest and judged by the replay, which is a different image on a different run -
    /// a producer that checked its own output's answers would be the verifier-with-a-schedule this
    /// component keeps refusing to build.
    /// </remarks>
    private static (string, bool, string) EverySourceTheManifestAdmitsCompiles()
    {
        var failed = new List<string>();

        foreach (var program in SliceSourcePrograms.Accepted)
        {
            var compiled = SliceSourceCompiler.Compile(program.Source);

            if (!compiled.Succeeded)
            {
                failed.Add(
                    $"{program.Name}: {(compiled.Diagnostics.Count > 0 ? compiled.Diagnostics[0].ToString() : "no artifact and no diagnostic")}");
            }
        }

        return (
            "every source the manifest admits compiles",
            failed.Count == 0,
            failed.Count == 0
                ? $"{SliceSourcePrograms.Accepted.Length} sources compiled"
                : string.Join("; ", failed));
    }

    /// <summary>
    /// Every refused source is refused, <b>with the code recorded beside it</b>.
    /// </summary>
    /// <remarks>
    /// The code and not merely the refusal. A front end that answered every bad program with one
    /// code would pass a check that only asked whether it refused, and would tell a caller
    /// nothing about which of two dozen different things went wrong.
    /// </remarks>
    private static (string, bool, string) EverySourceTheManifestExcludesIsRefusedByName()
    {
        var failed = new List<string>();

        foreach (var program in SliceSourcePrograms.Refused)
        {
            var compiled = SliceSourceCompiler.Compile(program.Source, program.Options);

            if (compiled.Succeeded)
            {
                failed.Add($"{program.Name}: compiled, and should not have");
                continue;
            }

            var codes = compiled.Diagnostics.Select(d => d.Code).ToArray();

            if (Array.IndexOf(codes, program.Code) < 0)
            {
                failed.Add(
                    $"{program.Name}: wanted {program.Code}, got " +
                    string.Join(",", codes.Select(c => c.ToString())));
            }
        }

        return (
            "every source the manifest excludes is refused by name",
            failed.Count == 0,
            failed.Count == 0
                ? $"{SliceSourcePrograms.Refused.Length} sources refused with the recorded code"
                : string.Join("; ", failed));
    }

    /// <summary>The same source, twice, is the same bytes.</summary>
    /// <remarks>
    /// Two fresh compilations rather than one compilation compared with itself, because the
    /// failure this catches is a compiler that carries state between runs - an interning table
    /// keyed by a hash seed, an iteration over a dictionary, a slot allocated from a static
    /// counter. A single compilation could not exhibit any of them.
    /// </remarks>
    private static (string, bool, string) TheLoweringIsDeterministic()
    {
        var differed = new List<string>();

        foreach (var program in SliceSourcePrograms.Accepted)
        {
            var first = SliceSourceCompiler.Compile(program.Source);
            var second = SliceSourceCompiler.Compile(program.Source);

            if (first.Artifact is null || second.Artifact is null ||
                !first.Artifact.AsSpan().SequenceEqual(second.Artifact))
            {
                differed.Add(program.Name);
            }
        }

        return (
            "the lowering is deterministic",
            differed.Count == 0,
            differed.Count == 0
                ? $"{SliceSourcePrograms.Accepted.Length} sources compiled twice to identical bytes"
                : "differed: " + string.Join(", ", differed));
    }

    /// <summary>
    /// Two parses with different goals run concurrently in one process, each goal-appropriate.
    /// </summary>
    /// <remarks>
    /// <b>This is roadmap section 9's parse-options gate and it fails when the options are
    /// replaced by a shared static.</b> The source is one a script accepts and a module refuses: a
    /// legacy octal literal is legal in sloppy code and is an early error in strict code, and a
    /// module is strict whatever its prologue says. Run the two goals on many threads at once and
    /// a front end that kept the goal anywhere but on the call stack answers one of them with the
    /// other's rule.
    /// </remarks>
    private static (string, bool, string) TwoGoalsInOneProcessDoNotReachEachOther()
    {
        const string LegacyOctal = "0123";
        const int Rounds = 200;

        var wrong = 0;

        Parallel.For(0, Rounds, round =>
        {
            var asScript = SliceSourceCompiler.Compile(LegacyOctal, SliceParseOptions.Script);
            var asModule = SliceSourceCompiler.Compile(LegacyOctal, SliceParseOptions.Module);

            // The script accepts it; the module refuses it as a legacy octal in strict code. A
            // shared static would make one of the two answer the other's way, on some rounds and
            // not others, which is why this runs many rounds rather than one.
            if (!asScript.Succeeded || asScript.IsStrict)
            {
                Interlocked.Increment(ref wrong);
            }

            if (asModule.Succeeded || !asModule.IsStrict ||
                asModule.Diagnostics.All(d => d.Code != SliceSourceDiagnosticCode.LegacyOctalInStrictCode))
            {
                Interlocked.Increment(ref wrong);
            }

            _ = round;
        });

        return (
            "two goals in one process do not reach each other",
            wrong == 0,
            wrong == 0
                ? $"{Rounds} concurrent script-and-module pairs, each answered by its own goal"
                : $"{wrong} of {Rounds * 2} parses answered under the other goal's rule");
    }

    /// <summary>
    /// A source nested past the bound is refused, and a source nested to the bound is not.
    /// </summary>
    /// <remarks>
    /// <b>Both halves, because only the pair says the bound is a bound.</b> A front end that
    /// refused everything would pass the first half; one that refused nothing would pass the
    /// second. The over-deep case is far past any plausible stack, so a run that reaches the
    /// assertion at all is a run in which the bound - and not the operating system - answered.
    /// </remarks>
    private static (string, bool, string) DeepNestingIsRefusedRatherThanSurvived()
    {
        var options = new SliceParseOptions(SliceGoal.Script, allowTopLevelAwait: false, maximumNestingDepth: 64);

        var atTheBound = SliceSourceCompiler.Compile(SliceSourcePrograms.Nested(20), options);
        var pastTheBound = SliceSourceCompiler.Compile(SliceSourcePrograms.Nested(100_000), options);

        var refusedForDepth =
            !pastTheBound.Succeeded &&
            pastTheBound.Diagnostics.Any(d => d.Code == SliceSourceDiagnosticCode.NestingTooDeep);

        return (
            "deep nesting is refused rather than survived",
            atTheBound.Succeeded && refusedForDepth,
            atTheBound.Succeeded
                ? refusedForDepth
                    ? "20 levels compiled; 100,000 levels refused as NestingTooDeep, with no stack overflow"
                    : "100,000 levels did not produce NestingTooDeep"
                : "20 levels, inside the bound, did not compile");
    }

    /// <summary>
    /// <b>The boundary itself: a source with an early error produces no bytes at all.</b>
    /// </summary>
    /// <remarks>
    /// This is the check that roadmap section 9's open question has been answered rather than
    /// left to convention. The verifier does not re-derive early errors from artifact bytes,
    /// because there are no artifact bytes to re-derive them from: a refused compilation carries a
    /// null artifact, and a result that carried both would be a front end emitting something it
    /// had already refused. Fusing the phases - lowering the bad program and letting the verifier
    /// catch it - would make this check fail.
    /// </remarks>
    private static (string, bool, string) AnEarlyErrorNeverProducesBytes()
    {
        var leaked = new List<string>();

        foreach (var program in SliceSourcePrograms.Refused)
        {
            var compiled = SliceSourceCompiler.Compile(program.Source, program.Options);

            if (compiled.Artifact is not null && compiled.Diagnostics.Count > 0)
            {
                leaked.Add(program.Name);
            }
        }

        return (
            "an early error never produces bytes",
            leaked.Count == 0,
            leaked.Count == 0
                ? $"{SliceSourcePrograms.Refused.Length} refusals, none carrying an artifact"
                : "carried both an artifact and a diagnostic: " + string.Join(", ", leaked));
    }
}
