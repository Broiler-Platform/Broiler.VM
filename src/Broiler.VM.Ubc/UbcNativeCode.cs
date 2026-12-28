// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   8
// Annotated:        8/8
// Exempt:           13
// Human-reviewed:   0/8
// IP risk:          Low
// Security risk:    Critical
// Criteria:         7/7
// Resource impact:  2/10 max
// Unverified:       8
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Ubc;

/// <summary>
/// One operation as a native form sees it: the frame on top, its words, and the two things emitted code
/// asks of managed code - execute an instruction, and settle the fuel it has run up.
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

    /// <summary>How many frames stand.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=31B6CF
    // Broiler-Human:        PENDING
    public abstract int Depth { get; }

    /// <summary>The word plane, pinned for a native form; replaced when it grows.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6A254E
    // Broiler-Human:        PENDING
    public abstract ulong[] Words { get; }

    /// <summary>The index in <see cref="Words"/> of the first word local of the frame on top.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C44351
    // Broiler-Human:        PENDING
    public abstract int WordBase { get; }

    /// <summary>
    /// Executes from the instruction at <paramref name="index"/> of the frame on top, charging each before it,
    /// for as long as execution stays in that frame and between <paramref name="from"/> and
    /// <paramref name="to"/>, and answers whether the operation goes on; if it does, <see cref="Program"/>,
    /// <see cref="Unit"/> and <see cref="Index"/> say where. At least one instruction is executed.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=7D1268
    // Broiler-Falsified-If: it answers that the operation goes on after a step that ended it
    // Broiler-Human:        PENDING
    public abstract bool Execute(int index, int from, int to);

    /// <summary>
    /// Charges <paramref name="fuel"/> for instructions already executed, and answers whether the
    /// operation goes on.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E4E07A
    // Broiler-Falsified-If: it answers that the operation goes on after a refused charge or poll
    // Broiler-Human:        PENDING
    public abstract bool Settle(ulong fuel);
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
