// Proxy traps from the middle of a run.
var log = 0; var p = new Proxy({ a: 1 }, { get(t, k) { log += 1; return t[k]; } }); var s = 0; for (var i = 0; i < 4; i++) { s = s + p.a * 2 + p.a; } s + log;
