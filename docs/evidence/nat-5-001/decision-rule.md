<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# The rule NAT-5 decides by

**Written:** 2026-12-29, at stage NAT-5 of [the native execution roadmap](../../native-execution.roadmap.md), before a line of the
prototype it judges was written and before anything was timed or counted for it. **State:** nothing has been judged. NAT-0's
[rule](../nat-0-001/decision-rule.md) says that this stage commits one of its own; its way of running, its noise floor and its sixteen programs' files are taken over.

**What was already known** when this was written, so that a reader can discount it: the times of the native form and the bytecode form in
[bundle nat-3-001](../nat-3-001/README.md); how often each kind of instruction is a routine over Octane, in
[bundle nat-4-001](../nat-4-001/README.md); and that the owned-memory design is the one the roadmap recommends.

## What is decided between

| Name | What it is |
|---|---|
| **KEEP** | The state NAT-4 leaves: every property, captured variable, element and call is a routine |
| **OWNED** | Guest data in memory this component owns, with a collector of its own. A reference is a number and a generation, checked at every use |
| **PINNED** | Not in the roadmap's table. The engine's cells stay managed and the .NET collector keeps tracing them, but what an object, an array or a scope holds lies in pinned arrays whose address its cell carries. Emitted code reads and writes a number or a truth value there. It moves no reference, enters no function and allocates nothing: those stay routines |

OWNED is prototyped. PINNED is only counted: if it turns out to be enough, it owes a prototype and a rule of its own before it is built.

## The prototype

It is thrown away: it is retained as a patch in this bundle and enters no product file. It runs the program the ordinary command line compiled, and writes machine code for it
over blocks it owns. It has to carry what the finished form could not leave out, or its figures would flatter it:

- the generation of a reference checked at every use of it, in emitted code too;
- every instruction's fuel, the call depth and its limit, and the bytes allocated, all accounted for;
- a precise collector that marks and sweeps, that finds its roots in the frames, the globals and what managed code holds, and whose time is in every figure;
- strings, and library classes nobody has converted, reached through a table of handles, with the library's own compiled functions called as they are today;
- a **stress mode**, which collects at every allocation and overwrites what it frees.

What it may leave out, named here: `throw`, suspension, `eval`, modules and every other instruction no program below runs, each of which ends it by name.

## The programs

| Group | Programs |
|---|---|
| **Data** | `property-loop`, `closure-loop`, `call-loop`, `array-loop`, `fib` of `src/tests/forms/wide/`; `call-flat`, `call-recursive` of `src/tests/forms/` |
| **Allocation** | `object-churn`, `tree-churn`, `closure-churn`, `live-heap` of [`programs/`](programs/) |
| **Boundary** | `string-loop` of `src/tests/forms/wide/`; `map-objects`, `map-callback` of [`programs/`](programs/) |
| **Reported, judged by no clause** | `cycle-through-library` of [`programs/`](programs/): its time and its memory |

Programs whose instructions neither design changes - loops over numbers - are not among them. Those that throw and those that suspend are not, because the
prototype does neither.

## How it is run

Arm **K** is `--native` of the commit that adds this file. Arm **P** is the prototype built on that commit, **P-again** the same a second time. Each is the
command line published as Native AOT. Three warm-up repetitions and seven retained ones, the arms in the order K, P, P-again, on a machine with nothing else running, each timed run with a
`--check` run beside it. `Q` is the median over the seven of the one less the other, and `n` is `|Q(P) - Q(P-again)|`. Peak memory `M` is the median of the largest resident size a
timed run reported.

**The count.** A build that counts, retained as a patch and never timed, runs the fifteen pinned Octane benchmarks in the native form. For each entry to a routine it asks whether the
design would have had to leave emitted code there:

- **OWNED leaves nothing** for: a load, a store or an initialisation of a global or a captured variable that is bound; a read or a write of a property by name that the instruction's remembered layouts
  answer, on the object or a prototype, or that adds a property by a remembered change of layout; an array's `length`; a read or a write of an element by a whole number within the dense part of an array or
  within a typed array; a call or a construction of a guest function that needs neither an `arguments` object nor a rest parameter and does not suspend, and a return from one; the making of a plain
  object, an array or a closure, and of a scope; the copy of a reference between two cells.
- **PINNED leaves nothing** for the same loads, stores and reads of variables, properties, lengths and elements where the value moved is no reference, and for nothing else.

A program's **share** under a design is the entries it would have avoided over all entries of that program. The fifteen programs weigh the same.

## The clauses

```text
1. valid      P answers every program's expected output, also in the stress mode over programs/ and forms/ cut down in size;
              it completes at the smallest allowance K completes at and refuses at one less; and a planted fault, a root left
              out of the marking, is met by the stress mode
2. worth it   Q(P) <= 0.50 * Q(K) + n   for at least five of the seven data programs, and
              Q(P) <= 1.05 * Q(K) + n   for all seven
3. collector  Q(P) <= 1.05 * Q(K) + n   and   M(P) <= 2.00 * M(K)   for every one of the four allocation programs
4. boundary   Q(P) <= 1.25 * Q(K) + n   for every one of the three boundary programs
5. matters    the median over the fifteen of OWNED's share is at least 0.50
6. no cheaper the median over the fifteen of PINNED's share is less than 0.80 of the median of OWNED's
```

- **All six hold: OWNED.** The record adopts guest data in owned memory, and NAT-6 may start once the owner takes decision D5.
- **Clause 6 alone fails: PINNED.** The cheaper design avoids most of what the dearer one would. The record refuses OWNED and says that PINNED is to be prototyped.
- **Any of 2 to 5 fails: KEEP.** The record refuses the change and step B ends, unless the owner decides otherwise on the figures.
- **A failure of clause 1 judges nothing**: the prototype is repaired and everything is taken again whole.

**Why these numbers.** They are judgments and not derived. One half: the change costs two large stages, a collector and a rewrite of how the library stores what it keeps, and a smaller gain than
that would not be worth the risk that comes with it. One quarter at the boundary: a class nobody has converted yet may cost something, and not much. Twice the memory: fixed blocks that
never move waste some.

The prototype may be repaired and measured again; every run taken whole under this rule is retained, and what changed in between is said. The programs and the clauses are not changed. **The owner
takes decision D5**; this rule says what the measurement recommends.
