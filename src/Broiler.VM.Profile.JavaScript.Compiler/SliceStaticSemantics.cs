// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   43
// Annotated:        43/43
// Exempt:           12
// Human-reviewed:   0/43
// IP risk:          None
// Security risk:    High
// Criteria:         10/10
// Resource impact:  2/10 max
// Unverified:       43
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.ECMAScript.Syntax;
using Sem = Broiler.ECMAScript.Semantics;
using NumericLiteral = Broiler.ECMAScript.Syntax.NumericLiteral;

namespace Broiler.VM.Profile.JavaScript.Compiler;

// (Moved here on 2026-12-04, at SJL-15.4's window 2, from SliceSyntax.cs, whose records window 2 deletes; reading
// PR-W2-2 of bundle sjl-15-001: the wide path reads this type, so it stays, public until no public type names it.)
// (Revised 2026-12-05, at the window's deletion commit, which deletes the public tree records and SliceBinding that
// named it: made internal, as reading PR-W2-2 orders. It read "public enum SliceDeclarationKind".)
/// <summary>How a binding was introduced.</summary>
// Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=41A3AB
// Broiler-Human:        PENDING
internal enum SliceDeclarationKind
{
    /// <summary><c>var</c>: a member of the enclosing hoisting scope's <c>VarDeclaredNames</c>.</summary>
    Var = 0,

    /// <summary><c>let</c>: a member of the enclosing scope's <c>LexicallyDeclaredNames</c>.</summary>
    Let = 1,

    /// <summary><c>const</c>: lexical and immutable.</summary>
    Const = 2,
}

/// <summary>
/// The slice path's static semantics over the shared tree and model (SJL-15.4, window 2; reading PR-W2-7): the
/// admission's refusals, rows RS3 and RS4 and the loop checks, in the slice path's walk order, for a unit the library
/// accepted.
/// </summary>
/// <remarks>
/// <para>
/// <b>One entry, and nothing of the stage it replaces.</b> <see cref="Validate"/> keeps the stage's name, internal, and
/// answers through <see cref="SliceModelSemantics"/>, which reads the shared tree, its retained tokens and the semantic
/// model and analyses no scope (J88:140, X1). Every other early error is the library's, refused before this runs.
/// </para>
/// <para>
/// <i>(Revised 2026-12-05, at SJL-15.4's window-2 deletion commit, JSD-0088's deletion list at window 2.)</i> The
/// class was <c>public sealed class SliceStaticSemantics</c>, the stage over the slice parser's tree: a public
/// constructor over <see cref="SliceParseOptions"/>, a public <c>Diagnostics</c> list, a public
/// <c>Validate(SliceProgram)</c> answering a <c>SliceBindingTable</c>, its own scope analysis (<c>Scope</c>,
/// <c>HoistVarBindings</c>, <c>VarDeclaratorsWithin</c>, <c>DeclareVar</c>, <c>DeclareLexicalNames</c>,
/// <c>DeclareLexical</c>, <c>CheckVarLexicalIntersection</c>, <c>EnterScope</c>, <c>LeaveScope</c>,
/// <c>HoistingScope</c> and <c>Resolve</c>'s scope walk), its checks of rows the library makes (<c>CheckBindingName</c>,
/// the duplicate and collision checks, the legacy-octal and constant-initialiser checks, the assignment-target check
/// <c>VisitAssignmentTarget</c>), and the walk and fields that served them. Its summary read "<b>Every early error the
/// manifest requires, in one stage over the tree.</b>" No product path had called the old <c>Validate</c> since the
/// window's fourth code commit (the owner's answer 47b of 2026-12-04, reading (b)); this commit deletes it with the tree
/// it read, and the class is internal and static, holding the one entry that stays. The binding record and table it
/// answered, <c>SliceBinding</c> and <c>SliceBindingTable</c>, and the identity comparer for the tree's nodes,
/// <c>SliceNodeIdentityComparer</c>, go with it (readings PR-W2-3 and PR-W2-5, JSD-0088's addition of 2026-12-04 to
/// its deletion list); the slice path's binding table is <see cref="SliceAllocation"/>'s, read by the lowering and by
/// <c>SliceCompilation.Bindings</c> (decision D-tables).
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=E72C08
// Broiler-Falsified-If: an early error is reported here that the library makes, or this stage analyses scope itself
// Broiler-Human:        PENDING
internal static class SliceStaticSemantics
{
    /// <summary>
    /// The slice path's static semantics over the shared tree and model (SJL-15.4, window 2; reading PR-W2-7): the
    /// admission's refusals, rows RS3 and RS4 and the loop checks, in the slice path's walk order, for a unit the
    /// library accepted. The name stays, internal. <i>(Revised 2026-12-05, at the window's deletion commit: it ended
    /// "the member below, over the slice parser's tree, goes with it", which this commit deletes.)</i>
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=A2E40A
    // Broiler-Human:        PENDING
    internal static System.Collections.Generic.IReadOnlyList<SliceSourceDiagnostic> Validate(
        ProgramNode tree,
        Sem.SemanticModel model,
        System.Collections.Generic.IReadOnlyList<Token> tokens) =>
        SliceModelSemantics.Validate(tree, model, tokens);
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
/// <c>Allocate</c> makes (answer 47b of 2026-12-04, reading (b), JSD-0088's cut-over record of window 2). The old
/// <c>Validate(SliceProgram)</c> is deleted, with the slice tokenizer and parser, at the window's deletion commit
/// (revised 2026-12-05, at that commit; the sentence read: "and the old <c>Validate(SliceProgram)</c> above is called
/// from nowhere in the slice path until the window's deletion commit removes it."). This class itself analyses no
/// scope.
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
