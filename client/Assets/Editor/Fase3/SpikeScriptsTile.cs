// Spike do U04 (tests/bench/2026-11-17-u04-scripts-tiles/cenario.md): monta tiles com os scripts ligados,
// resolve as referências e mede o que se perderia ao salvar o prefab. Não grava nada no projeto.
//   Unity -batchmode -projectPath client -executeMethod SpikeScriptsTile.Roda -quit
// FF_SPIKE_TILES (padrão Map_12_03,Map_05_05,Map_01_01).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OpenFusion.Unity25;
using UnityEditor;
using UnityEngine;
using Dict = System.Collections.Generic.Dictionary<string, object>;

public static class SpikeScriptsTile
{
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
    static readonly StringBuilder rel = new StringBuilder();
    static void R(string s) { rel.AppendLine(s); Debug.Log("[spike-u04] " + s); }

    public static void Roda()
    {
        int codigo = 0;
        int erros = 0;
        var exemplosErro = new Dictionary<string, int>();
        Application.LogCallback ouvinte = (msg, pilha, tipo) =>
        {
            if (tipo != LogType.Error && tipo != LogType.Exception) return;
            erros++;
            string k = msg.Split('\n')[0];
            if (k.Length > 160) k = k.Substring(0, 160);
            exemplosErro.TryGetValue(k, out int n); exemplosErro[k] = n + 1;
        };
        Application.logMessageReceived += ouvinte;
        try
        {
            string env = Environment.GetEnvironmentVariable("FF_SPIKE_TILES");
            var tiles = string.IsNullOrEmpty(env) ? new[] { "Map_12_03", "Map_05_05", "Map_01_01" } : env.Split(',').Select(t => t.Trim()).ToArray();
            S5.Mundo.LimpaCaches();
            var loja = new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
            foreach (string tile in tiles) Mede(loja, tile);
        }
        catch (Exception e) { R("FALHOU: " + e); codigo = 1; }
        Application.logMessageReceived -= ouvinte;
        R($"erros e exceções no console durante o spike: {erros}");
        foreach (var kv in exemplosErro.OrderByDescending(k => k.Value).Take(15)) R($"  {kv.Value}× {kv.Key}");
        string pasta = Path.Combine(Raiz, "tests/bench/2026-11-17-u04-scripts-tiles");
        Directory.CreateDirectory(pasta);
        File.WriteAllText(Path.Combine(pasta, "spike.txt"), rel.ToString());
        EditorApplication.Exit(codigo);
    }

    static void Mede(S5.Loja loja, string tile)
    {
        float t0 = Time.realtimeSinceStartup;
        var mundo = new S5.Mundo(loja) { LigarScripts = true };
        GameObject raiz = mundo.InstanciaCena("buildplayer-" + tile.ToLowerInvariant());
        mundo.ResolvePendentes();
        float seg = Time.realtimeSinceStartup - t0;

        // scripts por classe: original (lido do arquivo) contra anexados
        var orig = new Dictionary<string, int>();
        SerializedFile sf = loja.Arquivo("buildplayer-" + tile.ToLowerInvariant());
        foreach (ObjectInfo o in loja.Objetos(sf).Where(o => o.ClassId == 114))
        {
            Dict d = loja.Le(sf, o);
            if (d.ContainsKey("m_TerrainData")) continue;
            string nome = "?";
            var (ssf, so) = loja.Resolve(sf, d["m_Script"]);
            if (so != null && loja.Le(ssf, so).TryGetValue("m_ClassName", out object cn)) nome = cn as string ?? "?";
            orig.TryGetValue(nome, out int n); orig[nome] = n + 1;
        }
        var conv = raiz.GetComponentsInChildren<MonoBehaviour>(true).Where(m => m != null)
            .GroupBy(m => m.GetType().Name).ToDictionary(g => g.Key, g => g.Count());
        int divScripts = orig.Keys.Union(conv.Keys).Sum(k => Math.Abs((orig.TryGetValue(k, out int a) ? a : 0) - (conv.TryGetValue(k, out int b) ? b : 0)));

        // referências de objeto em todos os scripts do tile
        int nulas = 0, dentro = 0, fora = 0, assets = 0;
        var foraPor = new Dictionary<string, int>();
        foreach (MonoBehaviour mb in raiz.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb == null) continue;
            var it = new SerializedObject(mb).GetIterator();
            while (it.Next(true))
            {
                if (it.propertyType != SerializedPropertyType.ObjectReference || it.name == "m_Script") continue;
                UnityEngine.Object alvo = it.objectReferenceValue;
                if (alvo == null) { nulas++; continue; }
                GameObject go = alvo as GameObject ?? (alvo as Component)?.gameObject;
                if (go == null) { assets++; continue; }
                if (go.transform.root == raiz.transform) { dentro++; continue; }
                fora++;
                string k = $"{mb.GetType().Name}.{it.propertyPath.Split('.')[0]} → {go.transform.root.name}/{go.name}";
                if (k.Length > 140) k = k.Substring(0, 140);
                foraPor.TryGetValue(k, out int n); foraPor[k] = n + 1;
            }
        }
        R($"== {tile}: montagem {seg:0.0} s; scripts originais {orig.Values.Sum()}, anexados {conv.Values.Sum()}, divergência por classe {divScripts}");
        R($"   referências de objeto dos scripts: nulas {nulas}, dentro do tile {dentro}, FORA do tile {fora}, assets {assets}");
        R($"   pendências do conversor: ligadas {mundo.RefsLigadas}, nulas {mundo.RefsNulas}, sem alvo {mundo.RefsSemAlvo} ({string.Join(", ", mundo.SemAlvoPorTipo.Select(k => k.Key + " " + k.Value))}), prefabs criados {mundo.PrefabsCriados}");
        foreach (var kv in mundo.Contadores.Where(k => k.Key.StartsWith("script") || k.Key.StartsWith("campo") || k.Key.StartsWith("Scriptable")).OrderBy(k => k.Key)) R($"   {kv.Key}: {kv.Value}");
        foreach (var kv in mundo.Ligacao.OrderByDescending(k => k.Value.componentes).Take(25)) R($"   ligação {kv.Key}: {kv.Value.componentes} componentes, {kv.Value.campos} campos, {kv.Value.preenchidos} preenchidos");
        foreach (var kv in foraPor.OrderByDescending(k => k.Value).Take(20)) R($"   fora: {kv.Value}× {kv.Key}");
        foreach (GameObject g in UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (g != null && g.transform.parent == null) UnityEngine.Object.DestroyImmediate(g);
    }
}
