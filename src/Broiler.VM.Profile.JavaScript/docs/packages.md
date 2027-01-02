<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# The JavaScript profile's package baseline

**What this is.** Release gate 8 ([section 22](roadmap.gates.md#22-release-gates)) asks that
**whatever JS-10 makes packable be frozen in a baseline of its own, compared in both directions so an
addition and a removal each fail**. This is that baseline: the JavaScript family's packable set, each
package's dependencies and each package's files, as the candidate pack of
**bundle [JS-10-028](evidence/js-10-028/README.md)** produced them *(recertified on 2027-01-02, [JSC-370](roadmap.corrections.md#jsc-370), when the shared stream moved to `0.1.0-preview.19`; previously JS-10-027. Recertified on 2027-01-01, [JSC-367](roadmap.corrections.md#jsc-367), when `Broiler.ECMAScript.Algorithms` moved to `0.1.0-preview.18.1`; previously JS-10-026. Recertified on 2027-01-01, [JSC-369](roadmap.corrections.md#jsc-369), when the shared stream moved to `0.1.0-preview.18`; previously JS-10-024. Recertified on 2026-12-30, [JSC-355](roadmap.corrections.md#jsc-355), when the shared stream moved to `0.1.0-preview.16`; previously JS-10-023. Recertified on 2026-12-30, [JSC-352](roadmap.corrections.md#jsc-352), when `Broiler.Regex` moved to the published `0.1.0-preview.7`; previously JS-10-022. Recertified on 2026-12-30, [JSC-351](roadmap.corrections.md#jsc-351), when `Broiler.Regex` moved to `0.1.0-preview.6.1`; previously JS-10-021. Recertified on 2026-12-28, [JSC-339](roadmap.corrections.md#jsc-339), when `Broiler.VM.Profile.JavaScript` took `Broiler.VM.Ubc`; previously JS-10-020. Recertified on 2026-12-27, [JSC-334](roadmap.corrections.md#jsc-334), when the shared stream moved to `0.1.0-preview.14`; previously JS-10-019. Recertified on 2026-12-24, [JSC-333](roadmap.corrections.md#jsc-333), at SJL-11.4, when `Broiler.VM.Profile.JavaScript` and `.Compiler` took `Broiler.Regex`; previously JS-10-018. Recertified on 2026-11-29, [JSC-331](roadmap.corrections.md#jsc-331), at SJL-15's pin commit, when the shared stream moved to `0.1.0-preview.13`; previously JS-10-017. Recertified on 2026-11-13, [JSC-327](roadmap.corrections.md#jsc-327), when the shared stream moved to `0.1.0-preview.11`; previously JS-10-016. Recertified on 2026-11-08, at SJL-13.3's step 1, when `Broiler.VM.Profile.JavaScript.Compiler` took `Broiler.ECMAScript.Frontend` and the shared stream moved to `0.1.0-preview.10`; previously JS-10-015. Recertified on 2026-11-03, at SJL-9.4, [JSC-324](roadmap.corrections.md#jsc-324), when `Broiler.VM.Profile.JavaScript` took `Broiler.ECMAScript.Intl`; previously JS-10-014. Recertified on 2026-11-03 for ECMAScript preview.9, JSC-323; previously JS-10-013. Recertified on 2026-10-31 for the already selected Unicode preview.6; previously JS-10-012. Recertified on 2026-10-30 for ECMAScript preview.8; previously JS-10-011. Earlier corrections: JSC-300, JSC-302,
JSC-308, JSC-311, JSC-312, JSC-314, JSC-318; it was bundle JS-10-010's pack, before the shared algorithms
dependency moved to `0.1.0-preview.7`, before that bundle JS-10-009's pack, before it moved to `0.1.0-preview.6`, before that bundle JS-10-008's pack, before it moved to `0.1.0-preview.5`, before that bundle JS-10-007's pack, before the Unicode area's dependencies moved to
`0.1.0-preview.5`, before that bundle JS-10-006's pack, before the Unicode cut-over gave the family's packages the
Unicode area's dependencies, before that bundle JS-10-005's, before the numerics cut-over moved the
shared dependency's version, and before that bundle JS-10-002's, before the family took its first
shared dependency)*. Rule **N37** holds it to the
checkout's packable projects and their references, and to the bundle's retained metadata, in both
directions.

**The dated budget.** On 2026-10-05, under proposed
[JSD-0061](decisions/0061-packages-consumers-and-the-release-candidate.md), the family packs **four**
packages, the four rows below. A fifth is a revision of this baseline and of ADR 0001, not a row
added here.

**What this is not.** Not a publication: nothing here was pushed to any feed, and the two versions
published to nuget.org on 2026-09-23 were published before any review (the
[support table](support.md) section 9 records it). Not the family's build-output baseline, which
freezes what a composition root in this repository can bind to rather than what a consumer outside it
restores. `Broiler.VM.Profile.MachineCode` is packable and is its own family's, not this one's.

## The family's packages

| Package | Depends on | Files |
|---|---|---|
| `Broiler.VM.Profile.JavaScript` | `Broiler.VM.Abstractions`, `Broiler.VM.Binary`, `Broiler.VM.Ubc`, `Broiler.VM.Profile.JavaScript.Format`, `Broiler.ECMAScript.Algorithms`, `Broiler.ECMAScript.Intl`, `Broiler.Regex`, `Broiler.Unicode.Algorithms` | `README.md`, `THIRD_PARTY_NOTICES.md`, `icon.png`, `lib/net10.0/Broiler.VM.Profile.JavaScript.dll`, `lib/net10.0/Broiler.VM.Profile.JavaScript.xml` |
| `Broiler.VM.Profile.JavaScript.Compiler` | `Broiler.VM.Abstractions`, `Broiler.VM.Profile.JavaScript.Format`, `Broiler.ECMAScript.Algorithms`, `Broiler.ECMAScript.Frontend`, `Broiler.Regex`, `Broiler.Unicode.Algorithms` | `README.md`, `THIRD_PARTY_NOTICES.md`, `icon.png`, `lib/net10.0/Broiler.VM.Profile.JavaScript.Compiler.dll`, `lib/net10.0/Broiler.VM.Profile.JavaScript.Compiler.xml` |
| `Broiler.VM.Profile.JavaScript.Format` | `Broiler.Unicode.Algorithms` | `README.md`, `THIRD_PARTY_NOTICES.md`, `icon.png`, `lib/net10.0/Broiler.VM.Profile.JavaScript.Format.dll`, `lib/net10.0/Broiler.VM.Profile.JavaScript.Format.xml` |
| `Broiler.VM.Profile.JavaScript.Intl` | `Broiler.VM.Profile.JavaScript.Format`, `Broiler.Unicode.Algorithms`, `Broiler.Unicode.Segmentation` | `README.md`, `THIRD_PARTY_NOTICES.md`, `icon.png`, `lib/net10.0/Broiler.VM.Profile.JavaScript.Intl.dll`, `lib/net10.0/Broiler.VM.Profile.JavaScript.Intl.xml` |

**No foreign dependency.** Every dependency above is a Broiler.VM package but six, each a shared
package rule I1 admits for shipping, for the projects that declare it and no other *(revised 2026-11-03, at
SJL-9.4: it read "but three", before `Broiler.ECMAScript.Intl` joined the list; revised 2026-11-08, at SJL-13.3's step 1:
it read "but four", before `Broiler.ECMAScript.Frontend` joined it; revised 2026-12-24, at SJL-11.4: it read "but five", before
`Broiler.Regex` joined it)*:

- `Broiler.Regex`, the regular-expression library, which `Broiler.VM.Profile.JavaScript` and `.Compiler` declare at `0.1.0-preview.7` since
  2026-12-30, published to nuget.org from Broiler.Regex `e492e496` ([JSC-352](roadmap.corrections.md#jsc-352)), and declared at `0.1.0-preview.6` before; it depends on `Broiler.Unicode.Algorithms` alone and carries no
  Unicode data ([JSD-0090](decisions/0090-the-profile-on-broiler-regex.md));
- `Broiler.ECMAScript.Algorithms`, the shared JavaScript libraries' algorithms package, which
  `Broiler.VM.Profile.JavaScript` and `.Compiler` declare at `0.1.0-preview.19` since 2027-01-02, published to
  nuget.org from Broiler.ECMAScript `5f8b7a68` with the web's reading of a date's text ([JSC-370](roadmap.corrections.md#jsc-370)), and declared at `0.1.0-preview.18` from 2027-01-01, published to
  nuget.org from Broiler.ECMAScript `798713ab` with `0.1.0-preview.11`'s code *(revised 2027-01-01, [JSC-369](roadmap.corrections.md#jsc-369): it read `0.1.0-preview.16` since 2026-12-30, from `c3a8fc99`; revised 2026-12-30, [JSC-355](roadmap.corrections.md#jsc-355): it read `0.1.0-preview.14` since 2026-12-27, from
  Broiler.JS `95f792a4`; revised 2026-12-27, [JSC-334](roadmap.corrections.md#jsc-334): it read
  `0.1.0-preview.13` since 2026-11-29, from Broiler.JS `cc69a455`)*, no file of its project changing between them,
  as the baseline's candidate pack does; they declared it at `0.1.0-preview.11`, published to nuget.org from Broiler.JS
  `e4b6b49e` with `0.1.0-preview.8`'s code, its project's files changed since then only in comments, from 2026-11-13
  *(revised 2026-11-29, [JSC-331](roadmap.corrections.md#jsc-331): it read "declare at `0.1.0-preview.11` since 2026-11-13, published to
  nuget.org from Broiler.JS `e4b6b49e` with `0.1.0-preview.8`'s code, its project's files changed since then only in
  comments, as the baseline's candidate pack does")*; they declared it at `0.1.0-preview.10`, published to nuget.org from
  Broiler.JS `29061d65` with `0.1.0-preview.8`'s code, from 2026-11-08 *(revised 2026-11-13, [JSC-327](roadmap.corrections.md#jsc-327):
  it read "declare at `0.1.0-preview.10` since 2026-11-08, published to nuget.org from Broiler.JS `29061d65` with
  `0.1.0-preview.8`'s code, as the baseline's candidate pack does")*; they declared it at `0.1.0-preview.9`, published to nuget.org from Broiler.JS `6f7284da` with `0.1.0-preview.8`'s
  code, from 2026-11-03 *(revised 2026-11-08, at SJL-13.3's step 1: it read "declare at `0.1.0-preview.9` since
  2026-11-03, published to nuget.org from Broiler.JS `6f7284da` with `0.1.0-preview.8`'s code, as the baseline's
  candidate pack does")*; they declared it at `0.1.0-preview.8`, published to nuget.org from Broiler.JS `3b4b6860`, from 2026-10-29, and at
  `0.1.0-preview.7` from 2026-10-19, when they took decision D12 of
  [JSD-0078](decisions/0078-the-temporal-core-moves-to-the-shared-algorithms-library.md), published to nuget.org
  from Broiler.JS `5ddee40` *(revised 2026-11-03, JSC-323. It read "`Broiler.VM.Profile.JavaScript` and `.Compiler`
  declare at `0.1.0-preview.8` since they took decision D12 of
  [JSD-0078](decisions/0078-the-temporal-core-moves-to-the-shared-algorithms-library.md) on 2026-10-19, published to nuget.org from
  Broiler.JS `5ddee40`, as the baseline's candidate pack does", main having moved the version on 2026-10-29 and
  not the rest of the sentence)*; they
  declared it at `0.1.0-preview.6` from the Temporal core's cut-over (SJL-10.4, on JSD-0078), published to
  nuget.org from Broiler.JS `fc829f8`, whose library code is that of `bf81d1b`, until then; they declared it
  at `0.1.0-preview.5` from the time-zone and calendar cut-over (SJL-8.5, on
  [JSD-0076](decisions/0076-time-zone-and-calendar-data-move-to-the-data-home.md)), published to nuget.org
  from Broiler.JS `a04cd44`, until then, at `0.1.0-preview.4` from the Date cut-over
  ([JSD-0073](decisions/0073-the-profile-on-the-shared-date-algorithms.md)) until then, at
  `0.1.0-preview.3` from the text cut-over
  ([JSD-0071](decisions/0071-the-profile-on-the-shared-text-algorithms.md)) until then, at
  `0.1.0-preview.2`, the version it was published under, from 2026-10-14 until the text cut-over, at
  `0.2.0-preview.1`, the version first planned for it, from the numerics cut-over
  ([JSD-0069](decisions/0069-the-profile-on-the-shared-numerics.md)), and at `0.1.0-preview.1` from the
  number-conversion cut-over
  ([JSD-0066](decisions/0066-the-profile-on-the-shared-number-conversions.md))
  *(corrected: JSC-301, JSC-303, JSC-304, JSC-306, JSC-308, JSC-312, JSC-314, JSC-315, JSC-318; until JSC-315
  it read "packed from Broiler.JS `bf81d1b` and not yet on nuget.org, as the baseline's candidate pack does"
  where it names the publication; until JSC-318 it began "`Broiler.VM.Profile.JavaScript` and `.Compiler`
  declare at `0.1.0-preview.6` since the Temporal core's cut-over (SJL-10.4, on
  [JSD-0078](decisions/0078-the-temporal-core-moves-to-the-shared-algorithms-library.md)), published to
  nuget.org from Broiler.JS `fc829f8`, whose library code is that of `bf81d1b`, from which the baseline's
  candidate pack took its copy; they declared it at `0.1.0-preview.5`")*;
- `Broiler.ECMAScript.Intl`, the shared JavaScript libraries' Intl package, which `Broiler.VM.Profile.JavaScript`
  alone declares, at `0.1.0-preview.19` since 2027-01-02, published to nuget.org from Broiler.ECMAScript `5f8b7a68` with `0.1.0-preview.18`'s code ([JSC-370](roadmap.corrections.md#jsc-370)), which writes a date with plain spaces ([JSD-0095](decisions/0095-dates-are-written-with-plain-spaces.md)), as the
  baseline's candidate pack does *(revised 2027-01-01, [JSC-369](roadmap.corrections.md#jsc-369): it read `0.1.0-preview.16` since 2026-12-30, from `c3a8fc99` with `0.1.0-preview.14`'s code; revised 2026-12-30, [JSC-355](roadmap.corrections.md#jsc-355): it read `0.1.0-preview.14` since 2026-12-27, from Broiler.JS `95f792a4`; revised 2026-12-27, [JSC-334](roadmap.corrections.md#jsc-334): it read `0.1.0-preview.13` since 2026-11-29, from
  Broiler.JS `cc69a455`, no file of its project changing since `0.1.0-preview.11`)*: ECMA-402's algorithms over the locale data the profile hands it, which stays in
  `.Intl` ([JSD-0082](decisions/0082-locale-data-and-the-intl-algorithms-move-to-the-shared-libraries.md), decisions
  D8 and D9; SJL-9.4) *(added 2026-11-03; revised 2026-11-08: it read "at `0.1.0-preview.9` since 2026-11-03, published to
  nuget.org from Broiler.JS `6f7284da`"; revised 2026-11-13, [JSC-327](roadmap.corrections.md#jsc-327): it read "at
  `0.1.0-preview.10` since 2026-11-08, published to nuget.org from Broiler.JS `29061d65`"; revised 2026-11-29,
  [JSC-331](roadmap.corrections.md#jsc-331): it read "at `0.1.0-preview.11` since 2026-11-13, published to nuget.org from Broiler.JS
  `e4b6b49e`, as the baseline's candidate pack does")*;
- `Broiler.ECMAScript.Frontend`, the shared syntax library, which `Broiler.VM.Profile.JavaScript.Compiler` alone
  declares, at `0.1.0-preview.19` since 2027-01-02, published to nuget.org from Broiler.ECMAScript `5f8b7a68` with `0.1.0-preview.18`'s code *(revised 2027-01-02, [JSC-370](roadmap.corrections.md#jsc-370): it read `0.1.0-preview.18` since 2027-01-01, from `798713ab`; revised 2027-01-01, [JSC-369](roadmap.corrections.md#jsc-369): it read `0.1.0-preview.16` since 2026-12-30, from `c3a8fc99`; revised 2026-12-30, [JSC-355](roadmap.corrections.md#jsc-355): it read `0.1.0-preview.14` since 2026-12-27, from
  Broiler.JS `95f792a4` with `0.1.0-preview.13`'s code; revised
  2026-12-27, [JSC-334](roadmap.corrections.md#jsc-334): it read `0.1.0-preview.13` since 2026-11-29, from Broiler.JS `cc69a455`)*, which carries
  SJL-15.2's semantic model, built only when a request sets `ParseRequest.BuildSemanticModel`, off by default, as the
  baseline's candidate pack does: the wide path's tokenizer, parser and parse-time early errors, which step 1's adapter
  calls
  ([JSD-0083](decisions/0083-the-shared-syntax-library-and-the-wide-path.md), decision D29; SJL-13.3) *(added 2026-11-08;
  revised 2026-11-13, [JSC-327](roadmap.corrections.md#jsc-327): it read "at `0.1.0-preview.10` since 2026-11-08,
  published to nuget.org from Broiler.JS `29061d65`, as the baseline's candidate pack does"; revised 2026-11-29,
  [JSC-331](roadmap.corrections.md#jsc-331): it read "at `0.1.0-preview.11` since 2026-11-13, published to nuget.org from Broiler.JS
  `e4b6b49e`, its project's files changed since `0.1.0-preview.10` only in comments, as the baseline's candidate pack
  does")*;
- `Broiler.Unicode.Algorithms`, the Unicode area's code package, which all four declare at
  `0.1.0-preview.6`, published to nuget.org from Broiler.Unicode `ccef653c` and admitted on 2026-10-31; they declared
  it at `0.1.0-preview.5`, published to nuget.org from Broiler.Unicode `b802014` on 2026-10-17, until then, and at
  `0.1.0-preview.4`, from Broiler.Unicode `6e14f93`, from the Unicode cut-over (JSD-0075, on
  [JSD-0074](decisions/0074-unicode-moves-to-broiler-unicode-under-the-owner-conditions.md)) before that
  *(added: JSC-308; until JSC-310 it read "and not yet on nuget.org"; corrected: JSC-311; corrected 2026-11-04, at
  SJL-9.4, [JSC-324](roadmap.corrections.md#jsc-324): it read "which all four declare at `0.1.0-preview.5`, published to
  nuget.org from Broiler.Unicode `b802014` on 2026-10-17; they declared it at `0.1.0-preview.4`, from Broiler.Unicode
  `6e14f93`, from the Unicode cut-over (JSD-0075, on JSD-0074) until then", which the move to `0.1.0-preview.6` on
  2026-10-31 left stale)*;
- `Broiler.Unicode.Segmentation`, its optional segmentation package, which `.Intl` alone declares, at
  the same version and from the same commit, so that a composition that declines the Intl surface
  carries none of it (rule I3) *(added: JSC-308)*.

Rule N37 holds every `.nuspec` the candidate pack produced - the family's and the seven others' - to
declaring none outside `Broiler.VM.` except a shared package rule I1 admits for shipping, at the version its allow-list pins or
a later one *(corrected: JSC-296, JSC-300)*.

## The consumer

The pristine consumer, `samples/Broiler.VM.Sample.JavaScriptConsumer`, references the three core
packages and these four and nothing else (rule A14); it restores `Broiler.ECMAScript.Algorithms` and,
since SJL-9.4, `Broiler.ECMAScript.Intl` and, since SJL-13.3's step 1, `Broiler.ECMAScript.Frontend` and, since SJL-11.4, `Broiler.Regex` through them, and the Unicode area's `Broiler.Unicode.Algorithms` and
`Broiler.Unicode.Segmentation` with them *(revised 2026-11-08: it read "since SJL-9.4, `Broiler.ECMAScript.Intl` through them" and "Bundle JS-10-015 records it"; revised 2026-11-13: it read "Bundle JS-10-016 records it"; revised 2026-11-29: it read "Bundle JS-10-017 records it"; revised 2026-12-24: it read "Bundle JS-10-018 records it")*. Bundle JS-10-019 records it restoring and running with upstream feeds unreachable, from
a local feed that holds the shared packages beside the family's, rolling back to the published
`0.1.0-preview.5` set and forward again, failing to restore a version only nuget.org holds, and
running as Native AOT; rule N37 holds the bundle's transcript to having done each *(corrected:
JSC-300, JSC-302, JSC-308, JSC-311, JSC-312, JSC-314, JSC-318, JSC-323; revised 2026-11-03, at SJL-9.4, JSC-324: it read
"it restores `Broiler.ECMAScript.Algorithms` through them" and named bundle JS-10-014; until JSC-323 it named bundle JS-10-011, which the baseline had left for JS-10-012 and JS-10-013 without this sentence following; before that it named bundle JS-10-010, before that bundle JS-10-009, before that bundle JS-10-008, before that bundle JS-10-007, before that bundle JS-10-006, before that bundle JS-10-005, and before that
bundle JS-10-002, whose consumer had no shared package to restore)*.
