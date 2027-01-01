// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   9
// Annotated:        9/9
// Exempt:           3
// Human-reviewed:   0/9
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       9
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.JavaScript;

using System;
using System.Globalization;

/// <summary>
/// The legacy static properties of <c>RegExp</c>, as the proposal "Legacy RegExp features in JavaScript" has them
/// (JSD-0095): <c>input</c>, <c>lastMatch</c>, <c>lastParen</c>, <c>leftContext</c>, <c>rightContext</c>, their short names
/// <c>$_</c>, <c>$&amp;</c>, <c>$+</c>, <c>$`</c> and <c>$'</c>, and <c>$1</c> to <c>$9</c>.
/// </summary>
/// <remarks>
/// <para>
/// <b>A match leaves behind what it has, and nothing is made of it until somebody asks.</b> The properties are pieces
/// of one text, and nearly every page reads none of them. So a successful match stores two references,
/// to the text and to the offsets the match already holds, and the getter that is called cuts its one piece. No fuel is
/// charged for storing them, and a getter charges the units of its piece.
/// </para>
/// <para>
/// <b>What a realm answers from is its own.</b> A RegExp of another realm matched by this one's <c>exec</c> leaves nothing
/// here, and a match of a subclass's instance makes every one of the properties throw until the next match of a RegExp
/// that <c>%RegExp%</c> made, for a subclass may have another idea of what a match is.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=60DD8D
// Broiler-Human:        PENDING
internal sealed partial class JsRealm
{
    /// <summary>What stands for a match before there has been one: every property is the empty text.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6B851E
    // Broiler-Human:        PENDING
    private static readonly RegExpMatch RegExpNothingYet = new([0, 0]);

    /// <summary>The text the last match was made in.</summary>
    private string regExpMatched = string.Empty;

    /// <summary>The last match, or null where a subclass's instance made it and the properties have no value.</summary>
    private RegExpMatch? regExpLast = RegExpNothingYet;

    /// <summary>What a program assigned to <c>RegExp.input</c> since the last match, or null where it assigned nothing.</summary>
    private string? regExpInput;

    /// <summary>The proposal's <c>UpdateLegacyRegExpStaticProperties</c>, and <c>Invalidate…</c> for a subclass's instance.</summary>
    /// <remarks>Every successful RegExpBuiltinExec ends here, and the walk <c>split</c> makes in its place. It runs no guest code.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D06555
    // Broiler-Human:        PENDING
    private void RegExpRemember(RegExpObject target, string input, RegExpMatch match)
    {
        if (!ReferenceEquals(target.Matcher.Realm, this))
        {
            return;
        }

        regExpInput = null;
        regExpLast = target.LegacyFeatures ? match : null;
        regExpMatched = target.LegacyFeatures ? input : string.Empty;
    }

    /// <summary>Puts the properties on <c>%RegExp%</c>: accessors a program may delete, of which <c>input</c> alone can be assigned.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=23FCBB
    // Broiler-Human:        PENDING
    private void SetupRegExpLegacy(JsNativeFunction constructor)
    {
        foreach (var name in (ReadOnlySpan<string>)["input", "$_"])
        {
            Define(
                name,
                (engine, thisValue, arguments) => RegExpLegacyInput(engine, thisValue, name),
                Native("set " + name, 1, (engine, thisValue, arguments) =>
                {
                    RegExpLegacyReceiver(engine, thisValue, name);
                    regExpInput = engine.ToStringValue(ArgOfRegExp(arguments, 0));
                    return JsValue.Undefined;
                }));
        }

        Piece("lastMatch", static match => (match.Index, match.End));
        Piece("$&", static match => (match.Index, match.End));
        Piece("lastParen", static match => RegExpLegacyGroup(match, match.CaptureCount));
        Piece("$+", static match => RegExpLegacyGroup(match, match.CaptureCount));
        Piece("leftContext", static match => (0, match.Index));
        Piece("$`", static match => (0, match.Index));
        Piece("rightContext", static match => (match.End, -1));
        Piece("$'", static match => (match.End, -1));

        for (var number = 1; number <= 9; number++)
        {
            var group = number;
            Piece("$" + number.ToString(CultureInfo.InvariantCulture), match => RegExpLegacyGroup(match, group));
        }

        void Piece(string name, Func<RegExpMatch, (int Start, int End)> where) =>
            Define(name, (engine, thisValue, arguments) => RegExpLegacyPiece(engine, thisValue, name, where), null);

        void Define(string name, JsNativeBody getter, JsObject? setter) =>
            constructor.SetOwnProperty(name, JsProperty.Accessor(Native("get " + name, 0, getter), setter, JsPropertyAttributes.Configurable));
    }

    /// <summary>Where a group lies, or nowhere for one the pattern has not, or that took no part.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=65B387
    // Broiler-Human:        PENDING
    private static (int Start, int End) RegExpLegacyGroup(RegExpMatch match, int group) =>
        group >= 1 && group <= match.CaptureCount && match.Participated(group) ? (match.StartOf(group), match.EndOf(group)) : (0, 0);

    /// <summary><c>RegExp.input</c>: the text of the last match, or what was assigned since.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E98E79
    // Broiler-Human:        PENDING
    private JsValue RegExpLegacyInput(JsEngine engine, JsValue receiver, string name)
    {
        RegExpLegacyReceiver(engine, receiver, name);
        return JsValue.String(regExpInput ?? (regExpLast is null ? throw RegExpLegacyNothing(engine, name) : regExpMatched));
    }

    /// <summary>One of the other properties: a piece of the text of the last match, whose end is -1 for the text's own.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=E56523
    // Broiler-Human:        PENDING
    private JsValue RegExpLegacyPiece(JsEngine engine, JsValue receiver, string name, Func<RegExpMatch, (int Start, int End)> where)
    {
        RegExpLegacyReceiver(engine, receiver, name);
        var (start, end) = where(regExpLast ?? throw RegExpLegacyNothing(engine, name));
        end = end < 0 ? regExpMatched.Length : end;
        StringCharge(engine, end - start);
        return JsValue.String(regExpMatched[start..end]);
    }

    /// <summary>The properties answer for <c>%RegExp%</c> alone, so that a subclass does not seem to inherit them.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=1C5FE4
    // Broiler-Human:        PENDING
    private void RegExpLegacyReceiver(JsEngine engine, JsValue receiver, string name)
    {
        if (!ReferenceEquals(receiver.AsObjectOrNull(), regExpFunction))
        {
            throw engine.Error("TypeError", "RegExp." + name + " is read and assigned on RegExp itself alone");
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=CE409C
    // Broiler-Human:        PENDING
    private static Exception RegExpLegacyNothing(JsEngine engine, string name) =>
        engine.Error("TypeError", "RegExp." + name + " has no value after a match of a subclass's RegExp");
}
