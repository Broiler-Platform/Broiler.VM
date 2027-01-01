using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Broiler.VM.Architecture.Tests;

/// <summary>
/// Group H: the rules that bind the human-review record to the things it quotes.
/// </summary>
/// <remarks>
/// <para>
/// The review documents carry marks, identifiers and figures, and every one of them is a claim
/// about something else in the checkout. Unbound they rot: this component has already found a
/// transposed byte figure and two stale test counts in its own review record, and a review record
/// that has gone stale is worse than none, because it is read as current.
/// </para>
/// <para>
/// Every rule here asserts in both directions. The real documents must pass, and every clause must
/// be shown rejecting an input that breaks it and nothing else - the witness inputs under
/// witnesses/review/. The witnesses are per CLAUSE, not per rule, and each assertion names the
/// content of the violation it expects rather than merely checking that the list is non-empty. A
/// witness asserted with a bare non-empty check pins whichever clause happens to fire first, which
/// is how an earlier attempt at this group lost four independent clauses in one patch while the
/// suite stayed green.
/// </para>
/// <para>
/// Every rule here also holds its own register row to the limits it depends on. Nothing else in the
/// suite reads the <c>statement</c>, <c>evidence</c> or <c>nonVacuousWhen</c> fields, so without
/// this a row could be rewritten into an over-claim - a rule weaker than its own statement, which
/// is the standing defect the register exists to prevent - in a single edit with the suite green.
/// </para>
/// <para>
/// ADR 0012 is the nominal owner: these rules protect the support-claim and ownership surface it
/// governs. It is frozen and names none of them, which Exclusion EX-53 records rather than
/// implying a binding that does not exist.
/// </para>
/// </remarks>
public sealed class ReviewRecordRuleTests
{
    // -------------------------------------------------------------------------------------
    // The review-document set, defined once, in one place.
    // -------------------------------------------------------------------------------------

    /// <summary>
    /// The documents a reviewer reads: the generated review record, the evidence bundles, and the
    /// status ledgers - the component's own, and every profile family's. Every group H rule reads
    /// this one set.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>docs/review/</c> is still enumerated although nothing is in it any more. The per-item
    /// worksheet that lived there is deleted - it cited source files by line number, and a
    /// reviewer now writes on the declaration instead - and leaving the directory in the corpus
    /// costs nothing and means a document dropped there later is read rather than unread.
    /// </para>
    /// <para>
    /// <b>A profile family's documents are in this set, and were not until JS-3a.</b> A profile
    /// lives inside this component (decision JSD-0001) and adopts its assurance and review system
    /// rather than standing up one of its own (JSD-0006) - but its ledger and its evidence bundles
    /// live under <c>src/Broiler.VM.Profile.*/docs/</c>, which this loader did not look at. So the
    /// clauses that exist because a reviewer reads these documents - no citation of a source line
    /// number, a closed mark vocabulary, every cited exclusion defined - reached the component's
    /// own ledger and not the ledger a profile reviewer actually opens. The families are
    /// discovered rather than listed, so a second profile is covered on the day its docs directory
    /// exists.
    /// </para>
    /// </remarks>
    private static IReadOnlyList<ReviewDocument> Corpus { get; } = LoadCorpus();

    /// <summary>How many review documents this component carries.</summary>
    /// <remarks>
    /// The COUNT is internal rather than the corpus, because ReviewDocument is a private nested
    /// type and widening it would export the review model to publish one number. Rule J12's
    /// figure catalog cites this: rule H1's row used to state it as "the four review documents"
    /// and to name "the two evidence-bundle READMEs", both of which stopped being true many
    /// bundles ago.
    /// </remarks>
    internal static int CorpusCount => Corpus.Count;

    private const string HumanReviewName = "HUMAN_REVIEW.md";

    /// <summary>
    /// The bundle whose logs the current milestone's figures are quoted from.
    /// </summary>
    /// <remarks>
    /// Read from the rule register's own milestone rather than written down here. A literal went
    /// stale twice: at VM-2 and again at VM-3 the register advanced, the current bundle changed,
    /// and this constant went on naming the previous one - so every document was compared against
    /// a superseded bundle's figures and the anti-deletion guards demanded the superseded
    /// bundle's numbers be kept current. That is the same defect the deferred-rule test records
    /// for its own hardcoded milestone, and it has the same fix.
    /// </remarks>
    private static string CurrentBundle => ComponentGraph.CurrentEvidenceDirectory;

    private static ReviewDocument HumanReview => Document(HumanReviewName);

    private static IEnumerable<ReviewDocument> EvidenceBundles =>
        Corpus.Where(static document => BundleReadme.IsMatch(document.Name));

    private static readonly Regex BundleReadme =
        new(@"^docs/evidence/(?<bundle>[^/]+)/README\.md$", RegexOptions.Compiled);

    private static ReviewDocument Document(string name) =>
        Corpus.SingleOrDefault(document => string.Equals(document.Name, name, StringComparison.Ordinal))
        ?? throw new InvalidOperationException($"The review-document set does not contain {name}.");

    private static IReadOnlyList<ReviewDocument> LoadCorpus()
    {
        var paths = new List<string> { Path.Combine(ComponentGraph.Root, "HUMAN_REVIEW.md") };

        var reviewDirectory = Path.Combine(ComponentGraph.Root, "docs", "review");

        if (Directory.Exists(reviewDirectory))
        {
            paths.AddRange(Directory.EnumerateFiles(reviewDirectory, "*.md", SearchOption.TopDirectoryOnly));
        }

        var evidenceDirectory = Path.Combine(ComponentGraph.Root, "docs", "evidence");

        if (Directory.Exists(evidenceDirectory))
        {
            paths.AddRange(Directory
                .EnumerateDirectories(evidenceDirectory)
                .Select(static bundle => Path.Combine(bundle, "README.md")));
        }

        paths.Add(Path.Combine(ComponentGraph.Root, "docs", "roadmap.status.md"));
        paths.AddRange(ProfileReviewDocuments());

        return paths
            .Where(File.Exists)
            .Select(static path => new ReviewDocument(
                Path.GetRelativePath(ComponentGraph.Root, path).Replace('\\', '/'),
                File.ReadAllText(path)))
            .OrderBy(static document => document.Name, StringComparer.Ordinal)
            .ToArray();
    }

    /// <summary>The docs directory of every profile family in this component, if it has one.</summary>
    internal static IEnumerable<string> ProfileDocDirectories()
    {
        var source = Path.Combine(ComponentGraph.Root, "src");

        if (!Directory.Exists(source))
        {
            yield break;
        }

        foreach (var project in Directory
            .EnumerateDirectories(source, "Broiler.VM.Profile.*", SearchOption.TopDirectoryOnly)
            .OrderBy(static path => path, StringComparer.Ordinal))
        {
            var docs = Path.Combine(project, "docs");

            if (Directory.Exists(docs))
            {
                yield return docs;
            }
        }
    }

    /// <summary>A profile family's own review documents: its status ledger and its bundles.</summary>
    private static IEnumerable<string> ProfileReviewDocuments()
    {
        foreach (var docs in ProfileDocDirectories())
        {
            yield return Path.Combine(docs, "roadmap.status.md");

            var evidence = Path.Combine(docs, "evidence");

            if (!Directory.Exists(evidence))
            {
                continue;
            }

            foreach (var bundle in Directory
                .EnumerateDirectories(evidence)
                .OrderBy(static path => path, StringComparer.Ordinal))
            {
                yield return Path.Combine(bundle, "README.md");
            }
        }
    }

    /// <summary>
    /// A witness input under witnesses/review/, read as though it were a review document. Several
    /// are fragments rather than whole documents, because the rules they witness read fragments.
    /// </summary>
    private static ReviewDocument Witness(string fileName)
    {
        var path = Path.Combine(
            ComponentGraph.Root, "src", "tests", "Broiler.VM.Architecture.Tests",
            "witnesses", "review", fileName);

        Assert.True(File.Exists(path), $"Missing witness input {path}.");

        return new ReviewDocument(fileName, File.ReadAllText(path));
    }

    private sealed class ReviewDocument(string name, string text)
    {
        public string Name { get; } = name;

        public string Text { get; } = text;

        /// <summary>The document read once, as markdown, and cached for every rule that wants it.</summary>
        public IReadOnlyList<SourceLine> Lines { get; } = ReadLines(text);
    }

    // =====================================================================================
    // H1 - the mark vocabulary is closed
    // =====================================================================================

    /// <summary>
    /// H1. Every mark token in a review document is one of the nine the legend publishes, and the
    /// legend publishes exactly those nine.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The nine are hard-coded here and are deliberately NOT read from the document. Reading them
    /// from the legend would make the rule agree with any legend at all, including one that had
    /// grown a tenth mark, and the legend is the thing every other review document links to
    /// instead of repeating.
    /// </para>
    /// <para>
    /// The token pattern carries no length cap. An earlier attempt capped the inner text at six
    /// characters, which let through exactly the words an author reaches for - <c>[APPROVED]</c>,
    /// <c>[REJECTED]</c>, <c>[NOT MET]</c>, <c>[PENDING]</c> - while reporting a clean sweep.
    /// </para>
    /// <para>
    /// A table row is read whether or not it carries the optional leading pipe and whether or not
    /// it carries the optional trailing pipe. GFM makes both optional, and a scan gated on the
    /// leading pipe skipped a whole row - the same defect as the trailing-pipe one, one pipe over.
    /// Marks inside a block quote are read too: HUMAN_REVIEW.md opens with a quoted status banner,
    /// so a quoted list item, table row or heading is the document's own idiom and not an exotic
    /// shape.
    /// </para>
    /// </remarks>
    /// <summary>
    /// Writes what each group H rule said about this checkout, when asked to.
    /// </summary>
    /// <remarks>
    /// The mechanism lives on <see cref="RuleReport"/>. Each entry calls the SAME helper its test
    /// calls, with the same inputs - not a re-implementation, which is the only way a report and
    /// the rule it reports on cannot drift apart.
    /// </remarks>
    [Fact]
    public void RuleMessages_For_Group_H_Are_Written_When_Asked_For()
    {
        var current = Figures(CurrentBundle);
        var sourced = Corpus.Where(HasARetainedFigureSource).ToArray();

        RuleReport.Write("H",
        [
            ("H1", () => UnpublishedMarkViolations(Corpus)
                .Concat(LegendViolations(HumanReview, CoreLegend))),
            ("H2", () => UndefinedCitationViolations(Corpus, ExclusionDefinitions(EvidenceBundles))
                .Concat(ExclusionSectionViolations(EvidenceBundles))),
            ("H3", () => Corpus.SelectMany(SourceLineCitations)),
            ("H4", () => StatusViolations(HumanReview, AssuranceScanner.Units)
                .Concat(AliasViolations(HumanReview, AssuranceScanner.Units))),
            ("H5", () => sourced
                .SelectMany(document => FigureViolations(document, AcceptableFigures(document)))
                .Concat(RetainedFigureGuard(sourced, current))),
        ]);

        if (RuleReport.Destination is { } destination)
        {
            Assert.True(
                File.Exists(Path.Combine(destination, "H.txt")),
                "a report for group H was asked for and none was written");
        }
    }

    [Fact]
    public void H1_The_Mark_Vocabulary_Is_Closed()
    {
        AssertTheRegisterRowStatesItsLimits(
            "H1",
            "with or without the optional leading pipe",
            "GFM task-list checkbox",
            "each family is held to its own legend",
            "only a table under a Mark/Meaning header publishes");

        Assert.Empty(UnpublishedMarkViolations(Corpus));
        Assert.Empty(LegendViolations(HumanReview, CoreLegend));

        // Every profile family publishes its own legend and is held to it. Non-vacuous: there is
        // at least one such ledger in this checkout, and it publishes a different vocabulary from
        // the component's - so the resolution below decides something.
        Assert.NotEmpty(ProfileLedgers);
        Assert.All(ProfileLedgers, static ledger => Assert.Empty(LegendViolations(ledger, ProfileLegend)));

        // Clause: the split is not a no-op. The SAME document is clean under the legend that
        // governs it and a wall of violations under the other one, in both directions, and the
        // two vocabularies share no member.
        var profileLedger = ProfileLedgers.First();

        Assert.Empty(UnpublishedMarkViolations([profileLedger], ProfileLegend));
        Assert.NotEmpty(UnpublishedMarkViolations([profileLedger], CoreLegend));
        Assert.NotEmpty(UnpublishedMarkViolations([HumanReview], ProfileLegend));
        Assert.Empty(CoreLegend.Marks.Intersect(ProfileLegend.Marks, StringComparer.Ordinal));

        // Clause: the resolution is by path, and it answers for both families.
        Assert.Equal(ProfileLegend, LegendFor(profileLedger.Name));
        Assert.Equal(CoreLegend, LegendFor(HumanReviewName));
        Assert.Equal(CoreLegend, LegendFor("docs/evidence/vm-6/README.md"));

        // Clause: a profile document using a mark from the OTHER family's legend is a violation,
        // which is what stops the two vocabularies leaking into each other.
        var borrowed = UnpublishedMarkViolations(
            [Witness("H1-profile-document-uses-a-core-mark.md.witness")], ProfileLegend);

        Assert.Equal(2, borrowed.Count);
        Assert.Single(borrowed, static violation =>
            violation.Contains("table cell mark token [MET]", StringComparison.Ordinal));
        Assert.Single(borrowed, static violation =>
            violation.Contains("list item mark token [UNMET]", StringComparison.Ordinal));
        Assert.All(borrowed, static violation => Assert.Contains(
            "which the section 2 legend does not publish", violation, StringComparison.Ordinal));

        // Clause: a profile legend is held to its three the same way the component's is held to
        // its nine, in both directions.
        var profileLegend = LegendViolations(
            Witness("H1-profile-legend-does-not-publish-the-three.md.witness"), ProfileLegend);

        Assert.Equal(2, profileLegend.Count);
        Assert.Single(profileLegend, static violation =>
            violation.Contains("publishes [SOME]", StringComparison.Ordinal));
        Assert.Single(profileLegend, static violation =>
            violation.Contains("does not publish [PARTIAL]", StringComparison.Ordinal));

        // Clause: a table cell whose whole trimmed text is a mark token. The token is eight
        // characters inside the brackets, so it also carries the no-length-cap requirement.
        var cell = Assert.Single(
            UnpublishedMarkViolations([Witness("H1-table-cell-unknown-mark.md.witness")], CoreLegend));
        Assert.Contains("H1-table-cell-unknown-mark.md.witness", cell, StringComparison.Ordinal);
        Assert.Contains("table cell mark token [APPROVED]", cell, StringComparison.Ordinal);

        // Clause: the trailing pipe is optional in GFM, so a row that omits it is still a row.
        var loose = Assert.Single(UnpublishedMarkViolations([Witness("H1-table-row-without-trailing-pipe.md.witness")], CoreLegend));
        Assert.Contains("table cell mark token [REJECTED]", loose, StringComparison.Ordinal);

        // Clause: the LEADING pipe is optional too. A row that omits it is a real row of the table
        // it sits in, and gating the scan on the leading pipe skipped it whole.
        var headless = Assert.Single(UnpublishedMarkViolations([Witness("H1-table-row-without-a-leading-pipe.md.witness")], CoreLegend));
        Assert.Contains("table cell mark token [APPROVED]", headless, StringComparison.Ordinal);

        // Clause: a bracketed token leading a list item, which is the form section 5 uses.
        var item = Assert.Single(UnpublishedMarkViolations([Witness("H1-list-item-unknown-mark.md.witness")], CoreLegend));
        Assert.Contains("list item mark token [NOT MET]", item, StringComparison.Ordinal);

        // Clause: the final token of an ATX heading.
        var heading = Assert.Single(UnpublishedMarkViolations([Witness("H1-heading-unknown-mark.md.witness")], CoreLegend));
        Assert.Contains("heading mark token [PENDING]", heading, StringComparison.Ordinal);

        // Clause: a heading mark written in backticks, which the heading branch has to unquote.
        var quoted = Assert.Single(UnpublishedMarkViolations([Witness("H1-heading-mark-in-backticks.md.witness")], CoreLegend));
        Assert.Contains("heading mark token [APPROVED]", quoted, StringComparison.Ordinal);

        // Clause: block-quote markers are stripped before a line is classified, so a quoted list
        // item, table row and heading are each still what they are.
        var quotedBlock = UnpublishedMarkViolations(
            [Witness("H1-marks-inside-a-block-quote.md.witness")], CoreLegend);
        Assert.Equal(3, quotedBlock.Count);
        Assert.Single(quotedBlock, static violation =>
            violation.Contains("list item mark token [APPROVED]", StringComparison.Ordinal));
        Assert.Single(quotedBlock, static violation =>
            violation.Contains("heading mark token [WAIVED]", StringComparison.Ordinal));
        Assert.Single(quotedBlock, static violation =>
            violation.Contains("table cell mark token [REJECTED]", StringComparison.Ordinal));

        // Clause: the legend itself, parsed independently of the body scan, in both directions.
        var legend = LegendViolations(Witness("H1-legend-does-not-publish-the-nine.md.witness"), CoreLegend);
        Assert.Equal(2, legend.Count);
        Assert.Single(legend, static violation =>
            violation.Contains("publishes [WAIVED]", StringComparison.Ordinal));
        Assert.Single(legend, static violation =>
            violation.Contains("does not publish [?]", StringComparison.Ordinal));

        // Clause: the legend scan reads a row that omits the leading pipe, so a tenth mark cannot
        // be published past the equality check by dropping one character.
        var legendRow = Assert.Single(
            LegendViolations(Witness("H1-legend-row-without-a-leading-pipe.md.witness"), CoreLegend));
        Assert.Contains("publishes [WAIVED]", legendRow, StringComparison.Ordinal);

        // Clause: the legend publishes each of the nine once.
        var twice = Assert.Single(
            LegendViolations(Witness("H1-legend-publishes-a-mark-twice.md.witness"), CoreLegend));
        Assert.Contains("publishes [MET] more than once", twice, StringComparison.Ordinal);

        // Clause: exactly one legend section. Section() returning its first match with no
        // uniqueness check let a decoy heading above the real one become the section under test.
        var twoLegends = Assert.Single(
            LegendViolations(Witness("H1-legend-section-appears-twice.md.witness"), CoreLegend));
        Assert.Contains("carries 2 'section 1 legend' headings", twoLegends, StringComparison.Ordinal);
    }

    /// <summary>
    /// One mark legend: the document that publishes it, the section it lives in, and the marks it
    /// must publish.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>There is more than one, and that is the point.</b> A mark is only readable against the
    /// legend a reader of THAT document would look up, and this component holds two document
    /// families with two vocabularies. The component's own review record publishes nine marks over
    /// evidence verdicts and review verdicts. A profile's status ledger publishes three - its
    /// evidence verdict over a milestone row - and says in its own words that the vocabulary is
    /// closed and has three members.
    /// </para>
    /// <para>
    /// Folding them into one set of twelve would be the obvious repair and it is the wrong one: it
    /// would admit <c>[FULL]</c> into the component's review record, where nothing defines it, and
    /// <c>[MET]</c> into a profile ledger whose own section says it has three marks. Each family
    /// is held to the legend that governs it, and a mark that is legal in one is a violation in
    /// the other.
    /// </para>
    /// </remarks>
    private sealed record MarkLegend(string Publisher, Regex Section, string Label, string[] Marks);

    /// <summary>The component's own legend: HUMAN_REVIEW.md section 1, nine marks.</summary>
    private static readonly MarkLegend CoreLegend = new(
        HumanReviewName,
        new Regex(@"^##\s+1\.\s", RegexOptions.Compiled),
        "section 1 legend",
        ["[MET]", "[PART]", "[UNMET]", "[N/A]", "[ ]", "[A]", "[C]", "[R]", "[?]"]);

    /// <summary>A profile family's legend: its status ledger's section 2, three marks.</summary>
    private static readonly MarkLegend ProfileLegend = new(
        "roadmap.status.md",
        new Regex(@"^##\s+2\.\s", RegexOptions.Compiled),
        "section 2 legend",
        ["[NONE]", "[PARTIAL]", "[FULL]"]);

    /// <summary>
    /// The legend that governs a document, decided by where the document lives.
    /// </summary>
    /// <remarks>
    /// By path and not by content, deliberately. Deciding from what a document contains would let
    /// a document choose its own vocabulary by using it, which is the check inverted.
    /// </remarks>
    private static MarkLegend LegendFor(string documentName) =>
        documentName.StartsWith("src/Broiler.VM.Profile.", StringComparison.Ordinal)
            ? ProfileLegend
            : CoreLegend;

    /// <summary>Every profile status ledger in the checkout, each of which publishes a legend.</summary>
    private static IEnumerable<ReviewDocument> ProfileLedgers => Corpus
        .Where(static document =>
            document.Name.StartsWith("src/Broiler.VM.Profile.", StringComparison.Ordinal) &&
            document.Name.EndsWith("/roadmap.status.md", StringComparison.Ordinal));

    /// <summary>
    /// A mark token is a bracketed run with no closing bracket and no line break inside it. No
    /// length cap: membership decides, not shape.
    /// </summary>
    private static readonly Regex MarkToken = new(@"^\[[^\]\r\n]*\]$", RegexOptions.Compiled);

    /// <summary>
    /// A list item led by a bracketed token, with or without surrounding backticks. The trailing
    /// lookahead is what keeps a markdown link out: <c>[text](url)</c> and <c>[text][ref]</c> are
    /// followed by <c>(</c> or <c>[</c> and are not marks.
    /// </summary>
    private static readonly Regex ListItemMark = new(
        @"^(?:[-*+]|\d+[.)])\s+(?<tick>`?)(?<token>\[[^\]\r\n]*\])\k<tick>(?=$|\s|[,.;:!?)])",
        RegexOptions.Compiled);

    /// <summary>Every mark in the corpus, each judged against the legend that governs its file.</summary>
    private static List<string> UnpublishedMarkViolations(IEnumerable<ReviewDocument> corpus) =>
        corpus.SelectMany(document => UnpublishedMarkViolations([document], LegendFor(document.Name)))
            .ToList();

    /// <summary>
    /// The same scan against one named legend, which is how a witness input is judged.
    /// </summary>
    /// <remarks>
    /// A witness sits under <c>witnesses/review/</c> and would resolve to the component's own
    /// legend by path whatever it is witnessing, so the legend is a parameter here. It is also
    /// what lets one witness be shown legal under one legend and a violation under the other,
    /// which is the clause that keeps the split from being a no-op.
    /// </remarks>
    private static List<string> UnpublishedMarkViolations(
        IEnumerable<ReviewDocument> corpus, MarkLegend legend)
    {
        var published = legend.Marks.ToHashSet(StringComparer.Ordinal);

        return corpus
            .SelectMany(static document => MarkTokens(document.Lines)
                .Select(mark => (document.Name, Mark: mark)))
            .Where(found => !published.Contains(found.Mark.Token))
            .Select(found =>
                $"{found.Name}:{found.Mark.Line} uses {found.Mark.Kind} mark token {found.Mark.Token}, " +
                $"which the {legend.Label} does not publish")
            .ToList();
    }

    private static IEnumerable<MarkOccurrence> MarkTokens(IEnumerable<SourceLine> lines)
    {
        foreach (var line in lines)
        {
            if (line.IsTableRow)
            {
                foreach (var cell in TableCells(line.Text))
                {
                    var token = Unquote(cell);

                    if (MarkToken.IsMatch(token))
                    {
                        yield return new MarkOccurrence("table cell", line.Number, token);
                    }
                }

                continue;
            }

            if (HashCount(line.Text) > 0)
            {
                var heading = line.Text.TrimStart('#').Trim().TrimEnd('#').Trim();
                var last = heading
                    .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                    .LastOrDefault();

                if (last is not null && MarkToken.IsMatch(Unquote(last)))
                {
                    yield return new MarkOccurrence("heading", line.Number, Unquote(last));
                }

                continue;
            }

            var listItem = ListItemMark.Match(line.Text);

            if (!listItem.Success)
            {
                continue;
            }

            var leading = listItem.Groups["token"].Value;

            // A GFM task-list checkbox is not a mark. HUMAN_REVIEW.md section 1 says so in prose:
            // section 9's four-state decision list is "written as ordinary markdown checkboxes"
            // and deliberately does not use this vocabulary. Only the three checkbox spellings are
            // exempt, so [APPROVED] leading a list item is still a mark and still a violation.
            if (listItem.Groups["tick"].Value.Length == 0 &&
                leading is "[ ]" or "[x]" or "[X]")
            {
                continue;
            }

            yield return new MarkOccurrence("list item", line.Number, leading);
        }
    }

    /// <summary>
    /// Reads the legend rows out of HUMAN_REVIEW.md section 1 independently of the body scan, so
    /// that a mark added to the legend is visible to the equality check. Sharing the body scanner
    /// is what made an earlier attempt's legend check unable to see a tenth mark.
    /// </summary>
    /// <summary>The header a legend table opens with. Only a table under it publishes marks.</summary>
    /// <remarks>
    /// <b>Only the legend TABLE publishes, and the section is not enough on its own.</b> An
    /// earlier revision took any table row in the legend section whose first cell was mark-shaped,
    /// which was true of the component's section 1 by accident - it contains nothing but legend
    /// tables - and false the moment a profile ledger arrived, whose section 2 carries the legend
    /// and the milestone table together. Under the old reading every <c>[NONE]</c> in the status
    /// table counted as a legend row, so a ledger with nine of them published <c>[NONE]</c> nine
    /// times. The header is what distinguishes a legend from a table that happens to be beside
    /// one, and rule H2 already draws exactly this distinction for the exclusion table.
    /// </remarks>
    private static readonly string[] LegendHeader = ["Mark", "Meaning"];

    private static List<string> LegendMarks(
        ReviewDocument document, MarkLegend legend, List<string> violations)
    {
        var section = Section(document, legend.Section, legend.Label, violations);
        var marks = new List<string>();
        var inLegendTable = false;

        foreach (var line in section)
        {
            if (!line.IsTableRow)
            {
                inLegendTable = false;
                continue;
            }

            var cells = TableCells(line.Text).Select(Unquote).ToArray();

            if (cells.Length == LegendHeader.Length &&
                cells.SequenceEqual(LegendHeader, StringComparer.OrdinalIgnoreCase))
            {
                inLegendTable = true;
                continue;
            }

            if (!inLegendTable)
            {
                continue;
            }

            var first = cells.FirstOrDefault() ?? string.Empty;

            // The delimiter row under the header is part of the table and publishes nothing.
            if (first.Length > 0 && first.Trim('-', ':', ' ').Length == 0)
            {
                continue;
            }

            if (MarkToken.IsMatch(first))
            {
                marks.Add(first);
            }
        }

        return marks;
    }

    /// <summary>
    /// A published legend held to the marks it must carry, in both directions and without
    /// repetition.
    /// </summary>
    private static List<string> LegendViolations(ReviewDocument document, MarkLegend legend)
    {
        var violations = new List<string>();
        var published = LegendMarks(document, legend, violations);

        violations.AddRange(published
            .Distinct(StringComparer.Ordinal)
            .Where(token => !legend.Marks.Contains(token, StringComparer.Ordinal))
            .Select(token =>
                $"{document.Name} legend publishes {token}, which is not one of the " +
                $"{legend.Marks.Length}"));

        violations.AddRange(legend.Marks
            .Where(token => !published.Contains(token, StringComparer.Ordinal))
            .Select(token => $"{document.Name} legend does not publish {token}"));

        violations.AddRange(published
            .GroupBy(static token => token, StringComparer.Ordinal)
            .Where(static group => group.Count() > 1)
            .Select(group => $"{document.Name} legend publishes {group.Key} more than once"));

        return violations;
    }

    private sealed record MarkOccurrence(string Kind, int Line, string Token);

    // =====================================================================================
    // H2 - every exclusion cited is defined
    // =====================================================================================

    /// <summary>
    /// H2. Every <c>EX-</c> identifier cited in a review document is defined by a row of the
    /// section 9 exclusion table of an evidence bundle, or by a bolded list item in that section.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Only the exclusion table defines, and only in section 9. A bundle also carries a gate
    /// table, an errata table, a negative-control table and a hash table, and an earlier attempt
    /// accepted any table row in a bundle whose first cell was an <c>EX-</c> identifier - so any
    /// of those tables could launder an undefined citation into a definition. Section 9 is the
    /// LAST section of a bundle, so "inside section 9" alone is not enough either: any subsection
    /// appended to the end of the file is inside it, and a worked example in a fenced code block
    /// would otherwise mint definitions for the identifiers it illustrates.
    /// </para>
    /// <para>
    /// The citation pattern accepts one digit as well as two, and does not require a word boundary
    /// in front of the <c>E</c>: <c>_EX-04_</c> is a citation an author writes, and a leading
    /// underscore is a word character, so <c>\bEX-\d+\b</c> could not see it at all. <c>EX-4</c>
    /// written for <c>EX-04</c> is the commonest way this citation goes wrong, and a
    /// two-or-more-digit pattern ignores it silently, which is worse than not checking at all.
    /// </para>
    /// </remarks>
    [Fact]
    public void H2_Every_Exclusion_Cited_Is_Defined()
    {
        AssertTheRegisterRowStatesItsLimits(
            "H2",
            "exclusion table",
            "fenced code block",
            "subsection",
            "a profile bundle is a different document shape");

        var defined = ExclusionDefinitions(EvidenceBundles);

        Assert.NotEmpty(defined);
        Assert.Empty(UndefinedCitationViolations(Corpus, defined));
        Assert.Empty(ExclusionSectionViolations(EvidenceBundles));

        // Clause: a citation with no definition anywhere is reported, with its file and its id.
        var undefined = Witness("H2-cited-exclusion-is-undefined.md.witness");
        var missing = Assert.Single(UndefinedCitationViolations([undefined], ExclusionDefinitions([undefined])));
        Assert.Contains("H2-cited-exclusion-is-undefined.md.witness", missing, StringComparison.Ordinal);
        Assert.Contains("EX-99", missing, StringComparison.Ordinal);

        // Clause: a one-digit citation is read, not skipped.
        var single = Witness("H2-single-digit-citation.md.witness");
        var shortForm = Assert.Single(UndefinedCitationViolations([single], ExclusionDefinitions([single])));
        Assert.Contains("EX-4,", shortForm, StringComparison.Ordinal);

        // Clause: an italicised citation is read. The underscore is a word character, so a
        // \b-anchored pattern does not merely mis-parse _EX-95_, it never sees it.
        var italic = Witness("H2-citation-inside-italics.md.witness");
        var emphasised = Assert.Single(UndefinedCitationViolations([italic], ExclusionDefinitions([italic])));
        Assert.Contains("EX-95,", emphasised, StringComparison.Ordinal);

        // Clause: only rows inside section 9 define. EX-77 sits in a gate table and is cited.
        var elsewhere = Witness("H2-definition-outside-the-exclusion-table.md.witness");
        var laundered = Assert.Single(UndefinedCitationViolations([elsewhere], ExclusionDefinitions([elsewhere])));
        Assert.Contains("EX-77", laundered, StringComparison.Ordinal);

        // Clause: inside section 9, only the EXCLUSION table defines. EX-98 sits in an errata
        // table whose header is not the exclusion table's, and is cited.
        var errata = Witness("H2-definition-in-another-section-9-table.md.witness");
        var corrected = Assert.Single(UndefinedCitationViolations([errata], ExclusionDefinitions([errata])));
        Assert.Contains("EX-98", corrected, StringComparison.Ordinal);

        // Clause: a subsection of section 9 does not define, however exclusion-shaped its table.
        // Section 9 is the last section of a bundle, so everything appended lands inside it.
        var appended = Witness("H2-definition-in-a-section-9-subsection.md.witness");
        var subsection = Assert.Single(UndefinedCitationViolations([appended], ExclusionDefinitions([appended])));
        Assert.Contains("EX-97", subsection, StringComparison.Ordinal);

        // Clause: a fenced code block does not define. A worked example showing how to add an
        // exclusion would otherwise mint the identifier it illustrates.
        var fenced = Witness("H2-definition-inside-a-code-fence.md.witness");
        var example = Assert.Single(UndefinedCitationViolations([fenced], ExclusionDefinitions([fenced])));
        Assert.Contains("EX-96", example, StringComparison.Ordinal);

        // Clause: the list-item form inside section 9 defines too. EX-61 is a list item and EX-62
        // a table row; only EX-63, which is defined nowhere, may be reported.
        var listed = Witness("H2-exclusion-defined-as-a-list-item.md.witness");
        var definitions = ExclusionDefinitions([listed]);
        Assert.Contains("EX-61", definitions);
        Assert.Contains("EX-62", definitions);
        var undefinedOnly = Assert.Single(UndefinedCitationViolations([listed], definitions));
        Assert.Contains("EX-63", undefinedOnly, StringComparison.Ordinal);

        // Clause: exactly one exclusion section per bundle.
        var twice = Assert.Single(ExclusionSectionViolations([Witness("H2-exclusion-section-appears-twice.md.witness")]));
        Assert.Contains("carries 2 'section 9 exclusions' headings", twice, StringComparison.Ordinal);
    }

    /// <summary>
    /// A cited exclusion identifier. There is deliberately no <c>\b</c> in front of the
    /// <c>E</c>: markdown emphasis wraps a citation in underscores, and an underscore is a word
    /// character, so the anchored form matched nothing at all on <c>_EX-04_</c>.
    /// </summary>
    private static readonly Regex ExclusionCitation =
        new(@"(?<![A-Za-z0-9])EX-\d+(?!\d)", RegexOptions.Compiled);

    private static readonly Regex ExclusionSection =
        new(@"^##\s+9\.\s*Exclusions\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex ExclusionIdentifier = new(@"^EX-\d+$", RegexOptions.Compiled);

    private static readonly Regex ExclusionDefinitionItem =
        new(@"^(?:[-*+]|\d+[.)])\s+\*\*(?<id>EX-\d+)\*\*", RegexOptions.Compiled);

    private static List<string> ExclusionSectionViolations(IEnumerable<ReviewDocument> bundles)
    {
        var violations = new List<string>();

        foreach (var bundle in bundles)
        {
            Section(bundle, ExclusionSection, "section 9 exclusions", violations);
        }

        return violations;
    }

    private static HashSet<string> ExclusionDefinitions(IEnumerable<ReviewDocument> bundles)
    {
        var defined = new HashSet<string>(StringComparer.Ordinal);

        foreach (var bundle in bundles)
        {
            var section = Section(bundle, ExclusionSection, "section 9 exclusions", []);
            var block = int.MinValue;
            var inExclusionTable = false;

            foreach (var line in section)
            {
                // Section 9 is the last section of a bundle, so its body runs to the end of the
                // file and every appended subsection is inside it. Definitions stop at the first
                // subheading, which is what keeps an appended errata or hash subsection out.
                if (HashCount(line.Text) > 0)
                {
                    break;
                }

                if (line.TableBlock >= 0)
                {
                    // The first line of a table is its header, and the header is what says
                    // whether this table is the exclusion table. A header defines nothing itself.
                    if (line.TableBlock != block)
                    {
                        block = line.TableBlock;
                        inExclusionTable = IsExclusionTableHeader(TableCells(line.Text));
                        continue;
                    }

                    if (!inExclusionTable)
                    {
                        continue;
                    }

                    var first = Unquote(TableCells(line.Text).FirstOrDefault() ?? string.Empty);

                    if (ExclusionIdentifier.IsMatch(first))
                    {
                        defined.Add(first);
                    }

                    continue;
                }

                block = -1;
                inExclusionTable = false;

                // A pipe-led line that no delimiter row binds into a table is not a row of the
                // exclusion table either.
                if (line.IsTableRow)
                {
                    continue;
                }

                var item = ExclusionDefinitionItem.Match(line.Text);

                if (item.Success)
                {
                    defined.Add(item.Groups["id"].Value);
                }
            }
        }

        return defined;
    }

    /// <summary>
    /// The exclusion table is the one whose header names an identifier column and an exclusion
    /// column. A bundle's errata, gate, negative-control and hash tables all fail this and so
    /// cannot launder a definition, which is the whole point of reading the header at all.
    /// </summary>
    private static bool IsExclusionTableHeader(IEnumerable<string> cells)
    {
        var header = cells.Select(Plain).ToArray();

        return header.Length >= 2 &&
            string.Equals(header[0], "ID", StringComparison.OrdinalIgnoreCase) &&
            header.Any(static cell => string.Equals(cell, "Exclusion", StringComparison.OrdinalIgnoreCase));
    }

    private static List<string> UndefinedCitationViolations(
        IEnumerable<ReviewDocument> corpus,
        IReadOnlySet<string> defined) =>
        corpus
            .SelectMany(static document => document.Lines
                .SelectMany(static line => ExclusionCitation.Matches(line.Text).Select(match => match.Value))
                .Distinct(StringComparer.Ordinal)
                .Select(id => (document.Name, Id: id)))
            .Where(cited => !defined.Contains(cited.Id))
            .Select(static cited =>
                $"{cited.Name} cites {cited.Id}, which no evidence bundle defines in its exclusion table")
            .ToList();

    // =====================================================================================
    // H3 - no review document points at a line, and the record's coverage is the tree's
    // =====================================================================================

    /// <summary>
    /// H3. No review document cites a source file by line number, anywhere; and the generated
    /// review record's coverage table names every covered file exactly once, names nothing that is
    /// not a covered file, and gives each one the figures the annotations give for it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>What this rule used to be, and why it is not that any more.</b> It held a hand-written
    /// review route of eight areas to a hand-written worksheet of numbered items, and the two to
    /// each other's counts. Both documents are gone. The worksheet cited source files by LINE
    /// NUMBER, and its first item cited a checked multiplication that the annotations had since
    /// turned into a parameter declaration - the rule checked identifiers, areas and counts, and
    /// never whether a citation meant anything. A reviewer now writes in one place, the
    /// <c>Broiler-Human</c> line on the declaration they read, and the record is generated from
    /// those lines.
    /// </para>
    /// <para>
    /// So the clause worth keeping is the one that was there and was too narrow: the line-number
    /// scan. It ran over the worksheet's <c>Read</c> rows alone, which was safe only while the
    /// worksheet was the only document that pointed anywhere. It now runs over every line of every
    /// review document, which is the mechanical form of the rule the owner stated: a review record
    /// does not carry pointers that rot.
    /// </para>
    /// <para>
    /// <b>And the clause that replaces the route.</b> The eight areas were a fixed enumeration
    /// precisely because deriving them from the document under test let an entire risk area be
    /// deleted from both tables at once. The coverage table has the same weakness and a better
    /// anchor: it is compared against <see cref="AssuranceSources.Files"/> and against the
    /// annotations, which are not the document. A file dropped from the record is a file the
    /// release decision cannot see, and that is the same defect as a deleted review area, reached
    /// through a generated document instead of a written one.
    /// </para>
    /// <para>
    /// <b>Exclusion EX-55 closes here.</b> It recorded that nothing outside two documents said how
    /// many items the review ought to have. The extent of the review is now the tree.
    /// </para>
    /// </remarks>
    [Fact]
    public void H3_No_Review_Document_Points_At_A_Line_And_The_Record_Covers_The_Tree()
    {
        AssertTheRegisterRowStatesItsLimits(
            "H3",
            "not derived from the document under test",
            "EX-65");

        // Clause: no review document cites a source line number. The whole corpus, every line -
        // the worksheet whose Read rows were the old scope no longer exists, and a pointer in a
        // bundle or in the ledger rots in exactly the same way.
        Assert.All(Corpus, static document => Assert.Empty(SourceLineCitations(document)));

        var cited = SourceLineCitations(Witness("H3-a-document-cites-a-source-line-number.md.witness"));

        Assert.Equal(2, cited.Count);
        Assert.Single(cited, static violation => violation.Contains(
            "`src/Broiler.VM.Binary/VmBoundedAllocator.cs` 34-68", StringComparison.Ordinal));
        Assert.Single(cited, static violation => violation.Contains(
            "`src/Broiler.VM.Binary/VmBoundedReader.cs:57`", StringComparison.Ordinal));
        Assert.All(cited, static violation => Assert.Contains(
            "a line number does not survive an edit - name the member instead",
            violation,
            StringComparison.Ordinal));

        // Clause: the coverage table is the tree. Every covered file, once, with true figures.
        Assert.Empty(CoverageViolations(HumanReview, AssuranceSources.Files, AssuranceScanner.Units));
        Assert.Empty(FileCountViolations(HumanReview, AssuranceSources.Files));

        // Non-vacuous: the table has a row for each of the tree's files, so a clean result is a
        // comparison and not a quantifier over nothing. The literal is the point of the assertion -
        // a file appearing in a product assembly fails here until someone decides whether it is
        // covered, and the number records that the decision was made.
        //
        // The workload programme added nineteen, each for a reason the number should carry: the
        // optional-surface names and the four files of the binary surface and its realm setup; the
        // dynamic surface's realm setup; the regular-expression matcher, which the front end needs
        // in order to refuse an invalid pattern where the literal is written and which therefore
        // lives in the format assembly; the keyed collections, their realm setup and their
        // iterators; the promise; Symbol as a primitive together with the realm setup that installs
        // the well-known ones; the suspended frame a generator is, with the realm setup for its
        // prototypes; the `Reflect` namespace; and the module record. Each is covered for the same
        // reason every other product file is, which is that it compiles into an assembly this
        // component builds.
        //
        // The sixteenth is the ASYNCHRONOUS half of the iteration protocol: the intrinsics an async
        // generator and a `for await` reach - `%AsyncIteratorPrototype%`,
        // `%AsyncGeneratorPrototype%`, `%AsyncGeneratorFunction%` and the wrapper that turns a
        // synchronous iterator into an asynchronous one. It is a file of its own for the reason the
        // synchronous generator's realm setup is: it is reached by walking up from a value rather
        // than from any global, and putting it in the global setup would have hidden that.
        //
        // The seventeenth is the global LEXICAL environment: the bindings a script-level `let`,
        // `const` or `class` makes, which are not properties of the global object and outlive the
        // script that declared them. It is a file of its own because the distinction it draws is
        // the entire reason it exists - a table beside the global object rather than a set of
        // properties with a flag on them.
        //
        // The last two are the `Proxy`: the exotic object whose thirteen internal methods are a
        // guest's to answer, and the realm setup that publishes the constructor and `revocable`.
        // They are two files because they are two subjects - one is an object's behaviour and the
        // other is a global's shape - and the first is the largest single file in the profile for
        // a reason that belongs to it rather than to this count: every trap carries the invariant
        // checks the language makes the proxy's answers pass before they leave it.
        // The hundred-and-twenty-second is the declared compilation stack, covered for the same
        // reason every product file is and for one of its own: it decides how much stack every
        // walk in the front end gets, so a review that did not read it would be a review of walks
        // whose budget it never saw.
        //
        // The WebAssembly profile's are fourteen. Four of them are the boundary the second profile
        // family came under review with: an assembly marker, an identity with its descriptor, a
        // verifier and an executor. Nine are its decoder - its own variable-length integer readers,
        // the format vocabulary, the type and opcode vocabularies, the strict UTF-8 rule, the
        // metering adapter, the diagnostic registry, the decoded module and the section loop. The
        // fourteenth is its validation pass, and it is a file of its own for the reason the two
        // phases are two passes: it walks the module the section loop produced rather than the bytes
        // that loop read, and a reader checking it against the specification's validation appendix
        // should not have to read a decoder to do it. They are covered on the same terms as every
        // other product file, because coverage follows the product partition rather than how much a
        // file does.
        //
        // THE NINE THAT JOINED THEM ARE THE NATIVE OUTPUT FORM, AND THEY ARE COUNTED HERE FOR A
        // REASON THIS ROW SHOULD STATE PLAINLY: they are the only files in the product that make
        // memory executable or write a byte of machine code, so a review record that did not cover
        // them would be a record that covered everything except the part a reader would most want
        // read. Three of them are the format's - the frame emitted code is called with, the numeric
        // manifest that makes a whole-artifact form possible, and the emitter seam both a compiler
        // and a verifier reach. Four more are the lowering's second exit: an encoder, a
        // calling-convention table, a static walk of one code unit and the emitter itself, once per
        // instruction set. The rest are the profile's: the one place that maps a page and arms it,
        // its two platform halves, the executor arm that calls into an armed one, and the probe the
        // calling-convention obligations are held by. Every one of them is covered on the same terms
        // as every other product file.
        //
        // TWO MORE JOINED THEM WITH THE TEMPLATE-CLOSURE SCAN, and they are in the format assembly
        // rather than beside either encoder because that is what makes the scan possible at all: a
        // closed table of the instruction templates the backends emit, and the pass that decodes an
        // emitted payload against it. A compiler and an executor must agree about what a payload is
        // and neither may depend on the other, so the enumeration both answer to is in the assembly
        // both already reference. They are covered on the same terms as every other product file,
        // and the record says of them what it says of the other nine: nothing here has been read by
        // a human.
        //
        // THREE MORE JOINED THEM WITH THE HOST SURFACE, and they are the seam through which a
        // composition puts host objects in a realm: the vocabulary an embedder holds values and
        // identities in, the realm object it reaches the guest through, and the exotic object whose
        // property lookup it completes. They are in the profile assembly rather than in a new one
        // because what they expose is the profile's own object model under another name, and an
        // assembly of their own would be an assembly whose whole content is a projection of the one
        // beside it. They are covered on the same terms as every other product file.
        //
        // FIVE MORE JOINED THEM WITH THE BASELINE NATIVE FORM OVER THE WIDE MANIFEST, and like the
        // native output form's nine they are files a reader would most want read, because they
        // are where emitted code is handed a frame, where it calls back into managed code, and
        // where the activation it runs for is kept. The format's is the frame and its layout
        // constants, JsBaselineFrame.cs, in the assembly both the emitter and the handlers
        // reference. The lowering's is the emitter that writes every unit of a wide artifact as
        // a handler call at every block head, JsX64BaselineEmitter.cs. The profile's three are the
        // activation and the step that checks it, JsActivation.cs; the table of entry points
        // native code calls, JsBaselineHandlers.cs; and the engine's half that enters emitted code
        // and maps its page, JsEngine.Baseline.cs. They are covered on the same terms as every other
        // product file, and nothing in them has been read by a human.
        //
        // THE HUNDRED-AND-SEVENTY-FIRST IS THE RUNTIME'S FUEL PRE-ADMISSION TABLE,
        // VmFuelPreAdmissions.cs, and it is counted here for the reason a reader would ask about
        // first: it is the one place that decides how much fuel a meter may admit without taking
        // the runtime's lock, so a review that did not read it would be a review of a budget it
        // never saw enforced. It is a file of its own rather than a region of the meter because its
        // subject is the whole runtime - which meters hold fuel at once, and what each of them is
        // holding - while the meter's subject is one operation's chain. It is covered on the same
        // terms as every other product file, and nothing in it has been read by a human.
        //
        // THE HUNDRED-AND-SEVENTY-SECOND IS THE BASELINE FORM'S BLOCK PARTITION AND UNIT LAYOUT,
        // JsBaselineBlocks.cs, and it is counted here because it is the one statement of which
        // instructions run alone, where a block step stops, and what an emitted unit's body is,
        // written for the emitter, the step and the scan to read rather than restate, so a review
        // that did not read it would be a review of three parties agreeing about something it never
        // saw. It is in the format assembly beside JsBaselineFrame.cs because the emitter
        // and the engine both reference that assembly and neither may reference the other. It is
        // covered on the same terms as every other product file, and nothing in it has been read by
        // a human.
        //
        // ELEVEN MORE JOINED THEM WITH THE BROILER.VM.PROFILE.MACHINECODE PROFILE AND COMPILER PIPELINE,
        // which decouples native machine code execution from the JavaScript profile into a first-class
        // VM profile (broiler.machinecode) and native compiler lowering pipeline. They are covered on
        // the same terms as every other product file, and nothing in them has been read by a human.
        //
        // TWO MORE JOINED THEM WITH THE ITERATOR GLOBAL AND ITS HELPERS, JsRealm.Iterator.cs and
        // JsRealm.IteratorHelpers.cs: the kind-specific iterator prototypes, the `Iterator`
        // constructor and `Iterator.from`, and the helper state machine every lazy helper and
        // `Iterator.concat` step through. They are partial files of the realm rather than regions of
        // the Symbol setup because the helpers are a surface of their own, and they are covered on
        // the same terms as every other product file; nothing in them has been read by a human.
        //
        // ONE MORE IS THE DISPOSAL STACKS, JsRealm.Disposal.cs (JSeal slices
        // F19-F20): DisposableStack, AsyncDisposableStack and the two iterator disposers. It is a
        // file of its own because the asynchronous unwinding is a continuation over the realm's
        // promise machinery, and a review of when a guest disposer runs should find it in one
        // place. It is covered on the same terms as every other product file, and nothing in it has
        // been read by a human.
        //
        // AND ARRAY.FROMASYNC, JsRealm.ArrayFromAsync.cs: the built-in
        // async function written as continuations over the realm's own Await, beside the other
        // per-intrinsic realm files. It is covered on the same terms as every other product file,
        // and nothing in it has been read by a human.
        //
        // TWO MORE JOINED THEM WITH THE INTERNAL STRUCTURED-CLONE CARRIER (decision JSD-0032, JSeal
        // cards I14 and I15): JsClone.cs, the carrier's data types and its refusal, and
        // JsRealm.Clone.cs, the serializer and deserializer. They are internal and nothing public
        // reaches them, which is a reason to read them rather than a reason not to: they walk every
        // object a guest hands them and copy its bytes. They are covered on the same terms as every
        // other product file, and nothing in them has been read by a human.
        //
        // AND THE EVAL SCOPE MAP, JsEvalMap.cs (JSeal V14, the proposed
        // and unsigned JSD-0026): what a verified artifact says each direct-eval site can see, and
        // the view an evaluated program's boundary record is entered with. It is the one table a
        // name inside evaluated code is resolved through, so a review that did not read it would be
        // a review of eval code's every free name. It is covered on the same terms as every other
        // product file, and nothing in it has been read by a human.
        //
        // AND THE INTERNAL BIGINT VALUE, JsBigInt.cs (JSeal B01, the proposed JSD-0033): the one
        // type a BigInt's magnitude is held in, with its width ceiling and the size its charges are
        // computed from. It is internal and behind a gate no shipped composition opens, and it is
        // covered on the same terms as every other product file; nothing in it has been read by a
        // human. (Amended 2026-09-21: the gate is gone since B05 below; the type stays internal and
        // is reached through the admitted surface.)
        //
        // AND THE BIGINT INTRINSIC, JsRealm.BigInt.cs (JSeal B05, JSD-0033 section 7): the `BigInt`
        // function, `asIntN`/`asUintN` and `BigInt.prototype`, built only when a composition admits
        // `broiler.javascript.bigint`, which the descriptor admitting every surface now does. It is
        // covered on the same terms as every other product file; nothing in it has been read by a
        // human.
        //
        // AND THE UNICODE TABLES (JSeal F07 U2, the proposed JSD-0031): three generated files -
        // JsUnicodeProperties.g.cs and JsUnicodeCaseFolding.g.cs in the format assembly,
        // JsUnicodeNormalization.g.cs in the profile - and the three hand-written files that read
        // them. The generated ones are written by UnicodeTableGenerator and held to it by rule N22;
        // each table member carries the per-unit EXEMPT line and each type an assessment the
        // generator emits. All six are covered on the same terms as every other product file, and
        // nothing in them has been read by a human.
        //
        // AND JsUnicodeLexical.cs (JSeal slice JSD-0031-later): the format assembly's public reading
        // of ID_Start, ID_Continue and WhiteSpace from those tables, which the tokenizer and the
        // matcher's group names share. Covered on the same terms; nothing in it has been read by a
        // human.
        //
        // AND THE FIVE OF STAGE JSV-0 OF THE VALUE FORM (the proposed JSD-0035, section 10): the word
        // layout, JsWord.cs, in the format assembly because a value-form emitter and the template scan
        // will read it beside the profile; and in the profile the per-instance handle table,
        // JsHandleTable.cs, the slab of words whose frames root it, JsValueSlab.cs, the codec between
        // the interpreter's value and a word, JsWordCodec.cs, and the stage's exit gate,
        // JsWordChecks.cs. They are counted for the reason the native output form's nine were: the
        // table is a second rooting mechanism for references, the thing JSD-0011 Row 2 refuses
        // everywhere else, so a record that did not cover it would cover everything but the part a
        // reader would most want read. No execution path reaches any of them yet. They are covered on
        // the same terms as every other product file, and nothing in them has been read by a human.
        //
        // AND THE FOUR OF STAGE JSV-1 (the proposed JSD-0035, section 10), which put the value form on
        // an execution path: the frame context its emitted code is entered with, JsValueFrame.cs, in
        // the format assembly beside the baseline frame, with the emitted-code header's form byte; and
        // in the profile the chain of pinned slabs a value-form instance's frames live in,
        // JsValueStack.cs, the helper table native code calls one helper per instruction through,
        // JsValueHelpers.cs - the second file rule X3 lets carry an unmanaged entry point - and the
        // decoding and encoding of each instruction's words around the interpreter's arm,
        // JsOperandReads.cs. They are covered on the same terms as every other product file, and
        // nothing in them has been read by a human.
        //
        // AND THE TWO OF STAGE JSV-2 (the proposed JSD-0035, section 10), which let the value form
        // run instructions no helper sees: the plan of a unit - its operand heights, scope depths,
        // resident bindings and inline decisions - and the layout the emitter and the template scan
        // both derive from it, JsValueLayout.cs, in the format assembly; and the emitter that writes
        // that layout's bytes, JsX64ValueEmitter.cs, in the compiler. Both are covered on the same
        // terms as every other product file, and nothing in them has been read by a human.
        //
        // AND THE SEVENTEEN OF MILESTONE UBC-1 of the universal bytecode programme, the whole of
        // Broiler.VM.Ubc: the container's format, reader and writer, the slot types and operand
        // shapes, the effect and target descriptors, the common family's one table, the primitive
        // table, the family table's schema, the diagnostic vocabulary and the refusal, the contracts a
        // family implements, the composition and descriptor factory, the generic registration - a file
        // of its own because it shares its name with the registration it derives from, and the record
        // addresses a unit by its file and its name - the verified program, the verifier walk, and the
        // assembly marker. The walk is a parser over untrusted bytes, which is
        // why the record should cover every file of it; nothing in them has been read by a human.
        //
        // AND THE TWO OF MILESTONE UBC-2, the whole of Broiler.VM.Emitter.Bytecode: the form and the
        // executor with its instance and continuation, and the dispatch loop with its frame and its
        // meter. Nothing in them has been read by a human.
        //
        // AND THE FIVE OF MILESTONE UBC-4's WEBASSEMBLY FAMILY, in the WebAssembly profile: the
        // family's instruction table, WasmFamilyTable.cs; the codec of its module definitions with the
        // position index and the meter adapter the hook reads them through, WasmFamilyData.cs; the
        // verifier hook, WasmFamilyVerifier.cs, which every artifact naming the profile reaches and
        // which is therefore a parser over untrusted bytes; the handlers, the null value plane and the
        // instance store, WasmFamily.cs; and the numeric arms moved out of the interpreter,
        // WasmReferenceNumerics.cs. They are covered on the same terms as every other product file,
        // and nothing in them has been read by a human.
        //
        // AND THE TWO OF MILESTONE UBC-4's TRANSLATOR, in the WebAssembly profile: the public front of
        // the translation with its answer and the meter the decoder and the validator charge under it,
        // WasmTranslator.cs, which reads an untrusted module and is therefore a parser over untrusted
        // bytes; and the lowering of a validated module into universal bytecode, WasmLowering.cs. They
        // are covered on the same terms as every other product file, and nothing in them has been read
        // by a human.
        //
        // AND MILESTONE UBC-4's RETIREMENT OF THE BARE-MODULE PATH TOOK FOUR AWAY AND ADDED ONE, in the
        // WebAssembly profile. The profile's own verifier, WebAssemblyVerifier.cs, its executor,
        // WebAssemblyExecutor.cs, the interpreter that executor ran, WasmInterpreter.cs, and the value
        // slot the interpreter ran over, WasmValue.cs, are deleted with the descriptor that named them,
        // because the composition roots translate first and the core verifies universal bytecode. The
        // store, WasmStore.cs, is WasmTable.cs now, because the table is all of it the family's instance
        // state kept. And the charge-and-poll pacing the family's instantiation charges its segments
        // through moved out of the deleted interpreter into a file of its own, WasmPacing.cs, which is
        // covered on the same terms as every other product file; nothing in it has been read by a human.
        //
        // AND THE PROFILE'S MEMORY ARMS, WasmReferenceMemory.cs, recovered from the retired interpreter
        // for UBC-4's clause 3: the load, store and memory.size arms obligation E2 compares with the
        // primitive table's region primitive, as the numeric arms are compared in
        // WasmReferenceNumerics.cs. Nothing executes through it, and it reads and writes a caller's
        // bytes at a guest-shaped address, which is a reason to read it. It is covered on the same terms
        // as every other product file, and nothing in it has been read by a human.
        //
        // AND THE JAVASCRIPT PROFILE'S Uint8Array CODECS, JsRealm.Base64.cs, from the parity roadmap's
        // JSP-7: the edition's base64 and hex members, which decode a guest's String into a guest's
        // buffer and are therefore a parser over untrusted text. It is covered on the same terms as
        // every other product file, and nothing in it has been read by a human.
        //
        // AND THE CASE CONVERSION (JSD-0027 slice N2, 2026-10-03): JsUnicodeCasing.g.cs, the fourth
        // file UnicodeTableGenerator writes and rule N22 holds - the full case mappings from
        // UnicodeData.txt and SpecialCasing.txt, and the Cased and Case_Ignorable ranges - and the
        // hand-written JsUnicodeCasing.cs that reads it for toUpperCase and toLowerCase. Both are
        // covered on the same terms as every other product file, and nothing in them has been read
        // by a human.
        //
        // AND THE JSON MODULE READING (phase F1, 2026-10-04, JSC-255): JsJsonModule.cs, which reads a
        // JSON module's text against the JSON grammar and writes the synthetic module that exports
        // it - a parser over a composition's file. It is covered on the same terms as every other
        // product file, and nothing in it has been read by a human.
        //
        // AND THE STACK (phase F3, 2026-10-04, JSD-0038): JsEngine.Stack.cs, the running frames'
        // sites, the capture an error's `stack` is made from and its rendering. It is covered on the
        // same terms as every other product file, and nothing in it has been read by a human.
        //
        // AND THE PROPERTIES OF STRINGS (phase F2, 2026-10-04): JsUnicodeStringProperties.g.cs, the fifth
        // file UnicodeTableGenerator writes and rule N22 holds, and the hand-written
        // JsUnicodeStringProperties.cs that reads it for the `v` flag's `\p{...}`. Both are covered on
        // the same terms as every other product file, and nothing in them has been read by a human.
        //
        // AND THE FINALIZATION SWEEP (phase F4, 2026-10-04, JSD-0029 D03-a): JsEngine.Finalization.cs, the
        // host-drained sweep, its eligibility seam and the registries it tracks. It is covered on the
        // same terms as every other product file, and nothing in it has been read by a human.
        //
        // AND THE REALMS (phase F5, 2026-10-04, JSD-0030 SR-1, SR-2 and SR-7): JsEngine.Realms.cs, the
        // running realm, GetFunctionRealm, the switch at a built-in of another realm and the realms a
        // guest creates. It is covered on the same terms as every other product file, and nothing in
        // it has been read by a human.
        //
        // AND THE SHADOWREALM (phase F5, 2026-10-04, JSD-0040): JsRealm.ShadowRealm.cs, the constructor
        // and its two methods, and JsEngine.ShadowRealm.cs, the evaluation, the wrapping boundary and
        // the import. Both are covered on the same terms as every other product file, and nothing in
        // them has been read by a human.
        //
        // AND SHARED MEMORY (phase F6, 2026-10-04, JSD-0041): JsShared.cs, the shared block, its
        // waiters and the atomic accesses; JsRealm.Shared.cs, SharedArrayBuffer and Atomics; and
        // JsEngine.Atomics.cs, the blocking wait and the asynchronous waiters a host drain settles.
        // All three are covered on the same terms as every other product file, and nothing in them
        // has been read by a human.
        //
        // AND INTL (phase F7, 2026-10-04, JSD-0043): in the profile, JsIntlTables.cs, the decoded
        // tables a composition hands over; JsLocaleTag.cs, the language tag's parse, canonicalization
        // and likely subtags; JsCollationData.cs and JsCollator.cs, the collation elements and their
        // comparison; JsRealm.Intl.cs, the Intl object and Intl.Collator; and JsComposition.cs, the
        // composition the descriptor is built from. In the format, JsIntlData.cs, the interface the
        // data is read through. And the new family assembly's two files: JsCldrData.cs, which hands
        // the tables over, and JsCldrTables.g.cs, which CldrTableGenerator writes and rule N28
        // holds. All nine are covered on the same terms as every other product file, and nothing in
        // them has been read by a human. (Noted 2026-11-04, at SJL-9.4: "JsLocaleTag.cs, the language
        // tag's parse, canonicalization and likely subtags" is deleted at its sub-area (a), as the
        // paragraph on the Intl area's cut-over below records; this one is kept as written.)
        // (Noted 2026-11-04, at SJL-17.4: "JsCollationData.cs and JsCollator.cs, the collation elements
        // and their comparison" are deleted, as the paragraph on the collation cut-over below records;
        // this one is kept as written.)
        //
        // AND NUMBER FORMATTING (phase F7, 2026-10-04, JSD-0044): JsDecimal.cs, the exact decimal and
        // its rounding; JsNumberData.cs, the decoded number data and the CLDR pattern reader;
        // JsPluralRule.cs, the plural rule evaluator; JsNumberFormatter.cs, the formatting itself; and
        // JsRealm.NumberFormat.cs, Intl.NumberFormat. All five are covered on the same terms as every
        // other product file, and nothing in them has been read by a human. (Noted 2026-11-03, at
        // SJL-9.4: the first four of them are deleted; the paragraph on the Intl area's cut-over below
        // records it, and this one is kept as written.)
        //
        // AND DATE FORMATTING (phase F7, 2026-10-04, JSD-0045): JsDateData.cs, the decoded calendar
        // data; JsDatePatternGenerator.cs, ICU's skeleton matching; JsDateIntervalFormat.cs, ICU's
        // range patterns; JsDateTimeFormatter.cs, the formatting itself; and JsRealm.DateTimeFormat.cs,
        // Intl.DateTimeFormat and Intl.supportedValuesOf. All five are covered on the same terms as
        // every other product file, and nothing in them has been read by a human. (Noted 2026-11-04, at
        // SJL-9.4: "JsDateData.cs", "JsDatePatternGenerator.cs", "JsDateIntervalFormat.cs" and
        // "JsDateTimeFormatter.cs" are deleted at its sub-area (d), and Intl.supportedValuesOf left
        // JsRealm.DateTimeFormat.cs for JsRealm.Intl.cs at its sub-area (a); the paragraphs on the Intl
        // area's cut-over below record it, and this one is kept as written.)
        //
        // AND THE LOCALE (phase F7, 2026-10-04, JSD-0046): JsLocaleInfo.cs, the week and script data;
        // and JsRealm.Locale.cs, Intl.Locale. Both are covered on the same terms as every other
        // product file, and nothing in them has been read by a human. (Noted 2026-11-04, at SJL-9.4:
        // "JsLocaleInfo.cs, the week and script data" is deleted at its sub-area (d), as the paragraph
        // on that sub-area below records; this one is kept as written.)
        //
        // AND PLURAL RULES (phase F7, 2026-10-04, JSD-0047): JsRealm.PluralRules.cs,
        // Intl.PluralRules over the number format's rounding. It is covered on the same terms as every
        // other product file, and nothing in it has been read by a human.
        //
        // AND LISTS (phase F7, 2026-10-04, JSD-0048): JsRealm.ListFormat.cs, Intl.ListFormat over
        // CLDR's list patterns. It is covered on the same terms as every other product file, and
        // nothing in it has been read by a human.
        //
        // AND RELATIVE TIMES (phase F7, 2026-10-04, JSD-0049): JsRealm.RelativeTimeFormat.cs,
        // Intl.RelativeTimeFormat over CLDR's relative time patterns. It is covered on the same terms
        // as every other product file, and nothing in it has been read by a human.
        //
        // AND SEGMENTATION (phase F7, 2026-10-04, JSD-0050): JsSegmenter.cs, the break data and UAX
        // #29's rules; and JsRealm.Segmenter.cs, Intl.Segmenter and its Segments and iterators. Both
        // are covered on the same terms as every other product file, and nothing in them has been read
        // by a human.
        //
        // AND DURATIONS (phase F7, 2026-10-05, JSD-0051): JsRealm.DurationFormat.cs,
        // Intl.DurationFormat over the number and list formats. It is covered on the same terms as
        // every other product file, and nothing in it has been read by a human.
        //
        // AND DISPLAY NAMES (phase F7, 2026-10-05, JSD-0052): JsRealm.DisplayNames.cs,
        // Intl.DisplayNames over CLDR's locale display names. It is covered on the same terms as every
        // other product file, and nothing in it has been read by a human.
        //
        // AND TIME ZONES (phase F8, 2026-10-05, JSD-0053): JsTimeZones.cs, the reader of the IANA Time
        // Zone Database's identifiers and offsets; and JsTzdbTables.g.cs, which TzdbTableGenerator
        // writes and rule N30 holds. Both are covered on the same terms as every other product file,
        // and nothing in them has been read by a human. (JsTimeZones.cs is deleted at SJL-8.5, below,
        // and TzdbTableGenerator is the time data home's since then.)
        //
        // AND TEMPORAL (phase F8 slice T1, 2026-10-05, JSD-0054): sixteen files. Eight are the
        // proposal's abstract operations, apart from any realm: JsTemporalCore.cs (records, units,
        // rounding, ISO date arithmetic and the string forms), JsTemporalParser.cs (the ISO 8601 and
        // RFC 9557 grammar), JsTemporalObjects.cs (the eight objects' internal slots),
        // JsTemporal.Options.cs, JsTemporal.Zones.cs, JsTemporal.Calendar.cs (the ISO 8601 and Gregorian
        // calendars), JsTemporal.Durations.cs (durations and rounding relative to a date) and
        // JsTemporal.Conversions.cs. Eight are partial files of the realm: JsRealm.Temporal.cs (the
        // namespace and what the types share) and one per type - Duration, Instant with Temporal.Now,
        // PlainDate, PlainTime, PlainDateTime, ZonedDateTime, and PlainYearMonth with PlainMonthDay in
        // one. All are covered on the same terms as every other product file, and nothing in them has
        // been read by a human.
        //
        // AND THE CLDR CALENDARS (phase F8 slice T3, 2026-10-05, JSD-0056): three files.
        // JsCalendars.cs, the arithmetic of the fifteen calendars beyond ISO 8601;
        // JsTemporal.CalendarNonIso.cs, the Intl era and month code proposal's calendar operations
        // over it; and JsCalendarTables.g.cs, which CalendarTableGenerator writes and rule N32 holds.
        // All are covered on the same terms as every other product file, and nothing in them has been
        // read by a human.
        //
        // AND THE TIME ZONES' NAMES (phase F8 slice T5, 2026-10-05, JSD-0058): JsZoneNames.cs, CLDR's
        // metazones and ICU's algorithms that name a zone by them. It is covered on the same terms as
        // every other product file, and nothing in it has been read by a human. (Noted 2026-11-04, at
        // SJL-9.4: "JsZoneNames.cs" is deleted at its sub-area (d), as the paragraph on that sub-area
        // below records; this one is kept as written.)
        // The compiler's nineteen additional partial files each require a coverage row too.
        // Eighteen further partials keep the engine's operations separate from its dispatch loop.
        //
        // AND THE UNICODE AREA'S CUT-OVER (SJL-7.4, JSD-0074 and JSD-0075) TOOK EIGHT AWAY AND ADDED SIX.
        // Format's JsUnicodeProperties, JsUnicodeCaseFolding and JsUnicodeStringProperties, each with its
        // generated half, and JsUnicodeLexical, and the profile's JsSegmenter.cs, are deleted: the owner's
        // packages implement them. Format's JsUnicodeTables.g.cs and the Intl assembly's, which the owner's
        // generator writes and rules N22 and N28 hold; Format's JsUnicodeData.cs, the provider of its
        // tables, and JsTextSegmentation.cs, the interface the profile reaches the Intl data's
        // segmentation through; the compiler's JsCompilerUnicode.cs; and the profile's JsUnicode.cs. All
        // six are covered on the same terms as every other product file, and nothing in them has been
        // read by a human. Then normalization and casing moved too, which took four more away - the
        // profile's JsUnicodeNormalization and JsUnicodeCasing, each with its generated half - and added
        // one, the profile's JsUnicodeTables.g.cs, covered on the same terms.
        //
        // AND THE TIME-ZONE AND CALENDAR AREA'S CUT-OVER (SJL-8.5, JSD-0076 and JSD-0077) TOOK ONE AWAY:
        // JsTimeZones.cs, whose decoder, lookup and zone rules the shared library's TimeZoneDatabase
        // implements; JsTemporal.Zones.cs, JsCalendars.cs and the formatter's files stay, and call it.
        // (Noted 2026-11-04, at SJL-9.4: of "JsTemporal.Zones.cs, JsCalendars.cs and the formatter's
        // files stay", JsCalendars.cs went at SJL-10.4 and the formatter's files at SJL-9.4's sub-area
        // (d), as the paragraphs below record; this one is kept as written.)
        //
        // AND THE TEMPORAL CORE'S CUT-OVER (SJL-10.4, JSD-0078 and JSD-0079) TOOK THREE AWAY:
        // JsTemporalCore.cs, whose records, limits, balancing, rounding, duration operations and string
        // forms the shared library's Broiler.ECMAScript.Temporal implements; JsTemporal.CalendarNonIso.cs
        // and JsCalendars.cs, whose calendars its TemporalCalendars implements. The realm files,
        // JsTemporalObjects.cs, JsTemporalParser.cs (the grammar's thin wrapper) and the adapters of
        // JsTemporal stay, and call it.
        //
        // AND THE WIDE LOWERING'S BINDER PASS (SJL-12.6 item 1, 2026-10-20, JSD-0080 decision D11) ADDED
        // TWO: the compiler's JsBinder.cs, the facts, and JsBinder.Walks.cs, the walks that compute them.
        // Both are covered on the same terms as every other product file, and nothing in them has been
        // read by a human.
        //
        // AND ITS EARLY ERRORS (SJL-12.6 item 2, 2026-10-21, JSD-0080 decision D12) ADDED ONE: the
        // compiler's JsBinder.EarlyErrors.cs, the language early errors the binder reports before the
        // lowering runs. It is covered on the same terms as every other product file, and nothing in it
        // has been read by a human.
        //
        // AND THE INTL AREA'S CUT-OVER, SUB-AREAS (B) AND (C) (SJL-9.4, 2026-11-03, JSD-0082 decision
        // D24), TOOK FOUR AWAY: JsDecimal.cs, JsNumberData.cs, JsPluralRule.cs and JsNumberFormatter.cs,
        // whose decimal, digit options, plural rules and number formatting the shared library's
        // Broiler.ECMAScript.Intl implements; JsRealm.NumberFormat.cs, JsRealm.PluralRules.cs and the
        // other realm files stay, and call it. The count read 330 before. (Sub-area (a) took
        // JsLocaleTag.cs away and added JsIntlDataSet.cs, which left the count as it was.)
        //
        // AND ITS SUB-AREA (D) (SJL-9.4, 2026-11-03, JSD-0082 decision D24) TOOK SIX AWAY: JsDateData.cs,
        // JsDatePatternGenerator.cs, JsDateIntervalFormat.cs, JsDateTimeFormatter.cs, JsZoneNames.cs and
        // JsLocaleInfo.cs, whose date data, pattern generator, interval formats, formatter, zone names and
        // display names the shared library's DateTimeFormat and DateTimeData implement;
        // JsRealm.DateTimeFormat.cs and JsIntlTables.cs stay, and call it. The count read 326 before.
        //
        // AND THE COLLATION CUT-OVER (SJL-17.4, 2026-11-04, JSD-0084 decision E11) TOOK TWO AWAY:
        // JsCollator.cs and JsCollationData.cs, whose comparison, decoder and element lookup the shared
        // library's UcaCollator and UcaCollationData implement; JsRealm.Intl.cs and JsIntlTables.cs stay,
        // and call them. The count read 320 before.
        //
        // AND THE WIDE PATH ON THE SHARED SYNTAX LIBRARY (SJL-13's step 1, 2026-11-09, JSD-0083 decisions D7,
        // D11, D15, D16, D18 and D20) TOOK ONE AWAY AND ADDED NINE: JsParser.cs, the wide parser, whose parse
        // the shared library's SyntaxParser makes; and the compiler's JsFrontend.cs, JsFrontendAdapter.cs and
        // its three parts, JsFrontendDiagnostics.cs and JsFrontendDiagnostics.Texts.cs, JsAdmissionWalk.cs and
        // JsRegularExpressionValidator.cs, which build its request, adapt its tree, map and render its
        // diagnostics, make the admission walk and validate its regular expressions. Each is covered on the
        // same terms as every other product file, and nothing in them has been read by a human. The count
        // read 318 before.
        //
        // AND THE TREE'S FACTS (SJL-13's step 2, 2026-11-14, JSD-0083 decisions D15 and D20) ADDED ONE:
        // JsTreeFacts.cs, the readings of the shared tree that step 1's adapter made, which the adapter calls and
        // the lowering will. It is covered on the same terms as every other product file, and nothing in it has
        // been read by a human. The count read 326 before.
        //
        // AND THE LOWERING ON THE SHARED TREE (SJL-13's step 2, 2026-11-14, JSD-0083 decisions D15 and D20) TOOK
        // FIVE AWAY: JsSyntax.cs, the tree the lowering read, and JsFrontendAdapter.cs and its three parts,
        // JsFrontendAdapter.Expressions.cs, JsFrontendAdapter.Functions.cs and JsFrontendAdapter.Modules.cs, the
        // adapter that built it from the shared library's; the lowering reads the library's tree itself, through
        // JsTreeFacts.cs, which stays. The count read 327 before.
        //
        // AND THE LOWERING ON THE SHARED MODEL (SJL-15.3's window 1, 2026-11-30, JSD-0088) ADDED ONE: the compiler's
        // JsModelView.cs, the lowering's view of the semantic model the parse built. It is covered on the same terms
        // as every other product file, and nothing in it has been read by a human. The count read 322 before.
        //
        // AND THE BINDER'S DELETION (SJL-15.3's window 1, 2026-11-30, JSD-0088) TOOK FOUR AWAY: the compiler's
        // JsBinder.cs, JsBinder.Walks.cs and JsBinder.EarlyErrors.cs, whose facts and early errors the shared model
        // answers, and JsCompiler.Walk.cs, the searches the binder computed its facts with. The count read 323 before.
        //
        // AND THE SLICE PATH'S OWN FRONT END'S DELETION (SJL-15.4's window 2, 2026-12-05, JSD-0088) TOOK THREE AWAY: the
        // compiler's SliceTokenizer.cs, SliceParser.cs and SliceSyntax.cs, the slice path's tokenizer, parser and tree,
        // whose place the shared library's parse and its tree take. The count read 319 before.
        //
        // AND THE BMC PIPELINE'S REPAIR (2026-12-28, JSC-338) ADDED TWO: the format assembly's JsArtifactReader.cs,
        // which reads back what the writer beside it writes, and the MachineCode profile's MachineCodePayloads.cs,
        // the completion and the fault its executor answers. Each is covered on the same terms as every other
        // product file, and nothing in them has been read by a human. The count read 316 before.
        //
        // AND THE UNIVERSAL BYTECODE'S X86-64 EMITTER AND JAVASCRIPT FAMILY (2026-12-28) ADDED TEN: the whole of
        // Broiler.VM.Emitter.X86 - the assembler, the unit emitter, the form with its verifier, and the runner that
        // enters emitted code; in Broiler.VM.Ubc the program reader of an ahead-of-time tool, and the contract
        // between an operation, a runner of emitted code and the loop both share; and in the JavaScript profile
        // the translation with its hook and handlers, the table of dispatch arms, the engine's half, and the typed
        // bodies. The emitter writes bytes a process executes, which is a reason to read it first. Nothing in the
        // ten has been read by a human. The count read 318 before.
        //
        // AND THE LAYOUTS, THE REMEMBERED LOOKUPS AND THE RUN OF THE FAMILY'S OWN INSTRUCTIONS (2026-12-28, JSC-340)
        // ADDED THREE, in the JavaScript profile: JsShape.cs, what objects built alike share; JsEngine.Remembered.cs,
        // which answers a property by the way an instruction went before, so that a change it does not notice is a
        // wrong answer; and JsEngine.Rows.cs, the loop an untyped universal body runs in with the guest calls it makes.
        // They are covered on the same terms as every other product file, and nothing in them has been read by a human.
        // The count read 328 before.
        //
        // AND ONE STEP FOR EVERY OPCODE (2026-12-28, JSC-341) TOOK ONE AWAY: the JavaScript profile's
        // JsUniversalSteps.cs, a table of one step an opcode, whose place one mode of the dispatch body takes. The
        // count read 331 before.
        //
        // AND WHAT EXECUTED THE INSTRUCTIONS (2026-12-28, stage NAT-0 of docs/native-execution.roadmap.md) ADDED
        // ONE: the universal bytecode's UbcInstructionCounts.cs, which every form counts in. The count read 330 before.
        //
        // AND THE NATIVE FORM OF AN ORDINARY JAVASCRIPT FUNCTION (2026-12-28, stage NAT-3 of the same roadmap) ADDED
        // FIVE: the contract's UbcCells.cs, the emitter's X86CellEmitter.cs, and the profile's JsCellLowering.cs,
        // JsCellRoutines.cs and JsEngine.Cells.cs. The count read 331 before.
        //
        // AND THE REST OF JAVASCRIPT IN THAT FORM (2026-12-28, stage NAT-4) ADDED TWO: the profile's JsEngine.Instructions.cs, what single
        // instructions do for both forms, and JsEngine.CellInstructions.cs, their routines. The count read 336 before.
        //
        // AND THE MEMORY GUEST SCOPES, FUNCTIONS AND FRAMES LIE IN (2026-12-29, stage NAT-6) ADDED FOUR: the emitter's X86CellFrames.cs, and the profile's
        // JsMemory.cs, JsMemory.Collector.cs and JsEngine.CellRun.cs. The count read 338 before.
        //
        // AND OBJECTS AND ARRAYS IN THAT MEMORY (2026-12-29, stage NAT-7) ADDED THREE: the emitter's X86CellFields.cs, and the profile's JsMemory.Laid.cs and
        // JsEngine.CellSites.cs. The count read 342 before.
        //
        // AND TEXTS AND THE LIBRARY'S FUNCTIONS IN IT (2026-12-29, stage NAT-8) ADDED TWO: the emitter's X86CellActs.cs and the profile's JsMemory.Texts.cs. The count read 345
        // before.
        //
        // AND WHAT A FORM HAS TO KNOW OF A UNIT FIRST (2026-12-30, stage NAT-9) ADDED ONE: the format's JsUnitLayout.cs, taken out of JsValueLayout.cs, so that the universal
        // form needs nothing of the value form's. The count read 347 before.
        //
        // AND SIXTEEN ARE GONE (2026-12-30, decision D6 of docs/native-execution.roadmap.md): the baseline form's
        // frame, partition, emitter, handlers and half of the engine, the value form's frame, word, layout,
        // emitter, helpers, slab, stack, handle table, codec and word checks, and the pipeline compiler nothing
        // but its own checks ran. The count read 348 before.
        //
        // AND THE ARM64 FORM (2026-12-30, stage NAT-11 of docs/native-execution.roadmap.md) ADDED SEVEN, all the
        // emitter's: UbcMachineForm.cs, what every machine-code form does alike; X86Marks.cs, what of an emission is no
        // instruction; and in Arm the reader of the emission's instructions, the renderer, the assembler it writes
        // with, the form, and the list of all forms. The renderer writes bytes a process executes, and a wrong rule in
        // it is a wrong answer. Nothing in the seven has been read by a human. The count read 332 before.
        //
        // AND A PATTERN'S OWN CODE (2026-12-30, stage NAT-10) ADDED FOUR: the contract's UbcPatterns.cs, the emitter's
        // X86PatternEmitter.cs and UbcX86Pattern.cs, and the profile's JsPattern.cs. The first emitter writes bytes a
        // process executes. Nothing in the four has been read by a human. The count read 339 before.
        //
        // AND THE THREAD AN INSTANCE KEEPS (2026-12-31, stage JSH-5 of the profile's hosting roadmap) ADDED ONE: the
        // profile's JsGuestThread.cs. It runs guest code for one invocation after another, and a body it ran in the
        // wrong context would be charged to somebody else. Nothing in it has been read by a human. The count read 343
        // before.
        //
        // AND WHAT THE NATIVE FORM'S SPEED TOOK (2026-12-31) ADDED TWO: the profile's JsMemory.Ways.cs, a table of what an
        // instruction's site has no room for, and the emitter's X86CellStretches.cs, which writes the second copy of a
        // stretch of arithmetic, for numbers in registers. Emitted code reads addresses out of the first, and the second
        // writes bytes a process executes. Nothing in the two has been read by a human. The count read 344 before.
        //
        // AND THE ZONE A COMPOSITION STATES (2027-01-01, JSD-0094) ADDED ONE: the profile's JsLocalTimeZone.cs, which
        // finds the zone's offset and name for Date, Intl and Temporal.Now. Nothing in it has been read by a human. The
        // count read 346 before.
        //
        // AND WHAT A MATCH LEAVES BEHIND (2027-01-01, JSD-0096) ADDED ONE: the profile's JsRealm.RegExp.Legacy.cs, the legacy
        // static properties of RegExp. Nothing in it has been read by a human. The count read 347 before.
        Assert.Equal(348, AssuranceSources.Files.Count);
        Assert.All(
            AssuranceSources.Files,
            static file => Assert.Contains(
                $"| `{file.RelativePath}` |", HumanReview.Text, StringComparison.Ordinal));

        // The rejecting directions are the real record with one thing altered, and each is asserted
        // by the CONTENT of the violation it expects. A stored copy of a generated artefact would be
        // a second copy of the thing under test, would go stale at every regeneration, and would be
        // repaired by regenerating it - the same reason rule J8's report clauses mutate rather than
        // store.
        var dropped = AssuranceSources.Files[0].RelativePath;

        var omitted = CoverageViolations(
            Doctored(HumanReview, $"| `{dropped}` |", "| `src/Broiler.VM.Elsewhere/Gone.cs` |"),
            AssuranceSources.Files,
            AssuranceScanner.Units);

        Assert.Single(omitted, violation => violation.Contains(
            $"does not name the covered file {dropped}", StringComparison.Ordinal));
        Assert.Single(omitted, static violation => violation.Contains(
            "names src/Broiler.VM.Elsewhere/Gone.cs, which is not a covered file",
            StringComparison.Ordinal));

        // Clause: a file named twice. One row duplicated is a row whose figures nobody can act on.
        var twice = CoverageViolations(
            Doctored(
                HumanReview,
                $"| `{dropped}` |",
                $"| `{dropped}` | 0 | 0 | 0 | 0 | Low | Low | 0/0 |\n| `{dropped}` |"),
            AssuranceSources.Files,
            AssuranceScanner.Units);

        Assert.Single(twice, violation => violation.Contains(
            $"names {dropped} 2 times", StringComparison.Ordinal));

        // Clause: a row whose figures are not the annotations'. This is the row a reader uses to
        // decide where to spend their time, and nothing else compares it with the tree.
        var relevant = AssuranceScanner.Units.Count(unit =>
            unit.IsRelevant &&
            string.Equals(unit.File.RelativePath, dropped, StringComparison.Ordinal));
        var total = AssuranceScanner.Units.Count(unit =>
            string.Equals(unit.File.RelativePath, dropped, StringComparison.Ordinal));

        var untrue = CoverageViolations(
            Doctored(
                HumanReview,
                $"| `{dropped}` | {total} | {relevant} |",
                $"| `{dropped}` | {total} | {relevant + 7} |"),
            AssuranceSources.Files,
            AssuranceScanner.Units);

        Assert.Single(untrue, violation => violation.Contains(
            $"gives {dropped} {relevant + 7} relevant units; the tree declares {relevant}",
            StringComparison.Ordinal));

        // Clause: exactly one coverage section. A decoy heading above the real one is how every
        // section-reading clause in this group was defeated at once, and a generated document is no
        // less readable from a decoy than a written one.
        var twoSections = CoverageViolations(
            Doctored(HumanReview, "## 6. Coverage By File", "## 6. Coverage By File\n\n## 6. Coverage By File"),
            AssuranceSources.Files,
            AssuranceScanner.Units);

        Assert.Single(twoSections, static violation => violation.Contains(
            "carries 2 'section 6 coverage' headings", StringComparison.Ordinal));

        // Clause: the summary's own file count agrees with the tree, so dropping a row and
        // correcting the count is not a way through.
        var miscounted = FileCountViolations(
            Doctored(
                HumanReview,
                $"| Files scanned | {AssuranceSources.Files.Count} |",
                "| Files scanned | 44 |"),
            AssuranceSources.Files);

        Assert.Single(miscounted, violation => violation.Contains(
            $"states 44 files scanned; the tree carries {AssuranceSources.Files.Count}",
            StringComparison.Ordinal));
    }

    private static readonly Regex CoverageSection = new(@"^##\s+6\.\s", RegexOptions.Compiled);

    private static readonly Regex FilesScannedRow =
        new(@"^\|\s*Files scanned\s*\|\s*(?<count>\d+)\s*\|", RegexOptions.Compiled);

    /// <summary>
    /// Every citation that pins a source file to a line number, anywhere in a review document.
    /// </summary>
    /// <remarks>
    /// A member name survives an edit and a line number does not. This is the one form of pointer
    /// this repository has already watched rot unnoticed, and the scan is the whole document
    /// because the document that carried them is gone and the next one will not be a worksheet.
    /// </remarks>
    private static List<string> SourceLineCitations(ReviewDocument document)
    {
        var violations = new List<string>();

        foreach (var line in document.Lines)
        {
            foreach (Match match in SourceLineCitation.Matches(line.Text))
            {
                violations.Add(
                    $"{document.Name} line {line.Number} cites {match.Value.Trim()}, and a line " +
                    "number does not survive an edit - name the member instead");
            }
        }

        return violations;
    }

    private static readonly Regex SourceLineCitation =
        new(@"`[^`]+\.cs`[ ]\d+(?:-\d+)?|`[^`]+\.cs:\d+`", RegexOptions.Compiled);

    /// <summary>One row of the record's coverage table, as the document states it.</summary>
    private sealed record CoverageRow(string Path, int Relevant, int Unverified);

    /// <summary>
    /// Every disagreement between the record's coverage table and the tree it describes.
    /// </summary>
    /// <remarks>
    /// The expectation is the covered file set and the annotations, and never the document: the
    /// eight review areas this replaced were a fixed enumeration for exactly that reason, because
    /// an expectation read from the document under test agrees with it whatever it says.
    /// </remarks>
    private static List<string> CoverageViolations(
        ReviewDocument document,
        IReadOnlyList<AssuranceSourceFile> files,
        IReadOnlyList<AssuranceUnit> units)
    {
        var violations = new List<string>();
        var covered = files.Select(static file => file.RelativePath).ToHashSet(StringComparer.Ordinal);
        var declared = new List<CoverageRow>();

        foreach (var line in Section(document, CoverageSection, "section 6 coverage", violations))
        {
            if (!line.IsTableRow || IsDelimiterRow(line.Text))
            {
                continue;
            }

            var cells = TableCells(line.Text).ToArray();

            if (cells.Length < 5)
            {
                continue;
            }

            var path = Unquote(cells[0]);

            if (!path.EndsWith(".cs", StringComparison.Ordinal))
            {
                continue;
            }

            declared.Add(new CoverageRow(path, ParseCount(cells[2]) ?? -1, ParseCount(cells[4]) ?? -1));
        }

        violations.AddRange(covered
            .Where(path => !declared.Any(row => string.Equals(row.Path, path, StringComparison.Ordinal)))
            .OrderBy(static path => path, StringComparer.Ordinal)
            .Select(path => $"{document.Name} section 6 does not name the covered file {path}"));

        foreach (var group in declared.GroupBy(static row => row.Path, StringComparer.Ordinal))
        {
            if (!covered.Contains(group.Key))
            {
                violations.Add($"{document.Name} section 6 names {group.Key}, which is not a covered file");

                continue;
            }

            if (group.Count() > 1)
            {
                violations.Add($"{document.Name} section 6 names {group.Key} {group.Count()} times");
            }
        }

        foreach (var row in declared.Where(row => covered.Contains(row.Path)))
        {
            var owned = units
                .Where(unit => string.Equals(unit.File.RelativePath, row.Path, StringComparison.Ordinal))
                .ToArray();

            var relevant = owned.Count(static unit => unit.IsRelevant);
            var unverified = owned.Count(static unit =>
                unit.IsRelevant && AssuranceStateMachine.BlocksRelease(unit.State));

            if (row.Relevant != relevant)
            {
                violations.Add(
                    $"{document.Name} section 6 gives {row.Path} {row.Relevant} relevant units; " +
                    $"the tree declares {relevant}");
            }

            if (row.Unverified != unverified)
            {
                violations.Add(
                    $"{document.Name} section 6 gives {row.Path} {row.Unverified} unverified units; " +
                    $"the tree declares {unverified}");
            }
        }

        return violations;
    }

    /// <summary>The record's own count of covered files, against the tree.</summary>
    private static List<string> FileCountViolations(
        ReviewDocument document,
        IReadOnlyList<AssuranceSourceFile> files)
    {
        var stated = document.Lines
            .Select(static line => FilesScannedRow.Match(line.Text))
            .Where(static match => match.Success)
            .Select(static match => int.Parse(match.Groups["count"].Value, CultureInfo.InvariantCulture))
            .ToArray();

        if (stated.Length != 1)
        {
            return
            [
                $"{document.Name} states {stated.Length} 'Files scanned' rows; exactly one is required",
            ];
        }

        return stated[0] == files.Count
            ? []
            : [$"{document.Name} states {stated[0]} files scanned; the tree carries {files.Count}"];
    }

    private static int? ParseCount(string cell) =>
        int.TryParse(Plain(cell), NumberStyles.None, CultureInfo.InvariantCulture, out var count)
            ? count
            : null;

    /// <summary>The same document with one substitution, for a rejecting direction.</summary>
    private static ReviewDocument Doctored(ReviewDocument document, string find, string replace) =>
        new(document.Name, document.Text.Replace(find, replace, StringComparison.Ordinal));

    // =====================================================================================
    // H4 - the record states no decision the annotations do not hold
    // =====================================================================================

    /// <summary>
    /// H4. The review record's status is the aggregate the annotations give, its stated figures are
    /// the annotations' figures, and every alias it names is one a <c>Broiler-Human</c> line in the
    /// product tree carries - with none of them left out.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The risk this answers is the one it always answered.</b> The record used to end in a
    /// four-state decision list and a four-field attestation, and the cheapest false approval was to
    /// tick <c>APPROVED</c> over unfilled fields - or to delete the signature line, which the rule
    /// could not see until its field set was fixed. There is no attestation now: a decision is the
    /// <c>Broiler-Human</c> line on a declaration, and the record is computed from those lines. The
    /// same false record is therefore reached differently - by a record that states a status the
    /// states do not give, or that names somebody no line in the tree names - and that is what this
    /// rule is now.
    /// </para>
    /// <para>
    /// <b>Both directions, and the second one matters as much.</b> An alias in the record that the
    /// tree does not carry is an invented reviewer. An alias in the tree that the record does not
    /// carry is a decision the release record cannot see, which is how a person's work disappears
    /// from the document that decides a publish. Neither is reported by rule J4, which reads human
    /// LINES and says nothing about a document.
    /// </para>
    /// <para>
    /// <b>What FILLED still does not mean.</b> An alias that reads plausibly and belongs to nobody
    /// is accepted here exactly as an invented name in the old attestation was: this rule holds the
    /// record to the tree, and nothing in this component holds the tree to a person. That is the
    /// same limit ADR 0001 named when it deferred this file to VM-6, and EX-60 records what a lane
    /// would have to do to close it.
    /// </para>
    /// </remarks>
    [Fact]
    public void H4_The_Record_States_No_Decision_The_Annotations_Do_Not_Hold()
    {
        AssertTheRegisterRowStatesItsLimits(
            "H4",
            "does not mean",
            "EX-60");

        // The clean direction over this checkout: whatever the human lines say, the record says the
        // same. The status word is derived rather than written out, because "the record says
        // PENDING" is a fact about this milestone and the first alias anybody records would make it
        // false - which is the shape of defect this whole change is repairing, so it must not be
        // reintroduced in the rule that guards against it.
        Assert.Empty(StatusViolations(HumanReview, AssuranceScanner.Units));
        Assert.Empty(AliasViolations(HumanReview, AssuranceScanner.Units));
        Assert.Contains(
            $"**Status: {AssuranceHumanReview.Status(AssuranceScanner.Units)}.**",
            HumanReview.Text,
            StringComparison.Ordinal);

        // Non-vacuous, and this is the whole of the rule's subject: a tree two people have read.
        // Nothing in this component is in that state, so the accepting direction has to be
        // synthesized - and a rule about a record of decisions that has only ever seen a record of
        // none is a rule nobody has watched work.
        var read = AssuranceProbe.Source(
            SourceWitness("J8-a-record-names-every-alias-in-the-tree.cs.witness"),
            "H4-a-tree-two-people-have-read.cs");

        var units = AssuranceScanner.Scan(read);
        var record = new ReviewDocument(
            HumanReviewName, AssuranceHumanReview.Render([read], units));

        Assert.Empty(StatusViolations(record, units));
        Assert.Empty(AliasViolations(record, units));
        Assert.Contains("| WITNESS-ONLY | 1 | 1 | 1 | 0 |", record.Text, StringComparison.Ordinal);
        Assert.Contains("| WITNESS-TWO | 1 | 1 | 0 | 1 |", record.Text, StringComparison.Ordinal);

        // Clause: a status the states do not give. This is the old ticked APPROVED box, reached
        // through the one line that now carries the decision.
        var overstated = StatusViolations(
            Doctored(record, "**Status: PARTIAL.**", "**Status: COMPLETE.**"), units);

        Assert.Single(overstated, static violation => violation.Contains(
            "records the decision COMPLETE; the annotations give PARTIAL", StringComparison.Ordinal));

        // Clause: a figure the annotations do not give, beside a status word that does.
        var miscounted = StatusViolations(
            Doctored(record, "Human-reviewed: 1 of 3", "Human-reviewed: 2 of 3"), units);

        Assert.Single(miscounted, static violation => violation.Contains(
            "states 2 units carrying a decision; the annotations give 1", StringComparison.Ordinal));

        // Clause: exactly one status line, so a decoy above the real one is not the line under test.
        var twoStatuses = StatusViolations(
            Doctored(record, "> **Status: PARTIAL.**", "> **Status: COMPLETE.** Human-reviewed: 3 of 3 relevant units.\n> **Status: PARTIAL.**"),
            units);

        Assert.Single(twoStatuses, static violation => violation.Contains(
            "states 2 status lines; exactly one is required", StringComparison.Ordinal));

        // Clause: an invented alias. Nobody in the tree is called this, and the record says they
        // read one unit.
        var invented = AliasViolations(
            Doctored(record, "| WITNESS-ONLY | 1 | 1 | 1 | 0 |", "| WITNESS-ONLY | 1 | 1 | 1 | 0 |\n| NOBODY | 1 | 1 | 1 | 0 |"),
            units);

        Assert.Single(invented, static violation => violation.Contains(
            "names the alias NOBODY, and no human line in the product tree carries it",
            StringComparison.Ordinal));

        // Clause: the other direction. An alias dropped from the record is a decision the release
        // record cannot see, and deleting a row is cheaper than inventing one.
        var lost = AliasViolations(
            Doctored(record, "| WITNESS-TWO | 1 | 1 | 0 | 1 |\n", string.Empty), units);

        Assert.Single(lost, static violation => violation.Contains(
            "does not name the alias WITNESS-TWO, which a human line in the product tree carries",
            StringComparison.Ordinal));

        // Clause: a row whose counts are not the lines' counts - the shape that keeps an alias in
        // the record while overstating what they read.
        var inflated = AliasViolations(
            Doctored(record, "| WITNESS-ONLY | 1 | 1 | 1 | 0 |", "| WITNESS-ONLY | 9 | 1 | 1 | 0 |"),
            units);

        Assert.Single(inflated, static violation => violation.Contains(
            "gives WITNESS-ONLY 9 units; the tree gives 1", StringComparison.Ordinal));

        // Clause: exactly one alias section.
        var twoSections = AliasViolations(
            Doctored(record, "## 5. Aliases In The Tree", "## 5. Aliases In The Tree\n\n## 5. Aliases In The Tree"),
            units);

        Assert.Single(twoSections, static violation => violation.Contains(
            "carries 2 'section 5 alias' headings", StringComparison.Ordinal));
    }

    private static readonly Regex AliasSection = new(@"^##\s+5\.\s", RegexOptions.Compiled);

    /// <summary>
    /// The record's headline: the status word and the two figures beside it. The block-quote marker
    /// is optional because the document reader strips it, and the corpus writes the line quoted.
    /// </summary>
    private static readonly Regex StatusLine = new(
        @"^(?:>\s*)?\*\*Status:\s*(?<status>[A-Z]+)\.\*\*\s*Human-reviewed:\s*(?<reviewed>\d+)\s+of\s+(?<relevant>\d+)\s+relevant units\b",
        RegexOptions.Compiled);

    /// <summary>
    /// Every disagreement between the record's headline and the states the annotations give.
    /// </summary>
    private static List<string> StatusViolations(
        ReviewDocument document,
        IReadOnlyList<AssuranceUnit> units)
    {
        var stated = document.Lines
            .Select(static line => StatusLine.Match(line.Text))
            .Where(static match => match.Success)
            .ToArray();

        if (stated.Length != 1)
        {
            return [$"{document.Name} states {stated.Length} status lines; exactly one is required"];
        }

        var violations = new List<string>();
        var relevant = units.Count(static unit => unit.IsRelevant);
        var reviewed = units.Count(static unit =>
            unit.IsRelevant && unit.State == AssuranceReviewState.Verified);

        var expected = reviewed == 0
            ? "PENDING"
            : reviewed < relevant ? "PARTIAL" : "COMPLETE";

        var recorded = stated[0].Groups["status"].Value;

        if (!string.Equals(recorded, expected, StringComparison.Ordinal))
        {
            violations.Add(
                $"{document.Name} records the decision {recorded}; the annotations give {expected}");
        }

        var statedReviewed = int.Parse(stated[0].Groups["reviewed"].Value, CultureInfo.InvariantCulture);
        var statedRelevant = int.Parse(stated[0].Groups["relevant"].Value, CultureInfo.InvariantCulture);

        if (statedReviewed != reviewed)
        {
            violations.Add(
                $"{document.Name} states {statedReviewed} units carrying a decision; the " +
                $"annotations give {reviewed}");
        }

        if (statedRelevant != relevant)
        {
            violations.Add(
                $"{document.Name} states {statedRelevant} relevant units; the tree declares {relevant}");
        }

        return violations;
    }

    /// <summary>
    /// Every disagreement between the aliases the record names and the aliases the human lines
    /// carry, in both directions and including the per-alias counts.
    /// </summary>
    private static List<string> AliasViolations(
        ReviewDocument document,
        IReadOnlyList<AssuranceUnit> units)
    {
        var violations = new List<string>();

        var inTree = units
            .Select(AssuranceHumanReview.AliasOn)
            .Where(static alias => alias is not null)
            .Select(static alias => alias!)
            .ToHashSet(StringComparer.Ordinal);

        var declared = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var line in Section(document, AliasSection, "section 5 alias", violations))
        {
            if (!line.IsTableRow || IsDelimiterRow(line.Text))
            {
                continue;
            }

            var cells = TableCells(line.Text).ToArray();

            if (cells.Length != 5)
            {
                continue;
            }

            var alias = Unquote(cells[0]);

            if (alias.Length == 0 ||
                string.Equals(alias, "Alias", StringComparison.Ordinal) ||
                ParseCount(cells[1]) is not { } stated)
            {
                continue;
            }

            declared[alias] = stated;
        }

        violations.AddRange(declared.Keys
            .Where(alias => !inTree.Contains(alias))
            .OrderBy(static alias => alias, StringComparer.Ordinal)
            .Select(alias =>
                $"{document.Name} section 5 names the alias {alias}, and no human line in the " +
                "product tree carries it"));

        violations.AddRange(inTree
            .Where(alias => !declared.ContainsKey(alias))
            .OrderBy(static alias => alias, StringComparer.Ordinal)
            .Select(alias =>
                $"{document.Name} section 5 does not name the alias {alias}, which a human line " +
                "in the product tree carries"));

        foreach (var (alias, stated) in declared.Where(entry => inTree.Contains(entry.Key)))
        {
            var carried = units.Count(unit => string.Equals(
                AssuranceHumanReview.AliasOn(unit), alias, StringComparison.Ordinal));

            if (stated != carried)
            {
                violations.Add(
                    $"{document.Name} section 5 gives {alias} {stated} units; the tree gives {carried}");
            }
        }

        return violations;
    }

    /// <summary>
    /// A source witness under <c>witnesses/assurance/</c>, read as text.
    /// </summary>
    /// <remarks>
    /// Group H's own witnesses are markdown fragments, because its rules read documents. This one
    /// rule reads a document against a TREE, so its input has to be a tree - and the tree it needs
    /// already exists as rule J8's alias witness. One input, two rules, exactly as A7 and A8 share
    /// one project file: the same synthesized tree violates neither rule and both rules need it to
    /// have anything to say.
    /// </remarks>
    private static string SourceWitness(string fileName)
    {
        var path = Path.Combine(
            ComponentGraph.Root, "src", "tests", "Broiler.VM.Architecture.Tests",
            "witnesses", "assurance", fileName);

        Assert.True(File.Exists(path), $"Missing witness input {path}.");

        return File.ReadAllText(path);
    }

    // =====================================================================================
    // H5 - quoted figures match the retained logs
    // =====================================================================================

    /// <summary>
    /// H5. Every headline figure a review document quotes in a recognised phrasing matches the
    /// value in the log the evidence bundle retains for it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each figure is bound to its own log. An earlier attempt tested set membership across both
    /// publish logs, so SWAPPING the two image sizes passed - which is the likeliest form of that
    /// error, since the two numbers sit two lines apart in one sentence.
    /// </para>
    /// <para>
    /// The four anti-deletion guards compare values. Two of them previously compared none, so
    /// deleting the real figures passed: the VM-0 bundle's historical <c>35 passed</c> kept the
    /// pattern alive on its own.
    /// </para>
    /// <para>
    /// The phrasing lists are the load-bearing part and are kept minimal and non-overlapping, one
    /// witness per entry. Every entry that another entry already subsumed was removed rather than
    /// left in place: an entry no witness can distinguish is an entry that can be deleted with the
    /// suite green, which is exactly the defect this group exists to prevent. What the lists do
    /// NOT recognise is not checked, and the register row says so rather than implying otherwise.
    /// </para>
    /// <para>
    /// <b>The limit, stated rather than glossed.</b> This rule checks document against log. It does
    /// not check log against checkout: a stale log and a stale document agree with each other, and
    /// nothing here re-runs the suite. The bundle's expiry clause and its recertification triggers
    /// are what cover that case. Exclusion EX-54 records it.
    /// </para>
    /// </remarks>
    [Fact]
    public void H5_Quoted_Figures_Match_The_Retained_Logs()
    {
        AssertTheRegisterRowStatesItsLimits(
            "H5",
            "in a recognised phrasing",
            "EX-54",
            "EX-56",
            "EX-81",
            "cannot source the retained figures");

        var current = Figures(CurrentBundle);

        Assert.NotEmpty(current.PerAssembly);
        Assert.NotNull(current.Architecture);
        Assert.NotNull(current.Behavioural);
        Assert.NotNull(current.NativeImageSize);
        Assert.NotNull(current.TrimmedImageSize);

        // H5 reads documents it can source figures FOR, and a profile family's are not among
        // them. The exclusion is asserted rather than assumed: the excluded set is non-empty, and
        // every member of it is a profile document, so it cannot quietly grow to cover a document
        // whose figures this rule could have checked.
        var sourced = Corpus.Where(HasARetainedFigureSource).ToArray();
        var unsourced = Corpus.Where(static document => !HasARetainedFigureSource(document)).ToArray();

        Assert.NotEmpty(sourced);
        Assert.NotEmpty(unsourced);
        Assert.All(unsourced, static document => Assert.StartsWith(
            ProfileDocumentPrefix, document.Name, StringComparison.Ordinal));

        Assert.Empty(sourced.SelectMany(static document => FigureViolations(document, AcceptableFigures(document))));
        Assert.Empty(RetainedFigureGuard(sourced, current));

        // Clause: a quoted suite total is compared against the per-assembly totals and their sum.
        var total = Assert.Single(FigureViolations(
            Witness("H5-suite-total-does-not-match-the-log.md.witness"), current));
        Assert.Contains("quotes a suite total of 222", total, StringComparison.Ordinal);

        // Clause, one per recognised suite-total phrasing. Each sentence is matched by exactly one
        // entry and carries its own number, so deleting any entry drops its violation. The first
        // is the phrasing HUMAN_REVIEW.md, both bundle READMEs and the ledger actually use.
        AssertRecognisedFigure("H5-suite-total-in-every-phrasing.md.witness", current, 4,
            "quotes a suite total of 901",
            "quotes a suite total of 902",
            "quotes a suite total of 903",
            "quotes a suite total of 904");

        // Clause: a quoted architecture/behavioural split is compared per assembly, so the two
        // halves cannot be exchanged for each other either.
        var split = Assert.Single(FigureViolations(
            Witness("H5-split-does-not-match-the-log.md.witness"), current));
        Assert.Contains("quotes a split of 90 architecture and 130 behavioural", split, StringComparison.Ordinal);

        // Clause: each half of the split is bound to the assembly its own Passed: line names, so
        // exchanging the two halves fails even though both numbers are in the log.
        var exchanged = Assert.Single(FigureViolations(
            Witness("H5-split-halves-are-exchanged.md.witness"), current));
        Assert.Contains("quotes a split of 131 architecture and 44 behavioural", exchanged, StringComparison.Ordinal);

        // Clause: the split written behavioural half first. The same false figure in the other
        // word order matched nothing at all, so Splits() returned empty and nothing was compared.
        var reversed = Assert.Single(FigureViolations(
            Witness("H5-split-written-behavioural-first.md.witness"), current));
        Assert.Contains("quotes a split of 131 architecture and 44 behavioural", reversed, StringComparison.Ordinal);

        // Clause: each image size is bound to the log that records it, so a swap fails twice.
        var swapped = FigureViolations(Witness("H5-image-sizes-are-swapped.md.witness"), current);
        Assert.Equal(2, swapped.Count);
        Assert.Single(swapped, static violation => violation.Contains(
            "quotes a Native AOT image size of 78256 bytes", StringComparison.Ordinal));
        Assert.Single(swapped, static violation => violation.Contains(
            "quotes a trimmed image size of 1565576 bytes", StringComparison.Ordinal));

        // Clause, one per recognised native-size phrasing.
        AssertRecognisedFigure("H5-native-image-size-in-every-phrasing.md.witness", current, 3,
            "quotes a Native AOT image size of 911111 bytes",
            "quotes a Native AOT image size of 922222 bytes",
            "quotes a Native AOT image size of 933333 bytes");

        // Clause, one per recognised trimmed-size phrasing.
        AssertRecognisedFigure("H5-trimmed-image-size-in-every-phrasing.md.witness", current, 3,
            "quotes a trimmed image size of 944444 bytes",
            "quotes a trimmed image size of 955555 bytes",
            "quotes a trimmed image size of 966666 bytes");

        // Clause: the corpus must still quote the suite total, comparing the value.
        var noTotal = Assert.Single(RetainedFigureGuard(
            [Witness("H5-corpus-omits-the-suite-total.md.witness")], current));
        Assert.Contains("no review document quotes the current suite total 318", noTotal, StringComparison.Ordinal);

        // Clause: the corpus must still quote the split, comparing the values.
        var noSplit = Assert.Single(RetainedFigureGuard(
            [Witness("H5-corpus-omits-the-split.md.witness")], current));
        Assert.Contains("split of 121 architecture and 197 behavioural", noSplit, StringComparison.Ordinal);

        // Clause: the corpus must still quote the Native AOT image size, comparing the value.
        var noNative = Assert.Single(RetainedFigureGuard(
            [Witness("H5-corpus-omits-the-native-image-size.md.witness")], current));
        Assert.Contains("Native AOT image size 1565576 bytes", noNative, StringComparison.Ordinal);

        // Clause: and the trimmed size, which had no guard at all - so nothing forced the corpus
        // to keep quoting it correctly, or at all, once it had been reworded.
        var noTrimmed = Assert.Single(RetainedFigureGuard(
            [Witness("H5-corpus-omits-the-trimmed-image-size.md.witness")], current));
        Assert.Contains("trimmed image size 78256 bytes", noTrimmed, StringComparison.Ordinal);
    }

    private static void AssertRecognisedFigure(
        string witness,
        LogFigures figures,
        int expected,
        params string[] quoted)
    {
        var violations = FigureViolations(Witness(witness), figures);

        Assert.Equal(expected, violations.Count);

        foreach (var phrase in quoted)
        {
            Assert.Single(violations, violation => violation.Contains(phrase, StringComparison.Ordinal));
        }
    }

    /// <summary>
    /// The figures a bundle's retained logs record. The architecture and behavioural totals are
    /// bound to the assembly each <c>Passed:</c> line names, so a document that exchanges the two
    /// halves of the split fails as surely as one that invents a number.
    /// </summary>
    private sealed record LogFigures(
        string Bundle,
        IReadOnlyList<int> PerAssembly,
        int Sum,
        int? Architecture,
        int? Behavioural,
        long? NativeImageSize,
        long? TrimmedImageSize,
        IReadOnlyList<long> OtherNativeImageSizes,
        IReadOnlyList<long> OtherTrimmedImageSizes);

    // These three are declared ahead of BundleFigures on purpose: static field initializers run in
    // textual order, and LoadBundleFigures reads all three while the type initializer is running.
    private static readonly Regex PassedPerAssembly = new(
        @"Passed:\s*(?<count>\d+).*?-\s*(?<assembly>[A-Za-z0-9_.]+\.dll)",
        RegexOptions.Compiled);

    private static readonly Regex NativeImageSizeInLog =
        new(@"native image size:\s*(?<size>[\d.,]+)\s*bytes", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex ImageSizeInLog =
        new(@"(?:^|\s)image size:\s*(?<size>[\d.,]+)\s*bytes", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    // The trimmed spelling, and only it. A composition log records both of its modes and the two
    // lines differ by one word, so a pattern that matched "image size:" anywhere would read an
    // AOT image as a trimmed one and admit the two figures into each other's set - which is the
    // exchange the swapped-sizes witness exists to catch.
    private static readonly Regex TrimmedOnlyImageSizeInLog =
        new(@"(?:^|\n)image size:\s*(?<size>[\d.,]+)\s*bytes", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static IReadOnlyDictionary<string, LogFigures> BundleFigures { get; } = LoadBundleFigures();

    private static LogFigures Figures(string bundle) =>
        BundleFigures.TryGetValue(bundle, out var figures)
            ? figures
            : throw new InvalidOperationException($"No evidence bundle named {bundle}.");

    /// <summary>
    /// A bundle README quotes its own retained logs, so it is compared against them; every other
    /// review document speaks for the current milestone and is compared against the current
    /// bundle's logs.
    /// </summary>
    private static LogFigures FiguresFor(ReviewDocument document)
    {
        var bundle = BundleReadme.Match(document.Name);

        return bundle.Success && BundleFigures.TryGetValue(bundle.Groups["bundle"].Value, out var own)
            ? own
            : Figures(CurrentBundle);
    }

    /// <summary>
    /// Every bundle a document may legitimately quote: the one it speaks for, plus every bundle
    /// whose README it links.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The status ledger is a dated history as well as a current-state record: update rule 1
    /// requires earlier evidence links and decisions to be preserved, so a superseded milestone's
    /// row goes on quoting the figures its own bundle retained. Comparing every line of it against
    /// the current bundle would make preserving that history a violation, which would be the rule
    /// pushing the document to delete exactly what the ledger's own rules require it to keep.
    /// </para>
    /// <para>
    /// The link is what makes it a citation rather than a loophole. A figure is admitted only from
    /// a bundle the document points a reader at, so a number from a bundle the document never
    /// mentions is still caught, and so is a number from no bundle at all.
    /// </para>
    /// <para>
    /// <b>The limit, stated rather than glossed.</b> Within a document that links several bundles
    /// this cannot tell which row a figure belongs to: a figure correct for VM-1 quoted in the row
    /// for VM-2 is admitted. Exclusion EX-81 records it. What is not weakened is the anti-deletion
    /// guard, which still compares the CURRENT bundle's values and so still fails if no document
    /// quotes them.
    /// </para>
    /// </remarks>
    /// <summary>Where a profile family's review documents live, as a path prefix.</summary>
    internal const string ProfileDocumentPrefix = "src/Broiler.VM.Profile.";

    /// <summary>
    /// Whether this rule can source the retained figures a document would be compared against.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>A profile family's documents cannot be, and saying so is better than comparing them
    /// against the wrong logs.</b> The figure loader reads a bundle's <c>test.log</c>,
    /// <c>publish-aot.log</c> and <c>publish-jit-and-trimmed.log</c> and parses a suite total out
    /// of an English "Passed:" line. A profile bundle is collected by a different script: its logs
    /// are <c>suite.log</c> and <c>publish-and-run.log</c>, and the totals in them are whatever
    /// the collecting machine's SDK printed, which on the machine that has collected every profile
    /// bundle so far is German. Nothing in the loader would match, so every profile bundle would
    /// resolve to an empty figure set.
    /// </para>
    /// <para>
    /// What made this worth an exclusion rather than a shrug is that the fallback is not
    /// harmless. A document the loader has no bundle for falls back to the CURRENT bundle's
    /// figures, so a profile bundle README would have been compared against the component's own
    /// logs - a comparison that passes today only because there is one suite and its totals are
    /// the same number in both, and that is a coincidence of the moment rather than a property.
    /// A rule that passes for a reason unrelated to what it checks is worse than one that says it
    /// does not reach a document.
    /// </para>
    /// <para>
    /// Decision JSD-0010 records the condition that closes it: a profile bundle is sourced when
    /// the loader reads that family's log names and parses a suite total without depending on the
    /// collecting machine's locale. Until then this is a stated limit and the assertion above
    /// keeps it from covering anything else.
    /// </para>
    /// </remarks>
    private static bool HasARetainedFigureSource(ReviewDocument document) =>
        !document.Name.StartsWith(ProfileDocumentPrefix, StringComparison.Ordinal);

    private static IReadOnlyList<LogFigures> AcceptableFigures(ReviewDocument document)
    {
        var primary = FiguresFor(document);
        var acceptable = new List<LogFigures> { primary };

        if (BundleReadme.IsMatch(document.Name))
        {
            // A bundle README speaks for one bundle and links no other as a source of figures.
            return acceptable;
        }

        foreach (var pair in BundleFigures)
        {
            if (!string.Equals(pair.Value.Bundle, primary.Bundle, StringComparison.Ordinal) &&
                document.Text.Contains($"evidence/{pair.Key}/README.md", StringComparison.Ordinal))
            {
                acceptable.Add(pair.Value);
            }
        }

        return acceptable;
    }

    private static IReadOnlyDictionary<string, LogFigures> LoadBundleFigures()
    {
        var evidence = Path.Combine(ComponentGraph.Root, "docs", "evidence");
        var figures = new Dictionary<string, LogFigures>(StringComparer.Ordinal);

        if (!Directory.Exists(evidence))
        {
            return figures;
        }

        foreach (var directory in Directory.EnumerateDirectories(evidence))
        {
            var bundle = Path.GetFileName(directory);
            var perAssembly = new List<int>();
            int? architecture = null;
            int? behavioural = null;

            var testLog = Path.Combine(directory, "test.log");

            if (File.Exists(testLog))
            {
                foreach (Match match in PassedPerAssembly.Matches(File.ReadAllText(testLog)))
                {
                    var count = int.Parse(match.Groups["count"].Value, CultureInfo.InvariantCulture);
                    perAssembly.Add(count);

                    if (match.Groups["assembly"].Value.Contains("Architecture.Tests", StringComparison.OrdinalIgnoreCase))
                    {
                        architecture = count;
                    }
                    else
                    {
                        behavioural = count;
                    }
                }
            }

            figures[bundle] = new LogFigures(
                Bundle: bundle,
                PerAssembly: perAssembly,
                Sum: perAssembly.Sum(),
                Architecture: architecture,
                Behavioural: behavioural,
                NativeImageSize: SizeFromLog(Path.Combine(directory, "publish-aot.log"), NativeImageSizeInLog),
                TrimmedImageSize: SizeFromLog(Path.Combine(directory, "publish-jit-and-trimmed.log"), ImageSizeInLog),

                // A bundle may publish more than one image. VM-3 publishes three - the fixtures
                // host and two composition roots - and a rule that knew only the first would call
                // a correctly quoted composition size a violation, which is the rule failing
                // rather than the document. Every size the bundle retained is admitted; the
                // anti-deletion guard still holds the corpus to the two PRIMARY figures, so
                // widening what is admitted does not weaken what must be quoted.
                OtherNativeImageSizes: SizesFromLogs(directory, "composition-*.log", NativeImageSizeInLog),
                OtherTrimmedImageSizes: SizesFromLogs(directory, "composition-*.log", TrimmedOnlyImageSizeInLog));
        }

        return figures;
    }

    /// <summary>
    /// Every distinct size the named logs record, in file order. Unlike
    /// <see cref="SizeFromLog"/> this does not refuse a log with several: a composition log
    /// deliberately records both of its modes, and the caller is asking which sizes the bundle
    /// retained rather than binding one figure to one log.
    /// </summary>
    private static IReadOnlyList<long> SizesFromLogs(string directory, string pattern, Regex expression)
    {
        if (!Directory.Exists(directory))
        {
            return [];
        }

        return Directory
            .EnumerateFiles(directory, pattern)
            .OrderBy(static path => path, StringComparer.Ordinal)
            .SelectMany(path => expression.Matches(File.ReadAllText(path))
                .Select(match => Grouped(match.Groups["size"].Value)))
            .Distinct()
            .ToArray();
    }

    private static long? SizeFromLog(string path, Regex pattern)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        var sizes = pattern
            .Matches(File.ReadAllText(path))
            .Select(match => Grouped(match.Groups["size"].Value))
            .Distinct()
            .ToArray();

        // More than one distinct size in a log the rule is about to bind a figure to would make
        // the binding meaningless, so it is refused rather than guessed at.
        return sizes.Length == 1 ? sizes[0] : null;
    }

    /// <summary>
    /// Reads a grouped byte figure. The collecting machine's locale groups digits with dots, so
    /// <c>1.279.488</c> and <c>1,279,488</c> are the same number written twice.
    /// </summary>
    private static long Grouped(string text) => long.Parse(
        text.Replace(".", string.Empty, StringComparison.Ordinal)
            .Replace(",", string.Empty, StringComparison.Ordinal),
        CultureInfo.InvariantCulture);

    // The recognised phrasings. A figure written some other way is not checked, which the register
    // row says in as many words rather than implying full coverage. Each entry is exercised by a
    // witness sentence that no OTHER entry matches, so no entry can be deleted silently; an entry
    // that could not be distinguished that way was subsumed into a broader one instead of being
    // kept as unwitnessed decoration.
    private static readonly Regex[] SuiteTotalPhrasings =
    [
        new(@"(?<n>\d[\d,]*)\s+(?:tests?\s+)?pass(?:ed|ing|es)?\s*,\s*\d+\s+fail\w*", RegexOptions.IgnoreCase),
        new(@"(?<n>\d[\d,]*)\s+passing\s+tests?\b", RegexOptions.IgnoreCase),
        new(@"(?<n>\d[\d,]*)\s+tests?\s+pass(?:ed|ing|es)?\b", RegexOptions.IgnoreCase),
        new(@"(?<n>\d[\d,]*)\s+tests?\s*,\s*\d+\s+(?:failures?|failed|failing)\b", RegexOptions.IgnoreCase),
    ];

    private static readonly Regex[] SplitPhrasings =
    [
        new(@"(?<a>\d[\d,]*)\s+architecture(?:\s+tests?)?\s*(?:,|and)\s*(?<b>\d[\d,]*)\s+behavioural(?:\s+tests?)?\b",
            RegexOptions.IgnoreCase),
        new(@"(?<b>\d[\d,]*)\s+behavioural(?:\s+tests?)?\s*(?:,|and)\s*(?<a>\d[\d,]*)\s+architecture(?:\s+tests?)?\b",
            RegexOptions.IgnoreCase),
    ];

    private static readonly Regex[] NativeSizePhrasings =
    [
        new(@"(?<size>\d[\d.,]*)\s*-\s*byte\s+(?:\S+\s+){0,3}?native\b", RegexOptions.IgnoreCase),
        new(@"\bnative(?:\s+aot)?\s+(?:\S+\s+){0,3}?(?:binary|image|executable)\b[^.|]{0,32}?(?<size>\d[\d.,]*)\s*bytes\b",
            RegexOptions.IgnoreCase),
        new(@"\b(?:native\s+aot|native|aot)\s+(?:\S+\s+){0,2}?size\b[^.|]{0,24}?(?<size>\d[\d.,]*)\s*bytes\b",
            RegexOptions.IgnoreCase),
    ];

    private static readonly Regex[] TrimmedSizePhrasings =
    [
        new(@"(?<size>\d[\d.,]*)\s*-\s*byte\s+(?:\S+\s+){0,3}?trimmed\b", RegexOptions.IgnoreCase),
        new(@"\btrimmed(?:\s+self-contained)?\s+(?:\S+\s+){0,3}?(?:binary|image|executable)\b[^.|]{0,32}?(?<size>\d[\d.,]*)\s*bytes\b",
            RegexOptions.IgnoreCase),
        new(@"\btrimmed\s+(?:\S+\s+){0,2}?size\b[^.|]{0,24}?(?<size>\d[\d.,]*)\s*bytes\b", RegexOptions.IgnoreCase),
    ];

    private static List<int> SuiteTotals(ReviewDocument document) =>
        Captures(document, SuiteTotalPhrasings, "n")
            .Select(static value => (int)Grouped(value))
            .ToList();

    private static List<(int Architecture, int Behavioural)> Splits(ReviewDocument document)
    {
        var splits = new List<(int, int)>();

        foreach (var line in LogicalLines(document.Lines))
        {
            foreach (var pattern in SplitPhrasings)
            {
                foreach (Match match in pattern.Matches(line))
                {
                    splits.Add(((int)Grouped(match.Groups["a"].Value), (int)Grouped(match.Groups["b"].Value)));
                }
            }
        }

        return splits;
    }

    private static List<long> NativeSizes(ReviewDocument document) =>
        Captures(document, NativeSizePhrasings, "size").Select(Grouped).ToList();

    private static List<long> TrimmedSizes(ReviewDocument document) =>
        Captures(document, TrimmedSizePhrasings, "size").Select(Grouped).ToList();

    private static List<string> Captures(ReviewDocument document, IEnumerable<Regex> patterns, string group)
    {
        var captured = new List<string>();

        foreach (var line in LogicalLines(document.Lines))
        {
            foreach (var pattern in patterns)
            {
                foreach (Match match in pattern.Matches(line))
                {
                    captured.Add(match.Groups[group].Value);
                }
            }
        }

        return captured;
    }

    /// <summary>
    /// The violations that survive every bundle the document may quote. A figure admitted by one
    /// acceptable bundle is admitted; a figure admitted by none is reported against the first,
    /// which is the bundle the document speaks for.
    /// </summary>
    private static List<string> FigureViolations(
        ReviewDocument document,
        IReadOnlyList<LogFigures> acceptable)
    {
        var reported = FigureViolations(document, acceptable[0]);

        for (var index = 1; index < acceptable.Count && reported.Count > 0; index++)
        {
            var alternative = FigureViolations(document, acceptable[index])
                .Select(Subject)
                .ToHashSet(StringComparer.Ordinal);

            reported = reported.Where(violation => alternative.Contains(Subject(violation))).ToList();
        }

        return reported;

        // The part of a violation that names WHICH figure it is about, so the same figure judged
        // against two bundles is recognised as one figure rather than two messages.
        static string Subject(string violation) => violation.Split(';')[0];
    }

    private static List<string> FigureViolations(ReviewDocument document, LogFigures figures)
    {
        var violations = new List<string>();
        var accepted = figures.PerAssembly.Append(figures.Sum).ToHashSet();

        foreach (var total in SuiteTotals(document).Distinct())
        {
            if (!accepted.Contains(total))
            {
                violations.Add(
                    $"{document.Name} quotes a suite total of {total}; docs/evidence/{figures.Bundle}/test.log " +
                    $"records {string.Join(" and ", figures.PerAssembly)} passed, {figures.Sum} in total");
            }
        }

        foreach (var split in Splits(document).Distinct())
        {
            if (split.Architecture != figures.Architecture || split.Behavioural != figures.Behavioural)
            {
                violations.Add(
                    $"{document.Name} quotes a split of {split.Architecture} architecture and " +
                    $"{split.Behavioural} behavioural tests; docs/evidence/{figures.Bundle}/test.log records " +
                    $"{Show(figures.Architecture)} and {Show(figures.Behavioural)}");
            }
        }

        foreach (var size in NativeSizes(document).Distinct())
        {
            if (size != figures.NativeImageSize && !figures.OtherNativeImageSizes.Contains(size))
            {
                violations.Add(
                    $"{document.Name} quotes a Native AOT image size of {size} bytes; " +
                    $"docs/evidence/{figures.Bundle}/publish-aot.log records {Show(figures.NativeImageSize)}");
            }
        }

        foreach (var size in TrimmedSizes(document).Distinct())
        {
            if (size != figures.TrimmedImageSize && !figures.OtherTrimmedImageSizes.Contains(size))
            {
                violations.Add(
                    $"{document.Name} quotes a trimmed image size of {size} bytes; " +
                    $"docs/evidence/{figures.Bundle}/publish-jit-and-trimmed.log records " +
                    $"{Show(figures.TrimmedImageSize)}");
            }
        }

        return violations;

        static string Show(long? value) =>
            value?.ToString(CultureInfo.InvariantCulture) ?? "no such figure";
    }

    /// <summary>
    /// The anti-deletion guard. Every one of the four compares a VALUE: a guard that only asks
    /// whether a pattern matched somewhere is satisfied by any surviving figure in the corpus,
    /// including a superseded bundle's.
    /// </summary>
    private static List<string> RetainedFigureGuard(IEnumerable<ReviewDocument> corpus, LogFigures figures)
    {
        var documents = corpus.ToArray();
        var violations = new List<string>();

        if (!documents.Any(document => SuiteTotals(document).Contains(figures.Sum)))
        {
            violations.Add($"no review document quotes the current suite total {figures.Sum}");
        }

        if (!documents.Any(document => Splits(document)
                .Any(split => split.Architecture == figures.Architecture &&
                    split.Behavioural == figures.Behavioural)))
        {
            violations.Add(
                $"no review document quotes the current split of {figures.Architecture} architecture " +
                $"and {figures.Behavioural} behavioural tests");
        }

        if (!documents.Any(document => NativeSizes(document)
                .Any(size => size == figures.NativeImageSize)))
        {
            violations.Add($"no review document quotes the current Native AOT image size {figures.NativeImageSize} bytes");
        }

        if (!documents.Any(document => TrimmedSizes(document)
                .Any(size => size == figures.TrimmedImageSize)))
        {
            violations.Add($"no review document quotes the current trimmed image size {figures.TrimmedImageSize} bytes");
        }

        return violations;
    }

    /// <summary>
    /// Joins a markdown paragraph's wrapped lines back into one line, so a figure and the words
    /// that qualify it are matchable even when the author's wrap put them on different lines.
    /// Table rows, headings and list items each stay a line of their own, which is what keeps one
    /// table row's figure from being read against the next row's words.
    /// </summary>
    private static string[] LogicalLines(IEnumerable<SourceLine> lines)
    {
        var joined = new List<string>();
        var current = new StringBuilder();

        foreach (var line in lines)
        {
            if (line.Text.Length == 0)
            {
                Flush();
                continue;
            }

            if (current.Length > 0 && StartsBlock(line))
            {
                Flush();
            }

            if (current.Length > 0)
            {
                current.Append(' ');
            }

            current.Append(line.Text);
        }

        Flush();

        return joined.ToArray();

        void Flush()
        {
            if (current.Length > 0)
            {
                joined.Add(current.ToString());
            }

            current.Clear();
        }
    }

    private static bool StartsBlock(SourceLine line) =>
        line.IsTableRow ||
        HashCount(line.Text) > 0 ||
        BlockStart.IsMatch(line.Text);

    private static readonly Regex BlockStart = new(@"^(?:[-*+]|\d+[.)])\s", RegexOptions.Compiled);

    // =====================================================================================
    // The register rows are held to the limits their rules depend on
    // =====================================================================================

    /// <summary>
    /// Nothing else in the suite reads a register row's prose. <c>RuleRegisterTests</c>
    /// deserializes id, owningAdr, status, activationMilestone and witness and nothing else, so
    /// the one field carrying the honest limits of a rule could be rewritten into an over-claim in
    /// a single edit with the suite green - and an over-claim is by definition a rule weaker than
    /// its own statement, the standing defect the register exists to prevent. Each group H rule
    /// therefore names the limits its own row must keep stating.
    /// </summary>
    private static void AssertTheRegisterRowStatesItsLimits(string id, params string[] required)
    {
        var prose = RegisterRowProse(id);

        foreach (var phrase in required)
        {
            Assert.True(
                prose.Contains(phrase, StringComparison.OrdinalIgnoreCase),
                $"The register row {id} no longer states the limit \"{phrase}\", so the row claims more " +
                "than the rule delivers.");
        }
    }

    private static string RegisterRowProse(string id)
    {
        var path = Path.Combine(
            ComponentGraph.Root, "src", "tests", "Broiler.VM.Architecture.Tests", "rules.register.json");

        using var register = JsonDocument.Parse(
            File.ReadAllText(path),
            new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip });

        foreach (var rule in register.RootElement.GetProperty("rules").EnumerateArray())
        {
            if (!string.Equals(rule.GetProperty("id").GetString(), id, StringComparison.Ordinal))
            {
                continue;
            }

            return string.Join(
                "\n",
                new[] { "statement", "evidence", "nonVacuousWhen" }
                    .Select(field => rule.TryGetProperty(field, out var value) ? value.GetString() ?? string.Empty : string.Empty));
        }

        throw new InvalidOperationException($"The register has no row {id}.");
    }

    // =====================================================================================
    // Shared markdown reading
    // =====================================================================================

    /// <summary>
    /// One line of a review document, read as markdown: block-quote markers stripped, fenced code
    /// dropped entirely, and table membership resolved.
    /// </summary>
    /// <param name="Number">The 1-based line number in the file, for the violation message.</param>
    /// <param name="Text">The line's content, trimmed and unquoted.</param>
    /// <param name="TableBlock">
    /// The index of the table this line belongs to, or -1. A line is in a table when a delimiter
    /// row binds it to one; the leading pipe is optional in GFM and a scan gated on it skipped a
    /// real row whole, which is how a tenth mark was published past the legend equality check.
    /// </param>
    private sealed record SourceLine(int Number, string Text, int TableBlock)
    {
        /// <summary>
        /// A line is read as a table row when a delimiter row binds it into a table, or when it
        /// opens with a pipe. The second half is what keeps a hand-written row outside a
        /// well-formed table from being skipped.
        /// </summary>
        public bool IsTableRow { get; } = TableBlock >= 0 || Text.StartsWith('|');
    }

    private static string[] SplitLines(string text) =>
        text.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .Split('\n');

    /// <summary>
    /// Reads a document into lines once. Fenced code is dropped, because an example in a fence is
    /// an illustration and not a claim - a worked example showing how to write an exclusion row
    /// would otherwise define the identifier it illustrates. Block-quote markers are stripped,
    /// because a quoted list item is still a list item and HUMAN_REVIEW.md opens with a quoted
    /// banner, so the quoted forms are the document's own idiom.
    /// </summary>
    private static IReadOnlyList<SourceLine> ReadLines(string text)
    {
        var raw = SplitLines(text);
        var content = new string[raw.Length];
        var fenced = new bool[raw.Length];
        var block = new int[raw.Length];
        string? open = null;

        for (var index = 0; index < raw.Length; index++)
        {
            var line = Unquoted(raw[index]);
            content[index] = line;
            block[index] = -1;

            var fence = FenceMarker(line);

            if (open is null)
            {
                if (fence is not null)
                {
                    open = fence;
                    fenced[index] = true;
                }

                continue;
            }

            fenced[index] = true;

            if (fence is not null && fence[0] == open[0] && fence.Length >= open.Length)
            {
                open = null;
            }
        }

        var blocks = 0;

        // Fenced lines are not excluded here, and deliberately so: they are dropped from the list
        // this returns, so a table found inside a fence reaches no caller, and a guard here would
        // be a clause no witness could distinguish from its absence - which is the kind of clause
        // that gets deleted in someone else's patch with the suite green.
        for (var index = 1; index < raw.Length; index++)
        {
            if (block[index] >= 0 || !IsDelimiterRow(content[index]))
            {
                continue;
            }

            var header = index - 1;

            if (content[header].Length == 0 ||
                HashCount(content[header]) > 0 || !content[header].Contains('|'))
            {
                continue;
            }

            block[header] = blocks;
            block[index] = blocks;

            for (var row = index + 1; row < raw.Length; row++)
            {
                if (content[row].Length == 0 ||
                    HashCount(content[row]) > 0 || !content[row].Contains('|'))
                {
                    break;
                }

                block[row] = blocks;
            }

            blocks++;
        }

        var lines = new List<SourceLine>(raw.Length);

        for (var index = 0; index < raw.Length; index++)
        {
            if (!fenced[index])
            {
                lines.Add(new SourceLine(index + 1, content[index], block[index]));
            }
        }

        return lines;
    }

    /// <summary>Strips any depth of block-quote marker, then trims.</summary>
    private static string Unquoted(string line)
    {
        var text = line.Trim();

        while (text.StartsWith('>'))
        {
            text = text[1..].TrimStart();
        }

        return text;
    }

    private static string? FenceMarker(string text)
    {
        foreach (var marker in new[] { '`', '~' })
        {
            var run = 0;

            while (run < text.Length && text[run] == marker)
            {
                run++;
            }

            if (run >= 3)
            {
                return text[..run];
            }
        }

        return null;
    }

    /// <summary>
    /// A GFM table's delimiter row: pipes, dashes, colons and space, with at least one of each of
    /// the first two. It is the delimiter row, not the leading pipe, that makes a table a table.
    /// </summary>
    private static bool IsDelimiterRow(string text) =>
        text.Contains('|') &&
        text.Contains('-') &&
        text.All(static character => character is '|' or '-' or ':' or ' ' or '\t');

    /// <summary>
    /// The body of the section whose heading matches, up to the next heading at the same level or
    /// above, together with how many headings matched at all. Subsections are part of their
    /// parent, which is why section 1's two legend tables are both read.
    /// </summary>
    /// <remarks>
    /// The count is the point. Returning the FIRST match and never asking whether it was the only
    /// one let a decoy heading inserted above the real one become the section under test: a full
    /// decoy route table hid an RA-8 row deleted from the real one, a decoy progress table hid a
    /// falsified total, and a decoy heading carrying a ticked PENDING box hid an APPROVED record
    /// with four unsigned attestation fields. Every caller reports a duplicate as a violation of
    /// its own rule.
    /// </remarks>
    private static IReadOnlyList<SourceLine> Section(
        ReviewDocument document,
        Regex heading,
        string label,
        List<string> violations)
    {
        var lines = document.Lines;
        var start = -1;
        var end = lines.Count;
        var level = 0;
        var matches = 0;

        for (var index = 0; index < lines.Count; index++)
        {
            var depth = HashCount(lines[index].Text);

            if (depth > 0 && heading.IsMatch(lines[index].Text))
            {
                matches++;

                if (start < 0)
                {
                    start = index + 1;
                    level = depth;
                    end = lines.Count;
                    continue;
                }
            }

            if (start >= 0 && end == lines.Count && index >= start && depth > 0 && depth <= level)
            {
                end = index;
            }
        }

        if (matches > 1)
        {
            violations.Add($"{document.Name} carries {matches} '{label}' headings; exactly one is required");
        }

        return start < 0 ? [] : lines.Skip(start).Take(end - start).ToArray();
    }

    private static int HashCount(string trimmed)
    {
        var hashes = 0;

        while (hashes < trimmed.Length && trimmed[hashes] == '#')
        {
            hashes++;
        }

        return hashes > 0 && hashes < trimmed.Length && char.IsWhiteSpace(trimmed[hashes]) ? hashes : 0;
    }

    /// <summary>
    /// The cells of a table row, accepting a row with or without the optional leading pipe and
    /// with or without the optional trailing pipe. GFM makes both optional; an earlier attempt
    /// required both, so a row written either shorter way was skipped whole.
    /// </summary>
    private static IEnumerable<string> TableCells(string row)
    {
        var body = row.Trim();

        if (body.StartsWith('|'))
        {
            body = body[1..];
        }

        if (body.EndsWith('|'))
        {
            body = body[..^1];
        }

        return body.Split('|').Select(static cell => cell.Trim());
    }

    private static string Unquote(string value)
    {
        var text = value.Trim();

        // Backticks and markdown emphasis are decoration, not part of the token. Stripping only
        // backticks left `**[APPROVED]**` outside both the body scan and the legend-equality
        // check, so a tenth mark could be published and used with the suite green. Bold is the
        // third decoration this corpus already uses, so it is decoration here too.
        var changed = true;

        while (changed && text.Length >= 2)
        {
            changed = false;

            if (text[0] == '`' && text[^1] == '`')
            {
                text = text[1..^1].Trim();
                changed = true;
                continue;
            }

            foreach (var wrapper in EmphasisWrappers)
            {
                if (text.Length >= 2 * wrapper.Length &&
                    text.StartsWith(wrapper, StringComparison.Ordinal) &&
                    text.EndsWith(wrapper, StringComparison.Ordinal))
                {
                    text = text[wrapper.Length..^wrapper.Length].Trim();
                    changed = true;
                    break;
                }
            }
        }

        return text;
    }

    private static readonly string[] EmphasisWrappers = ["**", "__", "*", "_"];

    /// <summary>Strips backticks and markdown emphasis, leaving the value itself.</summary>
    private static string Plain(string value) => Unquote(value).Trim('*', '_').Trim();
}
