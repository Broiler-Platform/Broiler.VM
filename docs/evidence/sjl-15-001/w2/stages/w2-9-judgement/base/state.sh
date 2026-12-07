#!/usr/bin/env bash
# state.sh: W2-9's base answers (adapted from W2-8b's notes-a/base/state.sh) (read-only: git reads, ls-remote, gh api REST reads, df, ps, sha256sum), taken before anything is changed.
SCR=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad
EV=$SCR/sjl-rest/w2/ev; R=/home/user/vm-w2ev
echo "taken $(date -u +%FT%TZ)"
echo "uptime: $(uptime)"
for w in /home/user/vm-w2ev /home/user/vm-w2 /home/user/Broiler.VM /home/user/broiler.js; do
  echo "$w: branch $(git -C $w branch --show-current 2>&1) head $(git -C $w rev-parse HEAD 2>&1) status entries $(git -C $w status --porcelain 2>/dev/null | wc -l)"
done
echo "vm-w2ev worktree list:"; git -C $R worktree list | sed 's/^/  /'
echo "vm-w2ev log -3:"; git -C $R log -3 --format='  %H %cI %s'
echo "vm-w2ev bin/obj dirs: $(find $R -type d \( -name bin -o -name obj \) 2>/dev/null | wc -l)"
echo "local origin/main $(git -C $R rev-parse origin/main) (no fetch)"
echo "remote main (ls-remote, read-only): $(git -C $R ls-remote origin refs/heads/main 2>&1 | head -1)"
echo "remote claude/busy-lamport-m3yprr: $(git -C $R ls-remote origin refs/heads/claude/busy-lamport-m3yprr 2>&1 | head -1)"
echo "remote sjl-15-001-w2-evidence: $(git -C $R ls-remote origin refs/heads/sjl-15-001-w2-evidence 2>&1 | head -1)"
echo "after $(git -C $R log -1 --format='%H parents %P' 4e86bdb4)"
echo "base $(git -C $R rev-parse 2e41affb)"
echo "c95834e9 $(git -C $R log -1 --format='%H parents %P %cI' c95834e9 2>&1); c95834e9^ = $(git -C $R rev-parse c95834e9^ 2>&1)"
for c in 2e41affb 4e86bdb4 3f50a08d; do echo "R0 at $c: $(git -C $R rev-parse $c:docs/evidence/sjl-15-001/decision-rule-area.md)"; done
for f in eng/compare-test262-forms.py eng/test262-evidence.py .github/workflows/test262-evidence.yml eng/run-test262.py eng/collect-js-release-candidate.py src/tests/conformance/pins/test262.pin; do
  echo "blob $f: base $(git -C $R rev-parse 2e41affb:$f 2>&1) after $(git -C $R rev-parse 4e86bdb4:$f 2>&1)"; done
echo "tree blob-size MiB (ls-tree -r -l, +1): base $(git -C $R ls-tree -r -l 2e41affb | awk '{s+=$4} END{printf "%d", s/1048576+1}') after $(git -C $R ls-tree -r -l 4e86bdb4 | awk '{s+=$4} END{printf "%d", s/1048576+1}')"
echo "disk: $(df -m / | awk 'NR==2{print $4}') MiB free on /; /dev/shm $(df -m /dev/shm | awk 'NR==2{print $4}') MiB free"
echo "machine: nproc $(nproc), sdk $(PATH=/root/.dotnet:$PATH DOTNET_ROOT=/root/.dotnet dotnet --version 2>/dev/null), $(. /etc/os-release; echo $PRETTY_NAME), $(uname -srm)"
echo "loadavg: $(cat /proc/loadavg)"
echo "/home/user: $(ls /home/user | tr '\n' ' ')"
echo "w2 build dirs: $(ls -d /home/user/w2-* 2>/dev/null | tr '\n' ' ')(none means empty)"
echo "gate lock: $(ls -la /dev/shm/s2-gate.lock 2>&1)"
echo "/dev/shm: $(ls -A /dev/shm | tr '\n' ' ')"
echo "/proc/locks:"; sed 's/^/  /' /proc/locks
echo "dotnet-like processes: $(ps -eo pid=,comm=,args= | grep -E 'dotnet|testhost|VBCSCompiler|MSBuild' | grep -v grep | cut -c1-160 | tr '\n' ';')"
echo "ev/ entries: $(ls $EV | tr '\n' ' ')"
echo "brief sha256: $(sha256sum < $SCR/sjl-rest/w2/brief-w2-9.md | cut -d' ' -f1)"
echo "common rules sha256: $(sha256sum < $SCR/sjl-rest/common-rules-1118.md | cut -d' ' -f1)"
echo "gate scripts: $(cd $SCR && sha256sum sjl-rest/s2/ev2/scripts/run.sh sjl-rest/s2/ev2/scripts/gate.sh sjl-rest/s2/ev2/scripts/machine.sh sjl-rest/s2/ev2/scripts/timed.py | tr '\n' ';')"
echo "import draft sha256: $(sha256sum < $SCR/sjl-rest/w2/drafts/w2-9-skeleton/import-hosted-draft.py | cut -d' ' -f1); layout.md $(sha256sum < $SCR/sjl-rest/w2/drafts/w2-9-skeleton/layout.md | cut -d' ' -f1)"
echo "# folder content digests (sha256 over sha256sum of every file, C-sorted by path) and file counts"
for d in base after base-bytes base-bytes-stop1 measurement listing listing-in notes notes-c notes-a controls hosted-dl hosted-import part-a-local; do
  [ -d $EV/$d ] || continue
  echo "folder $d files $(cd $EV/$d && find . -type f | wc -l) digest $(cd $EV/$d && find . -type f | LC_ALL=C sort | xargs -d '\n' sha256sum | sha256sum | cut -d' ' -f1)"
done
echo "# hash lists, checked in place (sha256sum -c from the list's folder)"
for l in base/hashes-post.sha256 after/hashes-post.sha256 base-bytes/hashes-post.sha256 measurement/hashes-post.sha256 base/hashes.txt after/hashes.txt base-bytes/hashes.txt measurement/hashes.txt controls/b/hashes.txt controls/b/hashes-post.sha256 controls/s/hashes.txt controls/s/hashes-post.sha256 controls/k2/hashes.txt controls/k2/hashes-post.sha256 controls/d1/hashes.txt controls/d1/hashes-post.sha256 controls/d2/hashes.txt controls/d2/hashes-post.sha256 controls/f/hashes.txt controls/f/hashes-post.sha256 listing/listing-r-c-h.sha256; do
  [ -e $EV/$l ] || { echo "list $l: absent"; continue; }
  d=$(dirname $EV/$l); out=$(cd $d && sha256sum -c $(basename $l) 2>&1); n=$(echo "$out" | wc -l); ok=$(echo "$out" | grep -c ': OK$')
  echo "list $l: sha256 $(sha256sum < $EV/$l | cut -d' ' -f1) entries $n OK $ok; not OK: $(echo "$out" | grep -v ': OK$' | head -5 | tr '\n' ';')"
done
for nd in notes notes-c; do for l in $(cd $EV/$nd && ls *.sha256); do
  out=$(cd $EV/$nd && sha256sum -c $l 2>&1); echo "$nd/$l: $(echo "$out" | grep -c ': OK$') OK of $(echo "$out" | wc -l)$(echo "$out" | grep -v ': OK$' | head -3 | sed 's/^/; /' | tr '\n' ' ')"
done; done
echo "# REST reads (gh api, read-only)"
for run in 47811371431 47824911442; do
  gh api repos/Broiler-Platform/Broiler.VM/actions/runs/$run --jq '"run \(.id): status \(.status) conclusion \(.conclusion) event \(.event) head_branch \(.head_branch) head_sha \(.head_sha) created \(.created_at) updated \(.updated_at) path \(.path) attempt \(.run_attempt)"' 2>&1
  gh api repos/Broiler-Platform/Broiler.VM/actions/runs/$run/artifacts --paginate --jq '.artifacts[] | "  artifact \(.id) \(.name) size \(.size_in_bytes) digest \(.digest) expired \(.expired) created \(.created_at) expires \(.expires_at)"' 2>&1
done
echo "# W2-8b's lists"
(cd $EV && sha256sum -c notes-a/hashes-post-corrections.sha256 2>&1 | tr '\n' ';'); echo
(cd $EV && grep -v '  notes-a/post-hash.txt$' notes-a/hashes-post.sha256 | sha256sum -c 2>&1 | grep -vc ': OK$' | sed 's/^/notes-a hashes-post (less post-hash.txt) not OK lines: /')
for l in hosted-import/w2/compare/hashes.txt part-a-local/hashes.txt part-a-local/base/hashes.txt part-a-local/after/hashes.txt; do
  d=$(dirname $EV/$l); out=$(cd $d && sha256sum -c $(basename $l) 2>&1); echo "list $l: $(echo "$out" | grep -c ': OK$') OK of $(echo "$out" | wc -l)"; done
echo "c4-rows.txt sha256 $(sha256sum < $EV/notes-a/c4-rows.txt | cut -d' ' -f1)"
echo "# evidence branch"
echo "vm-w2ev sparse: $(git -C $R config --worktree core.sparseCheckout 2>&1) cone $(git -C $R config --worktree core.sparseCheckoutCone 2>&1)"; git -C $R sparse-checkout list 2>&1 | sed 's/^/  sparse: /'
git -C $R log --format='  %H %P %s' 4e86bdb4..HEAD
