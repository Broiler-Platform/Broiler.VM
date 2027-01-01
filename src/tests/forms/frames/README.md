<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Every way into a frame, out of one and back

Programs [`eng/check-native-programs.py`](../../../../eng/check-native-programs.py) runs in the bytecode form and in the native form of
universal bytecode. What they print and what they come to have to be the same, and so have the instructions they execute, the fuel they have
used at every line they print and in the end, what they have printed when they are stopped on less, and what they say when the instance's
memory is collected at every routine and written over.

They were written for the native forms the wide manifest had in the profile's own container, each for one way such a form's frames could go
wrong: a throw past many of them, a generator resumed into the middle of a run of instructions, a getter or a proxy's trap that enters the
engine again from one, a recursion through each construct that can recurse to the engine's bound, a direct `eval` against its caller's
bindings, and collections while frames are alive. Those forms were removed on 2026-12-30 by decision D6 of
[the native execution roadmap](../../../../docs/native-execution.roadmap.md); the ways a frame can go wrong were not.

Others joined them for what emitted code has come to do by itself since, and for where it has to leave that to a routine: accessors, `arguments` and
what is handed on, `call` and `apply`, the steps of the engine's own iterators, more kinds of objects than an instruction remembers, arithmetic that is met by
values that are no numbers or goes on among the fields of whatever has some, the fields of a class, and lines of calls too long to be worth
writing for speed. In those whose names begin with `printing-` it matters on which fuel each line appears, and not only that it does.

`lib.mjs` is what `a-module-with-an-import.mjs` imports. A program whose name begins with `recursion-` has to catch the `RangeError` it
recurses to, or it has compared nothing.
