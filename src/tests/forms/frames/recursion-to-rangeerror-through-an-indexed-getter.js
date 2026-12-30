// Recursion to RangeError through an indexed getter.
var d = 0; var k = 'down'; var o = { get down() { d = d + 1; return this[k]; } }; var caught = 'nothing'; try { o[k]; } catch (e) { caught = e.name + ' at depth ' + d; } caught;
