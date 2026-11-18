using System.IO; using System.Linq; using System.Text; using UnityEditor; using UnityEngine;
public static class Spike2
{
    static StringBuilder sb = new StringBuilder();
    static Texture2D Cor(Color c, string n) { var t = new Texture2D(8, 8, TextureFormat.RGBA32, false) { name = n }; t.SetPixels(Enumerable.Repeat(c, 64).ToArray()); t.Apply(); return t; }
    static readonly Color[] cores = { Color.red, Color.green, Color.blue, Color.yellow, Color.cyan, Color.magenta, new Color(1,0.5f,0), Color.white };
    static TerrainData Monta(int nl, out Texture2D[] texs)
    {
        var td = new TerrainData { heightmapResolution = 33 }; td.size = new Vector3(80, 10, 80);
        texs = Enumerable.Range(0, nl).Select(i => Cor(cores[i], "c" + i)).ToArray();
        td.terrainLayers = texs.Select(t => new TerrainLayer { diffuseTexture = t, tileSize = new Vector2(4, 4) }).ToArray();
        int res = 16; td.alphamapResolution = res;
        var a = new float[res, res, nl];
        for (int y = 0; y < res; y++) for (int x = 0; x < res; x++) a[y, x, Mathf.Min(x * nl / res, nl - 1)] = 1f;
        td.SetAlphamaps(0, 0, a);
        return td;
    }
    static void Info(string tag, TerrainData td)
    { foreach (var t in td.alphamapTextures) { var px = t.GetPixels32(); sb.AppendLine($"{tag} {t.name} fmt={t.format} readable={t.isReadable} meanCPU=({px.Average(p=>p.r):F0},{px.Average(p=>p.g):F0},{px.Average(p=>p.b):F0},{px.Average(p=>p.a):F0})"); } }
    static void Salva(TerrainData td, Texture2D[] texs, string p)
    {
        var c = ScriptableObject.CreateInstance<Cont>(); AssetDatabase.CreateAsset(c, p);
        foreach (var t in texs) AssetDatabase.AddObjectToAsset(t, p);
        foreach (var l in td.terrainLayers) AssetDatabase.AddObjectToAsset(l, p);
        AssetDatabase.AddObjectToAsset(td, p); AssetDatabase.SaveAssets();
    }
    static void Render(TerrainData td, string tag)
    {
        var go = new GameObject("t"); var ter = go.AddComponent<Terrain>(); ter.terrainData = td;
        ter.materialTemplate = new Material(Shader.Find("Hidden/TerrainEngine/Splatmap/Lightmap-FirstPass")); ter.drawInstanced = false; ter.basemapDistance = 10000;
        var cam = new GameObject("cam").AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = 40; cam.transform.position = new Vector3(40, 50, 40); cam.transform.rotation = Quaternion.Euler(90, 0, 0);
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
        var rt = new RenderTexture(64, 64, 24); cam.targetTexture = rt; cam.Render(); cam.Render();
        RenderTexture.active = rt; var rd = new Texture2D(64, 64, TextureFormat.RGBA32, false); rd.ReadPixels(new Rect(0, 0, 64, 64), 0, 0); rd.Apply();
        sb.AppendLine(tag + " render faixas: " + string.Join(" | ", Enumerable.Range(0, 8).Select(i => $"{i}:{(Color32)rd.GetPixel((int)((i + 0.5f) * 8), 32)}")));
        Object.DestroyImmediate(go); Object.DestroyImmediate(cam.gameObject);
    }
    public static void Run()
    {
        Directory.CreateDirectory("Assets/Out");
        var td = Monta(8, out var tx); Info("D-antes", td);
        td.SyncTexture(TerrainData.AlphamapTextureName); Info("D-depois-Sync", td);
        Render(td, "D"); Salva(td, tx, "Assets/Out/d.asset");
        var te = Monta(8, out var tx2);
        foreach (var t in te.alphamapTextures) t.Apply(false, false);
        Info("E-apply", te); Render(te, "E"); Salva(te, tx2, "Assets/Out/e.asset");
        File.WriteAllText("spike2.txt", sb.ToString());
    }
}
