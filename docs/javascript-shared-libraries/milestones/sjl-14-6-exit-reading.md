# SJL-14.6: the exit reading

**Read 2026-12-27, and confirmed by the owner the same day** (answer 243a: "Confirm, open & merge", to "Do you confirm the SJL-14 reading, and should I open the three pull requests and merge them once their checks are green?").

**Clauses 1 to 5 of SJL-14 are read met, 2 and 3 on weaker evidence. Clause 6 waits for its measurement.** The [milestone](sjl-14-broiler-js-syntax.md) holds the clauses. All
the evidence is Broiler.JS's, in its bundle `sjl-14-001`: the base commit is `69a8a13b`, the after commit the cut-over's merge `83a9bd82`. Nothing was run for this reading.

**The gate itself is not met.** It needs clause 6, and the gates SJL-14 waits on, which wait for SJL-3's clause 13. Nothing is accepted, since review is deferred.

**Noted 2026-12-27: clause 6 is withdrawn**, by the owner's choice under [SJL-D-23](../decisions.md#sjl-d-23), and so is SJL-3's clause 13. Part I is not taken. Sections 1 and 3 are left as they were read.

## 1. The clauses

| # | Clause | Evidence | Reading |
|---|---|---|---|
| 1 | The compiler and the portable compiler parse with the shared frontend | The source at `83a9bd82`, as the rule asks: `FastCompiler.cs`, `DirectEvalSupport.cs` and `ModuleSourceAnalysis.cs` parse through `SharedSyntaxBridge`, whose every parse is the library's `SyntaxParser.Parse`; `PortableCompiler.cs` calls that itself | Met |
| 2 | The implementations on SJL-14.5's deletion list are absent; the names the adapter keeps are obsolete facades | Part K, read met at its third reading | Met, on weaker evidence |
| 3 | test262 per path meets the rule, and every correction is listed | Part A, read met at its second reading | Met, on weaker evidence |
| 4 | The portable compiler's suite passes, its closure holds no runtime, the sample's program is identical, publishes with Native AOT and runs | Part E, read met | Met |
| 5 | `Ast` and `Parser` are obsolete adapter packages; the pristine consumer passes; the downstream runs lose no test | Parts F and G, read met | Met |
| 6 | Broiler.JS's parse measurement meets its rule | Part I, not taken: [the owner's lane](../lane-sessions.md) | **Open** |

**Weaker evidence, to be named with the verdicts.**
- **2:** part K was read not met twice, for hits that are no implementation: words in the bridge's message texts, and one member of a .NET type. The owner's answers 15 and 16
  admitted those kinds after they were seen.
- **3:** part A was first read not met for two rows. One, `for-of/head-await-using-bound-names-in-stmt.js`, is an improvement with no row of its own among the corrections. The other,
  `new-covered-expression-is-valid.js` in its Terser form, is skipped after because Node refuses what the minifier writes. The owner's answer 12 admitted both.
- **5:** Broiler.JSeal's base run kept no test names and was taken again after the after runs, on the same bytes.

## 2. Part C, which is read not met

Part C compared the old parser and the bridge side by side at the base, before the cut-over. It is no clause's evidence: the rule gives no clause to it.

It stays not met for one file, `test/staging/sm/regress/regress-610026.js`, which evaluates millions of empty blocks and ran past the time limit with the bridge on. The cut-over fixed
that (decision B8). In part A's runs both of the file's variants pass before and after, so clause 3 is not touched. Part C itself is not read again, since it compares a switch that no
longer exists.

Parts B, D, H and J are no clause's evidence either. D, H and J are read met, D and J on weaker evidence. B is read met at the three commits its section of 2026-11-15 names, under a
reading of the rule's words that the owner may still replace.

## 3. What is left

1. Part I on the workstation, and clause 6 with it.
2. The bundle's `manifest.json`. It names every file of the bundle by its digest, so it is written once part I's folder is in.
3. The gate, with SJL-3's clause 13.
