"""Componente Terrain e material do terreno numa cena convertida (bundle de cena). Só leitura."""
import sys, glob, os
import UnityPy
cena = sys.argv[1]
env = UnityPy.load(cena)
for o in env.objects:
    if o.type.name == "Terrain":
        d = o.read_typetree()
        print("Terrain:", {k: v for k, v in d.items() if k not in ("m_GameObject",)})
    if o.type.name == "Material":
        d = o.read_typetree()
        print("Material:", d["m_Name"], d["m_Shader"], "kw", d.get("m_ValidKeywords"), "fila", d.get("m_CustomRenderQueue"))
        for t in d["m_SavedProperties"]["m_TexEnvs"]:
            print("   tex", t)
