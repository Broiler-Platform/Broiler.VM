// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   7
// Annotated:        7/7
// Exempt:           8
// Human-reviewed:   0/7
// IP risk:          Low
// Security risk:    High
// Criteria:         2/2
// Resource impact:  2/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Collections.Generic;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>
/// The realm's global LEXICAL environment: the bindings a script-level <c>let</c>, <c>const</c> or
/// <c>class</c> makes, which are not properties of the global object.
/// </summary>
/// <remarks>
/// <para>
/// <b>The global environment record has two halves and only one of them is the global object.</b>
/// A <c>var</c> and a function declaration create a PROPERTY: <c>globalThis</c> shows it, a read
/// before the declaration answers <c>undefined</c>, and the property is what a later script sees. A
/// <c>let</c>, a <c>const</c> and a <c>class</c> create a BINDING in the declarative half beside
/// that object, and every one of those three sentences is false of it — which is why this is a
/// table of its own and not a set of properties with a flag.
/// </para>
/// <para>
/// <b>It belongs to the realm because the bindings outlive the script that declared them.</b> The
/// alternative, a slot in the script's own frame, is what this profile does for every other
/// lexical binding and it cannot work here: a conformance run evaluates its harness files as
/// separate scripts in one realm, several of them publish a helper with <c>const</c>, and a binding
/// in the declaring frame would be gone before the test that reads it ran.
/// </para>
/// <para>
/// <b>A declaration that meets an existing binding replaces it rather than refusing</b>, and since
/// JSeal V15-host no script reaches that case with a row to check. The language makes a
/// re-declaration a <c>SyntaxError</c> raised before the script runs, and the executor now raises it
/// there: a script body's script-declarations row is checked by <c>GlobalDeclarationInstantiation</c>
/// before its first instruction, so a script that would meet an existing binding creates nothing.
/// Evaluated source no longer comes here at all - since V15 eval code keeps its lexical declarations
/// in a record of its own - so what is left of the old leniency is an artifact written before the
/// row existed, which is instantiated as it always was.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=60DD8D
// Broiler-Human:        PENDING
internal sealed partial class JsRealm
{
    /// <summary>The bindings, by name, in no order a program can observe.</summary>
    /// <remarks>
    /// Allocated once and usually empty: a program with no script-level lexical declaration pays
    /// one <c>Count</c> comparison per global reference and nothing else.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=766B0F
    // Broiler-Human:        PENDING
    private readonly Dictionary<string, JsLexicalBinding> lexicals = [];

    /// <summary>Whether any script-level lexical binding exists at all.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=7539CD
    // Broiler-Human:        PENDING
    internal bool HasLexicals => lexicals.Count != 0;

    /// <summary>Creates or replaces an uninitialised binding.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=FFBE46
    // Broiler-Human:        PENDING
    internal void DeclareLexical(string name, bool mutable)
    {
        lexicals[name] = new JsLexicalBinding(mutable);

        // It stands before a property of the global object that a lookup may have remembered.
        JsShape.Advance();
    }

    /// <summary>The binding <paramref name="name"/> stands for, if this half has one.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=B22AF3
    // Broiler-Human:        PENDING
    internal bool TryLexical(string name, out JsLexicalBinding binding) =>
        lexicals.TryGetValue(name, out binding!);
}

/// <summary>One binding of the global lexical environment.</summary>
/// <remarks>
/// <b>The uninitialised state is the temporal dead zone and it is a state rather than a value.</b> A
/// sentinel value would have been reachable: <c>undefined</c> is what an uninitialised <c>let</c>
/// takes when its declaration has no initialiser, so a binding holding it is initialised and one
/// that has never been reached is not, and no value tells the two apart.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=AC224D
// Broiler-Human:        PENDING
internal sealed class JsLexicalBinding
{
    /// <summary>Creates the binding a declaration makes, before its initialiser has run.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=FBD27E
    // Broiler-Human:        PENDING
    internal JsLexicalBinding(bool mutable) => Mutable = mutable;

    /// <summary>Whether an assignment to this binding is admitted at all.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=A37B05
    // Broiler-Human:        PENDING
    internal bool Mutable { get; }

    /// <summary>Whether the declaration this binding belongs to has been reached.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=2C1C18
    // Broiler-Human:        PENDING
    internal bool Initialised { get; set; }

    /// <summary>What the binding holds once it has been initialised.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=46FAF6
    // Broiler-Human:        PENDING
    internal unsafe JsValue Value
    {
        get => cell == null ? value : memory!.Read((JsValueCell*)cell);
        set
        {
            if (cell == null)
            {
                this.value = value;
                return;
            }

            memory!.Write((JsValueCell*)cell, in value);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=ECC3C8
    // Broiler-Human:        PENDING
    private JsValue value;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3D7D03
    // Broiler-Human:        PENDING
    private JsMemory? memory;

    // Where the value is once emitted code reads it there, or null.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=3C5A74
    // Broiler-Falsified-If: the cell is another binding's, or in a block that was given back
    // Broiler-Human:        PENDING
    private unsafe void* cell;

    /// <summary>Where the value is, or null while it is here.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=35694C
    // Broiler-Human:        PENDING
    internal unsafe void* Cell => cell;

    /// <summary>Has the value be in a cell from here on, which the caller has written it to.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C2CD72
    // Broiler-Falsified-If: the cell is written before it holds the value
    // Broiler-Human:        PENDING
    internal unsafe void Move(JsMemory memory, void* cell)
    {
        this.memory = memory;
        this.cell = cell;
        value = default;
    }
}
