// A LONG TEXT THE PROGRAM HOLDS, read piece by piece while very many functions are alive. Reading it makes nothing new of its length, so no collector has a
// reason to go through the functions for each piece; a form that took every mention of the text for so much new memory did, and this then takes minutes and
// meets the clock (JSC-345).
const kept = [];

for (let index = 0; index < 40000; index++) {
  kept.push(() => index);
}

let text = 'abcdefgh';

while (text.length < 2000000) {
  text = text + text;
}

const source = { text };
let total = 0;

for (let at = 0; at < 200000; at++) {
  total = (total + source.text.charCodeAt(at)) % 1000003;
}

total + kept[39999]();
