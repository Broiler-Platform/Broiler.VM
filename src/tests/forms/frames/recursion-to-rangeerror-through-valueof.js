// Recursion to RangeError through valueOf.
var d = 0; var o = { valueOf: function () { d = d + 1; return +o; } }; var caught = 'nothing'; try { +o; } catch (e) { caught = e.name + ' at depth ' + d; } caught;
