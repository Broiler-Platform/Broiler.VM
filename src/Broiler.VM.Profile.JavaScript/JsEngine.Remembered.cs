// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   17
// Annotated:        17/17
// Exempt:           14
// Human-reviewed:   0/17
// IP risk:          Low
// Security risk:    High
// Criteria:         22/22
// Resource impact:  3/10 max
// Unverified:       17
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Threading;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>Where one lookup went for an object of one shape.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=872BFF
// Broiler-Falsified-If: Shape is set while Holder, Slot and Next are of another lookup
// Broiler-Human:        PENDING
internal struct JsPath
{
    /// <summary>The shape of the object the lookup began at.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=0EF8D3
    // Broiler-Falsified-If: it is the shape of another object than the one the path was walked from
    // Broiler-Human:        PENDING
    internal JsShape? Shape;

    /// <summary>The object up its prototype chain that has the property, or null for the object itself.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F956F5
    // Broiler-Falsified-If: the property the path was walked to is another object's
    // Broiler-Human:        PENDING
    internal JsObject? Holder;

    /// <summary>For a write that adds the property, the shape it leads to.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6F4CF0
    // Broiler-Falsified-If: adding the property to an object of the first shape leads to another shape
    // Broiler-Human:        PENDING
    internal JsShape? Next;

    /// <summary>The epoch the path up the chain was walked in.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=92FCD7
    // Broiler-Falsified-If: it is later than the walk it dates
    // Broiler-Human:        PENDING
    internal long Epoch;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=9A2C93
    // Broiler-Falsified-If: the holder keeps another property in that slot
    // Broiler-Human:        PENDING
    internal int Slot;
}

/// <summary>What one instruction that names a property remembers: its last two paths, or the lexical binding it read.</summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=35C579
// Broiler-Falsified-If: it is read for an instruction other than the one it was written for
// Broiler-Human:        PENDING
internal struct JsRemembered
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7896B7
    // Broiler-Human:        PENDING
    internal JsProgram? Program;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4E6E02
    // Broiler-Human:        PENDING
    internal int Pc;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=5D3DF7
    // Broiler-Falsified-If: it is a path another instruction walked
    // Broiler-Human:        PENDING
    internal JsPath First;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C4F834
    // Broiler-Falsified-If: it is a path another instruction walked
    // Broiler-Human:        PENDING
    internal JsPath Second;

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=CBBE77
    // Broiler-Falsified-If: a later declaration of the name replaced it and the epoch did not move
    // Broiler-Human:        PENDING
    internal JsLexicalBinding? Binding;

    /// <summary>For a global name, the global object it was looked up on. It is compared and never read from.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C68C50
    // Broiler-Falsified-If: it is not the global object of the realm the name was looked up in
    // Broiler-Human:        PENDING
    internal JsObject? Global;
}

// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=7BBE7E
// Broiler-Human:        PENDING
internal sealed partial class JsEngine
{
    // One table for every program this engine runs, indexed by instruction. Two that fall together take
    // turns, and the table grows when that happens often.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=E31E6B
    // Broiler-Human:        PENDING
    private JsRemembered[] remembered = new JsRemembered[256];

    /// <summary>Has every instruction forget its lookups. They hold shapes and the objects lookups ended at, and through those whatever once was a prototype.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6057F1
    // Broiler-Human:        PENDING
    internal void ForgetRemembered() => Array.Clear(remembered);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=060821
    // Broiler-Human:        PENDING
    private int displaced;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=0E9DB9
    // Broiler-Human:        PENDING
    private const int MostRemembered = 16384;

    /// <summary>What a lookup that found nothing holds: a slot with <c>undefined</c> in it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D1E1B2
    // Broiler-Human:        PENDING
    private readonly JsObject absent = Absent();

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=63B181
    // Broiler-Human:        PENDING
    private static JsObject Absent()
    {
        var made = new JsObject(null);
        made.SetOwnProperty(string.Empty, JsProperty.Data(JsValue.Undefined, JsPropertyAttributes.None));
        return made;
    }

    /// <summary>The entry of an instruction, taken from another one if it is not this one's yet.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=63A886
    // Broiler-Falsified-If: the entry answered still holds a path another instruction walked
    // Broiler-Human:        PENDING
    private ref JsRemembered Entry(JsProgram program, int pc)
    {
        ref var entry = ref remembered[(program.Serial + pc) & (remembered.Length - 1)];

        if (entry.Pc == pc && ReferenceEquals(entry.Program, program))
        {
            return ref entry;
        }

        if (entry.Program is not null && ++displaced > remembered.Length && remembered.Length < MostRemembered)
        {
            // What was remembered is only a saving, and is found again.
            displaced = 0;
            remembered = new JsRemembered[remembered.Length * 4];
            entry = ref remembered[(program.Serial + pc) & (remembered.Length - 1)];
        }

        entry = default;
        entry.Program = program;
        entry.Pc = pc;
        return ref entry;
    }

    /// <summary>Reads the property <paramref name="name"/>, by the path the instruction took before where it still holds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=BEF549
    // Broiler-Falsified-If: it answers another value than GetProperty
    // Broiler-Human:        PENDING
    internal JsValue GetNamed(in JsValue target, JsProgram program, int pc, string name)
    {
        if (target.AsObjectOrNull() is not { } subject)
        {
            return GetProperty(target, name);
        }

        ref var entry = ref remembered[(program.Serial + pc) & (remembered.Length - 1)];

        if (subject.Near is { } shape && entry.Pc == pc && ReferenceEquals(entry.Program, program))
        {
            ref var path = ref entry.First;

            if (!ReferenceEquals(path.Shape, shape))
            {
                path = ref entry.Second;
            }

            if (ReferenceEquals(path.Shape, shape))
            {
                if (path.Holder is not { } holder)
                {
                    return subject.NearSlot(path.Slot);
                }

                if (path.Epoch == JsShape.Epoch)
                {
                    return holder.Slot(path.Slot);
                }
            }
        }

        if (subject is JsArray array && string.Equals(name, "length"))
        {
            return JsValue.Number(array.Length);
        }

        if (subject.Laid is not null && LaidPath(subject, program, pc) is { Slot: >= 0 } known && (known.Holder is null || known.Epoch == JsShape.Epoch))
        {
            return (known.Holder ?? subject).Slot(known.Slot);
        }

        RememberRead(subject, program, pc, name);
        return GetProperty(target, name);
    }

    /// <summary>The way an instruction took before for an object laid out as this one is, which lies in a block; one with a slot below zero for none.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=9994CA
    // Broiler-Falsified-If: the way is one of another shape
    // Broiler-Human:        PENDING
    private JsPath LaidPath(JsObject subject, JsProgram program, int pc)
    {
        ref var entry = ref remembered[(program.Serial + pc) & (remembered.Length - 1)];

        if (entry.Pc == pc && ReferenceEquals(entry.Program, program) && subject.Shape is { } shape)
        {
            if (ReferenceEquals(entry.First.Shape, shape))
            {
                return entry.First;
            }

            if (ReferenceEquals(entry.Second.Shape, shape))
            {
                return entry.Second;
            }
        }

        return new JsPath { Slot = -1 };
    }

    /// <summary>Whether an object's slots alone say whether it has <paramref name="name"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C20E72
    // Broiler-Falsified-If: an object answers the name from anywhere but a slot and this answers true
    // Broiler-Human:        PENDING
    private static bool InSlots(JsObject subject, string name) => subject.LayoutKind switch
    {
        JsShapeKind.Plain or JsShapeKind.Slotted => true,
        JsShapeKind.Array => name != "length" && !JsObject.IsArrayIndex(name, out _),
        JsShapeKind.Function => name is not ("caller" or "arguments"),
        JsShapeKind.Raw => !JsTypedArray.IsNumericKey(name),
        _ => false,
    };

    /// <summary>Walks to a data property the way <see cref="GetProperty"/> will, and remembers the way there.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=6AD334
    // Broiler-Falsified-If: it remembers a path past an object that answers the name, or that has no slots to go by
    // Broiler-Human:        PENDING
    private void RememberRead(JsObject subject, JsProgram program, int pc, string name)
    {
        const int Furthest = 16;

        if (subject.Seen() is not { } shape)
        {
            return;
        }

        var current = subject;

        for (var steps = 0; steps < Furthest; steps++)
        {
            if (!InSlots(current, name))
            {
                return;
            }

            var at = current.FindData(name, out _);

            if (at == -2)
            {
                return;
            }

            if (at >= 0)
            {
                Remember(program, pc, new JsPath
                {
                    Shape = shape, Holder = ReferenceEquals(current, subject) ? null : current, Slot = at, Epoch = JsShape.Epoch,
                });
                return;
            }

            if (current.Prototype is not { } next)
            {
                Remember(program, pc, new JsPath { Shape = shape, Holder = absent, Slot = 0, Epoch = JsShape.Epoch });
                return;
            }

            current = next;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C7A8A1
    // Broiler-Falsified-If: the entry it writes keeps the binding or the global object of a global lookup beside the path
    // Broiler-Human:        PENDING
    private void Remember(JsProgram program, int pc, in JsPath path)
    {
        ref var entry = ref Entry(program, pc);

        if (entry.First.Shape is not null && !ReferenceEquals(entry.First.Shape, path.Shape))
        {
            entry.Second = entry.First;
        }

        entry.Binding = null;
        entry.Global = null;
        entry.First = path;
    }

    /// <summary>Writes the property <paramref name="name"/>, by the path the instruction took before where it still holds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=AF9852
    // Broiler-Falsified-If: it leaves the object otherwise than SetProperty would
    // Broiler-Human:        PENDING
    internal void SetNamed(in JsValue target, JsProgram program, int pc, string name, in JsValue value, bool strict)
    {
        var subject = target.AsObjectOrNull();

        if (subject?.Near is { } shape)
        {
            ref var entry = ref remembered[(program.Serial + pc) & (remembered.Length - 1)];

            if (entry.Pc == pc && ReferenceEquals(entry.Program, program))
            {
                ref var path = ref entry.First;

                if (!ReferenceEquals(path.Shape, shape))
                {
                    path = ref entry.Second;
                }

                if (ReferenceEquals(path.Shape, shape))
                {
                    if (path.Next is null)
                    {
                        subject.NearSlot(path.Slot) = value;
                        return;
                    }

                    if (path.Epoch == JsShape.Epoch && subject.Extensible)
                    {
                        subject.Grow(path.Next, value);
                        return;
                    }
                }
            }
        }

        if (subject?.Laid is not null && LaidPath(subject, program, pc) is { Slot: >= 0 } known)
        {
            if (known.Next is null)
            {
                subject.Put(known.Slot, in value);
                return;
            }

            if (known.Epoch == JsShape.Epoch && subject.Extensible)
            {
                subject.Grow(known.Next, value);
                return;
            }
        }

        if (subject is null || !InSlots(subject, name))
        {
            SetProperty(target, name, value, strict);
            return;
        }

        var before = subject.Seen();
        var at = subject.FindData(name, out var writable);

        if (at >= 0)
        {
            if (writable && !subject.IsWatched)
            {
                Remember(program, pc, new JsPath { Shape = before, Slot = at });
            }

            SetProperty(target, name, value, strict);
            return;
        }

        var free = at == -1 && subject.LayoutKind == JsShapeKind.Plain && NothingRefuses(subject, name);
        SetProperty(target, name, value, strict);

        // The one change of layout that is another object's too is the shape this one led to.
        if (free && before is not null && subject.Shape is { } after && ReferenceEquals(before.Known(name), after))
        {
            Remember(program, pc, new JsPath { Shape = before, Next = after, Epoch = JsShape.Epoch });
        }
    }

    /// <summary>Whether no object up the chain has a setter or a read-only property of this name, or could answer for one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=15C495
    // Broiler-Falsified-If: it answers true where a write would call a setter, reach a proxy, or be refused
    // Broiler-Human:        PENDING
    private static bool NothingRefuses(JsObject subject, string name)
    {
        for (var current = subject.Prototype; current is not null; current = current.Prototype)
        {
            if (!InSlots(current, name))
            {
                return false;
            }

            var at = current.FindData(name, out var writable);

            if (at != -1)
            {
                return at >= 0 && writable;
            }
        }

        return true;
    }

    /// <summary>Reads a global name: a lexical binding, or a property of the global object, or a ReferenceError unless <paramref name="orUndefined"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=19FF54
    // Broiler-Falsified-If: it answers another value than the dispatch body's LoadGlobal
    // Broiler-Human:        PENDING
    internal JsValue GetGlobal(JsProgram program, int pc, string name, bool orUndefined)
    {
        ref var entry = ref remembered[(program.Serial + pc) & (remembered.Length - 1)];
        var global = Realm.GlobalObject;

        if (entry.Pc == pc && ReferenceEquals(entry.Program, program) && entry.First.Epoch == JsShape.Epoch && ReferenceEquals(entry.Global, global))
        {
            if (entry.Binding is { } held)
            {
                return ReadLexical(name, held);
            }

            if (entry.First.Shape is { } shape && ReferenceEquals(shape, global.Near))
            {
                return global.NearSlot(entry.First.Slot);
            }

            if (entry.First.Shape is { } laid && global.Laid is not null && ReferenceEquals(laid, global.Shape))
            {
                return global.Slot(entry.First.Slot);
            }
        }

        if (Realm.HasLexicals && Realm.TryLexical(name, out var bound))
        {
            RememberGlobal(program, pc, bound, default);
            return ReadLexical(name, bound);
        }

        if (!HasProperty(global, name))
        {
            return orUndefined ? JsValue.Undefined : ThrowReferenceError(name + " is not defined");
        }

        if (global.Seen() is { } seen && global.FindData(name, out _) is var at and >= 0)
        {
            RememberGlobal(program, pc, null, new JsPath { Shape = seen, Slot = at });
        }

        return GetProperty(JsValue.Object(global), name);
    }

    /// <summary>Writes a global name.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=9CADB7
    // Broiler-Falsified-If: it writes otherwise than the dispatch body's StoreGlobal
    // Broiler-Human:        PENDING
    internal void SetGlobal(JsProgram program, int pc, string name, JsValue value, bool strict)
    {
        ref var entry = ref remembered[(program.Serial + pc) & (remembered.Length - 1)];
        var global = Realm.GlobalObject;

        if (entry.Pc == pc && ReferenceEquals(entry.Program, program) && entry.First.Epoch == JsShape.Epoch && ReferenceEquals(entry.Global, global))
        {
            if (entry.Binding is { Initialised: true, Mutable: true } held)
            {
                held.Value = value;
                return;
            }

            if (entry.First.Shape is { } shape && ReferenceEquals(shape, global.Near))
            {
                global.NearSlot(entry.First.Slot) = value;
                return;
            }

            if (entry.First.Shape is { } laid && global.Laid is not null && ReferenceEquals(laid, global.Shape))
            {
                global.Put(entry.First.Slot, in value);
                return;
            }
        }

        if (Realm.HasLexicals && Realm.TryLexical(name, out var bound))
        {
            if (!bound.Initialised)
            {
                ThrowReferenceError("cannot access " + name + " before its declaration");
            }

            if (!bound.Mutable)
            {
                throw Error("TypeError", "assignment to constant variable " + name);
            }

            RememberGlobal(program, pc, bound, default);
            bound.Value = value;
            return;
        }

        if (strict && !HasProperty(global, name))
        {
            ThrowReferenceError(name + " is not defined");
        }

        if (global.Seen() is { } seen && global.FindData(name, out var writable) is var at and >= 0 && writable)
        {
            RememberGlobal(program, pc, null, new JsPath { Shape = seen, Slot = at });
        }

        SetProperty(JsValue.Object(global), name, value, strict);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=2F8260
    // Broiler-Falsified-If: the entry it writes is dated before the lookup it records
    // Broiler-Human:        PENDING
    private void RememberGlobal(JsProgram program, int pc, JsLexicalBinding? binding, JsPath path)
    {
        ref var entry = ref Entry(program, pc);
        entry.Binding = binding;
        entry.Global = Realm.GlobalObject;
        entry.First = path;
        entry.First.Epoch = JsShape.Epoch;
    }
}
