// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   28
// Annotated:        28/28
// Exempt:           26
// Human-reviewed:   0/28
// IP risk:          None
// Security risk:    High
// Criteria:         10/9
// Resource impact:  3/10 max
// Unverified:       28
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.ECMAScript.Semantics;
using Broiler.ECMAScript.Syntax;

namespace Broiler.VM.Profile.JavaScript.Compiler;

/// <summary>
/// The wide lowering's view of the shared library's semantic model (SJL-15.3, window 1, JSD-0088 X6): the
/// questions the binder answered, answered by lookups on the model the parse built.
/// </summary>
/// <remarks>
/// <para>
/// <b>IT LOOKS UP AND RECOMPUTES NOTHING</b> (JSD-0088's falsifier, "a fact it names that the lowering still
/// computes for itself after window 1"). Every list it answers is a scope's own <see cref="Scope.Declarations"/>,
/// filtered by kind and read in the model's order, which is source order (decision D10): the order the binder's
/// walks produced, which is the order the lowering allocates its slots in, so no slot moves. What it adds to the
/// model is the node a declaration's name stands in: the function whose name it is, or the statement that declares
/// it, which the tree holds and the model's declaration names by its identifier.
/// </para>
/// <para>
/// <b>No shared type crosses the assembly's surface</b> (rule I6): the view is internal and sealed, and is made per
/// unit, from the unit's parse, and dropped with the compiler that asked for it.
/// </para>
/// <para>
/// <b>Every table is keyed by node identity.</b> The nodes are records, whose equality is their content, so each table
/// here uses <see cref="System.Collections.Generic.ReferenceEqualityComparer"/>.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=3; Fingerprint=3B79EF
// Broiler-Falsified-If: a list the view answers holds a name, a function or an alias the model's scope does not, or in an order other than the scope's, or the view computes a fact the model answers
// Broiler-Human:        PENDING
internal sealed class JsModelView
{
    /// <summary>The model the view reads.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=0D786F
    // Broiler-Human:        PENDING
    private readonly SemanticModel model;

    /// <summary>Each scope of the tables' kinds, by its node, the program's, a function's, a block's and a switch's.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=F229B2
    // Broiler-Human:        PENDING
    private readonly System.Collections.Generic.Dictionary<SyntaxNode, Scope> scopes =
        new(System.Collections.Generic.ReferenceEqualityComparer.Instance);

    /// <summary>Each function the model holds facts for, by the identifier that names it.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=B67360
    // Broiler-Human:        PENDING
    private readonly System.Collections.Generic.Dictionary<SyntaxNode, FunctionNode> functions =
        new(System.Collections.Generic.ReferenceEqualityComparer.Instance);

    /// <summary>The block-level declarations whose Annex B alias the model admits, by the declaration's statement.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=745D7A
    // Broiler-Human:        PENDING
    private readonly System.Collections.Generic.HashSet<FunctionDeclaration> aliased =
        new(System.Collections.Generic.ReferenceEqualityComparer.Instance);

    /// <summary>The hoisting scopes already answered, by node, so that a finally body compiled twice asks once.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=B966F6
    // Broiler-Human:        PENDING
    private readonly System.Collections.Generic.Dictionary<SyntaxNode, HoistingScope> hoisting =
        new(System.Collections.Generic.ReferenceEqualityComparer.Instance);

    /// <summary>The Annex B aliases of each hoisting scope, by the scope's node, in the model's scope order.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=70762F
    // Broiler-Human:        PENDING
    private readonly System.Collections.Generic.Dictionary<SyntaxNode, System.Collections.Generic.List<string>> aliases =
        new(System.Collections.Generic.ReferenceEqualityComparer.Instance);

    /// <summary>Whether each hoisting scope's <c>arguments</c> alias is made by name, by the scope's node, as answered.</summary>
    /// <remarks>Added 2026-12-01, at SJL-15.3's window 1, under the owner's answer 34.</remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=E0EA3F
    // Broiler-Human:        PENDING
    private readonly System.Collections.Generic.Dictionary<SyntaxNode, bool> byName =
        new(System.Collections.Generic.ReferenceEqualityComparer.Instance);

    /// <summary>The class or function an <c>export default</c> declares without a name, from the model's declaration.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=4D1BC4
    // Broiler-Human:        PENDING
    private readonly SyntaxNode? anonymousDefault;

    /// <summary>Builds the view of one unit's model.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=C714E4
    // Broiler-Human:        PENDING
    private JsModelView(SemanticModel model, ProgramNode program)
    {
        this.model = model;

        foreach (var facts in model.Functions)
        {
            if (facts.Node is FunctionNode { Name: { } name } function)
            {
                functions[name] = function;
            }
        }

        foreach (var scope in model.Scopes)
        {
            if (scope.Kind is ScopeKind.Script or ScopeKind.Module or ScopeKind.Function or ScopeKind.StaticBlock
                or ScopeKind.Block or ScopeKind.Switch)
            {
                scopes.TryAdd(scope.Node, scope);
            }

            if (scope.Kind == ScopeKind.Module)
            {
                foreach (var declaration in scope.Declarations)
                {
                    if (declaration is { Kind: BindingKind.ExportDefault, Node: ExportDefaultDeclaration exported })
                    {
                        anonymousDefault = exported.Declaration switch
                        {
                            FunctionDeclaration declared => declared.Function,
                            ClassDeclaration declared => declared.Class,
                            _ => null,
                        };
                    }
                }
            }
        }

        // THE ALIASES ARE READ IN THE MODEL'S SCOPE ORDER, a scope before the scopes inside it and each scope's
        // declarations in source order: the order the binder's scan judged them in, a block's own declarations
        // before anything inside it, which is the order the lowering declares them in.
        foreach (var scope in model.Scopes)
        {
            if (scope.Kind is not (ScopeKind.Block or ScopeKind.Switch))
            {
                continue;
            }

            foreach (var declaration in scope.Declarations)
            {
                if (!declaration.IsBlockFunction || model.AnnexBAlias(declaration) is null ||
                    StatementOf(scope, declaration) is not { } statement)
                {
                    continue;
                }

                aliased.Add(statement);

                // (Noted 2026-11-30, after review: the owner is the hoisting scope the block or switch scope sits in, the
                // model's own scope chain walked up to it. The model's alias decision says THAT the block function is
                // aliased; the scope that owns the alias's binding is the one the lowering declares it in, and the walk
                // reads the model's parent links, deciding nothing the model decides. Reading the owner from the
                // Declaration that AnnexBAlias returns was the alternative not taken.)
                var owner = VariableScopeOf(scope).Node;

                if (!aliases.TryGetValue(owner, out var names))
                {
                    aliases[owner] = names = [];
                }

                names.Add(declaration.Name);
            }
        }

        Program = Hoisted(program, FactsOf(program).IsStrict);
        ModuleDeclarations = ModuleDeclarationsOf(program);
    }

    /// <summary>The view of one unit's model; the unit's parse must have asked for it and been admitted.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=87822E
    // Broiler-Falsified-If: a unit whose parse carries no model is answered with a view rather than refused as the lowering's defect
    // Broiler-Human:        PENDING
    internal static JsModelView Of(JsFrontend.Parsed parsed) =>
        new(parsed.Model ?? throw new System.InvalidOperationException(
                "the unit's parse carries no semantic model; the lowering asked for a view of a unit it did not parse with one"),
            parsed.Tree!);

    /// <summary>What the unit's own top level declares, and the strictness it is lowered under.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=E57119
    // Broiler-Human:        PENDING
    internal HoistingScope Program { get; }

    /// <summary>What a module's top level declares lexically, each class, <c>let</c> and <c>const</c> name, in source order.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=31DBB9
    // Broiler-Human:        PENDING
    internal System.Collections.Generic.IReadOnlyList<ModuleDeclaration> ModuleDeclarations { get; }

    /// <summary>A declared function's name, as the wide parser named it: its own, <c>default</c>, or empty.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=951EE3
    // Broiler-Human:        PENDING
    internal string NameOf(FunctionNode function) =>
        JsTreeFacts.DeclaredName(function.Name, function, anonymousDefault);

    /// <summary>A class's name, as the wide parser named it: its own, <c>default</c>, or empty.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=121307
    // Broiler-Human:        PENDING
    internal string NameOf(ClassNode definition) =>
        JsTreeFacts.DeclaredName(definition.Name, definition, anonymousDefault);

    /// <summary>What a function's, a static block's or a field initialiser's body declares, and its strictness.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=54251C
    // Broiler-Human:        PENDING
    internal HoistingScope Body(SyntaxNode function) => Hoisted(function, FactsOf(function).IsStrict);

    /// <summary>The model's facts of one function, static block, initialised field or program.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=494BD8
    // Broiler-Human:        PENDING
    internal FunctionFacts FactsOf(SyntaxNode function) => model.FactsOf(function);

    /// <summary>The model's environment facts of one function or static block.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=B9D2CF
    // Broiler-Human:        PENDING
    internal EnvironmentFacts EnvironmentOf(SyntaxNode function) => model.EnvironmentOf(function);

    /// <summary>What one block's statement list declares: a block, a <c>try</c> or <c>finally</c> block, a catch block, or an <c>if</c> clause that is a function declaration.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=45E627
    // Broiler-Human:        PENDING
    internal Declarations Block(SyntaxNode block) => DeclarationsOf(block);

    /// <summary>What a <c>switch</c>'s clauses declare, which are one statement list and one record.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=A382D1
    // Broiler-Human:        PENDING
    internal Declarations Switch(SwitchStatement switched) => DeclarationsOf(switched);

    /// <summary>Whether the model gives a block-level function declaration a <c>var</c>-scoped binding too (Annex B.3.3).</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=3692F7
    // Broiler-Falsified-If: a block-level declaration is answered admitted where the model gives it no alias, or not admitted where it gives one
    // Broiler-Human:        PENDING
    internal bool AdmitsAnnexB(FunctionDeclaration declaration) => aliased.Contains(declaration);

    /// <summary>
    /// The loop a <c>continue</c> continues, the shared model's <c>TargetOf</c> (hand-off H20, correspondence row LB1): a
    /// label of a loop's label set names that loop; <see langword="null"/> where the model names none.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=25FCFB
    // Broiler-Falsified-If: a continue is answered a statement other than the iteration statement the model's TargetOf names
    // Broiler-Human:        PENDING
    internal Statement? ContinueTarget(ContinueStatement jump) => model.TargetOf(jump)?.Statement;

    /// <summary>
    /// The name the model's named evaluation passes an anonymous function, arrow or class definition, read through any
    /// parentheses (correspondence row NE1; <c>SemanticModel.NamedEvaluationName</c>), or the empty string where the
    /// model passes none: where the value is no anonymous definition, where the site is no named evaluation, and where
    /// the name is a computed key's, known only at run time (<see cref="NamedByKey"/>).
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=140BB3
    // Broiler-Falsified-If: a value is answered a name other than the model's NamedEvaluationName of its definition, or a name where the model gives none
    // Broiler-Human:        PENDING
    internal string NamedEvaluationName(Expression written) =>
        DefinitionOf(written) is { } definition ? model.NamedEvaluationName(definition) ?? string.Empty : string.Empty;

    /// <summary>
    /// Whether the model names an anonymous function, arrow or class definition by a computed key's value at run time, an
    /// object literal's <c>[k]: f</c> or a class field's <c>[k] = f</c> (correspondence row NE1;
    /// <c>SemanticModel.NamedEvaluationKey</c>).
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=4BE75D
    // Broiler-Falsified-If: a value is answered named by its key where the model's NamedEvaluationKey gives no key, or not where it gives one
    // Broiler-Human:        PENDING
    internal bool NamedByKey(Expression written) =>
        DefinitionOf(written) is { } definition && model.NamedEvaluationKey(definition) is not null;

    /// <summary>The node the model's named evaluation is keyed by: an anonymous definition's function or class, through parentheses.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=F74393
    // Broiler-Human:        PENDING
    private static SyntaxNode? DefinitionOf(Expression written) => JsTreeFacts.Unwrap(written) switch
    {
        FunctionExpression { Function.Name: null } function => function.Function,
        ArrowFunctionExpression arrow => arrow.Function,
        ClassExpression { Class.Name: null } definition => definition.Class,
        _ => null,
    };

    /// <summary>
    /// Whether the shared model resolves a name the lowering meets dynamically, through a <c>with</c> object or a sloppy
    /// direct <c>eval</c>'s variables (<c>SemanticModel.Resolve</c>, <c>ResolutionKind.Dynamic</c>; correspondence rows RS1
    /// and RS2), and whether a direct eval's variables are among the records the search passes. A name the model resolves
    /// statically, to the global object or through eval code's caller is not searched for.
    /// </summary>
    /// <remarks>
    /// <b>The reference is the node the name is written as</b>: an identifier reference, a binding identifier, or an
    /// assignment pattern's leaf, seen through its parentheses. A node that is none of them is the lowering's defect.
    /// </remarks>
    /// <remarks>
    /// <b>An <c>arguments</c> binding a block function's evaluation may create is the lowering's Annex B alias</b>
    /// (correction of 2026-11-30, after review): the model answers such a name <see cref="ResolutionKind.Dynamic"/>, with
    /// the variable environment's scope as an entry whose reason is <see cref="DynamicReason.BlockFunction"/> (Annex B.3.2,
    /// FunctionDeclarationInstantiation step 32.a.i.2.c), and the lowering declares the alias the model's
    /// <c>AnnexBAlias</c> answers in that function's record, as it did before window 1. So the entries searched are those
    /// before the first that stands for a function whose record holds an <c>arguments</c> alias, and every other entry
    /// that is not a <c>with</c> scope is searched only where a sloppy direct eval may add to it, as the model's entry
    /// contract tells the two apart (<c>EnvironmentOf(entry.Node)</c>'s <c>DirectEvalInParameters</c> and
    /// <c>DirectEvalInBody</c>); an answer with no searched entry is lowered statically.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=334D9C
    // Broiler-Falsified-If: a name the model resolves dynamically through a with scope or a sloppy direct eval's variables before the lowering's Annex B alias of arguments, or past the gates asked about, is answered static, one it resolves otherwise is answered dynamic, or a search that passes a direct eval's variables is answered as passing none
    // Broiler-Human:        PENDING
    // (Revised 2026-11-30, after review, at SJL-15.3's window 1: every Dynamic answer was answered searched, and every
    // entry that is not a with scope as a direct eval's variables, so an `arguments` the model answers dynamic through a
    // block function's entry alone (an arrow's, or a function's with parameter expressions) reached the lowering's
    // defect, which its parent compiled. The Falsified-If read "a name the model resolves dynamically is answered static,
    // one it resolves otherwise is answered dynamic, or a search that passes a direct eval's variables is answered as
    // passing none".)
    // (Revised 2026-12-01, at SJL-15.3's window 1, under the owner's answer 32: the lowering's alias of `arguments` in an
    // arrow, or in a body beside parameter expressions, is a binding the block function's evaluation makes, read through a
    // gate (JsCompiler.EmitArgumentsGate); a read that finds it not made asks again with the gates it has passed, and is
    // answered from the entries past them. The signature read "ResolvesDynamically(SyntaxNode reference, out bool
    // throughEval)", which is gates 0, and the criterion lacked ", or past the gates asked about".)
    internal bool ResolvesDynamically(SyntaxNode reference, int gates, out bool throughEval)
    {
        var (resolution, name) = reference switch
        {
            Identifier identifier => (model.Resolve(identifier), identifier.Name),
            BindingIdentifier binding => (model.Resolve(binding), binding.Name),
            TargetPattern { Target: var written } when JsTreeFacts.Unwrap(written) is Identifier identifier =>
                (model.Resolve(identifier), identifier.Name),
            Expression written when JsTreeFacts.Unwrap(written) is Identifier identifier => (model.Resolve(identifier), identifier.Name),
            _ => throw new System.InvalidOperationException(
                "the lowering asked the model's resolution of a node that names no binding, at " +
                    JsTreeFacts.At(reference).Line + ":" + JsTreeFacts.At(reference).Column),
        };

        throughEval = false;

        if (resolution.Kind != ResolutionKind.Dynamic)
        {
            return false;
        }

        var searched = false;
        var passed = 0;

        foreach (var dynamic in resolution.DynamicScopes)
        {
            // (Revised 2026-12-01, at SJL-15.3's window 1, under the owner's answer 34: an alias made by name, among the
            // record's eval variables (ArgumentsAliasByName), is no gate and no end of the search: its record is searched
            // as a direct eval's variables are, and the entries past it after it. The line read "var owns = name ==
            // "arguments" && aliases.TryGetValue(dynamic.Node, out var owned) && owned.Contains(name);".)
            var owner = name == "arguments" && aliases.TryGetValue(dynamic.Node, out var owned) && owned.Contains(name);
            var named = owner && ArgumentsAliasByName(dynamic.Node);
            var owns = owner && !named;

            // THE GATES A READ HAS PASSED, AND THE ENTRIES BEFORE THEM, WERE ANSWERED BY THE ASKS BEFORE THIS ONE.
            if (passed < gates)
            {
                if (owns)
                {
                    passed++;
                }

                continue;
            }

            if (dynamic.Kind == ScopeKind.With)
            {
                searched = true;
                continue;
            }

            // THE LOWERING'S ALIAS OF `arguments` IS WHERE ITS SEARCH STOPS: the record of the function this entry
            // stands for holds the binding, and the entries past it are past the binding.
            if (owns)
            {
                break;
            }

            if (named)
            {
                searched = true;
                throughEval = true;
                continue;
            }

            if (name == "arguments" && !GainsByEval(dynamic))
            {
                break;
            }

            searched = true;
            throughEval = true;
        }

        return searched;
    }

    /// <summary>
    /// Whether the <c>arguments</c> alias of the hoisting scope <paramref name="node"/> owns is made by name, among the
    /// record's eval variables, rather than in a slot behind a gate: where a direct-<c>eval</c> candidate of the model's
    /// (<c>SemanticModel.DirectEvalCalls</c>) stands in the function's code, its nested code included, so that eval code
    /// may read or write the record by name.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Added 2026-12-01, at SJL-15.3's window 1, under the owner's answer 34. <b>Eval code reads a record through its
    /// scope map, by name, and never through a gate</b>: an alias kept in a slot the map names is seen by eval code before
    /// the declaration has made it, and one kept out of the map is never seen. Made by name where an evaluation's
    /// <c>var</c> is made, the binding is seen by eval code exactly from the declaration on, and the lowering's own reads
    /// search the record for it as they search a direct eval's variables (<see cref="ResolvesDynamically"/>).
    /// </para>
    /// <para>
    /// The model's <c>DirectEvalOrWithWithin</c> is asked first and is the model's transitive fact; the candidates' places
    /// tell the direct evals from the <c>with</c> statements it also counts, so a function that holds a <c>with</c> and no
    /// eval keeps its gate. Deciding on <c>DirectEvalOrWithWithin</c> alone was the alternative not taken: it is wider,
    /// and moves the gated functions that hold only a <c>with</c>, which need no eval variable.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=563BBD
    // Broiler-Falsified-If: an alias of arguments is answered by name where no direct-eval candidate stands in its function's code or nested code, or answered not by name where one does
    // Broiler-Human:        PENDING
    internal bool ArgumentsAliasByName(SyntaxNode node)
    {
        if (byName.TryGetValue(node, out var known))
        {
            return known;
        }

        var answer = false;

        if (aliases.TryGetValue(node, out var owned) && owned.Contains("arguments") &&
            node is FunctionNode && model.EnvironmentOf(node).DirectEvalOrWithWithin)
        {
            var start = node.Span.Offset;
            var end = JsTreeFacts.EndOf(node);

            foreach (var call in model.DirectEvalCalls)
            {
                if (call.Span.Offset >= start && JsTreeFacts.EndOf(call) <= end)
                {
                    answer = true;
                    break;
                }
            }
        }

        byName[node] = answer;
        return answer;
    }

    /// <summary>
    /// Whether a dynamic entry that is not a <c>with</c> scope stands for an environment a sloppy direct <c>eval</c> may add
    /// to, as the model's entry contract reads it: a <see cref="ScopeKind.Parameters"/> entry where the function's
    /// parameters hold such a call, or its body does and the variable environment is not separate; any other entry where
    /// the function's body holds one. An entry that is neither may gain <c>arguments</c> alone, by a block function.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=858675
    // Broiler-Falsified-If: an entry the model adds for a sloppy direct eval is answered false, or one it adds for a block function's arguments alone is answered true
    // Broiler-Human:        PENDING
    private bool GainsByEval(Scope entry)
    {
        var environment = model.EnvironmentOf(entry.Node);

        return entry.Kind == ScopeKind.Parameters
            ? environment.DirectEvalInParameters ||
                (environment.DirectEvalInBody && !model.FactsOf(entry.Node).HasSeparateVariableEnvironment)
            : environment.DirectEvalInBody;
    }

    /// <summary>Every private name one class body declares, in source order and once each.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=4BE2C0
    // Broiler-Human:        PENDING
    internal System.Collections.Generic.IReadOnlyList<string> PrivateNames(ClassNode definition)
    {
        var names = new System.Collections.Generic.List<string>();

        foreach (var binding in model.PrivateEnvironmentOf(definition).Names)
        {
            names.Add(binding.Name);
        }

        return names;
    }

    /// <summary>The statement list's declarations of one scope of the tables' kinds, by the scope's node.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=650469
    // Broiler-Human:        PENDING
    private Declarations DeclarationsOf(SyntaxNode node)
    {
        if (!scopes.TryGetValue(node, out var scope))
        {
            return Declarations.None;
        }

        System.Collections.Generic.List<Declaration>? lexical = null;
        System.Collections.Generic.List<FunctionDeclaration>? declared = null;

        foreach (var declaration in scope.Declarations)
        {
            switch (declaration.Kind)
            {
                case BindingKind.Let or BindingKind.Const or BindingKind.Using or BindingKind.AwaitUsing or BindingKind.Class:
                    (lexical ??= []).Add(new Declaration(declaration.Name, !declaration.IsMutable, isFunction: false));
                    break;

                case BindingKind.Function when StatementOf(scope, declaration) is { } statement:
                    (lexical ??= []).Add(new Declaration(declaration.Name, constant: false, isFunction: true));
                    (declared ??= []).Add(statement);
                    break;
            }
        }

        return new Declarations(lexical is null ? [] : [.. lexical], declared is null ? [] : [.. declared]);
    }

    /// <summary>What one hoisting scope declares, read from its scope of the model.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=FCD167
    // Broiler-Falsified-If: a hoisting scope answers a var name, a function or a lexical name its model scope does not declare, in another order or multiplicity, or Annex B aliases in strict code
    // Broiler-Human:        PENDING
    private HoistingScope Hoisted(SyntaxNode node, bool strict)
    {
        if (hoisting.TryGetValue(node, out var known))
        {
            return known;
        }

        var lexical = new System.Collections.Generic.List<Declaration>();
        var names = new System.Collections.Generic.List<string>();
        var declared = new System.Collections.Generic.List<FunctionNode>();

        if (scopes.TryGetValue(node, out var scope))
        {
            foreach (var declaration in scope.Declarations)
            {
                switch (declaration.Kind)
                {
                    case BindingKind.Var:
                        names.Add(declaration.Name);
                        break;

                    case BindingKind.Let or BindingKind.Const or BindingKind.Using or BindingKind.AwaitUsing or BindingKind.Class:
                        lexical.Add(new Declaration(declaration.Name, !declaration.IsMutable, isFunction: false));
                        break;

                    case BindingKind.Function when functions.TryGetValue(declaration.Node, out var function):
                        lexical.Add(new Declaration(declaration.Name, constant: false, isFunction: true));
                        declared.Add(function);
                        break;

                    case BindingKind.ExportDefault when declaration.Node is ExportDefaultDeclaration exported:
                        switch (exported.Declaration)
                        {
                            case FunctionDeclaration function:
                                lexical.Add(new Declaration(NameOf(function.Function), constant: false, isFunction: true));
                                declared.Add(function.Function);
                                break;

                            case ClassDeclaration definition:
                                lexical.Add(new Declaration(NameOf(definition.Class), constant: false, isFunction: false));
                                break;
                        }

                        break;
                }
            }
        }

        // (Noted 2026-11-30, after review: the strictness test is a guard and not a second decision. The model aliases no
        // block function of strict code, so the test drops nothing the model's alias decision admitted; it keeps a
        // strict body from declaring a sloppy alias if the two ever disagreed. Dropping it was the alternative not taken.)
        var owned = !strict && aliases.TryGetValue(node, out var aliased) ? aliased : [];
        var answer = new HoistingScope(
            strict,
            new Declarations([.. lexical], []),
            [.. names],
            [.. declared],
            [.. owned])
        {
            ArgumentsByName = !strict && ArgumentsAliasByName(node),
        };

        hoisting[node] = answer;
        return answer;
    }

    /// <summary>A module's top-level lexical declarations, an exported one in the export's place.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=DFC51E
    // Broiler-Human:        PENDING
    private ModuleDeclaration[] ModuleDeclarationsOf(ProgramNode program)
    {
        if (!scopes.TryGetValue(program, out var scope) || scope.Kind != ScopeKind.Module)
        {
            return [];
        }

        var declared = new System.Collections.Generic.List<ModuleDeclaration>();

        foreach (var declaration in scope.Declarations)
        {
            switch (declaration.Kind)
            {
                case BindingKind.Let or BindingKind.Const or BindingKind.Using or BindingKind.AwaitUsing or BindingKind.Class:
                    declared.Add(new ModuleDeclaration(declaration.Name, !declaration.IsMutable));
                    break;

                case BindingKind.ExportDefault when declaration.Node is ExportDefaultDeclaration { Declaration: ClassDeclaration definition }:
                    declared.Add(new ModuleDeclaration(NameOf(definition.Class), false));
                    break;
            }
        }

        return [.. declared];
    }

    /// <summary>The hoisting scope a block or <c>switch</c> scope is inside of: its nearest program, function or static block.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=E5A6EC
    // Broiler-Human:        PENDING
    private Scope VariableScopeOf(Scope scope)
    {
        var current = scope;

        while (current.Kind is not (ScopeKind.Script or ScopeKind.Module or ScopeKind.Function or ScopeKind.StaticBlock) &&
               model.ParentOf(current) is { } outer)
        {
            current = outer;
        }

        return current;
    }

    /// <summary>
    /// The statement of a block's list, or the <c>if</c> clause, that declares a function declaration of the scope, looking
    /// through labels: the tree's node the model's declaration names by its identifier.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=C7845D
    // Broiler-Human:        PENDING
    private static FunctionDeclaration? StatementOf(Scope scope, Broiler.ECMAScript.Semantics.Declaration declaration)
    {
        System.Collections.Generic.IReadOnlyList<Statement> list = scope.Node switch
        {
            BlockStatement block => block.Body,
            SwitchStatement switched => SwitchList(switched),
            FunctionDeclaration clause => [clause],
            _ => [],
        };

        foreach (var written in list)
        {
            var statement = written;

            while (statement is LabelledStatement labelled)
            {
                statement = labelled.Body;
            }

            if (statement is FunctionDeclaration { Function.Name: { } name } function &&
                ReferenceEquals(name, declaration.Node))
            {
                return function;
            }
        }

        return null;
    }

    /// <summary>A <c>switch</c>'s clauses' statements, which are one list.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=6CA61C
    // Broiler-Human:        PENDING
    private static System.Collections.Generic.List<Statement> SwitchList(SwitchStatement switched)
    {
        var all = new System.Collections.Generic.List<Statement>();

        foreach (var clause in switched.Cases)
        {
            all.AddRange(clause.Consequent);
        }

        return all;
    }

    /// <summary>One name a module's top level declares lexically.</summary>
    /// <param name="Name">The name.</param>
    /// <param name="Constant">Whether its binding is immutable: a <c>const</c> or a resource.</param>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=7460C8
    // Broiler-Human:        PENDING
    internal readonly record struct ModuleDeclaration(string Name, bool Constant);

    /// <summary>One name a statement list declares lexically.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=5735E7
    // Broiler-Human:        PENDING
    internal readonly struct Declaration
    {
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=59FF8F
        // Broiler-Human:        PENDING
        internal Declaration(string name, bool constant, bool isFunction)
        {
            Name = name;
            Constant = constant;
            IsFunction = isFunction;
        }

        /// <summary>The name.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=2FD56F
        // Broiler-Human:        PENDING
        internal string Name { get; }

        /// <summary>Whether the binding is immutable: a <c>const</c> or a resource; a class's and a function's are mutable.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=8BDC16
        // Broiler-Human:        PENDING
        internal bool Constant { get; }

        /// <summary>Whether a function declaration makes it, which a script's and an evaluated program's top level count as <c>var</c>-scoped.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=5409E3
        // Broiler-Human:        PENDING
        internal bool IsFunction { get; }
    }

    /// <summary>What one statement list declares where it stands: its lexical names, and its function declarations.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=03A603
    // Broiler-Human:        PENDING
    internal sealed class Declarations
    {
        /// <summary>A list that declares nothing.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=B7DA82
        // Broiler-Human:        PENDING
        internal static readonly Declarations None = new([], []);

        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=D294A1
        // Broiler-Human:        PENDING
        internal Declarations(Declaration[] lexical, FunctionDeclaration[] functions)
        {
            Lexical = lexical;
            Functions = functions;
        }

        /// <summary>Every name the list declares lexically, in source order and as often as it is declared.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=B578CE
        // Broiler-Human:        PENDING
        internal System.Collections.Generic.IReadOnlyList<Declaration> Lexical { get; }

        /// <summary>The named function declarations written directly in the list, looking through labels, in source order.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=064DEF
        // Broiler-Human:        PENDING
        internal System.Collections.Generic.IReadOnlyList<FunctionDeclaration> Functions { get; }
    }

    /// <summary>What one hoisting scope declares: a program's, a function's or a static block's.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=7141FB
    // Broiler-Human:        PENDING
    internal sealed class HoistingScope
    {
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=F51571
        // Broiler-Human:        PENDING
        internal HoistingScope(
            bool strict,
            Declarations topLevel,
            string[] varNames,
            FunctionNode[] functions,
            string[] annexBAliases)
        {
            Strict = strict;
            TopLevel = topLevel;
            VarNames = varNames;
            Functions = functions;
            AnnexBAliases = annexBAliases;
        }

        /// <summary>Whether the scope's code is strict, the model's fact.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=7384C1
        // Broiler-Human:        PENDING
        internal bool Strict { get; }

        /// <summary>What the scope's own statement list declares lexically, its function declarations included.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=2A94C9
        // Broiler-Human:        PENDING
        internal Declarations TopLevel { get; }

        /// <summary>Every name a <c>var</c> anywhere in the scope declares, in source order and as often as it is declared.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=A14A28
        // Broiler-Human:        PENDING
        internal System.Collections.Generic.IReadOnlyList<string> VarNames { get; }

        /// <summary>The function declarations at the scope's own top level, looking through labels, in source order.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=65D8CA
        // Broiler-Human:        PENDING
        internal System.Collections.Generic.IReadOnlyList<FunctionNode> Functions { get; }

        /// <summary>The names of the block-level declarations the model aliases in this scope (Annex B.3.3), in the model's order; none in strict code.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=D9CF15
        // Broiler-Human:        PENDING
        internal System.Collections.Generic.IReadOnlyList<string> AnnexBAliases { get; }

        /// <summary>
        /// Whether the scope's alias of <c>arguments</c> is made by name, among its record's eval variables
        /// (<see cref="ArgumentsAliasByName"/>; added 2026-12-01, at SJL-15.3's window 1, under the owner's answer 34).
        /// </summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=652033
        // Broiler-Human:        PENDING
        internal bool ArgumentsByName { get; init; }
    }
}
