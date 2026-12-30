// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
// Trees that are built, walked and dropped, beside one that stays.

function make(depth) {
  return depth === 0 ? { left: null, right: null } : { left: make(depth - 1), right: make(depth - 1) };
}

function count(tree) {
  return tree.left === null ? 1 : 1 + count(tree.left) + count(tree.right);
}

var kept = make(5);
var t = 0;

for (var i = 0; i < 5; i++) {
  t = (t + count(make(4))) % 1000003;
}

t + count(kept);
