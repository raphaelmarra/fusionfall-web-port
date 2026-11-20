# Gera as listas de ações do robô para as rodadas da carga do mundo (2026-11-19).
# Uso: python3 -I gera-acoes.py   (grava acoes-A.json, acoes-Bj.json, acoes-B.json nesta pasta)
# Sonda: SendMessage("Map_XX_YY", "__sonda") para cada tile com bundle. O Unity escreve no console
# "object Map_XX_YY not found" quando a cena do tile não está carregada; sem essa linha, a raiz existe.
# Contador: embrulha drawElements/drawArrays do WebGL e conta quadros (rAF); lido a cada sonda.
import json, os

PASTA = os.path.dirname(os.path.abspath(__file__))
TILES = ["00_00", "00_01", "00_02", "01_00", "01_01", "01_02", "02_00", "02_01", "02_02",
         "10_00", "10_01", "10_02", "11_00", "11_01", "11_02", "11_03", "11_04",
         "12_00", "12_01", "12_02", "12_03", "12_04", "13_00", "13_01", "13_02", "13_03", "13_04",
         "14_00", "14_01", "14_02", "14_03", "14_12", "14_14", "15_00", "15_01", "15_02", "15_03", "15_12"]

INSTALA = ("(()=>{if(!window.__dc){const c={d:0,v:0,f:0};window.__dc=c;"
           "for(const P of [WebGL2RenderingContext.prototype,WebGLRenderingContext.prototype]){"
           "for(const m of ['drawElements','drawArrays','drawElementsInstanced','drawArraysInstanced','drawRangeElements']){"
           "const o=P[m];if(!o)continue;const iv=m==='drawRangeElements'?3:1;"
           "P[m]=function(...a){c.d++;c.v+=(a[iv]|0);return o.apply(this,a)}}}"
           "const t=()=>{c.f++;requestAnimationFrame(t)};requestAnimationFrame(t)}"
           "return JSON.stringify(window.__dc)})()")

SONDA = ("(()=>{const n=" + json.dumps(["Map_" + t for t in TILES] + ["Map_" + t + "/Map_" + t for t in TILES]) + ";"
         "for(const x of n){try{window.ffUnity.SendMessage(x,'__sonda')}catch(e){}}"
         "const c=window.__dc||{};return JSON.stringify({t:performance.now()|0,d:c.d,v:c.v,f:c.f})})()")


def sonda(nome):
    return [{"avalia": SONDA}, {"captura": nome}]


def rodada(movimento, total_s=120, passo_s=10, prefixo="x"):
    """movimento: None (parado) ou lista de ações de tecla repetida até completar cada intervalo."""
    acoes = [{"clique": [600, 250]}, {"espera": 1}, {"avalia": INSTALA}] + sonda(prefixo + "-000")
    marcos = [5, 15, 30, 45, 60, 75, 90, 105, 120]
    t = 0
    for m in marcos:
        falta = m - t
        if movimento is None:
            acoes.append({"espera": falta})
        else:
            ms_total = 0
            i = 0
            while ms_total < falta * 1000:
                a = dict(movimento[i % len(movimento)])
                acoes.append(a)
                ms_total += a["ms"]
                i += 1
        t = m
        acoes += sonda(f"{prefixo}-{m:03d}")
    return acoes


def grava(nome, acoes):
    with open(os.path.join(PASTA, nome), "w") as f:
        json.dump(acoes, f, ensure_ascii=False, indent=0)
    print(nome, len(acoes), "ações")


grava("acoes-A.json", rodada(None, prefixo="A"))
# B': parado no mesmo lugar, mas com tecla: frente 300 ms, trás 300 ms (posição quase igual)
grava("acoes-Bj.json", rodada([{"tecla": "w", "ms": 300}, {"tecla": "s", "ms": 300}], prefixo="Bj"))
# B: andando 120 s, teclas por 3 s (mais frente que lado, para atravessar tiles)
grava("acoes-B.json", rodada([{"tecla": "w", "ms": 3000}, {"tecla": "w", "ms": 3000}, {"tecla": "d", "ms": 3000},
                               {"tecla": "w", "ms": 3000}, {"tecla": "w", "ms": 3000}, {"tecla": "a", "ms": 3000}], prefixo="B"))


# C: anda 33 s de costas (tecla s; na frente do ponto de entrada há uma plataforma que bloqueia o w) e depois fica parado 75 s, com sonda a cada 5–15 s.
def rodada_c(prefixo="C"):
    acoes = [{"clique": [600, 250]}, {"espera": 1}, {"avalia": INSTALA}] + sonda(prefixo + "-000")
    passos = [{"tecla": "s", "ms": 3000}] * 5 + [{"tecla": "s", "ms": 3000}] + [{"tecla": "s", "ms": 3000}] * 5
    t = 0.0
    for i, p in enumerate(passos):
        acoes.append(dict(p))
        t += p["ms"] / 1000
        if i in (4, 10):
            acoes += sonda(f"{prefixo}-anda-{round(t):03d}")
    for m in [5, 10, 20, 30, 45, 60, 75]:
        acoes.append({"espera": m - (0 if m == 5 else [5, 10, 20, 30, 45, 60, 75][[5, 10, 20, 30, 45, 60, 75].index(m) - 1])})
        acoes += sonda(f"{prefixo}-parado-{m:03d}")
    return acoes


grava("acoes-C.json", rodada_c())
# D: só para ler a posição salva pelo servidor (LoadPosition) e o conjunto carregado parado.
grava("acoes-D.json", [{"clique": [600, 250]}, {"espera": 1}, {"avalia": INSTALA}] + sonda("D-000")
      + [{"espera": 5}] + sonda("D-005") + [{"espera": 15}] + sonda("D-020"))


# E: warp para o centro do tile 11_01 (área aberta, Genius Grove), sonda parado 15 s, anda 20 s com w
# (sonda a cada 5 s) e fica parado 60 s. Roteiro do warp: tests/bench/2026-11-19-provas-navegador/resultados.md.
def rodada_e(prefixo="E", destino="11 1"):
    acoes = [{"espera": 3}, {"avalia": INSTALA},
             {"aperta": "Enter"}, {"espera": 1}, {"texto": "/warp " + destino}, {"espera": 0.5}, {"clique": [307, 625]},
             {"espera": 2}, {"clique": [912, 137]}, {"espera": 13}] + sonda(prefixo + "-pouso-000")
    acoes += [{"espera": 5}] + sonda(prefixo + "-pouso-005") + [{"espera": 10}] + sonda(prefixo + "-pouso-015")
    for i in range(4):
        acoes += [{"tecla": "w", "ms": 5000}] + sonda(f"{prefixo}-anda-{5 * (i + 1):03d}")
    t = 0
    for m in [5, 10, 20, 30, 45, 60]:
        acoes += [{"espera": m - t}] + sonda(f"{prefixo}-parado-{m:03d}")
        t = m
    return acoes


grava("acoes-E.json", rodada_e())


# F: igual à E, com warp para o centro do 13_02 (Sector V, sem monstros).
grava("acoes-F.json", rodada_e("F", "13 2"))
