// What a script sees change where the matcher is Broiler.Regex, the shared library (JSD-0081, SJL-11.4):
// one group name in alternatives that cannot both match, in results, indices and replacements; a
// lead-surrogate escape before a braced one; a match from a lastIndex inside a surrogate pair, whose index
// is lastIndex, and an empty one, whose index stays the pair's; a back-reference to half a pair; `source`
// for a slash in a class and an escaped line terminator; and the nesting limit. The values are the
// specification's but for the empty match, which decision D41 classes, and the limit, which is this
// family's.
function t(f) { try { return String(f()); } catch (e) { return e.name; } }
var r = [];
var date = new RegExp("(?<y>\\d{4})-(?<m>\\d\\d)|(?<m>\\d\\d)/(?<y>\\d{4})", "d");
r.push(t(() => JSON.stringify(date.exec("12/2026").groups)));
r.push(t(() => JSON.stringify(date.exec("12/2026").indices.groups)));
r.push(t(() => ["2026-12", "12/2026"].map(s => s.replace(date, "$<m>.$<y>")).join()));
r.push(t(() => Object.keys(new RegExp("(?<x>a)|(?<x>b)|c").exec("c").groups).join() + ":" + new RegExp("(?<x>a)|(?<x>b)|c").exec("c").groups.x));
r.push(t(() => new RegExp("(?<x>a)(?<x>b)")));
r.push(t(() => new RegExp("\\uD83D\\u{DC38}+", "u").exec("\uD83D\u{DC38}")));
r.push(t(() => { var e = /./dgu; e.lastIndex = 1; var m = e.exec("\u{1D306}x"); return [m.index, m[0].length, e.lastIndex, m.indices[0]].join(); }));
r.push(t(() => { var e = /(?:)/gu; e.lastIndex = 1; var m = e.exec("\u{1D306}"); return [m.index, m[0].length, e.lastIndex].join(); }));
r.push(t(() => { var e = /x/gu; e.lastIndex = 1; return e.exec("\u{1D306}x").index; }));
r.push(t(() => /foo(.+)bar\1/u.exec("foo\uD834bar\uD834\uDC00")));
r.push([new RegExp("[/]"), new RegExp("/"), new RegExp("\\\n"), new RegExp("")].map(e => e.source).join(" "));
r.push([511, 512].map(n => t(() => new RegExp("(".repeat(n) + "a" + ")".repeat(n)).test("a"))).join());
r.join(" / ")
