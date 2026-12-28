// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   6
// Annotated:        6/6
// Exempt:           2
// Human-reviewed:   0/6
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  3/10 max
// Unverified:       6
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Profile.JavaScript.Compiler;

/// <summary>
/// Compiles a <c>broiler.javascript.numeric</c> bytecode artifact into a Broiler MachineCode artifact.
/// </summary>
/// <remarks>
/// <para>
/// <b>The numeric manifest is all it admits.</b> Its emitted code is self-contained: it computes over
/// doubles and calls nothing. The wide manifest's emitted code calls the engine's handlers, which a
/// MachineCode instance does not have, so that manifest is refused here and compiled through
/// <see cref="JsOutputForm"/> instead, which keeps the code inside the JavaScript artifact.
/// </para>
/// <para>
/// <b>The result carries no bytecode</b>, so nothing downstream can re-emit it and compare. It is a
/// weaker kind of artifact than the JavaScript profile's own native form, and the MachineCode profile
/// admits one only through the code scan its composition supplies.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=4899B6
// Broiler-Human:        PENDING
public sealed class JsNativeCompiler : IVmNativeCompiler
{
    /// <summary>The MachineCode container version this compiler writes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=DC301D
    // Broiler-Human:        PENDING
    private const uint OutputFormatVersion = 2;

    /// <summary>The profile ID this compiler lowers from: broiler.javascript.</summary>
    public VmProfileId InputProfileId { get; } = VmProfileId.Parse("broiler.javascript");

    /// <summary>The profile ID this compiler emits: broiler.machinecode.</summary>
    public VmProfileId OutputProfileId { get; } = VmProfileId.Parse("broiler.machinecode");

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=68F866
    // Broiler-Human:        PENDING
    public bool CanCompile(VmFeatureManifestId manifestId) =>
        string.Equals(manifestId.ToString(), JsNumericManifest.ManifestId, StringComparison.Ordinal);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=5BBBDB
    // Broiler-Human:        PENDING
    public bool TryCompile(
        in VmArtifactDescriptor inputDescriptor,
        ReadOnlyMemory<byte> inputBytecode,
        string targetArchitecture,
        out VmArtifactDescriptor outputDescriptor,
        out byte[] outputMachineCode,
        out string refusal)
    {
        outputDescriptor = default;
        outputMachineCode = [];

        // THE TARGET IS NAMED AND NEVER PROBED: a default read off the running machine would compile one
        // source to two artifacts on two machines.
        if (string.IsNullOrEmpty(targetArchitecture) || !JsNativeBackends.TryFind(targetArchitecture, out var backend))
        {
            refusal =
                $"the target `{targetArchitecture}` names no backend; name one of {string.Join(", ", JsNativeBackends.Names)}";
            return false;
        }

        if (!JsArtifactReader.TryRead(inputBytecode.Span, out var image, out refusal))
        {
            return false;
        }

        if (!string.Equals(image.ManifestId, JsNumericManifest.ManifestId, StringComparison.Ordinal))
        {
            refusal = $"the artifact names `{image.ManifestId}`, and only `{JsNumericManifest.ManifestId}` compiles to a MachineCode artifact";
            return false;
        }

        // ALWAYS EMITTED AND NEVER REUSED. An emission the input already carries was written by whoever
        // wrote the input; copying it out would launder bytes nothing here checked.
        if (!backend.TryEmit(
            new JsAssembledProgram(
                image.ManifestId, image.Code, image.Functions, image.ExceptionRegions, image.Constants,
                image.MaximumOperandStack, image.MaximumScopeSlots),
            out var emission,
            out refusal))
        {
            return false;
        }

        outputMachineCode = EmitBmcArtifact(image, emission);
        outputDescriptor = new VmArtifactDescriptor(
            OutputProfileId,
            (int)OutputFormatVersion,
            VmFeatureManifestId.Parse(backend.Architecture == JsNativeArchitecture.Arm64
                ? "broiler.machinecode.arm64"
                : "broiler.machinecode.x86-64"),
            inputDescriptor.RequestedLimits,
            inputDescriptor.CallerIdentity);

        refusal = string.Empty;
        return true;
    }

    /// <summary>Frames the emission as the MachineCode profile's container.</summary>
    /// <remarks>
    /// The container's own writer is in the MachineCode assembly, which this one may not reference; the
    /// slice-compiler root sees both and holds this method's bytes to that writer's.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=07B992
    // Broiler-Human:        PENDING
    private static byte[] EmitBmcArtifact(JsArtifactImage image, JsNativeEmission emission)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);

        writer.Write("BMC\0"u8);
        writer.Write(OutputFormatVersion);
        writer.Write((uint)emission.Architecture);
        writer.Write(5u);

        // Limits, with the pattern a binding nobody has initialised holds: the emitted code tests for it.
        writer.Write(1u);
        writer.Write(16u);
        writer.Write(image.MaximumOperandStack);
        writer.Write(image.MaximumScopeSlots);
        writer.Write(JsNativeValues.UninitialisedBits);

        // Constants. A name holds no number, and its slot is where the binding it names lives.
        writer.Write(2u);
        writer.Write(4u + ((uint)image.Constants.Count * 8));
        writer.Write((uint)image.Constants.Count);

        foreach (var constant in image.Constants)
        {
            writer.Write(constant[0] == (byte)JsFormat.ConstantTag.Number
                ? BinaryPrimitives.ReadDoubleLittleEndian(constant.AsSpan(1))
                : 0.0);
        }

        writer.Write(3u);
        writer.Write((uint)emission.Code.Length);
        writer.Write(emission.Code);

        writer.Write(4u);
        writer.Write(4u + ((uint)emission.Symbols.Length * 12));
        writer.Write((uint)emission.Symbols.Length);

        for (var index = 0; index < emission.Symbols.Length; index++)
        {
            var symbol = emission.Symbols[index];
            var end = index + 1 < emission.Symbols.Length
                ? emission.Symbols[index + 1].Offset
                : (uint)emission.Code.Length;
            writer.Write(symbol.FunctionIndex);
            writer.Write(symbol.Offset);
            writer.Write(end - symbol.Offset);
        }

        var entries = new List<byte>();
        Append(entries, (uint)image.Entries.Count);

        foreach (var (name, function) in image.Entries)
        {
            var text = Encoding.UTF8.GetBytes(name);
            Append(entries, function);
            Append(entries, (uint)text.Length);
            entries.AddRange(text);
        }

        writer.Write(5u);
        writer.Write((uint)entries.Count);
        writer.Write(entries.ToArray());
        writer.Flush();
        return stream.ToArray();
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=8D31EC
    // Broiler-Human:        PENDING
    private static void Append(List<byte> buffer, uint value)
    {
        Span<byte> bytes = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(bytes, value);
        buffer.AddRange(bytes);
    }
}
