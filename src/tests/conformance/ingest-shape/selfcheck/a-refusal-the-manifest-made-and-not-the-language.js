/*---
esid: sec-delete-operator
description: >
  Deleting a value that is not a reference is no syntax error in strict code; the language
  evaluates it and answers true. This profile has no delete at all, so it refuses the source for
  a reason the test did not ask about, and the declared refusal is not the language's answer.
negative:
  phase: parse
  type: SyntaxError
flags: [onlyStrict]
---*/
// Revised 2026-12-07 (SJL-15.4, window 2). This file read `delete x;`, with the description "Deleting an unqualified
// name is a syntax error in strict code. This profile has no delete at all, so it refuses the source for a reason the
// test did not ask about." Since window 2's third code commit the slice path parses with the shared syntax library
// first, so for `delete x;` in strict code the language's own early error comes before the manifest's refusal and
// earns it (2101, scored as a pass), and the file no longer showed a refusal the harness must not score. The source is
// now one the language accepts in strict code and the manifest refuses (2104, `Delete`), which keeps what the file is
// for: a refusal the manifest made and not the language, which the harness must not score. Its verdict as the harness
// reads it is unchanged: `#strict`, Skipped, NeverSettled (expected.manifest).
delete 1;
