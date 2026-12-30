// A throw from the middle of a run caught in the same unit.
var r = 0; for (var i = 0; i < 3; i++) { try { r = r + 1; r += null.x; r = r + 100; } catch (e) { r = r + 10; } } r;
