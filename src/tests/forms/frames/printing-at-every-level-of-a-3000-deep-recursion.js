// Printing at every level of a 3000-deep recursion.
function down(n) { var o = { n: n, s: 'v' + n }; print(o.s); if (n === 0) { return 0; } return down(n - 1) + o.n; } down(3000);
