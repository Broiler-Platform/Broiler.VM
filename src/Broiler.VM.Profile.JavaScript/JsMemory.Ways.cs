// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   10
// Annotated:        10/10
// Exempt:           1
// Human-reviewed:   0/10
// IP risk:          Low
// Security risk:    High
// Criteria:         9/9
// Resource impact:  1/10 max
// Unverified:       10
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>What instructions were told of more layouts than their site has room for.</summary>
/// <remarks>
/// <para>
/// <b>A site knows two layouts, or two values that lie in no laid block.</b> An instruction that meets more of them - a method called on the objects of several classes, a field some objects have and
/// others are given, a function's <c>apply</c> - would leave emitted code for most, and have the name looked up afresh each time. What it was told before is here (<see cref="UbcWays"/>), where emitted code
/// asks before it leaves.
/// </para>
/// <para>
/// <b>An entry is a way of a site, by the same rules</b>: it is made from the same words, says the same of the same layout, and what is good for as long as the epoch stands is asked that here too.
/// The address of the site stands for the instruction and through it for the name. Both it and a layout's number are used again only after a collection has taken them back, and that has the table forget them.
/// </para>
/// <para>
/// <b>What only the table says is that a property is an accessor</b>, because emitted code calls none: its entry has a bit beside the layout, so that emitted code takes it for nothing it knows. The way
/// is to the cell with the two functions, and not to them, so that a property given others is no other property.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E05D48
// Broiler-Falsified-If: an entry answers for another instruction, layout or epoch than the one it was told for
// Broiler-Human:        PENDING
internal sealed unsafe partial class JsMemory
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C62089
    // Broiler-Human:        PENDING
    private const int Accessor = int.MinValue;

    // Nothing until an instruction has met a third layout often.
    private byte[] ways = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=54AF61
    // Broiler-Falsified-If: the address is outside the table
    // Broiler-Human:        PENDING
    private byte* WayAt(byte* site, uint number) => *(byte**)(shared + UbcShared.WaysAt) + UbcWays.At((ulong)site, number);

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C48180
    // Broiler-Falsified-If: something of what was in the place is left there
    // Broiler-Human:        PENDING
    private void Tell(byte* site, uint number, int form, int how, ulong word)
    {
        if (ways.Length == 0)
        {
            ways = GC.AllocateArray<byte>(UbcWays.Count * UbcWays.Bytes, pinned: true);
            *(nint*)(shared + UbcShared.WaysAt) = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(ways));
        }

        var way = WayAt(site, number);
        *(int*)(way + UbcSite.Form) = form;
        *(int*)(way + UbcSite.How) = how;
        *(ulong*)(way + UbcSite.Word) = word;
        *(long*)(way + UbcSite.Epoch) = JsEpoch.Now;
        *(byte**)(way + UbcWays.Site) = site;
    }

    /// <summary>Notes what a site is told of a layout, in the place of whatever was there.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=15BAE1
    // Broiler-Falsified-If: a site finds what another was told
    // Broiler-Human:        PENDING
    internal void Tell(byte* site, int layout, int how, ulong word) => Tell(site, (uint)layout, layout, how, word);

    /// <summary>The same of a value that lies in no laid block, by its word.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=BA2EF2
    // Broiler-Falsified-If: a site finds what it was told of another value
    // Broiler-Human:        PENDING
    internal void TellOne(byte* site, int kind, int note, ulong word) => Tell(site, UbcWays.NumberOf(word), kind, note, word);

    /// <summary>Notes that a property is an accessor, which <paramref name="holder"/> has in the slot <paramref name="at"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=1ED7D2
    // Broiler-Falsified-If: the slot is not the one the accessor is in, or the holder has no block
    // Broiler-Human:        PENDING
    internal void Tell(byte* site, JsObject subject, JsObject holder, int at)
    {
        var layout = LayoutOf(subject);
        var own = ReferenceEquals(subject, holder);
        Tell(site, (uint)layout, layout | Accessor, own ? at * JsValueCell.Bytes : UbcSite.Away, own ? 0 : (ulong)FieldAt(holder, at));
    }

    /// <summary>The getter and setter a site finds for a laid block, or null where the site was told of none that still holds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=3AFEBD
    // Broiler-Falsified-If: it answers with the accessor of another property, or one the property does not have any more
    // Broiler-Human:        PENDING
    internal JsAccessorPair? Accessors(byte* site, ulong reference)
    {
        var block = Block(reference);
        var layout = *(int*)(block + UbcBlock.Form);

        if (ways.Length == 0 || WayAt(site, (uint)layout) is var way && (*(byte**)(way + UbcWays.Site) != site || *(int*)(way + UbcSite.Form) != (layout | Accessor)))
        {
            return null;
        }

        var how = *(int*)(way + UbcSite.How);
        var cell = how >= 0 ? (JsValueCell*)(*(byte**)(block + UbcBlock.Fields) + how) : *(long*)(way + UbcSite.Epoch) == JsEpoch.Now ? *(JsValueCell**)(way + UbcSite.Word) : null;
        return cell != null && cell->Tag == JsValueCell.Pair ? Unsafe.As<JsAccessorPair>(Held(cell->Word)) : null;
    }

    // Has every instruction ask again, because the address of a site may be given to another.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=79FF7B
    // Broiler-Falsified-If: an entry is left
    // Broiler-Human:        PENDING
    private void ForgetWays() => Array.Clear(ways);

    // Has every instruction ask again about the layouts whose numbers may be given to others, as the sites themselves do (JsProgramRows.Forget).
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=049D1A
    // Broiler-Falsified-If: an entry is left for a layout whose number is given to another shape
    // Broiler-Human:        PENDING
    private void ForgetWays(byte[] states)
    {
        for (var way = *(byte**)(shared + UbcShared.WaysAt); way != null && way < *(byte**)(shared + UbcShared.WaysAt) + ways.Length; way += UbcWays.Bytes)
        {
            if (JsProgramRows.Lapses(way, states))
            {
                new Span<byte>(way, UbcWays.Bytes).Clear();
            }
        }
    }
}
