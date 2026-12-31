// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   9
// Annotated:        9/9
// Exempt:           6
// Human-reviewed:   0/9
// IP risk:          Low
// Security risk:    High
// Criteria:         5/5
// Resource impact:  1/10 max
// Unverified:       9
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>What instructions were told of more layouts than their site has room for.</summary>
/// <remarks>
/// <para>
/// <b>A site knows two layouts, and emitted code asks it for no more.</b> An instruction that meets more of them - a method called on the objects of several classes, a field some objects have
/// and others are given - comes to its routine for most, and that would look the name up afresh each time. Here it finds what it was told before.
/// </para>
/// <para>
/// <b>An entry is a way of a site, by the same rules</b>: it is made from the same words, says the same of the same layout, and what is good for as long as the epoch stands is asked that here too.
/// The address of the site stands for the instruction and through it for the name. Both it and a layout's number are used again only after a collection has taken them back, and that has the table forget them.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E05D48
// Broiler-Human:        PENDING
internal sealed unsafe partial class JsMemory
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=19F91B
    // Broiler-Human:        PENDING
    private const int WayBits = 11;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E34836
    // Broiler-Human:        PENDING
    private struct Way
    {
        internal byte* Site;

        internal int Layout;

        internal int How;

        internal ulong Word;

        internal long Epoch;
    }

    // Nothing until an instruction has met a third layout often.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=7C2E01
    // Broiler-Human:        PENDING
    private Way[] ways = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A2D999
    // Broiler-Human:        PENDING
    private static int Place(byte* site, int layout) => (int)((((uint)((ulong)site >> 6) * 0x9E3779B1u) ^ ((uint)layout * 0x85EBCA6Bu)) >> (32 - WayBits));

    /// <summary>Notes what a site is told of a layout, in the place of whatever was there.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=60515A
    // Broiler-Falsified-If: an entry says of a layout what is not so of it
    // Broiler-Human:        PENDING
    internal void Tell(byte* site, int layout, int how, ulong word)
    {
        if (ways.Length == 0)
        {
            ways = new Way[1 << WayBits];
        }

        ways[Place(site, layout)] = new Way { Site = site, Layout = layout, How = how, Word = word, Epoch = JsEpoch.Now };
    }

    /// <summary>The cell a read by a site finds for a laid block, or null where the site was told nothing of its layout that still holds. What a length is told as is not answered here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C8EC77
    // Broiler-Falsified-If: it answers a cell emitted code would not read for the same way of the site
    // Broiler-Human:        PENDING
    internal JsValueCell* Found(byte* site, ulong reference)
    {
        var block = Block(reference);
        var layout = *(int*)(block + UbcBlock.Form);

        if (ways.Length == 0 || ways[Place(site, layout)] is var way && (way.Site != site || way.Layout != layout))
        {
            return null;
        }

        if (way.How < 0 && (way.How != UbcSite.Away || way.Epoch != JsEpoch.Now))
        {
            return null;
        }

        JsEngine.JsCellRun.Again(site, layout, way.How, way.Word);
        return way.How < 0 ? (JsValueCell*)way.Word : (JsValueCell*)(*(byte**)(block + UbcBlock.Fields) + way.How);
    }

    /// <summary>
    /// The cell a write by a site goes to in a laid block, which has the layout the write gives it from here on, so the caller writes it before anything else is done; or null, with nothing changed,
    /// where the site was told nothing that still holds, or the block has no room.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2A51B4
    // Broiler-Falsified-If: it answers a cell emitted code would not write to for the same way of the site, or a block gets a layout with a field it has no room for
    // Broiler-Human:        PENDING
    internal JsValueCell* Placed(byte* site, ulong reference)
    {
        var block = Block(reference);
        var layout = *(int*)(block + UbcBlock.Form);

        if (ways.Length == 0 || ways[Place(site, layout)] is var way && (way.Site != site || way.Layout != layout))
        {
            return null;
        }

        if (way.How < 0)
        {
            // The one way of a write that is below zero and is of a laid block's own: a field that is added.
            if (way.How is UbcSite.Away or UbcSite.Long || way.Epoch != JsEpoch.Now || (way.How & int.MaxValue) / JsValueCell.Bytes >= *(int*)(block + UbcBlock.FieldRoom))
            {
                return null;
            }

            *(int*)(block + UbcBlock.Form) = (int)way.Word;
        }

        JsEngine.JsCellRun.Again(site, layout, way.How, way.Word);
        return (JsValueCell*)(*(byte**)(block + UbcBlock.Fields) + (way.How & int.MaxValue));
    }

    // Has every instruction ask again, because the address of a site may be given to another.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=79FF7B
    // Broiler-Falsified-If: an entry outlives the program its site is in
    // Broiler-Human:        PENDING
    private void ForgetWays() => Array.Clear(ways);

    // Has every instruction ask again about the layouts whose numbers may be given to others, as the sites themselves do (JsProgramRows.Forget).
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C59D4D
    // Broiler-Falsified-If: an entry outlives the shape its layout, or the layout a write leads to, is the number of
    // Broiler-Human:        PENDING
    private void ForgetWays(byte[] states)
    {
        foreach (ref var way in ways.AsSpan())
        {
            var next = way.How >= 0 || way.How is UbcSite.Away or UbcSite.Long ? way.Layout : (int)way.Word;

            if ((states[way.Layout] & states[next] & Reached) == 0)
            {
                way = default;
            }
        }
    }
}
