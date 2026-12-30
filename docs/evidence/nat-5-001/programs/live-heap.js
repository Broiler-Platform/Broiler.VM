// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
// A long list that stays alive while short-lived objects come and go: what a collector that marks everything pays most for.

var head = null;

for (var i = 0; i < 400000; i++) {
  head = { value: i, next: head };
}

var t = 0;

for (var j = 0; j < 3000000; j++) {
  var o = { value: j, next: null };
  t = (t + o.value) % 1000003;
}

for (var at = head; at !== null; at = at.next) {
  t = (t + at.value) % 1000003;
}

t;
