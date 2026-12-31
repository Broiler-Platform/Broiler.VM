// Data written as code: thousands of calls, constructions and reads one after the other. Each is written short there, as a call of its routine, and does what it does everywhere else: it enters frames,
// comes back with an answer, asks getters, calls the library's functions and throws.
const log = [];
let sum = 0;
function add(a, b) { sum = (sum * 3 + a + (b ?? 1)) % 100003; return sum; }
function deep(n) { return n === 0 ? sum : deep(n - 1); }
class Point { constructor(x, y) { this.x = x; this.y = y; } get both() { return this.x + this.y; } move(by) { this.x += by; return this; } }
function Old(x) { this.x = x; }
const box = { value: 1, get counted() { return ++this.value; }, bound: add.bind(null, 5), apply(...all) { return all.length; } };
function thrower(at) { throw new RangeError("thrown " + at); }

const kinds = [
    at => `add(${at}, ${at % 7});`, at => `add(${at});`, at => `r = new Point(${at}, 2).move(3).both;`, at => `sum += new Old(${at}).x;`, at => `sum += box.counted;`, at => `add(box.value, box.bound(${at}));`,
    at => `add(Math.floor(${at} / 3), Math.max(${at}, 100));`, at => `add.call(null, ${at}, r);`, at => `add.apply(null, [${at}, 4]);`, at => `add(box.apply(1, 2, ${at}), deep(${at % 5}));`,
    at => `add(...[${at}, 2]);`, at => `add(list.push(${at}), list.length);`, at => `r = "text${at}".length + (box.missing === undefined ? 1 : 2);`, at => `add([${at}, 1].map(x => x + 1)[0]);`,
];
function line(count, last) { let body = "let r = 0, list = []; "; for (let at = 0; at < count; at++) body += kinds[(at * 5 + (at >> 4)) % kinds.length](at) + " "; return new Function("add", "deep", "Point", "Old", "box", "thrower", "sumOf", "let sum = 0; " + body + last + " return [r, list.length, sum, sumOf()];"); }
function run(name, whom) { sum = 0; box.value = 1; let said; try { said = whom(add, deep, Point, Old, box, thrower, () => sum).join(); } catch (error) { said = error.name + ": " + error.message + " " + sum; } log.push(name + " " + said); }

for (const count of [50, 300, 700, 1500]) {
    const plain = line(count, ""), throwing = line(count, "thrower(" + count + ");");
    run("plain " + count, plain); run("again " + count, plain); run("throwing " + count, throwing);
}

// The same line within a loop, and as a generator's that stops in its middle.
run("in a loop", new Function("add", "deep", "Point", "Old", "box", "thrower", "sumOf", "let sum = 0, r = 0, list = []; for (let turn = 0; turn < 3; turn++) { " + Array.from({ length: 900 }, (_, at) => kinds[at % kinds.length](at)).join(" ") + " } return [r, list.length, sum, sumOf()];"));
const generator = new Function("add", "return function* () { " + "add(1, 2); ".repeat(600) + "yield add(3, 4); " + "add(5, 6); ".repeat(600) + "return add(7, 8); };")(add)();
sum = 0;
log.push("generator " + JSON.stringify([generator.next(), generator.next(), generator.next()]));
print(log.join("\n"));
