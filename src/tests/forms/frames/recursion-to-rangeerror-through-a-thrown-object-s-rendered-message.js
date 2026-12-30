// Recursion to RangeError through a thrown object's rendered message.
var d = 0; var e = { get message() { d = d + 1; try { throw e; } catch (x) { if (x !== e) { throw x; } } return 'm'; } }; var caught = 'nothing'; try { try { throw e; } catch (x) { if (x !== e) { throw x; } } } catch (f) { caught = f.name + ' at depth ' + d; } caught;
