// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   17
// Annotated:        17/17
// Exempt:           8
// Human-reviewed:   0/17
// IP risk:          Low
// Security risk:    Medium
// Criteria:         3/0
// Resource impact:  1/10 max
// Unverified:       17
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Broiler.ECMAScript.Intl;
using Broiler.ECMAScript.Time;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>
/// The time zone a composition states as its realms' local time, UTC where it states none (JSD-0094):
/// ECMA-262's "host environment's current time zone".
/// </summary>
/// <remarks>
/// <para>
/// <b>One zone answers everything that asks for the local one</b>: <c>Date</c>'s local members, the zone an
/// <c>Intl.DateTimeFormat</c> takes where its options name none, and <c>Temporal.Now</c>. An instance has one for
/// its whole life, in every realm it makes.
/// </para>
/// <para>
/// <b>A named zone's rules are the Intl data's and never the machine's</b>, the tables <c>Intl</c> and <c>Temporal</c>
/// read their zones from. So <c>date.getHours()</c> and the same date formatted cannot disagree, and a program
/// answers the same under one zone wherever it runs. The profile reads no zone of the machine it is on: which zone
/// that is, the embedder says.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=C0EF99
// Broiler-Falsified-If: a realm answers in another zone than its composition stated, or in the machine's where it stated none
// Broiler-Human:        PENDING
internal sealed class JsLocalTimeZone : ILocalTimeProvider
{
    /// <summary>Seconds in a stretch, as a power of two: 2^24, a little over half a year.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5FAE77
    // Broiler-Human:        PENDING
    private const int StretchBits = 24;

    /// <summary>How many stretches are kept: the offsets of some thirty years around the dates a program works with.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=B438E7
    // Broiler-Human:        PENDING
    private const int Stretches = 64;

    /// <summary>
    /// Beyond every instant a Date holds, in seconds. ECMA-262's <c>UTC</c> is asked for any finite Number, and
    /// whichever offset one past the range is given, the time is clipped away afterwards.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=56E0BE
    // Broiler-Human:        PENDING
    private const double Furthest = 9e12;

    /// <summary>No zone but those that need no table: what an offset is read against where there is no data.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=217213
    // Broiler-Human:        PENDING
    private static readonly TimeZoneDatabase NoZones = new("none", [0], default, default);

    private readonly ITimeZoneRules? rules;
    private readonly double fixedOffset;
    private readonly string? fixedName;
    private readonly Lazy<DateTimeFormatter?>? names;
    private readonly Stretch?[] stretches = [];

    /// <summary>UTC, or an offset.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=EA195B
    // Broiler-Human:        PENDING
    private JsLocalTimeZone(ResolvedTimeZone zone, string name)
    {
        Resolved = zone;
        fixedOffset = zone.OffsetMinutes * 60_000d;
        fixedName = name;
    }

    /// <summary>A zone with rules of its own.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=BD01F5
    // Broiler-Human:        PENDING
    private JsLocalTimeZone(ResolvedTimeZone zone, ITimeZoneRules zoneRules, JsIntlTables tables)
    {
        Resolved = zone;
        rules = zoneRules;
        stretches = new Stretch?[Stretches];
        names = new(() => tables.HasDates ? LongNames(tables, zone) : null, LazyThreadSafetyMode.PublicationOnly);
    }

    /// <summary>UTC, where local time is the time value itself.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=729CBE
    // Broiler-Human:        PENDING
    internal static JsLocalTimeZone Utc { get; } = new(ResolvedTimeZone.Utc, "Coordinated Universal Time");

    /// <summary>
    /// The zone as the Intl library takes one. Its identifier is the primary one, or an offset as <c>+05:30</c>:
    /// what ECMA-262's SystemTimeZoneIdentifier answers.
    /// </summary>
    // Broiler-AI:           Origin=AI; Spec=ECMA-262 s21.4.1.24; IP=Low; Security=Low; Resources=0; Fingerprint=98D988
    // Broiler-Human:        PENDING
    internal ResolvedTimeZone Resolved { get; }

    /// <summary>The zone <paramref name="timeZone"/> names, or an <see cref="ArgumentException"/> that says why it names none.</summary>
    /// <param name="timeZone">An IANA name, an offset as <c>+05:30</c>, or nothing for UTC.</param>
    /// <param name="tables">The tables of the composition's data, which a name other than UTC's is looked up in, or nothing.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=1DAEB3
    // Broiler-Falsified-If: a name the data does not hold is taken, for UTC or for another zone
    // Broiler-Human:        PENDING
    internal static JsLocalTimeZone Of(string? timeZone, JsIntlTables? tables)
    {
        // .NET CALLS A MACHINE'S ZONE Etc/UTC where its clock runs by UTC, so that name has to do without data too.
        if (timeZone is null || timeZone.Equals("UTC", StringComparison.OrdinalIgnoreCase) || timeZone.Equals("Etc/UTC", StringComparison.OrdinalIgnoreCase))
        {
            return Utc;
        }

        // AN OFFSET IS READ WITHOUT ASKING THE DATA, which may be there for something else and hold no zones.
        var status = ResolvedTimeZone.Resolve(timeZone, NoZones, out var zone);

        if (status == IntlStatus.InvalidTimeZone && tables is { HasTimeZones: true })
        {
            status = ResolvedTimeZone.Resolve(timeZone, tables.TimeZones, out zone);

            if (status == IntlStatus.Completed)
            {
                status = ResolvedTimeZone.Resolve(zone!.PrimaryIdentifier, tables.TimeZones, out zone);
            }
        }

        if (status != IntlStatus.Completed)
        {
            throw new ArgumentException(
                $"`{timeZone}` is no time zone this composition knows. {nameof(JsComposition)}.{nameof(JsComposition.TimeZone)} is UTC, an offset such as +05:30, or a " +
                $"name of the IANA Time Zone Database that {nameof(JsComposition.IntlData)} holds.");
        }

        // A NAME OF UTC'S IS UTC, and a zone that is one offset for ever needs no rules: Etc/GMT-5 is +05:00.
        return zone!.Kind switch
        {
            TimeZoneKind.Utc => Utc,
            TimeZoneKind.Gmt => new(zone, "Greenwich Mean Time"),
            TimeZoneKind.Offset => new(zone, OffsetName(zone.OffsetMinutes * 60)),
            _ => new(zone, zone.Rules!, tables!),
        };
    }

    /// <summary>ECMA-262's <c>LocalTime</c> of a time value.</summary>
    // Broiler-AI:           Origin=AI; Spec=ECMA-262 s21.4.1.25; IP=Low; Security=Low; Resources=1; Fingerprint=416EEB
    // Broiler-Human:        PENDING
    internal double LocalTime(double time) => ReferenceEquals(this, Utc) ? time : EcmaLocalTime.LocalTime(time, this);

    /// <summary>
    /// ECMA-262's <c>UTC</c> of a local time, not clipped: an hour the zone skips is read at the offset before it, and
    /// of one it repeats the first is taken.
    /// </summary>
    // Broiler-AI:           Origin=AI; Spec=ECMA-262 s21.4.1.26; IP=Low; Security=Low; Resources=1; Fingerprint=6ADF21
    // Broiler-Human:        PENDING
    internal double UtcOf(double local) => ReferenceEquals(this, Utc) ? local : EcmaLocalTime.Utc(local, this);

    /// <inheritdoc/>
    /// <remarks>
    /// <b>The rules are read a stretch at a time.</b> A program reads a date's fields one after another, each of them
    /// needs the offset, and past the last year the tables list each question works the zone's recurring rules out
    /// anew. What a stretch answered never changes, so threads that meet over one may both read it and either's is
    /// kept.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=6EF6CC
    // Broiler-Falsified-If: an offset is another than the rules give for that instant, whatever was asked before and by whichever thread
    // Broiler-Human:        PENDING
    public double GetOffsetMilliseconds(double epochMilliseconds)
    {
        if (rules is null)
        {
            return fixedOffset;
        }

        var seconds = (long)Math.Floor(Math.Clamp(epochMilliseconds / 1000, -Furthest, Furthest));
        var number = seconds >> StretchBits;
        ref var kept = ref stretches[number & (Stretches - 1)];

        if (Volatile.Read(ref kept) is not { } stretch || stretch.Number != number)
        {
            stretch = Read(rules, number);
            Volatile.Write(ref kept, stretch);
        }

        return stretch.OffsetAt(seconds);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The long name <c>Intl.DateTimeFormat</c> writes for the zone at that time in the default locale, as in
    /// <c>GMT+0100 (Central European Standard Time)</c>, and where there is none, the offset as it writes one. Pages
    /// read the text between the parentheses, so an empty one would be an answer they do not expect.
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=ECMA-262 s21.4.4.41.3; IP=Low; Security=Low; Resources=1; Fingerprint=0ED018
    // Broiler-Human:        PENDING
    public string? GetName(double epochMilliseconds)
    {
        if (names is null)
        {
            return fixedName;
        }

        foreach (var part in names.Value?.FormatToParts(epochMilliseconds) ?? [])
        {
            if (part is { Type: "timeZoneName", Value.Length: > 0 })
            {
                return part.Value;
            }
        }

        // DATA WITHOUT A LANGUAGE'S DATES has the zone's rules and no name for it.
        return OffsetName((int)(GetOffsetMilliseconds(epochMilliseconds) / 1000));
    }

    /// <summary>An offset in CLDR's localized GMT format: <c>GMT+05:30</c>, <c>GMT-00:44:30</c>, and <c>GMT</c> for none.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9CCD0E
    // Broiler-Human:        PENDING
    private static string OffsetName(int seconds)
    {
        var offset = TimeSpan.FromSeconds(Math.Abs(seconds));
        return seconds == 0 ? "GMT"
            : (seconds < 0 ? "GMT-" : "GMT+") + offset.ToString(offset.Seconds == 0 ? @"hh\:mm" : @"hh\:mm\:ss", CultureInfo.InvariantCulture);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=0178F6
    // Broiler-Human:        PENDING
    private static Stretch Read(ITimeZoneRules rules, long number)
    {
        var first = number << StretchBits;
        var last = first + (1L << StretchBits) - 1;
        var changes = new List<(long, double)>();

        for (var at = rules.NextTransition(first, last, daylightFlag: false); at is { } change; at = rules.NextTransition(change, last, daylightFlag: false))
        {
            changes.Add((change, rules.OffsetSecondsAt(change) * 1000d));
        }

        return new(number, rules.OffsetSecondsAt(first) * 1000d, [.. changes]);
    }

    /// <summary>The default locale's format that writes a zone's long name, among the parts it writes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=A2B1D9
    // Broiler-Human:        PENDING
    private static DateTimeFormatter LongNames(JsIntlTables tables, ResolvedTimeZone zone)
    {
        var match = LocaleNegotiation.MatchLocale(tables.AvailableLocales, [], JsRealm.DefaultLocale);
        var locale = LocaleNegotiation.ResolveLocale(
            match,
            [
                new RelevantKey("ca", DateTimeFormat.CalendarKeyValues),
                new RelevantKey("hc", DateTimeFormat.HourCycleKeyValues),
                new RelevantKey("nu", DateTimeFormat.NumberingSystemKeyValues(tables.FormatData, match.Locale)),
            ],
            tables.LocaleData);

        var status = DateTimeFormat.Create(
            tables.DateTimeData,
            locale,
            new DateTimeFormatOptions { TimeZone = zone, Components = new DateTimeComponents { TimeZoneName = "long" } },
            out var format);

        return status == IntlStatus.Completed
            ? format!.Formatter
            : throw new InvalidOperationException("The shared date-time format answered " + status + " for a time zone's name, which needs no option it refuses.");
    }

    /// <summary>The offsets of one stretch: the one it begins with, and each change in it with the offset from there on.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=EE373C
    // Broiler-Human:        PENDING
    private sealed class Stretch(long number, double first, (long At, double Offset)[] changes)
    {
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=23B7FB
        // Broiler-Human:        PENDING
        internal long Number { get; } = number;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=260D3A
        // Broiler-Human:        PENDING
        internal double OffsetAt(long seconds)
        {
            var offset = first;

            foreach (var change in changes)
            {
                if (seconds < change.At)
                {
                    break;
                }

                offset = change.Offset;
            }

            return offset;
        }
    }
}
