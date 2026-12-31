// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   23
// Annotated:        23/23
// Exempt:           0
// Human-reviewed:   0/23
// IP risk:          Low
// Security risk:    High
// Criteria:         14/14
// Resource impact:  2/10 max
// Unverified:       23
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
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

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=64C832
        // Broiler-Human:        PENDING
        private static byte* SiteAt(View act, int site) => *(byte**)(act.RowAt + UbcUnitRow.Sites) + ((long)site * UbcSite.Bytes);

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E78929
        // Broiler-Human:        PENDING
        private static byte* SiteOf(View act, int site)
        {
            var at = SiteAt(act, site);
            Miss(at);
            return Bears(at) ? at : null;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=61F290
        // Broiler-Human:        PENDING
        private static void Miss(byte* site) => ++*(int*)(site + Misses);

        // Whether the site itself is to be told of the miss that was counted last: of each while there are few, and then of one in so many, so that what is met most is what it mostly has.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=46DAB3
        // Broiler-Human:        PENDING
        private static bool Bears(byte* site) => *(int*)(site + Misses) is var missed && (missed <= Patience || missed % Patience == 0);

        /// <summary>Has a site know how a field of a layout is read or written, and the instance's table where the site has met more layouts than it holds.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=BEF3C6
        // Broiler-Falsified-If: the table is told of a layout what the site is not to be told of it
        // Broiler-Human:        PENDING
        private void TellField(byte* site, int layout, int how, ulong word)
        {
            if (Bears(site))
            {
                Tell(site, layout, how, word);
            }

            if (*(int*)(site + Misses) > Patience)
            {
                memory.Tell(site, layout, how, word);
            }
        }

        /// <summary>Has a site be told again what the instance's table found for it, one time in so many.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C10A65
        // Broiler-Falsified-If: a site is told something of an epoch that is over
        // Broiler-Human:        PENDING
        internal static void Again(byte* site, int layout, int how, ulong word)
        {
            if (Bears(site))
            {
                Tell(site, layout, how, word);
            }
        }

        /// <summary>Counts that emitted code left a site for a value that lies in a block, and answers the site if the instance's table is to be asked about it; null while the site is told of each.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DF9A8B
        // Broiler-Human:        PENDING
        private byte* Asks(View act, int site, JsValueCell* target)
        {
            if (target == null || target->Tag != JsValueCell.Laid)
            {
                return null;
            }

            var at = SiteAt(act, site);
            Miss(at);
            return *(int*)(at + Misses) <= Patience ? null : at;
        }

        // The layout goes where it was, or else first, and what was first goes second.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C51501
        // Broiler-Falsified-If: the two ways of a site have one layout, or a way says what is not so of its layout
        // Broiler-Human:        PENDING
        private static void Tell(byte* site, int layout, int how, ulong word)
        {
            // Two values that are remembered one by one are of one form.
            if (*(int*)(site + UbcSite.Form) is var first && first != UbcSite.Nothing && (first != layout || (layout <= UbcSite.Handled && *(ulong*)(site + UbcSite.Word) != word)))
            {
                new ReadOnlySpan<byte>(site, UbcSite.Way).CopyTo(new Span<byte>(site + UbcSite.Way, UbcSite.Way));
            }
            else if (*(int*)(site + UbcSite.Way + UbcSite.Form) == layout && layout > UbcSite.Handled)
            {
                *(int*)(site + UbcSite.Way + UbcSite.Form) = UbcSite.Nothing;
            }

            *(int*)(site + UbcSite.Form) = layout;
            *(int*)(site + UbcSite.How) = how;
            *(ulong*)(site + UbcSite.Word) = word;
            *(long*)(site + UbcSite.Epoch) = JsEpoch.Now;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=232089
        // Broiler-Falsified-If: emitted code reads another value than the lookup would find, or none where a getter answers
        // Broiler-Human:        PENDING
        private void RememberRead(View act, int number, JsObject subject, string name)
        {
            const int Furthest = 16;

            if (subject.Seen() is null)
            {
                return;
            }

            var site = SiteAt(act, number);
            var layout = memory.LayoutOf(subject);

            if (subject is JsArray && name == "length")
            {
                TellField(site, layout, UbcSite.Long, 0);
                return;
            }

            var current = subject;

            for (var steps = 0; steps < Furthest && InSlots(current, name); steps++)
            {
                var at = current.FindData(name, out _);

                if (at == -2)
                {
                    // The one getter emitted code answers for. Any other is called by the routine, which asks the instance's table for it.
                    if (subject is JsTypedArray && name == "length" && current.TryGetOwnProperty(name, out var length) && ReferenceEquals(length.Getter, realm.TypedArrayLength))
                    {
                        TellField(site, layout, UbcSite.Long, CallCharge);
                    }
                    else
                    {
                        RememberAccessor(site, subject, current, name);
                    }

                    return;
                }

                if (at >= 0)
                {
                    if (ReferenceEquals(current, subject))
                    {
                        TellField(site, layout, at * JsValueCell.Bytes, 0);
                    }
                    else if (memory.ReferenceTo(current) != 0)
                    {
                        TellField(site, layout, UbcSite.Away, (ulong)memory.FieldAt(current, at));
                    }

                    return;
                }

                if (current.Prototype is not { } next)
                {
                    TellField(site, layout, UbcSite.Away, (ulong)memory.Nothing);
                    return;
                }

                current = next;
            }
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=75D097
        // Broiler-Falsified-If: the table is told of an accessor that something nearer to the subject hides
        // Broiler-Human:        PENDING
        private void RememberAccessor(byte* site, JsObject subject, JsObject holder, string name)
        {
            if (*(int*)(site + Misses) > Patience && (ReferenceEquals(holder, subject) || memory.ReferenceTo(holder) != 0))
            {
                memory.Tell(site, subject, holder, holder.FindAccessor(name));
            }
        }

        /// <summary>Remembers where a property of a text is, or of an object that lies in no laid block: a function, or one of the library's.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=198DEB
        // Broiler-Falsified-If: a note is made of a value that may change, or be hidden, without the epoch moving
        // Broiler-Human:        PENDING
        private void RememberNoted(View act, int number, in JsValue target, string name)
        {
            const int Furthest = 8;
            var text = target.Type == JsType.String;

            if (SiteOf(act, number) is var site && site == null)
            {
                return;
            }

            if (text && name == "length")
            {
                Tell(site, UbcSite.Text, UbcSite.Long, *(uint*)(shared + UbcShared.Domain));
                return;
            }

            var first = text ? realm.StringPrototype : target.AsObject();
            var current = first;

            for (var steps = 0; steps < Furthest; steps++)
            {
                if (ReferenceEquals(current, realm.StringPrototype) ? name == "length" || JsObject.IsArrayIndex(name, out _) : !InSlots(current, name))
                {
                    return;
                }

                var at = current.FindData(name, out _);

                if (at == -1)
                {
                    if (current.Prototype is not { } next)
                    {
                        return;
                    }

                    next.Inherit();
                    current = next;
                    continue;
                }

                // Emitted code writes the fields of a laid object, and nobody hears of it.
                if (at < 0 || current.Laid is not null || !current.MayBeWatched || !first.MayBeWatched)
                {
                    return;
                }

                first.Watch();
                current.Watch();
                var word = text ? *(uint*)(shared + UbcShared.Domain) : memory.Named(in target, out _);
                var tag = JsType.String;

                if (!text)
                {
                    _ = memory.Named(in target, out tag);
                }

                Tell(site, text ? UbcSite.Text : tag == JsValueCell.Enterable ? UbcSite.Entered : UbcSite.Handled, memory.Note(word, tag, name, current.Slot(at)), word);
                return;
            }
        }

        /// <summary>Remembers a write of a property the object has. For one it may be given, answers the shape it has before that.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=1009D6
        // Broiler-Falsified-If: emitted code writes a property that is read-only, or where a setter answers
        // Broiler-Human:        PENDING
        private JsShape? RememberWrite(View act, int number, JsObject subject, string name, bool defines = false)
        {
            if (!InSlots(subject, name) || subject.Seen() is not { } shape)
            {
                return null;
            }

            var at = subject.FindData(name, out var writable);

            if (at < 0 && !defines && AccessorOf(subject, name) is { } holder)
            {
                RememberAccessor(SiteAt(act, number), subject, holder, name);
                return null;
            }

            if (at == -1)
            {
                return subject.LayoutKind == JsShapeKind.Plain && subject.GrowsAlone && (defines || NothingRefuses(subject, name)) ? shape : null;
            }

            // A member of a literal that is there already is defined again, which is a write only where it has the attributes one is defined with.
            if (at >= 0 && writable && !defines)
            {
                TellField(SiteAt(act, number), memory.LayoutOf(subject), at * JsValueCell.Bytes, 0);
            }

            return null;
        }

        // The object that has the accessor a write to `subject` meets, or null where it meets something else first, or nothing.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=ED9CD3
        // Broiler-Falsified-If: it answers an object though one before it has the property, or may have it in a way its slots do not say
        // Broiler-Human:        PENDING
        private static JsObject? AccessorOf(JsObject subject, string name)
        {
            const int Furthest = 16;
            var current = subject;

            for (var steps = 0; steps < Furthest && InSlots(current, name); steps++)
            {
                if (current.FindData(name, out _) is var at && at != -1)
                {
                    return at == -2 ? current : null;
                }

                if (current.Prototype is not { } next)
                {
                    return null;
                }

                current = next;
            }

            return null;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=10AC6E
        // Broiler-Falsified-If: emitted code has an object be of a layout that does not say what was added to it
        // Broiler-Human:        PENDING
        private void RememberAdded(View act, int number, JsObject subject, JsShape before, string name)
        {
            if (subject.Shape is { } after && ReferenceEquals(before.Known(name), after))
            {
                TellField(SiteAt(act, number), memory.NumberOf(before), UbcSite.Added | (before.Count * JsValueCell.Bytes), (ulong)memory.NumberOf(after));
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

        /// <summary>Remembers whether what a cell holds descends from what a function makes: for every object of its layout, or for every value that names none.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C5F30A
        // Broiler-Falsified-If: the answer changes for that layout while the epoch stands: by the function's prototype property, its own symbols, or what either of the two inherits from
        // Broiler-Human:        PENDING
        private void RememberDescent(View act, int number, JsValueCell* subject, JsScriptFunction function, bool descends)
        {
            var layout = subject->Tag == JsValueCell.Laid ? JsMemory.LayoutOf(subject->Word) : UbcSite.Blockless;

            // An object with a table of its own has no layout another could share.
            if (layout == 0 || !function.MayBeWatched || memory.ReferenceTo(function) is not (var whom and not 0) || SiteOf(act, number) is var site && site == null)
            {
                return;
            }

            var domain = *(int*)(shared + UbcShared.Domain);

            if (*(int*)(site + UbcSite.Whose) != domain)
            {
                *(int*)(site + UbcSite.Form) = *(int*)(site + UbcSite.Way + UbcSite.Form) = UbcSite.Nothing;
                *(int*)(site + UbcSite.Whose) = domain;
            }

            // From here on the epoch moves when anything of the function changes. It does already for what others inherit from.
            function.Watch();
            Tell(site, layout, descends ? 1 : 0, whom);
        }

        /// <summary>Has the site know that an element behind the array's last is only the array's own affair.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=F4B6C0
        // Broiler-Falsified-If: something up the chain has, or answers for, a property named by an index
        // Broiler-Human:        PENDING
        private void RememberAppend(View act, int number, JsArray array)
        {
            if (array.Prototype is not { } chain || array.Seen() is null || SiteOf(act, number) is var site && site == null || !engine.LeavesIndices(chain))
            {
                return;
            }

            Tell(site, memory.LayoutOf(array), UbcSite.Away, (ulong)memory.Nothing);
        }

        /// <summary>Remembers where a global name is: a lexical binding's cell, or a field of the global object.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=963708
        // Broiler-Falsified-If: emitted code reads or writes a binding in its dead zone, a constant, or a property that is not plain data
        // Broiler-Human:        PENDING
        private void RememberGlobal(View act, int number, string name, bool writes)
        {
            var global = realm.GlobalObject;

            if (memory.ReferenceTo(global) == 0 || global.Seen() is null || SiteOf(act, number) is var site && site == null)
            {
                return;
            }

            var layout = memory.LayoutOf(global);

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
