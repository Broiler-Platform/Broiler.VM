// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.VM.Abstractions;
using Broiler.VM.Emitter.Bytecode;
using Broiler.VM.Emitter.X86;
using Broiler.VM.Ubc;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace Broiler.VM.Composition.Ubc.Fixture;

/// <summary>
/// A family with memory, globals and a table of units, no language: the rows a native form writes from what they state,
/// one that is a routine, and one that states nothing and is left to the loop.
/// </summary>
/// <remarks>
/// An invocation answers its results and a digest of the memory and the globals, and a trap its code, its unit and its
/// offset, so two forms that agree have left the same instance and stopped at the same instruction.
/// </remarks>
internal struct ModuleFamily : IUbcFamily
{
    internal const string Identity = "com.example.module";
    internal const byte Slot = 1, FirstAccess = 130, Size = 153, Get = 160, Set = 164, CallTable = 170, Grow = 171, Note = 172;
    internal const int Globals = 6, TableEntries = 9, PageBytes = 64, MaximumBytes = 2048;

    internal static VmFeatureManifestId Manifest { get; } = VmFeatureManifestId.Parse(Identity + ".manifest");

    internal static UbcSlotType[] Words { get; } = [UbcSlotType.I32, UbcSlotType.I64, UbcSlotType.F32, UbcSlotType.F64];

    internal static UbcPrimitive[] Accesses { get; } =
        [.. Enum.GetValues<UbcPrimitive>().Where(static p => UbcPrimitives.IsDefined(p) && UbcPrimitives.IsRegionAccess(p) && p != UbcPrimitive.RegionSize)];

    internal static UbcFamilyRegistration<ModuleFamily> Registration { get; } =
        new(Identity, [Table()], new Admitting(), authoredUbcContractVersion: 11);

    internal static VmProfileDescriptor Descriptor(UbcForm form) =>
        UbcDescriptors.Build(Registration, OperationsFamily.Declaration(Identity), UbcEmitterSet.Create(form));

    private static UbcInstructionTable Table()
    {
        var rows = new List<UbcInstructionRow>();

        foreach (var (primitive, index) in OperationsFamily.Primitives.Select(static (p, i) => (p, i + 1))
            .Concat(Accesses.Select(static (p, i) => (p, FirstAccess + i))).Append((UbcPrimitive.RegionSize, Size)))
        {
            UbcPrimitives.TryGetSignature(primitive, out var operands, out var results);
            var region = UbcPrimitives.IsRegionAccess(primitive) && primitive != UbcPrimitive.RegionSize;
            rows.Add(new UbcInstructionRow(
                (byte)index, "module." + primitive.ToString().ToLowerInvariant(), region ? UbcOperandShape.U32 : UbcOperandShape.None,
                UbcEffect.Listed(operands, results), UbcTarget.None, UbcInstructionKind.Primitive, primitive: primitive,
                traps: [.. new[] { UbcTrapCode.DivideByZero, UbcTrapCode.IntegerOverflow, UbcTrapCode.InvalidConversion, UbcTrapCode.OutOfBounds }
                    .Where(trap => (UbcPrimitives.TrapsOf(primitive) & trap) != 0)
                    .Select(static trap => new UbcTrapMapping(trap, (ushort)trap))]));
        }

        for (var type = 0; type < Words.Length; type++)
        {
            rows.Add(new UbcInstructionRow(
                (byte)(Get + type), $"module.get{type}", UbcOperandShape.U32, UbcEffect.Listed([], [Words[type]]), UbcTarget.None,
                UbcInstructionKind.Dynamic, inline: UbcInline.WordRead(1)));
            rows.Add(new UbcInstructionRow(
                (byte)(Set + type), $"module.set{type}", UbcOperandShape.U32, UbcEffect.Listed([Words[type]], []), UbcTarget.None,
                UbcInstructionKind.Dynamic, inline: UbcInline.WordWrite(1)));
        }

        rows.Add(new UbcInstructionRow(
            CallTable, "module.calltable", UbcOperandShape.U32, UbcEffect.Signature([UbcSlotType.I32]), UbcTarget.None,
            UbcInstructionKind.Call, inline: UbcInline.TableCall(2, 21, 22, 23)));
        rows.Add(new UbcInstructionRow(
            Grow, "module.grow", UbcOperandShape.None, UbcEffect.Listed([UbcSlotType.I32], [UbcSlotType.I32]), UbcTarget.None,
            UbcInstructionKind.Dynamic, cost: 2, inline: UbcInline.Routine));
        rows.Add(new UbcInstructionRow(
            Note, "module.note", UbcOperandShape.None, UbcEffect.Listed([UbcSlotType.I64], []), UbcTarget.None, UbcInstructionKind.Dynamic, cost: 3, inline: UbcInline.Routine));

        return UbcInstructionTable.TryCreate(
            Identity, 1, Manifest, rows, [],
            [new UbcRegionDeclaration(0, "memory", 1, PageBytes), new UbcRegionDeclaration(1, "globals", 8), new UbcRegionDeclaration(2, "units", 4)],
            [
                new UbcFamilyTrap(1, "divide by zero"), new UbcFamilyTrap(2, "integer overflow"), new UbcFamilyTrap(4, "invalid conversion"),
                new UbcFamilyTrap(8, "out of bounds"), new UbcFamilyTrap(21, "past the table"), new UbcFamilyTrap(22, "no unit"), new UbcFamilyTrap(23, "another type"),
            ],
            canonicaliseNaN: true, out var table, out var defect)
            ? table!
            : throw new InvalidOperationException(defect);
    }

    private sealed class Module(int units)
    {
        internal byte[] Memory { get; set; } = GC.AllocateArray<byte>(PageBytes * 2, pinned: true);

        internal ulong[] Globals { get; } = GC.AllocateArray<ulong>(ModuleFamily.Globals, pinned: true);

        internal int[] Units { get; } = Table(units);

        private static int[] Table(int units)
        {
            var table = GC.AllocateArray<int>(TableEntries, pinned: true);

            for (var entry = 0; entry < table.Length; entry++)
            {
                table[entry] = entry % (units + 1) == units ? -1 : entry % (units + 1);
            }

            return table;
        }

        internal string Digest()
        {
            var hash = 14695981039346656037UL;

            foreach (var value in Memory)
            {
                hash = (hash ^ value) * 1099511628211UL;
            }

            return $"{Memory.Length}:{hash:X16}:{string.Join('/', Globals.Select(static word => word.ToString("X", CultureInfo.InvariantCulture)))}";
        }
    }

    /// <inheritdoc/>
    public static object CreateInstance(UbcInstanceContext context) => new Module(context.Program.Units.Length);

    /// <inheritdoc/>
    public static Array? Region(object instanceState, byte region)
    {
        var module = (Module)instanceState;
        return region switch { 0 => module.Memory, 1 => module.Globals, 2 => module.Units, _ => null };
    }

    /// <inheritdoc/>
    public static UbcRoutine? Routine(byte familyOpcode) => familyOpcode switch
    {
        Grow => Growing,
        Note => static (ref UbcActivation activation, ulong operand) => Handle(ref activation, Note, operand),
        _ => null,
    };

    private static UbcStatus Growing(ref UbcActivation activation, ulong operand)
    {
        var module = (Module)activation.InstanceState!;
        var pages = (uint)activation.Words[activation.WordArgs] % 8;
        var length = module.Memory.Length + ((int)pages * PageBytes);

        // One of the family's own depth, given back at once: what a routine charges is refused where the loop's would be.
        if (!activation.Meter.TryCharge(VmBudgetDimension.CallDepth, 1))
        {
            return UbcStatus.Defect;
        }

        activation.Meter.ReportReleased(VmBudgetDimension.CallDepth, 1);

        if (length > MaximumBytes)
        {
            activation.Words[activation.WordArgs] = uint.MaxValue;
            return UbcStatus.Next;
        }

        if (!activation.Meter.TryCharge(VmBudgetDimension.Fuel, pages + 1UL))
        {
            return UbcStatus.Defect;
        }

        activation.Words[activation.WordArgs] = (uint)(module.Memory.Length / PageBytes);
        var grown = GC.AllocateArray<byte>(length, pinned: true);
        module.Memory.CopyTo(grown, 0);

        // Whoever still reads the old one finds this in it.
        module.Memory.AsSpan().Fill(0xEE);
        module.Memory = grown;
        return UbcStatus.Next;
    }

    /// <inheritdoc/>
    public static UbcStatus Handle(ref UbcActivation activation, byte familyOpcode, ulong operand)
    {
        var module = (Module)activation.InstanceState!;
        var words = activation.Words;
        var at = activation.WordArgs;

        switch (familyOpcode)
        {
            case Grow:
                return Growing(ref activation, operand);

            case Note:
                module.Globals[0] = (module.Globals[0] * 31) + words[at];
                return UbcStatus.Next;

            case >= Get and < Set:
                if (operand >= Globals)
                {
                    return UbcStatus.Defect;
                }

                words[at] = module.Globals[operand];
                return UbcStatus.Next;

            case >= Set and < CallTable:
                if (operand >= Globals)
                {
                    return UbcStatus.Defect;
                }

                module.Globals[operand] = Words[familyOpcode - Set] is UbcSlotType.I32 or UbcSlotType.F32 ? (uint)words[at] : words[at];
                return UbcStatus.Next;

            case CallTable:
                {
                    var program = activation.Program;
                    var named = program.Artifact.Types[(int)operand];
                    var index = (uint)words[at + named.Parameters.Length];

                    if (index >= TableEntries)
                    {
                        return UbcStatus.Trap(21);
                    }

                    var unit = module.Units[index];

                    if (unit < 0)
                    {
                        return UbcStatus.Trap(22);
                    }

                    var signature = program.Units[unit].Signature;

                    if (!signature.Parameters.SequenceEqual(named.Parameters) || !signature.Results.SequenceEqual(named.Results))
                    {
                        return UbcStatus.Trap(23);
                    }

                    activation.CallRequest = new UbcCallRequest(unit);
                    return UbcStatus.Request;
                }

            case >= FirstAccess and <= Size:
                {
                    var primitive = familyOpcode == Size ? UbcPrimitive.RegionSize : Accesses[familyOpcode - FirstAccess];
                    UbcPrimitives.TryGetSignature(primitive, out var operands, out var results);
                    var result = UbcPrimitives.EvaluateRegion(
                        primitive, module.Memory, operands.Length == 0 ? 0 : (uint)words[at], (uint)operand, operands.Length > 1 ? words[at + 1] : 0, (uint)(module.Memory.Length / PageBytes));

                    if (result.Trap != UbcTrapCode.None)
                    {
                        return UbcStatus.Trap((ushort)result.Trap);
                    }

                    if (results.Length != 0)
                    {
                        words[at] = result.Bits;
                    }

                    return UbcStatus.Next;
                }

            default:
                return UbcStatus.Defect;
        }
    }

    /// <inheritdoc/>
    public static void OnLand(ref UbcActivation activation, byte regionKind)
    {
    }

    /// <inheritdoc/>
    public static void OnResume(ref UbcActivation activation, object reason)
    {
    }

    /// <inheritdoc/>
    public static IUbcValuePlane CreateValuePlane(int capacity) => new ProbePlane(capacity);

    /// <inheritdoc/>
    public static bool BindParameters(ref UbcActivation activation, ReadOnlySpan<byte> entryName) => true;

    /// <inheritdoc/>
    public static IVmProfilePayload Completion(ref UbcActivation activation)
    {
        var words = activation.Words.AsSpan(activation.WordArgs, activation.Program.Units[activation.Unit].ResultWords).ToArray();
        return new Answer(string.Join(',', words.Select(static word => word.ToString("X", CultureInfo.InvariantCulture))) + " " + ((Module)activation.InstanceState!).Digest());
    }

    /// <inheritdoc/>
    public static IVmProfilePayload Fault(ref UbcActivation activation, byte familySlot, ushort code) =>
        new Answer($"trap {familySlot}.{code} at {activation.Unit}:{activation.Pc} {((Module)activation.InstanceState!).Digest()}");

    /// <inheritdoc/>
    public static IVmProfilePayload? Uncaught(ref UbcActivation activation) => null;

    /// <inheritdoc/>
    public static IVmProfilePayload? SuspendProjection(ref UbcActivation activation) => null;

    /// <inheritdoc/>
    public static IVmProfilePayload? EntryRefused(object instanceState, ReadOnlySpan<byte> entryName) => null;

    /// <inheritdoc/>
    public static object CaptureValues(IUbcValuePlane plane, int start, int count) => plane;

    /// <inheritdoc/>
    public static void RestoreValues(IUbcValuePlane plane, int start, object captured)
    {
    }

    private sealed class Answer(string text) : IVmProfilePayload
    {
        public VmPayloadIdentity Identity { get; } = new(VmProfileId.Parse(ModuleFamily.Identity), 901, 1);

        public override string ToString() => text;
    }

    private sealed class Admitting : IUbcFamilyVerifier
    {
        public UbcHookAnswer Begin(UbcHookArtifact artifact, out object? familyState)
        {
            familyState = null;
            return UbcHookAnswer.Admit;
        }

        public UbcHookAnswer CheckInstruction(object? familyState, in UbcHookInstruction instruction) => UbcHookAnswer.Admit;

        public UbcHookAnswer End(object? familyState) => UbcHookAnswer.Admit;
    }
}

/// <summary>Random programs of several units that call each other, held to one answer in both forms under every ceiling that can stop them.</summary>
internal static class ModuleChecks
{
    internal static (string, bool, string) RandomModulesAgree(int seeds)
    {
        const string Name = "native-random-modules";
        var form = UbcNativeForms.HostForm!;
        var alone = new UbcInstructionCounts();
        var both = new UbcInstructionCounts();
        var bytecode = ModuleFamily.Descriptor(UbcBytecodeEmitter.Counting(alone));
        var native = ModuleFamily.Descriptor(UbcBytecodeEmitter.NativeForm(UbcNativeForms.Code(form, NativeChecks.Map), both));
        var seen = new SortedDictionary<string, int>(StringComparer.Ordinal);

        for (var seed = 1; seed <= seeds; seed++)
        {
            var random = new Random(seed);
            var program = new RandomModule(random).Write();

            if (!UbcNativeForms.TryCompile(ModuleFamily.Registration, ModuleFamily.Manifest, program, form, out var compiled, out var refusal))
            {
                return (Name, false, $"seed {seed} did not compile: {refusal}");
            }

            foreach (var (dimension, ceiling) in new (VmBudgetDimension, ulong)[]
            {
                (VmBudgetDimension.Fuel, 60_000),
                (VmBudgetDimension.Fuel, (ulong)random.Next(2, 400)),
                (VmBudgetDimension.Fuel, (ulong)random.Next(400, 6000)),
                (VmBudgetDimension.CallDepth, (ulong)random.Next(1, 30)),
            })
            {
                var counted = (alone.Dispatched, both.Emitted + both.Routines + both.Dispatched);
                var expected = Run(bytecode, program, dimension, ceiling);
                var answer = Run(native, compiled, dimension, ceiling);

                if (!string.Equals(expected, answer, StringComparison.Ordinal))
                {
                    return (Name, false, $"seed {seed}, {dimension} {ceiling}: '{expected}' as bytecode, '{answer}' as {form}");
                }

                var kind = expected.StartsWith("trap", StringComparison.Ordinal) ? string.Join(' ', expected.Split(' ')[..2])
                    : expected.StartsWith("Resource", StringComparison.Ordinal) ? expected : "finished";
                seen[kind] = seen.GetValueOrDefault(kind) + 1;

                if (!expected.StartsWith("Resource", StringComparison.Ordinal) &&
                    alone.Dispatched - counted.Dispatched != both.Emitted + both.Routines + both.Dispatched - counted.Item2)
                {
                    return (Name, false, $"seed {seed}, {dimension} {ceiling}: {alone.Dispatched - counted.Dispatched} instructions in the loop, " +
                        $"{both.Emitted + both.Routines + both.Dispatched - counted.Item2} in the native form, which answered {expected}");
                }
            }
        }

        return (Name, seen.Count > 10 && both.Emitted > 0 && both.Dispatched == 0,
            $"{seeds} programs of several units under four ceilings each: {string.Join(", ", seen.Select(static pair => $"{pair.Value} {pair.Key}"))}; " +
            $"{both.Emitted} emitted, {both.Routines} routine, {both.Dispatched} dispatched");
    }

    private static string Run(VmProfileDescriptor descriptor, byte[] program, VmBudgetDimension dimension, ulong ceiling)
    {
        using var runtime = FixtureHost.Runtime(
            limits =>
            {
                limits[(int)VmBudgetDimension.Fuel] = 60_000;
                limits[(int)dimension] = ceiling;
            },
            withProvider: false, descriptor: descriptor);
        var artifact = new VmArtifactDescriptor(
            VmProfileId.Parse(ModuleFamily.Identity), UbcFormat.FormatVersion, ModuleFamily.Manifest, default,
            VmCallerIdentity.FromCanonicalIdentity("composition-ubc-fixture://modules"));
        var verified = runtime.Verify(in artifact, program, default);

        if (!verified.TryGetArtifact(out var handle))
        {
            return $"verification {verified.Outcome}/{verified.Reason}/{verified.Diagnostics.ProfileDiagnosticCode}";
        }

        var instantiated = runtime.Instantiate(handle, default);

        if (!instantiated.TryGetInstance(out var instance))
        {
            return $"instantiation {instantiated.Outcome}/{instantiated.Reason}";
        }

        using (instance)
        {
            // Twice, where the first run leaves the instance usable: what it wrote is what the second one reads.
            var answers = new StringBuilder();

            for (var run = 0; run < 2; run++)
            {
                var request = new VmInvocationRequest(new VmUtf8Text("main"u8));
                var result = instance.Invoke(in request, default);

                if (!result.TryGetPayload<IVmProfilePayload>(out var payload))
                {
                    return $"{result.Outcome} {result.Reason} {result.Diagnostics.ExhaustedDimension}";
                }

                answers.Append(payload).Append(" | ");
            }

            return answers.ToString();
        }
    }

    /// <summary>Units well typed by construction, each free to call any other, itself among them.</summary>
    private sealed class RandomModule(Random random)
    {
        private const uint MaxHeight = 60;
        private readonly List<UbcSlotType> stack = [];
        private readonly List<UbcSlotType> locals = [];
        private readonly List<UbcSignature> types = [];
        private readonly List<UbcJumpTable> tables = [];
        private UbcCodeBuilder code = null!;
        private int unit;
        private int units;
        private int counters;
        private int loops;

        internal byte[] Write()
        {
            units = random.Next(2, 7);
            var rows = new List<UbcUnit>();
            var bytes = new List<byte>();
            types.Add(new UbcSignature([], Slots(3)));

            for (var index = 1; index < units; index++)
            {
                // Some types are one type twice, which a call through the table may not tell apart.
                types.Add(index > 1 && random.Next(3) == 0 ? types[^1] : new UbcSignature(Slots(random.Next(5) == 0 ? 11 : 4), Slots(random.Next(6) == 0 ? 11 : 3)));
            }

            for (unit = 0; unit < units; unit++)
            {
                code = new UbcCodeBuilder((uint)bytes.Count);
                stack.Clear();
                locals.Clear();
                locals.AddRange(types[unit].Parameters);
                var runs = new List<UbcLocalRun>();

                // One or none for some, so that a frame has as few words to clear as a frame can.
                var bare = random.Next(4) == 0;
                var only = random.Next(6);

                foreach (var type in ModuleFamily.Words)
                {
                    var count = bare ? (type == ModuleFamily.Words[only % 4] && only < 4 ? 1 : 0) : random.Next(8) == 0 ? 12 : random.Next(1, 3);
                    runs.Add(new UbcLocalRun((uint)count, type));
                    locals.AddRange(Enumerable.Repeat(type, count));
                }

                counters = locals.Count;
                loops = bare ? random.Next(2) * random.Next(3) : 3;
                runs.Add(new UbcLocalRun((uint)loops, UbcSlotType.I32));
                runs.RemoveAll(static run => run.Count == 0);

                // A frame that holds a value is the loop's to push, and calls from it and to it with it.
                if (random.Next(9) == 0)
                {
                    runs.Add(new UbcLocalRun(1, UbcSlotType.V));
                }

                Block(unit == 0 ? 30 : random.Next(3, 16), 0);

                foreach (var type in types[unit].Results)
                {
                    Push(type);
                }

                code.Emit(UbcOpcode.Return);
                var body = code.ToArray();
                rows.Add(new UbcUnit(
                    (uint)unit, ModuleFamily.Slot, [.. runs], MaxHeight, 0, (uint)bytes.Count, (uint)body.Length, unit == 0 ? UbcUnitFlags.Entry : UbcUnitFlags.None, []));
                bytes.AddRange(body);
            }

            return UbcArtifactWriter.Write(new UbcArtifact(
                new UbcHeader(UbcFormat.FormatVersion, ModuleFamily.Identity, ModuleFamily.Manifest.ToString(), UbcFormat.BytecodeForm, "com.example.fixture", 1),
                [new UbcFamilyEntry(ModuleFamily.Slot, ModuleFamily.Identity, 1, ModuleFamily.Manifest.ToString())],
                [.. types], [.. rows], [.. bytes], [.. tables], [], [new UbcEntry([.. "main"u8], 0)], [], [], null));
        }

        private ImmutableArray<UbcSlotType> Slots(int most) =>
            [.. Enumerable.Range(0, random.Next(most == 11 ? 9 : 0, most + 1)).Select(_ => ModuleFamily.Words[random.Next(4)])];

        private bool Room(int slots) => stack.Count + slots < MaxHeight - 14;

        private void Block(int length, int depth)
        {
            var floor = stack.Count;

            for (var step = 0; step < length; step++)
            {
                switch (random.Next(16))
                {
                    case 0 when depth < loops:
                        Loop(depth);
                        break;

                    case 1 when depth < 5:
                        Table(depth);
                        break;

                    case 2 or 3 when Room(14):
                        Call();
                        break;

                    case 4 or 5 or 6 when Room(3):
                        Access();
                        break;

                    case 7 when Room(2):
                        {
                            var type = random.Next(4);
                            var set = random.Next(2) == 0;

                            if (set)
                            {
                                Push(ModuleFamily.Words[type]);
                                Drop(1);
                            }
                            else
                            {
                                stack.Add(ModuleFamily.Words[type]);
                            }

                            // Now and then one past the last, which is the family's defect in both forms.
                            Family((byte)((set ? ModuleFamily.Set : ModuleFamily.Get) + type), UbcOperandShape.U32,
                                (ulong)(random.Next(300) == 0 ? ModuleFamily.Globals : random.Next(ModuleFamily.Globals)));
                            break;
                        }

                    case 8 when Room(2) && random.Next(3) == 0:
                        Push(UbcSlotType.I32);
                        Family(ModuleFamily.Grow);
                        break;

                    case 9 when Room(2) && random.Next(4) == 0:
                        Push(UbcSlotType.I64);
                        Family(ModuleFamily.Note);
                        Drop(1);
                        break;

                    case 10 when Room(1):
                        Family(ModuleFamily.Size);
                        stack.Add(UbcSlotType.I32);
                        break;

                    case 11 when Room(1):
                        {
                            // Jumped over nearly always.
                            var past = code.NewLabel();
                            Constant(UbcSlotType.I32, random.Next(60) == 0 ? 0UL : 1UL);
                            code.EmitTo(UbcOpcode.JumpIfNonZero, past);
                            code.Emit(UbcOpcode.Trap, random.Next(2) == 0 ? 0UL : 1UL | (4UL << 8));
                            code.Mark(past);
                            break;
                        }

                    case 12 when stack.Count > floor && locals.Contains(stack[^1]):
                        code.Emit(UbcOpcode.LocalSet, (ulong)Local(stack[^1]));
                        Drop(1);
                        break;

                    default:
                        if (Room(3))
                        {
                            Operation();
                        }

                        break;
                }
            }

            while (stack.Count > floor)
            {
                code.Emit(UbcOpcode.Drop);
                Drop(1);
            }
        }

        private void Drop(int count) => stack.RemoveRange(stack.Count - count, count);

        private int Local(UbcSlotType type)
        {
            var fitting = Enumerable.Range(0, locals.Count).Where(index => locals[index] == type).ToArray();
            return fitting[random.Next(fitting.Length)];
        }

        private void Push(UbcSlotType type)
        {
            if (locals.Contains(type) && random.Next(2) == 0)
            {
                code.Emit(UbcOpcode.LocalGet, (ulong)Local(type));
            }
            else
            {
                var edges = FixtureCorpus.EdgesOf(type);
                Constant(type, edges[random.Next(edges.Length)]);
            }

            stack.Add(type);
        }

        private void Constant(UbcSlotType type, ulong bits) => code.Emit(
            type switch { UbcSlotType.I32 => UbcOpcode.ConstI32, UbcSlotType.I64 => UbcOpcode.ConstI64, UbcSlotType.F32 => UbcOpcode.ConstF32, _ => UbcOpcode.ConstF64 }, bits);

        private void Family(byte opcode, UbcOperandShape shape = UbcOperandShape.None, ulong operand = 0) =>
            code.EmitFamily(ModuleFamily.Slot, opcode, shape, operand);

        private void Primitive(UbcPrimitive primitive) =>
            Family((byte)(Array.IndexOf(OperationsFamily.Primitives, primitive) + 1));

        private void Operation()
        {
            UbcPrimitive primitive;

            do
            {
                primitive = OperationsFamily.Primitives[random.Next(OperationsFamily.Primitives.Length)];
            }
            while (UbcPrimitives.TrapsOf(primitive) != UbcTrapCode.None && random.Next(60) != 0);

            UbcPrimitives.TryGetSignature(primitive, out var operands, out var results);

            foreach (var operand in operands)
            {
                Push(operand);
            }

            Primitive(primitive);
            Drop(operands.Length);
            stack.AddRange(results);
        }

        /// <summary>An access that mostly fits, and at the memory's end or past it now and then.</summary>
        private void Access()
        {
            var index = random.Next(ModuleFamily.Accesses.Length);
            var primitive = ModuleFamily.Accesses[index];
            UbcPrimitives.TryGetSignature(primitive, out var operands, out var results);
            var offset = random.Next(5) switch { 0 => (ulong)random.Next(64), _ => 0UL };

            if (random.Next(60) == 0)
            {
                // Any word at all, with an offset that would wrap in thirty-two bits.
                Push(UbcSlotType.I32);
                offset = random.Next(3) == 0 ? uint.MaxValue - (ulong)random.Next(9) : offset;
            }
            else
            {
                Constant(UbcSlotType.I32, (ulong)random.Next(random.Next(25) == 0 ? 130 : 57));
                stack.Add(UbcSlotType.I32);
            }

            if (operands.Length > 1)
            {
                Push(operands[1]);
            }

            Family((byte)(ModuleFamily.FirstAccess + index), UbcOperandShape.U32, offset);
            Drop(operands.Length);
            stack.AddRange(results);
        }

        private void Call()
        {
            // Mostly a later unit, or little would come back.
            var callee = random.Next(5) == 0 ? random.Next(units) : random.Next(unit, units);

            if (callee == unit && random.Next(4) != 0)
            {
                return;
            }

            foreach (var type in types[callee].Parameters)
            {
                Push(type);
            }

            if (random.Next(3) == 0)
            {
                var entry = random.Next(40) == 0 ? random.Next(ModuleFamily.TableEntries + 2) : callee;
                Constant(UbcSlotType.I32, (ulong)entry);
                stack.Add(UbcSlotType.I32);
                Family(ModuleFamily.CallTable, UbcOperandShape.U32, (ulong)callee);
                Drop(1);
            }
            else
            {
                code.Emit(UbcOpcode.Call, (ulong)callee);
            }

            Drop(types[callee].Parameters.Length);
            stack.AddRange(types[callee].Results);
        }

        private void Table(int depth)
        {
            var count = random.Next(1, 5);
            var after = code.NewLabel();
            var targets = new uint[count];
            var table = tables.Count;
            tables.Add(null!);
            Push(UbcSlotType.I32);

            if (random.Next(2) == 0)
            {
                Constant(UbcSlotType.I32, 3);
                Primitive(UbcPrimitive.I32And);
            }

            code.Emit(UbcOpcode.JumpTable, (ulong)table);
            Drop(1);

            for (var arm = 0; arm < count; arm++)
            {
                targets[arm] = code.Offset;
                Block(random.Next(1, 4), depth + 1);
                code.EmitTo(UbcOpcode.Jump, after);
            }

            tables[table] = new UbcJumpTable((uint)unit, [.. targets]);
            code.Mark(after);
        }

        private void Loop(int depth)
        {
            var counter = (ulong)(counters + depth);
            var head = code.NewLabel();
            Constant(UbcSlotType.I32, (ulong)random.Next(1, depth == 0 ? 20 : 5));
            code.Emit(UbcOpcode.LocalSet, counter);
            code.Mark(head);
            Block(random.Next(1, 7), depth + 1);
            code.Emit(UbcOpcode.LocalGet, counter);
            Constant(UbcSlotType.I32, 1);
            Primitive(UbcPrimitive.I32Sub);
            code.Emit(UbcOpcode.LocalTee, counter);
            code.EmitTo(UbcOpcode.JumpIfNonZero, head);
        }
    }
}
