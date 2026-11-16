"""Decifra uma gravação do websockify (--record) de uma sessão de login do
FusionFall e lista o tipo de cada pacote nos dois sentidos.
Uso: python3 -I robo/py/ler-gravacao.py <arquivo>"""
import ast, re, struct, sys

CHAVE = b"m@rQn~W#"
NOMES = {0x12000001: "CL2LS_REQ_LOGIN", 0x1200000c: "CL2LS_REP_LIVE_CHECK", 0x21000001: "LS2CL_REP_LOGIN_SUCC",
         0x21000002: "LS2CL_REP_LOGIN_FAIL", 0x21000016: "LS2CL_REQ_LIVE_CHECK"}

def nova_chave(t, a, b):
    k = struct.unpack("<Q", CHAVE)[0]
    return struct.pack("<Q", (k * ((t * (a + 1) * (b + 1)) % 2**64)) % 2**64)

def decifra(c, chave):
    c = bytearray(c); n = len(c); e = (n % 5) * 2 + 8; num = num3 = 0
    while num + e <= n:
        x, y = num + num3, num + (e - 1 - num3); c[x], c[y] = c[y], c[x]; num += e; num3 += 1
        if num3 > e / 2: num3 = 0
    return bytes(b ^ chave[i % 8] for i, b in enumerate(c))

texto = open(sys.argv[1], encoding="latin-1").read()
quadros = [ast.literal_eval(m) for m in re.findall(r"^('.*'),?$", texto, re.M)]
buf = {"cliente": b"", "servidor": b""}; chave = {"cliente": CHAVE, "servidor": CHAVE}
for q in quadros:
    m = re.match(r"([{}])(\d+)[{}](.*)", q, re.S)
    if not m: continue
    lado = "servidor" if m.group(1) == "{" else "cliente"
    buf[lado] += m.group(3).encode("latin-1")
    while len(buf[lado]) >= 4 and len(buf[lado]) >= 4 + struct.unpack("<I", buf[lado][:4])[0]:
        n = struct.unpack("<I", buf[lado][:4])[0]; corpo = decifra(buf[lado][4:4 + n], chave[lado]); buf[lado] = buf[lado][4 + n:]
        tipo = struct.unpack("<I", corpo[:4])[0]
        print(f"{lado:8s} {NOMES.get(tipo, hex(tipo)):24s} {n} bytes")
        if tipo == 0x21000001:
            cc, slot, t = corpo[4], corpo[5], struct.unpack("<Q", corpo[8:16])[0]
            chave["cliente"] = chave["servidor"] = nova_chave(t, cc + 1, slot + 1)
