// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
// Objects that die at once: each pass makes one with a constructor and reads two through a method on the prototype.

function Point(x, y) {
  this.x = x;
  this.y = y;
}

Point.prototype.add = function (other) {
  return new Point(this.x + other.x, this.y + other.y);
};

var p = new Point(0, 0);
var d = new Point(1, 2);

for (var i = 0; i < 2000000; i++) {
  p = p.add(d);
}

(p.x + p.y) % 1000003;
