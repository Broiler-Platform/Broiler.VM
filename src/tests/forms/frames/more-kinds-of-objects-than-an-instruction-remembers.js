// One instruction meets the objects of many classes, and what it was told of each has to stay true: through properties that are added, moved, hidden, replaced and taken away, prototypes that
// change, functions that are read from like objects, and kinds of objects that are gone and others that come in their place.
const kinds = 24;
const log = [];
function tell(...what) { log.push(what.join(" ")); if (log.length === 8) { print(log.join(" | ")); log.length = 0; } }

// Objects of so many layouts, with the fields that are asked for in another place in each.
function make(kind, value) {
    const one = Object.create(prototypes[kind % prototypes.length]);
    for (let field = 0; field < kind % 7; field++) one["f" + kind + "_" + field] = field;
    one.value = value;
    if (kind % 3 === 0) one.extra = kind;
    return one;
}
const prototypes = Array.from({ length: 9 }, (_, at) => ({ describe() { return at + ":" + this.value; }, inherited: at, kind: "p" + at }));

const read = one => one.value;
const readInherited = one => one.inherited;
const readMissing = one => one.nowhere;
const call = one => one.describe();
const write = (one, value) => { one.value = value; };
const add = (one, value) => { one.added = value; };
const lengthOf = one => one.length;

function round(objects, name) {
    let sum = 0, inherited = 0, missing = 0, called = "";
    for (let turn = 0; turn < 6; turn++) {
        for (const one of objects) {
            sum += read(one);
            inherited += readInherited(one) ?? 1000;
            missing += readMissing(one) === undefined ? 1 : 0;
            called = call(one);
            write(one, read(one) + 1);
        }
    }
    tell(name, sum, inherited, missing, called);
}

const objects = Array.from({ length: kinds }, (_, kind) => make(kind, kind));
round(objects, "first");
for (const one of objects) add(one, one.value);
for (let turn = 0; turn < 4; turn++) for (const one of objects.map((_, kind) => make(kind, turn))) { add(one, turn); if (one.added !== turn || Object.keys(one).at(-1) !== "added") tell("not added", turn); }
round(objects, "with one added");

// What was found up the chain is found elsewhere: replaced there, hidden by an own one, met earlier, and gone.
prototypes[2].inherited = 200;
round(objects, "replaced above");
objects[3].inherited = 300;
round(objects, "hidden");
Object.setPrototypeOf(prototypes[4], { inherited: 400, nowhere: 500 });
round(objects, "another above");
delete prototypes[4].inherited;
round(objects.slice(0, 4).concat(objects.slice(5)), "one taken away");
tell("its next", readInherited(objects[4]), readMissing(objects[4]));
prototypes[5].describe = () => "replaced";
round(objects, "another method");

// What was a field is something else: read only, an accessor, deleted, and a field again.
Object.defineProperty(objects[6], "value", { writable: false });
write(objects[6], "refused");
tell("read only", read(objects[6]));
let kept = 5;
Object.defineProperty(objects[7], "value", { get() { return kept; }, set(value) { kept = value * 2; }, configurable: true });
write(objects[7], 8);
tell("accessor", read(objects[7]), kept);
round(objects, "with an accessor");
delete objects[7].value;
tell("deleted", read(objects[7]));
write(objects[7], 1);
round(objects, "and back");
Object.freeze(objects[8]);
write(objects[8], "refused");
add(objects[8], "refused");
tell("frozen", read(objects[8]) !== "refused", objects[8].added);

// The same instruction asks lengths of arrays, texts, typed arrays, functions and plain objects.
const measured = [[1, 2], "three", new Uint8Array(7), (a, b, c) => 0, { length: 11 }, [], "", { get length() { return 13; } }, new Float64Array(2), function () { return arguments; }(1, 2, 3, 4), {}];
for (let turn = 0; turn < 12; turn++) { const said = measured.map(lengthOf).join(); if (turn % 6 === 5) tell("lengths", said); measured[0].push(turn); }

// Functions are read from like objects: the ones everybody has, own ones, and one that is given its own afterwards.
const functions = Array.from({ length: 40 }, (_, at) => Object.assign(function () { return at + (this?.value ?? 0); }, at % 5 === 0 ? { tag: at } : null));
const tagOf = whom => whom.tag;
const through = (whom, one) => whom.call(one);
function all(name) { let sum = 0, tags = 0; for (let turn = 0; turn < 8; turn++) for (const whom of functions) { sum += through(whom, objects[1]); tags += tagOf(whom) ?? 1; } tell(name, sum, tags); }
all("functions");
functions[3].call = () => 1000;
functions[4].tag = 50;
all("with their own");
Function.prototype.tag = 7;
all("and one for all");
delete Function.prototype.tag;
delete functions[3].call;
all("and none again");

// Functions that are new each time, and kinds of objects that nobody keeps: what comes after them may have what they had.
let fresh = 0;
for (let turn = 0; turn < 600; turn++) { const whom = function () { return turn; }; if (turn % 3 === 0) whom.tag = turn; fresh += through(whom, null) + (tagOf(whom) ?? 0); }
tell("fresh", fresh);
let passing = 0;
for (let turn = 0; turn < 120; turn++) {
    const shape = Object.create({ inherited: turn, describe() { return "" + turn; } });
    for (let field = 0; field < turn % 11; field++) shape["g" + turn + "_" + field] = field;
    shape.value = turn;
    passing += read(shape) + readInherited(shape) + Number(call(shape));
    write(shape, 1); add(shape, 2);
    passing += shape.value + shape.added;
    if (turn % 40 === 0) { const garbage = []; for (let i = 0; i < 200; i++) garbage.push({ i, turn }); passing += garbage.length; }
}
tell("passing", passing);
round(objects, "last");
print(log.join(" | "));
