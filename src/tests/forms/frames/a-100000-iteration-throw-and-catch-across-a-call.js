// A 100000-iteration throw and catch across a call.
function thrower(i) { throw i; } var caught = 0; for (var i = 0; i < 100000; i++) { try { thrower(i); } catch (e) { caught += 1; } } caught;
