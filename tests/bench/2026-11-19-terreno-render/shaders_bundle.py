"""Lista shaders, materiais de terreno e camadas de um bundle (só leitura)."""
import sys
import UnityPy
for caminho in sys.argv[1:]:
    env = UnityPy.load(caminho)
    print("==", caminho)
    for o in env.objects:
        n = o.type.name
        if n == "Shader":
            d = o.read_typetree()
            ps = d.get("m_ParsedForm", {})
            nome = ps.get("m_Name") if ps else d.get("m_Name")
            deps = d.get("m_Dependencies")
            subs = ps.get("m_SubShaders", []) if ps else []
            npass = [len(s.get("m_Passes", [])) for s in subs]
            plats = d.get("platforms")
            print(f"Shader pid={o.path_id} nome={nome} subshaders={len(subs)} passes={npass} plataformas={plats} deps={deps}")
            if ps:
                print("    deps nomeadas:", ps.get("m_Dependencies"), "fallback:", ps.get("m_FallbackName"))
        elif n == "TerrainData":
            d = o.read_typetree()
            print("TerrainData preload:", d.get("m_PreloadShaders"))
        elif n == "Material":
            d = o.read_typetree()
            if "terreno" in d.get("m_Name", "").lower():
                print("Material", d["m_Name"], "shader", d["m_Shader"])
                for t in d["m_SavedProperties"]["m_TexEnvs"]:
                    print("   tex", t)
        elif n == "TerrainLayer":
            d = o.read_typetree()
            print("TerrainLayer", d.get("m_Name"), "diffuse", d.get("m_DiffuseTexture"), "tile", d.get("m_TileSize"), "off", d.get("m_TileOffset"), "remap", d.get("m_DiffuseRemapMin"), d.get("m_DiffuseRemapMax"))
