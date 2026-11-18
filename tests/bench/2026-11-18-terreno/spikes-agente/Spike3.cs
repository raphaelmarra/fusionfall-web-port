using System.IO; using System.Linq; using System.Text; using UnityEditor; using UnityEngine;
public static class Spike3
{
    public static void Run()
    {
        var sb = new StringBuilder();
        foreach (var p in new[] { "Assets/Out/d.asset", "Assets/Out/e.asset" })
        {
            var td = AssetDatabase.LoadAllAssetsAtPath(p).OfType<TerrainData>().First();
            var a = td.GetAlphamaps(0, 0, 16, 16);
            sb.AppendLine($"{p} recarregado: layers={td.terrainLayers.Length} a[0,15,7]={a[0,15,7]} a[0,0,0]={a[0,0,0]} a[0,8,4]={a[0,8,4]}");
            foreach (var t in td.alphamapTextures) { var px = t.GetPixels32(); sb.AppendLine($"  {t.name} meanCPU=({px.Average(q=>q.r):F0},{px.Average(q=>q.g):F0},{px.Average(q=>q.b):F0},{px.Average(q=>q.a):F0})"); }
        }
        File.WriteAllText("spike3.txt", sb.ToString());
    }
}
