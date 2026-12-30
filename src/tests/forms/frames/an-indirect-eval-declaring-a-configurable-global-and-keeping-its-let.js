// An indirect eval declaring a configurable global and keeping its let.
(0, eval)('var ig = 1; let il = 2'); Object.getOwnPropertyDescriptor(globalThis, 'ig').configurable + ':' + typeof il;
