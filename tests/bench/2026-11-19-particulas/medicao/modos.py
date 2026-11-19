import sys, collections; sys.path.insert(0,sys.argv[1]); import le25
for nm,sf in le25.abre('/Users/rm/Projects/fusionfall/game-assets/beta-20100104/Effects.resourceFile'):
    r26={}; pec={}
    for o in sf.obj:
        if o[4]==26: v=sf.le(o); r26[v['m_GameObject']['m_PathID']]=v
        elif o[4]==114:
            try: m=sf.le(o)
            except Exception: continue
            if 'numberPerGeneration' in m: pec[m['m_GameObject']['m_PathID']]=m
    g=collections.defaultdict(list)
    for go,v in r26.items():
        p=pec.get(go); g[v['m_StretchParticles']].append((p['particleName'] if p else '?', p['m_iGenType'] if p else None, round(v['m_LengthScale'],2), round(v['m_VelocityScale'],2)))
    for k in sorted(g): print(k, len(g[k]), g[k][:25])
