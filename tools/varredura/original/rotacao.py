"""Rotação de textura e curvas [n]._FatFactor no original (2026-11-19).
Lista: materiais com m_Rotation diferente de 0; curvas _MainTex.rotation e [n]._FatFactor; renderer e shader de cada curva.
O fim imprime os shaders-alvo (a lista GIRA e DECLARA do tools/shaders/traduz.py sai daqui).
Uso, da raiz: python3 -I tools/varredura/original/rotacao.py <saida.json>"""
import os,sys,collections,json,re
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); import le25
def nome(o): return o if isinstance(o,str) else (o.get('name') if isinstance(o,dict) else None)
def shader(f,pp):
    st,a,pid=le25.resolve(f,pp)
    if st!='ok': return st
    d=le25.le(a,pid); import re
    m=re.search(r'Shader\s+"([^"]+)"',d.get('m_Script','') or ''); return m.group(1) if m else d.get('m_Name')
mats=[]; curvas=[]; fat=[]; envkeys=None; texprops=collections.Counter()
for b,f in le25.todos():
    for pid,(ini,tam,tid,cid) in f['objs'].items():
        if cid==21:
            d=le25.le(f,pid)
            if d is None: continue
            for par in d['m_SavedProperties']['m_TexEnvs']:
                env=par['second']
                if envkeys is None: envkeys=list(env.keys()); print('TexEnv campos', envkeys, 'tipos', [ (c.n,c.t) for c in f['tipos'].get(tid,f['tipos'].get(cid)).c ])
                r=env.get('m_Rotation',0); pv=env.get('m_Pivot')
                if r!=0 or (pv and (pv['x']!=0 or pv['y']!=0)):
                    mats.append(dict(b=b,arq=f['nome'],pid=pid,mat=d['m_Name'],sh=shader(f,d['m_Shader']),prop=nome(par['first']),rot=r,piv=pv,esc=env['m_Scale'],off=env['m_Offset']))
        elif cid==74:
            d=le25.le(f,pid)
            if d is None: continue
            for fc in d.get('m_FloatCurves',[]):
                at=fc['attribute']
                if 'rotation' in at or 'FatFactor' in at:
                    ks=fc['curve']['m_Curve']
                    vs=[k['value'] for k in ks]; ts=[k['time'] for k in ks]
                    reg=dict(b=b,arq=f['nome'],cpid=pid,clip=d['m_Name'],path=fc['path'],cls=fc.get('classID'),at=at,n=len(ks),t=(min(ts),max(ts)) if ts else None,v=(min(vs),max(vs)) if vs else None,keys=ks[:4],pre=fc['curve'].get('m_PreInfinity'),post=fc['curve'].get('m_PostInfinity'))
                    (fat if 'FatFactor' in at else curvas).append(reg)
J=json.loads(json.dumps(dict(mats=mats,curvas=curvas,fat=fat),default=str))
print('mats',len(mats),'curvas',len(curvas),'com valor',sum(1 for c in curvas if c['n']>0),'fat',len(fat))
arqs=set(x['arq'] for x in J['curvas']+J['fat'])
def shader(f,pp):
    st,a,pid=le25.resolve(f,pp)
    if st!='ok': return st
    d=le25.le(a,pid); m=re.search(r'Shader\s+"([^"]+)"',d.get('m_Script','') or ''); return m.group(1) if m else d.get('m_Name')
def L(f,pp):
    st,a,pid=le25.resolve(f,pp); return (a,pid,le25.le(a,pid)) if st=='ok' else (None,None,None)
def comps(f,go):
    a,pid,d=L(f,go)
    out=[]
    for c in d['m_Component']:
        cid=c.get('first'); pp=c.get('second') or c
        ca,cp,cd=L(a,pp)
        if ca: out.append((ca['objs'][cp][3],ca,cp,cd))
    return d,out
saida=[]; cont=collections.Counter()
for b,f in le25.todos():
    if f['nome'] not in arqs: continue
    curvas=[x for x in J['curvas']+J['fat'] if x['arq']==f['nome']]
    for pid,(ini,tam,tid,cid) in f['objs'].items():
        if cid!=111: continue
        d=le25.le(f,pid)
        if d is None: continue
        ps=[d['m_Animation']]+list(d.get('m_Animations',[]))
        nomes=set()
        for pp in ps:
            a,cp,cd=L(f,pp)
            if cd: nomes.add((a['nome'],cp))
        alvo=[x for x in curvas if (x['arq'],x['cpid']) in nomes]
        if not alvo: continue
        god,cs=comps(f,d['m_GameObject'])
        tr=[c for c in cs if c[0]==4][0]
        for x in alvo:
            ca,cp,cd=tr[1],tr[2],tr[3]
            ok=True
            for parte in [p for p in x['path'].split('/') if p]:
                achou=None
                for ch in cd['m_Children']:
                    ta,tp,td=L(ca,ch)
                    gd=L(ta,td['m_GameObject'])[2]
                    if gd['m_Name']==parte: achou=(ta,tp,td); break
                if not achou: ok=False; break
                ca,cp,cd=achou
            if not ok: cont['caminho não achado']+=1; continue
            gd,gcs=comps(ca,cd['m_GameObject'])
            rs=[c for c in gcs if c[0] in (23,137)]
            if not rs: cont['sem renderer']+=1; continue
            r=rs[0]
            shs=[shader(*(lambda m:(L(r[1],m)[0],L(r[1],m)[2]['m_Shader']))(m)) if L(r[1],m)[0] else 'nulo' for m in r[3]['m_Materials']]
            mats=[]
            for m in r[3]['m_Materials']:
                ma,mp,md=L(r[1],m)
                if not md: mats.append(None); continue
                env=[e['second'] for e in md['m_SavedProperties']['m_TexEnvs'] if (e['first'] if isinstance(e['first'],str) else e['first'].get('name'))=='_MainTex']
                mats.append(dict(nome=md['m_Name'],sh=shader(ma,md['m_Shader']),rot=env[0]['m_Rotation'] if env else None,piv=env[0]['m_Pivot'] if env else None,esc=env[0]['m_Scale'] if env else None,off=env[0]['m_Offset'] if env else None))
            saida.append(dict(b=b,arq=x['arq'],cpid=x['cpid'],clip=x['clip'],at=x['at'],path=x['path'],go=god['m_Name'],renderer=r[0],mats=mats))
            cont['ok']+=1
J['alvos']=saida; json.dump(J,open(sys.argv[1],'w'),indent=1,default=str); print('alvos das curvas',dict(cont))
sh=collections.Counter(m['sh'] for x in saida if 'rotation' in x['at'] for m in x['mats'] if m)
for m in J['mats']:
    if m['rot']!=0: sh[m['sh']]+=0
cob=set((x['arq'],x['cpid'],x['path'],x['at']) for x in saida); todas=set((x['arq'],x['cpid'],x['path'],x['at']) for x in J['curvas']+J['fat'])
print('curvas com alvo resolvido:',len(todas&cob),'de',len(todas)); [print('   sem alvo:',x) for x in sorted(todas-cob)]
print('offset estático dos alvos de rotação:',dict(collections.Counter(json.dumps(m['off']) for x in saida if 'rotation' in x['at'] for m in x['mats'] if m)))
print('shaders com rotação (estática ou curva):'); [print('  ',k,n) for k,n in sorted(sh.items())]
