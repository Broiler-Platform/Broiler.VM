// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   14
// Annotated:        14/14
// Exempt:           11
// Human-reviewed:   0/14
// IP risk:          Low
// Security risk:    Critical
// Criteria:         11/11
// Resource impact:  2/10 max
// Unverified:       14
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.JavaScript.Format;

/// <summary>
/// What a form that writes a unit's code has to know of the whole unit first: the operand height and scope depth at every instruction, and which bindings no closure or name search reaches,
/// so that they need no scope record.
/// </summary>
/// <remarks>
/// It says nothing of how any form writes an instruction. The universal form's lowering over cells begins with one.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=5FD144
// Broiler-Falsified-If: a height or depth it answers is not the verifier's at that instruction, or a binding it keeps out of the scope records can be reached from outside the activation
// Broiler-Human:        PENDING
public sealed class JsUnitLayout
{
    /// <summary>The most argument words a region holds; a <c>LoadArgument</c> past them is a helper.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=88864F
    // Broiler-Human:        PENDING
    public const int ArgumentCeiling = 256;

    /// <summary>The most resident words a region holds; a unit that would need more has none.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BD1083
    // Broiler-Human:        PENDING
    public const int ResidentCeiling = 65536;

    /// <summary>
    /// Whether an instruction can suspend its frame: <c>Yield</c>, <c>YieldDelegate</c>, <c>Await</c>, and the
    /// <c>EnterBody</c> seam a generator's parameter prologue stops at.
    /// </summary>
    /// <param name="opcode">An opcode.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=BC9016
    // Broiler-Falsified-If: an arm of the dispatch loop can suspend its frame and its opcode is not one of these
    // Broiler-Human:        PENDING
    public static bool IsSuspension(JsOpcode opcode) =>
        opcode is JsOpcode.Yield or JsOpcode.YieldDelegate or JsOpcode.Await or JsOpcode.EnterBody;

    private readonly int[] heights;
    private readonly int[] depths;
    private readonly int[] residentBase;
    private readonly int[] residentSlots;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=B2AA9F
    // Broiler-Falsified-If: a field is given another value than TryRead found
    // Broiler-Human:        PENDING
    private JsUnitLayout(
        int unitIndex, int first, int end, int[] heights, int[] depths, int argumentWords, int residentWords, int[] residentBase, int[] residentSlots, int unreached)
    {
        UnitIndex = unitIndex;
        First = first;
        End = end;
        this.heights = heights;
        this.depths = depths;
        ArgumentWords = argumentWords;
        ResidentWords = residentWords;
        this.residentBase = residentBase;
        this.residentSlots = residentSlots;
        Unreached = unreached;
    }

    /// <summary>Which code unit of the image this is the plan of.</summary>
    public int UnitIndex { get; }

    /// <summary>The offset of the unit's first instruction.</summary>
    public int First { get; }

    /// <summary>The first offset past the unit.</summary>
    public int End { get; }

    /// <summary>How many words at the region's start hold the activation's arguments.</summary>
    public int ArgumentWords { get; }

    /// <summary>How many words after the arguments hold resident bindings.</summary>
    public int ResidentWords { get; }

    /// <summary>
    /// The lowest scope depth no closure, eval, name search or mapped <c>arguments</c> reaches, or the largest integer when every
    /// depth is reached: whether or not anything is declared at it.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=9EC458
    // Broiler-Falsified-If: something outside the activation can hold the record of a depth at or above it
    // Broiler-Human:        PENDING
    public int Unreached { get; }

    /// <summary>How many slots the record at <paramref name="depth"/> declares, resident or not.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=07DCF2
    // Broiler-Human:        PENDING
    public int DeclaredSlotsOf(int depth) => (uint)depth < (uint)residentSlots.Length ? residentSlots[depth] : 0;

    /// <summary>How many scope depths the plan describes: one past the deepest the unit reaches.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6CEDCA
    // Broiler-Human:        PENDING
    public int Depths => residentBase.Length;

    /// <summary>The operand-stack height before the instruction at <paramref name="pc"/>, or -1 where no instruction starts or none is reached.</summary>
    /// <param name="pc">An offset of the code section.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=782F5C
    // Broiler-Falsified-If: it answers a height for an offset outside the unit or not an instruction start, or a height other than the verifier's abstract height there
    // Broiler-Human:        PENDING
    public int HeightAt(int pc) =>
        (uint)(pc - First) < (uint)heights.Length ? heights[pc - First] : -1;

    /// <summary>The scope depth before the instruction at <paramref name="pc"/>, or -1 where none is reached.</summary>
    /// <param name="pc">An offset of the code section.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=74F33E
    // Broiler-Falsified-If: it answers a depth other than the verifier's scope depth at a reached instruction
    // Broiler-Human:        PENDING
    public int DepthAt(int pc) =>
        (uint)(pc - First) < (uint)depths.Length ? depths[pc - First] : -1;

    /// <summary>The region word of the first slot of the resident environment at <paramref name="depth"/>, or -1 when it is not resident.</summary>
    /// <param name="depth">A scope depth of the unit.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=941DCD
    // Broiler-Falsified-If: two resident environments share a word, a resident word overlaps the arguments or the operand stack, or a depth a closure, an eval, a with, a name search or a mapped arguments object can reach answers a word
    // Broiler-Human:        PENDING
    public int ResidentBaseOf(int depth) =>
        (uint)depth < (uint)residentBase.Length ? residentBase[depth] : -1;

    /// <summary>How many region words the resident environment at <paramref name="depth"/> takes, or zero.</summary>
    /// <param name="depth">A scope depth of the unit.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=3D2019
    // Broiler-Falsified-If: it answers fewer words than an instance of the environment at that depth declares
    // Broiler-Human:        PENDING
    public int ResidentSlotsOf(int depth) =>
        ResidentBaseOf(depth) < 0 ? 0 : residentSlots[depth];

    /// <summary>Reads the layout of one unit, or answers why it has none.</summary>
    /// <param name="image">The program the unit belongs to.</param>
    /// <param name="unitIndex">Which code unit of <paramref name="image"/> to read.</param>
    /// <param name="residentBindings">Whether any binding may stay out of the scope records.</param>
    /// <param name="layout">The layout, when the answer is <see langword="true"/>.</param>
    /// <param name="refusal">Why there is none, when the answer is <see langword="false"/>.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=E76022
    // Broiler-Falsified-If: a depth is resident that a closure, an eval, a with, a name search or a mapped arguments object can reach
    // Broiler-Human:        PENDING
    public static bool TryRead(JsNativeProgramImage image, int unitIndex, bool residentBindings, out JsUnitLayout layout, out string refusal)
    {
        layout = null!;

        if ((uint)unitIndex >= (uint)image.Functions.Length)
        {
            refusal = "the image has no code unit " + unitIndex;
            return false;
        }

        var row = image.Functions[unitIndex];

        if (row.CodeLength == 0 || (long)row.CodeOffset + row.CodeLength > image.Code.Length)
        {
            refusal = "the unit's code range is empty or runs past the artifact's code";
            return false;
        }

        var code = image.Code;
        var first = (int)row.CodeOffset;
        var end = first + (int)row.CodeLength;
        var span = end - first;
        var heights = new int[span];
        var depths = new int[span];
        System.Array.Fill(heights, -1);
        System.Array.Fill(depths, -1);

        if (!Walk(image, unitIndex, first, end, heights, depths, out refusal))
        {
            return false;
        }

        var flags = (JsFormat.FunctionFlags)row.Flags;

        // ---- residency ---------------------------------------------------------------------------
        // A GENERATOR'S OR AN ASYNC FUNCTION'S BINDINGS ARE AS RESIDENT AS ANY OTHER UNIT'S:
        // the frame codec carries the resident words into the frame's scope records when the frame
        // suspends, and back into the region when it resumes.
        var eligible = residentBindings &&
            (flags & (JsFormat.FunctionFlags.ProgramBody | JsFormat.FunctionFlags.EvalCode)) == 0;

        // AN `arguments` OBJECT REACHES THE PARAMETERS ONLY WHERE THE LANGUAGE JOINS IT TO THEM: in sloppy code that names some, as plain names. Any other holds what was passed and nothing else.
        var joined = (flags & (JsFormat.FunctionFlags.Strict | JsFormat.FunctionFlags.BindsParameters)) == 0 && row.ParameterCount != 0;
        var poisoned = joined && (flags & JsFormat.FunctionFlags.UsesArguments) != 0 ? 0 : -1;
        var deepest = 0;
        System.Span<int> slots = stackalloc int[(int)JsFormat.CeilingScopeDepth + 2];
        slots.Clear();
        slots[0] = (int)row.ScopeSlots;
        var arguments = 0;

        for (var at = first; at < end; at += JsOpcodes.InstructionWidth((JsOpcode)code[at]))
        {
            var opcode = (JsOpcode)code[at];
            var depth = depths[at - first];

            switch (opcode)
            {
                case JsOpcode.CallEval or JsOpcode.CallEvalSpread or JsOpcode.PushObjectScope or
                    JsOpcode.ResolveName or JsOpcode.LoadEvalName or JsOpcode.LoadEvalNameOrUndefined or
                    JsOpcode.StoreEvalName or JsOpcode.LoadEvalNameWithBase or JsOpcode.DeleteEvalName or
                    JsOpcode.StoreEvalVariable or JsOpcode.WithBaseObject or
                    // (Added 2026-12-01, at SJL-15.3's window 1, under the owner's answer 34: an eval variable is made on
                    // the record itself; the arm ended "JsOpcode.StoreEvalVariable or JsOpcode.WithBaseObject:".)
                    JsOpcode.SetEvalVariable:
                    eligible = false;
                    break;

                case JsOpcode.NewArguments when joined:
                    poisoned = System.Math.Max(poisoned, 0);
                    break;

                case JsOpcode.Closure when depth >= 0:
                    poisoned = System.Math.Max(poisoned, depth);
                    break;

                case JsOpcode.PushScope when depth >= 0 && depth + 1 < slots.Length:
                    slots[depth + 1] = System.Math.Max(slots[depth + 1], (int)Operand(code, at, opcode));
                    deepest = System.Math.Max(deepest, depth + 1);
                    break;

                case JsOpcode.CopyScope when depth >= 0 && depth < slots.Length:
                    slots[depth] = System.Math.Max(slots[depth], (int)Operand(code, at, opcode));
                    break;

                case JsOpcode.LoadArgument when heights[at - first] >= 0:
                    var argument = (int)Operand(code, at, opcode);

                    if (argument < ArgumentCeiling)
                    {
                        arguments = System.Math.Max(arguments, argument + 1);
                    }

                    break;
            }

            deepest = System.Math.Max(deepest, depth);
        }

        var residentBase = new int[deepest + 1];
        var residentSlots = new int[deepest + 1];
        var resident = 0L;

        for (var depth = 0; depth <= deepest; depth++)
        {
            residentBase[depth] = -1;
            residentSlots[depth] = slots[depth];

            if (eligible && depth > poisoned && slots[depth] > 0)
            {
                residentBase[depth] = arguments + (int)resident;
                resident += slots[depth];
            }
        }

        if (resident > ResidentCeiling)
        {
            System.Array.Fill(residentBase, -1);
            resident = 0;
        }

        layout = new JsUnitLayout(
            unitIndex, first, end, heights, depths, arguments, (int)resident, residentBase, residentSlots, eligible ? poisoned + 1 : int.MaxValue);
        refusal = string.Empty;
        return true;
    }

    // ---- the walk ----------------------------------------------------------------------------------

    /// <summary>The verifier's abstract pass over one unit: the operand height and scope depth at every instruction.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=7D275C
    // Broiler-Falsified-If: it answers a height or depth at an instruction other than the verifier's, or accepts a join of two different states
    // Broiler-Human:        PENDING
    private static bool Walk(
        JsNativeProgramImage image, int unitIndex, int first, int end, int[] heights, int[] depths, out string refusal)
    {
        var code = image.Code;
        var pending = new System.Collections.Generic.Stack<int>();

        if (!Seed(first, 0, 0, first, heights, depths, pending, out refusal))
        {
            return false;
        }

        foreach (var region in image.Regions)
        {
            if (region.FunctionIndex == (uint)unitIndex &&
                !Seed((int)region.HandlerOffset, (int)region.StackHeight + 1, (int)region.ScopeDepth, first, heights, depths, pending, out refusal))
            {
                return false;
            }
        }

        while (pending.Count != 0)
        {
            var at = pending.Pop();

            while (true)
            {
                var opcode = (JsOpcode)code[at];
                var width = JsOpcodes.InstructionWidth(opcode);
                var operand = Operand(code, at, opcode);
                var height = heights[at - first];
                var depth = depths[at - first];

                if (!JsOpcodes.TryDescribe(opcode, operand, out var pops, out var pushes) || height < pops)
                {
                    refusal = "the `" + opcode + "` at " + at + " pops more than its height holds";
                    return false;
                }

                var after = height - pops + pushes;
                var afterDepth = opcode switch
                {
                    JsOpcode.PushScope or JsOpcode.PushObjectScope => depth + 1,
                    JsOpcode.PopScope => depth - 1,
                    _ => depth,
                };

                if (JsOpcodes.HasCodeTarget(opcode))
                {
                    var targetHeight = opcode switch
                    {
                        JsOpcode.ForInNext or JsOpcode.IterateNext or
                            JsOpcode.IterateCloseAsync or JsOpcode.DisposeStep => height - 1,
                        JsOpcode.IterateAwaitStep => height - 2,
                        _ => after,
                    };

                    if (!Seed((int)operand, targetHeight, afterDepth, first, heights, depths, pending, out refusal))
                    {
                        return false;
                    }
                }

                if (JsOpcodes.IsTerminal(opcode))
                {
                    break;
                }

                var next = at + width;

                if (next >= end)
                {
                    refusal = "the `" + opcode + "` at " + at + " falls off the end of its unit";
                    return false;
                }

                if (heights[next - first] < 0)
                {
                    heights[next - first] = after;
                    depths[next - first] = afterDepth;
                    at = next;
                    continue;
                }

                if (heights[next - first] != after || depths[next - first] != afterDepth)
                {
                    refusal = "two paths reach " + next + " with different operand heights or scope depths";
                    return false;
                }

                break;
            }
        }

        refusal = string.Empty;
        return true;
    }

    /// <summary>Records the state at an offset the walk has not reached, or checks it against the one it has.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=732B2F
    // Broiler-Falsified-If: it records a state at an offset outside the unit, or accepts a second state that differs from the first
    // Broiler-Human:        PENDING
    private static bool Seed(
        int at,
        int height,
        int depth,
        int first,
        int[] heights,
        int[] depths,
        System.Collections.Generic.Stack<int> pending,
        out string refusal)
    {
        var local = at - first;

        if ((uint)local >= (uint)heights.Length || height < 0 || depth < 0)
        {
            refusal = "the walk reaches " + at + " outside its unit or below an empty stack";
            return false;
        }

        if (heights[local] < 0)
        {
            heights[local] = height;
            depths[local] = depth;
            pending.Push(at);
            refusal = string.Empty;
            return true;
        }

        refusal = heights[local] == height && depths[local] == depth
            ? string.Empty
            : "two paths reach " + at + " with different operand heights or scope depths";

        return refusal.Length == 0;
    }

    /// <summary>
    /// An instruction's operand, as the verifier decodes it: a <c>U8U16</c> operand is its depth above the
    /// sixteen bits of its index.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F7D4AE
    // Broiler-Human:        PENDING
    internal static uint Operand(byte[] code, int pc, JsOpcode opcode) =>
        JsOpcodes.Shape(opcode) switch
        {
            JsOperandShape.U8 => code[pc + 1],
            JsOperandShape.U16 => (uint)(code[pc + 1] | (code[pc + 2] << 8)),
            JsOperandShape.U32 => (uint)(code[pc + 1] | (code[pc + 2] << 8) | (code[pc + 3] << 16) | (code[pc + 4] << 24)),
            JsOperandShape.U8U16 => (uint)((code[pc + 1] << 16) | code[pc + 2] | (code[pc + 3] << 8)),
            _ => 0,
        };
}
