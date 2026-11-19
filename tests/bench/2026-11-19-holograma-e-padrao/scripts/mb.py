import UnityPy, sys
env = UnityPy.load(sys.argv[1])
for o in env.objects:
    if o.assets_file.name != "sharedassets0.assets" or o.type.name != "MonoBehaviour": continue
    try: t = o.read_typetree()
    except Exception: continue
    s = repr(t)
    if "'m_PathID': 571" in s or "DexterRT" in s:
        go = o.assets_file.objects[t["m_GameObject"]["m_PathID"]].read_typetree()["m_Name"]
        print(o.path_id, go, {k: v for k, v in t.items() if "571" in repr(v) or k in ("DexterRT", "Hologram", "m_Enabled")})
