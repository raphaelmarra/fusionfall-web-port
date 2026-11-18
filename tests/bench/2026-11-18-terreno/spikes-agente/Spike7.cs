using System.IO; using System.Linq; using System.Text; using UnityEditor; using UnityEngine;
public static class Spike7
{
    static Texture2D Cor(Color c, string n) { var t = new Texture2D(8, 8, TextureFormat.RGBA32, false) { name = n }; t.SetPixels(Enumerable.Repeat(c, 64).ToArray()); t.Apply(); return t; }
    public static void Run()
    {
        var td = new TerrainData { heightmapResolution = 33 }; td.size = new Vector3(80, 10, 80);
        td.terrainLayers = Enumerable.Range(0, 8).Select(i => new TerrainLayer { diffuseTexture = Cor(Color.white, "w" + i), tileSize = new Vector2(4, 4) }).ToArray();
        td.alphamapResolution = 16; var a = new float[16, 16, 8];
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) a[y, x, Mathf.Min(x / 2, 7)] = 1f;
        td.SetAlphamaps(0, 0, a);
        var go = new GameObject("t"); var ter = go.AddComponent<Terrain>(); ter.terrainData = td;
        var m = new Material(Shader.Find("Hidden/TerrainEngine/Splatmap/Lightmap-FirstPass")); m.SetTexture("_LightMap", Cor(new Color(0.5f, 0.25f, 0.125f), "lm"));
        ter.materialTemplate = m; ter.drawInstanced = false; ter.basemapDistance = 10000;
        var cam = new GameObject("cam").AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = 40; cam.transform.position = new Vector3(40, 50, 40); cam.transform.rotation = Quaternion.Euler(90, 0, 0);
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
        var rt = new RenderTexture(64, 64, 24); cam.targetTexture = rt; cam.Render(); cam.Render();
        RenderTexture.active = rt; var rd = new Texture2D(64, 64, TextureFormat.RGBA32, false); rd.ReadPixels(new Rect(0, 0, 64, 64), 0, 0); rd.Apply();
        File.WriteAllText("spike7.txt", "camadas brancas, _LightMap=(128,64,32) só no materialTemplate: " + string.Join(" | ", Enumerable.Range(0, 8).Select(i => $"{i}:{(Color32)rd.GetPixel((int)((i + 0.5f) * 8), 32)}")));
    }
}
