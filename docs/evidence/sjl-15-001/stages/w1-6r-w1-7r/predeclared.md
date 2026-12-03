# W1-6R and W1-7R: what is declared before any run of the retake (brief-w1-12-retake.md, "Before any run", item 1)

Written before any retake run, before any build of the retake, and before any retake output exists. Bundle sjl-15-001,
window 1; base 61a9c37fd0369d14ee30bb95bc5633cc365f01de, after commit 7661ae1e6af332e4c722496b685d379f3adb5930.
Its sha256 and the time it was hashed are in predeclared.sha256 beside it. Nothing is added to this file after a run
is seen; a later note goes in a separate dated file and says when it was written.

## (a) Which runs are judged
The retakes are the judged W1-6 and W1-7: W1-6R (the base, 61a9c37f), W1-7R (the after commit, 7661ae1e), the
base-bytes run (61a9c37f's differing artifacts' bytes from a clean full archive of 61a9c37f with arm B's binaries,
keyed by W1-7R's identity output) and part J's run, each one locked run through
SCRATCH/sjl-rest/s2/ev2/scripts/run.sh. Their outputs are written to ev/base/ and ev/after/.
The first takings of stage wljmkc9cw (moved unchanged to ev/base-first/ and ev/after-first/; notes in ev/notes/) are
records only. They are not judged and do not stand in for any retake run.

## (b) The masks under which a retake output is compared with its first taking (these and nothing else)
1. Elapsed times and millisecond timings that tools and runs print (durations of a run, a step, a session, a compile).
2. Stack addresses (hex addresses in stack traces or object dumps).
3. Load-average lines.
4. File paths (absolute paths of the build tree, the suite extract, the output folders, the binaries' folder).
5. In .dll and .pdb files, the bytes of the embedded pdb path (and the pdb id/checksum bytes that follow from it),
   only if the build path differs from the first taking's.
6. Part J's timing columns: the compile-milliseconds field of each `time <arm> <file> <ms>` line in lanes.txt(.gz),
   and every column of summary.txt / runs.tsv that is computed from those times (Q, D, N, medians, spreads, run
   durations).
The masks the first stage's verifier used (ev/notes/verify-w1-11/summary.txt: "identical but timings", "but stack
addresses and timings", "but paths", "but elapsed", "but its load-average line", "dll/pdb bytes differ by the
embedded pdb path only") are items 1 to 5.

What is compared: each part's retained outputs, as the first taking's hash lists name them (build warnings and
summary, binaries lists, arm B/A binary hashes, part D's test summary, failed-test list and rule-message files,
checks.txt, parse-corpus runs, census outputs, identity and differing keys, determinism, both bytes archives' per-file
lists and selected reports, vectors, fuzz logs and findings, fuel-parity and twins, part I's catalogs, closures and
mstat hashes, part J's binaries lists, conditions and lane condition lines). The run records themselves (logs/, gate*/,
steps.tsv, status.txt, disk.txt, machine records, archive.txt's "made" time, hashes*.txt, failures.txt) record when
and on what a run was taken; they are listed, not compared.

## (c) Any other difference
Any difference between a retake output and its first taking that items 1 to 6 do not cover is recorded with both
outputs (paths and hashes, and the differing lines) and goes to the owner before judgement. It is not rerun to make it
go away. Answer 35c's one same-binary rerun applies only to a failure (a build or run that fails: a test, a row, a
crash, a step exiting other than 0 that is not a comparison tool's by-design exit), and whatever the rerun shows, the
failure is recorded and goes to the owner before judgement; no noise kind is added.
