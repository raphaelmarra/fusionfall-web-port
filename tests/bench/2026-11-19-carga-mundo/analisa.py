# Lê o bruto.json.gz e o relatorio.json de uma rodada da carga do mundo e imprime a série por sonda:
# tiles com a cena carregada (raiz Map_XX_YY presente), desenhos por quadro e quadros por segundo,
# e as cargas (LoadWWW, LoadPosition, coletas "Unloading ... Serialized files now loaded").
# Uso: python3 -I analisa.py <pasta-da-rodada>
import gzip, json, os, re, sys

pasta = sys.argv[1]
d = json.load(gzip.open(os.path.join(pasta, "bruto.json.gz")))
rel = json.load(open(os.path.join(pasta, "relatorio.json")))
T = d["textos"]
t0 = d["meta"]["t_navegacao"]

eventos = [(round((e[0] - t0) / 1000, 1), T[e[3]]) for e in d["eventos"] if e[1] == "console"]

# cargas e marcos
print("== marcos ==")
for t, s in eventos:
    if "LoadPosition" in s or "conexão ao shard" in s or "Serialized files now loaded" in s:
        print(f"{t:7.1f}  {s.strip()[:110]}")
www = [t for t, s in eventos if s.startswith("LoadWWW")]
print(f"LoadWWW: {len(www)} linhas; primeira {min(www) if www else '-'} s; última {max(www) if www else '-'} s")

# sondas: agrupa as linhas SendMessage pelo instante (cada sonda escreve 38 linhas no mesmo instante)
print("== sondas (tiles com cena carregada) ==")
grupos = {}
for t, s in eventos:
    m = re.match(r"SendMessage: object (Map_\d\d_\d\d)(/Map_\d\d_\d\d)? (not found|does not have receiver)", s)
    if m:
        # com caminho (Map_x/Map_x): conteúdo do tile; sem caminho: só o invólucro do conversor
        chave = m.group(1) + ("" if m.group(2) else "*")
        grupos.setdefault(t, {})[chave] = m.group(3) != "not found"
# junta grupos a menos de 0,3 s
ordem = sorted(grupos)
sondas = []
for t in ordem:
    if sondas and t - sondas[-1][0] < 0.3:
        sondas[-1][1].update(grupos[t])
    else:
        sondas.append((t, dict(grupos[t])))

valores = [(a["aos_s"], json.loads(a["valor"])) for a in rel["meta"].get("acoes", [])
           if "valor" in a and a["valor"].startswith("{\"t\"")]
ant = None
for i, (t, mapa) in enumerate(sondas):
    com_caminho = any(not k.endswith("*") for k in mapa)
    if com_caminho:
        carregados = sorted(k[4:] for k, v in mapa.items() if v and not k.endswith("*"))
        vazios = sorted(k[4:-1] for k, v in mapa.items() if v and k.endswith("*") and not mapa.get(k[:-1]))
    else:
        carregados = sorted(k[4:-1] for k, v in mapa.items() if v)
        vazios = []
    linha = f"{t:7.1f} s  {len(carregados):2d} tiles: {' '.join(carregados)}" + (f"  [invólucro vazio: {' '.join(vazios)}]" if vazios else "")
    if i < len(valores):
        _, v = valores[i]
        if ant is not None and v["f"] > ant["f"]:
            df = v["f"] - ant["f"]
            dt = (v["t"] - ant["t"]) / 1000
            linha += f"  | desenhos/quadro {(v['d'] - ant['d']) / df:7.0f}  vértices/quadro {(v['v'] - ant['v']) / df / 1000:6.0f} mil  {df / dt:4.0f} q/s"
        ant = v
    print(linha)

acoes = [a for a in rel["meta"].get("acoes", []) if "tecla" in a]
if acoes:
    print(f"== teclas: {len(acoes)} ({', '.join(sorted(set(a['tecla'] for a in acoes)))}), de {acoes[0]['aos_s']} s a {acoes[-1]['aos_s']} s ==")
