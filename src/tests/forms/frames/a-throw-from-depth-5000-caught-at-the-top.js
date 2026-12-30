// A throw from depth 5000 caught at the top.
function sink(n) { if (n === 0) { throw new Error('from the bottom'); } return sink(n - 1) + 1; } var got = 'nothing'; try { sink(5000); } catch (e) { got = e.message; } got;
