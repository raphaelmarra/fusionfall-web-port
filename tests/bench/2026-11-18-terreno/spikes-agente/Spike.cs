using System.IO; using System.Linq; using System.Text; using UnityEditor; using UnityEngine;
public class Cont : ScriptableObject {}
public static class Spike
{
    static StringBuilder sb = new StringBuilder();
    static Texture2D Cor(Color c, string n) { var t = new Texture2D(8, 8, TextureFormat.RGBA32, false) { name = n }; t.SetPixels(Enumerable.Repeat(c, 64).ToArray()); t.Apply(); return t; }
    static readonly Color[] cores = { Color.red, Color.green, Color.blue, Color.yellow, Color.cyan, Color.magenta, new Color(1,0.5f,0), Color.white };
    // ordem da conversão: new TerrainData, layers, alphamapResolution, SetAlphamaps, só depois AddObjectToAsset
    static TerrainData Monta(int nl, out Texture2D[] texs)
    {
        var td = new TerrainData { heightmapResolution = 33 };
        td.size = new Vector3(80, 10, 80);
        texs = Enumerable.Range(0, nl).Select(i => Cor(cores[i], "c" + i)).ToArray();
        td.terrainLayers = texs.Select(t => new TerrainLayer { diffuseTexture = t, tileSize = new Vector2(4, 4) }).ToArray();
        int res = 16; td.alphamapResolution = res;
        var a = new float[res, res, nl];
        for (int y = 0; y < res; y++) for (int x = 0; x < res; x++) a[y, x, Mathf.Min(x * nl / res, nl - 1)] = 1f; // faixa vertical por camada
        td.SetAlphamaps(0, 0, a);
        var back = td.GetAlphamaps(0, 0, res, res);
        sb.AppendLine($"memoria: GetAlphamaps[0,15,{nl-1}]={back[0,15,nl-1]} [0,0,0]={back[0,0,0]}; alphaTex0 px(15,0)={td.alphamapTextures[0].GetPixel(15,0)} tex{(nl-1)/4} px(15,0)={td.alphamapTextures[(nl-1)/4].GetPixel(15,0)}");
        return td;
    }
    public static void Run()
    {
        // A: persistência como no ConverteMundo.Salva
        Directory.CreateDirectory("Assets/Out");
        var td = Monta(8, out var texs);
        var c = ScriptableObject.CreateInstance<Cont>(); AssetDatabase.CreateAsset(c, "Assets/Out/a.asset");
        foreach (var t in texs) AssetDatabase.AddObjectToAsset(t, "Assets/Out/a.asset");
        foreach (var l in td.terrainLayers) AssetDatabase.AddObjectToAsset(l, "Assets/Out/a.asset");
        AssetDatabase.AddObjectToAsset(td, "Assets/Out/a.asset");
        AssetDatabase.SaveAssets();
        sb.AppendLine("A: subassets=" + string.Join(",", AssetDatabase.LoadAllAssetsAtPath("Assets/Out/a.asset").Select(o => o.GetType().Name + ":" + o.name)));
        // B: mesma coisa, mas grava os alphamaps de novo DEPOIS de virar asset
        var td2 = Monta(8, out var texs2);
        var c2 = ScriptableObject.CreateInstance<Cont>(); AssetDatabase.CreateAsset(c2, "Assets/Out/b.asset");
        foreach (var t in texs2) AssetDatabase.AddObjectToAsset(t, "Assets/Out/b.asset");
        foreach (var l in td2.terrainLayers) AssetDatabase.AddObjectToAsset(l, "Assets/Out/b.asset");
        AssetDatabase.AddObjectToAsset(td2, "Assets/Out/b.asset");
        var al = td2.GetAlphamaps(0, 0, 16, 16); td2.SetAlphamaps(0, 0, al); EditorUtility.SetDirty(td2);
        foreach (var at in td2.alphamapTextures) EditorUtility.SetDirty(at);
        AssetDatabase.SaveAssets();
        // C: render com o FirstPass traduzido (+ AddPass por Dependency)
        var go = new GameObject("t"); var ter = go.AddComponent<Terrain>(); ter.terrainData = td;
        var sh = Shader.Find("Hidden/TerrainEngine/Splatmap/Lightmap-FirstPass");
        sb.AppendLine($"C: shader={(sh ? sh.name : "NULO")} supported={(sh ? sh.isSupported : false)} add={Shader.Find("Hidden/TerrainEngine/Splatmap/Lightmap-AddPass")?.isSupported}");
        var m = new Material(sh); ter.materialTemplate = m; ter.drawInstanced = false; ter.basemapDistance = 10000; ter.heightmapPixelError = 1;
        sb.AppendLine($"drawInstanced default? (setado false); basemapDistance={ter.basemapDistance}");
        var cam = new GameObject("cam").AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = 40; cam.transform.position = new Vector3(40, 50, 40); cam.transform.rotation = Quaternion.Euler(90, 0, 0);
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.farClipPlane = 200;
        var rt = new RenderTexture(64, 64, 24); cam.targetTexture = rt; cam.Render(); cam.Render();
        RenderTexture.active = rt; var rd = new Texture2D(64, 64, TextureFormat.RGBA32, false); rd.ReadPixels(new Rect(0, 0, 64, 64), 0, 0); rd.Apply();
        for (int i = 0; i < 8; i++) { int x = (int)((i + 0.5f) * 64 / 8); sb.AppendLine($"faixa camada {i} (esperado {cores[i]}): pixel={rd.GetPixel(x, 32)}"); }
        File.WriteAllBytes("render.png", rd.EncodeToPNG());
        File.WriteAllText("spike.txt", sb.ToString());
    }
}
