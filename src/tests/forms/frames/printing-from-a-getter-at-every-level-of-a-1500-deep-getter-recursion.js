// Printing from a getter at every level of a 1500-deep getter recursion.
var n = 1500; var o = { get down() { var s = { n: n }; print('g' + n); if (n === 0) { return 0; } n = n - 1; return this.down + s.n; } }; o.down;
