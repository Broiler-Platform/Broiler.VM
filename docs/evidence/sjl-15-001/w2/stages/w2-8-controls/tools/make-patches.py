#!/usr/bin/env python3
# make-patches.py: writes W2-8's drafted control patches as unified diffs against the after tree as
# /home/user/vm-w2 holds it (d48bc72b, tree 12cb6cfa = the after commit 4e86bdb4's tree). Reads the two
# originals; writes nothing outside OUT. Each edit is anchored on text that must occur exactly once.
# DRAFT of 2026-12-07 (W2-8 controls drafting stage, paper only): not applied, not compiled.
import difflib
import pathlib
import sys

ROOT = pathlib.Path("/home/user/vm-w2")
OUT = pathlib.Path(sys.argv[1])
SEM = "src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs"


def once(text, old, new, what):
    count = text.count(old)
    if count != 1:
        raise SystemExit(f"{what}: anchor occurs {count} times, not once")
    return text.replace(old, new)


def diff(path, before, after, out):
    lines = difflib.unified_diff(
        before.splitlines(keepends=True), after.splitlines(keepends=True),
        fromfile="/dev/null" if before == "" else f"a/{path}", tofile=f"b/{path}")
    text = "".join(lines)
    if not text.endswith("\n"):
        raise SystemExit(f"{out}: a line without its newline")
    (OUT / out).write_text(text, encoding="utf-8", newline="\n")


original = (ROOT / SEM).read_text(encoding="utf-8")

# ---- K2 (R0:195; R16:180-183; PR-W2-4, PR-W2-17): the one allocation, unseeded shuffle -----------------
k2_old = """        return new SliceAllocation([.. table], seen, lexical);
    }
"""
k2_new = """        // CONTROL K2 OF BUNDLE sjl-15-001, PART C, WINDOW 2 (R0:195; R16:180-183; readings PR-W2-4 and PR-W2-17). A
        // scratch copy of the window-2 after commit only, never committed: the slots of this one allocation are permuted
        // by an unseeded shuffle (System.Random.Shared), so the lowering's slots (SlotOf) and the binding table
        // (Table, which SliceCompilation.Bindings answers) move together, and two compilations of one input may differ.
        var order = new int[table.Count];
        for (var at = 0; at < order.Length; at++)
        {
            order[at] = at;
        }

        System.Random.Shared.Shuffle(order);
        var shuffled = new (string Name, string Kind, int Slot)[table.Count];
        foreach (var (name, kind, slot) in table)
        {
            shuffled[order[slot]] = (name, kind, order[slot]);
        }

        foreach (var name in new System.Collections.Generic.List<string>(seen.Keys))
        {
            seen[name] = order[seen[name]];
        }

        foreach (var declaration in new System.Collections.Generic.List<Sem.Declaration>(lexical.Keys))
        {
            lexical[declaration] = order[lexical[declaration]];
        }

        return new SliceAllocation(shuffled, seen, lexical);
    }
"""
diff(SEM, original, once(original, k2_old, k2_new, "K2"), "k2.diff")

# ---- F, window-2 half (R0:236; answer 38b; PR-W2-18): the slice static semantics throws on a model fact ----
f_old = """    internal static System.Collections.Generic.IReadOnlyList<SliceSourceDiagnostic> Validate(
        ProgramNode tree,
        Sem.SemanticModel model,
        System.Collections.Generic.IReadOnlyList<Token> tokens) =>
        SliceModelSemantics.Validate(tree, model, tokens);
"""
f_new = """    internal static System.Collections.Generic.IReadOnlyList<SliceSourceDiagnostic> Validate(
        ProgramNode tree,
        Sem.SemanticModel model,
        System.Collections.Generic.IReadOnlyList<Token> tokens)
    {
        // CONTROL OF BUNDLE sjl-15-001, PART F, WINDOW 2 (R0:236; answer 38b; reading PR-W2-18). A scratch copy of the
        // window-2 after commit only, never committed: the slice static semantics throws on one model fact the slice
        // seeds reach, the unit's strictness as the model answers it (row FF1; every module-goal unit the library
        // accepts has it), as window 1's control threw on the same fact in the wide lowering.
        if (model.FactsOf(tree).IsStrict)
        {
            throw new System.InvalidOperationException(
                "control of part F (window 2): the slice static semantics throws on a unit the model answers strict");
        }

        return SliceModelSemantics.Validate(tree, model, tokens);
    }
"""
diff(SEM, original, once(original, f_old, f_new, "F"), "f-slice.diff")

# ---- D (R16:146-151; PR-W2-19): two new files, each in its own scratch copy ----------------------------
D1 = "src/Broiler.VM.Profile.JavaScript.Compiler/ControlI5SliceParser.cs"
D2 = "src/Broiler.VM.Profile.JavaScript.Compiler/ControlI5SliceIdentifierReference.cs"
if (ROOT / D1).exists() or (ROOT / D2).exists():
    raise SystemExit("a control file already exists in the after tree")
d1 = """// CONTROL OF BUNDLE sjl-15-001, PART D, WINDOW 2, THE FIRST COPY (R16:146-151; reading PR-W2-19). A scratch copy of
// the window-2 after commit only, never committed: the type SliceParser declared again, with one of its deleted
// members, Diagnostics (public at the window-2 base, SliceParser.cs; its line is confirmed at 2e41affb by W2-8's
// step 0). Rule I5 must refuse it.
namespace Broiler.VM.Profile.JavaScript.Compiler;

internal sealed class SliceParser
{
    internal System.Collections.Generic.IReadOnlyList<SliceSourceDiagnostic> Diagnostics => [];
}
"""
d2 = """// CONTROL OF BUNDLE sjl-15-001, PART D, WINDOW 2, THE SECOND COPY (R16:149-151; reading PR-W2-19). A scratch copy of
// the window-2 after commit only, never committed: the positional record SliceIdentifierReference declared again,
// with its parameters as the window-2 base declared them (SliceSyntax.cs; its base type SliceExpression is deleted with
// the tree, so it is declared here without one; its line is confirmed at 2e41affb by W2-8's step 0). Rule I5 must
// refuse it.
namespace Broiler.VM.Profile.JavaScript.Compiler;

internal sealed record SliceIdentifierReference(SliceSourceSpan Span, string Name);
"""
(OUT / "ControlI5SliceParser.cs").write_text(d1, encoding="utf-8", newline="\n")
(OUT / "ControlI5SliceIdentifierReference.cs").write_text(d2, encoding="utf-8", newline="\n")
diff(D1, "", d1, "d1-ControlI5SliceParser.diff")
diff(D2, "", d2, "d2-ControlI5SliceIdentifierReference.diff")
print("wrote k2.diff, f-slice.diff, d1-ControlI5SliceParser.diff, d2-ControlI5SliceIdentifierReference.diff and the two files")
