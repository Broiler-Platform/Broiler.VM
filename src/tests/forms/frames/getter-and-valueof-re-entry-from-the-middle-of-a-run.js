// Getter and valueOf re-entry from the middle of a run.
var n = 0; var o = { get g() { n += 1; return n; }, valueOf() { return n * 2; } }; var t = 0; for (var i = 0; i < 5; i++) { t = t + o.g + (+o) + o.g; } t;
