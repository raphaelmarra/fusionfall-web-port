using System.IO; using System.Linq; using System.Text; using UnityEngine;
public static class Spike8
{
    static Texture2D Cor(Color c, string n) { var t = new Texture2D(8, 8, TextureFormat.RGBA32, false) { name = n }; t.SetPixels(Enumerable.Repeat(c, 64).ToArray()); t.Apply(); return t; }
    static Texture2D Xadrez() { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, name = "xadrez" }; t.SetPixels(new[] { Color.white, Color.black, Color.black, Color.white }); t.Apply(); return t; }
    static Texture2D Rend(Terrain ter, Camera cam) { var rt = new RenderTexture(256, 256, 24); cam.targetTexture = rt; cam.Render(); cam.Render(); RenderTexture.active = rt; var rd = new Texture2D(256, 256, TextureFormat.RGBA32, false); rd.ReadPixels(new Rect(0, 0, 256, 256), 0, 0); rd.Apply(); return rd; }
    public static void Run()
    {
        var sb = new StringBuilder();
        var td = new TerrainData { heightmapResolution = 33 }; td.size = new Vector3(80, 10, 80);
        // camadas 0..7 brancas; a camada 5 (AddPass) é um xadrez 2x2 com tileSize 10 -> período 10 m = 32 px na imagem de 256 px para 80 m
        td.terrainLayers = Enumerable.Range(0, 8).Select(i => new TerrainLayer { diffuseTexture = i == 5 || i == 1 ? Xadrez() : Cor(Color.white, "w" + i), tileSize = new Vector2(10, 10) }).ToArray();
        td.alphamapResolution = 16; var a = new float[16, 16, 8];
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) a[y, x, Mathf.Min(x / 2, 7)] = 1f;
        td.SetAlphamaps(0, 0, a);
        var go = new GameObject("t"); var ter = go.AddComponent<Terrain>(); ter.terrainData = td;
        var m = new Material(Shader.Find("Hidden/TerrainEngine/Splatmap/Lightmap-FirstPass")); m.SetTexture("_LightMap", Cor(new Color(0.5f, 0.5f, 0.5f), "lm"));
        ter.materialTemplate = m; ter.drawInstanced = false; ter.basemapDistance = 10000;
        var cam = new GameObject("cam").AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = 40; cam.transform.position = new Vector3(40, 50, 40); cam.transform.rotation = Quaternion.Euler(90, 0, 0);
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.farClipPlane = 200;
        var r = Rend(ter, cam);
        // ST: varre a linha y=128 nas faixas 1 (FirstPass) e 5 (AddPass) e conta trocas de cor
        foreach (int f in new[] { 1, 5 }) { int x0 = f * 32, troca = 0; Color ant = r.GetPixel(x0, 128); string s = ""; for (int y = 0; y < 256; y++) { Color c = r.GetPixel(x0 + 16, y); if (Mathf.Abs(c.r - ant.r) > 0.2f) { troca++; s += y + " "; } ant = c; } sb.AppendLine($"ST faixa {f}: trocas ao longo de z (256 px = 80 m): {troca} em y= {s}"); }
        File.WriteAllBytes("spike8-st.png", r.EncodeToPNG());
        // basemap: distância 10 (câmera a 50 m)
        ter.basemapDistance = 10; var rb = Rend(ter, cam);
        sb.AppendLine("basemap 10: faixas " + string.Join(" | ", Enumerable.Range(0, 8).Select(i => $"{i}:{(Color32)rb.GetPixel(i * 32 + 16, 100)}")));
        File.WriteAllBytes("spike8-basemap.png", rb.EncodeToPNG());
        ter.basemapDistance = 10000;
        // névoa: linear, cor vermelha, câmera em perspectiva, densidade forte
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Color.red; RenderSettings.fogStartDistance = 0; RenderSettings.fogEndDistance = 100;
        var rf = Rend(ter, cam);
        sb.AppendLine("névoa vermelha (camadas brancas*0.5): faixas " + string.Join(" | ", Enumerable.Range(0, 8).Select(i => $"{i}:{(Color32)rf.GetPixel(i * 32 + 16, 100)}")));
        File.WriteAllText("spike8.txt", sb.ToString());
    }
}
