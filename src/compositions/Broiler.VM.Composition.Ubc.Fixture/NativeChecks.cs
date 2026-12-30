// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.InteropServices;
using Broiler.VM.Abstractions;
using Broiler.VM.Emitter.Bytecode;
using Broiler.VM.Emitter.X86;
using Broiler.VM.Profile.MachineCode;
using Broiler.VM.Ubc;
using Com.Example.Tally;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace Broiler.VM.Composition.Ubc.Fixture;

/// <summary>
/// The x86-64 form over families that are no language: what it emits is admitted, damaged bytes are not,
/// and it answers what the bytecode form answers at every fuel ceiling tried.
/// </summary>
internal static class NativeChecks
{
    internal static string Host => UbcNativeForms.HostForm ?? UbcX86Emitter.SystemV;

    internal static UbcForm Form(string identity) => UbcBytecodeEmitter.NativeForm(UbcNativeForms.Code(identity, Map));

    private static readonly VmProfileDescriptor Tally = UbcDescriptors.Build(
        TallyProfile.Registration, TallyProfile.Declaration, UbcEmitterSet.Create(Form(Host)));

    /// <summary>The arming path this image links.</summary>
    internal static UbcMappedCode? Map(ReadOnlySpan<byte> code)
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

    internal static IEnumerable<(string, bool, string)> All()
    {
        yield return EmissionIsDeterministic();
        yield return DamagedEmissionRefused();
        yield return ArmChecks.RenderingsAreAsRetained();

        if (UbcNativeForms.HostForm is null)
        {
            // Said rather than passed over: what follows executes emitted code, and this process cannot.
            Console.WriteLine("SKIP native execution: this process is neither x86-64 nor arm64");
            yield break;
        }

        yield return ProgramCorpus();
        yield return FuelParityOverTheCorpus();
        yield return UnrunnableIsRefused();
        yield return DeferredRunsWhatItsVerifierWrote();
        yield return CountsAddUp();
        yield return StackWalksThrough();
        yield return PrimitivesAgree();
        yield return RandomProgramsAgree(seeds: 3000);
        yield return ModuleChecks.RandomModulesAgree(seeds: 4000);
        yield return PatternChecks.RandomPatternsAgree(seeds: 6000);
        yield return CellRaceChecks.NumbersBesideReferences();
    }

    private static byte[]? Compile(TallyProgram program, string form) => UbcNativeForms.TryCompile(
        TallyProfile.Registration, TallyProfile.Manifest, program.Artifact.AsSpan(), form, out var compiled, out _) ? compiled : null;

    private static (string, bool, string) EmissionIsDeterministic()
    {
        var differing = new List<string>();
        var emitted = 0;

        foreach (var form in UbcNativeForms.Names)
        {
            foreach (var program in TallyPrograms.All)
            {
                if (Compile(program, form) is { } bytes)
                {
                    emitted++;

                    if (!bytes.AsSpan().SequenceEqual(Compile(program, form)))
                    {
                        differing.Add($"{program.Name} under {form}");
                    }
                }
            }
        }

        return ("native-emission-deterministic", differing.Count == 0 && emitted > 0,
            differing.Count == 0 ? $"{emitted} emissions, each written twice alike" : string.Join("; ", differing));
    }

    /// <summary>Every bit of an emission matters: one flipped in any byte of the section is refused, and so is its absence.</summary>
    private static (string, bool, string) DamagedEmissionRefused()
    {
        var program = TallyPrograms.Named("arithmetic");
        var native = Compile(program, Host)!;
        var bytecode = program.Artifact.ToArray();
        using var runtime = FixtureHost.Runtime(descriptor: Tally);

        // The emission is the last section, so the bytes that differ from the bytecode artifact's tail on are its.
        var tried = 0;

        for (var at = bytecode.Length + 16; at < native.Length; at++)
        {
            var damaged = (byte[])native.Clone();
            damaged[at] ^= 0x10;
            tried++;
            var answer = FixtureHost.Transcript(runtime, damaged, program.Entry);

            if (!answer.StartsWith("refused InvalidArtifact", StringComparison.Ordinal))
            {
                return ("native-damaged-emission-refused", false, $"byte {at} of {native.Length} changed and the artifact answered '{answer}'");
            }
        }

        var missing = FixtureHost.Transcript(runtime, FixtureCorpus.WithForm(bytecode, Host), program.Entry);
        var expected = $"refused InvalidArtifact InconsistentStructure {(int)UbcDiagnosticCode.EmissionMissing}";
        return ("native-damaged-emission-refused", string.Equals(missing, expected, StringComparison.Ordinal),
            $"{tried} one-bit changes refused; without its emission the artifact answered '{missing}'");
    }

    private static (string, bool, string) ProgramCorpus()
    {
        var failures = new List<string>();
        var ran = 0;
        var refused = 0;
        using var plain = FixtureHost.Runtime(descriptor: Tally);

        foreach (var program in TallyPrograms.All)
        {
            if (Compile(program, Host) is not { } native)
            {
                // Refused by the walk, as the bytecode form refuses it, or for an instruction that has no native form, by its name.
                _ = UbcNativeForms.TryCompile(TallyProfile.Registration, TallyProfile.Manifest, program.Artifact.AsSpan(), Host, out _, out var refusal);
                var named = refusal.StartsWith("no native form for `", StringComparison.Ordinal);
                refused += named ? 1 : 0;

                if (!named && !program.Expected.StartsWith("refused", StringComparison.Ordinal))
                {
                    failures.Add($"{program.Name} did not compile: {refusal}");
                }

                // Its code left to the verifier, it is refused all the same.
                if (named && Defer(program.Artifact.AsSpan()) is { } left && !FixtureHost.Transcript(plain, left, program.Entry).StartsWith("refused InvalidArtifact", StringComparison.Ordinal))
                {
                    failures.Add($"{program.Name} was refused when compiled and not when verified");
                }

                continue;
            }

            // A runtime for each: what one spends the next does not have.
            using var runtime = FixtureHost.Runtime(descriptor: Tally);
            var transcript = FixtureHost.Transcript(runtime, native, program.Entry);
            ran++;

            if (!string.Equals(transcript, program.Expected, StringComparison.Ordinal))
            {
                failures.Add($"{program.Name}: expected '{program.Expected}', got '{transcript}'");
            }
        }

        return ("native-program-corpus", failures.Count == 0 && ran > 0 && refused > 0, failures.Count == 0
            ? $"{ran} programs answered their transcripts as {Host}; {refused} refused for an instruction with no native form, each by its name"
            : string.Join("; ", failures));
    }

    private static (string, bool, string) FuelParityOverTheCorpus()
    {
        var compared = 0;

        foreach (var program in TallyPrograms.All)
        {
            if (Compile(program, Host) is not { } native)
            {
                continue;
            }

            for (var fuel = 1UL; fuel <= 5000; fuel = fuel < 150 ? fuel + 1 : fuel + 97)
            {
                using var one = FixtureHost.Runtime(limits => limits[(int)VmBudgetDimension.Fuel] = fuel);
                using var two = FixtureHost.Runtime(limits => limits[(int)VmBudgetDimension.Fuel] = fuel, descriptor: Tally);
                var expected = FixtureHost.Transcript(one, program.Artifact.AsSpan(), program.Entry);
                var answer = FixtureHost.Transcript(two, native, program.Entry);
                compared++;

                if (!string.Equals(answer, expected, StringComparison.Ordinal))
                {
                    return ("native-fuel-parity", false, $"{program.Name} at a ceiling of {fuel}: '{expected}' as bytecode, '{answer}' as {Host}");
                }
            }
        }

        return ("native-fuel-parity", true, $"{compared} runs at ceilings from 1 to 5000 gave one verdict in both forms");
    }

    /// <summary>
    /// A program this process cannot run natively is refused when it is instantiated, by the name of the reason,
    /// and before anything of it runs: code of the other convention, and memory that may not be made executable.
    /// </summary>
    private static (string, bool, string) UnrunnableIsRefused()
    {
        const string Refusal = "instantiation ProfileFault UnsatisfiedHostAssumption";
        var other = string.Equals(Host, UbcX86Emitter.Windows, StringComparison.Ordinal) ? UbcX86Emitter.SystemV : UbcX86Emitter.Windows;
        var convention = Answer(Form(other), other);
        var memory = Answer(UbcBytecodeEmitter.NativeForm(UbcNativeForms.Code(Host, static _ => null)), Host);
        return ("native-unrunnable-refused",
            string.Equals(convention, Refusal, StringComparison.Ordinal) && string.Equals(memory, Refusal, StringComparison.Ordinal),
            $"{other} verified here and answered '{convention}'; with no executable memory {Host} answered '{memory}'");

        static string Answer(UbcForm form, string identity)
        {
            var program = TallyPrograms.Named("arithmetic");
            var descriptor = UbcDescriptors.Build(TallyProfile.Registration, TallyProfile.Declaration, UbcEmitterSet.Create(form));
            using var runtime = FixtureHost.Runtime(descriptor: descriptor);
            return FixtureHost.Transcript(runtime, Compile(program, identity)!, program.Entry);
        }
    }

    private static byte[]? Defer(ReadOnlySpan<byte> artifact) =>
        UbcNativeForms.TryDefer(artifact, Host, out var deferred, out _) ? deferred : null;

    /// <summary>An artifact that names the form and carries no code runs the code its verifier wrote, and one that carries a part of some is refused.</summary>
    private static (string, bool, string) DeferredRunsWhatItsVerifierWrote()
    {
        var ran = 0;

        foreach (var program in TallyPrograms.All)
        {
            // One the walk refuses goes on under the form's name, and is refused by the runtime for its own fault; one with no native form is
            // the corpus check's.
            if ((Compile(program, Host) is null && !program.Expected.StartsWith("refused", StringComparison.Ordinal)) ||
                Defer(program.Artifact.AsSpan()) is not { } deferred)
            {
                continue;
            }

            using var runtime = FixtureHost.Runtime(descriptor: Tally);
            var transcript = FixtureHost.Transcript(runtime, deferred, program.Entry);
            ran++;

            if (!string.Equals(transcript, program.Expected, StringComparison.Ordinal))
            {
                return ("native-deferred", false, $"{program.Name}: expected '{program.Expected}', got '{transcript}'");
            }
        }

        var sum = TallyPrograms.Named("arithmetic");
        var whole = Defer(sum.Artifact.AsSpan())!;
        var bytecode = sum.Artifact.Length;
        var tried = 0;

        for (var at = bytecode + 16; at < whole.Length; at++)
        {
            var damaged = (byte[])whole.Clone();
            damaged[at] ^= 0x10;
            tried++;
            using var runtime = FixtureHost.Runtime(descriptor: Tally);
            var answer = FixtureHost.Transcript(runtime, damaged, sum.Entry);

            if (!answer.StartsWith("refused InvalidArtifact", StringComparison.Ordinal))
            {
                return ("native-deferred", false, $"byte {at} of {whole.Length} changed and the artifact answered '{answer}'");
            }
        }

        return ("native-deferred", ran > 0 && tried > 0, $"{ran} programs with their code left to the verifier answered their transcripts; {tried} one-bit changes refused");
    }

    /// <summary>
    /// What emitted code and the loop execute between them is what the loop executes alone, and a run that may
    /// dispatch nothing ends at the first instruction that would be, by name.
    /// </summary>
    private static (string, bool, string) CountsAddUp()
    {
        var emitted = 0L;
        var routine = 0L;
        var ran = 0;

        foreach (var program in TallyPrograms.All)
        {
            if (Compile(program, Host) is not { } native)
            {
                continue;
            }

            var alone = new UbcInstructionCounts();
            var both = new UbcInstructionCounts();
            var one = Run(program.Artifact.ToArray(), program.Entry, UbcBytecodeEmitter.Counting(alone));
            _ = Run(native, program.Entry, UbcBytecodeEmitter.NativeForm(UbcNativeForms.Code(Host, Map), both));

            // Emitted code runs up a lot before it charges it, so a run its fuel ends has counted what it was then refused.
            var ended = one.Contains("exhausted", StringComparison.Ordinal);

            if (alone.Emitted != 0 || both.Dispatched != 0 || (!ended && alone.Dispatched != both.Emitted + both.Routines))
            {
                return ("native-counts", false,
                    $"{program.Name}: {alone.Dispatched} instructions in the loop, {both.Emitted} emitted, {both.Routines} routine and {both.Dispatched} dispatched in the native form");
            }

            emitted += both.Emitted;
            routine += both.Routines;
            ran++;
        }

        return ("native-counts", emitted > 0 && ran > 0,
            $"{emitted} emitted and {routine} routine add up to the loop's own count, program by program, and none was dispatched");

        static string Run(byte[] artifact, string entry, UbcForm form)
        {
            var descriptor = UbcDescriptors.Build(TallyProfile.Registration, TallyProfile.Declaration, UbcEmitterSet.Create(form));
            using var runtime = FixtureHost.Runtime(descriptor: descriptor);
            return FixtureHost.Transcript(runtime, artifact, entry);
        }
    }

    // ---- the machine's stack ------------------------------------------------------------------------

    /// <summary>
    /// Whoever walks the machine's stack comes through an emitted frame to whoever called it: by the chain of frame pointers, which is what a debugger and a profiler have for .NET's own compiled code
    /// outside of Windows, and there by what the system's unwinder is told of the code.
    /// </summary>
    private static (string, bool, string) StackWalksThrough()
    {
        const string Name = "native-stack-walks-through";
        nint start = 0, end = 0;
        var unwound = "no code was mapped";
        var form = UbcBytecodeEmitter.NativeForm(UbcNativeForms.Code(Host, code =>
        {
            var mapped = Map(code);
            (start, end) = mapped is null ? (0, 0) : (mapped.Address, mapped.Address + code.Length);

            if (mapped is not null)
            {
                unwound = Described ? Unwinds(start) : string.Empty;
            }

            return mapped;
        }));

        // mov [rdi], rbp; xor eax, eax; ret, or str x29, [x0]; mov w0, #0; ret
        using var reader = VmNativePage.TryMap(UbcArmEmitter.HostForm is null
            ? [0x48, 0x89, 0x2F, 0x31, 0xC0, 0xC3]
            : [0x1D, 0x00, 0x00, 0xF9, 0x00, 0x00, 0x80, 0x52, 0xC0, 0x03, 0x5F, 0xD6]);

        if (reader is null || !reader.Arm())
        {
            return (Name, false, "no page for the few bytes that read the frame pointer");
        }

        int walks = 0, through = 0, least = int.MaxValue;
        var probe = new FixtureProbe
        {
            Inner = form,
            AtFuel = () =>
            {
                if (Described)
                {
                    return;
                }

                var places = Chained(FramePointer(reader), start, end, out var own);
                var inside = places.FindIndex(place => place > start && place < end);

                // The loop's own charges come from outside of any emitted frame.
                if (start == 0 || inside < 0)
                {
                    return;
                }

                walks++;

                if (own && places.Count - inside > 3 && !places.Skip(inside + Emitted).Any(place => place > start && place < end))
                {
                    through++;
                    least = Math.Min(least, places.Count - inside - 1);
                }
            },
        };

        var program = TallyPrograms.Named("spin");
        using var runtime = FixtureHost.Runtime(limits => limits[(int)VmBudgetDimension.Fuel] = 200_000, descriptor: probe.Descriptor());
        var answer = FixtureHost.Transcript(runtime, Compile(program, Host)!, program.Entry);

        if (unwound.Length != 0)
        {
            return (Name, false, unwound);
        }

        return Described
            ? (Name, true, $"the system unwinds the code from each instruction of its entry and from behind it to the caller, with every register the caller had; the run answered '{answer}'")
            : (Name, through > 0 && through == walks,
                $"{through} of {walks} walks out of a charge of fuel came through one emitted frame to its callers, {(through > 0 ? least : 0)} of them at the least; the run answered '{answer}'");

        // Each frame holds the one before it and, behind that, where it returns to. Frames lie one above the other, and none is as large as a megabyte. The emitted frame has to be one of them:
        // were it none, the chain would go on all the same, and lack its caller. It lies as far above the frame of the routine as the entering routine puts it: a return address and the
        // frame pointer kept under it, and the eighty bytes below its own. An arm64 one is entered by a few instructions that have a frame as well, right above it.
        static List<nint> Chained(nint at, nint start, nint end, out bool own)
        {
            var apart = UbcArmEmitter.HostForm is null ? 16 + 80 : 16;
            var places = new List<nint>();
            own = true;

            while (at != 0 && places.Count < 256)
            {
                places.Add(Marshal.ReadIntPtr(at, IntPtr.Size));
                var before = Marshal.ReadIntPtr(at);

                if (places[^1] > start && places[^1] < end)
                {
                    own = before - at == apart;
                }

                if (before <= at || before - at > 1 << 20 || (before & 7) != 0)
                {
                    break;
                }

                at = before;
            }

            return places;
        }
    }

    // Whether the system is told how the code is unwound, and does it itself.
    private static bool Described => UbcNativeForms.FunctionTableFromEnd != 0;

    // How many frames one entry into emitted code has.
    private static int Emitted => UbcArmEmitter.HostForm is null ? 1 : 2;

    // What the frame pointer holds in whatever calls this, or in whatever calls that where this has no frame of its own.
    private static unsafe nint FramePointer(VmNativePage reader)
    {
        nint held = 0;
        _ = reader.Entry(0)((VmNativeFrame*)&held);

        // Whichever frames are below what is read into are this method's and what it called through, and gone when it returns. An arm64 method always has one.
        while (held != 0 && held <= (nint)(&held))
        {
            held = Marshal.ReadIntPtr(held);
        }

        return held;
    }

    /// <summary>
    /// Has the Windows unwinder go back from the entry of the code at <paramref name="start"/>, over a stack laid out here as the entry would have left it at each of its instructions, and answers what was
    /// wrong, or nothing. The system finds the code's function table itself.
    /// </summary>
    private static unsafe string Unwinds(nint start)
    {
        // Behind how many bytes of the entry how many registers are pushed: rbp, rbx, r12, r13, r14 and r15. Then forty bytes are taken, and rbp is set.
        ReadOnlySpan<(int Behind, int Pushed)> places = [(0, 0), (1, 1), (2, 2), (4, 3), (6, 4), (8, 5), (10, 6), (14, 6), (19, 6), (22, 6)];
        ReadOnlySpan<int> saved = [0xA0, 0x90, 0xD8, 0xE0, 0xE8, 0xF0];
        const int Flags = 0x30, Rsp = 0x98, Rbp = 0xA0, Rip = 0xF8, Bytes = 1232, Return = 40;
        const long Caller = 0x1234_5678_0000;
        var stack = stackalloc long[64];
        var context = (byte*)NativeMemory.AlignedAlloc(Bytes, 16);

        try
        {
            foreach (var (behind, pushed) in places)
            {
                new Span<byte>(context, Bytes).Clear();
                *(uint*)(context + Flags) = 0x0010_000B;

                for (var word = 0; word < 64; word++)
                {
                    stack[word] = 0x7EAD_0000 + word;
                }

                // What is pushed last lies lowest, and a register the code has not pushed yet holds what it held.
                stack[Return] = Caller;

                for (var register = 0; register < saved.Length; register++)
                {
                    *(long*)(context + saved[register]) = 0x5A5A_0000 + register;

                    if (register < pushed)
                    {
                        stack[Return - 1 - register] = 0x5A5A_0000 + register;
                    }
                }

                var below = Return - pushed - (behind >= 14 ? 5 : 0);

                if (behind >= 19)
                {
                    // From here on the frame is found by rbp, wherever rsp is and whatever the registers hold.
                    *(long*)(context + Rbp) = (long)(stack + Return - 1);
                    below -= 6;

                    foreach (var register in saved[1..])
                    {
                        *(long*)(context + register) = -1;
                    }
                }

                *(long*)(context + Rsp) = (long)(stack + below);
                *(long*)(context + Rip) = start + behind;
                var entry = RtlLookupFunctionEntry((ulong)(start + behind), out var begins, 0);

                if (entry == 0 || begins != (ulong)start)
                {
                    return $"the system knows no function table for the code {behind} bytes behind its beginning";
                }

                _ = RtlVirtualUnwind(0, begins, (ulong)(start + behind), entry, context, out _, out _, 0);

                if (*(long*)(context + Rip) != Caller || *(long*)(context + Rsp) != (long)(stack + Return + 1))
                {
                    return $"unwound from {behind} bytes behind its beginning the code was called from {*(long*)(context + Rip):x}, with the stack {(*(long*)(context + Rsp) - (long)(stack + Return + 1)) / 8} words from where it was";
                }

                for (var register = 0; register < saved.Length; register++)
                {
                    if (*(long*)(context + saved[register]) != 0x5A5A_0000 + register)
                    {
                        return $"unwound from {behind} bytes behind its beginning register {register} of those the code saves is {*(long*)(context + saved[register]):x}";
                    }
                }
            }

            return string.Empty;
        }
        finally
        {
            NativeMemory.AlignedFree(context);
        }
    }

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern nint RtlLookupFunctionEntry(ulong at, out ulong start, nint history);

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern unsafe nint RtlVirtualUnwind(uint handler, ulong start, ulong at, nint entry, byte* context, out nint data, out ulong frame, nint pointers);

    // ---- primitives and random programs --------------------------------------------------------------

    /// <summary>
    /// Every primitive over the retained inputs, each as a unit that answers it and - for one that answers
    /// an <c>i32</c> - as one that jumps on it, under both settings of the NaN flag.
    /// </summary>
    private static (string, bool, string) PrimitivesAgree()
    {
        var compared = 0;

        foreach (var manifest in new[] { OperationsFamily.Propagating, OperationsFamily.Canonical })
        {
            var canonical = manifest == OperationsFamily.Canonical;
            using var instance = Open(PrimitiveProgram(manifest), manifest, Form(Host), native: true);

            foreach (var line in FixtureCorpus.PrimitiveCorpus().Split('\n'))
            {
                if (line.Length == 0 || line[0] == '#' || line.StartsWith("WordKeep|", StringComparison.Ordinal))
                {
                    continue;
                }

                var fields = line.Split('|');
                var expected = fields[canonical ? 4 : 3];
                var answer = Invoke(instance, $"{fields[0]}:{fields[1]},{fields[2]}");
                compared++;

                if (!string.Equals(answer, expected, StringComparison.Ordinal))
                {
                    return ("native-primitives", false, $"{line}: answered {answer}, NaN canonicalised {canonical}");
                }

                UbcPrimitives.TryGetSignature(Enum.Parse<UbcPrimitive>(fields[0]), out _, out var results);

                if (results[0] == UbcSlotType.I32 && !expected.StartsWith("trap", StringComparison.Ordinal))
                {
                    var zero = (uint)ulong.Parse(expected, NumberStyles.HexNumber, CultureInfo.InvariantCulture) == 0;
                    var jumped = Invoke(instance, $"{fields[0]}?:{fields[1]},{fields[2]}");
                    var wanted = zero ? "0000000000000000,0000000000000000" : "0000000000000001,0000000000000001";
                    compared++;

                    if (!string.Equals(jumped, wanted, StringComparison.Ordinal))
                    {
                        return ("native-primitives", false, $"{line}: the jumps on it answered {jumped}");
                    }
                }
            }
        }

        return ("native-primitives", true, $"{compared} answers of {OperationsFamily.Primitives.Length} primitives are the table's, bit for bit");
    }

    private static byte[] PrimitiveProgram(VmFeatureManifestId manifest)
    {
        var assembly = new Assembly(manifest);

        for (var index = 0; index < OperationsFamily.Primitives.Length; index++)
        {
            var primitive = OperationsFamily.Primitives[index];
            UbcPrimitives.TryGetSignature(primitive, out var operands, out var results);

            void Apply(UbcCodeBuilder code)
            {
                for (var operand = 0; operand < operands.Length; operand++)
                {
                    code.Emit(UbcOpcode.LocalGet, (ulong)operand);
                }

                code.EmitFamily(OperationsFamily.Slot, (byte)(index + 1), UbcOperandShape.None);
            }

            var plain = assembly.Begin();
            Apply(plain);
            plain.Emit(UbcOpcode.Return);
            assembly.End(primitive.ToString(), plain, operands, results, [], 3);

            if (results[0] == UbcSlotType.I32)
            {
                // Once through each conditional jump, so both senses of the compare are taken and not taken.
                var jumping = assembly.Begin();

                foreach (var jump in new[] { UbcOpcode.JumpIfZero, UbcOpcode.JumpIfNonZero })
                {
                    var taken = jumping.NewLabel();
                    var after = jumping.NewLabel();
                    Apply(jumping);
                    jumping.EmitTo(jump, taken);
                    jumping.Emit(UbcOpcode.ConstI32, jump == UbcOpcode.JumpIfZero ? 1UL : 0UL);
                    jumping.EmitTo(UbcOpcode.Jump, after);
                    jumping.Mark(taken);
                    jumping.Emit(UbcOpcode.ConstI32, jump == UbcOpcode.JumpIfZero ? 0UL : 1UL);
                    jumping.Mark(after);
                }

                jumping.Emit(UbcOpcode.Return);
                assembly.End(primitive + "?", jumping, operands, [UbcSlotType.I32, UbcSlotType.I32], [], 4);
            }
        }

        return assembly.Write();
    }

    /// <summary>
    /// Random programs of words: constants, locals, shuffles, primitives, forward jumps and counted loops.
    /// Each runs in both forms with room to finish, and again at the ceilings around where it finishes.
    /// </summary>
    private static (string, bool, string) RandomProgramsAgree(int seeds)
    {
        var finished = 0;
        var trapped = 0;

        for (var seed = 1; seed <= seeds; seed++)
        {
            var manifest = (seed & 1) == 0 ? OperationsFamily.Propagating : OperationsFamily.Canonical;
            var program = new RandomProgram(seed).Write(manifest);
            var native = Native(program, manifest);
            string? Compare(ulong fuel)
            {
                using var one = Open(program, manifest, UbcBytecodeEmitter.Form, native: false, fuel);
                using var two = Open(native, manifest, Form(Host), native: false, fuel);
                var expected = Invoke(one, "main:0");
                var answer = Invoke(two, "main:0");
                last = expected;
                return string.Equals(expected, answer, StringComparison.Ordinal) ? null : $"seed {seed}, fuel {fuel}: '{expected}' as bytecode, '{answer}' as {Host}";
            }

            foreach (var fuel in new ulong[] { 1_000_000, (ulong)(7 + (seed % 200)), (ulong)(400 + (seed % 3000)) })
            {
                if (Compare(fuel) is { } difference)
                {
                    return ("native-random-programs", false, difference);
                }

                if (fuel == 1_000_000)
                {
                    finished += last.Contains(':') || last.Contains(' ') ? 0 : 1;
                    trapped += last.StartsWith("trap", StringComparison.Ordinal) ? 1 : 0;
                }
            }
        }

        return ("native-random-programs", finished > seeds / 3,
            $"{seeds} programs at three ceilings each: {finished} finished, {trapped} trapped, no answer differed");
    }

    private static string last = string.Empty;

    private static byte[] Native(byte[] program, VmFeatureManifestId manifest) =>
        UbcNativeForms.TryCompile(OperationsFamily.Registration, manifest, program, Host, out var compiled, out var refusal)
            ? compiled
            : throw new InvalidOperationException(refusal);

    private sealed class Opened(VmRuntime runtime, VmInstance instance) : IDisposable
    {
        internal VmInstance Instance { get; } = instance;

        public void Dispose()
        {
            Instance.Dispose();
            runtime.Dispose();
        }
    }

    private static readonly Dictionary<string, VmProfileDescriptor> Descriptors = [];

    private static Opened Open(byte[] program, VmFeatureManifestId manifest, UbcForm form, bool native, ulong fuel = 50_000_000)
    {
        if (!Descriptors.TryGetValue(form.Identity, out var descriptor))
        {
            Descriptors[form.Identity] = descriptor = OperationsFamily.Descriptor(form);
        }

        var runtime = FixtureHost.Runtime(limits => limits[(int)VmBudgetDimension.Fuel] = fuel, withProvider: false, descriptor: descriptor);
        var artifact = OperationsFamily.Artifact(manifest);
        var bytes = native ? Native(program, manifest) : program;
        var verified = runtime.Verify(in artifact, bytes, default);

        if (!verified.TryGetArtifact(out var handle))
        {
            throw new InvalidOperationException($"verification {verified.Outcome}/{verified.Reason}/{verified.Diagnostics.ProfileDiagnosticCode}");
        }

        var instantiated = runtime.Instantiate(handle, default);
        return instantiated.TryGetInstance(out var instance)
            ? new Opened(runtime, instance)
            : throw new InvalidOperationException($"instantiation {instantiated.Outcome}/{instantiated.Reason}");
    }

    private static string Invoke(Opened opened, string entry)
    {
        var request = new VmInvocationRequest(new VmUtf8Text(Encoding.ASCII.GetBytes(entry)));
        var result = opened.Instance.Invoke(in request, default);
        return result.TryGetPayload<IVmProfilePayload>(out var payload) ? payload.ToString()! : $"{result.Outcome} {result.Reason} {result.Diagnostics.ExhaustedDimension}";
    }

    /// <summary>One artifact of the operations family, unit by unit.</summary>
    private sealed class Assembly(VmFeatureManifestId manifest)
    {
        private readonly List<UbcSignature> types = [];
        private readonly List<UbcUnit> units = [];
        private readonly List<UbcEntry> entries = [];
        private readonly List<byte> code = [];

        internal UbcCodeBuilder Begin() => new((uint)code.Count);

        internal void End(string name, UbcCodeBuilder body, ImmutableArray<UbcSlotType> parameters, ImmutableArray<UbcSlotType> results, ImmutableArray<UbcLocalRun> locals, uint height)
        {
            var bytes = body.ToArray();
            types.Add(new UbcSignature(parameters, results));
            entries.Add(new UbcEntry([.. Encoding.ASCII.GetBytes(name)], (uint)units.Count));
            units.Add(new UbcUnit(
                (uint)(types.Count - 1), OperationsFamily.Slot, locals, height, 0, (uint)code.Count, (uint)bytes.Length, UbcUnitFlags.Entry, []));
            code.AddRange(bytes);
        }

        internal byte[] Write() => UbcArtifactWriter.Write(new UbcArtifact(
            new UbcHeader(UbcFormat.FormatVersion, OperationsFamily.Identity, manifest.ToString(), UbcFormat.BytecodeForm, "com.example.fixture", 1),
            [new UbcFamilyEntry(OperationsFamily.Slot, OperationsFamily.Identity, 1, manifest.ToString())],
            [.. types], [.. units], [.. code], [], [], [.. entries], [], [], null));
    }

    /// <summary>One random unit, well typed by construction.</summary>
    private sealed class RandomProgram(int seed)
    {
        private const int LocalsPerType = 2;
        private const int Counters = 3;
        private const uint MaxHeight = 40;
        private static readonly UbcSlotType[] Types = [UbcSlotType.I32, UbcSlotType.I64, UbcSlotType.F32, UbcSlotType.F64];
        private readonly Random random = new(seed);
        private readonly List<UbcSlotType> stack = [];
        private UbcCodeBuilder code = null!;

        internal byte[] Write(VmFeatureManifestId manifest)
        {
            var assembly = new Assembly(manifest);
            code = assembly.Begin();
            Block(40, 0);

            // Whatever is left, and every local, is the answer, so nothing the program did goes unread.
            for (var local = 0; local < Types.Length * LocalsPerType; local++)
            {
                code.Emit(UbcOpcode.LocalGet, (ulong)local);
                stack.Add(Types[local / LocalsPerType]);
            }

            code.Emit(UbcOpcode.Return);
            assembly.End(
                "main", code, [], [.. stack],
                [.. Types.Select(static type => new UbcLocalRun(LocalsPerType, type)), new UbcLocalRun(Counters, UbcSlotType.I32)], MaxHeight);
            return assembly.Write();
        }

        private void Block(int length, int depth)
        {
            var floor = stack.Count;

            for (var step = 0; step < length; step++)
            {
                switch (random.Next(12))
                {
                    case 0 when depth < Counters:
                        Loop(depth);
                        break;

                    case 1:
                        Forward(depth);
                        break;

                    case 2 when stack.Count >= floor + 1:
                        Local(Pop(), set: true);
                        break;

                    case 3 when stack.Count >= floor + 1 && Room(2):
                        code.Emit(UbcOpcode.Dup);
                        stack.Add(stack[^1]);
                        break;

                    case 4 when stack.Count >= floor + 2:
                        code.Emit(UbcOpcode.Swap);
                        (stack[^1], stack[^2]) = (stack[^2], stack[^1]);
                        break;

                    case 5 when stack.Count >= 1 && Room(1):
                        var below = random.Next(stack.Count);
                        code.Emit(UbcOpcode.Pick, (ulong)below);
                        stack.Add(stack[^(below + 1)]);
                        break;

                    case 6 when stack.Count >= floor + 2 && Room(2):
                        code.Emit(UbcOpcode.Dup2);
                        stack.AddRange([stack[^2], stack[^1]]);
                        break;

                    case 7 when Room(4):
                        var type = Types[random.Next(4)];
                        Push(type);
                        Push(type);
                        Push(UbcSlotType.I32);
                        code.Emit(UbcOpcode.Select);
                        stack.RemoveRange(stack.Count - 2, 2);
                        break;

                    case 8 when stack.Count >= floor + 3:
                        code.Emit(UbcOpcode.Squash, 1 | (2 << 8));
                        stack.RemoveAt(stack.Count - 3);
                        break;

                    default:
                        if (Room(3))
                        {
                            Operation();
                        }
                        else if (stack.Count > floor)
                        {
                            code.Emit(UbcOpcode.Drop);
                            _ = Pop();
                        }

                        break;
                }
            }

            while (stack.Count > floor)
            {
                code.Emit(UbcOpcode.Drop);
                _ = Pop();
            }
        }

        private bool Room(int slots) => stack.Count + slots < MaxHeight - 10;

        private UbcSlotType Pop()
        {
            var type = stack[^1];
            stack.RemoveAt(stack.Count - 1);
            return type;
        }

        private void Local(UbcSlotType type, bool set) => code.Emit(
            set ? UbcOpcode.LocalSet : UbcOpcode.LocalGet, (ulong)((Array.IndexOf(Types, type) * LocalsPerType) + random.Next(LocalsPerType)));

        private void Push(UbcSlotType type)
        {
            if (random.Next(2) == 0)
            {
                Local(type, set: false);
            }
            else
            {
                var edges = FixtureCorpus.EdgesOf(type);
                code.Emit(
                    type switch { UbcSlotType.I32 => UbcOpcode.ConstI32, UbcSlotType.I64 => UbcOpcode.ConstI64, UbcSlotType.F32 => UbcOpcode.ConstF32, _ => UbcOpcode.ConstF64 },
                    edges[random.Next(edges.Length)]);
            }

            stack.Add(type);
        }

        private void Operation()
        {
            int index;
            UbcPrimitive primitive;

            // Mostly the primitives that cannot trap, or no program would live to its end.
            do
            {
                index = random.Next(OperationsFamily.Primitives.Length);
                primitive = OperationsFamily.Primitives[index];
            }
            while (UbcPrimitives.TrapsOf(primitive) != UbcTrapCode.None && random.Next(40) != 0);

            UbcPrimitives.TryGetSignature(primitive, out var operands, out var results);

            foreach (var operand in operands)
            {
                Push(operand);
            }

            code.EmitFamily(OperationsFamily.Slot, (byte)(index + 1), UbcOperandShape.None);
            stack.RemoveRange(stack.Count - operands.Length, operands.Length);
            stack.AddRange(results);
        }

        private void Forward(int depth)
        {
            var after = code.NewLabel();
            Push(UbcSlotType.I32);
            code.EmitTo(random.Next(2) == 0 ? UbcOpcode.JumpIfZero : UbcOpcode.JumpIfNonZero, after);
            _ = Pop();
            Block(random.Next(1, 6), depth + 1);
            code.Mark(after);
        }

        private void Loop(int depth)
        {
            var counter = (ulong)((Types.Length * LocalsPerType) + depth);
            var head = code.NewLabel();
            code.Emit(UbcOpcode.ConstI32, (ulong)random.Next(1, depth == 0 ? 60 : 8));
            code.Emit(UbcOpcode.LocalSet, counter);
            code.Mark(head);
            Block(random.Next(1, 8), depth + 1);
            code.Emit(UbcOpcode.LocalGet, counter);
            code.Emit(UbcOpcode.ConstI32, 1);
            code.EmitFamily(OperationsFamily.Slot, (byte)(Array.IndexOf(OperationsFamily.Primitives, UbcPrimitive.I32Sub) + 1), UbcOperandShape.None);
            code.Emit(UbcOpcode.LocalTee, counter);
            code.EmitTo(UbcOpcode.JumpIfNonZero, head);
        }
    }
}
