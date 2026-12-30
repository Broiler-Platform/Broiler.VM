// A long linear run with a call in its middle.
var a = 1, b = 2, c = 3; function id(x) { return x; } var t = 0; for (var i = 0; i < 50; i++) { t = t + a * b - c + id(i) + (a << 2) + (b | c); } t;
