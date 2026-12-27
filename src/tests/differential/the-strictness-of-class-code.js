// Every part of a class is strict mode code (ECMA-262 11.2.2), its superclass expression and its computed keys
// included, whatever function the class stands in (JSD-0091). Each line is an expression in one place of a class in
// a sloppy function, then a class with one in a position of its own, then a suspension inside one.
var line=0;
function t(n,f){var r;try{r=String(f())}catch(e){r=e.name}print(++line+" "+n+" | "+r)}
var fz=Object.freeze({a:1});
var bodies={undeclared:"undecl%N=1",frozenWrite:"fz.a=2",deleteNonconfig:"delete fz.a",frozenAdd:"fz.b=1",updateFrozen:"fz.a++",compound:"fz.a+=1",primitiveWrite:"(5).x=1",evalVar:"eval('var public=1')",evalLeak:"(eval('var q%N=1'),typeof q%N)",evalThis:"eval('(function(){return this===undefined})()')",thisCall:"(function(){return this===undefined})()",arrowEval:"(()=>eval('var public=1'))()",evalUndeclared:"eval('uu%N=1')",destructure:"([fz.a]=[3])",withDelete:"delete Object.prototype",argsAssign:"typeof undecl%N",symSet:"(Symbol().x=1)",getterOnly:"({get a(){return 1}}).a=2"};
var places={methodKey:"class A{[%B](){}}",staticKey:"class A{static [%B](){}}",fieldKey:"class A{[%B]=1}",staticFieldKey:"class A{static [%B]=1}",getterKey:"class A{get [%B](){return 1}}",heritage:"class A extends (%B,Object){}",exprKey:"var k=class{[%B](){}}",exprHeritage:"var k=class extends (%B,Object){}",after:"class A{['x'](){}};%B",nestedFn:"class A{[(function(){return %B})()](){}}",objKey:"({[%B]:1})"};
var i=0;for(var p in places)for(var b in bodies){i++;var src=places[p].replace("%B",bodies[b].replace(/%N/g,i))+";return 'ok'";t(p+"/"+b,(function(s){return new Function("fz",s).bind(null,fz)})(src));}
var o={a:0};
var K={key:"class{[%B](){}}",her:"class extends (%B,Object){}",both:"class extends (%B,Object){[%B](){}}",nested:"class extends (class extends (%B,Object){}){}"};
var W={bad:"fz.a=2",good:"o.a=o.a+1",inc:"o.a++",del:"delete o.zz",iife:"(function(){o.a=1})()",iifebad:"(function(){fz.a=2})()"};
var Q={ret:"return typeof (%C)",arg:"return String(typeof (%C),1)",arg2:"return [1,(%C)].length",forinit:"for(var c=(%C);;)break;return 'ok'",cond:"return typeof (true?(%C):0)",plus:"return 'x'+typeof(%C)",prop:"return typeof ({k:(%C)}).k",member:"return (%C).length",newx:"return typeof new (%C)()",callarg3:"return [].concat(1,(%C),2).length",assign:"var x;x=(%C);return typeof x",logical:"return typeof (null??(%C))",tpl:"return `${typeof(%C)}`",arrow:"return typeof (()=>(%C))()",gen:"return typeof (function*(){yield 1;return (%C)})().next().value",genafter:"var g=(function*(){yield 1;yield typeof(%C)})();g.next();return g.next().value",tryin:"try{return typeof(%C)}finally{o.a=5}",sloppyAfter:"var c;try{c=(%C)}catch(e){};fz.a=9;undecl77=1;return 'sloppy'",spread:"return Math.max(...[1,(%C).length])"};
for(var p in Q)for(var q in K)for(var b in W){t(p+"/"+q+"/"+b,(function(s){return new Function("fz","o",s).bind(null,fz,o)})(Q[p].split("%C").join(K[q].split("%B").join(W[b]))))}
function g(n, f) { var r; try { var i = f(); i.next(); r = i.next().value } catch (e) { r = e.name } print(++line + " " + n + " | " + r) }
g("yield/heritage", function* () { class A extends (yield 1, fz.a = 2, Object) { } return "silent" });
g("yield/key", function* () { class A { [(yield 1, fz.a = 2)]() { } } return "silent" });
g("yield/after the throw", function* () { try { class A { [(yield 1, fz.a = 2)]() { } } } catch (e) { fz.a = 3; return "sloppy again" } });
g("yield/the class is named", function* () { class A extends (yield 1, eval("typeof A"), Object) { } return "silent" });
