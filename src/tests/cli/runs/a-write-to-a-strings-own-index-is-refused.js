// A WRITE TO A PRIMITIVE STRING'S OWN INDEX IS REFUSED (JSC-354). The write goes through a String
// object, whose indices inside the string and whose `length` are read-only own properties: nothing
// happens in sloppy code and a TypeError is thrown in strict code. The write went straight to
// `String.prototype` instead, so a setter there ran and strict code did not throw. Any other key
// still reaches the prototype, and a setter there has the primitive as its receiver.
var out = [];
var log = [];

[0, 1, 5, 'k'].forEach(function (key) {
  Object.defineProperty(String.prototype, key, {
    configurable: true,
    get: function () { return 'g'; },
    set: function (value) { 'use strict'; log.push(key + ':' + typeof this + ':' + value); },
  });
});

function record(write) {
  log = [];
  try { write(); } catch (error) { log.push(error.name); }
  out.push(log.join() || '-');
}

// The string's own keys.
record(function () { 'abc'[0] = 1; });
record(function () { 'use strict'; 'abc'[0] = 1; });
record(function () { 'use strict'; 'abc'['1'] = 1; });
record(function () { 'use strict'; 'abc'[0] += 1; });
record(function () { 'abc'.length = 1; });
record(function () { 'use strict'; 'abc'.length = 1; });

// Keys that are not: past the end, in an empty string, read and then written, found nowhere, named.
record(function () { 'use strict'; 'abc'[5] = 1; });
record(function () { ''[0] = 1; });
record(function () { 'use strict'; 'abc'[5] += 1; });
record(function () { 'use strict'; 'abc'[7] = 1; });
record(function () { 'use strict'; 'abc'.k = 2; });

// One site that writes inside the string and then past its end.
record(function () {
  'use strict';

  for (var at = 0; at < 7; at++) {
    try { 'abcde'[at] = at; } catch (error) { log.push(at + ' ' + error.name); }
  }
});

// A proxy up the chain is asked for a key that is not the string's own, and for no other.
record(function () {
  'use strict';
  var before = Object.getPrototypeOf(String.prototype);

  Object.setPrototypeOf(String.prototype, new Proxy({}, {
    set: function (target, key, value, receiver) {
      log.push('proxy ' + String(key) + ' ' + typeof receiver);
      return true;
    },
  }));

  try {
    try { 'abc'[2] = 1; } catch (error) { log.push(error.name); }
    'abc'[8] = 1;
  } finally {
    Object.setPrototypeOf(String.prototype, before);
  }
});

// A String object refuses the same write, and the string is what it was.
record(function () { 'use strict'; Object('abc')[0] = 1; });

[0, 1, 5, 'k'].forEach(function (key) { delete String.prototype[key]; });
out.push(['abc'[1], 'abc'.length].join(' '));

out.join(' / ');
