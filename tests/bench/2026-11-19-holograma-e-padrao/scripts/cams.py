# Varre os originais: cameras com m_TargetTexture, RenderTextures e materiais que as usam.
import UnityPy, sys, glob, os, json
raiz = sys.argv[1]
out = {"cams": [], "rts": [], "mats": [], "erros": []}
for f in sorted(glob.glob(raiz + "/*")):
    try:
        env = UnityPy.load(f)
    except Exception as e:
        out["erros"].append((os.path.basename(f), str(e))); continue
    for o in env.objects:
        cid = o.type.value if hasattr(o.type, "value") else None
        n = o.type.name
        if n not in ("Camera", "RenderTexture", "Material"): continue
        try:
            t = o.read_typetree()
        except Exception as e:
            out["erros"].append((os.path.basename(f), o.path_id, n, str(e))); continue
        arq = os.path.basename(f) + "|" + o.assets_file.name
        if n == "Camera":
            tt = t.get("m_TargetTexture")
            go = t.get("m_GameObject", {})
            nome = None
            try:
                g = o.assets_file.objects[go["m_PathID"]].read_typetree() if go.get("m_FileID", 0) == 0 else None
                nome = g["m_Name"] if g else None
            except Exception: pass
            out["cams"].append({"arq": arq, "pid": o.path_id, "go": nome, "tt": tt, "chaves": [k for k in t if "arget" in k]})
        elif n == "RenderTexture":
            out["rts"].append({"arq": arq, "pid": o.path_id, "nome": t.get("m_Name"), "w": t.get("m_Width"), "h": t.get("m_Height"), "df": t.get("m_DepthFormat"), "campos": {k: v for k, v in t.items() if not isinstance(v, (dict, list))}})
        else:
            texs = t.get("m_SavedProperties", {}).get("m_TexEnvs", [])
            out["mats"].append({"arq": arq, "pid": o.path_id, "nome": t.get("m_Name"), "shader": t.get("m_Shader"), "texs": texs})
json.dump(out, open(sys.argv[2], "w"), default=str)
print(len(out["cams"]), len(out["rts"]), len(out["mats"]), len(out["erros"]))
