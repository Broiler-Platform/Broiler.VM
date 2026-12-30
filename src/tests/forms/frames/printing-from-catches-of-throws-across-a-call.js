// Printing from catches of throws across a call.
function thrower(i) { throw { i: i }; } var c = 0; for (var i = 0; i < 2500; i++) { try { thrower(i); } catch (e) { print('c' + e.i); c += e.i; } } c;
