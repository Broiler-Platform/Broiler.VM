// A generator's return() through two finallys.
var log = ''; function* g() { try { try { yield 1; } finally { log += 'inner;'; } } finally { log += 'outer;'; } } var it = g(); it.next(); var r = it.return(42); log + r.value + ':' + r.done;
