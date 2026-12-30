// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

// A program that loads code again and again, under the default allowances. Every load is charged for its size and
// for being verified, and in the universal container an artifact is larger and is verified in both of its shapes, so
// its defaults have to hold more for the same program to finish. Loops of arithmetic cost the most there, because
// their functions have two bodies.
var source = '';

for (var i = 0; i < 120; i++) {
  source += 'function f' + i + '(n) { let a = 0, b = 1; for (let j = 0; j < n; j = j + 1) ' +
    '{ a = a * b + j; b = a - b * 2; a = a / 3; b = b + a * a } return a + b }\n';
}

var loaded = 0;

while (loaded < 120) {
  (0, eval)(source + '//' + loaded);
  loaded++;
}

print('loaded ' + loaded + ' times, and f119(3) is ' + f119(3));
