<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# JSD-0091 - Class code is strict in a sloppy unit: the class-code section

**Status:** Decided 2026-12-27 by the owner ("Merge both & build it"), on [the finding and its design](../../../../docs/evidence/class-code-strictness/README.md), option A. The implementation is in the tree.

**Date:** 2026-12-27.

**Owner:** the JavaScript profile owner. **Co-signer:** the core architecture owner, for the format. **Both roles are held by one person** (EX-30), and this record does not claim that anyone independent has
read it.

---

## 1. The question

ECMA-262 11.2.2 makes every part of a class strict mode code. A class's superclass expression and its computed keys are compiled into the unit around the class and took its strictness, which is one flag of the
unit. In a sloppy function a failing write or delete there was silent, a write to an undeclared name made a global, and a direct evaluation was sloppy.

## 2. The decision

1. **One optional section, kind 17, `ClassCode`.** Its rows are `(unit, start, end)`: a sloppy unit and the code offsets of a run of its code that is class code. The runs are in ascending order and do not
   overlap. **Its absence means that a unit's flag speaks for all of its code**, which is what every artifact written before it says.
2. **The strictness is a fact of the code and not a state of the execution.** The executor asks it of the instruction it runs, so a handler, a generator's resumption and every native form need nothing of
   their own.
3. **The compiler writes a row only where an instruction of the run reads the strictness**: a store to a global, a binding object, a property or an evaluation's name; a delete; and a direct `eval`. So
   `class A extends B { }` adds nothing, and its artifact is byte for byte the one it was.
4. **A direct `eval` in class code is a strict caller's.** Its site row carries the strict flag, and the verifier holds the flag to the strictness at the site, where it held it to the unit's.
5. **One code covers every structural refusal: `1634 MalformedClassCode`**, at registry revision 20.
6. **The format version stays 2**, as it did for sections 13 to 16. A build that does not know the kind refuses the artifact by name (`1101 UnknownSectionKind`).

## 3. What was refused

- **Two instructions that switch strictness on and off.** It would be execution state, which every handler, resumption and native form would have to restore.
- **A hidden strict function around each expression.** `yield` and `await` in it would stop working, and an evaluation's `var` would land in the wrong scope.
- **Leaving it.** Guest errors would stay silent.

## 4. What does not move

A strict unit, a module, and a method, field initialiser or static block, each a unit of its own that was strict already. `NewArguments` and the tail-call rule still read the unit's flag: neither can stand in
class code.

## 5. Evidence

[`class-code-strictness`](../../../../docs/evidence/class-code-strictness/README.md) holds the probes with each engine's answers, and what the build was checked with. The retained corpus gains nine entries, six
of them refused.
