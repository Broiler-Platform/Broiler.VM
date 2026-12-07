#!/usr/bin/env bash
# dl.sh <side>: W2-8b Part 1's download of one side's hosted run, outside every locked run (brief-w2-8b.md, Part 1).
# Into a NEW EMPTY folder ev/hosted-dl/<side>/ (refused if it exists), each saved unchanged from GitHub's REST API:
#   run.json        gh api repos/Broiler-Platform/Broiler.VM/actions/runs/<run>
#   artifacts.json  gh api repos/Broiler-Platform/Broiler.VM/actions/runs/<run>/artifacts
#   artifact.json   gh api repos/Broiler-Platform/Broiler.VM/actions/artifacts/<id>   (the test262-evidence artifact)
#   test262-evidence.zip  gh api repos/Broiler-Platform/Broiler.VM/actions/artifacts/<id>/zip
# Network errors are retried after 2, 4, 8 and 16 s (CR:26's form); every attempt is logged in dl.log with its time. The
# artifact id is the one the brief and the base answers name; artifacts.json must name it as the run's one
# test262-evidence artifact, else exit 4 (nothing more downloaded). The download time is the zip's completed time,
# written to downloaded-at.txt. It refuses if the gate lock is held (read-only /proc/locks check, as import-hosted.py).
# It reads no report and extracts nothing.
set -u
SCR=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad
EV=$SCR/sjl-rest/w2/ev
side=${1:-}
case "$side" in
  base) RUN=47811371431; ART=16056022438;;
  after) RUN=47824911442; ART=16062925835;;
  *) echo "usage: dl.sh base|after"; exit 2;;
esac
D=$EV/hosted-dl/$side
[ ! -e $D ] || { echo "REFUSED: $D exists"; exit 3; }
held() { python3 -I -c 'import os,sys
p="/dev/shm/s2-gate.lock"
try: st=os.stat(p)
except FileNotFoundError: print("absent"); sys.exit(0)
for l in open("/proc/locks"):
  for f in l.split():
    if f.count(":")==2:
      a,b,c=f.split(":")
      try:
        if int(a,16)==os.major(st.st_dev) and int(b,16)==os.minor(st.st_dev) and int(c)==st.st_ino: print("HELD"); sys.exit(0)
      except ValueError: pass
print("present, not held")'; }
h=$(held); [ "$h" != HELD ] || { echo "REFUSED: the gate lock is held"; exit 5; }
mkdir -p $D
LOG=$D/dl.log
echo "$(date -u +%FT%TZ) dl.sh $side run $RUN artifact $ART pid $$; gate lock: $h; $(df -m / | awk 'NR==2{print $4}') MiB free" > $LOG
get() { # get <api path> <out file>: gh api, retried after 2, 4, 8, 16 s
  local path=$1 out=$2 n=0 rc
  for wait in 0 2 4 8 16; do
    [ $wait -eq 0 ] || { echo "$(date -u +%FT%TZ) retry after $wait s" >> $LOG; timeout $wait tail -f /dev/null 2>/dev/null; }
    n=$((n+1))
    gh api "$path" > $out.part 2> $out.err; rc=$?
    echo "$(date -u +%FT%TZ) attempt $n: gh api $path -> rc $rc, $(stat -c %s $out.part) bytes, stderr $(head -c 300 $out.err | tr '\n' ' ')" >> $LOG
    if [ $rc -eq 0 ]; then mv $out.part $out; rm -f $out.err; return 0; fi
  done
  return 1
}
get repos/Broiler-Platform/Broiler.VM/actions/runs/$RUN $D/run.json || { echo "STOP: run.json" >> $LOG; exit 4; }
get repos/Broiler-Platform/Broiler.VM/actions/runs/$RUN/artifacts $D/artifacts.json || { echo "STOP: artifacts.json" >> $LOG; exit 4; }
n=$(python3 -I -c 'import json,sys; a=json.load(open(sys.argv[1]))["artifacts"]; t=[x for x in a if x["name"]=="test262-evidence"]; print(len(t), t[0]["id"] if t else "-", len(a))' $D/artifacts.json)
echo "$(date -u +%FT%TZ) artifacts.json: test262-evidence artifacts, its id, all artifacts: $n" >> $LOG
[ "$n" = "1 $ART 9" ] || [ "$(echo $n | cut -d' ' -f1-2)" = "1 $ART" ] || { echo "STOP: artifacts.json does not name $ART as the one test262-evidence artifact ($n)" >> $LOG; exit 4; }
get repos/Broiler-Platform/Broiler.VM/actions/artifacts/$ART $D/artifact.json || { echo "STOP: artifact.json" >> $LOG; exit 4; }
get repos/Broiler-Platform/Broiler.VM/actions/artifacts/$ART/zip $D/test262-evidence.zip || { echo "STOP: zip" >> $LOG; exit 4; }
date -u +%FT%TZ > $D/downloaded-at.txt
echo "$(date -u +%FT%TZ) done; zip sha256 $(sha256sum < $D/test262-evidence.zip | cut -d' ' -f1), $(stat -c %s $D/test262-evidence.zip) bytes; artifact.json digest $(python3 -I -c 'import json,sys; print(json.load(open(sys.argv[1]))["digest"])' $D/artifact.json); gate lock: $(held)" >> $LOG
