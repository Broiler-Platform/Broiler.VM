// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// The host's function is called with no frame of the program's between: as an accessor, a conversion, a trap, a step of a protocol, a
// callback of the library's and a job. Throws leave callbacks that ran for a while, and a recursion ends at the engine's bound. Whatever
// allowance the program is stopped on, it has printed what it prints where every instruction is charged for by itself.
"use strict";
const says = what => console.log.bind(null, what);
const plus = a => a + 1;

function runs() { for (let i = 0; i < 7; i++) plus(i); }
function runsAndThrows() { runs(); throw new Error("thrown"); }
function caught(what) { try { return what(); } catch (error) { plus(1); return error; } }

const accessors = Object.defineProperties({}, {
    read: { get: says("getter") }, written: { set: says("setter") }, [Symbol.toPrimitive]: { value: says("primitive") },
});
const converts = { valueOf: says("value"), toString: says("text") };
const trapped = new Proxy({}, { get: says("get"), has: says("has"), set: says("set"), deleteProperty: says("delete") });
const decides = { [Symbol.hasInstance]: says("instance") };
Object.defineProperty(globalThis, "late", { get: says("global"), configurable: true });

function accessed() {
    runs(); accessors.read; runs(); accessors.written = 1; runs(); Reflect.get(accessors, "read");
    runs(); Reflect.get(trapped, "x", 1); runs(); "x" in trapped; runs(); Reflect.set(trapped, "x", 1, 1); runs(); Reflect.deleteProperty(trapped, "x");
}

function converted() {
    runs(); accessors + 1; runs(); `${accessors}`; runs(); +converts; runs(); converts < 1; runs(); converts + ""; runs(); 1 instanceof decides;
    runs(); JSON.stringify({ toJSON: says("json") });
}

function calledBack() {
    runs(); [1, 2].forEach(says("each")); runs(); [3, 1, 2].sort(says("compared")); runs(); "aba".replace(/a/g, says("replaced")); runs(); Array.from([1, 2], says("mapped"));
    runs(); caught(() => { for (const x of { [Symbol.iterator]: says("iterator") }); });
    runs(); caught(() => [...{ [Symbol.iterator]: () => ({ next: says("next") }) }]);
    runs(); caught(() => Array.from({ [Symbol.iterator]: () => ({ next: () => ({ value: 1 }), return: says("closed") }) }, runsAndThrows));
}

// Read behind instructions that are counted before it: those have not run when the host's function is.
function late1() { runs(); late; runs(); late + 1; runs(); return [late, 1, late, { a: late, b: 2 }]; }

function thrown() {
    let deep = 0;
    const down = () => { deep++; down(1, 2); };
    caught(down); console.log("came back from", deep);
    for (let turn = 0; turn < 3; turn++) { caught(() => [1].forEach(runsAndThrows)); says("after a throw")(turn); }
    caught(() => ({ get x() { return runsAndThrows(); } }).x); console.log("over");
}

for (const what of [accessed, converted, calledBack, late1, thrown, calledBack, late1, accessed]) {
    what();
}

Promise.resolve(1).then(says("then"));
new Promise(runsAndThrows).catch(says("rejected"));
(async () => { runs(); await 1; runs(); console.log("resumed"); runs(); return runsAndThrows(); })().catch(says("async"));
runs();
console.log("end");
