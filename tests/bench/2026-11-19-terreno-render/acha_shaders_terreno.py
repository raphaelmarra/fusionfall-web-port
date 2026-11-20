"""Procura os shaders de terreno (Lightmap-FirstPass/AddPass) em todos os bundles de uma pasta; mostra dependências e
subshaders. Só leitura. Uso: python -I acha_shaders_terreno.py <pasta bundles>"""
import sys, glob, os, collections
import UnityPy
achados = collections.defaultdict(list)
for b in sorted(glob.glob(os.path.join(sys.argv[1], "**", "*"), recursive=True)):
    if b.endswith(".manifest") or os.path.isdir(b): continue
    try: env = UnityPy.load(b)
    except Exception: continue
    for o in env.objects:
        if o.type.name != "Shader": continue
        try: d = o.read_typetree()
        except Exception as e: continue
        ps = d.get("m_ParsedForm") or {}
        nome = ps.get("m_Name", "")
        if "Splatmap/Lightmap-FirstPass" in nome or "Splatmap/Lightmap-AddPass" in nome or "Lightmap-BaseMap" in nome:
            subs = ps.get("m_SubShaders", [])
            achados[nome].append((os.path.relpath(b, sys.argv[1]), o.path_id, len(subs), [len(s["m_Passes"]) for s in subs], d.get("m_Dependencies"), ps.get("m_Dependencies"), len(d.get("compressedBlob") or [])))
for n, l in achados.items():
    print("==", n, "cópias", len(l))
    for x in l[:6]: print("  ", x)
