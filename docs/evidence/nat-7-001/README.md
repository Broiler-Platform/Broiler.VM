<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-7-001

**What this is.** What stage NAT-7 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be shown: ordinary objects and arrays in memory this component
owns, read, written and made by emitted code.

**It is not complete yet.** The whole runs of test262 on the judged commit, the census, the memory and Octane are still being taken, and nothing is concluded here before they are in.

**What it is not.** Not a support claim, not accepted, and nothing here has been reviewed.

| File | What it holds |
|---|---|
| `speed-1/` | the first whole run taken under [the rule](../nat-0-001/decision-rule.md) with [the clause 3 of decision D9](../nat-6-002/proposed-clause-3.md), of `99d2085b`, with all its repetitions and its verdict |
| `bytecode-time.txt` | the bytecode form's time taken again for five of the programs whose median had moved in that run |
| `controls.log` | faults planted one at a time, and what the random programs said of each |
| `collector.txt`, `collector.patch` | the native form while the .NET collector runs at every entry to managed code, without pause, and at irregular moments; and the fault that was found that way |
| `native-form-windows-latest-9e543c73.log` | the hosted run that met that fault first |

A run under the rule was begun of `9e543c73` before that one and stopped when the fault became known. It had written nothing.
