# Compara o alfa de texturas de fundo de painel: original (typetree, DXT) x convertido (UnityPy).
# Uso: alfa-texturas.py <original> <convertido> nome1 nome2 ...
import sys, UnityPy, numpy as np, texture2ddecoder
from PIL import Image
SAIDA = "/Users/rm/Projects/fusionfall/tests/bench/2026-11-19-camada-azul/"
NOMES = sys.argv[3:]
def mede(rotulo, nome, w, h, fmt, img):
    a = np.asarray(img)[:, :, 3]
    c = a[h//4:3*h//4, w//4:3*w//4]
    print(f"{rotulo}\t{nome}\t{w}x{h}\tfmt={fmt}\talfa min={a.min()} max={a.max()} media={a.mean():.1f}\tcentro media={c.mean():.1f} min={c.min()} max={c.max()}")
    img.save(SAIDA + f"{rotulo}-{nome}.png")
def original(caminho):
    for o in UnityPy.load(caminho).objects:
        if o.class_id != 28: continue
        t = o.read_typetree(); n = t["m_Name"]
        if n not in NOMES: continue
        w, h, f, d = t["m_Width"], t["m_Height"], t["m_TextureFormat"], bytes(t["image data"])
        if f == 12: raw = texture2ddecoder.decode_bc3(d, w, h)
        elif f == 10: raw = texture2ddecoder.decode_bc1(d, w, h)
        else: print("formato", f, n); continue
        img = Image.frombytes("RGBA", (w, h), raw, "raw", "BGRA").transpose(Image.FLIP_TOP_BOTTOM)
        mede("original", n, w, h, f, img)
def convertido(caminho):
    for o in UnityPy.load(caminho).objects:
        if o.type.name != "Texture2D": continue
        d = o.read()
        if d.m_Name not in NOMES: continue
        img = d.image.convert("RGBA"); mede("convertido", d.m_Name, img.width, img.height, d.m_TextureFormat, img)
original(sys.argv[1]); convertido(sys.argv[2])
