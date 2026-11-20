"""Acha pontos do tile 13_02 pelo alfa convertido: rua (camada 12), calçada (13), controle (camada 4/6/7) e grama (0).
Só leitura. Saída: pontos.txt e mapa-camadas.png (cor = camada dominante)."""
import sys, os
import numpy as np
import UnityPy
from PIL import Image
b, saida = sys.argv[1], sys.argv[2]
env = UnityPy.load(b)
td = None; texs = {}
for o in env.objects:
    if o.type.name == "TerrainData": td = o.read_typetree()
    if o.type.name == "Texture2D": texs[o.path_id] = o
ats = td["m_SplatDatabase"]["m_AlphaTextures"]
pl = []
for pp in ats:
    t = texs[pp["m_PathID"]].read()
    a = np.asarray(t.image.convert("RGBA")).astype(float) / 255.0
    a = a[::-1]  # PIL linha 0 = topo; volta para v crescente (linha 0 = z 0)
    pl.append(a)
W = np.concatenate(pl, axis=2)  # [z][x][camada]
nl = len(td["m_SplatDatabase"]["m_TerrainLayers"])
W = W[:, :, :nl]
res = W.shape[0]; m = 512.0 / res
print("res", res, "metros por pixel", m, "soma média", W.sum(axis=2).mean().round(3))
dom = W.argmax(axis=2); wmax = W.max(axis=2)
cores = np.array([[90,160,60],[220,180,100],[120,80,40],[150,150,120],[110,100,40],[60,60,60],[100,100,60],[30,120,10],[80,90,45],[0,0,0],[0,0,0],[0,0,0],[255,0,255],[255,255,0],[0,255,255]], dtype=np.uint8)
img = cores[dom][::-1]
Image.fromarray(img).resize((512, 512), Image.NEAREST).save(os.path.join(saida, "mapa-camadas-13-02.png"))
cont = {l: int((dom == l).sum()) for l in range(nl)}
print("pixels por camada dominante:", cont)
def perto(z, x, r=128):
    return abs(z - 128) + abs(x - 128)
linhas = []
for nome, cam, extra in [("rua", 12, None), ("calcada", 13, None), ("controle4", 4, None), ("controle6", 6, None), ("controle7", 7, None), ("grama", 0, None)]:
    zs, xs = np.where((dom == cam) & (W[:, :, cam] > 0.9))
    if len(zs) == 0:
        linhas.append(f"{nome}: nenhum pixel com camada {cam} > 0.9"); continue
    # prefere pixel cercado (janela 5x5 toda da mesma camada) e perto do centro
    melhor = None
    for z, x in zip(zs, xs):
        if z < 3 or x < 3 or z > res - 4 or x > res - 4: continue
        if (dom[z-2:z+3, x-2:x+3] == cam).all():
            d = perto(z, x)
            if melhor is None or d < melhor[0]: melhor = (d, z, x)
    if melhor is None: linhas.append(f"{nome}: sem janela 5x5"); continue
    _, z, x = melhor
    lx, lz = (x + 0.5) * m, (z + 0.5) * m
    linhas.append(f"{nome}: camada {cam} pixel z={z} x={x} local x={lx:.1f} z={lz:.1f} mundo /goto {6656+lx:.0f} {1024+lz:.0f}  pesos " + " ".join(f"{i}:{W[z,x,i]:.2f}" for i in range(nl) if W[z,x,i] > 0.01))
# rua ao lado de calçada: pixel de rua com calçada a até 3 px
zs, xs = np.where((dom == 12) & (W[:, :, 12] > 0.9))
melhor = None
for z, x in zip(zs, xs):
    if z < 6 or x < 6 or z > res - 7 or x > res - 7: continue
    jan = dom[z-3:z+4, x-3:x+4]
    if (jan == 13).sum() >= 8 and (jan == 12).sum() >= 20:
        d = perto(z, x)
        if melhor is None or d < melhor[0]: melhor = (d, z, x)
if melhor:
    _, z, x = melhor; lx, lz = (x + 0.5) * m, (z + 0.5) * m
    linhas.append(f"rua+calcada: pixel z={z} x={x} local x={lx:.1f} z={lz:.1f} mundo /goto {6656+lx:.0f} {1024+lz:.0f}")
c = W[128, 128]
linhas.append("centro (256,256): " + " ".join(f"{i}:{c[i]:.2f}" for i in range(nl) if c[i] > 0.01))
open(os.path.join(saida, "pontos.txt"), "w").write("\n".join(linhas) + "\n")
print("\n".join(linhas))
