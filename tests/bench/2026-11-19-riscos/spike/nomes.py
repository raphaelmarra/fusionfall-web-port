"""Lista os nomes que o cliente chama por string e confere cada um no assembly pós-stripping do último build."""
import os, re, sys, collections
raiz, meta = sys.argv[1], sys.argv[2]
metodos, tipos = set(), set()
for a in ("Assembly-CSharp", "Assembly-CSharp-firstpass"):
    for l in open(os.path.join(meta, f"st-{a}.txt")):
        if l.startswith("M "): metodos.add(l.split("::")[-1].strip())
        elif l.startswith("T "): tipos.add(l[2:].strip().lstrip(".").split("/")[-1].lstrip("."))
padroes = {
    "SendMessage": r'(?:SendMessage|BroadcastMessage|SendMessageUpwards)\("([A-Za-z_]\w*)"',
    "Invoke": r'(?:Invoke|InvokeRepeating|CancelInvoke|IsInvoking)\("([A-Za-z_]\w*)"',
    "StartCoroutine(string)": r'(?:StartCoroutine|StopCoroutine)\("([A-Za-z_]\w*)"',
    "SendSystemMessageBox": r'SendSystemMessageBox\([^;]*?gameObject,\s*(?:\d+,\s*)?"([A-Za-z_]\w*)"(?:,\s*"([A-Za-z_]\w*)")?',
    "GetComponent(string)": r'GetComponent\("([A-Za-z_]\w*)"\)',
    "AddComponent(string)": r'AddComponent\("([A-Za-z_]\w*)"\)',
    "Type.GetType": r'GetType\("([\w.]+)"\)',
}
achados = collections.defaultdict(set)
naoliteral = collections.Counter()
for d, _, fs in os.walk(raiz):
    if "Leitor25" in d or "/Editor" in d or "Spike" in d: continue
    for f in fs:
        if not f.endswith(".cs"): continue
        s = open(os.path.join(d, f), encoding="utf-8", errors="replace").read()
        for k, p in padroes.items():
            for m in re.finditer(p, s):
                for g in m.groups():
                    if g: achados[(k, g)].add(f)
        for m in re.finditer(r'(?:SendMessage|BroadcastMessage)\((?!")([^,)]*)', s):
            naoliteral[f] += 1
print("via\tnome\texiste_pos_stripping\tarquivos")
falta = 0
for (k, g), fs in sorted(achados.items()):
    alvo = tipos if k in ("GetComponent(string)", "AddComponent(string)", "Type.GetType") else metodos
    ok = g.split(".")[-1] in alvo
    falta += not ok
    print(f"{k}\t{g}\t{'sim' if ok else 'NAO'}\t{','.join(sorted(fs))}")
print(f"# total {len(achados)} nomes; ausentes {falta}; SendMessage com nome não literal: {dict(naoliteral)}", file=sys.stderr)
