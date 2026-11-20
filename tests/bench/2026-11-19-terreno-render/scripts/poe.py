"""Põe uma lista de ações na fila do robô. Uso: python -I poe.py <pasta fila> <nome> '<json>'
No JSON, {"js":"arquivo.js"} vira {"avalia": conteúdo} e {"js":"gancho.js","arg":"pula"} vira {"avalia":"(conteúdo)('pula')"}."""
import json, os, sys
aqui = os.path.dirname(os.path.abspath(__file__))
fila, nome, lista = sys.argv[1], sys.argv[2], json.loads(sys.argv[3])
out = []
for a in lista:
    if "js" in a:
        src = open(os.path.join(aqui, a["js"]), encoding="utf-8").read().strip()
        if "arg" in a: src = "(" + src + ")(" + json.dumps(a["arg"]) + ")"
        out.append({"avalia": src})
    else:
        out.append(a)
os.makedirs(fila, exist_ok=True)
tmp = os.path.join(fila, nome + ".tmp")
json.dump(out, open(tmp, "w", encoding="utf-8"), ensure_ascii=False)
os.rename(tmp, os.path.join(fila, nome + ".json"))
print("posto", nome, len(out), "ações")
