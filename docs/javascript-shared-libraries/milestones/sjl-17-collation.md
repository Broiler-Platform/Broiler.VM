# Milestone SJL-17 — Collation

[← Roadmap](../roadmap.md) · [Ledger](../status.md) · [Area design](../areas/locale-data-and-intl.md#34-collation-sjl-17)

- **Objective.** Both engines collate through one shared implementation of the Unicode Collation
  Algorithm in `Broiler.ECMAScript.Intl`, over CLDR's root collation and the tailorings of the shared
  locale set, with `numeric` and `caseFirst` applied. Each engine's own collation is gone, except
  for Broiler.JS's optional host provider for the locales the shared data does not cover. Each
  engine keeps its `Intl.Collator` objects, option reading in specification order, the bound
  `compare` function, `localeCompare`'s coercion, and its errors.
- **Owner roles.** The Broiler.JS maintainer (the Intl library and the locale data, and Broiler.JS's
  cut-over) and the JavaScript profile owner (Broiler.VM's cut-over). One person.
- **Repositories.** Broiler.JS (home, and an engine) and Broiler.VM.
- **Waits on.** SJL-9: the Intl library, its locale identifiers and provider interface, and the
  locale data. Through SJL-9, SJL-7 for normalization.

**Why this milestone exists.** Decision [SJL-D-24](../decisions.md#sjl-d-24) was taken on 2026-10-11
as (c): collation is shared after SJL-9, not in it. It is the last Intl component, as both surveys
ranked it, and the one where the engines differ most:

- **Broiler.VM** implements UCA over CLDR's root collation and a few tailorings for its locales
  (`JsCollator`, `JsCollationData`; JSD-0043), with `numeric` and `caseFirst`. Its collation tables
  are generated into the optional `.Intl` assembly.
- **Broiler.JS** uses the host's `CompareInfo`. It supports every host locale, resolves `numeric`
  and `caseFirst` without applying them, and normalizes through the platform first (SJL-7 removes
  that step).

**Extraction or adoption.** Broiler.JS delegates collation to the platform rather than implementing
the algorithm, so the verdict of SJL-17.1 states, under condition X1 of the
[extraction gate](../roadmap.md#5-the-programmes-extraction-gate), whether the area is an
extraction or an adoption. Either may move; the record says which.

---

## Work packages

### SJL-17.1 — Area verdict and comparison rules

The extraction gate is applied to the area, and the verdict is filed as a JSD in the JavaScript
profile's series, amending JSD-0043 where it moves, and as a record in Broiler.JS's
shared-libraries plan. The comparison rules are committed first. They commit Broiler.VM's retained
`orderings` reference dataset (`src/tests/cldr/orderings/`), with its declared divergences, as
acceptance data for **both** engines.

*Done when* both records and the rule files exist.

### SJL-17.2 — Vectors

The corpus gains vectors for:

- root order across scripts, with canonically equivalent and ignorable sequences;
- every tailoring the shared data carries;
- the options `Intl.Collator` resolves: `sensitivity`, `ignorePunctuation`, `numeric` and
  `caseFirst`;
- lone surrogates.

The UCA collation test files Broiler.VM pins under `src/tests/cldr/pins/` are the library-level
oracle.

*Done when* the vectors exist with provenance, and both engines' current results are classified.

### SJL-17.3 — The implementation

`Broiler.ECMAScript.Intl` gains `UcaCollator`:

- comparison by the levels the resolved options select, over collation data read through the
  library's provider interface;
- **resolved options as a record**, never an options object;
- normalization through the Unicode owner (SJL-7), never the platform;
- a meter for the work that grows with the inputs.

**The data.** CLDR's root collation and the tailorings come from the CLDR generator in the
Broiler.JS repository. Each engine embeds the tables it produces from the pinned CLDR inputs,
Broiler.VM from its own pins, which rule `I4` holds equal to the home's
([SJL-D-6](../decisions.md#sjl-d-6) (c)). A tailoring added for a locale is a data change under that
decision, with Broiler.VM's budget restated.

*Done when* the vectors, the UCA test files and the reference dataset pass at library level.

### SJL-17.4 — Broiler.VM's cut-over

**Deleted:** `JsCollator` and `JsCollationData`, the algorithm and the decoder, and the collation
core of the `JsRealm.*` Intl files.

**Kept and regenerated:** the collation tables in the `.Intl` assembly, which the shared generator
produces, held byte for byte by rule N28.

**Unchanged:** optionality, and what `localeCompare` does in a composition that carries no Intl
data.

*(Noted 2026-11-01, at SJL-17.1, by [JSD-0084](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0084-collation-moves-to-the-shared-intl-library.md).)* "The collation core of the `JsRealm.*` Intl files" is read
by JSD-0084's decision E11: `NewCollator`'s tailoring core (`JsRealm.Intl.cs:202-215` at `83290f9`) and
`CollatorKeyData` (`:235-242`); the option reads in the specification's order, the resolved-option slots, the bound
`compare` and `localeCompare`'s coercion stay. This family's locale list and tables do not change (decisions E3 and
E13), and it has no correction in this area. The text above is left as written.

*(Noted 2026-11-04, at SJL-17.4, by [JSD-0086](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0086-the-profile-collates-with-the-shared-intl-library.md).)* The deletions are made on the branch
`sjl-17-4-cutover`, which lands in one merge, bundle `sjl-17-001`'s after commit: `JsCollator` and `JsCollationData`,
with `JsCaseFirst`, `NewCollator`'s tailoring core and `CollatorKeyData`, each registered in rule I5 *(corrected 2026-12-24: but for the tailoring
core, which is lines of `NewCollator`, a member that stays, so rule I5 has no row for it; JSD-0086, section 5)*. The collation tables
in the `.Intl` assembly do not change, byte for byte (rule N28), and neither do optionality or what `localeCompare` does
in a composition that carries no Intl data. `Broiler.ECMAScript.Intl` `0.1.0-preview.9`, admitted at SJL-9.4, carries the
collator, so no package moves. The text above is left as written.

*(Noted 2026-11-15, at the records after SJL-13's step 2's evidence merged.)* The note above reads "The deletions are
made on the branch `sjl-17-4-cutover`, which lands in one merge, bundle `sjl-17-001`'s after commit". That branch merged
on 2026-11-04 as `983d690a` (Broiler-Platform/Broiler.VM#191, observed), one merge, bundle `sjl-17-001`'s after commit,
its first parent `68cad8b` the base, which that bundle's README now names. No run of the rule is taken, no clause is
met, and nothing is accepted. The text above is left as written.

### SJL-17.5 — Broiler.JS's cut-over

**Deleted:** the `CompareInfo` path of `Intl.Collator` and `String.prototype.localeCompare` for the
locales the shared data covers, and the collator's platform normalization.

*(Noted 2026-10-26, at SJL-9.1, by
[JSD-0082](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0082-locale-data-and-the-intl-algorithms-move-to-the-shared-libraries.md).)*
The collator's platform normalization is already gone: since SJL-7.5, Broiler.JS's collator decomposes both strings
through Broiler.Unicode's normalization before the host's collation runs. The item is left as written, and holds
nothing for SJL-17.5 to delete.

**Kept:** an optional host provider for the locales the shared data does not cover, behind the same
provider as decision [SJL-D-22](../decisions.md#sjl-d-22) (c).

**Corrections, listed:**

- `numeric` and `caseFirst` applied;
- ordering that no longer depends on the host's ICU for the covered locales.

*(Noted 2026-11-01, at SJL-17.1, by [JSD-0084](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0084-collation-moves-to-the-shared-intl-library.md).)* The note of 2026-10-26 above stands: the collator's platform
normalization was gone at SJL-7.5, and the item holds nothing for SJL-17.5 to delete. "The locales the shared data
covers" is read **per component** (decision E3): root, and CLDR 48.2.0's tailorings for `de` (phonebook, search), root
`search`, `en`, `es`, `sv` and `th`, each with its own collations; a collation the shared data does not carry for a
covered locale (`eor` for `de`, a collation for `en` that `getCollations` lists), CJK and every other locale stay on
the optional host provider. The deletion list is read by decision E11: `ResolveCompareInfo` for the covered locales,
`StripIgnorablePunctuation`'s tie-break, the `CompareOptions` mapping and the hard-coded Thai default go;
`NetCollationSuffix` moves into the host provider. Of the corrections listed above, the first is JSD-0084's rows O7
and O8, with the `orderings` lines they move (O18), in its column "Correction of Broiler.JS"; the second is its data
policy (C5), rows O1, O2, O3 and O16 under decision E3. The column's other rows are `ignorePunctuation` ignoring
symbols (O5a), `base` keeping width differences (O5b), the constructor's reads (O10), the bound `compare`'s identity
(O12, decision E8), and code-unit comparison under invariant globalization (O14, decision E4). The text above is left
as written.

*(Noted 2026-11-12, at SJL-9's exit reading, on the owner's ruling of 2026-11-11 on SJL-9's clause 7, **"Fix (1); move
(2) to SJL-17"**, the owner's own dated choice, asked and answered.)* The note above reads "The deletion list is read by
decision E11: `ResolveCompareInfo` for the covered locales, `StripIgnorablePunctuation`'s tie-break, the
`CompareOptions` mapping and the hard-coded Thai default go; `NetCollationSuffix` moves into the host provider." From
the ruling the list also holds the Collator's hand resolution of its `co`, `kf` and `kn` keys, which SJL-9's deletion
list named, as negotiation's, and SJL-9.5 kept: `GetUnicodeExtensionType`, `RemoveUnicodeExtensionKeyword` and
`ReflectExtensionKeyword`, `ResolveLocaleFromCanonical`'s keyword filter over `CollatorRelevantKeys`, and
`JSIntlCollator`'s `StripUnicodeExtension`. SJL-17.5 deletes them, the Collator resolving those keys through the shared
ResolveLocale, and clause 3's "The deletion list is absent" reads them; SJL-9's list no longer does (its SJL-9.5 note of
this date, and
[JSD-0082](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0082-locale-data-and-the-intl-algorithms-move-to-the-shared-libraries.md)'s
decision D24). The alternatives not taken were "Fix both in code now" and "Revise the list for both". Broiler.JS's
record is its plan's dated note on SJL-17's deletion list (`docs/roadmap/SharedLibraries.md`, merged in
Broiler-Platform/Broiler.JS#1114 as `caa3863c`, observed). The notes above are left as written.

### SJL-17.6 — Evidence

As in SJL-3.6, plus three items:

- the `orderings` reference dataset in both engines;
- test262's `intl402/Collator` and `String.prototype.localeCompare` directories in both engines;
- the size of the collation data, restated by citation.

*(Noted 2026-11-15, at SJL-17.6, this family's run of bundle `sjl-17-001`'s area rule.)* Broiler.VM's bundle
[`sjl-17-001`](../../evidence/sjl-17-001/README.md) takes and judges every part of its rule, `decision-rule-area.md`,
at the commits the rule names, the after commit `983d690a` (SJL-17.4's merge) and its first parent `68cad8b`, the base:
part A, whole-suite test262 in both forms by the hosted workflow at both commits, test262's `intl402/Collator` and
`String.prototype.localeCompare` directories among it; part B, the `orderings` reference dataset with the slice
compiler's collation checks and every other Intl, tzdb and Temporal check; and part C, the wide twins, the last two
locally from a clean archive of each commit. Parts A, B and C each read met, on readings the bundle names for the owner,
taken before any run was read. It also retains, at the after commit and outside the rule, the closures of every root
published and run in three modes, the architecture suite with rule I3 reading the Native AOT images, rules I1 to I7
and N28, and the search for SJL-17.4's deletion list, and it defines EX-136 for the collation code that left this
component's assurance coverage. The collation data's size is restated by citation of bundle `sjl-8-001`'s figures, as
bundle `sjl-17-001`'s section 3 cites them; the tables do not move (rule N28). Of SJL-3.6's runs for this family, the
bundle's sections 3, 5 and 10 hold the engine-level vectors, the test262 runs, the twins, the publication and rules I1 to
I7; it takes no run of the differential harness, the nuspecs or the pristine consumer, which its rule does not name,
and no measurement, which its rule has no part for (JSD-0084's decision E10). Broiler.JS's half waits on SJL-17.5.
This meets no clause: SJL-17's exit reading follows SJL-17.5, and nothing is
accepted. The list above is left as written.
*(Noted 2026-11-15, at SJL-17.6's review.)* The note above's "sections 3, 5 and 10" reads sections 3 and 5 to
10: the test262 runs are the bundle's section 6 and the twins its section 8. The note is left as written.

---

## Deliverables

`UcaCollator` and its vectors; both cut-overs; the area-verdict JSD and Broiler.JS's record; both
bundles.

---

## Exit gate

**Home clauses.**

1. The collator is implemented under the conventions. Its vectors, the UCA test files and the
   reference dataset pass at library level.
2. The `SL` rules pass, and the Native AOT probe runs.

**Broiler.JS clauses.**

3. The deletion list is absent, and host collation remains only behind the optional provider.

   *(Noted 2026-11-01, at SJL-17.1, by [JSD-0084](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0084-collation-moves-to-the-shared-intl-library.md): clause 3 is read against decision E3's list, per locale and
   collation, as SJL-17.5's note above reads it. The clause is left as written.)*
4. test262 `intl402/Collator` and `localeCompare` per path meet the area rule.
5. Every correction is listed.

**Broiler.VM clauses.**

6. Rules `I1` to `I7` hold, and rule `I5` holds the deletion list.
7. Whole-suite test262 in both forms, and the `orderings` reference dataset, meet the area rule.
8. Every root is published and run in three modes.
9. Optionality is unchanged, as rule `I3` shows, and N28's budget holds for the collation tables.

*(Noted 2026-11-16, at SJL-17's exit reading, over both repositories' bundles.)* Broiler.JS's SJL-17.5 merged as
`2f012739` (Broiler-Platform/Broiler.JS#1118, observed), the after commit of its bundle `sjl-17-001`, and its SJL-17.6
as `6fda6ca4` (Broiler-Platform/Broiler.JS#1119, observed). Each clause above is read against the bundle of the
repository whose group holds it, at the commit each piece of evidence was taken: clauses 1 to 5 in Broiler.JS's bundle
`sjl-17-001` (observed), clause 1 at SJL-17.3's merge and at the after commit, where it reads SJL-17.5's revision of a
test the owner has not yet acknowledged, clause 3 on SJL-17.5's reading of "the `CompareOptions` mapping", and clause
4 on that bundle's part A, which, as every part there, turns on its reading of base condition 3; and clauses 6 to 9 in
this repository's bundle [`sjl-17-001`](../../evidence/sjl-17-001/README.md), section 11, clause 7 on that bundle's
readings, its part A turning on its reading of class C4 (c′), clause 8, for every JavaScript root this machine can
publish, on EX-126, and clauses 6, 8 and 9 on the readings that section takes. Every reading named here was taken under
the owner's standing direction of 2026-10-18 and is not the owner's own answer. Every clause read met on the bundles;
the gate waits on SJL-9's gate, on SJL-3's and SJL-4's measurement clauses, and on review (EX-30). The programme
ledger's entry of 2026-11-16, later yet, is the record over both, with each clause's reading and the open items. The
clauses above are left as written.

**Records.** The area-verdict JSD, amending JSD-0043 where it moves, and Broiler.JS's record.

---

## Evidence bundles

`docs/evidence/sjl-17-001/` in Broiler.JS and in Broiler.VM.

---

## Does not do

- **It does not change either engine's default-locale or available-locale policy**
  ([SJL-D-19](../decisions.md#sjl-d-19)).
- **It does not grow Broiler.VM's supported locales.** A locale is added only by a data decision,
  with its budget.
- **It does not share `Intl.Segmenter`**, which is SJL-7's, or `localeCompare`'s coercion, which
  stays in each engine's adapter.
