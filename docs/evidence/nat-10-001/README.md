<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-10-001

**What this is.** What stage NAT-10 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be shown: that a regular expression is matched by machine code of its own in the native form, and says and costs what it does in the bytecode form.

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed.

| File | What it holds |
|---|---|
| `test262.txt` | the whole of test262 in both forms, and what it has of patterns and strings under the stress mode, compared variant by variant |
| `native-form-ubuntu-24.04.log`, `native-form-windows-latest.log`, `native-form-ubuntu-24.04-arm.log` | the pull request's job on x86-64 Linux, x86-64 Windows and arm64 Linux: the fixture with its random patterns, every row of the command line that names no form, random programs, and a selection of test262 |
| `every-character.js` | every character against seventy-seven sets that are compared ignoring case; both forms print the same |
| `controls.log` | faults planted one at a time in the three parts, and what met each |
| `patterns.js`, `speed.txt` | a program that does little but look for patterns, and Octane's `regexp`, before and after |

**Collected:** 2026-12-30 at Broiler.VM `75c8f51d`, whose product code is that of `47b12c68`. The logs are from GitHub's hosted machines, unedited; the rest from a container on Linux x64 with four processors.

**What it shows.**

- **No pattern is matched by a machine that reads it in a native run.** `--count` has a line for it, and the random programs fail where one is.
- **The whole of test262 gives the bytecode form's verdict on every variant**, the reason where an allowance ended one included.
- **Random patterns give the same end, the same groups, the same charges in the same order and the same ceilings** as a machine written for the check from what each step is said to do, on each kind of machine named above. Random programs that use patterns give the same output,
  the same count and the same smallest fuel.
- **It is faster where there is matching to do.** Every line of the program but two takes between an eleventh and two thirds of the time it did, and Octane's `regexp` does under twice as much.

**What went wrong, and what it says of the checks.**

- **The random patterns met too little at first.** Seven of the twenty-five faults passed the first version of them: it hardly began inside a pair, repeated a group or forgot one in a loop. It makes those on purpose now.
- **Two faults in what is compared ignoring case were met by luck**, with some random programs and not with others. A row of the command line goes through the characters for it now, and meets both whenever it is run.
- **Two faults are met by nothing, and are known.** One shows after 2^31 repetitions. The other changes no answer, because of how the library's sets are made; `controls.log` says how that was looked at.

**What it does not show.**

- **The library's version is not a published one.** The profile was built with a package packed from Broiler.Regex's pull request 34 and held in the committed feed. The job that restores this component's packages from nuget.org alone fails for it, as it should, and the stage's last clause waits for that release.
- **Two lines are still slower than in the bytecode form**, as they were before: twenty thousand looks at a text of three characters, and a list of very many matches. The time is not in the matching.
- **The stress mode over the whole of test262** with this stage in it, and macOS and Windows on arm64. The full lane runs all of it and was not done when this was collected.
- **Its speed on arm64**, and what the code of many patterns costs a program that makes them without end, beyond that the instance's live memory is charged and the oldest are let go of.
