#!/usr/bin/env bash
# disk-sizing.sh: measures what each of the four retake runs would find free at its start, against the floor the reused
# ev/notes/scripts/lib.sh archive() enforces (line 54: 8192 + blob-size before the archive; line 68: 8192 after the
# archive, i.e. 8192 + the extracted tree's du before it). Reads only. Inputs measured now; the per-run retained sizes are
# the first takings' (ev/base-first, ev/after-first, /home/user/w1-armB, armA.txt's 35 files), so the later rows are estimates.
W=/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/w1
E=$W/ev; cd "$E" || exit 2
mib() { du -sm "$@" 2>/dev/null | awk '{s+=$1} END{print s+0}'; }
echo "# disk-sizing.sh $(date -u +%FT%TZ)"
free=$(df -m / | awk 'NR==2{print $4}'); echo "free now (df -m /): $free MiB"
gz=$(bash $W/ev/notes-r/scripts/gzip-dryrun.sh | awk '/^# [0-9]+ files/{print int($(NF-1))}'); echo "gzip dry run saves: $gz MiB (gzip-dryrun.sh)"
best=$((free+gz)); echo "best reachable before W1-6R: $best MiB"
duB=$(awk '/du-mib/{print $NF}' base-first/archive.txt); duA=$(awk '/du-mib/{print $NF}' after-first/archive.txt)
szB=$(awk '/blob-size-mib/{gsub(";","",$2); print $2}' base-first/archive.txt); szA=$(awk '/blob-size-mib/{gsub(";","",$2); print $2}' after-first/archive.txt)
echo "trees: base blob $szB du $duB; after blob $szA du $duA (first takings' archive.txt)"
evb=$(mib base-first); armb=$(mib /home/user/w1-armB); [ "$armb" -gt 0 ] || armb=10
eva=$(mib after-first); bb=$(mib after-first/compare/bytes-base.tar.gz after-first/compare/bytes-base.files.sha256 after-first/compare/bytes-base-selected.tsv.gz)
rr=$(mib after-first/compare/bytes-after-redo.files.sha256 after-first/compare/bytes-after-redo-selected.tsv.gz after-first/compare/identity-base-after-rerun.txt after-first/compare/keys-base-after-rerun.tsv)
arma=10
echo "retained (first takings): ev/base $evb; arm B $armb (armB.txt: 10); ev/after $eva, of which base-bytes outputs $bb and 35c-rerun copies $rr; arm A $arma (assumed equal to arm B)"
row() { # row <run> <free at start> <blob> <du>
  local n1=$((8192+$3)) n2=$((8192+$4)); local s1=$(( n1>$2 ? n1-$2 : 0 )) s2=$(( n2>$2 ? n2-$2 : 0 ))
  printf '%-10s start ~%5d | line 54 needs %5d (short %4d) | line 68 needs %5d before extraction (short %4d)\n' "$1" "$2" "$n1" "$s1" "$n2" "$s2"; }
f6=$best; row W1-6R $f6 $szB $duB
f7=$((f6-evb-armb)); row W1-7R $f7 $szA $duA
afterhi=$((eva-bb)); afterlo=$((eva-bb-rr))
fbh=$((f7-afterlo-arma)); fbl=$((f7-afterhi-arma))
row base-bytes $fbl $szB $duB; row "(if no 35c rerun copies)" $fbh $szB $duB
fj=$((fbl-bb)); echo "J          start ~$fj: no tree, no build; only the 6G floor (6144) applies (CR:25), met"
