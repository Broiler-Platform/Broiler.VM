// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   22
// Annotated:        22/22
// Exempt:           2
// Human-reviewed:   0/22
// IP risk:          Low
// Security risk:    Critical
// Criteria:         14/14
// Resource impact:  1/10 max
// Unverified:       22
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <content>What is written for the functions a family knows (<see cref="UbcCellAct"/>), and for its texts. Each is there once for a whole program and is called.</content>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7FDF79
// Broiler-Human:        PENDING
internal sealed partial class X86CellEmitter
{
    // What stands beside a call for one of them.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5B01B1
    // Broiler-Human:        PENDING
    private const ulong ActBytes = 176;

    // The labels of the parts, those of the acts first.
    private readonly int[] parts = new int[Parts];

    /// <summary>Stands beside a call and does what it is of, if the callee is the function the step says it may be. The answer goes where a frame's would.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=9DEEB4
    // Broiler-Falsified-If: another function than the callee is acted for, or the answer, the charge or what is left behind differs from the routine's
    // Broiler-Human:        PENDING
    private void Act(UbcCellStep step, int entry, int back, int slow)
    {
        var known = new bool[step.Places!.Length];

        for (var at = 0; at < known.Length; at++)
        {
            known[at] = step.Places[at].Cell >= 0 && numbers.Contains(step.Places[at].Cell);
        }

        Put(() =>
        {
            var callee = step.Left * layout.Size;
            asm.Bind(entry);
            CompareTag(Rbx, callee, layout.ObjectTag);
            asm.Jump(X86Condition.NotEqual, slow);
            Read64(Rax, Rbx, callee + layout.Number);
            Read64(Rdx, R15, UbcShared.ActsAt);
            M(0, true, Rax, Rdx, 8 * (int)step.Act, 0x3B);              // cmp rax, [rdx+act]
            asm.Jump(X86Condition.NotEqual, slow);
            M(0, false, 7, R15, UbcShared.Depth, 0x83);                 // cmp dword [r15+Depth], 0
            asm.Raw(0);
            asm.Jump(X86Condition.LessOrEqual, slow);

            switch (step.Act)
            {
                case UbcCellAct.Greater or UbcCellAct.Lesser:
                    Argument(0, step.Places[1], known[1], slow);
                    Argument(1, step.Places[2], known[2], slow);
                    break;

                case UbcCellAct.UnitAt or UbcCellAct.TextAt:
                    Argument(0, step.Places[1], known[1], slow);
                    Address(step.Places[0], slow);
                    break;

                case UbcCellAct.Push:
                    Copied(step.Places[1], known[1]);
                    Address(step.Places[0], slow);
                    AddSite(Site(step));
                    break;

                case UbcCellAct.Pop:
                    Address(step.Places[0], slow);
                    break;

                default:
                    Argument(0, step.Places[1], known[1], slow);
                    break;
            }

            asm.Raw(0xE8);                                              // call act
            asm.Relative(Part((int)step.Act));
            asm.Jump(X86Condition.NotEqual, slow);
            M(0, true, 0, R15, UbcShared.Owed, 0x81);                   // add qword [r15+Owed], imm32
            asm.Imm32(step.Cost);
            asm.Jump(back);
        });
    }

    // The number at a place, in the lower half of xmm0 or xmm1. It changes rax and r8.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=65C870
    // Broiler-Falsified-If: the register holds the bits of a value that is no number
    // Broiler-Human:        PENDING
    private void Argument(int register, in UbcCellPlace place, bool known, int slow)
    {
        if (place.Cell == UbcCellPlace.Plain)
        {
            if (place.Tag != layout.NumberTag)
            {
                asm.Jump(slow);
                return;
            }

            Word(R8, place.Bits);
            asm.Raw(0x66, 0x49, 0x0F, 0x6E, (byte)(0xC0 | (register << 3))); // movq xmm, r8
            return;
        }

        var (from, offset) = Where(place, Rax);

        if (!known)
        {
            CompareTag(from, offset, layout.NumberTag);
            asm.Jump(X86Condition.NotEqual, slow);
        }

        M(0xF2, false, register, from, offset + layout.Number, 0x0F, 0x10); // movsd xmm, [number]
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=3666FB
    // Broiler-Falsified-If: rax is the address of another cell than the place
    // Broiler-Human:        PENDING
    private void Address(in UbcCellPlace place, int slow)
    {
        if (place.Cell == UbcCellPlace.Plain)
        {
            asm.Jump(slow);
            return;
        }

        var (from, offset) = Where(place, Rax);
        M(0, true, Rax, from, offset, 0x8D);                            // lea rax, [cell]
    }

    // As Whole does, for code that is written after the steps behind it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=048BB5
    // Broiler-Falsified-If: xmm0 holds another value than the place, or half of one
    // Broiler-Human:        PENDING
    private void Copied(in UbcCellPlace place, bool known)
    {
        if (place.Cell == UbcCellPlace.Plain)
        {
            Word(Rax, place.Bits);
            asm.Raw(0x66, 0x48, 0x0F, 0x6E, 0xC0);                      // movq xmm0, rax
            Word(Rax, place.Tag);
            asm.Raw(0x66, 0x48, 0x0F, 0x6E, 0xC8);                      // movq xmm1, rax
            asm.Raw(0x66, 0x0F, 0x6C, 0xC1);                            // punpcklqdq xmm0, xmm1
            return;
        }

        var (from, offset) = Where(place, Rax);

        if (known)
        {
            M(0xF2, false, 0, from, offset + layout.Number, 0x0F, 0x10); // movsd xmm0, [number]
            M(0x66, false, 0, R15, UbcShared.NumberTag, 0x0F, 0x16);    // movhpd xmm0, [r15+NumberTag]
            return;
        }

        ReadCell(from, offset);
    }

    // ---- what is called ----------------------------------------------------------------------------

    // What a program uses of it: a bit for each act, and behind them one each for the notes, the units of texts by an index and the comparison of texts.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=586C9C
    // Broiler-Human:        PENDING
    private const int Notes = (int)UbcCellAct.Count, Units = Notes + 1, Matches = Notes + 2, Finds = Notes + 3, Puts = Notes + 4, Makes = Notes + 5,
        Closes = Notes + 6, ClosesOver = Notes + 7, Parts = Notes + 8;

    // The longest of them is shorter than this.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=763199
    // Broiler-Human:        PENDING
    private const ulong PartBytes = 352;

    /// <summary>What of the common code a unit may use, a bit for each part.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=B58FF9
    // Broiler-Human:        PENDING
    internal static ulong Uses(UbcCellUnit unit)
    {
        var uses = 0UL;

        foreach (ref readonly var step in unit.Steps.AsSpan())
        {
            uses |= step.Kind switch
            {
                UbcCellKind.Enter when step.Act is not (UbcCellAct.None or UbcCellAct.Forward) => 1UL << (int)step.Act,
                UbcCellKind.Field => (1UL << Notes) | (1UL << Finds),
                UbcCellKind.SetField => 1UL << Puts,
                UbcCellKind.Make => 1UL << Makes,
                UbcCellKind.MakeEntered => 1UL << (step.Sense ? ClosesOver : Closes),
                UbcCellKind.Element => 1UL << Units,
                UbcCellKind.Compare or UbcCellKind.CompareJump when step.Operation == UbcCellOperation.Equal => 1UL << Matches,
                _ => 0,
            };
        }

        return uses;
    }

    /// <summary>A length the common code a program uses does not pass.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=E81BB8
    // Broiler-Falsified-If: the common code is longer
    // Broiler-Human:        PENDING
    internal static ulong Common(ulong uses, bool[] calls) =>
        (PartBytes * (ulong)System.Numerics.BitOperations.PopCount(uses)) + (ThroughBytes * (ulong)calls.AsSpan().Count(true));

    private ulong used;

    // The label of a part, which is written once all units are.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F9F971
    // Broiler-Human:        PENDING
    private int Part(int part)
    {
        used |= 1UL << part;
        return parts[part];
    }

    /// <summary>
    /// Writes the common code the units written before it use. Each part but the last answers with a whole cell in xmm0 and the zero flag, or without the flag and with nothing changed.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=ADA74F
    // Broiler-Falsified-If: a unit calls a part that is not there
    // Broiler-Human:        PENDING
    internal void Common()
    {
        for (var part = 0; part < Parts; part++)
        {
            if ((used & (1UL << part)) == 0)
            {
                continue;
            }

            asm.Bind(Part(part));
            var none = asm.Label();

            switch (part)
            {
                case (int)UbcCellAct.Floor or (int)UbcCellAct.Ceiling or (int)UbcCellAct.Truncate or (int)UbcCellAct.Round:
                    Whole((UbcCellAct)part);
                    break;

                case (int)UbcCellAct.Root:
                    asm.Raw(0xF2, 0x0F, 0x51, 0xC0);                    // sqrtsd xmm0, xmm0
                    Number();
                    break;

                case (int)UbcCellAct.Magnitude:
                    asm.Raw(0x66, 0x48, 0x0F, 0x7E, 0xC0);              // movq rax, xmm0
                    asm.Raw(0x48, 0x0F, 0xBA, 0xF0, 0x3F);              // btr rax, 63
                    asm.Raw(0x66, 0x48, 0x0F, 0x6E, 0xC0);              // movq xmm0, rax
                    Number();
                    break;

                case (int)UbcCellAct.Greater or (int)UbcCellAct.Lesser:
                    Between(part == (int)UbcCellAct.Greater);
                    break;

                case (int)UbcCellAct.UnitAt:
                    Counted(none);
                    UnitIn(none);
                    asm.Raw(0xF2, 0x0F, 0x2A, 0xC1);                    // cvtsi2sd xmm0, ecx
                    Number();
                    Fails(none);
                    break;

                case (int)UbcCellAct.TextAt:
                    Counted(none);
                    UnitIn(none);
                    Text(none);
                    Fails(none);
                    break;

                case (int)UbcCellAct.TextOf:
                    Counted(none);
                    R(false, Rdx, Rcx, 0x89);                           // mov ecx, edx
                    Text(none);
                    Fails(none);
                    break;

                case (int)UbcCellAct.Push:
                    Pushing();
                    break;

                case (int)UbcCellAct.Pop:
                    Popping();
                    break;

                case Notes:
                    Noting();
                    break;

                case Units:
                    UnitIn(none);
                    Text(none);
                    Fails(none);
                    break;

                case Matches:
                    Matching();
                    break;

                case Finds:
                    Finding();
                    break;

                case Puts:
                    Placing();
                    break;

                case Makes:
                    MakingPlain();
                    break;

                case Closes or ClosesOver:
                    MakingEntered(part == ClosesOver);
                    break;
            }
        }

        Throughs();
    }

    // The number in xmm0 becomes a whole cell, which is the answer.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D5EE06
    // Broiler-Human:        PENDING
    private void Number()
    {
        M(0x66, false, 0, R15, UbcShared.NumberTag, 0x0F, 0x16);        // movhpd xmm0, [r15+NumberTag]
        asm.Raw(0x31, 0xC9, 0xC3);                                      // xor ecx, ecx; ret
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4D79F1
    // Broiler-Human:        PENDING
    private void Fails(int label)
    {
        asm.Bind(label);
        asm.Raw(0x48, 0x85, 0xE4, 0xC3);                                // test rsp, rsp; ret
    }

    // From two to the fifty-second on every number is whole, and what is no number stays what it is.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=48A20B
    // Broiler-Falsified-If: the answer is another number than the family's, or has another sign where it is zero
    // Broiler-Human:        PENDING
    private void Whole(UbcCellAct act)
    {
        var done = asm.Label();
        var keep = asm.Label();
        asm.Raw(0x66, 0x48, 0x0F, 0x7E, 0xC0);                          // movq rax, xmm0
        asm.Raw(0x48, 0x89, 0xC2);                                      // mov rdx, rax
        asm.Raw(0x48, 0x0F, 0xBA, 0xF0, 0x3F);                          // btr rax, 63
        asm.Raw(0x48, 0xB9);                                            // mov rcx, 2^52
        asm.Imm64(0x4330_0000_0000_0000);
        asm.Raw(0x48, 0x39, 0xC8);                                      // cmp rax, rcx
        asm.Jump(X86Condition.AboveOrEqual, done);
        asm.Raw(0x48, 0xC1, 0xEA, 0x3F);                                // shr rdx, 63
        asm.Raw(0x48, 0xC1, 0xE2, 0x3F);                                // shl rdx, 63
        asm.Raw(0xF2, 0x48, 0x0F, 0x2C, 0xC0);                          // cvttsd2si rax, xmm0
        asm.Raw(0xF2, 0x48, 0x0F, 0x2A, 0xC8);                          // cvtsi2sd xmm1, rax

        if (act == UbcCellAct.Ceiling)
        {
            asm.Raw(0x66, 0x0F, 0x2E, 0xC1);                            // ucomisd xmm0, xmm1
            asm.Jump(X86Condition.BelowOrEqual, keep);
            asm.Raw(0x48, 0xFF, 0xC0);                                  // inc rax
            asm.Raw(0xF2, 0x48, 0x0F, 0x2A, 0xC8);
        }
        else if (act != UbcCellAct.Truncate)
        {
            var below = asm.Label();
            asm.Raw(0x66, 0x0F, 0x2E, 0xC8);                            // ucomisd xmm1, xmm0
            asm.Jump(X86Condition.BelowOrEqual, below);
            asm.Raw(0x48, 0xFF, 0xC8);                                  // dec rax
            asm.Raw(0xF2, 0x48, 0x0F, 0x2A, 0xC8);
            asm.Bind(below);

            if (act == UbcCellAct.Round)
            {
                // What is left above the whole number below is exact, so it says which of the two is nearer.
                asm.Raw(0xF2, 0x0F, 0x5C, 0xC1);                        // subsd xmm0, xmm1
                asm.Raw(0x48, 0xB9);                                    // mov rcx, one half
                asm.Imm64(0x3FE0_0000_0000_0000);
                asm.Raw(0x66, 0x48, 0x0F, 0x6E, 0xD1);                  // movq xmm2, rcx
                asm.Raw(0x66, 0x0F, 0x2E, 0xC2);                        // ucomisd xmm0, xmm2
                asm.Jump(X86Condition.Below, keep);
                asm.Raw(0x48, 0xFF, 0xC0);
                asm.Raw(0xF2, 0x48, 0x0F, 0x2A, 0xC8);
            }
        }

        asm.Bind(keep);
        asm.Raw(0x66, 0x48, 0x0F, 0x7E, 0xC8);                          // movq rax, xmm1
        asm.Raw(0x48, 0x09, 0xD0);                                      // or rax, rdx
        asm.Raw(0x66, 0x48, 0x0F, 0x6E, 0xC0);                          // movq xmm0, rax
        asm.Bind(done);
        Number();
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=E6FC2F
    // Broiler-Falsified-If: the answer is not the one of the two the family gives, a zero's sign included
    // Broiler-Human:        PENDING
    private void Between(bool greater)
    {
        var none = asm.Label();
        var done = asm.Label();
        var alike = asm.Label();
        asm.Raw(0x66, 0x0F, 0x2E, 0xC1);                                // ucomisd xmm0, xmm1
        asm.Jump(X86Condition.Parity, none);
        asm.Jump(X86Condition.Equal, alike);
        asm.Jump(greater ? X86Condition.Above : X86Condition.Below, done);
        asm.Raw(0x0F, 0x28, 0xC1);                                      // movaps xmm0, xmm1
        asm.Jump(done);
        asm.Bind(alike);
        asm.Raw(0x66, 0x0F, greater ? (byte)0x54 : (byte)0x56, 0xC1);   // andpd | orpd xmm0, xmm1
        asm.Bind(done);
        Number();
        Fails(none);
    }

    // The whole number in xmm0, in edx. It changes xmm1.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=19D2C4
    // Broiler-Falsified-If: edx is another number than the one in xmm0
    // Broiler-Human:        PENDING
    private void Counted(int none)
    {
        asm.Raw(0xF2, 0x0F, 0x2C, 0xD0);                                // cvttsd2si edx, xmm0
        asm.Raw(0xF2, 0x0F, 0x2A, 0xCA);                                // cvtsi2sd xmm1, edx
        asm.Raw(0x66, 0x0F, 0x2E, 0xC8);                                // ucomisd xmm1, xmm0
        asm.Jump(X86Condition.NotEqual, none);
        asm.Jump(X86Condition.Parity, none);
    }

    // The unit edx is the index of, in ecx, of the text the cell at rax names. It changes rax.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=8C21E0
    // Broiler-Falsified-If: memory that is not the text's is read, or another text's
    // Broiler-Human:        PENDING
    private void UnitIn(int none)
    {
        CompareTag(Rax, 0, layout.TextTag);
        asm.Jump(X86Condition.NotEqual, none);
        Read32(Rax, Rax, layout.Number);
        asm.Raw(0x48, 0xC1, 0xE0, 0x04);                                // shl rax, 4
        M(0, true, Rax, R15, UbcShared.HeldAt, 0x03);                   // add rax, [r15+HeldAt]
        M(0, false, Rdx, Rax, UbcHeld.Length, 0x3B);                    // cmp edx, [rax+Length]
        asm.Jump(X86Condition.AboveOrEqual, none);
        Read64(Rax, Rax, UbcHeld.Units);
        asm.Raw(0x48, 0x85, 0xC0);                                      // test rax, rax
        asm.Jump(X86Condition.Equal, none);
        asm.Raw(0x0F, 0xB7, 0x0C, 0x50);                                // movzx ecx, word [rax+rdx*2]
    }

    // The text of the unit in ecx is the answer, if there is one yet.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=137B66
    // Broiler-Falsified-If: a cell is read that is none of the table's
    // Broiler-Human:        PENDING
    private void Text(int none)
    {
        asm.Raw(0x81, 0xF9);                                            // cmp ecx, Ones
        asm.Imm32(UbcShared.Ones);
        asm.Jump(X86Condition.AboveOrEqual, none);
        asm.Raw(0x48, 0xC1, 0xE1, 0x04);                                // shl rcx, 4
        M(0, true, Rcx, R15, UbcShared.OnesAt, 0x03);                   // add rcx, [r15+OnesAt]
        CompareTag(Rcx, 0, layout.TextTag);
        asm.Jump(X86Condition.NotEqual, none);
        ReadCell(Rcx, 0);
        asm.Raw(0x31, 0xC9, 0xC3);                                      // xor ecx, ecx; ret
    }

    // The cell in xmm0 goes behind the last element of the block the cell at rax names, on what the site at rcx knows of its layout.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=D8BD36
    // Broiler-Falsified-If: an element is written where there is no room, or where something the block inherits from may have it
    // Broiler-Human:        PENDING
    private void Pushing()
    {
        var none = asm.Label();
        CompareTag(Rax, 0, layout.LaidTag);
        asm.Jump(X86Condition.NotEqual, none);
        Deref(Rax, 0, Rax, none);
        M(0, false, 7, Rax, UbcBlock.Kind, 0x83);                       // cmp dword [rax+Kind], Listed
        asm.Raw(UbcBlock.Listed);
        asm.Jump(X86Condition.NotEqual, none);
        Read32(Rdx, Rax, UbcBlock.Filled);
        M(0, false, Rdx, Rax, UbcBlock.Length, 0x3B);                   // cmp edx, [rax+Length]
        asm.Jump(X86Condition.NotEqual, none);
        M(0, false, Rdx, Rax, UbcBlock.ElementRoom, 0x3B);              // cmp edx, [rax+ElementRoom]
        asm.Jump(X86Condition.AboveOrEqual, none);
        Read32(R8, Rax, UbcBlock.Form);
        M(0, false, R8, Rcx, UbcSite.Form, 0x3B);                       // cmp r8d, [rcx+Form]
        asm.Jump(X86Condition.NotEqual, none);
        Epoch(0, none);
        asm.Raw(0x48, 0xC1, 0xE2, 0x04);                                // shl rdx, 4
        M(0, true, Rdx, Rax, UbcBlock.Elements, 0x03);                  // add rdx, [rax+Elements]
        WriteCell(Rdx, 0);
        M(0, false, 0, Rax, UbcBlock.Filled, 0x83);                     // add dword [rax+Filled], 1
        asm.Raw(1);
        M(0, false, 0, Rax, UbcBlock.Length, 0x83);                     // add dword [rax+Length], 1
        asm.Raw(1);
        Read32(Rdx, Rax, UbcBlock.Length);
        asm.Raw(0xF2, 0x48, 0x0F, 0x2A, 0xC2);                          // cvtsi2sd xmm0, rdx
        Number();
        Fails(none);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=E9F086
    // Broiler-Falsified-If: an element is taken from a block that keeps it, or a hole is the answer
    // Broiler-Human:        PENDING
    private void Popping()
    {
        var none = asm.Label();
        CompareTag(Rax, 0, layout.LaidTag);
        asm.Jump(X86Condition.NotEqual, none);
        Deref(Rax, 0, Rax, none);
        M(0, false, 7, Rax, UbcBlock.Kind, 0x83);                       // cmp dword [rax+Kind], Listed
        asm.Raw(UbcBlock.Listed);
        asm.Jump(X86Condition.NotEqual, none);
        Read32(Rdx, Rax, UbcBlock.Filled);
        M(0, false, Rdx, Rax, UbcBlock.Length, 0x3B);                   // cmp edx, [rax+Length]
        asm.Jump(X86Condition.NotEqual, none);

        // A block that takes no element gives none up either, and it has no room.
        M(0, false, 7, Rax, UbcBlock.ElementRoom, 0x83);                // cmp dword [rax+ElementRoom], 0
        asm.Raw(0);
        asm.Jump(X86Condition.Equal, none);
        asm.Raw(0x83, 0xEA, 0x01);                                      // sub edx, 1
        asm.Jump(X86Condition.Below, none);
        R(false, Rdx, R8, 0x89);                                        // mov r8d, edx
        asm.Raw(0x48, 0xC1, 0xE2, 0x04);                                // shl rdx, 4
        M(0, true, Rdx, Rax, UbcBlock.Elements, 0x03);                  // add rdx, [rax+Elements]
        CompareTag(Rdx, 0, layout.EmptyTag);
        asm.Jump(X86Condition.Equal, none);
        ReadCell(Rdx, 0);
        Write32(Rax, UbcBlock.Filled, R8);
        Write32(Rax, UbcBlock.Length, R8);
        asm.Raw(0x31, 0xC9, 0xC3);                                      // xor ecx, ecx; ret
        Fails(none);
    }

    // Whether the texts named by the words in rax and rcx are the same: edx is zero, one for no, and below zero where it cannot be told here. A comparison costs one unit more than the
    // shorter is long. It changes rax, rcx, r8, r9 and r10.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=81B8FF
    // Broiler-Falsified-If: two texts are taken for the same that are not, or the other way round, or the comparison costs what the family's does not
    // Broiler-Human:        PENDING
    private void Matching()
    {
        var other = asm.Label();
        var unknown = asm.Label();
        var again = asm.Label();
        var same = asm.Label();
        var shorter = asm.Label();
        Facts(Rax, 0xC0, 0xE0);
        Facts(Rcx, 0xC9, 0xE1);
        Read32(Rdx, Rax, UbcHeld.Length);
        Read32(R10, Rcx, UbcHeld.Length);
        R(false, R10, Rdx, 0x39);                                       // cmp edx, r10d
        asm.Jump(X86Condition.Equal, shorter);
        asm.Jump(X86Condition.Above, other);
        R(false, Rdx, R10, 0x89);                                       // mov r10d, edx
        asm.Bind(other);
        Costs();
        asm.Raw(0xBA);                                                  // mov edx, 1
        asm.Imm32(1);
        asm.Raw(0xC3);
        asm.Bind(shorter);
        R(true, Rax, Rcx, 0x39);                                        // cmp rcx, rax
        asm.Jump(X86Condition.Equal, same);
        asm.Raw(0x85, 0xD2);                                            // test edx, edx
        asm.Jump(X86Condition.Equal, same);
        Read64(Rax, Rax, UbcHeld.Units);
        asm.Raw(0x48, 0x85, 0xC0);                                      // test rax, rax
        asm.Jump(X86Condition.Equal, unknown);
        Read64(Rcx, Rcx, UbcHeld.Units);
        asm.Raw(0x48, 0x85, 0xC9);                                      // test rcx, rcx
        asm.Jump(X86Condition.Equal, unknown);
        asm.Bind(again);
        asm.Raw(0x44, 0x0F, 0xB7, 0x44, 0x50, 0xFE);                    // movzx r8d, word [rax+rdx*2-2]
        asm.Raw(0x66, 0x44, 0x3B, 0x44, 0x51, 0xFE);                    // cmp r8w, [rcx+rdx*2-2]
        asm.Jump(X86Condition.NotEqual, other);
        asm.Raw(0x83, 0xEA, 0x01);                                      // sub edx, 1
        asm.Jump(X86Condition.NotEqual, again);
        asm.Bind(same);
        Costs();
        asm.Raw(0x31, 0xD2, 0xC3);                                      // xor edx, edx; ret
        asm.Bind(unknown);
        asm.Raw(0xBA);                                                  // mov edx, -1
        asm.Imm32(-1);
        asm.Raw(0xC3);

        void Facts(int register, byte whole, byte shift)
        {
            asm.Raw(0x89, whole);                                       // mov r32, r32
            asm.Raw(0x48, 0xC1, shift, 0x04);                           // shl r64, 4
            M(0, true, register, R15, UbcShared.HeldAt, 0x03);          // add r64, [r15+HeldAt]
        }

        void Costs()
        {
            M(0, true, R10, R10, 1, 0x8D);                              // lea r10, [r10+1]
            M(0, true, R10, R15, UbcShared.Owed, 0x01);                 // add [r15+Owed], r10
        }
    }
}
