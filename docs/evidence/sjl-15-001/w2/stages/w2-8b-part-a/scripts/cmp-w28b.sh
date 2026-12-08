#!/usr/bin/env bash
# cmp-w28b.sh: W2-8b Parts 1 (PR-4 record, completeness data) and 2 (the comparisons), outside every locked run, after
# both sides were imported by import-hosted.py into ev/hosted-import/w2/{base,after}/hosted/. Window 1's im.sh
# (82990052:docs/evidence/sjl-15-001/stages/w1-8-controls/scripts/im.sh) adapted: the zips are not copied here (the
# import did that); paths are window 2's; completeness data (reading A1's reads, as window 1's parta-reads.py takes them)
# is added; the gate lock is checked read-only at the start and at the end and recorded. Writes only
# ev/hosted-import/w2/compare/ (refused if it exists) and a work folder outside ev/ that it deletes:
#   pr4.txt                       the hosted machines (PR-4), quoted from run.json, run.txt, the runners files, the
#                                 build log and test262-binary.txt (file:line: quoted line)
#   completeness.txt              per side and form: shard logs present of 16, the run log's "exit code:" line, the
#                                 merged report's retention and coverage (<run>.test262.json), the binaries log's lists
#                                 and distinct lists; run.txt's checked lines. Data only.
#   suite-and-tool.txt            the tool's blob at both commits and its sha256; the pin's lines; the suite archive's
#                                 digest against the pin, its file count and content digest; each run.txt's pin line
#   decompressed-reports.sha256   the four merged reports, decompressed
#   same-form-{bytecode,native}.{txt,stderr.txt,exit.txt}   the tool's output, stderr, exit (37b: its exit is its answer)
#   counts.txt                    the tool's own count lines per pair. Counts only, no reading.
#   status.txt, hashes.txt        hashes.txt written after status.txt's last line
# The tool and the pinned suite come from a clean git archive of the after commit (eng/compare-test262-forms.py and the
# pin with its archived tarball), extracted into a new empty folder; run with python3 -I, extracted paths as arguments.
set -u
SCR=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad
EV=$SCR/sjl-rest/w2/ev; HI=$EV/hosted-import/w2; C=$HI/compare; REPO=/home/user/vm-w2ev
BASE=2e41affbd2bcb20e09823f260764af64671596b1; AFTER=4e86bdb4a11eee0899967b8c73d12bd502d8df5c
WK=$SCR/sjl-rest/w2/w28b-cmp-work
[ ! -e $C ] && [ ! -e $WK ] || { echo "REFUSED: $C or $WK exists"; exit 3; }
for s in base after; do [ -s $HI/$s/hosted/imported.txt ] || { echo "REFUSED: $s not imported"; exit 3; }; done
lockstate() { python3 -I -c 'import os,sys
p="/dev/shm/s2-gate.lock"
try: st=os.stat(p)
except FileNotFoundError: print("absent (not held)"); sys.exit(0)
for l in open("/proc/locks"):
  for f in l.split():
    if f.count(":")==2:
      a,b,c=f.split(":")
      try:
        if int(a,16)==os.major(st.st_dev) and int(b,16)==os.minor(st.st_dev) and int(c)==st.st_ino: print("HELD"); sys.exit(0)
      except ValueError: pass
print("present, not held")'; }
l0=$(lockstate); [ "$l0" != HELD ] || { echo "REFUSED: the gate lock is held"; exit 5; }
mkdir -p $C $WK
ST=$C/status.txt; note() { echo "$(date -u +%FT%TZ) $*" >> $ST; }
note "start cmp-w28b.sh pid $$; gate lock (read-only, /proc/locks): $l0; $(df -m / | awk 'NR==2{print $4}') MiB free"
declare -A RUN=([base]=47811371431 [after]=47824911442)
# ---- PR-4: the hosted machines, quoted
{ echo "# PR-4: the hosted machine of each W2-5 run, as its own files say it (file:line: quoted line); read as configured, no reading taken here"
  for s in base after; do X=$HI/$s/hosted/extracted
    echo "## $s (run ${RUN[$s]})"
    python3 -I -c 'import json,sys; d=json.load(open(sys.argv[1])); [print("run.json: \"%s\": %s" % (k, json.dumps(d.get(k)))) for k in ("id","head_sha","head_branch","path","event","status","conclusion","created_at","run_started_at","updated_at","run_attempt")]' $HI/$s/hosted/run.json
    grep -n -E '^(workflow run|dispatched ref|tested commit|tested tree|inputs|forms|partition|allowance|suite pin|merging job|runners):' $X/run.txt | sed "s|^|extracted/run.txt:|"
    for r in wide-bytecode wide-native; do
      grep -n -E '^(# |image|machine|sdk|runner|backend|native)' $X/$r.runners.txt | sed "s|^|extracted/$r.runners.txt:|"
      echo "extracted/$r.runners.txt: distinct images: $(grep '^image' $X/$r.runners.txt | sort | uniq -c | sed 's/^ *//' | tr '\n' ';'); distinct sdk: $(grep '^sdk' $X/$r.runners.txt | sort | uniq -c | sed 's/^ *//' | tr '\n' ';')"
    done
    grep -n -i -E 'sdk|\.NET|dotnet|version' $X/build-conformance.log | head -5 | sed "s|^|extracted/build-conformance.log:|"
    sed "s|^|extracted/test262-binary.txt: |" $X/test262-binary.txt
  done; } > $C/pr4.txt 2>&1
note "pr4.txt written"
# ---- completeness data (reading A1's reads, window 1's parta-reads.py's form), from the extracted files only
python3 -I - $HI > $C/completeness.txt 2>&1 <<'PY'
import json, os, re, sys, glob
HI = sys.argv[1]
print("# part A completeness data (sjl-13-001 part A's completeness, as R0:126 takes it; window 1's reading A1's reads), from the extracted files only; data, no reading")
for side in ("base", "after"):
    X = os.path.join(HI, side, "hosted", "extracted")
    run = open(os.path.join(X, "run.txt"), encoding="utf-8").read()
    print("## %s: %s" % (side, " | ".join(l for l in run.splitlines() if l.startswith(("tested commit", "dispatched ref", "tested tree", "inputs", "forms", "partition", "allowance", "merging job")))))
    for form in ("bytecode", "native"):
        p = "wide-" + form
        shards = sorted(glob.glob(os.path.join(X, "shards", p, "shard-*.log.gz")))
        names = [os.path.basename(s) for s in shards]
        expected = ["shard-%04d.log.gz" % i for i in range(16)]
        runlog = open(os.path.join(X, p + ".run.log"), encoding="utf-8", errors="replace").read()
        code = re.findall(r"^exit code: (\d+)", runlog, re.M)
        rep = json.load(open(os.path.join(X, p + ".test262.json"), encoding="utf-8"))
        ret, cov = rep.get("retention", {}), rep.get("coverage", {})
        bins = [l.split()[0] for l in open(os.path.join(X, p + ".binaries.log"), encoding="utf-8", errors="replace") if re.match(r"^[0-9a-f]{64}\s", l)]
        report_gz = os.path.join(X, p + ".report.gz")
        print("%s %s: shard logs %d of 16 (names shard-0000..0015 exactly: %s); run log exit code lines %s (last %s; admitted 0, 1, 4); retention retainable=%s reasons=%s; coverage whole=%s; binaries log %d lists, %d distinct; merged report %s present: %s" % (
            side, form, len(shards), names == expected, code, code[-1] if code else "none", ret.get("retainable"), ret.get("reasons"), cov.get("whole"),
            len(bins), len(set(bins)), p + ".report.gz", os.path.isfile(report_gz)))
PY
note "completeness.txt written"
# ---- the tool and the suite
TD=$WK/tool; SD=$WK/suite; RD=$WK/reports; mkdir -p $TD $SD $RD
PINF=src/tests/conformance/pins/test262.pin
ARCH=$(git -C $REPO show $AFTER:$PINF | sed -n 's/^archived-at //p')
git -C $REPO archive --format=tar $AFTER -- eng/compare-test262-forms.py $PINF $ARCH | tar -xf - -C $TD
PIN=$TD/$PINF; TOOL=$TD/eng/compare-test262-forms.py
want=$(sed -n 's/^archive-sha256 //p' $PIN); arch=$TD/$ARCH; got=$(sha256sum < $arch | cut -d' ' -f1)
tb=$(git -C $REPO rev-parse $BASE:eng/compare-test262-forms.py); ta=$(git -C $REPO rev-parse $AFTER:eng/compare-test262-forms.py)
{ echo "# the tool and the suite, from a clean git archive of the after commit $AFTER ($(date -u +%FT%TZ))"
  echo "tool eng/compare-test262-forms.py blob at the after commit $ta, at the base $BASE: $tb; $([ "$ta" = "$tb" ] && echo equal || echo DIFFER) (git rev-parse, outside any lock); sha256 of the archived copy $(sha256sum < $TOOL | cut -d' ' -f1); git hash-object of it $(git -C $REPO hash-object $TOOL)"
  echo "pin $PINF blob $(git -C $REPO rev-parse $AFTER:$PINF) (base: $(git -C $REPO rev-parse $BASE:$PINF)), sha256 $(sha256sum < $PIN | cut -d' ' -f1); its lines:"; grep -v '^#' $PIN | grep -v '^$' | sed 's/^/  /'
  echo "suite archive $ARCH (from the same archive) sha256 $got; the pin's archive-sha256 $want; $([ "$got" = "$want" ] && echo equal || echo DIFFERS)"; } > $C/suite-and-tool.txt
[ "$ta" = "$tb" ] || { note "STOP: the tool's blob differs between the commits"; exit 6; }
[ "$got" = "$want" ] || { note "STOP: suite archive digest"; exit 4; }
tar -xzf $arch -C $SD
SU=$(find $SD -mindepth 1 -maxdepth 1 -type d | head -1)
n=$(find $SU -type f | wc -l)
cs=$(python3 -I -c 'import hashlib,os,sys
r=sys.argv[1]; ps=sorted(os.path.relpath(os.path.join(d,f),r) for d,_,fs in os.walk(r) for f in fs)
h=hashlib.sha256()
for p in ps: h.update((p+"\n"+hashlib.sha256(open(os.path.join(r,p),"rb").read()).hexdigest()+"\n").encode())
print(h.hexdigest())' $SU)
{ echo "suite extracted: $n files (the pin's files: $(sed -n 's/^files //p' $PIN)) under $(basename $SU)/, in $WK (outside ev/), deleted after the comparisons"
  echo "content digest (path LF sha256 LF, C-sorted, window 1's computation): $cs; the pin's content-sha256 $(sed -n 's/^content-sha256 //p' $PIN); $([ "$cs" = "$(sed -n 's/^content-sha256 //p' $PIN)" ] && echo equal || echo 'not equal')"
  for s in base after; do echo "$s run.txt suite pin line: $(grep '^suite pin:' $HI/$s/hosted/extracted/run.txt)"; done
  echo "the pin's sha256 with CRLF read as LF (the workflow's computation): $(python3 -I -c 'import hashlib,sys; print(hashlib.sha256(open(sys.argv[1],"rb").read().replace(b"\r\n",b"\n")).hexdigest())' $PIN)"; } >> $C/suite-and-tool.txt
for s in base after; do for f in wide-bytecode wide-native; do zcat $HI/$s/hosted/extracted/$f.report.gz > $RD/$s-$f.report; done; done
( cd $RD && sha256sum *.report ) > $C/decompressed-reports.sha256
cmpone() { local lab=$1; shift; note "start $lab: python3 -I $TOOL $*"; python3 -I $TOOL "$@" > $C/$lab.txt 2> $C/$lab.stderr.txt; local rc=$?; echo $rc > $C/$lab.exit.txt; note "end $lab rc=$rc"; }
cmpone same-form-bytecode $RD/base-wide-bytecode.report $RD/after-wide-bytecode.report --same-form --suite $SU
cmpone same-form-native $RD/base-wide-native.report $RD/after-wide-native.report --same-form --exempt-guest-loads --suite $SU
{ echo "# counts per pair (the tool's own lines; exit codes: 0 every difference admitted, 1 some not, 2 input refused; 37b: the exit is the tool's answer)"
  for lab in same-form-bytecode same-form-native; do
    echo "## $lab: exit $(cat $C/$lab.exit.txt)"
    grep -E '^# [0-9]+ variants|^## \(|^# [0-9]+ difference|^# every|^# NOTE|^# same-form|^# reading|^#   (manifest|[0-9])|^#   total' $C/$lab.txt
  done; } > $C/counts.txt
rm -rf $WK
note "work folder $WK deleted (suite extract, tool archive, decompressed reports); $(df -m / | awk 'NR==2{print $4}') MiB free"
note "gate lock at the end (read-only, /proc/locks): $(lockstate)"
note "done"
( cd $C && find . -type f ! -name hashes.txt | sed 's|^\./||' | LC_ALL=C sort | xargs -d '\n' sha256sum ) > $C/hashes.txt
