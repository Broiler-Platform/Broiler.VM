// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   9
// Annotated:        9/9
// Exempt:           0
// Human-reviewed:   0/9
// IP risk:          Low
// Security risk:    Critical
// Criteria:         9/9
// Resource impact:  3/10 max
// Unverified:       9
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>
/// Which operands an instruction reads: how many it pops, and how far below them it looks.
/// </summary>
/// <remarks>
/// <b>THE DEPTH IS THE INSTRUCTION'S POPS AND EVERY SLOT BELOW THEM IT READS</b>, named in <see cref="ReadDepth"/>. The
/// universal form's lowering reads it to say which slots have to hold values the routine for the instruction can
/// see, and its typing to say which it may not have changed.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=E5301D
// Broiler-Falsified-If: an instruction reads or pops an operand this does not say
// Broiler-Human:        PENDING
internal static class JsOperandReads
{
    /// <summary>How many slots below the stack's height the instruction at <paramref name="pc"/> reads.</summary>
    /// <param name="code">The code section.</param>
    /// <param name="pc">The instruction's offset.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=5C2997
    // Broiler-Falsified-If: for some opcode the arm reads a slot deeper than the depth this answers
    // Broiler-Human:        PENDING
    internal static int ReadDepth(byte[] code, int pc)
    {
        var opcode = (JsOpcode)code[pc];
        var fixedDepth = FixedReads[(int)opcode];

        if (fixedDepth >= 0)
        {
            return fixedDepth;
        }

        var operand = Operand(code, pc, opcode);
        return Depth(opcode, operand, Pops(opcode, operand));
    }

    /// <summary>The read depth of one instruction, given its operand and its pop count.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=790494
    // Broiler-Falsified-If: for some opcode the arm reads a slot deeper than the depth this answers
    // Broiler-Human:        PENDING
    private static int Depth(JsOpcode opcode, uint operand, int pops)
    {
        var peeks = opcode switch
        {
            // What a duplication or a pick copies, and the one value an arm reads without popping.
            JsOpcode.Duplicate or JsOpcode.ArrayHoles or JsOpcode.RunStaticElements or
                JsOpcode.IterateNextAsync => 1,
            JsOpcode.DuplicateTwo => 2,
            JsOpcode.Pick => checked((int)operand + 1),

            // The object, the Array or the scope that stays under what is popped.
            JsOpcode.DefineField or JsOpcode.DefineGetter or JsOpcode.DefineSetter or
                JsOpcode.SetPrototypeLiteral or JsOpcode.ArrayAppend or JsOpcode.SpreadArray or
                JsOpcode.SpreadObject or JsOpcode.DisposeAdd => pops + 1,
            JsOpcode.DefineIndexed or JsOpcode.DefineMethod => pops + 1,

            // The constructor and the home object under the key and the value.
            JsOpcode.DefineClassElement => pops + 2,
            _ => 0,
        };

        return System.Math.Max(pops, peeks);
    }

    /// <summary>How many slots the instruction at <paramref name="pc"/> pops, as the verifier counted them.</summary>
    /// <param name="code">The code section.</param>
    /// <param name="pc">The instruction's offset.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=0FA930
    // Broiler-Falsified-If: it answers other than JsOpcodes.TryDescribe's pops for the instruction and its operand
    // Broiler-Human:        PENDING
    internal static int Pops(byte[] code, int pc)
    {
        var opcode = (JsOpcode)code[pc];
        var fixedPops = FixedPops[(int)opcode];
        return fixedPops >= 0 ? fixedPops : Pops(opcode, Operand(code, pc, opcode));
    }

    /// <summary>Each opcode's pop count where its operand does not move it, and minus one where it does.</summary>
    /// <remarks>
    /// <b>Built from <see cref="JsOpcodes.TryDescribe"/> and nothing else</b>: an opcode is fixed when two
    /// operands far apart give the same count, and every opcode whose count is read off its operand -
    /// a call's arguments, an array's elements, a class's heritage - gives two different ones. An
    /// undefined byte is minus one, so it reaches <see cref="Pops(JsOpcode, uint)"/>'s refusal.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=FF9330
    // Broiler-Falsified-If: an entry other than minus one differs from TryDescribe's pops for some operand of that opcode
    // Broiler-Human:        PENDING
    private static readonly int[] FixedPops = BuildFixed(reads: false);

    /// <summary>Each opcode's read depth where its operand does not move it, and minus one where it does.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=63C412
    // Broiler-Falsified-If: an entry other than minus one differs from the read depth the slow path answers for some operand of that opcode
    // Broiler-Human:        PENDING
    private static readonly int[] FixedReads = BuildFixed(reads: true);

    /// <summary>Builds one of the two fixed tables by asking the slow path at two operands far apart.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D2B3E8
    // Broiler-Falsified-If: an opcode whose count varies with its operand gets an entry other than minus one
    // Broiler-Human:        PENDING
    private static int[] BuildFixed(bool reads)
    {
        var table = new int[256];

        for (var value = 0; value < table.Length; value++)
        {
            var opcode = (JsOpcode)value;

            if (!JsOpcodes.IsDefined((byte)value) ||
                !JsOpcodes.TryDescribe(opcode, 0, out var low, out _) ||
                !JsOpcodes.TryDescribe(opcode, 1, out var one, out _) ||
                !JsOpcodes.TryDescribe(opcode, 200, out var high, out _) ||
                low != high || low != one || opcode == JsOpcode.Pick)
            {
                table[value] = -1;
                continue;
            }

            table[value] = reads ? Depth(opcode, 0, low) : low;
        }

        return table;
    }

    /// <summary>The verifier's pop count, which a verified instruction always has.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=BA50DF
    // Broiler-Falsified-If: it answers a count for an opcode TryDescribe does not describe
    // Broiler-Human:        PENDING
    private static int Pops(JsOpcode opcode, uint operand) =>
        JsOpcodes.TryDescribe(opcode, operand, out var pops, out _)
            ? pops
            : throw new JsAbort(JsAbortKind.InternalDefect, "a value helper ran an undefined opcode");

    /// <summary>The instruction's operand, decoded as the verifier decodes it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F7D4AE
    // Broiler-Falsified-If: for some operand shape it answers other than the verifier's decoding of the same bytes
    // Broiler-Human:        PENDING
    internal static uint Operand(byte[] code, int pc, JsOpcode opcode) =>
        JsOpcodes.Shape(opcode) switch
        {
            JsOperandShape.U8 => code[pc + 1],
            JsOperandShape.U16 => (uint)(code[pc + 1] | (code[pc + 2] << 8)),
            JsOperandShape.U32 => (uint)(
                code[pc + 1] |
                (code[pc + 2] << 8) |
                (code[pc + 3] << 16) |
                (code[pc + 4] << 24)),
            JsOperandShape.U8U16 => (uint)(
                (code[pc + 1] << 16) | code[pc + 2] | (code[pc + 3] << 8)),
            _ => 0,
        };
}
