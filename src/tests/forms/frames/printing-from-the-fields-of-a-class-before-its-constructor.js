// The fields of a class are put on an object before its constructor runs and by functions of their own. What they print, throw, construct and use up is what comes first, and is paid for first.
let made = 0;
function told(what) { print(what, made); return ++made; }

class Fields { first = told("first"); second = this.first + 1; #hidden = told("hidden"); [told("a key") > 0 ? "named" : "other"] = told("named"); constructor(x) { told("constructor of " + x); this.x = x; this.sum = this.first + this.second + this.#hidden; } get hidden() { return this.#hidden; } }
for (const x of [1, "two", undefined]) { const one = new Fields(x); print(Object.keys(one).join(), one.first, one.second, one.hidden, one.named, one.x, one.sum); }

// Arguments are read before, a parent's fields come before its constructor and a child's after it.
class Base { base = told("base"); constructor(...given) { told("Base with " + given.length); this.given = given.length; } }
class Child extends Base { child = told("child of " + this.given); constructor(a, b) { told("before super"); super(a, b, told("an argument")); told("after super"); } }
class Quiet extends Child { quiet = 1; }
print(Object.keys(new Child(told("one"), told("two"))).join(), Object.keys(new Quiet(1, 2)).join());

// What an initialiser throws is thrown by the construction, and the constructor never runs.
class Throws { a = told("before the throw"); b = (() => { throw new RangeError("thrown by b"); })(); constructor() { told("never"); } }
for (let turn = 0; turn < 3; turn++) { try { new Throws(); } catch (error) { print(error.name, error.message); } }

// Objects of a class within the fields of another and of its own, methods and getters that see the object half made, and one that is let out.
let outside = null;
class Node { depth; next = this.constructor.left-- > 0 ? new Node() : null; self = (outside = this, this.count()); static left = 5; constructor() { this.depth = this.next ? this.next.depth + 1 : 0; } count() { return Object.keys(this).length; } }
const node = new Node();
print(node.depth, node.self, outside === node, node.next.self);

// A constructor that answers with another object, one that is called without `new`, fields nobody gave a value, functions as fields, and a class whose fields are frozen by one of them.
class Other { kept = told("kept"); constructor() { return { other: this.kept }; } }
print(JSON.stringify(new Other()));
try { Fields(1); } catch (error) { print(error.name); }
class Mixed { empty; call = () => this.empty; text = "text"; list = [1, 2]; nothing = null; frozen = Object.freeze([this.list]); late = this.call() === undefined; }
const mixed = new Mixed();
print(Object.keys(mixed).join(), mixed.call(), mixed.call.name, mixed.late, mixed.list === mixed.frozen[0]);
class Closed { a = 1; sealed = (Object.preventExtensions(this), 2); constructor() { told("never"); } }
try { new Closed(); } catch (error) { print(error.name); }

// Many of them, so that what the engine learns of the class is used, with other prototypes and other targets in between.
class Counted { a = 1; b = this.a + 1; constructor(x) { this.x = x; } total() { return this.a + this.b + this.x; } }
let total = 0;
for (let turn = 0; turn < 300; turn++) { total += new Counted(turn).total(); if (turn === 100) Counted.prototype.total = function () { return this.x; }; if (turn === 200) total += Reflect.construct(Counted, [5], Base).b; }
print(total, new Counted(1) instanceof Counted, Reflect.construct(Counted, [5], Array) instanceof Array);

// Constructions within constructions until there is no more depth: by way of the fields, and by way of the constructor.
let reached = 0;
class Endless { again = (reached++, new Endless()); }
try { new Endless(); } catch (error) { print(error.name, reached); }
reached = 0;
class Deeper { field = reached++; constructor() { new Deeper(); } }
try { new Deeper(); } catch (error) { print(error.name, reached); }
