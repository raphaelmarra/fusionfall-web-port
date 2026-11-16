"""Extrai os arquivos internos do main.unity3d (DLLs do cliente, mainData,
sharedassets0.assets) para derived/<versao>/main/ e grava um manifesto com o
SHA-256 da origem e de cada arquivo extraído. O original não é alterado.
Uso: python3 -I scripts/extrair-main.py [versao]   (padrão: beta-20100104)"""
import hashlib, json, lzma, os, struct, sys

raiz = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ver = sys.argv[1] if len(sys.argv) > 1 else "beta-20100104"
origem = f"{raiz}/game-assets/{ver}/main.unity3d"
destino = f"{raiz}/derived/{ver}/main"


def sha(b):
    return hashlib.sha256(b).hexdigest()


def ler_unityweb(dados):
    """Formato UnityWeb do Unity 2.x: cabeçalho de 0x40 bytes e um bloco LZMA
    com um diretório [u32 n][nome\\0, u32 offset, u32 tamanho]."""
    if not dados.startswith(b"UnityWeb\0"):
        raise ValueError("não é UnityWeb")
    bruto = lzma.LZMADecompressor(format=lzma.FORMAT_ALONE).decompress(dados[0x40:])
    n = struct.unpack(">I", bruto[:4])[0]
    p, itens = 4, []
    for _ in range(n):
        fim = bruto.index(b"\0", p)
        nome = bruto[p:fim].decode()
        off, tam = struct.unpack(">II", bruto[fim + 1:fim + 9])
        p = fim + 9
        itens.append((nome, bruto[off:off + tam]))
    return itens


def main():
    dados = open(origem, "rb").read()
    oficial = json.load(open(f"{raiz}/vendor/OpenFusionLauncher/resources/defaults/versions/{ver}.json"))
    h_origem = sha(dados)
    if h_origem != oficial["main_file_info"]["hash"]:
        sys.exit(f"hash do main.unity3d diverge do manifesto oficial: {h_origem}")
    os.makedirs(destino, exist_ok=True)
    manifesto = {"origem": "game-assets/%s/main.unity3d" % ver, "sha256_origem": h_origem, "arquivos": {}}
    for nome, conteudo in ler_unityweb(dados):
        with open(os.path.join(destino, nome), "wb") as f:
            f.write(conteudo)
        manifesto["arquivos"][nome] = {"sha256": sha(conteudo), "bytes": len(conteudo)}
    with open(os.path.join(destino, "manifesto.json"), "w") as f:
        json.dump(manifesto, f, indent=2, sort_keys=True)
    print(f"{len(manifesto['arquivos'])} arquivos em {destino}")


if __name__ == "__main__":
    main()
