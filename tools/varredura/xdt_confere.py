"""Confere as tabelas xdt convertidas (YAML do Unity) com o xdt.json do servidor OpenFusion, campo a campo.
Para cada tabela, lista e linha que existe nos dois lados, compara cada campo pelo tipo do lado JSON e conta
iguais, diferentes e ausentes (só no JSON, só no convertido). Linhas casam por índice; campos, pelo nome exato.
Só lê. O leitor de YAML cobre o subconjunto que o Unity grava (mapas, listas, escalares simples e entre
aspas, dobra de linhas); não há PyYAML no sistema.
Uso: python3 -I tools/varredura/xdt_confere.py [--saida pasta]"""
import json
import math
import os
import re
import struct
import sys
from collections import Counter, defaultdict

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
CONVERTIDO = os.path.join(RAIZ, "client/Assets/Convertido/PorCaminho/TableData.resourceFile/xdtdatas.asset.asset")
SERVIDOR = os.path.join(RAIZ, "vendor/OpenFusion/tdata/xdt.json")
# Metadados do objeto: o JSON e o YAML usam formas diferentes de referência; ficam fora da comparação.
METADADOS = {"m_GameObject", "m_Enabled", "m_Script", "m_Name"}
EXEMPLOS_POR_CLASSE = 8


class Escalar(str):
    """Texto de um escalar YAML, com a forma em que estava escrito no arquivo. `alternativa` guarda a
    leitura que mantém o espaço antes da quebra de linha, quando ela difere da leitura da especificação."""
    forma = "simples"
    alternativa = None


def escalar(texto, forma, alternativa=None):
    e = Escalar(texto)
    e.forma = forma
    e.alternativa = alternativa if alternativa != texto else None
    return e


ESCAPES = {"0": "\0", "a": "\a", "b": "\b", "t": "\t", "\t": "\t", "n": "\n", "v": "\v", "f": "\f", "r": "\r",
           "e": "\x1b", " ": " ", '"': '"', "/": "/", "\\": "\\", "N": "\x85", "_": "\xa0", "L": " ",
           "P": " "}
HEX = {"x": 2, "u": 4, "U": 8}


def desescapa(s):
    """Escapes de escalar entre aspas duplas (YAML 1.1)."""
    saida, i = [], 0
    while i < len(s):
        c = s[i]
        if c != "\\":
            saida.append(c)
            i += 1
            continue
        n = s[i + 1]
        if n in HEX:
            k = HEX[n]
            saida.append(chr(int(s[i + 2:i + 2 + k], 16)))
            i += 2 + k
        else:
            saida.append(ESCAPES[n])
            i += 2
    return "".join(saida)


def dobra(linhas, duplas, manter_fim=False):
    """Dobra de escalar em várias linhas: quebra simples vira espaço, cada linha vazia vira \\n.
    Em aspas duplas, a barra no fim da linha (quebra escapada) junta sem espaço.
    A especificação do YAML descarta o espaço antes da quebra. O Unity grava "a  b" como "a " + quebra + "b";
    com manter_fim=True o espaço fica (leitura alternativa, para classificar a diferença)."""
    if len(linhas) == 1:
        return linhas[0]
    fim = (lambda s: s) if manter_fim else (lambda s: s.rstrip(" \t"))
    partes = [fim(linhas[0])]
    vazias, escapada = 0, False
    if duplas and partes[0].endswith("\\") and (len(partes[0]) - len(partes[0].rstrip("\\"))) % 2 == 1:
        partes[0], escapada = partes[0][:-1], True
    for i, l in enumerate(linhas[1:], 1):
        ultima = i == len(linhas) - 1
        l = l.lstrip(" \t") if ultima else fim(l.lstrip(" \t"))
        if not l.strip(" \t") and not ultima:
            vazias += 1
            continue
        partes.append("" if escapada else ("\n" * vazias if vazias else " "))
        vazias, escapada = 0, False
        if duplas and not ultima and l.endswith("\\") and (len(l) - len(l.rstrip("\\"))) % 2 == 1:
            l, escapada = l[:-1], True
        partes.append(l)
    return "".join(partes)


class Leitor:
    def __init__(self, texto):
        self.l = texto.split("\n")
        self.p = 0

    @staticmethod
    def recuo(linha):
        return len(linha) - len(linha.lstrip(" "))

    def pula_vazias(self):
        while self.p < len(self.l) and not self.l[self.p].strip():
            self.p += 1

    def documento(self):
        while not self.l[self.p].startswith("MonoBehaviour:"):
            self.p += 1
        self.p += 1
        self.pula_vazias()
        return self.bloco(self.recuo(self.l[self.p]))

    def bloco(self, r):
        conteudo = self.l[self.p][r:]
        return self.lista(r) if conteudo == "-" or conteudo.startswith("- ") else self.mapa(r)

    CHAVE = re.compile(r"([^\s'\"\-{\[][^:]*?):(?: (.*)|)$")

    def mapa(self, r):
        m = {}
        while True:
            self.pula_vazias()
            if self.p >= len(self.l):
                return m
            linha = self.l[self.p]
            if self.recuo(linha) != r or linha[r:].startswith("- ") or linha[r:] == "-":
                return m
            casa = self.CHAVE.match(linha[r:])
            if not casa:
                raise ValueError(f"linha {self.p + 1}: chave esperada: {linha!r}")
            chave, resto = casa.group(1), (casa.group(2) or "")
            if resto.strip():
                m[chave] = self.escalar(resto, r)
                continue
            self.p += 1
            q = self.p
            while q < len(self.l) and not self.l[q].strip():
                q += 1
            if q < len(self.l):
                rq = self.recuo(self.l[q])
                cq = self.l[q][rq:]
                if rq > r or (rq == r and (cq.startswith("- ") or cq == "-")):
                    self.p = q
                    m[chave] = self.bloco(rq)
                    continue
            m[chave] = escalar("", "simples")

    def lista(self, r):
        itens = []
        while True:
            self.pula_vazias()
            if self.p >= len(self.l):
                return itens
            linha = self.l[self.p]
            conteudo = linha[r:]
            if self.recuo(linha) != r or not (conteudo.startswith("- ") or conteudo == "-"):
                return itens
            item = conteudo[2:]
            if not item.strip():
                self.p += 1
                self.pula_vazias()
                itens.append(self.bloco(self.recuo(self.l[self.p])))
            elif self.CHAVE.match(item):
                # "- chave: valor" abre um mapa com recuo r + 2.
                self.l[self.p] = " " * (r + 2) + item
                itens.append(self.mapa(r + 2))
            else:
                itens.append(self.escalar(item, r))

    def escalar(self, texto, r):
        """Lê o escalar que começa em `texto` (resto da linha atual) e avança o cursor."""
        texto = texto.lstrip(" ")
        if texto[:1] in ("'", '"'):
            aspa = texto[0]
            linhas, atual, inicio = [], texto[1:], self.p
            while True:
                i, fim = 0, None
                while i < len(atual):
                    c = atual[i]
                    if aspa == "'" and c == "'":
                        if atual[i + 1:i + 2] == "'":
                            i += 2
                            continue
                        fim = i
                        break
                    if aspa == '"' and c == "\\":
                        i += 2
                        continue
                    if aspa == '"' and c == '"':
                        fim = i
                        break
                    i += 1
                if fim is not None:
                    linhas.append(atual[:fim])
                    break
                linhas.append(atual)
                self.p += 1
                atual = self.l[self.p]
            self.p += 1
            def le(manter_fim):
                bruto = dobra(linhas, aspa == '"', manter_fim)
                return bruto.replace("''", "'") if aspa == "'" else desescapa(bruto)
            forma = "aspas simples" if aspa == "'" else "aspas duplas"
            return escalar(le(False), forma + (" multilinha" if self.p - inicio > 1 else ""), le(True))
        linhas = [texto]
        self.p += 1
        q, extra = self.p, []
        while q < len(self.l) and (not self.l[q].strip() or self.recuo(self.l[q]) > r):
            extra.append(self.l[q])
            q += 1
        while extra and not extra[-1].strip():
            extra.pop()
        self.p += len(extra)
        linhas += extra
        return escalar(dobra(linhas, False).strip(" \t"), "simples multilinha" if extra else "simples",
                       dobra(linhas, False, True).strip(" \t"))


# ---------- comparação ----------

def de_linhas(v):
    """Lista de linhas (mapas): não vazia e com mapa no primeiro elemento."""
    return isinstance(v, list) and bool(v) and isinstance(v[0], dict)


def folhas(v):
    """Folhas de um valor do JSON: escalar ou lista de primitivos conta 1."""
    if isinstance(v, dict):
        return sum(folhas(x) for x in v.values())
    if de_linhas(v):
        return sum(folhas(x) for x in v)
    return 1


def folhas_yaml(v):
    if isinstance(v, dict):
        return sum(folhas_yaml(x) for x in v.values())
    if isinstance(v, list) and v and isinstance(v[0], dict):
        return sum(folhas_yaml(x) for x in v)
    return 1


def f32(x):
    return struct.pack("<f", x)


def classe_texto(j, y):
    if getattr(y, "alternativa", None) == j:
        return "espaço duplo na quebra de linha do YAML"
    if j.strip() == y.strip():
        return "espaço nas pontas"
    if j.replace("\r", "") == y.replace("\r", ""):
        return "\\r\\n"
    if j.rstrip("\0") == y.rstrip("\0"):
        return "nulo no fim"
    for a, b in ((j, y), (y, j)):
        for cod in ("latin1", "cp1252"):
            try:
                if a.encode(cod).decode("utf-8") == b:
                    return "codificação trocada"
            except (UnicodeEncodeError, UnicodeDecodeError):
                pass
    return "outra"


def compara_folha(j, y):
    """Devolve (resultado, classe). resultado: igual, tolerância ou diferente."""
    if isinstance(y, (dict, list)) and not isinstance(j, list):
        return "diferente", "estrutura"
    if isinstance(j, bool):
        return ("igual", "") if y in ("0", "1") and (y == "1") == j else ("diferente", "booleano")
    if isinstance(j, int):
        try:
            return ("igual", "") if int(y) == j else ("diferente", "inteiro")
        except ValueError:
            try:
                return ("igual", "") if float(y) == j else ("diferente", "inteiro")
            except ValueError:
                return "diferente", "tipo"
    if isinstance(j, float):
        try:
            v = float(y)
        except ValueError:
            return "diferente", "tipo"
        if (math.isnan(j) and math.isnan(v)) or f32(j) == f32(v):
            return "igual", ""
        if math.isclose(j, v, rel_tol=1e-6, abs_tol=1e-9):
            return "tolerância", "float"
        return "diferente", "float"
    if isinstance(j, str):
        return ("igual", "") if j == y else ("diferente", "texto: " + classe_texto(j, y))
    if isinstance(j, list):
        if isinstance(y, list):
            vals = [compara_folha(a, b)[0] for a, b in zip(j, y)]
            ok = len(j) == len(y) and all(v == "igual" for v in vals)
            return ("igual", "") if ok else ("diferente", "lista em bloco")
        if y in ("", "[]"):
            return ("igual", "") if not j else ("diferente", "lista vazia no convertido")
        if not j:
            return "diferente", "lista vazia no JSON"
        if not re.fullmatch(r"[0-9a-fA-F]*", y) or len(y) % 2:
            return "diferente", "lista: hex inválido"
        largura = len(y) // 2 / len(j)
        if largura != 4:
            return "diferente", f"lista: largura {largura:g}"
        fmt = "<%d%s" % (len(j), "f" if isinstance(j[0], float) else "i")
        dec = list(struct.unpack(fmt, bytes.fromhex(y)))
        if isinstance(j[0], float):
            return ("igual", "") if all(f32(a) == f32(b) for a, b in zip(j, dec)) else ("diferente", "lista de float")
        return ("igual", "") if dec == j else ("diferente", "lista de inteiros")
    return "diferente", f"tipo JSON {type(j).__name__}"


class Contagem:
    def __init__(self):
        self.c = defaultdict(Counter)        # tabela -> Counter
        self.classes = Counter()             # classe de diferença
        self.formas = Counter()              # (classe, forma no YAML) das diferenças de texto
        self.exemplos = defaultdict(list)    # classe -> exemplos
        self.campos_so_json = Counter()
        self.campos_so_conv = Counter()
        self.por_tipo = defaultdict(Counter)  # tipo no JSON -> Counter(resultado)
        self.por_forma = defaultdict(Counter)  # forma do texto no YAML -> Counter(resultado)

    def anota(self, tabela, caminho, j, y, res, classe):
        self.c[tabela][res] += 1
        tipo = "lista" if isinstance(j, list) else type(j).__name__
        self.por_tipo[tipo][res] += 1
        if isinstance(j, str):
            self.por_forma[getattr(y, "forma", "?")][res] += 1
        if res == "igual":
            return
        self.classes[classe] += 1
        if classe.startswith("texto"):
            self.formas[(classe, getattr(y, "forma", "?"))] += 1
        if len(self.exemplos[classe]) < EXEMPLOS_POR_CLASSE:
            self.exemplos[classe].append((caminho, j, str(y) if not isinstance(y, (dict, list)) else type(y).__name__))


def compara(j, y, tabela, caminho, cont):
    if isinstance(j, dict):
        if not isinstance(y, dict):
            cont.c[tabela]["diferente"] += folhas(j)
            cont.classes["estrutura"] += folhas(j)
            return
        for k, v in j.items():
            if k in y:
                compara(v, y[k], tabela, f"{caminho}.{k}", cont)
            else:
                cont.c[tabela]["só no JSON"] += folhas(v)
                cont.campos_so_json[re.sub(r"\[\d+\]", "[]", f"{caminho}.{k}")] += 1
        for k in y:
            if k not in j:
                cont.c[tabela]["só no convertido"] += folhas_yaml(y[k])
                cont.campos_so_conv[re.sub(r"\[\d+\]", "[]", f"{caminho}.{k}")] += 1
        return
    if de_linhas(j):
        ys = y if isinstance(y, list) else []
        for i in range(max(len(j), len(ys))):
            if i < len(j) and i < len(ys):
                compara(j[i], ys[i], tabela, f"{caminho}[{i}]", cont)
            elif i < len(j):
                cont.c[tabela]["só no JSON"] += folhas(j[i])
                cont.c[tabela]["linhas só no JSON"] += 1
            else:
                cont.c[tabela]["só no convertido"] += folhas_yaml(ys[i])
                cont.c[tabela]["linhas só no convertido"] += 1
        if isinstance(j, list) and isinstance(y, list):
            cont.c[tabela]["linhas nos dois"] += min(len(j), len(y))
        return
    res, classe = compara_folha(j, y)
    cont.anota(tabela, caminho, j, y, res, classe)


def main():
    saida = sys.argv[sys.argv.index("--saida") + 1] if "--saida" in sys.argv else None
    srv = json.load(open(SERVIDOR, encoding="utf-8"))
    conv = Leitor(open(CONVERTIDO, encoding="utf-8").read()).documento()

    # Prova do leitor: m_iCSUEnemyID da missão 1 (lista de inteiros em hex).
    m1 = conv["m_pMissionTable"]["m_pMissionData"][1]["m_iCSUEnemyID"]
    print(f"prova do leitor: m_pMissionData[1].m_iCSUEnemyID = {m1!r} -> "
          f"{list(struct.unpack('<%di' % (len(m1) // 8), bytes.fromhex(m1)))}; "
          f"JSON {srv['m_pMissionTable']['m_pMissionData'][1]['m_iCSUEnemyID']}")

    cont = Contagem()
    tabelas_srv = [k for k in srv if k not in METADADOS]
    so_conv = [k for k in conv if k not in METADADOS and k not in srv and not k.startswith("m_Object")
               and k not in ("m_CorrespondingSourceObject", "m_PrefabInstance", "m_PrefabAsset", "m_EditorHideFlags",
                             "m_EditorClassIdentifier")]
    for t in tabelas_srv:
        if t not in conv:
            cont.c[t]["só no JSON"] += folhas(srv[t])
            continue
        if isinstance(srv[t], dict):
            for sub in srv[t]:
                chave = f"{t}.{sub}"
                if sub in conv[t]:
                    compara(srv[t][sub], conv[t][sub], chave, chave, cont)
                else:
                    cont.c[chave]["só no JSON"] += folhas(srv[t][sub])
                    cont.campos_so_json[chave] += 1
            for sub in conv[t]:
                if sub not in srv[t]:
                    cont.c[f"{t}.{sub}"]["só no convertido"] += folhas_yaml(conv[t][sub])
                    cont.campos_so_conv[f"{t}.{sub}"] += 1
        else:
            compara(srv[t], conv[t], t, t, cont)

    # Fechamento: folhas do JSON por caminhada independente = iguais + tolerância + diferentes + só no JSON.
    print(f"\n{'tabela':60s} {'linhas':>7s} {'iguais':>9s} {'toler.':>7s} {'difer.':>7s} {'só JSON':>8s} "
          f"{'só conv.':>8s} {'folhas JSON':>11s} fecha")
    tot = Counter()
    linhas_tsv = ["tabela\tlinhas_nos_dois\tlinhas_so_json\tlinhas_so_convertido\tiguais\ttolerancia\tdiferentes\t"
                  "so_json\tso_convertido\tfolhas_json\tfecha"]
    for t in tabelas_srv:
        subs = [f"{t}.{s}" for s in srv[t]] if isinstance(srv[t], dict) else [t]
        subs += [k for k in cont.c if k.startswith(t + ".") and k not in subs]
        for chave in subs:
            c = cont.c[chave]
            partes = chave.split(".", 1)
            v = srv[partes[0]][partes[1]] if len(partes) == 2 and partes[1] in srv[partes[0]] else (
                srv[t] if len(partes) == 1 else None)
            fj = folhas(v) if v is not None else 0
            soma = c["igual"] + c["tolerância"] + c["diferente"] + c["só no JSON"]
            fecha = "sim" if soma == fj else f"NÃO ({soma})"
            tot.update(c)
            tot["folhas"] += fj
            print(f"{chave:60s} {c['linhas nos dois']:7d} {c['igual']:9d} {c['tolerância']:7d} {c['diferente']:7d} "
                  f"{c['só no JSON']:8d} {c['só no convertido']:8d} {fj:11d} {fecha}")
            linhas_tsv.append("\t".join(str(x) for x in (
                chave, c["linhas nos dois"], c["linhas só no JSON"], c["linhas só no convertido"], c["igual"],
                c["tolerância"], c["diferente"], c["só no JSON"], c["só no convertido"], fj, fecha)))
    soma = tot["igual"] + tot["tolerância"] + tot["diferente"] + tot["só no JSON"]
    print(f"\nTOTAL: {tot['linhas nos dois']} linhas nos dois lados ({tot['linhas só no JSON']} só no JSON, "
          f"{tot['linhas só no convertido']} só no convertido); campos: {tot['igual']} iguais, {tot['tolerância']} "
          f"iguais só por tolerância, {tot['diferente']} diferentes, {tot['só no JSON']} só no JSON, "
          f"{tot['só no convertido']} só no convertido; folhas do JSON {tot['folhas']}; "
          f"fechamento {'sim' if soma == tot['folhas'] else 'NÃO'}")
    print(f"tabelas só no convertido: {so_conv or 'nenhuma'}")
    print("\nfolhas por tipo no JSON (iguais/total):",
          {k: f"{v['igual']}/{sum(v.values())}" for k, v in sorted(cont.por_tipo.items())})
    print("textos por forma no YAML (iguais/total):",
          {k: f"{v['igual']}/{sum(v.values())}" for k, v in sorted(cont.por_forma.items())})
    print("\ndiferenças por classe:", dict(cont.classes.most_common()))
    if cont.formas:
        print("diferenças de texto por forma no YAML:", {f"{a} | {b}": n for (a, b), n in cont.formas.most_common()})
    if cont.campos_so_json:
        print("campos só no JSON:", dict(cont.campos_so_json.most_common(20)))
    if cont.campos_so_conv:
        print("campos só no convertido:", dict(cont.campos_so_conv.most_common(20)))
    print("\nexemplos (caminho | JSON | convertido):")
    for classe, ex in cont.exemplos.items():
        print(f"  [{classe}]")
        for caminho, j, y in ex:
            print(f"    {caminho} | {j!r} | {y!r}")
    if saida:
        os.makedirs(saida, exist_ok=True)
        open(os.path.join(saida, "por_tabela.tsv"), "w", encoding="utf-8").write("\n".join(linhas_tsv) + "\n")


if __name__ == "__main__":
    main()
