// Printing from awaited continuations drained as jobs.
async function step(i) { await null; print('a' + i); return { i: i }; } async function run() { var t = 0; for (var i = 0; i < 2500; i++) { t += (await step(i)).i; } print('total ' + t); return t; } run();
