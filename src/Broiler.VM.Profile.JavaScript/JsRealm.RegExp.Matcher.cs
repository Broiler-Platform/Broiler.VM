// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   29
// Annotated:        29/29
// Exempt:           12
// Human-reviewed:   0/29
// IP risk:          Low
// Security risk:    High
// Criteria:         2/2
// Resource impact:  4/10 max
// Unverified:       29
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Regex;
using Broiler.Regex.Text;

namespace Broiler.VM.Profile.JavaScript;

using System;
using System.Collections.Generic;

/// <summary>
/// The adapter over <c>Broiler.Regex</c>, the programme's regular-expression library (JSD-0081; SJL-11.4):
/// how a pattern is compiled and a match run, what each charges, and how the library's answers become this
/// family's.
/// </summary>
/// <remarks>
/// <para>
/// <b>The library is paid in whole blocks of 512 units before it works, and gives nothing back</b>, where a
/// short match is a few units. So each operation has a first try: 64 units are charged, and the library is
/// asked to stop before it would do more. Most end there. One that does not is run again from the start with
/// the engine as its meter (the owner's answer 232a). The work done is never more than what was charged.
/// </para>
/// <para>
/// <b>Reaching a ceiling is never "no match"</b>: the frame and trail ceilings end the invocation as an
/// exhaustion the guest cannot catch, and the nesting limit is a SyntaxError (decisions D7 and D10).
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=60DD8D
// Broiler-Human:        PENDING
internal sealed partial class JsRealm
{
    /// <summary>The units a first try is charged, and may use.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=833976
    // Broiler-Human:        PENDING
    private const ulong RegExpFirstTry = 64;

    /// <summary>The deepest nesting a pattern may have, which the compiler's validator passes too.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=09BFC8
    // Broiler-Human:        PENDING
    private const int RegExpNestingLimit = 512;

    /// <summary>The compiled patterns a realm keeps, at most: as many as it keeps the machine code of, which is lost with the pattern it belongs to.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=98E233
    // Broiler-Human:        PENDING
    private const int RegExpKeptPatterns = 256;

    /// <summary>The longest pattern a realm keeps, in code units.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=603C18
    // Broiler-Human:        PENDING
    private const int RegExpKeptLength = 1024;

    /// <summary>The compile units all kept patterns cost together, at most, which bounds the memory they hold.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=89C160
    // Broiler-Human:        PENDING
    private const ulong RegExpKeptUnits = 1UL << 20;

    /// <summary>A first try's ceilings: its units, and the engines' frames and trail.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=1B4E5E
    // Broiler-Human:        PENDING
    private static readonly RegexMatchCeilings RegExpFirstCeilings =
        new(RegExpFirstTry, RegexMatchCeilings.EngineFrames, RegexMatchCeilings.EngineTrail);

    /// <summary>The meter the library charges, built once per realm.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=3483CF
    // Broiler-Human:        PENDING
    private RegexWorkCharge? regExpCharge;

    /// <summary>The compiled patterns kept, by source and flags, each with the units its compilation was charged.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=F295D8
    // Broiler-Human:        PENDING
    private readonly Dictionary<(string Source, RegexFlags Flags), (RegExpProgram Matcher, ulong Units)> regExpKept = [];

    /// <summary>The kept patterns' keys, the oldest first.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=F67AFB
    // Broiler-Human:        PENDING
    private readonly Queue<(string Source, RegexFlags Flags)> regExpKeptOrder = [];

    /// <summary>What the kept patterns' compilations were charged together.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=1A96C8
    // Broiler-Human:        PENDING
    private ulong regExpKeptUnits;

    /// <summary>Reads a flag string, refusing what <c>RegExpInitialize</c> refuses.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=4D5A13
    // Broiler-Human:        PENDING
    private static RegexFlags RegExpFlags(JsEngine engine, string flags) =>
        RegexFlagsText.Parse(flags, out var parsed, out _) == RegexStatus.Success
            ? parsed
            : throw engine.Error("SyntaxError", "Invalid regular expression flags: " + flags);

    /// <summary>Compiles a pattern, or answers a kept one at the same charge.</summary>
    /// <remarks>
    /// <b>The charge does not depend on what is kept.</b> A kept pattern is charged what its compilation was,
    /// so a program spends the same fuel whatever ran before it in the realm. A literal in a loop builds a new
    /// RegExp at each turn, which is what the store is for (the owner's answer 233a).
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=F527BE
    // Broiler-Human:        PENDING
    private RegExpProgram RegExpCompile(JsEngine engine, string source, RegexFlags flags)
    {
        if (regExpKept.TryGetValue((source, flags), out var kept))
        {
            engine.Charge(kept.Units);
            return kept.Matcher;
        }

        engine.Charge(RegExpFirstTry);
        var units = RegExpFirstTry;
        var status = BroilerRegex.Compile(
            source, flags, JsUnicode.Provider, RegExpNestingLimit, RegExpFirstTry, null,
            out var library, out var limit, out var diagnostic);

        if (status == RegexStatus.LimitExceeded && limit == RegexLimit.Compile)
        {
            status = BroilerRegex.Compile(
                source, flags, JsUnicode.Provider, RegExpNestingLimit, null,
                block =>
                {
                    engine.Charge(block);
                    units += block;
                },
                out library, out _, out diagnostic);
        }

        // A pattern nested past the limit is refused here too, with the library's text for it.
        if (status != RegexStatus.Success)
        {
            throw engine.Error(
                "SyntaxError", "Invalid regular expression: /" + source + "/: " + diagnostic.Message);
        }

        var matcher = new RegExpProgram(this, library!);

        if (source.Length <= RegExpKeptLength && units <= RegExpKeptUnits)
        {
            while (regExpKept.Count >= RegExpKeptPatterns || regExpKeptUnits + units > RegExpKeptUnits)
            {
                regExpKept.Remove(regExpKeptOrder.Dequeue(), out var oldest);
                regExpKeptUnits -= oldest.Units;
            }

            regExpKept.Add((source, flags), (matcher, units));
            regExpKeptOrder.Enqueue((source, flags));
            regExpKeptUnits += units;
        }

        return matcher;
    }

    /// <summary>Runs the matcher from <paramref name="start"/>, or answers <c>null</c> for no match.</summary>
    /// <remarks>
    /// The frame and trail ceilings are the ones this family has always had, and reaching one is a stop the
    /// guest cannot catch. A first try that reaches one is not run again: the second would reach it as well.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=8DAE71
    // Broiler-Human:        PENDING
    private static RegExpMatch? RegExpRun(
        JsEngine engine, RegExpObject target, string input, int start, bool anchored)
    {
        var matcher = target.Matcher.Library;
        var slots = new int[matcher.SlotCount];
        engine.Charge(RegExpFirstTry);

        if (engine.WritesPatterns)
        {
            return engine.Realm.RegExpLook(engine, target.Matcher, input, start, anchored, slots);
        }

        engine.CountPattern(false);
        var status = matcher.Match(input, start, anchored, slots, null, RegExpFirstCeilings, out var limit);

        if (status == RegexStatus.LimitExceeded && limit == RegexLimit.Steps)
        {
            status = matcher.Match(
                input, start, anchored, slots, engine.Realm.RegExpMeter(engine), RegexMatchCeilings.Engines, out limit);
        }

        return status switch
        {
            RegexStatus.Match => new RegExpMatch(slots),
            RegexStatus.NoMatch => null,
            _ => throw new JsAbort(
                JsAbortKind.Exhausted, "a regular expression match reached the ceiling of its " + limit),
        };
    }

    /// <summary>Runs the pattern's own machine code, which is written the first time it is asked for.</summary>
    /// <remarks>
    /// It is the first try and the second in one: the code comes back when the first try's units are spent, is charged as the second try is from its beginning, and goes on where it was. What is charged is the same.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=FD39A9
    // Broiler-Falsified-If: a look in the machine-code form is made by a machine that reads the pattern
    // Broiler-Human:        PENDING
    private RegExpMatch? RegExpLook(JsEngine engine, RegExpProgram program, string input, int start, bool anchored, int[] slots)
    {
        var code = program.Code ?? RegExpWrite(engine, program);
        regExpRoom ??= new Ubc.UbcPatternRoom(engine.Charge, RegexMatchCeilings.EngineFrames, RegexMatchCeilings.EngineTrail);
        engine.CountPattern(true);

        return code.Look(input, start, anchored, slots, RegExpFirstTry, regExpRoom) switch
        {
            Ubc.UbcPatternEnd.Match => new RegExpMatch(slots),
            Ubc.UbcPatternEnd.None => null,
            var end => throw new JsAbort(
                JsAbortKind.Exhausted, "a regular expression match reached the ceiling of its " + (end == Ubc.UbcPatternEnd.Ways ? RegexLimit.Frames : RegexLimit.Trail)),
        };
    }

    /// <summary>Writes a pattern's machine code, and lets go of the oldest codes when there are too many.</summary>
    /// <remarks>
    /// <b>The memory code lies in is the instance's</b>, and is charged to it while it is there. A code is let go of here alone, where no look is under way, and written again if its pattern is asked for again.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DC92B9
    // Broiler-Falsified-If: code is let go of while a look runs in it, or the instance goes on paying for code it let go of
    // Broiler-Human:        PENDING
    private Ubc.UbcPatternCode RegExpWrite(JsEngine engine, RegExpProgram program)
    {
        var code = engine.WritePattern(JsPattern.Read(program.Library.Program, engine.PollNow));

        while (regExpCodes.Count > 0 && (code is null || regExpCodes.Count >= RegExpCodes || regExpCodeBytes + code.Bytes > RegExpCodeBytes))
        {
            var oldest = regExpCodes.Dequeue();
            var bytes = oldest.Code!.Bytes;
            oldest.Code.Dispose();
            oldest.Code = null;
            regExpCodeBytes -= bytes;
            engine.GiveBack((ulong)bytes);
            code ??= engine.WritePattern(JsPattern.Read(program.Library.Program, engine.PollNow));
        }

        if (code is null)
        {
            throw new JsAbort(JsAbortKind.Exhausted, "there is no memory to put a regular expression's code in");
        }

        try
        {
            engine.RetainOrAbort((ulong)code.Bytes);
        }
        catch
        {
            code.Dispose();
            throw;
        }

        regExpCodes.Enqueue(program);
        regExpCodeBytes += code.Bytes;
        return program.Code = code;
    }

    /// <summary>How many patterns a realm keeps the code of, at most.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BECF0A
    // Broiler-Human:        PENDING
    private const int RegExpCodes = RegExpKeptPatterns;

    /// <summary>How many bytes of code it keeps, beside the one just written.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E49E63
    // Broiler-Human:        PENDING
    private const long RegExpCodeBytes = 1 << 22;

    /// <summary>The patterns whose code is there, the oldest first.</summary>
    private readonly Queue<RegExpProgram> regExpCodes = [];

    /// <summary>What their codes take together.</summary>
    private long regExpCodeBytes;

    /// <summary>What the machine of every pattern keeps while it looks.</summary>
    private Ubc.UbcPatternRoom? regExpRoom;

    /// <summary>A compiled pattern: what the library made of it, and its machine code while a realm keeps that.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7891F9
    // Broiler-Human:        PENDING
    private sealed class RegExpProgram(JsRealm realm, BroilerRegex library)
    {
        /// <summary>The realm that compiled it, which is the one every RegExp that has it was made in.</summary>
        internal JsRealm Realm { get; } = realm;

        /// <summary>What the library made of it.</summary>
        internal BroilerRegex Library { get; } = library;

        /// <summary>Its machine code, or null where there is none now.</summary>
        internal Ubc.UbcPatternCode? Code { get; set; }
    }

    /// <summary>The delegate the library charges through, built once and kept.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=1B965B
    // Broiler-Human:        PENDING
    private RegexWorkCharge RegExpMeter(JsEngine owner) => regExpCharge ??= owner.Charge;

    /// <summary>The text the <c>source</c> accessor reports.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=BF4050
    // Broiler-Human:        PENDING
    private static string RegExpSource(JsEngine engine, string source) =>
        RegexEscaper.EscapePattern(source, StringLengthCeiling, null, out var escaped) == RegexStatus.Success
            ? escaped!
            : throw engine.Error("RangeError", "Invalid string length");

    /// <summary><c>RegExp.escape</c>'s text, charged for what is read and what is written.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=2DCDBA
    // Broiler-Human:        PENDING
    private static string RegExpEscaped(JsEngine engine, string text)
    {
        StringCharge(engine, text.Length);

        if (RegExpText.Escaper.EscapeString(text, StringLengthCeiling, null, out var escaped) != RegexStatus.Success)
        {
            throw engine.Error("RangeError", "Invalid string length");
        }

        StringCharge(engine, escaped!.Length);
        return escaped;
    }

    /// <summary>The library's text helper that reads the Unicode tables, made at its first use.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=77A5BE
    // Broiler-Human:        PENDING
    private static class RegExpText
    {
        /// <summary>The escaper of <c>RegExp.escape</c>, which is immutable.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=3572E4
        // Broiler-Human:        PENDING
        internal static readonly RegexEscaper Escaper = new(JsUnicode.Provider);
    }

    /// <summary>One match: the offsets of the whole and of each group, in code units.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=D6A87E
    // Broiler-Human:        PENDING
    private sealed class RegExpMatch
    {
        /// <summary>Creates a match over the slots the library wrote, which become this match's own.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=CA9E83
        // Broiler-Human:        PENDING
        internal RegExpMatch(int[] slots) => Slots = slots;

        /// <summary>The start and end of each group, group 0 first; -1 for one that did not participate.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=BCE904
        // Broiler-Human:        PENDING
        internal int[] Slots { get; }

        /// <summary>Where the match starts.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=37BB99
        // Broiler-Human:        PENDING
        internal int Index => Slots[0];

        /// <summary>The position just past the match.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=7F99A3
        // Broiler-Human:        PENDING
        internal int End => Slots[1];

        /// <summary>How many units the match takes.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=3E0BE0
        // Broiler-Human:        PENDING
        internal int Length => Slots[1] - Slots[0];

        /// <summary>How many capturing groups the pattern has.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=FF02DF
        // Broiler-Human:        PENDING
        internal int CaptureCount => (Slots.Length / 2) - 1;

        /// <summary>Whether a group took part.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=CD8A43
        // Broiler-Human:        PENDING
        internal bool Participated(int group) => Slots[group * 2] >= 0;

        /// <summary>Where a group starts.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=26AD72
        // Broiler-Human:        PENDING
        internal int StartOf(int group) => Slots[group * 2];

        /// <summary>Where a group ends.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=C3187A
        // Broiler-Human:        PENDING
        internal int EndOf(int group) => Slots[(group * 2) + 1];

        /// <summary>The text a group took.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=56BB3A
        // Broiler-Human:        PENDING
        internal string TextOf(string input, int group) => input[StartOf(group)..EndOf(group)];
    }
}
