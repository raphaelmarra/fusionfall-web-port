// S6a: conversor de tiles em prefabs nativos (ADR-0001) e build WebGL de teste.
//   Unity -batchmode -projectPath client -executeMethod S6Converte.Converte -quit
//   Unity -batchmode -projectPath client -executeMethod S6Converte.MontaECompila -quit
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class S6Converte
{
    public static readonly string[] Tiles = { "Map_04_04", "Map_04_05", "Map_04_06", "Map_05_04", "Map_05_05", "Map_05_06", "Map_06_04", "Map_06_05", "Map_06_06" };
    const string Pasta = "Assets/Convertido";
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));

    public static void Converte()
    {
        int codigo = 0;
        var rel = new StringBuilder("tile\tmalhas\tmateriais\ttexturas\tterrenos\tsegundos\n");
        try
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Convertido"));
            var loja = new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
            foreach (string tile in Tiles)
            {
                float t0 = Time.realtimeSinceStartup;
                var mundo = new S5.Mundo(loja) { LigarScripts = false };
                GameObject raiz = mundo.InstanciaCena("buildplayer-" + tile.ToLowerInvariant());
                raiz.name = tile;
                var (m, ma, tx, te) = Salva(raiz, tile);
                if (tile == "Map_05_05" && mundo.corDaZona != null) GuardaCorDaZona(mundo.corDaZona);
                UnityEngine.Object.DestroyImmediate(raiz);
                rel.Append($"{tile}\t{m}\t{ma}\t{tx}\t{te}\t{Time.realtimeSinceStartup - t0:0.0}\n");
            }
            File.WriteAllText(Path.Combine(Raiz, "tests/bench/2026-11-16-s6-build-web/conversao.tsv"), rel.ToString());
            Debug.Log("[S6] conversão:\n" + rel);
        }
        catch (Exception e) { Debug.LogError("[S6] falhou: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }

    // Grava malhas, materiais e texturas como sub-assets de um contêiner por tile; terreno e camadas
    // como assets próprios; a hierarquia como prefab.
    static (int, int, int, int) Salva(GameObject raiz, string tile)
    {
        string conteiner = $"{Pasta}/{tile}.asset";
        AssetDatabase.DeleteAsset(conteiner);
        var dono = ScriptableObject.CreateInstance<ConteinerDeTile>();
        AssetDatabase.CreateAsset(dono, conteiner);
        var malhas = new HashSet<Mesh>(); var mats = new HashSet<Material>(); var texs = new HashSet<Texture2D>();
        foreach (MeshFilter f in raiz.GetComponentsInChildren<MeshFilter>(true)) if (f.sharedMesh) malhas.Add(f.sharedMesh);
        foreach (Renderer r in raiz.GetComponentsInChildren<Renderer>(true)) foreach (Material m in r.sharedMaterials) if (m) mats.Add(m);
        foreach (Material m in mats) if (m.mainTexture is Texture2D t) texs.Add(t);
        int terrenos = 0;
        foreach (Terrain ter in raiz.GetComponentsInChildren<Terrain>(true))
        {
            TerrainData td = ter.terrainData;
            foreach (TerrainLayer l in td.terrainLayers) if (l && l.diffuseTexture) texs.Add(l.diffuseTexture);
            foreach (Texture2D t in texs) Comprime(t);
            int i = 0;
            foreach (TerrainLayer l in td.terrainLayers) if (l) { l.name = $"{tile}_camada{i++}"; AssetDatabase.AddObjectToAsset(l, conteiner); }
            td.name = $"{tile}_terreno";
            AssetDatabase.AddObjectToAsset(td, conteiner);
            if (ter.materialTemplate) { ter.materialTemplate.name = $"{tile}_terreno_mat"; AssetDatabase.AddObjectToAsset(ter.materialTemplate, conteiner); }
            terrenos++;
        }
        foreach (Texture2D t in texs) { Comprime(t); if (!AssetDatabase.Contains(t)) AssetDatabase.AddObjectToAsset(t, conteiner); }
        foreach (Mesh m in malhas) { m.UploadMeshData(false); if (!AssetDatabase.Contains(m)) AssetDatabase.AddObjectToAsset(m, conteiner); }
        foreach (Material m in mats) if (!AssetDatabase.Contains(m)) AssetDatabase.AddObjectToAsset(m, conteiner);
        AssetDatabase.SaveAssets();
        PrefabUtility.SaveAsPrefabAsset(raiz, $"{Pasta}/{tile}.prefab");
        return (malhas.Count, mats.Count, texs.Count, terrenos);
    }

    static readonly HashSet<Texture2D> comprimidas = new HashSet<Texture2D>();
    static void Comprime(Texture2D t)
    {
        if (!comprimidas.Add(t) || t.format == TextureFormat.DXT1 || t.format == TextureFormat.DXT5) return;
        if (t.width % 4 != 0 || t.height % 4 != 0) return;
        bool alfa = t.GetPixels32().Any(c => c.a < 250);
        EditorUtility.CompressTexture(t, alfa ? TextureFormat.DXT5 : TextureFormat.DXT1, TextureCompressionQuality.Normal);
    }

    static void GuardaCorDaZona(Dictionary<string, object> d)
    {
        Color Cor(string k) { var c = (Dictionary<string, object>)d[k]; return new Color(Convert.ToSingle(c["r"]), Convert.ToSingle(c["g"]), Convert.ToSingle(c["b"]), Convert.ToSingle(c["a"])); }
        var z = ScriptableObject.CreateInstance<S6CorDaZona>();
        z.neblina = Cor("fogColor") * 0.5f + Color.white * 0.5f;
        z.densidade = Mathf.Max(0.5f, Convert.ToSingle(d["fogDepth"])) * 0.01f;
        AssetDatabase.CreateAsset(z, $"{Pasta}/CorDaZona.asset");
    }

    // Fase 1: cena com F1Mundo (do login até o shard), e build WebGL.
    public static void MontaECompilaMundo() => CompilaCena<F1Mundo>("F1Mundo", "derived/webgl-f1");

    static void CompilaCena<T>(string nome, string saida) where T : Component
    {
        int codigo = 0;
        try
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("camera").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.1f, 0.12f, 0.15f);
            new GameObject(nome).AddComponent<T>();
            EditorSceneManager.SaveScene(cena, $"Assets/S6/{nome}.unity");
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;
            var opcoes = new BuildPlayerOptions { scenes = new[] { $"Assets/S6/{nome}.unity" }, locationPathName = Path.Combine(Raiz, saida), target = BuildTarget.WebGL, options = BuildOptions.None };
            var r = BuildPipeline.BuildPlayer(opcoes);
            Debug.Log($"[S6] build {nome}: {r.summary.result}; {r.summary.totalSize / 1048576} MB; {r.summary.totalTime.TotalMinutes:0.0} min; erros {r.summary.totalErrors}");
            if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) codigo = 1;
        }
        catch (Exception e) { Debug.LogError("[S6] falhou: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }

    // S6b: cena só com o login pela rede original, e build WebGL.
    public static void MontaECompilaLogin()
    {
        int codigo = 0;
        try
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("camera").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.1f, 0.12f, 0.15f);
            new GameObject("login").AddComponent<S6Login>();
            EditorSceneManager.SaveScene(cena, "Assets/S6/S6b.unity");
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;
            var opcoes = new BuildPlayerOptions { scenes = new[] { "Assets/S6/S6b.unity" }, locationPathName = Path.Combine(Raiz, "derived/webgl-s6b"), target = BuildTarget.WebGL, options = BuildOptions.None };
            var r = BuildPipeline.BuildPlayer(opcoes);
            Debug.Log($"[S6] build S6b: {r.summary.result}; {r.summary.totalSize / 1048576} MB; {r.summary.totalTime.TotalMinutes:0.0} min; erros {r.summary.totalErrors}");
            if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) codigo = 1;
        }
        catch (Exception e) { Debug.LogError("[S6] falhou: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }

    // Monta a cena de teste com os 9 prefabs e gera o build WebGL.
    public static void MontaECompila()
    {
        int codigo = 0;
        try
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            foreach (string tile in Tiles)
            {
                var pf = AssetDatabase.LoadAssetAtPath<GameObject>($"{Pasta}/{tile}.prefab");
                if (pf == null) throw new Exception("prefab ausente: " + tile);
                PrefabUtility.InstantiatePrefab(pf);
            }
            var zona = AssetDatabase.LoadAssetAtPath<S6CorDaZona>($"{Pasta}/CorDaZona.asset");
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = zona ? zona.neblina : Color.gray; RenderSettings.fogDensity = zona ? zona.densidade : 0.005f;
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.45f, 0.45f, 0.45f);
            var sol = new GameObject("sol").AddComponent<Light>();
            sol.type = LightType.Directional; sol.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var cam = new GameObject("camera").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = RenderSettings.fogColor;
            cam.farClipPlane = 3000f; cam.nearClipPlane = 0.5f;
            cam.gameObject.AddComponent<S6Voo>();
            EditorSceneManager.SaveScene(cena, "Assets/S6/S6.unity");

            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;
            PlayerSettings.defaultWebScreenWidth = 1600; PlayerSettings.defaultWebScreenHeight = 900;
            string saida = Path.Combine(Raiz, "derived/webgl-s6");
            var opcoes = new BuildPlayerOptions { scenes = new[] { "Assets/S6/S6.unity" }, locationPathName = saida, target = BuildTarget.WebGL, options = BuildOptions.None };
            var r = BuildPipeline.BuildPlayer(opcoes);
            Debug.Log($"[S6] build: {r.summary.result}; {r.summary.totalSize / 1048576} MB; {r.summary.totalTime.TotalMinutes:0.0} min; erros {r.summary.totalErrors}");
            if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) codigo = 1;
        }
        catch (Exception e) { Debug.LogError("[S6] falhou: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }
}
