import UnityPy, sys
env = UnityPy.load(sys.argv[1])
for o in env.objects:
    af = o.assets_file; break
print("externos", [(i + 1, e.path) for i, e in enumerate(af.externals)])
objs = af.objects
def tt(p): return objs[p].read_typetree()
for p, o in objs.items():
    if o.type.name != "GameObject": continue
    g = o.read_typetree()
    if g["m_Name"] != "Plane": continue
    print("GO", p, "ativo", g.get("m_IsActive"), "layer", g.get("m_Layer"), "tag", g.get("m_TagString", g.get("m_Tag")))
    for c in g["m_Component"]:
        cp = (c[1] if isinstance(c, (list, tuple)) else c["component"])["m_PathID"]
        co = objs[cp]; d = co.read_typetree()
        print("  ", co.type.name, {k: v for k, v in d.items() if k not in ("m_GameObject",)})
        if co.type.name == "Transform":
            t = d; cad = []
            while t["m_Father"]["m_PathID"]:
                t = tt(t["m_Father"]["m_PathID"]); cad.append(tt(t["m_GameObject"]["m_PathID"])["m_Name"])
            print("   pais", cad)
