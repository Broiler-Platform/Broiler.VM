// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   13
// Annotated:        13/13
// Exempt:           8
// Human-reviewed:   0/13
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       13
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Collections.Generic;
using System.Threading;

namespace Broiler.VM.Ubc;

/// <summary>
/// What executed the guest instructions of a run: machine code the form emitted, one runtime routine that
/// emitted code called for the operation, or something that read the instruction to find out what to do.
/// </summary>
/// <remarks>
/// <para>
/// <b>A composition that wants to know hands one in, and no other run counts anything.</b> The members are safe
/// to call from several threads, because a program's agents run on their own.
/// </para>
/// <para>
/// <b>Emitted instructions are counted by the fuel emitted code settles</b>, which is one unit an instruction in
/// both language families' tables once what a frame costs is taken off it, so their kinds are not known here. The kinds of the other two are.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=0F7CAE
// Broiler-Human:        PENDING
public sealed class UbcInstructionCounts
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F4570F
    // Broiler-Human:        PENDING
    private readonly long[] common = new long[256];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A6525D
    // Broiler-Human:        PENDING
    private readonly long[] family = new long[256];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6A3558
    // Broiler-Human:        PENDING
    private readonly long[] routines = new long[256];

    private readonly long[] commonRoutines = new long[256];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E0E408
    // Broiler-Human:        PENDING
    private long emitted;

    // The first instruction refused, as its opcode with bit eight set for a family's, or minus one.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=DCA6BB
    // Broiler-Human:        PENDING
    private int refused = -1;

    /// <summary>Counts, and refuses the first dispatched instruction when <paramref name="refusesDispatched"/> is set.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=96D619
    // Broiler-Human:        PENDING
    public UbcInstructionCounts(bool refusesDispatched = false) => RefusesDispatched = refusesDispatched;

    /// <summary>Whether a run ends at the first instruction that would be dispatched.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=951F6B
    // Broiler-Human:        PENDING
    public bool RefusesDispatched { get; }

    /// <summary>The instructions emitted code executed.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=01E760
    // Broiler-Human:        PENDING
    public long Emitted => Volatile.Read(ref emitted);

    /// <summary>The instructions one runtime routine executed at emitted code's call.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=85F6AD
    // Broiler-Human:        PENDING
    public long Routines => Sum(routines) + Sum(commonRoutines);

    /// <summary>The instructions something read at run time to find out what to do.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6458CD
    // Broiler-Human:        PENDING
    public long Dispatched => Sum(common) + Sum(family);

    /// <summary>Whether an instruction was refused because it would have been dispatched.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=13E947
    // Broiler-Human:        PENDING
    public bool HasRefused => Volatile.Read(ref refused) >= 0;

    /// <summary>Counts <paramref name="fuel"/> as instructions emitted code executed.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4998DF
    // Broiler-Human:        PENDING
    public void CountEmitted(ulong fuel) => Interlocked.Add(ref emitted, (long)fuel);

    /// <summary>Counts an instruction that one routine executed for emitted code.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4F7B36
    // Broiler-Human:        PENDING
    public void CountRoutine(bool ofFamily, byte opcode) => Interlocked.Increment(ref (ofFamily ? routines : commonRoutines)[opcode]);

    /// <summary>
    /// Counts an instruction about to be dispatched, or answers false where the run must end because it would be.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A72DDC
    // Broiler-Human:        PENDING
    public bool CountDispatched(bool ofFamily, byte opcode)
    {
        if (RefusesDispatched)
        {
            Interlocked.CompareExchange(ref refused, (ofFamily ? 256 : 0) | opcode, -1);
            return false;
        }

        Interlocked.Increment(ref (ofFamily ? family : common)[opcode]);
        return true;
    }

    /// <summary>Takes back one count of an instruction that whoever it was handed to will count itself.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B5B171
    // Broiler-Human:        PENDING
    public void TakeBackDispatched(bool ofFamily, byte opcode) => Interlocked.Decrement(ref (ofFamily ? family : common)[opcode]);

    /// <summary>The name of the instruction refused, in the words of <paramref name="table"/>, or an empty string.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=500845
    // Broiler-Human:        PENDING
    public string RefusedName(UbcInstructionTable table) =>
        HasRefused ? Name(table, refused >= 256, (byte)refused) : string.Empty;

    /// <summary>The routines and the dispatched instructions by name, the most frequent first.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=8217BD
    // Broiler-Human:        PENDING
    public IReadOnlyList<(string Name, bool Dispatched, long Count)> ByName(UbcInstructionTable table)
    {
        System.ArgumentNullException.ThrowIfNull(table);
        var rows = new List<(string Name, bool Dispatched, long Count)>();

        for (var opcode = 0; opcode < 256; opcode++)
        {
            Add(Name(table, false, (byte)opcode), true, common[opcode]);
            Add(Name(table, true, (byte)opcode), true, family[opcode]);
            Add(Name(table, true, (byte)opcode), false, routines[opcode]);
            Add(Name(table, false, (byte)opcode), false, commonRoutines[opcode]);
        }

        rows.Sort(static (left, right) => left.Count != right.Count
            ? right.Count.CompareTo(left.Count)
            : string.CompareOrdinal(left.Name, right.Name));
        return rows;

        void Add(string name, bool dispatched, long count)
        {
            if (count != 0)
            {
                rows.Add((name, dispatched, count));
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AFBD9E
    // Broiler-Human:        PENDING
    private static string Name(UbcInstructionTable table, bool ofFamily, byte opcode)
    {
        if (!ofFamily)
        {
            return ((UbcOpcode)opcode).ToString().ToLowerInvariant();
        }

        foreach (var row in table.Rows)
        {
            if (row.Opcode == opcode)
            {
                return row.Mnemonic;
            }
        }

        return "0x" + opcode.ToString("x2", System.Globalization.CultureInfo.InvariantCulture);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=086373
    // Broiler-Human:        PENDING
    private static long Sum(long[] counts)
    {
        var sum = 0L;

        for (var index = 0; index < counts.Length; index++)
        {
            sum += Volatile.Read(ref counts[index]);
        }

        return sum;
    }
}
