import sys, struct, json, os, collections
sys.path.insert(0, "/Users/rm/Projects/fusionfall/scripts")
import unity25
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "le_valor.py")).read())
pasta = "/Users/rm/Projects/fusionfall/game-assets/beta-20100104"
cont = collections.Counter(); ex = {}
for f in sorted(os.listdir(pasta)):
    if not f.startswith("Map_"): continue
    for nome, sf in unity25.ler_unityweb(open(os.path.join(pasta,f),"rb").read()):
        try: v, tipos, objs = unity25.ler_serializado(sf); assert 104 in tipos or True
        except Exception: continue
        h = struct.unpack(">IIII", sf[:16]); E = "<" if sf[h[1]-h[0]] == 0 else ">"
        for pid, ini, tam, tid, cid in objs:
            if cid == 104 and (tid in tipos or cid in tipos):
                val, _ = le(tipos.get(tid) or tipos.get(cid), sf[h[3]+ini:h[3]+ini+tam], 0, E)
                k = (val["m_Fog"], round(val["m_AmbientLight"]["r"],3), round(val["m_AmbientLight"]["g"],3), round(val["m_AmbientLight"]["b"],3), val["m_SkyboxMaterial"]["m_PathID"]!=0)
                cont[k]+=1; ex.setdefault(k, f)
for k,n in cont.most_common(): print(n, k, ex[k])
print("total", sum(cont.values()))
