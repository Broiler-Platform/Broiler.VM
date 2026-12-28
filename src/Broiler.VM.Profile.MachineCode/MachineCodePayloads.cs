// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           4
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Abstractions;

namespace Broiler.VM.Profile.MachineCode;

/// <summary>The word an invocation left in the first operand slot.</summary>
/// <remarks>
/// <b>The bits are handed over as they are.</b> What a reserved pattern means - an <c>undefined</c>, say -
/// belongs to the language the code was emitted from, and this profile has no language.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=FBE859
// Broiler-Human:        PENDING
public sealed class MachineCodeCompletion : IVmProfilePayload
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D51811
    // Broiler-Human:        PENDING
    internal MachineCodeCompletion(VmProfileId profileId, double value)
    {
        Identity = new VmPayloadIdentity(profileId, MachineCodeProfile.CompletionKindId, 1);
        Value = value;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AF660A
    // Broiler-Human:        PENDING
    public VmPayloadIdentity Identity { get; }

    /// <summary>The value.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D6EDF6
    // Broiler-Human:        PENDING
    public double Value { get; }
}

/// <summary>Why an invocation ended without a value.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=257DE0
// Broiler-Human:        PENDING
public sealed class MachineCodeFault : IVmProfilePayload
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=463C53
    // Broiler-Human:        PENDING
    internal MachineCodeFault(VmProfileId profileId, string message)
    {
        Identity = new VmPayloadIdentity(profileId, MachineCodeProfile.FaultKindId, 1);
        Message = message;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AF660A
    // Broiler-Human:        PENDING
    public VmPayloadIdentity Identity { get; }

    /// <summary>What happened.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=DFE792
    // Broiler-Human:        PENDING
    public string Message { get; }
}
