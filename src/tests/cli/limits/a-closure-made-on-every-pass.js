// A CLOSURE AND THE VARIABLE IT HOLDS, made and dropped on every pass, within a live-memory allowance that holds a small part of them.
function make(count) {
  return function (by) {
    count = count + by;
    return count;
  };
}

let total = 0;

for (let pass = 0; pass < 300000; pass++) {
  total = (total + make(pass)(1)) % 1000003;
}

total;
