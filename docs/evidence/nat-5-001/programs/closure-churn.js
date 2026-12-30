// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
// A closure, and the variable it holds, made and dropped on every pass.

function make(n) {
  return function (by) {
    n = n + by;
    return n;
  };
}

var t = 0;

for (var i = 0; i < 2000000; i++) {
  t = (t + make(i)(1)) % 1000003;
}

t;
