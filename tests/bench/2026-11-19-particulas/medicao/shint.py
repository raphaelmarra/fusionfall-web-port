import sys, glob, os, collections; sys.path.insert(0,sys.argv[1]); import le25
g=collections.defaultdict(list)
fs=['/Users/rm/Projects/fusionfall/derived/beta-20100104/main/sharedassets0.assets','/Users/rm/Projects/fusionfall/derived/beta-20100104/main/mainData']+sorted(glob.glob('/Users/rm/Projects/fusionfall/game-assets/beta-20100104/*'))
for f in fs:
    try: itens=le25.abre(f)
    except Exception: continue
    for nm,sf in itens:
        if 21 not in sf.tipos: continue
        for o in sf.obj:
            if o[4]!=21: continue
            try: v=sf.le(o)
            except Exception: continue
            s=v['m_Shader']; fid=s['m_FileID']
            if fid>0 and 'default resources' in sf.ext[fid-1].lower():
                props=[c['first']['name'] for c in v['m_SavedProperties']['m_Colors']]
                g[s['m_PathID']].append((os.path.basename(f),v['m_Name'],props))
for k,l in sorted(g.items()):
    print(k,len(l), collections.Counter(x[0] for x in l).most_common(4), [x[1] for x in l[:8]])
print('SWORD props', [x for k,l in g.items() for x in l if 'Sword' in x[1]])
