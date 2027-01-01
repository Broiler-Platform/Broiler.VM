// Each function bound to a bound one keeps a name six characters longer than the last, and nothing counted them: a
// long chain took all the memory there was. Four thousand hold ninety megabytes, past the thirty this run may hold.
// A name that does not grow costs nothing.
let f = function () {};
for (let i = 0; i < 4000; i++) { f = f.bind(null); Object.defineProperty(f, 'name', { value: 'f' }); }
print(f.bind(null).name);
for (let i = 0; i < 4000; i++) f = f.bind(null);
'never';
