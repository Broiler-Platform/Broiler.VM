<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Everything native when native is asked for — status ledger

**Last updated:** 2026-12-28 (opened; NAT-0 and NAT-1 own code).

This file records what has happened to the stages of [the native execution roadmap](native-execution.roadmap.md),
which says what each is and what would count. It carries no figure and makes no claim about speed. The words in the
State column are the universal bytecode ledger's [vocabulary](universal-bytecode.status.md#status-vocabulary), and its
update rules bind this file: a row moves in the change that moves its stage, a gate is never copied into the evidence
column, and nothing is `Accepted` while [`docs/mvp.md`](mvp.md) defers review.

## Stages

| Stage | State | What is met, and what is not | Evidence |
|---|---|---|---|
| NAT-0 Count it | `In progress` | Built, with a rule committed and the counters checked. **Open:** the census of the Octane benchmarks is not yet in the bundle. Two readings are recorded below: the counts are printed by `--count` and not by `--runtime`, and the numeric form's count is of its own fuel | [bundle nat-0-001](evidence/nat-0-001/README.md), with [the rule](evidence/nat-0-001/decision-rule.md) later stages are judged by |
| NAT-1 One native form | `In progress` | Built. The acceptance rows pass on Linux and Windows, where the form was executed for the first time, and each refusal has a test. **Open:** every Octane benchmark finishing in the native form, and the whole of test262 on Linux, are being run | [bundle nat-1-001](evidence/nat-1-001/README.md) |
| NAT-2 to NAT-9 | `Not started` | all | none |
| NAT-10, NAT-11 | `Not started` | optional; NAT-10 waits on D4 | none |

## Decisions

| # | State |
|---|---|
| D1 what `--native` alone means | **taken 2026-12-28** by the owner: the universal x86-64 form ([JSC-342](../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-342)) |
| D2 whether a direct call of a compiled runtime routine counts as native | **taken 2026-12-28** by the owner: it does |
| D3 a machine with no backend | open; the code refuses by name, as the roadmap recommends and as it did before |
| D4 regular expressions | open, needed before NAT-4 |
| D5 where guest data lives | open, on NAT-5's measurement |
| D6 the older native forms (UBC-D-1) | open |

## Readings and departures

- **`--count`, and not `--runtime`.** The roadmap's NAT-0 said "`--runtime` prints the totals". Every timed child of this
  repository's measuring scripts passes `--runtime`, so counting under it would have changed what they time.
- **Emitted instructions are counted by the fuel they settle**, one unit each in both language families, so their kinds
  are not known from one run. The kinds come from comparing a native run's dispatched instructions with the bytecode
  form's, which the census does.
- **The numeric form counts its own fuel**, which it charges once a pass of a loop. Its count of emitted instructions is
  therefore not one of instructions; that it dispatches none is exact.
- **`--slice` is not counted.** It has an instruction set and an interpreter of its own, and no native form.
- **An artifact may name the native form and leave its code to its verifier.** The verifier writes the code in either case
  and runs only what it wrote, so for a program the same process compiles there was nothing to compare. The artifact that
  is kept or sent still carries its code, and is still compared byte for byte.
- **Allowances.** The descriptor's defaults for the native form are larger than the bytecode form's by what writing the
  code is charged. One bound is common to both and does not move: how many bytes one operation may load in all. A native
  artifact is longer by the name of its form, so a program that meets that bound exactly meets it a load earlier.
