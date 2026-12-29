// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Broiler.VM.Architecture.Tests;

/// <summary>
/// Rule X5: what runs a program in the universal x86-64 form cannot reach anything that executes an instruction by reading it
/// (stage NAT-4 of <c>docs/native-execution.roadmap.md</c>).
/// </summary>
public sealed class NativeRunRuleTests
{
    /// <summary>The emitter's assembly, whose runner enters emitted code and answers what it calls.</summary>
    internal const string EmitterFolder = "src/Broiler.VM.Emitter.X86/";

    /// <summary>What a runner is handed, and what counts.</summary>
    internal const string MachineFile = "src/Broiler.VM.Ubc/UbcNativeCode.cs";

    /// <summary>The JavaScript profile's files a run over cells is in, from the entry points down to what an instruction does.</summary>
    internal static readonly string[] RunFiles =
    [
        "src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs", "src/Broiler.VM.Profile.JavaScript/JsEngine.Cells.cs",
        "src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs", "src/Broiler.VM.Profile.JavaScript/JsEngine.Instructions.cs",
        "src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs", "src/Broiler.VM.Profile.JavaScript/JsMemory.cs", "src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs", "src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs", "src/Broiler.VM.Profile.JavaScript/JsMemory.Texts.cs",
        "src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs",
    ];

    /// <summary>What executes an instruction by reading it: the profile's loops and steps, and the machine's.</summary>
    internal static readonly string[] Dispatchers =
        ["ExecuteCore", "StepOne", "RunRows", "Rows", "Quick", "Typed", "RunHosted", "RunLoop", "Handle"];

    /// <summary>The two methods that may read an instruction's byte, which say what was run and choose nothing by it.</summary>
    internal static readonly string[] Counting = ["Done", "GoOnOverCells"];

    private static readonly IReadOnlyList<NativeMappingRules.SourceUnit> Tree = NativeMappingRules.Tree();

    [Fact]
    public void X5_What_Runs_The_Native_Form_Reaches_No_Dispatcher()
    {
        // Non-vacuous before the clean answer is read: a dispatcher of each name but the machine's is declared where it is said to be,
        // so a rename that would blind the rule is found here.
        foreach (var name in Dispatchers)
        {
            Assert.Contains(Tree, file => Names(file).Any(token => token.Parent is MethodDeclarationSyntax && token.ValueText == name));
        }

        Assert.Empty(X5(Tree));
    }

    [Fact]
    public void X5_A_Routine_That_Steps_And_A_Machine_That_Executes_Are_Reported()
    {
        var witness = File.ReadAllText(Path.Combine(
            ComponentGraph.Root, "src", "tests", "Broiler.VM.Architecture.Tests", "witnesses", "X5-a-routine-that-reads-its-instruction.cs.witness"));
        var planted = Tree.Select(file => file.RelativePath == RunFiles[2] || file.RelativePath == MachineFile
            ? file with { Text = file.Text + "\n" + witness }
            : file).ToArray();
        var reported = X5(planted).ToArray();

        Assert.Contains(reported, static message => message.Contains("names StepOne", StringComparison.Ordinal));
        Assert.Contains(reported, static message => message.Contains("reads the program's code in Chooses", StringComparison.Ordinal));
        Assert.Contains(reported, static message => message.Contains("declares Execute", StringComparison.Ordinal));
    }

    [Fact]
    public void X5_Reports_A_Place_It_Did_Not_Find() =>
        Assert.Equal(RunFiles.Length + 2, X5([]).Count(static message => message.Contains("not in this input", StringComparison.Ordinal)));

    [Fact]
    public void X5_Holds_Its_Own_Register_Row_To_What_It_Proves()
    {
        var row = RuleRegisterTests.Loaded.Rules.Single(static rule => string.Equals(rule.Id, "X5", StringComparison.Ordinal));
        Assert.Equal("Active", row.Status);

        foreach (var name in Dispatchers.Concat(Counting))
        {
            Assert.Contains(name, row.Statement, StringComparison.Ordinal);
        }

        // A name is what the rule reads, so the row says what a call through a delegate or an interface is to it.
        Assert.Contains("delegate", row.NonVacuousWhen, StringComparison.Ordinal);
    }

    internal static IEnumerable<string> X5(IReadOnlyList<NativeMappingRules.SourceUnit> tree)
    {
        var emitter = tree.Where(static file => file.RelativePath.StartsWith(EmitterFolder, StringComparison.Ordinal)).ToArray();

        if (emitter.Length == 0)
        {
            yield return $"{EmitterFolder} is not in this input, so this rule pins a place it never found";
        }

        foreach (var path in RunFiles.Append(MachineFile))
        {
            if (!tree.Any(file => file.RelativePath == path))
            {
                yield return $"{path} is not in this input, so this rule pins a place it never found";
            }
        }

        // (a) No file a run is in names a dispatcher.
        foreach (var file in tree.Where(static file => RunFiles.Contains(file.RelativePath)).Concat(emitter))
        {
            foreach (var name in Names(file).Where(static token => !IsTableRows(token)).Select(static token => token.ValueText).Where(Dispatchers.Contains).Distinct())
            {
                yield return $"{file.RelativePath} names {name}, which executes an instruction by reading it";
            }
        }

        // (b) No file of the profile's a run is in reads the program's code, but to say what was run.
        foreach (var file in tree.Where(static file => RunFiles.Contains(file.RelativePath)))
        {
            var root = CSharpSyntaxTree.ParseText(file.Text).GetRoot();

            foreach (var read in root.DescendantNodes().OfType<ElementAccessExpressionSyntax>()
                         .Where(static access => access.Expression is MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Code" }))
            {
                var method = read.Ancestors().OfType<MethodDeclarationSyntax>().FirstOrDefault()?.Identifier.ValueText ?? "no method";

                if (!Counting.Contains(method))
                {
                    yield return $"{file.RelativePath} reads the program's code in {method}";
                }
            }
        }

        // (c) What a runner is handed has no member that executes an instruction for it.
        foreach (var file in tree.Where(static file => file.RelativePath == MachineFile))
        {
            foreach (var name in Names(file).Where(static token => token.Parent is MethodDeclarationSyntax && token.ValueText is "Execute" or "Step" or "Dispatch"))
            {
                yield return $"{file.RelativePath} declares {name.ValueText}, which would let emitted code have an instruction executed for it";
            }
        }
    }

    // An instruction table has a property of the loop's name, which nothing can call.
    private static bool IsTableRows(SyntaxToken token) =>
        token.ValueText == "Rows" && token.Parent?.Parent is MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "table" } } access &&
        access.Parent is not InvocationExpressionSyntax;

    private static IEnumerable<SyntaxToken> Names(NativeMappingRules.SourceUnit file) =>
        CSharpSyntaxTree.ParseText(file.Text).GetRoot().DescendantTokens().Where(static token => token.IsKind(SyntaxKind.IdentifierToken));
}
