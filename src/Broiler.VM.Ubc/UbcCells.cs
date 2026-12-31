// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   81
// Annotated:        81/81
// Exempt:           147
// Human-reviewed:   0/81
// IP risk:          Low
// Security risk:    Critical
// Criteria:         6/6
// Resource impact:  0/10 max
// Unverified:       81
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Collections.Immutable;

namespace Broiler.VM.Ubc;

/// <summary>How a family's value lies in a cell: where its number and its tag are, and what the tags mean that an emitter reads.</summary>
/// <remarks>
/// A cell holds no managed reference: a value that is none of the plain ones is a word that names a block of the family's
/// memory or an entry of a table of it, so that a cell may be copied whole wherever it stands.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=1289D1
// Broiler-Falsified-If: the number and the tag of a cell are not where it says, or a cell copied whole means something else than the one it was copied from
// Broiler-Human:        PENDING
public sealed class UbcCellLayout
{
    /// <summary>The bytes of one cell.</summary>
    public required int Size { get; init; }

    /// <summary>The offset of the number, a double.</summary>
    public required int Number { get; init; }

    /// <summary>The offset of the tag, a byte.</summary>
    public required int Tag { get; init; }

    /// <summary>The tag of a number.</summary>
    public required byte NumberTag { get; init; }

    /// <summary>The tag of a truth value, whose number is one or zero.</summary>
    public required byte TruthTag { get; init; }

    /// <summary>The highest tag of a value that is no reference; every one below the truth value's is false.</summary>
    public required byte LastPlain { get; init; }

    /// <summary>The tag of a cell that holds no value yet.</summary>
    public required byte EmptyTag { get; init; }

    /// <summary>The tag an argument nobody passed has.</summary>
    public required byte MissingTag { get; init; }

    /// <summary>The highest tag of a receiver that a unit which asks for one of its own is given the shared one for.</summary>
    public required byte NoReceiverTag { get; init; }

    /// <summary>The tag of a value a constructor may answer, and of what it made.</summary>
    public required byte ObjectTag { get; init; }

    /// <summary>The tag of a value that names a block which can be entered. It and every higher one are of values that name a block, and a constructor may answer any of them.</summary>
    public required byte EnterTag { get; init; }

    /// <summary>The tag of a value that names a laid block (<see cref="UbcBlock.Plain"/>, <see cref="UbcBlock.Listed"/>).</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=30581B
    // Broiler-Human:        PENDING
    public required byte LaidTag { get; init; }

    /// <summary>The tag of a text, which a handle names.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=869F51
    // Broiler-Human:        PENDING
    public required byte TextTag { get; init; }

    /// <summary>What entering a unit costs beside the instruction that does it.</summary>
    public required int EnterCost { get; init; }

    /// <summary>What a construction costs beside the instruction that does it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0E822E
    // Broiler-Human:        PENDING
    public required int ConstructCost { get; init; }
}

/// <summary>What one step of a cell unit does.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AA48A3
// Broiler-Human:        PENDING
public enum UbcCellKind : byte
{
    /// <summary>Nothing but its fuel.</summary>
    None = 0,

    /// <summary>The destination becomes the plain value of tag <see cref="UbcCellStep.Tag"/> and number <see cref="UbcCellStep.Bits"/>.</summary>
    Plain = 1,

    /// <summary>The destination becomes a copy of the left cell: here if it is plain, else by the routine.</summary>
    Copy = 2,

    /// <summary>The destination becomes the operation on the two numbers, or the routine does it where either is none.</summary>
    Compute = 3,

    /// <summary>Goes to the target if the comparison of the two numbers is <see cref="UbcCellStep.Sense"/>; the routine answers where either is none.</summary>
    CompareJump = 4,

    /// <summary>The destination becomes the truth of the comparison.</summary>
    Compare = 5,

    /// <summary>Goes to the target if the truth of the left cell is <see cref="UbcCellStep.Sense"/>; the routine answers for a reference.</summary>
    TestJump = 6,

    /// <summary>The destination becomes whether the truth of the left cell is <see cref="UbcCellStep.Sense"/>.</summary>
    Test = 7,

    /// <summary>
    /// Goes to the target if the left cell's tag being <see cref="UbcCellStep.Tag"/> is <see cref="UbcCellStep.Sense"/>. With <see cref="UbcCellOperation.Equal"/> its number has to be
    /// <see cref="UbcCellStep.Bits"/> as well, which are those of zero or one.
    /// </summary>
    TagJump = 8,

    /// <summary>The destination becomes whether the left cell's tag being <see cref="UbcCellStep.Tag"/> is <see cref="UbcCellStep.Sense"/>, with the number as in <see cref="TagJump"/>.</summary>
    IsTag = 9,

    /// <summary>Goes to the target.</summary>
    Jump = 10,

    /// <summary>Calls the routine.</summary>
    Call = 11,

    /// <summary>Calls the routine if the left cell's tag is <see cref="UbcCellStep.Tag"/>.</summary>
    Guard = 12,

    /// <summary>The destination becomes a copy of the first of <see cref="UbcCellStep.Places"/>.</summary>
    Fetch = 13,

    /// <summary>
    /// The destination becomes slot <see cref="UbcCellStep.Slot"/> of the record <see cref="UbcCellStep.Links"/> out from the frame's own; the routine
    /// answers where there is no such record or slot, or where the slot is empty.
    /// </summary>
    Reach = 14,

    /// <summary>
    /// The slot becomes a copy of the first place; the routine answers where there is no such record or slot, and if <see cref="UbcCellStep.Sense"/> where the slot
    /// is empty.
    /// </summary>
    Put = 15,

    /// <summary>
    /// Enters the unit the left cell names with the first place as its receiver and the others as its arguments, and the destination becomes what it answers.
    /// The routine does it where the cell names no block that can be entered here.
    /// </summary>
    Enter = 16,

    /// <summary>Leaves the frame, answering the first place.</summary>
    Leave = 17,

    /// <summary>
    /// The destination becomes the field of the block the first place names that the unit's site <see cref="UbcCellStep.Slot"/> remembers; the routine answers where the block's
    /// layout is not one the site knows, and has it remember.
    /// </summary>
    Field = 18,

    /// <summary>The field becomes a copy of the second place, and is added if the site says so. The routine does it where the site does not know.</summary>
    SetField = 19,

    /// <summary>
    /// The destination becomes the element of the block the first place names that the number in the second is the index of; the routine answers where there is no such block, index or
    /// element.
    /// </summary>
    Element = 20,

    /// <summary>
    /// The element becomes a copy of the third place. One behind the last is added where the unit's site <see cref="UbcCellStep.Slot"/> knows the layout and the epoch; the routine does
    /// it everywhere else.
    /// </summary>
    SetElement = 21,

    /// <summary>The destination becomes a new plain block of the layout the unit's site <see cref="UbcCellStep.Slot"/> has, all its fields empty; the routine makes one where it has none.</summary>
    Make = 22,

    /// <summary>The destination becomes a new listed block of the site's layout whose elements are the places; the routine makes one where it has none.</summary>
    MakeListed = 23,

    /// <summary>
    /// Enters the unit the left cell names with a new plain block as its receiver and the places as its arguments, if the site knows the one and has the layout of the other. The destination
    /// becomes what it answers, or the block where that is none of the values a constructor may answer.
    /// </summary>
    Construct = 24,

    /// <summary>
    /// Goes to the target if the left cell's being one of the two values that are none is <see cref="UbcCellStep.Sense"/>; the routine answers for a reference that is no block.
    /// </summary>
    NoneJump = 25,

    /// <summary>The destination becomes whether the left cell's being one of the two values that are none is <see cref="UbcCellStep.Sense"/>.</summary>
    IsNone = 26,

    /// <summary>
    /// The destination becomes a new block that is entered through the row at the word of the unit's site, stands in the frame's record, and is of the frame's domain; if
    /// <see cref="UbcCellStep.Sense"/> its own receiver is the frame's, which only a frame has that nothing is kept beside and that made nothing. The routine makes one everywhere else.
    /// </summary>
    MakeEntered = 27,

    /// <summary>
    /// The destination becomes the truth the unit's site <see cref="UbcCellStep.Slot"/> has for the layout of the block the first place names beside the block that can be entered the second does,
    /// or false where the first names no block at all and the site has that second one. The routine answers everywhere else, and has the site remember.
    /// </summary>
    Descends = 28,

    /// <summary>
    /// The destination becomes the cell the family keeps for the tag of the left one, behind those of <see cref="UbcShared.OnesAt"/>. The routine answers where there is none, and may leave one there.
    /// </summary>
    ByTag = 29,

    /// <summary>The destination becomes how many arguments the frame was passed, while the left cell has the step's tag. The routine answers everywhere else.</summary>
    Count = 30,

    /// <summary>
    /// The destination becomes the argument the first place is the number of, while the left cell has the step's tag: one of the <see cref="UbcCellStep.Links"/> the unit keeps from its cell
    /// <see cref="UbcCellStep.Slot"/> on, if so many were passed. The routine answers everywhere else.
    /// </summary>
    Argument = 31,

    /// <summary>
    /// As <see cref="Enter"/>, where the left cell is the family's function that calls its own receiver with what is in a list (<see cref="UbcCellAct.HandOn"/>), and while the right cell has the
    /// step's tag: enters the unit of the block the first place names with the second as its receiver and with the arguments the frame was passed itself, which are the <see cref="UbcCellStep.Links"/>
    /// from the cell <see cref="UbcCellStep.Slot"/> on. The routine enters or calls everywhere else.
    /// </summary>
    HandOn = 32,
}

/// <summary>Something a step takes that is not always a cell.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=51EA9F
// Broiler-Human:        PENDING
public readonly record struct UbcCellPlace(int Cell, byte Tag = 0, ulong Bits = 0)
{
    /// <summary>For <see cref="Cell"/>: the plain value of the place's tag and number.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6E6D06
    // Broiler-Human:        PENDING
    public const int Plain = -1;

    /// <summary>For <see cref="Cell"/>: a cell the program holds, by the index in <see cref="Bits"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=79CD01
    // Broiler-Human:        PENDING
    public const int Held = -2;

    /// <summary>For <see cref="Cell"/>: the frame's receiver.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=92FBCB
    // Broiler-Human:        PENDING
    public const int Receiver = -3;

    /// <summary>For <see cref="Cell"/>: the receiver every frame shares.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B3E3DA
    // Broiler-Human:        PENDING
    public const int Shared = -4;
}

/// <summary>An operation on two numbers. Those on words take each number as a language's thirty-two bits of it.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=931829
// Broiler-Human:        PENDING
public enum UbcCellOperation : byte
{
    /// <summary>No operation.</summary>
    None = 0,

    /// <summary>The sum.</summary>
    Add,

    /// <summary>The difference.</summary>
    Subtract,

    /// <summary>The product.</summary>
    Multiply,

    /// <summary>The quotient.</summary>
    Divide,

    /// <summary>The remainder of two whole numbers that are positive; the routine's for any others.</summary>
    Remainder,

    /// <summary>The left number with its sign changed.</summary>
    Negate,

    /// <summary>The left number.</summary>
    Keep,

    /// <summary>Bitwise or.</summary>
    Or,

    /// <summary>Bitwise and.</summary>
    And,

    /// <summary>Bitwise exclusive or.</summary>
    Xor,

    /// <summary>Left shift, the count masked to five bits.</summary>
    ShiftLeft,

    /// <summary>Arithmetic right shift.</summary>
    ShiftRight,

    /// <summary>Logical right shift, whose answer is unsigned.</summary>
    ShiftRightUnsigned,

    /// <summary>Whether left is less than right.</summary>
    Less,

    /// <summary>Whether left is less than right or equal.</summary>
    LessOrEqual,

    /// <summary>Whether left is greater than right.</summary>
    Greater,

    /// <summary>Whether left is greater than right or equal.</summary>
    GreaterOrEqual,

    /// <summary>Whether the two are equal.</summary>
    Equal,

    /// <summary>Whether they are not.</summary>
    NotEqual,
}

/// <summary>One step of a unit written over cells.</summary>
/// <remarks>
/// <para>
/// <b>A routine is one compiled function of the family's, by its number</b>, called as
/// <c>nint routine(long fuel, long at, long operands, nint after)</c> with the two words the step gives and the address of
/// the step after it. It answers one to go on there, two to go to the step's target, zero to leave, and any other word as the
/// address to go on at.
/// </para>
/// <para>
/// <b>Fuel.</b> A step carries the instructions it stands for. What has run up is handed to every routine that is called, and
/// to the settling one before a jump backwards when it has passed a threshold.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1B8D72
// Broiler-Human:        PENDING
public struct UbcCellStep
{
    /// <summary>The operand that is <see cref="Bits"/> and no cell.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C7BEBD
    // Broiler-Human:        PENDING
    public const int Immediate = -1;

    /// <summary>What the step does.</summary>
    public UbcCellKind Kind;

    /// <summary>The operation, for a step that computes or compares.</summary>
    public UbcCellOperation Operation;

    /// <summary>The tag it writes or asks for. For a comparison of two cells, one if nothing is converted for it, so that two values of different tags are never the same.</summary>
    public byte Tag;

    /// <summary>Which answer it goes to the target on, or writes as true.</summary>
    public bool Sense;

    /// <summary>Whether execution may arrive here from anywhere but the step before it and a jump of the unit's own.</summary>
    public bool Enters;

    /// <summary>Whether the routine is given the address of the step after it, because it may go on there much later.</summary>
    public bool Continues;

    /// <summary>Whether the step never goes on to the one after it.</summary>
    public bool Ends;

    /// <summary>For <see cref="Destination"/>: any cell at all may have been written when the routine comes back.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2C7FF4
    // Broiler-Human:        PENDING
    public const int Any = -2;

    /// <summary>The cell written, <see cref="Any"/>, or minus one for none.</summary>
    public int Destination;

    /// <summary>The left cell, or <see cref="Immediate"/>.</summary>
    public int Left;

    /// <summary>The right cell, or <see cref="Immediate"/>. No step has two immediate operands.</summary>
    public int Right;

    /// <summary>The step it may go to, or minus one.</summary>
    public int Target;

    /// <summary>The routine.</summary>
    public int Routine;

    /// <summary>The instructions it stands for.</summary>
    public int Fuel;

    /// <summary>More of them, counted once the step has gone on, whichever way: a routine that throws has not run them.</summary>
    public int Then;

    /// <summary>
    /// How many of the unit's first cells, plus one, may be read once the step has gone on, whichever way, without being written before: those operands are in that wait beneath what it takes. Zero
    /// where nobody says, and then any may.
    /// </summary>
    public int Waiting;

    /// <summary>A number's bits.</summary>
    public ulong Bits;

    /// <summary>The routine's second argument.</summary>
    public long At;

    /// <summary>The routine's third argument.</summary>
    public long Operands;

    /// <summary>How many records out from the frame's own, or how many arguments the unit keeps.</summary>
    public int Links;

    /// <summary>The slot of the record, the unit's site, or the first cell of the arguments it keeps.</summary>
    public int Slot;

    /// <summary>What the call may be, and what it costs then beside its instruction.</summary>
    public UbcCellAct Act;

    /// <inheritdoc cref="Act"/>
    public int Cost;

    /// <summary>What a step takes that has more than two operands, or one that is not always a cell.</summary>
    public UbcCellPlace[]? Places;
}

/// <summary>What stands in front of a unit that can be entered from emitted code.</summary>
/// <remarks>
/// The arguments passed are in the unit's cells from <see cref="First"/> on, and how many there are is in the frame. Nothing else of the frame's
/// cells has been written, so that all of them are emptied here: whatever reads a frame finds a value or none. A unit that keeps its arguments has
/// them behind all its other cells, and nothing writes there again.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=AA2738
// Broiler-Falsified-If: a cell of the frame is read before anything was written to it
// Broiler-Human:        PENDING
public sealed class UbcCellFront
{
    /// <summary>The step the unit begins at.</summary>
    public required int Step { get; init; }

    /// <summary>The cell of the first argument.</summary>
    public required int First { get; init; }

    /// <summary>How many arguments the unit names.</summary>
    public required int Parameters { get; init; }

    /// <summary>How many arguments the unit keeps as they were passed, the missing value for those that were not, or zero where the cells they were passed in are its variables.</summary>
    public required int Kept { get; init; }

    /// <summary>For a unit that keeps its arguments and has no record: the cell of the first variable one is copied to.</summary>
    public required int Into { get; init; }

    /// <summary>How many slots the record has that the unit begins with, the arguments in the first of them, or minus one for a unit without one.</summary>
    public required int Record { get; init; }

    /// <summary>The routine that makes the record where emitted code cannot.</summary>
    public required int RecordRoutine { get; init; }

    /// <summary>Whether the receiver is the block's own and not the one passed.</summary>
    public required bool OwnReceiver { get; init; }

    /// <summary>The routine a receiver goes to that is plain, or minus one where any is taken as it is. One that is none at all becomes the shared one.</summary>
    public required int ReceiverRoutine { get; init; }

    /// <summary>The routine that is told of more arguments than the unit names, or than it keeps, or minus one.</summary>
    public required int ExcessRoutine { get; init; }
}

/// <summary>A unit written over cells: its steps, and how many cells it uses.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A6A2FD
// Broiler-Human:        PENDING
public sealed class UbcCellUnit(ImmutableArray<UbcCellStep> steps, int cells, int handsOver = -1, UbcCellFront? front = null, int operands = 0)
{
    /// <summary>How many of the first cells hold operands and nothing else, so that <see cref="UbcCellStep.Waiting"/> says which of them are read again.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D0ACBF
    // Broiler-Human:        PENDING
    public int Operands { get; } = operands;

    /// <summary>What stands in front of the unit, or null for one emitted code does not enter.</summary>
    public UbcCellFront? Front { get; } = front;

    /// <summary>
    /// The code offset of the instruction at which the unit's own code hands over to its cells, or minus one for a unit that is cells
    /// and nothing else. The unit's instructions are written up to it, and an arrival at it is the routine the family has for it.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9C91AD
    // Broiler-Human:        PENDING
    public int HandsOver { get; } = handsOver;

    /// <summary>Whether the unit's instructions are written too, because something begins there and may come here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=27D659
    // Broiler-Human:        PENDING
    public bool Beside => HandsOver >= 0;

    /// <summary>The steps. A target is an index into them.</summary>
    public ImmutableArray<UbcCellStep> Steps { get; } = steps;

    /// <summary>One more than the highest cell any step names.</summary>
    public int Cells { get; } = cells;
}

/// <summary>
/// What a family's state for a program also is when the family writes units over cells: a native form emits those steps
/// for a unit, and nothing for its instructions.
/// </summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7BB868
// Broiler-Human:        PENDING
public interface IUbcCellSource
{
    /// <summary>How the family's cells lie.</summary>
    UbcCellLayout CellShape { get; }

    /// <summary>How many routines the steps may name.</summary>
    int Routines { get; }

    /// <summary>The routine that charges what has run up and answers one, or leaves.</summary>
    int SettleRoutine { get; }

    /// <summary>The routine that charges the same where a frame nobody entered is left.</summary>
    int ExitRoutine { get; }

    /// <summary>The routine that is told that a frame something is kept beside was left, and answers where it goes on.</summary>
    int BesideRoutine { get; }

    /// <summary>
    /// The unit over cells, or null for one a native form is to write from its instructions. It is a function of the
    /// program alone, because the emission is.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=399B97
    // Broiler-Human:        PENDING
    UbcCellUnit? Unit(int unit);

    /// <summary>A number of steps the program's units do not pass together, known before any of them is written: what an emitter charges by.</summary>
    ulong MostSteps { get; }
}

/// <summary>What the code of a cell unit is handed: a pinned array the family fills and keeps.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C2797D
// Broiler-Falsified-If: an index is another's
// Broiler-Human:        PENDING
public static class UbcCellContext
{
    /// <summary>The address of the routine that enters a program's code, which <see cref="IUbcUnitRunner.CellAddress"/> answers for unit minus one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=365520
    // Broiler-Human:        PENDING
    public const int Entry = 0;

    /// <summary>The address of the first cell, read again wherever a routine answered an address.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=986A59
    // Broiler-Human:        PENDING
    public const int Cells = 1;

    /// <summary>The address of what every frame of the instance shares, laid out by <see cref="UbcShared"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5613F0
    // Broiler-Human:        PENDING
    public const int Shared = 12;

    /// <summary>The first routine's address; the others follow in order.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9167A6
    // Broiler-Human:        PENDING
    public const int FirstRoutine = 13;
}

/// <summary>How a block of a family's memory lies, and what names it.</summary>
/// <remarks>
/// <para>
/// <b>A reference is an address and a generation</b>: the address, which is a multiple of sixteen and below two to the forty-eighth, shifted left by
/// <see cref="AddressShift"/> less four, and the generation below it. The block's own is in its first word, and every use compares the two. A block that is
/// given back gets another, and one whose generations are used up is never given out again, so that no reference to what a block was ever names what it became.
/// </para>
/// <para><b>Forty-eight bits and not forty-seven</b>, because that is what Linux gives a process on arm64. An x86-64 one is never given an address in the upper half of them.</para>
/// <para><b>A block never moves</b>, and its memory is the instance's until the instance ends.</para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=2D4C45
// Broiler-Falsified-If: a reference is made of an address that is no multiple of sixteen or does not fit, or a stale one compares equal to a block's generation
// Broiler-Human:        PENDING
public static class UbcBlock
{
    /// <summary>How far down a reference its address is, once the address is shifted right by four.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DEDEF2
    // Broiler-Human:        PENDING
    public const int AddressShift = 20;

    /// <summary>The bits of a generation, and the highest there is.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BB26BC
    // Broiler-Human:        PENDING
    public const uint Generations = (1U << AddressShift) - 1;

    /// <summary>The offsets every block has: its generation and what it is.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=143962
    // Broiler-Human:        PENDING
    public const int Generation = 0, Kind = 4;

    /// <summary>The kinds emitted code makes: nothing's, and a record.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C466AA
    // Broiler-Human:        PENDING
    public const int Free = 0, Record = 1;

    /// <summary>A free block's: the one after it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6A1E2A
    // Broiler-Human:        PENDING
    public const int NextFree = 8;

    /// <summary>A record's: the record outside it, how many slots it has with four bytes that are zero after them, and the slots.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=10BD8A
    // Broiler-Human:        PENDING
    public const int Outer = 8, Count = 16, Slots = 32;

    /// <summary>
    /// A block's that can be entered: its unit's row, the record around it, the domain it can be entered in with four bytes the frame is given after it, and
    /// the receiver of its own.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D3A1BE
    // Broiler-Human:        PENDING
    public const int Row = 8, Around = 16, Domain = 24, Own = 32;

    /// <summary>The kind of such a block, and the bytes of one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2D39D2
    // Broiler-Human:        PENDING
    public const int Entered = 2, EnteredBytes = 48;

    /// <summary>The kinds of a block that is laid out: one with fields, one with elements too, and one whose elements are numbers in memory the family keeps.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DB164D
    // Broiler-Human:        PENDING
    public const int Plain = 3, Listed = 4, Raw = 6;

    /// <summary>
    /// A laid block's: the number of its layout with four bytes that are the family's after it, the address of its first field, how many fields emitted code may
    /// let it come to have, and how many there is space for, which is the family's.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3FC719
    // Broiler-Human:        PENDING
    public const int Form = 8, LaidOwn = 12, Fields = 16, FieldRoom = 24, FieldSpace = 28;

    /// <summary>
    /// A listed block's: the address of its first element, how many there are, the length it has, how many elements emitted code may let it come to have, and how many
    /// there is space for, which is the family's.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=08EF01
    // Broiler-Human:        PENDING
    public const int Elements = 32, Filled = 40, Length = 44, ElementRoom = 48, ElementSpace = 52;

    /// <summary>A raw block's, where a listed one has <see cref="ElementSpace"/>: what its elements are, a <see cref="UbcRaw"/>. The rest lies as a listed block's does.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C0BDD7
    // Broiler-Human:        PENDING
    public const int ElementKind = 52;

    /// <summary>The bytes before the cells a plain and a listed block carry within themselves.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E67C38
    // Broiler-Human:        PENDING
    public const int PlainHead = 32, ListedHead = 64;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5F0B21
    // Broiler-Human:        PENDING
    private static readonly int[] sizes = [48, 64, 80, 96, 128, 160, 192, 256, 384, 512, 768, 1024, 1536, 2048, 4096, 8192, 16384, 32768, 65536, 1 << 17, 1 << 18, 1 << 19, 1 << 20, 1 << 21,
        1 << 22, 1 << 23, 1 << 24, 1 << 25, 1 << 26, 1 << 27, 1 << 28, 1 << 29, 1 << 30];

    /// <summary>The sizes blocks have. A list of free ones is kept for each.</summary>
    public static System.ReadOnlySpan<int> Sizes => sizes;

    /// <summary>The index of the smallest size that holds <paramref name="bytes"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2D5B83
    // Broiler-Falsified-If: the size it names is smaller than what was asked for
    // Broiler-Human:        PENDING
    public static int SizeOf(int bytes)
    {
        if (bytes <= sizes[0])
        {
            return 0;
        }

        var at = 1;

        while (at < sizes.Length && sizes[at] < bytes)
        {
            at++;
        }

        return at < sizes.Length ? at : throw new System.ArgumentOutOfRangeException(nameof(bytes));
    }
}

/// <summary>What a raw block's elements are: numbers of the machine, lowest byte first.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9B818A
// Broiler-Human:        PENDING
public enum UbcRaw
{
    /// <summary>Something only the family's routine reads and writes.</summary>
    Other = 0,

    /// <summary>Eight bits without a sign.</summary>
    Byte = 1,

    /// <summary>Eight bits without a sign, a number beyond them written as the nearest of them.</summary>
    ClampedByte = 2,

    /// <summary>Eight bits with a sign.</summary>
    SignedByte = 3,

    /// <summary>Sixteen bits without a sign.</summary>
    Half = 4,

    /// <summary>Sixteen bits with a sign.</summary>
    SignedHalf = 5,

    /// <summary>Thirty-two bits without a sign.</summary>
    Word = 6,

    /// <summary>Thirty-two bits with a sign.</summary>
    SignedWord = 7,

    /// <summary>A binary number of thirty-two bits.</summary>
    Single = 8,

    /// <summary>A binary number of sixty-four bits.</summary>
    Double = 9,
}

/// <summary>What one instruction remembers of the blocks it met: a piece of a unit's memory the family fills and emitted code reads.</summary>
/// <remarks>
/// <para>
/// <b>A site knows two layouts</b>, and for each where the field is. How it says so is by its sign: zero or more is the offset of a field of the block's own; <see cref="Away"/>, that it is the
/// cell at the site's word; <see cref="Long"/>, that the answer is the block's length, which costs the site's word; and anything else, for a write, that the field is added at the offset in its low bits and the block has the
/// layout in the site's word afterwards.
/// </para>
/// <para>
/// <b>What is not the block's own is so for an epoch</b>, a number the family keeps and moves whenever something a site may have looked past has changed.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=FADFAE
// Broiler-Falsified-If: two of the offsets overlap, or one lies past the site
// Broiler-Human:        PENDING
public static class UbcSite
{
    /// <summary>The offsets of one of the two: the layout, how the field is found, the word, and the epoch.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4E527E
    // Broiler-Human:        PENDING
    public const int Form = 0, How = 4, Word = 8, Epoch = 16;

    /// <summary>
    /// A site's that makes blocks: the layout is that of the first, <see cref="How"/> is how many fields there is space for, and the word is the domain it is for, or the reference
    /// a construction enters through. These two are the offset of the list free blocks of their size are on, from the start of what frames share, and that size.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F85784
    // Broiler-Human:        PENDING
    public const int List = 52, Size = 56;

    /// <summary>The bytes from the first to the second, and of a site. The four at forty-eight are the family's.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=74410D
    // Broiler-Human:        PENDING
    public const int Way = 24, Bytes = 64;

    /// <summary>What a site that knows nothing has for a layout: no block has it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4FEACF
    // Broiler-Human:        PENDING
    public const int Nothing = -1;

    /// <summary>
    /// What a site has for a layout that is about values which name no laid block: every text of the domain in <see cref="Word"/>, or the one value whose word that is, by a handle or by a
    /// block that can be entered. <see cref="How"/> is the offset of a note (<see cref="UbcShared.NotesAt"/>), or <see cref="Long"/> for a text's length.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=849853
    // Broiler-Human:        PENDING
    public const int Text = -2, Handled = -3, Entered = -4;

    /// <summary>What a site has for a layout that is about every value which names no block, beside the block in <see cref="Word"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=74B00E
    // Broiler-Human:        PENDING
    public const int Blockless = -5;

    /// <summary>A site's that is about pairs of blocks: the domain what it has is for.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=53AC96
    // Broiler-Human:        PENDING
    public const int Whose = 52;

    /// <summary>For <see cref="How"/>: the cell at the word, and the block's length.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=711FF0
    // Broiler-Human:        PENDING
    public const int Away = -1, Long = -2;

    /// <summary>For <see cref="How"/>: the bit beside the offset of a field that is added.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C5829F
    // Broiler-Human:        PENDING
    public const int Added = int.MinValue;
}

/// <summary>Where the instructions of an instance have further ways than the two of their sites: a table the family fills and emitted code asks where a site has nothing on what it met.</summary>
/// <remarks>
/// <b>An entry is a way of a site and lies as one</b> (<see cref="UbcSite"/>), with the address of the site behind it, and says the same by the same rules. There is one place for it, which the site and
/// what the way is about say, so that asking is one comparison more.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BD56D9
// Broiler-Human:        PENDING
public static class UbcWays
{
    /// <summary>The offset of the site's address in an entry, and the bytes of one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=77C796
    // Broiler-Human:        PENDING
    public const int Site = UbcSite.Way, Bytes = 32;

    /// <summary>How many entries there are, a power of two, and what the number of what a way is about is multiplied by.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=44A93B
    // Broiler-Human:        PENDING
    public const int Count = 1 << 11, Spread = 40503;

    /// <summary>The offset of the entry for a site and what its way is about: the number of a layout, or <see cref="NumberOf"/> a word.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4FDC15
    // Broiler-Human:        PENDING
    public static int At(ulong site, uint number) => (int)(((uint)site + (number * Spread)) & ((Count - 1) * Bytes));

    /// <summary>What stands for the word of a single value.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=46F0EA
    // Broiler-Human:        PENDING
    public static uint NumberOf(ulong word) => (uint)(word ^ (word >> UbcBlock.AddressShift));
}

/// <summary>
/// What emitted code does itself where a call is of a function the family knows: the one whose word the table at <see cref="UbcShared.ActsAt"/> has for it. The operands behind the callee
/// are the receiver and the arguments; the family's routine is asked for any it is not written for.
/// </summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7180E7
// Broiler-Human:        PENDING
public enum UbcCellAct : byte
{
    /// <summary>Nothing: the call is entered or asked of the routine.</summary>
    None = 0,

    /// <summary>The largest whole number that is not above the argument.</summary>
    Floor,

    /// <summary>The smallest that is not below it.</summary>
    Ceiling,

    /// <summary>The argument without its fraction.</summary>
    Truncate,

    /// <summary>The nearest whole number, the higher of two; with the argument's sign.</summary>
    Round,

    /// <summary>The square root.</summary>
    Root,

    /// <summary>The argument without its sign.</summary>
    Magnitude,

    /// <summary>The greater of two arguments, and zero above its negative.</summary>
    Greater,

    /// <summary>The lesser.</summary>
    Lesser,

    /// <summary>The unit of the text at the argument, as a number.</summary>
    UnitAt,

    /// <summary>The same as a text of one unit, from the cells at <see cref="UbcShared.OnesAt"/>.</summary>
    TextAt,

    /// <summary>The text of the one unit the argument is.</summary>
    TextOf,

    /// <summary>Puts the argument behind the last element of a listed block, and answers how many there are.</summary>
    Push,

    /// <summary>Takes the last away, and answers with it.</summary>
    Pop,

    /// <summary>Calls its receiver, with its first argument as that one's receiver and the others as its arguments. The frame it is entered in holds the depth of both calls.</summary>
    Forward,

    /// <summary>The same with the elements of its second argument. Emitted code does it only by a step of its own, <see cref="UbcCellKind.HandOn"/>.</summary>
    HandOn,

    /// <summary>How many there are of these.</summary>
    Count,
}

/// <summary>What emitted code may know of a value that a handle names.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2923E0
// Broiler-Human:        PENDING
public static class UbcHeld
{
    /// <summary>For a text, the address of its units, sixteen bits each, or zero while they lie where no address holds; and how many there are.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B8A166
    // Broiler-Human:        PENDING
    public const int Units = 0, Length = 8;

    /// <summary>The bytes of one. Those from twelve to sixteen are the family's.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9BDBD3
    // Broiler-Human:        PENDING
    public const int Bytes = 16;
}

/// <summary>What is known of a unit wherever it is entered from: a row of a table the family keeps for each program.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FF9961
// Broiler-Human:        PENDING
public static class UbcUnitRow
{
    /// <summary>The address of the unit's front, that of the cells the program holds, and the offset of the first argument from the frame's first cell.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=1612AD
    // Broiler-Human:        PENDING
    public const int Code = 0, Held = 8, First = 16;

    /// <summary>The address of the unit's sites.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D3E44A
    // Broiler-Human:        PENDING
    public const int Sites = 32;

    /// <summary>The bytes of a row. Those from twenty-four to thirty-two are the family's.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F09502
    // Broiler-Human:        PENDING
    public const int Bytes = 48;
}

/// <summary>What lies below a frame's first cell. The frame of a unit it enters begins behind its last.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=278412
// Broiler-Human:        PENDING
public static class UbcCellFrame
{
    /// <summary>Where the frame returns to, the first cell of the frame that entered it, the record it stands in and the block it was entered through.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3A4D3C
    // Broiler-Human:        PENDING
    public const int Back = -8, Before = -16, Scope = -24, Block = -32;

    /// <summary>The receiver's cell, and that of what a constructor made.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E74C82
    // Broiler-Human:        PENDING
    public const int Receiver = -48, Made = -64;

    /// <summary>The unit's row, how many arguments were passed, and the low half of the entering step's second word.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=00E2F3
    // Broiler-Human:        PENDING
    public const int Row = -72, Passed = -76, From = -80;

    /// <summary>What a family keeps beside a frame, zero for nothing; how many records it stands in; and the four bytes of the block's behind its domain.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C9BB94
    // Broiler-Human:        PENDING
    public const int Beside = -84, Records = -88, Origin = -92;

    /// <summary>How many levels of call depth the frame holds: one, unless what called it was itself called by the caller.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AC6895
    // Broiler-Human:        PENDING
    public const int Levels = -96;

    /// <summary>The bytes below the first cell.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=CE75F7
    // Broiler-Human:        PENDING
    public const int Bytes = 96;
}

/// <summary>What all frames of an instance share.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=97B3BE
// Broiler-Human:        PENDING
public static class UbcShared
{
    /// <summary>How many frames may still be entered, what entering has cost that nobody was charged for yet, and the bytes of the blocks given out.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E1C0B0
    // Broiler-Human:        PENDING
    public const int Depth = 0, Owed = 8, Given = 16;

    /// <summary>The highest address a frame may begin at, the domain emitted code runs in, and where <see cref="UbcCellStub.Resume"/> goes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=139180
    // Broiler-Human:        PENDING
    public const int StackLimit = 24, Domain = 32, Back = 40;

    /// <summary>The cell a frame's answer waits in, and the shared receiver.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=606749
    // Broiler-Human:        PENDING
    public const int Answer = 48, Receiver = 64;

    /// <summary>Eight bytes whose lowest is the tag of a number: the upper half of a cell with one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AAF9EE
    // Broiler-Human:        PENDING
    public const int NumberTag = 80;

    /// <summary>The address of the epoch.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A68C2A
    // Broiler-Human:        PENDING
    public const int EpochAt = 88;

    /// <summary>The address of the table sites have further ways in (<see cref="UbcWays"/>), or zero while there is none.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=17AD0C
    // Broiler-Human:        PENDING
    public const int WaysAt = 128;

    /// <summary>The first free block of each size.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A04F5F
    // Broiler-Human:        PENDING
    public const int Lists = 136;

    /// <summary>The addresses of what is known of each handle (<see cref="UbcHeld"/>), by the low half of its word, and of the cells sites have notes in.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=AA8954
    // Broiler-Human:        PENDING
    public const int HeldAt = 96, NotesAt = 104;

    /// <summary>
    /// The addresses of the words of the functions this domain has for each <see cref="UbcCellAct"/>, and of a cell for each text of one unit below <see cref="Ones"/>, with one for each tag behind them.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3DA400
    // Broiler-Human:        PENDING
    public const int ActsAt = 112, OnesAt = 120;

    /// <summary>How many texts of one unit have a cell, and how many tags.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=719596
    // Broiler-Human:        PENDING
    public const int Ones = 256, Tags = 16;

    /// <summary>The bytes of all of it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=523858
    // Broiler-Human:        PENDING
    public static int Bytes => Lists + (8 * UbcBlock.Sizes.Length);
}

/// <summary>The addresses of a program's code that are no unit's: what <see cref="IUbcUnitRunner.CellAddress"/> answers for unit minus one.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=88417A
// Broiler-Human:        PENDING
public enum UbcCellStub
{
    /// <summary>The routine that enters the code.</summary>
    Entry = 0,

    /// <summary>Where a frame nobody entered returns to: its answer is kept and the run ends.</summary>
    Exit = 1,

    /// <summary>Where a frame returns to that something is kept beside: a routine is told, and answers where the frame goes on.</summary>
    Beside = 2,

    /// <summary>Goes to <see cref="UbcShared.Back"/> with the shared answer, as a frame that is left does.</summary>
    Resume = 3,

    /// <summary>Makes the block the site in the first scratch register says. It is called by emitted code and by nobody else.</summary>
    Make = 4,

    /// <summary>Reads an element of a raw block. It is called by emitted code and by nobody else, as the next is.</summary>
    ReadRaw = 5,

    /// <summary>Writes one.</summary>
    WriteRaw = 6,
}
