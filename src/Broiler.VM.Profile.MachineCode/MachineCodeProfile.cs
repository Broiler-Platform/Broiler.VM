// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   8
// Annotated:        8/8
// Exempt:           6
// Human-reviewed:   0/8
// IP risk:          Low
// Security risk:    Critical
// Criteria:         1/1
// Resource impact:  1/10 max
// Unverified:       8
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Collections.Immutable;
using Broiler.VM.Abstractions;

namespace Broiler.VM.Profile.MachineCode;

// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F05F5A
// Broiler-Human:        PENDING
public static class MachineCodeProfile
{
    /// <summary>This profile's identity: broiler.machinecode.</summary>
    public static VmProfileId Id { get; } = VmProfileId.Parse("broiler.machinecode");

    /// <summary>The x86-64 machine code manifest.</summary>
    public static VmFeatureManifestId X64Manifest { get; } =
        VmFeatureManifestId.Parse("broiler.machinecode.x86-64");

    /// <summary>The ARM64 machine code manifest.</summary>
    public static VmFeatureManifestId Arm64Manifest { get; } =
        VmFeatureManifestId.Parse("broiler.machinecode.arm64");

    /// <summary>This profile's descriptor with no code scan composed, which admits no artifact.</summary>
    /// <remarks>
    /// This assembly decodes no instruction, so on its own it cannot say anything about the bytes it
    /// would run. A composition that wants to run them supplies the scan of whichever emitter wrote
    /// them, through <see cref="DescriptorScanningWith"/>.
    /// </remarks>
    public static VmProfileDescriptor Descriptor { get; } = Build(null);

    /// <summary>The descriptor that admits exactly the code <paramref name="scan"/> accepts.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=EDCB44
    // Broiler-Falsified-If: the descriptor it answers admits code the scan gave a reason to refuse
    // Broiler-Human:        PENDING
    public static VmProfileDescriptor DescriptorScanningWith(MachineCodeScan scan)
    {
        System.ArgumentNullException.ThrowIfNull(scan);
        return Build(scan);
    }

    /// <summary>The payload kind a completion of this profile carries.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BEE591
    // Broiler-Human:        PENDING
    public static int CompletionKindId => 3000;

    /// <summary>The payload kind a fault of this profile carries.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=CDA6A8
    // Broiler-Human:        PENDING
    public static int FaultKindId => 3001;

    /// <summary>Projects the value an invocation completed with.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C0CDC6
    // Broiler-Human:        PENDING
    public static bool TryGetCompletion(in VmInvocationResult result, out MachineCodeCompletion completion) =>
        result.TryGetPayload(out completion);

    /// <summary>Projects the reason emitted code faulted.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=36698B
    // Broiler-Human:        PENDING
    public static bool TryGetFault(in VmInvocationResult result, out MachineCodeFault fault) =>
        result.TryGetPayload(out fault);


    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3FB755
    // Broiler-Human:        PENDING
    private static VmProfileDescriptor Build(MachineCodeScan? scan)
    {
        VmDiagnosticsIdentity.TryCreate(Id, "broiler.machinecode.diagnostics", out var diagnostics);

        return new VmProfileDescriptor(
            profileId: Id,
            displayName: "Broiler MachineCode",
            descriptorRevision: 2,
            supportedFormatVersions: new VmFormatVersionRange(2, 2),
            acceptedFeatureManifests: ImmutableArray.Create(X64Manifest, Arm64Manifest),
            verifier: new MachineCodeVerifier(Id, scan),
            executorFactory: static environment => new MachineCodeExecutor(Id, environment),
            artifactRepresentationKind: VmArtifactRepresentationKind.Decoded,
            artifactLifetimeKind: VmArtifactLifetimeKind.Managed,
            supportsConcurrentVerification: true,
            threadAffinity: VmThreadAffinity.Agile,
            cancellationPollBound: 65_536,
            abandonBudget: 0,
            limitDefaults: Defaults(),
            profileHardMaxima: Maxima(),
            budgetDeclarationMatrix: Matrix(),
            hostCapabilityDescriptors: ImmutableArray<VmCapabilityImport>.Empty,
            guestInitiatedLoads: VmGuestLoadDeclaration.NotDeclared,
            asynchronousInstantiation: VmDeclaration.NotDeclared,
            externalSuspension: VmDeclaration.NotDeclared,
            payloadKindIdRange: new VmPayloadKindIdRange(3000, 3099),
            authoredCoreContractVersion: 1,
            conformanceManifestId: VmConformanceManifestId.Create("broiler.machinecode.conformance"),
            conformanceManifestVersion: 1,
            diagnosticsIdentity: diagnostics,
            packageIdentity: new VmPackageIdentity(
                "Broiler.VM.Profile.MachineCode", "0.1.0-preview.1", "broiler.machinecode"),
            faultRecovery: VmFaultRecovery.InstanceRecoverable,
            maxUnchargedWork: 65_536,
            chargingGranularity: 1);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=00D0CA
    // Broiler-Human:        PENDING
    private static VmLimitVector Defaults()
    {
        var values = new ulong[VmBudgetDimensions.Count];
        values[(int)VmBudgetDimension.Fuel] = 50_000_000;
        values[(int)VmBudgetDimension.WallClock] = 10_000;
        values[(int)VmBudgetDimension.AllocatedBytes] = 64L * 1024 * 1024;
        values[(int)VmBudgetDimension.HostCalls] = 1_000_000;
        values[(int)VmBudgetDimension.VerifierWork] = 100_000_000;
        values[(int)VmBudgetDimension.LiveBytes] = 64L * 1024 * 1024;
        values[(int)VmBudgetDimension.CallDepth] = 1_024;
        values[(int)VmBudgetDimension.ArtifactBytes] = 32L * 1024 * 1024;
        values[(int)VmBudgetDimension.SectionCount] = 64;
        values[(int)VmBudgetDimension.DeclaredCount] = 4_194_304;
        values[(int)VmBudgetDimension.StructuralDepth] = 256;
        values[(int)VmBudgetDimension.NestedLoadDepth] = 4;
        values[(int)VmBudgetDimension.NestedLoadFanOut] = 4_096;
        values[(int)VmBudgetDimension.NestedLoadBytes] = 16L * 1024 * 1024;
        values[(int)VmBudgetDimension.LiveRuntimes] = 64;

        VmLimitVector.TryCreate(values, out var vector);
        return vector;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=162AEB
    // Broiler-Human:        PENDING
    private static VmLimitVector Maxima()
    {
        var values = new ulong[VmBudgetDimensions.Count];
        values[(int)VmBudgetDimension.Fuel] = 1_099_511_627_776;
        values[(int)VmBudgetDimension.WallClock] = 3_600_000;
        values[(int)VmBudgetDimension.AllocatedBytes] = 4_294_967_296;
        values[(int)VmBudgetDimension.HostCalls] = 4_294_967_295;
        values[(int)VmBudgetDimension.VerifierWork] = 1_099_511_627_776;
        values[(int)VmBudgetDimension.LiveBytes] = 4_294_967_296;
        values[(int)VmBudgetDimension.CallDepth] = 8_192;
        values[(int)VmBudgetDimension.ArtifactBytes] = 536_870_912;
        values[(int)VmBudgetDimension.SectionCount] = 1_024;
        values[(int)VmBudgetDimension.DeclaredCount] = 4_294_967_295;
        values[(int)VmBudgetDimension.StructuralDepth] = 4_096;
        values[(int)VmBudgetDimension.NestedLoadDepth] = 64;
        values[(int)VmBudgetDimension.NestedLoadFanOut] = 16_777_216;
        values[(int)VmBudgetDimension.NestedLoadBytes] = 536_870_912;
        values[(int)VmBudgetDimension.LiveRuntimes] = 4_096;

        VmLimitVector.TryCreate(values, out var vector);
        return vector;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=168BEA
    // Broiler-Human:        PENDING
    private static VmBudgetDeclarationMatrix Matrix()
    {
        var rows = new VmBudgetApplicability[VmBudgetDimensions.Count];
        for (var index = 0; index < rows.Length; index++)
        {
            rows[index] = VmBudgetApplicability.NotApplicable;
        }

        rows[(int)VmBudgetDimension.ArtifactBytes] = VmBudgetApplicability.Charged;
        rows[(int)VmBudgetDimension.SectionCount] = VmBudgetApplicability.Charged;
        rows[(int)VmBudgetDimension.DeclaredCount] = VmBudgetApplicability.Charged;
        rows[(int)VmBudgetDimension.AllocatedBytes] = VmBudgetApplicability.Charged;
        rows[(int)VmBudgetDimension.VerifierWork] = VmBudgetApplicability.Charged;
        rows[(int)VmBudgetDimension.Fuel] = VmBudgetApplicability.Charged;
        rows[(int)VmBudgetDimension.LiveBytes] = VmBudgetApplicability.Charged;
        rows[(int)VmBudgetDimension.WallClock] = VmBudgetApplicability.Charged;

        VmBudgetDeclarationMatrix.TryCreate(rows, out var matrix);
        return matrix;
    }
}
