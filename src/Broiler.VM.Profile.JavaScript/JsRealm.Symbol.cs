// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   26
// Annotated:        26/26
// Exempt:           22
// Human-reviewed:   0/26
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  3/10 max
// Unverified:       26
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.JavaScript;

/// <summary>
/// The <c>Symbol</c> intrinsic, the well-known Symbols, and the iteration protocol they carry.
/// </summary>
/// <remarks>
/// <para>
/// <b>A Symbol is here because a protocol needs a key nobody can forge.</b> Iteration, primitive
/// coercion and instance testing are all "read this member off the value and call it", and if the
/// member were a String key then any object with that property would be claiming to implement the
/// protocol — including one that happened to have a property of that name for its own reasons. A
/// Symbol is a key whose identity is the object, so only a program handed the Symbol can install it.
/// </para>
/// <para>
/// <b>The well-known Symbols and the <c>Symbol.for</c> registry are the engine's, not a realm's</b>
/// (<see cref="JsAgentSymbols"/>), because the specification makes both per-agent: every realm on
/// one engine answers the same <c>Symbol.iterator</c>, so an object built in one iterates in
/// another, and <c>Symbol.for</c> in any of them finds what another registered. Until 2026-10-04
/// both were per-realm, which nothing could observe while an instance held one realm (JSD-0030
/// SR-1, JSC-264).
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=60DD8D
// Broiler-Human:        PENDING
internal sealed partial class JsRealm
{
    /// <summary><c>Symbol.prototype</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=AA69B1
    // Broiler-Human:        PENDING
    internal JsObject SymbolPrototype { get; private set; } = null!;

    /// <summary>The Symbol every iterable answers its iterator factory under.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=457A66
    // Broiler-Human:        PENDING
    internal JsSymbol IteratorSymbol => agent.Iterator;

    /// <summary>The Symbol an asynchronous iterable would answer under.</summary>
    /// <remarks>
    /// It exists so that a program can test for it and find nothing installed, which is the truthful
    /// answer: this surface has no asynchronous iteration. A realm that omitted the Symbol entirely
    /// would make <c>Symbol.asyncIterator</c> a <c>TypeError</c> rather than a question.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=4EFB4B
    // Broiler-Human:        PENDING
    internal JsSymbol AsyncIteratorSymbol => agent.AsyncIterator;

    /// <summary>The Symbol <c>instanceof</c> consults before its ordinary behaviour.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=5FED81
    // Broiler-Human:        PENDING
    internal JsSymbol HasInstanceSymbol => agent.HasInstance;

    /// <summary>The Symbol <c>ToPrimitive</c> consults before <c>valueOf</c> and <c>toString</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=D568D8
    // Broiler-Human:        PENDING
    internal JsSymbol ToPrimitiveSymbol => agent.ToPrimitive;

    /// <summary>The Symbol <c>Object.prototype.toString</c> reads a class name from.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=CA87A3
    // Broiler-Human:        PENDING
    internal JsSymbol ToStringTagSymbol => agent.ToStringTag;

    /// <summary>The Symbol <c>Array.prototype.concat</c> consults about flattening.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=355756
    // Broiler-Human:        PENDING
    internal JsSymbol IsConcatSpreadableSymbol => agent.IsConcatSpreadable;

    /// <summary>The Symbol a built-in would read a derived constructor from.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=0FD3C3
    // Broiler-Human:        PENDING
    internal JsSymbol SpeciesSymbol => agent.Species;

    /// <summary>The Symbol <c>with</c> would read a blocklist from.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=A7BC66
    // Broiler-Human:        PENDING
    internal JsSymbol UnscopablesSymbol => agent.Unscopables;

    /// <summary>The Symbol a synchronous disposer is registered under.</summary>
    /// <remarks>
    /// <c>DisposableStack.prototype.use</c> reads it when a resource is registered, not when the
    /// stack is disposed, so a program that replaces the member afterwards does not change what
    /// runs. It is the agent's, like every other well-known Symbol here (<see cref="JsAgentSymbols"/>).
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=99AED0
    // Broiler-Human:        PENDING
    internal JsSymbol DisposeSymbol => agent.Dispose;

    /// <summary>The Symbol an asynchronous disposer is registered under.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=0EFCEA
    // Broiler-Human:        PENDING
    internal JsSymbol AsyncDisposeSymbol => agent.AsyncDispose;

    /// <summary>The four Symbols the String methods would dispatch a pattern object through.</summary>
    /// <remarks>
    /// They exist and nothing installs them. <c>String.prototype.match</c> and its three siblings
    /// here read a RegExp directly rather than dispatching, which is the divergence
    /// <c>JsRealm.RegExp.cs</c>'s header records; the Symbols are minted anyway so that a program
    /// testing for them gets <c>undefined</c> rather than a <c>TypeError</c> on <c>Symbol.match</c>.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=499D0E
    // Broiler-Human:        PENDING
    internal JsSymbol MatchSymbol => agent.Match;

    /// <summary>The Symbol <c>String.prototype.replace</c> would dispatch through.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=CD8E74
    // Broiler-Human:        PENDING
    internal JsSymbol ReplaceSymbol => agent.Replace;

    /// <summary>The Symbol <c>String.prototype.search</c> would dispatch through.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=D0BD10
    // Broiler-Human:        PENDING
    internal JsSymbol SearchSymbol => agent.Search;

    /// <summary>The Symbol <c>String.prototype.split</c> would dispatch through.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=FF2A61
    // Broiler-Human:        PENDING
    internal JsSymbol SplitSymbol => agent.Split;

    /// <summary>The Symbol <c>String.prototype.matchAll</c> dispatches through.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=89B188
    // Broiler-Human:        PENDING
    internal JsSymbol MatchAllSymbol => agent.MatchAll;

    /// <summary>The prototype every built-in iterator this realm makes inherits from.</summary>
    /// <remarks>
    /// It carries the one member <c>%IteratorPrototype%</c> has to have: a
    /// <c>[Symbol.iterator]</c> answering itself, so that an iterator is also an iterable and
    /// <c>for (const x of someArray.values())</c> works.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=56785C
    // Broiler-Human:        PENDING
    internal JsObject IteratorPrototype { get; private set; } = null!;

    /// <summary>The agent's Symbols this realm answers, the same object for every realm on one engine.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=90D7EE
    // Broiler-Human:        PENDING
    private readonly JsAgentSymbols agent;

    /// <summary>Builds the <c>Symbol</c> intrinsic and the iterators the realm's own types need.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=55C15C
    // Broiler-Human:        PENDING
    private void SetupSymbol()
    {
        SymbolPrototype = new JsObject(ObjectPrototype, "Symbol");
        IteratorPrototype = new JsObject(ObjectPrototype);

        var constructor = Constructor(
            "Symbol",
            0,
            SymbolPrototype,
            static (engine, thisValue, arguments) =>
            {
                _ = thisValue;

                if (arguments.Length == 0 || arguments[0].Type == JsType.Undefined)
                {
                    return JsValue.Symbol(new JsSymbol(string.Empty, described: false));
                }

                return JsValue.Symbol(
                    new JsSymbol(engine.ToStringValue(arguments[0]), described: true));
            },

            // `new Symbol()` IS A TYPE ERROR, and the language is deliberate about it: a Symbol
            // object would be truthy, would compare by reference under `==`, and would be usable as
            // a key that is not the Symbol it wraps. The constructor exists so `Symbol.iterator`
            // has somewhere to live, and refuses to construct.
            static (engine, thisValue, arguments) =>
                engine.ThrowTypeError("Symbol is not a constructor"));

        constructor.DefineFrozen("iterator", JsValue.Symbol(IteratorSymbol));
        constructor.DefineFrozen("asyncIterator", JsValue.Symbol(AsyncIteratorSymbol));
        constructor.DefineFrozen("hasInstance", JsValue.Symbol(HasInstanceSymbol));
        constructor.DefineFrozen("toPrimitive", JsValue.Symbol(ToPrimitiveSymbol));
        constructor.DefineFrozen("toStringTag", JsValue.Symbol(ToStringTagSymbol));
        constructor.DefineFrozen("isConcatSpreadable", JsValue.Symbol(IsConcatSpreadableSymbol));
        constructor.DefineFrozen("species", JsValue.Symbol(SpeciesSymbol));
        constructor.DefineFrozen("unscopables", JsValue.Symbol(UnscopablesSymbol));
        constructor.DefineFrozen("match", JsValue.Symbol(MatchSymbol));
        constructor.DefineFrozen("replace", JsValue.Symbol(ReplaceSymbol));
        constructor.DefineFrozen("search", JsValue.Symbol(SearchSymbol));
        constructor.DefineFrozen("split", JsValue.Symbol(SplitSymbol));
        constructor.DefineFrozen("matchAll", JsValue.Symbol(MatchAllSymbol));
        constructor.DefineFrozen("dispose", JsValue.Symbol(DisposeSymbol));
        constructor.DefineFrozen("asyncDispose", JsValue.Symbol(AsyncDisposeSymbol));

        Method(constructor, "for", 1, static (engine, thisValue, arguments) =>
        {
            _ = thisValue;
            var key = engine.ToStringValue(SymbolArgument(arguments, 0));
            var registry = engine.Symbols.Registry;

            if (!registry.TryGetValue(key, out var found))
            {
                found = new JsSymbol(key, described: true) { IsRegistered = true };
                registry[key] = found;
            }

            return JsValue.Symbol(found);
        });

        Method(constructor, "keyFor", 1, static (engine, thisValue, arguments) =>
        {
            _ = thisValue;
            var value = SymbolArgument(arguments, 0);

            if (!value.IsSymbol)
            {
                return engine.ThrowTypeError("Symbol.keyFor requires a Symbol");
            }

            foreach (var (key, candidate) in engine.Symbols.Registry)
            {
                if (ReferenceEquals(candidate, value.AsSymbol()))
                {
                    return JsValue.String(key);
                }
            }

            return JsValue.Undefined;
        });

        Method(SymbolPrototype, "toString", 0, static (engine, thisValue, arguments) =>
        {
            _ = arguments;
            return JsValue.String(SymbolOfThis(engine, thisValue, "toString").Rendered);
        });

        Method(SymbolPrototype, "valueOf", 0, static (engine, thisValue, arguments) =>
        {
            _ = arguments;
            return JsValue.Symbol(SymbolOfThis(engine, thisValue, "valueOf"));
        });

        SymbolPrototype.SetOwnProperty(
            "description",
            JsProperty.Accessor(
                Native("get description", 0, static (engine, thisValue, arguments) =>
                {
                    _ = arguments;
                    var symbol = SymbolOfThis(engine, thisValue, "description");
                    return symbol.Described ? JsValue.String(symbol.Description) : JsValue.Undefined;
                }),
                null,
                JsPropertyAttributes.Configurable));

        SymbolPrototype.SetOwnSymbol(
            ToStringTagSymbol,
            JsProperty.Data(JsValue.String("Symbol"), JsPropertyAttributes.Configurable));

        // A Symbol REFUSES to become a String or a Number however it is asked, and this is the hook
        // that makes `symbol + ""` a TypeError rather than a concatenation.
        SymbolPrototype.SetOwnSymbol(
            ToPrimitiveSymbol,
            JsProperty.Data(
                JsValue.Object(Native("[Symbol.toPrimitive]", 1, static (engine, thisValue, arguments) =>
                {
                    _ = arguments;
                    return JsValue.Symbol(SymbolOfThis(engine, thisValue, "[Symbol.toPrimitive]"));
                })),
                JsPropertyAttributes.Configurable));

        // `%Iterator.prototype%` HAS NO `next` OF ITS OWN, and it used to carry one that threw. The
        // specification gives it none: every built-in iterator's `next` lives on its kind's own
        // prototype, below, and an object a program builds on `Iterator.prototype` supplies its
        // own. A throwing `next` here would have answered `"next" in Iterator.prototype` wrongly
        // and turned a helper's missing-`next` TypeError into a different one.
        SetupIteratorKinds();

        IteratorPrototype.SetOwnSymbol(
            IteratorSymbol,
            JsProperty.Data(
                JsValue.Object(Native("[Symbol.iterator]", 0, static (engine, thisValue, arguments) =>
                {
                    _ = engine;
                    _ = arguments;
                    return thisValue;
                })),
                JsPropertyAttributes.BuiltIn));

        SetupIterators();
        SetupDatePrimitive();
    }

    /// <summary>
    /// Installs <c>Date.prototype[Symbol.toPrimitive]</c>, which is what makes a Date add as text.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>A Date is the only object in the language whose DEFAULT hint means "string".</b>
    /// <c>date + ""</c> and <c>"" + date</c> use hint <c>"default"</c>, and ordinary
    /// <c>OrdinaryToPrimitive</c> answers that hint with <c>valueOf</c> — so without this a Date
    /// concatenated with a string produced its epoch MILLISECONDS, a number that looks like an
    /// answer and is not the one every program expects. <c>date - 0</c> keeps the number, because
    /// subtraction asks with hint <c>"number"</c>.
    /// </para>
    /// <para>
    /// <b>It is here rather than in the Date setup because the realm builds Date before it has a
    /// Symbol to key this with</b>, which is the same join the collection iterators are in.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5BED82
    // Broiler-Human:        PENDING
    private void SetupDatePrimitive() =>
        DatePrototype.SetOwnSymbol(
            ToPrimitiveSymbol,
            JsProperty.Data(
                JsValue.Object(Native("[Symbol.toPrimitive]", 1, static (engine, thisValue, arguments) =>
                {
                    if (!thisValue.IsObject)
                    {
                        return engine.ThrowTypeError(
                            "Date.prototype[Symbol.toPrimitive] is not generic");
                    }

                    // The hint is compared as it is, never converted: a String wrapper or an object
                    // whose `toString` answers "number" is not a hint (JSC-252).
                    var hint = arguments.Length > 0 && arguments[0].IsString
                        ? arguments[0].AsString()
                        : string.Empty;

                    return hint switch
                    {
                        "number" => engine.OrdinaryToPrimitive(thisValue, "number"),
                        "string" or "default" => engine.OrdinaryToPrimitive(thisValue, "string"),
                        _ => engine.ThrowTypeError("the hint must be one of default, number and string"),
                    };
                })),
                JsPropertyAttributes.Configurable));

    /// <summary>Installs <c>[Symbol.iterator]</c> on the types this realm can iterate.</summary>
    /// <remarks>
    /// <b>Every one of these is a walk over a snapshot-free live view</b>, because that is what the
    /// language says: an array grown during iteration is iterated further, and one shortened during
    /// iteration stops early. Copying the elements first would be easier and would be a different
    /// program.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=F0BEE1
    // Broiler-Human:        PENDING
    private void SetupIterators()
    {
        // EACH OF THE THREE BEGINS WITH ToObject (ES2026 Array.prototype.entries, keys and values;
        // since 2026-09-22, JSeal VM-FIX-J): a nullish receiver is a TypeError when the method is
        // called, not an iterator whose first step fails, and a primitive is iterated as its
        // wrapper.
        var arrayValues = Native("values", 0, static (engine, thisValue, arguments) =>
        {
            _ = arguments;
            var target = JsValue.Object(engine.ToObject(thisValue));
            return JsValue.Object(engine.Realm.CreateIndexedIterator(target, IndexedIteratorKind.Value));
        });

        ArrayPrototype.SetOwnProperty(
            "values",
            JsProperty.Data(JsValue.Object(arrayValues), JsPropertyAttributes.BuiltIn));

        Method(ArrayPrototype, "keys", 0, static (engine, thisValue, arguments) =>
        {
            _ = arguments;
            var target = JsValue.Object(engine.ToObject(thisValue));
            return JsValue.Object(engine.Realm.CreateIndexedIterator(target, IndexedIteratorKind.Key));
        });

        Method(ArrayPrototype, "entries", 0, static (engine, thisValue, arguments) =>
        {
            _ = arguments;
            var target = JsValue.Object(engine.ToObject(thisValue));
            return JsValue.Object(engine.Realm.CreateIndexedIterator(target, IndexedIteratorKind.Entry));
        });

        ArrayPrototype.SetOwnSymbol(
            IteratorSymbol, JsProperty.Data(JsValue.Object(arrayValues), JsPropertyAttributes.BuiltIn));

        // ONE FUNCTION OBJECT UNDER BOTH KEYS AND IN THE FIELD, because
        // `Array.prototype.values === Array.prototype[Symbol.iterator]` is a fact programs test
        // for, and because an `arguments` object is given this same intrinsic rather than whatever
        // `Array.prototype` happens to carry when it is built.
        arrayIterator = JsValue.Object(arrayValues);

        // A STRING ITERATES BY CODE POINT AND NOT BY CODE UNIT, which is the one place the language
        // treats a surrogate pair as one thing. Every index this profile exposes elsewhere is a code
        // unit, so this is a deliberate difference rather than an inconsistency.
        StringPrototype.SetOwnSymbol(
            IteratorSymbol,
            JsProperty.Data(
                JsValue.Object(Native("[Symbol.iterator]", 0, static (engine, thisValue, arguments) =>
                {
                    _ = arguments;

                    if (thisValue.IsNullish)
                    {
                        return engine.ThrowTypeError("String.prototype[Symbol.iterator] called on null or undefined");
                    }

                    return JsValue.Object(
                        engine.Realm.CreateStringIterator(engine.ToStringValue(thisValue)));
                })),
                JsPropertyAttributes.BuiltIn));
    }

    /// <summary>What an indexed iterator yields.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=E0FCFF
    // Broiler-Human:        PENDING
    internal enum IndexedIteratorKind
    {
        /// <summary>The index.</summary>
        Key = 0,

        /// <summary>The element.</summary>
        Value = 1,

        /// <summary>A two-element Array of the index and the element.</summary>
        Entry = 2,
    }

    /// <summary>Builds an iterator over anything with a <c>length</c> and indexed properties, which begins at an index.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=899C69
    // Broiler-Human:        PENDING
    internal JsBuiltinIterator CreateIndexedIterator(JsValue target, IndexedIteratorKind kind, uint from = 0)
    {
        var at = from;

        // THE STEP IS THE WHOLE OF WHAT DIFFERS BETWEEN KINDS; `next` itself is
        // `%ArrayIteratorPrototype%.next`, shared, and the brand check, the latch and the result
        // object are its. The length is read afresh at every step, so an array grown during
        // iteration is iterated further - until the first step that finds it exhausted, after
        // which the latch holds whatever is pushed later.
        return new JsBuiltinIterator(ArrayIteratorPrototype, "Array Iterator", engine =>
        {
            // A TYPED ARRAY IS MEASURED THROUGH ITS BUFFER, NOT ITS `length` PROPERTY, and a view
            // that is detached or out of bounds at a step is a TypeError at that step
            // (%ArrayIteratorPrototype%.next, since 2026-09-21, JSeal F06): ending the iteration
            // quietly would make a buffer shrunk under a `for...of` look like one that ended.
            double length;

            if (target.AsObjectOrNull() is JsTypedArray view)
            {
                if (view.IsOutOfBounds)
                {
                    throw engine.Error(
                        "TypeError", "Cannot iterate a typed array that is detached or out of bounds");
                }

                length = view.Length;
            }
            else
            {
                // `LengthOfArrayLike`, which is `ToLength`: a fractional length is truncated, so
                // `{ length: 2.7 }` yields two elements and not three (JSeal VM-FIX-J).
                length = ArrayLengthOf(engine, target);
            }

            if (at >= length)
            {
                return (false, JsValue.Undefined);
            }

            var index = at++;

            // A KEY ITERATOR NEVER READS THE ELEMENT: the specification's step yields the index
            // alone for `keys`, so a getter at that index is not run.
            if (kind is IndexedIteratorKind.Key)
            {
                return (true, JsValue.Number(index));
            }

            var element = engine.GetIndexed(target, JsValue.Number(index));

            return (
                true,
                kind is IndexedIteratorKind.Value
                    ? element
                    : JsValue.Object(engine.Realm.NewArray([JsValue.Number(index), element])));
        });
    }

    /// <summary>Builds an iterator over a String's code points.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=F049A7
    // Broiler-Human:        PENDING
    internal JsObject CreateStringIterator(string text)
    {
        var at = 0;

        return new JsBuiltinIterator(StringIteratorPrototype, "String Iterator", engine =>
        {
            if (at >= text.Length)
            {
                return (false, JsValue.Undefined);
            }

            // The shared CodePointAt: a pair is one step of two units, any other unit one of one.
            var width = Broiler.ECMAScript.Text.Utf16.CodePointAt(text, at).CodeUnitCount;

            var slice = text.Substring(at, width);
            at += width;
            engine.Charge(1);
            return (true, JsValue.String(slice));
        });
    }

    /// <summary>Builds an iterator over a list this realm already has in hand.</summary>
    /// <remarks>
    /// <para>
    /// Used by the keyed collections, whose entries are a list the object owns rather than indexed
    /// properties. The list is the live one, so an entry added while iterating is reached.
    /// </para>
    /// <para>
    /// <b>THE READER SAYS WHERE THE CURSOR LANDS, and it has to.</b> This held the cursor and
    /// stepped it by one per call, which is right only if every position holds an entry. A table
    /// with a deleted entry in it does not: its reader walks past the tombstone to the next live
    /// slot, and a cursor stepped by one then re-read the slot the reader had already answered with
    /// — so a Map with one deleted entry yielded its last entry TWICE and a `for … of` over it saw
    /// one more element than the collection's own `size`.
    /// </para>
    /// <para>
    /// <b>Exhaustion is latched.</b> The language retires the iterator when it runs out — it drops
    /// the reference to what it was iterating — so an entry appended after that is not reached, and
    /// a cursor that merely sat at the end would have reached it. The latch is now the shared
    /// <c>next</c>'s, on <see cref="JsBuiltinIterator"/>, so every kind holds it alike.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=A21613
    // Broiler-Human:        PENDING
    internal JsObject CreateListIterator(
        string tag, System.Func<int, (bool Found, JsValue Value, int Next)> read)
    {
        var at = 0;

        return new JsBuiltinIterator(IteratorKindPrototype(tag), tag, engine =>
        {
            engine.Charge(1);
            (var found, var value, at) = read(at);
            return (found, value);
        });
    }

    /// <summary>Reads one argument, or <c>undefined</c> when the caller omitted it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=D2AB4A
    // Broiler-Human:        PENDING
    private static JsValue SymbolArgument(JsValue[] arguments, int at) =>
        at < arguments.Length ? arguments[at] : JsValue.Undefined;

    /// <summary>The specification's <c>thisSymbolValue</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=031483
    // Broiler-Human:        PENDING
    private static JsSymbol SymbolOfThis(JsEngine engine, JsValue value, string method)
    {
        if (value.IsSymbol)
        {
            return value.AsSymbol();
        }

        if (value.IsObject && value.AsObject() is JsPrimitiveWrapper wrapper && wrapper.Primitive.IsSymbol)
        {
            return wrapper.Primitive.AsSymbol();
        }

        throw engine.Error(
            "TypeError", "Symbol.prototype." + method + " requires that 'this' be a Symbol");
    }
}

/// <summary>
/// The Symbols the specification makes per-agent: the well-known Symbols and the registry
/// <c>Symbol.for</c> and <c>Symbol.keyFor</c> share (JSD-0030 D3, slice SR-1).
/// </summary>
/// <remarks>
/// <b>One per engine, made before its first realm</b>, and handed to every realm the engine builds,
/// so <c>Symbol.iterator</c> is one Symbol in all of them and a Symbol one realm registered is the one
/// another finds.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=EDEECA
// Broiler-Human:        PENDING
internal sealed class JsAgentSymbols
{
    /// <summary><c>Symbol.iterator</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D2E3DA
    // Broiler-Human:        PENDING
    internal readonly JsSymbol Iterator = new("Symbol.iterator", described: true);

    /// <summary><c>Symbol.asyncIterator</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=E31487
    // Broiler-Human:        PENDING
    internal readonly JsSymbol AsyncIterator = new("Symbol.asyncIterator", described: true);

    /// <summary><c>Symbol.hasInstance</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=19F6B4
    // Broiler-Human:        PENDING
    internal readonly JsSymbol HasInstance = new("Symbol.hasInstance", described: true);

    /// <summary><c>Symbol.toPrimitive</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=00E5C2
    // Broiler-Human:        PENDING
    internal readonly JsSymbol ToPrimitive = new("Symbol.toPrimitive", described: true);

    /// <summary><c>Symbol.toStringTag</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=CDC14E
    // Broiler-Human:        PENDING
    internal readonly JsSymbol ToStringTag = new("Symbol.toStringTag", described: true);

    /// <summary><c>Symbol.isConcatSpreadable</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=1921D8
    // Broiler-Human:        PENDING
    internal readonly JsSymbol IsConcatSpreadable = new("Symbol.isConcatSpreadable", described: true);

    /// <summary><c>Symbol.species</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=C18F76
    // Broiler-Human:        PENDING
    internal readonly JsSymbol Species = new("Symbol.species", described: true);

    /// <summary><c>Symbol.unscopables</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F878E3
    // Broiler-Human:        PENDING
    internal readonly JsSymbol Unscopables = new("Symbol.unscopables", described: true);

    /// <summary><c>Symbol.dispose</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=97AEF7
    // Broiler-Human:        PENDING
    internal readonly JsSymbol Dispose = new("Symbol.dispose", described: true);

    /// <summary><c>Symbol.asyncDispose</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D27B91
    // Broiler-Human:        PENDING
    internal readonly JsSymbol AsyncDispose = new("Symbol.asyncDispose", described: true);

    /// <summary><c>Symbol.match</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=2C75B4
    // Broiler-Human:        PENDING
    internal readonly JsSymbol Match = new("Symbol.match", described: true);

    /// <summary><c>Symbol.replace</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=DEC417
    // Broiler-Human:        PENDING
    internal readonly JsSymbol Replace = new("Symbol.replace", described: true);

    /// <summary><c>Symbol.search</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=77D1FC
    // Broiler-Human:        PENDING
    internal readonly JsSymbol Search = new("Symbol.search", described: true);

    /// <summary><c>Symbol.split</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=216BA0
    // Broiler-Human:        PENDING
    internal readonly JsSymbol Split = new("Symbol.split", described: true);

    /// <summary><c>Symbol.matchAll</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=EE3B42
    // Broiler-Human:        PENDING
    internal readonly JsSymbol MatchAll = new("Symbol.matchAll", described: true);

    /// <summary>The registry <c>Symbol.for</c> and <c>Symbol.keyFor</c> share, by key.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=DE0884
    // Broiler-Human:        PENDING
    internal readonly System.Collections.Generic.Dictionary<string, JsSymbol> Registry =
        new(System.StringComparer.Ordinal);
}
