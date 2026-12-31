// Several operations in a row are written a second time for numbers in registers. Whatever is no number, or a number the machine's instruction is no answer for, goes on in the ordinary code
// from the step it was met at, with everything that was computed before it. So each function here is met by numbers first, and then by every other value in every place.
const plain = [0, 1, 7, 255, -5];
const awkward = [-0, 0.5, -2.5, 33, 2147483647, -2147483648, 4294967295, 4294967296, 9007199254740991, 1e21, 1e300, 5e-324, NaN, Infinity, -Infinity];
const others = [undefined, null, true, "5", "x", "", 5n, [4], { valueOf() { return 6; } }, {}];

function name(value) { return typeof value === "number" ? (Object.is(value, -0) ? "-0" : String(value)) : typeof value === "bigint" ? value + "n" : typeof value === "string" ? "'" + value + "'" : String(value); }

const functions = {
    mixes(a, b, c) { const l = a * b + c, h = a - b * c; return [l, h, l / h, (l + h) * (l - h)]; },
    masks(a, b, c) { let l = (a & 0x3fff) * b + ((c >> 14) << 2); l += a | 0; return [l, l >>> 28, (l & 0xfffffff) ^ b, ~l]; },
    shifts(a, b, c) { return [a << b, a >> b, a >>> b, (a << 3) >> c, 1 << a, (a >>> 0) + (b >>> 0), (c | 0) - (a | 0)]; },
    remains(a, b, c) { return [a % b, (a + 1) % 7, (a | 0) % (b | 0), (a >>> 0) % 10 + c % 2]; },
    counts(a, b, c) { const before = a++, after = ++b; c--; return [a, b, c, before, after, -c, -before]; },
    compares(a, b, c) { let n = 0; if (a * 2 < b + 1) n += 1; if (a - 1 >= c - 1) n += 2; if ((a | 0) === (b | 0)) n += 4; if (a * 1 != b * 1) n += 8; if ((c & 3) > (b & 3)) n += 16; return [n, a + b < c, (a & 1) == 1]; },
    waits(a, b, c) { return [(a + 1) * ((b + 2) * ((c + 3) * ((a - 4) * ((b - 5) * ((c - 6) * ((a + b) * (b + c))))))), (a | 1) + ((b | 2) + ((c | 3) + ((a & 4) + ((b & 5) + (c ^ 6)))))]; },
    loops(a, b, c) { let sum = 0; for (let i = 0; i < 4; i++) { const t = i * a + b; sum += (t & 255) + (t >> 3) + c; if (sum > 1e6) sum = sum % 1000; } return [sum]; },
    zeros(a, b, c) { const i = a * 0, j = -i; return [i, j, i + j, j + j, j - i, (j | 0) + b * 0, c - c, -(a | 0)]; },
    closes(a, b, c) { const l = outer * a + b; return [l + (outer | 0), l * c - outer]; },
};
let outer = 3;

function said(call) { try { return call().map(name).join(); } catch (error) { return error.name; } }
function digest(text) { let sum = 0; for (let at = 0; at < text.length; at++) sum = (sum * 31 + text.charCodeAt(at)) | 0; return sum; }

for (const key in functions) {
    const whom = functions[key];
    let numbers = "";
    for (const a of plain) for (const b of plain) for (const c of plain) numbers += said(() => whom(a, b, c)) + ";";
    let mixed = "";
    awkward.forEach((a, at) => { for (const b of [awkward[(at + 1) % awkward.length], awkward[(at + 6) % awkward.length], 2]) mixed += said(() => whom(a, b, 3)) + ";" + said(() => whom(b, 2, a)) + ";" + said(() => whom(2, a, b)) + ";"; });
    print(key, digest(numbers), digest(mixed), said(() => whom(7, 3, 5)));
    for (const other of others) print("  ", said(() => whom(other, 2, 3)), "|", said(() => whom(4, other, 3)), "|", said(() => whom(4, 2, other)));
}

// Elements: of every kind of array, by every kind of index, one behind the last and one that is not there.
const kinds = [() => [1, 2, 3, 4], () => [0.5, -0, NaN, 1e10], () => [1, , "x", 4], () => new Int32Array([1, -2, 2147483647, 4]), () => new Uint32Array([4294967295, 2, 3, 4]), () => new Uint8Array([1, 255, 3, 4]),
    () => new Int8Array([-1, 127, 3, 4]), () => new Uint8ClampedArray([1, 2, 255, 4]), () => new Int16Array([-1, 32767, 3, 4]), () => new Uint16Array([65535, 2, 3, 4]), () => new Float32Array([0.1, 2, 3, 4]),
    () => new Float64Array([0.5, -0, NaN, 4]), () => "text", () => ({ 0: 1, 1: 2, length: 2 })];
function adds(list, i, by) { const old = list[i] * 2 + by; list[i] = old; list[i & 3] = list[(i + 1) & 3] - by; i++; return [old, list[i], list[i - 1] | 0, i]; }
function fills(list, from, count) { let sum = 0; for (let i = from; i < from + count; i++) { list[i] = i * 3 + 1; sum += list[i] + (list[i - 1] & 7); } return [sum, list.length]; }
for (const kind of kinds) {
    const results = [];
    for (const i of [0, 1, 2, 3, 4, -1, 1.5, -0, NaN, "1", 4294967296]) { const list = kind(); results.push(said(() => adds(list, i, 3)) + ":" + Object.keys(list).slice(0, 7).map(key => name(list[key])).join("+")); }
    print(kind.toString().slice(6, 24), results.join(" "));
    print("  ", said(() => fills(kind(), 1, 2)), said(() => fills(kind(), 4, 3)));
}
