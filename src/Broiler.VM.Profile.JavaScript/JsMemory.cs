// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   70
// Annotated:        70/70
// Exempt:           51
// Human-reviewed:   0/70
// IP risk:          Low
// Security risk:    High
// Criteria:         20/20
// Resource impact:  2/10 max
// Unverified:       70
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using Broiler.VM.Abstractions;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>A guest value where emitted code reads and writes it: a number or a word, and a tag.</summary>
/// <remarks>
/// <b>It holds no managed reference.</b> A string, a symbol, a BigInt and an object are a handle, which is an entry of
/// <see cref="JsMemory"/>'s table and its generation; a function that can be entered is a reference to its block. A cell whose tag is
/// up to <see cref="JsType.Number"/> is the whole value.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BD0E5D
// Broiler-Human:        PENDING
[StructLayout(LayoutKind.Explicit, Size = Bytes)]
internal struct JsValueCell
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5D857C
    // Broiler-Human:        PENDING
    internal const int Bytes = 16;

    /// <summary>The tag of a function whose block emitted code can enter: an object like any other to everything else.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=34BF4E
    // Broiler-Human:        PENDING
    internal const JsType Enterable = (JsType)10;

    /// <summary>The tag of an ordinary object or an array that lies in a block.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3405FB
    // Broiler-Human:        PENDING
    internal const JsType Laid = (JsType)11;

    /// <summary>The tag of the getter and setter of an accessor property, which only a field of a laid object holds. It is a handle.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A1B250
    // Broiler-Human:        PENDING
    internal const JsType Pair = (JsType)9;

    [FieldOffset(0)]
    internal double Number;

    [FieldOffset(0)]
    internal ulong Word;

    [FieldOffset(8)]
    internal JsType Tag;

    /// <summary>Writes the cell as one piece, because emitted code copies it as one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=95CA91
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Put(ulong word, JsType tag) => Unsafe.WriteUnaligned(ref Unsafe.As<JsValueCell, byte>(ref this), Vector128.Create(word, (ulong)tag));

    /// <summary>How a cell lies, which emitted code is written by.</summary>
    internal static UbcCellLayout Shape { get; } = new()
    {
        Size = Bytes, Number = 0, Tag = 8, NumberTag = (byte)JsType.Number, TruthTag = (byte)JsType.Boolean, LastPlain = (byte)JsType.Number,
        EmptyTag = (byte)JsType.Empty, MissingTag = (byte)JsType.Undefined, NoReceiverTag = (byte)JsType.Null, ObjectTag = (byte)JsType.Object,
        EnterTag = (byte)Enterable, LaidTag = (byte)Laid, TextTag = (byte)JsType.String, EnterCost = JsEngine.EnterCost, ConstructCost = 8,
    };

    /// <summary>Whether a cell lies in this process as <see cref="Shape"/> says.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=837C5A
    // Broiler-Falsified-If: it answers true in a process where emitted code would find a cell's number or tag elsewhere
    // Broiler-Human:        PENDING
    internal static unsafe bool Lies()
    {
        var cell = new JsValueCell { Number = 1.5, Tag = JsType.Number };
        var at = (byte*)&cell;
        return JsValue.Lies() && sizeof(JsValueCell) == Shape.Size && *(double*)(at + Shape.Number) == 1.5 && at[Shape.Tag] == Shape.NumberTag && sizeof(nint) == 8 && BitConverter.IsLittleEndian;
    }
}

/// <summary>A unit as a run finds it: what the program says of it, its cells, and its row in the instance's memory.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=531595
// Broiler-Human:        PENDING
internal sealed unsafe class JsUnitRow
{
    internal required JsProgram Program { get; init; }

    internal required int Unit { get; init; }

    internal required JsCodeUnit Code { get; init; }

    internal required JsCellUnit Cells { get; init; }

    /// <summary>The row emitted code reads, laid out by <see cref="UbcUnitRow"/>.</summary>
    internal required byte* At { get; init; }

    /// <summary>What a frame of the unit takes, with what lies below its first cell.</summary>
    internal required int FrameBytes { get; init; }

    /// <summary>Whether a call enters it without the library's help, and whether emitted code may make that call.</summary>
    internal required bool Called { get; init; }

    internal required bool Fast { get; init; }

    /// <summary>Whether a frame of it needs the arguments as they were passed.</summary>
    internal required bool KeepsArguments { get; init; }

    /// <summary>The addresses of the program's code that are no unit's, by <see cref="UbcCellStub"/>.</summary>
    internal required nint[] Stubs { get; init; }

    /// <summary>Where a run begins the unit whose frame it has made itself, behind the front, or zero where the unit is not begun so.</summary>
    internal required nint Begins { get; init; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F2D6F0
    // Broiler-Human:        PENDING
    internal nint Front => *(nint*)(At + UbcUnitRow.Code);
}

/// <summary>What an instance keeps for a program it runs: the rows of its units and the cells of its constants.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=52D9EF
// Broiler-Human:        PENDING
internal sealed unsafe class JsProgramRows(JsProgram program, JsUnitRow?[] units, byte[] memory, JsValueCell* held, byte* sites, int count)
{
    /// <summary>Has every instruction forget a layout whose number is taken back.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B4CAD9
    // Broiler-Falsified-If: an instruction remembers such a number afterwards
    // Broiler-Human:        PENDING
    internal void Forget(byte[] states)
    {
        for (var site = 0; site < 2 * count; site++)
        {
            var way = sites + ((long)(site >> 1) * UbcSite.Bytes) + ((site & 1) * UbcSite.Way);

            if (Lapses(way, states))
            {
                *(int*)(way + UbcSite.Form) = UbcSite.Nothing;
            }
        }
    }

    /// <summary>Whether a way is of a layout whose number is taken back.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2A3614
    // Broiler-Falsified-If: a way is kept that is of such a number, or leads to it
    // Broiler-Human:        PENDING
    internal static bool Lapses(byte* way, byte[] states)
    {
        var form = *(int*)(way + UbcSite.Form);

        // Zero is what a site has that is about no layout, and just below are those about values, whose epoch ends with them. An accessor's has a bit beside the layout.
        var layout = form < UbcSite.Blockless ? form & int.MaxValue : form;

        if (layout <= 0)
        {
            return false;
        }

        // A write that adds a field gives the block another layout, which has to be one that is held too.
        var how = *(int*)(way + UbcSite.How);
        var next = how >= 0 || how is UbcSite.Away or UbcSite.Long ? layout : (int)*(long*)(way + UbcSite.Word);
        return (states[layout] & states[next] & JsMemory.Reached) == 0;
    }

    internal JsProgram Program { get; } = program;

    internal JsUnitRow?[] Units { get; } = units;

    /// <summary>The pinned array the rows and the constants lie in.</summary>
    internal byte[] Memory { get; } = memory;

    internal JsValueCell* Held { get; } = held;

    internal bool Marked { get; set; }
}

/// <summary>The memory of one instance: the blocks guest scopes, functions and frames lie in, and the table of what stays managed.</summary>
/// <remarks>
/// <para>
/// <b>Two collectors share the guest's graph.</b> Scopes and functions are blocks here (<see cref="UbcBlock"/>); objects and strings are the
/// .NET collector's. A block names a managed object by a handle. Managed code names a block by a <i>stand-in</i>: the one
/// <see cref="JsScriptFunction"/> or <see cref="JsEnvironment"/> there is for it while anything holds that one. <c>JsMemory.Collector.cs</c>
/// says how neither lets go of what the other still reaches, and how a circle through both is let go of.
/// </para>
/// <para>
/// <b>Nothing here is collected but where <see cref="Collect"/> is called</b>, and that is where a routine begins, before it has read anything. Making a
/// block, a handle or a stand-in never collects, so a routine may hold what it was given.
/// </para>
/// <para>
/// <b>The memory is pinned arrays the instance holds</b>, so blocks never move and there is nothing to give back when the instance ends: the
/// arrays go with it. What they take counts against the live and the allocated allowance when it is taken.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=E05D48
// Broiler-Falsified-If: a block or a handle something can still reach is given back
// Broiler-Human:        PENDING
internal sealed unsafe partial class JsMemory
{
    // The family's own kind of block, and what the collector notes in the word a kind is in.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=EBF1CF
    // Broiler-Human:        PENDING
    private const uint Function = UbcBlock.Entered, Marked = 0x80000000, Faint = 0x40000000, KindBits = 0xFF;

    // Where a block's stand-in is noted: bytes emitted code writes zero to, and bytes of a cell that no value uses.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C6171B
    // Broiler-Human:        PENDING
    private const int RecordStandIn = UbcBlock.Count + 4, FunctionStandIn = UbcBlock.Own + 12, OriginAt = UbcBlock.Domain + 4;

    // What a row of a unit says of itself to managed code.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=90179C
    // Broiler-Human:        PENDING
    private const int RowProgram = 24, RowUnit = 28;

    /// <summary>A domain no run is in: a function that carries it is entered by a routine.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3819D9
    // Broiler-Human:        PENDING
    internal const uint Nowhere = uint.MaxValue;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3BACF2
    // Broiler-Human:        PENDING
    private const int SmallestChunk = 4096, LargestChunk = 1 << 20;

    private readonly JsEngine engine;
    private readonly IVmMeter meter;
    private readonly byte* shared;
    private readonly ulong* lists;
    private readonly List<byte[]> kept = [];
    private readonly List<(nint At, int Size, int Count, int List, byte[]? Alone)> chunks = [];
    private long chunkBytes;

    /// <summary>Whether every routine and every block collects, and what is given back is written over.</summary>
    internal bool Stress { get; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=8B4E8F
    // Broiler-Falsified-If: emitted code finds a free block, a domain or a receiver of another instance's there
    // Broiler-Human:        PENDING
    internal JsMemory(JsEngine engine, IVmMeter meter, bool stress)
    {
        this.engine = engine;
        this.meter = meter;
        Stress = stress;
        shared = Aligned(UbcShared.Bytes, clear: true);
        lists = (ulong*)(shared + UbcShared.Lists);
        *(ulong*)(shared + UbcShared.NumberTag) = (byte)JsType.Number;
        *(uint*)(shared + UbcShared.Domain) = Nowhere;
        *(long**)(shared + UbcShared.EpochAt) = JsEpoch.At;

        if (stress)
        {
            // Emitted code finds no free block and asks a routine for each, which collects before it makes one.
            lists = (ulong*)Aligned(8 * UbcBlock.Sizes.Length, clear: true);
            Due = true;
        }

        strong = new object?[16];
        weak = new WeakReference<object>[16];
        blockOf = new ulong[16];
        held = new object?[256];
        ages = new uint[256];
        states = new byte[256];
        Facts(256);
        Notes(64);
        ones = (JsValueCell*)Aligned((UbcShared.Ones + UbcShared.Tags) * JsValueCell.Bytes, clear: true);
        *(JsValueCell**)(shared + UbcShared.OnesAt) = ones;
    }

    internal byte* Shared => shared;

    /// <summary>A pinned array that is this instance's as long as the instance is, and the first address in it that is a multiple of sixteen.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=71481D
    // Broiler-Falsified-If: the address is one the .NET collector may move, or the array can be let go of before the instance is
    // Broiler-Human:        PENDING
    private byte* Aligned(int bytes, bool clear)
    {
        var array = clear ? GC.AllocateArray<byte>(bytes + 16, pinned: true) : GC.AllocateUninitializedArray<byte>(bytes + 16, pinned: true);
        kept.Add(array);
        return Start(array);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=32171A
    // Broiler-Human:        PENDING
    private static byte* Start(byte[] pinned) => (byte*)(((nint)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(pinned)) + 15) & ~15);

    // ---- blocks ------------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D14113
    // Broiler-Human:        PENDING
    private static ref uint KindOf(byte* block) => ref *(uint*)(block + UbcBlock.Kind);

    /// <summary>The block a reference names. One whose block was given back ends the run.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=43E2CC
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static byte* Block(ulong reference)
    {
        var block = (byte*)(reference >> UbcBlock.AddressShift << 4);
        return block != null && *(uint*)block == ((uint)reference & UbcBlock.Generations) ? block : throw Stale();
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=346FC6
    // Broiler-Human:        PENDING
    private static JsAbort Stale() => new(JsAbortKind.InternalDefect, "a reference to a block that was given back was used");

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1659F1
    // Broiler-Human:        PENDING
    private static ulong Refer(byte* block) => ((ulong)block << (UbcBlock.AddressShift - 4)) | *(uint*)block;

    /// <summary>A block of at least <paramref name="bytes"/>, whose kind is still that of a free one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=1032F3
    // Broiler-Falsified-If: a block is answered that somebody else has
    // Broiler-Human:        PENDING
    private byte* Take(int bytes)
    {
        var list = UbcBlock.SizeOf(bytes);

        if (lists[list] == 0)
        {
            Chunk(list);
        }

        var block = (byte*)lists[list];
        lists[list] = *(ulong*)(block + UbcBlock.NextFree);
        ref var given = ref *(long*)(shared + UbcShared.Given);
        given += UbcBlock.Sizes[list];
        Ask(given - givenThen >= limitOfBlocks);
        return block;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=822F70
    // Broiler-Falsified-If: memory is taken that neither allowance was asked for, or a block's address does not fit a reference
    // Broiler-Human:        PENDING
    private void Chunk(int list)
    {
        var size = UbcBlock.Sizes[list];
        var bytes = Math.Max(size, (int)Math.Clamp(chunkBytes / 4, SmallestChunk, LargestChunk) / size * size);

        Charge(bytes);

        // One that is a block alone is let go of with it.
        var alone = size >= LargestChunk ? GC.AllocateArray<byte>(bytes + 16, pinned: true) : null;
        var at = alone is null ? Aligned(bytes, clear: true) : Start(alone);

        if ((ulong)at + (ulong)bytes > 1UL << (64 - UbcBlock.AddressShift + 4))
        {
            throw new JsAbort(JsAbortKind.InternalDefect, "a block's address does not fit a reference");
        }

        chunkBytes += bytes;
        chunks.Add(((nint)at, size, bytes / size, list, alone));

        for (var block = at + bytes - size; block >= at; block -= size)
        {
            *(uint*)block = 1;
            Link(block, list);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=241D99
    // Broiler-Human:        PENDING
    private void Charge(int bytes)
    {
        if (!meter.TryCharge(VmBudgetDimension.LiveBytes, (ulong)bytes) || !meter.TryCharge(VmBudgetDimension.AllocatedBytes, (ulong)bytes))
        {
            throw new JsAbort(JsAbortKind.Exhausted, "the memory guest scopes, functions and frames lie in is spent");
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=132175
    // Broiler-Human:        PENDING
    private void Link(byte* block, int list)
    {
        *(ulong*)(block + UbcBlock.NextFree) = lists[list];
        lists[list] = (ulong)block;
    }

    // ---- the frames' memory ------------------------------------------------------------------------

    private readonly List<(nint From, nint Limit)> segments = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=1AFB19
    // Broiler-Human:        PENDING
    private const int FirstSegment = 1 << 18, SegmentSlack = 1 << 14;

    /// <summary>Where a frame that no frame entered begins, behind <paramref name="above"/>, and the highest address one it enters may.</summary>
    /// <remarks>Beyond the limit there is room for one frame of any unit's arguments, which are written before the frame is known to fit.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=1863D9
    // Broiler-Falsified-If: a frame is placed over one that still stands, or past the end of its segment
    // Broiler-Human:        PENDING
    internal byte* Room(byte* above, int bytes, out nint limit)
    {
        for (var at = segments.Count - 1; above != null && at >= 0; at--)
        {
            if ((nint)above > segments[at].From && (nint)above <= segments[at].Limit + SegmentSlack)
            {
                if ((nint)above + bytes <= segments[at].Limit)
                {
                    limit = segments[at].Limit;
                    return above;
                }

                break;
            }
        }

        // The segments are used in their order: one behind the one the frames above stand in is free.
        var next = 0;

        while (next < segments.Count && above != null && !((nint)above > segments[next].From && (nint)above <= segments[next].Limit + SegmentSlack))
        {
            next++;
        }

        for (next = above == null ? 0 : next + 1; next < segments.Count; next++)
        {
            if (segments[next].From + UbcCellFrame.Bytes + bytes <= segments[next].Limit)
            {
                limit = segments[next].Limit;
                return (byte*)segments[next].From + UbcCellFrame.Bytes;
            }
        }

        var size = Math.Max(segments.Count == 0 ? FirstSegment : (int)Math.Min(1L << 26, (segments[^1].Limit - segments[^1].From) * 4), (bytes * 2) + (2 * SegmentSlack));

        // The first is part of what an instance is counted with from the start.
        if (segments.Count != 0)
        {
            Charge(size);
        }

        var from = Aligned(size, clear: false);
        limit = (nint)from + size - (2 * SegmentSlack);
        segments.Add(((nint)from, limit));
        return from + UbcCellFrame.Bytes;
    }

    // ---- handles -----------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=182707
    // Broiler-Human:        PENDING
    internal const byte Allocated = 1, Reached = 2, Kept = 4;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BE2854
    // Broiler-Human:        PENDING
    private const int LongText = 1024;

    private object?[] held;
    private uint[] ages;
    private byte[] states;
    private readonly Stack<int> spare = new();

    // The long texts that were weighed. It holds none of them.
    private readonly ConditionalWeakTable<string, object> weighed = [];
    private int handles = 1;
    private long weight;

    // The long texts among them have an allowance of their own: a program that makes one longer and longer has made much at each step and little that there is to go through.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=072AD5
    // Broiler-Human:        PENDING
    private long longWeight;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=956CC1
    // Broiler-Human:        PENDING
    private const long MostLong = 32 << 20;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=21345B
    // Broiler-Falsified-If: the handle names an entry that is still another's
    // Broiler-Human:        PENDING
    private ulong Enlist(object what, int bytes)
    {
        if (!spare.TryPop(out var at))
        {
            at = handles++;

            if (at == held.Length)
            {
                Array.Resize(ref held, at * 2);
                Array.Resize(ref ages, at * 2);
                Array.Resize(ref states, at * 2);
                Facts(at * 2);
            }
        }

        held[at] = what;
        states[at] = Allocated;
        facts[at] = new JsHeldFacts { Length = what is string known ? known.Length : 0 };

        if (bytes < 2 * LongText)
        {
            weight += bytes;
            Ask(weight >= limitOfWeight);
        }
        else
        {
            longWeight += bytes;
            Ask(longWeight >= Math.Max(MostLong, limitOfWeight));
        }

        return ((ulong)ages[at] << 32) | (uint)at;
    }

    // What a handle to a text may keep from being let go of. A handle is made each time a text is met, and most name one that was there already: a long one is weighed
    // when it is first met and never again, or a program that reads a long text piece by piece would have everything it keeps gone through for each.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=10FE19
    // Broiler-Human:        PENDING
    private int WeightOf(string text) =>
        text.Length < LongText || weighed.TryAdd(text, this) ? (int)Math.Min(40 + (2L * text.Length), int.MaxValue) : 64;

    /// <summary>What a handle stands for.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=475137
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private object Held(ulong handle)
    {
        var at = (int)(uint)handle;
        return ages[at] == (uint)(handle >> 32) && held[at] is { } what ? what : throw new JsAbort(JsAbortKind.InternalDefect, "a handle that was given back was used");
    }

    // ---- between cells and values ------------------------------------------------------------------

    /// <summary>The value a cell holds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A460D0
    // Broiler-Falsified-If: a cell is read as another value than was written to it
    // Broiler-Human:        PENDING
    internal JsValue Read(JsValueCell* cell)
    {
        Read(cell, out var value);
        return value;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=968A00
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Read(JsValueCell* cell, out JsValue value)
    {
        if (cell->Tag <= JsType.Number)
        {
            // A truth value's number is one or zero, and that of the others means nothing.
            JsValue.Make(out value, cell->Tag, cell->Tag >= JsType.Boolean ? cell->Word : 0);
            return;
        }

        ReadOther(cell, out value);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CCBD3A
    // Broiler-Human:        PENDING
    private void ReadOther(JsValueCell* cell, out JsValue value)
    {
        switch (cell->Tag)
        {
            case JsValueCell.Laid:
                JsValue.Make(out value, JsType.Object, ObjectOf(cell->Word));
                return;

            case JsValueCell.Enterable:
                JsValue.Make(out value, JsType.Object, FunctionOf(cell->Word));
                return;

            case JsValueCell.Pair:
                value = JsValue.Accessor(Unsafe.As<JsAccessorPair>(Held(cell->Word)));
                return;

            default:
                var what = Held(cell->Word);
                JsValue.Make(out value, cell->Tag, what is JsJoinedText joined ? joined.Whole : what);
                return;
        }
    }

    /// <summary>Has a cell hold a value.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=AFDD12
    // Broiler-Human:        PENDING
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Write(JsValueCell* cell, in JsValue value)
    {
        if (value.Type <= JsType.Number)
        {
            cell->Put(BitConverter.DoubleToUInt64Bits(value.AsNumber()), value.Type);
            return;
        }

        cell->Put(WordOf(in value, out var tag), tag);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=43C0A5
    // Broiler-Human:        PENDING
    private ulong WordOf(in JsValue value, out JsType tag)
    {
        tag = value.Type;
        var what = value.Reference!;

        if (tag != JsType.Object)
        {
            if (what is not string text)
            {
                return Enlist(what, 64);
            }

            return text.Length == 1 && text[0] < UbcShared.Ones ? One(text[0]) : Enlist(text, WeightOf(text));
        }

        // An object keeps the last handle it was given, which is good while the table says so. A function with a block has none.
        var subject = Unsafe.As<JsObject>(what);

        if (subject.Laid is not null || laying == 0)
        {
            if (ReferenceTo(subject) is var laid and not 0)
            {
                tag = JsValueCell.Laid;
                return laid;
            }
        }

        var known = subject.Listed;

        if ((uint)known < (uint)held.Length && ReferenceEquals(held[known], subject))
        {
            return ((ulong)ages[known] << 32) | (uint)known;
        }

        if (subject is JsScriptFunction function && ReferenceTo(function) is var reference and not 0)
        {
            tag = JsValueCell.Enterable;
            return reference;
        }

        var handle = Enlist(subject, 64);
        subject.Listed = (int)(uint)handle;
        return handle;
    }

    // ---- stand-ins ---------------------------------------------------------------------------------

    // Per stand-in: what holds it while the guest reaches its block, what finds it while only managed code holds it, and its block.
    private object?[] strong;
    private WeakReference<object>[] weak;
    private ulong[] blockOf;
    private readonly Stack<int> freeStandIns = new();
    private int standIns = 1;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B44ACD
    // Broiler-Falsified-If: two stand-ins stand for one block
    // Broiler-Human:        PENDING
    private object? StandIn(int index) => strong[index] ?? (weak[index].TryGetTarget(out var what) ? what : null);

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=3C7D69
    // Broiler-Falsified-If: two stand-ins stand for one block
    // Broiler-Human:        PENDING
    private void Stand(byte* block, int at, ulong reference, object what)
    {
        if (!freeStandIns.TryPop(out var index))
        {
            index = standIns++;

            if (index == strong.Length)
            {
                Array.Resize(ref strong, index * 2);
                Array.Resize(ref weak, index * 2);
                Array.Resize(ref blockOf, index * 2);
            }

            weak[index] = new WeakReference<object>(what);
        }
        else
        {
            weak[index].SetTarget(what);
        }

        strong[index] = what;
        blockOf[index] = reference;
        *(int*)(block + at) = index;
        weight += 128;
        Ask(weight >= limitOfWeight);
    }

    /// <summary>The reference to a function's block, made if it has none yet, or zero for one no frame is entered through.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=8BD016
    // Broiler-Falsified-If: a function or a scope gets a second block, or a faint one is answered
    // Broiler-Human:        PENDING
    internal ulong ReferenceTo(JsScriptFunction function)
    {
        if (function.Block != 0)
        {
            if ((KindOf(Block(function.Block)) & Faint) != 0)
            {
                Firm(function.Block);
                GC.KeepAlive(function);
            }

            return function.Block;
        }

        if (RowOf(function.Program, function.Unit) is not { Front: not 0 } row)
        {
            return 0;
        }

        var arrow = row.Code.IsArrow;
        var around = function.Environment is { } environment ? ReferenceTo(environment) : 0;
        var fast = row.Fast && (!arrow || (function.LexicalThisBinding is null && function.LexicalNewTarget.Type == JsType.Undefined));
        var block = FunctionBlock(row, around, fast ? DomainOf(function.Realm!) : Nowhere, OriginOf(function.ScriptOrModule));

        if (arrow)
        {
            Write((JsValueCell*)(block + UbcBlock.Own), function.LexicalThis);
        }

        function.Block = Refer(block);
        Stand(block, FunctionStandIn, function.Block, function);
        return function.Block;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9265E6
    // Broiler-Human:        PENDING
    private byte* FunctionBlock(JsUnitRow row, ulong around, uint domain, uint origin)
    {
        var block = Take(UbcBlock.Own + JsValueCell.Bytes);
        KindOf(block) = Function;
        *(byte**)(block + UbcBlock.Row) = row.At;
        *(ulong*)(block + UbcBlock.Around) = around;
        *(uint*)(block + UbcBlock.Domain) = domain;
        *(uint*)(block + OriginAt) = origin;
        *(ulong*)(block + UbcBlock.Own) = 0;
        *(ulong*)(block + UbcBlock.Own + 8) = (byte)JsType.Undefined;
        return block;
    }

    /// <summary>
    /// A cell for a function made here and seen by nobody else yet, whose stand-in is made when managed code first asks for it, or false for one that has to
    /// begin as a managed object.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=0E9DB6
    // Broiler-Falsified-If: a function is made without a managed object that needs more than its block holds
    // Broiler-Human:        PENDING
    internal bool TryClosure(JsProgram program, int unit, ulong around, JsValueCell* receiver, uint origin, JsValueCell* made)
    {
        if (RowOf(program, unit) is not { Fast: true } row)
        {
            return false;
        }

        var block = FunctionBlock(row, around, *(uint*)(shared + UbcShared.Domain), origin);

        if (row.Code.IsArrow)
        {
            ((JsValueCell*)(block + UbcBlock.Own))->Word = receiver->Word;
            ((JsValueCell*)(block + UbcBlock.Own))->Tag = receiver->Tag;
        }

        made->Word = Refer(block);
        made->Tag = JsValueCell.Enterable;
        return true;
    }

    /// <summary>The function a reference names, as managed code knows it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=AA8AD8
    // Broiler-Falsified-If: managed code is given another object for a block than the one that stands for it
    // Broiler-Human:        PENDING
    internal JsScriptFunction FunctionOf(ulong reference)
    {
        var block = Block(reference);

        if (*(int*)(block + FunctionStandIn) is var index and not 0)
        {
            return Unsafe.As<JsScriptFunction>(StandIn(index))!;
        }

        var row = RowAt(*(byte**)(block + UbcBlock.Row));
        var function = (JsScriptFunction)domains[(int)*(uint*)(block + UbcBlock.Domain)].CreateClosure(
            row.Program, row.Unit, EnvironmentOf(*(ulong*)(block + UbcBlock.Around))!, Read((JsValueCell*)(block + UbcBlock.Own)), null, JsValue.Undefined, null,
            origins[(int)*(uint*)(block + OriginAt)]);
        function.Block = reference;
        Stand(block, FunctionStandIn, reference, function);
        return function;
    }

    /// <summary>The function a reference names if managed code knows it already, or null.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=31BD9D
    // Broiler-Human:        PENDING
    internal JsScriptFunction? Known(ulong reference) =>
        *(int*)(Block(reference) + FunctionStandIn) is var index and not 0 ? Unsafe.As<JsScriptFunction>(StandIn(index)) : null;

    /// <summary>The values in a record, as an array.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=024440
    // Broiler-Human:        PENDING
    internal JsValue[] Values(ulong record) => Values(SlotOf(record, 0, 0), SlotsOf(record));

    /// <summary>The values in so many cells next to each other.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=2926A6
    // Broiler-Human:        PENDING
    internal JsValue[] Values(JsValueCell* cells, int count)
    {
        var values = count == 0 ? [] : new JsValue[count];

        for (var at = 0; at < count; at++)
        {
            Read(cells + at, out values[at]);
        }

        return values;
    }

    /// <summary>What the frame of a function takes from its block, and whether emitted code could have entered it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=667E8B
    // Broiler-Human:        PENDING
    internal static (ulong Around, uint Origin, bool Fast) Entered(ulong reference)
    {
        var block = Block(reference);
        return (*(ulong*)(block + UbcBlock.Around), *(uint*)(block + OriginAt), *(uint*)(block + UbcBlock.Domain) != Nowhere);
    }

    /// <summary>The reference to a scope's block. A scope that was made by managed code moves into one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=FF9E5A
    // Broiler-Falsified-If: a function or a scope gets a second block, or a faint one is answered
    // Broiler-Human:        PENDING
    internal ulong ReferenceTo(JsEnvironment environment)
    {
        if (environment.Block != 0)
        {
            if ((KindOf(Block(environment.Block)) & Faint) != 0)
            {
                Firm(environment.Block);
                GC.KeepAlive(environment);
            }

            return environment.Block;
        }

        var slots = environment.Slots;
        var outer = environment.Parent is { } parent ? ReferenceTo(parent) : 0;
        var block = Record(slots.Length, outer);

        // It has its reference before its slots are read: a function in one of them may stand in this very scope.
        var reference = Refer(block);
        environment.Move(this, reference);
        Stand(block, RecordStandIn, reference, environment);

        for (var slot = 0; slot < slots.Length; slot++)
        {
            Write((JsValueCell*)(block + UbcBlock.Slots) + slot, in slots[slot]);
        }

        return reference;
    }

    /// <summary>A record of empty slots.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=871EA9
    // Broiler-Human:        PENDING
    private byte* Record(int slots, ulong outer)
    {
        var block = Take(UbcBlock.Slots + (JsValueCell.Bytes * slots));
        KindOf(block) = UbcBlock.Record;
        *(ulong*)(block + UbcBlock.Outer) = outer;
        *(ulong*)(block + UbcBlock.Count) = (uint)slots;

        for (var slot = 0; slot < slots; slot++)
        {
            ((JsValueCell*)(block + UbcBlock.Slots))[slot].Tag = JsType.Empty;
        }

        return block;
    }

    /// <summary>A new record whose first slots are copies of cells, or of another record's slots.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2E6E7F
    // Broiler-Falsified-If: a slot of the new record is left as the block was found
    // Broiler-Human:        PENDING
    internal ulong RecordFrom(int slots, ulong outer, JsValueCell* cells, int count)
    {
        var block = Record(slots, outer);

        for (var slot = 0; slot < count && slot < slots; slot++)
        {
            ((JsValueCell*)(block + UbcBlock.Slots))[slot] = cells[slot];
        }

        return Refer(block);
    }

    /// <summary>The record outside another, zero for none.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9AAD8A
    // Broiler-Human:        PENDING
    internal static ulong Outer(ulong reference) => *(ulong*)(Block(reference) + UbcBlock.Outer);

    /// <summary>A record's slot, or null for one it does not have.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B84D31
    // Broiler-Falsified-If: a cell outside the record is answered
    // Broiler-Human:        PENDING
    internal static JsValueCell* SlotOf(ulong reference, int links, int slot)
    {
        for (; links > 0 && reference != 0; links--)
        {
            reference = Outer(reference);
        }

        if (reference == 0)
        {
            return null;
        }

        var block = Block(reference);
        return (KindOf(block) & KindBits) == UbcBlock.Record && (uint)slot < *(uint*)(block + UbcBlock.Count) ? (JsValueCell*)(block + UbcBlock.Slots) + slot : null;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=61DFCC
    // Broiler-Human:        PENDING
    internal static int SlotsOf(ulong reference) => *(int*)(Block(reference) + UbcBlock.Count);

    /// <summary>The scope a reference names, as managed code knows it, or null for none.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B866ED
    // Broiler-Falsified-If: managed code is given another object for a record than the one that stands for it
    // Broiler-Human:        PENDING
    internal JsEnvironment? EnvironmentOf(ulong reference)
    {
        if (reference == 0)
        {
            return null;
        }

        var block = Block(reference);

        if (*(int*)(block + RecordStandIn) is var index and not 0)
        {
            return Unsafe.As<JsEnvironment>(StandIn(index))!;
        }

        var environment = new JsEnvironment(this, reference);
        Stand(block, RecordStandIn, reference, environment);
        return environment;
    }

    /// <summary>A slot of a scope that managed code asks for, which is firm from here on.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BE9D14
    // Broiler-Human:        PENDING
    internal JsValue ReadSlot(JsEnvironment environment, int slot) => Read(Asked(environment, slot));

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3154AE
    // Broiler-Human:        PENDING
    internal void WriteSlot(JsEnvironment environment, int slot, in JsValue value) => Write(Asked(environment, slot), in value);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=09123B
    // Broiler-Human:        PENDING
    private JsValueCell* Asked(JsEnvironment environment, int slot)
    {
        var cell = SlotOf(ReferenceTo(environment), 0, slot);
        return cell != null ? cell : throw new IndexOutOfRangeException();
    }

    // ---- programs, realms and referrers ------------------------------------------------------------

    private readonly Dictionary<JsProgram, int> programs = [];
    private readonly List<JsProgramRows?> tables = [];
    private JsProgram? lastProgram;
    private JsProgramRows? lastTable;

    /// <summary>What is known of a unit, or null for one that has no cells or whose frames suspend.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A67EC0
    // Broiler-Human:        PENDING
    internal JsUnitRow? RowOf(JsProgram program, int unit) => (ReferenceEquals(program, lastProgram) ? lastTable! : TableOf(program)).Units[unit];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=63EDA2
    // Broiler-Human:        PENDING
    internal JsUnitRow RowAt(byte* row) => tables[*(int*)(row + RowProgram)]!.Units[*(int*)(row + RowUnit)]!;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E57B69
    // Broiler-Human:        PENDING
    private JsProgramRows TableOf(JsProgram program)
    {
        if (!programs.TryGetValue(program, out var index))
        {
            index = tables.IndexOf(null);

            if (index < 0)
            {
                index = tables.Count;
                tables.Add(null);
            }

            tables[index] = engine.RowsOf(this, program, index);
            programs.Add(program, index);
        }

        lastProgram = program;
        return lastTable = tables[index]!;
    }

    /// <summary>Memory for a program's rows and constants, which is the program's as long as something here names it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F9C99D
    // Broiler-Human:        PENDING
    internal static byte[] RowMemory(int units, int constants, int sites, out byte* rows, out JsValueCell* cells, out byte* remembered)
    {
        var memory = GC.AllocateArray<byte>((UbcUnitRow.Bytes * units) + (JsValueCell.Bytes * constants) + (UbcSite.Bytes * sites) + 16, pinned: true);
        rows = Start(memory);
        cells = (JsValueCell*)(rows + (UbcUnitRow.Bytes * units));
        remembered = (byte*)(cells + constants);

        for (var site = 0; site < sites; site++)
        {
            *(int*)(remembered + (site * UbcSite.Bytes) + UbcSite.Form) = UbcSite.Nothing;
            *(int*)(remembered + (site * UbcSite.Bytes) + UbcSite.Way + UbcSite.Form) = UbcSite.Nothing;
        }

        return memory;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FC2720
    // Broiler-Human:        PENDING
    internal static void Name(byte* row, int program, int unit)
    {
        *(int*)(row + RowProgram) = program;
        *(int*)(row + RowUnit) = unit;
    }

    private readonly List<JsRealm> domains = [];
    private readonly List<string> origins = [string.Empty];
    private readonly Dictionary<string, uint> originOf = new(StringComparer.Ordinal) { [string.Empty] = 0 };

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B96373
    // Broiler-Human:        PENDING
    internal uint DomainOf(JsRealm realm)
    {
        // There is mostly one.
        var at = domains.Count != 0 && ReferenceEquals(domains[0], realm) ? 0 : domains.IndexOf(realm);

        if (at < 0)
        {
            at = domains.Count;
            domains.Add(realm);
        }

        return (uint)at;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=29D00B
    // Broiler-Human:        PENDING
    internal uint OriginOf(string referrer)
    {
        // It is nearly always the one that was asked for last.
        if (ReferenceEquals(origins[(int)lastOrigin], referrer))
        {
            return lastOrigin;
        }

        if (!originOf.TryGetValue(referrer, out var at))
        {
            at = (uint)origins.Count;
            origins.Add(referrer);
            originOf.Add(referrer, at);
        }

        lastOrigin = at;
        return at;
    }

    private uint lastOrigin;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=AC7F07
    // Broiler-Human:        PENDING
    internal string Origin(uint at) => origins[(int)at];
}
