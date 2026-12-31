// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   85
// Annotated:        85/85
// Exempt:           0
// Human-reviewed:   0/85
// IP risk:          Low
// Security risk:    Critical
// Criteria:         25/25
// Resource impact:  5/10 max
// Unverified:       85
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Profile.JavaScript.Format;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4AD97C
// Broiler-Human:        PENDING
internal sealed unsafe partial class JsEngine
{
    /// <summary>The routines of the instructions that are neither control flow nor arithmetic: one each, and none that asks which it is.</summary>
    /// <remarks>
    /// A routine reads its operands where they stand, in the order the instructions that made them ran, then charges what has run up, because
    /// it may run for long or run guest code, and then does what <c>JsEngine.Instructions.cs</c> or another method of the engine does for the
    /// bytecode form too. What the instruction names - a name, a flag, a count - was read when the code was written and stands behind the
    /// operands.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0BE0F6
    // Broiler-Human:        PENDING
    internal sealed unsafe partial class JsCellRun
    {
        /// <summary>What such a routine begins with: the activation, and what its step was told.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E9FAEA
        // Broiler-Human:        PENDING
        private View Take(long fuel, long at, long operands, out int[] told)
        {
            var act = Arrive(fuel, (int)at);
            told = act.Operands[(int)operands];
            return act;
        }

        /// <summary>The <c>arguments</c> object, joined to the parameters where the language joins them.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=6346C8
        // Broiler-Human:        PENDING
        internal nint NewArguments(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out _);
            engine.Settle();
            return Write(act, at, ArgumentsOf(act));
        }

        /// <summary>The <c>arguments</c> object of a frame.</summary>
        /// <remarks>
        /// <b>The frame's scope is made an object of only where an element is joined to a parameter.</b> That object keeps the scope and all it names until the .NET collector has found it gone, which is
        /// much for a function that takes no parameter and only goes through what it was passed.
        /// </remarks>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=7977BC
        // Broiler-Falsified-If: an element that the language joins to a parameter is not
        // Broiler-Human:        PENDING
        private JsValue ArgumentsOf(View act)
        {
            var unit = act.Row.Code;
            var arguments = act.Arguments;
            var maps = !unit.IsStrict && !unit.BindsParameters;
            return JsValue.Object(engine.Realm.CreateArguments(
                arguments, act.Self, maps, maps && arguments.Length != 0 && unit.ParameterCount != 0 ? act.Own : null, (int)unit.ParameterCount));
        }

        /// <summary><c>new.target</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D4B548
        // Broiler-Human:        PENDING
        internal nint LoadNewTarget(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            return Write(act, at, act.NewTarget.IsEmpty ? JsValue.Undefined : act.NewTarget);
        }

        /// <summary>A rest parameter: an array of what was passed from an argument on, which costs a unit for each.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=92E5DB
        // Broiler-Falsified-If: the array has another element than the bytecode form's, or an element that was not paid for
        // Broiler-Human:        PENDING
        internal nint RestArguments(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            var passed = *(int*)(act.At + UbcCellFrame.Passed);
            var count = passed > told[0] ? passed - told[0] : 0;

            if (count != 0)
            {
                engine.Charge((ulong)count);
            }

            var values = passed > act.Cells.Kept ? act.Arguments : null;
            memory.Prepare(0);
            var made = memory.NewListed(JsObject.RootUnder(realm.ArrayPrototype, JsShapeKind.Array), count, out var cells);
            var kept = (JsValueCell*)act.At + act.Cells.KeptAt + told[0];

            for (var element = 0; element < count; element++)
            {
                if (values is null)
                {
                    cells[element] = kept[element];
                }
                else
                {
                    memory.Write(cells + element, in values[told[0] + element]);
                }
            }

            Made(act, at, made);
            return 1;
        }

        /// <summary>Declares a global <c>var</c> or function.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=5D52DA
        // Broiler-Human:        PENDING
        internal nint DeclareGlobal(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            engine.DeclareGlobalVariable(act.Names[told[0]]);
            return 1;
        }

        /// <summary>Declares a global <c>let</c>, <c>const</c> or class.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=C71C5B
        // Broiler-Human:        PENDING
        internal nint DeclareLexical(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            engine.Realm.DeclareLexical(act.Names[told[0]], mutable: told[1] != 0);
            return 1;
        }

        /// <summary>Gives a global <c>let</c>, <c>const</c> or class its value.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=92D451
        // Broiler-Human:        PENDING
        internal nint InitialiseLexical(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            engine.InitialiseLexical(act.Names[told[1]], first);
            return 1;
        }

        /// <summary><c>delete</c> of a name nothing declares.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=050C9A
        // Broiler-Human:        PENDING
        internal nint DeleteGlobal(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            return Write(act, at, engine.DeleteGlobal(act.Names[told[0]]));
        }

        /// <summary>Enters a <c>with</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D984E5
        // Broiler-Human:        PENDING
        internal nint PushObjectScope(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            act.Scope = memory.ReferenceTo(engine.ObjectScope(first, act.Innermost));
            act.Records++;
            return 1;
        }

        /// <summary>The object a name is found in at run time.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=3D9097
        // Broiler-Human:        PENDING
        internal nint ResolveName(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            return Write(act, at, engine.ResolveName(act.Innermost, told[0], act.Names[told[1]]));
        }

        /// <summary>Reads a name found at run time.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=DBF416
        // Broiler-Human:        PENDING
        internal nint LoadEvalName(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            return Write(act, at, engine.ReadEvalName(EvalBoundary(act.Innermost, told[0]), act.Names[told[1]], told[2] != 0));
        }

        /// <summary>Writes a name found at run time.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=CBA999
        // Broiler-Human:        PENDING
        internal nint StoreEvalName(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            engine.WriteEvalName(EvalBoundary(act.Innermost, told[1]), act.Names[told[2]], first, act.Row.Code.IsStrictAt(act.Pc));
            return 1;
        }

        /// <summary>Reads a name found at run time and what a call through it has for a receiver, into two cells.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=72E1C3
        // Broiler-Human:        PENDING
        internal nint LoadEvalNameWithBase(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            var value = engine.EvalNameWithBase(EvalBoundary(act.Innermost, told[0]), act.Names[told[1]], out var receiver);
            memory.Write((JsValueCell*)act.At + (int)(at >> 32) + 1, in receiver);
            return Write(act, at, value);
        }

        /// <summary><c>delete</c> of a name found at run time.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=AD28CA
        // Broiler-Human:        PENDING
        internal nint DeleteEvalName(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            return Write(act, at, engine.DeleteEvalName(EvalBoundary(act.Innermost, told[0]), act.Names[told[1]], act.Row.Code.IsStrictAt(act.Pc)));
        }

        /// <summary>The receiver of a call through a name that was found.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=3F2565
        // Broiler-Falsified-If: guest code is given the object a function's eval variables are kept in
        // Broiler-Human:        PENDING
        internal nint WithBaseObject(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return Write(act, at, BaseOfName(first));
        }

        /// <summary>Writes a variable eval code declared.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=16269E
        // Broiler-Human:        PENDING
        internal nint StoreEvalVariable(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            engine.WriteEvalVariable(EvalBoundary(act.Innermost, told[1]), act.Names[told[2]], first);
            return 1;
        }

        /// <summary>Sets a variable eval code declares.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=8F683C
        // Broiler-Human:        PENDING
        internal nint SetEvalVariable(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            engine.SetEvalVariableOf(act.Innermost, told[1], act.Names[told[2]], first);
            return 1;
        }

        /// <summary>An array literal.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=2; Fingerprint=91AA9E
        // Broiler-Human:        PENDING
        internal nint NewArray(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var elements = Gather(act, told, 0);
            engine.Settle();
            memory.Prepare(0);
            var shape = JsObject.RootUnder(realm.ArrayPrototype, JsShapeKind.Array);
            var made = memory.NewListed(shape, elements.Length, out var cells);

            for (var element = 0; element < elements.Length; element++)
            {
                memory.Write(cells + element, in elements[element]);
            }

            Made(act, at, made);
            RememberMaking(act, (int)(operands >> 32), memory.NumberOf(shape), 0, *(uint*)(shared + UbcShared.Domain));
            return 1;
        }

        /// <summary>Reads a name out of a <c>with</c>'s object.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=9FA523
        // Broiler-Human:        PENDING
        internal nint GetObjectBinding(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return Write(act, at, engine.ReadObjectBinding(first, act.Names[told[1]], act.Row.Code.IsStrictAt(act.Pc)));
        }

        /// <summary>Writes a name into a <c>with</c>'s object.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=869D46
        // Broiler-Human:        PENDING
        internal nint SetObjectBinding(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            engine.WriteObjectBinding(first, act.Names[told[2]], second, act.Row.Code.IsStrictAt(act.Pc));
            return Write(act, at, second);
        }

        /// <summary>A named member of an object literal.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=39BC4E
        // Broiler-Human:        PENDING
        internal nint DefineField(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            var name = act.Names[told[2]];
            var subject = Lies(act, told[0], in first);
            var before = subject is null ? null : RememberWrite(act, told[3], subject, name, defines: true);
            DefineLiteralField(first, name, second);

            if (before is not null)
            {
                RememberAdded(act, told[3], subject!, before, name);
            }

            return 1;
        }

        /// <summary>A computed member of an object literal.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=E82A80
        // Broiler-Human:        PENDING
        internal nint DefineIndexed(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            var third = Read(act, told[2]);
            engine.Settle();
            engine.DefineByKey(first.AsObject(), second, third);
            return 1;
        }

        /// <summary>The <c>__proto__</c> member of an object literal.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=EBFA6D
        // Broiler-Human:        PENDING
        internal nint SetPrototypeLiteral(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            DefineLiteralPrototype(first, second);
            return 1;
        }

        /// <summary>A getter or a setter of an object literal.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=054C1A
        // Broiler-Human:        PENDING
        internal nint DefineAccessor(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            DefineLiteralAccessor(first, act.Names[told[2]], second, getter: told[3] != 0);
            return 1;
        }

        /// <summary>An element after a spread.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=F125E1
        // Broiler-Human:        PENDING
        internal nint ArrayAppend(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            engine.AppendElement(first, second);
            return 1;
        }

        /// <summary>Elements an array literal leaves out.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6B3CBA
        // Broiler-Human:        PENDING
        internal nint ArrayHoles(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            AppendHoles(first, told[1]);
            return 1;
        }

        /// <summary>A spread in an array literal or an argument list.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=C349D1
        // Broiler-Human:        PENDING
        internal nint SpreadArray(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            engine.AppendSpread(first, second);
            return 1;
        }

        /// <summary>A spread in an object literal.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=29D610
        // Broiler-Human:        PENDING
        internal nint SpreadObject(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            engine.CopyDataProperties(first.AsObject(), second);
            return 1;
        }

        /// <summary><c>delete base.name</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=43CA7D
        // Broiler-Human:        PENDING
        internal nint DeleteProperty(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return Write(act, at, engine.DeleteNamed(first, act.Names[told[1]], act.Row.Code.IsStrictAt(act.Pc)));
        }

        /// <summary><c>delete base[key]</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=C3FA63
        // Broiler-Human:        PENDING
        internal nint DeleteIndex(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            return Write(act, at, engine.DeleteIndexed(first, second, act.Row.Code.IsStrictAt(act.Pc)));
        }

        /// <summary>A function made of a unit where it stands.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=F0C0A2
        // Broiler-Falsified-If: the function sees another scope, this, new.target or home object than the one that made it has
        // Broiler-Human:        PENDING
        internal nint Closure(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            memory.Prepare(0);

            // MOST CLOSURES ARE ONLY EVER CALLED, and one that is has no managed object. An arrow that may ask for more than `this` begins as one.
            if ((!act.Program.Functions[told[0]].IsArrow || act.MakesPlainArrows) &&
                memory.TryClosure(
                    act.Program, told[0], act.Scope, (JsValueCell*)(act.At + UbcCellFrame.Receiver), *(uint*)(act.At + UbcCellFrame.Origin), (JsValueCell*)act.At + (int)(at >> 32)))
            {
                if (SiteOf(act, told[1]) is var site && site != null)
                {
                    Tell(site, 0, 0, (ulong)memory.RowOf(act.Program, told[0])!.At);
                }

                return 1;
            }

            engine.Settle();
            return Write(act, at, JsValue.Object(engine.Realm.CreateClosure(
                act.Program, told[0], act.Innermost, act.ThisValue, act.ThisBinding, act.NewTarget, Active(act), engine.activeReferrer)));
        }

        /// <summary>A method, a getter or a setter of a literal or a class.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=FD951D
        // Broiler-Human:        PENDING
        internal nint DefineMethod(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            var third = Read(act, told[2]);
            engine.Settle();
            engine.DefineLiteralMethod(first, second, third, (byte)told[3]);
            return 1;
        }

        /// <summary><c>super[key]</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=011EA2
        // Broiler-Falsified-If: the key is converted before the this binding or the home object is read
        // Broiler-Human:        PENDING
        internal nint LoadSuperProperty(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return Write(act, at, engine.ReadSuper(Active(act), act.ThisValue, act.ThisBinding, ref first));
        }

        /// <summary><c>super[key]</c> that is then written: the converted key, and the value in the cell above it.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=4618BC
        // Broiler-Falsified-If: the key is converted before the this binding or the home object is read
        // Broiler-Human:        PENDING
        internal nint LoadSuperPropertyKeepKey(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            var value = engine.ReadSuper(Active(act), act.ThisValue, act.ThisBinding, ref first);
            memory.Write((JsValueCell*)act.At + (int)(at >> 32) + 1, in value);
            return Write(act, at, first);
        }

        /// <summary><c>super[key] = value</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=C2FA75
        // Broiler-Falsified-If: the key is converted before the this binding or the home object is read
        // Broiler-Human:        PENDING
        internal nint StoreSuperProperty(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            engine.WriteSuper(Active(act), act.ThisValue, act.ThisBinding, first, second, act.Row.Code.IsStrictAt(act.Pc));
            return Write(act, at, second);
        }

        /// <summary>A class made of its constructor and of what it extends.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=6F89F3
        // Broiler-Falsified-If: the class extends something other than its heritage
        // Broiler-Human:        PENDING
        internal nint NewClass(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var derived = told.Length > 1;
            var heritage = Read(act, told[0]);
            var constructor = derived ? Read(act, told[1]) : heritage;
            engine.Settle();
            return Write(act, at, engine.BuildClass(constructor, derived, derived ? heritage : JsValue.Undefined));
        }

        /// <summary>Records a field or a private member of a class.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=9C5B91
        // Broiler-Falsified-If: an element is recorded for another class
        // Broiler-Human:        PENDING
        internal nint DefineClassElement(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            var third = Read(act, told[2]);
            var body = Read(act, told[3]);
            engine.Settle();
            engine.RecordClassElement((JsScriptFunction)first.AsObject(), second.AsObject(), third, body, (byte)told[4]);
            return 1;
        }

        /// <summary>Runs the static elements of a class.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=65E73B
        // Broiler-Human:        PENDING
        internal nint RunStaticElements(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            engine.RunStaticElements((JsScriptFunction)first.AsObject());
            return 1;
        }

        /// <summary>A private name, new each time its class is evaluated.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=B893A8
        // Broiler-Falsified-If: two evaluations of one class share a private name
        // Broiler-Human:        PENDING
        internal nint NewPrivateName(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            return Write(act, at, engine.PrivateName(act.Program.Constants[told[0]]));
        }

        /// <summary><c>base.#name</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=AC30C3
        // Broiler-Falsified-If: an object without the name answers
        // Broiler-Human:        PENDING
        internal nint LoadPrivate(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            return Write(act, at, engine.ReadPrivate(first, second.AsSymbol()));
        }

        /// <summary><c>base.#name = value</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=879A64
        // Broiler-Falsified-If: an object without the name is given it
        // Broiler-Human:        PENDING
        internal nint StorePrivate(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            var third = Read(act, told[2]);
            engine.Settle();
            engine.WritePrivate(first, second.AsSymbol(), third);
            return Write(act, at, third);
        }

        /// <summary><c>#name in base</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8B1861
        // Broiler-Human:        PENDING
        internal nint HasPrivate(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            return Write(act, at, engine.AsksPrivate(first, second.AsSymbol()));
        }

        /// <summary><c>super(...)</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A22E98
        // Broiler-Falsified-If: the constructed object is not bound as this
        // Broiler-Human:        PENDING
        internal nint SuperCall(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var arguments = Gather(act, told, 0);
            engine.Settle();
            return Write(act, at, engine.SuperConstruct(Active(act), act.ThisBinding, act.NewTarget, arguments));
        }

        /// <summary><c>super(...)</c> with a spread.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=C17B1F
        // Broiler-Falsified-If: the constructed object is not bound as this
        // Broiler-Human:        PENDING
        internal nint SuperCallSpread(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return Write(act, at, engine.SuperConstruct(Active(act), act.ThisBinding, act.NewTarget, engine.ArgumentsOf(first)));
        }

        /// <summary>The <c>super(...arguments)</c> of a constructor nobody wrote.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=AD89D9
        // Broiler-Falsified-If: the constructed object is not bound as this
        // Broiler-Human:        PENDING
        internal nint SuperCallForwarded(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            return Write(act, at, engine.SuperConstruct(Active(act), act.ThisBinding, act.NewTarget, act.Arguments));
        }

        /// <summary>Refuses to destructure <c>undefined</c> and <c>null</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=300594
        // Broiler-Human:        PENDING
        internal nint RequireCoercible(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            engine.RequireCoercible(first, act.Names[told[1]]);
            return 1;
        }

        /// <summary>The key of a computed member that is read and then written.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=CEC9A1
        // Broiler-Human:        PENDING
        internal nint ToPropertyKey(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            return Write(act, at, engine.KeyOf(first, second));
        }

        /// <summary>A template's strings, the same object each time.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=195267
        // Broiler-Human:        PENDING
        internal nint GetTemplateObject(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var chunks = Gather(act, told, 0);
            engine.Settle();
            return Write(act, at, JsValue.Object(engine.TemplateObject(act.Program, act.Pc, chunks, 0, chunks.Length / 2)));
        }

        /// <summary>A template's strings where there are too many for the stack.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=E33CC9
        // Broiler-Human:        PENDING
        internal nint GetTemplateObjectWide(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            return Write(act, at, engine.WideTemplateObject(act.Program, act.Pc, first, second));
        }

        /// <summary>What a <c>for-in</c> goes over.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=1AB097
        // Broiler-Human:        PENDING
        internal nint ForInStart(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return Write(act, at, JsValue.Object(engine.Realm.CreateEnumerator(engine, first)));
        }

        /// <summary>The next key of a <c>for-in</c>, or its end.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=6E4742
        // Broiler-Human:        PENDING
        internal nint ForInNext(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return ((JsEnumerator)first.AsObject()).TryNext(out var key) ? Write(act, at, JsValue.String(key)) : 2;
        }

        /// <summary>What a <c>for-of</c>, a spread or a pattern goes over.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=940D12
        // Broiler-Human:        PENDING
        internal nint IterateStart(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return Write(act, at, JsValue.Object(engine.GetIterator(first)));
        }

        /// <summary>The next value of an iteration, or its end.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=8AFB19
        // Broiler-Human:        PENDING
        internal nint IterateNext(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return engine.TryIterateNext((JsIteratorRecord)first.AsObject(), out var element) ? Write(act, at, element) : 2;
        }

        /// <summary>What is left of an iteration, in an Array.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=CA4CD2
        // Broiler-Human:        PENDING
        internal nint IterateRest(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return Write(act, at, JsValue.Object(engine.DrainIterator((JsIteratorRecord)first.AsObject())));
        }

        /// <summary>Closes an iterator that is left early.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=BE327F
        // Broiler-Human:        PENDING
        internal nint IterateClose(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            engine.CloseIterator((JsIteratorRecord)first.AsObject(), quietly: told[1] != 0);
            return 1;
        }

        /// <summary>What a <c>for await</c> goes over.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=BA46A5
        // Broiler-Human:        PENDING
        internal nint IterateStartAsync(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return Write(act, at, JsValue.Object(engine.Realm.GetAsyncIterator(first)));
        }

        /// <summary>What an async iterator's <c>next</c> answered, not awaited yet.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=E5851E
        // Broiler-Human:        PENDING
        internal nint IterateNextAsync(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return Write(act, at, engine.NextAsync((JsIteratorRecord)first.AsObject()));
        }

        /// <summary>The value of an async iterator's awaited step, or the end.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=4723D5
        // Broiler-Human:        PENDING
        internal nint IterateAwaitStep(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            return engine.TakeAwaitedStep((JsIteratorRecord)first.AsObject(), second, out var value) ? Write(act, at, value) : 2;
        }

        /// <summary>What an async iterator's <c>return</c> answered, or that there is nothing to await.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=B5C42A
        // Broiler-Human:        PENDING
        internal nint IterateCloseAsync(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return engine.CloseIteratorAsync((JsIteratorRecord)first.AsObject(), out var answered) ? Write(act, at, answered) : 2;
        }

        /// <summary>Refuses an async iterator's <c>return</c> that answered no object.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=43A33F
        // Broiler-Human:        PENDING
        internal nint IterateCloseCheck(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            engine.CheckClosed(first);
            return 1;
        }

        /// <summary>An imported binding, as it is now.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=49D5A1
        // Broiler-Human:        PENDING
        internal nint LoadImport(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            return Write(act, at, JsModuleNamespace.Read(act.Program.ImportBindings[told[0]], engine.Graph(act.Program), engine));
        }

        /// <summary>An assignment to a constant.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=E0CA51
        // Broiler-Human:        PENDING
        internal nint ThrowImmutable(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            _ = Read(act, told[0]);
            engine.Settle();
            engine.ThrowTypeError("Assignment to constant variable '" + act.Names[told[1]] + "'");
            return 0;
        }

        /// <summary>An assignment to what is no reference.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=8C3939
        // Broiler-Human:        PENDING
        internal nint ThrowReferenceError(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            _ = told;
            engine.Settle();
            engine.ThrowReferenceError("this reference cannot be assigned to or deleted");
            return 0;
        }

        /// <summary>A dynamic <c>import()</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=10A645
        // Broiler-Human:        PENDING
        internal nint ImportCall(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            return Write(act, at, engine.ImportDynamically(act.Program, act.Names[told[2]], first, second));
        }

        /// <summary><c>import.meta</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=390579
        // Broiler-Human:        PENDING
        internal nint ImportMeta(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Settle();
            return Write(act, at, engine.MetaOf(act.Program, told[0]));
        }

        /// <summary>What <c>using</c> declarations of a block are kept in.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=2BE2B6
        // Broiler-Human:        PENDING
        internal nint DisposeScope(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            engine.Charge(1);
            _ = told;
            engine.Settle();
            return Write(act, at, JsValue.Object(new JsDisposeScope()));
        }

        /// <summary>A <c>using</c> declaration.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=51FB51
        // Broiler-Human:        PENDING
        internal nint DisposeAdd(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            engine.Realm.DisposeScopeAdd(engine, JsDisposeScope.From(second), first, told[2] != 0);
            return 1;
        }

        /// <summary>A throw that joins what is being disposed.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=36BF8B
        // Broiler-Human:        PENDING
        internal nint DisposeFold(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            engine.Realm.DisposeScopeFold(engine, JsDisposeScope.From(second), first);
            return 1;
        }

        /// <summary>The next disposal to await, or that there is none.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=9E38D1
        // Broiler-Human:        PENDING
        internal nint DisposeStep(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            return engine.Realm.DisposeScopeStep(engine, JsDisposeScope.From(first), out var awaited) ? Write(act, at, awaited) : 2;
        }

        /// <summary>What a disposed block completes with.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=70737B
        // Broiler-Human:        PENDING
        internal nint DisposeEnd(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            engine.Settle();
            var settled = engine.Realm.DisposeScopeEnd(engine, JsDisposeScope.From(first), told[1] != 0);
            return told[1] != 0 ? Write(act, at, settled) : 1;
        }

        /// <summary>A call written <c>eval(...)</c>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=5; Fingerprint=A4FFE6
        // Broiler-Falsified-If: a call of anything but the intrinsic is evaluated in the caller's scope, or a call of it is not
        // Broiler-Human:        PENDING
        internal nint CallEval(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var callee = Read(act, told[0]);
            var receiver = Read(act, told[1]);
            return Evaluates(act, at, callee, receiver, Gather(act, told, 2), (operands >> 32) != 0);
        }

        /// <summary>A call written <c>eval(...)</c> with a spread.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=5; Fingerprint=96A8A1
        // Broiler-Falsified-If: a call of anything but the intrinsic is evaluated in the caller's scope, or a call of it is not
        // Broiler-Human:        PENDING
        internal nint CallEvalSpread(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            var third = Read(act, told[2]);
            return Evaluates(act, at, first, second, engine.ArgumentsOf(third), false);
        }

        /// <summary>A call with a spread.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=AEAC06
        // Broiler-Falsified-If: a call in tail position leaves its frame on the stack
        // Broiler-Human:        PENDING
        internal nint CallSpread(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            var third = Read(act, told[2]);
            var spread = engine.ArgumentsOf(third);

            if ((operands >> 32) != 0 && Replaces(act, first) is { } function)
            {
                return CallInPlace(act, function, second, spread, enters: false);
            }

            return Write(act, at, engine.CallOwing(first, second, spread));
        }

        /// <summary>A <c>new</c> with a spread.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=F14EF6
        // Broiler-Falsified-If: the constructor is given other arguments than the spread left
        // Broiler-Human:        PENDING
        internal nint ConstructSpread(long fuel, long at, long operands)
        {
            var act = Take(fuel, at, operands, out var told);
            var first = Read(act, told[0]);
            var second = Read(act, told[1]);
            engine.Settle();
            return Write(act, at, engine.Construct(first, engine.ArgumentsOf(second)));
        }

        /// <summary>A frame leaves with a value and stays: a <c>yield</c> or an <c>await</c>.</summary>
        /// <remarks>
        /// THE WHOLE OF SUSPENDING. The value leaves on the run's answer, and the height and the offset stay behind in the frame. The offset is
        /// the instruction's own and not the next one's, so a resumption that arrives abruptly raises its throw or its return at a point the
        /// enclosing exception regions actually cover; where a normal one goes on is kept beside it.
        /// </remarks>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D3295D
        // Broiler-Falsified-If: a value of the frame's own is not in its cell when it comes back
        // Broiler-Human:        PENDING
        internal nint Suspend(long fuel, long at, long operands, JsSuspension kind)
        {
            var act = Arrive(fuel, (int)at);
            var value = Read(act, (int)operands);
            engine.Settle();
            var frame = act.Frame!;
            Leave(act, frame, (int)(operands >> 32), act.Pc, (int)(at >> 32));
            frame.Suspension = kind;
            Result = value;
            return 0;
        }

        // Puts the operands and the scopes where the frame keeps them, and notes where it goes on.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=EA718C
        // Broiler-Human:        PENDING
        private void Leave(View act, JsFrame frame, int height, int pc, int after)
        {
            Save(act, frame, height);
            frame.Sp = height;
            frame.Pc = pc;
            frame.After = after;
            frame.Suspended = true;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FFAFEC
        // Broiler-Human:        PENDING
        private void Save(View act, JsFrame frame, int height)
        {
            for (var cell = 0; cell < height; cell++)
            {
                frame.Stack[cell] = memory.Read((JsValueCell*)act.At + cell);
            }

            var scopes = frame.Scopes;
            var innermost = act.Innermost;

            if (scopes.Count == act.Records && ReferenceEquals(scopes[^1], innermost))
            {
                return;
            }

            scopes.Clear();

            for (var record = 0; record < act.Records; record++)
            {
                scopes.Add(innermost);
                innermost = innermost.Parent!;
            }

            scopes.Reverse();
        }

        /// <summary>The end of a generator's parameters, where it stops until somebody asks for its first value.</summary>
        /// <remarks>
        /// THE OFFSET IS LEFT PAST THIS INSTRUCTION AND NOT AT IT, which is the opposite of what <see cref="Suspend"/> does and for the opposite
        /// reason: a yield is RE-ENTERED so that an abrupt resumption raises inside the regions covering it, and this is not re-entered at all.
        /// </remarks>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=F5C12A
        // Broiler-Falsified-If: a body begins before its first value is asked for, or runs its parameters twice
        // Broiler-Human:        PENDING
        internal nint EnterBody(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            engine.Settle();

            if (act.Frame is not { BindingParameters: true } frame)
            {
                return 1;
            }

            frame.BindingParameters = false;
            Leave(act, frame, (int)operands, (int)(at >> 32), (int)(at >> 32));
            Result = JsValue.Undefined;
            return 0;
        }

        /// <summary>A <c>yield*</c>, which is entered again at each resumption until the inner iterator is done.</summary>
        /// <remarks>
        /// TWO DELEGATION LOOPS AND ONE INSTRUCTION, chosen by the unit's own flag rather than by anything on the stack, which cannot change at run
        /// time.
        /// </remarks>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=91EEAE
        // Broiler-Falsified-If: a resumption reaches another iterator than the one delegated to
        // Broiler-Human:        PENDING
        internal nint YieldDelegate(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            engine.Settle();
            var frame = act.Frame!;
            var height = (int)operands;

            Save(act, frame, height);
            var sp = frame.Delegating ? height - 1 : height;
            var step = act.Row.Code.IsAsync
                ? engine.DelegateAsync(frame, frame.Stack, ref sp, act.Pc)
                : engine.Delegate(frame, frame.Stack, ref sp, act.Pc);

            if (frame.Suspended)
            {
                Result = step;
                return 0;
            }

            memory.Write((JsValueCell*)act.At + height - 1, in step);
            return 1;
        }

        /// <summary>The function whose home object and private names the code in <paramref name="act"/> has: an arrow's is the one around it.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=4BE145
        // Broiler-Falsified-If: an arrow answers itself
        // Broiler-Human:        PENDING
        private static JsScriptFunction? Active(View act) =>
            act.Self is not { } self ? null : act.Row.Code.IsArrow ? self.LexicalActiveFunction : self;

        /// <summary>The function a call in tail position is to run in the caller's place, or null when it is to be called like any other.</summary>
        /// <remarks>That the call is in tail position was found when it was written; what it calls and how this frame was entered is known here.</remarks>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D3C62B
        // Broiler-Falsified-If: a frame is given up for a class constructor, a generator or an async function, or by one that constructs
        // Broiler-Human:        PENDING
        private static JsScriptFunction? Replaces(View act, JsValue callee)
        {
            if (!act.TailCalls || act.NewTarget.Type != JsType.Undefined || act.Frame is not null ||
                callee.AsObjectOrNull() is not JsScriptFunction { IsClassConstructor: false } function)
            {
                return null;
            }

            var entered = function.Program.Functions[function.Unit];
            return entered.IsGenerator || entered.IsAsync ? null : function;
        }

        /// <summary>A call through the name <c>eval</c>.</summary>
        /// <remarks>
        /// THE SPELLING SAYS DIRECT; THE VALUE DECIDES WHETHER IT IS. A program may assign to the global <c>eval</c>, and a call to whatever it now
        /// holds is an ordinary call however it is written - in tail position too.
        /// </remarks>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=5; Fingerprint=F8FE4E
        // Broiler-Falsified-If: a call of anything but the intrinsic is evaluated in the caller's scope, or a call of it is not
        // Broiler-Human:        PENDING
        private nint Evaluates(View act, long at, JsValue callee, JsValue receiver, JsValue[] arguments, bool last)
        {
            if (engine.Realm.IsEvalIntrinsic(callee))
            {
                engine.Settle();
                return Write(act, at, engine.EvaluateDirect(
                    act.Program, act.UnitIndex, act.Pc, act.Innermost, act.Records, arguments, act.ThisValue, act.ThisBinding, act.NewTarget, Active(act)));
            }

            if (last && Replaces(act, callee) is { } function)
            {
                return CallInPlace(act, function, receiver, arguments, enters: false);
            }

            return Write(act, at, engine.CallOwing(callee, receiver, arguments));
        }
    }
}
