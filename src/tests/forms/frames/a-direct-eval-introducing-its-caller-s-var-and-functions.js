// A direct eval introducing its caller's var and functions.
function f() { eval('var q = 1; function g() { return this; } { function b() { return 2; } }'); var r = q + ':' + typeof g() + ':' + b(); delete q; return r + ':' + typeof q; } f();
