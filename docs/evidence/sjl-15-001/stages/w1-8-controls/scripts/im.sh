#!/usr/bin/env bash
# im.sh: W1-8 part 2 (brief-w1-13-controls.md): W1-5's hosted test262 artifacts imported and compared, outside any lock,
# before the first control run or after the last. (1) each zip copied unchanged into ev/hosted-import/<side>/ with its
# run.json, its sha256 checked against the brief's digest, extracted into its own new empty directory, imported.txt;
# (2) the hosted machine (PR-4) quoted from run.txt, the runners files, build-conformance.log and run.json; (3) the
# bundle's eng/compare-test262-forms.py (blob 48e3091a at both commits) from a clean git archive of the after commit, and
# the pinned suite (src/tests/conformance/pins/test262.pin's archived-at, from the same archive), its archive-sha256
# and file count checked, extracted into a new empty directory outside ev/; per pair --same-form on the decompressed
# merged reports (base as the control, after as the candidate) with --suite: the bytecode pair, and the native pair
# with --exempt-guest-loads. Counts only. ev/hosted/x, ev/hosted/tools and ev/hosted/cmp are not used.
set -u
SCRATCH=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad
EV=$SCRATCH/sjl-rest/w1/ev; IM=$EV/hosted-import; REPO=/home/user/vm-w1; AFTER=7661ae1e6af332e4c722496b685d379f3adb5930
WK=$SCRATCH/sjl-rest/w1/import-work
[ ! -e $IM ] && [ ! -e $WK ] || { echo "REFUSED: $IM or $WK exists"; exit 3; }
! ps -eo args= | grep -v grep | grep -q "s2/ev2/scripts/run.sh" || { echo "REFUSED: a gated run is going"; exit 3; }
mkdir -p $IM $WK
ST=$IM/status.txt; note() { echo "$(date -u +%FT%TZ) $*" >> $ST; }
note "start im.sh pid $$; $(df -m / | awk 'NR==2{print $4}') MiB free"
declare -A RUN=([base]=46869223939 [after]=46870807363) ART=([base]=15598466668 [after]=15599421537)
declare -A SHA=([base]=d7c5c583d348a9cfbf29b66d863adb5d4ee455e61decbc4de1ab1b9a03c30f2d [after]=35534ecd06cd524f0ccf9c6c4749ce2cd183d79874f640551fd0ec9bbf37dcfc)
for s in base after; do
  mkdir -p $IM/$s
  cp $EV/hosted/$s/test262-evidence.zip $EV/hosted/$s/run.json $IM/$s/
  got=$(sha256sum < $IM/$s/test262-evidence.zip | cut -d' ' -f1)
  [ "$got" = "${SHA[$s]}" ] || { note "STOP: $s zip sha256 $got, not ${SHA[$s]}"; exit 4; }
  X=$IM/$s/extracted; mkdir $X; unzip -q $IM/$s/test262-evidence.zip -d $X || { note "STOP: unzip $s"; exit 4; }
  { echo "# $s"
    echo "source run id ${RUN[$s]} (run.json id $(python3 -I -c 'import json,sys; print(json.load(open(sys.argv[1]))["id"])' $IM/$s/run.json)), artifact id ${ART[$s]}, artifact test262-evidence"
    echo "zip sha256 $got (brief: ${SHA[$s]}; equal), $(stat -c %s $IM/$s/test262-evidence.zip) bytes, copied from ev/hosted/$s/test262-evidence.zip (W1-5's download)"
    echo "run.json sha256 $(sha256sum < $IM/$s/run.json | cut -d' ' -f1)"
    echo "imported $(date -u +%FT%TZ); extracted into $s/extracted (new empty directory), $(find $X -type f | wc -l) files"
    echo "## files (path below extracted/, sha256)"
    ( cd $X && find . -type f | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum | awk '{print $2"  "$1}' )
    echo; } >> $IM/imported.txt
done
# ---- PR-4: the hosted machine, quoted
{ echo "# PR-4: the hosted machine of each W1-5 run, as its own files say it (file:line: quoted line)"
  for s in base after; do X=$IM/$s/extracted
    echo "## $s (run ${RUN[$s]})"
    python3 -I -c 'import json,sys; d=json.load(open(sys.argv[1])); [print("run.json: \"%s\": %s" % (k, json.dumps(d.get(k)))) for k in ("id","head_sha","path","event","conclusion","run_started_at","updated_at","run_attempt")]' $IM/$s/run.json
    grep -n -E '^(workflow run|tested commit|tested tree|forms|partition|allowance|suite pin|merging job|runners):' $X/run.txt | sed "s|^|extracted/run.txt:|"
    for r in wide-bytecode wide-native; do
      grep -n -E '^(# |image|machine|sdk|runner)' $X/$r.runners.txt | sed "s|^|extracted/$r.runners.txt:|"
      echo "extracted/$r.runners.txt: distinct images: $(grep '^image' $X/$r.runners.txt | sort | uniq -c | sed 's/^ *//' | tr '\n' ';'); distinct sdk: $(grep '^sdk' $X/$r.runners.txt | sort | uniq -c | sed 's/^ *//' | tr '\n' ';')"
    done
    grep -n -i -E 'sdk|\.NET|dotnet|version' $X/build-conformance.log | head -5 | sed "s|^|extracted/build-conformance.log:|"
    sed "s|^|extracted/test262-binary.txt: |" $X/test262-binary.txt
  done; } > $IM/pr4.txt
# ---- the comparison data
C=$IM/compare; mkdir -p $C; TD=$WK/tool; SD=$WK/suite; RD=$WK/reports; mkdir -p $TD $SD $RD
git -C $REPO archive --format=tar $AFTER -- eng/compare-test262-forms.py src/tests/conformance/pins/test262.pin src/tests/conformance/pins/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e.tar.gz | tar -xf - -C $TD
PIN=$TD/src/tests/conformance/pins/test262.pin; TOOL=$TD/eng/compare-test262-forms.py
want=$(sed -n 's/^archive-sha256 //p' $PIN); arch=$TD/$(sed -n 's/^archived-at //p' $PIN); got=$(sha256sum < $arch | cut -d' ' -f1)
{ echo "# the tool and the suite, from a clean git archive of the after commit $AFTER ($(date -u +%FT%TZ))"
  echo "tool eng/compare-test262-forms.py blob $(git -C $REPO rev-parse $AFTER:eng/compare-test262-forms.py) (base: $(git -C $REPO rev-parse 61a9c37fd0369d14ee30bb95bc5633cc365f01de:eng/compare-test262-forms.py)), sha256 $(sha256sum < $TOOL | cut -d' ' -f1)"
  echo "pin src/tests/conformance/pins/test262.pin sha256 $(sha256sum < $PIN | cut -d' ' -f1); its lines:"; grep -v '^#' $PIN | grep -v '^$' | sed 's/^/  /'
  echo "suite archive $(basename $arch) sha256 $got; the pin's archive-sha256 $want; $([ "$got" = "$want" ] && echo equal || echo DIFFERS)"; } > $C/suite-and-tool.txt
[ "$got" = "$want" ] || { note "STOP: suite archive digest"; exit 4; }
tar -xzf $arch -C $SD
SU=$(find $SD -mindepth 1 -maxdepth 1 -type d | head -1)
n=$(find $SU -type f | wc -l)
cs=$(python3 -I -c 'import hashlib,os,sys
r=sys.argv[1]; ps=sorted(os.path.relpath(os.path.join(d,f),r) for d,_,fs in os.walk(r) for f in fs)
h=hashlib.sha256()
for p in ps: h.update((p+"\n"+hashlib.sha256(open(os.path.join(r,p),"rb").read()).hexdigest()+"\n").encode())
print(h.hexdigest())' $SU)
{ echo "suite extracted: $n files (the pin's files: $(sed -n 's/^files //p' $PIN)) under $(basename $SU)/, outside ev/, deleted after the comparisons"
  echo "content digest as the vectors pin describes its own (path LF sha256 LF, C-sorted): $cs; the pin's content-sha256 $(sed -n 's/^content-sha256 //p' $PIN); $([ "$cs" = "$(sed -n 's/^content-sha256 //p' $PIN)" ] && echo equal || echo 'not equal (this pin does not state its digest format; the file count and archive digest are the identity checks taken)')"
  for s in base after; do echo "$s run.txt suite pin line: $(grep '^suite pin:' $IM/$s/extracted/run.txt)"; done; } >> $C/suite-and-tool.txt
for s in base after; do for f in wide-bytecode wide-native; do zcat $IM/$s/extracted/$f.report.gz > $RD/$s-$f.report; done; done
( cd $RD && sha256sum *.report ) > $C/decompressed-reports.sha256
cmpone() { local lab=$1; shift; note "start $lab"; python3 -I $TOOL "$@" > $C/$lab.txt 2> $C/$lab.stderr.txt; local rc=$?; echo $rc > $C/$lab.exit.txt; note "end $lab rc=$rc"; }
cmpone same-form-bytecode $RD/base-wide-bytecode.report $RD/after-wide-bytecode.report --same-form --suite $SU
cmpone same-form-native $RD/base-wide-native.report $RD/after-wide-native.report --same-form --exempt-guest-loads --suite $SU
{ echo "# counts per pair (the tool's own lines; exit codes: 0 every difference admitted, 1 some not, 2 input refused)"
  for lab in same-form-bytecode same-form-native; do
    echo "## $lab: exit $(cat $C/$lab.exit.txt)"
    grep -E '^# [0-9]+ variants|^## \(|^# [0-9]+ difference|^# every|^# NOTE|^# same-form|^# reading|^#   (manifest|[0-9])' $C/$lab.txt
  done; } > $C/counts.txt
rm -rf $WK
note "work folder $WK deleted (suite extract, tool archive, decompressed reports); $(df -m / | awk 'NR==2{print $4}') MiB free"
( cd $IM && find . -type f ! -name hashes.txt | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $IM/hashes.txt
note "done"
