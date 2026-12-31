// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.VM.Abstractions;
using Broiler.VM.Ubc;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace Broiler.VM.Composition.Ubc.Fixture;

/// <summary>
/// A family whose rows are the primitive table and nothing else, so that a form's own implementation of
/// each primitive can be held to the table's over the retained inputs, and to random programs of them.
/// </summary>
/// <remarks>
/// Its table under each manifest holds every primitive outside the region accesses, opcode by opcode, the
/// two manifests differing in the NaN flag. An entry point is <c>name:hex,hex</c>: a unit and the words its
/// parameters are given. A completion is the unit's result words in hexadecimal.
/// </remarks>
internal struct OperationsFamily : IUbcFamily
{
    internal const string Identity = "com.example.operations";
    internal const byte Slot = 1;

    internal static UbcPrimitive[] Primitives { get; } =
        [.. Enum.GetValues<UbcPrimitive>().Where(static p => UbcPrimitives.IsDefined(p) && !UbcPrimitives.IsRegionAccess(p) && p != UbcPrimitive.WordKeep)];

    internal static VmFeatureManifestId Propagating { get; } = VmFeatureManifestId.Parse(Identity + ".propagating");

    internal static VmFeatureManifestId Canonical { get; } = VmFeatureManifestId.Parse(Identity + ".canonical");

    internal static UbcFamilyRegistration<OperationsFamily> Registration { get; } =
        new(Identity, [Table(Propagating, false), Table(Canonical, true)], new Admitting(), authoredUbcContractVersion: 11);

    internal static VmProfileDescriptor Descriptor(UbcForm form) =>
        UbcDescriptors.Build(Registration, Declaration(), UbcEmitterSet.Create(form));

    internal static VmArtifactDescriptor Artifact(VmFeatureManifestId manifest) => new(
        VmProfileId.Parse(Identity), UbcFormat.FormatVersion, manifest, default,
        VmCallerIdentity.FromCanonicalIdentity("composition-ubc-fixture://operations"));

    private static UbcInstructionTable Table(VmFeatureManifestId manifest, bool canonicalise)
    {
        var rows = Primitives.Select(static (primitive, index) =>
        {
            UbcPrimitives.TryGetSignature(primitive, out var operands, out var results);
            return new UbcInstructionRow(
                (byte)(index + 1), "op." + primitive.ToString().ToLowerInvariant(), UbcOperandShape.None,
                UbcEffect.Listed(operands, results), UbcTarget.None, UbcInstructionKind.Primitive, primitive: primitive,
                traps: [.. new[] { UbcTrapCode.DivideByZero, UbcTrapCode.IntegerOverflow, UbcTrapCode.InvalidConversion }
                    .Where(trap => (UbcPrimitives.TrapsOf(primitive) & trap) != 0)
                    .Select(static trap => new UbcTrapMapping(trap, (ushort)trap))]);
        });

        return UbcInstructionTable.TryCreate(
            Identity, 1, manifest, rows, [], [],
            [new UbcFamilyTrap(1, "divide by zero"), new UbcFamilyTrap(2, "integer overflow"), new UbcFamilyTrap(4, "invalid conversion")],
            canonicalise, out var table, out var defect)
            ? table!
            : throw new InvalidOperationException(defect);
    }

    internal static UbcFamilyDeclaration Declaration(string identity = Identity)
    {
        var id = VmProfileId.Parse(identity);
        VmDiagnosticsIdentity.TryCreate(id, identity + ".diagnostics", out var diagnostics);
        var rows = new VmBudgetApplicability[VmBudgetDimensions.Count];
        Array.Fill(rows, VmBudgetApplicability.Charged);
        rows[(int)VmBudgetDimension.NestedLoadDepth] = VmBudgetApplicability.NotApplicable;
        rows[(int)VmBudgetDimension.NestedLoadFanOut] = VmBudgetApplicability.NotApplicable;
        rows[(int)VmBudgetDimension.NestedLoadBytes] = VmBudgetApplicability.NotApplicable;
        VmBudgetDeclarationMatrix.TryCreate(rows, out var matrix);
        return new UbcFamilyDeclaration(
            profileId: id,
            displayName: "Example primitive operations",
            descriptorRevision: 1,
            artifactRepresentationKind: VmArtifactRepresentationKind.Decoded,
            artifactLifetimeKind: VmArtifactLifetimeKind.Managed,
            supportsConcurrentVerification: true,
            threadAffinity: VmThreadAffinity.Agile,
            cancellationPollBound: 256,
            abandonBudget: 0,
            limitDefaults: Com.Example.Tally.TallyProfile.Defaults(),
            profileHardMaxima: Com.Example.Tally.TallyProfile.Maxima(),
            budgetDeclarationMatrix: matrix,
            hostCapabilityDescriptors: ImmutableArray<VmCapabilityImport>.Empty,
            guestInitiatedLoads: VmGuestLoadDeclaration.NotDeclared,
            asynchronousInstantiation: VmDeclaration.NotDeclared,
            externalSuspension: VmDeclaration.NotDeclared,
            payloadKindIdRange: new VmPayloadKindIdRange(900, 999),
            authoredCoreContractVersion: 1,
            conformanceManifestId: VmConformanceManifestId.Create(identity + ".conformance"),
            conformanceManifestVersion: 1,
            diagnosticsIdentity: diagnostics,
            packageIdentity: new VmPackageIdentity("Broiler.VM.Composition.Ubc.Fixture", "1.0.0", "example-application"),
            faultRecovery: VmFaultRecovery.InstanceRecoverable,
            maxUnchargedWork: 256,
            chargingGranularity: 1,
            artifactSharing: VmArtifactSharing.Shareable);
    }

    /// <inheritdoc/>
    public static UbcStatus Handle(ref UbcActivation activation, byte familyOpcode, ulong operand) => UbcStatus.Defect;

    /// <inheritdoc/>
    public static void OnLand(ref UbcActivation activation, byte regionKind)
    {
    }

    /// <inheritdoc/>
    public static void OnResume(ref UbcActivation activation, object reason)
    {
    }

    /// <inheritdoc/>
    public static IUbcValuePlane CreateValuePlane(int capacity) => new ProbePlane(capacity);

    /// <inheritdoc/>
    public static object CreateInstance(UbcInstanceContext context) => context;

    /// <inheritdoc/>
    public static UbcEntryAnswer ResolveEntry(object instanceState, UbcVerifiedProgram program, ReadOnlySpan<byte> entryPoint)
    {
        var colon = entryPoint.IndexOf((byte)':');
        return colon >= 0 && program.TryGetEntry(entryPoint[..colon], out var unit) ? UbcEntryAnswer.Found(unit) : UbcEntryAnswer.Missing;
    }

    /// <inheritdoc/>
    public static bool BindParameters(ref UbcActivation activation, ReadOnlySpan<byte> entryName)
    {
        var words = Encoding.ASCII.GetString(entryName[(entryName.IndexOf((byte)':') + 1)..]).Split(',');

        for (var index = 0; index < activation.Program.Units[activation.Unit].ParameterWords; index++)
        {
            activation.Words[activation.WordBase + index] = ulong.Parse(words[index], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        return true;
    }

    /// <inheritdoc/>
    public static IVmProfilePayload Completion(ref UbcActivation activation)
    {
        var words = activation.Words.AsSpan(activation.WordArgs, activation.Program.Units[activation.Unit].ResultWords).ToArray();
        return new Answer(901, string.Join(',', words.Select(static word => word.ToString("X16", CultureInfo.InvariantCulture))));
    }

    /// <inheritdoc/>
    public static IVmProfilePayload Fault(ref UbcActivation activation, byte familySlot, ushort code) => new Answer(902, "trap:" + (UbcTrapCode)code);

    /// <inheritdoc/>
    public static IVmProfilePayload? Uncaught(ref UbcActivation activation) => null;

    /// <inheritdoc/>
    public static IVmProfilePayload? SuspendProjection(ref UbcActivation activation) => null;

    /// <inheritdoc/>
    public static IVmProfilePayload? EntryRefused(object instanceState, ReadOnlySpan<byte> entryName) => null;

    /// <inheritdoc/>
    public static object CaptureValues(IUbcValuePlane plane, int start, int count) => plane;

    /// <inheritdoc/>
    public static void RestoreValues(IUbcValuePlane plane, int start, object captured)
    {
    }

    private sealed class Answer(int kind, string text) : IVmProfilePayload
    {
        public VmPayloadIdentity Identity { get; } = new(VmProfileId.Parse(OperationsFamily.Identity), kind, 1);

        public override string ToString() => text;
    }

    private sealed class Admitting : IUbcFamilyVerifier
    {
        public UbcHookAnswer Begin(UbcHookArtifact artifact, out object? familyState)
        {
            familyState = null;
            return UbcHookAnswer.Admit;
        }

        public UbcHookAnswer CheckInstruction(object? familyState, in UbcHookInstruction instruction) => UbcHookAnswer.Admit;

        public UbcHookAnswer End(object? familyState) => UbcHookAnswer.Admit;
    }
}
