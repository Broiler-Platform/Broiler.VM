// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   42
// Annotated:        42/42
// Exempt:           2
// Human-reviewed:   0/42
// IP risk:          Low
// Security risk:    Critical
// Criteria:         29/29
// Resource impact:  1/10 max
// Unverified:       42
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
    // More than the longest of these sequences takes with what stands beside it, but for the routine.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=720125
    // Broiler-Human:        PENDING
    private const ulong FieldBytes = 192, ListedBytes = 208, ConstructBytes = 184, DescendsBytes = 352;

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
    /// Leaves in rdx where the field is if the first of the site's two layouts is the block's and the field its own, and goes to <paramref name="other"/> for anything else, with rcx at the unit's
    /// first site and in edx the block's layout, or what the site says of the field, which is below zero.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=39A87A
    // Broiler-Falsified-If: rdx is anything but the offset of the field in a block of the layout compared, or the address of the cell that answers for it
    // Broiler-Human:        PENDING
    private void Known(in UbcCellStep step, int other)
    {
        var site = Site(step);
        Read32(Rdx, Rax, UbcBlock.Form);
        M(0, false, Rdx, Rcx, site + UbcSite.Form, 0x3B);               // cmp edx, [rcx+Form]
        asm.Jump(X86Condition.NotEqual, other);
        M(0, true, Rdx, Rcx, site + UbcSite.How, 0x63);                 // movsxd rdx, [rcx+How]
        R(true, Rdx, Rdx, 0x85);                                        // test rdx, rdx
        asm.Jump(X86Condition.Sign, other);
        M(0, true, Rdx, Rax, UbcBlock.Fields, 0x03);                    // add rdx, [rax+Fields]
    }

    // Has rcx be the address of the site it is an offset of, or of the unit's first.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=115C9F
    // Broiler-Human:        PENDING
    private void AddSite(int site)
    {
        if (site == 0)
        {
            return;
        }

        var small = site <= sbyte.MaxValue;
        asm.Raw(0x48, small ? (byte)0x83 : (byte)0x81, 0xC1);           // add rcx, imm

        if (small)
        {
            asm.Raw((byte)site);
        }
        else
        {
            asm.Imm32(site);
        }
    }

    /// <summary>The offset of the step's site in ecx, for a part that begins with <see cref="AtSite"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F86F60
    // Broiler-Human:        PENDING
    private void NameSite(in UbcCellStep step)
    {
        asm.Raw(0xB9);                                                  // mov ecx, imm32
        asm.Imm32(checked(step.Slot * UbcSite.Bytes));
    }

    /// <summary>What a part that is told a site begins with: its address in rcx. It changes rdx.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E52988
    // Broiler-Falsified-If: rcx is not the site of the unit whose frame rbx is
    // Broiler-Human:        PENDING
    private void AtSite()
    {
        Read64(Rdx, Rbx, UbcCellFrame.Row);
        M(0, true, Rcx, Rdx, UbcUnitRow.Sites, 0x03);                   // add rcx, [rdx+Sites]
    }

    /// <summary>
    /// What is left of <see cref="Known"/> once the first layout was not the block's: with rcx at the site's second, the field's address in rdx where it is that one's own, and on to
    /// <paramref name="other"/> where it is not. A block with neither layout goes to <paramref name="fail"/>.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=A3FBE6
    // Broiler-Falsified-If: a layout the site does not name is taken for one of its two
    // Broiler-Human:        PENDING
    private void Second(int other, int fail)
    {
        asm.Raw(0x48, 0x83, 0xC1, UbcSite.Way);                         // add rcx, Way
        Own(other, fail);
    }

    /// <summary>What is left once neither of the site's layouts was the block's, with rcx at the second: the same of the way the table has for the site and the layout. It changes r8 and r9.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C08BD9
    // Broiler-Falsified-If: a way of another site or layout is followed
    // Broiler-Human:        PENDING
    private void Further(int other, int fail)
    {
        Way(Rdx, R8, fail);
        Own(other, fail);
    }

    /// <summary>
    /// Has rcx, which is at the second way of a site, be at the one the table has in the place for the site and the number in <paramref name="about"/>, or goes to <paramref name="fail"/> where that is
    /// another site's. What it is about is still to be compared. It changes r9 and <paramref name="table"/>.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=FF97EA
    // Broiler-Falsified-If: rcx is anywhere but at an entry of the table whose site is the one it was at
    // Broiler-Human:        PENDING
    private void Way(int about, int table, int fail)
    {
        asm.Raw(0x48, 0x83, 0xE9, UbcSite.Way);                         // sub rcx, Way
        Read64(table, R15, UbcShared.WaysAt);
        R(true, table, table, 0x85);                                    // test table, table
        asm.Jump(X86Condition.Equal, fail);
        R(false, R9, about, 0x69);                                      // imul r9d, about, Spread
        asm.Imm32(UbcWays.Spread);
        R(false, Rcx, R9, 0x01);                                        // add r9d, ecx
        asm.Raw(0x41, 0x81, 0xE1);                                      // and r9d, mask
        asm.Imm32((UbcWays.Count - 1) * UbcWays.Bytes);
        R(true, R9, table, 0x01);                                       // add table, r9
        M(0, true, Rcx, table, UbcWays.Site, 0x3B);                     // cmp rcx, [table+Site]
        asm.Jump(X86Condition.NotEqual, fail);
        R(true, table, Rcx, 0x89);                                      // mov rcx, table
    }

    // The field's address in rdx, where the way at rcx is of the layout in edx and the field the block's own.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D465F0
    // Broiler-Falsified-If: rdx is not the address the way says, or the way is of another layout
    // Broiler-Human:        PENDING
    private void Own(int other, int fail)
    {
        M(0, false, Rdx, Rcx, UbcSite.Form, 0x3B);                      // cmp edx, [rcx+Form]
        asm.Jump(X86Condition.NotEqual, fail);
        M(0, true, Rdx, Rcx, UbcSite.How, 0x63);                        // movsxd rdx, [rcx+How]
        R(true, Rdx, Rdx, 0x85);                                        // test rdx, rdx
        asm.Jump(X86Condition.Sign, other);
        M(0, true, Rdx, Rax, UbcBlock.Fields, 0x03);                    // add rdx, [rax+Fields]
    }

    /// <summary>
    /// Writes what reads a field of the block at rax by the site at rcx, where the first of its layouts is not the block's or the field is not its own: the cell in xmm0, in rdx the address of one with
    /// the same tag, and the flags for zero, or the flags for not zero where the family's routine has to. It changes rcx, r8 and r9.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C8B7A5
    // Broiler-Falsified-If: a cell is answered that the family's routine would not have answered, or a getter's call is not paid for
    // Broiler-Human:        PENDING
    private void Finding()
    {
        var second = asm.Label();
        var other = asm.Label();
        var fail = asm.Label();
        var length = asm.Label();
        var free = asm.Label();
        var further = asm.Label();
        var own = asm.Label();

        // What the step found out is in edx: the block's layout, which the first is not and which is never below zero, or what the first says of a field that is not the block's own. That is
        // most often a method, which is why it goes straight on.
        R(false, Rdx, Rdx, 0x85);                                       // test edx, edx
        asm.Jump(X86Condition.NoSign, second);
        asm.Bind(other);
        Epoch(0, fail);
        asm.Raw(0x83, 0xFA, unchecked((byte)UbcSite.Long));             // cmp edx, Long
        asm.Jump(X86Condition.Equal, length);
        Read64(Rdx, Rcx, UbcSite.Word);
        ReadCell(Rdx, 0);
        asm.Raw(0x31, 0xC9, 0xC3);                                      // xor ecx, ecx; ret
        asm.Bind(second);
        Second(other, further);
        asm.Bind(own);
        ReadCell(Rdx, 0);
        asm.Raw(0x31, 0xC9, 0xC3);
        asm.Bind(further);
        Further(other, fail);
        asm.Jump(own);
        asm.Bind(length);

        // Where the length is a getter's to say, the word is what calling it costs, and there has to be a frame's depth left for it.
        Read64(R8, Rcx, UbcSite.Word);
        R(true, R8, R8, 0x85);                                          // test r8, r8
        asm.Jump(X86Condition.Equal, free);
        M(0, false, 7, R15, UbcShared.Depth, 0x83);                     // cmp dword [r15+Depth], 0
        asm.Raw(0);
        asm.Jump(X86Condition.LessOrEqual, fail);
        M(0, true, R8, R15, UbcShared.Owed, 0x01);                      // add [r15+Owed], r8
        asm.Bind(free);
        Read32(Rdx, Rax, UbcBlock.Length);
        asm.Raw(0xF2, 0x48, 0x0F, 0x2A, 0xC2);                          // cvtsi2sd xmm0, rdx
        M(0, true, Rdx, R15, UbcShared.NumberTag - layout.Tag, 0x8D);   // lea rdx, [r15+..]
        Number();
        Fails(fail);
    }

    /// <summary>
    /// Writes what finds where a field of the block at rax is written to by the site at rcx, where the first of its layouts is not the block's or the field is not its own: the address in rdx and the
    /// flags for zero, or the flags for not zero with nothing changed. A field the block gets with this is its own from here on. It changes rcx, rdx, r8 and r9.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C48070
    // Broiler-Falsified-If: a block is given a layout with a field it has no room for, or an address is answered that the family's routine would not have written to
    // Broiler-Human:        PENDING
    private void Placing()
    {
        var second = asm.Label();
        var other = asm.Label();
        var fail = asm.Label();
        var away = asm.Label();
        var further = asm.Label();
        R(false, Rdx, Rdx, 0x85);                                       // test edx, edx
        asm.Jump(X86Condition.NoSign, second);
        asm.Bind(other);
        Epoch(0, fail);
        asm.Raw(0x83, 0xFA, unchecked((byte)UbcSite.Away));             // cmp edx, Away
        asm.Jump(X86Condition.Equal, away);
        asm.Raw(0x81, 0xE2);                                            // and edx, the offset's bits
        asm.Imm32(int.MaxValue);
        R(false, Rdx, R8, 0x89);                                        // mov r8d, edx
        R(false, 5, R8, 0xC1);                                          // shr r8d, 4
        asm.Raw(4);
        M(0, false, R8, Rax, UbcBlock.FieldRoom, 0x3B);                 // cmp r8d, [rax+FieldRoom]
        asm.Jump(X86Condition.AboveOrEqual, fail);
        Read64(R8, Rcx, UbcSite.Word);
        Write32(Rax, UbcBlock.Form, R8);
        M(0, true, Rdx, Rax, UbcBlock.Fields, 0x03);
        asm.Raw(0x31, 0xC9, 0xC3);                                      // xor ecx, ecx; ret
        asm.Bind(second);
        Second(other, further);
        asm.Raw(0x31, 0xC9, 0xC3);
        asm.Bind(further);
        Further(other, fail);
        asm.Raw(0x31, 0xC9, 0xC3);
        asm.Bind(away);
        Read64(Rdx, Rcx, UbcSite.Word);
        asm.Raw(0x31, 0xC9, 0xC3);
        Fails(fail);
    }

    /// <summary>Whether what the first place names descends from what the second makes, as the step's site has it for the one's layout and the other's block.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=F85BAA
    // Broiler-Falsified-If: an answer is written that the site has for another layout, another block, another domain or an epoch that is over
    // Broiler-Human:        PENDING
    private void Descends(UbcCellStep step)
    {
        var slow = asm.Label();
        var none = asm.Label();
        var known = asm.Label();
        var written = asm.Label();
        var (whose, lies) = Where(step.Places![1], R10);
        CompareTag(whose, lies, layout.EnterTag);
        asm.Jump(X86Condition.NotEqual, slow);
        Read64(R11, whose, lies + layout.Number);
        AddSite(Site(step));
        Read32(R8, R15, UbcShared.Domain);
        M(0, false, R8, Rcx, UbcSite.Whose, 0x3B);                      // cmp r8d, [rcx+Whose]
        asm.Jump(X86Condition.NotEqual, slow);
        Laid(step.Places[0], slow, none);
        Read32(Rdx, Rax, UbcBlock.Form);
        M(0, false, Rdx, Rcx, UbcSite.Form, 0x3B);                      // cmp edx, [rcx+Form]
        asm.Jump(X86Condition.Equal, known);
        asm.Raw(0x48, 0x83, 0xC1, UbcSite.Way);                         // add rcx, Way
        M(0, false, Rdx, Rcx, UbcSite.Form, 0x3B);
        asm.Jump(X86Condition.NotEqual, slow);
        asm.Bind(known);
        Epoch(0, slow);
        M(0, true, R11, Rcx, UbcSite.Word, 0x3B);                       // cmp r11, [rcx+Word]
        asm.Jump(X86Condition.NotEqual, slow);
        Read32(Rax, Rcx, UbcSite.How);
        asm.Bind(written);
        Truth(step.Destination);
        Put(() =>
        {
            // Nothing that names no object descends from anything, whatever the layouts are the site has beside that block. One named by its handle, or that can be entered, is the routine's.
            asm.Bind(none);
            var (subject, offset) = Where(step.Places[0], R10);
            M(0, false, Rax, subject, offset + layout.Tag, 0x0F, 0xB6); // movzx eax, byte [tag]
            asm.Raw(0x3C, layout.ObjectTag);                            // cmp al, imm8
            asm.Jump(X86Condition.Equal, slow);
            asm.Raw(0x3C, layout.EnterTag);                             // cmp al, imm8
            asm.Jump(X86Condition.Equal, slow);
            Epoch(0, slow);
            M(0, true, R11, Rcx, UbcSite.Word, 0x3B);
            asm.Jump(X86Condition.NotEqual, slow);
            asm.Raw(0x31, 0xC0);                                        // xor eax, eax
            asm.Jump(written);
        });
        Beside(step, slow);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=6339D1
    // Broiler-Falsified-If: the destination holds another field, or one of an epoch that is over
    // Broiler-Human:        PENDING
    private void Field(UbcCellStep step)
    {
        var slow = asm.Label();
        var other = asm.Label();
        var done = asm.Label();
        var elsewhere = asm.Label();
        Laid(step.Places![0], slow, elsewhere);
        Known(step, other);
        ReadCell(Rdx, 0);
        asm.Bind(done);
        WriteCell(Rbx, step.Destination * layout.Size);
        Written(step.Destination);
        var after = asm.Label();
        asm.Bind(after);
        var owed = pending;
        stubs.Add(new Later(LaterKind.Field, at, slow, other, elsewhere, done, after, owed));
    }

    /// <summary>What stands beside a field read: its other ways to be found, and the routine.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=C53C00
    // Broiler-Human:        PENDING
    private void Fields(in UbcCellStep step, int slow, int other, int elsewhere, int done, int after, int owed)
    {
        asm.Bind(elsewhere);
        var (from, offset) = Where(step.Places![0], Rax);
        M(0, true, Rax, from, offset, 0x8D);                            // lea rax, [cell]
        NameSite(step);
        asm.Raw(0xE8);                                                  // call noting
        asm.Relative(Part(Notes));
        asm.Jump(X86Condition.Equal, done);
        asm.Jump(slow);
        asm.Bind(other);
        AddSite(step.Slot * UbcSite.Bytes);
        asm.Raw(0xE8);                                                  // call finding
        asm.Relative(Part(Finds));
        asm.Jump(X86Condition.Equal, done);
        Routine(step, slow, owed, after, done);
    }

    /// <summary>What stands beside a field written: its other ways to be found, and the routine.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=ABF51E
    // Broiler-Human:        PENDING
    private void SetFields(in UbcCellStep step, int slow, int other, int write, int after, int owed)
    {
        asm.Bind(other);
        AddSite(step.Slot * UbcSite.Bytes);
        asm.Raw(0xE8);                                              // call placing
        asm.Relative(Part(Puts));
        asm.Jump(X86Condition.Equal, write);

        // What a setter answers is nobody's.
        Routine(step, slow, owed, after, after);
    }

    /// <summary>What stands beside an element read: a raw block, a text, and the routine.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=76BFB7
    // Broiler-Human:        PENDING
    private void Elements(in UbcCellStep step, int slow, int raw, int elsewhere, int done, int after, int owed)
    {
        var answered = asm.Label();
        asm.Bind(raw);
        asm.Raw(0xE8);                                              // call reading
        asm.Relative(reading);
        asm.Jump(answered);
        asm.Bind(elsewhere);
        Address(step.Places![0], slow);
        asm.Raw(0xE8);                                              // call uniting
        asm.Relative(Part(Units));
        asm.Bind(answered);
        asm.Jump(X86Condition.Equal, done);
        Routine(step, slow, owed, after);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=13764A
    // Broiler-Falsified-If: a field is written that the site does not say, or one is added to a block that takes none
    // Broiler-Human:        PENDING
    private void SetField(UbcCellStep step)
    {
        var slow = asm.Label();
        var other = asm.Label();
        var write = asm.Label();
        Laid(step.Places![0], slow);
        Known(step, other);
        asm.Bind(write);
        Whole(step.Places[1]);
        WriteCell(Rdx, 0);
        var after = asm.Label();
        asm.Bind(after);
        held = -1;
        var owed = pending;
        stubs.Add(new Later(LaterKind.SetField, at, slow, other, write, After: after, Owed: owed));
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=362328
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
        var after = asm.Label();
        asm.Bind(after);
        var owed = pending;
        stubs.Add(new Later(LaterKind.Element, at, slow, raw, elsewhere, done, after, owed));
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=B8009B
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
        Put(() =>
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
        Put(() =>
        {
            asm.Bind(behind);
            Behind(step, slow);
            asm.Jump(write);
        });
        Beside(step, slow);
    }

    /// <summary>
    /// Has the listed block at rax have an element more, and its address in rdx, where the index in edx is the one behind its last and the step's site says that nobody else would have it. The flags are
    /// of the index and how many there are. It changes rcx and r8.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=6FFB05
    // Broiler-Falsified-If: a block gets an element it has no room for, or one where something it inherits from may have it
    // Broiler-Human:        PENDING
    private void Behind(in UbcCellStep step, int slow)
    {
        asm.Jump(X86Condition.NotEqual, slow);
        M(0, false, Rdx, Rax, UbcBlock.Length, 0x3B);                   // cmp edx, [rax+Length]
        asm.Jump(X86Condition.NotEqual, slow);
        M(0, false, Rdx, Rax, UbcBlock.ElementRoom, 0x3B);              // cmp edx, [rax+ElementRoom]
        asm.Jump(X86Condition.AboveOrEqual, slow);
        var site = Site(step);
        Read32(R8, Rax, UbcBlock.Form);
        M(0, false, R8, Rcx, site + UbcSite.Form, 0x3B);                // cmp r8d, [rcx+Layout]
        asm.Jump(X86Condition.NotEqual, slow);
        Epoch(site, slow);
        M(0, false, 0, Rax, UbcBlock.Filled, 0x83);                     // add dword [rax+Filled], 1
        asm.Raw(1);
        M(0, false, 0, Rax, UbcBlock.Length, 0x83);                     // add dword [rax+Length], 1
        asm.Raw(1);
        asm.Raw(0x48, 0xC1, 0xE2, 0x04);                                // shl rdx, 4
        M(0, true, Rdx, Rax, UbcBlock.Elements, 0x03);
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
    /// Writes what reads element edx of the block at rax: its cell in xmm0, its whole part in r8 or the least number there is where that holds none, and the flags for zero; or the flags for not zero
    /// where the family's routine has to. It changes rcx, r8 and r9.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=2613E1
    // Broiler-Falsified-If: xmm0 holds another number than the family's routine would answer
    // Broiler-Human:        PENDING
    private void Reading()
    {
        var other = asm.Label();
        var whole = asm.Label();
        var real = asm.Label();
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
        R(true, Rcx, R8, 0x89);                                         // mov r8, rcx
        asm.Raw(0x0F, 0x57, 0xC0, 0xF2, 0x48, 0x0F, 0x2A, 0xC1);        // xorps xmm0, xmm0; cvtsi2sd xmm0, rcx
        asm.Jump(done);
        asm.Bind(real);
        asm.Raw(0xF2, 0x4C, 0x0F, 0x2C, 0xC0);                          // cvttsd2si r8, xmm0
        asm.Jump(done);
        asm.Bind(whole);
        R(true, R8, Rcx, 0x63);                                         // movsxd r8, ecx
        asm.Raw(0x0F, 0x57, 0xC0, 0xF2, 0x0F, 0x2A, 0xC1);              // xorps xmm0, xmm0; cvtsi2sd xmm0, ecx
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
            asm.Jump(counts ? whole : real);
            asm.Bind(next);
        }
    }

    /// <summary>
    /// Writes what answers in xmm0 for the cell at rax by the site at rcx, where the cell names no laid block: with the zero flag and in rdx the address of a cell with the answer's tag, or without the
    /// flag where the site has nothing on it. It changes rax, rcx, r8 and r9.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=11AB62
    // Broiler-Falsified-If: it answers with a note about another value, of an epoch that is over or of another domain, or with another text's length
    // Broiler-Human:        PENDING
    private void Noting()
    {
        var text = asm.Label();
        var ask = asm.Label();
        var hit = asm.Label();
        var known = asm.Label();
        var fail = asm.Label();
        var further = asm.Label();
        AtSite();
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
        Either(known, further);
        asm.Bind(text);
        asm.Raw(0xBA);                                                  // mov edx, Text
        asm.Imm32(UbcSite.Text);
        Read32(R8, R15, UbcShared.Domain);
        Either(hit, fail);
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
        M(0, true, Rdx, R15, UbcShared.NumberTag - layout.Tag, 0x8D);   // lea rdx, [r15+..]
        Number();
        asm.Bind(further);
        R(true, R8, R9, 0x89);                                          // mov r9, r8
        R(true, 5, R9, 0xC1);                                           // shr r9, AddressShift
        asm.Raw(UbcBlock.AddressShift);
        R(false, R8, R9, 0x31);                                         // xor r9d, r8d
        Way(R9, Rax, fail);
        M(0, false, Rdx, Rcx, UbcSite.Form, 0x3B);                      // cmp edx, [rcx+Form]
        asm.Jump(X86Condition.NotEqual, fail);
        M(0, true, R8, Rcx, UbcSite.Word, 0x3B);                        // cmp r8, [rcx+Word]
        asm.Jump(X86Condition.NotEqual, fail);
        asm.Bind(known);
        Epoch(0, fail);
        M(0, true, Rdx, Rcx, UbcSite.How, 0x63);                        // movsxd rdx, [rcx+How]
        M(0, true, Rdx, R15, UbcShared.NotesAt, 0x03);                  // add rdx, [r15+NotesAt]
        ReadCell(Rdx, 0);
        asm.Raw(0x31, 0xC9, 0xC3);                                      // xor ecx, ecx; ret

        // Whichever of the two is of the kind in edx and about the word in r8. For neither, rcx is at the second.
        void Either(int found, int neither)
        {
            var second = asm.Label();
            M(0, false, Rdx, Rcx, UbcSite.Form, 0x3B);                  // cmp edx, [rcx+Form]
            asm.Jump(X86Condition.NotEqual, second);
            M(0, true, R8, Rcx, UbcSite.Word, 0x3B);                    // cmp r8, [rcx+Word]
            asm.Jump(X86Condition.Equal, found);
            asm.Bind(second);
            asm.Raw(0x48, 0x83, 0xC1, UbcSite.Way);                     // add rcx, Way
            M(0, false, Rdx, Rcx, UbcSite.Form, 0x3B);
            asm.Jump(X86Condition.NotEqual, neither);
            M(0, true, R8, Rcx, UbcSite.Word, 0x3B);
            asm.Jump(X86Condition.Equal, found);
            asm.Jump(neither);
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F18122
    // Broiler-Human:        PENDING
    private void Maker(in UbcCellStep step, int slow)
    {
        AddSite(Site(step));
        Forms(slow);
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=1DDEFB
    // Broiler-Falsified-If: the destination names a block somebody else has, or one that is not empty
    // Broiler-Human:        PENDING
    private void Make(UbcCellStep step) => Made(step, Makes);

    /// <summary>Has a part make the step's block, by its site.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=55B0A2
    // Broiler-Human:        PENDING
    private void Made(UbcCellStep step, int part)
    {
        var slow = asm.Label();
        NameSite(step);
        asm.Raw(0xE8);                                                  // call part
        asm.Relative(Part(part));
        asm.Jump(X86Condition.NotEqual, slow);
        WriteCell(Rbx, step.Destination * layout.Size);
        Written(step.Destination);
        Beside(step, slow);
    }

    /// <summary>Goes to <paramref name="fail"/> where the site at rcx has no layout.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=B54856
    // Broiler-Human:        PENDING
    private void Forms(int fail)
    {
        M(0, false, 7, Rcx, UbcSite.Form, 0x83);                        // cmp dword [rcx+Form], Nothing
        asm.Raw(unchecked((byte)UbcSite.Nothing));
        asm.Jump(X86Condition.Equal, fail);
    }

    /// <summary>
    /// Writes what makes a plain block for the site ecx names: its cell in xmm0 and the flags for zero, or the flags for not zero where the family's routine has to. It changes rcx, rdx, r8, r9, r11
    /// and xmm1.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=13B8D3
    // Broiler-Falsified-If: a block is made by a site of another domain or of an epoch that is over
    // Broiler-Human:        PENDING
    private void MakingPlain()
    {
        var fail = asm.Label();
        AtSite();
        Forms(fail);
        Within(fail);
        Epoch(0, fail);
        asm.Raw(0xE8);                                                  // call making
        asm.Relative(making);
        asm.Jump(X86Condition.Equal, fail);
        Named(layout.LaidTag);
        asm.Raw(0x31, 0xC9, 0xC3);                                      // xor ecx, ecx; ret
        Fails(fail);
    }

    // Where the code that makes a block for a site is.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F95F95
    // Broiler-Human:        PENDING
    private readonly int making;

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

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=00BAC6
    // Broiler-Human:        PENDING
    private void MakeEntered(UbcCellStep step) => Made(step, step.Sense ? ClosesOver : Closes);

    /// <summary>
    /// Writes what makes a block for a unit by the site ecx names, with the receiver of the frame in it where it <paramref name="keeps"/> one, and answers as <see cref="MakingPlain"/> does.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=3F1F07
    // Broiler-Falsified-If: the block is entered through another row, record, domain or receiver than the family's routine would give it
    // Broiler-Human:        PENDING
    private void MakingEntered(bool keeps)
    {
        var slow = asm.Label();
        AtSite();
        Forms(slow);

        if (keeps)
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
        if (keeps)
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
        asm.Raw(0x31, 0xC9, 0xC3);                                      // xor ecx, ecx; ret
        Fails(slow);
    }
}
