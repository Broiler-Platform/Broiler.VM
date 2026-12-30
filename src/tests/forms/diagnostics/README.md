<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# What a program is told, and when it is stopped

Programs [`eng/check-native-programs.py`](../../../../eng/check-native-programs.py) runs in the bytecode form and in the native form of
universal bytecode, whose output, errors and exit codes have to be the same, byte for byte. Stage NAT-9 of
[the native execution roadmap](../../../../docs/native-execution.roadmap.md) asks for it, because the suite the forms are otherwise compared
over never looks at a stack.

| Program | What it says |
|---|---|
| `stacks.js` | the stack of an error out of each kind of place that can raise one: a function, an accessor, a callback of the library, a constructor, a generator, a proxy, a conversion, an `eval`, a job; and each kind of error the engine raises itself |
| `uncaught-*.js` | what the command line says of an error nobody caught |
| `endless-*.js` | nothing: each goes on for good, and has to be ended by the clock, in the native form not much later than in the other |

Nothing here is timed beyond that, and no figure is retained.
