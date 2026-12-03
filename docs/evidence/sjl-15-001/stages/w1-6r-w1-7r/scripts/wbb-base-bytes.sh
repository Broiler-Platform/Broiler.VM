#!/usr/bin/env bash
# wbb-base-bytes.sh: the retake's base-bytes run (brief-w1-12-retake.md, "Base bytes (one locked run)"): ONE run.sh
# invocation. A clean full git archive of 61a9c37f, docs/ included (PR-5), at /home/user/w1-base-build/tree, by lib.sh's
# archive() unchanged (its floor: 8192 MiB plus the tree's size before, 8192 after); arm B's binaries (W1-6R's base
# Release build, /home/user/w1-armB/net10.0) checked against ev/base/armB-binaries-in-tree.sha256; then the base side's
# differing artifacts' bytes written by arm B's slice compiler over this tree's parse corpus, keyed by W1-7R's identity
# output (ev/after/compare/keys-base-after.tsv), one step (answer 35c's rerun on a failure); a disk check before it
# (PR-15's 6 GiB floor); the per-file list written from the folder, the folder compressed, the archive's members
# checked against the list; the tree deleted. Outputs and run records in ev/base/bytes-run/ (its own archive.txt,
# tree.sha256.gz, disk.txt, steps.tsv, status.txt, logs/), so that W1-6R's own records are not written over.
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes/scripts/lib.sh
SIDE=base-bytes; COMMIT=$BASE; B=/home/user/w1-base-build; T=$B/tree; O=$EV/base/bytes-run; L=$O/logs; ST=$O/status.txt
KEYS=$EV/after/compare/keys-base-after.tsv
mkdir -p $O $L; : > $O/steps.tsv
[ -f $EV/after/DONE ] && [ -d $ARMB ] && [ -s $KEYS ] || { note "W1-7R not done, arm B missing or no keys: nothing run"; exit 3; }
note "start $SIDE $COMMIT pid $$; keys $(sha256sum $KEYS | cut -d' ' -f1) ($(wc -l < $KEYS) lines)"
echo "keys $KEYS sha256 $(sha256sum $KEYS | cut -d' ' -f1), $(wc -l < $KEYS) lines" > $O/keys.txt
( cd $ARMB && sha256sum -c --quiet $EV/base/armB-binaries-in-tree.sha256 ) && echo "arm B at $ARMB: every file's sha256 equals ev/base/armB-binaries-in-tree.sha256 ($(wc -l < $EV/base/armB-binaries-in-tree.sha256) files)" > $O/armB-check.txt || { echo "ARM B HASH CHECK FAILED" > $O/armB-check.txt; note "STOP: arm B differs from its list"; exit 3; }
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
