// Recursion to RangeError through yield*.
var d = 0; function* g() { d = d + 1; yield* g(); } var caught = 'nothing'; try { g().next(); } catch (e) { caught = e.name + ' at depth ' + d; } caught;
