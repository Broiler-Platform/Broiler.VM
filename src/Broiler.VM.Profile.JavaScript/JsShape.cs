// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   30
// Annotated:        30/30
// Exempt:           25
// Human-reviewed:   0/30
// IP risk:          Low
// Security risk:    High
// Criteria:         9/9
// Resource impact:  2/10 max
// Unverified:       30
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Threading;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>What an object is to a remembered lookup. Two objects of different kinds never have one shape.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D1E269
// Broiler-Human:        PENDING
internal enum JsShapeKind : byte
{
    /// <summary>An ordinary object: every own string-keyed property is in its slots.</summary>
    Plain = 0,

    /// <summary>An array: its elements and its <c>length</c> are not in its slots.</summary>
    Array = 1,

    /// <summary>A script function, whose <c>caller</c> and <c>arguments</c> may not have been made yet.</summary>
    Function = 2,

    /// <summary>Another type whose own string-keyed properties are all in its slots.</summary>
    Slotted = 3,

    /// <summary>A typed array: a name that is a number is an element's, or nobody's.</summary>
    Raw = 4,

    /// <summary>Anything else: nothing is remembered about it.</summary>
    Exotic = 5,
}

/// <summary>Keys and attributes in creation order: slot numbers for the values an object holds.</summary>
/// <remarks>
/// <b>Append-only while shapes share it.</b> A shape sees the entries below its own count, so the shapes of one
/// line of growth keep one table between them. A table one object owns alone may also change an entry or take
/// one out.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=B75B8F
// Broiler-Falsified-If: two live entries below one count have one key, or an entry a shape counts is changed while another object has that shape
// Broiler-Human:        PENDING
internal sealed class JsNameTable
{
    /// <summary>Above this many entries a key is found by its hash.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=ABDAE9
    // Broiler-Human:        PENDING
    private const int Scanned = 8;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=9363F9
    // Broiler-Human:        PENDING
    internal string?[] Keys = new string?[4];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=53A0AA
    // Broiler-Human:        PENDING
    internal JsPropertyAttributes[] Attributes = new JsPropertyAttributes[4];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=206A6E
    // Broiler-Human:        PENDING
    private Dictionary<string, int>? index;

    /// <summary>How many entries were ever added, those taken out included.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0B106B
    // Broiler-Human:        PENDING
    internal int Used;

    /// <summary>How many stand.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F90E71
    // Broiler-Human:        PENDING
    internal int Live;

    /// <summary>The slot of <paramref name="key"/> below <paramref name="limit"/>, or minus one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=70F631
    // Broiler-Falsified-If: it answers a slot whose key is another, or minus one for a key that stands below the limit
    // Broiler-Human:        PENDING
    internal int Find(string key, int limit)
    {
        if (limit > Scanned)
        {
            return Index().TryGetValue(key, out var at) && at < limit ? at : -1;
        }

        var keys = Keys;

        for (var at = 0; at < limit; at++)
        {
            if (string.Equals(keys[at], key))
            {
                return at;
            }
        }

        return -1;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=5F6797
    // Broiler-Human:        PENDING
    private Dictionary<string, int> Index()
    {
        if (index is null)
        {
            index = new Dictionary<string, int>(Used * 2, StringComparer.Ordinal);

            for (var at = 0; at < Used; at++)
            {
                if (Keys[at] is { } key)
                {
                    index[key] = at;
                }
            }
        }

        return index;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F891BC
    // Broiler-Human:        PENDING
    internal int Add(string key, JsPropertyAttributes attributes)
    {
        if (Used == Keys.Length)
        {
            Array.Resize(ref Keys, Used * 2);
            Array.Resize(ref Attributes, Used * 2);
        }

        Keys[Used] = key;
        Attributes[Used] = attributes;
        index?.Add(key, Used);
        Live++;
        return Used++;
    }

    /// <summary>Takes an entry out, leaving its slot empty. For a table one object owns.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D44AE1
    // Broiler-Human:        PENDING
    internal void Remove(int at)
    {
        index?.Remove(Keys[at]!);
        Keys[at] = null;
        Attributes[at] = JsPropertyAttributes.None;
        Live--;
    }

    /// <summary>The first <paramref name="count"/> entries in a table of their own.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D48DD6
    // Broiler-Human:        PENDING
    internal JsNameTable Copy(int count)
    {
        var copied = new JsNameTable
        {
            Keys = new string?[Math.Max(4, count + (count / 2))],
            Attributes = new JsPropertyAttributes[Math.Max(4, count + (count / 2))],
            Used = count,
        };

        Array.Copy(Keys, copied.Keys, count);
        Array.Copy(Attributes, copied.Attributes, count);

        for (var at = 0; at < count; at++)
        {
            copied.Live += copied.Keys[at] is null ? 0 : 1;
        }

        return copied;
    }
}

/// <summary>
/// The layout of an object: its kind, its prototype, and its keys and attributes with the slots they take.
/// </summary>
/// <remarks>
/// <para>
/// <b>Objects built alike share one.</b> Every prototype holds the empty shapes of the objects that inherit from
/// it, and adding a key moves an object to the shape that key leads to. So one comparison of references says
/// everything a lookup would have found out about the object, and nothing about any value.
/// </para>
/// <para>
/// <b>An object that changes otherwise leaves them.</b> Deleting, redefining, taking another prototype or growing
/// past <see cref="Largest"/> gives an object a table of its own. Its shape is then a token that no other
/// object has and that is dropped at its next change.
/// </para>
/// <para>
/// <b>What is found up the prototype chain is guarded by <see cref="Epoch"/></b>, which moves whenever an object
/// that has served as a prototype changes its layout, and whenever a global lexical binding is declared.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E9CC73
// Broiler-Falsified-If: two objects with one shape differ in kind, in prototype, or in a key, an attribute or a slot
// Broiler-Human:        PENDING
internal sealed class JsShape
{
    /// <summary>The most keys a shared shape has.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9FC0D0
    // Broiler-Human:        PENDING
    internal const int Largest = 48;

    /// <summary>The most keys one shape leads to, and the most shapes one prototype's objects may make.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=EF299D
    // Broiler-Human:        PENDING
    private const int MostTransitions = 64;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=6BB9F6
    // Broiler-Human:        PENDING
    private const int MostShapes = 2048;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=1C39E5
    // Broiler-Falsified-If: an object that has served as a prototype changes its layout and this does not move before the next lookup on the thread
    // Broiler-Human:        PENDING
    private static long epoch;

    /// <summary>What the shapes under one prototype share: of which kind their objects are, and how many of them there are.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=219053
    // Broiler-Human:        PENDING
    private sealed class Line(JsShapeKind kind)
    {
        internal JsShapeKind Kind { get; } = kind;

        internal int Shapes;
    }

    // Null for a shape one object has alone.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=C48D25
    // Broiler-Human:        PENDING
    private readonly Line? made;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=038E7B
    // Broiler-Human:        PENDING
    private Dictionary<(string Key, JsPropertyAttributes Attributes), JsShape>? transitions;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=59FC91
    // Broiler-Human:        PENDING
    private JsShape? only;

    // The shape this one adds a key to, and the most keys an object came to have that had this one, now or before.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=9BB16B
    // Broiler-Human:        PENDING
    private readonly JsShape? from;
    private int most;

    // The fewest fields somebody was told to leave space for in an object that will have this shape, who would have been told more had more been usual; or zero.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BB3693
    // Broiler-Human:        PENDING
    private int told;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=7D2CFB
    // Broiler-Human:        PENDING
    private JsShape(JsNameTable names, int count, JsObject? prototype, Line? made, JsShape? from = null)
    {
        Names = names;
        Count = most = count;
        Prototype = prototype;
        this.made = made;
        this.from = from;
    }

    /// <summary>The empty shape of the objects of one kind under one prototype.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=1356CF
    // Broiler-Human:        PENDING
    internal static JsShape Root(JsObject prototype, JsShapeKind kind) => new(new JsNameTable(), 0, prototype, new Line(kind));

    /// <summary>A shape no object but the one it is made for has, over the table that object owns.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=870250
    // Broiler-Human:        PENDING
    internal static JsShape Token(JsNameTable names, JsObject? prototype) => new(names, names.Used, prototype, null);

    /// <summary>The prototype its objects have.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=057F33
    // Broiler-Human:        PENDING
    internal JsObject? Prototype { get; }

    /// <summary>Whether objects built alike have it, and their kind if they do.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9AF79F
    // Broiler-Human:        PENDING
    internal bool IsShared(out JsShapeKind kind)
    {
        kind = made?.Kind ?? JsShapeKind.Exotic;
        return made is not null;
    }

    /// <summary>The number blocks of the instance's memory name it by, or zero while none does. <see cref="JsMemory"/> gives it and takes it back.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D9084C
    // Broiler-Human:        PENDING
    internal int Number;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B3BFA5
    // Broiler-Human:        PENDING
    internal JsNameTable Names { get; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9734FA
    // Broiler-Human:        PENDING
    internal int Count { get; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C8CA79
    // Broiler-Falsified-If: it reads a value older than the last change made on this thread
    // Broiler-Human:        PENDING
    internal static long Epoch => Volatile.Read(ref epoch);

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=5E521E
    // Broiler-Falsified-If: a change made on another thread at the same time is lost
    // Broiler-Human:        PENDING
    internal static void Advance()
    {
        Interlocked.Increment(ref epoch);
        JsEpoch.Advance();
    }

    /// <summary>How many slots an object is given that gets its first property with this shape.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BF9588
    // Broiler-Human:        PENDING
    internal int Likely => made is null ? 4 : Math.Clamp(most, 1, 6);

    /// <summary>
    /// How many fields there should be space for in a block whose object will have this shape: what those that had it before came to have, and no more than a limit. When one comes to have more
    /// than that and the limit allows it, the epoch moves.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=21236C
    // Broiler-Human:        PENDING
    internal int Expect(int limit)
    {
        if (made is null)
        {
            return 4;
        }

        var room = Room(Math.Min(most, limit));

        if (room < limit && (told == 0 || room < told))
        {
            told = room;
        }

        return room;
    }

    /// <summary>The most fields a new block is given space for; and the most where nothing is known of its object but its prototype, and that is what every literal has.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=04E517
    // Broiler-Human:        PENDING
    internal const int Roomiest = 22, RoomiestBare = 14;

    /// <summary>How many fields the smallest block has space for that has it for so many.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F60BEA
    // Broiler-Human:        PENDING
    internal static int Room(int fields) =>
        (UbcBlock.Sizes[UbcBlock.SizeOf(UbcBlock.PlainHead + (JsValueCell.Bytes * Math.Clamp(fields, 2, Roomiest)))] - UbcBlock.PlainHead) / JsValueCell.Bytes;

    /// <summary>The shape a default property <paramref name="key"/> led to, if it has been added before.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=83670B
    // Broiler-Human:        PENDING
    internal JsShape? Known(string key) =>
        only is not null && string.Equals(only.Names.Keys[Count], key) && only.Names.Attributes[Count] == JsPropertyAttributes.Default ? only
        : transitions is not null && transitions.TryGetValue((key, JsPropertyAttributes.Default), out var known) ? known
        : null;

    /// <summary>The shape with <paramref name="key"/> added, or null where the object should own its table.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D66F7D
    // Broiler-Falsified-If: the shape answered has another key or attribute in the new slot, or loses one below it
    // Broiler-Human:        PENDING
    internal JsShape? With(string key, JsPropertyAttributes attributes)
    {
        if (only is not null && string.Equals(only.Names.Keys[Count], key) && only.Names.Attributes[Count] == attributes)
        {
            return only;
        }

        if (transitions is not null && transitions.TryGetValue((key, attributes), out var known))
        {
            return known;
        }

        if (Count >= Largest || transitions is { Count: >= MostTransitions } || made is null || made.Shapes >= MostShapes)
        {
            return null;
        }

        made.Shapes++;
        var asks = false;

        for (var before = this; before is not null && before.most <= Count; before = before.from)
        {
            before.most = Count + 1;

            if (before.told != 0 && before.told <= Count)
            {
                // Emitted code makes these with too little space.
                before.told = 0;
                asks = true;
            }
        }

        if (asks)
        {
            // It asks again once the epoch has moved.
            Advance();
        }

        // The line that grew first goes on in the table it has; one that branches off takes a copy.
        var names = Names.Used == Count ? Names : Names.Copy(Count);
        names.Add(key, attributes);
        var next = new JsShape(names, Count + 1, Prototype, made, this);

        if (only is null)
        {
            only = next;
        }
        else
        {
            transitions ??= [];
            transitions.Add((key, attributes), next);
        }

        return next;
    }
}

/// <summary>What the slot of an accessor property holds.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=BBC205
// Broiler-Human:        PENDING
internal sealed record JsAccessorPair(JsObject? Getter, JsObject? Setter);

/// <summary>The epoch where emitted code reads it: beside <see cref="JsShape.Epoch"/>, which it moves with.</summary>
/// <remarks>It is another number, and only ever compared with itself. It stands apart because a type whose fields are made when it is first met is asked whether they are at every use.</remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=081738
// Broiler-Falsified-If: JsShape's epoch moves and this one does not, before the thread that moved it reads either
// Broiler-Human:        PENDING
internal static unsafe class JsEpoch
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=351E3B
    // Broiler-Human:        PENDING
    private static readonly long[] now = GC.AllocateArray<long>(1, pinned: true);

    /// <summary>Where the number is, which never moves.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=11D7B8
    // Broiler-Falsified-If: the array it points into may move or be let go of
    // Broiler-Human:        PENDING
    internal static long* At { get; } = (long*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref now[0]);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=72796C
    // Broiler-Human:        PENDING
    internal static long Now => Volatile.Read(ref now[0]);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A8CB80
    // Broiler-Human:        PENDING
    internal static void Advance() => Interlocked.Increment(ref now[0]);
}
