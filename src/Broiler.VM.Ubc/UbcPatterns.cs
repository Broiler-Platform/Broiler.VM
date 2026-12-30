// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   19
// Annotated:        19/19
// Exempt:           47
// Human-reviewed:   0/19
// IP risk:          Low
// Security risk:    High
// Criteria:         2/2
// Resource impact:  0/10 max
// Unverified:       19
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;

namespace Broiler.VM.Ubc;

/// <summary>What one step of a <see cref="UbcPattern"/> does. The three operands of each are named by its member.</summary>
/// <remarks>
/// A position is an index of the text, in units of sixteen bits. A register holds a position, a count or minus one, and every write of one is undone when
/// the machine goes back to a way it left open before the write. "Fails" means: goes back to the newest way left open, and has no match from where it
/// started if there is none.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8673F3
// Broiler-Human:        PENDING
public enum UbcPatternOp : byte
{
    /// <summary>The next character is <c>A</c>.</summary>
    One,

    /// <summary>The next character is in set <c>A</c>.</summary>
    Set,

    /// <summary>The next character ends no line: it is not U+000A, U+000D, U+2028 or U+2029.</summary>
    NoLineEnd,

    /// <summary>There is a next character.</summary>
    Any,

    /// <summary>Goes on at <c>A</c>, and leaves open to go on at <c>B</c> from here.</summary>
    Choice,

    /// <summary>Goes on at <c>A</c>.</summary>
    Jump,

    /// <summary>Register <c>A</c> takes the position.</summary>
    Save,

    /// <summary>Registers <c>A</c> to <c>B</c> become minus one.</summary>
    Clear,

    /// <summary>Register <c>A</c> becomes zero.</summary>
    Zero,

    /// <summary>Register <c>A</c> grows by one, and stays at <see cref="int.MaxValue"/> once there.</summary>
    Count,

    /// <summary>Goes on at <c>C</c> once register <c>A</c> is at least <c>B</c>.</summary>
    ExitAt,

    /// <summary>Goes on at <c>C</c> while register <c>A</c> is below <c>B</c>.</summary>
    EnterBelow,

    /// <summary>Fails at the position in register <c>A</c>, if <c>B</c> is negative or register <c>B</c> is at least <c>C</c>.</summary>
    NotEmpty,

    /// <summary>The text is matched from where the machine started to the position.</summary>
    Matched,

    /// <summary>The position is the first, or, with <c>A</c> one, stands after a character that ends a line.</summary>
    LineStart,

    /// <summary>The position is the last, or, with <c>A</c> one, stands before a character that ends a line.</summary>
    LineEnd,

    /// <summary>Of the characters before and after the position, one is in set <c>A</c> and the other is not, or is not there.</summary>
    Edge,

    /// <summary>The characters before and after the position are both in set <c>A</c>, or neither is.</summary>
    NoEdge,

    /// <summary>
    /// The text between registers <c>2g</c> and <c>2g + 1</c> comes next, <c>g</c> the first of the <c>B</c> groups from entry <c>A</c> of the pattern's list
    /// of which both are set; nothing has to come if none is. Its length is charged beside the step's cost.
    /// </summary>
    Again,

    /// <summary>As <see cref="Again"/>, characters being the same when <see cref="UbcPattern.Fold"/> says so.</summary>
    AgainFolded,

    /// <summary>
    /// Begins to look around: leaves a way open that register <c>A</c> names, which goes on at <c>C</c> when <c>B</c> is one, and fails otherwise.
    /// </summary>
    Look,

    /// <summary>
    /// Ends the look that register <c>A</c> names, with every way left open since: fails when <c>B</c> is one, and otherwise goes on from the position it began at.
    /// </summary>
    Looked,

    /// <summary>
    /// The next step, a test of one character, holds <c>A</c> times and then as often as it does, <c>B</c> times in all at the most. Leaves open to go on with one
    /// character fewer, one at a time, down to the <c>A</c>. Goes on after the test.
    /// </summary>
    Most,

    /// <summary>The next step, a test of one character, holds <c>A</c> times. Leaves open to have it hold once more, <c>B</c> times in all at the most.</summary>
    Least,

    /// <summary>The next <c>A</c> steps, each a test of one character, hold one after the other. Its cost is the first one's.</summary>
    Row,

    /// <summary>
    /// One of the strings of table <c>A</c> comes next, in the table's order; then what the next step tests, a test of one character; then, with <c>B</c> one,
    /// nothing. Leaves the ways after the one taken open. Goes on after the test.
    /// </summary>
    Strings,
}

/// <summary>One step of a pattern.</summary>
/// <param name="Op">What it does.</param>
/// <param name="A">The first operand.</param>
/// <param name="B">The second.</param>
/// <param name="C">The third.</param>
/// <param name="Cost">The units of work charged before it is done.</param>
/// <param name="Backward">Whether it reads the character that ends at the position, and moves to where that begins.</param>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3001F0
// Broiler-Human:        PENDING
public readonly record struct UbcPatternStep(UbcPatternOp Op, int A, int B, int C, int Cost, bool Backward);

/// <summary>The strings one <see cref="UbcPatternOp.Strings"/> tries, by the character each begins with, or ends with when it is read backward.</summary>
/// <param name="Keys">Those characters, ascending.</param>
/// <param name="Groups">For each, the strings of it, in the order they are tried.</param>
/// <param name="Backward">Whether the strings are read backward.</param>
/// <param name="Folded">Whether a character of the text is folded before it is compared.</param>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3798A7
// Broiler-Human:        PENDING
public sealed record UbcPatternStrings(int[] Keys, int[][][] Groups, bool Backward, bool Folded);

/// <summary>
/// A pattern to look for in a text, as steps of a machine that goes back: what a family hands an emitter that writes machine code for one. It names no language, and
/// is checked when it is made, so an emitter may take every operand to be in range.
/// </summary>
/// <remarks>
/// Charging is part of what a pattern means: the cost of a step is charged before the step is done, and the test a <see cref="UbcPatternOp.Most"/>,
/// <see cref="UbcPatternOp.Least"/> or <see cref="UbcPatternOp.Row"/> owns is charged each time it is made, so every way of running one spends the same.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7E1872
// Broiler-Human:        PENDING
public sealed class UbcPattern
{
    /// <summary>A pattern of these parts, which the caller hands over and does not keep.</summary>
    /// <param name="steps">The steps, the first of them where the machine begins.</param>
    /// <param name="sets">The sets of characters, each as pairs of inclusive bounds, ascending and apart.</param>
    /// <param name="groups">The list <see cref="UbcPatternOp.Again"/> reads.</param>
    /// <param name="strings">The tables of strings.</param>
    /// <param name="registers">How many registers the machine has.</param>
    /// <param name="slots">How many of them an answer holds, the first two of which are where the match begins and ends.</param>
    /// <param name="first">The step whose test every start has to pass before any other thing is asked of it, or minus one.</param>
    /// <param name="pairs">Whether two surrogates that belong together are one character.</param>
    /// <param name="fold">What a character is compared as where a step folds, or null where none does.</param>
    /// <exception cref="ArgumentException">An operand is out of range.</exception>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0D1FD8
    // Broiler-Human:        PENDING
    public UbcPattern(UbcPatternStep[] steps, int[][] sets, int[] groups, UbcPatternStrings[] strings, int registers, int slots, int first, bool pairs, Func<int, int>? fold)
    {
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(sets);
        ArgumentNullException.ThrowIfNull(groups);
        ArgumentNullException.ThrowIfNull(strings);
        (this.steps, this.sets, this.groups, this.strings) = (steps, sets, groups, strings);
        (Registers, Slots, First, Pairs, Fold) = (registers, slots, first, pairs, fold);

        if (Wrong() is { } what)
        {
            throw new ArgumentException(what);
        }
    }

    private readonly UbcPatternStep[] steps;

    private readonly int[][] sets;

    private readonly int[] groups;

    private readonly UbcPatternStrings[] strings;

    /// <summary>The steps.</summary>
    public ReadOnlySpan<UbcPatternStep> Steps => steps;

    /// <summary>How many registers the machine has.</summary>
    public int Registers { get; }

    /// <summary>How many of them an answer holds.</summary>
    public int Slots { get; }

    /// <summary>The step whose test every start has to pass, or minus one.</summary>
    public int First { get; }

    /// <summary>Whether two surrogates that belong together are one character.</summary>
    public bool Pairs { get; }

    /// <summary>What a character is compared as where a step folds.</summary>
    public Func<int, int>? Fold { get; }

    /// <summary>The bounds of set <paramref name="index"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9F7209
    // Broiler-Human:        PENDING
    public ReadOnlySpan<int> Set(int index) => sets[index];

    /// <summary>Entries of the list <see cref="UbcPatternOp.Again"/> reads.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A320CD
    // Broiler-Human:        PENDING
    public ReadOnlySpan<int> Groups(int from, int count) => groups.AsSpan(from, count);

    /// <summary>Table <paramref name="index"/> of strings.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2FDC75
    // Broiler-Human:        PENDING
    public UbcPatternStrings Strings(int index) => strings[index];

    /// <summary>Whether <paramref name="op"/> tests one character.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C9748C
    // Broiler-Human:        PENDING
    public static bool Tests(UbcPatternOp op) => op <= UbcPatternOp.Any;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F911BC
    // Broiler-Falsified-If: a step whose operand lies outside the pattern is let through
    // Broiler-Human:        PENDING
    private string? Wrong()
    {
        if (Registers < 2 || Slots < 2 || (Slots & 1) != 0 || Slots > Registers)
        {
            return "a pattern has too few registers for its answer";
        }

        foreach (var set in sets)
        {
            if ((set.Length & 1) != 0)
            {
                return "a set has a bound without its other";
            }

            for (var at = 0; at < set.Length; at += 2)
            {
                if (set[at] < 0 || set[at + 1] < set[at] || set[at + 1] > 0x10FFFF || (at > 0 && set[at] <= set[at - 1]))
                {
                    return "a set's bounds do not ascend";
                }
            }
        }

        foreach (var group in groups)
        {
            if (group < 0 || group >= Slots / 2)
            {
                return "a group is outside the answer";
            }
        }

        // What a step owns is reached through it alone.
        var owned = new bool[steps.Length];

        for (var at = 0; at < steps.Length; at++)
        {
            var step = steps[at];
            var owns = step.Op switch { UbcPatternOp.Most or UbcPatternOp.Least or UbcPatternOp.Strings => 1, UbcPatternOp.Row => step.A, _ => 0 };

            if (owns < 0 || owns > steps.Length - 1 - at || (step.Op == UbcPatternOp.Row && owns == 0) || (owns > 0 && owned[at]))
            {
                return $"step {at} owns steps that are not there";
            }

            for (var next = at + 1; next <= at + owns; next++)
            {
                if (!Tests(steps[next].Op))
                {
                    return $"step {at} owns a step that is no test";
                }

                owned[next] = true;
            }
        }

        bool To(int target) => (uint)target < (uint)steps.Length && !owned[target];
        bool Register(int register) => (uint)register < (uint)Registers;

        for (var at = 0; at < steps.Length; at++)
        {
            var (op, a, b, c, cost, _) = steps[at];

            var fits = cost is >= 0 and <= 1 << 20 && op switch
            {
                UbcPatternOp.One => a is >= 0 and <= 0x10FFFF,
                UbcPatternOp.Set or UbcPatternOp.Edge or UbcPatternOp.NoEdge => (uint)a < (uint)sets.Length,
                UbcPatternOp.NoLineEnd or UbcPatternOp.Any or UbcPatternOp.LineStart or UbcPatternOp.LineEnd or UbcPatternOp.Matched => true,
                UbcPatternOp.Choice => To(a) && To(b),
                UbcPatternOp.Jump => To(a),
                UbcPatternOp.Save or UbcPatternOp.Zero or UbcPatternOp.Count or UbcPatternOp.Looked => Register(a),
                UbcPatternOp.Clear => a <= b && Register(a) && Register(b),
                UbcPatternOp.ExitAt or UbcPatternOp.EnterBelow => Register(a) && To(c),
                UbcPatternOp.NotEmpty => Register(a) && (b < 0 || Register(b)),
                UbcPatternOp.Again => a >= 0 && b >= 0 && a <= groups.Length - b,
                UbcPatternOp.AgainFolded => a >= 0 && b >= 0 && a <= groups.Length - b && Fold is not null,
                UbcPatternOp.Look => Register(a) && (b == 0 || To(c)),
                UbcPatternOp.Most or UbcPatternOp.Least => a >= 0 && b >= a,
                UbcPatternOp.Row => true,
                UbcPatternOp.Strings => (uint)a < (uint)strings.Length && Known(strings[a]),
                _ => false,
            };

            if (!fits)
            {
                return $"step {at}, {op}, has an operand out of range";
            }

            // Where a step goes on by itself, there is a step.
            var last = at + (op is UbcPatternOp.Most or UbcPatternOp.Least or UbcPatternOp.Strings ? 1 : op == UbcPatternOp.Row ? a : 0);

            if (op is not (UbcPatternOp.Choice or UbcPatternOp.Jump or UbcPatternOp.Matched) && !owned[at] && !To(last + 1))
            {
                return $"step {at} goes on where nothing is";
            }
        }

        return steps.Length == 0 || owned[0] ? "a pattern begins nowhere" : First == -1 || Leads() ? null : "the first test is not what a start does first";
    }

    // Whether every way from the beginning comes to the first test past nothing but writes of registers.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=38AFBA
    // Broiler-Human:        PENDING
    private bool Leads()
    {
        for (var at = 0; at < steps.Length; at++)
        {
            switch (steps[at].Op)
            {
                case UbcPatternOp.Save or UbcPatternOp.Clear or UbcPatternOp.Zero:
                    continue;
                case UbcPatternOp.Row:
                case UbcPatternOp.Most or UbcPatternOp.Least when steps[at].A > 0:
                    return First == at + 1 && !steps[First].Backward;
                default:
                    return First == at && Tests(steps[at].Op) && !steps[at].Backward;
            }
        }

        return false;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=22AA25
    // Broiler-Human:        PENDING
    private bool Known(UbcPatternStrings table)
    {
        if (table.Keys.Length != table.Groups.Length || (table.Folded && Fold is null))
        {
            return false;
        }

        for (var key = 0; key < table.Keys.Length; key++)
        {
            if ((key > 0 && table.Keys[key] <= table.Keys[key - 1]) || Array.Exists(table.Groups[key], static text => text.Length == 0))
            {
                return false;
            }
        }

        return true;
    }
}

/// <summary>How a look for a pattern ended.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=619442
// Broiler-Human:        PENDING
public enum UbcPatternEnd
{
    /// <summary>The text has no match.</summary>
    None,

    /// <summary>There is a match, and the answer holds it.</summary>
    Match,

    /// <summary>More ways were left open than may be.</summary>
    Ways,

    /// <summary>More writes were to be undone than may be.</summary>
    Writes,
}

/// <summary>What the machine keeps while it looks for a pattern, and who is charged for the work: one for each instance, whose looks do not overlap.</summary>
/// <param name="charge">Charges units of work before they are done, or throws.</param>
/// <param name="ways">How many ways may be left open at once.</param>
/// <param name="writes">How many writes may stand to be undone at once.</param>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=5A54DE
// Broiler-Human:        PENDING
public sealed class UbcPatternRoom(Action<ulong> charge, int ways, int writes)
{
    /// <summary>The units charged at a time.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=19DBAA
    // Broiler-Human:        PENDING
    public const ulong Block = 512;

    /// <summary>Charges units of work before they are done, or throws.</summary>
    public Action<ulong> Charge { get; } = charge;

    /// <summary>How many ways may be left open at once.</summary>
    public int Ways { get; } = ways;

    /// <summary>How many writes may stand to be undone at once.</summary>
    public int Writes { get; } = writes;

    /// <summary>The registers, pinned.</summary>
    public int[] RegisterCells { get; set; } = [];

    /// <summary>The ways left open, pinned.</summary>
    public int[] WayCells { get; set; } = [];

    /// <summary>The writes that can be undone, pinned.</summary>
    public int[] WriteCells { get; set; } = [];
}

/// <summary>One pattern, written as code that this process can run.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F3451C
// Broiler-Human:        PENDING
public abstract class UbcPatternCode : IDisposable
{
    /// <summary>How many bytes the code takes.</summary>
    public abstract long Bytes { get; }

    /// <summary>
    /// Looks for the pattern in <paramref name="text"/> from <paramref name="start"/> on, or there alone when <paramref name="here"/> is set, and writes where it is into
    /// <paramref name="slots"/>, minus one for what took no part.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="start">Where to begin, from zero to the length.</param>
    /// <param name="here">Whether to try the start alone.</param>
    /// <param name="slots">As many as the pattern's <see cref="UbcPattern.Slots"/>.</param>
    /// <param name="paid">
    /// Units already charged. A look that comes to more is charged from its beginning, in whole blocks of <see cref="UbcPatternRoom.Block"/>, beside them.
    /// </param>
    /// <param name="room">What the machine keeps while it looks.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B75D20
    // Broiler-Falsified-If: it answers a match where there is none, or passes a ceiling
    // Broiler-Human:        PENDING
    public abstract UbcPatternEnd Look(ReadOnlySpan<char> text, int start, bool here, Span<int> slots, ulong paid, UbcPatternRoom room);

    /// <summary>Lets go of the code, which nothing may be running.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D429FB
    // Broiler-Human:        PENDING
    public void Dispose()
    {
        Release();
        GC.SuppressFinalize(this);
    }

    /// <summary>Lets go of the code.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E5C93B
    // Broiler-Human:        PENDING
    protected abstract void Release();
}
