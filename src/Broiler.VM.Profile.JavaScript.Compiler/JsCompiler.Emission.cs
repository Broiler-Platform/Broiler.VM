// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   19
// Annotated:        19/19
// Exempt:           0
// Human-reviewed:   0/19
// IP risk:          None
// Security risk:    High
// Criteria:         1/1
// Resource impact:  3/10 max
// Unverified:       19
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.ECMAScript.Syntax;
using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Profile.JavaScript.Compiler;

// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=F3B442
// Broiler-Human:        PENDING
public sealed partial class JsCompiler
{

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=85D476
    // Broiler-Human:        PENDING
    private void Emit(JsOpcode opcode)
    {
        JsArtifactWriter.Emit(buffer.Code, opcode);
        buffer.Track(opcode, 0);
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=E6E1D2
    // Broiler-Human:        PENDING
    private void Emit(JsOpcode opcode, ushort operand)
    {
        JsArtifactWriter.Emit(buffer.Code, opcode, operand);
        buffer.Track(opcode, operand);
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=FB6C8B
    // Broiler-Human:        PENDING
    private void Emit(JsOpcode opcode, byte operand)
    {
        JsArtifactWriter.Emit(buffer.Code, opcode, operand);
        buffer.Track(opcode, operand);
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=70C504
    // Broiler-Human:        PENDING
    private void EmitScoped(JsOpcode opcode, byte hops, int slot)
    {
        JsArtifactWriter.Emit(buffer.Code, opcode, hops, (ushort)slot);
        buffer.Track(opcode, 0);
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=9CA5E1
    // Broiler-Human:        PENDING
    private void Branch(JsOpcode opcode, Label label)
    {
        var site = JsArtifactWriter.EmitBranch(buffer.Code, opcode);
        buffer.BranchSites.Add(site);
        label.Sites.Add(site);
        buffer.Track(opcode, 0);

        if (label.Offset >= 0)
        {
            JsArtifactWriter.PatchBranch(buffer.Code, site, (uint)label.Offset);
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=D48A65
    // Broiler-Human:        PENDING
    private Label NewLabel()
    {
        var label = new Label();
        buffer.Labels.Add(label);
        return label;
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=D41CF2
    // Broiler-Human:        PENDING
    private void Mark(Label label)
    {
        label.Offset = buffer.Code.Count;

        foreach (var site in label.Sites)
        {
            JsArtifactWriter.PatchBranch(buffer.Code, site, (uint)label.Offset);
        }
    }

    /// <summary>Places what follows at <paramref name="span"/> when it names a place at all.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=7E9920
    // Broiler-Human:        PENDING
    private void PositionAt(SliceSourceSpan span)
    {
        if (span.Line > 0)
        {
            Position(span);
        }
    }

    /// <summary>Places a call: at the method's name for a call of a named member, else at its start.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=FB1C5B
    // Broiler-Human:        PENDING
    private void PositionCall(CallExpression call) =>
        Position(
            JsTreeFacts.Unwrap(call.Callee) is MemberExpression { Object: not SuperExpression, Property: not PrivateIdentifier } member && JsTreeFacts.NameSpan(member) is { Line: > 0 } name
                ? name
                : JsTreeFacts.At(call));

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=FFE885
    // Broiler-Human:        PENDING
    private void Position(SliceSourceSpan span)
    {
        if (buffer.LastLine == span.Line && buffer.LastColumn == span.Column)
        {
            return;
        }

        buffer.LastLine = span.Line;
        buffer.LastColumn = span.Column;

        buffer.Positions.Add(
            ((uint)buffer.Code.Count, (uint)System.Math.Max(1, span.Line), (uint)System.Math.Max(1, span.Column)));
    }

    /// <summary>
    /// A Number constant, interned by its exact bits, as <c>SliceProgramBuilder.Number</c> interns it.
    /// </summary>
    /// <remarks>
    /// The key was the platform's <c>"R"</c> text of the value, which does not read back as the same
    /// double for every value: <c>2**-25</c> and the double below it both render
    /// <c>2.980232238769531E-08</c>, so a program holding both literals got one constant for the two
    /// and <c>2.9802322387695312e-8 === 2.980232238769531e-8</c> answered <c>true</c> (found by
    /// milestone SJL-3.7's search for the number area's surviving duplicates).
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=BE884C
    // Broiler-Human:        PENDING
    private ushort NumberConstant(double value)
    {
        var key = "n" + System.BitConverter.DoubleToInt64Bits(value).ToString(
            "X16", System.Globalization.CultureInfo.InvariantCulture);
        return Intern(key, JsArtifactWriter.NumberConstant(value));
    }

    /// <summary>
    /// A BigInt constant: its canonical encoding, interned by its decimal spelling so that
    /// <c>0x10n</c> and <c>16n</c> share one entry.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=0147F8
    // Broiler-Human:        PENDING
    private ushort BigIntConstant(System.Numerics.BigInteger value)
    {
        var key = "b" + value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var magnitude = System.Numerics.BigInteger.Abs(value).ToByteArray(isUnsigned: true, isBigEndian: false);

        // ZERO IS THE EMPTY MAGNITUDE, which is the one spelling the verifier admits for it; the
        // runtime's own encoding of zero is one zero byte.
        if (value.IsZero)
        {
            magnitude = [];
        }

        return Intern(key, JsArtifactWriter.BigIntConstant(value.Sign < 0, magnitude));
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=82BF59
    // Broiler-Human:        PENDING
    private ushort StringConstant(string value) =>
        Intern("s" + value, JsArtifactWriter.StringConstant(value));

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=64AB04
    // Broiler-Human:        PENDING
    private ushort InternedName(string value) =>
        Intern("i" + value, JsArtifactWriter.InternedNameConstant(value));

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=A9AA1D
    // Broiler-Human:        PENDING
    private ushort Intern(string key, byte[] encoded)
    {
        if (constantIndex.TryGetValue(key, out var found))
        {
            return found;
        }

        if (constants.Count >= 65535)
        {
            // THE REFUSAL NAMES THE CEILING AND WHERE IT WAS MET, once. The pool is one per
            // artifact and an index is two bytes, so the ceiling is a property of the format and
            // not of the program; the position is the construct being compiled when the first
            // constant past it was asked for. Until 2026-09-29 this said only "the constant pool
            // is full", at 0:0, on every constant past the ceiling.
            if (!constantPoolFull)
            {
                constantPoolFull = true;
                Refuse(
                    new SliceSourceSpan(System.Math.Max(0, buffer.LastLine), System.Math.Max(0, buffer.LastColumn)),
                    SliceSourceDiagnosticCode.TooManyConstants,
                    "the constant pool is full: an artifact of this format holds at most 65,535 distinct " +
                    "constants - numbers, strings, BigInts and names together - and this one needs more");
            }

            return 0;
        }

        var index = (ushort)constants.Count;
        constants.Add(encoded);
        constantIndex[key] = index;
        return index;
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=8A5C9D
    // Broiler-Human:        PENDING
    private static JsOpcode BinaryOpcode(SliceTokenKind kind) => kind switch
    {
        SliceTokenKind.Plus => JsOpcode.Add,
        SliceTokenKind.Minus => JsOpcode.Subtract,
        SliceTokenKind.Star => JsOpcode.Multiply,
        SliceTokenKind.Slash => JsOpcode.Divide,
        SliceTokenKind.Percent => JsOpcode.Remainder,
        SliceTokenKind.StarStar => JsOpcode.Exponent,
        SliceTokenKind.LessThan => JsOpcode.LessThan,
        SliceTokenKind.LessThanEquals => JsOpcode.LessThanOrEqual,
        SliceTokenKind.GreaterThan => JsOpcode.GreaterThan,
        SliceTokenKind.GreaterThanEquals => JsOpcode.GreaterThanOrEqual,
        SliceTokenKind.EqualsEqualsEquals => JsOpcode.StrictEquals,
        SliceTokenKind.BangEqualsEquals => JsOpcode.StrictNotEquals,
        SliceTokenKind.EqualsEquals => JsOpcode.LooseEquals,
        SliceTokenKind.BangEquals => JsOpcode.LooseNotEquals,
        SliceTokenKind.Bar => JsOpcode.BitwiseOr,
        SliceTokenKind.Ampersand => JsOpcode.BitwiseAnd,
        SliceTokenKind.Caret => JsOpcode.BitwiseXor,
        SliceTokenKind.LessThanLessThan => JsOpcode.ShiftLeft,
        SliceTokenKind.GreaterThanGreaterThan => JsOpcode.ShiftRight,
        SliceTokenKind.GreaterThanGreaterThanGreaterThan => JsOpcode.ShiftRightUnsigned,
        SliceTokenKind.Instanceof => JsOpcode.InstanceOf,
        SliceTokenKind.In => JsOpcode.In,
        _ => JsOpcode.Add,
    };

    /// <summary>
    /// The failure the lowering raises where it meets a language early error, which the binder pass
    /// refuses before any of a unit is lowered.
    /// </summary>
    /// <remarks>
    /// <b>It is never the source's</b> (SJL-12.6 item 2, JSD-0080 decision D10). A unit with an early
    /// error is refused by its binder and never reaches the lowering, so meeting one here means the
    /// binder admitted what it refuses - a defect of this assembly. The lowering says so, naming the
    /// place, rather than refusing the source a second time in a second stage or emitting bytes for
    /// a program the language rejects.
    /// <para>
    /// <i>(Added 2026-11-09, at SJL-13.3's step 1, JSD-0083 decision D20.)</i> <b>Where the rule is a
    /// row the stage table assigns <c>syntax</c>, the front end that refuses it is the shared syntax
    /// library</b>, before the binder runs, and the binder's copy of the check is deleted: a
    /// <c>return</c> outside a function or in a static block, <c>await</c> outside an async unit, the
    /// deletion of a private element, an update or assignment target that is not a reference, a
    /// declaration's pattern leaf that is not a name, <c>new.target</c> and <c>import.meta</c> outside
    /// their contexts, a destructuring declaration or a <c>const</c> with no initialiser, a
    /// <c>using</c> declaration outside a list that disposes it, a <c>{ a = 1 }</c> entry outside a
    /// pattern, and a name both imported and declared. Each assertion of those rules stays here as the
    /// lowering's guard that the front end admitted the construct; its text still names the binder,
    /// which is the stage the lowering cannot see past.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=F3944D
    // Broiler-Falsified-If: the lowering refuses a source with a language early error rather than failing, or lowers past one
    // Broiler-Human:        PENDING
    private static System.InvalidOperationException BinderAdmitted(SliceSourceSpan span, string what) =>
        new("the binder admitted " + what + " at " + JsTreeFacts.Where(span) +
            ", which its early errors refuse, and the lowering cannot lower it");

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=1B7878
    // Broiler-Human:        PENDING
    private void Refuse(SliceSourceSpan span, SliceSourceDiagnosticCode code, string message)
    {
        if (diagnostics.Count >= SliceSourceDiagnostic.MaximumPerStage)
        {
            return;
        }

        diagnostics.Add(new SliceSourceDiagnostic(code, message, span.Line, span.Column));
    }
}
