// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// The legacy `caller` of a running function, where an evaluation or `call` and `apply` stand between the two: how deep each frame stands is what tells which called which.
var said = [];
function who() { return who.caller && who.caller.name; }
function handed() { return who.apply(null, arguments); }
function twice() { return handed.apply(null, arguments); }
function evaluates() { return eval('who()'); }
function outside() { return eval('evaluates.call(null)'); }
function around() { return outside.apply(1, arguments); }
function up() { return up.caller && up.caller.caller && up.caller.caller.name; }
function asks() { return up(); }
function nested() { return eval("eval('asks()')"); }
function listed() { return [0].map(nested)[0]; }
function called() { return asks.call(null); }
said.push(handed(), twice(1), evaluates(), outside(), around(1), asks(), nested(), listed(), called(), (function own() { return nested(); })());
said.map(String).join();
