import os,sys,collections
R='/Users/rm/Projects/fusionfall'; sys.path.insert(0,R+'/tools/varredura/original'); import le25, unity25
P=R+'/game-assets/beta-20100104'
ALVO={1029,109,5,11,13,47,55,94,116,141,149,29,7,46,35,63,31,127,30,71,98,52,155,150}
info=collections.defaultdict(lambda: {'n':0,'tipo':set(),'nomes':collections.Counter(),'arquivos':set()})
for arq in sorted(os.listdir(P)):
    try: internos=unity25.ler_unityweb(open(os.path.join(P,arq),'rb').read())
    except Exception: continue
    for nome,sf in internos:
        if nome.endswith('.dll'): continue
        try: f=le25.parse(sf)
        except Exception: continue
        for pid,(ini,tam,tid,cid) in f['objs'].items():
            if cid not in ALVO: continue
            i=info[cid]; i['n']+=1; i['arquivos'].add(nome.split('-')[0] if nome.startswith('buildplayer') else nome)
            t=f['tipos'].get(tid) or f['tipos'].get(cid)
            if t is not None: i['tipo'].add(t.t)
            if cid in (1029,109):
                try:
                    d=le25.le(f,pid); i['nomes'][str(d.get('m_Name', list(d.keys())[:6]))[:60]]+=1
                except Exception as e: i['nomes']['erro']+=1
    le25._cache.clear()
for c in sorted(info): i=info[c]; print(c,i['n'],sorted(i['tipo']),sorted(i['arquivos'])[:4],i['nomes'].most_common(8))
