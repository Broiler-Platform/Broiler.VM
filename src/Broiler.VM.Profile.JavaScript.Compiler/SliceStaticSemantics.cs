// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   66
// Annotated:        66/66
// Exempt:           28
// Human-reviewed:   0/66
// IP risk:          None
// Security risk:    High
// Criteria:         23/23
// Resource impact:  2/10 max
// Unverified:       66
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.ECMAScript.Syntax;
using Sem = Broiler.ECMAScript.Semantics;
using NumericLiteral = Broiler.ECMAScript.Syntax.NumericLiteral;

namespace Broiler.VM.Profile.JavaScript.Compiler;

// (Moved here on 2026-12-04, at SJL-15.4's window 2, from SliceSyntax.cs, whose records window 2 deletes; reading
// PR-W2-2 of bundle sjl-15-001: the wide path reads this type, so it stays, public until no public type names it.)
/// <summary>How a binding was introduced.</summary>
// Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=B9C307
// Broiler-Human:        PENDING
public enum SliceDeclarationKind
{
    /// <summary><c>var</c>: a member of the enclosing hoisting scope's <c>VarDeclaredNames</c>.</summary>
    Var = 0,

    /// <summary><c>let</c>: a member of the enclosing scope's <c>LexicallyDeclaredNames</c>.</summary>
    Let = 1,

    /// <summary><c>const</c>: lexical and immutable.</summary>
    Const = 2,
}

/// <summary>One binding: its name, how it was declared, and the frame slot it was given.</summary>
/// <remarks>
/// The slot is assigned here rather than by the lowering, because the resolution and the slot
/// allocation answer the same question - which declaration a name means - and splitting them
/// would put the answer in two places that could disagree.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=EEFECE
// Broiler-Human:        PENDING
public sealed record SliceBinding(string Name, SliceDeclarationKind Kind, int Slot);

/// <summary>
/// Identity comparison for tree nodes, which is not what a record's own equality does.
/// </summary>
/// <remarks>
/// <b>This exists because the tree is made of records and records compare by value.</b> Two
/// occurrences of the literal <c>0</c> at the same line and column are one value and two nodes;
/// a resolution table keyed by record equality would merge them, and the merge would be invisible
/// until a program had two identical subexpressions resolving to different bindings. Keying by
/// reference is the only correct answer and it has to be said out loud, because the default is
/// silently wrong here.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=3BEC56
// Broiler-Falsified-If: two distinct nodes that compare equal as records share one entry in a resolution table
// Broiler-Human:        PENDING
internal sealed class SliceNodeIdentityComparer : System.Collections.Generic.IEqualityComparer<SliceNode>
{
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=5960FA
    // Broiler-Human:        PENDING
    internal static SliceNodeIdentityComparer Instance { get; } = new();

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=2ABE04
    // Broiler-Human:        PENDING
    public bool Equals(SliceNode? left, SliceNode? right) => ReferenceEquals(left, right);

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=FCD4E0
    // Broiler-Human:        PENDING
    public int GetHashCode(SliceNode value) =>
        System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(value);
}

/// <summary>
/// What the validation stage produced: a resolution for every identifier reference, a slot count,
/// and whether the code is strict.
/// </summary>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=0AE15F
// Broiler-Human:        PENDING
public sealed record SliceBindingTable(
    System.Collections.Generic.IReadOnlyDictionary<SliceNode, SliceBinding> Resolutions,
    int SlotCount,
    bool IsStrict);

/// <summary>
/// <b>Every early error the manifest requires, in one stage over the tree.</b>
/// </summary>
/// <remarks>
/// <para>
/// This is roadmap section 9's consolidation. The seed splits early-error responsibility across
/// four places in two assemblies and re-tokenizes raw source text in two of them; that split is
/// workable when the consumer is a compiler and is not workable when the consumer is a verifier
/// that must answer totally, in one pass, with one diagnostic per rejection. Here there is one
/// pass, one diagnostic list, and no access to the source text at all - this type never sees the
/// string, which is a property of its constructor rather than a discipline.
/// </para>
/// <para>
/// <b>The strict-mode ruling lives here, and that is the named decision roadmap section 9 asks
/// JS-3b to take.</b> The seed's parser deliberately tracks no strict mode and the ruling is
/// split across the four places; this component's answer is that <i>recognition</i> is the
/// tokenizer's and <i>ruling</i> is this stage's. The tokenizer records that a literal had a
/// legacy-octal shape and that a string had this raw text; it never asks whether either is
/// allowed, because that depends on a directive prologue it has not reached and on a goal symbol
/// it is not told. Putting the ruling in the parser would need the parser to know the goal and to
/// have finished the prologue before tokenizing the rest, which is the seed's ambient state
/// wearing a different name.
/// </para>
/// <para>
/// The invariant the binding algorithm enforces is carried in its own words rather than
/// paraphrased: <c>VarDeclaredNames</c> and <c>LexicallyDeclaredNames</c> must not intersect at
/// any single scope.
/// </para>
/// <para>
/// <b>The free-name analysis is exact here and its soundness contract is still stated</b>, because
/// the contract is what makes it reviewable when the manifest grows: over-approximation is safe
/// and under-approximation is a miscompile. It is exact today only because the three constructs
/// that can reach a binding never mentioned at all - a direct <c>eval</c>, a <c>with</c>, and a
/// <c>debugger</c> - are each outside this manifest and refused by name. The moment one is
/// admitted, this analysis must over-approximate or it is wrong.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=47D4B5
// Broiler-Falsified-If: an early error the manifest requires is reported anywhere but this stage, or this stage reads the source text
// Broiler-Human:        PENDING
public sealed class SliceStaticSemantics
{
    /// <summary>The one directive that changes this stage's answers, matched on its raw text.</summary>
    /// <remarks>
    /// Raw text and not value: <c>"use strict"</c> is a directive and a literal spelling the same
    /// characters with an escape is not, though the two have the same value. The tokenizer
    /// recorded the raw text so that this comparison needs no second look at the source.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=F4EF6A
    // Broiler-Falsified-If: a string whose value is `use strict` but whose raw text is not one of these two enables strict code
    // Broiler-Human:        PENDING
    private static readonly string[] UseStrictRawForms = ["\"use strict\"", "'use strict'"];

    /// <summary>Names no binding may take in strict code.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=45F091
    // Broiler-Human:        PENDING
    private static readonly string[] StrictReservedNames =
    [
        "implements", "interface", "let", "package", "private", "protected", "public", "static",
        "yield", "eval", "arguments",
    ];

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=35BE4C
    // Broiler-Human:        PENDING
    private readonly System.Collections.Generic.List<SliceSourceDiagnostic> diagnostics = [];
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=A87058
    // Broiler-Human:        PENDING
    private readonly System.Collections.Generic.Dictionary<SliceNode, SliceBinding> resolutions =
        new(System.Collections.Generic.ReferenceEqualityComparer.Instance);
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=8FF828
    // Broiler-Human:        PENDING
    private readonly System.Collections.Generic.List<Scope> scopes = [];
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=B380E2
    // Broiler-Human:        PENDING
    private readonly SliceParseOptions options;
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=A9D12B
    // Broiler-Human:        PENDING
    private int slotCount;
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=1BEC50
    // Broiler-Human:        PENDING
    private int iterationDepth;
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=989AE3
    // Broiler-Human:        PENDING
    private bool strict;

    /// <summary>One scope: what it declares lexically, and which <c>var</c> names appear inside it.</summary>
    /// <remarks>
    /// <b>The two are separate collections because the invariant is about their intersection</b>,
    /// and because a <c>var</c> name is bound in the enclosing hoisting scope while still counting
    /// as declared <i>within</i> every block it is written in. <c>{ let x; var x; }</c> is an
    /// error, and a scope that only knew about its own bindings could not see it.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=E072AC
    // Broiler-Falsified-If: a `var` name written inside a block is not recorded against that block's own scope
    // Broiler-Human:        PENDING
    private sealed class Scope
    {
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=77A782
        // Broiler-Human:        PENDING
        internal System.Collections.Generic.Dictionary<string, SliceBinding> Lexical { get; } =
            new(System.StringComparer.Ordinal);

        /// <summary>The bindings <c>var</c> declared, present only on a hoisting scope.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=83213D
        // Broiler-Human:        PENDING
        internal System.Collections.Generic.Dictionary<string, SliceBinding> VarBindings { get; } =
            new(System.StringComparer.Ordinal);

        /// <summary>Every <c>var</c> name written anywhere inside this scope, with where.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=AB5B3C
        // Broiler-Human:        PENDING
        internal System.Collections.Generic.Dictionary<string, SliceSourceSpan> VarNamesWithin { get; } =
            new(System.StringComparer.Ordinal);

        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=88AE68
        // Broiler-Human:        PENDING
        internal bool IsHoistingScope { get; init; }
    }

    /// <summary>Creates the stage for a parse run under <paramref name="options"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=ADA47B
    // Broiler-Human:        PENDING
    public SliceStaticSemantics(SliceParseOptions options) => this.options = options;

    /// <summary>Every early error found, in source order.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=162F14
    // Broiler-Human:        PENDING
    public System.Collections.Generic.IReadOnlyList<SliceSourceDiagnostic> Diagnostics => diagnostics;

    /// <summary>
    /// The slice path's static semantics over the shared tree and model (SJL-15.4, window 2; reading PR-W2-7): the
    /// admission's refusals, rows RS3 and RS4 and the loop checks, in the slice path's walk order, for a unit the
    /// library accepted. The name stays, internal; the member below, over the slice parser's tree, goes with it.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=A2E40A
    // Broiler-Human:        PENDING
    internal static System.Collections.Generic.IReadOnlyList<SliceSourceDiagnostic> Validate(
        ProgramNode tree,
        Sem.SemanticModel model,
        System.Collections.Generic.IReadOnlyList<Token> tokens) =>
        SliceModelSemantics.Validate(tree, model, tokens);

    /// <summary>Validates <paramref name="program"/> and answers its binding table.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=7FE2B1
    // Broiler-Falsified-If: strictness is decided after a name or a literal has been ruled on against it
    // Broiler-Human:        PENDING
    public SliceBindingTable Validate(SliceProgram program)
    {
        System.ArgumentNullException.ThrowIfNull(program);

        // Strictness is decided before any name is looked at, because it changes which names are
        // legal bindings and which literals are legal at all.
        strict = options.GoalIsStrict;

        foreach (var directive in program.Directives)
        {
            if (System.Array.IndexOf(UseStrictRawForms, directive.RawText) >= 0)
            {
                strict = true;
            }
        }

        var top = EnterScope(hoisting: true, program.Body);

        // `var` names hoist to the enclosing hoisting scope and are visible before their
        // declaration; lexical names are not. Both sets exist before any statement is visited,
        // which is what makes a forward reference resolve rather than refuse.
        HoistVarBindings(program.Body);

        foreach (var statement in program.Body)
        {
            DeclareLexicalNames(statement);
        }

        CheckVarLexicalIntersection(top);

        foreach (var statement in program.Body)
        {
            VisitStatement(statement);
        }

        LeaveScope();

        return new SliceBindingTable(resolutions, slotCount, strict);
    }

    /// <summary>
    /// Binds every <c>VarDeclaredName</c> reachable without crossing a hoisting-scope boundary.
    /// </summary>
    /// <remarks>
    /// It descends through blocks and loop bodies because <c>var</c> is not block-scoped, and it
    /// crosses no function boundary because this manifest has none. When functions arrive, the
    /// recursion stops at one and this remark becomes the reason why.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=EADB67
    // Broiler-Falsified-If: a `var` declared inside a block is not visible to a reference outside it
    // Broiler-Human:        PENDING
    private void HoistVarBindings(System.Collections.Generic.IReadOnlyList<SliceStatement> body)
    {
        foreach (var (declarator, _) in VarDeclaratorsWithin(body))
        {
            DeclareVar(declarator);
        }
    }

    /// <summary>Every <c>var</c> declarator written inside <paramref name="body"/>, in source order.</summary>
    /// <remarks>
    /// One walk serving two callers - the hoisting pass and the intersection check - so that a
    /// statement kind added to the grammar cannot be reached by one and missed by the other.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=D34BB0
    // Broiler-Falsified-If: a statement kind that can contain a `var` is walked by one caller and not the other
    // Broiler-Human:        PENDING
    private static System.Collections.Generic.List<(SliceDeclarator Declarator, SliceSourceSpan Span)>
        VarDeclaratorsWithin(System.Collections.Generic.IReadOnlyList<SliceStatement> body)
    {
        var found = new System.Collections.Generic.List<(SliceDeclarator, SliceSourceSpan)>();

        foreach (var statement in body)
        {
            Walk(statement, found);
        }

        return found;

        static void Walk(
            SliceStatement statement,
            System.Collections.Generic.List<(SliceDeclarator, SliceSourceSpan)> into)
        {
            switch (statement)
            {
                case SliceVariableStatement { Kind: SliceDeclarationKind.Var } declaration:
                    foreach (var declarator in declaration.Declarators)
                    {
                        into.Add((declarator, declarator.Span));
                    }

                    break;

                case SliceBlockStatement block:
                    foreach (var inner in block.Body)
                    {
                        Walk(inner, into);
                    }

                    break;

                case SliceIfStatement branch:
                    Walk(branch.Consequent, into);

                    if (branch.Alternate is not null)
                    {
                        Walk(branch.Alternate, into);
                    }

                    break;

                case SliceWhileStatement loop:
                    Walk(loop.Body, into);
                    break;

                case SliceDoWhileStatement loop:
                    Walk(loop.Body, into);
                    break;

                case SliceForStatement loop:
                    if (loop.Initialiser is not null)
                    {
                        Walk(loop.Initialiser, into);
                    }

                    Walk(loop.Body, into);
                    break;

                default:
                    break;
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=C6B3A0
    // Broiler-Human:        PENDING
    private void DeclareVar(SliceDeclarator declarator)
    {
        var scope = HoistingScope();

        CheckBindingName(declarator);

        // A repeated `var` of one name is one binding and not an error: `var x; var x;` is legal
        // and declares one variable.
        if (scope.VarBindings.TryGetValue(declarator.Name, out var existing))
        {
            resolutions[declarator] = existing;
            return;
        }

        var binding = new SliceBinding(declarator.Name, SliceDeclarationKind.Var, slotCount++);
        scope.VarBindings[declarator.Name] = binding;
        resolutions[declarator] = binding;
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=557B23
    // Broiler-Human:        PENDING
    private void DeclareLexicalNames(SliceStatement statement)
    {
        if (statement is not SliceVariableStatement declaration ||
            declaration.Kind == SliceDeclarationKind.Var)
        {
            return;
        }

        foreach (var declarator in declaration.Declarators)
        {
            DeclareLexical(declarator, declaration.Kind);
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=4497B3
    // Broiler-Falsified-If: a second lexical declaration of one name in one scope allocates a second slot instead of refusing
    // Broiler-Human:        PENDING
    private void DeclareLexical(SliceDeclarator declarator, SliceDeclarationKind kind)
    {
        var scope = scopes[^1];

        CheckBindingName(declarator);

        if (kind == SliceDeclarationKind.Const && declarator.Initialiser is null)
        {
            Refuse(
                SliceSourceDiagnosticCode.ConstWithoutInitialiser,
                $"the constant `{declarator.Name}` is declared without an initialiser, and nothing " +
                "can ever give it one",
                declarator.Span);
        }

        if (scope.Lexical.ContainsKey(declarator.Name))
        {
            Refuse(
                SliceSourceDiagnosticCode.DuplicateLexicalDeclaration,
                $"`{declarator.Name}` is already declared in this scope",
                declarator.Span);

            return;
        }

        var binding = new SliceBinding(declarator.Name, kind, slotCount++);
        scope.Lexical[declarator.Name] = binding;
        resolutions[declarator] = binding;
    }

    /// <summary>
    /// <c>VarDeclaredNames</c> and <c>LexicallyDeclaredNames</c> must not intersect at any single
    /// scope.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=7AE000
    // Broiler-Falsified-If: a name declared both by `var` and by `let` in one scope is accepted
    // Broiler-Human:        PENDING
    private void CheckVarLexicalIntersection(Scope scope)
    {
        foreach (var (name, span) in scope.VarNamesWithin)
        {
            if (scope.Lexical.ContainsKey(name))
            {
                Refuse(
                    SliceSourceDiagnosticCode.VarAndLexicalCollision,
                    $"`{name}` is in both VarDeclaredNames and LexicallyDeclaredNames of one scope",
                    span);
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=DDCA24
    // Broiler-Human:        PENDING
    private void CheckBindingName(SliceDeclarator declarator)
    {
        if (strict && System.Array.IndexOf(StrictReservedNames, declarator.Name) >= 0)
        {
            Refuse(
                SliceSourceDiagnosticCode.ReservedWordAsBinding,
                $"`{declarator.Name}` may not be a binding name in strict code",
                declarator.Span);
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=ED5060
    // Broiler-Falsified-If: a `break` or `continue` inside a loop body is reported as having no enclosing loop, or one outside every loop is not
    // Broiler-Human:        PENDING
    private void VisitStatement(SliceStatement statement)
    {
        switch (statement)
        {
            case SliceVariableStatement declaration:
                foreach (var declarator in declaration.Declarators)
                {
                    if (declarator.Initialiser is not null)
                    {
                        VisitExpression(declarator.Initialiser);
                    }
                }

                break;

            case SliceExpressionStatement expression:
                VisitExpression(expression.Expression);
                break;

            case SliceBlockStatement block:
                {
                    var scope = EnterScope(hoisting: false, block.Body);

                    foreach (var inner in block.Body)
                    {
                        DeclareLexicalNames(inner);
                    }

                    CheckVarLexicalIntersection(scope);

                    foreach (var inner in block.Body)
                    {
                        VisitStatement(inner);
                    }

                    LeaveScope();
                    break;
                }

            case SliceIfStatement branch:
                VisitExpression(branch.Test);
                VisitStatement(branch.Consequent);

                if (branch.Alternate is not null)
                {
                    VisitStatement(branch.Alternate);
                }

                break;

            case SliceWhileStatement loop:
                VisitExpression(loop.Test);
                iterationDepth++;
                VisitStatement(loop.Body);
                iterationDepth--;
                break;

            case SliceDoWhileStatement loop:
                iterationDepth++;
                VisitStatement(loop.Body);
                iterationDepth--;
                VisitExpression(loop.Test);
                break;

            case SliceForStatement loop:
                {
                    // The head is its own scope: `for (let i = 0; …)` binds `i` for the loop and
                    // not for the statement after it.
                    //
                    // Its var-name set covers the BODY as well as the head, because a `var` in the
                    // body hoists straight past a `let` in the head and the two are then one
                    // scope's worth of colliding names. Collecting only the head would have made
                    // `for (let i = 0; ;) { var i; }` legal here and an error everywhere else.
                    var head = loop.Initialiser is null
                        ? EnterScope(hoisting: false, [loop.Body])
                        : EnterScope(hoisting: false, [loop.Initialiser, loop.Body]);

                    if (loop.Initialiser is not null)
                    {
                        DeclareLexicalNames(loop.Initialiser);
                        CheckVarLexicalIntersection(head);
                        VisitStatement(loop.Initialiser);
                    }

                    if (loop.Test is not null)
                    {
                        VisitExpression(loop.Test);
                    }

                    if (loop.Update is not null)
                    {
                        VisitExpression(loop.Update);
                    }

                    iterationDepth++;
                    VisitStatement(loop.Body);
                    iterationDepth--;
                    LeaveScope();
                    break;
                }

            case SliceBreakStatement:
                if (iterationDepth == 0)
                {
                    Refuse(
                        SliceSourceDiagnosticCode.IllegalBreak,
                        "`break` has no enclosing breakable statement",
                        statement.Span);
                }

                break;

            case SliceContinueStatement:
                if (iterationDepth == 0)
                {
                    Refuse(
                        SliceSourceDiagnosticCode.IllegalContinue,
                        "`continue` has no enclosing iteration statement",
                        statement.Span);
                }

                break;

            case SliceConstructStatement construct:
                VisitConstruct(construct.Kind, construct.Span, construct.Children);
                break;

            default:
                break;
        }
    }

    /// <summary>
    /// Refuses a construct the manifest excludes, and walks into it anyway.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Both halves matter and the second is the one that is easy to leave out.</b> Refusing is
    /// what the exit gate asks for: a construct outside the declared manifest is refused at
    /// verification and not at first execution. Walking in is what makes the refusal a
    /// MEASUREMENT: a stage that stopped at the outermost construct would report that a file
    /// contains a function, which nobody needed a tool to learn, where walking in reports what is
    /// inside the function, which is the question a roadmap deciding its next manifest is asking.
    /// </para>
    /// <para>
    /// So one source produces one diagnostic per construct occurrence rather than one per file,
    /// and the first is not privileged over the rest. That is the same rule this stage already
    /// applies to early errors and for the same reason: a tree that parsed is a real program and
    /// every fact about it is real.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=B18B5E
    // Broiler-Falsified-If: a construct nested inside another is not reported, or an admitted construct is refused
    // Broiler-Human:        PENDING
    private void VisitConstruct(
        SliceConstructKind kind,
        SliceSourceSpan span,
        System.Collections.Generic.IReadOnlyList<SliceNode> children)
    {
        if (!SliceManifest.Admits(kind))
        {
            Refuse(
                SliceSourceDiagnosticCode.ConstructOutsideManifest,
                SliceManifest.Describe(kind) + " is not admitted by the declared feature manifest",
                span);
        }

        foreach (var child in children)
        {
            switch (child)
            {
                case SliceStatement statement:
                    VisitStatement(statement);
                    break;

                case SliceExpression expression:
                    VisitExpression(expression);
                    break;

                case SliceDeclarator declarator when declarator.Initialiser is not null:
                    VisitExpression(declarator.Initialiser);
                    break;

                default:
                    break;
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=07464B
    // Broiler-Falsified-If: a subexpression is not visited, so an early error inside it goes unreported
    // Broiler-Human:        PENDING
    private void VisitExpression(SliceExpression expression)
    {
        switch (expression)
        {
            case SliceNumericLiteral literal:
                if (strict && literal.IsLegacyOctal)
                {
                    Refuse(
                        SliceSourceDiagnosticCode.LegacyOctalInStrictCode,
                        "a legacy octal literal is not admitted in strict code",
                        literal.Span);
                }

                break;

            case SliceIdentifierReference reference:
                Resolve(reference);
                break;

            case SliceUnaryExpression unary:
                VisitExpression(unary.Operand);
                break;

            case SliceBinaryExpression binary:
            {
                var chain = new System.Collections.Generic.List<SliceBinaryExpression>();
                SliceExpression current = binary;
                while (current is SliceBinaryExpression b)
                {
                    chain.Add(b);
                    current = b.Left;
                }

                VisitExpression(current);
                for (var i = chain.Count - 1; i >= 0; i--)
                {
                    VisitExpression(chain[i].Right);
                }
                break;
            }

            case SliceLogicalExpression logical:
            {
                var chain = new System.Collections.Generic.List<SliceLogicalExpression>();
                SliceExpression current = logical;
                while (current is SliceLogicalExpression l)
                {
                    chain.Add(l);
                    current = l.Left;
                }

                VisitExpression(current);
                for (var i = chain.Count - 1; i >= 0; i--)
                {
                    VisitExpression(chain[i].Right);
                }
                break;
            }

            case SliceConditionalExpression conditional:
                VisitExpression(conditional.Test);
                VisitExpression(conditional.WhenTrue);
                VisitExpression(conditional.WhenFalse);
                break;

            case SliceAssignmentExpression assignment:
                VisitAssignmentTarget(assignment);
                VisitExpression(assignment.Value);
                break;

            case SliceConstructExpression construct:
                VisitConstruct(construct.Kind, construct.Span, construct.Children);
                break;

            default:
                break;
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=DB4749
    // Broiler-Falsified-If: an assignment to a `const` binding is accepted
    // Broiler-Human:        PENDING
    private void VisitAssignmentTarget(SliceAssignmentExpression assignment)
    {
        if (assignment.Target is not SliceIdentifierReference reference)
        {
            Refuse(
                SliceSourceDiagnosticCode.InvalidAssignmentTarget,
                "the left side of an assignment is not a valid assignment target",
                assignment.Target.Span);

            return;
        }

        var binding = Resolve(reference);

        if (binding is { Kind: SliceDeclarationKind.Const })
        {
            Refuse(
                SliceSourceDiagnosticCode.AssignmentToConstant,
                $"`{reference.Name}` is a constant and cannot be assigned",
                assignment.Span);
        }
    }

    /// <summary>
    /// Resolves an identifier reference to a binding, refusing when there is none.
    /// </summary>
    /// <remarks>
    /// <b>An unresolvable name is an early error in this profile and a runtime error in the
    /// language</b>, and the divergence is deliberate. In the language a free name might be a
    /// property of the global object, so the answer waits for run time; this manifest declares no
    /// global object and no property access at all, so a name that resolves to nothing here can
    /// never resolve, and deferring the answer would move the same refusal to a later stage with
    /// less to say about it. It becomes a conformance exclusion the day the manifest grows a
    /// global, and the decision record carries it as one.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=725C01
    // Broiler-Falsified-If: a name with no binding is accepted, or a name shadowed in an inner scope resolves to the outer one
    // Broiler-Human:        PENDING
    private SliceBinding? Resolve(SliceIdentifierReference reference)
    {
        for (var at = scopes.Count - 1; at >= 0; at--)
        {
            if (scopes[at].Lexical.TryGetValue(reference.Name, out var lexical))
            {
                resolutions[reference] = lexical;
                return lexical;
            }

            if (scopes[at].VarBindings.TryGetValue(reference.Name, out var declared))
            {
                resolutions[reference] = declared;
                return declared;
            }
        }

        Refuse(
            SliceSourceDiagnosticCode.UnresolvableIdentifier,
            $"`{reference.Name}` resolves to no binding, and this feature manifest declares no " +
            "global object for it to be a property of",
            reference.Span);

        return null;
    }

    /// <summary>Pushes a scope, recording every <c>var</c> name written inside it.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=515568
    // Broiler-Human:        PENDING
    private Scope EnterScope(bool hoisting, System.Collections.Generic.IReadOnlyList<SliceStatement> body)
    {
        var scope = new Scope { IsHoistingScope = hoisting };

        foreach (var (declarator, span) in VarDeclaratorsWithin(body))
        {
            scope.VarNamesWithin.TryAdd(declarator.Name, span);
        }

        scopes.Add(scope);

        return scope;
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=22616B
    // Broiler-Human:        PENDING
    private void LeaveScope() => scopes.RemoveAt(scopes.Count - 1);

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=E7735A
    // Broiler-Human:        PENDING
    private Scope HoistingScope()
    {
        for (var at = scopes.Count - 1; at >= 0; at--)
        {
            if (scopes[at].IsHoistingScope)
            {
                return scopes[at];
            }
        }

        return scopes[0];
    }

    /// <summary>Records one early error. Every one is reported, unlike the parser's first-only rule.</summary>
    /// <remarks>
    /// The difference is not an inconsistency. A syntax error leaves the parser guessing about a
    /// program the source never described, so a second diagnostic is invented; a tree that parsed
    /// is a real program and every early error in it is a real fact about it, so reporting one and
    /// hiding the rest would make a caller fix them one at a time.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=FA3241
    // Broiler-Human:        PENDING
    private void Refuse(SliceSourceDiagnosticCode code, string message, SliceSourceSpan span) =>
        diagnostics.Add(new SliceSourceDiagnostic(code, message, span.Line, span.Column));
}

/// <summary>
/// The slice path's static semantics over the shared tree and the shared semantic model (SJL-15.4, window 2):
/// the manifest's admission, rows RS3 and RS4, and the loop checks, in the slice path's walk order.
/// </summary>
/// <remarks>
/// <para>
/// <b>The manifest's admission is a fixed map from the shared tree's nodes onto <see cref="SliceConstructKind"/></b>
/// (decision D-slicetree; J88's "its admission refusals (the manifest's constructs, ...)" kept): each node the slice
/// parser read as a construct is one here, with the children the slice parser kept and none it dropped, walked in its
/// pre-order. A link or an operator is placed at its token, as the slice parser placed it, from the library's
/// retained tokens; a <c>new</c> takes every link after it inside it, with its argument list as a call, as the slice
/// parser's <c>new</c> read its callee's whole call chain (the owner's answer 43b of 2026-12-03, "token-anchored
/// placement").
/// </para>
/// <para>
/// <b>Rows RS3 and RS4 read the model, and nothing here analyses scope</b> (J88:140, X1): RS3 refuses a name the model
/// resolves as <c>Global</c>, following a <c>Dynamic</c> resolution to its fallback (answer 43b, "RS3 following a
/// Dynamic resolution's fallback to Global"); RS4 refuses a plain assignment to a declaration the model answers
/// <c>IsMutable</c> false, "byte for byte" in code, message and place. The loop checks 2207 and 2208 are kept over the
/// tree by the slice semantics' depth rule (answer 43b; not on JSD-0088's deletion list). Every other early error is
/// the library's, which refused the unit before this walk runs.
/// </para>
/// <para>
/// <b>The slice path's only static semantics</b> (revised 2026-12-04, at the window's fourth code commit, which ends
/// the interim; the paragraph read: "<b>Not yet the slice path's only static semantics</b> (2026-12-04, after review).
/// Until the lowering reads the shared tree, <c>SliceSourceCompiler</c> runs every unit this walk admits through the
/// old slice path as well: the slice tokenizer, the slice parser and the old <c>Validate(SliceProgram)</c> above, the
/// scope analysis JSD-0088 deletes, whose resolutions feed the lowering's slot lookup and whose first refusal (2201,
/// 2202, 2205 and its RS3 among them) stays the unit's answer. That interim is an open decision for the owner, recorded
/// in JSD-0088's cut-over record of window 2; this class itself analyses no scope."). From the fourth code commit no
/// unit runs through the old slice path: the lowering reads the shared tree, the model and the one allocation
/// <c>Allocate</c> makes (answer 47b of 2026-12-04, reading (b), JSD-0088's cut-over record of window 2), and the old
/// <c>Validate(SliceProgram)</c> above is called from nowhere in the slice path until the window's deletion commit
/// removes it. This class itself analyses no scope.
/// </para>
/// <para>
/// <b>The chain walk, confirmed by the owner</b> (revised 2026-12-04, at the window's fourth code commit, after answer
/// 47d of 2026-12-04; the paragraph read: "<b>The chain walk is not the spike's measured code.</b> The <c>anchors</c>
/// option W2-1a measured rotated only the innermost <c>new</c> of a chain; <c>Chain</c> places every <c>new</c> on the
/// chain first, outermost first, then the links from the last in the source to the first. That is the implementer's
/// reading of answer 43b's "token-anchored placement", not the owner's own choice; its only measured effect is T052945,
/// whose after list it makes equal to the dated files' order-corrected list (JSD-0088's cut-over record of window
/// 2)."). <c>Chain</c> places every <c>new</c> on the chain first, outermost first, then the links from the last in the
/// source to the first. The <c>anchors</c> option W2-1a measured rotated only the innermost <c>new</c>; the owner kept
/// this walk after the runs were seen (answer 47d, "Keep the committed walk"), recorded in the dated file of
/// 2026-12-04c: its only measured effect is T052945, whose after list it makes equal to the order-corrected row of
/// 2026-12-04b.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=D3AA7D
// Broiler-Falsified-If: an admitted unit's refusal list differs from the slice parser's walk order over the same constructs, or a name the model binds is refused by RS3
// Broiler-Human:        PENDING
internal sealed class SliceModelSemantics
{
    private readonly ProgramNode tree;
    private readonly Sem.SemanticModel? model;
    private readonly System.Collections.Generic.IReadOnlyList<Token> tokens;
    private readonly System.Collections.Generic.List<SliceSourceDiagnostic> diagnostics = [];
    private readonly System.Collections.Generic.Dictionary<SliceConstructKind, int>? occurrences;
    private readonly System.Collections.Generic.HashSet<SliceConstructKind>? here;
    private int iterationDepth;

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=723A9B
    // Broiler-Human:        PENDING
    private SliceModelSemantics(
        ProgramNode tree, Sem.SemanticModel? model, System.Collections.Generic.IReadOnlyList<Token> tokens, bool census)
    {
        this.tree = tree;
        this.model = model;
        this.tokens = tokens;

        if (census)
        {
            occurrences = [];
            here = [];
        }
    }

    /// <summary>The admission's refusals in the slice path's walk order, over an accepted unit's tree and model.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=3B0A75
    // Broiler-Human:        PENDING
    internal static System.Collections.Generic.IReadOnlyList<SliceSourceDiagnostic> Validate(
        ProgramNode tree, Sem.SemanticModel model, System.Collections.Generic.IReadOnlyList<Token> tokens)
    {
        var walk = new SliceModelSemantics(tree, model, tokens, census: false);
        walk.Program();
        return walk.diagnostics;
    }

    /// <summary>
    /// The census's counts over a parsed unit's tree (SJL-15.4, row SL5): each construct node's kind, and the kinds the
    /// unit holds, by the same walk and the same fixed map as the admission, refusing nothing.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=F06BD7
    // Broiler-Human:        PENDING
    internal static (System.Collections.Generic.IReadOnlyDictionary<SliceConstructKind, int> Occurrences,
        System.Collections.Generic.IReadOnlyCollection<SliceConstructKind> Kinds) Census(
        ProgramNode tree, System.Collections.Generic.IReadOnlyList<Token> tokens)
    {
        var walk = new SliceModelSemantics(tree, null, tokens, census: true);
        walk.Program();
        return (walk.occurrences!, walk.here!);
    }

    /// <summary>
    /// The binding table of an accepted unit, allocated once from the model's declarations in row SL1's base order
    /// (reading PR-W2-4): the program scope's <c>var</c> names first, first occurrence by name, then each Script,
    /// Module, Block or For scope's lexical declarations in the scopes' source order.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=D8E741
    // Broiler-Falsified-If: an input accepted at the base gets a slot order other than the base's
    // Broiler-Human:        PENDING
    internal static SliceAllocation Allocate(Sem.SemanticModel model)
    {
        var table = new System.Collections.Generic.List<(string Name, string Kind, int Slot)>();
        var seen = new System.Collections.Generic.Dictionary<string, int>(System.StringComparer.Ordinal);
        var lexical = new System.Collections.Generic.Dictionary<Sem.Declaration, int>(
            System.Collections.Generic.ReferenceEqualityComparer.Instance);

        if (model.Scopes.Count != 0)
        {
            foreach (var declaration in model.Scopes[0].Declarations)
            {
                if (!declaration.IsLexical && declaration.Kind == Sem.BindingKind.Var && !seen.ContainsKey(declaration.Name))
                {
                    seen.Add(declaration.Name, table.Count);
                    table.Add((declaration.Name, "var", table.Count));
                }
            }
        }

        foreach (var scope in model.Scopes)
        {
            if (scope.Kind is not (Sem.ScopeKind.Script or Sem.ScopeKind.Module or Sem.ScopeKind.Block or Sem.ScopeKind.For))
            {
                continue;
            }

            foreach (var declaration in scope.Declarations)
            {
                if (declaration.Kind is Sem.BindingKind.Let or Sem.BindingKind.Const)
                {
                    lexical.Add(declaration, table.Count);
                    table.Add((declaration.Name, declaration.Kind == Sem.BindingKind.Let ? "let" : "const", table.Count));
                }
            }
        }

        return new SliceAllocation([.. table], seen, lexical);
    }

    // ---- the program ------------------------------------------------------------------------------------------

    /// <summary>The program's body, its directive prologue left out, as the slice parser kept it apart.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=D09E8F
    // Broiler-Human:        PENDING
    private void Program()
    {
        var prologue = true;

        foreach (var statement in tree.Body)
        {
            // THE PROGRAM'S DIRECTIVES ARE NOT WALKED, as the slice parser kept them apart; a directive inside a
            // function body is a statement there and is walked (a string value).
            if (prologue && statement is ExpressionStatement { Directive: not null })
            {
                continue;
            }

            prologue = false;
            Statement(statement);
        }
    }

    // ---- statements -------------------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=8A094A
    // Broiler-Human:        PENDING
    private void Statements(System.Collections.Generic.IReadOnlyList<Statement> statements)
    {
        foreach (var statement in statements)
        {
            Statement(statement);
        }
    }

    /// <summary>One statement, as the slice parser read it: a construct node with the children it kept, or a walk.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=F16352
    // Broiler-Falsified-If: a statement kind the slice parser read as a construct is walked without its construct node
    // Broiler-Human:        PENDING
    private void Statement(Statement statement)
    {
        switch (statement)
        {
            case EmptyStatement:
                break;

            case BlockStatement block:
                Statements(block.Body);
                break;

            case VariableDeclaration declaration:
                Declarators(declaration);
                break;

            case ExpressionStatement expression:
                Expression(expression.Expression);
                break;

            case IfStatement branch:
                Expression(branch.Test);
                Statement(branch.Consequent);
                if (branch.Alternate is not null)
                {
                    Statement(branch.Alternate);
                }

                break;

            case WhileStatement loop:
                Expression(loop.Test);
                Loop(() => Statement(loop.Body));
                break;

            case DoWhileStatement loop:
                Loop(() => Statement(loop.Body));
                Expression(loop.Test);
                break;

            case ForStatement loop:
                switch (loop.Init)
                {
                    case VariableDeclaration declaration:
                        Declarators(declaration);
                        break;
                    case Expression init:
                        Expression(init);
                        break;
                }

                Optional(loop.Test);
                Optional(loop.Update);
                Loop(() => Statement(loop.Body));
                break;

            case ForInStatement loop:
                Construct(SliceConstructKind.ForIn, loop.Span, () =>
                {
                    Head(loop.Left);
                    Expression(loop.Right);
                    Statement(loop.Body);
                });
                break;

            case ForOfStatement loop:
                Construct(SliceConstructKind.ForOf, loop.Span, () =>
                {
                    Head(loop.Left);
                    Expression(loop.Right);
                    Statement(loop.Body);
                });
                break;

            case BreakStatement exit:
                if (exit.Label is not null)
                {
                    Construct(SliceConstructKind.Label, exit.Span, null);
                }
                else if (here is null && iterationDepth == 0)
                {
                    Refuse(SliceSourceDiagnosticCode.IllegalBreak, "`break` has no enclosing breakable statement", exit.Span);
                }

                break;

            case ContinueStatement exit:
                if (exit.Label is not null)
                {
                    Construct(SliceConstructKind.Label, exit.Span, null);
                }
                else if (here is null && iterationDepth == 0)
                {
                    Refuse(SliceSourceDiagnosticCode.IllegalContinue, "`continue` has no enclosing iteration statement", exit.Span);
                }

                break;

            case ReturnStatement exit:
                Construct(SliceConstructKind.Return, exit.Span, () => Optional(exit.Argument));
                break;

            case ThrowStatement exit:
                Construct(SliceConstructKind.Throw, exit.Span, () => Expression(exit.Argument));
                break;

            case TryStatement attempt:
                Construct(SliceConstructKind.Try, attempt.Span, () =>
                {
                    Statements(attempt.Block.Body);
                    if (attempt.Handler is { } handler)
                    {
                        if (handler.Parameter is { } parameter)
                        {
                            BindingTarget(parameter);
                        }

                        Statements(handler.Body.Body);
                    }

                    if (attempt.Finalizer is { } finaliser)
                    {
                        Statements(finaliser.Body);
                    }
                });
                break;

            case SwitchStatement choice:
                Construct(SliceConstructKind.Switch, choice.Span, () =>
                {
                    Expression(choice.Discriminant);
                    foreach (var clause in choice.Cases)
                    {
                        Optional(clause.Test);
                        Statements(clause.Consequent);
                    }
                });
                break;

            case LabelledStatement labelled:
                Construct(SliceConstructKind.Label, labelled.Span, () => Statement(labelled.Body));
                break;

            case WithStatement with:
                Construct(SliceConstructKind.With, with.Span, () =>
                {
                    Expression(with.Object);
                    Statement(with.Body);
                });
                break;

            case DebuggerStatement:
                Construct(SliceConstructKind.Debugger, statement.Span, null);
                break;

            case FunctionDeclaration declared:
                Function(declared.Function, declared.Span);
                break;

            case ClassDeclaration declared:
                Class(declared.Class, declared.Span);
                break;

            case ImportDeclaration:
                Construct(SliceConstructKind.Import, statement.Span, null);
                break;

            case ExportNamedDeclaration export:
                Construct(SliceConstructKind.Export, export.Span, () =>
                {
                    // The slice parser walked an export's declaration only after `var`, `let`, `const`, `function` and
                    // `class`; `export async function` and every clause it skipped to the statement's end.
                    switch (export.Declaration)
                    {
                        case VariableDeclaration { DeclarationKind: DeclarationKind.Var or DeclarationKind.Let or DeclarationKind.Const } declaration:
                            Declarators(declaration);
                            break;
                        case FunctionDeclaration { Function.IsAsync: false } declared:
                            Function(declared.Function, declared.Span);
                            break;
                        case ClassDeclaration declared:
                            Class(declared.Class, declared.Span);
                            break;
                    }
                });
                break;

            case ExportDefaultDeclaration export:
                Construct(SliceConstructKind.Export, export.Span, () =>
                {
                    switch (export.Declaration)
                    {
                        case FunctionDeclaration declared:
                            Function(declared.Function, declared.Span);
                            break;
                        case ClassDeclaration declared:
                            Class(declared.Class, declared.Span);
                            break;
                        case Expression value:
                            Expression(value);
                            break;
                    }
                });
                break;

            case ExportAllDeclaration:
                Construct(SliceConstructKind.Export, statement.Span, null);
                break;

            default:
                break;
        }
    }

    /// <summary>A declaration's declarators: a name's initialiser, or a destructuring declarator's construct.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=05F4A5
    // Broiler-Human:        PENDING
    private void Declarators(VariableDeclaration declaration)
    {
        foreach (var declarator in declaration.Declarations)
        {
            if (declarator.Target is BindingIdentifier)
            {
                Optional(declarator.Initializer);
                continue;
            }

            // A destructuring declarator is a Destructuring node over the pattern read as a literal, and its initialiser.
            Construct(SliceConstructKind.Destructuring, declarator.Span, () =>
            {
                PatternLiteral(declarator.Target);
                Optional(declarator.Initializer);
            });
        }
    }

    /// <summary>A for-in or for-of head: a declaration's declarators, or a target read as an expression.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=FDC7FF
    // Broiler-Human:        PENDING
    private void Head(SyntaxNode left)
    {
        switch (left)
        {
            case VariableDeclaration declaration:
                Declarators(declaration);
                break;
            case ArrayPattern or ObjectPattern:
                PatternLiteral((Pattern)left);
                break;
            case TargetPattern target:
                Expression(target.Target);
                break;
            case Expression expression:
                Expression(expression);
                break;
        }
    }

    /// <summary>A loop's body, at the depth the slice semantics counted for 2207 and 2208 (while, do and for alone).</summary>
    /// <remarks>The depth is never reset at a function, as the slice semantics never reset it.</remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=14F26A
    // Broiler-Human:        PENDING
    private void Loop(System.Action body)
    {
        iterationDepth++;
        body();
        iterationDepth--;
    }

    // ---- functions and classes ----------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=E85DF6
    // Broiler-Human:        PENDING
    private void Function(FunctionNode function, SourceSpan span)
    {
        var kind = function.IsArrow
            ? function.IsAsync ? SliceConstructKind.AsyncFunction : SliceConstructKind.ArrowFunction
            : function.IsGenerator ? SliceConstructKind.Generator
            : function.IsAsync ? SliceConstructKind.AsyncFunction : SliceConstructKind.Function;

        Construct(kind, span, () => FunctionParts(function));
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=45A199
    // Broiler-Human:        PENDING
    private void FunctionParts(FunctionNode function)
    {
        Parameters(function.Parameters);

        if (function.ExpressionBody is { } value)
        {
            Expression(value);
        }
        else
        {
            Statements(function.Body);
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=C41DEE
    // Broiler-Human:        PENDING
    private void Parameters(System.Collections.Generic.IReadOnlyList<Pattern> parameters)
    {
        foreach (var parameter in parameters)
        {
            switch (parameter)
            {
                case RestElement rest:
                    Construct(SliceConstructKind.RestParameter, rest.Span, () => BindingTarget(rest.Argument));
                    break;
                case AssignmentPattern defaulted:
                    Construct(SliceConstructKind.DefaultParameter, defaulted.Span, () =>
                    {
                        BindingTarget(defaulted.Target);
                        Expression(defaulted.Initializer);
                    });
                    break;
                default:
                    BindingTarget(parameter);
                    break;
            }
        }
    }

    /// <summary>A parameter's or a catch clause's binding: a name, which declares and refuses nothing, or a pattern.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=884DCA
    // Broiler-Human:        PENDING
    private void BindingTarget(Pattern target)
    {
        if (target is ArrayPattern or ObjectPattern)
        {
            Construct(SliceConstructKind.Destructuring, target.Span, () => PatternLiteral(target));
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=961CC8
    // Broiler-Human:        PENDING
    private void Class(ClassNode declared, SourceSpan span)
    {
        Construct(SliceConstructKind.Class, span, () =>
        {
            Optional(declared.Heritage);

            foreach (var element in declared.Elements)
            {
                switch (element)
                {
                    case MethodDefinition method:
                        {
                            var kind = method.MethodKind switch
                            {
                                MethodKind.Get => SliceConstructKind.Getter,
                                MethodKind.Set => SliceConstructKind.Setter,
                                _ => method.Function.IsGenerator ? SliceConstructKind.Generator : SliceConstructKind.Function,
                            };

                            Construct(kind, method.Span, () =>
                            {
                                Key(method.Key, method.Span);
                                FunctionParts(method.Function);
                            });
                            break;
                        }

                    case FieldDefinition field:
                        Construct(SliceConstructKind.Class, field.Span, () =>
                        {
                            Key(field.Key, field.Span);
                            Optional(field.Value);
                        });
                        break;

                    case StaticBlock block:
                        Construct(SliceConstructKind.Class, block.Span, () => Statements(block.Body));
                        break;
                }
            }
        });
    }

    /// <summary>A member's key: a computed key is a ComputedProperty node anchored at the member's start.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=F5950D
    // Broiler-Human:        PENDING
    private void Key(SyntaxNode key, SourceSpan member)
    {
        if (key is ComputedPropertyName name)
        {
            Construct(SliceConstructKind.ComputedProperty, member, () => Expression(name.Expression));
        }
    }

    // ---- patterns read as the slice parser read them: as literals ------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=59EFF4
    // Broiler-Human:        PENDING
    private void PatternLiteral(Pattern pattern)
    {
        switch (pattern)
        {
            case ArrayPattern array:
                Construct(SliceConstructKind.ArrayLiteral, array.Span, () =>
                {
                    foreach (var element in array.Elements)
                    {
                        switch (element)
                        {
                            case null:
                                break;
                            case RestElement rest:
                                Construct(SliceConstructKind.Spread, rest.Span, () => PatternElement(rest.Argument));
                                break;
                            default:
                                PatternElement(element);
                                break;
                        }
                    }
                });
                break;

            case ObjectPattern literal:
                Construct(SliceConstructKind.ObjectLiteral, literal.Span, () =>
                {
                    foreach (var property in literal.Properties)
                    {
                        switch (property)
                        {
                            case RestElement rest:
                                Construct(SliceConstructKind.Spread, rest.Span, () => PatternElement(rest.Argument));
                                break;

                            case PatternProperty { IsShorthand: true } entry:
                                if (entry.Value is AssignmentPattern defaulted)
                                {
                                    Construct(SliceConstructKind.ObjectLiteral, entry.Span, () => Expression(defaulted.Initializer));
                                }
                                else
                                {
                                    Construct(SliceConstructKind.ShorthandProperty, entry.Span, null);
                                }

                                break;

                            case PatternProperty entry:
                                Construct(SliceConstructKind.ObjectLiteral, entry.Span, () =>
                                {
                                    Key(entry.Key, entry.Span);
                                    PatternElement(entry.Value);
                                });
                                break;
                        }
                    }
                });
                break;

            default:
                PatternElement(pattern);
                break;
        }
    }

    /// <summary>A pattern's element, as the slice parser read it: an expression, a name, or an assignment.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=88DA75
    // Broiler-Human:        PENDING
    private void PatternElement(Pattern element)
    {
        switch (element)
        {
            case BindingIdentifier:
                // A declaration's own name: the model binds it, so neither RS3 nor RS4 refuses it.
                break;
            case TargetPattern target:
                Expression(target.Target);
                break;
            case AssignmentPattern defaulted:
                PatternAssignment(defaulted);
                break;
            case ArrayPattern or ObjectPattern:
                PatternLiteral(element);
                break;
            case RestElement rest:
                Construct(SliceConstructKind.Spread, rest.Span, () => PatternElement(rest.Argument));
                break;
        }
    }

    /// <summary>A pattern element with an initialiser, which the slice parser read as an assignment expression.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=E50014
    // Broiler-Human:        PENDING
    private void PatternAssignment(AssignmentPattern defaulted)
    {
        switch (defaulted.Target)
        {
            case BindingIdentifier:
                break;
            case TargetPattern { Target: Identifier name }:
                Assigned(name, defaulted.Span);
                break;
            default:
                PatternElement(defaulted.Target);
                break;
        }

        Expression(defaulted.Initializer);
    }

    // ---- expressions --------------------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=B8355C
    // Broiler-Human:        PENDING
    private void Optional(Expression? expression)
    {
        if (expression is not null)
        {
            Expression(expression);
        }
    }

    /// <summary>One expression, as the slice parser read it: a construct node with the children it kept, or a walk.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=7308B2
    // Broiler-Falsified-If: an expression kind the slice parser read as a construct is walked without its construct node, or a link is placed anywhere but its token
    // Broiler-Human:        PENDING
    private void Expression(Expression expression)
    {
        switch (expression)
        {
            case ParenthesizedExpression parenthesised:
                Expression(parenthesised.Expression);
                break;

            case Identifier reference:
                Reference(reference);
                break;

            case NumericLiteral number:
                if ((number.Flags & NumericLiteralFlags.BigInt) != 0)
                {
                    Construct(SliceConstructKind.BigInt, number.Span, null);
                }

                break;

            case BooleanLiteral:
                break;

            case StringLiteral text:
                Construct(SliceConstructKind.StringValue, text.Span, null);
                break;

            case NullLiteral:
                Construct(SliceConstructKind.Null, expression.Span, null);
                break;

            case ThisExpression:
                Construct(SliceConstructKind.This, expression.Span, null);
                break;

            case SuperExpression:
                Construct(SliceConstructKind.Super, expression.Span, null);
                break;

            case RegularExpressionLiteral:
                Construct(SliceConstructKind.RegularExpression, expression.Span, null);
                break;

            case TemplateLiteral:
                // A template's substitutions are not walked: the slice tokenizer read the template as one token.
                Construct(SliceConstructKind.Template, expression.Span, null);
                break;

            case ArrayLiteral array:
                Construct(SliceConstructKind.ArrayLiteral, array.Span, () =>
                {
                    foreach (var element in array.Elements)
                    {
                        Optional(element);
                    }
                });
                break;

            case ObjectLiteral literal:
                Construct(SliceConstructKind.ObjectLiteral, literal.Span, () =>
                {
                    foreach (var property in literal.Properties)
                    {
                        switch (property)
                        {
                            case SpreadElement spread:
                                Expression(spread);
                                break;
                            case PropertyDefinition definition:
                                Property(definition);
                                break;
                        }
                    }
                });
                break;

            case SpreadElement spread:
                Construct(SliceConstructKind.Spread, spread.Span, () => Expression(spread.Argument));
                break;

            case FunctionExpression function:
                Function(function.Function, function.Span);
                break;

            case ArrowFunctionExpression arrow:
                Function(arrow.Function, arrow.Span);
                break;

            case ClassExpression declared:
                Class(declared.Class, declared.Span);
                break;

            case ChainExpression or MemberExpression or CallExpression or TaggedTemplateExpression or NewExpression:
                Chain(expression);
                break;

            case MetaProperty meta:
                if (meta.Meta.Name == "new")
                {
                    Construct(SliceConstructKind.New, meta.Span, null);
                }
                else
                {
                    Construct(SliceConstructKind.MemberAccess, LinkAnchor(meta.Meta.Span, meta.Span), () =>
                        Construct(SliceConstructKind.Import, meta.Span, null));
                }

                break;

            case ImportCall import:
                Construct(SliceConstructKind.Call, TokenAt(import.Span.Offset + 1) ?? import.Span, () =>
                {
                    Construct(SliceConstructKind.Import, import.Span, null);
                    Expression(import.Source);
                    Optional(import.Options);
                });
                break;

            case UpdateExpression update:
                Construct(SliceConstructKind.Update, update.Span, () => Expression(update.Operand));
                break;

            case UnaryExpression unary:
                {
                    var kind = unary.Operator switch
                    {
                        UnaryOperator.BitwiseNot => SliceConstructKind.BitwiseNot,
                        UnaryOperator.Typeof => SliceConstructKind.TypeOf,
                        UnaryOperator.Void => SliceConstructKind.Void,
                        UnaryOperator.Delete => SliceConstructKind.Delete,
                        _ => (SliceConstructKind?)null,
                    };

                    if (kind is { } construct)
                    {
                        Construct(construct, unary.Span, () => Expression(unary.Operand));
                    }
                    else
                    {
                        Expression(unary.Operand);
                    }

                    break;
                }

            case AwaitExpression awaited:
                Construct(SliceConstructKind.Await, awaited.Span, () => Expression(awaited.Argument));
                break;

            case YieldExpression yielded:
                Construct(SliceConstructKind.Yield, yielded.Span, () => Optional(yielded.Argument));
                break;

            case BinaryExpression binary:
                {
                    var kind = binary.Operator switch
                    {
                        BinaryOperator.Equal or BinaryOperator.NotEqual => SliceConstructKind.LooseEquality,
                        BinaryOperator.Exponent => SliceConstructKind.Exponentiation,
                        BinaryOperator.Instanceof => SliceConstructKind.Instanceof,
                        BinaryOperator.In => SliceConstructKind.In,
                        _ => (SliceConstructKind?)null,
                    };

                    if (kind is { } construct)
                    {
                        Construct(construct, OperatorAnchor(binary.Left, binary.Span), () =>
                        {
                            Expression(binary.Left);
                            Expression(binary.Right);
                        });
                    }
                    else
                    {
                        Expression(binary.Left);
                        Expression(binary.Right);
                    }

                    break;
                }

            case PrivateInExpression brand:
                Construct(SliceConstructKind.In, OperatorAnchor(brand.Name, brand.Span), () =>
                {
                    Construct(SliceConstructKind.PrivateName, brand.Name.Span, null);
                    Expression(brand.Right);
                });
                break;

            case LogicalExpression logical:
                if (logical.Operator == LogicalOperator.Coalesce)
                {
                    Construct(SliceConstructKind.NullishCoalescing, OperatorAnchor(logical.Left, logical.Span), () =>
                    {
                        Expression(logical.Left);
                        Expression(logical.Right);
                    });
                }
                else
                {
                    Expression(logical.Left);
                    Expression(logical.Right);
                }

                break;

            case ConditionalExpression conditional:
                Expression(conditional.Test);
                Expression(conditional.Consequent);
                Expression(conditional.Alternate);
                break;

            case AssignmentExpression assignment:
                Assignment(assignment);
                break;

            case SequenceExpression sequence:
                Construct(SliceConstructKind.Sequence, sequence.Span, () =>
                {
                    foreach (var item in sequence.Expressions)
                    {
                        Expression(item);
                    }
                });
                break;

            default:
                break;
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=8A54B6
    // Broiler-Human:        PENDING
    private void Property(PropertyDefinition definition)
    {
        switch (definition.PropertyKind)
        {
            case PropertyKind.Shorthand:
                Construct(SliceConstructKind.ShorthandProperty, definition.Span, null);
                break;

            case PropertyKind.Init:
                Construct(SliceConstructKind.ObjectLiteral, definition.Span, () =>
                {
                    Key(definition.Key, definition.Span);
                    Expression(definition.Value);
                });
                break;

            default:
                {
                    var function = (definition.Value as FunctionExpression)?.Function;
                    var kind = definition.PropertyKind switch
                    {
                        PropertyKind.Get => SliceConstructKind.Getter,
                        PropertyKind.Set => SliceConstructKind.Setter,
                        _ => function is { IsGenerator: true } ? SliceConstructKind.Generator : SliceConstructKind.Function,
                    };

                    Construct(kind, definition.Span, () =>
                    {
                        Key(definition.Key, definition.Span);
                        if (function is not null)
                        {
                            FunctionParts(function);
                        }
                    });
                    break;
                }
        }
    }

    // ---- links: member accesses, calls, tagged templates and `new` --------------------------------------------------

    /// <summary>
    /// A chain of links, read as the slice parser read it: every <c>new</c> on the chain first, outermost first, then
    /// the links from the last in the source to the first, each at its token, then the chain's base.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>A <c>new</c> took its callee's whole call chain in the slice parser</b>, so every link after it, its own
    /// argument list among them as a call at its <c>(</c>, sat inside it, and a <c>new</c> after a <c>new</c> took the
    /// rest the same way: <c>new new P(a)()</c> was a New over a New over a call at the second <c>(</c> over a call at
    /// the first. The shared tree puts the argument lists on their <c>new</c> nodes; this walk puts them back where the
    /// slice parser read them.
    /// </para>
    /// <para>
    /// A chain with no <c>new</c> is walked link by link as the tree nests it, which is the same order.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=D2C3DF
    // Broiler-Falsified-If: a chain's constructs come out in an order other than the slice parser's pre-order over the same source
    // Broiler-Human:        PENDING
    private void Chain(Expression top)
    {
        var news = new System.Collections.Generic.List<NewExpression>();
        var links = new System.Collections.Generic.List<(SliceConstructKind Kind, SourceSpan Anchor, System.Action? After)>();
        var bottom = top;

        while (true)
        {
            switch (bottom)
            {
                case ChainExpression chain:
                    bottom = chain.Expression;
                    continue;

                case MemberExpression member:
                    {
                        var key = member.IsComputed ? member.Property as Expression : null;
                        var kind = member.IsOptional ? SliceConstructKind.OptionalChain
                            : member.IsComputed ? SliceConstructKind.ComputedMemberAccess
                            : SliceConstructKind.MemberAccess;

                        links.Add((kind, LinkAnchor(member.Object.Span, member.Span), key is null ? null : () => Expression(key)));
                        bottom = member.Object;
                        continue;
                    }

                case CallExpression call:
                    links.Add((
                        call.IsOptional ? SliceConstructKind.OptionalChain : SliceConstructKind.Call,
                        LinkAnchor(call.Callee.Span, call.Span),
                        () => Arguments(call.Arguments)));
                    bottom = call.Callee;
                    continue;

                case TaggedTemplateExpression tagged:
                    links.Add((SliceConstructKind.TaggedTemplate, tagged.Quasi.Span, null));
                    bottom = tagged.Tag;
                    continue;

                case NewExpression construct:
                    news.Add(construct);
                    if (construct.HasArgumentList)
                    {
                        links.Add((
                            SliceConstructKind.Call,
                            LinkAnchor(construct.Callee.Span, construct.Span),
                            () => Arguments(construct.Arguments)));
                    }

                    bottom = construct.Callee;
                    continue;
            }

            break;
        }

        var end = bottom;
        News(news, 0, () => Links(links, 0, end));
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=4BA585
    // Broiler-Human:        PENDING
    private void News(System.Collections.Generic.List<NewExpression> news, int at, System.Action inside)
    {
        if (at == news.Count)
        {
            inside();
            return;
        }

        Construct(SliceConstructKind.New, news[at].Span, () => News(news, at + 1, inside));
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=0957F1
    // Broiler-Human:        PENDING
    private void Links(
        System.Collections.Generic.List<(SliceConstructKind Kind, SourceSpan Anchor, System.Action? After)> links,
        int at,
        Expression bottom)
    {
        if (at == links.Count)
        {
            Expression(bottom);
            return;
        }

        var (kind, anchor, after) = links[at];
        Construct(kind, anchor, () =>
        {
            Links(links, at + 1, bottom);
            after?.Invoke();
        });
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=EF0DFC
    // Broiler-Human:        PENDING
    private void Arguments(System.Collections.Generic.IReadOnlyList<Expression> arguments)
    {
        foreach (var argument in arguments)
        {
            Expression(argument);
        }
    }

    // ---- assignment ---------------------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=ADF169
    // Broiler-Human:        PENDING
    private void Assignment(AssignmentExpression assignment)
    {
        if (assignment.Operator != AssignmentOperator.Assign)
        {
            Construct(SliceConstructKind.CompoundAssignment, assignment.Span, () =>
            {
                AssignmentTargetRead(assignment.Target);
                Expression(assignment.Value);
            });
            return;
        }

        switch (Unparenthesised(assignment.Target))
        {
            case Identifier name:
                Assigned(name, assignment.Span);
                break;
            default:
                AssignmentTargetRead(assignment.Target);
                break;
        }

        Expression(assignment.Value);
    }

    /// <summary>An assignment's target walked as the slice parser read it: an expression, or a pattern as a literal.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=8B07BA
    // Broiler-Human:        PENDING
    private void AssignmentTargetRead(SyntaxNode target)
    {
        switch (target)
        {
            case ArrayPattern or ObjectPattern:
                PatternLiteral((Pattern)target);
                break;
            case TargetPattern pattern:
                Expression(pattern.Target);
                break;
            case Expression expression:
                Expression(expression);
                break;
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=2EF55A
    // Broiler-Human:        PENDING
    private static SyntaxNode Unparenthesised(SyntaxNode node)
    {
        while (node is ParenthesizedExpression parenthesised)
        {
            node = parenthesised.Expression;
        }

        return node;
    }

    // ---- names: rows RS3 and RS4 --------------------------------------------------------------------------------

    /// <summary>A plain assignment to a name: RS3 over the model's resolution, then RS4 over its declaration's mutability.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=76F239
    // Broiler-Falsified-If: an assignment to a constant the model binds is admitted, or one to a mutable binding is refused
    // Broiler-Human:        PENDING
    private void Assigned(Identifier name, SourceSpan assignment)
    {
        if (model is null)
        {
            return;
        }

        var resolution = model.Resolve(name);

        if (Unresolvable(resolution))
        {
            Refuse(
                SliceSourceDiagnosticCode.UnresolvableIdentifier,
                $"`{name.Name}` resolves to no binding, and this feature manifest declares no " +
                "global object for it to be a property of",
                name.Span);
            return;
        }

        if (resolution.Declaration is { IsMutable: false })
        {
            Refuse(
                SliceSourceDiagnosticCode.AssignmentToConstant,
                $"`{name.Name}` is a constant and cannot be assigned",
                assignment);
        }
    }

    /// <summary>A reference: RS3 over the model's resolution.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=347B72
    // Broiler-Falsified-If: a reference the model resolves to a binding of the unit is refused, or one it resolves as Global is admitted
    // Broiler-Human:        PENDING
    private void Reference(Identifier reference)
    {
        if (model is not null && Unresolvable(model.Resolve(reference)))
        {
            Refuse(
                SliceSourceDiagnosticCode.UnresolvableIdentifier,
                $"`{reference.Name}` resolves to no binding, and this feature manifest declares no " +
                "global object for it to be a property of",
                reference.Span);
        }
    }

    /// <summary>
    /// RS3's condition: the model resolves the name to no binding the unit declares (<c>Global</c>), a <c>Dynamic</c>
    /// resolution (a <c>with</c> or a sloppy direct <c>eval</c> between) followed to its static fallback, the model's own
    /// answer for the lookup past the dynamic scopes.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=A8400B
    // Broiler-Falsified-If: a Dynamic resolution whose fallback is a binding of the unit is refused
    // Broiler-Human:        PENDING
    private static bool Unresolvable(Sem.Resolution resolution)
    {
        var at = resolution;

        while (at.Kind == Sem.ResolutionKind.Dynamic && at.Fallback is { } fallback)
        {
            at = fallback;
        }

        return at.Kind == Sem.ResolutionKind.Global;
    }

    // ---- anchors ------------------------------------------------------------------------------------------------

    /// <summary>Where a link (member, call, optional link) is placed: the token after what it applies to.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=C93984
    // Broiler-Human:        PENDING
    private SourceSpan LinkAnchor(SourceSpan before, SourceSpan node) => TokenAt(before.Offset + before.Length) ?? node;

    /// <summary>Where a binary construct is placed: its operator, the token after its left operand.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=23B781
    // Broiler-Human:        PENDING
    private SourceSpan OperatorAnchor(SyntaxNode left, SourceSpan node) => TokenAt(left.Span.Offset + left.Span.Length) ?? node;

    /// <summary>The first retained token starting at or after <paramref name="offset"/>, as a span.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=41D7E4
    // Broiler-Human:        PENDING
    private SourceSpan? TokenAt(int offset)
    {
        int low = 0, high = tokens.Count - 1, found = -1;

        while (low <= high)
        {
            var middle = (low + high) >> 1;
            if (tokens[middle].Start >= offset)
            {
                found = middle;
                high = middle - 1;
            }
            else
            {
                low = middle + 1;
            }
        }

        if (found < 0 || tokens[found].Kind == TokenKind.EndOfInput)
        {
            return null;
        }

        var token = tokens[found];
        return new SourceSpan(token.Start, token.Length, token.Line, token.Column);
    }

    // ---- recording ----------------------------------------------------------------------------------------------

    /// <summary>
    /// A construct node: counted by the census, or refused by the manifest where it does not admit the kind; then its
    /// children walked.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=8C5C2B
    // Broiler-Falsified-If: a construct the manifest does not admit is not refused, or its children are not walked
    // Broiler-Human:        PENDING
    private void Construct(SliceConstructKind kind, SourceSpan span, System.Action? children)
    {
        if (occurrences is not null && here is not null)
        {
            occurrences[kind] = occurrences.TryGetValue(kind, out var count) ? count + 1 : 1;
            here.Add(kind);
        }
        else if (!SliceManifest.Admits(kind))
        {
            Refuse(
                SliceSourceDiagnosticCode.ConstructOutsideManifest,
                SliceManifest.Describe(kind) + " is not admitted by the declared feature manifest",
                span);
        }

        children?.Invoke();
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=1A7659
    // Broiler-Human:        PENDING
    private void Refuse(SliceSourceDiagnosticCode code, string message, SourceSpan span) =>
        diagnostics.Add(new SliceSourceDiagnostic(code, message, span.Line, span.Column));
}

/// <summary>
/// The slots of one admitted unit, allocated once from the model (reading PR-W2-4): the binding table
/// <see cref="SliceCompilation.Bindings"/> answers, and the slot the lowering reads and writes for each declaration.
/// </summary>
/// <remarks>
/// A <c>var</c> is the program scope's binding of its name, one slot however many declarations name it; a <c>let</c>
/// or a <c>const</c> is its own declaration's slot.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=4C9C68
// Broiler-Human:        PENDING
internal sealed class SliceAllocation(
    (string Name, string Kind, int Slot)[] table,
    System.Collections.Generic.IReadOnlyDictionary<string, int> vars,
    System.Collections.Generic.IReadOnlyDictionary<Sem.Declaration, int> lexical)
{
    /// <summary>No slot at all: the allocation of a unit not yet lowered.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=9F52AC
    // Broiler-Human:        PENDING
    internal static SliceAllocation Empty { get; } = new([], new System.Collections.Generic.Dictionary<string, int>(),
        new System.Collections.Generic.Dictionary<Sem.Declaration, int>());

    /// <summary>The binding table, in slot order.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=7B568E
    // Broiler-Human:        PENDING
    internal (string Name, string Kind, int Slot)[] Table { get; } = table;

    /// <summary>The slot of a declaration the model answers, or null where the allocation gave it none.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=95E926
    // Broiler-Human:        PENDING
    internal int? SlotOf(Sem.Declaration declaration) =>
        declaration.Kind == Sem.BindingKind.Var
            ? vars.TryGetValue(declaration.Name, out var slot) ? slot : null
            : lexical.TryGetValue(declaration, out var lexicalSlot) ? lexicalSlot : null;
}
