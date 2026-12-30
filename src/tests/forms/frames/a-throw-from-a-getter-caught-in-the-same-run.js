// A throw from a getter caught in the same run.
var o = { get bad() { throw new Error('g'); } }; var r = ''; for (var i = 0; i < 3; i++) { try { r = r + i + o.bad; } catch (e) { r = r + e.message; } } r;
