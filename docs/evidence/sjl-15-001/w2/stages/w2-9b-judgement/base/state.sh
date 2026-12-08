#!/usr/bin/env bash
# state.sh: W2-9b's base answers (adapted from W2-9's notes-j/base/state.sh), read-only: git reads, ls-remote, df, ps, sha256sum. Taken before anything is changed.
SCR=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad
EV=$SCR/sjl-rest/w2/ev; R=/home/user/vm-w2ev; B=docs/evidence/sjl-15-001
echo "taken $(date -u +%FT%TZ)"
echo "uptime: $(uptime)"
for w in /home/user/vm-w2ev /home/user/vm-w2 /home/user/Broiler.VM /home/user/broiler.js; do
  echo "$w: branch $(git -C $w branch --show-current 2>&1) head $(git -C $w rev-parse HEAD 2>&1) status entries $(git -C $w status --porcelain 2>/dev/null | wc -l)"
done
echo "vm-w2ev worktree list:"; git -C $R worktree list | sed 's/^/  /'
echo "vm-w2ev log -5:"; git -C $R log -5 --format='  %H %cI %s'
echo "vm-w2ev reflog -3:"; git -C $R reflog -3 | sed 's/^/  /'
echo "vm-w2ev bin/obj dirs: $(find $R -type d \( -name bin -o -name obj \) 2>/dev/null | wc -l)"
echo "vm-w2ev skip-worktree entries: $(git -C $R ls-files -v | grep -c '^S')  checked-out (H) entries: $(git -C $R ls-files -v | grep -c '^H')"
echo "local origin/main $(git -C $R rev-parse origin/main)"
echo "remote main (ls-remote): $(git -C $R ls-remote origin refs/heads/main 2>&1 | head -1)"
echo "remote claude/busy-lamport-m3yprr: $(git -C $R ls-remote origin refs/heads/claude/busy-lamport-m3yprr 2>&1 | head -1)"
echo "c95834e9 $(git -C $R log -1 --format='%H parents %P %cI' c95834e9 2>&1)"
for c in 2e41affb 4e86bdb4 3f50a08d 70d30326; do echo "R0 at $c: $(git -C $R rev-parse $c:$B/decision-rule-area.md)"; done
for f in w2/listing-r-c-h.md w2/listing-r-c-h.py w2/listing-r-c-h-note-2026-12-07.md; do echo "listing $f: 3f50a08d $(git -C $R rev-parse 3f50a08d:$B/$f) head $(git -C $R rev-parse HEAD:$B/$f)"; done
echo "rule files at head:"; git -C $R ls-tree HEAD $B/ | grep decision-rule-area | sed 's/^/  /'
for f in README.md manifest.json w2/after/judgement/parts/census-summary.txt w2/after/judgement/parts/census-moves.tsv w2/after/judgement/parts/b4-differences.tsv w2/after/judgement/parts/b4-summary.txt w2/after/judgement/partj/partj-reads.txt; do echo "blob $f: $(git -C $R rev-parse HEAD:$B/$f 2>&1)"; done
for f in src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md docs/javascript-shared-libraries/status.md docs/javascript-shared-libraries/milestones/sjl-15-static-semantics.md eng/compare-parse-corpus.py; do echo "blob $f: $(git -C $R rev-parse HEAD:$f 2>&1)"; done
echo "JSD-0089: $(git -C $R ls-tree HEAD src/Broiler.VM.Profile.JavaScript/docs/decisions/ | grep 0089)"
echo "bundle files at head: $(git -C $R ls-tree -r --name-only HEAD $B | wc -l)"
echo "disk: $(df -m / | awk 'NR==2{print $4}') MiB free on /; /dev/shm $(df -m /dev/shm | awk 'NR==2{print $4}') MiB free"
echo "loadavg: $(cat /proc/loadavg)"
echo "/home/user: $(ls /home/user | tr '\n' ' ')"
echo "w2 build dirs: $(ls -d /home/user/w2-* 2>/dev/null | tr '\n' ' ')(none means empty)"
echo "gate lock: $(ls -la /dev/shm/s2-gate.lock 2>&1)"
echo "/dev/shm: $(ls -A /dev/shm | tr '\n' ' ')"
echo "/proc/locks:"; sed 's/^/  /' /proc/locks
echo "dotnet-like processes: $(ps -eo pid=,comm=,args= | grep -E 'dotnet|testhost|VBCSCompiler|MSBuild|run.sh' | grep -v grep | cut -c1-160 | tr '\n' ';')"
echo "ev/ entries: $(ls $EV | tr '\n' ' ')"
echo "brief sha256: $(sha256sum < $SCR/sjl-rest/w2/brief-w2-9b.md | cut -d' ' -f1)"
echo "W2-9 brief sha256: $(sha256sum < $SCR/sjl-rest/w2/brief-w2-9.md | cut -d' ' -f1)"
echo "common rules sha256: $(sha256sum < $SCR/sjl-rest/common-rules-1118.md | cut -d' ' -f1)"
echo "gate scripts: $(cd $SCR && sha256sum sjl-rest/s2/ev2/scripts/run.sh sjl-rest/s2/ev2/scripts/gate.sh sjl-rest/s2/ev2/scripts/machine.sh sjl-rest/s2/ev2/scripts/timed.py | tr '\n' ';')"
echo "notes-j hashes:"; (cd $EV/notes-j && sha256sum readings.md readings-addendum-2026-12-07.md readings-addendum-2-2026-12-07.md pr-body.md scripts/*) | sed 's/^/  /'
