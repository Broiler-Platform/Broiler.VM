// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   10
// Annotated:        10/10
// Exempt:           2
// Human-reviewed:   0/10
// IP risk:          None
// Security risk:    Medium
// Criteria:         1/0
// Resource impact:  3/10 max
// Unverified:       10
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.ECMAScript.Syntax;
using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Profile.JavaScript.Compiler;

// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=F3B442
// Broiler-Human:        PENDING
public sealed partial class JsCompiler
{

    // ---- hoisting ------------------------------------------------------------------------------

    /// <remarks>
    /// <b>It answers what the body declares, for the script-declarations row</b> (JSeal V15-host): the
    /// lexical names, the <c>var</c> names that are no function's, the function names one per name,
    /// and the Annex B aliases one per name. The instructions below still create every binding; the
    /// row lets the executor run the specification's checks before the first of them.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=6A704D
    // Broiler-Human:        PENDING
    private (string[] LexicalNames, string[] VarNames, string[] FunctionNames, string[] AnnexBNames) HoistProgram(
        JsModelView.HoistingScope unit)
    {
        var names = unit.VarNames;
        var functions = unit.Functions;

        // A FUNCTION DECLARATION CREATES ITS GLOBAL BINDING BEFORE IT IS WRITTEN, and until
        // 2026-09-04 the write was the only step. It worked because a store to a name the global
        // object did not have created it — which is exactly what strict code may not do, so the
        // moment `StoreGlobal` began refusing that *(JSC-93)*, EVERY strict script with a function
        // declaration in it threw a `ReferenceError` about the function it was declaring. The
        // declaration is separate from the write in the specification for this reason: the binding
        // exists before anything assigns to it.
        //
        // AND IT CREATES IT BEFORE THE VAR BINDINGS, NOT AFTER *(corrected: JSC-214)*. The
        // specification's global declaration instantiation creates every function binding and then
        // every var binding, so a script declaring both puts the function on the global object
        // first - and the order own property keys come out in is observable, through
        // `Object.getOwnPropertyNames`, `Object.keys` and `for...in`. This loop ran second until
        // 2026-09-09, which made the order source order for a script whose var came first. A host
        // that recovers a script's declarations by diffing the global's own names across an
        // evaluation - which is how a nested browsing context does it - read them in an order no
        // other engine produces.
        foreach (var function in functions)
        {
            Emit(JsOpcode.DeclareGlobal, InternedName(NameOf(function)));
        }

        foreach (var name in names)
        {
            Emit(JsOpcode.DeclareGlobal, InternedName(name));
        }

        foreach (var function in functions)
        {
            Emit(JsOpcode.Closure, (ushort)CompileFunction(function, JsTreeFacts.At(function), NameOf(function)));
            Emit(JsOpcode.StoreGlobal, InternedName(NameOf(function)));
        }

        // A SCRIPT-LEVEL `let`, `const` OR `class` IS NOT A PROPERTY OF THE GLOBAL OBJECT, and
        // until 2026-09-05 it was one. The three instructions below create bindings of the realm's
        // global LEXICAL environment instead, which is what makes `globalThis.x` not see one, a
        // read before the declaration a `ReferenceError` rather than `undefined`, and an assignment
        // to a script-level `const` a `TypeError` rather than a silent write.
        //
        // THE WHOLE SET IS DECLARED BEFORE THE FIRST STATEMENT RUNS, which is what puts every one
        // of them in its dead zone for exactly the span the language says: from the top of the
        // script to its own initialiser.
        //
        // IN SOURCE ORDER, AND BY CONSTRUCTION RATHER THAN BY ACCIDENT *(SJL-12.6 item 3)*. Until
        // 2026-10-20 the set was a dictionary and these instructions came out in its enumeration
        // order, which a dictionary nothing is removed from happens to keep as insertion order and
        // promises nothing about.
        programLexicals.Clear();
        CollectLexicalKinds(unit.TopLevel, programLexicals);

        foreach (var (name, constant) in programLexicals)
        {
            Emit(
                constant ? JsOpcode.DeclareGlobalConst : JsOpcode.DeclareGlobalLet,
                InternedName(name));
        }

        // ANNEX B GIVES A BLOCK-LEVEL FUNCTION A GLOBAL BINDING TOO, and it is created here with
        // the rest and left holding `undefined` until the declaration is reached. The property has
        // to exist by now for the same reason a declared function's does: `StoreGlobal` refuses to
        // create one *(JSC-93)*, and the write this binding exists for is written where the
        // declaration stands.
        var aliases = unit.AnnexBAliases;

        foreach (var alias in aliases)
        {
            Emit(JsOpcode.DeclareGlobal, InternedName(alias));
        }

        var functionNames = new System.Collections.Generic.List<string>();
        var functionSeen = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal);

        foreach (var function in functions)
        {
            if (functionSeen.Add(NameOf(function)))
            {
                functionNames.Add(NameOf(function));
            }
        }

        var varNames = new System.Collections.Generic.List<string>();
        var varSeen = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal);

        foreach (var name in names)
        {
            if (!functionSeen.Contains(name) && varSeen.Add(name))
            {
                varNames.Add(name);
            }
        }

        var lexicalNames = programLexicals.Names();

        var annexBNames = new System.Collections.Generic.List<string>();
        var aliasSeen = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal);

        foreach (var alias in aliases)
        {
            if (aliasSeen.Add(alias))
            {
                annexBNames.Add(alias);
            }
        }

        return (lexicalNames, [.. varNames], [.. functionNames], [.. annexBNames]);
    }

    /// <summary>Declares and initialises a function body's hoisted bindings.</summary>
    /// <param name="facts">The function's facts, which say what its body declares.</param>
    /// <param name="parameters">
    /// The parameters' record when the body has a variable environment of its own - the current
    /// scope, one record inside it - or <see langword="null"/> when one record holds both.
    /// </param>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=9980D8
    // Broiler-Human:        PENDING
    private void HoistFunction(JsModelView.HoistingScope body, Scope? parameters = null)
    {
        var names = body.VarNames;
        var functions = body.Functions;

        foreach (var name in names)
        {
            if (scope.Has(name))
            {
                continue;
            }

            var slot = scope.Declare(name, constant: false);

            // A BODY `var` OF A PARAMETER'S NAME STARTS WITH THE PARAMETER'S VALUE when the body has
            // a variable environment of its own (FunctionDeclarationInstantiation step 28.f), and is
            // a different binding from then on; `arguments` is one of those names when the object
            // was bound beside the parameters.
            if (parameters is not null && parameters.TryGet(name, out var parameter, out _))
            {
                EmitScoped(JsOpcode.LoadScoped, (byte)Hops(parameters), parameter);
            }
            else
            {
                Emit(JsOpcode.LoadUndefined);
            }

            EmitScoped(JsOpcode.InitialiseScoped, 0, slot);
        }

        // THE BODY'S OWN `let`, `const` AND `class` NAMES ARE DECLARED BEFORE ANY CLOSURE IS BUILT,
        // and left in their dead zone - a slot nothing has initialised is one. A hoisted function
        // is compiled here, above the first statement, so a body that mentioned a `const` of the
        // enclosing function resolved it to a GLOBAL when the slot was created only on reaching the
        // declaration: `function t() { const a = 1; function f() { return a; } return f(); }`
        // threw "a is not defined" (VM-FIX-D). A block already declared its whole set up front for
        // the same reason (JSC-138); the top level of a body is that rule's other half.
        var bodyLexical = body.TopLevel.Lexical;
        DeclareLexical(bodyLexical);

        // THOSE SLOTS ARE THE BODY'S LEXICAL HALF even though they precede the function names and
        // the Annex B aliases declared below, so they are named to the scope explicitly: a direct
        // eval's conflict walk must see `let a` as lexical wherever its slot fell (JSeal V15).
        foreach (var declaration in bodyLexical)
        {
            if (scope.Has(declaration.Name))
            {
                (scope.LexicalSlots ??= []).Add(scope.SlotOf(declaration.Name));
            }
        }

        // EVERY HOISTED NAME IS DECLARED BEFORE ANY BODY IS COMPILED. Two sibling function
        // declarations call each other, and a compiler that declared and compiled them one at a
        // time would resolve the first one's reference to the second as a GLOBAL - which is not a
        // compile error, so the program runs and fails at the call with "not defined". The Octane
        // harness's own RunStep is exactly that shape.
        var slots = new System.Collections.Generic.List<int>(functions.Count);

        foreach (var function in functions)
        {
            slots.Add(
                scope.Has(NameOf(function))
                    ? scope.SlotOf(NameOf(function))
                    : scope.Declare(NameOf(function), constant: false));
        }

        for (var index = 0; index < functions.Count; index++)
        {
            Emit(JsOpcode.Closure, (ushort)CompileFunction(functions[index], JsTreeFacts.At(functions[index]), NameOf(functions[index])));
            EmitScoped(JsOpcode.InitialiseScoped, 0, slots[index]);
        }

        // ANNEX B'S OWN BINDINGS COME LAST AND HOLD `undefined`. A name the body already declared
        // - as a `var`, as a parameter or as a top-level function - keeps the binding it has and
        // gains nothing here, which is what makes `function f() { } { function f() { } }` ONE
        // binding that the block's declaration then updates rather than two that disagree. The
        // binder found the aliases, and finds none in strict code.
        //
        // (Added 2026-12-01, at SJL-15.3's window 1, under the owner's answer 32: AN `arguments` ALIAS IS NO BINDING UNTIL
        // ITS DECLARATION IS EVALUATED. The pinned edition's FunctionDeclarationInstantiation step 32.a.i.2 creates none for
        // `arguments`, and the declaration's evaluation sets the variable environment's binding, which a declarative record
        // creates when it has none - an arrow's, or a body's beside parameter expressions, the records that reach here
        // without one. So its slot has a gate beside it, false until the declaration writes the binding
        // (EmitAnnexBAlias), and every read and write goes past the binding while the gate is false
        // (EmitArgumentsGate), to the function's own arguments object, an enclosing one, a with object or a global, as
        // the language resolves it. A record a direct eval may add to keeps the slot alone, as before, since an
        // evaluation's `var arguments` writes it by name. The slot itself holds the function's arguments object until
        // then where the name resolves to one, for eval code that reads it by name, and undefined otherwise.)
        //
        // (Added 2026-12-01, after review, at SJL-15.3's window 1: EVAL CODE READS AND WRITES THE SLOT, NOT THE GATE. The
        // eval scope map names the slot and no gate, so the slot is kept in step with what direct code reaches past the
        // gate where the lowering can: a write past the gate is written to the slot as well, and a delete of the made
        // binding gives the slot its seed back (EmitArgumentsGate). Eval code's own write before the declaration, and its
        // read where the name past the gate is a with object's property, an enclosing lexical binding, another gated
        // binding or a global, still reach the slot: the residual cases JSD-0088's note of the same day lists.)
        foreach (var alias in body.AnnexBAliases)
        {
            if (scope.Has(alias))
            {
                continue;
            }

            if (!string.Equals(alias, "arguments", System.StringComparison.Ordinal))
            {
                var slot = scope.Declare(alias, constant: false);
                Emit(JsOpcode.LoadUndefined);
                EmitScoped(JsOpcode.InitialiseScoped, 0, slot);
                continue;
            }

            // (Added 2026-12-01, at SJL-15.3's window 1, under the owner's answer 34: AN ALIAS EVAL CODE MAY REACH IS MADE
            // BY NAME. Where a direct eval may run in the function's code or code nested in it, the binding is no slot: the
            // declaration makes it among the record's eval variables (EmitAnnexBAlias, SetEvalVariable), where eval code
            // looks a name up after the record's slots and an evaluation's own `var arguments` makes it, and every read,
            // write, typeof, delete and call of the name searches the record for it (Shadowable). So eval code before the
            // declaration reads past the record, as the edition's GetIdentifierReference does, and after it the
            // function. Such a record kept the slot alone, holding its seed, or the slot and its gate, which eval code
            // never reads.)
            if (body.ArgumentsByName)
            {
                scope.ArgumentsByName = true;
                continue;
            }

            var held = ArgumentsObjectSlot(alias, out var heldHops);

            if (held >= 0)
            {
                EmitScoped(JsOpcode.LoadScoped, (byte)heldHops, held);
            }
            else
            {
                Emit(JsOpcode.LoadUndefined);
            }

            var binding = scope.Declare(alias, constant: false);
            EmitScoped(JsOpcode.InitialiseScoped, 0, binding);

            if (!scope.EvalVariables)
            {
                var made = scope.Declare("#arguments" + scope.SlotCount, constant: false);
                Emit(JsOpcode.LoadFalse);
                EmitScoped(JsOpcode.InitialiseScoped, 0, made);
                scope.ArgumentsGate = (binding, made, heldHops, held);
            }
        }
    }

    /// <summary>
    /// Every name a script's or an evaluated program's top level declares lexically, and whether the
    /// declaration is immutable, from the binder's declarations of that list.
    /// </summary>
    /// <remarks>
    /// A function declared at that level is not one of them: there it is <c>var</c>-scoped. The names
    /// are taken in the binder's order, which is source order (SJL-12.6 items 1 and 3).
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=2CFAF4
    // Broiler-Human:        PENDING
    private static void CollectLexicalKinds(JsModelView.Declarations declarations, SourceOrderedLexicals kinds)
    {
        foreach (var declaration in declarations.Lexical)
        {
            if (!declaration.IsFunction)
            {
                kinds.Declare(declaration.Name, declaration.Constant);
            }
        }
    }

    /// <summary>
    /// The names one statement list declares lexically, in the order its source declares them, and
    /// whether each is immutable.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>It is what decides the order of these outputs, and nothing else decides it</b> (SJL-12.6
    /// item 3, JSD-0080 decision D14): a script's global lexical declarations, its script-declarations
    /// row, and an evaluated program's lexical slots - and so the slot every instruction and scope-map
    /// row that names one of them carries - and the lexical names of its declaration row. It also
    /// decides where in the constant pool each of these names stands, wherever nothing interned it
    /// first: the declaring instructions intern a script's names in this order, and the assembly
    /// interns an evaluated program's in the order of its declaration row. Each is written by walking
    /// this list. Until 2026-10-20 the set was a dictionary, and each came out in the dictionary's
    /// enumeration order - which a dictionary nothing is removed from happens to keep as insertion
    /// order, and which nothing promises.
    /// </para>
    /// <para>
    /// <b>A name declared twice keeps its first place and takes its last kind</b>, which is what the
    /// dictionary's indexer did. The parser refuses a list that declares one lexical name twice, so
    /// no source the lowering is given reaches that branch; it is kept as it was rather than changed,
    /// so that this change moves no byte of any artifact.
    /// </para>
    /// <para>
    /// The membership set beside the list answers <see cref="ContainsKey"/> and holds each name's
    /// place in the list. <b>It is never enumerated</b>, so no hash decides any order here.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=24BA5C
    // Broiler-Falsified-If: two compilations of one source declare its global lexical names, or an evaluated program's, in an order other than the order the source declares them
    // Broiler-Human:        PENDING
    private sealed class SourceOrderedLexicals
    {
        /// <summary>Each name with whether it is immutable, in the order the source declares them.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=D9068B
        // Broiler-Human:        PENDING
        private readonly System.Collections.Generic.List<(string Name, bool Constant)> declared = [];

        /// <summary>The membership set: each name declared so far, with its place in the list.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=74AA8E
        // Broiler-Human:        PENDING
        private readonly System.Collections.Generic.Dictionary<string, int> places =
            new(System.StringComparer.Ordinal);

        /// <summary>Whether <paramref name="name"/> has been declared.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=008368
        // Broiler-Human:        PENDING
        internal bool ContainsKey(string name) => places.ContainsKey(name);

        /// <summary>Forgets every name, for the next script body.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=A3E979
        // Broiler-Human:        PENDING
        internal void Clear()
        {
            declared.Clear();
            places.Clear();
        }

        /// <summary>
        /// Declares <paramref name="name"/> at the end of the list, or, where it is already declared,
        /// gives it <paramref name="constant"/> in the place it already has.
        /// </summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=A8FFFB
        // Broiler-Human:        PENDING
        internal void Declare(string name, bool constant)
        {
            if (places.TryGetValue(name, out var place))
            {
                declared[place] = (name, constant);
                return;
            }

            places.Add(name, declared.Count);
            declared.Add((name, constant));
        }

        /// <summary>The names alone, in source order.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=E5445B
        // Broiler-Human:        PENDING
        internal string[] Names()
        {
            var names = new string[declared.Count];

            for (var index = 0; index < declared.Count; index++)
            {
                names[index] = declared[index].Name;
            }

            return names;
        }

        /// <summary>Walks the names in source order.</summary>
        /// <remarks>Public only because <c>foreach</c> asks for it; the type itself is private.</remarks>
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=B5F07D
        // Broiler-Human:        PENDING
        public System.Collections.Generic.List<(string Name, bool Constant)>.Enumerator GetEnumerator() =>
            declared.GetEnumerator();
    }
}
