// Diagnóstico da área rosa no mundo: lista o shader de cada terreno e de cada renderizador dos tiles
// convertidos e marca shader nulo, com erro ou sem suporte.
//   Unity -batchmode -projectPath client -executeMethod DiagnosticoRosa.Roda -quit
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class DiagnosticoRosa
{
    public static void Roda()
    {
        var sb = new StringBuilder();
        var porShader = new Dictionary<string, int>();
        var ruins = new Dictionary<string, int>();
        void Marca(string tile, string onde, Material m)
        {
            string s = m == null ? "(material nulo)" : m.shader == null ? "(shader nulo)" : m.shader.name;
            porShader.TryGetValue(s, out int n); porShader[s] = n + 1;
            bool ruim = m == null || m.shader == null || !m.shader.isSupported || s == "Hidden/InternalErrorShader" || ShaderUtil.ShaderHasError(m.shader);
            if (ruim) { string k = $"{s} [{onde}]"; ruins.TryGetValue(k, out int r); ruins[k] = r + 1; }
        }
        foreach (string p in Directory.GetFiles(Path.Combine(Application.dataPath, "Convertido"), "Map_*.prefab"))
        {
            string tile = Path.GetFileNameWithoutExtension(p);
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Convertido/" + tile + ".prefab");
            if (pf == null) continue;
            foreach (Terrain t in pf.GetComponentsInChildren<Terrain>(true))
            {
                sb.AppendLine($"{tile} terreno: material={(t.materialTemplate ? t.materialTemplate.name : "nulo")} shader={(t.materialTemplate && t.materialTemplate.shader ? t.materialTemplate.shader.name : "-")} camadas={t.terrainData?.terrainLayers.Length}");
                Marca(tile, "terreno", t.materialTemplate);
            }
            foreach (Renderer r in pf.GetComponentsInChildren<Renderer>(true))
                foreach (Material m in r.sharedMaterials) Marca(tile, r.GetType().Name, m);
        }
        sb.AppendLine("\nSHADERS RUINS:");
        foreach (var kv in ruins.OrderByDescending(k => k.Value)) sb.AppendLine($"  {kv.Value} {kv.Key}");
        sb.AppendLine("\nTODOS OS SHADERS:");
        foreach (var kv in porShader.OrderByDescending(k => k.Value)) sb.AppendLine($"  {kv.Value} {kv.Key}");
        string pasta = Path.GetFullPath(Path.Combine(Application.dataPath, "../../tests/bench/2026-11-17-terreno-rosa"));
        Directory.CreateDirectory(pasta);
        File.WriteAllText(Path.Combine(pasta, "diagnostico.txt"), sb.ToString());
        EditorApplication.Exit(0);
    }
}
