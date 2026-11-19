import sys; sys.path.insert(0,sys.argv[1]); import le25, collections, json
arq=sys.argv[2]
for nm,sf in le25.abre(arq):
    porgo=collections.defaultdict(dict); mbs=collections.defaultdict(list)
    for o in sf.obj:
        if o[4] in (12,15,26):
            try: v=sf.le(o)
            except Exception as e: continue
            porgo[v['m_GameObject']['m_PathID']][o[4]]=v
        elif o[4]==114:
            try: v=sf.le(o)
            except Exception: continue
            if 'textureKeys' in v or 'numberPerGeneration' in v: mbs[v['m_GameObject']['m_PathID']].append(v)
    c=collections.Counter(); ex=[]
    for go,cs in porgo.items():
        r=cs.get(26); e=cs.get(15); a=cs.get(12)
        if not r: continue
        w=r['m_WidthCurve']['m_Curve']; h=r['m_HeightCurve']['m_Curve']; ro=r['m_RotationCurve']['m_Curve']
        if e:
            c['w=%s size=%g..%g'%(bool(w),e['minSize'],e['maxSize'])]+=1
        if a: c['w=%s sizeGrow=%g'%(bool(w),a['sizeGrow'])]+=1
        c['keys w%d h%d r%d'%(len(w),len(h),len(ro))]+=1
        for cv in (w,h,ro):
            for k in cv: c['t=%g'%k['time']]+=1
        m=mbs.get(go)
        if m:
            c['PEC']+=1
            tk=m[0].get('textureKeys')
            c['PEC textureKeys %d'%(len(tk) if tk is not None else -1)]+=1
            c['PEC w=%s initialSize=%g'%(bool(w),m[0].get('initialSize',-1))]+=1
            if tk and len(ex)<3: ex.append((go,tk, r['UV Animation'], m[0].get('lifeTime')))
    print(nm, 'GOs',len(porgo),'PEC',sum(len(v) for v in mbs.values()))
    for k,v in sorted(c.items()): print(' ',k,v)
    for x in ex: print(json.dumps(x)[:600])
