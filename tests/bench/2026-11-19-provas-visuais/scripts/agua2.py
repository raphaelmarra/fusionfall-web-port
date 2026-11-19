# Rascunho anterior ao agua-malha.py.
# Água nos tiles originais da zona livre: carrega o tile e os resourceFiles juntos e resolve
# o shader de cada material dos renderers. Conta renderers por shader com "water" no nome.
import UnityPy, sys, re, collections
base = "game-assets/beta-20100104/"
recursos = sys.argv[1].split(",")
for tile in sys.argv[2:]:
    xy = tile[4:]
    arqs = [base + tile + ".unity3d"] + [base + r for r in recursos] + [base + f"DongResources_{xy}.resourceFile"]
    env = UnityPy.load(*arqs)
    tilef = [f for f in env.files.values()][0]
    cont = collections.Counter(); pos = {}
    for o in env.objects:
        if o.type.name != "MeshRenderer": continue
        if not o.assets_file.name.lower().startswith(("map", "cab")) and "unity3d" not in str(o.assets_file.parent.name if o.assets_file.parent else ""): pass
        try: r = o.read()
        except Exception: continue
        for m in r.m_Materials:
            try:
                mat = m.read(); sh = mat.m_Shader.read(); nome = sh.m_Name if hasattr(sh, "m_Name") else str(sh)
            except Exception as e: continue
            if re.search("water", nome, re.I):
                cont[(nome, mat.m_Name)] += 1
                if (nome, mat.m_Name) not in pos:
                    go = r.m_GameObject.read(); pos[(nome, mat.m_Name)] = go.m_Name
    print(tile, dict(cont), pos)
