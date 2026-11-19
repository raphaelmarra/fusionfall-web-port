# Tamanho de todo campo bool[] público (LPDownFlag, bAlert, bButtonDown, bButtonUp, bAnimScrollUp, bAnimScrollDown) nos MonoBehaviours do main.unity3d original.
import sys, UnityPy
CAMPOS = ["LPDownFlag", "bAlert", "bButtonDown", "bButtonUp", "bAnimScrollUp", "bAnimScrollDown"]
for o in UnityPy.load(sys.argv[1]).objects:
    if o.class_id != 114: continue
    try: t = o.read_typetree()
    except Exception: continue
    for k in CAMPOS:
        if k in t: print(o.path_id, k, len(t[k]), t[k])
