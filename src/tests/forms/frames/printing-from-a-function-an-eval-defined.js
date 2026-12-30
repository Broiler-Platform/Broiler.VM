// Printing from a function an eval defined.
eval('function later(x) { print("l" + x); return [x, x * 2]; }'); var t = 0; for (var i = 0; i < 2500; i++) { t += later(i)[1]; } t;
