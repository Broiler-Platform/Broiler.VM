// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// A function that does nothing with its `arguments` but hand them to `apply` needs no such object, and the x86-64 form makes none until something else than the real `apply` is handed
// it. Whoever gets it then finds what it would have been: one object however often it is asked for, of the right length, and with the function that owns it.
const said = [];
const show = function (a, b) { return `${typeof this}.${a}.${b}.${arguments.length}`; };
const fake = {
  apply(self, list) {
    const same = list === fake.last;
    fake.last = list;
    return `${list.length}.${list[1]}.${same}.${Object.prototype.toString.call(list)}.${typeof list.callee}`;
  },
};

function real() { return show.apply(this, arguments); }
function strict(a) { 'use strict'; return show.apply(null, arguments); }
function twice(a) { return fake.apply(this, arguments) + ' ' + fake.apply(null, arguments) + ' ' + show.apply(null, arguments); }
function either(f) { return f.apply(this, arguments); }
function writes(a) { a = 9; return show.apply(null, arguments); }
function captured(a) { return (() => show.apply(null, arguments))(); }
function through() { return real.apply(this, arguments); }
function catches(a) { try { return (() => { throw 'thrown'; }).apply(this, arguments); } catch (e) { return e + arguments.length; } }

for (let turn = 0; turn < 3; turn++) {
  fake.last = null;
  said[turn] = [
    real(), real.call(5, turn, 'x', 'y'), strict('s'), twice(1, 2), either(show, 3), either(Math.max, 4), writes(1, 2), captured(7), through('p', 'q', 'r'), catches(1, 2, 3),
    real(...Array(300).fill('m')),
  ].join(' ');
}

const old = Function.prototype.apply;
Function.prototype.apply = function (self, list) { return 'mine' + list.length + list[0]; };
const replaced = real('z') + strict();
Function.prototype.apply = old;

let depth = 0;
function down() { depth++; down.apply(this, arguments); }
try { down(1, 2); } catch (e) { depth += e.name; }

[said.map(each => each.length).join(), said[2], replaced, real('back'), depth].join(' / ');
