// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           1
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    High
// Criteria:         6/6
// Resource impact:  7/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>
/// The dynamic surface's two globals: <c>eval</c> and the <c>Function</c> constructor.
/// </summary>
/// <remarks>
/// <para>
/// <b>Neither of these compiles anything here.</b> Both turn a String into a request, hand it to
/// the mediator the core supplied for this invocation, and run whatever verified handle comes
/// back. The compiler that answers lives in the composition, behind an artifact-provider
/// capability, which is what keeps it inside a composition's declared Native AOT closure and keeps
/// this profile from reaching a filesystem, a socket, or a compiler on its own.
/// </para>
/// <para>
/// <b>The file exists at all so that a composition can decline exactly this.</b>
/// <c>broiler.javascript.dynamic</c> is a manifest identity of its own for the reason roadmap
/// section 6 gives, and the realm builds this file's contents only when the composition admitted
/// it. A composition that declined has already had every artifact naming the surface refused at
/// verification; a composition that admitted it and registered no provider gets a run-time error
/// the guest may catch. Two situations a reader experiences as the same and which are not.
/// </para>
/// <para>
/// <b>A dynamic <c>import()</c> is on this surface too, and it is not in this file because it is
/// not a global.</b> It is a production rather than a name, so nothing here installs it and no
/// program can reach it by reading a property — but it goes through the same door for the same
/// reason. A specifier the artifact already carries a module for is answered from the artifact,
/// with no host round trip and with the instance a static import of the same module would have
/// got; every other specifier is a value nobody resolved before the bytes were written, so it
/// becomes the payload of a guest-initiated load exactly as <c>eval</c>'s source does, marked by
/// its first byte as a request for a module rather than for the program a String is. That is why
/// an artifact containing one declares this surface whichever route a particular call turns out to
/// take: which route it takes is a property of a run-time value, and a declaration cannot be. See
/// <c>JsEngine.DynamicImport</c>, which is where both routes are.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=7; Fingerprint=60DD8D
// Broiler-Falsified-If: anything in this file is built into a realm whose composition did not admit broiler.javascript.dynamic
// Broiler-Human:        PENDING
internal sealed partial class JsRealm
{
    /// <summary>The <c>eval</c> intrinsic, so a call site can ask whether it is calling it.</summary>
    /// <remarks>
    /// A direct <c>eval</c> is a fact about the spelling of a call site, and the executor is handed
    /// an opcode that says so — but the language is careful that the opcode is not enough: a
    /// program may assign to the global, and a call to whatever it now holds is an ordinary call
    /// however it is written. This is the identity the executor compares against.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=D093DD
    // Broiler-Falsified-If: this holds a function object the guest can reach under any other name
    // Broiler-Human:        PENDING
    internal JsObject? EvalIntrinsic { get; private set; }

    /// <summary>Whether <paramref name="value"/> is this realm's own <c>eval</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=B458DE
    // Broiler-Falsified-If: it answers true for a function object this realm did not build as its own eval
    // Broiler-Human:        PENDING
    internal bool IsEvalIntrinsic(JsValue value) => EvalIntrinsic is not null && value.IsObject && ReferenceEquals(value.AsObject(), EvalIntrinsic);

    /// <summary>Builds <c>eval</c> and <c>Function</c> on the global object.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=7; Fingerprint=9E4BEF
    // Broiler-Falsified-If: it installs a global that turns source into code without going through the mediator
    // Broiler-Human:        PENDING
    private void SetupDynamic()
    {
        var evaluate = Native(
            "eval",
            1,
            static (engine, thisValue, arguments) =>
            {
                _ = thisValue;

                // REACHED THROUGH THE VALUE RATHER THAN THROUGH THE SPELLING, so this is the
                // INDIRECT form by construction: the executor answers a direct call site itself and
                // never gets here. Indirect evaluation is global eval code - sloppy whatever its
                // caller is, its lexical declarations its own, its `var`s and functions configurable
                // globals after the global checks - and not a script (JSeal V15, JSD-0026 step 8).
                var source = arguments.Length == 0 ? JsValue.Undefined : arguments[0];

                return source.IsString
                    ? engine.EvaluateGlobal(
                        source.AsString(),
                        JsFormat.EvalRequestFlags.None,
                        JsValue.Object(engine.Realm.GlobalObject))
                    : source;
            });

        EvalIntrinsic = evaluate;

        GlobalObject.SetOwnProperty("eval", JsProperty.Data(JsValue.Object(evaluate), JsPropertyAttributes.Writable | JsPropertyAttributes.Configurable));

        Constructor(
            "Function",
            1,
            FunctionPrototype,
            static (engine, thisValue, arguments) => FromSource(engine, arguments),
            static (engine, thisValue, arguments) => FromSource(engine, arguments));
    }

    /// <summary>
    /// <c>%GeneratorFunction%</c>, <c>%AsyncFunction%</c> and <c>%AsyncGeneratorFunction%</c>: the
    /// <c>Function</c> constructor's source assembly with their own keyword, where the composition
    /// admitted broiler.javascript.dynamic, and <paramref name="refusal"/> where it did not.
    /// </summary>
    /// <remarks>
    /// <b>The question is the one <c>Function</c> answers by being built or not</b>: this realm has
    /// its own <c>eval</c> exactly when the surface was admitted (JSP-10, JSC-240).
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=7; Fingerprint=B996D0
    // Broiler-Falsified-If: it turns source into code in a realm whose composition did not admit broiler.javascript.dynamic
    // Broiler-Human:        PENDING
    private static JsValue FromSourceOrRefuse(
        JsEngine engine, JsValue[] arguments, string keyword, string refusal) =>
        engine.Realm.EvalIntrinsic is null
            ? engine.ThrowTypeError(refusal)
            : FromSource(engine, arguments, keyword);

    /// <summary>
    /// The <c>Function</c> constructor's one behaviour, which both call forms share.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>It is source assembly and then an indirect evaluation, which is what the language says
    /// it is.</b> The last argument is the body and every earlier one is a parameter list — several
    /// of them, comma-joined, because <c>new Function("a", "b", "return a+b")</c> and
    /// <c>new Function("a,b", "return a+b")</c> are the same function. The assembled text is then
    /// evaluated in the global scope, never in the caller's, which is the one thing about
    /// <c>Function</c> that differs from a direct <c>eval</c> and the reason it is not a scope
    /// leak.
    /// </para>
    /// <para>
    /// <b>The assembled source is parenthesised and immediately named.</b> Evaluating
    /// <c>function anonymous(...) {...}</c> as a statement would declare a global; evaluating
    /// <c>(function anonymous(...) {...})</c> answers the function as the program's completion
    /// value, which is what the constructor has to return.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=7; Fingerprint=C97B50
    // Broiler-Falsified-If: the assembled source is evaluated anywhere but the global scope
    // Broiler-Human:        PENDING
    private static JsValue FromSource(JsEngine engine, JsValue[] arguments, string keyword = "function")
    {
        var parameters = new System.Text.StringBuilder();

        for (var at = 0; at + 1 < arguments.Length; at++)
        {
            if (at != 0)
            {
                parameters.Append(',');
            }

            parameters.Append(engine.ToStringValue(arguments[at]));
        }

        var body = arguments.Length == 0
            ? string.Empty
            : engine.ToStringValue(arguments[^1]);

        // (Revised 2026-11-30, at SJL-15.3's window 1, hand-off H18: the two texts go to the provider apart, by the
        // function request mark, so that each is checked under its own goal; the source is assembled by the format, the
        // same text as before, and charged as before. This read: the source assembled here with the keyword, then
        // "return engine.Evaluate([JsValue.String(source)], direct: false, JsFormat.FunctionFlags.ProgramBody);".)
        var kind = keyword switch
        {
            "function*" => JsFormat.FunctionRequestKind.Generator,
            "async function" => JsFormat.FunctionRequestKind.Async,
            "async function*" => JsFormat.FunctionRequestKind.AsyncGenerator,
            _ => JsFormat.FunctionRequestKind.Normal,
        };

        return engine.EvaluateFunction(kind, parameters.ToString(), body);
    }
}
