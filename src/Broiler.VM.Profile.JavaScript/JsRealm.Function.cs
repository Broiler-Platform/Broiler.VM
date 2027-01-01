// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   9
// Annotated:        9/9
// Exempt:           3
// Human-reviewed:   0/9
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  2/10 max
// Unverified:       9
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using Broiler.ECMAScript.Numbers;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>
/// <c>Function.prototype</c> - <c>call</c>, <c>apply</c>, <c>bind</c> and <c>toString</c> - and the
/// <c>Function</c> constructor, which exists so <c>typeof Function</c> answers and refuses so the
/// manifest's "no guest-initiated load" declaration is true of the running engine and not only of
/// the descriptor.
/// </summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=60DD8D
// Broiler-Human:        PENDING
internal sealed partial class JsRealm
{
    /// <summary>What a call or a construction of <c>Function</c> is told, and why.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=ABA5F0
    // Broiler-Human:        PENDING
    private const string FunctionConstructorRefusal =
        "Function: this realm's composition did not admit broiler.javascript.dynamic, so no " +
        "source is turned into code at run time";

    /// <summary>The longest name of a bound function that is not charged or counted.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=41860F
    // Broiler-Human:        PENDING
    private const int BoundNameUncounted = 256;

    /// <summary>
    /// <c>Function.prototype[Symbol.hasInstance]</c>, which <c>instanceof</c> recognises so that the
    /// common case calls nothing.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=2017DA
    // Broiler-Human:        PENDING
    internal JsObject HasInstanceFunction { get; private set; } = null!;

    /// <summary>The getter every sloppy plain function's own <c>caller</c> is made from.</summary>
    /// <remarks>
    /// It answers the function that called the receiver's latest running call, when that is a
    /// sloppy plain function called directly, and <c>null</c> otherwise: when the receiver is not
    /// running, when its caller is strict, a built-in, a generator, an async function or global
    /// code, and when the receiver is not a sloppy plain function at all. Direct eval code is not a
    /// caller and is looked through.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=313981
    // Broiler-Human:        PENDING
    internal JsObject LegacyCallerGetter { get; private set; } = null!;

    /// <summary>The getter every sloppy plain function's own <c>arguments</c> is made from.</summary>
    /// <remarks>
    /// It answers an arguments object for the receiver's latest running call - mapped onto that
    /// call's parameters when its list is simple - and <c>null</c> when the receiver is not running.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=064589
    // Broiler-Human:        PENDING
    internal JsObject LegacyArgumentsGetter { get; private set; } = null!;

    /// <summary>Builds <c>Function.prototype</c>'s members and the refused <c>Function</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=DC9282
    // Broiler-Human:        PENDING
    private void SetupFunction()
    {
        var functionPrototype = FunctionPrototype;

        // `Function.prototype` IS ITSELF A FUNCTION, and it is the one whose own `length` is 0 and
        // whose own `name` is the empty string. Both are non-writable, non-enumerable and
        // configurable - which is exactly what a descriptor query reports for them in every
        // engine, and what makes `delete Function.prototype.name` succeed and an assignment to it
        // silently do nothing.
        functionPrototype.SetOwnProperty("length", JsProperty.Data(JsValue.Number(0), JsPropertyAttributes.Configurable));
        functionPrototype.SetOwnProperty("name", JsProperty.Data(JsValue.String(string.Empty), JsPropertyAttributes.Configurable));

        // THE TWO RESTRICTED PROPERTIES, WHICH EXIST IN ORDER TO REFUSE. `caller` and `arguments`
        // were how a function reached its caller's frame; the language removed them and put an
        // accessor pair in their place whose halves both throw, on `Function.prototype`, so that a
        // strict function READING one gets the refusal rather than `undefined`. Leaving them out
        // entirely answers `undefined`, which is not the same answer and is the one thirty-four
        // variants of the pinned suite look at.
        // Both halves of both are the realm's one %ThrowTypeError%, which an unmapped
        // `arguments` object's `callee` shares.
        var restricted = ThrowTypeErrorFunction;

        functionPrototype.SetOwnProperty("caller", JsProperty.Accessor(restricted, restricted, JsPropertyAttributes.Configurable));
        functionPrototype.SetOwnProperty("arguments", JsProperty.Accessor(restricted, restricted, JsPropertyAttributes.Configurable));

        Forwarding(functionPrototype, "call", 1, JsForwards.Listed, static (engine, thisValue, arguments) =>
            engine.Call(thisValue, ArgOfFunction(arguments, 0), FunctionTailArguments(engine, arguments, 1)));

        Forwarding(functionPrototype, "apply", 2, JsForwards.Gathered, static (engine, thisValue, arguments) =>
        {
            // THE CALLABILITY CHECK COMES BEFORE THE ARGUMENT LIST IS READ. Reading the list goes
            // through `length` and the index properties, either of which may be an accessor, and a
            // getter that runs before the receiver was rejected is an observable difference rather
            // than an internal one.
            _ = FunctionCallableReceiver(engine, thisValue, "apply");

            return engine.Call(
                thisValue,
                ArgOfFunction(arguments, 0),
                FunctionSpreadArguments(engine, ArgOfFunction(arguments, 1)));
        });

        Method(functionPrototype, "bind", 1, (engine, thisValue, arguments) =>
        {
            var target = FunctionCallableReceiver(engine, thisValue, "bind");
            var boundThis = ArgOfFunction(arguments, 0);
            var boundArguments = FunctionTailArguments(engine, arguments, 1);

            // THE BOUND FUNCTION'S ARITY IS THE TARGET'S MINUS WHAT WAS ALREADY SUPPLIED, floored
            // at zero. The target's `length` is read as a property rather than taken from the
            // function object, because a redefined `length` is what the specification reads and a
            // bound-of-a-bound has to see the first binding's answer. Only an OWN `length` counts,
            // and the answer is a Number, not an int: an infinite length stays infinite and one past
            // 2^31 is kept, where both were clamped until 2026-10-03 (JSC-249).
            var length = 0.0;

            if (target.HasOwnProperty("length"))
            {
                var declared = engine.GetProperty(thisValue, "length");

                if (declared.IsNumber)
                {
                    var number = declared.AsNumber();

                    length = double.IsPositiveInfinity(number)
                        ? double.PositiveInfinity
                        : Math.Max(0, IntegerConversions.ToIntegerOrInfinity(number) - boundArguments.Length);
                }
            }

            var arity = length >= int.MaxValue ? int.MaxValue : (int)length;

            var targetName = engine.GetProperty(thisValue, "name");
            var name = "bound " + (targetName.IsString ? targetName.AsString() : string.Empty);

            // A NAME GROWS WITH EVERY BINDING IT HAS BEEN THROUGH, and each function keeps its own. A
            // chain of a few hundred thousand held more than a machine has, and nothing counted any of
            // it (JSC-359). A name no longer than a function is large is not counted either: the
            // function is not.
            if (name.Length > BoundNameUncounted)
            {
                engine.ChargeText(name.Length);
                engine.Retain((ulong)name.Length * sizeof(char));
            }

            var bound = new JsBoundFunction(functionPrototype, target, boundThis, boundArguments)
            {
                FunctionName = name,
                DeclaredArity = arity,
            };

            bound.SetOwnProperty("length", JsProperty.Data(JsValue.Number(length), JsPropertyAttributes.Configurable));
            bound.SetOwnProperty("name", JsProperty.Data(JsValue.String(bound.FunctionName), JsPropertyAttributes.Configurable));

            return JsValue.Object(bound);
        });

        // `Function.prototype[Symbol.hasInstance]` IS `OrdinaryHasInstance`, AND NOTHING MAY CHANGE
        // IT (JSP-6, JSC-238). It is neither writable nor configurable, so a program cannot change
        // what `instanceof` means for every function in the realm by assigning to it - which,
        // absent, it could, since an assignment then created the property on the prototype every
        // function inherits from. A constructor's own `Symbol.hasInstance` still shadows it.
        var hasInstance = Native("[Symbol.hasInstance]", 1, static (engine, thisValue, arguments) =>
            JsValue.Boolean(engine.OrdinaryHasInstance(thisValue, ArgOfFunction(arguments, 0))));

        HasInstanceFunction = hasInstance;

        LegacyCallerGetter = Native("caller", 0, static (engine, thisValue, arguments) =>
            thisValue.IsObject && thisValue.AsObject() is JsScriptFunction { LegacyReflective: true } function
                ? engine.LegacyCaller(function)
                : JsValue.Null);

        LegacyArgumentsGetter = Native("arguments", 0, static (engine, thisValue, arguments) =>
            thisValue.IsObject && thisValue.AsObject() is JsScriptFunction { LegacyReflective: true } function
                ? engine.LegacyArguments(function)
                : JsValue.Null);

        functionPrototype.SetOwnSymbol(
            HasInstanceSymbol, JsProperty.Data(JsValue.Object(hasInstance), JsPropertyAttributes.None));

        Method(functionPrototype, "toString", 0, static (engine, thisValue, arguments) =>
        {
            var receiver = FunctionCallableReceiver(engine, thisValue, "toString");

            // A FUNCTION DEFINED FROM SOURCE RENDERS AS THAT SOURCE, cut from the text the artifact
            // carries in its source-text section (JSD-0037): the declaration, expression, method,
            // arrow or whole class it was parsed from, comments and all. Until 2026-10-04 no source
            // text was kept and every function rendered as a native one (JSC-259).
            if (receiver is JsScriptFunction script &&
                script.Program.SourceText is { } texts &&
                texts.TryGetValue(script.Unit, out var source))
            {
                return JsValue.String(source.Text.Substring(source.Start, source.Length));
            }

            // EVERYTHING ELSE RENDERS AS A NATIVE FUNCTION: a built-in, a bound function, a proxy,
            // and a function whose artifact dropped its source text.
            //
            // The rendering must still be a NativeFunction, whose name is a PropertyName with an
            // optional `get` or `set`. A private method's `#m` and a bound function's `bound f` are
            // not, so they render with no name, as the edition allows; until 2026-10-03 they
            // rendered with it (JSC-249).
            var name = receiver is JsFunction function ? function.FunctionName : string.Empty;
            return JsValue.String(
                "function " + (FunctionIsNativeName(name) ? name : string.Empty) + "() { [native code] }");
        });

        // THE CONSTRUCTOR EXISTS AND REFUSES. Omitting the binding would make `typeof Function`
        // answer "undefined", which is a different and untrue statement about the surface: the
        // intrinsic is there, the prototype hangs off it, and what this manifest declines is the
        // one thing it does - compiling a string into a function at run time.
        _ = Constructor(
            "Function",
            1,
            functionPrototype,
            static (engine, thisValue, arguments) => engine.ThrowTypeError(FunctionConstructorRefusal),
            static (engine, thisValue, arguments) => engine.ThrowTypeError(FunctionConstructorRefusal));
    }

    /// <summary>Reads one argument, or <c>undefined</c> when the caller omitted it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=664504
    // Broiler-Human:        PENDING
    private static JsValue ArgOfFunction(JsValue[] arguments, int at) =>
        at < arguments.Length ? arguments[at] : JsValue.Undefined;

    /// <summary>The receiver of a <c>Function.prototype</c> method, which has to be callable.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=731C9A
    // Broiler-Human:        PENDING
    private static JsObject FunctionCallableReceiver(JsEngine engine, JsValue value, string method)
    {
        var receiver = value.AsObjectOrNull();

        if (receiver is null || !receiver.IsCallable)
        {
            throw engine.Error("TypeError", "Function.prototype." + method + " called on a value that is not a function");
        }

        return receiver;
    }

    /// <summary>Copies the arguments from <paramref name="from"/> onward into a fresh list.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=11BA47
    // Broiler-Human:        PENDING
    private static JsValue[] FunctionTailArguments(JsEngine engine, JsValue[] arguments, int from)
    {
        if (arguments.Length <= from)
        {
            return [];
        }

        var count = arguments.Length - from;
        engine.Charge((ulong)count);
        var tail = new JsValue[count];
        Array.Copy(arguments, from, tail, 0, count);
        return tail;
    }

    /// <summary>The specification's <c>CreateListFromArrayLike</c>, as <c>apply</c> needs it.</summary>
    /// <remarks>
    /// An <c>arguments</c> object, an Array and a plain object with a <c>length</c> all arrive here
    /// and none is special-cased: the list is read through <c>length</c> and the index properties,
    /// which is the only reading that works for all three.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=5D3F8B
    // Broiler-Human:        PENDING
    internal static JsValue[] FunctionSpreadArguments(JsEngine engine, JsValue source)
    {
        if (source.IsNullish)
        {
            return [];
        }

        if (!source.IsObject)
        {
            throw engine.Error("TypeError", "Function.prototype.apply expects an array-like second argument");
        }

        // `LengthOfArrayLike`, WHICH IS `ToLength` AND NOT `ToUint32`. The two disagree on exactly
        // the lengths a guest can write: `-1` is an empty list and not four billion reads, and
        // 2**32 + 2 is a list too long to call with and not a list of two (JSC-236).
        var count = (double)IntegerConversions.ToLength(engine.ToNumber(engine.GetProperty(source, "length")));

        if (count == 0)
        {
            return [];
        }

        // THE CEILING `Reflect.apply` HAS, for the reason it has it: the specification's own is
        // 2**32 - 1, which no implementation can honour, and a list past this one gets the
        // `RangeError` rather than a spent heap.
        if (count > ReflectArgumentCeiling)
        {
            engine.ThrowRangeError("the argument list is longer than this profile admits");
        }

        // ONE FUEL UNIT PER ELEMENT, CHARGED AS THE LIST GROWS RATHER THAN ONCE UP FRONT, so a long
        // list under the ceiling is a spent allowance rather than an allocation made before
        // anything was paid for.
        var collected = new System.Collections.Generic.List<JsValue>(count < 1024 ? (int)count : 1024);

        for (var at = 0; at < count; at++)
        {
            engine.Charge(1);
            collected.Add(engine.GetIndexed(source, JsValue.Number(at)));
        }

        // The argument list is TRANSIENT: it lives for one call and is collected with it.
        // Reporting it as retained charged the LiveBytes CEILING, which is never released, so a
        // program calling `apply` in a loop reached a ceiling for memory it had already given
        // back - which the RayTrace benchmark did after printing its score. Transient allocation
        // is bounded by the fuel this call already charged.
        return [.. collected];
    }

    /// <summary>
    /// Whether <paramref name="name"/> can stand in a NativeFunction's name position: an identifier
    /// name or a bracketed one, after an optional <c>get</c> or <c>set</c>.
    /// </summary>
    /// <remarks>
    /// The identifier name is the language's: its first code point an IdentifierStartChar and every
    /// other an IdentifierPartChar, from the pinned Unicode 17.0.0 tables through the owner's
    /// <c>EcmaScriptLexical</c> (JSD-0074; milestone SJL-7.4). Until then it asked the platform's
    /// <c>char.IsLetter</c> and <c>char.GetUnicodeCategory</c> of each code unit (correspondence row
    /// I4); every native name is ASCII, so no answer moves.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=BBEA35
    // Broiler-Human:        PENDING
    private static bool FunctionIsNativeName(string name)
    {
        if (name.StartsWith("get ", StringComparison.Ordinal) ||
            name.StartsWith("set ", StringComparison.Ordinal))
        {
            name = name[4..];
        }

        if (name.Length == 0)
        {
            return true;
        }

        if (name[0] == '[')
        {
            return name[^1] == ']';
        }

        for (var at = 0; at < name.Length;)
        {
            var read = Broiler.ECMAScript.Text.Utf16.CodePointAt(name, at);

            if (!(at == 0 ? JsUnicode.Lexical.IsIdentifierStart(read.CodePoint) : JsUnicode.Lexical.IsIdentifierPart(read.CodePoint)))
            {
                return false;
            }

            at += read.CodeUnitCount;
        }

        return true;
    }
}
