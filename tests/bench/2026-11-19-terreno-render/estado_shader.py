"""Mostra o estado de cada passe (blend, zwrite, ztest, tags, variantes) de shaders de um bundle. Só leitura."""
import sys, json
import UnityPy
caminho, nomes = sys.argv[1], sys.argv[2:]
env = UnityPy.load(caminho)
def val(x):
    if isinstance(x, dict) and "val" in x: return x["val"]
    return x
for o in env.objects:
    if o.type.name != "Shader": continue
    d = o.read_typetree()
    ps = d["m_ParsedForm"]
    if ps["m_Name"] not in nomes: continue
    print("==", ps["m_Name"], "keywordNames", ps.get("m_KeywordNames"))
    for si, s in enumerate(ps["m_SubShaders"]):
        print(" subshader", si, "tags", s.get("m_Tags"), "lod", s.get("m_LOD"))
        for pi, p in enumerate(s["m_Passes"]):
            st = p["m_State"]
            rt = st["rtBlend"][0] if "rtBlend" in st else st.get("rtBlend0")
            print("  passe", pi, "tipo", p.get("m_Type"), "nome", st.get("m_Name"), "tags", st.get("m_Tags"))
            print("    blend src", val(rt["srcBlend"]), "dst", val(rt["destBlend"]), "op", val(rt["blendOp"]), "mask", val(rt["colMask"]))
            print("    zwrite", val(st["zWrite"]), "ztest", val(st["zTest"]), "culling", val(st["culling"]), "offset", val(st["offsetFactor"]), val(st["offsetUnits"]))
            print("    fog", {k: st[k] for k in st if k.startswith("fog")})
            subprog = p.get("progVertex", {}).get("m_SubPrograms", []) or p.get("progVertex", {}).get("m_PlayerSubPrograms", [])
            print("    subprogramas vertex:", len(subprog) if isinstance(subprog, list) else subprog)
            pv = p.get("progVertex", {})
            print("    progVertex chaves", list(pv.keys())[:10])
            if "m_PlayerSubPrograms" in pv:
                for tier in pv["m_PlayerSubPrograms"]:
                    for sp in tier:
                        print("      kw", sp.get("m_KeywordIndices"), "gpuprog", sp.get("m_GpuProgramType"), "blobIndex", sp.get("m_BlobIndex"))
