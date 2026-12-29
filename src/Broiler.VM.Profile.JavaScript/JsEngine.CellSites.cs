// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   15
// Annotated:        15/15
// Exempt:           3
// Human-reviewed:   0/15
// IP risk:          Low
// Security risk:    High
// Criteria:         9/9
// Resource impact:  2/10 max
// Unverified:       15
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4AD97C
// Broiler-Human:        PENDING
internal sealed unsafe partial class JsEngine
{
    /// <summary>The part that has an instruction's site remember what a routine found, so that emitted code need not ask again.</summary>
    /// <remarks>
    /// <b>What is remembered is what <see cref="JsEngine.GetNamed"/> and its like remember</b>, by the same reasons: that an object of one shape has a property in one place, and that nothing up its
    /// chain has changed for as long as the epoch stands.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0BE0F6
    // Broiler-Human:        PENDING
    internal sealed unsafe partial class JsCellRun
    {
        // After so many misses a site has more layouts than it can know, and is told of one in so many.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=896D2E
        // Broiler-Human:        PENDING
        private const int Patience = 32;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A73FD2
        // Broiler-Human:        PENDING
        private const int Misses = UbcSite.Way * 2;

        /// <summary>
        /// The object a target is, if it lies in a block, or can and does from here on; null for any other value. An operand that named it by its handle names it by its block afterwards.
        /// </summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D90010
        // Broiler-Falsified-If: the operand names another object afterwards
        // Broiler-Human:        PENDING
        private JsObject? Lies(View act, int place, in JsValue target)
        {
            if (target.AsObjectOrNull() is not { } subject || memory.ReferenceTo(subject) is not (var reference and not 0))
            {
                return null;
            }

            if (place >= 0 && (JsValueCell*)act.At + place is var cell && cell->Tag == JsType.Object)
            {
                cell->Put(reference, JsValueCell.Laid);
                memory.Healed();
            }

            return subject;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2AAEAC
        // Broiler-Human:        PENDING
        private static byte* SiteOf(View act, int site)
        {
            var at = *(byte**)(act.RowAt + UbcUnitRow.Sites) + ((long)site * UbcSite.Bytes);
            ref var missed = ref *(int*)(at + Misses);
            return ++missed > Patience && missed % Patience != 0 ? null : at;
        }

        // The layout goes where it was, or else first, and what was first goes second.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=A2DF48
        // Broiler-Falsified-If: the two ways of a site have one layout, or a way says what is not so of its layout
        // Broiler-Human:        PENDING
        private static void Tell(byte* site, int layout, int how, ulong word)
        {
            if (*(int*)(site + UbcSite.Form) is var first && first != layout && first != UbcSite.Nothing)
            {
                *(UbcWay*)(site + UbcSite.Way) = *(UbcWay*)site;
            }
            else if (*(int*)(site + UbcSite.Way + UbcSite.Form) == layout)
            {
                *(int*)(site + UbcSite.Way + UbcSite.Form) = UbcSite.Nothing;
            }

            *(int*)(site + UbcSite.Form) = layout;
            *(int*)(site + UbcSite.How) = how;
            *(ulong*)(site + UbcSite.Word) = word;
            *(long*)(site + UbcSite.Epoch) = JsEpoch.Now;
        }

        // The bytes of one of a site's two, to copy it whole.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A95CAE
        // Broiler-Human:        PENDING
        private struct UbcWay
        {
            internal ulong Form, Word, Epoch;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=3F4F9C
        // Broiler-Falsified-If: emitted code reads another value than the lookup would find, or none where a getter answers
        // Broiler-Human:        PENDING
        private void RememberRead(View act, int number, JsObject subject, string name)
        {
            const int Furthest = 16;

            if (SiteOf(act, number) is var site && (site == null || subject.Seen() is null))
            {
                return;
            }

            var layout = memory.LayoutOf(subject.Laid!.Block);

            if (subject is JsArray && name == "length")
            {
                Tell(site, layout, UbcSite.Long, 0);
                return;
            }

            var current = subject;

            for (var steps = 0; steps < Furthest && InSlots(current, name); steps++)
            {
                var at = current.FindData(name, out _);

                if (at == -2)
                {
                    // The one getter emitted code answers for.
                    if (subject is JsTypedArray && name == "length" && current.TryGetOwnProperty(name, out var length) && ReferenceEquals(length.Getter, realm.TypedArrayLength))
                    {
                        Tell(site, layout, UbcSite.Long, CallCharge);
                    }

                    return;
                }

                if (at >= 0)
                {
                    if (ReferenceEquals(current, subject))
                    {
                        Tell(site, layout, at * JsValueCell.Bytes, 0);
                    }
                    else if (memory.ReferenceTo(current) is var holder and not 0)
                    {
                        Tell(site, layout, UbcSite.Away, (ulong)memory.FieldAt(holder, at));
                    }

                    return;
                }

                if (current.Prototype is not { } next)
                {
                    Tell(site, layout, UbcSite.Away, (ulong)memory.Nothing);
                    return;
                }

                current = next;
            }
        }

        /// <summary>Remembers a write of a property the object has. For one it may be given, answers the shape it has before that.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=5445C0
        // Broiler-Falsified-If: emitted code writes a property that is read-only, or where a setter answers
        // Broiler-Human:        PENDING
        private JsShape? RememberWrite(View act, int number, JsObject subject, string name, bool defines = false)
        {
            if (!InSlots(subject, name) || subject.Seen() is not { } shape)
            {
                return null;
            }

            var at = subject.FindData(name, out var writable);

            if (at == -1)
            {
                return subject.LayoutKind == JsShapeKind.Plain && subject.GrowsAlone && (defines || NothingRefuses(subject, name)) ? shape : null;
            }

            // A member of a literal that is there already is defined again, which is a write only where it has the attributes one is defined with.
            if (at >= 0 && writable && !defines && SiteOf(act, number) is var site && site != null)
            {
                Tell(site, memory.LayoutOf(subject.Laid!.Block), at * JsValueCell.Bytes, 0);
            }

            return null;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=BBD95A
        // Broiler-Falsified-If: emitted code has an object be of a layout that does not say what was added to it
        // Broiler-Human:        PENDING
        private void RememberAdded(View act, int number, JsObject subject, JsShape before, string name)
        {
            if (subject.Shape is { } after && ReferenceEquals(before.Known(name), after) && SiteOf(act, number) is var site && site != null)
            {
                Tell(site, memory.NumberOf(before), UbcSite.Added | (before.Count * JsValueCell.Bytes), (ulong)memory.NumberOf(after));
            }
        }

        /// <summary>Has the site know what a block made here is like, for one domain or for one function that is entered with it.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=FA2765
        // Broiler-Falsified-If: emitted code makes a block with more fields than its size has, or takes it off another size's list
        // Broiler-Human:        PENDING
        private void RememberMaking(View act, int number, int layout, int room, ulong whom)
        {
            var site = SiteOf(act, number);

            if (site == null)
            {
                return;
            }

            var size = UbcBlock.SizeOf(UbcBlock.PlainHead + (JsValueCell.Bytes * room));
            *(int*)(site + UbcSite.List) = UbcShared.Lists + (8 * size);
            *(int*)(site + UbcSite.Size) = UbcBlock.Sizes[size];
            Tell(site, layout, (UbcBlock.Sizes[size] - UbcBlock.PlainHead) / JsValueCell.Bytes, whom);
        }

        // Which chain was last found to have nothing by any index, and when.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BE3B89
        // Broiler-Human:        PENDING
        private JsObject? cleanChain;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CCC877
        // Broiler-Human:        PENDING
        private long cleanEpoch;

        /// <summary>Has the site know that an element behind the array's last is only the array's own affair.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=F1DCA5
        // Broiler-Falsified-If: something up the chain has, or answers for, a property named by an index
        // Broiler-Human:        PENDING
        private void RememberAppend(View act, int number, JsArray array)
        {
            if (array.Prototype is not { } chain || array.Seen() is null || SiteOf(act, number) is var site && site == null)
            {
                return;
            }

            if (!ReferenceEquals(cleanChain, chain) || cleanEpoch != JsShape.Epoch)
            {
                for (var current = chain; current is not null; current = current.Prototype)
                {
                    if (!NamesNoIndex(current))
                    {
                        return;
                    }
                }

                cleanChain = chain;
                cleanEpoch = JsShape.Epoch;
            }

            Tell(site, memory.LayoutOf(array.Laid!.Block), UbcSite.Away, (ulong)memory.Nothing);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=C235A6
        // Broiler-Falsified-If: it says so of an object that has an indexed property, or can come to have one without the epoch moving
        // Broiler-Human:        PENDING
        private static bool NamesNoIndex(JsObject subject)
        {
            if (subject.LayoutKind == JsShapeKind.Exotic || subject is JsArray { DenseCount: not 0 })
            {
                return false;
            }

            foreach (var name in subject.OwnPropertyNames())
            {
                if (JsObject.IsArrayIndex(name, out _))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Remembers where a global name is: a lexical binding's cell, or a field of the global object.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=FF4C01
        // Broiler-Falsified-If: emitted code reads or writes a binding in its dead zone, a constant, or a property that is not plain data
        // Broiler-Human:        PENDING
        private void RememberGlobal(View act, int number, string name, bool writes)
        {
            var global = realm.GlobalObject;

            if (memory.ReferenceTo(global) is not (var reference and not 0) || global.Seen() is null || SiteOf(act, number) is var site && site == null)
            {
                return;
            }

            var layout = memory.LayoutOf(reference);

            if (realm.HasLexicals && realm.TryLexical(name, out var bound))
            {
                if (bound.Initialised && (bound.Mutable || !writes))
                {
                    Tell(site, layout, UbcSite.Away, (ulong)memory.CellOf(bound));
                }

                return;
            }

            if (global.FindData(name, out var writable) is var at and >= 0 && (writable || !writes))
            {
                Tell(site, layout, at * JsValueCell.Bytes, 0);
            }
        }
    }
}
