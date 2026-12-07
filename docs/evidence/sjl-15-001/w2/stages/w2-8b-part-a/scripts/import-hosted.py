#!/usr/bin/env python3
"""Import one test262-evidence artifact into window 2's layout of bundle sjl-15-001 (stage W2-8b).

Fixed by W2-8b on 2026-12-07 from SCRATCH/sjl-rest/w2/drafts/w2-9-skeleton/import-hosted-draft.py (sha256
0bf8008fe2c1664070a6c7effcf4ef79472e60df1eeb6c56358d3052accc20e1), before its self-test and before its first real use.
W2-8b's changes to the draft, and nothing else:
  - the run.txt prefixes were checked against the workflow's step "Record what was run"
    (.github/workflows/test262-evidence.yml, blob 740a70f8, read at /home/user/vm-w2; the driver eng/test262-evidence.py,
    blob 55f71ee3, writes no run.txt): repository, workflow run "<server>/<repo>/actions/runs/<id> (attempt N)",
    dispatched ref "<GITHUB_REF> at <GITHUB_SHA>", tested commit, tested tree clean|dirty, inputs (json.dumps of the
    dispatch inputs, sort_keys), forms; unchanged;
  - the inputs line's "forms" must also be "both" (the brief's check "dispatched ... with forms both"), with one more
    self-test case for it;
  - imported.txt keeps window 1's field names where a field is the same (window 1's after/hosted/imported.txt, blob
    f8f340d7 at 82990052: "source run id N (run.json id N), artifact id N, artifact test262-evidence", "zip sha256 X
    (...; equal), N bytes", "run.json sha256 X", "imported T; extracted into ... (new empty directory), N files", and
    its "## files (path below extracted/, sha256)" section, which window 1 wrote path first); the per-side form [S] stays;
  - the import tool's own name in imported.txt is this file's name, not the draft's;
  - after the first self-test (2026-12-07T20:30:34Z, rc 4, its good case refused "not a regular file (mode 600)"), a
    member is refused as not a regular file only when its file-type bits name another kind (stat.S_IFMT nonzero and not
    S_IFREG); a member with no type bits is a plain file. The symbolic-link refusal is unchanged.

What it does, and nothing more:
  1. Checks, before it writes anything:
     a. the gate lock (/dev/shm/s2-gate.lock) is held by nobody (read-only check of /proc/locks; it never takes the
        lock): the import happens only outside every locked run (R0:80-81; the F1 lesson of window 1);
     b. the artifact's REST record (id, name test262-evidence, not expired, its run's id and head_sha, digest
        "sha256:<64 hex>") and the run's REST record (id, workflow path, event workflow_dispatch, head_sha the
        dispatched ref's commit, completed);
     c. the zip's SHA-256 against GitHub's digest, and its size against size_in_bytes;
     d. every member of the zip (no absolute path, no "..", no link or other non-regular file, no duplicate);
     e. the zip's run.txt, by its prefixes: exactly one "repository: ", "workflow run: ", "dispatched ref: ",
        "tested commit: ", "tested tree: " and "inputs: " line, each equal to what is expected;
     f. the gate lock again, just before the first write.
     A refusal at any of these writes nothing: the destination is not created.
  2. Writes the folder whose path in the bundle is docs/evidence/sjl-15-001/w2/<side>/hosted/ (reading PR-W2-13l):
       test262-evidence.zip  the zip, byte for byte (copied, then its SHA-256 checked again)
       run.json              the run's REST record, byte for byte as downloaded (window 1's form)
       extracted/            every member of the zip, in a new empty folder
       imported.txt          what was imported, from where, every check and its result (the three lock checks
                             among them), and every file of the folder with its SHA-256 and size
     The per-side imported.txt is a session reading [S]; window 1's form, one combined imported.txt with byte-identical
     copies in base/hosted/, after/hosted/ and after/parta-comparisons/, is the alternative not taken (layout.md 3.1).
  3. Checks the gate lock a third time after extraction. If it is held then, a locked run started during the import:
     imported.txt records it and the script exits 8 (an owner item; the folder is kept as the record).
  4. Reads no report and takes no reading: no verdict (W2-9 judges).

Usage (W2-8b, outside every lock; each input downloaded unchanged into its own new empty folder first):
  python3 -I import-hosted-draft.py --side base \
      --zip DL/base/test262-evidence.zip --artifact-json DL/base/artifact.json --run-json DL/base/run.json \
      --run-id 47811371431 --artifact-id ID \
      --tested-commit 2e41affbd2bcb20e09823f260764af64671596b1 \
      --dispatch-commit 4e86bdb4a11eee0899967b8c73d12bd502d8df5c \
      --downloaded-at 2026-12-07T00:00:00Z --dest EV/hosted-import/w2/base/hosted
  python3 -I import-hosted-draft.py --self-test --self-test-dir NEW_EMPTY_DIR [--self-test-lock-dir NEW_EMPTY_DIR2]

Exit codes: 0 imported; 2 usage or REST record refused; 3 digest or size mismatch; 4 unsafe zip member; 5 gate lock
held before the first write; 6 destination not new/empty or not named <side>/hosted; 7 run.txt missing or refused;
8 the gate lock was held after extraction (folder kept, recorded). Codes 2 to 7 write nothing.
"""

import argparse
import datetime
import fcntl
import hashlib
import json
import os
import shutil
import stat
import sys
import warnings
import zipfile

REPO = "Broiler-Platform/Broiler.VM"
WORKFLOW_PATH = ".github/workflows/test262-evidence.yml"
ARTIFACT_NAME = "test262-evidence"
DISPATCH_REF = "refs/heads/main"
BUNDLE_PREFIX = "docs/evidence/sjl-15-001/w2"
GATE_LOCK = "/dev/shm/s2-gate.lock"
MAX_TOTAL_BYTES = 4 * 1024 * 1024 * 1024  # refuse a zip whose members expand past this (sanity, not a finding)
MAX_RUN_TXT = 1024 * 1024
CHUNK = 1024 * 1024

# The prefixes the workflow's step "Record what was run" writes (test262-evidence.yml at 4e86bdb4, blob 740a70f8).
P_REPOSITORY = "repository: "
P_WORKFLOW_RUN = "workflow run: "
P_DISPATCHED = "dispatched ref: "
P_TESTED_COMMIT = "tested commit: "
P_TESTED_TREE = "tested tree: "
P_INPUTS = "inputs: "
P_FORMS = "forms: "


class Refusal(Exception):
    def __init__(self, code, message):
        super().__init__(message)
        self.code = code


def utc_now():
    return datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ")


def sha256_file(path):
    h = hashlib.sha256()
    size = 0
    with open(path, "rb") as f:
        while True:
            b = f.read(CHUNK)
            if not b:
                break
            h.update(b)
            size += len(b)
    return h.hexdigest(), size


def gate_lock_held(lock_path):
    """True if /proc/locks shows any lock on the lock file's inode. Read-only: never opens the lock for locking."""
    try:
        st = os.stat(lock_path)
    except FileNotFoundError:
        return False
    dev_major, dev_minor = os.major(st.st_dev), os.minor(st.st_dev)
    with open("/proc/locks", "r", encoding="ascii", errors="replace") as f:
        for line in f:
            # e.g. "1: FLOCK  ADVISORY  WRITE 12345 00:1a:123456 0 EOF" (device major:minor in hex, inode in decimal);
            # a waiter's line has "->" after the number and is matched the same way.
            for field in line.split():
                if field.count(":") != 2:
                    continue
                maj, mnr, ino = field.split(":")
                try:
                    if int(maj, 16) == dev_major and int(mnr, 16) == dev_minor and int(ino) == st.st_ino:
                        return True
                except ValueError:
                    continue
    return False


def lock_check(a, when):
    """One read-only lock check; returns (the line imported.txt records, whether the lock is held)."""
    if a.no_lock_check:
        return "gate-lock-check (%s): skipped (--no-lock-check; not for the real import)" % when, False
    held = gate_lock_held(a.gate_lock)
    return "gate-lock-check (%s, %s): %s (%s, /proc/locks, read only)" % (
        when, utc_now(), "HELD" if held else "not held", a.gate_lock), held


def load_json(path, what):
    try:
        with open(path, "rb") as f:
            raw = f.read()
        return raw, json.loads(raw.decode("utf-8"))
    except (OSError, ValueError) as e:
        raise Refusal(2, "%s: cannot read %s: %s" % (what, path, e))


def check_artifact(art, artifact_id, run_id, dispatch_commit):
    problems = []
    if art.get("id") != artifact_id:
        problems.append("artifact id %r is not %r" % (art.get("id"), artifact_id))
    if art.get("name") != ARTIFACT_NAME:
        problems.append("artifact name %r is not %r" % (art.get("name"), ARTIFACT_NAME))
    if art.get("expired") is not False:
        problems.append("artifact expired is %r" % (art.get("expired"),))
    wr = art.get("workflow_run") or {}
    if wr.get("id") != run_id:
        problems.append("artifact's workflow_run.id %r is not %r" % (wr.get("id"), run_id))
    if wr.get("head_sha") is not None and wr.get("head_sha") != dispatch_commit:
        problems.append("artifact's workflow_run.head_sha %r is not %r" % (wr.get("head_sha"), dispatch_commit))
    digest = art.get("digest")
    if not isinstance(digest, str) or not digest.startswith("sha256:") or len(digest) != len("sha256:") + 64:
        problems.append("artifact digest %r is not sha256:<64 hex>" % (digest,))
    else:
        try:
            int(digest[len("sha256:"):], 16)
        except ValueError:
            problems.append("artifact digest %r is not hex" % (digest,))
    if problems:
        raise Refusal(2, "artifact record refused: " + "; ".join(problems))
    return digest[len("sha256:"):].lower()


def check_run(run, run_id, dispatch_commit):
    problems = []
    if run.get("id") != run_id:
        problems.append("run id %r is not %r" % (run.get("id"), run_id))
    path = run.get("path") or ""
    if path.split("@", 1)[0] != WORKFLOW_PATH:
        problems.append("run path %r is not %r" % (path, WORKFLOW_PATH))
    if run.get("event") != "workflow_dispatch":
        problems.append("run event %r is not workflow_dispatch" % (run.get("event"),))
    if run.get("head_sha") != dispatch_commit:
        problems.append("run head_sha %r is not the dispatched ref's commit %r" % (run.get("head_sha"), dispatch_commit))
    if run.get("status") != "completed":
        problems.append("run status %r is not completed" % (run.get("status"),))
    repo = ((run.get("repository") or {}).get("full_name"))
    if repo is not None and repo != REPO:
        problems.append("run repository %r is not %r" % (repo, REPO))
    if problems:
        raise Refusal(2, "run record refused: " + "; ".join(problems))


def safe_members(zf):
    """Return the zip's members as (info, relative path) after refusing anything unsafe. Directories are skipped."""
    seen = set()
    total = 0
    out = []
    for info in zf.infolist():
        name = info.filename
        if "\x00" in name or "\\" in name:
            raise Refusal(4, "member %r: NUL or backslash in name" % (name,))
        if name.startswith("/") or (len(name) > 1 and name[1] == ":"):
            raise Refusal(4, "member %r: absolute path" % (name,))
        parts = [p for p in name.split("/") if p not in ("", ".")]
        if any(p == ".." for p in parts):
            raise Refusal(4, "member %r: '..' in path" % (name,))
        mode = (info.external_attr >> 16) & 0xFFFF
        if mode and stat.S_ISLNK(mode):
            raise Refusal(4, "member %r: a symbolic link" % (name,))
        if info.is_dir():
            continue
        # A member written without file-type bits (Python's writestr gives 0o600, and other zip writers give 0) carries
        # no type and is a plain file; only a member whose type bits name another kind is refused. (W2-8b's fix after
        # the first self-test, whose good case was refused here: "member 'run.txt': not a regular file (mode 600)".)
        if stat.S_IFMT(mode) and not stat.S_ISREG(mode):
            raise Refusal(4, "member %r: not a regular file (mode %o)" % (name, mode))
        rel = "/".join(parts)
        if not rel:
            raise Refusal(4, "member %r: empty path" % (name,))
        if rel in seen:
            raise Refusal(4, "member %r: duplicate path" % (name,))
        seen.add(rel)
        total += info.file_size
        if total > MAX_TOTAL_BYTES:
            raise Refusal(4, "members expand past %d bytes" % MAX_TOTAL_BYTES)
        out.append((info, rel))
    return out


def check_run_txt(text, tested_commit, dispatch_commit, run_id):
    """run.txt as the workflow's step 'Record what was run' writes it. Every checked line must appear exactly once and
    equal what is expected; the dispatched-ref line never stands in for the tested-commit line."""
    lines = text.splitlines()
    problems = []
    found = {}

    def one(prefix):
        hits = [ln for ln in lines if ln.startswith(prefix)]
        if len(hits) != 1:
            problems.append("%d lines begin %r (exactly one expected)" % (len(hits), prefix))
            return None
        found[prefix] = hits[0]
        return hits[0][len(prefix):]

    v = one(P_REPOSITORY)
    if v is not None and v != REPO:
        problems.append("repository %r is not %r" % (v, REPO))
    v = one(P_WORKFLOW_RUN)
    if v is not None and ("/%s/actions/runs/%d (attempt " % (REPO, run_id)) not in v:
        problems.append("workflow run %r is not run %d of %s" % (v, run_id, REPO))
    v = one(P_DISPATCHED)
    if v is not None and v != "%s at %s" % (DISPATCH_REF, dispatch_commit):
        problems.append("dispatched ref %r is not %r" % (v, "%s at %s" % (DISPATCH_REF, dispatch_commit)))
    v = one(P_TESTED_COMMIT)
    if v is not None and v != tested_commit:
        problems.append("tested commit %r is not %r" % (v, tested_commit))
    v = one(P_TESTED_TREE)
    if v is not None and v != "clean":
        problems.append("tested tree %r is not 'clean'" % (v,))
    v = one(P_INPUTS)
    if v is not None:
        try:
            inputs = json.loads(v)
            if not isinstance(inputs, dict) or inputs.get("commit") != tested_commit:
                problems.append("inputs' commit %r is not %r" % (
                    inputs.get("commit") if isinstance(inputs, dict) else None, tested_commit))
            if not isinstance(inputs, dict) or inputs.get("forms") != "both":
                problems.append("inputs' forms %r is not 'both'" % (
                    inputs.get("forms") if isinstance(inputs, dict) else None,))
        except ValueError:
            problems.append("inputs line is not JSON: %r" % (v,))
    forms = [ln for ln in lines if ln.startswith(P_FORMS)]
    if problems:
        raise Refusal(7, "run.txt refused: " + "; ".join(problems))
    return [found[p] for p in (P_REPOSITORY, P_WORKFLOW_RUN, P_DISPATCHED, P_TESTED_COMMIT, P_TESTED_TREE, P_INPUTS)] + forms


def preflight(a):
    """Every check that needs no write. Raises Refusal; writes nothing."""
    if a.side not in ("base", "after"):
        raise Refusal(2, "--side must be base or after")
    dest = os.path.abspath(a.dest)
    if os.path.basename(dest) != "hosted" or os.path.basename(os.path.dirname(dest)) != a.side:
        raise Refusal(6, "--dest must end with %s/hosted, mirroring %s/%s/hosted/" % (a.side, BUNDLE_PREFIX, a.side))
    if os.path.exists(dest) and (not os.path.isdir(dest) or os.listdir(dest)):
        raise Refusal(6, "--dest exists and is not an empty folder: %s" % dest)
    line, held = lock_check(a, "at start")
    checks = [line]
    if held:
        raise Refusal(5, "the gate lock %s is held: import only outside every locked run" % a.gate_lock)

    art_raw, art = load_json(a.artifact_json, "artifact record")
    run_raw, run = load_json(a.run_json, "run record")
    digest_hex = check_artifact(art, a.artifact_id, a.run_id, a.dispatch_commit)
    check_run(run, a.run_id, a.dispatch_commit)

    zip_sha, zip_size = sha256_file(a.zip)
    if zip_sha != digest_hex:
        raise Refusal(3, "zip sha256 %s does not equal GitHub's digest %s; nothing written" % (zip_sha, digest_hex))
    if art.get("size_in_bytes") is not None and art.get("size_in_bytes") != zip_size:
        raise Refusal(3, "zip size %d does not equal the artifact's size_in_bytes %r; nothing written"
                      % (zip_size, art.get("size_in_bytes")))

    try:
        with zipfile.ZipFile(a.zip) as zf:
            members = safe_members(zf)
            run_txt = [info for info, rel in members if rel == "run.txt"]
            if len(run_txt) != 1:
                raise Refusal(7, "the zip holds %d run.txt at its root (one expected); nothing written" % len(run_txt))
            if run_txt[0].file_size > MAX_RUN_TXT:
                raise Refusal(7, "run.txt is larger than %d bytes" % MAX_RUN_TXT)
            with zf.open(run_txt[0], "r") as f:
                text = f.read().decode("utf-8", errors="replace")
    except zipfile.BadZipFile as e:
        raise Refusal(4, "not a readable zip: %s" % e)
    run_txt_lines = check_run_txt(text, a.tested_commit, a.dispatch_commit, a.run_id)
    return dict(dest=dest, art=art, run=run, run_raw=run_raw, digest_hex=digest_hex, zip_sha=zip_sha,
                zip_size=zip_size, member_count=len(members), run_txt_lines=run_txt_lines, checks=checks)


def extract(zip_path, dest_extracted):
    os.mkdir(dest_extracted)
    with zipfile.ZipFile(zip_path) as zf:
        members = safe_members(zf)  # checked again on the copied zip
        root = os.path.realpath(dest_extracted)
        for info, rel in members:
            target = os.path.realpath(os.path.join(dest_extracted, rel))
            if not target.startswith(root + os.sep):
                raise Refusal(4, "member %r: resolves outside the folder" % (info.filename,))
            os.makedirs(os.path.dirname(target), exist_ok=True)
            with zf.open(info, "r") as src, open(target, "xb") as dst:  # CRC is checked by zipfile on read
                shutil.copyfileobj(src, dst, CHUNK)


def list_files(folder):
    rows = []
    for dirpath, dirnames, filenames in os.walk(folder):
        dirnames.sort()
        for fn in sorted(filenames):
            p = os.path.join(dirpath, fn)
            rel = os.path.relpath(p, folder).replace(os.sep, "/")
            digest, size = sha256_file(p)
            rows.append((rel, digest, size))
    rows.sort()
    return rows


def do_import(a, _after_extract_hook=None):
    started = utc_now()
    pf = preflight(a)  # writes nothing
    dest = pf["dest"]
    checks = pf["checks"]

    line, held = lock_check(a, "before the first write")
    checks.append(line)
    if held:
        raise Refusal(5, "the gate lock %s was taken before the first write; nothing written" % a.gate_lock)

    os.makedirs(dest, exist_ok=True)
    zip_dst = os.path.join(dest, "test262-evidence.zip")
    shutil.copyfile(a.zip, zip_dst)
    if sha256_file(zip_dst)[0] != pf["digest_hex"]:
        raise Refusal(3, "the copied zip's sha256 differs from GitHub's digest (folder left as written: %s)" % dest)
    with open(os.path.join(dest, "run.json"), "xb") as f:
        f.write(pf["run_raw"])
    extract(zip_dst, os.path.join(dest, "extracted"))
    if _after_extract_hook is not None:  # self-test only
        _after_extract_hook()

    line, overlapped = lock_check(a, "after extraction")
    checks.append(line)

    files = list_files(dest)  # imported.txt is written after, so it does not list itself
    with open(os.path.abspath(__file__), "rb") as f:
        self_sha = hashlib.sha256(f.read()).hexdigest()
    art, run = pf["art"], pf["run"]
    wr = art.get("workflow_run") or {}
    extracted = [r for r in files if r[0].startswith("extracted/")]
    run_json_sha = [d for rel, d, s in files if rel == "run.json"][0]
    lines = [
        "# %s" % a.side,
        "source run id %d (run.json id %s), artifact id %d, artifact %s" % (
            a.run_id, run.get("id"), a.artifact_id, art.get("name")),
        "zip sha256 %s (GitHub's digest: %s; equal), %d bytes, copied from %s (the download)" % (
            pf["zip_sha"], art.get("digest"), pf["zip_size"], os.path.abspath(a.zip)),
        "run.json sha256 %s" % run_json_sha,
        "imported %s; extracted into %s/hosted/extracted (new empty directory), %d files" % (
            utc_now(), a.side, len(extracted)),
        "## the fields above are window 1's (blob f8f340d7 at 82990052); window 2's further fields follow",
        "import of one test262-evidence artifact (bundle sjl-15-001, window 2, side %s)" % a.side,
        "bundle-path: %s/%s/hosted/" % (BUNDLE_PREFIX, a.side),
        "form: per-side imported.txt, a session reading [S]; window 1's combined three-copy form not taken",
        "repository: %s" % REPO,
        "workflow: %s" % WORKFLOW_PATH,
        "run-id: %d" % a.run_id,
        "run-attempt: %s" % run.get("run_attempt"),
        "run-event: %s" % run.get("event"),
        "run-head-branch: %s" % run.get("head_branch"),
        "run-head-sha (the dispatched ref's commit): %s" % run.get("head_sha"),
        "run-created-at: %s" % run.get("created_at"),
        "run-updated-at: %s" % run.get("updated_at"),
        "run-status: %s" % run.get("status"),
        "run-conclusion (recorded, not judged): %s" % run.get("conclusion"),
        "artifact-id: %d" % a.artifact_id,
        "artifact-name: %s" % art.get("name"),
        "artifact-size-in-bytes: %s" % art.get("size_in_bytes"),
        "artifact-digest (GitHub's): %s" % art.get("digest"),
        "artifact-created-at: %s" % art.get("created_at"),
        "artifact-expires-at: %s" % art.get("expires_at"),
        "artifact-workflow-run-head-sha: %s" % wr.get("head_sha"),
        "downloaded-at: %s" % a.downloaded_at,
        "import-started-at: %s" % started,
        "zip-sha256: %s" % pf["zip_sha"],
        "zip-size: %d" % pf["zip_size"],
        "zip-sha256-equals-github-digest: yes (checked before any write, and again on the copy)",
        "zip-members (files): %d" % pf["member_count"],
        "expected-tested-commit: %s" % a.tested_commit,
        "expected-dispatched-ref: %s at %s" % (DISPATCH_REF, a.dispatch_commit),
        "run.txt-checked (each prefix exactly once, each equal to what is expected; checked before any write):",
    ]
    lines += ["  %s" % ln for ln in pf["run_txt_lines"]]
    lines += checks
    lines += [
        "import-tool: %s sha256 %s" % (os.path.basename(os.path.abspath(__file__)), self_sha),
        "python: %s" % sys.version.split()[0],
        "reading: none (no report is read; W2-9 judges)",
        "## files (path below extracted/, sha256), window 1's section",
    ]
    for rel, digest, size in extracted:
        lines.append("%s  %s" % (rel[len("extracted/"):], digest))
    lines.append("files (sha256  size  path, relative to this folder; imported.txt not listed):")
    for rel, digest, size in files:
        lines.append("%s  %d  %s" % (digest, size, rel))
    lines.append("import-finished-at: %s" % utc_now())
    if overlapped:
        lines.append("OVERLAP: the gate lock was held after extraction; a locked run started during this import "
                     "(R0:80-81). Folder kept as the record; an owner item.")
    with open(os.path.join(dest, "imported.txt"), "x", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines) + "\n")
    if overlapped:
        raise Refusal(8, "the gate lock was held after extraction: recorded in %s/imported.txt" % dest)
    print("imported %s side into %s (%d files; zip sha256 %s = GitHub's digest)"
          % (a.side, dest, len(files), pf["zip_sha"]))
    return 0


def self_test(work, lock_dir=None):
    """Synthetic only: no download, no real artifact, no report. W2-8b runs it once, outside every lock."""
    work = os.path.abspath(work)
    if os.path.exists(work) and os.listdir(work):
        raise Refusal(2, "--self-test-dir must be new or empty")
    os.makedirs(work, exist_ok=True)
    lock_dir = os.path.abspath(lock_dir) if lock_dir else os.path.join(work, "locks")
    if os.path.exists(lock_dir) and os.listdir(lock_dir):
        raise Refusal(2, "--self-test-lock-dir must be new or empty")
    os.makedirs(lock_dir, exist_ok=True)
    tested = "2" * 40
    dispatched = "4" * 40
    other = "9" * 40

    def run_txt(commit=tested, dispatch=dispatched, tree="clean", inputs_commit=None, run_id=9, extra=""):
        return ("repository: %s\n"
                "workflow run: https://github.com/%s/actions/runs/%d (attempt 1)\n"
                "dispatched ref: %s at %s\n"
                "tested commit: %s\n"
                "tested tree: %s\n"
                "inputs: %s\n"
                "forms: bytecode native\n%s") % (REPO, REPO, run_id, DISPATCH_REF, dispatch, commit, tree,
                                                 json.dumps({"commit": inputs_commit or commit, "forms": "both"},
                                                            sort_keys=True), extra)

    def make_case(name, members, digest_override=None, size_override=None, run_overrides=None):
        d = os.path.join(work, name)
        os.mkdir(d)
        zp = os.path.join(d, "test262-evidence.zip")
        with warnings.catch_warnings():
            warnings.simplefilter("ignore")  # zipfile warns on a duplicate name, which one case makes on purpose
            with zipfile.ZipFile(zp, "w", zipfile.ZIP_DEFLATED) as zf:
                for m in members:
                    if isinstance(m, zipfile.ZipInfo):
                        zf.writestr(m, "target")
                    else:
                        zf.writestr(m[0], m[1])
        zsha, zsize = sha256_file(zp)
        art = {"id": 7, "name": ARTIFACT_NAME, "expired": False,
               "size_in_bytes": zsize if size_override is None else size_override,
               "digest": "sha256:" + (digest_override or zsha), "created_at": "x", "expires_at": "y",
               "workflow_run": {"id": 9, "head_sha": dispatched}}
        run = {"id": 9, "path": WORKFLOW_PATH, "event": "workflow_dispatch", "head_sha": dispatched,
               "status": "completed", "conclusion": "success", "run_attempt": 1,
               "repository": {"full_name": REPO}}
        run.update(run_overrides or {})
        with open(os.path.join(d, "artifact.json"), "w") as f:
            json.dump(art, f)
        with open(os.path.join(d, "run.json"), "w") as f:
            json.dump(run, f)
        return d

    def args_for(d, side="base", tested_commit=tested, lock=None):
        return argparse.Namespace(side=side, zip=os.path.join(d, "test262-evidence.zip"),
                                  artifact_json=os.path.join(d, "artifact.json"), run_json=os.path.join(d, "run.json"),
                                  run_id=9, artifact_id=7, tested_commit=tested_commit, dispatch_commit=dispatched,
                                  downloaded_at="2000-01-01T00:00:00Z", dest=os.path.join(d, "out", side, "hosted"),
                                  gate_lock=lock or os.path.join(d, "no-such-lock"), no_lock_check=False)

    results = []

    def expect(name, code, a, nothing_written=True, hook=None):
        try:
            do_import(a, hook)
            results.append((name, False))
            return
        except Refusal as e:
            ok = e.code == code
        if nothing_written:
            ok = ok and not os.path.exists(a.dest)
        results.append((name, ok))

    good = make_case("good", [("run.txt", run_txt()), ("shards/a/shard-0000.log.gz", b"\x1f\x8b")])
    a = args_for(good)
    rc = do_import(a)
    imp = os.path.join(a.dest, "imported.txt")
    ok = rc == 0 and os.path.exists(imp)
    if ok:
        with open(imp, encoding="utf-8") as f:
            body = f.read()
        ok = body.count("gate-lock-check (") == 3 and "tested commit: %s" % tested in body
    results.append(("good base zip imports, three lock checks recorded", ok))

    good_after = make_case("good-after", [("run.txt", run_txt(commit=dispatched))])
    results.append(("good after zip imports (tested commit = dispatched commit)",
                    do_import(args_for(good_after, "after", dispatched)) == 0))

    expect("wrong digest refused, nothing written", 3,
           args_for(make_case("digest", [("run.txt", run_txt())], digest_override="0" * 64)))
    expect("size_in_bytes mismatch refused, nothing written", 3,
           args_for(make_case("size", [("run.txt", run_txt())], size_override=1)))
    expect("'..' member refused, nothing written", 4,
           args_for(make_case("dotdot", [("../evil", "x"), ("run.txt", run_txt())])))
    expect("absolute member refused, nothing written", 4,
           args_for(make_case("abs", [("/evil", "x"), ("run.txt", run_txt())])))
    link = zipfile.ZipInfo("link")
    link.create_system = 3
    link.external_attr = (stat.S_IFLNK | 0o777) << 16
    expect("symbolic-link member refused, nothing written", 4,
           args_for(make_case("symlink", [link, ("run.txt", run_txt())])))
    expect("duplicate member refused, nothing written", 4,
           args_for(make_case("dup", [("run.txt", run_txt()), ("run.txt", run_txt())])))
    expect("wrong run head_sha refused, nothing written", 2,
           args_for(make_case("headsha", [("run.txt", run_txt())], run_overrides={"head_sha": other})))
    expect("wrong run event refused, nothing written", 2,
           args_for(make_case("event", [("run.txt", run_txt())], run_overrides={"event": "push"})))
    # After side: the dispatched-ref line carries the expected commit, but "tested commit:" names another.
    expect("dispatched ref alone does not pass for the tested commit, nothing written", 7,
           args_for(make_case("refonly", [("run.txt", run_txt(commit=other, inputs_commit=dispatched))]),
                    "after", dispatched))
    expect("inputs' forms not 'both' refused, nothing written", 7,
           args_for(make_case("forms", [("run.txt", run_txt().replace('"forms": "both"', '"forms": "native"'))])))
    expect("tested tree not clean refused, nothing written", 7,
           args_for(make_case("dirty", [("run.txt", run_txt(tree="dirty"))])))
    expect("two tested-commit lines refused, nothing written", 7,
           args_for(make_case("twice", [("run.txt", run_txt(extra="tested commit: %s\n" % tested))])))
    expect("run.txt missing refused, nothing written", 7,
           args_for(make_case("norun", [("other.txt", "x")])))
    a = args_for(make_case("side", [("run.txt", run_txt())]))
    a.dest = os.path.join(os.path.dirname(a.dest), "..", "after", "hosted")
    expect("dest not matching side refused, nothing written", 6, a)
    a = args_for(make_case("nonempty", [("run.txt", run_txt())]))
    os.makedirs(a.dest)
    with open(os.path.join(a.dest, "x"), "w") as f:
        f.write("x")
    expect("dest not empty refused", 6, a, nothing_written=False)

    # A held lock: flock(2) on a temporary file, as run.sh's flock(1) takes the gate lock. Run with
    # --self-test-lock-dir on /dev/shm's filesystem so /proc/locks' device numbers are read as for the real lock.
    lock1 = os.path.join(lock_dir, "held.lock")
    with open(lock1, "w") as lf:
        fcntl.flock(lf.fileno(), fcntl.LOCK_EX)
        results.append(("gate_lock_held sees a held flock", gate_lock_held(lock1)))
        expect("held gate lock refused at start, nothing written", 5,
               args_for(make_case("held", [("run.txt", run_txt())]), lock=lock1))
    results.append(("gate_lock_held sees a released flock as free", not gate_lock_held(lock1)))

    lock2 = os.path.join(lock_dir, "mid.lock")
    holder = {}

    def take_lock():
        holder["f"] = open(lock2, "w")
        fcntl.flock(holder["f"].fileno(), fcntl.LOCK_EX)

    open(lock2, "w").close()
    a = args_for(make_case("mid", [("run.txt", run_txt())]), lock=lock2)
    expect("lock taken during the import: exit 8, recorded", 8, a, nothing_written=False, hook=take_lock)
    if "f" in holder:
        holder["f"].close()
    imp = os.path.join(a.dest, "imported.txt")
    rec = False
    if os.path.exists(imp):
        with open(imp, encoding="utf-8") as f:
            rec = "OVERLAP" in f.read()
    results.append(("the overlap is recorded in imported.txt", rec))

    for name, ok in results:
        print("%s: %s" % ("ok" if ok else "FAIL", name))
    return 0 if all(ok for _, ok in results) else 1


def main(argv):
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    p.add_argument("--side", choices=("base", "after"))
    p.add_argument("--zip")
    p.add_argument("--artifact-json")
    p.add_argument("--run-json")
    p.add_argument("--run-id", type=int)
    p.add_argument("--artifact-id", type=int)
    p.add_argument("--tested-commit")
    p.add_argument("--dispatch-commit")
    p.add_argument("--downloaded-at")
    p.add_argument("--dest")
    p.add_argument("--gate-lock", default=GATE_LOCK)
    p.add_argument("--no-lock-check", action="store_true",
                   help="skip the read-only gate-lock checks (recorded in imported.txt; not for the real import)")
    p.add_argument("--self-test", action="store_true")
    p.add_argument("--self-test-dir")
    p.add_argument("--self-test-lock-dir", help="new empty folder for the self-test's lock files (use /dev/shm's filesystem)")
    a = p.parse_args(argv)
    try:
        if a.self_test:
            if not a.self_test_dir:
                raise Refusal(2, "--self-test needs --self-test-dir")
            return self_test(a.self_test_dir, a.self_test_lock_dir)
        for req in ("side", "zip", "artifact_json", "run_json", "run_id", "artifact_id", "tested_commit",
                    "dispatch_commit", "downloaded_at", "dest"):
            if getattr(a, req) is None:
                raise Refusal(2, "--%s is required" % req.replace("_", "-"))
        for c in (a.tested_commit, a.dispatch_commit):
            if len(c) != 40 or any(ch not in "0123456789abcdef" for ch in c):
                raise Refusal(2, "commits are given as forty lower-case hex digits: %r" % c)
        return do_import(a)
    except Refusal as e:
        print("refused (%d): %s" % (e.code, e), file=sys.stderr)
        return e.code


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
