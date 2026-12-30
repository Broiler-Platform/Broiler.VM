using Broiler.VM.Abstractions;

namespace Broiler.VM.Architecture.Tests;

/// <summary>
/// The JavaScript profile's published diagnostic registry, held to the four things it claims to
/// be bound to.
/// </summary>
/// <remarks>
/// <para>
/// Every test here asserts both directions: the checkout is clean, and the rule rejects an input
/// that violates it. A rule that has never rejected anything is a shape, and the registry is
/// exactly the kind of artefact whose rules can look strong while quantifying over nothing.
/// </para>
/// <para>
/// The rejecting direction is a witness input on disk wherever a reader would want to open one,
/// and the real artefact with one thing altered wherever the point is that the REAL registry would
/// fail. The two are not interchangeable: a small witness shows the rule's shape, and a doctored
/// copy of the real file shows the rule reaches the file that ships.
/// </para>
/// </remarks>
public sealed class DiagnosticRegistryRuleTests
{
    private static readonly IReadOnlyList<DiagnosticRegistryRow> Registry = DiagnosticRegistry.Rows;

    private static readonly IReadOnlyList<(string Name, int Value)> Vocabulary =
        DiagnosticRegistry.Vocabulary(
            AssuranceSources.File(DiagnosticRegistry.VocabularyPath).Tree);

    /// <summary>
    /// The embedder-seam vocabulary, declared in the lowering assembly since JS-3b.
    /// </summary>
    /// <remarks>
    /// A second fixture rather than a merged one, because the rule's membership check is per half
    /// and a merged list would let a row in the wrong half pass by finding its name in the other
    /// vocabulary.
    /// </remarks>
    private static readonly IReadOnlyList<(string Name, int Value)> SeamVocabulary =
        DiagnosticRegistry.Vocabulary(
            AssuranceSources.File(DiagnosticRegistry.SeamVocabularyPath).Tree,
            DiagnosticRegistry.SeamCodeType);

    private static readonly IReadOnlyList<DiagnosticRegistry.EmissionSite> Sites =
        DiagnosticRegistry.EmissionSites(AssuranceSources.Files
            .Where(static file => file.Assembly == "Broiler.VM.Profile.JavaScript"));

    [Fact]
    public void N5_The_Registry_And_The_Code_Vocabulary_Are_The_Same_Set()
    {
        Assert.Empty(ArchitectureRules.N5(Registry, Vocabulary, SeamVocabulary, DiagnosticRegistry.Revision));

        // Non-vacuous: sixty-three core-result codes and twenty-nine embedder-seam ones,
        // ninety-two rows, so a clean result is a comparison over two real sets rather than over
        // an empty one. The seam half was declared and empty at revision 1 and is the half at
        // revision 2; revision 3 is the five structural refusals format version 2 adds, revision 4
        // the three ways an artifact's declaration of an optional surface can be wrong, revision 5
        // the two ways an artifact can ask for a GENERATOR suspension in a unit the executor gave
        // no frame, and revision 6 the same two for an ASYNC one. That pair is two codes rather
        // than a second use of the first pair because the two suspensions are resumed by different
        // drivers - a `next` the guest calls, and a job the host drains - so a unit carrying the
        // wrong flag would be handed to a driver with no way to reach it again, and an author told
        // the wrong flag is missing looks in the wrong place.
        //
        // Revision 7 is ONE code and it is about a bit set rather than a missing flag: the class
        // body's `DefineClassElement` defines six operand bits with rules between them, and a
        // combination the instruction has no reading for is not an unknown feature - every bit in
        // it is defined by this format version - so an author told "unknown opcode" would go
        // looking for a version of the format that has one. THE SEAM HALF DID NOT GROW WITH IT,
        // which is the finding worth keeping: the class body's own early errors reach existing seam
        // codes rather than new ones, because a code minted for the wide front end alone would have
        // had no reachability value the registry admits - the retained SOURCE corpus is the slice
        // surface's, and rule N7 requires every seam row to be reached by an entry of it.
        //
        // Revision 8 is the module goal, and it is the first revision to grow BOTH halves. Eight
        // core codes, because linking a graph is a verification pass with refusals no script
        // artifact has a vocabulary for - a request naming no module, an import of a name nothing
        // exports, two star re-exports supplying one name, a resolution that walks a cycle - and
        // three seam codes, because a module's early errors are the front end's. The observation
        // recorded at revision 7, that a seam code minted for the wide front end alone would have
        // had no reachability the registry admits, is what changed here rather than what held: the
        // retained SOURCE corpus now carries module-goal entries too, so those three rows are
        // reached by a named source the same way every other seam row is.
        //
        // Revision 9 is ONE code again, and it is about a SEQUENCE rather than a single
        // instruction: a `for await` head is five instructions with an `Await` standing between
        // them, and only the `Await` carried the async flag's own check. The other four would have
        // run perfectly well in an ordinary function - each is a call on an iterator - and the
        // answer would have been a promise nobody ever resolved rather than an error anybody could
        // diagnose. THE SEAM HALF DID NOT GROW WITH IT: `for await` outside a body that may await
        // is a language error rather than a manifest refusal, so it reaches the existing
        // unexpected-token code, and the async generator itself is admitted rather than refused.
        //
        // Revision 10 is the dynamic import, and it grows both halves by one and two. The core code
        // is for the instruction, and it is the first optional surface an artifact can reach
        // WITHOUT reading a name or carrying a section: `eval` is a global and a module graph is a
        // section, so both of those declarations follow from something already in the bytes, and an
        // `ImportCall` is neither - an artifact could have written one while declaring nothing and
        // bought a host round trip with an opcode. The two seam codes are the two questions a
        // module goal is asked outside its own declarations: `import.meta` in a script, which is a
        // sibling of the module-declaration code rather than a second use of it because
        // `import.meta` declares nothing; and an import attribute nothing can honour, which is
        // where the front end says that the CLAUSE parses and the ATTRIBUTE is what is declined -
        // a distinction that did not exist while the whole clause was refused as a construct
        // outside the manifest.
        //
        // Revision 11 is the two sections that carry emitted machine code, and it grows the core
        // half by two while THE SEAM HALF DOES NOT GROW AT ALL. That asymmetry is the finding. The
        // numeric feature manifest the emitted form is defined against refuses every construct
        // outside it BY NAME, at compile time, through the code the manifest boundary already has -
        // a construct outside the declared manifest is exactly what a String literal in a numeric
        // program is - so a program the manifest excludes needs no new number to be refused with.
        // What did need numbers is the artifact: a payload carrying machine code without declaring
        // the surface that lets a composition decline executable memory, and a payload whose two
        // emitted sections disagree with themselves, with their own frame or with the function
        // table. ONE CODE COVERS EVERY STRUCTURAL DISAGREEMENT OF THE SECOND KIND rather than one
        // per clause, and that is deliberate: the verifier decodes no instruction, so splitting the
        // framing refusals into a code each would suggest it makes finer distinctions about the
        // payload than it does.
        //
        // Revision 12 is ONE CODE, and it is the first answer this verifier gives about the
        // PAYLOAD rather than about its framing. The template-closure scan decodes an emitted
        // payload against the same fixed template table a backend emits from, and refuses a byte
        // that belongs to no instantiation with in-range operands, which is why it is a second
        // native code rather than a clause of the first.
        //
        // IT WAS THE FIRST ROW OF EITHER HALF WHOSE REACHABILITY WAS NEITHER A RETAINED ENTRY NOR
        // A DEFENCE, AND IT IS NOT ONE ANY MORE, which is recorded here because this comment said
        // the other thing for a revision. It arrived saying `check` - a fourth reachability kind
        // minted for it by the stage that added the code and could not add a corpus entry - and
        // the stage that owns the corpus then wrote five retained entries reaching it, so the row
        // says `corpus` and names `wide-a-native-payload-of-four-zero-bytes`, the entry recording
        // the bytes of JSC-208. The kind was withdrawn with the promotion on 2026-09-08. THE
        // REVISION DID NOT MOVE FOR EITHER: `since` and the registry's own revision date the
        // MEANING of a code, and 1625 means exactly what it meant when it was minted.
        //
        // Revision 13 is the eval scope map (JSeal V14, the proposed and unsigned JSD-0026), and it
        // grows the core half by two while THE SEAM HALF DOES NOT GROW, for revision 11's reason: a
        // direct eval's source is refused through the codes a script's source already has, and what
        // needed numbers is the artifact - a map carried without the dynamic surface that lets a
        // composition decline evaluation, and a map that disagrees with itself, the code or the
        // function table. ONE CODE COVERS EVERY CLAUSE OF THE SECOND KIND, and the retained
        // `eval-scopes-*` entries are what tell the clauses apart. It is published at no milestone.
        //
        // Revision 14 is ONE CODE, the BigInt constant (JSeal B02, the proposed JSD-0033), and THE
        // SEAM HALF DOES NOT GROW: a malformed BigInt literal is the malformed-literal code's and an
        // over-wide one is refused as a construct outside the manifest. The tag without the gate
        // keeps the unknown-tag code every older build answered, and a declared width past the
        // format's ceiling is the declared-maximum code, so only the non-canonical spelling needed a
        // number. It is published at no milestone.
        //
        // Revision 15 is ONE CODE, the script-declarations section (JSeal V15-host, JSD-0024 section
        // 15), and THE SEAM HALF DOES NOT GROW: a host script's source is refused through the codes
        // every script's source already has. One code covers every clause of a row that disagrees
        // with itself or the function table, and the retained `script-declarations-*` entries tell
        // the clauses apart. It is published at no milestone.
        //
        // Revision 16 is ONE CODE, the script-referrers section (JSeal I12-upstream, JSD-0024 section
        // 20), and THE SEAM HALF DOES NOT GROW: the section carries a referrer a host already gave the
        // compilation, and no source is refused for it. One code covers every clause of a row that
        // disagrees with itself or the function table, and the retained `script-referrers-*` entries
        // tell the clauses apart. It is published at no milestone.
        //
        // Revision 17 is ONE SEAM CODE and no core code (phase F1, JSC-255): `InvalidJsonModule`, a
        // module loaded with `type: "json"` whose text is not JSON. The load is the front end's for
        // a static import, so the refusal is a refusal of source and the core vocabulary does not
        // grow. It is published at no milestone.
        //
        // Revision 18 is ONE CORE CODE, the source-text section (phase F3, the proposed JSD-0037,
        // JSC-259), and THE SEAM HALF DOES NOT GROW: the section carries text the compilation was
        // already given, and no source is refused for it. One code covers every clause of a row that
        // disagrees with itself, the pool or the function table, and the retained `source-text-*`
        // entries tell the clauses apart. It is published at no milestone.
        //
        // Revision 19 is SIXTEEN SEAM CODES and no core code (SJL-13.3's step 1, JSD-0083 decision
        // D12): one for each meaning a seam code was reached under without publishing it, which the
        // front end's mapping recorded as a split row. Thirteen are reached by a retained source and
        // three are defensive, and no code is given a changed meaning. It is published at no
        // milestone.
        //
        // Revision 20 is ONE CORE CODE, the class-code section (JSD-0091, JSC-336), and THE SEAM HALF
        // DOES NOT GROW: no source is refused for it. One code covers every clause of a row that
        // disagrees with itself, the function table or the code, and the retained `class-code-*`
        // entries tell the clauses apart. It is published at no milestone.
        //
        // Revision 21 is ONE CORE CODE, the universal container's (JSC-339), and THE SEAM HALF DOES NOT
        // GROW: a universal artifact whose code is not the translation of the JavaScript artifact it
        // carries. It is published at no milestone.
        Assert.Equal(74, Vocabulary.Count);
        Assert.Equal(46, SeamVocabulary.Count);
        Assert.Equal(Vocabulary.Count + SeamVocabulary.Count, Registry.Count);
        Assert.Equal(21, DiagnosticRegistry.Revision);

        // The two vocabularies live in two assemblies that cannot see each other, so the one thing
        // no compiler could catch is a number used in both. Nothing else in the build reads both
        // of these lists, which is why this assertion is here and not left to the rule's own sweep.
        Assert.Empty(Vocabulary.Select(static member => member.Value)
            .Intersect(SeamVocabulary.Select(static member => member.Value)));

        var witness = Witness("N5-registry-omits-a-declared-code.txt.witness");

        var violations = ArchitectureRules
            .N5(DiagnosticRegistry.Read(witness), Vocabulary, SeamVocabulary,
                DiagnosticRegistry.ReadRevision(witness))
            .ToArray();

        Assert.Contains(violations, violation => violation.Contains(
            "declares UnsupportedFormatVersion = 1002 and the registry has no core-result row for it",
            StringComparison.Ordinal));
        Assert.Contains(violations, violation => violation.Contains(
            "names UnsupportedFormatVersionExtended, which is not a member of that number",
            StringComparison.Ordinal));
        Assert.Contains(violations, violation => violation.Contains(
            "dates from revision 3, and the registry is at revision 2", StringComparison.Ordinal));

        // And the real registry with its revision line removed reports the omission rather than
        // treating an unversioned registry as a versioned one that happens to say nothing.
        Assert.Contains(
            ArchitectureRules.N5(Registry, Vocabulary, SeamVocabulary, revision: -1),
            violation => violation.Contains("states no revision of its own", StringComparison.Ordinal));
    }

    [Fact]
    public void N6_Every_Code_Maps_Onto_Exactly_One_Core_Reason()
    {
        Assert.Empty(ArchitectureRules.N6(Registry, Sites, Vocabulary));

        // Non-vacuous: the sites are read out of the profile's own sources, and there are more of
        // them than there are codes, so the one-reason clause has something to compare.
        Assert.True(Sites.Count > Vocabulary.Count);
        Assert.DoesNotContain(Sites, static site => site.Reason == "(none)");

        var witness = Witness("N6-registry-names-the-wrong-reason.txt.witness");

        var violations = ArchitectureRules
            .N6(DiagnosticRegistry.Read(witness), Sites, [])
            .ToArray();

        Assert.Contains(violations, violation => violation.Contains(
            "names the reason MalformedBytes, which the core does not have", StringComparison.Ordinal));
        Assert.Contains(violations, violation => violation.Contains(
            "emits UnknownOpcode with UnknownFeature, and the registry says SemanticValidationFailed",
            StringComparison.Ordinal));

        // A code emitted with two reasons is the defect that would make a corpus triple stop
        // identifying what happened, and no witness file can carry it: it is a property of the
        // SITES, so it is injected into the site list rather than into a registry.
        var doubled = Sites
            .Append(new DiagnosticRegistry.EmissionSite(
                DiagnosticRegistry.VocabularyPath, 1, "WrongMagic", "InconsistentStructure"))
            .ToArray();

        Assert.Contains(
            ArchitectureRules.N6(Registry, doubled, Vocabulary),
            violation => violation.Contains(
                "WrongMagic is emitted with 2 reasons", StringComparison.Ordinal));

        // And a declared code nothing emits is reported, because a vocabulary may grow a member
        // before anything can produce it.
        Assert.Contains(
            ArchitectureRules.N6(Registry, Sites, Vocabulary.Append(("NeverEmitted", 1999)).ToArray()),
            violation => violation.Contains(
                "NeverEmitted is declared and no site emits it", StringComparison.Ordinal));
    }

    [Fact]
    public void N7_Every_Registry_Row_Is_Reachable_From_A_Named_Case()
    {
        var corpus = DiagnosticRegistry.CorpusCases(DiagnosticRegistry.CorpusText);
        var sourceCorpus = DiagnosticRegistry.SourceCases(DiagnosticRegistry.SourceCorpusText);
        var mapped = DiagnosticRegistry.MappedRows(DiagnosticRegistry.MappingText);

        Assert.Empty(ArchitectureRules.N7(Registry, corpus, sourceCorpus, mapped));

        // Non-vacuous, and the figures that matter: sixty-five of the sixty-six core-result rows
        // are reached by a retained corpus entry and one is not, which is the count rule N7 fixes
        // rather than the registry; and every one of the twenty-eight embedder-seam rows that is
        // not defensive is reached by a retained source entry. Twenty-eight of the sixty-six
        // arrived with format version 2: five refusals the version adds, three about the optional
        // surfaces, FOUR about the two unit kinds that may suspend - a generator and an async
        // function, each with a suspension in the wrong unit and a flag pairing that contradicts
        // itself - ONE about the class body's own operand bits, whose six flags have rules between
        // them that a combination can break without any single bit being unknown, ONE about the
        // `for await` head, EIGHT about linking a module graph, two that registering a second
        // version and a second manifest made observable at all, ONE about the dynamic import, and
        // THREE about the sections that carry emitted machine code. The seam half has no defensive
        // row beyond the one below on purpose - its format-ceiling codes ARE reachable by a
        // program, and recording them as unreachable would have been recording something untrue to
        // avoid generating three sources. (Noted 2026-11-04, at SJL-13's second tools commit: from
        // registry revision 19 the seam half also holds the new defensive codes rule N7's
        // DefensiveRows admits, one for the catalogue's EE0021 and one for its EX0024, which no
        // source reaches - nothing produces the first, and only the lowering's default arms answer
        // the second. The figures below that count the seam half's defensive rows change with them
        // at step 1's registry commit, as the area rule's revision of 2026-11-04 allows. Extended
        // 2026-11-04, later, on the owner's decision "Defensive too": and one for its EX0013, eval
        // code reachable only past the eval nesting bound no public request can raise.)
        //
        // THREE OF THE SIXTY-FIVE ARRIVED WITH THE EMITTED-CODE SECTIONS, and their entries are
        // where the shape of a native payload becomes a checkable fact rather than a plan: one
        // artifact carrying machine code while declaring no surface for it, one whose emitted
        // section declares a length its own bytes contradict, and one whose payload is not
        // something any backend of this build could have emitted. An entry beside them VERIFIES,
        // carrying both sections and a symbol for its one code unit, which is what a verifier that
        // refused every artifact of the shape could never produce - and which is the whole reason
        // the three refusals mean anything.
        //
        // TWO OF THE EIGHT MODULE ROWS ARE REACHED BY VARYING THE HOST AND NOT THE BYTES, which is
        // a shape only the exhaustion rows had before: a composition that registers no module
        // resolver refuses a perfectly well-formed artifact, so the entry that pins that refusal
        // carries a replay mode of its own rather than malformed bytes.
        //
        // The `for await` row's own entry is one of the head's five instructions in a unit that may
        // not await - which is enough, because the refusal is on the unit's flag and not on the
        // sequence being complete.
        Assert.Equal(2, ArchitectureRules.DefensiveCodes.Length);

        // THERE IS NO ROW REACHED BY A COMPOSITION CHECK, AND THERE WAS ONE FOR A REVISION. Row
        // 1625 arrived on 2026-09-08 claiming `check`, a fourth reachability kind minted for it
        // alone and admitted by rule N7 only for the codes a list in that rule named, on the
        // reading that a named check of a producer composition reached it AND NO ENTRY OF THE
        // RETAINED CORPUS DID. Five retained entries reaching 1625 landed the same day, which made
        // the second half of that reading false of the only row that ever claimed the kind, so the
        // kind is withdrawn and the row is held to the corpus like every other. What is asserted
        // here is the absence, because a withdrawn word that quietly came back would otherwise be
        // a row excused from the manifest.
        Assert.DoesNotContain(DiagnosticRegistry.Reachabilities, static kind => kind == "check");
        Assert.DoesNotContain(Registry, static row => row.Reachability == "check");

        // And the row itself, named rather than counted: it is `corpus`, and the entry it names is
        // the one recording the four zero bytes that verified, were armed and killed a process.
        var scan = Registry.Single(static row => row.Code == 1625);

        Assert.Equal("corpus", scan.Reachability);
        Assert.Equal("wide-a-native-payload-of-four-zero-bytes", scan.Case);
        Assert.Contains(
            "wide-a-native-payload-of-four-zero-bytes",
            corpus[1625]);

        // Its rejecting direction is the one every `corpus` row is held to, injected on this row
        // rather than assumed from its neighbours: a case the retained manifest does not record
        // against this code fails, and a case the manifest records against a DIFFERENT code fails
        // too, which is the half a rule that only looked the name up would miss.
        Assert.Contains(
            ArchitectureRules.N7(
                Registry
                    .Select(static row =>
                        row.Code == 1625 ? row with { Case = "wide-a-corpus-entry-nobody-wrote" } : row)
                    .ToArray(),
                corpus,
                sourceCorpus,
                mapped),
            violation => violation.Contains(
                "names the case wide-a-corpus-entry-nobody-wrote, and no corpus entry of that " +
                "name records code 1625",
                StringComparison.Ordinal));

        Assert.Contains(
            ArchitectureRules.N7(
                Registry
                    .Select(static row => row.Code == 1625
                        ? row with { Case = "wide-a-native-payload-no-surface-declares" }
                        : row)
                    .ToArray(),
                corpus,
                sourceCorpus,
                mapped),
            violation => violation.Contains(
                "names the case wide-a-native-payload-no-surface-declares, and no corpus entry of " +
                "that name records code 1625",
                StringComparison.Ordinal));

        // ...and a row claiming the withdrawn word is now a row claiming a reachability that is
        // not one, which is the clause the kind's removal hands the check back to.
        Assert.Contains(
            ArchitectureRules.N7(
                Registry
                    .Select(static row =>
                        row.Code == 1624 ? row with { Reachability = "check" } : row)
                    .ToArray(),
                corpus,
                sourceCorpus,
                mapped),
            violation => violation.Contains(
                "claims the reachability check, which is not one",
                StringComparison.Ordinal));
        // Sixty-seven since revision 13, whose two eval scope rows name retained entries, and
        // sixty-eight since revision 14, whose BigInt constant row names one, sixty-nine since
        // revision 15, whose script-declarations row names one, seventy since revision 16, whose
        // script-referrers row names one, seventy-one since revision 18, whose source-text row
        // names one, seventy-two since revision 20, whose class-code row names one, and seventy-three
        // since revision 21, whose universal-container row names one.
        Assert.Equal(
            73,
            Registry.Count(static row => row.Reachability == "corpus"));
        // Twenty-nine since revision 17, whose JSON module row names a retained `.json` source, and
        // forty-two since revision 19, whose thirteen reachable rows each name a retained source.
        Assert.Equal(
            42,
            Registry.Count(static row => row.Reachability == "source"));
        // One seam row is defensive, and which one is the finding: the operand-stack ceiling
        // cannot be reached through this front end, because the parse depth bound refuses at about
        // 170 levels of source and the ceiling needs more than a thousand. The parse bound
        // dominates the stack ceiling, so the code is declared, reachable in principle by another
        // producer, and reached by no source this front end will accept. (Noted 2026-11-04, at
        // SJL-13's second tools commit: from registry revision 19 the seam half's defensive rows
        // are 2303 and the two new codes rule N7's DefensiveRows admits, for the catalogue's EE0021
        // and EX0024, which step 1's registry commit mints and adds to the list asserted here. The
        // finding about 2303 stands; the other two are defensive by the owner's decision of that
        // day, which JSD-0083's note on decision D12 records. Extended 2026-11-04, later, on the
        // owner's decision "Defensive too": the new codes are three, for EE0021, EX0024 and EX0013,
        // where this note said "the two new codes".)
        Assert.Equal(
            [2303, 2304, 2305, 2306],
            Registry.Where(static row =>
                    row.Half == "embedder-seam" && row.Reachability == "defensive")
                .Select(static row => row.Code));

        // The seam half's own rejecting direction: a row reached by a source that claims to travel
        // in a core result. Both halves of that pair are wrong together - a rejection of source
        // reaches no envelope - so the rule names the contradiction rather than either half.
        Assert.Contains(
            ArchitectureRules.N7(
                Registry
                    .Select(static row =>
                        row.Code == 2001 ? row with { Half = "core-result" } : row)
                    .ToArray(),
                corpus,
                sourceCorpus,
                mapped),
            violation => violation.Contains(
                "is reached by a source and is not an embedder-seam row", StringComparison.Ordinal));

        // ...and a seam row naming a source entry the retained manifest does not have.
        Assert.Contains(
            ArchitectureRules.N7(
                Registry
                    .Select(static row =>
                        row.Code == 2001 ? row with { Case = "refuse-something-nobody-wrote" } : row)
                    .ToArray(),
                corpus,
                sourceCorpus,
                mapped),
            violation => violation.Contains(
                "names the case refuse-something-nobody-wrote, and no retained source entry of " +
                "that name is refused with UnexpectedCharacter",
                StringComparison.Ordinal));

        var witness = Witness("N7-registry-names-a-case-the-corpus-does-not-have.txt.witness");

        var violations = ArchitectureRules
            .N7(DiagnosticRegistry.Read(witness), corpus, sourceCorpus, mapped)
            .ToArray();

        Assert.Contains(violations, violation => violation.Contains(
            "names the case a-corpus-entry-nobody-wrote, and no corpus entry of that name records code 1001",
            StringComparison.Ordinal));
        Assert.Contains(violations, violation => violation.Contains(
            "names the case wrong-magic, and no corpus entry of that name records code 1401",
            StringComparison.Ordinal));
        Assert.Contains(violations, violation => violation.Contains(
            "claims to be unreachable and is not one of the rows this rule admits",
            StringComparison.Ordinal));

        // The other direction of the same clause: a row this rule expects to be unreachable that
        // claims a case instead. A row that quietly became reachable is good news and still has to
        // be recorded, because the rule's own list is what a reader trusts.
        var promoted = Registry
            .Select(static row => row.Code == 1903 ? row with { Reachability = "corpus" } : row)
            .ToArray();

        Assert.Contains(
            ArchitectureRules.N7(promoted, corpus, sourceCorpus, mapped),
            violation => violation.Contains(
                "is admitted as unreachable and claims to be reachable", StringComparison.Ordinal));

        N7_A_New_Defensive_Code_Is_Admitted_For_Its_Meaning_And_For_No_Other(corpus, sourceCorpus, mapped);
    }

    /// <summary>
    /// Rule N7's second list (2026-11-04, SJL-13's second tools commit, on the owner's decision of
    /// that day on registry revision 19): a code revision 19 or later adds may be defensive only
    /// when the mapping maps onto it exactly one catalogue row, EE0021, EX0024 or EX0013 (EX0013
    /// added 2026-11-04, later, on the owner's decision "Defensive too"; it read "EE0021 or EX0024").
    /// </summary>
    /// <remarks>
    /// <b>The real registry and mapping, with one row added and the mapping's answer for it
    /// stated</b>, because the codes the list exists for are minted by step 1's registry commit and
    /// do not exist at this one. 2299 is a number no revision has published. What the mapping maps
    /// onto it is injected, so each control varies one fact: the meaning, the revision, the half,
    /// the reason. The widening must admit the one case it was made for and still refuse every
    /// other, which is what the rule refused before it.
    /// </remarks>
    private static void N7_A_New_Defensive_Code_Is_Admitted_For_Its_Meaning_And_For_No_Other(
        ILookup<int, string> corpus,
        ILookup<string, string> sourceCorpus,
        ILookup<int, string> mapped)
    {
        Assert.Equal(["EE0021", "EX0024", "EX0013"], ArchitectureRules.DefensiveRows);
        Assert.Equal(19, ArchitectureRules.DefensiveRowsRevision);

        // The real mapping maps rows onto registry codes, so the lookup the rule reads is not
        // empty: every catalogue row with a shared code has one mapping row.
        Assert.NotEmpty(mapped[2101]);

        var added = new DiagnosticRegistryRow(
            2299,
            "ConstructTheLoweringHasNoArmFor",
            "embedder-seam",
            "-",
            "lowering",
            "defensive",
            "no source reaches it: the lowering's default arms answer a construct the front end admitted and no arm compiles",
            19);

        static ILookup<int, string> With(ILookup<int, string> real, params string[] rows) => real
            .SelectMany(static group => group.Select(row => (Code: group.Key, Row: row)))
            .Concat(rows.Select(static row => (Code: 2299, Row: row)))
            .ToLookup(static pair => pair.Code, static pair => pair.Row);

        IEnumerable<string> Run(DiagnosticRegistryRow row, ILookup<int, string> lookup) => ArchitectureRules
            .N7([.. Registry, row], corpus, sourceCorpus, lookup)
            .Where(static violation => violation.Contains("2299", StringComparison.Ordinal));

        // Admitted: a new seam code onto which the mapping maps one of the three meanings. (EX0013
        // admitted from 2026-11-04, later, on the owner's decision "Defensive too"; until then it was
        // the refused case of another meaning, which EX0028 now is.)
        Assert.Empty(Run(added, With(mapped, "EX0024")));
        Assert.Empty(Run(added, With(mapped, "EE0021")));
        Assert.Empty(Run(added, With(mapped, "EX0013")));

        // Refused: two admitted meanings under one code, EE0021 with EX0024 and EX0013 with EX0024
        // (each meaning takes its own new code, decision D12; admitted until a later commit of the
        // change that added the list, before any run; the EX0013 case added 2026-11-04, later, on
        // "Defensive too", when this read "both meanings under one code"), another meaning, a
        // second meaning beside an admitted one, no meaning at all, a row of an earlier revision, a
        // core-result row, and an admitted meaning with no reason.
        Assert.Contains(Run(added, With(mapped, "EE0021", "EX0024")), static violation => violation.Contains(
            "the mapping maps onto it EE0021, EX0024, where the rule admits a new defensive code for one meaning, one of EE0021, EX0024 and EX0013",
            StringComparison.Ordinal));
        Assert.Contains(Run(added, With(mapped, "EX0013", "EX0024")), static violation => violation.Contains(
            "the mapping maps onto it EX0013, EX0024, where the rule admits a new defensive code for one meaning",
            StringComparison.Ordinal));
        Assert.Contains(Run(added, With(mapped, "EX0028")), static violation => violation.Contains(
            "the mapping maps onto it EX0028, where the rule admits a new defensive code only for EE0021, EX0024 and EX0013",
            StringComparison.Ordinal));
        Assert.Contains(Run(added, With(mapped, "EX0024", "EX0028")), static violation => violation.Contains(
            "the mapping maps onto it EX0024, EX0028", StringComparison.Ordinal));
        Assert.Contains(Run(added, mapped), static violation => violation.Contains(
            "the mapping maps no catalogue row onto it", StringComparison.Ordinal));
        Assert.Contains(Run(added with { Since = 18 }, With(mapped, "EX0024")), static violation => violation.Contains(
            "it is not an embedder-seam row added at revision 19 or later", StringComparison.Ordinal));
        Assert.Contains(Run(added with { Half = "core-result" }, With(mapped, "EX0024")), static violation => violation.Contains(
            "it is not an embedder-seam row added at revision 19 or later", StringComparison.Ordinal));
        Assert.Contains(Run(added with { Case = "unreachable" }, With(mapped, "EX0024")), static violation => violation.Contains(
            "claims to be unreachable and states no reason", StringComparison.Ordinal));

        // The witness: a registry whose new defensive rows hold meanings the rule does not admit,
        // read with the meanings the witness's own header states for them.
        var witness = Witness("N7-a-new-defensive-code-for-a-meaning-the-rule-does-not-admit.txt.witness");
        var witnessMeanings = new[]
            {
                (Code: 2105, Row: "EX0028"),
                (Code: 2106, Row: "EX0020"),
                (Code: 2108, Row: "EE0021"),
                (Code: 2108, Row: "EX0024"),
            }
            .ToLookup(static pair => pair.Code, static pair => pair.Row);
        var violations = ArchitectureRules
            .N7(DiagnosticRegistry.Read(witness), corpus, sourceCorpus, witnessMeanings)
            .ToArray();

        Assert.Contains(violations, static violation => violation.Contains(
            "registry row 2105 claims to be unreachable and is not one of the rows this rule admits as unreachable: " +
            "it is not in its list of codes, and the mapping maps onto it EX0028",
            StringComparison.Ordinal));
        Assert.Contains(violations, static violation => violation.Contains(
            "registry row 2106 claims to be unreachable and is not one of the rows this rule admits as unreachable: " +
            "it is not in its list of codes, and the mapping maps onto it EX0020, where the rule admits a new defensive code only for",
            StringComparison.Ordinal));
        Assert.Contains(violations, static violation => violation.Contains(
            "registry row 2107 claims to be unreachable and is not one of the rows this rule admits as unreachable: " +
            "it is not in its list of codes, and the mapping maps no catalogue row onto it",
            StringComparison.Ordinal));
        Assert.Contains(violations, static violation => violation.Contains(
            "registry row 2108 claims to be unreachable and is not one of the rows this rule admits as unreachable: " +
            "it is not in its list of codes, and the mapping maps onto it EE0021, EX0024, where the rule admits " +
            "a new defensive code for one meaning",
            StringComparison.Ordinal));
    }

    [Fact]
    public void N8_The_Restated_Codes_Agree_With_The_Registry()
    {
        var mirror = DiagnosticRegistry.Mirror(Parse(DiagnosticRegistry.MirrorPath));

        Assert.Empty(ArchitectureRules.N8(Registry, mirror));

        // Non-vacuous: the producer restates the codes its corpus pins, and there are enough of
        // them that agreement is a comparison.
        Assert.True(mirror.Count >= 42);

        var violations = ArchitectureRules
            .N8(Registry, DiagnosticRegistry.Mirror(ParseWitness("N8-the-mirror-disagrees-with-the-registry.cs.witness")))
            .ToArray();

        Assert.Contains(violations, violation => violation.Contains(
            "restates UnknownOpcode = 1499, and the registry publishes it as 1401",
            StringComparison.Ordinal));
        Assert.Contains(violations, violation => violation.Contains(
            "restates SomethingNobodyPublished = 1601, and the registry has no row of that name",
            StringComparison.Ordinal));
    }

    [Fact]
    public void N9_A_Position_Is_Built_In_One_Place()
    {
        var profile = AssuranceSources.Files
            .Where(static file => file.Assembly == "Broiler.VM.Profile.JavaScript")
            .ToArray();

        var producers = DiagnosticRegistry.PositionProducers(profile);

        Assert.Empty(ArchitectureRules.N9(
            producers, DiagnosticRegistry.NamedPositionConstructions(profile)));

        // Non-vacuous: the assembly does answer with positions, from more than one member, and
        // exactly one file builds them.
        Assert.True(producers.Count > 1);
        Assert.Equal(
            [DiagnosticRegistry.PositionPath],
            producers.Where(static producer => producer.Constructs)
                .Select(static producer => producer.File)
                .Distinct(StringComparer.Ordinal)
                .ToArray());

        var witness = WitnessFile("N9-a-position-built-outside-the-factory.cs.witness");

        var violations = ArchitectureRules
            .N9(
                DiagnosticRegistry.PositionProducers([witness]),
                DiagnosticRegistry.NamedPositionConstructions([witness]))
            .ToArray();

        Assert.Contains(violations, violation => violation.Contains(
            "builds a VmSourcePosition in At", StringComparison.Ordinal));
        Assert.Contains(violations, violation => violation.Contains(
            "names VmSourcePosition in a construction outside", StringComparison.Ordinal));

        // And the vacuity clause: a run in which nothing builds a position at all reports itself
        // rather than passing, because "no violations" over an empty set is not a clean result.
        Assert.Contains(
            ArchitectureRules.N9([], []),
            violation => violation.Contains("builds no position at all", StringComparison.Ordinal));
    }

    [Fact]
    public void N11_Every_Dimension_The_Profile_Can_Exhaust_Is_Pinned_By_A_Corpus_Entry()
    {
        var profile = AssuranceSources.Files
            .Where(static file => file.Assembly == "Broiler.VM.Profile.JavaScript")
            .ToArray();

        var answers = DiagnosticRegistry.ExhaustionAnswers(profile);
        var corpus = DiagnosticRegistry.CorpusOutcomes(DiagnosticRegistry.CorpusText);

        Assert.Empty(ArchitectureRules.N11(answers, corpus, Dimensions, Scopes));

        // Non-vacuous, and the figure the clause is about: the profile answers on seven dimensions
        // - the bounded reader's four ceilings, the allocator's bytes, the link stage's work charge
        // and the poll's wall clock - from more sites than that, and seven corpus entries pin them
        // one for one.
        var answered = answers
            .Select(static answer => answer.Dimension)
            .ToHashSet(StringComparer.Ordinal);

        Assert.Equal(7, answered.Count);
        Assert.True(answers.Count > answered.Count);
        Assert.Equal(
            7,
            corpus.Count(static row => row.Outcome == "ResourceExhaustion"));

        // The scopes are held to the core's vocabulary and NOT to the site, because they honestly
        // differ: a reader ceiling is compared inside the verification and answers at Artifact,
        // and an allowance is charged through the meter, which reports the level that refused.
        // Both are in the corpus and a rule that demanded the site's scope would fail on the four
        // that are right.
        Assert.Equal(
            ["Artifact", "Runtime"],
            corpus.Where(static row => row.Outcome == "ResourceExhaustion")
                .Select(static row => row.Scope)
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
                .ToArray());

        var witness = WitnessFile("N11-an-exhaustion-answer-nothing-pins.cs.witness");

        var violations = ArchitectureRules
            .N11(DiagnosticRegistry.ExhaustionAnswers([witness]), corpus, Dimensions, Scopes)
            .ToArray();

        Assert.Contains(violations, violation => violation.Contains(
            "answers a resource exhaustion on HostCalls", StringComparison.Ordinal));
        Assert.Contains(violations, violation => violation.Contains(
            "answers with ReadaheadWindow, which is not a member of VmBudgetDimension",
            StringComparison.Ordinal));

        // The other direction, over the real manifest with one thing altered: an entry recording a
        // dimension this profile never answers, and one recording a scope the core does not have.
        // A stale entry is as much a broken binding as a missing one - it records an answer
        // nothing in this component can give.
        var doctored = corpus
            .Select(static row => row.Dimension == "WallClock" ? row with { Dimension = "NestedLoadBytes" } : row)
            .Select(static row => row.Dimension == "SectionCount" ? row with { Scope = "Universe" } : row)
            .ToArray();

        var stale = ArchitectureRules.N11(answers, doctored, Dimensions, Scopes).ToArray();

        Assert.Contains(stale, violation => violation.Contains(
            "records the dimension NestedLoadBytes, and no site in the profile answers on it",
            StringComparison.Ordinal));
        Assert.Contains(stale, violation => violation.Contains(
            "records the scope Universe, which is not a member of VmBudgetScope",
            StringComparison.Ordinal));
        Assert.Contains(stale, violation => violation.Contains(
            "answers a resource exhaustion on WallClock", StringComparison.Ordinal));

        // And the vacuity clause in both halves: a profile that answers nothing and a corpus that
        // pins nothing each report themselves rather than passing.
        Assert.Contains(
            ArchitectureRules.N11([], corpus, Dimensions, Scopes),
            violation => violation.Contains("answers no resource exhaustion at all", StringComparison.Ordinal));

        Assert.Contains(
            ArchitectureRules.N11(answers, [], Dimensions, Scopes),
            violation => violation.Contains("pins no exhaustion at all", StringComparison.Ordinal));
    }

    /// <summary>
    /// The two core vocabularies an exhaustion answer names one member of each of, read from the
    /// enumerations themselves.
    /// </summary>
    /// <remarks>
    /// Held to the core's own types rather than to a list written here, for the reason rule N6
    /// gives about reason names: this project does reference the contract assembly, so a list would
    /// be a second copy that could disagree with it.
    /// </remarks>
    private static readonly string[] Dimensions = Enum.GetNames<VmBudgetDimension>();

    private static readonly string[] Scopes = Enum.GetNames<VmBudgetScope>();

    /// <summary>
    /// Writes what each registry rule said about this checkout, when asked to.
    /// </summary>
    /// <remarks>
    /// The mechanism lives on <see cref="RuleReport"/>. What is here is these rules' inputs, which
    /// are this class's own statics - the same ones the tests above compare, so the report answers
    /// the question those tests ask rather than a neighbouring one. N1 through N4 are swept over
    /// the project graph and are reported with group A, where that sweep lives; N10 is asserted in
    /// another class by another shape, and the report's scope note names it.
    /// </remarks>
    [Fact]
    public void RuleMessages_For_The_Registry_Rules_Are_Written_When_Asked_For()
    {
        var profile = AssuranceSources.Files
            .Where(static file => file.Assembly == "Broiler.VM.Profile.JavaScript")
            .ToArray();

        RuleReport.Write("N",
        [
            ("N5", () => ArchitectureRules.N5(Registry, Vocabulary, SeamVocabulary, DiagnosticRegistry.Revision)),
            ("N6", () => ArchitectureRules.N6(Registry, Sites, Vocabulary)),
            ("N7", () => ArchitectureRules.N7(
                Registry,
                DiagnosticRegistry.CorpusCases(DiagnosticRegistry.CorpusText),
                DiagnosticRegistry.SourceCases(DiagnosticRegistry.SourceCorpusText),
                DiagnosticRegistry.MappedRows(DiagnosticRegistry.MappingText))),
            ("N8", () => ArchitectureRules.N8(
                Registry, DiagnosticRegistry.Mirror(Parse(DiagnosticRegistry.MirrorPath)))),
            ("N9", () => ArchitectureRules.N9(
                DiagnosticRegistry.PositionProducers(profile),
                DiagnosticRegistry.NamedPositionConstructions(profile))),
            ("N11", () => ArchitectureRules.N11(
                DiagnosticRegistry.ExhaustionAnswers(profile),
                DiagnosticRegistry.CorpusOutcomes(DiagnosticRegistry.CorpusText),
                Dimensions,
                Scopes)),
        ]);

        if (RuleReport.Destination is { } destination)
        {
            Assert.True(
                File.Exists(Path.Combine(destination, "N.txt")),
                "a report for the registry rules was asked for and none was written");
        }
    }

    [Fact]
    public void N12_The_Front_End_Holds_No_State_That_Outlives_A_Call()
    {
        var lowering = AssuranceSources.Files
            .Where(static file => file.Assembly == FrontEndAmbientState.Assembly)
            .ToArray();

        Assert.Empty(ArchitectureRules.N12(FrontEndAmbientState.Sites(lowering), lowering.Length));

        // Non-vacuous, and this rule needs the clause more than most: it passes by finding
        // nothing, so a run over no files would be the cleanest-looking result in the register and
        // would mean the assembly had been renamed out from under it. The scan finds real static
        // declarations in these files - the punctuator table and the reserved-name list among
        // them - which it correctly does not report.
        //
        // The count is what this clause asserts, and which milestone contributed which file is
        // what the graph manifest is for. It went from fourteen to seventeen when the wide
        // surface's own front end - its syntax tree, its parser and its lowering - joined the
        // assembly, and every one of the three is scanned by the same rule for the same reason.
        // The eighteenth is the declared compilation stack, which is scanned like the rest: it
        // holds a const and a generic method and nothing that outlives a call, and a rule that
        // stopped counting a new file would be a rule that stopped reading it.
        //
        // The nineteenth and twentieth are the numeric manifest's admission pass and the native
        // backend seam, and THE BACKEND SEAM IS THE ONE THIS RULE WAS WAITING FOR. A code cache, a
        // register-allocation table or a scratch buffer held in a static is the obvious thing to
        // write in an emitter and it is exactly what this rule forbids, so the roster of backends
        // constructs one per lookup rather than holding a table - which costs nothing, because a
        // backend holds nothing between calls either.
        //
        // THE SEVEN AFTER THEM ARE TWO REAL BACKENDS, AND EVERY ONE OF THE SEVEN IS THE CASE THIS
        // RULE EXISTS FOR. An encoder, a static walk of one code unit and an emitter, twice over -
        // once for each instruction set - and not one of them may hold a byte between calls. An
        // encoder that cached its buffer would hand one compilation the tail of another's output,
        // which is a defect that produces a well-framed artifact nothing downstream can detect;
        // the calling-convention tables are static because they are DATA and are readonly, which
        // this rule reads and correctly does not report.
        //
        // THE TWENTY-EIGHTH IS THE BASELINE EMITTER, the second template set the x86-64 backend
        // writes, and it is scanned for the same reason as the first. It encodes a whole code unit's
        // layout - a position per layout entry and a patch site per branch, each an array as long as
        // the layout, with the unit's plan and layout beside them - and every one of those is a table
        // an author would reach for a static to reuse between units. It holds them in locals of one
        // emission and nothing longer.
        //
        // THE THIRTIETH IS THE VALUE EMITTER (JSD-0035 stage JSV-2), which encodes a unit's value layout
        // with the same position and site arrays the baseline emitter keeps, and holds them the same way.
        //
        // THE THIRTY-FIRST IS THE JSON MODULE READING (phase F1, JSC-255), a reader over one text
        // whose cursor lives in an instance made per call and nowhere longer.
        // The compiler's split adds nineteen partial files; every part remains in this scan.
        //
        // THE FIFTY-FIRST IS THE COMPILER'S UNICODE ADAPTER (SJL-7.4, JSD-0074): the owner's lexical
        // classes and property lookups over Format's tables, held in static read-only references to
        // immutable objects, which this rule reads and correctly does not report.
        //
        // THE FIFTY-SECOND AND FIFTY-THIRD ARE THE WIDE LOWERING'S BINDER PASS, added 2026-10-20 by
        // SJL-12.6 item 1 (JSD-0080 decision D11): JsBinder.cs, its facts, and JsBinder.Walks.cs, the
        // walks that compute them. A binder is the other thing an author is tempted to cache in a
        // static - a table of facts per node, kept for the next unit - and this one is made per unit
        // and holds its tables in the instance, which is what this rule is here to keep true.
        //
        // THE FIFTY-FOURTH IS THE BINDER'S EARLY ERRORS, added 2026-10-21 by SJL-12.6 item 2 (JSD-0080
        // decision D12): JsBinder.EarlyErrors.cs, the language early errors the lowering used to raise,
        // reported by the binder before any unit is lowered. Its list of what it found, and the names it
        // tracks while it walks, are fields of the binder made for one unit, not statics a second unit
        // would read.
        //
        // THE FIFTY-FIFTH TO THE SIXTY-SECOND ARE THE WIDE PATH ON THE SHARED SYNTAX LIBRARY, added
        // 2026-11-09 by SJL-13's step 1 (JSD-0083 decisions D7, D11, D15, D16, D18 and D20), which also
        // deletes JsParser.cs, the wide parser, whole: the count read 54, and moves by nine added and one
        // deleted. The nine are JsFrontend.cs, the request and the parse; JsFrontendAdapter.cs and its
        // three parts, JsFrontendAdapter.Expressions.cs, JsFrontendAdapter.Functions.cs and
        // JsFrontendAdapter.Modules.cs, the adapter from the shared tree; JsFrontendDiagnostics.cs and
        // JsFrontendDiagnostics.Texts.cs, the mapping and the texts; JsAdmissionWalk.cs, the admission
        // walk; and JsRegularExpressionValidator.cs, the validator the library is handed. Each is made
        // per call or holds frozen tables in static read-only references, which this rule reads and
        // correctly does not report.
        //
        // THE SIXTY-THIRD IS THE TREE'S FACTS, added 2026-11-14 by SJL-13's step 2 (JSD-0083 decisions D15 and
        // D20): JsTreeFacts.cs, the readings of the shared tree that step 1's adapter made once, as pure static
        // functions of the tree and the unit's text, tokens and admission facts, which the adapter calls and the
        // lowering will. It holds frozen code and no field at all. The count read 62 before.
        //
        // AND FIVE OF THEM ARE GONE, deleted 2026-11-14 by SJL-13's step 2 (JSD-0083 decisions D15 and D20),
        // when the lowering, the binder and the passes before them came to read the shared tree itself:
        // JsSyntax.cs, the tree the lowering read, and JsFrontendAdapter.cs, JsFrontendAdapter.Expressions.cs,
        // JsFrontendAdapter.Functions.cs and JsFrontendAdapter.Modules.cs, the adapter that built it.
        // JsTreeFacts.cs stays, holding the readings the adapter made. The count read 63 before.
        //
        // THE FIFTY-NINTH IS THE LOWERING'S VIEW OF THE SHARED MODEL, added 2026-11-30 by SJL-15.3's window 1
        // (JSD-0088): JsModelView.cs, the lookups the lowering makes on the semantic model the parse built, made per
        // unit and holding its tables in the instance, as the binder's were, which this rule reads and correctly does
        // not report. The count read 58 before.
        //
        // AND FOUR OF THEM ARE GONE, deleted 2026-11-30 by SJL-15.3's window 1 (JSD-0088's deletion): JsBinder.cs,
        // JsBinder.Walks.cs and JsBinder.EarlyErrors.cs, the binder pass the paragraphs above added, whose facts and early
        // errors are the shared model's, and JsCompiler.Walk.cs, the searches the binder computed its facts with. The
        // count read 59 before.
        //
        // AND THREE MORE ARE GONE, deleted 2026-12-05 by SJL-15.4's window 2 (JSD-0088's deletion list at window 2,
        // decisions D60 and D-slicetree): SliceTokenizer.cs, SliceParser.cs and SliceSyntax.cs, the slice path's own
        // tokenizer, parser and tree, whose place the shared library's parse and its tree take. The punctuator table the
        // remark above names went with SliceTokenizer.cs, and the reserved-name list with the old slice static
        // semantics; the scan still finds the static declarations of the files that stay, which it correctly does not
        // report. The count read 55 before.
        //
        // AND THREE MORE ARE GONE (2026-12-30, decision D6 of docs/native-execution.roadmap.md): JsX64BaselineEmitter.cs,
        // JsX64ValueEmitter.cs and JsNativeCompiler.cs. The count read 52 before.
        Assert.Equal(49, lowering.Length);
        Assert.Contains(
            ArchitectureRules.N12([], filesScanned: 0),
            violation => violation.Contains(
                "no file of the lowering assembly was scanned", StringComparison.Ordinal));

        // The rejecting direction: four ways a parse's state could outlive its call, in one file.
        var witness = FrontEndAmbientState.Sites(
            [WitnessFile("N12-a-parse-switch-that-outlives-the-call.cs.witness")]);

        var violations = ArchitectureRules.N12(witness, filesScanned: 1).ToArray();

        Assert.Contains(violations, violation => violation.Contains(
            "declares Goal, which is a mutable static field", StringComparison.Ordinal));
        Assert.Contains(violations, violation => violation.Contains(
            "declares ScopedGoal, which is a [ThreadStatic] field", StringComparison.Ordinal));
        Assert.Contains(violations, violation => violation.Contains(
            "declares AmbientGoal, which is a field of ambient-context type", StringComparison.Ordinal));
        Assert.Contains(violations, violation => violation.Contains(
            "declares CurrentGoal, which is a settable static property", StringComparison.Ordinal));

        // ...and the accepting direction inside the same witness, which is the half that stops
        // this being a rule about the `static` keyword: the file's `static readonly` array and its
        // `const` are not reported, because nothing can write either.
        Assert.DoesNotContain(witness, static site => site.Member == "Punctuators");
        Assert.DoesNotContain(witness, static site => site.Member == "DefaultDepth");
        Assert.Equal(4, witness.Count);
    }

    private static string Witness(string fileName) => File.ReadAllText(WitnessPath(fileName));

    private static AssuranceSourceFile WitnessFile(string fileName) =>
        AssuranceSources.ReadFile(WitnessPath(fileName), "Broiler.VM.Profile.JavaScript");

    private static Microsoft.CodeAnalysis.SyntaxTree ParseWitness(string fileName) =>
        Parse(Path.GetRelativePath(ComponentGraph.Root, WitnessPath(fileName)).Replace('\\', '/'));

    private static Microsoft.CodeAnalysis.SyntaxTree Parse(string relativePath)
    {
        var path = Path.Combine(
            ComponentGraph.Root, relativePath.Replace('/', Path.DirectorySeparatorChar));

        return AssuranceSources.Parse(File.ReadAllText(path), path);
    }

    private static string WitnessPath(string fileName) => Path.Combine(
        ComponentGraph.Root,
        "src", "tests", "Broiler.VM.Architecture.Tests", "witnesses", "diagnostics", fileName);
}
