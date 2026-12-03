#!/usr/bin/env bash
# state-a.sh <out>: the base answers of stage W1-8b (brief-w1-14-part-a-reruns.md), taken before anything of the stage is
# changed, and again at its end to a second file. Reads only, but for git fetch in /home/user/Broiler.VM.
# Built from W1-8's notes-c/scripts/state-c.sh, with the lists of W1-8's outputs (controls, hosted-import, notes-c) added.
S=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad; EV=$S/sjl-rest/w1/ev; R=/home/user/vm-w1
BASE=61a9c37fd0369d14ee30bb95bc5633cc365f01de; AFTER=7661ae1e6af332e4c722496b685d379f3adb5930
export PATH=/root/.dotnet:$PATH DOTNET_ROOT=/root/.dotnet
{
echo "taken $(date -u +%FT%TZ)"
echo "worktree $R branch $(git -C $R branch --show-current) head $(git -C $R rev-parse HEAD)"
echo "status entries: $(git -C $R status --porcelain | wc -l)"
echo "Broiler.VM working tree status entries: $(git -C /home/user/Broiler.VM status --porcelain | wc -l); head $(git -C /home/user/Broiler.VM rev-parse HEAD)"
echo "broiler.js working tree status entries: $(git -C /home/user/broiler.js status --porcelain | wc -l); head $(git -C /home/user/broiler.js rev-parse HEAD)"
git -C /home/user/Broiler.VM fetch -q origin 2>&1 | sed 's/^/fetch: /'
echo "origin/main $(git -C $R rev-parse origin/main) (after git fetch in /home/user/Broiler.VM)"
echo "after $(git -C $R rev-parse $AFTER) parents $(git -C $R rev-parse $AFTER^1 $AFTER^2 | tr '\n' ' ')"
echo "first-parent base..after: $(git -C $R rev-list --first-parent $BASE..$AFTER | tr '\n' ' ')"
for c in 8b4e7d62 $BASE $AFTER; do echo "R0 at ${c:0:8}: $(git -C $R rev-parse $c:docs/evidence/sjl-15-001/decision-rule-area.md)"; done
for f in eng/compare-test262-forms.py eng/run-test262.py src/tests/conformance/pins/test262.pin .github/workflows/test262-evidence.yml eng/test262-evidence.py; do
  echo "blob $f: base $(git -C $R rev-parse $BASE:$f) after $(git -C $R rev-parse $AFTER:$f)"; done
echo "tree blob-size MiB (lib.sh rounding, +1): base $(git -C $R ls-tree -r -l $BASE | awk '{s+=$4} END{printf "%d", s/1048576+1}') after $(git -C $R ls-tree -r -l $AFTER | awk '{s+=$4} END{printf "%d", s/1048576+1}')"
echo "disk: $(df -m / | awk 'NR==2{print $4}') MiB free on /; /dev/shm $(df -m /dev/shm | awk 'NR==2{print $4}') MiB free"
echo "machine: nproc $(nproc), sdk $(dotnet --version), $(. /etc/os-release; echo $PRETTY_NAME), $(uname -srm)"
echo "loadavg: $(cat /proc/loadavg)"
echo "/home/user: $(ls /home/user | tr '\n' ' ')"
echo "w1 build dirs and arms: $(ls -d /home/user/w1-* 2>/dev/null | tr '\n' ' ')(none expected)"
echo "gate lock: $(ls -la /dev/shm/s2-gate.lock 2>&1); holders: $(fuser /dev/shm/s2-gate.lock 2>&1)"
echo "dotnet-like processes:"; for p in /proc/[0-9]*; do e=$(readlink $p/exe 2>/dev/null) || continue; case "${e##*/}" in dotnet|testhost*|VBCSCompiler|MSBuild*|ilc|Broiler.*) echo "  ${p#/proc/} $e";; esac; done
echo "ev/ entries: $(ls $EV | tr '\n' ' ')"
echo "brief sha256: $(sha256sum $S/sjl-rest/w1/brief-w1-14-part-a-reruns.md | cut -d' ' -f1)"
echo "gate scripts: $(sha256sum $S/sjl-rest/s2/ev2/scripts/run.sh $S/sjl-rest/s2/ev2/scripts/gate.sh $S/sjl-rest/s2/ev2/scripts/machine.sh $S/sjl-rest/s2/ev2/scripts/timed.py | sed "s|$S/||" | tr '\n' ';')"
echo "# folder content digests (sha256 over sha256sum of every file, C-sorted by path) and file counts"
for d in base after base-first after-first notes notes-r notes-c controls hosted hosted-import; do
  echo "folder $d files $(find $EV/$d -type f | wc -l) digest $( (cd $EV/$d && find . -type f -print0 | LC_ALL=C sort -z | xargs -0 sha256sum) | sha256sum | cut -d' ' -f1)"; done
echo "# hash lists, checked in place (sha256sum -c from the list's folder)"
chk() { local dir=$1 list=$2 n ok bad; n=$(grep -c -v '^#' $dir/$list); ok=$(cd $dir && grep -v '^#' $list | sha256sum -c 2>/dev/null | grep -c ': OK$'); bad=$(cd $dir && grep -v '^#' $list | sha256sum -c 2>/dev/null | grep -v ': OK$' | cut -d: -f1 | tr '\n' ' '); echo "list ${dir#$EV/}/$list: entries $n, OK $ok; not OK: $bad"; }
chk $EV/base hashes-post.txt; chk $EV/after hashes-post.txt; chk $EV/base/bytes-run hashes.txt
chk $EV/base-first hashes.txt; chk $EV/after-first hashes.txt; chk $EV/after-first/measurement hashes.txt
chk $EV/notes-r hashes-post-2.txt; chk $EV/notes-r/verify-r hashes-vf.txt
for c in b d e f k1; do chk $EV/controls/$c hashes.txt; done
chk $EV/hosted-import hashes.txt; chk $EV/notes-c hashes-fix.txt; chk $EV/notes-c scripts.sha256
for c in b d e f k1; do chk $EV/notes-c/verify-c/out/$c hashes.txt; done
echo "notes-r/hashes-post-2.sha256: $(cd $EV/notes-r && sha256sum -c hashes-post-2.sha256 2>&1 | tr '\n' ' ')"
echo "notes-r/predeclared.sha256 (first two fields; W1-8 correction 9): $(cd $EV/notes-r && cut -d' ' -f1-3 predeclared.sha256 | sha256sum -c 2>&1 | tr '\n' ' ')"
echo "notes/scripts-fix.sha256: $(cd $EV/notes && sha256sum -c scripts-fix.sha256 2>&1 | grep -c ': OK$') OK of $(wc -l < $EV/notes/scripts-fix.sha256)"
} > "$1" 2>&1
