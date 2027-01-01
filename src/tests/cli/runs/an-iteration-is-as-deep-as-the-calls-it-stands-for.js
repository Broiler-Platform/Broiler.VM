// WHAT THE ENGINE ITERATES BY ITSELF COUNTS AS DEEP AS WHAT A PROGRAM ITERATES. The engine leaves out the call of its
// own `next` where nobody could tell. A program that recurses through the getters of what is iterated could: it counts
// how far it gets before the RangeError, and has to get as far as with calls of `next` that it makes itself.
function levels(walk) {
  let reached = 0;

  function again() {
    const list = [0];
    reached++;
    Object.defineProperty(list, 0, { get: again });
    walk(list);
    return 1;
  }

  try {
    again();
  } catch (e) {
    if (!(e instanceof RangeError)) {
      throw e;
    }
  }

  return reached;
}

const asked = levels(list => { const it = list.values(); it.next(); });
const ways = {
  "for-of": list => { for (const item of list); },
  "for-of values": list => { for (const item of list.values()); },
  "for-of entries": list => { for (const item of list.entries()); },
  hole: list => { const over = [,]; Object.setPrototypeOf(over, Object.create(Array.prototype, Object.getOwnPropertyDescriptors(list))); for (const item of over); },
  array: list => [...list],
  arguments: list => Math.max(...list),
  destructured: list => { const [item] = list; },
  set: list => new Set(list),
};

const same = [];

// Not in a callback, which would be a level or two of its own.
for (const name of Object.keys(ways)) {
  if (levels(ways[name]) === asked) {
    same.push(name);
  }
}

print(asked > 1000, same.join());
