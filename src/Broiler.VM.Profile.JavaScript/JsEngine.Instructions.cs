// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   35
// Annotated:        35/35
// Exempt:           0
// Human-reviewed:   0/35
// IP risk:          Low
// Security risk:    High
// Criteria:         5/5
// Resource impact:  3/10 max
// Unverified:       35
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>What single instructions do, each written once.</summary>
/// <remarks>
/// The dispatch body's arm and the native form's routine for an instruction call the same method here, so the two forms cannot
/// drift apart. A method takes values and answers values: where they stand, and where execution goes on, is its caller's.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7BBE7E
// Broiler-Human:        PENDING
internal sealed partial class JsEngine
{
    /// <summary>A rest parameter: the arguments from <paramref name="from"/> on, in an Array of their own.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=2; Fingerprint=8DD657
    // Broiler-Human:        PENDING
    private JsValue RestOf(JsValue[] arguments, int from)
    {
        var rest = Realm.NewArray();

        for (var at = from; at < arguments.Length; at++)
        {
            Charge(1);
            rest.Push(arguments[at]);
        }

        return JsValue.Object(rest);
    }

    /// <summary>A <c>delete</c> of a name nothing in the program declares.</summary>
    /// <remarks>
    /// A LEXICAL BINDING IS NOT A PROPERTY AND IS NOT DELETABLE, and a name neither half carries was never there to keep - which the
    /// language answers <see langword="true"/> for, not with the <c>ReferenceError</c> a READ of the same name would give.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=B41767
    // Broiler-Human:        PENDING
    private JsValue DeleteGlobal(string name) => JsValue.Boolean(
        (!Realm.HasLexicals || !Realm.TryLexical(name, out _)) &&
        (!Realm.GlobalObject.HasOwnProperty(name) || Realm.GlobalObject.DeleteOwnProperty(name)));

    /// <summary>Gives a global <c>let</c>, <c>const</c> or class its first value.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=40D468
    // Broiler-Human:        PENDING
    private void InitialiseLexical(string name, JsValue value)
    {
        if (!Realm.TryLexical(name, out var bound))
        {
            throw new JsAbort(JsAbortKind.InternalDefect, "a lexical initialiser named no binding");
        }

        bound.Value = value;
        bound.Initialised = true;
    }

    /// <summary>Declares a global <c>var</c> or function, which is a property and is left alone when it is there.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=463AB7
    // Broiler-Human:        PENDING
    private void DeclareGlobalVariable(string name)
    {
        if (!Realm.GlobalObject.HasOwnProperty(name))
        {
            Realm.GlobalObject.SetOwnProperty(
                name, JsProperty.Data(JsValue.Undefined, JsPropertyAttributes.Writable | JsPropertyAttributes.Enumerable));
        }
    }

    /// <summary>The record a <c>with</c> pushes.</summary>
    /// <remarks>
    /// The coercion is charged like the allocation it usually is: a String or a Number operand builds a wrapper object here, and
    /// <c>with (null)</c> is the TypeError <c>ToObject</c> already throws.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=C8506F
    // Broiler-Human:        PENDING
    private JsEnvironment ObjectScope(JsValue subject, JsEnvironment outer)
    {
        Charge(4);
        return new JsEnvironment(ToObject(subject), outer);
    }

    /// <summary>What a name found at run time is bound to, and what a call through it has for a receiver.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=B8C89E
    // Broiler-Human:        PENDING
    private JsValue EvalNameWithBase(JsEnvironment boundary, string name, out JsValue receiver)
    {
        var binding = ResolveEvalName(boundary, name);

        if (binding.Object is { } holder)
        {
            var value = GetProperty(JsValue.Object(holder), name);
            receiver = holder is JsEvalVariables ? JsValue.Undefined : JsValue.Object(holder);
            return value;
        }

        receiver = JsValue.Undefined;
        return ReadEvalBinding(binding, name, false);
    }

    /// <summary>Sets a variable eval code declared, in the record <paramref name="hops"/> out.</summary>
    /// <remarks>
    /// (Revised 2026-12-01, after review: the check is that the record is declarative, an object record's or an eval view's being the
    /// executor's defect, as the instruction's documentation says; compiled code names a function's variable environment. The message
    /// read "an eval variable's record is no function's".)
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=CBBB99
    // Broiler-Falsified-If: a name is set in an object record or an eval view
    // Broiler-Human:        PENDING
    private void SetEvalVariableOf(JsEnvironment innermost, int hops, string name, JsValue value)
    {
        var record = innermost.Ancestor(hops);

        if (record is null || record.Binding is not null || record.EvalView is not null)
        {
            throw new JsAbort(JsAbortKind.InternalDefect, "an eval variable's record is not declarative");
        }

        SetEvalVariable(record, name, value);
    }

    /// <summary>
    /// THE RECEIVER OF A CALL THROUGH A NAME A SEARCH ANSWERED: the object for a <c>with</c> record, <c>undefined</c> for a function's
    /// eval variables, which no guest code may hold (JSeal V15).
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=9A61BC
    // Broiler-Falsified-If: guest code is given the object a function's eval variables are kept in
    // Broiler-Human:        PENDING
    private static JsValue BaseOfName(JsValue found) =>
        found.IsObject && found.AsObject() is JsEvalVariables ? JsValue.Undefined : found;

    /// <summary>An array literal's elements, in an Array.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=2; Fingerprint=E1C603
    // Broiler-Human:        PENDING
    private JsValue ArrayOf(ReadOnlySpan<JsValue> elements)
    {
        var array = new JsArray(Realm.ArrayPrototype);

        foreach (ref readonly var element in elements)
        {
            array.Push(element);
        }

        return JsValue.Object(array);
    }

    /// <summary>Reads a name out of the object a <c>with</c> record holds.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=2A94C7
    // Broiler-Human:        PENDING
    private JsValue ReadObjectBinding(JsValue holder, string name, bool strict) =>
        HasProperty(holder.AsObject(), name) ? GetProperty(holder, name)
            : strict ? ThrowReferenceError(name + " is not defined")
            : JsValue.Undefined;

    /// <summary>Writes a name into the object a <c>with</c> record holds.</summary>
    /// <remarks>
    /// THE PROPERTY IS ASKED FOR IN SLOPPY CODE TOO, because <c>stillExists</c> is step 1 of SetMutableBinding whatever the mode, and a
    /// proxy sees the question. Until 2026-10-04 sloppy code skipped it (JSC-258).
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=4B6837
    // Broiler-Human:        PENDING
    private void WriteObjectBinding(JsValue holder, string name, JsValue value, bool strict)
    {
        if (!HasProperty(holder.AsObject(), name) && strict)
        {
            ThrowReferenceError(name + " is not defined");
        }

        SetProperty(holder, name, value, strict);
    }

    /// <summary>A named member of an object literal.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=38E944
    // Broiler-Human:        PENDING
    private static void DefineLiteralField(JsValue host, string name, JsValue value) =>
        host.AsObject().SetOwnProperty(name, JsProperty.Data(value, JsPropertyAttributes.Default));

    /// <summary>The <c>__proto__</c> member of an object literal.</summary>
    /// <remarks>
    /// A VALUE THAT IS NEITHER AN OBJECT NOR <c>null</c> IS IGNORED rather than refused: <c>{ __proto__: 5 }</c> is an ordinary object, and
    /// the member is dropped. No cycle is reachable here and no refusal is possible - the object is one this instruction sequence just
    /// built, so it is extensible and nothing else holds a reference through which it could appear in the chain being installed.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=319FAA
    // Broiler-Human:        PENDING
    private static void DefineLiteralPrototype(JsValue host, JsValue wanted)
    {
        if (wanted.IsObject)
        {
            host.AsObject().Prototype = wanted.AsObject();
        }
        else if (wanted.Type == JsType.Null)
        {
            host.AsObject().Prototype = null;
        }
    }

    /// <summary>A getter or a setter of an object literal, beside the other of the two when that is there.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=AFF11A
    // Broiler-Human:        PENDING
    private static void DefineLiteralAccessor(JsValue host, string name, JsValue function, bool getter)
    {
        var target = host.AsObject();
        var accessor = function.AsObject();
        target.TryGetOwnProperty(name, out var existing);
        target.SetOwnProperty(
            name,
            JsProperty.Accessor(
                getter ? accessor : existing.Getter, getter ? existing.Setter : accessor,
                JsPropertyAttributes.Enumerable | JsPropertyAttributes.Configurable));
    }

    /// <summary>One element after a spread in an array literal.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=14FC8A
    // Broiler-Human:        PENDING
    private void AppendElement(JsValue list, JsValue element)
    {
        var array = (JsArray)list.AsObject();
        Charge(1);
        array.SetIndex(array.Length, element);
    }

    /// <summary>Elements an array literal leaves out.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=48F71C
    // Broiler-Human:        PENDING
    private static void AppendHoles(JsValue list, int count)
    {
        var array = (JsArray)list.AsObject();
        array.SetLength(array.Length + (uint)count);
    }

    /// <summary>What a spread in an array literal or an argument list iterates over, after what is there.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=79FD8D
    // Broiler-Human:        PENDING
    private void AppendSpread(JsValue list, JsValue source)
    {
        var array = (JsArray)list.AsObject();
        var values = new List<JsValue>();
        IterateInto(source, values);

        foreach (var element in values)
        {
            Charge(1);
            array.SetIndex(array.Length, element);
        }
    }

    /// <summary><c>delete base.name</c>.</summary>
    /// <remarks>
    /// <para>
    /// <c>ToObject</c> OF THE BASE, AS THE OPERATOR SAYS: a nullish base is a <c>TypeError</c> and a primitive is asked through its wrapper, so
    /// <c>delete "abc".length</c> is the refusal a String's own non-configurable <c>length</c> gives and not a <c>true</c> nobody checked (JSC-236).
    /// </para>
    /// <para>
    /// A REFUSED DELETE ANSWERS <c>false</c> IN SLOPPY CODE AND THROWS IN STRICT CODE, and the pair is the same rule the assignment follows: an
    /// operation the object refused is reported as a value where a program may not have asked, and as an exception where it said it
    /// wanted to know. A <c>false</c> nobody reads is how a frozen property gets treated as deleted by the code after it.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=73AA51
    // Broiler-Human:        PENDING
    private JsValue DeleteNamed(JsValue target, string name, bool strict)
    {
        var went = ToObject(target).DeleteOwnProperty(name);

        if (!went && strict)
        {
            ThrowTypeError("Cannot delete property '" + name + "'");
        }

        return JsValue.Boolean(went);
    }

    /// <summary><c>delete base[key]</c>.</summary>
    /// <remarks>
    /// <para>
    /// A COMPUTED DELETE OBEYS THE SAME STRICT RULE THE STATIC ONE DOES, and it did not: <c>delete o.frozen</c> threw in strict code and
    /// <c>delete o["frozen"]</c> answered <c>false</c> and went on. The two are one operator written two ways.
    /// </para>
    /// <para>
    /// The base is converted before the key, as <c>delete</c> orders the two, so <c>delete undefined[k]</c> throws without running <c>k</c>'s
    /// <c>toString</c>. THE KEY IS CONVERTED ONCE, and the refusal names the converted key: converting it again for the message ran its
    /// <c>toString</c> a second time in strict code until 2026-10-04 (JSC-256).
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=21055A
    // Broiler-Human:        PENDING
    private JsValue DeleteIndexed(JsValue target, JsValue key, bool strict)
    {
        var holder = ToObject(target);
        var property = ToPropertyKeyValue(key);
        var removed = property.IsSymbol ? holder.DeleteOwnSymbol(property.AsSymbol()) : holder.DeleteOwnProperty(property.AsString());

        if (!removed && strict)
        {
            ThrowTypeError("Cannot delete property '" + (property.IsSymbol ? property.AsSymbol().Rendered : property.AsString()) + "'");
        }

        return JsValue.Boolean(removed);
    }

    /// <summary>A method, a getter or a setter of an object literal or a class, under a key that is converted here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=9C9D2C
    // Broiler-Human:        PENDING
    private void DefineLiteralMethod(JsValue host, JsValue name, JsValue member, byte flags)
    {
        var key = ToPropertyKeyValue(name);

        if (key.IsSymbol)
        {
            DefineSymbolMember(host.AsObject(), key.AsSymbol(), member, flags);
        }
        else
        {
            DefineMember(host.AsObject(), key.AsString(), member, flags);
        }
    }

    /// <summary><c>super[key]</c>, which leaves the converted key where the key was.</summary>
    /// <remarks>
    /// <para>
    /// THE ORDER OF THE THREE STEPS IS OBSERVABLE AND IS THE SPECIFICATION'S: the this binding is read, then the base is taken from the home
    /// object, and only then is the key converted. A key whose <c>toString</c> re-points the home object's prototype still reads through the
    /// prototype the reference was made against, and a derived constructor that has not called <c>super()</c> fails before the conversion
    /// runs at all. A SUPER KEY IS A PROPERTY KEY AND NOT A STRING: <c>super[Symbol.replace]</c> is how a subclass of a built-in reaches the
    /// parent's protocol method.
    /// </para>
    /// <para>
    /// THE READ HALF OF A <c>super[k]</c> THAT IS READ AND THEN WRITTEN leaves the key it converted under the value. <c>super[k] += v</c>,
    /// <c>super[k]++</c> and <c>super[k] ||= v</c> then hand the write a String or a Symbol, so the conversion <c>GetValue</c> performs runs once
    /// and the write uses its answer, as the reference keeps it (JSC-236).
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=DD09FF
    // Broiler-Falsified-If: the key is converted before the this binding or the home object is read
    // Broiler-Human:        PENDING
    private JsValue ReadSuper(JsScriptFunction? active, JsValue thisValue, JsCell? thisBinding, ref JsValue key)
    {
        var receiver = thisBinding is null ? thisValue : ThisBinding(thisBinding);
        var start = SuperBase(active);
        key = ToPropertyKeyValue(key);
        return key.IsSymbol ? GetSymbolWithReceiver(start, key.AsSymbol(), receiver) : Lookup(start, key.AsString(), receiver);
    }

    /// <summary><c>super[key] = value</c>, in the order <see cref="ReadSuper"/> keeps.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=243836
    // Broiler-Falsified-If: the key is converted before the this binding or the home object is read
    // Broiler-Human:        PENDING
    private void WriteSuper(JsScriptFunction? active, JsValue thisValue, JsCell? thisBinding, JsValue name, JsValue value, bool strict)
    {
        var receiver = thisBinding is null ? thisValue : ThisBinding(thisBinding);
        var start = SuperBase(active);
        var key = ToPropertyKeyValue(name);

        if (!key.IsSymbol)
        {
            SetSuper(start, receiver, key.AsString(), value, strict);
        }
        else if (!SetSymbolWithReceiver(start, key.AsSymbol(), value, receiver) && strict)
        {
            ThrowTypeError("Cannot assign to a read only Symbol-keyed property");
        }
    }

    /// <summary>A private name, new each time its class is evaluated.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=03C8D4
    // Broiler-Falsified-If: two evaluations of one class share a private name
    // Broiler-Human:        PENDING
    private JsValue PrivateName(JsValue written)
    {
        Charge(2);
        return JsValue.Symbol(new JsSymbol(written.AsString(), described: true) { IsPrivateName = true });
    }

    /// <summary><c>#name in host</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BCF7F0
    // Broiler-Human:        PENDING
    private JsValue AsksPrivate(JsValue host, JsSymbol name)
    {
        if (!host.IsObject)
        {
            ThrowTypeError("Cannot use 'in' operator to search for '" + name.Description + "' in " + Describe(host));
        }

        return JsValue.Boolean(host.AsObject().HasPrivate(name));
    }

    /// <summary>Refuses to destructure <c>undefined</c> and <c>null</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7C824F
    // Broiler-Human:        PENDING
    private void RequireCoercible(JsValue subject, string named)
    {
        if (subject.IsNullish)
        {
            ThrowTypeError(
                named.Length == 0 ? "Cannot destructure " + Describe(subject) : "Cannot destructure property '" + named + "' of " + Describe(subject));
        }
    }

    /// <summary>The key of a computed member that is read and then written.</summary>
    /// <remarks>
    /// ONLY AN OBJECT KEY IS CONVERTED HERE, because only an object can run code on its way to becoming a key; the read and the write
    /// after this see the String or Symbol it produced and convert nothing observable. The base is refused first, as <c>GetValue</c>
    /// refuses it before converting the key.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=079AE4
    // Broiler-Human:        PENDING
    private JsValue KeyOf(JsValue target, JsValue key)
    {
        if (!key.IsObject)
        {
            return key;
        }

        if (target.IsNullish)
        {
            ThrowTypeError("Cannot read properties of " + (target.Type == JsType.Null ? "null" : "undefined"));
        }

        return ToPropertyKeyValue(key);
    }

    /// <summary>Closes an iterator a loop or a pattern leaves early, or, on the way out with a throw, without letting it add one.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=BD4E5D
    // Broiler-Human:        PENDING
    private void CloseIterator(JsIteratorRecord record, bool quietly)
    {
        if (quietly)
        {
            CloseIteratorQuietly(record);
        }
        else
        {
            CloseIterator(record);
        }
    }

    /// <summary>Calls an async iterator's <c>next</c>, and answers what that answered.</summary>
    /// <remarks>
    /// <para>
    /// WHAT IS PUSHED IS UNAWAITED AND IS NOT A STEP. An async iterator's <c>next</c> answers a promise, and the instruction after this one is
    /// the <c>Await</c> that resolves it - so nothing here reads <c>done</c> or <c>value</c>, because neither exists yet.
    /// </para>
    /// <para>
    /// THE RECORD IS MARKED DONE FOR THE LENGTH OF THE STEP, and unmarked by <see cref="TakeAwaitedStep"/> when the step turns out to have a
    /// value. A head step that fails - the call throwing, the promise rejecting, the answer not being an object - owes the iterator NO
    /// <c>return</c>: the specification propagates all of those with <c>?</c> and closes only for an abrupt binding or body. The loop's
    /// handler closes unconditionally, so the flag is what tells it which of the two happened, exactly as the synchronous
    /// <c>TryIterateNext</c> uses it.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5D93D9
    // Broiler-Human:        PENDING
    private JsValue NextAsync(JsIteratorRecord record)
    {
        Charge(2);
        record.Done = true;
        return Call(record.Next, record.Iterator, []);
    }

    /// <summary>Takes the awaited answer of an async iterator's <c>next</c>; false when the iteration is over.</summary>
    /// <remarks>
    /// THE RECORD COMES BACK OFF DONE HERE, and only here. Everything from the call of <c>next</c> to this point is a head step the
    /// specification propagates without closing; from this point to the next call it is the loop body, whose abrupt exits owe the
    /// iterator its <c>return</c>.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=401298
    // Broiler-Human:        PENDING
    private bool TakeAwaitedStep(JsIteratorRecord record, JsValue step, out JsValue value)
    {
        if (!step.IsObject)
        {
            ThrowTypeError("Iterator result " + Describe(step) + " is not an object");
        }

        if (GetProperty(step, "done").ToBooleanValue())
        {
            value = default;
            return false;
        }

        record.Done = false;
        value = GetProperty(step, "value");
        return true;
    }

    /// <summary>Calls an async iterator's <c>return</c>, whose answer is then awaited; false when there is nothing to await.</summary>
    /// <remarks>
    /// AN ITERATOR THAT IS DONE OR HAS NO <c>return</c> IS NOT AWAITED AT ALL, and the branch is what keeps that promise-free.
    /// <c>AsyncIteratorClose</c> returns its completion the moment it finds no <c>return</c> to call, so a lowering that awaited
    /// unconditionally would have spent a turn of the job queue on every <c>break</c> out of a loop over an Array.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=A2C062
    // Broiler-Human:        PENDING
    private bool CloseIteratorAsync(JsIteratorRecord record, out JsValue answered)
    {
        answered = default;
        var method = record.Done ? JsValue.Undefined : GetProperty(record.Iterator, "return");

        if (method.IsNullish)
        {
            record.Done = true;
            return false;
        }

        if (!method.IsObject || !method.AsObject().IsCallable)
        {
            ThrowTypeError("The iterator's return is not a function");
        }

        record.Done = true;
        answered = Call(method, record.Iterator, []);
        return true;
    }

    /// <summary>Refuses an async iterator's <c>return</c> that answered no object.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5DF136
    // Broiler-Human:        PENDING
    private void CheckClosed(JsValue answered)
    {
        if (!answered.IsObject)
        {
            ThrowTypeError("The iterator's return answered " + Describe(answered) + " and not an object");
        }
    }

    /// <summary>A dynamic <c>import()</c>.</summary>
    /// <remarks>
    /// <para>
    /// A DYNAMIC IMPORT LEAVES A PROMISE WHERE IT TOOK TWO VALUES, AND NEVER THROWS. Everything that can go wrong past this point - a
    /// specifier that will not coerce, an attribute nothing honours, a module nothing can find, a module whose body threw - reaches the
    /// guest as a rejection, because that is the one thing the language guarantees about this production.
    /// </para>
    /// <para>
    /// CODE COMPILED WITH NO REFERRER - eval code, a Function body - resolves against the running script or module (JSD-0024 section 20).
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=2DA16B
    // Broiler-Human:        PENDING
    private JsValue ImportDynamically(JsProgram program, string written, JsValue specifier, JsValue options) =>
        DynamicImport(program, written.Length == 0 ? activeReferrer : written, specifier, options);

    /// <summary>
    /// <c>import.meta</c> LEAVES THE ONE OBJECT THE MODULE HAS, built the first time it is asked for. Building it in the module's initialiser
    /// instead would have made an object for every module of every graph, whether or not a line of the module ever mentions it.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=274149
    // Broiler-Human:        PENDING
    private JsValue MetaOf(JsProgram program, int module)
    {
        var instance = Graph(program)[module];

        if (instance.Meta is null)
        {
            Charge(FuelPerInstruction);
            instance.Meta = new JsObject(prototype: null);
        }

        return JsValue.Object(instance.Meta);
    }

    /// <summary>A template's strings where there are too many for the stack: they come in two Arrays.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=3AA31E
    // Broiler-Human:        PENDING
    private JsValue WideTemplateObject(JsProgram program, int site, JsValue cooked, JsValue raw)
    {
        var raws = ArgumentsOf(raw);
        return JsValue.Object(TemplateObject(program, site, new ReadOnlySpan<JsValue>(ArgumentsOf(cooked)), new ReadOnlySpan<JsValue>(raws)));
    }
}
