// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
// A library class nobody has converted, which keeps guest objects as its keys and its values.

var keys = [];
var map = new Map();

for (var i = 0; i < 1000; i++) {
  var key = { id: i };
  keys.push(key);
  map.set(key, { value: i * 3 });
}

var t = 0;

for (var k = 0; k < 1000; k++) {
  for (var j = 0; j < keys.length; j++) {
    t = (t + map.get(keys[j]).value) % 1000003;
  }
}

t;
