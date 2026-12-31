// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   24
// Annotated:        24/24
// Exempt:           20
// Human-reviewed:   0/24
// IP risk:          Low
// Security risk:    High
// Criteria:         8/8
// Resource impact:  3/10 max
// Unverified:       24
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>What emitted code may read of a handle, as <see cref="UbcHeld"/> has it.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7C0902
// Broiler-Human:        PENDING
[StructLayout(LayoutKind.Sequential, Size = UbcHeld.Bytes)]
internal unsafe struct JsHeldFacts
{
    internal char* Units;

    internal int Length;

    internal int Asked;
}

/// <summary>Units a text is the beginning of. What lies before <see cref="Used"/> never changes, so that a longer text may go on where a shorter one ends.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=86F7C8
// Broiler-Human:        PENDING
internal sealed class JsTextBuffer(int room)
{
    internal char[] Units { get; } = GC.AllocateUninitializedArray<char>(room, pinned: true);

    internal int Used { get; set; }
}

/// <summary>A text that was made by putting one behind another, and that nobody has asked for as a string yet. Only a handle ever stands for one.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=AB37CF
// Broiler-Human:        PENDING
internal sealed class JsJoinedText(JsTextBuffer buffer, int length)
{
    internal JsTextBuffer Buffer { get; } = buffer;

    internal int Length { get; } = length;

    private string? whole;

    /// <summary>The text as a string, which is made once.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=48131B
    // Broiler-Human:        PENDING
    internal string Whole => whole ??= new string(Buffer.Units, 0, Length);
}

/// <content>What emitted code knows of texts, and of values that lie in no block: their facts by handle, and the notes sites have of their properties.</content>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E05D48
// Broiler-Human:        PENDING
internal sealed unsafe partial class JsMemory
{
    private JsHeldFacts* facts;

    // The units emitted code reads, by handle. Nothing else holds them.
    private char[]?[] units = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=804EFD
    // Broiler-Human:        PENDING
    private void Facts(int count)
    {
        var next = (JsHeldFacts*)Aligned(count * UbcHeld.Bytes, clear: true);

        if (facts != null)
        {
            new ReadOnlySpan<JsHeldFacts>(facts, units.Length).CopyTo(new Span<JsHeldFacts>(next, count));
        }

        facts = next;
        Array.Resize(ref units, count);
        *(JsHeldFacts**)(shared + UbcShared.HeldAt) = facts;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7E55BB
    // Broiler-Human:        PENDING
    private void Forget(int handle)
    {
        facts[handle] = default;
        units[handle] = null;
    }

    // The units of long texts, by the text: one is met by many handles, and is not copied for each.
    private readonly ConditionalWeakTable<string, char[]> laidOut = [];

    /// <summary>Notes that somebody read a unit of the text a cell holds. The second time its units are laid out where emitted code reads them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=73FA56
    // Broiler-Falsified-If: the units laid out are not the text's
    // Broiler-Human:        PENDING
    internal void Ask(JsValueCell* cell)
    {
        if (cell == null || cell->Tag != JsType.String)
        {
            return;
        }

        ref var known = ref facts[Checked(cell->Word)];

        if (known.Units == null && known.Length != 0 && ++known.Asked > 1)
        {
            LayOut((int)(uint)cell->Word);
        }
    }

    /// <summary>Notes that two cells were compared. Texts of two lengths are told apart without their units, and are not asked for.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=ABCD96
    // Broiler-Human:        PENDING
    internal void AskBoth(JsValueCell* left, JsValueCell* right)
    {
        if (left != null && right != null && left->Tag == JsType.String && right->Tag == JsType.String && facts[Checked(left->Word)].Length == facts[Checked(right->Word)].Length)
        {
            Ask(left);
            Ask(right);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=527CB8
    // Broiler-Human:        PENDING
    private void LayOut(int handle)
    {
        var text = (string)held[handle]!;

        if (text.Length < LongText)
        {
            units[handle] = Copied(text);
            weight += 2 * text.Length;
        }
        else if (!laidOut.TryGetValue(text, out units[handle]))
        {
            units[handle] = Copied(text);
            laidOut.Add(text, units[handle]!);
            longWeight += 2L * text.Length;
        }

        facts[handle].Units = (char*)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(units[handle]!));

        static char[] Copied(string text)
        {
            var units = GC.AllocateUninitializedArray<char>(text.Length, pinned: true);
            text.CopyTo(units);
            return units;
        }
    }

    /// <summary>The shortest text another is joined to without copying it: a shorter one is as well copied.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F1A98C
    // Broiler-Human:        PENDING
    private const int LeastJoined = 256;

    // Past this the string is made, or found to be too long, as it would be elsewhere.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9F4580
    // Broiler-Human:        PENDING
    private const int MostJoined = 1 << 28;

    /// <summary>Whether a cell holds a text that another is to be joined to.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3D1E5A
    // Broiler-Human:        PENDING
    internal bool Joins(JsValueCell* cell) =>
        cell != null && cell->Tag == JsType.String && facts[Checked(cell->Word)].Length is >= LeastJoined and < MostJoined;

    /// <summary>Has a cell hold the text of another with one behind it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=DD50FA
    // Broiler-Falsified-If: a unit of a text that is there already changes, or the new one is not the two behind each other
    // Broiler-Human:        PENDING
    internal void Join(JsValueCell* into, JsValueCell* cell, string behind)
    {
        var what = held[Checked(cell->Word)]!;
        var length = facts[(int)(uint)cell->Word].Length;
        var next = length + behind.Length;
        var buffer = (what as JsJoinedText)?.Buffer;
        var bytes = 64 + (2 * behind.Length);

        // Two texts may both go on from one: the second finds something behind its own end, and takes a copy.
        if (next >= MostJoined)
        {
            var whole = (what is JsJoinedText joined ? joined.Whole : (string)what) + behind;
            into->Put(Enlist(whole, WeightOf(whole)), JsType.String);
            return;
        }

        if (buffer is null || buffer.Used != length || buffer.Units.Length < next)
        {
            var from = what is JsJoinedText before ? before.Buffer.Units.AsSpan(0, length) : ((string)what).AsSpan();
            buffer = new JsTextBuffer(Math.Max(next * 2, 2 * LeastJoined));
            from.CopyTo(buffer.Units);
            bytes = (int)Math.Min(4L * next, int.MaxValue);
        }

        behind.CopyTo(buffer.Units.AsSpan(length));
        buffer.Used = next;
        var made = Enlist(new JsJoinedText(buffer, next), bytes);
        var at = (int)(uint)made;
        units[at] = buffer.Units;
        facts[at] = new JsHeldFacts { Length = next, Units = (char*)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(buffer.Units)) };
        into->Put(made, JsType.String);
    }

    // ---- what there is once ------------------------------------------------------------------------

    // A cell for every text of one unit that is a small one, and behind them one for what `typeof` says of a value with each tag.
    private readonly JsValueCell* ones;

    // The words of the functions emitted code acts for, by domain.
    private readonly List<nint> actsOf = [];

    // A text of one unit is always the same handle, where the unit is a small one.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A0FBAB
    // Broiler-Falsified-If: the handle is another text's
    // Broiler-Human:        PENDING
    private ulong One(char unit)
    {
        var cell = ones + unit;

        if (cell->Tag != JsType.String)
        {
            cell->Put(Enlist(unit.ToString(), 64), JsType.String);
            LayOut((int)(uint)cell->Word);
        }

        return cell->Word;
    }

    /// <summary>The cell with what `typeof` says of a value with a tag, where the tag says it: not of an object that is named by its handle.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E0AE1D
    // Broiler-Falsified-If: emitted code finds a text under a tag that a value with it need not have
    // Broiler-Human:        PENDING
    internal JsValueCell* TypeName(JsType tag)
    {
        var cell = ones + UbcShared.Ones + (int)tag;

        if (cell->Tag == JsType.Empty)
        {
            cell->Put(
                Enlist(
                    tag switch
                    {
                        JsType.Undefined => "undefined",
                        JsType.Boolean => "boolean",
                        JsType.Number => "number",
                        JsType.String => "string",
                        JsType.Symbol => "symbol",
                        JsType.BigInt => "bigint",
                        JsValueCell.Enterable => "function",
                        _ => "object",
                    },
                    64),
                JsType.String);
            LayOut((int)(uint)cell->Word);
        }

        return cell;
    }

    /// <summary>Has emitted code find the running realm's functions.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8AA200
    // Broiler-Human:        PENDING
    internal void Acting(int domain)
    {
        while (actsOf.Count <= domain)
        {
            actsOf.Add((nint)Aligned(8 * (int)UbcCellAct.Count, clear: true));
        }

        *(nint*)(shared + UbcShared.ActsAt) = actsOf[domain];
    }

    /// <summary>Notes the word of a function of the running realm that emitted code acts for.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=3F5CD8
    // Broiler-Falsified-If: another function is found under the act, or one of another realm
    // Broiler-Human:        PENDING
    internal void Acts(JsNativeFunction native)
    {
        ref var word = ref (*(ulong**)(shared + UbcShared.ActsAt))[(int)native.Act];

        if (word == 0)
        {
            word = WordOf(JsValue.Object(native), out _);
        }
    }

    // Marks what lasts as long as the instance does.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6AFC89
    // Broiler-Falsified-If: a handle in one of the tables is given back
    // Broiler-Human:        PENDING
    private void Lasting()
    {
        for (var cell = 0; cell < UbcShared.Ones + UbcShared.Tags; cell++)
        {
            Mark(ones + cell);
        }

        foreach (var table in actsOf)
        {
            for (var act = 0; act < (int)UbcCellAct.Count; act++)
            {
                if (((ulong*)table)[act] is var word and not 0)
                {
                    states[Checked(word)] |= Reached;
                }
            }
        }
    }

    // ---- notes -------------------------------------------------------------------------------------

    // A PROPERTY OF WHAT LIES IN NO BLOCK IS NOTED: its value is copied into a cell that the epoch vouches for. A note lives as long as the value it is about does.
    private JsValueCell* notes;
    private int noteRoom;
    private int noteCount;
    private readonly List<(ulong Word, JsType Tag, string Name)> noted = [];
    private readonly Dictionary<(ulong Word, JsType Tag, string Name), int> notedAt = [];
    private readonly Stack<int> spareNotes = new();

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=D9B81C
    // Broiler-Human:        PENDING
    private void Notes(int count)
    {
        var next = (JsValueCell*)Aligned(count * JsValueCell.Bytes, clear: true);

        if (notes != null)
        {
            new ReadOnlySpan<JsValueCell>(notes, noteCount).CopyTo(new Span<JsValueCell>(next, count));
        }

        notes = next;
        noteRoom = count;
        *(JsValueCell**)(shared + UbcShared.NotesAt) = notes;
    }

    /// <summary>Notes the value a property has, and answers the note's offset. The owner is an object by its word, or all texts of a domain.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=DCA2C0
    // Broiler-Falsified-If: another owner's note, or another property's, is at the offset
    // Broiler-Human:        PENDING
    internal int Note(ulong word, JsType tag, string name, in JsValue value)
    {
        ref var at = ref CollectionsMarshal.GetValueRefOrAddDefault(notedAt, (word, tag, name), out var known);

        if (!known)
        {
            if (!spareNotes.TryPop(out at))
            {
                at = noteCount;

                if (at == noteRoom)
                {
                    Notes(at * 2);
                }

                noted.Add(default);
                noteCount++;
            }

            noted[at] = (word, tag, name);
        }

        Write(notes + at, in value);
        return at * JsValueCell.Bytes;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=AEF588
    // Broiler-Human:        PENDING
    internal bool HasNote(ulong word, JsType tag, string name) => notedAt.ContainsKey((word, tag, name));

    /// <summary>The word emitted code finds an object by, where it lies in no laid block.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F162F1
    // Broiler-Human:        PENDING
    internal ulong Named(in JsValue value, out JsType tag) => WordOf(in value, out tag);

    // Marks what the notes hold whose owner the guest reaches, and lets go of the others.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=3CA7C6
    // Broiler-Falsified-If: a note is read whose value was given back, or a note keeps the object it is about
    // Broiler-Human:        PENDING
    private void Noted()
    {
        var marked = 0;
        Span<bool> met = noteCount <= 256 ? stackalloc bool[noteCount] : new bool[noteCount];

        // The value of one may lead to the owner of another.
        for (var before = -1; before != marked;)
        {
            before = marked;

            for (var at = 0; at < noteCount; at++)
            {
                if (met[at] || noted[at].Name is null || !Reaches(noted[at].Word, noted[at].Tag))
                {
                    continue;
                }

                met[at] = true;
                marked++;
                Mark(notes + at);
                Drain();
            }
        }

        if (marked == noteCount - spareNotes.Count)
        {
            return;
        }

        for (var at = 0; at < noteCount; at++)
        {
            if (!met[at] && noted[at].Name is not null)
            {
                notedAt.Remove(noted[at]);
                noted[at] = default;
                notes[at] = default;
                spareNotes.Push(at);
            }
        }

        // An owner the guest does not reach may be given to it again by managed code, with the word it had.
        JsShape.Advance();
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6015B9
    // Broiler-Human:        PENDING
    private bool Reaches(ulong word, JsType tag) => tag switch
    {
        JsType.String => true,
        JsValueCell.Enterable => (KindOf(Block(word)) & Marked) != 0,
        _ => (states[Checked(word)] & Reached) != 0,
    };
}
