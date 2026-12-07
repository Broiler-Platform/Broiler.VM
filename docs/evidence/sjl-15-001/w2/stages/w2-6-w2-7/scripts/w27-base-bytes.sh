#!/usr/bin/env bash
# w27-base-bytes.sh: W2-7's base-bytes run (brief-w2-7.md "The runs" item 2): ONE run.sh invocation. Window 1's
# retake script wbb-base-bytes.sh (SCRATCH/sjl-rest/w1/ev/notes-r/scripts/, sha256 in predeclared-w27.md) adapted by
# paths: lib-w2.sh in place of lib.sh, the window-2 base 2e41affb, /home/user/w2-base-build/tree, arm B at
# /home/user/w2-armB/net10.0 checked against ev/base/armB-binaries-in-tree.sha256 (W2-6's list), the keys from W2-7's
# identity output (ev/after/compare/keys-base-after.tsv), and the outputs in ev/base-bytes/ (its own archive.txt,
# tree.sha256.gz, disk.txt, steps.tsv, status.txt, logs/), so that W2-6's records are not written over. One addition:
# if W2-7's identity wrote an empty keys file (no artifact differs), there are no base bytes to write; the run records
# that and archives nothing (window 1's script would have stopped on an empty file without saying why).
# In order: arm B checked against its list (else stop: a decision point); a clean full git archive of 2e41affb, docs/
# included (PR-5), by lib-w2.sh's archive() unchanged (its floor: 8192 MiB plus the tree's size before, 8192 after);
# a disk check (6144 + 1100 = 7244, window 1's figure); the base side's differing artifacts' bytes written by arm B's
# slice compiler over THIS tree's parse corpus, keyed by the identity output, one step (answer 35c's rerun on a
# failure); the per-file list written from the folder, the folder compressed, the archive's members checked against the
# list; the tree deleted. Not over the after tree (W1P:673, :678).
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w2/ev/notes/scripts/lib-w2.sh
SIDE=base-bytes; COMMIT=$BASE; B=/home/user/w2-base-build; T=$B/tree; O=$EV/base-bytes; L=$O/logs; ST=$O/status.txt
KEYS=$EV/after/compare/keys-base-after.tsv
[ ! -e $O/steps.tsv ] || { echo "REFUSED: $O already holds a run"; exit 3; }
mkdir -p $O $L; : > $O/steps.tsv
[ -f $EV/after/DONE ] && [ -d $ARMB ] && [ -f $KEYS ] || { note "W2-7's after run not done, arm B missing or no keys file: nothing run"; exit 3; }
note "start $SIDE $COMMIT pid $$; keys $(sha256sum $KEYS | cut -d' ' -f1) ($(wc -l < $KEYS) lines)"
echo "keys $KEYS sha256 $(sha256sum $KEYS | cut -d' ' -f1), $(wc -l < $KEYS) lines" > $O/keys.txt
( cd $ARMB && sha256sum -c --quiet $EV/base/armB-binaries-in-tree.sha256 ) && echo "arm B at $ARMB: every file's sha256 equals ev/base/armB-binaries-in-tree.sha256 ($(wc -l < $EV/base/armB-binaries-in-tree.sha256) files listed, $(find $ARMB -type f | wc -l) on disk)" > $O/armB-check.txt || { echo "ARM B HASH CHECK FAILED" > $O/armB-check.txt; note "STOP: arm B differs from its list"; exit 3; }
if [ ! -s $KEYS ]; then note "the keys file is empty: no artifact differs, so no base bytes are written; no archive taken"; echo "no differing keys: no bytes written" > $O/bytes.txt; ( cd $O && find . -type f ! -name hashes.txt ! -path './logs/*' | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/hashes.txt; echo DONE > $O/DONE; exit 0; fi
archive $COMMIT $T $O || exit 3
M=$T/src/tests/corpus/parse-1/corpus.manifest
f=$(free_mib); echo "$(date -u +%FT%TZ) before the base bytes: $f MiB free; needed 6144 + 1100 = 7244 (PR-15's 6 GiB floor)" >> $O/disk.txt
[ "$f" -ge 7244 ] || { note "STOP bytes: $f MiB free, under 7244"; rm -rf $B; exit 3; }
f_bytes_base() { dotnet $ARMB/Broiler.VM.Composition.JavaScript.SliceCompiler.dll --parse-corpus $M $O/bytes-base-selected$SUF.tsv.gz --populations B1,B2,B3,B4,B5 --workers 1 --select $KEYS --write-bytes $O/bytes-base$SUF; }
step bytes-base f_bytes_base; rc=$?
for d in $O/bytes-base $O/bytes-base-rerun; do [ -d "$d" ] || continue
  n=$(basename $d)
  ( cd $d && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/$n.files.sha256
  ( cd $O && tar --sort=name --mtime=@0 --owner=0 --group=0 -cf - $n | gzip -9n > $n.tar.gz )
  python3 -I $NS/tar-members-sha256.py $O/$n.tar.gz > $O/$n.members.tmp
  if cmp -s $O/$n.files.sha256 $O/$n.members.tmp; then m=equal; else m=DIFFER; fi
  echo "$n: $(find $d -type f | wc -l) files, $(du -sm $d | cut -f1) MiB uncompressed; the archive's members against $n.files.sha256: $m" >> $O/bytes.txt
  rm -f $O/$n.members.tmp
  [ "$m" = equal ] && rm -rf $d || note "KEPT $d: its archive's members differ from its per-file list"
done
( cd $O && sha256sum bytes-*.tar.gz bytes-*-selected*.tsv.gz bytes-*.files.sha256 ) > $O/bytes.sha256
{ echo "archive files that differ from the archive after every step:"; ( cd $T && zcat $O/tree.sha256.gz | sha256sum -c 2>&1 | grep -v ': OK$' ); echo end; } > $O/tree-compare.txt
rm -rf $B; note "tree $B deleted; $(free_mib) MiB free"
( cd $O && find . -type f ! -name hashes.txt ! -path './logs/*' | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/hashes.txt
echo DONE > $O/DONE
exit $rc
