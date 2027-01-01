// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   11
// Annotated:        11/11
// Exempt:           8
// Human-reviewed:   0/11
// IP risk:          None
// Security risk:    High
// Criteria:         4/3
// Resource impact:  0/10 max
// Unverified:       11
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.JavaScript.Compiler;

/// <summary>The grammar goal a parse is run against.</summary>
/// <remarks>
/// The two goals are not a flag on one grammar: a module is strict whatever its prologue says,
/// and <c>await</c> is a keyword at a module's top level and an identifier at a script's. Both
/// facts are read off this value and off nothing ambient.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=1F9F9B
// Broiler-Human:        PENDING
public enum SliceGoal
{
    /// <summary>The <c>Script</c> goal symbol. Strictness comes from the directive prologue.</summary>
    Script = 0,

    /// <summary>The <c>Module</c> goal symbol. Strict whatever the prologue says.</summary>
    Module = 1,
}

/// <summary>
/// Everything a parse needs to know that is not the source text, passed in by value.
/// </summary>
/// <remarks>
/// <para>
/// <b>This exists because the seed reads its two most consequential grammar switches out of
/// ambient async-local state in a different assembly</b>, which roadmap section 9 rejects for
/// three separate reasons: it is a hidden dependency across a boundary this fork removes, it makes
/// two concurrent parses with different goals mutually corrupting, and ambient per-thread state
/// in a profile is the shape the core's lifecycle rules exist to keep out. The replacement is this
/// value, and the gate is a test in which two parses with different goals run concurrently in one
/// process, each producing the goal-appropriate result, and which fails when the options are
/// replaced by a shared static.
/// </para>
/// <para>
/// <b>It is a readonly record struct and every field is set at construction.</b> There is no
/// mutable global, no <c>[ThreadStatic]</c> and no <c>AsyncLocal</c> anywhere in this assembly,
/// which is a property a scan can assert rather than a convention read out of the prose.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=8A7C8A
// Broiler-Falsified-If: any grammar or strictness decision in this assembly reads a value that did not arrive through this type
// Broiler-Human:        PENDING
public readonly record struct SliceParseOptions
{
    /// <summary>The default depth bound. See <see cref="MaximumNestingDepth"/> for why there is one.</summary>
    /// <remarks>
    /// Chosen so that the deepest program the retained nesting cases build is refused well inside
    /// the smallest stack this component publishes on, and not by measurement: a bound derived
    /// from a measured stack would be a number that moves with the runtime, and the whole point
    /// of the bound is that the refusal is the same answer everywhere.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=D4074B
    // Broiler-Human:        PENDING
    public const int DefaultMaximumNestingDepth = 64;

    /// <summary>
    /// The largest bound this parser can honour, which is a measurement rather than a preference.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>A bound above what the stack survives is not a bound.</b> One level of source nesting
    /// costs several stack frames - an assignment, a conditional, two binary levels, a unary, a
    /// postfix, a call chain and a primary - so a counter that admits N levels admits roughly
    /// three times N frames' worth of grammar, and a caller who asked for a bound of four thousand
    /// got a stack overflow with extra steps. That is exactly the process termination roadmap
    /// section 9 makes a blocking failure, arrived at through the mechanism meant to prevent it.
    /// </para>
    /// <para>
    /// <b>Measured rather than guessed.</b> Right-nested addition at 512 levels of source parses;
    /// at 768 the process dies. This ceiling is 512 counter units, which is about 170 levels of
    /// source - a third of the measured failure point, and far more than real JavaScript nests.
    /// A caller asking for more is refused at construction rather than at the overflow.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=2C4111
    // Broiler-Falsified-If: a source parsed at this bound terminates the process
    // Broiler-Human:        PENDING
    public const int MaximumSupportedNestingDepth = 512;

    /// <summary>
    /// The deepest tree this compiler will hand to a walk, which is a different resource from the
    /// bound above and needed a bound of its own.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The bound above is what the PARSER'S recursion costs; this is what the TREE costs the
    /// things that walk it.</b> They are not the same quantity and no single number could be both.
    /// A parenthesis costs parser stack and builds no node; a left-associative chain is built in a
    /// LOOP, so it costs the parser one activation and builds a spine as long as the source.
    /// `1+1+1+...` therefore passed a nesting bound of 64 with thousands of terms, and then the
    /// lowering descended it once per term.
    /// </para>
    /// <para>
    /// <b>It is not the host's to set, and that is the substantive half of the decision.</b> The
    /// nesting bound is a policy a host states through parse options. This one is a property of the
    /// stack this component declares for compilation - a host raising it would be raising a limit
    /// on a resource it does not own and cannot see - so it is a constant here rather than a field
    /// of the options, and no command line reaches it.
    /// </para>
    /// <para>
    /// <b>Derived against the declared stack, with the margin stated.</b> On the stack a Windows
    /// process gives its main thread, a left spine of about five thousand nodes ended the process
    /// and two thousand survived; compilation runs on a stack this component declares, which is
    /// sixteen times that, so the same walk survives on the order of sixty thousand. Ten thousand
    /// is the bound, a margin of about six, and it admits every program a person writes and every
    /// one a minifier emits - generated source is the shape this exists for.
    /// </para>
    /// <para>
    /// <b>Why a bound at all, when the stack was raised.</b> Raising a stack moves a cliff; it does
    /// not remove one, and the failure at the cliff is the one failure the CLR cannot turn into an
    /// exception. The bound is what makes the answer a refusal at every size, and the declared
    /// stack is what makes the bound large enough to cost no real program. Neither half is
    /// sufficient alone, which is why JSD-0022 takes both.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=6DB2AB
    // Broiler-Falsified-If: a source whose tree is deeper than this bound is compiled rather than refused
    // Broiler-Human:        PENDING
    public const int MaximumTreeDepth = 10_000;

    /// <summary>Creates the options for <paramref name="goal"/> with every other switch defaulted.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=C3E535
    // Broiler-Human:        PENDING
    public SliceParseOptions(SliceGoal goal)
        : this(goal, allowTopLevelAwait: goal == SliceGoal.Module, DefaultMaximumNestingDepth)
    {
    }

    private readonly int maximumNestingDepth;

    /// <summary>Creates the options with every switch stated.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=D60BE1
    // Broiler-Human:        PENDING
    public SliceParseOptions(SliceGoal goal, bool allowTopLevelAwait, int maximumNestingDepth)
    {
        Goal = goal;
        AllowTopLevelAwait = allowTopLevelAwait;
        MaximumNestingDepth = maximumNestingDepth;
    }

    /// <summary>The grammar goal symbol.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=CF303C
    // Broiler-Human:        PENDING
    public SliceGoal Goal { get; }

    /// <summary>Whether <c>await</c> is a keyword at the top level.</summary>
    /// <remarks>
    /// <para>
    /// The slice manifest admits no <c>await</c> in any position, so under the slice front end this
    /// switch only ever changes which refusal a program gets - a construct outside the manifest, or
    /// an identifier named <c>await</c>. It is carried anyway, because it is the second of the two
    /// switches the seed made ambient and leaving it out would leave the gate above testing one of
    /// them.
    /// </para>
    /// <para>
    /// <i>(Amended 2026-09-22, JSeal I11-upstream, decision JSD-0024 section 20.)</i> <b>The wide
    /// compiler (<c>JsCompiler</c>) honours it for a module.</b> A module compiled with it
    /// <see langword="false"/> has an ordinary module top level: <c>await</c> is reserved there and
    /// is not an operator, so a top-level <c>await</c>, a top-level <c>for await</c> and a top-level
    /// <c>await using</c> are refused with the diagnostic the same construct gets inside a module's
    /// non-async function (<c>ReservedWordAsBinding</c> for <c>await</c> and <c>await using</c>,
    /// <c>UnexpectedToken</c> for <c>for await</c>), and the module carries no <c>[[HasTLA]]</c>.
    /// Async functions inside it are unaffected. <see cref="SliceParseOptions(SliceGoal)"/> and
    /// <see cref="Module"/> set it for the module goal, so only an embedder that states
    /// <see langword="false"/> meets the refusal; a script is unaffected either way, because
    /// <c>await</c> is never an operator at a script's top level.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=DB0BD1
    // Broiler-Human:        PENDING
    public bool AllowTopLevelAwait { get; }

    /// <summary>How deep the parser, the validator and the lowering may each recurse.</summary>
    /// <remarks>
    /// <para>
    /// <b>This is roadmap section 9's nesting answer, and the answer is an explicit bound rather
    /// than a worklist rewrite.</b> <c>CallDepth</c> bounds guest frames and reaches none of the
    /// three compile-time recursions; the seed mitigates the same problem with stack segmentation
    /// and an oversized thread, neither of which this component has. A bound is chosen over a
    /// worklist because the three recursions are over three different shapes, a worklist rewrite
    /// is three rewrites, and a nesting case must be <b>refused</b> rather than survived - a
    /// worklist that survives arbitrarily deep input answers a case the roadmap wants refused.
    /// </para>
    /// <para>
    /// The cost is stated rather than hidden: a program nested deeper than this is refused by
    /// this profile and accepted by every other JavaScript implementation, so the bound is a
    /// conformance exclusion and JS-3a's harness has to score it as one.
    /// </para>
    /// <para>
    /// <b>An embedder states it for whatever it compiles, the guest's own source included.</b> A
    /// provider is handed the options of an <c>eval</c> and of a dynamic function, which hold more than
    /// any constructor takes, and answers with <c>options with { MaximumNestingDepth = … }</c>. Until
    /// 2027-01-01 that could not be written, and those two kept the default whatever the embedder had
    /// stated for a script (JSC-362).
    /// </para>
    /// </remarks>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// The bound is below one or above <see cref="MaximumSupportedNestingDepth"/>.
    /// </exception>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=587E68
    // Broiler-Falsified-If: a source nested deeper than this bound terminates the process instead of being refused, or a bound outside its range is taken
    // Broiler-Human:        PENDING
    public int MaximumNestingDepth
    {
        get => maximumNestingDepth;
        init
        {
            if (value < 1)
            {
                throw new System.ArgumentOutOfRangeException(
                    nameof(MaximumNestingDepth),
                    value,
                    "a parse with no depth allowance can accept no program at all");
            }

            if (value > MaximumSupportedNestingDepth)
            {
                throw new System.ArgumentOutOfRangeException(
                    nameof(MaximumNestingDepth),
                    value,
                    "a bound above what the stack survives is not a bound; see " +
                    nameof(MaximumSupportedNestingDepth));
            }

            maximumNestingDepth = value;
        }
    }

    /// <summary>Whether the goal itself forces strict code, before any directive is read.</summary>
    /// <remarks>
    /// The parser does not read this. It is the validator's, which is where the strict-mode
    /// ruling lives; see <c>SliceStaticSemantics</c> for the decision and its reason.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=A5404E
    // Broiler-Human:        PENDING
    public bool GoalIsStrict => Goal == SliceGoal.Module;

    /// <summary>The options a script parse uses when a caller states nothing.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=3C749D
    // Broiler-Human:        PENDING
    public static SliceParseOptions Script => new(SliceGoal.Script);

    /// <summary>The options a module parse uses when a caller states nothing.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=E7520C
    // Broiler-Human:        PENDING
    public static SliceParseOptions Module => new(SliceGoal.Module);

    /// <summary>
    /// Whether the source is DIRECT <c>eval</c> code, compiled for one call site under
    /// <see cref="EvalFlags"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>It is the script grammar and a different lowering, which is why it is a switch on the
    /// script goal rather than a third goal.</b> Eval code is parsed as a Script is - no
    /// <c>import</c>, <c>await</c> an identifier - but its free names are resolved through the
    /// caller at run time rather than to globals, its lexical declarations are slots of its own
    /// record, and its entry unit is flagged as eval code (JSD-0026 section 5). Every place that asks
    /// which goal a parse has keeps the answer it had.
    /// </para>
    /// <para>
    /// <b>The flags come from the request and from nothing ambient</b>, as every other switch of this
    /// type does: a provider reads them off the payload the executor wrote and passes them here.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=24410A
    // Broiler-Human:        PENDING
    public bool IsEval { get; private init; }

    /// <summary>What the calling site permits the evaluated source, when <see cref="IsEval"/> holds.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=944AFF
    // Broiler-Human:        PENDING
    public Format.JsFormat.EvalRequestFlags EvalFlags { get; private init; }

    /// <summary>The options a direct evaluation's source is compiled under.</summary>
    /// <param name="flags">What the calling site permits, exactly as its eval request carried it.</param>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=23F467
    // Broiler-Human:        PENDING
    public static SliceParseOptions Eval(Format.JsFormat.EvalRequestFlags flags) =>
        new(SliceGoal.Script) { IsEval = true, EvalFlags = flags };
}
