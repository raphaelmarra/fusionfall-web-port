"""Gera a lista de portabilidade (docs/paridade/checklist.json e RESUMO.md)
a partir de três fontes: o servidor OpenFusion (vendor/), o cliente
decompilado (derived/<versao>/src-ilspy/) e os bundles originais
(game-assets/<versao>/). Rodar de novo preserva o estado e a prova de cada
item já existente. Estados: pendente, portado, provado, fora-do-teto.
Uso: python3 -I scripts/gerar-checklist.py [versao]"""
import collections
import datetime
import glob
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import unity25  # noqa: E402

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
VER = sys.argv[1] if len(sys.argv) > 1 else "beta-20100104"
SRV = f"{RAIZ}/vendor/OpenFusion/src"
CLI = f"{RAIZ}/derived/{VER}/decompilado"
ASSETS = f"{RAIZ}/game-assets/{VER}"
SAIDA = f"{RAIZ}/docs/paridade"

# Categorias de asset: tipo Unity -> categoria do plano (docs/PLANO.md, lista granular).
CATEGORIAS = {
    "01 Objetos e cenas": ["GameObject", "Transform", "Scene", "PreloadData", "PipelineManager", "GameManager"],
    "02 Malhas": ["Mesh", "MeshFilter", "Renderer"],
    "03 Personagens com esqueleto": ["SkinnedMeshRenderer"],
    "04 Animação": ["AnimationClip", "Animation"],
    "05 Texturas": ["Texture2D"],
    "06 Materiais e cores": ["Material"],
    "07 Shaders": ["Shader"],
    "08 Luz, cor e ambiente": ["RenderSettings", "LightmapSettings", "Light", "Skybox"],
    "09 Terreno": ["TerrainData", "TerrainCollider"],
    "10 Partículas": ["EllipsoidParticleEmitter", "MeshParticleEmitter", "ParticleAnimator", "ParticleRenderer"],
    "12 Som e música": ["AudioClip", "AudioSource", "AudioListener"],
    "13 Física e colisão": ["MeshCollider", "SphereCollider", "BoxCollider", "CapsuleCollider", "Rigidbody", "CharacterController"],
    "14 Scripts nos objetos": ["MonoBehaviour", "MonoScript"],
    "15 Câmeras, fontes e textos": ["Camera", "Font", "TextAsset", "RenderTexture"],
    "16 Configurações do projeto": ["PlayerSettings", "InputManager", "TagManager", "AudioManager", "TimeManager",
                                    "PhysicsManager", "QualitySettings", "BuildSettings", "ResourceManager",
                                    "NetworkManager", "ScriptMapper", "MonoManager", "AnimationManager", "GlobalGameManager"],
}
TIPO_CATEGORIA = {t: c for c, ts in CATEGORIAS.items() for t in ts}

# APIs do Unity 2.5 que mudaram (bloco F): rótulo -> regex no código decompilado.
APIS = {
    "Socket/Thread -> WebSocket": r"\bThread\b|\bSocket\b|TcpClient",
    "Marshal (estruturas de pacote)": r"Marshal\.(PtrToStructure|StructureToPtr|SizeOf)",
    "Atalhos de componente (.renderer etc.)": r"\.(renderer|animation|rigidbody|collider|audio|camera|light)\b",
    "AssetBundle (carga de recursos)": r"\bAssetBundle\b",
    "Partículas legadas -> ParticleSystem": r"ParticleEmitter|ParticleAnimator|ParticleRenderer",
    "GameObject.active -> SetActive": r"\.active\b",
    "WWW -> UnityWebRequest": r"\bWWW\b",
    "Resources.Load": r"Resources\.Load",
    "Application.ExternalCall -> plugin JS": r"ExternalCall",
    "Application.LoadLevel -> SceneManager": r"LoadLevel",
    "MovieTexture (sem vídeo nos assets)": r"MovieTexture",
    "GUIText/GUITexture": r"\bGUIText\b|\bGUITexture\b",
    "PlayerPrefs (IndexedDB no navegador)": r"PlayerPrefs",
}

# Bloco D (interface) por regra, na ordem; o item grava a primeira regra que o incluiu.
# 1. O arquivo declara OnGUI.
# 2. O arquivo chama desenho do GUI/GUILayout sem OnGUI próprio. Essas funções só valem dentro de um
#    OnGUI, então outro script desenha a janela (OnOwnGUI, DrawAll, DrawPopup, OnHelpGUI...).
# 3. A classe segue a convenção de nome da interface do original (CnGui/cnGUI) e entrega conteúdo a
#    uma janela de outro script, como CnGuiLoadingScreenTips para o AssetLoader.
DESENHO_GUI = (r"\bGUI(?:Layout)?\.(?:Box|Label|Button|RepeatButton|DrawTexture|Window|TextField|TextArea|"
               r"PasswordField|Toggle|BeginGroup|BeginScrollView|HorizontalSlider|VerticalSlider|SelectionGrid|Toolbar)\s*\(")
REGRAS_INTERFACE = [("declara OnGUI", "código", re.compile(r"\bvoid OnGUI\s*\(")),
                    ("desenhada por outro script", "código", re.compile(DESENHO_GUI)),
                    ("prefixo CnGui", "nome", re.compile(r"^[Cc]n(?:Gui|GUI)"))]

SISTEMAS_CLIENTE = ["Física e colisão", "Câmera", "Tutorial", "Minimapa e mapa", "Veículos",
                    "Animação de NPC e avatar", "Música e som", "Efeitos"]
INFRA = ["Ponte WSS (login e shard)", "Servidor de assets com cache",
         "Respostas de /assetInfo.php e /loginInfo.php", "Criação de conta"]


def ler(caminho):
    return open(caminho, encoding="utf-8", errors="ignore").read()


def fontes_cs(base):
    return sorted(glob.glob(f"{base}/**/*.cs", recursive=True))


def pacotes_servidor():
    todos = sorted(set(re.findall(r"\bP_(?:CL2LS|LS2CL|CL2FE|FE2CL)_[A-Za-z0-9_]+", ler(f"{SRV}/core/Defines.hpp"))))
    tratados, enviados = {}, {}
    for arq in glob.glob(f"{SRV}/**/*.cpp", recursive=True):
        rel, txt = os.path.relpath(arq, SRV), ler(arq)
        for p in re.findall(r"REGISTER_SHARD_PACKET\((P_CL2FE_[A-Za-z0-9_]+)", txt):
            tratados.setdefault(p, rel)
        for p in re.findall(r"case (P_CL2LS_[A-Za-z0-9_]+)", txt):
            tratados.setdefault(p, rel)
        # core/Packets.cpp é só a tabela de nomes de todos os pacotes; não prova envio.
        if not rel.startswith("core/"):
            # O lookbehind pega também o nome dentro de sP_..._ (INITSTRUCT).
            for p in re.findall(r"(?<![A-Z0-9_])(P_(?:FE2CL|LS2CL)_[A-Za-z0-9_]+)", txt):
                enviados.setdefault(p, rel)
    return todos, tratados, enviados


def itens_pacotes(citados):
    todos, tratados, enviados = pacotes_servidor()
    itens = []
    for p in todos:
        sentido = "cliente->servidor" if ("CL2FE" in p or "CL2LS" in p) else "servidor->cliente"
        origem = tratados.get(p) if sentido == "cliente->servidor" else enviados.get(p)
        bloco = "A. Rede e sessão" if ("CL2LS" in p or "LS2CL" in p) else "B. Sistemas de jogo"
        itens.append({"id": f"pacote:{p}", "bloco": bloco, "sentido": sentido,
                      "servidor": origem or "não trata", "citado_no_cliente": p in citados,
                      "estado": "pendente" if origem else "fora-do-teto",
                      "prova": "Pacote enviado e resposta recebida sem erro" if origem else ""})
    return itens


def itens_cliente():
    arquivos = fontes_cs(CLI)
    codigo = {a: ler(a) for a in arquivos}
    tudo = "\n".join(codigo.values())
    citados = set(re.findall(r"\bP_(?:CL2LS|LS2CL|CL2FE|FE2CL)_[A-Za-z0-9_]+", tudo))
    itens = []
    for arq, txt in codigo.items():
        classe = os.path.splitext(os.path.basename(arq))[0]
        regra = next((r for r, alvo, rx in REGRAS_INTERFACE if rx.search(classe if alvo == "nome" else txt)), None)
        if regra:
            itens.append({"id": f"interface:{classe}", "bloco": "D. Interface", "regra": regra, "estado": "pendente",
                          "prova": "Janela aberta, usada e fechada, sem exceção"})
    for rotulo, rx in APIS.items():
        n = len(re.findall(rx, tudo))
        itens.append({"id": f"api:{rotulo}", "bloco": "F. Recursos do motor", "ocorrencias": n,
                      "estado": "pendente" if n else "fora-do-teto", "prova": "Substituto chamado em jogo, sem exceção"})
    for s in SISTEMAS_CLIENTE:
        itens.append({"id": f"sistema:{s}", "bloco": "C. Sistemas só do cliente", "estado": "pendente",
                      "prova": "Sistema ativado em jogo, sem exceção no console"})
    medidas = {"arquivos_cs": len(arquivos), "linhas": tudo.count("\n"),
               "metodos_ienumerator": len(re.findall(r"IEnumerator [A-Za-z_0-9]+\(", tudo)),
               "tipos_desconhecidos_ilspy": tudo.count("Unknown result type")}
    return itens, citados, medidas


def familia_shader(nome):
    if nome.startswith("Hidden/TerrainEngine/"):
        return "/".join(nome.split("/")[:3])
    return re.split(r"_(?:blend|cull|zwrite|vertexColor|fade)", nome)[0]


def itens_assets():
    aprendidos, linhas, sem_tipos, shaders, falhas = {}, [], set(), set(), []
    for nome_arq in sorted(os.listdir(ASSETS)):
        grupo = re.sub(r"\.(unity3d|resourceFile)$", "", nome_arq)
        for interno, sf in unity25.ler_unityweb(open(f"{ASSETS}/{nome_arq}", "rb").read()):
            if interno.endswith(".dll"):
                continue
            shaders.update(m.decode("latin1") for m in re.findall(rb'Shader "([^"\n]{2,80})"', sf))
            try:
                _v, tipos, objetos = unity25.ler_serializado(sf)
            except ValueError as e:
                falhas.append(f"{nome_arq}/{interno}: {e}")
                continue
            if not tipos:
                sem_tipos.add(grupo)
            aprendidos.update({c: t["tipo"] for c, t in tipos.items() if c >= 0})
            linhas.extend((grupo, tid, cid) for _p, _i, _t, tid, cid in objetos)

    def nome_tipo(tid, cid):
        return "MonoBehaviour" if tid < 0 or cid == 114 else aprendidos.get(tid, f"classe {tid}")

    por_tipo = collections.Counter(nome_tipo(t, c) for _g, t, c in linhas)
    por_grupo = collections.Counter(g for g, _t, _c in linhas)
    itens = []
    for cat in CATEGORIAS:
        cont = {t: por_tipo[t] for t in CATEGORIAS[cat] if por_tipo.get(t)}
        item = {"id": f"asset:{cat}", "bloco": "E. Assets", "contagem": cont, "estado": "pendente",
                "prova": "Ver a coluna Prova da lista granular em docs/PLANO.md"}
        if cat.startswith("07"):
            item["shaders_nomeados"] = len(shaders)
            item["familias"] = sorted({familia_shader(s) for s in shaders})
        itens.append(item)
    for g in sorted(por_grupo):
        tipo = "tile" if g.startswith("Map_") else "bundle"
        itens.append({"id": f"{tipo}:{g}", "bloco": "E. Assets", "objetos": por_grupo[g],
                      "sem_descricao_de_tipos": g in sem_tipos, "estado": "pendente",
                      "prova": "Tile visitado sem erro" if tipo == "tile" else "Bundle carregado sem erro"})
    outros = {t: n for t, n in por_tipo.items() if t not in TIPO_CATEGORIA}
    medidas = {"objetos": len(linhas), "tipos_fora_das_categorias": outros,
               "grupos_sem_descricao_de_tipos": sorted(sem_tipos), "falhas_de_leitura": falhas}
    return itens, medidas


def main():
    itens_c, citados, med_cliente = itens_cliente()
    itens_a, med_assets = itens_assets()
    itens = itens_pacotes(citados) + itens_c + itens_a
    itens += [{"id": f"infra:{i}", "bloco": "G. Infraestrutura", "estado": "pendente",
               "prova": "Peça usada no fluxo do Marco 1"} for i in INFRA]
    # O estado de cada item é preservado pelo id; id repetido perderia um estado.
    repetidos = [k for k, n in collections.Counter(i["id"] for i in itens).items() if n > 1]
    if repetidos:
        sys.exit(f"ids repetidos na lista: {repetidos}")
    caminho = f"{SAIDA}/checklist.json"
    antigo = {}
    if os.path.exists(caminho):
        antigo = {i["id"]: i for i in json.load(open(caminho, encoding="utf-8"))["itens"]}
    for i in itens:
        velho = antigo.get(i["id"])
        if velho and velho["estado"] in ("portado", "provado"):
            i["estado"], i["evidencia"] = velho["estado"], velho.get("evidencia", "")
    os.makedirs(SAIDA, exist_ok=True)
    doc = {"versao": VER, "gerado_em": datetime.date.today().isoformat(),
           "medidas": {"cliente": med_cliente, "assets": med_assets}, "itens": itens}
    json.dump(doc, open(caminho, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    tabela = collections.defaultdict(collections.Counter)
    for i in itens:
        tabela[i["bloco"]][i["estado"]] += 1
    estados = ["pendente", "portado", "provado", "fora-do-teto"]
    linhas = ["# Lista de portabilidade — resumo", "",
              f"Gerado por `scripts/gerar-checklist.py` em {doc['gerado_em']}. Não edite à mão: rode o script.", "",
              "| Bloco | " + " | ".join(estados) + " | Total |", "|---|" + "---|" * (len(estados) + 1)]
    for b in sorted(tabela):
        c = tabela[b]
        linhas.append(f"| {b} | " + " | ".join(str(c[e]) for e in estados) + f" | {sum(c.values())} |")
    total = collections.Counter(i["estado"] for i in itens)
    linhas.append("| **Total** | " + " | ".join(f"**{total[e]}**" for e in estados) + f" | **{len(itens)}** |")
    no_teto = len(itens) - total["fora-do-teto"]
    linhas += ["", f"Provado no navegador: {total['provado']} de {no_teto} itens dentro do teto."]
    open(f"{SAIDA}/RESUMO.md", "w", encoding="utf-8").write("\n".join(linhas) + "\n")
    print("\n".join(linhas))


if __name__ == "__main__":
    main()
