// Every character against sets that are compared ignoring case.
const classes = ["[a]", "[^a]", "[A-Z]", "[^A-Z]", "[k]", "[^k]", "[\\u212a]", "[^\\u212a]", "\\w", "\\W", "[^\\w]", "[^\\W]", "[\\W_]", "[\\W\\u017f]", "[\\u00df]", "[^\\u1e9e]", "[\\u0130]", "[^\\u0131i]", "[a\\W]", "[^\\Wk]", "[\\u03c3]", "[^\\u03c2]", "[\\s\\S]", "[^x-\\uffff]", "[\\x40-\\x5a]", "[\\x5b-\\x7a]", "[^\\x5b-\\x7a]", "[\\u0100-\\u024f]", "[^\\u0100-\\u024f]", "\\D", "[\\D]", "[^\\d]"];
const wide = ["\\p{Lu}", "\\P{Lu}", "[^\\p{Lu}]", "[^\\P{Lu}]", "\\p{Ll}", "\\P{Ll}", "[^\\P{Ll}]", "[\\u{10400}]", "[^\\u{10400}-\\u{10427}]"];
const sets = ["[\\p{Lu}--[A-Z]]", "[\\p{L}&&[^a-z]]", "[^\\p{Lu}&&\\p{ASCII}]", "[[^k]&&\\w]"];
function count(source, flags, last) {
  const r = new RegExp("^" + source + "$", flags); let n = 0, sum = 0;
  for (let c = 0; c <= last; c++) if (r.test(String.fromCodePoint(c))) { n++; sum = (sum * 31 + c) % 1000000007; }
  console.log(source, flags, n, sum);
}
for (const c of classes) { count(c, "i", 0xffff); count(c, "iu", 0x105ff); }
for (const c of wide) count(c, "iu", 0x105ff);
for (const c of sets) count(c, "iv", 0x105ff);
