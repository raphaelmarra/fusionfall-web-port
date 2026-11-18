"""Portão P0, lado do código: todo caminho de asset que o código do jogo pede por texto, conferido contra os caminhos
(m_Container) de TODOS os bundles originais. Diz quais pedidos (a) existem no original e em qual grupo de bundles,
(b) não existem em nenhum bundle (o original também recebia nulo, ou o nome é montado em execução).
Uso: python3 -I tools/cobertura/requisicoes.py [saida_dir]"""
import os
import re
import sys
from collections import defaultdict

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
sys.path.insert(0, os.path.join(RAIZ, "tools/varredura/original"))
import le25  # noqa: E402

CODIGO = [os.path.join(RAIZ, "client/Assets/Scripts/FusionFall"), os.path.join(RAIZ, "client/Assets/Plugins/FusionFall")]
EXT = r"(?:prefab|mat|asset|dds|tga|png|jpg|tif|wav|ogg|mp3|kfm|nif|txt|fbx|anim|unity|shader|controller|ttf|mesh|obj)"
# literal que parece caminho de asset: tem barra ou extensão conhecida
RE_LIT = re.compile(r'"([^"\\\n]{3,200})"')
RE_ASSET = re.compile(r"^(?:[\w\-. \[\]()]+/)+[\w\-. \[\]()]+$|^[\w\-. \[\]()]+\." + EXT + "$", re.I)
CHAMADAS = ("AssetLoader.Load", "Resources.Load", "LoadAsync", "ResourceLocator", "LoadWWW", "Instantiate", "LoadAll", ".Contains(")


def container_original():
    caminhos = defaultdict(set)   # caminho minúsculo → {arquivo de recurso}
    for arq, f in le25.todos():
        for pid, (ini, tam, tid, cid) in f["objs"].items():
            if cid != 142:
                continue
            v = le25.le(f, pid)
            if not v:
                continue
            for it in v.get("m_Container", []):
                caminhos[it["first"].lower()].add(arq)
    return caminhos


def literais_do_codigo():
    achados = defaultdict(set)   # literal → {arquivo:linha}
    for base in CODIGO:
        for raiz, _, nomes in os.walk(base):
            if "/Compat" in raiz:
                continue
            for n in nomes:
                if not n.endswith(".cs"):
                    continue
                p = os.path.join(raiz, n)
                for i, linha in enumerate(open(p, encoding="utf-8", errors="replace"), 1):
                    if not any(c in linha for c in CHAMADAS):
                        continue
                    for m in RE_LIT.finditer(linha):
                        lit = m.group(1).strip()
                        if RE_ASSET.match(lit) and not lit.startswith(("http", "Assets/", "UnityEngine")):
                            achados[lit].add(f"{os.path.relpath(p, RAIZ)}:{i}")
    return achados


def main():
    saida = sys.argv[1] if len(sys.argv) > 1 else os.path.join(RAIZ, "tests/bench/2026-11-18-cobertura")
    os.makedirs(saida, exist_ok=True)
    caminhos = container_original()
    lits = literais_do_codigo()
    existem, sem = [], []
    for lit, onde in sorted(lits.items()):
        k = lit.lower()
        hits = caminhos.get(k) or caminhos.get(k.rsplit(".", 1)[0] if "." in k.rsplit("/", 1)[-1] else k)
        if hits:
            existem.append((lit, sorted(hits)[:3], sorted(onde)[0]))
        else:
            sem.append((lit, sorted(onde)[0]))
    with open(os.path.join(saida, "requisicoes.tsv"), "w", encoding="utf-8") as f:
        f.write("literal\tem bundles\tonde o código pede\n")
        for lit, h, o in existem:
            f.write(f"{lit}\t{','.join(h)}\t{o}\n")
        for lit, o in sem:
            f.write(f"{lit}\t(nenhum bundle)\t{o}\n")
    print(f"{len(caminhos)} caminhos nos bundles originais; {len(lits)} literais de asset no código: {len(existem)} existem, {len(sem)} sem bundle")
    for lit, o in sem[:40]:
        print(f"  sem bundle: {lit}  ({o})")


if __name__ == "__main__":
    main()
