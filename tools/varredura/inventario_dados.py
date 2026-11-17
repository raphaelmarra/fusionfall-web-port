"""Inventário dos dados originais: conta cada classe de objeto nos 384 arquivos da versão e marca
se o conversor (client/Assets/Editor/S5/S5Tile.cs e ConversorDeBundles) já trata a classe.
O que aparece como "sem conversor" é lacuna do comando único de migração.
Uso: python3 -I tools/varredura/inventario_dados.py [--json saida.json]"""
import json
import os
import sys
from collections import Counter

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
sys.path.insert(0, os.path.join(RAIZ, "scripts"))
import unity25  # noqa: E402

# Nomes das classes do Unity (referência de IDs de classe do formato serializado).
NOMES = {1: "GameObject", 4: "Transform", 12: "ParticleAnimator", 15: "EllipsoidParticleEmitter", 20: "Camera",
         21: "Material", 23: "MeshRenderer", 26: "ParticleRenderer", 28: "Texture2D", 33: "MeshFilter", 43: "Mesh",
         45: "Skybox", 48: "Shader", 49: "TextAsset", 54: "Rigidbody", 64: "MeshCollider", 65: "BoxCollider",
         74: "AnimationClip", 78: "TagManager", 81: "AudioListener", 82: "AudioSource", 83: "AudioClip",
         84: "RenderTexture", 87: "MeshParticleEmitter", 88: "ParticleEmitter", 89: "Cubemap", 92: "GUILayer",
         102: "TextMesh", 104: "RenderSettings", 108: "Light", 111: "Animation", 114: "MonoBehaviour",
         115: "MonoScript", 119: "Projector", 120: "LineRenderer", 121: "Flare", 122: "Halo", 123: "LensFlare",
         124: "FlareLayer", 127: "HaloLayer", 128: "Font", 131: "GUITexture", 132: "GUIText", 135: "SphereCollider",
         136: "CapsuleCollider", 137: "SkinnedMeshRenderer", 142: "AssetBundle", 143: "CharacterController",
         145: "WheelCollider", 147: "ResourceManager", 150: "PreloadData", 152: "MovieTexture", 154: "TerrainCollider",
         156: "TerrainData", 157: "LightmapSettings"}

# 154 (TerrainCollider): Terrain.CreateTerrainGameObject já cria o colisor do terreno.
# Estado no conversor em 2026-11-17 (S5Tile.LigaComponentes, Nativo, Pele, Animacao, TexturaDe, AudioDe...).
CONVERTE = {64, 154, 1, 4, 20, 21, 23, 28, 33, 43, 54, 65, 74, 81, 82, 83, 108, 111, 114, 128, 131, 132, 135, 136, 137, 143, 156, 49}
FORA = {115: "código já compilado", 142: "índice do bundle (lido pelo motor)", 147: "índice de Resources (lido pelo motor)",
        150: "dado de pré-carga", 78: "configuração do projeto", 104: "configuração de cena", 157: "configuração de cena",
        48: "shader: tradutor ARB→HLSL (a escrever)"}


def main():
    pasta = os.path.join(RAIZ, "game-assets/beta-20100104")
    total = Counter()
    por_arquivo = Counter()
    for f in sorted(os.listdir(pasta)):
        try:
            internos = unity25.ler_unityweb(open(os.path.join(pasta, f), "rb").read())
        except Exception:
            continue
        for nome, sf in internos:
            if nome.endswith(".dll"):
                continue
            try:
                _, _, objs = unity25.ler_serializado(sf)
            except Exception:
                continue
            c = Counter(o[4] for o in objs)
            total.update(c)
            for k in c:
                por_arquivo[k] += 1
    linhas = []
    for cid, n in total.most_common():
        nome = NOMES.get(cid, f"classe {cid}")
        estado = "converte" if cid in CONVERTE else ("fora: " + FORA[cid] if cid in FORA else "SEM CONVERSOR")
        linhas.append({"classe": cid, "nome": nome, "objetos": n, "arquivos": por_arquivo[cid], "estado": estado})
    print(f"{sum(total.values())} objetos em {len(total)} classes")
    for l in linhas:
        print(f"{l['classe']:5d} {l['nome']:26s} {l['objetos']:8d} objetos em {l['arquivos']:4d} arquivos  {l['estado']}")
    if "--json" in sys.argv:
        json.dump(linhas, open(sys.argv[sys.argv.index("--json") + 1], "w"), ensure_ascii=False, indent=1)


if __name__ == "__main__":
    main()
