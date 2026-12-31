// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   22
// Annotated:        22/22
// Exempt:           0
// Human-reviewed:   0/22
// IP risk:          None
// Security risk:    High
// Criteria:         1/1
// Resource impact:  3/10 max
// Unverified:       22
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
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=3878BF
    // Broiler-Human:        PENDING
    private ushort NumberConstant(double value) =>
        Intern(new Constant(JsFormat.ConstantTag.Number, null, System.BitConverter.DoubleToInt64Bits(value)));

    /// <summary>
    /// A BigInt constant, interned by its value so that <c>0x10n</c> and <c>16n</c> share one entry.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=73FF21
    // Broiler-Human:        PENDING
    private ushort BigIntConstant(System.Numerics.BigInteger value) =>
        Intern(new Constant(JsFormat.ConstantTag.BigInt, value, 0));

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=0F6919
    // Broiler-Human:        PENDING
    private ushort StringConstant(string value) => Intern(new Constant(JsFormat.ConstantTag.String, value, 0));

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=5AEC14
    // Broiler-Human:        PENDING
    private ushort InternedName(string value) => Intern(new Constant(JsFormat.ConstantTag.InternedName, value, 0));

    /// <summary>What a constant is, which is what it is interned by: a text or a BigInt, or a number's bits.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=E7DAD2
    // Broiler-Human:        PENDING
    private readonly record struct Constant(JsFormat.ConstantTag Tag, object? What, long Bits)
    {
        /// <summary>The bytes the pool holds for it.</summary>
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=8D4EFC
        // Broiler-Human:        PENDING
        internal byte[] Encoded() => Tag switch
        {
            JsFormat.ConstantTag.Number => JsArtifactWriter.NumberConstant(System.BitConverter.Int64BitsToDouble(Bits)),
            JsFormat.ConstantTag.String => JsArtifactWriter.StringConstant((string)What!),
            JsFormat.ConstantTag.InternedName => JsArtifactWriter.InternedNameConstant((string)What!),
            _ => Encoded((System.Numerics.BigInteger)What!),
        };

        // ZERO IS THE EMPTY MAGNITUDE, which is the one spelling the verifier admits for it; the
        // runtime's own encoding of zero is one zero byte.
        // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=FF633A
        // Broiler-Human:        PENDING
        private static byte[] Encoded(System.Numerics.BigInteger value) =>
            JsArtifactWriter.BigIntConstant(
                value.Sign < 0,
                value.IsZero ? [] : System.Numerics.BigInteger.Abs(value).ToByteArray(isUnsigned: true, isBigEndian: false));
    }

    /// <summary>The index a constant has in the pool. It is encoded where it is new, and most of what is asked for is not.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=B701F6
    // Broiler-Human:        PENDING
    private ushort Intern(Constant key)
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
        constants.Add(key.Encoded());
        constantIndex.Add(key, index);
        return index;
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=C8FCC0
    // Broiler-Human:        PENDING
    private static JsOpcode BinaryOpcode(BinaryOperator op) => op switch
    {
        BinaryOperator.Add => JsOpcode.Add,
        BinaryOperator.Subtract => JsOpcode.Subtract,
        BinaryOperator.Multiply => JsOpcode.Multiply,
        BinaryOperator.Divide => JsOpcode.Divide,
        BinaryOperator.Remainder => JsOpcode.Remainder,
        BinaryOperator.Exponent => JsOpcode.Exponent,
        BinaryOperator.LessThan => JsOpcode.LessThan,
        BinaryOperator.LessThanOrEqual => JsOpcode.LessThanOrEqual,
        BinaryOperator.GreaterThan => JsOpcode.GreaterThan,
        BinaryOperator.GreaterThanOrEqual => JsOpcode.GreaterThanOrEqual,
        BinaryOperator.StrictEqual => JsOpcode.StrictEquals,
        BinaryOperator.StrictNotEqual => JsOpcode.StrictNotEquals,
        BinaryOperator.Equal => JsOpcode.LooseEquals,
        BinaryOperator.NotEqual => JsOpcode.LooseNotEquals,
        BinaryOperator.BitwiseOr => JsOpcode.BitwiseOr,
        BinaryOperator.BitwiseAnd => JsOpcode.BitwiseAnd,
        BinaryOperator.BitwiseXor => JsOpcode.BitwiseXor,
        BinaryOperator.LeftShift => JsOpcode.ShiftLeft,
        BinaryOperator.SignedRightShift => JsOpcode.ShiftRight,
        BinaryOperator.UnsignedRightShift => JsOpcode.ShiftRightUnsigned,
        BinaryOperator.Instanceof => JsOpcode.InstanceOf,
        BinaryOperator.In => JsOpcode.In,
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
