import UnityPy, sys
env = UnityPy.load(sys.argv[1])
af = next(o.assets_file for o in env.objects if o.assets_file.name == "sharedassets0.assets")
objs = af.objects
def tt(p): return objs[p].read_typetree()
def comps(g):
    r = []
    for c in g["m_Component"]:
        p = c[1]["m_PathID"] if isinstance(c, (list, tuple)) else c["component"]["m_PathID"]
        r.append((objs[p].type.name, p))
    return r
def anda(trp, nivel):
    t = tt(trp); g = tt(t["m_GameObject"]["m_PathID"])
    cs = comps(g); extra = []
    for n, p in cs:
        if n == "MonoBehaviour":
            d = tt(p); s = objs[d["m_Script"]["m_PathID"]].read_typetree() if d["m_Script"]["m_FileID"] == 0 else None
            extra.append(("MB", s.get("m_ClassName") if s else d["m_Script"], d.get("m_Enabled")))
        elif n in ("Camera",):
            extra.append(("Cam", tt(p)["m_Enabled"]))
    print("  " * nivel + g["m_Name"], "ativo=" + str(g.get("m_IsActive")), [n for n, _ in cs], extra)
    for ch in t["m_Children"]: anda(ch["m_PathID"], nivel + 1)
mb = tt(1455); g = tt(mb["m_GameObject"]["m_PathID"])
tr = [p for n, p in comps(g) if n == "Transform"][0]
anda(tr, 0)
print("---", mb["OtherUserCameraPrefab"])
pp = mb["OtherUserCameraPrefab"]
if pp["m_FileID"] == 0:
    g2 = tt(pp["m_PathID"]); anda([p for n, p in comps(g2) if n == "Transform"][0], 0)
    for n, p in comps(g2):
        if n == "MonoBehaviour":
            d = tt(p); print({k: v for k, v in d.items() if k not in ("m_GameObject",)})
print("prefab comps", comps(tt(1351)), "cam1363 go", tt(1363)["m_GameObject"])
print("DexterScene child", [ (c["m_PathID"], tt(c["m_PathID"])["m_GameObject"]) for c in tt(tr)["m_Children"]])
c = tt(1363); print({k: v for k, v in c.items()})
