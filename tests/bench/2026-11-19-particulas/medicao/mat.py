import sys, json; sys.path.insert(0,sys.argv[1]); import le25
sf=le25.SF(open('/Users/rm/Projects/fusionfall/derived/beta-20100104/main/sharedassets0.assets','rb').read())
print('ext',sf.ext)
mats={}
for o in sf.obj:
    if o[4]==21:
        v=sf.le(o)
        if 'Sword' in v['m_Name'] or 'Trail' in v['m_Name']: print(o[0], json.dumps(v, default=str)[:1500])
    if o[4]==114:
        try: v=sf.le(o)
        except Exception: continue
        if 'mat' in v and len(v)<8: print('MB',o[0],v)
