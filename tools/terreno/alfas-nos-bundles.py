# Conta os tiles cujo mapa de alfa do terreno saiu no padrão (só a camada 0) nos bundles convertidos.
# Uso: .venv/bin/python -I tools/terreno/alfas-nos-bundles.py derived/webgl-trabalho/bundles/mundo
import UnityPy, sys, glob, numpy as np, os
ok=bad=0; badl=[]
for b in sorted(glob.glob(sys.argv[1]+'/map_*')):
    if b.endswith('.manifest'): continue
    env=UnityPy.load(b); al=[]
    for o in env.objects:
        if o.type.name=='Texture2D':
            d=o.read()
            if d.m_Name.startswith('SplatAlpha'):
                im=np.asarray(d.image.convert('RGBA')).astype(float)/255; al.append((d.m_Name, im.reshape(-1,4).mean(0)))
    if not al: continue
    nonzero_other = sum(m[1:].sum() if n=='SplatAlpha 0' else m.sum() for n,m in al)
    default = nonzero_other < 1e-6 and any(n=='SplatAlpha 0' and abs(m[0]-1)<1e-6 for n,m in al)
    if default: bad+=1; badl.append(os.path.basename(b))
    else: ok+=1
print('tiles com alfa padrao (so camada 0):', bad, ' com alfa pintado:', ok); print(badl[:8])
