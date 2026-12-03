#!/usr/bin/env bash
# state.sh <out>: the base answers of the retake's second attempt (brief-w1-12-retake.md and its addendum), taken before
# anything of this attempt is changed. Reads only, but for git fetch in /home/user/Broiler.VM (allowed).
S=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad; EV=$S/sjl-rest/w1/ev; R=/home/user/vm-w1
BASE=61a9c37fd0369d14ee30bb95bc5633cc365f01de; AFTER=7661ae1e6af332e4c722496b685d379f3adb5930
export PATH=/root/.dotnet:$PATH DOTNET_ROOT=/root/.dotnet
{
echo "taken $(date -u +%FT%TZ), second attempt (workflow run wf_2c235a06-bce), before anything of it is changed"
echo "worktree $R branch $(git -C $R branch --show-current) head $(git -C $R rev-parse HEAD)"
echo "status entries: $(git -C $R status --porcelain | wc -l)"
git -C /home/user/Broiler.VM fetch -q origin 2>&1 | sed 's/^/fetch: /'
echo "origin/main $(git -C $R rev-parse origin/main) (after git fetch in /home/user/Broiler.VM)"
echo "after $(git -C $R rev-parse $AFTER) parents $(git -C $R rev-parse $AFTER^1 $AFTER^2 | tr '\n' ' ')"
echo "after tree $(git -C $R rev-parse $AFTER^{tree}) c00a4edb tree $(git -C $R rev-parse c00a4edb^{tree})"
echo "base $(git -C $R rev-parse $BASE) tree $(git -C $R rev-parse $BASE^{tree})"
echo "first-parent base..after: $(git -C $R rev-list --first-parent $BASE..$AFTER | tr '\n' ' ')"
for c in 8b4e7d62 0ef50e22 467ad7c3; do git -C $R merge-base --is-ancestor $c $BASE && echo "$c ancestor of base" || echo "$c NOT ancestor of base"; done
for c in 8b4e7d62 $BASE $AFTER; do echo "R0 at ${c:0:8}: $(git -C $R rev-parse $c:docs/evidence/sjl-15-001/decision-rule-area.md)"; done
echo "tree blob-size MiB (lib.sh rounding, +1): base $(git -C $R ls-tree -r -l $BASE | awk '{s+=$4} END{printf "%d", s/1048576+1}') after $(git -C $R ls-tree -r -l $AFTER | awk '{s+=$4} END{printf "%d", s/1048576+1}')"
echo "disk: $(df -m / | awk 'NR==2{print $4}') MiB free on /; /dev/shm $(df -m /dev/shm | awk 'NR==2{print $4}') MiB free"
echo "machine: nproc $(nproc), sdk $(dotnet --version), $(. /etc/os-release; echo $PRETTY_NAME), $(uname -srm)"
echo "loadavg: $(cat /proc/loadavg)"
echo "w1 build dirs and arms: $(ls -d /home/user/w1-* 2>/dev/null | tr '\n' ' ')(none expected)"
echo "other build dirs: $(ls -d /home/user/*-build 2>/dev/null | tr '\n' ' ')"
echo "gate lock: $(ls -la /dev/shm/s2-gate.lock 2>&1); holders: $(fuser /dev/shm/s2-gate.lock 2>&1)"
echo "dotnet-like processes:"; for p in /proc/[0-9]*; do e=$(readlink $p/exe 2>/dev/null) || continue; case "${e##*/}" in dotnet|testhost*|VBCSCompiler|MSBuild*|ilc|Broiler.*) echo "  ${p#/proc/} $e";; esac; done
echo "ev/ entries: $(ls $EV | tr '\n' ' ')"
echo "ev/base, ev/after exist?: $(ls -d $EV/base $EV/after 2>&1 | tr '\n' ' ')"
echo "predeclared.md: $(cd $EV/notes-r && sha256sum predeclared.md) mode $(stat -c %A $EV/notes-r/predeclared.md)"
echo "brief sha256: $(sha256sum $S/sjl-rest/w1/brief-w1-12-retake.md | cut -d' ' -f1)"
echo "first-takings' scripts (ev/notes/scripts-fix.sha256): $(cd $EV/notes && sha256sum -c scripts-fix.sha256 2>&1 | grep -c ': OK$') OK of $(wc -l < $EV/notes/scripts-fix.sha256)"
echo "gate scripts: $(sha256sum $S/sjl-rest/s2/ev2/scripts/run.sh $S/sjl-rest/s2/ev2/scripts/gate.sh $S/sjl-rest/s2/ev2/scripts/machine.sh $S/sjl-rest/s2/ev2/scripts/timed.py | sed "s|$S/||" | tr '\n' ';')"
} > "$1" 2>&1
