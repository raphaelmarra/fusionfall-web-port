using System.IO; using System.Linq; using System.Text; using UnityEditor; using UnityEngine;
public static class Spike6
{
    static Texture2D Cor(Color c, string n) { var t = new Texture2D(8, 8, TextureFormat.RGBA32, false) { name = n }; t.SetPixels(Enumerable.Repeat(c, 64).ToArray()); t.Apply(); return t; }
    static float[,,] A(int nl) { var a = new float[16, 16, nl]; for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) a[y, x, Mathf.Min(x * nl / 16, nl - 1)] = 1f; return a; }
    static TerrainData Novo(string p)
    {
        var td = new TerrainData { heightmapResolution = 33 }; td.size = new Vector3(80, 10, 80);
        var texs = Enumerable.Range(0, 8).Select(i => Cor(Color.HSVToRGB(i / 8f, 1, 1), "c" + i)).ToArray();
        td.terrainLayers = texs.Select(t => new TerrainLayer { diffuseTexture = t, tileSize = new Vector2(4, 4) }).ToArray();
        var c = ScriptableObject.CreateInstance<Cont>(); AssetDatabase.CreateAsset(c, p);
        foreach (var t in texs) AssetDatabase.AddObjectToAsset(t, p);
        foreach (var l in td.terrainLayers) AssetDatabase.AddObjectToAsset(l, p);
        td.alphamapResolution = 16; td.SetAlphamaps(0, 0, A(8));
        AssetDatabase.AddObjectToAsset(td, p);
        return td;
    }
    public static void Salva()
    {
        Directory.CreateDirectory("Assets/Out6");
        // M: só SetDirty nas texturas de alfa depois do 1º save, sem reescrever
        { var td = Novo("Assets/Out6/k.asset"); AssetDatabase.SaveAssets(); foreach (var t in td.alphamapTextures) EditorUtility.SetDirty(t); AssetDatabase.SaveAssets(); }
        // N: SetDirty nas texturas de alfa ANTES do 1º save (um save só)
        { var td = Novo("Assets/Out6/l.asset"); foreach (var t in td.alphamapTextures) EditorUtility.SetDirty(t); AssetDatabase.SaveAssets(); }
        File.WriteAllText("spike6-ok.txt", "ok");
    }
    public static void Le()
    {
        var sb = new StringBuilder();
        foreach (var p in new[] { "k.asset", "l.asset" })
        {
            var td = AssetDatabase.LoadAllAssetsAtPath("Assets/Out6/" + p).OfType<TerrainData>().First();
            var a = td.GetAlphamaps(0, 0, 16, 16);
            sb.AppendLine($"{p}: a[0,15,7]={a[0,15,7]} a[0,0,0]={a[0,0,0]} a[0,9,4]={a[0,9,4]}");
        }
        File.WriteAllText("spike6.txt", sb.ToString());
    }
}
