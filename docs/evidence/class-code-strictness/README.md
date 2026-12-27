# Class code is not strict in Broiler.VM: the finding and the design of its correction

**Found 2026-12-27**, from Broiler.JS's row IC7. **The design waits for the owner. Nothing here is built.**

## The finding

ECMA-262 11.2.2 makes every part of a class strict mode code, whatever function it stands in. In a sloppy function, Broiler.VM runs two parts of a class as sloppy code: the expression after `extends`,
and every computed key. A method, a field initialiser and a static block are functions of their own and are strict.

So the errors strict mode adds do not happen there:

```js
var o = Object.freeze({ a: 1 });
class A extends (o.a = 2, Object) {}   // must throw a TypeError; nothing happens
class B { [undeclared = "m"]() {} }    // must throw a ReferenceError; creates a global variable
class C { [eval("var public = 1")]() {} } // must throw a SyntaxError; runs
```

[`probes.js`](probes.js) writes 18 expressions in 11 places; [`answers.tsv`](answers.tsv) has each engine's answers beside Node 22's.

| Engine | Answers that differ |
|---|---|
| Broiler.VM | 104 of 198: 13 of the expressions, in all eight places that are class code. The three control places are right |
| Broiler.JS `0.1.0-preview.11` | 20: the superclass expression alone |
| Broiler.JS, branch `claude/strict-class-heritage` | 0 |

Code that is already strict, and every module, is not affected.

**One case neither engine has right and the probes do not hold:** in Broiler.JS, a failing store beside a `yield` or an `await` in the same expression is still silent, since its scope cannot span a
suspension.

**The cause.** Strictness is one flag of a code unit (`FunctionFlags.Strict`), read once when the unit is entered (`JsEngine.Dispatch.cs`). The superclass expression and the keys are compiled into the
unit around the class, so they take its flag. The verifier also refuses an `eval` site whose strict flag is not its unit's (`JsVerifier.cs`).

## The options

| | What it does | For | Against |
|---|---|---|---|
| **A. Ranges** *(recommended)* | An optional artifact section lists, per unit, the code ranges that are class code. A strictness test asks the unit's flag, then, only in a unit that has ranges, whether the instruction lies in one | A fact of the code, not of the execution: exceptions, `yield`, `await` and the native form need nothing. An artifact without class code keeps its bytes | A new section kind, and a check in the verifier |
| B. Two instructions | One turns strictness on, one restores it | No new section | It is state: a `catch`, a generator's resumption and each native form have to restore it. More ways to be wrong |
| C. A hidden strict function | Each expression becomes an immediately called arrow | No format change | `yield` and `await` in the expression stop working, and an evaluated `var` lands in the wrong scope |
| D. Leave it | Record it as a known difference | Nothing to build | Guest errors stay silent |

## The recommended design, A

1. **Format.** Section kind 17, the next free one, `ClassCode`: rows of unit, start and end, sorted, not overlapping, inside a sloppy unit's code. It is optional, its absence means "none", as
   `EvalScopes` and `ScriptDeclarations` have it, and it is written only when there is a row. The format version stays 2. An older reader refuses the section by name (`UnknownSectionKind`), as it does
   any it does not know.
2. **Compiler.** `CompileClass` and `CompileClassElement` compile the superclass expression and the computed keys with `strict` set, and record the range. An `eval` site in one carries the strict flag.
3. **Verifier.** It checks the rows, and compares an `eval` site's flag with the strictness at its offset in place of the unit's.
4. **Engine.** The tests of `strict` in the dispatch loop, and the `eval` call, ask for the strictness at the instruction. In a unit without ranges that is today's local.
5. **What moves.** The artifact of a sloppy unit with a superclass or a computed key in it, and its fuel only where an expression now throws. Rule N10's API baseline gains the section's names.
6. **Evidence.** These probes as tests, in the bytecode and both native forms; the slice corpus byte for byte; test262's `class` directories per path; a decision record (JSD-0091) with its JSC entry;
   vectors for the shared corpus.

**Not measured:** the cost of the test in a loop, and what test262 says today.

## What the owner decides

Whether to build A, and with it the new section.
