"""Volta do laço para os objetos de configuração do original (mainData): TimeManager, AudioManager, PhysicsManager,
InputManager e a lista fechada de shaders do jogo (ScriptMapper, classe 94), contra o projeto Unity 6.
Saída: tabela de valores iguais e diferentes. Uso: python3 -I tools/cobertura/configuracoes.py [saida_dir]"""
import json
import os
import re
import subprocess
import sys

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PS = os.path.join(RAIZ, "client/ProjectSettings")


def original(classe):
    saida = subprocess.run([sys.executable, "-I", os.path.join(RAIZ, "tools/varredura/original/maindata.py"), str(classe)],
                           capture_output=True, text=True, env={**os.environ, "FF_COMPLETO": "1"}).stdout
    for l in saida.splitlines():
        if l.startswith("{"):
            return json.loads(l)
    return None


def yaml(arq, chave):
    s = open(os.path.join(PS, arq), encoding="utf-8").read()
    m = re.search(r"^\s*" + re.escape(chave) + r":[ \t]*(.*)$", s, re.M)
    return m.group(1).strip() if m else None


def num(x):
    try:
        return float(re.sub(r"[{}xyz: ,]", "", x)) if isinstance(x, str) and not x.startswith("{") else float(x)
    except Exception:
        return x


def main():
    saida = sys.argv[1] if len(sys.argv) > 1 else os.path.join(RAIZ, "tests/bench/2026-11-18-cobertura")
    os.makedirs(saida, exist_ok=True)
    linhas = ["gerenciador\tcampo\toriginal\tprojeto\tigual"]

    def confere(ger, campo, vo, vp, tol=1e-6):
        try:
            igual = abs(float(vo) - float(vp)) <= tol
        except Exception:
            igual = str(vo) == str(vp)
        linhas.append(f"{ger}\t{campo}\t{vo}\t{vp}\t{'sim' if igual else 'NÃO'}")

    t = original(5)
    confere("TimeManager", "Fixed Timestep", t["Fixed Timestep"], eval(yaml("TimeManager.asset", "m_Count") or "0") / 141120000)
    confere("TimeManager", "m_TimeScale", t["m_TimeScale"], yaml("TimeManager.asset", "m_TimeScale"))
    a = original(11)
    confere("AudioManager", "m_Volume", a["m_Volume"], yaml("AudioManager.asset", "m_Volume"))
    confere("AudioManager", "Doppler Factor", a["Doppler Factor"], yaml("AudioManager.asset", "Doppler Factor"))
    p = original(55)
    g = re.findall(r"-?[\d.]+", yaml("DynamicsManager.asset", "m_Gravity") or "")
    confere("PhysicsManager", "m_Gravity.y", p["m_Gravity"]["y"], g[1] if len(g) > 1 else None, 1e-4)
    confere("PhysicsManager", "m_BounceThreshold", p["m_BounceThreshold"], yaml("DynamicsManager.asset", "m_BounceThreshold"))
    confere("PhysicsManager", "m_MaxAngularVelocity", p["m_MaxAngularVelocity"], yaml("DynamicsManager.asset", "m_DefaultMaxAngularSpeed"))
    confere("PhysicsManager", "m_SolverIterationCount", p["m_SolverIterationCount"], yaml("DynamicsManager.asset", "m_DefaultSolverIterations"))
    confere("PhysicsManager", "m_RaycastsHitTriggers", int(p["m_RaycastsHitTriggers"]), yaml("DynamicsManager.asset", "m_QueriesHitTriggers"))
    # InputManager: cada eixo do original contra o eixo de mesmo nome no projeto
    i = original(13)
    proj = open(os.path.join(PS, "InputManager.asset"), encoding="utf-8").read()
    blocos = re.split(r"\n  - serializedVersion: \d+\n", proj)
    eixos = {}
    for b in blocos[1:]:
        m = re.search(r"m_Name: (.*)", b)
        if m:
            eixos.setdefault(m.group(1).strip(), b)
    for ax in i["m_Axes"]:
        b = eixos.get(ax["m_Name"])
        if b is None:
            linhas.append(f"InputManager\t{ax['m_Name']}\texiste\tausente\tNÃO")
            continue
        for campo in ("dead", "sensitivity", "gravity", "type", "axis", "negativeButton", "positiveButton", "altNegativeButton", "altPositiveButton", "snap", "invert"):
            m = re.search(r"^\s*" + campo + r":[ \t]*(.*)$", b, re.M)
            vp = m.group(1).strip() if m else None
            vo = ax[campo]
            if isinstance(vo, bool):
                vo = int(vo)
            confere("InputManager", f"{ax['m_Name']}.{campo}", vo, vp)
    extras = [n for n in eixos if n not in {ax["m_Name"] for ax in i["m_Axes"]}]
    linhas.append(f"InputManager\teixos a mais no projeto\t0\t{len(extras)}: {', '.join(extras)}\t{'sim' if not extras else 'NÃO'}")
    # ScriptMapper: lista fechada dos shaders que o jogo pode pedir por nome
    sm = original(94)
    nomes = sorted({x["second"] for x in sm["m_Shaders"]["m_ObjectToName"]})
    instalados = set()
    for raiz in (os.path.join(RAIZ, "client/Assets/ShadersOriginais"), os.path.join(RAIZ, "client/Assets/Resources/ShadersPortados")):
        for f in os.listdir(raiz) if os.path.isdir(raiz) else []:
            if f.endswith(".shader"):
                m = re.search(r'Shader\s+"([^"]+)"', open(os.path.join(raiz, f), encoding="utf-8", errors="replace").read())
                if m:
                    instalados.add(m.group(1))
    faltam = [n for n in nomes if n not in instalados]
    open(os.path.join(saida, "shaders-scriptmapper.txt"), "w", encoding="utf-8").write(
        f"ScriptMapper do original: {len(nomes)} nomes; instalados no projeto: {len(nomes) - len(faltam)}; faltam: {len(faltam)}\n" + "\n".join(faltam) + "\n")
    linhas.append(f"ScriptMapper\tshaders instalados\t{len(nomes)}\t{len(nomes) - len(faltam)}\t{'sim' if not faltam else 'NÃO'}")
    open(os.path.join(saida, "configuracoes.tsv"), "w", encoding="utf-8").write("\n".join(linhas) + "\n")
    dif = [l for l in linhas[1:] if l.endswith("NÃO")]
    print(f"{len(linhas) - 1} valores conferidos; {len(dif)} diferentes")
    for l in dif:
        print("  " + l.replace("\t", " | "))
    print(f"shaders que faltam ({len(faltam)}):", ", ".join(faltam[:40]))


if __name__ == "__main__":
    main()
