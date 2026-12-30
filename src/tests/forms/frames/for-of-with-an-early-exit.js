// For-of with an early exit.
var t = 0; for (var v of [1, 2, 3, 4]) { if (v > 2) { break; } t += v; } t;
