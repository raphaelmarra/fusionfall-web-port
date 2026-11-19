# Toda referência dos originais ao arquivo «library/unity default resources»: (arquivo, objeto, caminho do campo, PathID)
import UnityPy, sys, glob, os, json, collections
res = []
def anda(v, cam, fid, out):
    if isinstance(v, dict):
        if "m_FileID" in v and "m_PathID" in v and v["m_FileID"] == fid: out.append((cam, v["m_PathID"]))
        for k, x in v.items(): anda(x, cam + "." + k, fid, out)
    elif isinstance(v, (list, tuple)):
        for i, x in enumerate(v): anda(x, cam + "[" + str(i) + "]", fid, out)
for f in sorted(glob.glob(sys.argv[1] + "/*")):
    env = UnityPy.load(f)
    for af in {o.assets_file for o in env.objects}:
        fid = next((i + 1 for i, e in enumerate(af.externals) if "default resources" in e.path.lower()), None)
        if fid is None: continue
        for p, o in af.objects.items():
            try: t = o.read_typetree()
            except Exception: continue
            out = []; anda(t, "", fid, out)
            for cam, pid in out:
                nome = t.get("m_Name") or ""
                if not nome and isinstance(t.get("m_GameObject"), dict):
                    try: nome = af.objects[t["m_GameObject"]["m_PathID"]].read_typetree()["m_Name"]
                    except Exception: pass
                res.append([os.path.basename(f), af.name, p, o.type.name, nome, cam, pid])
json.dump(res, open(sys.argv[2], "w"))
c = collections.Counter(r[6] for r in res); print(len(res), "referências;", sorted(c.items()))
