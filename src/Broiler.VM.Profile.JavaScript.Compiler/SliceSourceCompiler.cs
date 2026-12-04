// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   28
// Annotated:        28/28
// Exempt:           10
// Human-reviewed:   0/28
// IP risk:          None
// Security risk:    High
// Criteria:         20/20
// Resource impact:  2/10 max
// Unverified:       28
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Profile.JavaScript.Compiler;

/// <summary>
/// What compiling one source text produced: an artifact, or the refusals that stopped it.
/// </summary>
/// <remarks>
/// Exactly one side is populated. A result carrying both an artifact and a diagnostic would be a
/// front end that emitted something it had already refused, which is the shape the boundary
/// decision below exists to forbid.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=A28A22
// Broiler-Falsified-If: a result carries artifact bytes and a diagnostic at once
// Broiler-Human:        PENDING
public sealed record SliceCompilation(
    byte[]? Artifact,
    System.Collections.Generic.IReadOnlyList<SliceSourceDiagnostic> Diagnostics,
    bool IsStrict)
{
    /// <summary>Whether an artifact was produced.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=65EEB8
    // Broiler-Human:        PENDING
    public bool Succeeded => Artifact is not null;

    /// <summary>
    /// The binding table the slice static semantics answered: each binding's name, its kind as the
    /// keyword that declared it (<c>var</c>, <c>let</c> or <c>const</c>) and its frame slot, in slot
    /// order; empty when the static semantics did not validate the program.
    /// </summary>
    /// <remarks>
    /// <b>Strings and integers, and no type of the slice path</b> (JSD-0088's decision D-tables), so
    /// that a reader of the table names no type either window deletes. It is filled from the table
    /// the lowering reads, and it changes no artifact byte, no diagnostic and no census line.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=4399D0
    // Broiler-Human:        PENDING
    public System.Collections.Generic.IReadOnlyList<(string Name, string Kind, int Slot)> Bindings
    {
        get;
        internal init;
    } = [];
}

/// <summary>
/// The front end: source text in, one <c>broiler.javascript.slice</c> artifact out.
/// </summary>
/// <remarks>
/// <para>
/// <b>This is where the verification boundary falls, and the answer is recorded rather than
/// implied.</b> Roadmap section 9 leaves two questions open and this type answers both.
/// </para>
/// <para>
/// <i>Does the verifier re-derive every early error from artifact bytes?</i> <b>No.</b> Source
/// carrying an early error never becomes an artifact: it is refused at the seam, with a code from
/// the registry's <c>embedder-seam</c> half, and no artifact exists for a verifier to read. What
/// the verifier checks is what bytes can be wrong about - framing, limits, opcodes, stack
/// discipline, reachability - and it checks that over every artifact whatever produced it, because
/// an artifact does not have to come from this lowering and a verifier that trusted one would be a
/// verifier for one producer. The two stages check disjoint things, and neither repeats the other.
/// </para>
/// <para>
/// <i>What answer does an artifact that is both malformed in framing and invalid in static
/// semantics get?</i> <b>The framing one, and it is not a phase-order tie-break.</b> Static
/// semantics is a property of a tree and there is no tree - the bytes were never source. The
/// phases are unfused by construction: two assemblies, two input types, runs that need not share a
/// process. A profile that fused them would score a doubly-bad input differently, and a named case
/// fails if these ever fuse.
/// </para>
/// <para>
/// <b>The lowering is deterministic.</b> The same source, lowering version and format version
/// produce a byte-identical artifact: constants are interned in first-mention order, slots are
/// allocated in declaration order, and nothing here reads a clock, a hash seed, or an identity.
/// No consumer requires this today - a host's cache keys on source and versions rather than on
/// output bytes - but retrofitting determinism means auditing every iteration order and
/// identity-derived value in a finished compiler, so it is preserved rather than engineered for.
/// </para>
/// <para>
/// <b>Three shapes it could not emit, and all three are repaired</b> <i>(corrected: JSC-58,
/// JSC-60, JSC-64, JSC-65)</i>. This paragraph named one - a loop whose exit is reachable from
/// nothing - and called it the format's answer rather than this lowering's. A conformance suite
/// found thirteen files failing on a different one; two more turned up behind them; and the shape
/// originally named turned out not to be the format's answer either.
/// <list type="bullet">
/// <item><description>
/// <b>A loop whose body always exits</b> left its update and its back-edge unreachable.
/// <see cref="SliceControlFlow"/> answers whether control can reach past a statement, and a loop's
/// continuation is emitted only where something reaches it.
/// </description></item>
/// <item><description>
/// <b>A block after a statement control cannot pass</b> was lowered whole. It stops there now.
/// Suppressing a <c>var</c> declaration is safe because the instance's constructor writes
/// <c>undefined</c> into every slot, which is what hoisting means.
/// </description></item>
/// <item><description>
/// <b>A loop nothing can leave</b> made the program's own tail unreachable, and suppressing a tail
/// was said to leave a function with no terminator. The verifier requires every REACHABLE PATH to
/// end in a return, and such a loop has no path that ends: the code finishes on a backward jump
/// rather than by falling off the end. The tail is suppressed and the program runs until it spends
/// its allowance. <b>A test that can never be false is also not a branch</b>, without which the
/// suppressed tail leaves a <c>JumpIfFalse</c> pointing past the end of the code.
/// </description></item>
/// </list>
/// <b>Every one of them is conservative in the same direction:</b> where the analysis is unsure it
/// says "reachable", which is what this lowering did unconditionally before. One retained artifact
/// changed bytes across all of it - <c>source-break-leaves-the-loop</c>, which lost a test and a
/// branch and answers what it always did.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=9A3F54
// Broiler-Falsified-If: two compilations of one source under one options value differ by a byte, or an early error reaches the verifier as an artifact
// Broiler-Human:        PENDING
public sealed class SliceSourceCompiler
{
    /// <summary>The entry-point name a compiled program declares.</summary>
    /// <remarks>
    /// The same name JS-1's hand-written lowering uses, deliberately: a host that could invoke a
    /// hand-built corpus entry can invoke a compiled program without learning a second convention,
    /// and the two lowerings stay comparable while both exist.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=A4BCCA
    // Broiler-Human:        PENDING
    public const string MainEntry = "main";

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=C9E66E
    // Broiler-Human:        PENDING
    private readonly SliceProgramBuilder builder = new();
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=35BE4C
    // Broiler-Human:        PENDING
    private readonly System.Collections.Generic.List<SliceSourceDiagnostic> diagnostics = [];
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=0CBEC3
    // Broiler-Human:        PENDING
    private readonly System.Collections.Generic.List<(SliceLabel Break, SliceLabel Continue)> loops = [];

    /// <summary>
    /// The lexical slots whose initialiser has already been lowered, which is what the temporal
    /// dead zone is about.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>A set of slots rather than an analysis, because this lowering walks the tree in the
    /// order the program runs.</b> Statements are lowered in source order and an expression's
    /// operands before the expression, so a reference reached while its binding is not yet in this
    /// set is a reference the running program would reach before the initialiser - which is
    /// exactly the language's dead zone.
    /// </para>
    /// <para>
    /// <b>That equivalence holds because of what this manifest leaves out.</b> There is no
    /// function, no closure, no <c>eval</c> and no label, so there is no way to re-enter the middle
    /// of a block or to defer a read past its lexical position. In a manifest with any of those it
    /// would be a runtime question and this set would be wrong; here the two orders are the same
    /// order.
    /// </para>
    /// <para>
    /// <b>Only <c>let</c> and <c>const</c> are in it.</b> A <c>var</c> is initialised to
    /// <c>undefined</c> when its scope is entered, so reading one early is <c>undefined</c> and
    /// not an error - which is the difference the dead zone exists to draw.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=33EDE7
    // Broiler-Human:        PENDING
    private readonly System.Collections.Generic.HashSet<int> initialised = [];
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=6C3C87
    // Broiler-Human:        PENDING
    private System.Collections.Generic.IReadOnlyDictionary<SliceNode, SliceBinding> resolutions =
        new System.Collections.Generic.Dictionary<SliceNode, SliceBinding>(
            System.Collections.Generic.ReferenceEqualityComparer.Instance);
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=93A008
    // Broiler-Human:        PENDING
    private int completionSlot;
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=E83F7B
    // Broiler-Human:        PENDING
    private int height;
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=22AB4C
    // Broiler-Human:        PENDING
    private int maximumHeight;
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=71B144
    // Broiler-Human:        PENDING
    private int lastPositionOffset = -1;

    /// <summary>Compiles <paramref name="source"/> under <paramref name="options"/>.</summary>
    /// <remarks>
    /// The three stages run in order and the first to refuse stops the rest. A tokenizing failure
    /// is not handed to the parser and a parse failure is not handed to the validator, because a
    /// stage fed a tree the previous stage did not vouch for reports about a program the source
    /// never contained.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=CCBB5B
    // Broiler-Falsified-If: a stage runs over a tree the previous stage refused
    // Broiler-Human:        PENDING
    public static SliceCompilation Compile(string source, SliceParseOptions options)
    {
        System.ArgumentNullException.ThrowIfNull(source);

        return CompilationStack.Run(() => CompileOnTheDeclaredStack(source, options));
    }

    /// <summary>The compilation itself, on the stack <see cref="CompilationStack"/> declared.</summary>
    /// <remarks>
    /// Split from its entry point rather than wrapped in place so the thread is created once per
    /// compilation and not once per stage: every stage below walks the same tree, and each of them
    /// recurses over it.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=FF651D
    // Broiler-Falsified-If: a stage below runs on the caller's stack rather than the declared one
    // Broiler-Human:        PENDING
    private static SliceCompilation CompileOnTheDeclaredStack(
        string source, SliceParseOptions options)
    {
        // (2026-12-04, SJL-15.4's window 2, its third code commit.) The slice path parses with the shared library and
        // the model (reading PR-W2-26a): the library's first refusal is the unit's answer; otherwise the static
        // semantics over the shared tree and the model refuse or admit (rows SC1, DE1-DE3, RS1, RS3, RS4, SL3), the
        // unit's strictness is the model's (row FF1), and an admitted unit's binding table is allocated once, from the
        // model, in row SL1's base order (reading PR-W2-4).
        //
        // The interim, stated exactly (corrected 2026-12-04, after review of the commit that wrote this comment; it
        // read: "Until the lowering reads the shared tree (the window's next commit), an admitted unit is lowered from
        // the slice parser's tree as before; where the slice tokenizer or parser refuses a unit the library and the
        // admission accept, its refusal stays the answer until then."). Until the lowering reads the shared tree, every
        // unit the library accepts and the admission admits is run again through the OLD slice path in
        // LowerFromTheSliceParsersTree: the slice tokenizer, the slice parser and the old SliceStaticSemantics
        // .Validate(SliceProgram), which is the scope analysis JSD-0088 deletes. Its resolutions feed the lowering's
        // slot lookup, and the first refusal of any of the three (the old analysis's own checks among them: 2201, 2202,
        // 2205 and its RS3) stays the unit's answer, with that path's strictness; only an accepted unit, or a refusal of
        // the lowering itself (2301-2399), is answered with the model's strictness and the model's binding table. The
        // plan allows the old path beside the new only in scratch (J88:140, X1: never two producers in a committed
        // product path), so this interim is an open decision for the owner, recorded in JSD-0088's cut-over record of
        // window 2 (note of 2026-12-04, after review); nothing here decides it. A unit the library refuses has no tree
        // (W2-0's M4), so its strictness below is the goal's, not the source's: a refused script that begins with
        // "use strict" answers IsStrict false where the base answered true, also named there for the owner.
        var parsed = JsFrontend.ParseSlice(source, options, model: true);

        if (parsed.Refusal is not null || parsed.Tree is null || parsed.Model is null)
        {
            return new SliceCompilation(null, [parsed.Refusal!], options.GoalIsStrict);
        }

        var strict = parsed.Model.FactsOf(parsed.Tree).IsStrict;
        var refusals = SliceStaticSemantics.Validate(parsed.Tree, parsed.Model, parsed.Tokens);

        if (refusals.Count > 0)
        {
            return new SliceCompilation(null, [.. refusals], strict);
        }

        var lowered = LowerFromTheSliceParsersTree(source, options);

        return lowered.Succeeded || lowered.Diagnostics.Count == 0 || (int)lowered.Diagnostics[0].Code is >= 2301 and <= 2399
            ? lowered with { IsStrict = strict, Bindings = SliceModelSemantics.Allocate(parsed.Model) }
            : lowered;
    }

    /// <summary>
    /// The lowering's input until the window's next commit: the slice parser's tree, and the slice static semantics'
    /// resolutions over it, which the lowering's slot lookup reads.
    /// </summary>
    /// <remarks>
    /// (2026-12-04, after review.) This is the old slice path whole: the slice tokenizer, the slice parser and the old
    /// <c>SliceStaticSemantics.Validate(SliceProgram)</c>, the scope analysis JSD-0088 deletes, run over every
    /// unit the library accepts and the admission admits. The first refusal of any of them is returned as it is, and
    /// the caller lets it stand as the unit's answer; that interim is an open decision for the owner (JSD-0088's
    /// cut-over record of window 2).
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=EB927E
    // Broiler-Falsified-If: an admitted unit is lowered from a tree other than the one its slots were resolved over
    // Broiler-Human:        PENDING
    private static SliceCompilation LowerFromTheSliceParsersTree(
        string source, SliceParseOptions options)
    {
        var tokenizer = new SliceTokenizer(source);
        var tokens = tokenizer.Tokenize();

        if (tokenizer.Diagnostics.Count > 0)
        {
            return new SliceCompilation(null, [.. tokenizer.Diagnostics], options.GoalIsStrict);
        }

        var parser = new SliceParser(tokens, options);
        var program = parser.ParseProgram();

        if (parser.Diagnostics.Count > 0)
        {
            return new SliceCompilation(null, [.. parser.Diagnostics], options.GoalIsStrict);
        }

        var semantics = new SliceStaticSemantics(options);
        var bindings = semantics.Validate(program);

        if (semantics.Diagnostics.Count > 0)
        {
            return new SliceCompilation(null, [.. semantics.Diagnostics], bindings.IsStrict);
        }

        return new SliceSourceCompiler().Lower(program, bindings, options) with
        {
            Bindings = Table(bindings),
        };
    }

    /// <summary>
    /// The binding table as <see cref="SliceCompilation.Bindings"/> answers it: one entry per slot,
    /// in slot order, each slot's binding as its name, its declaring keyword and its slot.
    /// </summary>
    /// <remarks>
    /// Every slot the static semantics allocates is given to a declarator it resolves, so each slot
    /// below the count has its binding, and a <c>var</c> declared twice is one binding in one slot.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=7E8A08
    // Broiler-Human:        PENDING
    private static (string Name, string Kind, int Slot)[] Table(SliceBindingTable bindings)
    {
        var table = new (string Name, string Kind, int Slot)[bindings.SlotCount];

        foreach (var binding in bindings.Resolutions.Values)
        {
            var kind = binding.Kind switch
            {
                SliceDeclarationKind.Var => "var",
                SliceDeclarationKind.Let => "let",
                SliceDeclarationKind.Const => "const",
                _ => throw new System.Diagnostics.UnreachableException(),
            };

            table[binding.Slot] = (binding.Name, kind, binding.Slot);
        }

        return table;
    }

    /// <summary>Compiles <paramref name="source"/> as a script.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=2D62E5
    // Broiler-Human:        PENDING
    public static SliceCompilation Compile(string source) => Compile(source, SliceParseOptions.Script);

    /// <summary>Lowers a validated tree into artifact bytes.</summary>
    /// <remarks>
    /// <b>The completion value lives in a frame slot and never on the operand stack.</b> The
    /// alternative - keeping it on the stack across every statement - makes each statement's
    /// lowering responsible for a value it does not otherwise touch, and makes every jump join a
    /// place where two paths could disagree about a height they never meant to carry. With a slot,
    /// every statement begins and ends at height zero, so the verifier's join check has nothing to
    /// reconcile and a lowering bug shows up as a stack error at the statement that caused it.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=C7F469
    // Broiler-Falsified-If: the operand stack is not empty at any statement boundary
    // Broiler-Human:        PENDING
    private SliceCompilation Lower(
        SliceProgram program, SliceBindingTable bindings, SliceParseOptions options)
    {
        resolutions = bindings.Resolutions;

        // One slot beyond the bindings, for the completion value.
        var slots = (long)bindings.SlotCount + 1;

        if (slots > JavaScriptFormat.CeilingLocals)
        {
            Refuse(
                SliceSourceDiagnosticCode.TooManyLocals,
                $"the program needs {slots} local slots and the format admits " +
                $"{JavaScriptFormat.CeilingLocals}",
                program.Span);

            return new SliceCompilation(null, diagnostics, bindings.IsStrict);
        }

        for (var slot = 0; slot < slots; slot++)
        {
            _ = builder.DeclareLocal();
        }

        completionSlot = bindings.SlotCount;

        builder.Entry(MainEntry);

        // The completion value of a program with no statement is `undefined`, and the format
        // supplies no implicit one.
        Position(program.Span);
        builder.LoadUndefined();
        Push(1);
        builder.StoreLocal(completionSlot);
        Pop(1);

        var reachable = true;

        foreach (var statement in program.Body)
        {
            LowerStatement(statement, options);

            // THE PROGRAM'S TAIL IS SUPPRESSED WHERE NOTHING REACHES IT, and this is the last of
            // the three unreachable-code shapes. A loop nothing can leave - `for (;;) { }`,
            // `while (true) { }` with no `break` - runs forever, so the completion read and the
            // return after it are instructions no execution arrives at, and emitting them earned
            // the artifact a 1411:UnreachableCode refusal.
            //
            // IT IS SAFE TO LEAVE A PROGRAM WITH NO RETURN, AND ONLY IN THIS CASE. The verifier's
            // rule is that every REACHABLE PATH ends in a return; a loop nothing leaves has no
            // path that ends at all, and the code finishes on a backward jump rather than by
            // falling off the end. This was recorded twice as the shape that could not be fixed
            // because suppressing a tail would leave a function with no terminator - which is true
            // of every other way of reaching the end and not of this one.
            if (SliceControlFlow.Terminates(statement))
            {
                reachable = false;
                break;
            }
        }

        if (reachable)
        {
            builder.LoadLocal(completionSlot);
            Push(1);
            builder.Emit(JavaScriptOpcode.Return);
            Pop(1);
        }

        if (diagnostics.Count > 0)
        {
            return new SliceCompilation(null, diagnostics, bindings.IsStrict);
        }

        if (builder.ConstantEntries().Length > JavaScriptFormat.CeilingConstants)
        {
            Refuse(
                SliceSourceDiagnosticCode.TooManyConstants,
                "the program mentions more distinct constants than the format admits",
                program.Span);

            return new SliceCompilation(null, diagnostics, bindings.IsStrict);
        }

        if (maximumHeight > JavaScriptFormat.CeilingOperandStack)
        {
            Refuse(
                SliceSourceDiagnosticCode.OperandStackTooDeep,
                $"the program needs an operand stack of {maximumHeight} and the format admits " +
                $"{JavaScriptFormat.CeilingOperandStack}",
                program.Span);

            return new SliceCompilation(null, diagnostics, bindings.IsStrict);
        }

        var bytes = builder.ToArtifact(
            SliceLowering.SliceManifestId, (uint)System.Math.Max(maximumHeight, 1));

        return new SliceCompilation(bytes, diagnostics, bindings.IsStrict);
    }

    /// <summary>Lowers one statement, beginning and ending at operand-stack height zero.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=2D304B
    // Broiler-Falsified-If: any statement lowering leaves the operand stack at a different height than it entered with
    // Broiler-Human:        PENDING
    private void LowerStatement(SliceStatement statement, SliceParseOptions options)
    {
        switch (statement)
        {
            case SliceEmptyStatement:
                break;

            case SliceVariableStatement declaration:
                foreach (var declarator in declaration.Declarators)
                {
                    Position(declarator.Span);

                    if (declarator.Initialiser is null)
                    {
                        // A declaration with no initialiser still writes its slot, and the reason
                        // is no longer the one recorded here. It used to be that a slot the
                        // executor never wrote and a slot holding `undefined` must not be
                        // distinguishable; the executor settles that by writing `undefined` into
                        // every slot when the instance is built. What the write carries now is the
                        // DEAD ZONE: `let x;` initialises the binding at this point, and this
                        // store is what ends it - see `initialised`.
                        builder.LoadUndefined();
                        Push(1);
                    }
                    else
                    {
                        LowerExpression(declarator.Initialiser);
                    }

                    var slot = SlotOf(declarator, declarator.Name, declarator.Span);
                    builder.StoreLocal(slot);
                    Pop(1);

                    // From here the binding is initialised, so a reference after this point reads
                    // it. A `var` is never in the set and never needed to be: it holds `undefined`
                    // from the moment its scope is entered.
                    if (declaration.Kind != SliceDeclarationKind.Var)
                    {
                        initialised.Add(slot);
                    }
                }

                break;

            case SliceExpressionStatement expression:
                Position(expression.Span);
                LowerExpression(expression.Expression);
                builder.StoreLocal(completionSlot);
                Pop(1);
                break;

            case SliceBlockStatement block:
                foreach (var inner in block.Body)
                {
                    LowerStatement(inner, options);

                    // A STATEMENT CONTROL CANNOT PASS ENDS THE BLOCK'S CODE, and everything after
                    // it is dead. `for (;;) { break; var x = 1; }` emitted the declaration anyway
                    // and the verifier refused the artifact as 1411:UnreachableCode - the same
                    // refusal the loop continuations used to earn, reached a different way.
                    //
                    // SUPPRESSING A `var` DECLARATION IS SAFE, and it is worth saying why rather
                    // than leaving it to be re-derived. `var` is hoisted: the binding exists from
                    // the moment its scope is entered and holds `undefined` until an assignment
                    // runs. Every local slot starts as `undefined` here - the instance's
                    // constructor writes them, deliberately and with a comment saying so - so a
                    // hoisted `var` whose initialiser is unreachable reads exactly what the
                    // language says it should. The instruction removed is one no execution reaches.
                    //
                    // This is a BLOCK and not the program body. The program's own tail is a
                    // `Return`, and suppressing that would leave a function with no terminator,
                    // which is a different invalid artifact rather than a valid one.
                    if (SliceControlFlow.Terminates(inner))
                    {
                        break;
                    }
                }

                break;

            case SliceIfStatement branch:
                LowerIf(branch, options);
                break;

            case SliceWhileStatement loop:
                LowerWhile(loop, options);
                break;

            case SliceDoWhileStatement loop:
                LowerDoWhile(loop, options);
                break;

            case SliceForStatement loop:
                LowerFor(loop, options);
                break;

            case SliceBreakStatement:
                if (loops.Count == 0)
                {
                    Refuse(
                        SliceSourceDiagnosticCode.IllegalBreak,
                        "`break` reached the lowering with no enclosing loop, which the validation " +
                        "stage should have refused",
                        statement.Span);

                    break;
                }

                Position(statement.Span);
                builder.Branch(JavaScriptOpcode.Jump, loops[^1].Break);
                break;

            case SliceContinueStatement:
                if (loops.Count == 0)
                {
                    Refuse(
                        SliceSourceDiagnosticCode.IllegalContinue,
                        "`continue` reached the lowering with no enclosing loop, which the " +
                        "validation stage should have refused",
                        statement.Span);

                    break;
                }

                Position(statement.Span);
                builder.Branch(JavaScriptOpcode.Jump, loops[^1].Continue);
                break;

            default:
                Refuse(
                    SliceSourceDiagnosticCode.ConstructTheLoweringHasNoArmFor,
                    $"the statement kind {statement.GetType().Name} has no lowering",
                    statement.Span);

                break;
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=7A389E
    // Broiler-Falsified-If: the two arms of a branch reach the join at different operand-stack heights
    // Broiler-Human:        PENDING
    private void LowerIf(SliceIfStatement branch, SliceParseOptions options)
    {
        Position(branch.Span);
        LowerExpression(branch.Test);

        var otherwise = builder.DefineLabel();
        builder.Branch(JavaScriptOpcode.JumpIfFalse, otherwise);
        Pop(1);

        LowerStatement(branch.Consequent, options);

        if (branch.Alternate is null)
        {
            builder.MarkLabel(otherwise);
            return;
        }

        var done = builder.DefineLabel();
        builder.Branch(JavaScriptOpcode.Jump, done);
        builder.MarkLabel(otherwise);
        LowerStatement(branch.Alternate, options);
        builder.MarkLabel(done);
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=82D7DF
    // Broiler-Falsified-If: the body is reachable with the test false, or a `break` does not leave the loop
    // Broiler-Human:        PENDING
    private void LowerWhile(SliceWhileStatement loop, SliceParseOptions options)
    {
        var top = builder.DefineLabel();
        var exit = builder.DefineLabel();

        builder.MarkLabel(top);

        // A TEST THAT CAN NEVER BE FALSE IS NOT A BRANCH. `while (true)` leaves only through a
        // `break`, so emitting the test and a `JumpIfFalse` past the loop produces a branch no
        // execution takes to a label nothing else reaches - and once the program's tail is
        // suppressed, that label sits past the end of the code and the verifier refuses the jump
        // target. `IsAlwaysTrue` admits only literals, so nothing observable is skipped with it.
        if (!SliceControlFlow.IsAlwaysTrue(loop.Test))
        {
            Position(loop.Span);
            LowerExpression(loop.Test);
            builder.Branch(JavaScriptOpcode.JumpIfFalse, exit);
            Pop(1);
        }

        loops.Add((exit, top));
        LowerStatement(loop.Body, options);
        loops.RemoveAt(loops.Count - 1);

        // THE BACK-EDGE IS REACHED BY FALLING OFF THE END OF THE BODY, AND A BODY THAT ALWAYS
        // BREAKS DOES NOT. Emitting it anyway is what made `while (true) { break; }` - ordinary
        // JavaScript - an artifact this profile's own verifier refused as 1411:UnreachableCode.
        // A `continue` here jumps to `top` directly rather than to this instruction, so it does
        // not keep the back-edge alive and is not consulted.
        if (!SliceControlFlow.Terminates(loop.Body))
        {
            builder.Branch(JavaScriptOpcode.Jump, top);
        }

        builder.MarkLabel(exit);
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=60245D
    // Broiler-Falsified-If: the body runs zero times, or a `continue` reaches the loop top rather than the test
    // Broiler-Human:        PENDING
    private void LowerDoWhile(SliceDoWhileStatement loop, SliceParseOptions options)
    {
        var top = builder.DefineLabel();
        var test = builder.DefineLabel();
        var exit = builder.DefineLabel();

        builder.MarkLabel(top);

        loops.Add((exit, test));
        LowerStatement(loop.Body, options);
        loops.RemoveAt(loops.Count - 1);

        // `continue` in a do-while goes to the test and not to the top, which is the one place a
        // loop's two labels are different offsets rather than the same one.
        builder.MarkLabel(test);

        // AND BECAUSE THE TEST IS WHERE A `continue` LANDS, IT IS REACHED TWO WAYS: by falling off
        // the end of the body, or by a `continue` that targets this loop. A body that does neither
        // leaves the test expression and its branch unreachable. Where this suppresses them, every
        // path out of the body is a `break` targeting this loop, so `exit` below is still reached.
        if (!SliceControlFlow.Terminates(loop.Body) || SliceControlFlow.ContinuesThisLoop(loop.Body))
        {
            // The same rule at the bottom of the loop rather than the top: a test that can never
            // be false is an unconditional jump back, not a conditional one with a fall-through
            // nothing reaches.
            if (SliceControlFlow.IsAlwaysTrue(loop.Test))
            {
                builder.Branch(JavaScriptOpcode.Jump, top);
            }
            else
            {
                Position(loop.Test.Span);
                LowerExpression(loop.Test);
                builder.Branch(JavaScriptOpcode.JumpIfTrue, top);
                Pop(1);
            }
        }

        builder.MarkLabel(exit);
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=3F4366
    // Broiler-Falsified-If: a `continue` skips the update expression, which turns a counting loop into an endless one
    // Broiler-Human:        PENDING
    private void LowerFor(SliceForStatement loop, SliceParseOptions options)
    {
        if (loop.Initialiser is not null)
        {
            LowerStatement(loop.Initialiser, options);
        }

        var top = builder.DefineLabel();
        var next = builder.DefineLabel();
        var exit = builder.DefineLabel();

        builder.MarkLabel(top);

        // `for (; true; )` is `for (;;)` written differently, and the same argument applies: no
        // test that can never be false becomes a branch.
        if (loop.Test is not null && !SliceControlFlow.IsAlwaysTrue(loop.Test))
        {
            Position(loop.Test.Span);
            LowerExpression(loop.Test);
            builder.Branch(JavaScriptOpcode.JumpIfFalse, exit);
            Pop(1);
        }

        loops.Add((exit, next));
        LowerStatement(loop.Body, options);
        loops.RemoveAt(loops.Count - 1);

        // The label is marked whether or not anything reaches it: marking emits no bytes, so an
        // unreferenced label costs an offset nobody reads rather than an instruction.
        builder.MarkLabel(next);

        // THE UPDATE AND THE BACK-EDGE ARE REACHED BY FALLING OFF THE END OF THE BODY OR BY A
        // `continue`, and a body that always breaks does neither. This is the shape thirteen files
        // of a real conformance suite hit - every one of them `for (...) { break; }` - and the one
        // the compiler's own remark had not named *(corrected: JSC-58)*.
        //
        // Suppressing the update is not a semantic choice either: a body that always breaks on its
        // first iteration is a loop whose update never runs, so the instructions removed here are
        // instructions no execution would have reached.
        if (!SliceControlFlow.Terminates(loop.Body) || SliceControlFlow.ContinuesThisLoop(loop.Body))
        {
            if (loop.Update is not null)
            {
                Position(loop.Update.Span);
                LowerExpression(loop.Update);
                builder.Emit(JavaScriptOpcode.Pop);
                Pop(1);
            }

            builder.Branch(JavaScriptOpcode.Jump, top);
        }

        builder.MarkLabel(exit);
    }

    /// <summary>Lowers an expression, leaving exactly one value on the stack.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=C1D2C2
    // Broiler-Falsified-If: any expression lowering leaves other than exactly one value on the stack
    // Broiler-Human:        PENDING
    private void LowerExpression(SliceExpression expression)
    {
        switch (expression)
        {
            case SliceNumericLiteral literal:
                builder.LoadNumber(literal.Value);
                Push(1);
                break;

            case SliceBooleanLiteral literal:
                builder.LoadBoolean(literal.Value);
                Push(1);
                break;

            case SliceIdentifierReference reference:
                LowerIdentifierReference(reference);
                break;

            case SliceUnaryExpression unary:
                LowerExpression(unary.Operand);
                builder.Emit(unary.Operator switch
                {
                    SliceTokenKind.Minus => JavaScriptOpcode.Negate,
                    SliceTokenKind.Bang => JavaScriptOpcode.Not,

                    // Unary plus is `ToNumber` and is not a no-op: `+true` is 1. Lowering it away
                    // would be correct only for a manifest whose every value is already a number,
                    // and this one carries Boolean as a distinct kind precisely so it is not.
                    _ => JavaScriptOpcode.ToNumber,
                });

                break;

            case SliceBinaryExpression binary:
                LowerBinary(binary);
                break;

            case SliceLogicalExpression logical:
                LowerLogical(logical);
                break;

            case SliceConditionalExpression conditional:
                LowerConditional(conditional);
                break;

            case SliceAssignmentExpression assignment:
                LowerAssignment(assignment);
                break;

            default:
                Refuse(
                    SliceSourceDiagnosticCode.ConstructTheLoweringHasNoArmFor,
                    $"the expression kind {expression.GetType().Name} has no lowering",
                    expression.Span);

                builder.LoadUndefined();
                Push(1);
                break;
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=D9C53B
    // Broiler-Falsified-If: operands are evaluated out of order, or an unhandled binary operator is emitted
    // Broiler-Human:        PENDING
    private void LowerBinary(SliceBinaryExpression binary)
    {
        var chain = new System.Collections.Generic.List<SliceBinaryExpression>();
        SliceExpression current = binary;
        while (current is SliceBinaryExpression b)
        {
            chain.Add(b);
            current = b.Left;
        }

        LowerExpression(current);
        for (var i = chain.Count - 1; i >= 0; i--)
        {
            var node = chain[i];
            LowerExpression(node.Right);
            builder.Emit(OpcodeFor(node.Operator, node.Span));
            Pop(1);
        }
    }

    /// <summary>
    /// Lowers <c>&amp;&amp;</c> or <c>||</c>, evaluating the right operand only when it is reached.
    /// </summary>
    /// <remarks>
    /// The value of <c>a || b</c> is <c>a</c> when <c>a</c> is truthy, and not <c>true</c>, so the
    /// left value is duplicated for the test and kept when the branch is taken. An implementation
    /// that emitted a comparison here would answer <c>0 || 5</c> with <c>true</c>.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=FEA3D4
    // Broiler-Falsified-If: the value of either operator is coerced to Boolean, or the right operand is evaluated when the left short-circuits
    // Broiler-Human:        PENDING
    private void LowerLogical(SliceLogicalExpression logical)
    {
        var chain = new System.Collections.Generic.List<SliceLogicalExpression>();
        SliceExpression current = logical;
        while (current is SliceLogicalExpression l)
        {
            chain.Add(l);
            current = l.Left;
        }

        LowerExpression(current);
        for (var i = chain.Count - 1; i >= 0; i--)
        {
            var node = chain[i];
            var done = builder.DefineLabel();

            builder.Emit(JavaScriptOpcode.Duplicate);
            Push(1);

            builder.Branch(
                node.Operator == SliceTokenKind.AmpersandAmpersand
                    ? JavaScriptOpcode.JumpIfFalse
                    : JavaScriptOpcode.JumpIfTrue,
                done);

            Pop(1);

            // The kept copy is discarded on the path that evaluates the right operand, so both paths
            // reach the label with exactly one value.
            builder.Emit(JavaScriptOpcode.Pop);
            Pop(1);
            LowerExpression(node.Right);
            builder.MarkLabel(done);
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=6BD8B0
    // Broiler-Falsified-If: both arms are evaluated, or the two arms leave different heights at the join
    // Broiler-Human:        PENDING
    private void LowerConditional(SliceConditionalExpression conditional)
    {
        var otherwise = builder.DefineLabel();
        var done = builder.DefineLabel();

        LowerExpression(conditional.Test);
        builder.Branch(JavaScriptOpcode.JumpIfFalse, otherwise);
        Pop(1);

        var atBranch = height;
        LowerExpression(conditional.WhenTrue);
        builder.Branch(JavaScriptOpcode.Jump, done);

        // The second arm is walked at the height the first one started from, because the two are
        // alternatives and not a sequence.
        height = atBranch;
        builder.MarkLabel(otherwise);
        LowerExpression(conditional.WhenFalse);
        builder.MarkLabel(done);
    }

    /// <summary>
    /// Lowers an assignment, whose value is the assigned value.
    /// </summary>
    /// <remarks>
    /// <c>x = 1</c> is an expression worth 1, so the value is duplicated before the store rather
    /// than re-read from the slot afterwards. Re-reading would be one instruction longer and would
    /// also be wrong the day a binding has an observable write barrier.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=302785
    // Broiler-Falsified-If: an assignment expression's value is not the value assigned
    // Broiler-Human:        PENDING
    private void LowerAssignment(SliceAssignmentExpression assignment)
    {
        LowerExpression(assignment.Value);
        builder.Emit(JavaScriptOpcode.Duplicate);
        Push(1);

        if (assignment.Target is not SliceIdentifierReference reference)
        {
            Refuse(
                SliceSourceDiagnosticCode.InvalidAssignmentTarget,
                "an assignment target that is not an identifier reached the lowering, which the " +
                "validation stage should have refused",
                assignment.Span);

            builder.Emit(JavaScriptOpcode.Pop);
            Pop(1);
            return;
        }

        // THE WRITE HALF OF THE DEAD ZONE. Assigning to a lexical binding before its initialiser
        // has run is a `ReferenceError` too, and the language throws it where `PutValue` happens -
        // AFTER the right-hand side has been evaluated. The guard therefore goes here and not at
        // the top of this method: `x = (y = 1)` with `x` in the dead zone still assigns `y`, which
        // is what an implementation that threw early would get wrong.
        if (InDeadZone(reference))
        {
            Position(reference.Span);
            builder.Emit(JavaScriptOpcode.ThrowUninitializedBinding);
        }

        builder.StoreLocal(SlotOf(reference, reference.Name, reference.Span));
        Pop(1);
    }

    /// <summary>The opcode for a binary operator, refusing the two the manifest excludes.</summary>
    /// <remarks>
    /// <c>==</c> and <c>!=</c> are refused rather than lowered onto the strict comparisons. Loose
    /// equality is a different operation - <c>0 == false</c> is true and <c>0 === false</c> is
    /// not - and lowering one onto the other would make this profile answer a conformance case
    /// wrongly rather than decline it.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=40B5FC
    // Broiler-Falsified-If: a loose equality is lowered onto a strict one
    // Broiler-Human:        PENDING
    private JavaScriptOpcode OpcodeFor(SliceTokenKind op, SliceSourceSpan span)
    {
        switch (op)
        {
            case SliceTokenKind.Plus: return JavaScriptOpcode.Add;
            case SliceTokenKind.Minus: return JavaScriptOpcode.Subtract;
            case SliceTokenKind.Star: return JavaScriptOpcode.Multiply;
            case SliceTokenKind.Slash: return JavaScriptOpcode.Divide;
            case SliceTokenKind.Percent: return JavaScriptOpcode.Rem;
            case SliceTokenKind.LessThan: return JavaScriptOpcode.LessThan;
            case SliceTokenKind.LessThanEquals: return JavaScriptOpcode.LessThanOrEqual;
            case SliceTokenKind.GreaterThan: return JavaScriptOpcode.GreaterThan;
            case SliceTokenKind.GreaterThanEquals: return JavaScriptOpcode.GreaterThanOrEqual;
            case SliceTokenKind.EqualsEqualsEquals: return JavaScriptOpcode.StrictEquals;
            case SliceTokenKind.BangEqualsEquals: return JavaScriptOpcode.StrictNotEquals;
            case SliceTokenKind.Bar: return JavaScriptOpcode.BitwiseOr;
            case SliceTokenKind.Ampersand: return JavaScriptOpcode.BitwiseAnd;
            case SliceTokenKind.Caret: return JavaScriptOpcode.BitwiseXor;
            case SliceTokenKind.LessThanLessThan: return JavaScriptOpcode.ShiftLeft;
            case SliceTokenKind.GreaterThanGreaterThan: return JavaScriptOpcode.ShiftRight;
            case SliceTokenKind.GreaterThanGreaterThanGreaterThan:
                return JavaScriptOpcode.ShiftRightUnsigned;

            default:
                Refuse(
                    SliceSourceDiagnosticCode.ConstructOutsideManifest,
                    op is SliceTokenKind.EqualsEquals or SliceTokenKind.BangEquals
                        ? "loose equality is not admitted by the declared feature manifest, and is " +
                          "not the strict comparison with a different spelling"
                        : "this operator is not admitted by the declared feature manifest",
                    span);

                return JavaScriptOpcode.StrictEquals;
        }
    }

    /// <summary>
    /// Lowers a name: a read of its slot, or the fault the language answers a read in the dead
    /// zone with.
    /// </summary>
    /// <remarks>
    /// <b>The two emit the same operand-stack height</b>, which is what lets the choice be made
    /// here rather than being a property the verifier has to reason about. The fault instruction
    /// declares the push a `LoadLocal` would have made and never reaches it, so every join and
    /// every bound in the surrounding program is the one it would have had.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=07B781
    // Broiler-Falsified-If: a reference whose binding is already initialised lowers to the fault, or one in the dead zone lowers to a read
    // Broiler-Human:        PENDING
    private void LowerIdentifierReference(SliceIdentifierReference reference)
    {
        // A POSITION ROW HERE AND ON NO OTHER READ. The guard is the only instruction a reference
        // can lower to that a program can observe failing, so it is the only one whose line a
        // reader will ever need; rows for the reads that succeed would be rows nothing consults,
        // and would move the bytes of every program that reads a variable.
        if (InDeadZone(reference))
        {
            Position(reference.Span);
            builder.Emit(JavaScriptOpcode.ThrowUninitializedBinding);
        }

        builder.LoadLocal(SlotOf(reference, reference.Name, reference.Span));
        Push(1);
    }

    /// <summary>
    /// Whether a reference names a lexical binding whose initialiser has not been lowered yet.
    /// </summary>
    /// <remarks>
    /// <b>Asked at a read and at a write, because the language throws at both.</b>
    /// <c>x; let x;</c> and <c>x = 1; let x;</c> are each a <c>ReferenceError</c>, and they are one
    /// question about the binding rather than two about the operation.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=5A4FA1
    // Broiler-Falsified-If: a `var` is reported in the dead zone, or a lexical binding is not reported before its initialiser is lowered
    // Broiler-Human:        PENDING
    private bool InDeadZone(SliceIdentifierReference reference) =>
        resolutions.TryGetValue(reference, out var binding) &&
        binding.Kind != SliceDeclarationKind.Var &&
        !initialised.Contains(binding.Slot);

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=EA3668
    // Broiler-Human:        PENDING
    private int SlotOf(SliceNode node, string name, SliceSourceSpan span)
    {
        if (resolutions.TryGetValue(node, out var binding))
        {
            return binding.Slot;
        }

        // Unreachable while the validator refuses every unresolvable name, which is what makes it
        // worth stating: this is the assertion that the two stages agree, not a fallback.
        Refuse(
            SliceSourceDiagnosticCode.UnresolvableIdentifier,
            $"`{name}` reached the lowering with no resolution, which the validation stage should " +
            "have refused",
            span);

        return completionSlot;
    }

    /// <summary>Records a canonical position row for the next instruction, where one is admissible.</summary>
    /// <remarks>
    /// <para>
    /// <b>The table finally means something.</b> JS-1's builder wrote whatever line and column a
    /// caller stated, because nothing was lowered from source; these rows carry the source position
    /// the instruction came from, so a diagnostic naming a code offset can name a line.
    /// </para>
    /// <para>
    /// Two of the format's rules are enforced here rather than discovered at verification: offsets
    /// are strictly ascending, so a second row at one offset is dropped rather than written, and a
    /// coordinate of zero is the encoding's "not known" and may not be minted, so a span without
    /// one records nothing. Emitting either and letting the verifier refuse would make the
    /// lowering's own output an artifact it cannot itself run.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=804A28
    // Broiler-Falsified-If: this writes a row at an offset not greater than the previous row's, or a row with a zero coordinate
    // Broiler-Human:        PENDING
    private void Position(SliceSourceSpan span)
    {
        if (span.Line <= 0 || span.Column <= 0 || builder.Offset <= lastPositionOffset)
        {
            return;
        }

        lastPositionOffset = builder.Offset;
        builder.Position((uint)span.Line, (uint)span.Column);
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=C21C9D
    // Broiler-Human:        PENDING
    private void Push(int count)
    {
        height += count;

        if (height > maximumHeight)
        {
            maximumHeight = height;
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=B26D78
    // Broiler-Human:        PENDING
    private void Pop(int count) => height -= count;

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=FA3241
    // Broiler-Human:        PENDING
    private void Refuse(SliceSourceDiagnosticCode code, string message, SliceSourceSpan span) =>
        diagnostics.Add(new SliceSourceDiagnostic(code, message, span.Line, span.Column));
}
