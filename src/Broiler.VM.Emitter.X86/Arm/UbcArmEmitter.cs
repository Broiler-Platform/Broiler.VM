// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   17
// Annotated:        17/17
// Exempt:           1
// Human-reviewed:   0/17
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  0/10 max
// Unverified:       17
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.InteropServices;
using Broiler.VM.Abstractions;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>The arm64 form of universal bytecode: what writes it, what judges it and what runs it.</summary>
/// <remarks>
/// <para>
/// <b>The code is the x86-64 emission rendered for another processor</b>, and nothing about an operation of the bytecode is decided here. The bytes are judged as that emitter's are: by writing them again.
/// </para>
/// <para>
/// <b>One form is all systems'.</b> What Linux, Windows and Apple's systems do differently with arm64 - which register they keep, how arguments past the eighth are passed - is nothing the code does.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=00236A
// Broiler-Human:        PENDING
public static class UbcArmEmitter
{
    /// <summary>The form's name.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E23D03
    // Broiler-Human:        PENDING
    public const string Arm64 = "arm64-aapcs64";

    /// <summary>The semantic version: it moves whenever a program's emission does, and so with the x86-64 emitter's as well, which it holds in its hundreds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D0CF8C
    // Broiler-Human:        PENDING
    public const int SemanticVersion = (UbcX86Emitter.SemanticVersion * 100) + 1;

    /// <summary>The form this process can call into, or null when it is not an arm64 one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=036C31
    // Broiler-Falsified-If: it names the form in a process that is not arm64
    // Broiler-Human:        PENDING
    public static string? HostForm => RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? Arm64 : null;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=91E32E
    // Broiler-Human:        PENDING
    private static readonly ArmForm Form = new();

    /// <summary>
    /// The native half of the form, run on pages <paramref name="mapper"/> maps; a composition joins it to the bytecode emitter's loop. In a process of another processor it verifies artifacts and refuses to run them.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=1EA16A
    // Broiler-Falsified-If: the arm64 verifier is joined to another form's runner
    // Broiler-Human:        PENDING
    public static UbcNativeCode Code(UbcCodeMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        return new UbcNativeCode(Arm64, SemanticVersion, new UbcX86Verifier(Form), new UbcX86Runner(Form, mapper), authoredUbcContractVersion: 11);
    }

    /// <summary>Compiles a bytecode-form artifact of <paramref name="family"/> into the same artifact in this form, its bytecode still beside the code, or says why not.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=171085
    // Broiler-Human:        PENDING
    public static bool TryCompile(UbcFamilyRegistration family, VmFeatureManifestId manifest, ReadOnlySpan<byte> artifact, out byte[] compiled, out string refusal) =>
        Form.TryCompile(family, manifest, artifact, out compiled, out refusal);

    /// <summary>Puts a bytecode-form artifact into this form with its code still to be written, by the verifier of whatever process loads it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8A12E1
    // Broiler-Human:        PENDING
    public static bool TryDefer(ReadOnlySpan<byte> artifact, out byte[] deferred, out string refusal) => Form.TryDefer(artifact, out deferred, out refusal);

    /// <summary>
    /// Renders one routine of x86-64 instructions as the instructions of a program are, or says why not: for whoever retains what each of them comes to and reads it back. The answer begins with the routine that enters.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2E1434
    // Broiler-Human:        PENDING
    public static bool TryRender(ReadOnlySpan<byte> x64, out byte[] arm64, out string refusal)
    {
        arm64 = [];
        var room = x64.ToArray();
        var rendered = ArmRenderer.Render(new X86Code(room, room.Length, [], [], [], [], []), new X86Marks(), null, out var reason);
        refusal = reason ?? string.Empty;

        if (rendered is null)
        {
            return false;
        }

        arm64 = rendered.Bytes.ToArray();
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8FBCBB
    // Broiler-Human:        PENDING
    private sealed class ArmForm() : UbcMachineForm(Arm64, UbcArmEmitter.SemanticVersion, UbcX86Emitter.Alignment)
    {
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=378A7A
        // Broiler-Human:        PENDING
        internal override bool Runs => HostForm is not null;

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2BBBEA
        // Broiler-Falsified-If: the bytes written depend on the bound, on what pays or on the machine
        // Broiler-Human:        PENDING
        internal override X86PatternBytes Write(UbcPattern pattern)
        {
            var marks = new X86Marks();
            var code = X86PatternEmitter.Emit(pattern, windows: false, marks);
            int[] steps = [.. code.Again.Keys];
            var rendered = ArmRenderer.Render(
                new X86Code(code.Bytes, code.Length, [code.Search, code.Once, code.Fail], [], [], Array.ConvertAll(steps, step => code.Again[step]), []), marks, null, out var reason) ??
                throw new InvalidOperationException(reason);
            var again = new System.Collections.Generic.Dictionary<int, int>();

            for (var at = 0; at < steps.Length; at++)
            {
                again[steps[at]] = rendered.Fronts[at];
            }

            return new X86PatternBytes(rendered.Bytes.ToArray(), rendered.Bytes.Length, rendered.Units[0], rendered.Units[1], rendered.Units[2], again);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A22D48
        // Broiler-Human:        PENDING
        internal override X86Code? Write(UbcVerifiedProgram program, ulong bound, Predicate<ulong>? pays, out string? refusal)
        {
            refusal = null;
            var marks = new X86Marks();
            return X86UnitEmitter.Emit(program, windows: false, (int)Alignment, bound, pays, marks) is { } code ? ArmRenderer.Render(code, marks, pays, out refusal) : null;
        }
    }
}

/// <summary>A family's bytecode compiled to the arm64 form through the core's seam: the same profile in and out, and the same artifact with its code beside its bytecode.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3636B5
// Broiler-Human:        PENDING
public sealed class UbcArmCompiler(UbcFamilyRegistration family) : IVmNativeCompiler
{
    /// <inheritdoc/>
    public VmProfileId InputProfileId { get; } = VmProfileId.Parse(family.Identity);

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9480A0
    // Broiler-Human:        PENDING
    public VmProfileId OutputProfileId => InputProfileId;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D1E74B
    // Broiler-Human:        PENDING
    public bool CanCompile(VmFeatureManifestId manifestId) => family.TryGetTable(manifestId, out _);

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=36BE70
    // Broiler-Human:        PENDING
    public bool TryCompile(
        in VmArtifactDescriptor inputDescriptor, ReadOnlyMemory<byte> inputBytecode, string targetArchitecture, out VmArtifactDescriptor outputDescriptor, out byte[] outputMachineCode, out string refusal)
    {
        outputDescriptor = inputDescriptor;
        outputMachineCode = [];
        refusal = $"`{targetArchitecture}` names no arm64 form; name `{UbcArmEmitter.Arm64}`";
        return string.Equals(targetArchitecture, UbcArmEmitter.Arm64, StringComparison.Ordinal) &&
            UbcArmEmitter.TryCompile(family, inputDescriptor.FeatureManifestId, inputBytecode.Span, out outputMachineCode, out refusal);
    }
}
