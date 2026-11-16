"""Gera derived/<versao>/indice-bundles.tsv: nome interno (minúsculo) de cada arquivo
serializado -> bundle original que o contém. O importador do Unity usa o índice para
resolver referências externas (PPtr com m_FileID > 0) sem abrir todos os bundles.
Uso: python3 -I scripts/indexar-bundles.py [versao]"""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import unity25  # noqa: E402

raiz = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ver = sys.argv[1] if len(sys.argv) > 1 else "beta-20100104"
origem, linhas = f"{raiz}/game-assets/{ver}", []
for f in sorted(os.listdir(origem)):
    for nome, _ in unity25.ler_unityweb(open(os.path.join(origem, f), "rb").read()):
        if not nome.endswith(".dll"):
            linhas.append(f"{nome.lower()}\t{f}")
os.makedirs(f"{raiz}/derived/{ver}", exist_ok=True)
open(f"{raiz}/derived/{ver}/indice-bundles.tsv", "w").write("\n".join(linhas) + "\n")
print(len(linhas), "entradas")
