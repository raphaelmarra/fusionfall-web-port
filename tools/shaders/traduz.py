"""Tradutor dos shaders originais do FusionFall (Unity 2.5) para shaders do Unity 6 (pipeline embutido).

Entrada: o código-fonte guardado em cada asset Shader (classe 48), extraído para derived/shaders/originais/.
- Shader só de função fixa: limpeza de texto (RECT→2D, comandos removidos no Unity 3 a 5).
- Passe com programa ARB: o bloco Program "" vira CGPROGRAM. O vértice vem do !!ARBvp1.0 (subprograma
  "opengl"); o fragmento vem do !!ARBfp1.0 ou, quando o passe só tem vértice programável, das regras
  SetTexture/combine do próprio passe (o Unity 5 deixou de aceitar essa mistura).
Saída: um .shader com o mesmo nome do original (Shader.Find acha pelo nome).
Uso: python3 -I tools/shaders/traduz.py <saida> [nomes...]  (sem nomes: todos)
     --sufixo " (traduzido)"  acrescenta um texto ao nome (para comparar com uma versão portada à mão)
"""
import os
import re
import sys

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ORIG = os.path.join(RAIZ, "derived/shaders/originais")

# Uniformes internos do Unity 2.5 com outro nome no Unity 6. O nome novo já é interno: não se declara (redeclarar
# dá erro de compilação). É a mesma troca que o atualizador do Unity faz («Upgrade NOTE: replaced '_PPLAmbient'»).
INTERNOS_25 = {"_PPLAmbient": "UNITY_LIGHTMODEL_AMBIENT"}


def interno_do_unity(nome):
    return nome.startswith(("UNITY_", "unity_", "glstate_"))


# Rotação de textura do 2.5 (UnityTexEnv.m_Rotation em graus, m_Pivot). O Unity 5 tirou a matriz de textura da função
# fixa. GIRA: shaders de função fixa com material que gira (rotação estática ou curva _MainTex.rotation), medidos por
# tools/varredura/original/rotacao.py. A base é o código que o Unity 6 gera para a função fixa (o mesmo que ele desenha
# hoje; derived/shaders/funcao-fixa-gerada, por tools/shaders/FuncaoFixaGerada.cs), com o UV de _MainTex girado.
# DECLARA: shader programável; o programa do 2.5 só lia _MainTex_ST, então a rotação fica gravada sem efeito.
# RenderFX_Skybox: shader embutido do 2.x (PathID 104), sem fonte no projeto; a fonte reconstruída fica em
# derived/shaders/internos25. O gerador do Unity 6 escreve o combine "+-" (soma com sinal) como soma simples; a soma
# com sinal (A + B - 0,5, manual do ShaderLab) volta aqui.
GERADA = os.path.join(RAIZ, "derived/shaders/funcao-fixa-gerada")
GIRA = {n: ("_MainTex",) for n in (
    "normal_blendOneOne_zwriteOff", "normal_blendOneOne_zwriteOff_cullOff",
    "normal_blendOneOne_zwriteOff_cullOff_vertexColorAD", "normal_blendSrcalphaInvsrcalpha",
    "normal_blendSrcalphaInvsrcalphaTest_cullOff", "normal_blendSrcalphaInvsrcalphaTest_zwriteOff",
    "normal_blendSrcalphaInvsrcalpha_zwriteOff", "normal_blendSrcalphaOne",
    "normal_blendSrcalphaOne_zwriteOff_cullOff", "normal_glow_blendSrcalphaInvsrcalpha")}
GIRA["RenderFX_Skybox"] = ("_FrontTex", "_BackTex", "_LeftTex", "_RightTex", "_UpTex", "_DownTex")
SOMA_COM_SINAL = {"RenderFX_Skybox": 6}   # passes com "texture +- primary" na fonte
DECLARA = {"Skin_FusionEffect_blendSrcalphaInvsrcalpha"}


def declara_rotacao(t, tex="_MainTex"):
    m = re.search(r"^[ \t]*" + tex + r"\s*\([^\n]*\n", t, re.M)
    assert m, "sem " + tex + " nas propriedades"
    props = (f'\t{tex}_Rot ("Rotacao de {tex} (graus, 2.5)", Float) = 0\n'
             f'\t{tex}_Pivot ("Pivo de {tex} (2.5)", Vector) = (0.5,0.5,0,0)\n')
    return t[:m.end()] + props + t[m.end():]


def gira_uv(t, nome, avisos):
    t, n1 = re.subn(r'(#include "UnityCG.cginc"\n)', r'\1#include "RotacaoUV25.cginc"\n', t)
    n3 = 0
    for tex in GIRA[nome]:
        t = declara_rotacao(t, tex)
        t, a = re.subn(r"^float4 " + tex + r"_ST;\n", f"float4 {tex}_ST;\nfloat {tex}_Rot;\nfloat4 {tex}_Pivot;\n", t, flags=re.M)
        t, b = re.subn(r"= (IN\.uv\d\.xy) \* " + tex + r"_ST\.xy \+ " + tex + r"_ST\.zw;",
                       r"= GiraUV25(\1, " + tex + "_ST, " + tex + "_Rot, " + tex + "_Pivot.xy);", t)
        assert a == b > 0, (tex, a, b)
        n3 += b
    assert n1 > 0 and n3 >= n1, (n1, n3)
    if nome in SOMA_COM_SINAL:
        t, k = re.subn(r"col\.rgb = tex \+ IN\.color;", "col.rgb = tex + IN.color - 0.5;   // combine +- (soma com sinal do 2.5)", t)
        assert k == SOMA_COM_SINAL[nome], k
        avisos.append(f"combine +- como soma com sinal em {k} passe(s)")
    avisos.append(f"função fixa gerada pelo Unity 6, com rotação de {', '.join(GIRA[nome])} em {n3} passe(s)")
    return t


# ---------------------------------------------------------------- texto e blocos
def bloco(texto, ini):
    """Devolve o índice do '}' que fecha o '{' em texto[ini] (pula textos entre aspas e comentários)."""
    nivel, i, n = 0, ini, len(texto)
    while i < n:
        ch = texto[i]
        if ch == '"':
            i = texto.index('"', i + 1)
        elif texto.startswith("//", i):
            i = texto.find("\n", i)
            if i < 0:
                return n - 1
            continue
        elif ch == "{":
            nivel += 1
        elif ch == "}":
            nivel -= 1
            if nivel == 0:
                return i
        i += 1
    raise ValueError("bloco sem fim")


def fonte(nome_arquivo):
    t = open(os.path.join(ORIG, nome_arquivo), encoding="latin1").read()
    ini = t.index("{")
    return t[:bloco(t, ini) + 1]   # corta os bytes binários das propriedades depois do último '}'


def limpa_funcao_fixa(t, avisos):
    t = re.sub(r"#LINE \d+\n", "", t)
    t = re.sub(r'(\(\s*"[^"]*"\s*,\s*)RECT(\s*\))', r"\g<1>2D\2", t)
    t = re.sub(r"\{\s*RECT\s*\}", "{}", t)
    if "TexGen" in t:
        avisos.append("TexGen removido (o Unity 5 ignora)")
        t = re.sub(r"TexGen\s+\w+", "", t)
    t = re.sub(r"matrix\s*\[[^\]]*\]", "", t)
    for velho, novo in (('"PixelOrNone"', '"Vertex"'), ('"Pixel"', '"Vertex"')):
        if velho in t:
            avisos.append(f"LightMode {velho} → {novo} (modo removido no Unity 3)")
            t = t.replace('"LightMode" = ' + velho, '"LightMode" = ' + novo)
    return t


# ---------------------------------------------------------------- névoa por escopo
def blocos(texto):
    """Pares (abre, fecha) de todo bloco {} do texto (pula textos entre aspas e comentários //)."""
    pares, pilha, i, n = [], [], 0, len(texto)
    while i < n:
        ch = texto[i]
        if ch == '"':
            i = texto.index('"', i + 1)
        elif texto.startswith("//", i):
            i = texto.find("\n", i)
            if i < 0:
                break
            continue
        elif ch == "{":
            pilha.append(i)
        elif ch == "}":
            pares.append((pilha.pop(), i))
        i += 1
    return pares


def nevoa_do_passe(t, ini_passe, fim_passe, pares=None):
    """Névoa que vale para o passe em t[ini_passe:fim_passe] (estado do ShaderLab herdado de Shader, Category, SubShader).

    Devolve None (Fog { Mode Off }), "cena" (cor da névoa da cena) ou a cor do Fog { Color ... } mais interno.
    No Unity 2.5 a névoa da função fixa valia também para passes com programa ARB (OPTION ARB_fog_exp2); no Unity 6 o
    comando Fog só vale para função fixa, então a cor tem de ir para o programa (UNITY_APPLY_FOG_COLOR).
    """
    pares = pares if pares is not None else blocos(t)
    cadeia = [(a, b) for a, b in pares if a <= ini_passe and fim_passe <= b] + [(ini_passe, fim_passe)]
    modo, cor, dono_modo, dono_cor = "cena", None, -1, -1
    for m in re.finditer(r"\bFog\s*\{([^}]*)\}", t):
        if t.rfind("\n", 0, m.start()) < t.rfind("//", 0, m.start()):
            continue   # comentado
        donos = [a for a, b in pares if a < m.start() < b]
        dono = max(donos) if donos else -1
        if not any(a == dono for a, _ in cadeia) and not (ini_passe < m.start() < fim_passe):
            continue
        dono = max(dono, ini_passe) if ini_passe < m.start() < fim_passe else dono
        corpo = m.group(1)
        mm = re.search(r"Mode\s+(\w+)", corpo, re.I)
        if mm and dono >= dono_modo:
            modo, dono_modo = ("off" if mm.group(1).lower() == "off" else "cena"), dono
        mc = re.search(r"Color\s*(\([^)]*\)|\[\w+\])", corpo, re.I)
        if mc and dono >= dono_cor:
            cor, dono_cor = mc.group(1), dono
    if modo == "off":
        return None
    return cor or "cena"


# ---------------------------------------------------------------- ATI_fragment_shader (placas Radeon 9000 do 2.5)
def traduz_atifs(cab, codigo, uniformes, avisos):
    """Traduz um !!ATIfs1.0 para HLSL. Registradores rN; SampleMap rN lê a unidade de textura N (ordem dos SetTexture
    do cabeçalho). Modificadores de fonte: .bias (x − 0,5), .2x (× 2), .bx2 (2x − 1), .a (réplica do alfa).
    LERP d, a, b, c = a·b + (1 − a)·c. Cobre as instruções do ffWater; outra instrução levanta erro."""
    _, locais, texturas = le_cabecalho(cab)
    consts = {}
    for m in re.finditer(r"CONSTANT\s+c(\d+)\s*=\s*program\.local\[(\d+)\]", codigo):
        d = locais[int(m.group(2))].strip("[]")
        uniformes[d] = "float4"
        consts["c" + m.group(1)] = d
    regs, linhas = set(), []

    def fonte_(s):
        s = s.strip()
        m = re.fullmatch(r"(-?)([rct]\d+|color0)((?:\.\w+)*)", s)
        assert m, "fonte ATIfs sem tradução: " + s
        neg, base, mods = m.group(1), m.group(2), m.group(3).split(".")[1:]
        if base.startswith("r"):
            regs.add(base); e = base
        elif base.startswith("c"):
            e = consts[base]
        elif base == "color0":
            e = "i.col"
        else:
            e = "float4(i." + base + ".xyz, 1)"
        for md in mods:
            if md == "bias":
                e = f"({e} - 0.5)"
            elif md == "2x":
                e = f"({e} * 2)"
            elif md == "bx2":
                e = f"({e} * 2 - 1)"
            elif md == "a":
                e = f"({e}).aaaa"
            elif md in ("str", "rgb"):
                pass
            else:
                raise ValueError("modificador ATIfs sem tradução: " + md)
        return f"(-{e})" if neg else e

    for linha in codigo.split("\n"):
        l = linha.split("#")[0].strip().rstrip(";").strip()
        if not l or l.startswith(("!!", "Start", "End", "CONSTANT")):
            continue
        op, _, resto = l.partition(" ")
        partes = [p.strip() for p in resto.split(",")]
        dm = re.fullmatch(r"(r\d+)(?:\.(rgb|a))?", partes[0])
        assert dm, "destino ATIfs sem tradução: " + partes[0]
        d, mask = dm.group(1), dm.group(2)
        regs.add(d)
        a = [fonte_(p) for p in partes[1:]]
        if op == "SampleMap":
            unid = int(d[1:])
            amostra = texturas[unid][0]
            uniformes.setdefault(amostra, "sampler2D")
            e = f"tex2D({amostra}, ({a[0]}).xy)"
        elif op == "PassTexCoord":
            e = a[0]
        else:
            e = {"MOV": "{0}", "ADD": "({0} + {1})", "SUB": "({0} - {1})", "MUL": "({0} * {1})",
                 "MAD": "({0} * {1} + {2})", "LERP": "lerp({2}, {1}, {0})",
                 "DOT3": "dot(({0}).rgb, ({1}).rgb).xxxx", "DOT4": "dot({0}, {1}).xxxx"}.get(op)
            assert e, "instrução ATIfs sem tradução: " + op
            e = e.format(*a)
        linhas.append(f"{d}.{mask} = ({e}).{mask};" if mask else f"{d} = {e};")
    linhas.append("col = r0;")
    avisos.append("fragmento ATIfs (Radeon 9000) traduzido para HLSL")
    return [f"float4 {r} = 0;" for r in sorted(regs)] + linhas


# ---------------------------------------------------------------- subprogramas
def subprogramas(prog):
    """Lista de (cabeçalho, código ARB) dos subprogramas "opengl" de um bloco Program."""
    saida = []
    for m in re.finditer(r'SubProgram "opengl\s*"\s*\{', prog):
        fim = bloco(prog, m.end() - 1)
        corpo = prog[m.end():fim]
        q = corpo.find('"!!ARB')
        if q < 0:
            continue
        r = corpo.index('"', q + 1)
        saida.append((corpo[:q], corpo[q + 1:r]))
    return saida


def le_cabecalho(cab):
    binds, locais, texturas = {}, {}, []
    for m in re.finditer(r'Bind\s+"(\w+)"\s*,\s*(\w+)', cab):
        binds[m.group(2)] = m.group(1)
    for m in re.finditer(r"Local\s+(\d+)\s*,\s*(\[[^\]]+\]|\([^)]*\))", cab):
        locais[int(m.group(1))] = m.group(2)
    for m in re.finditer(r"SetTexture\s*\[(\w+)\]\s*\{\s*(\w*)\s*\}", cab):
        texturas.append((m.group(1), m.group(2) or "2D"))
    return binds, locais, texturas


# ---------------------------------------------------------------- tradução ARB
LUZ = {"position": "unity_LightPosition[{i}]", "diffuse": "unity_LightColor[{i}]",
       "attenuation": "float4(1, 0, unity_LightAtten[{i}].w, 0)",   # APROXIMAÇÃO: semântica do GL diferente
       "ambient": "float4(0,0,0,0)", "specular": "unity_LightColor[{i}]",
       "spot": "unity_SpotDirection[{i}]"}


class Tradutor:
    def __init__(self, binds, locais, texturas, uniformes, avisos):
        self.binds, self.locais, self.texturas = binds, locais, texturas
        self.uniformes, self.avisos = uniformes, avisos
        self.c = []                     # expressões HLSL de cada c[k]
        self.temps = set()
        self.saidas = set()

    def local(self, k):
        d = self.locais.get(k)
        if d is None:
            self.avisos.append(f"program.local[{k}] sem Local no cabeçalho")
            return "float4(0,0,0,0)"
        if d.startswith("["):
            if d[1:-1] in INTERNOS_25:
                return INTERNOS_25[d[1:-1]]
            self.uniformes[d[1:-1]] = "float4"
            return d[1:-1]
        itens = [x.strip() for x in d[1:-1].split(",")]
        partes = []
        for x in itens:
            if x.startswith("["):
                self.uniformes[x[1:-1]] = "float"
                partes.append(x[1:-1])
            else:
                partes.append(x)
        while len(partes) < 4:
            partes.append("0")
        return "float4(" + ", ".join(partes[:4]) + ")"

    def params(self, lista):
        for item in dividir(lista):
            item = item.strip()
            if item.startswith("{"):
                v = [x.strip() for x in item.strip("{} ").split(",")]
                pad = ["0", "0", "0", "1"]
                v = v + pad[len(v):]
                self.c.append("float4(" + ", ".join(v[:4]) + ")")
                continue
            m = re.match(r"program\.local\[(\d+)(?:\.\.(\d+))?\]", item)
            if m:
                a = int(m.group(1)); b = int(m.group(2) or a)
                self.c += [self.local(k) for k in range(a, b + 1)]
                continue
            m = re.match(r"state\.matrix\.(mvp|modelview\[0\]|projection|texture\[0\])(\.(invtrans|transpose|inverse))?", item)
            if m:
                base = {"mvp": "UNITY_MATRIX_MVP", "modelview[0]": "UNITY_MATRIX_MV", "projection": "UNITY_MATRIX_P"}.get(m.group(1))
                suf = m.group(3)
                if m.group(1) == "texture[0]":
                    linhas = ["float4(1,0,0,0)", "float4(0,1,0,0)", "float4(0,0,1,0)", "float4(0,0,0,1)"]
                elif suf == "invtrans":
                    linhas = [f"UNITY_MATRIX_IT_MV[{r}]" for r in range(4)] if base == "UNITY_MATRIX_MV" else [f"transpose(inverse_nao_suportada)[{r}]" for r in range(4)]
                elif suf == "transpose":
                    linhas = [f"transpose({base})[{r}]" for r in range(4)]
                else:
                    linhas = [f"{base}[{r}]" for r in range(4)]
                self.c += linhas
                continue
            m = re.match(r"state\.light\[(\d+)\]\.(\w+)", item)
            if m:
                self.c.append(LUZ.get(m.group(2), "float4(0,0,0,0)").format(i=m.group(1)))
                if m.group(2) == "attenuation":
                    self.avisos.append("atenuação de luz aproximada (unity_LightAtten)")
                continue
            if item.startswith("state.lightmodel.ambient"):
                self.c.append("UNITY_LIGHTMODEL_AMBIENT")
                continue
            self.avisos.append("parâmetro sem tradução: " + item)
            self.c.append("float4(0,0,0,0)")

    def operando(self, s, vertice):
        neg = s.startswith("-")
        s = s.lstrip("-").strip()
        sw = ""
        m = re.match(r"(.*?)(\.[xyzw]{1,4})?$", s)
        base, sw = m.group(1), (m.group(2) or "")
        if re.fullmatch(r"R\d+", base):
            self.temps.add(base); e = base
        elif base.startswith("c["):
            e = base
        elif vertice and base.startswith("vertex."):
            e = self.entrada_vertice(base)
        elif base.startswith("fragment.texcoord"):
            n = int(re.search(r"\[(\d+)\]", base).group(1)); e = f"i.t{n}"
        elif base.startswith("fragment.color"):
            e = "i.col"
        else:
            self.avisos.append("operando sem tradução: " + base); e = "float4(0,0,0,0)"
        if len(sw) == 2:
            sw = sw + sw[1] * 3
        e = f"({e}){sw}" if sw else e
        return f"(-{e})" if neg else e

    def entrada_vertice(self, base):
        m = re.match(r"vertex\.attrib\[(\d+)\]", base)
        nome = base.split(".")[1]
        if m:
            nome = {"vertex": "position", "normal": "normal", "texcoord": "texcoord[0]", "texcoord1": "texcoord[1]",
                    "color": "color", "tangent": "tangent"}.get(self.binds.get("ATTR" + m.group(1), ""), "")
        if nome.startswith("position"):
            return "v.vertex"
        if nome.startswith("normal"):
            return "float4(v.normal, 1)"
        if nome.startswith("color"):
            return "v.color"
        if nome.startswith("tangent"):
            return "v.tangent"
        mt = re.search(r"texcoord\[(\d+)\]", base if not m else nome)
        k = int(mt.group(1)) if mt else 0
        return "v.texcoord" + ("" if k == 0 else str(k))

    def destino(self, d, vertice):
        m = re.match(r"(.*?)(\.[xyzw]{1,4})?$", d.strip())
        base, mask = m.group(1), (m.group(2) or "")
        if re.fullmatch(r"R\d+", base):
            self.temps.add(base); alvo = base
        elif base == "result.position":
            alvo = "o.pos"
        elif base.startswith("result.texcoord"):
            n = int(re.search(r"\[(\d+)\]", base).group(1)); alvo = f"o.t{n}"; self.saidas.add(n)
        elif base.startswith("result.color"):
            alvo = "o.col" if vertice else "col"
            if vertice:
                self.saidas.add("col")
        elif base.startswith("result.fogcoord"):
            return None, None
        else:
            self.avisos.append("destino sem tradução: " + base); return None, None
        return alvo, mask

    def instrucao(self, linha, vertice):
        linha = linha.strip().rstrip(";")
        m = re.match(r"([A-Z][A-Z0-9]{2})(_SAT)?\s+(.*)", linha)
        op, sat, resto = m.group(1), m.group(2), m.group(3)
        partes = [p.strip() for p in dividir(resto)]
        alvo, mask = self.destino(partes[0], vertice)
        if alvo is None:
            return None
        if op in ("TEX", "TXP", "TXB"):
            coord = self.operando(partes[1], vertice)
            unid = int(re.search(r"\[(\d+)\]", partes[2]).group(1))
            alvo_tex = partes[3].strip()
            amostra = self.texturas[unid][0] if unid < len(self.texturas) else f"_Tex{unid}"
            self.uniformes.setdefault(amostra, {"CUBE": "samplerCUBE", "3D": "sampler3D"}.get(alvo_tex, "sampler2D"))
            if alvo_tex == "CUBE":
                e = f"texCUBE({amostra}, ({coord}).xyz)"
            elif alvo_tex == "3D":
                e = f"tex3D({amostra}, ({coord}).xyz)"
            elif op == "TXP":
                e = f"tex2Dproj({amostra}, {coord})"
            else:
                e = f"tex2D({amostra}, ({coord}).xy)"
        else:
            a = [self.operando(p, vertice) for p in partes[1:]]
            e = {"MOV": "{0}", "ADD": "({0} + {1})", "MUL": "({0} * {1})", "MAD": "({0} * {1} + {2})",
                 "DP3": "dot(({0}).xyz, ({1}).xyz).xxxx", "DP4": "dot({0}, {1}).xxxx",
                 "RSQ": "rsqrt(abs(({0}).x)).xxxx", "RCP": "(1.0 / ({0}).x).xxxx", "MAX": "max({0}, {1})",
                 "MIN": "min({0}, {1})", "FRC": "frac({0})", "SLT": "(float4)({0} < {1})", "SGE": "(float4)({0} >= {1})",
                 "CMP": "lerp({2}, {1}, (float4)({0} < 0))", "ABS": "abs({0})", "LRP": "lerp({2}, {1}, {0})",
                 "POW": "pow(abs(({0}).x), ({1}).x).xxxx", "EX2": "exp2(({0}).x).xxxx", "LG2": "log2(abs(({0}).x)).xxxx"}.get(op)
            if e is None:
                self.avisos.append("instrução sem tradução: " + op); return None
            e = e.format(*a)
        if sat:
            e = f"saturate({e})"
        return f"{alvo}{mask} = ({e}){mask};" if mask else f"{alvo} = {e};"

    def programa(self, codigo, vertice):
        linhas = []
        m = re.search(r"PARAM\s+c\[\d+\]\s*=\s*\{(.*?)\};", codigo, re.S)
        if m:
            self.params(m.group(1))
        for linha in codigo.split("\n"):
            l = linha.strip()
            if not l or l.startswith(("#", "!!", "PARAM", "TEMP", "OPTION", "END", "program.", "state.", "{")) or "};" in l:
                continue
            if re.match(r"[A-Z][A-Z0-9]{2}(_SAT)?\s", l):
                t = self.instrucao(l, vertice)
                if t:
                    linhas.append(t)
        return linhas


def dividir(s):
    """Divide por vírgula fora de chaves, colchetes e parênteses."""
    partes, nivel, atual = [], 0, ""
    for ch in s:
        if ch in "{[(":
            nivel += 1
        elif ch in "}])":
            nivel -= 1
        if ch == "," and nivel == 0:
            partes.append(atual); atual = ""
        else:
            atual += ch
    if atual.strip():
        partes.append(atual)
    return partes


# ---------------------------------------------------------------- combine (função fixa) → HLSL
def combina(estagios, tem_cor_vertice, uniformes):
    """Gera o fragmento a partir das regras SetTexture/combine de um passe."""
    linhas = ["float4 previous = primary;"]
    for k, (tex, corpo) in enumerate(estagios):
        uniformes.setdefault(tex, "sampler2D")
        cc = re.search(r"constantColor\s*\[(\w+)\]", corpo, re.I)
        cl = re.search(r"constantColor\s*\(([^)]*)\)", corpo, re.I)
        const = cc.group(1) if cc else (f"float4({cl.group(1)})" if cl else "float4(1,1,1,1)")
        if cc:
            uniformes[cc.group(1)] = "float4"
        mc = re.search(r"combine\s+([^\n}]*)", corpo, re.I)
        if not mc:
            continue
        expr = mc.group(1).strip().rstrip(";")
        rgb, _, alfa = expr.partition(",")
        def src(tok):
            tok = tok.strip().lower()
            um = tok.startswith("one -")
            tok = tok.replace("one -", "").strip()
            alfa_so = tok.endswith(" alpha") or tok.endswith(".a")
            tok = tok.replace(" alpha", "").replace(".a", "").strip()
            base = {"texture": f"tex{k}", "primary": "primary", "previous": "previous", "constant": f"const{k}"}.get(tok, "previous")
            e = f"({base}).aaaa" if alfa_so else base
            return f"(1 - {e})" if um else e
        def exp(x):
            x = x.strip()
            mod = 1
            for nome, fator in (("double", 2), ("quad", 4)):
                if re.search(r"\b" + nome + r"\b", x, re.I):
                    mod = fator; x = re.sub(r"\b" + nome + r"\b", "", x, flags=re.I).strip()
            ml = re.match(r"lerp\s*\(([^)]*)\)\s*(.*?),\s*(.*)", x, re.I)
            if ml:
                e = f"lerp({src(ml.group(3))}, {src(ml.group(2))}, ({src(ml.group(1))}).a)"
            else:
                e = re.sub(r"[A-Za-z][A-Za-z .]*", lambda mm: src(mm.group(0)) if mm.group(0).strip() else mm.group(0), x)
            return f"({e}) * {mod}" if mod != 1 else e
        linhas.append(f"float4 tex{k} = tex2D({tex}, i.t{k}.xy);")
        linhas.append(f"float4 const{k} = {const};")
        cor = exp(rgb)
        linhas.append(f"float4 r{k} = saturate({cor});")
        if alfa.strip():
            linhas.append(f"r{k}.a = saturate({exp(alfa)}).a;")
        linhas.append(f"previous = r{k};")
    linhas.append("col = previous;")
    return linhas


# ---------------------------------------------------------------- passe programável
def traduz_passe(corpo_passe, avisos, nevoa_cor="cena"):
    """Troca o bloco Program e os SetTexture do passe por um CGPROGRAM.

    nevoa_cor: None (sem névoa), "cena" (cor da névoa da cena) ou a cor do Fog { Color ... } do escopo."""
    mp = re.search(r'Program\s+"[^"]*"\s*\{', corpo_passe)
    fim_p = bloco(corpo_passe, mp.end() - 1)
    prog = corpo_passe[mp.start():fim_p + 1]
    resto = corpo_passe[:mp.start()] + corpo_passe[fim_p + 1:]
    # 2º bloco Program com fragmento ATIfs (ffWater, subshader "Radeon 9000"): sai do texto antes da busca de
    # SetTexture (os SetTexture dentro dele são o cabeçalho do ATIfs, não estágios de função fixa).
    atifs, palavras = None, []
    m2 = re.search(r'Program\s+"[^"]*"\s*\{', resto)
    if m2:
        f2 = bloco(resto, m2.end() - 1)
        prog2 = resto[m2.start():f2 + 1]
        q = prog2.find('"!!ATIfs')
        assert q >= 0, "2º bloco Program sem ATIfs"
        atifs = (prog2[:q], prog2[q + 1:prog2.index('"', q + 1)])
        palavras = re.findall(r'"(\w+)"', re.search(r"Keywords\s*\{([^}]*)\}", prog2[:q]).group(1))
        resto = resto[:m2.start()] + resto[f2 + 1:]
    resto = re.sub(r"//[^\n]*", "", resto)   # regras comentadas não entram como estágios
    subs = subprogramas(prog)
    vps = [s for s in subs if "!!ARBvp" in s[1]]
    fps = [s for s in subs if "!!ARBfp" in s[1]]
    if not vps:
        avisos.append("passe sem programa de vértice ARB: mantido como função fixa")
        return resto
    if len(vps) > 1 or len(fps) > 1:
        avisos.append(f"{len(vps)} variantes de vértice e {len(fps)} de fragmento: usada a primeira")
    uniformes = {}
    bv, lv, _ = le_cabecalho(vps[0][0])
    tv = Tradutor(bv, lv, [], uniformes, avisos)
    corpo_v = tv.programa(vps[0][1], True)
    estagios = []
    for m in re.finditer(r"SetTexture\s*\[(\w+)\]\s*\{", resto):
        f = bloco(resto, m.end() - 1)
        estagios.append((m.group(1), resto[m.end():f], m.start(), f + 1))
    for _, _, a, b in reversed(estagios):
        resto = resto[:a] + resto[b:]
    if atifs:
        corpo_f = traduz_atifs(atifs[0], atifs[1], uniformes, avisos)
        temps_f, cfrag = set(), []
    elif fps:
        bf, lf, tf = le_cabecalho(fps[0][0])
        tfrag = Tradutor(bf, lf, tf, uniformes, avisos)
        corpo_f = tfrag.programa(fps[0][1], False)
        temps_f = tfrag.temps
        cfrag = tfrag.c
    else:
        corpo_f = combina([(t, c) for t, c, _, _ in estagios], "col" in tv.saidas, uniformes)
        temps_f, cfrag = set(), []
    alpha = re.search(r"AlphaTest\s+(Greater|GEqual)\s+([\d.]+|\[\w+\])", resto)
    if alpha:
        resto = resto.replace(alpha.group(0), "")
    nevoa = nevoa_cor is not None
    if nevoa_cor in (None, "cena"):
        aplica_nevoa = "UNITY_APPLY_FOG(i.fogCoord, col);"
    elif nevoa_cor == "[_AddFog]":
        # _AddFog era um uniforme interno do 2.5; o Unity 6 não o define. Mantida a cor da cena (comportamento anterior).
        aplica_nevoa = "UNITY_APPLY_FOG(i.fogCoord, col);"
        avisos.append("Fog { Color [_AddFog] } sem equivalente no Unity 6: cor da névoa da cena")
    elif nevoa_cor.startswith("("):
        aplica_nevoa = f"UNITY_APPLY_FOG_COLOR(i.fogCoord, col, fixed4{nevoa_cor.replace(' ', '')});   // Fog {{ Color {nevoa_cor} }} do 2.5"
        avisos.append(f"névoa com a cor do original {nevoa_cor}")
    else:
        uniformes.setdefault(nevoa_cor.strip("[]"), "float4")
        aplica_nevoa = f"UNITY_APPLY_FOG_COLOR(i.fogCoord, col, {nevoa_cor.strip('[]')});"
        avisos.append(f"névoa com a cor do original {nevoa_cor}")
    pragmas_extra = "".join(f"\n\t\t#pragma multi_compile __ {p}" for p in palavras)
    if palavras:
        avisos.append("palavras do 2.5 declaradas: " + ", ".join(palavras))
    n_t = max([n for n in tv.saidas if isinstance(n, int)] + [-1]) + 1
    n_t = max(n_t, len(estagios))
    # variáveis que o Unity 6 já define (mesmo significado no 2.5); redeclarar dá erro de compilação
    embutidas = {"_Time", "_SinTime", "_CosTime", "unity_DeltaTime", "_ProjectionParams", "_ScreenParams",
                 "_WorldSpaceCameraPos", "_ZBufferParams", "_LightColor0", "_WorldSpaceLightPos0"}
    decl = "\n".join(f"\t\t\t{tipo} {nome};" for nome, tipo in sorted(uniformes.items())
                    if nome not in embutidas and not interno_do_unity(nome))
    struct_v2f = "\n".join([f"\t\t\t\tfloat4 t{k} : TEXCOORD{k};" for k in range(n_t)] + ["\t\t\t\tfloat4 col : COLOR0;"])
    if nevoa:
        struct_v2f += f"\n\t\t\t\tUNITY_FOG_COORDS({n_t})"
    init_t = "".join(f" o.t{k} = 0;" for k in range(n_t))
    cv = "\n".join(f"\t\t\t\tc[{k}] = {e};" for k, e in enumerate(tv.c))
    cf = "\n".join(f"\t\t\t\tc[{k}] = {e};" for k, e in enumerate(cfrag))
    tv_decl = "".join(f" float4 {r} = 0;" for r in sorted(tv.temps))
    tf_decl = "".join(f" float4 {r} = 0;" for r in sorted(temps_f))
    clip = ""
    if alpha:
        lim = alpha.group(2).strip("[]")
        if not lim.replace(".", "").isdigit():
            uniformes_extra = f"\t\t\tfloat {lim};\n"
            decl += "\n" + uniformes_extra.rstrip()
        clip = f"\t\t\t\tclip(col.a - {lim} - 0.0001);\n"
    cg = f"""
		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		{"#pragma multi_compile_fog" if nevoa else ""}{pragmas_extra}
		#include "UnityCG.cginc"
{decl}
		struct entrada {{ float4 vertex : POSITION; float3 normal : NORMAL; float4 texcoord : TEXCOORD0; float4 texcoord1 : TEXCOORD1; float4 color : COLOR; float4 tangent : TANGENT; }};
		struct v2f {{
				float4 pos : SV_POSITION;
{struct_v2f}
		}};
		v2f vert (entrada v) {{
				v2f o; o.pos = 0;{init_t} o.col = float4(1,1,1,1);{tv_decl}
				float4 c[{max(len(tv.c), 1)}];
{cv}
				{chr(10).join(chr(9)*4 + l for l in corpo_v).strip()}
				{"UNITY_TRANSFER_FOG(o, o.pos);" if nevoa else ""}
				return o;
		}}
		float4 frag (v2f i) : SV_Target {{
				float4 primary = i.col;{tf_decl} float4 col = 0;
				float4 c[{max(len(cfrag), 1)}];
{cf}
				{chr(10).join(chr(9)*4 + l for l in corpo_f).strip()}
{clip}				{aplica_nevoa if nevoa else ""}
				return col;
		}}
		ENDCG
"""
    # remove estado de função fixa sem efeito num passe programável
    resto = re.sub(r"Material\s*\{[^}]*\}", "", resto)
    resto = re.sub(r"\bLighting\s+(On|Off)\b", "", resto)
    resto = re.sub(r"SeparateSpecular\s+(On|Off)", "", resto)
    resto = re.sub(r"ColorMaterial\s+\w+", "", resto)
    usa_luz = any("unity_Light" in e for e in tv.c)
    if usa_luz and '"LightMode"' not in resto:
        resto = 'Tags { "LightMode" = "Vertex" }\n' + resto
        avisos.append("passe lê luzes: LightMode Vertex")
    return resto.rstrip() + "\n" + cg


def traduz(nome_arquivo, sufixo=""):
    avisos = []
    nome = nome_arquivo[:-len(".shader")]
    if nome in GIRA:
        t = gira_uv(open(os.path.join(GERADA, nome_arquivo), encoding="utf-8").read(), nome, avisos)
    else:
        t = limpa_funcao_fixa(fonte(nome_arquivo), avisos)
    if nome in DECLARA:
        t = declara_rotacao(t)
        avisos.append("rotação de _MainTex declarada sem efeito (o programa do 2.5 só lia _MainTex_ST)")
    if "!!ARB" in t:
        saida, pos = "", 0
        pares = blocos(t)
        for m in re.finditer(r"\bPass\s*\{", t):
            if m.start() < pos:
                continue
            f = bloco(t, m.end() - 1)
            corpo = t[m.end():f]
            if re.search(r'Program\s+"[^"]*"\s*\{', corpo):
                corpo = traduz_passe(corpo, avisos, nevoa_do_passe(t, m.end() - 1, f, pares))
            saida += t[pos:m.end()] + corpo + "}"
            pos = f + 1
        t = saida + t[pos:]
    # Mistura do pixel-lit do 2.5 sem equivalente; o atualizador do Unity comenta a linha na importação (mesmo texto).
    t = t.replace("Blend AppSrcAdd AppDstAdd",
                  "/* Upgrade NOTE: commented out, possibly part of old style per-pixel lighting: Blend AppSrcAdd AppDstAdd */")
    if sufixo:
        t = re.sub(r'^Shader\s+"([^"]+)"', lambda m: f'Shader "{m.group(1)}{sufixo}"', t, count=1)
    # O Unity 2.5 fornecia _ObjectSpaceCameraPos (câmera no espaço do objeto); o Unity 6 tirou o nome, e o atualizador
    # de API comentava o subshader inteiro (água sem ondas nem reflexo). Mesmo valor a partir das matrizes atuais.
    if "_ObjectSpaceCameraPos" in t:
        t = re.sub(r"[ \t]*float4 _ObjectSpaceCameraPos;\n", "", t)
        t = t.replace("_ObjectSpaceCameraPos", "float4(mul(unity_WorldToObject, float4(_WorldSpaceCameraPos, 1)).xyz, 1)")
        avisos.append("_ObjectSpaceCameraPos calculado de unity_WorldToObject e _WorldSpaceCameraPos")
    cab = "// Traduzido de " + nome_arquivo + " por tools/shaders/traduz.py"
    if avisos:
        cab += "\n// Avisos: " + "; ".join(sorted(set(avisos)))
    return cab + "\n" + t, avisos


if __name__ == "__main__":
    args = sys.argv[1:]
    sufixo = ""
    if "--sufixo" in args:
        i = args.index("--sufixo"); sufixo = args[i + 1]; del args[i:i + 2]
    saida = args[0]
    nomes = args[1:] or sorted(os.listdir(ORIG))
    os.makedirs(saida, exist_ok=True)
    total_av = 0
    for n in nomes:
        n = n if n.endswith(".shader") else n + ".shader"
        try:
            texto, av = traduz(n, sufixo)
            open(os.path.join(saida, n), "w").write(texto)
            total_av += len(av)
            print(f"ok   {n}" + (f"  [{'; '.join(sorted(set(av)))}]" if av else ""))
        except Exception as e:
            print(f"ERRO {n}: {type(e).__name__}: {e}")
