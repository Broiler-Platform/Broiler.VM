// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System;

using Broiler.VM.Profile.JavaScript;
using Broiler.VM.Profile.JavaScript.Compiler;
using Broiler.VM.Ubc;

namespace Broiler.VM.Composition.JavaScript.SliceCompiler;

/// <summary>
/// The retained entries of the universal container: a program that verifies and runs in it, and one whose
/// universal code is not the translation of the JavaScript artifact it carries.
/// </summary>
/// <remarks>
/// <b>The damaged one is still well-formed universal bytecode.</b> The walk admits it - one constant's index
/// names another constant of the pool - so nothing but the family's comparison with its own translation can
/// refuse it.
/// </remarks>
internal static class UniversalCorpus
{
    /// <summary>The replay mode that presents the bytes as a universal artifact, to a descriptor over the bytecode form.</summary>
    internal const string Mode = "universal";

    /// <summary>Every entry of the container.</summary>
    internal static CorpusEntry[] Build()
    {
        var sound = Translated("function area(w, h) { var s = 0; for (var i = 0; i < h; i++) { s += w; } return s; } area(6, 7) + area('2', 4);");

        return
        [
            new("universal-a-program-in-both-bodies", Mode, "Normal", "NormalCompleted", 0, "4202222", "-", "-", "-", Written(sound, sound.Code.ToArray())),
            new(
                "universal-code-that-is-not-the-translation", Mode, "InvalidArtifact", "InconsistentStructure",
                (int)JavaScriptDiagnosticCode.UniversalCodeNotTheTranslation, "-", "-", "-", "-", Written(sound, Damaged(sound))),
        ];
    }

    private static UbcArtifact Translated(string source)
    {
        var compiled = JsCompiler.Compile([new JsScriptUnit("main", source, SliceParseOptions.Script)]);

        if (compiled.Artifact is null || !JsUniversal.TryTranslate(compiled.Artifact, out var translated, out _) ||
            !UbcProgramReader.TryRead(JavaScriptProfile.UniversalRegistration, JavaScriptProfile.WideManifest, translated, out var program, out _))
        {
            throw new InvalidOperationException("the retained universal control did not compile");
        }

        return program.Artifact;
    }

    /// <summary>The code with its first constant load made to name the constant after it.</summary>
    private static byte[] Damaged(UbcArtifact artifact)
    {
        var code = artifact.Code.ToArray();

        for (var at = 0; at + 3 < code.Length; at++)
        {
            if (code[at] == UbcFormat.FamilyPrefixBase + 1 && code[at + 1] == (byte)Broiler.VM.Profile.JavaScript.Format.JsOpcode.LoadConstant)
            {
                code[at + 2] ^= 1;
                return code;
            }
        }

        throw new InvalidOperationException("the retained universal control loads no constant");
    }

    private static byte[] Written(UbcArtifact a, byte[] code) => UbcArtifactWriter.Write(new UbcArtifact(
        a.Header, a.Families, a.Types, a.Units, [.. code], a.JumpTables, a.Regions, a.Entries, a.Positions, a.FamilyData, a.Emission, a.PresentSections));
}
