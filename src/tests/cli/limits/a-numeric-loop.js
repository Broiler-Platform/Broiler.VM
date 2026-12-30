// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

// A program of the numeric surface, which has a machine-code form of its own that dispatches nothing.
let sum = 0;

for (let i = 0; i < 1000; i = i + 1) {
  sum = sum + i * 2;
}

sum;
