// Arithmetic between fields goes to each object once for all that is asked of it, and keeps what it read in registers. What the fields are of may be an object of another class, a function, one of the
// library's own, or nothing at all, and may be so for the first time at any step. The functions below are closures, so that what they ask for is in a record around them.
(function () {
    const log = [];
    function name(value) { return typeof value === "number" ? (Object.is(value, -0) ? "-0" : String(value)) : typeof value === "object" && value !== null ? "{}" : typeof value === "function" ? "f" : String(value); }
    function tell(label, ...what) { log.push(label + " " + what.map(name).join()); if (log.length === 4) { print(log.join(" | ")); log.length = 0; } }

    function Shared(value) { this.value = value; }
    Shared.scale = 3; Shared.unit = { size: 2, shift: 1 }; Shared.twice = value => value * 2;
    class Vector { constructor(x, y, z) { this.x = x; this.y = y; this.z = z; } }
    class Named { constructor(x, y, z) { this.name = "named"; this.z = z; this.x = x; this.y = y; } }
    class Counted { constructor(x, y, z) { this.k = x; this.y = y; this.z = z; } get x() { return this.k + 1; } set x(value) { this.k = value * 2; } }
    const settings = { gain: 0.5, limit: 1000 }, numbers = [1, 2.5, 3, 4], whole = new Int32Array([1, 2, 3, 4]), real = new Float64Array([0.5, 1.5, 2.5, 3.5]);
    let outer = 1;

    const functions = {
        // The first thing asked for is a function's, and what follows is an object's.
        ofAFunction(a, b) { return Shared.scale * a.x + b.y * Shared.unit.size - a.z + Shared.unit.shift; },
        ofTheLibrary(a, b) { return Math.PI * a.x + Math.E * b.y + Number.MAX_SAFE_INTEGER * 0 + numbers.length + "seven".length; },
        dot(a, b) { return a.x * b.x + a.y * b.y + a.z * b.z; },
        moves(a, b) { a.x += b.x * settings.gain; a.y -= b.y * settings.gain; a.z = a.x * a.y - a.z; return a.x + a.y + a.z; },
        exchanges(a, b) { const x = a.x; a.x = b.y; b.y = x + 1; a.y = a.x + b.y; return a.y * 2 - b.x; },
        same(a) { a.x = a.x + 1; a.y = a.x * 2; a.x = a.y - a.x; return a.x + a.y; },
        elements(a, b, i) { numbers[i & 3] = a.x * numbers[(i + 1) & 3] + whole[i & 3]; whole[i & 3] = numbers[i & 3] | 0; real[i & 3] += whole[(i + 1) & 3] >> 1; return numbers[i & 3] + whole[i & 3] * real[i & 3]; },
        appends(a, b, i) { const list = []; for (let at = 0; at < 6; at++) { list[at] = a.x * at + b.y; list[at] = list[at] - (at > 0 ? list[at - 1] : 0); } return list.length * 100 + list[5] + list[i % 6]; },
        closed(a, b) { outer = outer + a.x * 2 - b.y; outer = outer % 1000; return outer * 2 + a.z; },
        whether(a, b) { return (a.x * 2 > b.y + 1 ? a.x - b.x : b.x - a.x) + (a.y + b.y < settings.limit ? 1 : 0); },
        calls(a, b) { return Math.floor(a.x * 1.5 + b.y) + Shared.twice(a.y + b.x) * Math.max(a.z - 1, b.z); },
        remains(a, b, i) { return i % 7 + (a.x * 3) % (b.y + 1) + (-i) % 5; },
    };

    const makers = [(x, y, z) => new Vector(x, y, z), (x, y, z) => new Named(x, y, z), (x, y, z) => new Counted(x, y, z), (x, y, z) => ({ x, y, z }), (x, y, z) => ({ z, y, x, more: 1 }),
        (x, y, z) => Object.freeze({ x, y, z }), x => ({ x }), (x, y, z) => ({ x: "x" + x, y, z }), () => ({}), (x, y, z) => Object.assign(function () {}, { x, y, z }), (x, y, z) => [x, y, z], () => "text", () => 5, () => null];
    for (const key in functions) {
        const whom = functions[key];

        // Many of one class, then of two, of three, of one that has everything elsewhere, and in the end of everything.
        for (const kinds of [[0], [0, 1], [3, 1, 4], [2, 0], [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13]]) {
            let sum = 0, last = "", thrown = 0;
            for (let turn = 0; turn < 90; turn++) {
                const a = makers[kinds[turn % kinds.length]](turn & 7, 2, 0.5), b = makers[kinds[(turn >> 1) % kinds.length]](3, turn & 3, 1);
                try { const got = whom(a, b, turn); last = name(got); sum = typeof got === "number" && got === got && Math.abs(got) < 1e9 ? (sum + got) % 1e6 : sum + 1; } catch (error) { last = error.name; thrown++; }
            }
            tell(key + " " + kinds.length, sum, last, thrown);
        }
        numbers.length = 4; numbers[0] = 1; numbers[1] = 2.5; numbers[2] = 3; numbers[3] = 4;
    }

    // What was a number is something else for a while: a function's own field, a class' for all its objects, and a variable around it.
    const { ofAFunction, moves, closed } = functions, one = new Vector(1, 2, 3), other = new Vector(4, 5, 6);
    for (let turn = 0; turn < 60; turn++) {
        if (turn === 20) Shared.scale = "3"; if (turn === 30) Shared.scale = undefined; if (turn === 40) Shared.scale = 4n; if (turn === 50) Shared.scale = 3;
        if (turn === 25) outer = "text"; if (turn === 35) outer = 7; if (turn === 45) Object.defineProperty(one, "x", { get() { return outer; }, configurable: true });
        let said; try { said = [ofAFunction(one, other), moves(new Vector(one.x, 1, 1), other), closed(one, other)]; } catch (error) { said = [error.name, typeof outer]; }
        if (turn % 5 === 0) tell("turn " + turn, ...said);
    }
    print(log.join(" | "));
})();
