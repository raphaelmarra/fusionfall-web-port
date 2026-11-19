# Compara o tamanho de todo campo array do cnOptionMode: original (main.unity3d) x cena convertida (Inicio.unity).
import re, sys, UnityPy
orig = None
for o in UnityPy.load("game-assets/beta-20100104/main.unity3d").objects:
    if o.class_id == 114:
        try: t = o.read_typetree()
        except Exception: continue
        if "LPDownFlag" in t: orig = t; break
txt = open("client/Assets/Convertido/Inicio.unity", encoding="utf-8").read()
doc = next(d for d in re.split(r"\n--- !u!\d+ &-?\d+[^\n]*\n", txt) if "cff461f491ab04d3bba00d8c7ff1bce1" in d and "m_Script" in d)
cena = {}
atual = None
for linha in doc.split("\n"):
    m = re.match(r"^  (\w+):(.*)$", linha)
    if m:
        atual = m.group(1); resto = m.group(2).strip()
        cena[atual] = [] if resto == "" else resto
    elif linha.startswith("  - ") and isinstance(cena.get(atual), list):
        cena[atual].append(linha)
dif = 0
for k, v in orig.items():
    if not isinstance(v, list): continue
    c = cena.get(k)
    nc = len(c) if isinstance(c, list) else ("ausente" if c is None else f"escalar {c!r}")
    marca = "" if nc == len(v) else "  <-- DIFERE"
    dif += bool(marca); print(f"{k}: original {len(v)}, cena {nc}{marca}")
print("campos array que diferem:", dif)
