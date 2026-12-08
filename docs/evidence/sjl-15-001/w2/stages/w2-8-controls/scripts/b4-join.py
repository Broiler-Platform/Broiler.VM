#!/usr/bin/env python3
# b4-join.py: the two B4 comparisons window 2 needs that eng/compare-parse-corpus.py (blob 46ecf364) does not make.
# DRAFT of 2026-12-07 (W2-8 controls drafting stage; never run on a real report).
#
#   b4-join.py --tool CMP tables BASE AFTER --manifest M [--out F]
#       Per B4 compilation accepted on both sides, the binding table (the row's note) byte for byte, whatever the
#       artifact's hash does. compare-parse-corpus.py's `identity` reports a B4 row's `bindings` only when its hash and
#       length are equal (its lines 431-436), so a change that moves both the slots and the table, as control K2's
#       shuffle does (reading PR-W2-4), shows there as `artifact` alone. Exit 1 when any table differs, else 0.
#   b4-join.py --tool CMP determinism RUN1 RUN2 RUN3 --population AFTER --manifest M [--out F]
#       Part C at window 2 (R0:193, :196, :198): the population is every B4 compilation AFTER (part S's after run)
#       accepted; for each, the four results (run 1, run 2, the two of run 3) must be accepted with one hash, one
#       length and one binding table. compare-parse-corpus.py's `determinism` takes its population from B1 and B3 only
#       (its line 563), so it cannot read window 2's. Exit 1 when any compilation's four results differ, else 0.
# Both read the reports through the tool's own reader (Report, owed, held_to), loaded from the path given, so a report
# the tool would refuse is refused here (exit 2), and both hold every report to the manifest as the tool does.
import argparse
import importlib.util
import pathlib
import sys


def load(tool):
    # NO BYTECODE CACHE BESIDE THE TOOL: importing a file by path writes __pycache__/ next to it unless told not to,
    # and python3 -I ignores PYTHONDONTWRITEBYTECODE (found by this draft's own self-test, 2026-12-07, which wrote one
    # into a read-only worktree and removed it).
    sys.dont_write_bytecode = True
    spec = importlib.util.spec_from_file_location("compare_parse_corpus", tool)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def emit(out, lines):
    text = "".join(line + "\n" for line in lines)
    if out:
        pathlib.Path(out).write_text(text, encoding="utf-8", newline="\n")
    sys.stdout.write(text if not out else "".join(line + "\n" for line in lines if line.startswith("#")))


def tables(cpc, args):
    base, after = cpc.Report(args.base), cpc.Report(args.after)
    base.whole()
    after.whole()
    if base.covered != after.covered:
        cpc.refuse("the two reports cover different sub-populations")
    digest, every = cpc.owed(args.manifest, base.covered)
    for report in (base, after):
        cpc.held_to(report, args.manifest, digest, every)
    both = [key for key in base.order if key[1] == "B4"
            and base.rows[key].outcome == "accepted" and after.rows[key].outcome == "accepted"]
    differing = [key for key in both if base.rows[key].note != after.rows[key].note]
    with_hash = [key for key in differing
                 if (base.rows[key].sha256, base.rows[key].length) != (after.rows[key].sha256, after.rows[key].length)]
    lines = [
        "# b4-join tables (W2-8; bundle sjl-15-001 parts S and C at window 2); it decides no class",
        f"# base {base.path}",
        f"# after {after.path}",
        f"# manifest-sha256 {digest} (both reports checked against {args.manifest})",
        f"# B4 compilations accepted on both sides {len(both)}",
        f"# B4 compilations accepted on both sides whose binding table differs {len(differing)}",
        f"#   of which the artifact's hash or length also differs {len(with_hash)}",
        "id\tpopulation\tvariant\tform\tbase-table\tafter-table\tartifact-also-differs",
    ]
    for key in differing:
        lines.append("\t".join(key + (base.rows[key].note, after.rows[key].note,
                                      "yes" if key in with_hash else "no")))
    emit(args.out, lines)
    return 1 if differing else 0


def determinism(cpc, args):
    runs = [cpc.Report(path) for path in (args.run1, args.run2, args.run3)]
    population_report = cpc.Report(args.population)
    population_report.whole()
    digest, every = cpc.owed(args.manifest, population_report.covered)
    cpc.held_to(population_report, args.manifest, digest, every)
    for number, report in enumerate(runs[:2], start=1):
        if report.twice or report.workers != "1":
            cpc.refuse(f"{report.path}: run {number} is not a run with one worker")
    if not runs[2].twice or runs[2].workers != "2":
        cpc.refuse(f"{runs[2].path}: run 3 is not a --twice-concurrent report of two workers")
    for report in runs:
        report.whole()
        cpc.held_to(report, args.manifest, digest, every)
    population = [key for key in population_report.order
                  if key[1] == "B4" and population_report.rows[key].outcome == "accepted"]
    differing, one_two, three = [], 0, 0
    for key in population:
        four = [runs[0].rows[key], runs[1].rows[key], runs[2].rows[key], runs[2].second[key]]
        values = [(r.outcome, r.sha256, r.length, r.note) for r in four]
        if len(set(values)) != 1 or any(value[0] != "accepted" for value in values):
            differing.append((key, values))
        one_two += values[0] != values[1]
        three += values[2] != values[3]
    lines = [
        "# b4-join determinism (W2-8; bundle sjl-15-001 part C at window 2, R0:193-198); no class is admitted",
        f"# run 1 {runs[0].path} (one worker)",
        f"# run 2 {runs[1].path} (one worker)",
        f"# run 3 {runs[2].path} (two workers, every compilation twice concurrently)",
        f"# population {population_report.path}: the B4 compilations it accepted",
        f"# manifest-sha256 {digest} (every report checked against {args.manifest})",
        f"# B4 compilations in the population {len(population)}",
        f"# B4 compilations whose four results are not one accepted hash and one binding table {len(differing)}",
        f"#   of which run 1 and run 2 differ {one_two}",
        f"#   of which run 3's two compilations differ {three}",
        "id\tpopulation\tvariant\tform\trun-1\trun-2\trun-3a\trun-3b",
    ]
    for key, values in differing:
        lines.append("\t".join(key + tuple(" ".join(value) for value in values)))
    emit(args.out, lines)
    return 1 if differing else 0


def main():
    parser = argparse.ArgumentParser(description="The B4 comparisons of bundle sjl-15-001 at window 2 (W2-8).")
    parser.add_argument("--tool", required=True, help="eng/compare-parse-corpus.py, blob 46ecf364")
    commands = parser.add_subparsers(dest="command", required=True)
    one = commands.add_parser("tables")
    one.add_argument("base")
    one.add_argument("after")
    one.add_argument("--manifest", required=True)
    one.add_argument("--out")
    one.set_defaults(run=tables)
    two = commands.add_parser("determinism")
    two.add_argument("run1")
    two.add_argument("run2")
    two.add_argument("run3")
    two.add_argument("--population", required=True)
    two.add_argument("--manifest", required=True)
    two.add_argument("--out")
    two.set_defaults(run=determinism)
    args = parser.parse_args()
    return args.run(load(args.tool), args)


if __name__ == "__main__":
    sys.exit(main())
