<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# JSD-0095 - Dates are written with plain spaces

**Status:** Proposed 2027-01-01, on the owner's request of that day; implemented in the shared Intl library, and here since this family admitted its `0.1.0-preview.18` the same day ([JSC-369](../roadmap.corrections.md#jsc-369)). Nothing here has been reviewed by a human.

**What it answers.** `new Date(0).toLocaleTimeString('en-US')` was `12:00:00` U+202F `AM` here, and a range of dates had U+2009 on both sides of its dash. That is what CLDR's patterns have since release 42. Browsers write U+0020 for both, because pages that split a time at its space, or match it with a regular
expression, broke when the characters came.

## 1. What is decided

1. **Everything `Intl.DateTimeFormat` and `Date.prototype.toLocale*String` write has U+0020 where CLDR has U+202F or U+2009**: `format`, `formatToParts`, `formatRange`, `formatRangeToParts`, and the `toLocaleString` of Temporal's types, which formats through them. In every locale, and in a name as in a pattern.
2. **The four agree.** A string is the concatenation of its parts, as ECMA-402 has it (11.5.7 FormatDateTime, 11.5.10 FormatDateTimeRange).
3. **Nothing else moves.** U+00A0 stays in a date, and a number keeps its spaces: French and German grouping, a unit, a currency. Browsers keep those.
4. **The shared library does it**, once for both engines. Where: [`DateTimeFormatter`](https://github.com/Broiler-Platform/Broiler.ECMAScript/blob/main/Broiler.ECMAScript/Broiler.ECMAScript.Intl/DateTimeFormatter.cs) cuts a text into parts in one place, which all four functions pass. This profile's adapter does not change.

ECMA-402 leaves the text to the implementation, so this is no correction toward it. It is a choice of whom to agree with.

## 2. What it takes back

**[JSD-0045](0045-intl-datetimeformat.md) section 6** kept ICU's U+202F in the string because Node's `formatToParts` had it, and the string is the parts' concatenation. The second half still holds. The first was true of Node 22, whose V8 replaced the character in the string alone.

**The owner's ruling of 2026-11-09, "Follow CLDR, dated ruling"**, recorded under decision D21 of [JSD-0082](0082-locale-data-and-the-intl-algorithms-move-to-the-shared-libraries.md), for these two characters. Its alternative not taken was "Plain space like V8", and that is what holds now. The ruling had given up test262's
`intl402/DateTimeFormat/prototype/format/numbering-system.js` for Broiler.JS, which asks for the plain space. Everything else CLDR writes is still followed.

**Decision D17 (b) of JSD-0082**, by which a date-time vector carried U+202F. Since corpus revision 50 it carries U+0020.

## 3. What the references answer

Measured on 2027-01-01, over 94 locales and 77 sets of options:

| | U+202F | U+2009 |
|---|---|---|
| Node 22.22.0 (ICU 77.1), whose answers the datasets here retain | kept in parts, replaced in a string | kept |
| Node 26.12.0 (ICU 78.3), the vectors' reference | replaced | kept |
| Chromium 159 | replaced | replaced |

So no Node answers as a browser does, and taking the datasets again with a newer one would not have made them agree: under Node 26.12.0, 354 of the 1,430 lines of `dates` differ, 299 of them in U+2009 alone.

## 4. What was refused

- **Replacing in this profile's adapter.** Broiler.JS would need the same lines, and two engines would have two places to forget one of the four functions.
- **Replacing in the patterns, or in the data.** Names have U+202F as well: Spanish `p.` U+202F `m.` is one. The data is CLDR's and is compared with CLDR byte for byte, and the pattern a format reports its fields from stays what CLDR wrote.
- **An option.** Nobody has asked for the other characters, and a page cannot tell which it would get.
- **Listing the lines in the datasets.** Against Node 22 each of 649 lines of `dates` would differ for this one reason, where 336 did before. The checks replace the two characters in the reference's line and in nothing else, so the files name only what differs for another reason.

## 5. What holds it

- **The retained datasets** [`dates`](../../../tests/cldr/dates/README.md), [`temporal/intl`](../../../tests/temporal/intl/README.md), [`temporal/zone-names`](../../../tests/temporal/zone-names/README.md), [`temporal/calendars-intl`](../../../tests/temporal/calendars-intl/README.md) and [`localtime`](../../../tests/cldr/localtime/README.md): the profile's answer is compared as it stands, in all four functions, so either character in it fails the check. The
  groups of `divergences.txt` that named U+202F are gone: 336, 74 and 17 lines.
- **Corpus revision 50**: 221 vectors of `intl/date-times` moved, and no vector of a number did. Chromium 159 gives 75 of the 77 new expected values; the other two are for locales it has no data for.
- **The library's own tests**: every locale of the data, every style, in the four functions; and that U+00A0 and the patterns stay.

## 6. What would show this to be wrong

A browser that writes either character in a date again; or a page that needs the two told apart from a plain space.
