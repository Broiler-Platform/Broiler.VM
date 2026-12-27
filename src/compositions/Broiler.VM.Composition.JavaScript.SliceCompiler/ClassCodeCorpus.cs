// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Composition.JavaScript.SliceCompiler;

/// <summary>
/// The retained entries of the class-code section (JSD-0091): one per clause of the verifier's link
/// rules, and three that verify and run.
/// </summary>
/// <remarks>
/// <para>
/// <b>Each malformed row breaks exactly one clause of an otherwise sound row</b>, and all answer
/// <see cref="JavaScriptDiagnosticCodes.MalformedClassCode"/>, so the entries that verify are what tells a
/// verifier that refuses every row from this one.
/// </para>
/// <para>
/// <b>The malformed rows are written by hand</b>, because the lowering writes sound rows. The sound one
/// they vary is a one-unit script body, <c>0 LoadConstant 0; 3 Return</c>, whose first instruction is
/// called class code.
/// </para>
/// </remarks>
internal static class ClassCodeCorpus
{
    /// <summary>Every class-code entry, the malformed rows first.</summary>
    internal static CorpusEntry[] Build() =>
    [
        // A ROW FOR A UNIT THE TABLE DOES NOT HAVE.
        Entry("class-code-a-row-naming-no-unit", Artifact([(1, 0, 3)])),

        // A ROW FOR A STRICT UNIT, whose code is strict throughout and needs none.
        Entry("class-code-a-row-for-a-strict-unit", Artifact([(0, 0, 3)], JsFormat.FunctionFlags.Strict)),

        // THE EMPTY RUN, which is said by writing no row.
        Entry("class-code-an-empty-run", Artifact([(0, 3, 3)])),

        // A RUN THAT LEAVES ITS UNIT'S CODE, which is four bytes long.
        Entry("class-code-a-run-past-its-unit", Artifact([(0, 0, 5)])),

        // TWO RUNS THAT OVERLAP, AND TWO OUT OF ORDER.
        Entry("class-code-runs-that-overlap", Artifact([(0, 0, 3), (0, 2, 4)])),
        Entry("class-code-runs-out-of-order", Artifact([(0, 3, 4), (0, 0, 3)])),

        // ---- and three that verify and run ----------------------------------------------------------
        //
        // THE HAND-WRITTEN SOUND ROWS, run: the body completes with 1.
        Sound("class-code-sound-rows-that-verify", "1", Artifact([(0, 0, 3), (0, 3, 4)])),

        // ROWS THE LOWERING WROTE: a failing write throws in a superclass expression and in a computed key, a
        // failing delete and a write to an undeclared name throw in one, and a failing write is silent before
        // and after them in the same function. No row evaluates a source, since a root with no provider
        // replays this corpus too.
        Sound(
            "class-code-writes-the-lowering-marked",
            "0TTR0",
            Compiled(
                "var o = Object.freeze({ a: 1 }), r = '';\n" +
                "function t(f) { try { f(); r += '0'; } catch (e) { r += e.name[0]; } }\n" +
                "t(function () { o.a = 2; class A { } });\n" +
                "t(function () { class A extends (o.a = 2, Object) { } });\n" +
                "t(function () { class A { [delete o.a]() { } } });\n" +
                "t(function () { class A { static [undeclared = 1] = 1; } });\n" +
                "t(function () { class A { [1]() { } } o.a = 2; });\n" +
                "r;\n")),

        // THE STRICTNESS IS THE CODE'S AND NOT THE EXECUTION'S: it is there after a `yield` resumes inside
        // the expression, and gone in the handler of what the expression threw.
        Sound(
            "class-code-across-a-yield-and-a-catch",
            "T1",
            Compiled(
                "var o = Object.freeze({ a: 1 }), r = '';\n" +
                "var g = (function* () {\n" +
                "  try { class A { [(yield 1, o.a = 2)]() { } } } catch (e) { r += e.name[0]; o.a = 3; r += o.a; }\n" +
                "})();\n" +
                "g.next(); g.next();\n" +
                "r;\n")),
    ];

    /// <summary>One malformed class-code entry, replayed under the wide mode.</summary>
    private static CorpusEntry Entry(string name, byte[] bytes) =>
        new(
            name,
            WideCorpus.Mode,
            "InvalidArtifact",
            "InconsistentStructure",
            JavaScriptDiagnosticCodes.MalformedClassCode,
            "-",
            "-",
            "-",
            "-",
            bytes);

    /// <summary>One entry that verifies and completes with <paramref name="completion"/>.</summary>
    private static CorpusEntry Sound(string name, string completion, byte[] bytes) =>
        new(name, WideCorpus.Mode, "Normal", "NormalCompleted", 0, completion, "-", "-", "-", bytes);

    /// <summary>A program the lowering wrote, its class-code rows included.</summary>
    private static byte[] Compiled(string source)
    {
        var compiled = Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.Compile(
            [
                new Broiler.VM.Profile.JavaScript.Compiler.JsScriptUnit(
                    "main",
                    source,
                    Broiler.VM.Profile.JavaScript.Compiler.SliceParseOptions.Script),
            ]);

        if (!compiled.Succeeded || compiled.Artifact is null)
        {
            throw new System.InvalidOperationException(
                "the retained class-code control did not compile: " +
                (compiled.Diagnostics.Count == 0 ? "no diagnostic" : compiled.Diagnostics[0].ToString()));
        }

        return compiled.Artifact;
    }

    /// <summary>The sound one-unit artifact, with the rows and the flags told.</summary>
    private static byte[] Artifact(
        (uint FunctionIndex, uint Start, uint End)[] rows,
        JsFormat.FunctionFlags flags = JsFormat.FunctionFlags.None)
    {
        byte[] body =
        [
            (byte)JsOpcode.LoadConstant, 0x00, 0x00,
            (byte)JsOpcode.Return,
        ];

        var sections = new System.Collections.Generic.List<JavaScriptArtifactWriter.Section>
        {
            new(
                (JavaScriptFormat.SectionKind)JsFormat.SectionKind.Limits,
                JsArtifactWriter.Limits(16, 16, 4, 4)),
            new(
                (JavaScriptFormat.SectionKind)JsFormat.SectionKind.Constants,
                JsArtifactWriter.Constants([JsArtifactWriter.NumberConstant(1)])),
            new((JavaScriptFormat.SectionKind)JsFormat.SectionKind.Code, body),
            new(
                (JavaScriptFormat.SectionKind)JsFormat.SectionKind.Entries,
                JsArtifactWriter.Entries([("main", 0u)])),
            new(
                (JavaScriptFormat.SectionKind)JsFormat.SectionKind.Positions,
                JsArtifactWriter.Positions([(0, 1, 1)])),
            new(
                (JavaScriptFormat.SectionKind)JsFormat.SectionKind.Functions,
                JsArtifactWriter.Functions(
                    [new JsFunctionRow(0, 0, 1, 16, 0, (uint)body.Length, (uint)(JsFormat.FunctionFlags.ProgramBody | flags))])),
            new(
                (JavaScriptFormat.SectionKind)JsFormat.SectionKind.ClassCode,
                JsArtifactWriter.ClassCode(rows)),
        };

        return JsArtifactWriter.Write(JsFormat.ManifestId, sections.ToArray());
    }
}
