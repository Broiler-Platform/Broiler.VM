// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   53
// Annotated:        53/53
// Exempt:           16
// Human-reviewed:   0/53
// IP risk:          Low
// Security risk:    High
// Criteria:         31/31
// Resource impact:  2/10 max
// Unverified:       53
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>The collector of the blocks and the handles.</summary>
/// <remarks>
/// <para>
/// <b>First what the guest reaches.</b> From the frames, block by block. Every handle met is held by the table, and every stand-in of a block met is
/// held too, because it may carry what the block does not: a function's properties, a scope's <c>eval</c> variables.
/// </para>
/// <para>
/// <b>Then what only managed code reaches.</b> A block that is left, and whose stand-in something still holds, stays; but nothing here holds it or
/// what it names. The stand-in does: a function's holds its scope's, a scope's holds the one outside it and what its slots name
/// (<see cref="JsEnvironment.Kept"/>). So the .NET collector sees the whole way from the library through a block and back, and lets go of a circle nobody
/// else holds; and then the stand-in is gone, and the block after it. Such a block is <i>faint</i>. Before the guest or managed code reads
/// one again it is made firm (<see cref="Firm"/>), with all it reaches.
/// </para>
/// <para>
/// <b>Before much is gone through for that, the .NET collector is asked about all of it at once</b> (<see cref="Inquire"/>). A program that drops a large structure leaves very many such
/// blocks, and mostly nobody holds a single one of them.
/// </para>
/// <para>
/// <b>Then everything else is given back.</b> Between two collections every new handle and stand-in is held by the table, which is why one is also due when
/// the .NET collector has run and found much more than it did after the last.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E05D48
// Broiler-Human:        PENDING
internal sealed unsafe partial class JsMemory
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7A0E06
    // Broiler-Human:        PENDING
    private const long LeastBetween = 4 << 20, LeastManaged = 32 << 20;

    // What going through a handle or a stand-in is taken to cost, in bytes of blocks.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=97BDF1
    // Broiler-Human:        PENDING
    private const long EachHandle = 64, EachStandIn = 128;

    private readonly List<ulong> marking = [];
    private readonly Queue<object> keeping = new();

    // The stand-ins the table lets go of once all of them have been gone through, and those among them it did not hold before.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D0DA95
    // Broiler-Human:        PENDING
    private readonly List<int> loosened = [], known = [];

    // What was given out and what handles were guessed to weigh when a collection was last made, and what makes the next one due.
    private long givenThen;
    private long limitOfBlocks = LeastBetween;
    private long limitOfWeight = LeastBetween;

    // What the .NET collector had after it first ran behind our last collection, and how often it had run.
    private long managedThen = -1;
    private int managedRuns;

    // How many blocks managed code alone kept when that was last known.
    private int faintThen;

    /// <summary>Whether the next routine collects before it does anything.</summary>
    internal bool Due { get; private set; }

    /// <summary>The runs whose frames are the guest's roots: the one that runs, and through it the ones it was entered from.</summary>
    internal JsEngine.JsCellRun? Running { get; set; }

    /// <summary>Asks for a collection if the .NET collector has run and what it keeps has more than doubled since the last one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C39DCB
    // Broiler-Human:        PENDING
    internal void Look()
    {
        var runs = GC.CollectionCount(1);

        if (runs == managedRuns)
        {
            return;
        }

        managedRuns = runs;
        var now = GC.GetTotalMemory(forceFullCollection: false);

        if (managedThen < 0)
        {
            managedThen = now;
        }
        else if (now > (2 * managedThen) + LeastManaged)
        {
            Ask(due: true);
        }
    }

    // The routines of a run look at the frame they work for, and at whether a collection is due only where that is another.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=63171B
    // Broiler-Human:        PENDING
    private void Ask(bool due)
    {
        if (due && !Due)
        {
            Due = true;
            Running?.Look();
        }
    }

    /// <summary>Collects before a block is made, if there is none free and enough were given out since the last time.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=14FCB5
    // Broiler-Human:        PENDING
    internal void Prepare(int slots)
    {
        if (Due || (lists[UbcBlock.SizeOf(UbcBlock.Slots + (JsValueCell.Bytes * slots))] == 0 && *(long*)(shared + UbcShared.Given) - givenThen >= limitOfBlocks))
        {
            Collect();
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B5AD1C
    // Broiler-Falsified-If: it is called while a routine holds a cell's word that no root names
    // Broiler-Human:        PENDING
    internal void Collect()
    {
        if (waiting > 0)
        {
            waiting--;
            return;
        }

        for (var run = Running; run is not null; run = run.Outer)
        {
            Frames(run.Top);
            run.Passed();
        }

        Mark((JsValueCell*)(shared + UbcShared.Receiver));

        foreach (var binding in bindings)
        {
            Mark(binding);
        }

        Lasting();
        Constants();
        Drain();
        Noted();
        Passing();
        Hold();
        Tables();
        Layouts();
        var live = Sweep();
        Handles();
        givenThen = *(long*)(shared + UbcShared.Given);

        // WHAT A COLLECTION GOES THROUGH IS WHAT HAS TO BE GIVEN OUT BEFORE THE NEXT ONE, whichever of the three there is much of. Measured by its own kind alone, a
        // program that keeps very many functions and makes objects would go through all of the functions for every few of the objects.
        // It is counted by what is left and not by how long the tables are: they are as long as the most there ever was, and would grow at every collection.
        var walked = live + (EachHandle * (handles - spare.Count)) + (EachStandIn * (standIns - freeStandIns.Count));
        limitOfBlocks = Math.Max(LeastBetween, walked);
        weight = longWeight = 0;
        limitOfWeight = Math.Max(LeastBetween, walked);
        managedThen = -1;
        managedRuns = GC.CollectionCount(1);
        Due = Stress;

        // Under stress the next routine collects again, unless very much is alive: then one in so many does, or a program that keeps much would never end.
        waiting = Stress ? (walked >> 6) / EachWait : 0;
    }

    // How many collections under stress are still to be left out.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F81A55
    // Broiler-Human:        PENDING
    private long waiting;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=82B791
    // Broiler-Human:        PENDING
    private const int EachWait = 4096;

    // ---- marking -----------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=ACA1D6
    // Broiler-Falsified-If: a frame that stands is not visited, or a cell of one is not
    // Broiler-Human:        PENDING
    private void Frames(byte* frame)
    {
        for (; frame != null; frame = *(byte**)(frame + UbcCellFrame.Before))
        {
            var row = RowAt(*(byte**)(frame + UbcCellFrame.Row));
            tables[*(int*)(row.At + RowProgram)]!.Marked = true;
            Mark((JsValueCell*)(frame + UbcCellFrame.Receiver));
            Mark((JsValueCell*)(frame + UbcCellFrame.Made));
            Mark(*(ulong*)(frame + UbcCellFrame.Block));
            Mark(*(ulong*)(frame + UbcCellFrame.Scope));
            var cells = (JsValueCell*)frame;
            var count = (row.FrameBytes - UbcCellFrame.Bytes) / JsValueCell.Bytes;

            for (var cell = 0; cell < count; cell++)
            {
                Mark(cells + cell);
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=37BC24
    // Broiler-Falsified-If: something met is not marked, or a faint block is taken for one the guest reaches
    // Broiler-Human:        PENDING
    internal void Mark(ulong reference)
    {
        if (reference == 0)
        {
            return;
        }

        var block = Block(reference);

        if ((KindOf(block) & Faint) != 0)
        {
            throw new JsAbort(JsAbortKind.InternalDefect, "the guest reaches a block that was not made firm");
        }

        if ((KindOf(block) & Marked) == 0)
        {
            KindOf(block) |= Marked;
            marking.Add(reference);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9E4AAC
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Mark(JsValueCell* cell)
    {
        if (cell->Tag <= JsType.Number)
        {
            return;
        }

        if (cell->Tag >= JsValueCell.Enterable || Heal(cell))
        {
            Mark(cell->Word);
            return;
        }

        states[Checked(cell->Word)] |= Reached;

        if (cell->Tag == JsValueCell.Pair)
        {
            Near(held[Checked(cell->Word)]);
        }
    }

    // What managed memory names for an object the guest reaches is the guest's too, where it lies in a block. Without this it would be taken for something the library holds.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7E28BE
    // Broiler-Falsified-If: a faint block is marked before it was made firm
    // Broiler-Human:        PENDING
    private void Near(object? what)
    {
        switch (what)
        {
            case JsAccessorPair pair:
                Near(pair.Getter);
                Near(pair.Setter);
                break;

            case JsScriptFunction function:
                Mark(function.Block == 0 ? 0 : ReferenceTo(function));
                break;

            case JsObject { Laid: { } place } subject:
                _ = Open(subject);
                Mark(place.Block);
                break;
        }
    }

    // Whether a cell held the handle of an object that has moved into a block since, whose reference it holds now.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DF20D2
    // Broiler-Falsified-If: the cell names another object afterwards, or a block emitted code may not read yet
    // Broiler-Human:        PENDING
    private bool Heal(JsValueCell* cell)
    {
        if (cell->Tag != JsType.Object || held[Checked(cell->Word)] is not JsObject { Laid: { } place } subject)
        {
            return false;
        }

        _ = Open(subject);
        cell->Put(place.Block, JsValueCell.Laid);
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B62E3A
    // Broiler-Human:        PENDING
    private int Checked(ulong handle)
    {
        var at = (int)(uint)handle;
        return (uint)at < (uint)handles && ages[at] == (uint)(handle >> 32) && states[at] != 0
            ? at : throw new JsAbort(JsAbortKind.InternalDefect, "a cell the guest reaches holds a handle that was given back");
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=ED764D
    // Broiler-Falsified-If: a reference in a marked block is not followed
    // Broiler-Human:        PENDING
    private void Drain()
    {
        while (marking.Count != 0)
        {
            var reference = marking[^1];
            marking.RemoveAt(marking.Count - 1);
            var block = Block(reference);

            if ((KindOf(block) & KindBits) is UbcBlock.Plain or UbcBlock.Listed or UbcBlock.Raw)
            {
                Laid(block);
                continue;
            }

            if ((KindOf(block) & KindBits) == UbcBlock.Record)
            {
                Mark(*(ulong*)(block + UbcBlock.Outer));
                var count = *(int*)(block + UbcBlock.Count);

                for (var slot = 0; slot < count; slot++)
                {
                    Mark((JsValueCell*)(block + UbcBlock.Slots) + slot);
                }

                continue;
            }

            Mark(*(ulong*)(block + UbcBlock.Around));
            Mark((JsValueCell*)(block + UbcBlock.Own));
            tables[*(int*)(*(byte**)(block + UbcBlock.Row) + RowProgram)]!.Marked = true;

            // A function's properties are its stand-in's, and what it inherits from: the function another class extends, say.
            if (*(int*)(block + FunctionStandIn) is var index and not 0)
            {
                var function = Unsafe.As<JsObject>(StandIn(index)!);
                Near(function.StoredPrototype);

                foreach (ref readonly var value in function.NearSlots)
                {
                    Near(value.Reference);
                }
            }
        }
    }

    // Marks what the programs name. It is all of them, because which of the programs stay is only known once everything has been gone through.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F2A331
    // Broiler-Falsified-If: the handle of a constant is given back while its program stays
    // Broiler-Human:        PENDING
    private void Constants()
    {
        foreach (var table in tables)
        {
            for (var constant = (table?.Program.Constants.Length ?? 0) - 1; constant >= 0; constant--)
            {
                Mark(table!.Held + constant);
            }
        }
    }

    // What a laid block the guest reaches leads to: its values, its layout, and through that what it inherits from.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7E0C59
    // Broiler-Falsified-If: a value of the object is not followed, or a cell a remembered lookup reads is no root
    // Broiler-Human:        PENDING
    private void Laid(byte* block)
    {
        Stored(block);
        var fields = *(JsValueCell**)(block + UbcBlock.Fields);

        for (var at = *(int*)(block + UbcBlock.FieldSpace) - 1; at >= 0; at--)
        {
            Mark(fields + at);
        }

        if ((KindOf(block) & KindBits) == UbcBlock.Listed)
        {
            var elements = *(JsValueCell**)(block + UbcBlock.Elements);

            for (var at = *(int*)(block + UbcBlock.Filled) - 1; at >= 0; at--)
            {
                Mark(elements + at);
            }
        }

        var layout = *(int*)(block + UbcBlock.Form);

        if (layout == 0 || (layoutStates[layout] & Reached) != 0)
        {
            return;
        }

        layoutStates[layout] |= Reached;

        // EMITTED CODE READS A PROPERTY THAT IS INHERITED WHERE IT LIES, and nothing the guest holds names that object. So the blocks up the chain are the guest's too.
        for (var above = ShapeAt(layout)!.Prototype; above is not null; above = above.StoredPrototype)
        {
            if (above.Laid is { } place)
            {
                _ = Open(above);
                Mark(place.Block);
            }
        }
    }

    // The blocks of cells a laid block names are kept with it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B718F2
    // Broiler-Falsified-If: a block of cells is given back while a laid block names it
    // Broiler-Human:        PENDING
    private static void Stored(byte* block)
    {
        if (*(byte**)(block + UbcBlock.Fields) is var fields && fields != null && fields != block + UbcBlock.PlainHead)
        {
            KindOf(fields - StorageHead) |= Marked;
        }

        if ((KindOf(block) & KindBits) == UbcBlock.Listed && *(byte**)(block + UbcBlock.Elements) is var elements && elements != block + UbcBlock.ListedHead)
        {
            KindOf(elements - StorageHead) |= Marked;
        }
    }

    // ---- what managed code keeps -------------------------------------------------------------------

    /// <summary>Finds out which of the blocks the guest does not reach managed code keeps, and has their stand-ins hold what those name.</summary>
    /// <remarks>
    /// <para>
    /// <b>All that a stand-in leads to is mirrored in managed memory</b>, block by block. That is little for the few the library does hold, and very much for the remains of something large. So
    /// few are gone through as they are, and about many the .NET collector is asked first.
    /// </para>
    /// <para>
    /// <b>Those that were held the last time come before the others.</b> Most of them still are, and what they lead to is not to be asked about: one that is held answers for all.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=7C8C17
    // Broiler-Falsified-If: the table goes on holding a stand-in whose block only managed code reaches
    // Broiler-Human:        PENDING
    private void Hold()
    {
        var sure = false;
        Enqueue(before: true);

        if (Mirror(limited: true))
        {
            // The .NET collector finds the young ones at little cost, and the old ones only by going through everything.
            var left = Left(out var old);

            if (old ? Many(left) : left > Few)
            {
                sure = Inquire(old) && old;
            }

            Enqueue(before: false);

            if (Mirror(limited: true))
            {
                faintThen = Math.Min(faintThen, claimed.Count);
                Loosen();
                Forget();
                return;
            }
        }

        // They lead to more than the library was ever seen to hold, so all of them are asked about.
        Unkeep();
        _ = Left(out var any);

        if (sure || Inquire(any))
        {
            // Somebody holds one, and with it the group. So each is made to hold no more than it leads to, and those nobody holds go one by one.
            All();
            Unhand();
            GC.Collect(2);
            Unkeep();
        }

        All();
        faintThen = claimed.Count;
        Forget();
    }

    // Goes through all that are left, however much that is, and lets go of them.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D476D5
    // Broiler-Human:        PENDING
    private void All()
    {
        Enqueue(before: false);
        Enqueue(before: true);
        _ = Mirror(limited: false);
        Loosen();
    }

    // Whether that is more than the library may be holding, by what it held when that was last known.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=1AF9D4
    // Broiler-Human:        PENDING
    private bool Many(int faint) => faint > (2L * faintThen) + 1000;

    // How many are gone through without asking, although asking about them would cost little.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=65C3ED
    // Broiler-Human:        PENDING
    private const int Few = 512;

    // The stand-in of a block nobody has reached yet, or null.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C1F7F2
    // Broiler-Human:        PENDING
    private object? Unreached(int index) => blockOf[index] != 0 && (KindOf(Block(blockOf[index])) & Marked) == 0 ? StandIn(index) : null;

    // How many of them there are, and whether one is old to the .NET collector, so that only a run through everything would find it gone.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A2BE83
    // Broiler-Human:        PENDING
    private int Left(out bool old)
    {
        var many = 0;
        old = false;

        for (var index = 1; index < standIns; index++)
        {
            if (Unreached(index) is { } what)
            {
                many++;
                old = old || GC.GetGeneration(what) > 1;
            }
        }

        return many;
    }

    // Has those gone through that the table did not hold before, which somebody held the last time, or the others.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A11501
    // Broiler-Falsified-If: a stand-in somebody holds is left out of both
    // Broiler-Human:        PENDING
    private void Enqueue(bool before)
    {
        for (var index = 1; index < standIns; index++)
        {
            if ((strong[index] is null) != before || Unreached(index) is not { } what)
            {
                continue;
            }

            if (before)
            {
                strong[index] = what;
                known.Add(index);
            }

            loosened.Add(index);
            keeping.Enqueue(what);
        }
    }

    // Goes through what waits and all it leads to; false once that is more than it is likely to be.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=B27B11
    // Broiler-Falsified-If: it answers true and something a faint block names is held by nobody
    // Broiler-Human:        PENDING
    private bool Mirror(bool limited)
    {
        // Those made on the way wait to be gone through themselves, and there can be many of them behind a few.
        var most = standIns - freeStandIns.Count + (2 * Few);

        while (keeping.TryDequeue(out var what))
        {
            if (limited && (Many(claimed.Count) || standIns - freeStandIns.Count > most))
            {
                return false;
            }

            switch (what)
            {
                case JsEnvironment environment:
                    Keep(environment);
                    break;

                case JsScriptFunction function:
                    Keep(function);
                    break;

                default:
                    Keep(Unsafe.As<JsObject>(what));
                    break;
            }
        }

        return true;
    }

    // FROM HERE ON ONLY WHAT SOMEBODY ELSE HOLDS KEEPS THEM. Not before: the .NET collector may run at any moment, and one stand-in that was gone through could be named by a
    // block that was not, which holds it from the moment it has been.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=4E7278
    // Broiler-Falsified-If: it is called while one of them was not gone through
    // Broiler-Human:        PENDING
    private void Loosen()
    {
        foreach (var index in loosened)
        {
            strong[index] = null;
        }

        loosened.Clear();
        known.Clear();
    }

    // Has the table let go of the values of handles and of the shapes that the guest does not reach. Whatever leads to one was gone through, and holds it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=075BA9
    // Broiler-Falsified-If: it is called while a stand-in was not gone through
    // Broiler-Human:        PENDING
    private void Unhand()
    {
        for (var handle = 1; handle < handles; handle++)
        {
            if ((states[handle] & Reached) == 0)
            {
                held[handle] = null;
            }
        }

        for (var layout = 1; layout < layoutCount; layout++)
        {
            if ((layoutStates[layout] & Reached) == 0 && layouts[layout] is { } shape)
            {
                faintLayouts[layout] ??= new WeakReference<JsShape>(shape);
                layouts[layout] = null;
            }
        }
    }

    // The blocks kept so far, and whether each was before; and the handles and the layouts. It is what there is to take back.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9512A5
    // Broiler-Human:        PENDING
    private readonly List<(ulong Block, bool Before)> claimed = [];
    private readonly List<int> keptHandles = [], keptLayouts = [];

    /// <summary>Has everything be as it was before the first stand-in was kept. Those that were made since stay, and the table holds all of them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=399713
    // Broiler-Falsified-If: a block is taken for one that was kept, or for one that was not, wrongly
    // Broiler-Human:        PENDING
    private void Unkeep()
    {
        foreach (var (reference, before) in claimed)
        {
            KindOf(Block(reference)) &= before ? ~Marked : ~(Marked | Faint);
        }

        foreach (var handle in keptHandles)
        {
            states[handle] &= unchecked((byte)~Kept);
        }

        foreach (var layout in keptLayouts)
        {
            layoutStates[layout] &= unchecked((byte)~Kept);
        }

        foreach (var index in known)
        {
            strong[index] = null;
        }

        keeping.Clear();
        loosened.Clear();
        known.Clear();
        Forget();
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=704E33
    // Broiler-Human:        PENDING
    private void Forget()
    {
        claimed.Clear();
        keptHandles.Clear();
        keptLayouts.Clear();
    }

    // ---- asking the .NET collector -----------------------------------------------------------------

    // Those asked about, whether the table held each, and where in the group what it held itself is, or minus one; and the handles and layouts whose values are in there.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=59B18E
    // Broiler-Human:        PENDING
    private readonly List<(int Index, bool Held, int Named)> asked = [];
    private readonly List<(int Number, int At)> askedHandles = [], askedLayouts = [];

    /// <summary>Asks the .NET collector whether anybody holds any of the stand-ins of blocks nobody has reached yet, and lets go of all of them if it answers that nobody does.</summary>
    /// <remarks>
    /// <para>
    /// <b>One answer is enough for all of them.</b> Whatever could not be made again is put into one group: functions, objects with a state of their own, the values of handles, shapes. Every
    /// stand-in holds the group in the place of what its block names, and nothing else does. If it is gone after a run, nobody held any of them, and not one block was gone through for it.
    /// </para>
    /// <para>
    /// <b>If it is not, nothing was lost.</b> All of it is in there and goes back to where it was, and who holds what is found out one by one. A stand-in that could be made again and is
    /// gone leaves its block as if it never had one.
    /// </para>
    /// <para>
    /// <b>A function does not hold the group itself.</b> All that its block names are its scope and its <c>this</c>, which are fields of its own; if one of them lies in a block nobody has
    /// reached, that one holds the group.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=F60B75
    // Broiler-Falsified-If: something that could not be made again is let go of while somebody holds a stand-in whose block leads to it
    // Broiler-Human:        PENDING
    private bool Inquire(bool old)
    {
        // An instruction's lookups hold shapes, and those what objects inherit from. They are made again when they are missed.
        engine.ForgetRemembered();
        var group = Together();
        GC.Collect(old ? 2 : 1);
        return Answer(group);
    }

    // How long a part of the group is: an array much longer is an old one to the .NET collector from the beginning.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BD6CDE
    // Broiler-Human:        PENDING
    private const int Part = 8000;

    // Has the table let go of all of them, and answers what finds the group. No local of a caller may hold one of them.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=FBBF9C
    // Broiler-Falsified-If: something the table lets go of is neither in the group nor one that could be made again
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.NoInlining)]
    private WeakReference<object?[]> Together()
    {
        var first = new object?[Part];
        var last = first;
        var count = 0;

        for (var index = 1; index < standIns; index++)
        {
            if (Unreached(index) is not { } what)
            {
                continue;
            }

            // One the table did not hold is of a faint block, and is not asked what it is: that would make the block firm.
            var holds = strong[index] is not null;
            var named = Named(what) is { } names ? Add(names) : -1;

            if (!holds || !IsReplaceable(what))
            {
                _ = Add(what);
            }

            strong[index] = null;
            Name(what, first);
            asked.Add((index, holds, named));
        }

        for (var handle = 1; handle < handles; handle++)
        {
            if (states[handle] == Allocated && held[handle] is { } value)
            {
                askedHandles.Add((handle, Add(value)));
                held[handle] = null;
            }
        }

        for (var layout = 1; layout < layoutCount; layout++)
        {
            if (layoutStates[layout] == 0 && layouts[layout] is { } shape)
            {
                askedLayouts.Add((layout, Add(shape)));
                faintLayouts[layout] ??= new WeakReference<JsShape>(shape);
                layouts[layout] = null;
            }
        }

        return new WeakReference<object?[]>(first);

        // The first of a part's places is for the part behind it.
        int Add(object thing)
        {
            var at = 1 + (count % (Part - 1));

            if (at == 1 && count > 0)
            {
                var next = new object?[Part];
                last[0] = next;
                last = next;
            }

            last[at] = thing;
            return count++;
        }
    }

    // Puts back what there still is.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=6EBF27
    // Broiler-Falsified-If: the group is still there and the table, a handle, a layout or a stand-in does not hold what it did
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.NoInlining)]
    private bool Answer(WeakReference<object?[]> group)
    {
        var parts = new List<object?[]>();

        for (var part = group.TryGetTarget(out var first) ? first : null; part is not null; part = (object?[]?)part[0])
        {
            parts.Add(part);
        }

        foreach (var (index, holds, named) in asked)
        {
            if (weak[index].TryGetTarget(out var what))
            {
                strong[index] = holds ? what : null;
                Name(what, named < 0 ? null : (object?[]?)In(named));
                continue;
            }

            var block = Block(blockOf[index]);
            *(int*)(block + StandInOf(KindOf(block) & KindBits)) = 0;
            blockOf[index] = 0;
            freeStandIns.Push(index);
        }

        if (parts.Count != 0)
        {
            foreach (var (handle, at) in askedHandles)
            {
                held[handle] = In(at);
            }

            foreach (var (layout, at) in askedLayouts)
            {
                layouts[layout] = (JsShape?)In(at);
            }
        }

        asked.Clear();
        askedHandles.Clear();
        askedLayouts.Clear();
        return parts.Count != 0;

        object? In(int at) => parts[at / (Part - 1)][1 + (at % (Part - 1))];
    }

    // What a stand-in holds of what its block names, for as long as nothing else holds the block.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=EF646F
    // Broiler-Human:        PENDING
    private static object?[]? Named(object what) => what switch
    {
        JsEnvironment environment => environment.Kept,
        JsScriptFunction => null,
        _ => Unsafe.As<JsObject>(what).Laid!.Kept,
    };

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3DF0B2
    // Broiler-Human:        PENDING
    private static void Name(object what, object?[]? names)
    {
        if (what is JsEnvironment environment)
        {
            environment.Kept = names;
        }
        else if (what is not JsScriptFunction)
        {
            Unsafe.As<JsObject>(what).Laid!.Kept = names;
        }
    }

    // Whether a stand-in could be made again, and nobody would tell.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D93E91
    // Broiler-Human:        PENDING
    private static bool IsReplaceable(object what) => what switch
    {
        JsEnvironment environment => environment.IsReplaceable,
        JsScriptFunction => false,
        _ => Unsafe.As<JsObject>(what).IsReplaceable,
    };

    // ---- mirroring ---------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F4DB8B
    // Broiler-Falsified-If: a block the guest reaches is made faint
    // Broiler-Human:        PENDING
    private bool Claim(ulong reference, out byte* block)
    {
        block = Block(reference);

        if ((KindOf(block) & Marked) != 0)
        {
            return false;
        }

        claimed.Add((reference, (KindOf(block) & Faint) != 0));
        KindOf(block) |= Marked | Faint;
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B0D712
    // Broiler-Falsified-If: something a faint block names is held by nobody
    // Broiler-Human:        PENDING
    private void Keep(JsScriptFunction function)
    {
        if (!Claim(function.Block, out var block))
        {
            return;
        }

        tables[*(int*)(*(byte**)(block + UbcBlock.Row) + RowProgram)]!.Marked = true;

        // Its environment and its lexical `this` are its own fields, which hold them.
        if (*(ulong*)(block + UbcBlock.Around) != 0 && (KindOf(Block(*(ulong*)(block + UbcBlock.Around))) & Marked) == 0)
        {
            Again(function.Environment!);
        }

        _ = Keep((JsValueCell*)(block + UbcBlock.Own), function.LexicalThis.Reference);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=1C7E97
    // Broiler-Falsified-If: something a faint block names is held by nobody
    // Broiler-Human:        PENDING
    private void Keep(JsEnvironment environment)
    {
        if (!Claim(environment.Block, out var block))
        {
            return;
        }

        if (*(ulong*)(block + UbcBlock.Outer) is var outer and not 0 && (KindOf(Block(outer)) & Marked) == 0)
        {
            Again(environment.Parent!);
        }

        var count = *(int*)(block + UbcBlock.Count);
        var named = environment.Kept;

        if (named is null || named.Length != count)
        {
            named = count == 0 ? [] : new object?[count];
        }

        for (var slot = 0; slot < count; slot++)
        {
            // What was kept for this slot is what it still names: a slot is only written once its scope is firm, and that forgets all of these.
            named[slot] = Keep((JsValueCell*)(block + UbcBlock.Slots) + slot, named[slot]);
        }

        environment.Kept = named;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=EA6BE7
    // Broiler-Falsified-If: something a faint block names is held by nobody
    // Broiler-Human:        PENDING
    private void Keep(JsObject subject)
    {
        var place = subject.Laid!;

        if (!Claim(place.Block, out var block))
        {
            return;
        }

        Stored(block);
        var layout = *(int*)(block + UbcBlock.Form);

        if (layout != 0)
        {
            if ((layoutStates[layout] & Kept) == 0)
            {
                layoutStates[layout] |= Kept;
                keptLayouts.Add(layout);
            }

            place.Shape = layouts[layout] ?? place.Shape ?? throw new JsAbort(JsAbortKind.InternalDefect, "the shape of a kept object is gone");
        }

        // What it inherits from is its own field, which holds that.
        var fields = *(int*)(block + UbcBlock.FieldSpace);
        var elements = (KindOf(block) & KindBits) == UbcBlock.Listed ? *(int*)(block + UbcBlock.Filled) : 0;
        var named = place.Kept;

        if (named is null || named.Length != fields + elements)
        {
            named = fields + elements == 0 ? [] : new object?[fields + elements];
        }

        for (var at = 0; at < named.Length; at++)
        {
            // As with a scope: what was kept for this cell is what it still names.
            named[at] = Keep(at < fields ? *(JsValueCell**)(block + UbcBlock.Fields) + at : *(JsValueCell**)(block + UbcBlock.Elements) + (at - fields), named[at]);
        }

        place.Kept = named;
    }

    // What a cell of a faint block names, for its stand-in to hold; null where the guest reaches it or it names nothing.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=1FEFD1
    // Broiler-Falsified-If: something a faint block names is held by nobody
    // Broiler-Human:        PENDING
    private object? Keep(JsValueCell* cell, object? before = null)
    {
        if (cell->Tag <= JsType.Number)
        {
            return null;
        }

        if (cell->Tag == JsValueCell.Enterable)
        {
            if ((KindOf(Block(cell->Word)) & (Marked | Faint)) == Marked)
            {
                return null;
            }

            var function = FunctionOf(cell->Word);
            Again(function);
            return function;
        }

        if (cell->Tag == JsType.Object && (held[Checked(cell->Word)] ?? before) is JsObject { Laid: { } place })
        {
            cell->Put(place.Block, JsValueCell.Laid);
        }

        if (cell->Tag == JsValueCell.Laid)
        {
            if ((KindOf(Block(cell->Word)) & (Marked | Faint)) == Marked)
            {
                return null;
            }

            var subject = ObjectOf(cell->Word);
            Again(subject);
            return subject;
        }

        var at = Checked(cell->Word);

        if ((states[at] & Reached) != 0)
        {
            return null;
        }

        if ((states[at] & Kept) == 0)
        {
            states[at] |= Kept;
            keptHandles.Add(at);
        }

        return held[at] ?? before ?? throw new JsAbort(JsAbortKind.InternalDefect, "what a scope kept is gone");
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CE9D00
    // Broiler-Human:        PENDING
    private void Again(object what)
    {
        // It may have been made just now, and then the table holds it.
        var index = what switch
        {
            JsEnvironment environment => *(int*)(Block(environment.Block) + RecordStandIn),
            JsScriptFunction function => *(int*)(Block(function.Block) + FunctionStandIn),
            _ => *(int*)(Block(Unsafe.As<JsObject>(what).Laid!.Block) + UbcBlock.LaidOwn),
        };
        strong[index] = what;
        loosened.Add(index);
        keeping.Enqueue(what);
    }

    /// <summary>Has the table hold again what a faint block and all it reaches name, because it is about to be read.</summary>
    /// <remarks>The caller holds the block's stand-in until this is done, by <see cref="GC.KeepAlive"/>, and through it all of them.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=781AF0
    // Broiler-Falsified-If: a faint block is read while the table does not hold what it names
    // Broiler-Human:        PENDING
    private void Firm(ulong reference)
    {
        var waiting = new Stack<ulong>();
        waiting.Push(reference);

        // What stands for a block that still waits is held by nothing but the list it was kept in, and the .NET collector may run at any moment.
        var kept = new List<object?[]>();

        while (waiting.TryPop(out reference))
        {
            var block = Block(reference);

            if ((KindOf(block) & Faint) == 0)
            {
                continue;
            }

            KindOf(block) &= ~Faint;
            var kind = KindOf(block) & KindBits;
            var record = kind == UbcBlock.Record;
            var index = *(int*)(block + StandInOf(kind));
            var what = StandIn(index) ?? throw new JsAbort(JsAbortKind.InternalDefect, "a block outlived the stand-in that kept it");
            strong[index] = what;

            if (kind is UbcBlock.Plain or UbcBlock.Listed or UbcBlock.Raw)
            {
                var subject = Unsafe.As<JsObject>(what);
                var place = subject.Laid!;
                var layout = *(int*)(block + UbcBlock.Form);

                if (layout != 0)
                {
                    layouts[layout] ??= place.Shape;
                    place.Shape = null;
                }

                var fields = *(int*)(block + UbcBlock.FieldSpace);
                var elements = kind == UbcBlock.Listed ? *(int*)(block + UbcBlock.Filled) : 0;

                for (var at = fields + elements - 1; at >= 0; at--)
                {
                    Name(at < fields ? *(JsValueCell**)(block + UbcBlock.Fields) + at : *(JsValueCell**)(block + UbcBlock.Elements) + (at - fields), place.Kept?[at]);
                }

                Release(place.Kept);
                place.Kept = null;
                continue;
            }

            if (!record)
            {
                Push(*(ulong*)(block + UbcBlock.Around));
                Name((JsValueCell*)(block + UbcBlock.Own), Unsafe.As<JsScriptFunction>(what).LexicalThis.Reference);
                continue;
            }

            Push(*(ulong*)(block + UbcBlock.Outer));
            var environment = Unsafe.As<JsEnvironment>(what);
            var named = environment.Kept;

            for (var slot = *(int*)(block + UbcBlock.Count) - 1; slot >= 0; slot--)
            {
                Name((JsValueCell*)(block + UbcBlock.Slots) + slot, named?[slot]);
            }

            Release(named);
            environment.Kept = null;
        }

        GC.KeepAlive(kept);

        void Release(object?[]? named)
        {
            if (named is not null)
            {
                kept.Add(named);
            }
        }

        void Push(ulong next)
        {
            if (next != 0)
            {
                waiting.Push(next);
            }
        }

        void Name(JsValueCell* cell, object? what)
        {
            if (cell->Tag <= JsType.Number)
            {
                return;
            }

            if (cell->Tag >= JsValueCell.Enterable)
            {
                Push(cell->Word);
                return;
            }

            held[(int)(uint)cell->Word] ??= what;
        }
    }

    // ---- giving back -------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=23DF41
    // Broiler-Falsified-If: the rows of a program a frame or a block names are let go of
    // Broiler-Human:        PENDING
    private void Tables()
    {
        for (var index = 0; index < tables.Count; index++)
        {
            if (tables[index] is not { } table)
            {
                continue;
            }

            if (table.Marked)
            {
                table.Marked = false;
                continue;
            }

            programs.Remove(table.Program);
            tables[index] = null;
            ForgetWays();

            if (ReferenceEquals(lastTable, table))
            {
                (lastProgram, lastTable) = (null, null);
            }
        }
    }

    // Where a block of a kind has the number of its stand-in.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DC4B28
    // Broiler-Falsified-If: it is an offset emitted code writes something else to
    // Broiler-Human:        PENDING
    private static int StandInOf(uint kind) => kind switch
    {
        UbcBlock.Record => RecordStandIn,
        Function => FunctionStandIn,
        _ => UbcBlock.LaidOwn,
    };

    // AN OBJECT PASSES THROUGH LAYOUTS WHILE IT IS MADE, and there is hardly ever one that has such a layout when a collection comes. Were their numbers taken back, every instruction that
    // writes a field of a new object would be told of it again after each collection. So they stay while there are not many, if what they inherit from is there anyway.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=6B0F40
    // Broiler-Falsified-If: a layout keeps an object that nothing else does
    // Broiler-Human:        PENDING
    private void Passing()
    {
        var passed = 0;

        for (var layout = 1; layout < layoutCount; layout++)
        {
            if (layoutStates[layout] == 0 && layouts[layout] is { } shape && Stays(shape.Prototype))
            {
                layoutStates[layout] = Passed;
                passed++;
            }
        }

        for (var layout = 1; layout < layoutCount && passed > 0; layout++)
        {
            if (layoutStates[layout] == Passed)
            {
                layoutStates[layout] = passed <= MostPassed ? Reached : (byte)0;
            }
        }

        // Emitted code reads what is inherited where it lies, so what lies in a block has to be one the guest reaches.
        bool Stays(JsObject? prototype) =>
            prototype is null ||
            (prototype.Laid is { } place ? (KindOf(Block(place.Block)) & (Marked | Faint)) == Marked : ReferenceEquals(prototype, engine.Realm.ObjectPrototype));
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=DD734D
    // Broiler-Human:        PENDING
    private const int MostPassed = 4096;

    // The numbers of shapes no block has are taken back, once no instruction remembers one.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7CCE21
    // Broiler-Falsified-If: a number is given out again while a block or an instruction names it
    // Broiler-Human:        PENDING
    private void Layouts()
    {
        var gone = false;

        for (var layout = 1; layout < layoutCount; layout++)
        {
            switch (layoutStates[layout])
            {
                case 0 when layouts[layout] is not null || faintLayouts[layout] is not null:
                    if ((layouts[layout] ?? (faintLayouts[layout]!.TryGetTarget(out var known) ? known : null)) is { } shape)
                    {
                        shape.Number = 0;
                    }

                    (layouts[layout], faintLayouts[layout]) = (null, null);
                    layoutStates[layout] = Gone;
                    gone = true;
                    break;

                case Kept:
                    // From here on only the objects that have it hold it. An instruction that remembered it could give it to another.
                    gone = true;

                    if (layouts[layout] is { } held)
                    {
                        faintLayouts[layout] ??= new WeakReference<JsShape>(held);
                        layouts[layout] = null;
                    }

                    break;
            }
        }

        if (gone)
        {
            ForgetWays(layoutStates);

            foreach (var table in tables)
            {
                table?.Forget(layoutStates);
            }
        }

        for (var layout = 1; layout < layoutCount; layout++)
        {
            if (layoutStates[layout] == Gone)
            {
                freeLayouts.Push(layout);
            }

            layoutStates[layout] = 0;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D5641E
    // Broiler-Human:        PENDING
    internal const byte Gone = 8, Passed = 16;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=41D13F
    // Broiler-Falsified-If: a marked block is given back
    // Broiler-Human:        PENDING
    private long Sweep()
    {
        var live = 0L;
        new Span<ulong>(lists, UbcBlock.Sizes.Length).Clear();

        for (var index = chunks.Count - 1; index >= 0; index--)
        {
            var (at, size, count, list, alone) = chunks[index];

            if (alone is not null && (KindOf((byte*)at) & Marked) == 0)
            {
                // A large block is given back whole. Most are the storage of a laid one, which is gone too; an object that was moved in with very many cells is one itself, and what
                // stands for it is let go of first.
                if ((KindOf((byte*)at) & KindBits) is var large and not UbcBlock.Free)
                {
                    Release((byte*)at, large, size);
                }

                chunks.RemoveAt(index);
                chunkBytes -= size;
                meter.ReportReleased(Abstractions.VmBudgetDimension.LiveBytes, (ulong)size);
                continue;
            }

            for (var block = (byte*)at + ((long)(count - 1) * size); block >= (byte*)at; block -= size)
            {
                ref var kind = ref KindOf(block);

                if ((kind & Marked) != 0)
                {
                    kind &= ~Marked;
                    live += size;
                    continue;
                }

                if (kind != UbcBlock.Free)
                {
                    Release(block, kind & KindBits, size);
                }

                // One whose generations are used up is never given out again.
                if (*(uint*)block != 0)
                {
                    Link(block, list);
                }
            }
        }

        return live;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=399982
    // Broiler-Falsified-If: a generation is used again
    // Broiler-Human:        PENDING
    private void Release(byte* block, uint kind, int size)
    {
        if (kind != Storage && *(int*)(block + StandInOf(kind)) is var index and not 0)
        {
            strong[index] = null;
            weak[index].SetTarget(null!);
            blockOf[index] = 0;
            freeStandIns.Push(index);
        }

        *(uint*)block = *(uint*)block == UbcBlock.Generations ? 0 : *(uint*)block + 1;
        KindOf(block) = UbcBlock.Free;

        if (Stress)
        {
            new Span<byte>(block + UbcBlock.NextFree, size - UbcBlock.NextFree).Fill(0xDD);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B10E49
    // Broiler-Falsified-If: a handle that was reached is given back
    // Broiler-Human:        PENDING
    private void Handles()
    {
        for (var at = 1; at < handles; at++)
        {
            switch (states[at])
            {
                case Allocated:
                    held[at] = null;
                    Forget(at);
                    states[at] = 0;

                    // The age of a handle fills its upper half, and one whose ages are used up is never given out again.
                    if (++ages[at] != 0)
                    {
                        spare.Push(at);
                    }

                    break;

                case Allocated | Kept:
                    held[at] = null;
                    states[at] = Allocated;
                    break;

                default:
                    states[at] &= Allocated;
                    break;
            }
        }
    }
}
