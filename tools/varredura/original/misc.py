import sys,collections,struct
sys.path.insert(0,sys.argv[1]); import le25
c=collections.Counter(); fmt=collections.Counter(); ogg=collections.Counter(); nome=collections.Counter(); anim=collections.Counter()
for b,f in le25.todos():
    zona='map' if b.startswith('Map_') else 'rec'
    for pid,(ini,tam,tid,cid) in f['objs'].items():
        if cid in (33,137):
            d=le25.le(f,pid)
            if d is None: continue
            st=le25.resolve(f,d['m_Mesh'])[0].split(':')[0]; c[(zona,cid,'mesh',st)]+=1
        elif cid==21:
            d=le25.le(f,pid); st=le25.resolve(f,d['m_Shader'])[0]
            if st!='ok': c[('mat shader',st)]+=1; nome[(b,d['m_Name'])]+=1
        elif cid==83:
            d=le25.le(f,pid)
            if d is None: continue
            fmt[(d.get('m_Format'),d.get('m_Type'))]+=1
        elif cid==74:
            d=le25.le(f,pid)
            if d is None: continue
            for k in ('m_RotationCurves','m_PositionCurves','m_ScaleCurves','m_FloatCurves','m_Events'):
                if k in d and len(d[k]): anim[k]+=1
            if anim['campos']==0: anim['campos']=1; print('clip campos',list(d.keys()))
for k,v in sorted(c.items(),key=str): print(v,k)
print('materiais sem shader',nome.most_common(5)); print('audio (formato,tipo)',fmt.most_common()); print('anim',anim)
