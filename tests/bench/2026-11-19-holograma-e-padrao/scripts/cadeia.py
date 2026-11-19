import UnityPy, sys
env = UnityPy.load(sys.argv[1])
sf = [f for f in env.files.values()]
af = None
for o in env.objects:
    if o.assets_file.name == "sharedassets0.assets": af = o.assets_file; break
objs = af.objects
def tt(pid): return objs[pid].read_typetree()
def nomego(pid): return tt(pid)["m_Name"]
def cadeia(go):
    g = tt(go); comps = g["m_Component"]
    tr = None; nomes = []
    for c in comps:
        p = c[1]["m_PathID"] if isinstance(c, (list, tuple)) else c["component"]["m_PathID"]
        o = objs[p]; nomes.append(o.type.name)
        if o.type.name == "Transform": tr = p
    ch = []
    t = tt(tr)
    while t["m_Father"]["m_PathID"]:
        f = t["m_Father"]["m_PathID"]; t = tt(f); ch.append(nomego(t["m_GameObject"]["m_PathID"]))
    return g["m_Name"], nomes, ch
cam = tt(1363); print("cam", cadeia(cam["m_GameObject"]["m_PathID"]), {k: cam[k] for k in cam if k in ("m_ClearFlags","m_Depth","m_Enabled","m_CullingMask","m_BackGroundColor")})
print("shader 728", tt(728).get("m_Name"))
print("rt", tt(571))
for pid, o in objs.items():
    if o.type.name in ("MeshRenderer", "SkinnedMeshRenderer", "Renderer"):
        t = o.read_typetree()
        if any(m["m_PathID"] == 899 for m in t.get("m_Materials", [])):
            print("renderer", pid, o.type.name, cadeia(t["m_GameObject"]["m_PathID"]))
