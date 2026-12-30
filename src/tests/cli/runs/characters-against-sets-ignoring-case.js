// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

// Characters that have a case, and those beside them, against sets that are compared ignoring case. The last line stands for all
// the others: a form of the engine that takes one character for another says another number.
const classes = ["[a]", "[^a]", "[A-Z]", "[^A-Z]", "[k]", "[^k]", "[\\u212a]", "[^\\u212a]", "\\w", "\\W", "[^\\w]", "[^\\W]", "[\\W_]", "[\\W\\u017f]", "[\\u00df]", "[^\\u1e9e]", "[\\u0130]", "[^\\u0131i]", "[a\\W]", "[^\\Wk]", "[\\u03c3]", "[^\\u03c2]", "[\\s\\S]", "[^x-\\uffff]", "[\\x40-\\x5a]", "[\\x5b-\\x7a]", "[^\\x5b-\\x7a]", "[\\u0100-\\u024f]", "[^\\u0100-\\u024f]", "\\D", "[\\D]", "[^\\d]"];
const wide = ["\\p{Lu}", "\\P{Lu}", "[^\\p{Lu}]", "[^\\P{Lu}]", "\\p{Ll}", "\\P{Ll}", "[^\\P{Ll}]", "[\\u{10400}]", "[^\\u{10400}-\\u{10427}]"];
const sets = ["[\\p{Lu}--[A-Z]]", "[\\p{L}&&[^a-z]]", "[^\\p{Lu}&&\\p{ASCII}]", "[[^k]&&\\w]"];
const parts = [];

for (const [first, last] of [[0, 0x600], [0x1080, 0x1100], [0x1380, 0x1400], [0x1c80, 0x2200], [0x2c00, 0x2d80], [0xa600, 0xa800], [0xab00, 0xac00], [0xfb00, 0xfb80], [0xff00, 0xff80], [0x10400, 0x10500]]) {
  for (let from = first; from < last; from += 0x80) {
    let part = "";
    for (let c = from; c < from + 0x80; c++) part += String.fromCodePoint(c);
    parts.push(part);
  }
}

let all = 0;

// How much of each part is left when what the set takes is gone.
function count(source, flags) {
  const r = new RegExp(source, "g" + flags);
  let left = 0;

  for (const part of parts) {
    const length = part.replace(r, "").length;
    left += length;
    all = (all * 31 + length) % 1000000007;
  }

  console.log(source, flags, left);
}

for (const c of classes) { count(c, "i"); count(c, "iu"); }
for (const c of wide) count(c, "iu");
for (const c of sets) count(c, "iv");
console.log("in all", all);
