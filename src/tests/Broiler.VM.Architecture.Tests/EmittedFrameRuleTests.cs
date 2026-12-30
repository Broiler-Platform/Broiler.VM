// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Broiler.VM.Architecture.Tests;

/// <summary>
/// Rules X2 and X3: what the native form of universal bytecode hands emitted code, and where native code may enter managed
/// code and find the run it belongs to.
/// </summary>
/// <remarks>
/// <para>
/// <b>They are in group X because they are the rooting half of the property X1 is the mapping half of.</b> Rule X1 pins where
/// memory is made executable. Once it is, two further things decide whether emitted code can reach a managed object the
/// collector does not know it holds: what the frame it is handed contains, and which managed code it can call. Neither is
/// visible at any call site.
/// </para>
/// <para>
/// <b>They were written for the baseline form over the wide manifest</b> (decision JSD-0025), and rule X4 beside them for the
/// steps that form's handlers ran. Decision D6 of <c>docs/native-execution.roadmap.md</c> removed the form on 2026-12-30, and X4
/// with it; the two that are left had been extended to the universal form as its stages were built, and are now about it alone.
/// </para>
/// <para>
/// Each rule is asserted twice, as every group here is: the checkout is clean, and the rule rejects a violating input.
/// </para>
/// </remarks>
public sealed class EmittedFrameRuleTests
{
    /// <summary>The assembly of the context emitted code reads through a register.</summary>
    internal const string ContextAssembly = "Broiler.VM.Emitter.X86";

    /// <summary>That context, by its full name.</summary>
    internal const string ContextType = "Broiler.VM.Emitter.X86.UbcX86Context";

    /// <summary>The context a pattern's code reads and writes, by its full name.</summary>
    internal const string PatternContextType = "Broiler.VM.Emitter.X86.X86PatternContext";

    /// <summary>The assembly of the frame emitted code writes.</summary>
    internal const string RecordAssembly = "Broiler.VM.Ubc";

    /// <summary>That frame, by its full name.</summary>
    internal const string RecordType = "Broiler.VM.Ubc.UbcFrameRecord";

    /// <summary>The x86-64 runner: the file whose methods the emitted code of any family calls.</summary>
    internal const string UniversalRunnerFile = "src/Broiler.VM.Emitter.X86/UbcX86Runner.cs";

    /// <summary>
    /// The routines the emitted code of JavaScript calls, each an entry point of its own (stage NAT-3 of
    /// <c>docs/native-execution.roadmap.md</c>).
    /// </summary>
    internal const string CellRoutineFile = "src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs";

    /// <summary>The shipping source tree rule X1 sweeps, read once.</summary>
    private static readonly IReadOnlyList<NativeMappingRules.SourceUnit> Tree =
        NativeMappingRules.Tree();

    [Fact]
    public void X2_What_Emitted_Code_Is_Handed_Holds_No_Reference()
    {
        // Non-vacuous before the clean answer is read: the build output was found, the type is in it, it is a value
        // type, and the reader decided fields of it by name. A rule that passes by finding nothing would otherwise pass
        // on an unbuilt tree.
        var (contextViolations, contextFields) = InspectFrame(
            context => context.LoadFromAssemblyPath(BuildOutput(ContextAssembly)), ContextType);

        Assert.Contains("Regions", contextFields);
        Assert.Contains("Top", contextFields);
        Assert.Empty(contextViolations);

        // And what a pattern's code is handed (stage NAT-10).
        var (patternViolations, patternFields) = InspectFrame(
            context => context.LoadFromAssemblyPath(BuildOutput(ContextAssembly)), PatternContextType);

        Assert.Contains("Resume", patternFields);
        Assert.Contains("Ways", patternFields);
        Assert.Empty(patternViolations);

        var (recordViolations, recordFields) = InspectFrame(
            context => context.LoadFromAssemblyPath(BuildOutput(RecordAssembly)), RecordType);

        Assert.Contains("Continuation", recordFields);
        Assert.Empty(recordViolations);
    }

    /// <summary>
    /// A frame that carries a reference is reported, whether the field is one or a value type
    /// holds one.
    /// </summary>
    /// <remarks>
    /// The witness is source, compiled here, and read by the same reader that cleared the built
    /// assembly. A type compiled into this test assembly would do the same job for a metadata rule,
    /// as it does for B5c; it is not done that way because the witness has to BE the frame, at the
    /// frame's full name, and a second type of that name in this assembly would be a type every
    /// other reader of this assembly could mistake for the real one.
    /// </remarks>
    [Fact]
    public void X2_A_Context_Field_Holding_A_Reference_Is_Reported()
    {
        var compiled = CompileWitness("X2-a-context-field-holding-a-reference.cs.witness");

        var (violations, fields) = InspectFrame(context => context.LoadFromByteArray(compiled), ContextType);

        Assert.Contains(violations, message => message.Contains(
            "declares Activation, which holds a reference at Activation", StringComparison.Ordinal));

        Assert.Contains(violations, message => message.Contains(
            "declares Resume, which holds a reference at Resume.Pending", StringComparison.Ordinal));

        // ...and the accepting direction inside the same witness: the real context's
        // addresses, and a rule that reported them would be a rule about structs.
        Assert.Contains("Regions", fields);
        Assert.DoesNotContain(violations, static message => message.Contains(
            "declares Regions", StringComparison.Ordinal));
        Assert.DoesNotContain(violations, static message => message.Contains(
            "declares Top", StringComparison.Ordinal));
        Assert.Equal(2, violations.Count);
    }

    /// <summary>The rule reports a frame it could not judge rather than passing over it.</summary>
    [Fact]
    public void X2_Reports_A_Frame_It_Could_Not_Judge()
    {
        Assert.Contains(
            X2(null),
            static message => message.Contains("no type named", StringComparison.Ordinal));

        Assert.Contains(
            X2(typeof(EmittedFrameRuleTests)),
            static message => message.Contains("is not a value type", StringComparison.Ordinal));

        Assert.Contains(
            X2(typeof(EmptyFrame)),
            static message => message.Contains("declares no field", StringComparison.Ordinal));
    }

    [Fact]
    public void X2_Holds_Its_Own_Register_Row_To_What_It_Proves()
    {
        var row = RuleRegisterTests.Loaded.Rules.Single(
            static rule => string.Equals(rule.Id, "X2", StringComparison.Ordinal));

        Assert.Equal("Active", row.Status);
        Assert.Null(row.ActivationMilestone);
        Assert.Equal("0001", row.OwningAdr);
        Assert.Contains("UbcX86Context", row.Statement, StringComparison.Ordinal);
        Assert.Contains("UbcFrameRecord", row.Statement, StringComparison.Ordinal);

        // The row must say what the rule does not decide. A pointer is not a reference and passes,
        // which is what lets the tables' addresses sit in the context - and it also means an address of a
        // managed object stored as an integer passes, so the row names what holds that shut instead.
        Assert.Contains("pointer", row.NonVacuousWhen, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("ADDRESSES", row.NonVacuousWhen, StringComparison.Ordinal);
        Assert.Contains("build output", row.NonVacuousWhen, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void X3_Native_Code_Enters_Managed_Code_In_Two_Files_And_Finds_Its_Run_Through_Their_Slots()
    {
        // Non-vacuous before the clean answer is read, the way X1 is: every file the rule names is in the sweep by path, a
        // composition root's source is in it, and the sweep is over a real tree.
        foreach (var path in new[] { UniversalRunnerFile, CellRoutineFile })
        {
            Assert.Contains(Tree, file => string.Equals(file.RelativePath, path, StringComparison.Ordinal));
        }

        Assert.Contains(Tree, static file => file.Assembly.StartsWith("Broiler.VM.Composition.", StringComparison.Ordinal));
        Assert.True(Tree.Count > 100);

        // The sweep is the shipping tree, and a vendored component is not in it. The row states that
        // limit by directory, and this is what keeps the limit the one the row states.
        Assert.DoesNotContain(Tree, static file => ComponentGraph.VendoredComponents.Any(directory =>
            file.RelativePath.StartsWith(directory, StringComparison.Ordinal)));

        Assert.Empty(X3(Tree));
    }

    /// <summary>An unmanaged entry anywhere else is reported.</summary>
    [Fact]
    public void X3_An_Unmanaged_Entry_Anywhere_Else_Is_Reported()
    {
        var violations = X3(
            [.. Tree, Witness(
                "X3-an-unmanaged-entry-anywhere-else.cs.witness",
                "src/Broiler.VM.Profile.JavaScript/JsNativeHostCallbacks.cs",
                "Broiler.VM.Profile.JavaScript")])
            .ToArray();

        Assert.Contains(violations, static message => message.Contains(
            "JsNativeHostCallbacks.cs names UnmanagedCallersOnly", StringComparison.Ordinal));

        Assert.Single(violations);
    }

    /// <summary>The slot of the profile's own routines: a reader that is no entry point, and an owner another file could add to.</summary>
    [Fact]
    public void X3_The_Cell_Routines_Slot_Is_Its_Own()
    {
        var routines = Tree.Single(static file => string.Equals(file.RelativePath, CellRoutineFile, StringComparison.Ordinal));
        Assert.Empty(X3(Tree));

        foreach (var (from, to) in new[]
                 {
                     ("    internal static long[] Table()", "    internal static object? Peek() => Read();\n\n    private static object? Read()\n    {\n        return current;\n    }\n\n    internal static long[] Table()"),
                     ("internal static unsafe class JsCellRoutines", "internal static unsafe partial class JsCellRoutines"),
                 })
        {
            Assert.Contains(from, routines.Text, StringComparison.Ordinal);
            var edited = routines with { Text = routines.Text.Replace(from, to, StringComparison.Ordinal) };
            Assert.NotEmpty(X3([.. Tree.Where(file => !ReferenceEquals(file, routines)), edited]));
        }
    }

    /// <summary>The runner's slot: a second writer, a second reader and a partial owner are reported.</summary>
    [Fact]
    public void X3_The_Universal_Runners_Slot_Is_Its_Own()
    {
        var runner = Tree.Single(static file => string.Equals(file.RelativePath, UniversalRunnerFile, StringComparison.Ordinal));

        string[] With(string from, string to)
        {
            Assert.Contains(from, runner.Text, StringComparison.Ordinal);
            var edited = runner with { Text = runner.Text.Replace(from, to, StringComparison.Ordinal) };
            return [.. X3([.. Tree.Where(file => !ReferenceEquals(file, runner) && file.RelativePath != UniversalRunnerFile), edited])];
        }

        const string Slot = "    private static Pass? current;";
        Assert.Contains(With(Slot, Slot + "\n    internal static void Park(Pass? pass) => current = pass;"), static message =>
            message.Contains("writes its thread slot in Park", StringComparison.Ordinal));
        Assert.Contains(With(Slot, Slot + "\n    internal static object? Peek() => current;"), static message =>
            message.Contains("reads its thread slot in Peek", StringComparison.Ordinal));
        Assert.Contains(With("internal sealed unsafe class UbcX86Runner", "internal sealed unsafe partial class UbcX86Runner"), static message =>
            message.Contains("makes UbcX86Runner partial", StringComparison.Ordinal));
        Assert.Contains(With(Slot, "    internal static Pass? current;"), static message =>
            message.Contains("other than the one private thread slot", StringComparison.Ordinal));
    }

    /// <summary>The rule reports its own vacuity rather than passing over an input it never found.</summary>
    [Fact]
    public void X3_Reports_An_Input_In_Which_It_Found_Nothing_To_Quantify_Over()
    {
        var empty = X3([]).ToArray();

        foreach (var path in new[] { UniversalRunnerFile, CellRoutineFile })
        {
            Assert.Contains(empty, message => message.Contains($"{path} is not in this input", StringComparison.Ordinal));

            var hollow = X3([new NativeMappingRules.SourceUnit(path, "Broiler.VM", "internal static class Emptied { [System.ThreadStatic] private static object? current; }")]);

            Assert.Contains(hollow, message => message.Contains($"{path} has no unmanaged entry point", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void X3_Holds_Its_Own_Register_Row_To_What_It_Proves()
    {
        var row = RuleRegisterTests.Loaded.Rules.Single(
            static rule => string.Equals(rule.Id, "X3", StringComparison.Ordinal));

        Assert.Equal("Active", row.Status);
        Assert.Null(row.ActivationMilestone);
        Assert.Equal("0001", row.OwningAdr);
        Assert.Contains("N20", row.Statement, StringComparison.Ordinal);

        // The statement is scoped to the tree the rule sweeps, and the row names every component that
        // sweep leaves out - one of them declares native callbacks of its own, so an unscoped
        // statement would claim a property the repository does not have.
        Assert.Contains("shipping source tree", row.Statement, StringComparison.Ordinal);

        foreach (var directory in ComponentGraph.VendoredComponents)
        {
            Assert.Contains(directory, row.NonVacuousWhen, StringComparison.Ordinal);
        }

        // What emitted code writes is not decided here. The row has to say so, and say what holds it instead.
        Assert.Contains("IS NOT CLAIMED", row.NonVacuousWhen, StringComparison.Ordinal);
    }

    // ---- the rules -----------------------------------------------------------------------------

    /// <summary>
    /// X2: a type emitted code is handed declares no field whose type is, or contains, a reference.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Every field the type declares, static ones included, and every instance field of every
    /// value type below them.</b> A static field is not in the layout emitted code is handed, and it
    /// is checked anyway: the statement says "declares no field", forbidding one costs nothing, and
    /// a rule narrower than its statement is the defect this register exists against.
    /// </para>
    /// <para>
    /// <b>A pointer, a function pointer, a primitive and an enum pass, and so does nothing
    /// else.</b> The first two are what let the addresses of tables and stacks sit here, and they are the stated limit
    /// of this rule: an integer or a pointer is not traced, so what it ADDRESSES is not this rule's
    /// question. A managed pointer is a reference, a generic parameter is decided as one because
    /// nothing bounds what it is instantiated with, and a value type is walked field by field.
    /// </para>
    /// </remarks>
    internal static IEnumerable<string> X2(Type? frame, string frameType = ContextType)
    {
        if (frame is null)
        {
            yield return
                $"the reader found no type named {frameType}, so this rule judged no frame at all";

            yield break;
        }

        if (!frame.IsValueType)
        {
            yield return
                $"{frame.FullName} is not a value type, and a frame handed to emitted code by address " +
                "has to be one";

            yield break;
        }

        var fields = frame.GetFields(AllDeclared);

        if (fields.Length == 0)
        {
            yield return $"{frame.FullName} declares no field, so this rule judged no layout";
        }

        foreach (var field in fields)
        {
            if (ReferenceIn(field.FieldType, field.Name, []) is { } found)
            {
                yield return
                    $"{frame.FullName} declares {field.Name}, which holds a reference at {found.Path} " +
                    $"({found.Type}), and a frame emitted code is handed is one the collector does not scan";
            }
        }
    }

    /// <summary>What X2 says about what the built assemblies hand emitted code, for the group X report.</summary>
    internal static IEnumerable<string> X2Report() =>
    [
        .. InspectFrame(static context => context.LoadFromAssemblyPath(BuildOutput(ContextAssembly)), ContextType).Violations,
        .. InspectFrame(static context => context.LoadFromAssemblyPath(BuildOutput(RecordAssembly)), RecordType).Violations,
    ];

    /// <summary>
    /// X3: native code enters managed code only through the two files named here, and in each the thread slot an entry finds
    /// its run through is written by <c>Run</c> alone and read by those entries alone.
    /// </summary>
    /// <remarks>
    /// <b>Text across the tree, syntax inside the two files.</b> Whether a file names the attribute is a question a
    /// whole-word scan answers for every file, comments included, which is the conservative direction. Which member touches
    /// the private slot is not, because its name is an ordinary word; the file is parsed, and the rule insists the type is not
    /// partial, which is what makes that one file the whole of where the slot can be reached. A named file missing from the
    /// input, and one with no entry that reads its slot, are failures rather than clean results.
    /// </remarks>
    internal static IEnumerable<string> X3(IReadOnlyList<NativeMappingRules.SourceUnit> tree)
    {
        string[] entered = [UniversalRunnerFile, CellRoutineFile];

        foreach (var path in entered)
        {
            if (!tree.Any(file => string.Equals(file.RelativePath, path, StringComparison.Ordinal)))
            {
                yield return $"{path} is not in this input, so this rule pins a place it never found";
            }
        }

        foreach (var file in tree)
        {
            if (entered.Contains(file.RelativePath, StringComparer.Ordinal))
            {
                foreach (var violation in Slot(file))
                {
                    yield return violation;
                }
            }
            else if (UnmanagedEntry.IsMatch(file.Text))
            {
                yield return
                    $"{file.RelativePath} names UnmanagedCallersOnly, and the two files whose methods " +
                    $"native code may call are {UniversalRunnerFile} and {CellRoutineFile}";
            }
        }
    }

    /// <summary>
    /// One private thread-static slot named <c>current</c> in a type that is
    /// not partial, written in <c>Run</c> alone, and named otherwise only by the file's unmanaged entry points.
    /// </summary>
    private static IEnumerable<string> Slot(NativeMappingRules.SourceUnit file)
    {
        var root = Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText(file.Text).GetRoot();
        var slots = root.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.FieldDeclarationSyntax>()
            .Where(static field => field.AttributeLists.ToString().Contains("ThreadStatic", StringComparison.Ordinal))
            .ToArray();

        if (slots.Length != 1 || slots[0].Declaration.Variables is not [{ Identifier.ValueText: "current" }] ||
            !slots[0].Modifiers.Any(static modifier => modifier.ValueText == "private"))
        {
            yield return $"{file.RelativePath} declares something other than the one private thread slot named current";
            yield break;
        }

        var owner = (Microsoft.CodeAnalysis.CSharp.Syntax.TypeDeclarationSyntax)slots[0].Parent!;

        if (owner.Modifiers.Any(static modifier => modifier.ValueText == "partial"))
        {
            yield return $"{file.RelativePath} makes {owner.Identifier.ValueText} partial, so another file may name its thread slot";
        }

        var readers = 0;

        foreach (var name in root.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.IdentifierNameSyntax>()
                     .Where(static name => name.Identifier.ValueText == "current"))
        {
            var member = name.Ancestors().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.MethodDeclarationSyntax>().FirstOrDefault();
            var method = member?.Identifier.ValueText ?? "a member that is no method";
            var unmanaged = member?.AttributeLists.ToString().Contains("UnmanagedCallersOnly", StringComparison.Ordinal) == true;
            var written = name.Ancestors().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.AssignmentExpressionSyntax>()
                .Any(assignment => assignment.Left.Span.Contains(name.Span)) ||
                name.Parent is Microsoft.CodeAnalysis.CSharp.Syntax.RefExpressionSyntax or Microsoft.CodeAnalysis.CSharp.Syntax.ArgumentSyntax { RefKindKeyword.RawKind: not 0 };

            if (method != "Run" && (written || !unmanaged))
            {
                yield return $"{file.RelativePath} {(written ? "writes" : "reads")} its thread slot in {method}, and Run and the unmanaged entry points alone may name it, Run alone to write it";
            }

            readers += unmanaged ? 1 : 0;
        }

        if (readers == 0 || !UnmanagedEntry.IsMatch(file.Text))
        {
            yield return $"{file.RelativePath} has no unmanaged entry point that reads its thread slot, so the place this rule pins is not the place its native code calls";
        }
    }

    /// <summary>The attribute that makes a method callable from native code, either spelling.</summary>
    private static readonly Regex UnmanagedEntry =
        new(@"\bUnmanagedCallersOnly(?:Attribute)?\b", RegexOptions.Compiled);

    private const BindingFlags AllDeclared =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static |
        BindingFlags.DeclaredOnly;

    private const BindingFlags InstanceDeclared =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    /// <summary>Where a type holds a reference, if it holds one, as a dotted field path.</summary>
    private static (string Path, string Type)? ReferenceIn(Type type, string path, HashSet<Type> walking)
    {
        if (type.IsPointer || type.IsFunctionPointer || type.IsPrimitive || type.IsEnum)
        {
            return null;
        }

        if (type.IsByRef || !type.IsValueType)
        {
            return (path, type.FullName ?? type.Name);
        }

        if (!walking.Add(type))
        {
            return null;
        }

        foreach (var field in type.GetFields(InstanceDeclared))
        {
            if (ReferenceIn(field.FieldType, path + "." + field.Name, walking) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    /// <summary>
    /// Runs X2 over a type as one assembly declares it, inside a context that runs nothing.
    /// </summary>
    /// <remarks>
    /// The context is <see cref="MetadataLoadContext"/> for the reason <see cref="ProfileApiSurface"/>
    /// gives: loading an assembly runs its module initializers, and a rule about what a type holds
    /// has no business executing the type. The answers are materialised before the context goes.
    /// </remarks>
    private static (IReadOnlyList<string> Violations, IReadOnlyList<string> Fields) InspectFrame(
        Func<MetadataLoadContext, Assembly> load, string frameType)
    {
        var resolverPaths = new List<string>();

        // The universal context points at frames, whose type is the contract assembly's.
        foreach (var built in new[] { BuildOutput(ContextAssembly), BuildOutput(RecordAssembly) })
        {
            if (File.Exists(built))
            {
                resolverPaths.Add(built);
            }
        }

        resolverPaths.AddRange(Directory.EnumerateFiles(
            Path.GetDirectoryName(typeof(object).Assembly.Location)!, "*.dll"));
        resolverPaths.AddRange(Directory.EnumerateFiles(AppContext.BaseDirectory, "*.dll"));

        using var context = new MetadataLoadContext(
            new PathAssemblyResolver(resolverPaths.Distinct(StringComparer.OrdinalIgnoreCase)));

        var frame = load(context).GetType(frameType, throwOnError: false);

        return (
            X2(frame, frameType).ToArray(),
            frame is null ? [] : frame.GetFields(AllDeclared).Select(static field => field.Name).ToArray());
    }

    /// <summary>Where one of the profile family's assemblies was built by this run's configuration.</summary>
    private static string BuildOutput(string assemblyName) => Path.Combine(
        ComponentGraph.Root, "src", assemblyName, "bin", ProfileApiSurface.Configuration,
        ProfileApiSurface.TargetFramework, assemblyName + ".dll");

    /// <summary>A stored source witness, compiled in memory against this runtime's framework.</summary>
    private static byte[] CompileWitness(string fileName)
    {
        var path = WitnessPath(fileName);
        var framework = Path.GetDirectoryName(typeof(object).Assembly.Location)!;

        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Where(reference => string.Equals(
                Path.GetDirectoryName(reference), framework, StringComparison.OrdinalIgnoreCase))
            .Select(static reference => MetadataReference.CreateFromFile(reference));

        var compilation = CSharpCompilation.Create(
            Path.GetFileNameWithoutExtension(fileName).Replace('-', '_').Replace('.', '_'),
            [AssuranceSources.Parse(File.ReadAllText(path), path)],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

        using var stream = new MemoryStream();
        var emitted = compilation.Emit(stream);

        Assert.True(
            emitted.Success,
            $"{fileName} did not compile, so it witnesses nothing: " +
            string.Join("; ", emitted.Diagnostics.Where(static diagnostic =>
                diagnostic.Severity == DiagnosticSeverity.Error)));

        return stream.ToArray();
    }

    /// <summary>A stored witness input, read as though it were the file it stands in for.</summary>
    private static NativeMappingRules.SourceUnit Witness(
        string fileName, string relativePath, string assembly) =>
        new(relativePath, assembly, File.ReadAllText(WitnessPath(fileName)));

    private static string WitnessPath(string fileName) => Path.Combine(
        ComponentGraph.Root, "src", "tests", "Broiler.VM.Architecture.Tests", "witnesses", fileName);

    /// <summary>A value type with no field, for the vacuity direction.</summary>
    private struct EmptyFrame
    {
    }
}
