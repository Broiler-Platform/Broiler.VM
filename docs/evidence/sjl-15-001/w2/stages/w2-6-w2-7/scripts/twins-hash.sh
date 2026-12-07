#!/usr/bin/env bash
# twins-hash.sh <slice compiler dll> <arm> <output folder> (W2-6 at the base with arm B, W2-7 at the after commit with
# arm A): answer 39a's twin artifact hashes, reading PR-W2-14, a record step and no part G run (R0:245-247). The method
# is the one the window-1 rehearsal took (SCRATCH/sjl-rest/w1/rehearsal/scripts/side.sh, step twin-artifacts), and the
# window-2 rehearsal took again: --measure-compile over SCRATCH/sjl-rest/w1/rehearsal/twin-workloads (the fuel-parity
# twins of src/tests/forms/wide renamed <stem>-small.js, with their controls; its README says so), --arm <arm>
# --runtime, untimed "before"/"after"/"condition" lines carrying each twin's outcome, diagnostics, artifact SHA-256 and
# length. The workloads folder's own hash list (twin-workloads.sha256) is checked before and after; the run's whole
# output is kept as twin-artifacts.txt, and the condition lines as twin-hashes.tsv (file, goal, outcome, diagnostics,
# sha256, length). Run inside the locked run as one of its steps; the time lines of --measure-compile are kept, read
# only, never judged (PR-14).
set -u
dll=$1; arm=$2; out=$3
TW=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/rehearsal/twin-workloads
mkdir -p "$out"
( cd "$TW" && sha256sum -c ../twin-workloads.sha256 ) > "$out/workloads-check-before.txt" 2>&1 || { echo "twin-workloads hash list does not verify"; exit 6; }
dotnet "$dll" --measure-compile "$TW" --arm "$arm" --runtime > "$out/twin-artifacts.txt" 2> "$out/twin-artifacts.stderr.txt"; rc=$?
( cd "$TW" && sha256sum -c ../twin-workloads.sha256 ) > "$out/workloads-check-after.txt" 2>&1 || { echo "twin-workloads changed during the step"; exit 6; }
{ printf 'file\tgoal\toutcome\tdiagnostics\tsha256\tlength\n'; awk -F'\t' '$1=="condition"{print $2"\t"$3"\t"$4"\t"$5"\t"$6"\t"$7}' "$out/twin-artifacts.txt"; } > "$out/twin-hashes.tsv"
n=$(($(wc -l < "$out/twin-hashes.tsv") - 1))
echo "measure-compile rc=$rc; $n condition lines (twins and controls) in twin-hashes.tsv"
[ "$rc" -eq 0 ] && [ "$n" -eq 20 ] || exit 1
