<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle nat-1-001

**What this is.** What stage NAT-1 of [the native execution roadmap](../../native-execution.roadmap.md) asks to be shown: the
x86-64 form of universal bytecode answering what the bytecode form answers, on both conventions it is emitted for,
and refusing by name where it cannot run.

**What it is not.** Not a support claim: no runtime identifier is claimed by it. Not accepted, and nothing here has been
reviewed. It says nothing about speed, and [bundle nat-0-001](../nat-0-001/README.md) says how little of a JavaScript
program this form emits.

| File | What it holds |
|---|---|
| `native-form-windows-latest.log` | the lane's job `native form (windows-latest)`: the Windows convention, executed for the first time |
| `native-form-ubuntu-24.04.log` | the same job on Linux: the System V convention |
| `test262-ubc-native.report.gz`, `test262-ubc.report.gz` | the whole pinned test262 suite in both forms, on Linux |
| `loads.txt` | how many times a program that keeps loading code may do so under each form's default allowances |

**Collected:** 2026-12-28. The two logs are from the pull request lane's run at Broiler.VM `09a3b0ff`, on GitHub's hosted machines,
of `python eng/check-native-form.py` with each of its steps. The reports and `loads.txt` are from a container on Linux x64 at the
same commit: the reports by `python3 eng/run-test262.py --suite <suite> --form <form> --jobs 3 --shards 48 --wall 15000`, and
`loads.txt` by running each of seven programs that load new source in a loop until the host stops them, with the command
line published as Native AOT. The directory the suite lay in is written `<scratch>` in the reports.

**What it shows.**

- **Both conventions answer what the bytecode form answers**: the fixture family's programs at every fuel ceiling tried,
  its primitives and its random programs; the pinned WebAssembly suite, with the same number of instructions executed in
  each form; the command line's acceptance rows; and a selection of test262. The two machines' logs agree with each
  other line for line but for the names of the convention.
- **The whole of test262** gives the same verdict on every variant in both forms on Linux, and the one
  [bundle ubc-x86-001](../ubc-x86-001/README.md) retains for it.
- **Every Octane benchmark finishes in the native form**, under a wall clock longer than the runner's for the slowest:
  `octane-census.txt` of [bundle nat-0-001](../nat-0-001/README.md) carries each one's exit code.
- **A program that keeps loading code** may do so at least as often in the native form as in the bytecode one, but for two
  programs that meet the bound on how many bytes one operation may load; the ledger's note on allowances says why. Either
  form allows at least as many as the profile's own container, which was the command line's default before 2026-12-28.
- **What cannot run is refused before it starts**: `native-unrunnable-refused` in either log, for the other convention and for
  memory that may not be made executable. The rows of `src/tests/cli/expected.txt` headed `[elsewhere]` hold a machine of
  another processor to the same, and the lane's arm64 cell runs them.

**What it does not show.** The Windows process ran with the system's shadow stack on and not in strict mode, so the log does not
show that every return in emitted code matches its call. Nothing here was run on a Native AOT or trimmed image on Windows,
and no whole run of test262 was made there.
