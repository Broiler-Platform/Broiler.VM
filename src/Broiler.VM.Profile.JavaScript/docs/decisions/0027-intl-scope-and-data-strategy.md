<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# JSD-0027 — Intl stays deferred, what the locale-named methods answer instead, and the data an Intl would need

**Status:** Proposed. 2026-09-21. **Two halves with different standing.** The deferral itself is
[JSD-0002](0002-feature-manifest-allocation.md)'s, restated here with the consumer limitation it
never wrote down; the record of what the locale-named methods answer is a measured fact of the
tree at `484f389`. **The data strategy in section 5 and the slice plan in section 7 are
recommendations, owner decision pending** — nothing in this record approves a dependency, a
licence or a package-size budget. Nothing here has been read by a human.

**Amendment, 2026-09-21 (VM-FIX-B, follow-up N1; local validation, not accepted).** Sections 1
and 2 record the tree at `484f389`, and their two `toLocaleString` rows describe that tree, not the
current one. `Array.prototype.toLocaleString` is now an own method (`length` 0) running the
ECMA-262 algorithm of section 2: each non-nullish element's `toLocaleString` is invoked with no
arguments, a non-callable one throws `TypeError`, the results are joined with `","`, and each
element is metered. `%TypedArray%.prototype.toLocaleString` runs the same algorithm and throws
`TypeError` for a non-callable method instead of falling back to `ToString`, and the
`JsRealm.Binary.cs` remark is corrected. N1's acceptance in section 7 is met except for one test:
`TypedArray/prototype/toLocaleString/detached-buffer.js` still fails, because this profile's
`$262.detachArrayBuffer` refuses (no `ArrayBuffer` can be detached here), which predates N1 and is
not a `toLocaleString` defect. N1 is therefore not complete until that test passes or this record
excludes it by name. The retained focused cases are cases 30-39 of the differential probe
`src/tests/differential/the-reference-key-and-exponent-edges.js`. The consumer limitation in
section 6 no longer lists the `Array.prototype.toLocaleString` defect.

**Amendment, 2026-10-03 (slices N2 and N3; local validation, not accepted).** `SpecialCasing.txt`
is archived beside the UCD files JSD-0031 pinned, and `toUpperCase`, `toLowerCase` and the two
`toLocale…Case` methods are the Unicode Default Case Conversion over generated tables, with
`Final_Sigma`: `'ß'.toUpperCase()` is `"SS"`, `'ΑΣ'.toLowerCase()` is `"ας"`, and no answer depends on
the host's Unicode version. `localeCompare` is ordinal over the canonical decompositions, so
`'\u00e4'.localeCompare('a\u0308')` is `0`. The consumer limitation in section 6 loses both entries of
its known-defects sentence; the rest of it stands. Language-sensitive casing stays out, as section 6
says. Corrections entry [JSC-242](../roadmap.corrections.md#jsc-242).

**Owner:** MaiRat. **Co-signer:** none. **Both roles are held by one person**, and this record
does not claim the co-signature is independent — there is no second signature to claim it of.

**Milestone:** none advanced. Card D01 of the JSeal VM feature plan asks for this decision;
`broiler.javascript.intl` stays an allocated, unminted manifest identity.

**Context.** JSD-0002 allocated `broiler.javascript.intl` and deferred it "until it has a run".
The wide manifest ([JSD-0021](0021-the-wide-bring-up-manifest-and-format-version-2.md)) meanwhile
ships every ECMA-262 method whose name contains *locale*, each with some fallback. Nobody had
written down what those fallbacks answer, which of them the language permits, or what data an
implementation of ECMA-402 would stand on. The [parity roadmap](../roadmap.parity.md) carries one
paragraph on it, and one clause of that paragraph is not quite what the tree does (section 2).

---

## 1. What the locale-named methods answer today

Probed with the end-user host built from this tree
(`Broiler.VM.Composition.JavaScript.Cli --quiet`, wide manifest, the composition's own
`InvariantGlobalization=true`), and contrasted with Node 24.17 (V8 with full ICU, run on a machine
whose locale is `de-DE` and whose zone is `Europe/Berlin`) only to show where a locale would
change the answer. `d` is `new Date(Date.UTC(2020, 0, 2, 3, 4, 5))`.

| Method | Where | This profile answers | Node, for contrast |
|---|---|---|---|
| `typeof Intl`, `'Intl' in globalThis` | [`docs/realm/globals.txt`](../realm/globals.txt), absent-globals block of the [status ledger](../roadmap.status.md) | `"undefined"`, `false`; `Intl.Collator` is a `ReferenceError` | `"object"`, `true` |
| `Number.prototype.toLocaleString` | `JsRealm.Number.cs` — the body is `JsNumberFormat.ToJsString` | **exactly `toString`**: `1234567.891` → `"1234567.891"`, `1e21` → `"1e+21"`, `-0` → `"0"`, `1e-7` → `"1e-7"` | `"1.234.567,891"`, `"1.000.000…"`, `"-0"`, `"0"` |
| `String.prototype.localeCompare` | `JsRealm.String.cs` — `Math.Sign(string.CompareOrdinal(…))` | **ordinal over UTF-16 code units, then sign**: `'a'` vs `'B'` → `1`; `['b','a','ä','Z']` sorts to `Z a b ä` | `-1`; `a ä b Z` |
| `String.prototype.toLocaleUpperCase`, `toLocaleLowerCase` | `JsRealm.String.cs` — the same `StringChangeCase` as `toUpperCase`/`toLowerCase` | **exactly the non-locale forms**: `'i'.toLocaleUpperCase('tr')` → `"I"` | `"İ"` |
| `Date.prototype.toLocaleString` | `JsRealm.Date.cs` — `DateToFullText` | **exactly `toString`**: `"Thu Jan 02 2020 03:04:05 GMT+0000 (Coordinated Universal Time)"`; an invalid date (`new Date(NaN)`) answers `"Invalid Date"` (`DateInvalidText`), as do the two methods below | `"2.1.2020, 04:04:05"`; `"Invalid Date"` for all three |
| `Date.prototype.toLocaleDateString` | `JsRealm.Date.cs` — `DateToCalendarText` | **exactly `toDateString`**: `"Thu Jan 02 2020"` | `"2.1.2020"` |
| `Date.prototype.toLocaleTimeString` | `JsRealm.Date.cs` — clock text plus the fixed zone tail | **exactly `toTimeString`**: `"03:04:05 GMT+0000 (Coordinated Universal Time)"` | `"04:04:05"` |
| `%TypedArray%.prototype.toLocaleString` | `JsRealm.Binary.cs` | each element's own `toLocaleString`, joined with `,` — so `toString` of each number: `"1234.5,2"`. **When the element's `toLocaleString` is not callable it silently uses `ToString(element)`**: after `Number.prototype.toLocaleString = 5`, or after deleting it and `Object.prototype.toLocaleString`, `new Int8Array([1,2]).toLocaleString()` → `"1,2"` | `"1.234,5,2"`; the non-callable case throws `TypeError` |
| `Array.prototype.toLocaleString` | **no own property**; the name resolves to `Object.prototype.toLocaleString` (`JsRealm.Object.cs`), which calls `this.toString()` | **`join`, not per-element `toLocaleString`**: `[{toLocaleString(){return "L"}, toString(){return "S"}}].toLocaleString()` → `"S"` | `"L"` |
| `Object.prototype.toLocaleString` | `JsRealm.Object.cs` | `this.toString()`, as the specification says | same |
| `BigInt.prototype.toLocaleString` *(added 2026-09-21, card B05)* | `JsRealm.BigInt.cs` — the body is `JsBigInt.ToDecimalString` after `thisBigIntValue` | **exactly `toString()` with no radix**: `12345n` → `"12345"`, `-7n` → `"-7"`; its arguments are ignored and never coerced, and a receiver that is not a BigInt or a BigInt object is a `TypeError` | `"12.345"`, `"-7"` |

`BigInt.prototype.toLocaleString` was not in the table when this record was written, because
`BigInt` was not in the profile (`typeof BigInt` was `"undefined"`). *(Amended 2026-09-21: card B05
admitted it, and it joined the table and the FIXED row of section 6 in the same change, on the
terms section 6 set for it.)*

Four properties hold across the whole table and are what a consumer may rely on:

- **Every locale and options argument is ignored, and none is coerced.** `(1).toLocaleString('not
  a tag!')`, `'a'.localeCompare('b', 'x', {sensitivity: 'base'})` and
  `d.toLocaleString('de-DE', {timeZone: 'Europe/Berlin'})` answer as if the argument were absent,
  where an ECMA-402 engine throws `RangeError` on the first two. A locale object whose `toString`
  records that it ran is never called.
- **The time zone is UTC and cannot be anything else.** `JsRealm.Date.cs` fixes the local zone to
  UTC (`getTimezoneOffset()` is `0`) so that a benchmark does not depend on where it ran. *(Amended
  2027-01-01: a composition can state another, [JSD-0094](0094-the-local-time-zone-a-composition-states.md),
  and it is UTC where none does.)*
- **No host culture reaches a guest answer.** The profile's sources use `System.Globalization`
  only through `CultureInfo.InvariantCulture`, `NumberStyles` and `CharUnicodeInfo` — no
  `CurrentCulture`, no `CompareInfo`, no `TimeZoneInfo.Local`. Every composition project here sets
  `InvariantGlobalization=true` except `Broiler.VM.Composition.JavaScript.Android`, and the profile
  does not rely on the setting: casing through `CultureInfo.InvariantCulture.TextInfo` was probed
  under both ICU and invariant globalization on .NET 10 for the characters in section 2 and
  answered identically. That is a sample, not a proof over the code space.
- **Receivers are still checked.** `Number.prototype.toLocaleString.call('x')` and
  `Date.prototype.toLocaleString.call({})` throw `TypeError`, as they must.

## 2. Which of those answers the language permits without ECMA-402

ECMA-262 (the pinned edition, [`docs/specification/`](../specification/README.md)) specifies each
of these methods twice: once by reference to ECMA-402, and once for "an implementation that does not
include the ECMA-402 API". This profile is the second kind, so the second text governs. Measured
against it:

| Method | Verdict | Why |
|---|---|---|
| `Number.prototype.toLocaleString` | **Permitted** | The text allows returning "the same thing as `toString`" — "permissible, but not encouraged". |
| `Date.prototype.toLocale*String` | **Permitted** | The contents are implementation-defined. |
| Ignoring the reserved arguments everywhere | **Required, and met** | An implementation without ECMA-402 "must not use those parameter positions for anything else". |
| `toLocaleUpperCase` / `toLocaleLowerCase` equal to the plain forms | **Permitted** for the locale half | The difference is intended only "where the rules for that language conflict", and this profile's current locale is the root. |
| **The plain forms those delegate to** | **Not conformant** | `toUpperCase`/`toLowerCase` must apply the Unicode Default Case Conversion including the locale-insensitive `SpecialCasing.txt` mappings. `.NET`'s invariant `TextInfo` is a simple, one-to-one mapping and also omits the Turkic dotted/dotless pair: `'ß'.toUpperCase()` stays `"ß"` (should be `"SS"`), `'ﬀ'.toUpperCase()` stays `"ﬀ"` (`"FF"`), `'ΣΣ'.toLowerCase()` gives `"σσ"` (`"σς"`), `'İ'.toLowerCase()` stays `"İ"` (`"i̇"`). |
| **`localeCompare`** | **Not conformant in one clause** | An ordinal comparison is a consistent total order, which is required, but the method "must recognize and honour canonical equivalence", returning `+0` for canonically equivalent strings. `'ä'.localeCompare('ä')` answers `-1`. |
| **`Array.prototype.toLocaleString`** | **Not conformant** | The method is specified even without ECMA-402 — it invokes each non-nullish element's `toLocaleString` and skips `null`/`undefined`. Inheriting `Object.prototype.toLocaleString` gives `join`, which calls `toString`. |
| **`%TypedArray%.prototype.toLocaleString`** | **Not conformant in one clause** | The method is "the same algorithm as `Array.prototype.toLocaleString`" with `TypedArrayLength` for the length, so each element goes through `Invoke(element, "toLocaleString")`, which throws `TypeError` when the property is not callable. `JsRealm.Binary.cs` instead tests `IsCallable` and falls back to `ToStringValue(element)`. Only a program that removes or overwrites `Number.prototype.toLocaleString` can see it, and no test in the pinned test262 revision exercises that path (the `return-abrupt-*` and `calls-*` tests install callable methods and so take the conformant branch). |

**The four non-conformant rows are not Intl work** and must not wait for it. They are ECMA-262
obligations of exactly the implementation this profile is. They are listed as follow-ups N1-N3 in
section 7 (the two `toLocaleString` rows share N1, since both are the one `Array` algorithm). Two
need Unicode data — full case mapping (N2) and canonical equivalence (N3). Card F07 is choosing
the Unicode data source, but its card scopes the tables to the F08/F09 behaviours (normalization
and regex properties), and F08 explicitly excludes case mapping. N3 needs only what F08 needs
(the decomposition data). **N2 needs more than F07 is asked for**: the case fields of
`UnicodeData.txt` and `SpecialCasing.txt`. That is recorded here as a note for the F07 owner —
extend the table set under the same pin, or N2 will have to open a second data boundary — not as
something F07 already provides.

**Two statements in the tree are inaccurate and are recorded here rather than repaired here.** The
`SetupTypedArrayLaterAdditions` remarks in `JsRealm.Binary.cs` say the typed-array method "does
what this profile's `Array` one does, which is to call each element's own `toLocaleString`" — the
typed-array one does that, the `Array` one does not exist — and say "the realm is built with
globalization invariant", which is a property of the compositions' project files, not of the realm.
The parity roadmap's "`Array.prototype.toLocaleString` does not exist at all" is right about the own
property but a reader would conclude the call throws; it answers `join`'s text.

## 3. What an Intl needs that this profile does not hold

| Need | Data | Who would hold it |
|---|---|---|
| Locale identification, canonicalization, negotiation | BCP 47 / CLDR likely-subtags and alias tables | CLDR |
| `Intl.Collator` and a locale-aware `localeCompare` | The root collation (DUCET as CLDR tailors it) plus per-locale tailorings; normalization for canonical equivalence | CLDR + UCD (normalization overlaps card F07/F08) |
| `Intl.NumberFormat` | Number symbols, decimal/percent/currency patterns, grouping, numbering systems, currency digits | CLDR |
| `Intl.DateTimeFormat` | Calendar names and patterns, skeleton-to-pattern availability, day periods, zone names — **and a time-zone database**, because a `timeZone` option other than UTC needs offsets and transitions | CLDR **and** IANA tzdb |
| Later: PluralRules, RelativeTimeFormat, ListFormat, DisplayNames, Segmenter, DurationFormat, Locale | Plural rules, unit/relative patterns, list patterns, display names, segmentation rules | CLDR + UCD |

**The conformance evidence exists and is already pinned.** The archived test262 revision
(`src/tests/conformance/pins/`) holds 3,324 `.js` files under `test/intl402/`: 65 under
`Collator`, 253 under `NumberFormat`, 248 under `DateTimeFormat`, 66 under `Intl`, 152 under
`Locale`, and 2,006 under `Temporal`. The ECMA-262 fallback tests are separate and small — 13 for
`localeCompare`, 12 for `Array.prototype.toLocaleString` (3 of them need `resizable-arraybuffer`), 39 for
`%TypedArray%.prototype.toLocaleString` (14 of them under `BigInt/`), 54 for the two `toLocale*Case` methods,
4 each for `Number` and the three `Date` methods. Nothing in this repository selects `intl402`
today.

## 4. Data sources considered

The criteria are this profile's existing ones: **the same program answers the same bytes on every
host and publish mode** (roadmap section 6's fixed-or-varying rule), trimming and Native AOT stay
clean, a composition that declines `broiler.javascript.intl` carries none of its cost, and every
dependency is pinned, licensed and reviewable.

| Option | What it would mean | Assessment |
|---|---|---|
| **Host ICU through `System.Globalization`** (`CultureInfo`, `CompareInfo`, `NumberFormatInfo`, `TimeZoneInfo`) | What the seed's Intl does in part — `Broiler.JS`'s `JSIntl.cs` reaches `CultureInfo.GetCultureInfo`, `CompareInfo` and `CultureInfo.CurrentCulture` | **Rejected.** The answer depends on the host's ICU build (on Windows the OS's `icu.dll` — 2,769,976 bytes on the probing machine, versioned with Windows; on Linux the distribution's `libicu`), so the same program answers differently on two hosts and no corpus entry can pin it. Every composition here but the Android one sets `InvariantGlobalization=true`, under which there is no locale data to reach at all. .NET's culture data is also not ECMA-402-shaped (patterns and resolved options differ). |
| **App-local ICU** (a pinned native ICU package loaded instead of the OS one) | One ICU version for every host | **Rejected for now.** Native binaries per runtime identifier, tens of megabytes of data, and a third-party native library to ship and load, which this component does not do today (its only native calls are the operating system's own memory-mapping entry points). It pins a version but not a portable one. |
| **ICU4X or another native CLDR engine** | Modern, data-slicing, CLDR-native | **Rejected for now** for the same native-interop reason; worth re-reading if the core ever admits a native satellite. |
| **`UnicodeCldr.LocaleData` 0.1.0-preview.1** (Broiler.Unicode, commit `5d7136fd`) | The managed CLDR package the seed references. Its assembly is 1,218,560 bytes — 2.8 times this profile's own 432,128-byte assembly | **Candidate input, not accepted.** Managed and dependency-free, Apache-2.0 code over Unicode-licensed data. But it is a preview, self-described as unreviewed generated tables; its public surface covers number symbols, currency, plural rules, list/unit/relative-time patterns, likely subtags, day periods, zone names and two calendars — **no collation data and no date-time skeletons**, which is why the seed falls back to `CultureInfo` for exactly those; it does not publish the CLDR version it was generated from; and it is served from a private package feed. |
| **Profile-owned generated CLDR subset** | A generator in this repository reads a pinned CLDR JSON release and emits compact managed tables, in a separate assembly | **Recommended** (section 5). Deterministic, AOT-clean, versioned by the pin, and sized by the locale list rather than by CLDR. It is also the most work. |
| **Nothing — stay with the fixed fallbacks** | Section 1, with N1-N3 fixed | **Taken until a consumer exists** (section 6). |

## 5. The data strategy an implementation would use — proposed, owner decision pending

1. **No host globalization.** Intl answers come from data this component pins; no
   `CultureInfo`/`CompareInfo`/`TimeZoneInfo` call may influence a guest-visible value. The
   profile's default locale is a fixed tag chosen by the composition (proposed: `en-US`, with `und`
   as the root), never the process culture.
2. **CLDR pinned by release and digest**, the same shape as the language-edition and test262 pins
   ([JSD-0019](0019-the-pinned-language-edition-and-what-two-of-three-actions-buy.md),
   [JSD-0020](0020-the-retained-conformance-suite-pin-and-the-one-it-replaces.md)); the Unicode
   version agrees with the one card F07 pins, so normalization, casing and collation read one UCD.
3. **Generated, checked-in or reproducibly regenerated tables** with no network access at build
   time, in an assembly of their own that only a composition admitting `broiler.javascript.intl`
   references. **A composition that declines the manifest pays zero bytes.**
4. **A locale list, not "all of CLDR".** Proposed first list: `und`, `en`, `en-US`, `de`, `de-DE`
   — enough for the acceptance datasets below and nothing speculative. Every further locale is a
   size line a reviewer can read.
5. **Time zones: UTC and fixed offsets first.** IANA tzdb is a second, separately pinned data set
   and a separate owner decision; until it is taken, `timeZone` accepts `"UTC"` and `±hh:mm`
   offset identifiers and refuses every IANA name with a `RangeError` that names the limitation.
   The profile's own local zone stays UTC regardless. *(Amended 2027-01-01: unless a composition states
   another, [JSD-0094](0094-the-local-time-zone-a-composition-states.md).)*
6. **Every Intl operation is metered and bounded** like the rest of the library — formatting and
   collation charge per input and output unit, and no table lookup allocates proportionally to
   CLDR rather than to the input.

**What the owner has to decide, and what each decision needs:** (a) whether to generate in-tree
from CLDR JSON or to adopt `UnicodeCldr.LocaleData` after it publishes its CLDR version and passes
human review — needs the owner's call on who maintains the generator; (b) acceptance of the Unicode
License v3 for CLDR and UCD data in this repository, with the notice file it requires — a licensing
decision this record cannot take; (c) a size budget for the Intl assembly per shipped locale —
needs a measured prototype of I0 below, not a guess; (d) whether IANA tzdb is ever in scope.

## 6. The decision

- **`Intl` stays deferred.** `broiler.javascript.intl` is not minted, `Intl` stays on the
  absent-globals list, and `typeof Intl === "undefined"` remains the true answer.
- **No empty or partial `Intl` object is installed as a stand-in.** The global appears in the same
  change that ships its first constructor with that constructor's acceptance dataset passing — not
  before, and not as an object carrying only `getCanonicalLocales` so that feature detection
  succeeds. A detection that succeeds on an object that cannot format is worse than a
  `ReferenceError`, because a program takes the Intl path and then fails inside it.
- **The locale-sensitive surface of the wide manifest is FIXED, and this record is its row** in
  the fixed-or-varying list of roadmap section 6: the answers in section 1's table are this
  profile's, independent of host culture, host ICU and host time zone, and a corpus entry may pin
  them — **except** the four rows section 2 marks non-conformant (`Array` and `%TypedArray%`
  `toLocaleString`, the plain case forms and so the `toLocale*Case` ones, and `localeCompare` on
  canonically equivalent strings), which may be pinned only as known failures until N1-N3 land.
- **Methods that arrive later join the same row on the same terms.** When card B05 admits
  `BigInt`, `BigInt.prototype.toLocaleString` must answer exactly what `BigInt.prototype.toString`
  answers with no radix (the text's "permissible, but not encouraged" option, as for `Number`),
  ignore and never coerce its arguments, check its receiver, and be added to this FIXED row in the
  same change. The `BigInt` typed arrays of card B07 inherit `%TypedArray%.prototype.toLocaleString`
  and so its N1 behaviour.
<!-- as-written, superseded 2026-10-04 -->
- **The consumer limitation, stated once so a consumer can quote it:**

  > The Broiler.VM JavaScript profile does not implement ECMA-402. `Intl` is absent. Locale and
  > options arguments to `toLocaleString`, `toLocaleDateString`, `toLocaleTimeString`,
  > `toLocaleUpperCase`, `toLocaleLowerCase` and `localeCompare` are ignored. Numbers format as
  > `toString`, dates as `toString`/`toDateString`/`toTimeString` in UTC, case mapping is
  > locale-independent, and `localeCompare` orders by UTF-16 code unit. Output does not depend on the
  > host's culture or time zone. Known defects, until they are fixed: case mapping is simple and
  > one-to-one (`'ß'.toUpperCase()` stays `"ß"`, no final sigma, no `İ`/`ı` special cases),
  > and `localeCompare` does not treat canonically equivalent strings as equal. Code that needs
  > locale-correct formatting or collation must format on the host side and pass strings in.
<!-- /as-written -->
- *(Superseded 2026-10-04: the limitation above now holds only for a composition that does not admit
  `broiler.javascript.intl`, which is every composition but the slice compiler and the conformance
  harness. Where it is admitted, `Intl` exists with `Collator` and `getCanonicalLocales`, and
  `localeCompare` and the locale-named case methods answer as ECMA-402 requires; numbers and dates
  still format as stated until I2 and I3. Case mapping is full and `localeCompare` equates
  canonically equivalent strings since N2 and N3. Proposed [JSD-0043](0043-intl-data-boundary-and-collation.md),
  [JSC-269](../roadmap.corrections.md#jsc-269).)*
- **What reopens the deferral:** a named consumer with a workload that needs a specific
  constructor, recorded on the roadmap. None exists today: JSeal's tracked non-documentation files
  contain no `Intl.`, `toLocale…(` or `localeCompare(` call. When one appears, it schedules the
  first slice below that it needs, not the family.

## 7. Follow-up slices

**Owed now, independent of Intl** (ECMA-262 conformance of the fallbacks):

| Slice | Work | Accept |
|---|---|---|
| **N1** — `Array.prototype.toLocaleString`, and the typed-array one on the same algorithm | An own `Array` method per ECMA-262: `ToObject`, `LengthOfArrayLike`, separator `","`, skip `null`/`undefined`, `Invoke(element, "toLocaleString")`, metered per element. `%TypedArray%.prototype.toLocaleString` drops its `ToStringValue` fallback and throws `TypeError` for a non-callable `toLocaleString`, as `Invoke` does. Correct the `JsRealm.Binary.cs` remark | The 9 `built-ins/Array/prototype/toLocaleString` tests that need no `resizable-arraybuffer` pass. The 21 `built-ins/TypedArray/prototype/toLocaleString` tests outside `BigInt/` that need neither `resizable-arraybuffer` nor `BigInt` pass, and so does `TypedArrayConstructors/prototype/toLocaleString/inherited.js`. Excluded by name, not failed: `resizable-buffer.js`, `user-provided-tolocalestring-grow.js` and `user-provided-tolocalestring-shrink.js` in both directories, plus the typed-array `return-abrupt-from-this-out-of-bounds.js`, which must pass once cards F04-F06 land; the 14 `BigInt/` tests and `bigint-inherited.js`, which must pass once B07 lands. No pinned test reaches the non-callable path, so these focused cases are retained: `[{toLocaleString(){return "L"}}].toLocaleString()` is `"L"`; `[{toLocaleString: 5}].toLocaleString()`, and `new Int8Array([1]).toLocaleString()` after `Number.prototype.toLocaleString = 5`, throw `TypeError`; `[null, undefined, 1].toLocaleString()` is `",,1"` |
| **N2** — full default case mapping | `toUpperCase`/`toLowerCase` (and so the `toLocale*` forms) apply UCD simple mappings plus the unconditional and final-sigma `SpecialCasing.txt` rules, from the Unicode version card F07 pins; no `TextInfo`. **Prerequisite:** F07's table set extended to the `UnicodeData.txt` case fields and `SpecialCasing.txt` (section 2), which the F07 card does not currently ask for | The 56 `toUpperCase`/`toLowerCase` tests and the 54 `toLocale*Case` tests pass; `'ß'`, `'ﬀ'`, `'ΣΣ'`, `'İ'`, `'ı'` and a supplementary-plane pair answer as ECMA-262 requires; results identical under ICU and invariant globalization |
| **N3** — canonical equivalence in `localeCompare` | Compare the NFD forms (after card F08) and fall back to code-unit order; keep it a total order and metered | The 13 `localeCompare` tests pass, including the canonical-equivalence ones; `'ä'.localeCompare('ä') === 0`; ASCII fast path unchanged |

**Scheduled only when a consumer triggers section 6**, each its own slice with its own dataset and
none implying the next:

| Slice | Work | Accept |
|---|---|---|
| **I0** — data boundary and locale core | The pinned CLDR input and generator (section 5), the separate data assembly, `broiler.javascript.intl` minted with its admission scope; locale canonicalization, likely subtags and negotiation as **internal** operations. **Installs no global** | Generation is byte-reproducible; a composition without the manifest references no data assembly (architecture rule); measured assembly size per locale recorded for owner decision (c) |
| **I1** — `Intl.Collator` and a locale-aware `localeCompare` | Root collation plus the section 5 locale list's tailorings, `sensitivity`, `ignorePunctuation`, `numeric`, `caseFirst`; `resolvedOptions`, `supportedLocalesOf`; `localeCompare` routes through it; `Intl` global appears here with only `Collator` and `getCanonicalLocales` | The UCA `CollationTest` conformance file for the pinned version (non-ignorable and shifted); test262 `intl402/Collator` and `intl402/String/prototype/localeCompare`, every exclusion named; a retained dataset of German and English orderings checked against Node's ICU at a recorded ICU version |
| **I2** — `Intl.NumberFormat` (decimal, percent, currency) | Digit options, rounding, grouping, `signDisplay`, `formatToParts`; `Number.prototype.toLocaleString` routes through it. Units, compact and scientific notation are a later slice | test262 `intl402/NumberFormat` subset for the admitted options, exclusions named; a retained `(locale, options, value) → string` dataset covering `-0`, `NaN`, `±Infinity`, `1e21`, half-even/half-expand ties and grouping at 3, 4 and 5 digits |
| **I3** — `Intl.DateTimeFormat`, UTC and fixed offsets | Gregorian only, `dateStyle`/`timeStyle` and the component options the section 5 locales need, `formatToParts`; the three `Date.prototype.toLocale*` methods route through it; IANA names refused by name | test262 `intl402/DateTimeFormat` subset for the admitted options, time-zone-name tests excluded by name; a retained dataset over the full time-value range including year 0, negative years and ±8.64e15 |
| **I4 and later** | PluralRules, ListFormat, RelativeTimeFormat, DisplayNames, Segmenter, DurationFormat, Locale, tzdb-backed time zones, `toLocale*Case` tailoring for `tr`/`az`/`lt` | Each opened by its own consumer and its own card |

## 8. What was rejected

- **An `Intl` object with nothing behind it**, or with `getCanonicalLocales` alone. It makes
  `typeof Intl` lie to feature detection, which is the only question most programs ask.
- **Routing the fallbacks through `CurrentCulture`** to "look localized". It makes the fixed row
  varying, so no corpus entry could pin any of section 1, and a server's output would change with
  the account it runs under.
- **One Intl slice.** The card excludes it, and it would couple three unrelated data sets
  (collation, number patterns, calendars and zones) so that none could land before all three.
- **Treating the four non-conformant fallbacks as Intl gaps.** They are ECMA-262 gaps of an
  implementation without ECMA-402, and deferring them with Intl would hide them behind a deferral
  that may never end.

## 9. What would falsify this

- **A guest-visible answer that changes with the host's culture, ICU or time zone.** Section 1's
  claim that none does is then false, and the fixed row with it.
- **An `Intl` global, or any `Intl` property, observable while `broiler.javascript.intl` is
  unminted.**
- **A consumer with a real locale workload that this record's limitation text did not warn**,
  which would mean the limitation was not where a consumer reads.

---

## Recommendation, 2026-10-03 (unsigned)

*Written by an AI agent at the owner's request to put a recommendation beside every open decision. It signs nothing, takes nothing and moves no ledger row; the owner takes, amends or refuses it.*

**Recommendation: take the deferral, and schedule N2 and N3 now rather than with `Intl`.**

- **(Deferral) Take section 6 as written.** No consumer needs ECMA-402 today, an empty or partial
  `Intl` would mislead feature detection, and the fixed locale row is already true of the tree.
- **(a) Data source: generate in-tree from pinned CLDR JSON**, when a consumer triggers I0. The
  generator, rule N22 and the archive layout JSD-0031 built for the UCD are the template, and
  `UnicodeCldr.LocaleData` still lacks collation data, date-time skeletons and a published CLDR
  version.
- **(b) Licence: accept Unicode License v3 for CLDR on the terms already taken for the UCD** in
  JSD-0031 section 9.2, in the same `THIRD_PARTY_NOTICES.md` entry pattern. It is the same licence
  and the same notice obligation.
- **(c) Size budget: do not set a figure now.** Set it from I0's measured prototype, as section 5
  says; until then, record that a composition declining `broiler.javascript.intl` carries zero bytes,
  which is the property that matters.
- **(d) IANA tzdb: out of scope until a consumer asks for a named time zone.** UTC and fixed offsets
  cover I3.
- **N2 and N3 are ECMA-262 defects and are owed now** (probe at `caef66a`: `'ß'.toUpperCase()` answers
  `"ß"`, and `'\u00e4'.localeCompare('a\u0308')` answers `1` where the language requires `0`). N3 is
  cheap since JSD-0031's U3 built normalization: compare NFD forms. N2 needs `SpecialCasing.txt`
  archived beside the UCD files JSD-0031 pinned, which JSD-0031 section 12 records as the one input
  still missing. Recommended order: archive `SpecialCasing.txt`, then N3, then N2.
- The amendment's open N1 test (`detached-buffer.js`) should be re-run: VM-FIX-A gave the conformance
  harness a real `$262.detachArrayBuffer`, so it may already pass.

## Reopened, 2026-10-03 (unsigned)

*Recorded at the request of the person directing this work, who asked on 2026-10-03 that every
surface the plan declined be reopened and the roadmap ordered toward a full-featured profile. It
signs nothing and takes nothing: this record keeps its status line, and the owner's signature is
still what takes it or a successor. Corrections entry [JSC-251](../roadmap.corrections.md#jsc-251).*

- **The deferral in section 6 is not taken.** `Intl` is scheduled as phase F7 of the plan's
  [section 26](../roadmap.delivery.md#26-the-road-to-a-full-featured-profile), without waiting for the named consumer section 6 asked for.
- **The slices are unchanged and become the phase**: I0, then I1 to I3, then I4 and later. The data
  and licence choices in the recommendation above stand as the starting point.
- **What a program meets today does not change** until I0 publishes `Intl`; the ledger's
  `absent-globals` block keeps the name until then, and N24's assertion about it changes in the same
  change.

## I0, first half: the archive, 2026-10-04 (unsigned)

*Recorded with the first change of phase F7; it signs nothing and this record keeps its status line.*

- **CLDR 48.2.0 is archived and pinned** under
  [`src/tests/cldr/pins/`](../../../tests/cldr/pins/README.md), as section 5 item 2 asks and in the shape
  JSD-0031 gave the UCD: the cldr-json packages `cldr-core` and `cldr-bcp47` (likely subtags, aliases,
  parent locales, available locales, default content, every `bcp47` file), the root collation in
  DUCET form (`allkeys_CLDR.txt`) with the root, German and English collation sources, the two UCA
  conformance files, and the licence. Its UCA version is 17.0.0, the UCD version JSD-0031 pins, so
  normalization, casing and collation read one UCD.
- **Rule N27** holds the archive to its pin by length, SHA-256 and stated release, and the pin to the
  directory. Nothing reads the archive yet: the generator, the data assembly and the identity
  `broiler.javascript.intl` are the second half of I0.
- **Owner decisions (a) and (b)** are taken here as the recommendation above proposes - in-tree
  generation from pinned CLDR JSON, and the Unicode License v3 for CLDR on the UCD's terms - and
  nobody has signed them; (c), the size budget, waits for the measured tables; (d), tzdb, is not
  touched.

## I0, second half, and I1: the data assembly and the collator, 2026-10-04 (unsigned)

*Recorded with the change that publishes `Intl`; it signs nothing and this record keeps its status
line. Corrections entry [JSC-269](../roadmap.corrections.md#jsc-269).*

- **The generator, the data assembly and `broiler.javascript.intl` are built** under proposed
  [JSD-0043](0043-intl-data-boundary-and-collation.md), as section 5 items 1 to 4 propose: the
  default locale `en-US`, the locale list `de`, `de-DE`, `en`, `en-US` with `und` as the root, and
  tables generated from the archive rule N27 holds, which rule N28 holds to the generator. A
  composition that declines the surface does not reference the assembly.
- **I1 is built**: `Intl` with `getCanonicalLocales` and `Collator`, and `localeCompare` routed
  through it. The acceptance this record's section 7 names is met as JSD-0043 section 6 records:
  both CollationTest files are in order, and the retained German and English orderings agree with
  ICU 77.1 on every line.
- **Owner decision (c), the size budget, now has its measurement**: 325,646 bytes of table data, in
  an assembly of 333,312 bytes. A provisional bound of 512 KiB holds it until a budget is set.
  Nobody has set one. Decisions (a) and (b) stay as the first half of I0 records them, and (d) is not
  touched.
- **Section 1's fixed answers now hold only where `Intl` is not built**, which is every composition
  but the two JSD-0043 names. Where it is built, `localeCompare` and the locale-named case methods
  answer as ECMA-402 requires.

## I2: Intl.NumberFormat, 2026-10-04 (unsigned)

*Recorded with the change that publishes `Intl.NumberFormat`; it signs nothing and this record keeps
its status line. Corrections entry [JSC-270](../roadmap.corrections.md#jsc-270).*

- **I2 is built under proposed [JSD-0044](0044-intl-numberformat.md), wider than section 7 drew it**:
  units, compact and scientific notation are in it. ECMA-402 admits them on every format, so a slice
  without them would be the partial surface section 6 refused.
- **The acceptance section 7 names is met** as JSD-0044 section 6 records. The retained `(locale,
  options, value)` dataset covers `-0`, `NaN`, both infinities, `1e21`, ties under every rounding
  mode, and grouping at 3 to 9 digits. Every line agrees with ICU 77.1 but 24 named divergences.
- **The archive grew** by the number, currency, unit and plural files, under N27. The measured data is
  now 438,831 bytes, still under the provisional bound, and no budget is set.

## I3: Intl.DateTimeFormat, 2026-10-04 (unsigned)

*Recorded with the change that publishes `Intl.DateTimeFormat`; it signs nothing and this record keeps
its status line. Corrections entry [JSC-271](../roadmap.corrections.md#jsc-271).*

- **I3 is built under proposed [JSD-0045](0045-intl-datetimeformat.md), wider than section 7 drew
  it**: every component option, not only those the section 5 locales need, and ranges. ECMA-402
  admits both on every format.
- **Section 5 item 5 is read, not widened**: besides `"UTC"` and offset strings, IANA's `Etc/GMT+N`
  and `Etc/GMT-N` zones are admitted, because they are fixed offsets by definition and need no
  database. Every other IANA name is still refused by name, and decision (d) is untouched.
- **The acceptance section 7 names is met** as JSD-0045 section 6 records. The retained dataset runs
  over the full time-value range, from -8.64e15 to 8.64e15 with the year 0 and 2 BC, and agrees with
  ICU 77.1 but for 352 named lines.
- **The archive grew** by the Gregorian calendar, date field, zone name, hour cycle and day period
  files, under N27. The measured data is now 465,869 bytes, still under the provisional bound, and no
  budget is set.

## I4: Intl.Locale, 2026-10-04 (unsigned)

*Recorded with the change that publishes `Intl.Locale`; it signs nothing and this record keeps its
status line. Corrections entry [JSC-272](../roadmap.corrections.md#jsc-272).*

- **I4 is taken one constructor at a time**, each its own change and record, as section 7's "each
  opened by its own consumer and its own card" reads. `Locale` is first, under proposed
  [JSD-0046](0046-intl-locale.md), because the other constructors' tests construct Locales.
- **I0's locale core is corrected, not widened** ([JSD-0043](0043-intl-data-boundary-and-collation.md)
  section 3): Add Likely Subtags takes UTS #35's current lookup order, `-u-` attributes are sorted,
  and Remove Likely Subtags is added. Section 5's supported locales and default are unchanged.
- **Its acceptance is a retained dataset like I1 to I3's**: 780 lines over 65 tags of every shape,
  agreeing with ICU 77.1 but for 150 named lines. `test/intl402/Locale` passes every scored variant.
- **The archive grew** by the week and script metadata files, under N27. The measured data is now
  472,562 bytes, still under the provisional bound, and no budget is set. Decision (d) holds:
  `getTimeZones` answers no zone for any region.
- **`PluralRules` is second**, under proposed [JSD-0047](0047-intl-pluralrules.md), recorded in
  [JSC-273](../roadmap.corrections.md#jsc-273). It rounds as I2's `NumberFormat` rounds. The archive
  grew by the ordinal rules, and the data is now 472,689 bytes. Its retained dataset of 1,299 lines
  agrees with ICU 77.1 but for 123 named lines.
- **`ListFormat` is third**, under proposed [JSD-0048](0048-intl-listformat.md), recorded in
  [JSC-274](../roadmap.corrections.md#jsc-274). The archive grew by a fourth CLDR package,
  `cldr-misc-full`, for its list patterns, and the data is now 473,642 bytes. Its retained dataset of
  481 lines agrees with ICU 77.1 on every string.
- **`RelativeTimeFormat` is fourth**, under proposed [JSD-0049](0049-intl-relativetimeformat.md),
  recorded in [JSC-275](../roadmap.corrections.md#jsc-275). Its data is from slice I3's archive. The
  generated data is now 483,743 bytes, 40,545 under the provisional bound. That is less than
  `DisplayNames`'s name tables need, so **decision (c), the size budget, is now a precondition of
  `DisplayNames`**.
- **`Segmenter` is fifth**, under proposed [JSD-0050](0050-intl-segmenter.md), recorded in
  [JSC-276](../roadmap.corrections.md#jsc-276). Its data is UAX #29's, from six UCD files the Unicode
  archive gained, and its tables are generated into the Intl data assembly like the rest of Intl's.
  The generated data is now 503,669 bytes, 20,619 under the provisional bound.
- **`DurationFormat` is sixth**, under proposed [JSD-0051](0051-intl-durationformat.md), recorded in
  [JSC-277](../roadmap.corrections.md#jsc-277). It needs no new archive file, and it corrects a unit
  lookup of I2's number format. **Every constructor section 7 names for I4 is now built but
  `DisplayNames`**, and the size budget decides when it can be.

## Decision (c) taken, and I4's DisplayNames, 2026-10-05

*Recorded with the change that publishes `Intl.DisplayNames`. The budget below is the repository
owner's decision; the rest signs nothing, and this record keeps its status line. Corrections entry
[JSC-278](../roadmap.corrections.md#jsc-278).*

- **Owner decision (c) is taken: the Intl data's budget is 768 KiB**, set by the repository owner on
  2026-10-05 from the measured data, 503,797 bytes that day, and `DisplayNames`'s estimated names. It
  replaces JSD-0043's provisional 512 KiB bound, and rule N28's size test holds it. Growth past it is
  a new owner decision, not a drift.
- **`DisplayNames` is seventh and last**, under proposed [JSD-0052](0052-intl-displaynames.md). The
  archive grew by a fifth CLDR package, `cldr-localenames-full`, under N27, and the generated data is
  now 572,024 bytes, 214,408 under the budget. Its retained dataset of 823 lines agrees with ICU 77.1
  but for 64 named lines.
- **Every constructor section 7 names for I4 is built**, and phase F7's exit gate is met. Section 7's
  tzdb-backed time zones wait for phase F8. Decision (d), whether IANA tzdb is ever in scope, was
  answered by the owner the same day: phase F8 starts by archiving and pinning it. Section 7's `tr`, `az`
  and `lt` case tailorings are not built.

## Decision (d) answered: the IANA Time Zone Database, 2026-10-05

*Recorded with the change that archives tzdb. The answer is the repository owner's; the rest signs
nothing, and this record keeps its status line. Corrections entry
[JSC-279](../roadmap.corrections.md#jsc-279).*

- **Owner decision (d) is answered: IANA tzdb is in scope.** The repository owner chose on 2026-10-05
  to start phase F8 by archiving and pinning it. Section 5 item 5's "no time zone database" no longer
  holds.
- **tzdb 2026e is archived and pinned** under proposed
  [JSD-0053](0053-time-zone-data-and-temporal-admission.md), rule N29, and compiled into tables in
  the Intl data assembly under rule N30. The data is now 670,742 bytes, 115,690 under decision (c)'s
  budget. Section 7's "tzdb-backed time zones" are built for `Intl.DateTimeFormat`, and the
  primary identifiers are CLDR's, as ECMA-402 6.5 recommends.
- **Zone names other than the GMT format** need CLDR's metazones, which are not archived.

## Amended 2026-10-05: calendar years in the data (unsigned)

*Recorded with phase F8's slice T3; it signs nothing. Corrections entry
[JSC-282](../roadmap.corrections.md#jsc-282).*

- **The Intl data assembly carries a calendar table** under proposed
  [JSD-0056](0056-temporal-in-the-cldr-calendars.md): the Chinese, Korean and Umm al-Qura years and
  the Persian corrections, generated from two ICU4X crates archived under the new rule N31 and held
  to their generator by the new rule N32. Decision (c)'s budget counts it: the data is 679,058 bytes,
  107,374 under it. No CLDR file is added; formatting in these calendars, which needs CLDR's names
  for them, is the next slice's, and it will put any growth past the budget to the owner.

## Amended 2026-10-05: the CLDR calendars in the data (unsigned)

*Recorded with phase F8's slice T4; it signs nothing. Corrections entry
[JSC-283](../roadmap.corrections.md#jsc-283).*

- **The archive gains eleven `cldr-cal-*-full` packages and `ca-generic.json`** under rule N27, for
  `Intl.DateTimeFormat` in every calendar of the Intl era and month code proposal under proposed
  [JSD-0057](0057-intl-datetimeformat-in-the-cldr-calendars.md): each package's `ca-*.json` files for
  `de` and `en`, 43 files in all.
- **The date tables carry each calendar as a layer** over the language's Gregorian data, only the
  lines that differ: 1,924 lines and 82,540 bytes. Decision (c)'s budget holds them: **the data is
  761,598 bytes, 24,834 under it**, so nothing is put to the owner. The room left is small; a later
  slice that adds data will measure it first.

## Amended 2026-10-05: the budget raised to 832 KiB for the zones' names (unsigned)

*Recorded with phase F8's slice T5; it records the owner's choice and signs nothing else. Corrections
entry [JSC-284](../roadmap.corrections.md#jsc-284).*

- **Decision (c)'s budget is 832 KiB.** The time zones' names, under proposed
  [JSD-0058](0058-time-zone-names.md), measured about 62 KB of text against 24,834 bytes left under
  768 KiB. Asked on 2026-10-05 whether to compress that table, raise the budget or reduce the scope,
  the repository owner chose to raise the budget; 832 KiB is the figure the question named, and
  rule N28 holds it.
- **The archive gains `metaZones.json` and `primaryZones.json`** from `cldr-core` 48.2.0 under rule
  N27. **The data is 841,145 bytes, 10,823 under the budget.**
