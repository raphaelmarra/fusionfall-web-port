# Rascunho anterior ao agua-malha.py; sem as dependências externas não resolve os materiais.
# Procura água nos tiles originais: GameObjects com renderer cujo material tem nome de água
# (ffwater/ffpoison/water) ou cujo nome tem "water". Imprime tile, nome, posição de mundo.
import UnityPy, sys, re
for arq in sys.argv[1:]:
    env = UnityPy.load(arq)
    af = next(iter(env.objects)).assets_file
    objs = af.objects
    ext = [e.path for e in af.externals]
    def tt(p): return objs[p].read_typetree()
    achados = []
    for p, o in objs.items():
        if o.type.name not in ("MeshRenderer", "Renderer"): continue
        d = o.read_typetree()
        nomes = []
        for m in d.get("m_Materials", []):
            fid, pid = m["m_FileID"], m["m_PathID"]
            if fid == 0 and pid in objs:
                try: nomes.append(objs[pid].read_typetree()["m_Name"])
                except Exception: nomes.append("?")
            else: nomes.append(f"ext{fid}:{pid}")
        go = tt(d["m_GameObject"]["m_PathID"])
        if any(re.search("water|poison", n, re.I) for n in nomes) or re.search("water", go["m_Name"], re.I):
            # posição de mundo aproximada: soma das posições locais (sem rotação/escala)
            tr = None
            for c in go["m_Component"]:
                cp = (c[1] if isinstance(c, (list, tuple)) else c["component"])["m_PathID"]
                if objs[cp].type.name == "Transform": tr = tt(cp)
            pos = [0, 0, 0]; t = tr
            while t:
                lp = t["m_LocalPosition"]; pos = [pos[0] + lp["x"], pos[1] + lp["y"], pos[2] + lp["z"]]
                t = tt(t["m_Father"]["m_PathID"]) if t["m_Father"]["m_PathID"] else None
            achados.append((go["m_Name"], nomes, [round(v) for v in pos]))
    print(arq.split("/")[-1], len(achados))
    for a in achados[:6]: print("   ", a)
