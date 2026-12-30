// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
function show(n, f) { try { f(); console.log(n, 'no error'); } catch (e) { console.log(n + '\n' + (e && e.stack !== undefined ? e.stack : String(e))); } }
function deep(n) { if (n === 0) { null.x; } return deep(n - 1) + 1; }
show('recursion', () => deep(3));
show('undefined callee', () => { var o = { a: 1 }; return o.b(); });
show('getter', () => { var o = { get g() { throw new Error('in getter'); } }; return o.g; });
show('setter', () => { var o = { set g(v) { throw new RangeError('in setter ' + v); } }; o.g = 4; });
show('callback', () => [1, 2, 3].map(function each(x) { if (x === 2) throw new Error('each'); return x; }));
show('sort', () => [3, 1, 2].sort(function cmp(a, b) { return undefinedThing(a, b); }));
show('construct', () => { function C(x) { this.x = x.y.z; } return new C({}); });
show('class', () => { class A { constructor() { this.m(); } m() { throw new TypeError('A.m'); } } class B extends A { } return new B(); });
show('static', () => { class A { static s() { return A.t(); } static t() { return q; } } return A.s(); });
show('tdz', () => { x; let x = 1; });
show('const', () => { const c = 1; c = 2; });
show('generator', () => { function* g() { yield 1; throw new Error('gen'); } var i = g(); i.next(); i.next(); });
show('for of', () => { for (var x of { [Symbol.iterator]() { return { next() { throw new Error('next'); } }; } }) { } });
show('proxy', () => new Proxy({}, { get(t, k) { throw new Error('trap ' + String(k)); } }).abc);
show('tostring', () => '' + { toString() { throw new Error('ts'); } });
show('valueof', () => 1 + { valueOf() { throw new Error('vo'); } });
show('compare', () => ({ valueOf() { throw new Error('cmp'); } }) < 3);
show('apply', () => { function f() { return g2.apply(this, arguments); } function g2(a) { return a.b.c; } f.call(null, {}); });
show('bind', () => { function f(a) { return a.b.c; } f.bind(null, {})(); });
show('eval', () => eval('(function inEval(){ return nope; })()'));
show('Function', () => new Function('a', 'return a.b.c')({}));
show('finally', () => { try { throw new Error('first'); } finally { [1].forEach(function f() { }); } });
show('rethrow', () => { try { null.a; } catch (e) { throw e; } });
show('spread', () => { function f(...a) { return a[0].b.c; } f(...[{}]); });
show('default', () => { function f(a = nope()) { return a; } f(); });
show('destructure', () => { var { a: { b } } = {}; });
show('elements', () => { var a; a[3]; });
show('elements set', () => { var a = null; a[3] = 1; });
show('call number', () => { var n = 5; n(); });
show('new number', () => { var n = 5; new n(); });
show('charCodeAt', () => ({}).charCodeAt(1));
show('Math', () => Math.floor({ valueOf() { throw new Error('floor'); } }));
show('push', () => { var a = Object.freeze([1]); a.push(2); });
show('pop', () => { var a = Object.freeze([1]); a.pop(); });
show('json', () => JSON.parse('{"a":}'));
show('regexp', () => new RegExp('('));
show('instanceof', () => ({}) instanceof 5);
show('in', () => 'a' in 'abc');
show('symbol', () => Symbol() + '');
show('bigint', () => 1n + 1);
var line; function where() { return new Error('w').stack.split('\n').slice(0, 4).join('|'); }
var o = { m() { return where(); }, get p() { return where(); } }; console.log(o.m()); console.log(o.p); console.log([1].map(() => where())[0]); console.log(new (class K { constructor() { this.v = where(); } })().v);
(async function a1() { await 1; try { await (async function a2() { await 2; null.z; })(); } catch (e) { console.log('async\n' + e.stack); } })();
Promise.resolve().then(function t() { try { nope; } catch (e) { console.log('job\n' + e.stack); } });
