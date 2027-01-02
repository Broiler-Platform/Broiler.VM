// The legacy static properties of RegExp (JSD-0096): what the last match of a RegExp left behind. The values
// are the proposal's. The comparison engine has the same ones, but lets every property be assigned in silence,
// answers a subclass for RegExp, and keeps a subclass's match.
function t(f) { try { return String(f()); } catch (e) { return e.name; } }
var all = ["input", "lastMatch", "lastParen", "leftContext", "rightContext", "$1", "$2", "$9"];
var short = { input: "$_", lastMatch: "$&", lastParen: "$+", leftContext: "$`", rightContext: "$'" };
function seen() {
  return t(() => all.map(function (name) {
    if (short[name] && RegExp[short[name]] !== RegExp[name]) { return "!" + name; }
    return RegExp[name];
  }).join(":"));
}
var r = [];

// Before any match, and after one; a group that took no part is the empty text, and no match changes nothing.
r.push(seen());
/(b)(x)?(c)/.exec("abcd"); r.push(seen());
/(b)(x)?/.test("abd"); r.push(seen());
/z/.exec("abc"); r.push(RegExp.input);
/(1)(2)(3)(4)(5)(6)(7)(8)(9)(a)/.exec("123456789a"); r.push(RegExp.$9 + RegExp.lastParen);

// Whoever matches: the methods of String and the walks that build no result.
"aXbXc".replace(/X/g, ""); r.push(seen());
"aXbXc".replace(/(X)/, (m) => seen()); r.push("xaXb".replace(/X/g, () => RegExp.leftContext));
"a,b;c".split(/([,;])/); r.push(seen());
"abc".split(/(?:)/); r.push(seen());
"zyz".split(/z/, 1); r.push(seen());
"a-b".search(/(-)/); r.push(seen());
"xyx".match(/x/g); r.push(seen());
[..."pqp".matchAll(/(p)/g)]; r.push(seen());
"q.r".split("."); "q.r".replace("q", "r"); r.push(RegExp.leftContext);

// `input` alone can be assigned, and keeps what it is given until the next match.
RegExp.input = 5; r.push(typeof RegExp.$_ + RegExp.lastMatch);
r.push(t(() => { "use strict"; RegExp.$1 = "x"; }));
RegExp.$1 = "x"; r.push(RegExp.$1);
/a/.exec("a"); r.push(RegExp.input);

// They answer for %RegExp% alone. A subclass's match leaves nothing to read, and another realm's no trace.
class Sub extends RegExp {}
r.push(t(() => Sub.$1) + t(() => { Sub.input = 1; }));
new Sub("(s)").exec("s"); r.push(seen() + " " + t(() => RegExp.input));
RegExp.input = "set"; r.push(RegExp.input + " " + t(() => RegExp.lastMatch));
/(k)/.exec("k"); r.push(seen());
var other = $262.createRealm().global;
RegExp.prototype.exec.call(new other.RegExp("(o)"), "o"); r.push(RegExp.$1 + "," + other.RegExp.$1);
new other.RegExp("(o)").exec("o"); r.push(RegExp.$1 + "," + other.RegExp.$1);

// `compile` is the rest of the proposal: for RegExps of its own realm that RegExp itself made.
r.push(t(() => new Sub("a").compile("b")) + t(() => RegExp.prototype.compile.call(new other.RegExp("a"), "b")) +
  t(() => new other.RegExp("a").compile("b")) + t(() => /a/.compile("c")));

// And they can be taken away.
r.push(all.concat("$_", "$&", "$+", "$`", "$'").every((name) => delete RegExp[name]) + " " + ("lastMatch" in RegExp));
r.join(" / ")
