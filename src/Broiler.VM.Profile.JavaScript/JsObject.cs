// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   80
// Annotated:        80/80
// Exempt:           35
// Human-reviewed:   0/80
// IP risk:          Low
// Security risk:    High
// Criteria:         25/25
// Resource impact:  2/10 max
// Unverified:       80
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using Broiler.ECMAScript.Numbers;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>The attribute bits a property carries.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=A03F26
// Broiler-Human:        PENDING
[Flags]
internal enum JsPropertyAttributes : byte
{
    /// <summary>None of the three: a non-writable, non-enumerable, non-configurable data property.</summary>
    None = 0,

    /// <summary>The property's value may be replaced.</summary>
    Writable = 1,

    /// <summary>The property is reached by <c>for…in</c> and <c>Object.keys</c>.</summary>
    Enumerable = 2,

    /// <summary>The property may be deleted or redefined.</summary>
    Configurable = 4,

    /// <summary>The property is an accessor pair rather than a value.</summary>
    Accessor = 8,

    /// <summary>What an ordinary assignment creates.</summary>
    Default = Writable | Enumerable | Configurable,

    /// <summary>What a built-in method is defined with.</summary>
    BuiltIn = Writable | Configurable,
}

/// <summary>One own property: either a value or a getter and setter pair.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=2DD4EE
// Broiler-Human:        PENDING
internal struct JsProperty
{
    /// <summary>The value of a data property.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=3700CE
    // Broiler-Human:        PENDING
    internal JsValue Value;

    /// <summary>The getter of an accessor property, when it has one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=7807A3
    // Broiler-Human:        PENDING
    internal JsObject? Getter;

    /// <summary>The setter of an accessor property, when it has one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=A734E1
    // Broiler-Human:        PENDING
    internal JsObject? Setter;

    /// <summary>The attribute bits.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=9E00B4
    // Broiler-Human:        PENDING
    internal JsPropertyAttributes Attributes;

    /// <summary>Whether this is an accessor property.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=145623
    // Broiler-Human:        PENDING
    internal readonly bool IsAccessor => (Attributes & JsPropertyAttributes.Accessor) != 0;

    /// <summary>Whether the value may be replaced.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=F27086
    // Broiler-Human:        PENDING
    internal readonly bool Writable => (Attributes & JsPropertyAttributes.Writable) != 0;

    /// <summary>Whether the property is enumerable.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=C54C1F
    // Broiler-Human:        PENDING
    internal readonly bool Enumerable => (Attributes & JsPropertyAttributes.Enumerable) != 0;

    /// <summary>Whether the property may be deleted or redefined.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=47B245
    // Broiler-Human:        PENDING
    internal readonly bool Configurable => (Attributes & JsPropertyAttributes.Configurable) != 0;

    /// <summary>A data property.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=6BACAB
    // Broiler-Human:        PENDING
    internal static JsProperty Data(JsValue value, JsPropertyAttributes attributes) =>
        new() { Value = value, Attributes = attributes };

    /// <summary>An accessor property.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=48D7CF
    // Broiler-Human:        PENDING
    internal static JsProperty Accessor(JsObject? getter, JsObject? setter, JsPropertyAttributes attributes) =>
        new()
        {
            Value = JsValue.Undefined,
            Getter = getter,
            Setter = setter,
            Attributes = attributes | JsPropertyAttributes.Accessor,
        };
}

/// <summary>
/// An ordinary object: a prototype, an extensible flag and an ordered map of own properties.
/// </summary>
/// <remarks>
/// <para>
/// <b>Own-property order is the specification's and not the hash table's.</b>
/// <c>OwnPropertyNames</c> yields array-index keys in ascending numeric order first and every other
/// key in the order it was created, which is what <c>for…in</c>, <c>Object.keys</c> and
/// <c>JSON.stringify</c> all observe. A dictionary alone cannot promise that after a delete, so
/// insertion order is kept in a list beside it and a deleted entry is tombstoned rather than
/// removed.
/// </para>
/// <para>
/// <b>Getting and setting a property is not on this type.</b> Both can run guest code through an
/// accessor, and running guest code needs a frame, a fuel charge and a place to put an exception.
/// The engine owns all three, so the engine owns <c>Get</c> and <c>Set</c> and this type owns only
/// what the specification calls the ordinary internal methods over own properties.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=60E350
// Broiler-Human:        PENDING
internal class JsObject
{
    // The layout: a shared shape, or a table this object owns, over which the shape is a token made when a
    // lookup first wants one. An object with neither has no property yet.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=0BF1C8
    // Broiler-Falsified-If: it is the shape of an object laid out otherwise, or stays after a change to a table this object owns
    // Broiler-Human:        PENDING
    private JsShape? shape;

    /// <summary>Where the slots are once they are in a block of the instance's own memory, or null while they are here.</summary>
    /// <remarks>
    /// A native run moves the ordinary objects and arrays it works with there (stage NAT-7), and this object goes on as the block's stand-in. <see cref="slots"/> is empty from
    /// then on and <see cref="shape"/> null, and the shape is the block's to say: emitted code adds properties without telling this object.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=045563
    // Broiler-Falsified-If: it is set while a slot of this object still holds a value, or is another object's
    // Broiler-Human:        PENDING
    private protected JsLaid? laid;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=B0924E
    // Broiler-Human:        PENDING
    private JsNameTable? own;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=737306
    // Broiler-Human:        PENDING
    private JsValue[] slots = [];

    /// <summary>The slots of an object that has them here: none for a laid one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F66A6F
    // Broiler-Human:        PENDING
    internal ReadOnlySpan<JsValue> NearSlots => slots;

    // The empty shapes of the objects that inherit from this one, by kind, once one has a property.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=3C0FD3
    // Broiler-Human:        PENDING
    private JsShape?[]? heirs;

    // Whether an object inherits from this one or did, so that remembered lookups may have passed through it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=1EF216
    // Broiler-Falsified-If: an object is another's prototype and this is not set
    // Broiler-Human:        PENDING
    private bool inherited;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=F81DF9
    // Broiler-Human:        PENDING
    private JsObject? prototype;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=08F265
    // Broiler-Human:        PENDING
    private bool extensible = true;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=1CB525
    // Broiler-Human:        PENDING
    private string className;

    /// <summary>
    /// The values every <c>WeakMap</c> holds under this object as its key, or <see langword="null"/>
    /// while it is the key of none (JSC-260).
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=75767A
    // Broiler-Human:        PENDING
    internal JsWeakEntries? WeakEntries;

    /// <summary>The entry of <see cref="JsMemory"/>'s table this object was last given, which may be another's by now, or zero.</summary>
    internal int Listed;

    /// <summary>Creates an object with the given prototype.</summary>
    /// <remarks>
    /// <b>The field is written and not the property.</b> <see cref="Prototype"/> is virtual, and a
    /// virtual call from a constructor reaches an override before the derived type's own fields are
    /// assigned - which for <see cref="JsProxy"/> would be a trap call against a null realm. Every
    /// object starts with an ordinary prototype whether or not it is exotic, so the field is the
    /// right thing to write anyway.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=AF709F
    // Broiler-Human:        PENDING
    internal JsObject(JsObject? prototype, string className = "Object")
    {
        this.prototype = prototype;
        this.className = className;

        if (prototype is not null)
        {
            prototype.Inherit();
        }
    }

    /// <summary>The object's prototype, or <see langword="null"/> at the end of a chain.</summary>
    /// <remarks>
    /// <b>It is virtual because <c>[[GetPrototypeOf]]</c> and <c>[[SetPrototypeOf]]</c> are internal
    /// methods and not a field</b>, which only <see cref="JsProxy"/> makes visible: a proxy answers
    /// them with guest code. The storage is a field of this class rather than an auto-property
    /// because a derived type overriding the pair still needs somewhere for <c>base</c> to keep an
    /// ordinary answer.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=313942
    // Broiler-Human:        PENDING
    internal virtual JsObject? Prototype
    {
        get => prototype;
        set
        {
            if (ReferenceEquals(prototype, value))
            {
                return;
            }

            // A shape says which prototype its objects have.
            if (own is null && Shape is { Count: > 0 })
            {
                TakeTable();
            }

            prototype = value;

            if (value is not null)
            {
                value.Inherit();
            }

            Relaid();
        }
    }

    /// <summary>Whether new own properties may be added.</summary>
    /// <remarks>
    /// Virtual for the same reason <see cref="Prototype"/> is: reading it is
    /// <c>[[IsExtensible]]</c> and clearing it is <c>[[PreventExtensions]]</c>, and a
    /// <see cref="JsProxy"/> answers both through its handler.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=573582
    // Broiler-Human:        PENDING
    internal virtual bool Extensible
    {
        get => extensible;
        set
        {
            extensible = value;
            laid?.Memory.Close(this);
        }
    }

    /// <summary>
    /// The specification's <c>[[Class]]</c>, which <c>Object.prototype.toString</c> reports.
    /// </summary>
    /// <remarks>
    /// <b>It is virtual because the tag is derived from an object's internal SLOTS, and one object
    /// kind has none.</b> A <see cref="JsProxy"/> is not a Date because its target is one - it has
    /// no <c>[[DateValue]]</c> - so the language gives it one of three tags rather than its target's,
    /// and it derives them when asked rather than storing one.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=A9A0F6
    // Broiler-Human:        PENDING
    internal virtual string ClassName
    {
        get => className;
        set => className = value;
    }

    /// <summary>Whether this object may be called.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=72C1AD
    // Broiler-Human:        PENDING
    internal virtual bool IsCallable => false;

    /// <summary>Whether this object may be constructed with <c>new</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=F70761
    // Broiler-Human:        PENDING
    internal virtual bool IsConstructor => false;

    /// <summary>
    /// Whether this object has an <c>[[IsHTMLDDA]]</c> internal slot (ECMA-262 Annex B.3.6).
    /// </summary>
    /// <remarks>
    /// <b>No guest can make one.</b> Only <see cref="JsHostRealm.NewHtmlDdaObject"/> does, so an
    /// object answers true only where an embedder put one in the realm: the conformance harness's
    /// <c>$262.IsHTMLDDA</c>. <c>ToBoolean</c>, <c>typeof</c> and <c>==</c> against <c>null</c> or
    /// <c>undefined</c> read it, and nothing else does, which is all the annex changes.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=40F698
    // Broiler-Human:        PENDING
    internal virtual bool IsHtmlDda => false;

    /// <summary>How many own properties this object has, indexed elements included.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=9FD5C3
    // Broiler-Human:        PENDING
    internal virtual int OwnPropertyCount => own?.Live ?? Shape?.Count ?? 0;

    /// <summary>Reads one own property.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=DACA13
    // Broiler-Human:        PENDING
    internal virtual bool TryGetOwnProperty(string key, out JsProperty property)
    {
        var at = Find(key, out var attributes);

        if (at >= 0)
        {
            property = Read(at, attributes);
            return true;
        }

        property = default;
        return false;
    }

    // ---- the layout ----------------------------------------------------------------------------------

    /// <summary>What kind of shapes this object's are.</summary>
    /// <remarks>
    /// A type that answers an own string key from anywhere but its slots has a kind of its own or is
    /// <see cref="JsShapeKind.Exotic"/>, which is what a type that says nothing here is.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C46855
    // Broiler-Falsified-If: a type whose own-property members are not this class's answers Plain
    // Broiler-Human:        PENDING
    internal virtual JsShapeKind LayoutKind => GetType() == typeof(JsObject) ? JsShapeKind.Plain : JsShapeKind.Exotic;

    /// <summary>The shape now, or null for an object that has none a lookup may have seen.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D9AF3F
    // Broiler-Falsified-If: it is a shape the object had before its last change of layout
    // Broiler-Human:        PENDING
    internal JsShape? Shape => laid is null ? shape : laid.Memory.ShapeOf(this);

    /// <summary>The place of a laid object, or null for one whose slots are here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F0CB50
    // Broiler-Human:        PENDING
    internal JsLaid? Laid => laid;

    /// <summary>The shape of an object whose slots are here, or null: for one that has none, and for every laid one.</summary>
    /// <remarks>What the bytecode form compares, so that where the slots of an object are is no question it asks.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=58055C
    // Broiler-Falsified-If: it is not null for a laid object
    // Broiler-Human:        PENDING
    internal JsShape? Near => shape;

    /// <summary>A slot of an object whose slots are here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=029537
    // Broiler-Falsified-If: the caller did not find the shape by Near
    // Broiler-Human:        PENDING
    internal ref JsValue NearSlot(int at) => ref slots[at];

    /// <summary>The prototype as it is stored, asked of nobody.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=28E5BB
    // Broiler-Human:        PENDING
    internal JsObject? StoredPrototype => prototype;

    /// <summary>Whether a property may be added to the object without anybody else having to hear of it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=916AAF
    // Broiler-Falsified-If: it says so of a prototype, or of an object that takes no property
    // Broiler-Human:        PENDING
    internal bool GrowsAlone => extensible && !inherited && own is null;

    /// <summary>How many slots are in use, those of deleted properties among them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=572771
    // Broiler-Human:        PENDING
    internal int SlotCount => own?.Used ?? Shape?.Count ?? 0;

    /// <summary>Moves the epoch if another object may have found something, or nothing, here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=8BFD2E
    // Broiler-Falsified-If: an object that has served as a prototype has changed and the epoch stands
    // Broiler-Human:        PENDING
    private protected void Inherited()
    {
        if (inherited)
        {
            JsShape.Advance();
        }
    }

    /// <summary>Notes that something holds this object weakly, and has to find this one and no other as long as the guest's object lives.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B2C7DE
    // Broiler-Human:        PENDING
    internal void Identify() => identified = true;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=251B37
    // Broiler-Human:        PENDING
    private bool identified;

    /// <summary>Whether a stand-in of the same block, made when this one is gone, would be as good: it has nothing the block has not, and nobody would tell.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=64C446
    // Broiler-Falsified-If: it says so of an object with a state of its own, or whose identity somebody who does not hold it remembers
    // Broiler-Human:        PENDING
    internal bool IsReplaceable => laid is not null && IsAllItSays;

    /// <summary>Whether there is nothing to the object but its kind, its shape, its slots and its elements, and nobody remembers which object it is.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=390984
    // Broiler-Falsified-If: an object made of those alone could be told from this one by somebody who does not hold this one
    // Broiler-Human:        PENDING
    internal bool IsAllItSays =>
        Shape is { } known && known.IsShared(out _) && ReferenceEquals(known.Prototype, prototype) && own is null && symbols is null && privates is null && WeakEntries is null && heirs is null && !identified && !inherited && !watched && extensible &&
        (GetType() == typeof(JsObject) ? ReferenceEquals(className, "Object") : this is JsArray { LengthWritable: true });

    // Notes that another object has this one for its prototype.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=006CC9
    // Broiler-Falsified-If: emitted code may still add a property to a prototype by itself
    // Broiler-Human:        PENDING
    internal void Inherit()
    {
        if (!inherited)
        {
            inherited = true;
            laid?.Memory.Close(this);
        }
    }

    /// <summary>The object as the stand-in of a block that was made without one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D5756E
    // Broiler-Human:        PENDING
    internal JsObject(JsObject? prototype, JsLaid laid, string className = "Object") : this(prototype, className) => this.laid = laid;

    /// <summary>Has the slots be where they were copied to.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=29834B
    // Broiler-Falsified-If: a slot was not copied, or a value is still read from here
    // Broiler-Human:        PENDING
    internal virtual void Move(JsLaid place)
    {
        laid = place;
        shape = null;
        slots = [];
    }

    // Has the object be of another shape, or of none that is known.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A5D41C
    // Broiler-Human:        PENDING
    private void Reshape(JsShape? next)
    {
        if (laid is null)
        {
            shape = next;
            return;
        }

        laid.Memory.Reshape(this, next);
    }

    // Makes room for the slot behind the last.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=277912
    // Broiler-Human:        PENDING
    private void Room(int at, int first)
    {
        if (laid is not null)
        {
            laid.Memory.Room(this, at, first);
        }
        else if (at == slots.Length)
        {
            Array.Resize(ref slots, at == 0 ? first : at * 2);
        }
    }

    /// <summary>The shape for a lookup to remember, made if need be, or null for an object nothing is remembered about.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=775202
    // Broiler-Falsified-If: the shape answered is another object's of another layout
    // Broiler-Human:        PENDING
    internal JsShape? Seen()
    {
        if (LayoutKind == JsShapeKind.Exotic)
        {
            return null;
        }

        if (Shape is { } known)
        {
            return known;
        }

        var made = own is not null ? JsShape.Token(own, prototype) : Rooted();
        Reshape(made);
        return made;
    }

    /// <summary>A new ordinary object, already in the layout every such object under the prototype starts in.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=2F1CC7
    // Broiler-Human:        PENDING
    internal static JsObject Fresh(JsObject prototype)
    {
        var made = new JsObject(prototype);
        made.shape = made.Rooted();
        return made;
    }

    /// <summary>The value in a slot.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=728A75
    // Broiler-Falsified-If: the slot is not one of the shape the caller compared
    // Broiler-Human:        PENDING
    internal JsValue Slot(int at) => laid is null ? slots[at] : laid.Memory.ReadField(this, at);

    /// <summary>Has the epoch move when a slot of this object is next written.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=964AEC
    // Broiler-Human:        PENDING
    internal void Watch()
    {
        if (!watched)
        {
            // Nobody else has its shape from here on, so that no write takes a way an instruction remembers from before.
            if (own is null)
            {
                TakeTable();
            }
            else
            {
                Reshape(null);
            }

            watched = true;
        }
    }

    /// <summary>Whether a write of a slot has to be seen, and must not be remembered.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4E4D98
    // Broiler-Human:        PENDING
    internal bool IsWatched => watched;

    /// <summary>Whether it is worth being watched: an object that is written again and again would have everybody forget everything each time.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3E055D
    // Broiler-Human:        PENDING
    internal bool MayBeWatched => breaks < MostBreaks;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3F8292
    // Broiler-Human:        PENDING
    private const byte MostBreaks = 8;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=91584F
    // Broiler-Human:        PENDING
    private byte breaks;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=82F8B1
    // Broiler-Human:        PENDING
    private bool watched;

    /// <summary>The empty shape of the objects of a kind under a prototype.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=8AC756
    // Broiler-Falsified-If: the shape answered is of another kind or prototype
    // Broiler-Human:        PENDING
    internal static JsShape RootUnder(JsObject prototype, JsShapeKind kind)
    {
        prototype.Inherit();
        var heirs = prototype.heirs ??= new JsShape?[(int)JsShapeKind.Exotic + 1];
        return heirs[(int)kind] ??= JsShape.Root(prototype, kind);
    }

    /// <summary>Writes a slot the caller knows the object to have.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=BBAA3E
    // Broiler-Falsified-If: the slot is not one of the shape the caller compared
    // Broiler-Human:        PENDING
    internal void Put(int at, in JsValue value)
    {
        if (watched)
        {
            // What an instruction remembers of a slot's value is over.
            Unwatch();
            JsShape.Advance();
        }

        if (laid is null)
        {
            slots[at] = value;
            return;
        }

        laid.Memory.WriteField(this, at, in value);
    }

    /// <summary>Where an own data property is, and whether it may be written, or minus one for none and minus two for an accessor.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=F9C569
    // Broiler-Falsified-If: it answers a slot for an accessor, or says a read-only property may be written
    // Broiler-Human:        PENDING
    internal int FindData(string key, out bool writable)
    {
        var at = Find(key, out var attributes);
        writable = (attributes & JsPropertyAttributes.Writable) != 0;
        return at >= 0 && (attributes & JsPropertyAttributes.Accessor) != 0 ? -2 : at;
    }

    /// <summary>The slot an own accessor's getter and setter are in, or minus one where there is no accessor of that name.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E46B6F
    // Broiler-Human:        PENDING
    internal int FindAccessor(string key) => Find(key, out var attributes) is var at and >= 0 && (attributes & JsPropertyAttributes.Accessor) != 0 ? at : -1;

    /// <summary>Adds the property that leads from this object's shape to <paramref name="next"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=28622C
    // Broiler-Falsified-If: the object did not have the shape next was reached from, or could not take a property
    // Broiler-Human:        PENDING
    internal void Grow(JsShape next, JsValue value)
    {
        var at = next.Count - 1;

        if (laid is null)
        {
            if (at == slots.Length)
            {
                Array.Resize(ref slots, at == 0 ? next.Likely : at * 2);
            }

            slots[at] = value;
            shape = next;
        }
        else
        {
            Room(at, next.Likely);
            Put(at, in value);
            Reshape(next);
        }

        if (inherited)
        {
            JsShape.Advance();
        }
    }

    /// <summary>The empty shape of an object of this one's kind and prototype, or null where it has to own its table.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=4C9DC4
    // Broiler-Falsified-If: the shape answered is of another kind or prototype than the object's
    // Broiler-Human:        PENDING
    private JsShape? Rooted()
    {
        if (prototype is null)
        {
            return null;
        }

        var heirs = prototype.heirs ??= new JsShape?[(int)JsShapeKind.Exotic + 1];
        return heirs[(int)LayoutKind] ??= JsShape.Root(prototype, LayoutKind);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=3B2443
    // Broiler-Falsified-If: it answers a slot whose key is another, or a slot past the object's own count
    // Broiler-Human:        PENDING
    private int Find(string key, out JsPropertyAttributes attributes)
    {
        var known = own is null ? Shape : null;
        var names = own ?? known?.Names;

        if (names is not null)
        {
            var at = names.Find(key, known?.Count ?? own!.Used);

            if (at >= 0)
            {
                attributes = names.Attributes[at];
                return at;
            }
        }

        attributes = default;
        return -1;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=8F666B
    // Broiler-Human:        PENDING
    private JsProperty Read(int at, JsPropertyAttributes attributes)
    {
        if ((attributes & JsPropertyAttributes.Accessor) == 0)
        {
            return JsProperty.Data(Slot(at), attributes);
        }

        var pair = Slot(at).AsAccessor();
        return JsProperty.Accessor(pair.Getter, pair.Setter, attributes);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=C5668B
    // Broiler-Human:        PENDING
    private static JsValue Held(in JsProperty property) =>
        property.IsAccessor ? JsValue.Accessor(new JsAccessorPair(property.Getter, property.Setter)) : property.Value;

    /// <summary>Leaves the shared shapes for a table of this object's own.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=F12A23
    // Broiler-Falsified-If: the table shares an array with the shape the object leaves
    // Broiler-Human:        PENDING
    private void TakeTable()
    {
        var known = Shape;
        own = known is null ? new JsNameTable() : known.Names.Copy(known.Count);
        Reshape(null);
    }

    /// <summary>After a change of layout: what was remembered about this object, or through it, is forgotten.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=5A56FA
    // Broiler-Falsified-If: a remembered lookup still matches the object, or one that inherits from it
    // Broiler-Human:        PENDING
    private void Relaid()
    {
        Reshape(null);

        if (inherited || watched)
        {
            Unwatch();
            JsShape.Advance();
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A956E4
    // Broiler-Human:        PENDING
    private void Unwatch()
    {
        if (watched)
        {
            watched = false;
            breaks++;
        }
    }

    /// <summary>Whether this object has the named own property.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=83EE39
    // Broiler-Human:        PENDING
    internal bool HasOwnProperty(string key) => TryGetOwnProperty(key, out _);

    /// <summary>
    /// The own properties keyed by a Symbol, which are a separate table on purpose.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>A second dictionary rather than one keyed by "a String or a Symbol".</b> The cheap
    /// alternative — encoding a Symbol as a String nobody would write — is forgeable, because every
    /// String a program can imagine is a String a program can write; and widening the key type of
    /// the one table would change the type of every property operation in the profile for the sake
    /// of a table most objects never have. This one is allocated only when a Symbol key is first
    /// stored, so an object with no Symbol-keyed property carries a null field and nothing else.
    /// </para>
    /// <para>
    /// <b>Order is insertion order and is separate from the String keys'.</b> The language
    /// enumerates String keys and then Symbol keys, never interleaved, so two tables is also what
    /// the ordering rule wants.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=C844D2
    // Broiler-Human:        PENDING
    private List<(JsSymbol Key, JsProperty Property)>? symbols;

    // Whether that list is another object's too, as it is for every `arguments` of a realm. It is copied before it is changed.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=530D9B
    // Broiler-Human:        PENDING
    private bool sharesSymbols;

    /// <summary>Gives an object that has no Symbol-keyed property yet those of <paramref name="list"/>, which other objects have as well and nobody changes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=87E757
    // Broiler-Human:        PENDING
    internal void ShareSymbols(List<(JsSymbol Key, JsProperty Property)> list) => (symbols, sharesSymbols) = (list, true);

    // The list to change, which is this object's alone.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=426958
    // Broiler-Falsified-If: a Symbol-keyed property set on one object, or deleted from it, changes another's
    // Broiler-Human:        PENDING
    private List<(JsSymbol Key, JsProperty Property)> OwnSymbols()
    {
        if (watched)
        {
            // A function says by one of them what is an instance of it.
            Unwatch();
            JsShape.Advance();
        }

        if (symbols is null || sharesSymbols)
        {
            (symbols, sharesSymbols) = ([.. symbols ?? []], false);
        }

        return symbols;
    }

    /// <summary>Whether any own property here is keyed by a Symbol.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C16A10
    // Broiler-Human:        PENDING
    internal bool HasSymbols => symbols is { Count: > 0 };

    /// <summary>Reads one Symbol-keyed own property.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=67E2E2
    // Broiler-Human:        PENDING
    internal virtual bool TryGetOwnSymbol(JsSymbol key, out JsProperty property)
    {
        if (symbols is not null)
        {
            foreach (var (candidate, stored) in symbols)
            {
                if (ReferenceEquals(candidate, key))
                {
                    property = stored;
                    return true;
                }
            }
        }

        property = default;
        return false;
    }

    /// <summary>Defines or redefines one Symbol-keyed own property.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=45A092
    // Broiler-Human:        PENDING
    internal virtual void SetOwnSymbol(JsSymbol key, JsProperty property)
    {
        var list = OwnSymbols();

        for (var at = 0; at < list.Count; at++)
        {
            if (ReferenceEquals(list[at].Key, key))
            {
                list[at] = (key, property);
                return;
            }
        }

        list.Add((key, property));
    }

    /// <summary>Removes one Symbol-keyed own property.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=FFFAEA
    // Broiler-Human:        PENDING
    internal virtual bool DeleteOwnSymbol(JsSymbol key)
    {
        if (symbols is null)
        {
            return true;
        }

        for (var at = 0; at < symbols.Count; at++)
        {
            if (!ReferenceEquals(symbols[at].Key, key))
            {
                continue;
            }

            if (!symbols[at].Property.Configurable)
            {
                return false;
            }

            OwnSymbols().RemoveAt(at);
            return true;
        }

        return true;
    }

    /// <summary>Every Symbol-keyed own property key, in the order they were defined.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=CFC2AC
    // Broiler-Human:        PENDING
    internal virtual List<JsSymbol> OwnSymbolKeys()
    {
        var keys = new List<JsSymbol>();

        if (symbols is not null)
        {
            foreach (var (key, _) in symbols)
            {
                keys.Add(key);
            }
        }

        return keys;
    }

    /// <summary>
    /// Every own key of both kinds, which is the specification's <c>[[OwnPropertyKeys]]</c>.
    /// </summary>
    /// <remarks>
    /// <b>One method rather than the two above called in turn, and the difference is a trap
    /// call.</b> For an ordinary object this is exactly the concatenation and exists only for
    /// tidiness; for a <see cref="JsProxy"/> it is the operation the language actually names, and
    /// asking for the String keys and then the Symbol keys would run the <c>ownKeys</c> trap TWICE
    /// - which is observable, and which would let the two halves of one answer disagree.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=536D5A
    // Broiler-Human:        PENDING
    internal virtual List<JsValue> OwnKeys()
    {
        var keys = new List<JsValue>();

        foreach (var key in OwnPropertyNames())
        {
            keys.Add(JsValue.String(key));
        }

        foreach (var key in OwnSymbolKeys())
        {
            keys.Add(JsValue.Symbol(key));
        }

        return keys;
    }

    /// <summary>
    /// The private elements a class installed on this object, which are NOT properties.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>A THIRD table, and the reason is every reflection surface in the profile.</b>
    /// <c>Object.keys</c>, <c>Object.getOwnPropertyNames</c>,
    /// <c>Object.getOwnPropertySymbols</c>, <c>Reflect.ownKeys</c>, <c>JSON.stringify</c>,
    /// <c>for…in</c>, the spread of an object literal and <c>Object.assign</c> all walk the two
    /// tables above. Storing a private element in either of them would have made every one of those
    /// a way out for a field the class meant to keep, and closing them one at a time would have
    /// meant each new surface had to remember. There is nothing to remember when the storage is
    /// somewhere they do not look.
    /// </para>
    /// <para>
    /// <b>It is a list and not a dictionary because a private name is compared by identity and
    /// there are never many.</b> A class body declares as many private names as it has lines, and
    /// the walk is the same one the Symbol table already does for the same reason.
    /// </para>
    /// <para>
    /// <b>A <see cref="JsProperty"/> holds the element, and the attribute bits mean what they say.</b>
    /// A private field is writable; a private method is not, which is what makes <c>this.#m = 1</c>
    /// a <c>TypeError</c>; a private accessor is an accessor pair. None of them is ever enumerable
    /// or configurable, because nothing enumerates them and nothing may delete one.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=1CE10F
    // Broiler-Human:        PENDING
    private List<(JsSymbol Name, JsProperty Element)>? privates;

    /// <summary>Reads one private element.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=61865C
    // Broiler-Human:        PENDING
    internal bool TryGetPrivate(JsSymbol name, out JsProperty element)
    {
        if (privates is not null)
        {
            foreach (var (candidate, stored) in privates)
            {
                if (ReferenceEquals(candidate, name))
                {
                    element = stored;
                    return true;
                }
            }
        }

        element = default;
        return false;
    }

    /// <summary>Whether this object carries a private element of that name.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=689D5F
    // Broiler-Human:        PENDING
    internal bool HasPrivate(JsSymbol name) => TryGetPrivate(name, out _);

    /// <summary>Installs or replaces one private element.</summary>
    /// <remarks>
    /// <b>It never consults <see cref="Extensible"/>.</b> A private element is installed by the
    /// class's own construction, before the object reaches any code that could have frozen it, and
    /// a frozen instance still carries the fields its class gave it - which is what
    /// <c>Object.freeze(new C())</c> has to keep true for a class with private state.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=584929
    // Broiler-Human:        PENDING
    internal void SetPrivate(JsSymbol name, JsProperty element)
    {
        privates ??= [];

        for (var at = 0; at < privates.Count; at++)
        {
            if (ReferenceEquals(privates[at].Name, name))
            {
                privates[at] = (name, element);
                return;
            }
        }

        privates.Add((name, element));
    }

    /// <summary>Defines a Symbol-keyed data property with the built-in attribute set.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=A52222
    // Broiler-Human:        PENDING
    internal void DefineBuiltIn(JsSymbol key, JsValue value) =>
        SetOwnSymbol(key, JsProperty.Data(value, JsPropertyAttributes.BuiltIn));

    /// <summary>
    /// Defines or redefines one own property, with no regard for writability or extensibility.
    /// </summary>
    /// <remarks>
    /// This is the unchecked form the engine's own construction uses - intrinsics, literals and
    /// anything the specification defines rather than assigns. The checked form the language
    /// exposes is <c>Object.defineProperty</c>, which validates against the current descriptor
    /// first and then calls this.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=BB5F05
    // Broiler-Human:        PENDING
    internal virtual void SetOwnProperty(string key, JsProperty property)
    {
        var at = Find(key, out var attributes);

        if (at >= 0)
        {
            if (attributes != property.Attributes)
            {
                if (own is null)
                {
                    TakeTable();
                }

                own!.Attributes[at] = property.Attributes;
                Relaid();
            }

            Put(at, Held(in property));
            return;
        }

        if (own is null)
        {
            if ((Shape ?? Rooted())?.With(key, property.Attributes) is { } next)
            {
                Grow(next, Held(in property));
                return;
            }

            TakeTable();
        }

        // A KEY DELETED AND DEFINED AGAIN IS A NEW PROPERTY, created last: the delete took it out
        // of the table, so it is appended rather than revived where it was. Until 2026-10-03 it
        // took its old place back, and `Object.keys` and `for … in` listed it there (JSC-247).
        at = own!.Add(key, property.Attributes);

        Room(at, 4);
        Put(at, Held(in property));
        Relaid();
    }

    /// <summary>Removes one own property.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=AE836B
    // Broiler-Human:        PENDING
    internal virtual bool DeleteOwnProperty(string key)
    {
        var at = Find(key, out var attributes);

        if (at < 0)
        {
            return true;
        }

        if ((attributes & JsPropertyAttributes.Configurable) == 0)
        {
            return false;
        }

        if (own is null)
        {
            TakeTable();
        }

        own!.Remove(at);
        Put(at, default);

        // The tombstones are dropped once they outnumber the live entries, so that deleting and
        // defining one key again and again holds memory in proportion to the object, not to the
        // number of times it was done.
        if (own.Used > 16 && own.Used > 2 * own.Live)
        {
            Compact();
        }

        Relaid();
        return true;
    }

    /// <summary>Drops the deleted entries and renumbers the slots, keeping the order.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=0D4631
    // Broiler-Human:        PENDING
    private void Compact()
    {
        var kept = new JsNameTable();
        var values = new JsValue[Math.Max(4, own!.Live)];

        for (var at = 0; at < own.Used; at++)
        {
            if (own.Keys[at] is { } key)
            {
                values[kept.Add(key, own.Attributes[at])] = Slot(at);
            }
        }

        var used = own.Used;
        own = kept;

        if (laid is null)
        {
            slots = values;
            return;
        }

        for (var at = 0; at < used; at++)
        {
            Put(at, at < kept.Used ? values[at] : default);
        }
    }

    /// <summary>
    /// Every own property name, array indices first in ascending numeric order.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=DF1248
    // Broiler-Human:        PENDING
    internal virtual List<string> OwnPropertyNames()
    {
        var indices = new List<string>();
        var rest = new List<string>();
        CollectOwnNames(indices, rest);
        SortIndexKeys(indices);
        indices.AddRange(rest);
        return indices;
    }

    /// <summary>Appends this object's stored keys, splitting index keys from the rest.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=840C14
    // Broiler-Human:        PENDING
    private protected void CollectOwnNames(List<string> indices, List<string> rest)
    {
        var known = own is null ? Shape : null;

        if ((own ?? known?.Names) is not { } names)
        {
            return;
        }

        var count = own?.Used ?? known!.Count;

        for (var at = 0; at < count; at++)
        {
            if (names.Keys[at] is not { } key)
            {
                continue;
            }

            if (IsArrayIndex(key, out _))
            {
                indices.Add(key);
            }
            else
            {
                rest.Add(key);
            }
        }
    }

    /// <summary>Orders array-index keys the way the specification orders them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=7896E9
    // Broiler-Human:        PENDING
    private protected static void SortIndexKeys(List<string> keys) =>
        keys.Sort(static (left, right) =>
        {
            IsArrayIndex(left, out var a);
            IsArrayIndex(right, out var b);
            return a.CompareTo(b);
        });

    /// <summary>Defines a data property with the built-in attribute set.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=443962
    // Broiler-Human:        PENDING
    internal void DefineBuiltIn(string key, JsValue value) =>
        SetOwnProperty(key, JsProperty.Data(value, JsPropertyAttributes.BuiltIn));

    /// <summary>Defines a data property that nothing may change.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=1E22FA
    // Broiler-Human:        PENDING
    internal void DefineFrozen(string key, JsValue value) =>
        SetOwnProperty(key, JsProperty.Data(value, JsPropertyAttributes.None));

    /// <summary>Defines an ordinary, assignable, enumerable property.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=100E6F
    // Broiler-Human:        PENDING
    internal void DefineOrdinary(string key, JsValue value) =>
        SetOwnProperty(key, JsProperty.Data(value, JsPropertyAttributes.Default));

    /// <summary>
    /// Whether <paramref name="key"/> is a canonical array index, and what it is.
    /// </summary>
    /// <remarks>
    /// Canonical is the whole of it: <c>"01"</c> and <c>"1.0"</c> and <c>"-0"</c> are ordinary
    /// property names and not indices, because the specification's round trip through
    /// <c>ToString</c> does not produce them. An implementation that parsed the digits and stopped
    /// would answer that <c>a["01"]</c> is <c>a[1]</c>.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=D45414
    // Broiler-Human:        PENDING
    internal static bool IsArrayIndex(string key, out uint value) =>
        NumericKeys.TryParseArrayIndex(key, out value);
}

/// <summary>
/// The mapped <c>arguments</c> object of a sloppy-mode function with a simple parameter list: the
/// specification's arguments exotic object.
/// </summary>
/// <remarks>
/// <para>
/// <b>The parameter map is a row of flags over the frame's own slots, not a second copy of the
/// values.</b> A simple parameter list binds parameter <c>i</c> in slot <c>i</c> of the function's
/// environment record - the frame's copy loop and the compiler's declarations both hold to that -
/// so index <c>i</c> of this object, while it is mapped, IS that slot. A closure that captured the
/// parameter reads the same slot, so both directions of the alias, and every function that reaches
/// either side later, see one value without anything being synchronised.
/// </para>
/// <para>
/// <b>Only the four own-property methods are overridden, and that is the whole exotic object.</b>
/// The engine's <c>[[Get]]</c>, <c>[[Set]]</c> and <c>Object.defineProperty</c> all reach own
/// properties through them, so: a read answers the slot; a write of a data property writes the slot
/// and then disconnects the index if the property is no longer writable; an accessor disconnects it
/// without touching the slot; and a successful delete disconnects it. A descriptor the validation
/// refuses never reaches <see cref="SetOwnProperty"/>, so a refused define leaves the map exactly as
/// it was. The stored value of a mapped index goes stale while it is mapped and is never read.
/// </para>
/// <para>
/// <b>Nothing outside this type can see the map.</b> It has no accessor and no host conversion
/// looks for it; to every other part of the profile this is an object whose class is
/// <c>Arguments</c>.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=0C7FAE
// Broiler-Falsified-If: a mapped index answers a value other than its parameter's current binding, or a deleted, accessor-replaced or non-writable index still writes or reads the parameter
// Broiler-Human:        PENDING
internal sealed class JsMappedArguments : JsObject
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=6AC377
    // Broiler-Human:        PENDING
    private readonly JsEnvironment parameters;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=C028E0
    // Broiler-Human:        PENDING
    private readonly bool[] mapped;

    /// <summary>Creates an arguments object whose map is still empty.</summary>
    /// <param name="prototype">The realm's <c>%Object.prototype%</c>.</param>
    /// <param name="parameters">The environment record the parameters are bound in, which nobody asks for where no index may be mapped.</param>
    /// <param name="count">How many indices may be mapped: the lesser of the two counts.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=892F62
    // Broiler-Human:        PENDING
    internal JsMappedArguments(JsObject? prototype, JsEnvironment? parameters, int count)
        : base(prototype, "Arguments")
    {
        this.parameters = parameters!;
        mapped = count <= 0 ? [] : new bool[count];
    }

    /// <summary>
    /// Connects every index below the mappable count to its parameter, once the indices exist.
    /// </summary>
    /// <remarks>
    /// It is a separate step so the construction's own writes of the actual arguments are ordinary
    /// writes, and cannot touch a slot the frame has already filled with the same value.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=33FFED
    // Broiler-Human:        PENDING
    internal void Connect()
    {
        for (var at = 0; at < mapped.Length && at < parameters.Count; at++)
        {
            mapped[at] = true;
        }
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=362735
    // Broiler-Human:        PENDING
    internal override bool TryGetOwnProperty(string key, out JsProperty property)
    {
        if (!base.TryGetOwnProperty(key, out property))
        {
            return false;
        }

        if (IsMapped(key, out var at))
        {
            property.Value = parameters[at];
        }

        return true;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=AAACF0
    // Broiler-Human:        PENDING
    internal override void SetOwnProperty(string key, JsProperty property)
    {
        base.SetOwnProperty(key, property);

        if (!IsMapped(key, out var at))
        {
            return;
        }

        // AN ACCESSOR DISCONNECTS WITHOUT WRITING, and a data property writes FIRST and
        // disconnects SECOND when it is no longer writable. That order is the specification's:
        // `Object.defineProperty(arguments, "0", { value: 2, writable: false })` leaves the
        // parameter holding 2, and a later write to either side is seen by that side alone. A
        // descriptor with no value arrives here carrying the live value the validation read, so
        // writing it back is a no-op rather than a reset.
        if (property.IsAccessor)
        {
            mapped[at] = false;
            return;
        }

        parameters[at] = property.Value;

        if (!property.Writable)
        {
            mapped[at] = false;
        }
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=DF170B
    // Broiler-Human:        PENDING
    internal override bool DeleteOwnProperty(string key)
    {
        if (!base.DeleteOwnProperty(key))
        {
            return false;
        }

        if (IsMapped(key, out var at))
        {
            mapped[at] = false;
        }

        return true;
    }

    /// <summary>Whether <paramref name="key"/> is an index still connected to its parameter.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=5DDB01
    // Broiler-Human:        PENDING
    private bool IsMapped(string key, out int at)
    {
        if (mapped.Length != 0 && IsArrayIndex(key, out var index) && index < (uint)mapped.Length &&
            mapped[index])
        {
            at = (int)index;
            return true;
        }

        at = 0;
        return false;
    }
}
