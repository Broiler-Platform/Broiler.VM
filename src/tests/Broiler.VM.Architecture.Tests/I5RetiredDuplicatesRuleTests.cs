using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Broiler.VM.Architecture.Tests;

/// <summary>
/// Rule I5: no member a cut-over retired because a shared library implements it is declared again
/// in the JavaScript family's product sources.
/// </summary>
/// <remarks>
/// <para>
/// <b>A duplicate comes back by being written again, under its old name or a new one.</b> The rule
/// can only see the first, which is the common case: a fix applied to the engine's own copy, or a
/// revert, re-declares the member the cut-over deleted. The second is what the simplification check
/// of each area's milestone searches for by hand (governance.md section 3.1; SJL-3.7).
/// </para>
/// <para>
/// <b>It reads declarations, not text.</b> The register's names are written in comments and
/// documentation that explain what replaced them, so a text search would be defeated by its own
/// records. A member is reported when a type of that fully qualified name declares a method,
/// property, field, constant, event or nested type of that name, whatever its signature; a partial
/// type is the same type in every file. A type declared directly in a namespace is reported by its
/// own fully qualified name, since SJL-4.4 retired three (JSD-0069).
/// </para>
/// </remarks>
public sealed class I5RetiredDuplicatesRuleTests
{
    /// <summary>The family's product assemblies the register's members lived in.</summary>
    private static readonly string[] FamilyAssemblies =
    [
        "Broiler.VM.Profile.JavaScript",
        "Broiler.VM.Profile.JavaScript.Compiler",
        "Broiler.VM.Profile.JavaScript.Format",
        "Broiler.VM.Profile.JavaScript.Intl",
    ];

    [Fact]
    public void I5_No_Retired_Member_Is_Declared_Again()
    {
        var retired = Register();
        Assert.NotEmpty(retired);

        var covered = AssuranceSources.Files
            .Where(static file => FamilyAssemblies.Contains(file.Assembly, StringComparer.Ordinal))
            .ToArray();

        // Non-vacuous: every assembly is read, and the files the retired members lived in are among
        // them, so a register whose types no longer exist would not pass by finding nothing. (Revised
        // 2026-10-17, at SJL-8.5: JsTimeZones.cs, which the list named since SJL-6.4, is deleted whole,
        // its types retired; the files its adapters live in now, and the calendars', are named instead.)
        // (Revised 2026-10-18, at SJL-10.4: JsTemporalCore.cs and JsCalendars.cs, which the list named
        // since SJL-6.4 and SJL-8.5, are deleted whole, their types retired; the files the Temporal
        // adapters live in now are named instead. JsTemporalParser.cs stays, the grammar's thin wrapper.)
        // (Revised 2026-11-03, at SJL-9.4's sub-areas (b) and (c): JsDecimal.cs, which the list named
        // since SJL-4.4, is deleted whole, its types the shared Intl library's IntlDecimal and
        // NumericFormat now; JsRealm.NumberFormat.cs, where the adapters that call them live, is named
        // instead.) (Revised 2026-11-03, at SJL-9.4's sub-area (d): JsZoneNames.cs and
        // JsDateTimeFormatter.cs, which the list named since SJL-8.5, are deleted whole, their types the
        // shared Intl library's DateTimeFormat, DateTimeFormatter and ZoneNamer now; JsIntlTables.cs, which
        // hands those the time zones and the calendars, is named instead.) (Revised 2026-11-04, at SJL-9.4's
        // records, when the register took every type and member SJL-9.4 deleted: the list named no file the
        // members of sub-areas (a), (b), (c) and (e) lived in but JsRealm.NumberFormat.cs, and no file of the
        // adapters for the files deleted whole, JsLocaleTag.cs, JsNumberData.cs, JsPluralRule.cs,
        // JsNumberFormatter.cs, JsDateData.cs, JsDatePatternGenerator.cs, JsDateIntervalFormat.cs and
        // JsLocaleInfo.cs. JsRealm.Intl.cs, JsRealm.Locale.cs, JsRealm.PluralRules.cs, JsRealm.ListFormat.cs,
        // JsRealm.RelativeTimeFormat.cs, JsRealm.DisplayNames.cs and JsRealm.DurationFormat.cs, where those
        // members lived and their adapters live now, and JsIntlDataSet.cs, which hands the shared Intl library
        // this family's data, are added.) (Revised 2026-11-09, at SJL-13's step 1: JsParser.cs, which the
        // list named since SJL-3.4, is deleted whole (JSD-0083 decision D20); the numeric key its NumberKey
        // read through NumberText.ToString is the adapter's (JsFrontendAdapter.Expressions.cs), and the
        // BigInt value its BigIntValueOf read through NumericLiterals.Evaluate is the admission walk's
        // (JsAdmissionWalk.cs), so those two files are named instead.) (Revised 2026-11-10, at SJL-13's step 1's
        // records, when the register took the types and members step 1 deleted (JSD-0087): JsFrontend.cs, which
        // calls the shared syntax library in JsParser's place, JsRegularExpressionValidator.cs, which makes the
        // checks the binder's CheckRegExp made, and JsBinder.Walks.cs and JsBinder.EarlyErrors.cs, where
        // ResourceScoped and CheckRegExp lived, are added; SliceTokenizer.cs, where its wide-only members lived, is
        // named already.) (Revised 2026-11-14, at SJL-13's step 2: JsFrontendAdapter.Expressions.cs, which the
        // list named since step 1, is deleted whole with the adapter (JSD-0083, decisions D15 and D20); the numeric
        // key its Key read through NumberText.ToString is JsTreeFacts.Key's (JsTreeFacts.cs), so that file is named
        // instead. JsCompiler.Modules.cs, where JsModuleNames's DefaultBindingName and StarName live now, is added.)
        // (Revised 2026-11-30, at SJL-15.3's window 1: JsBinder.Walks.cs and JsBinder.EarlyErrors.cs, which the list named
        // since SJL-13's step 1, are deleted whole with the binder (JSD-0088's deletion); the members the register retires
        // from them are searched for in every file the list names, JsTreeFacts.cs among them, where DeclaratorNames and
        // Where live now.)
        // (Revised 2026-12-05, at SJL-15.4's window 2: SliceTokenizer.cs, which the list named since SJL-13's step 1, is
        // deleted whole with the slice tokenizer (JSD-0088's deletion list at window 2, decision D60); the members the
        // register retires from it, and SliceTokenizer itself by type, are searched for in every file the list names.
        // The line read: "src/Broiler.VM.Profile.JavaScript.Compiler/SliceTokenizer.cs",.)
        Assert.Equal(FamilyAssemblies.Order(StringComparer.Ordinal), covered.Select(static f => f.Assembly).Distinct().Order(StringComparer.Ordinal));
        foreach (var file in (string[])["src/Broiler.VM.Profile.JavaScript/JsNumberFormat.cs", "src/Broiler.VM.Profile.JavaScript/JsRealm.Number.cs",
                                         "src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs", "src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs",
                                         "src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Modules.cs",
                                         "src/Broiler.VM.Profile.JavaScript.Compiler/JsFrontend.cs", "src/Broiler.VM.Profile.JavaScript.Compiler/JsRegularExpressionValidator.cs",
                                         "src/Broiler.VM.Profile.JavaScript/JsValue.cs", "src/Broiler.VM.Profile.JavaScript/JsBinary.cs",
                                         "src/Broiler.VM.Profile.JavaScript/JsRealm.Math.cs", "src/Broiler.VM.Profile.JavaScript/JsTemporal.Conversions.cs",
                                         "src/Broiler.VM.Profile.JavaScript/JsRealm.NumberFormat.cs", "src/Broiler.VM.Profile.JavaScript/JsBigInt.cs",
                                         "src/Broiler.VM.Profile.JavaScript/JsRealm.Date.cs", "src/Broiler.VM.Profile.JavaScript/JsTemporalParser.cs",
                                         "src/Broiler.VM.Profile.JavaScript/JsTemporal.Zones.cs", "src/Broiler.VM.Profile.JavaScript/JsTemporal.Calendar.cs",
                                         "src/Broiler.VM.Profile.JavaScript/JsRealm.DateTimeFormat.cs", "src/Broiler.VM.Profile.JavaScript/JsIntlTables.cs",
                                         "src/Broiler.VM.Profile.JavaScript/JsTemporal.Durations.cs", "src/Broiler.VM.Profile.JavaScript/JsTemporal.Options.cs",
                                         "src/Broiler.VM.Profile.JavaScript/JsRealm.Intl.cs", "src/Broiler.VM.Profile.JavaScript/JsRealm.Locale.cs",
                                         "src/Broiler.VM.Profile.JavaScript/JsRealm.PluralRules.cs", "src/Broiler.VM.Profile.JavaScript/JsRealm.ListFormat.cs",
                                         "src/Broiler.VM.Profile.JavaScript/JsRealm.RelativeTimeFormat.cs", "src/Broiler.VM.Profile.JavaScript/JsRealm.DisplayNames.cs",
                                         "src/Broiler.VM.Profile.JavaScript/JsRealm.DurationFormat.cs", "src/Broiler.VM.Profile.JavaScript/JsIntlDataSet.cs"])
        {
            Assert.Contains(covered, file2 => string.Equals(file2.RelativePath, file, StringComparison.Ordinal));
        }

        var declared = covered.SelectMany(static file => Declarations(file.RelativePath, file.Tree)).ToArray();
        Assert.Contains(declared, static d => d.Name == "Broiler.VM.Profile.JavaScript.JsNumberFormat.NumberToString");
        Assert.Contains(declared, static d => d.Name == "Broiler.VM.Profile.JavaScript.JsBigInt");
        Assert.Empty(Violations(retired, declared));
    }

    [Fact]
    public void I5_A_Retired_Member_Declared_Again_Is_Reported()
    {
        var source = File.ReadAllText(Path.Combine(ComponentGraph.Root, "src/tests/Broiler.VM.Architecture.Tests/witnesses/I5-re-adds-a-retired-member.cs.witness"));
        var violations = Violations(Register(), Declarations("witness.cs", AssuranceSources.Parse(source, "witness.cs"))).ToArray();

        // A retired member and a retired top-level type, each reported once.
        Assert.Equal(2, violations.Length);
        Assert.Contains(violations, static v => v.Contains("Broiler.VM.Profile.JavaScript.JsNumberFormat.ToJsString", StringComparison.Ordinal) && v.Contains("SJL-3.4", StringComparison.Ordinal));
        Assert.Contains(violations, static v => v.Contains("declares Broiler.VM.Profile.JavaScript.JsFloat16,", StringComparison.Ordinal) && v.Contains("SJL-4.4", StringComparison.Ordinal));
    }

    /// <summary>The register: member name to the milestone that retired it and what replaced it.</summary>
    internal static IReadOnlyDictionary<string, (string Milestone, string ReplacedBy)> Register()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(ComponentGraph.Root, "src/tests/Broiler.VM.Architecture.Tests/retired-members.json")));
        return document.RootElement.GetProperty("retired").EnumerateArray().ToDictionary(
            static e => e.GetProperty("member").GetString()!,
            static e => (e.GetProperty("milestone").GetString()!, e.GetProperty("replacedBy").GetString()!),
            StringComparer.Ordinal);
    }

    private static IEnumerable<string> Violations(IReadOnlyDictionary<string, (string Milestone, string ReplacedBy)> retired, IEnumerable<(string Name, string Where)> declared) =>
        from d in declared
        where retired.ContainsKey(d.Name)
        let entry = retired[d.Name]
        select $"{d.Where} declares {d.Name}, which {entry.Milestone} retired: {entry.ReplacedBy} implements it (rule I5)";

    /// <summary>
    /// Every member declaration of every type, and every type declared directly in a namespace, by
    /// fully qualified name, with its line.
    /// </summary>
    internal static IEnumerable<(string Name, string Where)> Declarations(string path, SyntaxTree tree)
    {
        foreach (var type in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
        {
            var typeName = FullName(type);
            if (type.Parent is BaseNamespaceDeclarationSyntax or CompilationUnitSyntax)
            {
                yield return (typeName, $"{path}:{type.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1}");
            }

            if (type is not TypeDeclarationSyntax members)
            {
                continue;
            }

            foreach (var member in members.Members)
            {
                IEnumerable<SyntaxToken> names = member switch
                {
                    MethodDeclarationSyntax m => [m.Identifier],
                    PropertyDeclarationSyntax p => [p.Identifier],
                    EventDeclarationSyntax e => [e.Identifier],
                    BaseFieldDeclarationSyntax f => f.Declaration.Variables.Select(static v => v.Identifier),
                    BaseTypeDeclarationSyntax t => [t.Identifier],
                    DelegateDeclarationSyntax d => [d.Identifier],
                    _ => [],
                };

                foreach (var name in names)
                {
                    yield return ($"{typeName}.{name.ValueText}", $"{path}:{name.GetLocation().GetLineSpan().StartLinePosition.Line + 1}");
                }
            }
        }
    }

    private static string FullName(BaseTypeDeclarationSyntax type)
    {
        var parts = new List<string> { type.Identifier.ValueText };
        for (var parent = type.Parent; parent is not null; parent = parent.Parent)
        {
            switch (parent)
            {
                case BaseTypeDeclarationSyntax outer:
                    parts.Add(outer.Identifier.ValueText);
                    break;
                case BaseNamespaceDeclarationSyntax ns:
                    parts.Add(ns.Name.ToString());
                    break;
            }
        }

        parts.Reverse();
        return string.Join('.', parts);
    }
}
