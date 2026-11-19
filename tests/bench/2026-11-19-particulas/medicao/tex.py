import sys; sys.path.insert(0,sys.argv[1]); import le25
sf=le25.SF(open('/Users/rm/Projects/fusionfall/derived/beta-20100104/main/sharedassets0.assets','rb').read())
for o in sf.obj:
    if o[0]==193:
        v=sf.le(o); print({k:(len(x) if isinstance(x,(bytes,list)) else x) for k,x in v.items()})
