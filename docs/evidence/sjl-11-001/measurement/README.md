<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# sjl-11-001, `measurement/`: part E, this family's regular expressions before and after the cut-over

**Taken:** 2026-12-24, on this family's machine as replaced (four processors, .NET SDK 10.0.405, linux-x64, a virtual machine), by [`../scripts/measure.py`](../scripts/measure.py), which was committed before a
lane ran. Arm B is the admission commit `6a9762dc`, arm A the after commit `221e61b6`, and A-again is A under another lane name. Three warm-ups and seven retained repetitions, interleaved.

**Reading: part E is NOT MET.** Every condition passes: each answer is the base's, before, during and after, and every timed process ran under one configuration. But in six of the twelve workloads and forms the
after arm is slower than the base by more than the noise floor: `scan` and `captures` in both forms, `replace` in the native form, and `backtrack` in the bytecode form. Four are faster, `split` and `unicode` in
both forms, and `unicode` by much the most of all twelve. Two are below resolution. [`reading.tsv`](reading.tsv) holds the figures and [`times.tsv`](times.tsv) every repetition.

**What it means.** JSD-0081's decision D19 records it as "a slower but bounded matcher". It is no clause of the gate, and it is no claim about another machine.

**What limits it.** The noise floor is one difference between two passes of one build, and it varies widely between workloads here, so a small floor can turn a small difference into "slower". A trial of the collector
with one build in every arm and one repetition also read "not met", in five places. The rule states no other test and this reading makes none.
