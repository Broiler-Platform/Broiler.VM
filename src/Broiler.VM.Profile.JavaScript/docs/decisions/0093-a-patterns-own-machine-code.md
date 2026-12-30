<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# JSD-0093 - A pattern's own machine code

**Status:** Decided 2026-12-30 by the owner, in starting stage NAT-10 of [the native execution roadmap](../../../../docs/native-execution.roadmap.md); implementation in the tree. Nothing here has been reviewed.

**What it answers.** Decision D4 of that roadmap left the matching of regular expressions as the one thing a native run leaves to a machine that reads a program. A pattern is a guest's program too.

## 1. Who says what a pattern means

`Broiler.Regex` does, as [JSD-0081](0081-regular-expressions-move-to-broiler-regex-under-its-owner-conditions.md) and [JSD-0090](0090-the-profile-on-broiler-regex.md) decided, and nothing of that moves. It compiles a pattern to a program of some thirty operations, and its own machine reads that program to match. Since its
pull request 34 the program can be read from outside, with a number for its form. In the machine-code form of the universal container this profile reads it and has code written that does the same; in every other form the library's machine matches, as before.

**So a pattern has one compiler and two ways to run.** The alternative, a compiler of patterns here, would have been a second opinion about ECMA-262's section 22.2, and was not considered for longer than that takes to say.

## 2. The three parts

| Part | Where | What it knows |
|---|---|---|
| The program, and what each step of it costs | `Broiler.Regex` | ECMA-262 |
| The same as steps no language is named in | `JsPattern`, to `UbcPattern` | that the library's form is number 1, and what is the same ignoring case |
| The code | `X86PatternEmitter`, and its arm64 rendering | twenty-six steps, and no language |

**What is compared ignoring case becomes a plain set of the characters that pass**, made once by the Unicode owner's folding. So emitted code asks no table that lies outside it, but for a back-reference that ignores case and a class of strings, which it comes back for.

**A form this build does not know is a defect and not a pattern to be guessed at**: the program is refused by its number.

## 3. What does not differ between the forms

**The match, and the fuel.** The library is asked once with the units charged beforehand and, where those do not do, again from the beginning with a meter. The code is asked once: it comes back when those units are spent, is charged as the second asking is, and goes on. The sums are the same at every
point a charge is made, and so is what a program that runs out of fuel has done. Both ceilings, on ways left open and on writes to be undone, end a match at the same place in either form.

## 4. What the code is, and whose memory

- **It calls nothing.** What it cannot do itself - to charge, to make a stack longer, the two comparisons above - it comes back for, having written down where to go on. So an exception of the account never crosses it, and the runtime never sees a frame of its own above one of the code's.
- **It is written the first time a pattern is used and is in no artifact.** An artifact holds a literal's text, as it always did, and no verifier judges a pattern's code: this process writes it and runs it, and nothing that was sent to it is trusted.
- **It is mapped by the one arming path**, written or executable and never both, and nothing is recompiled or changed while a program runs.
- **The instance pays for it** out of its live memory while it is there. A realm keeps the code of 256 patterns, or of four mebibytes, lets go of the oldest beyond that, where no match is under way, and writes it again if it is asked for again. None of that is charged as fuel: how much
  there would be depends on what else a realm has done.
- **A machine that has no memory for the code ends the operation as exhausted** and does not fall back, for the reason the roadmap gives: a native run means the same every time.

## 5. The version of the library

`0.1.0-preview.7`, published on 2026-12-30 ([JSC-352](../roadmap.corrections.md#jsc-352)). Broiler.JS names `0.1.0-preview.6` by this repository's records, which section 1 of JSD-0090 said would not happen: the two move together there. The later one adds members and changes nothing the earlier one answers, so a process that
holds both engines runs either with it, and NuGet gives it the later. The two name one version again when Broiler.JS moves.

*(Revised 2026-12-30, the day it was written. For some hours the version was `0.1.0-preview.6.1`, packed from the library's pull request 34 and held in the committed feed, and this section said that no release of this component is made before the published one is named.)*

## 6. What would show this to be wrong

A pattern and a text for which the forms differ in a match, a group, a charge or a ceiling. `Ubc.Fixture` compares the code with a machine that reads the steps, over random ones; `eng/check-native-programs.py` compares programs that use patterns, the smallest fuel among it; and test262's own programs are compared in every form.
