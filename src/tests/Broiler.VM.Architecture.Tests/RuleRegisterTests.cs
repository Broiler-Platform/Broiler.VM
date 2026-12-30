using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Broiler.VM.Abstractions;

namespace Broiler.VM.Architecture.Tests;

/// <summary>
/// The register is itself under test. It is the artefact the ADRs, the evidence bundle and the
/// status ledger all quote when they say how much VM-0 proves, so nothing may drift between it,
/// the tests that run, and the witness inputs on disk.
/// </summary>
public sealed class RuleRegisterTests
{
    /// <summary>
    /// The register, loaded once. Internal because a rule whose subject is a document of its own -
    /// group L's baseline register, for one - has to hold its own row to what it proves, and
    /// reloading the file in each such test would give two readers of one file that could disagree.
    /// </summary>
    internal static readonly Register Loaded = Load();

    [Fact]
    public void Every_Registered_Rule_Has_A_Test_That_Asserts_It()
    {
        var asserted = typeof(RuleRegisterTests).Assembly
            .GetTypes()
            .SelectMany(static type => type.GetMethods())
            .Where(static method => method.GetCustomAttributes(typeof(FactAttribute), inherit: false).Length > 0)
            .Select(static method => method.Name)
            .ToArray();

        var missing = Loaded.Rules
            .Where(static rule => rule.Status != "Deferred")
            .Where(rule => !asserted.Any(name =>
                name.StartsWith(rule.Id + "_", StringComparison.Ordinal)))
            .Select(static rule => $"{rule.Id} is {rule.Status} but no test method asserts it")
            .ToArray();

        Assert.Empty(missing);
    }

    [Fact]
    public void Deferred_Rules_Are_Not_Asserted_And_Name_A_Later_Milestone()
    {
        // A Deferred or Vacuous row may not name an activation milestone at or before the
        // current one, and a rule whose activation milestone IS the current milestone must be
        // Active with a passing witness. ADR 0001 states this once; the register obeys it here.
        //
        // The current milestone is read from the register rather than written into this test.
        // Hardcoding it made the predicate silently weaker the moment the register advanced: a
        // row naming the NEW current milestone would have passed a check still looking for the
        // old one.
        var current = Loaded.Milestone;

        var violations = Loaded.Rules
            .Where(static rule => rule.Status is "Deferred" or "Vacuous")
            .Where(static rule => !rule.IsPermanent)
            .Where(rule => rule.ActivationMilestone is null ||
                string.CompareOrdinal(rule.ActivationMilestone, current) <= 0)
            .Select(rule => $"{rule.Id} is {rule.Status} but names activation milestone {rule.ActivationMilestone ?? "none"}, which is not later than {current}")
            .ToArray();

        Assert.Empty(violations);

        // The escape hatch, and the thing that stops it being one. A row may say it will NEVER
        // activate - VM-6 is the last milestone, so "name a later one" is not always answerable -
        // but only by carrying a reason in a field of its own. Prose in the statement would not do:
        // the check has to be able to see it, and a row that could satisfy this by being worded
        // carefully is a row that satisfies nothing.
        var unexplained = Loaded.Rules
            .Where(static rule => rule.IsPermanent)
            .Where(static rule => string.IsNullOrWhiteSpace(rule.PermanenceReason))
            .Select(static rule => $"{rule.Id} says it never activates and gives no reason")
            .ToArray();

        Assert.Empty(unexplained);

        // And the hatch is closed to Active rows. A rule that is asserted has activated, so
        // claiming permanence would be claiming both.
        var contradictory = Loaded.Rules
            .Where(static rule => rule.Status == "Active" && rule.IsPermanent)
            .Select(static rule => $"{rule.Id} is Active and also says it never activates")
            .ToArray();

        Assert.Empty(contradictory);

        var activeWithMilestone = Loaded.Rules
            .Where(static rule => rule.Status == "Active" && rule.ActivationMilestone is not null)
            .Where(static rule => !rule.IsPermanent)
            .Select(static rule => $"{rule.Id} is Active but still names an activation milestone")
            .ToArray();

        Assert.Empty(activeWithMilestone);
    }

    [Fact]
    public void Every_Active_Rule_Names_A_Witness_That_Resolves()
    {
        // Naming a witness is not enough - an earlier revision let a rule pass this check with a
        // prose prediction in the field. Every witness an Active rule names must resolve to a
        // file on disk or to a type in the test assembly.
        var types = typeof(RuleRegisterTests).Assembly
            .GetTypes()
            .Select(static type => type.Name)
            .ToHashSet(StringComparer.Ordinal);

        var unresolved = Loaded.Rules
            .Where(static rule => rule.Status == "Active")
            .SelectMany(rule => (rule.Witness ?? string.Empty)
                .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Select(part => (rule.Id, Witness: part)))
            .Where(named => !Resolves(named.Witness, types))
            .Select(static named => $"{named.Id} names an unresolvable witness: {named.Witness}")
            .ToArray();

        var absent = Loaded.Rules
            .Where(static rule => rule.Status == "Active")
            .Where(static rule => string.IsNullOrWhiteSpace(rule.Witness))
            .Select(static rule => $"{rule.Id} is Active with no witness")
            .ToArray();

        Assert.Empty(unresolved.Concat(absent));

        static bool Resolves(string witness, IReadOnlySet<string> types)
        {
            var path = Path.Combine(
                ComponentGraph.Root, "src", "tests", "Broiler.VM.Architecture.Tests",
                witness.Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(path))
            {
                return true;
            }

            // Otherwise it names a witness type compiled into the test assembly, written as
            // "TypeName in Broiler.VM.Architecture.Tests.dll" or "Outer.Nested in ...".
            var head = witness.Split(" in ")[0].Split('.')[^1].Trim();

            if (types.Contains(head))
            {
                return true;
            }

            // Or it names a whole assembly, which is the honest form for a rule whose witness is
            // what an assembly REFERENCES rather than a type it declares - B1's witness is that
            // the test assembly references xunit at all.
            var assembly = witness.Split(' ')[0].Trim();

            return assembly.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) &&
                File.Exists(Path.Combine(AppContext.BaseDirectory, assembly));
        }
    }

    [Fact]
    public void Every_Witness_Input_On_Disk_Is_Named_By_A_Rule()
    {
        // Every *.witness file under witnesses/, recursively. Globbing only *.csproj.witness in
        // the top directory left witnesses/adr/ and witnesses/review/ entirely unchecked, so an
        // orphaned documentation witness - one whose rule was deleted, renamed or never written -
        // sat on disk looking like evidence for a rule that no longer read it.
        //
        // The comparison is by whole path and not by containment. Asking whether some rule's
        // witness field CONTAINED the file name made every orphan whose name is a suffix of a
        // named witness invisible - unknown-mark.md.witness is a suffix of
        // H1-table-cell-unknown-mark.md.witness - and the realistic orphan is exactly that: a
        // witness renamed to carry its rule prefix, the register updated, and the old file left
        // behind. The same containment also let a rule name a path that resolves to nothing.
        var named = NamedWitnesses()
            .Select(static named => named.Witness)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var orphans = ComponentGraph.WitnessInputs
            .Select(WitnessPath)
            .Where(file => !named.Contains(file))
            .Select(static file => $"{file} is on disk and no rule names it")
            .ToArray();

        Assert.Empty(orphans);
    }

    /// <summary>
    /// A witness file named for a rule is evidence for THAT rule. The three checks either side of
    /// this one are all satisfied by a permutation of the truth: exchanging two rows' witness
    /// fields wholesale leaves every path resolving, every file named by some rule, and every
    /// count unchanged, so the register could record the attestation witnesses as the figure
    /// rule's evidence and nothing would disagree. The file-name prefix is the one part of a
    /// witness that says which rule it belongs to, so it is held to the row it sits in.
    /// </summary>
    /// <remarks>
    /// Only the rule that OWNS the prefix has to name the file. A second rule may name it as well,
    /// which is how A7 and A8 share one project-file witness: the same file violates both, and
    /// saying so twice is honest rather than duplicated.
    /// </remarks>
    [Fact]
    public void Every_Witness_Named_For_A_Rule_Is_Named_By_That_Rule()
    {
        var byRule = NamedWitnesses()
            .GroupBy(static named => named.Id, StringComparer.Ordinal)
            .ToDictionary(
                static group => group.Key,
                static group => group.Select(static named => named.Witness)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase),
                StringComparer.Ordinal);

        var ids = Loaded.Rules.Select(static rule => rule.Id).ToHashSet(StringComparer.Ordinal);

        var misfiled = ComponentGraph.WitnessInputs
            .Select(path => (Path: WitnessPath(path), Owner: RulePrefix(path)))
            .Where(witness => witness.Owner is not null)
            .Select(witness => (witness.Path, Owner: witness.Owner!))
            .Where(witness => !ids.Contains(witness.Owner) ||
                !byRule.TryGetValue(witness.Owner, out var named) ||
                !named.Contains(witness.Path))
            .Select(static witness =>
                $"{witness.Path} is named for rule {witness.Owner}, and rule {witness.Owner} does not name it")
            .ToArray();

        Assert.Empty(misfiled);
    }

    /// <summary>
    /// The rule a witness file is named for: the identifier its file name opens with, if it opens
    /// with one at all. Witness files that carry no rule prefix - the shared fixtures - are not
    /// bound to any row by this.
    /// </summary>
    private static string? RulePrefix(string path)
    {
        var match = WitnessRulePrefix.Match(Path.GetFileName(path));

        return match.Success ? match.Groups["id"].Value : null;
    }

    private static readonly Regex WitnessRulePrefix =
        new(@"^(?<id>[A-Z]{1,2}\d{1,2}[a-z]?)-", RegexOptions.Compiled);

    /// <summary>
    /// A row that says nothing about itself is not a register row. Nothing else in the suite reads
    /// <c>statement</c>, <c>evidence</c> or <c>nonVacuousWhen</c>, so a row could be emptied of the
    /// prose that carries its honest limits and stay green; the group H tests hold their own rows
    /// to the specific limits their rules depend on, and this holds every row to having them at
    /// all.
    /// </summary>
    [Fact]
    public void Every_Rule_Row_States_Itself()
    {
        var silent = Loaded.Rules
            .SelectMany(static rule => new[]
            {
                (rule.Id, Field: "statement", Value: rule.Statement),
                (rule.Id, Field: "evidence", Value: rule.Evidence),
                (rule.Id, Field: "nonVacuousWhen", Value: rule.NonVacuousWhen),
            })
            .Where(static field => string.IsNullOrWhiteSpace(field.Value))
            .Select(static field => $"{field.Id} has an empty {field.Field}")
            .ToArray();

        Assert.Empty(silent);
    }

    private static IEnumerable<(string Id, string Witness)> NamedWitnesses() =>
        Loaded.Rules
            .SelectMany(static rule => (rule.Witness ?? string.Empty)
                .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Select(part => (rule.Id, Witness: part)));

    private static string WitnessPath(string path) =>
        Path.GetRelativePath(
            Path.Combine(ComponentGraph.Root, "src", "tests", "Broiler.VM.Architecture.Tests"),
            path)
            .Replace('\\', '/');

    [Fact]
    public void The_Register_Agrees_With_The_Graph_Manifest_On_The_Contract_Version()
    {
        Assert.Equal(VmCoreContract.Version, Loaded.CoreContractVersion);
        Assert.Equal(VmCoreContract.Version, GraphManifest.CoreContractVersion);
    }

    /// <summary>
    /// The counts the evidence bundle and the ledger row quote. Asserting them here means the
    /// sentence "N rules await their subject" cannot go stale without a test failing.
    /// </summary>
    [Fact]
    public void The_Recorded_Status_Counts_Are_What_The_Evidence_Bundle_Claims()
    {
        var byStatus = Loaded.Rules
            .GroupBy(static rule => rule.Status, StringComparer.Ordinal)
            .ToDictionary(static group => group.Key, static group => group.Count(), StringComparer.Ordinal);

        // JS-0 mints group N - four rules over the JavaScript profile family's project graph -
        // and JS-3a adds six more: five over the published diagnostic registry and the position
        // encoding, and N10 over the family's own public-API baseline, which closes a clause JS-0
        // opened. JS-9 adds N11, which binds the answers the registry cannot reach: a resource
        // exhaustion carries no diagnostic code, so its dimension and scope are bound to a corpus
        // entry instead. None of the three milestones changes the other two counts: the one
        // Vacuous row is B3, which nothing in the graph can violate, and the one Deferred row
        // still awaits its own milestone. JS-3a adds N14 when the language-specification edition
        // is pinned: the pin is stated in three independently written places and the rule is what
        // makes their agreement mean something, and N15 when the conformance suite is pinned:
        // that suite is not in this tree, so its pin IS the artifact and nothing sits behind it.
        // The workload programme adds N18, which is the metadata test JSW-4's exit gate names: the
        // profile's regular expressions are its own matcher's rather than a translation onto the
        // platform's, and that is a state of the tree a later change can undo in one `using`
        // without any other test noticing.
        // WA-0 mints group W, which holds the WebAssembly profile family's own shape: W1 over its
        // reference set, whose sibling clause is the one no rule in group A or N can make because
        // both of those exempt a same-family sibling by design, and W2 over its own public-API
        // baseline, which follows N10's shape rather than widening it. Neither the Vacuous nor the
        // Deferred count moves: B3 is still the row nothing in the graph can violate, and E5 still
        // awaits a milestone that will not come.
        // VM-7's first next action adds three rows, and they are the enforcement for a hole that
        // predates the milestone: rule B5 forbade IL emit, dynamic loading and the
        // reflection-invocation members and reached no hand-written machine-code path, so a
        // composition that mapped a page executable passed every automated gate this component had
        // while tripping a stop condition it published. B5c reads the ImplMap table B5 cannot,
        // K5 holds the composition register's native-execution column to the images it describes,
        // and X1 - a new group letter, because write-exclusive-or-execute belongs to no profile
        // family - pins the arming path to one place and its protections to a closed set. Neither
        // the Vacuous nor the Deferred count moves again.
        // The host surface adds N20 and N21, and they are the two properties its argument rests on
        // that no call site shows. N20 forbids a static or thread-static holder of a surface or a
        // realm, because a realm reaching an embedder is what a composition's registration permits
        // and an ambient holder would put one composition's embedder within reach of another's
        // realm underneath the table that permits it. N21 holds every public member of the realm to
        // charging before it acts, because a crossing does not reach the core's capability binding
        // and therefore does not get the core's boundary charge - so a member added without one is
        // a member a guest drives for free while the ceiling that was supposed to bound it goes on
        // bounding the capability table. Neither the Vacuous nor the Deferred count moves.
        // The baseline native form over the wide manifest adds X2 and X3, in group X beside X1
        // because they are the rooting half of the property X1 is the mapping half of, and they
        // are the two claims decision JSD-0025's rooting argument makes that no call site shows.
        // X2 holds the frame handed to emitted code to carrying no reference, because the collector
        // does not scan an emitted frame and a reference parked in one is held where nothing roots
        // it. X3 pins where native code may enter managed code to the handler file, and the thread
        // slot a handler finds its activation through to one entering file that saves, sets and
        // restores it and, inside the activation, to the property's accessors and Step, which is what
        // keeps that slot an activation handle rather than the ambient holder N20 forbids. Neither
        // the Vacuous nor the Deferred count moves.
        // The per-block baseline steps add X4, in group X beside X2 and X3 because it holds what an
        // entry point runs once native code has entered managed code through one. A unit now calls a
        // handler only at a block head, and four properties rest on source no call site shows: each
        // wrapper routes by JsBaselineBlocks.RunsAlone, so an instruction that runs alone is never
        // under the block step's frame; Step still compares the cookie, the offset, its bound and the
        // opcode before it runs anything, although the template scan now makes those comparisons
        // unreachable from a verified payload, which leaves this rule their standing observation;
        // JsBaselineBlocks.Layout and JsNativeTemplate.Fixed are named in the product only by the scan
        // and the lowering, and JsBaselineBlocks.Lay, the walk Layout is made by, only by the scan and
        // inside Layout, which the argument that an execution-only image holds no code generator
        // rests on; and each slot, expected opcode and step's opcode is the one its wrapper is named
        // for, without which routing by name routes nothing. Because the wrappers and slots are read as
        // text, the names they are read by are held to the declarations they mean, and the table's static
        // constructor is read whole, so no write beside a slot assignment goes unread. Neither the Vacuous
        // nor the Deferred count moves. X4 IS GONE SINCE 2026-12-30, with the handlers, the step and the
        // partition it read: decision D6 of docs/native-execution.roadmap.md removed the baseline and the
        // value form, X2 and X3 are about the universal form's two structures and two files alone since, and
        // the Active count falls by one.
        // The Unicode tables add N22 and N23 (JSeal F07 U2, decision JSD-0031). N22 holds the
        // generated tables to what the generator writes from the pinned UCD archive, and the archive
        // to its pin - hashes, version headers, and the cross-check between the specification's
        // property tables and PropertyAliases.txt - because a few hundred kilobytes of numbers are
        // read by nobody and the mechanical statement is the only one worth having about them. N23
        // forbids the platform's normalizer in the profile's product source, as N18 forbids the
        // platform's regular expressions: its answer depends on the host's globalization mode, and
        // the one call that would silence normalize's refusal would leave every other test green.
        // Neither the Vacuous nor the Deferred count moves.
        // UBC-1 mints group U over the universal bytecode, Broiler.VM.Ubc, and adds four rows of the
        // five its roadmap names: U1 holds its reference set to the core's two sinks and its project to
        // unpackable and safe, U2 holds every identifier it exports to the banned vocabulary the UBC-0
        // scan read and forbids a static family row on its surface, U4 holds the common family's one
        // table to the concept's Appendix A and forbids a second statement of a common row anywhere a
        // project that references the assembly could write one, and U9 freezes its public surface in its
        // own baseline. The fifth, U8, holds the diagnostic registry and was minted with it, in a later
        // change: the registry against the code vocabulary, against the one reason every emission in the
        // source carries, and against the corpus entry that reaches each row. All five are Active from the
        // moment they are minted, because what they are about exists; neither the Vacuous nor the
        // Deferred count moves.
        // UBC-4 takes decision UBC-D-5 early and turns U1's packability clause round: the project must
        // now carry the literal IsPackable true, still with no PackageId, and its witnesses are renamed
        // from packable to not-packable. No row is added or removed, and no count moves.
        // WA-3's registry adds W3 to group W, and it is U8's shape over a profile whose codes travel on
        // three carriers: the WebAssembly profile's published diagnostic registry, held in both
        // directions to its enumeration, to the source that emits each code with its one reason and in
        // the passes the row names, to the corpus and the execution checks that reach each row or to
        // the rule's own list of the rows nothing reaches, and to the corpus manifest its revision
        // dates. It is Active from the moment it is minted, because what it is about exists; neither the
        // Vacuous nor the Deferred count moves.
        // WA-2's scan adds W4: the profile names none of the core's canonical variable-length readers,
        // which refuse the padded encodings the format admits, and compares a declared count with its
        // ceiling only in the two members the rule lists. Active when minted; no other count moves.
        // WA-5's scan adds W5: nothing reachable from the profile's verified state, the module
        // definitions the family hook answers with, is mutable - every stored member readonly and
        // holding an immutable type. Active when minted; no other count moves.
        // WA-5's step-kind clause adds W6: no source of the profile names the execution step, and
        // none names a core outcome category but the translator, which names only the four a
        // verification answers. Active when minted; no other count moves.
        // WA-4's ingestion-path scan adds W7: rule N13's six clauses held over the WebAssembly harness
        // root and the specification's scripts, and a seventh refusing a harness file linked into
        // another project. Active when minted; no other count moves.
        // The parity roadmap's JSP-1 adds N24 beside N17: no Markdown document of the JavaScript
        // profile calls a global absent that the realm publishes, in a block, a clause or a bullet
        // under an absent heading, with text kept as written marked and dated. Active when minted;
        // no other count moves.
        // Decision JSD-0029's recommendation adds N25 ahead of its cleanup model: no type of the
        // JavaScript profile declares a finalizer, so no guest-reachable work can run on the
        // collector's thread. Active when minted; no other count moves.
        // Decision JSD-0030's slice SR-2 adds N26 when an engine starts holding several realms: no
        // profile code stores a realm outside the realm model's own members, and none reads the
        // engine's first realm where a frame may be running. Active when minted; no other count moves.
        // Phase F7's first slice adds N27 beside N22: the archived CLDR files are the ones their pin
        // describes, by hash and by stated release, and the pin names every file beside it. Active
        // when minted; no other count moves.
        // Phase F7's second slice adds N28 beside N27: the Intl data's generated tables are what the
        // generator writes from the two pinned archives, under a provisional size bound, with the
        // CLDR licence in the notices. Active when minted; no other count moves.
        // Phase F9's first slice adds N33, rule L1's shape over the JavaScript profile's own
        // baseline register: the register and the measurement logs of the bundle it names agree in
        // both directions, on both arms (decision JSD-0059). Active when minted; no other count moves.
        // Phase F9's second slice adds N34, N35 and N36 over the drafted support table (decision
        // JSD-0060): N34 holds every cell release gate 1 names to where the checkout declares it, the
        // amendment section to roadmap section 18 in both directions and every evidenced row to a rule
        // or a retained file; N35 is JS-10's scan of the extraction-gate state for a verdict or another
        // profile's identifier; N36 holds the suppression inventory to a scan of the family's sources.
        // All three Active when minted; no other count moves.
        // Phase F9's third slice adds N37, release gate 8's baseline of its own: the JavaScript
        // family's package baseline against the packable projects and their references, and against
        // the candidate pack's retained metadata, in both directions, with no foreign dependency and a
        // consumer transcript that restored, rolled back and forward, and refused what only upstream
        // holds (decision JSD-0061). Active when minted; no other count moves.
        // Phase F9's fourth slice adds N38, the release gate that refuses: gates 1 to 13 read from
        // the checkout, every blocker named by its declaration and held to the gate's register in both
        // directions, with a review headline and a support table that claim more than the units
        // record shown not to clear it (decision JSD-0062). Active when minted; no other count moves.
        // SJL-2 of the shared JavaScript libraries programme mints group I's first five rules - I1
        // admission, I2 imported-assembly hygiene, I3 the deployment boundary, I6 no leak through
        // the family's surface, I7 upstream identity in evidence - each Active when minted, and
        // promotes B3, the one Vacuous row, to Active: the shared packages give it a subject. No row
        // is Vacuous after it; the Deferred row is unchanged.
        // SJL-3.4 adds I5, retired duplicates, over the register of members the number area's
        // cut-over removed (JSD-0065). Active when minted; no other count moves.
        // SJL-7.4 adds I4, data agreement: the Unicode pin equal to the owner's, and every version
        // an admitted library declares equal to the pin's (JSD-0074, decision SJL-D-6 (c)). Active
        // when minted; no other count moves.
        // SJL-8.5 registers N29 to N32, which had run since phase F8 with no row: the tzdb archive and
        // its time zone tables, the calendar crates and their table, now regenerated with the time data
        // home's generator (JSD-0076). All four were Active in fact before they had rows; registering
        // them moves the Active count by four, and no other count moves.
        // Stage NAT-4 of docs/native-execution.roadmap.md adds X5: what runs a program in the universal x86-64 form reaches
        // nothing that dispatches (2026-12-28). Active when minted; no other count moves.
        Assert.Equal(129, byStatus["Active"]);
        Assert.Equal(0, byStatus.GetValueOrDefault("Vacuous"));
        Assert.Equal(1, byStatus["Deferred"]);
        Assert.Equal(130, Loaded.Rules.Count);
    }

    private static Register Load()
    {
        var path = Path.Combine(
            ComponentGraph.Root, "src", "tests", "Broiler.VM.Architecture.Tests", "rules.register.json");

        return JsonSerializer.Deserialize<Register>(
            File.ReadAllText(path),
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
            })
            ?? throw new InvalidOperationException($"{path} deserialized to null.");
    }

    internal sealed class Register
    {
        [JsonPropertyName("milestone")]
        public string Milestone { get; init; } = string.Empty;

        [JsonPropertyName("coreContractVersion")]
        public int CoreContractVersion { get; init; }

        [JsonPropertyName("rules")]
        public IReadOnlyList<Rule> Rules { get; init; } = [];
    }

    internal sealed class Rule
    {
        [JsonPropertyName("id")]
        public string Id { get; init; } = string.Empty;

        [JsonPropertyName("owningAdr")]
        public string OwningAdr { get; init; } = string.Empty;

        [JsonPropertyName("status")]
        public string Status { get; init; } = string.Empty;

        [JsonPropertyName("statement")]
        public string Statement { get; init; } = string.Empty;

        [JsonPropertyName("evidence")]
        public string Evidence { get; init; } = string.Empty;

        [JsonPropertyName("nonVacuousWhen")]
        public string NonVacuousWhen { get; init; } = string.Empty;

        [JsonPropertyName("activationMilestone")]
        public string? ActivationMilestone { get; init; }

        [JsonPropertyName("witness")]
        public string? Witness { get; init; }

        /// <summary>
        /// Why this rule can never activate, for the rows whose activation milestone is "never".
        /// </summary>
        /// <remarks>
        /// A separate field rather than a sentence in the statement, so the check that demands it
        /// can see it. VM-6 is the last milestone in the roadmap, so the register's own rule -
        /// a Deferred or Vacuous row must name a LATER milestone - has no answer for a rule whose
        /// subject will never exist. This is that answer, and requiring a reason beside it is what
        /// stops it becoming a way to retire an inconvenient row.
        /// </remarks>
        [JsonPropertyName("permanenceReason")]
        public string? PermanenceReason { get; init; }

        /// <summary>Whether this row claims it can never activate.</summary>
        internal bool IsPermanent =>
            string.Equals(ActivationMilestone, "never", StringComparison.Ordinal);
    }
}
