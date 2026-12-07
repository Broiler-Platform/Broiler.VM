"""pubroot.py <tree> <out> <slug>: part I of bundle sjl-15-001 (R0:271-276) for ONE JavaScript root at the after commit:
published in Release in three modes (JIT, trimmed, Native AOT) and run, with its closure listed, exactly as the tree's
eng/collect-js-evidence.py compositions() does for executiononly, slicecompiler, conformance and cli, and as bundle
sjl-3-001's collect.py polyglot() does for polyglotcli (the five roots bundle sjl-13-002's after/publication/ took, the
Android root being EX-126's). The functions publish, closure_of, find_mstat, write and admitted_packages are the tree's
own, loaded from it; the publish and run commands, the run list per root and the outputs (closure-<slug>.txt,
catalog-<slug>.txt, publish-and-run-<slug>.log, mstat-<slug>.mstat, admitted-packages-<slug>.json) are theirs. Two
changes, each for brief-w1-11: --disable-build-servers is added to every publish, and each mode's publish folder is
deleted right after its run (one root at a time; each publish deleted after its run). Exit 0 if every publish and run
passed and the catalog tables agree across modes, else 1."""
import importlib.util, os, platform, shutil, subprocess, sys

tree, out, slug = os.path.abspath(sys.argv[1]), os.path.abspath(sys.argv[2]), sys.argv[3]
spec = importlib.util.spec_from_file_location("tree_collect_js_evidence", os.path.join(tree, "eng", "collect-js-evidence.py"))
m = importlib.util.module_from_spec(spec); spec.loader.exec_module(m)
assert os.path.abspath(m.ROOT) == tree, m.ROOT
rid = "linux-x64"
POLYGLOT = ("polyglotcli", "Broiler.VM.Composition.PolyglotCli",
            os.path.join("src", "compositions", "Broiler.VM.Composition.PolyglotCli", "Broiler.VM.Composition.PolyglotCli.csproj"))
INPUTS = "docs/evidence/vm-7-cli-001/inputs"
POLYGLOT_RUNS = [["version"], ["run", INPUTS + "/adder.wasm"],
                 ["run", INPUTS + "/adder.wasm", "--invoke", "add", "--arg", "i32:7", "--arg", "i32:35"],
                 ["run", INPUTS + "/hello.js", INPUTS + "/adder.wasm"], ["run", INPUTS + "/nottext.wasm"],
                 ["run", INPUTS + "/hello.js"]]
roots = {s: (s, a, p) for s, a, p in m.COMPOSITIONS}
roots["polyglotcli"] = POLYGLOT
_, assembly, project = roots[slug]
os.makedirs(out, exist_ok=True)
env = dict(os.environ)
corpus = os.path.join(m.ROOT, "src", "tests", "corpus", "js-1")
log, catalogs, ok, carried = [], {}, True, set()
closures = ["# closure " + assembly + " rid=" + rid, ""]
for mode, extra in (("jit", ["-r", rid, "--self-contained", "false", "-p:PublishTrimmed=false"]),
                    ("trimmed", ["-r", rid, "--self-contained", "true"]),
                    ("aot", ["-r", rid, "-p:PublishAot=true", "-p:IlcGenerateMstatFile=true"])):
    directory = os.path.join(m.ROOT, "artifacts", "js-publish", slug, mode)
    shutil.rmtree(directory, ignore_errors=True)
    code, text = m.publish(project, directory, extra + ["--disable-build-servers"], env)
    log.append("[" + slug + "/" + mode + "] publish exit " + str(code) + "\n" + text)
    print("%s/%s publish exit %d" % (slug, mode, code), flush=True)
    if code != 0:
        ok = False; closures += ["[" + mode + "] publish failed", ""]; continue
    executable = os.path.join(directory, assembly)
    if slug == "polyglotcli":
        catalog = subprocess.run([executable, "closure"], capture_output=True, text=True, encoding="utf-8", errors="replace", cwd=m.ROOT)
        catalogs[mode] = catalog.stdout or ""
        log.append("[" + slug + "/" + mode + "] closure exit " + str(catalog.returncode) + "\n" + catalogs[mode])
        for arguments in POLYGLOT_RUNS:
            r = subprocess.run([executable] + arguments, capture_output=True, text=True, encoding="utf-8", errors="replace", cwd=m.ROOT)
            log.append("[" + slug + "/" + mode + "] " + " ".join(arguments) + " exit " + str(r.returncode) + "\n" + (r.stdout or "") + (r.stderr or ""))
            if r.returncode != 0 and not arguments[-1].endswith("nottext.wasm"):
                ok = False
    else:
        catalog = subprocess.run([executable, "--closure"], capture_output=True, text=True, encoding="utf-8", errors="replace")
        catalogs[mode] = catalog.stdout or ""
        log.append("[" + slug + "/" + mode + "] --closure exit " + str(catalog.returncode) + "\n" + catalogs[mode])
        if slug == "executiononly":
            runs = [("corpus", [executable, "--corpus", corpus, "--verbose"])]
        elif slug == "conformance":
            runs = [("js-3a", [executable, "--suite", os.path.join(m.ROOT, m.CONFORMANCE_SUITE), "--run", "--include-negative", "--verbose"]),
                    ("ingest-shape", [executable, "--suite", os.path.join(m.ROOT, m.INGEST_SUITE), "--dialect", "ingested", "--run", "--include-negative", "--verbose"])]
        elif slug == "cli":
            runs = [("runs", [executable, os.path.join(m.ROOT, m.CLI_RUNS)])]
        else:
            runs = [("checks", [executable, "--checks", "--verbose"])]
        for label, arguments in runs:
            r = subprocess.run(arguments, capture_output=True, text=True, encoding="utf-8", errors="replace")
            log.append("[" + slug + "/" + mode + "/" + label + "] run exit " + str(r.returncode) + "\n" + (r.stdout or "") + (r.stderr or ""))
            print("%s/%s/%s run exit %d" % (slug, mode, label, r.returncode), flush=True)
            if r.returncode != 0:
                ok = False
    names = m.closure_of(directory)
    closures.append("[" + mode + "] " + str(len(names)) + " non-framework assemblies"); closures.extend(names); closures.append("")
    carried.update(names)
    if mode == "aot":
        mstat = m.find_mstat(project, rid, assembly)
        if mstat is None:
            closures.append("[aot] no mstat record of the image was found")
        else:
            shutil.copyfile(mstat, os.path.join(out, "mstat-" + slug + ".mstat"))
            closures.append("[aot] the image's record is mstat-" + slug + ".mstat")
        closures.append("")
    size = sum(os.path.getsize(os.path.join(d, f)) for d, _, fs in os.walk(directory) for f in fs)
    shutil.rmtree(directory, ignore_errors=True)
    log.append("[" + slug + "/" + mode + "] publish folder (%d bytes) deleted after its run" % size)
distinct = {t for t in catalogs.values()}
log.append("[" + slug + "] catalog tables identical across modes: " + str(len(distinct) <= 1))
ok = ok and len(distinct) <= 1
m.write(os.path.join(out, "catalog-" + slug + ".txt"), next(iter(catalogs.values()), ""))
m.write(os.path.join(out, "closure-" + slug + ".txt"), "\n".join(closures))
m.write(os.path.join(out, "publish-and-run-" + slug + ".log"), "\n\n".join(log))
sub = os.path.join(out, "i7-" + slug); os.makedirs(sub, exist_ok=True)
m.admitted_packages.write_identities(sub, sorted(carried))
print("%s: every mode published and run: %s" % (slug, ok), flush=True)
sys.exit(0 if ok else 1)
