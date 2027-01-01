// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.VM.Abstractions;
using Broiler.VM.Emitter.Bytecode;
using Broiler.VM.Emitter.X86;
using Broiler.VM.Profile.JavaScript;
using Broiler.VM.Profile.MachineCode;
using Broiler.VM.Ubc;

namespace Broiler.VM.Composition.JavaScript.Cli;

/// <summary>The universal container in one form: what <c>--ubc</c> compiles to, loads and runs.</summary>
/// <remarks>
/// The scripts, the modules and every source an <c>eval</c> or an <c>import()</c> asks for go through one of
/// these, so one run has one container and one form throughout.
/// </remarks>
internal sealed class UniversalForm
{
    private readonly string? native;

    private UniversalForm(string? native) => this.native = native;

    /// <summary>The bytecode form.</summary>
    internal static UniversalForm Bytecode { get; } = new(null);

    /// <summary>The machine-code form named <paramref name="identity"/>, or a complaint where this build names none such.</summary>
    internal static UniversalForm? Native(string identity, out string complaint)
    {
        if (UbcNativeForms.Names.Contains(identity))
        {
            complaint = string.Empty;
            return new UniversalForm(identity);
        }

        complaint = $"the wide surface has no `{identity}` form; its native forms are {string.Join(", ", UbcNativeForms.Names)}";
        return null;
    }

    /// <summary>The native form this process runs, or null when this build has none for its processor.</summary>
    internal static string? Host => UbcNativeForms.HostForm;

    /// <summary>Why this process cannot run native code of the form <paramref name="identity"/>.</summary>
    internal static string Unrunnable(string identity) => Host is not { } host
        ? $"this process is {System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture}, and this build's native forms are for x86-64 and arm64"
        : !string.Equals(host, identity, StringComparison.Ordinal)
        ? $"this process runs {host} code and not {identity}"
        : "this process may not make memory executable";

    /// <summary>The native form's name, or an empty string for the bytecode form.</summary>
    internal string Name => native ?? string.Empty;

    /// <summary>The profile's descriptor over this form.</summary>
    internal VmProfileDescriptor Descriptor(UbcInstructionCounts? counts, bool stress, IJsHostSurface? surface = null, string? timeZone = null) => JavaScriptProfile.DescriptorOverUniversalBytecode(
        native is not null ? UbcBytecodeEmitter.NativeForm(UbcNativeForms.Code(native, Map), counts)
            : counts is not null ? UbcBytecodeEmitter.Counting(counts)
            : UbcBytecodeEmitter.Form,
        new JsComposition { SweepsFinalization = true, HandleStress = stress, HostSurface = surface, TimeZone = timeZone });

    /// <summary>The descriptor an artifact of this container is verified under.</summary>
    internal static VmArtifactDescriptor Artifact(string caller) => new(
        JavaScriptProfile.Id, UbcFormat.FormatVersion, JavaScriptProfile.WideManifest, default, VmCallerIdentity.FromCanonicalIdentity(caller));

    /// <summary>Puts a compiled artifact into the container and the form, or says why it does not go.</summary>
    internal bool TryWrap(byte[] artifact, out byte[] wrapped, out string refusal)
    {
        if (!JsUniversal.TryTranslate(artifact, out wrapped, out refusal))
        {
            return false;
        }

        // This process runs what it compiles, so the code is written once, by the verifier that admits the program.
        return native is null || UbcNativeForms.TryDefer(wrapped, native, out wrapped, out refusal);
    }

    /// <summary>The arming path this image links.</summary>
    private static UbcMappedCode? Map(ReadOnlySpan<byte> code)
    {
        var page = VmNativePage.TryMap(code);

        if (page is null)
        {
            return null;
        }

        if (page.Arm())
        {
            if (UbcNativeForms.FunctionTableFromEnd is > 0 and var described)
            {
                page.Describe(described);
            }

            return new UbcMappedCode(page, page.At(0));
        }

        page.Dispose();
        return null;
    }
}
