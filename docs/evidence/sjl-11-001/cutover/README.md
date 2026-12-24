<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# sjl-11-001, `cutover/`: every JavaScript root published in three modes at SJL-11.4's cut-over

**Collected:** 2026-12-24, at commit `433bedd4ed2488db9db0370d6ba88e11ef1e7d46` of the cut-over's branch, from a clean clone, by bundle sjl-7-001's `collect-area.py --only cutover-closures` as it stood before
`07e229c9` pruned its siblings, with `NuGetAudit=false` in the environment, as bundle `sjl-13-001`'s publication was taken. **It is no verdict.** SJL-11.6 reads gate clause 12.

ExecutionOnly, SliceCompiler, Conformance, Cli and PolyglotCli each published and ran under the JIT, trimmed and as Native AOT; the Android root is exclusion EX-126, as before. Every one of them carries
`Broiler.Regex`, which `docs/compositions.md` names from this change.

- `identity.txt`: the commit, the SDK and the machine. Its first line names this bundle, where the collector writes sjl-7-001's.
- `closures/closure-<root>.txt` and `catalog-<root>.txt`: what each image holds and prints.
- `closures/mstat.sha256`: the digest of each Native AOT image's record. The records are not committed.
- `closures/publish-and-run*.log`: every publish and run. The scratch folder's path is written `<scratch>`.

**An earlier collection, at `690ff072`, is not kept.** The slice compiler's checks failed in it, in all three modes: "regular-expression matching is charged proportionally to its input". `433bedd4` declares
that family's granularity (JSD-0090, section 6), and this collection was taken after it.
