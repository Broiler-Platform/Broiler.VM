// CONTROL OF BUNDLE sjl-15-001, PART D, WINDOW 2, THE FIRST COPY (R16:146-151; reading PR-W2-19). A scratch copy of
// the window-2 after commit only, never committed: the type SliceParser declared again, with one of its deleted
// members, Diagnostics (public at the window-2 base, SliceParser.cs; its line is confirmed at 2e41affb by W2-8's
// step 0). Rule I5 must refuse it.
namespace Broiler.VM.Profile.JavaScript.Compiler;

internal sealed class SliceParser
{
    internal System.Collections.Generic.IReadOnlyList<SliceSourceDiagnostic> Diagnostics => [];
}
