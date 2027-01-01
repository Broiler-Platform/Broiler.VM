// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// A unit that asks for what it was passed keeps it in cells of its frame, and its `arguments` is no object before somebody needs one. So
// it is read by every kind of index, measured, handed on through `apply` past several frames, needed after all by a call that is of
// something else, changed there, joined to parameters or not, and bound by defaults, patterns and rest parameters; each with fewer, as
// many and more than a frame keeps, called from the program and from the library.
let line = [];

function say(...what) {
    line.push(what.map(x => typeof x === "object" && x ? JSON.stringify(x) : String(x)).join("/"));

    if (line.length >= 24) {
        console.log(line.join(" "));
        line = [];
    }
}

const change = list => { list[0] = "changed"; return 0; };

const read = {
    count() { return arguments.length; },
    sum() { let sum = 0; for (let i = 0; i < arguments.length; i++) sum += arguments[i]; return sum; },
    backwards() { let list = null; for (let i = arguments.length - 1; i >= 0; i--) list = [arguments[i], list]; return JSON.stringify(list).length; },
    named(a, b) { return [a, b, arguments.length, arguments[0], arguments[1], arguments[9]].join(); },
    odd() { return [arguments[-1], arguments[1.5], arguments["0"], arguments["length"], arguments[-0], arguments[NaN], typeof arguments[Symbol.iterator]].join(); },
    byItself() { return arguments[arguments[0]]; },
    onEitherPath(c) { return [arguments[c ? 1 : 2], arguments[arguments[0] && 1]].join(); },
    counting() { let i = 0; return [arguments[i++], arguments[i++], arguments[++i], i].join(); },
    byDefault(a) { const b = arguments[1] || "none"; return a + b + (arguments.length > 2 ? arguments[2] : "short"); },
};

const handed = {
    once() { return read.sum.apply(this, arguments); },
    twice(a) { return a ? handed.once.apply(null, arguments) : read.count.apply(arguments, arguments); },
    toNative() { return Math.max.apply(null, arguments); },
    needed(n) { return arguments.length > n ? Array.prototype.slice.call(arguments, 1).join("+") : arguments[0]; },
    neededInBetween() { return arguments[(change(arguments), 0)] + arguments.length; },
    shortened() { return arguments[(Array.prototype.shift.call(arguments), 0)] + "|" + arguments.length; },
    joined(a, b) { change(arguments); return a + "," + b; },
    strictly(a) { "use strict"; change(arguments); return a + "," + arguments[0]; },
    toItself(f) { return typeof f === "function" ? f(arguments, arguments) : f; },
};

const written = {
    parameter(a) { a = 5; return arguments[0]; },
    parameterStrictly(a) { "use strict"; a = 5; return arguments[0]; },
    element(a) { arguments[0] = 7; return a + "," + arguments[0]; },
    length() { arguments.length = 1; return arguments.length + "," + [].slice.call(arguments); },
    closedOver() { const f = () => arguments[0]; return f() + arguments.length; },
};

const bound = {
    defaults(a, b = 2, c = a + b) { return [a, b, c].join(); },
    late(a, b = () => a) { a = 9; return typeof b === "function" ? b() : b; },
    counted(a = arguments.length, b = arguments[0]) { return a + "," + b; },
    rest(a, ...r) { return a + ":" + r.length + ":" + r.join(); },
    restPattern(a, ...[b, ...c]) { return [a, b, c.length].join(); },
    arrow: (a, b = a * 2, ...r) => [a, b, r.length].join(),
};

// Given to another variable, which is another name for them only where nothing came before, nothing comes after, and it is no parameter.
const named = {
    list() { const a = arguments; let list = null; for (let i = a.length - 1; i >= 0; i--) list = [a[i], list]; return JSON.stringify(list).length; },
    both() { var a = arguments; return a.length + arguments.length + (a === arguments) + (a[0] === arguments[0]); },
    handedOn() { var a = arguments; return read.sum.apply(null, a) + ":" + Math.max.apply(null, a); },
    changed() { var a = arguments; change(a); return a[0] + ":" + arguments[0]; },
    again() { var a = arguments; a = [9]; return a[0]; },
    before() { var x = a; var a = arguments; return typeof x + a.length; },
    sometimes() { if (arguments.length) var a = arguments; return a ? a[0] : "none"; },
    inALoop() { var s = 0; for (var i = 0; i < 2; i++) { var a = arguments; s += a.length; } return s; },
    joined(p) { p = arguments; return p.length + ":" + (p[0] === p); },
    strictly(p) { "use strict"; p = arguments; return p.length + ":" + (p[0] === p); },
    besideAParameter(p, q) { var a = arguments; q = 5; return a[1] + ":" + p; },
    twoOfThem() { var a = arguments, b = arguments; return a.length + b.length + (a === b); },
    closedOver() { var a = arguments; return (() => a[0])(); },
    returned() { var a = arguments; return a.length ? a : "none"; },
};

// In scopes within the function: a loop's variable, one that hides a parameter or `arguments` itself, and one that has the same place in its scope as they have in theirs.
const within = {
    sum() { let sum = 0; for (let i = 0; i < arguments.length; i++) sum += arguments[i]; return sum; },
    hidden() { let said = ""; { let arguments = [7, 8]; said += arguments[0]; } return said + arguments.length; },
    samePlace() { let x = arguments; for (let y = [3]; y.length < 5; y.push(1)) { let z = y; if (z === x) return "wrong"; } return x.length; },
    hidesAParameter(p) { for (let i = 0; i < 2; i++) { let p = i; if (p > 5) return p; } return arguments[0] + ":" + p; },
    writesAnother(p) { for (let i = 0; i < 2; i++) { let q = 5; q = i; } return arguments[0] + ":" + p; },
    writesAParameter(p) { { let q = 1; p = q; } return arguments[0] + ":" + p; },
    writesItself() { { arguments = [9]; } return arguments[0]; },
    otherName() { let a = arguments, sum = 0; for (const x of [1, 2]) { let a = [x]; sum += a[0]; } return sum + a.length; },
    otherNameWritten() { let a = arguments; { a = [5]; } return a[0]; },
    handsOn() { let most = 0; for (let i = 0; i < 2; i++) most = Math.max.apply(null, arguments); return most; },
    escapes() { let found; for (let i = 0; i < 1; i++) found = arguments; return found.length + change(found) + ":" + arguments[0]; },
    caught() { try { for (let i = 0; ; i++) if (i >= arguments.length) throw i; } catch (thrown) { return thrown + arguments.length; } },
};

class Held {
    constructor() { this.begin.apply(this, arguments); }
    begin(x, y) { this.x = x; this.y = y; this.n = arguments.length; }
}

class Kept { constructor(a, b = "b", ...r) { this.k = [a, b, r.length].join(); } own(x = this.k) { return x; } }
class More extends Kept { constructor() { super(...arguments); this.l = arguments.length; } }

const lists = [0, 1, 2, 3, 7, 8, 9, 12, 60, 200].map(n => Array.from({ length: n }, (_, i) => i + 1));

for (let round = 0; round < 3; round++) {
    for (const all of [read, handed, written, bound, named, within]) {
        for (const [name, f] of Object.entries(all)) {
            for (const list of lists) {
                say(name, f(...list), f.apply(null, list), f.call(null, list[0], list[1]), f(), f(1), f(1, 2));
            }
        }
    }

    for (const list of lists) {
        say(new Held(...list), new Held(1, 2), new Kept(...list), new More(...list), new Kept(1).own());
    }
}

say(handed.toItself((a, b) => a === b && a.length));

// What an index finds where nothing was passed is what every object inherits.
Object.prototype[2] = "inherited";
say(read.named(1), read.byDefault(5, 6), read.onEitherPath(0));
delete Object.prototype[2];
Object.defineProperty(Object.prototype, 1, { get() { return typeof this + this.length; }, configurable: true });
say(read.named(1), read.byItself(1));
delete Object.prototype[1];

function deep(n) { return n === 0 ? arguments.length : deep(n - 1, ...lists[n % 5]) + arguments.length; }
function deepOn() { return arguments[0]-- ? deepOn.apply(this, arguments) : arguments.length; }
function thrower() { try { if (arguments[0]) throw arguments[1]; return arguments.length; } catch (error) { return "caught " + error + arguments[1]; } finally { say(arguments.length); } }
function keepsThem() { const made = []; for (let i = 0; i < 200; i++) made.push({ i, a: arguments[i % arguments.length] }); return made[199].a.v + arguments[0].v; }

say(deep(300), deepOn(200, 1, 2), thrower(1, "x"), thrower(0));

for (let i = 0; i < 20; i++) {
    say(keepsThem({ v: "a" + i }, { v: "b" }, { v: "c" }));
}

[1, 2, 3].forEach(function () { say(arguments.length, arguments[0], arguments[2].length, arguments[7]); });
say([3, 1, 2].sort(function () { return arguments[0] - arguments[1]; }), "abc".replace(/b/, function () { return arguments[0] + arguments.length; }), [1, 2].map((x, i = 5, ...r) => x + i + r.length));
console.log(line.join(" "));
