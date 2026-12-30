// what a pattern-heavy program does
var text = ''; for (var i = 0; i < 3000; i++) text += 'The quick brown fox ' + i + ' jumps over 12.50 lazy dogs, mail user' + i + '@example.com or call +49-171-' + (1000 + i) + '\n';
function time(name, f) { var t = Date.now(), n = 0; do { f(); n++; } while (Date.now() - t < 400); print(name + ' ' + ((Date.now() - t) / n).toFixed(3) + ' ms'); }
time('words      ', () => text.match(/\w+/g).length);
time('literal    ', () => text.match(/lazy/g).length);
time('numbers    ', () => text.match(/\d+\.\d+/g).length);
time('mail       ', () => text.match(/[a-z0-9]+@[a-z]+\.com/g).length);
time('alternation', () => text.match(/fox|dogs|call/g).length);
time('ignore case', () => text.match(/QUICK/gi).length);
time('captures   ', () => text.replace(/(\d+)-(\d+)-(\d+)/g, '$3.$2.$1').length);
time('backtrack  ', () => /(a+)+b/.test('aaaaaaaaaaaaaaaaaaaa'));
time('unicode    ', () => text.match(/\p{Lu}\w+/gu).length);
time('short tests', () => { var c = 0; for (var i = 0; i < 20000; i++) if (/^fo+$/.test('foo')) c++; return c; });
time('no match   ', () => /zebra/.test(text));
time('not newline', () => text.match(/.+/g).length);
