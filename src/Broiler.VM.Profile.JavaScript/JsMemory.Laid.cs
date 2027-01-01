// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   53
// Annotated:        53/53
// Exempt:           13
// Human-reviewed:   0/53
// IP risk:          Low
// Security risk:    High
// Criteria:         31/31
// Resource impact:  4/10 max
// Unverified:       53
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>Where the slots of an object are that lies in a block of the instance's own memory, and what they name while only that object keeps it.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=CB41F9
// Broiler-Falsified-If: two objects have one, or an object has the place of a block that was given back
// Broiler-Human:        PENDING
internal sealed class JsLaid(JsMemory memory, ulong block)
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C40ED2
    // Broiler-Human:        PENDING
    internal JsMemory Memory { get; } = memory;

    /// <summary>The reference to the block.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2C189E
    // Broiler-Human:        PENDING
    internal ulong Block { get; } = block;

    /// <summary>What the fields and then the elements of a block only this object keeps name in managed memory, held here so that the .NET collector sees it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9DF515
    // Broiler-Human:        PENDING
    internal object?[]? Kept { get; set; }

    /// <summary>The shape of such a block, held here meanwhile.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DCA16E
    // Broiler-Human:        PENDING
    internal JsShape? Shape { get; set; }
}

/// <summary>The part of the memory ordinary objects and arrays lie in.</summary>
/// <remarks>
/// <para>
/// <b>An object is a block with the number of its shape</b>, and its values are cells: a few within the block and more in a block of cells of their own, which it alone names. Emitted
/// code compares the number with the one an instruction saw, and reads or writes the cell.
/// </para>
/// <para>
/// <b>What managed code calls the object is its stand-in</b>, the one <see cref="JsObject"/> or <see cref="JsArray"/> there is for it while anything holds that one, as with functions and
/// scopes. An object managed code made moves into a block when it is first written to a cell; what its slots name moves when that is met itself, and is a handle until then. The
/// collector puts the reference in the place of such a handle.
/// </para>
/// <para>
/// <b>Everything else an object has stays with the stand-in</b>: its symbols, its private names, a table of its own. A block without a stand-in has none of them.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E05D48
// Broiler-Human:        PENDING
internal sealed unsafe partial class JsMemory
{
    // A block of cells some laid block names, and where its cells begin.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3EAB2B
    // Broiler-Human:        PENDING
    private const uint Storage = 5;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=80F1CB
    // Broiler-Human:        PENDING
    private const int StorageHead = 16;

    // ---- layouts -----------------------------------------------------------------------------------

    // Per number: the shape while a block the guest reaches has it, and what finds the shape while only stand-ins hold it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7E5AAA
    // Broiler-Falsified-If: a number names another shape than the blocks that carry it were given
    // Broiler-Human:        PENDING
    private JsShape?[] layouts = new JsShape?[64];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=07BFCD
    // Broiler-Human:        PENDING
    private WeakReference<JsShape>?[] faintLayouts = new WeakReference<JsShape>?[64];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7CF6FB
    // Broiler-Human:        PENDING
    private byte[] layoutStates = new byte[64];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=774659
    // Broiler-Human:        PENDING
    private readonly Stack<int> freeLayouts = new();

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7ECA74
    // Broiler-Human:        PENDING
    private int layoutCount = 1;

    /// <summary>The number of a shape, given to it if it has none.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=159FF7
    // Broiler-Falsified-If: two shapes have one number
    // Broiler-Human:        PENDING
    internal int NumberOf(JsShape shape)
    {
        if (shape.Number is var known and not 0)
        {
            layouts[known] ??= shape;
            return known;
        }

        if (!freeLayouts.TryPop(out var number))
        {
            number = layoutCount++;

            if (number == layouts.Length)
            {
                Array.Resize(ref layouts, number * 2);
                Array.Resize(ref faintLayouts, number * 2);
                Array.Resize(ref layoutStates, number * 2);
            }
        }

        layouts[number] = shape;
        shape.Number = number;
        return number;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9FCCD9
    // Broiler-Human:        PENDING
    private JsShape? ShapeAt(int number) => number == 0 ? null : layouts[number] ?? throw new JsAbort(JsAbortKind.InternalDefect, "a block has a layout nobody holds");

    // ---- objects -----------------------------------------------------------------------------------

    /// <summary>The block of a laid object, with all it names held again if only its stand-in kept it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=4B39E9
    // Broiler-Falsified-If: a cell of a faint block is read
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private byte* Open(JsObject subject)
    {
        var block = Block(subject.Laid!.Block);

        if ((KindOf(block) & Faint) != 0)
        {
            // The caller may be done with the object, and then nothing holds it: the .NET collector could take it before the table does.
            Firm(subject.Laid!.Block);
            GC.KeepAlive(subject);
        }

        return block;
    }

    /// <summary>The reference to an object's block, or zero for an object that does not lie in one. One that can is moved there.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=CF1684
    // Broiler-Falsified-If: the object is laid as another kind than it is, or a value of its is lost
    // Broiler-Human:        PENDING
    internal ulong ReferenceTo(JsObject subject)
    {
        if (subject.Laid is { } place)
        {
            _ = Open(subject);
            return place.Block;
        }

        return subject.LayoutKind switch
        {
            JsShapeKind.Plain => MoveIn(subject, null),
            JsShapeKind.Array => MoveIn(subject, Unsafe.As<JsArray>(subject)),
            JsShapeKind.Raw when Unsafe.As<JsTypedArray>(subject) is { Stands: true } typed => MoveInRaw(typed),
            _ => 0,
        };
    }

    // How deep in moving an object into its block we are: what its slots name is not moved with it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8F3BF1
    // Broiler-Human:        PENDING
    private int laying;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=929A0E
    // Broiler-Falsified-If: a slot or an element is not where the object finds it afterwards
    // Broiler-Human:        PENDING
    private ulong MoveIn(JsObject subject, JsArray? array)
    {
        var shape = subject.Shape;
        var block = Copied(subject, array);
        var reference = Refer(block);
        subject.Move(new JsLaid(this, reference));
        Stand(block, UbcBlock.LaidOwn, reference, subject);
        Reshape(subject, shape);
        return reference;
    }

    /// <summary>
    /// A block for an array a built-in made for its caller and keeps nothing of, which nobody has a use for once its block is there. So it does not stand for the block: that has no stand-in until somebody
    /// asks for one. False for an array there is more to than a block says.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E8C3A1
    // Broiler-Falsified-If: somebody still holds the array, or it says something its block does not
    // Broiler-Human:        PENDING
    internal bool TryLay(JsArray made, out ulong reference)
    {
        reference = 0;

        if (made.Laid is not null || made.Seen() is not { } shape || !made.IsAllItSays)
        {
            return false;
        }

        var block = Copied(made, made);
        *(int*)(block + UbcBlock.Form) = NumberOf(shape);
        Rooms(made, block);
        reference = Refer(block);
        return true;
    }

    // A block with an object's slots and elements in it, and no layout yet.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=01C4D2
    // Broiler-Falsified-If: a slot or an element is not where it was
    // Broiler-Human:        PENDING
    private byte* Copied(JsObject subject, JsArray? array)
    {
        var fields = subject.SlotCount;
        var elements = array?.DenseCount ?? 0;
        var block = array is null ? Plain(Math.Max(fields, 2), 0) : Listed(elements, 0);
        laying++;

        if (array is not null)
        {
            if (fields > 0)
            {
                Spread(block, fields, 0);
            }

            var cells = *(JsValueCell**)(block + UbcBlock.Elements);

            for (var at = 0; at < elements; at++)
            {
                Write(cells + at, array.DenseAt(at));
            }

            *(int*)(block + UbcBlock.Filled) = elements;
            *(uint*)(block + UbcBlock.Length) = array.Length;
        }

        var slots = *(JsValueCell**)(block + UbcBlock.Fields);

        for (var at = 0; at < fields; at++)
        {
            WriteSlot(slots + at, subject.Slot(at));
        }

        laying--;
        return block;
    }

    // A typed array keeps its elements where they are, which is where they stay from now on, and has its named properties move.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=D5097C
    // Broiler-Falsified-If: the block names bytes that are not the array's, or more of them than it has
    // Broiler-Human:        PENDING
    private ulong MoveInRaw(JsTypedArray subject)
    {
        var shape = subject.Shape;
        var fields = subject.SlotCount;
        var block = Take(UbcBlock.ListedHead);
        KindOf(block) = UbcBlock.Raw;
        new Span<byte>(block + UbcBlock.Form, UbcBlock.ListedHead - UbcBlock.Form).Clear();
        var reference = Refer(block);
        var place = new JsLaid(this, reference);
        laying++;

        if (fields > 0)
        {
            Spread(block, fields, 0);
        }

        for (var at = 0; at < fields; at++)
        {
            WriteSlot(*(JsValueCell**)(block + UbcBlock.Fields) + at, subject.Slot(at));
        }

        laying--;
        *(byte**)(block + UbcBlock.Elements) = Start(subject.Buffer.Pin(this, reference), subject.ByteOffset);
        *(int*)(block + UbcBlock.Filled) = *(int*)(block + UbcBlock.Length) = subject.Length;
        *(int*)(block + UbcBlock.ElementKind) = (int)(subject.Kind switch
        {
            JsElementKind.Uint8 => UbcRaw.Byte,
            JsElementKind.Uint8Clamped => UbcRaw.ClampedByte,
            JsElementKind.Int8 => UbcRaw.SignedByte,
            JsElementKind.Uint16 => UbcRaw.Half,
            JsElementKind.Int16 => UbcRaw.SignedHalf,
            JsElementKind.Uint32 => UbcRaw.Word,
            JsElementKind.Int32 => UbcRaw.SignedWord,
            JsElementKind.Float32 => UbcRaw.Single,
            JsElementKind.Float64 => UbcRaw.Double,
            _ => UbcRaw.Other,
        });
        subject.Move(place);
        Stand(block, UbcBlock.LaidOwn, reference, subject);
        Reshape(subject, shape);
        return reference;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=08AC66
    // Broiler-Human:        PENDING
    private static byte* Start(byte[] pinned, int at) =>
        (byte*)Unsafe.AsPointer(ref System.Runtime.InteropServices.MemoryMarshal.GetArrayDataReference(pinned)) + at;

    /// <summary>Has a typed array's block have no element any more, because its buffer was detached. The block may be gone.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D22418
    // Broiler-Falsified-If: emitted code reads an element of it afterwards
    // Broiler-Human:        PENDING
    internal void Empty(ulong reference)
    {
        if (IsThere(reference))
        {
            var block = Block(reference);
            *(int*)(block + UbcBlock.Filled) = *(int*)(block + UbcBlock.Length) = 0;
            *(ulong*)(block + UbcBlock.Elements) = 0;
        }
    }

    /// <summary>Whether the block a reference names was not given back since. It is asked only of one that lies among others of its size, which stay readable.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=ABD894
    // Broiler-Falsified-If: it says so of a block that was given out again
    // Broiler-Human:        PENDING
    internal static bool IsThere(ulong reference) => *(uint*)(reference >> UbcBlock.AddressShift << 4) == ((uint)reference & UbcBlock.Generations);

    /// <summary>A new object that has nothing yet, and which managed code has not met.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F09698
    // Broiler-Human:        PENDING
    internal ulong NewPlain(JsShape shape, int room) => NewPlain(NumberOf(shape), room);

    /// <summary>A new object under a prototype, as managed code knows it, that lies in a block from the start: what writes its first field is emitted code then, and nobody has to move it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=430790
    // Broiler-Human:        PENDING
    internal JsObject NewInstance(JsObject prototype)
    {
        var shape = JsObject.RootUnder(prototype, JsShapeKind.Plain);
        return ObjectOf(NewPlain(shape, shape.Expect(JsShape.Roomiest)));
    }

    /// <summary>The same for a layout some site has now.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5D070F
    // Broiler-Human:        PENDING
    internal ulong NewPlain(int layout, int room) => Refer(Plain(room, layout));

    /// <summary>A new array of so many elements, which the caller writes before anything else is done, and which managed code has not met.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=CC0F5E
    // Broiler-Falsified-If: an element is left unwritten
    // Broiler-Human:        PENDING
    internal ulong NewListed(JsShape shape, int elements, out JsValueCell* cells)
    {
        var block = Listed(elements, NumberOf(shape));
        *(int*)(block + UbcBlock.Filled) = *(int*)(block + UbcBlock.Length) = elements;
        cells = *(JsValueCell**)(block + UbcBlock.Elements);
        return Refer(block);
    }

    /// <summary>A block for an object with room for so many fields, all of them empty.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C87D94
    // Broiler-Falsified-If: a field holds what the block held before
    // Broiler-Human:        PENDING
    private byte* Plain(int room, int layout)
    {
        var size = UbcBlock.Sizes[UbcBlock.SizeOf(UbcBlock.PlainHead + (JsValueCell.Bytes * room))];
        var block = Take(size);
        KindOf(block) = UbcBlock.Plain;
        *(ulong*)(block + UbcBlock.Form) = (uint)layout;
        *(byte**)(block + UbcBlock.Fields) = block + UbcBlock.PlainHead;
        room = (size - UbcBlock.PlainHead) / JsValueCell.Bytes;
        *(int*)(block + UbcBlock.FieldRoom) = *(int*)(block + UbcBlock.FieldSpace) = room;
        Clear((JsValueCell*)(block + UbcBlock.PlainHead), room);
        return block;
    }

    /// <summary>A block for an array with room for so many elements, none of which it has yet.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=336D6F
    // Broiler-Falsified-If: it has an element nobody wrote
    // Broiler-Human:        PENDING
    private byte* Listed(int room, int layout)
    {
        // Few elements lie in the block, and more in one of their own, which is all that changes when there are yet more.
        var within = room <= MostWithin ? Math.Max(room, 4) : 0;
        var size = UbcBlock.Sizes[UbcBlock.SizeOf(UbcBlock.ListedHead + (JsValueCell.Bytes * within))];
        var block = Take(size);
        KindOf(block) = UbcBlock.Listed;
        *(ulong*)(block + UbcBlock.Form) = (uint)layout;
        *(ulong*)(block + UbcBlock.Fields) = 0;
        *(ulong*)(block + UbcBlock.FieldRoom) = 0;
        *(byte**)(block + UbcBlock.Elements) = block + UbcBlock.ListedHead;
        *(ulong*)(block + UbcBlock.Filled) = 0;
        within = (size - UbcBlock.ListedHead) / JsValueCell.Bytes;
        *(int*)(block + UbcBlock.ElementRoom) = *(int*)(block + UbcBlock.ElementSpace) = within;

        if (room > within)
        {
            Extend(block, room, 0);
        }

        return block;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5F0596
    // Broiler-Human:        PENDING
    internal const int MostWithin = 12;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=235480
    // Broiler-Human:        PENDING
    private static void Clear(JsValueCell* cells, int count)
    {
        for (var at = 0; at < count; at++)
        {
            cells[at].Tag = JsType.Empty;
        }
    }

    // A block of cells: its first one, and how many there are.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=2C339A
    // Broiler-Falsified-If: more cells are said to be there than are
    // Broiler-Human:        PENDING
    private JsValueCell* Cells(long least, out int count)
    {
        var bytes = StorageHead + (JsValueCell.Bytes * least);

        if (bytes > UbcBlock.Sizes[^1])
        {
            throw new JsAbort(JsAbortKind.Exhausted, "an object has more values than a block of this memory holds");
        }

        var size = UbcBlock.Sizes[UbcBlock.SizeOf((int)bytes)];
        var block = Take(size);
        KindOf(block) = Storage;
        count = (size - StorageHead) / JsValueCell.Bytes;
        return (JsValueCell*)(block + StorageHead);
    }

    // The fields move to a block of cells with space for more.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=145F79
    // Broiler-Falsified-If: a field is lost, or the block still names its old cells
    // Broiler-Human:        PENDING
    private void Spread(byte* block, int least, int used)
    {
        var cells = Cells(least, out var count);
        var before = *(JsValueCell**)(block + UbcBlock.Fields);

        for (var at = 0; at < used; at++)
        {
            cells[at] = before[at];
        }

        Clear(cells + used, count - used);
        *(JsValueCell**)(block + UbcBlock.Fields) = cells;
        *(int*)(block + UbcBlock.FieldRoom) = *(int*)(block + UbcBlock.FieldRoom) == 0 ? 0 : count;
        *(int*)(block + UbcBlock.FieldSpace) = count;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=4B7F72
    // Broiler-Falsified-If: an element is lost, or the block still names its old cells
    // Broiler-Human:        PENDING
    private void Extend(byte* block, long least, int used)
    {
        var cells = Cells(least, out var count);
        new ReadOnlySpan<JsValueCell>(*(JsValueCell**)(block + UbcBlock.Elements), used).CopyTo(new Span<JsValueCell>(cells, count));
        *(JsValueCell**)(block + UbcBlock.Elements) = cells;
        *(int*)(block + UbcBlock.ElementRoom) = *(int*)(block + UbcBlock.ElementRoom) == 0 ? 0 : count;
        *(int*)(block + UbcBlock.ElementSpace) = count;
    }

    /// <summary>The object a reference names, as managed code knows it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=F57C37
    // Broiler-Falsified-If: one block has two stand-ins, or its stand-in another prototype or kind than its layout says
    // Broiler-Human:        PENDING
    internal JsObject ObjectOf(ulong reference)
    {
        var block = Block(reference);

        if (*(int*)(block + UbcBlock.LaidOwn) is var index and not 0)
        {
            return Unsafe.As<JsObject>(StandIn(index))!;
        }

        var prototype = ShapeAt(*(int*)(block + UbcBlock.Form))!.Prototype;
        var place = new JsLaid(this, reference);
        var subject = (KindOf(block) & KindBits) == UbcBlock.Listed ? new JsArray(prototype, place) : new JsObject(prototype, place);
        Stand(block, UbcBlock.LaidOwn, reference, subject);
        return subject;
    }

    /// <summary>The shape a laid object has, or null for one that has none a lookup may have seen.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=593FA7
    // Broiler-Human:        PENDING
    internal JsShape? ShapeOf(JsObject subject) => ShapeAt(*(int*)(Open(subject) + UbcBlock.Form));

    /// <summary>What the object in a block inherits from, as its layout says it, so that its stand-in need not be made; false for one without a layout, which only its stand-in can say it of.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=4044AB
    // Broiler-Falsified-If: the object has another prototype
    // Broiler-Human:        PENDING
    internal bool TryPrototypeOf(ulong reference, out JsObject? prototype)
    {
        var shape = ShapeAt(*(int*)(Block(reference) + UbcBlock.Form));
        prototype = shape?.Prototype;
        return shape is not null;
    }

    /// <summary>Has a laid object be of another shape, or of none that is known.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=940385
    // Broiler-Falsified-If: emitted code may add a field by itself to an object that does not grow alone
    // Broiler-Human:        PENDING
    internal void Reshape(JsObject subject, JsShape? next)
    {
        var block = Open(subject);
        *(int*)(block + UbcBlock.Form) = next is null ? 0 : NumberOf(next);
        Rooms(subject, block);
    }

    /// <summary>Hears that an object has become one that does not grow without its stand-in.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4D1792
    // Broiler-Human:        PENDING
    internal void Close(JsObject subject) => Rooms(subject, Block(subject.Laid!.Block));

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=21B5D5
    // Broiler-Falsified-If: emitted code may add a field or an element to an object that does not take one, or that others inherit from
    // Broiler-Human:        PENDING
    private static void Rooms(JsObject subject, byte* block)
    {
        *(int*)(block + UbcBlock.FieldRoom) = subject.GrowsAlone ? *(int*)(block + UbcBlock.FieldSpace) : 0;

        if (subject is JsArray array)
        {
            *(int*)(block + UbcBlock.ElementRoom) = array.GrowsAlone && array.LengthWritable ? *(int*)(block + UbcBlock.ElementSpace) : 0;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=5E441E
    // Broiler-Falsified-If: a field behind the last is written where there is no space for one
    // Broiler-Human:        PENDING
    internal void Room(JsObject subject, int at, int first)
    {
        var block = Open(subject);

        if (at >= *(int*)(block + UbcBlock.FieldSpace))
        {
            Spread(block, Math.Max(first, at * 2), at);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7E4A57
    // Broiler-Falsified-If: a field of another object is read
    // Broiler-Human:        PENDING
    internal JsValue ReadField(JsObject subject, int at) => Read(*(JsValueCell**)(Open(subject) + UbcBlock.Fields) + at);

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DA745E
    // Broiler-Falsified-If: a field of another object is written
    // Broiler-Human:        PENDING
    internal void WriteField(JsObject subject, int at, in JsValue value) => WriteSlot(*(JsValueCell**)(Open(subject) + UbcBlock.Fields) + at, in value);

    // A field may hold what no variable does: the two functions of an accessor.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=18EE1D
    // Broiler-Human:        PENDING
    private void WriteSlot(JsValueCell* cell, in JsValue value)
    {
        if (value.IsEmpty && value.Reference is JsAccessorPair pair)
        {
            cell->Put(Enlist(pair, 64), JsValueCell.Pair);
            return;
        }

        Write(cell, in value);
    }

    // ---- what instructions remember ----------------------------------------------------------------

    /// <summary>The address of a field, which is good until the object's layout changes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6070AE
    // Broiler-Falsified-If: the field is another
    // Broiler-Human:        PENDING
    internal JsValueCell* FieldAt(JsObject subject, int at) => *(JsValueCell**)(Open(subject) + UbcBlock.Fields) + at;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B6277B
    // Broiler-Human:        PENDING
    internal int LayoutOf(JsObject subject) => *(int*)(Open(subject) + UbcBlock.Form);

    /// <summary>The same for a block the guest names, whether or not it has a stand-in.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=882E62
    // Broiler-Human:        PENDING
    internal static int LayoutOf(ulong reference) => *(int*)(Block(reference) + UbcBlock.Form);

    /// <summary>A cell that holds <c>undefined</c> for good: what a lookup that found nothing reads.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=DA6D82
    // Broiler-Human:        PENDING
    internal JsValueCell* Nothing
    {
        get
        {
            if (nothing == null)
            {
                nothing = (JsValueCell*)Aligned(JsValueCell.Bytes, clear: true);
                nothing->Tag = JsType.Undefined;
            }

            return nothing;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5A3F41
    // Broiler-Human:        PENDING
    private JsValueCell* nothing;

    // The records of one slot that hold the values of global lexical bindings emitted code reads. A binding is its realm's, and that is the engine's.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=7348F2
    // Broiler-Human:        PENDING
    private readonly List<ulong> bindings = [];

    /// <summary>The cell the value of a global lexical binding is in, from here on.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=1CB420
    // Broiler-Falsified-If: the binding and the cell hold different values afterwards
    // Broiler-Human:        PENDING
    internal JsValueCell* CellOf(JsLexicalBinding binding)
    {
        if (binding.Cell == null)
        {
            var reference = Refer(Record(1, 0));
            var cell = (JsValueCell*)(Block(reference) + UbcBlock.Slots);
            Write(cell, binding.Value);
            bindings.Add(reference);
            binding.Move(this, cell);
        }

        return (JsValueCell*)binding.Cell;
    }

    // How many operands were found to hold the handle of an object that lies in a block.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0CBDEE
    // Broiler-Human:        PENDING
    private long healed;

    /// <summary>Notes such an operand. Where it came from holds the handle still, and is given the reference by the next collection, which many of them make due.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3507DF
    // Broiler-Human:        PENDING
    internal void Healed()
    {
        if (++healed > LeastHealed + handles)
        {
            healed = 0;
            Ask(due: true);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=603A62
    // Broiler-Human:        PENDING
    private const int LeastHealed = 4096;

    // ---- elements ----------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=72D5DB
    // Broiler-Human:        PENDING
    internal static uint LengthOf(ulong reference) => *(uint*)(Block(reference) + UbcBlock.Length);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8BE07E
    // Broiler-Human:        PENDING
    internal static int FilledOf(ulong reference) => *(int*)(Block(reference) + UbcBlock.Filled);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C7CD7B
    // Broiler-Human:        PENDING
    internal static void Stretch(ulong reference, uint length) => *(uint*)(Block(reference) + UbcBlock.Length) = length;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2EFE79
    // Broiler-Falsified-If: an element past those there are is read
    // Broiler-Human:        PENDING
    internal JsValue ReadElement(JsArray array, int at) => Read(ElementOf(Open(array), at));

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A348F6
    // Broiler-Falsified-If: an element past those there are is written
    // Broiler-Human:        PENDING
    internal void WriteElement(JsArray array, int at, in JsValue value) => Write(ElementOf(Open(array), at), in value);

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=731FEE
    // Broiler-Falsified-If: it answers a cell that is no element of the array
    // Broiler-Human:        PENDING
    private static JsValueCell* ElementOf(byte* block, int at) =>
        (uint)at < *(uint*)(block + UbcBlock.Filled) ? *(JsValueCell**)(block + UbcBlock.Elements) + at : throw new ArgumentOutOfRangeException(nameof(at));

    /// <summary>Puts an element behind the last.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=D8E564
    // Broiler-Falsified-If: the element is not the last afterwards, or an earlier one changed
    // Broiler-Human:        PENDING
    internal void AddElement(JsArray array, in JsValue value)
    {
        var block = Open(array);
        ref var filled = ref *(int*)(block + UbcBlock.Filled);

        if (filled == *(int*)(block + UbcBlock.ElementSpace))
        {
            Extend(block, Math.Max(16L, (long)filled * 2), filled);
        }

        // Before the element is counted, so that a collection made for want of memory finds none that was not written.
        Write(*(JsValueCell**)(block + UbcBlock.Elements) + filled, in value);
        filled++;
    }

    /// <summary>Whether an element is there and no hole. No value is made of it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8CE325
    // Broiler-Human:        PENDING
    internal static bool HasElement(ulong reference, int at) => ElementOf(Block(reference), at)->Tag != JsType.Empty;

    /// <summary>Copies a run of elements to another index, behind the last if need be, with holes for what is then between.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=10DCD9
    // Broiler-Falsified-If: an element that is not in the run's new place changes, or one that is there was never written
    // Broiler-Human:        PENDING
    internal void ShiftElements(JsArray array, int from, int to, int count)
    {
        var block = Open(array);
        ref var filled = ref *(int*)(block + UbcBlock.Filled);

        if (to + count > *(int*)(block + UbcBlock.ElementSpace))
        {
            Extend(block, Math.Max(16L, (long)(to + count) * 2), filled);
        }

        var cells = *(JsValueCell**)(block + UbcBlock.Elements);
        new ReadOnlySpan<JsValueCell>(cells + from, count).CopyTo(new Span<JsValueCell>(cells + to, count));

        if (to > filled)
        {
            Clear(cells + filled, to - filled);
        }

        filled = Math.Max(filled, to + count);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A48951
    // Broiler-Human:        PENDING
    internal static void CutElements(ulong reference, int from) => *(int*)(Block(reference) + UbcBlock.Filled) = from;
}
