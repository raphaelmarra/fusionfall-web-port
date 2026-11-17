"""Varredura de riscos de execução do porte Unity 2.5 (Mono antigo) → Unity 6 WebGL (IL2CPP).
Cada regra vem de uma fonte registrada em docs/RISCOS-DO-PORTE.md. A varredura só lê o código
do cliente e conta ocorrências; quem decide a correção é o estudo de cada item.
Uso: python3 -I tools/varredura/riscos.py [--json saida.json]"""
import json
import os
import re
import sys

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PASTAS = ["client/Assets/Scripts/FusionFall", "client/Assets/Plugins/FusionFall"]

# (id, risco, nome, regex). Fonte e correção de cada id estão em docs/RISCOS-DO-PORTE.md.
REGRAS = [
    ("R01", "alto", "Thread, ThreadPool e chamadas Begin*/assíncronas",
     r"new\s+Thread\s*\(|ThreadPool\.|\.Begin(Receive|Send|Connect|Accept|Read|Write|GetResponse|GetRequestStream|Invoke)\s*\(|AsyncCallback|Task\.(Run|Delay|Factory)|Parallel\.(For|ForEach|Invoke)"),
    ("R02", "alto", "Timers do .NET", r"System\.Threading\.Timer|new\s+Timer\s*\(|System\.Timers|CancelAfter\s*\("),
    ("R03", "alto", "Espera bloqueante (Sleep, Join, WaitOne, Monitor)",
     r"Thread\.(Sleep|SpinWait)|\.Join\s*\(\s*\)|\.WaitOne\s*\(|Monitor\.(Wait|Enter)"),
    ("R03b", "alto", "Laço de espera por isDone/Connected", r"while\s*\(\s*!?\s*[\w.]+\.(isDone|IsCompleted|Connected|Available)\b"),
    ("R04", "alto", "Rede do .NET (socket, HTTP de classe .NET)",
     r"\b(TcpClient|UdpClient|NetworkStream|HttpWebRequest|WebClient|HttpClient|Dns|Ping|ClientWebSocket)\b|WebRequest\.Create|new\s+Socket\s*\("),
    ("R06a", "alto", "Texto decodificado de buffer fixo (pode levar \\0 no fim)",
     r"Encoding\.\w+\.GetString\s*\(|encoding\.GetString\s*\(|Marshal\.PtrToString(Ansi|Uni|Auto)\s*\("),
    ("R06b", "médio", "Consumidor sensível a \\0 (Parse, Uri, Path)",
     r"IPAddress\.Parse|new\s+Uri\s*\(|Path\.(Combine|GetFileName|GetExtension)"),
    ("R07", "alto", "Marshal de layout (SizeOf, OffsetOf, Pack, FieldOffset)",
     r"Marshal\.(SizeOf|OffsetOf)|Pack\s*=|LayoutKind\.Explicit|FieldOffset"),
    ("R08", "alto", "ByValTStr e CharSet de struct", r"ByValTStr|CharSet\s*=\s*CharSet\.(Ansi|Auto|None)"),
    ("R09", "alto", "Encoding.Default e code pages", r"Encoding\.Default|Encoding\.GetEncoding\s*\(|\bCodePage\b|Encoding\.(UTF7|ASCII)"),
    ("R10", "alto", "catch que engole exceção (NullReference pode derrubar no WebGL)",
     r"catch\s*(\(\s*(System\.)?(Exception|NullReferenceException|IndexOutOfRangeException|ArgumentOutOfRangeException)\b[^)]*\))?\s*\{"),
    ("R11", "alto", "API Caching do Unity", r"\bCaching\.|LoadFromCacheOrDownload|CleanCache"),
    ("R12", "alto", "Download HTTP (WWW, URL absoluta, espera por isDone)", r"new\s+WWW\s*\(|WWWForm|\"https?://|\.isDone\b"),
    ("R13", "alto", "APIs do Web Player e desvio por plataforma",
     r"Application\.(ExternalCall|ExternalEval|srcValue|isWebPlayer|absoluteURL|OpenURL|Quit)|RuntimePlatform\.(WindowsWebPlayer|OSXWebPlayer)|Security\.PrefetchSocketPolicy"),
    ("R14", "médio", "Cultura: Parse e formatação de número e data",
     r"\b(float|double|decimal|Single|Double|Decimal|DateTime)\.(Try)?Parse\s*\(|Convert\.To(Single|Double|Decimal|DateTime)\s*\(|[Ss]tring\.Format\s*\(|\.ToString\s*\(\s*\"[^\"]*\"\s*\)"),
    ("R15", "médio", "Reflexão e chamada por nome em texto",
     r"Type\.GetType\s*\(|Activator\.CreateInstance|\.Get(Method|Field|Property)\s*\(|SendMessage(Upwards)?\s*\(|BroadcastMessage\s*\(|\bInvoke(Repeating)?\s*\(\s*\"|StartCoroutine\s*\(\s*\"|AddComponent\s*\(\s*\"|MakeGeneric(Type|Method)"),
    ("R16", "médio", "GC explícito e concatenação em laço", r"GC\.Collect"),
    ("R17", "médio", "System.IO (arquivo em memória no WebGL)",
     r"\b(File|Directory|FileInfo|DirectoryInfo|FileStream|StreamReader|StreamWriter|DriveInfo)\.|Application\.(dataPath|persistentDataPath|temporaryCachePath)"),
    ("R18", "médio", "Ordem de Hashtable/Dictionary e GetHashCode", r"\bHashtable\b|\.GetHashCode\s*\(\s*\)"),
    ("R19", "médio", "Comparação de texto sensível à cultura", r"\.(StartsWith|EndsWith|IndexOf|LastIndexOf)\s*\(\s*\"|[Ss]tring\.Compare\s*\("),
    # O terceiro argumento vem posicional (", true)") ou nomeado (", fDeleteOld: true)"), como em csSocketData.cs.
    ("R20", "médio", "StructureToPtr com fDeleteOld verdadeiro", r"StructureToPtr\s*\([^;]*,\s*(fDeleteOld\s*:\s*)?true\s*\)"),
    ("R21", "médio", "Sincronização (lock, Mutex)", r"new\s+(Mutex|Semaphore|EventWaitHandle)\s*\(|\block\s*\("),
    ("R22", "baixo", "DateTime local e fuso", r"DateTime\.(Now|Today)|\.ToLocalTime\s*\(|TimeZone(Info)?\."),
    ("R25", "baixo", "Random com semente", r"new\s+(System\.)?Random\s*\(\s*[^)\s]|Random\.seed"),
    ("R27", "baixo", "Emit, dynamic e serializadores por reflexão", r"System\.Reflection\.Emit|XmlSerializer|BinaryFormatter|\bdynamic\b"),
    ("R29", "baixo", "DllImport e plugin nativo", r"DllImport\s*\("),
    # Mudanças de comportamento do motor Unity 2.5 → 6 (pesquisa de guias de upgrade, 2026-11-17)
    ("U05", "alto", "Partículas legadas no código", r"ParticleEmitter|ParticleAnimator|ParticleRenderer|particleEmitter|EllipsoidParticleEmitter"),
    ("U06", "alto", "GUIText, GUITexture e GUILayer", r"\bGUIText\b|\bGUITexture\b|\bGUILayer\b|guiText\b|guiTexture\b"),
    ("U07", "alto", "Ativação: active, SetActiveRecursively", r"\.active\b|SetActiveRecursively"),
    ("U12", "alto", "Callbacks de colisão e trigger", r"void\s+On(Trigger|Collision)(Enter|Stay|Exit)\s*\("),
    ("U13", "alto", "Áudio atribuído em execução (som 3D vira spatialBlend)", r"\.clip\s*=|PlayOneShot|PlayClipAtPoint|AddComponent<AudioSource>|AddComponent\(typeof\(AudioSource\)\)"),
    ("U14", "alto", "Animação legada criada em código", r"new\s+AnimationClip|\.AddClip\s*\("),
    ("U16", "médio", "Instantiate (clone inativo não roda Awake)", r"Instantiate\s*\("),
    ("U17", "médio", "Carga de cena por LoadLevel", r"Application\.(LoadLevel|LoadLevelAdditive|LoadLevelAsync|loadedLevel|loadedLevelName)|LoadLevelAdditiveAsynchronous"),
    ("U18", "médio", "OnLevelWasLoaded", r"void\s+OnLevelWasLoaded"),
    ("U19", "médio", "GetComponentsInChildren (pode achar mais)", r"GetComponents?InChildren"),
    ("U23", "médio", "Consultas físicas (Raycast, SphereCast)", r"Physics\.(Raycast|RaycastAll|SphereCast|CapsuleCast|Linecast|CheckSphere|OverlapSphere)"),
    ("U25", "médio", "Leitura de malha em execução", r"\.(vertices|triangles|uv|colors|normals)\b"),
    ("U31", "médio", "Filtros e efeitos de áudio", r"Audio(LowPass|HighPass|Echo|Reverb|Distortion|Chorus)Filter|AudioReverbZone|OnAudioFilterRead|\.GetData\s*\("),
    ("U32", "baixo", "Cursor, Esc e resolução", r"Screen\.(lockCursor|showCursor|fullScreen|SetResolution)|KeyCode\.Escape"),
    ("U33", "baixo", "Teclas por letra (layout físico)", r"Input\.GetKey(Down|Up)?\s*\(\s*(KeyCode\.[A-Z]\b|\"[a-z]\")"),
    ("U34", "baixo", "Fontes do sistema", r"CreateDynamicFontFromOSFont|GetBuiltinResource<Font>|fontNames"),
    ("U36", "baixo", "PlayerPrefs (limite de 1 MB no Web)", r"PlayerPrefs\.Set"),
    ("U38", "baixo", "OnRenderImage, GetHashCode, Directory.GetFiles", r"void\s+OnRenderImage|Directory\.GetFiles"),
    ("P01", "alto", "Leitura de PC_AROUND com deslocamento suspeito (lição do OpenFusion-Pocket)", r"\*\s*232\s*\+\s*232"),
]


def varre():
    arquivos = []
    for p in PASTAS:
        for raiz, _, nomes in os.walk(os.path.join(RAIZ, p)):
            if "/Compat" in raiz:
                continue
            arquivos += [os.path.join(raiz, n) for n in nomes if n.endswith(".cs")]
    textos = {f: open(f, encoding="utf-8", errors="ignore").read().split("\n") for f in arquivos}
    saida = []
    for rid, risco, nome, rx in REGRAS:
        r = re.compile(rx)
        ocorr = []
        for f, linhas in textos.items():
            for i, l in enumerate(linhas, 1):
                if r.search(l):
                    ocorr.append((os.path.relpath(f, RAIZ), i, l.strip()[:160]))
        por_arq = {}
        for f, _, _ in ocorr:
            por_arq[f] = por_arq.get(f, 0) + 1
        saida.append({"id": rid, "risco": risco, "nome": nome, "total": len(ocorr), "arquivos": len(por_arq),
                      "principais": sorted(por_arq.items(), key=lambda x: -x[1])[:5], "exemplos": ocorr[:5]})
    return saida, len(arquivos)


if __name__ == "__main__":
    res, n = varre()
    print(f"{n} arquivos .cs varridos (sem Compat)")
    for r in res:
        top = ", ".join(f"{os.path.basename(a)}:{c}" for a, c in r["principais"][:3])
        print(f"{r['id']:5s} {r['risco']:5s} {r['total']:5d} ocorr. em {r['arquivos']:3d} arq.  {r['nome']}" + (f"  [{top}]" if top else ""))
    if "--json" in sys.argv:
        json.dump(res, open(sys.argv[sys.argv.index("--json") + 1], "w"), ensure_ascii=False, indent=1)
