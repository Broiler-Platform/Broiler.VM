// What the universal bytecode's JavaScript family has to get right that the profile's own container cannot
// get wrong: a typed body and the untyped one behind it, a binding read before it is stored in a typed body,
// a landing out of a handler, and a delegated yield that is resumed.
function area(width, height) {
    var sum = 0;
    for (let row = 0; row < height; row++) { sum += width; }
    return sum;
}

function early(n) {
    if (n > 0) { return late * n; }
    let late = 2;
    return late;
}

function reached(work) {
    try { return work(); } catch (error) { return error.name; }
}

function* inner() { var got = yield 'a'; return got + '!'; }
function* outer() { return 'outer ' + (yield* inner()); }

print('typed', area(6, 7), area(0.5, 3), Object.is(area(-0, 0), 0));
print('untyped', area('2', 3), area(2n, 0), reached(() => area(2n, 1)));
print('unstored', reached(() => early(1)), early(0));

const run = outer();
print('delegated', run.next().value, run.next('b').value);
