// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   105
// Annotated:        105/105
// Exempt:           193
// Human-reviewed:   0/105
// IP risk:          Low
// Security risk:    High
// Criteria:         37/37
// Resource impact:  3/10 max
// Unverified:       105
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Broiler.VM.Profile.JavaScript.Format;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>The routines cell code calls, by the number a step names one by.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=1E8BE4
// Broiler-Human:        PENDING
internal enum JsCellRoutine
{
    Settle = 0,
    Load,
    LoadScoped,
    LoadGlobal,
    Unbound,
    StoreScoped,
    InitialiseScoped,
    StoreGlobal,
    PushScope,
    PopScope,
    CopyScope,
    LoadArgument,
    NewObject,
    TypeOf,
    Truth,
    Increment,
    Decrement,
    ToNumeric,
    ToNumber,
    Negate,
    BitwiseNot,
    Add,
    Subtract,
    Multiply,
    Divide,
    Remainder,
    Exponent,
    BitwiseOr,
    BitwiseAnd,
    BitwiseXor,
    ShiftLeft,
    ShiftRight,
    ShiftRightUnsigned,
    LessThan,
    LessThanOrEqual,
    GreaterThan,
    GreaterThanOrEqual,
    StrictEquals,
    StrictNotEquals,
    LooseEquals,
    LooseNotEquals,
    InstanceOf,
    In,
    GetProperty,
    SetProperty,
    GetIndex,
    SetIndex,
    Call,
    Construct,
    Throw,
    NewArguments,
    LoadNewTarget,
    RestArguments,
    DeclareGlobal,
    DeclareLexical,
    InitialiseLexical,
    DeleteGlobal,
    PushObjectScope,
    ResolveName,
    LoadEvalName,
    StoreEvalName,
    LoadEvalNameWithBase,
    DeleteEvalName,
    WithBaseObject,
    StoreEvalVariable,
    SetEvalVariable,
    NewArray,
    GetObjectBinding,
    SetObjectBinding,
    DefineField,
    DefineIndexed,
    SetPrototypeLiteral,
    DefineAccessor,
    ArrayAppend,
    ArrayHoles,
    SpreadArray,
    SpreadObject,
    DeleteProperty,
    DeleteIndex,
    Closure,
    DefineMethod,
    LoadSuperProperty,
    LoadSuperPropertyKeepKey,
    StoreSuperProperty,
    NewClass,
    DefineClassElement,
    RunStaticElements,
    NewPrivateName,
    LoadPrivate,
    StorePrivate,
    HasPrivate,
    SuperCall,
    SuperCallSpread,
    SuperCallForwarded,
    RequireCoercible,
    ToPropertyKey,
    GetTemplateObject,
    GetTemplateObjectWide,
    ForInStart,
    ForInNext,
    IterateStart,
    IterateNext,
    IterateRest,
    IterateClose,
    IterateStartAsync,
    IterateNextAsync,
    IterateAwaitStep,
    IterateCloseAsync,
    IterateCloseCheck,
    LoadImport,
    ThrowImmutable,
    ThrowReferenceError,
    ImportCall,
    ImportMeta,
    DisposeScope,
    DisposeAdd,
    DisposeFold,
    DisposeStep,
    DisposeEnd,
    CallEval,
    CallEvalSpread,
    CallSpread,
    ConstructSpread,
    EnterBody,
    YieldDelegate,
    Yield,
    Await,

    /// <summary>A record a unit begins with, where emitted code had no block for it.</summary>
    Record,

    /// <summary>A primitive receiver of a sloppy function.</summary>
    Receiver,

    /// <summary>More arguments than a function names, which its legacy <c>arguments</c> still answers.</summary>
    Excess,

    /// <summary>A frame that something is kept beside was left.</summary>
    Beside,

    /// <summary>The frame nobody entered was left.</summary>
    Exit,
    Count,
}

/// <summary>Where an operand stands: a cell, or something a routine reads for itself.</summary>
/// <remarks>
/// A cell is its own number. Everything else is below zero: a kind chosen when the code was written, and what that kind needs
/// to know. A binding or a global stands for the load that names it, which its routine makes in the operand's turn.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E9B50A
// Broiler-Human:        PENDING
internal static class JsPlace
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=65563F
    // Broiler-Human:        PENDING
    internal const int Undefined = 0, Null = 1, True = 2, False = 3, This = 4, Constant = 5, Site = 6;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=ED801E
    // Broiler-Human:        PENDING
    private const int Shift = 26;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=8EE538
    // Broiler-Human:        PENDING
    internal const int Most = (1 << Shift) - 1;

    /// <summary>No operand, and as a destination no cell.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0B05E1
    // Broiler-Human:        PENDING
    internal const int None = int.MinValue;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=DE67A4
    // Broiler-Human:        PENDING
    internal static int Of(int kind, int payload = 0) => ~((kind << Shift) | payload);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B1BE9C
    // Broiler-Human:        PENDING
    internal static int KindOf(int place) => ~place >> Shift;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6E4D29
    // Broiler-Human:        PENDING
    internal static int PayloadOf(int place) => ~place & Most;

    /// <summary>Whether reading the operand can be seen: a binding in its dead zone, or a global that is a getter.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E72281
    // Broiler-Human:        PENDING
    internal static bool IsLate(int place) => place < 0 && place != None && KindOf(place) == Site;
}

/// <summary>A load an operand stands for: a binding so many records out, a global, or a `this` that may have no value yet.</summary>
/// <remarks><c>Ahead</c> is how much fuel its step counts for what comes after the load, which a load that throws takes back.</remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=EE4568
// Broiler-Human:        PENDING
internal readonly record struct JsCellLoad(JsCellLoadKind Kind, int Pc, int Outward, int Slot, int Ahead = 0);

/// <summary>What an operand that stands for a load loads.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=400E3D
// Broiler-Human:        PENDING
internal enum JsCellLoadKind : byte
{
    Scoped,
    Global,
    GlobalOrUndefined,
    This,
}

/// <summary>One unit over cells, and what its routines read beside the steps.</summary>
/// <remarks>
/// The first cells are the operand stack as every other form has it, then one that is scratch, then the bindings no closure
/// reaches. A step that leaves for the dispatch body, a handler or another activation finds its operands in the first.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=64930F
// Broiler-Falsified-If: a step names a cell past Cells, or a binding something outside the activation reaches is one of them
// Broiler-Human:        PENDING
internal sealed class JsCellUnit(
    UbcCellUnit written, JsCellLoad[] loads, int[][] operands, int[] sites, Dictionary<int, int> callSites, int unmade, int[] stepOf, int first, int bindings, int kept, bool flat)
{
    /// <summary>Per site of the unit's: the index of the name its instruction has, or minus one for an element's.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=32B5F4
    // Broiler-Human:        PENDING
    internal int[] Sites { get; } = sites;

    /// <summary>The site of a call that has one, by the number of its operands.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B6CFAE
    // Broiler-Human:        PENDING
    internal Dictionary<int, int> CallSites { get; } = callSites;

    /// <summary>
    /// The cell in which a unit that does nothing with its `arguments` but read and pass it has none until somebody needs the object, or <see cref="JsPlace.None"/> for any other unit. What stands
    /// for it in an operand is a cell that is empty, as no operand is otherwise.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3E9D54
    // Broiler-Human:        PENDING
    internal int Unmade { get; } = unmade;

    private UbcCellUnit? unit = written;

    /// <summary>The steps, until the code is written from them.</summary>
    internal UbcCellUnit? Unit => unit;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1555B9
    // Broiler-Human:        PENDING
    internal void Drop() => unit = null;

    /// <summary>Whether the unit has a typed body too, which it begins in.</summary>
    internal bool Beside { get; } = written.Beside;

    /// <summary>The loads operands stand for.</summary>
    internal JsCellLoad[] Loads { get; } = loads;

    /// <summary>The operands of the steps that have more than two.</summary>
    internal int[][] Operands { get; } = operands;

    /// <summary>The cell of the unit's first own binding.</summary>
    internal int Bindings { get; } = bindings;

    /// <summary>How many arguments the unit keeps as they were passed, in its last cells, or zero for one that has them only in its variables.</summary>
    internal int Kept { get; } = kept;

    /// <summary>The first of those cells.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D35DB3
    // Broiler-Human:        PENDING
    internal int KeptAt => Cells - Kept;

    /// <summary>Whether the unit has no scope record of its own: every binding is a cell, and nothing in it makes a closure.</summary>
    internal bool Flat { get; } = flat;

    internal int Cells { get; } = written.Cells;

    /// <summary>The step an instruction begins at, or minus one where nothing may arrive.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DE52A7
    // Broiler-Falsified-If: it answers a step written for another instruction
    // Broiler-Human:        PENDING
    internal int StepOf(int pc) => (uint)(pc - first) < (uint)stepOf.Length ? stepOf[pc - first] : -1;
}

/// <summary>What each instruction of a unit costs in its typed body, which spends other instructions on it than the unit has.</summary>
/// <remarks>
/// The bytecode form runs that body, so a native form that runs the unit over cells has to count as it does: the tests of the
/// parameters it assumes are Numbers, the copying of the parameters, and for each instruction the ones it became, up to
/// the last that can throw and after it.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=68FD41
// Broiler-Falsified-If: an amount differs from what the typed body spends on the same path
// Broiler-Human:        PENDING
internal sealed class JsTypedCosts
{
    private readonly int first;
    private readonly int[] upTo;
    private readonly int[] behind;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=805EE2
    // Broiler-Human:        PENDING
    private JsTypedCosts(int first, int length)
    {
        this.first = first;
        upTo = new int[length];
        behind = new int[length];
    }

    /// <summary>The parameters assumed, in the order they are tested.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4696A6
    // Broiler-Human:        PENDING
    internal List<int> Assumed { get; } = [];

    /// <summary>What copying the parameters costs.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9EA07C
    // Broiler-Human:        PENDING
    internal int Copying { get; private set; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=71EF1E
    // Broiler-Human:        PENDING
    internal int UpTo(int pc) => upTo[pc - first];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3BCB90
    // Broiler-Human:        PENDING
    internal int Behind(int pc) => behind[pc - first];

    /// <summary>Reads the costs out of the typed body, which lies from <paramref name="from"/> to <paramref name="to"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=2BEEEF
    // Broiler-Falsified-If: a cost is another instruction's, or splits an instruction anywhere but after the last of it that can throw
    // Broiler-Human:        PENDING
    internal static JsTypedCosts Read(JsUniversalCode code, int from, int to, int first, int length)
    {
        var costs = new JsTypedCosts(first, length);
        var bytes = code.Code;

        for (var at = from; at < to;)
        {
            var own = bytes[at] >= UbcFormat.FamilyPrefixBase;
            var row = own ? bytes[at + 1] : bytes[at];
            UbcInstructionRow? described = null;

            if (own && !JsUniversal.Table.TryGetRow(row, out described))
            {
                throw new InvalidOperationException("a typed body holds a row its table does not have");
            }

            var shape = described?.Shape ?? UbcOpcodes.Row((UbcOpcode)row).Shape;
            var source = code.SourceOf[at];

            if (own && row == JsUniversalTyping.IsNumberParameter)
            {
                costs.Assumed.Add(bytes[at + 2] | (bytes[at + 3] << 8));
            }
            else if (own && row is JsUniversalTyping.NumberParameter or JsUniversalTyping.Parameter)
            {
                costs.Copying += 2;
                at += 2 + UbcOperandShapes.Width(shape);
                shape = UbcOpcodes.Row((UbcOpcode)bytes[at]).Shape;
                own = false;
            }
            else if (source >= 0)
            {
                costs.behind[source - first]++;

                // What can throw is this family's own and moves a value; a word's operation, a box and a constant cannot.
                if (own && row is not (JsUniversalTyping.BoxNumber or JsUniversalTyping.BoxTruth or JsUniversalTyping.LoadEmpty or JsUniversalTyping.UnboxNumber) &&
                    described!.Kind != UbcInstructionKind.Primitive)
                {
                    costs.upTo[source - first] += costs.behind[source - first];
                    costs.behind[source - first] = 0;
                }
            }

            at += (own ? 2 : 1) + UbcOperandShapes.Width(shape);
        }

        for (var at = 0; at < length; at++)
        {
            // An instruction nothing in which throws is counted whole when it is gone through.
            if (costs.upTo[at] == 0)
            {
                (costs.upTo[at], costs.behind[at]) = (costs.behind[at], 0);
            }
        }

        return costs;
    }
}

/// <summary>Writes one unit's reachable instructions as steps over cells.</summary>
/// <remarks>
/// <para>
/// <b>An operand is where it was made until something needs it elsewhere.</b> The operand stack is walked as a list of places,
/// so a constant, a variable or a copy costs nothing until it is used, and `a.b` is one call. Where two paths meet, where a
/// handler begins and before a step of the dispatch body, every operand is in its own cell of the stack.
/// </para>
/// <para>
/// <b>What can be seen keeps its order.</b> An operand that stands for a load is made by the step that uses it, and by
/// nothing if anything that can be seen would come before it: then it is loaded first.
/// </para>
/// <para>
/// <b>Fuel is counted instruction by instruction.</b> An instruction written together with the one before it is counted
/// after that one has gone on, so what a throw has cost is what it costs in every other form.
/// </para>
/// <para>
/// <b>It is a function of the program alone</b>, because the machine code is written from it and has to be the same twice.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=E675CB
// Broiler-Falsified-If: a step reads an operand after something wrote over it, a load happens in another order than the instructions say, or an instruction's fuel is counted twice or never
// Broiler-Human:        PENDING
internal sealed class JsCellLowering
{
    private readonly JsNativeProgramImage image;
    private readonly JsUnitLayout plan;
    private readonly byte[] code;
    private readonly int first;
    private readonly int end;

    // The steps, in a list the units of a program take turns with: a step is large, and a list grown for each unit cost several times what is kept.
    private readonly List<UbcCellStep> steps;
    private readonly List<JsCellLoad> loads = [];
    private readonly List<int[]> operands = [];
    private readonly List<int> sites = [];
    private int[] stepOf;
    private readonly bool[] leads;
    private readonly List<int> places = [];
    private readonly HashSet<int> moving = [];

    // How many of the lowest operands are known to be in their own cells.
    private int homed;

    // The cells: the operand stack and one the engine keeps above it, the scratch one, the bindings.
    private readonly int scratch;
    private readonly int bindings;
    private readonly int cells;

    // How many arguments the unit keeps as they were passed, behind all of these and the one `arguments` is in once it has been needed.
    private int kept;

    // The lowest scope depth that is cells and nothing else, and every one above it with it.
    private readonly int cellsFrom;

    // Which bindings are known to have a value, where the walk stands and where each leader begins.
    private readonly Dictionary<int, ulong[]> known = [];
    private ulong[] bound = [];

    // Fuel of instructions already gone through that no step has yet, and of the one being written.
    private int fuel;

    private int own;

    // What the instruction being written still costs once it has gone on.
    private int behind;

    // What instructions cost in the body being written, or null where each costs one.
    private JsTypedCosts? costs;

    // The loads the step being written makes for its operands.
    private readonly List<int> taking = [];

    // How many instructions have been gone through, and how many had been at each load.
    private long passed;

    private readonly List<long> stamps = [];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3E8A76
    // Broiler-Human:        PENDING
    private JsCellLowering(JsNativeProgramImage image, string[] names, JsUnitLayout plan, int cellsFrom, List<UbcCellStep> room)
    {
        room.Clear();
        steps = room;
        this.names = names;
        this.image = image;
        this.plan = plan;
        this.cellsFrom = cellsFrom;
        code = image.Code;
        first = plan.First;
        end = plan.End;
        var height = (int)image.Functions[plan.UnitIndex].MaxOperandStack;
        scratch = height + 1;
        bindings = height + 2;
        cells = bindings + plan.ResidentWords;
        stepOf = new int[end - first];
        leads = new bool[end - first];
        Array.Fill(stepOf, -1);
    }

    /// <summary>The unit over cells, or null for one whose layout has no plan.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=7FAD1D
    // Broiler-Falsified-If: it depends on anything but the program
    // Broiler-Human:        PENDING
    internal static JsCellUnit? Lower(JsNativeProgramImage image, string[] names, int unit, int handsOver, JsTypedCosts? typed, List<UbcCellStep> room)
    {
        var row = image.Functions[unit];

        // A FRAME THAT SUSPENDS KEEPS ITS BINDINGS IN ITS RECORDS, where they are when it comes back.
        var suspends = ((JsFormat.FunctionFlags)row.Flags & (JsFormat.FunctionFlags.Generator | JsFormat.FunctionFlags.Async)) != 0;

        if (row.CodeLength > MostCode || !JsUnitLayout.TryRead(image, unit, !suspends, out var plan, out _))
        {
            return null;
        }

        // Every activation is as large as its unit's cells, so a unit with very many bindings keeps them in records.
        if (typed is null && plan.ResidentWords > MostBindings && !JsUnitLayout.TryRead(image, unit, false, out plan, out _))
        {
            return null;
        }

        var from = plan.Unreached;

        // Every depth from the one on has to be cells: a record with a slot that is none stays a record.
        for (var depth = plan.Depths - 1; depth >= 0 && depth >= from; depth--)
        {
            if (plan.ResidentBaseOf(depth) < 0 && plan.DeclaredSlotsOf(depth) != 0)
            {
                from = int.MaxValue;
            }
        }

        var lowering = new JsCellLowering(image, names, plan, from, room);
        lowering.Leaders();

        if (!suspends && typed is null)
        {
            lowering.Keeps((int)row.ParameterCount);
        }

        lowering.HandsOn((JsFormat.FunctionFlags)row.Flags, (int)row.ParameterCount);
        lowering.Bound((int)row.ParameterCount, ((JsFormat.FunctionFlags)row.Flags & JsFormat.FunctionFlags.BindsParameters) != 0);

        if (typed is not null)
        {
            // Its parameters are cells, or nothing here could test them where the typed body does.
            if (from != 0 || typed.Assumed.Exists(parameter => parameter >= plan.ResidentSlotsOf(0)))
            {
                return null;
            }

            lowering.Typed(typed);
        }

        lowering.Write();

        if (typed is not null)
        {
            lowering.Begins();
        }

        // A frame's arguments are in its variables, or in its first cells if a record is made of them, or in its last where it keeps them.
        var flat = from == 0;
        var parameters = ((JsFormat.FunctionFlags)row.Flags & JsFormat.FunctionFlags.BindsParameters) != 0 ? 0 : (int)row.ParameterCount;
        var kept = lowering.kept;
        var cells = kept != 0 ? lowering.KeptAt + kept : Math.Max(lowering.cells, parameters);
        var strict = ((JsFormat.FunctionFlags)row.Flags & JsFormat.FunctionFlags.Strict) != 0;
        var arrow = ((JsFormat.FunctionFlags)row.Flags & JsFormat.FunctionFlags.Arrow) != 0;
        var reflective = !strict && ((JsFormat.FunctionFlags)row.Flags & (JsFormat.FunctionFlags.Constructible | JsFormat.FunctionFlags.ClassConstructor)) == JsFormat.FunctionFlags.Constructible;
        var front = suspends ? null : new UbcCellFront
        {
            Step = lowering.stepOf[0], First = kept != 0 ? lowering.KeptAt : flat ? lowering.bindings : 0, Kept = kept, Into = lowering.bindings, Parameters = parameters,
            Record = flat ? -1 : (int)row.ScopeSlots,
            RecordRoutine = (int)JsCellRoutine.Record, OwnReceiver = arrow, ReceiverRoutine = strict || arrow ? -1 : (int)JsCellRoutine.Receiver,
            ExcessRoutine = reflective || kept != 0 ? (int)JsCellRoutine.Excess : -1,
        };
        return new JsCellUnit(
            new UbcCellUnit([.. lowering.steps], cells, handsOver, front, lowering.bindings), [.. lowering.loads], [.. lowering.operands], [.. lowering.sites], lowering.callSites, lowering.marks < 0 ? JsPlace.None : lowering.cells, lowering.stepOf, lowering.first,
            lowering.bindings, kept, flat);
    }

    /// <summary>Finds whether the unit asks for what it was passed other than by the names of its parameters, and sets cells aside for that.</summary>
    /// <remarks>
    /// A caller writes what it passes where the unit says. If nothing is written there again it is there for as long as the frame is, nothing has to be kept beside the frame, and emitted code
    /// enters the unit as it does any other.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=27CAE4
    // Broiler-Falsified-If: an instruction loads an argument from a cell past those set aside
    // Broiler-Human:        PENDING
    private void Keeps(int parameters)
    {
        const int Least = 8, Most = 64;
        var most = Math.Max(parameters, Least);
        var asks = false;

        for (var pc = first; pc < end; pc = Next(pc))
        {
            switch (At(pc))
            {
                case JsOpcode.LoadArgument:
                    most = Math.Max(most, Operand(pc) + 1);
                    asks = true;
                    break;

                case JsOpcode.NewArguments or JsOpcode.RestArguments or JsOpcode.CallEval or JsOpcode.CallEvalSpread:
                    asks = true;
                    break;
            }
        }

        kept = asks && most <= Most ? most : 0;
    }

    // The first cell of what is kept.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=70DAF6
    // Broiler-Human:        PENDING
    private int KeptAt => marks < 0 ? cells : cells + 1;

    // The instruction that would have made `arguments`, the variable it would be in, the calls it is an operand of, and the instructions that read of it what was passed.
    private int marks = -1;
    private int marked;

    // A variable that is given `arguments` before anything else can happen and is another name for it from there on, and the instructions that do that, from one up to another; or minus one.
    private int renamed = -1;
    private int renaming = -1;
    private int named = -1;
    private readonly HashSet<int> handing = [];
    private readonly HashSet<int> reading = [];

    /// <summary>
    /// Finds whether the unit does nothing with its `arguments` but ask how many there are, read them by an index, and pass it to calls. The object is not made then before a call needs it, and one of
    /// `Function.prototype.apply` does not: what was passed goes on from frame to frame.
    /// </summary>
    /// <remarks>
    /// Nobody else may reach the variable, so the unit makes no function and runs no text of the program's, whatever scopes it has within it; and what was passed has to be what the object would say, so a unit whose object follows
    /// its parameters writes none of them. What stands for the variable is a cell of its own, empty until a read or a call needs the object after all and has it made. One other variable may be
    /// given it, and is taken for it wherever it is named.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E8AC6D
    // Broiler-Falsified-If: somebody finds the mark where the object should be, or the object made late says otherwise than one made at once
    // Broiler-Human:        PENDING
    private void HandsOn(JsFormat.FunctionFlags flags, int parameters)
    {
        const JsFormat.FunctionFlags Others = JsFormat.FunctionFlags.Arrow | JsFormat.FunctionFlags.Generator | JsFormat.FunctionFlags.Async | JsFormat.FunctionFlags.BindsParameters |
            JsFormat.FunctionFlags.DerivedConstructor | JsFormat.FunctionFlags.EvalCode;
        var made = -1;
        var slot = -1;

        if (kept == 0 || (flags & Others) != 0)
        {
            return;
        }

        for (var pc = first; pc < end; pc = Next(pc))
        {
            if (At(pc) != JsOpcode.NewArguments)
            {
                continue;
            }

            if (made >= 0 || Next(pc) >= end || At(Next(pc)) is not (JsOpcode.StoreScoped or JsOpcode.InitialiseScoped) || leads[Next(pc) - first] || Own(Next(pc)) < 0)
            {
                return;
            }

            made = pc;
            slot = Own(Next(pc));
        }

        if (made < 0)
        {
            return;
        }

        var follows = (flags & JsFormat.FunctionFlags.Strict) == 0;
        Renames(slot, follows ? parameters : 0);

        for (var pc = first; pc < end; pc = pc == renaming ? named : Next(pc))
        {
            if (pc == renaming)
            {
                continue;
            }

            switch (At(pc))
            {
                case JsOpcode.PushObjectScope or JsOpcode.ResolveName or JsOpcode.Closure or JsOpcode.DefineMethod or
                    JsOpcode.DefineGetter or JsOpcode.DefineSetter or JsOpcode.NewClass or JsOpcode.DefineClassElement or JsOpcode.RunStaticElements or JsOpcode.CallEval or
                    JsOpcode.CallEvalSpread or JsOpcode.LoadEvalName or JsOpcode.LoadEvalNameOrUndefined or JsOpcode.StoreEvalName or JsOpcode.LoadEvalNameWithBase or
                    JsOpcode.DeleteEvalName or JsOpcode.WithBaseObject or JsOpcode.StoreEvalVariable or JsOpcode.SetEvalVariable or JsOpcode.EnterBody or JsOpcode.Yield or
                    JsOpcode.YieldDelegate or JsOpcode.Await or JsOpcode.GetObjectBinding or JsOpcode.SetObjectBinding:
                    return;

                case JsOpcode.StoreScoped or JsOpcode.InitialiseScoped when pc != Next(made) && Own(pc) is var own and >= 0 && (own == slot || (follows && own < parameters)):
                case JsOpcode.StoreScoped or JsOpcode.InitialiseScoped when pc > renaming && renamed >= 0 && Own(pc) == renamed:
                case JsOpcode.LoadScoped when pc < renaming && Own(pc) == renamed:
                    return;

                case JsOpcode.LoadScoped when Own(pc) is var own and >= 0 && (own == slot || own == renamed):
                    var under = plan.HeightAt(pc);
                    var taker = Taker(pc, under);

                    switch (taker < 0 ? JsOpcode.Nop : At(taker))
                    {
                        // The callee and the receiver of a call are its two lowest operands.
                        case JsOpcode.Call when plan.HeightAt(taker) - code[taker + 1] <= under:
                            handing.Add(taker);
                            break;

                        case JsOpcode.GetProperty when names[Operand(taker)] == "length":
                        case JsOpcode.GetIndex when plan.HeightAt(taker) == under + 2:
                            reading.Add(taker);
                            break;

                        default:
                            return;
                    }

                    break;
            }
        }

        marks = made;
        marked = slot;
    }

    // Finds the variable that is given what is in `slot` in the straight line the unit begins with, so that everything else that names it comes after. None of the first `joined` is one: the object
    // says of those what they are given.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=7262F3
    // Broiler-Falsified-If: an instruction runs before the ones found that does not stand before them, or those run twice or not at all, or give the object to a parameter it is joined to
    // Broiler-Human:        PENDING
    private void Renames(int slot, int joined)
    {
        for (var pc = first; pc < end && (pc == first || !leads[pc - first]) && !JsOpcodes.HasCodeTarget(At(pc)) && !JsOpcodes.IsTerminal(At(pc)); pc = Next(pc))
        {
            if (At(pc) != JsOpcode.LoadScoped || Own(pc) != slot)
            {
                continue;
            }

            // A declaration leaves its value for nobody, and drops it.
            var copied = Follows(Next(pc), JsOpcode.Duplicate);
            var store = copied ? Next(Next(pc)) : Next(pc);

            if ((Follows(store, JsOpcode.StoreScoped) || Follows(store, JsOpcode.InitialiseScoped)) && Own(store) is var other and >= 0 && other != slot && other >= joined &&
                (!copied || Follows(Next(store), JsOpcode.Pop)))
            {
                renaming = pc;
                renamed = Own(store);
                named = copied ? Next(Next(store)) : Next(store);
            }

            return;
        }
    }

    // The slot a scoped instruction names in the scope the function itself has, or minus one for a variable of a scope within that or around it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=318CCC
    // Broiler-Falsified-If: a slot of another scope is answered as one of the function's own
    // Broiler-Human:        PENDING
    private int Own(int pc) => plan.DepthAt(pc) == Operand(pc) >> 16 ? Operand(pc) & 0xFFFF : -1;

    // The instruction that takes what the one at `pc` leaves on `under` operands, or minus one where another path may lead to one or to another.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=4B9924
    // Broiler-Falsified-If: another instruction reads or copies the operand
    // Broiler-Human:        PENDING
    private int Taker(int pc, int under)
    {
        for (var at = Next(pc); at < end && !leads[at - first] && !JsOpcodes.HasCodeTarget(At(at)) && !JsOpcodes.IsTerminal(At(at)); at = Next(at))
        {
            if (plan.HeightAt(at) - JsOperandReads.Pops(code, at) <= under)
            {
                return at;
            }
        }

        return -1;
    }

    // The tests a unit with a typed body begins with, whose misses go to the body that assumes nothing.
    private readonly List<int> misses = [];

    /// <summary>Writes the tests of the parameters assumed to be Numbers, and the unit as its typed body counts it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=02FC21
    // Broiler-Falsified-If: a parameter that is no Number reaches the body counted as if all were
    // Broiler-Human:        PENDING
    private void Typed(JsTypedCosts typed)
    {
        Emit(new UbcCellStep { Kind = UbcCellKind.None, Enters = true });

        foreach (var parameter in typed.Assumed)
        {
            misses.Add(steps.Count);
            fuel += 2;
            Emit(new UbcCellStep
            {
                Kind = UbcCellKind.TagJump, Left = bindings + plan.ResidentBaseOf(0) - plan.ArgumentWords + parameter, Tag = (byte)JsType.Number, Sense = false,
            });
        }

        // Counted once, whatever jumps back to the first instruction.
        fuel = typed.Copying;
        Emit(new UbcCellStep { Kind = UbcCellKind.None });
        costs = typed;
        Write();
        costs = null;
        fuel = 0;
    }

    /// <summary>Has the unit begin with its tests, and the tests that miss go to the body written last.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=494D10
    // Broiler-Falsified-If: a miss goes anywhere but to the first instruction of the body that assumes nothing
    // Broiler-Human:        PENDING
    private void Begins()
    {
        foreach (var miss in misses)
        {
            steps[miss] = steps[miss] with { Target = stepOf[0] };
        }

        stepOf[0] = 0;
    }

    // The longest unit whose instructions' offsets, sites and cells all fit what a place holds.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=46A0A4
    // Broiler-Human:        PENDING
    private const int MostCode = 1 << 24;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=69FA82
    // Broiler-Human:        PENDING
    private const int MostBindings = 1024;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4BA98C
    // Broiler-Human:        PENDING
    private JsOpcode At(int pc) => (JsOpcode)code[pc];

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=59254C
    // Broiler-Human:        PENDING
    private int Next(int pc) => pc + JsOpcodes.InstructionWidth(At(pc));

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0F800B
    // Broiler-Human:        PENDING
    private int Operand(int pc) => (int)JsOperandReads.Operand(code, pc, At(pc));

    /// <summary>Marks every instruction something may arrive at other than by falling into it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=AA1DF9
    // Broiler-Human:        PENDING
    private void Leaders()
    {
        leads[0] = true;

        foreach (var region in image.Regions)
        {
            if (region.FunctionIndex == (uint)plan.UnitIndex)
            {
                Lead((int)region.HandlerOffset);
                Lead((int)region.TryStart);
            }
        }

        for (var pc = first; pc < end; pc = Next(pc))
        {
            if (plan.HeightAt(pc) < 0)
            {
                continue;
            }

            if (JsOpcodes.HasCodeTarget(At(pc)))
            {
                Lead(Operand(pc));
            }

            // A frame may come back to an instruction that suspended, or to the one after it.
            if (JsUnitLayout.IsSuspension(At(pc)))
            {
                Lead(pc);
                Lead(Next(pc));
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=569B23
    // Broiler-Human:        PENDING
    private void Lead(int pc)
    {
        if (pc >= first && pc < end)
        {
            leads[pc - first] = true;
        }
    }

    // ---- which bindings have a value ---------------------------------------------------------------

    /// <summary>Finds, for every leader, the bindings that have been given a value on every path to it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=79F27E
    // Broiler-Falsified-If: a binding is called known on a path that never gave it a value
    // Broiler-Human:        PENDING
    private void Bound(int parameters, bool bindsOwn)
    {
        var words = (plan.ResidentWords + 63) / 64;
        bound = new ulong[words];

        if (words == 0)
        {
            return;
        }

        var start = new ulong[words];
        var slots = plan.ResidentSlotsOf(0);

        for (var slot = 0; slot < slots && slot < parameters && !bindsOwn; slot++)
        {
            Set(start, plan.ResidentBaseOf(0) - plan.ArgumentWords + slot, true);
        }

        var own = new List<JsExceptionRegionRow>();

        foreach (var region in image.Regions)
        {
            if (region.FunctionIndex == (uint)plan.UnitIndex)
            {
                own.Add(region);
            }
        }

        var pending = new Stack<int>();
        Meet(first, start, pending);

        // What a program can make this cost is bounded. Past it nothing is known but at the start, and every load asks.
        var allowance = Math.Max(1 << 16, 32L * (end - first));

        while (pending.TryPop(out var pc))
        {
            var now = (ulong[])known[pc].Clone();
            allowance -= words + own.Count;

            if (allowance < 0)
            {
                foreach (var leader in new List<int>(known.Keys))
                {
                    known[leader] = leader == first && !Repeats() ? start : new ulong[words];
                }

                for (var at = first; at < end; at++)
                {
                    if (leads[at - first] && !known.ContainsKey(at))
                    {
                        known[at] = new ulong[words];
                    }
                }

                return;
            }

            // A handler finds what its region had on the way in: a value once given is taken back only by a scope deeper than it.
            foreach (var region in own)
            {
                if (pc >= (int)region.TryStart && pc < (int)region.TryEnd)
                {
                    Meet((int)region.HandlerOffset, now, pending);
                }
            }

            while (true)
            {
                allowance--;
                Transfer(pc, now);
                var opcode = At(pc);

                if (JsOpcodes.HasCodeTarget(opcode))
                {
                    Meet(Operand(pc), now, pending);
                }

                if (JsOpcodes.IsTerminal(opcode))
                {
                    break;
                }

                pc = Next(pc);

                if (leads[pc - first])
                {
                    Meet(pc, now, pending);
                    break;
                }
            }
        }
    }

    /// <summary>Whether anything jumps back to the first instruction.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=327B21
    // Broiler-Human:        PENDING
    private bool Repeats()
    {
        for (var pc = first; pc < end; pc = Next(pc))
        {
            if (JsOpcodes.HasCodeTarget(At(pc)) && Operand(pc) == first)
            {
                return true;
            }
        }

        return false;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=14039B
    // Broiler-Human:        PENDING
    private void Meet(int pc, ulong[] now, Stack<int> pending)
    {
        if (!known.TryGetValue(pc, out var there))
        {
            known[pc] = (ulong[])now.Clone();
            pending.Push(pc);
            return;
        }

        var changed = false;

        for (var word = 0; word < there.Length; word++)
        {
            var both = there[word] & now[word];
            changed |= both != there[word];
            there[word] = both;
        }

        if (changed)
        {
            pending.Push(pc);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2E8806
    // Broiler-Human:        PENDING
    private void Transfer(int pc, ulong[] now)
    {
        switch (At(pc))
        {
            case JsOpcode.StoreScoped or JsOpcode.InitialiseScoped or JsOpcode.LoadScoped when Binding(pc) is var cell and >= 0:
                Set(now, cell - bindings, true);
                break;

            case JsOpcode.PushScope:
                {
                    var depth = plan.DepthAt(pc) + 1;

                    for (var slot = 0; slot < plan.ResidentSlotsOf(depth); slot++)
                    {
                        Set(now, plan.ResidentBaseOf(depth) - plan.ArgumentWords + slot, false);
                    }

                    break;
                }
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=06B00D
    // Broiler-Human:        PENDING
    private static void Set(ulong[] bits, int at, bool value)
    {
        if (value)
        {
            bits[at >> 6] |= 1UL << (at & 63);
        }
        else
        {
            bits[at >> 6] &= ~(1UL << (at & 63));
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=CDF278
    // Broiler-Human:        PENDING
    private bool IsBound(int cell) => (bound[(cell - bindings) >> 6] & (1UL << ((cell - bindings) & 63))) != 0;

    /// <summary>The cell of the binding a scoped instruction names, or minus one when it is in a record.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=74603E
    // Broiler-Falsified-If: a slot past its record's own is given a cell of the next
    // Broiler-Human:        PENDING
    private int Binding(int pc)
    {
        var operand = Operand(pc);
        var depth = plan.DepthAt(pc) - (operand >> 16);
        var slot = operand & 0xFFFF;
        return depth >= 0 && slot < plan.ResidentSlotsOf(depth) ? bindings + plan.ResidentBaseOf(depth) - plan.ArgumentWords + slot : -1;
    }

    /// <summary>How many records out from the innermost one that exists the record of a scoped instruction is.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6C17E1
    // Broiler-Falsified-If: a depth that is cells is counted as a record
    // Broiler-Human:        PENDING
    private int Outward(int pc)
    {
        var depth = plan.DepthAt(pc);
        var innermost = depth >= cellsFrom ? cellsFrom - 1 : depth;
        return innermost - (depth - (Operand(pc) >> 16));
    }

    // ---- places ------------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B257A8
    // Broiler-Human:        PENDING
    private void Emit(UbcCellStep step, int target = -1)
    {
        Count(0);

        foreach (var load in taking)
        {
            loads[load] = loads[load] with { Ahead = (int)(passed - stamps[load]) };
        }

        taking.Clear();
        step.Target = target;
        step.Fuel += fuel;
        fuel = 0;
        steps.Add(step);
    }

    /// <summary>Writes a move an instruction needs before it: if it throws, the instruction has not run and is not counted.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C06C1D
    // Broiler-Human:        PENDING
    private void Move(UbcCellStep step, long upTo = long.MaxValue)
    {
        var kept = own;
        var held = taking.ToArray();
        taking.Clear();
        var later = (int)Math.Max(0, passed - Math.Max(upTo, passed - fuel));
        own = 0;
        fuel -= later;
        Emit(step);
        own = kept;
        fuel = later;
        taking.AddRange(held);
    }

    /// <summary>What the instruction at <paramref name="pc"/> costs, whole.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=75E8D6
    // Broiler-Human:        PENDING
    private int Cost(int pc) => costs is null ? 1 : costs.UpTo(pc) + costs.Behind(pc);

    /// <summary>What is left of the instruction's own cost, once.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=41BF0A
    // Broiler-Human:        PENDING
    private int Rest()
    {
        var rest = behind;
        behind = 0;
        return rest;
    }

    /// <summary>Counts the instruction being written, and <paramref name="more"/> written with it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BA2613
    // Broiler-Human:        PENDING
    private void Count(int more)
    {
        Add(own + more);
        own = 0;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9080EB
    // Broiler-Human:        PENDING
    private void Add(int instructions)
    {
        fuel += instructions;
        passed += instructions;
    }

    /// <summary>Notes a load an operand stands for, and how many instructions have been gone through with it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=45AC0B
    // Broiler-Human:        PENDING
    private void Loads(JsCellLoadKind kind, int pc, int outward = 0, int slot = 0)
    {
        loads.Add(new JsCellLoad(kind, pc, outward, slot));
        stamps.Add(passed + own);
    }

    // The names of the members the object literal that was just begun is given one after another, as far as can be seen without following its values. It stands above so many operands.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=6AB32C
    // Broiler-Human:        PENDING
    private int[] Members(int pc, int below)
    {
        var members = new List<int>();

        // What it is given stands on it when it is, and it is gone once there is nothing above those that stood there before.
        for (var steps = 0; pc < end && !leads[pc - first] && steps < 256 && plan.HeightAt(pc) > below; steps++, pc = Next(pc))
        {
            if (At(pc) == JsOpcode.DefineField && plan.HeightAt(pc) == below + 2)
            {
                members.Add(Operand(pc));
            }
        }

        return [.. members];
    }

    /// <summary>A site for an instruction with a name, or for one with an index, whose name is minus one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3A70F4
    // Broiler-Human:        PENDING
    private int Site(int name)
    {
        sites.Add(name);
        return sites.Count - 1;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=42F44E
    // Broiler-Human:        PENDING
    private static long Pair(int low, int high) => (uint)low | ((long)high << 32);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A16BE6
    // Broiler-Human:        PENDING
    private void Routine(JsCellRoutine routine, int pc, int destination = JsPlace.None, int one = JsPlace.None, int two = JsPlace.None, bool ends = false) =>
        Emit(new UbcCellStep
        {
            Kind = UbcCellKind.Call,
            Routine = (int)routine,
            At = Pair(pc, destination),
            Operands = Pair(one, two),
            Destination = destination >= 0 ? destination : -1,
            Ends = ends,
            Continues = routine is JsCellRoutine.Call or JsCellRoutine.Construct or JsCellRoutine.CallSpread,
        });

    /// <summary>Puts the value at <paramref name="place"/> into <paramref name="cell"/>, which no operand stands in any more.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=F577F6
    // Broiler-Falsified-If: the cell holds another value afterwards than the place stood for
    // Broiler-Human:        PENDING
    private void Assign(int cell, int place, int pc)
    {
        if (place == cell)
        {
            return;
        }

        if (place >= 0)
        {
            Move(new UbcCellStep
            {
                Kind = UbcCellKind.Copy, Destination = cell, Left = place, Routine = (int)JsCellRoutine.Load, At = Pair(pc, cell), Operands = Pair(place, JsPlace.None),
            });
            return;
        }

        if (Plain(place, out var tag, out var bits))
        {
            Move(new UbcCellStep { Kind = UbcCellKind.Plain, Destination = cell, Tag = tag, Bits = bits });
            return;
        }

        var upTo = long.MaxValue;

        if (JsPlace.IsLate(place))
        {
            var load = loads[JsPlace.PayloadOf(place)];

            // The instruction is the load's own, and what came after it has not run if it throws.
            upTo = stamps[JsPlace.PayloadOf(place)];
            pc = load.Pc;

            if (load.Kind == JsCellLoadKind.Scoped)
            {
                Move(
                    new UbcCellStep
                    {
                        Kind = UbcCellKind.Reach, Destination = cell, Links = load.Outward, Slot = load.Slot,
                        Routine = (int)JsCellRoutine.LoadScoped, At = Pair(pc, cell), Operands = Pair(load.Slot, load.Outward),
                    },
                    upTo);
                return;
            }

            if (load.Kind is JsCellLoadKind.Global or JsCellLoadKind.GlobalOrUndefined)
            {
                var site = Site(load.Slot);
                Move(
                    new UbcCellStep
                    {
                        Kind = UbcCellKind.Field, Destination = cell, Places = [new UbcCellPlace(UbcCellPlace.Shared)], Slot = site,
                        Routine = (int)JsCellRoutine.LoadGlobal, At = Pair(pc, cell), Operands = Pair(load.Kind == JsCellLoadKind.Global ? load.Slot : ~load.Slot, site),
                    },
                    upTo);
                return;
            }
        }
        else if (Stands(place) is { } stands)
        {
            Move(new UbcCellStep { Kind = UbcCellKind.Fetch, Destination = cell, Places = [stands] });
            return;
        }

        Load(JsCellRoutine.Load, pc, Pair(place, JsPlace.None));

        void Load(JsCellRoutine routine, int at, long told) =>
            Move(new UbcCellStep { Kind = UbcCellKind.Call, Routine = (int)routine, At = Pair(at, cell), Operands = told, Destination = cell }, upTo);
    }

    /// <summary>The place as a step takes it, or null for one only a routine can read.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6A38DD
    // Broiler-Falsified-If: a place only a routine can read is answered as one a step can
    // Broiler-Human:        PENDING
    private UbcCellPlace? Stands(int place)
    {
        if (place >= 0)
        {
            return new UbcCellPlace(place);
        }

        if (Plain(place, out var tag, out var bits))
        {
            return new UbcCellPlace(UbcCellPlace.Plain, tag, bits);
        }

        return JsPlace.KindOf(place) switch
        {
            JsPlace.This => new UbcCellPlace(UbcCellPlace.Receiver),
            JsPlace.Constant => new UbcCellPlace(UbcCellPlace.Held, 0, (ulong)JsPlace.PayloadOf(place)),
            _ => null,
        };
    }

    /// <summary>Whether the place may hold an object, as far as is known here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=744C6E
    // Broiler-Human:        PENDING
    private static bool Names(int place) => place >= 0 || JsPlace.KindOf(place) == JsPlace.This;

    /// <summary>Whether the place may hold the index of an element, as far as is known here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=12F800
    // Broiler-Human:        PENDING
    private bool Counts(int place) =>
        place >= 0 || (Plain(place, out var tag, out var bits) && tag == (byte)JsType.Number && BitConverter.UInt64BitsToDouble(bits) is >= 0 and < int.MaxValue and var number && number == Math.Floor(number));

    /// <summary>Whether the place is a value that is no reference and is known here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=57F7EE
    // Broiler-Human:        PENDING
    private bool Plain(int place, out byte tag, out ulong bits)
    {
        tag = 0;
        bits = 0;

        if (place >= 0 || place == JsPlace.None)
        {
            return false;
        }

        switch (JsPlace.KindOf(place))
        {
            case JsPlace.Undefined: tag = (byte)JsType.Undefined; return true;
            case JsPlace.Null: tag = (byte)JsType.Null; return true;
            case JsPlace.False: tag = (byte)JsType.Boolean; return true;

            case JsPlace.True:
                tag = (byte)JsType.Boolean;
                bits = BitConverter.DoubleToUInt64Bits(1);
                return true;

            case JsPlace.Constant when image.ConstantIsNumber[JsPlace.PayloadOf(place)]:
                tag = (byte)JsType.Number;
                bits = BitConverter.DoubleToUInt64Bits(image.ConstantValues[JsPlace.PayloadOf(place)]);
                return true;

            default:
                return false;
        }
    }

    /// <summary>Moves every operand that stands in <paramref name="cell"/> to its own cell, so that the cell may be written.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=CBDAA4
    // Broiler-Falsified-If: an operand still stands in the cell when it is written
    // Broiler-Human:        PENDING
    private void Vacate(int cell, int kept, int pc)
    {
        for (var at = homed; at < kept; at++)
        {
            if (places[at] == cell && at != cell)
            {
                if (moving.Contains(at))
                {
                    // Two operands stand in each other's cells: one waits in the scratch cell.
                    Assign(scratch, cell, pc);
                    Retarget(cell, scratch);
                    return;
                }

                Home(at, pc);
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F48760
    // Broiler-Human:        PENDING
    private void Retarget(int from, int to)
    {
        for (var at = homed; at < places.Count; at++)
        {
            if (places[at] == from && at != from)
            {
                places[at] = to;
            }
        }
    }

    /// <summary>Moves operand <paramref name="at"/> to its own cell.</summary>
    /// <remarks>An operand an instruction is about to take is still on the list while this runs, or it could be written over.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=F47354
    // Broiler-Falsified-If: another operand's value is written over
    // Broiler-Human:        PENDING
    private void Home(int at, int pc)
    {
        if (places[at] == at)
        {
            return;
        }

        moving.Add(at);
        Vacate(at, places.Count, pc);
        moving.Remove(at);
        Assign(at, places[at], pc);
        places[at] = at;

        // The scratch cell is free again before anything else can need it. None of these can be part of a ring.
        for (var waiting = homed; moving.Count == 0 && waiting < places.Count; waiting++)
        {
            if (places[waiting] == scratch)
            {
                Home(waiting, pc);
            }
        }
    }

    /// <summary>Moves the lowest <paramref name="count"/> operands to their own cells, the lowest first.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=890A01
    // Broiler-Falsified-If: an operand below the count is not in its own cell afterwards
    // Broiler-Human:        PENDING
    private void HomeAll(int count, int pc)
    {
        for (; homed < count; homed++)
        {
            Home(homed, pc);
        }
    }

    /// <summary>Makes the loads the lowest <paramref name="count"/> operands stand for, in their order.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=808F69
    // Broiler-Falsified-If: a load is made after something that can be seen and stood behind it
    // Broiler-Human:        PENDING
    private void LoadLate(int count, int pc)
    {
        // What emitted code loads by itself is loaded here, and not by the routine that takes it. A `this` that may have no value is a routine's either way, and keeps
        // the loads behind it waiting with it.
        while (count < places.Count && (!JsPlace.IsLate(places[count]) || loads[JsPlace.PayloadOf(places[count])].Kind is JsCellLoadKind.Global or JsCellLoadKind.GlobalOrUndefined or JsCellLoadKind.Scoped))
        {
            count++;
        }

        for (var at = homed; at < count; at++)
        {
            if (JsPlace.IsLate(places[at]))
            {
                Home(at, pc);
            }
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5697A0
    // Broiler-Human:        PENDING
    private void Push(int place) => places.Add(place);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D40B2F
    // Broiler-Human:        PENDING
    private int Pop()
    {
        var place = places[^1];

        if (JsPlace.IsLate(place))
        {
            taking.Add(JsPlace.PayloadOf(place));
        }

        places.RemoveAt(places.Count - 1);
        homed = Math.Min(homed, places.Count);
        return place;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3068C6
    // Broiler-Human:        PENDING
    private bool Follows(int pc, JsOpcode opcode) => pc < end && !leads[pc - first] && At(pc) == opcode;

    /// <summary>Where a value goes, and what is to be done once it is made.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0E6CB2
    // Broiler-Human:        PENDING
    private readonly record struct Aim(int Cell, bool Pushed, int After);

    /// <summary>
    /// Chooses the cell the value made at <paramref name="pc"/> is written to, and moves the lowest <paramref name="count"/>
    /// operands out of its way: the variable the instructions after it store it in, where that is all they do, or its own.
    /// </summary>
    /// <remarks>The instruction's own operands are still on the list, above the count, and are taken from it afterwards.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=CEFD77
    // Broiler-Falsified-If: a value goes to a variable the instructions after it do not store it in, or one that is still read
    // Broiler-Human:        PENDING
    private Aim Towards(int pc, ref int next, int count)
    {
        var at = next;
        var after = 0;
        var copied = Follows(at, JsOpcode.Duplicate);

        if (copied)
        {
            after = Cost(at);
            at = Next(at);
        }

        if ((Follows(at, JsOpcode.StoreScoped) || Follows(at, JsOpcode.InitialiseScoped)) && Binding(at) is var cell and >= 0 &&
            (At(at) == JsOpcode.InitialiseScoped || IsBound(cell)))
        {
            Vacate(cell, count, pc);
            Set(bound, cell - bindings, true);
            after += Cost(at);
            next = Next(at);
            return new Aim(cell, copied, after);
        }

        Vacate(count, count, pc);
        return new Aim(count, true, 0);
    }

    /// <summary>Puts the value on the list, if it is left there, and counts what was written with its instruction.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F9D98C
    // Broiler-Human:        PENDING
    private void Made(Aim aim)
    {
        if (aim.Pushed)
        {
            Push(aim.Cell);
        }

        Count(Rest() + aim.After);
    }

    // ---- instructions ------------------------------------------------------------------------------

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=8C0537
    // Broiler-Falsified-If: an instruction something arrives at has no step of its own, or a step relies there on what fell into it
    // Broiler-Human:        PENDING
    private void Write()
    {
        var falls = false;
        var began = steps.Count;
        stepOf = new int[end - first];
        Array.Fill(stepOf, -1);

        for (var pc = first; pc < end;)
        {
            if (plan.HeightAt(pc) < 0)
            {
                pc = Next(pc);
                falls = false;
                continue;
            }

            if (leads[pc - first])
            {
                if (falls)
                {
                    HomeAll(places.Count, pc);

                    if (fuel != 0)
                    {
                        Emit(new UbcCellStep { Kind = UbcCellKind.None });
                    }
                }

                places.Clear();

                for (var at = 0; at < plan.HeightAt(pc); at++)
                {
                    places.Add(at);
                }

                homed = places.Count;

                if (known.TryGetValue(pc, out var there))
                {
                    bound = (ulong[])there.Clone();
                }

                stepOf[pc - first] = steps.Count;
                Move(new UbcCellStep { Kind = UbcCellKind.None, Enters = costs is null });
            }

            var next = Next(pc);
            own = costs?.UpTo(pc) ?? 1;
            behind = costs?.Behind(pc) ?? 0;
            Instruction(pc, ref next);
            Count(Rest());
            Waits();
            falls = !JsOpcodes.IsTerminal(At(pc));

            // Every instruction leaves as many operands as the format says it does.
            if (falls && next < end && plan.HeightAt(next) >= 0 && plan.HeightAt(next) != places.Count)
            {
                throw new InvalidOperationException($"{At(pc)} left {places.Count} operands where the next instruction has {plan.HeightAt(next)}");
            }

            pc = next;
        }

        // Targets were written as offsets, because a step may go forwards.
        for (var at = began; at < steps.Count; at++)
        {
            var step = steps[at];

            if (step.Target >= 0)
            {
                step.Target = stepOf[step.Target - first];
                steps[at] = step;
            }
        }
    }

    // Has the last step there is say which operands wait behind it, there and where it goes: those that stand on the list now, and as many as there are at its target, where each is in its own
    // cell. An instruction that only drops one has no step and leaves the last with fewer. A step that is not an instruction's last says nothing, because the next ones may still read what the
    // instruction has taken off the list.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=397EA3
    // Broiler-Falsified-If: an operand's cell past the number is read later without having been written
    // Broiler-Human:        PENDING
    private void Waits()
    {
        var step = steps[^1];
        var waiting = step.Target >= 0 ? plan.HeightAt(step.Target) : 0;

        foreach (var place in places)
        {
            waiting = place < bindings ? Math.Max(waiting, place + 1) : waiting;
        }

        step.Waiting = waiting + 1;
        steps[^1] = step;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=FAB49B
    // Broiler-Falsified-If: an instruction is written as another, or its operands are taken in another order
    // Broiler-Human:        PENDING
    private void Instruction(int pc, ref int next)
    {
        var opcode = At(pc);

        switch (opcode)
        {
            case JsOpcode.Nop: return;
            case JsOpcode.LoadUndefined: Push(JsPlace.Of(JsPlace.Undefined)); return;
            case JsOpcode.LoadNull: Push(JsPlace.Of(JsPlace.Null)); return;
            case JsOpcode.LoadTrue: Push(JsPlace.Of(JsPlace.True)); return;
            case JsOpcode.LoadFalse: Push(JsPlace.Of(JsPlace.False)); return;
            case JsOpcode.LoadConstant: Push(JsPlace.Of(JsPlace.Constant, Operand(pc))); return;

            // An arrow's `this` and a derived constructor's are in a cell of their own that may have none yet.
            case JsOpcode.LoadThis when OwnThis():
                Push(JsPlace.Of(JsPlace.This));
                return;

            case JsOpcode.LoadThis:
                Push(JsPlace.Of(JsPlace.Site, loads.Count));
                Loads(JsCellLoadKind.This, pc);
                return;

            case JsOpcode.LoadScoped when marks >= 0 && pc == renaming:
                for (; next != named; next = Next(next))
                {
                    Count(Rest() + Cost(next));
                }

                return;

            case JsOpcode.LoadScoped when marks >= 0 && Own(pc) is var own and >= 0 && (own == marked || own == renamed): Push(cells); return;
            case JsOpcode.LoadScoped:
                {
                    var cell = Binding(pc);

                    if (cell < 0)
                    {
                        Push(JsPlace.Of(JsPlace.Site, loads.Count));
                        Loads(JsCellLoadKind.Scoped, pc, Outward(pc), Operand(pc) & 0xFFFF);
                        return;
                    }

                    Require(pc, cell);
                    Push(cell);
                    return;
                }

            case JsOpcode.LoadGlobal or JsOpcode.LoadGlobalOrUndefined:
                Push(JsPlace.Of(JsPlace.Site, loads.Count));
                Loads(opcode == JsOpcode.LoadGlobal ? JsCellLoadKind.Global : JsCellLoadKind.GlobalOrUndefined, pc, slot: Operand(pc));
                return;

            case JsOpcode.StoreScoped or JsOpcode.InitialiseScoped:
                {
                    var cell = Binding(pc);

                    if (cell < 0)
                    {
                        LoadLate(places.Count, pc);
                        Loads(JsCellLoadKind.Scoped, pc, Outward(pc), Operand(pc) & 0xFFFF);
                        var stored = Pop();
                        Emit(new UbcCellStep
                        {
                            Kind = UbcCellKind.Put, Destination = -1, Links = Outward(pc), Slot = Operand(pc) & 0xFFFF, Sense = opcode == JsOpcode.StoreScoped,
                            Places = [Stands(stored)!.Value],
                            Routine = (int)(opcode == JsOpcode.StoreScoped ? JsCellRoutine.StoreScoped : JsCellRoutine.InitialiseScoped),
                            At = Pair(pc, JsPlace.None), Operands = Pair(stored, loads.Count - 1),
                        });
                        return;
                    }

                    if (JsPlace.IsLate(places[^1]) || (opcode == JsOpcode.StoreScoped && !IsBound(cell)))
                    {
                        LoadLate(places.Count, pc);
                    }

                    if (opcode == JsOpcode.StoreScoped)
                    {
                        Require(pc, cell);
                    }

                    Vacate(cell, places.Count - 1, pc);
                    Assign(cell, Pop(), pc);
                    Set(bound, cell - bindings, true);
                    return;
                }

            case JsOpcode.StoreGlobal:
                {
                    LoadLate(places.Count, pc);
                    var site = Site(Operand(pc));
                    var value = Pop();
                    Emit(new UbcCellStep
                    {
                        Kind = UbcCellKind.SetField, Destination = -1, Places = [new UbcCellPlace(UbcCellPlace.Shared), Stands(value)!.Value], Slot = site,
                        Routine = (int)JsCellRoutine.StoreGlobal, At = Pair(pc, site), Operands = Pair(value, Operand(pc)),
                    });
                    return;
                }

            case JsOpcode.PushScope:
                {
                    var depth = plan.DepthAt(pc) + 1;

                    if (depth < cellsFrom)
                    {
                        // An operand may stand for a load, which counts its records from the one that is innermost now.
                        LoadLate(places.Count, pc);
                        Routine(JsCellRoutine.PushScope, pc, one: Operand(pc));
                    }

                    for (var slot = 0; slot < plan.ResidentSlotsOf(depth); slot++)
                    {
                        var cell = bindings + plan.ResidentBaseOf(depth) - plan.ArgumentWords + slot;
                        Vacate(cell, places.Count, pc);
                        Emit(new UbcCellStep { Kind = UbcCellKind.Plain, Destination = cell, Tag = (byte)JsType.Empty });
                        Set(bound, cell - bindings, false);
                    }

                    return;
                }

            case JsOpcode.PopScope:
                if (plan.DepthAt(pc) < cellsFrom)
                {
                    // An operand may stand for a load out of the record that goes.
                    LoadLate(places.Count, pc);
                    Routine(JsCellRoutine.PopScope, pc);
                }

                return;

            case JsOpcode.CopyScope:
                // Nothing but a closure tells a record from its copy.
                if (plan.DepthAt(pc) < cellsFrom)
                {
                    LoadLate(places.Count, pc);
                    Routine(JsCellRoutine.CopyScope, pc, one: Operand(pc));
                }

                return;

            case JsOpcode.Pop:
                if (JsPlace.IsLate(places[^1]))
                {
                    LoadLate(places.Count, pc);
                }

                _ = Pop();
                return;

            case JsOpcode.Duplicate: LoadLate(places.Count, pc); Push(places[^1]); return;

            case JsOpcode.DuplicateTwo:
                LoadLate(places.Count, pc);
                Push(places[^2]);
                Push(places[^2]);
                return;

            case JsOpcode.Swap:
                LoadLate(places.Count, pc);
                (places[^1], places[^2]) = (places[^2], places[^1]);
                homed = Math.Min(homed, places.Count - 2);
                return;

            case JsOpcode.Pick:
                LoadLate(places.Count, pc);
                Push(places[^(1 + Operand(pc))]);
                return;

            case JsOpcode.Jump:
                HomeAll(places.Count, pc);
                Emit(new UbcCellStep { Kind = UbcCellKind.Jump, Ends = true }, Operand(pc));
                return;

            case JsOpcode.JumpIfFalse or JsOpcode.JumpIfTrue:
                Tested(pc, opcode == JsOpcode.JumpIfTrue, Operand(pc));
                return;

            case JsOpcode.Not:
                Negated(pc, ref next);
                return;

            case JsOpcode.Increment or JsOpcode.Decrement:
                Unary(pc, ref next, opcode == JsOpcode.Increment ? UbcCellOperation.Add : UbcCellOperation.Subtract,
                    opcode == JsOpcode.Increment ? JsCellRoutine.Increment : JsCellRoutine.Decrement, one: true);
                return;

            case JsOpcode.ToNumeric: Unary(pc, ref next, UbcCellOperation.Keep, JsCellRoutine.ToNumeric); return;
            case JsOpcode.ToNumber: Unary(pc, ref next, UbcCellOperation.Keep, JsCellRoutine.ToNumber); return;
            case JsOpcode.Negate: Unary(pc, ref next, UbcCellOperation.Negate, JsCellRoutine.Negate); return;
            case JsOpcode.BitwiseNot: Unary(pc, ref next, UbcCellOperation.Xor, JsCellRoutine.BitwiseNot, one: true, by: -1); return;
            case JsOpcode.Add: Binary(pc, ref next, UbcCellOperation.Add, JsCellRoutine.Add); return;
            case JsOpcode.Subtract: Binary(pc, ref next, UbcCellOperation.Subtract, JsCellRoutine.Subtract); return;
            case JsOpcode.Multiply: Binary(pc, ref next, UbcCellOperation.Multiply, JsCellRoutine.Multiply); return;
            case JsOpcode.Divide: Binary(pc, ref next, UbcCellOperation.Divide, JsCellRoutine.Divide); return;
            case JsOpcode.Remainder: Binary(pc, ref next, UbcCellOperation.Remainder, JsCellRoutine.Remainder); return;
            case JsOpcode.Exponent: Binary(pc, ref next, UbcCellOperation.None, JsCellRoutine.Exponent); return;
            case JsOpcode.BitwiseOr: Binary(pc, ref next, UbcCellOperation.Or, JsCellRoutine.BitwiseOr); return;
            case JsOpcode.BitwiseAnd: Binary(pc, ref next, UbcCellOperation.And, JsCellRoutine.BitwiseAnd); return;
            case JsOpcode.BitwiseXor: Binary(pc, ref next, UbcCellOperation.Xor, JsCellRoutine.BitwiseXor); return;
            case JsOpcode.ShiftLeft: Binary(pc, ref next, UbcCellOperation.ShiftLeft, JsCellRoutine.ShiftLeft); return;
            case JsOpcode.ShiftRight: Binary(pc, ref next, UbcCellOperation.ShiftRight, JsCellRoutine.ShiftRight); return;
            case JsOpcode.ShiftRightUnsigned: Binary(pc, ref next, UbcCellOperation.ShiftRightUnsigned, JsCellRoutine.ShiftRightUnsigned); return;
            case JsOpcode.InstanceOf: Descends(pc, ref next); return;
            case JsOpcode.In: Binary(pc, ref next, UbcCellOperation.None, JsCellRoutine.In); return;
            case JsOpcode.LessThan: Compared(pc, ref next, UbcCellOperation.Less, JsCellRoutine.LessThan); return;
            case JsOpcode.LessThanOrEqual: Compared(pc, ref next, UbcCellOperation.LessOrEqual, JsCellRoutine.LessThanOrEqual); return;
            case JsOpcode.GreaterThan: Compared(pc, ref next, UbcCellOperation.Greater, JsCellRoutine.GreaterThan); return;
            case JsOpcode.GreaterThanOrEqual: Compared(pc, ref next, UbcCellOperation.GreaterOrEqual, JsCellRoutine.GreaterThanOrEqual); return;
            case JsOpcode.StrictEquals: Compared(pc, ref next, UbcCellOperation.Equal, JsCellRoutine.StrictEquals); return;
            case JsOpcode.StrictNotEquals: Compared(pc, ref next, UbcCellOperation.NotEqual, JsCellRoutine.StrictNotEquals); return;
            case JsOpcode.LooseEquals: Compared(pc, ref next, UbcCellOperation.Equal, JsCellRoutine.LooseEquals); return;
            case JsOpcode.LooseNotEquals: Compared(pc, ref next, UbcCellOperation.NotEqual, JsCellRoutine.LooseNotEquals); return;

            case JsOpcode.TypeOf:
                {
                    LoadLate(places.Count, pc);

                    if (places[^1] < 0)
                    {
                        Home(places.Count - 1, pc);
                    }

                    var aim = Towards(pc, ref next, places.Count - 1);
                    var value = Pop();
                    Emit(new UbcCellStep
                    {
                        Kind = UbcCellKind.ByTag, Left = value, Destination = aim.Cell, Routine = (int)JsCellRoutine.TypeOf, At = Pair(pc, aim.Cell), Operands = Pair(value, JsPlace.None),
                    });
                    Made(aim);
                    return;
                }

            case JsOpcode.GetProperty when marks >= 0 && reading.Contains(pc):
                {
                    LoadLate(places.Count, pc);
                    var aim = Towards(pc, ref next, places.Count - 1);
                    Emit(new UbcCellStep
                    {
                        Kind = UbcCellKind.Count, Left = cells, Tag = (byte)JsType.Empty, Destination = aim.Cell,
                        Routine = (int)JsCellRoutine.GetProperty, At = Pair(pc, aim.Cell), Operands = Pair(Pop(), Site(Operand(pc))),
                    });
                    Made(aim);
                    return;
                }

            case JsOpcode.GetProperty:
                {
                    LoadLate(places.Count, pc);
                    var site = Site(Operand(pc));

                    if (!Names(places[^1]))
                    {
                        Made(pc, ref next, JsCellRoutine.GetProperty, 1, site);
                        return;
                    }

                    var aim = Towards(pc, ref next, places.Count - 1);
                    var target = Pop();
                    Emit(new UbcCellStep
                    {
                        Kind = UbcCellKind.Field, Destination = aim.Cell, Places = [Stands(target)!.Value], Slot = site, Continues = true,
                        Routine = (int)JsCellRoutine.GetProperty, At = Pair(pc, aim.Cell), Operands = Pair(target, site),
                    });
                    fetched[aim.Cell] = names[Operand(pc)];
                    Made(aim);
                    return;
                }
            case JsOpcode.LoadArgument when Operand(pc) < kept: Push(KeptAt + Operand(pc)); return;
            case JsOpcode.LoadArgument: Made(pc, ref next, JsCellRoutine.LoadArgument, 0, Operand(pc)); return;
            case JsOpcode.NewObject:
                {
                    LoadLate(places.Count, pc);
                    operands.Add(Members(next, places.Count));
                    var aim = Towards(pc, ref next, places.Count);
                    var site = Site(-1);
                    Emit(new UbcCellStep
                    {
                        Kind = UbcCellKind.Make, Destination = aim.Cell, Slot = site, Routine = (int)JsCellRoutine.NewObject, At = Pair(pc, aim.Cell),
                        Operands = Pair(site, operands.Count - 1),
                    });
                    Made(aim);
                    return;
                }

            case JsOpcode.SetProperty:
                {
                    // The value is the answer, so it stays where it is, and has to be somewhere.
                    LoadLate(places.Count, pc);
                    var site = Site(Operand(pc));
                    var value = Pop();
                    var target = Pop();
                    var step = new UbcCellStep
                    {
                        Kind = UbcCellKind.Call, Routine = (int)JsCellRoutine.SetProperty, At = Pair(pc, site), Operands = Pair(target, value), Destination = -1,
                    };

                    if (Names(target))
                    {
                        step.Kind = UbcCellKind.SetField;
                        step.Places = [Stands(target)!.Value, Stands(value)!.Value];
                        step.Slot = site;
                        step.Continues = true;
                    }

                    Emit(step);
                    Push(value);
                    return;
                }

            case JsOpcode.GetIndex when marks >= 0 && reading.Contains(pc):
                {
                    LoadLate(places.Count, pc);
                    var aim = Towards(pc, ref next, places.Count - 2);
                    var key = Pop();
                    var step = new UbcCellStep
                    {
                        Kind = UbcCellKind.Call, Destination = aim.Cell, Routine = (int)JsCellRoutine.GetIndex, At = Pair(pc, aim.Cell), Operands = Pair(Pop(), key),
                    };

                    if (Counts(key))
                    {
                        step.Kind = UbcCellKind.Argument;
                        step.Left = cells;
                        step.Tag = (byte)JsType.Empty;
                        step.Places = [Stands(key)!.Value];
                        step.Slot = KeptAt;
                        step.Links = kept;
                    }

                    Emit(step);
                    Made(aim);
                    return;
                }

            case JsOpcode.GetIndex:
                {
                    LoadLate(places.Count, pc);

                    if (!Names(places[^2]) || !Counts(places[^1]))
                    {
                        Binary(pc, ref next, UbcCellOperation.None, JsCellRoutine.GetIndex);
                        return;
                    }

                    var aim = Towards(pc, ref next, places.Count - 2);
                    var key = Pop();
                    var target = Pop();
                    Emit(new UbcCellStep
                    {
                        Kind = UbcCellKind.Element, Destination = aim.Cell, Places = [Stands(target)!.Value, Stands(key)!.Value],
                        Routine = (int)JsCellRoutine.GetIndex, At = Pair(pc, aim.Cell), Operands = Pair(target, key),
                    });
                    Made(aim);
                    return;
                }

            case JsOpcode.SetIndex:
                {
                    LoadLate(places.Count, pc);
                    var site = Site(-1);
                    var value = Pop();
                    var key = Pop();
                    var target = Pop();
                    operands.Add([target, key, value]);
                    var step = new UbcCellStep
                    {
                        Kind = UbcCellKind.Call, Routine = (int)JsCellRoutine.SetIndex, At = Pair(pc, JsPlace.None), Operands = Pair(operands.Count - 1, site), Destination = -1,
                    };

                    if (Names(target) && Counts(key))
                    {
                        step.Kind = UbcCellKind.SetElement;
                        step.Places = [Stands(target)!.Value, Stands(key)!.Value, Stands(value)!.Value];
                        step.Slot = site;
                    }

                    Emit(step);
                    Push(value);
                    return;
                }

            case JsOpcode.Call when marks >= 0 && handing.Contains(pc): Handed(pc, ref next, code[pc + 1] + 2); return;
            case JsOpcode.Call when !InTailPosition(pc): Entered(pc, ref next, code[pc + 1] + 2); return;
            case JsOpcode.Call: Called(pc, ref next, JsCellRoutine.Call, code[pc + 1] + 2); return;
            case JsOpcode.Construct: Entered(pc, ref next, code[pc + 1] + 1, constructs: true); return;

            case JsOpcode.Return:
                LoadLate(places.Count, pc);
                Emit(new UbcCellStep { Kind = UbcCellKind.Leave, Places = [Stands(Pop())!.Value], Destination = -1, Ends = true });
                return;

            case JsOpcode.ReturnUndefined:
                LoadLate(places.Count, pc);
                Emit(new UbcCellStep { Kind = UbcCellKind.Leave, Places = [Stands(JsPlace.Of(JsPlace.Undefined))!.Value], Destination = -1, Ends = true });
                return;

            case JsOpcode.Throw:
                LoadLate(places.Count - 1, pc);
                Routine(JsCellRoutine.Throw, pc, one: Pop(), ends: true);
                return;

            case JsOpcode.NewArguments when pc == marks:
                // The cell is empty from the beginning, and the variable is not written.
                Count(Rest() + Cost(next));
                next = Next(next);
                return;

            case JsOpcode.NewArguments: Does(pc, ref next, JsCellRoutine.NewArguments, 0, 0, 1); return;
            case JsOpcode.LoadNewTarget: Does(pc, ref next, JsCellRoutine.LoadNewTarget, 0, 0, 1); return;
            case JsOpcode.RestArguments: Does(pc, ref next, JsCellRoutine.RestArguments, 0, 0, 1, Operand(pc)); return;
            case JsOpcode.DeclareGlobal: Does(pc, ref next, JsCellRoutine.DeclareGlobal, 0, 0, 0, Operand(pc)); return;
            case JsOpcode.DeclareGlobalLet: Does(pc, ref next, JsCellRoutine.DeclareLexical, 0, 0, 0, Operand(pc), 1); return;
            case JsOpcode.DeclareGlobalConst: Does(pc, ref next, JsCellRoutine.DeclareLexical, 0, 0, 0, Operand(pc), 0); return;
            case JsOpcode.InitialiseGlobalLexical: Does(pc, ref next, JsCellRoutine.InitialiseLexical, 1, 0, 0, Operand(pc)); return;
            case JsOpcode.DeleteGlobalBinding: Does(pc, ref next, JsCellRoutine.DeleteGlobal, 0, 0, 1, Operand(pc)); return;
            case JsOpcode.PushObjectScope: Does(pc, ref next, JsCellRoutine.PushObjectScope, 1, 0, 0); return;
            case JsOpcode.ResolveName: Does(pc, ref next, JsCellRoutine.ResolveName, 0, 0, 1, code[pc + 1], Short(pc + 1)); return;
            case JsOpcode.LoadEvalName: Does(pc, ref next, JsCellRoutine.LoadEvalName, 0, 0, 1, code[pc + 1], Short(pc + 1), 0); return;
            case JsOpcode.LoadEvalNameOrUndefined: Does(pc, ref next, JsCellRoutine.LoadEvalName, 0, 0, 1, code[pc + 1], Short(pc + 1), 1); return;
            case JsOpcode.StoreEvalName: Does(pc, ref next, JsCellRoutine.StoreEvalName, 1, 0, 0, code[pc + 1], Short(pc + 1)); return;
            case JsOpcode.LoadEvalNameWithBase: Does(pc, ref next, JsCellRoutine.LoadEvalNameWithBase, 0, 0, 2, code[pc + 1], Short(pc + 1)); return;
            case JsOpcode.DeleteEvalName: Does(pc, ref next, JsCellRoutine.DeleteEvalName, 0, 0, 1, code[pc + 1], Short(pc + 1)); return;
            case JsOpcode.WithBaseObject: Does(pc, ref next, JsCellRoutine.WithBaseObject, 1, 0, 1); return;
            case JsOpcode.StoreEvalVariable: Does(pc, ref next, JsCellRoutine.StoreEvalVariable, 1, 0, 0, code[pc + 1], Short(pc + 1)); return;
            case JsOpcode.SetEvalVariable: Does(pc, ref next, JsCellRoutine.SetEvalVariable, 1, 0, 0, code[pc + 1], Short(pc + 1)); return;
            case JsOpcode.NewArray:
                {
                    var count = Operand(pc);
                    LoadLate(places.Count, pc);
                    var aim = Towards(pc, ref next, places.Count - count);
                    var site = Site(-1);
                    var taken = new int[count];

                    for (var at = count - 1; at >= 0; at--)
                    {
                        taken[at] = Pop();
                    }

                    operands.Add(taken);
                    var step = new UbcCellStep
                    {
                        Kind = UbcCellKind.Call, Destination = aim.Cell, Routine = (int)JsCellRoutine.NewArray, At = Pair(pc, aim.Cell), Operands = Pair(operands.Count - 1, site),
                    };

                    if (count <= JsMemory.MostWithin)
                    {
                        step.Kind = UbcCellKind.MakeListed;
                        step.Places = Array.ConvertAll(taken, place => Stands(place)!.Value);
                        step.Slot = site;
                    }

                    Emit(step);
                    Made(aim);
                    return;
                }
            case JsOpcode.GetObjectBinding: Does(pc, ref next, JsCellRoutine.GetObjectBinding, 1, 0, 1, Operand(pc)); return;
            case JsOpcode.SetObjectBinding: Does(pc, ref next, JsCellRoutine.SetObjectBinding, 2, 0, 1, Operand(pc)); return;
            case JsOpcode.DefineField:
                {
                    LoadLate(places.Count, pc);
                    var site = Site(Operand(pc));
                    var value = Pop();
                    var target = places[^1];
                    operands.Add([target, value, Operand(pc), site]);
                    var step = new UbcCellStep
                    {
                        Kind = UbcCellKind.Call, Routine = (int)JsCellRoutine.DefineField, At = Pair(pc, JsPlace.None), Operands = Pair(operands.Count - 1, JsPlace.None), Destination = -1,
                    };

                    if (Names(target))
                    {
                        step.Kind = UbcCellKind.SetField;
                        step.Places = [Stands(target)!.Value, Stands(value)!.Value];
                        step.Slot = site;
                    }

                    Emit(step);
                    return;
                }
            case JsOpcode.DefineIndexed: Does(pc, ref next, JsCellRoutine.DefineIndexed, 2, 1, 0); return;
            case JsOpcode.SetPrototypeLiteral: Does(pc, ref next, JsCellRoutine.SetPrototypeLiteral, 1, 1, 0); return;
            case JsOpcode.DefineGetter: Does(pc, ref next, JsCellRoutine.DefineAccessor, 1, 1, 0, Operand(pc), 1); return;
            case JsOpcode.DefineSetter: Does(pc, ref next, JsCellRoutine.DefineAccessor, 1, 1, 0, Operand(pc), 0); return;
            case JsOpcode.ArrayAppend: Does(pc, ref next, JsCellRoutine.ArrayAppend, 1, 1, 0); return;
            case JsOpcode.ArrayHoles: Does(pc, ref next, JsCellRoutine.ArrayHoles, 0, 1, 0, Operand(pc)); return;
            case JsOpcode.SpreadArray: Does(pc, ref next, JsCellRoutine.SpreadArray, 1, 1, 0); return;
            case JsOpcode.SpreadObject: Does(pc, ref next, JsCellRoutine.SpreadObject, 1, 1, 0); return;
            case JsOpcode.DeleteProperty: Does(pc, ref next, JsCellRoutine.DeleteProperty, 1, 0, 1, Operand(pc)); return;
            case JsOpcode.DeleteIndex: Does(pc, ref next, JsCellRoutine.DeleteIndex, 2, 0, 1); return;
            case JsOpcode.Closure:
                {
                    LoadLate(places.Count, pc);
                    var aim = Towards(pc, ref next, places.Count);
                    var site = Site(-1);
                    operands.Add([Operand(pc), site]);
                    Emit(new UbcCellStep
                    {
                        Kind = UbcCellKind.MakeEntered, Destination = aim.Cell, Slot = site, Sense = ((JsFormat.FunctionFlags)image.Functions[Operand(pc)].Flags & JsFormat.FunctionFlags.Arrow) != 0,
                        Routine = (int)JsCellRoutine.Closure, At = Pair(pc, aim.Cell), Operands = Pair(operands.Count - 1, JsPlace.None),
                    });
                    Made(aim);
                    return;
                }
            case JsOpcode.DefineMethod: Does(pc, ref next, JsCellRoutine.DefineMethod, 2, 1, 0, code[pc + 1]); return;
            case JsOpcode.LoadSuperProperty: Does(pc, ref next, JsCellRoutine.LoadSuperProperty, 1, 0, 1); return;
            case JsOpcode.LoadSuperPropertyKeepKey: Does(pc, ref next, JsCellRoutine.LoadSuperPropertyKeepKey, 1, 0, 2); return;
            case JsOpcode.StoreSuperProperty: Does(pc, ref next, JsCellRoutine.StoreSuperProperty, 2, 0, 1); return;
            case JsOpcode.NewClass: Does(pc, ref next, JsCellRoutine.NewClass, (code[pc + 1] & JsOpcodes.ClassIsDerived) != 0 ? 2 : 1, 0, 1); return;
            case JsOpcode.DefineClassElement: Does(pc, ref next, JsCellRoutine.DefineClassElement, 2, 2, 0, code[pc + 1]); return;
            case JsOpcode.RunStaticElements: Does(pc, ref next, JsCellRoutine.RunStaticElements, 0, 1, 0); return;
            case JsOpcode.NewPrivateName: Does(pc, ref next, JsCellRoutine.NewPrivateName, 0, 0, 1, Operand(pc)); return;
            case JsOpcode.LoadPrivate: Does(pc, ref next, JsCellRoutine.LoadPrivate, 2, 0, 1); return;
            case JsOpcode.StorePrivate: Does(pc, ref next, JsCellRoutine.StorePrivate, 3, 0, 1); return;
            case JsOpcode.HasPrivate: Does(pc, ref next, JsCellRoutine.HasPrivate, 2, 0, 1); return;
            case JsOpcode.SuperCall: Does(pc, ref next, JsCellRoutine.SuperCall, code[pc + 1], 0, 1); return;
            case JsOpcode.SuperCallSpread: Does(pc, ref next, JsCellRoutine.SuperCallSpread, 1, 0, 1); return;
            case JsOpcode.SuperCallForwarded: Does(pc, ref next, JsCellRoutine.SuperCallForwarded, 0, 0, 1); return;
            case JsOpcode.RequireCoercible: Does(pc, ref next, JsCellRoutine.RequireCoercible, 0, 1, 0, Operand(pc)); return;
            case JsOpcode.ToPropertyKey: Key(pc, ref next); return;
            case JsOpcode.GetTemplateObject: Does(pc, ref next, JsCellRoutine.GetTemplateObject, 2 * code[pc + 1], 0, 1); return;
            case JsOpcode.GetTemplateObjectWide: Does(pc, ref next, JsCellRoutine.GetTemplateObjectWide, 2, 0, 1); return;
            case JsOpcode.ForInStart: Does(pc, ref next, JsCellRoutine.ForInStart, 1, 0, 1); return;
            case JsOpcode.IterateStart: Does(pc, ref next, JsCellRoutine.IterateStart, 1, 0, 1); return;
            case JsOpcode.IterateRest: Does(pc, ref next, JsCellRoutine.IterateRest, 1, 0, 1); return;
            case JsOpcode.IterateClose: Does(pc, ref next, JsCellRoutine.IterateClose, 1, 0, 0, code[pc + 1]); return;
            case JsOpcode.IterateStartAsync: Does(pc, ref next, JsCellRoutine.IterateStartAsync, 1, 0, 1); return;
            case JsOpcode.IterateNextAsync: Does(pc, ref next, JsCellRoutine.IterateNextAsync, 0, 1, 1); return;
            case JsOpcode.IterateCloseCheck: Does(pc, ref next, JsCellRoutine.IterateCloseCheck, 1, 0, 0); return;
            case JsOpcode.LoadImport: Does(pc, ref next, JsCellRoutine.LoadImport, 0, 0, 1, Operand(pc)); return;
            case JsOpcode.ThrowImmutable: Does(pc, ref next, JsCellRoutine.ThrowImmutable, 1, 0, 0, Operand(pc)); return;
            case JsOpcode.ThrowReferenceError: Does(pc, ref next, JsCellRoutine.ThrowReferenceError, 0, 0, 1); return;
            case JsOpcode.ImportCall: Does(pc, ref next, JsCellRoutine.ImportCall, 2, 0, 1, Operand(pc)); return;
            case JsOpcode.ImportMeta: Does(pc, ref next, JsCellRoutine.ImportMeta, 0, 0, 1, Operand(pc)); return;
            case JsOpcode.DisposeScope: Does(pc, ref next, JsCellRoutine.DisposeScope, 0, 0, 1); return;
            case JsOpcode.DisposeAdd: Does(pc, ref next, JsCellRoutine.DisposeAdd, 1, 1, 0, code[pc + 1]); return;
            case JsOpcode.DisposeFold: Does(pc, ref next, JsCellRoutine.DisposeFold, 2, 0, 0); return;
            case JsOpcode.DisposeEnd: Does(pc, ref next, JsCellRoutine.DisposeEnd, 1, 0, code[pc + 1] != 0 ? 1 : 0, code[pc + 1]); return;
            case JsOpcode.ConstructSpread: Does(pc, ref next, JsCellRoutine.ConstructSpread, 2, 0, 1); return;
            case JsOpcode.ForInNext: Goes(pc, JsCellRoutine.ForInNext, 1); return;
            case JsOpcode.IterateNext: Goes(pc, JsCellRoutine.IterateNext, 1); return;
            case JsOpcode.IterateAwaitStep: Goes(pc, JsCellRoutine.IterateAwaitStep, 2); return;
            case JsOpcode.IterateCloseAsync: Goes(pc, JsCellRoutine.IterateCloseAsync, 1); return;
            case JsOpcode.DisposeStep: Goes(pc, JsCellRoutine.DisposeStep, 1); return;
            case JsOpcode.CallSpread: Called(pc, ref next, JsCellRoutine.CallSpread, 3); return;
            case JsOpcode.CallEval: Called(pc, ref next, JsCellRoutine.CallEval, code[pc + 1] + 2); return;
            case JsOpcode.CallEvalSpread: Called(pc, ref next, JsCellRoutine.CallEvalSpread, 3); return;

            case JsOpcode.Void:
                LoadLate(places.Count, pc);
                _ = Pop();
                Push(JsPlace.Of(JsPlace.Undefined));
                return;

            case JsOpcode.Yield or JsOpcode.Await:
                {
                    // A frame may come back to this instruction, so every operand is in its own cell here already.
                    var value = Pop();
                    Emit(new UbcCellStep
                    {
                        Kind = UbcCellKind.Call, Routine = (int)(opcode == JsOpcode.Yield ? JsCellRoutine.Yield : JsCellRoutine.Await),
                        At = Pair(pc, next), Operands = Pair(value, places.Count), Destination = UbcCellStep.Any, Ends = true,
                    });
                    Push(places.Count);
                    homed = places.Count;
                    return;
                }

            case JsOpcode.EnterBody or JsOpcode.YieldDelegate:
                {
                    Emit(new UbcCellStep
                    {
                        Kind = UbcCellKind.Call, Routine = (int)(opcode == JsOpcode.EnterBody ? JsCellRoutine.EnterBody : JsCellRoutine.YieldDelegate),
                        At = Pair(pc, next), Operands = Pair(places.Count, JsPlace.None), Destination = UbcCellStep.Any,
                    });
                    return;
                }

            default:
                throw new InvalidOperationException($"no step is written for {opcode}");
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AE673F
    // Broiler-Human:        PENDING
    private bool OwnThis()
    {
        var flags = (JsFormat.FunctionFlags)image.Functions[plan.UnitIndex].Flags;
        return (flags & (JsFormat.FunctionFlags.Arrow | JsFormat.FunctionFlags.DerivedConstructor | JsFormat.FunctionFlags.EvalCode)) == 0;
    }

    /// <summary>Has the routine say what is wrong with a binding that has no value yet, unless every path here gave it one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7E77B3
    // Broiler-Falsified-If: a load of a binding with no value goes on
    // Broiler-Human:        PENDING
    private void Require(int pc, int cell)
    {
        if (IsBound(cell))
        {
            return;
        }

        // The routine throws, which can be seen, and so does an operand's load before it.
        LoadLate(places.Count, pc);
        Emit(new UbcCellStep { Kind = UbcCellKind.Guard, Left = cell, Tag = (byte)JsType.Empty, Routine = (int)JsCellRoutine.Unbound, At = Pair(pc, JsPlace.None) });
        Set(bound, cell - bindings, true);
    }

    /// <summary>An instruction whose operands a routine takes where they stand, and whose answer is one value.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=52D172
    // Broiler-Human:        PENDING
    private void Made(int pc, ref int next, JsCellRoutine routine, int count, int says = JsPlace.None)
    {
        LoadLate(places.Count - count, pc);
        var aim = Towards(pc, ref next, places.Count - count);
        var one = count > 0 ? Pop() : JsPlace.None;
        Routine(routine, pc, aim.Cell, one, says);
        Made(aim);
    }

    /// <summary>A call that emitted code makes itself: its operands stand in cells or are known when it is made, and nothing is read on the way.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=EC2A00
    // Broiler-Falsified-If: an operand is read after another one's reading could have changed it
    // Broiler-Human:        PENDING
    private void Entered(int pc, ref int next, int count, bool constructs = false)
    {
        LoadLate(places.Count, pc);

        if (places[^count] < 0)
        {
            Home(places.Count - count, pc);
        }

        var aim = Towards(pc, ref next, places.Count - count);
        var taken = new int[count];

        for (var at = count - 1; at >= 0; at--)
        {
            taken[at] = Pop();
        }

        operands.Add(taken);
        var act = !constructs && fetched.TryGetValue(taken[0], out var name) ? Acts(name, count - 2, out var cost) : Acts(string.Empty, 0, out cost);

        // The function that is called is the receiver of the one that calls it, and is entered from where it stands.
        if (act == UbcCellAct.Forward && taken[1] < 0)
        {
            act = UbcCellAct.None;
        }

        var site = constructs || act == UbcCellAct.Push ? Site(-1) : 0;

        if (act == UbcCellAct.Push)
        {
            callSites.Add(operands.Count - 1, site);
        }

        Emit(new UbcCellStep
        {
            Kind = constructs ? UbcCellKind.Construct : UbcCellKind.Enter, Left = taken[0], Destination = aim.Cell, Slot = site, Act = act, Cost = cost,
            Places = Array.ConvertAll(taken[1..], place => Stands(place)!.Value), Routine = (int)(constructs ? JsCellRoutine.Construct : JsCellRoutine.Call), At = Pair(pc, aim.Cell),
            Operands = Pair(operands.Count - 1, constructs ? site : plan.HeightAt(pc) - count), Continues = true,
        });
        Made(aim);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=218538
    // Broiler-Human:        PENDING
    private readonly string[] names;

    // The name a cell's value was last read by, which is all that is known of what it may be. Emitted code asks before it relies on it.
    private readonly Dictionary<int, string> fetched = [];

    private readonly Dictionary<int, int> callSites = [];

    // The most arguments `call` passes on without its routine.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C04207
    // Broiler-Human:        PENDING
    private const int MostForwarded = 32;

    /// <summary>What a call by a name with so many arguments may be of, and what that costs beside the instruction: the call, and what the function charges.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DB089A
    // Broiler-Falsified-If: the cost is another than the call and the built-in charge
    // Broiler-Human:        PENDING
    private static UbcCellAct Acts(string name, int count, out int cost)
    {
        // What `Function.prototype.call` is called with goes on, and costs a unit for each argument; so does the call it makes, what a call costs.
        if (name == "call" && count is >= 1 and <= MostForwarded)
        {
            cost = (2 * JsEngine.EnterCost) + count - 1;
            return UbcCellAct.Forward;
        }

        var (act, takes, charges) = name switch
        {
            "floor" => (UbcCellAct.Floor, 1, 0),
            "ceil" => (UbcCellAct.Ceiling, 1, 0),
            "trunc" => (UbcCellAct.Truncate, 1, 0),
            "round" => (UbcCellAct.Round, 1, 0),
            "sqrt" => (UbcCellAct.Root, 1, 0),
            "abs" => (UbcCellAct.Magnitude, 1, 0),
            "max" => (UbcCellAct.Greater, 2, 2),
            "min" => (UbcCellAct.Lesser, 2, 2),
            "charCodeAt" => (UbcCellAct.UnitAt, 1, 1),
            "charAt" => (UbcCellAct.TextAt, 1, 1),
            "fromCharCode" => (UbcCellAct.TextOf, 1, 1),
            "push" => (UbcCellAct.Push, 1, 1),
            "pop" => (UbcCellAct.Pop, 0, 0),
            _ => (UbcCellAct.None, count, 0),
        };
        cost = JsEngine.EnterCost + charges;
        return takes == count ? act : UbcCellAct.None;
    }

    // A call that `arguments` is an operand of. As the second argument of two it may be handed on by `Function.prototype.apply`, from a function that stands in a cell to another.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=971E93
    // Broiler-Falsified-If: emitted code enters a function with the arguments of the frame though the call was given something else
    // Broiler-Human:        PENDING
    private void Handed(int pc, ref int next, int count)
    {
        LoadLate(places.Count, pc);

        if (count != 4 || places[^1] != cells || places[^2] == cells || places[^3] == cells || places[^3] < 0 || places[^4] < 0 ||
            !fetched.TryGetValue(places[^4], out var name) || name != "apply")
        {
            Called(pc, ref next, JsCellRoutine.Call, count);
            return;
        }

        var aim = Towards(pc, ref next, places.Count - count);
        int[] taken = [places[^4], places[^3], places[^2], places[^1]];
        places.RemoveRange(places.Count - count, count);
        operands.Add(taken);
        Emit(new UbcCellStep
        {
            Kind = UbcCellKind.HandOn, Left = taken[0], Right = cells, Tag = (byte)JsType.Empty, Destination = aim.Cell, Slot = KeptAt, Links = kept, Cost = 2 * JsEngine.EnterCost,
            Places = [Stands(taken[1])!.Value, Stands(taken[2])!.Value], Routine = (int)JsCellRoutine.Call, At = Pair(pc, aim.Cell),
            Operands = Pair(operands.Count - 1, InTailPosition(pc) ? ~(plan.HeightAt(pc) - count) : plan.HeightAt(pc) - count), Continues = true,
        });
        Made(aim);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=53F797
    // Broiler-Human:        PENDING
    private void Called(int pc, ref int next, JsCellRoutine routine, int count)
    {
        LoadLate(places.Count - count, pc);
        var aim = Towards(pc, ref next, places.Count - count);
        var taken = new int[count];

        for (var at = count - 1; at >= 0; at--)
        {
            taken[at] = Pop();
        }

        operands.Add(taken);
        var height = plan.HeightAt(pc) - count;

        // Those that may give up their frame are told whether this one may: a height below nothing says that it may.
        var says = routine switch
        {
            JsCellRoutine.Call => InTailPosition(pc) ? ~height : height,
            JsCellRoutine.CallEval or JsCellRoutine.CallSpread => InTailPosition(pc) ? 1 : 0,
            _ => height,
        };
        Routine(routine, pc, aim.Cell, operands.Count - 1, says);
        Made(aim);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F8C628
    // Broiler-Human:        PENDING
    private void Unary(int pc, ref int next, UbcCellOperation operation, JsCellRoutine routine, bool one = false, double by = 1)
    {
        LoadLate(places.Count, pc);

        if (places[^1] < 0)
        {
            Home(places.Count - 1, pc);
        }

        var aim = Towards(pc, ref next, places.Count - 1);
        var left = Pop();
        Emit(new UbcCellStep
        {
            Kind = UbcCellKind.Compute,
            Operation = operation,
            Destination = aim.Cell,
            Left = left,
            Right = one ? UbcCellStep.Immediate : left,
            Bits = BitConverter.DoubleToUInt64Bits(by),
            Routine = (int)routine,
            At = Pair(pc, aim.Cell),
            Operands = Pair(left, JsPlace.None),
        });
        Made(aim);
    }

    /// <summary>The key of a computed member that is read and then written: a number stays what it is, and the routine converts anything else.</summary>
    /// <remarks>Only an object is converted at all, so a constant is its own key and nothing is written for it. The base below stays where it stands, for the routine to refuse first.</remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C5CF48
    // Broiler-Falsified-If: a key that is an object is left as it is, or is converted before a base that has no properties is refused
    // Broiler-Human:        PENDING
    private void Key(int pc, ref int next)
    {
        LoadLate(places.Count, pc);

        if (places[^1] < 0 && JsPlace.KindOf(places[^1]) is not (JsPlace.This or JsPlace.Site))
        {
            return;
        }

        if (places[^1] < 0)
        {
            Home(places.Count - 1, pc);
        }

        var aim = Towards(pc, ref next, places.Count - 1);
        operands.Add(Told(places.Count - 2, 1, []));
        var key = operands[^1][1];
        Emit(new UbcCellStep
        {
            Kind = UbcCellKind.Compute, Operation = UbcCellOperation.Keep, Destination = aim.Cell, Left = key, Right = key,
            Routine = (int)JsCellRoutine.ToPropertyKey, At = Pair(pc, aim.Cell), Operands = Pair(operands.Count - 1, JsPlace.None),
        });
        Made(aim);
    }

    /// <summary>
    /// Whether the two operands on top are to be computed with here, each then a cell or a number known here. Otherwise the
    /// routine has them where they stand.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=3F3CCD
    // Broiler-Falsified-If: the operands are called numbers known here and are not
    // Broiler-Human:        PENDING
    private bool Computes(int pc, UbcCellOperation operation)
    {
        LoadLate(places.Count - 2, pc);
        var cells = 0;

        if (operation == UbcCellOperation.None)
        {
            return false;
        }

        for (var at = places.Count - 2; at < places.Count; at++)
        {
            if (places[at] >= 0 || JsPlace.IsLate(places[at]))
            {
                cells++;
            }
            else if (!Plain(places[at], out var tag, out _) || tag != (byte)JsType.Number)
            {
                return false;
            }
        }

        // Two numbers known here are left to the routine: the compiler has folded what it could.
        if (cells == 0)
        {
            return false;
        }

        LoadLate(places.Count, pc);
        return true;
    }

    /// <summary>Takes the two operands on top.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=03F7B8
    // Broiler-Falsified-If: the routine is told of another operand than the step computes with
    // Broiler-Human:        PENDING
    private void Take(bool computes, out int left, out int right, out ulong bits, out long told)
    {
        var second = Pop();
        var first = Pop();
        told = Pair(first, second);
        left = first;
        right = second;
        bits = 0;

        if (!computes)
        {
            return;
        }

        if (Plain(first, out _, out var number))
        {
            left = UbcCellStep.Immediate;
            bits = number;
        }
        else if (Plain(second, out _, out number))
        {
            right = UbcCellStep.Immediate;
            bits = number;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=24B956
    // Broiler-Human:        PENDING
    private void Binary(int pc, ref int next, UbcCellOperation operation, JsCellRoutine routine)
    {
        var computes = Computes(pc, operation);
        var aim = Towards(pc, ref next, places.Count - 2);
        Take(computes, out var left, out var right, out var bits, out var told);

        if (!computes)
        {
            Routine(routine, pc, aim.Cell, left, right);
        }
        else
        {
            Emit(new UbcCellStep
            {
                Kind = UbcCellKind.Compute, Operation = operation, Destination = aim.Cell, Left = left, Right = right, Bits = bits,
                Routine = (int)routine, At = Pair(pc, aim.Cell), Operands = told,
            });
        }

        Made(aim);
    }

    /// <summary>Whether a value descends from what a function makes, which the instruction's site knows for the layouts it met.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=9874E8
    // Broiler-Human:        PENDING
    private void Descends(int pc, ref int next)
    {
        LoadLate(places.Count, pc);
        var site = Site(-1);
        var aim = Towards(pc, ref next, places.Count - 2);
        var whose = Pop();
        var subject = Pop();
        operands.Add([subject, whose]);
        var step = new UbcCellStep
        {
            Kind = UbcCellKind.Call, Destination = aim.Cell, Routine = (int)JsCellRoutine.InstanceOf, At = Pair(pc, aim.Cell), Operands = Pair(operands.Count - 1, site),
        };

        if (Names(subject) && Names(whose) && Stands(subject) is { } one && Stands(whose) is { } other)
        {
            step.Kind = UbcCellKind.Descends;
            step.Places = [one, other];
            step.Slot = site;
        }

        Emit(step);
        Made(aim);
    }

    /// <summary>What a truth is for: a jump, through any number of negations, or a value.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F660C7
    // Broiler-Human:        PENDING
    private bool Jumps(ref int next, ref bool sense, out int target, out int after)
    {
        after = 0;

        while (Follows(next, JsOpcode.Not))
        {
            sense = !sense;
            after += Cost(next);
            next = Next(next);
        }

        target = 0;

        if (!Follows(next, JsOpcode.JumpIfFalse) && !Follows(next, JsOpcode.JumpIfTrue))
        {
            return false;
        }

        after += Cost(next);
        sense = At(next) == JsOpcode.JumpIfTrue == sense;
        target = Operand(next);
        next = Next(next);
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=52305F
    // Broiler-Falsified-If: the jump or the value has the sense of another comparison than the instruction's
    // Broiler-Human:        PENDING
    private void Compared(int pc, ref int next, UbcCellOperation operation, JsCellRoutine routine)
    {
        // Whether a value is `undefined`, `null` or a truth is its cell's to say, where the comparison is strict.
        if (routine is JsCellRoutine.StrictEquals or JsCellRoutine.StrictNotEquals && Plain(places[^1], out var tag, out var number) && tag != (byte)JsType.Number)
        {
            Tagged(pc, ref next, tag, number, routine == JsCellRoutine.StrictEquals);
            return;
        }

        if (routine is JsCellRoutine.LooseEquals or JsCellRoutine.LooseNotEquals && IsNone(places[^1]))
        {
            None(pc, ref next, routine);
            return;
        }

        // A text that is a constant is compared in a cell, like any other.
        if (operation is UbcCellOperation.Equal or UbcCellOperation.NotEqual && (Text(places[^1]) || Text(places[^2])) && !(Text(places[^1]) && Text(places[^2])))
        {
            LoadLate(places.Count, pc);
            Home(places.Count - (Text(places[^1]) ? 1 : 2), pc);
        }

        var computes = Computes(pc, operation);
        var strict = (byte)(routine is JsCellRoutine.StrictEquals or JsCellRoutine.StrictNotEquals ? 1 : 0);
        var sense = true;

        if (Jumps(ref next, ref sense, out var target, out var after))
        {
            // The two stand above what goes home, so they are moved as it is and read where they end up.
            HomeAll(places.Count - 2, pc);
            Take(computes, out var left, out var right, out var bits, out var told);
            Emit(
                new UbcCellStep
                {
                    Kind = computes ? UbcCellKind.CompareJump : UbcCellKind.Call, Tag = strict,
                    Operation = operation, Sense = sense, Destination = -1, Left = left, Right = right, Bits = bits, Then = Rest() + after,
                    Routine = (int)routine, At = Pair(pc, Answer(true, sense, 0)), Operands = told,
                },
                target);
        }
        else
        {
            var aim = Towards(pc, ref next, places.Count - 2);
            Take(computes, out var left, out var right, out var bits, out var told);
            Emit(new UbcCellStep
            {
                Kind = computes ? UbcCellKind.Compare : UbcCellKind.Call, Tag = strict,
                Operation = operation, Sense = sense, Destination = aim.Cell, Left = left, Right = right, Bits = bits,
                Routine = (int)routine, At = Pair(pc, Answer(false, sense, aim.Cell)), Operands = told,
            });
            Count(Rest() + after);
            Made(aim);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3F2DA9
    // Broiler-Human:        PENDING
    private bool Text(int place) => place < 0 && place != JsPlace.None && JsPlace.KindOf(place) == JsPlace.Constant && !image.ConstantIsNumber[JsPlace.PayloadOf(place)];

    /// <summary>A comparison with <c>undefined</c> or <c>null</c> that takes the one for the other.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=CDADCA
    // Broiler-Human:        PENDING
    private void None(int pc, ref int next, JsCellRoutine routine)
    {
        LoadLate(places.Count, pc);
        var with = Pop();

        if (places[^1] < 0)
        {
            Home(places.Count - 1, pc);
        }

        // The routine answers what the operator does, and the step whether the value is one of the two.
        var sense = true;
        var turned = routine == JsCellRoutine.LooseNotEquals;
        var jumps = Jumps(ref next, ref sense, out var target, out var after);
        Add(Rest());

        if (jumps)
        {
            HomeAll(places.Count - 1, pc);
            var left = Pop();
            Emit(
                new UbcCellStep
                {
                    Kind = UbcCellKind.NoneJump, Left = left, Sense = sense != turned, Destination = -1, Then = after, Routine = (int)routine, At = Pair(pc, Answer(true, sense, 0)),
                    Operands = Pair(left, with),
                },
                target);
            return;
        }

        var aim = Towards(pc, ref next, places.Count - 1);
        var cell = Pop();
        Emit(new UbcCellStep
        {
            Kind = UbcCellKind.IsNone, Left = cell, Sense = sense != turned, Destination = aim.Cell, Routine = (int)routine, At = Pair(pc, Answer(false, sense, aim.Cell)), Operands = Pair(cell, with),
        });
        Count(after);
        Made(aim);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=81DA3A
    // Broiler-Human:        PENDING
    private void Tagged(int pc, ref int next, byte tag, ulong number, bool same)
    {
        // The constant is on top and stands for no load.
        LoadLate(places.Count, pc);
        _ = Pop();

        if (places[^1] < 0)
        {
            Home(places.Count - 1, pc);
        }

        var jumps = Jumps(ref next, ref same, out var target, out var after);
        var operation = tag == (byte)JsType.Boolean ? UbcCellOperation.Equal : UbcCellOperation.None;
        Add(Rest() + after);

        if (jumps)
        {
            HomeAll(places.Count - 1, pc);
            Emit(new UbcCellStep { Kind = UbcCellKind.TagJump, Left = Pop(), Tag = tag, Operation = operation, Bits = number, Sense = same }, target);
            return;
        }

        var aim = Towards(pc, ref next, places.Count - 1);
        Emit(new UbcCellStep { Kind = UbcCellKind.IsTag, Left = Pop(), Tag = tag, Operation = operation, Bits = number, Sense = same, Destination = aim.Cell });
        Made(aim);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=44AD26
    // Broiler-Human:        PENDING
    private static int Answer(bool jumps, bool sense, int made) => jumps ? (sense ? -2 : -3) : sense ? made : ~made - 8;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A767AF
    // Broiler-Human:        PENDING
    private static bool IsNone(int place) => place < 0 && place != JsPlace.None && JsPlace.KindOf(place) is JsPlace.Undefined or JsPlace.Null;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=571C48
    // Broiler-Human:        PENDING
    private void Tested(int pc, bool sense, int target)
    {
        LoadLate(places.Count, pc);

        if (places[^1] < 0)
        {
            Home(places.Count - 1, pc);
        }

        HomeAll(places.Count - 1, pc);
        var value = Pop();
        Emit(
            new UbcCellStep
            {
                Kind = UbcCellKind.TestJump, Left = value, Sense = sense, Routine = (int)JsCellRoutine.Truth,
                At = Pair(pc, Answer(true, sense, 0)), Operands = Pair(value, JsPlace.None),
            },
            target);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=B1B845
    // Broiler-Human:        PENDING
    private void Negated(int pc, ref int next)
    {
        var sense = false;
        LoadLate(places.Count, pc);

        if (Jumps(ref next, ref sense, out var target, out var after))
        {
            Add(Rest() + after);
            Tested(pc, sense, target);
            return;
        }

        Add(Rest() + after);
        LoadLate(places.Count, pc);

        if (places[^1] < 0)
        {
            Home(places.Count - 1, pc);
        }

        var aim = Towards(pc, ref next, places.Count - 1);
        var value = Pop();
        Emit(new UbcCellStep
        {
            Kind = UbcCellKind.Test, Left = value, Sense = sense, Destination = aim.Cell, Routine = (int)JsCellRoutine.Truth,
            At = Pair(pc, Answer(false, sense, aim.Cell)), Operands = Pair(value, JsPlace.None),
        });
        Made(aim);
    }

    /// <summary>The number after a byte of an instruction that has both.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E68C96
    // Broiler-Human:        PENDING
    private int Short(int at) => code[at + 1] | (code[at + 2] << 8);

    /// <summary>An instruction that is one routine, whose operands are named by where they stand and followed by what the instruction says.</summary>
    /// <param name="pops">How many operands it takes.</param>
    /// <param name="keeps">How many below those it reads and leaves where they are.</param>
    /// <param name="pushes">How many it leaves, two of them in cells beside each other.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=9A4D56
    // Broiler-Falsified-If: a routine is told another operand, or an operand it leaves is not where it was
    // Broiler-Human:        PENDING
    private void Does(int pc, ref int next, JsCellRoutine routine, int pops, int keeps, int pushes, params ReadOnlySpan<int> says)
    {
        var under = places.Count - pops;
        LoadLate(under, pc);
        var aim = default(Aim);

        if (pushes == 1)
        {
            aim = Towards(pc, ref next, under);
        }

        for (var above = 0; pushes == 2 && above < 2; above++)
        {
            Vacate(under + above, under, pc);
        }

        operands.Add(Told(under - keeps, pops, says));
        Emit(new UbcCellStep
        {
            Kind = UbcCellKind.Call, Routine = (int)routine, At = Pair(pc, pushes == 0 ? JsPlace.None : pushes == 1 ? aim.Cell : under),
            Operands = Pair(operands.Count - 1, JsPlace.None), Destination = pushes == 0 ? -1 : pushes == 1 ? aim.Cell : UbcCellStep.Any,
            Ends = JsOpcodes.IsTerminal(At(pc)),
        });

        if (pushes == 1)
        {
            Made(aim);
        }
        else if (pushes == 2)
        {
            Push(under);
            Push(under + 1);
        }
    }

    /// <summary>An instruction that leaves a value and goes on, or leaves none and jumps.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=11E051
    // Broiler-Falsified-If: a value is left on the way that has none
    // Broiler-Human:        PENDING
    private void Goes(int pc, JsCellRoutine routine, int pops)
    {
        var under = places.Count - pops;
        LoadLate(under, pc);
        HomeAll(under, pc);
        operands.Add(Told(under, pops, []));
        Emit(
            new UbcCellStep
            {
                Kind = UbcCellKind.Call, Routine = (int)routine, At = Pair(pc, under), Operands = Pair(operands.Count - 1, JsPlace.None),
                Destination = under, Then = Rest(),
            },
            Operand(pc));
        Push(under);
    }

    /// <summary>What a routine is told: the operands from <paramref name="from"/> on, of which the last <paramref name="pops"/> are taken, and what the instruction says.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=608B50
    // Broiler-Human:        PENDING
    private int[] Told(int from, int pops, ReadOnlySpan<int> says)
    {
        var count = places.Count - from;
        var told = new int[count + says.Length];
        says.CopyTo(told.AsSpan(count));

        for (var at = count - 1; at >= 0; at--)
        {
            told[at] = at >= count - pops ? Pop() : places[from + at];
        }

        return told;
    }

    /// <summary>Whether what follows a call does nothing but answer what it answered, and no handler of this unit's is around it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=B6CDBE
    // Broiler-Falsified-If: a call whose frame is still needed is written as one in tail position
    // Broiler-Human:        PENDING
    private bool InTailPosition(int pc)
    {
        if (((JsFormat.FunctionFlags)image.Functions[plan.UnitIndex].Flags & JsFormat.FunctionFlags.Strict) == 0)
        {
            return false;
        }

        foreach (var region in image.Regions)
        {
            if (region.FunctionIndex == (uint)plan.UnitIndex && pc >= (int)region.TryStart && pc < (int)region.TryEnd)
            {
                return false;
            }
        }

        var next = Next(pc);

        for (var hops = 0; hops < 16; hops++)
        {
            switch (At(next))
            {
                case JsOpcode.Return: return true;
                case JsOpcode.PopScope: next = Next(next); continue;
                case JsOpcode.Jump: next = Operand(next); continue;
                default: return false;
            }
        }

        return false;
    }
}
