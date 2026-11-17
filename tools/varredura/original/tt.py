"""Leitor por typetree (porte de client/Assets/Plugins/Leitor25/SerializedFile.cs) e classificação
das referências de textura dos materiais dos 42 bundles da última conversão."""
import os, sys, struct, lzma, json
from collections import Counter, defaultdict
RAIZ = "/Users/rm/Projects/fusionfall"
sys.path.insert(0, os.path.join(RAIZ, "scripts"))
import unity25

class SF:
    def __init__(s, data, nome):
        s.d = data; s.nome = nome
        meta, total, ver, doff = struct.unpack(">IIII", data[:16])
        p = total - meta
        s.be = data[p] != 0; p += 1
        s.e = ">" if s.be else "<"
        s.p = p
        s.tipos = {}
        nt = s.i32()
        for _ in range(nt):
            cid = s.i32(); n = s.no()
            s.tipos.setdefault(cid, n)
        no = s.i32(); s.objs = {}
        for _ in range(no):
            pid = s.i32(); off = s.u32() + doff; tam = s.u32(); tid = s.i32()
            cid = struct.unpack(s.e + "H", data[s.p:s.p+2])[0]; s.p += 4
            s.objs[pid] = (off, tam, tid, cid)
        ne = s.i32(); s.ext = []
        for _ in range(ne):
            s.cstr(); s.p += 20; s.ext.append(s.cstr())
    def i32(s):
        v = struct.unpack(s.e + "i", s.d[s.p:s.p+4])[0]; s.p += 4; return v
    def u32(s):
        v = struct.unpack(s.e + "I", s.d[s.p:s.p+4])[0]; s.p += 4; return v
    def cstr(s):
        f = s.d.index(b"\0", s.p); v = s.d[s.p:f].decode("latin1"); s.p = f + 1; return v
    def no(s):
        n = {"t": s.cstr(), "n": s.cstr()}
        n["sz"] = s.i32(); s.i32(); s.i32(); s.i32(); n["m"] = s.i32()
        n["c"] = [s.no() for _ in range(s.i32())]
        return n
    def tipo(s, pid):
        off, tam, tid, cid = s.objs[pid]
        return s.tipos.get(tid) or s.tipos.get(cid)
    def le(s, pid):
        t = s.tipo(pid)
        if t is None: return None
        r = R(s.d, s.objs[pid][0], s.e)
        return r.read(t)

FMT = {"SInt8": ("b",1), "UInt8": ("B",1), "char": ("B",1), "bool": ("?",1), "short": ("h",2), "SInt16": ("h",2),
       "unsigned short": ("H",2), "UInt16": ("H",2), "int": ("i",4), "SInt32": ("i",4), "unsigned int": ("I",4),
       "UInt32": ("I",4), "long long": ("q",8), "SInt64": ("q",8), "unsigned long long": ("Q",8), "UInt64": ("Q",8),
       "float": ("f",4), "double": ("d",8)}
class R:
    def __init__(r, d, p, e): r.d, r.p, r.e = d, p, e
    def al(r): r.p = (r.p + 3) & ~3
    def read(r, n):
        t = n["t"]
        if t in FMT:
            f, k = FMT[t]; v = struct.unpack(r.e + f, r.d[r.p:r.p+k])[0]; r.p += k
        elif t == "string":
            l = struct.unpack(r.e + "i", r.d[r.p:r.p+4])[0]; r.p += 4
            v = r.d[r.p:r.p+l].decode("utf8", "replace"); r.p += l; r.al()
        elif t == "TypelessData":
            l = struct.unpack(r.e + "i", r.d[r.p:r.p+4])[0]; r.p += 4 + l; v = None
        elif n["c"] and n["c"][0]["t"] == "Array":
            a = n["c"][0]; l = struct.unpack(r.e + "i", r.d[r.p:r.p+4])[0]; r.p += 4
            sub = a["c"][1]
            if sub["t"] in ("UInt8", "char", "SInt8"): r.p += l; v = None
            else: v = [r.read(sub) for _ in range(l)]
            if a["m"] & 0x4000: r.al()
        else:
            v = {c["n"]: r.read(c) for c in n["c"]}
        if n["m"] & 0x4000: r.al()
        return v

def carrega(bundles):
    idx = {}
    for l in open(os.path.join(RAIZ, "derived/beta-20100104/indice-bundles.tsv")):
        p = l.rstrip("\n").split("\t")
        if len(p) == 2: idx[p[0].lower()] = p[1]
    arqs = {}
    def abre(bundle):
        for nome, b in unity25.ler_unityweb(open(os.path.join(RAIZ, "game-assets/beta-20100104", bundle), "rb").read()):
            if nome.endswith(".dll"): continue
            try: arqs[nome.lower()] = SF(b, nome.lower())
            except Exception as x: print("falha", nome, x)
    for b in bundles: abre(b)
    return idx, arqs, abre
