<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# JSD-0089 - The slice path is rebuilt on the shared tree and model: decision SJL-D-13 (a) recorded at SJL-15.4

**Status:** Decided 2026-10-11 by the owner (the programme's decision SJL-D-13, choice (a)); recorded here on
2026-12-05, at SJL-15.4's window 2, in the records commit of the branch `vm-w2-2026-12-04`, after the window's code
commits and before its merge or any run of bundle `sjl-15-001`'s rule for window 2. **The code landed in the commits
before this record**, on the one branch whose merge is to be window 2's after commit; this record changes no product
source.

**Date:** 2026-12-05.

**Owner:** the JavaScript profile owner. **Co-signer:** the core architecture owner, for rule I5's register and the
public API. **Both roles are held by one person** (EX-30), and this record does not claim that anyone independent has
read it.

**Milestone:** the shared JavaScript libraries programme's SJL-15
([the milestone](../../../../docs/javascript-shared-libraries/milestones/sjl-15-static-semantics.md)), work package
SJL-15.4, whose text reads "The profile's JSD records the decision, with JSC entries for the plan sentences it changes",
and bundle `sjl-15-001`'s rule, which names "the profile's JSD for SJL-D-13" (reading PR-W2-22 of the bundle's README).
Nothing in this record is a run of that rule, and nothing here is declared met or accepted.

---

## Context

Decision [SJL-D-13](../../../../docs/javascript-shared-libraries/decisions.md#sjl-d-13) asked whether Broiler.VM's slice
front-end path moves to the shared frontend or retires, with three alternatives: (a) rebuild it on the shared tree and
semantic model, keeping its census counts, slot order and refusals byte for byte; (b) retire it, the slice manifest
compiled by the wide path under the slice manifest's admission; (c) keep it on its own parser. The owner took (a) on
2026-10-11, and read its "byte for byte" on 2026-11-16 as SJL-15's clause 5 reads it after its revision before any
evidence (the owner's answer "Admit listed rows" to [JSD-0088](0088-static-semantics-move-to-the-shared-frontend.md)'s
decision D-census). JSD-0088 is SJL-15's area verdict for this family; its deletion list at window 2, its decisions D60
and D-slicetree, and its section "SJL-15.4's cut-over record, window 2" carry the window's code record. This record is
the decision's own, as the milestone asks.

## Decision

**(a), as taken.** The slice path parses with the shared syntax library and reads its tree, its retained tokens and its
semantic model:

- **What went.** The slice path's own tokenizer, parser and tree (`SliceTokenizer.cs`, `SliceParser.cs`,
  `SliceSyntax.cs`), the slice parser's construct nodes, the identity comparer for its tree, the old slice static
  semantics' binding record and table, and that stage's own scope analysis and its checks of rows the library makes;
  the `--checks` row on the two tokenizers' agreement, with its subject, replacement none (the owner's answer 40c).
- **What was rebuilt.** `SliceStaticSemantics`, kept by name, internal: one entry over the shared tree and model that
  makes the slice manifest's admission by a fixed map onto `SliceConstructKind`, rows RS3 and RS4 over the model's
  resolution and declarations, and the loop checks (the owner's answer 43b, "Faithful only"); the slice lowering and its
  control flow over the shared tree; one slot allocation from the model's declarations in row SL1's base order, read by
  the lowering and by `SliceCompilation.Bindings` (decision D-tables); the census over the library's parse, its shape
  unchanged; and the slice path's refusal of a `using` binding, outside the slice (the owner's answer 47a).
- **What stayed.** The slice lowering and its slot allocation (a back-end decision), the slice manifest and rule N16,
  unrevised: no manifest moves to the wide path. `SliceSourceSpan` and `SliceDeclarationKind`, read by the wide path,
  stay and are internal.
- **Where it differs, it is listed.** What the rebuilt path answers differently from the base is admitted by row in
  bundle `sjl-15-001`'s dated rule files of 2026-12-04, 2026-12-04b and 2026-12-04c, each on the owner's answers they
  quote, or falls in the classes H, R and C the owner admitted on 2026-11-16; anything else is a regression of part S.
  Their reading is window 2's runs', at the bundle's after runs, not this record's.

## Rejected, and why

- **(b) Retire the slice path:** it needs the slice's refusals reproduced by the wide path's admission and revises rule
  N16; the owner chose (a).
- **(c) Keep a slice parser:** a permanent second parser, admissible only as a recorded refusal, which nobody chose.

## Correction entries

- [JSC-332](../roadmap.corrections.md#jsc-332): `roadmap.parity.md`'s paragraph naming `SliceTokenizer.FinishNumeric`
  and "the slice parser", whose types window 2 deletes.

The other lines that name the slice tokenizer or parser in this profile's documents are records of past corrections or
decision records (W2-0's listing, the bundle README's reading PR-W2-22), and are not plan sentences.

## What this record does not decide

- Any reading of window 2's runs, or any part of bundle `sjl-15-001`'s rule: its after runs' and its judgement's.
- Anything JSD-0088 decides.

*(Note of 2026-12-07, at bundle `sjl-15-001`'s window-2 evidence, before it merges; the items above are left as
written.)* The reading of window 2's runs this record leaves to the bundle is in the bundle README's section of
2026-12-07 ([`sjl-15-001`](../../../../docs/evidence/sjl-15-001/README.md)), and JSD-0088's paragraph "SJL-15.4's runs,
read" summarises it. Part S, the acceptance check of SJL-D-13 (a) ("keeping its census counts, slot order and refusals
byte for byte"), is not read there yet: every difference of the slice corpus's sub-population B4 is in class H or R or
in a row of the list of record of 2026-12-04c, and whether the census lines that move outside that list's rows are
class C under the owner's answer 55c is put to the owner. This record decides none of it.

*(Note of 2026-12-08, at the same evidence; the note above is left as written.)* The owner answered that question on
2026-12-08 (answer 62a, quoted in the bundle README's section of 2026-12-08). Applied with its method hashed first, its
premise, that a census file outside its pool parses at both commits, is not shown for files the census reads under
another goal than the slice path's, and the after parse of some lowering-refused programs of the other census is not
shown by its hashed terms, so part S is still not read and its census lines are put to the owner again. This record
decides none of it.

*(Note of 2026-12-08, later, at the same evidence; the notes above are left as written.)* The owner answered again on
2026-12-08 (answers 63a and 63b, quoted in the bundle README's section of 2026-12-08 by stage W2-9c), and part S is read
NOT MET on the retained runs of both windows. The reason is the census of the suite's tests: files the census reads under
the script goal that hold module declarations were parsed by the slice parser at the base and are refused by the library
at the after commit, so census lines move by files that no class's listing names. That mechanism, a file the slice
parser parsed that the library refuses, is recorded as an explanation of the difference and not as an admission. The
other census's lines are admitted under the owner's earlier answer as the owner's later answer reads its premise, which
is weaker evidence. This record decides none of it.

## Falsified if

- A product path of the slice compiler parses with anything but the shared syntax library, or analyses scope itself.
- A type JSD-0088's deletion list gives window 2 is declared again in this family's product sources (rule I5 refuses it).
