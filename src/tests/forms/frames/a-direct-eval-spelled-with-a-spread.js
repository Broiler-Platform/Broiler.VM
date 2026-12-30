// A direct eval spelled with a spread.
function f() { var x = 'local'; return eval(...['x']); } f();
