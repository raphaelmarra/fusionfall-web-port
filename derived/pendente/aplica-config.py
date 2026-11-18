"""Volta do laço: configurações do projeto iguais às do mainData original (B18, B19) e lista fechada de shaders no
portão P2 (ScriptMapper do original) e os 13 shaders do jogo que faltavam (terreno Realtime/VertexLit e detalhes).
- InputManager: exatamente os 13 eixos do original, com os valores do original (o projeto tinha 8 eixos a mais, que
  só o FPSWalker de exemplo usa, e não tinha os 10 de joystick).
- AudioManager: Doppler Factor 0 (original).
Rodar com o Unity fechado, da raiz: python3 -I derived/pendente/aplica-config.py"""
import glob
import json
import os
import shutil
import subprocess
import sys

RAIZ = os.getcwd()
s = subprocess.run([sys.executable, "-I", "tools/varredura/original/maindata.py", "13"], capture_output=True, text=True,
                   env={**os.environ, "FF_COMPLETO": "1"}).stdout
ax = next(json.loads(l) for l in s.splitlines() if l.startswith("{"))["m_Axes"]


def v(x):
    if isinstance(x, bool):
        return "1" if x else "0"
    if isinstance(x, float):
        return repr(x) if x != int(x) else str(int(x))
    return str(x)


linhas = ["%YAML 1.1", "%TAG !u! tag:unity3d.com,2011:", "--- !u!13 &1", "InputManager:", "  m_ObjectHideFlags: 0",
          "  serializedVersion: 2", "  m_Axes:"]
for a in ax:
    linhas.append("  - serializedVersion: 3")
    for campo in ("m_Name", "descriptiveName", "descriptiveNegativeName", "negativeButton", "positiveButton", "altNegativeButton",
                  "altPositiveButton", "gravity", "dead", "sensitivity", "snap", "invert", "type", "axis", "joyNum"):
        linhas.append(f"    {campo}: {v(a[campo])}")
linhas.append("  m_UsePhysicalKeys: 0")
open("client/ProjectSettings/InputManager.asset", "w", encoding="utf-8").write("\n".join(linhas) + "\n")

p = "client/ProjectSettings/AudioManager.asset"
t = open(p, encoding="utf-8").read()
if "Doppler Factor: 1" not in t:
    sys.exit("AudioManager mudou; não apliquei")
open(p, "w", encoding="utf-8").write(t.replace("Doppler Factor: 1", "Doppler Factor: 0"))

for f in glob.glob("derived/shaders/terreno2/*.shader"):
    shutil.copy(f, "client/Assets/ShadersOriginais/")

M = "client/Assets/Editor/Migracao/Migracao.cs"
t = open(M, encoding="utf-8").read()
a = """        var nomes = new SortedSet<string>(StringComparer.Ordinal);"""
b = """        var nomes = new SortedSet<string>(StringComparer.Ordinal);
        // lista fechada: todo shader que o jogo original podia pedir por nome (ScriptMapper do mainData)
        var lojaSm = new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
        var md = lojaSm.Arquivo("maindata");
        var sm = md?.Objects.FirstOrDefault(x => x.ClassId == 94);
        if (sm != null && lojaSm.Le(md, sm)["m_Shaders"] is Dictionary<string, object> mapa && mapa["m_ObjectToName"] is object[] pares)
            foreach (object par in pares) nomes.Add(((Dictionary<string, object>)par)["second"] as string);"""
if t.count(a) != 1:
    sys.exit("IncluiShadersPedidos mudou; não apliquei")
t = t.replace(a, b)
a = """            Shader s = Shader.Find(n);"""
b = """            Shader s = Shader.Find(n) ?? Shader.Find(S5.Mundo.NomeNoUnity6(n));"""
if t.count(a) != 1:
    sys.exit("Shader.Find mudou; não apliquei")
t = t.replace(a, b)
open(M, "w", encoding="utf-8").write(t)
print(f"InputManager com {len(ax)} eixos do original; Doppler 0; {len(glob.glob('derived/shaders/terreno2/*.shader'))} shaders instalados; P2 com o ScriptMapper")
