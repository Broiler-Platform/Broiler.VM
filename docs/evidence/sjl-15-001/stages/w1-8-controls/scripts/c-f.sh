#!/usr/bin/env bash
# c-f.sh: W1-8, part F's control at window 1 (R0:236): "a scratch copy of the window-1 after commit in which the lowering
# throws on one model fact the wide seeds reach, and one of the window-2 after commit in which the slice static
# semantics throws on one model fact the slice seeds reach; each session must report a finding under its control;
# reverted, and each revert checked". Window 1's half: a scratch copy (plan W1-8's shape) of the after commit with
# patches/partf-control-wide.patch (JsModelView's constructor, the lowering's view of the model, throws when the model
# gives the program as strict: FactsOf(program).IsStrict). The wide session as W1-7R ran it (lib.sh's f_fuzz_wide, bundle
# sjl-13-001's part G seeds), findings to this control's folder. The four slice sessions (seeds 1-4) are also run under
# this control, as data only: the rule pairs the slice session with the window-2 control. In-tree findings are copied
# out and removed before the revert. Then patch -R, the file list against the clean archive's, the reverted tree built
# at W1-7R's path and its slice compiler binaries against W1-7R's arm A list, and the wide session on the reverted build.
set -u
source /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1/ev/notes-c/scripts/ctl-lib.sh
begin f
T=$CB/f; archive_ctl $AFTER $T $O || exit 3
CLEAN=$O/clean-f.files.sha256; PATCH=$NCS/patches/partf-control-wide.patch; cp $PATCH $O/
( cd $T && patch -p1 < $PATCH ) > $O/patch-apply.txt 2>&1 || { note "STOP: the patch did not apply"; exit 4; }
echo "patched content-sha256 $(treedigest $T)" >> $O/patch-apply.txt
step build f_build
grep -E 'warning [A-Z]+[0-9]+' $L/build.out.txt | sed "s|$T/||g; s/^ *//" | LC_ALL=C sort -u > $O/build-warnings.txt
gzip -9n -c $L/build.out.txt > $O/build.log.gz
f_fw() { dotnet $T/$SC --fuzz-wide src/tests/corpus/parse-1 --seeds docs/evidence/sjl-13-001/inputs/fuzz-seeds.txt --findings $O/wide-findings$SUF; }
f_fs() { dotnet $T/$SC --fuzz src/tests/corpus/js-1/source --seed $FSEED --iterations 2000; }
once fuzz-wide-control f_fw
sed "s|$T/||g" $L/fuzz-wide-control.out.txt | gzip -9n > $O/fuzz-wide-control.log.gz
summ() { { echo "# $1: exit $(cat $L/$1.exit.txt); FINDING lines $(grep -c 'FINDING at' $L/$1.out.txt)"; grep -E 'finding\(s\)|no finding' $L/$1.out.txt; grep -m3 'FINDING at' $L/$1.out.txt | cut -c1-400; } > $O/$1-lines.txt; }
summ fuzz-wide-control
for FSEED in 1 2 3 4; do
  once fuzz-slice-$FSEED-control f_fs
  cp $L/fuzz-slice-$FSEED-control.out.txt $O/fuzz-slice-$FSEED-control.log; summ fuzz-slice-$FSEED-control
done
shown() { grep -q 'FINDING at' $L/fuzz-wide-control$1.out.txt && ! grep -q 'broiler-js-wide-fuzz: no finding' $L/fuzz-wide-control$1.out.txt; }
if shown ""; then echo "shown: the wide session reports $(grep -c 'FINDING at' $L/fuzz-wide-control.out.txt) FINDING line(s); $(grep -E 'finding\(s\)' $L/fuzz-wide-control.out.txt | head -1)" > $O/shown.txt
else
  echo "NOT shown as stated on the first run; answer 35c: the wide session once more on the same binaries" > $O/shown.txt
  SUF=-rerun; once fuzz-wide-control-rerun f_fw; SUF=""
  sed "s|$T/||g" $L/fuzz-wide-control-rerun.out.txt | gzip -9n > $O/fuzz-wide-control-rerun.log.gz; summ fuzz-wide-control-rerun
  shown -rerun && echo "rerun: shown" >> $O/shown.txt || echo "rerun: NOT shown" >> $O/shown.txt
fi
echo "slice sessions under the window-1 control (data only): $(for s in 1 2 3 4; do echo -n "seed $s: $(grep -E 'finding' $L/fuzz-slice-$s-control.out.txt | tail -1 | sed 's/^ *//'); "; done)" >> $O/shown.txt
# in-tree findings out of the tree before the revert
{ echo "# in-tree findings after the sessions, $(date -u +%FT%TZ)"; ( cd $T && find . -maxdepth 6 -name '*fuzz-findings*' -newer $O/patch-apply.txt | while read d; do echo "$d $(find "$d" -type f | wc -l) files"; done ); echo "end of list"; } > $O/in-tree-findings.txt
( cd $T && find . -maxdepth 6 -type d -name '*fuzz-findings*' -newer $O/patch-apply.txt | while read d; do mkdir -p $O/in-tree-findings; cp -r "$d" $O/in-tree-findings/; rm -rf "$d"; done )
# ---- the revert
( cd $T && patch -R -p1 < $PATCH ) >> $O/patch-apply.txt 2>&1
echo "reverted content-sha256 $(treedigest $T)" >> $O/patch-apply.txt
revert_files $T $CLEAN f
revert_build $T f
SUF=""; f_fwr() { dotnet $T/$SC --fuzz-wide src/tests/corpus/parse-1 --seeds docs/evidence/sjl-13-001/inputs/fuzz-seeds.txt --findings $O/wide-findings-reverted; }
once fuzz-wide-reverted f_fwr
sed "s|$T/||g" $L/fuzz-wide-reverted.out.txt | gzip -9n > $O/fuzz-wide-reverted.log.gz; summ fuzz-wide-reverted
echo "reverted build: the wide session exit $(cat $L/fuzz-wide-reverted.exit.txt); $(grep -E 'finding' $L/fuzz-wide-reverted.out.txt | tail -1)" >> $O/shown.txt
finish
