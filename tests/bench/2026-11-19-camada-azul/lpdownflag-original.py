# Lê o MonoBehaviour cnOptionMode no main.unity3d original e mostra o tamanho dos arrays usados no OnGUI.
import sys, UnityPy
env = UnityPy.load(sys.argv[1])
for o in env.objects:
    if o.class_id != 114: continue
    try: t = o.read_typetree()
    except Exception: continue
    if "LPDownFlag" not in t: continue
    for k in ["NameRect", "SelRect", "tabName", "LPDownFlag", "LRadioBox", "LPDownBox", "Box"]:
        v = t.get(k); print(k, "ausente" if v is None else f"tamanho {len(v)}: {str(v)[:120]}")
