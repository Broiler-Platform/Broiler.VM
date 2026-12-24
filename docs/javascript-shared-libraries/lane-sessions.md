# The sessions on the measuring lane

**Written 2026-12-24.** Five measurements wait for the owner's workstation, lane `win-x64-r7-5800x`. This page says which can start, with their commands. It changes no rule: where it
and a rule differ, the rule holds.

| Measurement | Gate clause | Can it start? |
|---|---|---|
| **SJL-14, part I**: parsing | SJL-14's clause 6 | Yes: its collector is filed |
| **SJL-15, part J**: compiling | None | Yes: its collector is filed. It was run to its end in a container on 2026-12-24, with the base commit in both arms and one repetition |
| **SJL-3, part C**: Broiler.VM's numbers, the third and last run | SJL-3's clause 13 | No: its revised rule asks for a lane collector, which is not written |
| **SJL-11.5, part B**: regular expressions | None | No: no collector is written |
| **SJL-7, part B**: Unicode | None | No: the filed collector writes a local, void run, and the arms at today's code are not named |

SJL-14's part I holds a gate, so it is the one to take first.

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
git clone -c core.autocrlf=false https://github.com/chromium/octane ../octane
git -C ../octane checkout 570ad1ccfe86e3eecba0636c8f932ac08edec517
```

## SJL-14, part I

```sh
python -X utf8 docs/evidence/sjl-14-001/collect-part-i.py --lane win-x64-r7-5800x --base-tree ../js-14-base --after-tree ../js-14-after --octane ../octane --scratch ../lane-scratch --out docs/evidence/sjl-14-001
```

## SJL-15, part J

```sh
python -X utf8 docs/evidence/sjl-15-001/collect-part-j.py --lane win-x64-r7-5800x --base-tree ../js-15-base --after-tree ../js-15-after --after-commit 2e1c8ea9c66755170876636c436607248f0029fb --octane ../octane --out docs/evidence/sjl-15-001
```

## After a session

- `summary.tsv` in the new folder below `measurement/` has N and D for each workload. A workload meets its line where D is at most N, and `conditions.tsv` must read `True` in every row.
- If the first run would read met, the whole command is taken again with `--folder win-x64-r7-5800x-confirmation`.
- If a script stops, its folder is kept and renamed so that its name says it stopped, and the run starts again from the beginning.
- The new folders are committed as they are and pushed on a branch.
