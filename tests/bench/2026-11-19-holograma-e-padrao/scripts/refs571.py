# Todos os referentes de sharedassets0.assets#571 (RenderTexture Dexter_Hologram) em todos os originais e classes.
import UnityPy, sys, glob, os
def anda(v, cam, fid, out):
    if isinstance(v, dict):
        if v.get("m_FileID") == fid and v.get("m_PathID") == 571: out.append(cam)
        for k, x in v.items(): anda(x, cam + "." + k, fid, out)
    elif isinstance(v, (list, tuple)):
        for i, x in enumerate(v): anda(x, cam + "[" + str(i) + "]", fid, out)
for f in sorted(glob.glob(sys.argv[1] + "/*")):
    env = UnityPy.load(f)
    for af in {o.assets_file for o in env.objects}:
        fid = 0 if af.name == "sharedassets0.assets" else next((i + 1 for i, e in enumerate(af.externals) if e.path.lower().endswith("sharedassets0.assets")), None)
        if fid is None: continue
        for p, o in af.objects.items():
            try: t = o.read_typetree()
            except Exception: continue
            out = []; anda(t, "", fid, out)
            for c in out: print(os.path.basename(f), af.name, p, o.type.name, c)
