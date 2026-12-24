// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   6
// Annotated:        6/6
// Exempt:           1
// Human-reviewed:   0/6
// IP risk:          Low
// Security risk:    High
// Criteria:         2/2
// Resource impact:  3/10 max
// Unverified:       6
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.ECMAScript.Syntax;
using Broiler.Regex;
using Broiler.Regex.Text;

namespace Broiler.VM.Profile.JavaScript.Compiler;

/// <summary>
/// The regular-expression validator this family supplies to the shared syntax library's request: the
/// checks the binder's <c>CheckRegExp</c> made, which leave the binder for the library's provider
/// (JSD-0083, decision D7; milestone SJL-13.3, step 1).
/// </summary>
/// <remarks>
/// <para>
/// <b>It checks in the binder's order</b>: a flag the language does not define, or one given twice;
/// <c>u</c> with <c>v</c>; and then the pattern, which <c>Broiler.Regex</c>, the library the runtime
/// matches with, validates under the literal's flags (JSD-0081, decision D18; SJL-11.4). The flags'
/// refusals keep this family's texts, and a pattern's has the library's.
/// </para>
/// <para>
/// <b>The library reports the refusal at the literal's span</b>, the span the binder reported it at,
/// under the row of the identifier this answers, EE0019's (IsValidRegularExpressionLiteral), whose
/// registry code is 2215. The text travels as the verdict's argument, so this family renders the text
/// the binder rendered (decision D11).
/// </para>
/// <para>
/// <b>Nothing here is mutable</b> (rule N12): the one instance holds no state, and the library keeps none
/// between calls.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=3; Fingerprint=CBE35E
// Broiler-Falsified-If: a literal the runtime compiles is refused, or one it refuses, or whose flags the language refuses, is admitted
// Broiler-Human:        PENDING
internal sealed class JsRegularExpressionValidator : IRegularExpressionValidator
{
    /// <summary>The message identifier of IsValidRegularExpressionLiteral's row, EE0019.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=009E70
    // Broiler-Human:        PENDING
    internal const string InvalidLiteral = "regexp.literal.invalid";

    /// <summary>The deepest nesting a literal's pattern may have: the runtime's limit (decision D7).</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D9AD49
    // Broiler-Human:        PENDING
    private const int NestingLimit = 512;

    /// <summary>The validator every request of this family names.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=0E4EE2
    // Broiler-Human:        PENDING
    internal static readonly JsRegularExpressionValidator Instance = new();

    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=F365CC
    // Broiler-Human:        PENDING
    private JsRegularExpressionValidator()
    {
    }

    /// <inheritdoc/>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=3; Fingerprint=449A80
    // Broiler-Falsified-If: the answer for a literal differs in outcome from the one the runtime's RegExp constructor gives its pattern and flags
    // Broiler-Human:        PENDING
    public RegularExpressionVerdict Validate(string pattern, string flags)
    {
        if (RegexFlagsText.Parse(flags, out var parsed, out var refusal) != RegexStatus.Success)
        {
            return Refused(
                "Invalid regular expression flags: " + flags +
                    (refusal.Code == RegexDiagnosticCode.UnicodeWithUnicodeSets ? " (u and v may not be combined)" : ""),
                inFlags: true);
        }

        // A pattern nested past the limit is refused as the runtime refuses it, with the library's text.
        if (BroilerRegex.Validate(
                pattern, parsed, JsCompilerUnicode.Tables, NestingLimit, out var diagnostic, out _) != RegexStatus.Success)
        {
            return Refused(diagnostic.Message, inFlags: false);
        }

        return RegularExpressionVerdict.Valid;
    }

    /// <summary>A refusal under EE0019's row, carrying this family's text as its argument.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=5EAB3A
    // Broiler-Human:        PENDING
    private static RegularExpressionVerdict Refused(string text, bool inFlags) =>
        RegularExpressionVerdict.Invalid(InvalidLiteral, text, 2215, 0, inFlags);
}
