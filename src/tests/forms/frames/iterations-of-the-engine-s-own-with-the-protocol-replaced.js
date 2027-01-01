// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// The engine takes a step of its own iterators without calling their `next`, and goes through an array without an iterator, where nobody
// can tell. So everybody tries to: the array grows and shrinks and has getters and holes, the loop is left early and thrown out of, a
// `return` is found on every level or trapped, `next` and the method that makes the iterator are replaced, put back and made accessors,
// iterators are held and shared, generators delegate to them, and functions that iterate recurse to the engine's bound.
let line = [];

function say(...what) {
    line.push(what.map(String).join("/"));

    if (line.length >= 24) {
        console.log(line.join(" "));
        line = [];
    }
}

const ofArrays = Object.getPrototypeOf([][Symbol.iterator]()), ofAll = Object.getPrototypeOf(ofArrays);
const { next } = ofArrays, values = Array.prototype[Symbol.iterator];

const all = x => { const seen = []; for (const e of x) seen.push(e); return seen.join(); };
const first = x => { for (const e of x) return e; };
const two = x => { const [a, b] = x; return a + "," + b; };
const rest = x => { const [a, ...r] = x; return a + ":" + r.join(); };
const passed = (...x) => x.length;
const thrown = x => { try { for (const e of x) if (e === 2) throw "two"; } catch (error) { return error; } };

const kinds = {
    array: () => [1, 2, 3], empty: () => [], holes: () => [1, , 3], frozen: () => Object.freeze([1, 2, 3]), string: () => "a\u{1F600}b",
    set: () => new Set([1, 2, 2, 3]), map: () => new Map([[1, 2], [3, 4]]), typed: () => new Uint8Array([1, 2, 3]),
    keys: () => ["x", "y"].keys(), entries: () => ["x", "y"].entries(), iterator: () => [1, 2, 3][Symbol.iterator](), matches: () => "abab".matchAll(/a/g),
    passed: () => (function () { return arguments; })(1, 2, 3), derived: () => { class Derived extends Array { } return Derived.from([1, 2, 3]); },
    generator: function* () { yield 1; yield 2; yield 3; },
    own: () => ({ [Symbol.iterator]() { let i = 0; return { next: () => ({ value: i, done: i++ > 2 }), return() { say("closed"); return {}; } }; } }),
};

function round(name) {
    for (const [kind, make] of Object.entries(kinds)) {
        try {
            say(name, kind, all(make()), first(make()), two(make()), rest(make()), passed(...make()), [0, ...make(), 9].length, thrown(make()), new Set(make()).size, Array.from(make()).length);
        } catch (error) {
            say(name, kind, error);
        }
    }
}

for (let i = 0; i < 12; i++) round("plain" + i);

function changing() {
    let a = [1, 2, 3], n = 0;
    for (const e of a) if (n++ < 5) a.push(e * 10);
    say("grown", a.length, n);
    a = [1, 2, 3, 4]; n = 0;
    for (const e of a) { n++; a.pop(); }
    say("shrunk", a.length, n);
    a = [1, 2];
    const held = a[Symbol.iterator]();
    held.next(); held.next(); held.next(); a.push(3);
    say("over for good", JSON.stringify(held.next()));

    a = [1, 2, 3];
    Object.defineProperty(a, 1, { get() { return "got" + this.length; } });
    say(all(a), two(a));
    Object.defineProperty(a, 2, { get() { throw new Error("element"); }, configurable: true });
    try { all(a); } catch (error) { say(error.message); }
    try { const [x, y, z] = a; } catch (error) { say("pattern", error.message); }
    Array.prototype[1] = "inherited";
    say(all([1, , 3]));
    delete Array.prototype[1];
}

function returning() {
    ofAll.return = function () { say("returned", this[Symbol.toStringTag], JSON.stringify(this.next())); return {}; };
    round("return");
    try { for (const e of [1, 2, 3]) throw "out"; } catch (error) { say(error); }
    delete ofAll.return;
    ofArrays.return = () => 5;
    try { first([1, 2]); } catch (error) { say(error.message); }
    try { for (const e of [1]) throw "kept"; } catch (error) { say(error); }
    delete ofArrays.return;
    Object.defineProperty(ofAll, "return", { get() { say("asked of", this === ofArrays); }, configurable: true });
    say(first([1, 2]));
    delete ofAll.return;
    Object.setPrototypeOf(ofArrays, new Proxy(ofAll, { get(target, key, receiver) { if (typeof key === "string") say("trap", key); return Reflect.get(target, key, receiver); } }));
    say(first([1, 2]), two([1, 2]));
    Object.setPrototypeOf(ofArrays, ofAll);
}

function replacing() {
    ofArrays.next = function () { const step = next.call(this); if (!step.done) step.value = "<" + step.value + ">"; return step; };
    round("next");
    ofArrays.next = next;
    Object.defineProperty(ofArrays, "next", { get() { return next; }, configurable: true });
    round("getter");
    Object.defineProperty(ofArrays, "next", { value: next, writable: true, configurable: true });
    let n = 0;
    for (const e of [1, 2, 3]) { ofArrays.next = () => { throw "never"; }; n += e; }
    ofArrays.next = next;
    say("read once", n);
    Array.prototype[Symbol.iterator] = function* () { for (let i = this.length - 1; i >= 0; i--) yield this[i]; };
    round("backwards");
    Array.prototype[Symbol.iterator] = values;
    round("put back");
}

function shared() {
    const held = new Set([1, 2, 3]).values(), some = [1, 2, 3].values();
    for (const e of held) say(e, JSON.stringify(held.next()));
    for (const e of some) if (e === 2) break;
    say("goes on", JSON.stringify(some.next()));
    function* delegates() { say("result", yield* [1, 2]); try { yield* [3, 4]; } finally { say("finally"); } }
    say([...delegates()]);
    const left = delegates(), broken = delegates();
    left.next(); left.next(); left.next(); say(JSON.stringify(left.return(8)));
    broken.next();
    try { broken.throw(new Error("into")); } catch (error) { say(error.name); }
}

function deep() {
    const down = n => { const [a] = [n]; return a ? down(a - 1) + 1 : 0; };
    const loops = n => { for (const x of [n]) return loops(x + 1); };
    const spreads = n => spreads(...[n + 1]);
    say(down(500));
    for (const endless of [loops, spreads]) try { endless(0); } catch (error) { say(error.name); }
}

for (const what of [changing, returning, replacing, shared, deep, changing]) what();

for (const x of [1, 2, 3]) say(x, [...[x, x]].length);
console.log(line.join(" "));
