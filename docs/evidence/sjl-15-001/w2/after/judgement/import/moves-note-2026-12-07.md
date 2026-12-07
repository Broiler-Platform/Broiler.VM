# A note on `moves.tsv` (2026-12-07, W2-9's fixer)

*(Written after the review of the evidence head `2ed2642a`; `moves.tsv`, `import.log`, `pre-verify.txt` and
`post-verify.txt` are left as written.)*

**What the `lists-sha256` column holds.** It is not the SHA-256 of a folder's `hashes.txt`, as `layout.md` section 3.2
describes it. `import-w2.sh`'s move step finds the folder's hash lists with its `lists()` function (every file named
`hashes.txt` or `hashes-*.sha256` under the folder, the verifiers' `verify-*` folders left out), writes one line
"<list path in the folder> <the list's SHA-256>" per list, and records the first 16 hex digits of the SHA-256 of those
lines. It names the set of lists the move carried; it is not a check of any file.

**Six moves had no list `lists()` recognises**, so their check before and after the move was empty, although
`import.log` says "lists verify as before" for each (the value `e3b0c44298fc1c14` is the digest of empty input). Each
folder is covered as follows:

| Move | Covered by |
|---|---|
| `ev/hosted-import/w2/base/hosted` to `w2/base/hosted` | its own `imported.txt` (the zip with GitHub's digest, `run.json` and every extracted member by SHA-256), and `w2/stages/w2-8b-part-a/hashes-post.sha256`, read through the import layout |
| `ev/hosted-import/w2/after/hosted` to `w2/after/hosted` | the same, for the after side |
| `ev/base-bytes-stop1` to `w2/first-takings/base-bytes-stop1` | `w2/stages/w2-6-w2-7/stop-w27-base-bytes-1.files.sha256` (its seven files) |
| `ev/listing` to `w2/stages/w2-6b-listing/listing` | `listing-r-c-h.sha256` beside it (the listing's SHA-256, `07a6ca40...`, equal to `w2/listing-r-c-h.md`'s) |
| `ev/listing-in` to `w2/stages/w2-6b-listing/listing-in` | four of its five files by the SHA-256s of the listing's sources table (section 1: `mapping.tsv` and the three dated lists); its `sources.txt` (SHA-256 `a21a7f47080a979d72562c9df56285d875d4694f444b361ebec54ca87b5af784`) is named by no hash list, and is covered only by the import's blob check (`blobcheck.txt`) and by `manifest.json` |
| `ev/hosted-dl` to `w2/stages/w2-8b-part-a/hosted-dl` | `w2/stages/w2-8b-part-a/hashes-post.sha256`, its twelve files, read through the import layout |

Every other move carried at least one list, and `pre-verify.txt` and `post-verify.txt` give each list's check before and
after it.
