// Spike do passo 4a (tests/bench/2026-11-16-f1-4a-spike/cenario.md):
//   Unity -batchmode -projectPath client -executeMethod Spike4a.Tudo -quit
// Converte 3 caminhos originais de CharacterCreation.resourceFile e o CachingManifest,
// gera os bundles com o caminho original como nome de carga e compila a cena de teste WebGL.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Spike4a
{
    const string Pasta = "Assets/Convertido/Spike4a";
    const string Interno = "customassetbundle-bd5f53480423447d7bcaed95cb2a96c8"; // CharacterCreation.resourceFile
    static readonly string[] Caminhos = { "charactercreationassets/login_screen_bg_16x10.png", "cc sound/beeping.wav", "mob/npc_computress.kfm" };
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
    static readonly StringBuilder rel = new StringBuilder();
    static void R(string s) { rel.AppendLine(s); Debug.Log("[SPIKE] " + s); }

    public static void Tudo()
    {
        int codigo = 0;
        try
        {
            var (assets, nomes) = Converte();
            string saida = Path.Combine(Raiz, "derived/spike-4a/web");
            string pastaBundles = GeraBundles(saida, assets, nomes);
            CompilaCena(saida, Path.Combine(pastaBundles, "bundles.manifest"));
        }
        catch (Exception e) { R("FALHOU: " + e); codigo = 1; }
        Directory.CreateDirectory(Path.Combine(Raiz, "tests/bench/2026-11-16-f1-4a-spike"));
        File.WriteAllText(Path.Combine(Raiz, "tests/bench/2026-11-16-f1-4a-spike/conversao.txt"), rel.ToString());
        EditorApplication.Exit(codigo);
    }

    // Só recompila a cena de teste, com os bundles já gerados.
    public static void SoCena()
    {
        int codigo = 0;
        string saida = Path.Combine(Raiz, "derived/spike-4a/web");
        try { CompilaCena(saida, Path.Combine(saida, "bundles/bundles.manifest")); }
        catch (Exception e) { R("FALHOU: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }

    static (string[] assets, string[] nomes) Converte()
    {
        AssetDatabase.DeleteAsset(Pasta);
        Directory.CreateDirectory(Path.Combine(Raiz, "client", Pasta));
        S5.Mundo.LimpaCaches();
        var loja = new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
        var mundo = new S5.Mundo(loja) { LigarScripts = true };

        // m_Container do bundle original
        var sf = loja.Arquivo(Interno);
        var ab = loja.Objetos(sf).First(o => o.ClassId == 142);
        var conteiner = (object[])loja.Le(sf, ab)["m_Container"];
        var porCaminho = new Dictionary<string, object>();
        foreach (object item in conteiner)
        {
            var par = (Dictionary<string, object>)item;
            porCaminho[(string)par["first"]] = ((Dictionary<string, object>)par["second"])["asset"];
        }
        R($"c1 caminhos no m_Container: {conteiner.Length} (esperado 599)");

        var assets = new List<string>();
        // textura
        var tex = (Texture2D)mundo.ObjetoDoConteiner(sf, porCaminho[Caminhos[0]], typeof(Texture2D));
        string pTex = $"{Pasta}/login_screen_bg_16x10.asset";
        AssetDatabase.CreateAsset(tex, pTex); assets.Add(pTex);
        R($"textura: {tex.width}x{tex.height}");

        // áudio: os bytes Ogg Vorbis viram um arquivo .ogg
        var (asf, ao) = loja.Resolve(sf, porCaminho[Caminhos[1]]);
        var ad = loja.Le(asf, ao);
        object dados = ad["audio data"];
        R($"áudio original: m_Format {ad["m_Format"]}, m_Length {ad["m_Length"]} s, m_Frequency {ad["m_Frequency"]}; tipo do dado {dados?.GetType().Name}");
        byte[] bytes = dados as byte[] ?? (dados is Dictionary<string, object> td && td.TryGetValue("data", out object dd) ? dd as byte[] : null) ?? ((object[])dados).Select(Convert.ToByte).ToArray();
        int ini = IndiceDe(bytes, Encoding.ASCII.GetBytes("OggS"));
        string pSom = $"{Pasta}/cc_sound_beeping.ogg";
        File.WriteAllBytes(Path.Combine(Raiz, "client", pSom), bytes.Skip(ini).ToArray());
        AssetDatabase.ImportAsset(pSom);
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(pSom);
        assets.Add(pSom);
        R($"áudio: {bytes.Length - ini} bytes Ogg a partir de {ini}; importado com {(clip ? clip.length.ToString("0.000") : "FALHA")} s");

        // modelo: hierarquia com scripts e referências; recursos num contêiner próprio
        var go = (GameObject)mundo.ObjetoDoConteiner(sf, porCaminho[Caminhos[2]], typeof(GameObject));
        mundo.ResolvePendentes();
        while (go.transform.parent != null && go.transform.parent.name != "Prefabs (originais desativados)") go = go.transform.parent.gameObject;
        go.transform.SetParent(null, false);
        // Unity 2.5 grava todo GameObject de bundle de recursos como inativo (88.765 de 88.765 medidos)
        // e o Instantiate ativa a cópia. No Unity 6 o asset é gravado ativo para ter o mesmo resultado.
        foreach (Transform t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.SetActive(true);
        string pRec = $"{Pasta}/rec_charactercreation.asset";
        AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<ConteinerDeTile>(), pRec);
        int salvos = 0;
        foreach (var kv in S5.Mundo.Origem.ToList())
        {
            if (kv.Key == null || AssetDatabase.Contains(kv.Key) || kv.Key is ScriptableObject && !(kv.Key is GUISkin)) continue;
            if (kv.Key is Mesh m) m.UploadMeshData(false);
            AssetDatabase.AddObjectToAsset(kv.Key, pRec); salvos++;
        }
        AssetDatabase.SaveAssets();
        string pModelo = $"{Pasta}/npc_computress.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, pModelo); assets.Add(pModelo);
        R($"modelo: raiz '{go.name}', {go.GetComponentsInChildren<Renderer>(true).Length} renderizadores; recursos gravados: {salvos}");

        // D4: CachingManifest (objeto 1375 de sharedassets0) como asset, lido de volta do disco
        var sa = loja.Arquivo("sharedassets0.assets");
        var pptr = new Dictionary<string, object> { ["m_FileID"] = 0, ["m_PathID"] = 1375L };
        var man = mundo.ObjetoDoConteiner(sa, pptr, typeof(CachingManifest)) as CachingManifest;
        if (man == null) R("c2 CachingManifest: NÃO CONVERTIDO");
        else
        {
            AssetDatabase.CreateAsset(man, $"{Pasta}/CachingManifest.asset");
            AssetDatabase.SaveAssets();
            // leitura de volta do arquivo gravado, não do objeto em memória
            string yaml = File.ReadAllText(Path.Combine(Raiz, "client", Pasta, "CachingManifest.asset"));
            int arquivos = yaml.Split('\n').Count(l => l.TrimStart().StartsWith("fileName:"));
            int grupos = new[] { "m_CharacterCreation:", "m_Tutorial:", "m_CharacterSelection:", "m_FreeZone:", "m_FreeZoneComplete:", "m_PaidZone:", "m_PaidZoneComplete:" }
                .Count(g => yaml.Contains("  " + g + "\n  - "));
            R($"c2 CachingManifest lido do disco: {grupos} grupos com itens, {arquivos} arquivos (esperado 7 e 351)");
        }
        return (assets.ToArray(), Caminhos);
    }

    static int IndiceDe(byte[] b, byte[] p)
    {
        for (int i = 0; i + p.Length <= b.Length; i++) { int j = 0; while (j < p.Length && b[i + j] == p[j]) j++; if (j == p.Length) return i; }
        return -1;
    }

    static string GeraBundles(string saida, string[] assets, string[] nomes)
    {
        string pasta = Path.Combine(saida, "bundles");
        if (Directory.Exists(pasta)) Directory.Delete(pasta, true);
        Directory.CreateDirectory(pasta);
        var builds = new[]
        {
            new AssetBundleBuild { assetBundleName = "charactercreation.resourcefile", assetNames = assets, addressableNames = nomes },
            new AssetBundleBuild { assetBundleName = "rec/charactercreation", assetNames = new[] { $"{Pasta}/rec_charactercreation.asset" } },
        };
        var m = BuildPipeline.BuildAssetBundles(pasta, builds, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.WebGL);
        if (m == null) throw new Exception("BuildAssetBundles falhou");
        R($"bundles: {string.Join(", ", m.GetAllAssetBundles())}; dependências de charactercreation.resourcefile: {string.Join(", ", m.GetAllDependencies("charactercreation.resourcefile"))}");
        // o build grava em minúsculas; o código original pede o nome original
        File.Move(Path.Combine(pasta, "charactercreation.resourcefile"), Path.Combine(pasta, "CharacterCreation.resourceFile"));
        foreach (string f in Directory.GetFiles(pasta, "*", SearchOption.AllDirectories))
            if (!f.EndsWith(".manifest")) R($"  {f.Substring(pasta.Length + 1)}: {new FileInfo(f).Length / 1024} KB");
        return pasta;
    }

    static void CompilaCena(string saida, string manifesto)
    {
        var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("camera") { tag = "MainCamera" }.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.1f, 0.12f, 0.15f);
        new GameObject("luz").AddComponent<Light>().type = LightType.Directional;
        new GameObject("spike").AddComponent<Spike4aTeste>();
        Directory.CreateDirectory(Path.Combine(Application.dataPath, "Spike4a"));
        EditorSceneManager.SaveScene(cena, "Assets/Spike4a/Spike4a.unity");
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;
        var opcoes = new BuildPlayerOptions { scenes = new[] { "Assets/Spike4a/Spike4a.unity" }, locationPathName = saida, target = BuildTarget.WebGL, options = BuildOptions.None, assetBundleManifestPath = manifesto };
        var r = BuildPipeline.BuildPlayer(opcoes);
        R($"build da cena ({(manifesto == null ? "sem" : "com")} manifesto): {r.summary.result}; {r.summary.totalSize / 1048576} MB; erros {r.summary.totalErrors}");
        if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new Exception("build falhou");
    }
}
