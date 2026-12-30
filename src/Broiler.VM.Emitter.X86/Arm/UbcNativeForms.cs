// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   7
// Annotated:        7/7
// Exempt:           1
// Human-reviewed:   0/7
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Immutable;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>Every machine-code form there is, by its name: for a composition, which takes the one of the machine it is on or the one it is told.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D7DB2A
// Broiler-Human:        PENDING
public static class UbcNativeForms
{
    /// <summary>The names of the forms.</summary>
    public static ImmutableArray<string> Names { get; } = [UbcX86Emitter.SystemV, UbcX86Emitter.Windows, UbcArmEmitter.Arm64];

    /// <summary>The form this process can call into, or null when there is none.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=374011
    // Broiler-Human:        PENDING
    public static string? HostForm => UbcX86Emitter.HostForm ?? UbcArmEmitter.HostForm;

    /// <summary>
    /// Where in code of this process's form the entry of a function table for all of it begins, counted from its end, or zero where such code has none: only the Windows convention of x86-64 describes itself.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=736E65
    // Broiler-Human:        PENDING
    public static uint FunctionTableFromEnd => string.Equals(HostForm, UbcX86Emitter.Windows, StringComparison.Ordinal) ? (uint)UbcX86Emitter.FunctionTableFromEnd : 0;

    /// <summary>The native half of the form <paramref name="identity"/>, run on pages <paramref name="mapper"/> maps.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=25C38E
    // Broiler-Human:        PENDING
    public static UbcNativeCode Code(string identity, UbcCodeMapper mapper) => Arm(identity) ? UbcArmEmitter.Code(mapper) : UbcX86Emitter.Code(identity, mapper);

    /// <summary>Compiles a bytecode-form artifact into the same artifact in the form <paramref name="identity"/>, its bytecode still beside the code, or says why not.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BD4B44
    // Broiler-Human:        PENDING
    public static bool TryCompile(
        UbcFamilyRegistration family, Broiler.VM.Abstractions.VmFeatureManifestId manifest, ReadOnlySpan<byte> artifact, string identity, out byte[] compiled, out string refusal) =>
        Arm(identity) ? UbcArmEmitter.TryCompile(family, manifest, artifact, out compiled, out refusal) : UbcX86Emitter.TryCompile(family, manifest, artifact, identity, out compiled, out refusal);

    /// <summary>Puts a bytecode-form artifact into the form <paramref name="identity"/> with its code still to be written.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DF5B23
    // Broiler-Human:        PENDING
    public static bool TryDefer(ReadOnlySpan<byte> artifact, string identity, out byte[] deferred, out string refusal) =>
        Arm(identity) ? UbcArmEmitter.TryDefer(artifact, out deferred, out refusal) : UbcX86Emitter.TryDefer(artifact, identity, out deferred, out refusal);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DE0382
    // Broiler-Human:        PENDING
    private static bool Arm(string identity) => string.Equals(identity, UbcArmEmitter.Arm64, StringComparison.Ordinal);
}
