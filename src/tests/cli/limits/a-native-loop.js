// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

// A function the native form emits: its loop is arithmetic throughout, over variables no closure reaches.
function mandelbrot(width, height, limit) {
  let sum = 0;

  for (let y = 0; y < height; y = y + 1) {
    for (let x = 0; x < width; x = x + 1) {
      let a = 0;
      let b = 0;
      let i = 0;

      while (i < limit) {
        if (a * a + b * b >= 4) break;
        const next = a * a - b * b + (x / width * 3 - 2);
        b = 2 * a * b + (y / height * 2 - 1);
        a = next;
        i = i + 1;
      }

      sum = sum + i;
    }
  }

  return sum;
}

print('mandelbrot ' + mandelbrot(40, 30, 50));
