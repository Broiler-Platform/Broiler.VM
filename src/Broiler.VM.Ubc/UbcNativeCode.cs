// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   17
// Annotated:        17/17
// Exempt:           23
// Human-reviewed:   0/17
// IP risk:          Low
// Security risk:    Critical
// Criteria:         17/17
// Resource impact:  3/10 max
// Unverified:       17
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Ubc;

/// <summary>
/// One operation as a native form sees it: its frames, their words, and what emitted code asks of managed
/// code - settle the fuel it has run up, do the one thing a member names, or execute a span of instructions.
/// </summary>
/// <remarks>
/// <b>Everything a native form does not emit inline is this loop's own execution of that instruction</b>,
/// so the two forms cannot disagree about a call, a trap, an unwinding, a suspension or a handler's
/// answer: there is one implementation of each.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D26131
// Broiler-Falsified-If: Execute gives an instruction another effect than the loop gives it
// Broiler-Human:        PENDING
public abstract class UbcMachine
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B0B634
    // Broiler-Human:        PENDING
    protected UbcMachine()
    {
    }

    /// <summary>The program of the frame on top.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=41E47A
    // Broiler-Human:        PENDING
    public abstract UbcVerifiedProgram Program { get; }

    /// <summary>The unit of the frame on top.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7C5511
    // Broiler-Human:        PENDING
    public abstract int Unit { get; }

    /// <summary>The instruction the frame on top continues at.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=50DC42
    // Broiler-Human:        PENDING
    public abstract int Index { get; }

    /// <summary>How many frames stand. Emitted code pushes and pops frames of its own, and its runner says so here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=405065
    // Broiler-Human:        PENDING
    public abstract int Depth { get; set; }

    /// <summary>The word plane, pinned for a native form; replaced when it grows.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6A254E
    // Broiler-Human:        PENDING
    public abstract ulong[] Words { get; }

    /// <summary>The index in <see cref="Words"/> of the first word local of the frame on top.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C44351
    // Broiler-Human:        PENDING
    public abstract int WordBase { get; }

    /// <summary>The frames, bottom first, pinned for a native form; replaced when they grow.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=4CD34D
    // Broiler-Falsified-If: emitted code is handed the frames where the collector may move them
    // Broiler-Human:        PENDING
    public abstract UbcFrameRecord[] Frames { get; }

    /// <summary>
    /// How many frames, counted from the bottom, <c>CallDepth</c> stands charged for: a frame no higher than this
    /// may be pushed without asking.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A743A4
    // Broiler-Falsified-If: a frame below it was refused, or never charged
    // Broiler-Human:        PENDING
    public abstract int PaidDepth { get; }

    /// <summary>The pinned array region <paramref name="region"/> of the family is held in now, or null.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=8899CC
    // Broiler-Falsified-If: the array is not the one the family's handlers use at that moment
    // Broiler-Human:        PENDING
    public abstract System.Array? Region(byte region);

    /// <summary>
    /// Executes from the instruction at <paramref name="index"/> of the frame on top, charging each before it,
    /// for as long as execution stays in that frame and between <paramref name="from"/> and
    /// <paramref name="to"/>, and answers whether the operation goes on; if it does, <see cref="Program"/>,
    /// <see cref="Unit"/> and <see cref="Index"/> say where. At least one instruction is executed.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7D1268
    // Broiler-Falsified-If: an instruction is executed that is outside the span and is not the first, or the operation goes on after the loop ended it
    // Broiler-Human:        PENDING
    public abstract bool Execute(int index, int from, int to);

    /// <summary>
    /// Charges <paramref name="fuel"/> for instructions already executed, <paramref name="frames"/> of it for frames
    /// and not for instructions, and answers whether the operation goes on.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=82360B
    // Broiler-Falsified-If: a refused charge or a false poll lets the operation go on
    // Broiler-Human:        PENDING
    public abstract bool Settle(ulong fuel, ulong frames);

    /// <summary>
    /// Pushes a frame of <paramref name="unit"/> for the call the frame on top stands at, whose cost is settled, with
    /// <paramref name="continuation"/> as where its caller goes on, and answers whether the operation goes on.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=86E6EC
    // Broiler-Falsified-If: a frame stands whose depth, fuel or room was refused
    // Broiler-Human:        PENDING
    public abstract bool Call(int unit, int continuation);

    /// <summary>
    /// Returns from the frame on top at its instruction <paramref name="index"/>, whose cost is settled, and answers
    /// whether the operation goes on.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=A57B98
    // Broiler-Falsified-If: the operation goes on after its bottom frame returned
    // Broiler-Human:        PENDING
    public abstract bool Return(int index);

    /// <summary>
    /// Ends the operation in the trap <paramref name="code"/> of family slot <paramref name="slot"/>, at the
    /// instruction <paramref name="index"/> of the frame on top.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=320403
    // Broiler-Falsified-If: the operation goes on after it, or its payload names another position
    // Broiler-Human:        PENDING
    public abstract void Trap(int index, byte slot, ushort code);

    /// <summary>
    /// Has the family's routine do the instruction <paramref name="index"/> of the frame on top, whose cost is settled,
    /// and answers whether the operation goes on after it.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=843133
    // Broiler-Falsified-If: the operation goes on after a routine that did not answer next
    // Broiler-Human:        PENDING
    public abstract bool Routine(int index);
}

/// <summary>One frame, as the loop and emitted code both read and write it.</summary>
/// <remarks>
/// It holds no reference, so that emitted code may write one: the program is a number the machine keeps the reference
/// for, the same as the caller's for a call inside one program. The field order is what emitters write.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=BCB6AC
// Broiler-Falsified-If: a field moves, or one that is a reference is added
// Broiler-Human:        PENDING
[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
public struct UbcFrameRecord
{
    /// <summary>The bytes one frame occupies.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AC6564
    // Broiler-Human:        PENDING
    public const int Bytes = 32;

    /// <summary>Which of the machine's programs the unit belongs to.</summary>
    public int Program;

    /// <summary>The unit.</summary>
    public int Unit;

    /// <summary>The instruction the frame is at; for a caller, the instruction that called.</summary>
    public int Index;

    /// <summary>The frame's first word local.</summary>
    public int WordBase;

    /// <summary>The frame's first value local.</summary>
    public int ValueBase;

    /// <summary>Where the frame's word results go when it returns.</summary>
    public int ReturnWords;

    /// <summary>Where the frame's value results go when it returns.</summary>
    public int ReturnValues;

    /// <summary>Where in its program's emitted code the caller goes on, or zero where the machine has to find it.</summary>
    public int Continuation;
}

/// <summary>Runs an operation on emitted code: a native form's executing half.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=A54CCE
// Broiler-Falsified-If: Run returns while the operation still goes on, or executes code no form verifier admitted
// Broiler-Human:        PENDING
public abstract class UbcCodeRunner
{
    /// <summary>Runs <paramref name="machine"/> until one of its members answers that the operation is over.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=D6B3BC
    // Broiler-Falsified-If: it returns while the operation still goes on
    // Broiler-Human:        PENDING
    public abstract void Run(UbcMachine machine);

    /// <summary>Whether this process can run <paramref name="program"/>, its code made ready to enter if it can.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=55D3E6
    // Broiler-Falsified-If: it answers true for a program whose code this process cannot call into
    // Broiler-Human:        PENDING
    public abstract bool Prepare(UbcVerifiedProgram program);

    /// <summary>What <see cref="IUbcUnitRunner.CellAddress"/> answers in this form.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=9A09D7
    // Broiler-Falsified-If: an address is answered that relies on what the step before it left
    // Broiler-Human:        PENDING
    public abstract nint CellAddress(UbcVerifiedProgram program, int unit, int step);

    /// <summary>What <see cref="IUbcUnitRunner.RunCells"/> does in this form.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=4A5A1F
    // Broiler-Falsified-If: it returns while emitted code still stands
    // Broiler-Human:        PENDING
    public abstract void RunCells(long[] context, nint address);
}

/// <summary>
/// What an architecture's emitter hands a composition: the name of its form, what judges the form's
/// emissions, and what runs them.
/// </summary>
/// <remarks>
/// <b>It is half a form.</b> Every instruction an emitter does not write is the bytecode emitter's loop's
/// to execute, and no emitter references another: the composition, which names both, joins them.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=40ACD8
// Broiler-Falsified-If: the version it carries is not the one its emitter was compiled against
// Broiler-Human:        PENDING
public sealed class UbcNativeCode
{
    /// <summary>The native half of the form <paramref name="identity"/>.</summary>
    /// <param name="identity">The form's identity.</param>
    /// <param name="semanticVersion">The emitter's semantic version.</param>
    /// <param name="verifier">What judges an emission of the form.</param>
    /// <param name="runner">What runs an admitted one.</param>
    /// <param name="authoredUbcContractVersion">The contract version the emitter was written for.</param>
    /// <param name="builtAgainstUbcContractVersion">The contract version it was compiled against; left to its default.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7235D3
    // Broiler-Human:        PENDING
    public UbcNativeCode(
        string identity,
        int semanticVersion,
        IUbcFormVerifier verifier,
        UbcCodeRunner runner,
        int authoredUbcContractVersion,
        int builtAgainstUbcContractVersion = UbcContract.Version)
    {
        System.ArgumentNullException.ThrowIfNull(identity);
        System.ArgumentNullException.ThrowIfNull(verifier);
        System.ArgumentNullException.ThrowIfNull(runner);
        Identity = identity;
        SemanticVersion = semanticVersion;
        Verifier = verifier;
        Runner = runner;
        AuthoredUbcContractVersion = authoredUbcContractVersion;
        BuiltAgainstUbcContractVersion = builtAgainstUbcContractVersion;
    }

    /// <summary>The form's identity.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A1FCD4
    // Broiler-Human:        PENDING
    public string Identity { get; }

    /// <summary>The emitter's semantic version.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=FD13A4
    // Broiler-Human:        PENDING
    public int SemanticVersion { get; }

    /// <summary>What judges an emission of the form.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7A8D06
    // Broiler-Human:        PENDING
    public IUbcFormVerifier Verifier { get; }

    /// <summary>What runs an admitted emission.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D10685
    // Broiler-Human:        PENDING
    public UbcCodeRunner Runner { get; }

    /// <summary>The contract version the emitter was written for.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=295099
    // Broiler-Human:        PENDING
    public int AuthoredUbcContractVersion { get; }

    /// <summary>The contract version the emitter was compiled against.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AF7908
    // Broiler-Human:        PENDING
    public int BuiltAgainstUbcContractVersion { get; }
}
