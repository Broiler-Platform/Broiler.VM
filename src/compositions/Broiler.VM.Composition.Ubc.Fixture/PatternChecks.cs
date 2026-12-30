// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.VM.Emitter.X86;
using Broiler.VM.Ubc;

namespace Broiler.VM.Composition.Ubc.Fixture;

/// <summary>A pattern's machine code, held to a machine that reads the pattern's steps, over patterns and texts made at random.</summary>
/// <remarks>
/// <b>The machine here is written from what each step is said to do</b>, as plainly as it can be, and shares nothing with the emitter. It names no language: that a language's patterns become the right steps is for the programs
/// that language's hosts run in both forms. What has to agree is whether there is a match and where, each charge of work in its order, and which of the two stacks met its ceiling.
/// </remarks>
internal static class PatternChecks
{
    internal static (string, bool, string) RandomPatternsAgree(int seeds)
    {
        const string Name = "native-random-patterns";
        var runner = UbcNativeForms.Code(NativeChecks.Host, NativeChecks.Map).Runner;
        var ends = new SortedDictionary<string, int>(StringComparer.Ordinal);
        var met = new HashSet<UbcPatternOp>();
        var looks = 0;

        for (var seed = 0; seed < seeds; seed++)
        {
            var random = new Random(seed);
            var pattern = new Maker(random).Pattern();

            foreach (var step in pattern.Steps)
            {
                met.Add(step.Op);
            }

            using var code = runner.Write(pattern);

            if (code is null)
            {
                return (Name, false, $"seed {seed}: no code was written");
            }

            for (var look = 0; look < 6; look++)
            {
                var text = Text(random);
                var start = Start(random, text);
                var here = random.Next(3) == 0;
                var (ways, writes) = look == 5 ? (random.Next(1, 6), random.Next(1, 9)) : (1 << 20, 1 << 20);
                var allowance = look == 4 ? (ulong)random.Next(1, 3000) : 200_000UL;
                var expected = Answer(pattern, allowance, (slots, charge) => new Machine(pattern, text, charge, ways, writes).Look(start, here, slots));
                var answered = Answer(pattern, allowance, (slots, charge) => code.Look(text, start, here, slots, 64, new UbcPatternRoom(charge, ways, writes)));
                looks++;

                if (!string.Equals(expected, answered, StringComparison.Ordinal))
                {
                    return (Name, false, $"seed {seed}, look {look} from {start}{(here ? " alone" : string.Empty)} under {ways} ways and {writes} writes: '{expected}' by the steps and '{answered}' by the code; " +
                        $"{string.Join(' ', pattern.Steps.ToArray())}, over {Convert.ToHexString(System.Runtime.InteropServices.MemoryMarshal.AsBytes(text.AsSpan()))}");
                }

                var end = expected.Split(' ')[0];
                ends[end] = ends.GetValueOrDefault(end) + 1;
            }
        }

        var missing = Enum.GetValues<UbcPatternOp>().Where(op => !met.Contains(op)).ToArray();
        return (Name, missing.Length == 0 && ends.Count == 5,
            $"{seeds} patterns looked for {looks} times gave one answer and one account: {string.Join(", ", ends.Select(end => $"{end.Value} {end.Key}"))}" +
            (missing.Length == 0 ? string.Empty : $"; no pattern had {string.Join(", ", missing)}"));
    }

    private sealed class SpentException : Exception;

    private static string Answer(UbcPattern pattern, ulong allowance, Func<int[], Action<ulong>, UbcPatternEnd> look)
    {
        var slots = new int[pattern.Slots];
        var charges = new List<ulong>();
        var total = 0UL;

        try
        {
            var end = look(slots, units =>
            {
                charges.Add(units);
                total += units;

                if (total > allowance)
                {
                    throw new SpentException();
                }
            });
            return $"{end}{(end == UbcPatternEnd.Match ? " " + string.Join(',', slots) : string.Empty)} for {string.Join('+', charges)}";
        }
        catch (SpentException)
        {
            return $"spent {string.Join('+', charges)}";
        }
    }

    // Few characters, so that there are matches; or many, line ends of every kind and halves of pairs among them; or little else than pairs.
    private static string Text(Random random)
    {
        string[] characters = random.Next(4) switch
        {
            0 or 1 => ["a", "a", "b", "b", "c"],
            2 => ["a", "b", "c", "A", "B", "C", "1", "_", " ", "-", "\n", "\r", "\u2028", "\u2029", "\u00E9", "\u0130", "\uD83D\uDE00", "\uD800", "\uDC00"],
            _ => ["a", "b", "\uD83D\uDE00", "\uD83D\uDE00", "\uD83D", "\uDE00"],
        };
        var length = random.Next(4) == 0 ? random.Next(60, 200) : random.Next(24);
        return string.Concat(Enumerable.Range(0, length).Select(_ => characters[random.Next(characters.Length)]));
    }

    // Anywhere, and inside a pair more often than chance has it.
    private static int Start(Random random, string text)
    {
        var start = random.Next(text.Length + 1);
        var inside = text.IndexOf("\uD83D\uDE00", start, StringComparison.Ordinal);
        return inside >= 0 && random.Next(2) == 0 ? inside + 1 : start;
    }

    /// <summary>Makes a pattern at random, out of the shapes a compiler of patterns writes.</summary>
    private sealed class Maker(Random random)
    {
        private readonly List<UbcPatternStep> steps = [];

        private readonly List<int[]> sets = [];

        private readonly List<int> groups = [];

        private readonly List<UbcPatternStrings> strings = [];

        private readonly int captures = random.Next(5);

        private readonly bool pairs = random.Next(2) == 0;

        // Groups are numbered as they are met, and registers of loops and looks come behind the answer's.
        private int captured, registers;

        private int budget = random.Next(2, 14);

        internal UbcPattern Pattern()
        {
            var slots = 2 * (captures + 1);
            registers = slots;
            Several(0, false);
            Add(UbcPatternOp.Matched);

            // Most of the patterns whose first test is known say so, and the constructor knows which one it can be.
            for (var first = 0; first < Math.Min(steps.Count, 6) && random.Next(8) != 0; first++)
            {
                try
                {
                    return Made(slots, first);
                }
                catch (ArgumentException)
                {
                    // Not that one.
                }
            }

            return Made(slots, -1);
        }

        private UbcPattern Made(int slots, int first) => new(
            [.. steps], [.. sets], [.. groups], [.. strings], registers, slots, first, pairs, static character => character is >= 'A' and <= 'Z' ? character + 32 : character);

        private int Cost() => random.Next(40) == 0 ? random.Next(100, 700) : random.Next(1, 4);

        private void Add(UbcPatternOp op, int a = 0, int b = 0, int c = 0, bool backward = false) => steps.Add(new UbcPatternStep(op, a, b, c, Cost(), backward));

        private void Several(int depth, bool backward)
        {
            for (var many = random.Next(1, 4); many > 0; many--)
            {
                One(depth, backward);
            }
        }

        private void One(int depth, bool backward)
        {
            if (depth < 3 && random.Next(12) == 0)
            {
                Repeated(depth, backward);
                return;
            }

            if (budget-- <= 0 || depth > 4)
            {
                Test(backward);
                return;
            }

            switch (random.Next(16))
            {
                case 0 or 1:
                    Test(backward);
                    break;

                case 2:
                {
                    var many = random.Next(1, 5);
                    Add(UbcPatternOp.Row, many);

                    for (; many > 0; many--)
                    {
                        Test(backward);
                    }

                    break;
                }

                case 3 or 4:
                {
                    var least = random.Next(3);
                    Add(random.Next(2) == 0 ? UbcPatternOp.Most : UbcPatternOp.Least, least, random.Next(2) == 0 ? int.MaxValue : least + random.Next(4));
                    Test(backward);
                    break;
                }

                case 5 or 6:
                {
                    // One way or another.
                    var choice = Hold();
                    Several(depth + 1, backward);
                    var jump = Hold();
                    var other = steps.Count;
                    Several(depth + 1, backward);
                    Put(choice, UbcPatternOp.Choice, random.Next(2) == 0 ? (choice + 1, other) : (other, choice + 1), 0);
                    Put(jump, UbcPatternOp.Jump, (steps.Count, 0), 0);
                    break;
                }

                case 7 or 8 when captured < captures:
                {
                    var group = ++captured;
                    Add(UbcPatternOp.Save, (2 * group) + (backward ? 1 : 0));
                    Several(depth + 1, backward);
                    Add(UbcPatternOp.Save, (2 * group) + (backward ? 0 : 1));
                    break;
                }

                case 9:
                    Loop(depth, backward);
                    break;

                case 10:
                    Counted(depth, backward);
                    break;

                case 11:
                {
                    var register = registers++;
                    var not = random.Next(2);
                    var look = Hold();
                    Several(depth + 1, random.Next(2) == 0);
                    Add(UbcPatternOp.Looked, register, not);
                    Put(look, UbcPatternOp.Look, (register, not), steps.Count);
                    break;
                }

                case 12:
                    Add(random.Next(2) == 0 ? UbcPatternOp.LineStart : UbcPatternOp.LineEnd, random.Next(2));
                    break;

                case 13:
                    Add(random.Next(2) == 0 ? UbcPatternOp.Edge : UbcPatternOp.NoEdge, Set());
                    break;

                case 14:
                {
                    var from = groups.Count;
                    var many = random.Next(1, 3);

                    for (var at = 0; at < many; at++)
                    {
                        groups.Add(random.Next(captures + 1));
                    }

                    Add(random.Next(2) == 0 ? UbcPatternOp.Again : UbcPatternOp.AgainFolded, from, many, 0, backward);
                    break;
                }

                default:
                    strings.Add(Table(backward));
                    Add(UbcPatternOp.Strings, strings.Count - 1, random.Next(2));
                    Test(backward);
                    break;
            }
        }

        // What a group took, right behind it once more; or several groups in a loop that takes one of them each time, so that the others are forgotten.
        private void Repeated(int depth, bool backward)
        {
            if (random.Next(2) == 0 && captured < captures)
            {
                var group = ++captured;
                Add(UbcPatternOp.Save, (2 * group) + (backward ? 1 : 0));
                Add(UbcPatternOp.Most, 1, random.Next(1, 4));
                Test(backward);
                Add(UbcPatternOp.Save, (2 * group) + (backward ? 0 : 1));
                groups.Add(group);
                Add(random.Next(2) == 0 ? UbcPatternOp.Again : UbcPatternOp.AgainFolded, groups.Count - 1, 1, 0, backward);
                return;
            }

            if (captures - captured < 2)
            {
                // To look back over what was just taken, which a start inside a pair has split.
                var register = registers++;
                Test(backward);
                Add(UbcPatternOp.Look, register);
                Test(!backward);
                Add(UbcPatternOp.Looked, register);
                return;
            }

            Loop(depth, backward, () =>
            {
                var ends = new List<int>();

                while (captured < captures)
                {
                    var last = captured + 1 == captures;
                    var choice = last ? -1 : Hold();
                    var group = ++captured;
                    Add(UbcPatternOp.Save, (2 * group) + (backward ? 1 : 0));
                    Test(backward);
                    Add(UbcPatternOp.Save, (2 * group) + (backward ? 0 : 1));

                    if (!last)
                    {
                        ends.Add(Hold());
                        Put(choice, UbcPatternOp.Choice, (choice + 1, steps.Count), 0);
                    }
                }

                foreach (var end in ends)
                {
                    Put(end, UbcPatternOp.Jump, (steps.Count, 0), 0);
                }
            });
        }

        private void Loop(int depth, bool backward, Action? body = null)
        {
            var register = registers++;
            var choice = Hold();
            Add(UbcPatternOp.Save, register);
            Forget(body ?? (() => Several(depth + 1, backward)));
            Add(UbcPatternOp.NotEmpty, register, -1);
            Add(UbcPatternOp.Jump, choice);
            Put(choice, UbcPatternOp.Choice, random.Next(2) == 0 ? (choice + 1, steps.Count) : (steps.Count, choice + 1), 0);
        }

        private void Counted(int depth, bool backward)
        {
            var (register, count) = (registers++, registers++);
            var least = random.Next(3);
            Add(UbcPatternOp.Zero, count);
            var exit = Hold();
            var enter = Hold();
            var choice = Hold();
            var body = steps.Count;
            Add(UbcPatternOp.Save, register);
            Forget(() => Several(depth + 1, backward));
            Add(UbcPatternOp.NotEmpty, register, count, least);
            Add(UbcPatternOp.Count, count);
            Add(UbcPatternOp.Jump, exit);
            Put(exit, UbcPatternOp.ExitAt, (count, least + random.Next(1, 4)), steps.Count);
            Put(enter, UbcPatternOp.EnterBelow, (count, least), body);
            Put(choice, UbcPatternOp.Choice, random.Next(2) == 0 ? (body, steps.Count) : (steps.Count, body), 0);
        }

        // What a loop's body captured the time before is forgotten when it begins again.
        private void Forget(Action body)
        {
            var at = Hold();
            var before = captured;
            body();

            if (captured > before)
            {
                Put(at, UbcPatternOp.Clear, (2 * (before + 1), (2 * captured) + 1), 0);
            }
            else
            {
                Put(at, UbcPatternOp.Jump, (at + 1, 0), 0);
            }
        }

        private int Hold()
        {
            steps.Add(default);
            return steps.Count - 1;
        }

        private void Put(int at, UbcPatternOp op, (int A, int B) operands, int c) => steps[at] = new UbcPatternStep(op, operands.A, operands.B, c, Cost(), false);

        private void Test(bool backward)
        {
            switch (random.Next(8))
            {
                case 0:
                    Add(UbcPatternOp.Any, backward: backward);
                    break;

                case 1:
                    Add(UbcPatternOp.NoLineEnd, backward: backward);
                    break;

                case 2 or 3 or 4:
                    Add(UbcPatternOp.Set, Set(), backward: backward);
                    break;

                default:
                    Add(UbcPatternOp.One, random.Next(16) == 0 ? 0x1F600 : random.Next(16) == 0 ? 0xD83D : "abcAB1"[random.Next(6)], backward: backward);
                    break;
            }
        }

        private int Set()
        {
            var many = random.Next(6) switch { 0 => 0, 1 or 2 => random.Next(1, 3), 3 or 4 => random.Next(3, 9), _ => random.Next(30, 80) };
            var bounds = new List<int>();
            var next = random.Next(4) == 0 ? 0 : random.Next(90, 100);

            for (; many > 0; many--)
            {
                next += random.Next(2, 6);
                bounds.Add(next);
                next += random.Next(4);
                bounds.Add(next);
                next += random.Next(12) == 0 ? random.Next(200, 60_000) : 1;

                if (next > 0x10_0000)
                {
                    break;
                }
            }

            // What the set leaves out, for some.
            if (random.Next(4) == 0)
            {
                bounds = Without(bounds);
            }

            sets.Add([.. bounds]);
            return sets.Count - 1;
        }

        private static List<int> Without(List<int> bounds)
        {
            var outside = new List<int>();
            var next = 0;

            for (var at = 0; at < bounds.Count; at += 2)
            {
                if (bounds[at] > next)
                {
                    outside.Add(next);
                    outside.Add(bounds[at] - 1);
                }

                next = bounds[at + 1] + 1;
            }

            outside.Add(next);
            outside.Add(0x10FFFF);
            return outside;
        }

        private UbcPatternStrings Table(bool backward)
        {
            var folded = random.Next(2) == 0;
            var texts = Enumerable.Range(0, random.Next(1, 7))
                .Select(_ => Enumerable.Range(0, random.Next(1, 5)).Select(_ => (int)"abc1"[random.Next(4)]).ToArray())
                .GroupBy(text => backward ? text[^1] : text[0]).OrderBy(group => group.Key).ToArray();
            return new UbcPatternStrings([.. texts.Select(group => group.Key)], [.. texts.Select(group => group.OrderByDescending(text => text.Length).ToArray())], backward, folded);
        }
    }

    /// <summary>Does what the steps say, one after the other.</summary>
    private sealed class Machine(UbcPattern pattern, string text, Action<ulong> charge, int ways, int writes)
    {
        // What a way that was left open is.
        private enum Open
        {
            // To go on at a step; what a look leaves that fails once its body has; and what a run, or a table of strings, has left.
            Step, Barrier, Run, Strings,
        }

        private readonly int[] registers = Enumerable.Repeat(-1, pattern.Registers).ToArray();

        private readonly List<(Open Kind, int Step, int Position, int Writes, int Mark)> open = [];

        private readonly List<(int Register, int Before)> undo = [];

        private ulong spent, paid = 64;

        private bool first = true;

        private int split = -1;

        private sealed class CeilingException(UbcPatternEnd end) : Exception
        {
            internal UbcPatternEnd End { get; } = end;
        }

        internal UbcPatternEnd Look(int start, bool here, int[] slots)
        {
            split = pattern.Pairs && start > 0 && start < text.Length && char.IsHighSurrogate(text[start - 1]) && char.IsLowSurrogate(text[start]) ? start : -1;

            try
            {
                for (var origin = start; ; origin += Width(origin))
                {
                    var tested = -1;

                    if (!here && pattern.First >= 0)
                    {
                        // Every start is asked the first test, and one that passes it is not asked again.
                        for (; origin < text.Length; origin += Width(origin))
                        {
                            Charge(pattern.Steps[pattern.First].Cost);

                            if (Holds(pattern.Steps[pattern.First], origin) is { } behind)
                            {
                                tested = behind;
                                break;
                            }
                        }

                        if (tested < 0)
                        {
                            return UbcPatternEnd.None;
                        }
                    }

                    if (From(origin, tested) is { } end)
                    {
                        registers.AsSpan(0, slots.Length).CopyTo(slots);
                        (slots[0], slots[1]) = (origin, end);
                        return UbcPatternEnd.Match;
                    }

                    if (here || origin >= text.Length)
                    {
                        return UbcPatternEnd.None;
                    }
                }
            }
            catch (CeilingException ceiling)
            {
                return ceiling.End;
            }
        }

        private int Width(int at) => Next(at, false) is { } next ? next.To - at : 1;

        private void Charge(int cost)
        {
            spent += (ulong)cost;

            if (spent <= paid)
            {
                return;
            }

            // The first units are not taken off once there are more: the look is charged from its beginning.
            if (first)
            {
                first = false;
                paid = UbcPatternRoom.Block;
                charge(UbcPatternRoom.Block);
            }

            if (spent > paid)
            {
                var more = (spent - paid + UbcPatternRoom.Block - 1) / UbcPatternRoom.Block * UbcPatternRoom.Block;
                paid += more;
                charge(more);
            }
        }

        // The character at a position, or before it, and where it ends.
        private (int Character, int To)? Next(int at, bool backward)
        {
            if (backward ? at == 0 : at == text.Length)
            {
                return null;
            }

            var (one, two) = backward ? (at - 2, at - 1) : (at, at + 1);

            if (pattern.Pairs && one >= 0 && two < text.Length && two != split && char.IsHighSurrogate(text[one]) && char.IsLowSurrogate(text[two]))
            {
                return (char.ConvertToUtf32(text[one], text[two]), backward ? at - 2 : at + 2);
            }

            return (text[backward ? at - 1 : at], backward ? at - 1 : at + 1);
        }

        private bool In(int set, int character)
        {
            var bounds = pattern.Set(set);

            for (var at = 0; at < bounds.Length; at += 2)
            {
                if (character >= bounds[at] && character <= bounds[at + 1])
                {
                    return true;
                }
            }

            return false;
        }

        private static bool EndsLine(int character) => character is '\n' or '\r' or 0x2028 or 0x2029;

        private int? Holds(UbcPatternStep test, int at) => Next(at, test.Backward) is { } next && test.Op switch
        {
            UbcPatternOp.One => next.Character == test.A,
            UbcPatternOp.Set => In(test.A, next.Character),
            UbcPatternOp.NoLineEnd => !EndsLine(next.Character),
            _ => true,
        } ? next.To : null;

        private void Set(int register, int value)
        {
            // A register that holds the value already is not written, and nothing has to be undone.
            if (registers[register] == value)
            {
                return;
            }

            if (undo.Count >= writes)
            {
                throw new CeilingException(UbcPatternEnd.Writes);
            }

            undo.Add((register, registers[register]));
            registers[register] = value;
        }

        private void Leave(Open kind, int step, int position, int mark = 0)
        {
            if (open.Count >= ways)
            {
                throw new CeilingException(UbcPatternEnd.Ways);
            }

            open.Add((kind, step, position, undo.Count, mark));
        }

        private void UndoTo(int count)
        {
            while (undo.Count > count)
            {
                registers[undo[^1].Register] = undo[^1].Before;
                undo.RemoveAt(undo.Count - 1);
            }
        }

        // Where a match that begins at `origin` ends. `tested` is where the first test's character ends, where that was asked already.
        private int? From(int origin, int tested)
        {
            var (at, position) = (0, origin);

            while (true)
            {
                var (next, to) = Step(at, position, ref tested);

                while (next < 0)
                {
                    if (open.Count == 0)
                    {
                        UndoTo(0);
                        return null;
                    }

                    var way = open[^1];
                    open.RemoveAt(open.Count - 1);
                    UndoTo(way.Writes);
                    (next, to) = way.Kind switch
                    {
                        Open.Step => (way.Step, way.Position),
                        Open.Run => Shorter(way.Step, way.Position, way.Mark),
                        Open.Strings => Strings(way.Step, way.Position, way.Mark),
                        _ => (-1, 0),
                    };
                }

                if (next == int.MaxValue)
                {
                    open.Clear();
                    return to;
                }

                (at, position) = (next, to);
            }
        }

        // Does a step, and answers the next one and the position there; or minus one where it fails.
        private (int Next, int Position) Step(int at, int position, ref int tested)
        {
            var step = pattern.Steps[at];
            var asked = tested >= 0 && (at == pattern.First || (step.Op == UbcPatternOp.Row && at + 1 == pattern.First));

            if (!asked)
            {
                Charge(step.Cost);
            }

            switch (step.Op)
            {
                case UbcPatternOp.One or UbcPatternOp.Set or UbcPatternOp.NoLineEnd or UbcPatternOp.Any:
                    return Take(step, position, ref tested, at, charged: true) is { } past ? (at + 1, past) : (-1, 0);

                case UbcPatternOp.Row:
                    for (var index = 1; index <= step.A; index++)
                    {
                        if (Take(pattern.Steps[at + index], position, ref tested, at + index, charged: index == 1) is not { } behind)
                        {
                            return (-1, 0);
                        }

                        position = behind;
                    }

                    return (at + 1 + step.A, position);

                case UbcPatternOp.Most or UbcPatternOp.Least:
                {
                    var test = pattern.Steps[at + 1];

                    for (var least = 0; least < step.A; least++)
                    {
                        if (Take(test, position, ref tested, at + 1, charged: false) is not { } behind)
                        {
                            return (-1, 0);
                        }

                        position = behind;
                    }

                    if (step.Op == UbcPatternOp.Least)
                    {
                        if (step.B > step.A)
                        {
                            Leave(Open.Run, at, position, step.B == int.MaxValue ? int.MaxValue : step.B - step.A);
                        }

                        return (at + 2, position);
                    }

                    var down = position;

                    for (var more = step.A; more < step.B; more++)
                    {
                        Charge(test.Cost);

                        if (Holds(test, position) is not { } behind)
                        {
                            break;
                        }

                        position = behind;
                    }

                    if (position != down)
                    {
                        Leave(Open.Run, at, position, down);
                    }

                    return (at + 2, position);
                }

                case UbcPatternOp.Strings:
                    return Strings(at, position, 0);

                case UbcPatternOp.Choice:
                    Leave(Open.Step, step.B, position);
                    return (step.A, position);

                case UbcPatternOp.Jump:
                    return (step.A, position);

                case UbcPatternOp.Save:
                    Set(step.A, position);
                    return (at + 1, position);

                case UbcPatternOp.Clear:
                    for (var register = step.A; register <= step.B; register++)
                    {
                        Set(register, -1);
                    }

                    return (at + 1, position);

                case UbcPatternOp.Zero:
                    Set(step.A, 0);
                    return (at + 1, position);

                case UbcPatternOp.Count:
                    Set(step.A, registers[step.A] == int.MaxValue ? int.MaxValue : registers[step.A] + 1);
                    return (at + 1, position);

                case UbcPatternOp.ExitAt:
                    return (registers[step.A] >= step.B ? step.C : at + 1, position);

                case UbcPatternOp.EnterBelow:
                    return (registers[step.A] < step.B ? step.C : at + 1, position);

                case UbcPatternOp.NotEmpty:
                    return position == registers[step.A] && (step.B < 0 || registers[step.B] >= step.C) ? (-1, 0) : (at + 1, position);

                case UbcPatternOp.Matched:
                    return (int.MaxValue, position);

                case UbcPatternOp.LineStart:
                    return position == 0 || (step.A != 0 && EndsLine(text[position - 1])) ? (at + 1, position) : (-1, 0);

                case UbcPatternOp.LineEnd:
                    return position == text.Length || (step.A != 0 && EndsLine(text[position])) ? (at + 1, position) : (-1, 0);

                case UbcPatternOp.Edge or UbcPatternOp.NoEdge:
                {
                    var before = Next(position, true) is { } one && In(step.A, one.Character);
                    var after = Next(position, false) is { } two && In(step.A, two.Character);
                    return before != after == (step.Op == UbcPatternOp.Edge) ? (at + 1, position) : (-1, 0);
                }

                case UbcPatternOp.Again or UbcPatternOp.AgainFolded:
                    return Again(step, position) is { } end ? (at + 1, end) : (-1, 0);

                case UbcPatternOp.Look:
                    Leave(step.B != 0 ? Open.Step : Open.Barrier, step.C, position);
                    Set(step.A, open.Count - 1);
                    return (at + 1, position);

                default:
                {
                    // The look ends, with every way left open since.
                    var began = registers[step.A];
                    var from = open[began].Position;
                    open.RemoveRange(began, open.Count - began);
                    return step.B != 0 ? (-1, 0) : (at + 1, from);
                }
            }
        }

        // Asks a test unless it is the first one and was asked, and charges it unless it was.
        private int? Take(UbcPatternStep test, int position, ref int tested, int at, bool charged)
        {
            if (tested >= 0 && at == pattern.First)
            {
                var behind = tested;
                tested = -1;
                return behind;
            }

            if (!charged)
            {
                Charge(test.Cost);
            }

            return Holds(test, position);
        }

        private (int Next, int Position) Shorter(int at, int position, int mark)
        {
            var test = pattern.Steps[at + 1];

            if (pattern.Steps[at].Op == UbcPatternOp.Most)
            {
                // One character fewer, and not fewer than the least.
                position = Next(position, !test.Backward)!.Value.To;
                position = test.Backward ? Math.Min(position, mark) : Math.Max(position, mark);

                if (position != mark)
                {
                    Leave(Open.Run, at, position, mark);
                }

                return (at + 2, position);
            }

            Charge(test.Cost);

            if (Holds(test, position) is not { } behind)
            {
                return (-1, 0);
            }

            if (mark is int.MaxValue or > 1)
            {
                Leave(Open.Run, at, behind, mark == int.MaxValue ? mark : mark - 1);
            }

            return (at + 2, behind);
        }

        private (int Next, int Position) Strings(int at, int position, int from)
        {
            var step = pattern.Steps[at];
            var table = pattern.Strings(step.A);
            int Same(int character) => table.Folded ? pattern.Fold!(character) : character;
            var key = Next(position, table.Backward) is { } next ? Array.IndexOf(table.Keys, Same(next.Character)) : -1;
            var texts = key < 0 ? [] : table.Groups[key];

            for (var index = from; index < texts.Length; index++)
            {
                var end = position;
                var holds = true;

                foreach (var wanted in table.Backward ? texts[index].Reverse() : texts[index])
                {
                    Charge(1);

                    if (Next(end, table.Backward) is not { } found || Same(found.Character) != wanted)
                    {
                        holds = false;
                        break;
                    }

                    end = found.To;
                }

                if (holds)
                {
                    Leave(Open.Strings, at, position, index + 1);
                    return (at + 2, end);
                }
            }

            if (from <= texts.Length)
            {
                var test = pattern.Steps[at + 1];
                Charge(test.Cost);

                if (Holds(test, position) is { } behind)
                {
                    if (step.B != 0)
                    {
                        Leave(Open.Strings, at, position, texts.Length + 1);
                    }

                    return (at + 2, behind);
                }
            }

            return step.B != 0 ? (at + 2, position) : (-1, 0);
        }

        private int? Again(UbcPatternStep step, int position)
        {
            foreach (var group in pattern.Groups(step.A, step.B))
            {
                var (from, to) = (registers[2 * group], registers[(2 * group) + 1]);

                if (from < 0 || to < 0)
                {
                    continue;
                }

                if (to <= from)
                {
                    return position;
                }

                Charge(to - from);

                for (var read = step.Backward ? to : from; step.Backward ? read > from : read < to;)
                {
                    var wanted = Next(read, step.Backward)!.Value;

                    if (Next(position, step.Backward) is not { } found ||
                        (found.Character != wanted.Character && !(step.Op == UbcPatternOp.AgainFolded && pattern.Fold!(found.Character) == pattern.Fold(wanted.Character))))
                    {
                        return null;
                    }

                    (read, position) = (wanted.To, found.To);
                }

                return position;
            }

            return position;
        }
    }
}
