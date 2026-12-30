// Printing from a generator between yields and in its finally.
function* g() { try { for (var i = 0; i < 2500; i++) { print('y' + i); yield { i: i }; } } finally { print('closed'); } } var t = 0; for (var v of g()) { t += v.i; if (t > 2000000) { break; } } t;
