#!/usr/bin/env python3
"""Auditoria F1 (docs/AUDITORIA.md, seção 4): plugins JS e passagem de memória C# <-> JS.

Só leitura. Lê client/Assets, a saída compilada do build e a página; escreve só o relatório.
Uso: python3 tools/auditoria/f1_plugins.py [--build webgl-ptr] [--saida tests/bench/2026-11-19-auditoria-f1/resultados.md]

Regra de "protegido" (um ponteiro do wasm chega ao JS como int32 com sinal):
  protegido   -> `p>>>=0` antes do uso, a expressão inteira termina em `>>>N` (ex.: `p+n>>>0`, `p>>>2`),
                 a ocorrência é seguida de `>>>`, ou o uso fica dentro do ramo `if(HEAPU8.length<=2147483648)`
                 (nesse ramo nenhum endereço passa de 2^31), ou o ponteiro vai a um auxiliar que se protege.
  desprotegido-> o identificador entra cru (ou com `>>N` com sinal) num destino de memória.
Destinos: HEAPxx[...], .slice/.subarray/.set/.fill/.copyWithin num heap, new XxxArray(buffer, off),
          e argumentos depois de um HEAP* numa chamada (WebGL: bufferData(alvo, HEAPU8, uso, off, tam)).
Limite: não segue alias (`var q=p+4`); um local que vem de HEAP32[...] aparece como "local".
"""
import argparse
import os
import re
import sys
from collections import Counter, defaultdict

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ASSETS = os.path.join(RAIZ, "client", "Assets")
GUARDA = "if(HEAPU8.length<=2147483648)"
AUXILIARES = ["UTF8ToString", "UTF8ArrayToString", "stringToUTF8", "stringToUTF8Array",
              "lengthBytesUTF8", "stringToNewUTF8", "getValue", "setValue"]
METODOS = {"slice": (0, 1), "subarray": (0, 1), "set": (1,), "fill": (1, 2), "copyWithin": (0, 1, 2)}
RE_HEAP = re.compile(r"\bHEAP(?:U8|8|U16|16|U32|32|F32|F64|64|U64)\b")


# ---------------------------------------------------------------- leitura de JS
def fim_do_bloco(txt, i):
    """i aponta para '{', '(' ou '['. Devolve o índice do fechamento. Salta strings, comentários e regex."""
    par = {"{": "}", "(": ")", "[": "]"}
    pilha = [par[txt[i]]]
    j = i + 1
    n = len(txt)
    ultimo = txt[i]
    while j < n and pilha:
        c = txt[j]
        if c in "\"'`":
            k = j + 1
            while k < n and txt[k] != c:
                k += 2 if txt[k] == "\\" else 1
            j = k + 1
            ultimo = "a"
            continue
        if c == "/" and j + 1 < n and txt[j + 1] == "/":
            j = txt.find("\n", j)
            j = n if j < 0 else j
            continue
        if c == "/" and j + 1 < n and txt[j + 1] == "*":
            j = txt.find("*/", j + 2) + 2
            continue
        if c == "/" and ultimo in "(,=:[!&|?{};+-*%<>~^":
            k = j + 1
            classe = False
            while k < n and (txt[k] != "/" or classe):
                if txt[k] == "\\":
                    k += 1
                elif txt[k] == "[":
                    classe = True
                elif txt[k] == "]":
                    classe = False
                elif txt[k] == "\n":
                    break
                k += 1
            j = k + 1
            ultimo = "a"
            continue
        if c in par:
            pilha.append(par[c])
        elif pilha and c == pilha[-1]:
            pilha.pop()
            if not pilha:
                return j
        if not c.isspace():
            ultimo = c
        j += 1
    return j


def divide_args(s):
    args, prof, ini, i = [], 0, 0, 0
    while i < len(s):
        c = s[i]
        if c in "\"'`":
            k = i + 1
            while k < len(s) and s[k] != c:
                k += 2 if s[k] == "\\" else 1
            i = k + 1
            continue
        if c in "([{":
            prof += 1
        elif c in ")]}":
            prof -= 1
        elif c == "," and prof == 0:
            args.append((ini, s[ini:i]))
            ini = i + 1
        i += 1
    args.append((ini, s[ini:]))
    return args


def funcoes_compiladas(txt):
    """{nome: (params, corpo, inicio_corpo)} para cada `function nome(...){...}` do framework."""
    out = {}
    for m in re.finditer(r"function ([A-Za-z_$][\w$]*)\(([^)]*)\)\s*\{", txt):
        a = m.end() - 1
        b = fim_do_bloco(txt, a)
        out.setdefault(m.group(1), ([p.strip() for p in m.group(2).split(",") if p.strip()], txt[a + 1:b], a + 1))
    return out


def funcoes_jslib(txt):
    out = {}
    for m in re.finditer(r"^\s*([A-Za-z_$][\w$]*)\s*:\s*function\s*\(([^)]*)\)\s*\{", txt, re.M):
        a = m.end() - 1
        b = fim_do_bloco(txt, a)
        out[m.group(1)] = ([p.strip() for p in m.group(2).split(",") if p.strip()], txt[a + 1:b], a + 1)
    return out


def importacoes_wasm(txt):
    m = re.search(r"var wasmImports=\{", txt)
    if not m:
        return {}
    b = fim_do_bloco(txt, m.end() - 1)
    return dict(re.findall(r'"([\w$]+)":([\w$]+)', txt[m.end():b]))


# ------------------------------------------------------------ análise de ponteiro
def faixas_guardadas(corpo):
    faixas = []
    for m in re.finditer(re.escape(GUARDA), corpo):
        k = m.end()
        while k < len(corpo) and corpo[k].isspace():
            k += 1
        if k < len(corpo) and corpo[k] == "{":
            faixas.append((k, fim_do_bloco(corpo, k)))
    return faixas


def destinos(corpo):
    """Lista (tipo, deslocamento, expressão) de cada lugar onde uma expressão vira endereço do heap."""
    out = []
    for m in RE_HEAP.finditer(corpo):
        k = m.end()
        if k < len(corpo) and corpo[k] == "[":
            f = fim_do_bloco(corpo, k)
            out.append((m.group(0) + "[]", k + 1, corpo[k + 1:f]))
    for m in re.finditer(r"([\w$.]+)\.(slice|subarray|set|fill|copyWithin)\(", corpo):
        rec = m.group(1)
        if not (RE_HEAP.search(rec) or re.search(r"(?i)heap", rec.split(".")[-1])):
            continue
        a = m.end() - 1
        f = fim_do_bloco(corpo, a)
        for idx, (ini, arg) in enumerate(divide_args(corpo[a + 1:f])):
            if idx in METODOS[m.group(2)]:
                out.append((".%s()" % m.group(2), a + 1 + ini, arg))
    for m in re.finditer(r"new (?:Uint8|Int8|Uint16|Int16|Uint32|Int32|Float32|Float64|BigInt64|BigUint64)Array\(", corpo):
        a = m.end() - 1
        f = fim_do_bloco(corpo, a)
        args = divide_args(corpo[a + 1:f])
        if len(args) >= 2 and re.search(r"buffer\b", args[0][1]):
            out.append(("new TypedArray(buffer,off)", a + 1 + args[1][0], args[1][1]))
    for m in re.finditer(r"[\w$.]+\(", corpo):
        a = m.end() - 1
        if m.group(0)[:-1].split(".")[-1] in METODOS or corpo[max(0, m.start() - 9):m.start()] == "function ":
            continue   # método já tratado acima, ou cabeçalho de declaração (não é chamada)
        f = fim_do_bloco(corpo, a)
        args = divide_args(corpo[a + 1:f])
        heap_i = [i for i, (_, s) in enumerate(args) if re.fullmatch(r"\s*(HEAP\w+|heap)\s*", s)]
        if heap_i:
            for ini, arg in args[heap_i[0] + 1:]:
                if re.search(r"[A-Za-z_$]", arg):
                    out.append(("arg após HEAP em %s" % m.group(0)[:-1], a + 1 + ini, arg))
    return out


def protecao_global(corpo, p):
    m = re.search(r"\b%s\s*(?:>>>=\s*0|=\s*%s\s*>>>\s*0)\b" % (re.escape(p), re.escape(p)), corpo)
    return m.start() if m else None


def classifica(corpo, params, so_params=False):
    """Para cada uso de identificador num destino: (tipo, ident, classe, protegido, motivo, expr)."""
    guard = faixas_guardadas(corpo)
    glob = {p: protecao_global(corpo, p) for p in params}
    # locais que nascem sem sinal: lidos de HEAPU32, terminados em >>>N, ou cópia de parâmetro já protegido
    locais_ok = {}
    for m in re.finditer(r"(?:\bvar\s+|[,;{(]\s*)([A-Za-z_$][\w$]*)\s*=(?![=>])\s*([^;,]+)", corpo):
        nome, rhs = m.group(1), m.group(2).strip()
        if nome in params or nome in locais_ok:
            continue
        # cópia de parâmetro protegido só vale para `p` ou `p ± termo` (HEAP32[p>>>2] devolve valor com sinal)
        if rhs.startswith("HEAPU32[") or re.search(r">>>\s*[\w$]+\s*$", rhs) or any(
                re.fullmatch(r"%s(?:\s*[+-]\s*[\w$.]+)?" % re.escape(q), rhs) and glob[q] is not None and glob[q] < m.start()
                for q in params):
            locais_ok[nome] = (m.start(), rhs)
    res = []
    for tipo, pos, expr in destinos(corpo):
        e = expr.strip()
        fim_sem_sinal = re.search(r">>>\s*[\w$]+\s*$", e) is not None
        em_guarda = any(a <= pos <= b for a, b in guard)
        ids = set(re.findall(r"(?<![\w$.])([A-Za-z_$][\w$]*)(?![\w$(.])", e)) - {"HEAPU8", "HEAP8", "HEAP32", "HEAPU32",
                                                                                 "HEAP16", "HEAPU16", "HEAPF32", "HEAPF64",
                                                                                 "undefined", "null", "true", "false"}
        if not ids:
            continue
        # um identificador já sem sinal na expressão torna a soma inteira válida (ptr>>>0 + n < 2^32)
        ancora = None
        for ident in sorted(ids):
            if (ident in params and glob[ident] is not None and glob[ident] < pos) or \
                    (ident in locais_ok and locais_ok[ident][0] < pos) or \
                    re.search(r"(?<![\w$])%s\s*\)?\s*>>>" % re.escape(ident), e):
                ancora = ident
        for ident in sorted(ids):
            eh_param = ident in params
            if so_params and not eh_param:
                continue
            seguido = re.search(r"(?<![\w$])%s\s*\)?\s*>>>" % re.escape(ident), e) is not None
            com_sinal = re.search(r"(?<![\w$])%s\s*>>(?!>)" % re.escape(ident), e) is not None
            if eh_param and glob[ident] is not None and glob[ident] < pos:
                ok, motivo = True, "%s>>>=0 antes" % ident
            elif not eh_param and ident in locais_ok and locais_ok[ident][0] < pos:
                ok, motivo = True, "local sem sinal (= %s)" % locais_ok[ident][1][:30]
            elif fim_sem_sinal:
                ok, motivo = True, "expressão termina em >>>"
            elif seguido:
                ok, motivo = True, "%s seguido de >>>" % ident
            elif ancora:
                ok, motivo = True, "somado a %s, já sem sinal" % ancora
            elif em_guarda:
                ok, motivo = True, "ramo heap<=2GB"
            else:
                ok, motivo = False, ">>N com sinal" if com_sinal else "cru"
            res.append((tipo, ident, "parâmetro" if eh_param else "local", ok, motivo, e))
    return res


def chamadas_auxiliares(corpo, params):
    out = []
    for h in AUXILIARES:
        for m in re.finditer(r"(?<![\w$.])%s\(" % h, corpo):
            f = fim_do_bloco(corpo, m.end() - 1)
            for _, arg in divide_args(corpo[m.end():f]):
                for p in params:
                    if re.search(r"(?<![\w$])%s(?![\w$])" % re.escape(p), arg):
                        out.append((h, p, arg.strip()))
    return out


def auxiliar_se_protege(funcs, nome):
    if nome not in funcs:
        return "não existe no build"
    params, corpo, _ = funcs[nome]
    prot = [p for p in params if protecao_global(corpo[:200], p) is not None]
    if prot:
        return ", ".join(prot)
    deleg = [h for h in AUXILIARES if h != nome and re.search(r"(?<![\w$.])%s\(" % h, corpo)]
    if deleg:
        return "nenhum no corpo; delega a %s" % ", ".join(deleg)
    return "nenhum (não recebe ponteiro: parâmetros %s)" % ", ".join(params)


# Leitura à mão das suspeitas que o script acha no build webgl-ptr. Se o build mudar, reler.
TRIAGEM = """
## 6. Triagem à mão das suspeitas (lido à mão no build `webgl-ptr`)

| função | parâmetro | protegido? | risco | correção | marca |
|---|---|---|---|---|---|
| `zeroMemory` e `writeChunks` (via `mmapAlloc`) | `address`/`ptr` = retorno de `_emscripten_builtin_memalign` | **NÃO** | **nenhum hoje**: com endereço > 2 GB, `HEAPU8.fill(0, neg, …)` zeraria outra região. Mas o único caminho é `FS.mmap` (`MEMFS.mmap`, `stream_ops.mmap` de arquivo preguiçoso), e `wasmImports` não tem `mmap_js` nem `__syscall_mmap2`: o wasm não alcança. Os exports devolvem valor cru (0 ocorrências de `applySignatureConversions`/`makeWrapper`), então o retorno chega com sinal. | nenhuma agora; reavaliar se o build passar a importar mmap | medido |
| `_JS_GetRandomBytes` | `destBuffer` | **NÃO** | médio: `new Uint8Array(HEAPU8.buffer, neg, n)` lança `RangeError`. Falha ruidosa, sem corrupção. Uso típico: aleatório criptográfico do IL2CPP (`Guid.NewGuid`, `RNGCryptoServiceProvider`). | pós-build: `destBuffer>>>0` no construtor | código medido; quem chama suposto |
| `___syscall_sendto` | `message` | **NÃO** | baixo: socket POSIX (importado: `__syscall_sendto`, `__syscall_socket`); o jogo usa o plugin `FFWebSocket`, não socket. | nenhuma agora | código medido; não uso suposto |
| `writeSockaddr` → `zeroMemory(sa, …)` | `sa` | **NÃO** | baixo: só socket POSIX e DNS. | nenhuma agora | código medido; não uso suposto |
| `UTF8ToString`, `stringToUTF8` | `maxBytesToRead`, `outPtr` | sim | falso positivo: delegam a `UTF8ArrayToString` e `stringToUTF8Array`, que fazem `>>>=0`. | - | medido |
| `doReadv`, `doWritev` | `offset` | sim | falso positivo: `offset` é posição no arquivo; o ponteiro vem de `HEAPU32[...]` (sem sinal). | - | medido |
| `FFWS_Envia` (build `webgl-mem`) | `ptr` | **NÃO** | alto, provado em `tests/bench/2026-11-19-ponteiro` (141 de 150 envios com endereço negativo). | `ptr>>>=0` (já no `webgl-ptr`) | medido |

### Outros achados (lado C#, página e persistência)

- `CnLoginMode.cs` (691–738): 4 `StringToCoTaskMemAnsi` sem `FreeCoTaskMem`. Vazamento pequeno a cada login. `Marshal.Copy(..., strName.Length)` usa caracteres, não bytes; com texto não ASCII o tamanho diverge (suposto). Correção: `Encoding.ASCII.GetBytes` direto, sem memória nativa.
- `csSocketManager.cs` tem um byte NUL literal (`'\\0'` numa string); é UTF-8, sem UTF-16 em nenhum `.cs` (medido).
- `csSocketManager.cs:57-59` e `csSocketData.cs:6`: alocação única no início, sem liberação. Intencional; custo de 8 KB.
- `FFWS_Le`: o plugin não confere `max` contra o espaço do array; o C# passa `max` do chamador (suposto correto). Sem risco de sinal.
- `FFWS_Disponivel` está no `.jslib` sem `DllImport`; o compilador descarta. Sem efeito.
- `ExternalCall`: as 6 funções da página existem só como stubs que registram no console. O `authDoCallback` original provavelmente devolvia o login ao jogo (suposto: a página original não está no projeto); hoje o `autologin.js` faz esse papel com `SendMessage` (só teste local).
- `PlayerPrefs`: 5 arquivos usam; nenhum chama `PlayerPrefs.Save()`. O `IDBFS` com `autoPersist` grava no IndexedDB quando um arquivo em `/idbfs` fecha. Se o Unity 6 grava o arquivo de PlayerPrefs sem `Save()` no WebGL é **suposto**. Teste: mudar uma opção (`cnOption`), recarregar a página, ler o IndexedDB `/idbfs` e o valor no jogo.
- `persistentDataPath`, `Caching` e `temporaryCachePath`: nenhum uso no player (medido). `XDT.Write/WriteAll` grava arquivo, mas não tem chamador em `client/Assets` (medido). `AssetLoader.LoadIfAvailable` só usa `File.Exists` com `Application.isEditor`. O ramo `file:///` do `CnLoginMode` só roda fora do `WebGLPlayer`.

### Próximos passos (fora desta auditoria, só leitura)

1. Provar se `_JS_GetRandomBytes` recebe endereço negativo: cópia do framework em `derived/` com contador, igual ao `__ffPtrNeg`, numa sessão com heap > 2 GB.
2. Se o contador for > 0, aplicar o `>>>0` como passo pós-build registrado (o framework é saída do Unity, não arquivo original).
3. Rodar o teste de PlayerPrefs acima.
"""


# ------------------------------------------------------------------- leitura de C#
def arquivos_cs(base):
    for raiz, _, nomes in os.walk(base):
        for n in nomes:
            if n.endswith(".cs"):
                yield os.path.join(raiz, n)


def rel(p):
    return os.path.relpath(p, RAIZ)


def eh_editor(p):
    return "/Editor/" in p


def dllimports():
    out = []
    for f in arquivos_cs(ASSETS):
        linhas = open(f, encoding="utf-8", errors="replace").read().splitlines()
        for i, l in enumerate(linhas):
            if 'DllImport("__Internal")' in l:
                sig = l if "extern" in l else l + " " + (linhas[i + 1] if i + 1 < len(linhas) else "")
                m = re.search(r"extern\s+([\w.\[\]]+)\s+(\w+)\s*\(([^)]*)\)", sig)
                if m:
                    params = [p.strip() for p in m.group(3).split(",") if p.strip()]
                    out.append((rel(f), i + 1, m.group(1), m.group(2), params))
    return out


def grep_cs(padrao, incluir_editor=False):
    rx = re.compile(padrao)
    out = []
    for f in arquivos_cs(ASSETS):
        if eh_editor(f) and not incluir_editor:
            continue
        for i, l in enumerate(open(f, encoding="utf-8", errors="replace"), 1):
            if l.lstrip().startswith("//"):
                continue
            if rx.search(l):
                out.append((rel(f), i, l.strip()))
    return out


def tipo_marshal(t):
    t = t.split()
    tipo = t[-2] if len(t) >= 2 else t[0]
    mods = [x for x in t[:-2] if x in ("ref", "out", "in")]
    if mods:
        return "ref/out (ponteiro)"
    if tipo.endswith("[]"):
        return "array (ponteiro para os dados)"
    if tipo == "IntPtr":
        return "IntPtr (ponteiro)"
    if tipo == "string":
        return "string (ponteiro UTF-8)"
    return "valor"


# --------------------------------------------------------------------------- main
def tabela(cab, linhas):
    out = ["| " + " | ".join(cab) + " |", "|" + "---|" * len(cab)]
    for l in linhas:
        out.append("| " + " | ".join(str(x).replace("|", "\\|").replace("\n", " ") for x in l) + " |")
    return "\n".join(out)


def curta(s, n=90):
    s = re.sub(r"\s+", " ", s)
    return "`" + (s if len(s) <= n else s[:n] + "…") + "`"


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--build", default="webgl-ptr")
    ap.add_argument("--base", default="webgl-mem", help="build anterior, para comparar o plugin")
    ap.add_argument("--saida", default=os.path.join(RAIZ, "tests/bench/2026-11-19-auditoria-f1/resultados.md"))
    a = ap.parse_args()
    saida = os.path.abspath(a.saida)
    if saida.startswith(os.path.join(RAIZ, "client") + os.sep) or "/vendor/" in saida or "/game-assets/" in saida:
        sys.exit("saída proibida: " + saida)

    pasta = os.path.join(RAIZ, "derived", "webgl-ptr")
    fw_txt = open(os.path.join(pasta, "Build", a.build + ".framework.js"), encoding="utf-8").read()
    fw = funcoes_compiladas(fw_txt)
    imps = importacoes_wasm(fw_txt)
    base_path = os.path.join(pasta, "Build", a.base + ".framework.js")
    fw_base = funcoes_compiladas(open(base_path, encoding="utf-8").read()) if os.path.exists(base_path) else {}
    pagina = open(os.path.join(pasta, "index.html"), encoding="utf-8").read()
    build_da_pagina = sorted({x or y for x, y in re.findall(r"(webgl-[\w-]+)\.(?:loader|framework)\.js|/(webgl-[\w-]+)\.data", pagina)})

    R = []
    R.append("# Auditoria F1: plugins JS e ponteiros (2026-11-19)\n")
    R.append("Gerado por `tools/auditoria/f1_plugins.py` (só leitura). Build lido: `%s`. "
             "Marcas: **medido** = extraído dos arquivos por este script; **suposto** = comportamento em execução, sem prova rodada.\n" % a.build)
    R.append("Build carregado pela página `derived/webgl-ptr/index.html` (medido): %s.\n"
             % ", ".join("`%s`" % x for x in build_da_pagina))

    # 1. DllImport x jslib x wasmImports
    dlls = dllimports()
    jslibs = [os.path.join(r, n) for r, _, ns in os.walk(ASSETS) for n in ns if n.endswith((".jslib", ".jspre"))]
    jsfun = {}
    for j in jslibs:
        for nome, v in funcoes_jslib(open(j, encoding="utf-8").read()).items():
            jsfun[nome] = (rel(j),) + v
    R.append("## 1. DllImport(\"__Internal\") e plugin correspondente (medido)\n")
    linhas = []
    for f, ln, ret, nome, params in dlls:
        tipos = "; ".join("%s → %s" % (p, tipo_marshal(p)) for p in params) or "-"
        linhas.append((nome, "%s:%d" % (f, ln), ret, tipos, jsfun[nome][0] if nome in jsfun else "**ausente**",
                       "sim" if nome in imps else "**não**"))
    R.append(tabela(["função", "C#", "retorno", "parâmetros → passagem", ".jslib/.jspre", "em wasmImports"], linhas))
    so_js = sorted(set(jsfun) - {d[3] for d in dlls})
    R.append("\nArquivos de plugin: %s." % ", ".join("`%s`" % rel(j) for j in jslibs))
    if so_js:
        R.append("Funções do plugin sem DllImport (código morto, medido): %s. %s\n" % (
            ", ".join("`%s`" % s for s in so_js),
            "Não estão em `wasmImports`: o compilador descartou." if not any(s in imps for s in so_js) else ""))

    # 2. ponteiros nas funções do plugin
    R.append("## 2. Uso de parâmetro como ponteiro nas funções do plugin\n")
    R.append("Fonte = `.jslib`; compilado = `%s.framework.js` (a versão que roda); base = `%s.framework.js` (build antes da correção).\n" % (a.build, a.base))
    linhas = []
    for nome, (arq, params, corpo, _) in sorted(jsfun.items()):
        for origem, funcs in (("fonte", None), ("compilado", fw), ("base", fw_base)):
            if origem == "fonte":
                ps, cp = params, corpo
            else:
                if "_" + nome not in funcs:
                    continue
                ps, cp, _ = funcs["_" + nome]
            usos = classifica(cp, ps, so_params=True)
            aux = chamadas_auxiliares(cp, ps)
            for tipo, ident, _, ok, motivo, e in usos:
                linhas.append((nome, origem, ident, tipo, curta(e, 50), "sim" if ok else "**NÃO**", motivo))
            for h, p, e in aux:
                linhas.append((nome, origem, p, h + "()", curta(e, 50), "sim (auxiliar)", "auxiliar faz >>>=0"))
            if not usos and not aux:
                linhas.append((nome, origem, "-", "-", "-", "n/a", "nenhum parâmetro vira endereço"))
    R.append(tabela(["função", "origem", "parâmetro", "destino", "expressão", "protegido?", "motivo"], linhas))

    R.append("\n### Tabela pedida (função, parâmetro, protegido?, risco, correção)\n")
    resumo = []
    for nome, (arq, params, corpo, _) in sorted(jsfun.items()):
        if "_" + nome not in fw:
            resumo.append((nome, "-", "n/a", "nenhum (não compilado)", "remover do .jslib ou declarar o DllImport"))
            continue
        ps, cp, _ = fw["_" + nome]
        usos = classifica(cp, ps, so_params=True)
        if not usos:
            resumo.append((nome, "-", "n/a", "nenhum", "-"))
            continue
        por = defaultdict(list)
        for u in usos:
            por[u[1]].append(u)
        for p, us in por.items():
            if all(u[4].startswith("somado a") for u in us):
                continue   # p só aparece somado a um ponteiro já sem sinal: é tamanho ou deslocamento, não ponteiro
            ok = all(u[3] for u in us)
            base_ok = None
            if "_" + nome in fw_base:
                bps, bcp, _ = fw_base["_" + nome]
                bus = [u for u in classifica(bcp, bps, so_params=True) if u[1] == p]
                base_ok = all(u[3] for u in bus) if bus else None
            risco = "baixo (medido: protegido no build que roda)" if ok else "**alto**: endereço > 2 GB vira negativo"
            if ok and base_ok is False:
                risco += "; no build `%s` estava desprotegido" % a.base
            resumo.append((nome, p, "sim" if ok else "**NÃO**", risco, "-" if ok else "`%s>>>=0;` no início" % p))
    R.append(tabela(["função", "parâmetro", "protegido?", "risco", "correção"], resumo))

    # auxiliares
    R.append("\n### Auxiliares do Emscripten que recebem ponteiro (medido)\n")
    R.append(tabela(["auxiliar", "parâmetros com >>>=0 no início"],
                    [(h, auxiliar_se_protege(fw, h))
                     for h in AUXILIARES]))

    # tamanho e liberação (lado C#)
    R.append("\n### Tamanho e liberação no lado C# (medido no código; efeito suposto)\n")
    tl = []
    for f, ln, ret, nome, params in dlls:
        if any(tipo_marshal(p).startswith("array") for p in params):
            tl.append((nome, "%s:%d" % (f, ln), "array passado com `n` separado; o JS lê `n` bytes sem conferir `dados.Length`. Único chamador (lido à mão): `csSocket.cs` cria `new byte[num]` e passa `num`, então `n == dados.Length`."))
        if any(tipo_marshal(p).startswith("IntPtr") for p in params):
            tl.append((nome, "%s:%d" % (f, ln), "IntPtr vindo de GCHandle.Alloc(Pinned) + deslocamento; liberado no finally (ver Transporte.cs). `max` não é conferido contra `destino.Length - deslocamento` no plugin."))
    allocs = defaultdict(Counter)
    for f, ln, l in grep_cs(r"Marshal\.(AllocHGlobal|FreeHGlobal|StringToCoTaskMemAnsi|StringToHGlobalAnsi|FreeCoTaskMem)|GCHandle\.Alloc|\.Free\(\)"):
        for k in re.findall(r"AllocHGlobal|FreeHGlobal|StringToCoTaskMemAnsi|StringToHGlobalAnsi|FreeCoTaskMem|GCHandle\.Alloc|\.Free\(\)", l):
            allocs[f][k] += 1
    for f, c in sorted(allocs.items()):
        a_, l_ = c["AllocHGlobal"] + c["StringToCoTaskMemAnsi"] + c["StringToHGlobalAnsi"] + c["GCHandle.Alloc"], \
                 c["FreeHGlobal"] + c["FreeCoTaskMem"] + c[".Free()"]
        tl.append(("-", f, "alocações %d, liberações %d %s (%s)" % (a_, l_, "**DESBALANCEADO**" if a_ != l_ else "",
                                                                  ", ".join("%s=%d" % kv for kv in sorted(c.items())))))
    R.append(tabela(["função", "arquivo", "achado"], tl))

    # 3. ExternalCall / SendMessage
    R.append("\n## 3. Chamadas entre o jogo e a página\n")
    ext = grep_cs(r"Application\.External(Call|Eval)\(")
    R.append("### Application.ExternalCall / ExternalEval no código do player (medido; Editor/ fora)\n")
    alvo_pagina = set(re.findall(r"'(\w+)'", "".join(re.findall(r"\[('[^\]]+)\]\.forEach", pagina))))
    linhas = []
    for f, ln, l in ext:
        m = re.search(r'External(Call|Eval)\("(\w+)"\s*(?:,\s*(.+?))?\);', l)
        fn = m.group(2) if m else "?"
        arg = m.group(3) if m and m.group(3) else "-"
        linhas.append(("%s:%d" % (f, ln), fn, curta(arg, 60), "sim (stub que só loga)" if fn in alvo_pagina else "**não**"))
    R.append(tabela(["local", "função da página", "argumento", "existe em index.html"], linhas))
    jsimp = "_JS_Eval_EvalJS" in fw
    R.append("\nCaminho no build (medido): `_JS_Eval_EvalJS` %s; ele lê a string com `UTF8ToString` (protegido) e roda `eval`. "
             "Que `ExternalCall(nome, gameObject)` chega por esse caminho e como o `GameObject` vira texto: **suposto** (sem execução).\n"
             % ("existe" if jsimp else "não existe"))

    R.append("### SendMessage da página para o jogo (medido)\n")
    linhas = []
    for arq in ("index.html", "autologin.js"):
        p = os.path.join(pasta, arq)
        if not os.path.exists(p):
            continue
        for i, l in enumerate(open(p, encoding="utf-8"), 1):
            for m in re.finditer(r"SendMessage\(\s*'([^']+)'\s*,\s*'([^']+)'\s*(?:,\s*([^)]+))?\)", l):
                v = m.group(3)
                tipo = "nenhum" if v is None else ("número" if re.fullmatch(r"\s*-?\d+(\.\d+)?\s*", v) else "string (valor omitido)")
                linhas.append(("derived/webgl-ptr/%s:%d" % (arq, i), m.group(1), m.group(2), tipo))
    R.append(tabela(["local", "objeto", "método", "parâmetro"], linhas))
    m = re.search(r"function SendMessage\(gameObject,func,param\)\{[^}]*\}", fw_txt)
    R.append("\nCodificação (medido no framework): `SendMessage` converte objeto, método e parâmetro string com `stringToNewUTF8` (UTF-8, "
             "memória do `_malloc`) %s. A leitura no C# é UTF-8 (suposto, padrão do IL2CPP).\n"
             % ("e libera com `_free`" if m and "_free" in fw_txt[m.start():m.start() + 800] else "(liberação não achada)"))
    R.append("Os %d `SendMessage` do C# são `GameObject.SendMessage` dentro do jogo, não chamadas da página. Ficam fora desta lista.\n"
             % len(grep_cs(r"\bSendMessage\(")))

    # 4. PlayerPrefs e arquivos
    R.append("## 4. PlayerPrefs, caminhos de arquivo e persistência\n")
    pp = grep_cs(r"PlayerPrefs\.")
    cont = Counter((f, re.search(r"PlayerPrefs\.(\w+)", l).group(1)) for f, _, l in pp)
    por_arq = defaultdict(list)
    for (f, op), n in sorted(cont.items()):
        por_arq[f].append("%s×%d" % (op, n))
    R.append(tabela(["arquivo", "operações (medido)"], [(f, ", ".join(v)) for f, v in sorted(por_arq.items())]))
    salvar = [x for x in pp if "PlayerPrefs.Save" in x[2]]
    R.append("\n`PlayerPrefs.Save()` no código do player: **%d** (medido).\n" % len(salvar))
    caminhos = grep_cs(r"persistentDataPath|temporaryCachePath|streamingAssetsPath|Caching\.|Application\.dataPath|"
                       r"File\.(Write|Read|Exists|Open|Create|Delete)|Directory\.")
    R.append("### Caminhos de arquivo no código do player (medido; Editor/ fora)\n")
    R.append(tabela(["local", "linha"], [("%s:%d" % (f, ln), curta(l, 100)) for f, ln, l in caminhos]))
    auto = re.search(r"config\.autoSyncPersistentDataPath\s*=\s*(true|false)\s*;", "\n".join(
        l for l in pagina.splitlines() if not l.strip().startswith("//")))
    R.append("\n`autoSyncPersistentDataPath` (medido): %s na página. Não é campo de ProjectSettings: vem do `createUnityInstance`. "
             "Quem escreve a linha: `client/Assets/Editor/Fase1/ConversorDeBundles.cs` (AjustaPagina)."
             % ("`%s`" % auto.group(1) if auto else "**ausente**"))
    idb = "FS.mount(IDBFS" in fw_txt and "/idbfs" in fw_txt
    R.append("Framework (medido): monta `IDBFS` em `/idbfs` com `autoPersist` = `autoSyncPersistentDataPath`: %s. "
             "O aviso «PlayerPrefs will not be saved» sem IndexedDB está no framework: %s.\n"
             % ("sim" if idb else "não", "sim" if "PlayerPrefs will not be saved" in fw_txt else "não"))

    # 5. bônus: runtime do Unity
    R.append("## 5. Bônus: funções do runtime chamadas pelo wasm com ponteiro sem proteção\n")
    R.append("Universo (medido): %d funções em `wasmImports`. Lista abaixo = usos desprotegidos fora do ramo heap<=2GB. "
             "Se um uso é defeito real depende de o endereço passar de 2 GB: **suposto** até rodar.\n" % len(imps))
    destino_cont = Counter()
    linhas = []
    sem_corpo = []
    for chave, alvo in sorted(imps.items()):
        vistos = set()
        while alvo not in fw and alvo not in vistos:   # resolve `var _a=_b`
            vistos.add(alvo)
            m = re.search(r"var %s=([\w$]+)[;,]" % re.escape(alvo), fw_txt)
            if not m:
                break
            alvo = m.group(1)
        if alvo not in fw:
            sem_corpo.append(chave)
            continue
        ps, cp, _ = fw[alvo]
        for tipo, ident, classe, ok, motivo, e in classifica(cp, ps):
            destino_cont[(tipo if not tipo.startswith("arg após") else "arg após HEAP (WebGL)", ok)] += 1
            if not ok:
                linhas.append((alvo, ident, classe, tipo, curta(e, 70), motivo))
    # todas as funções (inclusive as internas), só para a tabela de cobertura do compilador
    cobertura = Counter()
    for nome, (ps, cp, _) in fw.items():
        for tipo, ident, classe, ok, motivo, e in classifica(cp, ps, so_params=True):
            cobertura[(tipo if not tipo.startswith("arg após") else "arg após HEAP (WebGL)", ok)] += 1
    tipos = sorted({t for t, _ in cobertura})
    R.append("Cobertura (medido): %d de %d importações com corpo analisado (aliases `var _a=_b` resolvidos). Sem corpo extraído: %s.\n"
             % (len(imps) - len(sem_corpo), len(imps), ", ".join("`%s`" % x for x in sem_corpo) or "nenhuma"))
    R.append("### Cobertura por destino (todas as `function nome(){}` do framework, só parâmetros; medido)\n")
    R.append(tabela(["destino", "protegido", "desprotegido"], [(t, cobertura[(t, True)], cobertura[(t, False)]) for t in tipos]))
    desc = [t for t in tipos if cobertura[(t, False)]]
    R.append("\nDestinos com uso desprotegido: %s. No plugin, o build `%s` mostra o que o compilador faz sozinho: pôs `>>>0` no "
             "deslocamento do `.set()` (`FFWS_Le`) e não no `.slice()` (`FFWS_Envia`). No runtime, `slice` e `subarray` já vêm "
             "protegidos (pelo compilador ou pela fonte da biblioteca; os dois não se distinguem na saída).\n"
             % (", ".join("`%s`" % t for t in desc) or "nenhum", a.base))
    # destinos fora de qualquer corpo extraído (métodos de objeto como MEMFS.mmap, funções seta)
    faixas = sorted((ini, ini + len(c)) for _, c, ini in fw.values())
    orfaos = []
    for tipo, pos, expr in destinos(fw_txt):
        if any(a_ <= pos <= b_ for a_, b_ in faixas):
            continue
        e = expr.strip()
        if re.search(r">>>\s*[\w$]+\s*$", e) or not re.search(r"[A-Za-z_$]", e):
            continue
        ctx = re.sub(r"\s+", " ", fw_txt[max(0, pos - 160):pos])
        if re.search(r"\b%s\s*>>>=\s*0" % re.escape(re.split(r"\W", e)[0] or "_"), ctx):
            continue
        orfaos.append((tipo, curta(e, 30), "`…%s`" % ctx[-90:].replace("`", "'")))
    R.append("\n### Destinos fora de função nomeada (métodos de objeto, setas), desprotegidos (medido)\n")
    R.append(tabela(["destino", "expressão", "contexto"], orfaos) if orfaos else "Nenhum.")
    par = [l for l in linhas if l[2] == "parâmetro"]
    loc = [l for l in linhas if l[2] == "local"]
    prioridade = re.compile(r"WebRequest|Sound|Cursor|FileSystem|Eval|Log|Video|Audio|WebSocket")
    par.sort(key=lambda l: (not prioridade.search(l[0]), l[0]))
    loc.sort(key=lambda l: (not prioridade.search(l[0]), l[0]))
    R.append("\n### Suspeitas com parâmetro (wasmImports)\n")
    R.append(tabela(["função", "parâmetro", "classe", "destino", "expressão", "motivo"], par) if par else "Nenhuma.")
    R.append("\n### Suspeitas com local (ponteiro lido da memória ou de retorno do wasm; suposto)\n")
    R.append(tabela(["função", "identificador", "classe", "destino", "expressão", "motivo"], loc) if loc else "Nenhuma.")
    # funções internas (fora de wasmImports) com parâmetro desprotegido e quem as chama
    internas = defaultdict(set)
    for nome, (ps, cp, _) in fw.items():
        if nome in imps.values():
            continue
        for tipo, ident, classe, ok, motivo, e in classifica(cp, ps, so_params=True):
            if not ok:
                internas[nome].add("%s em %s (`%s`)" % (ident, tipo, re.sub(r"\s+", " ", e)[:40]))
    R.append("\n### Funções internas com parâmetro desprotegido e seus chamadores (medido; efeito suposto)\n")
    linhas = []
    for nome, usos in sorted(internas.items()):
        chams = []
        for m in re.finditer(r"(?<![\w$.])%s\(" % re.escape(nome), fw_txt):
            if fw_txt[max(0, m.start() - 9):m.start()] == "function ":
                continue
            f_ = fim_do_bloco(fw_txt, m.end() - 1)
            dono = [n for n, (_, _, ini) in fw.items() if ini <= m.start()]
            dono = max(((fw[n][2], n) for n in dono), default=(0, "?"))[1]
            ctx = fw_txt[max(0, m.start() - 70):m.start()]
            chams.append("%s: `…%s%s`" % (dono, re.sub(r"\s+", " ", ctx)[-50:], re.sub(r"\s+", " ", fw_txt[m.start():f_ + 1])[:50]))
        linhas.append((nome, "; ".join(sorted(usos)), "<br>".join(chams[:4]) or "-"))
    R.append(tabela(["função interna", "uso desprotegido", "chamadores (até 4)"], linhas))
    R.append("\nLimites do método: segue alias só de um passo (`var q=p` com p protegido, `var q=HEAPU32[...]`); um local pode ser índice de laço e não endereço; "
             "a extração de corpo salta strings e regex por heurística.\n")

    R.append(TRIAGEM)
    os.makedirs(os.path.dirname(saida), exist_ok=True)
    texto = "\n".join(R) + "\n"
    with open(saida, "w", encoding="utf-8") as fh:
        fh.write(texto)
    print("escrito: %s (%d funções do framework, %d wasmImports, %d suspeitas com parâmetro, %d com local)"
          % (rel(saida), len(fw), len(imps), len(par), len(loc)))


if __name__ == "__main__":
    main()
