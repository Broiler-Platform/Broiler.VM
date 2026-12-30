// A generator resumed into the middle of a run.
function* g() { var x = 1; x = x + (yield x); x = x * 2 + (yield x); return x + 3; } var it = g(); it.next(); it.next(5); it.next(7).value;
