// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   54
// Annotated:        54/54
// Exempt:           28
// Human-reviewed:   0/54
// IP risk:          Low
// Security risk:    High
// Criteria:         13/13
// Resource impact:  4/10 max
// Unverified:       54
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;
using Broiler.VM.Profile.JavaScript.Format;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>What a slot of a typed body holds: a JavaScript value, a binary64 word, or a truth value as a word.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4D8975
// Broiler-Human:        PENDING
internal enum JsWordType : byte
{
    None = 0,
    Number = 1,
    Truth = 2,
    Value = 3,
}

/// <summary>
/// The typed body of one function: its bindings as locals and its arithmetic as word instructions, wherever
/// the code alone shows that a slot is always a Number.
/// </summary>
/// <remarks>
/// <para>
/// <b>What qualifies.</b> A plain function or script body with no handler, whose every instruction is one of
/// a list that neither reads nor captures the function's own scope records. Nothing outside the activation
/// can then see those records, so its bindings live in the frame, a block's record is never made, and copying
/// one for an iteration is nothing.
/// </para>
/// <para>
/// <b>How a type is known.</b> By abstract interpretation to a fixed point, starting from "nothing yet" and
/// moving only toward "value". A binding is a Number when every store to it is one and it is certainly stored
/// before each read. An instruction that needs a value where a word stands sends the demand back to whatever
/// made the word, which then boxes it, and the interpretation starts again.
/// </para>
/// <para>
/// <b>Parameters are the one assumption, and it is tested.</b> A body that computes with a parameter is
/// written for Number arguments behind a test of them, and the untyped body follows it for every other call.
/// Both are in the artifact and both are the same function; nothing is recompiled or observed over time.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=233469
// Broiler-Falsified-If: a word instruction runs on a slot that could hold a value other than a Number, or a binding is read before it is stored without the ReferenceError the language gives
// Broiler-Human:        PENDING
internal sealed class JsUniversalTyping
{
    // Rows of the family that no JavaScript opcode is: words in and out, and bindings reached past the frame.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A555F1
    // Broiler-Human:        PENDING
    internal const byte F64Add = 0xC0;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=14D1B6
    // Broiler-Human:        PENDING
    internal const byte F64Sub = 0xC1;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=05BA47
    // Broiler-Human:        PENDING
    internal const byte F64Mul = 0xC2;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=42809F
    // Broiler-Human:        PENDING
    internal const byte F64Div = 0xC3;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AE4988
    // Broiler-Human:        PENDING
    internal const byte F64Neg = 0xC4;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B5D7C9
    // Broiler-Human:        PENDING
    internal const byte F64Lt = 0xC5;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=EE8790
    // Broiler-Human:        PENDING
    internal const byte F64Le = 0xC6;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2E1DAC
    // Broiler-Human:        PENDING
    internal const byte F64Gt = 0xC7;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=05FC18
    // Broiler-Human:        PENDING
    internal const byte F64Ge = 0xC8;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=CA8FCE
    // Broiler-Human:        PENDING
    internal const byte F64Eq = 0xC9;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=8C2E31
    // Broiler-Human:        PENDING
    internal const byte F64Ne = 0xCA;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2E59C5
    // Broiler-Human:        PENDING
    internal const byte I32Eqz = 0xCB;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7F689C
    // Broiler-Human:        PENDING
    internal const byte IsNumberParameter = 0xD0;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5344D9
    // Broiler-Human:        PENDING
    internal const byte NumberParameter = 0xD1;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E83B75
    // Broiler-Human:        PENDING
    internal const byte Parameter = 0xD2;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F03D57
    // Broiler-Human:        PENDING
    internal const byte BoxNumber = 0xD3;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=8942C5
    // Broiler-Human:        PENDING
    internal const byte BoxTruth = 0xD4;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=50B923
    // Broiler-Human:        PENDING
    internal const byte UnboxNumber = 0xD5;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D5C1DC
    // Broiler-Human:        PENDING
    internal const byte LoadOuter = 0xD6;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5D17BB
    // Broiler-Human:        PENDING
    internal const byte StoreOuter = 0xD7;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A23AD8
    // Broiler-Human:        PENDING
    internal const byte InitialiseOuter = 0xD8;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7B4B4B
    // Broiler-Human:        PENDING
    internal const byte LoadEmpty = 0xD9;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=593024
    // Broiler-Human:        PENDING
    internal const byte RequireInitialised = 0xDA;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=495797
    // Broiler-Human:        PENDING
    internal const byte ReturnNumber = 0xDB;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BBF98F
    // Broiler-Human:        PENDING
    internal const byte GetIndexNumber = 0xDC;
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D84BDC
    // Broiler-Human:        PENDING
    internal const byte SetIndexNumber = 0xDD;

    /// <summary>The first of the rows that compute over two Numbers in the engine: one per opcode of <see cref="Computed"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C1B671
    // Broiler-Human:        PENDING
    internal const byte ComputedFirst = 0xE8;

    /// <summary>The opcodes whose arithmetic on two Numbers no word primitive states.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=82BE43
    // Broiler-Human:        PENDING
    internal static readonly JsOpcode[] Computed =
    [
        JsOpcode.Remainder, JsOpcode.Exponent, JsOpcode.BitwiseOr, JsOpcode.BitwiseAnd, JsOpcode.BitwiseXor,
        JsOpcode.ShiftLeft, JsOpcode.ShiftRight, JsOpcode.ShiftRightUnsigned,
    ];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BA8A1A
    // Broiler-Human:        PENDING
    private readonly record struct Variable(int Scope, int Slot);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C35C9A
    // Broiler-Human:        PENDING
    private readonly record struct Cell(JsWordType Type, int[] Producers);

    /// <summary>What is known before one instruction.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=ECF8BC
    // Broiler-Human:        PENDING
    private sealed record State(Cell[] Stack, int[] Scopes, HashSet<Variable> Stored);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B51671
    // Broiler-Human:        PENDING
    private readonly byte[] code;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=726530
    // Broiler-Human:        PENDING
    private readonly JsFunctionRow row;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4F0D0F
    // Broiler-Human:        PENDING
    private readonly IReadOnlyList<byte[]> constants;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=73C789
    // Broiler-Human:        PENDING
    private readonly int start;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=24D103
    // Broiler-Human:        PENDING
    private readonly int end;

    // The fixed point: each only ever grows.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=270D70
    // Broiler-Falsified-If: an entry is weakened once it was set
    // Broiler-Human:        PENDING
    private readonly Dictionary<Variable, JsWordType> variables = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=56054F
    // Broiler-Human:        PENDING
    private readonly HashSet<int> boxed = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2DBFB4
    // Broiler-Human:        PENDING
    private readonly HashSet<int> numbers;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=AC6749
    // Broiler-Human:        PENDING
    private readonly SortedDictionary<int, State> states = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6B2084
    // Broiler-Human:        PENDING
    private JsUniversalTyping(JsArtifactImage image, int unit, HashSet<int> assumed)
    {
        code = image.Code;
        row = image.Functions[unit];
        constants = image.Constants;
        start = (int)row.CodeOffset;
        end = start + (int)row.CodeLength;
        numbers = assumed;
    }

    /// <summary>A typed body, ready to be written, and the parameters it assumes to be Numbers.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=C7D964
    // Broiler-Human:        PENDING
    internal static bool TryType(JsArtifactImage image, int unit, int[] heights, out JsUniversalTyping body)
    {
        body = null!;
        var row = image.Functions[unit];

        if (!Qualifies(image, row, heights, out var computes))
        {
            return false;
        }

        // Every parameter is assumed first; one that some store shows to be otherwise is dropped, and the
        // parameters nothing computes with are dropped at the end, so the test asks no more than it must.
        var assumed = Enumerable.Range(0, (int)row.ParameterCount).ToHashSet();

        while (true)
        {
            var attempt = new JsUniversalTyping(image, unit, [.. assumed]);

            if (!attempt.Solve())
            {
                return false;
            }

            var kept = attempt.numbers.Where(attempt.Computes).ToHashSet();

            if (kept.SetEquals(assumed))
            {
                body = attempt;
                break;
            }

            assumed = kept;
        }

        // A body with no word in it anywhere would be the untyped body at twice the size.
        return computes && body.Worthwhile();
    }

    /// <summary>The parameters the body may only run with when they are Numbers.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9AAFB9
    // Broiler-Human:        PENDING
    internal IEnumerable<int> Assumed => numbers.Order();

    // ---- what qualifies ------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=CCB182
    // Broiler-Falsified-If: a function whose own scope records something outside the activation can reach qualifies
    // Broiler-Human:        PENDING
    private static bool Qualifies(JsArtifactImage image, JsFunctionRow row, int[] heights, out bool computes)
    {
        computes = false;

        const JsFormat.FunctionFlags Excluded =
            JsFormat.FunctionFlags.Generator | JsFormat.FunctionFlags.Async | JsFormat.FunctionFlags.ClassConstructor |
            JsFormat.FunctionFlags.DerivedConstructor | JsFormat.FunctionFlags.BindsParameters |
            JsFormat.FunctionFlags.UsesArguments | JsFormat.FunctionFlags.EvalCode;

        if (((JsFormat.FunctionFlags)row.Flags & Excluded) != 0 || row.ParameterCount > row.ScopeSlots)
        {
            return false;
        }

        var start = row.CodeOffset;
        var end = start + row.CodeLength;

        foreach (var region in image.ExceptionRegions)
        {
            if (region.HandlerOffset >= start && region.HandlerOffset < end)
            {
                return false;
            }
        }

        for (var at = (int)start; at < (int)end; at++)
        {
            if (heights[at] < 0)
            {
                continue;
            }

            var opcode = (JsOpcode)image.Code[at];

            if (!Admits(opcode))
            {
                return false;
            }

            computes |= opcode is JsOpcode.Subtract or JsOpcode.Multiply or JsOpcode.Divide or JsOpcode.Add or JsOpcode.Increment or
                JsOpcode.Decrement or JsOpcode.LessThan or JsOpcode.LessThanOrEqual or JsOpcode.GreaterThan or JsOpcode.GreaterThanOrEqual;
        }

        return true;
    }

    /// <summary>The instructions whose arm touches nothing of the scope list but what this file translates.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=142956
    // Broiler-Falsified-If: an instruction whose arm reads, captures or replaces the activation's scope list is admitted
    // Broiler-Human:        PENDING
    private static bool Admits(JsOpcode opcode) => opcode is
        JsOpcode.Nop or JsOpcode.LoadUndefined or JsOpcode.LoadNull or JsOpcode.LoadTrue or JsOpcode.LoadFalse or JsOpcode.LoadConstant or
        JsOpcode.LoadThis or JsOpcode.LoadNewTarget or JsOpcode.LoadArgument or JsOpcode.RestArguments or
        JsOpcode.LoadScoped or JsOpcode.StoreScoped or JsOpcode.InitialiseScoped or JsOpcode.PushScope or JsOpcode.PopScope or JsOpcode.CopyScope or
        JsOpcode.LoadGlobal or JsOpcode.StoreGlobal or JsOpcode.LoadGlobalOrUndefined or JsOpcode.DeclareGlobal or JsOpcode.DeclareGlobalLet or
        JsOpcode.DeclareGlobalConst or JsOpcode.InitialiseGlobalLexical or
        JsOpcode.NewObject or JsOpcode.NewArray or JsOpcode.GetProperty or JsOpcode.SetProperty or JsOpcode.GetIndex or JsOpcode.SetIndex or
        JsOpcode.DefineField or JsOpcode.DefineIndexed or JsOpcode.DeleteProperty or JsOpcode.DeleteIndex or JsOpcode.ArrayAppend or JsOpcode.ArrayHoles or
        JsOpcode.Call or JsOpcode.Construct or JsOpcode.Return or JsOpcode.ReturnUndefined or
        JsOpcode.Add or JsOpcode.Subtract or JsOpcode.Multiply or JsOpcode.Divide or JsOpcode.Remainder or JsOpcode.Exponent or
        JsOpcode.Negate or JsOpcode.ToNumber or JsOpcode.ToNumeric or JsOpcode.Increment or JsOpcode.Decrement or JsOpcode.Not or JsOpcode.BitwiseNot or
        JsOpcode.LessThan or JsOpcode.LessThanOrEqual or JsOpcode.GreaterThan or JsOpcode.GreaterThanOrEqual or
        JsOpcode.StrictEquals or JsOpcode.StrictNotEquals or JsOpcode.LooseEquals or JsOpcode.LooseNotEquals or
        JsOpcode.BitwiseOr or JsOpcode.BitwiseAnd or JsOpcode.BitwiseXor or JsOpcode.ShiftLeft or JsOpcode.ShiftRight or JsOpcode.ShiftRightUnsigned or
        JsOpcode.TypeOf or JsOpcode.InstanceOf or JsOpcode.In or JsOpcode.Void or JsOpcode.RequireCoercible or JsOpcode.ToPropertyKey or
        JsOpcode.Jump or JsOpcode.JumpIfFalse or JsOpcode.JumpIfTrue or JsOpcode.Throw or JsOpcode.ForInStart or JsOpcode.ForInNext or
        JsOpcode.Pop or JsOpcode.Duplicate or JsOpcode.DuplicateTwo or JsOpcode.Swap or JsOpcode.Pick or JsOpcode.ThrowImmutable;

    // ---- the fixed point -----------------------------------------------------------------------------

    /// <summary>Interprets until nothing changes, or answers false for a unit whose scopes do not nest statically.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=B57349
    // Broiler-Falsified-If: it answers true while some instruction's state would still change
    // Broiler-Human:        PENDING
    private bool Solve()
    {
        while (true)
        {
            states.Clear();
            var pending = new Stack<int>();
            var entry = new State([], [-1], []);

            for (var parameter = 0; parameter < (int)row.ParameterCount; parameter++)
            {
                entry.Stored.Add(new Variable(-1, parameter));
                Raise(new Variable(-1, parameter), numbers.Contains(parameter) ? JsWordType.Number : JsWordType.Value);
            }

            states[start] = entry;
            pending.Push(start);
            var settled = true;

            while (settled && pending.TryPop(out var at))
            {
                switch (Interpret(at, states[at], out var next))
                {
                    case Answer.Again:
                        settled = false;
                        break;

                    case Answer.Unsuitable:
                        return false;

                    default:
                        foreach (var (target, state) in next)
                        {
                            switch (Join(target, state))
                            {
                                case Answer.Again: settled = false; break;
                                case Answer.Unsuitable: return false;
                                case Answer.Changed: pending.Push(target); break;
                            }

                            if (!settled)
                            {
                                break;
                            }
                        }

                        break;
                }
            }

            if (settled)
            {
                return true;
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F040E8
    // Broiler-Human:        PENDING
    private enum Answer : byte
    {
        Same,
        Changed,
        Again,
        Unsuitable,
    }

    /// <summary>Merges what one path knows into what is known at <paramref name="target"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=9AF175
    // Broiler-Falsified-If: two paths that disagree about a slot's type or about a binding's having been stored are merged into the stronger claim
    // Broiler-Human:        PENDING
    private Answer Join(int target, State state)
    {
        if (!states.TryGetValue(target, out var known))
        {
            states[target] = state;
            return Answer.Changed;
        }

        if (!known.Scopes.AsSpan().SequenceEqual(state.Scopes) || known.Stack.Length != state.Stack.Length)
        {
            return Answer.Unsuitable;
        }

        var stack = (Cell[])known.Stack.Clone();
        var changed = false;

        for (var slot = 0; slot < stack.Length; slot++)
        {
            if (stack[slot].Type != state.Stack[slot].Type)
            {
                Demand(stack[slot]);
                Demand(state.Stack[slot]);
                return Answer.Again;
            }

            var producers = stack[slot].Producers.Union(state.Stack[slot].Producers).Order().ToArray();

            if (producers.Length != stack[slot].Producers.Length)
            {
                stack[slot] = stack[slot] with { Producers = producers };
                changed = true;
            }
        }

        var stored = new HashSet<Variable>(known.Stored);
        stored.IntersectWith(state.Stored);

        if (!changed && stored.Count == known.Stored.Count)
        {
            return Answer.Same;
        }

        states[target] = new State(stack, known.Scopes, stored);
        return Answer.Changed;
    }

    /// <summary>Has whatever made a word box it; nothing to do for a value.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=652D3F
    // Broiler-Falsified-If: a word still reaches an instruction that reads a value there
    // Broiler-Human:        PENDING
    private bool Demand(Cell cell)
    {
        if (cell.Type == JsWordType.Value)
        {
            return false;
        }

        boxed.UnionWith(cell.Producers);
        return true;
    }

    /// <summary>Widens a binding's type, and answers whether that changed it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=8A86C5
    // Broiler-Falsified-If: a binding's type is narrowed after an instruction was typed by it
    // Broiler-Human:        PENDING
    private bool Raise(Variable variable, JsWordType type)
    {
        var known = variables.GetValueOrDefault(variable);
        var merged = known == JsWordType.None || known == type ? type : JsWordType.Value;

        if (merged == known)
        {
            return false;
        }

        variables[variable] = merged;

        if (merged == JsWordType.Value && variable.Scope == -1)
        {
            numbers.Remove(variable.Slot);
        }

        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=248E0A
    // Broiler-Human:        PENDING
    private uint Operand(int at) =>
        JsOpcodes.Shape((JsOpcode)code[at]) == JsOperandShape.None ? 0 : JsValueWindows.Operand(code, at, (JsOpcode)code[at]);

    /// <summary>The binding a scoped instruction names, or false when it is outside the function.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D7788D
    // Broiler-Falsified-If: a binding of an enclosing function is answered as this one's
    // Broiler-Human:        PENDING
    private bool TryVariable(int at, int[] scopes, out Variable variable)
    {
        var depth = (int)(Operand(at) >> 16);
        var slot = (int)(Operand(at) & 0xFFFF);

        if (depth >= scopes.Length)
        {
            variable = default;
            return false;
        }

        variable = new Variable(scopes[scopes.Length - 1 - depth], slot);
        return true;
    }

    /// <summary>What an instruction leaves, given what stands before it, with the paths out of it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=B7BD60
    // Broiler-Falsified-If: a result is given the type Number for some operands that make it anything else
    // Broiler-Human:        PENDING
    private Answer Interpret(int at, State state, out List<(int Target, State State)> next)
    {
        next = [];
        var opcode = (JsOpcode)code[at];
        var operand = Operand(at);
        JsOpcodes.TryDescribe(opcode, operand, out var pops, out var pushes);
        var stack = state.Stack;
        var height = stack.Length;
        var scopes = state.Scopes;
        var stored = state.Stored;
        Cell Top(int below) => stack[height - 1 - below];
        Cell Made(JsWordType type) => new(boxed.Contains(at) ? JsWordType.Value : type, [at]);
        var results = new Cell[pushes];

        switch (Kind(at, opcode, stack))
        {
            case Shape.Shuffle:
                results = opcode switch
                {
                    JsOpcode.Duplicate => [Top(0)],
                    JsOpcode.DuplicateTwo => [Top(1), Top(0)],
                    JsOpcode.Swap => [Top(0), Top(1)],
                    JsOpcode.Pick => [Top((int)operand)],
                    _ => [],
                };

                // A pick is of any depth the operand states, and one byte is all the common row has for it.
                if (opcode == JsOpcode.Pick && operand > byte.MaxValue)
                {
                    return Answer.Unsuitable;
                }

                break;

            case Shape.Number:
                results = [Made(JsWordType.Number)];
                break;

            case Shape.Truth:
                results = [Made(JsWordType.Truth)];
                break;

            case Shape.NumberFromValues:
                if (DemandWindow(at, stack))
                {
                    return Answer.Again;
                }

                results = [Made(JsWordType.Number)];
                break;

            case Shape.IndexNumber:
                {
                    // The object, and the value of a store, are values; the key between them stays a word.
                    var again = Demand(Top(pops - 1));

                    if (opcode == JsOpcode.SetIndex)
                    {
                        again |= Demand(Top(0));
                    }

                    if (again)
                    {
                        return Answer.Again;
                    }

                    results = [new Cell(JsWordType.Value, [at])];
                    break;
                }

            case Shape.Scoped:
                if (!TryVariable(at, scopes, out var variable))
                {
                    if (opcode != JsOpcode.LoadScoped && Demand(Top(0)))
                    {
                        return Answer.Again;
                    }

                    if (opcode == JsOpcode.LoadScoped)
                    {
                        results = [new Cell(JsWordType.Value, [at])];
                    }

                    break;
                }

                if (opcode == JsOpcode.LoadScoped)
                {
                    var type = variables.GetValueOrDefault(variable, JsWordType.Value);

                    if (!stored.Contains(variable) && Raise(variable, JsWordType.Value))
                    {
                        return Answer.Again;
                    }

                    results = [Made(type == JsWordType.None ? JsWordType.Value : type)];
                    break;
                }

                // A store that may meet an unstored binding has to be able to see that it is one.
                if ((opcode == JsOpcode.StoreScoped && !stored.Contains(variable) && Raise(variable, JsWordType.Value)) ||
                    Raise(variable, Top(0).Type == JsWordType.Number ? JsWordType.Number : JsWordType.Value) ||
                    (variables[variable] == JsWordType.Value && Demand(Top(0))))
                {
                    return Answer.Again;
                }

                stored = [.. stored, variable];
                break;

            case Shape.PushScope:
                if (scopes.Contains(at))
                {
                    return Answer.Unsuitable;
                }

                scopes = [.. scopes, at];
                stored = [.. stored.Where(held => held.Scope != at)];
                break;

            case Shape.PopScope:
                if (scopes.Length == 1)
                {
                    return Answer.Unsuitable;
                }

                scopes = scopes[..^1];
                break;

            case Shape.Words:
            case Shape.Nothing:
                break;

            default:
                if (DemandWindow(at, stack))
                {
                    return Answer.Again;
                }

                for (var result = 0; result < results.Length; result++)
                {
                    results[result] = new Cell(JsWordType.Value, [at]);
                }

                break;
        }

        var kept = height - (opcode is JsOpcode.Swap ? 2 : pops);
        var after = new State([.. stack[..kept], .. results], scopes, stored);

        if (JsOpcodes.HasCodeTarget(opcode))
        {
            next.Add(((int)operand, new State(stack[..(height - pops)], scopes, stored)));
        }

        if (!JsOpcodes.IsTerminal(opcode))
        {
            next.Add((at + JsOpcodes.InstructionWidth(opcode), after));
        }

        return Answer.Same;
    }

    /// <summary>Has every slot the instruction pops or reads in place be a value, and answers whether one was not.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=74C5DF
    // Broiler-Falsified-If: a slot the instruction's arm reads is left a word
    // Broiler-Human:        PENDING
    private bool DemandWindow(int at, Cell[] stack)
    {
        var again = false;

        for (var below = 0; below < JsValueWindows.ReadDepth(code, at) && below < stack.Length; below++)
        {
            again |= Demand(stack[stack.Length - 1 - below]);
        }

        return again;
    }

    /// <summary>How an instruction is written, given the types on its stack.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=934020
    // Broiler-Human:        PENDING
    private enum Shape : byte
    {
        /// <summary>The engine's own instruction, over values.</summary>
        Engine,

        /// <summary>A stack shuffle or a discard, of whatever stands there.</summary>
        Shuffle,

        /// <summary>A Number out of words, or out of nothing.</summary>
        Number,

        /// <summary>A truth value out of words, or out of nothing.</summary>
        Truth,

        /// <summary>The engine's instruction over values, whose result can only be a Number.</summary>
        NumberFromValues,

        /// <summary>An element access whose key is a word.</summary>
        IndexNumber,

        /// <summary>A binding.</summary>
        Scoped,

        PushScope,
        PopScope,

        /// <summary>A jump on a word, or a return of one.</summary>
        Words,

        /// <summary>An instruction that does nothing in a typed body.</summary>
        Nothing,
    }

    /// <summary>Decides an instruction's shape from its opcode and the types before it, the same way each time it is asked.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=A69EB5
    // Broiler-Falsified-If: two passes over one state are answered differently
    // Broiler-Human:        PENDING
    private Shape Kind(int at, JsOpcode opcode, Cell[] stack)
    {
        bool Number(int below) => stack[stack.Length - 1 - below].Type == JsWordType.Number;

        switch (opcode)
        {
            case JsOpcode.Pop or JsOpcode.Duplicate or JsOpcode.DuplicateTwo or JsOpcode.Swap or JsOpcode.Pick:
                return Shape.Shuffle;

            case JsOpcode.Nop or JsOpcode.CopyScope:
                return Shape.Nothing;

            case JsOpcode.PushScope: return Shape.PushScope;
            case JsOpcode.PopScope: return Shape.PopScope;
            case JsOpcode.LoadScoped or JsOpcode.StoreScoped or JsOpcode.InitialiseScoped: return Shape.Scoped;
            case JsOpcode.LoadTrue or JsOpcode.LoadFalse: return Shape.Truth;

            case JsOpcode.LoadConstant:
                return constants[(int)Operand(at)][0] == (byte)JsFormat.ConstantTag.Number ? Shape.Number : Shape.Engine;

            case JsOpcode.Add:
                return Number(0) && Number(1) ? Shape.Number : Shape.Engine;

            // One Number operand leaves two outcomes: a Number, or the TypeError a BigInt beside it is.
            case JsOpcode.Subtract or JsOpcode.Multiply or JsOpcode.Divide or JsOpcode.Remainder or JsOpcode.Exponent or JsOpcode.BitwiseOr or
                JsOpcode.BitwiseAnd or JsOpcode.BitwiseXor or JsOpcode.ShiftLeft or JsOpcode.ShiftRight or JsOpcode.ShiftRightUnsigned:
                return Number(0) && Number(1) ? Shape.Number : Number(0) || Number(1) ? Shape.NumberFromValues : Shape.Engine;

            case JsOpcode.Increment or JsOpcode.Decrement or JsOpcode.ToNumeric or JsOpcode.Negate:
                return Number(0) ? Shape.Number : Shape.Engine;

            case JsOpcode.ToNumber:
                return Number(0) ? Shape.Number : Shape.NumberFromValues;

            case JsOpcode.LessThan or JsOpcode.LessThanOrEqual or JsOpcode.GreaterThan or JsOpcode.GreaterThanOrEqual or
                JsOpcode.StrictEquals or JsOpcode.StrictNotEquals or JsOpcode.LooseEquals or JsOpcode.LooseNotEquals:
                return Number(0) && Number(1) ? Shape.Truth : Shape.Engine;

            case JsOpcode.Not:
                return stack[^1].Type == JsWordType.Truth ? Shape.Truth : Shape.Engine;

            case JsOpcode.JumpIfFalse or JsOpcode.JumpIfTrue:
                return stack[^1].Type == JsWordType.Truth ? Shape.Words : Shape.Engine;

            case JsOpcode.Return:
                return Number(0) ? Shape.Words : Shape.Engine;

            case JsOpcode.GetIndex:
                return Number(0) ? Shape.IndexNumber : Shape.Engine;

            case JsOpcode.SetIndex:
                return Number(1) ? Shape.IndexNumber : Shape.Engine;

            case JsOpcode.Jump:
                return Shape.Words;

            default:
                return Shape.Engine;
        }
    }

    /// <summary>Whether some instruction computes with the parameter as a word.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=FC3AC0
    // Broiler-Human:        PENDING
    private bool Computes(int parameter)
    {
        var variable = new Variable(-1, parameter);

        foreach (var (at, state) in states)
        {
            if ((JsOpcode)code[at] == JsOpcode.LoadScoped && TryVariable(at, state.Scopes, out var loaded) && loaded == variable && !boxed.Contains(at))
            {
                return true;
            }
        }

        return false;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=7CE620
    // Broiler-Human:        PENDING
    private bool Worthwhile() => states.Any(entry =>
        Kind(entry.Key, (JsOpcode)code[entry.Key], entry.Value.Stack) is Shape.Number or Shape.Truth && (JsOpcode)code[entry.Key] is not
            (JsOpcode.LoadConstant or JsOpcode.LoadTrue or JsOpcode.LoadFalse) && !boxed.Contains(entry.Key));

    // ---- writing -------------------------------------------------------------------------------------

    /// <summary>The body's locals: one per binding it uses, words and values each under their own type.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=887C28
    // Broiler-Human:        PENDING
    internal UbcLocalRun[] Locals() =>
        [.. Order().Select(variable => new UbcLocalRun(1, variables[variable] == JsWordType.Number ? UbcSlotType.F64 : UbcSlotType.V))];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=385672
    // Broiler-Human:        PENDING
    private IEnumerable<Variable> Order() => variables.Keys.OrderBy(static variable => variable.Scope).ThenBy(static variable => variable.Slot);

    /// <summary>
    /// Writes the body at the end of <paramref name="target"/>: the parameters into their locals, then every
    /// instruction. <paramref name="sources"/> receives the JavaScript offset each instruction is of.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=323B49
    // Broiler-Falsified-If: an instruction is written for other types than the fixed point holds before it
    // Broiler-Human:        PENDING
    internal int Write(List<byte> target, List<int> sources)
    {
        var locals = new Dictionary<Variable, int>();

        foreach (var variable in Order())
        {
            locals[variable] = locals.Count;
        }

        var written = 0;
        var offsets = new Dictionary<int, int>();
        var fixes = new List<(int At, int Target)>();

        void Begin(int source)
        {
            while (sources.Count < target.Count)
            {
                sources.Add(-1);
            }

            sources.Add(source);
            written++;
        }

        void Common(int source, UbcOpcode opcode, ulong operand = 0)
        {
            Begin(source);
            target.Add((byte)opcode);

            for (var index = 0; index < UbcOperandShapes.Width(UbcOpcodes.Row(opcode).Shape); index++)
            {
                target.Add((byte)(operand >> (8 * index)));
            }
        }

        void Family(int source, byte opcode, int width = 0, ulong operand = 0)
        {
            Begin(source);
            target.Add(UbcFormat.FamilyPrefixBase + JsUniversal.Slot);
            target.Add(opcode);

            for (var index = 0; index < width; index++)
            {
                target.Add((byte)(operand >> (8 * index)));
            }
        }

        // A parameter is copied out of the record the call made, once.
        for (var parameter = 0; parameter < (int)row.ParameterCount; parameter++)
        {
            var variable = new Variable(-1, parameter);
            Family(start, variables[variable] == JsWordType.Number ? NumberParameter : Parameter, 2, (ulong)parameter);
            Common(start, UbcOpcode.LocalSet, (ulong)locals[variable]);
        }

        foreach (var (at, state) in states)
        {
            offsets[at] = target.Count;
            var opcode = (JsOpcode)code[at];
            var operand = Operand(at);
            var stack = state.Stack;
            var made = JsWordType.Value;
            var shape = Kind(at, opcode, stack);

            switch (shape)
            {
                case Shape.Nothing:
                case Shape.PopScope:
                    // An offset something jumps to has to have an instruction.
                    Common(at, UbcOpcode.Nop);
                    break;

                case Shape.PushScope:
                    {
                        Common(at, UbcOpcode.Nop);

                        // A block entered again starts with its bindings unstored. A Number's local needs no
                        // clearing: it is certainly stored before it is read.
                        foreach (var (variable, local) in locals)
                        {
                            if (variable.Scope == at && variables[variable] == JsWordType.Value)
                            {
                                Family(at, LoadEmpty);
                                Common(at, UbcOpcode.LocalSet, (ulong)local);
                            }
                        }

                        break;
                    }

                case Shape.Shuffle:
                    Common(at, opcode switch
                    {
                        JsOpcode.Pop => UbcOpcode.Drop,
                        JsOpcode.Duplicate => UbcOpcode.Dup,
                        JsOpcode.DuplicateTwo => UbcOpcode.Dup2,
                        JsOpcode.Swap => UbcOpcode.Swap,
                        _ => UbcOpcode.Pick,
                    }, operand);
                    break;

                case Shape.Truth when opcode is JsOpcode.LoadTrue or JsOpcode.LoadFalse:
                    Common(at, UbcOpcode.ConstI32, opcode == JsOpcode.LoadTrue ? 1UL : 0UL);
                    made = JsWordType.Truth;
                    break;

                case Shape.Truth:
                    Family(at, opcode switch
                    {
                        JsOpcode.LessThan => F64Lt,
                        JsOpcode.LessThanOrEqual => F64Le,
                        JsOpcode.GreaterThan => F64Gt,
                        JsOpcode.GreaterThanOrEqual => F64Ge,
                        JsOpcode.StrictEquals or JsOpcode.LooseEquals => F64Eq,
                        JsOpcode.StrictNotEquals or JsOpcode.LooseNotEquals => F64Ne,
                        _ => I32Eqz,
                    });
                    made = JsWordType.Truth;
                    break;

                case Shape.Number:
                    Numeric(at, opcode, operand);
                    made = JsWordType.Number;
                    break;

                case Shape.NumberFromValues:
                    Family(at, (byte)opcode);

                    if (!boxed.Contains(at))
                    {
                        Family(at, UnboxNumber);
                    }

                    break;

                case Shape.IndexNumber:
                    Family(at, opcode == JsOpcode.GetIndex ? GetIndexNumber : SetIndexNumber);
                    break;

                case Shape.Scoped:
                    made = Binding(at, opcode, state);
                    break;

                case Shape.Words when opcode == JsOpcode.Return:
                    Family(at, ReturnNumber);
                    break;

                case Shape.Words:
                    Common(at, opcode switch
                    {
                        JsOpcode.Jump => UbcOpcode.Jump,
                        JsOpcode.JumpIfFalse => UbcOpcode.JumpIfZero,
                        _ => UbcOpcode.JumpIfNonZero,
                    });
                    fixes.Add((target.Count - 4, (int)operand));
                    break;

                default:
                    {
                        var width = JsOpcodes.InstructionWidth(opcode) - 1;
                        var raw = 0UL;

                        for (var index = 0; index < width; index++)
                        {
                            raw |= (ulong)code[at + 1 + index] << (8 * index);
                        }

                        Family(at, (byte)opcode, width, raw);

                        if (JsOpcodes.HasCodeTarget(opcode))
                        {
                            fixes.Add((target.Count - 4, (int)operand));
                        }

                        break;
                    }
            }

            if (made != JsWordType.Value && boxed.Contains(at))
            {
                Family(at, made == JsWordType.Number ? BoxNumber : BoxTruth);
            }
        }

        foreach (var (at, jump) in fixes)
        {
            System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(
                System.Runtime.InteropServices.CollectionsMarshal.AsSpan(target)[at..], (uint)offsets[jump]);
        }

        while (sources.Count < target.Count)
        {
            sources.Add(-1);
        }

        return written;

        void Numeric(int at, JsOpcode opcode, uint operand)
        {
            switch (opcode)
            {
                case JsOpcode.LoadConstant:
                    Common(at, UbcOpcode.ConstF64, System.Buffers.Binary.BinaryPrimitives.ReadUInt64LittleEndian(constants[(int)operand].AsSpan(1)));
                    return;

                case JsOpcode.ToNumber or JsOpcode.ToNumeric: Common(at, UbcOpcode.Nop); return;
                case JsOpcode.Add: Family(at, F64Add); return;
                case JsOpcode.Subtract: Family(at, F64Sub); return;
                case JsOpcode.Multiply: Family(at, F64Mul); return;
                case JsOpcode.Divide: Family(at, F64Div); return;
                case JsOpcode.Negate: Family(at, F64Neg); return;

                case JsOpcode.Increment or JsOpcode.Decrement:
                    Common(at, UbcOpcode.ConstF64, BitConverter.DoubleToUInt64Bits(1));
                    Family(at, opcode == JsOpcode.Increment ? F64Add : F64Sub);
                    return;

                default:
                    Family(at, (byte)(ComputedFirst + Array.IndexOf(Computed, opcode)));
                    return;
            }
        }

        JsWordType Binding(int at, JsOpcode opcode, State state)
        {
            if (!TryVariable(at, state.Scopes, out var variable))
            {
                // The records of the function's own blocks are never made, so the walk outward is shorter by them.
                var depth = (Operand(at) >> 16) - (uint)(state.Scopes.Length - 1);
                Family(
                    at, opcode switch { JsOpcode.LoadScoped => LoadOuter, JsOpcode.StoreScoped => StoreOuter, _ => InitialiseOuter },
                    3, depth | ((ulong)(Operand(at) & 0xFFFF) << 8));
                return JsWordType.Value;
            }

            var local = (ulong)locals[variable];
            var certain = state.Stored.Contains(variable);

            if (opcode == JsOpcode.LoadScoped)
            {
                Common(at, UbcOpcode.LocalGet, local);

                if (!certain)
                {
                    Family(at, RequireInitialised);
                }

                return variables[variable];
            }

            if (opcode == JsOpcode.StoreScoped && !certain)
            {
                Common(at, UbcOpcode.LocalGet, local);
                Family(at, RequireInitialised);
                Common(at, UbcOpcode.Drop);
            }

            Common(at, UbcOpcode.LocalSet, local);
            return JsWordType.Value;
        }
    }
}
