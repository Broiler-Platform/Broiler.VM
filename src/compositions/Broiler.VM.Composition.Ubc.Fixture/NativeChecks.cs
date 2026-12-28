// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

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
    internal static string Host => UbcX86Emitter.HostForm ?? UbcX86Emitter.SystemV;

    internal static UbcForm Form(string identity) => UbcBytecodeEmitter.NativeForm(UbcX86Emitter.Code(identity, Map));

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
            return new UbcMappedCode(page, page.At(0));
        }

        page.Dispose();
        return null;
    }

    internal static IEnumerable<(string, bool, string)> All()
    {
        yield return EmissionIsDeterministic();
        yield return DamagedEmissionRefused();

        if (UbcX86Emitter.HostForm is null)
        {
            // Said rather than passed over: what follows executes emitted code, and this process cannot.
            Console.WriteLine("SKIP native execution: this process is not x86-64");
            yield break;
        }

        yield return ProgramCorpus();
        yield return FuelParityOverTheCorpus();
        yield return UnrunnableIsRefused();
        yield return DeferredRunsWhatItsVerifierWrote();
        yield return CountsAddUp();
        yield return PrimitivesAgree();
        yield return RandomProgramsAgree(seeds: 3000);
        yield return ModuleChecks.RandomModulesAgree(seeds: 4000);
        yield return CellRaceChecks.NumbersBesideReferences();
    }

    private static byte[]? Compile(TallyProgram program, string form) => UbcX86Emitter.TryCompile(
        TallyProfile.Registration, TallyProfile.Manifest, program.Artifact.AsSpan(), form, out var compiled, out _) ? compiled : null;

    private static (string, bool, string) EmissionIsDeterministic()
    {
        var differing = new List<string>();
        var emitted = 0;

        foreach (var form in new[] { UbcX86Emitter.SystemV, UbcX86Emitter.Windows })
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
        var program = TallyPrograms.Named("sum");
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
        var guest = Guest();

        foreach (var program in TallyPrograms.All)
        {
            if (Compile(program, Host) is not { } native)
            {
                // Refused by the walk, as the bytecode form refuses it.
                if (!program.Expected.StartsWith("refused", StringComparison.Ordinal))
                {
                    failures.Add($"{program.Name} did not compile");
                }

                continue;
            }

            using var runtime = FixtureHost.Runtime(descriptor: Tally, guest: guest);
            var transcript = FixtureHost.Transcript(runtime, native, program.Entry);
            ran++;

            if (!string.Equals(transcript, program.Expected, StringComparison.Ordinal))
            {
                failures.Add($"{program.Name}: expected '{program.Expected}', got '{transcript}'");
            }
        }

        return ("native-program-corpus", failures.Count == 0, failures.Count == 0
            ? $"{ran} programs answered their transcripts as {Host}"
            : string.Join("; ", failures));
    }

    private static byte[] Guest() => UbcX86Emitter.TryCompile(
        TallyProfile.Registration, TallyProfile.Manifest, TallyPrograms.Guest.AsSpan(), Host, out var compiled, out var refusal)
        ? compiled
        : throw new InvalidOperationException(refusal);

    private static (string, bool, string) FuelParityOverTheCorpus()
    {
        var guest = Guest();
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
                using var two = FixtureHost.Runtime(limits => limits[(int)VmBudgetDimension.Fuel] = fuel, descriptor: Tally, guest: guest);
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
        var memory = Answer(UbcBytecodeEmitter.NativeForm(UbcX86Emitter.Code(Host, static _ => null)), Host);
        return ("native-unrunnable-refused",
            string.Equals(convention, Refusal, StringComparison.Ordinal) && string.Equals(memory, Refusal, StringComparison.Ordinal),
            $"{other} verified here and answered '{convention}'; with no executable memory {Host} answered '{memory}'");

        static string Answer(UbcForm form, string identity)
        {
            var program = TallyPrograms.Named("sum");
            var descriptor = UbcDescriptors.Build(TallyProfile.Registration, TallyProfile.Declaration, UbcEmitterSet.Create(form));
            using var runtime = FixtureHost.Runtime(descriptor: descriptor);
            return FixtureHost.Transcript(runtime, Compile(program, identity)!, program.Entry);
        }
    }

    private static byte[]? Defer(ReadOnlySpan<byte> artifact) =>
        UbcX86Emitter.TryDefer(artifact, Host, out var deferred, out _) ? deferred : null;

    /// <summary>An artifact that names the form and carries no code runs the code its verifier wrote, and one that carries a part of some is refused.</summary>
    private static (string, bool, string) DeferredRunsWhatItsVerifierWrote()
    {
        var guest = Defer(TallyPrograms.Guest.AsSpan());
        var ran = 0;

        foreach (var program in TallyPrograms.All)
        {
            // One the walk refuses goes on under the form's name, and is refused by the runtime for its own fault.
            if (Defer(program.Artifact.AsSpan()) is not { } deferred)
            {
                continue;
            }

            using var runtime = FixtureHost.Runtime(descriptor: Tally, guest: guest);
            var transcript = FixtureHost.Transcript(runtime, deferred, program.Entry);
            ran++;

            if (!string.Equals(transcript, program.Expected, StringComparison.Ordinal))
            {
                return ("native-deferred", false, $"{program.Name}: expected '{program.Expected}', got '{transcript}'");
            }
        }

        var sum = TallyPrograms.Named("sum");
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
        var dispatched = 0L;
        var refused = 0;
        var clean = 0;

        foreach (var program in TallyPrograms.All)
        {
            if (Compile(program, Host) is not { } native)
            {
                continue;
            }

            var alone = new UbcInstructionCounts();
            var both = new UbcInstructionCounts();
            var strict = new UbcInstructionCounts(refusesDispatched: true);
            var one = Run(program.Artifact.ToArray(), program.Entry, UbcBytecodeEmitter.Counting(alone), TallyPrograms.Guest.ToArray());
            _ = Run(native, program.Entry, UbcBytecodeEmitter.NativeForm(UbcX86Emitter.Code(Host, Map), both), Guest());
            var three = Run(native, program.Entry, UbcBytecodeEmitter.NativeForm(UbcX86Emitter.Code(Host, Map), strict), Guest());

            // Emitted code runs up a lot before it charges it, so a run its fuel ends has counted what it was then refused.
            var ended = one.Contains("exhausted", StringComparison.Ordinal);

            if (alone.Emitted != 0 || (!ended && alone.Dispatched != both.Emitted + both.Routines + both.Dispatched))
            {
                return ("native-counts", false,
                    $"{program.Name}: {alone.Dispatched} instructions in the loop, {both.Emitted} emitted, {both.Routines} routine and {both.Dispatched} dispatched in the native form");
            }

            // The strict run ends early exactly where the counted one dispatched something, and names one of those.
            var table = TallyProfile.Registration.Tables[0];

            if (strict.HasRefused != (both.Dispatched != 0) ||
                (!strict.HasRefused && !string.Equals(one, three, StringComparison.Ordinal)) ||
                (strict.HasRefused && (!both.ByName(table).Any(row => row.Dispatched && string.Equals(row.Name, strict.RefusedName(table), StringComparison.Ordinal)) ||
                    strict.Dispatched != 0)))
            {
                return ("native-counts", false, $"{program.Name}: {both.Dispatched} dispatched, and the run that may dispatch none answered '{three}'");
            }

            emitted += both.Emitted;
            routine += both.Routines;
            dispatched += both.Dispatched;
            refused += strict.HasRefused ? 1 : 0;
            clean += strict.HasRefused ? 0 : 1;
        }

        return ("native-counts", emitted > 0 && dispatched > 0 && refused > 0,
            $"{emitted} emitted, {routine} routine and {dispatched} dispatched add up to the loop's own count, program by program; " +
            $"{refused} programs refused by name where nothing may be dispatched, {clean} not");

        static string Run(byte[] artifact, string entry, UbcForm form, byte[] guest)
        {
            var descriptor = UbcDescriptors.Build(TallyProfile.Registration, TallyProfile.Declaration, UbcEmitterSet.Create(form));
            using var runtime = FixtureHost.Runtime(descriptor: descriptor, guest: guest);
            return FixtureHost.Transcript(runtime, artifact, entry);
        }
    }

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
        UbcX86Emitter.TryCompile(OperationsFamily.Registration, manifest, program, Host, out var compiled, out var refusal)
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
