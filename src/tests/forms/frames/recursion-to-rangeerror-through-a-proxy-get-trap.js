// Recursion to RangeError through a Proxy get trap.
var d = 0; var p = new Proxy({}, { get: function () { d = d + 1; return p.x; } }); var caught = 'nothing'; try { p.x; } catch (e) { caught = e.name + ' at depth ' + d; } caught;
