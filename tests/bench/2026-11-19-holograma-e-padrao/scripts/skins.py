import UnityPy, sys
env = UnityPy.load(sys.argv[1])
alvos = {"cnOptionMode": "pMenuSkin", "CnGuiChat": "pMenuSkin", "CnGuiEUALA": "skinCurSkin"}
estilos = ["m_horizontalSlider", "m_horizontalSliderThumb", "m_verticalScrollbar", "m_verticalScrollbarThumb", "m_textArea", "m_box", "m_button"]
for af in {o.assets_file for o in env.objects}:
    for p, o in af.objects.items():
        if o.type.name != "MonoBehaviour": continue
        try: t = o.read_typetree()
        except Exception: continue
        s = t.get("m_Script", {})
        try: cls = af.objects[s["m_PathID"]].read_typetree()["m_ClassName"] if s.get("m_FileID") == 0 else None
        except Exception: cls = None
        if cls not in alvos: continue
        sk = t.get(alvos[cls]); 
        if not sk or sk["m_FileID"] != 0 or not sk["m_PathID"]: print(cls, "skin", sk); continue
        k = af.objects[sk["m_PathID"]].read_typetree()
        dr = next(i + 1 for i, e in enumerate(af.externals) if "default resources" in e.path)
        lin = []
        for e in estilos:
            st = k[e]
            for est in ("m_Normal", "m_Hover", "m_Active", "m_Focused", "m_OnNormal"):
                b = st[est]["m_Background"]
                lin.append(f"{e[2:]}.{est[2:]}=" + (f"PADRÃO {b['m_PathID']}" if b["m_FileID"] == dr else ("-" if not b["m_PathID"] else "próprio")))
        print(af.name, cls, alvos[cls], "->", k["m_Name"]); print("   ", "; ".join(x for x in lin if not x.endswith("=-")))
