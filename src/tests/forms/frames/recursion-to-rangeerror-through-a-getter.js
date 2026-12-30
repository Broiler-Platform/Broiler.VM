// Recursion to RangeError through a getter.
var d = 0; var o = { get down() { d = d + 1; return this.down; } }; var caught = 'nothing'; try { o.down; } catch (e) { caught = e.name + ' at depth ' + d; } caught;
