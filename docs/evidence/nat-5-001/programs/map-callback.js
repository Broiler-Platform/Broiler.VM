// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
// The same class calling guest code back for every entry it holds.

var map = new Map();

for (var i = 0; i < 1000; i++) {
  map.set(i, { value: i * 3 });
}

var t = 0;

function visit(held) {
  t = (t + held.value) % 1000003;
}

for (var k = 0; k < 1000; k++) {
  map.forEach(visit);
}

t;
