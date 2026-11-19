"""Modo de render (m_StretchParticles) contra tipo de geração do controlador e palavras do nome."""
import sys, collections, re; sys.path.insert(0,sys.argv[1]); import le25
G={0:'POINT',1:'INVPOINT',2:'PLANE',3:'XPLANEDONUT',4:'ZPLANEDONUT',5:'YPLANEDONUT(chão XZ)',8:'INV_YPLANEDONUT(chão XZ)',10:'INV_ZPLANEDONUT2',11:'INV_YPLANEDONUT2(chão XZ)'}
chao=re.compile(r'area|shock|ring|circle|ground|floor|portal|snare|blackhole|wave|puddle|sleep|target|zone|range',re.I)
pe=re.compile(r'icon|holo|logo|text|name|mark|arrow|beam|pillar|column|light',re.I)
c=collections.Counter(); nomes=collections.defaultdict(list)
for arq in ('Effects','Tutorial'):
  for nm,sf in le25.abre('/Users/rm/Projects/fusionfall/game-assets/beta-20100104/%s.resourceFile'%arq):
    r26={}; pec={}
    for o in sf.obj:
        if o[4]==26: v=sf.le(o); r26[v['m_GameObject']['m_PathID']]=v
        elif o[4]==114:
            try: m=sf.le(o)
            except Exception: continue
            if 'numberPerGeneration' in m: pec[m['m_GameObject']['m_PathID']]=m
    for go,v in r26.items():
        p=pec.get(go); md=v['m_StretchParticles']; n=p['particleName'] if p else '?'
        c[(md,'gen',G.get(p['m_iGenType'],p['m_iGenType']) if p else None)]+=1
        c[(md,'nome-chão')] += bool(chao.search(n)); c[(md,'nome-em-pé')] += bool(pe.search(n)); c[(md,'total')]+=1
        nomes[md].append(n)
for k in sorted(c, key=str): print(k, c[k])
for md in (4,5): print(md, sorted(set(nomes[md])))
