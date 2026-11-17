PRIM = {"int":"i","unsigned int":"I","SInt32":"i","UInt32":"I","float":"f","double":"d","bool":"?","char":"b","UInt8":"B","SInt8":"b","SInt16":"h","UInt16":"H","short":"h","unsigned short":"H","SInt64":"q","UInt64":"Q"}
def le(no, b, p, e):
    t = no["tipo"]
    if t in PRIM and not no["filhos"]:
        f = PRIM[t]; n = struct.calcsize(f); val = struct.unpack(e+f, b[p:p+n])[0]; p += n
    elif t == "string":
        n = struct.unpack(e+"i", b[p:p+4])[0]; p += 4; val = b[p:p+n].decode("latin1"); p = (p+n+3)&~3
    elif no["filhos"] and no["filhos"][0]["tipo"]=="Array":
        arr = no["filhos"][0]; n = struct.unpack(e+"i", b[p:p+4])[0]; p += 4; el = arr["filhos"][1]; val=[]
        for _ in range(n):
            x, p = le(el, b, p, e); val.append(x)
        if arr["meta"] & 0x4000: p = (p+3)&~3
    else:
        val = {}
        for f in no["filhos"]:
            x, p = le(f, b, p, e); val[f["nome"]] = x
    if no["meta"] & 0x4000: p = (p+3)&~3
    return val, p
