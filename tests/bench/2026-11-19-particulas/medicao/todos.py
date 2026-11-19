import sys, os, glob, collections; sys.path.insert(0,sys.argv[1]); import le25
tot=collections.Counter()
for f in sorted(glob.glob('/Users/rm/Projects/fusionfall/game-assets/beta-20100104/*')):
    try: itens=le25.abre(f)
    except Exception as e: continue
    for nm,sf in itens:
        if 26 not in sf.tipos: continue
        n=w=h=r=tk=uv=st=0
        for o in sf.obj:
            if o[4]==26:
                v=sf.le(o); n+=1
                w+=bool(v['m_WidthCurve']['m_Curve']); h+=bool(v['m_HeightCurve']['m_Curve']); r+=bool(v['m_RotationCurve']['m_Curve'])
                u=v['UV Animation']; uv+= u['x Tile']*u['y Tile']>1; st+= v['m_StretchParticles']!=0
            elif o[4]==114:
                try: m=sf.le(o)
                except Exception: continue
                if 'textureKeys' in m and 'numberPerGeneration' in m:
                    tot['PEC']+=1
                    if m['textureKeys']: tk+=1
        if n: print(os.path.basename(f), 'r',n,'w',w,'h',h,'rot',r,'tiles',uv,'stretch',st,'uvTiles',tk)
        tot['r']+=n; tot['w']+=w; tot['h']+=h; tot['rot']+=r; tot['tk']+=tk
print(dict(tot))
