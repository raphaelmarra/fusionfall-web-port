import sys,collections
sys.path.insert(0,sys.argv[1]); import le25
c=collections.Counter(); lmres=collections.Counter(); fmt=collections.Counter()
for b,f in le25.todos():
    for pid,(ini,tam,tid,cid) in f['objs'].items():
        if cid!=156: continue
        d=le25.le(f,pid)
        if d is None: c['sem tipo']+=1; continue
        dd=d['m_DetailDatabase']; c['terrenos']+=1
        c['arvores_inst']+=len(dd['m_TreeInstances']); c['arvores_prot']+=len(dd['m_TreePrototypes'])
        c['detalhe_prot']+=len(dd['m_DetailPrototypes']); c['com_detalhe']+= len(dd['m_DetailPrototypes'])>0
        pt=dd['m_Patches']; c['patches']+=len(pt); c['patches_com_dado']+=sum(1 for p in pt if any((x[1] if isinstance(x,tuple) else len(x))>0 for k,x in p.items() if k in('numberOfObjects','layerIndices') ) )
        if len(dd['m_DetailPrototypes']) and c['ex']==0: c['ex']=1; print('proto',{k:v for k,v in dd['m_DetailPrototypes'][0].items()}); print('patch campos',list(pt[0].keys()) if pt else None)
        c['com_arvore']+= len(dd['m_TreeInstances'])>0
        st,al,sp=le25.resolve(f,d['m_Lightmap'])
        if st=='ok':
            t=le25.le(al,sp); lmres[(t.get('m_Width'),t.get('m_Height'))]+=1; fmt[t.get('m_TextureFormat')]+=1
print(c); print('lightmap res',lmres.most_common(4),'formato',fmt)
