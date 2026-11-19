import UnityPy, sys
env = UnityPy.load(sys.argv[1])
af = next(iter(env.objects)).assets_file; objs = af.objects
def tt(p): return objs[p].read_typetree()
m = tt(1694); print("mat", m["m_Name"], m["m_Shader"], [(k, v["m_Texture"]) for k, v in m["m_SavedProperties"]["m_TexEnvs"]])
sh = m["m_Shader"]
if sh["m_FileID"] == 0: print("shader", str(tt(sh["m_PathID"]).get("m_Script", ""))[:60])
for k, v in m["m_SavedProperties"]["m_TexEnvs"]:
    p = v["m_Texture"]
    if p["m_FileID"] == 0 and p["m_PathID"]: print("tex", tt(p["m_PathID"]).get("m_Name"))
tr = tt(2055); g = tt(tr["m_GameObject"]["m_PathID"]); print("FusionStar GO", g["m_Name"], "pai", tr["m_Father"], "filhos", len(tr["m_Children"]))
for c in g["m_Component"]:
    cp = (c[1] if isinstance(c, (list, tuple)) else c["component"])["m_PathID"]; co = objs[cp]
    d = co.read_typetree(); extra = ""
    if co.type.name == "MonoBehaviour":
        s = d["m_Script"]; extra = s
        try: extra = objs[s["m_PathID"]].read_typetree()["m_ClassName"] if s["m_FileID"] == 0 else s
        except Exception: pass
    print("  ", co.type.name, extra)
for ch in tr["m_Children"]:
    print("  filho", tt(tt(ch["m_PathID"])["m_GameObject"]["m_PathID"])["m_Name"])
for p, o in objs.items():
    if o.type.name == "AssetBundle":
        d = o.read_typetree()
        for nome, ai in d["m_Container"]:
            if "star" in nome.lower() or ai["asset"]["m_PathID"] == tr["m_GameObject"]["m_PathID"]: print("container", nome, ai["asset"])
