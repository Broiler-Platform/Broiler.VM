// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   34
// Annotated:        34/34
// Exempt:           23
// Human-reviewed:   0/34
// IP risk:          Low
// Security risk:    High
// Criteria:         1/1
// Resource impact:  1/10 max
// Unverified:       34
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.JavaScript;

/// <summary>The value kinds the <c>broiler.javascript.wide</c> surface has.</summary>
/// <remarks>
/// Six of the language's seven primitive types were here at first and Symbol has since joined them.
/// <i>(Amended 2026-09-21.)</i> BigInt is here too (decision JSD-0033): only an artifact declaring
/// the BigInt surface can hold one - unadvertised until card B05, admitted by the wide manifest's
/// descriptor since - and every switch over this enum answers it or refuses it by name rather than
/// reading it as another kind.
/// <see cref="Empty"/> is not a language value at all - it is the marker a binding holds before it
/// is initialised, and reading it is what makes the temporal dead zone a throw rather than an
/// <c>undefined</c>.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=750BAE
// Broiler-Human:        PENDING
internal enum JsType : byte
{
    /// <summary>The slot holds nothing yet: an uninitialised binding.</summary>
    Empty = 0,

    /// <summary>The one value <c>undefined</c>.</summary>
    Undefined = 1,

    /// <summary>The one value <c>null</c>.</summary>
    Null = 2,

    /// <summary>A Boolean.</summary>
    Boolean = 3,

    /// <summary>A Number: IEEE 754 binary64.</summary>
    Number = 4,

    /// <summary>A String: a sequence of UTF-16 code units.</summary>
    String = 5,

    /// <summary>An object, which includes every function and every array.</summary>
    Object = 6,

    /// <summary>A Symbol: a unique value usable as a property key.</summary>
    /// <remarks>
    /// It arrived after the other six and the enum says so by its number rather than by a comment
    /// somewhere else. BigInt is still absent: a value of that kind is unreachable rather than
    /// unhandled, and the seventh primitive type this surface has is this one.
    /// <i>(Amended 2026-09-21. BigInt has since arrived, as <see cref="BigInt"/>: behind a gate for
    /// cards B01-B04, and admitted with card B05.)</i>
    /// </remarks>
    Symbol = 7,

    /// <summary>A BigInt: an exact signed integer, held as a <see cref="JsBigInt"/>.</summary>
    /// <remarks>
    /// <b>Admitted through its own surface</b> (decision JSD-0033, JSeal cards B01-B05). A value
    /// of this kind exists only in a realm whose composition admits the BigInt surface, which the
    /// descriptor admitting every surface does since card B05. Every language operation answers it
    /// as the specification does; the host crossing and the structured clone carry it exactly since
    /// card B06 (they refused it by name until then), and no operation reads it as a Number except
    /// <c>Number(x)</c>, which rounds it as the language says.
    /// </remarks>
    BigInt = 8,
}

/// <summary>
/// One JavaScript value at the wide surface: a tag, a double and a reference.
/// </summary>
/// <remarks>
/// <para>
/// <b>A tagged struct rather than a boxed object or a NaN-boxed word.</b> The slice's sixteen-byte
/// pair could not carry a reference and this one has to; a NaN-boxed 64-bit word could, and is the
/// representation a production engine reaches for, but it needs the garbage collector to be told
/// which words are pointers, and the collector here is the CLR's. What this uses instead is the
/// representation the CLR can already trace: a reference field the runtime knows about and a
/// double beside it.
/// </para>
/// <para>
/// The cost is stated rather than hidden: this is 24 bytes where a production engine uses 8, so
/// every operand-stack entry, every environment slot and every array element is three times the
/// size. That is a measurement this milestone is built to be able to take, not a design nobody
/// looked at.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=6CE7AB
// Broiler-Human:        PENDING
internal readonly struct JsValue : System.IEquatable<JsValue>
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=48AEDA
    // Broiler-Human:        PENDING
    private readonly double number;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=9FC52F
    // Broiler-Human:        PENDING
    private readonly object? reference;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=7EFC42
    // Broiler-Human:        PENDING
    private JsValue(JsType type, double value, object? handle)
    {
        this.type = type;
        number = value;
        reference = handle;
    }

    /// <summary>The marker an uninitialised binding holds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=A767E1
    // Broiler-Human:        PENDING
    internal static JsValue Empty => default;

    /// <summary>The one <c>undefined</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=150FD8
    // Broiler-Human:        PENDING
    internal static JsValue Undefined { get; } = new(JsType.Undefined, 0, null);

    /// <summary>The one <c>null</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F94338
    // Broiler-Human:        PENDING
    internal static JsValue Null { get; } = new(JsType.Null, 0, null);

    /// <summary>The Boolean <c>true</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=50C74C
    // Broiler-Human:        PENDING
    internal static JsValue True { get; } = new(JsType.Boolean, 1, null);

    /// <summary>The Boolean <c>false</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=EA8F77
    // Broiler-Human:        PENDING
    internal static JsValue False { get; } = new(JsType.Boolean, 0, null);

    /// <summary>Which kind this value is.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5EDD10
    // Broiler-Human:        PENDING
    internal JsType Type => type;

    private readonly JsType type;

    /// <summary>A Number.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=3ABA88
    // Broiler-Human:        PENDING
    internal static JsValue Number(double value) => new(JsType.Number, value, null);

    /// <summary>A Boolean.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=59E756
    // Broiler-Human:        PENDING
    internal static JsValue Boolean(bool value) => value ? True : False;

    /// <summary>A String.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=13DE54
    // Broiler-Human:        PENDING
    internal static JsValue String(string value) => new(JsType.String, 0, value);

    /// <summary>What an accessor property's slot holds. It is never a value a program can reach.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=CF117C
    // Broiler-Falsified-If: one is pushed, stored in a binding or answered by a lookup
    // Broiler-Human:        PENDING
    internal static JsValue Accessor(JsAccessorPair pair) => new(JsType.Empty, 0, pair);

    /// <summary>The pair in an accessor property's slot.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E8F5EE
    // Broiler-Human:        PENDING
    internal JsAccessorPair AsAccessor() => (JsAccessorPair)reference!;

    /// <summary>An object.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=830888
    // Broiler-Human:        PENDING
    internal static JsValue Object(JsObject value) => new(JsType.Object, 0, value);

    /// <summary>A Symbol.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=3B602A
    // Broiler-Human:        PENDING
    internal static JsValue Symbol(JsSymbol value) => new(JsType.Symbol, 0, value);

    /// <summary>A BigInt.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=465216
    // Broiler-Human:        PENDING
    internal static JsValue BigInt(JsBigInt value) => new(JsType.BigInt, 0, value);

    /// <summary>Whether this is a BigInt.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F70D20
    // Broiler-Human:        PENDING
    internal bool IsBigInt => Type == JsType.BigInt;

    /// <summary>The BigInt this holds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=DE2B92
    // Broiler-Human:        PENDING
    internal JsBigInt AsBigInt() => (JsBigInt)reference!;

    /// <summary>Whether this is a Symbol.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5719D9
    // Broiler-Human:        PENDING
    internal bool IsSymbol => Type == JsType.Symbol;

    /// <summary>The Symbol this holds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=000C3F
    // Broiler-Human:        PENDING
    internal JsSymbol AsSymbol() => (JsSymbol)reference!;

    /// <summary>Whether this is the uninitialised-binding marker.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5A93EC
    // Broiler-Human:        PENDING
    internal bool IsEmpty => Type == JsType.Empty;

    /// <summary>Whether a value lies in this process as <see cref="Make(out JsValue, JsType, ulong)"/> writes one: the reference, the number, the type, eight bytes each.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7018FB
    // Broiler-Human:        PENDING
    internal static bool Lies()
    {
        var value = String("lies");
        ref var start = ref System.Runtime.CompilerServices.Unsafe.As<JsValue, byte>(ref value);
        var size = System.Runtime.CompilerServices.Unsafe.SizeOf<JsValue>();
        return size == 24 && System.Runtime.CompilerServices.Unsafe.Add(ref start, 16) == (byte)JsType.String &&
            ReferenceEquals(System.Runtime.CompilerServices.Unsafe.As<byte, object>(ref start), value.reference);
    }

    /// <summary>Whether this is <c>undefined</c> or <c>null</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=324941
    // Broiler-Human:        PENDING
    internal bool IsNullish => Type is JsType.Undefined or JsType.Null;

    /// <summary>Whether this is an object.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=8F0CD9
    // Broiler-Human:        PENDING
    internal bool IsObject => Type == JsType.Object;

    /// <summary>Whether this is a String.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=89BFBA
    // Broiler-Human:        PENDING
    internal bool IsString => Type == JsType.String;

    /// <summary>Whether this is a Number.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5DC2D7
    // Broiler-Human:        PENDING
    internal bool IsNumber => Type == JsType.Number;

    /// <summary>The Number this holds. Meaningless unless <see cref="Type"/> is Number.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=CEBD86
    // Broiler-Human:        PENDING
    internal double AsNumber() => number;

    /// <summary>The Boolean this holds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=083D21
    // Broiler-Human:        PENDING
    internal bool AsBoolean() => number != 0;

    /// <summary>The String this holds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=38AAAE
    // Broiler-Human:        PENDING
    internal string AsString() => (string)reference!;

    /// <summary>The object this holds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=61AE29
    // Broiler-Human:        PENDING
    internal JsObject AsObject() => (JsObject)reference!;

    /// <summary>Makes a value that is no reference where it is wanted: in a variable, and nowhere the collector would have to be told of.</summary>
    /// <remarks>
    /// <b>It is written in the pieces it is read in.</b> A value is copied sixteen bytes and then eight, and a processor waits for a copy of what it was just given in
    /// smaller ones. <see cref="Lies"/> says that the reference, the number and the type lie in that order.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F56B1D
    // Broiler-Human:        PENDING
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void Make(out JsValue value, JsType type, ulong bits)
    {
        System.Runtime.CompilerServices.Unsafe.SkipInit(out value);
        ref var start = ref System.Runtime.CompilerServices.Unsafe.As<JsValue, byte>(ref value);
        System.Runtime.CompilerServices.Unsafe.WriteUnaligned(ref start, System.Runtime.Intrinsics.Vector128.Create(0UL, bits));
        System.Runtime.CompilerServices.Unsafe.WriteUnaligned(ref System.Runtime.CompilerServices.Unsafe.Add(ref start, 16), (ulong)type);
    }

    /// <summary>Makes a value that is a reference where it is wanted.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C1BF9B
    // Broiler-Human:        PENDING
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void Make(out JsValue value, JsType type, object reference)
    {
        System.Runtime.CompilerServices.Unsafe.SkipInit(out value);
        System.Runtime.CompilerServices.Unsafe.AsRef(in value.reference) = reference;
        System.Runtime.CompilerServices.Unsafe.AsRef(in value.number) = 0;
        System.Runtime.CompilerServices.Unsafe.WriteUnaligned(
            ref System.Runtime.CompilerServices.Unsafe.Add(ref System.Runtime.CompilerServices.Unsafe.As<JsValue, byte>(ref value), 16), (ulong)type);
    }

    /// <summary>What the value refers to, or null for one that is the value alone.</summary>
    internal object? Reference => reference;

    /// <summary>The object this holds, or <see langword="null"/> when it is not an object.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=4FBABA
    // Broiler-Human:        PENDING
    internal JsObject? AsObjectOrNull() => Type == JsType.Object ? (JsObject)reference! : null;

    /// <summary>The abstract operation <c>ToBoolean</c>, which calls nothing.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=326E45
    // Broiler-Human:        PENDING
    internal bool ToBooleanValue() => Type switch
    {
        JsType.Boolean => number != 0,
        JsType.Number => number != 0 && !double.IsNaN(number),
        JsType.String => ((string)reference!).Length != 0,
        // An object is true unless it has an [[IsHTMLDDA]] slot (Annex B.3.6.1).
        JsType.Object => !((JsObject)reference!).IsHtmlDda,
        JsType.Symbol => true,
        JsType.BigInt => !((JsBigInt)reference!).IsZero,
        _ => false,
    };

    /// <summary>The <c>typeof</c> operator's answer for this value.</summary>
    /// <remarks>
    /// <c>typeof null</c> is <c>"object"</c>. It is a defect of the language that every
    /// implementation reproduces, and reproducing it is the whole job.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=E380C7
    // Broiler-Human:        PENDING
    internal string TypeOf() => Type switch
    {
        JsType.Undefined => "undefined",
        JsType.Null => "object",
        JsType.Boolean => "boolean",
        JsType.Number => "number",
        JsType.String => "string",
        JsType.Symbol => "symbol",
        JsType.BigInt => "bigint",
        // An [[IsHTMLDDA]] object is "undefined", callable or not (Annex B.3.6.3).
        _ => ((JsObject)reference!) is { IsHtmlDda: true } ? "undefined"
            : ((JsObject)reference!).IsCallable ? "function" : "object",
    };

    /// <summary>
    /// The strict equality comparison, <c>===</c>.
    /// </summary>
    /// <remarks>
    /// NaN is equal to nothing including itself; <c>+0</c> and <c>-0</c> are equal; two objects are
    /// equal when they are the same object and never otherwise; two Strings are equal when their
    /// code-unit sequences are.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5A6C21
    // Broiler-Human:        PENDING
    internal bool StrictlyEquals(JsValue other)
    {
        if (Type != other.Type)
        {
            return false;
        }

        return Type switch
        {
            JsType.Undefined or JsType.Null => true,
            JsType.Boolean => number == other.number,
            JsType.Number => number == other.number,
            JsType.String => System.String.Equals((string)reference!, (string)other.reference!, System.StringComparison.Ordinal),
            JsType.Object or JsType.Symbol => ReferenceEquals(reference, other.reference),

            // TWO BIGINTS ARE EQUAL WHEN THEIR INTEGERS ARE, whatever instances hold them: a BigInt
            // is a primitive and its identity means nothing. Reference equality here would make
            // `1n === 1n` false for two constants, which is a plausible wrong answer.
            JsType.BigInt => ((JsBigInt)reference!).Equals((JsBigInt)other.reference!),
            _ => true,
        };
    }

    /// <summary>
    /// The <c>SameValueZero</c> relation, which differs from <c>===</c> only for NaN.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=2346D6
    // Broiler-Human:        PENDING
    internal bool SameValueZero(JsValue other) =>
        Type == JsType.Number && other.Type == JsType.Number
            ? (double.IsNaN(number) && double.IsNaN(other.number)) || number == other.number
            : StrictlyEquals(other);

    /// <summary>Representation equality, which is not the language's <c>===</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D58C94
    // Broiler-Human:        PENDING
    internal bool Equals(JsValue other) =>
        Type == other.Type && number.Equals(other.number) && ReferenceEquals(reference, other.reference);

    bool System.IEquatable<JsValue>.Equals(JsValue other) => Equals(other);

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=BBD027
    // Broiler-Human:        PENDING
    public override bool Equals(object? obj) => obj is JsValue other && Equals(other);

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=AB7866
    // Broiler-Human:        PENDING
    public override int GetHashCode() => System.HashCode.Combine(Type, number, reference);

    /// <summary>Representation equality.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=B326CD
    // Broiler-Human:        PENDING
    public static bool operator ==(JsValue left, JsValue right) => left.Equals(right);

    /// <summary>Representation inequality.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5F2FA6
    // Broiler-Human:        PENDING
    public static bool operator !=(JsValue left, JsValue right) => !left.Equals(right);
}
