# Diferença entre duas capturas: fração de pixels com |Δ| > 24 em algum canal e Δ médio,
# na imagem inteira ou num recorte x0,y0,x1,y1. Uso: difere.py a.png b.png [x0,y0,x1,y1]
import sys
from PIL import Image, ImageChops
a = Image.open(sys.argv[1]).convert("RGB"); b = Image.open(sys.argv[2]).convert("RGB")
if len(sys.argv) > 3:
    r = tuple(int(v) for v in sys.argv[3].split(",")); a = a.crop(r); b = b.crop(r)
d = ImageChops.difference(a, b)
px = list(d.get_flattened_data()) if hasattr(d, "get_flattened_data") else list(d.getdata()); n = len(px)
alt = sum(1 for p in px if max(p) > 24)
media = sum(sum(p) for p in px) / (3 * n)
print(f"alterados={alt / n:.4f} delta_medio={media:.2f}")
