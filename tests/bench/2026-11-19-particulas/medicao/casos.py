"""Extrai do original os casos do spike (curvas, vida e quadros), para o spike ler sem passar pelo conversor."""
import sys, collections; sys.path.insert(0,sys.argv[1]); import le25
out=[]
for nm,sf in le25.abre('/Users/rm/Projects/fusionfall/game-assets/beta-20100104/Effects.resourceFile'):
    r26={}; pec={}; nomes={}
    for o in sf.obj:
        if o[4]==26: v=sf.le(o); r26[o[0]]=v
        elif o[4]==114:
            try: m=sf.le(o)
            except Exception: continue
            if 'numberPerGeneration' in m: pec[m['m_GameObject']['m_PathID']]=m
        elif o[4]==1: nomes[o[0]]=sf.le(o)['m_Name']
    escolha=[14154,14169,14161,15279]
    rv0=[k for k,v in r26.items() if v['m_RotationCurve']['m_Curve'] and v['m_RotationCurve']['m_Curve'][0]['value']!=0][:1]
    r3=[k for k,v in r26.items() if len(v['m_RotationCurve']['m_Curve'])>=3][:1]
    tk=[k for k,v in r26.items() if pec.get(v['m_GameObject']['m_PathID'],{}).get('textureKeys')]
    for k in escolha+rv0+r3+tk:
        v=r26[k]; go=v['m_GameObject']['m_PathID']; p=pec[go]
        out.append('caso %d %s L=%r tam=%r ciclos=%r'%(k,nomes.get(go,'?').replace(' ','_'),p['lifeTime'],p['initialSize'],v['UV Animation']['cycles']))
        for rot,campo in (('W','m_WidthCurve'),('H','m_HeightCurve'),('R','m_RotationCurve')):
            out.append(rot+' '+';'.join('%r,%r,%r,%r'%(q['time'],q['value'],q['inSlope'],q['outSlope']) for q in v[campo]['m_Curve']))
        out.append('T '+';'.join('%r,%r,%r,%r'%(q['x'],q['y'],q['width'],q['height']) for q in p['textureKeys']))
open(sys.argv[2],'w').write('\n'.join(out)+'\n'); print('\n'.join(out))
