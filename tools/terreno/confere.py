"""Confere o terreno de cada tile convertido contra o original do Unity 2.5.

Uso (da raiz do projeto):
    .venv/bin/python -I tools/terreno/confere.py <perfil> [raiz_dos_bundles] [pasta_de_saida]
    perfil: scripts/migracao/<perfil>.env (variável FF_TILES)
    raiz_dos_bundles: padrão derived/webgl-trabalho/bundles (contém mundo/map_xx_yy e map_xx_yy.unity3d)
    pasta_de_saida: padrão tests/bench/<data>-terreno; recebe terreno-resumo.txt e terreno/<tile>.tsv

Campos conferidos por tile (uma coluna cada no terreno.tsv):
    alturas   resolução, escala e hash das alturas (original coluna-maior x*H+z, Unity 6 linha-maior z*W+x)
    camadas   número de camadas, tileSize e nome da textura de cada camada (ordem de m_TerrainLayers)
    alfa      pesos recalculados pela regra de S5Tile.Terreno (modo 0 aditivo; grupos de modo 1 por cima),
              tolerância 1/255 por pixel, bytes crus do mip 0
    grama     tufos por protótipo (original: numberOfObjects por patch; Unity 6: coverage por patch);
              com a mesma grade, também a posição de cada tufo (patch a*P+b, amostra [z][x])
    ajustes   os 8 campos do componente Terrain que S5Tile.Script copia (m_SplatMapDistance e pares)
Saída: 0 todos passam; 1 algum diverge; 2 erro de execução.
Só lê. Nada em game-assets/ ou nos bundles é alterado."""
import collections
import datetime
import hashlib
import os
import re
import struct
import sys

import numpy as np
import UnityPy

RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../.."))
sys.path.insert(0, os.path.join(RAIZ, "scripts"))
import unity25  # noqa: E402  (leitor do contêiner UnityWeb do projeto)

ORIGINAL = os.path.join(RAIZ, "game-assets/beta-20100104")
INDICE = os.path.join(RAIZ, "derived/beta-20100104/indice-bundles.tsv")
HEIGHT_DIV = 32766.0
AJUSTES = ["m_SplatMapDistance", "m_HeightmapPixelError", "m_DetailObjectDistance", "m_TreeDistance",
           "m_TreeBillboardDistance", "m_TreeCrossFadeLength", "m_TreeMaximumFullLODCount", "m_HeightmapMaximumLOD"]

# ---------------------------------------------------------------- leitor do original (serializado v6)
# Variante do tools/varredura/original/le25.py que devolve os bytes reais de TypelessData e de arrays de 8 bits.


class _No:
    __slots__ = ("t", "n", "meta", "c")


def _no(b, p, f):
    def cs(p):
        e = b.index(b"\0", p)
        return b[p:e].decode("latin1"), e + 1
    x = _No()
    x.t, p = cs(p)
    x.n, p = cs(p)
    _, _, _, _, x.meta = struct.unpack(f + "5i", b[p:p + 20])
    p += 20
    nc = struct.unpack(f + "i", b[p:p + 4])[0]
    p += 4
    x.c = []
    for _ in range(nc):
        ch, p = _no(b, p, f)
        x.c.append(ch)
    return x, p


def _parse(sf):
    meta, total, _ver, doff = struct.unpack(">4I", sf[:16])
    p = total - meta
    f = ">" if sf[p] != 0 else "<"
    p += 1
    nt = struct.unpack(f + "i", sf[p:p + 4])[0]
    p += 4
    tipos = {}
    for _ in range(nt):
        cid = struct.unpack(f + "i", sf[p:p + 4])[0]
        p += 4
        t, p = _no(sf, p, f)
        tipos.setdefault(cid, t)
    no = struct.unpack(f + "i", sf[p:p + 4])[0]
    p += 4
    objs = {}
    for _ in range(no):
        pid, ini, tam, tid = struct.unpack(f + "iIIi", sf[p:p + 16])
        p += 16
        cid = struct.unpack(f + "H", sf[p:p + 2])[0]
        p += 4
        objs[pid] = (ini + doff, tam, tid, cid)
    ne = struct.unpack(f + "i", sf[p:p + 4])[0]
    p += 4
    ext = []
    for _ in range(ne):
        e = sf.index(b"\0", p)
        p = e + 1 + 20
        e = sf.index(b"\0", p)
        ext.append(sf[p:e].decode("latin1"))
        p = e + 1
    return {"data": sf, "f": f, "tipos": tipos, "objs": objs, "ext": ext}


_FMT = {"SInt8": "b", "UInt8": "B", "char": "B", "bool": "?", "short": "h", "SInt16": "h", "unsigned short": "H",
        "UInt16": "H", "int": "i", "SInt32": "i", "unsigned int": "I", "UInt32": "I", "long long": "q", "SInt64": "q",
        "unsigned long long": "Q", "UInt64": "Q", "float": "f", "double": "d"}


def _rd(d, pos, n, f):
    if n.t in _FMT:
        k = _FMT[n.t]
        s = struct.calcsize(k)
        v = struct.unpack(f + k, d[pos:pos + s])[0]
        pos += s
    elif n.t == "string":
        ln = struct.unpack(f + "i", d[pos:pos + 4])[0]
        pos += 4
        v = d[pos:pos + ln].decode("utf8", "replace")
        pos = (pos + ln + 3) & ~3
    elif n.t == "TypelessData":
        ln = struct.unpack(f + "i", d[pos:pos + 4])[0]
        pos += 4
        v = bytes(d[pos:pos + ln])
        pos += ln
    elif n.c and n.c[0].t == "Array":
        a = n.c[0]
        ln = struct.unpack(f + "i", d[pos:pos + 4])[0]
        pos += 4
        sub = a.c[1]
        if sub.t in ("UInt8", "char", "SInt8"):
            v = bytes(d[pos:pos + ln])
            pos += ln
        elif sub.t in _FMT and not sub.c:
            k = _FMT[sub.t]
            v = np.frombuffer(d, dtype=np.dtype(k).newbyteorder(f), count=ln, offset=pos)
            pos += ln * struct.calcsize(k)
        else:
            v = []
            for _ in range(ln):
                x, pos = _rd(d, pos, sub, f)
                v.append(x)
        if a.meta & 0x4000:
            pos = (pos + 3) & ~3
    else:
        v = {}
        for c in n.c:
            v[c.n], pos = _rd(d, pos, c, f)
    if n.meta & 0x4000:
        pos = (pos + 3) & ~3
    return v, pos


class Original:
    """Arquivos internos dos bundles UnityWeb, resolvidos pelo índice nome interno -> bundle."""

    def __init__(self):
        self.indice = {}
        for linha in open(INDICE, encoding="utf-8"):
            p = linha.rstrip("\n").split("\t")
            if len(p) == 2:
                self.indice[p[0].lower()] = p[1]
        self.cache = {}

    def arquivo(self, interno):
        interno = os.path.basename(interno).lower()
        if interno in self.cache:
            return self.cache[interno]
        b = self.indice.get(interno)
        if not b:
            self.cache[interno] = None
            return None
        for n, sf in unity25.ler_unityweb(open(os.path.join(ORIGINAL, b), "rb").read()):
            if n.endswith(".dll"):
                continue
            try:
                x = _parse(sf)
                x["nome"] = n.lower()
            except Exception:
                x = None
            self.cache[n.lower()] = x
        return self.cache.get(interno)

    def le(self, arq, pid):
        ini, _tam, tid, cid = arq["objs"][pid]
        t = arq["tipos"].get(tid) or arq["tipos"].get(cid)
        if t is None:
            raise ValueError(f"sem typetree para a classe {cid} em {arq['nome']}")
        return _rd(arq["data"], ini, t, arq["f"])[0]

    def resolve(self, dono, pp):
        fid, pid = pp["m_FileID"], pp["m_PathID"]
        if pid == 0:
            return None, None
        alvo = dono if fid == 0 else (self.arquivo(dono["ext"][fid - 1]) if fid - 1 < len(dono["ext"]) else None)
        if alvo is None or pid not in alvo["objs"]:
            return None, None
        return alvo, pid

    def nome_textura(self, dono, pp):
        a, pid = self.resolve(dono, pp)
        return None if a is None else self.le(a, pid).get("m_Name")


def rgba32(w, h, fmt, d):
    """Mesmo resultado de Leitor25/TextureDecoder.ToRGBA32 para os formatos sem compressão dos mapas de alfa."""
    n = w * h
    if fmt == 4:
        return np.frombuffer(d, np.uint8, n * 4).reshape(h, w, 4)
    if fmt == 5:
        return np.frombuffer(d, np.uint8, n * 4).reshape(h, w, 4)[:, :, [1, 2, 3, 0]]
    if fmt == 3:
        a = np.frombuffer(d, np.uint8, n * 3).reshape(h, w, 3)
        return np.concatenate([a, np.full((h, w, 1), 255, np.uint8)], 2)
    if fmt == 1:
        o = np.full((h, w, 4), 255, np.uint8)
        o[:, :, 3] = np.frombuffer(d, np.uint8, n).reshape(h, w)
        return o
    raise ValueError(f"formato de textura {fmt} não tratado no mapa de alfa")


def le_original(org, tile):
    """Devolve dict com o terreno original do tile, ou None se a cena não tem terreno."""
    cena = org.arquivo("buildplayer-" + tile.lower())
    if cena is None:
        raise ValueError(f"cena original buildplayer-{tile} ausente no índice")
    mb = None
    for pid, (_i, _t, tid, cid) in cena["objs"].items():
        if cid != 114:
            continue
        t = cena["tipos"].get(tid) or cena["tipos"].get(cid)
        if t is not None and any(c.n == "m_TerrainData" for c in t.c):
            if mb is not None:
                raise ValueError("mais de um componente Terrain na cena original")
            mb = org.le(cena, pid)
    if mb is None:
        return None
    arq, pid = org.resolve(cena, mb["m_TerrainData"])
    if arq is None:
        raise ValueError("m_TerrainData do original não resolve")
    td = org.le(arq, pid)
    hm, sd, dd = td["m_Heightmap"], td["m_SplatDatabase"], td["m_DetailDatabase"]
    W, H = hm["m_Width"], hm["m_Height"]
    alturas = np.asarray(hm["m_Heights"]).astype(np.int64).reshape(W, H).T  # [z, x]
    camadas = []
    for s in sd["m_Splats"]:
        ts = s.get("tileSize")
        tx, ty = (ts["x"], ts["y"]) if isinstance(ts, dict) else (0.0, 0.0)
        camadas.append({"textura": org.nome_textura(arq, s["texture"]), "tile": (tx if tx > 0 else 15.0, ty if ty > 0 else 15.0),
                        "modo": s.get("mode", 0)})
    alfas = []
    for pp in sd["m_AlphaTextures"]:
        a, apid = org.resolve(arq, pp)
        if a is None:
            alfas.append(None)
            continue
        t = org.le(a, apid)
        alfas.append(rgba32(t["m_Width"], t["m_Height"], t["m_TextureFormat"], t["image data"]))
    return {"nome": td["m_Name"], "W": W, "H": H, "escala": (hm["m_Scale"]["x"], hm["m_Scale"]["y"], hm["m_Scale"]["z"]),
            "alturas": alturas, "camadas": camadas, "alfas": alfas, "res": sd["m_AlphamapResolution"],
            "P": dd["m_PatchCount"], "S": dd["m_PatchSamples"], "nprot": len(dd["m_DetailPrototypes"]),
            "patches": [(p["layerIndices"], p["numberOfObjects"]) for p in dd["m_Patches"]],
            "ajustes": {k: mb.get(k) for k in AJUSTES}}


def pesos_esperados(o):
    """Regra de S5Tile.Terreno: devolve float [res, res, nl] ou None se o conversor não chama SetAlphamaps."""
    nl, res, px = len(o["camadas"]), o["res"], o["alfas"]
    if not (nl > 0 and len(px) > 0 and res > 0):
        return None
    al = np.zeros((res, res, nl), np.float64)
    idx = np.arange(res)
    for l in range(nl):
        ti, ch = l // 4, l % 4
        if ti < len(px) and px[ti] is not None:
            lh, lw = px[ti].shape[:2]
            sx = np.minimum(idx * lw // res, lw - 1)
            sy = np.minimum(idx * lh // res, lh - 1)
            al[:, :, l] = px[ti][sy][:, sx, ch] / 255.0
    modos = [c["modo"] for c in o["camadas"]]
    w = np.where(np.array(modos) == 0, al, 0.0)
    for g0 in range(0, nl, 4):
        if modos[g0] != 1:
            continue
        A = [al[:, :, g0 + k] if g0 + k < nl else np.zeros((res, res)) for k in range(4)]
        r, g, b, a = A
        s = np.minimum(1.0, r + g + b + a)
        w *= (1 - s)[:, :, None]
        wk = [(1 - g) * (1 - b) * (1 - a), g * (1 - b) * (1 - a), b * (1 - a), a]
        for k in range(4):
            if g0 + k < nl:
                w[:, :, g0 + k] += s * wk[k]
    return w


def tufos_original(o):
    """Por protótipo: total e grade [linha z, coluna x] na resolução P*S (orientação de S5Tile.Terreno)."""
    P, S, n = o["P"], o["S"], o["nprot"]
    grade = np.zeros((n, P * S, P * S), np.int64)
    for i, (li, cnt) in enumerate(o["patches"]):
        if not li or not cnt:
            continue
        a, b = i // P, i % P
        c = np.frombuffer(cnt, np.uint8)
        for slot, proto in enumerate(li):
            if proto >= n:
                continue
            grade[proto, a * S:(a + 1) * S, b * S:(b + 1) * S] += c[slot * S * S:(slot + 1) * S * S].reshape(S, S)
    return grade


# ---------------------------------------------------------------- leitor do convertido (Unity 6, UnityPy)

class Convertido:
    def __init__(self, raiz):
        self.raiz = raiz
        self.envs = collections.OrderedDict()   # bundle -> env (LRU)
        self.cab = {}                           # nome CAB minúsculo -> SerializedFile
        self.nomes = {}                         # (cab, pathid) -> m_Name

    def env(self, rel):
        if rel in self.envs:
            self.envs.move_to_end(rel)
            return self.envs[rel]
        e = UnityPy.load(os.path.join(self.raiz, rel))
        for f in e.files.values():
            for n, sf in getattr(f, "files", {}).items():
                if hasattr(sf, "objects"):
                    self.cab[n.lower()] = sf
        self.envs[rel] = e
        while len(self.envs) > 24:
            self.envs.popitem(last=False)
        return e

    def nome(self, sf, pp, deps):
        fid, pid = pp["m_FileID"], pp["m_PathID"]
        if pid == 0:
            return None
        if fid == 0:
            alvo = sf
        else:
            cab = os.path.basename(sf.externals[fid - 1].path).lower()
            chave = (cab, pid)
            if chave in self.nomes:
                return self.nomes[chave]
            if cab not in self.cab:
                for d in deps:
                    self.env(d)
            alvo = self.cab.get(cab)
            if alvo is None:
                return "(dependência ausente)"
        ob = alvo.objects.get(pid)
        v = None if ob is None else ob.peek_name()
        if fid:
            self.nomes[(os.path.basename(sf.externals[fid - 1].path).lower(), pid)] = v
        return v


def le_convertido(cv, tile):
    t = tile.lower()
    rel = f"mundo/{t}"
    if not os.path.exists(os.path.join(cv.raiz, rel)):
        return None, f"bundle {rel} ausente"
    e = UnityPy.load(os.path.join(cv.raiz, rel))
    tds = [o for o in e.objects if o.type.name == "TerrainData"]
    ab = [o for o in e.objects if o.type.name == "AssetBundle"]
    deps = ["mundo/" + d.split("/", 1)[1] if d.startswith("mundo/") else d for d in ab[0].read_typetree()["m_Dependencies"]] if ab else []
    if not tds:
        return None, "sem TerrainData no bundle"
    if len(tds) > 1:
        return None, f"{len(tds)} TerrainData no bundle"
    ob = tds[0]
    sf = ob.assets_file
    td = ob.read_typetree()
    hm, sd, dd = td["m_Heightmap"], td["m_SplatDatabase"], td["m_DetailDatabase"]
    R = hm["m_Resolution"]
    alturas = np.asarray(hm["m_Heights"], np.int64).reshape(R, R)  # [z, x]
    camadas = []
    for pp in sd["m_TerrainLayers"]:
        lo = sf.objects.get(pp["m_PathID"]) if pp["m_FileID"] == 0 else None
        if lo is None:
            camadas.append({"textura": "(camada externa ou ausente)", "tile": (None, None)})
            continue
        lt = lo.read_typetree()
        camadas.append({"textura": cv.nome(sf, lt["m_DiffuseTexture"], deps), "tile": (lt["m_TileSize"]["x"], lt["m_TileSize"]["y"])})
    alfas = []
    for pp in sd["m_AlphaTextures"]:
        to = sf.objects.get(pp["m_PathID"]) if pp["m_FileID"] == 0 else None
        if to is None:
            alfas.append(None)
            continue
        tx = to.read()
        fmt = getattr(tx.m_TextureFormat, "value", tx.m_TextureFormat)
        if fmt != 4:
            raise ValueError(f"SplatAlpha em formato {tx.m_TextureFormat}, esperado RGBA32")
        w, h = tx.m_Width, tx.m_Height
        alfas.append(np.frombuffer(tx.image_data, np.uint8, w * h * 4).reshape(h, w, 4))
    P, S = dd["m_PatchCount"], dd["m_PatchSamples"]
    n = len(dd["m_DetailPrototypes"])
    grade = np.zeros((n, P * S, P * S), np.int64)
    for i, p in enumerate(dd["m_Patches"]):
        li, cov = p["layerIndices"], p["coverage"]
        if not li:
            continue
        a, b = i // P, i % P
        c = np.asarray(cov, np.int64)
        for slot, proto in enumerate(li):
            if proto < n:
                grade[proto, a * S:(a + 1) * S, b * S:(b + 1) * S] += c[slot * S * S:(slot + 1) * S * S].reshape(S, S)
    ajustes = None
    cena = os.path.join(cv.raiz, f"{t}.unity3d")
    if os.path.exists(cena):
        ec = UnityPy.load(cena)
        ters = [o for o in ec.objects if o.type.name == "Terrain"]
        if len(ters) == 1:
            tt = ters[0].read_typetree()
            ajustes = {k: tt.get(k) for k in AJUSTES}
    sc = hm["m_Scale"]
    return {"nome": td.get("m_Name"), "R": R, "escala": (sc["x"], sc["y"], sc["z"]), "alturas": alturas, "camadas": camadas,
            "alfas": alfas, "P": P, "S": S, "nprot": n, "grade": grade, "ajustes": ajustes}, None


# ---------------------------------------------------------------- comparação

def sha(a):
    return hashlib.sha256(np.ascontiguousarray(a, np.int64).tobytes()).hexdigest()[:12]


def compara(tile, o, c):
    """Devolve (colunas {campo: ok|FALHA ...}, linhas de detalhe)."""
    col, det = {}, []
    # alturas
    res_ok = c["R"] == o["W"] == o["H"]
    esc_ok = np.allclose(c["escala"], o["escala"], atol=1e-4)
    if res_ok:
        dif = np.abs(c["alturas"] - o["alturas"])
        ho, hc = sha(o["alturas"]), sha(c["alturas"])
        det.append(f"alturas\thash original {ho}\thash convertido {hc}\tdiferença máxima {int(dif.max())}")
        alt_ok = ho == hc
    else:
        det.append(f"alturas\tresolução original {o['W']}x{o['H']}\tconvertida {c['R']}")
        alt_ok = False
    det.append(f"alturas\tescala original {o['escala']}\tconvertida {c['escala']}")
    col["alturas"] = "ok" if (res_ok and esc_ok and alt_ok) else "FALHA"
    # camadas
    falhas = 0
    if len(o["camadas"]) != len(c["camadas"]):
        falhas += 1
        det.append(f"camadas\tnúmero original {len(o['camadas'])}\tconvertido {len(c['camadas'])}")
    for i, (a, b) in enumerate(zip(o["camadas"], c["camadas"])):
        tile_ok = b["tile"][0] is not None and abs(a["tile"][0] - b["tile"][0]) < 1e-4 and abs(a["tile"][1] - b["tile"][1]) < 1e-4
        tex_ok = a["textura"] == b["textura"]
        falhas += (not tile_ok) + (not tex_ok)
        det.append(f"camada {i}\t{'ok' if tile_ok and tex_ok else 'FALHA'}\tmodo {a['modo']}\ttextura {a['textura']} -> {b['textura']}\ttileSize {a['tile']} -> {b['tile']}")
    col["camadas"] = "ok" if falhas == 0 else f"FALHA {falhas}"
    # alfa
    esp = pesos_esperados(o)
    nl = len(o["camadas"])
    if esp is None:
        col["alfa"] = "ok (sem alfa no original)" if not c["alfas"] else "FALHA (alfa sem original)"
    elif len(c["alfas"]) < (nl + 3) // 4 or any(x is None for x in c["alfas"][:(nl + 3) // 4]):
        col["alfa"] = f"FALHA ({len(c['alfas'])} texturas de alfa para {nl} camadas)"
    elif any(x.shape[0] != o["res"] or x.shape[1] != o["res"] for x in c["alfas"]):
        col["alfa"] = f"FALHA (resolução {c['alfas'][0].shape[:2]} para {o['res']})"
    else:
        conv = np.concatenate(c["alfas"], 2)[:, :, :nl].astype(np.float64)
        d = np.abs(conv - esp * 255.0)
        acima = d > 1.0 + 1e-6
        extra = np.concatenate(c["alfas"], 2)[:, :, nl:]
        n_extra = int((extra > 0).sum())
        piores = []
        for l in range(nl):
            nl_ac = int(acima[:, :, l].sum())
            det.append(f"alfa camada {l}\tmodo {o['camadas'][l]['modo']}\tmédia esperada {esp[:, :, l].mean() * 255:.2f}\tmédia convertida {conv[:, :, l].mean():.2f}\tpixels acima de 1/255 {nl_ac}\tdiferença máxima {d[:, :, l].max():.1f}")
            if nl_ac:
                piores.append(l)
        total = int(acima.sum())
        col["alfa"] = "ok" if total == 0 and n_extra == 0 else f"FALHA {total} px em {len(piores)} camadas" + (f"; {n_extra} px em canais sem camada" if n_extra else "")
    # grama
    go = tufos_original(o)
    to, tc = go.sum((1, 2)), c["grade"].sum((1, 2))
    if o["nprot"] != c["nprot"]:
        col["grama"] = f"FALHA (protótipos {o['nprot']} -> {c['nprot']})"
    elif not np.array_equal(to, tc):
        col["grama"] = f"FALHA (tufos {int(to.sum())} -> {int(tc.sum())}; {int((to != tc).sum())} protótipos diferem)"
    elif go.shape == c["grade"].shape and not np.array_equal(go, c["grade"]):
        col["grama"] = f"FALHA (totais iguais, posição difere em {int((go != c['grade']).sum())} amostras)"
    else:
        col["grama"] = "ok" if go.shape == c["grade"].shape else "ok (totais; grade diferente)"
    det.append(f"grama\tprotótipos {o['nprot']} -> {c['nprot']}\ttufos {int(to.sum())} -> {int(tc.sum())}\tgrade {o['P']}x{o['S']} -> {c['P']}x{c['S']}")
    for k in range(min(len(to), len(tc))):
        if to[k] or tc[k]:
            det.append(f"grama protótipo {k}\t{int(to[k])} -> {int(tc[k])}")
    # ajustes
    if c["ajustes"] is None:
        col["ajustes"] = "FALHA (Terrain ausente na cena convertida)"
    else:
        dif = [k for k in AJUSTES if o["ajustes"][k] is None or c["ajustes"][k] is None or abs(float(o["ajustes"][k]) - float(c["ajustes"][k])) > 1e-4]
        for k in AJUSTES:
            det.append(f"ajuste {k}\t{o['ajustes'][k]} -> {c['ajustes'][k]}")
        col["ajustes"] = "ok" if not dif else "FALHA " + ",".join(x[2:] for x in dif)
    return col, det


def perfil_tiles(perfil):
    arq = os.path.join(RAIZ, "scripts/migracao", perfil + ".env")
    for linha in open(arq, encoding="utf-8"):
        m = re.match(r"\s*FF_TILES=(.*)", linha)
        if m:
            return [t.strip() for t in m.group(1).strip().strip('"').split(",") if t.strip()]
    raise ValueError(f"FF_TILES ausente em {arq}")


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 2
    perfil = sys.argv[1]
    raiz = os.path.abspath(sys.argv[2] if len(sys.argv) > 2 else os.path.join(RAIZ, "derived/webgl-trabalho/bundles"))
    saida = os.path.abspath(sys.argv[3] if len(sys.argv) > 3 else os.path.join(RAIZ, "tests/bench", datetime.date.today().isoformat() + "-terreno"))
    os.makedirs(os.path.join(saida, "terreno"), exist_ok=True)
    tiles = perfil_tiles(perfil)
    if os.environ.get("FF_CONFERE_TILES"):  # recorte para spike; o portão roda sem ele
        tiles = [t for t in tiles if t in os.environ["FF_CONFERE_TILES"].split(",")]
    org, cv = Original(), Convertido(raiz)
    CAMPOS = ["alturas", "camadas", "alfa", "grama", "ajustes"]
    linhas, passam, divergem, erros = [], 0, 0, 0
    for tile in tiles:
        try:
            o = le_original(org, tile)
            c, motivo = le_convertido(cv, tile)
            if o is None and c is None:
                col, det = {k: "ok (sem terreno)" for k in CAMPOS}, ["sem terreno no original nem no convertido"]
            elif o is None:
                col, det = {k: "FALHA (terreno sem original)" for k in CAMPOS}, ["o original não tem terreno"]
            elif c is None:
                col, det = {k: f"FALHA ({motivo})" for k in CAMPOS}, [f"convertido: {motivo}"]
            else:
                col, det = compara(tile, o, c)
                det.insert(0, f"nomes\t{o['nome']} -> {c['nome']}")
                if o["nome"] != "TerrainData_" + tile[4:]:
                    det.insert(1, f"aviso\to TerrainData do original não se chama TerrainData_{tile[4:]}")
        except Exception as e:  # erro de leitura conta como divergência, com o motivo no TSV
            col, det = {k: "ERRO" for k in CAMPOS}, [f"erro\t{type(e).__name__}: {e}"]
            erros += 1
        ok = all(v.startswith("ok") for v in col.values())
        passam += ok
        divergem += not ok
        linhas.append(tile + "\t" + ("passa" if ok else "DIVERGE") + "\t" + "\t".join(col[k] for k in CAMPOS))
        with open(os.path.join(saida, "terreno", tile + ".tsv"), "w", encoding="utf-8") as f:
            f.write("campo\tdetalhe\n" + "\n".join(det) + "\n")
        print(linhas[-1], flush=True)
    cab = "tile\tresultado\t" + "\t".join(CAMPOS)
    with open(os.path.join(saida, "terreno.tsv"), "w", encoding="utf-8") as f:
        f.write(cab + "\n" + "\n".join(linhas) + "\n")
    contagem = {k: sum(1 for l in linhas if not l.split("\t")[2 + i].startswith("ok")) for i, k in enumerate(CAMPOS)}
    resumo = [f"terreno: perfil {perfil}; bundles {raiz}",
              f"tiles no perfil {len(tiles)}; conferidos {len(linhas)}; passam {passam}; divergem {divergem}; erros de leitura {erros}",
              "tiles que divergem por campo: " + ", ".join(f"{k} {v}" for k, v in contagem.items()),
              f"tabela: {os.path.join(saida, 'terreno.tsv')}; detalhe por tile: {os.path.join(saida, 'terreno')}/"]
    if os.environ.get("FF_CONFERE_TILES"):
        resumo.append(f"RECORTE: só os tiles de FF_CONFERE_TILES ({len(tiles)}); não vale como portão")
    if len(linhas) != len(tiles):
        resumo.append("ERRO: número de linhas diferente do perfil")
    with open(os.path.join(saida, "terreno-resumo.txt"), "w", encoding="utf-8") as f:
        f.write("\n".join(resumo) + "\n")
    print("\n".join(resumo))
    return 0 if divergem == 0 and len(linhas) == len(tiles) and not os.environ.get("FF_CONFERE_TILES") else 1


if __name__ == "__main__":
    try:
        sys.exit(main())
    except SystemExit:
        raise
    except Exception as e:
        print(f"ERRO de execução: {type(e).__name__}: {e}", file=sys.stderr)
        sys.exit(2)
