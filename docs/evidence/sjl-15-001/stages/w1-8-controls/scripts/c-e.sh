#!/usr/bin/env bash
# c-e.sh: W1-8, part E's control (R0:219): "a copy of one vector's expected outcome changed to this engine's opposite
# answer; the runner must report it as a difference; retained". The runner is the conformance root's vectors command
# as W1-6R/W1-7R ran it (lib.sh's f_vectors), with its negative control --mutate <id> (VectorsCommand.cs: after the
# pinned archive is verified, the named vector's expected `out` is changed to a different value of the same kind; the
# precedent is bundle sjl-13-001's part H control, --mutate syntax/scripts/ex0008/0001). The vector is
# semantics/arguments/ee0130/0001 (the semantics area, the rule's population; expected f64 2, this engine's answer at
# both commits), so the copy expects a value this engine does not give. Taken at the base and at the after commit
# (the configuration is "at the window-1 base and after commit"), each on a scratch copy (plan W1-8's shape) with the
# conformance root built alone. Shown if the report counts one difference and names the vector's verdict difference;
# otherwise rerun once on the same binaries (answer 35c). No code changes, so nothing to revert.
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes-c/scripts/ctl-lib.sh
begin e
VID=semantics/arguments/ee0130/0001
f_bcf() { dotnet build $CFP/Broiler.VM.Composition.JavaScript.Conformance.csproj -c Release --disable-build-servers -nologo; }
f_vc() { local pin=src/tests/vectors/pins/vectors.pin; env -u LANG -u LANGUAGE -u LC_ALL TZ=UTC dotnet $T/$CF --vectors "$(sed -n 's/^archived-at //p' $pin)" --expect $pin --report $O/vectors-control-$SIDE$SUF.tsv --mutate $VID; }
shown() { local r=$O/vectors-control-$SIDE$1.tsv; grep -q '^# difference: 1$' $r && awk -F'\t' -v id=$VID '$1 == id && $5 == "difference" { f = 1 } END { exit !f }' $r; }
for SIDE in base after; do
  [ $SIDE = base ] && C=$BASE || C=$AFTER
  T=$CB/e-$SIDE; archive_ctl $C $T $O || exit 3
  step build-$SIDE f_bcf
  ( cd $T/$CFP/bin/Release/net10.0 && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $O/binaries-Conformance-$SIDE.sha256
  once vectors-control-$SIDE f_vc
  cp $L/vectors-control-$SIDE.out.txt $O/vectors-control-$SIDE.log
  { echo "# $SIDE ($C): exit $(cat $L/vectors-control-$SIDE.exit.txt)"; grep -E '^#' $O/vectors-control-$SIDE.tsv; grep -F "$VID" $O/vectors-control-$SIDE.tsv; grep -E 'negative control|unclassified' $L/vectors-control-$SIDE.out.txt | cut -c1-400; } > $O/vectors-control-$SIDE-lines.txt
  if shown ""; then echo "$SIDE: shown: the report counts 1 difference and gives $VID the verdict difference" >> $O/shown.txt
  else
    echo "$SIDE: NOT shown as stated on the first run; answer 35c: the vectors command once more on the same binaries" >> $O/shown.txt
    SUF=-rerun; once vectors-control-$SIDE-rerun f_vc; SUF=""
    cp $L/vectors-control-$SIDE-rerun.out.txt $O/vectors-control-$SIDE-rerun.log
    shown -rerun && echo "$SIDE rerun: shown" >> $O/shown.txt || echo "$SIDE rerun: NOT shown" >> $O/shown.txt
  fi
  gzip -9n $O/vectors-control-$SIDE*.tsv
  rm -rf $T; note "tree $T deleted; $(free_mib) MiB free"
done
finish
