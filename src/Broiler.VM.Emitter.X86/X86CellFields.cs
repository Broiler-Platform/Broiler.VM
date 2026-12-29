// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   24
// Annotated:        24/24
// Exempt:           3
// Human-reviewed:   0/24
// IP risk:          Low
// Security risk:    Critical
// Criteria:         19/19
// Resource impact:  0/10 max
// Unverified:       24
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Ubc;

namespace Broiler.VM.Emitter.X86;

/// <summary>The part that reads and writes laid blocks: their fields, by what the instruction's site remembers, and their elements.</summary>
/// <remarks>
/// <b>Everything is compared before it is used</b>: the tag, the generation, the layout, and for what lies elsewhere the epoch. A miss of any of them is the step's routine's, which does the whole
/// of what the step stands for and may have the site remember. Nothing is written before the last comparison.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=7FDF79
// Broiler-Falsified-If: a cell is read or written that is not the one the family's routine would, or a block that was given back is
// Broiler-Human:        PENDING
internal sealed partial class X86CellEmitter
{
    // More than the longest of the sequences here takes with all that stands beside it.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=AD05EF
    // Broiler-Human:        PENDING
    private const ulong LaidBytes = 640;

    /// <summary>The address of the laid block a place names, in rax. It changes r9 and r10.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=95A049
    // Broiler-Falsified-If: rax is the address of a block of another kind, or one that was given back
    // Broiler-Human:        PENDING
    private void Laid(in UbcCellPlace place, int slow, int other = -1)
    {
        var (from, offset) = Where(place, R10);
        CompareTag(from, offset, layout.LaidTag);
        asm.Jump(X86Condition.NotEqual, other < 0 ? slow : other);
        Deref(from, offset, Rax, slow);
    }

    /// <summary>The address of the step's site, in rcx.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7CE580
    // Broiler-Human:        PENDING
    private int Site(in UbcCellStep step)
    {
        Read64(Rcx, Rbx, UbcCellFrame.Row);
        Read64(Rcx, Rcx, UbcUnitRow.Sites);
        return checked(step.Slot * UbcSite.Bytes);
    }

    /// <summary>Goes the slow way unless the epoch is still the one of the site at rcx. It changes r8.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=020E19
    // Broiler-Falsified-If: an older epoch passes
    // Broiler-Human:        PENDING
    private void Epoch(int site, int slow)
    {
        Read64(R8, R15, UbcShared.EpochAt);
        Read64(R8, R8, 0);
        M(0, true, R8, Rcx, site + UbcSite.Epoch, 0x3B);                // cmp r8, [rcx+Epoch]
        asm.Jump(X86Condition.NotEqual, slow);
    }

    /// <summary>
    /// Finds which of the site's two layouts is the block's, and leaves in rdx how the field is found: here for a field of the block's own, and at <paramref name="other"/>, with rcx at
    /// that one of the two, for anything else.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=68A11C
    // Broiler-Falsified-If: rdx is how a field of another layout is found
    // Broiler-Human:        PENDING
    private int Known(in UbcCellStep step, int other, int slow)
    {
        var second = asm.Label();
        var own = asm.Label();
        var site = Site(step);
        Read32(Rdx, Rax, UbcBlock.Form);
        M(0, false, Rdx, Rcx, site + UbcSite.Form, 0x3B);             // cmp edx, [rcx+Layout]
        asm.Jump(X86Condition.NotEqual, second);
        M(0, true, Rdx, Rcx, site + UbcSite.How, 0x63);                 // movsxd rdx, [rcx+How]
        R(true, Rdx, Rdx, 0x85);                                        // test rdx, rdx
        asm.Jump(X86Condition.Sign, other);
        asm.Bind(own);
        M(0, true, Rdx, Rax, UbcBlock.Fields, 0x03);                    // add rdx, [rax+Fields]
        stubs.Add(() =>
        {
            asm.Bind(second);
            asm.Raw(0x48, 0x83, 0xC1, UbcSite.Way);                     // add rcx, Way
            M(0, false, Rdx, Rcx, site + UbcSite.Form, 0x3B);
            asm.Jump(X86Condition.NotEqual, slow);
            M(0, true, Rdx, Rcx, site + UbcSite.How, 0x63);
            R(true, Rdx, Rdx, 0x85);
            asm.Jump(X86Condition.Sign, other);
            asm.Jump(own);
        });
        return site;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=3ADCE4
    // Broiler-Falsified-If: the destination holds another field, or one of an epoch that is over
    // Broiler-Human:        PENDING
    private void Field(UbcCellStep step)
    {
        var slow = asm.Label();
        var other = asm.Label();
        var done = asm.Label();
        var elsewhere = asm.Label();
        Laid(step.Places![0], slow, elsewhere);
        var site = Known(step, other, slow);
        ReadCell(Rdx, 0);
        asm.Bind(done);
        WriteCell(Rbx, step.Destination * layout.Size);
        Written(step.Destination);
        stubs.Add(() =>
        {
            var length = asm.Label();
            asm.Bind(other);
            Epoch(site, slow);
            asm.Raw(0x83, 0xFA, unchecked((byte)UbcSite.Long));         // cmp edx, Long
            asm.Jump(X86Condition.Equal, length);
            Read64(Rdx, Rcx, site + UbcSite.Word);
            ReadCell(Rdx, 0);
            asm.Jump(done);
            asm.Bind(length);

            // Where the length is a getter's to say, the word is what calling it costs, and there has to be a frame's depth left for it.
            var free = asm.Label();
            Read64(R8, Rcx, site + UbcSite.Word);
            R(true, R8, R8, 0x85);                                      // test r8, r8
            asm.Jump(X86Condition.Equal, free);
            M(0, false, 7, R15, UbcShared.Depth, 0x83);                 // cmp dword [r15+Depth], 0
            asm.Raw(0);
            asm.Jump(X86Condition.LessOrEqual, slow);
            M(0, true, R8, R15, UbcShared.Owed, 0x01);                  // add [r15+Owed], r8
            asm.Bind(free);
            Read32(Rdx, Rax, UbcBlock.Length);
            asm.Raw(0xF2, 0x48, 0x0F, 0x2A, 0xC2);                      // cvtsi2sd xmm0, rdx
            M(0x66, false, 0, R15, UbcShared.NumberTag, 0x0F, 0x16);    // movhpd xmm0, [r15+NumberTag]
            asm.Jump(done);
        });
        stubs.Add(() =>
        {
            asm.Bind(elsewhere);
            var (from, offset) = Where(step.Places![0], Rax);
            M(0, true, Rax, from, offset, 0x8D);                        // lea rax, [cell]
            var noted = Site(step);
            asm.Raw(0x48, 0x81, 0xC1);                                  // add rcx, imm32
            asm.Imm32(noted);
            asm.Raw(0xE8);                                              // call noting
            asm.Relative(Part(Notes));
            asm.Jump(X86Condition.NotEqual, slow);
            asm.Jump(done);
        });
        Beside(step, slow);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=C22B20
    // Broiler-Falsified-If: a field is written that the site does not say, or one is added to a block that takes none
    // Broiler-Human:        PENDING
    private void SetField(UbcCellStep step)
    {
        var slow = asm.Label();
        var other = asm.Label();
        var write = asm.Label();
        Laid(step.Places![0], slow);
        var site = Known(step, other, slow);
        asm.Bind(write);
        Whole(step.Places[1]);
        WriteCell(Rdx, 0);
        stubs.Add(() =>
        {
            var away = asm.Label();
            asm.Bind(other);
            Epoch(site, slow);
            asm.Raw(0x83, 0xFA, unchecked((byte)UbcSite.Away));         // cmp edx, Away
            asm.Jump(X86Condition.Equal, away);
            asm.Raw(0x81, 0xE2);                                        // and edx, the offset's bits
            asm.Imm32(int.MaxValue);
            R(false, Rdx, R8, 0x89);                                    // mov r8d, edx
            R(false, 5, R8, 0xC1);                                      // shr r8d, 4
            asm.Raw(4);
            M(0, false, R8, Rax, UbcBlock.FieldRoom, 0x3B);             // cmp r8d, [rax+FieldRoom]
            asm.Jump(X86Condition.AboveOrEqual, slow);
            Read64(R8, Rcx, site + UbcSite.Word);
            Write32(Rax, UbcBlock.Form, R8);
            M(0, true, Rdx, Rax, UbcBlock.Fields, 0x03);
            asm.Jump(write);
            asm.Bind(away);
            Read64(Rdx, Rcx, site + UbcSite.Word);
            asm.Jump(write);
        });
        Beside(step, slow);
    }

    /// <summary>The index in the number at a place, in edx, or the slow way for anything that is none. It changes xmm0 and xmm1.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=C6B0A7
    // Broiler-Falsified-If: edx is not the whole number the place holds
    // Broiler-Human:        PENDING
    private void Index(in UbcCellPlace place, int slow)
    {
        if (place.Cell == UbcCellPlace.Plain)
        {
            var number = System.BitConverter.UInt64BitsToDouble(place.Bits);
            var whole = (int)number;

            if (place.Tag != layout.NumberTag || whole != number || whole < 0)
            {
                asm.Jump(slow);
            }

            asm.Raw(0xBA);                                              // mov edx, imm32
            asm.Imm32(whole);
            return;
        }

        if (!numbers.Contains(place.Cell))
        {
            CompareTag(Rbx, place.Cell * layout.Size, layout.NumberTag);
            asm.Jump(X86Condition.NotEqual, slow);
        }

        Load(0, place.Cell, 0);
        held = place.Cell;
        asm.Raw(0xF2, 0x0F, 0x2C, 0xD0);                                // cvttsd2si edx, xmm0
        asm.Raw(0xF2, 0x0F, 0x2A, 0xCA);                                // cvtsi2sd xmm1, edx
        asm.Raw(0x66, 0x0F, 0x2E, 0xC8);                                // ucomisd xmm1, xmm0
        asm.Jump(X86Condition.NotEqual, slow);
        asm.Jump(X86Condition.Parity, slow);
    }

    /// <summary>The address of the element edx is the index of, in rdx, once it is one of the listed block's at rax.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=57EF9E
    // Broiler-Falsified-If: rdx is the address of a cell that is no element
    // Broiler-Human:        PENDING
    private void Indexed(int behind, int raw, int slow)
    {
        M(0, false, 7, Rax, UbcBlock.Kind, 0x83);                       // cmp dword [rax+Kind], Listed
        asm.Raw(UbcBlock.Listed);
        asm.Jump(X86Condition.NotEqual, raw);
        M(0, false, Rdx, Rax, UbcBlock.Filled, 0x3B);                   // cmp edx, [rax+Filled]
        asm.Jump(X86Condition.AboveOrEqual, behind);
        asm.Raw(0x48, 0xC1, 0xE2, 0x04);                                // shl rdx, 4
        M(0, true, Rdx, Rax, UbcBlock.Elements, 0x03);                  // add rdx, [rax+Elements]
        CompareTag(Rdx, 0, layout.EmptyTag);
        asm.Jump(X86Condition.Equal, slow);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=52F546
    // Broiler-Falsified-If: the destination holds another element, or a hole
    // Broiler-Human:        PENDING
    private void Element(UbcCellStep step)
    {
        var slow = asm.Label();
        var elsewhere = asm.Label();
        Index(step.Places![1], slow);
        Laid(step.Places[0], slow, elsewhere);
        var raw = asm.Label();
        var done = asm.Label();
        Indexed(slow, raw, slow);
        ReadCell(Rdx, 0);
        asm.Bind(done);
        WriteCell(Rbx, step.Destination * layout.Size);
        Written(step.Destination);
        stubs.Add(() =>
        {
            asm.Bind(raw);
            asm.Raw(0xE8);                                              // call reading
            asm.Relative(reading);
            asm.Jump(X86Condition.NotEqual, slow);
            asm.Jump(done);
        });
        stubs.Add(() =>
        {
            asm.Bind(elsewhere);
            Address(step.Places[0], slow);
            asm.Raw(0xE8);                                              // call uniting
            asm.Relative(Part(Units));
            asm.Jump(X86Condition.NotEqual, slow);
            asm.Jump(done);
        });
        Beside(step, slow);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=BA0AC8
    // Broiler-Falsified-If: an element is written that is not there, or one is added where something the block inherits from may have it
    // Broiler-Human:        PENDING
    private void SetElement(UbcCellStep step)
    {
        var slow = asm.Label();
        var behind = asm.Label();
        var write = asm.Label();
        Index(step.Places![1], slow);
        Laid(step.Places[0], slow);
        var raw = asm.Label();
        var done = asm.Label();
        Indexed(behind, raw, slow);
        var value = step.Places[2];
        var known = value.Cell >= 0 ? numbers.Contains(value.Cell) : value.Cell == UbcCellPlace.Plain && value.Tag == layout.NumberTag;
        asm.Bind(write);
        Whole(value);
        WriteCell(Rdx, 0);
        asm.Bind(done);
        stubs.Add(() =>
        {
            asm.Bind(raw);

            if (value.Cell < 0 && !known)
            {
                asm.Jump(slow);
                return;
            }

            if (value.Cell < 0)
            {
                Word(R8, value.Bits);
                asm.Raw(0x66, 0x49, 0x0F, 0x6E, 0xC0);                  // movq xmm0, r8
            }
            else
            {
                if (!known)
                {
                    CompareTag(Rbx, value.Cell * layout.Size, layout.NumberTag);
                    asm.Jump(X86Condition.NotEqual, slow);
                }

                M(0xF2, false, 0, Rbx, (value.Cell * layout.Size) + layout.Number, 0x0F, 0x10); // movsd xmm0, [number]
            }

            asm.Raw(0xE8);                                              // call writing
            asm.Relative(writing);
            asm.Jump(X86Condition.NotEqual, slow);
            asm.Jump(done);
        });
        stubs.Add(() =>
        {
            asm.Bind(behind);
            asm.Jump(X86Condition.NotEqual, slow);
            M(0, false, Rdx, Rax, UbcBlock.Length, 0x3B);               // cmp edx, [rax+Length]
            asm.Jump(X86Condition.NotEqual, slow);
            M(0, false, Rdx, Rax, UbcBlock.ElementRoom, 0x3B);          // cmp edx, [rax+ElementRoom]
            asm.Jump(X86Condition.AboveOrEqual, slow);
            var site = Site(step);
            Read32(R8, Rax, UbcBlock.Form);
            M(0, false, R8, Rcx, site + UbcSite.Form, 0x3B);          // cmp r8d, [rcx+Layout]
            asm.Jump(X86Condition.NotEqual, slow);
            Epoch(site, slow);
            M(0, false, 0, Rax, UbcBlock.Filled, 0x83);                 // add dword [rax+Filled], 1
            asm.Raw(1);
            M(0, false, 0, Rax, UbcBlock.Length, 0x83);                 // add dword [rax+Length], 1
            asm.Raw(1);
            asm.Raw(0x48, 0xC1, 0xE2, 0x04);                            // shl rdx, 4
            M(0, true, Rdx, Rax, UbcBlock.Elements, 0x03);
            asm.Jump(write);
        });
        Beside(step, slow);
    }

    // ---- numbers of the machine --------------------------------------------------------------------

    // Where the code that reads and writes an element of a raw block is.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2BD980
    // Broiler-Human:        PENDING
    private readonly int reading, writing;

    /// <summary>What both begin with: the address of the block's elements in r8 and their kind in r9d, once edx is the index of one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=8B32F2
    // Broiler-Falsified-If: an index past the last element passes
    // Broiler-Human:        PENDING
    private void Raw(int other)
    {
        M(0, false, 7, Rax, UbcBlock.Kind, 0x83);                       // cmp dword [rax+Kind], Raw
        asm.Raw(UbcBlock.Raw);
        asm.Jump(X86Condition.NotEqual, other);
        M(0, false, Rdx, Rax, UbcBlock.Filled, 0x3B);                   // cmp edx, [rax+Filled]
        asm.Jump(X86Condition.AboveOrEqual, other);
        Read64(R8, Rax, UbcBlock.Elements);
        Read32(R9, Rax, UbcBlock.ElementKind);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=FCC4F1
    // Broiler-Human:        PENDING
    private void Case(UbcRaw kind, int next)
    {
        asm.Raw(0x41, 0x83, 0xF9, (byte)kind);                          // cmp r9d, kind
        asm.Jump(X86Condition.NotEqual, next);
    }

    /// <summary>
    /// Writes what reads element edx of the block at rax: its cell in xmm0 and the flags for zero, or the flags for not zero where the family's routine has to. It changes rcx, r8 and r9.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=EA178F
    // Broiler-Falsified-If: xmm0 holds another number than the family's routine would answer
    // Broiler-Human:        PENDING
    private void Reading()
    {
        var other = asm.Label();
        var whole = asm.Label();
        var done = asm.Label();
        Raw(other);
        One(UbcRaw.Double, false, 0xF2, 0x41, 0x0F, 0x10, 0x04, 0xD0);  // movsd xmm0, [r8+rdx*8]
        One(UbcRaw.Byte, true, 0x41, 0x0F, 0xB6, 0x0C, 0x10);           // movzx ecx, byte [r8+rdx]
        One(UbcRaw.SignedWord, true, 0x41, 0x8B, 0x0C, 0x90);           // mov ecx, [r8+rdx*4]
        One(UbcRaw.Single, false, 0xF3, 0x41, 0x0F, 0x5A, 0x04, 0x90);  // cvtss2sd xmm0, [r8+rdx*4]
        One(UbcRaw.Half, true, 0x41, 0x0F, 0xB7, 0x0C, 0x50);           // movzx ecx, word [r8+rdx*2]
        One(UbcRaw.SignedHalf, true, 0x41, 0x0F, 0xBF, 0x0C, 0x50);     // movsx ecx, word [r8+rdx*2]
        One(UbcRaw.SignedByte, true, 0x41, 0x0F, 0xBE, 0x0C, 0x10);     // movsx ecx, byte [r8+rdx]
        One(UbcRaw.ClampedByte, true, 0x41, 0x0F, 0xB6, 0x0C, 0x10);

        // A word without a sign is the one kind that is not whole in thirty-two bits with one.
        Case(UbcRaw.Word, other);
        asm.Raw(0x41, 0x8B, 0x0C, 0x90);
        asm.Raw(0xF2, 0x48, 0x0F, 0x2A, 0xC1);                          // cvtsi2sd xmm0, rcx
        asm.Jump(done);
        asm.Bind(whole);
        asm.Raw(0xF2, 0x0F, 0x2A, 0xC1);                                // cvtsi2sd xmm0, ecx
        asm.Bind(done);
        M(0x66, false, 0, R15, UbcShared.NumberTag, 0x0F, 0x16);        // movhpd xmm0, [r15+NumberTag]
        asm.Raw(0x31, 0xC9, 0xC3);                                      // xor ecx, ecx; ret
        asm.Bind(other);
        asm.Raw(0x48, 0x85, 0xE4, 0xC3);                                // test rsp, rsp; ret

        void One(UbcRaw kind, bool counts, params System.ReadOnlySpan<byte> load)
        {
            var next = asm.Label();
            Case(kind, next);
            asm.Raw(load);
            asm.Jump(counts ? whole : done);
            asm.Bind(next);
        }
    }

    /// <summary>
    /// Writes what answers in xmm0 for the cell at rax by the site at rcx, where the cell names no laid block: with the zero flag, or without it where the site has nothing on it. It
    /// changes rcx, rdx and r8.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=BDE920
    // Broiler-Falsified-If: it answers with a note about another value, of an epoch that is over or of another domain, or with another text's length
    // Broiler-Human:        PENDING
    private void Noting()
    {
        var text = asm.Label();
        var ask = asm.Label();
        var hit = asm.Label();
        var known = asm.Label();
        var fail = asm.Label();
        CompareTag(Rax, 0, layout.TextTag);
        asm.Jump(X86Condition.Equal, text);
        asm.Raw(0xBA);                                                  // mov edx, Handled
        asm.Imm32(UbcSite.Handled);
        CompareTag(Rax, 0, layout.ObjectTag);
        asm.Jump(X86Condition.Equal, ask);
        CompareTag(Rax, 0, layout.EnterTag);
        asm.Jump(X86Condition.NotEqual, fail);
        asm.Raw(0xBA);                                                  // mov edx, Entered
        asm.Imm32(UbcSite.Entered);
        asm.Bind(ask);
        Read64(R8, Rax, layout.Number);
        Either(known);
        asm.Bind(text);
        asm.Raw(0xBA);                                                  // mov edx, Text
        asm.Imm32(UbcSite.Text);
        Read32(R8, R15, UbcShared.Domain);
        Either(hit);
        asm.Bind(fail);
        asm.Raw(0x48, 0x85, 0xE4, 0xC3);                                // test rsp, rsp; ret
        asm.Bind(hit);
        M(0, false, 7, Rcx, UbcSite.How, 0x83);                         // cmp dword [rcx+How], Long
        asm.Raw(unchecked((byte)UbcSite.Long));
        asm.Jump(X86Condition.NotEqual, known);
        Read32(Rdx, Rax, layout.Number);
        asm.Raw(0x48, 0xC1, 0xE2, 0x04);                                // shl rdx, 4
        M(0, true, Rdx, R15, UbcShared.HeldAt, 0x03);                   // add rdx, [r15+HeldAt]
        Read32(Rdx, Rdx, UbcHeld.Length);
        asm.Raw(0xF2, 0x48, 0x0F, 0x2A, 0xC2);                          // cvtsi2sd xmm0, rdx
        M(0x66, false, 0, R15, UbcShared.NumberTag, 0x0F, 0x16);        // movhpd xmm0, [r15+NumberTag]
        asm.Raw(0x31, 0xC9, 0xC3);                                      // xor ecx, ecx; ret
        asm.Bind(known);
        Epoch(0, fail);
        M(0, true, Rdx, Rcx, UbcSite.How, 0x63);                        // movsxd rdx, [rcx+How]
        M(0, true, Rdx, R15, UbcShared.NotesAt, 0x03);                  // add rdx, [r15+NotesAt]
        ReadCell(Rdx, 0);
        asm.Raw(0x31, 0xC9, 0xC3);                                      // xor ecx, ecx; ret

        // Whichever of the two is of the kind in edx and about the word in r8.
        void Either(int found)
        {
            var second = asm.Label();
            M(0, false, Rdx, Rcx, UbcSite.Form, 0x3B);                  // cmp edx, [rcx+Form]
            asm.Jump(X86Condition.NotEqual, second);
            M(0, true, R8, Rcx, UbcSite.Word, 0x3B);                    // cmp r8, [rcx+Word]
            asm.Jump(X86Condition.Equal, found);
            asm.Bind(second);
            asm.Raw(0x48, 0x83, 0xC1, UbcSite.Way);                     // add rcx, Way
            M(0, false, Rdx, Rcx, UbcSite.Form, 0x3B);
            asm.Jump(X86Condition.NotEqual, fail);
            M(0, true, R8, Rcx, UbcSite.Word, 0x3B);
            asm.Jump(X86Condition.Equal, found);
            asm.Jump(fail);
        }
    }

    /// <summary>Writes what puts the number in xmm0 into element edx of the block at rax, with the flags as <see cref="Reading"/> has them. It changes rcx, r8, r9 and xmm1.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=D61D9E
    // Broiler-Falsified-If: the element holds other bytes than the family's routine would write
    // Broiler-Human:        PENDING
    private void Writing()
    {
        var other = asm.Label();
        var done = asm.Label();
        var clamped = asm.Label();
        var whole = asm.Label();
        Raw(other);
        var single = asm.Label();
        Case(UbcRaw.Double, single);
        asm.Raw(0xF2, 0x41, 0x0F, 0x11, 0x04, 0xD0);                    // movsd [r8+rdx*8], xmm0
        asm.Jump(done);
        asm.Bind(single);
        Case(UbcRaw.Single, clamped);
        asm.Raw(0xF2, 0x0F, 0x5A, 0xC8);                                // cvtsd2ss xmm1, xmm0
        asm.Raw(0xF3, 0x41, 0x0F, 0x11, 0x0C, 0x90);                    // movss [r8+rdx*4], xmm1
        asm.Jump(done);

        // The nearest whole number, an even one of two that are as near, and then the nearest the element can be.
        asm.Bind(clamped);
        Case(UbcRaw.ClampedByte, whole);
        var positive = asm.Label();
        var fits = asm.Label();
        asm.Raw(0xF2, 0x0F, 0x2D, 0xC8);                                // cvtsd2si ecx, xmm0
        asm.Raw(0x83, 0xF9, 0x01);                                      // cmp ecx, 1: only the least of all overflows
        asm.Jump(X86Condition.Overflow, other);
        asm.Raw(0x85, 0xC9);                                            // test ecx, ecx
        asm.Jump(X86Condition.NoSign, positive);
        asm.Raw(0x31, 0xC9);                                            // xor ecx, ecx
        asm.Bind(positive);
        asm.Raw(0x81, 0xF9);                                            // cmp ecx, 255
        asm.Imm32(255);
        asm.Jump(X86Condition.BelowOrEqual, fits);
        asm.Raw(0xB9);                                                  // mov ecx, 255
        asm.Imm32(255);
        asm.Bind(fits);
        asm.Raw(0x41, 0x88, 0x0C, 0x10);                                // mov [r8+rdx], cl
        asm.Jump(done);

        // The low bits of the whole part. What sixty-four of them do not hold, and what is no number, is the routine's.
        asm.Bind(whole);
        asm.Raw(0xF2, 0x48, 0x0F, 0x2C, 0xC8);                          // cvttsd2si rcx, xmm0
        asm.Raw(0x48, 0x83, 0xF9, 0x01);                                // cmp rcx, 1
        asm.Jump(X86Condition.Overflow, other);
        One(UbcRaw.Byte, 0x41, 0x88, 0x0C, 0x10);
        One(UbcRaw.SignedWord, 0x41, 0x89, 0x0C, 0x90);                 // mov [r8+rdx*4], ecx
        One(UbcRaw.Word, 0x41, 0x89, 0x0C, 0x90);
        One(UbcRaw.Half, 0x66, 0x41, 0x89, 0x0C, 0x50);                 // mov [r8+rdx*2], cx
        One(UbcRaw.SignedHalf, 0x66, 0x41, 0x89, 0x0C, 0x50);
        One(UbcRaw.SignedByte, 0x41, 0x88, 0x0C, 0x10);
        asm.Bind(other);
        asm.Raw(0x48, 0x85, 0xE4, 0xC3);                                // test rsp, rsp; ret
        asm.Bind(done);
        asm.Raw(0x31, 0xC9, 0xC3);                                      // xor ecx, ecx; ret

        void One(UbcRaw kind, params System.ReadOnlySpan<byte> store)
        {
            var next = asm.Label();
            Case(kind, next);
            asm.Raw(store);
            asm.Jump(done);
            asm.Bind(next);
        }
    }

    // ---- making blocks -----------------------------------------------------------------------------

    /// <summary>
    /// Writes what makes the plain block the site at rcx says: the block in r11 and the flags for not zero, or the flags for zero where there is none free. It changes r8 and r9.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=1F5AA2
    // Broiler-Falsified-If: a field of the block is not empty, or the block stays on the list
    // Broiler-Human:        PENDING
    private void Making()
    {
        var none = asm.Label();
        var next = asm.Label();
        Read32(R8, Rcx, UbcSite.List);
        R(true, R15, R8, 0x01);                                         // add r8, r15
        Read64(R11, R8, 0);
        R(true, R11, R11, 0x85);                                        // test r11, r11
        asm.Jump(X86Condition.Equal, none);
        Read64(R9, R11, UbcBlock.NextFree);
        Write64(R8, 0, R9);
        Read32(R9, Rcx, UbcSite.Size);
        M(0, true, R9, R15, UbcShared.Given, 0x01);                     // add [r15+Given], r9
        WriteImm32(R11, UbcBlock.Kind, UbcBlock.Plain);
        Read32(R9, Rcx, UbcSite.Form);
        Write64(R11, UbcBlock.Form, R9);
        M(0, true, R9, R11, UbcBlock.PlainHead, 0x8D);                  // lea r9, [r11+PlainHead]
        Write64(R11, UbcBlock.Fields, R9);
        Read32(R8, Rcx, UbcSite.How);
        Write32(R11, UbcBlock.FieldRoom, R8);
        Write32(R11, UbcBlock.FieldSpace, R8);
        asm.Bind(next);
        WriteTag(R9, 0, layout.EmptyTag);
        R(true, 0, R9, 0x83);                                           // add r9, size
        asm.Raw((byte)layout.Size);
        R(false, 1, R8, 0xFF);                                          // dec r8d
        asm.Jump(X86Condition.NotEqual, next);
        R(true, R11, R11, 0x85);
        asm.Bind(none);
        asm.Raw(0xC3);                                                  // ret
    }

    /// <summary>The cell of a block at r11 with a tag, in xmm0. It changes rdx, r9, r11 and xmm1.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=501390
    // Broiler-Falsified-If: xmm0 is another reference, or has another tag
    // Broiler-Human:        PENDING
    private void Named(byte tag)
    {
        Refer();
        asm.Raw(0x66, 0x49, 0x0F, 0x6E, 0xC1);                          // movq xmm0, r9
        asm.Raw(0xBA);                                                  // mov edx, imm32
        asm.Imm32(tag);
        asm.Raw(0x66, 0x48, 0x0F, 0x6E, 0xCA);                          // movq xmm1, rdx
        asm.Raw(0x66, 0x0F, 0x6C, 0xC1);                                // punpcklqdq xmm0, xmm1
    }

    /// <summary>The step's site in rcx, itself and not the unit's first, or the slow way where it has no layout.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=8A8F11
    // Broiler-Human:        PENDING
    private void Maker(in UbcCellStep step, int slow)
    {
        var site = Site(step);
        asm.Raw(0x48, 0x81, 0xC1);                                      // add rcx, imm32
        asm.Imm32(site);
        M(0, false, 7, Rcx, UbcSite.Form, 0x83);                      // cmp dword [rcx+Layout], Nothing
        asm.Raw(unchecked((byte)UbcSite.Nothing));
        asm.Jump(X86Condition.Equal, slow);
    }

    /// <summary>Goes the slow way where the site at rcx is for another domain. It changes r8.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=297F80
    // Broiler-Human:        PENDING
    private void Within(int slow)
    {
        Read32(R8, R15, UbcShared.Domain);
        M(0, true, R8, Rcx, UbcSite.Word, 0x3B);                        // cmp r8, [rcx+Word]
        asm.Jump(X86Condition.NotEqual, slow);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=D83FA7
    // Broiler-Falsified-If: the destination names a block somebody else has, or one that is not empty
    // Broiler-Human:        PENDING
    private void Make(UbcCellStep step)
    {
        var slow = asm.Label();
        Maker(step, slow);
        Within(slow);
        Epoch(0, slow);
        asm.Raw(0xE8);                                                  // call making
        asm.Relative(making);
        asm.Jump(X86Condition.Equal, slow);
        Named(layout.LaidTag);
        WriteCell(Rbx, step.Destination * layout.Size);
        Written(step.Destination);
        Beside(step, slow);
    }

    // Where the code that makes a block for a site is.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F95F95
    // Broiler-Human:        PENDING
    private readonly int making;

    private readonly int noting;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=2A7906
    // Broiler-Falsified-If: the block says it has more elements than were written, or space it has not
    // Broiler-Human:        PENDING
    private void MakeListed(UbcCellStep step)
    {
        var slow = asm.Label();
        var places = step.Places!;
        var size = UbcBlock.Sizes[UbcBlock.SizeOf(UbcBlock.ListedHead + (System.Math.Max(places.Length, 4) * layout.Size))];
        var room = (size - UbcBlock.ListedHead) / layout.Size;
        Maker(step, slow);
        Within(slow);
        Allocate(size, slow);
        WriteImm32(R11, UbcBlock.Kind, UbcBlock.Listed);
        Read32(R9, Rcx, UbcSite.Form);
        Write64(R11, UbcBlock.Form, R9);
        R(false, R9, R9, 0x31);                                         // xor r9d, r9d
        Write64(R11, UbcBlock.Fields, R9);
        Write64(R11, UbcBlock.FieldRoom, R9);
        M(0, true, R9, R11, UbcBlock.ListedHead, 0x8D);                 // lea r9, [r11+ListedHead]
        Write64(R11, UbcBlock.Elements, R9);
        WriteImm32(R11, UbcBlock.Filled, places.Length);
        WriteImm32(R11, UbcBlock.Length, places.Length);
        WriteImm32(R11, UbcBlock.ElementRoom, room);
        WriteImm32(R11, UbcBlock.ElementSpace, room);

        for (var element = 0; element < places.Length; element++)
        {
            Whole(places[element]);
            WriteCell(R11, UbcBlock.ListedHead + (element * layout.Size));
        }

        Named(layout.LaidTag);
        WriteCell(Rbx, step.Destination * layout.Size);
        Written(step.Destination);
        Beside(step, slow);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=8FFA90
    // Broiler-Falsified-If: the block is entered through another row, record, domain or receiver than the family's routine would give it
    // Broiler-Human:        PENDING
    private void MakeEntered(UbcCellStep step)
    {
        var slow = asm.Label();
        Maker(step, slow);

        if (step.Sense)
        {
            M(0, false, 7, Rbx, UbcCellFrame.Beside, 0x83);             // cmp dword [rbx+Beside], 0
            asm.Raw(0);
            asm.Jump(X86Condition.NotEqual, slow);
            CompareTag(Rbx, UbcCellFrame.Made, layout.MissingTag);
            asm.Jump(X86Condition.NotEqual, slow);
        }

        Allocate(UbcBlock.EnteredBytes, slow);
        WriteImm32(R11, UbcBlock.Kind, UbcBlock.Entered);
        Read64(Rdx, Rcx, UbcSite.Word);
        Write64(R11, UbcBlock.Row, Rdx);
        Read64(Rdx, Rbx, UbcCellFrame.Scope);
        Write64(R11, UbcBlock.Around, Rdx);
        Read32(Rdx, R15, UbcShared.Domain);
        Write32(R11, UbcBlock.Domain, Rdx);
        Read32(Rdx, Rbx, UbcCellFrame.Origin);
        Write32(R11, UbcBlock.Domain + 4, Rdx);

        // The bytes behind a tag are the family's in a block, and nobody's in a frame.
        if (step.Sense)
        {
            Read64(Rdx, Rbx, UbcCellFrame.Receiver + layout.Number);
            Write64(R11, UbcBlock.Own + layout.Number, Rdx);
            M(0, false, Rdx, Rbx, UbcCellFrame.Receiver + layout.Tag, 0x0F, 0xB6); // movzx edx, byte [tag]
        }
        else
        {
            asm.Raw(0xBA);                                              // mov edx, imm32
            asm.Imm32(layout.MissingTag);
        }

        Write64(R11, UbcBlock.Own + layout.Tag, Rdx);
        Named(layout.EnterTag);
        WriteCell(Rbx, step.Destination * layout.Size);
        Written(step.Destination);
        Beside(step, slow);
    }
}
