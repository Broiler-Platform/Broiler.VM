// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// An instruction that has met a getter or a setter often enough enters it as a frame of the same run. So each is met many times, and in
// between the property is given other functions, turned into data and back, hidden by a nearer one, deleted, and inherited from elsewhere.
// Some throw, some recurse to the engine's bound, some are functions no frame can be entered for, and what a setter answers is nobody's.
let line = [];

function say(...what) {
    line.push(what.join(":"));

    if (line.length >= 30) {
        console.log(line.join(" "));
        line = [];
    }
}

class Base {
    #hidden = 1;
    constructor(v) { this.v = v; }
    get twice() { return this.v * 2; }
    set twice(x) { this.v = x / 2; return "ignored"; }
    get hidden() { return this.#hidden; }
    set hidden(x) { this.#hidden = x; }
    static get kind() { return "base"; }
}

class Derived extends Base {
    get twice() { return super.twice + 1; }
    set twice(x) { super.twice = x - 1; }
}

function several() {
    const read = o => o.twice, write = (o, x) => o.twice = x, both = o => { o.twice += 3; return o.twice++; };
    const base = new Base(3), derived = new Derived(5);

    for (let i = 0; i < 100; i++) {
        say(read(i % 3 ? base : derived), write(i % 2 ? base : derived, i), both(i % 5 ? derived : base), base.v, derived.v, base.hidden++, Base.kind);
    }
}

function replaced() {
    const own = { n: 1, get x() { return this.n++; }, set x(v) { this.n = v; } };
    const root = { get y() { return "first " + (this.z || 0); }, set y(v) { this.z = v; } }, child = Object.create(root), leaf = Object.create(child);
    const readX = o => o.x, writeX = (o, v) => { o.x = v; }, readY = o => o.y, writeY = (o, v) => o.y = v;
    const define = (o, name, how) => Object.defineProperty(o, name, { configurable: true, ...how });

    for (let i = 0; i < 300; i++) {
        switch (i) {
            case 100: define(root, "y", { get() { return "second " + this.z; } }); break;
            case 120: define(own, "x", { get() { return "own again"; } }); break;
            case 140: define(root, "y", { get() { return "third"; }, set(v) { this.w = v; } }); break;
            case 150: define(own, "x", { value: 7, writable: true }); break;
            case 160: define(child, "y", { value: "data", writable: true }); break;
            case 180: delete child.y; break;
            case 200: root.__defineGetter__("y", function () { return "fourth " + arguments.length; }); break;
            case 210: define(own, "x", { get: Math.max, set: console.log.bind(null, "set by the host") }); break;
            case 220: Object.setPrototypeOf(child, { get y() { return "fifth"; } }); break;
            case 240: Object.setPrototypeOf(child, null); break;
            case 260: Object.setPrototypeOf(child, root); break;
        }

        say(readX(own), readY(child), readY(leaf), writeY(child, i), writeY(leaf, i + 1), child.z, leaf.w);

        if (i % 25 === 0) {
            writeX(own, i);
        }
    }
}

function refused() {
    const lone = { get lone() { return 1; } }, throws = { count: 0, get t() { throw new RangeError("got " + this.count++); }, set t(v) { throw v; } };
    const strictly = (o, v) => { "use strict"; try { o.lone = v; return "set"; } catch (error) { return error.name; } };
    const loosely = o => { o.lone = 2; return o.lone; };
    const got = o => { try { return o.t; } catch (error) { return error.message; } finally { o.last = 1; } };
    const put = (o, v) => { try { o.t = v; } catch (error) { return "caught " + error; } };

    for (let i = 0; i < 60; i++) {
        say(strictly(lone, i), loosely(lone), got(throws), put(throws, i));
    }

    const deep = { n: 0, get down() { this.n++; return this.n < 40 || this.bound ? this.down : (this.bound = true, this.down); } };

    for (let i = 0; i < 3; i++) {
        try { deep.down; } catch (error) { say(error.name, deep.n > 1000); }
        deep.n = 0;
    }
}

function others() {
    const kinds = {};
    const add = (name, get) => Object.defineProperty(kinds, name, { get });
    add("generator", function* () { yield 1; });
    add("waits", async function () { return 2; });
    add("arrow", () => typeof this);
    add("bound", function () { return typeof this.arrow; }.bind(kinds));
    add("counts", function (a, b) { "use strict"; return [a, b, arguments.length, this === kinds].join(); });
    add("proxied", new Proxy(function () { return "proxied"; }, {}));
    Object.defineProperty(kinds, "unset", { set(v) { } });
    const each = k => say(k.generator.next().value, typeof k.waits.then, k.arrow, k.bound, k.counts, k.proxied, k.unset);

    for (let i = 0; i < 50; i++) {
        each(kinds);
    }

    // More layouts than an instruction's site holds, and receivers that are no objects.
    const shared = { get half() { return this.v / 2; }, set half(x) { this.v = x * 2; } };
    const many = Array.from({ length: 30 }, (_, i) => { const o = Object.create(shared); for (let k = 0; k < i % 9; k++) o["k" + k] = k; o.v = i; return o; });
    let sum = 0;

    for (let i = 0; i < 2000; i++) {
        const o = many[i % 30];
        sum += o.half + (o.half = i % 11) * o.half - [o.half, o.v].length;
    }

    Object.defineProperty(Number.prototype, "own", { get() { return typeof this + this; }, configurable: true });
    Object.defineProperty(String.prototype, "own", { get() { "use strict"; return typeof this + this; }, configurable: true });

    for (let i = 0; i < 50; i++) {
        say(sum, i.own, "a".own);
    }
}

several();
replaced();
refused();
others();
console.log(line.join(" "));
