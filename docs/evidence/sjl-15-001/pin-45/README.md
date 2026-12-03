# Bundle SJL-15-001, `pin-45/`: the vectors pin's move to corpus revision 45, its base and head runs

**Filed:** 2026-12-03, on the branch `vm-pin45`, before it merges, as [`pin-13/`](../pin-13/README.md) filed the pin
commit's runs. **What it is:** the checks of a move of this family's vectors pin, taken at no base or after commit of
either window. **It is not a run of this bundle's rule and decides nothing**
([`decision-rule-area.md`](../decision-rule-area.md): "A run at any other commit, a "before" output taken at the rule
commit among them, is not a run of this rule and decides nothing."). Nothing here is a verdict, and nothing is accepted.

**The move.** Corpus revision 45 merged in Broiler.JS as Broiler-Platform/Broiler.JS#1156,
`783e57592d09ac4410a169de6300fb8b7c9e7400` (head `5849a425e6765507e48171bec0aed86f2010ffc5`). Its row 45 retires this
family's four `divergence.broiler-vm` fields of the semantics area, every one: `semantics/annex-b/ab1/0005` (reason
`vm-ab1`, row AB1), which stays `impl-defined`, and `semantics/jumps/lb1/0001`, `0002` and `0003` (reason `vm-lb1`, row
LB1, JSD-0083's hand-off H20), which become `normative` again. They are the four changes part E lists in its class C1 at
window 1 ([the README](../README.md), "Part E: MET"), under the rule's "a divergence field that no longer holds is
retired by the next corpus revision (decision D61, the route the syntax vectors took)" (`decision-rule-area.md:221`).
This branch moves the pin from revision 44 to that merge, in its first commit, `f982aaeb`.

| | Before (revision 44) | After (revision 45) |
|---|---|---|
| Broiler.JS commit | `cc69a455740e57e4bdedcdf96603437cb41514b5` | `783e57592d09ac4410a169de6300fb8b7c9e7400` |
| `conformance/vectors` tree | `56b1bca203fc4a6e3ecd27e46d772cfa01fc3c0b` | `5b224dca66cb76713d76407e0a5957c0ddfb05b4` (also `5849a425`'s) |
| `archive-sha256` | `33c3e4936039fce7abf8d4d3cbd8622b396ed7d62fb042ca2c8076422b44b572` (2,358,687 bytes) | `69edadd2138246c8d70cc182ebb464788da99efe03d54bb1dfc40efe9beb8c26` (2,360,714 bytes) |
| `content-sha256` | `783926efcef34ed1883d39b72243f818969fdc596107547bc9d43d9a8ef507a5` | `734b7d0608bfca28ac98e3f37b7ccd45994c27dce4fa83287d097dc06d0e528f` |
| files | 89 | 89 |

The archive was written with `git archive --format=tar.gz 783e5759 -- conformance/vectors
':(exclude)conformance/vectors/controls'` twice, the two copies byte-identical, and the second extracted into a fresh
directory and hashed there with the precedents' tool (`content-sha256` over each file's path below
`conformance/vectors/` and its SHA-256, sorted). The `content-sha256`, the count and the tree are those revision 45's
stage reported at `5849a425`; its `archive-sha256` differs from the one that stage took of `5849a425`'s archive, as a
`git archive` of another commit names that commit in the archive's header, and is this merge's own. Between the two
revisions only the semantics area's `annex-b.vectors` and `jumps.vectors` and the revision log change; no vector's
`out`, `per-engine` field, script or id changes, and no vector is added or removed.

**When the move lands, read before anything was committed.** The plan has this move "a merge of its own, landing
before window 2's branch is cut (never inside window 2's window, R0:107)". Read at `82990052`: part E is the one part
whose population names the vectors pin, "every vector of the semantics area at the corpus revision
src/tests/vectors/pins pins at the window-1 base, which the pin commit moved to" (`decision-rule-area.md:217`), its
configuration "at the window-1 base and after commit"; the README reads it "judged at window 1 alone", and "What waits
for window 2" names "Every part's verdict but E's and G's (PR-1)". The header's "part H's engine-level vector runner"
(`:39`) names part E's tool. No other part's population, configuration, comparison or class, in the rule or its seven
dated revisions, reads the vectors pin or `vectors.pin`; the rule's "The commits" names the pin commit as an ancestor
of every base and a second pin commit only "If SJL-15.4 needs a later published version than SJL-15.3" (`:97-101`).
Part E's "How it is read" reads "this family's pin moves to them in the pin commit, before window 1's base, so no
product merge of this window carries them" (`:227-229`); revision 45 adds no vector, so no merge of window 2 carries
any. So no window-2 judgement reads the vectors pin, and no part compares window 2's base and after on a pin window 1 did not
hold. **The reading taken** (the session's, under the owner's direction of 2026-10-18): this move lands before window
2's base, and so in window 2's base and after commit alike. *Not taken:* hold the pin at revision 44 until SJL-15.4
merges.

## The runs

**How they were taken.** Each side is one run of one script, behind the lock and idle gate the session's runs share
(`SCRATCH/sjl-rest/s2/ev2/scripts/run.sh`), with at least 8 GiB plus the tree's size free before the archive: a
`git archive` of the whole tree of the commit, a Release build of the conformance root with `--disable-build-servers`,
and then, in the tree's root, under `TZ=UTC` with no `LANG`, `LANGUAGE` or `LC_ALL`, the engine-level vectors runner on
the pin that commit commits, `--vectors <its archive> --expect src/tests/vectors/pins/vectors.pin`, the report written
outside the tree; after the runs `tar -d` found the tree as the archive wrote it. Each log holds the commit, the tree,
the conformance root's digest, the pin's and the archive's digests, the host, the command, the runner's output, the exit
code and the wall time. Each report was written under the run's own name in the session's notes and is filed here
under the name below; the files are the same bytes.

| Run | Taken | Result | Files |
|---|---|---|---|
| Revision 44, the base | At `82990052` (Broiler-Platform/Broiler.VM#241, origin/main), on the pin it commits, 2026-12-03 from 13:26Z | 111,377 vectors: 111,316 match, 4 of them where the divergence no longer holds, 61 classified divergences, 0 unclassified differences; exit code 0 | [`run-base-revision-44.log`](run-base-revision-44.log), [`run-base-revision-44.tsv.gz`](run-base-revision-44.tsv.gz) |
| Revision 45 | At `f982aaeb`, this branch's pin move, on the pin it commits, 2026-12-03 from 13:33Z | 111,377 vectors: 111,316 match, none where a divergence no longer holds, 61 classified divergences, 0 unclassified differences; exit code 0 | [`run-revision-45.log`](run-revision-45.log), [`run-revision-45.tsv.gz`](run-revision-45.tsv.gz) |
| Its negative control | The same, with `--mutate semantics/named-evaluation/ne1/0001`, as `pin-13/`'s | 111,315 match, 61 classified divergences, 1 unclassified difference, the mutated vector; exit code 1 | [`run-negative-control-revision-45.log`](run-negative-control-revision-45.log), [`run-negative-control-revision-45.tsv.gz`](run-negative-control-revision-45.tsv.gz) |

The 18 vectors whose `out` is a status are skipped in each run and named in its summary line. The 61 classified
divergences at both are this family's fields of the regular-expression area, which its SJL-11.4 cut-over answers.

**Every moved verdict is attributed**, by [`compare-revision-45.py`](compare-revision-45.py), after `pin-13/`'s
`compare-revision-44.py`, whose output is [`comparison-revision-45.txt`](comparison-revision-45.txt):

- **Four verdicts move**, each from "match (divergence no longer holds)" to "match", and they are the four fields
  revision 45 retires: `semantics/annex-b/ab1/0005` (row AB1) and `semantics/jumps/lb1/0001`, `0002` and `0003` (row
  LB1). The three `lb1` vectors' class column moves from `divergence` to `normative`; `ab1/0005` stays `impl-defined`.
- **No other verdict, class, expected value or rendering moves**, and no vector is added or removed. Read record by
  record, the only fields that change between the revisions are those four `divergence.broiler-vm` fields and the three
  `lb1` vectors' class.
- **The negative control** reports the mutated vector as its one difference, and nothing else moves.

**Against revision 45's stage.** The base run's report is the one revision 45's stage took at the same commit over a
scratch pin of `b79b764b`'s corpus (its notes' `base/vm`), line for line, but for the report's corpus line, which names
the commit each pin names over the same `content-sha256`. The head run's report and its control's are those that
stage's verifier took at the same commit over a scratch pin of `5849a425`'s corpus, line for line, but for the same
line. Those runs are retained in the session's notes and in neither repository.

**The machine.** Each run's lowest free disk, sampled every five seconds: 8,579 MiB for the base and 8,452 MiB for the
head. To meet the floor of 8 GiB plus the tree's size before the head's archive, this branch's worktree, clean and all
committed at `f982aaeb`, was emptied of its checked-out files before the run and restored from that commit after it,
the form of the owner's answer 39d; the base run was taken before the worktree was made. During the head run's archive
step the session wrote, by hand and read-only, a `git archive` of `cc69a455`'s corpus into its notes for the
comparison: no build, test or run, and nothing in the run's tree, but not the "nothing by hand inside a lock" the
stage's brief asks; it is recorded here and in the session's notes. During the base run's archive step the session
also wrote, by hand and read-only, a copy of the ledger as `82990052` holds it (`git show`) into its notes: no build,
test or run, and nothing in the run's tree, and not the brief's "nothing by hand inside a lock" either. It was found in
review and is recorded here and in the session's notes, dated 2026-12-03. Two by-hand steps fell inside a lock, both
read-only `git`.

## Files

- the three runs, each a log and a report, [`compare-revision-45.py`](compare-revision-45.py) and
  [`comparison-revision-45.txt`](comparison-revision-45.txt);
- [`hashes.txt`](hashes.txt): the SHA-256 of every file here but itself, which `sha256sum -c` verifies.
