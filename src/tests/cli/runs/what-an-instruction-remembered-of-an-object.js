// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// The same few instructions over objects that change between one access and the next. The x86-64 form remembers where a field was, up a prototype chain too, and where one
// was added; each line changes what was remembered and asks again.
const said = [];
const read = o => o.k, write = (o, v) => { o.k = v; return o; }, at = (a, i) => a[i], put = (a, i, v) => { a[i] = v; return a; }, long = a => a.length;
const thrice = f => { for (let i = 0; i < 3; i++) f(i); };

const top = { k: 1 }, middle = Object.create(top), low = Object.create(middle);
low.y = 0;
thrice(() => read(low));
said.push(read(low), (middle.k = 2, read(low)), (delete middle.k, read(low)), (Object.setPrototypeOf(middle, { k: 3 }), read(low)));
Object.defineProperty(middle, 'k', { get() { return this === low ? 4 : 0; }, configurable: true });
said.push(read(low), (Object.setPrototypeOf(low, null), read(low)));

thrice(i => write({ y: 1 }, i));
said.push(Object.keys(write(Object.freeze({ y: 1 }), 5)).length, Object.keys(write({ y: 1 }, 5)).length);

const list = [];
thrice(i => put(list, i, i));
Object.defineProperty(Array.prototype, 3, { set(v) { said.push('set' + v); }, configurable: true });
put(list, 3, 9);
delete Array.prototype[3];
put(list, 3, 8);
said.push(long(list), at(list, 3), at([, 1], 0));

const bytes = new Uint8Array(4), clamped = new Uint8ClampedArray(2);
thrice(i => put(bytes, i, 257 + i));
said.push(at(bytes, 2), at(put(clamped, 0, 2.5), 0), at(put(clamped, 1, 1e9), 1), at(put(bytes, 9, 1), 9), long(bytes));
bytes.buffer.transfer();
said.push(at(bytes, 0), long(bytes));

function Made(k) { this.k = k; }
const make = k => new Made(k);
thrice(make);
Made.prototype = { z: 6 };
said.push(make(1).z, make(2) instanceof Made);

// Only a Map leads to the inner object, and only by the outer one, while enough is made for a collection.
const held = new Map(), mark = Symbol('mark');
(() => { const inner = { z: 1 }; inner[mark] = 7; inner.back = held; held.set('it', { inner }); })();
for (let i = 0, junk; i < 400; i++) junk = [new Array(300).fill(i).map(x => ({ x })), junk && 1];
said.push(held.get('it').inner[mark], held.get('it').inner.back === held);

said.map(String).join(' ');
