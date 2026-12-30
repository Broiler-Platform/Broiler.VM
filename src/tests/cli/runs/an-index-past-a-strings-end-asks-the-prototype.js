// AN INDEX PAST A PRIMITIVE STRING'S END IS LOOKED FOR ON THE PROTOTYPE (JSC-353). A String object's
// own indices are those inside the string, and a read of any other key goes on to `String.prototype`
// and then to `Object.prototype`. An index past the end answered `undefined` without looking there,
// where a named key and a read through a wrapper were found.
String.prototype[5] = 'five';
Number.prototype[5] = 'nn';
Object.prototype[6] = 'six';
String.prototype[1] = 'hidden';

var out = [];
out.push(['abc'[5], 'abc'['5'], new String('abc')[5], (3)[5]].join());
out.push(['abc'[6], ''[5], 'abc'[1], ''[1], typeof 'abc'[7], typeof 'abc'[-1]].join());

// One site that reads inside the string and then past its end.
var walked = [];
for (var at = 0; at < 8; at++) { walked.push(String('abc'[at])); }
out.push(walked.join());

// A getter runs with the primitive itself as its receiver in strict code, and with a wrapper in
// sloppy code; a method is called on the primitive the same way.
Object.defineProperty(String.prototype, 8, {
  configurable: true,
  get: function () { 'use strict'; return typeof this + ':' + this; },
});
Object.defineProperty(String.prototype, 9, {
  configurable: true,
  get: function () { return typeof this + ':' + this; },
});
String.prototype[10] = function () { 'use strict'; return typeof this + ':' + this.length; };
out.push(['abc'[8], 'abc'['8'], 'abc'[9], 'abc'[10]()].join());

// Nothing is left behind once the prototypes hold none of them.
[1, 5, 8, 9, 10].forEach(function (key) { delete String.prototype[key]; });
delete Object.prototype[6];
out.push([typeof 'abc'[5], typeof 'abc'[6], typeof 'abc'['8'], 'abc'[1]].join());

out.join(' / ');
