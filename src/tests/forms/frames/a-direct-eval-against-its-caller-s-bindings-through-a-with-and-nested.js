// A direct eval against its caller's bindings, through a with and nested.
function f(o) { let x = 7; var g; eval('x = x + 1'); with (o) { g = eval('() => x + z'); } x = 20; return eval('x') + ':' + g() + ':' + eval("eval('x')"); } f({ z: 1 });
