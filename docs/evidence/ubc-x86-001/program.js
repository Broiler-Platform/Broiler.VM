function area(w, h) { var s = 0; for (let i = 0; i < h; i++) { s += w; } return s; }
async function later(x) { return await x; }
class P { #v = 3; get v() { return this.#v; } }
print(area(6, 7), area('2', 3), [...'ab'].map(c => c + new P().v).join(), eval('1n + 2n'));
later('done').then(print);
