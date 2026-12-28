// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript;
using Broiler.VM.Profile.JavaScript.Compiler;
using Broiler.VM.Profile.JavaScript.Format;
using Broiler.VM.Profile.MachineCode;

namespace Broiler.VM.Composition.JavaScript.SliceCompiler;

/// <summary>
/// The core's native-compilation seam run end to end: JavaScript bytecode through
/// <c>VmRuntime.CompileToMachineCode</c>, verified, armed and called by the MachineCode profile.
/// </summary>
/// <remarks>
/// It lives in this root because no other image links the compiler and the MachineCode profile
/// together. The scan it composes is the JavaScript format's own template-closure scan.
/// </remarks>
internal static class MachineCodePipelineChecks
{
    private const string Caller = "js-slice-compiler://machine-code";

    private static readonly (string Name, string Source)[] Programs =
    [
        ("addition", "6 * 7"),
        ("recursion", "function fib(n) { if (n < 2) { return n; } return fib(n - 1) + fib(n - 2); }\nfib(15);"),
        ("a-loop-over-bindings", "let s = 0; let i = 0; for (i = 0; i < 1000; i = i + 1) { s = s + i / 2; } s;"),
        // The numbers precede the names they are bound to here, so a binding's slot is past every
        // count but the constant pool's own: the slab the first executor sized was too short for it.
        ("bindings-past-the-scope-slots", "let a = 1; let b = 2; let c = 3; let d = 4; let e = 5; let f = 6; a + b + c + d + e + f;"),
    ];

    internal static IEnumerable<(string Name, bool Passed, string Detail)> Run()
    {
        const string Group = "machine-code-pipeline/";
        var host = OperatingSystem.IsWindows() ? JsNativeBackends.X64Windows : JsNativeBackends.X64SystemV;
        var other = OperatingSystem.IsWindows() ? JsNativeBackends.X64SystemV : JsNativeBackends.X64Windows;
        var runs = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture ==
            System.Runtime.InteropServices.Architecture.X64;

        foreach (var (name, source) in Programs)
        {
            var bytecode = Numeric(source);
            var expected = Interpret(bytecode);

            if (!runs)
            {
                yield return ("not-run/" + Group + name, false, "this process is not x86-64");
                continue;
            }

            using var runtime = Runtime(Scan);
            var compiled = Compile(runtime, bytecode, host);
            var answer = compiled.Succeeded ? Execute(runtime, compiled) : compiled.Refusal!;
            yield return (Group + name, answer == expected, $"answered {answer}, and the interpreter {expected}");
        }

        var artifact = Numeric("let a = 1; a + 2;");
        using var scanning = Runtime(Scan);
        var good = Compile(scanning, artifact, host);

        // The arm64 backend admits no realm binding, so every backend is given a program without one.
        var computing = Numeric("6 * 7");

        foreach (var backend in new[] { JsNativeBackends.Arm64, JsNativeBackends.X64SystemV, JsNativeBackends.X64Windows })
        {
            var emitted = Compile(scanning, computing, backend);
            var verified = emitted.Succeeded ? Verify(scanning, emitted.Descriptor, emitted.MachineCodeArtifact!) : emitted.Refusal!;
            yield return (Group + "emits-and-verifies/" + backend, verified == "verified", verified);
        }

        var foreign = Compile(scanning, artifact, other);
        var refused = foreign.Succeeded ? Execute(scanning, foreign) : foreign.Refusal!;
        yield return (Group + "another-convention-is-refused-by-name", refused.EndsWith("UnsatisfiedHostAssumption", StringComparison.Ordinal), refused);

        yield return (Group + "the-two-writers-agree", WritersAgree(good.MachineCodeArtifact!), "the compiler's framing against MachineCodeArtifactWriter's");

        var wide = JsCompiler.Compile("({}).x", SliceParseOptions.Script).Artifact!;
        var wideResult = scanning.CompileToMachineCode(
            new JsNativeCompiler(), Descriptor(JavaScriptProfile.WideManifest), wide, host);
        yield return (Group + "the-wide-manifest-is-refused", !wideResult.Succeeded, wideResult.Refusal!);

        var unnamed = Compile(scanning, artifact, string.Empty);
        yield return (Group + "an-unnamed-target-is-refused", !unnamed.Succeeded, unnamed.Refusal!);

        yield return TruncatedInputIsRefused(artifact, host);

        using var closed = Runtime(null);
        var unscanned = Verify(closed, good.Descriptor, good.MachineCodeArtifact!);
        yield return (Group + "no-scan-admits-no-code", unscanned.StartsWith("InvalidArtifact", StringComparison.Ordinal), unscanned);

        yield return EveryDamagedContainerIsAnswered(scanning, good);
    }

    /// <summary>Every prefix of a good input is a refusal and never an exception.</summary>
    private static (string, bool, string) TruncatedInputIsRefused(byte[] artifact, string host)
    {
        const string Name = "machine-code-pipeline/every-truncated-input-is-refused";

        for (var length = 0; length < artifact.Length; length++)
        {
            if (JsArtifactReader.TryRead(artifact.AsSpan(0, length), out _, out _))
            {
                return (Name, false, $"a prefix of {length} bytes was read as an artifact");
            }
        }

        return (Name, true, $"{artifact.Length} prefixes, for {host}");
    }

    /// <summary>
    /// Every truncation and every one-byte change is answered; nothing the scan refuses is run.
    /// </summary>
    private static (string, bool, string) EveryDamagedContainerIsAnswered(VmRuntime runtime, VmNativeCompilationResult good)
    {
        const string Name = "machine-code-pipeline/every-damaged-container-is-answered";
        var bytes = good.MachineCodeArtifact!;
        var refused = 0;
        var admitted = 0;

        for (var at = 0; at < bytes.Length; at++)
        {
            if (Verify(runtime, good.Descriptor, bytes[..at]) == "verified")
            {
                return (Name, false, $"a container cut to {at} bytes verified");
            }

            foreach (var change in new byte[] { 0x01, 0x80, 0xFF })
            {
                var damaged = (byte[])bytes.Clone();
                damaged[at] ^= change;
                var answer = Verify(runtime, good.Descriptor, damaged);

                if (answer == "verified")
                {
                    admitted++;
                }
                else if (answer.StartsWith("InvalidArtifact", StringComparison.Ordinal))
                {
                    refused++;
                }
                else
                {
                    return (Name, false, $"byte {at} changed by {change} answered {answer}");
                }
            }
        }

        return (Name, refused > admitted, $"{refused} changes refused; {admitted} change a value and leave a well-formed container");
    }

    private static string? Scan(VmNativeArchitecture architecture, byte[] code, MachineCodeSymbol[] symbols)
    {
        var rows = Array.ConvertAll(symbols, static symbol => new JsNativeSymbolRow(symbol.FunctionIndex, symbol.Offset));
        var result = JsNativeScan.Scan((JsNativeArchitecture)(uint)architecture, code, rows, alignment: 16);
        return result.Accepted ? null : result.Reason;
    }

    private static bool WritersAgree(byte[] written)
    {
        uint U32(int at) => System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(written.AsSpan(at));
        var limits = new MachineCodeLimits(U32(24), U32(28), JsNativeValues.UninitialisedBits);
        var at = 40;
        var constants = new double[U32(at + 8)];
        System.Runtime.InteropServices.MemoryMarshal.Cast<byte, double>(written.AsSpan(at + 12, constants.Length * 8)).CopyTo(constants);
        at += 8 + (int)U32(at + 4);
        var code = written.AsSpan(at + 8, (int)U32(at + 4)).ToArray();
        at += 8 + code.Length;
        var symbols = new MachineCodeSymbol[U32(at + 8)];

        for (var index = 0; index < symbols.Length; index++)
        {
            var row = at + 12 + (index * 12);
            symbols[index] = new MachineCodeSymbol(U32(row), U32(row + 4), U32(row + 8));
        }

        at += 8 + (int)U32(at + 4);
        var entries = new MachineCodeEntry[U32(at + 8)];
        at += 12;

        for (var index = 0; index < entries.Length; index++)
        {
            var length = (int)U32(at + 4);
            entries[index] = new MachineCodeEntry(Encoding.UTF8.GetString(written, at + 8, length), U32(at));
            at += 8 + length;
        }

        return MachineCodeArtifactWriter.Write((VmNativeArchitecture)U32(8), limits, constants, code, symbols, entries)
            .AsSpan().SequenceEqual(written);
    }

    private static byte[] Numeric(string source) => JsCompiler.Compile(
        [new JsScriptUnit("main", source, SliceParseOptions.Script, false, Caller)],
        [],
        new JsCompileRequest(JsFeatureManifest.Numeric)).Artifact!;

    private static VmArtifactDescriptor Descriptor(VmFeatureManifestId manifest) => new(
        JavaScriptProfile.Id, (int)JsFormat.FormatVersion, manifest, default, VmCallerIdentity.FromCanonicalIdentity(Caller));

    private static VmNativeCompilationResult Compile(VmRuntime runtime, byte[] bytecode, string target) =>
        runtime.CompileToMachineCode(new JsNativeCompiler(), Descriptor(JavaScriptProfile.NumericManifest), bytecode, target);

    private static VmRuntime Runtime(MachineCodeScan? scan)
    {
        var ceilings = ImmutableArray.CreateBuilder<VmCeilingSpec>();

        foreach (var dimension in VmBudgetDimensions.All)
        {
            ceilings.Add(dimension == VmBudgetDimension.LiveRuntimes
                ? VmCeilingSpec.AdoptParentRemaining(dimension)
                : VmCeilingSpec.AdoptProfileDefault(dimension));
        }

        var created = VmRuntime.Create(
            VmCatalog.CreateBuilder()
                .Add(JavaScriptProfile.Descriptor)
                .Add(scan is null ? MachineCodeProfile.Descriptor : MachineCodeProfile.DescriptorScanningWith(scan))
                .Build(),
            new VmRuntimeCreationOptions(
                aggregateBudget: null,
                ceilings: ceilings.ToImmutable(),
                maxSuspendedResidency: TimeSpan.FromMinutes(1),
                maxLiveSuspendedOperations: 1,
                guestLoadBounds: VmGuestLoadBoundsSpec.AdoptProfileMaxima,
                externalSuspension: VmExternalSuspensionMode.Disabled,
                capabilities: ImmutableArray<VmCapabilityRegistration>.Empty));

        return created.TryGetRuntime(out var runtime)
            ? runtime
            : throw new InvalidOperationException($"the runtime refused creation: {created.Outcome}/{created.Reason}");
    }

    private static string Verify(VmRuntime runtime, VmArtifactDescriptor descriptor, byte[] bytes)
    {
        var verified = runtime.Verify(in descriptor, bytes, CancellationToken.None);

        if (!verified.TryGetArtifact(out var artifact))
        {
            return $"{verified.Outcome}/{verified.Reason}";
        }

        artifact.Dispose();
        return "verified";
    }

    private static string Interpret(byte[] bytecode)
    {
        using var runtime = Runtime(null);
        return Invoke(runtime, Descriptor(JavaScriptProfile.NumericManifest), bytecode);
    }

    private static string Execute(VmRuntime runtime, VmNativeCompilationResult compiled) =>
        Invoke(runtime, compiled.Descriptor, compiled.MachineCodeArtifact!);

    private static string Invoke(VmRuntime runtime, VmArtifactDescriptor descriptor, byte[] bytes)
    {
        var verified = runtime.Verify(in descriptor, bytes, CancellationToken.None);

        if (!verified.TryGetArtifact(out var artifact))
        {
            return $"{verified.Outcome}/{verified.Reason}";
        }

        using (artifact)
        {
            var instantiated = runtime.Instantiate(artifact, CancellationToken.None);

            if (!instantiated.TryGetInstance(out var instance))
            {
                return $"{instantiated.Outcome}/{instantiated.Reason}";
            }

            using (instance)
            {
                var request = new VmInvocationRequest(new VmUtf8Text("main"u8));
                var result = instance.Invoke(in request, CancellationToken.None);
                return MachineCodeProfile.TryGetCompletion(in result, out var completion)
                        ? completion.Value.ToString("R", CultureInfo.InvariantCulture)
                    : MachineCodeProfile.TryGetFault(in result, out var fault) ? "fault: " + fault.Message
                    : JavaScriptProfile.TryGetWideCompletion(in result, out var value) ? value.Value
                    : $"{result.Outcome}/{result.Reason}";
            }
        }
    }
}
