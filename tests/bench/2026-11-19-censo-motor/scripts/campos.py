# Censo de campos dos componentes do motor no original (só leitura).
import os, sys, json, collections
R = '/Users/rm/Projects/fusionfall'
sys.path.insert(0, R + '/tools/varredura/original')
import le25, unity25
P = R + '/game-assets/beta-20100104'
ALVO = {20:'Camera',108:'Light',54:'Rigidbody',64:'MeshCollider',135:'SphereCollider',154:'TerrainCollider',143:'CharacterController',
        82:'AudioSource',81:'AudioListener',111:'Animation',137:'SkinnedMeshRenderer',23:'MeshRenderer',15:'EllipsoidParticleEmitter',
        12:'ParticleAnimator',26:'ParticleRenderer',45:'Skybox',124:'FlareLayer',128:'Font',104:'RenderSettings',92:'GUILayer',
        84:'RenderTexture',83:'AudioClip',156:'TerrainData',74:'AnimationClip',21:'Material'}
PULA = {74: {'m_RotationCurves','m_PositionCurves','m_ScaleCurves','m_FloatCurves','m_Events','m_CompressedRotationCurves'},
        156: set(), 83: {'audio data'}, 128: {'m_CharacterRects','m_KerningValues','m_PerCharacterKerning'}}
def rep(v):
    if isinstance(v, tuple): return 'bytes'
    if isinstance(v, list): return 'lista[%d]' % len(v)
    if isinstance(v, dict):
        if 'm_PathID' in v: return 'nulo' if v['m_PathID'] == 0 else 'ref'
        if set(v) <= {'x','y','z','w','r','g','b','a','rgba'}: return json.dumps({k: round(x, 4) if isinstance(x, float) else x for k, x in v.items()}, sort_keys=True)
        return 'dict'
    if isinstance(v, float): return round(v, 4)
    if isinstance(v, str): return v[:40]
    return v
stats = {c: collections.defaultdict(collections.Counter) for c in ALVO}
total = collections.Counter(); semtipo = collections.Counter()
extra = collections.defaultdict(collections.Counter)
for arq in sorted(os.listdir(P)):
    try: internos = unity25.ler_unityweb(open(os.path.join(P, arq), 'rb').read())
    except Exception: continue
    for nome, sf in internos:
        if nome.endswith('.dll'): continue
        try: f = le25.parse(sf)
        except Exception: continue
        for pid, (ini, tam, tid, cid) in f['objs'].items():
            if cid not in ALVO: continue
            total[cid] += 1
            try: d = le25.le(f, pid)
            except Exception: d = None
            if d is None: semtipo[cid] += 1; continue
            for k, v in d.items():
                if k in PULA.get(cid, ()):
                    if cid == 74 and k == 'm_FloatCurves':
                        for fc in v: extra['attr_float'][fc.get('attribute','?')] += 1
                    if cid == 74 and k == 'm_Events': extra['eventos_por_funcao'].update(e.get('functionName','?') for e in v)
                    continue
                if cid == 74 and k == 'm_FloatCurves': continue
                stats[cid][k][rep(v)] += 1
            if cid == 21:
                sh = d.get('m_Shader', {})
            if cid == 156:
                dd = d.get('m_DetailDatabase', {})
                extra['terreno']['arvores_inst'] += len(dd.get('m_TreeInstances', []))
                extra['terreno']['terrenos'] += 1
    le25._cache.clear()
out = {}
for c, nomec in ALVO.items():
    out[nomec] = {'total': total[c], 'sem_tipo': semtipo[c], 'campos': {k: cnt.most_common(12) for k, cnt in stats[c].items() if c != 156 or k in ('m_Lightmap',)}}
out['extra'] = {k: v.most_common(60) for k, v in extra.items()}
json.dump(out, open(sys.argv[1], 'w'), ensure_ascii=False, indent=1, default=str)
print('ok', dict(total))
