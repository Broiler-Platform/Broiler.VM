// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   6
// Annotated:        6/6
// Exempt:           47
// Human-reviewed:   0/6
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       6
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.JavaScript.Compiler;

/// <summary>
/// The front end's own stable diagnostic codes: the <b>embedder-seam</b> half of the published
/// registry.
/// </summary>
/// <remarks>
/// <para>
/// <b>These codes never cross a core result envelope, and that is the whole reason they are a
/// separate vocabulary.</b> Source carrying an early error never becomes an artifact, so its
/// rejection occupies no core profile diagnostic-code field, carries no byte offset within an
/// artifact, and reaches no <c>VmReason</c>. The published registry's <c>half</c> column has
/// carried <c>embedder-seam</c> as a declared-and-empty value since JS-3a, with the note that the
/// front end which would mint one is JS-3b's. This is that front end and these are those codes.
/// </para>
/// <para>
/// The numbers start at 2000 so that no code here can be confused with a
/// <c>JavaScriptDiagnosticCode</c> by a reader holding one number and no context, and they are
/// grouped by the stage that refuses in the same way. The two vocabularies are declared in two
/// assemblies that do not reference each other, so the disjointness is a convention the registry
/// holds rather than a fact the compiler checks - which is exactly why the registry publishes
/// both halves in one file and a rule reads it.
/// </para>
/// <para>
/// <b>A code is never reused for a different meaning.</b> A rejection whose meaning changes takes
/// a new number and the old one is retired, because a retained case that recorded a code has
/// dated it.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=770F6F
// Broiler-Human:        PENDING
public enum SliceSourceDiagnosticCode
{
    // ---- 2000: tokenizing ------------------------------------------------------------------

    /// <summary>A character that begins no token this grammar defines.</summary>
    UnexpectedCharacter = 2001,

    /// <summary>A block comment that reaches the end of the source without closing.</summary>
    UnterminatedComment = 2002,

    /// <summary>A numeric literal whose text is not a numeric literal.</summary>
    MalformedNumericLiteral = 2003,

    /// <summary>A string literal that reaches the end of the line or the source without closing.</summary>
    UnterminatedStringLiteral = 2004,

    /// <summary>An escape sequence a string literal does not define.</summary>
    UnknownEscapeSequence = 2005,

    /// <summary>A regular-expression literal that reaches the end of the line without closing.</summary>
    UnterminatedRegularExpression = 2006,

    /// <summary>A template literal that reaches the end of the source without closing.</summary>
    UnterminatedTemplateLiteral = 2007,

    // ---- 2100: parsing ---------------------------------------------------------------------

    /// <summary>A token that continues no production the parser was in.</summary>
    UnexpectedToken = 2101,

    /// <summary>A token the grammar required at this position is missing.</summary>
    ExpectedToken = 2102,

    /// <summary>The source nests deeper than the parse options allow.</summary>
    /// <remarks>
    /// This is a refusal and never a process termination, which is the clause roadmap section 9
    /// makes blocking. See <see cref="SliceParseOptions.MaximumNestingDepth"/>.
    /// </remarks>
    NestingTooDeep = 2103,

    /// <summary>A construct the declared feature manifest does not admit.</summary>
    /// <remarks>
    /// <b>Refused here rather than at first execution</b>, which is the exit-gate clause that
    /// distinguishes a profile with a manifest from a profile with a subset it happens to
    /// implement. The message names the construct.
    /// </remarks>
    ConstructOutsideManifest = 2104,

    // REGISTRY REVISION 19 (JSD-0083 decision D12, at SJL-13.3's step 1) gives a new number to each
    // meaning a code reached that its published meaning does not state, which the front end's
    // mapping recorded as a split row. Every member below whose number is 19's states the meaning it
    // took, and its registry row names the code it left. A code that was left keeps its published
    // meaning and every other use it had.

    /// <summary><c>new.target</c> where no function encloses it.</summary>
    /// <remarks>Left <see cref="UnexpectedToken"/> at registry revision 19.</remarks>
    NewTargetOutsideFunction = 2105,

    /// <summary>A BigInt literal wider than the format's BigInt constant admits.</summary>
    /// <remarks>
    /// A format ceiling and not a construct the manifest declines. Left
    /// <see cref="ConstructOutsideManifest"/> at registry revision 19, and graded as it was.
    /// </remarks>
    BigIntWiderThanTheFormat = 2106,

    // ---- 2200: static semantics ------------------------------------------------------------

    /// <summary>One scope declares a lexical name twice.</summary>
    /// <remarks>
    /// <b>A CLASS BODY is a scope of this kind and its element names are declarations in it</b>,
    /// which is the second thing this code answers for and the one a reader would not guess. A
    /// private name is a lexical binding of the class's own scope in this front end - that is how
    /// a method captures one - so two <c>#x</c> in one body are two declarations of one name; and
    /// <c>constructor</c> and <c>prototype</c> are declared by the class DEFINITION rather than by
    /// its body, so a body element of either name is the second declaration of a name the
    /// definition has already made. All four are the same fact and take the same code.
    /// A LABEL already in force, declared again by a statement inside it, is the same fact about
    /// the other namespace a statement declares names in, and takes it too (since 2026-09-30).
    /// </remarks>
    DuplicateLexicalDeclaration = 2201,

    /// <summary>
    /// <c>VarDeclaredNames</c> and <c>LexicallyDeclaredNames</c> intersect at one scope.
    /// </summary>
    VarAndLexicalCollision = 2202,

    /// <summary>A <c>const</c> declarator with no initialiser.</summary>
    ConstWithoutInitialiser = 2203,

    /// <summary>An assignment whose target is an immutable binding.</summary>
    AssignmentToConstant = 2204,

    /// <summary>An assignment whose left side is not a valid assignment target.</summary>
    InvalidAssignmentTarget = 2205,

    /// <summary>
    /// An identifier reference that resolves to no binding, in a manifest with no global object.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>This is a deliberate divergence and is recorded as one.</b> In the language a free name
    /// is a runtime <c>ReferenceError</c>, because it might be a property of the global object.
    /// <c>broiler.javascript.slice</c> declares no global object and no property access at all, so
    /// a free name can never resolve at run time either and deferring the answer would only move
    /// the same refusal later. It becomes a language-conformance exclusion the moment the manifest
    /// grows a global, and the decision record says so.
    /// </para>
    /// <para>
    /// <b>A PRIVATE NAME no enclosing class declares is the same fact where the manifest DOES have
    /// a global object</b>, and it is the case that makes the paragraph above general rather than
    /// slice-specific. There is no global object of private names and there could not be: a private
    /// name is minted by the class evaluation that declares it, so a spelling no enclosing class
    /// declares names nothing that was ever created and can no more resolve at run time than at
    /// compile time. The language says the same thing by making it a Syntax Error.
    /// </para>
    /// </remarks>
    UnresolvableIdentifier = 2206,

    /// <summary>A <c>break</c> with no enclosing breakable statement.</summary>
    IllegalBreak = 2207,

    /// <summary>A <c>continue</c> with no enclosing iteration statement.</summary>
    IllegalContinue = 2208,

    /// <summary>A binding whose name is reserved in the code's strictness.</summary>
    ReservedWordAsBinding = 2209,

    /// <summary>A legacy octal literal in strict code.</summary>
    /// <remarks>
    /// The tokenizer recognises the shape and records it on the token; this stage rules on it.
    /// That split is what lets the rule live in the validator without a second scan of the source
    /// text - see <c>SliceStaticSemantics</c>.
    /// </remarks>
    LegacyOctalInStrictCode = 2210,

    // 2211 was declared and never emitted. A duplicate bound name is the two rows above - one
    // scope declaring a lexical name twice, or a `var` and a lexical form colliding - and a third
    // code for the same fact would have been a number no rejection could reach. It is retired
    // rather than reused, because a code is never given a second meaning.

    /// <summary>
    /// A <c>super</c> property outside a method, or a <c>super</c> call outside the constructor of
    /// a class with a heritage.
    /// </summary>
    /// <remarks>Left <see cref="UnexpectedToken"/> at registry revision 19.</remarks>
    MisplacedSuper = 2212,

    /// <summary>An object literal entry <c>a = 1</c> that no destructuring assignment covers.</summary>
    /// <remarks>Left <see cref="UnexpectedToken"/> at registry revision 19.</remarks>
    CoverInitialiserOutsidePattern = 2213,

    /// <summary>An object literal that sets <c>__proto__</c> twice.</summary>
    /// <remarks>Left <see cref="UnexpectedToken"/> at registry revision 19.</remarks>
    DuplicateProtoProperty = 2214,

    /// <summary>A regular-expression literal whose flags or pattern the pattern grammar refuses.</summary>
    /// <remarks>
    /// Its nesting bound included: one meaning for every pattern and flags rule, which the matcher
    /// tells apart by its message. Left <see cref="UnexpectedToken"/> at registry revision 19.
    /// </remarks>
    InvalidRegularExpression = 2215,

    /// <summary><c>arguments</c> inside a class field initialiser or a static block.</summary>
    /// <remarks>Left <see cref="UnresolvableIdentifier"/> at registry revision 19, and classed as it was.</remarks>
    ArgumentsInClassInitialiser = 2216,

    /// <summary>A private name that no enclosing class declares.</summary>
    /// <remarks>
    /// The dynamic function's included. Left <see cref="UnresolvableIdentifier"/> at registry
    /// revision 19, and classed as it was.
    /// </remarks>
    UndeclaredPrivateName = 2217,

    /// <summary>A <c>return</c> statement outside a function body.</summary>
    /// <remarks>Left <see cref="UnexpectedToken"/> at registry revision 19.</remarks>
    ReturnOutsideFunction = 2218,

    /// <summary>A <c>return</c> statement inside a class static block.</summary>
    /// <remarks>Left <see cref="IllegalBreak"/> at registry revision 19.</remarks>
    ReturnInStaticBlock = 2219,

    // ---- 2300: lowering --------------------------------------------------------------------

    /// <summary>The program needs more local slots than the format's frame admits.</summary>
    TooManyLocals = 2301,

    /// <summary>The program needs more constant-pool entries than the format admits.</summary>
    TooManyConstants = 2302,

    /// <summary>The program needs a deeper operand stack than the format admits.</summary>
    OperandStackTooDeep = 2303,

    /// <summary>A construct the front end admitted and the lowering has no arm for.</summary>
    /// <remarks>
    /// Defensive: no entry of the retained source corpus reaches it. The lowering's default arms answer it, and the
    /// slice lowering answers it for a binding the shared model gives the kind <c>using</c>, outside the slice (the
    /// owner's answer 47a of 2026-12-04), which the parse corpus's T051350 reaches. Left
    /// <see cref="ConstructOutsideManifest"/> at registry revision 19, and graded as it was.
    /// <i>(Revised 2026-12-05, at SJL-15.4's window 2, the session's reading (j) of 2026-12-04: it read "Defensive:
    /// only the lowering's default arms answer it.", which stopped being true at the window's fourth code
    /// commit.)</i>
    /// </remarks>
    ConstructTheLoweringHasNoArmFor = 2304,

    /// <summary>A template literal with 2^32 strings or more.</summary>
    /// <remarks>
    /// Defensive: nothing produces it, because no source of that size reaches the lowering. Left
    /// <see cref="TooManyConstants"/> at registry revision 19.
    /// </remarks>
    TemplateTooManyStrings = 2305,

    /// <summary>Eval code whose free name crosses more scope records than a hop operand holds.</summary>
    /// <remarks>
    /// Defensive: reachable only past the eval nesting bound no public request can raise. Left
    /// <see cref="NestingTooDeep"/> at registry revision 19.
    /// </remarks>
    EvalScopeTooDeep = 2306,

    /// <summary>
    /// A compile request this build cannot serve: an output form, a backend, or a backend's refusal.
    /// </summary>
    /// <remarks>
    /// No property of the source. Left <see cref="ConstructOutsideManifest"/> at registry revision
    /// 19, and graded as it was.
    /// </remarks>
    CompileRequestNotServed = 2307,

    // ---- 2400: the module goal's early errors ----------------------------------------------
    //
    // A NEW BLOCK RATHER THAN A CONTINUATION OF 2200, and the reason is what the numbers are for.
    // Every one of these is an error about a MODULE, which is a goal symbol the front end did not
    // have when 2201 through 2210 were minted; a reader holding one of these numbers should be
    // able to tell from the number alone that the source was presented as a module, because that
    // is the fact that makes the rejection make sense.

    /// <summary>An <c>import</c> or <c>export</c> declaration in source presented as a script.</summary>
    /// <remarks>
    /// <b>This is a syntax error and NOT a construct outside the manifest, and until the module
    /// goal existed it was the other one.</b> The distinction is what the conformance runner grades
    /// on: a manifest refusal is scored <c>unsupported</c> and kept out of both columns, and a
    /// script containing <c>import</c> is a program every engine rejects - so scoring it
    /// <c>unsupported</c> would have declined a test this profile can answer. The manifest admits
    /// the declaration; this goal does not.
    /// </remarks>
    ModuleDeclarationOutsideModuleGoal = 2401,

    /// <summary>One module publishes the same export name twice.</summary>
    DuplicateExportName = 2402,

    /// <summary>An export clause names a binding the module does not declare.</summary>
    /// <remarks>
    /// <c>export { a };</c> with no <c>a</c> in the module is an early error rather than a run-time
    /// <c>ReferenceError</c>, because the clause names a BINDING and not an expression - there is
    /// no evaluation in which it could come to exist. A re-export - <c>export { a } from './m'</c> -
    /// names a binding of the OTHER module and never reaches this code; whether that name exists
    /// there is settled at verification, where the whole graph is present.
    /// </remarks>
    ExportNameNotDeclared = 2403,

    /// <summary><c>import.meta</c> in source presented as a script.</summary>
    /// <remarks>
    /// <b>It is a sibling of <see cref="ModuleDeclarationOutsideModuleGoal"/> and not the same
    /// code, because <c>import.meta</c> is not a declaration.</b> It declares nothing, binds
    /// nothing and requests nothing; what makes it a module's is that its value IS the module
    /// record's own metadata, so a script has no object for it to answer with rather than an empty
    /// one. Giving it the declaration code would have told a reader to look for an import
    /// statement that is not there.
    /// </remarks>
    ImportMetaOutsideModuleGoal = 2404,

    /// <summary>A static import carries an attribute this host cannot honour.</summary>
    /// <remarks>
    /// <para>
    /// <b>The clause parsed and the ATTRIBUTE is what is declined, which is the distinction this
    /// code exists to draw.</b> Until it existed, <c>import x from './m' with { type: 'json' }</c>
    /// was refused as a construct outside the manifest — which said the SYNTAX was not admitted,
    /// and that was false: the grammar is ordinary and this front end reads it. What no composition
    /// of this profile can do is load a module of a type it has no loader for, and that is a fact
    /// about loading rather than about parsing.
    /// </para>
    /// <para>
    /// <b>It is refused here because for a STATIC import this host loads here.</b> The module graph
    /// of an artifact is resolved before a byte of it is written — a specifier becomes a key and
    /// the artifact carries what the key names — so an attribute the loader cannot honour is
    /// discovered at the same moment an unresolvable specifier is. The DYNAMIC form loads at run
    /// time, and refuses the same attribute there, by rejecting the promise it answered with.
    /// </para>
    /// </remarks>
    UnsupportedImportAttribute = 2405,

    /// <summary>A module imported with <c>type: "json"</c> is not a JSON text.</summary>
    /// <remarks>
    /// <b>The language refuses it where it loads it</b> - <c>ParseJSONModule</c> calls
    /// <c>JSON.parse</c> on the source and a <c>SyntaxError</c> ends the load - and for a static
    /// import this front end is where the graph is loaded, so this is the same answer at the same
    /// moment: no module of the graph is evaluated.
    /// </remarks>
    InvalidJsonModule = 2406,

    /// <summary>An import's attributes give one key twice.</summary>
    /// <remarks>Left <see cref="DuplicateExportName"/> at registry revision 19.</remarks>
    DuplicateImportAttributeKey = 2407,

    /// <summary>Two modules presented under one module key in one composition.</summary>
    /// <remarks>Left <see cref="DuplicateLexicalDeclaration"/> at registry revision 19.</remarks>
    DuplicateModuleKey = 2408,
}

/// <summary>One refusal of source text: a code, a message, and where in the source it happened.</summary>
/// <remarks>
/// <para>
/// The position is a <b>source</b> line and column, one-based, and not a
/// <c>VmSourcePosition</c>. The core's position record is for positions inside an artifact, and
/// rule N9 keeps every construction of it inside the profile assembly's two factories; source
/// carrying an early error has no artifact for a position to be inside of. Reusing the core's
/// record here would put a second meaning on two fields whose meaning JSD-0009 has already
/// written down.
/// </para>
/// <para>
/// A column counts UTF-16 code units from the line's start, which is what a text editor counts
/// and what the tokenizer advances by. It is not a code-point count and does not pretend to be.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=74E348
// Broiler-Human:        PENDING
public sealed record SliceSourceDiagnostic(
    SliceSourceDiagnosticCode Code,
    string Message,
    int Line,
    int Column)
{
    /// <summary>
    /// The name the host gave the text this refusal is about, or empty when it gave none.
    /// </summary>
    /// <remarks>
    /// It is the refused unit's <see cref="JsScriptUnit.SourceName"/>, copied and never
    /// interpreted: the line and column are positions in that unit's text whatever the name
    /// says. A refusal no single unit owns, and every refusal of a unit given no name, carries
    /// none. An init-only member, so the constructor every existing caller names is unchanged.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6731DA
    // Broiler-Human:        PENDING
    public string SourceName
    {
        get => sourceName;
        init => sourceName = value ?? string.Empty;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CCA0B1
    // Broiler-Human:        PENDING
    private readonly string sourceName = string.Empty;

    /// <summary>
    /// The most diagnostics one stage of the front end records for a unit: the parser, the numeric
    /// admission, the binder's early errors and the lowering each stop adding at this many.
    /// </summary>
    /// <remarks>
    /// One number, so the stages cannot disagree about it; the four kept a literal 64 each until
    /// SJL-12.6 item 2 added the binder's.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=A554D4
    // Broiler-Human:        PENDING
    internal const int MaximumPerStage = 64;

    /// <summary>The one-line form a check or a log prints.</summary>
    /// <remarks>
    /// A named refusal reads <c>code at name:line:column</c>; an unnamed one keeps the form it
    /// always had, so no retained line that recorded one changes.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=353CB9
    // Broiler-Human:        PENDING
    public override string ToString() =>
        sourceName.Length == 0
            ? string.Create(
                System.Globalization.CultureInfo.InvariantCulture,
                $"{(int)Code}:{Code} at {Line}:{Column}: {Message}")
            : string.Create(
                System.Globalization.CultureInfo.InvariantCulture,
                $"{(int)Code}:{Code} at {sourceName}:{Line}:{Column}: {Message}");
}

// (Moved here on 2026-12-04, at SJL-15.4's window 2, from SliceSyntax.cs, whose records window 2 deletes; reading
// PR-W2-2 of bundle sjl-15-001: the wide path reads this type, so it stays, public until no public type names it.)
// (Revised 2026-12-05, at the window's deletion commit, which deletes the public tree records that named it: made
// internal, as reading PR-W2-2 orders. It read "public readonly record struct SliceSourceSpan(int Line, int Column);".)
/// <summary>Where a node begins in the source text, one-based.</summary>
/// <remarks>
/// Every node carries one. A refusal from the validator names a position the reader can find, and
/// the lowering writes the artifact's canonical position table from these, which is what makes the
/// table mean something once there is a source to point back at.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=616957
// Broiler-Human:        PENDING
internal readonly record struct SliceSourceSpan(int Line, int Column);
