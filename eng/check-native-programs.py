#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2026 Broiler Platform contributors
# SPDX-License-Identifier: Apache-2.0
"""Holds the native form of JavaScript to the bytecode form over programs made at random.

    python3 eng/check-native-programs.py --binary-directory <dir> [--programs 300] [--seed 1] [--jobs 4]

Each program runs once in either form. The two have to print the same, end the same way and execute the same number of
instructions. For every third program that ends, the smallest allowance of fuel the bytecode form completes on is found, and the
native form has to complete on it and be refused on one less.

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

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CLI = "Broiler.VM.Composition.JavaScript.Cli"
FUEL = 30_000_000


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


def run(host, form, program, fuel=FUEL):
    ran = subprocess.run(
        [*host, "--quiet", "--count", form, "--fuel", str(fuel), "--wall", "60000", program],
        capture_output=True, text=True, encoding="utf-8", errors="replace")
    counted = re.search(r"instructions emitted=(\d+) routine=(\d+) dispatched=(\d+)", ran.stderr)
    said = re.sub(r"broiler-js:( +(routine|dispatched)| instructions emitted).*\n", "", ran.stderr)
    return ran.returncode, ran.stdout, said, sum(map(int, counted.groups())) if counted else -1


def compare(host, seed, folder):
    make = numbers if seed % 4 == 0 else scopes
    program = os.path.join(folder, f"{make.__name__}-{seed}.js")
    text = make(random.Random(seed))

    with open(program, "w", encoding="utf-8", newline="\n") as file:
        file.write(text)

    one, two = run(host, "--ubc", program), run(host, "--native", program)
    why = None
    ended = one[0] != 5

    if one[:3] != two[:3]:
        lines = zip((one[1] + one[2]).split("\n"), (two[1] + two[2]).split("\n"))
        why = f"exit {one[0]} and {two[0]}; " + next((f"`{a[:100]}` in bytecode, `{b[:100]}` in native" for a, b in lines if a != b), "one says more")
    elif ended and one[3] != two[3]:
        why = f"{one[3]} instructions in bytecode, {two[3]} in native"
    elif ended and seed % 3 == 0:
        low, high = 1, 4_000_000

        if run(host, "--ubc", program, high)[:2] == one[:2]:
            while low < high:
                middle = (low + high) // 2
                low, high = (low, middle) if run(host, "--ubc", program, middle)[:2] == one[:2] else (middle + 1, high)

            if run(host, "--native", program, low)[:2] != one[:2]:
                why = f"native did not complete on {low}, the smallest fuel bytecode completes on"
            elif run(host, "--native", program, low - 1)[:2] == one[:2]:
                why = f"native completed on less than {low}, the smallest fuel bytecode completes on"

    return seed, text, why, one[1].count("\n"), "SyntaxError" in one[2][:200]


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--binary-directory", default=os.path.join(ROOT, "src", "compositions", CLI, "bin", "Release", "net10.0"))
    parser.add_argument("--programs", type=int, default=300)
    parser.add_argument("--seed", type=int, default=1, help="the first program's; the others follow it")
    parser.add_argument("--jobs", type=int, default=4)
    parser.add_argument("--keep", help="a folder for the programs that differ")
    arguments = parser.parse_args()
    own = os.path.join(arguments.binary_directory, CLI + (".exe" if os.name == "nt" else ""))
    host = [own] if os.path.isfile(own) else ["dotnet", os.path.join(arguments.binary_directory, CLI + ".dll")]
    differing = lines = refused = 0

    with tempfile.TemporaryDirectory(prefix="broiler-native-programs-") as folder, \
            concurrent.futures.ThreadPoolExecutor(arguments.jobs) as pool:
        for seed, text, why, printed, syntax in pool.map(
                lambda seed: compare(host, seed, folder), range(arguments.seed, arguments.seed + arguments.programs)):
            lines += printed
            refused += syntax

            if why:
                differing += 1
                print(f"seed {seed}: {why}", flush=True)

                if arguments.keep:
                    os.makedirs(arguments.keep, exist_ok=True)

                    with open(os.path.join(arguments.keep, f"{seed}.js"), "w", encoding="utf-8", newline="\n") as file:
                        file.write(text)

    print(f"{arguments.programs} programs, {lines} lines printed by them, {differing} differ between the forms")

    # Programs that print nothing would agree about nothing.
    if lines < arguments.programs * 10 or refused:
        print(f"the programs are not worth comparing: {refused} do not parse")
        return 1

    return 1 if differing else 0


if __name__ == "__main__":
    sys.exit(main())
