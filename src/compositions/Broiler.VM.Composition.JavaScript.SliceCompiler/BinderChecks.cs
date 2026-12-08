// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript;
using Broiler.VM.Profile.JavaScript.Compiler;
using System.Collections.Immutable;
using EvalFlags = Broiler.VM.Profile.JavaScript.Format.JsFormat.EvalRequestFlags;

namespace Broiler.VM.Composition.JavaScript.SliceCompiler;

/// <summary>
/// The wide lowering's binder pass (SJL-12.6 item 1, JSD-0080 decision D11): the answers it reads
/// off the tree where the lowering used to read them off its own records.
/// </summary>
/// <remarks>
/// <para>
/// <b>An answer read off the tree agrees with the record only while the record holds what the tree
/// says.</b> The binder decides which block-level functions Annex B admits in a function from the
/// syntax - the parameter list's names, <c>arguments</c> and the body's own lexical names - where
/// the lowering used to take the names already declared in the function's record when it hoisted.
/// The two are the same set because nothing a source can spell is declared in that record before the
/// hoisting but the parameters and <c>arguments</c>: a named function expression's own name lives in a
/// record of its own outside the function, and every other early declaration is a temporary whose
/// name begins with <c>#</c>.
/// </para>
/// <para>
/// <b>These rows are what notices a change that breaks that</b>, by what the programs answer rather
/// than by which instructions they compile to. A block function named after a parameter is declined,
/// so the parameter keeps its value; a block function named after the function expression around it
/// is admitted, so its <c>var</c>-scoped binding shadows the expression's own name and holds
/// <c>undefined</c> until the declaration is evaluated. Moving the expression's name into the
/// function's record - or declaring any other name there before the hoisting - fails the second row,
/// whichever way the binder then answers.
/// </para>
/// <para>
/// <b>The binder also reports the language's early errors the lowering used to raise</b> (item 2,
/// decision D12). Each family's row is a source the parser admits, so the refusal is the binder's: its
/// code and its place are the lowering's, written <c>code@line:column</c>, and the refused unit has no
/// bytes. Then the list itself: in source order where the lowering reported a hoisted function first;
/// at most 64; once for a <c>finally</c> block the lowering compiled twice; once for each reference to
/// an evaluated program's caller's <c>arguments</c>, a reference the lowering read and wrote (and so
/// reported twice) included; and alone, because a unit the binder refuses is not lowered, so the
/// lowering's ceiling on parameters is not met beside it. <c>a: b: while (1) { continue a; }</c> stays
/// refused as the lowering refused it. Code the lowering never lowers is walked silently, so an
/// overridden function of sloppy eval code keeps the program accepted; a construct the binder refuses
/// is walked into, so a static block's <c>return</c> value is reported after its 2219 <i>(revised
/// 2026-11-08: it read "after its 2207", the code registry revision 19 left for 2219)</i>.
/// </para>
/// <para>
/// <i>Revised 2026-11-30, at SJL-15.3's window 1: the wide path asks the library for its semantic model, and a
/// unit the model refuses is refused with the library's first refusal alone, where the binder's list was
/// (correspondence rows EE1 and EE2). Five rows move and each quotes what it read: the list in source order and
/// its cap of 64 hold the first refusal alone (part B's class S7); the two rows on <c>arguments</c> in eval code
/// in a field initialiser hold the library's one diagnostic at its place (class F, row EA0005); and the
/// overridden function of sloppy eval code is refused (class F, row EE0075). The paragraph above is left as
/// written. (Added later that day, after review: a sixth row moves too, the <c>continue</c> to the outer label of a
/// label set, accepted from hand-off H20 (class F, row LB1), with its own dated comment; and three Annex B rows are added
/// for a block function named <c>arguments</c> that the model resolves dynamically, which the commit taking the model's
/// resolution, <c>82de2bd9</c>, refused with the lowering's defect. "Five rows move" is left as written.)</i>
/// <i>(Noted 2026-12-05, at SJL-15.4's window 2, reading PR-W2-10; a comment only, no row revised: "three Annex B rows
/// are added" counts the first of five groups. Window 1 added 32 rows named "annex b:", each group under its own dated
/// comment: 3 after review on 2026-11-30, 9 under the owner's answer 32, 7 after review of that fix, 7 under the
/// owner's answer 34, and 6 after review of that stage. The words above are left as written.)</i>
/// </para>
/// <para>
/// <i>Revised 2026-11-09, at SJL-13.3's step 1: the wide path parses through the shared syntax library,
/// which reports its first refusal alone (JSD-0083 decision D11) and checks at the parse the rules the
/// stage table assigns <c>syntax</c> (decisions D10 and D20). Rows whose list held a diagnostic after
/// that refusal now hold the refusal alone (part B's classes S7 and S3 of the area rule's revision of
/// 2026-11-09), rows whose one diagnostic the library places elsewhere hold its place (class N, kind
/// (place)), and the imported name also declared keeps the binder's rule at the library's place and
/// code (class R2). Each such row quotes what it read.</i>
/// </para>
/// <para>
/// <b>The language rules the lowering coded 2207 and 2104 are the binder's too</b> (JSD-0080 decision
/// D12): <c>return</c> in a class static block keeps its place beside another early error, where a
/// binder refusal of the other, with the 2207 left to the lowering, lost it; and <c>await</c> outside
/// an async function is refused in source order with the rest, whichever of them the lowering compiled
/// first. <i>(2026-10-21, SJL-12.6 item 4, JSD-0080 decision D15: the only sources that reached that
/// rule held the <c>await</c> in a template substitution in an arrow's parameters, and the parser
/// now reads the substitution in the parameter list and refuses it itself, so their rows hold the
/// parser's 2101 and a tree at the tree-depth bound has rows of its own.)</i> The two other 2104-coded rules, a
/// logical assignment to a target that is neither a name nor a property and a <c>using</c> declaration
/// outside a statement list that can dispose it, have no row: the parser refuses every source that
/// would reach them first.
/// </para>
/// </remarks>
internal static class BinderChecks
{
    /// <summary>The identity these checks present to the verifier.</summary>
    private const string Caller = "js-slice-compiler://binder";

    /// <summary>Runs every row.</summary>
    internal static IEnumerable<(string Name, bool Passed, string Detail)> Run()
    {
        yield return Language(
            "annex b declines a block function a parameter of its function names",
            "function f(a) { { function a() { return 2; } } return a; } f(1);",
            "1");

        yield return Language(
            "annex b declines a block function a destructured parameter names, wherever it stands",
            "function f({ a }, b = 0) { if (b === 0) { switch (b) { default: function a() {} } } return a; }" +
            " f({ a: 'kept' });",
            "kept");

        yield return Language(
            "annex b admits a block function named after the function expression around it",
            "(function g() { var before = typeof g; { function g() {} } return before + ':' + typeof g; })();",
            "undefined:function");

        // (Added 2026-11-30, after review, at SJL-15.3's window 1: a block function named `arguments` where the variable
        // environment holds no `arguments` binding, an arrow's or a function's with parameter expressions, which the shared
        // model resolves dynamically with reason BlockFunction (Annex B.3.2, FunctionDeclarationInstantiation step
        // 32.a.i.2.c). The lowering keeps its Annex B alias for it and compiles it, as the commit before the resolution
        // commit did; that commit, 82de2bd9, raised its defect on all three.)
        yield return Language(
            "annex b: a block function named arguments in an arrow is the arrow's alias",
            "(function () { return (() => { { function arguments() { return 1; } } return typeof arguments; })(); })();",
            "function");

        yield return Language(
            "annex b: a block function named arguments in a function with parameter expressions is its alias",
            "function f(a = 1) { { function arguments() { return 1; } } return typeof arguments; } f();",
            "function");

        yield return Language(
            "annex b: a block function named arguments in an arrow inside a function with parameter expressions",
            "var g = function (a = 0) { var h = () => { { function arguments() {} } return typeof arguments; }; return h(); };" +
            " g();",
            "function");

        // (Added 2026-12-01, at SJL-15.3's window 1, under the owner's answer 32: an `arguments` binding a block function's
        // evaluation creates, in an arrow or a function with parameter expressions, does not exist before the declaration
        // is evaluated (FunctionDeclarationInstantiation step 32.a.i.2; a declarative record's SetMutableBinding creates
        // it, deletable), so a read or a write before reaches what the name resolved to past it, and a delete after
        // removes it. The rows above pin the reads after; the parent of this revision answered `undefined` before.)
        yield return Language(
            "annex b: arguments before an arrow's block function named arguments is the enclosing function's object",
            "var r = (function () { return (() => { var b = typeof arguments; { function arguments() {} } return b " +
            "+ ':' + typeof arguments; })(1); })(); r;",
            "object:function");

        yield return Language(
            "annex b: arguments before the block function named arguments of a function with parameter expressions is its object",
            "function f(a = 1) { var b = typeof arguments; { function arguments() {} } return b + ':' + typeof " +
            "arguments; } f();",
            "object:function");

        yield return Language(
            "annex b: arguments before an async arrow's block function named arguments is the enclosing function's object",
            "var out; (function () { (async () => { var b = typeof arguments; { function arguments() {} } out = b + " +
            "':' + typeof arguments; })(); })(); out;",
            "object:function");

        yield return Language(
            "annex b: an arrow's arguments before its block function reaches a with object around it",
            "var o = { arguments: 7 }; var r; with (o) { r = (() => { var b = typeof arguments; { function " +
            "arguments() {} } return b + ':' + typeof arguments; })(); } r;",
            "number:function");

        yield return Language(
            "annex b: an arguments binding a block function's evaluation made stays made in a loop",
            "function f(a = 0) { var out = []; for (var i = 0; i < 2; i++) { out.push(typeof arguments); { " +
            "function arguments() {} } out.push(typeof arguments); } return out.join(','); } f();",
            "object,function,function,function");

        yield return Language(
            "annex b: a write to arguments before an arrow's block function writes the enclosing function's",
            "function f() { (() => { arguments = 5; { function arguments() {} } })(); return typeof arguments; } f();",
            "number");

        yield return Language(
            "annex b: an arguments binding a block function's evaluation made is deletable",
            "function f(a = 1) { { function arguments() {} } var d = delete arguments; return d + ':' + typeof " +
            "arguments; } f();",
            "true:object");

        yield return Language(
            "annex b: an arrow's arguments read before its block function, at the top level, is a free name",
            "(() => { var b = typeof arguments; { function arguments() {} } return b + ':' + typeof arguments; })();",
            "undefined:function");

        yield return Language(
            "annex b: an arrow's arguments before its block function reaches a let binding around it",
            "function f() { { let arguments = 5; return (() => { var b = typeof arguments; { function arguments() {} " +
            "} return b + ':' + typeof arguments; })(); } } f();",
            "number:function");

        // (Added 2026-12-01, after review, at SJL-15.3's window 1: the probe cases of the owner's answer 32 that the rows
        // above left unpinned and that need no direct eval, which this runtime does not serve - a plain read and a call, a
        // generator with parameter expressions, nested arrows, an inner arrow reading the binding before and after, a
        // top-level arrow's plain read, and a call before the declaration that a with object's method answers, called
        // against that object (EvaluateCall: the reference's base is the object record, whose WithBaseObject is the
        // object). The eval cases are pinned by the scratch probes alone, as JSD-0088's note of the same day says.)
        yield return Language(
            "annex b: an arrow's arguments read and its length before its block function, and the function called after",
            "var r = (function () { return (() => { var a = typeof arguments; var n = arguments.length; { function " +
            "arguments() { return 'called'; } } return a + ':' + n + ':' + arguments(); })(); })(7, 8); r;",
            "object:2:called");

        yield return Language(
            "annex b: arguments before the block function named arguments of a generator with parameter expressions",
            "function* g(a = 1) { var b = typeof arguments; { function arguments() {} } yield b + ':' + typeof " +
            "arguments; } g().next().value;",
            "object:function");

        yield return Language(
            "annex b: arguments before the block function of an arrow in an arrow is the enclosing function's object",
            "var r = (function () { return (() => (() => { var b = typeof arguments; { function arguments() {} } " +
            "return b + ':' + typeof arguments; })())(); })(); r;",
            "object:function");

        yield return Language(
            "annex b: an inner arrow reads an arrow's arguments binding through its gate, before and after",
            "var r = (function () { return (() => { var g = () => typeof arguments; var b = g(); { function " +
            "arguments() {} } return b + ':' + g(); })(); })(); r;",
            "object:function");

        yield return Language(
            "annex b: a plain read before the block function named arguments with parameter expressions, a call after",
            "function f(a = 1) { var n = arguments.length; { function arguments() { return 'called'; } } return n + " +
            "':' + arguments(); } f(5, 6);",
            "2:called");

        yield return Language(
            "annex b: a top-level arrow's plain read of arguments before its block function is a ReferenceError",
            "var r; try { r = (() => { var b = arguments; { function arguments() {} } return 'read'; })(); } catch " +
            "(e) { r = e.constructor.name; } r;",
            "ReferenceError");

        yield return Language(
            "annex b: a call of arguments before an arrow's block function is the with object's method, called on it",
            "var o = { arguments: function () { return this === o; } }; var r; with (o) { r = (() => { var b = " +
            "arguments(); { function arguments() {} } return b; })(); } r;",
            "true");

        // (Added 2026-12-01, at SJL-15.3's window 1, under the owner's answer 34: a with object between a reference and an
        // `arguments` binding a block function's evaluation has not made is asked once to resolve the reference, as
        // GetIdentifierReference asks each record once, and once more by the read, write or call an object record answers
        // (GetBindingValue, SetMutableBinding; DeleteBinding asks no second time). The proxies log each `has` of the name.
        // These are the scratch probes z01-z05, z10 and z14 of the fifth stage, quoted with single quotes; none needs a
        // direct eval, which this runtime does not serve.)
        yield return Language(
            "annex b: a read inside a with object inside an arrow, before its block function, asks each with object once",
            "var log = []; function P(n, t) { return new Proxy(t, { has: function (x, k) { if (k === 'arguments')" +
            " { log.push(n); } return k in x; } }); } var o1 = P('o1', { arguments: 7 }); var r; with (o1) { r = " +
            "(() => { var o2 = P('o2', {}); var b; with (o2) { b = arguments; } { function arguments() {} } retur" +
            "n b; })(); } r + ':' + log.join(',');",
            "7:o2,o1,o1");

        yield return Language(
            "annex b: a write inside a with object inside an arrow, before its block function, asks each with object once to resolve",
            "var log = []; function P(n, t) { return new Proxy(t, { has: function (x, k) { if (k === 'arguments')" +
            " { log.push(n); } return k in x; } }); } var t1 = { arguments: 1 }; var o1 = P('o1', t1); with (o1) " +
            "{ (() => { var o2 = P('o2', {}); with (o2) { arguments = 5; } { function arguments() {} } })(); } t1" +
            ".arguments + ':' + log.join(',');",
            "5:o2,o1,o1");

        yield return Language(
            "annex b: typeof inside a with object inside an arrow, before its block function, asks each with object once",
            "var log = []; function P(n, t) { return new Proxy(t, { has: function (x, k) { if (k === 'arguments')" +
            " { log.push(n); } return k in x; } }); } var o1 = P('o1', { arguments: 7 }); var r; with (o1) { r = " +
            "(() => { var o2 = P('o2', {}); var b; with (o2) { b = typeof arguments; } { function arguments() {} " +
            "} return b; })(); } r + ':' + log.join(',');",
            "number:o2,o1,o1");

        yield return Language(
            "annex b: a delete inside a with object inside an arrow, before its block function, asks each with object once",
            "var log = []; function P(n, t) { return new Proxy(t, { has: function (x, k) { if (k === 'arguments')" +
            " { log.push(n); } return k in x; } }); } var t1 = { arguments: 1 }; var o1 = P('o1', t1); var r; wit" +
            "h (o1) { r = (() => { var o2 = P('o2', {}); var d; with (o2) { d = delete arguments; } { function ar" +
            "guments() {} } return d; })(); } r + ':' + ('arguments' in t1) + ':' + log.join(',');",
            "true:false:o2,o1");

        yield return Language(
            "annex b: a call inside a with object inside an arrow, before its block function, asks each with object once",
            "var log = []; function P(n, t) { return new Proxy(t, { has: function (x, k) { if (k === 'arguments')" +
            " { log.push(n); } return k in x; } }); } var o1; o1 = P('o1', { arguments: function () { return this" +
            " === o1; } }); var r; with (o1) { r = (() => { var o2 = P('o2', {}); var c; with (o2) { c = argument" +
            "s(); } { function arguments() {} } return c; })(); } r + ':' + log.join(',');",
            "true:o2,o1,o1");

        yield return Language(
            "annex b: typeof past two arrows' block functions not yet run asks each of three with objects once",
            "var log = []; function P(n, t) { return new Proxy(t, { has: function (x, k) { if (k === 'arguments')" +
            " { log.push(n); } return k in x; } }); } var o1 = P('o1', {}); var r; with (o1) { r = (() => { var o" +
            "2 = P('o2', {}); var s; with (o2) { s = (() => { var o3 = P('o3', {}); var b; with (o3) { b = typeof" +
            " arguments; } { function arguments() {} } return b; })(); } { function arguments() {} } return s; })" +
            "(); } r + ':' + log.join(',');",
            "undefined:o3,o2,o1");

        yield return Language(
            "annex b: typeof inside a with object in a loop that runs an arrow's block function twice",
            "var log = []; function P(n, t) { return new Proxy(t, { has: function (x, k) { if (k === 'arguments')" +
            " { log.push(n); } return k in x; } }); } var o1 = P('o1', {}); var r; with (o1) { r = (() => { var o" +
            "2 = P('o2', {}); var out = []; for (var i = 0; i < 2; i++) { with (o2) { out.push(typeof arguments);" +
            " } { function arguments() {} } } return out.join(','); })(); } r + ':' + log.join(',');",
            "undefined,function:o2,o1,o2");

        // (Added 2026-12-01, after review, at SJL-15.3's window 1, under the owner's answer 34: a write to an `arguments`
        // binding a block function's evaluation creates goes to the binding the name resolved to before the right-hand
        // side ran (AssignmentExpression: lref first, then the right-hand side, then PutValue), made again where the
        // right-hand side deleted it, as a declarative record's SetMutableBinding makes it, and left where the right-hand
        // side ran the declaration. These are the review's scratch probes v01 to v04 and the fixer's f02 and f04, quoted
        // with single quotes; none needs a direct eval.)
        yield return Language(
            "annex b: an assignment whose right-hand side deletes an arrow's made block-function binding makes it again",
            "function f() { var r = (() => { { function arguments() {} } arguments = (delete arguments, 1); return " +
            "typeof arguments; })(); return r + ':' + typeof arguments; } f();",
            "number:object");

        yield return Language(
            "annex b: the same assignment inside a with object makes the arrow's binding again",
            "function f() { var r = (() => { { function arguments() {} } with ({}) { arguments = (delete argument" +
            "s, 1); } return typeof arguments; })(); return r + ':' + typeof arguments; } f();",
            "number:object");

        yield return Language(
            "annex b: an assignment whose right-hand side runs the body's block function writes the parameters' binding",
            "var it, w, read, body; function* g(a = 0, r = () => arguments) { read = r; body = () => arguments; w =" +
            " () => { arguments = (it.next(), 1); }; yield; { function arguments() {} } yield; } it = g(); it.next" +
            "(); w(); typeof read() + ':' + typeof body();",
            "number:function");

        yield return Language(
            "annex b: the same assignment inside a with object writes the parameters' binding",
            "var it, w, read, body; function* g(a = 0, r = () => arguments) { read = r; body = () => arguments; w =" +
            " () => { with ({}) { arguments = (it.next(), 1); } }; yield; { function arguments() {} } yield; } it " +
            "= g(); it.next(); w(); typeof read() + ':' + typeof body();",
            "number:function");

        yield return Language(
            "annex b: a postfix update whose conversion deletes an arrow's made block-function binding makes it again",
            "function f() { var r = (() => { { function arguments() {} } var d = () => (delete arguments, 5); argu" +
            "ments.valueOf = d; var old = arguments++; return old + ':' + typeof arguments; })(); return r + ':' " +
            "+ typeof arguments; } f();",
            "5:number:object");

        yield return Language(
            "annex b: an inner arrow's assignment before its block function writes the outer arrow's binding it resolved to",
            "function f() { var r = (() => { { function arguments() {} } var s = (() => { arguments = (delete argu" +
            "ments, 1); { function arguments() {} } return typeof arguments; })(); return s + ':' + typeof argume" +
            "nts; })(); return r + ':' + typeof arguments; } f();",
            "function:number:object");

        // (Added 2026-12-08, after SJL-15.4's window-2 evidence merged, under the owner's answer 40a, outside every bundle's
        // rule: a searched write asks the object environment record that answered again before it writes, as SetMutableBinding's
        // "Let stillExists be ? HasProperty(bindingObject, N)" asks it, and a logical assignment resolves its name once (the
        // evaluation of `||=`: "Let lRef be ? Evaluation of LeftHandSideExpression", then GetValue and, when the test wants
        // the write, PutValue through the same reference). These are the review's scratch probes v05, v06 and v07 of
        // SJL-15.3's window 1, each program byte for byte its probe file's text, the closing line break included; each expects
        // the pinned edition's answer, which the base did not give: `5:h`, `5:o2,o1` and `5:o2,o1,o1,o2,o1` there.)
        yield return Language(
            "with: a for-of head writing through a with object asks it again before the write",
            "var log = []; var t = { x: 0 }; var p = new Proxy(t, { has: function (o, k) { if (k === \"x\") { log" +
            ".push(\"h\"); } return k in o; } }); with (p) { for (x of [5]) ; } t.x + \":\" + log.join(\",\");\n",
            "5:h,h");

        yield return Language(
            "annex b: a for-of head inside a with object inside an arrow, before its block function, asks the object that answered again before the write",
            "var log = []; function P(n, t) { return new Proxy(t, { has: function (x, k) { if (k === \"arguments" +
            "\") { log.push(n); } return k in x; } }); } var t1 = { arguments: 0 }; var o1 = P(\"o1\", t1); with " +
            "(o1) { (() => { var o2 = P(\"o2\", {}); with (o2) { for (arguments of [5]) ; } { function arguments(" +
            ") {} } })(); } t1.arguments + \":\" + log.join(\",\");\n",
            "5:o2,o1,o1");

        yield return Language(
            "annex b: a logical assignment inside a with object inside an arrow, before its block function, resolves its name once",
            "var log = []; function P(n, t) { return new Proxy(t, { has: function (x, k) { if (k === \"arguments" +
            "\") { log.push(n); } return k in x; } }); } var t1 = { arguments: 0 }; var o1 = P(\"o1\", t1); with " +
            "(o1) { (() => { var o2 = P(\"o2\", {}); with (o2) { arguments ||= 5; } { function arguments() {} } }" +
            ")(); } t1.arguments + \":\" + log.join(\",\");\n",
            "5:o2,o1,o1,o1");

        foreach (var row in EarlyErrors())
        {
            yield return row;
        }
    }

    /// <summary>The binder's early errors: a row for each family, then the list's order, cap and effect.</summary>
    private static IEnumerable<(string Name, bool Passed, string Detail)> EarlyErrors()
    {
        const EvalFlags inFunction = EvalFlags.InFunction;
        const EvalFlags inField =
            inFunction | EvalFlags.InMethod | EvalFlags.InClassFieldInitializer | EvalFlags.InClassBody;

        // Registry revision 19 (JSD-0083 decision D12, at its registry commit) renumbers the codes these rows
        // pin where a meaning took a code of its own: super 2212, a cover initialiser 2213, __proto__ twice 2214,
        // a regular-expression literal 2215, arguments in a class initialiser 2216, an undeclared private name
        // 2217, return outside a function 2218 and in a static block 2219 (each 2101, 2206 or 2207 until then),
        // and at the two sites that serve one rule alone the delete of a private member 2101 (2205 until then)
        // and a destructuring declaration without an initialiser 2102 (2203 until then); places stay as they were.
        // (Revised 2026-11-09, later that day, with JSD-0083's note of 2026-11-09, later that day, on decision D11: it ended "places and texts
        // stay as they were"; from step 1 each refusal's text is its shared code's one text, and these rows pin
        // codes and places, not texts.)

        // super and return outside what admits them, in a script and in eval code
        yield return Refused(
            "early error: super member outside a method",
            "function f() { return super.x; }",
            "2212@1:23");
        yield return Refused(
            "early error: super call outside a derived constructor",
            "class A { constructor() { super(); } }",
            "2212@1:27");
        yield return Refused("early error: return outside a function", "return 1;", "2218@1:1");
        yield return Refused(
            "early error: super member in eval code outside a method",
            "super.x;",
            "2212@1:1",
            inFunction);

        // the cover grammar, __proto__ and regular-expression literals
        // (revised 2026-11-09, at SJL-13.3's step 1: the library refuses the initialiser at its `=`, 1:6, where
        // the binder refused the property at 1:4, with the same code; part B's class N, kind (place). The row
        // read "2213@1:4".)
        yield return Refused("early error: a cover initialiser in an object literal", "({ a = 1 });", "2213@1:6");
        yield return Refused("early error: __proto__ set twice", "({ __proto__: 1, __proto__: 2 });", "2214@1:18");
        yield return Refused("early error: a regular-expression pattern", "/(/;", "2215@1:1");
        yield return Refused("early error: regular-expression flags repeated", "/a/gg;", "2215@1:1");
        yield return Refused("early error: regular-expression flags u and v", "/a/uv;", "2215@1:1");

        // break and continue targets
        yield return Refused("early error: break outside a loop or switch", "break;", "2207@1:1");
        yield return Refused("early error: break to no such label", "a: { while (1) { break b; } }", "2207@1:18");
        yield return Refused("early error: continue outside a loop", "continue;", "2208@1:1");
        // (revised 2026-11-30, at SJL-15.3's window 1: a label of a loop's label set names that loop, as the shared model's
        // TargetOf answers (hand-off H20, correspondence row LB1), so the binder no longer refuses the `continue` and the
        // lowering continues the loop; part B's class F, row LB1, of bundle sjl-15-001. The row was named "early error:
        // continue to the outer label of a label set stays refused" and was a Refused row reading "2208@1:19".)
        yield return Accepted(
            "continue to the outer label of a label set continues its loop",
            "a: b: while (1) { continue a; }");

        // return in a class static block, under 2219, the lowering's 2207 until registry revision 19
        // (JSD-0080 decision D12, JSD-0083 decision D12): beside another early error it is reported in its
        // place, as the base's lowering reported both - while the 2207 was left to the lowering, a binder
        // refusal of the other answered that alone - and once for a finally block the lowering compiled
        // twice (revised 2026-11-08: it began "return in a class static block, under the lowering's 2207")
        yield return Refused(
            "early error: return in a class static block",
            "class C { static { return; } }",
            "2219@1:20");
        // (revised 2026-11-09, at SJL-13.3's step 1: the library refuses the `return` at the parse and stops
        // there, so the binder's refusal after it is not reported; part B's classes S7 and S3. The two rows
        // read "2219@1:20 2207@1:32" and "2219@1:20 2213@1:34".)
        yield return Refused(
            "early error: return in a class static block, and a break after it",
            "class C { static { return; } } break;",
            "2219@1:20");
        yield return Refused(
            "early error: return in a class static block, and a cover initialiser after it",
            "class C { static { return; } } ({a=1});",
            "2219@1:20");
        yield return Refused(
            "early error: return in a class static block's finally block is reported once",
            "class C { static { try {} finally { return; } } }",
            "2219@1:37");

        // await outside an async function, under the lowering's 2104 (JSD-0080 decision D12), and the six sources
        // that reached it. A template substitution's own parse admitted an `await` into the parameters of an arrow
        // that is not async, a unit of its own, in a script and in a module that awaits at its top level, and the
        // binder refused it there, in source order with the rest. Since SJL-12.6 item 4 (JSD-0080 decision D15) the
        // parse that reads the template reads the substitution, inside the parameter list, so the parser refuses
        // the `await` (2101, at the same place) and the binder does not run. The lists were [2104@1:30],
        // [2104@1:9], [2207@1:1 2104@1:37], [2104@1:30 2101@1:36], [2104@1:30 2207@1:62] and [2104@1:31 2101@1:44];
        // the fifth keeps a refusal after the 2101, the parser's own for the body it stops reading. No other way
        // to the binder's 2104 for `await` is known, so no source reaches it any more. A logical assignment to a
        // target that is neither a name nor a property, and a `using` declaration outside a statement list that
        // can dispose it, are the binder's under 2104 too, and no source reaches either: the parser refuses every
        // such target (2205) and every such declaration (2101) first
        yield return Refused(
            "early error: await in an arrow's parameters in a template substitution is the parser's",
            "async function g() { (a = `${await 1}`) => a; }",
            "2101@1:30");
        yield return RefusedModule(
            "early error: await in an arrow's parameters in a template substitution, in a module that awaits",
            "(a = `${await 1}`) => a;",
            "2101@1:9");
        yield return Refused(
            "early error: await in a template substitution in parameters, after a break the binder refuses",
            "break; async function g() { (a = `${await 1}`) => a; }",
            "2101@1:37");
        yield return Refused(
            "early error: await in a template substitution in parameters, with an operand the binder refuses",
            "async function g() { (a = `${await /a/gg}`) => a; }",
            "2101@1:30");
        // (revised 2026-11-09, at SJL-13.3's step 1: the library reports its first refusal alone, so the
        // parser's own 2102 for the body it stopped reading is gone; part B's class S7. The row read
        // "2101@1:30 2102@1:47".)
        yield return Refused(
            "early error: await in a template substitution in parameters, before a function the binder refuses",
            "async function g() { (a = `${await 1}`) => a; function h() { break; } }",
            "2101@1:30");
        yield return Refused(
            "early error: await in a template substitution in a parameter pattern, before a value the binder refuses",
            "async function g() { ({x = `${await 1}`} = /a/gg) => x; }",
            "2101@1:31");

        // the tree-depth bound, through the binder (JSD-0080 decision D17): a source whose tree is exactly as deep
        // as SliceParseOptions.MaximumTreeDepth compiles, so the binder's walks and the lowering's take it on the
        // compiler's stack, and one level deeper is refused before either runs
        yield return Accepted(
            "the binder walks a tree at the tree-depth bound",
            "var x = 1" + string.Concat(Enumerable.Repeat("+1", SliceParseOptions.MaximumTreeDepth)) + ";");
        yield return Refused(
            "a tree one level past the tree-depth bound is refused before the binder",
            "var x = 1" + string.Concat(Enumerable.Repeat("+1", SliceParseOptions.MaximumTreeDepth + 1)) + ";",
            "2103@1:9");

        // assignment targets
        yield return Refused("early error: update of a call in strict code", "'use strict'; f()++;", "2205@1:15");
        yield return Refused(
            "early error: a call as a for-of target in strict code",
            "'use strict'; for (f() of []) ;",
            "2205@1:20");
        yield return Refused(
            "early error: delete of a private member",
            "class A { #x; m() { delete this.#x; } }",
            "2101@1:21");

        // initialisers a declaration needs
        yield return Refused("early error: const without an initialiser", "const a;", "2203@1:7");
        // (revised 2026-11-09, at SJL-13.3's step 1: the library refuses the missing `=` at the `;`, 1:8, where
        // the binder refused the pattern at 1:5, with the same code; part B's class N, kind (place). The row read
        // "2102@1:5".)
        yield return Refused("early error: a destructuring declaration without an initialiser", "var [a];", "2102@1:8");
        yield return Refused(
            "early error: const without an initialiser in a for head",
            "for (const a; ;) {}",
            "2203@1:12");

        // private names and arguments in class bodies
        yield return Refused(
            "early error: an undeclared private name",
            "class A { m() { return this.#y; } }",
            "2217@1:24");
        yield return Refused(
            "early error: an undeclared private name in eval code outside a class",
            "this.#x;",
            "2217@1:1",
            inFunction);
        yield return Refused(
            "early error: arguments in a field initialiser",
            "class A { x = () => arguments; }",
            "2216@1:11");
        yield return Refused(
            "early error: arguments in a static block",
            "class A { static { arguments; } }",
            "2216@1:11");
        // (revised 2026-11-30, at SJL-15.3's window 1: the library reports EA0005, `arguments` in eval code whose
        // caller is a field initialiser, once for the unit, at its first reference, where the binder reported it at
        // no place once for each reference; part B's class F, row EA0005, its move from 0:0 and its list shrinking to
        // the library's one diagnostic, as the owner's answers 25 and 29 and bundle sjl-15-001's revisions of
        // 2026-11-30 read. The first row was named "early error: arguments in eval code in a field initialiser, once
        // for each reference" and read "2216@0:0 2216@0:0"; the second read "2216@0:0".)
        yield return Refused(
            "early error: arguments in eval code in a field initialiser, once, at the first reference",
            "arguments; arguments;",
            "2216@1:1",
            inField);
        yield return Refused(
            "early error: arguments in eval code in a field initialiser, read and written, once",
            "arguments += 1;",
            "2216@1:1",
            inField);

        // a module's declaration, collision and export checks
        yield return RefusedModule(
            "early error: a name imported twice",
            "import { a } from 'lib'; import { a } from 'lib';",
            "2201@1:35");
        // (revised 2026-11-09, at SJL-13.3's step 1: the library reports the imported name a `var` redeclares
        // under its row's code, 2202, at the `var`'s name, 1:30, where the binder's Declares reported 2201 at no
        // place, the mapping's split of row EE0169, part B's class R2; and it reports a module's conflicting
        // function or `var` at the later declaration's name, 1:26 and 1:17, where JsParser reported the
        // declaration at 1:17 and the `var` at 1:8, with the same codes, class N, kind (place). The rows read
        // "2201@0:0", "2201@1:17" and "2202@1:8".)
        yield return RefusedModule(
            "early error: a name imported and declared",
            "import { a } from 'lib'; var a;",
            "2202@1:30");
        yield return RefusedModule(
            "early error: a function declared twice in a module",
            "function f() {} function f() {}",
            "2201@1:26");
        yield return RefusedModule(
            "early error: a var and a function of one name in a module",
            "var f; function f() {}",
            "2202@1:17");
        yield return RefusedModule(
            "early error: a name exported twice",
            "var a; export { a }; export { a };",
            "2402@1:31");
        yield return RefusedModule("early error: an export of no declared binding", "export { b };", "2403@1:10");
        // (added 2026-12-02, at SJL-15.3's window 1, after CI's source fuzz on PR #240: an export written with a `from`
        // clause is an indirect export whatever its specifier, the empty one included, so its local name need not be
        // declared (ExportedBindings of `export ExportFromClause FromClause` is empty) and the module is lowered with
        // the request `""` left for the host to resolve. The first row's source is the fuzz finding's mutant of J000574;
        // the base refused the first three with 2403 and the window's branch threw on them until this fix. The fourth,
        // `export *` from `""`, was lowered so at both.)
        yield return AcceptedModule(
            "no early error: an indirect export from the empty specifier, under an export name `in`",
            "export {a as in} from \"\";");
        yield return AcceptedModule(
            "no early error: an indirect export from the empty specifier",
            "export {a} from \"\";");
        yield return AcceptedModule(
            "no early error: a namespace re-export from the empty specifier",
            "export * as ns from \"\";");
        yield return AcceptedModule(
            "no early error: a star re-export from the empty specifier",
            "export * from \"\";");

        // the list: source order where the lowering reported the hoisted function first, the cap, and
        // one report for a finally block the lowering compiled twice
        // (revised 2026-11-30, at SJL-15.3's window 1: the library reports its first refusal of the model's early
        // errors alone, the first in source order, so a unit with several holds that one, and seventy reach no cap;
        // part B's class S7. The rows were named "early errors are in source order" and "early errors stop at 64",
        // and read "2207@1:1 2212@1:30" and sixty-four 2207s, "2207@1:1" to "2207@1:442", seven columns apart.)
        // (noted 2026-11-30, later, after review: the cap row's expected value read, verbatim,
        // "string.Join(" ", Enumerable.Range(0, 64).Select(i => "2207@1:" + (1 + (7 * i))))".)
        yield return Refused(
            "early errors: the first in source order is reported alone",
            "break; function f() { return super.x; }",
            "2207@1:1");
        yield return Refused(
            "early errors: seventy are reported as the first alone",
            string.Concat(Enumerable.Repeat("break; ", 70)),
            "2207@1:1");
        yield return Refused(
            "early error in a finally block is reported once",
            "try {} finally { break; }",
            "2207@1:18");

        // a unit the binder refuses is not lowered: the lowering's ceiling on parameters (2301) is not met
        var wide = "function f(" + string.Join(", ", Enumerable.Range(0, 256).Select(i => "p" + i)) + ") {} ";
        yield return Refused("early error skips the lowering", wide + "break;", "2207@1:" + (wide.Length + 1));

        // code the lowering never lowers is walked silently: a sloppy evaluated program's function
        // that a later one of the same name overrides is never compiled, so its early error is none
        // and the program stays accepted
        // (revised 2026-11-30, at SJL-15.3's window 1: the library checks every function declaration, an overridden
        // one included, so the `super` of its body is refused, clause 15.2.1's "It is a Syntax Error if FunctionBody
        // Contains SuperProperty is true."; part B's class F, row EE0075, as the owner's answer 26 and bundle
        // sjl-15-001's second revision of 2026-11-30 read. The row was named "early error in an overridden function of
        // sloppy eval code is not reported" and was an Accepted row: "expected the compilation to produce bytes with
        // no diagnostic". The comment above is left as written.)
        yield return Refused(
            "early error in an overridden function of sloppy eval code is reported",
            "function f() { return super.x; } function f() {}",
            "2212@1:23",
            EvalFlags.None);

        // and what a construct the binder refuses holds is walked, as every refused construct is: the
        // value of a `return` in a static block, which the lowering lowered nothing of after its 2207,
        // is reported after it now that the 2207 is the binder's
        // (revised 2026-11-09, at SJL-13.3's step 1: the library refuses the `return` at the parse and stops
        // there, so the pattern's refusal after it is not reported; part B's classes S7 and S3. The row was
        // named "early error in a static block's return value is reported after the 2207" and read
        // "2219@1:20 2215@1:27".)
        yield return Refused(
            "early error in a static block's return value is not reported after the 2219",
            "class A { static { return /(/; } }",
            "2219@1:20");
    }

    /// <summary>
    /// One row: the script - eval code when <paramref name="evaluated"/> names its caller - compiles
    /// to bytes with no diagnostic at all.
    /// </summary>
    private static (string, bool, string) Accepted(string name, string source, EvalFlags? evaluated = null)
    {
        var compiled = JsCompiler.Compile([
            new JsScriptUnit(
                "main",
                source,
                evaluated is { } flags ? SliceParseOptions.Eval(flags) : SliceParseOptions.Script),
        ]);

        var answer = string.Join(" ", compiled.Diagnostics.Select(d => (int)d.Code + "@" + d.Line + ":" + d.Column));

        return (
            name,
            compiled.Succeeded && compiled.Artifact is not null && compiled.Diagnostics.Count == 0,
            $"expected the compilation to produce bytes with no diagnostic, and it reported `{answer}`" +
                (compiled.Artifact is null ? " with no bytes" : string.Empty));
    }

    /// <summary>
    /// One row: the script - eval code when <paramref name="evaluated"/> names its caller - is refused
    /// with exactly these diagnostics, each <c>code@line:column</c> in the order reported, and no bytes.
    /// </summary>
    private static (string, bool, string) Refused(
        string name,
        string source,
        string expected,
        EvalFlags? evaluated = null) =>
        Refused(
            name,
            JsCompiler.Compile([
                new JsScriptUnit(
                    "main",
                    source,
                    evaluated is { } flags ? SliceParseOptions.Eval(flags) : SliceParseOptions.Script),
            ]),
            expected);

    /// <summary>One row as a script's is, for a module importing a library.</summary>
    private static (string, bool, string) RefusedModule(string name, string source, string expected) =>
        Refused(
            name,
            JsCompiler.Compile(
                [],
                [
                    new JsModuleUnit("lib", "export var a = 1;", SliceParseOptions.Module),
                    new JsModuleUnit("main", source, SliceParseOptions.Module, [new JsResolvedRequest("lib", "lib")]),
                ]),
            expected);

    /// <summary>
    /// One row as a script's <see cref="Accepted"/> is, for a module compiled beside a library: it compiles to bytes
    /// with no diagnostic at all, and without throwing.
    /// <i>(Revised 2026-12-05, at SJL-15.4's window 2, reading PR-W2-10; a comment only: it read "for a module
    /// importing a library". The four rows that use it request <c>""</c> alone and import nothing; the library unit
    /// and its resolved request are compiled beside each, unused.)</i>
    /// </summary>
    private static (string, bool, string) AcceptedModule(string name, string source)
    {
        JsCompilation compiled;

        try
        {
            compiled = JsCompiler.Compile(
                [],
                [
                    new JsModuleUnit("lib", "export var a = 1;", SliceParseOptions.Module),
                    new JsModuleUnit("main", source, SliceParseOptions.Module, [new JsResolvedRequest("lib", "lib")]),
                ]);
        }
        catch (System.InvalidOperationException failure)
        {
            return (name, false, "expected the compilation to produce bytes with no diagnostic, and it threw: " + failure.Message);
        }

        var answer = string.Join(" ", compiled.Diagnostics.Select(d => (int)d.Code + "@" + d.Line + ":" + d.Column));

        return (
            name,
            compiled.Succeeded && compiled.Artifact is not null && compiled.Diagnostics.Count == 0,
            $"expected the compilation to produce bytes with no diagnostic, and it reported `{answer}`" +
                (compiled.Artifact is null ? " with no bytes" : string.Empty));
    }

    /// <summary>Compares a compilation's refusal with what the row expects.</summary>
    private static (string, bool, string) Refused(string name, JsCompilation compiled, string expected)
    {
        var answer = string.Join(" ", compiled.Diagnostics.Select(d => (int)d.Code + "@" + d.Line + ":" + d.Column));

        if (compiled.Succeeded || compiled.Artifact is not null)
        {
            return (name, false, $"expected `{expected}` and the compilation produced bytes (`{answer}`)");
        }

        return (
            name,
            string.Equals(answer, expected, System.StringComparison.Ordinal),
            $"expected `{expected}` and the compilation reported `{answer}`");
    }

    /// <summary>One row: compile and run the program, and compare its completion value.</summary>
    private static (string, bool, string) Language(string name, string source, string expected)
    {
        using var runtime = Runtime();

        if (runtime is null)
        {
            return (name, false, "the runtime refused creation");
        }

        if (!TryRun(runtime, source, out var answer))
        {
            return (name, false, answer);
        }

        return (
            name,
            string.Equals(answer, expected, System.StringComparison.Ordinal),
            $"expected `{expected}` and the program answered `{answer}`");
    }

    /// <summary>Compiles, verifies, instantiates and invokes one script, answering its completion or why not.</summary>
    private static bool TryRun(VmRuntime runtime, string source, out string answer)
    {
        var compiled = JsCompiler.Compile([new JsScriptUnit("main", source, SliceParseOptions.Script)]);

        if (!compiled.Succeeded || compiled.Artifact is null)
        {
            answer = "the source was refused: " +
                (compiled.Diagnostics.Count == 0 ? "no diagnostic" : compiled.Diagnostics[0].ToString());

            return false;
        }

        var descriptor = new VmArtifactDescriptor(
            JavaScriptProfile.Id,
            Broiler.VM.Profile.JavaScript.Format.JsFormat.FormatVersion,
            JavaScriptProfile.WideManifest,
            default,
            VmCallerIdentity.FromCanonicalIdentity(Caller));

        var verified = runtime.Verify(in descriptor, compiled.Artifact, System.Threading.CancellationToken.None);

        if (!verified.TryGetArtifact(out var handle))
        {
            answer = $"verification: {verified.Outcome}/{verified.Reason}";
            return false;
        }

        using (handle)
        {
            var instantiated = runtime.Instantiate(handle, System.Threading.CancellationToken.None);

            if (!instantiated.TryGetInstance(out var instance))
            {
                answer = $"instantiation: {instantiated.Outcome}/{instantiated.Reason}";
                return false;
            }

            using (instance)
            {
                var request = new VmInvocationRequest(
                    new VmUtf8Text(System.Text.Encoding.UTF8.GetBytes("main")));

                var invoked = instance.Invoke(in request, System.Threading.CancellationToken.None);

                if (invoked.Outcome is not VmOutcome.Normal ||
                    !JavaScriptProfile.TryGetWideCompletion(in invoked, out var completion))
                {
                    answer = $"the run answered {invoked.Outcome}/{invoked.Reason}";
                    return false;
                }

                answer = completion.Value;
                return true;
            }
        }
    }

    /// <summary>A runtime over this profile with no capability registered.</summary>
    private static VmRuntime? Runtime()
    {
        var catalog = VmCatalog.CreateBuilder().Add(JavaScriptProfile.Descriptor).Build();
        var ceilings = ImmutableArray.CreateBuilder<VmCeilingSpec>();

        foreach (var dimension in VmBudgetDimensions.All)
        {
            ceilings.Add(dimension is VmBudgetDimension.LiveRuntimes
                ? VmCeilingSpec.AdoptParentRemaining(dimension)
                : VmCeilingSpec.AdoptProfileDefault(dimension));
        }

        var created = VmRuntime.Create(
            catalog,
            new VmRuntimeCreationOptions(
                aggregateBudget: null,
                ceilings: ceilings.ToImmutable(),
                maxSuspendedResidency: System.TimeSpan.FromMinutes(1),
                maxLiveSuspendedOperations: 1,
                guestLoadBounds: VmGuestLoadBoundsSpec.AdoptProfileMaxima,
                externalSuspension: VmExternalSuspensionMode.Disabled,
                capabilities: []));

        return created.TryGetRuntime(out var runtime) ? runtime : null;
    }
}
