import sys; sys.path.insert(0,sys.argv[1]); import le25, collections, json
for nm,sf in le25.abre('/Users/rm/Projects/fusionfall/game-assets/beta-20100104/Effects.resourceFile'):
    n=0; com=0; amostras=[]; cont=collections.Counter()
    for o in sf.obj:
        if o[4]!=26: continue
        n+=1; v=sf.le(o)
        w=v['m_WidthCurve']['m_Curve']; h=v['m_HeightCurve']['m_Curve']; r=v['m_RotationCurve']['m_Curve']
        cont[(len(w)>0,len(h)>0,len(r)>0)]+=1
        cont['uv %dx%d c%g'%(v['UV Animation']['x Tile'],v['UV Animation']['y Tile'],v['UV Animation']['cycles'])]+=1
        cont['stretch %d'%v['m_StretchParticles']]+=1
        if (w or h or r) and len(amostras)<6: amostras.append((o[0],w,h,r,v['m_WidthCurve']['m_PreInfinity'],v['m_WidthCurve']['m_PostInfinity'],v['m_MaxParticleSize']))
    print(nm,'renderers',n); 
    for k,c in sorted(cont.items(),key=str): print(' ',k,c)
    for a in amostras: print(json.dumps(a))
