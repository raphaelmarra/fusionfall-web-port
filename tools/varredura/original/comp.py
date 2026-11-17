import os,sys,re,collections
sys.path.insert(0,sys.argv[1]); import le25
R='/Users/rm/Projects/fusionfall'; C=R+'/client/Assets/Convertido'
tiles=[a for a in sys.argv[2:]] or sorted(f[:-7] for f in os.listdir(C) if f.startswith('Map_') and f.endswith('.prefab'))
orig=collections.Counter(); conv=collections.Counter()
for t in tiles:
    x=le25.arquivo('buildplayer-'+t.lower())
    if x is None: orig['ARQUIVO?']+=1; continue
    for pid,(ini,tam,tid,cid) in x['objs'].items(): orig[cid]+=1
    txt=open(f'{C}/{t}.prefab','rb').read()
    for m in re.finditer(rb'^--- !u!(\d+) ',txt,re.M): conv[int(m.group(1))]+=1
print('tiles',len(tiles))
nomes={1:'GameObject',4:'Transform',33:'MeshFilter',23:'MeshRenderer',25:'Renderer',64:'MeshCollider',135:'SphereCollider',65:'BoxCollider',136:'CapsuleCollider',54:'Rigidbody',111:'Animation',82:'AudioSource',114:'MonoBehaviour',154:'TerrainCollider',218:'Terrain',156:'TerrainData',137:'SkinnedMeshRenderer',26:'ParticleRenderer(2.x)',12:'ParticleAnimator',15:'EllipsoidEmitter',198:'ParticleSystem',199:'ParticleSystemRenderer',108:'Light',20:'Camera',1001:'PrefabInstance'}
for k in sorted(set(orig)|set(conv), key=lambda k:-max(orig[k],conv[k])):
    print(k,nomes.get(k,'?'),orig[k],conv[k])
