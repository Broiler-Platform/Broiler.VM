// What one engine function does by calling another is counted as a call is. A proxy over a proxy, an array in an
// array, a function bound to a bound one and a helper over a helper were not, and a program that built enough of
// them, or an array that holds itself, ended the process. Each list is a thousand deep, which answers, and then
// seven thousand, which is refused as seven thousand calls are. A wrapper over a wrapper is there for the throw that
// crosses each: a ShadowRealm's boundary makes a new one of it every time.
const answer = run => { try { return String(run()); } catch (error) { return error.name; } };
const proxies = (depth, target) => { for (let i = 0; i < depth; i++) target = new Proxy(target, {}); return target; };
const arrays = depth => { let nested = [1]; for (let i = 0; i < depth; i++) nested = [nested]; return nested; };
const bound = depth => { function Made() {} let f = Made; for (let i = 0; i < depth; i++) { f = f.bind(null); Object.defineProperty(f, 'name', { value: '' }); } return [f, new Made()]; };
const helpers = depth => { let it = [1].values(); for (let i = 0; i < depth; i++) { const inner = it; it = [1].values().flatMap(() => inner); } return it; };
const wrappers = depth => { const wrap = new ShadowRealm().evaluate('(f) => f'); let f = x => x + 1; for (let i = 0; i < depth; i++) f = wrap(f); return f; };
const operations = [
  p => p.x, p => (p.x = 2, 'set'), p => 'x' in p, p => delete p.none, p => Object.keys(p), p => Object.getOwnPropertyDescriptor(p, 'x').value,
  p => (Object.defineProperty(p, 'y', { value: 1 }), 'defined'), p => Object.getPrototypeOf(p) === Object.prototype,
  p => (Object.setPrototypeOf(p, null), 'moved'), p => Object.isExtensible(p), p => (Object.preventExtensions(p), 'closed'),
  p => { let keys = ''; for (const key in p) keys += key; return keys; }, p => Array.isArray(p), p => JSON.stringify(p),
];
const rows = [1000, 7000].map(depth => [
  ...operations.map(operation => answer(() => operation(proxies(depth, { x: 1 })))),
  answer(() => arrays(depth).flat(Infinity)),
  answer(() => { const [f, made] = bound(depth); return made instanceof f; }),
  answer(() => helpers(depth).next().value),
  answer(() => wrappers(depth / 2)(1)),
].join(' '));
const itself = []; itself[0] = itself;
const through = []; through[0] = new Proxy(through, {});
const limit = {}; limit.valueOf = Iterator.prototype.take.bind([].values(), limit);
rows.push([() => itself.flat(Infinity), () => through.flat(Infinity), () => [].values().take(limit)].map(answer).join(' '));
rows.join(' / ');
