// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   15
// Annotated:        15/15
// Exempt:           0
// Human-reviewed:   0/15
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  0/10 max
// Unverified:       15
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Threading;
using Broiler.Regex.Engine;
using Broiler.Unicode.Algorithms;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>
/// A regular expression as the steps an emitter writes code for: the program <c>Broiler.Regex</c> compiled it to, step for step and cost for cost, with what it compares ignoring case turned into the plain sets of
/// characters that pass.
/// </summary>
/// <remarks>
/// The library owns what a pattern means and what each step of it costs (JSD-0081). Nothing is decided here: a step whose meaning this does not know is a program of another form, which is refused.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FBF5EF
// Broiler-Human:        PENDING
internal static class JsPattern
{
    /// <summary>The form of the library's programs this reads.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E74810
    // Broiler-Human:        PENDING
    private const int Form = 1;

    /// <summary>The most characters a set may have to be turned round one by one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3E48B0
    // Broiler-Human:        PENDING
    private const int Few = 256;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=417FBE
    // Broiler-Human:        PENDING
    private static readonly UnicodeCaseFolding Folding = new(JsUnicode.Provider);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E8466F
    // Broiler-Human:        PENDING
    private static readonly Lazy<(int Character, int[] Same)[]> CasedPairs = new(static () => Cased(true), LazyThreadSafetyMode.PublicationOnly);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=145BA7
    // Broiler-Human:        PENDING
    private static readonly Lazy<(int Character, int[] Same)[]> CasedUnits = new(static () => Cased(false), LazyThreadSafetyMode.PublicationOnly);

    /// <summary>The steps of <paramref name="program"/>.</summary>
    /// <param name="program">The library's program.</param>
    /// <param name="poll">Called now and then, for a program that is long: it ends the operation when its time is over.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=FFACC6
    // Broiler-Falsified-If: a step of the library's program becomes one that matches or costs otherwise
    // Broiler-Human:        PENDING
    internal static UbcPattern Read(RegexProgram program, Action? poll = null)
    {
        if (RegexProgram.FormVersion != Form)
        {
            throw new JsAbort(JsAbortKind.InternalDefect, "a regular expression was compiled to a form this build does not know");
        }

        var steps = new UbcPatternStep[program.Code.Length];
        var sets = new List<int[]>();
        var plain = new Dictionary<int, int>();
        var turned = new Dictionary<(int Set, int How), int>();
        var groups = new List<int>();
        var strings = new Dictionary<int, UbcPatternStrings>();
        var pairs = program.Unicode;
        var folds = false;

        int Plain(int set)
        {
            if (!plain.TryGetValue(set, out var known))
            {
                plain[set] = known = sets.Count;
                sets.Add(program.ClassRanges(set).ToArray());
            }

            return known;
        }

        int Turned(int set, int how, Func<int[]> make)
        {
            if (!turned.TryGetValue((set, how), out var known))
            {
                poll?.Invoke();
                turned[(set, how)] = known = sets.Count;
                sets.Add(make());
            }

            return known;
        }

        for (var at = 0; at < steps.Length; at++)
        {
            var ins = program.Code[at];
            var (op, a, b, c) = (UbcPatternOp.Any, ins.A, ins.B, ins.C);

            switch (ins.Op)
            {
                case RegexOp.Literal:
                    op = UbcPatternOp.One;
                    break;
                case RegexOp.Class:
                    (op, a) = (UbcPatternOp.Set, Plain(ins.A));
                    break;
                case RegexOp.AnyButLineTerminator:
                    op = UbcPatternOp.NoLineEnd;
                    break;
                case RegexOp.Any:
                    break;
                case RegexOp.LiteralIgnoringCase:
                    var same = Same(ins.A, pairs);
                    (op, a) = same.Length == 1 ? (UbcPatternOp.One, ins.A) : (UbcPatternOp.Set, Turned(ins.A, -1, () => Of(same)));
                    break;
                case RegexOp.ClassIgnoringCase:
                    (op, a) = (UbcPatternOp.Set, Turned(ins.A, ins.B != 0 ? 1 : 0, () => Ignoring(program.ClassRanges(ins.A), pairs, ins.B != 0)));
                    break;
                case RegexOp.CanonicalClass:
                    (op, a) = (UbcPatternOp.Set, Turned(ins.A, 2, () => OfCanonical(program.ClassRanges(ins.A), pairs)));
                    break;
                case RegexOp.Choice:
                    op = UbcPatternOp.Choice;
                    break;
                case RegexOp.Goto:
                    op = UbcPatternOp.Jump;
                    break;
                case RegexOp.SavePosition:
                    op = UbcPatternOp.Save;
                    break;
                case RegexOp.ClearCaptures:
                    op = UbcPatternOp.Clear;
                    break;
                case RegexOp.SetCounter:
                    op = UbcPatternOp.Zero;
                    break;
                case RegexOp.IncrementCounter:
                    op = UbcPatternOp.Count;
                    break;
                case RegexOp.ExitAtMaximum:
                    op = UbcPatternOp.ExitAt;
                    break;
                case RegexOp.EnterBelowMinimum:
                    op = UbcPatternOp.EnterBelow;
                    break;
                case RegexOp.RejectEmptyIteration:
                    op = UbcPatternOp.NotEmpty;
                    break;
                case RegexOp.Succeed:
                    op = UbcPatternOp.Matched;
                    break;
                case RegexOp.LineStart:
                    op = UbcPatternOp.LineStart;
                    break;
                case RegexOp.LineEnd:
                    op = UbcPatternOp.LineEnd;
                    break;
                case RegexOp.WordEdge:
                    (op, a) = (UbcPatternOp.Edge, Plain(ins.A));
                    break;
                case RegexOp.NotWordEdge:
                    (op, a) = (UbcPatternOp.NoEdge, Plain(ins.A));
                    break;
                case RegexOp.Backreference or RegexOp.BackreferenceIgnoringCase:
                    op = ins.Op == RegexOp.Backreference ? UbcPatternOp.Again : UbcPatternOp.AgainFolded;
                    folds |= op == UbcPatternOp.AgainFolded;
                    a = groups.Count;
                    groups.AddRange(program.ReferencedGroups(ins.A, ins.B));
                    break;
                case RegexOp.OpenLookaround:
                    op = UbcPatternOp.Look;
                    break;
                case RegexOp.CloseLookaround:
                    op = UbcPatternOp.Looked;
                    break;
                case RegexOp.GreedyRun:
                    op = UbcPatternOp.Most;
                    break;
                case RegexOp.LazyRun:
                    op = UbcPatternOp.Least;
                    break;
                case RegexOp.AtomRun:
                    op = UbcPatternOp.Row;
                    break;
                case RegexOp.StringClass:
                    op = UbcPatternOp.Strings;

                    if (!strings.ContainsKey(ins.A))
                    {
                        strings[ins.A] = Read(program.Strings(ins.A));
                    }

                    folds |= strings[ins.A].Folded;
                    break;
                default:
                    throw new JsAbort(JsAbortKind.InternalDefect, "a regular expression has a step this build does not know");
            }

            steps[at] = new UbcPatternStep(op, a, b, c, ins.Cost, ins.RightToLeft);

            if ((at & 0xFFF) == 0xFFF)
            {
                poll?.Invoke();
            }
        }

        var tables = new UbcPatternStrings[program.StringTableCount];

        for (var at = 0; at < tables.Length; at++)
        {
            tables[at] = strings.TryGetValue(at, out var table) ? table : new UbcPatternStrings([], [], false, false);
        }

        return new UbcPattern(
            steps, [.. sets], [.. groups], tables, program.RegisterCount, program.SlotCount, program.FirstTest, pairs,
            !folds ? null : pairs ? Folding.SimpleFold : Folding.SimpleUpper);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=75BDCA
    // Broiler-Falsified-If: a step of the library's program becomes one that matches or costs otherwise
    // Broiler-Human:        PENDING
    private static UbcPatternStrings Read(RegexStrings table)
    {
        var keys = new int[table.KeyCount];
        var groups = new int[keys.Length][][];

        for (var at = 0; at < keys.Length; at++)
        {
            keys[at] = table.Key(at);
            var texts = new List<int[]>();

            for (var member = table.FirstMember(keys[at]); member < table.Count; member = table.NextMember(member))
            {
                texts.Add(table.Text(member).ToArray());
            }

            groups[at] = [.. texts];
        }

        return new UbcPatternStrings(keys, groups, table.RightToLeft, table.Folded);
    }

    // The characters that are the same as `character` ignoring case, itself among them.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3D4F01
    // Broiler-Human:        PENDING
    private static int[] Same(int character, bool pairs)
    {
        Span<int> same = stackalloc int[pairs ? Folding.MaxOrbit : Folding.MaxUpperOrbit];
        return same[..(pairs ? Folding.Orbit(character, same) : Folding.UpperOrbit(character, same))].ToArray();
    }

    // Every character that has another it is the same as.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=95C57A
    // Broiler-Human:        PENDING
    private static (int, int[])[] Cased(bool pairs)
    {
        var cased = new List<(int, int[])>();

        // No character above the second plane has a case.
        for (var character = 0; character < (pairs ? 0x20000 : 0x10000); character++)
        {
            if (Same(character, pairs) is { Length: > 1 } same)
            {
                cased.Add((character, same));
            }
        }

        return [.. cased];
    }

    // What passes a test of `set` that ignores case: a character that is the same as one of its.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=9E181C
    // Broiler-Falsified-If: a character passes that no character of the set is the same as, or one does not pass that is
    // Broiler-Human:        PENDING
    private static int[] Ignoring(ReadOnlySpan<int> set, bool pairs, bool inverted)
    {
        var passes = new List<(int, int)>();
        long many = 0;

        for (var at = 0; at < set.Length; at += 2)
        {
            passes.Add((set[at], set[at + 1]));
            many += set[at + 1] - set[at] + 1;
        }

        if (many <= Few)
        {
            for (var at = 0; at < set.Length; at += 2)
            {
                for (var character = set[at]; character <= set[at + 1]; character++)
                {
                    foreach (var same in Same(character, pairs))
                    {
                        passes.Add((same, same));
                    }
                }
            }
        }
        else
        {
            foreach (var (character, same) in (pairs ? CasedPairs : CasedUnits).Value)
            {
                foreach (var other in same)
                {
                    if (Has(set, other))
                    {
                        passes.Add((character, character));
                        break;
                    }
                }
            }
        }

        return Bounds(passes, inverted);
    }

    // What passes a test of `set`, whose characters are what others are compared as, that asks what a character is compared as.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=E34BC6
    // Broiler-Falsified-If: a character passes whose canonical one is not in the set
    // Broiler-Human:        PENDING
    private static int[] OfCanonical(ReadOnlySpan<int> set, bool pairs)
    {
        var passes = new List<(int, int)>();
        var at = 0;
        var from = set.Length > 0 ? set[0] : 0;

        // Characters without a case pass if they are in the set, and those with one if what they are compared as is.
        foreach (var (character, _) in (pairs ? CasedPairs : CasedUnits).Value)
        {
            while (at < set.Length && set[at + 1] < character)
            {
                if (from <= set[at + 1])
                {
                    passes.Add((from, set[at + 1]));
                }

                at += 2;
                from = at < set.Length ? set[at] : 0;
            }

            if (at < set.Length && from <= character)
            {
                if (from < character)
                {
                    passes.Add((from, character - 1));
                }

                from = character + 1;
            }

            if (Has(set, pairs ? Folding.SimpleFold(character) : Folding.SimpleUpper(character)))
            {
                passes.Add((character, character));
            }
        }

        for (; at < set.Length; at += 2, from = at < set.Length ? set[at] : 0)
        {
            if (from <= set[at + 1])
            {
                passes.Add((from, set[at + 1]));
            }
        }

        return Bounds(passes, false);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=EA8C1A
    // Broiler-Human:        PENDING
    private static bool Has(ReadOnlySpan<int> set, int character)
    {
        var (low, high) = (0, (set.Length / 2) - 1);

        while (low <= high)
        {
            var middle = (low + high) >> 1;

            if (character < set[2 * middle])
            {
                high = middle - 1;
            }
            else if (character > set[(2 * middle) + 1])
            {
                low = middle + 1;
            }
            else
            {
                return true;
            }
        }

        return false;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=473681
    // Broiler-Human:        PENDING
    private static int[] Of(int[] characters) => Bounds([.. Array.ConvertAll(characters, static character => (character, character))], false);

    // The pairs sorted and joined, or what lies outside them.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4B35C7
    // Broiler-Human:        PENDING
    private static int[] Bounds(List<(int From, int To)> pairs, bool inverted)
    {
        pairs.Sort();
        var joined = new List<int>();

        foreach (var (from, to) in pairs)
        {
            if (joined.Count > 0 && from <= joined[^1] + 1)
            {
                joined[^1] = Math.Max(joined[^1], to);
            }
            else
            {
                joined.Add(from);
                joined.Add(to);
            }
        }

        if (!inverted)
        {
            return [.. joined];
        }

        var outside = new List<int>();
        var next = 0;

        for (var at = 0; at < joined.Count; at += 2)
        {
            if (joined[at] > next)
            {
                outside.Add(next);
                outside.Add(joined[at] - 1);
            }

            next = joined[at + 1] + 1;
        }

        if (next <= 0x10FFFF)
        {
            outside.Add(next);
            outside.Add(0x10FFFF);
        }

        return [.. outside];
    }
}
