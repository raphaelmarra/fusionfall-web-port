import sys; sys.path.insert(0,sys.argv[1]); import le25, collections, json
arq=sys.argv[2]
for nm,sf in le25.abre(arq):
    porgo=collections.defaultdict(dict); pec={}; nomes={}
    for o in sf.obj:
        try: v=sf.le(o)
        except Exception: continue
        if o[4] in (12,15,26): porgo[v['m_GameObject']['m_PathID']][o[4]]=v
        elif o[4]==114 and 'numberPerGeneration' in v: pec[v['m_GameObject']['m_PathID']]=v
        elif o[4]==1: nomes[o[0]]=v.get('m_Name')
    c=collections.Counter()
    for go,cs in porgo.items():
        r=cs.get(26); p=pec.get(go); e=cs.get(15)
        uv=r['UV Animation']; 
        if p: c['uv %dx%d c%g life=%g bTimer=%s emit=%s Emit=%s'%(uv['x Tile'],uv['y Tile'],uv['cycles'],p['lifeTime'],p.get('bTimer'),p.get('emit'),e['m_Emit'] if e else None)]+=1
        if p and p['textureKeys']: print('TK',nomes.get(go),uv,p['lifeTime'],json.dumps(p['textureKeys']), r['m_Materials'])
    for k,v in sorted(c.items()): print(' ',k,v)
    print(json.dumps({k:(v if not isinstance(v,(bytes,)) else '') for k,v in next(iter(pec.values())).items()})[:900])
