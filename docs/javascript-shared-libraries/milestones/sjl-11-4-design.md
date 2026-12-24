# SJL-11.4: the design of Broiler.VM's move onto Broiler.Regex

**Written 2026-12-24. The owner answered the same day "Build as recommended": option 1 of each question in section 7.** No code existed when this was written. SJL-11.4 replaces this family's own matcher, `JsRegExpMatcher` (4,671 lines), with `Broiler.Regex`, which Broiler.JS already runs. What is moved, deleted and
charged was decided in [JSD-0081](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0081-regular-expressions-move-to-broiler-regex-under-its-owner-conditions.md) (D5 to D20). This page says how
it is done, what was measured, and which six points are the owner's (section 7).

## 1. What is replaced

Three places call the matcher, and nothing else does:

| Place | Uses it for | Becomes |
|---|---|---|
| `JsRealm.RegExp.cs` | The `RegExp` constructor and every match | An internal adapter, `JsRealm.RegExp.Matcher.cs`, over `BroilerRegex.Compile` and `BroilerRegex.Match` |
| `JsRegularExpressionValidator.cs` (compiler) | A literal's flags and pattern, before anything runs | `BroilerRegex.Validate` with the flags text |
| `RegExpFuzzing.cs` (a composition root) | The fuzz session `broiler-js-regexp-fuzz` | The same session over a script's `RegExp`, since the adapter is internal *(as built: an artifact written by hand, since that root holds no compiler)* |

**The Unicode tables stay where they are.** They sit in the Format assembly beside the matcher, behind the public `JsUnicodeData`, and the runtime and the compiler already have providers over them. Both
are handed to the library as they are.

## 2. What was measured

Both matchers were run side by side at today's head, `Broiler.Regex` at `0.1.0-preview.6`. The patterns are every regular-expression literal, and every `RegExp` call on a constant, in test262 and in this
repository's tests: 6,029 pairs of pattern and flags. None of this is a run of the rule.

| Question | Result |
|---|---|
| Do both accept the same patterns? | 5,415 are accepted by both, 572 refused by both, and 15 have refused flags. **27 differ, each refused today and accepted by the library:** 24 declare a group name twice (row S1), and 3 write a lead-surrogate escape before a braced one (row S10) |
| Do both give the same match? | **Yes: 140,790 matches over 13 texts, no difference** in the match or in any group |
| `source` | 12 of 6,031 texts differ: six hold a `/` in a class (row T2, `[\/]` becomes `[/]`), five a backslash before a line terminator (row T3), and one both a line terminator and a `/` in a class |
| Time for a short match | 0.38 µs today, 0.06 to 0.1 µs in the library |
| Time to compile `/abc/` | **0.7 µs today, 16 µs in the library.** Over all patterns, 18 µs against 23 µs: the library has a fixed cost of about 16 µs a pattern |
| Fuel for a short match | **15.5 units today, 508 in the library** |
| Fuel to compile | 49 units today (length + 32), 1,041 in the library; its median is 512 |
| Fuel for a scan of 1,080 characters | The library's is 1.4 times today's in the middle, and over ten times for 3 patterns of 4,827 |

So the two rows the rule names for refusals, S1 and S10, explain every pattern that moves. The two costs below need an answer.

## 3. Finding 1: short matches would use about 33 times the fuel

This family's matcher charges what a match used, to the unit. The library is paid in whole blocks of 512 before it works, and nothing is given back. Decision D8 accepted that, "with the over-charge below
one block documented", but its size was not known: nearly every match in ordinary programs is far below one block. A program that calls `exec` in a loop would spend about 520 units a turn where it spends
about 32 now, and one with a tight fuel allowance would stop where it completes today.

**A remedy that needs no change of the library: a first try.** The library also takes a step ceiling. The adapter charges 64 units, and runs the match with a ceiling of 64 steps and no meter. If it ends, that is the
answer. If it reaches the ceiling, it is run again from the start with the meter, as decided. Measured on the same patterns:

| First try of | Ends there | Mean fuel over short and long texts |
|---|---|---|
| None | | 2,731 |
| 32 | 71 % | 2,413 |
| **64** | **83 %** | **2,382** |
| 128 | 88 % | 2,417 |

- No first try that ended gave another answer.
- The work is never more than the charge: 64 steps are paid before 64 are done, and a second run pays for itself.
- A short match then costs 80 units with the call's own 16, against 32 today.
- Compiling can do the same with the library's compile budget: 80 % of the patterns end within 64 units.

## 4. Finding 2: a pattern in a loop is compiled each time

A literal builds a new `RegExp` each time it is evaluated, and so is compiled each time. That cost 0.7 µs and would cost 16 µs. A compiled pattern of the library never changes and can be shared, so the realm can keep
the last ones: a look-up took 0.07 µs. **The fuel must not depend on it.** The entry keeps the units its compilation was charged, and a hit charges the same, so a program's fuel stays the same whatever else
ran before it.

## 5. The adapter's rules

| Point | Rule |
|---|---|
| **Match** | Offsets are written into an array of the match's own; no text is made until the script reads one |
| **Fuel** | The meter is the engine's `Charge`. What it throws passes through the library unchanged |
| **Ceilings** | 1,048,576 frames and 2,097,152 trail cells, the library's `Engines` values (D10). A match that reaches one ends in `JsAbort(Exhausted)`, as today |
| **Nesting** | 512 (D7). A deeper pattern is a `SyntaxError`, as today |
| **A start inside a surrogate pair** (`u`, `v`) | The adapter steps back to the pair before it calls, as today. A match that is not empty then reports its index and text from `lastIndex` (row M4). An empty one stays as it is today (D41) |
| **Sticky** | The `y` flag becomes the call's `anchored` argument, as today |
| **Duplicate names** | `groups` and `indices.groups` take each name once, in the library's order, from the group that took part |
| **Flags** | `RegexFlagsText` parses and prints them. The two refusals keep their text |
| **`source` and `RegExp.escape`** | The library's `RegexEscaper`, with the engine's string length as its limit |

## 6. The commits

**All of it lands by one pull request**, since the rule compares the merge with the state just before it. The commits on the branch:

| Commit | What |
|---|---|
| **Before the branch** | On `main`: the rule's revision, this design, and the two comparison scripts the rule wants committed before a base run (part A's table and part D's comparison) |
| **0. Admission** | One line: `regexp-duplicate-named-groups` joins the admitted proposals. **Every base run is taken here:** test262 in both forms on GitHub, and parts B, C, D and E here |
| **1. The package** | `Broiler.Regex` in the allow-list with its pin and hash, for the runtime and the compiler. Nothing uses it yet |
| **2. The runtime** | The adapter, the first try and the store of compiled patterns; `exec`, `replace` and `split` onto it; then flags, `source` and `escape`. Tests for rows S1, S8a, S10, M4, M7 and T3 |
| **3. The compiler** | The literal validator, with the same diagnostic code and place |
| **4. The deletion** | The matcher and its public types; the lines of the API baseline; the register of deleted members; the fuzz session, its control and rule N18's guard moved to the adapter |
| **5. Records** | The profile's decision record, `HUMAN_REVIEW.md`, the assurance manifest, and the notes that name the old matcher |

**After each of 1 to 4**: every test project; the comparison of section 2 for commit 2; and a run of test262's regular-expression directories, held to the state before. **After the merge**: the rule's after
runs, with the merge behind each difference.

**What a program will notice**: duplicate group names work; three rare patterns are accepted; `index` after a `lastIndex` inside a surrogate pair, and a back-reference to half a pair, follow the
specification; `source` prints `[/]` and an escaped line terminator; and the text of a `SyntaxError` changes. Fuel changes as section 3 says.

## 7. The questions, each answered with option 1

| Answer | Taken |
|---|---|
| **232a** (Q-1) | A first try of 64 steps |
| **233a** (Q-2) | The last 128 compiled patterns kept in each realm, with the same fuel on a hit |
| **234a** (Q-3) | `0.1.0-preview.6` |
| **235a** (Q-4) | The library's text behind today's opening |
| **236a** (Q-5) | Commits 0 to 5 in one pull request |
| **237a** (Q-6) | `main` is held as soon as the rule and this design are on it |

**Q-1: the fuel of short matches.**
1. **A first try of 64 steps** (recommended): no change of the library, and most matches stay near today's cost.
2. The library's blocks alone, as D8 has it. Simpler by about 20 lines; short matches cost about 33 times as much.
3. A change of `Broiler.Regex`, so that it charges what it used. The cleanest in the end, but it needs a new version of the library first, and its own evidence.

**Q-2: compiled patterns in a loop.**
1. **Keep the last 128 in each realm**, for patterns of up to 1,024 characters, with the same fuel on a hit (recommended).
2. Keep none. A literal in a loop becomes about 16 µs slower at each turn.

**Q-3: the library's version.** Both engines in one process must use the same one, and a `0.1` preview does not say when its surface breaks (D12's open point).
1. **`0.1.0-preview.6`, the version Broiler.JS names** (recommended), with a line in both repositories' release notes that the two move together.
2. Wait for a later version.

**Q-4: the text of a refusal**, as in `new RegExp("(")`.
1. **The library's English text** behind today's "Invalid regular expression: /(/: " (recommended).
2. Our own text for each of its codes. Only the wording would differ.

**Q-5: the split.**
1. **Commits 0 to 5 as above, in one pull request** (recommended).
2. A pull request for each. The rule would need to be changed for it.

**Q-6: when `main` is held.** From commit 0 to the merge nothing else may be merged into Broiler.VM's `main`, or the base runs are taken again. I expect that to be short, but the test262 runs alone take over an hour each time.
1. **Hold it as soon as the rule and this design are on `main`** (recommended). The results of your lane sessions wait on a branch; they need nothing from `main`.
2. After the lane sessions are taken and merged.

## 8. Risks

- **Back-references.** The library pays for the length it compares, and this matcher does not: `/^(.+)\1$/u` on 1,080 characters used 2,709 units and would use 440,832. A test262 file that runs out for this must pass at ten
  times the allowance, or part A is not met. None is known.
- **The library's fixed cost of compiling** also falls on each literal the compiler checks, about 16 µs each. For a script with a thousand literals that is 16 ms.
- **The measurement, part E,** may read not met. It is no clause of the gate, and D19 records it as the price of a bounded matcher.
