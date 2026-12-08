// CONTROL OF BUNDLE sjl-15-001, PART D, WINDOW 2, THE SECOND COPY (R16:149-151; reading PR-W2-19). A scratch copy of
// the window-2 after commit only, never committed: the positional record SliceIdentifierReference declared again,
// with its parameters as the window-2 base declared them (SliceSyntax.cs; its base type SliceExpression is deleted with
// the tree, so it is declared here without one; its line is confirmed at 2e41affb by W2-8's step 0). Rule I5 must
// refuse it.
namespace Broiler.VM.Profile.JavaScript.Compiler;

internal sealed record SliceIdentifierReference(SliceSourceSpan Span, string Name);
