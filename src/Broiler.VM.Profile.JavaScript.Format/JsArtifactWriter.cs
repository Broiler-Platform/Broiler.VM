// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   43
// Annotated:        43/43
// Exempt:           0
// Human-reviewed:   0/43
// IP risk:          None
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       43
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.JavaScript.Format;

/// <summary>One code unit's row in the functions section.</summary>
/// <param name="NameConstant">
/// One more than the constant index of the unit's name, or zero when it is anonymous. The bias is
/// what lets zero mean "no name" without reserving a constant slot for it.
/// </param>
/// <param name="ParameterCount">How many declared parameters the unit has.</param>
/// <param name="ScopeSlots">How many slots the unit's own environment record holds.</param>
/// <param name="MaxOperandStack">The operand-stack height the unit declares it never exceeds.</param>
/// <param name="CodeOffset">Where the unit's code starts in the code section.</param>
/// <param name="CodeLength">How many bytes of code the unit has.</param>
/// <param name="Flags">The unit's flag bits.</param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=2B4ACB
// Broiler-Human:        PENDING
public readonly record struct JsFunctionRow(
    uint NameConstant,
    uint ParameterCount,
    uint ScopeSlots,
    uint MaxOperandStack,
    uint CodeOffset,
    uint CodeLength,
    uint Flags);

/// <summary>One exception region.</summary>
/// <param name="FunctionIndex">The code unit the region belongs to.</param>
/// <param name="TryStart">The first code offset the region covers.</param>
/// <param name="TryEnd">The first code offset after the region.</param>
/// <param name="HandlerOffset">Where control goes when the region catches.</param>
/// <param name="ScopeDepth">
/// How many environments deep the handler runs. Control unwinds to exactly this depth before the
/// handler is entered, so a <c>throw</c> from inside a block does not leave that block's scope on
/// the chain.
/// </param>
/// <param name="StackHeight">
/// The operand-stack height the handler is entered at, before the thrown value is pushed. The
/// executor truncates the stack to this and pushes one value, so a throw from the middle of an
/// expression cannot leave a partial expression behind.
/// </param>
/// <param name="Kind">Whether the handler catches or rethrows.</param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=9A947E
// Broiler-Human:        PENDING
public readonly record struct JsExceptionRegionRow(
    uint FunctionIndex,
    uint TryStart,
    uint TryEnd,
    uint HandlerOffset,
    uint ScopeDepth,
    uint StackHeight,
    JsFormat.HandlerKind Kind);

/// <summary>One import entry: what a module binds one of its own names to.</summary>
/// <param name="RequestIndex">Which of the module's requested modules the binding comes from.</param>
/// <param name="NameConstant">
/// The constant holding the EXPORTED name being imported. It is unread and must be zero when
/// <paramref name="Kind"/> is a namespace import, because a namespace import names no export.
/// </param>
/// <param name="Kind">Whether one export is bound, or the requested module's namespace object.</param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=9C945D
// Broiler-Human:        PENDING
public readonly record struct JsImportEntryRow(
    uint RequestIndex, uint NameConstant, JsFormat.ImportKind Kind);

/// <summary>One local export entry: a name this module exports out of a slot of its own.</summary>
/// <param name="NameConstant">The constant holding the exported name.</param>
/// <param name="Slot">
/// The slot of the module's own environment the name reads through. It is a SLOT and not a value,
/// which is what makes an export live: a later write by this module is seen by every importer.
/// </param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=C4B691
// Broiler-Human:        PENDING
public readonly record struct JsLocalExportRow(uint NameConstant, uint Slot);

/// <summary>
/// One indirect export entry: a name this module exports out of a module it requested.
/// </summary>
/// <param name="NameConstant">The constant holding the name this module exports it under.</param>
/// <param name="RequestIndex">Which requested module supplies it.</param>
/// <param name="ImportNameConstant">
/// The constant holding the name it is exported under THERE, which need not be the same name. Zero
/// and unread when <paramref name="Kind"/> is a namespace re-export.
/// </param>
/// <param name="Kind">Whether one export is re-exported, or the whole namespace object.</param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=AF3F6B
// Broiler-Human:        PENDING
public readonly record struct JsIndirectExportRow(
    uint NameConstant, uint RequestIndex, uint ImportNameConstant, JsFormat.ImportKind Kind);

/// <summary>One module record, as the artifact declares it.</summary>
/// <param name="KeyConstant">
/// The constant holding this module's resolved key. It is the composition's canonical name for the
/// module and is what a request is matched against; this format has no opinion about its shape.
/// </param>
/// <param name="UnitIndex">The code unit that is this module's body.</param>
/// <param name="InitialiserUnitIndex">
/// The code unit that initialises this module's environment. It runs for EVERY module of a graph
/// before ANY module's body does, which is what makes a function of a cyclic dependency callable
/// from a module that runs first.
/// </param>
/// <param name="RequestSpecifierConstants">
/// The specifiers this module names, in source order, exactly as the source wrote them. They are
/// carried so a running host can be asked whether it resolves them the way this artifact says.
/// </param>
/// <param name="RequestKeyConstants">
/// The keys of the modules this one requests, parallel to the specifiers. A request is a KEY and
/// not an index, so a producer cannot make a request point at a module by accident of table order.
/// </param>
/// <param name="Imports">This module's import entries, in source order.</param>
/// <param name="LocalExports">This module's local export entries.</param>
/// <param name="IndirectExports">This module's indirect export entries.</param>
/// <param name="StarExportRequests">
/// The requests this module re-exports every name of: one entry per <c>export * from</c>.
/// </param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=7CA6C6
// Broiler-Human:        PENDING
public sealed record JsModuleRow(
    uint KeyConstant,
    uint UnitIndex,
    uint InitialiserUnitIndex,
    uint[] RequestSpecifierConstants,
    uint[] RequestKeyConstants,
    JsImportEntryRow[] Imports,
    JsLocalExportRow[] LocalExports,
    JsIndirectExportRow[] IndirectExports,
    uint[] StarExportRequests);

/// <summary>Where one code unit's emitted machine code starts in the emitted-code section.</summary>
/// <param name="FunctionIndex">The code unit these bytes are the emitted form of.</param>
/// <param name="Offset">
/// Where the unit's emitted code starts, counted from the first byte AFTER the emitted-code
/// section's own four header fields. It is relative to the blob and not to the section, so a
/// reader that has copied the blob out into a mapping does not have to remember to subtract
/// sixteen.
/// </param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=874575
// Broiler-Human:        PENDING
public readonly record struct JsNativeSymbolRow(uint FunctionIndex, uint Offset);

/// <summary>One name a row of the eval scope map binds.</summary>
/// <param name="NameConstant">The interned-name constant spelling the name.</param>
/// <param name="Slot">
/// The slot of the record the row describes. It is not bounded here: the record may belong to a
/// closure outside the unit, so the executor bounds it where it is used, exactly as it bounds a
/// <see cref="JsOpcode.LoadScoped"/>.
/// </param>
/// <param name="Flags">
/// <see cref="JsFormat.EvalBindingImmutable"/>, that bit with
/// <see cref="JsFormat.EvalBindingFunctionName"/>, or nothing; no other combination is defined.
/// </param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=BDB51E
// Broiler-Human:        PENDING
public readonly record struct JsEvalNameRow(uint NameConstant, uint Slot, byte Flags);

/// <summary>One compile-time scope a direct-<c>eval</c> site can see (JSD-0026 section 4).</summary>
/// <param name="Kind">What kind of record the scope is at run time.</param>
/// <param name="Parent">
/// The enclosing scope's row index plus one, or zero for a root. A parent is always an EARLIER row,
/// which is what makes every chain finite without a cycle check.
/// </param>
/// <param name="Names">The names the scope binds; empty for a <c>with</c> row.</param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=E2C6FF
// Broiler-Human:        PENDING
public sealed record JsEvalScopeRow(JsFormat.EvalScopeKind Kind, uint Parent, JsEvalNameRow[] Names);

/// <summary>One direct-<c>eval</c> call site and the scope it sees.</summary>
/// <param name="FunctionIndex">The code unit the site is in.</param>
/// <param name="Offset">The code-section offset of its <see cref="JsOpcode.CallEval"/> or <see cref="JsOpcode.CallEvalSpread"/>.</param>
/// <param name="Scope">The row of the innermost scope the site sees.</param>
/// <param name="Depth">
/// How many rows of that chain lie inside the unit, before its own root row - which is the scope
/// depth the verifier's abstract pass computes at the offset.
/// </param>
/// <param name="Flags">What an evaluation from this site is compiled under.</param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=ECBDB7
// Broiler-Human:        PENDING
public readonly record struct JsEvalSiteRow(
    uint FunctionIndex, uint Offset, uint Scope, uint Depth, JsFormat.EvalRequestFlags Flags);

/// <summary>What one evaluated program declares, and whether this build runs it.</summary>
/// <param name="FunctionIndex">The unit flagged <see cref="JsFormat.FunctionFlags.EvalCode"/> the row belongs to.</param>
/// <param name="Flags">The request flags the program was compiled under, which the executor binds the answer to.</param>
/// <param name="Refusal">Why the program is refused before it runs, or <see cref="JsFormat.EvalRefusal.None"/>.</param>
/// <param name="VarNameConstants">
/// The <c>var</c> names a sloppy program introduces into its caller's variable environment, in
/// source order and without the names <paramref name="FunctionNameConstants"/> lists - the
/// specification's <c>declaredVarNames</c>. Empty for a strict program, whose declarations are
/// slots of its own record.
/// </param>
/// <param name="LexicalNameConstants">The program's top-level lexical declarations.</param>
/// <param name="FunctionNameConstants">
/// The top-level function declarations a sloppy program introduces, in the order the executor
/// initialises them - the specification's <c>declaredFunctionNames</c>, one per name, the last
/// declaration of a name winning. Empty for a strict program (JSeal V15).
/// </param>
/// <param name="AnnexBNameConstants">
/// The names of the block-level function declarations Annex B may hoist into the caller's variable
/// environment - those a <c>var</c> of the same name would not make an early error - one per name,
/// whether or not the name is also a <c>var</c> or a top-level function. Whether each is hoisted is
/// decided per evaluation, against the caller's bindings. Empty for a strict program (JSeal V15).
/// </param>
/// <param name="PrivateNameConstants">
/// The private names the program uses and does not declare - each spelled as the slot a class keeps
/// it under, <c>#</c> followed by the name's own <c>#</c>-prefixed spelling - which must each be
/// declared by a class enclosing the call, or the evaluation is the <c>SyntaxError</c>
/// <c>AllPrivateIdentifiersValid</c> makes it, before anything is instantiated (JSeal V15-finish).
/// </param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=E5E4C5
// Broiler-Human:        PENDING
public sealed record JsEvalDeclarationRow(
    uint FunctionIndex,
    JsFormat.EvalRequestFlags Flags,
    JsFormat.EvalRefusal Refusal,
    uint[] VarNameConstants,
    uint[] LexicalNameConstants,
    uint[] FunctionNameConstants,
    uint[] AnnexBNameConstants,
    uint[] PrivateNameConstants);

/// <summary>What one script body declares at the global scope (JSeal V15-host).</summary>
/// <param name="FunctionIndex">The program-body unit the row belongs to.</param>
/// <param name="LexicalNameConstants">Its top-level <c>let</c>, <c>const</c> and <c>class</c> names.</param>
/// <param name="VarNameConstants">
/// Its <c>var</c> names, without the names <paramref name="FunctionNameConstants"/> lists - the
/// specification's <c>declaredVarNames</c>.
/// </param>
/// <param name="FunctionNameConstants">Its top-level function names, one per name.</param>
/// <param name="AnnexBNameConstants">
/// The block-level functions Annex B may hoist to the global object, one per name; empty for a
/// strict body.
/// </param>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=35A5C2
// Broiler-Human:        PENDING
public sealed record JsScriptDeclarationRow(
    uint FunctionIndex,
    uint[] LexicalNameConstants,
    uint[] VarNameConstants,
    uint[] FunctionNameConstants,
    uint[] AnnexBNameConstants);

/// <summary>
/// Writes the byte layout of a format-version-2 artifact.
/// </summary>
/// <remarks>
/// It is the only writer of these bytes and it is deliberately dumb: it declares what it is told
/// to declare, including a count that disagrees with the number of items that follow. That is what
/// makes it usable to write the malformed inputs the verifier is judged against - a writer that
/// could only produce valid artifacts could not produce a single negative control.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=5F1BA6
// Broiler-Human:        PENDING
public static class JsArtifactWriter
{
    /// <summary>Assembles a whole artifact from already-encoded section bodies.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=101A52
    // Broiler-Human:        PENDING
    public static byte[] Write(
        string manifestId,
        JavaScriptArtifactWriter.Section[] sections,
        uint formatVersion = JsFormat.FormatVersion,
        uint? declaredSectionCount = null) =>
        JavaScriptArtifactWriter.Write(
            manifestId, sections, formatVersion, magic: null, declaredSectionCount);

    /// <summary>Encodes the limits section body.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=1CEC64
    // Broiler-Human:        PENDING
    public static byte[] Limits(
        uint maxOperandStack, uint maxScopeSlots, uint maxFunctions, uint maxConstants)
    {
        var buffer = new System.Collections.Generic.List<byte>();
        JavaScriptArtifactWriter.WriteVarUInt(buffer, maxOperandStack);
        JavaScriptArtifactWriter.WriteVarUInt(buffer, maxScopeSlots);
        JavaScriptArtifactWriter.WriteVarUInt(buffer, maxFunctions);
        JavaScriptArtifactWriter.WriteVarUInt(buffer, maxConstants);
        return buffer.ToArray();
    }

    /// <summary>Encodes the constant-pool section body.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=D51064
    // Broiler-Human:        PENDING
    public static byte[] Constants(byte[][] entries, uint? declaredCount = null)
    {
        var buffer = new System.Collections.Generic.List<byte>();
        JavaScriptArtifactWriter.WriteVarUInt(buffer, declaredCount ?? (ulong)entries.Length);

        foreach (var entry in entries)
        {
            buffer.AddRange(entry);
        }

        return buffer.ToArray();
    }

    /// <summary>The <c>undefined</c> constant.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=A92EF7
    // Broiler-Human:        PENDING
    public static byte[] UndefinedConstant() => [(byte)JsFormat.ConstantTag.Undefined];

    /// <summary>The <c>null</c> constant.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=24BA3C
    // Broiler-Human:        PENDING
    public static byte[] NullConstant() => [(byte)JsFormat.ConstantTag.Null];

    /// <summary>A Boolean constant.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=C291A0
    // Broiler-Human:        PENDING
    public static byte[] BooleanConstant(bool value) =>
        [(byte)JsFormat.ConstantTag.Boolean, value ? (byte)1 : (byte)0];

    /// <summary>A Number constant.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=611868
    // Broiler-Human:        PENDING
    public static byte[] NumberConstant(double value)
    {
        var bytes = new byte[9];
        bytes[0] = (byte)JsFormat.ConstantTag.Number;
        System.Buffers.Binary.BinaryPrimitives.WriteDoubleLittleEndian(
            System.MemoryExtensions.AsSpan(bytes, 1), value);
        return bytes;
    }

    /// <summary>A BigInt constant: a sign and the magnitude's bytes, least significant first.</summary>
    /// <remarks>
    /// The bytes are written as given, canonical or not, for the reason <see cref="Surfaces"/>
    /// gives: an encoder that could only produce a valid artifact could not produce the negative
    /// controls the verifier has to be shown refusing.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=C160E9
    // Broiler-Human:        PENDING
    public static byte[] BigIntConstant(bool negative, byte[] magnitude)
    {
        System.ArgumentNullException.ThrowIfNull(magnitude);

        var buffer = new System.Collections.Generic.List<byte>(magnitude.Length + 7)
        {
            (byte)JsFormat.ConstantTag.BigInt,
            negative ? (byte)1 : (byte)0,
        };

        JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)magnitude.Length);
        buffer.AddRange(magnitude);
        return buffer.ToArray();
    }

    /// <summary>A String value constant.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=458BE1
    // Broiler-Human:        PENDING
    public static byte[] StringConstant(string value) =>
        Text(JsFormat.ConstantTag.String, value);

    /// <summary>An interned property-name constant.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=65C159
    // Broiler-Human:        PENDING
    public static byte[] InternedNameConstant(string name) =>
        Text(JsFormat.ConstantTag.InternedName, name);

    /// <summary>Encodes the entries section body: a name and the code unit it starts.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=805F19
    // Broiler-Human:        PENDING
    public static byte[] Entries((string Name, uint FunctionIndex)[] entries, uint? declaredCount = null)
    {
        var buffer = new System.Collections.Generic.List<byte>();
        JavaScriptArtifactWriter.WriteVarUInt(buffer, declaredCount ?? (ulong)entries.Length);

        foreach (var (name, function) in entries)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(name);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)bytes.Length);
            buffer.AddRange(bytes);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, function);
        }

        return buffer.ToArray();
    }

    /// <summary>Encodes the functions section body.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=BB9D6A
    // Broiler-Human:        PENDING
    public static byte[] Functions(JsFunctionRow[] rows, uint? declaredCount = null)
    {
        var buffer = new System.Collections.Generic.List<byte>();
        JavaScriptArtifactWriter.WriteVarUInt(buffer, declaredCount ?? (ulong)rows.Length);

        foreach (var row in rows)
        {
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.NameConstant);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.ParameterCount);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.ScopeSlots);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.MaxOperandStack);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.CodeOffset);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.CodeLength);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.Flags);
        }

        return buffer.ToArray();
    }

    /// <summary>Encodes the exception-region section body.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=7BBEFE
    // Broiler-Human:        PENDING
    public static byte[] ExceptionRegions(JsExceptionRegionRow[] rows, uint? declaredCount = null)
    {
        var buffer = new System.Collections.Generic.List<byte>();
        JavaScriptArtifactWriter.WriteVarUInt(buffer, declaredCount ?? (ulong)rows.Length);

        foreach (var row in rows)
        {
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.FunctionIndex);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.TryStart);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.TryEnd);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.HandlerOffset);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.ScopeDepth);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.StackHeight);
            buffer.Add((byte)row.Kind);
        }

        return buffer.ToArray();
    }

    /// <summary>Encodes the module-record section body.</summary>
    /// <remarks>
    /// <b>The section carries what the source DECLARED and not what it resolves to.</b> Which slot
    /// of which module an import ends up reading is the answer to a walk over star and indirect
    /// exports, and a producer that wrote its own answer here would be asking the verifier to trust
    /// a resolution it did not perform. So the entries stay in the shape the language states them
    /// in - a request is a key, an indirect export names a request and a name - and resolving them
    /// is the verifier's, executing nothing.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=00BAC9
    // Broiler-Human:        PENDING
    public static byte[] Modules(JsModuleRow[] rows, uint? declaredCount = null)
    {
        var buffer = new System.Collections.Generic.List<byte>();
        JavaScriptArtifactWriter.WriteVarUInt(buffer, declaredCount ?? (ulong)rows.Length);

        foreach (var row in rows)
        {
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.KeyConstant);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.UnitIndex);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.InitialiserUnitIndex);

            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)row.RequestKeyConstants.Length);

            for (var request = 0; request < row.RequestKeyConstants.Length; request++)
            {
                JavaScriptArtifactWriter.WriteVarUInt(buffer, row.RequestSpecifierConstants[request]);
                JavaScriptArtifactWriter.WriteVarUInt(buffer, row.RequestKeyConstants[request]);
            }

            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)row.Imports.Length);

            foreach (var entry in row.Imports)
            {
                JavaScriptArtifactWriter.WriteVarUInt(buffer, entry.RequestIndex);
                JavaScriptArtifactWriter.WriteVarUInt(buffer, entry.NameConstant);
                buffer.Add((byte)entry.Kind);
            }

            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)row.LocalExports.Length);

            foreach (var entry in row.LocalExports)
            {
                JavaScriptArtifactWriter.WriteVarUInt(buffer, entry.NameConstant);
                JavaScriptArtifactWriter.WriteVarUInt(buffer, entry.Slot);
            }

            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)row.IndirectExports.Length);

            foreach (var entry in row.IndirectExports)
            {
                JavaScriptArtifactWriter.WriteVarUInt(buffer, entry.NameConstant);
                JavaScriptArtifactWriter.WriteVarUInt(buffer, entry.RequestIndex);
                JavaScriptArtifactWriter.WriteVarUInt(buffer, entry.ImportNameConstant);
                buffer.Add((byte)entry.Kind);
            }

            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)row.StarExportRequests.Length);

            foreach (var request in row.StarExportRequests)
            {
                JavaScriptArtifactWriter.WriteVarUInt(buffer, request);
            }
        }

        return buffer.ToArray();
    }

    /// <summary>Encodes the eval scope map section body: shapes, sites, then declarations.</summary>
    /// <remarks>
    /// Every integer is a variable-length one and every table is count-prefixed, as the module
    /// section's are; a flags or kind field is one byte. A declaration row carries four name lists:
    /// its <c>var</c>s, its lexical declarations, and since JSeal V15 its top-level functions and its
    /// Annex B candidates. The three counts are written as told, so a
    /// malformed map can be written as easily as a sound one.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=8F098A
    // Broiler-Human:        PENDING
    public static byte[] EvalScopes(
        JsEvalScopeRow[] scopes, JsEvalSiteRow[] sites, JsEvalDeclarationRow[] declarations)
    {
        var buffer = new System.Collections.Generic.List<byte>();
        JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)scopes.Length);

        foreach (var scope in scopes)
        {
            buffer.Add((byte)scope.Kind);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, scope.Parent);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)scope.Names.Length);

            foreach (var name in scope.Names)
            {
                JavaScriptArtifactWriter.WriteVarUInt(buffer, name.NameConstant);
                JavaScriptArtifactWriter.WriteVarUInt(buffer, name.Slot);
                buffer.Add(name.Flags);
            }
        }

        JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)sites.Length);

        foreach (var site in sites)
        {
            JavaScriptArtifactWriter.WriteVarUInt(buffer, site.FunctionIndex);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, site.Offset);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, site.Scope);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, site.Depth);
            buffer.Add((byte)site.Flags);
        }

        JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)declarations.Length);

        foreach (var declaration in declarations)
        {
            JavaScriptArtifactWriter.WriteVarUInt(buffer, declaration.FunctionIndex);
            buffer.Add((byte)declaration.Flags);
            buffer.Add((byte)declaration.Refusal);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)declaration.VarNameConstants.Length);

            foreach (var name in declaration.VarNameConstants)
            {
                JavaScriptArtifactWriter.WriteVarUInt(buffer, name);
            }

            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)declaration.LexicalNameConstants.Length);

            foreach (var name in declaration.LexicalNameConstants)
            {
                JavaScriptArtifactWriter.WriteVarUInt(buffer, name);
            }

            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)declaration.FunctionNameConstants.Length);

            foreach (var name in declaration.FunctionNameConstants)
            {
                JavaScriptArtifactWriter.WriteVarUInt(buffer, name);
            }

            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)declaration.AnnexBNameConstants.Length);

            foreach (var name in declaration.AnnexBNameConstants)
            {
                JavaScriptArtifactWriter.WriteVarUInt(buffer, name);
            }

            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)declaration.PrivateNameConstants.Length);

            foreach (var name in declaration.PrivateNameConstants)
            {
                JavaScriptArtifactWriter.WriteVarUInt(buffer, name);
            }
        }

        return buffer.ToArray();
    }

    /// <summary>Encodes the script-declarations section body.</summary>
    /// <remarks>
    /// A count of rows, then per row the unit and four counted runs of name constants in the
    /// record's order - lexical, <c>var</c>, function, Annex B. Every figure is a variable-length
    /// integer, and the counts are written as told.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=3FE7A1
    // Broiler-Human:        PENDING
    public static byte[] ScriptDeclarations(JsScriptDeclarationRow[] rows)
    {
        var buffer = new System.Collections.Generic.List<byte>();
        JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)rows.Length);

        foreach (var row in rows)
        {
            JavaScriptArtifactWriter.WriteVarUInt(buffer, row.FunctionIndex);

            foreach (var names in (uint[][])[
                row.LexicalNameConstants,
                row.VarNameConstants,
                row.FunctionNameConstants,
                row.AnnexBNameConstants])
            {
                JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)names.Length);

                foreach (var name in names)
                {
                    JavaScriptArtifactWriter.WriteVarUInt(buffer, name);
                }
            }
        }

        return buffer.ToArray();
    }

    /// <summary>Encodes the script-referrers section body (JSeal I12-upstream).</summary>
    /// <remarks>
    /// A count of rows, then per row the script body's unit and the interned-name constant that
    /// spells its referrer. Every figure is a variable-length integer, and the count is written as
    /// told.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=1F9C91
    // Broiler-Human:        PENDING
    public static byte[] ScriptReferrers((uint FunctionIndex, uint ReferrerConstant)[] rows)
    {
        var buffer = new System.Collections.Generic.List<byte>();
        JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)rows.Length);

        foreach (var (function, referrer) in rows)
        {
            JavaScriptArtifactWriter.WriteVarUInt(buffer, function);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, referrer);
        }

        return buffer.ToArray();
    }

    /// <summary>Encodes the class-code section body (JSD-0091).</summary>
    /// <remarks>
    /// A count of rows, then per row the unit and the code offsets its run starts at and ends before.
    /// Every figure is a variable-length integer, and the count is written as told.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=63C889
    // Broiler-Human:        PENDING
    public static byte[] ClassCode((uint FunctionIndex, uint Start, uint End)[] rows)
    {
        var buffer = new System.Collections.Generic.List<byte>();
        JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)rows.Length);

        foreach (var (function, start, end) in rows)
        {
            JavaScriptArtifactWriter.WriteVarUInt(buffer, function);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, start);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, end);
        }

        return buffer.ToArray();
    }

    /// <summary>Encodes the source-text section body (JSD-0037).</summary>
    /// <remarks>
    /// A count of rows, then per row the unit, the String constant holding the source, and the
    /// span's offset and length in UTF-16 code units. Every figure is a variable-length integer.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=76F69C
    // Broiler-Human:        PENDING
    public static byte[] SourceText((uint FunctionIndex, uint TextConstant, uint Start, uint Length)[] rows)
    {
        var buffer = new System.Collections.Generic.List<byte>();
        JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)rows.Length);

        foreach (var (function, text, start, length) in rows)
        {
            JavaScriptArtifactWriter.WriteVarUInt(buffer, function);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, text);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, start);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, length);
        }

        return buffer.ToArray();
    }

    /// <summary>Encodes the emitted-code section body.</summary>
    /// <remarks>
    /// <para>
    /// <b>THE FOUR HEADER FIELDS ARE FIXED-WIDTH LITTLE-ENDIAN <c>u32</c>S AND EVERY OTHER SECTION
    /// OF THIS FORMAT USES A VARIABLE-LENGTH INTEGER.</b> The difference is deliberate and it is
    /// about who writes the bytes. Every other section is written once by a lowering that knows all
    /// of its own figures before it starts; this one is written by a backend that emits code and
    /// then knows how long it turned out to be, so the length is a field to be PATCHED rather than
    /// appended. A variable-length length cannot be patched without moving everything after it,
    /// which is how an encoder acquires a second pass and a second pass is where a length and its
    /// payload part company.
    /// </para>
    /// <para>
    /// <b>The declared byte length is written even though the section frame already carries a
    /// length, and the redundancy is the check.</b> The frame's length is the artifact's statement
    /// about the section; this one is the backend's statement about its own output, and a verifier
    /// that compares them catches a truncation that reframed cleanly. One length would have been
    /// one number nobody could disagree with.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=B2E43D
    // Broiler-Human:        PENDING
    /// <param name="architecture">
    /// The header's first field: an architecture, with the form byte <see cref="JsNativeCodeHeader.Pack"/>
    /// writes above it for a value-form section and zero there for every other.
    /// </param>
    /// <param name="backendSemanticVersion">The emitting backend's version.</param>
    /// <param name="codeAlignment">The alignment every unit's entry point is written at.</param>
    /// <param name="code">The emitted bytes.</param>
    /// <param name="declaredByteLength">The length to declare, when a check writes a wrong one.</param>
    public static byte[] NativeCode(
        uint architecture,
        uint backendSemanticVersion,
        uint codeAlignment,
        byte[] code,
        uint? declaredByteLength = null)
    {
        var body = new byte[16 + code.Length];
        var span = System.MemoryExtensions.AsSpan(body);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(span, architecture);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(span[4..], backendSemanticVersion);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(span[8..], codeAlignment);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(
            span[12..], declaredByteLength ?? (uint)code.Length);
        System.Array.Copy(code, 0, body, 16, code.Length);
        return body;
    }

    /// <summary>Encodes the emitted-code symbol section body.</summary>
    /// <remarks>
    /// <b>A symbol is a code unit and an offset and nothing else.</b> There is no length, because
    /// the runs tile the blob in ascending order and the next symbol's offset is this one's end;
    /// there is no name, because a code unit's name is already a constant the function row points
    /// at and a second copy is a second thing that can disagree.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=9FADE2
    // Broiler-Human:        PENDING
    public static byte[] NativeSymbols(JsNativeSymbolRow[] rows, uint? declaredCount = null)
    {
        var body = new byte[4 + (rows.Length * 8)];
        var span = System.MemoryExtensions.AsSpan(body);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(
            span, declaredCount ?? (uint)rows.Length);

        for (var index = 0; index < rows.Length; index++)
        {
            var at = 4 + (index * 8);
            System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(
                span[at..], rows[index].FunctionIndex);
            System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(
                span[(at + 4)..], rows[index].Offset);
        }

        return body;
    }

    /// <summary>Encodes the position-table section body.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=7B7840
    // Broiler-Human:        PENDING
    public static byte[] Positions((uint Offset, uint Line, uint Column)[] rows, uint? declaredCount = null) =>
        JavaScriptArtifactWriter.Positions(rows, declaredCount);

    /// <summary>Encodes the surfaces section body: one length-prefixed manifest identity each.</summary>
    /// <remarks>
    /// The identities are written as the caller ordered them and nothing here sorts or deduplicates
    /// them, for the reason the class remark gives: an encoder that could only produce a valid
    /// artifact could not produce a negative control, and a duplicate surface is one of the things
    /// the verifier has to be shown refusing.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=E66F6F
    // Broiler-Human:        PENDING
    public static byte[] Surfaces(string[] manifestIds, uint? declaredCount = null)
    {
        var buffer = new System.Collections.Generic.List<byte>();
        JavaScriptArtifactWriter.WriteVarUInt(buffer, declaredCount ?? (ulong)manifestIds.Length);

        foreach (var identity in manifestIds)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(identity);
            JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)bytes.Length);
            buffer.AddRange(bytes);
        }

        return buffer.ToArray();
    }

    /// <summary>Appends one instruction with no operand.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=CBED9A
    // Broiler-Human:        PENDING
    public static void Emit(System.Collections.Generic.List<byte> code, JsOpcode opcode) =>
        code.Add((byte)opcode);

    /// <summary>Appends one instruction carrying a <c>u8</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=897227
    // Broiler-Human:        PENDING
    public static void Emit(System.Collections.Generic.List<byte> code, JsOpcode opcode, byte operand)
    {
        code.Add((byte)opcode);
        code.Add(operand);
    }

    /// <summary>Appends one instruction carrying a <c>u16</c>, little-endian.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=5121CC
    // Broiler-Human:        PENDING
    public static void Emit(System.Collections.Generic.List<byte> code, JsOpcode opcode, ushort operand)
    {
        code.Add((byte)opcode);
        code.Add((byte)(operand & 0xFF));
        code.Add((byte)(operand >> 8));
    }

    /// <summary>Appends one instruction carrying a <c>u8</c> then a <c>u16</c>.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=28A630
    // Broiler-Human:        PENDING
    public static void Emit(
        System.Collections.Generic.List<byte> code, JsOpcode opcode, byte first, ushort second)
    {
        code.Add((byte)opcode);
        code.Add(first);
        code.Add((byte)(second & 0xFF));
        code.Add((byte)(second >> 8));
    }

    /// <summary>
    /// Appends one branch carrying an absolute <c>u32</c> code offset, and answers where the
    /// operand was written so a forward branch can be patched once its target is known.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=CA9C07
    // Broiler-Human:        PENDING
    public static int EmitBranch(
        System.Collections.Generic.List<byte> code, JsOpcode opcode, uint target = 0)
    {
        code.Add((byte)opcode);
        var at = code.Count;

        for (var shift = 0; shift < 32; shift += 8)
        {
            code.Add((byte)((target >> shift) & 0xFF));
        }

        return at;
    }

    /// <summary>Overwrites a target written earlier by <see cref="EmitBranch"/>.</summary>
    /// <remarks>
    /// The operand is the ABSOLUTE offset of the target instruction within the code section, which
    /// is the convention the verifier and the executor both read it under. Version 1 wrote a
    /// displacement; sharing one code section between many code units makes an absolute offset the
    /// only form a verifier can check against the containing unit's declared range without first
    /// working out which unit the branch came from.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=8E9EF7
    // Broiler-Human:        PENDING
    public static void PatchBranch(System.Collections.Generic.List<byte> code, int at, uint target)
    {
        for (var shift = 0; shift < 32; shift += 8)
        {
            code[at + (shift / 8)] = (byte)((target >> shift) & 0xFF);
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=9D6476
    // Broiler-Human:        PENDING
    private static byte[] Text(JsFormat.ConstantTag tag, string value)
    {
        // WTF-8 AND NOT THE PLATFORM'S UTF-8, for the reason `JsFormat.EncodeText` states: a
        // JavaScript String may hold an unpaired surrogate, no UTF-8 sequence encodes one, and the
        // platform's encoder answers a replacement character rather than saying so. Every
        // well-formed String encodes to exactly the bytes it did before.
        var bytes = JsFormat.EncodeText(value);
        var buffer = new System.Collections.Generic.List<byte>(bytes.Length + 5) { (byte)tag };
        JavaScriptArtifactWriter.WriteVarUInt(buffer, (ulong)bytes.Length);
        buffer.AddRange(bytes);
        return buffer.ToArray();
    }
}
