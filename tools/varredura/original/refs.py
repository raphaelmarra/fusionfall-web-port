import os,re,sys,collections
A='/Users/rm/Projects/fusionfall/client/Assets'
guid2path={}
for d,_,fs in os.walk(A):
    for f in fs:
        if f.endswith('.meta'):
            p=os.path.join(d,f)
            with open(p,errors='ignore') as h:
                for l in h:
                    if l.startswith('guid:'): guid2path[l.split()[1]]=p[:-5]; break
fids={}
hdr=re.compile(rb'^--- !u!(\d+) &(-?\d+)',re.M)
def ids(path):
    if path not in fids:
        try: data=open(path,'rb').read()
        except: fids[path]=None; return None
        fids[path]={int(m.group(2)):int(m.group(1)) for m in hdr.finditer(data)}
    return fids[path]
ref=re.compile(r'\{fileID: (-?\d+), guid: ([0-9a-f]{32}), type: (\d)\}')
conv=A+'/Convertido'
tot=collections.Counter(); porTarget=collections.Counter(); porTile={}
for f in sorted(os.listdir(conv)):
    if not (f.startswith('Map_') and f.endswith('.prefab')): continue
    txt=open(os.path.join(conv,f),errors='ignore').read()
    c=collections.Counter()
    # m_Mesh and m_Materials refs
    for kind,pat in (('mesh',r'm_Mesh: (\{[^}]*\})'),('mat',r'^  - (\{fileID: -?\d+, guid: [0-9a-f]+, type: 2\})')):
        for m in re.finditer(pat,txt,re.M):
            r=ref.match(m.group(1))
            if not r: c[kind+'_nulo_ou_local']+=1; continue
            fid,g=int(r.group(1)),r.group(2)
            if fid==0: c[kind+'_zero']+=1; continue
            p=guid2path.get(g)
            if not p: c[kind+'_guid_ausente']+=1; continue
            i=ids(p)
            if i is None or fid not in i:
                c[kind+'_fileid_ausente']+=1; porTarget[(kind,os.path.basename(p))]+=1
            else: c[kind+'_ok']+=1
    porTile[f]=c; tot+=c
print(tot)
for k,v in porTarget.most_common(15): print(v,k)
for f in ['Map_00_00.prefab','Map_01_01.prefab','Map_01_03.prefab','Map_12_03.prefab']: print(f,dict(porTile.get(f,{})))
