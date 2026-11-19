# Conta chamadas de GUI/GUILayout que usam o estilo padrão do skin (sem argumento GUIStyle) no código decompilado.
import re, sys, os, collections
raiz = sys.argv[1]
# função -> (estilo padrão, nº de argumentos sem estilo para GUI.*)
F = {"Box": ("box", 2), "Button": ("button", 2), "RepeatButton": ("button", 2), "Toggle": ("toggle", 3), "TextField": ("textField", (2, 3)),
     "TextArea": ("textArea", (2, 3)), "PasswordField": ("textField", (3, 4)), "HorizontalSlider": ("horizontalSlider+Thumb", 4),
     "VerticalSlider": ("verticalSlider+Thumb", 4), "HorizontalScrollbar": ("horizontalScrollbar", 5), "VerticalScrollbar": ("verticalScrollbar", 5),
     "Window": ("window", 4), "BeginScrollView": ("scrollbars", (3, 4)), "SelectionGrid": ("button", 4), "Toolbar": ("button", 3)}
def args(s, i):
    n, a, cur = 0, [], ""
    while i < len(s):
        ch = s[i]
        if ch in "([{": n += 1
        if ch in ")]}":
            if n == 0: a.append(cur); return a
            n -= 1
        if ch == "," and n == 0: a.append(cur); cur = ""
        else: cur += ch
        i += 1
    return a
cont = collections.Counter(); ex = collections.defaultdict(list)
for d, _, fs in os.walk(raiz):
    for f in fs:
        if not f.endswith(".cs"): continue
        s = open(os.path.join(d, f), encoding="utf-8", errors="replace").read()
        for m in re.finditer(r"\bGUI(Layout)?\.(\w+)\(", s):
            fn = m.group(2)
            if fn not in F: continue
            a = args(s, m.end()); est, k = F[fn]
            ks = k if isinstance(k, tuple) else (k,)
            lay = bool(m.group(1))
            semestilo = not any("GUIStyle" in x or "skin." in x or "GetStyle" in x or "Style" in x for x in a)
            if semestilo:
                chave = ("GUILayout." if lay else "GUI.") + fn
                cont[chave] += 1
                if len(ex[chave]) < 3: ex[chave].append(f + ":" + str(s.count("\n", 0, m.start()) + 1))
for k, v in cont.most_common(): print(v, k, ex[k])
