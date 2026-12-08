# W2-9b (bundle sjl-15-001, window 2): how answer 62a is applied to part S's census, written before any attribution

Written 2026-12-08 from 05:43Z (`date -u`), by stage W2-9b, before any of the 148 census lines that are no row of the
list of record was attributed to a file or a kind by a script of this stage, and before any part S verdict. It is hashed
into `applying-62a.sha256` (the hash alone on its line) with its time in `applying-62a-hashed-at.txt`, and the script it
names is written and hashed after it and before that script runs. It takes the readings it names as the session's [S],
each with the alternative not taken. It decides no verdict.

## 0. What was seen before this file was written (answers 26 to 31's disclosure form)
- W2-9's outputs as committed at the evidence head `70d30326`: `w2/after/judgement/parts/census-summary.txt` and
  `census-moves.tsv` (the 148 keys: `census-inputs` 76, `census-test` 72, by kind as W2-9 counted them), `b4-summary.txt`,
  W2-9's `readings.md`, both addenda and `parts-census-w2.py`; the listing `w2/listing-r-c-h.md` (sections 1, 2, 3, the
  head of 5.1 with the first rows of its file table, and the class C rule in `listing-r-c-h.py`'s header); both census
  outputs at both commits (`w2/{base,after}/census-{inputs,test}.txt`), whole.
- The census's source at both trees and the compare tool at the after tree, read for section 1 below.
- Three counts this stage took while reading, before this file, by ad hoc commands whose output is not kept as evidence:
  (i) the base run-1 report's B4 rows by goal and outcome (script 54,601 rows, module 1,137, json 13), and the module rows
  by id letter (T 1,107, J 27, V 3); (ii) of the 1,107 module-goal T inputs, 352 are in `census-test`'s pool (each paired
  with its B1 `module` row) and so 755 are not; (iii) the base B4 rows' construct messages by text (for example "the
  construct Export is not admitted by the declared feature manifest" on 756 base diagnostics). No census line was
  attributed to any file by these counts.
- What the census outputs themselves show and this file therefore already knows: `census-test`'s `Export` line
  (`Export|414|735` at the base) is absent after; its `Import` line moves from `Import|1372|1713` to `Import|467|584`; and
  the after outputs hold the first-refusal lines `ModuleDeclarationOutsideModuleGoal|725` (`census-test`) and `|11`
  (`census-inputs`), which the base outputs do not hold. These lines are among the 148.

## 1. What the census is, from its source (members, not lines)
- **The file set.** `Program.Census` (the slice compiler composition) enumerates `*.js` files under each directory it is
  given (`Directory.EnumerateFiles(directory, "*.js", ...)`), sorts them ordinally and hands their texts to
  `SliceConstructCensus.Take`. `census-inputs` is taken over `src/tests/corpus/parse-1/inputs/`, `census-test` over the
  pinned suite's `test/` (R0's part S population). A `.mjs` input is read by neither census.
- **The parse, after.** `SliceConstructCensus.TakeOnTheDeclaredStack` calls `JsFrontend.ParseSlice(source, Options,
  model: false)` with `SliceConstructCensus.Options` = `SliceGoal.Script`, `allowTopLevelAwait: true`,
  `SliceParseOptions.MaximumSupportedNestingDepth`. `JsFrontend.Request` sets the library's `TopLevelAwait` only for the
  module goal (`goal == ParseGoal.Module && options.AllowTopLevelAwait`), so the census's after parse is the library's
  Script-goal parse, model off, at the deepest nesting. A refused file (`unit.Refusal is not null || unit.Tree is
  null`) is counted under `unit.Refusal.Code` in `ParseFailures` and contributes nothing else; a parsed file is counted
  in `FilesParsed`, its constructs by `SliceModelSemantics.Census(unit.Tree, unit.Tokens)` (occurrences per kind, and
  the set `here` of kinds it holds), and in `FilesCompiled` when `here` is empty.
- **The parse, base.** The same member at the base tree ran `SliceTokenizer.Tokenize` and `SliceParser.ParseProgram`
  under the same `Options` (Script goal, top-level `await` allowed, deepest nesting); the first tokenizer or parser
  diagnostic's code was the file's failure; a parsed file was walked by the census's own `Walk`.
- **What the census never reads.** Neither tree's census runs the slice static semantics, the manifest's admission or
  the lowering: no B4 diagnostic other than a parse refusal reaches it. A change in a B4 list's static-semantic,
  admission or lowering codes moves no census line by itself.
- **The printed lines** (`Program.Census` and `Program.Curve`):
  - `# broiler.javascript.slice construct census over N files` (`FilesRead`): moves only with the file set.
  - `# P parsed, D did not, and C contain nothing outside the declared manifest` (`FilesParsed`; `FilesRead -
    FilesParsed - FilesThatFaulted`; `FilesCompiled`): P and D move only with a file's parse status; C with a parsed
    file's set `here` becoming or ceasing to be empty.
  - `construct|files|occurrences` per kind with files > 0 (`SliceCensus.Files`, `.Occurrences`): moves with a parsed
    file's counts of that kind, or with a file holding that kind changing its parse status; the line appears or goes as
    its file count reaches or leaves zero.
  - `code|count` per first refusal (`SliceCensus.ParseFailures`): moves only with a file not parsed at one commit or
    both: one changing its parse status, or one refused at both whose first refusal's code changes (that file moves two
    such lines and no other line).
  - `constructs-needed|files` (`Program.Curve`, which re-takes the census file by file and keeps a need set for a parsed
    file only): moves with a parsed file's set `here` changing size, or with a file changing its parse status.
  - `rank|construct|files-newly-admissible|files-admissible-in-total` (`Program.Curve`, over the ranking by
    `SliceCensus.Files`): moves with any parsed file's set `here` (through the ranking or the subset test) or with any
    file's parse status; a rank line appears or goes as its count moves.
  - `# A of P parsed files are admissible once all R ranked constructs are admitted`: P and A with parse status (A = P
    by construction), R with the number of kinds that some parsed file holds.
- **The compare tool** (`eng/compare-parse-corpus.py` at the after tree): `identity` compares each `--census` pair byte
  for byte (`read_census`) and reports the first differing line, "no class admits a census difference"; it attributes no
  line to any file. No retained output gives a per-file census at either commit (the listing's section 7 says the same:
  "no per-file census in the base's reports; not checkable").

## 2. Answer 62a's premises, as checked here
62a's chosen text: "An out-of-pool file parses at both commits, so it can move a census line only through its construct
counts, and the list holds those files by row. A line moved by pool files and listed census files is admitted under 55c."
- **The pools** are the listing's file tables (sections 5.1 and 5.2: 395 and 5,123 files), as answer 55c reads "that
  census's pool". The listed census files are the list of record's `census-file-inputs` and `census-file-test` rows (3
  and 137), read by path.
- **The census's file set** is read from the base tree's `parse-1` manifest: a `census-inputs` file is an input whose
  path begins `inputs/` and ends `.js`; a `census-test` file one whose path begins `test/` and ends `.js` (each B4 input
  is one such file at most). The script checks that the counts equal the census outputs' "over N files" lines.
- **(P1) every B4-moved file outside its census's pool parses at both commits.** A census parse is shown for a file at a
  commit when its B4 row there is accepted, or refused with an admission code (2104, 2204 or 2206) in its list, *and*
  its B4 goal is `script`.
  - Reading P1-a [S]: the admission and the lowering run only over a tree the slice path parsed, so an admission code
    in a list (or an accepted outcome) shows that commit's slice parse of the text under the Script goal gave no parse
    refusal; the census parses the same text under the same goal, model off (after) and at a deeper nesting, so it
    parses it too. Its known gap, recorded and not closed here: at the base the census allows top-level `await` and B4's
    Script options do not, so a text using `await` where the two differ is read the same by this reading; the list of
    record's census-file rows hold that kind by row where it moves construct counts ("`await` or `yield` used as a
    name"). *Not taken:* requiring a per-file census at the base, which no run took.
  - Reading P1-b [S]: a B4 input of goal `module` whose path the census reads is **not** shown to parse in the census
    by its slice lists, because its lists are the Module goal's parse and the census reads it under the Script goal. At
    the after commit the library refuses a module declaration (`import` or `export` declaration) under the Script goal,
    which the after outputs' `ModuleDeclarationOutsideModuleGoal` lines count; at the base the slice parser parsed such
    declarations under the Script goal (the base `census-test` counts `Export` in 414 parsed files). A module-goal file
    holding an `export` (its base B4 list names "the construct Export") is therefore shown *not* to parse at the after
    commit, whatever its B4 lists. *Not taken:* treating admission codes under the Module goal as showing the census's
    Script-goal parse, which the census's `Options` contradict.
  - Reading P1-c [S]: P1 is checked for every file of each census outside its pool, B4-moved or not (B4-moved: any
    column of its B4 row differs between the base and after run-1 reports). 62a's words name the B4-moved files; a file
    whose B4 row does not move can still move a census line, and 55c admits a line only "when every file moving it is in
    that census's pool". *Not taken:* checking the B4-moved files alone, which would leave a file that moves a line
    unread.
  - The brief's two files ("all but two in their base list"): found by the script as the B4-moved out-of-pool files of
    script goal whose base list holds no admission code; for each, the script prints its base and after lists and what,
    if anything, shows a base parse: an accepted base outcome, or a base code the slice path reports only over a parsed
    tree (a static-semantic code of rows SL3, DE3 or EE1, a module code 2401-2405, or a lowering code 2301-2303 at the
    base); a list holding only tokenizer or parser codes (row SL2) shows no parse. Reading P1-d [S]: such a code shows
    the base parse under P1-a's terms. *Not taken:* admission codes only, as the brief's words have it, which would leave
    the two unshown even where their lists show the parse.
- **(P2) such a file can move a line of that kind only through its construct counts, and every file whose construct
  counts move is held by a census-file row.**
  - First half, by the census's definition (section 1): a file the census parses at both commits moves a `#` line (its
    C or R part only), a construct line, a constructs-needed line or a rank line only through its construct counts (its
    occurrences per kind and its set `here`), and moves no first-refusal line at all. It holds for every kind the 148
    hold (`#`, construct, constructs-needed, rank, first-refusal) for files parsed at both commits; for a file not parsed
    at both it does not hold for any kind (a change of parse status moves P and D, every construct line of a kind the
    file holds, a needs line, rank lines and a first-refusal line).
  - The brief's question: a file refused at both commits whose diagnostic list changed. A file the *census* refuses at
    both commits moves first-refusal lines when its first parse refusal's code changes, and no `#`, construct, needs or
    rank line. A file *B4* refuses at both commits with an admission code at both, and whose list changed, is parsed at
    both by the census under P1-a, so it moves a line only through its construct counts: the census reads none of the
    B4 list's other codes.
  - Second half: no retained output gives a file's construct counts at either commit, so "every file whose construct
    counts move is held by a census-file row" cannot be checked file by file; it is 62a's own words ("the list holds
    those files by row"), applied as the owner's reading, not re-proven. What the script checks of it: every census-file
    row's path is a file of its census, outside or inside the pool as the listing has it, and shown to parse at both
    commits under P1-a (the rows say "parsed" at both). Reading P2-a [S]: a B4 list's construct messages are not read as
    the census's counts (the admission walks a tree the static semantics may have cut short at the base, and the census
    does not), so no per-file count comparison is taken from them. *Not taken:* comparing the B4 construct messages
    base against after as a proxy for the census's counts, which would read admission differences (for example an
    assignment target no longer refused under 2205) as count moves.

## 3. Per kind, how a line of the 148 is judged
For each of the 148 lines (keys as W2-9's `parts-census-w2.py` forms them; the script re-derives them from the census
outputs and checks them against `census-moves.tsv`), its kind and its census:
- **`#` lines and construct, constructs-needed and rank lines:** admitted under 62a when every file of that census
  outside its pool and not a census-file row is shown to parse at both commits (P1 under P1-a to P1-d); then P2's first
  half holds by definition and its second half by 62a's words. A file of that census outside the pool, not a
  census-file row, and not shown to parse at both commits could move the line other than through construct counts:
  the line is **[O]**. For a construct line the script also names, as information, which such files hold that kind in
  a base B4 list's messages.
- **First-refusal lines:** moved only by files not parsed at one commit or both. Admitted under 62a when every file of
  that census outside its pool and not a census-file row is shown to parse at both commits (such a file cannot move it);
  otherwise **[O]**, the line counting files the pool does not name.
- A line of another kind (`# ... over N files`) is not among the 148 (no file set moves); if the script finds one it
  stops.

## 4. The script and its output
`census-62a-w2.py` (kept in the bundle as `w2/after/judgement/scripts/census-62a-w2.py.txt`), written after this file
was hashed and hashed itself before it runs (`scripts.sha256` of this stage). It reads only the bundle at the evidence
head: the base and after run-1 reports' B4 rows, both census outputs at both commits, the listing's file tables, the
list of record of 2026-12-04c, W2-9's `census-moves.tsv` (to check the 148), and the base tree's `parse-1` manifest. It
writes `w2/after/judgement/parts/census-62a.txt` (the account by census and kind, P1 and P2 for every line, the files
not shown to parse at both commits, and the two files) and `census-62a.tsv` (one row per line: census, key, kind, base
line, after line, P1, P2, the out-of-pool files that could move it, verdict). It decides no verdict: a line it marks
**[O]** stops part S's verdict under the brief's step 1.

## 5. The [O] stop, as the brief gives it
If P1 or P2 fails for any line, part S's verdict is not written. The lines, the files and the options go to the owner:
(a) part S NOT MET on those lines; (b) a dated file admitting them by row, weaker evidence; (c) hold. Nothing else in
this stage turns on it; no part S verdict is pushed.
