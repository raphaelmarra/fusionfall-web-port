# DESCARTADO: supõe a água em y = 0, e isso é falso (a malha ffWater fica em y −53,5 no 13_02). Ver agua-malha.py.
# Onde o terreno fica abaixo do plano de água (y = 0) em cada tile original.
# Lê o TerrainData do tile (alturas × escala) e a posição do Terrain; imprime a fração de
# pontos abaixo de 0 e o ponto mais fundo, em coordenadas do jogo (unidade × 100).
import UnityPy, sys
base = "game-assets/beta-20100104/"
for tile in sys.argv[1:]:
    xy = tile[4:]
    env = UnityPy.load(base + tile + ".unity3d", base + f"DongResources_{xy}.resourceFile")
    for o in env.objects:
        if o.type.name != "TerrainCollider": continue
        try:
            tc = o.read_typetree()
        except Exception as e: print(tile, "erro", e); continue
        go = o.assets_file.objects[tc["m_GameObject"]["m_PathID"]].read_typetree()
        tr = None
        for c in go["m_Component"]:
            pp = (c[1] if isinstance(c, (list, tuple)) else c["component"])
            ob = o.assets_file.objects.get(pp["m_PathID"])
            if ob and ob.type.name == "Transform": tr = ob.read_typetree()
        pos = tr["m_LocalPosition"]
        td_ref = tc["m_TerrainData"]
        td = None
        for f in env.files.values():
            pass
        # resolve PPtr externo
        r = o.read()
        try: tdo = r.m_TerrainData.read_typetree()
        except Exception as e: print(tile, "terraindata", e); continue
        hm = tdo["m_Heightmap"]
        w, h = hm["m_Width"], hm["m_Height"]; sc = hm["m_Scale"]
        alt = hm["m_Heights"]
        abaixo = []
        for i, v in enumerate(alt):
            y = pos["y"] + (v / 32766.0) * sc["y"]
            if y < 0: abaixo.append((y, i))
        frac = len(abaixo) / len(alt)
        if abaixo:
            y, i = min(abaixo); zi, xi = divmod(i, w)
            gx = (pos["x"] + xi * sc["x"]) * 100; gz = (pos["z"] + zi * sc["z"]) * 100
            # centro dos pontos abaixo
            cx = sum(pos["x"] + (j % w) * sc["x"] for _, j in abaixo) / len(abaixo) * 100
            cz = sum(pos["z"] + (j // w) * sc["z"] for _, j in abaixo) / len(abaixo) * 100
            print(f"{tile} {go['m_Name']} abaixo={frac:.3f} fundo y={y:.1f} em X={gx:.0f} Y={gz:.0f}; centro X={cx:.0f} Y={cz:.0f}", flush=True)
        else:
            print(f"{tile} {go['m_Name']} abaixo=0 (pos y {pos['y']:.1f}, escala y {sc['y']:.1f})", flush=True)
