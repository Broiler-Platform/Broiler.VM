// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   26
// Annotated:        26/26
// Exempt:           4
// Human-reviewed:   0/26
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  3/10 max
// Unverified:       26
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Collections.Generic;
using System.Runtime.InteropServices;
using Broiler.ECMAScript.Numbers;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>
/// An Array exotic object: dense elements in a list, everything else in the ordinary map.
/// </summary>
/// <remarks>
/// <para>
/// <b>The elements are a list and not map entries.</b> An Array whose indices lived in the
/// ordinary property map would allocate one map entry, one string key and one hash lookup per
/// element, and the benchmarks this profile is built to run are mostly loops over arrays. A hole
/// is <see cref="JsValue.Empty"/> in the list, which is the same marker an uninitialised binding
/// uses and is distinguishable from a stored <c>undefined</c> - a distinction <c>in</c>,
/// <c>hasOwnProperty</c> and <c>for…in</c> all observe.
/// </para>
/// <para>
/// <b>A sparse Array falls back to the map.</b> Writing index 100000 to an empty Array does not
/// allocate 100000 slots: past a growth threshold the index becomes an ordinary property, and the
/// list stays whatever length it reached. That keeps <c>a[1e9] = 1</c> from being an allocation
/// the guest chose.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=1D8A60
// Broiler-Human:        PENDING
internal sealed class JsArray : JsObject
{
    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4FDD6A
    // Broiler-Human:        PENDING
    internal override JsShapeKind LayoutKind => JsShapeKind.Array;

    /// <summary>How far past the dense end a write may reach before the Array goes sparse.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=72848B
    // Broiler-Human:        PENDING
    private const int DenseGrowthSlack = 1024;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=EE9D73
    // Broiler-Human:        PENDING
    private List<JsValue> elements = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=7CB409
    // Broiler-Human:        PENDING
    private uint length;

    /// <summary>Whether <c>length</c> may still move.</summary>
    /// <remarks>
    /// <b>It is a field rather than an ordinary property because <c>length</c> is not an ordinary
    /// property.</b> An Array's length is derived from the elements, so there is nowhere in the
    /// property store for its attributes to live; without this, <c>defineProperty(a, "length",
    /// { writable: false })</c> was accepted, reported as accepted, and then ignored by the next
    /// <c>push</c>. A refusal that reports success is the one answer this profile refuses to give.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=9667EC
    // Broiler-Human:        PENDING
    private bool lengthWritable = true;

    /// <summary>Creates an empty Array.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=A4EEE4
    // Broiler-Human:        PENDING
    internal JsArray(JsObject? prototype) : base(prototype, "Array") { }

    /// <summary>The Array's <c>length</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=8A61F5
    // Broiler-Human:        PENDING
    internal uint Length => laid is null ? length : JsMemory.LengthOf(laid.Block);

    /// <summary>The elements of an array that has them here, or null for a laid one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FBE401
    // Broiler-Human:        PENDING
    internal List<JsValue>? NearElements => elements;

    // The same, for this type to change.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=573ECC
    // Broiler-Human:        PENDING
    private void Reach(uint value)
    {
        if (laid is null)
        {
            length = value;
            return;
        }

        JsMemory.Stretch(laid.Block, value);
    }

    /// <summary>Whether the length may still move.</summary>
    /// <remarks>
    /// A closed length is what makes a write past the end a refusal rather than an extension, and
    /// the engine has to be able to ask before it stores: a store that was silently dropped is a
    /// <c>TypeError</c> in strict code, and only the caller knows the mode.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=AA042B
    // Broiler-Human:        PENDING
    internal bool LengthWritable => lengthWritable;

    /// <summary>How many elements the dense part holds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=471EF6
    // Broiler-Human:        PENDING
    internal int DenseCount => laid is null ? elements.Count : JsMemory.FilledOf(laid.Block);

    /// <summary>Reads the dense element at <paramref name="at"/>, which may be a hole.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=65D7E1
    // Broiler-Human:        PENDING
    internal JsValue DenseAt(int at) => laid is null ? elements[at] : laid.Memory.ReadElement(this, at);

    /// <summary>Whether the dense element at <paramref name="at"/> is no hole, for whoever has no use for its value.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2E1B4D
    // Broiler-Human:        PENDING
    internal bool HasDense(int at) => laid is null ? !elements[at].IsEmpty : JsMemory.HasElement(laid.Block, at);

    /// <summary>
    /// Moves a run of elements to another index at once, or answers false with nothing changed where moving them one after another could ask or tell anybody anything: where one is a hole, which may be
    /// a property held elsewhere or inherited, or where the array would have to grow and may not.
    /// </summary>
    /// <remarks>The caller has made sure that nothing the array inherits from has a property named by an index, if the run goes past the end.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=DAAE74
    // Broiler-Falsified-If: the array differs afterwards from one whose elements were moved one by one
    // Broiler-Human:        PENDING
    internal bool TryShift(int from, int to, int count)
    {
        var dense = DenseCount;

        if (from + count > dense || (to > from && (from + count != dense || dense != Length || to - from > DenseGrowthSlack || !lengthWritable || !Extensible)))
        {
            return false;
        }

        for (var at = System.Math.Min(from, to); at < from + count; at++)
        {
            if (!HasDense(at))
            {
                return false;
            }
        }

        if (laid is not null)
        {
            laid.Memory.ShiftElements(this, from, to, count);
        }
        else
        {
            var reach = System.Math.Max(dense, to + count);
            CollectionsMarshal.SetCount(elements, reach);
            var span = CollectionsMarshal.AsSpan(elements);
            span.Slice(from, count).CopyTo(span[to..]);

            if (to > dense)
            {
                span[dense..to].Fill(JsValue.Empty);
            }
        }

        Inherited();

        if (to + count > Length)
        {
            Reach((uint)(to + count));
        }

        return true;
    }

    /// <summary>Drops the elements from <paramref name="from"/> on and the length with them, or answers false with nothing changed where dropping one could be refused.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=CAEA90
    // Broiler-Falsified-If: an element that may not be deleted is dropped, or one the array holds elsewhere is left
    // Broiler-Human:        PENDING
    internal bool TryDrop(int from)
    {
        if (!lengthWritable || DenseCount != Length || from > DenseCount)
        {
            return false;
        }

        for (var at = from; at < DenseCount; at++)
        {
            if (!HasDense(at))
            {
                return false;
            }
        }

        Cut(from);
        Reach((uint)from);
        return true;
    }

    // Writes an element that is there, puts one behind the last, and drops those from one on.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=20FD84
    // Broiler-Falsified-If: an element of another array, or one past those there are, is written
    // Broiler-Human:        PENDING
    private void SetDense(int at, in JsValue value)
    {
        if (laid is null)
        {
            elements[at] = value;
            return;
        }

        laid.Memory.WriteElement(this, at, in value);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=CC0C34
    // Broiler-Human:        PENDING
    private void Append(in JsValue value)
    {
        if (laid is null)
        {
            elements.Add(value);
            return;
        }

        laid.Memory.AddElement(this, in value);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6CE36F
    // Broiler-Human:        PENDING
    private void Cut(int from)
    {
        if (laid is null)
        {
            elements.RemoveRange(from, elements.Count - from);
            return;
        }

        JsMemory.CutElements(laid.Block, from);
    }

    /// <summary>The array as the stand-in of a block that was made without one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=93498A
    // Broiler-Human:        PENDING
    internal JsArray(JsObject? prototype, JsLaid laid) : base(prototype, laid, "Array") => elements = null!;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=92E834
    // Broiler-Falsified-If: an element was not copied, or a value is still read from here
    // Broiler-Human:        PENDING
    internal override void Move(JsLaid place)
    {
        base.Move(place);
        elements = null!;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=5F2F85
    // Broiler-Human:        PENDING
    internal override int OwnPropertyCount
    {
        get
        {
            var count = base.OwnPropertyCount + 1;

            var dense = DenseCount;

            for (var at = 0; at < dense; at++)
            {
                if (!DenseAt(at).IsEmpty)
                {
                    count++;
                }
            }

            return count;
        }
    }

    /// <summary>Appends one element.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=699CD0
    // Broiler-Human:        PENDING
    internal void Push(JsValue value)
    {
        if (elements is not null && length == elements.Count)
        {
            elements.Add(value);
            length++;
            return;
        }

        var reached = Length;

        if (reached == DenseCount)
        {
            Append(in value);
            Reach(reached + 1);
            return;
        }

        SetIndex(reached, value);
    }

    /// <summary>Sets the Array's length, dropping or extending as the specification requires.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=65E131
    // Broiler-Human:        PENDING
    internal void SetLength(uint value) => _ = TrySetLength(value);

    /// <summary>Sets the length, and answers whether it got all the way there.</summary>
    /// <remarks>
    /// <para>
    /// <b>A SHORTENING DELETES FROM THE TOP DOWN AND STOPS AT THE FIRST ELEMENT IT MAY NOT
    /// DELETE.</b> `Object.defineProperty(a, "1", {configurable: false})` makes index 1 permanent,
    /// and the language says a later `a.length = 0` deletes index 2, fails at index 1, and leaves
    /// the length at 2 — a partial result rather than either extreme. Truncating regardless would
    /// destroy a property the program was promised, and refusing outright would leave a length
    /// nobody could shrink at all.
    /// </para>
    /// <para>
    /// <b>IT VISITS THE INDICES THE ARRAY HOLDS, NOT EVERY INDEX BETWEEN THE TWO LENGTHS</b>
    /// <i>(corrected: JSC-268)</i>. It walked down from the old length one index at a time, formatting
    /// each as a key, so `a[987654321] = 1; a.length = 8` made about a billion lookups that charged
    /// no fuel and polled no clock - an operation its wall clock could not end. Only a property the
    /// map holds can refuse deletion, so the highest such index at or past the new length is where
    /// the walk would have stopped; everything above it goes, and the result is the same.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=7DEBBD
    // Broiler-Human:        PENDING
    internal bool TrySetLength(uint value)
    {
        if (value >= Length)
        {
            Reach(value);
            return true;
        }

        // THE MAP'S INDICES AT OR PAST THE NEW LENGTH, lowest first. The dense half has no
        // attributes to consult: an element still in it is an ordinary configurable data property,
        // and one that was given attributes has already moved into the map underneath - leaving a
        // HOLE in the dense half at that index. Only the map can refuse.
        var keys = new List<string>();
        CollectOwnNames(keys, []);

        var mapped = new List<uint>();

        foreach (var key in keys)
        {
            if (IsArrayIndex(key, out var at) && at >= value && at < Length)
            {
                mapped.Add(at);
            }
        }

        mapped.Sort();

        var reached = value;

        for (var index = mapped.Count - 1; index >= 0; index--)
        {
            if (base.TryGetOwnProperty(JsNumberFormat.ToUintString(mapped[index]), out var held) &&
                !held.Configurable)
            {
                reached = mapped[index] + 1;
                break;
            }
        }

        foreach (var at in mapped)
        {
            if (at >= reached)
            {
                base.DeleteOwnProperty(JsNumberFormat.ToUintString(at));
            }
        }

        if (DenseCount > reached)
        {
            Cut((int)reached);
        }

        Reach(reached);
        return reached == value;
    }

    /// <summary>Writes one indexed element.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=C06620
    // Broiler-Human:        PENDING
    internal void SetIndex(uint at, JsValue value)
    {
        // THE SAME REFUSAL AS THE ONE ABOVE, on the fast path the engine reaches directly. A write
        // that would extend a length nobody may move is not a write.
        if (!lengthWritable && at >= Length)
        {
            return;
        }

        var dense = DenseCount;

        if (at < dense)
        {
            SetDense((int)at, in value);
        }
        else if (at <= (ulong)dense + DenseGrowthSlack && at < int.MaxValue)
        {
            for (; dense < at; dense++)
            {
                Append(JsValue.Empty);
            }

            Append(in value);
        }
        else
        {
            base.SetOwnProperty(JsNumberFormat.ToUintString(at), JsProperty.Data(value, JsPropertyAttributes.Default));
        }

        // Emitted code puts an element behind the last while nothing an array inherits from has one, as far as the epoch says.
        Inherited();

        if (at >= Length)
        {
            Reach(at + 1);
        }
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=6D8FBA
    // Broiler-Human:        PENDING
    internal override bool TryGetOwnProperty(string key, out JsProperty property)
    {
        if (IsArrayIndex(key, out var at))
        {
            if (at < DenseCount)
            {
                var element = DenseAt((int)at);

                if (!element.IsEmpty)
                {
                    property = JsProperty.Data(element, JsPropertyAttributes.Default);
                    return true;
                }

                // A HOLE FALLS THROUGH TO THE ORDINARY MAP RATHER THAN ANSWERING "ABSENT".
                // SetOwnProperty vacates a dense slot when it is handed a descriptor the slot
                // cannot express and writes the map instead, so a hole is EITHER a hole or a slot
                // that moved. Answering absent for both made a frozen element unreachable, and the
                // element was still there.
            }
        }
        else if (string.Equals(key, "length", System.StringComparison.Ordinal))
        {
            property = JsProperty.Data(JsValue.Number(Length), lengthWritable ? JsPropertyAttributes.Writable : JsPropertyAttributes.None);
            return true;
        }

        return base.TryGetOwnProperty(key, out property);
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=491F23
    // Broiler-Human:        PENDING
    internal override void SetOwnProperty(string key, JsProperty property)
    {
        if (string.Equals(key, "length", System.StringComparison.Ordinal) && !property.IsAccessor)
        {
            var wanted = IntegerConversions.ToUint32(property.Value.Type == JsType.Number
                ? property.Value.AsNumber()
                : 0);

            // A DEFINITION MAY CLOSE THE LENGTH AND AN ASSIGNMENT MAY NOT, and both arrive here.
            // The checked path hands down whatever attributes the descriptor asked for, so losing
            // `Writable` is how a definition says so; an ordinary assignment carries the attributes
            // the property already had, which the caller read from `TryGetOwnProperty` above.
            if (!lengthWritable && wanted != Length)
            {
                return;
            }

            SetLength(wanted);
            lengthWritable = (property.Attributes & JsPropertyAttributes.Writable) != 0;
            laid?.Memory.Close(this);
            return;
        }

        // AN ELEMENT PAST A CLOSED LENGTH IS REFUSED, because writing it would move the length that
        // was just made immovable. An element INSIDE the length is unaffected: closing the length
        // says nothing about the elements, and freezing those is what `Object.freeze` is for.
        if (!lengthWritable && IsArrayIndex(key, out var beyond) && beyond >= Length)
        {
            return;
        }

        if (IsArrayIndex(key, out var at) && !property.IsAccessor &&
            property.Attributes == JsPropertyAttributes.Default)
        {
            // AN ELEMENT THE ORDINARY MAP HOLDS IS RETIRED BEFORE THE DENSE SLOT IS WRITTEN. A
            // definition that turns a read-only or accessor element back into a plain one arrives
            // here, and without this the old entry survived beside the new slot and went on
            // answering for the index once the slot was deleted.
            if (base.TryGetOwnProperty(key, out _))
            {
                _ = base.DeleteOwnProperty(key);
            }

            SetIndex(at, property.Value);
            return;
        }

        if (IsArrayIndex(key, out var slot) && slot < DenseCount)
        {
            // A descriptor an element cannot express - an accessor, or an element that is not
            // writable - moves the element out of the dense part and into the ordinary map, where
            // it can carry attributes. The hole it leaves behind is what makes the two halves
            // agree afterwards.
            SetDense((int)slot, JsValue.Empty);
        }

        base.SetOwnProperty(key, property);

        if (IsArrayIndex(key, out var reached) && reached >= Length)
        {
            Reach(reached + 1);
        }
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=99EFE8
    // Broiler-Human:        PENDING
    internal override bool DeleteOwnProperty(string key)
    {
        // `length` IS AN OWN PROPERTY THAT IS NEVER CONFIGURABLE, so deleting it is always a
        // refusal - and it had to be refused HERE because it is not in the map the base searches,
        // which answers `true` for every key it does not find. Without this `delete [].length`
        // answered `true`, having deleted nothing, and in strict code answered `true` where the
        // language owes a `TypeError`.
        if (string.Equals(key, "length", System.StringComparison.Ordinal))
        {
            return false;
        }

        // A HOLE FALLS THROUGH TO THE ORDINARY MAP, exactly as the read above does and for exactly
        // the same reason: a vacated slot is a property the array moved out of the dense store
        // because it was given attributes the store cannot carry. Clearing the slot and answering
        // `true` for one of those reported the deletion of a FROZEN element, and left it in place -
        // so `delete frozen[0]` said `true` in sloppy code, threw nothing in strict code, and the
        // element read back afterwards.
        if (IsArrayIndex(key, out var at) && at < DenseCount && !DenseAt((int)at).IsEmpty)
        {
            SetDense((int)at, JsValue.Empty);
            return true;
        }

        return base.DeleteOwnProperty(key);
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=8A4CB4
    // Broiler-Human:        PENDING
    internal override List<string> OwnPropertyNames()
    {
        var indices = new List<string>();
        var rest = new List<string>();

        var dense = DenseCount;

        for (var at = 0; at < dense; at++)
        {
            if (!DenseAt(at).IsEmpty)
            {
                indices.Add(JsNumberFormat.ToUintString((uint)at));
            }
        }

        CollectOwnNames(indices, rest);
        SortIndexKeys(indices);
        indices.Add("length");
        indices.AddRange(rest);
        return indices;
    }
}
