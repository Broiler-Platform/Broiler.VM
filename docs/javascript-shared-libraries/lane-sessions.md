# The sessions on the measuring lane

**Written 2026-12-24, last changed 2026-12-27.** Five measurements wait for the owner's workstation, lane `win-x64-r7-5800x`. This page says which can start, with their commands. It changes no rule: where it
and a rule differ, the rule holds.

| Measurement | Gate clause | Can it start? |
|---|---|---|
| **SJL-14, part I**: parsing | SJL-14's clause 6 | Yes: its collector is filed |
| **SJL-15, part J**: compiling | None | Yes: its collector is filed. It was run to its end in a container on 2026-12-24, with the base commit in both arms and one repetition |
| **SJL-3, part C**: Broiler.VM's numbers, the third and last run | SJL-3's clause 13 | Its collector is filed since 2026-12-24. It starts only if the machine still matches its record (below) |
| **SJL-11.5, part B**: regular expressions | None | Yes: its collector is filed since 2026-12-27 |
| **SJL-7, part B**: Unicode | None | Its collector is filed since 2026-12-27. It waits for the owner's answer on which commit is its arm A |

SJL-3's part C holds almost every later gate, and SJL-14's part I holds SJL-14's and SJL-15's. They are the two to take first.

## Before each session

- The lane as its record has it (Broiler.JS, `docs/evidence/lanes/win-x64-r7-5800x/`): mains power, the High performance plan, .NET SDK 10.0.404. If the machine has changed since, a new dated capture is filed first.
- `dotnet build-server shutdown`, and no other build, test, Claude session or busy program until the run ends.
- One measurement at a time. Part J takes hours: one pass over the three arms took about four minutes in the container with one repetition in each process, and the session takes nine passes with five.

## Checkouts

One clean checkout for each commit, made from a Broiler.JS clone with its `main` up to date:

```sh
git worktree add --detach ../js-14-base 69a8a13b
git worktree add --detach ../js-14-after 83a9bd82
git worktree add --detach ../js-15-base 18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d
git worktree add --detach ../js-15-after 2e1c8ea9c66755170876636c436607248f0029fb
git -c core.autocrlf=false worktree add --detach ../js-11-base 5429c4065e8b273e5c7965598b8a2f5490a8ad98
git -c core.autocrlf=false worktree add --detach ../js-11-after b2b226cd3158f0b7d990a3f4fecbe75b259b4fa1
git -c core.autocrlf=false worktree add --detach ../js-7-base 3916bd2b13f672239ae7a0e1498f98aff0c2f10d
git -c core.autocrlf=false worktree add --detach ../js-7-after 6563786ed18ee0f86f8c2ca94f969ccbc11387f0
git clone -c core.autocrlf=false https://github.com/chromium/octane ../octane
git -C ../octane checkout 570ad1ccfe86e3eecba0636c8f932ac08edec517
```

`core.autocrlf=false` is needed for SJL-11.5: its workloads are checked byte for byte, and Git for Windows otherwise changes their line endings at the base commit. The check
then refuses with "has SHA-256 … not …".

## SJL-3, part C

Taken once: there is no fourth run, whatever this one reads. From a full Broiler.VM clone with its `main` up to date, beside a Broiler.JS clone:

```sh
git worktree add --detach ../vm-a ebf93cd3e8fba11002f3da563b13b32ca54afe32
git worktree add --detach ../vm-b 0087e8d73ae3833200fa263b68f71db15b059a9c
```

First the check. It takes every refusal and builds both versions, and runs neither, so it can be repeated:

```sh
python -X utf8 docs/evidence/sjl-3-001/collect-lane.py --tree ../vm-a --base-tree ../vm-b --broiler-js ../Broiler.JS --check-only
```

**It refuses if the machine differs from its record of 2026-11-16** in anything but the time and the last boot: a Windows update, a new .NET SDK or runtime, a power setting. It then
prints the lines that differ. The rule sends that question back to the owner, and no run is taken.

Then the measurement:

```sh
python -X utf8 docs/evidence/sjl-3-001/collect-lane.py --tree ../vm-a --base-tree ../vm-b --broiler-js ../Broiler.JS
```

Its results are in `docs/evidence/sjl-3-001/measurement-win-x64-r7-5800x/`. The desktop programs left open are named in that folder's README, so they are noted down. It takes no confirmation run.

## SJL-14, part I

```sh
python -X utf8 docs/evidence/sjl-14-001/collect-part-i.py --lane win-x64-r7-5800x --base-tree ../js-14-base --after-tree ../js-14-after --octane ../octane --scratch ../lane-scratch --out docs/evidence/sjl-14-001
```

## SJL-15, part J

```sh
python -X utf8 docs/evidence/sjl-15-001/collect-part-j.py --lane win-x64-r7-5800x --base-tree ../js-15-base --after-tree ../js-15-after --after-commit 2e1c8ea9c66755170876636c436607248f0029fb --octane ../octane --out docs/evidence/sjl-15-001
```

## SJL-11.5, part B

First the check, which takes every refusal, builds both arms and compares their answers. It measures and writes nothing, so it can be repeated:

```sh
python -X utf8 docs/evidence/sjl-11-001/collect-lane.py --lane win-x64-r7-5800x --base-tree ../js-11-base --after-tree ../js-11-after --scratch ../lane-scratch --check-only
```

Then the measurement, the same command without `--check-only`:

```sh
python -X utf8 docs/evidence/sjl-11-001/collect-lane.py --lane win-x64-r7-5800x --base-tree ../js-11-base --after-tree ../js-11-after --scratch ../lane-scratch
```

## SJL-7, part B

Not before the owner has answered which commit is arm A, and a dated revision of the rule records it. The check first, then the measurement:

```sh
python -X utf8 docs/evidence/sjl-7-001/collect-lane.py --lane win-x64-r7-5800x --base-tree ../js-7-base --after-tree ../js-7-after --scratch ../lane-scratch --check-only
```

```sh
python -X utf8 docs/evidence/sjl-7-001/collect-lane.py --lane win-x64-r7-5800x --base-tree ../js-7-base --after-tree ../js-7-after --scratch ../lane-scratch
```

## After a session

- SJL-11.5's and SJL-7's results are in `measurement-win-x64-r7-5800x/` in their bundle, with the same `summary.tsv` and `conditions.tsv`. They take no confirmation run.

- For parts I and J: `summary.tsv` in the new folder below `measurement/` has N and D for each workload. A workload meets its line where D is at most N, and `conditions.tsv` must read `True` in every row.
- For parts I and J: if the first run would read met, the whole command is taken again with `--folder win-x64-r7-5800x-confirmation`.
- If a script stops, its folder is kept and renamed so that its name says it stopped, and the run starts again from the beginning.
- The new folders are committed as they are and pushed on a branch.
