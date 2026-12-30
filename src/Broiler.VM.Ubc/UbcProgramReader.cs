// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   9
// Annotated:        9/9
// Exempt:           4
// Human-reviewed:   0/9
// IP risk:          Low
// Security risk:    Medium
// Criteria:         1/0
// Resource impact:  4/10 max
// Unverified:       9
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Abstractions;

namespace Broiler.VM.Ubc;

/// <summary>
/// Reads a bytecode-form artifact the way the verifier does, for a tool that lowers it further.
/// </summary>
/// <remarks>
/// A native emitter works from what the walk proved about each instruction, so a tool that emits ahead of
/// time needs a walked program without a runtime. The answer is not a verified handle: whatever is written
/// from it is verified whole, by the composition that loads it, before anything runs.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=FCBE13
// Broiler-Human:        PENDING
public static class UbcProgramReader
{
    /// <summary>Walks <paramref name="artifact"/> under the table <paramref name="manifest"/> selects, or says why it does not walk.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=476E34
    // Broiler-Falsified-If: it answers a program the verifier would refuse
    // Broiler-Human:        PENDING
    public static bool TryRead(
        UbcFamilyRegistration family,
        VmFeatureManifestId manifest,
        System.ReadOnlySpan<byte> artifact,
        out UbcVerifiedProgram program,
        out string refusal) => TryRead(family, manifest, artifact, out program, out _, out refusal);

    /// <summary>The same, answering what decoded even when it does not walk.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=3DDA87
    // Broiler-Human:        PENDING
    public static bool TryRead(
        UbcFamilyRegistration family,
        VmFeatureManifestId manifest,
        System.ReadOnlySpan<byte> artifact,
        out UbcVerifiedProgram program,
        out UbcArtifact? decoded,
        out string refusal)
    {
        System.ArgumentNullException.ThrowIfNull(family);
        program = null!;
        var meter = new Unmetered();

        if (!TryDecode(artifact, out decoded, out refusal))
        {
            return false;
        }

        var walk = new UbcWalk(
            family,
            UbcEmitterSet.Create(new UbcForm(UbcFormat.BytecodeForm, 1, new NoExecutor(), UbcContract.Version)),
            decoded!,
            VmProfileId.Parse(family.Identity),
            manifest,
            meter,
            65536);

        if (!walk.Run(out var walked))
        {
            refusal = Describe(walk.Refusal);
            return false;
        }

        program = walked!;
        refusal = string.Empty;
        return true;
    }

    /// <summary>Reads the sections of <paramref name="artifact"/> and judges nothing they say.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=F81B16
    // Broiler-Human:        PENDING
    public static bool TryDecode(System.ReadOnlySpan<byte> artifact, out UbcArtifact? decoded, out string refusal)
    {
        var bounds = new Broiler.VM.Binary.VmReadBounds((ulong)artifact.Length, 64, 1 << 24, 64);

        if (!UbcArtifactReader.TryRead(
                artifact, in bounds, new UbcReadAdapter(new Unmetered()), 65536, UbcFormat.FormatVersion, out decoded, out var framing))
        {
            refusal = Describe(framing);
            return false;
        }

        refusal = string.Empty;
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=50ACAA
    // Broiler-Human:        PENDING
    private static string Describe(UbcRefusal refusal) =>
        "the artifact does not verify: code " + refusal.Code.ToString(System.Globalization.CultureInfo.InvariantCulture) + ", " + refusal.Reason;

    /// <summary>The meter of a tool that answers to no host.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=1E9850
    // Broiler-Human:        PENDING
    private sealed class Unmetered : IVmMeter
    {
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=8E426B
        // Broiler-Human:        PENDING
        public bool TryCharge(VmBudgetDimension dimension, ulong amount) => true;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=14176B
        // Broiler-Human:        PENDING
        public bool Poll() => true;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A19E78
        // Broiler-Human:        PENDING
        public void ReportRetained(VmBudgetDimension dimension, ulong amount)
        {
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9C17EC
        // Broiler-Human:        PENDING
        public void ReportReleased(VmBudgetDimension dimension, ulong amount)
        {
        }
    }

    /// <summary>A form that is read and never run.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BF41A2
    // Broiler-Human:        PENDING
    private sealed class NoExecutor : IUbcExecutorFactory
    {
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AD4620
        // Broiler-Human:        PENDING
        public IVmProfileExecutor Create<TFamily>(
            UbcFamilyRegistration<TFamily> family, UbcFamilyDeclaration declaration, IVmExecutionEnvironment environment)
            where TFamily : struct, IUbcFamily => throw new System.NotSupportedException();

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0DB97A
        // Broiler-Human:        PENDING
        public IUbcUnitRunner CreateRunner<TFamily>(UbcFamilyDeclaration declaration, IVmExecutionEnvironment environment)
            where TFamily : struct, IUbcFamily => throw new System.NotSupportedException();
    }
}
