// Recursion to RangeError at the engine's maximum call depth.
var depth = 0; function down() { depth = depth + 1; down(); } var caught = 'nothing'; try { down(); } catch (e) { caught = e.name + ' at depth ' + depth; } caught;
