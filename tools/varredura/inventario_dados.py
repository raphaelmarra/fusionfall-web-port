"""Inventário dos dados originais: conta cada classe de objeto nos 384 arquivos da versão e marca
se o conversor (client/Assets/Editor/S5/S5Tile.cs e ConversorDeBundles) já trata a classe.
O que aparece como "sem conversor" é lacuna do comando único de migração.
A classe em que todo objeto tem 0 bytes sai como "fora: sem conteúdo" (medido aqui, item A29).
O script também lê os `case` de Nativo e LigaComponentes no S5Tile.cs e avisa quando o conversor
trata uma classe que o conjunto CONVERTE não tem (o defeito que deixou 12, 15 e 26 para trás).
Uso: python3 -I tools/varredura/inventario_dados.py [--json saida.json]"""
import json
import os
import re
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
         124: "FlareLayer", 128: "Font", 131: "GUITexture", 132: "GUIText", 135: "SphereCollider",
         136: "CapsuleCollider", 137: "SkinnedMeshRenderer", 142: "AssetBundle", 143: "CharacterController",
         145: "WheelCollider", 147: "ResourceManager", 150: "PreloadData", 152: "MovieTexture", 154: "TerrainCollider",
         156: "TerrainData", 157: "LightmapSettings"}

# Estado no conversor em 2026-11-17, lido no S5Tile.cs (função que trata cada classe):
#   CriaArvore: 1, 4. LigaComponentes: 23, 33, 111 (Animacao), 114 (Script/LigaScript), 137 (Pele).
#   Nativo: 20, 54, 64, 65, 81, 82, 108, 131, 132, 135, 136, 143; partículas 12 (Animador),
#   15 (Emissor) e 26 (Renderizador).
#   Por referência: 21 MaterialDe, 28 TexturaDe, 43 MalhaDe, 49 TextoDe, 74 ClipeDe, 83 AudioDe, 128 FonteDe.
#   156 Terreno (via Script, campo m_TerrainData); 154: Terrain.CreateTerrainGameObject já cria o colisor.
# A classe 127 saiu do NOMES: a árvore de tipos diz GameManager, não HaloLayer (um Behaviour, como o 124).
CONVERTE = {1, 4, 12, 15, 20, 21, 23, 26, 28, 33, 43, 49, 54, 64, 65, 74, 81, 82, 83, 108, 111, 114, 128, 131, 132,
            135, 136, 137, 143, 154, 156}
CONVERSOR = os.path.join(RAIZ, "client/Assets/Editor/S5/S5Tile.cs")
FORA = {115: "código já compilado", 142: "índice do bundle (lido pelo motor)", 147: "índice de Resources (lido pelo motor)",
        150: "dado de pré-carga", 78: "configuração do projeto", 104: "configuração de cena", 157: "configuração de cena",
        48: "shader: tradutor ARB→HLSL (a escrever)"}


def corpo(txt, assinatura):
    """Corpo de um método C#, da assinatura até a chave que fecha o primeiro bloco."""
    i = txt.index("{", txt.index(assinatura))
    nivel = 0
    for j in range(i, len(txt)):
        nivel += {"{": 1, "}": -1}.get(txt[j], 0)
        if nivel == 0:
            return txt[i:j + 1]
    raise ValueError(f"método sem fim: {assinatura}")


def casos_do_conversor():
    """Classes tratadas por `case N:` nos métodos Nativo e LigaComponentes (só esses dois corpos;
    o switch de tags do mesmo arquivo usa case 1..7 e não é classe)."""
    txt = open(CONVERSOR, encoding="utf-8", errors="ignore").read()
    casos = set()
    for assinatura in ("Component Nativo(", "void LigaComponentes("):
        casos |= {int(n) for n in re.findall(r"\bcase\s+(\d+)\s*:", corpo(txt, assinatura))}
    return casos


def main():
    pasta = os.path.join(RAIZ, "game-assets/beta-20100104")
    total = Counter()
    por_arquivo = Counter()
    bytes_por_classe = Counter()
    arvore = {}
    for f in sorted(os.listdir(pasta)):
        try:
            internos = unity25.ler_unityweb(open(os.path.join(pasta, f), "rb").read())
        except Exception:
            continue
        for nome, sf in internos:
            if nome.endswith(".dll"):
                continue
            try:
                _, tipos, objs = unity25.ler_serializado(sf)
            except Exception:
                continue
            for cid, t in tipos.items():
                arvore.setdefault(cid, t["tipo"])
            c = Counter(o[4] for o in objs)
            total.update(c)
            for o in objs:
                bytes_por_classe[o[4]] += o[2]
            for k in c:
                por_arquivo[k] += 1
    linhas = []
    for cid, n in total.most_common():
        # Sem nome conhecido: o tipo-raiz da árvore, que nos gerenciadores é a classe-base (GameManager).
        nome = NOMES.get(cid) or (f"classe {cid} ({arvore[cid]})" if cid in arvore else f"classe {cid}")
        if cid in CONVERTE:
            estado = "converte"
        elif cid in FORA:
            estado = "fora: " + FORA[cid]
        elif bytes_por_classe[cid] == 0:
            estado = "fora: sem conteúdo (0 bytes em todos os objetos)"
        else:
            estado = "SEM CONVERSOR"
        linhas.append({"classe": cid, "nome": nome, "arvore": arvore.get(cid, ""), "objetos": n,
                       "arquivos": por_arquivo[cid], "bytes": bytes_por_classe[cid], "estado": estado})
    print(f"{sum(total.values())} objetos em {len(total)} classes")
    for l in linhas:
        print(f"{l['classe']:5d} {l['nome']:34s} {l['objetos']:8d} objetos em {l['arquivos']:4d} arquivos "
              f"{l['bytes']:11d} bytes  {l['estado']}")
    grupos = ("converte", "fora: sem conteúdo", "fora", "SEM CONVERSOR")
    contagem = Counter(next(g for g in grupos if l["estado"].startswith(g)) for l in linhas)
    print("classes por estado:", dict(contagem))
    casos = casos_do_conversor()
    sem_registro = sorted(c for c in casos - CONVERTE if c in total)
    print(f"case do conversor (Nativo, LigaComponentes) fora do CONVERTE e presentes nos dados: {sem_registro or 'nenhum'}")
    if "--json" in sys.argv:
        json.dump(linhas, open(sys.argv[sys.argv.index("--json") + 1], "w"), ensure_ascii=False, indent=1)


if __name__ == "__main__":
    main()
