// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   16
// Annotated:        16/16
// Exempt:           2
// Human-reviewed:   0/16
// IP risk:          None
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  3/10 max
// Unverified:       16
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.JavaScript.Format;

/// <summary>What a tool that lowers a finished artifact reads out of it.</summary>
/// <param name="ManifestId">The feature manifest the header names.</param>
/// <param name="MaximumOperandStack">The operand-stack maximum the limits section declares.</param>
/// <param name="MaximumScopeSlots">The scope-slot maximum the limits section declares.</param>
/// <param name="Constants">The constant pool, one encoded entry each (tag byte included), in pool order.</param>
/// <param name="Code">The whole code section.</param>
/// <param name="Functions">The function table.</param>
/// <param name="ExceptionRegions">The exception regions, empty when the artifact carries none.</param>
/// <param name="Entries">The named entry points.</param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=6F3427
// Broiler-Human:        PENDING
public sealed record JsArtifactImage(
    string ManifestId,
    uint MaximumOperandStack,
    uint MaximumScopeSlots,
    System.Collections.Generic.IReadOnlyList<byte[]> Constants,
    byte[] Code,
    System.Collections.Generic.IReadOnlyList<JsFunctionRow> Functions,
    System.Collections.Generic.IReadOnlyList<JsExceptionRegionRow> ExceptionRegions,
    System.Collections.Generic.IReadOnlyList<(string Name, uint FunctionIndex)> Entries);

/// <summary>
/// Reads back what <see cref="JsArtifactWriter"/> writes, for a tool that lowers a finished
/// format-version-2 artifact further.
/// </summary>
/// <remarks>
/// <para>
/// <b>It sits beside the writer so that the two cannot disagree about a width or an order unseen.</b>
/// The decoder this replaces lived in the compiler and read each entry's fields in the opposite
/// order to the one the writer wrote.
/// </para>
/// <para>
/// <b>It is total and it is not the verifier.</b> Every read is bounded by the bytes that remain and
/// malformed input is a refusal, never an exception; but no instruction is checked, no jump is
/// followed and no budget is charged. An artifact read here has been admitted by nobody.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=7568C5
// Broiler-Human:        PENDING
public static class JsArtifactReader
{
    /// <summary>Reads the lowered program out of <paramref name="artifact"/>, or says why not.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=8CC819
    // Broiler-Human:        PENDING
    public static bool TryRead(System.ReadOnlySpan<byte> artifact, out JsArtifactImage image, out string refusal)
    {
        image = null!;

        if (artifact.Length < JavaScriptFormat.Magic.Length ||
            !System.MemoryExtensions.SequenceEqual(artifact[..JavaScriptFormat.Magic.Length], JavaScriptFormat.Magic))
        {
            refusal = "the bytes do not begin with the JavaScript artifact magic";
            return false;
        }

        var cursor = new Cursor(artifact[JavaScriptFormat.Magic.Length..]);

        if (!cursor.TryU32(out var version) || version != JsFormat.FormatVersion)
        {
            refusal = "the artifact is not of format version 2, the only one with a function table";
            return false;
        }

        if (!cursor.TryText(out var manifest) || !cursor.TryU32(out var sections))
        {
            refusal = "the artifact ends inside its header";
            return false;
        }

        uint operandStack = 0;
        uint scopeSlots = 0;
        byte[][] constants = [];
        byte[] code = [];
        JsFunctionRow[] functions = [];
        JsExceptionRegionRow[] regions = [];
        (string, uint)[] entries = [];
        var seen = 0;
        var previous = 0u;

        for (var index = 0u; index < sections; index++)
        {
            if (!cursor.TryU32(out var kind) || !cursor.TryU32(out var length) ||
                !cursor.TryBytes(length, out var body))
            {
                refusal = "section " + index + " runs past the end of the artifact";
                return false;
            }

            if (kind <= previous)
            {
                refusal = "section kinds are not in strictly ascending order";
                return false;
            }

            previous = kind;
            var section = new Cursor(body);

            // A SECTION THIS READER DOES NOT NEED IS STEPPED OVER AND NOT REFUSED: positions, source
            // text and an emission already present say nothing the lowered program does not.
            var read = (JsFormat.SectionKind)kind switch
            {
                JsFormat.SectionKind.Limits =>
                    section.TryU32(out operandStack) && section.TryU32(out scopeSlots) &&
                    section.TryU32(out _) && section.TryU32(out _) && section.AtEnd,
                JsFormat.SectionKind.Constants => TryConstants(ref section, out constants),
                JsFormat.SectionKind.Code => section.TryRest(out code),
                JsFormat.SectionKind.Entries => TryEntries(ref section, out entries),
                JsFormat.SectionKind.ExceptionRegions => TryRegions(ref section, out regions),
                JsFormat.SectionKind.Functions => TryFunctions(ref section, out functions),
                _ => true,
            };

            if (!read)
            {
                refusal = "section kind " + kind + " is malformed";
                return false;
            }

            if ((JsFormat.SectionKind)kind is JsFormat.SectionKind.Limits or JsFormat.SectionKind.Constants or
                JsFormat.SectionKind.Code or JsFormat.SectionKind.Entries or JsFormat.SectionKind.Functions)
            {
                seen++;
            }
        }

        if (seen != 5 || !cursor.AtEnd)
        {
            refusal = "the artifact lacks a required section or carries bytes after its last one";
            return false;
        }

        foreach (var row in functions)
        {
            if ((ulong)row.CodeOffset + row.CodeLength > (ulong)code.Length)
            {
                refusal = "a code unit's range is outside the code section";
                return false;
            }
        }

        foreach (var (_, function) in entries)
        {
            if (function >= functions.Length)
            {
                refusal = "an entry point names a code unit the artifact does not carry";
                return false;
            }
        }

        image = new JsArtifactImage(
            manifest, operandStack, scopeSlots, constants, code, functions, regions, entries);
        refusal = string.Empty;
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=FDB0F6
    // Broiler-Human:        PENDING
    private static bool TryConstants(ref Cursor section, out byte[][] constants)
    {
        constants = [];

        if (!section.TryCount(1, JsFormat.CeilingConstants, out var count))
        {
            return false;
        }

        var read = new byte[count][];

        for (var index = 0; index < read.Length; index++)
        {
            var from = section.Position;

            if (!section.TryByte(out var tag))
            {
                return false;
            }

            var length = 0u;
            var stepped = (JsFormat.ConstantTag)tag switch
            {
                JsFormat.ConstantTag.Undefined or JsFormat.ConstantTag.Null => true,
                JsFormat.ConstantTag.Boolean => section.TryBytes(1, out _),
                JsFormat.ConstantTag.Number => section.TryBytes(8, out _),
                JsFormat.ConstantTag.InternedName or JsFormat.ConstantTag.String =>
                    section.TryU32(out length) && section.TryBytes(length, out _),
                JsFormat.ConstantTag.BigInt =>
                    section.TryBytes(1, out _) && section.TryU32(out length) && section.TryBytes(length, out _),
                _ => false,
            };

            if (!stepped)
            {
                return false;
            }

            read[index] = section.Since(from);
        }

        constants = read;
        return section.AtEnd;
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=D4E7D0
    // Broiler-Human:        PENDING
    private static bool TryEntries(ref Cursor section, out (string, uint)[] entries)
    {
        entries = [];

        if (!section.TryCount(2, JsFormat.CeilingFunctions, out var count))
        {
            return false;
        }

        var read = new (string, uint)[count];

        for (var index = 0; index < read.Length; index++)
        {
            if (!section.TryText(out var name) || !section.TryU32(out var function))
            {
                return false;
            }

            read[index] = (name, function);
        }

        entries = read;
        return section.AtEnd;
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=0773C4
    // Broiler-Human:        PENDING
    private static bool TryFunctions(ref Cursor section, out JsFunctionRow[] functions)
    {
        functions = [];

        if (!section.TryCount(7, JsFormat.CeilingFunctions, out var count))
        {
            return false;
        }

        var read = new JsFunctionRow[count];

        for (var index = 0; index < read.Length; index++)
        {
            if (!section.TryU32(out var name) || !section.TryU32(out var parameters) ||
                !section.TryU32(out var slots) || !section.TryU32(out var stack) ||
                !section.TryU32(out var offset) || !section.TryU32(out var length) ||
                !section.TryU32(out var flags))
            {
                return false;
            }

            read[index] = new JsFunctionRow(name, parameters, slots, stack, offset, length, flags);
        }

        functions = read;
        return section.AtEnd;
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=1678FC
    // Broiler-Human:        PENDING
    private static bool TryRegions(ref Cursor section, out JsExceptionRegionRow[] regions)
    {
        regions = [];

        if (!section.TryCount(7, uint.MaxValue, out var count))
        {
            return false;
        }

        var read = new JsExceptionRegionRow[count];

        for (var index = 0; index < read.Length; index++)
        {
            if (!section.TryU32(out var function) || !section.TryU32(out var start) ||
                !section.TryU32(out var end) || !section.TryU32(out var handler) ||
                !section.TryU32(out var depth) || !section.TryU32(out var height) ||
                !section.TryByte(out var kind))
            {
                return false;
            }

            read[index] = new JsExceptionRegionRow(
                function, start, end, handler, depth, height, (JsFormat.HandlerKind)kind);
        }

        regions = read;
        return section.AtEnd;
    }

    /// <summary>A position in bytes nothing has checked, every read of which is bounded by what remains.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=889CD5
    // Broiler-Human:        PENDING
    private ref struct Cursor(System.ReadOnlySpan<byte> bytes)
    {
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=212C2D
        // Broiler-Human:        PENDING
        private readonly System.ReadOnlySpan<byte> bytes = bytes;

        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=A4223C
        // Broiler-Human:        PENDING
        public int Position { get; private set; }

        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=549434
        // Broiler-Human:        PENDING
        public readonly bool AtEnd => Position == bytes.Length;

        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=F0C638
        // Broiler-Human:        PENDING
        public readonly byte[] Since(int from) => bytes[from..Position].ToArray();

        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=DD15C9
        // Broiler-Human:        PENDING
        public bool TryByte(out byte value)
        {
            if (AtEnd)
            {
                value = 0;
                return false;
            }

            value = bytes[Position++];
            return true;
        }

        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=EFC4D6
        // Broiler-Human:        PENDING
        public bool TryU32(out uint value)
        {
            var wide = 0ul;
            value = 0;

            for (var shift = 0; shift < 35; shift += 7)
            {
                if (!TryByte(out var next))
                {
                    return false;
                }

                wide |= (ulong)(next & 0x7F) << shift;

                if ((next & 0x80) == 0)
                {
                    value = (uint)wide;
                    return wide <= uint.MaxValue;
                }
            }

            return false;
        }

        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=B67F3D
        // Broiler-Human:        PENDING
        public bool TryBytes(uint length, out System.ReadOnlySpan<byte> window)
        {
            if (length > (uint)(bytes.Length - Position))
            {
                window = default;
                return false;
            }

            window = bytes.Slice(Position, (int)length);
            Position += (int)length;
            return true;
        }

        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=2AD582
        // Broiler-Human:        PENDING
        public bool TryRest(out byte[] rest)
        {
            rest = bytes[Position..].ToArray();
            Position = bytes.Length;
            return true;
        }

        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=A102C8
        // Broiler-Human:        PENDING
        public bool TryText(out string text)
        {
            if (!TryU32(out var length) || !TryBytes(length, out var window))
            {
                text = string.Empty;
                return false;
            }

            text = System.Text.Encoding.UTF8.GetString(window);
            return true;
        }

        /// <summary>
        /// Reads a declared count, refusing one no array may be sized from: past the ceiling, or
        /// more rows than the bytes that remain could hold.
        /// </summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=90FD85
        // Broiler-Human:        PENDING
        public bool TryCount(uint bytesPerRow, uint ceiling, out uint count) =>
            TryU32(out count) && count <= ceiling &&
            (ulong)count * bytesPerRow <= (ulong)(bytes.Length - Position);
    }
}
