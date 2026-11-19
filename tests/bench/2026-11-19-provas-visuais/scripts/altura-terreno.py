# Altura do terreno original num ponto local do tile (x, z), para comparar com a água.
# Uso: altura-terreno.py Map_13_02 x z
import UnityPy, sys
base = "game-assets/beta-20100104/"
tile, x, z = sys.argv[1], float(sys.argv[2]), float(sys.argv[3])
env = UnityPy.load(base + tile + ".unity3d", base + f"DongResources_{tile[4:]}.resourceFile")
for o in env.objects:
    if o.type.name != "TerrainCollider": continue
    r = o.read(); go = r.m_GameObject.read(); ty = 0.0
    for c in go.m_Component:
        cc = (c[1] if isinstance(c, (list, tuple)) else c.component).read()
        if type(cc).__name__ == "Transform": ty = cc.m_LocalPosition.y
    hm = r.m_TerrainData.read_typetree()["m_Heightmap"]; w = hm["m_Width"]; s = hm["m_Scale"]; a = hm["m_Heights"]
    for dz in (-8, 0, 8):
        linha = []
        for dx in (-8, 0, 8):
            xi, zi = round((x + dx) / s["x"]), round((z + dz) / s["z"])
            linha.append(round(ty + a[zi * w + xi] / 32767 * s["y"], 1))
        print(f"z={z + dz:.0f}", linha)
