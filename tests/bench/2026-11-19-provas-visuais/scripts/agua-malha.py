# Malha de cada renderer com shader ffWater (material ffWater, não ffPoison) nos tiles originais:
# caixa dos vértices em coordenadas de mundo e em coordenadas do jogo (× 100), sem rotação.
import UnityPy, sys, re
base = "game-assets/beta-20100104/"
comuns = ["Tutorial.resourceFile", "Effects.resourceFile", "CharacterCreation.resourceFile", "Freearea_shared.resourceFile"]
for tile in sys.argv[1:]:
    xy = tile[4:]
    env = UnityPy.load(base + tile + ".unity3d", *[base + r for r in comuns], base + f"DongResources_{xy}.resourceFile")
    for o in env.objects:
        if o.type.name != "MeshRenderer": continue
        r = o.read()
        nomes = []
        for m in r.m_Materials:
            try: nomes.append(m.read().m_Name)
            except Exception: nomes.append("?")
        if not any(n in ("ffWater", "ffPoison") for n in nomes): continue
        go = r.m_GameObject.read(); mf = None; tr = None
        for c in go.m_Component:
            pp = c[1] if isinstance(c, (list, tuple)) else getattr(c, "component", c)
            cc = pp.read(); k = type(cc).__name__
            if k == "MeshFilter": mf = cc
            if k == "Transform": tr = cc
        cad = []; t = tr
        while t is not None:
            cad.append((t.m_LocalPosition, t.m_LocalScale, t.m_LocalRotation)); t = t.m_Father.read() if t.m_Father.m_PathID else None
        try:
            mesh = mf.m_Mesh.read(); v = mesh.m_Vertices
            if v and hasattr(v[0], "x"): xs, ys, zs = [a.x for a in v], [a.y for a in v], [a.z for a in v]
            else: xs, ys, zs = v[0::3], v[1::3], v[2::3]
            if not xs: caixa = f"malha {mesh.m_Name} sem vértices legíveis (n={getattr(mesh,'m_VertexCount', '?')})"; raise StopIteration
            caixa = [(round(min(xs),1), round(max(xs),1)), (round(min(ys),1), round(max(ys),1)), (round(min(zs),1), round(max(zs),1))]
        except StopIteration: pass
        except Exception as e: caixa = "malha: " + str(e)[:80]
        print(tile, nomes, "ativo", go.m_IsActive, "cadeia", [(round(p.x,1), round(p.y,1), round(p.z,1), round(s.x,2), round(s.y,2), round(s.z,2)) for p, s, q in cad], "caixa local", caixa, flush=True)
