import sys,collections,json
sys.path.insert(0,sys.argv[1]); import le25
fog=collections.Counter(); amb=collections.Counter(); sky=collections.Counter(); lm=collections.Counter(); ex=[]
tdcampos=None; tdlm=collections.Counter(); lmtex=collections.Counter()
for b,f in le25.todos():
    for pid,(ini,tam,tid,cid) in f['objs'].items():
        if cid==104:
            d=le25.le(f,pid)
            if d is None: fog['sem tipo']+=1; continue
            fog[(d['m_Fog'],round(d['m_FogDensity'],4))]+=1
            a=d['m_AmbientLight']; amb[tuple(round(a[k],2) for k in 'rgba')]+=1
            sky[le25.resolve(f,d['m_SkyboxMaterial'])[0]]+=1
            if len(ex)<3: ex.append((b,{k:(v if not isinstance(v,dict) else {kk:(round(vv,3) if isinstance(vv,float) else vv) for kk,vv in v.items()}) for k,v in d.items()}))
        elif cid==157:
            d=le25.le(f,pid)
            if d is None: lm['sem tipo']+=1; continue
            n=len(d['m_Lightmaps']); lm[n>0]+=1
            for e in d['m_Lightmaps']:
                st=le25.resolve(f, e if 'm_PathID' in e else list(e.values())[0])[0]; lmtex[st.split(':')[0]]+=1
        elif cid==156:
            t=f['tipos'].get(f['objs'][pid][2]) or f['tipos'].get(156)
            if tdcampos is None:
                tdcampos=[(c.n,c.t,[(cc.n,cc.t) for cc in c.c]) for c in t.c]
            d=le25.le(f,pid)
            if d is None: tdlm['sem tipo']+=1; continue
            if 'm_Lightmap' in d: tdlm[le25.resolve(f,d['m_Lightmap'])[0].split(':')[0]]+=1
print('fog',fog.most_common(8)); print('amb',amb.most_common(6)); print('sky',sky)
print('lightmaps (tem?)',lm,'texturas',lmtex)
print('TerrainData campos',tdcampos); print('terreno m_Lightmap',tdlm)
for e in ex: print(e)
