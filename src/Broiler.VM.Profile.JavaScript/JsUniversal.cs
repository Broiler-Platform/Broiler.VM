// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   70
// Annotated:        70/70
// Exempt:           18
// Human-reviewed:   0/70
// IP risk:          Low
// Security risk:    Critical
// Criteria:         19/18
// Resource impact:  3/10 max
// Unverified:       70
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;
using System.Threading;
using Broiler.VM.Abstractions;
using Broiler.VM.Profile.JavaScript.Format;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>JavaScript as a family of the universal bytecode: its table, and the translation of an artifact onto it.</summary>
/// <remarks>
/// <para>
/// <b>One instruction becomes one instruction.</b> A row of this table is a <see cref="JsOpcode"/> under its
/// own byte, with the operand shape and the stack effect <see cref="JsOpcodes"/> gives it, so the table is
/// derived from the format and cannot disagree with it. The stack shuffles and the unconditional jump are the
/// common family's own instructions. Code no path reaches is left out, because the walk refuses it.
/// </para>
/// <para>
/// <b>The artifact it was translated from travels in the FamilyData section, whole.</b> Constants, names,
/// functions, scopes, modules and positions are read from there by this profile's own verifier, and the
/// translation is made again and compared, so the code the universal walk admitted is the code that verifier
/// judged.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=E23BB1
// Broiler-Human:        PENDING
public static class JsUniversal
{
    /// <summary>The slot the family takes in its artifacts.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=296103
    // Broiler-Human:        PENDING
    internal const byte Slot = 1;

    /// <summary>The version of the table below.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=02279F
    // Broiler-Human:        PENDING
    internal const uint TableVersion = 1;

    /// <summary>The translator's version: it moves whenever a program's translation does.</summary>
    /// <remarks>Version 2 writes a typed body only for a function whose loops are arithmetic nearly throughout.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2D8A9B
    // Broiler-Human:        PENDING
    private const uint TranslatorVersion = 2;

    // Three JavaScript instructions have an effect their operand decides otherwise than by counting, and
    // one effect to a row is the table's rule: the other effect is a row under a byte no opcode takes.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C13523
    // Broiler-Human:        PENDING
    internal const byte NewDerivedClass = 0xE0;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F5FD35
    // Broiler-Human:        PENDING
    internal const byte DisposeEndCompleting = 0xE1;

    /// <summary>The table of <c>broiler.javascript.wide</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=2CDECC
    // Broiler-Human:        PENDING
    public static UbcInstructionTable Table { get; } = BuildTable();

    /// <summary>
    /// Translates a <c>broiler.javascript.wide</c> bytecode artifact into universal bytecode in the bytecode
    /// form, or says why not.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=0E650D
    // Broiler-Human:        PENDING
    public static bool TryTranslate(ReadOnlySpan<byte> artifact, out byte[] universal, out string refusal)
    {
        universal = [];

        if (!JsArtifactReader.TryRead(artifact, out var image, out refusal))
        {
            return false;
        }

        if (!string.Equals(image.ManifestId, JsFormat.ManifestId, StringComparison.Ordinal))
        {
            refusal = $"the artifact names `{image.ManifestId}`, and only `{JsFormat.ManifestId}` has a universal table";
            return false;
        }

        if (!TryTranslate(image, out var code, out refusal))
        {
            return false;
        }

        universal = UbcArtifactWriter.Write(new UbcArtifact(
            new UbcHeader(
                UbcFormat.FormatVersion, JavaScriptProfile.Id.ToString(), JsFormat.ManifestId, UbcFormat.BytecodeForm, "broiler.javascript.translator", TranslatorVersion),
            [new UbcFamilyEntry(Slot, JavaScriptProfile.Id.ToString(), TableVersion, JsFormat.ManifestId)],
            [new UbcSignature([], [])],
            code.Units,
            code.Code,
            [],
            code.Regions,
            code.Entries,
            [],
            [new UbcFamilyData(Slot, [.. artifact])],
            null));
        return true;
    }

    /// <summary>The code, units, regions and entries an artifact translates to, and the map between the two codes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=FF8B6D
    // Broiler-Falsified-If: two calls over one image answer different code, or a reachable instruction is left out
    // Broiler-Human:        PENDING
    internal static bool TryTranslate(JsArtifactImage image, out JsUniversalCode translated, out string refusal)
    {
        translated = null!;
        var source = image.Code;
        var code = new List<byte>(source.Length + (source.Length / 2));
        var units = ImmutableArray.CreateBuilder<UbcUnit>(image.Functions.Count);
        var regions = ImmutableArray.CreateBuilder<UbcRegion>();
        var indexOf = new int[source.Length];
        var offsetOf = new int[source.Length];
        var sourceOf = new List<int>(source.Length);
        var heights = new int[source.Length];
        Array.Fill(indexOf, -1);
        Array.Fill(offsetOf, -1);
        Array.Fill(heights, -1);
        var entered = new bool[image.Functions.Count];
        var pads = new List<JsUniversalPad>();
        var rowsFrom = new int[image.Functions.Count];

        foreach (var (_, function) in image.Entries)
        {
            entered[function] = true;
        }

        for (var unit = 0; unit < image.Functions.Count; unit++)
        {
            var row = image.Functions[unit];
            var start = (int)row.CodeOffset;
            var end = start + (int)row.CodeLength;
            var own = new List<JsExceptionRegionRow>();

            foreach (var region in image.ExceptionRegions)
            {
                if (region.FunctionIndex == (uint)unit)
                {
                    own.Add(region);
                }
            }

            if (!TryReach(source, start, end, own, heights, out var highest, out refusal))
            {
                refusal = "code unit " + unit + ": " + refusal;
                return false;
            }

            var from = code.Count;
            var fixes = new List<(int At, int Target)>();
            var count = 0;
            UbcLocalRun[] locals = [];

            // THE TYPED BODY COMES FIRST, behind a test of the parameters it assumes to be Numbers, and the
            // untyped one after it for a call that brings anything else. Nothing resumes into or lands in a
            // function that has one, so the only way in is its first instruction.
            if (JsUniversalTyping.TryType(image, unit, heights, out var typed))
            {
                locals = typed.Locals();
                var misses = new List<int>();

                foreach (var parameter in typed.Assumed)
                {
                    code.AddRange([UbcFormat.FamilyPrefixBase + Slot, JsUniversalTyping.IsNumberParameter, (byte)parameter, (byte)(parameter >> 8)]);
                    code.Add((byte)UbcOpcode.JumpIfZero);
                    misses.Add(code.Count);
                    code.AddRange([0, 0, 0, 0]);
                }

                while (sourceOf.Count < code.Count)
                {
                    sourceOf.Add(-1);
                }

                _ = typed.Write(code, sourceOf);
                indexOf[start] = 0;
                highest += 3;

                if (misses.Count == 0)
                {
                    rowsFrom[unit] = int.MaxValue;

                    // Nothing is assumed, so nothing can miss, and an untyped body would be reached by nothing.
                    units.Add(new UbcUnit(
                        0, Slot, [.. locals], (uint)highest, (uint)highest, (uint)from, (uint)(code.Count - from),
                        entered[unit] ? UbcUnitFlags.Entry : UbcUnitFlags.None, []));
                    continue;
                }

                foreach (var miss in misses)
                {
                    System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(
                        System.Runtime.InteropServices.CollectionsMarshal.AsSpan(code)[miss..], (uint)code.Count);
                }
            }

            rowsFrom[unit] = code.Count;

            for (var at = start; at < end; at++)
            {
                if (heights[at] < 0)
                {
                    continue;
                }

                indexOf[at] = locals.Length != 0 && at == start ? 0 : count;
                count++;
                offsetOf[at] = code.Count;
                var first = code.Count;
                Write(source, at, code, fixes);

                while (sourceOf.Count < code.Count)
                {
                    sourceOf.Add(sourceOf.Count == first ? at : -1);
                }
            }

            foreach (var (at, target) in fixes)
            {
                System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(
                    System.Runtime.InteropServices.CollectionsMarshal.AsSpan(code)[at..], (uint)offsetOf[target]);
            }

            var bodyEnd = code.Count;
            var landings = new SortedSet<uint>();

            foreach (var region in own)
            {
                var first = Next(heights, (int)region.TryStart, end);
                var last = Next(heights, (int)region.TryEnd, end);

                // A region no reachable instruction is in catches nothing.
                if (first >= last || first >= (int)region.TryEnd)
                {
                    continue;
                }

                var lowest = (int)region.StackHeight;

                for (var at = first; at < last; at++)
                {
                    lowest = heights[at] < 0 ? lowest : Math.Min(lowest, heights[at]);
                }

                var handler = offsetOf[region.HandlerOffset];

                if (lowest < (int)region.StackHeight)
                {
                    // THE LOWERING DECLARES A HANDLER DEEPER THAN THE CODE IT COVERS KEEPS, where a pattern
                    // nests in a pattern, and the engine leaves whatever stood in the slots between. The walk
                    // wants a height every covered instruction holds, so the landing is on a pad that fills
                    // those slots with undefined and goes on to the handler.
                    var pad = code.Count;

                    for (var slot = lowest; slot < (int)region.StackHeight; slot++)
                    {
                        code.Add((byte)(UbcFormat.FamilyPrefixBase + Slot));
                        code.Add((byte)JsOpcode.LoadUndefined);
                        code.Add((byte)UbcOpcode.Swap);
                    }

                    code.Add((byte)UbcOpcode.Jump);

                    for (var shift = 0; shift < 32; shift += 8)
                    {
                        code.Add((byte)(handler >> shift));
                    }

                    pads.Add(new JsUniversalPad((int)region.TryStart, (int)region.TryEnd, (int)region.HandlerOffset, pad, lowest, (int)region.StackHeight));
                    handler = pad;
                }

                landings.Add((uint)handler);
                regions.Add(new UbcRegion(
                    (uint)unit, (uint)offsetOf[first], last < end ? (uint)offsetOf[last] : (uint)bodyEnd, (uint)handler, 0, (uint)lowest,
                    (byte)region.Kind));
            }

            while (sourceOf.Count < code.Count)
            {
                sourceOf.Add(-1);
            }

            units.Add(new UbcUnit(
                0, Slot, [.. locals], locals.Length == 0 ? 0 : (uint)highest, (uint)highest, (uint)from, (uint)(code.Count - from),
                entered[unit] ? UbcUnitFlags.Entry : UbcUnitFlags.None, [.. landings]));
        }

        var entries = ImmutableArray.CreateBuilder<UbcEntry>(image.Entries.Count);

        foreach (var (name, function) in image.Entries)
        {
            entries.Add(new UbcEntry([.. Encoding.UTF8.GetBytes(name)], function));
        }

        translated = new JsUniversalCode(
            [.. code], units.MoveToImmutable(), regions.ToImmutable(), entries.MoveToImmutable(), indexOf, offsetOf, [.. sourceOf], [.. pads], rowsFrom);
        refusal = string.Empty;
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=163387
    // Broiler-Human:        PENDING
    private static int Next(int[] heights, int at, int end)
    {
        while (at < end && heights[at] < 0)
        {
            at++;
        }

        return at;
    }

    /// <summary>Marks every instruction some path reaches with its operand height, and finds the greatest.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=A192EA
    // Broiler-Falsified-If: an instruction control can reach keeps no height
    // Broiler-Human:        PENDING
    private static bool TryReach(
        byte[] code, int start, int end, List<JsExceptionRegionRow> regions, int[] heights, out int highest, out string refusal)
    {
        var pending = new Stack<(int At, int Height)>();
        var landed = new bool[regions.Count];
        highest = 0;
        pending.Push((start, 0));

        while (true)
        {
            while (pending.TryPop(out var next))
            {
                var (at, height) = next;

                while (true)
                {
                    if (at < start || at >= end || !JsOpcodes.IsDefined(code[at]) ||
                        at + JsOpcodes.InstructionWidth((JsOpcode)code[at]) > end)
                    {
                        refusal = "no instruction begins at " + at;
                        return false;
                    }

                    highest = Math.Max(highest, height);

                    if (heights[at] >= 0)
                    {
                        break;
                    }

                    heights[at] = height;
                    var opcode = (JsOpcode)code[at];
                    var operand = JsOpcodes.Shape(opcode) == JsOperandShape.None ? 0 : JsOperandReads.Operand(code, at, opcode);
                    JsOpcodes.TryDescribe(opcode, operand, out var pops, out var pushes);

                    if (height < pops)
                    {
                        refusal = "the instruction at " + at + " pops more than its stack holds";
                        return false;
                    }

                    if (JsOpcodes.HasCodeTarget(opcode))
                    {
                        // A stepping instruction leaves nothing on its taken edge, and no other branch pushes.
                        pending.Push(((int)Math.Min(operand, int.MaxValue), height - pops));
                    }

                    if (JsOpcodes.IsTerminal(opcode))
                    {
                        break;
                    }

                    height += pushes - pops;
                    at += JsOpcodes.InstructionWidth(opcode);
                }
            }

            // A handler is reached once anything its region covers is, and may bring another region to life.
            for (var index = 0; index < landed.Length; index++)
            {
                var region = regions[index];

                if (!landed[index] && region.TryStart >= (uint)start && region.TryEnd <= (uint)end &&
                    Next(heights, (int)region.TryStart, (int)region.TryEnd) < (int)region.TryEnd)
                {
                    landed[index] = true;
                    pending.Push(((int)Math.Min(region.HandlerOffset, int.MaxValue), (int)region.StackHeight + 1));
                }
            }

            if (pending.Count == 0)
            {
                refusal = string.Empty;
                return true;
            }
        }
    }

    /// <summary>The common instruction <paramref name="opcode"/> is written as, or null for one that is a row of the family's.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=28D5C9
    // Broiler-Human:        PENDING
    internal static UbcOpcode? CommonOf(JsOpcode opcode) => opcode switch
    {
        JsOpcode.Nop => UbcOpcode.Nop,
        JsOpcode.Pop => UbcOpcode.Drop,
        JsOpcode.Duplicate => UbcOpcode.Dup,
        JsOpcode.DuplicateTwo => UbcOpcode.Dup2,
        JsOpcode.Swap => UbcOpcode.Swap,
        JsOpcode.Jump => UbcOpcode.Jump,
        _ => null,
    };

    /// <summary>Writes the instruction at <paramref name="at"/>, noting where a code target is to be patched.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=1DD974
    // Broiler-Falsified-If: an instruction is written with another opcode or operand than the JavaScript instruction at its offset has
    // Broiler-Human:        PENDING
    private static void Write(byte[] source, int at, List<byte> code, List<(int At, int Target)> fixes)
    {
        var opcode = (JsOpcode)source[at];

        switch (opcode)
        {
            case JsOpcode.Nop: code.Add((byte)UbcOpcode.Nop); return;
            case JsOpcode.Pop: code.Add((byte)UbcOpcode.Drop); return;
            case JsOpcode.Duplicate: code.Add((byte)UbcOpcode.Dup); return;
            case JsOpcode.DuplicateTwo: code.Add((byte)UbcOpcode.Dup2); return;
            case JsOpcode.Swap: code.Add((byte)UbcOpcode.Swap); return;
            case JsOpcode.Jump: code.Add((byte)UbcOpcode.Jump); break;
            default:
                code.Add((byte)(UbcFormat.FamilyPrefixBase + Slot));
                code.Add(opcode switch
                {
                    JsOpcode.NewClass when (source[at + 1] & JsOpcodes.ClassIsDerived) != 0 => NewDerivedClass,
                    JsOpcode.DisposeEnd when source[at + 1] != 0 => DisposeEndCompleting,
                    _ => (byte)opcode,
                });
                break;
        }

        if (JsOpcodes.HasCodeTarget(opcode))
        {
            fixes.Add((code.Count, (int)JsOperandReads.Operand(source, at, opcode)));
        }

        for (var index = 1; index < JsOpcodes.InstructionWidth(opcode); index++)
        {
            code.Add(source[at + index]);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=55C347
    // Broiler-Falsified-If: a row has another shape or effect than the format gives its instruction
    // Broiler-Human:        PENDING
    private static UbcInstructionTable BuildTable()
    {
        var rows = new List<UbcInstructionRow>();

        for (var value = 0; value < 256; value++)
        {
            var opcode = (JsOpcode)value;

            if (!JsOpcodes.IsDefined((byte)value) ||
                opcode is JsOpcode.Nop or JsOpcode.Pop or JsOpcode.Duplicate or JsOpcode.DuplicateTwo or JsOpcode.Swap or JsOpcode.Jump)
            {
                continue;
            }

            rows.Add(Row((byte)value, opcode, 0));
        }

        rows.Add(Row(NewDerivedClass, JsOpcode.NewClass, JsOpcodes.ClassIsDerived));
        rows.Add(Row(DisposeEndCompleting, JsOpcode.DisposeEnd, 1));

        ImmutableArray<UbcSlotType> none = [];
        ImmutableArray<UbcSlotType> v = [UbcSlotType.V];
        ImmutableArray<UbcSlotType> f64 = [UbcSlotType.F64];
        ImmutableArray<UbcSlotType> i32 = [UbcSlotType.I32];
        ImmutableArray<UbcSlotType> pair = [UbcSlotType.F64, UbcSlotType.F64];

        void Word(byte value, string name, ImmutableArray<UbcSlotType> pops, ImmutableArray<UbcSlotType> pushes, UbcPrimitive primitive) =>
            rows.Add(new UbcInstructionRow(
                value, name, UbcOperandShape.None, UbcEffect.Listed(pops, pushes), UbcTarget.None, UbcInstructionKind.Primitive, primitive: primitive));

        void Own(
            byte value, string name, UbcOperandShape shape, ImmutableArray<UbcSlotType> pops, ImmutableArray<UbcSlotType> pushes, bool terminal = false, bool routine = false) =>
            rows.Add(new UbcInstructionRow(
                value, name, shape, UbcEffect.Listed(pops, pushes), UbcTarget.None, UbcInstructionKind.Dynamic, isTerminal: terminal,
                inline: routine ? UbcInline.Routine : null));

        Word(JsUniversalTyping.F64Add, "js.number.add", pair, f64, UbcPrimitive.F64Add);
        Word(JsUniversalTyping.F64Sub, "js.number.subtract", pair, f64, UbcPrimitive.F64Sub);
        Word(JsUniversalTyping.F64Mul, "js.number.multiply", pair, f64, UbcPrimitive.F64Mul);
        Word(JsUniversalTyping.F64Div, "js.number.divide", pair, f64, UbcPrimitive.F64Div);
        Word(JsUniversalTyping.F64Neg, "js.number.negate", f64, f64, UbcPrimitive.F64Neg);
        Word(JsUniversalTyping.F64Lt, "js.number.less", pair, i32, UbcPrimitive.F64Lt);
        Word(JsUniversalTyping.F64Le, "js.number.lessorequal", pair, i32, UbcPrimitive.F64Le);
        Word(JsUniversalTyping.F64Gt, "js.number.greater", pair, i32, UbcPrimitive.F64Gt);
        Word(JsUniversalTyping.F64Ge, "js.number.greaterorequal", pair, i32, UbcPrimitive.F64Ge);
        Word(JsUniversalTyping.F64Eq, "js.number.equal", pair, i32, UbcPrimitive.F64Eq);
        Word(JsUniversalTyping.F64Ne, "js.number.notequal", pair, i32, UbcPrimitive.F64Ne);
        Word(JsUniversalTyping.I32Eqz, "js.truth.not", i32, i32, UbcPrimitive.I32Eqz);
        Own(JsUniversalTyping.IsNumberParameter, "js.parameter.isnumber", UbcOperandShape.U16, none, i32, routine: true);
        Own(JsUniversalTyping.NumberParameter, "js.parameter.number", UbcOperandShape.U16, none, f64, routine: true);
        Own(JsUniversalTyping.Parameter, "js.parameter", UbcOperandShape.U16, none, v);
        Own(JsUniversalTyping.BoxNumber, "js.number.box", UbcOperandShape.None, f64, v);
        Own(JsUniversalTyping.BoxTruth, "js.truth.box", UbcOperandShape.None, i32, v);
        Own(JsUniversalTyping.UnboxNumber, "js.number.unbox", UbcOperandShape.None, v, f64);
        Own(JsUniversalTyping.LoadOuter, "js.outer.load", UbcOperandShape.U8U16, none, v);
        Own(JsUniversalTyping.StoreOuter, "js.outer.store", UbcOperandShape.U8U16, v, none);
        Own(JsUniversalTyping.InitialiseOuter, "js.outer.initialise", UbcOperandShape.U8U16, v, none);
        Own(JsUniversalTyping.LoadEmpty, "js.binding.empty", UbcOperandShape.None, none, v);
        Own(JsUniversalTyping.RequireInitialised, "js.binding.require", UbcOperandShape.None, v, v);
        Own(JsUniversalTyping.ReturnNumber, "js.number.return", UbcOperandShape.None, f64, none, terminal: true, routine: true);
        Own(JsUniversalTyping.GetIndexNumber, "js.number.getindex", UbcOperandShape.None, [UbcSlotType.V, UbcSlotType.F64], v);
        Own(JsUniversalTyping.SetIndexNumber, "js.number.setindex", UbcOperandShape.None, [UbcSlotType.V, UbcSlotType.F64, UbcSlotType.V], v);

        for (var index = 0; index < JsUniversalTyping.Computed.Length; index++)
        {
            Own(
                (byte)(JsUniversalTyping.ComputedFirst + index), "js.number." + JsUniversalTyping.Computed[index].ToString().ToLowerInvariant(),
                UbcOperandShape.None, pair, f64);
        }

        return UbcInstructionTable.TryCreate(
            JavaScriptProfile.Id.ToString(), TableVersion, JavaScriptProfile.WideManifest, rows,
            [
                new UbcRegionKindRow((byte)JsFormat.HandlerKind.Catch, "js.catch", [UbcSlotType.V]),
                new UbcRegionKindRow((byte)JsFormat.HandlerKind.Finally, "js.finally", [UbcSlotType.V]),
            ],
            [], [], canonicaliseNaN: true, out var table, out var defect)
            ? table!
            : throw new InvalidOperationException("the JavaScript family's table is refused: " + defect);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=9E36C4
    // Broiler-Human:        PENDING
    private static UbcInstructionRow Row(byte value, JsOpcode opcode, uint operand)
    {
        JsOpcodes.TryDescribe(opcode, operand, out var pops, out var pushes);
        JsOpcodes.TryDescribe(opcode, operand + 2, out var more, out _);
        var results = Values(pushes);

        // The one step an operand of two apart takes is even, so a flag in the low bits is not read as a count.
        var each = opcode is JsOpcode.NewClass or JsOpcode.DisposeEnd ? 0 : (more - pops) / 2;
        var branches = JsOpcodes.HasCodeTarget(opcode);
        var steps = branches && pushes != 0;

        return new UbcInstructionRow(
            value,
            "js." + opcode.ToString().ToLowerInvariant() + (value == (byte)opcode ? string.Empty : ".completing"),
            JsOpcodes.Shape(opcode) switch
            {
                JsOperandShape.U8 => UbcOperandShape.U8,
                JsOperandShape.U16 => UbcOperandShape.U16,
                JsOperandShape.U32 => UbcOperandShape.U32,
                JsOperandShape.U8U16 => UbcOperandShape.U8U16,
                _ => UbcOperandShape.None,
            },
            each == 0 ? UbcEffect.Listed(Values(pops), results) : UbcEffect.Counted(Values(pops), UbcSlotType.V, (byte)each, results),
            !branches ? UbcTarget.None : steps ? UbcTarget.Code([]) : UbcTarget.Code(),
            branches ? UbcInstructionKind.Branch : UbcInstructionKind.Dynamic,
            isTerminal: JsOpcodes.IsTerminal(opcode));
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=1A8EAC
    // Broiler-Human:        PENDING
    private static ImmutableArray<UbcSlotType> Values(int count)
    {
        var types = new UbcSlotType[count];
        Array.Fill(types, UbcSlotType.V);
        return [.. types];
    }

    /// <summary>The JavaScript program behind a verified artifact of either container, or false when it is neither.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=911F12
    // Broiler-Falsified-If: it answers a program for a state this family's hook did not make
    // Broiler-Human:        PENDING
    internal static bool TryGetProgram(IVmVerifiedState? state, out JsProgram program)
    {
        if (state is UbcVerifiedProgram { FamilyState: JsUniversalState family } verified)
        {
            program = family.Program;

            // Written with one value whoever writes it: the family state belongs to this one program.
            program.Universal = new JsUniversalProgram(verified, family.Code, program.Functions, program.Code, family);
            return true;
        }

        program = (state as JsProgram)!;
        return program is not null;
    }
}

/// <summary>A translation: the universal code, and where each instruction of either code is in the other.</summary>
/// <param name="Code">The universal code section.</param>
/// <param name="Units">One unit per function.</param>
/// <param name="Regions">The handler regions, in the artifact's order.</param>
/// <param name="Entries">The entry points.</param>
/// <param name="IndexOf">Per offset of the JavaScript code, the instruction's index in its unit, or minus one.</param>
/// <param name="OffsetOf">Per offset of the JavaScript code, the instruction's universal offset, or minus one.</param>
/// <param name="SourceOf">Per offset of the universal code, the JavaScript offset it was written from, or minus one.</param>
/// <param name="Pads">The landing pads.</param>
/// <param name="RowsFrom">Per unit, the offset from which every instruction is the family's own, or past any offset for a unit with none.</param>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=2FA72D
// Broiler-Human:        PENDING
internal sealed record JsUniversalCode(
    ImmutableArray<byte> Code,
    ImmutableArray<UbcUnit> Units,
    ImmutableArray<UbcRegion> Regions,
    ImmutableArray<UbcEntry> Entries,
    int[] IndexOf,
    int[] OffsetOf,
    int[] SourceOf,
    JsUniversalPad[] Pads,
    int[] RowsFrom);

/// <summary>A landing pad: where a region whose declared height its code does not keep lands instead.</summary>
/// <param name="Start">The first covered offset of the JavaScript code.</param>
/// <param name="End">The offset one past the last.</param>
/// <param name="Handler">The handler's JavaScript offset.</param>
/// <param name="Offset">The pad's universal offset.</param>
/// <param name="Height">The height the pad is entered at, below the value the landing pushes.</param>
/// <param name="Declared">The height the handler expects below it.</param>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7AD1E0
// Broiler-Human:        PENDING
internal sealed record JsUniversalPad(int Start, int End, int Handler, int Offset, int Height, int Declared);

/// <summary>What the family's hook leaves on a verified program.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=309223
// Broiler-Human:        PENDING
internal sealed class JsUniversalState(JsProgram program, JsUniversalCode code, JsArtifactImage artifact) : IUbcCellSource
{
    private readonly JsCellUnit?[] cells = new JsCellUnit?[program.Functions.Length];

    private readonly bool[] lowered = new bool[program.Functions.Length];

    private JsNativeProgramImage? image;

    // The room steps are written in before a unit keeps its own: whoever writes a unit takes it, and leaves it for the next.
    private List<UbcCellStep>? room;

    internal JsProgram Program { get; } = program;

    internal JsUniversalCode Code { get; } = code;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BD3CB2
    // Broiler-Human:        PENDING
    public UbcCellLayout CellShape => JsValueCell.Shape;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0AF642
    // Broiler-Human:        PENDING
    public int Routines => (int)JsCellRoutine.Count;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C9130F
    // Broiler-Human:        PENDING
    public int SettleRoutine => (int)JsCellRoutine.Settle;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=EDBBD9
    // Broiler-Human:        PENDING
    public int ExitRoutine => (int)JsCellRoutine.Exit;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=30103F
    // Broiler-Human:        PENDING
    public int BesideRoutine => (int)JsCellRoutine.Beside;

    /// <inheritdoc/>
    /// <remarks>An instruction is a step or none, and one that is written twice or needs a second is longer than a byte.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D781B2
    // Broiler-Human:        PENDING
    public ulong MostSteps => (ulong)Program.Code.Length;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=838A57
    // Broiler-Falsified-If: two calls for one unit answer different steps
    // Broiler-Human:        PENDING
    public UbcCellUnit? Unit(int unit)
    {
        var made = Cells(unit);

        // The steps are dropped once a program runs. Whoever asks after that is given them again.
        return made is null ? null : made.Unit ?? Lower(unit)!.Unit;
    }

    /// <summary>The unit over cells, or null for one that is the form's own from end to end.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=D5BD62
    // Broiler-Falsified-If: two calls for one unit answer different steps
    // Broiler-Human:        PENDING
    internal JsCellUnit? Cells(int unit)
    {
        if (!Volatile.Read(ref lowered[unit]))
        {
            Interlocked.CompareExchange(ref cells[unit], Lower(unit), null);
            Volatile.Write(ref lowered[unit], true);
        }

        return cells[unit];
    }

    /// <summary>Lets go of the steps, which only writing the code reads.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3E61A2
    // Broiler-Human:        PENDING
    internal void Written()
    {
        foreach (var unit in cells)
        {
            unit?.Drop();
        }

        Volatile.Write(ref room, null);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=ABAE96
    // Broiler-Falsified-If: two calls for one unit answer different steps
    // Broiler-Human:        PENDING
    private JsCellUnit? Lower(int unit)
    {
        var typed = Code.Units[unit].Locals.Length != 0;
        var words = typed && AllWords(unit);

        // A typed body that assumes nothing has no untyped one behind it.
        if (words && Code.RowsFrom[unit] == int.MaxValue)
        {
            return null;
        }

        var read = image ??= Image();
        var taken = Interlocked.Exchange(ref room, null) ?? new List<UbcCellStep>(Longest() / 2);
        var made = JsCellLowering.Lower(read, Program.Names, unit, words ? Code.RowsFrom[unit] : -1, typed && !words ? Costs(unit) : null, taken);
        Volatile.Write(ref room, taken);
        return made;
    }

    /// <summary>The length of the longest unit's code, of whose bytes at most every other begins a step.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=36EEA2
    // Broiler-Human:        PENDING
    private int Longest()
    {
        var longest = 0;

        foreach (var function in Program.Functions)
        {
            longest = Math.Max(longest, (int)function.CodeLength);
        }

        return longest;
    }

    /// <summary>What the unit's instructions cost in its typed body.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=A6E32D
    // Broiler-Human:        PENDING
    private JsTypedCosts Costs(int unit)
    {
        var row = Code.Units[unit];
        var own = Program.Functions[unit];
        return JsTypedCosts.Read(
            Code, (int)row.CodeOffset, Math.Min(Code.RowsFrom[unit], (int)(row.CodeOffset + row.CodeLength)), (int)own.CodeOffset, (int)own.CodeLength);
    }

    /// <summary>
    /// Whether a unit's typed body is words from end to end: arithmetic a form writes for itself, and the few rows that take
    /// the parameters and give the answer. One that also moves values is written over cells whole.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=021063
    // Broiler-Human:        PENDING
    private bool AllWords(int unit)
    {
        var row = Code.Units[unit];
        var end = Math.Min(Code.RowsFrom[unit], (int)(row.CodeOffset + row.CodeLength));

        for (var at = (int)row.CodeOffset; at < end;)
        {
            if (Code.Code[at] < UbcFormat.FamilyPrefixBase)
            {
                at += 1 + UbcOperandShapes.Width(UbcOpcodes.Row((UbcOpcode)Code.Code[at]).Shape);
                continue;
            }

            if (!JsUniversal.Table.TryGetRow(Code.Code[at + 1], out var own) || (own.Kind != UbcInstructionKind.Primitive && own.Inline is null))
            {
                return false;
            }

            at += 2 + UbcOperandShapes.Width(own.Shape);
        }

        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=0417F4
    // Broiler-Human:        PENDING
    private JsNativeProgramImage Image()
    {
        var constants = Program.Constants;
        var values = new double[constants.Length];
        var numbers = new bool[constants.Length];

        for (var index = 0; index < constants.Length; index++)
        {
            numbers[index] = constants[index].IsNumber;
            values[index] = numbers[index] ? constants[index].AsNumber() : 0;
        }

        return new JsNativeProgramImage(Program.Code, [.. artifact.Functions], values, numbers, 0) { Regions = [.. artifact.ExceptionRegions] };
    }
}

/// <summary>A program's universal half, for the engine that runs it.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=DD4E37
// Broiler-Human:        PENDING
internal sealed record JsUniversalProgram(UbcVerifiedProgram Verified, JsUniversalCode Code, JsCodeUnit[] Functions, byte[] JsCode, JsUniversalState State)
{
    private nint entry = -1;

    /// <summary>The unit over cells, or null.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=376910
    // Broiler-Human:        PENDING
    internal JsCellUnit? Cells(int unit) => State.Cells(unit);

    /// <summary>The address of the routine that enters the program's machine code, or zero in a form that has none.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=BAB820
    // Broiler-Falsified-If: it answers an address of another program's code
    // Broiler-Human:        PENDING
    internal nint Entry(IUbcUnitRunner runner)
    {
        if (entry == -1)
        {
            var found = runner.CellAddress(Verified, -1, 0);
            State.Written();
            entry = found;

            // A unit with a typed body may be a frame when its machine code goes on in its cells.
            if (found != 0)
            {
                Entered = Enters(Verified, Functions, JsCode, State);
            }
        }

        return entry;
    }

    /// <summary>The address of what stands in front of a unit, where a call enters it, or zero for one no frame enters.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=851A46
    // Broiler-Human:        PENDING
    internal nint Front(IUbcUnitRunner runner, int unit) => runner.CellAddress(Verified, unit, -1);

    /// <summary>The address of the program's code that is no unit's.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=72607B
    // Broiler-Human:        PENDING
    internal nint Stub(IUbcUnitRunner runner, UbcCellStub stub) => runner.CellAddress(Verified, -1, (int)stub);

    /// <summary>The address of an instruction something may arrive at, or zero.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=0AD7C1
    // Broiler-Falsified-If: it is the address of another instruction
    // Broiler-Human:        PENDING
    internal nint AddressOf(IUbcUnitRunner runner, int unit, int pc) =>
        State.Cells(unit) is { } cells && cells.StepOf(pc) is var step and >= 0 ? runner.CellAddress(Verified, unit, step) : 0;

    /// <summary>Per unit, how a run may enter it as a frame of its own.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C5CA09
    // Broiler-Falsified-If: a unit with a typed body, a generator, an async function or a derived constructor has a flag set
    // Broiler-Human:        PENDING
    internal JsEntered[] Entered { get; private set; } = Enters(Verified, Functions, JsCode, null);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=AAF549
    // Broiler-Human:        PENDING
    private static JsEntered[] Enters(UbcVerifiedProgram verified, JsCodeUnit[] functions, byte[] code, JsUniversalState? cells)
    {
        var entered = new JsEntered[functions.Length];

        for (var unit = 0; unit < entered.Length; unit++)
        {
            var row = functions[unit];

            if (row.IsGenerator || row.IsAsync || (verified.Units[unit].Unit.Locals.Length != 0 && cells?.Cells(unit) is not { Beside: false }))
            {
                continue;
            }

            entered[unit] = (ReadsArguments(row, code) ? JsEntered.Arguments : JsEntered.None) |
                (row.IsClassConstructor ? JsEntered.None : JsEntered.Called) |
                ((row.Flags & (JsFormat.FunctionFlags.Constructible | JsFormat.FunctionFlags.DerivedConstructor)) == JsFormat.FunctionFlags.Constructible
                    ? JsEntered.Constructed : JsEntered.None);
        }

        return entered;
    }

    /// <summary>Whether the unit has an instruction that reads the call's own argument list.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=508634
    // Broiler-Falsified-If: it answers false for a unit whose code reads an argument other than from its environment
    // Broiler-Human:        PENDING
    private static bool ReadsArguments(JsCodeUnit row, byte[] code)
    {
        if (row.BindsParameters || row.UsesArguments)
        {
            return true;
        }

        for (var at = (int)row.CodeOffset; at < (int)(row.CodeOffset + row.CodeLength); at += JsOpcodes.InstructionWidth((JsOpcode)code[at]))
        {
            if ((JsOpcode)code[at] is JsOpcode.LoadArgument or JsOpcode.RestArguments or JsOpcode.NewArguments or JsOpcode.CallEval or JsOpcode.CallEvalSpread ||
                !JsOpcodes.IsDefined(code[at]))
            {
                return true;
            }
        }

        return false;
    }
}

/// <summary>
/// The family's verifier hook: this profile's own verifier over the artifact in FamilyData, and the
/// translation of it held to the code the walk is about to admit.
/// </summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=86FB9B
// Broiler-Falsified-If: universal code that is not the translation of the artifact beside it is admitted
// Broiler-Human:        PENDING
internal sealed class JsUniversalVerifier(ImmutableArray<string> surfaces) : IUbcFamilyVerifier
{
    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=E8FBB3
    // Broiler-Falsified-If: it admits code that differs in one byte from the translation of the JavaScript artifact beside it, or a JavaScript artifact the profile's own verifier refuses
    // Broiler-Human:        PENDING
    public UbcHookAnswer Begin(UbcHookArtifact artifact, out object? familyState)
    {
        familyState = null;
        var descriptor = new VmArtifactDescriptor(
            JavaScriptProfile.Id, (int)JsFormat.FormatVersion, JavaScriptProfile.WideManifest, default,
            VmCallerIdentity.FromCanonicalIdentity("broiler.javascript://universal"));
        var outcome = JsVerifier.Verify(
            in descriptor, artifact.FamilyData.Span, new Context(artifact), surfaces, emitter: null, System.Threading.CancellationToken.None);

        if (outcome.State is not JsProgram program)
        {
            return outcome.Category switch
            {
                VmOutcome.ResourceExhaustion => UbcHookAnswer.Exhaust(outcome.ExhaustedDimension),
                VmOutcome.InvalidArtifact => UbcHookAnswer.Refuse(outcome.ProfileDiagnosticCode, outcome.Reason),
                _ => Mismatch,
            };
        }

        // An emission inside the artifact would be a second one, run by nothing and judged by nobody.
        if (program.NativeCode.Length != 0 || !JsArtifactReader.TryRead(artifact.FamilyData.Span, out var image, out _))
        {
            return Mismatch;
        }

        // Translating reads every byte of the code a fixed number of times and keeps three maps of it.
        if (!artifact.Meter.TryCharge(VmBudgetDimension.VerifierWork, (ulong)image.Code.Length * 4))
        {
            return UbcHookAnswer.Exhaust(VmBudgetDimension.VerifierWork);
        }

        if (!artifact.Meter.TryCharge(VmBudgetDimension.AllocatedBytes, (ulong)image.Code.Length * 24))
        {
            return UbcHookAnswer.Exhaust(VmBudgetDimension.AllocatedBytes);
        }

        if (!JsUniversal.TryTranslate(image, out var code, out _) || !Same(artifact.Artifact, code))
        {
            return Mismatch;
        }

        familyState = new JsUniversalState(program, code, image);
        return UbcHookAnswer.Admit;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D313A8
    // Broiler-Human:        PENDING
    public UbcHookAnswer CheckInstruction(object? familyState, in UbcHookInstruction instruction) => UbcHookAnswer.Admit;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=CC2C0B
    // Broiler-Human:        PENDING
    public UbcHookAnswer End(object? familyState) => UbcHookAnswer.Admit;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C04AF8
    // Broiler-Human:        PENDING
    private static UbcHookAnswer Mismatch =>
        UbcHookAnswer.Refuse((int)JavaScriptDiagnosticCode.UniversalCodeNotTheTranslation, VmReason.InconsistentStructure);

    /// <summary>Whether the artifact carries exactly the translation: its code, its one signature, its units, regions and entries.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=2D094C
    // Broiler-Falsified-If: it answers true for sections that differ from the translation's in any field
    // Broiler-Human:        PENDING
    private static bool Same(UbcArtifact artifact, JsUniversalCode code) =>
        artifact.Code.AsSpan().SequenceEqual(code.Code.AsSpan()) &&
        artifact.Types is [{ Parameters.Length: 0, Results.Length: 0 }] &&
        artifact.JumpTables.Length == 0 &&
        UbcSectionEncoder.Units(artifact.Units).AsSpan().SequenceEqual(UbcSectionEncoder.Units(code.Units)) &&
        UbcSectionEncoder.Regions(artifact.Regions).AsSpan().SequenceEqual(UbcSectionEncoder.Regions(code.Regions)) &&
        UbcSectionEncoder.Entries(artifact.Entries).AsSpan().SequenceEqual(UbcSectionEncoder.Entries(code.Entries));

    /// <summary>
    /// The context this profile's verifier runs in here: the runtime's own ceilings and capabilities, with
    /// the work charged through the hook's meter.
    /// </summary>
    /// <remarks>
    /// A tool reads an artifact outside a runtime, where there is nothing to ask. It is answered under the
    /// profile's hard maxima and as if the profile's capabilities were registered; what it makes is verified
    /// again by the runtime that loads it.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=051EBB
    // Broiler-Falsified-If: a runtime that registers no module resolver has a module artifact admitted
    // Broiler-Human:        PENDING
    private sealed class Context(UbcHookArtifact artifact) : IVmVerificationContext
    {
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=552F19
        // Broiler-Human:        PENDING
        public VmEffectiveCeilings Ceilings { get; } = artifact.Context?.Ceilings ??
            new VmEffectiveCeilings(JavaScriptProfile.Descriptor.ProfileHardMaxima, JavaScriptProfile.Descriptor.ProfileHardMaxima);

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=596912
        // Broiler-Human:        PENDING
        public IVmMeter Meter { get; } = artifact.Meter;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=EFF534
        // Broiler-Human:        PENDING
        public ImmutableArray<VmHostCapabilityDescriptor> RegisteredCapabilities => artifact.Context?.RegisteredCapabilities ?? [];

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D3B18A
        // Broiler-Human:        PENDING
        public bool TryGetCapabilityDescriptor(VmCapabilityId capabilityId, int version, out VmHostCapabilityDescriptor descriptor)
        {
            if (artifact.Context is { } context)
            {
                return context.TryGetCapabilityDescriptor(capabilityId, version, out descriptor);
            }

            descriptor = JavaScriptProfile.ResolveCapability;
            return capabilityId == descriptor.CapabilityId && version == descriptor.Version;
        }
    }
}

/// <summary>The value plane of one activation: the engine's own operand stack.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=2867D8
// Broiler-Human:        PENDING
internal sealed class JsUniversalPlane(JsValue[] stack) : IUbcValuePlane
{
    /// <summary>The stack, which is the activation's and not a copy of it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A1CC32
    // Broiler-Human:        PENDING
    internal JsValue[] Stack { get; private set; } = stack;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7F8AF8
    // Broiler-Human:        PENDING
    public int Capacity => Stack.Length;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=685E2A
    // Broiler-Human:        PENDING
    public int ValueBytes => 24;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=412394
    // Broiler-Human:        PENDING
    public void Resize(int capacity)
    {
        var grown = new JsValue[capacity];
        Array.Copy(Stack, grown, Stack.Length);
        Stack = grown;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=37DC73
    // Broiler-Human:        PENDING
    public void Copy(int from, int to) => Stack[to] = Stack[from];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0C3516
    // Broiler-Human:        PENDING
    public void Clear(int start, int count) => Array.Clear(Stack, start, count);
}

/// <summary>The family's handlers: each instruction is the engine's own arm for it.</summary>
/// <remarks>
/// <b>The engine keeps its activations.</b> A call, a generator's resumption, a module's evaluation and a
/// callback out of the library all start a unit through <see cref="JsEngine"/>, which runs it on the
/// composed form's runner; so this family is hosted, and the members a family that owns no lifecycle would
/// need are never asked for. In a typed body it is handed one instruction at a time. An untyped one is all this
/// family's, so its first instruction takes the run to the end of the activation (<see cref="JsEngine.RunRows"/>).
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=307270
// Broiler-Falsified-If: an instruction is given another meaning than the interpreter's arm for it
// Broiler-Human:        PENDING
internal readonly struct JsFamily : IUbcFamily
{
    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=A82721
    // Broiler-Falsified-If: it answers that control goes on at an instruction other than the one the engine stopped at
    // Broiler-Human:        PENDING
    public static UbcStatus Handle(ref UbcActivation activation, byte familyOpcode, ulong operand)
    {
        var engine = (JsEngine)activation.InstanceState!;
        var act = engine.UniversalActivation!;
        var map = act.Program.Universal!.Code;
        var pc = map.SourceOf[activation.Pc];

        if (familyOpcode is >= JsUniversalTyping.IsNumberParameter and < JsUniversalTyping.ComputedFirst + 8 and not (JsUniversal.NewDerivedClass or JsUniversal.DisposeEndCompleting))
        {
            return engine.Typed(act, ref activation, familyOpcode, operand, pc);
        }

        if (pc < 0)
        {
            // Only a landing pad has an instruction no JavaScript one was the source of.
            act.Stack[activation.ValueArgs] = JsValue.Undefined;
            return UbcStatus.Next;
        }

        var code = act.Code;
        var opcode = (JsOpcode)code[pc];

        // FROM HERE ON EVERY INSTRUCTION IS THIS FAMILY'S: it runs them, to the end of the activation.
        if (activation.Pc >= map.RowsFrom[act.UnitIndex])
        {
            engine.RunRows(act, pc, activation.ValueArgs +
                (opcode == JsOpcode.YieldDelegate && act.Frame is { Delegating: true } ? 0 : JsOperandReads.Pops(code, pc)));
            return UbcStatus.Leave;
        }

        act.Pc = pc;

        // MOST INSTRUCTIONS ARE ONE CALL OF WHAT THEIR ARM CALLS. A throw out of one leaves the loop, and the
        // engine lands it and enters the loop again at the handler (JsEngine.RunUniversal).
        switch (engine.Quick(act, opcode, pc, activation.ValueArgs))
        {
            case JsQuickAnswer.Next: return UbcStatus.Next;
            case JsQuickAnswer.Taken: return UbcStatus.Taken;
            case JsQuickAnswer.Leave: return UbcStatus.Leave;
        }

        // A `yield*` that is resumed took its operand when it began, and goes on below where it stood.
        act.Sp = activation.ValueArgs +
            (opcode == JsOpcode.YieldDelegate && act.Frame is { Delegating: true } ? 0 : JsOperandReads.Pops(code, pc));
        act.Landed = false;
        engine.StepOne(act);

        if (act.Exited)
        {
            return UbcStatus.Leave;
        }

        if (act.Landed)
        {
            activation.Pc = (uint)map.OffsetOf[act.Pc];

            foreach (var pad in map.Pads)
            {
                if (pad.Handler == act.Pc && pc >= pad.Start && pc < pad.End)
                {
                    act.Stack[pad.Height] = act.Stack[pad.Declared];
                    activation.Pc = (uint)pad.Offset;
                    break;
                }
            }

            return UbcStatus.Landed;
        }

        return JsOpcodes.HasCodeTarget(opcode) && act.Pc != pc + JsOpcodes.InstructionWidth(opcode) ? UbcStatus.Taken : UbcStatus.Next;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=16D6D9
    // Broiler-Human:        PENDING
    public static void OnLand(ref UbcActivation activation, byte regionKind) => throw NotHosted();

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=329C00
    // Broiler-Human:        PENDING
    public static UbcRoutine? Routine(byte familyOpcode) => familyOpcode switch
    {
        JsUniversalTyping.IsNumberParameter => IsNumberParameter,
        JsUniversalTyping.NumberParameter => NumberParameter,
        JsUniversalTyping.ReturnNumber => ReturnNumber,
        _ => GoOnOverCells,
    };

    /// <summary>
    /// The routine of the instruction a unit written in words hands over at: the unit goes on in its cells, to its end. Emitted code asks for it at
    /// no other, and a unit with no cells has none.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=F3B59D
    // Broiler-Falsified-If: it runs for a unit whose arguments were not what its words assume and answers anything but the end of that unit
    // Broiler-Human:        PENDING
    internal static UbcStatus GoOnOverCells(ref UbcActivation activation, ulong operand)
    {
        var engine = (JsEngine)activation.InstanceState!;
        var act = engine.UniversalActivation!;

        if (engine.CellsOf(act.Program, act.UnitIndex) is not { } cells)
        {
            return UbcStatus.Defect;
        }

        engine.GoOnOverCells(act, cells, act.Program.Universal!.Code.SourceOf[activation.Pc]);
        return UbcStatus.Leave;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1E7CDE
    // Broiler-Human:        PENDING
    internal static UbcStatus IsNumberParameter(ref UbcActivation activation, ulong operand)
    {
        var act = ((JsEngine)activation.InstanceState!).UniversalActivation!;
        activation.Words[activation.WordArgs] = act.Scopes[0].Slots[(int)operand].IsNumber ? 1UL : 0UL;
        return UbcStatus.Next;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=423919
    // Broiler-Human:        PENDING
    internal static UbcStatus NumberParameter(ref UbcActivation activation, ulong operand)
    {
        var act = ((JsEngine)activation.InstanceState!).UniversalActivation!;
        activation.Words[activation.WordArgs] = BitConverter.DoubleToUInt64Bits(act.Scopes[0].Slots[(int)operand].AsNumber());
        return UbcStatus.Next;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A098DE
    // Broiler-Human:        PENDING
    internal static UbcStatus ReturnNumber(ref UbcActivation activation, ulong operand)
    {
        var act = ((JsEngine)activation.InstanceState!).UniversalActivation!;
        act.Exit(JsValue.Number(BitConverter.UInt64BitsToDouble(activation.Words[activation.WordArgs])));
        return UbcStatus.Leave;
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=42058B
    // Broiler-Human:        PENDING
    public static void OnResume(ref UbcActivation activation, object reason) => throw NotHosted();

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=DE70A4
    // Broiler-Human:        PENDING
    public static IUbcValuePlane CreateValuePlane(int capacity) => new JsUniversalPlane(new JsValue[capacity]);

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C8B2FC
    // Broiler-Human:        PENDING
    public static object CreateInstance(UbcInstanceContext context) => throw NotHosted();

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F160D3
    // Broiler-Human:        PENDING
    public static bool BindParameters(ref UbcActivation activation, ReadOnlySpan<byte> entryName) => false;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E44D72
    // Broiler-Human:        PENDING
    public static IVmProfilePayload? Completion(ref UbcActivation activation) => null;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F045A4
    // Broiler-Human:        PENDING
    public static IVmProfilePayload Fault(ref UbcActivation activation, byte familySlot, ushort code) => throw NotHosted();

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=8D5932
    // Broiler-Human:        PENDING
    public static IVmProfilePayload? Uncaught(ref UbcActivation activation) => null;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4BDE2D
    // Broiler-Human:        PENDING
    public static IVmProfilePayload? SuspendProjection(ref UbcActivation activation) => null;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=153511
    // Broiler-Human:        PENDING
    public static IVmProfilePayload? EntryRefused(object instanceState, ReadOnlySpan<byte> entryName) => null;

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=8F5DA8
    // Broiler-Human:        PENDING
    public static object CaptureValues(IUbcValuePlane plane, int start, int count) => throw NotHosted();

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=791D18
    // Broiler-Human:        PENDING
    public static void RestoreValues(IUbcValuePlane plane, int start, object captured) => throw NotHosted();

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9FB451
    // Broiler-Human:        PENDING
    private static NotSupportedException NotHosted() => new("the JavaScript family drives its own lifecycle");
}
