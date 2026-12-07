#!/usr/bin/env bash
# w27-after.sh: W2-7, bundle sjl-15-001's judged local after run of window 2 at 4e86bdb4 (plan W2-7; brief-w2-7.md "The
# runs" item 1). ONE run.sh invocation wraps this whole script through wrap-w27.sh (PR-31: the lock
# /dev/shm/s2-gate.lock and the gate held from the first step to the last; nothing by hand inside it). Built from window
# 1's W1-7R script w17r-after.sh (SCRATCH/sjl-rest/w1/ev/notes-r/scripts/, sha256 in predeclared-w27.md) and W2-6's
# w26-base.sh, with lib-w2.sh (W2-6's, hashed again for W2-7). Window 1's steps that window 2 does not take are left out:
# part E's vectors (no part E run at window 2, R0:217-218) and part G's twins bisect (no part G run at window 2,
# R0:245-247; the twin artifact hashes are taken instead, PR-W2-14). In order:
#   tree    a clean full git archive of the after commit, docs/ included (PR-5), at /home/user/w2-after-build/tree, after
#           df -m / shows 8192 MiB plus the tree's size, and 8192 after it (lib's archive(), unchanged); the machine
#           recorded before every step (PR-3);
#   build   the solution in Release, --disable-build-servers (a failed build kept and built once more, answer 35c);
#   B/S/C   --parse-corpus B1..B5 runs 1 and 2 (one worker) and 3 (two workers, every input twice; R0:194), each with
#           its journal; --census over parse-1's inputs and over the pinned suite's test/ (its archive's digest checked
#           against test262.pin first);
#   compare identity (W2-6's base run 1 against this run 1, both censuses) and determinism (runs 1, 2, 3; population
#           this run 1) with the after tree's eng/compare-parse-corpus.py, data for W2-9, no reading here. Answer 37b:
#           a comparison tool's by-design exit 1 (differences exist) is its answer, so these two steps are run once
#           (cstep); an exit other than 0 or 1 is a failure and takes answer 35c's one rerun;
#   bytes   the after side's differing artifacts' bytes from THIS tree with THIS build (PR-15, R0:143), keyed by the
#           identity's --differing-keys, after a disk check (6144 + 1100 = 7244 MiB, window 1's figure); the per-file
#           list written from the folder, the folder compressed (tar --sort=name, gzip -9n), the archive's members
#           checked against the list (tar-members-sha256.py), the folder deleted only if equal;
#   part C  its window-2 reading inputs, "every input part S's after run accepted in B4" and "the four binding tables"
#           (R0:193, :196), are the B4 rows of runs 1, 2 and 3 as the rule's tool (the --parse-corpus mode) writes
#           them: outcome, sha256, length and the binding-table note, in run 1, run 2 and both compilations of run 3.
#           The three reports are retained whole; no extract is written inside the run;
#   checks  --checks --verbose once;
#   D       dotnet test of Broiler.VM.Architecture.Tests with BROILER_RULE_MESSAGES (judged later; recorded only here);
#   F       both fuzz sessions: --fuzz-wide with the seeds file, --fuzz seeds 1-4 x 2000;
#   twins   answer 39a's twin artifact hashes with arm A (twins-hash.sh, as W2-6 took them with arm B; PR-W2-14), a
#           record step, no part G run;
#   I       every JavaScript root (executiononly, slicecompiler, conformance, cli, polyglotcli) in Release, JIT,
#           trimmed and Native AOT, closure listed, one root at a time, each publish deleted after its run (window 1's
#           pubroot.py, byte for byte), the root's RID intermediates deleted after it; then the I7 union record beside
#           each closures folder (answer 39c; i7-union-w27.py, from the tree's eng/admitted_packages.py);
#   arm A   the slice compiler's Release output, hashed in the tree, compared with the list taken right after the build,
#           moved to /home/user/w2-armA/net10.0 and checked again (kept for part J);
#   J in    part J's inputs (the after commit's collector and workloads) by git archive into measurement-inputs/;
#   end     the archive's files compared with the archive after every step; journals compressed; the tree deleted;
#           hashes.txt over every retained file but logs/; DONE.
# Every step answers 35c through lib-w2.sh's step(): a failure is rerun once on the same binaries, both kept, listed in
# failures.txt for the owner before judgement. A run that cannot meet the floor stops (exit 3) and reports.
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes/scripts/lib-w2.sh
SIDE=after; COMMIT=$AFTER; B=/home/user/w2-after-build; T=$B/tree; O=$EV/after; L=$O/logs; ST=$O/status.txt
SUITEDIR=$B/suite; SUITE=$SUITEDIR/$PIN; BO=$EV/base
[ ! -e $O/steps.tsv ] || { echo "REFUSED: $O already holds a run"; exit 3; }
[ ! -e $ARMA ] || { echo "REFUSED: $ARMA exists"; exit 3; }
mkdir -p $O $L
[ -f $BO/DONE ] && [ -d $ARMB ] || { note "STOP: W2-6 not done or arm B missing"; exit 3; }
( cd $ARMB && sha256sum -c --quiet $BO/armB-binaries-in-tree.sha256 ) && echo "$(date -u +%FT%TZ) arm B at $ARMB: every file's sha256 equals ev/base/armB-binaries-in-tree.sha256 ($(wc -l < $BO/armB-binaries-in-tree.sha256) files listed, $(find $ARMB -type f | wc -l) on disk)" > $O/armB-check.txt || { echo "ARM B HASH CHECK FAILED" > $O/armB-check.txt; note "STOP: arm B differs from its list"; exit 3; }
cstep() { # cstep <label> <function>: a comparison tool's step (answer 37b): exit 0 or 1 is its answer; else 35c
  local lab=$1 fn=$2 rc rc2
  note "start $lab ($(free_mib) MiB free)"
  SUF=""; one "$lab" "$fn"; rc=$?
  note "end $lab rc=$rc"
  if [ $rc -le 1 ]; then note "$lab: exit $rc is the comparison tool's answer (answer 37b), not a failure; no rerun"; return 0; fi
  note "FAILED $lab rc=$rc: answer 35c, the same function once more on the same binaries ($lab-rerun)"
  SUF="-rerun"; one "$lab-rerun" "$fn"; rc2=$?; SUF=""
  note "end $lab-rerun rc=$rc2"
  printf '%s\t%s\trc=%s\trerun rc=%s\tlogs %s/{%s,%s-rerun}.*\n' "$(date -u +%FT%TZ)" "$lab" "$rc" "$rc2" "$L" "$lab" "$lab" >> "$O/failures.txt"
  return $rc
}
common_head
step parse-corpus-run1 f_pc1
step parse-corpus-run2 f_pc2
step parse-corpus-run3 f_pc3
step census-inputs f_census_inputs
sed "s|$T/||g" $L/census-inputs.out.txt > $O/census-inputs.txt
if suite_extract; then
  step census-test f_census_test
  sed "s|$SUITE/||g" $L/census-test.out.txt > $O/census-test.txt
  rm -rf $SUITEDIR
else note "suite digest mismatch: census-test not run"; fi
# ---- comparison data for W2-9 (no reading here), with the after commit's eng/compare-parse-corpus.py
X=$O/compare; mkdir -p $X
CMP=$T/eng/compare-parse-corpus.py; M=$T/src/tests/corpus/parse-1/corpus.manifest
sha256sum $CMP $M | sed "s|$T/||" > $X/tools.sha256
f_identity() { python3 -I $CMP identity $BO/parse-corpus-run1.tsv.gz $O/parse-corpus-run1.tsv.gz --manifest $M --census $BO/census-inputs.txt $O/census-inputs.txt --census $BO/census-test.txt $O/census-test.txt --out $X/identity-base-after$SUF.txt --differing-keys $X/keys-base-after$SUF.tsv; }
cstep identity f_identity
f_determinism() { python3 -I $CMP determinism $O/parse-corpus-run1.tsv.gz $O/parse-corpus-run2.tsv.gz $O/parse-corpus-run3.tsv.gz --population $O/parse-corpus-run1.tsv.gz --manifest $M --out $X/determinism-runs-1-2-3$SUF.tsv; }
cstep determinism f_determinism
if [ -s $X/keys-base-after.tsv ]; then
  f=$(free_mib); echo "$(date -u +%FT%TZ) before the after bytes: $f MiB free; needed 6144 + 1100 = 7244 (PR-15's 6 GiB floor)" >> $O/disk.txt
  if [ "$f" -ge 7244 ]; then
    f_bytes_after() { dotnet $T/$SC --parse-corpus $M $X/bytes-after-selected$SUF.tsv.gz --populations B1,B2,B3,B4,B5 --workers 1 --select $X/keys-base-after.tsv --write-bytes $X/bytes-after$SUF; }
    step bytes-after f_bytes_after
    for d in $X/bytes-after $X/bytes-after-rerun; do [ -d "$d" ] || continue
      n=$(basename $d)
      ( cd $d && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $X/$n.files.sha256
      ( cd $X && tar --sort=name --mtime=@0 --owner=0 --group=0 -cf - $n | gzip -9n > $n.tar.gz )
      python3 -I $NS/tar-members-sha256.py $X/$n.tar.gz > $X/$n.members.tmp
      if cmp -s $X/$n.files.sha256 $X/$n.members.tmp; then m=equal; else m=DIFFER; fi
      echo "$n: $(find $d -type f | wc -l) files, $(du -sm $d | cut -f1) MiB uncompressed; the archive's members against $n.files.sha256: $m" >> $X/bytes.txt
      rm -f $X/$n.members.tmp
      [ "$m" = equal ] && rm -rf $d || note "KEPT $d: its archive's members differ from its per-file list"
    done
    note "after bytes written and compressed; $(free_mib) MiB free"
    ( cd $X && sha256sum bytes-*.tar.gz bytes-*-selected*.tsv.gz bytes-*.files.sha256 ) > $X/bytes.sha256
  else note "STOP bytes: $f MiB free, under 7244; the after bytes are not written"; echo "after bytes not written: $f MiB free, under 7244" >> $X/bytes.txt; fi
else echo "no differing keys: no bytes written" > $X/bytes.txt; fi
step checks f_checks
sed "s|$T/||g" $L/checks.out.txt > $O/checks.txt; [ -f $L/checks-rerun.out.txt ] && sed "s|$T/||g" $L/checks-rerun.out.txt > $O/checks-rerun.txt
step partd f_partd
cp $L/partd.out.txt $O/rules/test.log; grep -E '^ *(Total tests|Passed|Failed|Skipped):' $L/partd.out.txt > $O/rules/test-summary.txt
grep -E '^ *Failed [A-Za-z]' $L/partd.out.txt > $O/rules/failed-tests.txt
fuzz_all
f_twins_hash() { bash $NS/twins-hash.sh $T/$SC A $O/twins$SUF; }
step twins-hash f_twins_hash
# ---- part I, one root at a time
P=$O/publication; mkdir -p $P
export NuGetAudit=false
for ROOTSLUG in executiononly slicecompiler conformance cli polyglotcli; do
  eval "f_pub_$ROOTSLUG() { python3 -I $NS/pubroot.py $T $P/closures\$SUF $ROOTSLUG; }"
  step publication-$ROOTSLUG f_pub_$ROOTSLUG
  rm -rf $T/artifacts/js-publish
  for d in $T/src/compositions/*/obj/Release/net10.0/linux-x64 $T/src/compositions/*/bin/Release/net10.0/linux-x64; do [ -d "$d" ] && rm -rf "$d"; done
  note "publication-$ROOTSLUG: publish folders and the root's RID intermediates deleted; $(free_mib) MiB free"
done
f_i7_union() { python3 -I $NS/i7-union-w27.py $T $(ls -d $P/closures* 2>/dev/null); }
step i7-union f_i7_union
{ echo "identity of part I's publication"; echo "commit $AFTER (a clean git archive, docs/ included; PR-5)"; echo "content-sha256 $(grep content-sha256 $O/archive.txt)"; echo "sdk $(dotnet --version)"; echo "machine $(uname -srm) cpus=$(nproc) $(. /etc/os-release; echo $PRETTY_NAME)"; echo "NuGetAudit=false (as bundle sjl-13-002's after/publication/ set it)"; } > $P/identity.txt
for f in $P/closures*/mstat-*.mstat; do [ -f "$f" ] && sha256sum "$f" | sed "s|$P/||" >> $P/mstat.sha256 && gzip -9n "$f"; done
# ---- arm A's binaries, kept outside the tree for part J
mkdir -p /home/user/w2-armA
( cd $T/$SCP/bin/Release/net10.0 && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/armA-binaries-in-tree.sha256
if cmp -s $O/armA-binaries-in-tree.sha256 $O/binaries-SliceCompiler.sha256; then pb="equal to the list taken right after the build (binaries-SliceCompiler.sha256)"; else pb="DIFFERENT from the list taken right after the build (binaries-SliceCompiler.sha256)"; fi
mv $T/$SCP/bin/Release/net10.0 $ARMA
( cd $ARMA && sha256sum -c --quiet $O/armA-binaries-in-tree.sha256 ) && echo "arm A moved to $ARMA, every file's sha256 unchanged ($(wc -l < $O/armA-binaries-in-tree.sha256) files, $(du -sm $ARMA | cut -f1) MiB); the in-tree list is $pb" > $O/armA.txt || echo "ARM A HASH CHECK FAILED; the in-tree list is $pb" > $O/armA.txt
note "$(cat $O/armA.txt)"
# ---- part J's inputs from the after commit
MI=$O/measurement-inputs; mkdir -p $MI
git -C $REPO archive --format=tar $AFTER docs/evidence/sjl-13-001/collect-measurement.py docs/evidence/sjl-13-001/inputs/workloads | tar -xf - -C $MI
{ echo "from $AFTER by git archive"; echo "collector blob $(git -C $REPO rev-parse $AFTER:docs/evidence/sjl-13-001/collect-measurement.py) (base $(git -C $REPO rev-parse $BASE:docs/evidence/sjl-13-001/collect-measurement.py))"; echo "workloads tree $(git -C $REPO rev-parse $AFTER:docs/evidence/sjl-13-001/inputs/workloads) (base $(git -C $REPO rev-parse $BASE:docs/evidence/sjl-13-001/inputs/workloads))"; } > $MI/inputs.txt
{ echo "archive files that differ from the archive after every step:"; ( cd $T && zcat $O/tree.sha256.gz | sha256sum -c 2>&1 | grep -v ': OK$' ); echo end; } > $O/tree-compare.txt
for j in $O/journal/*.journal; do [ -f "$j" ] && gzip -9nf "$j"; done
rm -rf $B; note "tree $B deleted; $(free_mib) MiB free"
( cd $O && find . -type f ! -name hashes.txt ! -path './logs/*' | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/hashes.txt
echo DONE > $O/DONE
