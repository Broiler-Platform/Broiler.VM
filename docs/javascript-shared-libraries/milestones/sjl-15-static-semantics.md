# Milestone SJL-15 — Shared static semantics

[← Roadmap](../roadmap.md) · [Ledger](../status.md) · [Area design](../areas/static-semantics.md)

- **Objective.** The frontend's semantic model is the single source of the facts listed below, and
  both lowerings consume it. Broiler.VM's binder pass, Broiler.JS's scope analysis and every early
  error outside the frontend are gone. Broiler.VM's slice path is rebuilt on the shared tree and
  model, as decision [SJL-D-13](../decisions.md#sjl-d-13) (a) took it.
  The facts are:
  - scopes and their kinds;
  - declarations and conflicts;
  - Annex B.3.3 aliases;
  - per-function flags;
  - reference resolution with dynamic markers;
  - labels and jump targets;
  - private-name environments;
  - module records;
  - named-evaluation names;
  - free names and captures;
  - every early error.
- **Owner roles.** The Broiler.JS maintainer (home, Broiler.JS) and the JavaScript profile owner
  (Broiler.VM). One person.
- **Repositories.** Broiler.JS (home and consumer), Broiler.VM.
- **Waits on.** SJL-13 and SJL-14. It applies decision [SJL-D-13](../decisions.md#sjl-d-13), taken
  on 2026-10-11: (a), the slice path rebuilt, keeping its census counts, slot order and refusals byte
  for byte.

**What each engine keeps.** Each engine keeps its own lowering decisions:

| Broiler.VM keeps | Broiler.JS keeps |
|---|---|
| Manifest admission and its refusals | Its per-iteration `for` lowering |
| Slot and environment-record allocation | Numeric speculation |
| Evaluation scope-map rows | Boxing and deferral |
| Format ceilings | Its expression-tree emission |
| Verification | Its run-time evaluation support |
| Byte determinism | |

---

## Work packages

### SJL-15.1 — Comparison rules

The rules are those of SJL-13 and SJL-14, applied to the semantic half. They are committed first.
They add:

- the slice corpus: its census counts, its slot order and its refusals, in Broiler.VM, which must be
  byte-identical before and after the rebuild. This is the comparison decision `SJL-D-13` once
  planned for choosing between (a) and (b), now the rebuild's acceptance check;
- Broiler.JS's closure-sensitive suites.

*(Noted 2026-11-16, at SJL-15.1, by [JSD-0088](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md), decisions D-verdict, D-windows and D-census.)* The text above names
no area verdict, and roadmap section 5 asks the first work package of every area milestone, SJL-15 included, to file
one. SJL-15.1 files it: JSD-0088, this family's half, Broiler.JS's half of its X2 and X6 completed by a dated note on it
before any code of SJL-15. "The rules are those of SJL-13 and SJL-14, applied to the semantic half. They are committed
first." is read as bundle [`sjl-15-001`](../../evidence/sjl-15-001/decision-rule-area.md)'s rule header reads it: bundles `sjl-13-001`'s and `sjl-13-002`'s parts applied at
this family's two windows, SJL-15.3's and SJL-15.4's, and Broiler.JS's bundle `sjl-14-001`'s class T applied to this
family's half by decision D64; Broiler.JS's rule for SJL-15 is filed in its own bundle `sjl-15-001`. "The slice corpus:
its census counts, its slot order and its refusals ... byte-identical before and after the rebuild" is that rule's part
S, which admits no difference; what it means for the outputs that parsing with the library moves, in three classes
(the corrections of hand-offs H23 and H25, the refusals the library makes in place of the slice path's own, and the
census lines its parse moves), is put to the owner (decision D-census), and clause 5 stands as written meanwhile. "Broiler.JS's closure-sensitive suites" are Broiler.JS's rule's;
this family's rule names its own as its part H. The text above is left as written.
*(Noted 2026-11-16, after SJL-15.1 merged, on the owner's answer to decision D-census.)* The note above read "is put to
the owner (decision D-census), and clause 5 stands as written meanwhile". The owner chose "Admit listed rows" the same
day, so clause 5 is revised below, before any evidence, and part S admits the three classes, each listed by row, by
bundle `sjl-15-001`'s rule revision
[`decision-rule-area-revised-2026-11-16b.md`](../../evidence/sjl-15-001/decision-rule-area-revised-2026-11-16b.md);
every other byte difference still fails part S.

### SJL-15.2 — The semantic model

The frontend gains the semantic model of [areas/static-semantics.md](../areas/static-semantics.md),
deterministic and free of ambient state. It is built against:

- the early-error catalogue of SJL-12, every row;
- test262's early-error tests;
- both engines' semantic test suites.

*(Added 2026-10-26, at SJL-13.1, by [JSD-0083](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0083-the-shared-syntax-library-and-the-wide-path.md), decision D10.)* The model
grows from the declarations walk SJL-13.2 begins in `Broiler.ECMAScript.Semantics`: SJL-13's syntax half already
reports every early error either engine's parser reports at parse time, and exposes each scope's kind and
declarations, each function's parameter names and each program's and function's strictness as side tables ordered by
source position. SJL-15.2 adds the rest of the model to that walk; it does not start a second one.

*(Noted 2026-11-16, at SJL-15.1, by [JSD-0088](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md), decisions D-pin and D61.)* "SJL-15.2 adds the rest of the model
to that walk; it does not start a second one." says where the model grows, and not when its code may merge. SJL-15.2's code is Broiler.JS's, in `Broiler.ECMAScript.Frontend`, which Broiler.JS's
engine references by project: until Broiler.JS's SJL-14 cut-over (its window W2), each merge of it is a dark window of
SJL-14, judged by part B of Broiler.JS's bundle `sjl-14-001` with the switch off, and a change that moves a switch-off
outcome lands only inside a cut-over window (SJL-13's plan's decision D52: "The same holds for SJL-15's model stages");
none merges while SJL-11.5's bases are held. The `semantics` vectors land in Broiler.JS's corpus before it (SJL-1.6;
decision D61), and it comes after both repositories' SJL-15.1 rules. This family reads the model only from a stream
version the owner publishes (JSD-0083's decision D30), admitted by a pin commit of its own before SJL-15.3's base. The
text above is left as written.
*(Noted 2026-11-23, after SJL-11.5's merge in Broiler.JS, observed; the note above is left as written.)* The note
above reads "none merges while SJL-11.5's bases are held". On Broiler.JS's default branch, at `69a8a13b`: SJL-11.5
merged as Broiler-Platform/Broiler.JS#1126, `b2b226cd3158f0b7d990a3f4fecbe75b259b4fa1`, whose first parent is its
base commit `5429c406`, and "The hold of decision D16 ended with that merge" (Broiler.JS's
`docs/roadmap/SharedLibraries.md`, SJL-11); its after records merged as Broiler-Platform/Broiler.JS#1127,
`fefb4f9c9331b7d16349ed2a1721285f2fb69fef`. That plan's note of 2026-11-19 on its SJL-15 list reads "That hold ended
with SJL-11.5's merge (Broiler-Platform/Broiler.JS#1126, `b2b226cd`)"; that under Broiler.JS's reading B4 of SJL-14 "W2
merges before any SJL-15.2 model merge, so none is such a dark window", and from W2's first base run until W2 merges
nothing merges to its default branch, by the owner's answer 9 of 2026-11-19, "Allow the W2 hold", the owner's own:
"The hold then starts at the first base run, and nothing merges to Broiler.JS main until W2 merges"; and that
"SJL-15.2's model still waits on the later corpus revision this note names", the one with the eval-code inputs of
probes V029, V030 and V046, which that branch names next and does not yet hold. W2 is not merged there. So no merge of
SJL-15.2's model is held for SJL-11.5 any longer: none comes before W2, none during W2's hold, and none before that
corpus revision. Nothing is revised.
*(Noted 2026-11-24, after W2's merge in Broiler.JS, observed; the notes above are left as written.)* The note above
reads "W2 is not merged there" and "none comes before W2, none during W2's hold, and none before that corpus revision".
W2, Broiler.JS's SJL-14 cut-over, merged as Broiler-Platform/Broiler.JS#1129,
`83a9bd82a5d258d3001468095ebf43f9efc3e9a7`, and "**The hold of the owner's answer 9 ended** with that merge"
(Broiler.JS's bundle `sjl-14-001`'s README, at `4f697339d2b360b422d4c0e32898cefca3423d95`, the merge of
Broiler-Platform/Broiler.JS#1130). So of the three, only that corpus revision is still to come before any merge of
SJL-15.2's model; Broiler.JS's default branch, at `4f697339`, does not hold it yet, its
`conformance/vectors/REVISIONS.md` listing revision 43 last. The first note's "until Broiler.JS's SJL-14 cut-over (its
window W2), each merge of it is a dark window of SJL-14" has no subject from W2's merge on. Nothing is revised.
*(Noted 2026-11-24, later, at Broiler.JS's corpus revision 44, observed; the notes above are left as written.)* The note
above reads "only that corpus revision is still to come before any merge of SJL-15.2's model; Broiler.JS's default
branch, at `4f697339`, does not hold it yet". It merged as Broiler-Platform/Broiler.JS#1131,
`8b1fa311da6af71baac6378e8b4f8597a99c1312`: corpus revision 44, the eval-code inputs of probes V029, V030 and V046 as
`DirectEval` vectors, both engines' runs on them classified and this family's differing on none (Broiler.JS's
`conformance/vectors/REVISIONS.md`, row 44). So nothing that note names is still to come, and Broiler.JS's records name
SJL-15.2's model next: "so SJL-15.2's model comes next, then SJL-15.5, then the evidence" (its
`docs/roadmap/SharedLibraries.md`, the note of 2026-11-24 on "The order of SJL-15's Broiler.JS work"). This family still
reads the model only from a stream version the owner publishes, admitted by its pin commit before SJL-15.3's base.
Nothing is revised.
*(Noted 2026-11-25, at Broiler.JS's SJL-15.2 stage 1 and its part B, observed; the notes above are left as written.)*
The note above reads "Broiler.JS's records name SJL-15.2's model next". Its stage 1, "the model's foundation", merged as
Broiler-Platform/Broiler.JS#1132, `be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, whose first parent is `8b1fa311`, the
merge of corpus revision 44; Broiler.JS's bundle `sjl-15-001`'s README names it the first model commit. Broiler.JS's
plan reads that "SJL-15.2's model lands in stages", each "judged by its part B against its own first parent", by its
decision D-js-stages, "**Stages 1, 2, 3, 4, 5a, 5b, 5c, 6, 7 and 8, one merge each, in that order**, part B taken for
each before the next merges", and that "No stage carries any part of SJL-15.5: no compiler reads the model and no bridge
sets the request member before it." Of this file's "it does not start a second one", Broiler.JS's
`Broiler.ECMAScript/CHANGELOG.md` reads "The declarations walk builds the model in the same visit when the request asks
for it, and only then", and its decision D-js-entry leaves out "`SemanticModel.Build(ParseResult)`: a second walk, where
the milestone says the model grows from the walk and "does not start a second one"". Of the first note's "a change that
moves a switch-off outcome lands only inside a cut-over window (SJL-13's plan's decision D52: "The same holds for
SJL-15's model stages")", its decision D-js-o4 is "**A reading of decision D52's "The same holds for SJL-15's model
stages" after W2**: part B of bundle `sjl-15-001`'s rule is the identity check that replaces the window of the
programme's working-order rule 1 (O-4) for each model merge, as D52's part B did before W2". Part B at stage 1's merge
is read in Broiler-Platform/Broiler.JS#1133, `2545e1818e246cad506c7b67a3d6c470c0a43375`, as Broiler.JS's reading of its
own bundle, "limited to them", the model commits taken so far, and "flagged for the owner". The request member that
builds the model, `ParseRequest.BuildSemanticModel`, is "**Off by default through SJL-15.2; each engine sets it at its
own cut-over.**" (decision D-js-default-off), and the changelog reads "No observable change: no engine sets the member,
and with it off nothing moves." This family still reads the model only from a stream version the owner publishes, which
Broiler.JS's decision D-js-packable has the owner asked about "only after stage 8 and stage 9's listing", admitted by
its pin commit before SJL-15.3's base. Broiler.VM's records observe each model commit after it merges, which is this
repository's convention and no condition of a model merge (bundle `sjl-15-001`'s README, its note of 2026-11-25).
Nothing is revised.
*(Noted 2026-11-25, later, at Broiler.JS's SJL-15.2 stage 2 and its part B, observed; the notes above are left as
written.)* The note above reads "Broiler.VM's records observe each model commit after it merges". Stage 2, "the
early-error channel and the function-context rows", merged as Broiler-Platform/Broiler.JS#1135,
`6c61879bce81b1a7badf987e16c7b0531030258d`, whose first parent is `2259fd4a`, the merge of
Broiler-Platform/Broiler.JS#1134, no model commit; Broiler.JS's bundle `sjl-15-001`'s README names it the second model
commit. Of this file's "every early error" among the model's facts, Broiler.JS's `Broiler.ECMAScript/CHANGELOG.md` reads
"With `ParseRequest.BuildSemanticModel` on, the parse also reports the model's `semantics` rows among its diagnostics,
in decision D11's order, and refuses on them, so that a refused source has no model", and its decision D-js-channel is
"**With `BuildSemanticModel` on, the model's `semantics` rows join `ParseResult.Diagnostics` in decision D11's order.**"
Of "it does not start a second one", each of those rows is reported, by that decision, "through the walk's one `Report`
and its one sequence". Part B at stage 2's merge is read in Broiler-Platform/Broiler.JS#1136,
`77fe27aa4bc6e0a8a0819b32a2b1b1158a9fe913`, as Broiler.JS's reading of its own bundle: "part B read MET on the retained
runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`), limited to them; the part's verdict waits for the last model commit before
the base", both workflows' push runs at `6c61879b` read "each as it concluded in its first attempt". The request member
is still off by default (decision D-js-default-off), and "with it off nothing moves" (the changelog). Broiler.JS's
records name stage 3 next: "Next: SJL-15.2 stage 3, jump targets and labels, the third model commit, judged by its part
B against its own first parent." The places where the library differs from this family's binder, which Broiler.JS's plan
names for SJL-15.3, are quoted in bundle `sjl-15-001`'s correspondence, its note of 2026-11-25, later, on row EE1. This
family still reads the model only from a stream version the owner publishes, which Broiler.JS's decision D-js-packable
has the owner asked about "only after stage 8 and stage 9's listing", admitted by its pin commit before SJL-15.3's base.
Broiler.VM's records observe each model commit after it merges, which is this repository's convention and no condition
of a model merge. Nothing is revised.
*(Noted 2026-11-25, later yet, at Broiler.JS's SJL-15.2 stage 3 and its part B, observed; the notes above are left as
written.)* The note above reads "Broiler.JS's records name stage 3 next". Stage 3, "jump targets and labels", merged as
Broiler-Platform/Broiler.JS#1137, `d87044c9db5fe2a26841782308bd53e2f9294656`, whose first parent is `77fe27aa`, the
merge of Broiler-Platform/Broiler.JS#1136, no model commit; Broiler.JS's bundle `sjl-15-001`'s README names it the third
model commit. Of this file's "labels and jump targets" among the model's facts, Broiler.JS's
`Broiler.ECMAScript/CHANGELOG.md` reads that `SemanticModel.TargetOf` answers "a jump's target, never null, one instance
per target statement; a `continue` naming any label of an iteration statement's label set targets that statement
(hand-off H20, by the specification), and a labelled `break` the labelled item, never the `LabelledStatement`", and that
"With `ParseRequest.BuildSemanticModel` on, the parse also reports the jump rows, each at its jump"; of "every early
error", its decision D-js-jump-rows is "**The jump rows in `SemanticRows`**". Part B at stage 3's merge is read in
Broiler-Platform/Broiler.JS#1138, `9ae6aee09012d6b7139856f253b43f7701cf7b8b`, as Broiler.JS's reading of its own bundle:
"part B read MET on the retained runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`), limited to them; the part's
verdict waits for the last model commit before the base", both workflows' push runs at `d87044c9` read "each as it
concluded in its first attempt". The request member is still off by default (decision D-js-default-off), and "with it
off nothing moves" (the changelog). Broiler.JS's records name stage 4 next: "Next: SJL-15.2 stage 4, private-name
environments, the fourth model commit, judged by its part B against its own first parent." Of SJL-15.3's "**labels**"
below, the places where the library differs from this family's binder, which Broiler.JS's plan names for SJL-15.3,
`continue` to the outer label of a loop's label set and the mapping of a labelled `break`'s target, are quoted in bundle
`sjl-15-001`'s correspondence, its note of 2026-11-25, later yet, on rows LB1 and EE1. This family still reads the model
only from a stream version the owner publishes, which Broiler.JS's decision D-js-packable has the owner asked about
"only after stage 8 and stage 9's listing", admitted by its pin commit before SJL-15.3's base. Broiler.VM's records
observe each model commit after it merges, which is this repository's convention and no condition of a model merge.
Nothing is revised.
*(Noted 2026-11-26, at Broiler.JS's SJL-15.2 stage 4 and its part B, observed; the notes above are left as written.)*
The note above reads "Broiler.JS's records name stage 4 next". Stage 4, "private-name environments", merged as
Broiler-Platform/Broiler.JS#1139, `56272150fe23725a0e70978fb18e3c25f2548548`, whose first parent is `9ae6aee0`, the
merge of Broiler-Platform/Broiler.JS#1138, no model commit; Broiler.JS's bundle `sjl-15-001`'s README names it the
fourth model commit. Of this file's "private-name environments" among the model's facts, Broiler.JS's
`Broiler.ECMAScript/CHANGELOG.md` reads that `SemanticModel.PrivateEnvironmentOf` answers "every class's private
environment, empty or not, whose outer one is the environment the class is evaluated in, so that a class's heritage is
resolved in the environment around the class", that `SemanticModel.Resolve`, for a `PrivateIdentifier`, answers "the
binding a class element's key declares or a reference names, in the innermost class that declares it, whatever the
placement", and that "With `ParseRequest.BuildSemanticModel` on, the parse also reports the private-name rows, each at
its member or `in` expression, once per undeclared reference"; of "every early error", its decision D-js-private-rows is
"**The private-name rows in `SemanticRows`**". Part B at stage 4's merge is read in Broiler-Platform/Broiler.JS#1140,
`746591d22142a25dd68c2a9d132930b1008cd9dd`, as Broiler.JS's reading of its own bundle: "part B read MET on the retained
runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`,
`56272150fe23725a0e70978fb18e3c25f2548548`), limited to them; the part's verdict waits for the last model commit before
the base", both workflows' push runs at `56272150` read "each as it concluded in its first attempt". The request member
is still off by default (decision D-js-default-off), and "with it off nothing moves" (the changelog). Broiler.JS's
records name stage 5a next: "Next: SJL-15.2 stage 5a, resolution and the function environment facts, the fifth model
commit, judged by its part B against its own first parent." Of SJL-15.3's "**private names**" below, the places where
the library differs from this family's binder and executor, which Broiler.JS's plan names for SJL-15.3, the refusal of
eval code's undeclared private name, which this family's executor makes at run time and the library at the eval code's
parse when the request carries the visible names (row PN1's class T, finding F6), and the order of codes under first
error, are quoted in bundle `sjl-15-001`'s correspondence, its note of 2026-11-26, on rows PN1 and EE1. This family
still reads the model only from a stream version the owner publishes, which Broiler.JS's decision D-js-packable has the
owner asked about "only after stage 8 and stage 9's listing", admitted by its pin commit before SJL-15.3's base.
Broiler.VM's records observe each model commit after it merges, which is this repository's convention and no condition
of a model merge. Nothing is revised.
*(Noted 2026-11-26, later, at Broiler.JS's SJL-15.2 stage 5a and its part B, observed; the notes above are left as
written.)* The note above reads "Broiler.JS's records name stage 5a next". Stage 5a, "resolution and the function
environment facts", merged as Broiler-Platform/Broiler.JS#1141, `4d8aa93ad5023017b66534feb248c4c16f59bf6e`, whose first
parent is `746591d2`, the merge of Broiler-Platform/Broiler.JS#1140, no model commit; Broiler.JS's bundle `sjl-15-001`'s
README names it the fifth model commit. Of this file's "per-function flags" and "reference resolution with dynamic
markers" among the model's facts, Broiler.JS's `Broiler.ECMAScript/CHANGELOG.md` reads that `SemanticModel.Resolve`
answers "every reference's and every binding identifier's resolution, never null: static, to the scope whose environment
holds the binding and the name's first declaration there; dynamic, where a `with` object or a sloppy direct `eval` may
bind the name at run time; global; or, for eval code, inherited", that `SemanticModel.EnvironmentOf` answers "the
environment facts of the nodes `FactsOf` accepts", among them "the `arguments` binding, none for an arrow or a field
initialiser; its observable need and its mapping; direct `eval` in the node's own parameters and body, an arrow's call
being the arrow's; and `with` in its own code", and that `FunctionFacts.HasSeparateVariableEnvironment` is "computed
from the parameter expressions, and for eval code from strictness, so the same with the member on or off"; it reads
"Until stage 5b a name only an Annex B.3.3 alias binds is answered as the scopes alone answer it" and "No row is added
and no vector is newly answered". Broiler.JS's plan reads "Broiler.VM's decision D-precision ("Window 1 reads the
model's precise facts", JSD-0088) is the reason the facts are precise; it is Broiler.VM's, not among the decisions that
bind this repository above, and is not taken here." Part B at stage 5a's merge is read in
Broiler-Platform/Broiler.JS#1142, `d3e64b4df2c35acf706fca91707c3f198b53e6cd`, as Broiler.JS's reading of its own bundle:
"part B read MET on the retained runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`,
`56272150fe23725a0e70978fb18e3c25f2548548`, `4d8aa93ad5023017b66534feb248c4c16f59bf6e`), limited to them; the part's
verdict waits for the last model commit before the base", both workflows' push runs at `4d8aa93a` read "each as it
concluded in its first attempt". The request member is still off by default (decision D-js-default-off), and "with it
off nothing moves" (the changelog). Broiler.JS's records name stage 5b next: "Next: SJL-15.2 stage 5b, Annex B
block-function aliases, the sixth model commit, judged by its part B against its own first parent." Of SJL-15.3's
"**resolution:**", "**`arguments` need**, which is precise instead of an over-approximation" and "**direct-eval
contamination**" below, the members Broiler.JS's plan names "for Broiler.VM's class P listing to cite" for rows FF3, FF4
and FF5, and the places where it names the library differing from this family's binder for those rows, and its reading
of rows RS1 to RS4, "both engines are the same", are quoted in bundle `sjl-15-001`'s correspondence, its note of
2026-11-26, later, on rows FF3, FF4, FF5, RS1 to RS4 and EE1. This family still reads the model only from a stream
version the owner publishes, which Broiler.JS's decision D-js-packable has the owner asked about "only after stage 8 and
stage 9's listing", admitted by its pin commit before SJL-15.3's base. Broiler.VM's records observe each model commit
after it merges, which is this repository's convention and no condition of a model merge. Nothing is revised.
*(Noted 2026-11-26, later yet, at Broiler.JS's SJL-15.2 stage 5b and its part B, observed; the notes above are left as
written.)* The note above reads "Broiler.JS's records name stage 5b next". Stage 5b, "Annex B's block-function aliases",
merged as Broiler-Platform/Broiler.JS#1143, `84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`, whose first parent is
`d3e64b4d`, the merge of Broiler-Platform/Broiler.JS#1142, no model commit; Broiler.JS's bundle `sjl-15-001`'s README
names it the sixth model commit. Of this file's "Annex B.3.3 aliases" among the model's facts, Broiler.JS's
`Broiler.ECMAScript/CHANGELOG.md` reads that `SemanticModel.AnnexBAlias` answers, "for a block function the pinned
edition gives a var-scoped binding (FunctionDeclarationInstantiation step 32.a, GlobalDeclarationInstantiation step 12,
EvalDeclarationInstantiation step 13), the declaration naming the binding its evaluation sets: an existing `var` or
top-level function of the name, the function's `arguments` binding, or a model-only alias", that `Resolve` answers "a
function's reference to a name only an alias binds with that alias, and sloppy eval code's with `Inherited` carrying it;
a Script's reference stays global", that "The interim that stage 5a's entry above states, "Until stage 5b a name only an
Annex B.3.3 alias binds is answered as the scopes alone answer it", is closed", and "What remains: the interim, eval
code's alias conditional on its caller's environments until stage 5c describes them; and the run-time conditions, which
no stage closes: a Script's alias depends on GlobalDeclarationInstantiation's checks, and eval code with a global
variable environment on GlobalDeclarationInstantiation-like checks." It reads "No row is added and no vector is newly
answered". Broiler.JS's plan reads "The pinned ES2026 numbers the feature Annex B.3.2, whose steps stand in the main
text, each marked normative-optional (FunctionDeclarationInstantiation step 32.a, GlobalDeclarationInstantiation step
12, EvalDeclarationInstantiation step 13, and BlockDeclarationInstantiation steps 3.a.ii.1 and 3.b.iii)", and that "row
AB1's "Annex B.3.3", like the rule's "Annex B.3.3 aliases" above and in bundle [...]'s rule, is an earlier edition's
number for the same feature, quoted as written"; this file's "Annex B.3.3 aliases" is left as written. It reads
"Broiler.VM's decision D-ab1 (JSD-0088) is Broiler.VM's, not among the decisions that bind this repository above, and is
cited, not taken, here." Part B at stage 5b's merge is read in Broiler-Platform/Broiler.JS#1144,
`4e27f13d3dc1bd3c38c5f29ea28ff4391ec8771b`, as Broiler.JS's reading of its own bundle: "part B read MET on the retained
runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`,
`56272150fe23725a0e70978fb18e3c25f2548548`, `4d8aa93ad5023017b66534feb248c4c16f59bf6e`,
`84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`), limited to them; the part's verdict waits for the last model commit before
the base", both workflows' push runs at `84d84cc3` read "each as it concluded in its first attempt". The request member
is still off by default (decision D-js-default-off), and "with it off nothing moves" (the changelog). Broiler.JS's
records name stage 5c next: "Next: SJL-15.2 stage 5c, the caller's names in the inherited context, the seventh model
commit, judged by its part B against its own first parent." Of SJL-15.3's "**Annex B aliases**" below, the places where
Broiler.JS's plan names the library differing from this family's binder for row AB1, on the inputs this family's
decision D-ab1 names, and its reading that "The model meets each case D-ab1 names", a reading that ends "(an
inference)", are quoted in bundle `sjl-15-001`'s correspondence, its note of 2026-11-26, later yet, on rows AB1 and EE1.
This family still reads the model only from a stream version the owner publishes, which Broiler.JS's decision
D-js-packable has the owner asked about "only after stage 8 and stage 9's listing", admitted by its pin commit before
SJL-15.3's base. Broiler.VM's records observe each model commit after it merges, which is this repository's convention
and no condition of a model merge. Nothing is revised.
*(Noted 2026-11-27, at Broiler.JS's SJL-15.2 stage 5c and its part B, observed; the notes above are left as written.)*
The note above reads "Broiler.JS's records name stage 5c next". Stage 5c, the caller's names in the inherited context,
merged as Broiler-Platform/Broiler.JS#1145, `30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`, whose first parent is
`4e27f13d`, the merge of Broiler-Platform/Broiler.JS#1144, no model commit; Broiler.JS's bundle `sjl-15-001`'s README
names it the seventh model commit. Of this file's "declarations and conflicts" and "every early error" among the model's
facts, Broiler.JS's `Broiler.ECMAScript/CHANGELOG.md` reads that `InheritedContext.CallerScopes` holds "the caller's
records, null by default and on `TopLevel`, copied, a null element refused; read only with the member on", that "The
rows EA0007 and EA0008 (EvalDeclarationInstantiation step 3.d.i.2.a.i.1 and step 3.d.i.2.a.ii.1) are reported with the
member on, for sloppy eval code whose request gives the caller's records, at each colliding var-declared name's first
declaration", that "EA0006 stays a row only a run reaches", and that "The interim stage 5b's entry above states, "What
remains: the interim, eval code's alias conditional on its caller's environments until stage 5c describes them", is
closed: with the records given the library decides, and without them the request does not describe the caller and the
eval body's answer is the member's contract." The run-time conditions the note above quotes from stage 5b's entry stay,
"as that entry words them", "with a caller's `with` object of the name"; stage 5b's entry is left as written there, and
the note above is left as written here. Broiler.JS's plan reads "`CallerScopes` is the member Broiler.VM's decision D16
leaves until SJL-15's model", D16 being JSD-0083's decision D16, and "D16, D44 and JSD-0080 are Broiler.VM's and left as
written"; its decision D-js-caller-scopes reads "The shape goes beyond JSD-0080's words "the caller's lexical names", as
D-js-resolution's inherited form goes beyond its resolution forms."; and "whether the member meets JSD-0080's input row
is part F's question at stage 8". Part B at stage 5c's merge is read in Broiler-Platform/Broiler.JS#1146,
`59ccb11cc1279fe2a6f015acbccd7f6dbff185f2`, as Broiler.JS's reading of its own bundle: "part B read MET on the retained
runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`,
`56272150fe23725a0e70978fb18e3c25f2548548`, `4d8aa93ad5023017b66534feb248c4c16f59bf6e`,
`84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`, `30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`), limited to them; the part's
verdict waits for the last model commit before the base", both workflows' push runs at `30af0dad` read "each as it
concluded in its first attempt". The request member is still off by default (decision D-js-default-off), and "with it
off nothing moves" (the changelog). Broiler.JS's records name stage 6 next: "Next: SJL-15.2 stage 6, the module records
(correspondence rows MR1 and MR2, hand-off H19), the eighth model commit, judged by its part B against its own first
parent." The places where Broiler.JS's plan names the library differing from this family's executor for the caller's
records, among them that "Broiler.VM checks when the eval runs, through its eval map", each marked an inference, are
quoted in bundle `sjl-15-001`'s correspondence, its note of 2026-11-27 on rows DE3 and EE1. This family still reads the
model only from a stream version the owner publishes, which Broiler.JS's decision D-js-packable has the owner asked
about "only after stage 8 and stage 9's listing", admitted by its pin commit before SJL-15.3's base. Broiler.VM's
records observe each model commit after it merges, which is this repository's convention and no condition of a model
merge. Nothing is revised.
*(Noted 2026-11-27, later, at Broiler.JS's SJL-15.2 stage 6 and its part B, observed; the notes above are left as
written.)* The note above reads "Broiler.JS's records name stage 6 next". Stage 6, module records, merged as
Broiler-Platform/Broiler.JS#1147, `2c48beb1e332dd7c9fa1577705ed5458b5686c1f`, whose first parent is `59ccb11c`, the
merge of Broiler-Platform/Broiler.JS#1146, no model commit; Broiler.JS's bundle `sjl-15-001`'s README names it the
eighth model commit. Of this file's "module records" and "every early error" among the model's facts, Broiler.JS's
`Broiler.ECMAScript/CHANGELOG.md` reads that `SemanticModel.Module` is "a Module's record, null for every other goal;
with the member on only", `ModuleRecord` "a Module's record, ParseModule's lists of the Source Text Module Record", and
its `HasTopLevelAwait` "[[HasTLA]], the tree's `ProgramNode.HasTopLevelAwait`, read and not recomputed", and that "The
rows EE0170 (ExportedNames contains a duplicate entry) and EE0171 (an ExportedBindings element is not declared),
ModuleBody's early errors, are reported with the member on by the full walk only, after its visit, the whole module
deciding them". Broiler.JS's plan reads "It is the fact correspondence row MR2 and hand-off H19 route to the model's
module record" and "H19's correction is Broiler.VM's, read at SJL-15.3, as JSD-0088's decision D-handoffs routes it;
nothing here declares it met, and neither correspondence row is edited."; its decision D-js-module-record reads "The
specification sorts the attributes by key; the record keeps source order, as JSD-0080 orders every collection, and says
how to sort them". Part B at stage 6's merge is read in Broiler-Platform/Broiler.JS#1148,
`26c6d6ecc0b071a47267daa1b504f7ff04a6a854`, as Broiler.JS's reading of its own bundle: "part B read MET on the retained
runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`,
`56272150fe23725a0e70978fb18e3c25f2548548`, `4d8aa93ad5023017b66534feb248c4c16f59bf6e`,
`84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`, `30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`,
`2c48beb1e332dd7c9fa1577705ed5458b5686c1f`), limited to them; the part's verdict waits for the last model commit before
the base", both workflows' push runs at `2c48beb1` read "each as it concluded in its first attempt". The request member
is still off by default (decision D-js-default-off), and "with it off nothing moves" (the changelog). Broiler.JS's
records name stage 7 next: "Next: SJL-15.2 stage 7, the ninth model commit", "**stage 7**, named evaluation, free names
and captures", "judged by its part B against its own first parent". The places where Broiler.JS's plan names the library
differing from this family's binder and compiler for the module record, among them that this family's `CheckModule`
"reports every repeat of an exported name and skips the undeclared check on each specifier it so reports", several
marked inferences, and its report of the correspondence's rows MR1 and MR2 among its "Stale cells, reported and not
edited", are quoted in bundle `sjl-15-001`'s correspondence, its note of 2026-11-27, later, on rows MR1, MR2 and EE1.
This family still reads the model only from a stream version the owner publishes, which Broiler.JS's decision
D-js-packable has the owner asked about "only after stage 8 and stage 9's listing", admitted by its pin commit before
SJL-15.3's base; the owner's answer of 2026-11-27, the owner's own, "All publish-decisions can be done and run. So if a
publish yes/no is the question, do the publish, wait for the nuget-package-availability and continue", answers that
question in its words "do the publish", as this repository's ledger notes on its Next list. Broiler.VM's records observe
each model commit after it merges, which is this repository's convention and no condition of a model merge. Nothing is
revised.
*(Noted 2026-11-27, later yet, at Broiler.JS's SJL-15.2 stage 7 and its part B, observed; the notes above are left as
written.)* The note above reads "Broiler.JS's records name stage 7 next". Stage 7, named evaluation, free names and
captures, merged as Broiler-Platform/Broiler.JS#1149, `950bea8f315aa5f10d4b251a7d39ed7658912512`, whose first parent is
`26c6d6ec`, the merge of Broiler-Platform/Broiler.JS#1148, no model commit; Broiler.JS's bundle `sjl-15-001`'s README
names it the ninth model commit. Of this file's "named-evaluation names" and "free names and captures" among the model's
facts, Broiler.JS's `Broiler.ECMAScript/CHANGELOG.md` reads that `SemanticModel.NamedEvaluationName` gives "the name an
anonymous function or class definition's named evaluation passes, where the source fixes it, and "default" for the
anonymous default declarations", `NamedEvaluationKey` "the computed key whose run-time value names an anonymous function
or class definition", `FreeNames` "the names a facts node's code and the code nested in it use that no scope of its own
binds, in the order of their first such reference", and `Captured` "the declarations a facts node's free names resolve
to, in their order, a global or inherited name captured by none", and that "No row is added and no vector is newly
answered". Broiler.JS's plan reads "The members that answer each correspondence row, for Broiler.VM's catch-up: NE1,
`NamedEvaluationName` and `NamedEvaluationKey`; FC1, `FreeNames`, `Captured` and `EnvironmentFacts`'
`DirectEvalOrWithWithin` and `FunctionNameReferenced`."; its decision D-js-named-evaluation-vectors reads "**The value
vectors of row NE1 (group `ne1`) stay not implemented**". Part B at stage 7's merge is read in
Broiler-Platform/Broiler.JS#1150, `b92ef028327b7420d4f489cb805ef5270623e760`, as Broiler.JS's reading of its own bundle:
"part B read MET on the retained runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`,
`56272150fe23725a0e70978fb18e3c25f2548548`, `4d8aa93ad5023017b66534feb248c4c16f59bf6e`,
`84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`, `30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`,
`2c48beb1e332dd7c9fa1577705ed5458b5686c1f`, `950bea8f315aa5f10d4b251a7d39ed7658912512`), limited to them; the part's
verdict waits for the last model commit before the base", both workflows' push runs at `950bea8f` read "each as it
concluded in its first attempt". The request member is still off by default (decision D-js-default-off), and "with it
off nothing moves" (the changelog). Broiler.JS's records name stage 8 next: "Next: SJL-15.2 stage 8, the tenth model
commit", "**stage 8**, the library's last model commit", "judged by its part B against its own first parent". Of this
file's SJL-15.3, whose list after "The lowering reads:" names resolution, the `arguments` need, direct-eval
contamination, Annex B aliases, private names and labels, Broiler.JS's plan reads "its milestone's SJL-15.3 list does
not name the names, which its row NE1's last cell says SJL-15.3 reads (an inference)"; that list and the
correspondence's row NE1, whose last cell reads "SJL-15.3 reads the model's name", are left as written, and the gap
between them is recorded for the owner as an observation. The places where Broiler.JS's plan names the library differing
from this family for rows NE1 and FC1, among them that "its rule admits no NE class at that window (an inference)", so
that two accepted inputs it names "would read as a regression in its part B", are quoted in bundle `sjl-15-001`'s
correspondence, its note of 2026-11-27, later yet, on rows NE1 and FC1, and recorded there for the owner as
observations: a class for those inputs at window 1 would need a dated revision of that bundle's rule before any run,
which is the owner's, and none is made here. This family still reads the model only from a stream version the owner
publishes, which Broiler.JS's decision D-js-packable has the owner asked about "only after stage 8 and stage 9's
listing", admitted by its pin commit before SJL-15.3's base; the note above of 2026-11-27, later, on the owner's answer
of 2026-11-27 to that question is left as written. Broiler.VM's records observe each model commit after it merges, which
is this repository's convention and no condition of a model merge. Nothing is revised.
*(Noted 2026-11-28, at Broiler.JS's SJL-15.2 stage 8 and its part B, observed; the notes above are left as written.)*
The note above reads "Broiler.JS's records name stage 8 next". Stage 8, "the library's last model commit", merged as
Broiler-Platform/Broiler.JS#1151, `159fd811f74d0f43e7ed7327081267a96f8f1196`, whose first parent is `b92ef028`, the
merge of Broiler-Platform/Broiler.JS#1150, no model commit; Broiler.JS's bundle `sjl-15-001`'s README names it the tenth
model commit and reads "Whether `159fd811` is the library commit is read only once the base commit exists (decision
D-js-library-readings)." Broiler.JS's plan reads that it "adds no public member and no row, and answers no new vector",
and its `Broiler.ECMAScript/CHANGELOG.md` that "The Frontend tests hold the internal rows table equal to the stage
table's `semantics` rows but EA0006, and the canonical dump to every member of the model" and "No observable change: no
published version carries the member, and with it off nothing moves". Of this file's list of the model's facts, after
"The facts are:", Broiler.JS's decision D-js-part-f-tools reads "**Its listing of the milestone's facts and its listing
of engine types decide part F, with the rule's part F control**", its checklist reading this file and JSD-0080 at this
repository's `c1b33a71`, which Broiler.JS's bundle `sjl-15-001`'s README names as "the Broiler.VM commit whose JSD-0080
and milestone file the checklist reads, `c1b33a71db0e91494e8e588a6ad48c2f11dd4c22` (Broiler-Platform/Broiler.VM#232)",
pinned by SHA-256; Broiler-Platform/Broiler.JS#1151's description reads that this repository's default branch "has since
moved to `510c7c94` (Broiler-Platform/Broiler.VM#233), which adds a note at the end of the milestone file only; JSD-0080
is unchanged, and the milestone's facts lines read word for word as at `c1b33a71`", and "Later stages read the inputs at
`c1b33a71`." This note, like the one above, changes no line of that list. Design section 10.12 of Broiler.JS's
`Broiler.ECMAScript/docs/frontend/design.md`, "Stage 8: the rows table, the dump mode and part F's map", maps each of
the list's facts onto the model's members and "decides nothing". Part B at stage 8's merge is read in
Broiler-Platform/Broiler.JS#1152, `2e4a3c9ece1d7dda129cad95a25f40524355e250`, as Broiler.JS's reading of its own bundle:
"part B read MET on the retained runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`,
`56272150fe23725a0e70978fb18e3c25f2548548`, `4d8aa93ad5023017b66534feb248c4c16f59bf6e`,
`84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`, `30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`,
`2c48beb1e332dd7c9fa1577705ed5458b5686c1f`, `950bea8f315aa5f10d4b251a7d39ed7658912512`,
`159fd811f74d0f43e7ed7327081267a96f8f1196`), limited to them; the part's verdict waits for the last model commit before
the base", both workflows' push runs at `159fd811` read "each as it concluded in its first attempt", and "Even now the
verdict waits for the base: the library commit is fixed only at SJL-15.5's merge." Broiler.JS's stage 8 records also
name, from its check 3b, a rehearsal that decides nothing, E6 eval requests the model refuses by row EA0005, which
"differ from bundle `sjl-13-001`'s classification, which gives them `accepted`, with reason `eval-vm`; nothing in bundle
`sjl-13-001` is revised here", that bundle being Broiler.JS's; the owner's answer of 2026-11-27 on that check, the
owner's own, chose "Acknowledge, merge (Recommended)". That difference is quoted in bundle `sjl-15-001`'s
correspondence, its note of 2026-11-28 on row EE1, and recorded there for the owner as an observation; nothing is
classified for it. Broiler.JS's records name next "parts F and G and bundle `sjl-13-001`'s part E at the tenth model
commit (decision D-js-library-runs), read at stage 8's commit, the library commit if no model commit lands before the
base commit; then stage 9's listing". This family still reads the model only from a stream version the owner publishes,
admitted by its pin commit before SJL-15.3's base; the note above of 2026-11-27, later, on the owner's answer of
2026-11-27 to that question is left as written. Broiler.VM's records observe each model commit after it merges, which is
this repository's convention and no condition of a model merge. Nothing is revised.
*(Noted 2026-11-29, at Broiler.JS's parts F and G at stage 8's commit, its stage 9's listing and its records of the
publication, observed; the notes above are left as written.)* The note above reads "Broiler.JS's records name next
"parts F and G and bundle `sjl-13-001`'s part E at the tenth model commit (decision D-js-library-runs), read at stage
8's commit, the library commit if no model commit lands before the base commit; then stage 9's listing"". Both have
merged. Parts F and G of Broiler.JS's bundle `sjl-15-001`'s rule and its bundle `sjl-13-001`'s part E, at stage 8's
commit `159fd811`, merged as Broiler-Platform/Broiler.JS#1153, `5ad84ae22a82743eb115e55aac40b6a05d15e263`, records only,
read as Broiler.JS's records word it: "part F read MET on the retained runs at
`159fd811f74d0f43e7ed7327081267a96f8f1196`, at stage 8's commit, the library commit if no model commit lands before the
base commit", part G the same, "its part C half and its part D half each read MET on the same runs", and "bundle
`sjl-13-001`'s part E taken at stage 8's commit as checks; no part of the rule decides by it", on the session's readings
taken under the owner's direction, which "are not the owner's answers, and the owner may rule otherwise"; whether that
rule's "No run is taken before the base it names exists" admits these early runs "is the owner's, and is not decided".
Of this file's list of the model's facts, after "The facts are:", Broiler.JS's bundle `sjl-15-001`'s README reads "The
checklist's listing of the milestone's facts passes, every item of every fact having its public member", its checklist
reading this file and JSD-0080 at this repository's `c1b33a71`, pinned by SHA-256. This note, like the ones above,
changes no line of that list. Stage 9's listing merged as Broiler-Platform/Broiler.JS#1154,
`cc69a455740e57e4bdedcdf96603437cb41514b5`, records only: it lists "every source change from tag
`ecmascript-v0.1.0-preview.11` (`e4b6b49e`), the version Broiler.VM pins for `Algorithms`, `Frontend`, `Intl` and
`Generation`", to `159fd811`, and reads "The classification JSD-0083's decision D30 asks for is Broiler.VM's, at its pin
commit." This family still reads the model only from a stream version the owner publishes, admitted by its pin commit
before SJL-15.3's base: that version, `0.1.0-preview.13`, is published, as bundle `sjl-15-001`'s README's note of
2026-11-28, later, records, and Broiler-Platform/Broiler.JS#1155, `b79b764b897ed4a86efafeba592e88befe274192`, records it
in Broiler.JS, whose plan names next "Broiler.VM's tools commit and pin commit". Broiler.JS's records read "whether
`159fd811` is the last model commit before the base is known only once the base commit exists, and the library commit is
fixed only at SJL-15.5's merge." Broiler.VM's records observe each model commit after it merges, which is this
repository's convention and no condition of a model merge. Nothing is revised.
*(Noted 2026-11-29, later yet, at this family's pin commit, on the branch `vm-pin-2026-11-29` before it merges; the
notes above are left as written.)* The notes above read "This family reads the model only from a stream version the
owner publishes (JSD-0083's decision D30), admitted by a pin commit of its own before SJL-15.3's base" and "that
version, `0.1.0-preview.13`, is published". This branch's merge is that pin commit
([JSD-0088](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md),
decision D-pin): it admits `0.1.0-preview.13`, from Broiler.JS `cc69a455`, and moves this family's vectors pin to corpus
revision 44, the `semantics` vectors (decision D61). JSD-0083's decision D30's check of the frontend's syntax half is
read on the owner's answer of 2026-11-29, the owner's own ruling, "Off-switch reading (Recommended)": "Your ruling,
recorded as yours. The pin commit itself files a listing of every Frontend change (per commit and file), to be named
later by SJL-15's cut-over record. D30's syntax-half check then counts as satisfied for changes that move no parse
answer with the model off, on Broiler.JS's part B and the pin commit's own before/after runs (any moved answer stops the
move). The build inputs outside the package folders are read as no source diff. No rule or decision text changes." The
listing is bundle [`sjl-15-001`](../../evidence/sjl-15-001/pin-13/README.md)'s `pin-13/listing.md`, and the pin commit's
own before and after runs are beside it, in which nothing moved between the tools commit `0ef50e22` and this branch's
`99213fc8` but the vectors report, which moves with the pin: the slice compiler's parse-corpus report over
sub-populations B1 to B5, B4's binding tables and messages among it, and both census outputs, byte for byte; every
`--checks` row; every test262 verdict of the wide manifest in both forms, some exhausted variants spending their
allowance on the wall clock in one run and on fuel in another, as a re-run of one build also shows; the front end's
mapping check, which passes at both; the Release build, with no warning at either; and the full test suite, in which at
`99213fc8` every test passed but rule N37's, the package baseline then still bundle JS-10-017's, and at `a64b579a`, with
bundle JS-10-018 committed, every test passed, each outcome the base's (bundle `sjl-15-001`'s `pin-13/README.md`). That
N37's failure at `99213fc8` is the baseline's lag, and that the exhausted variants' change of allowance is no moved
answer, are the pin commit's readings and not the owner's answer's, for the session or the owner to confirm before the
merge. The tools commit merged as `0ef50e22` (Broiler-Platform/Broiler.VM#237) before it. Window 1's base, SJL-15.3's,
is next, and is not taken here. If SJL-15.4 needs a later published version than SJL-15.3, a second pin commit of the
same kind precedes its base. Nothing is revised.

*(Noted 2026-11-30, at SJL-15.3's window 1, on the branch `vm-w1-2026-11-29`, not yet merged and before any run of bundle
`sjl-15-001`'s rule for window 1; the notes above are left as written.)* Window 1 is built on its branch, and its runs are
not taken. The lowering reads the shared model for every item this milestone lists under SJL-15.3: the early errors (the
library's, the binder's deleted), the declarations and the Annex B aliases, the function facts, the jump targets (H20), the
module record's top-level await (H19), the named-evaluation names (NE1), the visible private names of eval code (PN1), the
dynamic function's goals (H18), and whether a name is resolved statically or searched for; "Slot allocation stays in the
lowering". The binder pass of SJL-12 is deleted. The rule is revised three times before any run, by the dated files of
2026-11-30 in bundle `sjl-15-001`, on the owner's answers 22 to 31, the rule commit staying `8b4e7d62`. SJL-15.3's cut-over
record is JSD-0088's dated section of that day. Nothing is met or accepted here: the window's after commit is its merge,
and its parts are read on runs taken after it.

*(Noted 2026-12-03, at the move of this family's vectors pin to Broiler.JS's corpus revision 45, on the branch
`vm-pin45` before it merges; the notes above are left as written.)* The note above of 2026-11-29, later yet, reads
"moves this family's vectors pin to corpus revision 44, the `semantics` vectors (decision D61)". Window 1 merged as
`7661ae1e` (Broiler-Platform/Broiler.VM#240), and its evidence, bundle `sjl-15-001`'s window-1 records, as `82990052`
(Broiler-Platform/Broiler.VM#241), observed. Corpus revision 45 merged in Broiler.JS as Broiler-Platform/Broiler.JS#1156,
`783e57592d09ac4410a169de6300fb8b7c9e7400`: its row in `conformance/vectors/REVISIONS.md` retires this family's
`divergence.broiler-vm` fields of the semantics area, every one, of rows AB1 and LB1 (JSD-0083's hand-off H20), which
window 1 corrects and the bundle's part E lists in its class C1 (decision D61), and adds or removes no vector. The branch
`vm-pin45` moves the vectors pin from revision 44 to `783e5759`, in the form of the pin commit's move; it admits no
package, the stream staying at `0.1.0-preview.13`, and is no pin commit as the rule names it. Its checks are filed in the
bundle's [`pin-45/`](../../evidence/sjl-15-001/pin-45/README.md) and decide nothing. It lands before window 2's branch is
cut, so window 2's base and after commit hold the same revision; part E is judged at window 1 alone. Nothing is met or
accepted, and nothing is revised.

### SJL-15.3 — Broiler.VM's lowering consumes it

The binder pass of SJL-12 is replaced by the shared model, and is deleted. The lowering reads:

- **resolution:** static (hops, slot) where the model says static, and dynamic for `with` and for
  sloppy direct `eval`;
- **`arguments` need**, which is precise instead of an over-approximation;
- **direct-eval contamination**;
- **Annex B aliases**;
- **private names**;
- **labels**.

**Slot allocation stays in the lowering**, because it is a back-end decision.

### SJL-15.4 — The slice path is rebuilt

Under decision [SJL-D-13](../decisions.md#sjl-d-13) (a), taken on 2026-10-11:

- **`SliceStaticSemantics` is rebuilt over the shared model.** It keeps its census counts, its slot
  order and its deliberate refusal of unresolvable identifiers, byte for byte over the slice corpus.
  The refusal becomes a slice admission rule over the model's resolution.
- **`SliceParser` is deleted**, and the slice path parses with the shared syntax library.
- **The slice lowering stays**, with its slot allocation, because that is a back-end decision.
- **Rule N16 is not revised.** The slice manifest keeps its own path, so no manifest moves to the
  wide path.

The profile's JSD records the decision, with JSC entries for the plan sentences it changes.

*(Revised 2026-10-11, when SJL-D-13 was taken. The work package offered (a) and a second branch,
"(b) The slice manifest compiles through the wide path under slice admission, and rule N16 is
revised. The slice path's parser and semantics are deleted.", and ended "**Keeping a separate slice
parser is admissible only as a recorded refusal.**")*

*(Noted 2026-12-05, at SJL-15.4's window 2, on the branch `vm-w2-2026-12-04` before it merges; the package is left as
written.)* The package's code is on the window's branch: the wide path reads the shared operator enumerations
(`d48dd69d`); the slice static semantics reads the shared tree and model (`0ddb267a`), the slice lowering and its control
flow read the shared tree and one allocation (`789dc0f7`), and the census reads the library's parse (`f7734870`);
`SliceParser`, `SliceTokenizer` and the slice tree are deleted (`94904b5e`); the slice lowering and its slot allocation
stay, and rule N16 is not revised. The leftovers the records gave window 2 follow, each its own commit: `02928bcb` (leftovers L3 and L4, the `""` loads), `2a3422bf` (L5), `bd42b29f` (L6's comments) and `42ad4968` (reading (j), code 2304).
The profile's JSD records the decision:
[JSD-0089](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0089-the-slice-path-is-rebuilt-on-the-shared-tree-and-model.md),
with [JSC-332](../../../src/Broiler.VM.Profile.JavaScript/docs/roadmap.corrections.md#jsc-332). Nothing here is a run of
bundle `sjl-15-001`'s rule for window 2, and nothing is met or accepted.

### SJL-15.5 — Broiler.JS's compiler consumes it

The following go:

- the compiler's `FastFunctionScope`, `FreeNameScan`, the scope half of `FastScope`;
- `SyntaxValidation`, `FastCompiler.EarlyErrors`, and the early-error checks in `Visit*` methods and
  `DirectEvalSupport.Validate`.

Broiler.JS's Modernization invariant 3 ("The semantic front end is shared … between IL and
bytecode") is closed, extended to the Broiler.VM consumer.

*(Revised 2026-11-03, at SJL-14.1, before any evidence of SJL-15 existed, by SJL-13's plan's decision D41 as
[JSD-0083](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0083-the-shared-syntax-library-and-the-wide-path.md)
revised it, the owner's decision of 2026-11-03, recorded in Broiler.JS's `docs/roadmap/SharedLibraries.md`, section
"Broiler.JS on the shared syntax library (SJL-14)". Until then the work package named only what goes.)* **The
compiler also moves here from the bridged `AstNode` tree SJL-14 gives it to the shared tree**, reading the model.
At SJL-14 the compiler parses through the bridge, which builds its old tree from the shared tree, and only
`PortableCompiler` and `ModuleSourceAnalysis` read the shared tree directly (SJL-14.3 as revised the same day).
After SJL-15.5 nothing in the engine reads the bridge, and the bridge remains only as the implementation of the
obsolete `Ast` and `Parser` adapter packages, until their removal version. Clause 10 judges the move.

### SJL-15.6 — Evidence

Both engines' full suites under the rules:

- Broiler.VM's artifacts byte-identical or classified;
- the slice corpus: census counts, slot order and refusals, before and after;
- determinism in two runs and on two threads;
- fuzzing;
- three modes;
- each compiler's own measurement.

*(Noted 2026-11-16, at SJL-15.1, by [JSD-0088](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md), decision D-measure.)* "Each compiler's own measurement" is a rule part
of each bundle (template T5), not a gate clause, as SJL-13 read its own ("The compiler's own measurement under its rule"
is "a rule part of each bundle (template T5), not a gate clause", the note of 2026-10-26 under SJL-13.6). The exit gate
below has no measurement clause, and none is added. Bundle [`sjl-15-001`](../../evidence/sjl-15-001/decision-rule-area.md)'s part J is this family's. The text above is left
as written.

---

## Exit gate

**Home clauses**

1. The semantic model is implemented under the contract.
2. Every catalogue row is covered.
3. Rule SL9 and the Native AOT probe pass.

**Broiler.VM clauses**

4. The binder pass is gone, and the lowering reads the model.
   *(Noted 2026-12-03, at bundle `sjl-15-001`'s window-1 evidence, on the branch `sjl-15-001-w1-evidence` before it
   merges; the clause is left as written.)* Window 1, SJL-15.3, merged as `7661ae1e` (Broiler-Platform/Broiler.VM#240):
   it deletes the files JSD-0088's window-1 deletion list names, `JsBinder`'s among them, and its lowering reads the
   model's facts. The bundle reads the parts that bear on the clause on
   window 1's retained runs: part D (rule I5 registers `JsBinder` by type, and its other rules pass) and parts A, B, C, F,
   H, I and J are read met on the retained runs of window 1, limited to them, and parts E and G are met. The clause is
   not met here: the parts' verdicts wait for window 2's runs, the gate waits on the milestones the ledger names, and
   nothing is accepted.
   *(Noted 2026-12-07, at bundle `sjl-15-001`'s window-2 evidence, on the branch `sjl-15-001-w2-evidence` before it
   merges; the clause and the note above are left as written.)* Window 2, SJL-15.4, merged as `4e86bdb4`
   (Broiler-Platform/Broiler.VM#243), and its runs are taken. The bundle reads the parts that bear on the clause over
   both windows: parts A, B, C, D, F, H and I are read met on the retained runs of both windows, and parts E and G are
   met as judged at window 1; part J is not read, its window-2 reading put to the owner. The clause is not met here: its
   reading is SJL-15's exit reading's (SJL-15.6), the gate waits on the milestones the ledger names, and nothing is
   accepted.
   *(Noted 2026-12-08, at the same evidence, on the owner's answers of 2026-12-08; the clause and the notes above are
   left as written.)* Part J is read not met on the retained runs of both windows, on the owner's answer 62b, which
   takes the reading the rule adopts from bundle `sjl-13-001`'s part J; no speed claim is made. The clause is not met
   here: its reading is SJL-15's exit reading's (SJL-15.6), and nothing is accepted.
5. The slice path is rebuilt on the shared model: `SliceParser` is gone, and the slice corpus's
   census counts, slot order and refusals are byte-identical before and after, but for the corrections the
   correspondence lists by row before any run (hand-offs H23 and H25), the refusals the library makes in place of the
   slice path's own, and the census lines the library's parse moves, each input listed with its row and class.
   *(Revised 2026-11-16, after SJL-15.1 merged, before any evidence of SJL-15 existed, under the
   [ledger](../status.md)'s update rule 5, by the owner's answer to
   [JSD-0088](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md)'s
   decision D-census: the clause read "The slice path is rebuilt on the shared model: `SliceParser` is gone, and the
   slice corpus's census counts, slot order and refusals are byte-identical before and after." The question put to the
   owner was "SJL-15 clause 5 requires the slice corpus's outputs to be byte-identical before and after the slice path
   moves onto the shared library. Moving it necessarily changes three kinds of output: the corrections of hand-offs H23
   and H25, the refusals the library now makes in place of the slice path's own, and census lines its parse moves. How
   should clause 5 read?", with the options "Admit listed rows" (recommended) and "Keep as written". The owner chose
   "Admit listed rows": "A dated revision now, before any evidence, admits those three classes, each listed by row.
   Every other byte difference still fails part S." Parsing the slice path with the library (decision D60) moves those
   three classes of the slice corpus's outputs, so the clause as written could not be met by any rebuild that parses
   with the library; admitting them changes what the clause means, which is a gate revision, not a reading. The words
   are JSD-0088's alternative (ii). Bundle `sjl-15-001` files the class of each by a new dated rule file,
   [`decision-rule-area-revised-2026-11-16b.md`](../../evidence/sjl-15-001/decision-rule-area-revised-2026-11-16b.md),
   before any run of its part S: class H by its rows now, and classes R and C, whose inputs and lines only a run can
   show, from the window-2 base run's reports, the listing committed or retained with the time it was written before
   any after run of window 2 is taken. This is the owner's own decision, not one taken under the owner's direction of
   2026-10-18. No evidence of SJL-15 existed to re-evaluate.)*
   *(Noted 2026-12-05, at SJL-15.4's window 2, on the branch `vm-w2-2026-12-04` before it merges; the clause is left as
   written.)* `SliceParser` is gone at the window's deletion commit `94904b5e`, with `SliceTokenizer` and the slice
   tree. What the slice corpus answers differently is admitted by row in bundle `sjl-15-001`'s dated rule files of
   2026-12-04, 2026-12-04b and 2026-12-04c, on the owner's answers 43a to 43d, 45a to 45d and 47a to 47d, each written
   before any run of window 2, or falls in the classes H, R and C; part S reads it at window 2's runs. The clause is not
   met here.
   *(Noted 2026-12-07, at bundle `sjl-15-001`'s window-2 evidence, on the branch `sjl-15-001-w2-evidence` before it
   merges; the clause and the notes above are left as written.)* Window 2's runs are taken, and the listing of classes
   R and C and of class H's further inputs was committed and pushed in the bundle before any after run. Part S is not
   read there yet: every difference of the slice corpus's sub-population B4 is in class H or R or in a row of the dated
   files' list of record, and no input accepted at both commits differs in its artifact or binding table, but whether
   the census lines that move outside that list's rows are class C under the owner's answer 55c is put to the owner.
   The clause is not met here: its reading is SJL-15's exit reading's (SJL-15.6), and nothing is accepted.
   *(Noted 2026-12-08, at the same evidence, on the owner's answers of 2026-12-08; the clause and the notes above are
   left as written.)* The owner's answer 62a, a reading taken after the data were seen and recorded as weaker evidence,
   reads those census lines as moved only by the pool's files and the list's census files. Applied with its method
   hashed first, its premise is not shown for census files read under another goal than the slice path's, and the
   after parse of some lowering-refused programs of the other census is not shown by its hashed terms, so part S is
   still not read and its census lines are put to the owner again; the dated rule files of 2026-12-04, -04b and -04c are
   named weaker evidence for part S (answer 62d). The clause is not met here: its reading is SJL-15's exit reading's
   (SJL-15.6), and nothing is accepted.
   *(Noted 2026-12-08, later, at the same evidence, on the owner's answers 63a to 63c of 2026-12-08; the clause and the
   notes above are left as written.)* Part S is read not met on the retained runs of both windows, on the owner's answer
   63a: the census lines of the suite's tests that move outside the list of record's rows are not admitted, since
   module-goal test files the census reads under the script goal move from parsed to refused at the after commit; the
   mechanism, the one the rule's class C names, is recorded as an explanation and not as an admission. The census lines
   of the generated inputs that move outside those rows are admitted under the owner's answer 62a as answer 63b reads
   its premise, a reading taken after the data were seen and so weaker evidence. The clause is not met here: its
   reading is SJL-15's exit reading's (SJL-15.6), and nothing is accepted.
6. Artifacts are byte-identical, or every difference is classified.
7. test262 in both forms meets the rule.
8. Rules N5 to N9, N12, N16 and N19 hold.
9. Every root is published and run in three modes.

*(Revised 2026-10-11, when SJL-D-13 was taken as (a). Clause 5 read "The slice path follows decision
`SJL-D-13`." Clause 8 read "Rules N5 to N9, N12, N16 (where revised) and N19 hold.")*

*(Noted 2026-11-16, at SJL-15.1, by [JSD-0088](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md), decision D-census, which is put to the owner and not taken.)* Clause 5
is not revised here. Its "the slice corpus's census counts, slot order and refusals are byte-identical before and after"
admits no difference, and parsing the slice path with the shared library (decision D60) moves three classes of the slice
corpus's outputs: JSD-0083's hand-offs H23 and H25, corrections of the slice path the library makes; the refusals the
library makes in place of the slice path's own, under its codes and as its first refusal; and the census lines the
library's parse moves. An input of the slice corpus in any of them cannot be both moved and byte-identical. The owner
chose SJL-D-13 (a) on 2026-10-11, so what the clause means for those inputs is the owner's: (i) as written, or (ii)
revised before any evidence under update rule 5 to admit the classes listed by row, each input listed with its class. Until the owner chooses,
clause 5 stands as written, and bundle [`sjl-15-001`](../../evidence/sjl-15-001/decision-rule-area.md)'s part S judges it so.

*(Noted 2026-11-16, after SJL-15.1 merged, on the owner's answer to decision D-census: revised. The note above said
"Until the owner chooses, clause 5 stands as written"; on 2026-11-16 the owner chose "Admit listed rows", described as
"A dated revision now, before any evidence, admits those three classes, each listed by row. Every other byte difference
still fails part S." That is alternative (ii). Clause 5 is revised above, its old text quoted beside it, and bundle
`sjl-15-001`'s part S admits classes H, R and C, each listed by row, by its rule's revision of the same day; every other
byte difference fails part S. This is the owner's own dated choice, not one taken under the owner's direction of
2026-10-18. No evidence of SJL-15 existed to re-evaluate.)*

**Broiler.JS clauses**

10. Its scope analysis and its scattered early errors are gone, and the compiler reads no bridged
    tree.
11. test262 per path meets the rule. Every correction is listed.

*(Revised 2026-11-03, at SJL-14.1, before any evidence of SJL-15 existed, under the
[ledger](../status.md)'s update rule 5, by SJL-13's plan's decision D41 as JSD-0083 revised it. Clause 10 read "Its
scope analysis and its scattered early errors are gone." At SJL-14 the compiler parses through a bridge to its own
tree, and SJL-15.5 moves it to the shared tree; without the added words, no exit clause would judge that move.
Broiler.JS's rule for SJL-15, filed at SJL-15.1, judges it by its deletion search. No evidence of SJL-15 existed to
re-evaluate.)*

**Records**

- The profile's JSD for decision `SJL-D-13`, with its JSC entries.
- Broiler.JS's record closing invariant 3.

*(Noted 2026-11-16, at SJL-15.1.)* "The profile's JSD for decision `SJL-D-13`, with its JSC entries." and the line after
it name no area verdict. The verdict is [JSD-0088](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md), filed at SJL-15.1
(its decision D-verdict); the JSD for decision `SJL-D-13` is still SJL-15.4's. The list is left as written.

---

## Evidence bundles

`docs/evidence/sjl-15-001/` in each repository.

---

## Does not do

- **It does not share a lowering, an intermediate form or an emitter.** Broiler.VM's lowering to
  its bytecode (or to the universal bytecode, under UBC-3) and Broiler.JS's lowering to expression
  trees stay their own.
