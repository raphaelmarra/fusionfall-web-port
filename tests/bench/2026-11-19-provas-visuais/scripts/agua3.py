# Água nos tiles originais da zona livre. Carrega cada tile com os resourceFiles de que ele
# depende (Tutorial, Effects, CharacterCreation, Freearea_shared e o DongResources do tile) e
# conta os MeshRenderers por shader cujo nome tem "water"; imprime a posição de um exemplo.
# Uso: .venv/bin/python -I agua3.py Map_13_02 Map_11_01 ...
import UnityPy, sys, re, collections
base = "game-assets/beta-20100104/"
comuns = ["Tutorial.resourceFile", "Effects.resourceFile", "CharacterCreation.resourceFile", "Freearea_shared.resourceFile"]
def nome_shader(sh):
    n = getattr(sh, "m_Name", "") or ""
    if n: return n
    s = getattr(sh, "m_Script", "")
    s = s if isinstance(s, str) else bytes(s).decode("latin1", "ignore")
    m = re.search(r'Shader\s+"([^"]+)"', s)
    return m.group(1) if m else "?"
for tile in sys.argv[1:]:
    xy = tile[4:]
    env = UnityPy.load(base + tile + ".unity3d", *[base + r for r in comuns], base + f"DongResources_{xy}.resourceFile")
    cont = collections.Counter(); ex = {}; total = 0
    for o in env.objects:
        if o.type.name != "MeshRenderer": continue
        r = o.read()
        for m in r.m_Materials:
            try: mat = m.read(); n = nome_shader(mat.m_Shader.read())
            except Exception: continue
            total += 1
            if re.search("water", n, re.I):
                k = (n, mat.m_Name); cont[k] += 1
                if k not in ex:
                    go = r.m_GameObject.read(); t = None
                    for c in go.m_Component:
                        pp = c[1] if isinstance(c, (list, tuple)) else getattr(c, "component", c)
                        cc = pp.read()
                        if type(cc).__name__ == "Transform": t = cc
                    p = [0.0, 0.0, 0.0]
                    while t is not None:
                        lp = t.m_LocalPosition; p = [p[0] + lp.x, p[1] + lp.y, p[2] + lp.z]
                        t = t.m_Father.read() if t.m_Father.m_PathID else None
                    ex[k] = (go.m_Name, [round(v, 1) for v in p])
    print(tile, "materiais resolvidos", total, {f"{a}/{b}": n for (a, b), n in cont.items()}, ex, flush=True)
