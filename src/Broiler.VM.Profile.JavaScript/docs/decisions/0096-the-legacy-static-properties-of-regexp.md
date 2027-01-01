<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# JSD-0096 - The legacy static properties of `RegExp`

**Status:** Proposed 2027-01-01, on the owner's request of that day; implementation in the tree. Nothing here has been reviewed by a human.

**What it answers.** `RegExp.$1` and its relatives say what the last match found. No edition of ECMA-262 has them, every browser does, and pages use them. Until this record they were `undefined` here, which a page meets as a wrong text and not as an error.

## 1. What is decided

1. **The proposal is admitted whole**: [Legacy RegExp features in JavaScript](https://github.com/tc39/proposal-regexp-legacy-features) at `e4257f8e`, stage 3, `legacy-regexp` in test262. This profile admits a proposal by a record that names it, and then has all of it ([JSD-0034](0034-admitting-explicit-resource-management-ahead-of-the-edition.md)).
2. **Nineteen accessors on `%RegExp%`**: `input`, `lastMatch`, `lastParen`, `leftContext`, `rightContext`, their short names `$_`, `$&`, `$+`, `` $` `` and `$'`, and `$1` to `$9`. None is enumerable and each can be deleted. `input` and `$_` can be assigned. The others have no setter.
3. **They answer for `%RegExp%` alone.** On a subclass, an instance or anything else a getter throws a `TypeError`.
4. **Every successful built-in match moves them**, whoever asks for it: `exec`, `test`, and the methods of String. A group that took no part is the empty text. A match that fails changes nothing.
5. **A match of a subclass's instance leaves them without a value**, and they throw until the next match of a RegExp that `%RegExp%` itself made; **another realm's RegExp, matched by this realm's `exec`, leaves no trace.**
6. **`RegExp.prototype.compile` refuses a RegExp of another realm and one of a subclass**, which is the rest of the proposal.

## 2. Where browsers differ

The proposal says what implementations ought to do, and Chromium does not do all of it. There every property has a setter that does nothing, so that `RegExp.$1 = "x"` is silent in strict code too, where it is a `TypeError` here; a subclass answers for `RegExp`; and a subclass's match is kept, and its `compile` works. On everything a page does with `RegExp` itself the two agree: the program in section 4 gives Node's values.
**The proposal was preferred** because the owner asked for its tests, and because a page that runs into one of the three has to use a subclass of `RegExp` or assign to a property that keeps nothing.

## 3. What it costs

**A match stores two references**, to its text and to its offsets, which it has anyway, and clears a third. Nothing is cut out of the text before a getter is called, and then one piece. 150,000 calls of `test` took the same time before and after, 99 to 107 milliseconds. **No fuel is charged for it**, so a program that reads none of the properties is charged what it was; a getter that cuts a piece charges its length.

**The last text a realm matched stays in memory** until its next match, or for as long as the realm lives.

**A realm takes some 0.05 milliseconds longer to make**, of 0.7, for the nineteen accessors and their twenty-one functions. Making them when they are first asked for would save that, and would put a question into every lookup that fails on a constructor.

## 4. What holds it

- test262's 26 programs of the feature, in strict and in sloppy code, which the suite's run skipped before.
- The command line's `runs/the-legacy-static-properties-of-regexp.js`, in each of the three forms: a pattern has machine code of its own in one of them ([JSD-0093](0093-a-patterns-own-machine-code.md)), and `split` walks without calling `exec` in all.

## 5. What would show this to be wrong

A successful match after which a property says something of an earlier one; a program that reads none of them and is charged other fuel than before; or a page that works in Chromium and fails here on one of the differences of section 2.
