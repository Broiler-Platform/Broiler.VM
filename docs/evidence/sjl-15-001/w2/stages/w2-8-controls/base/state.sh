#!/usr/bin/env bash
# state.sh: W2-8's base answers (read-only; git reads, df, ps, sha256sum), taken before anything is changed.
SCR=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad
EV=$SCR/sjl-rest/w2/ev; R=/home/user/vm-w2ev
echo "taken $(date -u +%FT%TZ)"
for w in /home/user/vm-w2ev /home/user/vm-w2 /home/user/Broiler.VM /home/user/broiler.js; do
  echo "$w: branch $(git -C $w branch --show-current 2>&1) head $(git -C $w rev-parse HEAD 2>&1) status entries $(git -C $w status --porcelain 2>/dev/null | wc -l)"
done
echo "vm-w2ev log -3:"; git -C $R log -3 --format='  %H %cI %s'
echo "local origin/main $(git -C $R rev-parse origin/main) (no fetch)"
echo "remote main (ls-remote, read-only): $(git -C $R ls-remote origin refs/heads/main 2>&1 | head -1)"
echo "remote claude/busy-lamport-m3yprr: $(git -C $R ls-remote origin refs/heads/claude/busy-lamport-m3yprr 2>&1 | head -1)"
echo "after $(git -C $R log -1 --format='%H parents %P' 4e86bdb4)"
echo "base $(git -C $R rev-parse 2e41affb)"
echo "c95834e9 $(git -C $R log -1 --format='%H parents %P %cI' c95834e9 2>&1)"
for c in 2e41affb 4e86bdb4; do echo "R0 at $c: $(git -C $R rev-parse $c:docs/evidence/sjl-15-001/decision-rule-area.md)"; done
for f in eng/compare-parse-corpus.py src/tests/corpus/parse-1/corpus.manifest eng/test262-evidence.py .github/workflows/test262-evidence.yml docs/evidence/sjl-15-001/decision-rule-area-revised-2026-12-04c-admitted.tsv.gz; do
  echo "blob $f: base $(git -C $R rev-parse 2e41affb:$f 2>&1) after $(git -C $R rev-parse 4e86bdb4:$f 2>&1)"; done
echo "tree blob-size MiB (ls-tree -r -l, +1): base $(git -C $R ls-tree -r -l 2e41affb | awk '{s+=$4} END{printf "%d", s/1048576+1}') after $(git -C $R ls-tree -r -l 4e86bdb4 | awk '{s+=$4} END{printf "%d", s/1048576+1}')"
echo "disk: $(df -m / | awk 'NR==2{print $4}') MiB free on /; /dev/shm $(df -m /dev/shm | awk 'NR==2{print $4}') MiB free"
echo "machine: nproc $(nproc), sdk $(PATH=/root/.dotnet:$PATH DOTNET_ROOT=/root/.dotnet dotnet --version 2>/dev/null), $(. /etc/os-release; echo $PRETTY_NAME), $(uname -srm)"
echo "loadavg: $(cat /proc/loadavg)"
echo "/home/user: $(ls /home/user | tr '\n' ' ')"
echo "w2 build dirs: $(ls -d /home/user/w2-* 2>/dev/null | tr '\n' ' ')(W27_TREE parent /home/user/w2-after-build exists: $([ -e /home/user/w2-after-build ] && echo yes || echo no); /home/user/w2-ctl-build exists: $([ -e /home/user/w2-ctl-build ] && echo yes || echo no))"
echo "gate lock: $(ls -la /dev/shm/s2-gate.lock 2>&1)"
echo "dotnet-like processes: $(ps -eo pid=,comm=,args= | grep -E 'dotnet|testhost|VBCSCompiler|MSBuild' | grep -v grep | cut -c1-160 | tr '\n' ';')"
echo "ev/ entries: $(ls $EV | tr '\n' ' ')"
echo "brief sha256: $(sha256sum < $SCR/sjl-rest/w2/brief-w2-8.md | cut -d' ' -f1)"
echo "common rules sha256: $(sha256sum < $SCR/sjl-rest/common-rules-1118.md | cut -d' ' -f1)"
echo "gate scripts: $(cd $SCR && sha256sum sjl-rest/s2/ev2/scripts/run.sh sjl-rest/s2/ev2/scripts/gate.sh sjl-rest/s2/ev2/scripts/machine.sh sjl-rest/s2/ev2/scripts/timed.py | tr '\n' ';')"
echo "drafts MANIFEST sha256: $(sha256sum < $SCR/sjl-rest/w2/drafts/w2-8-controls/MANIFEST.txt | cut -d' ' -f1)"
echo "# folder content digests (sha256 over sha256sum of every file, C-sorted by path) and file counts"
for d in base after base-bytes base-bytes-stop1 measurement listing listing-in notes; do
  [ -d $EV/$d ] || continue
  echo "folder $d files $(cd $EV/$d && find . -type f | wc -l) digest $(cd $EV/$d && find . -type f | LC_ALL=C sort | xargs -d '\n' sha256sum | sha256sum | cut -d' ' -f1)"
done
echo "# hash lists, checked in place (sha256sum -c from the list's folder)"
for l in base/hashes-post.sha256 after/hashes-post.sha256 base-bytes/hashes-post.sha256 measurement/hashes-post.sha256 base/hashes.txt after/hashes.txt; do
  [ -e $EV/$l ] || { echo "list $l: absent"; continue; }
  d=$(dirname $EV/$l); out=$(cd $d && sha256sum -c $(basename $l) 2>&1); n=$(echo "$out" | wc -l); ok=$(echo "$out" | grep -c ': OK$')
  echo "list $l: sha256 $(sha256sum < $EV/$l | cut -d' ' -f1) entries $n OK $ok; not OK: $(echo "$out" | grep -v ': OK$' | head -5 | tr '\n' ';')"
done
for l in $(cd $EV/notes && ls *.sha256); do
  out=$(cd $EV/notes && sha256sum -c $l 2>&1); echo "notes/$l: $(echo "$out" | grep -c ': OK$') OK of $(echo "$out" | wc -l)$(echo "$out" | grep -v ': OK$' | head -3 | sed 's/^/; /' | tr '\n' ' ')"
done
echo "armA list sha256 $(sha256sum < $EV/after/armA-binaries-in-tree.sha256 | cut -d' ' -f1); notes/armA-binaries.sha256 $(sha256sum < $EV/notes/armA-binaries.sha256 | cut -d' ' -f1)"
