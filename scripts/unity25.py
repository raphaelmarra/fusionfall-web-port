"""Leitura mínima dos arquivos do Unity 2.5 do FusionFall (beta-20100104):
contêiner UnityWeb (LZMA) e arquivo serializado versão 6 (tabela de tipos e
tabela de objetos). Só lê; não grava nada."""
import lzma
import struct


def ler_unityweb(dados):
    """Devolve [(nome, bytes)] dos arquivos internos de um bundle UnityWeb."""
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


class _Leitor:
    def __init__(self, b, p=0, e=">"):
        self.b, self.p, self.e = b, p, e

    def _u(self, f, n):
        v = struct.unpack(self.e + f, self.b[self.p:self.p + n])[0]
        self.p += n
        return v

    def i32(self):
        return self._u("i", 4)

    def u32(self):
        return self._u("I", 4)

    def u16(self):
        return self._u("H", 2)

    def cstr(self):
        fim = self.b.index(b"\0", self.p)
        v = self.b[self.p:fim].decode("latin1")
        self.p = fim + 1
        return v


def _no(r):
    """Nó de typetree no formato antigo (versão 6): tipo, nome, tamanho,
    índice, é-array, versão, meta-flag e filhos."""
    tipo, nome = r.cstr(), r.cstr()
    tamanho, _indice, _array, _versao, meta = r.i32(), r.i32(), r.i32(), r.i32(), r.i32()
    filhos = [_no(r) for _ in range(r.i32())]
    return {"tipo": tipo, "nome": nome, "tamanho": tamanho, "meta": meta, "filhos": filhos}


def ler_serializado(sf):
    """Devolve (versao, tipos, objetos). tipos: {class_id: typetree};
    objetos: [(path_id, inicio, tamanho, type_id, class_id)]. Na versão 6 os
    metadados ficam no fim do arquivo, depois de um byte de endianness."""
    h = _Leitor(sf)
    meta, total, versao, _dados = h.u32(), h.u32(), h.u32(), h.u32()
    if versao != 6:
        raise ValueError(f"arquivo serializado v{versao}; só a v6 foi verificada")
    p = total - meta
    for e in ("<", ">") if sf[p] == 0 else (">", "<"):
        try:
            r = _Leitor(sf, p + 1, e)
            nt = r.i32()
            if not 0 <= nt < 5000:
                continue
            tipos = {}
            for _ in range(nt):
                cid = r.i32()
                tipos[cid] = _no(r)
            no = r.i32()
            if not 0 <= no < 10_000_000:
                continue
            objetos = []
            for _ in range(no):
                pid, ini, tam, tid, cid = r.i32(), r.u32(), r.u32(), r.i32(), r.u16()
                r.u16()  # is_destroyed
                objetos.append((pid, ini, tam, tid, cid))
            return versao, tipos, objetos
        except (struct.error, ValueError, IndexError, UnicodeDecodeError):
            continue
    raise ValueError("tabela de tipos ou de objetos ilegível")
