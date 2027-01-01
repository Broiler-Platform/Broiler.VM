// Source a program evaluates is held to the depth the run states, as the program is. `eval` and `Function` kept
// the default of 64 whatever was stated. Seventy levels are refused at the default and run under --max-depth 512.
const nested = '('.repeat(70) + '1' + ')'.repeat(70);
const answer = run => { try { return String(run()); } catch (error) { return error.name; } };
[() => eval(nested), () => (0, eval)(nested), () => Function('return ' + nested)(), () => Function('a = ' + nested, 'return a')()].map(answer).join(' ');
