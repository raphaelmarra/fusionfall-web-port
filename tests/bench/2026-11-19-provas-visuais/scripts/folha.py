# Junta capturas numa folha 2 colunas, cada uma reduzida à metade, com o nome embaixo.
# Uso: folha.py saida.png a.png b.png ...
import sys
from PIL import Image, ImageDraw
ims = [Image.open(p).convert("RGB").resize((510, 319)) for p in sys.argv[2:]]
lin = (len(ims) + 1) // 2
f = Image.new("RGB", (1020, lin * 335), "white"); d = ImageDraw.Draw(f)
for i, (im, p) in enumerate(zip(ims, sys.argv[2:])):
    x, y = (i % 2) * 510, (i // 2) * 335
    f.paste(im, (x, y)); d.text((x + 5, y + 320), p.split("/")[-1], fill="black")
f.save(sys.argv[1])
