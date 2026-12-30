<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# A new clause 3 for the rule the native form's speed is judged by

**Written:** 2026-12-29, after stage NAT-6 was judged and landed and before any code of NAT-7. **State:** in force for NAT-7 and NAT-8. *(Proposed when written, and in force for no stage; the owner took
decision D9 of [the ledger](../../native-execution.status.md) on 2026-12-29, before any build of NAT-7 existed. The text below is the proposal, unchanged.)* The rest of
[the rule](../nat-0-001/decision-rule.md) stands as written, and no verdict given under it changes.

## What it would replace

The rule says of itself:

> A stage may change this rule only by a new dated file that quotes it, committed before that stage's first candidate
> is timed.

And its third clause, with what a failure of it means:

> ```text
> 3. reference  |Q(B) - Q(C)| <= 0.05 * Q(C) + n   for every one of the sixteen
> ```
>
> A failure of clause 2 or 3 is a **REFUSE**: the stage is reworked and measured again whole, or it does not land.

`B` is the bytecode form of the candidate's commit, "to see whether the reference itself moved", and `C` is the control's.

## Why

The clause has refused both stages it judged, six runs in six. One of the six found a fault, the first of NAT-3. Between the last two runs of NAT-6 nothing changed that a bytecode run comes to:
the two images have the same instructions in every function its loop is in, 32 bytes apart, and five programs that passed in one failed in the other
([placement.txt](../nat-6-001/placement.txt)). A clause that where the linker puts a loop can decide does not say whether the bytecode form does more work, which is what it is there to ask.

## The clause proposed

```text
3. reference  W(B) <= 1.03 * W(C)                for every one of the sixteen
```

- **`W` is work and not time**: the instructions the guest's thread executes, with 10 more for each miss of a first cache and 100 for each of the one behind it, in caches of a stated size that
  valgrind's callgrind plays. It is taken at two lengths of the program and is the difference, so that starting and compiling are in neither. `eng/measure-bytecode-work.py` counts it, for the
  same sixteen programs, and is committed with this file.
- **It has no noise floor**, because a count is taken until two agree to within a two-hundredth.
- **It asks only whether the bytecode form got dearer.** The clause it replaces refuses one that got cheaper too. `C` is a build that is kept and does not move, so a cheaper `B` flatters nothing
  that clause 2 compares.
- **The time stays in the run.** `Q(B)` is measured as now and stands beside the verdict, with a line for each program the present clause would have failed and its `W`. No limit is put on it.

Clauses 1 and 2, the programs, the control, the arms and what a refusal means stay as they are. The clause would judge NAT-7 and NAT-8.

## What it was tried on

Ten builds against the control, in [calibration.txt](calibration.txt), with every count in `counts/`.

- **Five whose bytecode form does what the control does, or less.** The most any program of theirs is over is 1.86 hundredths. One of them is the image whose loops took longest by the clock, a
  fifth longer than the control's; its work is over by a third of a hundredth at most.
- **The one fault the clause has found.** NAT-3's first candidate is 5.90 hundredths over on `call-recursive` and is over the limit on seven programs. It would be refused.
- **Three slowdowns planted**: work, an allocation, and a read that no cache has, once a call. Each would be refused. The last adds little more than a hundredth in instructions, which is why the
  clause counts misses.

## What is wrong with it

- **The limit was chosen with the results in sight.** It is nearer nothing than the present one's 5, and lies where no build tried is within nine tenths of a point of it. It lets through what NAT-4 did to the
  loops over numbers, which is 2.03 hundredths in the worst of them; a limit of 2 would have refused that, and would have passed NAT-3's last build by a seventh of a point.
- **It would have passed NAT-6**, all three builds, where the rule refused each. That is what it is proposed for, and is said here so that nobody has to find it.
- **It does not see all that costs time**: a branch the processor guesses wrong, a stall, a real cache that is not the one played, or memory another thread collects. callgrind runs code for
  a processor without the newest instructions, so what .NET does with those is counted another way. This is what the time beside the verdict is for, and somebody has to read it.
- **`generator-loop` is less steady than the rest**: builds that do the same are up to four points apart, all of them below the control.
- **One count in more than a thousand missed a part of the guest's thread**, for no reason found. A second count that agrees is asked for because of it.
- **Clause 2 is still by the clock**, and `C` has a place in its image too. A native form about as fast as the control can fail or pass by that; `property-loop` and `string-loop` are the two that are.

## Other ways that were weighed

- **A wider limit on the time.** The same work has been up to a fifth apart. A limit past that would have let through most programs of the fault that was found.
- **The mean over the sixteen programs instead of each.** In the retained runs the faulty build's is 1.086 and a sound one's, on a noisy machine, 1.073. There is no room between them for a limit.
- **The least time over several images, each with its loop elsewhere.** It says what is wanted and costs a build and a whole run for each. How many are enough is not known: none of eight images of one
  build came near the fastest seen.
- **Dropping the clause.** Nothing would then have found NAT-3's fault.

## If it is adopted

The owner takes D9. The state above changes with it, `eng/measure-native-speed.py` is made to judge by this clause for the stages it names, and both are committed before a build of NAT-7 is timed. If it is
not, the rule stays whole.
