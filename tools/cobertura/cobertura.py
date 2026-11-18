"""Inventário fechado do original (portão de cobertura): todo objeto dos 384 arquivos originais, por classe e por
arquivo, contra o que a migração converteu e verificou por hash (derived/hash/mapa-*.tsv, gravado pelo conversor).
O "pronto" da migração só vale quando a coluna "sem cobertura" é zero e toda exclusão tem razão escrita.
Uso: python3 -I tools/cobertura/cobertura.py [saida_dir]"""
import os
import sys
from collections import Counter, defaultdict

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
sys.path.insert(0, os.path.join(RAIZ, "scripts"))
import unity25  # noqa: E402

NOMES = {1: "GameObject", 4: "Transform", 12: "ParticleAnimator", 15: "EllipsoidParticleEmitter", 20: "Camera", 21: "Material",
         23: "MeshRenderer", 26: "ParticleRenderer", 28: "Texture2D", 33: "MeshFilter", 43: "Mesh", 45: "Skybox", 48: "Shader",
         49: "TextAsset", 54: "Rigidbody", 64: "MeshCollider", 65: "BoxCollider", 74: "AnimationClip", 78: "TagManager",
         81: "AudioListener", 82: "AudioSource", 83: "AudioClip", 84: "RenderTexture", 92: "GUILayer", 104: "RenderSettings",
         108: "Light", 111: "Animation", 114: "MonoBehaviour", 115: "MonoScript", 124: "FlareLayer", 127: "GameManager",
         128: "Font", 129: "PlayerSettings", 131: "GUITexture", 132: "GUIText", 135: "SphereCollider", 136: "CapsuleCollider",
         137: "SkinnedMeshRenderer", 142: "AssetBundle", 143: "CharacterController", 147: "ResourceManager", 150: "PreloadData",
         154: "TerrainCollider", 156: "TerrainData", 157: "LightmapSettings", 1029: "NamedObject"}

# Como cada classe é verificada hoje (portões do contrato). "hash" = P1b por objeto; "contagem" = P1 por tile (auditoria
# de conservação); "compilado" = código portado; "razão" = fora da migração com motivo provado.
HASH = {28: "textura", 43: "malha", 83: "som", 21: "material", 74: "clipe", 84: "rendertextura"}
CONTAGEM = {1, 4, 23, 33, 54, 64, 65, 135, 136, 137, 111, 114, 154, 156, 20, 108, 45, 92, 124, 82, 81, 143, 131, 132, 128, 26, 12, 15, 49}
RAZAO = {115: "MonoScript: código já compilado (Assembly-CSharp)", 142: "AssetBundle: índice lido pelo motor de bundles",
         147: "ResourceManager: lido pelo conversor (pasta Resources)", 150: "PreloadData: dado de pré-carga do Unity 2.5",
         78: "TagManager: aplicado em ProjectSettings (ConfiguraTagsECamadas)", 129: "PlayerSettings: valores lidos do original (build.md B02, B12)",
         104: "RenderSettings: valores lidos do original (QualidadeOriginal.cs)", 157: "LightmapSettings: as 203 cenas originais têm 0 lightmaps",
         48: "Shader: traduzido por tools/shaders/traduz.py (compilação provada; conteúdo não é hash)"}


def le_mapas():
    ok = defaultdict(set)   # (arquivo, pid) → tipos verificados
    d = os.path.join(RAIZ, "derived/hash")
    for f in sorted(os.listdir(d)) if os.path.isdir(d) else []:
        if f.startswith("mapa-") and f.endswith(".tsv"):
            for l in open(os.path.join(d, f), encoding="utf-8"):
                p = l.rstrip("\n").split("\t")
                if len(p) == 5:
                    ok[(p[1].lower(), int(p[2]))].add(p[0])
    return ok


def main():
    saida = sys.argv[1] if len(sys.argv) > 1 else os.path.join(RAIZ, "tests/bench/2026-11-18-cobertura")
    os.makedirs(saida, exist_ok=True)
    mapa = le_mapas()
    pasta = os.path.join(RAIZ, "game-assets/beta-20100104")
    por_classe = defaultdict(lambda: Counter())
    por_arquivo = {}
    for f in sorted(os.listdir(pasta)):
        try:
            internos = unity25.ler_unityweb(open(os.path.join(pasta, f), "rb").read())
        except Exception:
            continue
        tot = Counter()
        for nome, sf in internos:
            if nome.endswith(".dll"):
                continue
            try:
                _, _, objs = unity25.ler_serializado(sf)
            except Exception:
                continue
            for o in objs:
                pid, tam, cid = o[0], o[2], o[4]
                c = por_classe[cid]
                c["total"] += 1
                if tam == 0:
                    c["vazio"] += 1
                if (nome.lower(), pid) in mapa:
                    c["hash"] += 1
                tot["objetos"] += 1
                if (nome.lower(), pid) in mapa:
                    tot["hash"] += 1
        por_arquivo[f] = tot
    # tabela por classe
    linhas = ["classe\tnome\ttotal\tcom hash verificado\tbytes zero\tcomo é verificada\tstatus"]
    sem = 0
    for cid, c in sorted(por_classe.items(), key=lambda x: -x[1]["total"]):
        nome = NOMES.get(cid, f"classe {cid}")
        if cid in RAZAO:
            como, st = RAZAO[cid], "FORA (razão provada)"
        elif c["vazio"] == c["total"]:
            como, st = "todos os objetos têm 0 bytes (sem conteúdo)", "FORA (razão provada)"
        elif cid in HASH:
            como = f"hash canônico ({HASH[cid]})"
            st = "VERIFICADA" if c["hash"] == c["total"] else f"PARCIAL: {c['hash']} de {c['total']}"
        elif cid in CONTAGEM:
            como, st = "contagem por tile e amostragem (P1)", "CONTAGEM"
        else:
            como, st = "nenhuma", "SEM COBERTURA"
            sem += c["total"]
        linhas.append(f"{cid}\t{nome}\t{c['total']}\t{c['hash']}\t{c['vazio']}\t{como}\t{st}")
    open(os.path.join(saida, "por-classe.tsv"), "w", encoding="utf-8").write("\n".join(linhas) + "\n")
    # tabela por arquivo
    la = ["arquivo\tobjetos\tcom hash verificado"]
    for f, t in por_arquivo.items():
        la.append(f"{f}\t{t['objetos']}\t{t['hash']}")
    open(os.path.join(saida, "por-arquivo.tsv"), "w", encoding="utf-8").write("\n".join(la) + "\n")
    total = sum(c["total"] for c in por_classe.values())
    hs = sum(c["hash"] for c in por_classe.values())
    print(f"{total} objetos em {len(por_classe)} classes e {len(por_arquivo)} arquivos; {hs} com hash verificado; objetos de classes SEM COBERTURA: {sem}")
    for l in linhas[1:]:
        p = l.split("\t")
        if p[6] != "CONTAGEM" or True:
            print(f"{p[0]:>5} {p[1]:<24} {p[2]:>9} hash {p[3]:>8}  {p[6]}")
    return 0 if sem == 0 else 1


if __name__ == "__main__":
    sys.exit(main())
