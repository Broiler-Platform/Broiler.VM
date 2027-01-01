// A function is entered through `call` and `apply` as if it had been called itself, in a frame that stands for both calls.
// Each way is asked for more than once: what the first time finds out, the later ones go by.
const holder = { name: "holder" };

function told(a, b) { return [this === undefined ? "none" : this === globalThis ? "global" : this.name ?? typeof this, a, b, arguments.length].join(); }
function strictly(a, b) { "use strict"; return [this === undefined ? "none" : this.name ?? typeof this, a, b, arguments.length].join(); }
function sum() { let all = 0; for (let i = 0; i < arguments.length; i++) all += arguments[i]; return all; }
function rest(...given) { return given.length + ":" + given.join("+"); }
function filled(a = 3, { b } = { b: 4 }) { return a + b; }
class Klass { constructor(name) { this.name = name; } method(a) { return this.name + a; } static make(a) { return "made" + a; } }
const targets = {
    told, strictly, sum, rest, filled, arrow: (a, b) => [a, b].join(), method: Klass.prototype.method, make: Klass.make, bound: told.bind({ name: "bound" }, 7), max: Math.max, join: Array.prototype.join,
    called: Function.prototype.call, klass: Klass, *generator(a) { yield a; }, nothing: undefined, number: 5,
};

const ways = {
    call0(f) { return f.call(); },
    call1(f) { return f.call(holder); },
    call2(f) { return f.call(holder, 1); },
    call3(f) { return f.call(null, 1, 2); },
    primitive(f) { return f.call("text", 1); },
    handedOn(f) { return pass(f)(1, 2); },
    handedOnToAnother(f) { return passTo(f, holder)(1, 2, 3); },
    handedOnMany(f) { return passTo(f, holder)(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12); },
    handedOnFurther(f) { return pass(pass(f)).call(holder, 5); },
};
function pass(f) { return function () { return f.apply(this, arguments); }; }
function passTo(f, whom) { return function () { const answer = f.apply(whom, arguments); return answer; }; }

function show(value) { return typeof value === "object" && value !== null ? Object.prototype.toString.call(value) : String(value); }
for (const name in targets) {
    for (const way in ways) {
        const said = [];
        for (let round = 0; round < 3; round++) {
            try { said.push(show(ways[way](targets[name]))); } catch (error) { said.push(error.name); }
        }
        print(name, way, said.join(" | "));
    }
}

// What a constructor hands to another.
function Base(x) { this.x = x; }
function Derived(x, y) { Base.call(this, x); this.y = y; }
function Same() { Derived.apply(this, arguments); }
let total = 0;
for (let i = 0; i < 100; i++) { const one = new Derived(i, 1), other = new Same(i, 2); total += one.x + one.y + other.x + other.y; }
print("constructed", total, new Same().y);

// Neither is what it was once somebody replaced it, and both are when they are put back.
const { call, apply } = Function.prototype;
function both(f) { return f.call(holder, 2) + " " + (function () { return f.apply(holder, arguments); })(3, 4); }
for (let i = 0; i < 9; i++) {
    if (i === 3) Function.prototype.call = function () { return "another call"; };
    if (i === 5) Function.prototype.apply = function (whom, list) { return "another apply with " + list.length; };
    if (i === 7) { Function.prototype.call = call; Function.prototype.apply = apply; }
    print(i, both(sum));
}
const owning = Object.assign(function () { return "itself"; }, { call: () => "its own call", apply: () => "its own apply" });
for (let i = 0; i < 6; i++) print(both(i % 2 ? owning : sum));

// Both calls are levels of depth, and running out of them ends at the same one every way.
let depth = 0;
function throughCall() { depth++; throughCall.call(this); }
function throughApply() { depth++; throughApply.apply(this, arguments); }
function throughAll(k) { depth++; if (k % 3 === 0) throughAll.call(this, k + 1); else if (k % 3 === 1) throughAll.apply(this, [k + 1]); else throughAll(k + 1); }
for (const endless of [throughCall, throughApply, throughAll]) {
    depth = 0;
    try { endless(1, 2, 3); } catch (error) { print(endless.name, error.name, depth); }
}

// What is thrown inside passes both, and the frame that caught it goes on.
function throws(a) { throw new RangeError("thrown with " + a); }
function catches() { let said = ""; for (let i = 0; i < 3; i++) { try { throws.call(null, i); } catch (error) { said += error.message + ", "; } try { throws.apply(null, arguments); } catch (error) { said += error.message + "; "; } } return said; }
print(catches("one"));
