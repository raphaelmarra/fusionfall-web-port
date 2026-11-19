"""Aplica a correção da água (ffWater) e da névoa (terreno aditivo e shadow) em client/Assets/ShadersOriginais.

Rode SÓ com o Unity parado. Idempotente: arquivo já igual à saída é pulado; arquivo diferente do estado esperado
(nem «antes» nem «depois») faz o script parar sem copiar nada.

Uso:
  python3 -I derived/pendente/shaders/aplica.py --preparar     # lê base/, saida/, manual/ e o cliente; grava manifesto.json
  python3 -I derived/pendente/shaders/aplica.py                # aplica em client/Assets/ShadersOriginais
  python3 -I derived/pendente/shaders/aplica.py --destino DIR  # aplica numa cópia (teste)

Lista de cópia (gerada, sem lista à mão): arquivos de saida/ que diferem de base/ (saída do tradutor antes desta
mudança) e existem no cliente, mais manual/shadow.shader (shader escrito à mão). Arquivos do cliente com edição
manual fora do tradutor (tangent na grama, Dependency no Lightmap-FirstPass) não entram, porque a saída deles não muda.
"""
import hashlib
import json
import os
import shutil
import sys

AQUI = os.path.dirname(os.path.abspath(__file__))
RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(AQUI)))
CLIENTE = os.path.join(RAIZ, "client/Assets/ShadersOriginais")
MANIFESTO = os.path.join(AQUI, "manifesto.json")
MANUAIS = {"shadow.shader": "manual/shadow.shader"}

# Diferenças que o atualizador do Unity fez no cliente ao importar a saída antiga do tradutor (não são edição manual).
ATUALIZADOR = [
    ("#warning Upgrade NOTE: SubShader commented out because of manual shader assembly\n/*Subshader", "Subshader"),
    ("}*/", "}"),
    ("/* Upgrade NOTE: commented out, possibly part of old style per-pixel lighting: Blend AppSrcAdd AppDstAdd */",
     "Blend AppSrcAdd AppDstAdd"),
]


def sha(caminho):
    return hashlib.sha256(open(caminho, "rb").read()).hexdigest() if os.path.exists(caminho) else None


def ler(caminho):
    return open(caminho, encoding="utf-8").read()


def preparar():
    base, saida = os.path.join(AQUI, "base"), os.path.join(AQUI, "saida")
    itens, erros = [], []
    for nome in sorted(os.listdir(saida)):
        if ler(os.path.join(saida, nome)) == ler(os.path.join(base, nome)):
            continue
        cli = os.path.join(CLIENTE, nome)
        if not os.path.exists(cli):
            print(f"fora  {nome} (não existe no cliente)")
            continue
        texto = ler(cli)
        for depois, antes in ATUALIZADOR:
            texto = texto.replace(depois, antes)
        if texto != ler(os.path.join(base, nome)):
            erros.append(f"{nome}: o cliente difere da saída antiga do tradutor além do atualizador do Unity")
            continue
        itens.append({"nome": nome, "fonte": "saida/" + nome})
    for nome, fonte in MANUAIS.items():
        itens.append({"nome": nome, "fonte": fonte})
    if erros:
        sys.exit("ERRO\n" + "\n".join(erros))
    for it in itens:
        it["sha_antes"] = sha(os.path.join(CLIENTE, it["nome"]))
        it["sha_depois"] = sha(os.path.join(AQUI, it["fonte"]))
        print(f"lista {it['nome']}  ← {it['fonte']}")
    json.dump(itens, open(MANIFESTO, "w"), indent=1, ensure_ascii=False)
    print(f"{len(itens)} arquivo(s) em {MANIFESTO}")


def aplicar(destino):
    itens = json.load(open(MANIFESTO))
    plano, erros = [], []
    for it in itens:
        fonte, alvo = os.path.join(AQUI, it["fonte"]), os.path.join(destino, it["nome"])
        if sha(fonte) != it["sha_depois"]:
            erros.append(f"{it['fonte']}: mudou depois do --preparar")
        atual = sha(alvo)
        if atual == it["sha_depois"]:
            print(f"igual {it['nome']} (já aplicado)")
        elif atual == it["sha_antes"]:
            plano.append((fonte, alvo))
        else:
            erros.append(f"{it['nome']}: estado inesperado no destino (sha {atual})")
    if erros:
        sys.exit("ERRO, nada copiado:\n" + "\n".join(erros))
    for fonte, alvo in plano:
        shutil.copyfile(fonte, alvo)
        assert sha(alvo) == sha(fonte)   # leitura de volta
        print(f"copia {os.path.basename(alvo)}")
    print(f"{len(plano)} copiado(s), {len(itens) - len(plano)} já iguais")


if __name__ == "__main__":
    args = sys.argv[1:]
    if "--preparar" in args:
        preparar()
    else:
        aplicar(args[args.index("--destino") + 1] if "--destino" in args else CLIENTE)
