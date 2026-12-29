// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// `apply` can pass more arguments than any call that is written out, and in the x86-64 form they have to find room behind the frame that makes the call.
function sum(a, b) {
  let total = a + b;
  for (let at = 0; at < arguments.length; at++) total += arguments[at];
  return total;
}

const last = (...all) => all.length + ':' + all[all.length - 1];
const counted = length => Array.from({ length }, (_, at) => at);
const said = [];

for (const length of [3, 255, 256, 40000]) {
  const list = counted(length);
  said.push(sum.apply(null, list), last.apply(null, list), sum(...list));
}

function deep(left) { return left ? deep.apply(null, [left - 1, ...counted(300)]) + 1 : 0; }
said.push(deep(200));

said.join(' ');
