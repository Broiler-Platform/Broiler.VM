// Printing while closures and strings accumulate.
var fs = []; for (var i = 0; i < 3000; i++) { (function (k) { fs.push(function () { return 'k' + k; }); })(i); print(i); } var s = 0; for (var j = 0; j < fs.length; j++) { s += fs[j]().length; } s;
