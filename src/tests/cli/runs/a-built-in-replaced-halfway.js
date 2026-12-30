// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Each function the x86-64 form does itself is called from one place until that place is used to it, is replaced by the program, is called from there again, and is put back. Every
// row says what it answered before, meanwhile and after.
const word = 'abc', mine = () => 'mine';
const rows = [
  [Math, 'floor', () => Math.floor(-1.5)], [Math, 'ceil', () => Math.ceil(-0.5)], [Math, 'trunc', () => Math.trunc(-1.5)], [Math, 'round', () => Math.round(2.5)],
  [Math, 'sqrt', () => Math.sqrt(9)], [Math, 'abs', () => Math.abs(-4)], [Math, 'max', () => Math.max(1, 2)], [Math, 'min', () => Math.min(1, 2)],
  [String.prototype, 'charCodeAt', () => word.charCodeAt(1)], [String.prototype, 'charAt', () => word.charAt(1)], [String, 'fromCharCode', () => String.fromCharCode(98)],
  [Array.prototype, 'push', () => [7].push(8)], [Array.prototype, 'pop', () => [7, 8].pop()],
  [Function.prototype, 'call', () => (function (a) { return this.k + a; }).call({ k: 1 }, 2)],
  [Function.prototype, 'apply', () => (function (a) { return this.k + a; }).apply({ k: 1 }, [3])],
];
const said = [];

for (const [on, name, ask] of rows) {
  const old = on[name], answers = [];

  for (let turn = 0; turn < 9; turn++) {
    if (turn === 4) on[name] = mine;
    if (turn === 7) on[name] = old;
    answers[turn] = Object.is(ask(), -0) ? '-0' : ask();
  }

  // The same three times, whichever way it was answered.
  said.push(name, [answers.slice(0, 4), answers.slice(4, 7), answers.slice(7)].map(some => new Set(some).size === 1 ? some[0] : 'uneven').join('/'));
}

// And the places that name no function: a unit by its index, a length, and whether two texts are one.
const at = (s, i) => s[i], long = s => s.length, same = (a, b) => a === b;
for (let turn = 0; turn < 4; turn++) { at(word, turn); long(word); same(word, 'ab' + 'c'); }
said.push(String(at(word, 5)), long(Object('four')), same(word, 'abd'), same('ab' + word[2], word));
said.join(' ');
