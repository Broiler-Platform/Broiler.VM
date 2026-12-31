// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Something is printed behind every way a frame is entered: by a call, a construction, an accessor, a conversion, a callback of the
// library's, `call`, `apply` and `bind`, a generator, a job, and code made while it runs. Whatever allowance the program is stopped on,
// it has printed what the bytecode form printed: what entering those frames cost was paid for before anybody could see what came after.
"use strict";
const write = console.log;
let count = 0;

function plus(a) { return a + 1; }
function given() { return arguments.length; }
function numbered(what) { write(++count + " " + what); }

class Held {
    constructor(x) { this.x = plus(x); }
    more() { return plus(this.x); }
    get read() { plus(1); write("getter"); return 1; }
}

const converts = {
    toString() { plus(1); write("text"); return "o"; },
    valueOf() { plus(2); write("value"); return 3; },
};

function* yields() { plus(1); write("generator"); yield 1; plus(1); write("resumed"); }

function all() {
    plus(1); given(1, 2); numbered("called");
    new Held(1).more(); write("constructed");
    plus(plus(1)); [1, 2].forEach(x => { plus(x); write("each " + x); });
    plus(1); "ab".replace(/./g, found => { plus(1); write(found); return found; });
    plus.call(null, 1); write.call(null, "by call");
    given.apply(null, [1, 2, 3]); write.apply(null, ["by apply"]);
    plus(1); Reflect.apply(write, null, ["reflected"]);
    plus(1); write.bind(null, "bound")();
    new Held(2).read; plus(1); converts + 1; `${converts}`;
    try { plus(1); throw new Error("thrown"); } catch (error) { plus(2); write(error.message); } finally { plus(3); write("finally"); }
    for (const x of yields()) { plus(x); write("in the loop"); }
    Promise.resolve(1).then(value => { plus(value); write("as a job"); });
    plus(1); eval("plus(1); write('by eval')");
    new Function("plus", "numbered", "plus(1); numbered('made')")(plus, numbered);
    return plus(1);
}

all();
all();
plus(1);
write("end");
