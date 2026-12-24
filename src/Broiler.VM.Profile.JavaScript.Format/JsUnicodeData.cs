// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using Broiler.Unicode.Algorithms;

namespace Broiler.VM.Profile.JavaScript.Format;

/// <summary>
/// The Unicode 17.0.0 tables this assembly embeds, for the JavaScript family's other assemblies: the
/// property, case folding and string property tables the regular-expression library, the compiler and the runtime read
/// through the Unicode area's owner (JSD-0074).
/// </summary>
/// <remarks>
/// <para>
/// <b>Public because the readers are in other assemblies</b>, as <c>JsUnicodeLexical</c> was before
/// SJL-7.4: the compiler's tokenizer and the runtime's lexical checks read the same tables the
/// library reads, and this family opens its internals to nobody (rule A10). It names no type of the
/// owner's package, so the family's public surface carries none (rule I6): a table is asked for by
/// the number the owner's <c>UnicodeTable</c> gives it, and answered as constant bytes.
/// </para>
/// <para>
/// <b>The bytes are generated</b>: <c>JsUnicodeTables.g.cs</c>, which the owner's generator writes from
/// the files <c>src/tests/unicode/pins/unicode.pin</c> names and rule N22 holds byte for byte
/// (decision SJL-D-6 (c)). A table this assembly does not embed is answered empty.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=475712
// Broiler-Human:        PENDING
public static class JsUnicodeData
{
    /// <summary>The Unicode version of the tables, which rule I4 holds to the pin and the owner's.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=DD1BD0
    // Broiler-Human:        PENDING
    public const string UnicodeVersion = "17.0.0";

    /// <summary>
    /// The bytes of the table the owner's <c>UnicodeTable</c> numbers <paramref name="table"/>, or an
    /// empty span when this assembly does not embed it.
    /// </summary>
    /// <param name="table">The table's number in the owner's enumeration, which is never renumbered.</param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=D7C373
    // Broiler-Human:        PENDING
    public static ReadOnlySpan<byte> Table(int table) => JsUnicodeTableData.Get((UnicodeTable)table);
}
