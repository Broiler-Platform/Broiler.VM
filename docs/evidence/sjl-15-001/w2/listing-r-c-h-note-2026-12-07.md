<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Dated note of 2026-12-07 on `listing-r-c-h.md`, after review

**Written:** 2026-12-07T12:30:41Z (`date -u`), after the listing was written (2026-12-07T12:17:19Z) and reviewed, and before any after run of window 2. It concerns `listing-r-c-h.md` (sha256 `07a6ca40b852ceed63b5354452a0637bd8aaa8f7912e8cd90651020b4623458b`) and `listing-r-c-h.py` (sha256 `ae3a82344a5ec6db26819d0639f890877260ab62a767b6c376e97d3f3394a257`). Neither file is edited, and the script was not run again. This note names what review found in the listing and the readings it holds. It decides none of them and gives no verdict. Items 1 to 3 were seen after the base run, so how to read them is for W2-9 and the owner.

## 1. Two inputs in section 3 (class H) have a class R shape at the base

Section 3 lists T041590 (`test/language/literals/string/unicode-escape-nls-err-double.js`) and T041591 (`.../unicode-escape-nls-err-single.js`) under "H23 at 49:2". At the base each was refused with the single diagnostic `2005:49:1` (SL2, UnknownEscapeSequence), and its paired B1/sloppy row also reads `2005:49:1`. Line 49 is `"\u{1F_639}"` and `'\u{1F_639}';`: column 1 is the quote and column 2 the backslash.

The script's header asks that H23 hold only when "the base's list holds no 2005 at its place". Its guard compares the escape's own place (the backslash, 49:2) with the place of each 2005 in the base's list, but the base reports 2005 where the string token starts (49:1). The two places never match, so the guard did not exclude these inputs. By the header's stated intent, and by R16b:50 with row SL4 (H23 is the defect where the digits are accepted), a 2005 refusal at the base would show that the defect was not reached. In shape the two inputs are class R: one SL2 diagnostic, with a library refusal (`2005:49:1`) in the paired row.

Two readings are open: (a) as listed, class H; (b) class R, with base code 2005, row SL2, and the library's refusal `2005:49:1`. This note does not choose between them. If (b) is taken, section 2's counts read H 5 and R 1,551 (SL2 880), and the script's guard is recorded as not matching its header for these two inputs.

The same predicate also matches T040033 (a template, `\u{1F_639}` at 55:2) and T041519 (a regular-expression body with the `u` flag, at 73:2). Their base lists hold only admission codes (`2104`, `2206`), so the guard question does not arise for them. Whether a hit inside a template or a regular-expression body is H23's defect is a reading this note leaves open.

## 2. Class R's condition on the paired wide row is a predeclared reading

The script's header (lines 62 to 67) and the listing's rule paragraph list a base refusal of class R shape in class R only when its paired wide row is a library refusal, or when no pair exists. R16b:51 and :53, and the plan's W2-6b text, have no such condition: they use the pair only to name "the library's row". Under this reading, section 6 holds 9,174 inputs as "(i) class R shape, paired wide row accepted". All 9,174 have an accepted paired row, and none has a non-library refusal: 9,021 are B1/sloppy, 96 module, 54 strict fallback and 3 raw. The 12-04c list of record holds 12,667 of section 6's 12,915 by row.

The reading was fixed before the base run, but it was not named among the stage's departures. The alternative not taken is to list every base refusal of class R shape in class R, with "none" as the library row where the pair accepted. This is for W2-9 and the owner to read.

## 3. Class C names one pool for each census, not files for each line

R16b:52 asks that each class C line be listed with "each such file named with its line". In sections 5.1 and 5.2, every per-construct, curve and rank line, and the parsed line, refers instead to one pool for its census: 395 files for `census-inputs` and 5,123 for `census-test`. On the failures lines, B4's counts by code differ in places from the census's own counts: `census-inputs` ExpectedToken 86 against 81, UnexpectedToken 78 against 73, and NestingTooDeep 5 against 4. The `census-test` line `ConstructOutsideManifest|20` names no file under its code ("the 0 files whose B4 list begins with ConstructOutsideManifest"). B4 refuses under 2104 as an admission code, and the census counts it as a failure.

R16b:54 reads "a census line that moves by a file the listing does not name" as a regression. Answer 54a ("the library's first refusal now precedes the manifest's") makes it likely that the ConstructOutsideManifest lines move at the after commit. This is an item for the owner and is not decided here: W2-9 needs a ruling, or a recommended reading the owner accepts, before it judges any census move against this listing.

## 4. The listing's line 8 on what the script reads

The listing's disclosure paragraph (line 8) says that none of the outputs seen before the script was written "is read by the script". That is accurate for classes R, C and H. However, the script does read the three dated files' admitted lists (12-04, 12-04b, 12-04c): section 1 lists them as sources. They are read only for section 7's check against the base's reports and for section 6's "12-04c" column. No class is computed from them. The script's header (lines 15 to 18) says this correctly.

## 5. Layout

The script sits beside its listing in `w2/`, as the stage brief's "beside it" allows. This follows pin-13's precedent (`pin-13/compare-revision-44.py` beside `pin-13/listing.md`), not window 1's `stages/<stage>/scripts/`. W2-9 places the stage's other scripts. `manifest.json` is not collected again for `w2/`; that also stays with W2-9.
