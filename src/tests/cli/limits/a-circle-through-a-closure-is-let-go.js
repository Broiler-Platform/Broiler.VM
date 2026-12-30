// AN OBJECT, THE CLOSURE IT CARRIES AND THE SCOPE THAT CLOSURE STANDS IN name each other, and nobody else names any of them once the pass is
// over. In the x86-64 form the scope and the closure lie in the instance's own memory and the object does not, so neither collector sees the
// circle by itself. A form that never let go of one would meet the live-memory allowance the acceptance row gives long before the last pass.
function make(index) {
  const self = { value: index };
  self.me = function () {
    return self;
  };
  return self;
}

let total = 0;

for (let pass = 0; pass < 200000; pass++) {
  total = (total + make(pass).me().value) % 1000003;
}

total;
