"""Calcula o layout (tamanho e deslocamento de cada campo) das structs do servidor
(vendor/OpenFusion/src/structs/0104.hpp, com #pragma pack por struct) e compara com o layout
medido no cliente (derived/layout/cliente-*.json, gravado por LayoutDasStructs.cs).
Regra do C++: campo alinha em min(natural, pack); a struct alinha em min(maior campo, pack).
Uso: python3 -I tools/varredura/layout_servidor.py [derived/layout/cliente-editor.json]"""
import json
import os
import re
import sys

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
HPP = os.path.join(RAIZ, "vendor/OpenFusion/src/structs/0104.hpp")
PRIM = {"int8_t": 1, "uint8_t": 1, "char": 1, "bool": 1, "int16_t": 2, "uint16_t": 2, "short": 2, "char16_t": 2,
        "int32_t": 4, "uint32_t": 4, "int": 4, "float": 4, "int64_t": 8, "uint64_t": 8, "double": 8}


def le_servidor():
    texto = open(HPP).read()
    defs = {m.group(1): int(m.group(2)) for m in re.finditer(r"#define\s+(\w+)\s+(\d+)", texto)}
    structs, pack = {}, 8
    for linha_bloco in re.finditer(r"#pragma pack\((\d+|push|pop)\)|struct\s+(\w+)\s*\{(.*?)\};", texto, re.S):
        if linha_bloco.group(1):
            if linha_bloco.group(1).isdigit():
                pack = int(linha_bloco.group(1))
            continue
        nome, corpo = linha_bloco.group(2), linha_bloco.group(3)
        campos = []
        for m in re.finditer(r"(\w+)\s+(\w+)(?:\[(\w+)\])?\s*;", corpo):
            tipo, campo, n = m.group(1), m.group(2), m.group(3)
            n = 1 if n is None else (int(n) if n.isdigit() else defs[n])
            campos.append((tipo, campo, n))
        structs[nome] = (pack, campos)
    return structs


def layout(structs):
    feito = {}

    def calc(nome):
        if nome in feito:
            return feito[nome]
        pack, campos = structs[nome]
        off, alinh, ofs = 0, 1, {}
        for tipo, campo, n in campos:
            if tipo in PRIM:
                tam_el, nat = PRIM[tipo], PRIM[tipo]
            else:
                sub = calc(tipo)
                tam_el, nat = sub["tamanho"], sub["alinhamento"]
            a = min(nat, pack)
            off = (off + a - 1) // a * a
            ofs[campo] = off
            off += tam_el * n
            alinh = max(alinh, a)
        tam = (off + alinh - 1) // alinh * alinh
        feito[nome] = {"tamanho": tam, "alinhamento": alinh, "campos": ofs}
        return feito[nome]

    for nome in structs:
        calc(nome)
    return feito


def compara(servidor, cliente):
    so_srv = sorted(set(servidor) - set(cliente))
    div, iguais = [], 0
    for nome in sorted(set(servidor) & set(cliente)):
        c, s = cliente[nome], servidor[nome]
        if "erro" in c:
            div.append((nome, "erro no cliente: " + c["erro"]))
            continue
        problemas = []
        if c["tamanho"] != s["tamanho"]:
            problemas.append(f"tamanho {c['tamanho']} (cliente) contra {s['tamanho']} (servidor)")
        for campo, off in s["campos"].items():
            if campo in c["campos"] and c["campos"][campo] != off:
                problemas.append(f"{campo} em {c['campos'][campo]} contra {off}")
        faltam = [f for f in s["campos"] if f not in c["campos"]]
        if faltam:
            problemas.append("campos sem par no cliente: " + ", ".join(faltam[:4]))
        if problemas:
            div.append((nome, "; ".join(problemas)))
        else:
            iguais += 1
    return iguais, div, so_srv


def grava_texto(structs, lay, destino):
    """Formato para o teste dentro do navegador: nome;tamanho;campo,tipo,n,deslocamento;..."""
    with open(destino, "w") as f:
        for nome, (_, campos) in structs.items():
            partes = [f"{c},{t},{n},{lay[nome]['campos'][c]}" for t, c, n in campos]
            f.write(f"{nome};{lay[nome]['tamanho']};" + ";".join(partes) + "\n")


if __name__ == "__main__":
    est = le_servidor()
    srv = layout(est)
    if "--texto" in sys.argv:
        grava_texto(est, srv, sys.argv[sys.argv.index("--texto") + 1]); print("texto gravado"); sys.exit(0)
    arq = sys.argv[1] if len(sys.argv) > 1 else os.path.join(RAIZ, "derived/layout/cliente-editor.json")
    cli = {k: v for k, v in json.load(open(arq)).items() if not k.startswith("_")}
    iguais, div, so_srv = compara(srv, cli)
    print(f"servidor: {len(srv)} structs; cliente: {len(cli)} structs; em comum: {iguais + len(div)}")
    print(f"iguais: {iguais}; divergentes: {len(div)}; só no servidor: {len(so_srv)}")
    for nome, p in div[:60]:
        print(f"  DIVERGE {nome}: {p}")
