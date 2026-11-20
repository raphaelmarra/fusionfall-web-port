"""Conta o filtro (m_FilterMode) e o mip das texturas de alfa (SplatAlpha) dos terrenos originais do perfil. Só leitura.
Uso: .venv/bin/python -I filtro_alfas.py <perfil>"""
import importlib.util, os, sys, collections
R = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../.."))
spec = importlib.util.spec_from_file_location("confere", os.path.join(R, "tools/terreno/confere.py"))
cf = importlib.util.module_from_spec(spec); spec.loader.exec_module(cf)
org = cf.Original(); cont = collections.Counter(); exemplos = collections.defaultdict(list)
for tile in cf.perfil_tiles(sys.argv[1]):
    cena = org.arquivo("buildplayer-" + tile.lower())
    if cena is None: continue
    mb = None
    for pid, (_i, _t, tid, cid) in cena["objs"].items():
        if cid != 114: continue
        t = cena["tipos"].get(tid) or cena["tipos"].get(cid)
        if t is not None and any(c.n == "m_TerrainData" for c in t.c): mb = org.le(cena, pid)
    if mb is None: continue
    arq, pid = org.resolve(cena, mb["m_TerrainData"]); td = org.le(arq, pid)
    for k, pp in enumerate(td["m_SplatDatabase"]["m_AlphaTextures"]):
        a, tp = org.resolve(arq, pp); x = org.le(a, tp)
        f = x["m_TextureSettings"]["m_FilterMode"]; cont[(f, x.get("m_MipMap"))] += 1
        if f == 0: exemplos[tile].append(k)
print("(filtro, mipmap) -> texturas de alfa:", dict(cont))
print("tiles com alfa em filtro 0 (ponto):", dict(exemplos))
