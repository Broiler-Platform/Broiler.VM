// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
// Reported, and judged by no clause: a guest object that holds a library object that holds it, made and dropped on every pass.

var t = 0;

for (var i = 0; i < 400000; i++) {
  var o = { value: i, map: new Map() };
  o.map.set(1, o);
  t = (t + o.map.get(1).value) % 1000003;
}

t;
