<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-10-001

**What this is.** What stage NAT-10 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be shown: that a regular expression is matched by machine code of its own in the native form, and says and costs what it does in the bytecode form.

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed.

| File | What it holds |
|---|---|
| `test262.txt` | the whole of test262 in both forms, and what it has of patterns and strings under the stress mode, compared variant by variant |
| `native-form-ubuntu-24.04.log`, `native-form-windows-latest.log`, `native-form-ubuntu-24.04-arm.log` | the pull request's job on x86-64 Linux, x86-64 Windows and arm64 Linux: the fixture with its random patterns, every row of the command line that names no form, random programs, and a selection of test262 |
| `full-lane-*.log` | the full lane's job on x86-64 Linux and Windows and on arm64 Linux, Windows and macOS (run 52805800734): the same, with the whole of test262 in the bytecode form, the native form and under the stress mode |
| `every-character.js` | every character against seventy-seven sets that are compared ignoring case; both forms print the same |
| `controls.log` | faults planted one at a time in the three parts, and what met each |
| `patterns.js`, `speed.txt` | a program that does little but look for patterns, and Octane's `regexp`, before and after |

**Collected:** 2026-12-30 at Broiler.VM `75c8f51d`, whose product code is that of `47b12c68`. The full lane's are of `47b12c68`, whose random patterns were the first version of them. The logs are from GitHub's hosted machines, unedited; the rest from a container on Linux x64 with four processors.

**What it shows.**

- **No pattern is matched by a machine that reads it in a native run.** `--count` has a line for it, and the random programs fail where one is.
- **The whole of test262 gives the bytecode form's verdict on every variant**, under the stress mode too, on all five kinds of machine; where the clock ended a file in one form alone, its folder was taken again in every form with an hour for each variant. In the run of `test262.txt`,
  where nothing had to be, the reason an allowance ended one is the same as well.
- **Random patterns give the same end, the same groups, the same charges in the same order and the same ceilings** as a machine written for the check from what each step is said to do, on each kind of machine named above. Random programs that use patterns give the same output,
  the same count and the same smallest fuel.
- **It is faster where there is matching to do.** Every line of the program but two takes between an eleventh and two thirds of the time it did, and Octane's `regexp` does under twice as much.

**What went wrong, and what it says of the checks.**

- **The random patterns met too little at first.** Seven of the twenty-five faults passed the first version of them: it hardly began inside a pair, repeated a group or forgot one in a loop. It makes those on purpose now.
- **Two faults in what is compared ignoring case were met by luck**, with some random programs and not with others. A row of the command line goes through the characters for it now, and meets both whenever it is run.
- **Two faults are met by nothing, and are known.** One shows after 2^31 repetitions. The other changes no answer, because of how the library's sets are made; `controls.log` says how that was looked at.

**What it does not show.**

- **The published library under these logs.** They were taken with a package packed from Broiler.Regex's pull request 34. `0.1.0-preview.7`, which this component names since `a4171cfa`, was built from the same source, file for file; the rules, the rows of the command line in both forms, the fixture and the
  package bundle [JS-10-023](../../../src/Broiler.VM.Profile.JavaScript/docs/evidence/js-10-023/README.md) were run with it, and the whole of test262 was not.
- **Two lines are still slower than in the bytecode form**, as they were before: twenty thousand looks at a text of three characters, and a list of very many matches. The time is not in the matching.
- **Its speed on arm64**, and what the code of many patterns costs a program that makes them without end, beyond that the instance's live memory is charged and the oldest are let go of.
