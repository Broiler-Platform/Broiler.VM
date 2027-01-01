// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   27
// Annotated:        27/27
// Exempt:           30
// Human-reviewed:   0/27
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  3/10 max
// Unverified:       27
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>An enumerator over the property names <c>for…in</c> visits.</summary>
/// <remarks>
/// <para>
/// It is an object because the operand stack holds values and a value that is not a primitive is
/// an object. Guest code can never reach it: nothing puts it in a property and the two opcodes
/// that touch it are the only ones that accept it.
/// </para>
/// <para>
/// <b>It reads one object at a time, and asks for each name when it reaches it</b>, which is the
/// enumeration the specification's own <c>%ForInIteratorPrototype%.next</c> performs. A name deleted
/// before the loop reaches it is not visited, and one made non-enumerable is not visited either,
/// where a list collected whole at the start visited both (JSP-5, JSC-237). A name already visited,
/// or present lower in the chain, is not visited again; the prototype is read when the object above
/// it runs out, so a prototype swapped mid-loop is the one the loop goes on to.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=5A6690
// Broiler-Human:        PENDING
internal sealed class JsEnumerator : JsObject
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=14208A
    // Broiler-Human:        PENDING
    private readonly HashSet<string> visited = new(StringComparer.Ordinal);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=1FDE8E
    // Broiler-Human:        PENDING
    private JsObject? current;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=49A06B
    // Broiler-Human:        PENDING
    private List<string>? names;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=98C321
    // Broiler-Human:        PENDING
    private int at;

    /// <summary>Creates an enumerator that starts at <paramref name="start"/>, or visits nothing.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=F78D99
    // Broiler-Human:        PENDING
    internal JsEnumerator(JsObject? start) : base(null, "Enumerator") => current = start;

    /// <summary>Yields the next name, or answers that there is none.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=5D5530
    // Broiler-Human:        PENDING
    internal bool TryNext(out string key)
    {
        while (current is not null)
        {
            names ??= current.OwnPropertyNames();

            while (at < names.Count)
            {
                var name = names[at++];

                if (visited.Contains(name) || !current.TryGetOwnProperty(name, out var property))
                {
                    continue;
                }

                visited.Add(name);

                if (property.Enumerable)
                {
                    key = name;
                    return true;
                }
            }

            current = current.Prototype;
            names = null;
            at = 0;
        }

        key = string.Empty;
        return false;
    }
}

/// <summary>
/// One iterator record: the iterator the guest handed over, its <c>next</c>, and whether it is done.
/// </summary>
/// <remarks>
/// <para>
/// <b>It is an object for the same reason <see cref="JsEnumerator"/> is</b> - the operand stack
/// holds values - and guest code can never reach it, because nothing stores it in a property and
/// only the four <c>Iterate…</c> opcodes accept one.
/// </para>
/// <para>
/// <b>The done flag is the whole of why <c>IteratorClose</c> is safe to emit unconditionally.</b>
/// The specification says an iterator that has already reported completion, or whose <c>next</c>
/// threw, is not asked for its <c>return</c>; carrying that here rather than in the lowering means
/// a <c>break</c>, a rest element and an exhausted loop all emit the same instruction and the
/// record decides.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=87F67B
// Broiler-Human:        PENDING
internal sealed class JsIteratorRecord : JsObject
{
    /// <summary>Creates a record over an iterator object and the <c>next</c> read off it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=86A287
    // Broiler-Human:        PENDING
    internal JsIteratorRecord(JsValue iterator, JsValue next) : base(null, "Iterator")
    {
        this.iterator = iterator;
        Next = next;
    }

    /// <summary>
    /// Creates a record over an array whose iteration is its realm's own in both halves (<see cref="JsRealm.ArrayIterationIsIntrinsic"/>), by the <c>next</c> that realm made: a position in the array
    /// stands for the iterator, which nobody can tell from one before something asks for the object.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=417635
    // Broiler-Human:        PENDING
    internal JsIteratorRecord(JsArray array, JsValue next) : base(null, "Iterator")
    {
        Array = array;
        Next = next;
    }

    private JsValue iterator;

    /// <summary>The array that is iterated without an iterator, or null.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=93B7ED
    // Broiler-Human:        PENDING
    internal JsArray? Array { get; private set; }

    /// <summary>The index of the element the next step is about.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7CADCD
    // Broiler-Human:        PENDING
    internal uint At { get; set; }

    /// <summary>Whether a step has found the end, or thrown, after which the iterator answers that it is done whatever becomes of the array.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=EA1150
    // Broiler-Human:        PENDING
    internal bool Over { get; set; }

    /// <summary>The iterator object the guest's <c>[Symbol.iterator]</c> answered with, or the one that stands where the record does in its array, made when it is first asked for.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=ECC592
    // Broiler-Human:        PENDING
    internal JsValue Iterator
    {
        get
        {
            if (Array is { } array)
            {
                var made = ((JsNativeFunction)Next.AsObject()).Realm!.CreateIndexedIterator(JsValue.Object(array), JsRealm.IndexedIteratorKind.Value, At);

                if (Over)
                {
                    made.Step = null;
                }

                iterator = JsValue.Object(made);
                Array = null;
            }

            return iterator;
        }
    }

    /// <summary>
    /// The <c>next</c> method, read ONCE when the record was made.
    /// </summary>
    /// <remarks>
    /// The specification reads it once at <c>GetIterator</c> and calls that same function for every
    /// step, so an iterator that replaces its own <c>next</c> mid-loop does not change what the loop
    /// calls. Re-reading each turn is the obvious implementation and it is observably wrong.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=6ED865
    // Broiler-Human:        PENDING
    internal JsValue Next { get; }

    /// <summary>Whether this iterator has finished, or failed, and is owed no <c>return</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=08F038
    // Broiler-Human:        PENDING
    internal bool Done { get; set; }
}

/// <summary>
/// One realm: the global object, the intrinsics, and the factories the engine builds values with.
/// </summary>
/// <remarks>
/// <para>
/// <b>The intrinsics are built in dependency order and the order is load-bearing.</b>
/// <c>Object.prototype</c> is the root of every chain, <c>Function.prototype</c> is itself a
/// function whose prototype is <c>Object.prototype</c>, and every other prototype hangs off those
/// two. Building them in any other order produces objects whose chains end in nothing, and the
/// failure surfaces much later as a missing <c>toString</c>.
/// </para>
/// <para>
/// <b>A realm is per-instance.</b> Two instances over one verified handle each build their own,
/// which is what makes them unable to observe each other. It is also what makes the conformance
/// harness's "a fresh realm per test" requirement satisfiable without a new process.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=60DD8D
// Broiler-Human:        PENDING
internal sealed partial class JsRealm
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=3283F6
    // Broiler-Human:        PENDING
    private readonly JsEngine engine;

    /// <summary>
    /// The one <c>%Array.prototype.values%</c>, which <c>arguments</c> borrows.
    /// </summary>
    /// <remarks>
    /// <b>It is cached rather than read back off <c>Array.prototype</c></b>, because the
    /// specification gives an <c>arguments</c> object the INTRINSIC function: a guest that deletes
    /// or replaces <c>Array.prototype[Symbol.iterator]</c> does not thereby make its own
    /// <c>arguments</c> uniterable.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=460DFC
    // Broiler-Human:        PENDING
    private JsValue arrayIterator = JsValue.Undefined;

    // The one Symbol-keyed property of an `arguments` object, made with the first of them.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D90BA1
    // Broiler-Human:        PENDING
    private List<(JsSymbol Key, JsProperty Property)>? argumentsSymbols;

    /// <summary>Builds a realm on <paramref name="owner"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=83DC64
    // Broiler-Human:        PENDING
    internal JsRealm(JsEngine owner, bool shadow = false)
    {
        engine = owner;
        Shadow = shadow;
        agent = owner.Symbols;

        ObjectPrototype = new JsObject(null);
        FunctionPrototype = new JsNativeFunction(this, ObjectPrototype, string.Empty, 0, static (_, _, _) => JsValue.Undefined);

        ThrowTypeErrorFunction = CreateThrowTypeError();

        GlobalObject = new JsObject(ObjectPrototype, "global");

        ArrayPrototype = new JsArray(ObjectPrototype);
        StringPrototype = new JsPrimitiveWrapper(ObjectPrototype, "String", JsValue.String(string.Empty));
        NumberPrototype = new JsPrimitiveWrapper(ObjectPrototype, "Number", JsValue.Number(0));
        BooleanPrototype = new JsPrimitiveWrapper(ObjectPrototype, "Boolean", JsValue.False);

        // THESE THREE ARE ORDINARY OBJECTS, NOT INSTANCES (ES2026 20.5.3, 21.4.4, 22.2.6): none has
        // an [[ErrorData]], [[DateValue]] or [[RegExpMatcher]] slot, so `Object.prototype.toString`
        // reports each as `[object Object]` and a brand check refuses it. The String, Number and
        // Boolean prototypes above are the ones the language does make instances of their kind.
        ErrorPrototype = new JsObject(ObjectPrototype);
        DatePrototype = new JsObject(ObjectPrototype);
        RegExpPrototype = new JsObject(ObjectPrototype);

        SetupObject();
        SetupReflect();
        SetupProxy();
        SetupFunction();
        SetupArray();
        SetupString();
        SetupNumber();
        SetupBoolean();
        SetupError();
        SetupMath();
        SetupJson();
        SetupDate();
        SetupRegExp();

        // THE OPTIONAL SURFACES ARE BUILT BEFORE THE GLOBAL SETUP AND ONLY WHEN ADMITTED. A
        // composition that declined one has already had every artifact declaring it refused at
        // verification, so nothing that runs here can reach these names; building them anyway would
        // put a global on the object that no admitted program may use and that a `typeof` would
        // nonetheless find.
        if (owner.Admits(Format.JsSurfaces.Binary))
        {
            SetupBinary();

            // SHARED MEMORY IS BUILT ON THE BINARY SURFACE'S TYPES, and only where both were admitted.
            if (owner.Admits(Format.JsSurfaces.Shared))
            {
                SetupShared();
            }
        }

        if (owner.Admits(Format.JsSurfaces.Dynamic))
        {
            SetupDynamic();
        }

        if (owner.Admits(Format.JsSurfaces.BigInt))
        {
            SetupBigInt();
        }

        SetupSymbol();
        SetupCollections();
        SetupCollectionIterators();
        SetupIterator();
        SetupPromise();
        SetupGlobal();

        // LAST, BECAUSE IT READS `Function` BACK OFF THE GLOBAL. `%GeneratorFunction%` inherits
        // from the `Function` constructor the way the specification says it does, and that
        // constructor is published by SetupFunction into the global object above.
        SetupGenerator();

        // AFTER THE PROMISE AND THE ASYNC-ITERATOR INTRINSICS, because the asynchronous stack
        // settles through the first and `%AsyncIteratorPrototype%` is where one disposer goes.
        SetupDisposal();

        // A SHADOW REALM MAY MAKE SHADOW REALMS OF ITS OWN: it admits what its engine admits.
        if (owner.Admits(Format.JsSurfaces.ShadowRealm))
        {
            SetupShadowRealm();
        }

        // `Intl` IS BUILT FROM THE COMPOSITION'S DATA (JSD-0043): a descriptor admits the surface only
        // with it, so where the surface is admitted the tables are there.
        if (owner.Admits(Format.JsSurfaces.Intl) && owner.Intl is not null)
        {
            SetupIntl();

            // TEMPORAL AFTER INTL (JSD-0054): its time zones are Intl's data, and its Duration's
            // toLocaleString builds an Intl.DurationFormat.
            if (owner.Admits(Format.JsSurfaces.Temporal))
            {
                SetupTemporal();
            }
        }

        // EVERY CONSTRUCTOR BUILT FROM HERE ON IS NOT AN INTRINSIC: an embedder's, or one a guest
        // made, has no counterpart in another realm.
        built = true;
    }

    /// <summary>The constructors this realm built while it was being built, in the order it built them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=4E183A
    // Broiler-Human:        PENDING
    private readonly List<JsNativeFunction> intrinsicConstructors = [];

    /// <summary>Whether the realm's constructor has finished.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=E7F825
    // Broiler-Human:        PENDING
    private bool built;

    /// <summary>Records a constructor the realm is building, answering its ordinal, or -1 once built.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=005A08
    // Broiler-Human:        PENDING
    internal int NoteIntrinsicConstructor(JsNativeFunction constructor)
    {
        if (built)
        {
            return -1;
        }

        intrinsicConstructors.Add(constructor);
        return intrinsicConstructors.Count - 1;
    }

    /// <summary>
    /// This realm's counterpart of <paramref name="intrinsic"/>, a built-in constructor's
    /// <c>prototype</c> in <paramref name="source"/>: the specification's
    /// <c>realm.[[Intrinsics]].[[%X.prototype%]]</c> that <c>GetPrototypeFromConstructor</c> falls
    /// back on when <c>new.target</c> is another realm's and its <c>prototype</c> is not an object.
    /// </summary>
    /// <remarks>
    /// <b>Every realm on one engine builds the same constructors in the same order</b>, because they
    /// are built from the same surface set, so the ordinal of the constructor whose prototype
    /// <paramref name="intrinsic"/> is names its counterpart here; the name is checked as well, and
    /// an object that is no constructor's prototype answers itself.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=268ADB
    // Broiler-Human:        PENDING
    internal JsObject CounterpartOf(JsObject intrinsic, JsRealm source)
    {
        if (ReferenceEquals(source, this))
        {
            return intrinsic;
        }

        foreach (var constructor in source.intrinsicConstructors)
        {
            if (!PrototypeOf(constructor, out var prototype) || !ReferenceEquals(prototype, intrinsic))
            {
                continue;
            }

            var ordinal = constructor.IntrinsicOrdinal;

            return ordinal < intrinsicConstructors.Count &&
                intrinsicConstructors[ordinal].FunctionName == constructor.FunctionName &&
                PrototypeOf(intrinsicConstructors[ordinal], out var mine)
                    ? mine
                    : intrinsic;
        }

        return intrinsic;
    }

    /// <summary>A built-in constructor's own <c>prototype</c>, which no program can change.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5416D3
    // Broiler-Human:        PENDING
    private static bool PrototypeOf(JsNativeFunction constructor, out JsObject prototype)
    {
        if (constructor.TryGetOwnProperty("prototype", out var property) &&
            !property.IsAccessor && property.Value.IsObject)
        {
            prototype = property.Value.AsObject();
            return true;
        }

        prototype = null!;
        return false;
    }

    /// <summary>
    /// Whether this is a <c>ShadowRealm</c>'s realm, whose global holds nothing a host adds
    /// (JSD-0030 D7).
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=7CE197
    // Broiler-Human:        PENDING
    internal bool Shadow { get; }

    /// <summary>The realm's global object.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=962FD4
    // Broiler-Human:        PENDING
    internal JsObject GlobalObject { get; }

    /// <summary><c>Object.prototype</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=26D261
    // Broiler-Human:        PENDING
    internal JsObject ObjectPrototype { get; }

    /// <summary><c>Function.prototype</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=83CBFF
    // Broiler-Human:        PENDING
    internal JsObject FunctionPrototype { get; }

    /// <summary>
    /// The realm's one <c>%ThrowTypeError%</c>: both halves of every restricted accessor - an
    /// unmapped <c>arguments</c> object's <c>callee</c>, and <c>caller</c> and <c>arguments</c> on
    /// <c>Function.prototype</c>.
    /// </summary>
    /// <remarks>
    /// <b>It is one object and not one per property</b>, because the language makes it an intrinsic
    /// and a program can see the difference: the getter of one strict <c>arguments.callee</c> is
    /// the same function as the setter of another and as <c>Function.prototype.caller</c>'s.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=A1061D
    // Broiler-Human:        PENDING
    internal JsNativeFunction ThrowTypeErrorFunction { get; }

    /// <summary><c>%Array%</c>, which <c>ArraySpeciesCreate</c> recognises when another realm's code hands it over.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=662A0E
    // Broiler-Human:        PENDING
    internal JsNativeFunction? ArrayConstructor { get; private set; }

    /// <summary><c>Array.prototype</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=09FBFD
    // Broiler-Human:        PENDING
    internal JsObject ArrayPrototype { get; }

    /// <summary><c>String.prototype</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=2C71AA
    // Broiler-Human:        PENDING
    internal JsObject StringPrototype { get; }

    /// <summary><c>Number.prototype</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=6C2277
    // Broiler-Human:        PENDING
    internal JsObject NumberPrototype { get; }

    /// <summary><c>Boolean.prototype</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=49B304
    // Broiler-Human:        PENDING
    internal JsObject BooleanPrototype { get; }

    /// <summary><c>Error.prototype</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=B09800
    // Broiler-Human:        PENDING
    internal JsObject ErrorPrototype { get; }

    /// <summary><c>Date.prototype</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=21F6B6
    // Broiler-Human:        PENDING
    internal JsObject DatePrototype { get; }

    /// <summary><c>RegExp.prototype</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=E63611
    // Broiler-Human:        PENDING
    internal JsObject RegExpPrototype { get; }

    /// <summary>The Error constructors, by name, so a thrown intrinsic reaches its own identity.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=C935C7
    // Broiler-Human:        PENDING
    internal Dictionary<string, JsNativeFunction> ErrorConstructors { get; } =
        new(StringComparer.Ordinal);

    /// <summary>Installs <c>get [Symbol.species]</c>, which answers the receiver.</summary>
    /// <remarks>
    /// <para>
    /// <b>It is a getter and not a data property, and that is the point of it.</b> A subclass
    /// overrides it — <c>static get [Symbol.species]() { return Array; }</c> — to say what its
    /// methods should build, and a program reads it to find out. Absent, both of those are a
    /// <c>TypeError</c> about a member that should be there.
    /// </para>
    /// <para>
    /// <b>What this realm's built-ins do with the answer is nothing, and that is stated rather than
    /// implied.</b> <c>map</c>, <c>filter</c>, <c>slice</c> and their neighbours here build a result
    /// of the receiver's own kind rather than consulting the species of its constructor, which is a
    /// declared divergence *(the remarks in `JsRealm.Array.cs` and `JsRealm.Binary.cs` carry it)*.
    /// Installing the accessor makes the member readable and overridable; it does not claim the
    /// methods obey it.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=A44252
    // Broiler-Human:        PENDING
    internal void SpeciesGetter(JsObject constructor) =>
        constructor.SetOwnSymbol(
            SpeciesSymbol,
            JsProperty.Accessor(
                Native("get [Symbol.species]", 0, static (engine, thisValue, arguments) =>
                {
                    _ = engine;
                    _ = arguments;
                    return thisValue;
                }),
                null,
                JsPropertyAttributes.Configurable));

    /// <summary>Builds a built-in function object.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=4FBE33
    // Broiler-Human:        PENDING
    internal JsNativeFunction Native(string name, int arity, JsNativeBody body) =>
        new(this, FunctionPrototype, name, arity, body);

    /// <summary>Defines a built-in method on <paramref name="host"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=FF73D9
    // Broiler-Human:        PENDING
    internal void Method(JsObject host, string name, int arity, JsNativeBody body) =>
        host.SetOwnProperty(name, JsProperty.Data(JsValue.Object(Native(name, arity, body)), JsPropertyAttributes.Writable | JsPropertyAttributes.Configurable));

    /// <summary>Defines a built-in method that answers with an array it makes for its caller, or with something else.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=D014E2
    // Broiler-Human:        PENDING
    private void Making(JsObject host, string name, int arity, JsNativeBody body) =>
        host.SetOwnProperty(
            name,
            JsProperty.Data(JsValue.Object(new JsNativeFunction(this, FunctionPrototype, name, arity, body) { Makes = true }), JsPropertyAttributes.Writable | JsPropertyAttributes.Configurable));

    /// <summary>Defines a built-in method that calls the function it is called on.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=0752B7
    // Broiler-Human:        PENDING
    private void Forwarding(JsObject host, string name, int arity, JsForwards forwards, JsNativeBody body) =>
        host.SetOwnProperty(
            name,
            JsProperty.Data(
                JsValue.Object(new JsNativeFunction(this, FunctionPrototype, name, arity, body) { Forwards = forwards, Act = forwards == JsForwards.Listed ? Broiler.VM.Ubc.UbcCellAct.Forward : Broiler.VM.Ubc.UbcCellAct.HandOn }),
                JsPropertyAttributes.Writable | JsPropertyAttributes.Configurable));

    /// <summary>Defines a built-in method that keeps none of its arguments.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=185FA5
    // Broiler-Human:        PENDING
    internal void Direct(JsObject host, string name, int arity, JsDirectBody body, Broiler.VM.Ubc.UbcCellAct act = Broiler.VM.Ubc.UbcCellAct.None) =>
        host.SetOwnProperty(
            name,
            JsProperty.Data(JsValue.Object(new JsNativeFunction(this, FunctionPrototype, name, arity, body) { Act = act }), JsPropertyAttributes.Writable | JsPropertyAttributes.Configurable));

    /// <summary>Defines a built-in constructor on the global object and links its prototype.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=1C829F
    // Broiler-Human:        PENDING
    internal JsNativeFunction Constructor(string name, int arity, JsObject prototype, JsNativeBody call, JsNativeBody construct)
    {
        var function = new JsNativeFunction(this, FunctionPrototype, name, arity, call, construct);

        function.SetOwnProperty("prototype", JsProperty.Data(JsValue.Object(prototype), JsPropertyAttributes.None));
        prototype.SetOwnProperty("constructor", JsProperty.Data(JsValue.Object(function), JsPropertyAttributes.Writable | JsPropertyAttributes.Configurable));

        GlobalObject.SetOwnProperty(name, JsProperty.Data(JsValue.Object(function), JsPropertyAttributes.Writable | JsPropertyAttributes.Configurable));

        return function;
    }

    /// <summary>A fresh Array holding <paramref name="values"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=62F5B6
    // Broiler-Human:        PENDING
    internal JsArray NewArray(IEnumerable<JsValue> values)
    {
        var array = new JsArray(ArrayPrototype);

        foreach (var value in values)
        {
            array.Push(value);
        }

        return array;
    }

    /// <summary>An empty Array.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=127267
    // Broiler-Human:        PENDING
    internal JsArray NewArray() => new(ArrayPrototype);

    /// <summary>A fresh Error of the named intrinsic kind.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=C2B29B
    // Broiler-Human:        PENDING
    internal JsValue CreateError(string kind, string message)
    {
        var prototype = ErrorConstructors.TryGetValue(kind, out var constructor)
            ? engine.GetProperty(JsValue.Object(constructor), "prototype")
            : JsValue.Object(ErrorPrototype);

        var error = NewError(engine, prototype.IsObject ? prototype.AsObject() : ErrorPrototype);

        error.SetOwnProperty("message", JsProperty.Data(JsValue.String(message), JsPropertyAttributes.BuiltIn));

        return JsValue.Object(error);
    }

    /// <summary>Wraps a String primitive so a property access on it has an object to read.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=A29652
    // Broiler-Human:        PENDING
    internal JsObject WrapString(string value) =>
        new JsPrimitiveWrapper(StringPrototype, "String", JsValue.String(value));

    /// <summary>Builds <see cref="ThrowTypeErrorFunction"/>.</summary>
    /// <remarks>
    /// Its <c>length</c> and <c>name</c> are neither writable nor configurable and the function is
    /// not extensible, which is what the specification gives this one intrinsic and no other: a
    /// program that could redefine or extend it would be changing every restricted accessor at once.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=76049C
    // Broiler-Human:        PENDING
    private JsNativeFunction CreateThrowTypeError()
    {
        var thrower = Native(string.Empty, 0, static (engine, thisValue, arguments) =>
        {
            _ = thisValue;
            _ = arguments;

            return engine.ThrowTypeError(
                "'caller', 'callee', and 'arguments' properties may not be accessed on strict " +
                "mode functions or the arguments objects for calls to them");
        });

        thrower.SetOwnProperty("length", JsProperty.Data(JsValue.Number(0), JsPropertyAttributes.None));
        thrower.SetOwnProperty("name", JsProperty.Data(JsValue.String(string.Empty), JsPropertyAttributes.None));

        thrower.Extensible = false;
        return thrower;
    }

    /// <summary>Builds the <c>arguments</c> object of a frame.</summary>
    /// <param name="arguments">The actual arguments.</param>
    /// <param name="callee">The function the frame is running, when it has one.</param>
    /// <param name="maps">Whether the object is MAPPED: the function is sloppy-mode code with a simple parameter list.</param>
    /// <param name="parameters">
    /// The environment record that list is bound in. Only an object that maps an index asks for it, so a caller to whom it costs
    /// something leaves it out where there is no actual or no formal parameter.
    /// </param>
    /// <param name="parameterCount">How many formal parameters the simple list has.</param>
    /// <remarks>
    /// <b>The caller decides which of the two objects this is</b>, because only the caller knows
    /// the unit: the specification maps exactly the sloppy-mode functions whose parameter list is
    /// simple, and a strict function, an arrow (which has none) or a list with a default, a rest
    /// element or a pattern gets the unmapped object. The first <c>min(actuals, formals)</c>
    /// indices are mapped; an index past either count is an ordinary property from the start
    /// *(corrected: JSeal V05)*.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=55ED13
    // Broiler-Human:        PENDING
    internal JsObject CreateArguments(JsValue[] arguments, JsScriptFunction? callee, bool maps, JsEnvironment? parameters, int parameterCount)
    {
        var mappedArguments = maps
            ? new JsMappedArguments(
                ObjectPrototype, parameters, Math.Min(arguments.Length, parameterCount))
            : null;

        var value = mappedArguments ?? new JsObject(ObjectPrototype, "Arguments");

        for (var at = 0; at < arguments.Length; at++)
        {
            value.SetOwnProperty(JsNumberFormat.ToUintString((uint)at), JsProperty.Data(arguments[at], JsPropertyAttributes.Default));
        }

        value.SetOwnProperty("length", JsProperty.Data(JsValue.Number(arguments.Length), JsPropertyAttributes.BuiltIn));

        // AN UNMAPPED OBJECT MAY NOT SAY WHICH FUNCTION IT BELONGS TO, and the refusal is a
        // property rather than an absence: `callee` is a non-enumerable, non-configurable accessor
        // whose halves are both the realm's %ThrowTypeError%, so `arguments.callee` is a TypeError,
        // `"callee" in arguments` is still true and `delete arguments.callee` fails. The rule
        // follows the KIND of object and not the mode: a sloppy function whose parameter list has a
        // default, a rest element or a pattern gets the unmapped object and so the accessor too.
        if (mappedArguments is null)
        {
            value.SetOwnProperty("callee", JsProperty.Accessor(ThrowTypeErrorFunction, ThrowTypeErrorFunction, JsPropertyAttributes.None));
        }
        else if (callee is not null)
        {
            value.SetOwnProperty("callee", JsProperty.Data(JsValue.Object(callee), JsPropertyAttributes.BuiltIn));
        }

        // `arguments` IS ITERABLE, ON THE REAL `Symbol.iterator`, which is what makes
        // `f(...arguments)` and `[...arguments]` the ordinary forwarding idioms they are in the
        // wild. It gets `%Array.prototype.values%` because it is an array-like with a `length`,
        // which is all that iterator reads. Every such object has the same one, so they share the list.
        value.ShareSymbols(argumentsSymbols ??= [(IteratorSymbol, JsProperty.Data(arrayIterator, JsPropertyAttributes.BuiltIn))]);

        mappedArguments?.Connect();
        return value;
    }

    /// <summary>Builds a closure over a code unit.</summary>
    /// <param name="program">The verified program the body lives in.</param>
    /// <param name="unit">Which code unit the body is.</param>
    /// <param name="environment">The environment record the closure captures.</param>
    /// <param name="lexicalThis">The creating frame's <c>this</c>.</param>
    /// <param name="lexicalThisBinding">The creating frame's <c>this</c> box, when it has one.</param>
    /// <param name="lexicalNewTarget">The creating frame's <c>new.target</c>.</param>
    /// <param name="lexicalActive">The creating frame's active function.</param>
    /// <param name="scriptOrModule">
    /// The creating frame's script or module, as its referrer: the new function's
    /// <c>[[ScriptOrModule]]</c> (JSD-0024 section 20).
    /// </param>
    /// <remarks>
    /// <b>The four lexical values are recorded only for an arrow</b>, because an arrow is the one
    /// unit that has none of them of its own: <c>this</c>, <c>new.target</c> and both halves of
    /// <c>super</c> come from where it was written rather than from how it is called. Recording
    /// them on every closure would cost nothing and mean nothing, and it would make a reader think
    /// an ordinary function consults them.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=18FB82
    // Broiler-Human:        PENDING
    internal JsObject CreateClosure(JsProgram program, int unit, JsEnvironment environment, JsValue lexicalThis,
        JsCell? lexicalThisBinding, JsValue lexicalNewTarget, JsScriptFunction? lexicalActive, string scriptOrModule)
    {
        // A GENERATOR FUNCTION INHERITS FROM `%GeneratorFunction.prototype%` AND NOT FROM
        // `Function.prototype`, and it is two hops rather than one to the latter. That is what
        // makes `Object.getPrototypeOf(g).constructor.name` answer `GeneratorFunction`, and it is
        // what `[object GeneratorFunction]` is reported through.
        var isGenerator = program.Functions[unit].IsGenerator;

        // AN ASYNC FUNCTION INHERITS FROM `%AsyncFunction.prototype%` FOR THE SAME REASON, and an
        // async ARROW is an async function: the two bits are independent and the prototype is
        // decided by the async one alone, which is what makes
        // `Object.prototype.toString.call(async () => {})` answer `[object AsyncFunction]`.
        var isAsync = program.Functions[unit].IsAsync;

        // AN ASYNC GENERATOR FUNCTION IS NEITHER OF THE OTHER TWO AND INHERITS FROM NEITHER. The
        // two bits are independent and their conjunction names a third intrinsic, so the test for
        // it comes FIRST: an arm that asked `isGenerator` alone would have given
        // `async function* () {}` the SYNCHRONOUS generator's prototype, and
        // `Object.getPrototypeOf(g).constructor.name` would have answered `GeneratorFunction` for a
        // function whose calls answer async generators.
        var isAsyncGenerator = isGenerator && isAsync;

        var function = new JsScriptFunction(
            this,
            isAsyncGenerator ? AsyncGeneratorFunctionPrototype
                : isGenerator ? GeneratorFunctionPrototype
                : isAsync ? AsyncFunctionPrototype
                : FunctionPrototype,
            program,
            unit,
            environment)
        {
            ScriptOrModule = scriptOrModule,
        };

        if (program.Functions[unit].IsArrow)
        {
            function.LexicalThis = lexicalThis;
            function.LexicalThisBinding = lexicalThisBinding;
            function.LexicalNewTarget = lexicalNewTarget;
            function.LexicalActiveFunction = lexicalActive;
        }

        if (isAsyncGenerator)
        {
            function.ClassName = "AsyncGeneratorFunction";
        }
        else if (isGenerator)
        {
            function.ClassName = "GeneratorFunction";
        }
        else if (isAsync)
        {
            function.ClassName = "AsyncFunction";
        }

        function.SetOwnProperty("length", JsProperty.Data(JsValue.Number(program.Functions[unit].ParameterCount), JsPropertyAttributes.Configurable));
        function.SetOwnProperty("name", JsProperty.Data(JsValue.String(program.Functions[unit].Name), JsPropertyAttributes.Configurable));

        if (isAsyncGenerator)
        {
            // THE SAME DESCRIPTOR AND A DIFFERENT PROTOTYPE, which is the whole of the difference
            // between the two kinds here: writable, not enumerable, not configurable, and no
            // `constructor` back-link, because nothing is ever constructed from it either.
            function.SetOwnProperty("prototype", JsProperty.Data(JsValue.Object(new JsObject(AsyncGeneratorPrototype, "AsyncGenerator")), JsPropertyAttributes.Writable));

            return function;
        }

        if (isGenerator)
        {
            // A GENERATOR FUNCTION'S `prototype` HAS NO `constructor` BACK-LINK, and giving it one
            // would be the natural mistake: nothing is ever constructed from it, so there is
            // nothing for a back-link to name. What a program reads as `g.prototype.constructor`
            // is INHERITED from `%GeneratorPrototype%` and is an object rather than a function.
            // The property is writable and neither enumerable nor configurable, which is the one
            // descriptor shape a generator function's `prototype` has.
            function.SetOwnProperty("prototype", JsProperty.Data(JsValue.Object(new JsObject(GeneratorPrototype, "Generator")), JsPropertyAttributes.Writable));
            return function;
        }

        // A CLASS CONSTRUCTOR'S `prototype` IS NOT THIS ONE. It is built by the instruction that
        // builds the class, with the attributes the language gives it - not writable, not
        // enumerable, not configurable - and creating an ordinary one here first would be an
        // allocation nothing keeps and a writable property momentarily standing where a
        // non-writable one belongs.
        if (function.IsConstructor && !program.Functions[unit].IsClassConstructor)
        {
            // EVERY ORDINARY FUNCTION GETS A FRESH `prototype` WITH A `constructor` BACK-LINK.
            // The conformance harness compares `thrown.constructor` against the constructor it
            // expects, so an object created by `new` has to be able to name what made it.
            var prototype = new JsObject(ObjectPrototype);

            prototype.SetOwnProperty("constructor", JsProperty.Data(JsValue.Object(function), JsPropertyAttributes.BuiltIn));
            function.SetOwnProperty("prototype", JsProperty.Data(JsValue.Object(prototype), JsPropertyAttributes.Writable));
        }

        // A SLOPPY PLAIN FUNCTION HAS THE LEGACY `caller` AND `arguments`, made when first needed
        // (JsScriptFunction.LegacyAccessors). Until 2026-10-04 it had neither and inherited
        // Function.prototype's poisoned pair, so reading either threw (JSC-257).
        if (function.LegacyReflective)
        {
            function.LegacyAccessors = (LegacyCallerGetter, LegacyArgumentsGetter);
        }

        return function;
    }

    /// <summary>
    /// Starts the names <c>for…in</c> visits: own and inherited enumerable string keys, each once,
    /// shadowed names excluded, each asked for when the loop reaches it.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=03A836
    // Broiler-Human:        PENDING
    internal JsEnumerator CreateEnumerator(JsEngine owner, JsValue target) =>
        new(target.IsNullish ? null : target.IsObject ? target.AsObject() : owner.ToObject(target));

    /// <summary>The engine this realm belongs to.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=96CC19
    // Broiler-Human:        PENDING
    internal JsEngine Engine => engine;
}
