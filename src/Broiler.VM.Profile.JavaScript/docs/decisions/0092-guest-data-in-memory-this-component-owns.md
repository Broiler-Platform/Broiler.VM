<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# JSD-0092 - Guest data in memory this component owns

**Status:** **Decided 2026-12-29 by the owner, as decision D5** of [the native execution roadmap](../../../../docs/native-execution.roadmap.md#7-decisions-the-owner-takes), on
[bundle `nat-5-001`](../../../../docs/evidence/nat-5-001/README.md), whose rule was committed before its prototype and whose verdict is `OWNED`. **Rows 1 and 2 of
[JSD-0011](0011-the-value-frame-and-call-abi.md) stand as they are until stage NAT-6 lands**, and then for every form but the native one. Nothing here is built yet; NAT-6 was started the same day.
*(Added 2026-12-29: scopes, functions and frames were built by NAT-6, [JSC-345](../roadmap.corrections.md#jsc-345), and ordinary objects and arrays by NAT-7,
[JSC-346](../roadmap.corrections.md#jsc-346).)*

**Date:** 2026-12-29.

**Owner:** the JavaScript profile owner. **Co-signers:** the core architecture owner, and the security owner, because rows 1 and 2 of JSD-0011 are what keeps a guest from ever reaching another value's memory. **All
three roles are held by one person** (EX-30), and this record does not claim that anyone independent has read it.

---

## 1. The question

After stage NAT-4 no instruction of a native run is dispatched, and every property, captured variable, element and call is a compiled routine. The reason is where the data is: in managed objects the .NET
collector may move at any moment, so that emitted code may not hold a reference to one (route MVP-3). Shall guest data move to where emitted code can read it?

## 2. What is proposed

1. **Guest objects, arrays, functions, scopes and frames lie in blocks this component owns**, which never move. A guest value is a word and a tag, and no managed reference is among them.
2. **A reference is a block's number and its generation**, and the generation is checked at every use, in emitted code as in managed code. A freed block's generation has moved on, so a stale reference stops
   the run and never reads what took its place.
3. **A collector of our own** marks and sweeps on the instance's own thread, only while emitted code stands at a call out of it. It is precise: every cell it reads is one that was written in that frame.
4. **What nobody has converted stays managed**: strings, and library objects, behind handles that carry a generation as well.
5. **A block is given to managed code as one object that stands for it**, the same one for as long as anything holds it.

It replaces rows 1 and 2 of JSD-0011 for the native form, and the sentence of row 2 that says what those rows bought - "Nothing to get wrong" - stops being true. **That is the price of this decision.** The
generation check, the stress mode and the precision of the marking are what is bought back with.

## 3. What the prototype found that the roadmap had not said

These bind stage NAT-6, whose text is amended with the first.

1. **A stand-in that keeps its block alive is not enough.** A guest object that holds a `Map` that holds the object is a circle through two heaps, and neither collector sees all of it. The first prototype
   never freed one. What freed them: a stand-in also holds, in managed memory, whatever its block reaches there, so that the .NET collector sees the whole way round and lets go of it; and **the .NET
   collector is asked to run** where many blocks have nothing but a stand-in left. The first without the second still grew without end.
2. **What a handle keeps alive has to count** towards the next collection. Counting blocks alone, the collector hardly ran while managed memory grew.
3. **An object others inherit from needs a layout of its own**, so that what an instruction remembers about a property found there is made void when that object changes, by one number compared.
4. **Emptying a frame's cells when it begins** is what makes the marking precise, and a frame that keeps its variables before its operands lets a caller write the arguments where they will be read.
5. **The machine code grows**, by about as much again as it already was or more. The native form's default for allocation is the hard maximum already, so NAT-6 has to say where that room comes from before
   it lands, and not leave it to NAT-9.

## 4. What was refused

- **Keeping what NAT-4 left.** It is correct, and simpler than anything here. The rule gave it every chance: it would have stood on any one of four failures.
- **Managed cells in pinned arrays, their address in the cell.** It needs no collector and gives up none of JSD-0011, and was added to the choice for that reason. Counted over the pinned benchmarks it avoids
  well under half of what owned memory does, because a reference still cannot be moved without a routine, and a call and an allocation stay one. It was counted and not built.
- **Words and a handle for every object**: [JSD-0035](0035-the-value-form-emitted-semantics-over-nan-boxed-values.md), refused by measurement as it was built, and not measured again.
- **Generating .NET code, and holding the collector off**: the roadmap's section on this stage excludes both, by rule B5 and route MVP-3.

## 5. What would show this to be wrong

- **At NAT-6: a verdict of test262 that differs only under the stress mode** and is not understood. The roadmap's section 9 makes that a stop.
- **A program that keeps a circle through a library class** and does not stay within a fixed allowance of live memory.
- **NAT-0's rule refusing NAT-6 or NAT-7** and rework not mending it. What the prototype leaves out - throwing, suspension, accessors, the record a stack trace needs - is what could close the distance it
  measured, and the bundle lists it.

## 6. What does not move

Memory is written or executed and never both. An emission is admitted only when the verifier writes the same bytes. The bytecode form keeps its managed cells, stays the reference, and stays the form of every
machine without a native one; **so the library has to work over both**, through the object interface it uses now, and that is the larger part of stage NAT-7.
