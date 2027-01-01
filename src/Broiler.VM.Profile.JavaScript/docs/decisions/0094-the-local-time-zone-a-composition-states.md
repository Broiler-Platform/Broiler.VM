<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# JSD-0094 - The local time zone a composition states

**Status:** Proposed 2027-01-01, on the owner's request of that day; implementation in the tree. Nothing here has been reviewed.

**What it answers.** [JSD-0053](0053-time-zone-data-and-temporal-admission.md) section 7 left local time at UTC, because "the host's zone is a host capability no composition has asked for". One asks now: a browser runs its pages on this profile, and a page's `new Date().getHours()` has to be
the hour on its reader's wall.

## 1. What is decided

1. **`JsComposition.TimeZone` states the zone**: a name of the IANA Time Zone Database, as `Europe/Berlin`; an offset, as `+05:30`; or nothing, which is UTC as before. Every door that takes no composition stays at UTC.
2. **The profile never asks the machine.** Which zone that is in, the embedder finds out and says. [SJL-D-19](../../../../docs/javascript-shared-libraries/decisions.md#sjl-d-19) has every engine supply its own policy, and this one's stays what it was: what a program answers, and what a
   measurement says, does not depend on where it ran unless somebody says it shall. What a machine tells a guest about itself is the embedder's to decide as well: a zone is one of the things a visitor is recognised by.
3. **One zone answers everything that asks for the local one**: `Date`'s getters, setters, constructor, parsing and renderings, a format of `Intl` given no zone, and `Temporal.Now`. It holds in every realm of an instance and for as long as the instance lives.
4. **Its rules are the Intl data's**, the tables `Intl` and `Temporal` read already. So a date's fields and the same date formatted cannot disagree, a zone answers the same on every machine, and a build without the system's own zone data loses nothing. A name therefore needs `IntlData`; UTC
   and an offset need none.
5. **A zone this composition does not know is refused when the descriptor is made**, as a surface without its data is, by an `ArgumentException` that names it. There is no falling back to UTC: an hour that is silently wrong is the defect this record repairs. An embedder that passes on what its
   system says has to expect the refusal, because the system's list of zones may be newer, and then states the offset.
6. **It is named by its primary identifier**, as ECMA-262's SystemTimeZoneIdentifier asks: stated as `Asia/Calcutta`, `resolvedOptions().timeZone` says `Asia/Kolkata`; any name of UTC says `UTC`.
7. **The name `toString` writes in parentheses is the one `Intl` writes** for the same instant, long and in the default locale: `GMT+0100 (Central European Standard Time)`. ECMA-262 leaves the text to the implementation and allows none; pages read it.

## 2. What is not decided here

**The default locale stays `en-US`.** It is the other half of what a browser's reader brings along, nobody has asked for it, and it asks for more than an option: the data holds English and German.

## 3. What was refused

- **The machine's zone as a default, or a switch that says "the machine's"**: either would put `TimeZoneInfo` into the profile, and with it another opinion about every zone's rules.
- **A provider object handed over by the embedder**, as the shared library takes one. `Intl` and `Temporal` need an identifier and the rules behind it and not an offset alone, and the library's type would have become part of this profile's public surface.
- **A zone that can change while an instance runs, or differ between its realms.** A program that read two fields of one date in two zones would have a date that never was. An embedder whose machine moves states the new zone for the next instance it makes.

## 4. What it costs

**No fuel.** A program is charged the same in every zone, but for the text it formats: finding an offset is a bounded search, as the calendar's arithmetic is, and that has never been charged.

**The rules are read half a year at a time and remembered**, sixty-four such stretches to a zone. Past the last year the tables list, a zone goes on by its recurring rules, and working those out took 0.9 microseconds and 592 bytes for each field of each date; what is remembered answers in the
time the arithmetic takes. `toString` takes some ten microseconds, where it took one under UTC, for the zone's name.

**The tables are decoded once for each data object** and no longer once for each descriptor. An embedder whose realms each have their own host surface makes a descriptor for each, and looking a name up would have read the zones' tables again every time, half a millisecond and 430 kilobytes.
[`IJsIntlData`](../../../Broiler.VM.Profile.JavaScript.Format/JsIntlData.cs) has always promised the same bytes for the life of a process.

## 5. What holds it

- [`src/tests/cldr/localtime`](../../../tests/cldr/localtime/README.md): every member of `Date` that depends on local time, in twelve zones, against Node's answers over the same release of the database. On the day this was written the same questions were asked at more instants and more
  changes in all 445 primary zones, and no time differed.
- The slice compiler's `intl/z1/...`: that `Date`, `Intl` and `Temporal` have one zone between them, and what is refused. The command line's `--host-surface`: that the zone arrives in each of the three forms.
- test262's `Date`, `Intl.DateTimeFormat` and `Temporal` programs, which are written to pass in any zone, gave the same verdicts under `Europe/Berlin` as under UTC.

## 6. What would show this to be wrong

A date whose fields, text and format disagree in one realm; an instant at which the tables' zone and Node's of the same release differ; or a program without a stated zone whose answer depends on the machine it runs on.
