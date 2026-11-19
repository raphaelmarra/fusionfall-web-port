"""Patch da distância de visão (tests/bench/2026-11-19-distancia/cenario.md).
O web player 2.5 informava a máquina real. No WebGL o Unity 6 informa 1 núcleo, e o cnOption escolhe uma qualidade
pior que a do original. O patch troca SystemInfo.processorCount/graphicsMemorySize/systemMemorySize por funções da
Compat25 (regra em tools/compat/trocas.py). Núcleos: navigator.hardwareConcurrency. Memórias: o valor do Unity, sem mudança,
até a medição dizer o contrário. Registra uma vez os valores brutos e os entregues. Rodar de novo é seguro.
Uso (com o Unity parado): python3 -I derived/pendente/qualidade/aplica.py"""
import os, re, subprocess, sys
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))))
def le(p): return open(os.path.join(R, p), encoding="utf-8").read()
def grava(p, s): open(os.path.join(R, p), "w", encoding="utf-8").write(s)

# 1. regra em trocas.py
p = "tools/compat/trocas.py"; s = le(p)
if "SystemInfo da máquina" not in s:
    regra = """    ("SystemInfo.processorCount", r"\\bSystemInfo\\.processorCount\\b", "Compat25.ProcessorCount", "Compat25.ProcessorCount",
     "no WebGL o Unity 6 informa 1 núcleo; o web player 2.5 informava a máquina real (SystemInfo da máquina)"),
    ("SystemInfo.graphicsMemorySize", r"\\bSystemInfo\\.graphicsMemorySize\\b", "Compat25.GraphicsMemorySize", "Compat25.GraphicsMemorySize",
     "mesma fonte da máquina real (SystemInfo da máquina)"),
    ("SystemInfo.systemMemorySize", r"\\bSystemInfo\\.systemMemorySize\\b", "Compat25.SystemMemorySize", "Compat25.SystemMemorySize",
     "mesma fonte da máquina real (SystemInfo da máquina)"),
]"""
    i = s.index("\n]", s.index("REGRAS = ["))
    s = s[:i] + "\n" + regra + s[i + 2:]
    grava(p, s); print("trocas.py: regra acrescentada")
else: print("trocas.py: já aplicado")

# 2. Compat25
p = "client/Assets/Plugins/FusionFall/Compat/Compat25.cs"; s = le(p)
if "ProcessorCount" not in s:
    if "using System.Runtime.InteropServices;" not in s:
        s = s.replace("using System.Text.RegularExpressions;", "using System.Runtime.InteropServices;\nusing System.Text.RegularExpressions;", 1)
    bloco = '''public static class Compat25
{
    // SystemInfo da máquina (2026-11-19, tests/bench/2026-11-19-distancia): o cnOption escolhe a qualidade gráfica
    // (e a distância de visão) pela máquina. O web player 2.5 informava a máquina real; no WebGL o Unity 6 informa 1 núcleo.
    // Núcleos: navigator.hardwareConcurrency. Memórias: o valor do Unity, sem mudança. Uma linha [sistema] no console.
    public static int ProcessorCount { get { Registra(); return nucleos; } }
    public static int GraphicsMemorySize { get { Registra(); return SystemInfo.graphicsMemorySize; } }
    public static int SystemMemorySize { get { Registra(); return SystemInfo.systemMemorySize; } }
    static bool registrado;
    static int nucleos;
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern int FFSistema_Nucleos();
#else
    static int FFSistema_Nucleos() => SystemInfo.processorCount;
#endif
    static void Registra()
    {
        if (registrado) return;
        registrado = true;
        nucleos = Math.Max(SystemInfo.processorCount, FFSistema_Nucleos());
        Debug.Log($"[sistema] nucleos unity={SystemInfo.processorCount} entregue={nucleos} memoriaVideo={SystemInfo.graphicsMemorySize} memoria={SystemInfo.systemMemorySize} gpu={SystemInfo.graphicsDeviceName}");
    }
'''
    assert s.count("public static class Compat25\n{\n") == 1
    s = s.replace("public static class Compat25\n{\n", bloco, 1)
    grava(p, s); print("Compat25: funções acrescentadas")
else: print("Compat25: já aplicado")

# 3. plugin JS
p = "client/Assets/Plugins/WebGL/FFSistema.jslib"
if not os.path.exists(os.path.join(R, p)):
    grava(p, '// Máquina real para o cnOption (tests/bench/2026-11-19-distancia): núcleos do navegador.\n'
             'mergeInto(LibraryManager.library, {\n'
             '  FFSistema_Nucleos: function () { return (typeof navigator !== "undefined" && navigator.hardwareConcurrency) || 1; }\n'
             '});\n')
    print("FFSistema.jslib criado")
else: print("FFSistema.jslib: já existe")

# 4. aplica a regra no código decompilado
r = subprocess.run([sys.executable, "-I", os.path.join(R, "tools/compat/trocas.py")], capture_output=True, text=True)
print(r.stdout[-1500:], r.stderr[-1500:]); sys.exit(r.returncode)
