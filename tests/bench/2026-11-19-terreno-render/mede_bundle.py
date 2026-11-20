"""Mede o terreno convertido de um tile nos bundles (só leitura).
Uso: .venv/bin/python -I tests/bench/2026-11-19-terreno-render/mede_bundle.py derived/webgl-trabalho/bundles/mundo/map_13_02"""
import sys, collections
import UnityPy
env = UnityPy.load(sys.argv[1])
tipos = collections.Counter(o.type.name for o in env.objects)
print("tipos:", dict(tipos))
for o in env.objects:
    if o.type.name == "TerrainData":
        d = o.read_typetree()
        sd = d.get("m_SplatDatabase", {})
        print("TerrainData", d.get("m_Name"), "camadas", len(sd.get("m_TerrainLayers", [])), "alfas", len(sd.get("m_AlphaTextures", [])), "res", sd.get("m_AlphamapResolution"), "basemap", sd.get("m_BaseMapResolution"))
        print("  chaves:", list(d.keys()))
        print("  splat chaves:", list(sd.keys()))
    if o.type.name == "Material":
        d = o.read_typetree()
        if "terreno" in d.get("m_Name", "").lower():
            print("Material", d["m_Name"], "shader", d["m_Shader"], "kw", d.get("m_ValidKeywords") or d.get("m_ShaderKeywords"))
            for t in d["m_SavedProperties"]["m_TexEnvs"]:
                print("   tex", t[0] if isinstance(t, (list, tuple)) else t)
