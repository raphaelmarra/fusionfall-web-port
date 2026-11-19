import sys, collections; sys.path.insert(0,sys.argv[1]); import le25
c=collections.Counter(); amostra={}
for arq in ('Effects','Tutorial'):
  for nm,sf in le25.abre('/Users/rm/Projects/fusionfall/game-assets/beta-20100104/%s.resourceFile'%arq):
    for o in sf.obj:
        if o[4]!=26: continue
        v=sf.le(o)
        for campo in ('m_WidthCurve','m_HeightCurve','m_RotationCurve'):
            k=v[campo]['m_Curve']
            c[(campo,'pre',v[campo]['m_PreInfinity'],'post',v[campo]['m_PostInfinity'])]+=1
            if len(k)<2: continue
            lin=True; mono=True
            for i in range(len(k)-1):
                s=(k[i+1]['value']-k[i]['value'])/max(1e-9,k[i+1]['time']-k[i]['time'])
                if abs(k[i]['outSlope']-s)>1e-3*max(1,abs(s)) or abs(k[i+1]['inSlope']-s)>1e-3*max(1,abs(s)): lin=False
            c[(campo,'linear' if lin else 'NAO-linear')]+=1
            c[(campo,'t0=%g t1=%g'%(k[0]['time'],k[-1]['time']))]+=1
            if campo=='m_RotationCurve': c[(campo,'v0=%g'%k[0]['value'])]+=1
            if len(k)>=10: amostra[(arq,o[0],campo)]=k
for x,n in sorted(c.items(),key=str): print(x,n)
for x,k in amostra.items(): print(x,[(round(a['time'],3),round(a['value'],3)) for a in k])
