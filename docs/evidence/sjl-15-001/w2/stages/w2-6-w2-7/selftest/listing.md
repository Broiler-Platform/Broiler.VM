<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle sjl-15-001, part S at window 2: the listing of classes R and C and of class H's further inputs, from the window-2 base run's reports

**Written:** 2026-12-07T11:56:50Z (`date -u`), by `listing-r-c-h.py` run unchanged over the window-2 base run's reports, after that run and before any after run of window 2, part A's after dispatch included (reading PR-W2-12). Base `2e41affbd2bcb20e09823f260764af64671596b1`. This listing decides nothing and reads no verdict.

**What was seen before the listing script was written** (answers 26 to 31's disclosure form): the W2-0 risk join over window 1's after-run report (its variant map and code split are the pairing and the library/non-library split used here), the scratch spike W2-1a, the window-2 branch's development comparisons and gated checks, the rehearsal W2-2 and the kinds of difference it showed, the three dated rule files of 2026-12-04, 12-04b and 12-04c with their lists, and window 1's judged runs. None of their outputs is read by the script (reading PR-W2-29): classes R, C and H are computed from the base run's reports, the base commit's frozen corpus manifest and texts, and the base commit's frontend mapping. The script was written and hashed before the base run and self-tested on synthetic input only.

**The listing's rules** are the script's, quoted in full in its header; in short: class R (R16b:51, with answer 43c) is a B4 input or program refused at the base whose list holds a code of rows DE3, EE1 or SL3, or is one diagnostic under an SL2 code, or has more than one diagnostic and is not admission-only, and whose paired wide row (the W2-0 join's map) is a library refusal; class H's further inputs (R16b:50, :53) are found by the predicates H23 and H25 over each input's text and the base's list; class C (R16b:52) is every census line of the kinds it names, with the files the base's reports show it may count; and an input whose base answer the library's parse may move but no class holds is listed "not in a class" (plan W2-6b's recommended course; the alternative not taken is to stop and ask before W2-7).

## 1. Sources

| source | path | sha256 |
|---|---|---|
| this script | `listing-r-c-h.py` | `ae3a82344a5ec6db26819d0639f890877260ab62a767b6c376e97d3f3394a257` |
| report | `report.tsv.gz` | `553477425f648153904a942e9633a4c49b6e710066aa727816152ce7ba37424f` |
| census-inputs | `census-inputs.txt` | `dfe292d0fba4a7c5c38880bd8999069a9b9ae20b055d96316cc189468d3c6753` |
| census-test | `census-test.txt` | `d428c776f68f580453f9e49cbf8fd342ef9f8e2f8607a3c935f392698dbf0c6a` |
| checks | `checks.txt` | `5b50a96d4a2c77ace05ff5c8d5acfb537b0983d279b36dd99002627e32521617` |
| manifest | `manifest.tsv.gz` | `cdbd16bd6cca960a1551bb220d28683395a2cca9613a969e3cdf501813e0735b` |
| mapping | `mapping.tsv` | `b5e8982b41749d7bf91a2a39963650bb569b0dfe1c4bda25bc759906b151924a` |
| dated list decision-rule-area-revised-2026-12-04-admitted.tsv.gz | `decision-rule-area-revised-2026-12-04-admitted.tsv.gz` | `da91be06f1b244dada08c142eb507eae2ff5ab98b79b3b0cbff071f2114f1a7c` |
| dated list decision-rule-area-revised-2026-12-04b-admitted.tsv.gz | `decision-rule-area-revised-2026-12-04b-admitted.tsv.gz` | `da91be06f1b244dada08c142eb507eae2ff5ab98b79b3b0cbff071f2114f1a7c` |
| dated list decision-rule-area-revised-2026-12-04c-admitted.tsv.gz | `decision-rule-area-revised-2026-12-04c-admitted.tsv.gz` | `da91be06f1b244dada08c142eb507eae2ff5ab98b79b3b0cbff071f2114f1a7c` |

The report's header: corpus synthetic; format broiler-vm-parse-corpus-report 1.

The checks rows read: `ok   every source the manifest excludes is refused by name: 1 sources refused with the recorded code`; `ok   every source the manifest admits compiles: 1 sources compiled`.

## 2. Counts

| class | B4 inputs | of which programs of SliceSourcePrograms |
|---|---:|---:|
| H (further inputs and the two named) | 4 | 0 |
| R | 3 | 1 |
| not in a class | 3 | 0 |
| C (census lines of class C's kinds, both outputs) | 8 lines | files named: 1 (inputs), 7 (test) |

Not in a class, by kind: (i) class R shape: 1; (ii) admission-only list: 1; (iii) accepted at the base: 1.

Not in a class, held by row in the dated files' list of record (12-04c): 1; not held: 2.

Class R, by the correspondence row of the base's codes: EE1: 1; SL2: 1; SL3: 1.

## 3. Class H's further inputs (row SL4; hand-offs H23 and H25)

| id | goal | program | path | predicate and place | base outcome | base list | paired wide row |
|---|---|---|---|---|---|---|---|
| J000262 | script | - | `test/a/j262.js` | H25 (strict directive) at 1:15; named by the correspondence (row SL4) | accepted | `-` | B1/sloppy `2210:1:15` |
| T1 | script | - | `test/a/h23.js` | H23 at 1:10 | accepted | `-` | B1/sloppy `-` |
| T2 | script | - | `test/a/h25a.js` | H25 (regular-expression body) at 1:13 | refused | `2006:1:9` | B1/sloppy `2006:1:9` |
| T3 | script | - | `test/a/h25b.js` | H25 (strict directive) at 1:15 | accepted | `-` | B1/sloppy `2210:1:15` |

## 4. Class R, by input and by program (rows SL2, SL3, DE3 and EE1)

Each row: the base's list (code:line:column, in order), the correspondence row of each of its codes that is not the admission's (the check that refused it), the paired wide row and its first refusal (the library's, which stands in the input's place), that refusal's message, and the library's catalogue row (the frontend mapping's rows for the registry code; "one of" where the code maps to several). "presumed" marks a wide list whose library side rests on 2101 or 2217 alone; "fallback" a strict pair for an input with no sloppy or raw variant.

### 4.1 Programs of SliceSourcePrograms

| program (provenance) | id | base list | row of the base's check | pair | library's refusal | message | library's row |
|---|---|---|---|---|---|---|---|
| js-1:refused:refuse-a-legacy-octal-in-strict-code:LegacyOctalInStrictCode | V1 | `2210:1:15` | SL3 (2210 LegacyOctalInStrictCode) | B1/sloppy primary | `2210:1:15` | octal lib | no catalogue row for the code |

### 4.2 B4 inputs

| id | goal | base list | row of the base's check | pair | library's refusal | message | library's row |
|---|---|---|---|---|---|---|---|
| T5 | script | `2104:1:1;2205:1:1` | EE1 (2205 InvalidAssignmentTarget) | B1/sloppy primary | `2205:1:1` | Invalid assignment target | EE0100 |
| T6 | script | `2102:1:5` | SL2 (2102 ExpectedToken) | B1/sloppy primary presumed | `2101:1:5` | Unexpected token | one of 2: EE0101,EE0102 |

## 5. Class C, by census line (row SL5)

### 5.1 `census-inputs`

| line | kind | files it may count, from the base's reports |
|---|---|---|
| `# broiler.javascript.slice construct census over 1 files` | files-read | outside class C's kinds: no file is listed for it |
| `# 1 parsed, 0 did not, and 0 contain nothing outside the declared manifest` | parsed | any file of the table below (1 files) |
| `# 1 of 1 parsed files are admissible once all 0 ranked constructs are admitted` | admissible | any file of the table below (1 files) |

Files (1):

| id | path | at the base | paired wide row |
|---|---|---|---|
| V1 | `inputs/broiler-vm/js-1/refused/refuse-a-legacy-octal-in-strict-code.js` | parsed at the base (B4 refused), paired wide row a library refusal | B1/sloppy `2210:1:15` |

### 5.2 `census-test`

| line | kind | files it may count, from the base's reports |
|---|---|---|
| `# broiler.javascript.slice construct census over 2 files` | files-read | outside class C's kinds: no file is listed for it |
| `# 1 parsed, 1 did not, and 0 contain nothing outside the declared manifest` | parsed | any file of the table below (7 files) |
| `Call\|1\|1` | construct | any file of the table below (7 files) |
| `ExpectedToken\|1` | failure | the 1 files whose B4 list begins with ExpectedToken (the census prints 1); and any file of the table below that the library refuses |
| `1\|1` | curve | any file of the table below (7 files) |
| `1\|Call\|1\|1` | rank | any file of the table below (7 files) |
| `# 1 of 1 parsed files are admissible once all 1 ranked constructs are admitted` | admissible | any file of the table below (7 files) |

Files (7):

| id | path | at the base | paired wide row |
|---|---|---|---|
| J000262 | `test/a/j262.js` | parsed at the base (B4 accepted), paired wide row a library refusal | B1/sloppy `2210:1:15` |
| T2 | `test/a/h25a.js` | parse failure at the base under 2006 UnterminatedRegularExpression | B1/sloppy `2006:1:9` |
| T3 | `test/a/h25b.js` | parsed at the base (B4 accepted), paired wide row a library refusal | B1/sloppy `2210:1:15` |
| T5 | `test/a/r1.js` | parsed at the base (B4 refused), paired wide row a library refusal | B1/sloppy `2205:1:1` |
| T6 | `test/a/r2.js` | parse failure at the base under 2102 ExpectedToken | B1/sloppy `2101:1:5` |
| T8 | `test/a/n2.js` | parsed at the base (B4 refused), paired wide row a library refusal | B1/module `2403:1:1` |
| T9 | `test/a/n3.js` | parsed at the base (B4 accepted), paired wide row a library refusal | B1/raw `2215:1:1` |

## 6. Not in a class

Recorded, not decided: W2-9 reads each as a regression unless a class or a dated file's row admits it, or the owner rules (plan W2-6b's decision point). "12-04c" names the admitted-by column of the dated files' list of record where it holds the input by row.

| id | goal | program | kind | base outcome | base list | pair | pair's list | 12-04c |
|---|---|---|---|---|---|---|---|---|
| T7 | script | - | (i) class R shape, paired wide row accepted | refused | `2206:1:1;2205:1:8` | B1/sloppy primary | `-` | 2026-12-04 |
| T8 | module | - | (ii) admission-only list, paired wide row a library refusal | refused | `2104:1:1` | B1/module primary | `2403:1:1` | not held |
| T9 | script | - | (iii) accepted at the base, paired wide row a library refusal | accepted | `-` | B1/raw primary | `2215:1:1` | not held |

## 7. The dated files' lists checked against the base's reports

- `decision-rule-area-revised-2026-12-04-admitted.tsv.gz`: b4 differ 1; b4 equal 1; census-file-test (per-file counts: no per-file census in the base's reports; not checkable) 1; census-test base line present 1; checks base line present 1; program (refused) equal to its corpus row 1; program (refused-modules): no slice answer in the base's reports 1.
- `decision-rule-area-revised-2026-12-04b-admitted.tsv.gz`: b4 differ 1; b4 equal 1; census-file-test (per-file counts: no per-file census in the base's reports; not checkable) 1; census-test base line present 1; checks base line present 1; program (refused) equal to its corpus row 1; program (refused-modules): no slice answer in the base's reports 1.
- `decision-rule-area-revised-2026-12-04c-admitted.tsv.gz`: b4 differ 1; b4 equal 1; census-file-test (per-file counts: no per-file census in the base's reports; not checkable) 1; census-test base line present 1; checks base line present 1; program (refused) equal to its corpus row 1; program (refused-modules): no slice answer in the base's reports 1.

| list | kind | id | what differs |
|---|---|---|---|
| 2026-12-04 | b4 | T10 | base refused 2104:1:1;2206:1:5; list refused 2104:1:1 |
| 2026-12-04b | b4 | T10 | base refused 2104:1:1;2206:1:5; list refused 2104:1:1 |
| 2026-12-04c | b4 | T10 | base refused 2104:1:1;2206:1:5; list refused 2104:1:1 |

## 8. Codes seen in the base's B4 lists

2006 UnterminatedRegularExpression 1, 2102 ExpectedToken 1, 2104 ConstructOutsideManifest 3, 2205 InvalidAssignmentTarget 2, 2206 UnresolvableIdentifier 2, 2210 LegacyOctalInStrictCode 1.

