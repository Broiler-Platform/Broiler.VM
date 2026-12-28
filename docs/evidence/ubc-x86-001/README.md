<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle ubc-x86-001

**What this is.** The six composition roots that gained the universal bytecode's format or an emitter of it on
2026-12-28, and the two others whose catalog table names its contract version, which moved to 3 that day, each published three ways - framework-dependent, trimmed and self-contained, and Native AOT - with
what each image holds, the catalog table it prints, and what it answered when run. It moves no ledger row and
claims no clause of any gate.

**What it is not.** Not a support claim, and not accepted: nothing here has been reviewed. One RID, `linux-x64`;
the Windows convention of the x86-64 form is emitted and verified by the fixture's checks and **has not been
executed anywhere**. It says nothing about speed.

**Collected:** at the commit `identity.txt` names, from a clean clone, by `collect.py` in this directory:

```sh
python3 docs/evidence/ubc-x86-001/collect.py <out>
```

The two roots of the contract version were collected later the same day at the same commit, with
`--only execution --only polyglotcli`, and `identity.txt` is the first collection's.

`collect.py` was not in that commit; it was copied into the clone and excluded from its status. The publishes
treat warnings as errors and set `NuGetAudit=false`, because the machine's Native AOT compiler package carries a
published advisory. The compiler is a build tool, and no image contains it.

| File | What it holds |
|---|---|
| `identity.txt` | the commit, the SDK, the machine |
| `closure-<root>.txt`, `catalog-<root>.txt` | the non-framework assemblies of each mode, and the catalog table, which is the same in all three |
| `run-<root>.log` | every publish's exit code, and every run's output and exit code |
| `program.js` | the program the command line ran in its default form, with `--ubc`, and with `--ubc --native` |
| `test262-ubc.report.gz`, `test262-ubc-native.report.gz` | the whole pinned test262 suite in the bytecode and in the x86-64 form, every variant's verdict |
| `admitted-packages.json` | the shared packages the closures carry |

The runs are: the execution-only root's replay of `src/tests/corpus/js-1`, whose universal entries it runs with no
compiler in its image; the slice compiler's machine-code pipeline checks; the command line's three forms; the
fixture's checks, which compare the x86-64 form with the loop; and the WebAssembly harness, in the bytecode form and
with `--native`; the WebAssembly execution root's checks; and one script through the polyglot command line. The
conformance root is published and prints its table, and runs no suite here.

## The two test262 reports

Taken on 2026-12-28 at Broiler.VM `322a8503`, a later commit than the closures': it carries two repairs these runs'
predecessors led to, a delegated `yield*` that resumed a slot too high and an analysis whose cost grew faster than
the code. Each is one whole run by `eng/run-test262.py` with `--form ubc` or `--form ubc-native`, 100,000,000 units
of fuel and 15,000 ms per variant, on the machine `identity.txt` names.

The two reports hold the same verdict for every variant. Against the retained report of the profile's own native form
in [`native-floor-sysv`](../native-floor-sysv/README.md), which was taken under 5,000 ms per variant, every variant
has the same verdict except the tail-call ones that form fails and these pass. No floor is set or moved by them.
