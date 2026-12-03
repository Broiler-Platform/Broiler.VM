#!/usr/bin/env bash
# w17-bytes-redo.sh: W1-7, part B's retained bytes of the differing inputs at the after commit, written again (its own
# run.sh invocation, before part J). The first writing (ev/after/compare/bytes-after/, 57551 files, every file's sha256
# in bytes-after.files.sha256) lost most of its files when its hand compression raced with w17-after.sh's own
# compression loop. This writes them again with arm A's binaries (the after commit's Release build of W1-7, the same
# binaries) over a git archive of the after commit's parse corpus and test262 pin folder alone (the corpus's inputs,
# its manifest and the archive FindArchive finds), with the same keys, and checks every file against the first
# writing's hashes. The extract is deleted after.
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes/scripts/lib.sh
O=$EV/after; X=$O/compare; ST=$O/status.txt; B=/home/user/w1-bytes-build; T=$B/tree
note "bytes-redo start; $(free_mib) MiB free"
[ ! -e $B ] || { note "REFUSED: $B exists"; exit 3; }
mkdir -p $T; git -C $REPO archive --format=tar $AFTER src/tests/corpus/parse-1 src/tests/conformance/pins | tar -xf - -C $T
M=$T/src/tests/corpus/parse-1/corpus.manifest
rm -rf $X/bytes-after-redo
dotnet $ARMA/Broiler.VM.Composition.JavaScript.SliceCompiler.dll --parse-corpus $M $X/bytes-after-redo-selected.tsv.gz --populations B1,B2,B3,B4,B5 --workers 1 --select $X/keys-base-after.tsv --write-bytes $X/bytes-after-redo > $O/logs/bytes-after-redo.out.txt 2> $O/logs/bytes-after-redo.err.txt; rc=$?
note "bytes-after-redo rc=$rc"
( cd $X/bytes-after-redo && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $X/bytes-after-redo.files.sha256
cmp -s $X/bytes-after.files.sha256 $X/bytes-after-redo.files.sha256 && r="identical" || r="DIFFER"
zcmp -s $X/bytes-after-selected.tsv.gz $X/bytes-after-redo-selected.tsv.gz && s="identical" || s="DIFFER"
echo "bytes-after-redo: $(find $X/bytes-after-redo -type f | wc -l) files; every file's sha256 against the first writing's (bytes-after.files.sha256): $r; selected report against the first's: $s" >> $X/bytes.txt
note "bytes-after-redo: files $r, selected report $s"
mv $X/bytes-after.tar.gz $X/bytes-after-partial.tar.gz
( cd $X && mv bytes-after-redo bytes-after && tar --sort=name --mtime=@0 --owner=0 --group=0 -cf - bytes-after | gzip -9n > bytes-after.tar.gz && rm -rf bytes-after )
( cd $X && sha256sum bytes-*.tar.gz bytes-*-selected*.tsv.gz bytes-*.files.sha256 ) > $X/bytes.sha256
rm -rf $B; note "bytes-redo done; extract deleted; $(free_mib) MiB free"
exit $rc
