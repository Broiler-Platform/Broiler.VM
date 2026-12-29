// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   25
// Annotated:        25/25
// Exempt:           10
// Human-reviewed:   0/25
// IP risk:          Low
// Security risk:    High
// Criteria:         15/15
// Resource impact:  0/10 max
// Unverified:       25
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

    // What going through a handle or a stand-in is taken to cost, in bytes of blocks; and how many bytes of managed memory go with one block only managed code reaches.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B65425
    // Broiler-Human:        PENDING
    private const long EachHandle = 64, EachStandIn = 128, ManagedToFaint = 4096;

    private readonly List<ulong> marking = [];
    private readonly Queue<object> keeping = new();

    // What was given out and what handles were guessed to weigh when a collection was last made, and what makes the next one due.
    private long givenThen;
    private long limitOfBlocks = LeastBetween;
    private long limitOfWeight = LeastBetween;

    // What the .NET collector had after it first ran behind our last collection, and how often it had run.
    private long managedThen = -1;
    private int managedRuns;

    // How many blocks were kept by their stand-ins alone when that was last followed by a run of the .NET collector.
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7E5D66
    // Broiler-Falsified-If: it is called while a routine holds a cell's word that no root names
    // Broiler-Human:        PENDING
    internal void Collect()
    {
        var faint = Once();

        if (faint <= Many())
        {
            return;
        }

        // MANY BLOCKS HAVE ONLY THEIR STAND-INS LEFT, and whether anybody holds those is the other collector's to find out. Most were made since it last ran, so it
        // is asked for the young ones first, and to go through all it has only where that leaves many.
        GC.Collect(1);
        faint = Once();

        if (faint > Many())
        {
            GC.Collect();
            faint = Once();
        }

        faintThen = faint;
    }

    // How many blocks kept by their stand-ins alone are more than the other collector's work is worth: that is more where it has more to go through.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=01FE8F
    // Broiler-Human:        PENDING
    private long Many() => (2L * faintThen) + 1000 + (GC.GetTotalMemory(forceFullCollection: false) / ManagedToFaint);

    // One collection. It answers how many blocks their stand-ins alone keep.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=569D2B
    // Broiler-Falsified-If: a block or a handle the guest or managed code reaches is given back
    // Broiler-Human:        PENDING
    private int Once()
    {
        for (var run = Running; run is not null; run = run.Outer)
        {
            Frames(run.Top);
        }

        Mark((JsValueCell*)(shared + UbcShared.Receiver));
        Drain();
        var faint = Stand();
        Tables();
        var live = Sweep();
        Handles();
        givenThen = *(long*)(shared + UbcShared.Given);

        // WHAT A COLLECTION GOES THROUGH IS WHAT HAS TO BE GIVEN OUT BEFORE THE NEXT ONE, whichever of the three there is much of. Measured by its own kind alone, a
        // program that keeps very many functions and makes objects would go through all of the functions for every few of the objects.
        // It is counted by what is left and not by how long the tables are: they are as long as the most there ever was, and would grow at every collection.
        var walked = live + (EachHandle * (handles - spare.Count)) + (EachStandIn * (standIns - freeStandIns.Count));
        limitOfBlocks = Math.Max(LeastBetween, walked);
        weight = 0;
        limitOfWeight = Math.Max(LeastBetween, walked);
        managedThen = -1;
        managedRuns = GC.CollectionCount(1);
        Due = Stress;
        return faint;
    }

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

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=4B9A9C
    // Broiler-Falsified-If: something met is not marked, or a faint block is taken for one the guest reaches
    // Broiler-Human:        PENDING
    private void Mark(ulong reference)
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=86DC73
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Mark(JsValueCell* cell)
    {
        if (cell->Tag <= JsType.Number)
        {
            return;
        }

        if (cell->Tag == JsValueCell.Enterable)
        {
            Mark(cell->Word);
            return;
        }

        states[Checked(cell->Word)] |= Reached;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B62E3A
    // Broiler-Human:        PENDING
    private int Checked(ulong handle)
    {
        var at = (int)(uint)handle;
        return (uint)at < (uint)handles && ages[at] == (uint)(handle >> 32) && states[at] != 0
            ? at : throw new JsAbort(JsAbortKind.InternalDefect, "a cell the guest reaches holds a handle that was given back");
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A04134
    // Broiler-Falsified-If: a reference in a marked block is not followed
    // Broiler-Human:        PENDING
    private void Drain()
    {
        while (marking.Count != 0)
        {
            var reference = marking[^1];
            marking.RemoveAt(marking.Count - 1);
            var block = Block(reference);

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
        }
    }

    // ---- what managed code keeps -------------------------------------------------------------------

    /// <summary>Goes through the stand-ins: those of blocks that were met are held, and the blocks of the others that somebody holds are kept by them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=517C03
    // Broiler-Falsified-If: the table goes on holding a stand-in whose block only managed code reaches
    // Broiler-Human:        PENDING
    private int Stand()
    {
        for (var index = 1; index < standIns; index++)
        {
            if (blockOf[index] == 0)
            {
                continue;
            }

            var what = StandIn(index);

            if ((KindOf(Block(blockOf[index])) & Marked) != 0)
            {
                // The guest reached it, so nothing here can have let it go.
                strong[index] = what ?? throw new JsAbort(JsAbortKind.InternalDefect, "the stand-in of a block the guest reaches is gone");
                continue;
            }

            // FROM HERE ON ONLY WHAT SOMEBODY ELSE HOLDS KEEPS IT.
            strong[index] = null;

            if (what is not null)
            {
                keeping.Enqueue(what);
            }
        }

        var kept = 0;

        while (keeping.TryDequeue(out var what))
        {
            kept += what is JsEnvironment environment ? Keep(environment) : Keep((JsScriptFunction)what);
        }

        return kept;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6DCA06
    // Broiler-Falsified-If: a block the guest reaches is made faint
    // Broiler-Human:        PENDING
    private bool Claim(ulong reference, out byte* block)
    {
        block = Block(reference);

        if ((KindOf(block) & Marked) != 0)
        {
            return false;
        }

        KindOf(block) |= Marked | Faint;
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=85AC59
    // Broiler-Falsified-If: something a faint block names is held by nobody
    // Broiler-Human:        PENDING
    private int Keep(JsScriptFunction function)
    {
        if (!Claim(function.Block, out var block))
        {
            return 0;
        }

        tables[*(int*)(*(byte**)(block + UbcBlock.Row) + RowProgram)]!.Marked = true;

        // Its environment and its lexical `this` are its own fields, which hold them.
        if (*(ulong*)(block + UbcBlock.Around) != 0 && (KindOf(Block(*(ulong*)(block + UbcBlock.Around))) & Marked) == 0)
        {
            Again(function.Environment!);
        }

        _ = Keep((JsValueCell*)(block + UbcBlock.Own), function.LexicalThis.Reference);
        return 1;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=20456C
    // Broiler-Falsified-If: something a faint block names is held by nobody
    // Broiler-Human:        PENDING
    private int Keep(JsEnvironment environment)
    {
        if (!Claim(environment.Block, out var block))
        {
            return 0;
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
        return 1;
    }

    // What a cell of a faint block names, for its stand-in to hold; null where the guest reaches it or it names nothing.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=48A61E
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

        var at = Checked(cell->Word);

        if ((states[at] & Reached) != 0)
        {
            return null;
        }

        states[at] |= Kept;
        return held[at] ?? before ?? throw new JsAbort(JsAbortKind.InternalDefect, "what a scope kept is gone");
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8957A5
    // Broiler-Human:        PENDING
    private void Again(object what)
    {
        // It may have been made just now, and then the table holds it.
        var index = what is JsEnvironment environment ? *(int*)(Block(environment.Block) + RecordStandIn) : *(int*)(Block(((JsScriptFunction)what).Block) + FunctionStandIn);
        strong[index] = null;
        keeping.Enqueue(what);
    }

    /// <summary>Has the table hold again what a faint block and all it reaches name, because it is about to be read.</summary>
    /// <remarks>The caller holds the block's stand-in, and through it all of them.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=61829A
    // Broiler-Falsified-If: a faint block is read while the table does not hold what it names
    // Broiler-Human:        PENDING
    private void Firm(ulong reference)
    {
        var waiting = new Stack<ulong>();
        waiting.Push(reference);

        while (waiting.TryPop(out reference))
        {
            var block = Block(reference);

            if ((KindOf(block) & Faint) == 0)
            {
                continue;
            }

            KindOf(block) &= ~Faint;
            var record = (KindOf(block) & KindBits) == UbcBlock.Record;
            var index = *(int*)(block + (record ? RecordStandIn : FunctionStandIn));
            var what = StandIn(index) ?? throw new JsAbort(JsAbortKind.InternalDefect, "a block outlived the stand-in that kept it");
            strong[index] = what;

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

            environment.Kept = null;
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

            if (cell->Tag == JsValueCell.Enterable)
            {
                Push(cell->Word);
                return;
            }

            held[(int)(uint)cell->Word] ??= what;
        }
    }

    // ---- giving back -------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=558304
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

                for (var constant = 0; constant < table.Program.Constants.Length; constant++)
                {
                    Mark(table.Held + constant);
                }

                continue;
            }

            programs.Remove(table.Program);
            tables[index] = null;

            if (ReferenceEquals(lastTable, table))
            {
                (lastProgram, lastTable) = (null, null);
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=86E368
    // Broiler-Falsified-If: a marked block is given back
    // Broiler-Human:        PENDING
    private long Sweep()
    {
        var live = 0L;
        new Span<ulong>(lists, UbcBlock.Sizes.Length).Clear();

        for (var index = chunks.Count - 1; index >= 0; index--)
        {
            var (at, size, count, list) = chunks[index];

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

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=172A04
    // Broiler-Falsified-If: a generation is used again
    // Broiler-Human:        PENDING
    private void Release(byte* block, uint kind, int size)
    {
        if (*(int*)(block + (kind == UbcBlock.Record ? RecordStandIn : FunctionStandIn)) is var index and not 0)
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C4CC9D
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
