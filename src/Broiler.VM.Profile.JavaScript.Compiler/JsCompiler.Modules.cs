// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   16
// Annotated:        16/16
// Exempt:           0
// Human-reviewed:   0/16
// IP risk:          Low
// Security risk:    High
// Criteria:         1/1
// Resource impact:  3/10 max
// Unverified:       16
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.ECMAScript.Syntax;
using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Profile.JavaScript.Compiler;

// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=F3B442
// Broiler-Human:        PENDING
public sealed partial class JsCompiler
{

    // ---- modules -------------------------------------------------------------------------------

    /// <summary>
    /// Lowers one module: its declarations, its two code units and its record.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>A module gets TWO code units and a script gets one, and the second is not a
    /// convenience.</b> The specification initialises a module's environment - <c>var</c> bindings
    /// to <c>undefined</c> and function declarations to their closures - for EVERY module in the
    /// graph before ANY module is evaluated. With no cycle in the graph the difference is invisible,
    /// because a dependency is evaluated before its dependent anyway. With a cycle it is the whole
    /// behaviour: the module that runs first calls a function of the module that has not run, and
    /// that call has to work. Doing the initialisation in the body's own prologue would make it a
    /// binding in the temporal dead zone instead, and a legal cyclic program would throw.
    /// </para>
    /// <para>
    /// <b>Module-level bindings are SLOTS and not properties of the global object</b>, which is
    /// where this differs most from the script lowering above. A module's declarations are not
    /// visible to the next script, exporting one has to name a slot the exporting environment keeps
    /// for the lifetime of the instance, and <c>globalThis.x</c> must not see it.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=D7615C
    // Broiler-Human:        PENDING
    private void CompileModule(ProgramNode program, JsModuleUnit unit)
    {
        var key = unit.Key;

        foreach (var existing in built)
        {
            if (string.Equals(existing.Key, key, System.StringComparison.Ordinal))
            {
                Refuse(
                    ProgramSpan(program),
                    SliceSourceDiagnosticCode.DuplicateModuleKey,
                    "two modules were presented under the key `" + key + "`");

                return;
            }
        }

        var build = new ModuleBuild(key, new Scope(ScopeKind.Module, null)) { Unit = unit };
        built.Add(build);

        var outerStrict = strict;
        var outerScope = scope;
        var outerBuffer = buffer;
        var outerDepth = blockDepth;
        var outerModule = module;

        // A MODULE IS STRICT WHATEVER IT SAYS, and the shared model reads it so (revised 2026-12-05, at SJL-15.4's
        // window 2, reading PR-W2-10: it read "and the binder bound it so"; the binder went at 53eaf9b1).
        strict = view.Program.Strict;
        module = build;
        scope = build.Scope;
        blockDepth = 0;

        DeclareImports(program.Body, build);
        var variables = DeclareModuleBindings(view.Program, program.Body, build);
        DeclareExports(program.Body, build);

        build.InitialiserUnit = EmitModuleInitialiser(program, build, variables);
        build.BodyUnit = EmitModuleBody(program, build);

        units[build.InitialiserUnit].SlotCount = build.Scope.SlotCount;
        units[build.BodyUnit].SlotCount = build.Scope.SlotCount;

        if (build.Scope.SlotCount > MaximumSlots)
        {
            Refuse(
                ProgramSpan(program),
                SliceSourceDiagnosticCode.TooManyLocals,
                "the module `" + key + "` declares too many bindings");
        }

        strict = outerStrict;
        scope = outerScope;
        buffer = outerBuffer;
        blockDepth = outerDepth;
        module = outerModule;
    }

    /// <summary>
    /// Records this module's requests and import entries, and binds the local names to them.
    /// </summary>
    /// <remarks>
    /// <b>No slot is declared for an import.</b> An imported name is an indirection onto the
    /// exporting module's slot, so giving it one here would create the copy that makes a live
    /// binding stale - see <see cref="JsOpcode.LoadImport"/>.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=4D3A5D
    // Broiler-Human:        PENDING
    private void DeclareImports(
        System.Collections.Generic.IReadOnlyList<Statement> body, ModuleBuild build)
    {
        foreach (var statement in body)
        {
            switch (statement)
            {
                case ImportDeclaration import:
                {
                    var request = RequestIndex(
                        build,
                        JsFormat.TypedSpecifier(
                            import.Source.Value,
                            AttributeType(JsTreeFacts.At(import), JsTreeFacts.Attributes(import.Attributes), refuse: true)));

                    foreach (var specifier in JsTreeFacts.ImportBindings(import, unitParse.Tokens))
                    {
                        // An import binds a name in strict code, where `arguments` and `eval` are
                        // not binding names (13.1.1), and binds it once; the library refuses a module
                        // that does either before any of it is lowered (revised 2026-12-05, at SJL-15.4's
                        // window 2, reading PR-W2-10: it read "the binder refused a module that does either
                        // before any of it was lowered (SJL-12.6 item 2)"; the binder went at 53eaf9b1).
                        if (specifier.Local is "arguments" or "eval" ||
                            build.Imports.ContainsKey(specifier.Local))
                        {
                            throw BinderAdmitted(specifier.Span, "the import binding `" + specifier.Local + "`");
                        }

                        var row = new JsImportEntryRow(
                            request,
                            specifier.Namespace ? 0u : InternedName(specifier.Imported),
                            specifier.Namespace
                                ? JsFormat.ImportKind.Namespace
                                : JsFormat.ImportKind.Named);

                        build.Imports[specifier.Local] = importEntries.Count;
                        importEntries.Add(row);
                        build.ImportRows.Add(row);
                    }

                    break;
                }

                // A RE-EXPORT'S REQUEST IS RECORDED HERE, IN SOURCE ORDER WITH THE IMPORTS', AND ITS ATTRIBUTES ARE
                // CHECKED AS AN IMPORT'S ARE, whatever specifier it names (revised 2026-12-05, at SJL-15.4's window 2,
                // by the owner's answer 40b: ReExport judges a re-export by its syntax, so a re-export from `""` is
                // recorded here too; it was not, since ReExport answered false for `""`, so its request was added when
                // the exports were declared, after the imports' requests, and an attribute on it was not refused, and
                // `export {} from ""` recorded no request at all).
                case ExportNamedDeclaration or ExportAllDeclaration when ReExport(statement, out var from, out var attributes):
                    RequestIndex(
                        build,
                        JsFormat.TypedSpecifier(
                            from, AttributeType(JsTreeFacts.At(statement), attributes, refuse: true)));
                    break;

                default:
                    break;
            }
        }
    }

    /// <summary>
    /// The module type an attributes clause asks for: empty for none, or
    /// <see cref="JsFormat.JsonModuleType"/>; every other attribute is declined.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>One attribute is honoured, and it is the one the language defines.</b> <c>type: "json"</c>
    /// asks for the module a specifier names to be loaded as a JSON document, and that request is a
    /// different module from the untyped one: the type travels with the specifier through every
    /// table that matches a request (<see cref="JsFormat.TypedSpecifier"/>), and the composition
    /// loads the text the key names as a document rather than as a program.
    /// </para>
    /// <para>
    /// <b>Every other attribute is declined, and the clause is not.</b> An attribute changes what
    /// the host LOADS, and for any key but <c>type</c>, or any type but <c>json</c>, no composition
    /// of this profile has a loader. A static import loads at compile time here - the graph is
    /// resolved before the artifact's bytes are written - so an attribute the loader cannot honour
    /// is discovered at exactly the moment an unresolvable specifier is, and the dynamic form
    /// refuses the same attribute at run time, by rejecting the promise it answered with. An empty
    /// clause asks nothing of the host and is not an attribute.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=977D18
    // Broiler-Human:        PENDING
    private string AttributeType(
        SliceSourceSpan span,
        System.Collections.Generic.IReadOnlyList<(SliceSourceSpan Span, string Key, string Value)>? attributes,
        bool refuse)
    {
        if (attributes is null || attributes.Count == 0)
        {
            return string.Empty;
        }

        var type = string.Empty;

        foreach (var attribute in attributes)
        {
            if (string.Equals(attribute.Key, "type", System.StringComparison.Ordinal) &&
                string.Equals(attribute.Value, JsFormat.JsonModuleType, System.StringComparison.Ordinal))
            {
                type = JsFormat.JsonModuleType;
                continue;
            }

            if (refuse)
            {
                Refuse(
                    span,
                    SliceSourceDiagnosticCode.UnsupportedImportAttribute,
                    "no composition of this profile can honour the import attribute `" +
                        attribute.Key + "`, so the module this clause decorates cannot be loaded");
            }

            return string.Empty;
        }

        return type;
    }

    /// <summary>The request specifier of a re-export: its specifier under the type it asks for.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=B92617
    // Broiler-Human:        PENDING
    private string TypedFrom(Statement exported)
    {
        ReExport(exported, out var from, out var attributes);
        return JsFormat.TypedSpecifier(from, AttributeType(JsTreeFacts.At(exported), attributes, refuse: false));
    }

    /// <summary>
    /// Whether an <c>export</c> re-exports from a module, by its syntax: an <c>export *</c> or an
    /// <c>export { ... }</c> written with a <c>from</c> clause, whatever specifier the clause names, the empty one
    /// included; its specifier through <see cref="JsTreeFacts.SourceOrNone"/>, and its attributes, which a re-export
    /// always has, if none.
    /// </summary>
    /// <remarks>
    /// <i>(Revised 2026-12-05, at SJL-15.4's window 2, by the owner's answer 40b of 2026-12-03, "Fix both in window
    /// 2": a re-export is judged by its syntax, as <c>DeclareExports</c> has judged it since <c>a894fd54</c>, so the
    /// two notions of a re-export agree. The summary read "Whether an <c>export</c> re-exports from a module, its
    /// specifier through ...", the criterion "an export with a non-empty specifier is not a re-export, one written
    /// from the empty string or with no specifier is, or its attributes differ from the wide parser's", and the answer
    /// was "return from.Length != 0;", false for a re-export from <c>""</c>, whose request <c>DeclareImports</c> and
    /// <see cref="Requests"/> therefore left out.)</i>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=5BE60F
    // Broiler-Falsified-If: an export written with a from clause is not a re-export, whatever its specifier, the empty one included, one with no from clause is, or its attributes differ from the wide parser's
    // Broiler-Human:        PENDING
    private static bool ReExport(
        Statement statement,
        out string from,
        out System.Collections.Generic.IReadOnlyList<(SliceSourceSpan Span, string Key, string Value)>? attributes)
    {
        switch (statement)
        {
            case ExportNamedDeclaration { Declaration: null, Source: not null } export:
                from = JsTreeFacts.SourceOrNone(export.Source);
                attributes = JsTreeFacts.Attributes(export.Attributes);
                return true;
            case ExportAllDeclaration export:
                from = JsTreeFacts.SourceOrNone(export.Source);
                attributes = JsTreeFacts.Attributes(export.Attributes);
                return true;
            default:
                from = string.Empty;
                attributes = null;
                return false;
        }
    }

    /// <summary>
    /// Whether every attribute of a request's clause is one a composition of this profile can honour: none, or
    /// <c>type: "json"</c> (<see cref="AttributeType"/>'s rule, which refuses every other one).
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=5C2918
    // Broiler-Human:        PENDING
    private static bool HonoursEvery(
        System.Collections.Generic.IReadOnlyList<(SliceSourceSpan Span, string Key, string Value)>? attributes)
    {
        if (attributes is null)
        {
            return true;
        }

        foreach (var attribute in attributes)
        {
            if (!string.Equals(attribute.Key, "type", System.StringComparison.Ordinal) ||
                !string.Equals(attribute.Value, JsFormat.JsonModuleType, System.StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=C59449
    // Broiler-Human:        PENDING
    private uint RequestIndex(ModuleBuild build, string specifier)
    {
        for (var index = 0; index < build.Requests.Count; index++)
        {
            if (string.Equals(build.Requests[index], specifier, System.StringComparison.Ordinal))
            {
                return (uint)index;
            }
        }

        build.Requests.Add(specifier);
        build.RequestKeys.Add(Resolved(build, specifier));
        return (uint)(build.Requests.Count - 1);
    }

    /// <summary>
    /// The key the composition resolved a specifier to, or the specifier itself when it named none.
    /// </summary>
    /// <remarks>
    /// <b>An unresolved specifier is recorded verbatim rather than refused here, and the artifact is
    /// then refused by the verifier.</b> Resolution is not this component's, so a specifier with no
    /// resolution is a producer that did not finish its own job - and the honest place to say so is
    /// the pass that looks at the whole graph, which answers that the request names no module the
    /// artifact carries. Inventing a source diagnostic for it would blame the program for something
    /// its text cannot express.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=B16A76
    // Broiler-Human:        PENDING
    private static string Resolved(ModuleBuild build, string specifier)
    {
        if (build.Unit?.Requests is { } requests)
        {
            foreach (var request in requests)
            {
                if (string.Equals(request.Specifier, specifier, System.StringComparison.Ordinal))
                {
                    return request.Key;
                }
            }
        }

        return specifier;
    }

    /// <summary>
    /// Declares every slot the module's own environment holds, before any code is emitted.
    /// </summary>
    /// <param name="unit">
    /// What the shared model found the module's top level declares, read through JsModelView (revised 2026-12-05, at
    /// SJL-15.4's window 2, reading PR-W2-10: it read "What the binder found the module's top level declares.").
    /// </param>
    /// <param name="body">The module's statements, whose default export binds a slot of its own.</param>
    /// <param name="build">The module being built.</param>
    /// <remarks>
    /// The <c>var</c> names are answered so the initialiser can set them to <c>undefined</c>; the
    /// lexical ones are declared and left uninitialised, which is the temporal dead zone and is what
    /// an importer that reads too early has to meet.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=72C5B6
    // Broiler-Human:        PENDING
    private System.Collections.Generic.IReadOnlyList<string> DeclareModuleBindings(
        JsModelView.HoistingScope unit,
        System.Collections.Generic.IReadOnlyList<Statement> body,
        ModuleBuild build)
    {
        // THE MODULE'S `var` NAMES AND FUNCTION DECLARATIONS ARE THE SHARED MODEL'S, read through JsModelView
        // from its top level with each exported declaration in the export's place (revised 2026-12-05, at
        // SJL-15.4's window 2, reading PR-W2-10: it read "ARE THE BINDER'S (SJL-12.6 item 1)").
        var names = unit.VarNames;
        var functions = unit.Functions;

        foreach (var name in names)
        {
            Declared(build, name, constant: false);
        }

        // A FUNCTION, A CLASS, A `let` AND A `const` OF THIS MODULE ARE ITS LEXICAL DECLARATIONS
        // (16.2.1.1), where a script's top level would let the later declaration win. The library
        // refuses, with the import collisions below, before any of the module is lowered, what the
        // lowering checked here before (revised 2026-12-05, at SJL-15.4's window 2, reading PR-W2-10: it
        // read "The binder checked, with the import collisions below, before any of the module was lowered
        // (SJL-12.6 item 2), what the lowering checked here before"): a function or lexical name declared twice,
        // and a function, `let` or `const` that is also a `var` - a class of a `var`'s name is not
        // checked, as it never was. What is left here declares the slots, in the order they always
        // had.
        foreach (var function in functions)
        {
            build.Functions.Add(function);
            Declared(build, NameOf(function), constant: false);
        }

        // A CLASS DECLARATION IS A LEXICAL DECLARATION OF THIS MODULE, and it needs its slot before
        // the body runs for the same reason a `let` does: an importer may hold a live binding to
        // it, and the slot it reads through has to exist and be uninitialised until the class is
        // evaluated. A DESTRUCTURING DECLARATOR DECLARES EVERY NAME IN ITS PATTERN, each where the
        // shared model's reading of the module's declarations lists it (revised 2026-12-05, at SJL-15.4's
        // window 2, reading PR-W2-10: it read "each where the binder's reading of the module's declarations
        // lists it").
        foreach (var declaration in view.ModuleDeclarations)
        {
            Declared(build, declaration.Name, declaration.Constant);
        }

        // `export default <expression>` binds a slot with a name no source can write, so nothing
        // it collides with can be declared and no collision check is owed for it.
        foreach (var statement in body)
        {
            if (statement is ExportDefaultDeclaration { Declaration: Expression })
            {
                build.Scope.Declare(DefaultBindingName, constant: false);
            }
        }

        return names;
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=CC526A
    // Broiler-Human:        PENDING
    private void Declared(ModuleBuild build, string name, bool constant)
    {
        if (name.Length == 0)
        {
            return;
        }

        if (build.Imports.ContainsKey(name))
        {
            throw BinderAdmitted(default, "`" + name + "`, both imported and declared");
        }

        build.Scope.Declare(name, constant);
    }

    /// <summary>Records what the module publishes.</summary>
    /// <remarks>
    /// A name published twice, and a local export no declaration or import binds, are early errors
    /// the library refuses before any of the module is lowered; the lowering only asserts them
    /// (<see cref="BinderAdmitted"/>). <i>(Revised 2026-12-05, at SJL-15.4's window 2, reading PR-W2-10: it read
    /// "are early errors the binder refuses before any of the module is lowered (SJL-12.6 item 2)"; the binder went
    /// at 53eaf9b1, and the library has refused them since.)</i>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=A5AB2C
    // Broiler-Human:        PENDING
    private void DeclareExports(
        System.Collections.Generic.IReadOnlyList<Statement> body, ModuleBuild build)
    {
        foreach (var exported in body)
        {
            // (Revised 2026-12-05, at SJL-15.4's window 2, the leftover L5: JsTreeFacts.Exports answers no specifier
            // now, so this call passes none; it read "JsTreeFacts.Exports(exported, unitParse.Tokens, out _)", whose
            // "out _" the remark below quotes as "out var from".)
            if (JsTreeFacts.Exports(exported, unitParse.Tokens) is not { } specifiers)
            {
                continue;
            }

            if (exported is ExportAllDeclaration && specifiers.Count == 0)
            {
                build.StarExports.Add(RequestIndex(build, TypedFrom(exported)));
                continue;
            }

            foreach (var specifier in specifiers)
            {
                if (!build.ExportNames.Add(specifier.Exported))
                {
                    throw BinderAdmitted(
                        specifier.Span, "the export name `" + specifier.Exported + "`, published twice");
                }

                // (Revised 2026-12-02, at SJL-15.3's window 1, after CI's source fuzz on PR #240 found
                // `export {a as in} from "";` thrown at: AN EXPORT WRITTEN WITH A `from` CLAUSE IS AN INDIRECT
                // EXPORT BY ITS SYNTAX, whatever specifier the clause names. The pinned edition reads the entry's
                // module request off the clause ("Let module be the sole element of the ModuleRequests of
                // ExportDeclaration", ExportEntries of `export ExportFromClause FromClause`), and the SV of `""` is a
                // specifier like any other, so the entry is an indirect one and its local name need not be
                // declared. The test read "if (from.Length != 0)", on the specifier JsTreeFacts.SourceOrNone reads
                // `from ""` and no `from` alike as, so a re-export from `""` was taken for a local export of a name
                // nothing declares: the binder refused it so (ExportNameNotDeclared) until 53eaf9b1 deleted it, and
                // after that this lowering threw. It now takes the request path `export * from ""` already took,
                // through TypedFrom and RequestIndex; the statement above read "out var from" for that test.)
                if (exported is ExportAllDeclaration or ExportNamedDeclaration { Source: not null })
                {
                    var request = RequestIndex(build, TypedFrom(exported));

                    build.IndirectExports.Add(
                        new JsIndirectExportRow(
                            InternedName(specifier.Exported),
                            request,
                            specifier.Local == StarName
                                ? 0u
                                : InternedName(specifier.Local),
                            specifier.Local == StarName
                                ? JsFormat.ImportKind.Namespace
                                : JsFormat.ImportKind.Named));

                    continue;
                }

                // RE-EXPORTING AN IMPORT IS AN INDIRECT EXPORT AND NOT A LOCAL ONE. `import { a }
                // from './m'; export { a };` publishes the binding of the OTHER module, and
                // copying its value into a slot of this one would be the stale copy again - so it
                // is recorded as the indirection it is and resolved with the graph.
                if (build.Imports.TryGetValue(specifier.Local, out var entry))
                {
                    var row = importEntries[entry];

                    build.IndirectExports.Add(
                        new JsIndirectExportRow(
                            InternedName(specifier.Exported),
                            row.RequestIndex,
                            row.NameConstant,
                            row.Kind));

                    continue;
                }

                if (!build.Scope.TryGet(specifier.Local, out var slot, out _))
                {
                    throw BinderAdmitted(
                        specifier.Span, "the export of `" + specifier.Local + "`, which nothing declares");
                }

                build.LocalExports.Add(
                    new JsLocalExportRow(InternedName(specifier.Exported), (uint)slot));
            }
        }
    }

    /// <summary>
    /// Emits the unit that initialises the module's environment before anything is evaluated.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=106319
    // Broiler-Human:        PENDING
    private int EmitModuleInitialiser(
        ProgramNode program,
        ModuleBuild build,
        System.Collections.Generic.IReadOnlyList<string> variables)
    {
        var index = units.Count;
        buffer = new UnitBuffer(0, JsFormat.FunctionFlags.ProgramBody | JsFormat.FunctionFlags.Strict);
        units.Add(buffer);
        Position(ProgramSpan(program));

        foreach (var name in variables)
        {
            if (!build.Scope.TryGet(name, out var slot, out _))
            {
                continue;
            }

            Emit(JsOpcode.LoadUndefined);
            EmitScoped(JsOpcode.InitialiseScoped, 0, slot);
        }

        foreach (var function in build.Functions)
        {
            if (!build.Scope.TryGet(NameOf(function), out var slot, out _))
            {
                continue;
            }

            Emit(JsOpcode.Closure, (ushort)CompileFunction(function, JsTreeFacts.At(function), NameOf(function)));
            EmitScoped(JsOpcode.InitialiseScoped, 0, slot);
        }

        Emit(JsOpcode.ReturnUndefined);
        return index;
    }

    /// <summary>Emits the module's body, which is its statements minus the declarations.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=425C87
    // Broiler-Human:        PENDING
    private int EmitModuleBody(ProgramNode program, ModuleBuild build)
    {
        var index = units.Count;

        // A MODULE THAT AWAITS IS ENTERED AS AN ASYNC FRAME, and that is the only difference
        // top-level `await` makes to the lowering. The body is the same instructions either way;
        // what the flag decides is whether the linker enters it through the async driver - which
        // can suspend and be resumed by a job - or runs it straight through on the native stack,
        // which cannot.
        var flags = JsFormat.FunctionFlags.ProgramBody | JsFormat.FunctionFlags.Strict;

        if (awaited)
        {
            flags |= JsFormat.FunctionFlags.Async;
        }

        buffer = new UnitBuffer(0, flags);
        units.Add(buffer);

        var completion = build.Scope.Declare("#completion", constant: false);
        Emit(JsOpcode.LoadUndefined);
        EmitScoped(JsOpcode.InitialiseScoped, 0, completion);

        // A MODULE'S OWN RESOURCES ARE DISPOSED WHEN ITS BODY ENDS, before the module's evaluation
        // settles - which, for an `await using`, is after the awaits the disposal owes. The body is
        // then an async unit because the parser saw the declaration as a top-level await.
        var resources = UsingIn(program.Body, out var first);
        var disposal = resources == JsDisposal.None
            ? null
            : BeginDisposal(first, resources == JsDisposal.Async);

        // THE DIRECTIVE PROLOGUE IS NOT COMPILED, as the wide parser kept it apart from the body.
        for (var at = JsTreeFacts.PrologueLength(program.Body); at < program.Body.Count; at++)
        {
            var statement = program.Body[at];

            switch (statement)
            {
                // An `import` declaration has no run-time behaviour of its own: the request is in
                // the record and the binding is an indirection. A `function` declaration was
                // already given its closure by the initialiser.
                case ImportDeclaration:
                case FunctionDeclaration:
                    break;

                case ExportNamedDeclaration { Declaration: FunctionDeclaration }:
                case ExportDefaultDeclaration { Declaration: FunctionDeclaration }:
                case ExportNamedDeclaration { Declaration: null }:
                case ExportAllDeclaration:
                    break;

                case ExportNamedDeclaration { Declaration: { } declared }:
                    CompileStatement(declared, completion);
                    break;

                case ExportDefaultDeclaration { Declaration: ClassDeclaration declared }:
                    CompileStatement(declared, completion);
                    break;

                case ExportDefaultDeclaration { Declaration: Expression value }:
                {
                    // AN ANONYMOUS FUNCTION EXPORTED AS THE DEFAULT IS NAMED `default`, which the
                    // language states as a step of the export's own evaluation rather than as a
                    // property of the function - so the name has to be applied here, where the
                    // export is, and not in the general lowering of a function expression.
                    // A CLASS IS NAMED THE SAME WAY, and `export default (class { })` reaches here
                    // as a class expression: until 2026-10-04 only a function was (JSC-255).
                    CompileNamedValue(value);

                    EmitScoped(
                        JsOpcode.InitialiseScoped,
                        0,
                        build.Scope.SlotOf(DefaultBindingName));

                    break;
                }

                default:
                    CompileStatement(statement, completion);
                    break;
            }
        }

        if (disposal is not null)
        {
            EndDisposal(disposal);
        }

        EmitScoped(JsOpcode.LoadScoped, 0, completion);
        Emit(JsOpcode.Return);
        return index;
    }

    /// <summary>The binding an <c>export default</c> of an expression creates, which no source can write.</summary>
    /// <remarks>
    /// It was the wide parser's <c>JsParser.DefaultBindingName</c>, then step 1's <c>JsModuleNames</c>'s, and
    /// moves to the lowering's module code at SJL-13.3's step 2 (JSD-0083, decision D20).
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=8B78FE
    // Broiler-Human:        PENDING
    internal const string DefaultBindingName = "*default*";

    /// <summary>The local name of <c>export * as name from</c>'s namespace, which no source can write.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=828A3E
    // Broiler-Human:        PENDING
    internal const string StarName = "*";
}
