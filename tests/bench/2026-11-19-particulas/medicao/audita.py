import sys, collections, re, os; sys.path.insert(0,sys.argv[1]); import le25
SO=set(os.path.splitext(f)[0] for f in os.listdir('/Users/rm/Projects/fusionfall/client/Assets/ShadersOriginais') if f.endswith('.shader'))
SOn=set()
for f in os.listdir('/Users/rm/Projects/fusionfall/client/Assets/ShadersOriginais'):
    if f.endswith('.shader'):
        m=re.search(r'Shader\s+"([^"]+)"',open('/Users/rm/Projects/fusionfall/client/Assets/ShadersOriginais/'+f,encoding='latin1').read())
        if m: SOn.add(m.group(1))
IDX=dict(l.strip().split('\t') for l in open('/Users/rm/Projects/fusionfall/derived/beta-20100104/indice-bundles.tsv'))
EXT={k:le25.abre('/Users/rm/Projects/fusionfall/game-assets/beta-20100104/'+IDX[k])[0][1] for k in ('customassetbundle-b4f543c102ded400fbc6f1da25d9679a','customassetbundle-bd5f53480423447d7bcaed95cb2a96c8')}
c=collections.Counter(); faltam=collections.Counter()
for arq in ('Effects','Tutorial'):
  for nm,sf in le25.abre('/Users/rm/Projects/fusionfall/game-assets/beta-20100104/%s.resourceFile'%arq):
    porgo=collections.defaultdict(dict); pec={}; objs={o[0]:o for o in sf.obj}
    for o in sf.obj:
        if o[4] in (12,15,26):
            v=sf.le(o); porgo[v['m_GameObject']['m_PathID']][o[4]]=v
        elif o[4]==114:
            try: m=sf.le(o)
            except Exception: continue
            if 'numberPerGeneration' in m: pec[m['m_GameObject']['m_PathID']]=m
    def shader(pp):
        if pp['m_FileID']!=0: return 'externo'
        o=objs.get(pp['m_PathID']); 
        if not o: return '?'
        mt=sf.le(o); sp=mt['m_Shader']
        alvo=sf; ob=objs
        if sp['m_FileID']!=0:
            nomeext=sf.ext[sp['m_FileID']-1]
            if 'default resources' in nomeext: return 'interno %d'%sp['m_PathID']
            alvo=EXT[nomeext]; ob={o[0]:o for o in alvo.obj}
        so=ob.get(sp['m_PathID']); s=alvo.le(so); mm=re.search(r'Shader\s+"([^"]+)"',s.get('m_Script','') or '')
        return mm.group(1) if mm else s.get('m_Name')
    for go,cs in porgo.items():
        e=cs.get(15); a=cs.get(12); r=cs.get(26); p=pec.get(go)
        c['total']+=1
        if e:
            c['emit=%s'%e['m_Emit']]+=1
            if any(e[k][x]!=0 for k in ('worldVelocity','localVelocity','rndVelocity') for x in 'xyz'): c['emissor: velocidade não nula']+=1
            if any(e['tangentVelocity'][x]!=0 for x in 'xyz'): c['emissor: tangentVelocity']+=1
            if any(e['m_Ellipsoid'][x]!=0 for x in 'xyz'): c['emissor: elipsoide não nulo']+=1
            if e['emitterVelocityScale']!=0: c['emissor: emitterVelocityScale']+=1
            if e['m_OneShot']: c['emissor: oneShot']+=1
            if e['Simulate in Worldspace?']: c['emissor: worldspace']+=1
            if p:
                teto=max(50, int(-(-e['maxEmission']*max(e['maxEnergy'],0.1)//1))+10)
                if p['totalParticleCount']>teto: c['maxParticles < totalParticleCount']+=1
                c['pec: genType %d'%p['m_iGenType']]+=1
                if p['randomTime']!=0: c['pec: randomTime≠0']+=1
        if a:
            if a['Does Animate Color?']: c['animador: cor animada']+=1
            if a['sizeGrow']!=0: c['animador: sizeGrow≠0']+=1
            if any(a['force'][x]!=0 for x in 'xyz'): c['animador: força']+=1
            if any(a['rndForce'][x]!=0 for x in 'xyz'): c['animador: rndForce']+=1
            d=a['damping']; c['animador: damping %s'%('=1' if d==1 else '0' if d==0 else '>1' if d>1 else '(0,1)')]+=1
            if any(a[k][x]!=0 for k in ('worldRotationAxis','localRotationAxis') for x in 'xyz'): c['animador: eixo de rotação']+=1
            if a['stopSimulation']: c['animador: stopSimulation']+=1
            if a['autodestruct']: c['animador: autodestruct']+=1
        if r:
            for mp in r['m_Materials']:
                s=shader(mp); c['material shader conhecido' if s in SOn else 'material shader FALTA']+=1
                if s not in SOn: faltam[s]+=1
            if len(r['m_Materials'])>1: c['renderizador: >1 material']+=1
            if r['m_CameraVelocityScale']!=0: c['renderizador: cameraVelocityScale≠0']+=1
            if r['m_VelocityScale']!=0: c['renderizador: velocityScale≠0']+=1
            if r['m_MaxParticleSize']!=0.25: c['renderizador: maxParticleSize=%g'%r['m_MaxParticleSize']]+=1
            if r['m_CastShadows'] or r['m_ReceiveShadows']: c['renderizador: sombra']+=1
for k,v in sorted(c.items()): print(k,v)
print('faltam',faltam.most_common(10))
