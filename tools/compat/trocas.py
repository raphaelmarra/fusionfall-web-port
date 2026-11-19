"""Trocas no código original decompilado que a camada Compat25 sozinha não resolve.
Cada regra é uma expressão regular com substituição. Depois de aplicar, o script
confere que o padrão sumiu e que o texto novo apareceu, e falha se não.
Rodar de novo numa árvore já trocada é seguro: a regra acha 0 ocorrências.
Uso: python3 -I tools/compat/trocas.py [--seco]"""
import glob
import os
import re
import sys

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PASTAS = ["client/Assets/Plugins/FusionFall", "client/Assets/Scripts/FusionFall"]

# (nome, padrão, substituição, marca que deve aparecer depois, motivo)
REGRAS = [
    ("construtor-base", r"^[ \t]*base\._002Ector\(\);[ \t]*\r?\n", "", None,
     "artefato do decompilador: chamada explícita ao construtor base"),
    ("rolloffFactor", r"^([ \t]*)(.+?)\.rolloffFactor = (.+?);[ \t]*$", r"\1Compat25.SetRolloffFactor(\2, \3);",
     "Compat25.SetRolloffFactor(", "AudioSource.rolloffFactor removido"),
    ("maxVolume", r"^([ \t]*)(.+?)\.maxVolume = (.+?);[ \t]*$", r"\1Compat25.SetMaxVolume(\2, \3);",
     "Compat25.SetMaxVolume(", "AudioSource.maxVolume removido"),
    ("Component.active", r"(\(\(Component\)[^()]+\))\.active\b(?!\s*=[^=])", r"\1.gameObject.activeSelf",
     ".gameObject.activeSelf", "Component.active (atalho do GameObject) removido"),
    ("particleEmitter", r"\.particleEmitter\b", ".GetComponent<ParticleEmitter>()",
     ".GetComponent<ParticleEmitter>()", "atalho de componente removido"),
    ("Material(string)", r"new Material\((\"Shader|blurMatString|compositeMatString|filterMatString)",
     r"Compat25.MaterialFromSource(\1", "Compat25.MaterialFromSource(", "Material a partir de código ShaderLab removido"),
    ("WebPlayer duplo",
     r"RuntimePlatform\.WindowsWebPlayer \|\| Application\.platform == RuntimePlatform\.OSXWebPlayer",
     "RuntimePlatform.WebGLPlayer", None, "Web Player virou WebGL"),
    ("WebPlayer", r"RuntimePlatform\.(?:Windows|OSX)WebPlayer\b", "RuntimePlatform.WebGLPlayer",
     "RuntimePlatform.WebGLPlayer", "Web Player virou WebGL"),
    ("PreloadAndGarbageCollect", r"\bApplication\.PreloadAndGarbageCollect\(", "Compat25.PreloadAndGarbageCollect(",
     "Compat25.PreloadAndGarbageCollect(", "API própria do Unity do FusionFall"),
    ("LoadLevelAdditiveAsynchronous", r"\bApplication\.LoadLevelAdditiveAsynchronous\(",
     "Compat25.LoadLevelAdditiveAsynchronous(", "Compat25.LoadLevelAdditiveAsynchronous(", "API própria do Unity do FusionFall"),
    ("GarbageCollectAssets", r"\bResources\.GarbageCollectAssets\(", "Compat25.GarbageCollectAssets(",
     "Compat25.GarbageCollectAssets(", "API própria do Unity do FusionFall"),
    ("AssetBundleRequest", r"\bAssetBundleRequest\b", "PedidoDeAsset", "PedidoDeAsset",
     "LoadAsynchronous devolve PedidoDeAsset (pronto na hora; componente da raiz), como no Unity 2.5"),
    ("URL relativa com ponto", r'"((?:assetInfo|loginInfo|local)\.php|rankurl\.txt)"', r'"./\1"', '"./',
     "Unity 6 trata 'nome.ext' como domínio (WebRequestUtils.MakeInitialUrl); com './' resolve relativo à página"),
    ("cookie de 255 bytes", r"szCookie_authid = new byte\[64\]", "szCookie_authid = new byte[255]", "szCookie_authid = new byte[255]",
     "a estrutura declara SizeConst 255; o Mono do Unity 2.5 aceitava 64, o IL2CPP recusa o empacotamento"),
    ("IP sem zeros finais", r"IPAddress\.Parse\(szIPAddress\)", "IPAddress.Parse(szIPAddress.TrimEnd('\\0'))", "IPAddress.Parse(szIPAddress.TrimEnd(",
     "o IP do shard vem num array fixo de 16 bytes; o Mono do Unity 2.5 aceitava os zeros do fim, o IPAddress do IL2CPP recusa"),
    ("GUIClip.Unclip", r"\bUnityEngine\.GUIClip\.Unclip\(", "Compat25.GUIClipUnclip(",
     "Compat25.GUIClipUnclip(", "GUIClip ficou interno no Unity 6"),
    ("guiTexture", r"(\(\(Component\)[^()]+\))\.guiTexture\b", r"\1.GetComponent<GUITexture>()",
     ".GetComponent<GUITexture>()", "atalho de componente removido (GUITexture)"),
    ("guiText", r"(\(\(Component\)[^()]+\))\.guiText\b", r"\1.GetComponent<GUIText>()",
     ".GetComponent<GUIText>()", "atalho de componente removido (GUIText)"),
    ("WWW.movie", r"([\w.]+\.m_Download)\.(?:movie\b|GetMovieTexture\(\))", r"Compat25.MovieDeWWW(\1)",
     "Compat25.MovieDeWWW(", "MovieTexture removido; sem fonte de vídeo provada"),
    ("new Texture()", r"\bnew Texture\(\)", "new Texture2D(1, 1)", "new Texture2D(1, 1)",
     "construtor de Texture ficou inacessível; Texture2D é a textura concreta"),
    ("ref sem valor", r"^([ \t]*)ref (\w+) (\w+);[ \t]*$", r"\1ref \2 \3 = ref RefVazio<\2>.Valor;",
     "= ref RefVazio<", "artefato do decompilador: variável ref sem valor inicial"),
    ("AssetDatabase do editor", r"\bUnityEditor\.AssetDatabase\.LoadAssetAtPath\(", "Compat25.EditorLoadAssetAtPath(",
     "Compat25.EditorLoadAssetAtPath(", "API do editor no código do jogo; no build devolve null"),
    ("ScriptableObject em inicializador de campo",
     r"^([ \t]*(?:public|private|protected|internal)[^=;(\n]*\b(BulletTableScript|CachingManifest|DongAssets|EnviroSoundScript|FloatingPoint|GUILanguageXdtTableScript|HNpcTableScript|MiniMapNpc|MusicDataStorage|WorldNameScript|XdtTableScript|bsddata) \w+) = new \2\(\);",
     r"\1 = null;", None, "Unity 6 proíbe criar ScriptableObject no construtor de MonoBehaviour; o valor salvo vem na conversão"),
    ("new de ScriptableObject", r"\bnew (BulletTableScript|CachingManifest|DongAssets|EnviroSoundScript|FloatingPoint|GUILanguageXdtTableScript|HNpcTableScript|MiniMapNpc|MusicDataStorage|WorldNameScript|XdtTableScript|bsddata)\(\)", r"ScriptableObject.CreateInstance<\1>()",
     "ScriptableObject.CreateInstance<", "no Unity 6 ScriptableObject se cria com CreateInstance"),
    ("NameToLayer estático", r"\bstatic int (\w+) = LayerMask\.NameToLayer\((\"[^\"]+\")\);",
     r"static int \1 => LayerMask.NameToLayer(\2);", "LayerMask.NameToLayer(", "Unity 6 proíbe NameToLayer em inicializador estático de MonoBehaviour"),
    ("TerrainData.lightmap", r"\bterrainData\.lightmap\b", "Compat25.GetTerrainLightmap(terrainData)",
     "Compat25.GetTerrainLightmap(", "lightmap de terreno do Unity 2.x"),
    ("SystemInfo.processorCount", r"\bSystemInfo\.processorCount\b", "Compat25.ProcessorCount", "Compat25.ProcessorCount",
     "no WebGL o Unity 6 informa 1 núcleo; o web player 2.5 informava a máquina real (SystemInfo da máquina)"),
    ("SystemInfo.graphicsMemorySize", r"\bSystemInfo\.graphicsMemorySize\b", "Compat25.GraphicsMemorySize", "Compat25.GraphicsMemorySize",
     "mesma fonte da máquina real (SystemInfo da máquina)"),
    ("SystemInfo.systemMemorySize", r"\bSystemInfo\.systemMemorySize\b", "Compat25.SystemMemorySize", "Compat25.SystemMemorySize",
     "mesma fonte da máquina real (SystemInfo da máquina)"),
    ("Thread.Sleep", r"\bThread\.Sleep\(", "Compat25.Dorme(", "Compat25.Dorme(",
     "no WebGL Thread.Sleep volta na hora; Compat25.Dorme prende como o original (E1, 2026-11-19)"),
    ("PlayerPrefs.SetInt", r"\bPlayerPrefs\.SetInt\(", "Compat25.PrefsSetInt(", "Compat25.PrefsSetInt(",
     "o código nunca chama Save; no WebGL só o Save grava; o web player 2.5 gravava ao sair (E1/F1, 2026-11-19)"),
    ("PlayerPrefs.SetFloat", r"\bPlayerPrefs\.SetFloat\(", "Compat25.PrefsSetFloat(", "Compat25.PrefsSetFloat(",
     "mesma razão do PlayerPrefs.SetInt"),
    ("PlayerPrefs.SetString", r"\bPlayerPrefs\.SetString\(", "Compat25.PrefsSetString(", "Compat25.PrefsSetString(",
     "mesma razão do PlayerPrefs.SetInt"),
]


def main():
    seco = "--seco" in sys.argv
    arquivos = []
    for p in PASTAS:
        arquivos += sorted(glob.glob(os.path.join(RAIZ, p, "**", "*.cs"), recursive=True))
    arquivos = [a for a in arquivos if f"{os.sep}Compat{os.sep}" not in a]  # a camada não passa pelas trocas
    textos = {a: open(a, encoding="utf-8").read() for a in arquivos}
    falhas = 0
    for nome, padrao, subst, marca, motivo in REGRAS:
        rx = re.compile(padrao, re.M)
        total, mudados = 0, 0
        for a, t in textos.items():
            novo, n = rx.subn(subst, t)
            if n:
                total += n
                mudados += 1
                textos[a] = novo
        resto = sum(len(rx.findall(t)) for t in textos.values())
        marcas = sum(t.count(marca) for t in textos.values()) if marca else None
        ok = resto == 0 and (marca is None or total == 0 or marcas >= total)
        falhas += not ok
        print(f"{'OK ' if ok else 'ERRO'} {nome:30s} {total:4d} trocas em {mudados:3d} arquivos — {motivo}")
    if falhas:
        sys.exit(f"{falhas} regra(s) não conferiram; nada foi gravado")
    if not seco:
        for a in arquivos:
            if textos[a] != open(a, encoding="utf-8").read():
                open(a, "w", encoding="utf-8").write(textos[a])
    print("modo seco: nada gravado" if seco else "trocas gravadas")


if __name__ == "__main__":
    main()
