import os, re, json, subprocess, collections
ROOT = os.getcwd()
SCRIPTS = os.path.join(ROOT, "Assets", "Scripts")
ASSETS = os.path.join(ROOT, "Assets")

# collect own cs
cs_files = []
for dp, dn, fn in os.walk(SCRIPTS):
    for f in fn:
        if f.endswith(".cs"):
            cs_files.append(os.path.join(dp, f))
cs_files.sort()

def rel(p): return os.path.relpath(p, ROOT)

def get_guid(cs):
    meta = cs + ".meta"
    if not os.path.exists(meta): return None
    txt = open(meta, encoding="utf-8", errors="ignore").read()
    m = re.search(r"guid:\s*([0-9a-f]+)", txt)
    return m.group(1) if m else None

def get_classes(txt):
    # strip line comments roughly for definition search? keep simple
    classes = []
    for m in re.finditer(r"(?m)^\s*(?:public|internal|private|protected)?\s*(?:static\s+|sealed\s+|abstract\s+|partial\s+)*\s*(class|enum|struct|interface)\s+([A-Za-z_][\w<>]*)", txt):
        classes.append((m.group(1), m.group(2)))
    # dedup preserve
    seen=set(); out=[]
    for k,n in classes:
        if n not in seen:
            seen.add(n); out.append((k,n))
    return out

def get_base(txt, cls):
    m = re.search(r"class\s+"+re.escape(cls)+r"\s*(?:<[^>]+>)?\s*:\s*([^\{\n]+)", txt)
    return m.group(1).strip()[:80] if m else ""

# corpus for GUID search: text assets
GUID_EXTS = {".unity",".prefab",".asset",".mat",".controller",".anim",".playable",".mask",".overrideController",".signal",".preset",".mixer",".renderTexture",".terrainlayer",".wlt",".guiskin",".fontsettings",".flare",".physicsMaterial2D",".physicsMaterial",".spriteAtlas",".lighting",".shadervariants",".scenetemplate",".inputactions",".json",".txt"}
corpus = {}  # path -> text
corpus_list = []
for dp, dn, fn in os.walk(ASSETS):
    # skip plugins for guid? keep scenes/prefabs everywhere including plugins - they could reference own? unlikely but keep all except .meta handled
    for f in fn:
        ext = os.path.splitext(f)[1].lower()
        if ext in GUID_EXTS:
            p = os.path.join(dp,f)
            corpus_list.append(p)

# read corpus texts (cache)
corpus_text = {}
for p in corpus_list:
    try:
        corpus_text[p] = open(p, encoding="utf-8", errors="ignore").read()
    except Exception as e:
        corpus_text[p] = ""

# cs texts
cs_text = {}
for p in cs_files:
    cs_text[p] = open(p, encoding="utf-8", errors="ignore").read()

# Build settings scenes
build_scenes = []
bs = os.path.join(ROOT, "ProjectSettings", "EditorBuildSettings.asset")
if os.path.exists(bs):
    t = open(bs, encoding="utf-8", errors="ignore").read()
    build_scenes = re.findall(r"path:\s*([^\n]+)", t)

# All scenes
all_scenes = [rel(p) for p in corpus_list if p.lower().endswith(".unity")]

# git last modified
def git_last(p):
    try:
        out = subprocess.run(["git","log","-1","--format=%ad %h","--date=short","--",rel(p)], capture_output=True, text=True, timeout=10)
        return out.stdout.strip()
    except Exception:
        return ""

results=[]
for p in cs_files:
    guid = get_guid(p)
    txt = cs_text[p]
    classes = get_classes(txt)
    lines = txt.count("\n")+1
    # guid hits
    guid_hits_main=[]; guid_hits_recovery=[]
    if guid:
        for cp, ct in corpus_text.items():
            if guid in ct:
                r = rel(cp)
                if "_Recovery" in r:
                    guid_hits_recovery.append(r)
                else:
                    guid_hits_main.append(r)
    # class refs in other cs
    class_refs = {}
    for kind, cname in classes:
        refs=[]
        for op, ot in cs_text.items():
            if op==p: continue
            if re.search(r"\b"+re.escape(cname)+r"\b", ot):
                refs.append(rel(op).replace("Assets\\Scripts\\","").replace("\\","/"))
        class_refs[cname]=refs
    results.append({
        "file": rel(p).replace("\\","/"),
        "guid": guid,
        "lines": lines,
        "classes": classes,
        "base0": get_base(txt, classes[0][1]) if classes else "",
        "guid_hits": guid_hits_main,
        "guid_hits_recovery_only": guid_hits_recovery,
        "class_refs_in_other_cs": class_refs,
        "git_last": git_last(p),
    })

print("=== BUILD SCENES ===")
for s in build_scenes: print(" ", s)
print("\n=== ALL SCENES ===")
for s in sorted(all_scenes): print(" ", s)
print(f"\nTotal own cs: {len(results)}")
print("\n=== DETAIL (sorted by file) ===")
for r in results:
    cls_str = ", ".join(f"{k} {n}" for k,n in r["classes"]) or "(no class parsed)"
    total_refs = sum(len(v) for v in r["class_refs_in_other_cs"].values())
    print(f"\n{r['file']}  [{r['lines']} lines, git:{r['git_last']}]")
    print(f"  class: {cls_str}  base: {r['base0']}")
    print(f"  GUID hits ({len(r['guid_hits'])}): {r['guid_hits'][:8]}{' ...' if len(r['guid_hits'])>8 else ''}")
    if r['guid_hits_recovery_only']:
        print(f"  GUID in _Recovery only: {r['guid_hits_recovery_only']}")
    print(f"  class refs in other .cs ({total_refs} files): {r['class_refs_in_other_cs']}")

print("\n\n=== SUMMARY: NO GUID HIT IN SCENE/PREFAB/ASSET (main, excl _Recovery) ===")
for r in results:
    if not r["guid_hits"]:
        total_refs = sum(len(v) for v in r["class_refs_in_other_cs"].values())
        print(f"- {r['file']} | classes={[n for k,n in r['classes']]} | refsInOtherCS={total_refs} | recoveryOnly={r['guid_hits_recovery_only']} | git:{r['git_last']}")

print("\n=== SUMMARY: HAS GUID HIT BUT NO OTHER-CS REF (normal for MonoBehaviour on prefab/scene) count ===")
for r in results:
    if r["guid_hits"]:
        total_refs = sum(len(v) for v in r["class_refs_in_other_cs"].values())
        if total_refs==0:
            print(f"- {r['file']} | hits={len(r['guid_hits'])}")

# duplicate class names
print("\n=== DUPLICATE CLASS NAMES ===")
cnt=collections.Counter()
mp=collections.defaultdict(list)
for r in results:
    for k,n in r["classes"]:
        cnt[n]+=1; mp[n].append(r["file"])
for n,c in cnt.items():
    if c>1: print(n, mp[n])

# scenes per script? prefabs count
print("\n=== BY FOLDER ===")
byfolder=collections.Counter(os.path.dirname(r["file"]) for r in results)
for k,v in sorted(byfolder.items()): print(v, k)

with open("_analyze_result.json","w",encoding="utf-8") as f:
    json.dump(results,f,ensure_ascii=False,indent=1)
print("\nwrote _analyze_result.json")
