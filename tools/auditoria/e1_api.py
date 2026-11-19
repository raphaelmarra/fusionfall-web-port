"""Auditoria E1 (docs/AUDITORIA.md, seção 4): inventário da API do Unity e do .NET usada pelo código do jogo,
classificada pelo comportamento no WebGL do Unity 6 comparado ao web player do Unity 2.5.

Fonte da lista (oráculo de completude): o IL dos 3 assemblies originais (derived/beta-20100104/main), desmontado
pelo ilspycmd. Cada referência [UnityEngine]UnityEngine.T::m ou [mscorlib|System...]System.X::m é um uso.
"usos" = número de instruções no IL original. As linhas (arquivo:linha) vêm do código atual em client/,
procuradas por texto nos arquivos das classes que usam o membro. Compat/ e Rede/ ficam fora do inventário:
servem só para classificar.

Grupos:
  1  igual
  2  trocado (mecanismo: trocas.py, extensão ou classe da Compat, atualizador de API, edição manual, página, configuração)
  3  aproximado (marca APROXIMAÇÃO na Compat25)
  3s stub ou aproximação sem a marca APROXIMAÇÃO
  4  comportamento diferente no WebGL e não tratado
  0  sem análise (nenhuma regra; NÃO é "igual")

Uso: python3 -I tools/auditoria/e1_api.py [--saida DIR]
Requer ilspycmd só na primeira execução: o IL vai para derived/auditoria-e1/il e os tipos do motor do WebGL do
Unity 6 (fonte MOTOR) para derived/auditoria-e1/motor-webgl. Só lê client/; não grava nada fora da pasta de saída."""
import collections
import glob
import os
import re
import subprocess
import sys

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
MAIN = os.path.join(RAIZ, "derived/beta-20100104/main")
CACHE = os.path.join(RAIZ, "derived/auditoria-e1/il")
ASSEMBLIES = ["Assembly - CSharp", "Assembly - CSharp - first pass", "Assembly - UnityScript - first pass"]
PASTAS = ["client/Assets/Scripts/FusionFall", "client/Assets/Plugins/FusionFall"]
COMPAT = os.path.join(RAIZ, "client/Assets/Plugins/FusionFall/Compat")
SAIDA = os.path.join(RAIZ, "tests/bench/2026-11-19-auditoria-e1")

# System.* sensível à plataforma (prefixo do tipo; para DateTime só os membros listados)
SISTEMA = ("System.Threading.", "System.IO.", "System.Net.", "System.Diagnostics.", "System.Data.",
           "System.Runtime.InteropServices.Marshal", "System.Environment", "System.Random", "System.GC",
           "System.Console", "System.TimeZone", "System.Text.Encoding", "System.Globalization.CultureInfo", "System.Timers.",
           "MySql.")
TIPO = re.compile(r"\[UnityEngine\]UnityEngine\.(?P<t>[\w.]+(?:/\w+)?)(?!\w|::)")
# tipos e membros que o pedido manda conferir; o relatório declara o zero quando o IL não tem nenhuma referência
ZEROS = [r"UnityEngine\.Caching\b", r"UnityEngine\.Microphone\b", r"UnityEngine\.WebCamTexture\b", r"System\.Threading\.Timer\b",
         r"System\.Timers\.", r"System\.Environment\b", r"System\.Random\b", r"System\.Threading\.Thread::Start\b",
         r"System\.Threading\.ThreadPool\b", r"System\.Diagnostics\.Process\b", r"System\.Diagnostics\.Stopwatch\b",
         r"Application::ExternalEval\b", r"Application::get_absoluteURL\b", r"Application::get_srcValue\b",
         r"Application::set_runInBackground\b", r"Application::set_targetFrameRate\b", r"Screen::set_showCursor\b",
         r"PlayerPrefs::Save\b", r"Input::get_compositionString\b", r"Input::get_inputString\b", r"System\.Net\.WebClient\b",
         r"System\.Net\.HttpWebRequest\b", r"System\.Net\.Dns\b", r"System\.DateTime::get_Today\b"]
DATETIME = {"get_Now", "get_UtcNow", "get_Today", "ToLocalTime", "ToUniversalTime"}

REF = re.compile(r"\[(?P<asm>[^\]]+)\](?P<tipo>(?:UnityEngine|System|MySql)[\w.]*(?:/\w+)?)::(?P<m>\.ctor|\.cctor|[\w<>]+)")
MENSAGENS = ["OnApplicationQuit", "OnApplicationFocus", "OnApplicationPause", "OnLevelWasLoaded", "OnRenderImage",
             "OnPreRender", "OnPostRender", "OnPreCull", "OnWillRenderObject", "OnMouseDown", "OnMouseUp", "OnMouseEnter",
             "OnMouseExit", "OnMouseOver", "OnMouseDrag", "OnGUI", "OnConnectedToServer", "OnDisconnectedFromServer",
             "OnServerInitialized", "OnFailedToConnect", "OnNetworkInstantiate", "OnSerializeNetworkView"]


def gera_il():
    os.makedirs(CACHE, exist_ok=True)
    for a in ASSEMBLIES:
        destino = os.path.join(CACHE, a + ".il")
        if os.path.exists(destino) and os.path.getsize(destino) > 0:
            continue
        env = dict(os.environ)
        env.setdefault("DOTNET_ROOT", "/opt/homebrew/opt/dotnet/libexec")
        env["PATH"] = env.get("PATH", "") + ":" + os.path.expanduser("~/.dotnet/tools")
        with open(destino, "w", encoding="utf-8") as f:
            subprocess.run(["ilspycmd", "-il", "-r", MAIN, os.path.join(MAIN, a + ".dll")], stdout=f, check=True, env=env)


def le_il():
    """{chave: {"usos": n, "instancia": bool, "classes": Counter}}; chave = Tipo::membro (sem o prefixo UnityEngine.)."""
    usos = {}
    tipos = collections.Counter()
    zeros = collections.Counter()
    zrx = [re.compile(z) for z in ZEROS]
    for a in ASSEMBLIES:
        classe = "?"
        for linha in open(os.path.join(CACHE, a + ".il"), encoding="utf-8"):
            for t in TIPO.finditer(linha):
                tipos[t.group("t")] += 1
            if "System" in linha or "UnityEngine" in linha:
                for z, rx in zip(ZEROS, zrx):
                    if rx.search(linha):
                        zeros[z] += 1
            if linha.startswith(".class"):
                classe = linha.split()[-1].split("`")[0].split(".")[-1]
                continue
            if "::" not in linha:
                continue
            for r in REF.finditer(linha):
                tipo, m = r.group("tipo"), r.group("m")
                if tipo.startswith("System") or tipo.startswith("MySql"):
                    if tipo == "System.DateTime":
                        if m not in DATETIME:
                            continue
                    elif not tipo.startswith(SISTEMA):
                        continue
                curto = tipo[len("UnityEngine."):] if tipo.startswith("UnityEngine.") else tipo
                chave = curto + "::" + m
                u = usos.setdefault(chave, {"usos": 0, "instancia": False, "classes": collections.Counter()})
                u["usos"] += 1
                antes = linha[: r.start()]
                u["instancia"] |= " instance " in antes or re.search(r"\b(ldfld|stfld|ldflda)\b", antes) is not None
                u["classes"][classe] += 1
    # tipo citado sem nenhum membro usado (typeof, cast, classe base, campo, enum): entra como Tipo::(tipo)
    com_membro = {k.split("::")[0] for k in usos}
    for t, n in tipos.items():
        if t not in com_membro:
            usos[t + "::(tipo)"] = {"usos": n, "instancia": False, "classes": collections.Counter(), "so_tipo": True}
    return usos, zeros


def limpa(linha):
    """Tira literais de texto e comentário de fim de linha, mantendo o resto."""
    linha = re.sub(r'@?"(?:[^"\\]|\\.)*"', '""', linha)
    linha = re.sub(r"'(?:[^'\\]|\\.)'", "''", linha)
    i = linha.find("//")
    return linha if i < 0 else linha[:i]


def le_client():
    arquivos = {}
    for p in PASTAS:
        for a in sorted(glob.glob(os.path.join(RAIZ, p, "**", "*.cs"), recursive=True)):
            if f"{os.sep}Compat{os.sep}" in a or f"{os.sep}Rede{os.sep}" in a:
                continue
            rel = os.path.relpath(a, RAIZ)
            arquivos[rel] = [limpa(l) for l in open(a, encoding="utf-8", errors="replace").read().split("\n")]
    por_classe = collections.defaultdict(list)
    for rel in arquivos:
        por_classe[os.path.splitext(os.path.basename(rel))[0]].append(rel)
    return arquivos, por_classe


def nome_membro(m):
    if m.startswith(("get_", "set_")):
        return m[4:]
    if m.startswith("add_") or m.startswith("remove_"):
        return m.split("_", 1)[1]
    return m


ATRIBUTOS = {"AddComponentMenu", "ExecuteInEditMode", "HideInInspector", "RequireComponent", "SerializeField",
             "ContextMenu", "DefaultMemberAttribute", "CompilerGeneratedAttribute", "ParamArrayAttribute"}


def padrao(chave, instancia):
    tipo, m = chave.split("::")
    curto = tipo.split(".")[-1].split("/")[-1]
    if m in ("get_Item", "set_Item") or m.startswith("op_") or m in ("Finalize", ".cctor"):
        return None  # indexador, operador e finalizador não têm texto próprio
    if m == ".ctor" and curto == "WindowFunction":  # delegado criado do nome do método em GUI.Window(...)
        return re.compile(r"\bGUI(?:Layout)?\.Window\s*\(")
    if m == ".ctor" and curto in ATRIBUTOS:
        return re.compile(r"\[\s*(?:[\w.]+\.)?" + re.escape(curto) + r"\b")
    if m == ".ctor" and curto in ("MonoBehaviour", "ScriptableObject", "Object", "Behaviour", "Component"):
        return re.compile(r"(?:class\s+\w+\s*:\s*(?:UnityEngine\.)?" + re.escape(curto) + r"\b|\bnew\s+" + re.escape(curto) + r"\s*\()")
    if m == ".ctor":
        return re.compile(r"\bnew\s+(?:[\w.]+\.)?" + re.escape(curto) + r"\s*[\(\[{]")
    n = nome_membro(m)
    if instancia:
        return re.compile(r"(?:\.\s*" + re.escape(n) + r"\b|(?<![\w.])" + re.escape(n) + r"\s*\()")
    return re.compile(r"\b" + re.escape(curto) + r"\s*\.\s*" + re.escape(n) + r"\b")


def localiza(usos, arquivos, por_classe):
    for chave, u in usos.items():
        if u.get("so_tipo"):
            curto = chave.split("::")[0].split(".")[-1].split("/")[-1]
            rx = re.compile(r"(?<![\w.])(?:UnityEngine\.)?" + re.escape(curto) + r"\b")
            u["linhas"] = [f"{rel.split('/FusionFall/', 1)[-1]}:{i}" for rel, ls in arquivos.items()
                           for i, l in enumerate(ls, 1) if rx.search(l)]
            continue
        rx = padrao(chave, u["instancia"])
        linhas = []
        if rx is not None:
            alvo = []
            for c in u["classes"]:
                alvo += por_classe.get(c, [])
            if not alvo:
                alvo = list(arquivos)
            for rel in sorted(set(alvo)):
                for i, l in enumerate(arquivos[rel], 1):
                    if rx.search(l):
                        linhas.append(f"{rel.split('/FusionFall/', 1)[-1]}:{i}")
        u["linhas"] = linhas


def mensagens(arquivos):
    achou = collections.defaultdict(list)
    rx = re.compile(r"\bvoid\s+(" + "|".join(MENSAGENS) + r")\s*\(")
    for rel, ls in arquivos.items():
        for i, l in enumerate(ls, 1):
            m = rx.search(l)
            if m:
                achou[m.group(1)].append(f"{rel.split('/FusionFall/', 1)[-1]}:{i}")
    return achou


# ---------------------------------------------------------------------------------------------------------------
# Classificação. Primeira regra que casa (re.fullmatch na chave Tipo::membro) vence.
# Campos: grupo, ev (medido | suposto | leitura), nota (mecanismo, efeito ou motivo), e, só no grupo 4:
# sev (alta | média | baixa), efeito, correcao, decisao.
# Fontes citadas: FJS = derived/webgl-ptr/Build/webgl-ptr.framework.js; MOTOR = DLL gerenciada do WebGL do Unity 6.3
# (PlaybackEngines/WebGLSupport/Managed) decompilada em derived/auditoria-e1/motor-webgl; PAG = derived/webgl-ptr/index.html.
# Nenhum fato do web player 2.5 foi conferido em binário (não há UnityEngine 2.5 no projeto): quando a regra depende
# dele, ev = suposto.
# ---------------------------------------------------------------------------------------------------------------
TR = "trocas.py"
EXT = "extensão da Compat25"
CLS = "classe da pasta Compat"
UPD = "atualizador de API do Unity (fora do trocas.py)"
MAN = "edição manual (fora do trocas.py)"
CFG = "configuração do projeto"

R = []


def regra(padrao_chave, grupo, ev, nota, **k):
    R.append((re.compile(padrao_chave), dict(grupo=grupo, ev=ev, nota=nota, **k)))


# --- grupo 4: diferente no WebGL e não tratado ----------------------------------------------------------------
regra(r"SystemInfo::get_processorCount", "4", "deduzido de medição",
      "valor no WebGL deduzido de far=200 medido (vale se a rodada começou sem opção salva, não conferido)", sev="alta",
      efeito="cnOption.GetCurrentLevel escolhe GoodPerformance (fVisibility 0,25, câmera a 200 m) em vez de BestQuality "
             "(600 m); objetos comuns somem a 100 m em vez de 350 m",
      fonte="tests/bench/2026-11-19-nevoa/rodada-nevoa.txt (far=200 → fVisibility 0,25 pela tabela de cnOption.cs:83-89); FJS sem hardwareConcurrency",
      correcao="Compat25.ProcessorCount lendo navigator.hardwareConcurrency, por regra no trocas.py; cnOption fica igual",
      decisao="patch pronto e aprovado, não aplicado: derived/pendente/qualidade/aplica.py")
regra(r"SystemInfo::get_(graphicsMemorySize|systemMemorySize)", "4", "deduzido de medição",
      "a escolha GoodPerformance implica memória de vídeo ≥ 256 e (vídeo < 512 ou memória < 2000); valor exato não lido", sev="alta",
      efeito="mesma escolha de qualidade do processorCount. Pela dedução, o patch de núcleos sozinho leva a GoodQuality ou Balanced, "
             "não a BestQuality",
      fonte="dedução da regra em cnOption.cs:425-445 com fVisibility 0,25; MOTOR: nativo (GetGraphicsMemorySize, GetPhysicalMemoryMB)",
      correcao="ler o valor com a linha [sistema] do patch; se < 512/2000, RM decide o valor da máquina de referência",
      decisao="patch registra o valor bruto; decisão do valor pendente")
regra(r"Application::ExternalCall", "4", "medido",
      "Unity 6 monta 'Funcao(args);' e faz eval com try/catch", sev="média",
      efeito="HomePage, PageOut, PayPage, MarkProgress, downloadTrackingStarted e authDoCallback só registram no console: "
             "sair do jogo e voltar ao site não fazem nada; o login da página depende do autologin.js",
      fonte="MOTOR Application.ExternalCall/BuildInvocationForArguments; FJS _JS_Eval_EvalJS; PAG linha 13 (funções que só registram)",
      correcao="implementar as 6 funções na página (index.html), sem tocar no client",
      decisao="C24 (tests/bench/2026-11-17-inventario/motor.md) aberto")
regra(r"System\.Threading\.Thread::Sleep", "4", "medido",
      "7 chamadas no original: 3 viraram Compat25.Dorme por edição manual (sem regra no trocas.py), 1 sumiu com o csSocket "
      "reescrito, 3 seguem como Thread.Sleep", sev="baixa",
      efeito="cnGUINanocom.cs:2230, 2279, 2329: a pausa de 2 s depois de PageOut/HomePage/PayPage some; o jogo segue na hora",
      fonte="spike 4a (Thread.Sleep volta na hora no WebGL, citado na Compat25.Dorme); contagem deste script",
      correcao="regra no trocas.py: Thread.Sleep( → Compat25.Dorme( (cobre as 6 e confere por contagem)",
      decisao="C25 aberto; Dorme existe", troca=(MAN, r"Compat25\.Dorme\("))
regra(r"Screen::(SetResolution|get_fullScreen|get_currentResolution|get_resolutions)", "4", "suposto",
      "tela cheia no navegador só com gesto do usuário; resolução da tela vista pelo canvas", sev="média",
      efeito="cnOption.Apply pede tela cheia sem gesto (não acontece ou acontece no clique seguinte); a lista de resoluções "
             "do menu de opções muda; SetResolution muda o buffer com o canvas de tamanho fixo (imagem esticada)",
      fonte="FJS requestFullscreen (14 ocorrências, ligado a eventos); PAG matchWebGLToCanvasSize=false, devicePixelRatio=1",
      correcao="medir na rodada; se divergir, a página ajusta o canvas à resolução pedida (sem mudar o cnOption)",
      decisao="U32 e C26: 'revisar na R1'")
regra(r"Screen::(get_lockCursor|set_lockCursor)", "4", "misto",
      "no Unity 6 vira Cursor.lockState + Cursor.visible", sev="média",
      efeito="pointer lock do navegador: só depois de clique, Esc solta, e o Chrome atrasa um novo bloqueio; giro de câmera "
             "com o botão direito pode falhar ou deixar o cursor visível",
      fonte="MOTOR Screen.lockCursor (decompilado); FJS requestPointerLock; regra do web player 2.5 sobre o clique: suposto",
      correcao="teste de câmera no robô; se falhar, tratar na Compat sem mudar a lógica",
      decisao="C26 aberto")
regra(r"PlayerPrefs::.*", "4", "suposto",
      "WebGL guarda os PlayerPrefs em /idbfs (IndexedDB) e a página liga autoPersist (medido: FJS e PAG "
      "autoSyncPersistentDataPath=true); o jogo nunca chama PlayerPrefs.Save (0 no IL, medido); falta saber se o Unity grava "
      "o arquivo a cada Set sem Save", sev="média",
      efeito="opções gráficas, resolução e dados salvos podem se perder ao fechar a aba; limite de 1 MB",
      fonte="IL: 0 referências a PlayerPrefs::Save; persistência no WebGL sem Save não conferida",
      correcao="teste: gravar opção, recarregar a página, ler. Se perder: PlayerPrefs.Save na Compat depois de cada Set (troca)",
      decisao="U36 e C29: 'medir'")
regra(r"Application::OpenURL", "4", "misto",
      "WebGL abre com window.open(url, '_blank')", sev="baixa",
      efeito="abre em outra aba ou é barrado pelo bloqueador de pop-up (chamada fora do gesto: suposto); as URLs são de sites mortos",
      fonte="FJS _JS_Eval_OpenURL",
      correcao="decisão do RM sobre destino dos links (C28)",
      decisao="C28 aberto")
regra(r"Application::Quit", "4", "suposto",
      "comportamento do Quit no WebGL do Unity 6 não conferido (no web player era ignorado: suposto)", sev="baixa",
      efeito="CnLoginMode.cs:948, depois do OpenURL de saída: o jogo pode parar na aba",
      fonte="MOTOR: Quit(int) nativo, sem corpo gerenciado",
      correcao="medir no robô (botão sair da tela de login)", decisao="nenhuma")
regra(r"System\.(DateTime::(get_Now|ToLocalTime)|TimeZone::get_(CurrentTimeZone|StandardName))", "4", "suposto",
      "fuso no IL2CPP do WebGL", sev="baixa",
      efeito="hora local mostrada (prazo de item 'At hh:mm tt <fuso>' em EquipPopup/UnequipPopup/BagicPopup, correio, missões) "
             "pode sair em UTC ou sem nome de fuso; intervalos medidos por diferença de DateTime.Now não mudam",
      fonte="FJS tem _tzset_js e getTimezoneOffset (hora local provável); nome do fuso no IL2CPP não conferido",
      correcao="medir: um Debug.Log de DateTime.Now e TimeZone.StandardName na sonda G1",
      decisao="nenhuma")
regra(r"AudioSource::Play", "4", "suposto",
      "o navegador só libera o áudio depois do primeiro gesto", sev="baixa",
      efeito="música e sons antes do primeiro clique ou tecla não tocam ou atrasam",
      fonte="FJS _JS_Sound_ResumeIfNeeded (retoma o AudioContext no gesto)",
      correcao="aceitar (o login exige clique) ou tela 'clique para jogar' na página", decisao="C35 aberto")
regra(r"Input::(GetKey|GetKeyDown|GetKeyUp|get_anyKeyDown)", "4", "suposto",
      "teclas reservadas pelo navegador e IME", sev="baixa",
      efeito="Ctrl+W, Ctrl+T, F5, F11 não chegam ao jogo; acento e IME no chat podem divergir",
      fonte="comportamento padrão do navegador; não medido",
      correcao="teste de digitação (C36)", decisao="C36 aberto")
regra(r"Application::get_dataPath", "4", "suposto",
      "no WebGL é a URL da pasta do arquivo de dados", sev="baixa",
      efeito="só no caminho de reserva (AssetLoader.cs:1168, assetInfo vazio) e no ramo do editor (CnLoginMode.cs:418); "
             "a pasta pode ser Build/ em vez da pasta da página",
      fonte="valor no build não medido; a página serve assetInfo.php (caminho de reserva não usado hoje)",
      correcao="medir com a sonda G1; se divergir, nada a fazer enquanto assetInfo.php existir", decisao="nenhuma")

regra(r"GameObject::(get_active|set_active|SetActiveRecursively)", "4", "misto",
      "diferença de versão do Unity (mudou no 4.0), não do WebGL. Unity 6: get = IsActive (na hierarquia), set = SetSelfActive, "
      "SetActiveRecursively obsoleto. A troca de Component.active no trocas.py usa activeSelf, que não é o mesmo que IsActive", sev="média",
      efeito="no 2.5 o filho seguia ativo sob pai inativo; no 6 o pai inativo desliga os filhos. Objetos, efeitos ou janelas "
             "podem sumir ou continuar ativos de forma diferente do original",
      fonte="MOTOR GameObject.active e SetActiveRecursively (decompilado); riscos.py U07 (43 usos em 14 arquivos)",
      correcao="revisar cada uso; se preciso, Compat com a semântica do 2.5 (ativo só do próprio objeto)",
      decisao="U07 e C16 abertos (hipótese)")

regra(r"Mensagem::OnApplicationQuit", "4", "suposto",
      "mensagem definida pelo jogo; no WebGL não roda ao fechar a aba", sev="baixa",
      efeito="cnNetworkManager.cs:120 desconecta do servidor; sem ela, o servidor só percebe a saída por tempo esgotado",
      fonte="comportamento do navegador (fechar aba não dá tempo ao laço do Unity); não medido",
      correcao="a página chama SendMessage('...', 'OnApplicationQuit') no evento pagehide", decisao="nenhuma")
regra(r"Mensagem::OnRenderImage", "1", "medido",
      "pipeline embutido (GraphicsSettings m_CustomRenderPipeline: {fileID: 0}): o Unity 6 chama OnRenderImage")
regra(r"Mensagem::.*", "1", "suposto", "mensagem do motor sem dependência de plataforma")

# --- grupo 3: aproximação marcada na Compat25 -----------------------------------------------------------------
regra(r"AssetBundle::LoadAsynchronous|AssetBundleRequest::.*", "3", "leitura",
      "PedidoDeAsset: carga síncrona (APROXIMAÇÃO); travadas de ~36 s medidas (C09)", aprox="PedidoDeAsset")
regra(r"TerrainData::GetSubMesh", "3", "leitura", "Compat25Extensoes.GetSubMesh reescrito (APROXIMAÇÃO, C12)", aprox="GetSubMesh")
regra(r"AudioSource::set_rolloffFactor", "3", "leitura", "Compat25.SetRolloffFactor (APROXIMAÇÃO, C10)", aprox="SetRolloffFactor",
      troca=(TR, r"Compat25\.SetRolloffFactor\("))
regra(r"AudioSource::set_maxVolume", "3", "leitura", "Compat25.SetMaxVolume vira volume (APROXIMAÇÃO, C10)", aprox="SetMaxVolume",
      troca=(TR, r"Compat25\.SetMaxVolume\("))
regra(r"GUIClip::Unclip", "3", "leitura", "Compat25.GUIClipUnclip pela matriz da GUI (APROXIMAÇÃO, C11)", aprox="GUIClipUnclip",
      troca=(TR, r"Compat25\.GUIClipUnclip\("))

# --- grupo 3s: stub ou aproximação sem a marca ----------------------------------------------------------------
_n = "classe GUIText da Compat não desenha (C21); usado só no FrameRateCounter"
regra(r"Component::get_guiText", "3s", "leitura", _n, troca=(TR, r"GetComponent<GUIText>\(\)"))
regra(r"GUIText::.*", "3s", "leitura", _n)
_n = "classe GUITexture da Compat não desenha (C21); usada no cnMoviePlayer"
regra(r"Component::get_guiTexture", "3s", "leitura", _n, troca=(TR, r"GetComponent<GUITexture>\(\)"))
regra(r"GUITexture::.*", "3s", "leitura", _n)
_n = "MovieTexture e Compat25.MovieDeWWW: não tocam nada e dizem 'pronto' (C22)"
regra(r"WWW::get_movie", "3s", "leitura", _n, troca=(TR, r"Compat25\.MovieDeWWW\("))
regra(r"MovieTexture::.*", "3s", "leitura", _n)
regra(r"Application::LoadLevelAdditiveAsynchronous", "3s", "leitura",
      "Compat25.LoadLevelAdditiveAsynchronous descarta o atraso do LateAwake (C19)", troca=(TR, r"Compat25\.LoadLevelAdditiveAsynchronous\("))
regra(r"Material::\.ctor", "3s", "leitura",
      "12 dos 23 usos passam pela Compat25.MaterialFromSource; sem o shader cai em Hidden/Internal-Colored (8 efeitos, C15)",
      troca=(TR, r"Compat25\.MaterialFromSource\("))
regra(r"Resources::GarbageCollectAssets", "3s", "leitura", "Compat25.GarbageCollectAssets ignora o limite pedido",
      troca=(TR, r"Compat25\.GarbageCollectAssets\("))
regra(r"TerrainData::get_lightmap", "3s", "leitura", "Compat25.GetTerrainLightmap: dicionário sem escritor, sempre nulo (C13)",
      troca=(TR, r"Compat25\.GetTerrainLightmap\("))
_n = "classe ParticleEmitter da Compat repassa ao ParticleSystem; ignora mudanças de tamanho e velocidade em execução (C20)"
regra(r"Component::get_particleEmitter", "3s", "leitura", _n, troca=(TR, r"GetComponent<ParticleEmitter>\(\)"))
regra(r"ParticleEmitter::.*", "3s", "leitura", _n)
regra(r"Material::SetTexturePivot", "3s", "leitura", "extensão da Compat25 grava só o vetor <prop>_Pivot (C14)")

# --- grupo 2: trocado ---------------------------------------------------------------------------------------
regra(r"Application::get_platform", "2", "leitura", TR + ": WebPlayer → WebGLPlayer (8 constantes no client)")
regra(r"Application::PreloadAndGarbageCollect", "2", "leitura", TR, troca=(TR, r"Compat25\.PreloadAndGarbageCollect\("))
regra(r"Component::get_active", "2", "leitura", TR + ": ((Component)x).active → .gameObject.activeSelf",
      troca=(TR, r"\.gameObject\.activeSelf"))
regra(r"ScriptableObject::\.ctor", "2", "leitura", TR + ": new X() → ScriptableObject.CreateInstance<X>()")
regra(r"Texture::\.ctor", "2", "leitura", TR + ": new Texture() → new Texture2D(1, 1)", troca=(TR, r"new Texture2D\(1, 1\)"))
regra(r"LayerMask::NameToLayer", "2", "leitura", TR + ": inicializador estático vira propriedade; o valor é o mesmo")
regra(r"Resources::LoadAssetAtPath", "2", "leitura",
      UPD + " (→ UnityEditor.AssetDatabase) e depois " + TR + " (→ Compat25.EditorLoadAssetAtPath, nulo no build, como no web player)",
      troca=(TR, r"Compat25\.EditorLoadAssetAtPath\("))
regra(r"AssetBundle::Load", "2", "leitura", EXT + ": Load(nome, tipo) devolve o componente da raiz, como no 2.5")
regra(r"WWWCached::.*", "2", "leitura", CLS + ": WWWCached sobre UnityWebRequestAssetBundle com dependências (D2)")
regra(r"AsynchronousOperation::.*", "2", "leitura", CLS + ": AsynchronousOperation envolve AsyncOperation")
regra(r"ParticleRenderer::.*", "2", "leitura", CLS + ": ParticleRenderer repassa curvas e uvTiles ao ParticleSystem")
for _n, _t in [("animation", "Animation"), ("audio", "AudioSource"), ("camera", "Camera"), ("renderer", "Renderer"),
               ("rigidbody", "Rigidbody")]:
    regra(r"(Component|GameObject)::get_" + _n, "2", "medido", UPD + ": ." + _n + " → GetComponent<" + _t + ">()",
          troca=(UPD, r"GetComponent<" + _t + r">\(\)"))
regra(r"Camera::get_mainCamera", "2", "medido", UPD + ": Camera.mainCamera → Camera.main", troca=(UPD, r"\bCamera\.main\b"))
regra(r"Camera::set_fov", "2", "medido", UPD + ": fov → fieldOfView", troca=(UPD, r"\bfieldOfView\b"))
regra(r"GL::SetRevertBackfacing", "2", "medido", UPD + ": → GL.invertCulling (MOTOR: UnityUpgradable)", troca=(UPD, r"GL\.invertCulling"))
regra(r"QualitySettings::set_masterTextureLimit", "2", "medido", UPD + ": → globalTextureMipmapLimit (MOTOR: UnityUpgradable)",
      troca=(UPD, r"globalTextureMipmapLimit"))
regra(r"TerrainData::get_heightmap(Width|Height)", "2", "medido", UPD + ": → heightmapResolution", troca=(UPD, r"heightmapResolution"))
regra(r"Transform::GetChildCount", "2", "medido", UPD + ": → childCount", troca=(UPD, r"\bchildCount\b"))
regra(r"WWW::get_data", "2", "leitura", UPD + ": WWW.data → WWW.text (AssetLoader.cs:1164)")
regra(r"System\.Net\.IPAddress::Parse", "2", "leitura", TR + ": regra 'IP sem zeros finais' (TrimEnd do \\0 do array fixo)",
      troca=(TR, r"szIPAddress\.TrimEnd\("))
regra(r"System\.Net\.IPEndPoint::\.ctor", "1", "leitura", "só monta o endereço; no WebGL o transporte usa o host da página (Rede/Transporte.cs)")
regra(r"System\.Net\..*|System\.Threading\.Thread::(Join|Interrupt|BeginCriticalRegion|EndCriticalRegion)", "2", "leitura",
      MAN + ": csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1)",
      troca=(MAN, None))
regra(r"System\.Globalization\.CultureInfo::.*", "2", "leitura",
      CLS + ": CulturaInvariante força a cultura invariante antes da primeira cena (R14, R19)")
regra(r"Shader::Find", "2", "misto",
      CFG + ": 27 dos 28 nomes estão em Always Included (GraphicsSettings.asset); o que falta "
      "(SkinnedToonShading_vertexColorAD) também faltava no original segundo Editor/Migracao/Migracao.cs:168 (leitura)")

# --- grupo 1: igual ----------------------------------------------------------------------------------------------
regra(r"SystemInfo::get_(supportsImageEffects|supportsRenderTextures)", "1", "medido",
      "MOTOR: sempre true; o original era Pro com efeitos de imagem (true: suposto)")
regra(r"SystemInfo::get_graphicsDevice(Name|Version)", "1", "leitura",
      "só compara com o Mac Intel GMA X3100 (CnGuiCharacter_info.cs:248); falso em qualquer outra máquina, como no original")
regra(r"RenderTexture::GetTexelOffset", "1", "medido",
      "MOTOR: sempre (0,0). No D3D9 do 2.5 era meio texel; o código usa o valor para compensar, então o resultado visual é o mesmo (suposto)")
regra(r"Application::CanStreamedLevelBeLoaded", "1", "suposto",
      "WebGL: true se a cena está no build (MOTOR); web player: true quando a cena já foi baixada. Iguais com as cenas-tile no build (C18)")
regra(r"Application::(get_isEditor|get_isPlaying|LoadLevelAdditive)", "1", "suposto", "sem dependência de plataforma")
regra(r"Screen::get_(width|height)", "2", "leitura",
      "página: PAG fixa devicePixelRatio=1 e matchWebGLToCanvasSize=false; tamanho do buffer em pixels. Igual ao 2.5: suposto")
regra(r"Input::.*", "1", "suposto", "eixos e botões vêm do InputManager.asset (conferir na C1)")
regra(r"Time::.*", "1", "suposto",
      "relógio por performance.now; o ritmo dos quadros segue o requestAnimationFrame (ver 'fora do inventário')")
regra(r"QualitySettings::.*", "1", "suposto", "níveis e valores conferidos na auditoria C1 e na QualidadeOriginal; FrameRateCounter é script de teste")
regra(r"Shader::.*", "1", "suposto", "isSupported e palavras-chave dependem dos shaders convertidos (auditorias D1 e D2)")
regra(r"(GL|RenderTexture|Graphics|Camera|Material|Texture(?:2D)?|Mesh|MeshFilter|Renderer|SkinnedMeshRenderer|Skybox|RenderSettings)::.*",
      "1", "suposto", "WebGL 2 cobre a API; diferença visual fica nas auditorias D e H")
regra(r"(AudioSource|AudioClip|AudioListener)::.*", "1", "suposto", "API suportada no áudio do WebGL (Web Audio)")
regra(r"WWW::\.ctor", "4", "misto",
      "URL absoluta para outro site exige CORS no navegador (no web player era crossdomain.xml: suposto)", sev="baixa",
      efeito="Reporter.cs:337 envia para http://www.fusionfall.com/tools/scripts/track_relay.php: bloqueado (site morto e sem CORS); "
             "as outras URLs são relativas ou lidas de arquivo da página",
      fonte="Reporter.cs:337 (leitura); regra de CORS do navegador",
      correcao="desligar o envio ou apontar para a página (C27)", decisao="C27 aberto")
regra(r"WWW::.*|WWWForm::.*", "1", "suposto",
      "WWW do Unity 6 sobre UnityWebRequest; URLs relativas já trocadas no trocas.py; espera por isDone: ver 'Laços de espera' (R12)")
regra(r"Resources::Load", "1", "medido",
      "guixdtdatas e GameTips existem em Assets/Resources; Effects/* falta no client e também no mainData original")
regra(r"Random::.*", "1", "suposto",
      "o gerador do Unity 6 difere do 2.5, mas a única semente é o relógio (CnGuiNameCreation.cs:487): sem sequência fixa a preservar")
regra(r"Debug::.*", "1", "suposto", "Debug.Log vai para o console do navegador")
regra(r"RuntimePlatform::\(tipo\)", "2", "leitura", TR + ": WebPlayer → WebGLPlayer (ver 'Constantes de enum')")
regra(r"Font::\(tipo\)", "2", "leitura", CLS + ": FontesBitmap monta o FontAsset de bitmap para o IMGUI (C05)")
regra(r"(KeyCode|EventType|TextAnchor|ScaleMode|WrapMode|FocusType|CameraClearFlags|AnimationBlendMode|SendMessageOptions|HideFlags|"
      r"TextureWrapMode|CollisionFlags|QueueMode|AnisotropicFiltering)::\(tipo\)", "1", "suposto",
      "enum: o IL guarda o número e o decompilador deu o nome pelo Unity 6; números iguais entre as versões (suposto)")
regra(r"QualityLevel::\(tipo\)", "1", "leitura", "só como retorno de QualitySettings.currentLevel (FrameRateCounter); sem texto próprio",
      implicito=True)
regra(r"(Coroutine|GUILayoutOption|MeshRenderer)::\(tipo\)", "1", "suposto", "tipo citado sem membro próprio; sem plataforma")
regra(r"(Vector[234]|Quaternion|Matrix4x4|Mathf|Color|Rect|Bounds|Ray|RaycastHit|Keyframe|AnimationCurve|RectOffset|GUIContent|"
      r"CombineInstance|Resolution|LayerMask|ControllerColliderHit|TrackedReference)::.*", "1", "suposto", "cálculo puro, sem plataforma")
regra(r"(Object|GameObject|Component|Transform|MonoBehaviour|Behaviour|ScriptableObject|TextAsset|WaitForSeconds|WaitForEndOfFrame|"
      r"AddComponentMenu|ExecuteInEditMode|HideInInspector|RequireComponent)::.*", "1", "suposto",
      "API de cena sem plataforma; active e SetActiveRecursively mudaram de semântica no Unity 4 (U07, C16), risco de versão e não de WebGL")
regra(r"(Animation|AnimationState|AnimationEvent|Rigidbody|CharacterController|Collider|MeshCollider|TerrainCollider|Joint|SpringJoint|"
      r"Physics|Terrain|TerrainData)::.*", "1", "suposto", "API de cena sem plataforma; física PhysX 2 → 5 fica na C34")
regra(r"(GUI|GUILayout|GUISkin|GUIStyle|GUIStyleState|GUIUtility|Event|GUI/WindowFunction)::.*", "1", "suposto",
      "IMGUI sem plataforma; texto e estilos ficam nas auditorias J e C05/C07")
regra(r"AssetBundle::Contains", "1", "suposto", "bundles convertidos com os mesmos nomes de asset")
regra(r"System\.Runtime\.InteropServices\.Marshal::(PtrToStructure|SizeOf)", "1", "medido",
      "R07: PtrToStructure 566 de 566 structs no IL2CPP (cookie no trocas.py)")
regra(r"System\.Runtime\.InteropServices\.Marshal::StructureToPtr", "1", "misto",
      "R07/C30: provado só nos pacotes do M1; as 566 structs na ida não foram medidas")
regra(r"System\.Runtime\.InteropServices\.Marshal::.*", "1", "suposto", "cópia de memória sem layout (Copy, AllocHGlobal, strings ANSI)")
regra(r"System\.Text\.Encoding::get_Default", "1", "medido", "R09: sem efeito (IP em dígitos e exportação em ASCII)")
regra(r"System\.Text\.Encoding::.*", "1", "suposto", "ASCII, Unicode, GetBytes e GetString não dependem da plataforma")
regra(r"System\.(IO\.(File|Directory|FileStream|Path)|Data\..*|MySql\..*)::.*|MySql\..*", "1", "leitura",
      "só no editor ou em ferramenta: AssetLoader.cs:1626 dentro de Application.isEditor; XDT, XDB e BuildOptions sem chamador no jogo (R09)")
regra(r"System\.IO\..*", "1", "suposto", "leitura de memória (BinaryReader, MemoryStream), sem disco")
regra(r"System\.Threading\.Monitor::.*", "1", "suposto", "lock numa thread só: sem disputa")
regra(r"System\.Diagnostics\.Debug::Assert", "1", "suposto", "compilado fora (sem DEBUG) no build do Unity 6; sem efeito visível")
regra(r"System\.Console::.*", "1", "suposto", "vai para o console do navegador")
regra(r"System\.DateTime::get_UtcNow", "1", "suposto", "UTC não depende de fuso")


def classifica(chave):
    for rx, info in R:
        if rx.fullmatch(chave):
            return info
    return dict(grupo="0", ev="—", nota="sem regra")


def aproximacoes():
    """Nomes que a Compat25 marca como APROXIMAÇÃO (método ou classe declarado logo depois do comentário)."""
    texto = open(os.path.join(COMPAT, "Compat25.cs"), encoding="utf-8").read().split("\n")
    nomes = set()
    for i, l in enumerate(texto):
        if "APROXIMAÇÃO:" in l:
            for prox in texto[i + 1:i + 6]:
                m = re.search(r"(?:class|static\s+\w+(?:<[^>]+>)?|void)\s+(\w+)\s*[({]?", prox)
                if m and "//" not in prox.split(m.group(0))[0]:
                    nomes.add(m.group(1))
                    break
    return nomes


MOTOR_DIR = os.path.join(RAIZ, "derived/auditoria-e1/motor-webgl")
MOTOR_GER = "/Applications/Unity/Hub/Editor/6000.3.28f1/PlaybackEngines/WebGLSupport/Managed"
MOTOR_TIPOS = [("CoreModule", t) for t in ("Application", "Screen", "SystemInfo", "QualitySettings", "RenderTexture", "GL", "Shader",
                                           "PlayerPrefs", "Time", "Cursor", "Random", "Resources", "Graphics", "GameObject")] + \
              [("UnityWebRequestWWWModule", "WWW"), ("InputLegacyModule", "Input"), ("AudioModule", "AudioSource")]


def gera_motor():
    """Fonte MOTOR: decompila os tipos do UnityEngine do WebGL do Unity 6 citados nas regras (só se faltar)."""
    os.makedirs(MOTOR_DIR, exist_ok=True)
    env = dict(os.environ)
    env.setdefault("DOTNET_ROOT", "/opt/homebrew/opt/dotnet/libexec")
    env["PATH"] = env.get("PATH", "") + ":" + os.path.expanduser("~/.dotnet/tools")
    for mod, t in MOTOR_TIPOS:
        destino = os.path.join(MOTOR_DIR, f"UnityEngine.{t}.cs")
        if os.path.exists(destino) and os.path.getsize(destino) > 0:
            continue
        with open(destino, "w", encoding="utf-8") as f:
            subprocess.run(["ilspycmd", "-r", MOTOR_GER, "-t", "UnityEngine." + t, os.path.join(MOTOR_GER, f"UnityEngine.{mod}.dll")],
                           stdout=f, check=True, env=env)


def shaders_pedidos():
    """Nomes que o jogo pede ao Shader.Find (literais e listas do cnOption) contra o Always Included do projeto."""
    gs = open(os.path.join(RAIZ, "client/ProjectSettings/GraphicsSettings.asset"), encoding="utf-8").read()
    bloco = gs.split("m_AlwaysIncludedShaders:")[1].split("m_PreloadedShaders")[0]
    guids = set(re.findall(r"guid: ([0-9a-f]{32}), type: 3", bloco))
    incluidos = set()
    for meta in glob.glob(os.path.join(RAIZ, "client/Assets/**/*.shader.meta"), recursive=True):
        g = re.search(r"guid: (\w+)", open(meta, encoding="utf-8").read())
        if g and g.group(1) in guids:
            n = re.search(r'Shader\s+"([^"]+)"', open(meta[:-5], encoding="utf-8", errors="replace").read())
            if n:
                incluidos.add(n.group(1))
    pedidos = set()
    for p_ in PASTAS:
        for a in glob.glob(os.path.join(RAIZ, p_, "**", "*.cs"), recursive=True):
            if f"{os.sep}Compat{os.sep}" in a:
                continue
            pedidos |= set(re.findall(r'Shader\.Find\("([^"]+)"\)', open(a, encoding="utf-8", errors="replace").read()))
    cn = open(os.path.join(RAIZ, "client/Assets/Plugins/FusionFall/cnOption.cs"), encoding="utf-8").read()
    for m in re.finditer(r"static string\[\] \w+Shaders = new string\[\d+\]\s*\{(.*?)\};", cn, re.S):
        pedidos |= set(re.findall(r'"([^"]+)"', m.group(1)))
    return sorted(pedidos), sorted(pedidos - incluidos)


def classes_compat():
    nomes = set()
    for a in glob.glob(os.path.join(COMPAT, "*.cs")):
        nomes |= set(re.findall(r"^public (?:sealed )?class (\w+)\s*(?::\s*(?:MonoBehaviour|ScriptableObject|IDisposable))?\s*$",
                                open(a, encoding="utf-8").read(), re.M))
    return sorted(nomes)


def conta_marca(arquivos, rx):
    r = re.compile(rx)
    return sum(len(r.findall(l)) for ls in arquivos.values() for l in ls)


def enums(arquivos):
    c = collections.Counter()
    for ls in arquivos.values():
        for l in ls:
            for m in re.finditer(r"\bRuntimePlatform\.(\w+)", l):
                c[m.group(1)] += 1
    return c


def arquivos_de(linhas, n=4):
    c = collections.Counter(x.split(":")[0].split("/")[-1] for x in linhas)
    return ", ".join(f"{a} ({k})" for a, k in c.most_common(n)) + (f" +{len(c) - n}" if len(c) > n else "")


def main():
    saida = SAIDA
    if "--saida" in sys.argv:
        saida = sys.argv[sys.argv.index("--saida") + 1]
    gera_il()
    usos, zeros = le_il()
    arquivos, por_classe = le_client()
    localiza(usos, arquivos, por_classe)
    if "--ausentes" in sys.argv:
        for k in sorted(usos):
            if not usos[k]["linhas"] and not k.split("::")[1].startswith("op_"):
                print(f"{usos[k]['usos']:4d} {k}  {dict(usos[k]['classes'])}")
        return
    gera_motor()
    for m_, ls in mensagens(arquivos).items():
        usos["Mensagem::" + m_] = {"usos": len(ls), "instancia": False, "classes": collections.Counter(), "linhas": ls,
                                   "mensagem": True}
    aprox = aproximacoes()
    falhas = []
    usadas = {info.get("aprox") for _, info in R if info.get("aprox")}
    for n in sorted(aprox - usadas):
        falhas.append(f"Compat25 marca {n} como APROXIMAÇÃO e nenhuma regra do grupo 3 aponta para ele")
    for k, u in usos.items():
        u.update(classifica(k))
        if u["grupo"] == "3" and u.get("aprox") not in aprox:
            falhas.append(f"{k}: grupo 3 sem marca APROXIMAÇÃO em {u.get('aprox')}")
        # membro do original que sumiu do client precisa de explicação (troca, indexador, operador)
        semtexto = k.split("::")[1] in ("get_Item", "set_Item", "Finalize", ".cctor") or k.split("::")[1].startswith("op_")
        if not u["linhas"] and not semtexto and not u.get("implicito") and u["grupo"] not in ("2", "3", "3s"):
            falhas.append(f"{k}: ausente no client e sem troca registrada")
        if u.get("troca") and u["troca"][1]:
            u["marcas"] = conta_marca(arquivos, u["troca"][1])

    os.makedirs(saida, exist_ok=True)
    ordem = ["4", "3", "3s", "2", "1", "0"]
    nomes = {"1": "igual", "2": "trocado", "3": "aproximado (marca APROXIMAÇÃO)", "3s": "stub ou aproximação sem marca",
             "4": "diferente no WebGL, não tratado", "0": "sem análise"}
    tab = collections.OrderedDict((g, [0, 0, 0, 0]) for g in ordem)  # membros, usos, unity, system
    for k, u in usos.items():
        t = tab[u["grupo"]]
        t[0] += 1
        t[1] += u["usos"]
        t[2 if not k.startswith(("System", "MySql")) else 3] += 1

    with open(os.path.join(saida, "inventario.tsv"), "w", encoding="utf-8") as f:
        f.write("membro\tgrupo\tev\tusos_il\tlinhas_client\tclasses_il\tnota\tlinhas\n")
        for k in sorted(usos, key=lambda k: (ordem.index(usos[k]["grupo"]), k)):
            u = usos[k]
            f.write("\t".join([k, u["grupo"], u["ev"], str(u["usos"]), str(len(u["linhas"])),
                               ",".join(sorted(u["classes"])), u["nota"], " ".join(u["linhas"][:100]) + (f" +{len(u['linhas']) - 100}" if len(u["linhas"]) > 100 else "")]) + "\n")

    L = []
    w = L.append
    w("# Auditoria E1 — inventário de API (Unity 2.5 web player → Unity 6 WebGL)\n")
    w("Gerado por `python3 -I tools/auditoria/e1_api.py`. Não edite à mão: rode o script de novo.\n")
    w("## Método\n")
    w("- **Lista completa:** o IL dos 3 assemblies originais (`derived/beta-20100104/main`), desmontado pelo `ilspycmd -il` "
      "(cache em `derived/auditoria-e1/il`). Cada instrução que referencia `UnityEngine.*` ou um `System.*` sensível conta um uso.")
    w("- **Usos** = instruções no IL original. **Linhas** = ocorrências no `client/` atual, nos arquivos das classes que usam o membro "
      "(busca por texto; `Compat/` e `Rede/` ficam fora).")
    w("- **Reconciliação:** membro do original sem texto no `client/` precisa de troca registrada; o script falha se não tiver. "
      "Cada troca com marca é contada no `client/` e comparada com os usos do IL.")
    w("- **ev:** `medido` = valor ou código lido no build, no motor do Unity 6 ou numa rodada; `leitura` = lido no código do projeto; "
      "`suposto` = sem conferência. Nenhum comportamento do web player 2.5 foi conferido em binário (não há UnityEngine 2.5 no projeto).")
    w("- **Fontes:** FJS = `derived/webgl-ptr/Build/webgl-ptr.framework.js`; MOTOR = DLLs gerenciadas do WebGL do Unity 6000.3.28f1 "
      "(`PlaybackEngines/WebGLSupport/Managed`), decompiladas em `derived/auditoria-e1/motor-webgl`; PAG = `derived/webgl-ptr/index.html`.")
    import hashlib, datetime
    hs = {n: hashlib.md5(open(os.path.join(RAIZ, n), "rb").read()).hexdigest()[:12]
          for n in ("derived/webgl-ptr/Build/webgl-ptr.framework.js", "derived/webgl-ptr/index.html")}
    w(f"- **Versão lida (o build muda depois do patch de qualidade):** FJS md5 {hs['derived/webgl-ptr/Build/webgl-ptr.framework.js']}, "
      f"PAG md5 {hs['derived/webgl-ptr/index.html']}; relatório de {datetime.date.today().isoformat()}. Os fatos FJS, PAG e MOTOR "
      "são texto fixo nas regras do script: confira de novo se esses arquivos mudarem.\n")
    w("## Contagem por grupo\n")
    w("| Grupo | Significado | Membros | Usos no IL | Unity | .NET |")
    w("|---|---|---:|---:|---:|---:|")
    for g, t in tab.items():
        w(f"| {g} | {nomes[g]} | {t[0]} | {t[1]} | {t[2]} | {t[3]} |")
    w(f"| — | total | {sum(t[0] for t in tab.values())} | {sum(t[1] for t in tab.values())} | "
      f"{sum(t[2] for t in tab.values())} | {sum(t[3] for t in tab.values())} |\n")
    nm = sum(1 for k in usos if "::(tipo)" not in k and not usos[k].get("mensagem"))
    nt = sum(1 for k in usos if "::(tipo)" in k)
    nmsg = sum(1 for k in usos if usos[k].get("mensagem"))
    w(f"Total = {nm} membros do IL + {nt} tipos citados sem membro (`Tipo::(tipo)`) + {nmsg} mensagens do motor (`Mensagem::Nome`, "
      "'usos' = definições).\n")
    w(f"Reconciliação: {'OK por texto (todo membro ausente no client tem troca registrada); homônimos de membro de instância não conferidos' if not falhas else str(len(falhas)) + ' falha(s)'}. "
      "Os zeros declarados e a lista valem para o IL original; API acrescentada pelo porte (Compat, Rede) fica fora.")
    for x in falhas:
        w(f"- FALHA: {x}")
    w("")
    w("### Grau de prova por grupo (membros)\n")
    evs = sorted({u["ev"] for u in usos.values()})
    w("| Grupo | " + " | ".join(evs) + " |")
    w("|---|" + "---:|" * len(evs))
    for g in ordem:
        c = collections.Counter(u["ev"] for u in usos.values() if u["grupo"] == g)
        if c:
            w(f"| {g} | " + " | ".join(str(c.get(e, 0)) for e in evs) + " |")
    w("")
    w("misto = parte medida (código do motor ou build), parte suposta (efeito no jogo ou comportamento do 2.5).\n")
    w("Leitura: o grupo 1 é, na maior parte, **suposto**. Ele diz 'sem diferença conhecida pela plataforma', não 'provado igual'.\n")
    w("## Grupo 4 — diferente no WebGL e não tratado\n")
    w("| Membro | Usos | Arquivos | Grav. | ev | Efeito provável | Fonte | Correção proposta (sem mudar a lógica original) | Decisão ou patch existente |")
    w("|---|---:|---|---|---|---|---|---|---|")
    sevord = {"alta": 0, "média": 1, "baixa": 2}
    g4 = collections.OrderedDict()
    for k, u in usos.items():
        if u["grupo"] == "4":
            g4.setdefault(u["efeito"], []).append(k)
    for ef, ks in sorted(g4.items(), key=lambda kv: (sevord[usos[kv[1][0]]["sev"]], -sum(usos[k]["usos"] for k in kv[1]))):
        u = usos[ks[0]]
        lin = sum((usos[k]["linhas"] for k in ks), [])
        membros = "<br>".join(f"`{k}`" for k in sorted(ks))
        w(f"| {membros} | {sum(usos[k]['usos'] for k in ks)} | {arquivos_de(lin)} | {u['sev']} | {u['ev']} | {u['nota']}: {ef} | "
          f"{u['fonte']} | {u['correcao']} | {u['decisao']} |")
    w("")
    for g in ("3", "3s", "2"):
        w(f"## Grupo {g} — {nomes[g]}\n")
        w("| Membro | Usos IL | Linhas client | Marcas da troca no client | ev | Nota |")
        w("|---|---:|---:|---|---|---|")
        for k in sorted(k for k in usos if usos[k]["grupo"] == g):
            u = usos[k]
            marca = ""
            if u.get("troca") and u["troca"][1]:
                marca = f"{u['marcas']} (`{u['troca'][1]}`)"
            w(f"| `{k}` | {u['usos']} | {len(u['linhas'])} | {marca} | {u['ev']} | {u['nota']} |")
        w("")
    w("### Conferência das trocas por contagem (soma dos usos no IL contra as marcas no client)\n")
    w("| Marca no client | Mecanismo | Membros | Usos no IL | Marcas | Resultado |")
    w("|---|---|---|---:|---:|---|")
    por_marca = collections.OrderedDict()
    for k in sorted(usos):
        t = usos[k].get("troca")
        if t and t[1]:
            por_marca.setdefault((t[1], t[0]), []).append(k)
    for (rx, mec), ks in por_marca.items():
        il = sum(usos[k]["usos"] for k in ks)
        mc = usos[ks[0]]["marcas"]
        res = "igual" if il == mc else ("parcial: " + str(il - mc) + " uso(s) sem esta marca" if mc < il else "mais marcas que usos (o mesmo texto já existia no original)")
        w(f"| `{rx}` | {mec.split(' (')[0]} | {', '.join(ks)} | {il} | {mc} | {res} |")
    w("")
    w("### Grupo 2 por mecanismo\n")
    w("| Mecanismo | Membros | Usos no IL |")
    w("|---|---:|---:|")
    mecs = collections.Counter()
    mecu = collections.Counter()
    for k, u in usos.items():
        if u["grupo"] == "2":
            mec = u["nota"].split(":")[0].split(" (")[0]
            mecs[mec] += 1
            mecu[mec] += u["usos"]
    for mec, n in mecs.most_common():
        w(f"| {mec} | {n} | {mecu[mec]} |")
    w("")
    w("## Conferências extras\n")
    w("**Mensagens do motor** (métodos que o jogo define e o motor chama; o IL não as mostra como chamada). Entram no inventário como "
      "`Mensagem::Nome`, com 'usos' = número de definições: "
      + ", ".join(f"{k.split('::')[1]} {usos[k]['usos']} (grupo {usos[k]['grupo']})" for k in sorted(usos) if usos[k].get("mensagem")) + ".\n")
    ped, falta = shaders_pedidos()
    w(f"**Shader.Find (medido):** {len(ped)} nomes pedidos (literais e as 4 listas do cnOption) contra o Always Included de "
      f"`GraphicsSettings.asset`. Fora do Always Included: {', '.join('`' + x + '`' for x in falta) or 'nenhum'}.\n")
    cc = classes_compat()
    tipos_inv = {k.split("::")[0] for k in usos}
    w("**Classes da Compat no inventário:** " + ", ".join(f"`{c}` ({'no IL' if c in tipos_inv else 'sem referência no IL'})" for c in cc)
      + ". Sem referência no IL: ParticleAnimator existe para os componentes salvos nas cenas e bundles; FontesBitmap monta as fontes; "
      "PedidoDeAsset é o destino da troca de AssetBundleRequest.\n")
    laco = conta_marca(arquivos, r"while\s*\(\s*!?[^)]*\.(?:isDone|isDownloading)\b")
    w(f"**Laços de espera (R12):** {laco} laço `while` sobre `isDone`/`isDownloading` no client (busca por texto). As esperas do código "
      "decompilado são corrotinas (máquina de estados com `yield`), que não travam o WebGL.\n")
    w("**Zeros declarados (medido no IL):** " + ", ".join(f"`{z.replace(chr(92) + 'b', '').replace(chr(92), '')}` {zeros.get(z, 0)}" for z in ZEROS) + ".\n")
    w("## Constantes de enum (o IL guarda o número; lidas no client)\n")
    for n, c in sorted(enums(arquivos).items()):
        w(f"- `RuntimePlatform.{n}`: {c}" + (" — troca WebPlayer → WebGLPlayer (trocas.py)" if n == "WebGLPlayer" else
                                            " — falso no navegador, como no web player"))
    w("")
    w("## Fora do inventário (comportamento sem membro próprio)\n")
    w("- **Aba em segundo plano (suposto):** o laço do WebGL roda no `requestAnimationFrame` (FJS: 0 tratadores de `visibilitychange`). "
      "Com a aba oculta o jogo para; os pacotes ficam no buffer do WebSocket e o servidor pode derrubar a sessão. "
      "O web player continuava rodando (suposto). Medir: deixar a aba oculta 2 min e voltar.")
    w("- **Ritmo de quadros (suposto):** sem `targetFrameRate`, o WebGL segue a taxa do monitor (60 ou 120 Hz). Afeta só o que depende de quadro, "
      "não de `Time.deltaTime`.")
    w("")
    w("## Grupo 0 — sem análise\n")
    g0 = sorted(k for k in usos if usos[k]["grupo"] == "0")
    w(", ".join(f"`{k}`" for k in g0) if g0 else "Nenhum membro: todos têm regra.")
    w("")
    w("Inventário completo, com todas as linhas: `inventario.tsv` (mesma pasta).")
    open(os.path.join(saida, "resultados.md"), "w", encoding="utf-8").write("\n".join(L) + "\n")
    print("\n".join(f"grupo {g}: {t[0]} membros, {t[1]} usos" for g, t in tab.items()))
    if falhas:
        print("\n".join(falhas))
        sys.exit(f"{len(falhas)} falha(s) de reconciliação")


if __name__ == "__main__":
    main()
