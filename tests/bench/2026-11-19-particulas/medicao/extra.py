import sys, collections, math; sys.path.insert(0,sys.argv[1]); import le25
c=collections.Counter()
for arq in ('Effects','Tutorial'):
  for nm,sf in le25.abre('/Users/rm/Projects/fusionfall/game-assets/beta-20100104/%s.resourceFile'%arq):
    porgo=collections.defaultdict(dict); pec={}
    for o in sf.obj:
        if o[4] in (12,15,26): v=sf.le(o); porgo[v['m_GameObject']['m_PathID']][o[4]]=v
        elif o[4]==114:
            try: m=sf.le(o)
            except Exception: continue
            if 'numberPerGeneration' in m: pec[m['m_GameObject']['m_PathID']]=m
    for go,cs in porgo.items():
        e=cs[15]; p=pec.get(go); a=cs[12]
        c['evs=%g'%e['emitterVelocityScale']]+=1
        c['minE=%g maxE=%g minEm=%g maxEm=%g'%(e['minEnergy'],e['maxEnergy'],e['minEmission'],e['maxEmission'])]+=1
        if p:
            teto=max(50, math.ceil(e['maxEmission']*max(e['maxEnergy'],0.1))+10)
            dem=p['numberPerGeneration']*p['generationsPerSecond']*p['lifeTime']
            if dem>teto: c['demanda PEC > maxParticles']+=1
            if p['initVelocity']['x']!=0 or p['initVelocity']['y']!=0 or p['initVelocity']['z']!=0: c['pec: initVelocity≠0']+=1
        f=a['force']
        if any(f[x]!=0 for x in 'xyz'): c['força y<0' if f['y']<0 else 'força outra']+=1
for k,v in sorted(c.items(), key=lambda kv:-kv[1])[:30]: print(k,v)
