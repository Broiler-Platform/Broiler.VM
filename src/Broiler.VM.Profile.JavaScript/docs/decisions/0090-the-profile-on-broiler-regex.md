<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# JSD-0090 - The profile on Broiler.Regex: SJL-11.4's cut-over

**Status:** Decided 2026-12-24 by the owner ("Build as recommended", answers 232a to 237a on [the design](../../../../docs/javascript-shared-libraries/milestones/sjl-11-4-design.md)). It applies
[JSD-0081](0081-regular-expressions-move-to-broiler-regex-under-its-owner-conditions.md), the area's verdict.

**Date:** 2026-12-24.

*(Added 2026-12-27, at SJL-11.6, as JSD-0081's decision D19 asks.)* **This family's measurement, part E of bundle `sjl-11-001`, reads not met: a slower but bounded matcher.** It is no clause of the gate. The
figures are in the bundle's `measurement/` and nowhere else.

**Owner:** the JavaScript profile owner. **Co-signers:** the core architecture owner, for rules I1, I5, N10 and N18 and the composition register. **Both roles are held by one person** (EX-30), and this
record does not claim that anyone independent has read it.

**Milestone:** the shared JavaScript libraries programme's SJL-11, work package SJL-11.4 ([the milestone](../../../../docs/javascript-shared-libraries/milestones/sjl-11-regexp.md)). Bundle
[`sjl-11-001`](../../../../docs/evidence/sjl-11-001/README.md) judges it; its verdicts are SJL-11.6's, not this record's.

---

## Decision

This family compiles, validates and matches regular expressions with `Broiler.Regex` `0.1.0-preview.6`. Its own matcher is deleted.

### 1. The package

Rule I1's allow-list admits it for `Broiler.VM.Profile.JavaScript` and `.Compiler` alone. It depends on `Broiler.Unicode.Algorithms` `0.1.0-preview.6`, which was admitted already, and carries no Unicode
data: both projects hand it their own providers over the tables this family embeds.

**It is the version Broiler.JS names, and the two move together** (answer 234a). A process that holds both engines loads one copy of the assembly, and a `0.1` preview does not say when its surface breaks
(JSD-0081, decision D12). So a change of the version here waits for the same change there, or lands with it. *(Departed from on 2026-12-30, until Broiler.JS moves to `0.1.0-preview.7` too, by [JSD-0093](0093-a-patterns-own-machine-code.md), section 5.)* `eng/packages/README.md` says so
here, since this repository keeps no release notes; Broiler.JS's changelog gains the same line with its next change.

### 2. The adapter

`JsRealm.RegExp.Matcher.cs` is the whole of it on the runtime's side. `JsRegularExpressionValidator` is the compiler's.

| Point | What it does |
|---|---|
| **Fuel of a match** | A first try charges 64 units and runs with a ceiling of 64 steps and no meter. One that reaches the ceiling is run again from the start, with `JsEngine.Charge` as the library's meter (answer 232a) |
| **Fuel of a compilation** | The same, with the library's compile budget. It replaces `source.Length + 32` |
| **Kept patterns** | A realm keeps its last 128 compiled patterns of up to 1,024 characters, and a hit is charged what the compilation was, so the fuel does not depend on what is kept (answer 233a). Together they may have cost 2^20 compile units, which bounds the memory a guest can make a realm hold; the design did not state this bound |
| **Ceilings** | 2^20 frames and 2^21 trail cells. Reaching one is `JsAbort(Exhausted)`, never "no match" (decision D10) |
| **Nesting** | 512, a `SyntaxError` (decision D7), in both places |
| **A start inside a surrogate pair**, `u` and `v` | The match starts at the pair, and one that is not empty reports `lastIndex` (row M4). An empty one stays at the pair (decision D41) |
| **Group names** | Each name is one property of `groups`, in the order the names first appear, from the group that took part (row S1) |
| **`RegExp.escape`** | Charged for the text read and the text written, as before, and held to the engine's string length. `source` is not charged, as before |

### 3. Why a first try

The library is paid in whole blocks of 512 units before it works, and gives nothing back. JSD-0081's decision D8 accepted "the over-charge below one block", and its size was not known: nearly every match of an
ordinary program is a few units. Over 140,496 short matches the block alone would have cost 508 units where this family's matcher charged 15.5. A first try of 64 ended 83 % of the matches measured, and none that
ended gave another answer. The library's work never passes what was charged.

### 4. What a program sees

- **Corrected, by the rows JSD-0081 lists:** one group name in alternatives that cannot both match (S1); `\w` as the first operand of a class difference under `iv` (S8a); a lead-surrogate escape before a braced one
  (S10); `index` from inside a surrogate pair (M4); half a pair in a back-reference (M7); an escaped line terminator in `source` (T3).
- **Implementation-defined:** `source` prints `[/]` where it printed `[\/]` (T2).
- **The text of a refusal** is the library's, behind this family's opening (answer 235a).
- **Fuel** moves as section 2 has it. A long scan costs more: over 1,080 characters the library's units were 1.4 times this family's in the middle, and test262's largest property-escape files need about
  103,000,000 units where they needed 48,000,000. A back-reference is charged for the length it compares, which this family's matcher did not charge.

### 5. Deleted, and rule I5

`JsRegExpMatcher.cs` whole: `JsRegExpMatcher`, `JsRegExpCharge`, `JsRegExpMatch`, `JsRegExpSyntaxError` and `JsRegExpOverflowError`, which were public and leave rule N10's baseline, and the internal `JsRegExpCase` and
`JsRegExpCharSet`. With it go Format's `JsFormatUnicode` and `JsFormatUnicodeTables`, which nothing else read, and the realm's `RegExpNormalizeFlags`, `RegExpSourceText`, `RegExpEscapeText`, `RegExpEscapeCodePoint` and
`RegExpEscapeHex`. Rule I5 registers each.

### 6. Rules and instruments

- **N18** names the adapter's file where it named the matcher's. The library's image is held by rule I2, which refuses a platform regular-expression type.
- **The fuzz session** `broiler-js-regexp-fuzz` runs a program for each iteration, an artifact written by hand, because the adapter is internal and that image carries no compiler. So it covers the constructor, the first try, the
  meter and the result too, and it gives patterns flags, which it never did. Its control makes a refusal an undeclared exception, as before, and the session catches it.
- **The charging granularity of regular expressions is 512 units**, declared here as roadmap section 8 asks of an operation family. It was one. The slice compiler's proportionality check found it: at 64, 128 and
  256 characters a match past its first try costs the same block. The check now declares 512 for this family and measures it at 1,024 to 8,192 characters, with the shape and the floor it asks of every family.
- **The witness of rule N38** that names the deleted file is a copy of a record at its date, with other files that are gone since. It is left as it is.
- **The differential probe** `the-unicode-lexical-grammar` moves in three cases, all row M4's. V8 still gives the old answer, and the file declares it.

---

## What this record does not decide

- Whether SJL-11's clauses are met. SJL-11.6 reads bundle `sjl-11-001`.
- When either repository moves to another version of the library.
- Whether the library should charge what a match used, which would make the first try unnecessary.

## Falsified if

- a member rule I5 registers is declared again in the family's product sources;
- an exhaustion or a ceiling reaches a script as "no match", or as a match;
- the same program spends another amount of fuel after another program ran in its realm, because of the patterns kept;
- the compiler accepts a literal the runtime's constructor refuses, or the reverse;
- a first try that ends gives an answer the run with the meter would not.

## Correction entries

[JSC-333](../roadmap.corrections.md#jsc-333).
