#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
"""Holds the native form of JavaScript to the bytecode form over programs made at random.

    python3 eng/check-native-programs.py --binary-directory <dir> [--programs 300] [--seed 1] [--jobs 4]

Each program runs once in either form. The two have to print the same, end the same way and execute the same number of
instructions. For every third program that ends, the smallest allowance of fuel the bytecode form completes on is found, and the
native form has to complete on it and be refused on one less (`--fuel-every`). For some lines it prints, the smallest allowance is found on
which the interpreter that charges every instruction by itself comes to them, and either form has to print them on that one and not on one
less; where typed bodies make the two take other instructions than the interpreter, the native form is held to the bytecode form. Each runs
once more with the instance's memory collected at every routine and written over (`--stress-every`), and has to say the same.

The programs of src/tests/forms/frames are compared as those made at random are, what they come to included. The programs of
src/tests/forms/diagnostics run in both forms too: stacks and uncaught errors have to be the same, and the clock has to end what does
not end by itself.

A program that differs is written to --keep, and its seed says how to make it again. No program is kept otherwise.
"""
import argparse
import concurrent.futures
import os
import random
import re
import subprocess
import sys
import tempfile
import time

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CLI = "Broiler.VM.Composition.JavaScript.Cli"
FUEL = 30_000_000

# Of how many lines of a program the allowance is looked for that it takes to come to them.
LINES = 6

CONST=['0','1','2','-1','0.5','1e21','-0','NaN','Infinity','4294967296','2147483648','3','7','255']
ARGS=['0','1','-3','2.5','NaN','-0','1e10','"5"','"x"','undefined','null','true','5n','{valueOf(){return 4}}','[7]','()=>1']
def numbers(r):
    """Arithmetic, comparisons and loops over every kind of operand, in functions called with every kind of argument."""
    vs=[];
    def e(d,ro=()):
        k=r.randrange(16)
        names=vs+list(ro)
        if d<=0 or k<3: return r.choice(names) if names and r.random()<.75 else r.choice(CONST)
        if k<9: return f"({e(d-1,ro)} {r.choice(['+','-','*','/','%','+','-','*'])} {e(d-1,ro)})"
        if k<11: return f"({e(d-1,ro)} {r.choice(['|','&','^','<<','>>','>>>','**'])} {e(d-1,ro)})"
        if k<12: return f"(- {e(d-1,ro)})" 
        if k<13: return f"({c(d-1,ro)} ? {e(d-1,ro)} : {e(d-1,ro)})"
        if k<14: return f"(+ {e(d-1,ro)})"
        if k<15: return f"a[{e(d-1,ro)}]"
        return r.choice([f"(~ {e(d-1,ro)})",f"o.{r.choice('pq')}",f"({e(d-1,ro)}, {e(d-1,ro)})",f"h({e(d-1,ro)})",f"outer"])
    def c(d,ro=()):
        k=r.randrange(8)
        if k<5 or d<=0: return f"{e(d-1,ro)} {r.choice(['<','<=','>','>=','===','!==','==','!='])} {e(d-1,ro)}"
        if k<6: return f"!({c(d-1,ro)})"
        return f"({c(d-1,ro)} {r.choice(['&&','||'])} {c(d-1,ro)})"
    def st(d,ro,ind):
        k=r.randrange(13); t='  '*ind
        w=[v for v in vs]
        if k<4 and w: return f"{t}{r.choice(w)} {r.choice(['=','+=','-=','*=','='])} {e(2,ro)};"
        if k<5 and w: return f"{t}{r.choice(w)}{r.choice(['++','--'])};"
        if k<7 and d>0:
            i='i%d'%r.randrange(10**6); b='\n'.join(st(d-1,ro+(i,),ind+1) for _ in range(r.randrange(1,4)))
            return f"{t}for (let {i} = {r.randrange(3)}; {i} < {r.randrange(2,9)}; {i}++) {{\n{b}\n{t}}}"
        if k<9 and d>0:
            b='\n'.join(st(d-1,ro,ind+1) for _ in range(r.randrange(1,3))); el='\n'.join(st(d-1,ro,ind+1) for _ in range(r.randrange(1,3)))
            return f"{t}if ({c(1,ro)}) {{\n{b}\n{t}}} else {{\n{el}\n{t}}}"
        if k<10: return f"{t}a[{e(1,ro)}] = {e(1,ro)};"
        if k<11 and d>0:
            v='b%d'%r.randrange(10**6); return f"{t}{{ let {v} = {e(1,ro)}; {(r.choice(w)+' = '+v+' + 1;') if w else ''} {'o.p = '+v+';' if r.random()<.3 else ''} }}"
        if k<12 and w and r.random()<.3: return f"{t}{r.choice(w)} = {r.choice(['o','a','\"s\"','undefined','true','o.q'])};"
        return f"{t}if ({c(1,ro)}) return {e(1,ro)};"
    out=['let outer = 3; function h(x) { return typeof x === "number" ? x / 2 : x; }','function show(x) { return typeof x === "object" && x ? "obj" : Object.is(x, -0) ? "-0" : typeof x === "function" ? "fn" : typeof x + ":" + String(x); }']
    calls=[]
    for f in range(24):
        n=r.randrange(0,4); ps=['x','y','z'][:n]; vs=list(ps); body=[]
        for v in ['m','n','k'][:r.randrange(1,4)]:
            body.append(f"  {r.choice(['let','var'])} {v} = {e(1)};") ; vs.append(v)
        if r.random()<.15: body.append(f"  if ({c(1)}) {{ {vs[-1]} = late; }} let late = {e(1)}; ")
        body+= [st(2,(),1) for _ in range(r.randrange(2,6))]
        out.append(f"function f{f}({', '.join(ps)}) {{\n  {r.choice(['','\"use strict\";'])} const a = [1, 2.5, 'q', -4], o = {{ p: 2, q: 's' }};\n"+'\n'.join(body)+f"\n  return {r.choice(vs) if r.random()<.7 else e(2)};\n}}")
        for _ in range(7):
            al=[r.choice(ARGS[:7]) if r.random()<.75 else r.choice(ARGS) for _ in range(r.randrange(n,n+2) if r.random()<.9 else 0)]
            calls.append(f"try {{ print('f{f}', show(f{f}({', '.join(al)}))); }} catch (e) {{ print('f{f}', e.name, e.message); }}")
    return '\n'.join(out+calls)

def scopes(r):
    """Closures, scopes, loops whose variable is captured, handlers, calls in tail position, generators, `arguments`, dead zones."""
    n=[0]
    def fresh(p): n[0]+=1; return p+str(n[0])
    def e(vs,d=2):
        k=r.randrange(23)
        if d<=0 or k<5: return r.choice(vs) if vs and r.random()<.8 else r.choice(['0','1','2.5','-3',"'s'",'undefined','null','true','NaN','4294967295','{}','[1,2]','G','H'])
        if k<9: return f"({e(vs,d-1)} {r.choice(['+','-','*','/','%','|','&','^','<<','>>','>>>'])} {e(vs,d-1)})"
        if k<11: return f"({e(vs,d-1)} {r.choice(['<','>','<=','>=','===','!==','==','!='])} {e(vs,d-1)})"
        if k<12: return f"({e(vs,d-1)} {r.choice(['&&','||','??'])} {e(vs,d-1)})"
        if k<13: return f"(!{e(vs,d-1)})"
        if k<14: return f"({e(vs,d-1)} ? {e(vs,d-1)} : {e(vs,d-1)})"
        if k<15 and vs: v=r.choice(vs); return r.choice([f"({v}++)",f"(--{v})",f"({v} = {e(vs,d-1)})",f"({v} += {e(vs,d-1)})"])
        if k<16: return f"id({e(vs,d-1)})"
        if k<17: return f"(typeof {e(vs,d-1)})"
        if k<18: a=fresh('p'); return f"(({a}) => {e(vs+[a],d-1)})({e(vs,d-1)})"
        if k<19: return f"ob.{r.choice(['p','q','get','zz'])}"
        if k<20: return f"(ob.{r.choice(['p','q'])} = {e(vs,d-1)})"
        if k<21: return f"[{e(vs,d-1)}, {e(vs,d-1)}][{r.choice(['0','1',e(vs,0)])}]"
        if k<22 and vs: c=fresh('K'); return f"add({r.choice(vs)}, {r.choice(vs)}, new (class {c} {{ constructor(q) {{ this.q = q; }} get v() {{ return [typeof {c}, this.q, {r.choice(vs)}].join(); }} }})({e(vs,d-1)}).v)"
        return f"({e(vs,d-1)}, {e(vs,d-1)})"
    def block(vs,d,inl,gen): return ' '.join(s(vs,d,inl,gen) for _ in range(r.randrange(1,4)))
    def s(vs,d,inl,gen):
        k=r.randrange(24)
        if k<4 and vs: return f"{r.choice(vs)} {r.choice(['=','=','+=','-=','*='])} {e(vs)};"
        if k<6: return f"log({e(vs)});"
        if k<8 and d: v=fresh('v'); return f"{{ {r.choice(['let','const','var'])} {v} = {e(vs)}; {block(vs+([v] if r.random()<.6 else []),d-1,inl,gen)} log({v}); }}"
        if k<10 and d: i=fresh('i'); c=r.random()<.3; return f"for (let {i} = 0; {i} < {r.randrange(1,6)}; {i}++) {{ {'fs.push(() => '+i+' + '+r.choice(vs+['1'])+');' if c else ''} {block(vs+[i] if r.random()<.2 else vs,d-1,True,gen)} if (left-- < 0) return; }}"
        if k<12 and d: return f"if ({e(vs)}) {{ {block(vs,d-1,inl,gen)} }} else {{ {block(vs,d-1,inl,gen)} }}"
        if k<15 and d: x=fresh('e'); return f"try {{ {block(vs,d-1,inl,gen)} {'throw '+e(vs)+';' if r.random()<.5 else ''} }} catch ({x}) {{ log('c', {x} && {x}.name || {x}); {block(vs+[x],d-1,inl,gen)} }} {'finally { '+block(vs,d-1,inl,gen)+' }' if r.random()<.5 else ''}"
        if k<16 and d: return f"try {{ {block(vs,d-1,inl,gen)} }} finally {{ log('f'); {block(vs,d-1,inl,gen)} }}"
        if k<17 and inl: return r.choice(['if (%s) break;','if (%s) continue;'])%e(vs)
        if k<18 and len(vs)>1: a,b=r.sample(vs,2); return r.choice([f"[{a}, {b}] = [{b}, {a}];",f"{{ let t = {a}; {a} = {b}; {b} = t; }}"])
        if k<19 and gen: return f"log(yield {e(vs)});"
        if k<20: x=fresh('z'); return f"try {{ log({x}); let {x} = {e(vs)}; }} catch (q) {{ log(q.name); }}"
        if k<21: return f"{{ switch ({e(vs)}) {{ case 1: log('one'); case {e(vs,0)}: log('two'); break; default: log('d'); }} }}"
        if k<22 and d: return f"for (const w of [{e(vs,1)}, {e(vs,1)}]) {{ {block(vs,d-1,True,gen)} log(w); }}"
        return f"if ({e(vs)}) return {e(vs)};"
    out=["let count = 0, left = 400; const fs = []; var G = 1; let H = 'h'; const ob = { p: 1, q: 'q', get get() { return G++; } };","function id(x) { return x; }", "function add(a, b, c) { return typeof a + typeof b + c; }",
      "function show(x) { return typeof x === 'object' && x ? (Array.isArray(x) ? '[' + x.length + ']' : 'obj') : Object.is(x, -0) ? '-0' : typeof x === 'function' ? 'fn' : typeof x + ':' + String(x); }",
      "function log(...a) { if (count++ < 300) print(a.map(show).join(' ')); }"]
    names=[]
    for f in range(9):
        nm='F%d'%f; ps=['a','b','c'][:r.randrange(0,4)]; vs=list(ps); gen=r.random()<.15; strict=r.random()<.4; body=[]
        for v in ['m','n','o'][:r.randrange(1,4)]: body.append(f"{r.choice(['let','var'])} {v} = {e(vs)};"); vs.append(v)
        if r.random()<.15: body.append("log(arguments.length, arguments[0]);")
        if r.random()<.12 and ps and not strict: body.append("arguments[0] = 9; log(a);")
        for _ in range(r.randrange(2,6)): body.append(s(vs,3,False,gen))
        if names and r.random()<.6: body.append(f"return {r.choice(names)}({', '.join(e(vs) for _ in range(r.randrange(0,4)))});")
        dp=[p+(f' = {e([],1)}' if r.random()<.1 else '') for p in ps]
        if any('=' in p for p in dp): strict=False
        out.append(f"function{'*' if gen else ''} {nm}({', '.join(dp)}) {{ {'`use strict`;'.replace('`',chr(39)) if strict else ''} {' '.join(body)} }}"); names.append(nm)
        for _ in range(3):
            c=f"{nm}({', '.join(e([],1) for _ in range(r.randrange(0,4)))})"
            if gen: out.append(f"left = 60; try {{ let k = 0; for (const x of {c}) {{ log('y', x); if (++k > {r.randrange(1,6)}) break; }} }} catch (x) {{ log('E', x && x.name || x); }}")
            else: out.append(f"left = 60; try {{ log('{nm}', {c if r.random()<.85 else 'new '+c}); }} catch (x) {{ log('E', x && x.name || x); }}")
    out.append("for (const f of fs.slice(0, 20)) { try { log(f()); } catch (x) { log(x.name); } }")
    return '\n'.join(out)

def language(r):
    """Classes, literals, patterns, iterators left early, generators and async functions resumed every way, `with` and `eval`."""
    names = [0]

    def fresh(prefix):
        names[0] += 1
        return f"{prefix}{names[0]}"

    def value(scope, depth, inside=""):
        """An expression; `inside` says what it may do: g yields, a awaits, m has super, p a private name."""
        def v():
            return value(scope, depth - 1, inside)

        def own():
            """One in a function of its own, which neither yields nor awaits for this one."""
            return value(scope, depth - 1)

        kind = r.randrange(6) if depth <= 0 else r.randrange(47)
        special = [k for k, needs in ((20, "g"), (21, "g"), (22, "a"), (24, "m"), (25, "p"), (26, "p"), (47, "m"), (48, "m"), (49, "g")) if needs in inside]

        # What only some functions can do is what few expressions would be, were it left to chance.
        if depth > 0 and special and r.random() < 0.3:
            kind = r.choice(special)

        if kind < 3 and scope:
            return r.choice(scope)
        if kind < 6:
            return r.choice(["0", "1", "-1", "2.5", "NaN", "'s'", "''", "null", "undefined", "true", "[1, 2]", "({ a: 1 })", "7n", "'3'"])
        if kind < 9:
            return f"(tag({v()}) {r.choice(['+', '===', '<', '&&', '||', '??', ','])} {v()})" if r.random() < 0.6 else f"({v()}, {v()})"
        if kind == 9:
            return f"[{v()}, ...it({v()}), {v()}]"
        if kind == 10:
            return f"[, {v()}, , {v()}].length"
        if kind == 11:
            return f"({{ a: {v()}, ['k' + tag({v()})]: {v()}, ...{v()}, get g() {{ return tag(this.a); }}, set g(q) {{ log('set', q); }}, m() {{ return {own()}; }} }})"
        if kind == 12:
            return f"({{ __proto__: base, m() {{ return super.m(tag({own()})); }} }}).m()"
        if kind == 13:
            return f"tag`x${{{v()}}}y${{{v()}}}`"
        if kind == 14:
            return f"delete box[{r.choice(['a', 'b'])!r}]"
        if kind == 15:
            return f"(box[key({v()})] {r.choice(['+=', '??=', '||=', '='])} {v()})"
        if kind == 16:
            return f"f({v()}, ...it({v()}))"
        if kind == 17:
            return f"new C({v()}, ...it({v()})).show()"
        if kind == 18:
            return f"eval({('typeof ' + r.choice(scope or ['box'])) !r})"
        if kind == 19:
            return f"attempt(() => {own()})"
        if kind == 20 and "g" in inside:
            return f"(yield {v()})"
        if kind == 21 and "g" in inside:
            return f"(yield* it({v()}))"
        if kind in (22, 23) and "a" in inside:
            return f"(await {v()})"
        if kind == 24 and "m" in inside:
            return f"super.m({v()})"
        if kind == 25 and "p" in inside:
            return f"(this.#p = {v()})"
        if kind == 26 and "p" in inside:
            return f"(#p in Object({v()}))"
        if kind == 27:
            return f"(typeof {v()})"
        if kind == 28:
            name = fresh("q")
            return f"(({name}, {{ a = {own()} }} = {{}}, ...rest) => tag({name}, a, rest.length))({v()})"
        if kind == 29:
            return f"[...{r.choice(['[3, 4]', 'it(2)', 'new Set([1, 1])'])}].map((x, i) => tag(x) + i).join()"
        if kind == 30:
            return f"(function () {{ return tag(arguments.length, arguments[0]); }})({v()}, {v()})"
        if kind == 31:
            return f"(void {v()})"
        if kind == 32:
            return f"('a' in Object({v()}))"
        if kind == 33:
            return f"attempt(() => {own()} instanceof C)"
        if kind == 34:
            return f"(-({v()}) ? {v()} : {v()})" if r.random() < 0.3 else f"({v()} ? {v()} : {v()})"
        if kind == 35:
            return f"(new.target ? 1 : tag({v()}))" if inside and "a" not in inside else v()
        if kind == 44:
            return f"[(box.a = {v()}), {v()}].map(show).join()"
        if kind == 45:
            return f"tag((box.b = tag({v()})), {v()})"
        if kind == 46:
            return f"(() => {{ for (const x of bad({r.randrange(4)})) {{ {r.choice(['break', 'return 1', 'throw 2'])}; }} }})()" if r.random() < 0.5 else f"(([q] = bad({r.randrange(4)})) => show(q))()"
        if kind == 47:
            return f"(() => super.m({own()}))()"
        if kind == 48:
            return f"[(box.a = tag(1)), (super[{r.choice(["'t'", "key('t' + " + v() + ")"])}] {r.choice(['+=', '??=', '='])} {v()})].map(show).join()"
        if kind == 49:
            return f"[{r.choice(['1', 'box', '(box.a = tag(2))'])}, (yield {v()}), {v()}].map(show).join()"
        return v()

    def statements(scope, depth, inside="", loop=False, count=None):
        lines = []
        scope = list(scope)

        for _ in range(count or r.randrange(2, 5)):
            kind = r.randrange(22) if depth > 0 else r.randrange(6)

            def v(depth=2):
                return value(scope, depth, inside)

            def block(more=(), loop=loop):
                return "{ " + " ".join(statements(scope + list(more), depth - 1, inside, loop)) + " }"

            if kind < 2:
                name = fresh("v")
                lines.append(f"{r.choice(['let', 'var', 'const'])} {name} = {v()};")
                if not lines[-1].startswith("const"):
                    scope.append(name)
            elif kind == 2:
                lines.append(f"log({v()});")
            elif kind == 3 and scope:
                lines.append(f"{r.choice(scope)} = {v()};")
            elif kind == 4:
                one, two, three = fresh("d"), fresh("d"), fresh("d")
                lines.append(f"let [{one}, {two} = {v(1)}, ...{three}] = it({v(1)}); log({one}, {two}, {three}.length);")
                scope += [one, two]
            elif kind == 5:
                one, two = fresh("d"), fresh("d")
                lines.append(f"let {{ a: {one} = {v(1)}, ['b']: {two}, ...{fresh('o')} }} = Object({v(1)}); log({one}, {two});")
                scope += [one, two]
            elif kind < 8:
                name = fresh("i")
                leave = f"if (log({name}) || {v(1)}) {r.choice(['break', 'continue'])};" if r.random() < 0.7 else ""
                lines.append(f"for ({r.choice(['let', 'const', 'var'])} {name} of it({v(1)})) {{ {leave} {block([name], True)} }}")
            elif kind == 8:
                name = fresh("i")
                lines.append(f"for (const {name} in Object({v(1)})) {{ log({name}); {block([], True)} }}")
            elif kind == 9 and "a" in inside:
                name = fresh("i")
                lines.append(f"for await (const {name} of {r.choice(['it(2)', 'later(3)', '[later, 1]'])}) {{ log(typeof {name}); {block([], True)} }}")
            elif kind < 12:
                name = fresh("e")
                final = f" finally {block()}" if r.random() < 0.5 else ""
                lines.append(f"try {{ {block()} {f'throw {v(1)};' if r.random() < 0.6 else ''} }} catch ({name}) {{ log('caught', {name}); {block()} }}{final}")
            elif kind == 12:
                lines.append(f"try {block()} finally {block()}")
            elif kind == 13 and "s" not in inside:
                lines.append(f"with ({{ box: {v(1)}, w: 1 }}) {{ log(w, box); w = {v(1)}; {r.choice(['', 'log(eval(' + repr('typeof w') + '));'])} log([(q0.a = tag(w)), tag(w), f(w, 1)].map(show).join()); }}")
            elif kind == 14 and "s" not in inside:
                name = fresh("x")
                lines.append(f"eval({f'var {name} = 5; let hidden = 6;'!r}); log(attempt(() => {name}++), typeof hidden, [(q0.a = tag({v(1)})), attempt(() => {name}), tag(3)].length); log((q0.b = tag(4)), tag(5), {name});")
            elif kind == 15:
                lines.append(f"if ({v(1)}) {block()} else {block()}")
            elif kind == 16 and loop:
                lines.append(f"if ({v(1)}) {r.choice(['break', 'continue'])};")
            elif kind == 17 and inside:
                lines.append(f"if ({v(1)}) return {v(1)};")
            elif kind == 18:
                name, base = fresh("K"), r.choice(["", " extends C"])
                call = f"super({value(scope, 1)});" if base else ""
                lines.append(
                    f"class {name}{base} {{ #p = {value(scope, 1)}; static s = tag({value(scope, 1)}); static {{ log('static', this.s); }} "
                    f"['f' + 1] = 2; constructor(q) {{ {call} this.q = q; }} "
                    f"m(z) {{ {' '.join(statements(scope, 0, 'smp' if base else 'sp', count=2))} return {value(scope + ['z'], 2, 'smp' if base else 'sp')}; }} "
                    f"get g() {{ return this.#p; }} static has(o) {{ return #p in o; }} "
                    f"*[Symbol.iterator]() {{ yield this.#p; yield this.f1; }} }} "
                    f"log(attempt(() => new {name}({value(scope, 1)}).m({value(scope, 1)})), attempt(() => new {name}(1).g), {name}.has({{}}), attempt(() => [...new {name}()].length));")
            else:
                lines.append(f"log({v()});")

        return lines

    text = [
        "const out = []; let budget = 4000;",
        "function show(x) { if (x === null) return 'null'; const t = typeof x; if (t === 'object') return Array.isArray(x) ? '[' + x.length + ']' : 'object';",
        "  return t === 'function' ? 'function' : t === 'symbol' ? 'symbol' : t[0] + ':' + String(x); }",
        "function log(...xs) { if (--budget < 0) throw new RangeError('budget'); console.log(xs.map(show).join(' ')); }",
        "function tag(x, ...more) { if (--budget < 0) throw new RangeError('budget'); return x && x.raw ? x.raw.join('|') + more.map(show).join() : x; }",
        "function attempt(g) { try { return g(); } catch (e) { return e instanceof Error ? e.name : 'threw'; } }",
        "function key(x) { return { toString() { log('key'); return String(show(x)); } }; }",
        "function* it(n) { try { for (let i = 0; i < (n | 0) % 4 + 2; i++) log('sent', yield i); return 'end'; } finally { log('closed'); } }",
        "async function* later(n) { try { for (let i = 0; i < n; i++) yield i; } finally { log('later closed'); } }",
        "function bad(n) { return { [Symbol.iterator]() { return { next() { return { value: n, done: false }; }, return() { log('return', n);"
        " if (n === 0) throw new TypeError('no'); return n === 1 ? 1 : {}; } }; } }; }",
        "var q0 = {}; const base = { m(x) { return ['base', x].length; } }; var box = { a: 1, b: { c: 2 } };",
        "function f(a, b = tag(a), ...c) { return c.length ? tag(b, a) : arguments.length; }",
        "class C { constructor(a, b) { this.a = a; this.b = b; this.t = new.target === C; } m(x) { return tag(x); } show() { return show(this.a) + show(this.b) + this.t; } }",
    ]

    for index in range(r.randrange(2, 4)):
        kind = r.choice(["g", "g", "a", "ag", "s"])
        head = {"g": "function* ", "a": "async function ", "ag": "async function* ", "s": "function "}[kind]
        strict = "'use strict'; " if r.random() < 0.4 else ""
        inside = kind + ("s" if strict and kind != "s" else "") if kind != "s" else ("s" if strict else "n")
        parameter = f", b = {value(['a'], 1)}" if not strict else ", b"
        body = " ".join(statements(["a", "b"], 3, inside, count=r.randrange(3, 6)))
        text.append(f"{head}F{index}(a{parameter}) {{ {strict}{body} return {value(['a', 'b'], 1, inside)}; }}")

        if kind == "g":
            text.append(
                f"for (const how of ['next', 'throw', 'return', 'spread']) {{ log(how); attempt(() => {{ const g = F{index}(how, 2); if (how === 'spread') return log([...g].length);"
                f" let s = g.next(); for (let i = 0; i < 12 && !s.done; i++) {{ log(s.value); s = i === 1 ? g[how]('sent') : g.next(i); }} log(s.value, s.done); }}); }}")
        elif kind == "s":
            text.append(f"for (const x of [0, 'p', undefined]) log(attempt(() => F{index}(x)), attempt(() => F{index}.call(1, x, 2)));")
        elif kind == "a":
            text.append(f"for (const x of [1, 'p']) F{index}(x, 2).then(x => log('then', x), e => log('reject', e instanceof Error ? e.name : e));")
        else:
            text.append(
                f"(async () => {{ for (const how of ['next', 'throw', 'return']) {{ try {{ const g = F{index}(how, 2); let s = await g.next();"
                f" for (let i = 0; i < 8 && !s.done; i++) {{ log(s.value); s = await (i === 1 ? g[how]('sent') : g.next(i)); }} log(s.value, s.done); }}"
                f" catch (e) {{ log('rejected', e instanceof Error ? e.name : e); }} }} }})();")

    return "\n".join(text) + "\n"

def closures(r):
    """Functions that keep each other's variables, are kept by objects and the library, and are called with too few and too many arguments, deep and through throws."""
    names = [0]

    def fresh(prefix):
        names[0] += 1
        return f"{prefix}{names[0]}"

    def value(scope, calls, depth):
        def v():
            return value(scope, calls, depth - 1)

        kind = r.randrange(5) if depth <= 0 else r.randrange(26)

        if kind < 3 and scope:
            return r.choice(scope)
        if kind < 5:
            return r.choice(["0", "1", "-2", "0.5", "'s'", "undefined", "null", "true", "[1, 2]", "7n"])
        if kind < 8:
            return f"({v()} {r.choice(['+', '-', '*', '===', '<', '&&', '||', ','])} {v()})"
        if kind < 14 and calls:
            return f"call({r.choice(calls)}, {', '.join(v() for _ in range(r.randrange(4)))})"
        if kind < 16 and calls:
            return f"{r.choice(calls)}({', '.join(v() for _ in range(r.randrange(5)))})"
        if kind == 16:
            name = fresh("p")
            return f"(({name}, {name}b) => tag({value(scope + [name, name + 'b'], calls, depth - 1)}))({v()})"
        if kind == 17:
            return f"[{v()}, {v()}, {v()}].map(function (x, i) {{ return tag({value(scope + ['x', 'i'], calls, depth - 1)}); }}).map(show).join()"
        if kind == 18:
            return f"new Maker({v()}, {v()}).get({v()})"
        if kind == 19:
            return f"keep({v()})"
        if kind == 20:
            return f"[3, 1, 2].sort((x, y) => (tag({v()}), x - y)).join()"
        if kind == 21:
            return f"table.get({v()} === 1 ? 'a' : 'b')({v()})"
        if kind == 22:
            return f"attempt(() => {v()})"
        if kind == 23:
            return f"down({r.randrange(1, 60)}, () => {v()})"
        if kind == 24:
            return f"attempt(() => {{ throw {v()}; }})"
        return v()

    def body(scope, calls, depth, strict):
        lines, scope, calls = [], list(scope), list(calls)

        for _ in range(r.randrange(2, 6)):
            kind = r.randrange(18)

            if kind < 4:
                name = fresh("v")
                lines.append(f"{r.choice(['let', 'var', 'let'])} {name} = {value(scope, calls, 2)};")
                scope.append(name)
            elif kind < 7 and depth > 0:
                name, parameters = fresh("f"), [fresh("a") for _ in range(r.randrange(4))]
                inner = body(scope + parameters, calls + ([name] if r.random() < 0.2 else []), depth - 1, strict)
                shape = r.randrange(4)
                if shape == 0:
                    lines.append(f"function {name}({', '.join(parameters)}) {{ if (--budget < 0) return 0; {inner} }}")
                elif shape == 1:
                    lines.append(f"const {name} = ({', '.join(parameters)}) => {{ if (--budget < 0) return 0; {inner} }};")
                elif shape == 2:
                    lines.append(f"const {name} = function ({', '.join(parameters)}) {{ if (--budget < 0) return 0; log(show(this) , arguments.length); {inner} }};")
                else:
                    lines.append(f"const {name} = {{ m({', '.join(parameters)}) {{ if (--budget < 0) return 0; {inner} }} }}.m;")
                calls.append(name)
            elif kind < 9 and scope:
                lines.append(f"{r.choice(scope)} {r.choice(['=', '+=', '='])} {value(scope, calls, 2)};" if r.random() < 0.8 else f"log({r.choice(scope)});")
            elif kind == 9:
                name = fresh("i")
                lines.append(f"for (let {name} = 0; {name} < {r.randrange(1, 5)}; {name}++) {{ later.push(() => {name} + {value(scope, [], 1)}); {name} += {r.choice(['0', '0', '1'])}; }}")
            elif kind == 10:
                name = fresh("o")
                lines.append(f"const {name} = {{ n: {value(scope, calls, 1)}, self: null, back: () => {name} }}; {name}.self = {name}; table.set({r.choice(['name', chr(39) + 'c' + chr(39)])}, {name}.back);".replace("name,", "'d',"))
            elif kind == 11:
                lines.append(f"try {{ log({value(scope, calls, 2)}); throw {value(scope, calls, 1)}; }} catch (e) {{ later.push(() => e); }} finally {{ log({value(scope, calls, 1)}); }}")
            elif kind == 12 and scope:
                lines.append(f"later.push(() => {{ {r.choice(scope)} = {value(scope, [], 1)}; return {r.choice(scope)}; }});")
            elif kind == 14:
                # Only the library holds the way to it, and it stands in scopes that nothing else names.
                name = fresh("h")
                lines.append(f"{{ let {name} = deep({value(scope, calls, 1)})({value(scope, calls, 1)}); later.push(() => {name}()); }}")
            elif kind == 13:
                lines.append(f"for (const g of spill({value(scope, calls, 1)})) log(g());")
            else:
                lines.append(f"log({value(scope, calls, 2)});")

        lines.append(f"return {r.choice(calls) if calls and r.random() < 0.3 else value(scope, calls, 2)};")
        return " ".join(lines)

    text = [
        "let budget = 900, lines = 0; const later = [], kept = [], table = new Map([['a', x => x], ['b', (x, y) => y]]);",
        "function show(x) { return x === null ? 'null' : typeof x === 'object' ? (Array.isArray(x) ? 'array' + x.length : 'object') : typeof x === 'function' ? 'function' + x.length : typeof x + ':' + String(x); }",
        "function log(...xs) { if (lines++ < 400) print(xs.map(show).join(' ')); }",
        "function tag(x) { return x; }",
        "function attempt(g) { try { return g(); } catch (e) { return e instanceof Error ? e.name : e; } }",
        "function call(g, a, b, c) { return --budget < 0 ? 0 : typeof g === 'function' ? attempt(() => g(a, b, c)) : 'no'; }",
        "function keep(x) { kept.push(() => x); if (kept.length > 20) kept.shift(); return kept[0](); }",
        "function down(n, g) { return n === 0 ? g() : down(n - 1, g); }",
        "function deep(a) { let b = [a]; return function (c) { let d = [c, b]; return () => show(a) + show(b[0]) + show(c) + show(d[1][0]); }; }",
        "function* spill(x) { let n = 0; const up = () => { n++; return x; }; yield up; yield () => n; try { yield up; } finally { log(n); } }",
        "function Maker(a, b) { let hidden = a; this.get = function (c) { const old = hidden; hidden = c; return b === undefined ? old : b; }; if (a === 0) return { get: () => 'other' }; }",
    ]

    for index in range(r.randrange(2, 5)):
        strict = r.random() < 0.4
        parameters = ["a", "b", "c"][:r.randrange(4)]
        # The legacy members a sloppy function answers while it runs, more arguments than it names among them.
        legacy = "'use strict';" if strict else f"log(F{index}.arguments.length, F{index}.arguments[0], F{index}.arguments[3], F{index}.caller);" if r.random() < 0.6 else ""
        text.append(f"function F{index}({', '.join(parameters)}) {{ {legacy} {body(parameters, [f'F{at}' for at in range(index)], 2, strict)} }}")
        for _ in range(3):
            text.append(f"budget = 300; log(attempt(() => {r.choice(['', 'new '])}F{index}({', '.join(value([], [], 1) for _ in range(r.randrange(5)))})));")

    text.append("for (let i = 0; i < later.length && i < 40; i++) { budget = 50; log(attempt(later[i])); } log(kept.length, later.length);")
    return "\n".join(text) + "\n"

def objects(r):
    """The same few instructions over objects of many layouts, whose prototypes, layouts, elements and attributes change between one access and the next."""
    keys = ["a", "b", "c", "d", "e"]

    def some():
        return f"pool[{r.randrange(24)} % pool.length]"

    def plain():
        return r.choice(["0", "1", "-3", "2.5", "'s'", "undefined", "null", "true", "[4]", "n", "n * 2", "show(n)", "() => n", some()])

    def index():
        return r.choice(["0", "1", "2", "3", "n", "n", "n + 1", "-1", "1.5", "'1'", "7", "40"])

    def made():
        chosen = r.sample(keys, r.randrange(0, 5))
        kind = r.randrange(13)

        if kind < 3:
            return "{ " + ", ".join(f"{key}: {plain()}" for key in chosen) + " }"
        if kind < 5:
            return f"new {r.choice(['One', 'Two', 'Kind', 'Sub'])}({plain()}, {plain()})"
        if kind == 5:
            return f"Object.create({r.choice(['null', some(), 'One.prototype', 'pool[0]'])})"
        if kind == 6:
            return "[" + ", ".join(r.choice(["", plain(), plain(), plain()]) for _ in range(r.randrange(0, 6))) + "]"
        if kind == 7:
            return f"new {r.choice(['Uint8Array', 'Int16Array', 'Float64Array', 'Uint8ClampedArray', 'Float32Array', 'Uint32Array'])}({r.choice(['4', '[1, 2, 300]', '0', 'shared'])})"
        if kind == 8:
            return f"Object.assign(function (x) {{ return x; }}, {{ a: {plain()}, b: 2 }})"
        if kind == 9:
            return "{ get a() { return tick('get'); }, set a(v) { tick('set'); }, b: 1, m() { return this.b; } }"
        if kind == 10:
            return f"make({plain()}, {plain()})"
        if kind == 11:
            return "{ " + ", ".join(f"{key}: {plain()}" for key in chosen) + f", __proto__: {some()} }}"
        return f"Object.{r.choice(['freeze', 'seal', 'preventExtensions'])}({{ a: 1, b: {plain()} }})"

    def access(target):
        key, kind = r.choice(keys), r.randrange(17)

        if kind < 4:
            return f"log(get_{key}({target}));"
        if kind < 7:
            return f"set_{key}({target}, {plain()});"
        if kind < 9:
            return f"log(at({target}, {index()}));"
        if kind < 11:
            return f"put({target}, {index()}, {plain()});"
        if kind == 11:
            return f"log(long({target}), way({target}));"
        if kind == 12:
            return f"log(same({target}, {some()}), same({target}, {target}), none({target}), {target} ? 1 : 2);"
        if kind == 13:
            return f"log(total({target}));"
        if kind == 14:
            return f"log(Object.keys(fill({target}, {r.randrange(1, 9)})).join());"
        if kind == 15:
            return f"g_{r.choice('xyz')} = {plain()}; log(g_x, g_y, g_z, l_u);"
        return f"l_u = {plain()}; log(l_u, l_k);"

    def change():
        target, other, key, kind = some(), some(), r.choice(keys), r.randrange(27)

        # An array this long lies in memory of its own, and is let go of with it.
        if r.random() < 0.01:
            return f"if (n < 2) {{ junk = Array.from({{ length: {r.choice([65536, 70000, 200000])} }}, (_, i) => i); log(long(junk), at(junk, 65535)); junk = null; }}"
        spot = r.randrange(24)

        if kind < 4:
            return f"pool[{spot} % pool.length] = {made()};"
        if kind < 6:
            return f"attempt(() => Object.setPrototypeOf({target}, {r.choice(['null', other, 'One.prototype', 'Object.prototype', '{ a: 9 }'])}));"
        if kind < 9:
            return f"attempt(() => delete {target}.{key});"
        if kind == 9:
            return f"attempt(() => Object.defineProperty({target}, '{key}', {{ get() {{ return tick('g{key}'); }}, configurable: true, enumerable: {r.choice(['true', 'false'])} }}));"
        if kind == 10:
            return f"attempt(() => Object.defineProperty({target}, '{key}', {{ value: {plain()}, writable: {r.choice(['true', 'false'])}, configurable: {r.choice(['true', 'true', 'false'])} }}));"
        if kind == 11:
            return f"attempt(() => Object.defineProperty({target}, {r.choice(['0', '1', '2'])}, {{ {r.choice(['get() { return 5; }, set(v) { tick(9); }', 'value: 6', 'value: 7, writable: true, configurable: true, enumerable: true'])} }}));"
        if kind == 12:
            return f"attempt(() => Object.{r.choice(['freeze', 'seal', 'preventExtensions'])}({target}));"
        if kind < 15:
            return f"attempt(() => {{ {r.choice(['One', 'Two', 'Kind', 'Sub'])}.prototype.{key} = {plain()}; }});"
        if kind == 15:
            return f"{r.choice(['One', 'Two'])}.prototype = {r.choice([target, '{ e: 5, m() { return 3; } }', 'null', 'Two.prototype'])};"
        if kind == 16:
            return f"attempt(() => {{ {target}.length = {r.choice(['0', '1', '2', '5'])}; }});"
        if kind == 17:
            return f"Array.prototype[{r.choice(['2', '3', '7'])}] = {r.choice(['undefined', '77'])}; {r.choice(['', 'delete Array.prototype[3]; delete Array.prototype[2]; delete Array.prototype[7];'])}"
        if kind == 18:
            return f"attempt(() => Object.prototype.{key} = {plain()}); if ({r.randrange(2)}) delete Object.prototype.{key};"
        if kind == 19:
            return f"held.push({target}); if (held.length > 6) held.shift(); table.set({other}, {target}); weak.set({target}, {other} || 1);"
        if kind == 20:
            return f"pool[{spot} % pool.length] = held.length ? held[n % held.length] : table.get({target}) || {{ a: 1 }};"
        if kind == 21:
            return f"log(weak.has({target}), show(weak.get({target})), show(new WeakRef({target}).deref()));"
        if kind == 22:
            return f"attempt(() => {{ const b = {target}.buffer; if (b) b.transfer(); }});"
        if kind == 23:
            return f"if (Array.isArray({target})) log({target}.{r.choice(['push(n, 1)', 'pop()', 'splice(1, 1).length', 'reverse().length', 'concat([n]).length', 'map(show).join()', 'fill(n).length', 'shift()', 'unshift(3)', 'sort().length'])});"
        if kind == 24:
            return f"for (let w = 0; w < {r.choice(['5', '60', '400'])}; w++) junk = {{ a: junk && junk.b, b: [w, junk && w], c: () => w }}; junk = null;"
        if kind == 25:
            return f"Object.defineProperty(globalThis, 'g_{r.choice('xyz')}', {{ {r.choice(['get() { return tick(1); }, set(v) { tick(2); }', 'value: 4, writable: true', 'value: 5, writable: false'])}, configurable: true }});"
        return f"attempt(() => {{ const s = Symbol.for('q'); {target}[s] = {plain()}; log(show({target}[s])); }});"

    def story():
        """An instruction gets used to something, that something changes, and the instruction is met again."""
        key, warm, kind = r.choice(keys), r.choice([2, 3, 5]), r.randrange(10)
        again = f"for (let w = 0; w < {warm}; w++) "

        if kind == 0:
            turn = r.choice([f"q.{key} = {plain()}", f"p.{key} = {plain()}", f"delete p.{key}", f"Object.setPrototypeOf(q, {{ {key}: {plain()} }})", "Object.setPrototypeOf(o, null)",
                             f"Object.defineProperty(q, '{key}', {{ get() {{ return tick('q'); }} }})", f"o.{key} = {plain()}", f"Object.prototype.{key} = 6; delete p.{key}"])
            return f"{{ const p = {{ {r.choice([key, 'z'])}: {plain()} }}, q = Object.create(p), o = Object.create(q); o.y = 1; {again}log(get_{key}(o)); {turn}; {again}log(get_{key}(o)); delete Object.prototype.{key}; }}"
        if kind == 1:
            closed = r.choice(["Object.freeze", "Object.seal", "Object.preventExtensions"])
            return f"{{ {again}set_{key}({{ y: w }}, w); const o = {closed}({{ y: 1 }}); set_{key}(o, 2); log(Object.keys(o).join(), o.{key}); }}"
        if kind == 2:
            return f"{{ const p = {{ y: 1 }}, o = Object.create(p); {again}set_{key}({{ y: w }}, w); {again}log(get_{key}(o)); set_{key}(p, 7); log(get_{key}(o)); }}"
        if kind == 3:
            define = r.choice(["Object.defineProperty(Array.prototype, warm + late, { set(v) { tick(1); }, configurable: true })", "Object.defineProperty(Array.prototype, warm + late, { value: 1, writable: false, configurable: true })",
                               "Object.preventExtensions(a)", "Object.defineProperty(a, 'length', { writable: false })", "a.length = 9", "Object.setPrototypeOf(a, new Proxy([], { set() { tick(2); return true; } }))"])
            return f"{{ const a = [], warm = {warm}, late = {r.randrange(3)}; for (let w = 0; w < warm; w++) put(a, w, w); {define}; put(a, warm, 9); put(a, warm + 1, 8); put(a, warm + 2, 7); log(a.length, a.map(show).join(), ticks); delete Array.prototype[warm + late]; }}"
        if kind == 4:
            of = r.choice(["Uint8Array", "Float64Array", "Int32Array"])
            return f"{{ const b = new ArrayBuffer(16), u = new {of}(b); u[1] = 5; {again}log(at(u, 1), long(u)); b.transfer(); junk = new {of}(2); log(at(u, 1), long(u)); put(u, 1, 3); log(at(u, 1)); }}"
        if kind == 5:
            return f"{{ function K(a) {{ this.a = a; }} K.prototype.b = 1; {again}log(new K(w).b); {again}held[w % 5] = born(K, w); K.prototype = {r.choice(['{ b: 2 }', 'null', 'One.prototype'])}; log(born(K, 1).b, born(K, 2) instanceof One); }}"
        if kind == 6:
            return f"{{ const o = {{ y: 0, {key}: 1 }}; {again}set_{key}(o, w); Object.defineProperty(o, '{key}', {{ writable: false }}); set_{key}(o, 9); log(o.{key}); {again}{{ const n = {{ y: 0, {key}: 1 }}; set_{key}(n, w); log(n.{key}); }} }}"
        if kind == 7:
            return f"{{ const c = new Uint8ClampedArray(3); {again}{{ put(c, w % 3, w + {r.choice(['0.5', '1.5', '253.5', '-1.2', '1e10'])}); log(at(c, w % 3)); }} }}"
        if kind == 8:
            # A field is added so often that the instruction knows where to, and then something up the chain answers for its name.
            answers = r.choice(["set(v) { tick(show(v)); }", "get() { return 5; }", "value: 1, writable: false", "value: 2, writable: true"])
            return f"{{ const p = {{ {r.choice(['', 'x: 1'])} }}; {again}{{ const o = Object.create(p); o.y = w; set_{key}(o, w); log(Object.keys(o).join()); }} Object.defineProperty(p, '{key}', {{ {answers}, configurable: true }}); {again}{{ const o = Object.create(p); o.y = w; set_{key}(o, 9); log(Object.keys(o).join(), o.{key}, ticks); }} }}"
        # Only the library holds it, by what is above it, while enough is made for a collection.
        return f"(() => {{ const s = Symbol('s'), o = {{ y: {{ z: 1 }} }}; o.y[s] = 5; o.y.w = o; table.set('deep', o); }})(); if (n < 2) for (let w = 0; w < {r.choice([3, 90])}; w++) junk = [new Array(400).fill(w).map(x => ({{ x }})), junk && 1]; {{ const o = table.get('deep'), s = Object.getOwnPropertySymbols(o.y)[0]; log(show(table.get('deep').y[s]), table.get('deep').y.w === o); }}"

    text = [
        "var g_x = 1, g_y = 2, g_z; let l_u = 3; const l_k = 'k'; let lines = 0, ticks = 0, junk = null; const held = [], table = new Map(), weak = new WeakMap(), shared = new ArrayBuffer(16);",
        "function show(x) { return x === null ? 'null' : typeof x === 'object' ? (Array.isArray(x) ? 'array' + x.length : 'object') : typeof x === 'function' ? 'function' + x.length : typeof x + ':' + (Object.is(x, -0) ? '-0' : String(x)); }",
        "function log(...xs) { if (lines++ < 700) print(xs.map(show).join(' ')); }",
        "function tick(x) { return x + ++ticks; }",
        "function attempt(g) { try { return g(); } catch (e) { log(e instanceof Error ? e.name : e); } }",
        "function One(a, b) { this.a = a; this.b = b; } One.prototype.m = function () { return this.a; };",
        "function Two(a) { this.c = a; if (a) this.d = 1; else this.e = 2; } Two.prototype = Object.create(One.prototype); Two.prototype.b = 'up';",
        "class Kind { a = 1; constructor(b) { this.b = b; } get c() { return this.b; } set c(v) { this.b = v; } m() { return this.a; } } class Sub extends Kind { d = 4; m() { return super.m(); } }",
        "function make(v, w) { const o = { a: v, b: w }; o.c = v; if (w) o.d = w; return o; }",
        "function born(K, a) { return new K(a); }",
        "function at(o, i) { return o[i]; } function put(o, i, v) { try { o[i] = v; } catch (e) { log(e.name); } } function long(o) { return o.length; }",
        "function way(o) { try { return o.m ? o.m() : 'none'; } catch (e) { return e.name; } } function same(o, p) { return o === p; } function none(o) { return o == null; }",
        "function total(o) { let t = 0; for (let i = 0; i < o.length && i < 50; i++) t += o[i]; return t; } function fill(o, k) { try { for (let i = 0; i < k; i++) o[i] = i; } catch (e) { log(e.name); } return o; }",
    ]

    for key in keys:
        strict = r.choice(["", "'use strict'; "])
        text.append(f"function get_{key}(o) {{ return o.{key}; }} function set_{key}(o, v) {{ {strict}try {{ o.{key} = v; }} catch (e) {{ log(e.name); }} }}")

    text.append("const pool = [{ a: 1 }, new One(1, 2), [1, 2, 3], { b: 1, a: 2 }, new Sub(3), new Uint8Array(4), new Two(1)];")

    for number in range(r.randrange(2, 5)):
        lines = []

        for _ in range(r.randrange(8, 22)):
            target = some()
            lines.append(story() if r.random() < 0.15 else change() if r.random() < 0.35 else access(target))
            if r.random() < 0.2:
                lines.append(f"for (const o of pool) {{ {access('o')} }}")

        text.append(f"function round{number}(n) {{\n  " + "\n  ".join(lines) + "\n}")
        text.append(f"for (let n = 0; n < {r.choice([2, 3, 6, 40])}; n++) attempt(() => round{number}(n));")

    text.append("lines = 0; for (const o of pool) attempt(() => log(o, Object.getOwnPropertyNames(o).join(), o.a, o.b, o.length));")
    return "\n".join(text) + "\n"

def texts(r):
    """Texts made longer, cut, read by the unit and compared; the library's functions, called from places that got used to them while the program replaces them; and calls through `call` and `apply`."""
    def text():
        return r.choice(["'a'", "''", "'abc'", "'b'", "'\\u00e9'", "'\\u0100z'", "'\\ud83d\\ude00'", "s", "s", "t", "u", "u", "long", "long", "'ab' + s", "s.slice(1)", "String(n)", "pool[n % pool.length]"])

    def number():
        return r.choice(["0", "1", "-1", "2", "0.5", "-0.5", "1.5", "-2.5", "-0", "NaN", "1e10", "4503599627370495.5", "0.49999999999999994", "n", "n", "n / 2", "-n", "97 + n", "255", "256", "s.length", "Infinity"])

    def any():
        return r.choice([text(), number(), "undefined", "null", "'7'", "true", "[3]", "{ valueOf() { log('v'); return 2.5; } }", "{ toString() { log('w'); return 'b'; } }", "9n"])

    places = {
        "floor": "(a) => Math.floor(a)", "ceil": "(a) => Math.ceil(a)", "trunc": "(a) => Math.trunc(a)", "round": "(a) => Math.round(a)", "sqrt": "(a) => Math.sqrt(a)", "abs": "(a) => Math.abs(a)",
        "max": "(a, b) => Math.max(a, b)", "min": "(a, b) => Math.min(a, b)", "max3": "(a, b) => Math.max(a, b, 1)", "min0": "() => Math.min()", "sin": "(a) => Math.sin(a) > 0",
        "unit": "(a, b) => a.charCodeAt(b)", "one": "(a, b) => a.charAt(b)", "none": "(a) => a.charCodeAt()", "of": "(a) => String.fromCharCode(a)", "by": "(a, b) => a[b]", "long_": "(a) => a.length",
        "same": "(a, b) => a === b", "other": "(a, b) => a !== b", "like": "(a, b) => a == b", "is": "(a) => a === 'abc' ? 1 : 2", "jump": "(a, b) => { if (a != b) return 'no'; return 'yes'; }",
        "add": "(a, b) => a + b", "cut": "(a, b) => a.substring(b, b + 3)", "find": "(a, b) => a.indexOf(b)", "push": "(a, b) => list(a).push(b)", "pop": "(a) => list(a).pop()", "both": "(a, b) => list(a).push(b, a)",
        "call": "(a, b) => on(a).call(b, a)", "call0": "(a) => on(a).call()", "apply": "(a, b) => on(a).apply(b, [a, b])", "apply1": "(a, b) => on(a).apply(b, { length: 2, 0: a, get 1() { return tick(); } })",
        "pass": "function (a, b) { return on(a).apply(this, arguments); }", "wrote": "function (a, b) { const f = on(a); a = b; return f.apply(this, arguments); }",
        "kept": "function (a, b) { 'use strict'; const f = on(a); a = b; return f.apply(this, arguments); }", "own": "(a) => fs[a & 3].k", "up": "(a) => a.toUpperCase()",
    }
    first = {"unit", "one", "none", "by", "long_", "cut", "find", "up", "add", "same", "other", "like", "is", "jump"}
    owner = {"floor": "Math", "ceil": "Math", "trunc": "Math", "round": "Math", "sqrt": "Math", "abs": "Math", "max": "Math", "min": "Math", "sin": "Math", "charCodeAt": "String.prototype", "charAt": "String.prototype",
             "fromCharCode": "String", "push": "Array.prototype", "pop": "Array.prototype", "indexOf": "String.prototype", "call": "Function.prototype", "apply": "Function.prototype", "toUpperCase": "String.prototype"}

    def ask():
        name = r.choice(list(places))
        left = (text() if r.random() < 0.85 else any()) if name in first else (number() if r.random() < 0.75 else any())
        right = text() if name in ("same", "other", "like", "jump", "add", "find") and r.random() < 0.8 else number() if r.random() < 0.8 else any()
        return f"log(attempt(() => {name}({left}, {right})));"

    def change():
        kind, name = r.randrange(15), r.choice(list(owner))

        # More arguments than a call that is written out can pass.
        if r.random() < 0.03:
            return f"if (n < 2) log(attempt(() => on({r.randrange(4)}).apply(null, Array.from({{ length: {r.choice([255, 256, 3000, 40000])} }}, (_, i) => i))));"

        if kind < 3:
            return f"{owner[name]}.{name} = {r.choice(['mine', 'old.' + name, '5', 'old.' + r.choice(list(owner))])}; try {{ {'; '.join(ask() for _ in range(2))} }} finally {{ {owner[name]}.{name} = old.{name}; }}"
        if kind < 6:
            return f"{r.choice(['long', 'long', 's', 'u'])} += {r.choice([text(), number(), 'long', any()])}; if (long.length > 3000) long = long.slice(0, 280); if (s.length + u.length > 3000) s = u = 'abc';"
        if kind == 6:
            return f"pool.push({text()}); if (pool.length > 9) pool.shift(); t = pool[0];"
        if kind == 7:
            return f"for (let i = 0; i < {r.choice(['4', '40', '300'])}; i++) {{ long += of(97 + i % 26); junk = [junk && 1, long]; }} log(long.length, unit(long, long.length - 2));"
        if kind == 8:
            return f"fs[{r.randrange(4)}].k = {any()}; log(own({r.randrange(4)}));"
        if kind == 9:
            return f"{{ const a = long + 'x', b = long + {text()}, c = long + 'x'; log(same(a, c), same(a, b), a.length - b.length, one(b, b.length - 1), one(a, a.length - 1)); }}"
        if kind == 10:
            return f"table.set({text()}, n); log(table.get({text()}), table.has(long));"
        if kind == 11:
            return f"{{ let deep = 0; const down = {r.choice(['() => { deep++; down(); }', '() => { deep++; down.call(null); }', '() => { deep++; down.apply(null, [1, 2]); }'])}; try {{ down(); }} catch (e) {{ log(e.name, deep); }} }}"
        if kind == 12:
            return f"for (let i = 0; i < {r.choice([4, 12])}; i++) log(pass(i, {text()}), wrote(i, {any()}, n), kept(i, {any()}, n), pass());"
        # The place got used to the list, and then something the list inherits from has a setter where the next element would go.
        if kind == 13:
            at = r.randrange(4)
            return f"{{ const a = list({at}), at = a.length + 2; Object.defineProperty(Array.prototype, at, {{ set(v) {{ log('set', at, v); }}, configurable: true }}); try {{ for (let i = 0; i < 4; i++) log(attempt(() => push({at}, {number()})), a.length, a.hasOwnProperty(at)); }} finally {{ delete Array.prototype[at]; }} }}"
        return f"let h{r.randrange(10 ** 6)} = 0; for (let i = 0; i < long.length; i++) h = (h * 31 + unit(long, i)) % 65521; log(h);"

    text_ = [
        "let lines = 0, ticks = 0, junk = null, h = 0, s = 'abc', t = 'q', u = '', long = 'x'.repeat(270); const pool = ['p', 'abc', 'ab'], table = new Map(), lists = [[], [1, 2], [1, , 3], Object.freeze([1])];",
        "function show(x) { return x === null ? 'null' : typeof x === 'object' ? (Array.isArray(x) ? 'array' + x.length : 'object') : typeof x === 'function' ? 'function' : typeof x + ':' + (Object.is(x, -0) ? '-0' : typeof x === 'string' && x.length > 40 ? x.length + x.slice(-9) : String(x)); }",
        "const join = Array.prototype.join, map = Array.prototype.map; function log(...xs) { if (lines++ < 500) print(xs.map(show).join(' ')); }",
        "function attempt(g) { try { return g(); } catch (e) { return e instanceof Error ? e.name : e; } } function tick() { return ++ticks; } function mine(a, b) { return 'mine' + arguments.length + typeof a; }",
        "function list(a) { return lists[(a >>> 0) % lists.length]; } const fs = [function (a, b) { return show(a) + show(b) + arguments.length; }, function (a) { 'use strict'; return show(this) + show(a); }, (a, b, c) => show(a) + show(c), class { static k = 1; }];",
        "function on(a) { return fs[(a >>> 0) % 4]; }",
        "const old = { " + ", ".join(f"{name}: {on}.{name}" for name, on in owner.items()) + " };",
    ]
    text_ += [f"const {name} = {body};" for name, body in places.items()]

    for number_ in range(r.randrange(2, 5)):
        lines = [change() if r.random() < 0.3 else ask() for _ in range(r.randrange(10, 26))]
        text_.append(f"function round{number_}(n) {{\n  " + "\n  ".join(lines) + "\n}")
        text_.append(f"for (let n = 0; n < {r.choice([2, 3, 6, 30])}; n++) attempt(() => round{number_}(n));")

    text_.append("lines = 0; log(long.length, s, t, u, ticks); for (const a of lists) log(a.length, a[0], a[a.length - 1]);")

    # What must not wait for a lucky seed: both zeros, and each function replaced halfway through what has got used to it, by one of the program's and by another of the library's.
    text_.append("for (let n = 0; n < 3; n++) for (const [a, b] of [[0, -0], [-0, 0], [-0, -0], [NaN, 0], [0.5, -0.5]]) log(max(a, b), min(a, b), round(a), ceil(b));")
    uses = {name: f"{name}(n + 0.5, 1)" for name, on in owner.items() if on == "Math"} | {
        "charCodeAt": "unit('abcd', n)", "charAt": "one('abcd', n)", "fromCharCode": "of(97 + n)", "push": "push(1, n)", "pop": "pop(1)", "indexOf": "find('abcd', 'c')", "toUpperCase": "up('ab')",
        "call": "call(0, n)", "apply": "[apply(0, n), pass(0, n)].join()"}
    others = {"floor": "ceil", "charCodeAt": "charAt", "fromCharCode": "abs", "push": "pop", "pop": "push", "call": "apply", "apply": "call"}
    text_ += [
        f"lines = 0; for (let n = 0; n < 5; n++) {{ if (n === 2) {on}.{name} = mine; if (n === 3) {on}.{name} = old.{others.get(name, 'floor' if on == 'Math' else 'charCodeAt')}; "
        f"try {{ log(attempt(() => {uses[name]})); }} finally {{ {on}.{name} = old.{name}; }} }}" for name, on in owner.items()]
    return "\n".join(text_) + "\n"

def patterns(r):
    """Regular expressions, whose code the native form writes itself: every way the library asks one, over one another and with functions that ask others."""
    atoms = ["a", "b", "c", "x", r"\d", r"\w", r"\s", "[a-c]", "[^b]", ".", r"\b", r"\B", "ab", r"[\w-]", "\u00e9", r"\W", "K", "\u00df", "[^\\d\\s]", r"\u{1F600}", "[k\u017f]", "^", "$"]

    # What the flag `v` reads, a class of strings among it, and not every class above.
    sets = ["a", "b", r"\d", "[a-c]", "[^b]", ".", r"[\q{abc|ab|K}x]", r"[\w&&[^a]]", r"[\q{ab|b|}]", r"[[a-c]--b]", r"\p{L}", "\u00df"]

    def one(depth=0, atoms=atoms):
        kind = r.random()

        if depth > 3 or kind < .4:
            return r.choice(atoms)

        inner = lambda: one(depth + 1, atoms)

        if kind < .55:
            return inner() + inner()
        if kind < .65:
            return f"(?:{inner()}|{inner()})"
        if kind < .75:
            return f"({inner()})"
        if kind < .9:
            return f"(?:{inner()}){r.choice(['*', '+', '?', '{1,3}', '*?', '+?', '{2}', '{0,2}?'])}"
        if kind < .95:
            return f"{r.choice(['(?=', '(?!', '(?<=', '(?<!'])}{inner()})"

        return f"({inner()})\\1"

    many = r.randrange(2, 7)
    made = []

    for number in range(many):
        flags = "".join(sorted({r.choice(["", "g", "i", "m", "s", "y", "u", "d"]) for _ in range(3)}))
        strings = r.random() < .2
        pattern = one(0, sets) + one(0, sets) if strings else one() + one()

        if strings:
            flags = "".join(sorted({*flags, "v"} - {"u"}))

        # What says a character by its number needs the flag that reads it so, and may then not escape what has no meaning.
        if "u{" in pattern and "u" not in flags:
            flags += "u"

        made.append(f"const r{number} = /{pattern}/{flags};")

    subject = "".join(r.choice(["a", "b", "c", "x", "1", "2", " ", "-", "\u00e9", "K", "k", "\u00df", "\\n", "\U0001f600", "ab", "abc", "\\ud83d"]) for _ in range(r.randrange(5, 120)))
    lines = [*made, f'let s = "{subject}";', "const names = [" + ", ".join(f"r{number}" for number in range(many)) + "];",
             "function each(r, t) { r.lastIndex = 0; let n = 0, m; if (r.global || r.sticky) { while (n < 40 && (m = r.exec(t))) { n++; console.log(m.index, m.length, m.join('|'), r.lastIndex); if (m[0] === '') r.lastIndex++; } }"
             " else { m = r.exec(t); console.log(m ? m.index + ':' + m.join('|') : 'none'); } return n; }",
             f"for (let k = 0; k < {r.randrange(2, 7)}; k++) {{", "  console.log('turn', k);"]

    for _ in range(r.randrange(4, 10)):
        name = f"r{r.randrange(many)}"
        other = f"r{r.randrange(many)}"
        lines.append("  " + r.choice([
            f"each({name}, s);", f"console.log({name}.test(s), {name}.lastIndex);", f"console.log(s.replace({name}, '[$&$1$`]').length, s.replace({name}, '<$&>'));", f"console.log(s.split({name}).join('/'));",
            f"console.log(s.search({name}));", f"console.log(s.replace({name}, (m, ...rest) => {{ each({other}, m + s.slice(0, 9)); return typeof rest[0]; }}));",
            f"try {{ s.replace({name}, (m) => {{ if (k > 1) throw new Error('at ' + m); return m; }}); }} catch (e) {{ console.log(e.message); }}", "s = s.slice(1) + s[0];",
            f"console.log([...s.matchAll(new RegExp({name}.source, 'g' + ({name}.unicode ? 'u' : {name}.unicodeSets ? 'v' : '')))].length);", f"for (let i = 0; i < 300; i++) if (new RegExp('a{{' + i + '}}|b').test(s) !== /[ab]/.test(s) && i < 2) console.log('kept', i);",
            f"for (const r of names) {{ r.lastIndex = {r.randrange(5)}; console.log(r.test(s), r.lastIndex); }}", f"console.log(JSON.stringify(s.match({name})));"]))

    lines += ["}", "console.log('over');"]
    return "\n".join(lines) + "\n"

OPERATORS = ["+", "-", "*", "/", "%", "&", "|", "^", "<<", ">>", ">>>"]
RELATIONS = ["<", "<=", ">", ">=", "==", "!=", "===", "!=="]
SHOWN = """function show(x) { return typeof x === "number" ? (Object.is(x, -0) ? "-0" : String(x)) : typeof x === "bigint" ? x + "n" : typeof x === "string" ? "'" + x.slice(0, 12) + "'" : typeof x === "object" && x !== null ? "{}" : typeof x === "function" ? "fn" : String(x); }"""

def sums(r):
    """Long runs of arithmetic over a few variables and the elements of every kind of array, met by numbers first and then by every other value in every place."""
    awkward = ["0", "-0", "1", "-1", "3", "7", "31", "33", "255", "0.5", "-2.5", "2147483647", "-2147483648", "4294967295", "4294967296", "9007199254740991", "1e21", "5e-324", "NaN", "Infinity", "-Infinity"]
    others = ["undefined", "null", "true", "'5'", "'x'", "''", "5n", "{ valueOf() { return 6; } }", "[4]", "{}"]
    names, lists = [], []

    def index():
        return r.choice([r.choice(names), f"{r.choice(names)} & {r.choice([3, 7])}", f"{r.choice(names)}++", f"++{r.choice(names)}", str(r.randrange(6)), f"({one(1)}) & 7"])

    def one(depth):
        kind = r.random()

        if depth <= 0 or kind < .14:
            return r.choice(names) if r.random() < .65 else f"{r.choice(lists)}[{index()}]" if lists and r.random() < .3 else r.choice(["1", "2", "0.5", "-1", "0x3fff", "14", "28", "255", "1e9", "2147483647", "4294967295"])
        if kind < .74:
            return f"({one(depth - 1)} {r.choice(OPERATORS)} {one(depth - 1)})"
        if kind < .8:
            return f"({r.choice('-~+')} {one(depth - 1)})"
        if kind < .86:
            return r.choice([f"{r.choice(names)}{step}" for step in ("++", "--")] + [f"{step}{r.choice(names)}" for step in ("++", "--")])
        if kind < .92 and lists:
            return f"{r.choice(lists)}[{index()}]"
        if kind < .96:
            return f"({one(depth - 1)} {r.choice(RELATIONS)} {one(depth - 1)} ? {one(depth - 2)} : {one(depth - 2)})"

        return f"({r.choice(names)} = {one(depth - 1)})"

    def does(depth):
        kind = r.random()

        if kind < .16 and lists:
            return f"{r.choice(lists)}[{index()}] = {one(r.randrange(1, 4))};"
        if kind < .28 and depth:
            return f"if ({one(1)} {r.choice(RELATIONS)} {one(2)}) {{ {many(depth - 1, 3)} }}" + (f" else {{ {many(depth - 1, 2)} }}" if r.random() < .4 else "")
        if kind < .36 and depth:
            turn = f"i{r.randrange(10 ** 6)}"
            return f"for (var {turn} = 0; {turn} < {r.randrange(1, 5)}; {turn}++) {{ {many(depth - 1, 4)} }}"

        return f"{r.choice(names)} {r.choice(['=', '=', *(operator + '=' for operator in OPERATORS)])} {one(r.randrange(1, 5))};"

    def many(depth, most):
        return " ".join(does(depth) for _ in range(r.randrange(1, most + 1)))

    lines = [SHOWN, "const lists = [() => [1, 2, 3, 4, 5, 6, 7, 8], () => [0.5, -0, NaN, 1e10], () => [1, , 'x', null, 5], () => new Int32Array([1, -2, 2147483647, 4]), () => new Uint8Array([1, 255, 3, 4]), () => new Float64Array([0.5, -0, NaN, 4]),"
             " () => new Uint32Array([4294967295, 2, 3]), () => new Float32Array([0.1, 2]), () => new Int16Array([-1, 32767, 3]), () => new Uint8ClampedArray([1, 300]), () => new Int8Array([-1, 127]), () => new Uint16Array([65535, 2]), () => [], () => 'text'];",
             "function call(name, whom, given, made) { let said; try { said = whom(...given, ...made).map(show).join(); } catch (e) { said = e.name; } print(name, said, made.map(list => Object.keys(list).slice(0, 9).map(key => key + ':' + show(list[key])).join() + '#' + list.length).join(' ')); }"]

    for number in range(6):
        given = r.randrange(2, 6)
        names[:] = [chr(97 + at) for at in range(given)]
        lists[:] = [f"list{at}" for at in range(r.randrange(3))]
        lines.append(f"function f{number}({', '.join(names + lists)}) {{ {many(2, 8)} return [{', '.join(names)}]; }}")

        for turn in range(12):
            values = ["0", "1", "2", "5", "7", "100", "255", "65535", "-1", "123456789"] if turn < 4 else awkward if turn < 9 else awkward + others
            made = ", ".join(f"lists[{r.choice([0, 0, 1, r.randrange(14)])}]()" for _ in lists)
            lines.append(f"call('f{number}.{turn}', f{number}, [{', '.join(r.choice(values) for _ in range(given))}], [{made}]);")

    return "\n".join(lines) + "\n"

def fields(r):
    """Arithmetic among the fields of objects of many classes, of functions and of the library's objects, in functions that are run often: some of them closures over what they ask."""
    keys = ["x", "y", "z", "w", "n", "v"]
    whose = []

    def index():
        return r.choice(["i", "i & 3", "j", "0", "1", "2", "(i + 1) & 3", "a & 3"])

    def place():
        return r.choice([f"{r.choice(whose)}.{r.choice(keys)}"] * 8 + [f"{r.choice(whose)}.o.{r.choice(keys)}", f"many[{index()}].{r.choice(keys)}", f"Known.{r.choice(['x', 'scale', 'n'])}", f"Known.unit.{r.choice(['x', 'y'])}", f"around.{r.choice(keys)}",
                         f"list[{index()}]", f"whole[{index()}]", "outer"])

    def one(depth):
        kind = r.random()

        if depth <= 0 or kind < .15:
            return r.choice([place()] * 5 + ["a", "b", "i", "a", "2", "0.5", "-1", "7", "255", "1e9", "Math.PI", "Number.MAX_SAFE_INTEGER", "list.length", "text.length", "Known.length", "whole.length"] +
                            [f"Math.{r.choice(['abs', 'floor', 'sqrt'])}({one(depth - 1) if depth > 0 else 'a'})", f"{r.choice(whose)}.m(a)", "Known.call(null, 1)", f"Known.unit.f({r.choice(['a', 'b'])})"])
        if kind < .8:
            return f"({one(depth - 1)} {r.choice(['+', '-', '*', '+', '-', '*', *OPERATORS])} {one(depth - 1)})"
        if kind < .9:
            return r.choice([f"(- {one(depth - 1)})", f"({one(depth - 1)} | 0)"])

        return f"({one(depth - 1)} {r.choice(RELATIONS)} {one(depth - 1)} ? {one(depth - 2)} : {one(depth - 2)})"

    def does(depth):
        kind = r.random()

        if kind < .72:
            return f"{r.choice([place(), place(), place(), 'a', 'b'])} {r.choice(['=', '=', '=', '+=', '-=', '*='])} {one(r.randrange(1, 4))};"
        if kind < .84:
            return f"{r.choice(['a', 'b', r.choice(whose) + '.' + r.choice(keys)])}{r.choice(['++', '--'])};"
        if depth:
            return f"if ({one(1)} {r.choice(RELATIONS)} {one(1)}) {{ {many(0, 3)} }}" + (f" else {{ {many(0, 2)} }}" if r.random() < .4 else "")

        return f"b = {one(2)};"

    def many(depth, most):
        return " ".join(does(depth) for _ in range(r.randrange(1, most + 1)))

    lines = [SHOWN, "function Known(a, b) { return 5; } Known.unit = { x: 5, y: 6, f(a) { return a; } }; let outer = 3; const text = 'seven77', around = { x: 1, y: 2, z: 3, w: 4, n: 5, v: 6 };",
             "class One { constructor(x, y) { this.x = x; this.y = y; this.z = x + y; this.w = 0.5; this.n = 1; this.v = 2; this.o = null; } m(a) { return a * this.x; } }",
             "class Two { constructor(x, y) { this.o = null; this.v = 3; this.n = y; this.w = 1; this.z = x; this.y = y; this.x = x; } m(a) { return a + this.y; } }",
             "class Asked { constructor(x) { this.k = x; this.y = 1; this.z = 2; this.o = null; this.v = 1; this.w = 2; } get x() { return this.k + 1; } set x(v) { this.k = v; } get n() { return this.k; } m(a) { return a; } }",
             "const plain = (x, y) => ({ w: 7, x, y, z: 1, n: 2, v: 3, o: null, m(a) { return a - 1; } });",
             "const makers = [(x, y) => new One(x, y), (x, y) => new Two(x, y), plain, x => ({ x, o: null, m: a => a }), x => ({ x: 'x', y: undefined, z: null, w: true, n: x, v: 5, o: null, m: () => 'm' }), x => new Asked(x), (x, y) => Object.freeze({ ...plain(x, y), o: plain(1, 2) })];",
             "function make(kind, x, y) { const one = makers[kind](x, y); if (!Object.isFrozen(one)) one.o = kind % 2 ? new One(y, 1) : plain(x, 2); return one; }"]

    for number in range(4):
        whose[:] = r.sample(["p", "q", "this"], 2)
        body = many(1, 6)
        loop = f"for (let i = 0; i < {r.randrange(1, 4)}; i++) {{ {body} }}" if r.random() < .6 else f"const i = 1; {body}"
        kinds = [r.choice([0, 0, 1, 2] if r.random() < .5 else range(7)) for _ in range(r.choice([1, 2, 4]))]
        lines.append(f"function f{number}(p, q, a, b, many, list, whole) {{ const j = 1; {loop} return a + b; }}")
        lines.append(f"{{ const kinds = {kinds}; let sum = 0, said = ''; Known.x = 2; Known.scale = 3; Known.n = 4; outer = 3; for (let turn = 0; turn < {r.choice([8, 40])}; turn++) {{"
                     f" const p = make(kinds[turn % kinds.length], turn & 7, 2), q = make(kinds[(turn >> 1) % kinds.length], 3, turn & 3), self = make(kinds[0], 1, 2), list = [1, 2.5, turn, 4], whole = new {r.choice(['Int32Array', 'Float64Array', 'Uint8Array'])}([1, 2, 3, 4]);"
                     f" let got; try {{ got = f{number}.call(self, p, q, turn, {r.choice(['0', '1.5', '-0', '7'])}, [p, q, self, make(0, 1, 1)], list, whole); }} catch (e) {{ got = e.name; }}"
                     " said = [got, p.x, p.y, p.n, q.x, q.y, self.x, self.z, p.o.x, q.o.y, Known.x, Known.scale, outer, ...list, ...whole].map(show).join(); for (let at = 0; at < said.length; at++) sum = (sum * 31 + said.charCodeAt(at)) | 0;"
                     f" if (turn < 2) print('f{number}', turn, said); }} print('f{number}', sum, said); }}")

    # What the functions ask for is a global's, or in a record around them.
    return "\n".join(["(function () {", *lines, "})();"] if r.random() < .6 else lines) + "\n"

def run(host, form, program, fuel=FUEL, *options):
    ran = subprocess.run(
        [*host, *(() if program.startswith(FRAMES) else ("--quiet",)), "--count", form, *options, "--fuel", str(fuel), "--wall", "60000", program],
        capture_output=True, text=True, encoding="utf-8", errors="replace")
    counted = re.search(r"instructions emitted=(\d+) routine=(\d+) dispatched=(\d+)", ran.stderr)
    said = re.sub(r"broiler-js:( +(routine|dispatched)| instructions emitted| patterns emitted).*\n", "", ran.stderr)
    looked = re.search(r"patterns emitted=(\d+) dispatched=(\d+)", ran.stderr)

    # A pattern looked for is counted with the instructions, and one that a native run left to a machine that reads it is no count at all.
    if counted is None or (form == "--native" and looked and int(looked[2])):
        return ran.returncode, ran.stdout, said, -1

    return ran.returncode, ran.stdout, said, sum(map(int, counted.groups())) + (sum(map(int, looked.groups())) if looked else 0)

def compare(host, seed, folder, every, stress):
    makes = (numbers, scopes, language, closures, objects, texts, patterns, sums, fields)
    make = makes[seed % len(makes)]

    # Of each kind one in so many, and not of the kinds whose turn it happens to be.
    turn = seed // len(makes)
    program = os.path.join(folder, f"{make.__name__}-{seed}.js")
    text = make(random.Random(seed))

    with open(program, "w", encoding="utf-8", newline="\n") as file:
        file.write(text)

    why, one = judge(host, program, every and turn % every == 0, stress and turn % stress == 0)
    return seed, text, why, one[1].count("\n"), "SyntaxError" in one[2][:200]

def early(host, program, one, enough):
    """Which form prints a line on another allowance than the interpreter that charges every instruction by itself, or none: what has run is paid for before anybody can see what it did."""
    lines, low = one[1].count("\n"), 1
    forms = ["--no-ubc", "--ubc", "--native"]

    # Typed bodies have instructions of their own, and may take more or fewer than the interpreter does.
    if run(host, "--no-ubc", program, enough)[:2] != one[:2] or run(host, "--no-ubc", program, enough - 1)[:2] == one[:2]:
        forms = forms[1:]

    for line in sorted(random.Random(enough).sample(range(1, lines + 1), min(LINES, lines))):
        high = enough

        while low < high:
            middle = (low + high) // 2
            low, high = (low, middle) if run(host, forms[0], program, middle)[1].count("\n") >= line else (middle + 1, high)

        for fuel in (max(low - 1, 1), low):
            said = run(host, forms[0], program, fuel)[:2]

            for form in forms[1:]:
                if run(host, form, program, fuel)[:2] != said:
                    return f"stopped on {fuel}, where {forms[0]} {'prints' if fuel == low else 'is about to print'} its line {line}, {form} had not printed the same"

    return None

def judge(host, program, smallest, stressed, most=4_000_000):
    """Why the two forms do not agree about a program, or none; and what it is in bytecode."""
    one, two = run(host, "--ubc", program), run(host, "--native", program)
    why = None
    ended = one[0] != 5

    if one[:3] != two[:3]:
        lines = zip((one[1] + one[2]).split("\n"), (two[1] + two[2]).split("\n"))
        why = f"exit {one[0]} and {two[0]}; " + next((f"`{a[:100]}` in bytecode, `{b[:100]}` in native" for a, b in lines if a != b), "one says more")
    elif ended and one[3] != two[3]:
        why = f"{one[3]} instructions in bytecode, {two[3]} in native"
    elif ended and smallest:
        low, high = 1, most

        if run(host, "--ubc", program, high)[:2] == one[:2]:
            while low < high:
                middle = (low + high) // 2
                low, high = (low, middle) if run(host, "--ubc", program, middle)[:2] == one[:2] else (middle + 1, high)

            if run(host, "--native", program, low)[:2] != one[:2]:
                why = f"native did not complete on {low}, the smallest fuel bytecode completes on"
            elif run(host, "--native", program, low - 1)[:2] == one[:2]:
                why = f"native completed on less than {low}, the smallest fuel bytecode completes on"
            else:
                why = early(host, program, one, low)

    if why is None and stressed:
        # What nothing roots is collected at every routine and written over, and the program has to say the same.
        three = run(host, "--native", program, FUEL, "--handle-stress")

        # A program of many routines over much that lives is collected longer than it is given: that says nothing.
        if ended and three != one[:3] + (two[3],) and not (three[0] == 5 and "WallClock" in three[2]):
            lines = zip((one[1] + one[2]).split("\n"), (three[1] + three[2]).split("\n"))
            why = f"under stress: exit {one[0]} and {three[0]}; " + next((f"`{a[:100]}` in bytecode, `{b[:100]}` in native" for a, b in lines if a != b), "one says more")

    return why, one

# What a loop may do a hundred thousand times over without a routine being called for each: the functions emitted code acts for itself, and the lengths it reads. That the forms agree
# says nothing of this, for the routine gives the same answer. The loop stands in the deepest frame the program has been in, where no call before it left anything behind.
KEPT = [
    "Math.floor(i + 0.5)", "Math.ceil(i + 0.5)", "Math.trunc(i + 0.5)", "Math.round(i + 0.5)", "Math.sqrt(i)", "Math.abs(-i)", "Math.max(i, 3)", "Math.min(i, 3)", "text.charCodeAt(i & 3)",
    "text.charAt(i & 3)", "String.fromCharCode(65 + i % 26)", "list.push(i)", "(list.push(i), list.pop())", "text.length", "list.length", "bytes.length", "text.charAt(i & 3) === 'b'", "text === other", "text == other", "text !== 'abcx'",
    "same.call(null, i)", "passes(i, 2)", "counts(i, 2, 3)", "listed(i, 2)", "typeof same", "typeof text === 'string'", "one instanceof One", "text instanceof One", "kinds[i % 12].x", "kinds[i % 12].m(i)", "(kinds[i % 12].x = i)", "functions[i % 12].call(null, i)",
]

# What some of them are about: functions that hand on what they were passed or count it, and objects of a dozen classes and as many functions.
ABOUT = """function same(x) { return x; } function passes() { return same.apply(null, arguments); } function counts() { let sum = 0; for (let at = 0; at < arguments.length; at++) sum += arguments[at]; return sum; }
function listed() { const all = arguments; return all[0] + all.length; } class One { constructor() { this.x = 1; } }
const one = new One(), kinds = Array.from({ length: 12 }, (_, at) => { const it = Object.create({ m(by) { return by + at; } }); for (let field = 0; field < at; field++) it["f" + field] = field; it.x = at; return it; }), functions = kinds.map((_, at) => function (x) { return x + at; });
"""

def kept(host, folder):
    """Prints which of the loops above called a routine as often as they went round, or nearly."""
    turns, most = 100_000, 10_000
    leaving = 0

    for number, body in enumerate(KEPT):
        program = os.path.join(folder, f"kept-{number}.js")

        with open(program, "w", encoding="utf-8", newline="\n") as file:
            file.write(f"{ABOUT}function turn() {{ let last; const text = 'abcd', other = ['ab', 'cd'].join(''), list = [], bytes = new Uint8Array(9); for (let i = 0; i < {turns}; i++) last = {body}; return last; }}\nturn();\n")

        ran = subprocess.run([*host, "--quiet", "--count", "--native", "--fuel", "1000000000", "--wall", "60000", program], capture_output=True, text=True, encoding="utf-8", errors="replace")
        counted = re.search(r"instructions emitted=(\d+) routine=(\d+) dispatched=(\d+)", ran.stderr)

        if ran.returncode != 0 or counted is None or int(counted[1]) < turns or int(counted[2]) > most:
            leaving += 1
            print(f"differs from what is said of it: `{body}` {turns} times: exit {ran.returncode}, {counted[2] if counted else 'no'} routines were called", flush=True)

    print(f"{len(KEPT)} loops of what emitted code does itself, {leaving} leave it")
    return leaving

TOLD = os.path.join(ROOT, "src", "tests", "forms", "diagnostics")
FRAMES = os.path.join(ROOT, "src", "tests", "forms", "frames")

def told(host, name):
    """Why what one of the diagnostics programs says, or when it is stopped, depends on the form; or none."""
    program = os.path.join(TOLD, name)
    endless = name.startswith("endless-")
    answers = []

    for form in ("--ubc", "--native"):
        began = time.monotonic()

        try:
            ran = subprocess.run(
                [*host, form, "--fuel", "1000000000000", "--wall", "400" if endless else "60000", program],
                capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=90)
        except subprocess.TimeoutExpired:
            return f"still running after 90 s in {'bytecode' if form == '--ubc' else 'native'}"

        answers.append(((ran.returncode, ran.stdout, ran.stderr), time.monotonic() - began))

    (one, slow), (two, fast) = answers

    if one != two:
        lines = zip((one[1] + one[2]).split("\n"), (two[1] + two[2]).split("\n"))
        return f"exit {one[0]} and {two[0]}; " + next((f"`{a[:100]}` in bytecode, `{b[:100]}` in native" for a, b in lines if a != b), "one says more")

    # A machine with other work to do is late in both; a form that does not look at the clock is not ended at all.
    if endless and (one[0] != 5 or fast > slow + 5):
        return f"exit {one[0]}, after {slow:.1f} s in bytecode and {fast:.1f} s in native"

    return None

def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--binary-directory", default=os.path.join(ROOT, "src", "compositions", CLI, "bin", "Release", "net10.0"))
    parser.add_argument("--programs", type=int, default=300)
    parser.add_argument("--seed", type=int, default=1, help="the first program's; the others follow it")
    parser.add_argument("--fuel-every", type=int, default=3, help="of how many programs one has its smallest fuel looked for, which runs it forty times; 0 for none")
    parser.add_argument("--stress-every", type=int, default=1, help="of how many programs one is run with its memory collected wherever it may be; 0 for none")
    parser.add_argument("--jobs", type=int, default=4)
    parser.add_argument("--keep", help="a folder for the programs that differ")
    arguments = parser.parse_args()
    own = os.path.join(arguments.binary_directory, CLI + (".exe" if os.name == "nt" else ""))
    host = [own] if os.path.isfile(own) else ["dotnet", os.path.join(arguments.binary_directory, CLI + ".dll")]
    differing = lines = refused = leaving = 0

    with tempfile.TemporaryDirectory(prefix="broiler-native-programs-") as folder, \
            concurrent.futures.ThreadPoolExecutor(arguments.jobs) as pool:
        for seed, text, why, printed, syntax in pool.map(
                lambda seed: compare(host, seed, folder, arguments.fuel_every, arguments.stress_every), range(arguments.seed, arguments.seed + arguments.programs)):
            lines += printed
            refused += syntax

            if why:
                differing += 1
                print(f"seed {seed}: {why}", flush=True)

                if arguments.keep:
                    os.makedirs(arguments.keep, exist_ok=True)

                    with open(os.path.join(arguments.keep, f"{seed}.js"), "w", encoding="utf-8", newline="\n") as file:
                        file.write(text)

        leaving = kept(host, folder)
        names = sorted(name for name in os.listdir(TOLD) if name.endswith(".js"))

        for name, why in zip(names, pool.map(lambda name: told(host, name), names)):
            if why:
                differing += 1
                print(f"differs in what is said: {name}: {why}", flush=True)

        print(f"{len(names)} programs of stacks, uncaught errors and endless loops, compared between the forms")
        names = sorted(name for name in os.listdir(FRAMES) if name.endswith((".js", ".mjs")) and name != "lib.mjs")

        for name, (why, one) in zip(names, pool.map(lambda name: judge(host, os.path.join(FRAMES, name), arguments.fuel_every, arguments.stress_every, 200_000), names)):
            # One that did not end, or that said nothing, compared nothing.
            if why is None and (one[0] == 5 or not (one[1] + one[2]).strip() or name.startswith("recursion-") and "RangeError at depth " not in one[1]):
                why = f"exit {one[0]} and `{(one[1] + one[2])[:100]}` in either form, which is not what it is there for"

            if why:
                differing += 1
                print(f"differs in its frames: {name}: {why}", flush=True)

        print(f"{len(names)} programs that enter, leave and resume frames in every way there is, compared between the forms")

    print(f"{arguments.programs} programs, {lines} lines printed by them, {differing} differ between the forms")

    # Programs that print nothing would agree about nothing.
    if lines < arguments.programs * 10 or refused:
        print(f"the programs are not worth comparing: {refused} do not parse")
        return 1

    return 1 if differing or leaving else 0

if __name__ == "__main__":
    sys.exit(main())
