"""Resolve a textura de cada camada do terreno de um tile nos bundles convertidos e mede (só leitura).
Uso: python -I texturas_camadas.py <pasta mundo> <tile> <pasta de saída>"""
import os, sys, glob
import numpy as np
import UnityPy
pasta, tile, saida = sys.argv[1], sys.argv[2], sys.argv[3]
os.makedirs(saida, exist_ok=True)
alvo = os.path.join(pasta, tile)
env = UnityPy.load(alvo)
# dependências: cabeçalho de externos do arquivo serializado
sf = list(env.files.values())[0]
cab = None
for nome, f in sf.files.items():
    if hasattr(f, "externals"):
        cab = f
        break
exts = [e.path for e in cab.externals]
print("externos:", exts)
# índice CAB -> bundle
indice = {}
for b in glob.glob(os.path.join(pasta, "*")):
    if b.endswith(".manifest"): continue
    try:
        e = UnityPy.load(b)
        for f in e.files.values():
            for n in getattr(f, "files", {}):
                indice[n.lower()] = b
    except Exception as ex:
        pass
def arquivo_ext(i):
    p = exts[i - 1].split("/")[-1].lower()
    b = indice.get(p)
    if not b: return None
    e = UnityPy.load(b)
    for f in e.files.values():
        for n, sfx in getattr(f, "files", {}).items():
            if n.lower() == p: return sfx
camadas = []
for o in env.objects:
    if o.type.name == "TerrainLayer":
        d = o.read_typetree()
        camadas.append((int(d["m_Name"].split("camada")[-1]), d))
camadas.sort(key=lambda x: x[0])
for i, d in camadas:
    pp = d["m_DiffuseTexture"]
    sfx = cab if pp["m_FileID"] == 0 else arquivo_ext(pp["m_FileID"])
    if sfx is None:
        print(i, "externo não achado", pp); continue
    obj = sfx.objects.get(pp["m_PathID"])
    if obj is None:
        print(i, "objeto não achado", pp); continue
    t = obj.read()
    tt = obj.read_typetree()
    img = t.image
    a = np.asarray(img.convert("RGB")).astype(float)
    img.convert("RGB").save(os.path.join(saida, f"camada{i:02d}-{t.m_Name}.png"))
    print(f"camada {i:2d} {t.m_Name:28s} {t.m_Width}x{t.m_Height} formato {tt.get('m_TextureFormat')} mips {tt.get('m_MipCount')} filtro {tt.get('m_TextureSettings',{}).get('m_FilterMode')} wrap {tt.get('m_TextureSettings',{}).get('m_WrapU')} média {a.mean(axis=(0,1)).round(1)} desvio {a.std(axis=(0,1)).round(1)} tile {d['m_TileSize']}")
