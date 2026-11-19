"""Auditoria C1 (docs/AUDITORIA.md, seção 4): configuração do projeto convertido contra o original, valor a valor.

Oráculo: o mainData do original, extraído em memória de game-assets/<versão>/main.unity3d e conferido pelo SHA-256
contra o manifesto do launcher oficial e contra derived/<versão>/main/manifesto.json.
Convertido: client/ProjectSettings/*.asset, client/Assets/Convertido/Inicio.unity (RenderSettings) e as sobrescritas em
código (QualidadeOriginal.cs em execução; ConversorDeBundles.Compila no build).

Só lê. Não roda o Unity. Saída determinística (sem data, caminhos relativos, ordem fixa).
Uso: .venv/bin/python -I tools/auditoria/c1_configuracao.py [saida.md]
Código de saída: 0 sem divergência sem razão; 1 se há divergência ou item sem prova sem decisão do RM."""
import hashlib
import importlib.util
import json
import os
import re
import struct
import sys

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
VER = "beta-20100104"
sys.path.insert(0, os.path.join(RAIZ, "scripts"))
import unity25  # noqa: E402  (leitor do projeto, em scripts/)

SEM_DECISAO = "sem decisão do RM"
GRAV = {"alta": 0, "média": 1, "baixa": 2, "nenhuma": 3}
ENTRADAS = {}  # caminho relativo -> sha256


def rel(p):
    return os.path.relpath(p, RAIZ)


def ler(p, binario=False):
    caminho = os.path.join(RAIZ, p)
    b = open(caminho, "rb").read()
    ENTRADAS[p] = hashlib.sha256(b).hexdigest()
    return b if binario else b.decode("utf-8", errors="replace")


# ---------------------------------------------------------------- original (mainData)

def carregar_original():
    bruto = ler(f"game-assets/{VER}/main.unity3d", True)
    oficial = json.load(open(os.path.join(RAIZ, f"vendor/OpenFusionLauncher/resources/defaults/versions/{VER}.json")))
    h = hashlib.sha256(bruto).hexdigest()
    if h != oficial["main_file_info"]["hash"]:
        sys.exit(f"main.unity3d diverge do manifesto oficial: {h}")
    internos = dict(unity25.ler_unityweb(bruto))
    md = internos["mainData"]
    h_md = hashlib.sha256(md).hexdigest()
    manif = json.load(open(os.path.join(RAIZ, f"derived/{VER}/main/manifesto.json")))
    if h_md != manif["arquivos"]["mainData"]["sha256"]:
        sys.exit(f"mainData extraído diverge de derived/{VER}/main/manifesto.json: {h_md}")
    _v, tipos, objs = unity25.ler_serializado(md)
    cab = struct.unpack(">IIII", md[:16])
    e = "<" if md[cab[1] - cab[0]] == 0 else ">"
    prim = {"int": "i", "unsigned int": "I", "SInt32": "i", "UInt32": "I", "float": "f", "double": "d", "bool": "?",
            "char": "b", "UInt8": "B", "SInt8": "b", "SInt16": "h", "UInt16": "H", "short": "h", "unsigned short": "H",
            "SInt64": "q", "UInt64": "Q"}

    def le(no, b, p):  # mesma leitura de tools/varredura/original/maindata.py
        t = no["tipo"]
        if t in prim and not no["filhos"]:
            f = prim[t]
            n = struct.calcsize(f)
            val = struct.unpack(e + f, b[p:p + n])[0]
            p += n
        elif t == "string":
            n = struct.unpack(e + "i", b[p:p + 4])[0]
            p += 4
            val = b[p:p + n].decode("latin1")
            p = (p + n + 3) & ~3
        elif t == "vector" or (no["filhos"] and no["filhos"][0]["tipo"] == "Array"):
            arr = no["filhos"][0]
            n = struct.unpack(e + "i", b[p:p + 4])[0]
            p += 4
            el = arr["filhos"][1]
            if el["tipo"] in ("UInt8", "char") and n > 64:
                val = f"<{n} bytes>"
                p += n
            else:
                val = []
                for _ in range(n):
                    x, p = le(el, b, p)
                    val.append(x)
            if arr["meta"] & 0x4000 or no["meta"] & 0x4000:
                p = (p + 3) & ~3
        else:
            val = {}
            for f in no["filhos"]:
                x, p = le(f, b, p)
                val[f["nome"]] = x
        if no["meta"] & 0x4000:
            p = (p + 3) & ~3
        return val, p

    out = {}
    for _pid, ini, tam, tid, cid in objs:
        if cid in (5, 11, 13, 30, 47, 55, 78, 104, 129, 141, 149, 157):
            b = md[cab[3] + ini:cab[3] + ini + tam]
            val, p = le(tipos[tid], b, 0)
            if p != tam:
                sys.exit(f"classe {cid}: lidos {p} de {tam} bytes")
            if cid in out:
                sys.exit(f"classe {cid} aparece duas vezes no mainData")
            out[cid] = val
    return out, h, h_md


# ---------------------------------------------------------------- convertido (YAML)

def bloco(texto, cabecalho):
    i = texto.index("\n" + cabecalho + ":\n")
    j = texto.find("\n--- !u!", i + 1)
    return texto[i:j if j >= 0 else len(texto)]


def chave(texto, k):
    m = re.search(r"^\s*" + re.escape(k) + r":[ \t]*(.*)$", texto, re.M)
    return m.group(1).strip() if m else None


def lista_yaml(texto, k):
    m = re.search(r"^  " + re.escape(k) + r":\n((?:  - .*\n|  -\n)*)", texto, re.M)
    if not m:
        return None
    return [l[3:].strip() for l in m.group(1).splitlines()]


def niveis_yaml(texto):
    partes = re.split(r"\n  - serializedVersion: \d+\n", texto.split("m_PerPlatformDefaultQuality:")[0])
    niveis = []
    for p in partes[1:]:
        d = {}
        for m in re.finditer(r"^    ([A-Za-z][\w ]*): ?(.*)$", p, re.M):
            d.setdefault(m.group(1), m.group(2).strip())
        niveis.append(d)
    return niveis


def eixos_yaml(texto):
    partes = re.split(r"\n  - serializedVersion: \d+\n", texto)
    eixos = []
    for p in partes[1:]:
        d = {}
        for m in re.finditer(r"^    (\w+): ?(.*)$", p, re.M):
            d.setdefault(m.group(1), m.group(2).strip())
        eixos.append(d)
    return eixos


def cor_yaml(s):
    if s is None:
        return None
    return {k: float(v) for k, v in re.findall(r"(\w): *([-\d.e+]+)", s)}


def atribuicoes(texto, classe):
    return {m.group(1): m.group(2).strip() for m in re.finditer(re.escape(classe) + r"\.(\w+)\s*=\s*([^;]+);", texto)}


ENUM = {"ShadowQuality.Disable": 0, "ShadowQuality.HardOnly": 1, "ShadowQuality.All": 2,
        "ShadowResolution.Low": 0, "ShadowResolution.Medium": 1, "ShadowResolution.High": 2, "ShadowResolution.VeryHigh": 3,
        "SkinWeights.OneBone": 1, "SkinWeights.TwoBones": 2, "SkinWeights.FourBones": 4, "SkinWeights.Unlimited": 255,
        "AnisotropicFiltering.Disable": 0, "AnisotropicFiltering.Enable": 1, "AnisotropicFiltering.ForceEnable": 2,
        "false": 0, "true": 1, "null": "null", "AmbientMode.Flat": "Flat", "FogMode.ExponentialSquared": 3}


def valor_cs(s):
    if s is None:
        return None
    if s in ENUM:
        return ENUM[s]
    m = re.fullmatch(r"new Color\(([^)]*)\)", s)
    if m:
        n = [float(x.strip().rstrip("f")) for x in m.group(1).split(",")]
        return {"r": n[0], "g": n[1], "b": n[2], "a": n[3] if len(n) > 3 else 1.0}
    try:
        return float(s.rstrip("f"))
    except ValueError:
        return s


# ---------------------------------------------------------------- comparação

def f32(x):
    return struct.unpack("<f", struct.pack("<f", float(x)))[0]


def igual(o, c):
    if o is None or c is None:
        return None
    if isinstance(o, dict) and isinstance(c, dict):
        return set(o) == set(c) and all(igual(o[k], c[k]) for k in o)
    if isinstance(o, list) and isinstance(c, list):
        return len(o) == len(c) and all(igual(a, b) for a, b in zip(o, c))
    if isinstance(o, bool):
        o = int(o)
    try:
        a, b = f32(o), f32(c)
        return a == b or abs(a - b) <= 1e-6 * max(1.0, abs(a))
    except (TypeError, ValueError):
        return str(o).strip() == str(c).strip()


def fmt(v):
    if v is None:
        return "—"
    if isinstance(v, bool):
        return str(int(v))
    if isinstance(v, float):
        return f"{f32(v):.6g}"
    if isinstance(v, dict):
        if set(v) == {"r", "g", "b", "a"}:
            return "(" + ", ".join(f"{f32(v[k]):.3g}" for k in "rgba") + ")"
        if set(v) == {"x", "y", "z"}:
            return "(" + ", ".join(f"{f32(v[k]):.6g}" for k in "xyz") + ")"
        if set(v) == {"m_FileID", "m_PathID"}:
            return "nulo" if v["m_PathID"] == 0 else f"ref {v['m_FileID']}:{v['m_PathID']}"
        return json.dumps(v, ensure_ascii=False, sort_keys=True)
    if isinstance(v, list):
        return "[" + ", ".join(fmt(x) for x in v) + "]"
    s = str(v)
    return s if s else "«vazio»"


LINHAS = []
COBERTOS = set()


def linha(secao, item, orig, conv, estado, grav, efeito, razao="", cobre=()):
    """estado: sim | NÃO | código | sem equivalente | não se aplica | sem prova."""
    if estado in ("sim", "não se aplica") and not razao:
        razao = "—"
    if not razao:
        razao = SEM_DECISAO
    LINHAS.append((secao, item, fmt(orig) if not isinstance(orig, str) or orig == "" else orig,
                   fmt(conv) if not isinstance(conv, str) or conv == "" else conv, estado, grav, efeito, razao))
    COBERTOS.update(cobre)


def compara(secao, item, orig, conv, grav_se_diferente, efeito_dif, razao_dif="", cobre=(), efeito_igual="—"):
    r = igual(orig, conv)
    if r is None:
        linha(secao, item, orig, conv, "sem prova", grav_se_diferente, "valor ausente de um lado: " + efeito_dif, razao_dif, cobre)
    elif r:
        linha(secao, item, orig, conv, "sim", "nenhuma", efeito_igual, "", cobre)
    else:
        linha(secao, item, orig, conv, "NÃO", grav_se_diferente, efeito_dif, razao_dif, cobre)


def folhas(v, prefixo):
    if isinstance(v, dict) and v and not set(v) <= {"m_FileID", "m_PathID"} and not set(v) <= {"r", "g", "b", "a"} \
            and not set(v) <= {"x", "y", "z"}:
        for k in v:
            yield from folhas(v[k], f"{prefixo}.{k}")
    else:
        yield prefixo


# ---------------------------------------------------------------- medições auxiliares no projeto

def arquivos(raiz, sufixos, excluir=("/Editor/",)):
    base = os.path.join(RAIZ, raiz)
    for d, sub, fs in os.walk(base):
        sub.sort()
        for f in sorted(fs):
            p = os.path.join(d, f)
            if f.endswith(sufixos) and not any(x in p for x in excluir):
                yield p


def guid_usado_em_cenas(guid):
    alvo = guid.encode()
    usos = []
    for p in arquivos("client/Assets/Convertido", (".unity", ".prefab")):
        with open(p, "rb") as f:
            while True:
                b = f.read(1 << 24)
                if not b:
                    break
                if alvo in b:
                    usos.append(rel(p))
                    break
    return usos


def main():
    saida = sys.argv[1] if len(sys.argv) > 1 else os.path.join(RAIZ, "tests/bench/2026-11-19-auditoria-c1/resultados.md")
    orig, h_main, h_md = carregar_original()

    ps = ler("client/ProjectSettings/ProjectSettings.asset")
    qs = ler("client/ProjectSettings/QualitySettings.asset")
    gs = ler("client/ProjectSettings/GraphicsSettings.asset")
    dm = ler("client/ProjectSettings/DynamicsManager.asset")
    tm = ler("client/ProjectSettings/TimeManager.asset")
    im = ler("client/ProjectSettings/InputManager.asset")
    am = ler("client/ProjectSettings/AudioManager.asset")
    tg = ler("client/ProjectSettings/TagManager.asset")
    ebs = ler("client/ProjectSettings/EditorBuildSettings.asset")
    pv = ler("client/ProjectSettings/ProjectVersion.txt")
    cena = ler("client/Assets/Convertido/Inicio.unity")
    qo = ler("client/Assets/Plugins/FusionFall/Compat/QualidadeOriginal.cs")
    cdb = ler("client/Assets/Editor/Fase1/ConversorDeBundles.cs")
    rs_cena = bloco(cena, "RenderSettings")
    lm_cena = bloco(cena, "LightmapSettings")
    q_cod = {k: valor_cs(v) for k, v in atribuicoes(qo, "QualitySettings").items()}
    r_cod = {k: valor_cs(v) for k, v in atribuicoes(qo, "RenderSettings").items()}
    i = cdb.index("internal static void Compila()")
    compila = cdb[i:cdb.index("BuildPipeline.BuildPlayer", i)]
    build_cod = {m.group(1): m.group(2).strip() for m in re.finditer(r"PlayerSettings\.(?:WebGL\.)?(\w+)\s*=\s*([^;]+);", compila)}
    cena_build = re.search(r'scenes = new\[\] \{ "([^"]+)" \}', cdb[i:]).group(1)

    # código do jogo (fora de Editor) que troca o nível de qualidade
    troca_nivel = []
    lê_nome = []
    for p in arquivos("client/Assets", (".cs",)):
        s = open(p, encoding="utf-8", errors="replace").read()
        if re.search(r"QualitySettings\.(currentLevel\s*=[^=]|SetQualityLevel|IncreaseLevel|DecreaseLevel)", s):
            troca_nivel.append(rel(p))
        if re.search(r"Application\.(productName|companyName)|\brunInBackground\b", s):
            lê_nome.append(rel(p))
    frc_guid = chave(ler("client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs.meta"), "guid")
    frc_usos = guid_usado_em_cenas(frc_guid)
    nivel_alt = (f"[medido] o código que troca de nível está só em {', '.join(troca_nivel) or 'nenhum arquivo'}; "
                 f"o FrameRateCounter aparece em {len(frc_usos)} cenas/prefabs de Convertido. "
                 "[suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje.")

    # ============================================================ PlayerSettings (129)
    P = orig[129]
    S = "PlayerSettings"
    compara(S, "companyName", P["companyName"], chave(ps, "companyName"), "baixa",
            f"[medido] o código lê productName/companyName/runInBackground em: {', '.join(lê_nome) or 'nenhum arquivo'}. "
            "[suposição] muda só Application.companyName e metadados.", cobre=["129.companyName"])
    compara(S, "productName", P["productName"], chave(ps, "productName"), "baixa",
            "[suposição] o título da aba (modelo Default usa o productName) e Application.productName.", cobre=["129.productName"])
    for k_o, k_c in (("defaultScreenWidth", "defaultScreenWidth"), ("defaultScreenHeight", "defaultScreenHeight")):
        linha(S, k_o, P[k_o], chave(ps, k_c), "não se aplica", "nenhuma", "[medido] campo do executável de mesa; o alvo é WebGL.",
              cobre=[f"129.{k_o}"])
    for k_o, k_c, k_b in (("defaultWebScreenWidth", "defaultScreenWidthWeb", "defaultWebScreenWidth"),
                          ("defaultWebScreenHeight", "defaultScreenHeightWeb", "defaultWebScreenHeight")):
        conv = build_cod.get(k_b, chave(ps, k_c))
        compara(S, k_o, P[k_o], conv, "média", "tamanho da tela do jogo na página.",
                razao_dif="B02 (docs/PLANO.md)", cobre=[f"129.{k_o}"], efeito_igual="[medido] o Compila() grava o valor do original no build (B02).")
    rib = chave(ps, "runInBackground")
    compara(S, "runInBackground", P["runInBackground"], rib, "alta",
            "[documentação do Unity] no WebGL com 0 o jogo para quando o canvas ou a janela perde o foco; o original seguia rodando. "
            f"[medido] nenhum código liga o campo (arquivos que citam: {', '.join(x for x in lê_nome if 'runInBackground' in open(os.path.join(RAIZ, x), encoding='utf-8', errors='replace').read()) or 'nenhum'}). "
            "[suposição] o servidor derruba a sessão sem resposta e o tempo do jogo salta na volta.", cobre=["129.runInBackground"])
    for k in ("displayResolutionDialog", "defaultIsFullScreen", "captureSingleScreen", "useAlphaInDashboard"):
        linha(S, k, P[k], "—", "não se aplica", "nenhuma", "[medido] opção do executável de mesa ou do Dashboard do Mac.", cobre=[f"129.{k}"])
    linha(S, "alwaysDisplayWatermark", P["alwaysDisplayWatermark"], "—", "sem equivalente", "nenhuma",
          "[suposição] marca d'água da licença; o Unity 6 não tem o campo.", "—", ["129.alwaysDisplayWatermark"])
    linha(S, "firstStreamedLevelWithResources", P["firstStreamedLevelWithResources"], "—", "sem equivalente", "nenhuma",
          "[medido] o web player 2.5 fazia streaming por nível; o porte carrega por AssetBundle.", "—",
          ["129.firstStreamedLevelWithResources"])
    for k in ("unityRebuildLibraryVersion", "unityForwardCompatibleVersion", "unityStandardAssetsVersion"):
        linha(S, k, P[k], "—", "não se aplica", "nenhuma", "[medido] versão interna do editor 2.5.", cobre=[f"129.{k}"])

    # ============================================================ QualitySettings (47)
    Q = orig[47]
    S = "QualitySettings"
    niveis = niveis_yaml(qs)
    pp = bloco(qs, "QualitySettings").split("m_PerPlatformDefaultQuality:")[1]
    web_def = int(chave(pp, "WebGL"))
    compara(S, "m_DefaultWebPlayerQuality (índice)", Q["m_DefaultWebPlayerQuality"], web_def, "alta",
            "nível inicial do jogo no navegador.", cobre=["47.m_DefaultWebPlayerQuality"],
            efeito_igual=f"[medido] mesmo índice; o nome é «Good» no original e «{niveis[web_def]['name']}» no convertido.")
    linha(S, "m_DefaultStandaloneQuality", Q["m_DefaultStandaloneQuality"], chave(pp, "Standalone"), "não se aplica", "nenhuma",
          "[medido] alvo de mesa.", cobre=["47.m_DefaultStandaloneQuality"])
    linha(S, "m_EditorQuality", Q["m_EditorQuality"], chave(qs, "m_CurrentQuality"), "não se aplica", "nenhuma",
          "[medido] nível usado no editor.", cobre=["47.m_EditorQuality"])
    linha(S, "número de níveis", "6 + «WebPlayer»", len(niveis), "sim" if len(niveis) == 6 else "NÃO", "nenhuma" if len(niveis) == 6 else "média",
          "[medido] 6 níveis nos dois; o 7º do original é tratado abaixo.")
    nomes_o = ["Fastest", "Fast", "Simple", "Good", "Beautiful", "Fantastic"]
    mapa = [("pixelLightCount", "pixelLightCount", "QualitySettings.pixelLightCount"),
            ("shadows", "shadows", "shadows"), ("shadowResolution", "shadowResolution", "shadowResolution"),
            ("shadowCascades", "shadowCascades", "shadowCascades"), ("shadowDistance", "shadowDistance", "shadowDistance"),
            ("blendWeights", "skinWeights", "skinWeights"), ("textureQuality", "globalTextureMipmapLimit", "globalTextureMipmapLimit"),
            ("anisotropicTextures", "anisotropicTextures", "anisotropicFiltering"), ("antiAliasing", "antiAliasing", "antiAliasing"),
            ("softVegetation", "softVegetation", "softVegetation"), ("syncToVBL", "vSyncCount", "vSyncCount")]
    for idx, nome in enumerate(nomes_o):
        lv_o, lv_c = Q[nome], niveis[idx]
        linha(S, f"[{idx}] nome", nome, lv_c["name"], "NÃO", "baixa",
              "[medido] QualitySettings.names muda; o código do jogo só mostra o índice (FrameRateCounter).", "", [])
        for k_o, k_c, k_cod in mapa:
            vo, vc = lv_o[k_o], lv_c.get(k_c)
            vo_n = int(vo) if isinstance(vo, bool) else vo
            cob = [f"47.{nome}.{k_o}"]
            if idx == web_def:
                ve = q_cod.get(k_cod.split(".")[-1])
                if igual(vo_n, vc):
                    linha(S, f"[{idx}] {k_o} → {k_c}", vo_n, vc, "sim", "nenhuma",
                          "[código lido] QualidadeOriginal.cs grava o mesmo valor." if igual(vo_n, ve) else "—", "", cob)
                elif igual(vo_n, ve):
                    linha(S, f"[{idx}] {k_o} → {k_c}", vo_n, f"arquivo {fmt(vc)}; código {fmt(ve)}", "código", "média",
                          "[código lido] QualidadeOriginal.cs repõe o valor do original antes da 1ª cena. [suposição] vale até o "
                          "jogo trocar de nível; valor em execução não medido (sonda G1).", "B20 (docs/PLANO.md)", cob)
                else:
                    linha(S, f"[{idx}] {k_o} → {k_c}", vo_n, f"arquivo {fmt(vc)}; código {fmt(ve)}", "NÃO", "alta",
                          "nível padrão do navegador com valor diferente do original.", "", cob)
            else:
                compara(S, f"[{idx}] {k_o} → {k_c}", vo_n, vc, "baixa", nivel_alt, cobre=cob)
    wp, good = Q["WebPlayer"], Q["Good"]
    for k_o, _k_c, k_cod in mapa:
        vo = int(wp[k_o]) if isinstance(wp[k_o], bool) else wp[k_o]
        vg = int(good[k_o]) if isinstance(good[k_o], bool) else good[k_o]
        ve = q_cod.get(k_cod.split(".")[-1])
        if igual(vo, vg):
            linha(S, f"[WebPlayer] {k_o}", vo, f"código {fmt(ve)}", "sim" if igual(vo, ve) else "NÃO", "nenhuma" if igual(vo, ve) else "baixa",
                  "[medido] igual ao «Good».", "", [f"47.WebPlayer.{k_o}"])
        else:
            linha(S, f"[WebPlayer] {k_o}", vo, f"código {fmt(ve)} (copiado do «Good» = {fmt(vg)})", "sem prova", "média",
                  "[suposição] o 7º nível «WebPlayer» difere do «Good» neste campo; o arquivo não diz qual dos dois o web player 2.5 "
                  "aplicava. Se era o «WebPlayer», o porte usa o valor errado.", "", [f"47.WebPlayer.{k_o}"])

    linha("GraphicsSettings", "campos do original", f"{len(orig[30])} campos (classe 30 vazia no 2.5)", "GraphicsSettings.asset completo",
          "sem equivalente", "nenhuma", "[medido] o 2.5 não tinha opção gráfica no projeto; cada campo do Unity 6 está na lista «Unity 6 faz».",
          "—", ["30"])

    # ============================================================ PhysicsManager (55)
    F = orig[55]
    S = "PhysicsManager"
    gv = cor_yaml(chave(dm, "m_Gravity"))
    for eixo in "xyz":
        compara(S, f"m_Gravity.{eixo}", F["m_Gravity"][eixo], gv.get(eixo) if gv else None, "alta", "queda e pulo.", cobre=["55.m_Gravity"])
    compara(S, "m_DefaultMaterial", "nulo" if F["m_DefaultMaterial"]["m_PathID"] == 0 else "ref",
            "nulo" if chave(dm, "m_DefaultMaterial") == "{fileID: 0}" else chave(dm, "m_DefaultMaterial"), "média",
            "atrito padrão.", cobre=["55.m_DefaultMaterial"])
    compara(S, "m_BounceThreshold", F["m_BounceThreshold"], chave(dm, "m_BounceThreshold"), "baixa", "quique.", cobre=["55.m_BounceThreshold"])
    linha(S, "m_SleepVelocity / m_SleepAngularVelocity → m_SleepThreshold",
          f"{fmt(F['m_SleepVelocity'])} / {fmt(F['m_SleepAngularVelocity'])}", chave(dm, "m_SleepThreshold"), "sem equivalente", "baixa",
          "[medido] o PhysX novo usa energia por massa, não velocidade. [suposição] corpos rígidos dormem em outro instante; "
          "o jogo move o avatar por código, então o efeito é pequeno.", "", ["55.m_SleepVelocity", "55.m_SleepAngularVelocity"])
    compara(S, "m_MaxAngularVelocity → m_DefaultMaxAngularSpeed", F["m_MaxAngularVelocity"], chave(dm, "m_DefaultMaxAngularSpeed"),
            "baixa", "rotação máxima de corpos rígidos.", cobre=["55.m_MaxAngularVelocity"])
    linha(S, "m_MinPenetrationForPenalty → m_DefaultContactOffset", F["m_MinPenetrationForPenalty"], chave(dm, "m_DefaultContactOffset"),
          "sem equivalente", "baixa",
          "[medido] número igual, mas o significado mudou (penetração tolerada × distância de contato). [suposição] contato um pouco antes.",
          "", ["55.m_MinPenetrationForPenalty"])
    compara(S, "m_SolverIterationCount → m_DefaultSolverIterations", F["m_SolverIterationCount"], chave(dm, "m_DefaultSolverIterations"),
            "baixa", "precisão do solver.", cobre=["55.m_SolverIterationCount"])
    linha(S, "m_ExperimentalMeshScale", F["m_ExperimentalMeshScale"], "—", "sem equivalente", "nenhuma",
          "[suposição] o Unity 6 sempre aceita MeshCollider com escala.", "—", ["55.m_ExperimentalMeshScale"])
    compara(S, "m_RaycastsHitTriggers → m_QueriesHitTriggers", F["m_RaycastsHitTriggers"], chave(dm, "m_QueriesHitTriggers"), "alta",
            "raios do clique e da câmera acertariam gatilhos.", cobre=["55.m_RaycastsHitTriggers"])
    lcm = chave(dm, "m_LayerCollisionMatrix") or ""
    linha(S, "matriz de colisão de camadas", "não existe no 2.5 (todas colidem)", "todas colidem" if set(lcm) == {"f"} else lcm[:16] + "…",
          "sim" if set(lcm) == {"f"} else "NÃO", "nenhuma" if set(lcm) == {"f"} else "alta",
          "[medido] o 2.5 só ignorava camadas por Physics.IgnoreLayerCollision em código.")

    # ============================================================ TimeManager (5)
    T = orig[5]
    S = "TimeManager"
    cnt = chave(tm, "m_Count")
    num = re.search(r"m_Numerator: (\d+)", tm)
    fixo = int(cnt) / int(num.group(1)) if cnt and num else None
    compara(S, "Fixed Timestep", T["Fixed Timestep"], fixo, "alta", "física e FixedUpdate.", cobre=["5.Fixed Timestep"])
    compara(S, "m_TimeScale", T["m_TimeScale"], chave(tm, "m_TimeScale"), "alta", "velocidade do jogo.", cobre=["5.m_TimeScale"])

    # ============================================================ AudioManager (11)
    A = orig[11]
    S = "AudioManager"
    compara(S, "m_Volume", A["m_Volume"], chave(am, "m_Volume"), "média", "volume global.", cobre=["11.m_Volume"])
    compara(S, "Doppler Factor", A["Doppler Factor"], chave(am, "Doppler Factor"), "baixa", "efeito Doppler.", cobre=["11.Doppler Factor"])
    linha(S, "m_SpeedOfSound", A["m_SpeedOfSound"], "—", "sem equivalente", "nenhuma",
          "[dedução] a velocidade do som só entra no Doppler, e o Doppler é 0 nos dois.", "—", ["11.m_SpeedOfSound"])

    # ============================================================ InputManager (13)
    I = orig[13]
    S = "InputManager"
    eixos_c = eixos_yaml(im)
    conta_o, conta_c = {}, {}
    idx_c = {}
    for e in eixos_c:
        n = e.get("m_Name")
        idx_c[(n, conta_c.get(n, 0))] = e
        conta_c[n] = conta_c.get(n, 0) + 1
    compara(S, "número de eixos", len(I["m_Axes"]), len(eixos_c), "média", "eixos a mais ou a menos.")
    for ax in I["m_Axes"]:
        n = ax["m_Name"]
        k = (n, conta_o.get(n, 0))
        conta_o[n] = k[1] + 1
        e = idx_c.get(k)
        rot = n if k[1] == 0 else f"{n} #{k[1] + 1}"
        if e is None:
            linha(S, rot, "existe", "ausente", "NÃO", "média", "Input.GetAxis lança erro.", "", [])
            continue
        for campo in [c for c in ax if c != "m_Name"]:
            vo = int(ax[campo]) if isinstance(ax[campo], bool) else ax[campo]
            compara(S, f"{rot}.{campo}", vo, e.get(campo), "média", "resposta do mouse ou do controle.")
    extras = sorted({n for (n, _i) in idx_c} - {ax["m_Name"] for ax in I["m_Axes"]})
    linha(S, "eixos a mais no convertido", 0, len(extras), "sim" if not extras else "NÃO", "nenhuma" if not extras else "baixa",
          f"[medido] {', '.join(extras) or 'nenhum'}.")
    COBERTOS.add("13.m_Axes")

    # ============================================================ TagManager (78)
    G = orig[78]
    S = "TagManager"
    tags_o = list(G["tags"])
    vazio_final = bool(tags_o) and tags_o[-1] == ""
    if vazio_final:
        tags_o = tags_o[:-1]
    compara(S, "tags", tags_o, lista_yaml(tg, "tags"), "alta", "CompareTag e FindWithTag.", cobre=["78.tags"],
            efeito_igual="[medido] 25 tags na mesma ordem." + (" [suposição] o «» final do original é a vaga vazia do editor 2.5." if vazio_final else ""))
    camadas_c = lista_yaml(tg, "layers")
    for n in range(32):
        k = f"Builtin Layer {n}" if n < 8 else f"User Layer {n}"
        vc = camadas_c[n] if camadas_c and n < len(camadas_c) else None
        grav = "baixa" if n == 5 else "alta"
        ef = ("[suposição] LayerMask.NameToLayer(\"UI\") passa a devolver 5; o código do jogo não pede a camada «UI» (grep)."
              if n == 5 else "máscaras de câmera, de raio e de luz.")
        compara(S, f"camada {n}", G[k], vc, grav, ef, cobre=[f"78.{k}"])

    # ============================================================ RenderSettings (104) contra Inicio.unity
    R = orig[104]
    S = "RenderSettings (Inicio.unity)"
    compara(S, "m_Fog", R["m_Fog"], chave(rs_cena, "m_Fog"), "alta", "névoa da cena inicial.", cobre=["104.m_Fog"])
    compara(S, "m_FogColor", R["m_FogColor"], cor_yaml(chave(rs_cena, "m_FogColor")), "média", "cor da névoa.", cobre=["104.m_FogColor"])
    compara(S, "m_FogDensity", R["m_FogDensity"], chave(rs_cena, "m_FogDensity"), "média", "densidade da névoa.", cobre=["104.m_FogDensity"])
    modo = chave(rs_cena, "m_AmbientMode")
    ceu = cor_yaml(chave(rs_cena, "m_AmbientSkyColor"))
    conv_amb = f"arquivo: modo {modo} ({'Skybox' if modo == '0' else 'Flat' if modo == '3' else 'Trilight' if modo == '1' else '?'}), céu {fmt(ceu)}; " \
               f"código: {r_cod.get('ambientMode')} {fmt(r_cod.get('ambientLight'))}"
    if modo == "3" and igual(R["m_AmbientLight"], ceu):
        linha(S, "m_AmbientLight", R["m_AmbientLight"], conv_amb, "sim", "nenhuma", "—", "", ["104.m_AmbientLight"])
    elif r_cod.get("ambientMode") == "Flat" and igual(R["m_AmbientLight"], r_cod.get("ambientLight")):
        linha(S, "m_AmbientLight", R["m_AmbientLight"], conv_amb, "código", "média",
              "[código lido] QualidadeOriginal.cs grava luz chapada 0,2 antes da 1ª cena. [suposição] a carga da Inicio.unity não "
              "sobrescreve o valor; não medido em execução (sonda G1).", "B21 (docs/PLANO.md)", ["104.m_AmbientLight"])
    else:
        linha(S, "m_AmbientLight", R["m_AmbientLight"], conv_amb, "NÃO", "alta", "luz ambiente de tudo.", "", ["104.m_AmbientLight"])
    sk = chave(rs_cena, "m_SkyboxMaterial")
    if sk == "{fileID: 0}":
        linha(S, "m_SkyboxMaterial", "nulo", "nulo", "sim", "nenhuma", "—", "", ["104.m_SkyboxMaterial"])
    else:
        linha(S, "m_SkyboxMaterial", "nulo", f"arquivo: {sk}; código: {fmt(r_cod.get('skybox'))}",
              "código" if r_cod.get("skybox") == "null" else "NÃO", "média",
              "[código lido] QualidadeOriginal.cs anula o céu padrão. [suposição] não medido em execução (G1).",
              "B21 (docs/PLANO.md)" if r_cod.get("skybox") == "null" else "", ["104.m_SkyboxMaterial"])
    compara(S, "m_HaloStrength", R["m_HaloStrength"], chave(rs_cena, "m_HaloStrength"), "baixa", "halo das luzes.", cobre=["104.m_HaloStrength"])
    compara(S, "m_FlareStrength", R["m_FlareStrength"], chave(rs_cena, "m_FlareStrength"), "baixa", "lens flare.", cobre=["104.m_FlareStrength"])
    compara(S, "m_HaloTexture", "nulo", "nulo" if chave(rs_cena, "m_HaloTexture") == "{fileID: 0}" else chave(rs_cena, "m_HaloTexture"),
            "baixa", "textura do halo.", cobre=["104.m_HaloTexture"])
    spot = chave(rs_cena, "m_SpotCookie")
    compara(S, "m_SpotCookie", "nulo", "nulo" if spot == "{fileID: 0}" else f"{spot} (cookie interno)", "média",
            "[suposição] toda luz spot sem cookie próprio ganha o cookie interno do Unity 6; o 2.5 com nulo talvez usasse o "
            "dele. Sem gabarito (H1).", cobre=["104.m_SpotCookie"])

    # ============================================================ BuildSettings (141), LightmapSettings (157), NetworkManager (149)
    B = orig[141]
    S = "BuildSettings"
    linha(S, "levels", B["levels"], f"[{cena_build}] (Compila(); EditorBuildSettings vazio: {'sim' if 'm_Scenes: []' in ebs else 'não'})",
          "sim", "nenhuma", "[medido] uma cena inicial nos dois; os tiles entram por LoadLevelAdditive. O código não pede «cnScene» pelo nome (grep).",
          "", ["141.levels"])
    for k in ("hasRenderTexture", "hasPROVersion", "hasPublishingRights", "hasShadows"):
        linha(S, k, B[k], "—", "sem equivalente", "nenhuma", "[suposição] recurso da licença 2.5; o Unity 6 tem todos.", "—", [f"141.{k}"])
    linha(S, "m_Version", B["m_Version"], chave(pv, "m_EditorVersion"), "não se aplica", "nenhuma", "[medido] versão do motor; a troca é o porte.",
          cobre=["141.m_Version"])
    S = "LightmapSettings (Inicio.unity)"
    compara(S, "m_Lightmaps", len(orig[157]["m_Lightmaps"]),
            0 if re.search(r"m_LightmapsBakeMode|m_Lightmaps: \[\]", lm_cena) and "m_Lightmaps:\n  -" not in lm_cena else None,
            "baixa", "lightmaps da cena inicial.", cobre=["157.m_Lightmaps"])
    N = orig[149]
    S = "NetworkManager"
    usa_net = []
    for p in arquivos("client/Assets", (".cs",)):
        if re.search(r"\bNetwork\.(sendRate|Instantiate|Connect|InitializeServer|isServer|isClient)\b",
                     open(p, encoding="utf-8", errors="replace").read()):
            usa_net.append(rel(p))
    for k in ("m_DebugLevel", "m_Sendrate", "m_AssetToPrefab"):
        v = N[k] if k != "m_AssetToPrefab" else f"{len(N[k])} prefabs"
        linha(S, k, v, "—", "sem equivalente", "nenhuma",
              f"[medido] a rede legada não existe no Unity 6; o código usa Network.* em: {', '.join(usa_net) or 'nenhum arquivo'}.", "—", [f"149.{k}"])

    # ============================================================ descoberta fechada: folha do original sem linha
    for cid in sorted(orig):
        for f in folhas(orig[cid], str(cid)):
            raiz2 = ".".join(f.split(".")[:2])
            if f in COBERTOS or raiz2 in COBERTOS or any(f.startswith(c + ".") for c in COBERTOS):
                continue
            linha(f"classe {cid}", f, "?", "—", "sem prova", "média", "campo do original sem mapa no C1.")

    # ============================================================ o que o build do Unity 6 faz e o 2.5 não fazia
    shaders = list(arquivos("client/Assets/ShadersOriginais", (".shader",)))
    portados = list(arquivos("client/Assets/Resources/ShadersPortados", (".shader",)))
    sem_prog, sem_fog, com_fog = [], [], 0
    lm_kw, inst_kw = [], []
    for p in shaders + portados:
        s = open(p, encoding="utf-8", errors="replace").read()
        prog = re.search(r"CGPROGRAM|HLSLPROGRAM", s)
        if not prog:
            sem_prog.append(os.path.basename(p))
        elif "multi_compile_fog" not in s:
            sem_fog.append(os.path.basename(p))
        else:
            com_fog += 1
        if re.search(r"LIGHTMAP_ON|DIRLIGHTMAP|DYNAMICLIGHTMAP|multi_compile_lightmap|LIGHTMAP_SHADOW", s):
            lm_kw.append(os.path.basename(p))
        if re.search(r"multi_compile_instancing|INSTANCING_ON|UNITY_INSTANCING|DOTS_INSTANCING", s):
            inst_kw.append(os.path.basename(p))
    ordem = []
    for p in arquivos("client/Assets", (".cs.meta",), excluir=()):
        v = chave(open(p, encoding="utf-8", errors="replace").read(), "executionOrder")
        if v and v != "0":
            ordem.append(f"{rel(p)[:-5]} = {v}")
    ganchos, ordem_attr = [], []
    for p in arquivos("client/Assets", (".cs",)):
        s = open(p, encoding="utf-8", errors="replace").read()
        if "RuntimeInitializeOnLoadMethod" in s:
            ganchos.append(rel(p))
        if "DefaultExecutionOrder" in s:
            ordem_attr.append(rel(p))
    comp_bundle = sorted(set(re.findall(r"BuildAssetBundleOptions\.(\w+)", cdb)))
    orig_comp = "UnityWeb + LZMA" if open(os.path.join(RAIZ, f"game-assets/{VER}/main.unity3d"), "rb").read(9) == b"UnityWeb\0" else "?"
    always = len(re.findall(r"^  - \{fileID", gs.split("m_AlwaysIncludedShaders:")[1].split("m_PreloadedShaders")[0], re.M))
    pkey = lambda k: chave(ps, k)  # noqa: E731
    g = lambda k: chave(gs, k)  # noqa: E731
    u6 = [
        ("Remoção de variantes de névoa", f"GraphicsSettings m_FogStripping={g('m_FogStripping')}; Linear/Exp/Exp2={g('m_FogKeepLinear')}/{g('m_FogKeepExp')}/{g('m_FogKeepExp2')}",
         "O 2.5 aplicava névoa no pipeline fixo, sem variante. Com 0 (automático) o build tirava a névoa (provado em 19/11). O arquivo tem 1 (personalizado, os 3 modos). "
         "[sem prova] o valor no arquivo não prova que os bundles em disco foram gerados com ele: conferir na D1.",
         "derived/pendente/nevoa/aplica.py; rodada completa de 19/11", "alta"),
        ("Shaders sem variante de névoa declarada", f"{len(sem_prog)} sem bloco CG/HLSL (pipeline fixo traduzido); {len(sem_fog)} com CG e sem multi_compile_fog: {', '.join(sem_fog) or '—'}; {com_fog} com multi_compile_fog",
         "[suposição] os de pipeline fixo recebem névoa pelo próprio Unity; os com CG e sem multi_compile_fog não têm névoa no Unity 6, e o 2.5 aplicava (ARB_fog). Prova: D1.",
         "", "alta" if sem_fog else "baixa"),
        ("Remoção de variantes de lightmap", f"m_LightmapStripping={g('m_LightmapStripping')} (automático)",
         f"[medido] {len(lm_kw)} shaders do jogo declaram palavra-chave de lightmap; então o modo automático não remove nada usado hoje. O 2.5 fazia lightmap por shader próprio (2º UV).",
         "—" if not lm_kw else "", "nenhuma" if not lm_kw else "alta"),
        ("Remoção de variantes de instancing", f"m_InstancingStripping={g('m_InstancingStripping')}; m_BrgStripping={g('m_BrgStripping')}",
         f"[medido] {len(inst_kw)} shaders do jogo declaram instancing; sem efeito hoje.", "—" if not inst_kw else "", "nenhuma" if not inst_kw else "média"),
        ("Shaders sempre incluídos", f"m_AlwaysIncludedShaders: {always} entradas",
         "[medido] o 2.5 incluía todo shader do ScriptMapper. No Unity 6, Shader.Find só acha shader incluído ou referenciado. Cobertura nome a nome: tools/cobertura/configuracoes.py.",
         "—", "nenhuma"),
        ("Espaço de cor", f"m_ActiveColorSpace={pkey('m_ActiveColorSpace')} (0 = gama)", "[medido] gama, como o 2.5 (o 2.5 só tinha gama).", "—", "nenhuma"),
        ("Caminho de render", f"m_RenderingPath={pkey('m_RenderingPath')}; GraphicsSettings m_DefaultRenderingPath={g('m_DefaultRenderingPath')} (1 = Forward)",
         "[suposição] Forward equivale ao caminho do 2.5; o 2.5 não tinha deferred.", "—", "nenhuma"),
        ("Luz em espaço linear e temperatura", f"m_LightsUseLinearIntensity={g('m_LightsUseLinearIntensity')}; m_LightsUseColorTemperature={g('m_LightsUseColorTemperature')}",
         "[medido] desligados, como no 2.5.", "—", "nenhuma"),
        ("Compressão do jogo", f"arquivo webGLCompressionFormat={pkey('webGLCompressionFormat')}; Compila(): {build_cod.get('compressionFormat', '—')}; original: {orig_comp}",
         "[suposição] muda só o tamanho do download e o tempo de carga, não o jogo.", "", "baixa"),
        ("Compressão dos bundles", f"BuildAssetBundleOptions: {', '.join(comp_bundle)} (LZ4); original: LZMA por tile",
         "[suposição] só tamanho e tempo de carga.", "", "baixa"),
        ("Limite de memória WebGL", f"webGLMaximumMemorySize={pkey('webGLMaximumMemorySize')} MB; inicial={pkey('webGLInitialMemorySize')}; crescimento={pkey('webGLMemoryGrowthMode')}",
         "[medido em 19/11] com 2 GB o jogo abortava por falta de memória. O web player 2.5 era um processo nativo sem esse teto.",
         "memória 4 GB decidida (tests/bench/2026-11-19-internacional/hipoteses.md, F1)", "média"),
        ("Linhas de execução", f"webGLThreadsSupport={pkey('webGLThreadsSupport')}",
         "[medido em 19/11] o WebGL informa 1 núcleo, e o cnOption escolhe distância de visão menor.", "patch em derived/pendente/qualidade (sem decisão de aplicar)", "alta"),
        ("Exceções", f"arquivo webGLExceptionSupport={pkey('webGLExceptionSupport')}; Compila(): {build_cod.get('exceptionSupport', '—')}",
         "[medido] o código de 2009 conta com exceção capturável (docs/RISCOS-DO-PORTE.md, seção 4). [suposição] custo de desempenho.",
         "decisão no código do Compila()", "baixa"),
        ("Remoção de código", f"stripEngineCode={pkey('stripEngineCode')}; managedStrippingLevel={pkey('managedStrippingLevel')} (padrão do alvo); link.xml: {'sim' if os.path.exists(os.path.join(RAIZ, 'client/Assets/link.xml')) else 'não'}",
         "[suposição] o IL2CPP remove tipos usados só por reflexão, SendMessage ou AddComponent por nome; o 2.5 (Mono) não removia nada.", "", "média"),
        ("Compilação do C#", f"scriptingBackend={pkey('scriptingBackend')} (WebGL = IL2CPP); apiCompatibilityLevel={pkey('apiCompatibilityLevel')}",
         "[suposição] IL2CPP sem JIT: sem Reflection.Emit, genéricos e Thread diferentes do Mono 2.x.", "", "média"),
        ("Coleta de lixo", f"gcIncremental={pkey('gcIncremental')}", "[suposição] no WebGL a coleta só roda entre quadros; o pico de memória difere do 2.5.", "", "baixa"),
        ("Ritmo de quadros", f"vSyncCount efetivo={fmt(q_cod.get('vSyncCount'))}; navegador usa requestAnimationFrame",
         "[suposição] o navegador limita o jogo à taxa da tela e pausa em aba oculta; o web player 2.5 rodava livre.", "", "média"),
        ("Ordem de execução de scripts", f".meta com executionOrder≠0: {'; '.join(ordem) or 'nenhum'}; [DefaultExecutionOrder]: {', '.join(ordem_attr) or 'nenhum'}",
         "[suposição] o 2.5 não tinha ordem configurável. O -1 no Panel_UserClothes vai no sentido errado (derived/pendente/grupo3/resultados.md); proposta: 1.",
         "", "média" if ordem else "nenhuma"),
        ("Código que roda antes da 1ª cena", f"RuntimeInitializeOnLoadMethod em: {', '.join(ganchos) or 'nenhum'}",
         "[medido] código novo do porte; não existe no original. Cada um precisa de razão própria (cultura, qualidade, fontes, ferramentas de medida).",
         "QualidadeOriginal: B20/B21; CulturaInvariante: RISCOS R14/R19", "baixa"),
        ("Tratamento de entrada", f"activeInputHandler={pkey('activeInputHandler')} (0 = Input Manager antigo)", "[medido] igual ao 2.5.", "—", "nenhuma"),
        ("Passo máximo do tempo", f"Maximum Allowed Timestep={chave(tm, 'Maximum Allowed Timestep')}; Maximum Particle Timestep={chave(tm, 'Maximum Particle Timestep')}",
         "[medido] campos ausentes do TimeManager do 2.5. [suposição] depois de uma travada, o FixedUpdate roda no máximo 0,33 s de atraso; o 2.5 talvez rodasse tudo.", "", "baixa"),
        ("Física nova", f"m_DefaultMaxDepenetrationVelocity={chave(dm, 'm_DefaultMaxDepenetrationVelocity')}; m_AutoSyncTransforms={chave(dm, 'm_AutoSyncTransforms')}; m_SolverType={chave(dm, 'm_SolverType')}; m_FrictionType={chave(dm, 'm_FrictionType')}",
         "[suposição] PhysX 2.8 → PhysX 4/5: colisão e atrito diferentes em detalhe; AutoSync=1 imita o 2.5.", "", "baixa"),
        ("Vozes de áudio", f"m_RealVoiceCount={chave(am, 'm_RealVoiceCount')}; m_VirtualVoiceCount={chave(am, 'm_VirtualVoiceCount')}; m_DSPBufferSize={chave(am, 'm_DSPBufferSize')}; Rolloff Scale={chave(am, 'Rolloff Scale')}",
         "[suposição] acima de 32 sons ao mesmo tempo, o Unity 6 cala os de menor prioridade; o limite do 2.5 não está no mainData.", "", "média"),
        ("Campos novos de qualidade", "lodBias, maximumLODLevel, particleRaycastBudget, streamingMipmaps*, terrain*",
         f"[medido] o QualidadeOriginal.cs grava lodBias={fmt(q_cod.get('lodBias'))} e maximumLODLevel={fmt(q_cod.get('maximumLODLevel'))}; o 2.5 não tinha LOD.", "—", "nenhuma"),
        ("Reflexo padrão", f"código: defaultReflectionMode={r_cod.get('defaultReflectionMode', '—')}, reflectionIntensity={fmt(r_cod.get('reflectionIntensity'))}; arquivo: m_DefaultReflectionMode={chave(rs_cena, 'm_DefaultReflectionMode')}",
         "[código lido] desliga o reflexo do céu, que o 2.5 não tinha. Não medido em execução.", "B21 (docs/PLANO.md)", "baixa"),
        ("Modo da névoa", f"arquivo m_FogMode={chave(rs_cena, 'm_FogMode')}; código fogMode={fmt(r_cod.get('fogMode'))} (3 = Exp2)",
         "[código lido] o 2.5 não tinha campo de modo; o shader original declara ARB_fog_exp2.", "B21 (docs/PLANO.md)", "nenhuma"),
    ]

    # ============================================================ saída
    contagem = {}
    for l in LINHAS:
        contagem[l[4]] = contagem.get(l[4], 0) + 1
    div = [l for l in LINHAS if l[4] in ("NÃO", "sem prova", "código", "sem equivalente")]
    graves = sorted([l for l in div if l[5] in ("alta", "média")], key=lambda l: (GRAV[l[5]], l[4] == "código", l[0], l[1]))
    sem_razao = [l for l in LINHAS if l[4] in ("NÃO", "sem prova") and l[7] == SEM_DECISAO]
    u6_sem_razao = [x for x in u6 if not x[3] and x[4] in ("alta", "média")]

    def cel(s):
        return str(s).replace("|", "\\|").replace("\n", " ")

    o = ["# Auditoria C1: configuração do projeto contra o original", "",
         "Gerado por `tools/auditoria/c1_configuracao.py`. Não edite à mão: rode o script de novo.", "",
         "## Entradas (SHA-256)", "",
         f"- `game-assets/{VER}/main.unity3d`: `{h_main}` (igual ao manifesto do launcher oficial)",
         f"- `mainData` extraído em memória: `{h_md}` (igual a `derived/{VER}/main/manifesto.json`)"]
    for p in sorted(ENTRADAS):
        if not p.startswith("game-assets"):
            o.append(f"- `{p}`: `{ENTRADAS[p]}`")
    o += ["", "## Como ler", "",
          "- **sim:** valor igual (números comparados em float32).",
          "- **NÃO:** valor diferente no arquivo e sem correção em código.",
          "- **código:** o arquivo difere, e um código do porte repõe o valor do original. O código foi lido; o valor em execução não foi medido (sonda G1).",
          "- **sem equivalente:** o campo do original não existe no Unity 6, ou mudou de significado.",
          "- **não se aplica:** campo do executável de mesa ou do editor.",
          "- **sem prova:** falta um lado ou falta oráculo. Nunca conta como «sim».",
          "- Na coluna de efeito, **[medido]** vem de arquivo ou de grep; **[código lido]** vem da leitura do código; **[suposição]** e **[dedução]** não têm prova.",
          "- Mapa de enum suposto igual entre 2.5 e Unity 6: shadows, shadowResolution, anisotropicTextures; blendWeights → skinWeights; textureQuality → globalTextureMipmapLimit; syncToVBL → vSyncCount.",
          "", "## Contagem", "",
          f"- Itens conferidos: {len(LINHAS)}"]
    for k in ("sim", "NÃO", "código", "sem equivalente", "não se aplica", "sem prova"):
        o.append(f"- {k}: {contagem.get(k, 0)}")
    o += [f"- Divergências (NÃO + sem prova) sem decisão do RM: {len(sem_razao)}",
          f"- Itens do Unity 6 sem equivalente no 2.5: {len(u6)}; de gravidade alta ou média sem razão escrita: {len(u6_sem_razao)}",
          "", "## Divergências de gravidade alta e média", "",
          "| seção | item | original | convertido | igual? | gravidade | efeito provável | razão |", "|---|---|---|---|---|---|---|---|"]
    for l in graves:
        o.append("| " + " | ".join(cel(x) for x in l) + " |")
    o += ["", "## Unity 6 faz, o 2.5 não fazia", "",
          "| item | configuração que controla (valor lido) | efeito provável | razão escrita | gravidade |", "|---|---|---|---|---|"]
    for x in u6:
        o.append("| " + " | ".join(cel(v) if v else SEM_DECISAO for v in x) + " |")
    o += ["", "## Tabela completa", "",
          "| seção | item | original | convertido | igual? | gravidade | efeito provável | razão |", "|---|---|---|---|---|---|---|---|"]
    for l in LINHAS:
        o.append("| " + " | ".join(cel(x) for x in l) + " |")
    texto = "\n".join(o) + "\n"
    os.makedirs(os.path.dirname(saida), exist_ok=True)
    open(saida, "w", encoding="utf-8").write(texto)

    print(f"itens conferidos: {len(LINHAS)}; " + "; ".join(f"{k}: {contagem.get(k, 0)}" for k in ("sim", "NÃO", "código", "sem equivalente", "não se aplica", "sem prova")))
    print(f"divergências sem decisão do RM: {len(sem_razao)}; itens só do Unity 6: {len(u6)} ({len(u6_sem_razao)} alta/média sem razão)")
    for l in graves[:12]:
        print(f"  [{l[5]}] {l[0]} | {l[1]} | {l[2]} → {l[3]} | {l[4]}")
    print(f"resultado: {rel(saida)}")
    return 1 if sem_razao or u6_sem_razao else 0


if __name__ == "__main__":
    sys.exit(main())
