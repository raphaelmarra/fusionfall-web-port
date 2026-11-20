"""Ajustes de amostragem (filtro, aniso, mipBias, mips) das texturas de camada do terreno original de um tile.
Só leitura. Uso: .venv/bin/python -I aniso_original.py Map_13_02"""
import importlib.util, os, sys
R = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../.."))
spec = importlib.util.spec_from_file_location("confere", os.path.join(R, "tools/terreno/confere.py"))
cf = importlib.util.module_from_spec(spec); spec.loader.exec_module(cf)
org = cf.Original(); tile = sys.argv[1]
cena = org.arquivo("buildplayer-" + tile.lower())
for pid, (_i, _t, tid, cid) in cena["objs"].items():
    if cid != 114: continue
    t = cena["tipos"].get(tid) or cena["tipos"].get(cid)
    if t is not None and any(c.n == "m_TerrainData" for c in t.c):
        mb = org.le(cena, pid)
arq, pid = org.resolve(cena, mb["m_TerrainData"])
td = org.le(arq, pid)
for i, s in enumerate(td["m_SplatDatabase"]["m_Splats"]):
    a, tp = org.resolve(arq, s["texture"])
    if a is None: print(i, "não resolve"); continue
    x = org.le(a, tp)
    print(i, x.get("m_Name"), x.get("m_Width"), x.get("m_Height"), "fmt", x.get("m_TextureFormat"), "mipmap", x.get("m_MipMap"), "ajustes", x.get("m_TextureSettings"), "modo", s.get("mode"))
for pp in td["m_SplatDatabase"]["m_AlphaTextures"]:
    a, tp = org.resolve(arq, pp)
    x = org.le(a, tp)
    print("alfa", x.get("m_Name"), x.get("m_Width"), "fmt", x.get("m_TextureFormat"), "mipmap", x.get("m_MipMap"), "ajustes", x.get("m_TextureSettings"))
print("terreno chaves", [k for k in td.keys()], "splat chaves", list(td["m_SplatDatabase"].keys()))
print("lightmap", td.get("m_Lightmap") if "m_Lightmap" in td else "-")
