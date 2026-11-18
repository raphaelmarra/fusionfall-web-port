using System.IO; using System.Linq; using System.Text; using UnityEditor; using UnityEngine;
public static class Spike4
{
    static Texture2D Cor(Color c, string n) { var t = new Texture2D(8, 8, TextureFormat.RGBA32, false) { name = n }; t.SetPixels(Enumerable.Repeat(c, 64).ToArray()); t.Apply(); return t; }
    static float[,,] A(int nl) { var a = new float[16, 16, nl]; for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) a[y, x, Mathf.Min(x * nl / 16, nl - 1)] = 1f; return a; }
    static TerrainData Base(string p, out Texture2D[] texs)
    {
        var td = new TerrainData { heightmapResolution = 33 }; td.size = new Vector3(80, 10, 80);
        texs = Enumerable.Range(0, 8).Select(i => Cor(Color.HSVToRGB(i / 8f, 1, 1), "c" + i)).ToArray();
        td.terrainLayers = texs.Select(t => new TerrainLayer { diffuseTexture = t, tileSize = new Vector2(4, 4) }).ToArray();
        return td;
    }
    static void Cont(string p, Texture2D[] texs, TerrainData td)
    {
        var c = ScriptableObject.CreateInstance<Cont>(); AssetDatabase.CreateAsset(c, p);
        foreach (var t in texs) AssetDatabase.AddObjectToAsset(t, p);
        foreach (var l in td.terrainLayers) AssetDatabase.AddObjectToAsset(l, p);
    }
    public static void Salva()
    {
        Directory.CreateDirectory("Assets/Out4");
        // G: td vira subasset antes de SetAlphamaps
        { var td = Base("g", out var tx); Cont("Assets/Out4/g.asset", tx, td); AssetDatabase.AddObjectToAsset(td, "Assets/Out4/g.asset"); td.alphamapResolution = 16; td.SetAlphamaps(0, 0, A(8)); AssetDatabase.SaveAssets(); }
        // H: SetAlphamaps e depois CreateAsset próprio
        { var td = Base("h", out var tx); Cont("Assets/Out4/h.asset", tx, td); td.alphamapResolution = 16; td.SetAlphamaps(0, 0, A(8)); AssetDatabase.CreateAsset(td, "Assets/Out4/h_td.asset"); AssetDatabase.SaveAssets(); }
        // I: como hoje, mas repete SetAlphamaps com o mesmo array depois do AddObjectToAsset
        { var td = Base("i", out var tx); td.alphamapResolution = 16; var a = A(8); td.SetAlphamaps(0, 0, a); Cont("Assets/Out4/i.asset", tx, td); AssetDatabase.AddObjectToAsset(td, "Assets/Out4/i.asset"); td.SetAlphamaps(0, 0, a); AssetDatabase.SaveAssets(); }
        // J: como hoje, e logo depois do AddObjectToAsset lê de volta na memória
        { var td = Base("j", out var tx); td.alphamapResolution = 16; td.SetAlphamaps(0, 0, A(8)); Cont("Assets/Out4/j.asset", tx, td); AssetDatabase.AddObjectToAsset(td, "Assets/Out4/j.asset");
          File.WriteAllText("spike4-j.txt", "J logo após AddObjectToAsset, memória: a[0,15,7]=" + td.GetAlphamaps(0, 0, 16, 16)[0, 15, 7] + " alphamapTextures=" + td.alphamapTextures.Length + " res=" + td.alphamapResolution); AssetDatabase.SaveAssets(); }
    }
    public static void Le()
    {
        var sb = new StringBuilder();
        foreach (var p in new[] { "g.asset", "h_td.asset", "i.asset", "j.asset" })
        {
            var td = AssetDatabase.LoadAllAssetsAtPath("Assets/Out4/" + p).OfType<TerrainData>().First();
            var a = td.GetAlphamaps(0, 0, td.alphamapResolution, td.alphamapResolution);
            sb.AppendLine($"{p}: res={td.alphamapResolution} a[0,15,7]={a[0, Mathf.Min(15, td.alphamapResolution-1), 7]} a[0,0,0]={a[0,0,0]} a[0,9,4]={a[0, Mathf.Min(9, td.alphamapResolution-1), 4]}");
        }
        File.WriteAllText("spike4.txt", sb.ToString());
    }
}
