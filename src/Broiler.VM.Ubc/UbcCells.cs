// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   14
// Annotated:        14/14
// Exempt:           63
// Human-reviewed:   0/14
// IP risk:          Low
// Security risk:    Critical
// Criteria:         2/2
// Resource impact:  0/10 max
// Unverified:       14
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Collections.Immutable;

namespace Broiler.VM.Ubc;

/// <summary>How a family's value lies in a cell: where its number and its tag are, and what the tags mean that an emitter reads.</summary>
/// <remarks>
/// A cell may hold a managed reference beside the two, and no form reads or writes that part of one: the collector moves
/// what it points at, and nothing tells it that emitted code is there. A tag up to <see cref="LastPlain"/> says the
/// cell's reference means nothing, whatever is in it.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=1289D1
// Broiler-Falsified-If: the number, the tag and the reference of a cell are not where it says, or a tag up to the last plain one comes with a reference that means something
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
}

/// <summary>What one step of a cell unit does.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BDD804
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

    /// <summary>Goes to the target if the left cell's tag being <see cref="UbcCellStep.Tag"/> is <see cref="UbcCellStep.Sense"/>.</summary>
    TagJump = 8,

    /// <summary>The destination becomes whether the left cell's tag being <see cref="UbcCellStep.Tag"/> is <see cref="UbcCellStep.Sense"/>.</summary>
    IsTag = 9,

    /// <summary>Goes to the target.</summary>
    Jump = 10,

    /// <summary>Calls the routine.</summary>
    Call = 11,

    /// <summary>Calls the routine if the left cell's tag is <see cref="UbcCellStep.Tag"/>.</summary>
    Guard = 12,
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

    /// <summary>The tag it writes or asks for.</summary>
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

    /// <summary>A number's bits.</summary>
    public ulong Bits;

    /// <summary>The routine's second argument.</summary>
    public long At;

    /// <summary>The routine's third argument.</summary>
    public long Operands;
}

/// <summary>A unit written over cells: its steps, and how many cells it uses.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=925A8B
// Broiler-Human:        PENDING
public sealed class UbcCellUnit(ImmutableArray<UbcCellStep> steps, int cells, int handsOver = -1)
{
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

    /// <summary>The first routine's address; the others follow in order.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=CBD4FC
    // Broiler-Human:        PENDING
    public const int FirstRoutine = 12;
}
