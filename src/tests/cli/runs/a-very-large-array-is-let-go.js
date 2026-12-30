// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// An array of very many elements that the library made lies in a piece of memory of its own in the x86-64 form, and that is given back whole once nothing names the array. What the
// form remembered of the array has to go with it. THE SHAPE MATTERS: whether a build that forgets this is caught depends on when its collections fall, and with these lengths, these
// two parameters and nothing kept of the answers it was, every time.
function f(a, b) {
  'use strict';
  for (let i = 0; i < arguments.length; i++) [i];
}

for (n of [3, 257, 5000, 60000, 200000]) {
  a = Array.from({ length: n }, (_, i) => i);
  f(...a);
}

a.length + ':' + a[199999];
