<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# The rule the native form's speed is judged by

**Written:** 2026-12-28, at stage NAT-0 of [the native execution roadmap](../../native-execution.roadmap.md), before
any code of the stages it judges: NAT-3, NAT-6, NAT-7 and NAT-8. **State:** no candidate exists and nothing has been
judged. NAT-5 chooses between designs and commits a rule of its own.

A stage may change this rule only by a new dated file that quotes it, committed before that stage's first candidate
is timed.

## What is compared

| Arm | What it is |
|---|---|
| **C** | The control: the bytecode form (`--ubc`) of the commit that adds this file. It is the loop a native run is dispatched by today |
| **N** | The candidate: `--native` of the commit that completes the stage |
| **N-again** | The candidate a second time, for the noise floor |
| **B** | The bytecode form of the candidate's commit, to see whether the reference itself moved |

Every arm is the command line published as Native AOT for the machine, so no tier of a just-in-time compiler is in
any figure.

**The programs** are the ten measured shapes of `src/tests/forms/wide/` - `array-loop`, `call-loop`, `closure-loop`,
`fib`, `generator-loop`, `numeric-loop`, `property-loop`, `string-loop`, `throw-loop`, `try-loop` - and the six kernels
of `src/tests/forms/`, all of them over the wide surface. A stage judges all sixteen, and not only those it was
about. Octane is reported beside the verdict and judged by no clause.

## How it is run

Three warm-up repetitions and seven retained ones of every program, the arms in the fixed order C, N, N-again, B
within a repetition, on a machine with nothing else running. Each timed run has a `--check` run beside it, and
`Q` is the median over the seven of the one less the other. The noise floor `n` of a program is `|Q(N) - Q(N-again)|`.
No timed run carries `--count`. The script that does this is committed before a candidate exists.

## The clauses

```text
1. valid      every arm answers every program's expected output, N completes at the smallest allowance C completes at and
              refuses at one less, every child reports one effective configuration, and a separate run of N with --count
              dispatches no instruction of a kind the stage says it covers
2. not slower Q(N) <= 1.05 * Q(C) + n            for every one of the sixteen
3. reference  |Q(B) - Q(C)| <= 0.05 * Q(C) + n   for every one of the sixteen
```

**ACCEPT** needs all three. A failure of clause 1 judges nothing: the run is repaired and taken again whole. A failure
of clause 2 or 3 is a **REFUSE**: the stage is reworked and measured again whole, or it does not land. The programs
are not narrowed until the rule passes, and every run taken is retained, the refused ones with the rest.

**What it does not say.** That a native form is worth having, or by how much. A figure from a run under this rule goes in
that run's bundle and nowhere else.
