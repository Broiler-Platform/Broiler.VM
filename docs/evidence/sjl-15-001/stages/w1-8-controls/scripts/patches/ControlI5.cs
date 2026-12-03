// CONTROL OF BUNDLE sjl-15-001 PART D, RULE I5 (a scratch copy of the window-1 after commit, never merged): the type
// JsBinder declared again, with one of its deleted members, AdmitsAnnexB, as the rule's revision of 2026-11-16 (item 6)
// reads the control.
using Broiler.ECMAScript.Syntax;

namespace Broiler.VM.Profile.JavaScript.Compiler;

internal sealed class JsBinder
{
    internal bool AdmitsAnnexB(FunctionDeclaration declaration) => declaration is null;
}
