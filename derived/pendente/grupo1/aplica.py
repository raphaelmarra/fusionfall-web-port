"""Grupo 1 das auditorias de 2026-11-19 (docs/AUDITORIA.md, seção 5). Rodar com o Unity PARADO.
Cada passo confere se já foi aplicado; rodar de novo é seguro.
  1. runInBackground = true no build (C1: original 1, convertido 0).
  2. Panel_UserClothes executionOrder -1 -> 1 (MY STUFF coberto; derived/pendente/grupo3/resultados.md).
  3. Regra Thread.Sleep -> Compat25.Dorme no trocas.py (E1: 3 chamadas sem a espera do original).
  4. PlayerPrefs.Set* -> Compat25.PrefsSet* com Save (E1/F1: o código nunca chama Save; no WebGL a gravação
     em disco só acontece no Save; o web player 2.5 gravava ao sair).
  5. autologin.js (roteiro de teste): para o laço de Play quando o jogo entra no mundo ou no tutorial.
  6. Roda o trocas.py.
Uso: python3 -I derived/pendente/grupo1/aplica.py [--raiz <pasta>]"""
import os, subprocess, sys

R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))))
if "--raiz" in sys.argv:
    R = os.path.abspath(sys.argv[sys.argv.index("--raiz") + 1])


def le(p): return open(os.path.join(R, p), encoding="utf-8").read()
def grava(p, s): open(os.path.join(R, p), "w", encoding="utf-8").write(s)


def troca(p, velho, novo, marca, rotulo):
    s = le(p)
    if marca in s:
        print(f"{rotulo}: já aplicado"); return
    assert s.count(velho) == 1, f"{rotulo}: âncora não encontrada uma vez em {p}"
    grava(p, s.replace(velho, novo, 1)); print(f"{rotulo}: aplicado")


# 1. runInBackground
troca("client/Assets/Editor/Fase1/ConversorDeBundles.cs",
      "        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;\n",
      "        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;\n"
      "        PlayerSettings.runInBackground = true;   // C1 (2026-11-19): igual ao original (runInBackground 1 no mainData)\n",
      "PlayerSettings.runInBackground = true;", "1 runInBackground")

# 2. ordem de execução do Panel_UserClothes
meta = next(p for p in ["client/Assets/Scripts/FusionFall/Panel_UserClothes.cs.meta",
                        "client/Assets/Plugins/FusionFall/Panel_UserClothes.cs.meta"] if os.path.exists(os.path.join(R, p)))
s = le(meta)
if "executionOrder: 1\n" in s:
    print("2 executionOrder: já aplicado")
else:
    assert s.count("executionOrder: -1\n") == 1, "2 executionOrder: valor -1 não encontrado"
    grava(meta, s.replace("executionOrder: -1\n", "executionOrder: 1\n")); print("2 executionOrder: aplicado")

# 3 e 4. regras no trocas.py
regras = '''    ("Thread.Sleep", r"\\bThread\\.Sleep\\(", "Compat25.Dorme(", "Compat25.Dorme(",
     "no WebGL Thread.Sleep volta na hora; Compat25.Dorme prende como o original (E1, 2026-11-19)"),
    ("PlayerPrefs.SetInt", r"\\bPlayerPrefs\\.SetInt\\(", "Compat25.PrefsSetInt(", "Compat25.PrefsSetInt(",
     "o código nunca chama Save; no WebGL só o Save grava; o web player 2.5 gravava ao sair (E1/F1, 2026-11-19)"),
    ("PlayerPrefs.SetFloat", r"\\bPlayerPrefs\\.SetFloat\\(", "Compat25.PrefsSetFloat(", "Compat25.PrefsSetFloat(",
     "mesma razão do PlayerPrefs.SetInt"),
    ("PlayerPrefs.SetString", r"\\bPlayerPrefs\\.SetString\\(", "Compat25.PrefsSetString(", "Compat25.PrefsSetString(",
     "mesma razão do PlayerPrefs.SetInt"),
]'''
s = le("tools/compat/trocas.py")
if '("Thread.Sleep"' in s:
    print("3-4 regras: já aplicado")
else:
    i = s.index("\n]", s.index("REGRAS = ["))
    grava("tools/compat/trocas.py", s[:i] + "\n" + regras + s[i + 2:]); print("3-4 regras: aplicado")

troca("client/Assets/Plugins/FusionFall/Compat/Compat25.cs",
      "public static class Compat25\n{\n",
      "public static class Compat25\n{\n"
      "    // PlayerPrefs (2026-11-19, E1/F1): o código do jogo nunca chama Save. O web player 2.5 gravava ao sair;\n"
      "    // no WebGL a aba fecha sem esse passo. Gravar a cada mudança preserva o efeito do original.\n"
      "    public static void PrefsSetInt(string k, int v) { PlayerPrefs.SetInt(k, v); PlayerPrefs.Save(); }\n"
      "    public static void PrefsSetFloat(string k, float v) { PlayerPrefs.SetFloat(k, v); PlayerPrefs.Save(); }\n"
      "    public static void PrefsSetString(string k, string v) { PlayerPrefs.SetString(k, v); PlayerPrefs.Save(); }\n",
      "PrefsSetInt(string k", "4 Compat25 PlayerPrefs")

# 5. roteiro de teste
troca("client/Assets/Editor/Fase1/autologin.js.txt",
      "    if (!loginOk && t.indexOf('LOGIN_SUCC') >= 0) { loginOk = true; log.call(console, '[pagina] login aceito'); }\n",
      "    if (!loginOk && t.indexOf('LOGIN_SUCC') >= 0) { loginOk = true; log.call(console, '[pagina] login aceito'); }\n"
      "    // 2026-11-19: o tutorial não abre o shard; sem esta parada, cada Play refazia a entrada no tutorial (tela preta).\n"
      "    if (!entrou && t.indexOf('LoadPosition') >= 0) { entrou = true; log.call(console, '[pagina] jogo entrou: Play parado'); }\n",
      "jogo entrou: Play parado", "5 autologin (log)")
troca("client/Assets/Editor/Fase1/autologin.js.txt",
      "  var shard = false, loginOk = false;\n", "  var shard = false, loginOk = false, entrou = false;\n",
      "loginOk = false, entrou = false", "5 autologin (variável)")
troca("client/Assets/Editor/Fase1/autologin.js.txt",
      "        if (shard || ++n > 60) { clearInterval(jogar); return; }\n",
      "        if (shard || entrou || ++n > 60) { clearInterval(jogar); return; }\n",
      "shard || entrou ||", "5 autologin (laço)")

# 6. aplica as regras no código
r = subprocess.run([sys.executable, "-I", os.path.join(R, "tools/compat/trocas.py")], capture_output=True, text=True)
print("\n".join(l for l in r.stdout.splitlines() if any(k in l for k in ("Thread.Sleep", "PlayerPrefs", "ERRO", "gravad"))), r.stderr[-800:])
sys.exit(r.returncode)
