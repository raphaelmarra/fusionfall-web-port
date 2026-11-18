import sys, struct, json
sys.path.insert(0, "/Users/rm/Projects/fusionfall/scripts")
import unity25
sf = open("/Users/rm/Projects/fusionfall/derived/beta-20100104/main/mainData","rb").read()
v, tipos, objs = unity25.ler_serializado(sf)
h = struct.unpack(">IIII", sf[:16])
dados = h[3]
# endian: byte at total-meta
e = "<" if sf[h[1]-h[0]] == 0 else ">"
print("hdr", h, "endian", e, "classes", sorted(set(o[4] for o in objs)))
PRIM = {"int":"i","unsigned int":"I","SInt32":"i","UInt32":"I","float":"f","double":"d","bool":"?","char":"b","UInt8":"B","SInt8":"b","SInt16":"h","UInt16":"H","short":"h","unsigned short":"H","SInt64":"q","UInt64":"Q"}
def le(no, b, p):
    t = no["tipo"]
    if t in PRIM and not no["filhos"]:
        f = PRIM[t]; n = struct.calcsize(f)
        val = struct.unpack(e+f, b[p:p+n])[0]; p += n
    elif t == "string":
        n = struct.unpack(e+"i", b[p:p+4])[0]; p += 4
        val = b[p:p+n].decode("latin1"); p += n
        p = (p+3)&~3
    elif t == "vector" or (no["filhos"] and no["filhos"][0]["tipo"]=="Array"):
        arr = no["filhos"][0]
        n = struct.unpack(e+"i", b[p:p+4])[0]; p += 4
        el = arr["filhos"][1]
        if el["tipo"] in ("UInt8","char") and n > 64:
            val = f"<{n} bytes>"; p += n
        else:
            val = []
            for _ in range(n):
                x, p = le(el, b, p); val.append(x)
        if arr["meta"] & 0x4000 or no["meta"] & 0x4000: p = (p+3)&~3
    else:
        val = {}
        for f in no["filhos"]:
            x, p = le(f, b, p); val[f["nome"]] = x
    if no["meta"] & 0x4000: p = (p+3)&~3
    return val, p
want = [int(a) for a in sys.argv[1:]]
for pid, ini, tam, tid, cid in objs:
    if cid in want:
        b = sf[dados+ini:dados+ini+tam]
        try:
            val, p = le(tipos[tid], b, 0)
            print(f"== classe {cid} ({tipos[tid]['tipo']}) lido {p}/{tam}")
            texto = json.dumps(val, ensure_ascii=False, default=str); print(texto if __import__("os").environ.get("FF_COMPLETO") else texto[:6000])
        except Exception as ex:
            print("erro", cid, ex)
