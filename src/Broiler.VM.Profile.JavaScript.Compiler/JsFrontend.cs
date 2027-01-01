// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   9
// Annotated:        9/9
// Exempt:           6
// Human-reviewed:   0/9
// IP risk:          Low
// Security risk:    High
// Criteria:         5/5
// Resource impact:  2/10 max
// Unverified:       9
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.ECMAScript.Syntax;
using NumericLiteral = Broiler.ECMAScript.Syntax.NumericLiteral;

namespace Broiler.VM.Profile.JavaScript.Compiler;

/// <summary>
/// The wide path's parse: the shared syntax library's request built from this family's options, its
/// answer mapped onto this family's registry, and its tree handed to the lowering with the side tables it
/// reads beside it (JSD-0083, decisions D10, D11, D15, D16, D18 and D20; milestone SJL-13.3, steps 1 and 2).
/// </summary>
/// <remarks>
/// <para>
/// <b><see cref="SliceParseOptions"/> stays this family's options, and the request is built here</b>
/// (decision D16): the goal and the nesting bound from the options, the eval flags as forced strictness
/// and the inherited context, and top-level <c>await</c> from the module options, as the wide parser
/// read them. No shared type crosses this assembly's public surface (rule I6).
/// </para>
/// <para>
/// <b>The order is the wide parser's, with one stage added</b> (decision D18): the library's parse, and
/// when it reported nothing, the admission walk over the shared tree, which makes the BigInt refusals
/// and the module specifier's well-formedness that the wide parser made during the parse, and records
/// each admitted BigInt's value and whether the unit awaits at its top level. A refusal of either stops
/// the unit before the numeric admission and the binder, as the parser's did.
/// </para>
/// <para>
/// <b>A refused unit's list holds the library's first refusal alone, and it is this family's</b>
/// (decision D11): the request asks the library for its first refusal only, the library's shared code
/// becomes the registry code the mapping gives it, and its text is the one this family rendered for that
/// rule.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=008648
// Broiler-Falsified-If: a source the wide path parsed is parsed under another goal, strictness, function context, top-level-await switch or nesting bound than its options and eval flags give, or a unit the parse or the admission walk refused reaches the numeric admission or the binder
// Broiler-Human:        PENDING
internal static class JsFrontend
{
    /// <summary>
    /// The answer of one parse: the trees, the refusal, the module's top-level await, and the side tables
    /// the lowering reads beside the shared tree, each keyed by a node's identity (SJL-13.3, step 2).
    /// </summary>
    /// <param name="Tree">The library's tree, or <see langword="null"/> when the unit was refused.</param>
    /// <param name="Diagnostics">
    /// The library's first refusal alone (decision D11), or the admission walk's refusals, in the order
    /// this family reports them; empty for an accepted unit.
    /// </param>
    /// <remarks>
    /// (Revised 2026-11-30, at SJL-15.3's window 1: the record's third member, <c>SawTopLevelAwait</c>, "Whether the unit
    /// awaits outside every function, by the wide parser's rule (decision D20)", is deleted with the admission walk's
    /// answer it carried; a module's top-level await is the model's module record's (row MR2, reading PR-11).)
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=7D9A9C
    // Broiler-Human:        PENDING
    internal sealed record Parsed(
        ProgramNode? Tree,
        System.Collections.Generic.IReadOnlyList<SliceSourceDiagnostic> Diagnostics)
    {
        /// <summary>The unit's source text, which a string literal's raw text and the end of the source are read from.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=C91EFB
        // Broiler-Human:        PENDING
        internal string Text { get; init; } = string.Empty;

        /// <summary>A module's retained tokens, whose anchors the tree does not carry; empty for a script.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=1A4886
        // Broiler-Human:        PENDING
        internal System.Collections.Generic.IReadOnlyList<Token> Tokens { get; init; } = [];

        /// <summary>Each admitted BigInt literal's value, a key's included, by the literal's identity: the admission walk's.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=6A8A0C
        // Broiler-Human:        PENDING
        internal System.Collections.Generic.IReadOnlyDictionary<NumericLiteral, System.Numerics.BigInteger> BigInts { get; init; } =
            new System.Collections.Generic.Dictionary<NumericLiteral, System.Numerics.BigInteger>();

        /// <summary>The strictness the library decided for each function and for the program, by the node's identity.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=4D39DE
        // Broiler-Human:        PENDING
        internal System.Collections.Generic.IReadOnlyDictionary<SyntaxNode, bool> Strictness { get; init; } =
            new System.Collections.Generic.Dictionary<SyntaxNode, bool>();

        /// <summary>
        /// The library's semantic model of the unit (SJL-15.3, window 1), or <see langword="null"/> when the
        /// model was not asked for, or the unit's model refused it and <see cref="SemanticRefusals"/> holds why.
        /// </summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=9F4662
        // Broiler-Human:        PENDING
        internal Broiler.ECMAScript.Semantics.SemanticModel? Model { get; init; }

        /// <summary>
        /// The library's first refusal of the model's own early errors, the stage table's <c>semantics</c> rows,
        /// mapped onto this family's registry; empty when the model admitted the unit or was not asked for.
        /// </summary>
        /// <remarks>
        /// <b>It is reported where the binder's refusals were</b>, after the admission walk's and the numeric
        /// admission's, so that a unit those stages refuse is refused by them as before, and a unit only the
        /// model refuses has the library's first refusal alone in place of the binder's list (correspondence
        /// rows EE1 and EE2, part B's class S7 of bundle <c>sjl-15-001</c>).
        /// </remarks>
        // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=9C95F9
        // Broiler-Falsified-If: a unit the model refuses is reported with a list other than the library's first refusal, or before the admission walk's or the numeric admission's refusal of the same unit
        // Broiler-Human:        PENDING
        internal System.Collections.Generic.IReadOnlyList<SliceSourceDiagnostic> SemanticRefusals { get; init; } = [];
    }

    /// <summary>
    /// Parses one unit of the wide path through the shared library, then makes the admission walk over
    /// its tree, and hands the tree on with the side tables the lowering reads beside it.
    /// </summary>
    /// <param name="text">The unit's source text.</param>
    /// <param name="options">The unit's parse options, eval flags included.</param>
    /// <param name="forceStrict">
    /// Whether the unit is strict code by the caller's choice: the script's forced strictness, and for
    /// eval code its request's <c>Strict</c> flag, which the caller folds in once for the parse and the
    /// binder alike (decision D16).
    /// </param>
    /// <param name="admitsBigInt">Whether the request's manifest admits BigInt literals.</param>
    /// <param name="model">
    /// Whether the library also builds its semantic model (SJL-15.3, window 1): on for the units the binder ran on,
    /// a script, eval code and a module compiled, and off for the module-requests path, which never ran the binder.
    /// </param>
    /// <remarks>
    /// <b>A unit the model refuses is parsed once more without it</b>, so that the syntax refusals, the admission
    /// walk's and the numeric admission's come first, in the order the binder's refusals came after them; the
    /// model's refusal is then handed on in <see cref="Parsed.SemanticRefusals"/> for the caller to report where
    /// the binder's were. An accepted unit is parsed once.
    /// </remarks>
    // (Revised 2026-11-30, at SJL-15.3's window 1, after review: the criterion below states the contract of the
    // double parse above and no longer ties a module's top-level await to the admission walk, which the lowering stops
    // reading at the branch's commit on the module record (row MR2). It read "a unit with any library diagnostic or
    // admission refusal answers a tree, a unit with none answers a refusal, or an accepted unit's top-level-await
    // answer is not the admission walk's".)
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=956428
    // Broiler-Falsified-If: a unit with a syntax diagnostic or an admission refusal answers a tree, a unit only the model refuses and the admission walk admits answers anything but the model-off parse's tree with the model's refusals and no model, or a unit parsed with the model that nothing refuses answers anything but its tree and its model with no refusal
    // Broiler-Human:        PENDING
    internal static Parsed Parse(
        string text,
        SliceParseOptions options,
        bool forceStrict,
        bool admitsBigInt,
        bool model,
        System.Collections.Generic.IReadOnlyList<string>? visiblePrivateNames = null)
    {
        var result = SyntaxParser.Parse(Request(text, options, forceStrict, model, visiblePrivateNames));
        System.Collections.Generic.List<SliceSourceDiagnostic>? semantic = null;

        if (model && result.Diagnostics.Count != 0 && OnlySemantic(result.Diagnostics))
        {
            semantic = new System.Collections.Generic.List<SliceSourceDiagnostic>(result.Diagnostics.Count);

            foreach (var diagnostic in result.Diagnostics)
            {
                if (semantic.Count >= SliceSourceDiagnostic.MaximumPerStage)
                {
                    break;
                }

                semantic.Add(JsFrontendDiagnostics.Map(diagnostic, text));
            }

            result = SyntaxParser.Parse(Request(text, options, forceStrict, model: false, visiblePrivateNames));
        }

        if (result.Diagnostics.Count != 0 || result.Tree is null)
        {
            var refusals = new System.Collections.Generic.List<SliceSourceDiagnostic>(result.Diagnostics.Count);

            foreach (var diagnostic in result.Diagnostics)
            {
                if (refusals.Count >= SliceSourceDiagnostic.MaximumPerStage)
                {
                    break;
                }

                refusals.Add(JsFrontendDiagnostics.Map(diagnostic, text));
            }

            return new Parsed(null, refusals);
        }

        var admission = JsAdmissionWalk.Walk(result.Tree, options, admitsBigInt);

        if (admission.Count != 0)
        {
            return new Parsed(null, admission.Refusals());
        }

        var tables = result.Declarations ?? throw new System.InvalidOperationException(
            "the library answered an accepted parse with no declaration tables");

        var strictness = new System.Collections.Generic.Dictionary<SyntaxNode, bool>(
            System.Collections.Generic.ReferenceEqualityComparer.Instance);

        foreach (var facts in tables.Functions)
        {
            strictness[facts.Node] = facts.IsStrict;
        }

        return new Parsed(result.Tree, [])
        {
            Text = text,
            Tokens = result.Tokens,
            BigInts = admission.BigIntValues,
            Strictness = strictness,
            Model = semantic is null ? result.Model : null,
            SemanticRefusals = semantic is null ? [] : semantic,
        };
    }

    /// <summary>
    /// The library's first refusal of a dynamic function's parameter text under the goal FormalParameters, or else of its
    /// body text under FunctionBody, each with the kind's function kind (SJL-15.3, window 1; hand-off H18;
    /// CreateDynamicFunction's two parses), mapped onto this family's registry; empty when both parse.
    /// </summary>
    /// <remarks>
    /// <b>The places are the texts' own</b>, line and column within the parameter text or the body text, since that is
    /// the text the library read; the assembled source's places are the compile's, which follows when both parse.
    /// The nesting bound is the unit's own, as it is for that compile.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=484D1A
    // Broiler-Falsified-If: a parameter text or body text the library refuses under its goal and kind is answered with no refusal, or one it admits with one
    // Broiler-Human:        PENDING
    internal static System.Collections.Generic.IReadOnlyList<SliceSourceDiagnostic> CheckDynamicFunction(
        Format.JsFormat.FunctionRequestKind kind, string parameters, string body, int maximumNestingDepth)
    {
        var functionKind = kind switch
        {
            Format.JsFormat.FunctionRequestKind.Generator => DynamicFunctionKind.Generator,
            Format.JsFormat.FunctionRequestKind.Async => DynamicFunctionKind.Async,
            Format.JsFormat.FunctionRequestKind.AsyncGenerator => DynamicFunctionKind.AsyncGenerator,
            _ => DynamicFunctionKind.Normal,
        };

        foreach (var (goal, text) in new[] { (ParseGoal.FormalParameters, parameters), (ParseGoal.FunctionBody, body) })
        {
            var result = SyntaxParser.Parse(new ParseRequest(new SourceText(text), goal, JsCompilerUnicode.Tables, JsRegularExpressionValidator.Instance)
            {
                Switches = ParseSwitches.For(goal),
                Limits = new ParseLimits
                {
                    NestingDepth = new Broiler.ECMAScript.DepthLimit(maximumNestingDepth),
                    DiagnosticCap = SliceSourceDiagnostic.MaximumPerStage,
                    Reporting = ErrorReporting.FirstError,
                },
                FunctionKind = functionKind,
            });

            if (result.Diagnostics.Count != 0)
            {
                return [JsFrontendDiagnostics.Map(result.Diagnostics[0], text)];
            }
        }

        return [];
    }

    /// <summary>
    /// The slice path's parse of one unit (SJL-15.4, reading PR-W2-26a): the shared tree, the semantic model, the
    /// retained tokens; or the library's first refusal mapped onto this family's registry, with no tree.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=1ED0F1
    // Broiler-Human:        PENDING
    internal sealed record SliceParsed(
        ProgramNode? Tree,
        Broiler.ECMAScript.Semantics.SemanticModel? Model,
        System.Collections.Generic.IReadOnlyList<Token> Tokens,
        SliceSourceDiagnostic? Refusal);

    /// <summary>
    /// The slice path's own parse entry (SJL-15.4, reading PR-W2-26a): the library's parse with the semantic model
    /// asked for where <paramref name="model"/> says so and the tokens retained for every goal, and no admission walk.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>It shares only <see cref="Request"/> with <see cref="Parse"/>, and <see cref="Parse"/> is unchanged</b>: the
    /// wide path keeps its admission walk and its model-off second parse, and the slice path keeps the model of every
    /// unit the library accepts, which its static semantics reads (rows RS3 and RS4, FF1, SL1). A unit the library
    /// refuses has no tree, and its first refusal, mapped by <see cref="JsFrontendDiagnostics"/>, is the unit's answer.
    /// </para>
    /// <para>
    /// <b>The tokens are retained for scripts as well as modules</b>, because the slice path's admission places a link
    /// or an operator at its token, as the slice parser placed it (decision D15; the owner's answer 43b of 2026-12-03,
    /// "token-anchored placement"). The request is otherwise <see cref="Request"/>'s, forced strictness off.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=8114DA
    // Broiler-Human:        PENDING
    internal static SliceParsed ParseSlice(string text, SliceParseOptions options, bool model)
    {
        var result = SyntaxParser.Parse(WithTokens(Request(text, options, forceStrict: false, model, null)));

        if (result.Diagnostics.Count == 0 && result.Tree is not null)
        {
            return new SliceParsed(result.Tree, result.Model, result.Tokens, null);
        }

        if (result.Diagnostics.Count == 0)
        {
            throw new System.Diagnostics.UnreachableException("the library answered neither a tree nor a refusal");
        }

        return new SliceParsed(null, null, [], JsFrontendDiagnostics.Map(result.Diagnostics[0], text));
    }

    /// <summary><see cref="Request"/>'s request with its tokens retained, every other member as it built them.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=9EBD60
    // Broiler-Human:        PENDING
    private static ParseRequest WithTokens(ParseRequest request) =>
        new(request.Source, request.Goal, request.UnicodeTables, request.RegularExpressions)
        {
            Switches = request.Switches,
            Limits = request.Limits,
            BuildSemanticModel = request.BuildSemanticModel,
            Context = request.Context,
            Extensions = request.Extensions,
            Proposals = request.Proposals,
            FunctionKind = request.FunctionKind,
            Meter = request.Meter,
            RetainTokens = true,
        };

    /// <summary>Whether every diagnostic of a refused parse is one of the model's own, a <c>semantics</c> row.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=3FF6B5
    // Broiler-Human:        PENDING
    private static bool OnlySemantic(System.Collections.Generic.IReadOnlyList<SyntaxDiagnostic> diagnostics)
    {
        foreach (var diagnostic in diagnostics)
        {
            if (diagnostic.Phase != DiagnosticPhase.Semantics)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>The library's request for one unit, from this family's options (decision D16).</summary>
    /// <remarks>
    /// <para>
    /// <b>Eval code is the eval goal</b>, the forced strictness is the caller's (its <c>Strict</c> flag
    /// already folded in, the one site of that mapping being the compiler's, which hands the binder the
    /// same value), and its function, method, derived-constructor and field-initialiser flags are the
    /// inherited context. The visible private names are not passed (decision D16): an evaluated
    /// program's undeclared private name stays the executor's run-time check.
    /// </para>
    /// <para>
    /// <b>Top-level <c>await</c> is the module options' switch</b>, as the wide parser read it: a
    /// script never awaits at its top level, whatever its options say.
    /// </para>
    /// <para>
    /// <b>HTML-like comments by goal and Annex B on</b> are the library's defaults for each goal
    /// (decision D17), and so are the absent proposals and lexer extensions: this family admits none.
    /// The library is asked for its first refusal only (decision D11 as revised on 2026-10-26; the
    /// all-errors mode stays the library's parameter for an engine that asks for it later), and the
    /// regular-expression literal is validated by this family's validator (decision D7). Tokens are
    /// retained for the module goal alone, whose anchors the tree does not carry (decision D15).
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=ED4001
    // Broiler-Falsified-If: the caller's forced strictness does not force strict code, an eval unit's function flag does not admit new.target, a script's options admit top-level await, a module's nesting bound differs from its options', or a refused unit reports more than one parse diagnostic
    // Broiler-Human:        PENDING
    // (Revised 2026-11-30, at SJL-15.3's window 1, row PN1: eval code's visible private names are passed, the request's
    // where it carried them and none where its flags place the call outside every class body; the remarks' "The visible
    // private names are not passed (decision D16)" is left as written, and JSD-0083's decision D16 gets a dated note.
    // The criterion is unchanged.)
    private static ParseRequest Request(
        string text,
        SliceParseOptions options,
        bool forceStrict,
        bool model,
        System.Collections.Generic.IReadOnlyList<string>? visiblePrivateNames)
    {
        var flags = options.EvalFlags;
        var evaluated = options.IsEval;
        var goal = options.Goal == SliceGoal.Module
            ? ParseGoal.Module
            : evaluated ? ParseGoal.Eval : ParseGoal.Script;

        var switches = ParseSwitches.For(goal) with
        {
            ForcedStrict = forceStrict,
            TopLevelAwait = goal == ParseGoal.Module && options.AllowTopLevelAwait,
        };

        var limits = new ParseLimits
        {
            NestingDepth = new Broiler.ECMAScript.DepthLimit(options.MaximumNestingDepth),
            DiagnosticCap = SliceSourceDiagnostic.MaximumPerStage,
            Reporting = ErrorReporting.FirstError,
        };

        var source = new SourceText(text);

        return evaluated
            ? new ParseRequest(source, goal, JsCompilerUnicode.Tables, JsRegularExpressionValidator.Instance)
            {
                Switches = switches,
                Limits = limits,
                BuildSemanticModel = model,
                Context = new InheritedContext
                {
                    InFunction = (flags & Format.JsFormat.EvalRequestFlags.InFunction) != 0,
                    InMethod = (flags & Format.JsFormat.EvalRequestFlags.InMethod) != 0,
                    InDerivedConstructor = (flags & Format.JsFormat.EvalRequestFlags.InDerivedConstructor) != 0,
                    InClassFieldInitializer = (flags & Format.JsFormat.EvalRequestFlags.InClassFieldInitializer) != 0,

                    // A CALL OUTSIDE EVERY CLASS BODY SEES NO PRIVATE NAME (PerformEval's privateEnv is null), so the
                    // library checks every private name the eval code uses against none; a call inside one sees the names
                    // its request carried, and where it carried none the check stays the executor's, as before.
                    VisiblePrivateNames = (flags & Format.JsFormat.EvalRequestFlags.InClassBody) == 0
                        ? []
                        : visiblePrivateNames,
                },
            }
            : new ParseRequest(source, goal, JsCompilerUnicode.Tables, JsRegularExpressionValidator.Instance)
            {
                Switches = switches,
                Limits = limits,
                BuildSemanticModel = model,
                RetainTokens = goal == ParseGoal.Module,
            };
    }
}
