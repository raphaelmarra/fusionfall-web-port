"""Confere o contrato de execução contra os inventários.

Cada ID dos inventários (tests/bench/2026-11-17-inventario/*.md, primeira coluna das tabelas) precisa
aparecer exatamente uma vez em docs/CONTRATO.md. Faixas como "A05–A12" contam cada ID da faixa.
Uso: python3 -I tools/contrato/confere.py   (sai com código 1 se houver divergência)"""
import os
import re
import sys
from collections import Counter

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
INVENTARIO = os.path.join(RAIZ, "tests/bench/2026-11-17-inventario")
CONTRATO = os.path.join(RAIZ, "docs/CONTRATO.md")
PREFIXOS = "ABCIJP"


def ids_do_inventario():
    ids = set()
    for nome in sorted(os.listdir(INVENTARIO)):
        if not nome.endswith(".md"):
            continue
        for linha in open(os.path.join(INVENTARIO, nome), encoding="utf-8"):
            m = re.match(rf"^\| ([{PREFIXOS}]\d{{2}}b?) \|", linha)
            if m:
                ids.add(m.group(1))
    return ids


def ids_do_contrato():
    texto = open(CONTRATO, encoding="utf-8").read()
    # a seção de emendas é histórico: cita IDs, mas não distribui itens em pacotes
    texto = texto.split("## 9. Emendas")[0]
    contagem = Counter()
    for a, b in re.findall(rf"\b([{PREFIXOS}]\d{{2}})[–-]([{PREFIXOS}]\d{{2}})\b", texto):
        if a[0] != b[0]:
            continue
        for n in range(int(a[1:]), int(b[1:]) + 1):
            contagem[f"{a[0]}{n:02d}"] += 1
    sem_faixas = re.sub(rf"\b[{PREFIXOS}]\d{{2}}[–-][{PREFIXOS}]\d{{2}}\b", " ", texto)
    for i in re.findall(rf"\b([{PREFIXOS}]\d{{2}}b?)\b", sem_faixas):
        contagem[i] += 1
    return contagem


def main():
    inv = ids_do_inventario()
    con = ids_do_contrato()
    faltam = sorted(inv - set(con))
    repetidos = sorted(i for i, n in con.items() if n > 1)
    estranhos = sorted(set(con) - inv)
    print(f"inventário: {len(inv)} itens; contrato: {len(con)} itens distintos")
    print(f"sem pacote: {len(faltam)} {' '.join(faltam)}")
    print(f"em mais de um lugar: {len(repetidos)} {' '.join(repetidos)}")
    print(f"no contrato e fora do inventário: {len(estranhos)} {' '.join(estranhos)}")
    sys.exit(1 if faltam or repetidos or estranhos else 0)


if __name__ == "__main__":
    main()
